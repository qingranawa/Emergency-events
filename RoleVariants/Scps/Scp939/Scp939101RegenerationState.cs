using System;

namespace EmergencyEvents.RoleVariants.Scps.Scp939;

/// <summary>Bounded combat-to-regeneration clock. First heal is at +5s.</summary>
public sealed class Scp939101RegenerationState
{
    private readonly double outOfCombatSeconds;
    private readonly double regenerationIntervalSeconds;
    private double nextHealAt;
    private bool waitingForCombatExit;

    public Scp939101RegenerationState(double outOfCombatSeconds = 3d, double regenerationIntervalSeconds = 2d)
    {
        this.outOfCombatSeconds = Math.Max(0d, outOfCombatSeconds);
        this.regenerationIntervalSeconds = Math.Max(0.01d, regenerationIntervalSeconds);
    }

    public void OnDamage(double now)
    {
        waitingForCombatExit = true;
        nextHealAt = now + outOfCombatSeconds + regenerationIntervalSeconds;
    }

    public int Advance(double now)
    {
        if (!waitingForCombatExit || now < nextHealAt)
        {
            return 0;
        }

        int due = 0;
        while (now >= nextHealAt)
        {
            due++;
            nextHealAt += regenerationIntervalSeconds;
        }

        return due;
    }

    public bool IsRegenerating(double now) => waitingForCombatExit && now >= nextHealAt - regenerationIntervalSeconds;

    public void Reset()
    {
        waitingForCombatExit = false;
        nextHealAt = 0d;
    }
}
