using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.Scps;

/// <summary>Restores a captured room visual only while the value written by its lease remains current.</summary>
public static class RoomVisualLeasePolicy
{
    public static bool ShouldRestore<T>(T currentValue, T appliedValue)
    {
        return EqualityComparer<T>.Default.Equals(currentValue, appliedValue);
    }
}
