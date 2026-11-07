using System;
using System.Threading;
using System.Threading.Tasks;
using EmergencyEvents.Director;

namespace EmergencyEvents.Evaluation.Tests;

internal static class EventParticipantReservationTests
{
    private static readonly DateTime Now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly EventParticipantIdentity Alice = new EventParticipantIdentity("session-a", "life-a");
    private static readonly EventParticipantIdentity Bob = new EventParticipantIdentity("session-b", "life-b");

    public static void BatchConflictIsAtomic()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        Check(store.TryCreate(first), "first instance");
        Check(store.TryCreate(second), "second instance");
        Check(store.TryReserve(1, first, new[] { Alice }, Now, Now.AddSeconds(10)), "first reservation");
        Check(!store.TryReserve(1, second, new[] { Bob, Alice }, Now, Now.AddSeconds(10)), "conflicting batch rejected");
        Check(store.TryReserve(1, second, new[] { Bob }, Now, Now.AddSeconds(10)), "batch must not reserve Bob on failure");
    }

    public static void ExpiryAndStaleOwnerCannotReleaseNewLease()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        Check(store.TryCreate(first) && store.TryCreate(second), "instances");
        Check(store.TryReserve(1, first, new[] { Alice }, Now, Now.AddSeconds(10)), "old lease");
        Check(store.TryReserve(1, second, new[] { Alice }, Now.AddSeconds(10), Now.AddSeconds(20)), "expired lease released");
        Check(!store.ReleaseParticipant(1, first, Alice), "old owner cannot release new lease");
        Check(!store.TryReserve(1, first, new[] { Alice }, Now.AddSeconds(11), Now.AddSeconds(20)), "new lease retained");
    }

    public static void SessionInvalidationAndLifeIdentity()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        var nextLife = new EventParticipantIdentity("session-a", "life-new");
        Check(store.TryCreate(first) && store.TryCreate(second), "instances");
        Check(store.TryReserve(1, first, new[] { Alice }, Now, Now.AddSeconds(30)), "old life");
        Check(!store.TryReserve(1, second, new[] { nextLife }, Now, Now.AddSeconds(30)), "same session cannot be reserved twice");
        Check(store.InvalidateParticipant(1, Alice), "old life invalidated");
        Check(store.TryReserve(1, second, new[] { nextLife }, Now, Now.AddSeconds(30)), "new life available");
        Check(!store.InvalidateParticipant(1, Alice), "stale callback must not invalidate new life");
        Check(!store.TryReserve(1, first, new[] { nextLife }, Now, Now.AddSeconds(30)), "new life remains reserved");
    }

    public static void LifecycleRejectsStaleAndInvalidTransitions()
    {
        var store = new EventParticipantReservations(4);
        Guid id = Guid.NewGuid();
        Check(store.TryCreate(id), "instance");
        Check(!store.TryReserve(5, id, new[] { Alice }, Now, Now.AddSeconds(10)), "other round rejected");
        Check(!store.TryReserve(4, id, new[] { Alice }, Now, Now), "expiry must be in future");
        Check(!store.TryReserve(4, id, new[] { Alice, Alice }, Now, Now.AddSeconds(10)), "duplicate participant rejected");
        Check(store.TryReserve(4, id, new[] { Alice }, Now, Now.AddSeconds(10)), "reservation");
        Check(!store.TryActivate(4, id, Now.AddSeconds(10)), "expired reservation cannot activate");
        Check(!store.TryReserve(4, id, new[] { Alice }, Now.AddSeconds(10), Now.AddSeconds(20)), "expired instance cannot be reused by stale callbacks");
        id = Guid.NewGuid();
        Check(store.TryCreate(id), "fresh instance");
        Check(store.TryReserve(4, id, new[] { Alice }, Now.AddSeconds(10), Now.AddSeconds(20)), "reserve again");
        Check(store.TryActivate(4, id, Now.AddSeconds(11)), "activate");
        Check(!store.TryActivate(4, id, Now.AddSeconds(11)), "duplicate activation rejected");
        Check(!store.TryReserve(4, id, new[] { Bob }, Now.AddSeconds(11), Now.AddSeconds(20)), "active instance cannot reserve");
        Check(store.EndInstance(4, id), "end");
        Check(!store.EndInstance(4, id) && !store.TryCreate(id), "ended instance cannot be reused");
        Check(!store.TryActivate(4, id, Now.AddSeconds(12)), "late activation rejected");
    }

    public static void RoundCleanupBlocksLateCallbacks()
    {
        var store = new EventParticipantReservations(1);
        Guid id = Guid.NewGuid();
        Check(store.TryCreate(id), "instance");
        Check(store.TryReserve(1, id, new[] { Alice }, Now, Now.AddSeconds(10)), "reservation");
        store.CloseRound();
        store.CloseRound();
        Check(!store.TryCreate(Guid.NewGuid()), "closed round cannot create");
        Check(!store.TryActivate(1, id, Now), "closed round cannot activate");
        Check(!store.InvalidateParticipant(1, Alice), "closed round has no reservation");
        Check(!store.EndInstance(1, id), "closed round rejects stale end");
    }

    public static void LostParticipantCancelsPreparingBatch()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        Check(store.TryCreate(first) && store.TryCreate(second), "instances");
        Check(store.TryReserve(1, first, new[] { Alice, Bob }, Now, Now.AddSeconds(10)), "batch");
        Check(store.InvalidateParticipant(1, Alice), "disconnect");
        Check(!store.TryActivate(1, first, Now.AddSeconds(1)), "incomplete batch cannot activate");
        Check(!store.TryReserve(1, first, new[] { Bob }, Now.AddSeconds(1), Now.AddSeconds(10)), "invalidated instance cannot be reused");
        Check(store.TryReserve(1, second, new[] { Bob }, Now.AddSeconds(1), Now.AddSeconds(10)), "remaining batch is released");
    }

    public static void ActiveReservationPersistsUntilExplicitRelease()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        Check(store.TryCreate(first) && store.TryCreate(second), "instances");
        Check(store.TryReserve(1, first, new[] { Alice }, Now, Now.AddSeconds(10)), "reservation");
        Check(store.TryActivate(1, first, Now.AddSeconds(1)), "activation");
        Check(!store.TryReserve(1, second, new[] { Alice }, Now.AddSeconds(11), Now.AddSeconds(20)), "active participant remains owned");
        Check(store.EndInstance(1, first), "end");
        Check(store.TryReserve(1, second, new[] { Alice }, Now.AddSeconds(11), Now.AddSeconds(20)), "end releases ownership");
    }

    public static void ConcurrentRequestsHaveOneWinner()
    {
        var store = new EventParticipantReservations(1);
        Guid first = Guid.NewGuid(), second = Guid.NewGuid();
        Check(store.TryCreate(first) && store.TryCreate(second), "instances");
        using var gate = new ManualResetEventSlim(false);
        Task<bool> left = Task.Run(() => { gate.Wait(); return store.TryReserve(1, first, new[] { Alice }, Now, Now.AddSeconds(10)); });
        Task<bool> right = Task.Run(() => { gate.Wait(); return store.TryReserve(1, second, new[] { Alice }, Now, Now.AddSeconds(10)); });
        gate.Set();
        Task.WaitAll(left, right);
        Check(left.Result != right.Result, "exactly one concurrent request must win");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
