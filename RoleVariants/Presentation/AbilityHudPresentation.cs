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

/// <summary>将 M07 身份、技能和实时效果排成统一的玩家 Hint 卡片。</summary>
public static class AbilityHudPresentation
{
    private static readonly IReadOnlyDictionary<string, RoleHudProfile> RoleProfiles =
        new Dictionary<string, RoleHudProfile>(StringComparer.Ordinal)
        {
            ["dclass.d9341.survivor"] = new("D级人员特殊个体", "首次承受致命伤害后仍保留 1 HP", "求生本能", "#F2B84B"),
            ["dclass.d11424.veteran"] = new("D级人员特殊个体", "老兵经验 · 开火压制", "战场经验", "#F2B84B"),
            ["dclass.d7294.musician"] = new("D级人员特殊个体", "节奏强化 · 短时加速", "节奏感", "#F2B84B"),
            ["dclass.d00341.observer"] = new("D级人员特殊个体", "留意附近门卡与重要物资", "数据直觉", "#F2B84B"),
            ["dclass.d20384.experimenter"] = new("D级人员特殊个体", "消耗生命换取研究物资", "异常适应", "#F2B84B"),
            ["dclass.d11424.lucky"] = new("D级人员特殊个体", "幸运波动 · 临危反击", "幸运波动", "#F2B84B"),
            ["dclass.d2179.disaster-survivor"] = new("D级人员特殊个体", "危机适应 · 强化生还", "混乱适应", "#F2B84B"),
            ["dclass.d217.infection-carrier"] = new("D级人员特殊个体", "命中感染 · 死亡爆发", "病毒宿主", "#F2B84B"),
            ["doctor.bright"] = new("科学家特殊个体", "意识转移准备 · 异常研究", "意识转移", "#73C9FF"),
            ["doctor.clef"] = new("科学家特殊个体", "危险直觉 · 影遁脱身", "危险直觉", "#73C9FF"),
            ["doctor.kondraki"] = new("科学家特殊个体", "击杀回复 · 蝴蝶风暴", "混乱创造", "#73C9FF"),
            ["doctor.gears"] = new("科学家特殊个体", "机械重构 · 修复门体或获得 AHP", "", "#73C9FF"),
            ["scientist.iceberg"] = new("科学家特殊个体", "冷静研判 · 短时自保", "冷静推理", "#73C9FF"),
            ["scientist.light"] = new("科学家特殊个体", "紧急指挥 · 队伍增益", "权威调度", "#73C9FF"),
            ["scientist.maynard"] = new("SCP阵营科学家特殊个体", "SCP 身份 · 研究者与渗透者", "危险研究", "#D99BFF"),
            ["chaos.infiltrator"] = new("混沌阵营", "深入设施 · 执行敌后任务", "", "#5DDBAE"),
            ["scp939.53"] = new("SCP-939变异个体", "静止蓄势 · 隐秘潜伏", "迅捷伏击", "#FF707B"),
            ["scp939.89"] = new("SCP-939变异个体", "近身命中 · 野性压制", "野性压制", "#FF707B"),
            ["scp939.101"] = new("SCP-939变异个体", "脱战再生 · 恐惧压制 · 群体协同", "残肢再生 · 恐惧散布 · 群体协同", "#FF707B"),
            ["scp096.augmentation"] = new("SCP增强体", "狂怒期间移速强化", "Face ID", "#FF707B"),
            ["scp049.augmentation"] = new("SCP增强体", "房间级疫病扩散", "救死扶伤", "#FF707B"),
            ["scp106.augmentation"] = new("SCP增强体", "腐化追猎 · 移动强化", "足力健老人鞋", "#FF707B"),
            ["scp079.augmentation"] = new("SCP增强体", "设施控制 · 能源与经验优化", "经验强化 · 能源优化 · 设施调优", "#FF707B"),
            ["scp173.augmentation"] = new("SCP增强体", "眨眼压制 · 击杀溅射 · 强化撞门", "眨眼压制 · 近身溅射 · 撞门强化", "#FF707B"),
            ["scp0492.augmentation"] = new("SCP感染增强体", "专属 COM-15 · 污染协同 · 继承机制", "专属手枪 · 作战协同 · 继承机制", "#FF707B"),
        };

    private static readonly IReadOnlyDictionary<string, string[]> ActiveStatusAliases =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["dclass.d9341.emergency_escape"] = new[] { "紧急逃生" },
            ["dclass.d11424.suppression_fire"] = new[] { "压制射击窗口", "压制射击强化" },
            ["dclass.d7294.musician"] = new[] { "音乐强化" },
            ["dclass.d11424.last_stand"] = new[] { "背水一搏" },
            ["dclass.d2179.survive_extremity"] = new[] { "绝境求生" },
            ["dclass.d217.infection_awakening"] = new[] { "感染觉醒" },
            ["doctor.bright.anomalous_research"] = new[] { "异常研究减速" },
            ["doctor.clef.shadow_escape"] = new[] { "影遁" },
            ["doctor.kondraki.butterfly_storm"] = new[] { "蝴蝶风暴" },
            ["scientist.iceberg.frozen_judgment"] = new[] { "冻结判断" },
            ["scientist.light.emergency_orders"] = new[] { "紧急指令" },
            ["scientist.light.loud_speech"] = new[] { "广播" },
            ["scientist.maynard.experimental_event"] = new[] { "安全模式" },
            ["scp939.53.hidden_lurking"] = new[] { "隐秘潜伏" },
            ["scp049.contamination"] = new[] { "疫病弥漫" },
        };

    /// <summary>统一卡片按固定节奏刷新；不再在开局数秒后切换成另一套排版。</summary>
    public static bool ShouldRefresh(double now, double nextRefreshAt, bool force) => force || now >= nextRefreshAt;

    public static string Build(PlayerVariantState state, double now, Func<ActiveAbilitySlot, string> describeSlot, IEnumerable<string> statuses, bool compact = false, Func<string, double?>? activeUntil = null, Func<string, string?>? unavailableReason = null)
    {
        RoleVariantDefinition definition = state.Definition;
        RoleHudProfile profile = ResolveProfile(definition);
        List<string> activeStatuses = (statuses ?? Array.Empty<string>())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        List<string> lines = new List<string>
        {
            $"<size=85%><b><color={profile.AccentColor}>[{Escape(profile.RoleLabel)}]</color></b></size> <size=135%><b><color=#FFFFFF>{Escape(GetTitle(definition))}</color></b></size>",

        };

        if (!compact) lines.Add($"<size=90%><color=#D4DEE8>{Escape(profile.Tagline)}</color></size>");
        string traits = string.IsNullOrWhiteSpace(profile.TraitSummary)
            ? string.Join(" · ", definition.PassiveAbilities.Select(ability => ability.DisplayName).Where(name => !string.IsNullOrWhiteSpace(name)))
            : profile.TraitSummary;
        if (!string.IsNullOrWhiteSpace(traits))
        {
            lines.Add($"<size=90%><b><color={profile.AccentColor}>特性</color></b> <color=#D4DEE8>{Escape(traits)}</color></size>");
        }

        ActiveAbilityDefinition[] abilities = definition.ActiveAbilities.OrderBy(ability => ability.Slot).ToArray();
        lines.Add($"<size=88%><b><color={profile.AccentColor}>专属主动技能</color></b></size>");
        if (abilities.Length == 0)
        {
            lines.Add("<size=90%><color=#AEBBC8>无额外主动技能</color></size>");
        }

        foreach (ActiveAbilityDefinition ability in abilities)
        {
            double remaining = state.CooldownRemaining(ability.AbilityId, now);
            double? until = activeUntil?.Invoke(ability.AbilityId);
            bool hasAlias = TryTakeActiveStatus(ability.AbilityId, activeStatuses, out string aliasStatus);
            string active = until.HasValue && until.Value > now ? $"生效中 {Math.Ceiling(until.Value - now):0}s" : hasAlias ? aliasStatus : string.Empty;
            string? reason = unavailableReason?.Invoke(ability.AbilityId);
            string key = describeSlot(ability.Slot) ?? string.Empty;
            bool unavailable = key == "未绑定" || !string.IsNullOrWhiteSpace(reason);
            string status = unavailable ? "不可用 · " + (key == "未绑定" ? "未绑定" : reason) : Cooldown(remaining);
            if (unavailable && remaining > 0) status += " · " + Cooldown(remaining);
            if (!string.IsNullOrEmpty(active)) status = active + " · " + status;
            string statusColor = unavailable ? HudStyle.Muted : remaining > 0 ? HudStyle.Cooldown : HudStyle.Ready;
            string description = compact ? string.Empty : CompactDescription(ability.ShortDescription);
            string descriptionText = string.IsNullOrWhiteSpace(description)
                ? string.Empty
                : $" <size=82%><color=#B8C4D0>{Escape(description)}</color></size>";
            string slotLabel = FormatSlotLabel(ability.Slot, key);
            lines.Add($"<b>[{Escape(slotLabel)}] {Escape(ability.DisplayName)}</b> <color={statusColor}><b>{Escape(status)}</b></color>{descriptionText}");
        }

        if (activeStatuses.Count > 0)
        {
            string currentStatus = string.Join(" · ", activeStatuses.Select(CompactStatus));
            lines.Add($"<size=90%><b><color={profile.AccentColor}>当前状态</color></b> <color=#E5EBF1>{Escape(currentStatus)}</color></size>");
        }


        return string.Join("\n", lines);
    }

    public static string Cooldown(double remaining) => remaining <= 0d ? "就绪" : $"冷却 {Math.Ceiling(remaining):0}s";

    public static string FormatWarning(string warning) =>
        $"<size=108%><b><color=#FF7777>⚠ {Escape(warning)}</color></b></size>";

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

    private static RoleHudProfile ResolveProfile(RoleVariantDefinition definition)
    {
        if (RoleProfiles.TryGetValue(definition.VariantId, out RoleHudProfile? profile))
        {
            return profile;
        }

        string label = definition.Faction switch
        {
            RoleFaction.ClassD => "D级人员特殊个体",
            RoleFaction.Foundation => "科学家特殊个体",
            RoleFaction.Chaos => "混沌渗透者",
            RoleFaction.Scp => "SCP增强体",
            _ => "特殊个体",
        };
        string color = GetAccentColor(definition.Faction);
        string traits = string.Join(" · ", definition.PassiveAbilities.Select(ability => ability.DisplayName).Where(name => !string.IsNullOrWhiteSpace(name)));
        return new RoleHudProfile(label, "特殊能力已接入", traits, color);
    }

    private static string GetTitle(RoleVariantDefinition definition) => definition.VariantId == "scientist.maynard"
        ? "梅纳德博士 · Dr. Maynard"
        : string.IsNullOrWhiteSpace(definition.HintIdentity) ? definition.DisplayName : definition.HintIdentity;

    private static string GetAccentColor(RoleFaction faction) => faction switch
    {
        RoleFaction.ClassD => "#F2B84B",
        RoleFaction.Foundation => "#73C9FF",
        RoleFaction.Chaos => "#5DDBAE",
        RoleFaction.Scp => "#FF707B",
        _ => "#D4DEE8",
    };

    private static string FormatSlotLabel(ActiveAbilitySlot slot, string description)
    {
        string number = ((int)slot).ToString();
        return string.IsNullOrWhiteSpace(description) || string.Equals(description, $"A{number}", StringComparison.Ordinal)
            ? number
            : $"{number} · {description}";
    }

    private static bool TryTakeActiveStatus(string abilityId, List<string> statuses, out string statusText)
    {
        statusText = string.Empty;
        if (!ActiveStatusAliases.TryGetValue(abilityId, out string[]? aliases))
        {
            return false;
        }

        string[] matched = statuses
            .Where(line => aliases.Any(alias => line.StartsWith(alias, StringComparison.Ordinal))
                && TryGetPositiveRemainingTime(line, out _))
            .ToArray();
        if (matched.Length == 0)
        {
            return false;
        }

        foreach (string line in matched)
        {
            statuses.Remove(line);
        }

        TryGetPositiveRemainingTime(matched[0], out string remaining);
        statusText = $"持续中 {remaining}";
        return true;
    }

    private static bool TryGetPositiveRemainingTime(string status, out string remaining)
    {
        remaining = string.Empty;
        string? token = status
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .LastOrDefault(candidate => candidate.Length > 1
                && candidate.EndsWith("s", StringComparison.Ordinal)
                && int.TryParse(candidate.Substring(0, candidate.Length - 1), out int seconds)
                && seconds > 0);
        if (token is null)
        {
            return false;
        }

        remaining = token;
        return true;
    }

    private static string CompactDescription(string? description)
    {
        string value = (description ?? string.Empty).Trim();
        while (value.Length > 0 && "。.!！？；;".IndexOf(value[value.Length - 1]) >= 0)
        {
            value = value.Substring(0, value.Length - 1).TrimEnd();
        }

        const int maxLength = 34;
        return value.Length <= maxLength ? value : value.Substring(0, maxLength - 1) + "…";
    }

    private static string CompactStatus(string status)
    {
        return (status ?? string.Empty)
            .Replace("正向经验 +", "经验 +")
            .Replace("能耗 -", "AP 消耗 -")
            .Replace("等级 4 房间关灯次数仍受原生上限限制", "4级关灯次数受原版上限限制");
    }

    private static string Escape(string value) => HudStyle.Escape(value);

    private sealed class RoleHudProfile
    {
        public RoleHudProfile(string roleLabel, string tagline, string traitSummary, string accentColor)
        {
            RoleLabel = roleLabel;
            Tagline = tagline;
            TraitSummary = traitSummary;
            AccentColor = accentColor;
        }

        public string RoleLabel { get; }
        public string Tagline { get; }
        public string TraitSummary { get; }
        public string AccentColor { get; }
    }
}
