using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Roles;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Applies composed, source-owned M07 speed leases to the current FPC role.</summary>
public sealed class M07MovementModifierService : IAbilityHudStatusProvider
{
    private readonly Dictionary<int, PlayerLease> players = new Dictionary<int, PlayerLease>();

    public int LeaseCount => players.Count;

    public bool Set(Player player, string sourceId, double multiplier, double? expiresAt)
    {
        if (player is null || player.Role is not FpcRole role || string.IsNullOrWhiteSpace(sourceId)
            || double.IsNaN(multiplier) || double.IsInfinity(multiplier) || multiplier <= 0d)
        {
            return false;
        }

        if (!players.TryGetValue(player.Id, out PlayerLease? playerLease) || !ReferenceEquals(playerLease.Role, role))
        {
            Restore(playerLease);
            playerLease = new PlayerLease(role);
            players[player.Id] = playerLease;
        }

        playerLease.Sources[sourceId] = new SpeedLease(multiplier, expiresAt);
        Apply(playerLease);
        return true;
    }

    public void Release(int playerId, string sourceId)
    {
        if (!players.TryGetValue(playerId, out PlayerLease? playerLease))
        {
            return;
        }

        playerLease.Sources.Remove(sourceId);
        if (playerLease.Sources.Count == 0)
        {
            Restore(playerLease);
            players.Remove(playerId);
        }
        else
        {
            Apply(playerLease);
        }
    }

    public void ReleasePlayer(int playerId)
    {
        if (players.TryGetValue(playerId, out PlayerLease? lease))
        {
            Restore(lease);
            players.Remove(playerId);
        }
    }

    public void Clear()
    {
        foreach (PlayerLease lease in players.Values)
        {
            Restore(lease);
        }

        players.Clear();
    }

    public void Tick(double now)
    {
        foreach (int playerId in players.Keys.ToArray())
        {
            PlayerLease lease = players[playerId];
            foreach (string sourceId in lease.Sources.Where(pair => pair.Value.ExpiresAt.HasValue && now >= pair.Value.ExpiresAt.Value).Select(pair => pair.Key).ToArray())
            {
                lease.Sources.Remove(sourceId);
            }

            if (lease.Sources.Count == 0)
            {
                Restore(lease);
                players.Remove(playerId);
            }
            else
            {
                Apply(lease);
            }
        }
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        List<string> lines = new List<string>();
        if (players.TryGetValue(playerId, out PlayerLease? lease))
            foreach (var pair in lease.Sources)
            {
                string? name = AbilityHudPresentation.SourceName(pair.Key);
                if (name is null || !pair.Value.ExpiresAt.HasValue) continue;
                string? line = AbilityHudPresentation.TimedStatus(name, pair.Value.ExpiresAt.Value, now);
                if (line is not null) lines.Add(line);
            }
        return lines;
    }

    private static void Apply(PlayerLease lease)
    {
        float multiplier = (float)lease.Sources.Values.Aggregate(1d, (value, source) => value * source.Multiplier);
        lease.Role.WalkingSpeed = lease.Walking * multiplier;
        lease.Role.SprintingSpeed = lease.Sprinting * multiplier;
        lease.Role.CrouchingSpeed = lease.Crouching * multiplier;
    }

    private static void Restore(PlayerLease? lease)
    {
        if (lease is null)
        {
            return;
        }

        lease.Role.WalkingSpeed = lease.Walking;
        lease.Role.SprintingSpeed = lease.Sprinting;
        lease.Role.CrouchingSpeed = lease.Crouching;
    }

    private sealed class PlayerLease
    {
        public PlayerLease(FpcRole role)
        {
            Role = role;
            Walking = role.WalkingSpeed;
            Sprinting = role.SprintingSpeed;
            Crouching = role.CrouchingSpeed;
        }

        public FpcRole Role { get; }
        public float Walking { get; }
        public float Sprinting { get; }
        public float Crouching { get; }
        public Dictionary<string, SpeedLease> Sources { get; } = new Dictionary<string, SpeedLease>(StringComparer.Ordinal);
    }

    private readonly struct SpeedLease
    {
        public SpeedLease(double multiplier, double? expiresAt)
        {
            Multiplier = multiplier;
            ExpiresAt = expiresAt;
        }

        public double Multiplier { get; }
        public double? ExpiresAt { get; }
    }
}

/// <summary>Tracks M07 effect sources and only disables effects that M07 introduced.</summary>
public sealed class M07OwnedEffectService
{
    private readonly Dictionary<(int PlayerId, EffectType Effect), EffectLease> leases = new Dictionary<(int, EffectType), EffectLease>();

    public int LeaseCount => leases.Count;

    public bool Acquire(Player player, string sourceId, EffectType effect, byte intensity, double? expiresAt)
    {
        if (player is null || string.IsNullOrWhiteSpace(sourceId))
        {
            return false;
        }

        var key = (player.Id, effect);
        if (leases.TryGetValue(key, out EffectLease? existing))
        {
            existing.Sources[sourceId] = expiresAt;
            if (existing.AppliedByM07)
            {
                RefreshOwnedEffect(player, effect, existing, Now);
            }

            return true;
        }

        bool effectAlreadyActive = player.TryGetEffect(effect, out var currentEffect) && currentEffect.IsEnabled;
        bool applied = effectAlreadyActive || player.EnableEffect(effect, intensity, expiresAt.HasValue ? (float)Math.Max(0d, expiresAt.Value - Now) : 0f, addDurationIfActive: false);
        if (!applied)
        {
            return false;
        }

        leases.Add(key, new EffectLease(!effectAlreadyActive, intensity, sourceId, expiresAt));
        return true;
    }

    public void Release(int playerId, string sourceId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            if (!leases.TryGetValue(key, out EffectLease? lease) || !lease.Sources.Remove(sourceId))
            {
                continue;
            }

            Player? player = Player.Enumerable.FirstOrDefault(candidate => candidate.Id == playerId && candidate.IsConnected);
            if (lease.Sources.Count > 0)
            {
                if (lease.AppliedByM07 && player is not null)
                {
                    RefreshOwnedEffect(player, key.Effect, lease, Now);
                }

                continue;
            }

            leases.Remove(key);
            if (lease.AppliedByM07)
            {
                DisableIfStillOwned(player, key.Effect, lease, Now);
            }
        }
    }

    public void ReleasePlayer(int playerId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            EffectLease lease = leases[key];
            leases.Remove(key);
            if (!lease.AppliedByM07)
            {
                continue;
            }

            Player? player = Player.Enumerable.FirstOrDefault(candidate => candidate.Id == playerId && candidate.IsConnected);
            DisableIfStillOwned(player, key.Effect, lease, Now);
        }
    }

    public void Tick(double now)
    {
        foreach (var pair in leases.ToArray())
        {
            foreach (string sourceId in pair.Value.Sources.Where(source => source.Value.HasValue && now >= source.Value.Value).Select(source => source.Key).ToArray())
            {
                pair.Value.Sources.Remove(sourceId);
            }

            if (pair.Value.Sources.Count > 0)
            {
                if (pair.Value.AppliedByM07)
                {
                    Player? player = Player.Enumerable.FirstOrDefault(candidate => candidate.Id == pair.Key.PlayerId && candidate.IsConnected);
                    if (player is not null)
                    {
                        RefreshOwnedEffect(player, pair.Key.Effect, pair.Value, now);
                    }
                }

                continue;
            }

            if (pair.Value.Sources.Count == 0)
            {
                leases.Remove(pair.Key);
                if (pair.Value.AppliedByM07)
                {
                    Player? player = Player.Enumerable.FirstOrDefault(candidate => candidate.Id == pair.Key.PlayerId && candidate.IsConnected);
                    DisableIfStillOwned(player, pair.Key.Effect, pair.Value, now);
                }
            }
        }
    }

    public void Clear()
    {
        foreach (int playerId in leases.Keys.Select(key => key.PlayerId).Distinct().ToArray())
        {
            ReleasePlayer(playerId);
        }
    }

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;

    private static void RefreshOwnedEffect(Player player, EffectType effectType, EffectLease lease, double now)
    {
        bool hasPermanentSource = lease.Sources.Values.Any(expiry => !expiry.HasValue);
        double? desiredExpiry = hasPermanentSource
            ? null
            : lease.Sources.Values.Where(expiry => expiry.HasValue).Select(expiry => expiry!.Value).DefaultIfEmpty(now).Max();
        bool sameExpiry = lease.ExpectedExpiresAt.HasValue == desiredExpiry.HasValue
            && (!lease.ExpectedExpiresAt.HasValue || Math.Abs(lease.ExpectedExpiresAt.Value - desiredExpiry!.Value) < 0.01d);
        bool effectActive = player.TryGetEffect(effectType, out var current) && current.IsEnabled;
        if (effectActive && current.Intensity != lease.Intensity)
        {
            return;
        }

        if (effectActive && sameExpiry)
        {
            return;
        }

        float duration = desiredExpiry.HasValue ? (float)Math.Max(0d, desiredExpiry.Value - now) : 0f;
        if (player.EnableEffect(effectType, lease.Intensity, duration, addDurationIfActive: false))
        {
            lease.ExpectedExpiresAt = desiredExpiry;
        }
    }

    private static void DisableIfStillOwned(Player? player, EffectType effectType, EffectLease lease, double now)
    {
        if (player is null || !player.TryGetEffect(effectType, out var current) || !current.IsEnabled)
        {
            return;
        }

        // Preserve a same-name effect that was externally raised in intensity or extended beyond
        // the M07 lease. SCP:SL does not expose effect provenance, so this is the strongest
        // viewer-safe ownership check available through EXILED.
        double expectedRemaining = lease.ExpectedExpiresAt.HasValue ? Math.Max(0d, lease.ExpectedExpiresAt.Value - now) : 0d;
        if (current.Intensity != lease.Intensity
            || (lease.ExpectedExpiresAt.HasValue && (current.Duration <= 0f || current.TimeLeft > expectedRemaining + 0.5d)))
        {
            return;
        }

        player.DisableEffect(effectType);
    }

    private sealed class EffectLease
    {
        public EffectLease(bool appliedByM07, byte intensity, string sourceId, double? expiresAt)
        {
            AppliedByM07 = appliedByM07;
            Intensity = intensity;
            ExpectedExpiresAt = expiresAt;
            Sources = new Dictionary<string, double?>(StringComparer.Ordinal) { [sourceId] = expiresAt };
        }

        public bool AppliedByM07 { get; }
        public byte Intensity { get; }
        public double? ExpectedExpiresAt { get; set; }
        public Dictionary<string, double?> Sources { get; }
    }
}
