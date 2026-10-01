namespace EmergencyEvents.RoleVariants.WorldEffects;

public interface IWorldEffect
{
    WorldEffectInstance Instance { get; }

    void Tick(double now);

    void Cleanup(string reason);
}
