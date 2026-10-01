using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Allocation;

/// <summary>
/// Immutable opening slots published by M01 to M07. RoundId and player IDs are
/// copied from the existing RoundCoreState; M07 does not mint another round ID.
/// </summary>
public sealed class OpeningRoleAllocationContract
{
    public OpeningRoleAllocationContract(
        long roundId,
        IEnumerable<int> lockedPlayerIds,
        int scpSlots,
        int securityOpeningPoolSlots,
        int classDSlots,
        int scientistSlots,
        int openingPopulation,
        string populationTier)
    {
        if (lockedPlayerIds is null)
        {
            throw new ArgumentNullException(nameof(lockedPlayerIds));
        }

        if (scpSlots < 0 || securityOpeningPoolSlots < 0 || classDSlots < 0 || scientistSlots < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scpSlots), "Opening role slot counts cannot be negative.");
        }

        RoundId = roundId;
        LockedPlayerIds = lockedPlayerIds.Distinct().ToArray();
        ScpSlots = scpSlots;
        SecurityOpeningPoolSlots = securityOpeningPoolSlots;
        ClassDSlots = classDSlots;
        ScientistSlots = scientistSlots;
        OpeningPopulation = openingPopulation;
        PopulationTier = populationTier ?? string.Empty;
    }

    public long RoundId { get; }

    public IReadOnlyList<int> LockedPlayerIds { get; }

    public int ScpSlots { get; }

    public int SecurityOpeningPoolSlots { get; }

    public int ClassDSlots { get; }

    public int ScientistSlots { get; }

    public int OpeningPopulation { get; }

    public string PopulationTier { get; }
}

public enum OpeningRoleAssignmentKind
{
    Scp,
    FacilityGuard,
    ChaosInfiltrator,
    ClassD,
    Scientist,
}

public sealed class OpeningRoleAssignment
{
    public OpeningRoleAssignment(int playerId, string baseRoleId, OpeningRoleAssignmentKind kind, string? variantId = null)
    {
        PlayerId = playerId;
        BaseRoleId = baseRoleId ?? string.Empty;
        Kind = kind;
        VariantId = variantId;
    }

    public int PlayerId { get; }

    public string BaseRoleId { get; }

    public OpeningRoleAssignmentKind Kind { get; }

    public string? VariantId { get; }
}

public sealed class OpeningRoleAllocationResult
{
    public OpeningRoleAllocationResult(
        long roundId,
        IEnumerable<OpeningRoleAssignment> assignments,
        IEnumerable<string> selectedScpVariantIds,
        IEnumerable<int> remainingPlayerIds,
        int facilityGuardCount,
        int chaosInfiltratorCount,
        string? securityFallbackReason,
        bool foundationUsesElevatorA,
        bool isEnabled = true,
        IEnumerable<string>? candidateScpVariantIds = null,
        IEnumerable<string>? selectedDClassVariantIds = null,
        IEnumerable<string>? selectedScientistVariantIds = null,
        IEnumerable<string>? candidateDClassVariantIds = null,
        IEnumerable<string>? candidateScientistVariantIds = null,
        IEnumerable<string>? humanFallbackReasons = null,
        bool maynardEligible = false)
    {
        RoundId = roundId;
        Assignments = assignments.ToArray();
        SelectedScpVariantIds = selectedScpVariantIds.ToArray();
        RemainingPlayerIds = remainingPlayerIds.ToArray();
        FacilityGuardCount = facilityGuardCount;
        ChaosInfiltratorCount = chaosInfiltratorCount;
        SecurityFallbackReason = securityFallbackReason;
        FoundationUsesElevatorA = foundationUsesElevatorA;
        IsEnabled = isEnabled;
        CandidateScpVariantIds = candidateScpVariantIds?.ToArray() ?? Array.Empty<string>();
        SelectedDClassVariantIds = selectedDClassVariantIds?.ToArray() ?? Array.Empty<string>();
        SelectedScientistVariantIds = selectedScientistVariantIds?.ToArray() ?? Array.Empty<string>();
        CandidateDClassVariantIds = candidateDClassVariantIds?.ToArray() ?? Array.Empty<string>();
        CandidateScientistVariantIds = candidateScientistVariantIds?.ToArray() ?? Array.Empty<string>();
        HumanFallbackReasons = humanFallbackReasons?.Distinct(StringComparer.Ordinal).ToArray() ?? Array.Empty<string>();
        MaynardEligible = maynardEligible;
    }

    public long RoundId { get; }

    public IReadOnlyList<OpeningRoleAssignment> Assignments { get; }

    public IReadOnlyList<string> SelectedScpVariantIds { get; }

    public IReadOnlyList<int> RemainingPlayerIds { get; }

    public int FacilityGuardCount { get; }

    public int ChaosInfiltratorCount { get; }

    public string? SecurityFallbackReason { get; }

    public bool FoundationUsesElevatorA { get; }

    public bool IsEnabled { get; }

    public IReadOnlyList<string> CandidateScpVariantIds { get; }

    public IReadOnlyList<string> SelectedDClassVariantIds { get; }

    public IReadOnlyList<string> SelectedScientistVariantIds { get; }

    public IReadOnlyList<string> CandidateDClassVariantIds { get; }

    public IReadOnlyList<string> CandidateScientistVariantIds { get; }

    public IReadOnlyList<string> HumanFallbackReasons { get; }

    public bool MaynardEligible { get; }
}
