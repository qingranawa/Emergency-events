using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>
/// Weighted sampling without replacement by stable VariantId. The injected random
/// source and ordered candidates make the result reproducible in tests.
/// </summary>
public static class ScpRosterAllocator
{
    public static IReadOnlyList<RoleVariantDefinition> Allocate(
        int slotCount,
        IReadOnlyList<RoleVariantDefinition> candidates,
        IRandomSource random,
        RoleVariantSelectionContext? context = null,
        Func<IReadOnlyList<RoleVariantDefinition>, RoleVariantDefinition, bool>? compatibility = null)
    {
        return AllocateWithPool(slotCount, candidates, random, context, out _, compatibility);
    }

    public static IReadOnlyList<RoleVariantDefinition> AllocateWithPool(
        int slotCount,
        IReadOnlyList<RoleVariantDefinition> candidates,
        IRandomSource random,
        RoleVariantSelectionContext? context,
        out IReadOnlyList<RoleVariantDefinition> candidatePool,
        Func<IReadOnlyList<RoleVariantDefinition>, RoleVariantDefinition, bool>? compatibility = null)
    {
        if (slotCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(slotCount));
        }

        if (candidates is null)
        {
            throw new ArgumentNullException(nameof(candidates));
        }

        if (random is null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        List<RoleVariantDefinition> pool = candidates
            .Where(candidate => candidate is not null
                && candidate.Enabled
                && candidate.MaxPerRound > 0
                && candidate.Weight > 0d
                && candidate.Validate().Count == 0)
            .GroupBy(candidate => candidate.VariantId, StringComparer.Ordinal)
            .Select(group => group.First())
            .Where(candidate => candidate.Eligibility is null || context is not null && candidate.Eligibility(context))
            .ToList();
        candidatePool = Array.AsReadOnly(pool.ToArray());

        List<RoleVariantDefinition> selected = new List<RoleVariantDefinition>(slotCount);
        Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.Ordinal);
        while (selected.Count < slotCount)
        {
            List<RoleVariantDefinition> eligible = pool
                .Where(candidate => ReadCount(counts, candidate.VariantId) < (candidate.Unique ? 1 : candidate.MaxPerRound))
                .Where(candidate => compatibility is null || compatibility(selected, candidate))
                .ToList();

            if (eligible.Count == 0)
            {
                break;
            }

            double totalWeight = eligible.Sum(candidate => candidate.Weight);
            double randomValue = random.NextUnit();
            if (double.IsNaN(randomValue) || randomValue < 0d)
            {
                randomValue = 0d;
            }
            else if (randomValue >= 1d)
            {
                randomValue = 0.9999999999999999d;
            }

            double draw = randomValue * totalWeight;
            RoleVariantDefinition choice = eligible[eligible.Count - 1];
            foreach (RoleVariantDefinition candidate in eligible)
            {
                draw -= candidate.Weight;
                if (draw < 0d)
                {
                    choice = candidate;
                    break;
                }
            }

            selected.Add(choice);
            counts[choice.VariantId] = ReadCount(counts, choice.VariantId) + 1;
            if (choice.Unique || counts[choice.VariantId] >= choice.MaxPerRound)
            {
                pool.Remove(choice);
            }
        }

        return selected.AsReadOnly();
    }

    private static int ReadCount(IReadOnlyDictionary<string, int> counts, string variantId)
    {
        return counts.TryGetValue(variantId, out int count) ? count : 0;
    }
}
