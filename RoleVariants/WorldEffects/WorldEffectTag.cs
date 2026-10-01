using System;

namespace EmergencyEvents.RoleVariants.WorldEffects;

[Flags]
public enum WorldEffectTag
{
    None = 0,
    Biohazard = 1 << 0,
    Contamination = 1 << 1,
    RoomPersistent = 1 << 2,
    Scp049 = 1 << 3,
    Cleanseable = 1 << 4,
    Scp173 = 1 << 5,
}

public enum WorldEffectScopeType
{
    Room,
}

public enum WorldEffectCleanupKind
{
    Expired,
    Cleansed,
    RoundEnd,
    PluginDisabled,
    RuntimeReset,
    TickFailed,
}

public static class WorldEffectIds
{
    public const string Scp049Contamination = "scp049.contamination";
}
