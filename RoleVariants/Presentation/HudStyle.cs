using System;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Presentation;

/// <summary>Shared, conservative rich-text vocabulary for player hints.</summary>
public static class HudStyle
{
    public const string Muted = "#93A4B0";
    public const string Text = "#DCE5E8";
    public const string Ready = "#92C6A2";
    public const string Cooldown = "#D9AD64";
    public const string Warning = "#E5A36D";
    public const string Command = "#8CBBCB";

    public static string Faction(RoleFaction faction) => faction switch
    {
        RoleFaction.ClassD => "#D6A15A",
        RoleFaction.Foundation => "#8CBBCB",
        RoleFaction.Chaos => "#8DB69A",
        RoleFaction.Scp => "#CF7777",
        _ => Muted,
    };

    // Angle brackets are replaced with visibly similar full-width characters:
    // no user-provided value can introduce or close a rich-text tag.
    public static string Escape(string? text) => (text ?? string.Empty)
        .Replace('<', '＜').Replace('>', '＞').Replace('\r', ' ').Replace('\n', ' ');
    public static string Color(string color, string text) => $"<color={color}>{text}</color>";
    public static string Alert(string text) => Color(Warning, $"提示 · {Escape(text)}");
}
