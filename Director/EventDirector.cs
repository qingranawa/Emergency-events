using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.O4;

namespace EmergencyEvents.Director;

/// <summary>
/// Module 05 Director 核心生命周期协调器，不生成具体生产事件。
/// </summary>
public sealed class EventDirector
{
    public const int GlobalSpecialEventCooldownSeconds = 120;

    private readonly EventDirectorConfig config;
    private readonly EventRegistry registry;
    private readonly EventEligibilityService eligibility = new EventEligibilityService();
    private readonly EventSelectionService selection;
    private readonly IEventCostBoundary costBoundary;
    private readonly IO4EventSelector? o4Selector;
    private readonly List<DirectorLogEntry> logs = new List<DirectorLogEntry>();
    private long nextCycleId;
    private bool hasRuntimeEvaluation;
    private DirectorContext? runtimeContext;
    private DateTime? lastEventStartedAt;

    public EventDirector(
        IEnumerable<EventDefinition> definitions,
        EventDirectorConfig config,
        IEventCostBoundary? costBoundary = null,
        IRandomSource? randomSource = null,
        IO4EventSelector? o4Selector = null)
    {
        this.config = (config ?? new EventDirectorConfig()).Normalize();
        registry = new EventRegistry();
        foreach (EventDefinition definition in definitions ?? Array.Empty<EventDefinition>())
        {
            registry.Register(definition);
        }

        Tracker = new ProfessionalResponseTracker();
        Scheduler = new EventDirectorScheduler(this.config);
        this.costBoundary = costBoundary ?? new NoOpEventCostBoundary();
        this.o4Selector = o4Selector;
        selection = new EventSelectionService(new SupportSourceArbitrator(this.config, randomSource ?? ProductionRandomSource.Shared));
    }

    public bool IsBusy { get; private set; }

    public DirectorCycle? CurrentCycle { get; private set; }

    public ProfessionalResponseTracker Tracker { get; }

    public EventDirectorScheduler Scheduler { get; }

    public IReadOnlyList<DirectorLogEntry> Logs => logs.AsReadOnly();

    internal void SetRuntimeContext(DirectorContext? context)
    {
        hasRuntimeEvaluation = true;
        runtimeContext = context;
    }

    internal void ResetRuntimeContext()
    {
        hasRuntimeEvaluation = false;
        runtimeContext = null;
    }

    public DirectorCycle? SelectCycle(DirectorContext context)
    {
        if (!config.Enabled || IsBusy || context is null)
        {
            return null;
        }

        if (!MatchesRuntimeEvaluation(context) || !IsAssessmentConsistent(context)) return null;
        if (!Tracker.Observe(context.CrisisAssessment)) return null;
        if (IsSpecialEventCooldownActive(context.Timestamp))
        {
            AddLog(new DirectorLogEntry(
                context.Timestamp,
                nextCycleId + 1,
                string.Empty,
                EventLifecycleState.Scheduled,
                false,
                "GlobalSpecialEventCooldownActive"));
            return null;
        }

        IsBusy = true;
        DirectorCycle cycle = new DirectorCycle(++nextCycleId, context.Timestamp, context.RoundId)
        {
            State = EventLifecycleState.Evaluating,
        };
        List<EventCandidate> candidates = new List<EventCandidate>();
        foreach (EventDefinition definition in registry.All)
        {
            EventCandidate candidate = eligibility.Evaluate(context, definition, Tracker);
            candidates.Add(candidate);
            AddLog(new DirectorLogEntry(
                context.Timestamp,
                cycle.CycleId,
                definition.EventId,
                cycle.State,
                candidate.IsLegal,
                candidate.Reason));
        }

        SelectionDecision? support = selection.SelectSupport(context, candidates, Tracker);
        SelectionDecision? nonSupport = selection.SelectNonSupport(context, candidates);
        bool supportNeedsO4 = support is not null
            && support.O4SelectionRequired
            && support.O4Shortlist.Count > 1;
        if (supportNeedsO4 && o4Selector?.IsAvailable != true)
        {
            AddLog(new DirectorLogEntry(
                context.Timestamp,
                cycle.CycleId,
                support!.Candidate.Definition.EventId,
                cycle.State,
                true,
                "O4_SELECTION_SKIPPED:Reason=NO_O4_AVAILABLE"));
            support = null;
        }

        if (support is null && nonSupport is null)
        {
            IsBusy = false;
            return null;
        }

        cycle.SelectedSupport = support?.Candidate;
        cycle.SelectedNonSupport = nonSupport?.Candidate;
        if (support is not null)
        {
            AddLog(new DirectorLogEntry(
                context.Timestamp,
                cycle.CycleId,
                support.Candidate.Definition.EventId,
                cycle.State,
                true,
                support.Reason));
        }
        cycle.State = EventLifecycleState.Selected;
        CurrentCycle = cycle;
        if (support is not null
            && supportNeedsO4)
        {
            BeginO4Selection(context, cycle, support);
            if (CurrentCycle is null)
            {
                return null;
            }
        }

        return cycle;
    }

    public bool Advance(EventLifecycleState nextState, bool success, DateTime? at = null)
    {
        if (CurrentCycle is null)
        {
            return false;
        }

        DateTime transitionAt = at ?? DateTime.UtcNow;

        if (CurrentCycle.IsAwaitingO4Selection)
        {
            return false;
        }

        if (!success)
        {
            if (CurrentCycle.State is EventLifecycleState.Selected
                or EventLifecycleState.Prepared
                or EventLifecycleState.Started)
            {
                CurrentCycle.State = EventLifecycleState.Failed;
                AddLog(new DirectorLogEntry(
                    transitionAt,
                    CurrentCycle.CycleId,
                    string.Empty,
                    EventLifecycleState.Failed,
                    false,
                    "LifecycleFailure"));
                return true;
            }

            return false;
        }

        if (nextState == EventLifecycleState.Started || !IsValidTransition(CurrentCycle.State, nextState))
        {
            return false;
        }

        if (nextState == EventLifecycleState.Completed
            && (!CurrentCycle.CurrentSlotCommittedAt.HasValue || transitionAt < CurrentCycle.CurrentSlotCommittedAt.Value)) return false;

        CurrentCycle.State = nextState;
        AddLog(new DirectorLogEntry(
            transitionAt,
            CurrentCycle.CycleId,
            string.Empty,
            nextState,
            true,
            "LifecycleTransition"));

        if (nextState == EventLifecycleState.Completed)
        {
            ReleaseCurrentCycle();
        }
        else if (nextState == EventLifecycleState.RolledBack)
        {
            ReleaseCurrentCycle();
        }

        return true;
    }

    public bool RevalidateBeforeCommit(DirectorContext latestContext)
    {
        if (CurrentCycle is null || CurrentCycle.State != EventLifecycleState.Started)
        {
            return false;
        }

        return RevalidateCandidates(latestContext);
    }

    /// <summary>
    /// 使用启动前的最新官方事实重验证并启动当前周期。
    /// </summary>
    public bool TryStart(DirectorContext latestContext, DateTime startedAt)
    {
        if (CurrentCycle is null || CurrentCycle.State != EventLifecycleState.Prepared || CurrentCycle.IsAwaitingO4Selection)
        {
            return false;
        }

        if (latestContext is null || startedAt < latestContext.Timestamp || startedAt < CurrentCycle.SlotSelectedAt) return false;

        if (IsSpecialEventCooldownActive(startedAt))
        {
            AddLog(new DirectorLogEntry(startedAt, CurrentCycle.CycleId, string.Empty, CurrentCycle.State, false, "GlobalSpecialEventCooldownActive"));
            return false;
        }

        if (!RevalidateCandidates(latestContext))
        {
            return false;
        }

        lastEventStartedAt = startedAt;
        CurrentCycle.State = EventLifecycleState.Started;
        CurrentCycle.ActualFirstSlotStartedAt ??= startedAt;
        CurrentCycle.CurrentSlotStartedAt = startedAt;
        AddLog(new DirectorLogEntry(startedAt, CurrentCycle.CycleId, string.Empty, EventLifecycleState.Started, true, "LifecycleTransition"));
        return true;
    }

    public bool Commit(
        EventCandidate candidate,
        DirectorSlot slot,
        DateTime committedAt,
        DirectorContext? latestContext = null)
    {
        if (CurrentCycle is null
            || CurrentCycle.State != EventLifecycleState.Started
            || candidate is null)
        {
            return false;
        }

        DirectorSlot currentSlot = CurrentCycle.IsSecondSlot || CurrentCycle.SelectedSupport is null
            ? DirectorSlot.NonSupport
            : DirectorSlot.Support;
        if (slot != currentSlot)
        {
            return false;
        }

        EventCandidate? selectedCandidate = slot == DirectorSlot.Support
            ? CurrentCycle.SelectedSupport
            : CurrentCycle.SelectedNonSupport;
        if (selectedCandidate is null
            || !string.Equals(selectedCandidate.Definition.EventId, candidate.Definition.EventId, StringComparison.Ordinal))
        {
            return false;
        }

        if (latestContext is null || !CurrentCycle.CurrentSlotStartedAt.HasValue
            || committedAt < CurrentCycle.CurrentSlotStartedAt.Value || committedAt < latestContext.Timestamp) return false;
        if (!RevalidateBeforeCommit(latestContext)) return false;
        if (CurrentCycle is null) return false;
        selectedCandidate = slot == DirectorSlot.Support ? CurrentCycle.SelectedSupport : CurrentCycle.SelectedNonSupport;
        if (selectedCandidate is null) return false;
        candidate = selectedCandidate;
        if (candidate.Definition.IsProfessionalResponse)
        {
            foreach (var tag in candidate.Definition.RequiredCrisisTags)
            {
                if (!Tracker.CanConsume(tag, candidate.Definition.RequiredResponseLevel))
                {
                    return false;
                }
            }

        }

        try
        {
            costBoundary.Record(candidate, CurrentCycle.CycleId.ToString(), committedAt);
        }
        catch (Exception exception)
        {
            AddLog(new DirectorLogEntry(
                committedAt,
                CurrentCycle.CycleId,
                candidate.Definition.EventId,
                CurrentCycle.State,
                false,
                $"CommitCostFailed:{exception.GetType().Name}"));
            return false;
        }

        if (candidate.Definition.IsProfessionalResponse)
        {
            foreach (var tag in candidate.Definition.RequiredCrisisTags)
            {
                if (!Tracker.Consume(tag, candidate.Definition.RequiredResponseLevel, CurrentCycle.CycleId.ToString()))
                {
                    AddLog(new DirectorLogEntry(
                        committedAt,
                        CurrentCycle.CycleId,
                        candidate.Definition.EventId,
                        CurrentCycle.State,
                        false,
                        "ProfessionalResponseConsumeFailed"));
                    return false;
                }
            }
        }

        if (!CurrentCycle.IsSecondSlot) CurrentCycle.FirstSlotCommittedAt = committedAt;
        CurrentCycle.CurrentSlotCommittedAt = committedAt;
        CurrentCycle.State = EventLifecycleState.Committed;
        AddLog(new DirectorLogEntry(
            committedAt,
            CurrentCycle.CycleId,
            candidate.Definition.EventId,
            EventLifecycleState.Committed,
            true,
            "Committed"));
        if (slot == DirectorSlot.Support && CurrentCycle.ActualFirstSlotStartedAt.HasValue)
        {
            Scheduler.ScheduleSecondSlot(CurrentCycle.CycleId, CurrentCycle.ActualFirstSlotStartedAt.Value);
            CurrentCycle.SecondSlotDueAt = Scheduler.SecondSlotDueAt;
        }

        return true;
    }

    public bool TryBeginSecondSlot(DateTime now)
    {
        if (CurrentCycle is null
            || CurrentCycle.State != EventLifecycleState.Committed
            || CurrentCycle.SelectedNonSupport is null
            || !CurrentCycle.FirstSlotCommittedAt.HasValue
            || now < CurrentCycle.FirstSlotCommittedAt.Value)
        {
            return false;
        }

        if (IsSpecialEventCooldownActive(now))
        {
            AddLog(new DirectorLogEntry(
                now,
                CurrentCycle.CycleId,
                CurrentCycle.SelectedNonSupport.Definition.EventId,
                CurrentCycle.State,
                false,
                "GlobalSpecialEventCooldownActive"));
            return false;
        }

        if (!Scheduler.TryConsumeDueSlot(now, CurrentCycle.CycleId))
        {
            return false;
        }


        CurrentCycle.IsSecondSlot = true;
        CurrentCycle.SlotSelectedAt = now;
        CurrentCycle.State = EventLifecycleState.Selected;
        AddLog(new DirectorLogEntry(
            now,
            CurrentCycle.CycleId,
            CurrentCycle.SelectedNonSupport.Definition.EventId,
            EventLifecycleState.Selected,
            true,
            "SecondSlotDue"));
        return true;
    }

    public void CleanupRound()
    {
        CancelO4Selection("RoundEnd");
        IsBusy = false;
        CurrentCycle = null;
        Scheduler.Cleanup();
        Tracker.Reset();
        ResetRuntimeContext();
        nextCycleId = 0L;
        lastEventStartedAt = null;
        logs.Clear();
    }

    private void BeginO4Selection(DirectorContext context, DirectorCycle cycle, SelectionDecision decision)
    {
        string sessionId = $"O4-{context.RoundId}-{cycle.CycleId}";
        cycle.O4SelectionCandidates = decision.O4Shortlist;
        cycle.PendingO4SelectionSessionId = sessionId;
        O4SelectionRequest request = new O4SelectionRequest(
            context.RoundId,
            cycle.CycleId,
            sessionId,
            context.Timestamp,
            decision.O4Shortlist.Select(O4CandidateView.From).ToArray());
        try
        {
            o4Selector!.RequestSelection(request, HandleO4Selection);
            AddLog(new DirectorLogEntry(
                context.Timestamp,
                cycle.CycleId,
                decision.Candidate.Definition.EventId,
                cycle.State,
                true,
                "O4_SELECTION_REQUESTED"));
        }
        catch (Exception exception)
        {
            SkipO4Support(cycle, $"REQUEST_FAILED:{exception.GetType().Name}", context.Timestamp);
        }
    }

    private void HandleO4Selection(O4SelectionResult result)
    {
        if (CurrentCycle is null
            || !CurrentCycle.IsAwaitingO4Selection
            || result is null
            || result.RoundId != CurrentCycle.RoundId
            || !result.MatchesBinding(
                result.RoundId,
                CurrentCycle.CycleId,
                CurrentCycle.PendingO4SelectionSessionId ?? string.Empty))
        {
            AddLog(new DirectorLogEntry(
                result?.ResolvedAt ?? DateTime.UtcNow,
                CurrentCycle?.CycleId ?? 0L,
                result?.SelectedEventId ?? string.Empty,
                EventLifecycleState.Selected,
                false,
                "IGNORED_STALE_SELECTION"));
            return;
        }

        DirectorCycle cycle = CurrentCycle;
        cycle.PendingO4SelectionSessionId = null;
        if (result.Outcome == O4SelectionOutcome.CANCELLED
            || string.Equals(result.Reason, "INVALIDATED", StringComparison.Ordinal))
        {
            AbortCurrentCycle($"O4_SELECTION_CANCELLED:{result.Reason}", result.ResolvedAt);
            return;
        }

        if (result.Outcome == O4SelectionOutcome.SKIPPED
            || string.Equals(result.Reason, "NO_O4_AVAILABLE", StringComparison.Ordinal)
            || string.Equals(result.Reason, "DISABLED", StringComparison.Ordinal)
            || result.Reason.StartsWith("REQUEST_FAILED", StringComparison.Ordinal))
        {
            SkipO4Support(cycle, result.Reason, result.ResolvedAt);
            return;
        }

        if (result.Outcome == O4SelectionOutcome.TIE)
        {
            EventCandidate? tieWinner = selection.ResolveTiedCandidates(
                cycle.O4SelectionCandidates,
                result.TiedCandidateIds);
            if (tieWinner is null)
            {
                AbortCurrentCycle("O4_SELECTION_TIE_INVALIDATED", result.ResolvedAt);
                return;
            }

            cycle.SelectedSupport = tieWinner;
            AddLog(new DirectorLogEntry(
                result.ResolvedAt,
                cycle.CycleId,
                tieWinner.Definition.EventId,
                cycle.State,
                true,
                "O4_SELECTION_TIE_M05_RESOLVED"));
            return;
        }

        if (result.Outcome != O4SelectionOutcome.EXPLICIT_WINNER)
        {
            AddLog(new DirectorLogEntry(
                result.ResolvedAt,
                cycle.CycleId,
                cycle.SelectedSupport?.Definition.EventId ?? string.Empty,
                cycle.State,
                true,
                $"O4_SELECTION_FALLBACK:{result.Reason}"));
            return;
        }

        EventCandidate? selected = cycle.O4SelectionCandidates.FirstOrDefault(candidate =>
            string.Equals(candidate.Definition.EventId, result.SelectedEventId, StringComparison.Ordinal)
            && candidate.IsLegal);
        if (selected is null)
        {
            AddLog(new DirectorLogEntry(
                result.ResolvedAt,
                cycle.CycleId,
                cycle.SelectedSupport?.Definition.EventId ?? string.Empty,
                cycle.State,
                true,
                "O4_SELECTION_FALLBACK:INVALIDATED"));
            return;
        }

        cycle.SelectedSupport = selected;
        AddLog(new DirectorLogEntry(
            result.ResolvedAt,
            cycle.CycleId,
            selected.Definition.EventId,
            cycle.State,
            true,
            "O4_SELECTION_RESOLVED"));
    }

    private void CancelO4Selection(string reason)
    {
        if (CurrentCycle?.IsAwaitingO4Selection != true || o4Selector is null)
        {
            return;
        }

        try
        {
            o4Selector.CancelAll(reason);
        }
        catch (Exception exception)
        {
            AddLog(new DirectorLogEntry(
                DateTime.UtcNow,
                CurrentCycle.CycleId,
                string.Empty,
                EventLifecycleState.Failed,
                false,
                $"O4_SELECTION_CANCEL_FAILED:{exception.GetType().Name}"));
        }

        CurrentCycle.PendingO4SelectionSessionId = null;
    }

    private void SkipO4Support(DirectorCycle cycle, string reason, DateTime at)
    {
        cycle.PendingO4SelectionSessionId = null;
        cycle.SelectedSupport = null;
        cycle.O4SelectionCandidates = Array.Empty<EventCandidate>();
        AddLog(new DirectorLogEntry(
            at,
            cycle.CycleId,
            string.Empty,
            cycle.State,
            true,
            $"O4_SELECTION_SKIPPED:Reason={reason}"));
        if (cycle.SelectedNonSupport is null)
        {
            ReleaseCurrentCycle();
        }
    }

    private EventCandidate? RevalidateCandidate(EventCandidate? candidate, DirectorContext context)
    {
        if (candidate is null)
        {
            return null;
        }

        EventCandidate refreshed = eligibility.Evaluate(context, candidate.Definition, Tracker);
        return refreshed.IsLegal ? refreshed : null;
    }

    private bool RevalidateCandidates(DirectorContext latestContext)
    {
        if (CurrentCycle is null)
        {
            return false;
        }

        if (!MatchesRuntimeEvaluation(latestContext)) return false;
        if (latestContext is null
            || latestContext.RoundId != CurrentCycle.RoundId
            || latestContext.RoundId != latestContext.DlrcResult?.RoundId
            || latestContext.Timestamp < CurrentCycle.LatestContextAt
            || !IsAssessmentConsistent(latestContext))

        {
            AbortCurrentCycle("RevalidationFailed", latestContext?.Timestamp ?? DateTime.UtcNow);
            return false;
        }

        if (!Tracker.Observe(latestContext.CrisisAssessment))
        {
            AbortCurrentCycle("RevalidationFailed", latestContext.Timestamp);
            return false;
        }

        bool supportSlot = !CurrentCycle.IsSecondSlot && CurrentCycle.SelectedSupport is not null;
        EventCandidate? current = supportSlot ? CurrentCycle.SelectedSupport : CurrentCycle.SelectedNonSupport;
        EventCandidate? refreshed = RevalidateCandidate(current, latestContext);
        if (current is null || refreshed is null)
        {
            AbortCurrentCycle("RevalidationFailed", latestContext.Timestamp);
            return false;
        }

        if (supportSlot) CurrentCycle.SelectedSupport = refreshed;
        else CurrentCycle.SelectedNonSupport = refreshed;
        CurrentCycle.LatestContextAt = latestContext.Timestamp;
        return true;
    }

    private bool MatchesRuntimeEvaluation(DirectorContext? context)
    {
        if (!hasRuntimeEvaluation) return true;
        return context is not null && runtimeContext is not null
            && context.RoundId == runtimeContext.RoundId
            && context.Timestamp == runtimeContext.Timestamp
            && ReferenceEquals(context.DlrcResult, runtimeContext.DlrcResult)
            && ReferenceEquals(context.CrisisAssessment, runtimeContext.CrisisAssessment);
    }

    private static bool IsAssessmentConsistent(DirectorContext context)
    {
        if (context.DlrcResult is null || !context.DlrcResult.IsValid
            || context.DlrcResult.RoundId != context.RoundId || context.DlrcResult.Timestamp != context.Timestamp) return false;
        var assessment = context.CrisisAssessment;
        return assessment is null || (assessment.Snapshot.RoundId == context.RoundId
            && assessment.Result.RoundId == context.RoundId
            && ReferenceEquals(assessment.Result, context.DlrcResult)
            && assessment.Snapshot.Timestamp == context.Timestamp
            && assessment.Result.Timestamp == context.Timestamp);
    }

    private void AbortCurrentCycle(string reason, DateTime at)
    {
        if (CurrentCycle is null)
        {
            return;
        }

        CurrentCycle.State = EventLifecycleState.Failed;
        AddLog(new DirectorLogEntry(at, CurrentCycle.CycleId, string.Empty, EventLifecycleState.Failed, false, reason));
        CurrentCycle.State = EventLifecycleState.RolledBack;
        AddLog(new DirectorLogEntry(at, CurrentCycle.CycleId, string.Empty, EventLifecycleState.RolledBack, true, reason));
        ReleaseCurrentCycle();
    }

    private void ReleaseCurrentCycle()
    {
        CancelO4Selection("RuntimeCleanup");
        IsBusy = false;
        CurrentCycle = null;
        Scheduler.Cleanup();
    }

    private bool IsSpecialEventCooldownActive(DateTime at)
    {
        if (!lastEventStartedAt.HasValue)
        {
            return false;
        }

        TimeSpan elapsed = at - lastEventStartedAt.Value;
        return elapsed < TimeSpan.FromSeconds(GlobalSpecialEventCooldownSeconds);
    }

    private static bool IsValidTransition(EventLifecycleState current, EventLifecycleState next)
    {
        return (current, next) switch
        {
            (EventLifecycleState.Scheduled, EventLifecycleState.Evaluating) => true,
            (EventLifecycleState.Evaluating, EventLifecycleState.Selected) => true,
            (EventLifecycleState.Selected, EventLifecycleState.Prepared) => true,
            (EventLifecycleState.Prepared, EventLifecycleState.Started) => true,
            (EventLifecycleState.Failed, EventLifecycleState.RolledBack) => true,
            (EventLifecycleState.Committed, EventLifecycleState.Completed) => true,
            _ => false,
        };
    }

    private void AddLog(DirectorLogEntry entry)
    {
        logs.Add(entry);
        if (logs.Count > config.MaxLogEntries)
        {
            logs.RemoveRange(0, logs.Count - config.MaxLogEntries);
        }
    }
}
