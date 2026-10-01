namespace EmergencyEvents.RoleVariants.Presentation;

public enum BadgeVisibility
{
    SelfOnly,
    AlliesOnly,
    Global,
}

/// <summary>
/// Badge content and its two independent display surfaces.
/// </summary>
public sealed class VariantBadgeDefinition
{
    public VariantBadgeDefinition(string text, BadgeVisibility visibility, bool showOverhead, bool showInPlayerList)
    {
        Text = text ?? string.Empty;
        Visibility = visibility;
        ShowOverhead = showOverhead;
        ShowInPlayerList = showInPlayerList;
    }

    public string Text { get; }

    public BadgeVisibility Visibility { get; }

    public bool ShowOverhead { get; }

    public bool ShowInPlayerList { get; }
}
