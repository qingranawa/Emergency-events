namespace EmergencyEvents.RoleVariants.Presentation;

public static class VariantBadgePolicy
{
    public static bool ShouldShowOverhead(VariantBadgeDefinition badge, bool isSelf, bool areAllies)
    {
        return badge.ShowOverhead && IsVisible(badge.Visibility, isSelf, areAllies);
    }

    public static bool ShouldShowInPlayerList(VariantBadgeDefinition badge, bool isSelf, bool areAllies)
    {
        return badge.ShowInPlayerList && IsVisible(badge.Visibility, isSelf, areAllies);
    }

    private static bool IsVisible(BadgeVisibility visibility, bool isSelf, bool areAllies)
    {
        return visibility switch
        {
            BadgeVisibility.SelfOnly => isSelf,
            BadgeVisibility.AlliesOnly => isSelf || areAllies,
            BadgeVisibility.Global => true,
            _ => false,
        };
    }
}
