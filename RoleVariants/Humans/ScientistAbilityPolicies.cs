using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;

namespace EmergencyEvents.RoleVariants.Humans;

public sealed class BrightTransferState
{
    public const int MaximumTransfers = 2;

    public int CommittedTransfers { get; private set; }

    public bool TryCommitTransfer(bool swapSupported)
    {
        if (!swapSupported || CommittedTransfers >= MaximumTransfers)
        {
            return false;
        }

        CommittedTransfers++;
        return true;
    }

    public void Reset() => CommittedTransfers = 0;
}

public sealed class ProximityCooldownState
{
    private double nextTriggerAt = double.NegativeInfinity;

    public bool TryTrigger(double now, double cooldownSeconds)
    {
        if (now < nextTriggerAt)
        {
            return false;
        }

        nextTriggerAt = now + Math.Max(0d, cooldownSeconds);
        return true;
    }

    public void Reset() => nextTriggerAt = double.NegativeInfinity;
}

public static class ScientistAbilityPolicies
{
    public static double KondrakiHeal(double currentHealth, double requestedHealing)
    {
        return KondrakiHealToCeiling(currentHealth, requestedHealing, 150d);
    }

    public static double KondrakiHealToCeiling(double currentHealth, double requestedHealing, double healingCeiling)
    {
        double health = Math.Max(0d, currentHealth);
        double ceiling = double.IsNaN(healingCeiling) || double.IsInfinity(healingCeiling)
            ? 150d
            : Math.Max(0d, healingCeiling);
        return health >= ceiling ? health : Math.Min(ceiling, health + Math.Max(0d, requestedHealing));
    }
}

public sealed class MaynardHealthChange
{
    public MaynardHealthChange(double maxHealth, double health)
    {
        MaxHealth = maxHealth;
        Health = health;
    }

    public double MaxHealth { get; }

    public double Health { get; }
}

public static class MaynardMaxHealthPolicy
{
    public const double MaximumHealth = 300d;

    /// <summary>
    /// Current role families: ClassD/Scientist +2; Guard/Tutorial +3; NtfPrivate/NtfSpecialist and
    /// ChaosRifleman/ChaosConscript +5; NtfSergeant/ChaosMarauder +6; NtfCaptain/ChaosRepressor +8.
    /// NtfSpecialist follows the lower MTF family; ChaosRepressor is the current Suppressor equivalent.
    /// </summary>
    public static int GetKillBonus(string? roleId)
    {
        return roleId switch
        {
            "ClassD" or "Scientist" => 2,
            "FacilityGuard" or "Tutorial" => 3,
            "NtfPrivate" or "NtfSpecialist" or "ChaosRifleman" or "ChaosConscript" => 5,
            "NtfSergeant" or "ChaosMarauder" => 6,
            "NtfCaptain" or "ChaosRepressor" => 8,
            _ => 0,
        };
    }

    public static MaynardHealthChange ApplyKill(double currentMaxHealth, double currentHealth, string? victimRoleId)
    {
        return ApplyKillWithCeiling(currentMaxHealth, currentHealth, victimRoleId, MaximumHealth);
    }

    public static MaynardHealthChange ApplyKillWithCeiling(double currentMaxHealth, double currentHealth, string? victimRoleId, double maximumHealth)
    {
        double cap = double.IsNaN(maximumHealth) || double.IsInfinity(maximumHealth) ? MaximumHealth : Math.Max(1d, maximumHealth);
        double maxHealth = Math.Max(0d, Math.Min(cap, currentMaxHealth));
        double health = Math.Max(0d, Math.Min(maxHealth, currentHealth));
        double increase = Math.Min(GetKillBonus(victimRoleId), cap - maxHealth);
        return new MaynardHealthChange(maxHealth + increase, Math.Min(maxHealth + increase, health + increase));
    }
}

public sealed class MaynardSafeModeState
{
    private long roundId;
    private double expiresAt;

    public double ExpiresAt => expiresAt;

    public void Start(long roundId, double expiresAt)
    {
        this.roundId = roundId;
        this.expiresAt = expiresAt;
    }

    public bool BlocksIncomingDamage(long currentRoundId, double now) => IsActive(currentRoundId, now);

    public bool BlocksOutgoingDamage(long currentRoundId, double now) => IsActive(currentRoundId, now);

    public bool IsActive(long currentRoundId, double now) => roundId == currentRoundId && currentRoundId != 0 && now < expiresAt;

    public void Clear()
    {
        roundId = 0;
        expiresAt = 0d;
    }
}

public enum ResearchScpItem
{
    SCP207,
    SCP018,
    SCP268,
    SCP1853,
}

public sealed class ResearchScpItemPool
{
    private readonly List<ResearchScpItem> enabled;

    public ResearchScpItemPool(bool scp207Enabled, bool scp018Enabled, bool scp268Enabled, bool scp1853Enabled)
    {
        enabled = new[]
        {
            scp207Enabled ? ResearchScpItem.SCP207 : (ResearchScpItem?)null,
            scp018Enabled ? ResearchScpItem.SCP018 : (ResearchScpItem?)null,
            scp268Enabled ? ResearchScpItem.SCP268 : (ResearchScpItem?)null,
            scp1853Enabled ? ResearchScpItem.SCP1853 : (ResearchScpItem?)null,
        }.Where(item => item.HasValue).Select(item => item!.Value).ToList();
    }

    public bool HasItems => enabled.Count > 0;

    public IReadOnlyList<ResearchScpItem> Items => enabled.AsReadOnly();

    public bool MarkUnavailable(ResearchScpItem item) => enabled.Remove(item);

    public ResearchScpItem? Select(IRandomSource random)
    {
        if (random is null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        if (enabled.Count == 0)
        {
            return null;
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

        int index = Math.Min(enabled.Count - 1, (int)(value * enabled.Count));
        return enabled[index];
    }
}

public sealed class MaynardActivationResult
{
    public MaynardActivationResult(bool activated, string reasonCode, double cooldownExpiresAt)
    {
        Activated = activated;
        ReasonCode = reasonCode;
        CooldownExpiresAt = cooldownExpiresAt;
    }

    public bool Activated { get; }

    public string ReasonCode { get; }

    public double CooldownExpiresAt { get; }
}

public static class MaynardActivationPolicy
{
    public static MaynardActivationResult TryStartExperiment(bool spawnRoomAvailable, double now, double cooldownSeconds)
    {
        return spawnRoomAvailable
            ? new MaynardActivationResult(true, "Activated", now + Math.Max(0d, cooldownSeconds))
            : new MaynardActivationResult(false, "MaynardSpawnRoomUnavailable", now);
    }

    public static bool CanCommitResearch(int currentHealth, int healthCost, bool inventoryAvailable)
    {
        return inventoryAvailable && currentHealth > healthCost;
    }
}
