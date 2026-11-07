using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Presentation;

public interface IAbilityHudStatusProvider
{
    IReadOnlyList<string> GetHudStatusLines(int playerId, double now);
}

public static class AbilityHudPresentation
{
    public static bool ShouldRefresh(double assignedAt, double now, double nextRefreshAt, bool compactPublished, bool force) =>
        force || now >= nextRefreshAt || compactPublished == IsDetailed(assignedAt, now);

    public static string Build(PlayerVariantState state, double now, Func<ActiveAbilitySlot, string> describeSlot, IEnumerable<string> statuses, bool compact = false, Func<string, double?>? activeUntil = null, Func<string, string?>? unavailableReason = null)
    {
        bool detailed = !compact && IsDetailed(state.AssignedAt, now);
        RoleVariantDefinition definition = state.Definition;
        string accent = HudStyle.Faction(definition.Faction);
        string identity = string.IsNullOrWhiteSpace(definition.HintIdentity) ? definition.DisplayName : definition.HintIdentity;
        List<string> lines = new List<string>
        {
            HudStyle.Color(accent, $"<size=110%><b>{HudStyle.Escape(identity)}</b></size>"),
        };
        if (detailed) lines.Add(HudStyle.Color(HudStyle.Muted, GetIdentityDescription(definition)));
        foreach (ActiveAbilityDefinition ability in definition.ActiveAbilities.OrderBy(ability => ability.Slot))
        {
            string key = describeSlot(ability.Slot) ?? string.Empty;
            double remaining = state.CooldownRemaining(ability.AbilityId, now);
            string? reason = unavailableReason?.Invoke(ability.AbilityId);
            bool unavailable = string.Equals(key, "未绑定", StringComparison.Ordinal) || !string.IsNullOrWhiteSpace(reason);
            string status = unavailable ? "不可用 · " + (string.Equals(key, "未绑定", StringComparison.Ordinal) ? "未绑定" : HudStyle.Escape(reason)) + (remaining > 0d ? $" · 冷却 {Cooldown(remaining)}" : "") : remaining > 0d ? $"冷却 {Cooldown(remaining)}" : "就绪";
            string color = unavailable ? HudStyle.Muted : remaining > 0d ? HudStyle.Cooldown : HudStyle.Ready;
            double? until = activeUntil?.Invoke(ability.AbilityId);
            string active = until.HasValue && until.Value > now
                ? HudStyle.Color(HudStyle.Command, $"生效中 {Math.Ceiling(until.Value - now):0}s") + " · " : string.Empty;
            lines.Add($"{HudStyle.Color(accent, "[" + HudStyle.Escape(key) + "]")} {HudStyle.Escape(ability.DisplayName)} · {active}{HudStyle.Color(color, status)}");
            if (detailed && !string.IsNullOrWhiteSpace(ability.ShortDescription))
                lines.Add(HudStyle.Color(HudStyle.Muted, HudStyle.Escape(ability.ShortDescription)));
        }
        if (definition.ActiveAbilities.Count == 0) lines.Add(HudStyle.Color(HudStyle.Muted, "主动技能：无"));
        if (definition.PassiveAbilities.Count > 0)
        {
            lines.Add(HudStyle.Color(HudStyle.Muted, "特性 · " + string.Join("、", definition.PassiveAbilities.Select(ability => HudStyle.Escape(ability.DisplayName)))));
            if (detailed)
                foreach (PassiveAbilityDefinition ability in definition.PassiveAbilities)
                    if (!string.IsNullOrWhiteSpace(ability.ShortDescription))
                        lines.Add(HudStyle.Color(HudStyle.Muted, HudStyle.Escape(ability.ShortDescription)));
        }
        string[] currentStatuses = (statuses ?? Array.Empty<string>()).Where(line => !string.IsNullOrWhiteSpace(line)).Distinct().ToArray();
        if (currentStatuses.Length > 0)
        {
            lines.Add(HudStyle.Color(accent, "当前状态"));
            lines.AddRange(currentStatuses.Select(line => HudStyle.Color(HudStyle.Text, HudStyle.Escape(line))));
        }
        return string.Join("\n", lines);
    }

    public static string GetIdentityDescription(RoleVariantDefinition definition) => definition.Faction switch
    {
        RoleFaction.Scp => "SCP 阵营特殊身份",
        RoleFaction.Foundation => "基金会特殊身份",
        RoleFaction.Chaos => "混沌分裂者开局职业",
        RoleFaction.ClassD => "D级人员特殊身份",
        _ => "特殊身份",
    };

    public static bool IsDetailed(double assignedAt, double now) => now < assignedAt + 8d;
    public static string Cooldown(double remaining) => remaining <= 0d ? "就绪" : $"{Math.Ceiling(remaining):0}s";
    public static string? TimedStatus(string name, double expiresAt, double now) => now < expiresAt ? $"{name} · 生效中 {Math.Ceiling(expiresAt - now):0}s" : null;
    public static string? Warning(string reason) => reason switch
    {
        "AbilityCooldown" => "冷却中", "AbilityUnavailable" or "VariantUnavailable" => "当前技能不可用",
        "InventoryFull" => "背包已满", "HealthRequirement" => "生命值不足",
        "DoorUnavailable" or "DoorTargetUnavailable" or "NoTarget" => "当前没有有效目标",
        "VoiceRoutingUnavailable" => "当前广播不可用",
        "ResearchItemPoolEmpty" or "ResearchItemUnavailable" => "研究物品不可用",
        "ContainmentRoomUnavailable" or "RoomUnavailable" => "无可用房间",
        "UnsupportedSurface" => "当前位置不可用",
        "UnsupportedByCurrentRole" => "当前角色不支持该效果",
        "AbilityRejected" => "条件不满足",
        "EffectUnavailable" or "ActivationFailed" => "技能未能生效：效果不可用",
        "SafeTeleportPointUnavailable" => "当前房间没有可用的安全传送点",
        "NoValidTarget" => "当前无有效目标",
        _ => null,
    };
    public static string? SourceName(string id) => id switch
    {
        "dclass.d9341.survival_instinct" => "求生本能加速",
        "dclass.d9341.emergency_escape" => "紧急逃生",
        "dclass.d11424.suppression_fire" => "压制射击强化",
        "dclass.d7294.musician" => "音乐强化",
        "dclass.d11424.last_stand" => "背水一搏",
        "dclass.d2179.survive_extremity" => "绝境求生",
        "dclass.d217.infection_awakening" => "感染觉醒",
        "doctor.clef.shadow_escape" => "影遁",
        "doctor.bright.anomalous_research" => "异常研究减速",
        "scientist.iceberg.frozen_judgment" => "冻结判断",
        _ => null,
    };
}
