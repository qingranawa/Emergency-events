using System;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class WorldEffectScope : IEquatable<WorldEffectScope>
{
    private WorldEffectScope(WorldEffectScopeType type, string scopeId)
    {
        Type = type;
        ScopeId = scopeId;
    }

    public WorldEffectScopeType Type { get; }

    public string ScopeId { get; }

    public static WorldEffectScope ForRoom(string roomId)
    {
        if (string.IsNullOrWhiteSpace(roomId))
        {
            throw new ArgumentException("A stable room identity is required.", nameof(roomId));
        }

        return new WorldEffectScope(WorldEffectScopeType.Room, roomId.Trim());
    }

    public bool Equals(WorldEffectScope? other)
    {
        return other is not null && Type == other.Type && string.Equals(ScopeId, other.ScopeId, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as WorldEffectScope);

    public override int GetHashCode() => unchecked(((int)Type * 397) ^ StringComparer.Ordinal.GetHashCode(ScopeId));

    public override string ToString() => $"{Type}:{ScopeId}";
}
