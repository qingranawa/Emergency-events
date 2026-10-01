using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Abilities;

public interface IActiveAbilityBehavior
{
    bool CanActivate(PlayerVariantState state, double now, out string reasonCode);
    bool Activate(PlayerVariantState state, double now, out string reasonCode);
}

public sealed class AbilityRegistry
{
    private readonly Dictionary<string, IActiveAbilityBehavior> behaviors = new Dictionary<string, IActiveAbilityBehavior>(StringComparer.Ordinal);

    public void Register(string abilityId, IActiveAbilityBehavior behavior)
    {
        if (string.IsNullOrWhiteSpace(abilityId))
        {
            throw new ArgumentException("AbilityId is required.", nameof(abilityId));
        }

        if (behavior is null)
        {
            throw new ArgumentNullException(nameof(behavior));
        }

        if (behaviors.ContainsKey(abilityId))
        {
            throw new InvalidOperationException($"Ability '{abilityId}' is already registered.");
        }

        behaviors.Add(abilityId, behavior);
    }

    public bool TryGet(string abilityId, out IActiveAbilityBehavior? behavior) => behaviors.TryGetValue(abilityId, out behavior);
}
