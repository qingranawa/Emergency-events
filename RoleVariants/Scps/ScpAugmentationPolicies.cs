using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Scps;

public enum ScpCapabilityStatus
{
    Supported,
    UnsupportedByCurrentRole,
    UnsupportedByApi,
}

public enum Scp079AbilityKind
{
    RoomBlackout,
    AreaBlackout,
    AreaLockdown,
    DoorInteraction,
    CameraSwitch,
    Other,
}

public static class ScpAugmentationPolicy
{
    public const int Scp079InitialLevel = 2;

    public static ScpCapabilityStatus Scp079UnlimitedRoomBlackoutCountCapability => ScpCapabilityStatus.UnsupportedByApi;

    public static ScpCapabilityStatus Scp106StaminaCapability => ScpCapabilityStatus.UnsupportedByCurrentRole;

    public static double Scp106MovementMultiplier(double bonusFraction) => 1d + Math.Max(0d, bonusFraction);

    public static int ApplyScp079ExperienceBonus(int originalAmount, bool isAllowed)
    {
        return ApplyScp079ExperienceBonus(originalAmount, isAllowed, 5);
    }

    public static int ApplyScp079ExperienceBonus(int originalAmount, bool isAllowed, int additionalExperience)
    {
        return ApplyScp079ExperienceBonus(originalAmount, isAllowed, isAdminGrant: false, additionalExperience);
    }

    public static int ApplyScp079ExperienceBonus(int originalAmount, bool isAllowed, bool isAdminGrant, int additionalExperience)
    {
        return isAllowed && !isAdminGrant && originalAmount > 0
            ? checked(originalAmount + Math.Max(0, additionalExperience))
            : originalAmount;
    }

    public static double Get079AuxiliaryPowerCost(int level, Scp079AbilityKind ability, double normalCost)
    {
        if (double.IsNaN(normalCost) || double.IsInfinity(normalCost) || normalCost < 0d)
        {
            return 0d;
        }

        if (level >= 5 && ability is Scp079AbilityKind.AreaBlackout or Scp079AbilityKind.AreaLockdown)
        {
            return normalCost * 0.5d;
        }

        if (level >= 4 && ability == Scp079AbilityKind.RoomBlackout)
        {
            return 0d;
        }

        return normalCost;
    }

    public static double Get173BlinkCooldown(double nativeCooldown, double multiplier)
    {
        if (!IsFiniteNonNegative(nativeCooldown) || !IsFiniteNonNegative(multiplier))
        {
            return nativeCooldown;
        }

        return nativeCooldown * multiplier;
    }

    public static double Get173CollateralDamage(double targetCurrentHealth, double currentHealthFraction)
    {
        if (!IsFiniteNonNegative(targetCurrentHealth) || !IsFiniteNonNegative(currentHealthFraction))
        {
            return 0d;
        }

        return targetCurrentHealth * currentHealthFraction;
    }

    public static bool CanBoost173DoorDamage(bool isAllowed, bool isBreakable, bool isDestroyed)
    {
        return isAllowed && isBreakable && !isDestroyed;
    }

    public static bool Is173CollateralTarget(
        double distanceMeters,
        double radiusMeters,
        bool primaryVictim,
        bool isAlive,
        bool isHuman,
        bool isHostile)
    {
        return !primaryVictim
            && isAlive
            && isHuman
            && isHostile
            && IsFiniteNonNegative(distanceMeters)
            && IsFiniteNonNegative(radiusMeters)
            && distanceMeters <= radiusMeters;
    }

    private static bool IsFiniteNonNegative(double value) => !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0d;
}

/// <summary>One bounded contamination damage tick per scheduler turn; delayed turns do not burst-catch-up.</summary>
public sealed class Scp049ContaminationCadence
{
    private readonly double intervalSeconds;
    private double nextTickAt;

    public Scp049ContaminationCadence(double startedAt, double intervalSeconds)
    {
        if (!IsFinite(startedAt) || !IsFinite(intervalSeconds) || intervalSeconds <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(intervalSeconds));
        }

        this.intervalSeconds = intervalSeconds;
        nextTickAt = startedAt + intervalSeconds;
    }

    public bool TryAdvance(double now)
    {
        if (!IsFinite(now) || now < nextTickAt)
        {
            return false;
        }

        nextTickAt = now + intervalSeconds;
        return true;
    }

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}

public static class Scp049ContaminationPolicy
{
    public static bool CanDamageFaction(RoleFaction faction)
    {
        return faction is RoleFaction.Foundation or RoleFaction.Chaos or RoleFaction.ClassD;
    }
}

public sealed class Scp096RageState
{
    public bool IsRaging { get; private set; }

    public bool TryBeginRage()
    {
        if (IsRaging)
        {
            return false;
        }

        IsRaging = true;
        return true;
    }

    public bool EndRage()
    {
        if (!IsRaging)
        {
            return false;
        }

        IsRaging = false;
        return true;
    }

    public void Reset() => IsRaging = false;
}

public sealed class Scp0492CoordinationState
{
    private long roundId;
    private double expiresAt;

    public bool IsActive(long currentRoundId, double now) => roundId != 0 && roundId == currentRoundId && now < expiresAt;

    public double Remaining(long currentRoundId, double now) => IsActive(currentRoundId, now) ? Math.Max(0d, expiresAt - now) : 0d;

    public void Refresh(long currentRoundId, double now, double durationSeconds)
    {
        if (currentRoundId <= 0 || !IsFinite(now) || !IsFinite(durationSeconds) || durationSeconds <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        }

        roundId = currentRoundId;
        expiresAt = now + durationSeconds;
    }

    public void Clear()
    {
        roundId = 0;
        expiresAt = 0d;
    }

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);
}

public sealed class Scp049SuccessionState
{
    private bool deathPending;
    private double previousInheritanceStartHealth;

    public int Generation { get; private set; }

    public bool HasPendingDeath => deathPending;

    public bool TryBeginDeath()
    {
        if (deathPending)
        {
            return false;
        }

        deathPending = true;
        return true;
    }

    public double GetNextInheritanceStartHealth(double configuredHealth, double minimumHealth)
    {
        if (!IsFinitePositive(configuredHealth) || !IsFinitePositive(minimumHealth))
        {
            throw new ArgumentOutOfRangeException(nameof(configuredHealth));
        }

        if (Generation == 0)
        {
            return configuredHealth;
        }

        return Math.Max(minimumHealth, previousInheritanceStartHealth / 2d);
    }

    public bool Commit(double inheritanceStartHealth)
    {
        if (!deathPending || !IsFinitePositive(inheritanceStartHealth))
        {
            return false;
        }

        Generation++;
        previousInheritanceStartHealth = inheritanceStartHealth;
        deathPending = false;
        return true;
    }

    public void CancelPendingDeath() => deathPending = false;

    public void Reset()
    {
        deathPending = false;
        Generation = 0;
        previousInheritanceStartHealth = 0d;
    }

    private static bool IsFinitePositive(double value) => !double.IsNaN(value) && !double.IsInfinity(value) && value > 0d;
}

public sealed class Scp0492SuccessionCandidate
{
    public Scp0492SuccessionCandidate(int playerId, double currentHealth, bool isAlive, bool isConnected, bool isScpFaction = true)
    {
        PlayerId = playerId;
        CurrentHealth = currentHealth;
        IsAlive = isAlive;
        IsConnected = isConnected;
        IsScpFaction = isScpFaction;
    }

    public int PlayerId { get; }
    public double CurrentHealth { get; }
    public bool IsAlive { get; }
    public bool IsConnected { get; }
    public bool IsScpFaction { get; }
}

public static class Scp049SuccessionPolicy
{
    public static Scp0492SuccessionCandidate? SelectCandidate(IEnumerable<Scp0492SuccessionCandidate> candidates)
    {
        if (candidates is null)
        {
            throw new ArgumentNullException(nameof(candidates));
        }

        return candidates
            .Where(candidate => candidate is not null
                && candidate.IsAlive
                && candidate.IsConnected
                && candidate.IsScpFaction
                && !double.IsNaN(candidate.CurrentHealth)
                && !double.IsInfinity(candidate.CurrentHealth)
                && candidate.CurrentHealth > 0d)
            .OrderByDescending(candidate => candidate.CurrentHealth)
            .ThenBy(candidate => candidate.PlayerId)
            .FirstOrDefault();
    }
}
