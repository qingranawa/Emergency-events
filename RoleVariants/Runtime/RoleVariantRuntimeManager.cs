using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Scps;
using EmergencyEvents.RoleVariants.WorldEffects;
using Exiled.API.Features;
using Exiled.API.Extensions;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;
using EmergencyEvents.RoleVariants.Validation;

namespace EmergencyEvents.RoleVariants.Runtime;

public sealed class RoleVariantRuntimeManager
{
    private const float RuntimeIntervalSeconds = 0.25f;
    private readonly RoleVariantConfig config;
    private readonly SharedPlayerHudService hud;
    private readonly Func<bool> isEmergencyEventsActive;
    private readonly RoleVariantRegistry definitions = new RoleVariantRegistry();
    private readonly Dictionary<int, VariantRuntimeEntry> players = new Dictionary<int, VariantRuntimeEntry>();
    private readonly AbilityRegistry abilityRegistry = new AbilityRegistry();
    private readonly AbilityRuntime abilityRuntime = new AbilityRuntime();
    private readonly Scp939PassiveAbilityService passiveAbilities;
    private readonly Scp939ActiveAbilityService activeAbilities;
    private readonly M07MovementModifierService movementModifiers = new M07MovementModifierService();
    private readonly M07OwnedEffectService ownedEffects = new M07OwnedEffectService();
    private readonly M07ModifierLeaseService modifierLeases = new M07ModifierLeaseService();
    private readonly ResearchScpItemPool researchItems;
    private readonly DClassVariantRuntimeService dClassAbilities;
    private readonly ScientistVariantRuntimeService scientistAbilities;
    private readonly ScpAugmentationRuntimeService scpAugmentations;
    private readonly AbilityBindingService bindings = new AbilityBindingService();
    private readonly VariantBadgeService badges;
    private CoroutineHandle runtimeHandle;
    private bool runtimeLoopRunning;
    private long runtimeLoopGeneration;
    private long currentRoundId;
    private readonly ValidationObservationStore validationObservations = new ValidationObservationStore();
    private readonly PendingDeathContexts<Vector3> deaths = new PendingDeathContexts<Vector3>();

    public RoleVariantRuntimeManager(RoleVariantConfig config, SharedPlayerHudService hud, Func<bool> isEmergencyEventsActive)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.hud = hud ?? throw new ArgumentNullException(nameof(hud));
        this.isEmergencyEventsActive = isEmergencyEventsActive ?? throw new ArgumentNullException(nameof(isEmergencyEventsActive));
        hud.DiagnosticsEnabled=()=>config.ValidationDiagnosticsEnabled;
        bindings.InputObserved=(playerId,roundId,settingId,slot,at)=>validationObservations.Record(config.ValidationDiagnosticsEnabled,playerId,"SSSReceived",
            $"RoundId={roundId};Slot={slot};ReceivedSettingId={settingId};PressEdgeAt={at:0.###}");
        badges = new VariantBadgeService(GetFactionOverride,()=>config.ValidationDiagnosticsEnabled);
        passiveAbilities = new Scp939PassiveAbilityService(config, ownedEffects, GetFactionOverride);
        activeAbilities = new Scp939ActiveAbilityService(config, ownedEffects, GetFactionOverride);
        researchItems = new ResearchScpItemPool(config.ResearchScp207Enabled, config.ResearchScp018Enabled, config.ResearchScp268Enabled, config.ResearchScp1853Enabled);
        dClassAbilities = new DClassVariantRuntimeService(
            config,
            hud,
            movementModifiers,
            ownedEffects,
            modifierLeases,
            researchItems,
            new ProductionRandomSource(),
            GetFactionOverride,
            roundId => CanRun(roundId));
        scientistAbilities = new ScientistVariantRuntimeService(
            config,
            hud,
            movementModifiers,
            ownedEffects,
            modifierLeases,
            researchItems,
            new ProductionRandomSource(),
            GetFactionOverride,
            roundId => CanRun(roundId));
        scientistAbilities.HudRefreshRequested = playerId =>
        {
            if (CanRun(currentRoundId) && players.TryGetValue(playerId,out VariantRuntimeEntry? entry)) UpdateAbilityHud(entry,Now,force: true);
        };
        scpAugmentations = new ScpAugmentationRuntimeService(
            config,
            movementModifiers,
            ownedEffects,
            modifierLeases,
            GetFactionOverride,
            roundId => CanRun(roundId),
            (reason, message) => LogInfo(currentRoundId, reason, message),
            (reason, message) => LogWarn(currentRoundId, reason, message));
        scpAugmentations.AttachRequested = AssignVariant;
        scpAugmentations.Scp049ContaminationActivated += instance => scpAugmentations.OnContaminationActivated(instance, Now);
        RegisterDefinitions();
        RegisterBehaviors();
    }

    public long CurrentRoundId => currentRoundId;

    public bool IsActive => currentRoundId > 0 && config.Enabled && isEmergencyEventsActive();

    public int ActiveVariantCount => players.Count;

    public IWorldEffectService WorldEffects => scpAugmentations.WorldEffects;

    public IReadOnlyList<string> GetDiagnostics()
    {
        double now = Now;
        List<string> diagnostics = players.Values
            .OrderBy(entry => entry.State.PlayerId)
            .Select(entry =>
            {
                RoleVariantDefinition definition = entry.State.Definition;
                RoleFaction faction = GetFactionOverride(entry.State.PlayerId) ?? definition.Faction;
                string slots = string.Join(",", definition.ActiveAbilities.OrderBy(ability => ability.Slot).Select(ability => $"{(int)ability.Slot}:{ability.AbilityId}"));
                string badge = definition.Badge is null
                    ? "NONE"
                    : $"{definition.Badge.Visibility}/Overhead={definition.Badge.ShowOverhead}/PlayerList={definition.Badge.ShowInPlayerList}";
                return $"Player={entry.State.PlayerId};Variant={definition.VariantId};FactionIdentity={faction};Alive={entry.State.IsAlive};ActiveSlots={slots};Badge={badge};Cooldowns={FormatCooldowns(entry.State, now)}";
            })
            .ToList();
        diagnostics.AddRange(scpAugmentations.GetDiagnostics(now));
        return diagnostics.AsReadOnly();
    }

    public IReadOnlyList<string> GetValidationDiagnostics(int? playerId=null,int? poisonSourceId=null)
    {
        if (!config.ValidationDiagnosticsEnabled) return new[]{"M07Validation=DISABLED;Enable RoleVariants.ValidationDiagnosticsEnabled only on the test server."};
        double now=Now;
        var lines=new List<string>{$"M07Validation=ENABLED;RoundId={currentRoundId};Active={IsActive};Variants={players.Count};MovementLeasePlayers={movementModifiers.LeaseCount};EffectLeaseKeys={ownedEffects.LeaseCount};ModifierLeases={modifierLeases.Count};WorldEffects={WorldEffects.ActiveEffectCount}"};
        if (!playerId.HasValue) { lines.AddRange(GetDiagnostics().Take(32)); return lines; }
        int id=playerId.Value;
        lines.AddRange(GetDiagnostics().Where(line=>line.StartsWith($"Player={id};",StringComparison.Ordinal)));
        if (players.TryGetValue(id,out VariantRuntimeEntry? entry)) lines.Add($"HUDStage={(AbilityHudPresentation.IsDetailed(entry.State.AssignedAt,now) ? "Detailed" : "Compact")}");
        lines.AddRange(validationObservations.Snapshot(id));
        lines.AddRange(hud.GetDiagnostics(id));
        lines.AddRange(badges.GetDiagnostics(id));
        lines.AddRange(movementModifiers.GetDiagnostics(id,now));
        lines.AddRange(modifierLeases.GetDiagnostics(id,now));
        lines.AddRange(ownedEffects.GetDiagnostics(id,now));
        if (poisonSourceId.HasValue) lines.Add(dClassAbilities.GetPoisonDiagnostics(poisonSourceId.Value,id));
        return lines;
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
        scpAugmentations.BeginRound(roundId);
        LogInfo(roundId, "RuntimeStarted", $"Enabled={config.Enabled};M07={config.Enabled};ActiveAbilitySlots=3");
    }

    public bool AttachCurrentScpAugmentation(Player player, long roundId)
    {
        if (!CanRun(roundId) || player is not { IsConnected: true, IsAlive: true }
            || !scpAugmentations.TryGetAugmentationId(player.Role.Type, out string? variantId)
            || string.IsNullOrWhiteSpace(variantId))
        {
            return false;
        }

        if (players.TryGetValue(player.Id, out VariantRuntimeEntry? current)
            && current.State.RoundId == roundId
            && string.Equals(current.State.Definition.VariantId, variantId, StringComparison.Ordinal))
        {
            return true;
        }

        return AssignVariant(player, variantId!, roundId);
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
        float originalHealth = player.Health;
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

            bool registered = AssignmentTransaction.Register(
                () =>
                {
                    passiveAbilities.Register(player, state);
                    dClassAbilities.Register(player, state);
                    scientistAbilities.Register(player, state);
                    scpAugmentations.OnAssigned(player, state);
                },
                exception =>
                {
                    LogWarn(roundId, "PassiveRegistrationFailed", $"Player={player.Id};Variant={variantId};Reason={exception.GetType().Name}");
                    CleanupPlayer(player.Id, "AssignmentFailed");
                    RestoreFailedAssignmentHealth(entry, originalHealth);
                });
            if (!registered)
            {
                return false;
            }

            // Register already refreshes this target. An alignment override also
            // changes this player as a viewer of all other targets (Maynard).
            if (definition.HumanVariantKind == HumanVariantKind.SpecialAlignment) badges.RefreshAll();
            UpdateAbilityHud(entry, Now, force: true);
            EnsureRuntimeLoop();
            LogInfo(roundId, "VariantAssigned", $"Player={player.Id};Variant={variantId};BaseRole={definition.BaseRoleId};Health={definition.InitialHealth?.ToString() ?? "DEFAULT"};ActiveSlots={activeSlots.Length}");
            return true;
        }
        catch (Exception exception)
        {
            LogWarn(roundId, "VariantAssignmentFailed", $"Player={player.Id};Variant={variantId};Reason={exception.GetType().Name}");
            CleanupPlayer(player.Id, "AssignmentFailed");
            RestoreFailedAssignmentHealth(entry, originalHealth);
            return false;
        }
    }

    private static void RestoreFailedAssignmentHealth(VariantRuntimeEntry entry, float originalHealth)
    {
        Player player = entry.Player;
        if (!player.IsConnected || !player.IsAlive) return;
        try
        {
            player.MaxHealth = entry.OriginalMaxHealth;
            player.Health = Math.Min(originalHealth, player.MaxHealth);
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][M07][AssignmentHealthRestoreFailed] Player={player.Id};Reason={exception.GetType().Name}");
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

        if (players.ContainsKey(player.Id))
        {
            LogDebug(currentRoundId, "OpeningTeamTitleSupersededByVariantBadge", $"Player={player.Id};Variant={players[player.Id].State.Definition.VariantId}");
            return;
        }

        badges.Register(player, OpeningTeamBadgeFactory.Create(title.Trim()));
    }

    public void HandleChangingRole(int playerId)
    {
        Player? scheduledPlayer = GetPlayer(playerId);
        CleanupPlayer(playerId, "RoleChanging");
        long scheduledRoundId = currentRoundId;
        Timing.CallDelayed(0.1f, () =>
        {
            if (currentRoundId == scheduledRoundId && CanRun(scheduledRoundId))
            {
                Player? player = GetPlayer(playerId);
                if (player is not { IsConnected: true } || !ReferenceEquals(player, scheduledPlayer)) return;
                if (player.IsAlive)
                {
                    AttachCurrentScpAugmentation(player, scheduledRoundId);
                }

                badges.RefreshAll();
            }
        });
    }

    public void HandleChangingRole(ChangingRoleEventArgs ev)
    {
        if (ev.Reason != Exiled.API.Enums.SpawnReason.Died) deaths.ClearPlayer(ev.Player.Id);
        bool preserveDClassDeathEvent = dClassAbilities.HandleChangingRole(ev);
        bool preserveBright = scientistAbilities.HandleChangingRole(ev);
        if (!preserveDClassDeathEvent && !preserveBright)
        {
            HandleChangingRole(ev.Player.Id);
            return;
        }

        if (players.TryGetValue(ev.Player.Id, out VariantRuntimeEntry? entry))
        {
            entry.PreserveAfterDeath = true;
            LogInfo(entry.State.RoundId,
                preserveBright ? "BrightStatePreservedForTransferCheck" : "DClassStatePreservedForDeathEvent",
                $"Player={ev.Player.Id};Variant={entry.State.Definition.VariantId};Reason={ev.Reason}");
        }

        long scheduledRoundId = currentRoundId;
        Timing.CallDelayed(0.1f, () =>
        {
            if (currentRoundId == scheduledRoundId && CanRun(scheduledRoundId))
            {
                Player? player = GetPlayer(ev.Player.Id);
                if (player is not { IsConnected: true } || !ReferenceEquals(player, ev.Player)) return;
                if (player.IsAlive)
                {
                    AttachCurrentScpAugmentation(player, scheduledRoundId);
                }

                badges.RefreshAll();
            }
        });
    }

    public void HandlePlayerJoined(int playerId)
    {
        Player? scheduledPlayer = GetPlayer(playerId);
        long scheduledRoundId = currentRoundId;
        foreach (float delay in new[] { 0.1f, 0.75f })
        {
            Timing.CallDelayed(delay, () =>
            {
                Player? player = GetPlayer(playerId);
                if (currentRoundId != scheduledRoundId || player is not { IsConnected: true } || !ReferenceEquals(player, scheduledPlayer)) return;
                // Hide unused M07 slots even in the lobby or a suspended round.
                bindings.RefreshClient(player);
                if (!CanRun(scheduledRoundId)) return;
                if (player.IsAlive) AttachCurrentScpAugmentation(player, scheduledRoundId);
                badges.RefreshAll();
            });
        }
    }

    public void HandlePlayerLeft(int playerId)
    {
        deaths.ClearPlayer(playerId);
        validationObservations.ClearPlayer(playerId);
        hud.ClearDiagnostics(playerId);
        badges.RemoveViewer(playerId);
        CleanupPlayer(playerId, "Disconnect");
    }

    public void HandlePlayerDied(int playerId)
    {
        if (ShouldPreserveAfterDeath(playerId))
        {
            return;
        }

        CleanupPlayer(playerId, "Death");
    }

    public void HandleHurting(HurtingEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            dClassAbilities.HandleHurting(ev, currentRoundId);
            scientistAbilities.HandleHurting(ev, currentRoundId);
            passiveAbilities.HandleHurting(ev, currentRoundId);
        }
    }

    public void HandleHurt(HurtEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            dClassAbilities.HandleHurt(ev, currentRoundId);
            scientistAbilities.HandleHurt(ev, currentRoundId);
            passiveAbilities.HandleHurt(ev, currentRoundId);
        }
    }

    public void HandleDying(DyingEventArgs ev)
    {
        if (!CanRun(currentRoundId) || !ev.IsAllowed) { deaths.ClearPlayer(ev.Player.Id); return; }
        if (config.ValidationDiagnosticsEnabled) LogDebug(currentRoundId,"M07ProbeDeathPosition",$"Phase=Dying;Player={ev.Player.Id};Role={ev.Player.Role.Type};Position={ev.Player.Position};Attacker={ev.Attacker?.Id};Damage={Exiled.API.Extensions.DamageTypeExtensions.GetDamageType(ev.DamageHandler)}");
        deaths.Capture(new DeathContext<Vector3>(ev.Player.Id,currentRoundId,ev.Player.Position,
            ev.Player.Role.Type.ToString(),ev.Attacker?.Id,Exiled.API.Extensions.DamageTypeExtensions.GetDamageType(ev.DamageHandler).ToString(),Now));
    }

    public void HandleDied(DiedEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            deaths.TryConsume(ev.Player.Id,currentRoundId,Now,out DeathContext<Vector3>? death);
            Vector3? deathPosition = death?.Position;
            if (config.ValidationDiagnosticsEnabled) LogDebug(currentRoundId,"M07ProbeDeathPosition",$"Phase=Died;Player={ev.Player.Id};Captured={deathPosition};Current={ev.Player.Position};RoleAtDeath={death?.RoleAtDeath};CapturedAt={death?.CapturedAt:0.###}");
            if (!deathPosition.HasValue) LogWarn(currentRoundId,"DeathContextUnavailable",$"Player={ev.Player.Id};Role={ev.TargetOldRole}");
            dClassAbilities.HandleDied(ev, currentRoundId,deathPosition);
            bool preserveBright = scientistAbilities.HandleDied(ev, currentRoundId,deathPosition);
            scpAugmentations.HandlePlayerDied(ev,deathPosition);
            if (players.TryGetValue(ev.Player.Id, out VariantRuntimeEntry? entry))
            {
                entry.PreserveAfterDeath = preserveBright;
            }
        }
    }

    public void HandleShooting(ShootingEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            dClassAbilities.HandleShooting(ev, currentRoundId);
            scientistAbilities.HandleShooting(ev, currentRoundId);
            scpAugmentations.HandleShooting(ev);
        }
    }

    public void HandleInteractingDoor(InteractingDoorEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            scientistAbilities.HandleInteractingDoor(ev, currentRoundId);
        }
    }

    public void HandleUsingItem(UsingItemEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            dClassAbilities.HandleUsingItem(ev, currentRoundId);
            scientistAbilities.HandleUsingItem(ev, currentRoundId);
        }
    }

    public void HandleThrownProjectile(ThrownProjectileEventArgs ev)
    {
        if (CanRun(currentRoundId))
        {
            dClassAbilities.HandleThrownProjectile(ev, currentRoundId);
            scientistAbilities.HandleThrownProjectile(ev,currentRoundId);
        }
    }

    public void HandleReceivingEffect(ReceivingEffectEventArgs ev)
    {
        if (ev.Effect.TryGetEffectType(out Exiled.API.Enums.EffectType effectType)) ownedEffects.NotifyExternalUpdate(ev.Player.Id,effectType);
        if (CanRun(currentRoundId)) scientistAbilities.HandleReceivingEffect(ev,currentRoundId);
    }

    public void HandleDroppingItem(DroppingItemEventArgs ev)
    {
        if (CanRun(currentRoundId)) scientistAbilities.HandleDroppingItem(ev,currentRoundId);
        scpAugmentations.HandleDroppingItem(ev);
    }

    public void HandleDamagingDoor(DamagingDoorEventArgs ev)
    {
        if (ValidationProbePolicy.ShouldRecord173Door(config.ValidationDiagnosticsEnabled,ev.Player?.Role.Type.ToString() ?? string.Empty))
        {
            string observation=$"RoundId={currentRoundId};Attacker={ev.Player!.Id};Role={ev.Player.Role.Type};DoorType={ev.Door.Type};DoorHealth={(ev.Door is Exiled.API.Features.Doors.BreakableDoor breakable ? breakable.Health.ToString() : "NA")};Damage={ev.Damage};DamageSource={ev.DamageType};Position={ev.Player.Position};DoorPosition={ev.Door.Position};Allowed={ev.IsAllowed};Phase=BeforeM07Boost";
            validationObservations.Record(true,ev.Player.Id,"173DoorDamage",observation);
            LogDebug(currentRoundId,"M07Probe173DoorDamage",observation);
        }
        if (CanRun(currentRoundId)) scientistAbilities.HandleDamagingDoor(ev,currentRoundId);
        scpAugmentations.Handle173DamagingDoor(ev);
    }

    public void HandleScp096Enraging(Exiled.Events.EventArgs.Scp096.EnragingEventArgs ev) => scpAugmentations.Handle096Enraging(ev);

    public void HandleScp096CalmingDown(Exiled.Events.EventArgs.Scp096.CalmingDownEventArgs ev) => scpAugmentations.Handle096CalmingDown(ev);

    public void HandleScp079Experience(Exiled.Events.EventArgs.Scp079.GainingExperienceEventArgs ev) => scpAugmentations.Handle079Experience(ev);

    public void HandleScp079LevelChanged(Exiled.Events.EventArgs.Scp079.GainingLevelEventArgs ev) => scpAugmentations.Handle079LevelChanged(ev);

    public void HandleScp079ChangingCamera(Exiled.Events.EventArgs.Scp079.ChangingCameraEventArgs ev) => scpAugmentations.Handle079ChangingCamera(ev);

    public void HandleScp079InteractingTesla(Exiled.Events.EventArgs.Scp079.InteractingTeslaEventArgs ev) => scpAugmentations.Handle079InteractingTesla(ev);

    public void HandleScp079TriggeringDoor(Exiled.Events.EventArgs.Scp079.TriggeringDoorEventArgs ev) => scpAugmentations.Handle079TriggeringDoor(ev);

    public void HandleScp079ElevatorTeleporting(Exiled.Events.EventArgs.Scp079.ElevatorTeleportingEventArgs ev) => scpAugmentations.Handle079ElevatorTeleporting(ev);

    public void HandleScp079Pinging(Exiled.Events.EventArgs.Scp079.PingingEventArgs ev) => scpAugmentations.Handle079Pinging(ev);

    public void HandleScp079RoomBlackout(Exiled.Events.EventArgs.Scp079.RoomBlackoutEventArgs ev) => scpAugmentations.Handle079RoomBlackout(ev);

    public void HandleScp079ZoneBlackout(Exiled.Events.EventArgs.Scp079.ZoneBlackoutEventArgs ev) => scpAugmentations.Handle079ZoneBlackout(ev);

    public void HandleScp079LockingDown(Exiled.Events.EventArgs.Scp079.LockingDownEventArgs ev) => scpAugmentations.Handle079LockingDown(ev);

    public void HandleScp173Blinking(Exiled.Events.EventArgs.Scp173.BlinkingEventArgs ev) => scpAugmentations.Handle173Blinking(ev);

    public bool ShouldPreserveAfterDeath(int playerId) => scientistAbilities.ShouldPreserveAfterDeath(playerId);

    public void CleanupPlayer(int playerId, string reason)
    {
        void CleanupStep(Action action, string step)
        {
            try { action(); }
            catch (Exception exception)
            {
                LogWarn(currentRoundId, "HumanAbilityCleanupFailed", $"Player={playerId};Step={step};Reason={exception.GetType().Name}");
            }
        }

        CleanupStep(() => dClassAbilities.Cleanup(playerId), "DClass");
        CleanupStep(() => scientistAbilities.Cleanup(playerId), "Scientist");
        CleanupStep(() => scpAugmentations.CleanupPlayer(playerId, reason), "ScpAugmentation");
        CleanupStep(() => ownedEffects.ReleasePlayer(playerId), "OwnedEffects");
        CleanupStep(() => movementModifiers.ReleasePlayer(playerId), "MovementModifiers");
        CleanupStep(() => modifierLeases.ClearPlayer(playerId), "ModifierLeases");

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

        deaths.Clear();
        validationObservations.Clear();
        bindings.Clear();
        badges.Clear();
        dClassAbilities.CleanupRound();
        scientistAbilities.CleanupRound();
        scpAugmentations.CleanupRound(roundId == 0 ? currentRoundId : roundId, reason);
        movementModifiers.Clear();
        ownedEffects.Clear();
        modifierLeases.Clear();
        hud.ClearOwner("M07");
        hud.ClearDiagnosticObservations();
        StopRuntimeLoopIfEmpty();
        long oldRoundId = currentRoundId;
        currentRoundId = 0;
        LogInfo(oldRoundId, "RuntimeCleanup", $"Reason={reason}");
    }

    public void DisposeBindings() => bindings.Dispose();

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

            // SCP-079 has no M07 health override or active slot, but its passive-only
            // augmentation still needs a registered VariantDefinition for attachment.
            if (definition.InitialHealth.HasValue || definition.PassiveAbilities.Count > 0 || definition.ActiveAbilities.Count > 0)
            {
                definitions.Register(definition);
            }
        }

        definitions.Register(RoleVariantCatalog.CreateChaosInfiltrator());

        foreach (RoleVariantDefinition definition in ConfigureDClassDefinitions())
        {
            if (definition.Enabled)
            {
                definitions.Register(definition);
            }
        }

        foreach (RoleVariantDefinition definition in ConfigureScientistDefinitions())
        {
            if (definition.Enabled)
            {
                definitions.Register(definition);
            }
        }

        foreach (RoleVariantDefinition definition in scpAugmentations.CreateDefinitions())
        {
            if (definition.Enabled)
            {
                definitions.Register(definition);
            }
        }
    }

    private IEnumerable<RoleVariantDefinition> ConfigureDClassDefinitions()
    {
        foreach (RoleVariantDefinition definition in DClassVariantCatalog.Create())
        {
            definition.Enabled = config.DClassVariantsEnabled && definition.VariantId switch
            {
                "dclass.d9341.survivor" => config.DClassD9341Enabled,
                "dclass.d11424.veteran" => config.DClassD11424VeteranEnabled,
                "dclass.d7294.musician" => config.DClassD7294Enabled,
                "dclass.d00341.observer" => config.DClassD00341Enabled,
                "dclass.d20384.experimenter" => config.DClassD20384Enabled,
                "dclass.d11424.lucky" => config.DClassD11424LuckyEnabled,
                "dclass.d2179.disaster-survivor" => config.DClassD2179Enabled,
                "dclass.d217.infection-carrier" => config.DClassD217Enabled,
                _ => false,
            };
            definition.InitialHealth = definition.VariantId switch
            {
                "dclass.d9341.survivor" => config.DClassD9341Health,
                "dclass.d11424.veteran" => config.DClassVeteranHealth,
                "dclass.d7294.musician" => config.DClassMusicianHealth,
                "dclass.d00341.observer" => config.DClassObserverHealth,
                "dclass.d20384.experimenter" => config.DClassExperimenterHealth,
                "dclass.d11424.lucky" => config.DClassLuckyHealth,
                "dclass.d2179.disaster-survivor" => config.DClassDisasterSurvivorHealth,
                "dclass.d217.infection-carrier" => config.DClassInfectionCarrierHealth,
                _ => definition.InitialHealth,
            };
            yield return definition;
        }
    }

    private IEnumerable<RoleVariantDefinition> ConfigureScientistDefinitions()
    {
        foreach (RoleVariantDefinition definition in ScientistVariantCatalog.Create())
        {
            definition.Enabled = config.ScientistVariantsEnabled && definition.VariantId switch
            {
                "doctor.bright" => config.DrBrightEnabled,
                "doctor.clef" => config.DrClefEnabled,
                "doctor.kondraki" => config.DrKondrakiEnabled,
                "doctor.gears" => config.DrGearsEnabled,
                "scientist.iceberg" => config.DrIcebergEnabled,
                "scientist.light" => config.DrLightEnabled,
                "scientist.maynard" => config.DrMaynardEnabled,
                _ => false,
            };
            definition.InitialHealth = definition.VariantId switch
            {
                "doctor.bright" => config.DrBrightHealth,
                "doctor.clef" => config.DrClefHealth,
                "doctor.kondraki" => config.DrKondrakiHealth,
                "doctor.gears" => config.DrGearsHealth,
                "scientist.iceberg" => config.DrIcebergHealth,
                "scientist.light" => config.DrLightHealth,
                "scientist.maynard" => config.DrMaynardHealth,
                _ => definition.InitialHealth,
            };
            yield return definition;
        }
    }

    private void RegisterBehaviors()
    {
        activeAbilities.Register(abilityRegistry, CanActivateForVariant);
        dClassAbilities.RegisterBehaviors(abilityRegistry, CanActivateForVariant);
        scientistAbilities.RegisterBehaviors(abilityRegistry, CanActivateForVariant);
        scpAugmentations.Register(abilityRegistry, CanActivateForVariant);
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
            deaths.Prune(now);
            movementModifiers.Tick(now);
            ownedEffects.Tick(now);
            modifierLeases.PruneExpired(now);
            scientistAbilities.TickRound(expectedRoundId, now);
            scpAugmentations.Tick(expectedRoundId, now);
            foreach (VariantRuntimeEntry entry in players.Values.ToArray())
            {
                if (!CanRun(expectedRoundId) || entry.State.RoundId != expectedRoundId)
                {
                    continue;
                }

                if (!entry.Player.IsConnected || !entry.Player.IsAlive)
                {
                    if (entry.Player.IsConnected && entry.PreserveAfterDeath)
                    {
                        continue;
                    }

                    CleanupPlayer(entry.Player.Id, entry.Player.IsConnected ? "DeathObserved" : "DisconnectObserved");
                    continue;
                }

                try
                {
                    passiveAbilities.Tick(entry.Player.Id, expectedRoundId, now);
                    activeAbilities.Tick(entry.Player.Id, expectedRoundId, now);
                    dClassAbilities.Tick(entry.Player.Id, expectedRoundId, now);
                    UpdateAbilityHud(entry, now);
                }
                catch (Exception exception)
                {
                    LogWarn(expectedRoundId, "RuntimeTickFailed", $"Player={entry.Player.Id};Variant={entry.State.Definition.VariantId};Reason={exception.GetType().Name}");
                }
            }

            if (!ShouldKeepRuntimeLoop())
            {
                runtimeLoopRunning = false;
                runtimeLoopGeneration++;
                yield break;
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
        if (!player.IsConnected || !player.IsAlive || !CanRun(roundId) || !players.TryGetValue(player.Id, out VariantRuntimeEntry? entry)
            || !entry.State.IsActive(currentRoundId) || entry.State.RoundId != roundId)
        {
            validationObservations.Record(config.ValidationDiagnosticsEnabled,player.Id,"SSSActivation",$"At={Now:0.###};RoundId={roundId};Slot={slot};Activated=false;Reason=VariantUnavailable");
            LogDebug(roundId, "AbilityRejected", $"Player={player.Id};Slot={slot};Reason=VariantUnavailable");
            return;
        }

        AbilityActivationResult result = abilityRuntime.TryActivate(entry.State, roundId, slot, Now, abilityRegistry);
        validationObservations.Record(config.ValidationDiagnosticsEnabled,player.Id,"SSSActivation",$"At={Now:0.###};RoundId={roundId};Slot={slot};Activated={result.Activated};Reason={result.ReasonCode};Cooldown={result.CooldownRemaining:0.###}");
        if (result.Activated)
        {
            LogInfo(roundId, "AbilityActivated", $"Player={player.Id};Variant={entry.State.Definition.VariantId};Ability={result.AbilityId};Slot={slot};Cooldown={result.CooldownRemaining:0.#}");
        }
        else
        {
            LogDebug(roundId, "AbilityRejected", $"Player={player.Id};Variant={entry.State.Definition.VariantId};Ability={result.AbilityId ?? "NONE"};Slot={slot};Reason={result.ReasonCode};Cooldown={result.CooldownRemaining:0.#}");
        }

        string? warning = result.Activated ? null : AbilityHudPresentation.Warning(result.ReasonCode);
        if (warning is not null)
            hud.Publish(player.Id, "M07", "ability-warning", PlayerHudChannel.Warning, HudStyle.Alert(warning), priority: 80, durationSeconds: 2d);
        else hud.Clear(player.Id, "M07", "ability-warning");
        UpdateAbilityHud(entry, Now, force: true);
    }

    private void UpdateAbilityHud(VariantRuntimeEntry entry, double now, bool force = false)
    {
        if (!AbilityHudPresentation.ShouldRefresh(entry.State.AssignedAt, now, entry.NextAbilityHudRefreshAt, entry.CompactHudPublished, force)) return;
        bool detailed = AbilityHudPresentation.IsDetailed(entry.State.AssignedAt, now);
        IEnumerable<string> statuses = movementModifiers.GetHudStatusLines(entry.Player.Id, now)
            .Concat(modifierLeases.GetHudStatusLines(entry.Player.Id, now))
            .Concat(dClassAbilities.GetHudStatusLines(entry.Player.Id, now))
            .Concat(scientistAbilities.GetHudStatusLines(entry.Player.Id, now))
            .Concat(activeAbilities.GetHudStatusLines(entry.Player.Id, now))
            .Concat(passiveAbilities.GetHudStatusLines(entry.Player.Id, now))
            .Concat(scpAugmentations.GetHudStatusLines(entry.Player.Id, now));
        string[] statusLines = statuses.ToArray();
        double? ActiveUntil(string id)
        {
            double?[] values = { movementModifiers.GetAbilityExpiry(entry.Player.Id, id, now), modifierLeases.GetAbilityExpiry(entry.Player.Id, id, now),
                activeAbilities.GetAbilityExpiry(entry.Player.Id, id, now), dClassAbilities.GetAbilityExpiry(entry.Player.Id, id, now), scientistAbilities.GetAbilityExpiry(entry.Player.Id, id, now) };
            return values.Where(value => value.HasValue).DefaultIfEmpty(null).Max();
        }
        string? Unavailable(string id)
        {
            if (!abilityRegistry.TryGet(id, out IActiveAbilityBehavior? behavior) || behavior is null) return "技能不可用";
            try { return behavior.CanActivate(entry.State, now, out string reason) ? null : AbilityHudPresentation.Warning(reason) ?? "条件不满足"; }
            catch (Exception) { return "状态暂不可用"; }
        }
        var expiries = entry.State.Definition.ActiveAbilities.ToDictionary(ability => ability.AbilityId, ability => ActiveUntil(ability.AbilityId));
        var unavailable = entry.State.Definition.ActiveAbilities.ToDictionary(ability => ability.AbilityId, ability => Unavailable(ability.AbilityId));
        double? ReadExpiry(string id) => expiries.TryGetValue(id, out double? value) ? value : null;
        string? ReadUnavailable(string id) => unavailable.TryGetValue(id, out string? value) ? value : null;
        string content = AbilityHudPresentation.Build(entry.State, now, slot => bindings.DescribeSlot(entry.Player.Id, slot), statusLines, activeUntil: ReadExpiry, unavailableReason: ReadUnavailable);
        string compactContent = AbilityHudPresentation.Build(entry.State, now, slot => bindings.DescribeSlot(entry.Player.Id, slot), statusLines, compact: true, activeUntil: ReadExpiry, unavailableReason: ReadUnavailable);
        // Replace one persistent fragment atomically. No expiry gap or two-stage render.
        hud.Publish(entry.Player.Id, "M07", "identity", detailed ? PlayerHudChannel.RoleIdentity : PlayerHudChannel.ActiveAbilities,
            content, priority: detailed ? 60 : 30, compactText: compactContent, reserveWarningLine: true);
        entry.CompactHudPublished = !detailed;
        entry.NextAbilityHudRefreshAt = now + 1d;
    }

    private RoleFaction? GetFactionOverride(int playerId)
    {
        if (players.TryGetValue(playerId, out VariantRuntimeEntry? entry)
            && entry.State.IsActive(currentRoundId)
            && entry.State.Definition.HumanVariantKind == HumanVariantKind.SpecialAlignment)
        {
            return entry.State.Definition.Faction;
        }

        return null;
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
        if (!ShouldKeepRuntimeLoop() && runtimeLoopRunning)
        {
            Timing.KillCoroutines(runtimeHandle);
            runtimeLoopRunning = false;
            runtimeLoopGeneration++;
        }
    }

    private bool ShouldKeepRuntimeLoop()
    {
        return players.Count > 0
            || scpAugmentations.WorldEffects.ActiveEffectCount > 0
            || movementModifiers.LeaseCount > 0
            || ownedEffects.LeaseCount > 0
            || modifierLeases.Count > 0;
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
        public bool CompactHudPublished { get; set; }
        public double NextAbilityHudRefreshAt { get; set; }
        public bool PreserveAfterDeath { get; set; }
    }
}
