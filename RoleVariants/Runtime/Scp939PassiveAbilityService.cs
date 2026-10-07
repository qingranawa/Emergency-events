using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Scps.Scp939;
using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Roles;
using Exiled.Events.EventArgs.Player;
using PlayerRoles;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Runs 939 passive effects and owns their per-source cleanup state.</summary>
public sealed class Scp939PassiveAbilityService : IAbilityHudStatusProvider
{
    private readonly RoleVariantConfig config;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Dictionary<int, PassiveRuntimeEntry> players = new Dictionary<int, PassiveRuntimeEntry>();

    public Scp939PassiveAbilityService(RoleVariantConfig config, Func<int, RoleFaction?>? factionOverride = null)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.factionOverride = factionOverride ?? (_ => null);
    }

    public void Register(Player player, PlayerVariantState state)
    {
        string variantId = state.Definition.VariantId;
        PassiveRuntimeEntry? entry = variantId switch
        {
            "scp939.53" => new PassiveRuntimeEntry(player, state, ambush: new Scp93953AmbushState()),
            "scp939.89" => new PassiveRuntimeEntry(
                player,
                state,
                suppression: new Scp93989SuppressionState(config.Scp93989SlowDurationSeconds)),
            "scp939.101" => new PassiveRuntimeEntry(
                player,
                state,
                regeneration: new Scp939101RegenerationState(
                    config.Scp939101RegenerationOutOfCombatSeconds,
                    config.Scp939101RegenerationIntervalSeconds),
                fearRadius: new Scp939101FearRadiusState()),
            _ => null,
        };

        if (entry is null)
        {
            return;
        }

        players[player.Id] = entry;
        if (entry.Ambush is not null)
        {
            ObserveAmbushPosition(entry, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d);
        }
    }

    public void HandleHurting(HurtingEventArgs ev, long roundId)
    {
        if (ev is null || !ev.IsAllowed || ev.Amount <= 0f || ev.Attacker is null || ev.Player is null)
        {
            return;
        }

        if (DamageTypeExtensions.GetDamageType(ev.DamageHandler) != DamageType.Scp939
            || !AreEnemies(ev.Attacker, ev.Player)
            || !players.TryGetValue(ev.Attacker.Id, out PassiveRuntimeEntry? attacker)
            || !attacker.State.IsActive(roundId))
        {
            return;
        }

        double now = Now;
        if (attacker.Ambush is not null)
        {
            ObserveAmbushPosition(attacker, now);
            if (attacker.Ambush.IsArmed(now))
            {
                ev.Amount *= (float)(1d + config.Scp93953AmbushBonusFraction);
                attacker.PendingAmbushTargetId = ev.Player.Id;
            }
        }

        if (Is939101(attacker) && IsSynergyConditionActive(attacker.Player))
        {
            ev.Amount *= (float)config.Scp939101SynergyDamageMultiplier;
        }
    }

    public void HandleHurt(HurtEventArgs ev, long roundId)
    {
        if (ev is null || ev.Player is null)
        {
            return;
        }

        double now = Now;
        Player? attackerPlayer = ev.Attacker;
        if (attackerPlayer is not null
            && players.TryGetValue(attackerPlayer.Id, out PassiveRuntimeEntry? attacker)
            && attacker.State.IsActive(roundId)
            && DamageTypeExtensions.GetDamageType(ev.DamageHandler) == DamageType.Scp939
            && attacker.PendingAmbushTargetId == ev.Player.Id)
        {
            attacker.Ambush?.TryConsumeEnemyHit(now, enemyTarget: true, out _);
            attacker.PendingAmbushTargetId = null;
        }

        if (players.TryGetValue(ev.Player.Id, out PassiveRuntimeEntry? targetEntry)
            && targetEntry.State.IsActive(roundId)
            && targetEntry.Regeneration is not null)
        {
            targetEntry.Regeneration.OnDamage(now);
        }

        if (attackerPlayer is null
            || !players.TryGetValue(attackerPlayer.Id, out PassiveRuntimeEntry? source)
            || !source.State.IsActive(roundId)
            || source.Suppression is null
            || DamageTypeExtensions.GetDamageType(ev.DamageHandler) != DamageType.Scp939
            || !AreEnemies(attackerPlayer, ev.Player))
        {
            return;
        }

        source.Suppression.OnSuccessfulEnemyHit(ev.Player.Id, now);
        source.SuppressedTargets.Add(ev.Player.Id);
        int slowIntensity = Math.Max(1, Math.Min(255, (int)Math.Round(config.Scp93989SlowFraction * 100d)));
        ev.Player.EnableEffect(
            EffectType.Slowness,
            (byte)slowIntensity,
            (float)config.Scp93989SlowDurationSeconds,
            addDurationIfActive: false);
        Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][PassiveApplied] Ability=scp939.89.wild_suppression;Source={attackerPlayer.Id};Target={ev.Player.Id};Duration={config.Scp93989SlowDurationSeconds:0.#}");
    }

    public void Tick(int playerId, long roundId, double now)
    {
        if (!players.TryGetValue(playerId, out PassiveRuntimeEntry? entry)
            || !entry.State.IsActive(roundId))
        {
            return;
        }

        if (entry.Ambush is not null)
        {
            ObserveAmbushPosition(entry, now);
        }

        if (entry.Regeneration is not null)
        {
            int dueTicks = entry.Regeneration.Advance(now);
            if (dueTicks > 0)
            {
                double heal = dueTicks * config.Scp939101RegenerationHealthPerTick;
                entry.Player.Health = (float)Math.Min(entry.Player.MaxHealth, entry.Player.Health + heal);
            }
        }

        if (entry.FearRadius is not null)
        {
            TickFear(entry, now);
        }

        ExpireTargetTracking(entry, now);

        if (Is939101(entry))
        {
            UpdateSynergy(entry);
        }
    }

    /// <summary>Clears M07 effects attached to a player who is changing role, dying, or leaving.</summary>
    public void ClearTargetEffects(int targetId)
    {
        bool clearSlow = false;
        bool clearFear = false;
        foreach (PassiveRuntimeEntry source in players.Values)
        {
            if (source.SuppressedTargets.Remove(targetId))
            {
                clearSlow = true;
            }

            source.Suppression?.RemoveTarget(targetId);
            if (source.FearedTargets.Remove(targetId))
            {
                clearFear = true;
            }

            source.FearRadius?.Forget(targetId);
        }

        Player? target = GetPlayer(targetId);
        if (target is null || !target.IsConnected)
        {
            return;
        }

        if (clearSlow)
        {
            DisableEffect(0, target, targetId, EffectType.Slowness);
        }

        if (clearFear)
        {
            DisableEffect(0, target, targetId, EffectType.Ensnared);
        }
    }

    public void Cleanup(int playerId)
    {
        if (!players.TryGetValue(playerId, out PassiveRuntimeEntry? entry))
        {
            return;
        }

        players.Remove(playerId);
        try
        {
            RestoreMovement(entry);
        }
        catch (Exception exception)
        {
            Log.Debug($"[EmergencyEvents][M07][MovementCleanupFailed] Player={playerId};Reason={exception.GetType().Name}");
        }

        double now = Now;
        foreach (int targetId in entry.SuppressedTargets)
        {
            Player? target = GetPlayer(targetId);
            if (target is null || !target.IsConnected || HasOtherActiveSlow(targetId, now))
            {
                continue;
            }

            DisableEffect(entry.State.RoundId, target, targetId, EffectType.Slowness);
        }

        foreach (KeyValuePair<int, double> fearedTarget in entry.FearedTargets)
        {
            Player? target = GetPlayer(fearedTarget.Key);
            if (target is null || !target.IsConnected || fearedTarget.Value <= now || HasOtherActiveFear(fearedTarget.Key, now))
            {
                continue;
            }

            DisableEffect(entry.State.RoundId, target, fearedTarget.Key, EffectType.Ensnared);
        }

        entry.Ambush?.Reset();
        entry.Suppression?.Clear();
        entry.Regeneration?.Reset();
        entry.FearRadius?.Clear();
        entry.PendingAmbushTargetId = null;
    }

    private void TickFear(PassiveRuntimeEntry entry, double now)
    {
        Vector3 sourcePosition = entry.Player.Position;
        List<KeyValuePair<int, double>> distances = new List<KeyValuePair<int, double>>();
        foreach (Player target in Player.Enumerable)
        {
            if (!target.IsConnected || !target.IsAlive || target.Id == entry.Player.Id
                || !AreEnemies(entry.Player, target))
            {
                continue;
            }

            distances.Add(new KeyValuePair<int, double>(target.Id, Vector3.Distance(sourcePosition, target.Position)));
        }

        foreach (int targetId in entry.FearRadius!.Update(distances, config.Scp939101FearRadiusMeters))
        {
            Player? target = GetPlayer(targetId);
            if (target is null || !target.IsConnected || !target.IsAlive)
            {
                continue;
            }

            target.EnableEffect(EffectType.Ensnared, (byte)1, (float)config.Scp939101FearDurationSeconds, addDurationIfActive: false);
            entry.FearedTargets[targetId] = now + config.Scp939101FearDurationSeconds;
        }
    }

    private static void ExpireTargetTracking(PassiveRuntimeEntry entry, double now)
    {
        if (entry.Suppression is not null)
        {
            foreach (int targetId in entry.SuppressedTargets.ToArray())
            {
                if (!entry.Suppression.IsActive(targetId, now))
                {
                    entry.SuppressedTargets.Remove(targetId);
                }
            }
        }

        foreach (int targetId in entry.FearedTargets.Where(pair => pair.Value <= now).Select(pair => pair.Key).ToArray())
        {
            entry.FearedTargets.Remove(targetId);
        }
    }

    private bool HasOtherActiveSlow(int targetId, double now)
    {
        return players.Values.Any(other => other.Suppression is not null && other.Suppression.IsActive(targetId, now));
    }

    private bool HasOtherActiveFear(int targetId, double now)
    {
        return players.Values.Any(other => other.FearedTargets.TryGetValue(targetId, out double expiresAt) && expiresAt > now);
    }

    private void UpdateSynergy(PassiveRuntimeEntry entry)
    {
        bool active = IsSynergyConditionActive(entry.Player);
        if (active && !entry.SynergyActive)
        {
            FpcRole? role = entry.Player.Role as FpcRole;
            if (role is not null)
            {
                entry.SpeedLease = new SpeedLease(role, role.WalkingSpeed, role.SprintingSpeed, role.CrouchingSpeed);
                role.WalkingSpeed *= (float)config.Scp939101SynergyMovementMultiplier;
                role.SprintingSpeed *= (float)config.Scp939101SynergyMovementMultiplier;
                role.CrouchingSpeed *= (float)config.Scp939101SynergyMovementMultiplier;
            }

            entry.SynergyActive = true;
        }
        else if (!active && entry.SynergyActive)
        {
            RestoreMovement(entry);
            entry.SynergyActive = false;
        }
    }

    private static bool IsSynergyConditionActive(Player player)
    {
        ZoneType currentZone = player.Zone;
        return Player.Enumerable.Any(other => other.IsConnected
            && other.IsAlive
            && other.Id != player.Id
            && other.Role.Type == RoleTypeId.Scp939
            && other.Zone == currentZone);
    }

    private static void ObserveAmbushPosition(PassiveRuntimeEntry entry, double now)
    {
        Vector3 position = entry.Player.Position;
        entry.Ambush!.ObservePosition(now, position.x, position.y, position.z);
    }

    private static void RestoreMovement(PassiveRuntimeEntry entry)
    {
        SpeedLease? lease = entry.SpeedLease;
        if (lease is null)
        {
            return;
        }

        lease.Role.WalkingSpeed = lease.Walking;
        lease.Role.SprintingSpeed = lease.Sprinting;
        lease.Role.CrouchingSpeed = lease.Crouching;
        entry.SpeedLease = null;
    }

    private static void DisableEffect(long roundId, Player target, int targetId, EffectType effect)
    {
        try
        {
            target.DisableEffect(effect);
        }
        catch (Exception exception)
        {
            Log.Debug($"[EmergencyEvents][M07][RoundId={roundId}][EffectCleanupFailed] Player={targetId};Effect={effect};Reason={exception.GetType().Name}");
        }
    }

    private static bool Is939101(PassiveRuntimeEntry entry) =>
        string.Equals(entry.State.Definition.VariantId, "scp939.101", StringComparison.Ordinal);

    private bool AreEnemies(Player source, Player target)
    {
        RoleFaction sourceFaction = FactionIdentity.Resolve(source.Role.Type.ToString(), factionOverride(source.Id));
        RoleFaction targetFaction = FactionIdentity.Resolve(target.Role.Type.ToString(), factionOverride(target.Id));
        return sourceFaction != RoleFaction.Unknown && targetFaction != RoleFaction.Unknown && sourceFaction != targetFaction;
    }

    private static Player? GetPlayer(int playerId) => Player.Enumerable.FirstOrDefault(player => player.Id == playerId);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        List<string> lines = new List<string>();
        if (!players.TryGetValue(playerId, out PassiveRuntimeEntry? entry) || entry.Regeneration is null) return lines;
        if (entry.SynergyActive) lines.Add("群体协同 · 生效");
        lines.Add(entry.Regeneration.IsRegenerating(now) ? "脱战恢复 · 生效" : "脱战恢复 · 等待脱战");
        return lines;
    }

    private sealed class PassiveRuntimeEntry
    {
        public PassiveRuntimeEntry(
            Player player,
            PlayerVariantState state,
            Scp93953AmbushState? ambush = null,
            Scp93989SuppressionState? suppression = null,
            Scp939101RegenerationState? regeneration = null,
            Scp939101FearRadiusState? fearRadius = null)
        {
            Player = player;
            State = state;
            Ambush = ambush;
            Suppression = suppression;
            Regeneration = regeneration;
            FearRadius = fearRadius;
        }

        public Player Player { get; }
        public PlayerVariantState State { get; }
        public Scp93953AmbushState? Ambush { get; }
        public Scp93989SuppressionState? Suppression { get; }
        public Scp939101RegenerationState? Regeneration { get; }
        public Scp939101FearRadiusState? FearRadius { get; }
        public HashSet<int> SuppressedTargets { get; } = new HashSet<int>();
        public Dictionary<int, double> FearedTargets { get; } = new Dictionary<int, double>();
        public int? PendingAmbushTargetId { get; set; }
        public bool SynergyActive { get; set; }
        public SpeedLease? SpeedLease { get; set; }
    }

    private sealed class SpeedLease
    {
        public SpeedLease(FpcRole role, float walking, float sprinting, float crouching)
        {
            Role = role;
            Walking = walking;
            Sprinting = sprinting;
            Crouching = crouching;
        }

        public FpcRole Role { get; }
        public float Walking { get; }
        public float Sprinting { get; }
        public float Crouching { get; }
    }
}
