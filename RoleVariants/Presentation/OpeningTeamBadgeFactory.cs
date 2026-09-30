namespace EmergencyEvents.RoleVariants.Presentation;

/// <summary>Builds the existing opening Security/Chaos title as a private overhead badge.</summary>
public static class OpeningTeamBadgeFactory
{
    public static VariantBadgeDefinition Create(string text)
    {
        return new VariantBadgeDefinition(
            text,
            BadgeVisibility.AlliesOnly,
            showOverhead: true,
            showInPlayerList: false);
    }
}
