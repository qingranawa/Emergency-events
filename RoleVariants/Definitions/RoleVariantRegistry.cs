using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Definitions;

/// <summary>
/// Validates and stores stable VariantId definitions.
/// </summary>
public sealed class RoleVariantRegistry
{
    private readonly Dictionary<string, RoleVariantDefinition> definitions = new Dictionary<string, RoleVariantDefinition>(StringComparer.Ordinal);

    public IReadOnlyCollection<RoleVariantDefinition> Definitions => definitions.Values;

    public void Register(RoleVariantDefinition definition)
    {
        if (definition is null)
        {
            throw new ArgumentNullException(nameof(definition));
        }

        IReadOnlyList<string> errors = definition.Validate();
        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"Invalid role variant '{definition.VariantId}': {string.Join(",", errors)}.");
        }

        if (definitions.ContainsKey(definition.VariantId))
        {
            throw new InvalidOperationException($"Duplicate VariantId '{definition.VariantId}'.");
        }

        definitions.Add(definition.VariantId, definition);
    }

    public void RegisterRange(IEnumerable<RoleVariantDefinition> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        foreach (RoleVariantDefinition definition in values)
        {
            Register(definition);
        }
    }

    public bool TryGet(string variantId, out RoleVariantDefinition? definition)
    {
        return definitions.TryGetValue(variantId, out definition);
    }
}
