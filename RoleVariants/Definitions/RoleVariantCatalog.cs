using System;
using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Presentation;

namespace EmergencyEvents.RoleVariants.Definitions;

/// <summary>
/// The Phase 1 opening pool. Supported base roles come from the current M01 roster;
/// the shared Scp939 base role is replaced by its three independent variants.
/// </summary>
public static class RoleVariantCatalog
{
    private static readonly IReadOnlyList<string> SupportedScpRoleIds =
        Array.AsReadOnly(new[]
    {
        "Scp049", "Scp079", "Scp096", "Scp106", "Scp173", "Scp3114", "Scp939",
    });

    public static IReadOnlyList<string> CurrentSupportedScpRoleIds => SupportedScpRoleIds;

    public static IReadOnlyList<RoleVariantDefinition> CreateCurrentPhase1ScpRoster()
    {
        return CreatePhase1ScpRoster(SupportedScpRoleIds);
    }

    public static IReadOnlyList<RoleVariantDefinition> CreatePhase1ScpRoster(IReadOnlyList<string> supportedScpRoles)
    {
        if (supportedScpRoles is null)
        {
            throw new ArgumentNullException(nameof(supportedScpRoles));
        }

        HashSet<string> available = new HashSet<string>(supportedScpRoles, StringComparer.Ordinal);
        List<RoleVariantDefinition> roster = new List<RoleVariantDefinition>();
        foreach (string roleId in SupportedScpRoleIds)
        {
            if (roleId == "Scp939" || !available.Contains(roleId))
            {
                continue;
            }

            roster.Add(new RoleVariantDefinition
            {
                VariantId = "scp." + roleId.ToLowerInvariant(),
                DisplayName = roleId,
                BaseRoleId = roleId,
                Faction = RoleFaction.Scp,
                Category = RoleVariantCategory.Scp,
                HintIdentity = roleId,
                Weight = 1d,
                MaxPerRound = 1,
                Unique = true,
            });
        }

        if (available.Contains("Scp939"))
        {
            roster.Add(Create93953());
            roster.Add(Create93989());
            roster.Add(Create939101());
        }

        return roster.AsReadOnly();
    }

    public static RoleVariantDefinition CreateChaosInfiltrator()
    {
        return new RoleVariantDefinition
        {
            VariantId = "chaos.infiltrator",
            DisplayName = "Chaos Infiltrator",
            BaseRoleId = "ChaosConscript",
            Faction = RoleFaction.Chaos,
            Category = RoleVariantCategory.OpeningSecurity,
            HintIdentity = "混沌渗透者",
            Badge = new VariantBadgeDefinition("混沌渗透者", BadgeVisibility.AlliesOnly, showOverhead: true, showInPlayerList: false),
            Weight = 1d,
            MaxPerRound = int.MaxValue,
            Unique = false,
        };
    }

    public static RoleVariantDefinition Create93953()
    {
        return new RoleVariantDefinition
        {
            VariantId = "scp939.53",
            DisplayName = "SCP-939-53",
            BaseRoleId = "Scp939",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            InitialHealth = 2700,
            HintIdentity = "SCP-939-53",
            PassiveAbilities = new List<PassiveAbilityDefinition>
            {
                new PassiveAbilityDefinition("scp939.53.swift_ambush", "迅捷伏击", "静止蓄力后下一次攻击额外造成 15% 伤害。"),
            },
            ActiveAbilities = new List<ActiveAbilityDefinition>
            {
                new ActiveAbilityDefinition("scp939.53.hidden_lurking", "隐秘潜伏", ActiveAbilitySlot.ActiveSlot1, 50d, 15d, "进入隐身并获得 SCP-1344 效果，持续 15 秒。"),
            },
            Badge = new VariantBadgeDefinition("SCP-939-53", BadgeVisibility.AlliesOnly, showOverhead: true, showInPlayerList: false),
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }

    public static RoleVariantDefinition Create93989()
    {
        return new RoleVariantDefinition
        {
            VariantId = "scp939.89",
            DisplayName = "SCP-939-89",
            BaseRoleId = "Scp939",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            InitialHealth = 3200,
            HintIdentity = "SCP-939-89",
            PassiveAbilities = new List<PassiveAbilityDefinition>
            {
                new PassiveAbilityDefinition("scp939.89.wild_suppression", "野性压制", "命中敌人后使其减速 10%，持续 3 秒。"),
            },
            Badge = new VariantBadgeDefinition("SCP-939-89", BadgeVisibility.AlliesOnly, showOverhead: true, showInPlayerList: false),
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }

    public static RoleVariantDefinition Create939101()
    {
        return new RoleVariantDefinition
        {
            VariantId = "scp939.101",
            DisplayName = "SCP-939-101",
            BaseRoleId = "Scp939",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            InitialHealth = 3000,
            HintIdentity = "SCP-939-101",
            PassiveAbilities = new List<PassiveAbilityDefinition>
            {
                new PassiveAbilityDefinition("scp939.101.regeneration", "残肢再生", "脱离战斗后逐步恢复生命。"),
                new PassiveAbilityDefinition("scp939.101.fear", "恐惧散布", "敌人进入 3 米范围时受到短暂控制。"),
                new PassiveAbilityDefinition("scp939.101.pack_synergy", "群体协同", "同区域有其他存活 939 时获得增益。"),
            },
            ActiveAbilities = new List<ActiveAbilityDefinition>
            {
                new ActiveAbilityDefinition("scp939.101.limb_rush", "残肢突袭", ActiveAbilitySlot.ActiveSlot1, 45d, 0d, "向前突进并伤害路径上的敌人。"),
            },
            Badge = new VariantBadgeDefinition("SCP-939-101", BadgeVisibility.AlliesOnly, showOverhead: true, showInPlayerList: false),
            Weight = 1d,
            MaxPerRound = 1,
            Unique = true,
        };
    }
}
