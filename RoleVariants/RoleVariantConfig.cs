namespace EmergencyEvents.RoleVariants;

/// <summary>Phase 1 knobs only; future character content stays out of this config.</summary>
public sealed class RoleVariantConfig
{
    public bool Enabled { get; set; } = true;
    public bool OpeningSecuritySplitEnabled { get; set; } = true;
    public bool ScpVariantSystemEnabled { get; set; } = true;
    public bool Scp93953Enabled { get; set; } = true;
    public bool Scp93989Enabled { get; set; } = true;
    public bool Scp939101Enabled { get; set; } = true;
    public int Scp93953Health { get; set; } = 2700;
    public int Scp93989Health { get; set; } = 3200;
    public int Scp939101Health { get; set; } = 3000;
    public double Scp93953StealthCooldownSeconds { get; set; } = 50d;
    public double Scp93953StealthDurationSeconds { get; set; } = 15d;
    public double Scp93953AmbushBonusFraction { get; set; } = 0.15d;
    public double Scp93989SlowFraction { get; set; } = 0.10d;
    public double Scp93989SlowDurationSeconds { get; set; } = 3d;
    public double Scp939101DashCooldownSeconds { get; set; } = 45d;
    public double Scp939101DashDamage { get; set; } = 35d;
    public double Scp939101DashKnockbackForce { get; set; } = 1.5d;
    public double Scp939101RegenerationOutOfCombatSeconds { get; set; } = 3d;
    public double Scp939101RegenerationIntervalSeconds { get; set; } = 2d;
    public double Scp939101RegenerationHealthPerTick { get; set; } = 5d;
    public double Scp939101FearRadiusMeters { get; set; } = 3d;
    public double Scp939101FearDurationSeconds { get; set; } = 0.5d;
    public double Scp939101DashDistanceMeters { get; set; } = 4d;
    public double Scp939101SynergyMovementMultiplier { get; set; } = 1.10d;
    public double Scp939101SynergyDamageMultiplier { get; set; } = 1.03d;
}
