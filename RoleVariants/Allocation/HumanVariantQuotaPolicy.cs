using System;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>Frozen Phase 2 human Variant ratio for opening D-Class and Scientist slots.</summary>
public static class HumanVariantQuotaPolicy
{
    private static readonly int[] SmallRosterSpecialCounts = { 0, 1, 1, 2, 3, 3, 4, 5, 6, 6, 7 };

    public static int GetSpecialCount(int slots)
    {
        if (slots < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slots));
        }

        if (slots <= 10)
        {
            return SmallRosterSpecialCounts[slots];
        }

        int special = (int)Math.Round(slots * 0.70d, MidpointRounding.AwayFromZero);
        return Math.Min(special, slots - 1);
    }
}
