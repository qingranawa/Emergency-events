using System;
using System.Collections.Generic;
using EmergencyEvents.Crisis;

namespace EmergencyEvents.Director;

/// <summary>Tracks committed response levels by M04's round-local crisis episode IDs.</summary>
public sealed class ProfessionalResponseTracker
{
    private readonly Dictionary<CrisisTag, long> activeEpisodes = new Dictionary<CrisisTag, long>();
    private readonly Dictionary<CrisisTag, long> newestEpisodes = new Dictionary<CrisisTag, long>();
    private readonly Dictionary<(CrisisTag Tag, long EpisodeId), HashSet<EventResponseLevel>> consumed =
        new Dictionary<(CrisisTag, long), HashSet<EventResponseLevel>>();
    private long? roundId;
    private long? latestEvaluationId;
    private CrisisAssessment? latestAssessment;

    public long EpisodeId { get; private set; }

    public bool Observe(CrisisAssessment? assessment)
    {
        if (assessment is null)
        {
            activeEpisodes.Clear();
            return true;
        }
        if (assessment.EvaluationId <= 0 || !assessment.Result.IsValid || assessment.Snapshot.RoundId != assessment.Result.RoundId)
        {
            activeEpisodes.Clear();
            return false;
        }

        long currentRound = assessment.Result.RoundId;
        if ((roundId.HasValue && roundId.Value != currentRound)
            || (latestEvaluationId.HasValue && assessment.EvaluationId < latestEvaluationId.Value)) return false;
        if (latestAssessment is not null && assessment.EvaluationId == latestEvaluationId
            && !IsEquivalent(latestAssessment, assessment)) return false;
        roundId = currentRound;
        latestEvaluationId = assessment.EvaluationId;
        latestAssessment = assessment;
        activeEpisodes.Clear();
        foreach (CrisisTag tag in assessment.ActiveTags)
        {
            if (!assessment.TryGetEpisodeId(tag, out long episodeId) || episodeId <= 0
                || (newestEpisodes.TryGetValue(tag, out long newest) && episodeId < newest))
                continue;
            newestEpisodes[tag] = episodeId;
            activeEpisodes[tag] = episodeId;
            EpisodeId = Math.Max(EpisodeId, episodeId);
        }
        return true;
    }

    private static bool IsEquivalent(CrisisAssessment previous, CrisisAssessment current)
    {
        if (!ReferenceEquals(previous.Result, current.Result) || previous.Snapshot.Timestamp != current.Snapshot.Timestamp || previous.ActiveTags.Count != current.ActiveTags.Count) return false;
        foreach (CrisisTag tag in previous.ActiveTags)
        {
            if (!current.IsActive(tag)) return false;
            bool a = previous.TryGetEpisodeId(tag, out long first);
            bool b = current.TryGetEpisodeId(tag, out long second);
            if (a != b || (a && first != second)) return false;
        }
        return true;
    }

    public bool CanConsume(CrisisTag tag, EventResponseLevel responseLevel)
    {
        return activeEpisodes.TryGetValue(tag, out long episodeId)
            && (!consumed.TryGetValue((tag, episodeId), out HashSet<EventResponseLevel>? levels) || !levels.Contains(responseLevel));
    }

    public bool Consume(CrisisTag tag, EventResponseLevel responseLevel, string cycleId)
    {
        if (string.IsNullOrWhiteSpace(cycleId) || !CanConsume(tag, responseLevel)) return false;
        var key = (tag, activeEpisodes[tag]);
        if (!consumed.TryGetValue(key, out HashSet<EventResponseLevel>? levels))
            consumed[key] = levels = new HashSet<EventResponseLevel>();
        levels.Add(responseLevel);
        return true;
    }

    public void Reset()
    {
        activeEpisodes.Clear();
        newestEpisodes.Clear();
        consumed.Clear();
        roundId = null;
        latestEvaluationId = null;
        latestAssessment = null;
        EpisodeId = 0L;
    }
}
