using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Humans;

/// <summary>One source's target DOTs. Refresh schedules five future ticks, never a T+0 tick.</summary>
public sealed class PoisonTickSchedule
{
    private readonly Dictionary<int, Dot> targets = new Dictionary<int, Dot>();
    public void Refresh(int targetId, double now) => targets[targetId] = new Dot(now + 1);
    public IReadOnlyList<KeyValuePair<int, int>> TakeDue(double now)
    {
        var due = new List<KeyValuePair<int, int>>();
        foreach (var pair in targets.ToArray())
        {
            int count = 0;
            while (pair.Value.Remaining > 0 && now >= pair.Value.NextTickAt)
            {
                pair.Value.Remaining--;
                pair.Value.NextTickAt += 1;
                count++;
            }
            if (count > 0) due.Add(new KeyValuePair<int,int>(pair.Key,count));
            if (pair.Value.Remaining == 0) targets.Remove(pair.Key);
        }
        return due;
    }
    public bool TryGetSnapshot(int targetId,out int remainingTicks,out double nextTickAt)
    {
        bool found=targets.TryGetValue(targetId,out Dot? dot);
        remainingTicks=dot?.Remaining ?? 0;
        nextTickAt=dot?.NextTickAt ?? 0;
        return found;
    }
    public void Remove(int targetId) => targets.Remove(targetId);
    public void Clear() => targets.Clear();
    private sealed class Dot
    {
        public Dot(double nextTickAt) { NextTickAt=nextTickAt; }
        public double NextTickAt { get; set; }
        public int Remaining { get; set; } = 5;
    }
}

/// <summary>Identifies synchronous derived damage while preserving the real attacker.</summary>
public sealed class AbilityDamageSourceGuard
{
    private readonly Dictionary<(int Source, int Target, string Ability), int> active = new Dictionary<(int,int,string),int>();
    public bool Contains(int source, int target, string ability) => active.ContainsKey((source,target,ability));
    public IDisposable Enter(int source, int target, string ability)
    {
        var key = (source,target,ability);
        active[key] = active.TryGetValue(key,out int depth) ? depth+1 : 1;
        return new Scope(() => { if (active[key] == 1) active.Remove(key); else active[key]--; });
    }
    private sealed class Scope : IDisposable
    {
        private Action? release;
        public Scope(Action release) { this.release=release; }
        public void Dispose() { Action? action=release; release=null; action?.Invoke(); }
    }
}
