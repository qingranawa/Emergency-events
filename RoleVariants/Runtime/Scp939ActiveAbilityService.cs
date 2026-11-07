using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>EXILED effects and bounded movement for the 939 active abilities.</summary>
public sealed class Scp939ActiveAbilityService : IAbilityHudStatusProvider
{
    private readonly RoleVariantConfig config;
    private readonly M07OwnedEffectService effects;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Dictionary<int, StealthEffectState> stealthEffects = new Dictionary<int, StealthEffectState>();

    public Scp939ActiveAbilityService(RoleVariantConfig config, M07OwnedEffectService effects, Func<int, RoleFaction?>? factionOverride = null)
    {
        this.effects = effects ?? throw new ArgumentNullException(nameof(effects));
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.factionOverride = factionOverride ?? (_ => null);
    }

    public void Register(AbilityRegistry registry, Func<PlayerVariantState, string, bool> canActivate)
    {
        if (registry is null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        if (canActivate is null)
        {
            throw new ArgumentNullException(nameof(canActivate));
        }

        registry.Register("scp939.53.hidden_lurking", new RuntimeAbilityBehavior(
            state => (canActivate(state, "scp939.53"), "VariantUnavailable"),
            ActivateStealth));
        registry.Register("scp939.101.limb_rush", new RuntimeAbilityBehavior(
            state => (canActivate(state, "scp939.101"), "VariantUnavailable"),
            ActivateDash));
    }

    public void Tick(int playerId, long roundId, double now)
    {
        if (!stealthEffects.TryGetValue(playerId, out StealthEffectState? effect)
            || effect.RoundId != roundId
            || now < effect.ExpiresAt)
        {
            return;
        }

        effects.Release(playerId,"scp939.53.hidden_lurking");
        stealthEffects.Remove(playerId);

        Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][AbilityDurationEnded] Player={playerId};Ability=scp939.53.hidden_lurking");
    }

    public void Cleanup(int playerId, long roundId)
    {
        if (!stealthEffects.TryGetValue(playerId, out StealthEffectState? effect))
        {
            return;
        }

        stealthEffects.Remove(playerId);
        if (effect.RoundId == roundId) effects.Release(playerId,"scp939.53.hidden_lurking");
    }

    public double? GetAbilityExpiry(int playerId, string abilityId, double now)
    {
        return abilityId == "scp939.53.hidden_lurking" && stealthEffects.TryGetValue(playerId, out StealthEffectState? state)
            && state.ExpiresAt > now ? state.ExpiresAt : null;
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        if (stealthEffects.TryGetValue(playerId, out StealthEffectState? state))
        {
            string? line = AbilityHudPresentation.TimedStatus("隐秘潜伏", state.ExpiresAt, now);
            if (line is not null) return new[] { line };
        }
        return Array.Empty<string>();
    }

    private bool ActivateStealth(PlayerVariantState state, double now)
    {
        Player? player = GetPlayer(state.PlayerId);
        if (player is not { IsConnected: true, IsAlive: true })
        {
            return false;
        }

        const string sourceId = "scp939.53.hidden_lurking";
        double expiresAt = now+config.Scp93953StealthDurationSeconds;
        if (!RequiredAbilityEffects.TryApply(out _,
            new RequiredAbilityStep(() => effects.Acquire(player,sourceId,EffectType.Fade,255,expiresAt), () => effects.Release(player.Id,sourceId)),
            new RequiredAbilityStep(() => effects.Acquire(player,sourceId,EffectType.Scp1344,1,expiresAt), () => effects.Release(player.Id,sourceId)))) return false;

        stealthEffects[state.PlayerId] = new StealthEffectState(state.RoundId, now + config.Scp93953StealthDurationSeconds);
        return true;
    }

    private bool ActivateDash(PlayerVariantState state, double _)
    {
        Player? source = GetPlayer(state.PlayerId);
        if (source is not { IsConnected: true, IsAlive: true })
        {
            return false;
        }

        Vector3 direction = source.CameraTransform.forward.normalized;
        if (direction.sqrMagnitude <= 0.0001f)
        {
            return false;
        }

        Vector3 start = source.Position;
        Vector3 rayOrigin = start + Vector3.up * 0.9f;
        float distance = (float)Math.Max(0d, config.Scp939101DashDistanceMeters);
        float unobstructedDistance = FindUnobstructedDistance(rayOrigin, direction, distance);
        Vector3 endpoint = start + direction * unobstructedDistance;
        HashSet<int> hitPlayers = new HashSet<int>();

        foreach (Player target in Player.Enumerable)
        {
            if (!target.IsConnected || !target.IsAlive || target.Id == source.Id
                || !AreEnemies(source, target))
            {
                continue;
            }

            Vector3 targetPosition = target.Position + Vector3.up * 0.8f;
            Vector3 relative = targetPosition - rayOrigin;
            float along = Vector3.Dot(relative, direction);
            if (along < 0f || along > unobstructedDistance)
            {
                continue;
            }

            Vector3 nearest = rayOrigin + direction * along;
            if (Vector3.Distance(nearest, targetPosition) > 0.75f || !hitPlayers.Add(target.Id))
            {
                continue;
            }

            target.Hurt(source, (float)config.Scp939101DashDamage, direction * (float)config.Scp939101DashKnockbackForce, 0);
        }

        if (unobstructedDistance > 0.05f)
        {
            source.Teleport(endpoint);
        }

        Log.Debug($"[EmergencyEvents][M07][RoundId={state.RoundId}][AbilityActivated] Player={source.Id};Ability=scp939.101.limb_rush;Distance={unobstructedDistance:0.00};TargetsHit={hitPlayers.Count};KnockbackApi=Player.Hurt(attacker,damage,force,armorPenetration)");
        return true;
    }

    private static float FindUnobstructedDistance(Vector3 origin, Vector3 direction, float requestedDistance)
    {
        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction,
            requestedDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider is null || Player.Get(hit.collider.gameObject) is not null)
            {
                continue;
            }

            return Math.Max(0f, hit.distance - 0.15f);
        }

        return requestedDistance;
    }

    private bool AreEnemies(Player source, Player target)
    {
        RoleFaction sourceFaction = FactionIdentity.Resolve(source.Role.Type.ToString(), factionOverride(source.Id));
        RoleFaction targetFaction = FactionIdentity.Resolve(target.Role.Type.ToString(), factionOverride(target.Id));
        return sourceFaction != RoleFaction.Unknown && targetFaction != RoleFaction.Unknown && sourceFaction != targetFaction;
    }

    private static Player? GetPlayer(int playerId) => Player.Enumerable.FirstOrDefault(player => player.Id == playerId);

    private sealed class StealthEffectState
    {
        public StealthEffectState(long roundId, double expiresAt)
        {
            RoundId = roundId;
            ExpiresAt = expiresAt;
        }

        public long RoundId { get; }
        public double ExpiresAt { get; }
    }

    private sealed class RuntimeAbilityBehavior : IActiveAbilityBehavior
    {
        private readonly Func<PlayerVariantState, (bool Allowed, string Reason)> canActivate;
        private readonly Func<PlayerVariantState, double, bool> activate;

        public RuntimeAbilityBehavior(
            Func<PlayerVariantState, (bool Allowed, string Reason)> canActivate,
            Func<PlayerVariantState, double, bool> activate)
        {
            this.canActivate = canActivate;
            this.activate = activate;
        }

        public bool CanActivate(PlayerVariantState state, double now, out string reasonCode)
        {
            (bool allowed, string reason) = canActivate(state);
            reasonCode = reason;
            return allowed;
        }

        public bool Activate(PlayerVariantState state, double now, out string reasonCode)
        {
            bool activated = activate(state, now);
            reasonCode = activated ? "Activated" : "EffectUnavailable";
            return activated;
        }
    }
}
