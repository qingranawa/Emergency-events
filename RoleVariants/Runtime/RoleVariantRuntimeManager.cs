using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using MEC;

namespace EmergencyEvents.RoleVariants.Runtime;

public sealed class RoleVariantRuntimeManager
{
    private const float RuntimeIntervalSeconds = 0.25f;
    private const double IdentityHintDurationSeconds = 8d;
    private readonly RoleVariantConfig config;
    private readonly SharedPlayerHudService hud;
    private readonly Func<bool> isEmergencyEventsActive;
    private readonly RoleVariantRegistry definitions = new RoleVariantRegistry();
    private readonly Dictionary<int, VariantRuntimeEntry> players = new Dictionary<int, VariantRuntimeEntry>();
    private readonly AbilityRegistry abilityRegistry = new AbilityRegistry();
    private readonly AbilityRuntime abilityRuntime = new AbilityRuntime();
    private readonly Scp939PassiveAbilityService passiveAbilities;
    private readonly Scp939ActiveAbilityService activeAbilities;
    private readonly AbilityBindingService bindings = new AbilityBindingService();
    private readonly VariantBadgeService badges = new VariantBadgeService();
    private CoroutineHandle runtimeHandle;
    private bool runtimeLoopRunning;
    private long runtimeLoopGeneration;
    private long currentRoundId;

    public RoleVariantRuntimeManager(RoleVariantConfig config, SharedPlayerHudService hud, Func<bool> isEmergencyEventsActive)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.hud = hud ?? throw new ArgumentNullException(nameof(hud));
        this.isEmergencyEventsActive = isEmergencyEventsActive ?? throw new ArgumentNullException(nameof(isEmergencyEventsActive));
        passiveAbilities = new Scp939PassiveAbilityService(config);
        activeAbilities = new Scp939ActiveAbilityService(config);
        RegisterDefinitions();
        RegisterBehaviors();
    }

    public long CurrentRoundId => currentRoundId;

    public bool IsActive => currentRoundId > 0 && config.Enabled && isEmergencyEventsActive();

    public int ActiveVariantCount => players.Count;

    public IReadOnlyList<string> GetDiagnostics()
    {
        double now = Now;
        return players.Values
            .OrderBy(entry => entry.State.PlayerId)
            .Select(entry => $"Player={entry.State.PlayerId};Variant={entry.State.Definition.VariantId};Alive={entry.State.IsAlive};Cooldowns={FormatCooldowns(entry.State, now)}")
            .ToArray();
    }

    public bool TryGetState(int playerId, out PlayerVariantState? state)
    {
        if (players.TryGetValue(playerId, out VariantRuntimeEntry? entry))
        {
            state = entry.State;
            return true;
        }

        state = null;
        return false;
    }

    public void BeginRound(long roundId)
    {
        CleanupRound(currentRoundId, "NextRound");
        currentRoundId = roundId;
        LogInfo(roundId, "RuntimeStarted", $"Enabled={config.Enabled};M07={config.Enabled};ActiveAbilitySlots=3");
    }

    public bool AssignVariant(Player player, string variantId, long roundId)
    {
        if (!CanRun(roundId) || player is null || !player.IsConnected)
        {
            LogDebug(roundId, "VariantUnavailable", $"Player={player?.Id};Variant={variantId};Reason=RuntimeOrPlayerUnavailable");
            return false;
        }

        if (!definitions.TryGet(variantId, out RoleVariantDefinition? definition) || definition is null || !definition.Enabled)
        {
            LogWarn(roundId, "VariantDefinitionUnavailable", $"Player={player.Id};Variant={variantId}");
            return false;
        }

        CleanupPlayer(player.Id, "Reassigned");
        PlayerVariantState state = new PlayerVariantState(roundId, player.Id, definition, Now);
        VariantRuntimeEntry entry = new VariantRuntimeEntry(player, state);
        entry.OriginalMaxHealth = player.MaxHealth;
        entry.IdentityExpiresAt = state.AssignedAt + IdentityHintDurationSeconds;
        players[player.Id] = entry;

        try
        {
            if (definition.InitialHealth is int initialHealth)
            {
                player.MaxHealth = initialHealth;
                player.Health = initialHealth;
            }

            if (definition.Badge is not null)
            {
                badges.Register(player, definition.Badge);
            }

            ActiveAbilitySlot[] activeSlots = definition.ActiveAbilities.Select(ability => ability.Slot).ToArray();
            if (activeSlots.Length > 0)
            {
                bindings.Bind(player, roundId, activeSlots, HandleAbilityInput);
            }

            try
            {
                passiveAbilities.Register(player, state);
            }
            catch (Exception exception)
            {
                LogWarn(roundId, "PassiveRegistrationFailed", $"Player={player.Id};Variant={variantId};Reason={exception.GetType().Name}");
            }

            PublishIdentity(entry, Now);
            UpdateAbilityHud(entry, Now);
            EnsureRuntimeLoop();
            LogInfo(roundId, "VariantAssigned", $"Player={player.Id};Variant={variantId};BaseRole={definition.BaseRoleId};Health={definition.InitialHealth?.ToString() ?? "DEFAULT"};ActiveSlots={activeSlots.Length}");
            return true;
        }
        catch (Exception exception)
        {
            LogWarn(roundId, "VariantAssignmentFailed", $"Player={player.Id};Variant={variantId};Reason={exception.GetType().Name}");
            CleanupPlayer(player.Id, "AssignmentFailed");
            return false;
        }
    }

    public void RefreshBadgeProjections()
    {
        try
        {
            badges.RefreshAll();
        }
        catch (Exception exception)
        {
            LogWarn(currentRoundId, "BadgeRefreshFailed", $"Reason={exception.GetType().Name}");
        }
    }

    public void RegisterOpeningTeamTitle(Player player, string title)
    {
        if (player is null || string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        badges.Register(player, OpeningTeamBadgeFactory.Create(title.Trim()));
    }

    public void HandleChangingRole(int playerId)
    {
        CleanupPlayer(playerId, "RoleChanging");
        long scheduledRoundId = currentRoundId;
        Timing.CallDelayed(0.1f, () =>
        {
            if (currentRoundId == scheduledRoundId && CanRun(scheduledRoundId))
            {
                badges.RefreshAll();
            }
        });
    }

    public void HandlePlayerJoined(int playerId)
    {
        long scheduledRoundId = currentRoundId;
        Timing.CallDelayed(0.1f, () =>
        {
            if (currentRoundId == scheduledRoundId
                && CanRun(scheduledRoundId)
                && GetPlayer(playerId) is { IsConnected: true })
            {
                badges.RefreshAll();
            }
        });
    }

    public void HandlePlayerLeft(int playerId)
    {
        badges.RemoveViewer(playerId);
        CleanupPlayer(playerId, "Disconnect");
    }

    public void HandlePlayerDied(int playerId) => CleanupPlayer(playerId, "Death");

    public void HandleHurting(HurtingEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            passiveAbilities.HandleHurting(ev, currentRoundId);
        }
    }

    public void HandleHurt(HurtEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            passiveAbilities.HandleHurt(ev, currentRoundId);
        }
    }

    public void CleanupPlayer(int playerId, string reason)
    {
        try
        {
            passiveAbilities.ClearTargetEffects(playerId);
        }
        catch (Exception exception)
        {
            LogWarn(currentRoundId, "TargetEffectCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }

        try
        {
            // Opening team titles also apply to vanilla Facility Guards, which have no
            // PlayerVariantState. Remove their viewer-local badge on death/role change too.
            badges.Remove(playerId);
        }
        catch (Exception exception)
        {
            LogWarn(currentRoundId, "BadgeCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }

        if (!players.TryGetValue(playerId, out VariantRuntimeEntry? entry))
        {
            return;
        }

        entry.State.Cleanup();
        try
        {
            bindings.Unbind(playerId);
        }
        catch (Exception exception)
        {
            LogWarn(entry.State.RoundId, "AbilityBindingCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }

        try
        {
            activeAbilities.Cleanup(playerId, entry.State.RoundId);
        }
        catch (Exception exception)
        {
            LogWarn(entry.State.RoundId, "ActiveAbilityCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }

        try
        {
            passiveAbilities.Cleanup(playerId);
        }
        catch (Exception exception)
        {
            LogWarn(entry.State.RoundId, "PassiveAbilityCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }

        try
        {
            hud.Clear(playerId, "M07");
            RestoreVariantStats(entry);
        }
        catch (Exception exception)
        {
            LogWarn(entry.State.RoundId, "VariantCleanupFailed", $"Player={playerId};Reason={exception.GetType().Name}");
        }
        finally
        {
            entry.State.ClearCooldowns();
            entry.State.MarkDead();
            players.Remove(playerId);
            try
            {
                badges.RefreshAll();
            }
            catch (Exception exception)
            {
                LogWarn(entry.State.RoundId, "BadgeRefreshFailed", $"Player={playerId};Reason={exception.GetType().Name}");
            }

            LogInfo(entry.State.RoundId, "VariantCleanup", $"Player={playerId};Variant={entry.State.Definition.VariantId};Reason={reason}");
            StopRuntimeLoopIfEmpty();
        }
    }

    public void CleanupRound(long roundId, string reason)
    {
        if (currentRoundId != 0 && roundId != 0 && currentRoundId != roundId)
        {
            LogDebug(roundId, "RoundCleanupSkipped", $"CurrentRoundId={currentRoundId};Reason=RoundIdMismatch");
            return;
        }

        foreach (int playerId in players.Keys.ToArray())
        {
            CleanupPlayer(playerId, reason);
        }

        bindings.Clear();
        badges.Clear();
        hud.ClearOwner("M07");
        StopRuntimeLoopIfEmpty();
        long oldRoundId = currentRoundId;
        currentRoundId = 0;
        LogInfo(oldRoundId, "RuntimeCleanup", $"Reason={reason}");
    }

    private void RegisterDefinitions()
    {
        IReadOnlyList<RoleVariantDefinition> scps = RoleVariantCatalog.CreateCurrentPhase1ScpRoster();

        foreach (RoleVariantDefinition definition in scps)
        {
            switch (definition.VariantId)
            {
                case "scp939.53":
                    definition.Enabled = config.ScpVariantSystemEnabled && config.Scp93953Enabled;
                    definition.InitialHealth = config.Scp93953Health;
                    definition.ActiveAbilities[0].CooldownSeconds = config.Scp93953StealthCooldownSeconds;
                    definition.ActiveAbilities[0].DurationSeconds = config.Scp93953StealthDurationSeconds;
                    break;
                case "scp939.89":
                    definition.Enabled = config.ScpVariantSystemEnabled && config.Scp93989Enabled;
                    definition.InitialHealth = config.Scp93989Health;
                    break;
                case "scp939.101":
                    definition.Enabled = config.ScpVariantSystemEnabled && config.Scp939101Enabled;
                    definition.InitialHealth = config.Scp939101Health;
                    definition.ActiveAbilities[0].CooldownSeconds = config.Scp939101DashCooldownSeconds;
                    break;
            }

            if (definition.InitialHealth.HasValue || definition.ActiveAbilities.Count > 0)
            {
                definitions.Register(definition);
            }
        }

        definitions.Register(RoleVariantCatalog.CreateChaosInfiltrator());
    }

    private void RegisterBehaviors()
    {
        activeAbilities.Register(abilityRegistry, CanActivateForVariant);
    }

    private void EnsureRuntimeLoop()
    {
        if (runtimeLoopRunning)
        {
            return;
        }

        runtimeLoopRunning = true;
        long expectedRoundId = currentRoundId;
        long generation = ++runtimeLoopGeneration;
        runtimeHandle = Timing.RunCoroutine(RuntimeLoop(expectedRoundId, generation));
    }

    private IEnumerator<float> RuntimeLoop(long expectedRoundId, long generation)
    {
        while (runtimeLoopRunning && generation == runtimeLoopGeneration && CanRun(expectedRoundId))
        {
            double now = Now;
            foreach (VariantRuntimeEntry entry in players.Values.ToArray())
            {
                if (!CanRun(expectedRoundId) || entry.State.RoundId != expectedRoundId)
                {
                    continue;
                }

                if (!entry.Player.IsConnected || !entry.Player.IsAlive)
                {
                    CleanupPlayer(entry.Player.Id, entry.Player.IsConnected ? "DeathObserved" : "DisconnectObserved");
                    continue;
                }

                try
                {
                    passiveAbilities.Tick(entry.Player.Id, expectedRoundId, now);
                    activeAbilities.Tick(entry.Player.Id, expectedRoundId, now);
                    UpdateAbilityHud(entry, now);
                }
                catch (Exception exception)
                {
                    LogWarn(expectedRoundId, "RuntimeTickFailed", $"Player={entry.Player.Id};Variant={entry.State.Definition.VariantId};Reason={exception.GetType().Name}");
                }
            }

            yield return Timing.WaitForSeconds(RuntimeIntervalSeconds);
        }

        if (generation == runtimeLoopGeneration)
        {
            runtimeLoopRunning = false;
        }
    }

    private bool CanActivateForVariant(PlayerVariantState state, string expectedVariantId)
    {
        return CanRun(state.RoundId)
            && state.IsActive(currentRoundId)
            && string.Equals(state.Definition.VariantId, expectedVariantId, StringComparison.Ordinal)
            && players.ContainsKey(state.PlayerId)
            && GetPlayer(state.PlayerId) is { IsConnected: true, IsAlive: true };
    }

    private void HandleAbilityInput(Player player, long roundId, ActiveAbilitySlot slot)
    {
        if (!CanRun(roundId) || !players.TryGetValue(player.Id, out VariantRuntimeEntry? entry))
        {
            LogDebug(roundId, "AbilityRejected", $"Player={player.Id};Slot={slot};Reason=VariantUnavailable");
            return;
        }

        AbilityActivationResult result = abilityRuntime.TryActivate(entry.State, roundId, slot, Now, abilityRegistry);
        if (result.Activated)
        {
            LogInfo(roundId, "AbilityActivated", $"Player={player.Id};Variant={entry.State.Definition.VariantId};Ability={result.AbilityId};Slot={slot};Cooldown={result.CooldownRemaining:0.#}");
        }
        else
        {
            LogDebug(roundId, "AbilityRejected", $"Player={player.Id};Variant={entry.State.Definition.VariantId};Ability={result.AbilityId ?? "NONE"};Slot={slot};Reason={result.ReasonCode};Cooldown={result.CooldownRemaining:0.#}");
        }

        UpdateAbilityHud(entry, Now, force: true);
    }

    private void PublishIdentity(VariantRuntimeEntry entry, double now)
    {
        RoleVariantDefinition definition = entry.State.Definition;
        string passiveLines = definition.PassiveAbilities.Count == 0
            ? "被动技能：无"
            : "被动技能：\n" + string.Join("\n", definition.PassiveAbilities.Select(ability => ability.DisplayName));
        string activeLines = definition.ActiveAbilities.Count == 0
            ? "主动技能：无"
            : "主动技能：\n" + string.Join("\n", definition.ActiveAbilities.Select(ability =>
            {
                double remaining = entry.State.CooldownRemaining(ability.AbilityId, now);
                string status = remaining <= 0d ? "READY" : $"{Math.Ceiling(remaining):0}s";
                return $"[{(int)ability.Slot}] {ability.DisplayName} · {status}";
            }));
        string identity = $"{definition.HintIdentity}\n身份：{GetIdentityDescription(definition)}\n{activeLines}\n{passiveLines}";
        hud.Publish(
            entry.Player.Id,
            "M07",
            "identity",
            PlayerHudChannel.RoleIdentity,
            identity,
            priority: 60,
            durationSeconds: Math.Max(0d, entry.IdentityExpiresAt - now));
    }

    private void UpdateAbilityHud(VariantRuntimeEntry entry, double now, bool force = false)
    {
        if (now < entry.State.AssignedAt + IdentityHintDurationSeconds)
        {
            if (force)
            {
                PublishIdentity(entry, now);
            }

            return;
        }

        if (!force && entry.CompactHudPublished && now < entry.NextAbilityHudRefreshAt)
        {
            return;
        }

        List<string> lines = new List<string> { entry.State.Definition.HintIdentity };
        foreach (ActiveAbilityDefinition ability in entry.State.Definition.ActiveAbilities.OrderBy(ability => ability.Slot))
        {
            double remaining = entry.State.CooldownRemaining(ability.AbilityId, now);
            string status = remaining <= 0d ? "READY" : $"{Math.Ceiling(remaining):0}s";
            lines.Add($"[{(int)ability.Slot}] {ability.DisplayName}  {status}");
        }

        if (entry.State.Definition.ActiveAbilities.Count == 0)
        {
            lines.Add("主动技能：无");
        }

        if (entry.State.Definition.PassiveAbilities.Count > 0)
        {
            lines.Add("被动 · " + string.Join("、", entry.State.Definition.PassiveAbilities.Select(ability => ability.DisplayName)));
        }

        hud.Publish(entry.Player.Id, "M07", "abilities", PlayerHudChannel.ActiveAbilities, string.Join("\n", lines), priority: 30);
        entry.CompactHudPublished = true;
        entry.NextAbilityHudRefreshAt = now + 1d;
    }

    private static string GetIdentityDescription(RoleVariantDefinition definition)
    {
        return definition.Faction == RoleFaction.Chaos ? "Chaos 阵营开局职业" : "SCP Variant";
    }

    private static string FormatCooldowns(PlayerVariantState state, double now)
    {
        return string.Join(",", state.Definition.ActiveAbilities.Select(ability => $"{(int)ability.Slot}:{Math.Ceiling(state.CooldownRemaining(ability.AbilityId, now)):0}s"));
    }

    private static void RestoreVariantStats(VariantRuntimeEntry entry)
    {
        Player player = entry.Player;
        if (!player.IsConnected || !player.IsAlive
            || player.Role.Type.ToString() != entry.State.Definition.BaseRoleId
            || !entry.State.Definition.InitialHealth.HasValue)
        {
            return;
        }

        try
        {
            float currentHealth = player.Health;
            player.MaxHealth = entry.OriginalMaxHealth;
            player.Health = Math.Min(currentHealth, player.MaxHealth);
        }
        catch (Exception exception)
        {
            Log.Debug($"[EmergencyEvents][M07][RoundId={entry.State.RoundId}][StatCleanupFailed] Player={player.Id};Reason={exception.GetType().Name}");
        }
    }

    private void StopRuntimeLoopIfEmpty()
    {
        if (players.Count == 0 && runtimeLoopRunning)
        {
            Timing.KillCoroutines(runtimeHandle);
            runtimeLoopRunning = false;
            runtimeLoopGeneration++;
        }
    }

    private bool CanRun(long roundId)
    {
        return config.Enabled && currentRoundId != 0 && roundId == currentRoundId && isEmergencyEventsActive();
    }

    private static Player? GetPlayer(int playerId) => Player.Enumerable.FirstOrDefault(player => player.Id == playerId);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    private void LogDebug(long roundId, string reason, string message)
    {
        Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][{reason}] {message}");
    }

    private static void LogInfo(long roundId, string reason, string message)
    {
        Log.Info($"[EmergencyEvents][M07][RoundId={roundId}][{reason}] {message}");
    }

    private static void LogWarn(long roundId, string reason, string message)
    {
        Log.Warn($"[EmergencyEvents][M07][RoundId={roundId}][{reason}] {message}");
    }

    private sealed class VariantRuntimeEntry
    {
        public VariantRuntimeEntry(Player player, PlayerVariantState state)
        {
            Player = player;
            State = state;
        }

        public Player Player { get; }
        public PlayerVariantState State { get; }
        public float OriginalMaxHealth { get; set; }
        public double IdentityExpiresAt { get; set; }
        public bool CompactHudPublished { get; set; }
        public double NextAbilityHudRefreshAt { get; set; }
    }
}
