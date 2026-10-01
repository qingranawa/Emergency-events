using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>Allocates Scientist Variants with named-doctor and Maynard priority.</summary>
public static class ScientistOpeningAllocator
{
    public const string MaynardSpawnRoomUnavailableReason = "MaynardSpawnRoomUnavailable";

    public static ScientistVariantAllocation Allocate(
        int slots,
        IReadOnlyList<RoleVariantDefinition> candidates,
        IRandomSource random,
        RoleVariantSelectionContext context,
        bool scp079Present,
        bool maynardSpawnRoomAvailable)
    {
        if (slots < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slots));
        }

        if (candidates is null)
        {
            throw new ArgumentNullException(nameof(candidates));
        }

        if (random is null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        int targetSpecialCount = HumanVariantQuotaPolicy.GetSpecialCount(slots);
        List<RoleVariantDefinition> eligible = candidates
            .Where(candidate => candidate is not null
                && candidate.Enabled
                && candidate.MaxPerRound > 0
                && candidate.Weight > 0d
                && candidate.Validate().Count == 0
                && (candidate.Eligibility is null || candidate.Eligibility(context)))
            .GroupBy(candidate => candidate.VariantId, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();
        List<RoleVariantDefinition> selected = new List<RoleVariantDefinition>(targetSpecialCount);
        List<string> fallbackReasons = new List<string>();

        List<RoleVariantDefinition> horsemen = eligible
            .Where(candidate => candidate.HumanVariantKind == HumanVariantKind.NamedDoctor)
            .ToList();
        if (targetSpecialCount > 0)
        {
            selected.AddRange(ScpRosterAllocator.Allocate(1, horsemen, random, context));
        }

        int reservedVanillaForMaynard = 0;
        bool maynardRuleApplies = scp079Present && targetSpecialCount >= 2;
        RoleVariantDefinition? maynard = eligible.FirstOrDefault(candidate => candidate.HumanVariantKind == HumanVariantKind.SpecialAlignment
            && string.Equals(candidate.VariantId, "scientist.maynard", StringComparison.Ordinal));
        bool maynardEligible = maynardRuleApplies && maynard is not null;
        if (maynardEligible)
        {
            if (maynardSpawnRoomAvailable)
            {
                selected.Add(maynard!);
            }
            else
            {
                reservedVanillaForMaynard = 1;
                fallbackReasons.Add(MaynardSpawnRoomUnavailableReason);
            }
        }

        int remainingSpecialCount = Math.Max(0, targetSpecialCount - selected.Count - reservedVanillaForMaynard);
        List<RoleVariantDefinition> specialists = eligible
            .Where(candidate => candidate.HumanVariantKind == HumanVariantKind.Specialist)
            .Where(candidate => selected.All(existing => !string.Equals(existing.VariantId, candidate.VariantId, StringComparison.Ordinal)))
            .ToList();
        IReadOnlyList<RoleVariantDefinition> selectedSpecialists = ScpRosterAllocator.Allocate(remainingSpecialCount, specialists, random, context);
        selected.AddRange(selectedSpecialists);
        if (selectedSpecialists.Count < remainingSpecialCount)
        {
            fallbackReasons.Add(HumanOpeningVariantAllocator.PoolExhaustedFallbackReason);
        }

        return new ScientistVariantAllocation(
            targetSpecialCount,
            selected,
            slots - selected.Count,
            maynardEligible,
            fallbackReasons);
    }
}

/// <summary>Immutable result for the priority-based Scientist opening pool.</summary>
public sealed class ScientistVariantAllocation
{
    public ScientistVariantAllocation(
        int targetSpecialCount,
        IEnumerable<RoleVariantDefinition> selectedVariants,
        int vanillaCount,
        bool maynardEligible,
        IEnumerable<string> fallbackReasons)
    {
        if (targetSpecialCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetSpecialCount));
        }

        if (selectedVariants is null)
        {
            throw new ArgumentNullException(nameof(selectedVariants));
        }

        if (vanillaCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(vanillaCount));
        }

        if (fallbackReasons is null)
        {
            throw new ArgumentNullException(nameof(fallbackReasons));
        }

        TargetSpecialCount = targetSpecialCount;
        SelectedVariants = Array.AsReadOnly(selectedVariants.ToArray());
        VanillaCount = vanillaCount;
        MaynardEligible = maynardEligible;
        FallbackReasons = Array.AsReadOnly(fallbackReasons.Distinct(StringComparer.Ordinal).ToArray());
    }

    public int TargetSpecialCount { get; }

    public IReadOnlyList<RoleVariantDefinition> SelectedVariants { get; }

    public int VanillaCount { get; }

    public bool MaynardEligible { get; }

    public IReadOnlyList<string> FallbackReasons { get; }
}
