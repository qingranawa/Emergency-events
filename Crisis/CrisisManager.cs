using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.Crisis.Detectors;
using EmergencyEvents.Evaluation;

namespace EmergencyEvents.Crisis;

/// <summary>
/// 聚合所有危机判定器的回合服务。
/// </summary>
public sealed class CrisisManager
{
    private const int ProcessedEvaluationCapacity = 512;
    private readonly CrisisState state = new CrisisState();
    private readonly IReadOnlyList<ICrisisDetector> detectors;
    private readonly HashSet<long> processedEvaluationIds = new HashSet<long>();
    private readonly Queue<long> processedEvaluationOrder = new Queue<long>();
    private readonly Dictionary<CrisisTag, long> activeEpisodeIds = new Dictionary<CrisisTag, long>();
    private long nextEpisodeId;
    private long highestProcessedEvaluationId;
    private long roundId;
    private bool isSuspended;

    public CrisisManager(CrisisOptions? options = null, bool warEnabled = true)
    {
        CrisisOptions configuredOptions = options ?? CrisisOptions.Default;
        List<ICrisisDetector> configuredDetectors = new List<ICrisisDetector>
        {
            new BioCrisisDetector(configuredOptions),
            new SysCrisisDetector(),
            new ConCrisisDetector(configuredOptions),
            new SecCrisisDetector(configuredOptions),
            new GoiCrisisDetector(),
            new EndCrisisDetector(configuredOptions),
        };
        if (warEnabled)
        {
            configuredDetectors.Insert(5, new WarCrisisDetector());
        }

        detectors = configuredDetectors;
    }

    public event Action<CrisisAssessment>? CrisisAssessmentUpdated;

    public event Action<CrisisAssessment?, CrisisAssessment>? CrisisChanged;

    public CrisisAssessment? CurrentCrisisAssessment { get; private set; }

    public CrisisAssessment? PreviousCrisisAssessment { get; private set; }

    public void StartRound(long currentRoundId)
    {
        CleanupRound();
        roundId = Math.Max(0L, currentRoundId);
    }

    public void SuspendRound()
    {
        CleanupRound();
        isSuspended = true;
    }

    public CrisisAssessment? Evaluate(DlrcEvaluationCompletedEvent completedEvent)
    {
        if (completedEvent is null)
        {
            throw new ArgumentNullException(nameof(completedEvent));
        }

        if (isSuspended
            || !completedEvent.Result.IsValid
            || completedEvent.Snapshot.RoundId != completedEvent.Result.RoundId
            || roundId > 0L && completedEvent.Snapshot.RoundId != roundId)
        {
            return CurrentCrisisAssessment;
        }

        if (completedEvent.EvaluationId <= highestProcessedEvaluationId
            || !processedEvaluationIds.Add(completedEvent.EvaluationId))
        {
            return CurrentCrisisAssessment;
        }

        processedEvaluationOrder.Enqueue(completedEvent.EvaluationId);
        highestProcessedEvaluationId = Math.Max(highestProcessedEvaluationId, completedEvent.EvaluationId);
        while (processedEvaluationOrder.Count > ProcessedEvaluationCapacity)
        {
            processedEvaluationIds.Remove(processedEvaluationOrder.Dequeue());
        }

        CrisisAssessment? previous = CurrentCrisisAssessment;
        CrisisContext context = new CrisisContext(
            completedEvent.EvaluationId,
            completedEvent.Trigger,
            previous);
        List<CrisisDetectionResult> detections = new List<CrisisDetectionResult>(detectors.Count);
        foreach (ICrisisDetector detector in detectors)
        {
            detections.Add(detector.Detect(
                completedEvent.Snapshot,
                completedEvent.Result,
                state,
                context));
        }

        Dictionary<CrisisTag, long> episodeIds = new Dictionary<CrisisTag, long>();
        foreach (CrisisDetectionResult detection in detections)
        {
            if (!detection.IsActive)
            {
                continue;
            }

            if (!activeEpisodeIds.TryGetValue(detection.Tag, out long episodeId))
            {
                episodeId = ++nextEpisodeId;
                activeEpisodeIds[detection.Tag] = episodeId;
            }

            episodeIds[detection.Tag] = episodeId;
        }

        CrisisAssessment current = new CrisisAssessment(
            completedEvent.EvaluationId,
            completedEvent.Trigger,
            completedEvent.Snapshot,
            completedEvent.Result,
            detections,
            episodeIds,
            previous);
        foreach (CrisisTag resolvedTag in current.ResolvedTags)
        {
            activeEpisodeIds.Remove(resolvedTag);
        }
        PreviousCrisisAssessment = previous;
        CurrentCrisisAssessment = current;
        CrisisAssessmentUpdated?.Invoke(current);
        if (HasStateChanged(previous, current))
        {
            CrisisChanged?.Invoke(previous, current);
        }

        return current;
    }

    /// <summary>
    /// 使用正式判定器检查指定危机，但不写入真实回合状态。
    /// </summary>
    public bool TryDiagnose(
        CrisisTag tag,
        RoundSnapshot snapshot,
        DlrcEvaluationResult result,
        out CrisisDetectionResult? detection)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        ICrisisDetector? detector = FindDetector(tag);
        if (detector is null)
        {
            detection = null;
            return false;
        }

        CrisisState diagnosticState = state.Clone();
        CrisisContext context = new CrisisContext(
            evaluationId: 0L,
            trigger: DlrcEvaluationTrigger.MANUAL_RA,
            previousAssessment: CurrentCrisisAssessment);
        detection = detector.Detect(snapshot, result, diagnosticState, context);
        return true;
    }

    /// <summary>
    /// 以正式 CON 判定器执行一次强制检查点，默认只作用于状态副本。
    /// </summary>
    public bool TryRunContainmentCheckpoint(
        RoundSnapshot snapshot,
        DlrcEvaluationResult result,
        bool commit,
        out CrisisDetectionResult? detection)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        ConCrisisDetector? detector = FindDetector(CrisisTag.CON) as ConCrisisDetector;
        CrisisState targetState = commit ? state : state.Clone();
        if (detector is null || !targetState.TryForceContainmentCheckpoint(snapshot.Timestamp))
        {
            detection = null;
            return false;
        }

        detection = detector.Detect(
            snapshot,
            result,
            targetState,
            new CrisisContext(trigger: DlrcEvaluationTrigger.MANUAL_RA, previousAssessment: CurrentCrisisAssessment));
        return true;
    }

    /// <summary>
    /// 使用正式 END 判定器模拟连续地表僵持时长，不修改服务器时间或真实状态。
    /// </summary>
    public bool TryDiagnoseEndSimulation(
        RoundSnapshot snapshot,
        DlrcEvaluationResult result,
        int simulatedSeconds,
        out CrisisDetectionResult? detection)
    {
        if (snapshot is null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (result is null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        EndCrisisDetector? detector = FindDetector(CrisisTag.END) as EndCrisisDetector;
        if (detector is null
            || !snapshot.WarheadDetonated
            || !snapshot.WarheadDetonatedAt.HasValue)
        {
            detection = null;
            return false;
        }

        CrisisState diagnosticState = state.Clone();
        diagnosticState.ResetEndgame();
        diagnosticState.StartSurfaceStalemate(snapshot.Timestamp.AddSeconds(-Math.Max(0, simulatedSeconds)));
        detection = detector.Detect(
            snapshot,
            result,
            diagnosticState,
            new CrisisContext(trigger: DlrcEvaluationTrigger.MANUAL_RA, previousAssessment: CurrentCrisisAssessment));
        return true;
    }

    public void CleanupRound()
    {
        state.Reset();
        processedEvaluationIds.Clear();
        processedEvaluationOrder.Clear();
        activeEpisodeIds.Clear();
        nextEpisodeId = 0L;
        highestProcessedEvaluationId = 0L;
        roundId = 0L;
        isSuspended = false;
        PreviousCrisisAssessment = null;
        CurrentCrisisAssessment = null;
    }

    private static bool HasStateChanged(CrisisAssessment? previous, CrisisAssessment current)
    {
        if (previous is null || !string.Equals(previous.Code, current.Code, StringComparison.Ordinal))
        {
            return true;
        }

        return !previous.ActiveTags.SequenceEqual(current.ActiveTags);
    }

    private ICrisisDetector? FindDetector(CrisisTag tag)
    {
        foreach (ICrisisDetector detector in detectors)
        {
            if (MatchesTag(detector, tag))
            {
                return detector;
            }
        }

        return null;
    }

    private static bool MatchesTag(ICrisisDetector detector, CrisisTag tag)
    {
        return (tag == CrisisTag.BIO && detector is BioCrisisDetector)
            || (tag == CrisisTag.SYS && detector is SysCrisisDetector)
            || (tag == CrisisTag.CON && detector is ConCrisisDetector)
            || (tag == CrisisTag.SEC && detector is SecCrisisDetector)
            || (tag == CrisisTag.GOI && detector is GoiCrisisDetector)
            || (tag == CrisisTag.WAR && detector is WarCrisisDetector)
            || (tag == CrisisTag.END && detector is EndCrisisDetector);
    }
}
