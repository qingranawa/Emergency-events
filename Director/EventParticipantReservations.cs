using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.Director;

/// <summary>事件参与者的连接与生命身份；不能仅以可复用的玩家编号识别。</summary>
public sealed class EventParticipantIdentity
{
    public EventParticipantIdentity(string sessionId, string lifeId)
    {
        SessionId = sessionId ?? string.Empty;
        LifeId = lifeId ?? string.Empty;
    }

    public string SessionId { get; }
    public string LifeId { get; }
}

/// <summary>
/// 单回合内的隔离预留策略。调用方负责提供可信身份与时间；此类不接管原版波次。
/// </summary>
public sealed class EventParticipantReservations
{
    private const int MaxInstancesPerRound = 256;
    private const int MaxReservationsPerRound = 256;
    private readonly object sync = new object();
    private readonly long roundId;
    private readonly Dictionary<Guid, InstanceState> instances = new Dictionary<Guid, InstanceState>();
    private readonly Dictionary<string, Reservation> reservations = new Dictionary<string, Reservation>(StringComparer.Ordinal);
    private bool closed;

    public EventParticipantReservations(long roundId)
    {
        if (roundId <= 0) throw new ArgumentOutOfRangeException(nameof(roundId));
        this.roundId = roundId;
    }

    public bool TryCreate(Guid instanceId)
    {
        lock (sync)
        {
            if (closed || instanceId == Guid.Empty || instances.Count >= MaxInstancesPerRound || instances.ContainsKey(instanceId)) return false;
            instances.Add(instanceId, InstanceState.Preparing);
            return true;
        }
    }

    public bool TryReserve(long requestRoundId, Guid instanceId, IReadOnlyList<EventParticipantIdentity> participants, DateTime now, DateTime expiresAt)
    {
        lock (sync)
        {
            if (!IsPreparing(requestRoundId, instanceId) || participants is null || participants.Count == 0 || expiresAt <= now) return false;
            ExpirePreparing(now);
            if (!IsPreparing(requestRoundId, instanceId)) return false;
            var sessionIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (EventParticipantIdentity participant in participants)
            {
                if (!IsValid(participant) || !sessionIds.Add(participant.SessionId) || reservations.ContainsKey(participant.SessionId)) return false;
            }

            if (participants.Count > MaxReservationsPerRound - reservations.Count) return false;
            foreach (EventParticipantIdentity participant in participants)
            {
                reservations.Add(participant.SessionId, new Reservation(instanceId, participant.LifeId, expiresAt));
            }
            return true;
        }
    }

    public bool TryActivate(long requestRoundId, Guid instanceId, DateTime now)
    {
        lock (sync)
        {
            if (!IsPreparing(requestRoundId, instanceId)) return false;
            ExpirePreparing(now);
            if (!reservations.Values.Any(reservation => reservation.InstanceId == instanceId)) return false;
            instances[instanceId] = InstanceState.Active;
            return true;
        }
    }

    public bool ReleaseParticipant(long requestRoundId, Guid instanceId, EventParticipantIdentity participant)
    {
        lock (sync)
        {
            if (!IsCurrentRound(requestRoundId) || !IsValid(participant)
                || !reservations.TryGetValue(participant.SessionId, out Reservation? reservation)
                || reservation.InstanceId != instanceId || !string.Equals(reservation.LifeId, participant.LifeId, StringComparison.Ordinal)) return false;
            ReleaseReservation(participant.SessionId, reservation);
            return true;
        }
    }

    public bool InvalidateParticipant(long requestRoundId, EventParticipantIdentity participant)
    {
        lock (sync)
        {
            if (!IsCurrentRound(requestRoundId) || !IsValid(participant)
                || !reservations.TryGetValue(participant.SessionId, out Reservation? reservation)
                || !string.Equals(reservation.LifeId, participant.LifeId, StringComparison.Ordinal)) return false;
            ReleaseReservation(participant.SessionId, reservation);
            return true;
        }
    }

    public bool EndInstance(long requestRoundId, Guid instanceId)
    {
        lock (sync)
        {
            if (!IsCurrentRound(requestRoundId) || !instances.TryGetValue(instanceId, out InstanceState state) || state == InstanceState.Ended) return false;
            RemoveInstanceReservations(instanceId);
            instances[instanceId] = InstanceState.Ended;
            return true;
        }
    }

    public void CloseRound()
    {
        lock (sync)
        {
            closed = true;
            reservations.Clear();
            instances.Clear();
        }
    }

    private bool IsCurrentRound(long requestRoundId) => !closed && requestRoundId == roundId;

    private bool IsPreparing(long requestRoundId, Guid instanceId) =>
        IsCurrentRound(requestRoundId) && instances.TryGetValue(instanceId, out InstanceState state) && state == InstanceState.Preparing;

    private static bool IsValid(EventParticipantIdentity? participant) =>
        participant is not null && !string.IsNullOrWhiteSpace(participant.SessionId) && !string.IsNullOrWhiteSpace(participant.LifeId);

    private void ExpirePreparing(DateTime now)
    {
        Guid[] expiredInstances = reservations.Values
            .Where(reservation => instances[reservation.InstanceId] == InstanceState.Preparing && reservation.ExpiresAt <= now)
            .Select(reservation => reservation.InstanceId).Distinct().ToArray();
        foreach (Guid instanceId in expiredInstances)
        {
            RemoveInstanceReservations(instanceId);
            instances[instanceId] = InstanceState.Ended;
        }
    }

    private void RemoveInstanceReservations(Guid instanceId)
    {
        foreach (string sessionId in reservations.Where(entry => entry.Value.InstanceId == instanceId).Select(entry => entry.Key).ToArray())
        {
            reservations.Remove(sessionId);
        }
    }

    private void ReleaseReservation(string sessionId, Reservation reservation)
    {
        if (instances[reservation.InstanceId] == InstanceState.Preparing)
        {
            RemoveInstanceReservations(reservation.InstanceId);
            instances[reservation.InstanceId] = InstanceState.Ended;
        }
        else
        {
            reservations.Remove(sessionId);
        }
    }

    private enum InstanceState { Preparing, Active, Ended }

    private sealed class Reservation
    {
        public Reservation(Guid instanceId, string lifeId, DateTime expiresAt)
        {
            InstanceId = instanceId;
            LifeId = lifeId;
            ExpiresAt = expiresAt;
        }

        public Guid InstanceId { get; }
        public string LifeId { get; }
        public DateTime ExpiresAt { get; }
    }
}
