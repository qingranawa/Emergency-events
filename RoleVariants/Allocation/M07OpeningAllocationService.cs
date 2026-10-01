using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Humans;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>Round-start-only bridge from M01's slot contract to M07 role allocation.</summary>
public sealed class M07OpeningAllocationService
{
    private readonly RoleVariantConfig config;
    private readonly IRandomSource random;
    private readonly Func<bool> maynardSpawnRoomAvailable;

    public M07OpeningAllocationService(RoleVariantConfig config, IRandomSource random, Func<bool>? maynardSpawnRoomAvailable = null)
    {
        this.config = config ?? throw new ArgumentNullException(nameof(config));
        this.random = random ?? throw new ArgumentNullException(nameof(random));
        this.maynardSpawnRoomAvailable = maynardSpawnRoomAvailable ?? (() => true);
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
        IReadOnlyList<RoleVariantDefinition> dClassCandidates = ConfigureDClassCandidates(DClassVariantCatalog.Create());
        IReadOnlyList<RoleVariantDefinition> scientistCandidates = ConfigureScientistCandidates(ScientistVariantCatalog.Create());
        RoleVariantSelectionContext humanContext = new RoleVariantSelectionContext(
            contract.RoundId,
            contract.OpeningPopulation,
            contract.PopulationTier);
        HumanVariantAllocation dClassAllocation = HumanOpeningVariantAllocator.Allocate(
            contract.ClassDSlots,
            dClassCandidates,
            random,
            humanContext);
        bool scp079Present = opening.SelectedScpVariantIds.Contains("scp.scp079", StringComparer.Ordinal);
        ScientistVariantAllocation scientistAllocation = ScientistOpeningAllocator.Allocate(
            contract.ScientistSlots,
            scientistCandidates,
            random,
            humanContext,
            scp079Present,
            maynardSpawnRoomAvailable());
        List<OpeningRoleAssignment> completeAssignments = opening.Assignments.ToList();
        int humanPlayerIndex = 0;
        foreach (RoleVariantDefinition variant in dClassAllocation.SelectedVariants)
        {
            completeAssignments.Add(new OpeningRoleAssignment(
                opening.RemainingPlayerIds[humanPlayerIndex++],
                "ClassD",
                OpeningRoleAssignmentKind.ClassD,
                variant.VariantId));
        }

        while (humanPlayerIndex < contract.ClassDSlots)
        {
            completeAssignments.Add(new OpeningRoleAssignment(
                opening.RemainingPlayerIds[humanPlayerIndex++],
                "ClassD",
                OpeningRoleAssignmentKind.ClassD));
        }

        foreach (RoleVariantDefinition variant in scientistAllocation.SelectedVariants)
        {
            completeAssignments.Add(new OpeningRoleAssignment(
                opening.RemainingPlayerIds[humanPlayerIndex++],
                "Scientist",
                OpeningRoleAssignmentKind.Scientist,
                variant.VariantId));
        }

        while (humanPlayerIndex < contract.ClassDSlots + contract.ScientistSlots)
        {
            completeAssignments.Add(new OpeningRoleAssignment(
                opening.RemainingPlayerIds[humanPlayerIndex++],
                "Scientist",
                OpeningRoleAssignmentKind.Scientist));
        }

        string[] fallbackReasons = dClassAllocation.FallbackReason is null
            ? scientistAllocation.FallbackReasons.ToArray()
            : new[] { dClassAllocation.FallbackReason }.Concat(scientistAllocation.FallbackReasons).Distinct(StringComparer.Ordinal).ToArray();
        opening = new OpeningRoleAllocationResult(
            opening.RoundId,
            completeAssignments,
            opening.SelectedScpVariantIds,
            opening.RemainingPlayerIds.Skip(humanPlayerIndex),
            opening.FacilityGuardCount,
            opening.ChaosInfiltratorCount,
            opening.SecurityFallbackReason,
            opening.FoundationUsesElevatorA,
            candidateScpVariantIds: opening.CandidateScpVariantIds,
            selectedDClassVariantIds: dClassAllocation.SelectedVariants.Select(variant => variant.VariantId),
            selectedScientistVariantIds: scientistAllocation.SelectedVariants.Select(variant => variant.VariantId),
            candidateDClassVariantIds: dClassCandidates.Where(candidate => candidate.Enabled).Select(candidate => candidate.VariantId),
            candidateScientistVariantIds: scientistCandidates.Where(candidate => candidate.Enabled).Select(candidate => candidate.VariantId),
            humanFallbackReasons: fallbackReasons,
            maynardEligible: scientistAllocation.MaynardEligible);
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
                candidateScpVariantIds: opening.CandidateScpVariantIds,
                selectedDClassVariantIds: opening.SelectedDClassVariantIds,
                selectedScientistVariantIds: opening.SelectedScientistVariantIds,
                candidateDClassVariantIds: opening.CandidateDClassVariantIds,
                candidateScientistVariantIds: opening.CandidateScientistVariantIds,
                humanFallbackReasons: opening.HumanFallbackReasons,
                maynardEligible: opening.MaynardEligible);
            return true;
        }

        result = opening;
        return true;
    }

    private IReadOnlyList<RoleVariantDefinition> ConfigureDClassCandidates(IReadOnlyList<RoleVariantDefinition> candidates)
    {
        foreach (RoleVariantDefinition candidate in candidates)
        {
            candidate.Enabled = config.DClassVariantsEnabled && candidate.VariantId switch
            {
                "dclass.d9341.survivor" => config.DClassD9341Enabled,
                "dclass.d11424.veteran" => config.DClassD11424VeteranEnabled,
                "dclass.d7294.musician" => config.DClassD7294Enabled,
                "dclass.d00341.observer" => config.DClassD00341Enabled,
                "dclass.d20384.experimenter" => config.DClassD20384Enabled,
                "dclass.d11424.lucky" => config.DClassD11424LuckyEnabled,
                "dclass.d2179.disaster-survivor" => config.DClassD2179Enabled,
                "dclass.d217.infection-carrier" => config.DClassD217Enabled,
                _ => false,
            };
            candidate.InitialHealth = candidate.VariantId switch
            {
                "dclass.d9341.survivor" => config.DClassD9341Health,
                "dclass.d11424.veteran" => config.DClassVeteranHealth,
                "dclass.d7294.musician" => config.DClassMusicianHealth,
                "dclass.d00341.observer" => config.DClassObserverHealth,
                "dclass.d20384.experimenter" => config.DClassExperimenterHealth,
                "dclass.d11424.lucky" => config.DClassLuckyHealth,
                "dclass.d2179.disaster-survivor" => config.DClassDisasterSurvivorHealth,
                "dclass.d217.infection-carrier" => config.DClassInfectionCarrierHealth,
                _ => candidate.InitialHealth,
            };
        }

        return candidates;
    }

    private IReadOnlyList<RoleVariantDefinition> ConfigureScientistCandidates(IReadOnlyList<RoleVariantDefinition> candidates)
    {
        foreach (RoleVariantDefinition candidate in candidates)
        {
            candidate.Enabled = config.ScientistVariantsEnabled && candidate.VariantId switch
            {
                "doctor.bright" => config.DrBrightEnabled,
                "doctor.clef" => config.DrClefEnabled,
                "doctor.kondraki" => config.DrKondrakiEnabled,
                "doctor.gears" => config.DrGearsEnabled,
                "scientist.iceberg" => config.DrIcebergEnabled,
                "scientist.light" => config.DrLightEnabled,
                "scientist.maynard" => config.DrMaynardEnabled,
                _ => false,
            };
            candidate.InitialHealth = candidate.VariantId switch
            {
                "doctor.bright" => config.DrBrightHealth,
                "doctor.clef" => config.DrClefHealth,
                "doctor.kondraki" => config.DrKondrakiHealth,
                "doctor.gears" => config.DrGearsHealth,
                "scientist.iceberg" => config.DrIcebergHealth,
                "scientist.light" => config.DrLightHealth,
                "scientist.maynard" => config.DrMaynardHealth,
                _ => candidate.InitialHealth,
            };
        }

        return candidates;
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
