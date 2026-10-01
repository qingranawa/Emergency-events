using System;
using System.Linq;
using CommandSystem;
using EmergencyEvents.RoleVariants.Allocation;
using EmergencyEvents.RoleVariants.Runtime;
using EmergencyEvents.RoundCore;
using EmergencyEvents.RoleVariants.WorldEffects;

namespace EmergencyEvents.RuntimeHarness;

/// <summary>Read-only probe for the production M07 coordinator state in an isolated server.</summary>
[CommandHandler(typeof(GameConsoleCommandHandler))]
public sealed class M07RuntimeHarnessCommand : ICommand
{
    public string Command => "m07_runtime_probe";

    public string[] Aliases => new[] { "m07_phase2_probe", "m07_phase3_probe" };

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
        string[] diagnostics = manager.GetDiagnostics().ToArray();
        string players = string.Join("\n", diagnostics);
        string augmentations = string.Join("\n", diagnostics.Where(line => line.Contains("Augmentation=") || line.Contains("Scp049SuccessionGeneration=")));
        IWorldEffectService? worldEffectService = plugin.WorldEffects;
        string worldEffects = worldEffectService is null
            ? "UNAVAILABLE"
            : string.Join("\n", worldEffectService.GetAllEffects().Select(effect =>
                $"Effect={effect.EffectId};InstanceId={effect.InstanceId};Room={effect.Scope.ScopeId};Owner={effect.OwnerPlayerId?.ToString() ?? "NONE"};Tags={effect.Tags};Remaining={(effect.ExpiresAt.HasValue ? Math.Max(0d, effect.ExpiresAt.Value - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d).ToString("0.#") : "INF")}"));
        response = $"PASS M07_RUNTIME_PROBE\nACTIVE={manager.IsActive};RoundId={manager.CurrentRoundId};VariantCount={manager.ActiveVariantCount}\nSCP_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateScpVariantIds))}\nSCP_ROSTER={roster}\nSECURITY_SPLIT=Guard:{allocation?.FacilityGuardCount.ToString() ?? "NONE"};ChaosInfiltrator:{allocation?.ChaosInfiltratorCount.ToString() ?? "NONE"};Fallback:{allocation?.SecurityFallbackReason ?? "NONE"};ElevatorAForGuard:{allocation?.FoundationUsesElevatorA.ToString() ?? "NONE"}\nDCLASS_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateDClassVariantIds))}\nDCLASS_ALLOCATION={dClass}\nSCIENTIST_CANDIDATES={(allocation is null ? "NONE" : string.Join(",", allocation.CandidateScientistVariantIds))}\nSCIENTIST_ALLOCATION={scientist}\nFOUR_HORSEMEN={horseman};MAYNARD_ELIGIBLE={allocation?.MaynardEligible.ToString() ?? "NONE"}\nSCP_AUGMENTATIONS={(string.IsNullOrEmpty(augmentations) ? "NONE" : augmentations)}\nWORLD_EFFECTS_COUNT={worldEffectService?.ActiveEffectCount.ToString() ?? "NONE"}\nWORLD_EFFECTS={(string.IsNullOrEmpty(worldEffects) ? "NONE" : worldEffects)}\nPLAYER_VARIANTS={(string.IsNullOrEmpty(players) ? "NONE" : players)}";
        return true;
    }
}
