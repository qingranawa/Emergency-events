using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Enums;
using Exiled.API.Features;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Allocation;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Runtime;
using PlayerRoles;

namespace EmergencyEvents.RoundCore;

/// <summary>
/// Round Core 的 EXILED 运行时边界。
/// </summary>
public sealed class RoundCoreManager
{
    private static readonly RoleTypeId[] ScpRolePool = RoleVariantCatalog.CurrentSupportedScpRoleIds
        .Select(roleId => (RoleTypeId)Enum.Parse(typeof(RoleTypeId), roleId))
        .ToArray();

    private readonly Config config;
    private readonly M07OpeningAllocationService m07OpeningAllocator;
    private readonly RoleVariantRuntimeManager? m07Runtime;
    private readonly Random random = new Random();
    private RoundCoreState? state;
    private long roundId;
    private bool isApplying;

    public RoundCoreManager(Config config, RoleVariantRuntimeManager? m07Runtime = null)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.m07OpeningAllocator = new M07OpeningAllocationService(
            config.RoleVariants,
            new ProductionRandomSource(),
            () => Room.Get(RoomType.Hcz079) is not null);
        this.m07Runtime = m07Runtime;
    }

    public RoundCoreState? State => state;

    public int GetCurrentOpeningPopulation()
    {
        return GetOpeningRoster().Count;
    }

    public void ResetForWaitingForPlayers()
    {
        m07Runtime?.CleanupRound(roundId, "WaitingForPlayers");
        state = null;
        isApplying = false;
        LogInfo(0, "Reset", "等待下一局，Round Core 状态已清理。");
    }

    public void CaptureRoundStart()
    {
        isApplying = false;
        roundId++;

        List<Player> players = GetOpeningRoster();
        CompositionResolution resolution = CompositionResolver.GetComposition(players.Count);
        state = new RoundCoreState(
            roundId,
            players.Count,
            resolution,
            players.Select(player => player.Id),
            DateTime.UtcNow);
        m07Runtime?.BeginRound(roundId);

        LogInfo(
            roundId,
            "CaptureRoundStart",
            $"Population={players.Count}; Tier={resolution.Tier}; Supported={resolution.IsSupported}; Roster={string.Join(",", players.Select(player => player.Id))}");

        if (!resolution.IsSupported)
        {
            LogWarn(
                roundId,
                "UnsupportedPopulation",
                $"Population={players.Count}; fallbackTier={resolution.Tier}; reason={resolution.UnsupportedReason}; 保留原版开局，不强行套用组成表。");
        }
    }

    public void ApplyOpeningComposition()
    {
        if (!config.RoundCoreEnabled)
        {
            LogInfo(roundId, "Disabled", "RoundCoreEnabled=false，跳过开局接管。");
            return;
        }

        if (state is null)
        {
            LogWarn(roundId, "ApplySkipped", "AllPlayersSpawned 时没有已锁定的 Round Core 状态。");
            return;
        }

        if (state.IsInitialized || state.IsSkipped)
        {
            LogDebug(state.RoundId, "ApplySkipped", "本局已经处理过开局编制。");
            return;
        }

        if (!state.Resolution.IsSupported || state.Resolution.Composition is null)
        {
            state.IsSkipped = true;
            LogWarn(state.RoundId, "ApplySkipped", "当前人口没有可用的精确组成表，保留原版开局。");
            return;
        }

        if (isApplying)
        {
            LogDebug(state.RoundId, "ApplySkipped", "开局编制正在执行，忽略重复回调。");
            return;
        }

        isApplying = true;

        try
        {
            RoundComposition composition = state.Resolution.Composition;
            List<Player> players = state.RoundStartPlayerIds
                .Select(id => GetPlayerById(id))
                .Where(player => player is not null && player.IsConnected)
                .Cast<Player>()
                .ToList();

            if (players.Count != state.StartPopulation)
            {
                LogWarn(
                    state.RoundId,
                    "RosterChanged",
                    $"LockedPopulation={state.StartPopulation}; ConnectedLockedRoster={players.Count}; 仍按锁定编制执行，缺失玩家不会被晚加入玩家替代。");
            }

            List<RoleAssignment> assignments = BuildAssignments(players, composition);
            List<Player> securityPlayers = new List<Player>();
            List<Player> chaosPlayers = new List<Player>();
            List<Player> assignedPlayers = new List<Player>();

            foreach (RoleAssignment assignment in assignments)
            {
                if (!TrySetRole(assignment.Player, assignment.Role))
                {
                    continue;
                }

                if (string.Equals(assignment.VariantId, "scientist.maynard", StringComparison.Ordinal))
                {
                    Room? room = Room.Get(RoomType.Hcz079);
                    if (room is null)
                    {
                        LogWarn(state.RoundId, "MaynardSpawnRoomUnavailable", $"Player={assignment.Player.Id};Fallback=VanillaScientist");
                        assignedPlayers.Add(assignment.Player);
                        continue;
                    }

                    assignment.Player.Teleport(room.Position);
                }

                if (!string.IsNullOrWhiteSpace(assignment.VariantId))
                {
                    m07Runtime?.AssignVariant(assignment.Player, assignment.VariantId!, state.RoundId);
                }
                else if (assignment.Kind == OpeningRoleAssignmentKind.Scp)
                {
                    // Standard SCPs keep their M01-selected base role and receive the enabled M07 augmentation profile.
                    m07Runtime?.AttachCurrentScpAugmentation(assignment.Player, state.RoundId);
                }

                assignedPlayers.Add(assignment.Player);

                if (assignment.Role == RoleTypeId.FacilityGuard)
                {
                    securityPlayers.Add(assignment.Player);
                }
                else if (assignment.Role == RoleTypeId.ChaosConscript)
                {
                    chaosPlayers.Add(assignment.Player);
                }
            }

            foreach (Player player in securityPlayers)
            {
                m07Runtime?.RegisterOpeningTeamTitle(player, config.SecurityTitle);
            }

            foreach (Player player in chaosPlayers)
            {
                m07Runtime?.RegisterOpeningTeamTitle(player, config.ChaosTitle);
            }

            m07Runtime?.RefreshBadgeProjections();

            ApplyMirroredEquipment(securityPlayers, chaosPlayers);
            ApplyAdditionalEquipment(securityPlayers, config.SecurityExtraStartingItems, "SecurityExtraEquipmentApplied");

            bool foundationUsesElevatorA = state.M07OpeningAllocation?.FoundationUsesElevatorA ?? random.Next(0, 2) == 0;
            state.FoundationUsesElevatorA = foundationUsesElevatorA;

            if (config.TeleportOpeningTeamsToHczElevators)
            {
                TeleportOpeningTeams(securityPlayers, chaosPlayers, foundationUsesElevatorA);
            }

            state.AssignedPlayerCount = assignedPlayers.Count;
            state.IsInitialized = true;


            LogInfo(
                state.RoundId,
                "ApplyOpeningComposition",
                $"Expected={composition}; Assigned={assignedPlayers.Count}; Security={securityPlayers.Count}; Chaos={chaosPlayers.Count}; M07={state.M07OpeningAllocation is not null}; FoundationElevator={(foundationUsesElevatorA ? "A" : "B")}; ChaosElevator={(foundationUsesElevatorA ? "B" : "A")}");

            ValidateAppliedComposition(state, assignedPlayers, securityPlayers, chaosPlayers, composition);
        }
        catch (Exception exception)
        {
            LogError(state.RoundId, "ApplyFailed", exception);
        }
        finally
        {
            isApplying = false;
        }
    }

    public void CleanupRound()
    {
        m07Runtime?.CleanupRound(roundId, "RoundEnded");
        if (state is not null)
        {
            LogInfo(state.RoundId, "Cleanup", $"Assigned={state.AssignedPlayerCount}; Initialized={state.IsInitialized}; Skipped={state.IsSkipped}");
        }

        state = null;
        isApplying = false;
    }

    public void HandlePlayerDied(Player player)
    {
        if (m07Runtime?.ShouldPreserveAfterDeath(player.Id) == true)
        {
            return;
        }

        m07Runtime?.CleanupPlayer(player.Id, "Death");
    }

    public void CleanupM07ForRuntimeSuspend(string reason)
    {
        m07Runtime?.CleanupRound(roundId, $"RuntimeSuspend:{reason}");
    }

    private List<Player> GetOpeningRoster()
    {
        return Player.Enumerable
            .Where(IsEligibleOpeningPlayer)
            .ToList();
    }

    private static bool IsEligibleOpeningPlayer(Player player)
    {
        if (!player.IsConnected)
        {
            return false;
        }

        RoleTypeId role = player.Role.Type;
        return role != RoleTypeId.Spectator && role != RoleTypeId.Overwatch;
    }

    private static Player? GetPlayerById(int id)
    {
        return Player.Enumerable.FirstOrDefault(player => player.Id == id);
    }

    private List<RoleAssignment> BuildAssignments(IReadOnlyList<Player> players, RoundComposition composition)
    {
        List<RoleAssignment> assignments = new List<RoleAssignment>(composition.Total);
        long currentRoundId = state?.RoundId ?? roundId;
        if (state is not null)
        {
            OpeningRoleAllocationContract contract = new OpeningRoleAllocationContract(
                state.RoundId,
                state.RoundStartPlayerIds,
                composition.ScpCount,
                composition.SecurityOpeningPoolCount,
                composition.ClassDCount,
                composition.ScientistCount,
                state.StartPopulation,
                state.Resolution.Tier.ToString());

            if (m07OpeningAllocator.TryAllocate(contract, out OpeningRoleAllocationResult? opening) && opening is not null)
            {
                state.M07OpeningAllocation = opening;
                LogInfo(
                    currentRoundId,
                    "M07OpeningAllocation",
                    $"SCPCandidates={string.Join(",", opening.CandidateScpVariantIds)};SCPSelected={string.Join(",", opening.SelectedScpVariantIds)};SecurityPool={composition.SecurityOpeningPoolCount};Guard={opening.FacilityGuardCount};ChaosInfiltrator={opening.ChaosInfiltratorCount};DClassCandidates={string.Join(",", opening.CandidateDClassVariantIds)};DClassSelected={string.Join(",", opening.SelectedDClassVariantIds)};ScientistCandidates={string.Join(",", opening.CandidateScientistVariantIds)};ScientistSelected={string.Join(",", opening.SelectedScientistVariantIds)};MaynardEligible={opening.MaynardEligible};RoundSwap={(opening.FoundationUsesElevatorA ? "GuardA" : "GuardB")};SecurityFallback={opening.SecurityFallbackReason ?? "NONE"};HumanFallback={string.Join(",", opening.HumanFallbackReasons)}");
                if (opening.SecurityFallbackReason == OpeningSecurityAllocator.OddSlotFallbackReason)
                {
                    LogWarn(currentRoundId, OpeningSecurityAllocator.OddSlotFallbackReason, $"SecuritySlots={composition.SecurityOpeningPoolCount};ExtraSlot=FacilityGuard");
                }

                foreach (string reason in opening.HumanFallbackReasons)
                {
                    LogWarn(currentRoundId, reason, $"DClassSelected={opening.SelectedDClassVariantIds.Count}/{composition.ClassDCount};ScientistSelected={opening.SelectedScientistVariantIds.Count}/{composition.ScientistCount};FallbackTo=Vanilla");
                }

                foreach (OpeningRoleAssignment item in opening.Assignments)
                {
                    Player? player = GetPlayerById(item.PlayerId);
                    if (player is not null && player.IsConnected && Enum.TryParse(item.BaseRoleId, out RoleTypeId role))
                    {
                        assignments.Add(new RoleAssignment(player, role, item.VariantId, item.Kind));
                    }
                }

                List<Player> remainingPlayers = opening.RemainingPlayerIds
                    .Select(GetPlayerById)
                    .Where(player => player is not null && player.IsConnected)
                    .Cast<Player>()
                    .ToList();
                int remainingIndex = 0;
                AddAssignments(assignments, remainingPlayers, ref remainingIndex, composition.ClassDCount, RoleTypeId.ClassD);
                AddAssignments(assignments, remainingPlayers, ref remainingIndex, composition.ScientistCount, RoleTypeId.Scientist);
            }
            else
            {
                // M07 disabled: preserve the existing M01 role-assignment path, using
                // the combined pool as the same floor-pair 1:1 distribution.
                List<Player> compatibilityPlayers = players.ToList();
                Shuffle(compatibilityPlayers);
                List<RoleTypeId> legacyScps = BuildCompatibilityScpRoles(composition.ScpCount);
                int playerIndex = 0;
                for (int index = 0; index < composition.ScpCount && playerIndex < compatibilityPlayers.Count; index++)
                {
                    assignments.Add(new RoleAssignment(compatibilityPlayers[playerIndex++], legacyScps[index % legacyScps.Count]));
                }

                SecurityOpeningAllocation legacySecurity = OpeningSecurityAllocator.Allocate(composition.SecurityOpeningPoolCount);
                AddAssignments(assignments, compatibilityPlayers, ref playerIndex, legacySecurity.FacilityGuardCount, RoleTypeId.FacilityGuard);
                AddAssignments(assignments, compatibilityPlayers, ref playerIndex, legacySecurity.ChaosInfiltratorCount, RoleTypeId.ChaosConscript);
                AddAssignments(assignments, compatibilityPlayers, ref playerIndex, composition.ClassDCount, RoleTypeId.ClassD);
                AddAssignments(assignments, compatibilityPlayers, ref playerIndex, composition.ScientistCount, RoleTypeId.Scientist);
            }
        }

        if (assignments.Count != composition.Total)
        {
            LogError(
                state?.RoundId ?? roundId,
                "AssignmentCountMismatch",
                new InvalidOperationException($"Expected {composition.Total} assignments, built {assignments.Count} from {players.Count} connected locked players."));
        }

        return assignments;
    }

    private List<RoleTypeId> BuildCompatibilityScpRoles(int count)
    {
        List<RoleTypeId> roles = ScpRolePool.ToList();
        for (int index = roles.Count - 1; index > 0; index--)
        {
            int swapIndex = random.Next(index + 1);
            (roles[index], roles[swapIndex]) = (roles[swapIndex], roles[index]);
        }

        List<RoleTypeId> selected = new List<RoleTypeId>(count);
        for (int index = 0; index < count; index++)
        {
            selected.Add(roles[index % roles.Count]);
        }

        return selected;
    }

    private static void AddAssignments(
        ICollection<RoleAssignment> assignments,
        IReadOnlyList<Player> players,
        ref int playerIndex,
        int count,
        RoleTypeId role)
    {
        for (int index = 0; index < count && playerIndex < players.Count; index++)
        {
            assignments.Add(new RoleAssignment(players[playerIndex++], role));
        }
    }

    private bool TrySetRole(Player player, RoleTypeId role)
    {
        try
        {
            player.Role.Set(role, SpawnReason.RoundStart);
            LogDebug(state?.RoundId ?? roundId, "RoleAssigned", $"Player={player.Id}; Role={role}");
            return true;
        }
        catch (Exception exception)
        {
            LogError(state?.RoundId ?? roundId, "RoleAssignmentFailed", exception, $"Player={player.Id}; Role={role}");
            return false;
        }
    }

    private void ApplyMirroredEquipment(IEnumerable<Player> securityPlayers, IEnumerable<Player> chaosPlayers)
    {
        IEnumerable<string> configuredItems = config.MirroredStartingItems ?? Enumerable.Empty<string>();
        string[] itemNames = configuredItems.Where(item => !string.IsNullOrWhiteSpace(item)).ToArray();

        foreach (Player player in securityPlayers.Concat(chaosPlayers))
        {
            try
            {
                player.ClearInventory(true);

                foreach (string itemName in itemNames)
                {
                    if (!Enum.TryParse(itemName, ignoreCase: true, out ItemType itemType))
                    {
                        LogWarn(state?.RoundId ?? roundId, "InvalidMirrorItem", $"Player={player.Id}; ItemType={itemName}");
                        continue;
                    }

                    player.AddItem(itemType);
                }

                LogDebug(state?.RoundId ?? roundId, "MirrorEquipmentApplied", $"Player={player.Id}; Items={string.Join(",", itemNames)}");
            }
            catch (Exception exception)
            {
                LogError(state?.RoundId ?? roundId, "MirrorEquipmentFailed", exception, $"Player={player.Id}");
            }
        }
    }

    private void ApplyAdditionalEquipment(IEnumerable<Player> players, IEnumerable<string>? configuredItems, string action)
    {
        string[] itemNames = (configuredItems ?? Enumerable.Empty<string>())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .ToArray();

        foreach (Player player in players)
        {
            try
            {
                foreach (string itemName in itemNames)
                {
                    if (!Enum.TryParse(itemName, ignoreCase: true, out ItemType itemType))
                    {
                        LogWarn(state?.RoundId ?? roundId, "InvalidExtraItem", $"Player={player.Id}; ItemType={itemName}");
                        continue;
                    }

                    player.AddItem(itemType);
                }

                LogDebug(state?.RoundId ?? roundId, action, $"Player={player.Id}; Items={string.Join(",", itemNames)}");
            }
            catch (Exception exception)
            {
                LogError(state?.RoundId ?? roundId, "ExtraEquipmentFailed", exception, $"Player={player.Id}");
            }
        }
    }

    private void TeleportOpeningTeams(
        IReadOnlyList<Player> securityPlayers,
        IReadOnlyList<Player> chaosPlayers,
        bool foundationUsesElevatorA)
    {
        Room? elevatorA = Room.Get(RoomType.HczElevatorA);
        Room? elevatorB = Room.Get(RoomType.HczElevatorB);

        if (elevatorA is null || elevatorB is null)
        {
            LogWarn(state?.RoundId ?? roundId, "ElevatorRoomMissing", $"ElevatorA={(elevatorA is not null)}; ElevatorB={(elevatorB is not null)}; 保留原版出生位置。");
            return;
        }

        TeleportGroup(securityPlayers, foundationUsesElevatorA ? elevatorA : elevatorB);
        TeleportGroup(chaosPlayers, foundationUsesElevatorA ? elevatorB : elevatorA);
    }

    private void TeleportGroup(IEnumerable<Player> players, Room room)
    {
        int index = 0;

        foreach (Player player in players)
        {
            try
            {
                player.Teleport(room);
                LogDebug(state?.RoundId ?? roundId, "PlayerTeleported", $"Player={player.Id}; Room={room.Type}; Index={index}");
                index++;
            }
            catch (Exception exception)
            {
                LogError(state?.RoundId ?? roundId, "TeleportFailed", exception, $"Player={player.Id}; Room={room.Type}");
            }
        }
    }

    private void ValidateAppliedComposition(
        RoundCoreState currentState,
        IEnumerable<Player> assignedPlayers,
        IReadOnlyCollection<Player> securityPlayers,
        IReadOnlyCollection<Player> chaosPlayers,
        RoundComposition expected)
    {
        List<Player> assigned = assignedPlayers.ToList();
        int actualScp = assigned.Count(player => ScpRolePool.Contains(player.Role.Type));
        int actualSecurity = securityPlayers.Count(player => player.Role.Type == RoleTypeId.FacilityGuard);
        int actualChaos = chaosPlayers.Count(player => player.Role.Type == RoleTypeId.ChaosConscript);
        int actualClassD = assigned.Count(player => player.Role.Type == RoleTypeId.ClassD);
        int actualScientist = assigned.Count(player => player.Role.Type == RoleTypeId.Scientist);

        bool valid = assigned.Count == expected.Total
            && actualScp == expected.ScpCount
            && actualSecurity + actualChaos == expected.SecurityOpeningPoolCount
            && actualClassD == expected.ClassDCount
            && actualScientist == expected.ScientistCount;

        string actual = $"{actualScp}/{actualSecurity}+{actualChaos}/{actualClassD}/{actualScientist}";
        if (!valid)
        {
            LogError(
                currentState.RoundId,
                "RuntimeValidationFailed",
                new InvalidOperationException($"Expected={expected}; Actual={assigned.Count}|{actual}"));
            return;
        }

        LogInfo(currentState.RoundId, "RuntimeValidationPassed", $"Actual={assigned.Count}|{actual}");
    }

    private void Shuffle<T>(IList<T> values)
    {
        for (int index = values.Count - 1; index > 0; index--)
        {
            int swapIndex = random.Next(index + 1);
            (values[index], values[swapIndex]) = (values[swapIndex], values[index]);
        }
    }

    private static void LogInfo(long currentRoundId, string action, string message)
    {
        Log.Info($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={currentRoundId}][{action}] {message}");
    }

    private void LogDebug(long currentRoundId, string action, string message)
    {
        if (!config.Debug)
        {
            return;
        }

        Log.Debug($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={currentRoundId}][{action}] {message}");
    }

    private static void LogWarn(long currentRoundId, string action, string message)
    {
        Log.Warn($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={currentRoundId}][{action}] {message}");
    }

    private static void LogError(long currentRoundId, string action, Exception exception, string? message = null)
    {
        Log.Error($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={currentRoundId}][{action}] {message ?? ""} {exception}");
    }

    private readonly struct RoleAssignment
    {
        public RoleAssignment(
            Player player,
            RoleTypeId role,
            string? variantId = null,
            OpeningRoleAssignmentKind kind = OpeningRoleAssignmentKind.Scp)
        {
            Player = player;
            Role = role;
            VariantId = variantId;
            Kind = kind == OpeningRoleAssignmentKind.Scp ? role switch
            {
                RoleTypeId.FacilityGuard => OpeningRoleAssignmentKind.FacilityGuard,
                RoleTypeId.ChaosConscript => OpeningRoleAssignmentKind.ChaosInfiltrator,
                RoleTypeId.ClassD => OpeningRoleAssignmentKind.ClassD,
                RoleTypeId.Scientist => OpeningRoleAssignmentKind.Scientist,
                _ => OpeningRoleAssignmentKind.Scp,
            } : kind;
        }

        public Player Player { get; }

        public RoleTypeId Role { get; }

        public string? VariantId { get; }

        public OpeningRoleAssignmentKind Kind { get; }
    }
}
