using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>Weighted unique selection for one human opening role pool.</summary>
public static class HumanOpeningVariantAllocator
{
    public const string PoolExhaustedFallbackReason = "VariantPoolExhaustedFallback";

    public static HumanVariantAllocation Allocate(
        int slots,
        IReadOnlyList<RoleVariantDefinition> candidates,
        IRandomSource random,
        RoleVariantSelectionContext context)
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

        int target = HumanVariantQuotaPolicy.GetSpecialCount(slots);
        IReadOnlyList<RoleVariantDefinition> selected = ScpRosterAllocator.Allocate(target, candidates, random, context);
        string? fallbackReason = selected.Count < target ? PoolExhaustedFallbackReason : null;
        return new HumanVariantAllocation(target, selected, slots - selected.Count, fallbackReason);
    }
}

/// <summary>Result of filling the special portion of one human role pool.</summary>
public sealed class HumanVariantAllocation
{
    public HumanVariantAllocation(
        int targetSpecialCount,
        IEnumerable<RoleVariantDefinition> selectedVariants,
        int vanillaCount,
        string? fallbackReason)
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

        TargetSpecialCount = targetSpecialCount;
        SelectedVariants = Array.AsReadOnly(selectedVariants.ToArray());
        VanillaCount = vanillaCount;
        FallbackReason = fallbackReason;
    }

    public int TargetSpecialCount { get; }

    public IReadOnlyList<RoleVariantDefinition> SelectedVariants { get; }

    public int VanillaCount { get; }

    public string? FallbackReason { get; }
}
