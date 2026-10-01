using System.IO;
using System;
using System.Linq;
using EmergencyEvents.Crisis;
using EmergencyEvents.Disorder;
using EmergencyEvents.Director;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using EmergencyEvents.Evaluation;
using PlayerEvents = Exiled.Events.Handlers.Player;
using ServerEvents = Exiled.Events.Handlers.Server;
using WarheadEvents = Exiled.Events.Handlers.Warhead;
using EmergencyEvents.Reinforcement;
using EmergencyEvents.RoundCore;
using EmergencyEvents.Runtime;
using MEC;
using EmergencyEvents.Telemetry;
using EmergencyEvents.O4;
using EmergencyEvents.RoleVariants.Runtime;

namespace EmergencyEvents;

/// <summary>
/// emergency-events 主插件入口。
/// </summary>
public sealed partial class Plugin : Plugin<Config>
{
    private const float OpeningCompositionFallbackDelaySeconds = 0.1f;
    private RoundCoreManager? roundCoreManager;
    private ReinforcementManager? reinforcementManager;
    private DlrcEvaluatorService? dlrcEvaluatorService;
    private CrisisManager? crisisManager;
    private FacilityDisorderRuntimeManager? facilityDisorderManager;
    private EventDirectorRuntimeManager? eventDirectorManager;
    private O4PanelRuntimeService? o4PanelService;
    private SharedPlayerHudService? sharedHudService;
    private RoleVariantRuntimeManager? roleVariantRuntimeManager;
    private BalanceTelemetryService? balanceTelemetryService;
    private PluginRuntimeCoordinator? runtimeCoordinator;
    private readonly CoalescedWorkState populationEvaluationWork = new CoalescedWorkState();
    private CoroutineHandle populationEvaluationHandle;
    private bool hasPopulationEvaluationHandle;
    private long populationEvaluationGeneration;
    private readonly IFacilityStateProvider facilityStateProvider = new SnapshotFacilityStateProvider();
    private CoroutineHandle openingCompositionFallbackHandle;
    private bool hasOpeningCompositionFallbackHandle;

    public override string Name => "EmergencyEvents";

    public override string Author => "Qingran";

    public override Version Version => new Version(0, 1, 0);

    public override Version RequiredExiledVersion => new Version(9, 14, 2);

    /// <summary>
    /// 当前已启用的插件实例，供 Remote Admin 命令转发请求。
    /// </summary>
    public static Plugin? Instance { get; private set; }

    /// <summary>
    /// 对后续模块提供当前回合最后一份有效 D-LRC 结果。
    /// </summary>
    public DlrcEvaluationResult? CurrentDlrcResult => dlrcEvaluatorService?.LastResult;

    /// <summary>
    /// 对后续 Module 05 提供当前回合最后一份有效危机评估。
    /// </summary>
    public CrisisAssessment? CurrentCrisisAssessment => crisisManager?.CurrentCrisisAssessment;

    public FacilityDisorderRuntimeManager? FacilityDisorder => facilityDisorderManager;

    public EventDirectorRuntimeManager? EventDirector => eventDirectorManager;

    public O4PanelRuntimeService? O4Panel => o4PanelService;

    public RoleVariantRuntimeManager? RoleVariants => roleVariantRuntimeManager;

    public SharedPlayerHudService? SharedHud => sharedHudService;

    public BalanceTelemetryService? BalanceTelemetry => balanceTelemetryService;

    public PluginRuntimeCoordinator? Runtime => runtimeCoordinator;

    public RoundCoreManager? RoundCore => roundCoreManager;

    /// <summary>
    /// 由 Remote Admin 请求一次立即 D-LRC 评估，不干预周期调度。
    /// </summary>
    public bool TryEvaluateDlrcImmediately(out DlrcEvaluationResult? result, out string response)
    {
        if (dlrcEvaluatorService is null)
        {
            result = null;
            response = "D-LRC 服务尚未启用。";
            return false;
        }

        return dlrcEvaluatorService.TryEvaluateImmediately(out result, out response);
    }

    /// <summary>
    /// 返回最近一次 D-LRC 评估的只读状态报告，不触发重新评估。
    /// </summary>
    public bool TryGetDlrcState(out string response)
    {
        if (dlrcEvaluatorService?.LastSnapshot is not RoundSnapshot snapshot
            || dlrcEvaluatorService.LastResult is not DlrcEvaluationResult result)
        {
            response = "D-LRC 尚未完成首次评估，当前没有可查询状态。";
            return false;
        }

        response = RemoteAdminCommands.DlrcStateReportFormatter.Format(
            snapshot,
            result,
            crisisManager?.CurrentCrisisAssessment);
        return true;
    }

    public override void OnEnabled()
    {
        Instance = this;
        runtimeCoordinator = new PluginRuntimeCoordinator(
            Config.EmergencyEventsEnabled,
            Config.MinimumPlayers);
        sharedHudService = new SharedPlayerHudService();
        sharedHudService.Start();
        roleVariantRuntimeManager = new RoleVariantRuntimeManager(
            Config.RoleVariants,
            sharedHudService,
            () => IsEmergencyEventsActiveForRound());
        roundCoreManager = new RoundCoreManager(Config, roleVariantRuntimeManager);
        reinforcementManager = new ReinforcementManager(Config, SnapshotCollector.CaptureScpCombatEquivalent);
        dlrcEvaluatorService = new DlrcEvaluatorService(Config);
        if (Config.CrisisSystemEnabled)
        {
            crisisManager = new CrisisManager(BuildCrisisOptions(), Config.CrisisWarEnabled);
            crisisManager.CrisisAssessmentUpdated += OnCrisisAssessmentUpdated;
            crisisManager.CrisisChanged += OnCrisisChanged;
        }
        facilityDisorderManager = new FacilityDisorderRuntimeManager(Config.FacilityDisorder);
        o4PanelService = new O4PanelRuntimeService(Config.O4Panel, hudService: sharedHudService);
        eventDirectorManager = new EventDirectorRuntimeManager(
            new EventDirector(Array.Empty<EventDefinition>(), Config.EventDirector, o4Selector: o4PanelService),
            Config.MinimumPlayers);
        balanceTelemetryService = new BalanceTelemetryService(Config.BalanceTelemetry, Path.Combine(Paths.Plugins, "EmergencyEvents", "telemetry"));
        reinforcementManager.MajorWaveCompleted += OnMajorWaveCompleted;
        reinforcementManager.MajorWaveSurvivalObserved += OnMajorWaveSurvivalObserved;
        dlrcEvaluatorService.EvaluationCompleted += OnDlrcEvaluationCompleted;

        ServerEvents.WaitingForPlayers += OnWaitingForPlayers;
        ServerEvents.RestartingRound += OnRestartingRound;
        ServerEvents.RoundStarted += OnRoundStarted;
        ServerEvents.AllPlayersSpawned += OnAllPlayersSpawned;
        ServerEvents.SelectingRespawnTeam += OnSelectingRespawnTeam;
        ServerEvents.RespawningTeam += OnRespawningTeam;
        ServerEvents.RespawnedTeam += OnRespawnedTeam;
        ServerEvents.RoundEnded += OnRoundEnded;
        PlayerEvents.Joined += OnPlayerJoined;
        PlayerEvents.Left += OnPlayerLeft;
        PlayerEvents.Died += OnPlayerDied;
        PlayerEvents.ChangingRole += OnChangingRole;
        PlayerEvents.Hurting += OnPlayerHurting;
        PlayerEvents.Hurt += OnPlayerHurt;
        PlayerEvents.Shooting += OnPlayerShooting;
        PlayerEvents.InteractingDoor += OnPlayerInteractingDoor;
        PlayerEvents.UsingItem += OnPlayerUsingItem;
        PlayerEvents.ThrownProjectile += OnPlayerThrownProjectile;
        PlayerEvents.ReceivingEffect += OnPlayerReceivingEffect;
        WarheadEvents.Stopping += OnWarheadStopping;
        WarheadEvents.Detonated += OnWarheadDetonated;

        base.OnEnabled();
        Log.Info("[EmergencyEvents] Plugin enabled; Round Core handlers registered.");
    }

    public override void OnDisabled()
    {
        CancelOpeningCompositionFallback();
        ServerEvents.WaitingForPlayers -= OnWaitingForPlayers;
        ServerEvents.RestartingRound -= OnRestartingRound;
        ServerEvents.RoundStarted -= OnRoundStarted;
        ServerEvents.AllPlayersSpawned -= OnAllPlayersSpawned;
        ServerEvents.SelectingRespawnTeam -= OnSelectingRespawnTeam;
        ServerEvents.RespawningTeam -= OnRespawningTeam;
        ServerEvents.RespawnedTeam -= OnRespawnedTeam;
        ServerEvents.RoundEnded -= OnRoundEnded;
        PlayerEvents.Joined -= OnPlayerJoined;
        PlayerEvents.Left -= OnPlayerLeft;
        PlayerEvents.Died -= OnPlayerDied;
        PlayerEvents.ChangingRole -= OnChangingRole;
        PlayerEvents.Hurting -= OnPlayerHurting;
        PlayerEvents.Hurt -= OnPlayerHurt;
        PlayerEvents.Shooting -= OnPlayerShooting;
        PlayerEvents.InteractingDoor -= OnPlayerInteractingDoor;
        PlayerEvents.UsingItem -= OnPlayerUsingItem;
        PlayerEvents.ThrownProjectile -= OnPlayerThrownProjectile;
        PlayerEvents.ReceivingEffect -= OnPlayerReceivingEffect;
        WarheadEvents.Stopping -= OnWarheadStopping;
        WarheadEvents.Detonated -= OnWarheadDetonated;

        StopPopulationEvaluation();
        dlrcEvaluatorService?.CleanupRound("OnDisabled");
        CompleteBalanceTelemetryRound();
        facilityDisorderManager?.CleanupRound();
        o4PanelService?.CleanupRound("OnDisabled");
        eventDirectorManager?.CleanupRound();
        if (dlrcEvaluatorService is not null)
        {
            dlrcEvaluatorService.EvaluationCompleted -= OnDlrcEvaluationCompleted;
        }
        dlrcEvaluatorService = null;
        if (crisisManager is not null)
        {
            crisisManager.CrisisAssessmentUpdated -= OnCrisisAssessmentUpdated;
            crisisManager.CrisisChanged -= OnCrisisChanged;
            crisisManager.CleanupRound();
        }
        crisisManager = null;
        if (reinforcementManager is not null)
        {
            reinforcementManager.MajorWaveCompleted -= OnMajorWaveCompleted;
            reinforcementManager.MajorWaveSurvivalObserved -= OnMajorWaveSurvivalObserved;
        }
        reinforcementManager?.Dispose();
        reinforcementManager = null;
        roundCoreManager?.CleanupRound();
        roundCoreManager = null;
        sharedHudService?.Stop();
        sharedHudService = null;
        roleVariantRuntimeManager = null;
        eventDirectorManager = null;
        o4PanelService = null;
        balanceTelemetryService = null;
        runtimeCoordinator = null;
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }

        Log.Info("[EmergencyEvents] Plugin disabled; Round Core handlers unregistered.");
        base.OnDisabled();
    }

    private void OnWaitingForPlayers()
    {
        StopPopulationEvaluation();
        CancelOpeningCompositionFallback();
        CompleteBalanceTelemetryRound();
        dlrcEvaluatorService?.ResetForWaitingForPlayers();
        facilityDisorderManager?.CleanupRound();
        o4PanelService?.CleanupRound("WaitingForPlayers");
        eventDirectorManager?.CleanupRound();
        crisisManager?.CleanupRound();
        reinforcementManager?.ResetForWaitingForPlayers();
        roundCoreManager?.ResetForWaitingForPlayers();
        runtimeCoordinator?.EnterWaitingForPlayers();
    }

    private void OnRestartingRound()
    {
        StopPopulationEvaluation();
        CancelOpeningCompositionFallback();
        CompleteBalanceTelemetryRound();
        RoundRestartResetter.Reset(
            reason => dlrcEvaluatorService?.CleanupRound(reason),
            () => reinforcementManager?.CleanupRound(),
            () => roundCoreManager?.CleanupRound());
        facilityDisorderManager?.CleanupRound();
        o4PanelService?.CleanupRound("Restart");
        eventDirectorManager?.CleanupRound();
        crisisManager?.CleanupRound();
        runtimeCoordinator?.EndRound();
    }

    private void OnRoundStarted()
    {
        StopPopulationEvaluation();
        int openingPopulation = roundCoreManager?.GetCurrentOpeningPopulation() ?? 0;
        runtimeCoordinator?.BeginRound(openingPopulation);
        if (!IsEmergencyEventsActiveForRound())
        {
            LogActivationDecision(openingPopulation, "InsufficientPopulationOrDisabled");
            return;
        }

        roundCoreManager?.CaptureRoundStart();
        long roundId = roundCoreManager?.State?.RoundId ?? 0;
        crisisManager?.StartRound(roundId);
        reinforcementManager?.StartRound(
            roundId,
            roundCoreManager?.State?.Resolution.Tier ?? PopulationTier.E);
        dlrcEvaluatorService?.StartRound(roundCoreManager?.State, reinforcementManager);
        facilityDisorderManager?.StartRound(DateTime.UtcNow, openingPopulation, roundId);
        balanceTelemetryService?.StartRound(roundId, DateTime.UtcNow, openingPopulation);
        o4PanelService?.StartRound(roundId, dlrcEvaluatorService?.NextScheduledEvaluationAt);
        eventDirectorManager?.StartRound(
            roundId,
            roundCoreManager?.State?.Resolution.Tier ?? PopulationTier.E);
        ScheduleOpeningCompositionFallback(roundId);
    }

    private void OnAllPlayersSpawned()
    {
        StopPopulationEvaluation();
        EvaluateCurrentPopulation();
        if (!IsEmergencyEventsActiveForRound())
        {
            return;
        }

        if (roundCoreManager?.State is null)
        {
            roundCoreManager?.CaptureRoundStart();
        }

        ApplyOpeningCompositionForRound(
            roundCoreManager?.State?.RoundId ?? 0L,
            "AllPlayersSpawned");
    }

    private void OnRoundEnded(RoundEndedEventArgs _)
    {
        StopPopulationEvaluation();
        CancelOpeningCompositionFallback();
        CompleteBalanceTelemetryRound();
        dlrcEvaluatorService?.CleanupRound("RoundEnded");
        facilityDisorderManager?.CleanupRound();
        o4PanelService?.CleanupRound("RoundEnded");
        eventDirectorManager?.CleanupRound();
        crisisManager?.CleanupRound();
        reinforcementManager?.CleanupRound();
        roundCoreManager?.CleanupRound();
        runtimeCoordinator?.EndRound();
    }

    private void OnPlayerJoined(JoinedEventArgs ev)
    {
        roleVariantRuntimeManager?.HandlePlayerJoined(ev.Player.Id);
        SchedulePopulationEvaluation();
        facilityDisorderManager?.HandlePlayerJoined();
    }

    private void OnPlayerLeft(LeftEventArgs _)
    {
        roleVariantRuntimeManager?.HandlePlayerLeft(_.Player.Id);
        SchedulePopulationEvaluation();
        facilityDisorderManager?.HandlePlayerLeft();
    }

    private void OnPlayerDied(DiedEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleDied(ev);
        roundCoreManager?.HandlePlayerDied(ev.Player);
        dlrcEvaluatorService?.HandlePlayerDied(ev.Player.Id, ev.TargetOldRole);
        facilityDisorderManager?.HandlePlayerDied(ev);
    }

    private void OnChangingRole(ChangingRoleEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleChangingRole(ev);
        facilityDisorderManager?.HandleChangingRole(ev);
    }

    private void OnPlayerHurting(HurtingEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleHurting(ev);
    }

    private void OnPlayerHurt(HurtEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleHurt(ev);
    }

    private void OnPlayerShooting(ShootingEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleShooting(ev);
    }

    private void OnPlayerInteractingDoor(InteractingDoorEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleInteractingDoor(ev);
    }

    private void OnPlayerUsingItem(UsingItemEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleUsingItem(ev);
    }

    private void OnPlayerThrownProjectile(ThrownProjectileEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleThrownProjectile(ev);
    }

    private void OnPlayerReceivingEffect(ReceivingEffectEventArgs ev)
    {
        roleVariantRuntimeManager?.HandleReceivingEffect(ev);
    }

    private void OnWarheadStopping(Exiled.Events.EventArgs.Warhead.StoppingEventArgs ev)
    {
        dlrcEvaluatorService?.HandleWarheadStopping(ev.IsAllowed);
    }

    private void OnWarheadDetonated()
    {
        dlrcEvaluatorService?.HandleWarheadDetonated(DateTime.UtcNow);
    }

    private void OnSelectingRespawnTeam(SelectingRespawnTeamEventArgs ev)
    {
        reinforcementManager?.HandleSelectingRespawnTeam(ev);
    }

    private void OnRespawningTeam(RespawningTeamEventArgs ev)
    {
        reinforcementManager?.HandleRespawningTeam(ev);
    }

    private void OnRespawnedTeam(RespawnedTeamEventArgs ev)
    {
        reinforcementManager?.HandleRespawnedTeam(ev);
        facilityDisorderManager?.HandleRespawnedTeam(ev);
    }

    private void OnMajorWaveCompleted(MajorWaveCompletedEvent ev)
    {
        dlrcEvaluatorService?.HandleMajorWaveCompleted(ev);
        MajorWaveRecord? record = reinforcementManager?.GetMajorWaveRecords().FirstOrDefault(item => item.WaveId == ev.WaveId);
        if (record is not null)
        {
            balanceTelemetryService?.RecordWave(ev.RoundId, record);
        }
    }

    private void OnMajorWaveSurvivalObserved(MajorWaveRecord record)
    {
        if (reinforcementManager?.State?.RoundId is long currentRoundId)
        {
            balanceTelemetryService?.RecordWaveMaturity(currentRoundId, record);
        }
    }

    private bool IsEmergencyEventsActiveForRound()
    {
        return runtimeCoordinator?.IsEmergencyEventsActiveForRound == true;
    }

    private void SchedulePopulationEvaluation()
    {
        if (runtimeCoordinator?.IsEmergencyEventsActiveForRound != true
            || !populationEvaluationWork.Request())
        {
            return;
        }

        long scheduledGeneration = ++populationEvaluationGeneration;
        try
        {
            hasPopulationEvaluationHandle = true;
            populationEvaluationHandle = Timing.CallDelayed(
                0.1f,
                () => RunPopulationEvaluation(scheduledGeneration));
        }
        catch (Exception exception)
        {
            hasPopulationEvaluationHandle = false;
            populationEvaluationHandle = default(CoroutineHandle);
            populationEvaluationWork.Clear();
            Log.Warn($"[EmergencyEvents][Activation] PopulationEvaluationScheduleFailed; Reason={exception.GetType().Name}");
        }
    }

    private void RunPopulationEvaluation(long scheduledGeneration)
    {
        if (scheduledGeneration != populationEvaluationGeneration)
        {
            return;
        }

        hasPopulationEvaluationHandle = false;
        populationEvaluationHandle = default(CoroutineHandle);
        if (populationEvaluationWork.TryTake(out _))
        {
            EvaluateCurrentPopulation();
        }
    }

    private void StopPopulationEvaluation()
    {
        populationEvaluationGeneration++;
        populationEvaluationWork.Clear();
        if (!hasPopulationEvaluationHandle)
        {
            populationEvaluationHandle = default(CoroutineHandle);
            return;
        }

        try
        {
            Timing.KillCoroutines(populationEvaluationHandle);
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][Activation] PopulationEvaluationCancelFailed; Reason={exception.GetType().Name}");
        }
        finally
        {
            hasPopulationEvaluationHandle = false;
            populationEvaluationHandle = default(CoroutineHandle);
        }
    }

    private void EvaluateCurrentPopulation()
    {
        if (runtimeCoordinator?.ObservePopulation(GetCurrentOnlinePopulation()) != true)
        {
            return;
        }

        SuspendEmergencyEventsForRound("InsufficientPopulation");
    }

    private void SuspendEmergencyEventsForRound(string reason)
    {
        CancelOpeningCompositionFallback();
        roundCoreManager?.CleanupM07ForRuntimeSuspend(reason);
        reinforcementManager?.SuspendRound(reason);
        dlrcEvaluatorService?.SuspendRound(reason);
        facilityDisorderManager?.ObservePopulation(runtimeCoordinator?.CurrentPopulation ?? 0);
        eventDirectorManager?.SuspendForRound(reason);
        o4PanelService?.SuspendForRound(reason);
        Log.Info(
            $"[EmergencyEvents][Activation] RuntimeState={runtimeCoordinator?.State}; CurrentPlayers={runtimeCoordinator?.CurrentPopulation ?? 0}; MinimumPlayers={runtimeCoordinator?.MinimumPlayers ?? 0}; Decision={runtimeCoordinator?.State}; Reason={reason}");
    }

    private void ScheduleOpeningCompositionFallback(long currentRoundId)
    {
        CancelOpeningCompositionFallback();
        if (currentRoundId <= 0L)
        {
            return;
        }

        hasOpeningCompositionFallbackHandle = true;
        openingCompositionFallbackHandle = Timing.CallDelayed(
            OpeningCompositionFallbackDelaySeconds,
            () =>
            {
                hasOpeningCompositionFallbackHandle = false;
                ApplyOpeningCompositionForRound(currentRoundId, "RoundStartedFallback");
            });
        Log.Info($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={currentRoundId}][OpeningCompositionFallbackScheduled] DelaySeconds={OpeningCompositionFallbackDelaySeconds:0.0}");
    }

    private void ApplyOpeningCompositionForRound(long expectedRoundId, string source)
    {
        if (!IsEmergencyEventsActiveForRound()
            || roundCoreManager?.State?.RoundId != expectedRoundId)
        {
            Log.Info($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={expectedRoundId}][OpeningCompositionSkipped] Source={source}; Reason=InactiveOrStaleRound");
            return;
        }

        CancelOpeningCompositionFallback();
        roundCoreManager?.ApplyOpeningComposition();
        facilityDisorderManager?.ScheduleOpeningForceBaseline();
        Log.Info($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][RoundId={expectedRoundId}][OpeningCompositionDispatch] Source={source}");
    }

    private void CancelOpeningCompositionFallback()
    {
        if (!hasOpeningCompositionFallbackHandle)
        {
            return;
        }

        try
        {
            Timing.KillCoroutines(openingCompositionFallbackHandle);
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][RoundCore][{DateTime.UtcNow:O}][OpeningCompositionFallbackCancelFailed] Reason={exception.GetType().Name}");
        }

        hasOpeningCompositionFallbackHandle = false;
    }

    private void DisableEmergencyEventsForCurrentRound()
    {
        StopPopulationEvaluation();
        CompleteBalanceTelemetryRound();
        dlrcEvaluatorService?.CleanupRound("AdminDisabled");
        eventDirectorManager?.CleanupRound();
        o4PanelService?.CleanupRound("AdminDisabled");
        crisisManager?.CleanupRound();
        facilityDisorderManager?.DisableForRound();
        reinforcementManager?.CleanupRound();
        roundCoreManager?.CleanupRound();
        Log.Info("[EmergencyEvents][Activation] Current round state cleared; subsequent gameplay uses vanilla handlers.");
    }

    private void LogActivationDecision(int currentPlayers, string reason)
    {
        Log.Info(
            $"[EmergencyEvents][Activation] CurrentPlayers={currentPlayers}; MinimumPlayers={runtimeCoordinator?.MinimumPlayers ?? 0}; RuntimeState={runtimeCoordinator?.State}; Decision=VANILLA_ROUND; EmergencyEventsActive=false; Reason={reason}");
    }

    private static int GetCurrentOnlinePopulation()
    {
        return Player.Enumerable.Count(player => player.IsConnected);
    }

    private static DirectorPersonnelFacts CreateDirectorPersonnelFacts(RoundSnapshot snapshot)
    {
        return new DirectorPersonnelFacts(
            snapshot.FoundationCombatants,
            snapshot.ChaosCombatants,
            snapshot.HostileThirdPartyCombatants,
            snapshot.EligibleSpectators,
            snapshot.OverwatchCount,
            snapshot.CurrentOnlinePlayers);
    }

    private void OnDlrcEvaluationCompleted(DlrcEvaluationCompletedEvent completedEvent)
    {
        CrisisAssessment? assessment = crisisManager?.Evaluate(completedEvent);
        facilityDisorderManager?.HandleEvaluation(completedEvent, assessment);
        o4PanelService?.UpdateEvaluation(
            completedEvent,
            assessment,
            facilityDisorderManager?.State.DisorderBand ?? FacilityDisorderBand.LOW,
            dlrcEvaluatorService?.NextScheduledEvaluationAt);
        if (assessment is not null)
        {
            balanceTelemetryService?.RecordCrisis(assessment);
        }

        balanceTelemetryService?.RecordEvaluation(
            completedEvent,
            assessment,
            facilityDisorderManager?.State.CurrentFacilityDisorder ?? 0d,
            facilityDisorderManager?.State.DisorderBand ?? FacilityDisorderBand.LOW,
            completedEvent.Snapshot.WarheadDetonated ? "DESTROYED" : "PROVISIONAL_NORMAL");
        FacilityDisorderSettlement? settlement = facilityDisorderManager?.State.LastSettlement;
        if (completedEvent.Trigger == DlrcEvaluationTrigger.PERIODIC
            && settlement is not null
            && settlement.WindowEnd == completedEvent.Snapshot.Timestamp)
        {
            balanceTelemetryService?.RecordSettlement(
                settlement,
                completedEvent.Snapshot.RoundId,
                completedEvent.Snapshot.Timestamp,
                assessment is null ? null : string.Join(",", assessment.ActiveTags));
        }
        eventDirectorManager?.HandleEvaluation(
            completedEvent,
            assessment,
            facilityDisorderManager?.State,
            reinforcementManager?.GetMajorWaveRecords() ?? Array.Empty<MajorWaveRecord>(),
            CreateDirectorPersonnelFacts(completedEvent.Snapshot),
            facilityStateProvider.GetState(completedEvent.Snapshot),
            hasO4Selector: o4PanelService?.IsAvailable == true);
    }

    private void OnCrisisAssessmentUpdated(CrisisAssessment assessment)
    {
        Log.Debug($"[EmergencyEvents]{CrisisLogFormatter.FormatDetailed(assessment)}");
    }

    private void OnCrisisChanged(CrisisAssessment? previous, CrisisAssessment current)
    {
        Log.Info($"[EmergencyEvents]{CrisisLogFormatter.FormatChange(previous, current)}");
    }

    private void CompleteBalanceTelemetryRound()
    {
        if (balanceTelemetryService is null || facilityDisorderManager?.State.RoundId is not long currentRoundId || currentRoundId == 0L)
        {
            return;
        }

        balanceTelemetryService.CompleteRound(
            currentRoundId,
            DateTime.UtcNow,
            roundCoreManager?.State?.Resolution.Tier.ToString(),
            roundCoreManager?.State?.StartPopulation ?? 0);
    }

    private CrisisOptions BuildCrisisOptions()
    {
        return new CrisisOptions(
            Config.CrisisBioThresholdsE,
            Config.CrisisBioThresholdsD,
            Config.CrisisBioThresholdsC,
            Config.CrisisBioThresholdsB,
            Config.CrisisBioThresholdsA,
            Config.CrisisSecurityThresholdsE,
            Config.CrisisSecurityThresholdsD,
            Config.CrisisSecurityThresholdsC,
            Config.CrisisSecurityThresholdsB,
            Config.CrisisSecurityThresholdsA,
            Config.CrisisContainmentCheckpointSeconds,
            Config.CrisisContainmentEquivalentReduction,
            Config.CrisisEndActivationSeconds);
    }
}
