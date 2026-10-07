using System.Collections.Generic;
using System.Linq;
namespace EmergencyEvents.RoleVariants.Validation;
/// <summary>Opt-in latest observations, hard bounded; never a frame log or combat history.</summary>
public sealed class ValidationObservationStore
{
    private readonly Dictionary<(int PlayerId,string Kind),string> latest=new Dictionary<(int,string),string>();
    public int Count=>latest.Count;
    public void Record(bool enabled,int playerId,string kind,string summary)
    {
        if (!enabled) return;
        var key=(playerId,kind);
        if (!latest.ContainsKey(key) && latest.Count>=128) latest.Remove(latest.Keys.First());
        latest[key]=summary.Length>500 ? summary.Substring(0,500) : summary;
    }
    public IReadOnlyList<string> Snapshot(int playerId)=>latest.Where(p=>p.Key.PlayerId==playerId).OrderBy(p=>p.Key.Kind).Select(p=>$"{p.Key.Kind}: {p.Value}").ToArray();
    public void ClearPlayer(int playerId) { foreach(var key in latest.Keys.Where(k=>k.PlayerId==playerId).ToArray()) latest.Remove(key); }
    public void Clear() => latest.Clear();
}
