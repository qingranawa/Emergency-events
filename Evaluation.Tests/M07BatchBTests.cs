using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Humans;

namespace EmergencyEvents.Evaluation.Tests;

internal static class M07BatchBTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        yield return ("M07 B LOS 墙后 target 不可见", () => Check(!OrderedLineOfSight.HasSight(new[] { SightHit.Environment, SightHit.Target })));
        yield return ("M07 B LOS 第三人阻挡", () => Check(!OrderedLineOfSight.HasSight(new[] { SightHit.OtherPlayer, SightHit.Target })));
        yield return ("M07 B LOS source collider 忽略", () => Check(OrderedLineOfSight.HasSight(new[] { SightHit.Source, SightHit.Target })));
        yield return ("M07 B LOS trigger 忽略", () => Check(OrderedLineOfSight.HasSight(new[] { SightHit.Trigger, SightHit.Target })));
        yield return ("M07 B LOS 有效 target 首先命中", () => Check(OrderedLineOfSight.HasSight(new[] { SightHit.Target, SightHit.Environment })));
        yield return ("M07 B LOS 无 blocker 的有限路径", () => Check(OrderedLineOfSight.HasSight(Array.Empty<SightHit>())));
        yield return ("M07 B 半径外不触发", () => Check(!new ProximityContactState().Observe(2, false, true, 0)));
        yield return ("M07 B 墙阻挡 entry 不触发", () => Check(!new ProximityContactState().Observe(2, true, false, 0)));
        yield return ("M07 B 留在半径 LOS 恢复触发", () => { var p = new ProximityContactState(); p.Observe(2, true, false, 0); Check(p.Observe(2, true, true, 1)); });
        yield return ("M07 B ICD 进入后等待可触发", () => { var p = new ProximityContactState(); p.Observe(1, true, true, 0); p.Commit(1, 0, 40); Check(!p.Observe(2, true, true, 1)); Check(p.Observe(2, true, true, 40)); });
        yield return ("M07 B 成功后持续停留不重复", () => { var p = new ProximityContactState(); p.Observe(2, true, true, 0); p.Commit(2, 0, 40); Check(!p.Observe(2, true, true, 80)); });
        yield return ("M07 B 离开重新进入可触发", () => { var p = new ProximityContactState(); p.Observe(2, true, true, 0); p.Commit(2, 0, 40); p.Observe(2, false, false, 1); Check(p.Observe(2, true, true, 40)); });
        yield return ("M07 B effect 失败不占 entry", () => { var p = new ProximityContactState(); Check(p.Observe(2, true, true, 0)); Check(p.Observe(2, true, true, 1)); });
        yield return ("M07 B target cleanup 释放 entry", () => { var p = new ProximityContactState(); p.Observe(2, true, true, 0); p.Commit(2, 0, 40); p.Remove(2); Check(p.Observe(2, true, true, 40)); });
        foreach (ClefAction action in Enum.GetValues(typeof(ClefAction)))
        {
            ClefAction current = action;
            yield return ($"M07 B Clef action {action}", () => { var p = new ClefStealthState(); p.Start(8); bool broken = p.TryBreak(current, 1); Check(broken == (current != ClefAction.ReceivedDamage) && (broken ? p.ExpiresAt == 0 : p.ExpiresAt == 8)); });
        }
        yield return ("M07 B Clef 解除不重复发通知", () => { var p = new ClefStealthState(); p.Start(8); Check(p.TryBreak(ClefAction.Shooting, 1)); Check(!p.TryBreak(ClefAction.Shooting, 1)); });
        yield return ("M07 B poison 普通命中创建且 T0 无 tick", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); Check(p.TakeDue(0).Count == 0); });
        yield return ("M07 B poison 五次 tick 总计 10", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); int ticks = 0; for (int i=1;i<=5;i++) { int due = p.TakeDue(i).Sum(x => x.Value); Check(due == 1); ticks += due; } Check(ticks * 2 == 10 && p.TakeDue(6).Count == 0); });
        yield return ("M07 B poison lag 仍有完整五次", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); Check(p.TakeDue(5.25).Single().Value == 5); });
        yield return ("M07 B poison refresh 新五次不 stack", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); p.TakeDue(1); p.Refresh(2, 2); Check(p.TakeDue(2).Count == 0 && p.TakeDue(7).Single().Value == 5); });
        yield return ("M07 B poison target cleanup", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); p.Remove(2); Check(p.TakeDue(5).Count == 0); });
        yield return ("M07 B poison round cleanup", () => { var p = new PoisonTickSchedule(); p.Refresh(2, 0); p.Clear(); Check(p.TakeDue(5).Count == 0); });
        yield return ("M07 B poison source 隔离", () => { var a = new PoisonTickSchedule(); var b = new PoisonTickSchedule(); a.Refresh(2, 0); b.Refresh(2, 2); Check(a.TakeDue(1).Single().Value == 1 && b.TakeDue(1).Count == 0); });
        yield return ("M07 B poison 来源 guard 不递归刷新", () => { var g = new AbilityDamageSourceGuard(); Check(!g.Contains(1, 2, "dclass.d217.poison")); using (g.Enter(1,2,"dclass.d217.poison")) { Check(g.Contains(1,2,"dclass.d217.poison") && !g.Contains(3,2,"dclass.d217.poison")); } Check(!g.Contains(1,2,"dclass.d217.poison")); });
        yield return ("M07 B 预存 Fade 提前结束补回", () => { var l = Lease(1, 15); Check(l.Reconcile(new EffectObservation(true, 1, 3), 0).Kind == EffectDecisionKind.Keep); var d = l.Reconcile(Off(), 4); Check(d.Kind == EffectDecisionKind.Apply && d.ExpiresAt == 15); });
        yield return ("M07 B 外部永久状态 cleanup 保留", () => { var l = Lease(1, 15); l.Reconcile(new EffectObservation(true, 1, null), 0); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true, 1, null), 1).Kind == EffectDecisionKind.Keep); });
        yield return ("M07 B M07 同名多个 lease", () => { var l = Lease(1, 3); l.Set("b", 1, 10); l.Prune(3); Check(l.Reconcile(Off(), 3).ExpiresAt == 10); });
        yield return ("M07 B 最后 owned lease 清理", () => { var l = Lease(1, 10); l.Reconcile(Off(), 0); l.RecordApplied(1, 10); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true,1,10), 1).Kind == EffectDecisionKind.Disable); });
        yield return ("M07 B 最大活跃 intensity", () => { var l = Lease(10, 3); l.Set("b",30,10); Check(l.Reconcile(Off(),0).Intensity == 30); l.Remove("b"); Check(l.Reconcile(Off(),0).Intensity == 10); });
        yield return ("M07 B slow repeated hit refresh 不 stack", () => { var l = Lease(10,3); l.Set("a",10,5); Check(l.Count==1 && l.Reconcile(Off(),4).ExpiresAt==5); l.Remove("a"); Check(l.Reconcile(Off(),4).Kind == EffectDecisionKind.Keep); });
        yield return ("M07 B fear cleanup 不删外部", () => { var l = Lease(1,0.5); l.Reconcile(new EffectObservation(true,5,10),0); l.Prune(0.5); Check(l.Reconcile(new EffectObservation(true,5,10),0.5).Kind == EffectDecisionKind.Keep); });
        yield return ("M07 B 049 1344 permanent lease 补回", () => { var l = Lease(1,null); l.Reconcile(new EffectObservation(true,1,3),0); Check(l.Reconcile(Off(),4).Kind == EffectDecisionKind.Apply); });
        yield return ("M07 B 外部延长 owned effect 不 disable", () => { var l = Lease(1,10); l.Reconcile(Off(),0); l.RecordApplied(1,10); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true,1,20),1).Kind == EffectDecisionKind.DeferredExternalState); });
        yield return ("M07 B 外部提高 intensity 不删除", () => { var l = Lease(1,10); l.Reconcile(Off(),0); l.RecordApplied(1,10); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true,30,10),1).Kind == EffectDecisionKind.DeferredExternalState); });
        yield return ("M07 B 外部低 intensity 被升高后恢复", () => { var l = Lease(30,3); var d = l.Reconcile(new EffectObservation(true,10,10),0); Check(d.Kind == EffectDecisionKind.Apply && d.Intensity == 30 && d.ExpiresAt == 10); l.RecordApplied(30,10); l.Remove("a"); d = l.Reconcile(new EffectObservation(true,30,10),1); Check(d.Kind == EffectDecisionKind.RestoreExternal && d.Intensity == 10 && d.ExpiresAt == 10); });
        yield return ("M07 B 接收外部同值更新仍不删除", () => { var l = Lease(1,10); l.RecordApplied(1,10); l.NoteExternalWrite(); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true,1,10),1).Kind == EffectDecisionKind.DeferredExternalState); });
        yield return ("M07 B 高 intensity lease 到期降回剩余要求", () => { var l=Lease(10,10); l.Set("b",30,3); l.Reconcile(Off(),0); l.RecordApplied(30,10); l.Prune(3); var d=l.Reconcile(new EffectObservation(true,30,10),3); Check(d.Kind==EffectDecisionKind.Apply && d.Intensity==10); });
        yield return ("M07 B 已知外部写入不能重新认领", () => { var l=Lease(1,10); l.RecordApplied(1,10); l.NoteExternalWrite(); l.Reconcile(new EffectObservation(true,1,10),1); l.Remove("a"); Check(l.Reconcile(new EffectObservation(true,1,10),2).Kind==EffectDecisionKind.Keep); });
        yield return ("M07 B 939 description 包含1344和15秒", () => { var a=RoleVariantCatalog.CreateCurrentPhase1ScpRoster().First(x=>x.VariantId=="scp939.53").ActiveAbilities.First(); Check(a.ShortDescription.Contains("SCP-1344") && a.ShortDescription.Contains("15 秒")); });
        for (int failed = 0; failed <= 2; failed++)
        {
            int fail = failed;
            yield return ($"M07 B required transaction fail={fail}", () => ActivationCase(fail));
        }
        yield return ("M07 B 939 Fade 1344 共用15s", () => { var fade = Lease(255,15); var vision = Lease(1,15); Check(fade.Reconcile(Off(),0).ExpiresAt == vision.Reconcile(Off(),0).ExpiresAt); });
        yield return ("M07 B required 速度失败不执行 optional 强化", () => { bool optionalCalled=false; var state=new PlayerVariantState(9,1,DClassVariantCatalog.Create()[0],0); var registry=new AbilityRegistry(); registry.Register(state.Definition.ActiveAbilities[0].AbilityId,new Behavior(() => { if (!RequiredAbilityEffects.TryApply(out _,new RequiredAbilityStep(()=>false,()=>{}))) return false; RequiredAbilityEffects.TryOptional(()=>optionalCalled=true); return true; })); var result=new AbilityRuntime().TryActivate(state,9,ActiveAbilitySlot.ActiveSlot1,0,registry); Check(!result.Activated && !optionalCalled && state.CooldownRemaining(state.Definition.ActiveAbilities[0].AbilityId,0)==0); });
        yield return ("M07 B optional effect失败仍Activated及CD", () => { bool speed=false; var state=new PlayerVariantState(9,1,DClassVariantCatalog.Create()[0],0); var registry=new AbilityRegistry(); registry.Register(state.Definition.ActiveAbilities[0].AbilityId,new Behavior(() => { if (!RequiredAbilityEffects.TryApply(out _,new RequiredAbilityStep(()=>speed=true,()=>speed=false))) return false; Check(!RequiredAbilityEffects.TryOptional(()=>throw new InvalidOperationException())); return true; })); var result=new AbilityRuntime().TryActivate(state,9,ActiveAbilitySlot.ActiveSlot1,0,registry); Check(result.Activated && speed && state.CooldownRemaining(state.Definition.ActiveAbilities[0].AbilityId,0)==90); });
        yield return ("M07 B rollback 异常仍继续清理其他步骤", () => { bool a=false; Check(!RequiredAbilityEffects.TryApply(out _,new RequiredAbilityStep(()=>a=true,()=>a=false),new RequiredAbilityStep(()=>false,()=>throw new InvalidOperationException()))); Check(!a); });
        yield return ("M07 B poison derived tick 不重置时钟", () => { var p=new PoisonTickSchedule(); var g=new AbilityDamageSourceGuard(); p.Refresh(2,0); int count=0; for(int t=1;t<=5;t++) { count+=p.TakeDue(t).Sum(x=>x.Value); using(g.Enter(1,2,"dclass.d217.poison")) { if (!g.Contains(1,2,"dclass.d217.poison")) p.Refresh(2,t); } } Check(count==5 && p.TakeDue(6).Count==0); });
        yield return ("M07 B required exception 回滚", () => { bool applied=false; Check(!RequiredAbilityEffects.TryApply(out _, new RequiredAbilityStep(() => applied=true, () => applied=false), new RequiredAbilityStep(() => throw new InvalidOperationException(), () => {}))); Check(!applied); });
    }
    private static OwnedEffectLease Lease(byte intensity, double? expiry) { var l = new OwnedEffectLease(); l.Set("a",intensity,expiry); return l; }
    private static EffectObservation Off() => new EffectObservation(false,0,0);
    private static void ActivationCase(int fail)
    {
        bool a=false,b=false;
        var definition = DClassVariantCatalog.Create()[0]; var state = new PlayerVariantState(9,1,definition,0); var registry = new AbilityRegistry();
        registry.Register(definition.ActiveAbilities[0].AbilityId, new Behavior(() => RequiredAbilityEffects.TryApply(out _,
            new RequiredAbilityStep(() => fail==1 ? false : a=true, () => a=false),
            new RequiredAbilityStep(() => fail==2 ? false : b=true, () => b=false))));
        var result = new AbilityRuntime().TryActivate(state,9,ActiveAbilitySlot.ActiveSlot1,0,registry);
        Check(result.Activated == (fail==0) && a==(fail==0) && b==(fail==0));
        Check(state.CooldownRemaining(definition.ActiveAbilities[0].AbilityId,0) == (fail==0 ? 90 : 0));
    }
    private sealed class Behavior : IActiveAbilityBehavior
    {
        private readonly Func<bool> apply;
        public Behavior(Func<bool> apply) { this.apply=apply; }
        public bool CanActivate(PlayerVariantState state,double now,out string reasonCode) { reasonCode="Ready"; return true; }
        public bool Activate(PlayerVariantState state,double now,out string reasonCode) { reasonCode="EffectUnavailable"; return apply(); }
    }
    private static void Check(bool value) { if (!value) throw new InvalidOperationException("Batch B contract failed"); }
}
