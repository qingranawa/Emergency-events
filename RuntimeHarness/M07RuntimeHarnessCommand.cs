using System;
using System.Linq;
using CommandSystem;
using EmergencyEvents.RoleVariants.Allocation;
using EmergencyEvents.RoleVariants.Runtime;
using EmergencyEvents.RoundCore;

namespace EmergencyEvents.RuntimeHarness;

/// <summary>Read-only probe for the production M07 coordinator state in an isolated server.</summary>
[CommandHandler(typeof(GameConsoleCommandHandler))]
public sealed class M07RuntimeHarnessCommand : ICommand
{
    public string Command => "m07_runtime_probe";

    public string[] Aliases => new[] { "m07_phase2_probe" };

    public string Description => "M07 opening role and ability runtime diagnostic.";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (arguments.Count != 0)
        {
            response = "Usage: m07_runtime_probe";
            return false;
        }

        EmergencyEvents.Plugin? plugin = EmergencyEvents.Plugin.Instance;
        RoleVariantRuntimeManager? manager = plugin?.RoleVariants;
        RoundCoreState? state = plugin?.RoundCore?.State;
        OpeningRoleAllocationResult? allocation = state?.M07OpeningAllocation;
        if (plugin is null || manager is null)
        {
            response = "FAIL M07_RUNTIME_PROBE Plugin or M07 runtime is not loaded.";
            return false;
        }

        string roster = allocation is null ? "NONE" : string.Join(",", allocation.SelectedScpVariantIds);
        string dClass = allocation is null ? "NONE" : string.Join(",", allocation.SelectedDClassVariantIds);
        string scientist = allocation is null ? "NONE" : string.Join(",", allocation.SelectedScientistVariantIds);
        string horseman = allocation?.SelectedScientistVariantIds.FirstOrDefault(id => id.StartsWith("doctor.", StringComparison.Ordinal)) ?? "NONE";
        string players = string.Join("\n", manager.GetDiagnostics());
        response = $"PASS M07_RUNTIME_PROBE\nACTIVE={manager.IsActive};RoundId={manager.CurrentRoundId};VariantCount={manager.ActiveVariantCount}\nSCP_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateScpVariantIds))}\nSCP_ROSTER={roster}\nSECURITY_SPLIT=Guard:{allocation?.FacilityGuardCount.ToString() ?? "NONE"};ChaosInfiltrator:{allocation?.ChaosInfiltratorCount.ToString() ?? "NONE"};Fallback:{allocation?.SecurityFallbackReason ?? "NONE"};ElevatorAForGuard:{allocation?.FoundationUsesElevatorA.ToString() ?? "NONE"}\nDCLASS_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateDClassVariantIds))}\nDCLASS_ALLOCATION={dClass}\nSCIENTIST_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateScientistVariantIds))}\nSCIENTIST_ALLOCATION={scientist}\nFOUR_HORSEMEN={horseman};MAYNARD_ELIGIBLE={allocation?.MaynardEligible.ToString() ?? "NONE"}\nPLAYER_VARIANTS={(string.IsNullOrEmpty(players) ? "NONE" : players)}";
        return true;
    }
}
