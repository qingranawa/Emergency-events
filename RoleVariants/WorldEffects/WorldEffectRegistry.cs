using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class WorldEffectRegistry
{
    private readonly Dictionary<string, WorldEffectDefinition> definitions = new Dictionary<string, WorldEffectDefinition>(StringComparer.Ordinal);

    public int Count => definitions.Count;

    public void Register(WorldEffectDefinition definition)
    {
        if (definition is null)
        {
            throw new ArgumentNullException(nameof(definition));
        }

        if (definitions.ContainsKey(definition.EffectId))
        {
            throw new InvalidOperationException($"World effect '{definition.EffectId}' is already registered.");
        }

        definitions.Add(definition.EffectId, definition);
    }

    public bool TryGet(string effectId, out WorldEffectDefinition? definition) => definitions.TryGetValue(effectId, out definition);
}
