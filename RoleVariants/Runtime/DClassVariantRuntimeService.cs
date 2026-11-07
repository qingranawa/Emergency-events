using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Player;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Runs Phase 2 D-Class passives and active ability behaviors.</summary>
public sealed class DClassVariantRuntimeService : IAbilityHudStatusProvider
{
    private readonly AbilityDamageSourceGuard damageSources = new AbilityDamageSourceGuard();
    private const string PoisonSourceId = "dclass.d217.poison";
    private readonly RoleVariantConfig config;
    private readonly SharedPlayerHudService hud;
    private readonly M07MovementModifierService movement;
    private readonly M07OwnedEffectService effects;
    private readonly M07ModifierLeaseService modifiers;
    private readonly ResearchScpItemPool researchItems;
    private readonly IRandomSource random;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Func<long, bool> isRoundCurrent;
    private readonly HashSet<(long RoundId, int TargetId)> convertedTargets = new HashSet<(long, int)>();
    private readonly Dictionary<int, DClassState> states = new Dictionary<int, DClassState>();
    private readonly Dictionary<(int PlayerId, string SourceId), TimedModifier> damageModifiers = new Dictionary<(int, string), TimedModifier>();

    public DClassVariantRuntimeService(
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
        if (player is null || variant is null || variant.Definition.Category != RoleVariantCategory.DClass)
        {
            return;
        }

        DClassState state = new DClassState(player, variant);
        states[player.Id] = state;
        if (Is(state, "dclass.d7294.musician"))
        {
            bool alreadyActive = player.TryGetEffect(EffectType.Scp1853, out var current) && current.IsEnabled;
            state.MusicianOwns1853 = !alreadyActive && effects.Acquire(player, "dclass.d7294.rhythm", EffectType.Scp1853, 1, expiresAt: null);
            if (alreadyActive)
            {
                LogWarn(variant.RoundId, "SourceOwnedEffectAlreadyActive", $"Player={player.Id};Effect=Scp1853;Source=dclass.d7294.rhythm;Policy=PreserveExisting");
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
            "dclass.d9341.emergency_escape", "dclass.d11424.suppression_fire", "dclass.d7294.musician",
            "dclass.d00341.overload_hack", "dclass.d20384.high_risk_trial", "dclass.d11424.last_stand",
            "dclass.d2179.survive_extremity", "dclass.d217.infection_awakening",
        };
        foreach (string id in ids)
        {
            registry.Register(id, new DClassAbilityBehavior(this, id, canActivate));
        }
    }

    public void HandleHurting(HurtingEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed || ev.Amount <= 0f || ev.Player is null)
        {
            return;
        }

        double now = Now;
        if (ev.Attacker is not null && ev.Attacker.Id != ev.Player.Id)
        {
            ev.Amount *= (float)modifiers.GetCombinedMultiplier(ev.Attacker.Id, VariantModifierKind.DamageOutput, now);
        }

        ev.Amount *= (float)modifiers.GetCombinedMultiplier(ev.Player.Id, VariantModifierKind.DamageTaken, now);

        if (!states.TryGetValue(ev.Player.Id, out DClassState? target) || !target.Variant.IsActive(roundId))
        {
            return;
        }

        Exiled.API.Enums.DamageType damageType = DamageTypeExtensions.GetDamageType(ev.DamageHandler);
        if (Is(target, "dclass.d20384.experimenter") && target.PendingNegativeEffectItem.HasValue
            && now < target.PendingNegativeEffectExpiresAt
            && IsIdentifiedItemNegativeEffect(target, ev, damageType)
            && target.Adaptation.TryPreventNegativeEffect(target.PendingNegativeEffectItem.Value, itemSpecificNegativeEffectIdentified: true))
        {
            target.PendingNegativeEffectItem = null;
            target.PendingNegativeEffectExpiresAt = 0d;
            ev.IsAllowed = false;
            LogInfo(roundId, "PassiveTriggered", $"Player={ev.Player.Id};Ability=dclass.d20384.anomalous_adaptation;Effect={damageType};Result=OneNegativeDamagePrevented");
            return;
        }

        if (target.PendingNegativeEffectExpiresAt > 0d && now >= target.PendingNegativeEffectExpiresAt)
        {
            target.PendingNegativeEffectItem = null;
            target.PendingNegativeEffectExpiresAt = 0d;
        }

        if (Is(target, "dclass.d9341.survivor") && !IsForcedCleanupDamage(damageType)
            && target.Survival.TryPreventFatalHit(ev.Player.Health + ev.Player.ArtificialHealth, ev.Amount))
        {
            ev.IsAllowed = false;
            ev.Player.Health = (float)Math.Max(1d, config.D9341FatalHitRemainingHealth);
            ev.Player.ArtificialHealth = 0f;
            movement.Set(ev.Player, "dclass.d9341.survival_instinct", config.D9341SaveSpeedMultiplier, now + config.D9341SaveSpeedDurationSeconds);
            LogInfo(roundId, "PassiveTriggered", $"Player={ev.Player.Id};Ability=dclass.d9341.survival_instinct;Reason=FirstLethalDamage;RemainingHP=1");
            return;
        }

        if (Is(target, "dclass.d11424.veteran") && IsFirearmDamage(damageType))
        {
            ev.Amount *= (float)DClassAbilityPolicies.GetVeteranDamageMultiplier(DClassDamageKind.FirearmBullet, config.VeteranBulletReductionFraction);
        }

        if (Is(target, "dclass.d11424.lucky") && !IsForcedCleanupDamage(damageType)
            && DClassAbilityPolicies.ShouldLuckyAvoidDamage(random, config.LuckyImmunityChance))
        {
            ev.IsAllowed = false;
            LogDebug(roundId, "PassiveTriggered", $"Player={ev.Player.Id};Ability=dclass.d11424.luck_fluctuation;Result=DamageAvoided");
        }
    }

    public void HandleUsingItem(UsingItemEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed || ev.Player is null || !states.TryGetValue(ev.Player.Id, out DClassState? state)
            || !state.Variant.IsActive(roundId) || !Is(state, "dclass.d20384.experimenter"))
        {
            return;
        }

        TrackNegativeEffectItem(state, ev.Item?.Type, Now);
    }

    public void HandleThrownProjectile(ThrownProjectileEventArgs ev, long roundId)
    {
        if (ev is null || ev.Player is null || !states.TryGetValue(ev.Player.Id, out DClassState? state)
            || !state.Variant.IsActive(roundId) || !Is(state, "dclass.d20384.experimenter"))
        {
            return;
        }

        TrackNegativeEffectItem(state, ev.Item?.Type, Now);
    }

    public bool HandleChangingRole(ChangingRoleEventArgs ev)
    {
        return ev is not null
            && ev.Reason == SpawnReason.Died
            && ev.NewRole == RoleTypeId.Spectator
            && states.ContainsKey(ev.Player.Id);
    }

    public void HandleHurt(HurtEventArgs ev, long roundId)
    {
        if (ev is null || ev.Player is null)
        {
            return;
        }

        double now = Now;
        if (states.TryGetValue(ev.Player.Id, out DClassState? hit) && hit.Variant.IsActive(roundId))
        {
            hit.LastDamagedAt = now;
            hit.Disaster.SetWarheadActive(Warhead.IsInProgress);
        }

        if (ev.Attacker is null || !states.TryGetValue(ev.Attacker.Id, out DClassState? attacker)
            || !attacker.Variant.IsActive(roundId) || !Is(attacker, "dclass.d217.infection-carrier")
            || !damageModifiers.TryGetValue((attacker.Player.Id, "dclass.d217.infection_awakening"), out TimedModifier active)
            || now >= active.ExpiresAt || !IsEnemy(attacker, ev.Player))
        {
            return;
        }

        if (damageSources.Contains(ev.Attacker.Id,ev.Player.Id,PoisonSourceId)) return;
        attacker.Poison.Refresh(ev.Player.Id,now);
    }

    public void HandleShooting(ShootingEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed || !states.TryGetValue(ev.Player.Id, out DClassState? state)
            || !state.Variant.IsActive(roundId) || !Is(state, "dclass.d11424.veteran"))
        {
            return;
        }

        double now = Now;
        if (!state.Suppression.OnFire(now))
        {
            return;
        }

        state.LastFireEffectExpiresAt = state.Suppression.FireEffectEndsAt;

        bool preexisting = ev.Player.TryGetEffect(EffectType.Scp1853, out var current) && current.IsEnabled;
        effects.Acquire(ev.Player, "dclass.d11424.suppression_fire", EffectType.Scp1853, 1, state.LastFireEffectExpiresAt);
        movement.Set(ev.Player, "dclass.d11424.suppression_fire", config.VeteranSuppressionSpeedMultiplier, state.LastFireEffectExpiresAt);
        if (preexisting)
        {
            LogWarn(roundId, "SourceOwnedEffectAlreadyActive", $"Player={ev.Player.Id};Effect=Scp1853;Source=dclass.d11424.suppression_fire;Policy=PreserveExisting");
        }
    }

    public string GetPoisonDiagnostics(int sourceId,int targetId)
    {
        if (!states.TryGetValue(sourceId,out DClassState? source) || !source.Poison.TryGetSnapshot(targetId,out int ticks,out double next))
            return $"PoisonSource={sourceId};Target={targetId};Active=false;SourceId={PoisonSourceId}";
        return $"PoisonSource={sourceId};Target={targetId};Active=true;RemainingTicks={ticks};NextTick={next:0.###};DamagePerTick={config.InfectionPoisonDamagePerSecond};SourceId={PoisonSourceId}";
    }

    public void HandleDied(DiedEventArgs ev, long roundId, Vector3? deathPosition)
    {
        if (ev is null)
        {
            return;
        }

        foreach (DClassState poisonSource in states.Values) poisonSource.Poison.Remove(ev.Player.Id);

        if (ev.Attacker is not null && states.TryGetValue(ev.Attacker.Id, out DClassState? carrier)
            && carrier.Variant.IsActive(roundId) && Is(carrier, "dclass.d217.infection-carrier")
            && carrier.ExplosionTargets.Remove(ev.Player.Id) && IsHumanRole(ev.TargetOldRole)
            && convertedTargets.Add((roundId, ev.Player.Id)))
        {
            int targetId = ev.Player.Id;
            int sourceId = carrier.Player.Id;
            long expectedRound = roundId;
            Timing.CallDelayed(0.1f, () =>
            {
                if (isRoundCurrent(expectedRound))
                {
                    Player? target = GetPlayer(targetId);
                    if (target is { IsConnected: true, IsAlive: false } && target.Role.Type == RoleTypeId.Spectator)
                    {
                        target.Role.Set(RoleTypeId.Scp0492, SpawnReason.ForceClass);
                        LogInfo(expectedRound, "InfectionConversion", $"Source={sourceId};Target={targetId};Role=Scp0492");
                    }
                }
            });
        }

        if (states.TryGetValue(ev.Player.Id, out DClassState? source) && source.Variant.IsActive(roundId)
            && Is(source, "dclass.d217.infection-carrier"))
        {
            if (deathPosition.HasValue) DetonateCarrier(source, roundId,deathPosition.Value);
        }
    }

    public void Tick(int playerId, long roundId, double now)
    {
        if (!states.TryGetValue(playerId, out DClassState? state) || !state.Variant.IsActive(roundId))
        {
            return;
        }

        if (Is(state, "dclass.d11424.veteran"))
        {
            if (state.Suppression.IsEffectActive(now))
            {
                effects.Acquire(state.Player, "dclass.d11424.suppression_fire", EffectType.Scp1853, 1, state.LastFireEffectExpiresAt);
                movement.Set(state.Player, "dclass.d11424.suppression_fire", config.VeteranSuppressionSpeedMultiplier, state.LastFireEffectExpiresAt);
            }
            else
            {
                effects.Release(playerId, "dclass.d11424.suppression_fire");
                movement.Release(playerId, "dclass.d11424.suppression_fire");
            }
        }

        if (Is(state, "dclass.d7294.musician")
            && (!state.Player.TryGetEffect(EffectType.Scp1853, out var persistent1853) || !persistent1853.IsEnabled))
        {
            state.MusicianOwns1853 = effects.Acquire(state.Player, "dclass.d7294.rhythm", EffectType.Scp1853, 1, expiresAt: null);
        }

        if (Is(state, "dclass.d7294.musician") && state.MusicianIntensityExpiresAt > 0d && now >= state.MusicianIntensityExpiresAt)
        {
            if (state.MusicianOwns1853 && state.Player.TryGetEffect(EffectType.Scp1853, out var musicianEffect)
                && musicianEffect.IsEnabled && musicianEffect.Intensity == state.MusicianPreviousIntensity + 1)
            {
                musicianEffect.Intensity = state.MusicianPreviousIntensity;
            }

            state.MusicianIntensityExpiresAt = 0d;
        }

        if (Is(state, "dclass.d2179.disaster-survivor"))
        {
            state.Disaster.SetWarheadActive(Warhead.IsInProgress);
            state.Disaster.BeginCassieWindow(now, Exiled.API.Features.Cassie.IsSpeaking ? 0.5d : 0d);
            if (state.Disaster.IsActive(now))
            {
                movement.Set(state.Player, "dclass.d2179.chaos_adaptation", config.DisasterPassiveSpeedMultiplier, null);
            }
            else
            {
                movement.Release(playerId, "dclass.d2179.chaos_adaptation");
            }
        }

        if (Is(state, "dclass.d217.infection-carrier"))
        {
            foreach (KeyValuePair<int,int> target in state.Poison.TakeDue(now))
            {
                var originalRole=GetPlayer(target.Key)?.Role;
                for (int tick=0;tick<target.Value;tick++)
                {
                    Player? poisoned=GetPlayer(target.Key);
                    if (!state.Variant.IsActive(roundId) || poisoned is not { IsConnected: true, IsAlive: true }
                        || !ReferenceEquals(poisoned.Role,originalRole)) { state.Poison.Remove(target.Key); break; }
                    using (damageSources.Enter(state.Player.Id,poisoned.Id,PoisonSourceId))
                        poisoned.Hurt(state.Player,(float)config.InfectionPoisonDamagePerSecond,DamageType.Poison);
                }
            }
        }

        if (Is(state, "dclass.d00341.observer"))
        {
            if (now >= state.NextObserverCheckAt)
            {
                state.NextObserverCheckAt = now + 1d;
                bool nearby = Pickup.List.Any(pickup => IsImportantPickup(pickup)
                    && Vector3.Distance(state.Player.Position, pickup.Position) <= config.ObserverDetectionRadiusMeters);
                if (nearby)
                {
                    hud.Publish(playerId, "M07", "observer-warning", PlayerHudChannel.Warning,
                        AbilityHudPresentation.FormatWarning("附近有门禁卡或重要掉落物"), priority: 40, durationSeconds: 1.5d);

                }
                else
                {
                    hud.Clear(playerId, "M07", "observer-warning");
                }
            }
        }

        foreach (var modifier in damageModifiers.Where(pair => pair.Key.PlayerId == playerId && now >= pair.Value.ExpiresAt).Select(pair => pair.Key).ToArray())
        {
            damageModifiers.Remove(modifier);
            modifiers.Release(playerId, modifier.SourceId);
        }
    }

    public void Cleanup(int playerId)
    {
        foreach (DClassState source in states.Values) source.Poison.Remove(playerId);
        if (!states.TryGetValue(playerId, out DClassState? state))
        {
            return;
        }

        states.Remove(playerId);
        state.Poison.Clear();
        state.Adaptation.Reset();
        state.PendingNegativeEffectItem = null;
        state.PendingNegativeEffectExpiresAt = 0d;
        state.ExplosionTargets.Clear();
        if (state.MusicianIntensityExpiresAt > 0d && state.MusicianOwns1853
            && state.Player.TryGetEffect(EffectType.Scp1853, out var musicianEffect)
            && musicianEffect.IsEnabled && musicianEffect.Intensity == state.MusicianPreviousIntensity + 1)
        {
            musicianEffect.Intensity = state.MusicianPreviousIntensity;
        }

        state.MusicianIntensityExpiresAt = 0d;
        state.ExplosionState.Clear();
        effects.Release(playerId, "dclass.d7294.rhythm");
        effects.Release(playerId, "dclass.d11424.suppression_fire");
        effects.Release(playerId, "dclass.d7294.musician.active");
        movement.Release(playerId, "dclass.d9341.survival_instinct");
        movement.Release(playerId, "dclass.d9341.emergency_escape");
        movement.Release(playerId, "dclass.d11424.suppression_fire");
        movement.Release(playerId, "dclass.d7294.musician.active");
        movement.Release(playerId, "dclass.d2179.chaos_adaptation");
        movement.Release(playerId, "dclass.d00341.overload_hack");
        foreach (var key in damageModifiers.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            damageModifiers.Remove(key);
            modifiers.Release(playerId, key.SourceId);
        }

        hud.Clear(playerId, "M07", "observer-warning");
        LogInfo(state.Variant.RoundId, "HumanPassiveCleanup", $"Player={playerId};Variant={state.Variant.Definition.VariantId}");
    }

    public void CleanupRound()
    {
        foreach (int playerId in states.Keys.ToArray())
        {
            Cleanup(playerId);
        }

        convertedTargets.Clear();
    }

    private bool CanActivate(PlayerVariantState variant, string abilityId, double now, out string reason)
    {
        reason = "VariantUnavailable";
        if (!states.TryGetValue(variant.PlayerId, out DClassState? state) || !state.Variant.IsActive(variant.RoundId))
        {
            return false;
        }

        Player player = state.Player;
        switch (abilityId)
        {
            case "dclass.d00341.overload_hack":
                return TryGetTargetDoor(player, config.ObserverDoorRangeMeters, out _, out reason);
            case "dclass.d20384.high_risk_trial":
                reason = !researchItems.HasItems ? "ResearchItemPoolEmpty" : player.Health <= config.ExperimenterHealthCost ? "HealthRequirement" : player.IsInventoryFull ? "InventoryFull" : "Ready";
                return reason == "Ready";
            case "dclass.d11424.last_stand":
                reason = player.Health <= config.LuckyHealthCost ? "HealthRequirement" : "Ready";
                return reason == "Ready";
            default:
                reason = "Ready";
                return true;
        }
    }

    private bool Activate(PlayerVariantState variant, string abilityId, double now, out string reason)
    {
        if (!states.TryGetValue(variant.PlayerId, out DClassState? state) || !state.Variant.IsActive(variant.RoundId))
        {
            reason = "VariantUnavailable";
            return false;
        }

        Player player = state.Player;
        switch (abilityId)
        {
            case "dclass.d9341.emergency_escape":
                float previousHealth=player.Health;
                if (!RequiredAbilityEffects.TryApply(out reason,
                    new RequiredAbilityStep(() => movement.Set(player,abilityId,config.D9341EscapeSpeedMultiplier,now+config.D9341EscapeSpeedDurationSeconds), () => movement.Release(player.Id,abilityId)),
                    new RequiredAbilityStep(() => { player.Health=(float)Math.Min(player.MaxHealth,player.Health+config.D9341EscapeHeal); return true; }, () => player.Health=previousHealth))) return false;
                break;
            case "dclass.d11424.suppression_fire":
                state.Suppression.Activate(now, config.VeteranSuppressionWindowSeconds, config.VeteranSuppressionFireEffectSeconds);
                state.LastFireEffectExpiresAt = 0d;
                break;
            case "dclass.d7294.musician":
                if (!RequiredAbilityEffects.TryApply(out reason,
                    new RequiredAbilityStep(() => movement.Set(player,abilityId,config.MusicianSpeedMultiplier,now+config.MusicianSpeedDurationSeconds), () => movement.Release(player.Id,abilityId)))) return false;
                // Required: movement. Optional: an additional owned SCP1853 intensity layer.
                bool strengthened=RequiredAbilityEffects.TryOptional(() =>
                {
                    if (!player.TryGetEffect(EffectType.Scp1853,out var musicianEffect) || !musicianEffect.IsEnabled
                        || !state.MusicianOwns1853 || musicianEffect.Intensity >= musicianEffect.MaxIntensity) return false;
                    state.MusicianPreviousIntensity=musicianEffect.Intensity;
                    state.MusicianIntensityExpiresAt=now+config.MusicianSpeedDurationSeconds;
                    musicianEffect.Intensity++;
                    return musicianEffect.Intensity > state.MusicianPreviousIntensity;
                });
                if (!strengthened) LogWarn(variant.RoundId,"Scp1853IntensityLayeringUnavailable",$"Player={player.Id};Ability={abilityId};Fallback=MovementOnly");
                break;
            case "dclass.d00341.overload_hack":
                if (!TryGetTargetDoor(player, config.ObserverDoorRangeMeters, out Door? door, out reason) || door is null)
                {
                    return false;
                }

                if (door.IsMoving || door.IsElevator)
                {
                    reason = "DoorUnavailable";
                    return false;
                }

                if (!effects.Acquire(player,abilityId,EffectType.Slowness,1,now+config.ObserverHackSlowSeconds)) { reason="EffectUnavailable"; return false; }
                if (!TryOpenDoor(door)) { effects.Release(player.Id,abilityId); reason="DoorUnavailable"; return false; }
                break;
            case "dclass.d20384.high_risk_trial":
                if (!researchItems.HasItems || player.IsInventoryFull || player.Health <= config.ExperimenterHealthCost)
                {
                    reason = player.IsInventoryFull ? "InventoryFull" : player.Health <= config.ExperimenterHealthCost ? "HealthRequirement" : "ResearchItemPoolEmpty";
                    return false;
                }

                ResearchScpItem? researchItem = researchItems.Select(random);
                if (!researchItem.HasValue || !TryGiveResearchItem(player, researchItem.Value, variant.RoundId))
                {
                    reason = "ResearchItemUnavailable";
                    return false;
                }

                player.Health -= config.ExperimenterHealthCost;
                break;
            case "dclass.d11424.last_stand":
                if (player.Health <= config.LuckyHealthCost)
                {
                    reason = "HealthRequirement";
                    return false;
                }

                float previousLuckyHealth=player.Health;
                if (!RequiredAbilityEffects.TryApply(out reason,
                    new RequiredAbilityStep(() => { SetDamageModifier(player.Id,abilityId,config.LuckyDamageMultiplier,now+config.LuckyDurationSeconds); return true; }, () => ReleaseDamageModifier(player.Id,abilityId)),
                    new RequiredAbilityStep(() => { player.Health-=config.LuckyHealthCost; return true; }, () => player.Health=previousLuckyHealth))) return false;
                break;
            case "dclass.d2179.survive_extremity":
                float previousDisasterHealth=player.Health;
                if (!RequiredAbilityEffects.TryApply(out reason,
                    new RequiredAbilityStep(() => { SetDamageModifier(player.Id,abilityId,1d-config.DisasterEscapeDamageReduction,now+config.DisasterEscapeDurationSeconds,VariantModifierKind.DamageTaken); return true; }, () => ReleaseDamageModifier(player.Id,abilityId)),
                    new RequiredAbilityStep(() => { player.Health=(float)Math.Min(player.MaxHealth,player.Health+config.DisasterEscapeHeal); return true; }, () => player.Health=previousDisasterHealth))) return false;
                break;
            case "dclass.d217.infection_awakening":
                SetDamageModifier(player.Id, abilityId, 1d, now + config.InfectionAwakeningDurationSeconds);
                break;
            default:
                reason = "AbilityUnavailable";
                return false;
        }

        reason = "Activated";
        return true;
    }

    private void DetonateCarrier(DClassState source, long roundId,Vector3 deathPosition)
    {
        source.ExplosionState.Begin();
        source.ExplosionTargets.Clear();
        foreach (Player target in Player.Enumerable)
        {
            if (!target.IsConnected || !target.IsAlive || target.Id == source.Player.Id
                || Vector3.Distance(deathPosition, target.Position) > config.InfectionExplosionRadiusMeters)
            {
                continue;
            }

            source.ExplosionTargets.Add(target.Id);
            target.Hurt(source.Player, (float)config.InfectionExplosionDamage, DamageType.Explosion);
        }

        LogInfo(roundId, "InfectionExplosion", $"Source={source.Player.Id};Targets={source.ExplosionTargets.Count};Damage={config.InfectionExplosionDamage:0.#};Radius={config.InfectionExplosionRadiusMeters:0.#}");
    }

    private static bool TryGetTargetDoor(Player player, double range, out Door? door, out string reason)
    {
        door = null;
        if (!player.TryGetRaycast((float)Math.Max(0d, range), LayerMasks.Default, out RaycastHit hit) || hit.collider is null)
        {
            reason = "DoorTargetUnavailable";
            return false;
        }

        door = Door.Get(hit.collider.gameObject);
        if (door is null || door.IsElevator || door.IsMoving || door.IsNonInteractable)
        {
            reason = "DoorTargetUnavailable";
            door = null;
            return false;
        }

        reason = "Ready";
        return true;
    }

    private static bool TryOpenDoor(Door door)
    {
        try
        {
            if (door is BreakableDoor destroyedDoor && destroyedDoor.IsDestroyed)
            {
                return false;
            }

            if (door.IsLocked)
            {
                door.Unlock();
            }

            door.IsOpen = true;
            return door.IsOpen;
        }
        catch (Exception exception)
        {
            LogWarn(0, "DoorApiRejectedAction", $"Reason={exception.GetType().Name}");
            return false;
        }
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

    private void TrackNegativeEffectItem(DClassState state, ItemType? itemType, double now)
    {
        state.PendingNegativeEffectItem = itemType switch
        {
            ItemType.SCP207 => ResearchScpItem.SCP207,
            ItemType.SCP018 => ResearchScpItem.SCP018,
            _ => null,
        };
        state.PendingNegativeEffectExpiresAt = state.PendingNegativeEffectItem.HasValue
            ? now + Math.Max(0d, config.ExperimenterNegativeEffectWindowSeconds)
            : 0d;
        if (itemType is ItemType.SCP207 or ItemType.SCP018)
        {
            LogDebug(state.Variant.RoundId, "D20384ItemEffectArmed", $"Player={state.Player.Id};Item={itemType};Window={config.ExperimenterNegativeEffectWindowSeconds:0.#};Policy=OneIdentifiedNegativeDamage");
        }
        else if (itemType.HasValue && itemType.Value.GetCategory() == ItemCategory.SCPItem)
        {
            LogDebug(state.Variant.RoundId, "D20384ItemEffectUnsupported", $"Player={state.Player.Id};Item={itemType};Reason=NoItemSpecificNegativeDamageMapping");
        }
    }

    private static bool IsIdentifiedItemNegativeEffect(DClassState state, HurtingEventArgs ev, DamageType damageType)
    {
        return state.PendingNegativeEffectItem switch
        {
            ResearchScpItem.SCP207 => damageType == DamageType.Scp207,
            ResearchScpItem.SCP018 => damageType == DamageType.Scp018 && ev.Attacker?.Id == ev.Player.Id,
            _ => false,
        };
    }

    private void ReleaseDamageModifier(int playerId,string sourceId)
    {
        modifiers.Release(playerId,sourceId);
        damageModifiers.Remove((playerId,sourceId));
    }

    private void SetDamageModifier(int playerId, string sourceId, double multiplier, double expiresAt, VariantModifierKind kind = VariantModifierKind.DamageOutput)
    {
        modifiers.SetMultiplier(playerId, sourceId, kind, multiplier, expiresAt);
        damageModifiers[(playerId, sourceId)] = new TimedModifier(multiplier, expiresAt);
    }

    private bool IsEnemy(Player source, Player target)
    {
        RoleFaction sourceFaction = FactionIdentity.Resolve(source.Role.Type.ToString(), factionOverride(source.Id));
        RoleFaction targetFaction = FactionIdentity.Resolve(target.Role.Type.ToString(), factionOverride(target.Id));
        return sourceFaction != RoleFaction.Unknown && targetFaction != RoleFaction.Unknown && sourceFaction != targetFaction;
    }

    private bool IsEnemy(DClassState source, Player target)
    {
        RoleFaction sourceFaction = source.Variant.Definition.Faction;
        RoleFaction targetFaction = FactionIdentity.Resolve(target.Role.Type.ToString(), factionOverride(target.Id));
        return sourceFaction != RoleFaction.Unknown && targetFaction != RoleFaction.Unknown && sourceFaction != targetFaction;
    }

    private static bool IsFirearmDamage(DamageType damageType)
    {
        return damageType is DamageType.Firearm or DamageType.Crossvec or DamageType.Logicer or DamageType.Revolver
            or DamageType.Shotgun or DamageType.AK or DamageType.Com15 or DamageType.Com18 or DamageType.Fsp9
            or DamageType.E11Sr or DamageType.Com45 or DamageType.Frmg0 or DamageType.A7 or DamageType.Scp127;
    }

    private static bool IsForcedCleanupDamage(DamageType damageType)
    {
        return damageType is DamageType.Unknown or DamageType.Recontainment or DamageType.FriendlyFireDetector or DamageType.Custom;
    }

    private static bool IsHumanRole(RoleTypeId role)
    {
        return role is RoleTypeId.ClassD or RoleTypeId.Scientist or RoleTypeId.FacilityGuard or RoleTypeId.Tutorial
            or RoleTypeId.NtfPrivate or RoleTypeId.NtfSergeant or RoleTypeId.NtfCaptain or RoleTypeId.NtfSpecialist
            or RoleTypeId.ChaosConscript or RoleTypeId.ChaosRifleman or RoleTypeId.ChaosMarauder or RoleTypeId.ChaosRepressor;
    }

    private static bool IsImportantPickup(Pickup pickup)
    {
        ItemCategory category = pickup.Type.GetCategory();
        return category is ItemCategory.Keycard or ItemCategory.SCPItem;
    }

    private static bool Is(DClassState state, string id) => string.Equals(state.Variant.Definition.VariantId, id, StringComparison.Ordinal);

    private static Player? GetPlayer(int id) => Player.Enumerable.FirstOrDefault(player => player.Id == id);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    private static void LogInfo(long roundId, string code, string message) => Log.Info($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");
    private static void LogDebug(long roundId, string code, string message) => Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");
    private static void LogWarn(long roundId, string code, string message) => Log.Warn($"[EmergencyEvents][M07][RoundId={roundId}][{code}] {message}");

    private sealed class DClassAbilityBehavior : IActiveAbilityBehavior
    {
        private readonly DClassVariantRuntimeService owner;
        private readonly string abilityId;
        private readonly Func<PlayerVariantState, string, bool> canActivate;

        public DClassAbilityBehavior(DClassVariantRuntimeService owner, string abilityId, Func<PlayerVariantState, string, bool> canActivate)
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

    public double? GetAbilityExpiry(int playerId, string abilityId, double now)
    {
        if (!states.TryGetValue(playerId, out DClassState? state)) return null;
        if (abilityId == "dclass.d11424.suppression_fire" && state.Suppression.WindowEndsAt > now) return state.Suppression.WindowEndsAt;
        return null;
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        List<string> lines = new List<string>();
        if (!states.TryGetValue(playerId, out DClassState? state)) return lines;
        string? suppression = AbilityHudPresentation.TimedStatus("压制射击窗口", state.Suppression.WindowEndsAt, now);
        if (suppression is not null) lines.Add(suppression);
        if (Is(state, "dclass.d2179.disaster-survivor"))
            lines.Add(state.Disaster.IsActive(now) ? "混乱适应 · 生效" : "混乱适应 · 未激活");
        return lines;
    }

    private sealed class DClassState
    {
        public DClassState(Player player, PlayerVariantState variant)
        {
            Player = player;
            Variant = variant;
        }

        public Player Player { get; }
        public PlayerVariantState Variant { get; }
        public D9341SurvivalState Survival { get; } = new D9341SurvivalState();
        public VeteranSuppressionState Suppression { get; } = new VeteranSuppressionState();
        public DisasterBoostState Disaster { get; } = new DisasterBoostState();
        public InfectionExplosionState ExplosionState { get; } = new InfectionExplosionState();
        public HashSet<int> ExplosionTargets { get; } = new HashSet<int>();
        public PoisonTickSchedule Poison { get; } = new PoisonTickSchedule();
        public D20384AdaptationState Adaptation { get; } = new D20384AdaptationState();
        public ResearchScpItem? PendingNegativeEffectItem { get; set; }
        public double PendingNegativeEffectExpiresAt { get; set; }
        public double LastDamagedAt { get; set; }
        public double LastFireEffectExpiresAt { get; set; }
        public bool MusicianOwns1853 { get; set; }
        public byte MusicianPreviousIntensity { get; set; }
        public double MusicianIntensityExpiresAt { get; set; }
        public double NextObserverCheckAt { get; set; }
    }

    private readonly struct TimedModifier
    {
        public TimedModifier(double value, double expiresAt)
        {
            Value = value;
            ExpiresAt = expiresAt;
        }

        public double Value { get; }
        public double ExpiresAt { get; }
    }
}
