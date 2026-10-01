using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;

namespace EmergencyEvents.RoleVariants.Humans;

/// <summary>Phase 2 doctors and Scientist specialists.</summary>
public static class ScientistVariantCatalog
{
    public static IReadOnlyList<RoleVariantDefinition> Create()
    {
        return new RoleVariantDefinition[]
        {
            CreateVariant("doctor.bright", "Dr. Bright", 200, HumanVariantKind.NamedDoctor, RoleFaction.Foundation,
                new[] { Passive("doctor.bright.consciousness_transfer", "意识转移", "满足资格时准备一次受保护的意识转移。") },
                new[] { Active("doctor.bright.anomalous_research", "异常研究", ActiveAbilitySlot.ActiveSlot1, 120d, 20d, "获得研究物品并短暂降低移动速度。") },
                globalBadge: true),
            CreateVariant("doctor.clef", "Dr. Clef", 200, HumanVariantKind.NamedDoctor, RoleFaction.Foundation,
                new[] { Passive("doctor.clef.danger_intuition", "危险直觉", "敌对 SCP 进入视线 10 米内时触发。") },
                new[] { Active("doctor.clef.shadow_escape", "影遁", ActiveAbilitySlot.ActiveSlot1, 90d, 8d, "短暂隐身并提升速度。") },
                globalBadge: true),
            CreateVariant("doctor.kondraki", "Dr. Kondraki", 180, HumanVariantKind.NamedDoctor, RoleFaction.Foundation,
                new[] { Passive("doctor.kondraki.chaotic_creation", "混乱创造", "击杀敌对玩家时恢复生命，最高到 150 HP。") },
                new[] { Active("doctor.kondraki.butterfly_storm", "蝴蝶风暴", ActiveAbilitySlot.ActiveSlot1, 100d, 6d, "使 5 米内敌人视野模糊。") },
                globalBadge: true),
            CreateVariant("doctor.gears", "Dr. Gears", 90, HumanVariantKind.NamedDoctor, RoleFaction.Foundation,
                new PassiveAbilityDefinition[0],
                new[] { Active("doctor.gears.mechanical_rebuild", "机械重构", ActiveAbilitySlot.ActiveSlot1, 75d, 0d, "优先修复准星所指的门，否则获得 AHP。") },
                globalBadge: true),
            CreateVariant("scientist.iceberg", "Dr. Iceberg", 95, HumanVariantKind.Specialist, RoleFaction.Foundation,
                new[] { Passive("scientist.iceberg.calm_reasoning", "冷静推理", "敌对 SCP 进入视线 10 米内时获得短暂 SCP-1344。") },
                new[] { Active("scientist.iceberg.frozen_judgment", "冻结判断", ActiveAbilitySlot.ActiveSlot1, 80d, 10d, "暂时免疫心搏骤停并提升速度。") }),
            CreateVariant("scientist.light", "Dr. Light", 100, HumanVariantKind.Specialist, RoleFaction.Foundation,
                new[] { Passive("scientist.light.authoritative_dispatch", "权威调度", "附近同阵营队友获得不可叠加的移动速度与开门速度加成。") },
                new[]
                {
                    Active("scientist.light.emergency_orders", "紧急指令", ActiveAbilitySlot.ActiveSlot1, 120d, 10d, "提升所有存活同阵营玩家的伤害和速度。"),
                    Active("scientist.light.loud_speech", "我能不能大声说话？", ActiveAbilitySlot.ActiveSlot2, 120d, 30d, "申请广播麦克风能力。"),
                }),
            CreateVariant("scientist.maynard", "Dr. Maynard · 梅纳德博士", 75, HumanVariantKind.SpecialAlignment, RoleFaction.Scp,
                new[] { Passive("scientist.maynard.dangerous_research", "危险研究", "击杀敌对目标时增加最大生命值，最高 300 HP。") },
                new[]
                {
                    Active("scientist.maynard.experimental_event", "实验事件", ActiveAbilitySlot.ActiveSlot1, 90d, 15d, "传送至收容间并进入安全模式。"),
                    Active("scientist.maynard.research_results", "研究成果", ActiveAbilitySlot.ActiveSlot2, 60d, 0d, "消耗生命值并获得研究物品。"),
                },
                globalBadge: true),
        };
    }

    private static RoleVariantDefinition CreateVariant(
        string variantId,
        string displayName,
        int health,
        HumanVariantKind humanKind,
        RoleFaction faction,
        IReadOnlyList<PassiveAbilityDefinition> passives,
        IReadOnlyList<ActiveAbilityDefinition> actives,
        bool globalBadge = false)
    {
        bool isGlobal = globalBadge;
        return new RoleVariantDefinition
        {
            VariantId = variantId,
            DisplayName = displayName,
            BaseRoleId = "Scientist",
            Faction = faction,
            Category = RoleVariantCategory.Scientist,
            HumanVariantKind = humanKind,
            InitialHealth = health,
            PassiveAbilities = new List<PassiveAbilityDefinition>(passives),
            ActiveAbilities = new List<ActiveAbilityDefinition>(actives),
            Badge = new VariantBadgeDefinition(
                humanKind == HumanVariantKind.SpecialAlignment ? "Dr. Maynard" : displayName,
                isGlobal ? BadgeVisibility.Global : BadgeVisibility.AlliesOnly,
                showOverhead: true,
                showInPlayerList: isGlobal),
            HintIdentity = displayName,
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }

    private static PassiveAbilityDefinition Passive(string id, string name, string description) => new PassiveAbilityDefinition(id, name, description);

    private static ActiveAbilityDefinition Active(
        string id,
        string name,
        ActiveAbilitySlot slot,
        double cooldown,
        double duration,
        string description) => new ActiveAbilityDefinition(id, name, slot, cooldown, duration, description);
}
