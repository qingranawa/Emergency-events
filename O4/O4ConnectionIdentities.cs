using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EmergencyEvents.O4;

internal sealed class O4ConnectionIdentities
{
    private readonly Dictionary<object, string> ids = new Dictionary<object, string>(ReferenceComparer.Instance);
    private readonly int limit;
    private long next = 1;

    public O4ConnectionIdentities(int limit) => this.limit = limit;

    public string? GetOrAssign(object connection, int playerId)
    {
        if (ids.TryGetValue(connection, out string? id)) return id;
        if (ids.Count >= limit || next == long.MaxValue) return null;
        id = $"O4-{next++:00}";
        ids[connection] = id;
        return id;
    }

    public bool TryGet(object connection, out string? id) => ids.TryGetValue(connection, out id);
    public void Remove(object connection, int playerId) => ids.Remove(connection);
    public void Clear() { ids.Clear(); next = 1; }

    private sealed class ReferenceComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceComparer Instance = new ReferenceComparer();
        public new bool Equals(object? x, object? y) => ReferenceEquals(x, y);
        public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
    }
}
