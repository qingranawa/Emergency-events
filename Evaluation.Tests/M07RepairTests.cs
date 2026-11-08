using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Humans;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Scps;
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
        yield return ("HUD 阵营主题和动态文本安全", () =>
        {
            var state = HudState();
            state.Definition.HintIdentity = "测试<身份>";
            string text = AbilityHudPresentation.Build(state, 1, _ => "未绑定", new[] { "危险<状态>" });
            Check(text.Contains("#F2B84B") && text.Contains("测试＜身份＞") && text.Contains("危险＜状态＞") && text.Contains("不可用"));
        });
        yield return ("HUD 技能冷却和状态层级", () =>
        {
            string text = AbilityHudPresentation.Build(HudState(), 1, _ => "A1", new[] { "安全模式 · 生效中 10s" });
            Check(text.Contains("#D9AD64") && text.Contains("冷却") && text.Contains("当前状态") && text.Contains("安全模式 · 生效中 10s"));
        });
        foreach (var theme in new[] { (RoleFaction.ClassD, "#F2B84B"), (RoleFaction.Foundation, "#73C9FF"), (RoleFaction.Chaos, "#5DDBAE"), (RoleFaction.Scp, "#FF707B") })
        {
            var expected = theme;
            yield return ($"HUD 阵营 {expected.Item1}", () =>
            {
                var definition = new RoleVariantDefinition { DisplayName = "身份", HintIdentity = "身份", Faction = expected.Item1 };
                string text = AbilityHudPresentation.Build(new PlayerVariantState(1, 1, definition, 0), 9, _ => "A1", Array.Empty<string>());
                Check(text.Contains(expected.Item2) && text.Contains("无额外主动技能"));
            });
        }
        yield return ("HUD 三技能与多状态", () =>
        {
            var definition = new RoleVariantDefinition { DisplayName = "角色", HintIdentity = "角色", Faction = RoleFaction.Scp };
            for (int n = 1; n <= 3; n++) definition.ActiveAbilities.Add(new ActiveAbilityDefinition("a" + n, "技能" + n, (ActiveAbilitySlot)n, 10, 0, "说明"));
            var state = new PlayerVariantState(1, 1, definition, 0);
            state.StartCooldown("a2", 0, 10);
            string text = AbilityHudPresentation.Build(state, 1, slot => $"A{(int)slot}", new[] { "效果一 · 生效中 3s", "效果二 · 生效中 5s" });
            Check(text.Contains("[1]") && text.Contains("[2]") && text.Contains("[3]") && text.Contains("就绪") && text.Contains("冷却 9s") && text.Contains("效果一") && text.Contains("效果二"));
        });
        yield return ("HUD 警告转义且到期保留其他模块", () =>
        {
            var composer = new SharedHudComposer();
            composer.Upsert(1, new HudFragment("M07", "warning", PlayerHudChannel.Warning, HudStyle.Alert("危险<目标>"), 80, 2));
            composer.Upsert(1, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, "O4", 20, null));
            Check(composer.Render(1, 1).Contains("危险＜目标＞") && composer.Render(1, 2) == "O4");
        });
        yield return ("HUD 所有角色身份与技能均保留", () =>
        {
            var definitions = DClassVariantCatalog.Create().Concat(ScientistVariantCatalog.Create())
                .Concat(new[] { RoleVariantCatalog.CreateChaosInfiltrator(), RoleVariantCatalog.Create93953(), RoleVariantCatalog.Create93989(), RoleVariantCatalog.Create939101() })
                .Concat(EmergencyEvents.RoleVariants.Scps.ScpAugmentationCatalog.Create(new EmergencyEvents.RoleVariants.RoleVariantConfig()));
            foreach (var definition in definitions)
            {
                var state = new PlayerVariantState(1, 1, definition, 0);
                string text = AbilityHudPresentation.Build(state, 1, slot => $"A{(int)slot}", Array.Empty<string>());
                Check(text.Contains(definition.VariantId == "scientist.maynard" ? "Dr. Maynard" : HudStyle.Escape(definition.HintIdentity)));
                foreach (var ability in definition.ActiveAbilities) Check(text.Contains(HudStyle.Escape(ability.DisplayName)));
                if (definition.PassiveAbilities.Count > 0) Check(text.Contains("特性"));
                Check(text == AbilityHudPresentation.Build(state, 1, slot => $"A{(int)slot}", Array.Empty<string>()));
            }
        });
        yield return ("HUD 长文本及多状态保持完整", () =>
        {
            var definition = new RoleVariantDefinition { HintIdentity = new string('名', 80), Faction = RoleFaction.Foundation };
            var statuses = Enumerable.Range(1, 10).Select(n => $"状态{n} · 生效中 {n}s").ToArray();
            string text = AbilityHudPresentation.Build(new PlayerVariantState(1, 1, definition, 0), 1, _ => "A1", statuses);
            Check(text.Contains(definition.HintIdentity) && statuses.All(text.Contains));
        });
        yield return ("HUD 多面板紧凑并恢复", () =>
        {
            var c = new SharedHudComposer();
            c.Upsert(1, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, "身份\n技能\n详细说明", 60, null, "身份\n技能", true));
            string alone = c.Render(1, 0);
            c.Upsert(1, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, "投票\n选项\no4vote 1 / 2", 20, null));
            string combined = c.Render(1, 0);
            Check(!combined.Contains("详细说明") && combined.Contains("技能") && combined.Contains("o4vote"));
            c.Clear(1, "M06.O4");
            Check(c.Render(1, 0) == alone);
        });
        yield return ("HUD 警告固定区域并到期恢复", () =>
        {
            var c = new SharedHudComposer();
            c.Upsert(1, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, "身份\n技能", 60, null, "身份\n技能", true));
            string before = c.Render(1, 0);
            c.Upsert(1, new HudFragment("M07", "warning", PlayerHudChannel.Warning, "生命不足", 80, 2));
            string during = c.Render(1, 1);
            Check(before.Split('\n').Length == during.Split('\n').Length && during.Contains("生命不足"));
            Check(c.Render(1, 2) == before);
        });
        yield return ("HUD 技能持续中保留冷却", () =>
        {
            var state = HudState();
            string text = AbilityHudPresentation.Build(state, 1, _ => "A1", Array.Empty<string>(), activeUntil: _ => 9);
            Check(text.Contains("生效中 8s") && text.Contains("冷却 89s"));
            string after = AbilityHudPresentation.Build(state, 10, _ => "A1", Array.Empty<string>(), activeUntil: _ => 9);
            Check(!after.Contains("生效中") && after.Contains("冷却 80s"));
        });
        yield return ("HUD 条件不可用显示原因", () =>
        {
            var state = HudState();
            string text = AbilityHudPresentation.Build(state, 91, _ => "A1", Array.Empty<string>(), unavailableReason: _ => "生命值不足");
            Check(text.Contains("不可用") && text.Contains("生命值不足") && !text.Contains("就绪"));
        });
        yield return ("HUD 单面板超过行预算时压缩", () =>
        {
            var c = new SharedHudComposer();
            c.Upsert(1, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, string.Join("\n", Enumerable.Repeat("说明", 14)), 60, null, "身份\n技能", true));
            Check(c.Render(1, 0).Contains("身份") && !c.Render(1, 0).Contains("说明"));
        });
        yield return ("HUD 多警告顺序到期和跨所有者隔离", () =>
        {
            var c = new SharedHudComposer();
            c.Upsert(3, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, "身份", 60, null, "身份", true));
            c.Upsert(3, new HudFragment("M07", "warn1", PlayerHudChannel.Warning, "生命不足", 80, 2));
            c.Upsert(3, new HudFragment("M07", "warn2", PlayerHudChannel.Warning, "无目标", 40, 4));
            c.Upsert(3, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, "o4vote 1 / 2", 20, null));
            string first = c.Render(3, 1);
            Check(first.IndexOf("生命不足", StringComparison.Ordinal) < first.IndexOf("无目标", StringComparison.Ordinal) && first.Contains("o4vote"));
            Check(!c.Render(3, 2).Contains("生命不足") && c.Render(3, 2).Contains("无目标"));
            c.Clear(3, "M07");
            Check(c.Render(3, 5) == "o4vote 1 / 2");
        });
        yield return ("HUD 能力租约按能力和时间隔离", () =>
        {
            var m = new M07ModifierLeaseService();
            m.SetMultiplier(1, "ability-a", VariantModifierKind.DamageOutput, 1.2, 10);
            m.SetMultiplier(2, "ability-a", VariantModifierKind.DamageOutput, 1.2, 20);
            Check(m.GetAbilityExpiry(1, "ability-a", 2) == 10 && m.GetAbilityExpiry(1, "ability-b", 2) is null && m.GetAbilityExpiry(1, "ability-a", 10) is null);
            m.ClearPlayer(1);
            Check(m.GetAbilityExpiry(1, "ability-a", 2) is null && m.GetAbilityExpiry(2, "ability-a", 2) == 20);
        });
        yield return ("Badge 清理恢复当前而非过期信息", () =>
        {
            var all = Exiled.API.Features.Player.Players;
            all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1, CustomInfo = "旧", InfoArea = Exiled.API.Enums.PlayerInfoArea.CustomInfo };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            target.CustomInfo = "其他插件更新";
            service.Remove(1);
            Check(viewer.VisibleText[target.ReferenceHub.networkIdentity] == "其他插件更新");
            all.Clear();
        });
        yield return ("Badge 不向复用 ID 的新连接恢复旧投影", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1 };
            var oldViewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(oldViewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            oldViewer.IsConnected = false; all.Remove(oldViewer);
            var newViewer = new Exiled.API.Features.Player { Id = 2 }; all.Add(newViewer);
            service.Remove(1);
            Check(newViewer.Sends == 0);
            all.Clear();
        });
        yield return ("Badge 未变化的刷新不重复发送", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1 };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            int before = viewer.Sends;
            service.RefreshAll();
            Check(viewer.Sends == before);
            target.CustomInfo = "更新";
            service.RefreshAll();
            Check(viewer.Sends > before && viewer.VisibleText[target.ReferenceHub.networkIdentity].Contains("更新"));
            all.Clear();
        });
        yield return ("Badge 部分失败后清理可重试", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1, CustomInfo = "原始" };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            viewer.FailNextMask = true;
            service.Remove(1);
            int afterFailure = viewer.Sends;
            service.Clear();
            Check(viewer.Sends > afterFailure && viewer.VisibleText[target.ReferenceHub.networkIdentity] == "原始");
            all.Clear();
        });
        yield return ("Badge 目标 ID 复用不继承身份", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1 };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            target.IsConnected = false; all.Remove(target);
            var replacement = new Exiled.API.Features.Player { Id = 1 }; all.Add(replacement);
            service.RefreshAll();
            Check(!viewer.VisibleText.ContainsKey(replacement.ReferenceHub.networkIdentity));
            service.Remove(1); all.Clear();
        });
        yield return ("Badge 阵营变化与重新注册", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1 };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("旧身份", BadgeVisibility.AlliesOnly, true, false));
            Check(viewer.VisibleText[target.ReferenceHub.networkIdentity].Contains("旧身份"));
            service.Register(target, new VariantBadgeDefinition("新身份", BadgeVisibility.AlliesOnly, true, false));
            Check(viewer.VisibleText[target.ReferenceHub.networkIdentity].Contains("新身份"));
            viewer.Role.Type = "Scientist";
            service.RefreshAll();
            Check(viewer.VisibleText[target.ReferenceHub.networkIdentity] == "");
            service.Clear(); all.Clear();
        });
        yield return ("Badge 投影部分失败后刷新可重试", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1, CustomInfo = "原始" };
            var viewer = new Exiled.API.Features.Player { Id = 2, FailNextMask = true };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            int before = viewer.Sends;
            service.RefreshAll();
            Check(viewer.Sends > before && viewer.VisibleText[target.ReferenceHub.networkIdentity].Contains("身份"));
            service.Remove(1);
            Check(viewer.VisibleText[target.ReferenceHub.networkIdentity] == "原始");
            all.Clear();
        });
        yield return ("Badge 清理失败由常规刷新重试", () =>
        {
            var all = Exiled.API.Features.Player.Players; all.Clear();
            var target = new Exiled.API.Features.Player { Id = 1, CustomInfo = "原始" };
            var viewer = new Exiled.API.Features.Player { Id = 2 };
            all.Add(target); all.Add(viewer);
            var service = new EmergencyEvents.RoleVariants.Runtime.VariantBadgeService();
            service.Register(target, new VariantBadgeDefinition("身份", BadgeVisibility.Global, true, false));
            viewer.FailNextMask = true;
            service.Remove(1);
            int failed = viewer.Sends;
            service.RefreshAll();
            Check(viewer.Sends > failed && viewer.VisibleText[target.ReferenceHub.networkIdentity] == "原始");
            all.Clear();
        });
        yield return ("M07 绑定不可用必须拒绝角色赋予", () =>
        {
            bool rejected = false;
            try { AbilitySlotSettings.RequireAvailable(false); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected);
        });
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
        yield return ("M07 Hint 使用身份标题与分层字号", () =>
        {
            string text = AbilityHudPresentation.Build(HudState(), 0, slot => $"A{(int)slot}", Array.Empty<string>());
            Check(text.Contains("<size=135%><b>") && text.Contains("D级人员特殊个体") && text.Contains("D-9341 · 幸存者") && text.Split('\n').Length <= 6);
        });
        yield return ("M07 Hint 技能行包含冷却状态与短效果", () =>
        {
            string text = AbilityHudPresentation.Build(HudState(), 0, slot => $"A{(int)slot}", Array.Empty<string>());
            Check(text.Contains("[1]") && text.Contains("冷却 90s") && text.Contains("恢复 25 HP"));
        });
        yield return ("M07 Maynard 使用 SCP 阵营专属身份标签", () =>
        {
            var definition = ScientistVariantCatalog.Create().Single(role => role.VariantId == "scientist.maynard");
            var state = new PlayerVariantState(9, 1, definition, 0);
            string text = AbilityHudPresentation.Build(state, 0, slot => $"A{(int)slot}", Array.Empty<string>());
            Check(text.Contains("SCP阵营科学家特殊个体") && text.Contains("SCP 身份 · 研究者与渗透者"));
        });
        yield return ("M07 所有特殊角色都有专属 Hint 定位", () =>
        {
            var definitions = DClassVariantCatalog.Create()
                .Concat(ScientistVariantCatalog.Create())
                .Concat(new[]
                {
                    RoleVariantCatalog.CreateChaosInfiltrator(),
                    RoleVariantCatalog.Create93953(),
                    RoleVariantCatalog.Create93989(),
                    RoleVariantCatalog.Create939101(),
                    ScpAugmentationCatalog.CreateScp096(),
                    ScpAugmentationCatalog.CreateScp049(),
                    ScpAugmentationCatalog.CreateScp106(),
                    ScpAugmentationCatalog.CreateScp079(),
                    ScpAugmentationCatalog.CreateScp173(),
                    ScpAugmentationCatalog.CreateScp0492(),
                });
            bool allHaveSpecificProfiles = definitions.All(definition =>
            {
                var state = new PlayerVariantState(9, 1, definition, 0);
                string text = AbilityHudPresentation.Build(state, 0, slot => $"A{(int)slot}", Array.Empty<string>());
                return !text.Contains("特殊能力已接入", StringComparison.Ordinal);
            });
            Check(allHaveSpecificProfiles);
        });
        yield return ("M07 HUD 就绪中文", () => Check(AbilityHudPresentation.Cooldown(0) == "就绪"));
        yield return ("M07 HUD 冷却文案明确", () => Check(AbilityHudPresentation.Cooldown(90) == "冷却 90s"));
        yield return ("M07 技能警告使用醒目高对比样式", () => Check(AbilityHudPresentation.FormatWarning("条件不满足").Contains("<b><color=#FF7777>⚠ 条件不满足</color></b>")));
        yield return ("M07 持续状态行", () => Check(AbilityHudPresentation.TimedStatus("影遁", 10, 4) == "影遁 · 生效中 6s"));
        yield return ("M07 状态结束消失", () => Check(AbilityHudPresentation.TimedStatus("影遁", 10, 10) is null));
        yield return ("M07 clear 保留 O4", () => { var c = new SharedHudComposer(); c.Upsert(1, new HudFragment("M07", "role", PlayerHudChannel.RoleIdentity, "身份", 60, null)); c.Upsert(1, new HudFragment("M06.O4", "o4", PlayerHudChannel.Debug, "O4", 20, null)); c.Clear(1, "M07"); Check(c.Render(1, 8) == "O4"); });
        yield return ("M07 统一卡片保持 O4 共享合成顺序", () =>
        {
            var composer = new SharedHudComposer();
            string card = AbilityHudPresentation.Build(HudState(), 8, slot => $"A{(int)slot}", Array.Empty<string>());
            composer.Upsert(1, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, card, 30, null));
            composer.Upsert(1, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, "O4 COMMAND", 20, null));
            string rendered = composer.Render(1, 8);
            Check(rendered.StartsWith("<size=85%>", StringComparison.Ordinal) && rendered.EndsWith("O4 COMMAND", StringComparison.Ordinal));
        });
        foreach (double t in new[] { 0d, 1d, 7d, 8d })
        {
            double time = t;
            yield return ($"M07 完整 HUD T+{time} 动态 CD", () => { var text = AbilityHudPresentation.Build(HudState(), time, slot => $"A{(int)slot}", Array.Empty<string>()); Check(text.Contains($"冷却 {Math.Ceiling(90 - time):0}s") && text.Contains("[1]") && text.Contains("D级人员特殊个体")); });
        }
        yield return ("M07 HUD 到达刷新时刻更新", () => Check(AbilityHudPresentation.ShouldRefresh(2, 2, false)));
        yield return ("M07 HUD 刷新间隔内节流", () => Check(!AbilityHudPresentation.ShouldRefresh(1.5, 2, false)));
        yield return ("M07 主动成功强制刷新", () => Check(AbilityHudPresentation.ShouldRefresh(1.5, 2, true)));
        yield return ("M07 CD 更新后真实就绪", () => Check(AbilityHudPresentation.Build(HudState(), 90, slot => "A1", Array.Empty<string>()).Contains("就绪")));
        yield return ("M07 已激活技能显示剩余持续时间", () =>
        {
            var definition = RoleVariantCatalog.Create93953();
            var state = new PlayerVariantState(9, 1, definition, 0);
            state.StartCooldown(definition.ActiveAbilities[0].AbilityId, 0, 50);
            string text = AbilityHudPresentation.Build(state, 1, slot => "A1", new[] { "隐秘潜伏 · 生效中 14s" });
            Check(text.Contains("持续中 14s") && text.Contains("冷却 49s"));
        });
        yield return ("M07 SCP-079 状态保留原生次数上限说明", () =>
        {
            var state = new PlayerVariantState(9, 1, ScpAugmentationCatalog.CreateScp079(), 0);
            string text = AbilityHudPresentation.Build(state, 0, slot => $"A{(int)slot}", new[] { "等级 2 · 正向经验 +5% · 能耗 -5% · 等级 4 房间关灯次数仍受原生上限限制" });
            Check(text.Contains("4级关灯次数受原版上限限制"));
        });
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
