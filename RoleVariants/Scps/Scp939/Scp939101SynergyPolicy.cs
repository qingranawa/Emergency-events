namespace EmergencyEvents.RoleVariants.Scps.Scp939;

public static class Scp939101SynergyPolicy
{
    public const double MovementMultiplier = 1.10d;

    public const double DamageMultiplier = 1.03d;

    public static bool IsActive(bool hasOtherLiving939InSameZone) => hasOtherLiving939InSameZone;
}
