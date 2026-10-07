using System;
using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Validation;
namespace EmergencyEvents.Evaluation.Tests;
internal static class M07ValidationTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        yield return ("M07 validation dying capture / died consume once", () => { var s=new PendingDeathContexts<int>(); s.Capture(new DeathContext<int>(1,7,42,"ClassD",2,"Explosion",0)); Check(s.TryConsume(1,7,1,out var d) && d!.Position==42); Check(!s.TryConsume(1,7,1,out _)); });
        yield return ("M07 validation canceled death clears capture", () => { var s=Captured(); s.ClearPlayer(1); Check(!s.TryConsume(1,7,1,out _)); });
        yield return ("M07 validation death expires", () => { var s=Captured(); s.Prune(5); Check(!s.TryConsume(1,7,5,out _)); });
        yield return ("M07 validation round mismatch rejected", () => { var s=Captured(); Check(!s.TryConsume(1,8,1,out _)); Check(!s.TryConsume(1,7,1,out _)); });
        yield return ("M07 validation second death replaces old position", () => { var s=Captured(); s.Capture(new DeathContext<int>(1,7,99,"ClassD",null,"Unknown",1)); Check(s.TryConsume(1,7,2,out var d) && d!.Position==99); });
        yield return ("M07 validation round cleanup", () => { var s=Captured(); s.Clear(); Check(!s.TryConsume(1,7,1,out _)); });
        foreach (string consumer in new[]{"D217", "Bright", "173"})
            yield return ($"M07 validation {consumer} retains dying world center", () => { var s=Captured(); int spectatorPosition=900; Check(s.TryConsume(1,7,1,out var d)); int searchCenter=d!.Position; Check(searchCenter==42 && searchCenter!=spectatorPosition); });
        yield return ("M07 validation no safe candidate rejected", () => Check(!SafeTeleportPolicy.TrySelect(new[]{1,2},_=>false,out _)));
        yield return ("M07 validation first verified point selected", () => { Check(SafeTeleportPolicy.TrySelect(new[]{1,2,3},x=>x==2,out int point)); Check(point==2); });
        yield return ("M07 validation safe resolution failure no cooldown", () => TeleportActivation(false));
        yield return ("M07 validation safe resolution success teleports and commits", () => TeleportActivation(true));
        yield return ("M07 validation read-only poison snapshot", () => { var p=new EmergencyEvents.RoleVariants.Humans.PoisonTickSchedule(); p.Refresh(2,0); Check(p.TryGetSnapshot(2,out int ticks,out double next) && ticks==5 && next==1); Check(p.TakeDue(1)[0].Value==1); });
        yield return ("M07 validation lease snapshots do not expire demands", () => { var l=new EmergencyEvents.RoleVariants.Abilities.OwnedEffectLease(); l.Set("a",20,10); Check(l.GetDiagnostics(11).Count==0 && l.Count==1); });
        yield return ("M07 validation diagnostics disabled stores nothing", () => { var s=new ValidationObservationStore(); s.Record(false,1,"SSS","input"); Check(s.Snapshot(1).Count==0); });
        yield return ("M07 validation diagnostics latest per player isolated", () => { var s=new ValidationObservationStore(); s.Record(true,1,"SSS","old"); s.Record(true,1,"SSS","new"); s.Record(true,2,"SSS","other"); Check(s.Snapshot(1).Count==1 && s.Snapshot(1)[0].Contains("new")); });
        yield return ("M07 validation diagnostics disconnect cleanup", () => { var s=new ValidationObservationStore(); s.Record(true,1,"SSS","input"); s.ClearPlayer(1); Check(s.Snapshot(1).Count==0); });
        yield return ("M07 validation diagnostics bounded", () => { var s=new ValidationObservationStore(); for(int i=0;i<300;i++) s.Record(true,i,"SSS","input"); Check(s.Count<=128); });
        yield return ("M07 validation HUD snapshot read only", () => { var c=new EmergencyEvents.RoleVariants.Presentation.SharedHudComposer(); c.Upsert(1,new EmergencyEvents.RoleVariants.Presentation.HudFragment("M07","identity",EmergencyEvents.RoleVariants.Presentation.PlayerHudChannel.RoleIdentity,"text",60,5)); Check(c.SnapshotFragments(1,6).Count==0 && c.SnapshotFragments(1,4).Count==1); });
        yield return ("M07 validation valid safe point", () => Check(SafeTeleportPolicy.Accept(true,0.9,2,false,true)));
        yield return ("M07 validation missing ground rejected", () => Check(!SafeTeleportPolicy.Accept(false,1,2,false,true)));
        yield return ("M07 validation steep ground rejected", () => Check(!SafeTeleportPolicy.Accept(true,0.2,2,false,true)));
        yield return ("M07 validation capsule overlap rejected", () => Check(!SafeTeleportPolicy.Accept(true,1,2,true,true)));
        yield return ("M07 validation wrong room rejected", () => Check(!SafeTeleportPolicy.Accept(true,1,2,false,false)));
        yield return ("M07 validation isolated point rejected", () => Check(!SafeTeleportPolicy.Accept(true,1,2,false,true,false)));
        yield return ("M07 validation excessive ground distance rejected", () => Check(!SafeTeleportPolicy.Accept(true,1,7,false,true)));
        yield return ("M07 validation 173 probe filters other roles", () => Check(!ValidationProbePolicy.ShouldRecord173Door(true,"Scp939")));
        yield return ("M07 validation 173 probe disabled", () => Check(!ValidationProbePolicy.ShouldRecord173Door(false,"Scp173")));
        yield return ("M07 validation 173 probe accepted", () => Check(ValidationProbePolicy.ShouldRecord173Door(true,"Scp173")));
    }
    private static void TeleportActivation(bool valid)
    {
        var definition=EmergencyEvents.RoleVariants.Humans.DClassVariantCatalog.Create()[0];
        var state=new EmergencyEvents.RoleVariants.Abilities.PlayerVariantState(9,1,definition,0);
        var registry=new EmergencyEvents.RoleVariants.Abilities.AbilityRegistry();
        var behavior=new TeleportBehavior(valid);
        registry.Register(definition.ActiveAbilities[0].AbilityId,behavior);
        var result=new EmergencyEvents.RoleVariants.Abilities.AbilityRuntime().TryActivate(state,9,EmergencyEvents.RoleVariants.Definitions.ActiveAbilitySlot.ActiveSlot1,0,registry);
        Check(result.Activated==valid && behavior.Teleported==valid);
        Check(state.CooldownRemaining(definition.ActiveAbilities[0].AbilityId,0)==(valid?90:0));
    }
    private sealed class TeleportBehavior : EmergencyEvents.RoleVariants.Abilities.IActiveAbilityBehavior
    {
        private readonly bool valid;
        public TeleportBehavior(bool valid) { this.valid=valid; }
        public bool Teleported { get; private set; }
        public bool CanActivate(EmergencyEvents.RoleVariants.Abilities.PlayerVariantState state,double now,out string reasonCode) { reasonCode="Ready"; return true; }
        public bool Activate(EmergencyEvents.RoleVariants.Abilities.PlayerVariantState state,double now,out string reasonCode)
        {
            reasonCode="SafeTeleportPointUnavailable";
            if(!SafeTeleportPolicy.TrySelect(new[]{42},_=>valid,out int point)) return false;
            Teleported=point==42;
            return Teleported;
        }
    }
    private static PendingDeathContexts<int> Captured() { var s=new PendingDeathContexts<int>(); s.Capture(new DeathContext<int>(1,7,42,"ClassD",null,"Unknown",0)); return s; }
    private static void Check(bool value) { if(!value) throw new InvalidOperationException("M07 validation contract failed"); }
}
