using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;

namespace EmergencyEvents.RoleVariants.Humans;

public enum DClassDamageKind
{
    FirearmBullet,
    ScpMelee,
    Fall,
    Warhead,
    Poison,
    Other,
}

public sealed class D9341SurvivalState
{
    private bool hasUsedSave;

    public bool TryPreventFatalHit(double currentHealth, double incomingDamage)
    {
        if (hasUsedSave || currentHealth <= 0d || incomingDamage < currentHealth)
        {
            return false;
        }

        hasUsedSave = true;
        return true;
    }

    public void Reset() => hasUsedSave = false;
}

public static class DClassAbilityPolicies
{
    public static double GetVeteranDamageMultiplier(DClassDamageKind kind, double reductionFraction)
    {
        double reduction = double.IsNaN(reductionFraction) || double.IsInfinity(reductionFraction)
            ? 0d
            : Math.Max(0d, Math.Min(1d, reductionFraction));
        return kind == DClassDamageKind.FirearmBullet ? 1d - reduction : 1d;
    }

    public static bool ShouldLuckyAvoidDamage(IRandomSource random, double chance)
    {
        if (random is null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        double safeChance = double.IsNaN(chance) || double.IsInfinity(chance) ? 0d : Math.Max(0d, Math.Min(1d, chance));
        double value = random.NextUnit();
        if (double.IsNaN(value) || value < 0d)
        {
            value = 0d;
        }

        return value < safeChance;
    }
}

/// <summary>Models the Veteran's bounded fire-triggered suppression window.</summary>
public sealed class VeteranSuppressionState
{
    private double windowEndsAt;
    private double fireEffectEndsAt;
    private double effectDuration;

    public double WindowEndsAt => windowEndsAt;

    public double FireEffectEndsAt => fireEffectEndsAt;

    public void Activate(double now, double windowSeconds, double effectSeconds)
    {
        double duration = Math.Max(0d, windowSeconds);
        effectDuration = Math.Max(0d, effectSeconds);
        windowEndsAt = now + duration;
        fireEffectEndsAt = now;
    }

    public bool OnFire(double now)
    {
        if (now >= windowEndsAt)
        {
            return false;
        }

        fireEffectEndsAt = Math.Min(windowEndsAt + effectDuration, now + effectDuration);
        return true;
    }

    public bool IsShootingBoostActive(double now) => now < fireEffectEndsAt;

    public bool IsEffectActive(double now) => now < fireEffectEndsAt;

    public void Clear()
    {
        windowEndsAt = 0d;
        fireEffectEndsAt = 0d;
        effectDuration = 0d;
    }
}

/// <summary>Constrains Experimenter's first-use immunity to an identified, supported negative item effect.</summary>
public sealed class D20384AdaptationState
{
    private bool used;

    public bool TryPreventNegativeEffect(ResearchScpItem item, bool itemSpecificNegativeEffectIdentified)
    {
        if (used || !itemSpecificNegativeEffectIdentified || item is not (ResearchScpItem.SCP207 or ResearchScpItem.SCP018))
        {
            return false;
        }

        used = true;
        return true;
    }

    public void Reset() => used = false;
}

public sealed class DisasterBoostState
{
    private bool warheadActive;
    private double cassieUntil;

    public void SetWarheadActive(bool isActive) => warheadActive = isActive;

    public void BeginCassieWindow(double now, double durationSeconds)
    {
        cassieUntil = Math.Max(cassieUntil, now + Math.Max(0d, durationSeconds));
    }

    public bool IsActive(double now) => warheadActive || now < cassieUntil;

    public void Reset()
    {
        warheadActive = false;
        cassieUntil = 0d;
    }
}

public sealed class InfectionExplosionState
{
    private readonly HashSet<int> convertedTargets = new HashSet<int>();

    public bool TryRecordConversion(int targetId, bool targetWasAliveHuman, bool explosionKilledTarget)
    {
        return targetWasAliveHuman && explosionKilledTarget && convertedTargets.Add(targetId);
    }

    public void Begin() => convertedTargets.Clear();

    public void Clear() => convertedTargets.Clear();
}

public sealed class TargetPoisonState
{
    private readonly Dictionary<int, double> expiresAt = new Dictionary<int, double>();

    public void Refresh(int targetId, double now, double durationSeconds)
    {
        expiresAt[targetId] = Math.Max(expiresAt.TryGetValue(targetId, out double current) ? current : 0d, now + Math.Max(0d, durationSeconds));
    }

    public double GetRemaining(int targetId, double now)
    {
        if (!expiresAt.TryGetValue(targetId, out double expiry) || expiry <= now)
        {
            expiresAt.Remove(targetId);
            return 0d;
        }

        return expiry - now;
    }

    public IReadOnlyList<KeyValuePair<int, double>> Snapshot(double now)
    {
        foreach (int targetId in expiresAt.Where(pair => pair.Value <= now).Select(pair => pair.Key).ToArray())
        {
            expiresAt.Remove(targetId);
        }

        return expiresAt.Select(pair => new KeyValuePair<int, double>(pair.Key, pair.Value - now)).ToArray();
    }

    public void Remove(int targetId) => expiresAt.Remove(targetId);

    public void Clear() => expiresAt.Clear();
}
