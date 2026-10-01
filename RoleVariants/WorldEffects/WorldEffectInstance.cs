using System;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class WorldEffectInstance
{
    internal WorldEffectInstance(
        string effectId,
        string instanceId,
        long roundId,
        int? ownerPlayerId,
        string sourceVariantId,
        WorldEffectScope scope,
        WorldEffectTag tags,
        double startedAt,
        double? expiresAt,
        bool isCleanseable)
    {
        EffectId = effectId;
        InstanceId = instanceId;
        RoundId = roundId;
        OwnerPlayerId = ownerPlayerId;
        SourceVariantId = sourceVariantId;
        Scope = scope;
        Tags = tags;
        StartedAt = startedAt;
        ExpiresAt = expiresAt;
        IsCleanseable = isCleanseable;
        IsActive = true;
    }

    public string EffectId { get; }
    public string InstanceId { get; }
    public long RoundId { get; }
    public int? OwnerPlayerId { get; }
    public string SourceVariantId { get; }
    public WorldEffectScope Scope { get; }
    public WorldEffectTag Tags { get; }
    public double StartedAt { get; }
    public double? ExpiresAt { get; }
    public bool IsActive { get; private set; }
    public bool IsCleanseable { get; }
    public string? CleanupReason { get; private set; }

    internal void MarkCleaned(string reason)
    {
        IsActive = false;
        CleanupReason = reason;
    }
}
