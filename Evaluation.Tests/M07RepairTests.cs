using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.Reinforcement;
using EmergencyEvents.RoundCore;

namespace EmergencyEvents.Evaluation.Tests;

internal static class M07RepairTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        for (int number = 1; number <= 3; number++)
        {
            int n = number;
            yield return ($"M07 stable slot {n} ID", () => Check(AbilitySlotSettings.Id((ActiveAbilitySlot)n) == 12000 + n));
            yield return ($"M07 slot {n} 中文", () => Check(AbilitySlotSettings.Label((ActiveAbilitySlot)n) == $"主动技能 {n}" && AbilitySlotSettings.Description((ActiveAbilitySlot)n) == $"触发当前特殊角色的主动技能槽位 {n}。"));
        }
        yield return ("M07 Header 中文", () => Check(AbilitySlotSettings.HeaderLabel == "Emergency Events｜角色技能"));
        yield return ("M07 A B received 状态互不串", () => { var p = BoundPair(); Check(p.Receive(1, 9, 12001, true)); Check(p.Receive(2, 9, 12001, true)); });
        yield return ("M07 A press 只激活 A", () => { var p = BoundPair(); var activated = new List<int>(); if (p.Receive(1, 9, 12001, true)) activated.Add(1); if (p.Receive(2, 9, 12001, false)) activated.Add(2); Check(activated.SequenceEqual(new[] { 1 })); });
        yield return ("M07 B press 只激活 B", () => { var p = BoundPair(); var activated = new List<int>(); if (p.Receive(2, 9, 12001, true)) activated.Add(2); if (p.Receive(1, 9, 12001, false)) activated.Add(1); Check(activated.SequenceEqual(new[] { 2 })); });
        yield return ("M07 reconnect Slot2 ID 不变", () => { var p = new AbilityInputEdges(); p.Bind(1, 9, new[] { ActiveAbilitySlot.ActiveSlot2 }); p.Unbind(1); p.Bind(88, 10, new[] { ActiveAbilitySlot.ActiveSlot2 }); Check(p.Receive(88, 10, 12002, true)); });
        yield return ("M07 Slot3 received reachable", () => { var p = new AbilityInputEdges(); p.Bind(1, 9, new[] { ActiveAbilitySlot.ActiveSlot3 }); Check(p.Receive(1, 9, 12003, true)); });
        yield return ("M07 held 不重复", () => { var p = BoundPair(); p.Receive(1, 9, 12001, true); Check(!p.Receive(1, 9, 12001, true)); });
        yield return ("M07 release 再 press", () => { var p = BoundPair(); p.Receive(1, 9, 12001, true); Check(!p.Receive(1, 9, 12001, false)); Check(p.Receive(1, 9, 12001, true)); });
        yield return ("M07 cleanup 移除输入", () => { var p = BoundPair(); p.Unbind(1); Check(!p.Receive(1, 9, 12001, true)); });
        yield return ("M07 无主动槽不响应", () => { var p = new AbilityInputEdges(); p.Bind(1, 9, Array.Empty<ActiveAbilitySlot>()); Check(!p.Receive(1, 9, 12001, true)); });
        yield return ("M07 不响应别的槽", () => Check(!BoundPair().Receive(1, 9, 12002, true)));
        yield return ("M07 不响应旧回合", () => Check(!BoundPair().Receive(1, 8, 12001, true)));
        yield return ("M07 换角色清除 held", () => { var p = BoundPair(); p.Receive(1, 9, 12001, true); p.Bind(1, 9, new[] { ActiveAbilitySlot.ActiveSlot1 }); Check(p.Receive(1, 9, 12001, true)); });
        yield return ("M07 固定 ID 不随玩家改变", () => { var p = BoundPair(); Check(p.Receive(2, 9, AbilitySlotSettings.Id(ActiveAbilitySlot.ActiveSlot1), true)); });
        yield return ("M07 Badge 启用 CustomInfo", () => Check(new BadgeProjectionSnapshot("旧称号", 2).Project("称号", true, 4).Mask == 6));
        yield return ("M07 Badge 不可见恢复 mask", () => Check(new BadgeProjectionSnapshot("旧称号", 2).Project("称号", false, 4).Mask == 2));
        yield return ("M07 Badge 原 flag 保留", () => Check(new BadgeProjectionSnapshot("旧称号", 6).Project("称号", false, 4).Mask == 6));
        yield return ("M07 Badge 原字符串恢复", () => Check(new BadgeProjectionSnapshot("旧称号", 2).Project("称号", false, 4).Text == "旧称号"));
        foreach (double t in new[] { 0d, 1d, 7d })
        {
            double now = t;
            yield return ($"M07 T+{t} detailed 更新", () => Check(AbilityHudPresentation.IsDetailed(0, now) && AbilityHudPresentation.Cooldown(10 - now) == $"{10 - now:0}s"));
        }
        yield return ("M07 T+8 compact", () => Check(!AbilityHudPresentation.IsDetailed(0, 8)));
        yield return ("M07 HUD 就绪中文", () => Check(AbilityHudPresentation.Cooldown(0) == "就绪"));
        yield return ("M07 active 立刻 CD", () => Check(AbilityHudPresentation.Cooldown(90) == "90s"));
        yield return ("M07 持续状态行", () => Check(AbilityHudPresentation.TimedStatus("影遁", 10, 4) == "影遁 · 生效中 6s"));
        yield return ("M07 状态结束消失", () => Check(AbilityHudPresentation.TimedStatus("影遁", 10, 10) is null));
        yield return ("M07 clear 保留 O4", () => { var c = new SharedHudComposer(); c.Upsert(1, new HudFragment("M07", "role", PlayerHudChannel.RoleIdentity, "身份", 60, null)); c.Upsert(1, new HudFragment("M06.O4", "o4", PlayerHudChannel.Debug, "O4", 20, null)); c.Clear(1, "M07"); Check(c.Render(1, 8) == "O4"); });
        yield return ("M07 HUD 详细 compact 无空帧", () => { var c = new SharedHudComposer(); c.Upsert(1, new HudFragment("M07", "role", PlayerHudChannel.ActiveAbilities, AbilityHudPresentation.IsDetailed(0, 8) ? "详细" : "紧凑", 30, null)); Check(c.Render(1, 8) == "紧凑"); });
        foreach (double t in new[] { 0d, 1d, 7d, 8d })
        {
            double time = t;
            yield return ($"M07 完整 HUD T+{time} 动态 CD", () => { var text = AbilityHudPresentation.Build(HudState(), time, slot => $"A{(int)slot}", Array.Empty<string>()); Check(text.Contains($"{90-time:0}s") && text.Contains("[A1]") && !text.Contains("当前绑定")); });
        }
        yield return ("M07 跨阶段不被强刷节流阻挡", () => Check(AbilityHudPresentation.ShouldRefresh(0, 8, 8.9, false, false)));
        yield return ("M07 一秒内同阶段节流", () => Check(!AbilityHudPresentation.ShouldRefresh(0, 1.5, 2, false, false)));
        yield return ("M07 主动成功强制刷新", () => Check(AbilityHudPresentation.ShouldRefresh(0, 1.5, 2, false, true)));
        yield return ("M07 CD 更新后真实就绪", () => Check(AbilityHudPresentation.Build(HudState(), 90, slot => "A1", Array.Empty<string>()).Contains("就绪")));
        yield return ("M07 modifier 持续状态使用真实 lease", () => { var m = new M07ModifierLeaseService(); m.SetMultiplier(1, "dclass.d11424.last_stand", VariantModifierKind.DamageOutput, 1.2, 15); Check(m.GetHudStatusLines(1, 7).Single() == "背水一搏 · 生效中 8s" && m.GetHudStatusLines(1, 15).Count == 0); });
        yield return ("M07 HUD 合成状态 line", () => Check(AbilityHudPresentation.Build(HudState(), 1, slot => "A1", new[] { "安全模式 · 生效中 10s" }).Contains("安全模式 · 生效中 10s")));
        yield return ("M07 键名中文映射", () => Check(AbilitySlotSettings.FormatKey("Keypad1") == "小键盘 1" && AbilitySlotSettings.FormatKey("Mouse0") == "鼠标左键" && AbilitySlotSettings.FormatKey("UnknownKey") == "UnknownKey"));
        yield return ("M07 Foundation Guard 不是 MTF 谱系", () => Check(!Wave().IsSurvivor(1, true, "FoundationForces", "FacilityGuard")));
        yield return ("M07 MTF Private 到 Captain 同 life", () => Check(Wave().IsSurvivor(1, true, "FoundationForces", "NtfPrivate") && Wave().IsSurvivor(1, true, "FoundationForces", "NtfCaptain")));
        yield return ("M07 Chaos Conscript 到 Repressor 同 life", () => Check(Wave("ChaosWave").IsSurvivor(1, true, "ChaosInsurgency", "ChaosConscript") && Wave("ChaosWave").IsSurvivor(1, true, "ChaosInsurgency", "ChaosRepressor")));
        foreach (bool ally in new[] { true, false })
        {
            bool allied = ally;
            yield return ($"M07 Global mask viewer ally={ally}", () => { var badge = new VariantBadgeDefinition("全局", BadgeVisibility.Global, true, true); var visible = VariantBadgePolicy.ShouldShowOverhead(badge, false, allied); Check(new BadgeProjectionSnapshot("原称号", 0).Project(badge.Text, visible, 4).Mask == 4); });
        }
        yield return ("M07 Global self mask", () => { var badge = new VariantBadgeDefinition("全局", BadgeVisibility.Global, true, true); Check(VariantBadgePolicy.ShouldShowOverhead(badge, true, false)); });
        yield return ("M07 Maynard SCP alliance 投影", () => { bool allied = FactionIdentity.AreAllies("Scp079", null, "Scientist", RoleFaction.Scp); Check(allied && new BadgeProjectionSnapshot("", 0).Project("Maynard", allied, 4).Mask == 4); });
        foreach (string team in new[] { "FoundationForces", "SCPs", "ChaosInsurgency" })
        {
            string current = team;
            yield return ($"M07 MTF 当前 {team} survivor", () => Check(Wave().IsSurvivor(1, true, current) == (current == "FoundationForces")));
        }
        foreach (string team in new[] { "SCPs", "FoundationForces", "ChaosInsurgency" })
        {
            string current = team;
            yield return ($"M07 death 后 {team} 不恢复", () => { var w = Wave(); Check(w.MarkEliminated(1)); Check(!w.IsSurvivor(1, true, current)); });
        }
        yield return ("M07 MTF 晋升保持同 life", () => Check(Wave().IsSurvivor(1, true, "FoundationForces")));
        yield return ("M07 Chaos 合法同 life", () => Check(Wave("ChaosWave").IsSurvivor(1, true, "ChaosInsurgency")));
        yield return ("M07 Chaos 死亡不能复活", () => { var w = Wave("ChaosWave"); w.MarkEliminated(1); Check(!w.IsSurvivor(1, true, "SCPs")); });
        yield return ("M07 非 wave 人员排除", () => Check(!Wave().IsSurvivor(2, true, "FoundationForces")));
        yield return ("M07 第二波独立 life", () => { var h = new MajorWaveHistory(); var a = h.Record("a", "NtfWave", PopulationTier.C, 1, new[] { 1 }, DateTime.UtcNow, DateTime.UtcNow); a.MarkEliminated(1); var b = h.Record("b", "NtfWave", PopulationTier.C, 1, new[] { 1 }, DateTime.UtcNow, DateTime.UtcNow); Check(!a.IsSurvivor(1, true, "FoundationForces") && b.IsSurvivor(1, true, "FoundationForces")); });
        yield return ("M07 旧波成员新波生成关闭旧 life", () => { var h = new MajorWaveHistory(); var a = h.Record("a", "NtfWave", PopulationTier.C, 1, new[] { 1 }, DateTime.UtcNow, DateTime.UtcNow); var b = h.Record("b", "NtfWave", PopulationTier.C, 1, new[] { 1 }, DateTime.UtcNow, DateTime.UtcNow); Check(!a.IsSurvivor(1, true, "FoundationForces") && b.IsSurvivor(1, true, "FoundationForces")); });
    }
    private static PlayerVariantState HudState()
    {
        var state = new PlayerVariantState(9, 1, DClassVariantCatalog.Create()[0], 0);
        state.StartCooldown(state.Definition.ActiveAbilities[0].AbilityId, 0, 90);
        return state;
    }
    private static AbilityInputEdges BoundPair() { var p = new AbilityInputEdges(); p.Bind(1, 9, new[] { ActiveAbilitySlot.ActiveSlot1 }); p.Bind(2, 9, new[] { ActiveAbilitySlot.ActiveSlot1 }); return p; }
    private static MajorWaveRecord Wave(string faction = "NtfWave") => new MajorWaveRecord("w", faction, PopulationTier.C, 1, new[] { 1 }, DateTime.UtcNow, DateTime.UtcNow);
    private static void Check(bool value) { if (!value) throw new InvalidOperationException("Repair contract failed"); }
}
