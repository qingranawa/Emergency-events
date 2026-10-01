using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Scps;

public static class ScpAugmentationCatalog
{
    public static IReadOnlyList<RoleVariantDefinition> Create(RoleVariantConfig config)
    {
        var definitions = new List<RoleVariantDefinition>();
        if (config.Scp096EnhancementEnabled)
        {
            definitions.Add(CreateScp096(config.Scp096InitialHealth));
        }

        if (config.Scp049EnhancementEnabled)
        {
            definitions.Add(CreateScp049(
                config.Scp049InitialHealth,
                config.Scp049ContaminationCooldownSeconds,
                config.WorldEffectsEnabled,
                config.Scp049ContaminationDurationSeconds));
        }

        if (config.Scp106EnhancementEnabled)
        {
            definitions.Add(CreateScp106(config.Scp106InitialHealth));
        }

        if (config.Scp079EnhancementEnabled)
        {
            definitions.Add(CreateScp079());
        }

        if (config.Scp173EnhancementEnabled)
        {
            definitions.Add(CreateScp173(config.Scp173InitialHealth));
        }

        if (config.Scp0492EnhancementEnabled)
        {
            definitions.Add(CreateScp0492(config.Scp0492InitialHealth));
        }

        return definitions.AsReadOnly();
    }

    public static RoleVariantDefinition CreateScp096(int health = 3200)
    {
        return CreateBase("scp096.augmentation", "SCP-096", "Scp096", health,
            new PassiveAbilityDefinition("scp096.face_id", "Face ID", "狂怒期间移动速度提高 13%。"));
    }

    public static RoleVariantDefinition CreateScp049(
        int health = 3700,
        double contaminationCooldownSeconds = 90d,
        bool contaminationEnabled = true,
        double contaminationDurationSeconds = 45d)
    {
        RoleVariantDefinition definition = CreateBase("scp049.augmentation", "SCP-049", "Scp049", health,
            new PassiveAbilityDefinition("scp049.compassion", "救死扶伤", "持续获得 SCP-1344 效果。"));
        if (contaminationEnabled)
        {
            definition.ActiveAbilities.Add(new ActiveAbilityDefinition(
                "scp049.contamination",
                "疫病弥漫",
                ActiveAbilitySlot.ActiveSlot1,
                contaminationCooldownSeconds,
                contaminationDurationSeconds,
                "污染当前房间，使敌对人类每秒受到伤害。"));
        }
        return definition;
    }

    public static RoleVariantDefinition CreateScp106(int health = 3200)
    {
        return CreateBase("scp106.augmentation", "SCP-106", "Scp106", health,
            new PassiveAbilityDefinition("scp106.shoes", "足力健老人鞋", "移动速度提高 15%；当前角色无通用耐力消耗接口。"));
    }

    public static RoleVariantDefinition CreateScp079()
    {
        return CreateBase("scp079.augmentation", "SCP-079", "Scp079", null,
            new PassiveAbilityDefinition("scp079.everyone_gets_stronger", "SCP 都加强了我也要", "开局等级 2；正向经验获取额外 +5。"),
            new PassiveAbilityDefinition("scp079.power_saver", "能源优化", "SCP-079 所有可识别 Auxiliary Power 消耗降低 5%。"),
            new PassiveAbilityDefinition("scp079.fvv", "基金会 FVV", "等级 4 与等级 5 分别调整指定的关灯能力消耗。"));
    }

    public static RoleVariantDefinition CreateScp173(int health = 5000)
    {
        return CreateBase("scp173.augmentation", "SCP-173", "Scp173", health,
            new PassiveAbilityDefinition("scp173.vision_fatigue", "视力疲劳", "受害者眨眼冷却缩短 30%。"),
            new PassiveAbilityDefinition("scp173.collateral", "都有份", "正常致死攻击会对 2 米内敌对人类造成其当前生命值 50% 的伤害。"),
            new PassiveAbilityDefinition("scp173.door_breaking", "我们都在努力的活着", "正常撞击可破坏门时，使用原版门伤害流程加速破坏。"));
    }

    public static RoleVariantDefinition CreateScp0492(int health = 700)
    {
        return CreateBase("scp0492.augmentation", "SCP-049-2", "Scp0492", health,
            new PassiveAbilityDefinition("scp0492.sidearm", "时代变了，人类", "专属 COM-15、不可丢弃；仅该武器射击时补充 9mm 备用弹药。"),
            new PassiveAbilityDefinition("scp0492.coordination", "作战协同", "SCP-049 污染激活后获得 10 秒增益。"),
            new PassiveAbilityDefinition("scp0492.succession", "立长立贤", "SCP-049 死亡后，最高生命值的存活 049-2 可继承。"));
    }

    private static RoleVariantDefinition CreateBase(string id, string name, string role, int? health, params PassiveAbilityDefinition[] passives)
    {
        return new RoleVariantDefinition
        {
            VariantId = id,
            DisplayName = name,
            BaseRoleId = role,
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            InitialHealth = health,
            HintIdentity = name,
            PassiveAbilities = new List<PassiveAbilityDefinition>(passives),
            ActiveAbilities = new List<ActiveAbilityDefinition>(),
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }
}
