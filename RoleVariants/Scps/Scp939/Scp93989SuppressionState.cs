using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Scps.Scp939;

/// <summary>Per-source slow expiry; refreshes a target timer without stacking.</summary>
public sealed class Scp93989SuppressionState
{
    private readonly Dictionary<int, double> expiresAt = new Dictionary<int, double>();
    private readonly double durationSeconds;

    public const double SlowFraction = 0.10d;

    public const double DefaultDurationSeconds = 3d;

    public Scp93989SuppressionState(double durationSeconds = DefaultDurationSeconds)
    {
        this.durationSeconds = durationSeconds < 0d ? 0d : durationSeconds;
    }

    public void OnSuccessfulEnemyHit(int targetId, double now)
    {
        expiresAt[targetId] = now + durationSeconds;
    }

    public bool IsActive(int targetId, double now)
    {
        if (!expiresAt.TryGetValue(targetId, out double expiry))
        {
            return false;
        }

        if (now >= expiry)
        {
            expiresAt.Remove(targetId);
            return false;
        }

        return true;
    }

    public void RemoveTarget(int targetId) => expiresAt.Remove(targetId);

    public void Clear() => expiresAt.Clear();
}
