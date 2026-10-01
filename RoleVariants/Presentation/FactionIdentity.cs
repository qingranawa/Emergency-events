using System;
using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Presentation;

/// <summary>Central Phase 1 role-to-faction mapping and ally resolution.</summary>
public static class FactionIdentity
{
    private static readonly HashSet<string> ScpRoles = new HashSet<string>(StringComparer.Ordinal)
    {
        "Scp049", "Scp079", "Scp096", "Scp106", "Scp173", "Scp3114", "Scp939", "Scp0492",
    };

    private static readonly HashSet<string> FoundationRoles = new HashSet<string>(StringComparer.Ordinal)
    {
        "FacilityGuard", "Scientist", "NtfPrivate", "NtfSergeant", "NtfSpecialist", "NtfCaptain",
    };

    private static readonly HashSet<string> ChaosRoles = new HashSet<string>(StringComparer.Ordinal)
    {
        "ChaosConscript", "ChaosRifleman", "ChaosMarauder", "ChaosRepressor",
    };

    public static RoleFaction Resolve(string? roleId)
    {
        if (string.IsNullOrEmpty(roleId))
        {
            return RoleFaction.Unknown;
        }

        if (ScpRoles.Contains(roleId!))
        {
            return RoleFaction.Scp;
        }

        if (FoundationRoles.Contains(roleId!))
        {
            return RoleFaction.Foundation;
        }

        if (ChaosRoles.Contains(roleId!))
        {
            return RoleFaction.Chaos;
        }

        if (roleId == "ClassD")
        {
            return RoleFaction.ClassD;
        }

        return RoleFaction.Unknown;
    }

    public static RoleFaction Resolve(string? roleId, RoleFaction? m07Override)
    {
        return m07Override ?? Resolve(roleId);
    }

    public static bool AreAllies(string? viewerRoleId, string? targetRoleId)
    {
        RoleFaction viewer = Resolve(viewerRoleId);
        return viewer != RoleFaction.Unknown && viewer == Resolve(targetRoleId);
    }

    public static bool AreAllies(
        string? viewerRoleId,
        RoleFaction? viewerOverride,
        string? targetRoleId,
        RoleFaction? targetOverride)
    {
        RoleFaction viewer = Resolve(viewerRoleId, viewerOverride);
        return viewer != RoleFaction.Unknown && viewer == Resolve(targetRoleId, targetOverride);
    }
}
