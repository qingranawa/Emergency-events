using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Scps.Scp939;

/// <summary>Generates a single entry event for each outside-to-inside radius transition.</summary>
public sealed class Scp939101FearRadiusState
{
    private readonly HashSet<int> inside = new HashSet<int>();

    public IReadOnlyCollection<int> Update(IEnumerable<KeyValuePair<int, double>> targetDistances, double radius)
    {
        if (targetDistances is null)
        {
            throw new ArgumentNullException(nameof(targetDistances));
        }

        HashSet<int> observedInside = new HashSet<int>();
        List<int> entered = new List<int>();
        foreach (KeyValuePair<int, double> target in targetDistances)
        {
            if (target.Value > radius)
            {
                continue;
            }

            observedInside.Add(target.Key);
            if (inside.Add(target.Key))
            {
                entered.Add(target.Key);
            }
        }

        inside.IntersectWith(observedInside);
        return entered.AsReadOnly();
    }

    public bool IsInside(int targetId) => inside.Contains(targetId);

    public void Forget(int targetId) => inside.Remove(targetId);

    public void Clear() => inside.Clear();
}
