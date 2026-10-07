using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Allocation;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Runs the named Doctor, Scientist specialist, and Maynard M07 behaviors.</summary>
public sealed class ScientistVariantRuntimeService : IAbilityHudStatusProvider
{
    private static readonly RoomType[] ContainmentRoomTypes =
    {
        RoomType.Lcz173,
        RoomType.Hcz079,
        RoomType.Hcz939,
        RoomType.Hcz049,
        RoomType.Hcz106,
        RoomType.Hcz096,
    };

    private readonly RoleVariantConfig config;
    private readonly SharedPlayerHudService hud;
    private readonly M07MovementModifierService movement;
    private readonly M07OwnedEffectService effects;
    private readonly M07ModifierLeaseService modifiers;
    private readonly ResearchScpItemPool researchItems;
    private readonly IRandomSource random;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Func<long, bool> isRoundCurrent;
    private readonly Dictionary<int, ScientistState> states = new Dictionary<int, ScientistState>();
    private readonly Dictionary<int, double> lightOrderEndsAt = new Dictionary<int, double>();
    private readonly Dictionary<int, HashSet<int>> lightOrderTargets = new Dictionary<int, HashSet<int>>();
    private readonly Dictionary<int, HashSet<int>> butterflyStormTargets = new Dictionary<int, HashSet<int>>();
    private readonly HashSet<int> lightAuraTargets = new HashSet<int>();
    private double nextAuraRefreshAt;
    private double lastReportedDoorSpeedGapAt;

    public ScientistVariantRuntimeService(
        RoleVariantConfig config,
        SharedPlayerHudService hud,
        M07MovementModifierService movement,
        M07OwnedEffectService effects,
        M07ModifierLeaseService modifiers,
        ResearchScpItemPool researchItems,
        IRandomSource random,
        Func<int, RoleFaction?> factionOverride,
        Func<long, bool> isRoundCurrent)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.hud = hud ?? throw new ArgumentNullException(nameof(hud));
        this.movement = movement ?? throw new ArgumentNullException(nameof(movement));
        this.effects = effects ?? throw new ArgumentNullException(nameof(effects));
        this.modifiers = modifiers ?? throw new ArgumentNullException(nameof(modifiers));
        this.researchItems = researchItems ?? throw new ArgumentNullException(nameof(researchItems));
        this.random = random ?? throw new ArgumentNullException(nameof(random));
        this.factionOverride = factionOverride ?? throw new ArgumentNullException(nameof(factionOverride));
        this.isRoundCurrent = isRoundCurrent ?? throw new ArgumentNullException(nameof(isRoundCurrent));
    }

    public void Register(Player player, PlayerVariantState variant)
    {
        if (player is null || variant is null || variant.Definition.Category != RoleVariantCategory.Scientist)
        {
            return;
        }

        ScientistState state = new ScientistState(player, variant);
        states[player.Id] = state;
        if (Is(state, "scientist.maynard"))
        {
            if (!player.Items.Any(item => item.Type == ItemType.GunCOM15))
            {
                player.AddItem(ItemType.GunCOM15);
            }

            ItemType matchingAmmo = AmmoType.Nato9.GetItemType();
            player.Ammo[matchingAmmo] = 30;
            ResearchScpItem? item = researchItems.Select(random);
            bool researchItemGranted = item.HasValue && !player.IsInventoryFull && TryGiveResearchItem(player, item.Value, variant.RoundId);

            LogInfo(variant.RoundId, "MaynardLoadoutApplied", $"Player={player.Id};Pistol=GunCOM15;Ammo={matchingAmmo}:30;ResearchItem={(researchItemGranted ? item?.ToString() : "NONE")}");
        }

        if (Is(state, "scientist.light"))
        {
            double now = Now;
            if (now - lastReportedDoorSpeedGapAt > 300d)
            {
                lastReportedDoorSpeedGapAt = now;
                LogWarn(variant.RoundId, "DoorInteractionSpeedUnavailable", "Reason=EXILED9142 exposes no per-player interaction-rate modifier;MoveSpeedAuraApplied=true");
            }
        }
    }

    public void RegisterBehaviors(AbilityRegistry registry, Func<PlayerVariantState, string, bool> canActivate)
    {
        if (registry is null || canActivate is null)
        {
            throw new ArgumentNullException(registry is null ? nameof(registry) : nameof(canActivate));
        }

        string[] ids =
        {
            "doctor.bright.anomalous_research", "doctor.clef.shadow_escape", "doctor.kondraki.butterfly_storm",
            "doctor.gears.mechanical_rebuild", "scientist.iceberg.frozen_judgment", "scientist.light.emergency_orders",
            "scientist.light.loud_speech", "scientist.maynard.experimental_event", "scientist.maynard.research_results",
        };
        foreach (string id in ids)
        {
            registry.Register(id, new ScientistAbilityBehavior(this, id, canActivate));
        }
    }

    public void HandleHurting(HurtingEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed)
        {
            return;
        }

        double now = Now;
        if (ev.Attacker is not null && states.TryGetValue(ev.Attacker.Id, out ScientistState? attacker)
            && attacker.Variant.IsActive(roundId) && Is(attacker, "doctor.clef"))
        {
            ReleaseClefStealth(attacker.Player.Id);
        }

        if (ev.Player is not null && states.TryGetValue(ev.Player.Id, out ScientistState? target)
            && target.Variant.IsActive(roundId) && Is(target, "scientist.maynard")
            && target.SafeMode.BlocksIncomingDamage(roundId, now))
        {
            ev.IsAllowed = false;
            LogDebug(roundId, "AbilityBlockedDamage", $"Player={ev.Player.Id};Ability=scientist.maynard.experimental_event;Direction=Incoming");
        }

        if (ev.Attacker is not null && states.TryGetValue(ev.Attacker.Id, out ScientistState? source)
            && source.Variant.IsActive(roundId) && Is(source, "scientist.maynard")
            && source.SafeMode.BlocksOutgoingDamage(roundId, now))
        {
            ev.IsAllowed = false;
            LogDebug(roundId, "AbilityBlockedDamage", $"Player={ev.Attacker.Id};Ability=scientist.maynard.experimental_event;Direction=Outgoing");
        }
    }

    public void HandleHurt(HurtEventArgs ev, long roundId)
    {
        if (ev?.Attacker is not null && states.TryGetValue(ev.Attacker.Id, out ScientistState? attacker)
            && attacker.Variant.IsActive(roundId) && Is(attacker, "doctor.clef"))
        {
            ReleaseClefStealth(attacker.Player.Id);
        }
    }

    public bool HandleDied(DiedEventArgs ev, long roundId)
    {
        if (ev is null)
        {
            return false;
        }

        if (ev.Attacker is not null && states.TryGetValue(ev.Attacker.Id, out ScientistState? attacker)
                && attacker.Variant.IsActive(roundId) && IsEnemy(attacker.Player, ev.Player.Id, ev.TargetOldRole))
            {
            if (Is(attacker, "doctor.kondraki"))
            {
                attacker.Player.Health = (float)ScientistAbilityPolicies.KondrakiHealToCeiling(attacker.Player.Health, config.KondrakiKillHealAmount, config.KondrakiHealingCeiling);
            }

            if (Is(attacker, "scientist.maynard"))
            {
                MaynardHealthChange change = MaynardMaxHealthPolicy.ApplyKillWithCeiling(
                    attacker.Player.MaxHealth,
                    attacker.Player.Health,
                    ev.TargetOldRole.ToString(),
                    config.MaynardHealthCeiling);
                attacker.Player.MaxHealth = (float)change.MaxHealth;
                attacker.Player.Health = (float)change.Health;
                LogInfo(roundId, "MaynardMaxHealthGrowth", $"Player={attacker.Player.Id};VictimRole={ev.TargetOldRole};Bonus={MaynardMaxHealthPolicy.GetKillBonus(ev.TargetOldRole.ToString())};MaxHealth={change.MaxHealth:0.#}");
            }
        }

        if (states.TryGetValue(ev.Player.Id, out ScientistState? dead) && dead.Variant.IsActive(roundId)
            && Is(dead, "doctor.bright"))
        {
            bool hasCandidate = PrepareBrightTransfer(dead, roundId);
            dead.PreserveAfterDeath = hasCandidate;
            return hasCandidate;
        }

        return false;
    }

    public void HandleReceivingEffect(ReceivingEffectEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed || !ev.Effect.TryGetEffectType(out EffectType effectType) || effectType != EffectType.CardiacArrest
            || !states.TryGetValue(ev.Player.Id, out ScientistState? state)
            || !state.Variant.IsActive(roundId) || !Is(state, "scientist.iceberg")
            || Now >= state.FrozenJudgmentEndsAt)
        {
            return;
        }

        ev.IsAllowed = false;
        LogDebug(roundId, "EffectBlocked", $"Player={ev.Player.Id};Ability=scientist.iceberg.frozen_judgment;Effect=CardiacArrest");
    }

    public void HandleShooting(ShootingEventArgs ev, long roundId)
    {
        if (ev?.Player is not null && states.TryGetValue(ev.Player.Id, out ScientistState? state)
            && state.Variant.IsActive(roundId) && Is(state, "doctor.clef"))
        {
            ReleaseClefStealth(ev.Player.Id);
        }
    }

    public void HandleInteractingDoor(InteractingDoorEventArgs ev, long roundId)
    {
        if (ev?.Player is not null && states.TryGetValue(ev.Player.Id, out ScientistState? state)
            && state.Variant.IsActive(roundId) && Is(state, "doctor.clef"))
        {
            ReleaseClefStealth(ev.Player.Id);
        }
    }

    public void HandleUsingItem(UsingItemEventArgs ev, long roundId)
    {
        if (ev?.Player is not null && states.TryGetValue(ev.Player.Id, out ScientistState? state)
            && state.Variant.IsActive(roundId) && Is(state, "doctor.clef"))
        {
            ReleaseClefStealth(ev.Player.Id);
        }
    }

    public bool HandleChangingRole(ChangingRoleEventArgs ev)
    {
        if (ev is null || !states.TryGetValue(ev.Player.Id, out ScientistState? state)
            || !Is(state, "doctor.bright") || ev.Reason != SpawnReason.Died || ev.NewRole != RoleTypeId.Spectator)
        {
            return false;
        }

        state.PreserveAfterDeath = true;
        return true;
    }

    public bool ShouldPreserveAfterDeath(int playerId) => states.TryGetValue(playerId, out ScientistState? state) && state.PreserveAfterDeath;

    public void TickRound(long roundId, double now)
    {
        foreach (ScientistState state in states.Values.ToArray())
        {
            if (!state.Variant.IsActive(roundId) || !state.Player.IsConnected || !state.Player.IsAlive)
            {
                continue;
            }

            if (Is(state, "doctor.clef"))
            {
                UpdateProximity(state, now, radius: config.ClefDetectionRadiusMeters, cooldown: config.ClefPassiveCooldownSeconds,
                    effectDuration: config.ClefPassiveEffectDurationSeconds, sourceId: "doctor.clef.danger_intuition");
            }
            else if (Is(state, "scientist.iceberg"))
            {
                UpdateProximity(state, now, radius: config.IcebergDetectionRadiusMeters, cooldown: config.IcebergPassiveCooldownSeconds,
                    effectDuration: config.IcebergPassiveEffectDurationSeconds, sourceId: "scientist.iceberg.calm_reasoning");
            }
        }

        UpdateLightAura(now);
        UpdateLightOrders(now);
        UpdateMicrophoneLeases(now);
    }

    public void Cleanup(int playerId)
    {
        if (states.TryGetValue(playerId, out ScientistState? state))
        {
            states.Remove(playerId);
            if (butterflyStormTargets.TryGetValue(playerId, out HashSet<int>? stormTargets))
            {
                butterflyStormTargets.Remove(playerId);
                foreach (int targetId in stormTargets)
                {
                    effects.Release(targetId, "doctor.kondraki.butterfly_storm");
                }
            }

            effects.Release(playerId, "doctor.clef.danger_intuition");
            effects.Release(playerId, "doctor.clef.shadow_escape");
            effects.Release(playerId, "scientist.iceberg.calm_reasoning");
            effects.Release(playerId, "scientist.maynard.experimental_event");
            effects.Release(playerId, "scientist.maynard.frozen_judgment");
            movement.Release(playerId, "doctor.clef.shadow_escape");
            movement.Release(playerId, "scientist.iceberg.frozen_judgment");
            movement.Release(playerId, "scientist.light.emergency_orders");
            if (state.MicrophoneOverrideOwned && Intercom.HasOverride(state.Player))
            {
                Intercom.TrySetOverride(state.Player, false);
            }

            LogInfo(state.Variant.RoundId, "ScientistAbilityCleanup", $"Player={playerId};Variant={state.Variant.Definition.VariantId}");
        }

        foreach (int sourceId in lightOrderTargets.Keys.ToArray())
        {
            HashSet<int> targets = lightOrderTargets[sourceId];
            if (targets.Remove(playerId))
            {
                modifiers.Release(playerId, LightOrderSource(sourceId));
                movement.Release(playerId, LightOrderSource(sourceId));
            }
        }

        if (lightAuraTargets.Remove(playerId))
        {
            movement.Release(playerId, "scientist.light.aura");
        }

        if (!states.Values.Any(state => state.Variant.IsActive(state.Variant.RoundId) && Is(state, "scientist.light")))
        {
            foreach (int targetId in lightAuraTargets.ToArray())
            {
                movement.Release(targetId, "scientist.light.aura");
            }

            lightAuraTargets.Clear();
        }
    }

    public void CleanupRound()
    {
        foreach (int playerId in states.Keys.ToArray())
        {
            Cleanup(playerId);
        }

        foreach (var pair in lightOrderTargets.ToArray())
        {
            foreach (int targetId in pair.Value)
            {
                modifiers.Release(targetId, LightOrderSource(pair.Key));
                movement.Release(targetId, LightOrderSource(pair.Key));
            }
        }

        lightOrderTargets.Clear();
        lightOrderEndsAt.Clear();
        butterflyStormTargets.Clear();
        lightAuraTargets.Clear();
    }

    private bool CanActivate(PlayerVariantState variant, string abilityId, double now, out string reason)
    {
        reason = "VariantUnavailable";
        if (!states.TryGetValue(variant.PlayerId, out ScientistState? state) || !state.Variant.IsActive(variant.RoundId))
        {
            return false;
        }

        Player player = state.Player;
        switch (abilityId)
        {
            case "doctor.bright.anomalous_research":
                reason = !researchItems.HasItems ? "ResearchItemPoolEmpty" : player.IsInventoryFull ? "InventoryFull" : "Ready";
                return reason == "Ready";
            case "scientist.maynard.experimental_event":
                reason = ResolveContainmentRooms().Count == 0 ? "ContainmentRoomUnavailable" : "Ready";
                return reason == "Ready";
            case "scientist.maynard.research_results":
                reason = !researchItems.HasItems ? "ResearchItemPoolEmpty" : player.Health <= config.MaynardResearchHealthCost ? "HealthRequirement" : player.IsInventoryFull ? "InventoryFull" : "Ready";
                return reason == "Ready";
            case "scientist.light.loud_speech":
                reason = "Ready";
                return true;
            default:
                reason = "Ready";
                return true;
        }
    }

    private bool Activate(PlayerVariantState variant, string abilityId, double now, out string reason)
    {
        if (!states.TryGetValue(variant.PlayerId, out ScientistState? state) || !state.Variant.IsActive(variant.RoundId))
        {
            reason = "VariantUnavailable";
            return false;
        }

        Player player = state.Player;
        switch (abilityId)
        {
            case "doctor.bright.anomalous_research":
            {
                ResearchScpItem? item = researchItems.Select(random);
                if (!item.HasValue || player.IsInventoryFull || !TryGiveResearchItem(player, item.Value, variant.RoundId))
                {
                    reason = player.IsInventoryFull ? "InventoryFull" : "ResearchItemUnavailable";
                    return false;
                }

                movement.Set(player, abilityId, config.BrightResearchSlowMultiplier, now + GetActiveDuration(state, abilityId));
                break;
            }
            case "doctor.clef.shadow_escape":
            {
                double duration = GetActiveDuration(state, abilityId);
                effects.Acquire(player, abilityId, EffectType.Fade, 255, now + duration);
                movement.Set(player, abilityId, config.ClefStealthMultiplier, now + duration);
                break;
            }
            case "doctor.kondraki.butterfly_storm":
            {
                HashSet<int> affected = new HashSet<int>();
                double duration = GetActiveDuration(state, abilityId);
                foreach (Player target in HostilePlayersInRadius(player, config.KondrakiButterflyRadiusMeters))
                {
                    if (effects.Acquire(target, abilityId, EffectType.Blurred, 1, now + duration))
                    {
                        affected.Add(target.Id);
                    }
                }

                butterflyStormTargets[player.Id] = affected;
                break;
            }
            case "doctor.gears.mechanical_rebuild":
                if (TryGetTargetDoor(player, out Door? door) && door is not null && TryRepairDoor(door))
                {
                    LogInfo(variant.RoundId, "AbilityActivated", $"Player={player.Id};Ability={abilityId};Door={door.Name};Action=RepairOrUnlock");
                    break;
                }

                player.AddAhp((float)config.GearsFallbackAhp);
                break;
            case "scientist.iceberg.frozen_judgment":
                state.FrozenJudgmentEndsAt = now + GetActiveDuration(state, abilityId);
                movement.Set(player, abilityId, config.IcebergJudgmentSpeedMultiplier, state.FrozenJudgmentEndsAt);
                break;
            case "scientist.light.emergency_orders":
                ApplyLightOrders(state, now + GetActiveDuration(state, abilityId));
                break;
            case "scientist.light.loud_speech":
            {
                bool alreadyOverridden = Intercom.HasOverride(player);
                if (!Intercom.TrySetOverride(player, true))
                {
                    reason = "VoiceRoutingUnavailable";
                    return false;
                }

                state.MicrophoneOverrideOwned = !alreadyOverridden;
                state.MicrophoneExpiresAt = now + GetActiveDuration(state, abilityId);
                LogInfo(variant.RoundId, "IntercomOverrideGranted", $"Player={player.Id};Duration={GetActiveDuration(state, abilityId):0.#};PreviousOverride={alreadyOverridden}");
                break;
            }
            case "scientist.maynard.experimental_event":
            {
                IReadOnlyList<Room> rooms = ResolveContainmentRooms();
                if (rooms.Count == 0)
                {
                    reason = "MaynardSpawnRoomUnavailable";
                    return false;
                }

                Room room = rooms[SelectIndex(rooms.Count)];
                MaynardActivationResult gate = MaynardActivationPolicy.TryStartExperiment(true, now, 90d);
                if (!gate.Activated)
                {
                    reason = gate.ReasonCode;
                    return false;
                }

                player.Teleport(room.Position);
                state.SafeMode.Start(variant.RoundId, now + config.MaynardSafeModeDurationSeconds);
                effects.Acquire(player, abilityId, EffectType.Fade, 255, now + config.MaynardSafeModeDurationSeconds);
                LogInfo(variant.RoundId, "MaynardExperimentRoomSelected", $"Player={player.Id};RoomType={room.Type};Zone={room.Zone};Duration={config.MaynardSafeModeDurationSeconds:0.#}");
                break;
            }
            case "scientist.maynard.research_results":
            {
                if (!MaynardActivationPolicy.CanCommitResearch((int)player.Health, config.MaynardResearchHealthCost, !player.IsInventoryFull))
                {
                    reason = player.IsInventoryFull ? "InventoryFull" : "HealthRequirement";
                    return false;
                }

                ResearchScpItem? item = researchItems.Select(random);
                if (!item.HasValue || !TryGiveResearchItem(player, item.Value, variant.RoundId))
                {
                    reason = player.IsInventoryFull ? "InventoryFull" : "ResearchItemUnavailable";
                    return false;
                }

                player.Health -= config.MaynardResearchHealthCost;
                break;
            }
            default:
                reason = "AbilityUnavailable";
                return false;
        }

        reason = "Activated";
        return true;
    }

    private bool PrepareBrightTransfer(ScientistState bright, long roundId)
    {
        Player? candidate = Player.Enumerable
            .Where(target => target.Id != bright.Player.Id && target.IsConnected && target.IsAlive && target.IsHuman)
            .Select(target => new { Target = target, Distance = Vector3.Distance(bright.Player.Position, target.Position) })
            .Where(candidate => candidate.Distance <= config.BrightTransferRadiusMeters)
            .OrderBy(candidate => candidate.Distance)
            .Select(candidate => candidate.Target)
            .FirstOrDefault();
        if (candidate is null)
        {
            LogInfo(roundId, "BrightTransferNoCandidate", $"Player={bright.Player.Id};Radius={config.BrightTransferRadiusMeters:0.#}");
            return false;
        }

        int targetId = candidate.Id;
        int brightId = bright.Player.Id;
        bright.TransferCandidateId = targetId;
        LogInfo(roundId, "BrightTransferCandidate", $"Bright={brightId};Target={targetId};Distance={Vector3.Distance(bright.Player.Position, candidate.Position):0.00};State=AwaitingValidation");
        Timing.CallDelayed((float)config.BrightTransferDelaySeconds, () =>
        {
            if (!isRoundCurrent(roundId) || !states.TryGetValue(brightId, out ScientistState? current) || !ReferenceEquals(current, bright))
            {
                LogDebug(roundId, "BrightTransferCandidateExpired", $"Bright={brightId};Target={targetId};Reason=RoundOrBrightUnavailable");
                return;
            }

            if (!bright.Player.IsConnected || bright.Player.Role.Type != RoleTypeId.Spectator)
            {
                bright.PreserveAfterDeath = false;
                LogDebug(roundId, "BrightTransferCandidateExpired", $"Bright={brightId};Target={targetId};Reason=BrightNoLongerSpectator");
                return;
            }

            Player? stillAliveTarget = GetPlayer(targetId);
            if (stillAliveTarget is not { IsConnected: true, IsAlive: true, IsHuman: true })
            {
                ReportBrightTransferUnavailable(bright, brightId, targetId, roundId, "TargetNoLongerHuman");
                return;
            }

            // EXILED 9.14.2 exposes role changes and teleportation, but no safe API to atomically
            // preserve, transfer, and swap a live player's role/body/inventory/control state.
            ReportBrightTransferUnavailable(bright, brightId, targetId, roundId, $"Candidate={stillAliveTarget.Nickname};AtomicPlayerBodySwapUnavailable");
            LogWarn(roundId, "BrightTransferPreparedButUnsupported", $"Bright={brightId};Target={targetId};Capability=AtomicPlayerBodySwapUnavailable;TransferCountConsumed=false");
        });
        return true;
    }

    private void ReportBrightTransferUnavailable(ScientistState bright, int brightId, int targetId, long roundId, string reason)
    {
        bright.PreserveAfterDeath = true;
        hud.Publish(brightId, "M07", "bright-transfer", PlayerHudChannel.Warning,
            "意识转移不可用：当前服务端不支持安全的身体接管，或候选目标已不符合条件。",
            priority: 80, durationSeconds: 8d);
        LogInfo(roundId, "BrightTransferCandidateExpired", $"Bright={brightId};Target={targetId};Reason={reason};TransferCountConsumed=false");
        Timing.CallDelayed(8f, () =>
        {
            if (isRoundCurrent(roundId) && states.TryGetValue(brightId, out ScientistState? current) && ReferenceEquals(current, bright))
            {
                current.PreserveAfterDeath = false;
            }
        });
    }

    private void UpdateProximity(ScientistState source, double now, double radius, double cooldown, double effectDuration, string sourceId)
    {
        HashSet<int> insideNow = new HashSet<int>();
        foreach (Player target in Player.Enumerable)
        {
            if (!target.IsConnected || !target.IsAlive || target.Id == source.Player.Id || !IsScp(target)
                || Vector3.Distance(source.Player.Position, target.Position) > radius)
            {
                continue;
            }

            insideNow.Add(target.Id);
            if (source.InsideScpIds.Contains(target.Id) || !HasLineOfSight(source.Player, target))
            {
                continue;
            }

            if (!source.ProximityCooldown.TryTrigger(now, cooldown))
            {
                continue;
            }

            effects.Acquire(source.Player, sourceId, EffectType.Scp1344, 1, now + effectDuration);
            LogInfo(source.Variant.RoundId, "ProximityPassiveTriggered", $"Player={source.Player.Id};Target={target.Id};Ability={sourceId};Effect=Scp1344;Duration={effectDuration:0.#}");
        }

        source.InsideScpIds.Clear();
        source.InsideScpIds.UnionWith(insideNow);
    }

    private void UpdateLightAura(double now)
    {
        if (now < nextAuraRefreshAt)
        {
            return;
        }

        nextAuraRefreshAt = now + 1d;
        HashSet<int> activeLights = states.Values
            .Where(state => state.Variant.IsActive(state.Variant.RoundId) && state.Player.IsConnected && state.Player.IsAlive && Is(state, "scientist.light"))
            .Select(state => state.Player.Id)
            .ToHashSet();
        HashSet<int> currentTargets = new HashSet<int>();
        if (activeLights.Count > 0)
        {
            foreach (Player target in Player.Enumerable)
            {
                if (!target.IsConnected || !target.IsAlive || states.TryGetValue(target.Id, out ScientistState? state) && Is(state, "scientist.light"))
                {
                    continue;
                }

                bool inAura = activeLights.Any(lightId =>
                {
                    Player? light = GetPlayer(lightId);
                    return light is not null && IsAlly(light, target)
                        && Vector3.Distance(light.Position, target.Position) <= config.LightAuraRadiusMeters;
                });
                if (inAura)
                {
                    currentTargets.Add(target.Id);
                    movement.Set(target, "scientist.light.aura", config.LightAuraMovementMultiplier, null);
                }
            }
        }

        foreach (int stale in lightAuraTargets.Except(currentTargets).ToArray())
        {
            movement.Release(stale, "scientist.light.aura");
        }

        lightAuraTargets.Clear();
        lightAuraTargets.UnionWith(currentTargets);
    }

    private void ApplyLightOrders(ScientistState source, double expiresAt)
    {
        int sourceId = source.Player.Id;
        ReleaseLightOrders(sourceId);
        HashSet<int> affected = new HashSet<int>();
        foreach (Player target in Player.Enumerable)
        {
            if (!target.IsConnected || !target.IsAlive || !IsAlly(source.Player, target))
            {
                continue;
            }

            affected.Add(target.Id);
            modifiers.SetMultiplier(target.Id, LightOrderSource(sourceId), VariantModifierKind.DamageOutput, config.LightEmergencyDamageMultiplier, expiresAt);
            movement.Set(target, LightOrderSource(sourceId), config.LightEmergencySpeedMultiplier, expiresAt);
        }

        lightOrderTargets[sourceId] = affected;
        lightOrderEndsAt[sourceId] = expiresAt;
        LogInfo(source.Variant.RoundId, "AbilityActivated", $"Player={sourceId};Ability=scientist.light.emergency_orders;Targets={affected.Count};Duration={expiresAt - Now:0.#}");
    }

    private void UpdateLightOrders(double now)
    {
        foreach (int sourceId in lightOrderEndsAt.Where(pair => now >= pair.Value).Select(pair => pair.Key).ToArray())
        {
            ReleaseLightOrders(sourceId);
        }
    }

    private void ReleaseLightOrders(int sourceId)
    {
        if (!lightOrderTargets.TryGetValue(sourceId, out HashSet<int>? targets))
        {
            return;
        }

        foreach (int targetId in targets)
        {
            modifiers.Release(targetId, LightOrderSource(sourceId));
            movement.Release(targetId, LightOrderSource(sourceId));
        }

        lightOrderTargets.Remove(sourceId);
        lightOrderEndsAt.Remove(sourceId);
    }

    private void UpdateMicrophoneLeases(double now)
    {
        foreach (ScientistState state in states.Values.Where(state => state.MicrophoneExpiresAt > 0d && now >= state.MicrophoneExpiresAt).ToArray())
        {
            if (state.MicrophoneOverrideOwned && state.Player.IsConnected && Intercom.HasOverride(state.Player))
            {
                Intercom.TrySetOverride(state.Player, false);
            }

            state.MicrophoneOverrideOwned = false;
            state.MicrophoneExpiresAt = 0d;
            LogInfo(state.Variant.RoundId, "IntercomOverrideEnded", $"Player={state.Player.Id}");
        }
    }

    private IReadOnlyList<Room> ResolveContainmentRooms()
    {
        bool lczDecontaminated = Map.DecontaminationState == DecontaminationState.Finish;
        return Room.List
            .Where(room => ContainmentRoomTypes.Contains(room.Type)
                && (!lczDecontaminated || room.Zone != ZoneType.LightContainment))
            .ToArray();
    }

    private bool TryGetTargetDoor(Player player, out Door? door)
    {
        door = null;
        if (!player.TryGetRaycast((float)Math.Max(0d, config.ScientistDoorTargetRangeMeters), LayerMasks.Default, out RaycastHit hit) || hit.collider is null)
        {
            return false;
        }

        door = Door.Get(hit.collider.gameObject);
        bool destroyedButRepairable = door is BreakableDoor breakable && breakable.IsDestroyed;
        return door is not null && !door.IsElevator && !door.IsMoving && (!door.IsNonInteractable || destroyedButRepairable);
    }

    private static bool TryRepairDoor(Door door)
    {
        try
        {
            bool acted = false;
            if (door is BreakableDoor breakable && (breakable.IsDestroyed || breakable.Health < breakable.MaxHealth))
            {
                breakable.Repair();
                acted = !breakable.IsDestroyed && breakable.Health >= breakable.MaxHealth;
            }

            if (door.IsLocked)
            {
                door.Unlock();
                acted = !door.IsLocked || acted;
            }

            return acted;
        }
        catch (Exception exception)
        {
            LogWarn(0, "DoorApiRejectedAction", $"Reason={exception.GetType().Name}");
            return false;
        }
    }

    private IEnumerable<Player> HostilePlayersInRadius(Player source, double radius)
    {
        return Player.Enumerable.Where(target => target.IsConnected && target.IsAlive && target.Id != source.Id
            && IsEnemy(source, target) && Vector3.Distance(source.Position, target.Position) <= radius).ToArray();
    }

    private bool HasLineOfSight(Player source, Player target)
    {
        Vector3 origin = source.CameraTransform.position;
        Vector3 destination = target.Position + Vector3.up * 0.9f;
        Vector3 difference = destination - origin;
        float distance = difference.magnitude;
        if (distance <= 0.05f)
        {
            return true;
        }

        RaycastHit[] hits = Physics.RaycastAll(origin, difference / distance, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider is null)
            {
                continue;
            }

            Player? hitPlayer = Player.Get(hit.collider.gameObject);
            if (hitPlayer is null || hitPlayer.Id == source.Id)
            {
                continue;
            }

            return hitPlayer.Id == target.Id;
        }

        return false;
    }

    private bool IsEnemy(Player source, Player target) => !IsAlly(source, target);

    private bool IsEnemy(Player source, int targetId, RoleTypeId targetRole)
    {
        RoleFaction sourceFaction = FactionIdentity.Resolve(source.Role.Type.ToString(), factionOverride(source.Id));
        RoleFaction targetFaction = FactionIdentity.Resolve(targetRole.ToString(), factionOverride(targetId));
        return sourceFaction != RoleFaction.Unknown && targetFaction != RoleFaction.Unknown && sourceFaction != targetFaction;
    }

    private bool IsAlly(Player source, Player target)
    {
        return FactionIdentity.AreAllies(
            source.Role.Type.ToString(), factionOverride(source.Id),
            target.Role.Type.ToString(), factionOverride(target.Id));
    }

    private bool IsScp(Player target) => FactionIdentity.Resolve(target.Role.Type.ToString(), factionOverride(target.Id)) == RoleFaction.Scp;

    private int SelectIndex(int count)
    {
        if (count <= 1)
        {
            return 0;
        }

        double value = random.NextUnit();
        if (double.IsNaN(value) || value < 0d)
        {
            value = 0d;
        }
        else if (value >= 1d)
        {
            value = 0.9999999999999999d;
        }

        return Math.Min(count - 1, (int)(value * count));
    }

    private static double GetActiveDuration(ScientistState state, string abilityId)
    {
        return state.Variant.Definition.ActiveAbilities.FirstOrDefault(ability => string.Equals(ability.AbilityId, abilityId, StringComparison.Ordinal))?.DurationSeconds ?? 0d;
    }

    private bool TryGiveResearchItem(Player player, ResearchScpItem item, long roundId)
    {
        ItemType itemType = item switch
        {
            ResearchScpItem.SCP207 => ItemType.SCP207,
            ResearchScpItem.SCP018 => ItemType.SCP018,
            ResearchScpItem.SCP268 => ItemType.SCP268,
            ResearchScpItem.SCP1853 => ItemType.SCP1853,
            _ => ItemType.None,
        };

        if (itemType != ItemType.None && !player.IsInventoryFull && player.AddItem(itemType) is not null)
        {
            return true;
        }

        if (!player.IsInventoryFull && researchItems.MarkUnavailable(item))
        {
            LogWarn(roundId, "ResearchItemUnavailable", $"Item={item};Reason=ServerCouldNotCreateItem;RemovedFromPool=true");
        }

        return false;
    }

    private void ReleaseClefStealth(int playerId)
    {
        effects.Release(playerId, "doctor.clef.shadow_escape");
        movement.Release(playerId, "doctor.clef.shadow_escape");
    }

    private static string LightOrderSource(int sourceId) => $"scientist.light.emergency_orders:{sourceId}";

    private static bool Is(ScientistState state, string id) => string.Equals(state.Variant.Definition.VariantId, id, StringComparison.Ordinal);

    private static Player? GetPlayer(int id) => Player.Enumerable.FirstOrDefault(player => player.Id == id);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    private static void LogInfo(long roundId, string code, string message) => Log.Info($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");
    private static void LogDebug(long roundId, string code, string message) => Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");
    private static void LogWarn(long roundId, string code, string message) => Log.Warn($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");

    private sealed class ScientistAbilityBehavior : IActiveAbilityBehavior
    {
        private readonly ScientistVariantRuntimeService owner;
        private readonly string abilityId;
        private readonly Func<PlayerVariantState, string, bool> canActivate;

        public ScientistAbilityBehavior(ScientistVariantRuntimeService owner, string abilityId, Func<PlayerVariantState, string, bool> canActivate)
        {
            this.owner = owner;
            this.abilityId = abilityId;
            this.canActivate = canActivate;
        }

        public bool CanActivate(PlayerVariantState state, double now, out string reasonCode)
        {
            if (!canActivate(state, abilityId))
            {
                reasonCode = "VariantUnavailable";
                return false;
            }

            return owner.CanActivate(state, abilityId, now, out reasonCode);
        }

        public bool Activate(PlayerVariantState state, double now, out string reasonCode) => owner.Activate(state, abilityId, now, out reasonCode);
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        List<string> lines = new List<string>();
        if (!states.TryGetValue(playerId, out ScientistState? state)) return lines;
        if (lightOrderEndsAt.TryGetValue(playerId, out double expiresAt))
        {
            string? order = AbilityHudPresentation.TimedStatus("紧急指令", expiresAt, now);
            if (order is not null) lines.Add(order);
        }
        if (state.SafeMode.IsActive(state.Variant.RoundId, now))
            lines.Add(AbilityHudPresentation.TimedStatus("安全模式", state.SafeMode.ExpiresAt, now)!);
        if (now < state.MicrophoneExpiresAt && Intercom.HasOverride(state.Player))
            lines.Add(AbilityHudPresentation.TimedStatus("广播", state.MicrophoneExpiresAt, now)!);
        return lines;
    }

    private sealed class ScientistState
    {
        public ScientistState(Player player, PlayerVariantState variant)
        {
            Player = player;
            Variant = variant;
        }

        public Player Player { get; }
        public PlayerVariantState Variant { get; }
        public HashSet<int> InsideScpIds { get; } = new HashSet<int>();
        public ProximityCooldownState ProximityCooldown { get; } = new ProximityCooldownState();
        public BrightTransferState Transfer { get; } = new BrightTransferState();
        public MaynardSafeModeState SafeMode { get; } = new MaynardSafeModeState();
        public bool PreserveAfterDeath { get; set; }
        public int? TransferCandidateId { get; set; }
        public double FrozenJudgmentEndsAt { get; set; }
        public bool MicrophoneOverrideOwned { get; set; }
        public double MicrophoneExpiresAt { get; set; }
    }
}
