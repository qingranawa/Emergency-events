using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Abilities;

public sealed class RequiredAbilityStep
{
    public RequiredAbilityStep(Func<bool> apply, Action rollback) { Apply = apply; Rollback = rollback; }
    public Func<bool> Apply { get; }
    public Action Rollback { get; }
}

/// <summary>Behavior-local required steps. AbilityRuntime still owns cooldown commit.</summary>
public static class RequiredAbilityEffects
{
    public static bool TryApply(out string reason, params RequiredAbilityStep[] steps)
    {
        var attempted = new Stack<RequiredAbilityStep>();
        try
        {
            foreach (RequiredAbilityStep step in steps)
            {
                attempted.Push(step);
                if (!step.Apply()) { Rollback(attempted); reason = "EffectUnavailable"; return false; }
            }
            reason = "Activated";
            return true;
        }
        catch
        {
            Rollback(attempted);
            reason = "EffectUnavailable";
            return false;
        }
    }
    // Only call for explicitly documented degradable sub-effects (e.g. Musician's extra 1853 layer).
    public static bool TryOptional(Func<bool> apply)
    {
        try { return apply(); }
        catch { return false; }
    }
    private static void Rollback(Stack<RequiredAbilityStep> steps)
    {
        while (steps.Count > 0)
        {
            try { steps.Pop().Rollback(); }
            catch { /* Continue releasing the remaining successfully established steps. */ }
        }
    }
}
