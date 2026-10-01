using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public enum CleanseStatus
{
    Success,
    NoMatchingEffect,
    NotCleanseable,
    InvalidRound,
    InvalidSource,
    Failed,
}

public sealed class CleanseResult
{
    public CleanseResult(CleanseStatus status, IReadOnlyList<string>? cleansedEffectIds = null, IReadOnlyList<string>? cleansedInstanceIds = null, string reasonCode = "")
    {
        Status = status;
        CleansedEffectIds = cleansedEffectIds ?? Array.Empty<string>();
        CleansedInstanceIds = cleansedInstanceIds ?? Array.Empty<string>();
        ReasonCode = reasonCode;
    }

    public CleanseStatus Status { get; }
    public bool Success => Status == CleanseStatus.Success;
    public IReadOnlyList<string> CleansedEffectIds { get; }
    public IReadOnlyList<string> CleansedInstanceIds { get; }
    public string ReasonCode { get; }
}
