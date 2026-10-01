using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public interface IWorldEffectService
{
    long CurrentRoundId { get; }
    int ActiveEffectCount { get; }
    void BeginRound(long roundId);
    IReadOnlyList<WorldEffectInstance> GetAllEffects();
    IReadOnlyList<WorldEffectInstance> GetEffects(WorldEffectScope room);
    IReadOnlyList<WorldEffectInstance> GetEffects(WorldEffectScope room, WorldEffectTag tag);
    IReadOnlyList<WorldEffectInstance> GetEffectsByOwner(int ownerPlayerId);
    bool TryGet(string instanceId, out WorldEffectInstance? instance);
    CleanseResult TryCleanse(CleanseRequest request);
    void Tick(long roundId, double now);
    void EndRound(long roundId, string reason);
}
