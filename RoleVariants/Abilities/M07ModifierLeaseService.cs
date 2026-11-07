using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Presentation;

namespace EmergencyEvents.RoleVariants.Abilities;

public enum VariantModifierKind
{
    MovementSpeed,
    DamageOutput,
    DamageTaken,
    MaximumHealth,
    DoorInteractionSpeed,
}

/// <summary>Round-local modifier values keyed by player and the ability/source that owns them.</summary>
public sealed class M07ModifierLeaseService : IAbilityHudStatusProvider
{
    private readonly Dictionary<(int PlayerId, string SourceId, VariantModifierKind Kind), ModifierLease> leases =
        new Dictionary<(int, string, VariantModifierKind), ModifierLease>();

    public int Count => leases.Count;
    public IReadOnlyList<string> GetDiagnostics(int playerId,double now) => leases.Where(p=>p.Key.PlayerId==playerId && !p.Value.IsExpired(now))
        .Select(p=>$"Modifier={p.Key.Kind};Source={p.Key.SourceId};Value={p.Value.Value};Expires={p.Value.ExpiresAt?.ToString("0.###") ?? "INF"}").ToArray();

    public void SetMultiplier(int playerId, string sourceId, VariantModifierKind kind, double multiplier, double? expiresAt)
    {
        Validate(playerId, sourceId, multiplier, expiresAt);
        leases[(playerId, sourceId, kind)] = new ModifierLease(multiplier, isMultiplier: true, expiresAt);
    }

    public void SetAdditive(int playerId, string sourceId, VariantModifierKind kind, double amount, double? expiresAt)
    {
        Validate(playerId, sourceId, amount, expiresAt);
        leases[(playerId, sourceId, kind)] = new ModifierLease(amount, isMultiplier: false, expiresAt);
    }

    public double GetCombinedMultiplier(int playerId, VariantModifierKind kind, double now)
    {
        double combined = 1d;
        foreach (ModifierLease lease in leases.Where(pair => pair.Key.PlayerId == playerId && pair.Key.Kind == kind).Select(pair => pair.Value))
        {
            if (lease.IsMultiplier && !lease.IsExpired(now))
            {
                combined *= lease.Value;
            }
        }

        return combined;
    }

    public double GetCombinedAdditive(int playerId, VariantModifierKind kind, double now)
    {
        double combined = 0d;
        foreach (ModifierLease lease in leases.Where(pair => pair.Key.PlayerId == playerId && pair.Key.Kind == kind).Select(pair => pair.Value))
        {
            if (!lease.IsMultiplier && !lease.IsExpired(now))
            {
                combined += lease.Value;
            }
        }

        return combined;
    }

    public void Release(int playerId, string sourceId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId && string.Equals(key.SourceId, sourceId, StringComparison.Ordinal)).ToArray())
        {
            leases.Remove(key);
        }
    }

    public void ClearPlayer(int playerId)
    {
        foreach (var key in leases.Keys.Where(key => key.PlayerId == playerId).ToArray())
        {
            leases.Remove(key);
        }
    }

    public void Clear()
    {
        leases.Clear();
    }

    public void PruneExpired(double now)
    {
        foreach (var key in leases.Where(pair => pair.Value.IsExpired(now)).Select(pair => pair.Key).ToArray())
        {
            leases.Remove(key);
        }
    }

    public double? GetAbilityExpiry(int playerId, string abilityId, double now)
    {
        return leases.Where(pair => pair.Key.PlayerId == playerId && string.Equals(pair.Key.SourceId, abilityId, StringComparison.Ordinal)
                && pair.Value.ExpiresAt.HasValue && pair.Value.ExpiresAt.Value > now)
            .Select(pair => pair.Value.ExpiresAt).DefaultIfEmpty(null).Max();
    }

    public IReadOnlyList<string> GetHudStatusLines(int playerId, double now)
    {
        List<string> lines = new List<string>();
        foreach (var pair in leases.Where(pair => pair.Key.PlayerId == playerId))
        {
            string? name = AbilityHudPresentation.SourceName(pair.Key.SourceId);
            if (name is null || !pair.Value.ExpiresAt.HasValue) continue;
            string? line = AbilityHudPresentation.TimedStatus(name, pair.Value.ExpiresAt.Value, now);
            if (line is not null) lines.Add(line);
        }
        return lines.Distinct().ToArray();
    }

    private static void Validate(int playerId, string sourceId, double value, double? expiresAt)
    {
        if (playerId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(playerId));
        }

        if (string.IsNullOrWhiteSpace(sourceId))
        {
            throw new ArgumentException("Modifier source ID is required.", nameof(sourceId));
        }

        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        if (expiresAt.HasValue && (double.IsNaN(expiresAt.Value) || double.IsInfinity(expiresAt.Value)))
        {
            throw new ArgumentOutOfRangeException(nameof(expiresAt));
        }
    }

    private sealed class ModifierLease
    {
        public ModifierLease(double value, bool isMultiplier, double? expiresAt)
        {
            Value = value;
            IsMultiplier = isMultiplier;
            ExpiresAt = expiresAt;
        }

        public double Value { get; }

        public bool IsMultiplier { get; }

        public double? ExpiresAt { get; }

        public bool IsExpired(double now) => ExpiresAt.HasValue && now >= ExpiresAt.Value;
    }
}

/// <summary>Tracks which M07 source first applied a shared game effect for one player.</summary>
public sealed class M07EffectLeaseBook
{
    private readonly Dictionary<(int PlayerId, string EffectId), EffectLease> leases = new Dictionary<(int, string), EffectLease>();

    public bool Acquire(int playerId, string effectId, string sourceId, bool effectAlreadyActive)
    {
        if (playerId < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(playerId));
        }

        if (string.IsNullOrWhiteSpace(effectId))
        {
            throw new ArgumentException("Effect ID is required.", nameof(effectId));
        }

        if (string.IsNullOrWhiteSpace(sourceId))
        {
            throw new ArgumentException("Effect source ID is required.", nameof(sourceId));
        }

        var key = (playerId, effectId);
        if (leases.TryGetValue(key, out EffectLease? existing))
        {
            existing.Sources.Add(sourceId);
            return false;
        }

        bool appliedByM07 = !effectAlreadyActive;
        leases.Add(key, new EffectLease(appliedByM07, sourceId));
        return appliedByM07;
    }

    public bool Release(int playerId, string effectId, string sourceId)
    {
        var key = (playerId, effectId);
        if (!leases.TryGetValue(key, out EffectLease? lease) || !lease.Sources.Remove(sourceId))
        {
            return false;
        }

        if (lease.Sources.Count > 0)
        {
            return false;
        }

        leases.Remove(key);
        return lease.AppliedByM07;
    }

    public IReadOnlyList<string> ReleasePlayer(int playerId)
    {
        List<string> removeEffects = new List<string>();
        foreach (var pair in leases.Where(pair => pair.Key.PlayerId == playerId).ToArray())
        {
            if (pair.Value.AppliedByM07)
            {
                removeEffects.Add(pair.Key.EffectId);
            }

            leases.Remove(pair.Key);
        }

        return removeEffects.AsReadOnly();
    }

    public void Clear() => leases.Clear();

    private sealed class EffectLease
    {
        public EffectLease(bool appliedByM07, string sourceId)
        {
            AppliedByM07 = appliedByM07;
            Sources = new HashSet<string>(StringComparer.Ordinal) { sourceId };
        }

        public bool AppliedByM07 { get; }

        public HashSet<string> Sources { get; }
    }
}
