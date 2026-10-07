namespace EmergencyEvents.RoleVariants.Presentation;

/// <summary>Owns only overhead text and its display mask; never rank fields.</summary>
public sealed class BadgeProjectionSnapshot
{
    public BadgeProjectionSnapshot(string text, int mask) { Text = text ?? string.Empty; Mask = mask; }
    public string Text { get; }
    public int Mask { get; }
    public BadgeProjectionSnapshot Project(string badge, bool visible, int customInfoFlag) => visible
        ? new BadgeProjectionSnapshot(string.IsNullOrWhiteSpace(Text) ? badge : badge + " · " + Text, Mask | customInfoFlag)
        : this;
}
