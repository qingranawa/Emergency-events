using System;
using System.Collections.Generic;
namespace EmergencyEvents.RoleVariants.Validation;
public static class SafeTeleportPolicy
{
    public static bool TrySelect<T>(IEnumerable<T> candidates,Func<T,bool> validate,out T selected)
    {
        foreach(T candidate in candidates) if(validate(candidate)) { selected=candidate; return true; }
        selected=default!;
        return false;
    }
    public static bool Accept(bool ground,double normalY,double groundDistance,bool overlap,bool sameRoom,bool clearDoorApproach=true) => ground && normalY>=0.7d && groundDistance>=0 && groundDistance<=6d && !overlap && sameRoom && clearDoorApproach;
}
public static class ValidationProbePolicy
{
    public static bool ShouldRecord173Door(bool enabled,string role) => enabled && role=="Scp173";
}
public static class RoleChangeEventPolicy
{
    /// <summary>Denied role changes must not trigger variant lifecycle cleanup.</summary>
    public static bool ShouldProcess(bool isAllowed) => isAllowed;
}
