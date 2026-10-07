using System;
using System.Collections.Generic;
using System.Linq;
namespace EmergencyEvents.RoleVariants.Validation;
/// <summary>One pending death, captured before KillPlayer mutates the role or position.</summary>
public sealed class DeathContext<TPosition>
{
    public DeathContext(int playerId,long roundId,TPosition position,string roleAtDeath,int? attackerId,string damageSource,double capturedAt)
    { PlayerId=playerId; RoundId=roundId; Position=position; RoleAtDeath=roleAtDeath; AttackerId=attackerId; DamageSource=damageSource; CapturedAt=capturedAt; }
    public int PlayerId { get; }
    public long RoundId { get; }
    public TPosition Position { get; }
    public string RoleAtDeath { get; }
    public int? AttackerId { get; }
    public string DamageSource { get; }
    public double CapturedAt { get; }
}
public sealed class PendingDeathContexts<TPosition>
{
    private readonly Dictionary<int,DeathContext<TPosition>> pending=new Dictionary<int,DeathContext<TPosition>>();
    public void Capture(DeathContext<TPosition> context) { Prune(context.CapturedAt); pending[context.PlayerId]=context; }
    public bool TryConsume(int playerId,long roundId,double now,out DeathContext<TPosition>? context)
    {
        context=null;
        if (!pending.TryGetValue(playerId,out var found)) return false;
        pending.Remove(playerId);
        if (found.RoundId!=roundId || now<found.CapturedAt || now-found.CapturedAt>=3d) return false;
        context=found;
        return true;
    }
    public void ClearPlayer(int playerId) => pending.Remove(playerId);
    public void Clear() => pending.Clear();
    public void Prune(double now) { foreach(var p in pending.Where(p=>now-p.Value.CapturedAt>=3d).Select(p=>p.Key).ToArray()) pending.Remove(p); }
}
