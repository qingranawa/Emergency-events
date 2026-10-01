using System;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class CleanseRequest
{
    public CleanseRequest(
        long roundId,
        WorldEffectScope room,
        int? sourcePlayerId,
        string sourceAbilityId,
        WorldEffectTag allowedTags,
        string reason)
    {
        RoundId = roundId;
        Room = room ?? throw new ArgumentNullException(nameof(room));
        SourcePlayerId = sourcePlayerId;
        SourceAbilityId = sourceAbilityId ?? string.Empty;
        AllowedTags = allowedTags;
        Reason = reason ?? string.Empty;
    }

    public long RoundId { get; }
    public WorldEffectScope Room { get; }
    public int? SourcePlayerId { get; }
    public string SourceAbilityId { get; }
    public WorldEffectTag AllowedTags { get; }
    public string Reason { get; }
}
