using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Abilities;

public sealed class AbilityActivationResult
{
    public AbilityActivationResult(bool activated, string reasonCode, string? abilityId, double cooldownRemaining)
    {
        Activated = activated;
        ReasonCode = reasonCode;
        AbilityId = abilityId;
        CooldownRemaining = cooldownRemaining;
    }

    public bool Activated { get; }
    public string ReasonCode { get; }
    public string? AbilityId { get; }
    public double CooldownRemaining { get; }
}

/// <summary>Single activation/cooldown path for every active ability slot.</summary>
public sealed class AbilityRuntime
{
    public AbilityActivationResult TryActivate(PlayerVariantState? state, long currentRoundId, ActiveAbilitySlot slot, double now, AbilityRegistry registry)
    {
        if (state is null || !state.IsActive(currentRoundId))
        {
            return new AbilityActivationResult(false, "VariantUnavailable", null, 0d);
        }

        ActiveAbilityDefinition? definition = null;
        foreach (ActiveAbilityDefinition candidate in state.Definition.ActiveAbilities)
        {
            if (candidate.Slot == slot)
            {
                definition = candidate;
                break;
            }
        }

        if (definition is null)
        {
            return new AbilityActivationResult(false, "AbilityUnavailable", null, 0d);
        }

        if (!state.IsReady(definition.AbilityId, now))
        {
            return new AbilityActivationResult(false, "AbilityCooldown", definition.AbilityId, state.CooldownRemaining(definition.AbilityId, now));
        }

        if (!registry.TryGet(definition.AbilityId, out IActiveAbilityBehavior? behavior) || behavior is null)
        {
            return new AbilityActivationResult(false, "AbilityUnavailable", definition.AbilityId, 0d);
        }

        if (!behavior.CanActivate(state, now, out string reason))
        {
            return new AbilityActivationResult(false, string.IsNullOrEmpty(reason) ? "AbilityRejected" : reason, definition.AbilityId, 0d);
        }

        if (!behavior.Activate(state, now, out reason))
        {
            return new AbilityActivationResult(false, string.IsNullOrEmpty(reason) ? "AbilityRejected" : reason, definition.AbilityId, 0d);
        }

        state.StartCooldown(definition.AbilityId, now, definition.CooldownSeconds);
        return new AbilityActivationResult(true, "Activated", definition.AbilityId, definition.CooldownSeconds);
    }
}
