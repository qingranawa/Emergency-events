using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>Round-start-only bridge from M01's slot contract to M07 role allocation.</summary>
public sealed class M07OpeningAllocationService
{
    private readonly RoleVariantConfig config;
    private readonly IRandomSource random;

    public M07OpeningAllocationService(RoleVariantConfig config, IRandomSource random)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public bool TryAllocate(OpeningRoleAllocationContract contract, out OpeningRoleAllocationResult? result)
    {
        if (!config.Enabled)
        {
            result = null;
            return false;
        }

        IReadOnlyList<RoleVariantDefinition> roster = RoleVariantCatalog.CreateCurrentPhase1ScpRoster();
        if (!config.ScpVariantSystemEnabled)
        {
            List<RoleVariantDefinition> baseRoleRoster = new List<RoleVariantDefinition>();
            foreach (RoleVariantDefinition candidate in roster)
            {
                if (candidate.VariantId.StartsWith("scp939.", StringComparison.Ordinal))
                {
                    continue;
                }

                baseRoleRoster.Add(candidate);
            }

            baseRoleRoster.Add(CreateVanillaScp939());

            roster = baseRoleRoster.AsReadOnly();
        }
        else
        {
            SetVariantConfig(roster, "scp939.53", config.Scp93953Enabled, config.Scp93953Health, config.Scp93953StealthCooldownSeconds, config.Scp93953StealthDurationSeconds);
            SetVariantConfig(roster, "scp939.89", config.Scp93989Enabled, config.Scp93989Health, null, null);
            SetVariantConfig(roster, "scp939.101", config.Scp939101Enabled, config.Scp939101Health, config.Scp939101DashCooldownSeconds, null);

            if (!roster.Any(candidate => candidate.VariantId.StartsWith("scp939.", StringComparison.Ordinal) && candidate.Enabled))
            {
                List<RoleVariantDefinition> vanillaFallback = new List<RoleVariantDefinition>();
                foreach (RoleVariantDefinition candidate in roster)
                {
                    if (!candidate.VariantId.StartsWith("scp939.", StringComparison.Ordinal))
                    {
                        vanillaFallback.Add(candidate);
                    }
                }

                vanillaFallback.Add(CreateVanillaScp939());
                roster = vanillaFallback.AsReadOnly();
            }
        }

        OpeningRoleAllocationResult opening = new OpeningRoleAllocator(roster, random).Allocate(contract);
        if (!config.OpeningSecuritySplitEnabled)
        {
            List<OpeningRoleAssignment> unmodifiedAssignments = new List<OpeningRoleAssignment>(opening.Assignments.Count);
            foreach (OpeningRoleAssignment assignment in opening.Assignments)
            {
                if (assignment.Kind == OpeningRoleAssignmentKind.ChaosInfiltrator)
                {
                    unmodifiedAssignments.Add(new OpeningRoleAssignment(
                        assignment.PlayerId,
                        "FacilityGuard",
                        OpeningRoleAssignmentKind.FacilityGuard));
                }
                else
                {
                    unmodifiedAssignments.Add(assignment);
                }
            }

            result = new OpeningRoleAllocationResult(
                opening.RoundId,
                unmodifiedAssignments,
                opening.SelectedScpVariantIds,
                opening.RemainingPlayerIds,
                contract.SecurityOpeningPoolSlots,
                0,
                "OpeningSecuritySplitDisabled",
                opening.FoundationUsesElevatorA,
                candidateScpVariantIds: opening.CandidateScpVariantIds);
            return true;
        }

        result = opening;
        return true;
    }

    private static void SetVariantConfig(
        IReadOnlyList<RoleVariantDefinition> roster,
        string variantId,
        bool enabled,
        int health,
        double? activeCooldown,
        double? activeDuration)
    {
        foreach (RoleVariantDefinition variant in roster)
        {
            if (!string.Equals(variant.VariantId, variantId, StringComparison.Ordinal))
            {
                continue;
            }

            variant.Enabled = enabled;
            variant.InitialHealth = health;
            if (activeCooldown.HasValue && variant.ActiveAbilities.Count > 0)
            {
                variant.ActiveAbilities[0].CooldownSeconds = activeCooldown.Value;
            }

            if (activeDuration.HasValue && variant.ActiveAbilities.Count > 0)
            {
                variant.ActiveAbilities[0].DurationSeconds = activeDuration.Value;
            }

            return;
        }
    }

    private static RoleVariantDefinition CreateVanillaScp939()
    {
        return new RoleVariantDefinition
        {
            VariantId = "scp.scp939.vanilla",
            DisplayName = "Scp939",
            BaseRoleId = "Scp939",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            HintIdentity = "Scp939",
            Weight = 1d,
            MaxPerRound = int.MaxValue,
            Unique = false,
        };
    }
}
