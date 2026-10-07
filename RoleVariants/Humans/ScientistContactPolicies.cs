using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Humans;

public enum SightHit { Source, Trigger, Target, OtherPlayer, Environment }

public static class OrderedLineOfSight
{
    public static bool HasSight(IEnumerable<SightHit> orderedHits)
    {
        foreach (SightHit hit in orderedHits)
        {
            if (hit is SightHit.Source or SightHit.Trigger) continue;
            return hit == SightHit.Target;
        }
        // A finite source-to-target ray with no solid blocker is unobstructed.
        return true;
    }
}

/// <summary>Per-target contacts share the scientist's existing global ICD.</summary>
public sealed class ProximityContactState
{
    private readonly Dictionary<int, Contact> contacts = new Dictionary<int, Contact>();
    private double nextTriggerAt = double.NegativeInfinity;
    public bool Observe(int targetId, bool insideRadius, bool lineOfSight, double now)
    {
        if (!insideRadius) { contacts.Remove(targetId); return false; }
        if (!contacts.TryGetValue(targetId, out Contact? contact)) contacts[targetId] = contact = new Contact();
        contact.HasLineOfSight = lineOfSight;
        return contact.HasLineOfSight && !contact.Triggered && now >= nextTriggerAt;
    }
    public void Commit(int targetId, double now, double cooldown)
    {
        if (!contacts.TryGetValue(targetId, out Contact? contact)) return;
        contact.Triggered = true;
        nextTriggerAt = now + System.Math.Max(0, cooldown);
    }
    public void Retain(IEnumerable<int> inside)
    {
        var retained = new HashSet<int>(inside);
        foreach (int id in contacts.Keys.Where(id => !retained.Contains(id)).ToArray()) contacts.Remove(id);
    }
    public void Remove(int targetId) => contacts.Remove(targetId);
    public void Clear() { contacts.Clear(); nextTriggerAt = double.NegativeInfinity; }
    private sealed class Contact { public bool HasLineOfSight { get; set; } public bool Triggered { get; set; } }
}

public enum ClefAction { Shooting, Attack, InteractingDoor, UsingItem, ThrownProjectile, DroppingItem, DamagingDoor, ReceivedDamage }

public sealed class ClefStealthState
{
    public double ExpiresAt { get; private set; }
    public void Start(double expiresAt) => ExpiresAt = expiresAt;
    public bool TryBreak(ClefAction action, double now)
    {
        if (action == ClefAction.ReceivedDamage || now >= ExpiresAt) return false;
        ExpiresAt = 0;
        return true;
    }
    public void Clear() => ExpiresAt = 0;
}
