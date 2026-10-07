using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Scps;
using EmergencyEvents.RoleVariants.WorldEffects;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.API.Features.Items;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Scp079;
using Exiled.Events.EventArgs.Scp096;
using Exiled.Events.EventArgs.Scp173;
using MEC;
using PlayerRoles;
using Scp079HudTranslation = PlayerRoles.PlayableScps.Scp079.Scp079HudTranslation;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Attaches Phase 3 standard-SCP augmentations without taking ownership of SCP selection.</summary>
public sealed class ScpAugmentationRuntimeService : IAbilityHudStatusProvider
{
    private const string Scp049Id = "scp049.augmentation";
    private const string Scp0492Id = "scp0492.augmentation";
    private const string Scp079Id = "scp079.augmentation";
    private const string Scp096Id = "scp096.augmentation";
    private const string Scp106Id = "scp106.augmentation";
    private const string Scp173Id = "scp173.augmentation";
    private const string Scp0492CoordinationSource = "scp0492.coordination";

    private readonly RoleVariantConfig config;
    private readonly M07MovementModifierService movement;
    private readonly M07OwnedEffectService effects;
    private readonly M07ModifierLeaseService modifiers;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Func<long, bool> isRoundCurrent;
    private readonly WorldEffectRegistry worldEffectRegistry = new WorldEffectRegistry();
    private readonly WorldEffectService worldEffects;
    private readonly RoomVisualLeaseService roomVisuals = new RoomVisualLeaseService();
    private readonly Dictionary<int, string> attached = new Dictionary<int, string>();
    private readonly Dictionary<int, Scp096RageState> rageStates = new Dictionary<int, Scp096RageState>();
    private readonly Dictionary<int, Scp0492CoordinationState> coordinationStates = new Dictionary<int, Scp0492CoordinationState>();
    private readonly Dictionary<int, int> observed079Levels = new Dictionary<int, int>();
    private readonly Dictionary<int, ushort> ownedSidearmSerials = new Dictionary<int, ushort>();
    private readonly Scp049SuccessionState succession = new Scp049SuccessionState();
    private Room? roomBeingRegistered;
    private bool resolving173Collateral;
    private long roundId;
    private readonly Action<string, string> logInfo;
    private readonly Action<string, string> logWarn;

    public ScpAugmentationRuntimeService(
        RoleVariantConfig config,
        M07MovementModifierService movement,
        M07OwnedEffectService effects,
        M07ModifierLeaseService modifiers,
        Func<int, RoleFaction?> factionOverride,
        Func<long, bool> isRoundCurrent,
        Action<string, string> logInfo,
        Action<string, string> logWarn)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.movement = movement ?? throw new ArgumentNullException(nameof(movement));
        this.effects = effects ?? throw new ArgumentNullException(nameof(effects));
        this.modifiers = modifiers ?? throw new ArgumentNullException(nameof(modifiers));
        this.factionOverride = factionOverride ?? throw new ArgumentNullException(nameof(factionOverride));
        this.isRoundCurrent = isRoundCurrent ?? throw new ArgumentNullException(nameof(isRoundCurrent));
        this.logInfo = logInfo ?? throw new ArgumentNullException(nameof(logInfo));
        this.logWarn = logWarn ?? throw new ArgumentNullException(nameof(logWarn));
        worldEffects = new WorldEffectService(worldEffectRegistry);
        RegisterWorldEffects();
    }

    public IWorldEffectService WorldEffects => worldEffects;

    public event Action<WorldEffectInstance>? Scp049ContaminationActivated;

    public IReadOnlyList<RoleVariantDefinition> CreateDefinitions() => ScpAugmentationCatalog.Create(config);

    public void BeginRound(long expectedRoundId)
    {
        if (expectedRoundId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expectedRoundId));
        }

        CleanupRound(roundId, "RuntimeReset");
        roundId = expectedRoundId;
        succession.Reset();
        worldEffects.BeginRound(expectedRoundId);
    }

    public bool TryGetAugmentationId(RoleTypeId role, out string? variantId)
    {
        variantId = GetAugmentationId(role);
        return variantId is not null;
    }

    public void Register(AbilityRegistry abilityRegistry, Func<PlayerVariantState, string, bool> canActivate)
    {
        if (abilityRegistry is null || canActivate is null)
        {
            throw new ArgumentNullException(abilityRegistry is null ? nameof(abilityRegistry) : nameof(canActivate));
        }

        if (config.Scp049EnhancementEnabled && config.WorldEffectsEnabled)
        {
            abilityRegistry.Register(WorldEffectIds.Scp049Contamination, new Scp049ContaminationAbility(this, canActivate));
        }
    }

    public void OnAssigned(Player player, PlayerVariantState state)
    {
        string variantId = state.Definition.VariantId;
        attached[player.Id] = variantId;
        switch (variantId)
        {
            case Scp049Id:
                if (!effects.Acquire(player, "scp049.compassion", EffectType.Scp1344, intensity: 1, expiresAt: null))
                {
                    logWarn("CapabilityUnavailable", $"Player={player.Id};Variant={variantId};Capability=SCP1344Lease");
                }

                break;
            case Scp079Id:
                if (player.Role is Scp079Role computer)
                {
                    computer.Level = Math.Max(1, config.Scp079InitialLevel);
                    observed079Levels[player.Id] = computer.Level;
                }

                break;
            case Scp096Id:
                rageStates[player.Id] = new Scp096RageState();
                break;
            case Scp106Id:
                if (!movement.Set(player, "scp106.shoes", ScpAugmentationPolicy.Scp106MovementMultiplier(config.Scp106MoveSpeedBonus), expiresAt: null))
                {
                    logWarn("CapabilityUnavailable", $"Player={player.Id};Variant={variantId};Capability=FpcMovementModifier");
                }

                logWarn("CapabilityUnavailable", $"Player={player.Id};Variant={variantId};Capability=StaminaReduction;Status={ScpCapabilityStatus.UnsupportedByCurrentRole}");
                break;
            case Scp0492Id:
                coordinationStates[player.Id] = new Scp0492CoordinationState();
                TryGrantScp0492Sidearm(player);
                break;
        }

        logInfo("ScpAugmentationAttached", $"Player={player.Id};Variant={variantId};RoundId={state.RoundId}");
    }

    public void CleanupPlayer(int playerId, string reason)
    {
        if (!attached.TryGetValue(playerId, out string? variantId))
        {
            return;
        }

        attached.Remove(playerId);
        if (variantId == Scp049Id)
        {
            // Room effects outlive their owner. Only the player-bound ability lease ends here.
            effects.Release(playerId, "scp049.compassion");
        }

        if (variantId == Scp096Id)
        {
            movement.Release(playerId, "scp096.face_id");
            rageStates.Remove(playerId);
        }

        if (variantId == Scp106Id)
        {
            movement.Release(playerId, "scp106.shoes");
        }

        if (variantId == Scp079Id)
        {
            observed079Levels.Remove(playerId);
        }

        if (variantId == Scp0492Id)
        {
            movement.Release(playerId, Scp0492CoordinationSource);
            modifiers.Release(playerId, Scp0492CoordinationSource);
            coordinationStates.Remove(playerId);
            if (ownedSidearmSerials.TryGetValue(playerId, out ushort serial))
            {
                ownedSidearmSerials.Remove(playerId);
                Player? player = GetPlayer(playerId);
                if (player is { IsConnected: true })
                {
                    try
                    {
                        player.RemoveItem(serial, destroy: true);
                    }
                    catch (Exception exception)
                    {
                        logWarn("Scp0492SidearmCleanupFailed", $"Player={playerId};Serial={serial};Reason={exception.GetType().Name}");
                    }
                }
            }
        }

        logInfo("ScpAugmentationDetached", $"Player={playerId};Variant={variantId};Reason={reason}");
    }

    public void CleanupRound(long expectedRoundId, string reason)
    {
        if (roundId != 0 && expectedRoundId != 0 && roundId != expectedRoundId)
        {
            return;
        }

        foreach (int playerId in attached.Keys.ToArray())
        {
            CleanupPlayer(playerId, reason);
        }

        roomVisuals.Clear();
        succession.Reset();
        coordinationStates.Clear();
        rageStates.Clear();
        observed079Levels.Clear();
        ownedSidearmSerials.Clear();
        worldEffects.EndRound(worldEffects.CurrentRoundId, reason);
        long oldRoundId = roundId;
        roundId = 0;
        if (oldRoundId != 0)
        {
            logInfo("ScpAugmentationRuntimeCleanup", $"RoundId={oldRoundId};Reason={reason}");
        }
    }

    public void Tick(long expectedRoundId, double now)
    {
        if (expectedRoundId <= 0 || expectedRoundId != roundId || !isRoundCurrent(expectedRoundId))
        {
            return;
        }

        worldEffects.Tick(expectedRoundId, now);
        foreach (KeyValuePair<int, string> pair in attached.ToArray())
        {
            int playerId = pair.Key;
            string variantId = pair.Value;
            Player? player = GetPlayer(playerId);
            if (player is not { IsConnected: true, IsAlive: true } || player.Role.Type.ToString() != BaseRoleFor(variantId))
            {
                continue;
            }

            if (variantId == Scp079Id && player.Role is Scp079Role computer)
            {
                int level = computer.Level;
                if (!observed079Levels.TryGetValue(playerId, out int previous) || previous != level)
                {
                    observed079Levels[playerId] = level;
                    logInfo("Scp079LevelReevaluated", $"Player={playerId};Level={level};RoomBlackoutFreeAt4={level >= 4};AreaCostHalfAt5={level >= 5};UnlimitedRoomBlackoutCount={ScpAugmentationPolicy.Scp079UnlimitedRoomBlackoutCountCapability}");
                }
            }

            if (variantId == Scp0492Id && coordinationStates.TryGetValue(playerId, out Scp0492CoordinationState? state)
                && !state.IsActive(expectedRoundId, now))
            {
                movement.Release(playerId, Scp0492CoordinationSource);
                modifiers.Release(playerId, Scp0492CoordinationSource);
                coordinationStates.Remove(playerId);
            }
        }
    }

    public bool IsCurrentAugmentation(Player player, string variantId, long expectedRoundId)
    {
        return player is { IsConnected: true, IsAlive: true }
            && expectedRoundId == roundId
            && isRoundCurrent(expectedRoundId)
            && attached.TryGetValue(player.Id, out string? current)
            && string.Equals(current, variantId, StringComparison.Ordinal);
    }

    public bool TryActivateContamination(PlayerVariantState state, double now, out string reasonCode)
    {
        if (!IsCurrentPlayerVariant(state, Scp049Id))
        {
            reasonCode = "VariantUnavailable";
            return false;
        }

        Player? player = GetPlayer(state.PlayerId);
        Room? room = player?.CurrentRoom;
        if (room is null || room.Identifier is null)
        {
            reasonCode = "RoomUnavailable";
            return false;
        }

        if (room.Zone is ZoneType.Surface or ZoneType.Other or ZoneType.Unspecified)
        {
            reasonCode = "UnsupportedSurface";
            return false;
        }

        WorldEffectScope scope;
        try
        {
            scope = WorldEffectScope.ForRoom(room.Identifier.ToString());
        }
        catch
        {
            reasonCode = "RoomUnavailable";
            return false;
        }

        if (worldEffects.GetEffects(scope).Any(effect => effect.EffectId == WorldEffectIds.Scp049Contamination && effect.IsActive))
        {
            reasonCode = "RoomAlreadyContaminated";
            return false;
        }

        roomBeingRegistered = room;
        try
        {
            bool registered = worldEffects.TryRegister(
                state.RoundId,
                WorldEffectIds.Scp049Contamination,
                scope,
                state.PlayerId,
                Scp049Id,
                now,
                now + config.Scp049ContaminationDurationSeconds,
                out WorldEffectInstance? instance,
                out reasonCode);
            if (!registered || instance is null)
            {
                logWarn("Scp049ContaminationRejected", $"Player={state.PlayerId};Room={scope};Reason={reasonCode}");
                return false;
            }

            logInfo("Scp049ContaminationActivated", $"Player={state.PlayerId};Instance={instance.InstanceId};Room={scope.ScopeId};Duration={config.Scp049ContaminationDurationSeconds:0.#}");
            PublishContaminationActivated(instance);
            reasonCode = "Activated";
            return true;
        }
        finally
        {
            roomBeingRegistered = null;
        }
    }

    public void OnContaminationActivated(WorldEffectInstance instance, double now)
    {
        if (!config.Scp0492EnhancementEnabled || instance.RoundId != roundId || !instance.IsActive)
        {
            return;
        }

        foreach (Player player in Player.Enumerable)
        {
            try
            {
                if (!player.IsConnected || !player.IsAlive || player.Role.Type != RoleTypeId.Scp0492)
                {
                    continue;
                }

                Scp0492CoordinationState state = new Scp0492CoordinationState();
                state.Refresh(roundId, now, config.Scp0492CoordinationDurationSeconds);
                coordinationStates[player.Id] = state;
                double expiresAt = now + config.Scp0492CoordinationDurationSeconds;
                movement.Set(player, Scp0492CoordinationSource, 1d + config.Scp0492CoordinationMoveSpeedBonus, expiresAt);
                modifiers.SetMultiplier(player.Id, Scp0492CoordinationSource, VariantModifierKind.DamageOutput, 1d + config.Scp0492CoordinationDamageBonus, expiresAt);
            }
            catch (Exception exception)
            {
                logWarn("Scp0492CoordinationFailed", $"Player={player.Id};Instance={instance.InstanceId};Reason={exception.GetType().Name}");
            }
        }
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        string? status = GetHudStatus(playerId, now);
        return string.IsNullOrWhiteSpace(status) ? Array.Empty<string>() : new[] { status! };
    }

    public string? GetHudStatus(int playerId, double now)
    {
        if (!attached.TryGetValue(playerId, out string? variantId))
        {
            return null;
        }

        switch (variantId)
        {
            case Scp079Id:
                return GetPlayer(playerId)?.Role is Scp079Role role
                    ? $"等级 {role.Level} · 正向经验 +{config.Scp079AdditionalExperience} · 能耗 -{(1d - config.Scp079PowerConsumptionMultiplier) * 100d:0.#}% · 等级 4 房间关灯次数仍受原生上限限制"
                    : null;
            case Scp106Id:
                return $"移动速度 +{config.Scp106MoveSpeedBonus * 100d:0.#}% · 耐力消耗：当前角色不支持该效果";
            case Scp096Id:
                return rageStates.TryGetValue(playerId, out Scp096RageState? rage) ? (rage.IsRaging ? "状态 · 狂怒加速" : "状态 · 平静") : null;
            case Scp0492Id:
                string sidearm = ownedSidearmSerials.ContainsKey(playerId) ? "专属手枪 · 已发放" : "专属手枪 · 不可用";
                string coordinationStatus = coordinationStates.TryGetValue(playerId, out Scp0492CoordinationState? coordination) && coordination.IsActive(roundId, now)
                    ? $"作战协同 · {Math.Ceiling(coordination.Remaining(roundId, now)):0}s"
                    : "作战协同 · 未激活";
                return sidearm + " · " + coordinationStatus;
            case Scp049Id:
                WorldEffectInstance? contamination = worldEffects.GetEffectsByOwner(playerId).FirstOrDefault(effect => effect.EffectId == WorldEffectIds.Scp049Contamination);
                return contamination?.ExpiresAt is double expiresAt
                    ? $"疫病弥漫 · 房间污染 {Math.Ceiling(Math.Max(0d, expiresAt - now)):0}s"
                    : "疫病弥漫 · 房间污染 未激活";
            default:
                return null;
        }
    }

    public IReadOnlyList<string> GetDiagnostics(double now)
    {
        List<string> result = new List<string>();
        foreach (KeyValuePair<int, string> pair in attached.OrderBy(pair => pair.Key))
        {
            int playerId = pair.Key;
            string variantId = pair.Value;
            string state = variantId == Scp0492Id && coordinationStates.TryGetValue(playerId, out Scp0492CoordinationState? coordination)
                ? $";CoordinationRemaining={coordination.Remaining(roundId, now):0.#}"
                : string.Empty;
            if (variantId == Scp079Id && GetPlayer(playerId)?.Role is Scp079Role computer)
            {
                state += $";Level={computer.Level};RoomBlackoutCapacity={computer.BlackoutCapacity};RoomCountApi=read-only";
            }

            result.Add($"Player={playerId};Augmentation={variantId}{state}");
        }

        foreach (WorldEffectInstance effect in worldEffects.GetAllEffects())
        {
            result.Add(FormatEffect(effect, now));
        }

        result.Add($"Scp049SuccessionGeneration={succession.Generation};Pending={succession.HasPendingDeath};ActiveWorldEffects={worldEffects.ActiveEffectCount}");
        return result.AsReadOnly();
    }

    public void Handle096Enraging(EnragingEventArgs ev)
    {
        if (ev?.Player is null || !ev.IsAllowed || !IsCurrentAugmentation(ev.Player, Scp096Id, roundId))
        {
            return;
        }

        if (!rageStates.TryGetValue(ev.Player.Id, out Scp096RageState? state))
        {
            state = new Scp096RageState();
            rageStates[ev.Player.Id] = state;
        }

        if (state.TryBeginRage())
        {
            movement.Set(ev.Player, "scp096.face_id", 1d + config.Scp096RageMoveSpeedBonus, expiresAt: null);
            logInfo("Scp096RageStarted", $"Player={ev.Player.Id};MoveMultiplier={1d + config.Scp096RageMoveSpeedBonus:0.##}");
        }
    }

    public void Handle096CalmingDown(CalmingDownEventArgs ev)
    {
        if (ev?.Player is null || !ev.IsAllowed || !rageStates.TryGetValue(ev.Player.Id, out Scp096RageState? state) || !state.EndRage())
        {
            return;
        }

        movement.Release(ev.Player.Id, "scp096.face_id");
        logInfo("Scp096RageEnded", $"Player={ev.Player.Id}");
    }

    public void Handle079Experience(GainingExperienceEventArgs ev)
    {
        if (ev is null || ev.Player is null || !IsCurrentAugmentation(ev.Player, Scp079Id, roundId))
        {
            return;
        }

        if (ev.IsAllowed && ev.Amount > 0 && ev.GainType != Scp079HudTranslation.ExpGainAdminCommand)
        {
            ev.Amount = ScpAugmentationPolicy.ApplyScp079ExperienceBonus(
                ev.Amount,
                ev.IsAllowed,
                isAdminGrant: false,
                config.Scp079AdditionalExperience);
        }
    }

    public void Handle079LevelChanged(GainingLevelEventArgs ev)
    {
        if (ev?.Player is null || !IsCurrentAugmentation(ev.Player, Scp079Id, roundId))
        {
            return;
        }

        logInfo("Scp079LevelReevaluated", $"Player={ev.Player.Id};NewLevel={ev.NewLevel};RoomBlackoutFreeAt4={ev.NewLevel >= 4};AreaCostHalfAt5={ev.NewLevel >= 5};UnlimitedRoomBlackoutCount={ScpAugmentationPolicy.Scp079UnlimitedRoomBlackoutCountCapability}");
    }

    public void Handle079ChangingCamera(ChangingCameraEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.CameraSwitch);
    public void Handle079InteractingTesla(InteractingTeslaEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.Other);
    public void Handle079TriggeringDoor(TriggeringDoorEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.DoorInteraction);
    public void Handle079ElevatorTeleporting(ElevatorTeleportingEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.Other);
    public void Handle079Pinging(PingingEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.Other);
    public void Handle079RoomBlackout(RoomBlackoutEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.RoomBlackout);
    public void Handle079ZoneBlackout(ZoneBlackoutEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.AreaBlackout);
    public void Handle079LockingDown(LockingDownEventArgs ev) => Apply079Cost(ev, ev?.Player, Scp079AbilityKind.AreaLockdown);

    public void Handle173Blinking(BlinkingEventArgs ev)
    {
        if (ev?.Player is null || !ev.IsAllowed || !IsCurrentAugmentation(ev.Player, Scp173Id, roundId))
        {
            return;
        }

        ev.BlinkCooldown = (float)ScpAugmentationPolicy.Get173BlinkCooldown(ev.BlinkCooldown, config.Scp173BlinkCooldownMultiplier);
    }

    public void Handle173DamagingDoor(DamagingDoorEventArgs ev)
    {
        if (ev?.Player is null || !IsCurrentAugmentation(ev.Player, Scp173Id, roundId)
            || ev.Door is not BreakableDoor door
            || !ScpAugmentationPolicy.CanBoost173DoorDamage(ev.IsAllowed, door.IsBreakable, door.IsDestroyed))
        {
            return;
        }

        // Keep the vanilla collision damage path and its door-specific damage policy.
        ev.Damage = Math.Max(ev.Damage, door.Health);
    }

    public void HandlePlayerDied(DiedEventArgs ev,Vector3? deathPosition)
    {
        if (ev is null || ev.Player is null || !isRoundCurrent(roundId))
        {
            return;
        }

        if (deathPosition.HasValue) Handle173Collateral(ev,deathPosition.Value);
        // ChangingRole may detach the augmentation before the Died callback reaches
        // this service. The old role on the death event is the authoritative fact.
        if (ev.TargetOldRole == RoleTypeId.Scp049 && config.Scp049EnhancementEnabled && config.Scp0492EnhancementEnabled)
        {
            BeginSuccession(ev.Player.Id);
        }
    }

    public void HandleShooting(ShootingEventArgs ev)
    {
        if (ev?.Player is null || !ev.IsAllowed || !ownedSidearmSerials.TryGetValue(ev.Player.Id, out ushort serial)
            || ev.Item is null || ev.Item.Serial != serial || !IsCurrentAugmentation(ev.Player, Scp0492Id, roundId))
        {
            return;
        }

        try
        {
            // Reserve ammo is shared by the matching ammo family in SCP:SL. Only firing the owned COM-15 replenishes it.
            ev.Player.AddAmmo(AmmoType.Nato9, 1);
        }
        catch (Exception exception)
        {
            logWarn("Scp0492AmmoRefillFailed", $"Player={ev.Player.Id};Serial={serial};Reason={exception.GetType().Name}");
        }
    }

    public void HandleDroppingItem(DroppingItemEventArgs ev)
    {
        if (ev?.Player is not null && ev.Item is not null
            && ownedSidearmSerials.TryGetValue(ev.Player.Id, out ushort serial) && ev.Item.Serial == serial)
        {
            ev.IsAllowed = false;
        }
    }

    private void RegisterWorldEffects()
    {
        worldEffectRegistry.Register(new WorldEffectDefinition(
            WorldEffectIds.Scp049Contamination,
            WorldEffectTag.Biohazard | WorldEffectTag.Contamination | WorldEffectTag.RoomPersistent | WorldEffectTag.Scp049 | WorldEffectTag.Cleanseable,
            isCleanseable: true,
            uniquePerScope: true,
            factory: instance =>
            {
                TrySetContaminationColor(instance);
                return new Scp049ContaminationEffect(
                    instance,
                    roomBeingRegistered ?? throw new InvalidOperationException("Room registration context is missing."),
                    roomVisuals,
                    factionOverride,
                    Math.Max(0.1d, config.Scp049ContaminationTickIntervalSeconds),
                    Math.Max(0d, config.Scp049ContaminationDamage),
                    (reason, message) => logWarn(reason, message));
            }));
        worldEffects.EffectRegistered += instance => logInfo("WorldEffectRegistered", FormatEffect(instance, Now));
        worldEffects.EffectCleaned += (instance, reason) => logInfo(
            reason.StartsWith("Cleansed:", StringComparison.Ordinal) ? "WorldEffectCleansed" : reason == WorldEffectCleanupKind.Expired.ToString() ? "WorldEffectExpired" : "WorldEffectCleanup",
            $"Effect={instance.EffectId};Instance={instance.InstanceId};Room={instance.Scope.ScopeId};Reason={reason}");
    }

    private void TrySetContaminationColor(WorldEffectInstance instance)
    {
        if (!config.Scp049RoomVisualEnabled)
        {
            return;
        }

        Room? room = roomBeingRegistered;
        if (room is null)
        {
            return;
        }

        UnityEngine.Color tint = new UnityEngine.Color(
            config.Scp049ContaminationLightRed,
            config.Scp049ContaminationLightGreen,
            config.Scp049ContaminationLightBlue,
            1f);
        if (roomVisuals.TryAcquire(instance.InstanceId, room, tint))
        {
            return;
        }

        logWarn("CapabilityUnavailable", $"Effect={instance.EffectId};Instance={instance.InstanceId};Capability=RoomVisualLease;GameplayActive=true");
    }

    private void PublishContaminationActivated(WorldEffectInstance instance)
    {
        Delegate[]? handlers = Scp049ContaminationActivated?.GetInvocationList();
        if (handlers is null)
        {
            return;
        }

        foreach (Delegate handler in handlers)
        {
            try
            {
                ((Action<WorldEffectInstance>)handler)(instance);
            }
            catch (Exception exception)
            {
                // A consumer failure must not undo a registered room effect or prevent
                // AbilityRuntime from starting the successful activation cooldown.
                logWarn("Scp049ContaminationConsumerFailed", $"Instance={instance.InstanceId};Reason={exception.GetType().Name}");
            }
        }
    }

    private void Apply079Cost<TEvent>(TEvent? ev, Player? player, Scp079AbilityKind ability)
        where TEvent : class
    {
        if (ev is null || player is null || !IsCurrentAugmentation(player, Scp079Id, roundId))
        {
            return;
        }

        float normalCost;
        Action<float> apply;
        switch (ev)
        {
            case ChangingCameraEventArgs camera:
                normalCost = camera.AuxiliaryPowerCost;
                apply = value => camera.AuxiliaryPowerCost = value;
                break;
            case InteractingTeslaEventArgs tesla:
                normalCost = tesla.AuxiliaryPowerCost;
                apply = value => tesla.AuxiliaryPowerCost = value;
                break;
            case TriggeringDoorEventArgs door:
                normalCost = door.AuxiliaryPowerCost;
                apply = value => door.AuxiliaryPowerCost = value;
                break;
            case ElevatorTeleportingEventArgs elevator:
                normalCost = elevator.AuxiliaryPowerCost;
                apply = value => elevator.AuxiliaryPowerCost = value;
                break;
            case PingingEventArgs ping:
                normalCost = ping.AuxiliaryPowerCost;
                apply = value => ping.AuxiliaryPowerCost = value;
                break;
            case RoomBlackoutEventArgs roomBlackout:
                normalCost = roomBlackout.AuxiliaryPowerCost;
                apply = value => roomBlackout.AuxiliaryPowerCost = value;
                break;
            case ZoneBlackoutEventArgs zoneBlackout:
                normalCost = zoneBlackout.AuxiliaryPowerCost;
                apply = value => zoneBlackout.AuxiliaryPowerCost = value;
                break;
            case LockingDownEventArgs lockdown:
                normalCost = lockdown.AuxiliaryPowerCost;
                apply = value => lockdown.AuxiliaryPowerCost = value;
                break;
            default:
                return;
        }

        int level = player.Role is Scp079Role role ? role.Level : 0;
        double adjusted;
        if (level >= 5 && ability is Scp079AbilityKind.AreaBlackout or Scp079AbilityKind.AreaLockdown)
        {
            adjusted = normalCost * config.Scp079Level5AreaCostMultiplier;
        }
        else if (level >= 4 && ability == Scp079AbilityKind.RoomBlackout)
        {
            adjusted = 0d;
        }
        else
        {
            adjusted = normalCost * Math.Max(0d, Math.Min(1d, config.Scp079PowerConsumptionMultiplier));
        }

        apply((float)Math.Max(0d, adjusted));
    }

    private void Handle173Collateral(DiedEventArgs ev,Vector3 deathPosition)
    {
        if (resolving173Collateral || ev.Attacker is null || ev.Attacker.Role.Type != RoleTypeId.Scp173
            || !IsCurrentAugmentation(ev.Attacker, Scp173Id, roundId)
            || DamageTypeExtensions.GetDamageType(ev.DamageHandler) != DamageType.Scp173
            || !IsHumanFaction(ev.TargetOldRole.ToString(), ev.Player.Id))
        {
            return;
        }

        Vector3 origin = deathPosition;
        int primaryId = ev.Player.Id;
        HashSet<int> damaged = new HashSet<int>();
        resolving173Collateral = true;
        try
        {
            foreach (Player target in Player.Enumerable)
            {
                if (target.Id == primaryId || !target.IsConnected || !target.IsAlive || !damaged.Add(target.Id))
                {
                    continue;
                }

                double distance = Vector3.Distance(origin, target.Position);
                bool hostile = !AreAllies(ev.Attacker, target);
                bool human = IsHumanFaction(target.Role.Type.ToString(), target.Id);
                if (!ScpAugmentationPolicy.Is173CollateralTarget(distance, config.Scp173CollateralRadiusMeters, false, target.IsAlive, human, hostile))
                {
                    continue;
                }

                float damage = (float)ScpAugmentationPolicy.Get173CollateralDamage(target.Health, config.Scp173CollateralCurrentHealthFraction);
                if (damage > 0f)
                {
                    target.Hurt(damage, DamageType.Scp173, "scp173.collateral");
                }
            }
        }
        catch (Exception exception)
        {
            logWarn("Scp173CollateralFailed", $"Primary={primaryId};Reason={exception.GetType().Name}");
        }
        finally
        {
            resolving173Collateral = false;
        }
    }

    private void BeginSuccession(int dead049PlayerId)
    {
        if (!succession.TryBeginDeath())
        {
            return;
        }

        Scp0492SuccessionCandidate? selected = Select0492Candidate(excludePlayerId: null);
        if (selected is null)
        {
            succession.CancelPendingDeath();
            logInfo("Scp049SuccessionNoCandidate", $"Dead049={dead049PlayerId};Generation={succession.Generation}");
            return;
        }

        logInfo("Scp049SuccessionSelected", $"Dead049={dead049PlayerId};Candidate={selected.PlayerId};HP={selected.CurrentHealth:0.#};Generation={succession.Generation + 1}");
        long expectedRoundId = roundId;
        Timing.CallDelayed(0.1f, () =>
        {
            if (expectedRoundId != roundId || !isRoundCurrent(expectedRoundId) || !succession.HasPendingDeath)
            {
                succession.CancelPendingDeath();
                return;
            }

            Player? candidate = GetPlayer(selected.PlayerId);
            if (!IsEligible0492(candidate))
            {
                Scp0492SuccessionCandidate? retry = Select0492Candidate(selected.PlayerId);
                if (retry is null)
                {
                    succession.CancelPendingDeath();
                    logInfo("Scp049SuccessionNoCandidate", $"Dead049={dead049PlayerId};LostCandidate={selected.PlayerId};Retry=Exhausted");
                    return;
                }

                candidate = GetPlayer(retry.PlayerId);
                logInfo("Scp049SuccessionSelected", $"Dead049={dead049PlayerId};Candidate={retry.PlayerId};HP={retry.CurrentHealth:0.#};Retry=1");
            }

            if (candidate is null)
            {
                succession.CancelPendingDeath();
                return;
            }

            double inheritedHealth = succession.GetNextInheritanceStartHealth(config.Scp049InitialHealth, config.Scp049SuccessionMinimumHealth);
            try
            {
                candidate.Role.Set(RoleTypeId.Scp049, SpawnReason.ForceClass);
                if (candidate.Role.Type != RoleTypeId.Scp049 || !candidate.IsAlive)
                {
                    succession.CancelPendingDeath();
                    return;
                }

                // AssignVariant applies the default profile max health. This inheritance start health deliberately wins afterwards.
                if (!AttachById(candidate, Scp049Id, expectedRoundId))
                {
                    candidate.Role.Set(RoleTypeId.Scp0492, SpawnReason.ForceClass);
                    succession.CancelPendingDeath();
                    return;
                }

                candidate.MaxHealth = (float)inheritedHealth;
                candidate.Health = (float)inheritedHealth;
                if (!succession.Commit(inheritedHealth))
                {
                    logWarn("Scp049SuccessionCommitRejected", $"Candidate={candidate.Id};HP={inheritedHealth:0.#}");
                    return;
                }

                logInfo("Scp049SuccessionCommitted", $"Player={candidate.Id};Generation={succession.Generation};StartHP={inheritedHealth:0.#}");
            }
            catch (Exception exception)
            {
                succession.CancelPendingDeath();
                logWarn("Scp049SuccessionFailed", $"Candidate={candidate.Id};Reason={exception.GetType().Name}");
            }
        });
    }

    private bool AttachById(Player player, string variantId, long expectedRoundId)
    {
        // The manager performs the actual assignment so that slots, HUD and all owned leases use one runtime path.
        return AttachRequested?.Invoke(player, variantId, expectedRoundId) == true;
    }

    public Func<Player, string, long, bool>? AttachRequested { get; set; }

    private Scp0492SuccessionCandidate? Select0492Candidate(int? excludePlayerId)
    {
        return Scp049SuccessionPolicy.SelectCandidate(Player.Enumerable
            .Where(player => (!excludePlayerId.HasValue || player.Id != excludePlayerId.Value) && IsEligible0492(player))
            .Select(player => new Scp0492SuccessionCandidate(
                player.Id,
                player.Health,
                player.IsAlive,
                player.IsConnected,
                FactionIdentity.Resolve(player.Role.Type.ToString(), factionOverride(player.Id)) == RoleFaction.Scp)));
    }

    private bool IsEligible0492(Player? player)
    {
        return player is { IsConnected: true, IsAlive: true }
            && player.Role.Type == RoleTypeId.Scp0492
            && FactionIdentity.Resolve(player.Role.Type.ToString(), factionOverride(player.Id)) == RoleFaction.Scp;
    }

    private bool IsCurrentPlayerVariant(PlayerVariantState state, string variantId)
    {
        return state.RoundId == roundId
            && isRoundCurrent(state.RoundId)
            && state.IsActive(roundId)
            && state.Definition.VariantId == variantId
            && attached.TryGetValue(state.PlayerId, out string? current)
            && current == variantId;
    }

    private bool IsHumanFaction(string roleId, int playerId)
    {
        RoleFaction faction = FactionIdentity.Resolve(roleId, factionOverride(playerId));
        return faction is RoleFaction.Foundation or RoleFaction.Chaos or RoleFaction.ClassD;
    }

    private bool AreAllies(Player left, Player right)
    {
        return FactionIdentity.AreAllies(
            left.Role.Type.ToString(), factionOverride(left.Id),
            right.Role.Type.ToString(), factionOverride(right.Id));
    }

    private void TryGrantScp0492Sidearm(Player player)
    {
        try
        {
            Item? firearm = player.AddItem(ItemType.GunCOM15);
            if (firearm is null || !player.Items.Any(item => item.Serial == firearm.Serial))
            {
                logWarn("CapabilityUnavailable", $"Player={player.Id};Variant={Scp0492Id};Capability=Sidearm;Status=UnsupportedByCurrentRole");
                return;
            }

            ownedSidearmSerials[player.Id] = firearm.Serial;
            player.AddAmmo(AmmoType.Nato9, 30);
            logInfo("Scp0492SidearmGranted", $"Player={player.Id};Item=GunCOM15;Serial={firearm.Serial};Ammo=Nato9;Reserve=30;LiveServerProbe=Unavailable");
        }
        catch (Exception exception)
        {
            logWarn("CapabilityUnavailable", $"Player={player.Id};Variant={Scp0492Id};Capability=Sidearm;Reason={exception.GetType().Name}");
        }
    }

    private static string? GetAugmentationId(RoleTypeId role) => role switch
    {
        RoleTypeId.Scp049 => Scp049Id,
        RoleTypeId.Scp079 => Scp079Id,
        RoleTypeId.Scp096 => Scp096Id,
        RoleTypeId.Scp106 => Scp106Id,
        RoleTypeId.Scp173 => Scp173Id,
        RoleTypeId.Scp0492 => Scp0492Id,
        _ => null,
    };

    private static string BaseRoleFor(string variantId) => variantId switch
    {
        Scp049Id => "Scp049",
        Scp079Id => "Scp079",
        Scp096Id => "Scp096",
        Scp106Id => "Scp106",
        Scp173Id => "Scp173",
        Scp0492Id => "Scp0492",
        _ => string.Empty,
    };

    private static string FormatEffect(WorldEffectInstance instance, double now)
    {
        double remaining = instance.ExpiresAt.HasValue ? Math.Max(0d, instance.ExpiresAt.Value - now) : double.PositiveInfinity;
        return $"WorldEffect={instance.EffectId};InstanceId={instance.InstanceId};Room={instance.Scope.ScopeId};Owner={instance.OwnerPlayerId?.ToString() ?? "NONE"};Tags={instance.Tags};Remaining={(double.IsInfinity(remaining) ? "INF" : remaining.ToString("0.#"))}";
    }

    private static Player? GetPlayer(int playerId) => Player.Enumerable.FirstOrDefault(player => player.Id == playerId);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    private sealed class Scp049ContaminationAbility : IActiveAbilityBehavior
    {
        private readonly ScpAugmentationRuntimeService owner;
        private readonly Func<PlayerVariantState, string, bool> canActivate;

        public Scp049ContaminationAbility(ScpAugmentationRuntimeService owner, Func<PlayerVariantState, string, bool> canActivate)
        {
            this.owner = owner;
            this.canActivate = canActivate;
        }

        public bool CanActivate(PlayerVariantState state, double now, out string reasonCode)
        {
        if (!owner.config.WorldEffectsEnabled || !canActivate(state, Scp049Id))
            {
                reasonCode = "VariantUnavailable";
                return false;
            }

            return owner.CanActivateContamination(state, out reasonCode);
        }

        public bool Activate(PlayerVariantState state, double now, out string reasonCode) => owner.TryActivateContamination(state, now, out reasonCode);
    }

    private bool CanActivateContamination(PlayerVariantState state, out string reasonCode)
    {
        if (!IsCurrentPlayerVariant(state, Scp049Id))
        {
            reasonCode = "VariantUnavailable";
            return false;
        }

        Player? player = GetPlayer(state.PlayerId);
        Room? room = player?.CurrentRoom;
        if (room is null || room.Identifier is null)
        {
            reasonCode = "RoomUnavailable";
            return false;
        }

        if (room.Zone is ZoneType.Surface or ZoneType.Other or ZoneType.Unspecified)
        {
            reasonCode = "UnsupportedSurface";
            return false;
        }

        WorldEffectScope scope = WorldEffectScope.ForRoom(room.Identifier.ToString());
        if (worldEffects.GetEffects(scope).Any(effect => effect.EffectId == WorldEffectIds.Scp049Contamination && effect.IsActive))
        {
            reasonCode = "RoomAlreadyContaminated";
            return false;
        }

        reasonCode = "Available";
        return true;
    }
}
