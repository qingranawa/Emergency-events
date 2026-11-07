using System;

namespace EmergencyEvents.RoleVariants;

internal static class AssignmentTransaction
{
    public static bool Register(Action registration, Action<Exception> rollback)
    {
        try { registration(); return true; }
        catch (Exception exception) { rollback(exception); return false; }
    }
}
