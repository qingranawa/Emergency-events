using System;

namespace EmergencyEvents.RoleVariants.Scps.Scp939;

/// <summary>Position-only stationary-charge state; camera rotation is not input.</summary>
public sealed class Scp93953AmbushState
{
    private readonly double stationarySeconds;
    private double stationarySince;
    private bool hasPosition;
    private double x;
    private double y;
    private double z;
    private bool consumed;

    public Scp93953AmbushState(double stationarySeconds = 3d)
    {
        this.stationarySeconds = stationarySeconds;
    }

    public bool IsArmed(double now)
    {
        return hasPosition && !consumed && now - stationarySince >= stationarySeconds;
    }

    public void ObservePosition(double now, double nextX, double nextY, double nextZ, double movementEpsilon = 0.01d)
    {
        if (!hasPosition)
        {
            hasPosition = true;
            stationarySince = now;
            x = nextX;
            y = nextY;
            z = nextZ;
            return;
        }

        double dx = nextX - x;
        double dy = nextY - y;
        double dz = nextZ - z;
        if (dx * dx + dy * dy + dz * dz > movementEpsilon * movementEpsilon)
        {
            stationarySince = now;
            consumed = false;
        }

        x = nextX;
        y = nextY;
        z = nextZ;
    }

    public bool TryConsumeEnemyHit(double now, bool enemyTarget, out double damageMultiplier)
    {
        damageMultiplier = 1d;
        if (!enemyTarget || !IsArmed(now))
        {
            return false;
        }

        consumed = true;
        damageMultiplier = 1.15d;
        return true;
    }

    public void Reset()
    {
        hasPosition = false;
        consumed = false;
        stationarySince = 0d;
    }
}
