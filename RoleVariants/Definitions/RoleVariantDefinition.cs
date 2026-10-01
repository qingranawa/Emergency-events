using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Definitions;

public enum RoleFaction
{
    Unknown,
    Scp,
    Foundation,
    Chaos,
    ClassD,
}

public enum RoleVariantCategory
{
    Scp,
    OpeningSecurity,
    DClass,
    Scientist,
}

public enum HumanVariantKind
{
    None,
    DClass,
    NamedDoctor,
    Specialist,
    SpecialAlignment,
}

public enum ActiveAbilitySlot
{
    ActiveSlot1 = 1,
    ActiveSlot2 = 2,
    ActiveSlot3 = 3,
}

public sealed class PassiveAbilityDefinition
{
    public PassiveAbilityDefinition()
    {
    }

    public PassiveAbilityDefinition(string abilityId, string displayName, string shortDescription)
    {
        AbilityId = abilityId;
        DisplayName = displayName;
        ShortDescription = shortDescription;
    }

    public string AbilityId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;
}

public sealed class ActiveAbilityDefinition
{
    public ActiveAbilityDefinition()
    {
    }

    public ActiveAbilityDefinition(
        string abilityId,
        string displayName,
        ActiveAbilitySlot slot,
        double cooldownSeconds,
        double durationSeconds,
        string shortDescription)
    {
        AbilityId = abilityId;
        DisplayName = displayName;
        Slot = slot;
        CooldownSeconds = cooldownSeconds;
        DurationSeconds = durationSeconds;
        ShortDescription = shortDescription;
    }

    public string AbilityId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public ActiveAbilitySlot Slot { get; set; } = ActiveAbilitySlot.ActiveSlot1;

    public double CooldownSeconds { get; set; }

    public double DurationSeconds { get; set; }

    public string ShortDescription { get; set; } = string.Empty;
}

/// <summary>
/// Context supplied to definition eligibility and compatibility policies.
/// </summary>
public sealed class RoleVariantSelectionContext
{
    public RoleVariantSelectionContext(long roundId, int openingPopulation, string populationTier)
    {
        RoundId = roundId;
        OpeningPopulation = openingPopulation;
        PopulationTier = populationTier ?? string.Empty;
    }

    public long RoundId { get; }

    public int OpeningPopulation { get; }

    public string PopulationTier { get; }
}

/// <summary>
/// Data used to select and initialize one opening role variant.
/// </summary>
public sealed class RoleVariantDefinition
{
    public RoleVariantDefinition()
    {
    }

    public string VariantId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string BaseRoleId { get; set; } = string.Empty;

    public RoleFaction Faction { get; set; } = RoleFaction.Unknown;

    public RoleVariantCategory Category { get; set; } = RoleVariantCategory.Scp;

    public HumanVariantKind HumanVariantKind { get; set; } = HumanVariantKind.None;

    public int? InitialHealth { get; set; }

    public IList<PassiveAbilityDefinition> PassiveAbilities { get; set; } = new List<PassiveAbilityDefinition>();

    public IList<ActiveAbilityDefinition> ActiveAbilities { get; set; } = new List<ActiveAbilityDefinition>();

    public Presentation.VariantBadgeDefinition? Badge { get; set; }

    public string HintIdentity { get; set; } = string.Empty;

    public double Weight { get; set; } = 1d;

    public int MaxPerRound { get; set; } = 1;

    public bool Unique { get; set; } = true;

    public bool Enabled { get; set; } = true;

    public Func<RoleVariantSelectionContext, bool>? Eligibility { get; set; }

    public IReadOnlyList<string> Validate()
    {
        List<string> errors = new List<string>();
        if (string.IsNullOrWhiteSpace(VariantId))
        {
            errors.Add("VariantIdRequired");
        }

        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            errors.Add("DisplayNameRequired");
        }

        if (string.IsNullOrWhiteSpace(BaseRoleId))
        {
            errors.Add("BaseRoleRequired");
        }

        if (MaxPerRound < 1)
        {
            errors.Add("MaxPerRoundInvalid");
        }

        if (double.IsNaN(Weight) || double.IsInfinity(Weight) || Weight <= 0d)
        {
            errors.Add("WeightInvalid");
        }

        if (ActiveAbilities is null)
        {
            errors.Add("ActiveAbilitiesRequired");
        }
        else if (ActiveAbilities.Count > 3)
        {
            errors.Add("ActiveAbilitySlotLimitExceeded");
        }
        else
        {
            HashSet<ActiveAbilitySlot> slots = new HashSet<ActiveAbilitySlot>();
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (ActiveAbilityDefinition ability in ActiveAbilities)
            {
                if (ability is null || string.IsNullOrWhiteSpace(ability.AbilityId) || string.IsNullOrWhiteSpace(ability.DisplayName))
                {
                    errors.Add("ActiveAbilityIdentityRequired");
                    continue;
                }

                if (!Enum.IsDefined(typeof(ActiveAbilitySlot), ability.Slot) || !slots.Add(ability.Slot))
                {
                    errors.Add("ActiveAbilitySlotInvalidOrDuplicate");
                }

                if (!ids.Add(ability.AbilityId))
                {
                    errors.Add("ActiveAbilityIdDuplicate");
                }

                if (ability.CooldownSeconds < 0d || double.IsNaN(ability.CooldownSeconds) || double.IsInfinity(ability.CooldownSeconds)
                    || ability.DurationSeconds < 0d || double.IsNaN(ability.DurationSeconds) || double.IsInfinity(ability.DurationSeconds))
                {
                    errors.Add("ActiveAbilityTimingInvalid");
                }
            }
        }

        if (PassiveAbilities is null)
        {
            errors.Add("PassiveAbilitiesRequired");
        }

        return errors.AsReadOnly();
    }
}
