using System;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>
/// Splits M01's opening Security pool into matched Guard/Infiltrator pairs.
/// </summary>
public static class OpeningSecurityAllocator
{
    public const string OddSlotFallbackReason = "SecuritySplitOddSlotFallback";

    public static SecurityOpeningAllocation Allocate(int securitySlotCount)
    {
        if (securitySlotCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(securitySlotCount));
        }

        int pairs = securitySlotCount / 2;
        int unmatchedGuard = securitySlotCount % 2;

        return new SecurityOpeningAllocation(
            facilityGuardCount: pairs + unmatchedGuard,
            chaosInfiltratorCount: pairs,
            fallbackReason: unmatchedGuard == 0 ? null : OddSlotFallbackReason);
    }
}

/// <summary>
/// Immutable result for the opening Security pool split.
/// </summary>
public sealed class SecurityOpeningAllocation
{
    public SecurityOpeningAllocation(int facilityGuardCount, int chaosInfiltratorCount, string? fallbackReason)
    {
        FacilityGuardCount = facilityGuardCount;
        ChaosInfiltratorCount = chaosInfiltratorCount;
        FallbackReason = fallbackReason;
    }

    public int FacilityGuardCount { get; }

    public int ChaosInfiltratorCount { get; }

    public string? FallbackReason { get; }

    public int TotalSlots => FacilityGuardCount + ChaosInfiltratorCount;
}
