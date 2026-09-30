using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>
/// Resolves the M01 opening slot contract into concrete opening roles.
/// Mid-round role changes and reinforcement never enter this allocator.
/// </summary>
public sealed class OpeningRoleAllocator
{
    private readonly IReadOnlyList<RoleVariantDefinition> scpCandidates;
    private readonly IRandomSource random;

    public OpeningRoleAllocator(IReadOnlyList<RoleVariantDefinition> scpCandidates, IRandomSource random)
    {
        this.scpCandidates = scpCandidates ?? throw new ArgumentNullException(nameof(scpCandidates));
        this.random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public OpeningRoleAllocationResult Allocate(OpeningRoleAllocationContract contract)
    {
        if (contract is null)
        {
            throw new ArgumentNullException(nameof(contract));
        }

        int totalSlots = contract.ScpSlots + contract.SecurityOpeningPoolSlots + contract.ClassDSlots + contract.ScientistSlots;
        if (contract.LockedPlayerIds.Count < totalSlots)
        {
            throw new InvalidOperationException($"Locked roster has {contract.LockedPlayerIds.Count} players for {totalSlots} opening slots.");
        }

        List<int> playerIds = contract.LockedPlayerIds.ToList();
        Shuffle(playerIds);
        RoleVariantSelectionContext selectionContext = new RoleVariantSelectionContext(
            contract.RoundId,
            contract.OpeningPopulation,
            contract.PopulationTier);
        IReadOnlyList<RoleVariantDefinition> selectedScps = ScpRosterAllocator.AllocateWithPool(
            contract.ScpSlots,
            scpCandidates,
            random,
            selectionContext,
            out IReadOnlyList<RoleVariantDefinition> candidatePool);
        if (selectedScps.Count != contract.ScpSlots)
        {
            throw new InvalidOperationException($"SCP roster has {selectedScps.Count} eligible definitions for {contract.ScpSlots} slots.");
        }

        SecurityOpeningAllocation security = OpeningSecurityAllocator.Allocate(contract.SecurityOpeningPoolSlots);
        bool foundationUsesElevatorA = random.NextUnit() < 0.5d;
        List<OpeningRoleAssignment> assignments = new List<OpeningRoleAssignment>(totalSlots);
        int playerIndex = 0;

        foreach (RoleVariantDefinition scp in selectedScps)
        {
            string? runtimeVariantId = scp.InitialHealth.HasValue || scp.PassiveAbilities.Count > 0 || scp.ActiveAbilities.Count > 0
                ? scp.VariantId
                : null;
            assignments.Add(new OpeningRoleAssignment(playerIds[playerIndex++], scp.BaseRoleId, OpeningRoleAssignmentKind.Scp, runtimeVariantId));
        }

        for (int index = 0; index < security.FacilityGuardCount; index++)
        {
            assignments.Add(new OpeningRoleAssignment(playerIds[playerIndex++], "FacilityGuard", OpeningRoleAssignmentKind.FacilityGuard));
        }

        for (int index = 0; index < security.ChaosInfiltratorCount; index++)
        {
            assignments.Add(new OpeningRoleAssignment(playerIds[playerIndex++], "ChaosConscript", OpeningRoleAssignmentKind.ChaosInfiltrator, "chaos.infiltrator"));
        }

        return new OpeningRoleAllocationResult(
            contract.RoundId,
            assignments,
            selectedScps.Select(definition => definition.VariantId),
            playerIds.Skip(playerIndex),
            security.FacilityGuardCount,
            security.ChaosInfiltratorCount,
            security.FallbackReason,
            foundationUsesElevatorA,
            isEnabled: true,
            candidateScpVariantIds: candidatePool.Select(definition => definition.VariantId));
    }

    private void Shuffle(IList<int> values)
    {
        for (int index = values.Count - 1; index > 0; index--)
        {
            double value = random.NextUnit();
            int swapIndex = Math.Min(index, Math.Max(0, (int)(value * (index + 1))));
            (values[index], values[swapIndex]) = (values[swapIndex], values[index]);
        }
    }
}
