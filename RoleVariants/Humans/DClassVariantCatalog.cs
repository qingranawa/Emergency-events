using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;

namespace EmergencyEvents.RoleVariants.Humans;

/// <summary>Phase 2 D-Class identities. Duplicate source display numbers remain distinct by VariantId.</summary>
public static class DClassVariantCatalog
{
    public static IReadOnlyList<RoleVariantDefinition> Create()
    {
        return new RoleVariantDefinition[]
        {
            CreateVariant(
                "dclass.d9341.survivor", "D-9341 · 幸存者", 100,
                new PassiveAbilityDefinition("dclass.d9341.survival_instinct", "求生本能", "首次致命伤害后保留 1 HP。"),
                new ActiveAbilityDefinition("dclass.d9341.emergency_escape", "紧急逃生", ActiveAbilitySlot.ActiveSlot1, 90d, 8d, "恢复 25 HP 并获得短暂速度提升。")),
            CreateVariant(
                "dclass.d11424.veteran", "D-11424 · 老兵", 120,
                new PassiveAbilityDefinition("dclass.d11424.battle_experience", "战场经验", "枪械子弹伤害降低 15%。"),
                new ActiveAbilityDefinition("dclass.d11424.suppression_fire", "压制射击", ActiveAbilitySlot.ActiveSlot1, 60d, 8d, "开火窗口内提升速度并获得 SCP-1853。")),
            CreateVariant(
                "dclass.d7294.musician", "D-7294 · 音乐家", 100,
                new PassiveAbilityDefinition("dclass.d7294.rhythm", "节奏感", "持续拥有由 M07 管理的 SCP-1853 效果。"),
                new ActiveAbilityDefinition("dclass.d7294.musician", "你滴，音乐家？", ActiveAbilitySlot.ActiveSlot1, 90d, 10d, "获得短暂速度提升。")),
            CreateVariant(
                "dclass.d00341.observer", "D-00341 · 观察者", 80,
                new PassiveAbilityDefinition("dclass.d00341.data_intuition", "数据直觉", "周期提示附近的钥匙卡或重要掉落物。"),
                new ActiveAbilityDefinition("dclass.d00341.overload_hack", "过载黑客", ActiveAbilitySlot.ActiveSlot1, 75d, 0d, "强制打开准星所指的可交互门。")),
            CreateVariant(
                "dclass.d20384.experimenter", "D-20384 · 实验狂徒", 90,
                new PassiveAbilityDefinition("dclass.d20384.anomalous_adaptation", "异常适应", "首次 SCP 特殊物品负面效果免疫。"),
                new ActiveAbilityDefinition("dclass.d20384.high_risk_trial", "高风险试验", ActiveAbilitySlot.ActiveSlot1, 120d, 0d, "消耗生命值并获得随机研究物品。")),
            CreateVariant(
                "dclass.d11424.lucky", "D-11424 · 倒霉幸运儿", 85,
                new PassiveAbilityDefinition("dclass.d11424.luck_fluctuation", "幸运波动", "每次可处理伤害有 15% 概率完全免疫。"),
                new ActiveAbilityDefinition("dclass.d11424.last_stand", "背水一搏", ActiveAbilitySlot.ActiveSlot1, 100d, 15d, "消耗生命值并提高输出伤害。")),
            CreateVariant(
                "dclass.d2179.disaster-survivor", "D-2179 · 灾难幸存者", 110,
                new PassiveAbilityDefinition("dclass.d2179.chaos_adaptation", "混乱适应", "核弹或 CASSIE 播报期间提升移动速度。"),
                new ActiveAbilityDefinition("dclass.d2179.survive_extremity", "绝境求生", ActiveAbilitySlot.ActiveSlot1, 120d, 10d, "恢复生命并降低受到的伤害。")),
            CreateVariant(
                "dclass.d217.infection-carrier", "D-217 · 感染载体", 95,
                new PassiveAbilityDefinition("dclass.d217.viral_host", "病毒宿主", "死亡时对附近玩家造成一次爆炸伤害。"),
                new ActiveAbilityDefinition("dclass.d217.infection_awakening", "感染觉醒", ActiveAbilitySlot.ActiveSlot1, 90d, 10d, "成功命中时附加短时中毒。")),
        };
    }

    private static RoleVariantDefinition CreateVariant(
        string variantId,
        string displayName,
        int health,
        PassiveAbilityDefinition passive,
        ActiveAbilityDefinition active)
    {
        return new RoleVariantDefinition
        {
            VariantId = variantId,
            DisplayName = displayName,
            BaseRoleId = "ClassD",
            Faction = RoleFaction.ClassD,
            Category = RoleVariantCategory.DClass,
            HumanVariantKind = HumanVariantKind.DClass,
            InitialHealth = health,
            PassiveAbilities = new List<PassiveAbilityDefinition> { passive },
            ActiveAbilities = new List<ActiveAbilityDefinition> { active },
            Badge = new VariantBadgeDefinition(displayName, BadgeVisibility.AlliesOnly, showOverhead: true, showInPlayerList: false),
            HintIdentity = displayName,
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }
}
