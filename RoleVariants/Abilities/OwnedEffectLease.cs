using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Abilities;

public enum EffectDecisionKind { Keep, Apply, Disable, RestoreExternal, DeferredExternalState }

public readonly struct EffectObservation
{
    public EffectObservation(bool active, byte intensity, double? expiresAt) { Active=active; Intensity=intensity; ExpiresAt=expiresAt; }
    public bool Active { get; }
    public byte Intensity { get; }
    public double? ExpiresAt { get; }
    public bool IsActive(double now) => Active && (!ExpiresAt.HasValue || ExpiresAt.Value > now);
}

public readonly struct EffectDecision
{
    public EffectDecision(EffectDecisionKind kind, byte intensity=0, double? expiresAt=null) { Kind=kind; Intensity=intensity; ExpiresAt=expiresAt; }
    public EffectDecisionKind Kind { get; }
    public byte Intensity { get; }
    public double? ExpiresAt { get; }
}

/// <summary>Demand arbitration plus conservative observable ownership, not an external source registry.</summary>
public sealed class OwnedEffectLease
{
    private readonly Dictionary<string, EffectObservation> sources = new Dictionary<string, EffectObservation>(StringComparer.Ordinal);
    private EffectObservation? lastApplied;
    private EffectObservation? external;
    private bool externalWrite;
    public int Count => sources.Count;
    public IReadOnlyList<string> GetDiagnostics(double now) => sources.Where(p=>p.Value.IsActive(now)).OrderBy(p=>p.Key,StringComparer.Ordinal)
        .Select(p=>$"Source={p.Key};RequiredIntensity={p.Value.Intensity};Expires={p.Value.ExpiresAt?.ToString("0.###") ?? "INF"};M07Applied={lastApplied.HasValue && !externalWrite};ExternalStateObserved={external.HasValue || externalWrite}").ToArray();
    public void Set(string source, byte intensity, double? expiresAt) => sources[source] = new EffectObservation(true,intensity,expiresAt);
    public bool TryGet(string source, out EffectObservation request) => sources.TryGetValue(source,out request);
    public void Remove(string source) => sources.Remove(source);
    public void ClearSources() => sources.Clear();
    public void Prune(double now)
    {
        foreach (string source in sources.Where(x => !x.Value.IsActive(now)).Select(x => x.Key).ToArray()) sources.Remove(source);
    }
    public void RecordApplied(byte intensity, double? expiresAt) { lastApplied=new EffectObservation(true,intensity,expiresAt); externalWrite=false; }
    public void NoteExternalWrite() => externalWrite=true;
    public EffectDecision Reconcile(EffectObservation current, double now)
    {
        Prune(now);
        bool active = current.IsActive(now);
        bool owns = active && lastApplied.HasValue && !externalWrite && Matches(current,lastApplied.Value);
        bool changedExternally = active && lastApplied.HasValue && !owns;
        if (active && !owns) { external=current; lastApplied=null; }
        if (!active) lastApplied=null;
        externalWrite=false;

        if (sources.Count == 0)
        {
            if (changedExternally) return new EffectDecision(EffectDecisionKind.DeferredExternalState);
            if (!owns) return new EffectDecision(EffectDecisionKind.Keep);
            if (external.HasValue && external.Value.IsActive(now))
                return new EffectDecision(EffectDecisionKind.RestoreExternal, external.Value.Intensity, external.Value.ExpiresAt);
            return new EffectDecision(EffectDecisionKind.Disable);
        }

        byte intensity=sources.Values.Max(x => x.Intensity);
        double? expiry=sources.Values.Any(x => !x.ExpiresAt.HasValue) ? null : sources.Values.Max(x => x.ExpiresAt);
        if (external.HasValue && external.Value.IsActive(now))
        {
            intensity=Math.Max(intensity,external.Value.Intensity);
            expiry=MaxExpiry(expiry,external.Value.ExpiresAt);
        }
        // Keep adequate external state intact. If it expires early, the next reconcile applies our demand.
        if (active && ((!owns && current.Intensity >= intensity)
            || (owns && current.Intensity == intensity && SameExpiry(current.ExpiresAt,expiry))))
            return new EffectDecision(EffectDecisionKind.Keep);
        return new EffectDecision(EffectDecisionKind.Apply,intensity,expiry);
    }
    private static bool Matches(EffectObservation a,EffectObservation b) => a.Intensity == b.Intensity && SameExpiry(a.ExpiresAt,b.ExpiresAt);
    private static bool SameExpiry(double? a,double? b) => a.HasValue == b.HasValue && (!a.HasValue || Math.Abs(a.Value-b!.Value) <= 0.35);
    private static double? MaxExpiry(double? a,double? b) => !a.HasValue || !b.HasValue ? null : Math.Max(a.Value,b.Value);
}
