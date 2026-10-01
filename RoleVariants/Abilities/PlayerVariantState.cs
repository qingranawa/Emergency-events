using System;
using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Abilities;

/// <summary>State owned by one player and one M01 RoundId.</summary>
public sealed class PlayerVariantState
{
    private readonly Dictionary<string, double> cooldownUntil = new Dictionary<string, double>(StringComparer.Ordinal);

    public PlayerVariantState(long roundId, int playerId, RoleVariantDefinition definition, double assignedAt)
    {
        RoundId = roundId;
        PlayerId = playerId;
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        AssignedAt = assignedAt;
        IsCurrent = true;
        IsAlive = true;
    }

    public long RoundId { get; }
    public int PlayerId { get; }
    public RoleVariantDefinition Definition { get; }
    public double AssignedAt { get; }
    public bool IsCurrent { get; private set; }
    public bool IsAlive { get; private set; }
    public bool IsActive(long roundId) => IsCurrent && IsAlive && RoundId == roundId;

    public double CooldownRemaining(string abilityId, double now)
    {
        return cooldownUntil.TryGetValue(abilityId, out double readyAt) ? Math.Max(0d, readyAt - now) : 0d;
    }

    public bool IsReady(string abilityId, double now) => CooldownRemaining(abilityId, now) <= 0d;
    public void StartCooldown(string abilityId, double now, double durationSeconds) => cooldownUntil[abilityId] = now + Math.Max(0d, durationSeconds);
    public void ClearCooldowns() => cooldownUntil.Clear();
    public void MarkDead() => IsAlive = false;

    public void Cleanup()
    {
        IsCurrent = false;
        IsAlive = false;
        cooldownUntil.Clear();
    }
}
