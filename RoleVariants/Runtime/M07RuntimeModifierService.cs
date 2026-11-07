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
    public IReadOnlyList<string> GetDiagnostics(int playerId,double now) => players.TryGetValue(playerId,out PlayerLease? lease)
        ? lease.Sources.Where(p=>!p.Value.ExpiresAt.HasValue || p.Value.ExpiresAt.Value>now).Select(p=>$"MovementSource={p.Key};Multiplier={p.Value.Multiplier};Expires={p.Value.ExpiresAt?.ToString("0.###") ?? "INF"}").ToArray() : Array.Empty<string>();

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

        bool hadPrevious=playerLease.Sources.TryGetValue(sourceId,out SpeedLease previous);
        playerLease.Sources[sourceId] = new SpeedLease(multiplier, expiresAt);
        try { Apply(playerLease); return true; }
        catch (Exception exception)
        {
            if (hadPrevious) playerLease.Sources[sourceId]=previous; else playerLease.Sources.Remove(sourceId);
            try { if (playerLease.Sources.Count == 0) Restore(playerLease); else Apply(playerLease); }
            catch { /* A destroyed role can no longer accept property restoration. */ }
            if (playerLease.Sources.Count == 0) players.Remove(player.Id);
            Log.Warn($"[EmergencyEvents][M07][MovementModifierUnavailable] Player={player.Id};Source={sourceId};Reason={exception.GetType().Name}");
            return false;
        }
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
            players.Remove(playerId);
            Restore(playerLease);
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

    public double? GetAbilityExpiry(int playerId, string abilityId, double now)
    {
        return players.TryGetValue(playerId, out PlayerLease? lease)
            && lease.Sources.TryGetValue(abilityId, out SpeedLease source)
            && source.ExpiresAt.HasValue && source.ExpiresAt.Value > now ? source.ExpiresAt : null;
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

/// <summary>Reconciles source demand against observed effects, conservatively preserving external state.</summary>
public sealed class M07OwnedEffectService
{
    private readonly Dictionary<(int PlayerId, EffectType Effect), OwnedEffectLease> leases = new Dictionary<(int, EffectType), OwnedEffectLease>();
    private readonly HashSet<(int PlayerId, EffectType Effect)> applying = new HashSet<(int, EffectType)>();
    private readonly HashSet<(int PlayerId, EffectType Effect)> reportedFailures = new HashSet<(int, EffectType)>();
    public int LeaseCount => leases.Count;
    public IReadOnlyList<string> GetDiagnostics(int playerId,double now)
    {
        Player? player=GetPlayer(playerId);
        return leases.Where(p=>p.Key.PlayerId==playerId).SelectMany(p=>
        {
            EffectObservation actual=player is null ? new EffectObservation(false,0,now) : Observe(player,p.Key.Effect,now);
            return p.Value.GetDiagnostics(now).Select(line=>$"Effect={p.Key.Effect};ActualActive={actual.IsActive(now)};ActualIntensity={actual.Intensity};{line}");
        }).ToArray();
    }

    public bool Acquire(Player player, string sourceId, EffectType effect, byte intensity, double? expiresAt)
    {
        double now = Now;
        if (player is null || !player.IsConnected || !player.IsAlive || string.IsNullOrWhiteSpace(sourceId)
            || intensity == 0 || (expiresAt.HasValue && expiresAt.Value <= now)) return false;
        var key = (player.Id,effect);
        if (!leases.TryGetValue(key,out OwnedEffectLease? lease)) leases[key] = lease = new OwnedEffectLease();
        bool hadPrevious = lease.TryGet(sourceId,out EffectObservation previous);
        lease.Set(sourceId,intensity,expiresAt);
        bool applied = Execute(player,key,lease,now);
        EffectObservation actual = Observe(player,effect,Now);
        if (applied && actual.Active && actual.Intensity >= intensity) return true;
        // A failed request must not leave a lease or erase a previous successful request.
        if (hadPrevious) lease.Set(sourceId,previous.Intensity,previous.ExpiresAt); else lease.Remove(sourceId);
        Execute(player,key,lease,Now);
        RemoveEmpty(key,lease);
        return false;
    }

    public void NotifyExternalUpdate(int playerId, EffectType effect)
    {
        var key = (playerId,effect);
        if (!applying.Contains(key) && leases.TryGetValue(key,out OwnedEffectLease? lease)) lease.NoteExternalWrite();
    }

    public void Release(int playerId, string sourceId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            OwnedEffectLease lease=leases[key];
            lease.Remove(sourceId);
            Player? player=GetPlayer(playerId);
            if (player is not null) Execute(player,key,lease,Now);
            RemoveEmpty(key,lease);
        }
    }

    public void ReleaseSource(string sourceId)
    {
        foreach (int id in leases.Keys.Select(key => key.PlayerId).Distinct().ToArray()) Release(id,sourceId);
    }

    public void ReleasePlayer(int playerId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            OwnedEffectLease lease=leases[key];
            lease.ClearSources();
            Player? player=GetPlayer(playerId);
            if (player is not null) Execute(player,key,lease,Now);
            leases.Remove(key);
            reportedFailures.Remove(key);
        }
    }

    public void Tick(double now)
    {
        foreach (var pair in leases.ToArray())
        {
            Player? player=GetPlayer(pair.Key.PlayerId);
            if (player is null) { leases.Remove(pair.Key); reportedFailures.Remove(pair.Key); continue; }
            Execute(player,pair.Key,pair.Value,now);
            RemoveEmpty(pair.Key,pair.Value);
        }
    }

    public void Clear()
    {
        foreach (int playerId in leases.Keys.Select(key => key.PlayerId).Distinct().ToArray()) ReleasePlayer(playerId);
    }

    private bool Execute(Player player, (int PlayerId, EffectType Effect) key, OwnedEffectLease lease, double now)
    {
        try
        {
            EffectDecision decision=lease.Reconcile(Observe(player,key.Effect,now),now);
            if (decision.Kind == EffectDecisionKind.DeferredExternalState)
            {
                Log.Debug($"[EmergencyEvents][M07][EffectCleanupDeferredExternalState] Player={player.Id};Effect={key.Effect}");
                return true;
            }
            if (decision.Kind == EffectDecisionKind.Keep) return true;
            applying.Add(key);
            try
            {
                if (decision.Kind == EffectDecisionKind.Disable)
                {
                    player.DisableEffect(key.Effect);
                    return true;
                }
                float duration=decision.ExpiresAt.HasValue ? (float)Math.Max(0,decision.ExpiresAt.Value-now) : 0f;
                if (!player.EnableEffect(key.Effect,decision.Intensity,duration,addDurationIfActive: false)) return false;
                EffectObservation actual=Observe(player,key.Effect,Now);
                if (!actual.Active) return false;
                lease.RecordApplied(actual.Intensity,actual.ExpiresAt);
                reportedFailures.Remove(key);
                return true;
            }
            finally { applying.Remove(key); }
        }
        catch (Exception exception)
        {
            if (reportedFailures.Add(key))
                Log.Warn($"[EmergencyEvents][M07][EffectUnavailable] Player={player.Id};Effect={key.Effect};Reason={exception.GetType().Name}");
            return false;
        }
    }
    private void RemoveEmpty((int PlayerId, EffectType Effect) key,OwnedEffectLease lease)
    {
        if (lease.Count == 0) { leases.Remove(key); reportedFailures.Remove(key); }
    }
    private static EffectObservation Observe(Player player,EffectType effect,double now)
    {
        try
        {
            return player.TryGetEffect(effect,out var current) && current.IsEnabled
                ? new EffectObservation(true,current.Intensity,current.Duration <= 0 ? null : now+Math.Max(0,current.TimeLeft))
                : new EffectObservation(false,0,now);
        }
        catch { return new EffectObservation(false,0,now); }
    }
    private static Player? GetPlayer(int id) => Player.Enumerable.FirstOrDefault(player => player.Id == id && player.IsConnected);
    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/1000d;
}
