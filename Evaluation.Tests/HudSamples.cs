using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Crisis;
using EmergencyEvents.Disorder;
using EmergencyEvents.Director;
using EmergencyEvents.Evaluation;
using EmergencyEvents.O4;
using EmergencyEvents.RoleVariants;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Scps;

namespace EmergencyEvents.Evaluation.Tests;

internal static class HudSamples
{
    public static void Write()
    {
        Console.WriteLine("# Hint 渲染样例\n\n由 `dotnet run --project Evaluation.Tests -- --hud-samples` 调用实际格式化器生成。以下保留 Rich Text 原文；最终位置、颜色和换行须在服务器客户端确认。\n");
        var definitions = new List<RoleVariantDefinition>();
        definitions.AddRange(DClassVariantCatalog.Create());
        definitions.AddRange(ScientistVariantCatalog.Create());
        definitions.Add(RoleVariantCatalog.CreateChaosInfiltrator());
        definitions.AddRange(new[] { RoleVariantCatalog.Create93953(), RoleVariantCatalog.Create93989(), RoleVariantCatalog.Create939101() });
        definitions.AddRange(ScpAugmentationCatalog.Create(new RoleVariantConfig()));
        foreach (RoleVariantDefinition definition in definitions)
        {
            var state = new PlayerVariantState(1, 1, definition, 0);
            if (definition.ActiveAbilities.Count > 0) state.StartCooldown(definition.ActiveAbilities[0].AbilityId, 0, 30);
            Print(definition.HintIdentity, AbilityHudPresentation.Build(state, 4, slot => $"A{(int)slot}", new[] { "示例效果 · 生效中 8s" }));
        }
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var renderer = new O4PanelRenderer();
        var model = new O4PanelViewModel("DLRC-C4-BIO", 4, ControlState.UNCONTROLLED, new[] { CrisisTag.BIO }, FacilityDisorderBand.HIGH, now, now.AddSeconds(27));
        Print("O4 正常", renderer.RenderNormal(model, now));
        Print("O4 投票", renderer.RenderSelection(model, new[] { new O4CandidateView("event-a", "事件 A", EventCategory.Support, EventSource.Foundation, false), new O4CandidateView("event-b", "事件 B", EventCategory.Support, EventSource.ProfessionalCrisisResponse, true) }, 14, 2, 5));
        var extreme = ScientistVariantCatalog.Create().First(d => d.VariantId == "scientist.maynard");
        var extremeState = new PlayerVariantState(1, 1, extreme, 0);
        extremeState.StartCooldown(extreme.ActiveAbilities[0].AbilityId, 0, 90);
        string[] effects = { "安全模式 · 生效中 8s", "移动加速 · 生效中 12s", "额外防护 · 生效中 5s" };
        string full = AbilityHudPresentation.Build(extremeState, 4, slot => $"A{(int)slot}", effects, activeUntil: id => id == extreme.ActiveAbilities[0].AbilityId ? 12 : null);
        string compact = AbilityHudPresentation.Build(extremeState, 4, slot => $"A{(int)slot}", effects, compact: true, activeUntil: id => id == extreme.ActiveAbilities[0].AbilityId ? 12 : null);
        var combined = new SharedHudComposer();
        combined.Upsert(1, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, full, 60, null, compact, true));
        Print("完整布局 · 多技能与持续状态", combined.Render(1, 4));
        combined.Upsert(1, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, renderer.RenderSelection(model, new[] { new O4CandidateView("event-a", "事件 A", EventCategory.Support, EventSource.Foundation, false), new O4CandidateView("event-b", "事件 B", EventCategory.Support, EventSource.Goi, false) }, 14, 2, 5), 20, null));
        Print("紧凑布局 · M07 与 O4 投票", combined.Render(1, 4));
        combined.Upsert(1, new HudFragment("M07", "warning", PlayerHudChannel.Warning, HudStyle.Alert("生命值不足"), 80, 6));
        Print("警告布局 · 投票与极限状态并存", combined.Render(1, 4));
        Print("O4 等待", renderer.RenderPendingEvaluation(now.AddSeconds(30), now));
        Print("O4 暂停", renderer.RenderSuspended());
        Print("O4 不可用", renderer.RenderUnavailable());
    }

    public static void WriteBadges()
    {
        Console.WriteLine("# M07 Badge 可见性矩阵\n\n由现有角色定义和 VariantBadgePolicy 生成；友方与敌方按目标实际阵营判定，Maynard 使用 SCP 覆盖阵营。玩家列表字段仅代表定义配置，并非客户端已验证能力。\n");
        Console.WriteLine("| 身份 | 阵营 | 策略 | 本人 | 友方 | 敌方 | 玩家列表配置 |\n|---|---|---|---|---|---|---|");
        var definitions = DClassVariantCatalog.Create().Concat(ScientistVariantCatalog.Create())
            .Concat(new[] { RoleVariantCatalog.CreateChaosInfiltrator(), RoleVariantCatalog.Create93953(), RoleVariantCatalog.Create93989(), RoleVariantCatalog.Create939101() })
            .Concat(ScpAugmentationCatalog.Create(new RoleVariantConfig()));
        foreach (var definition in definitions.Where(d => d.Badge is not null))
        {
            var badge = definition.Badge!;
            string Show(bool self, bool ally) => VariantBadgePolicy.ShouldShowOverhead(badge, self, ally) ? "显示" : "隐藏";
            Console.WriteLine($"| {badge.Text} | {definition.Faction} | {badge.Visibility} | {Show(true, true)} | {Show(false, true)} | {Show(false, false)} | {badge.ShowInPlayerList} |");
        }
        var guard = OpeningTeamBadgeFactory.Create("安保人员");
        Console.WriteLine($"| {guard.Text} | Foundation | {guard.Visibility} | 显示 | 显示 | 隐藏 | {guard.ShowInPlayerList} |");
        Console.WriteLine("\n## 隔离服验收\n\n验证本人、同阵营、敌方及 Maynard 与 SCP；连接后重连、角色切换、死亡、回合结束；与其他插件同时修改 CustomInfo 和观察者投影。检查断线重连、ID 复用、同步失败、玩家列表和真实客户端恢复。");
    }

    private static void Print(string name, string content) => Console.WriteLine($"## {name}\n\n```text\n{content.Replace("\n \n", "\n\n").Trim()}\n```");
}
