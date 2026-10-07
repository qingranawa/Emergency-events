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

/// <summary>Opt-in read-only validation, present only while the isolated harness is installed.</summary>
[CommandHandler(typeof(GameConsoleCommandHandler))]
public sealed class M07ValidationHarnessCommand : ICommand
{
    public string Command=>"m07_validation_probe";
    public string[] Aliases=>Array.Empty<string>();
    public string Description=>"Read-only M07 smoke observations: [targetPlayerId] [poisonSourceId].";
    public bool Execute(ArraySegment<string> arguments,ICommandSender sender,out string response)
    {
        int? playerId=null,sourceId=null;
        if(arguments.Count>2 || (arguments.Count>0 && !int.TryParse(arguments.ElementAt(0),out _)) || (arguments.Count>1 && !int.TryParse(arguments.ElementAt(1),out _)))
        { response="Usage: m07_validation_probe [targetPlayerId] [poisonSourceId]"; return false; }
        if(arguments.Count>0) playerId=int.Parse(arguments.ElementAt(0));
        if(arguments.Count>1) sourceId=int.Parse(arguments.ElementAt(1));
        var plugin=EmergencyEvents.Plugin.Instance;
        if(plugin?.RoleVariants is null) { response="M07Validation=UNAVAILABLE"; return false; }
        var lines=plugin.RoleVariants.GetValidationDiagnostics(playerId,sourceId).ToList();
        if(plugin.Config.RoleVariants.ValidationDiagnosticsEnabled)
        {
            double now=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/1000d;
            if(plugin.WorldEffects is not null) lines.AddRange(plugin.WorldEffects.GetAllEffects().Take(16).Select(e=>$"WorldEffect={e.EffectId};Instance={e.InstanceId};Room={e.Scope.ScopeId};Owner={e.OwnerPlayerId};Remaining={(e.ExpiresAt.HasValue ? Math.Max(0,e.ExpiresAt.Value-now).ToString("0.###") : "INF")}"));
            if(plugin.Reinforcement is not null)
                foreach(var wave in plugin.Reinforcement.GetMajorWaveRecords().Reverse().Take(8))
                {
                    lines.Add($"Wave={wave.WaveId};Side={wave.Faction};Members={wave.MemberIds.Count};ObservedSurvivors={wave.SurvivingCountAtObservation};ObservationComplete={wave.IsSurvivalObservationComplete}");
                    if(playerId.HasValue && wave.MemberIds.Contains(playerId.Value))
                    {
                        var player=Exiled.API.Features.Player.Get(playerId.Value);
                        bool survivor=wave.IsSurvivor(playerId.Value,player?.IsAlive ?? false,player?.Role.Team.ToString() ?? "NONE",player?.Role.Type.ToString());
                        lines.Add($"WaveMember={playerId};Wave={wave.WaveId};Eliminated={wave.IsEliminated(playerId.Value)};CurrentSurvivor={survivor}");
                    }
                }
        }
        response=string.Join("\n",lines);
        return true;
    }
}
