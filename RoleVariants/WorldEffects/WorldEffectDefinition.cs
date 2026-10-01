using System;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class WorldEffectDefinition
{
    public WorldEffectDefinition(
        string effectId,
        WorldEffectTag tags,
        bool isCleanseable,
        bool uniquePerScope,
        Func<WorldEffectInstance, IWorldEffect> factory)
    {
        if (string.IsNullOrWhiteSpace(effectId))
        {
            throw new ArgumentException("EffectId is required.", nameof(effectId));
        }

        if (tags == WorldEffectTag.None)
        {
            throw new ArgumentException("At least one typed world-effect tag is required.", nameof(tags));
        }

        EffectId = effectId.Trim();
        Tags = tags;
        IsCleanseable = isCleanseable;
        UniquePerScope = uniquePerScope;
        Factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public string EffectId { get; }
    public WorldEffectTag Tags { get; }
    public bool IsCleanseable { get; }
    public bool UniquePerScope { get; }
    internal Func<WorldEffectInstance, IWorldEffect> Factory { get; }
}
