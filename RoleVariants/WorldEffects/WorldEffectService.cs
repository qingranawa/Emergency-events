using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.WorldEffects;

public sealed class WorldEffectService : IWorldEffectService
{
    private readonly WorldEffectRegistry registry;
    private readonly Dictionary<string, RegisteredWorldEffect> active = new Dictionary<string, RegisteredWorldEffect>(StringComparer.Ordinal);
    private long nextInstanceId;

    public WorldEffectService(WorldEffectRegistry registry)
    {
        this.registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }

    public long CurrentRoundId { get; private set; }

    public int ActiveEffectCount => active.Count;

    public event Action<WorldEffectInstance>? EffectRegistered;

    public event Action<WorldEffectInstance, string>? EffectCleaned;

    public void BeginRound(long roundId)
    {
        if (roundId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roundId));
        }

        if (CurrentRoundId != 0)
        {
            EndRound(CurrentRoundId, "RuntimeReset");
        }

        CurrentRoundId = roundId;
        nextInstanceId = 0;
    }

    public bool TryRegister(
        long roundId,
        string effectId,
        WorldEffectScope scope,
        int? ownerPlayerId,
        string sourceVariantId,
        double now,
        double? expiresAt,
        out WorldEffectInstance? instance,
        out string reasonCode)
    {
        instance = null;
        if (roundId <= 0 || roundId != CurrentRoundId)
        {
            reasonCode = "InvalidRound";
            return false;
        }

        if (scope is null || string.IsNullOrWhiteSpace(effectId) || string.IsNullOrWhiteSpace(sourceVariantId)
            || double.IsNaN(now) || double.IsInfinity(now)
            || (expiresAt.HasValue && (double.IsNaN(expiresAt.Value) || double.IsInfinity(expiresAt.Value) || expiresAt.Value <= now)))
        {
            reasonCode = "InvalidDefinitionOrScope";
            return false;
        }

        if (!registry.TryGet(effectId, out WorldEffectDefinition? definition) || definition is null)
        {
            reasonCode = "DefinitionUnavailable";
            return false;
        }

        if (definition.UniquePerScope && active.Values.Any(entry =>
                entry.Instance.IsActive
                && entry.Instance.RoundId == roundId
                && string.Equals(entry.Instance.EffectId, definition.EffectId, StringComparison.Ordinal)
                && entry.Instance.Scope.Equals(scope)))
        {
            reasonCode = "DuplicateActiveEffect";
            return false;
        }

        string instanceId = $"m07:{roundId}:{++nextInstanceId}";
        WorldEffectInstance candidate = new WorldEffectInstance(
            definition.EffectId,
            instanceId,
            roundId,
            ownerPlayerId,
            sourceVariantId,
            scope,
            definition.Tags,
            now,
            expiresAt,
            definition.IsCleanseable);

        IWorldEffect behavior;
        try
        {
            behavior = definition.Factory(candidate);
        }
        catch
        {
            reasonCode = "EffectFactoryFailed";
            return false;
        }

        if (behavior is null || !ReferenceEquals(behavior.Instance, candidate))
        {
            reasonCode = "EffectFactoryInvalid";
            return false;
        }

        active.Add(instanceId, new RegisteredWorldEffect(candidate, behavior));
        instance = candidate;
        reasonCode = "Registered";
        EffectRegistered?.Invoke(candidate);
        return true;
    }

    public IReadOnlyList<WorldEffectInstance> GetEffects(WorldEffectScope room)
    {
        if (room is null)
        {
            return Array.Empty<WorldEffectInstance>();
        }

        return active.Values
            .Where(entry => entry.Instance.IsActive && entry.Instance.Scope.Equals(room))
            .Select(entry => entry.Instance)
            .OrderBy(instance => instance.InstanceId, StringComparer.Ordinal)
            .ToArray();
    }

    public IReadOnlyList<WorldEffectInstance> GetAllEffects()
    {
        return active.Values
            .Where(entry => entry.Instance.IsActive)
            .Select(entry => entry.Instance)
            .OrderBy(instance => instance.InstanceId, StringComparer.Ordinal)
            .ToArray();
    }

    public IReadOnlyList<WorldEffectInstance> GetEffects(WorldEffectScope room, WorldEffectTag tag)
    {
        if (tag == WorldEffectTag.None)
        {
            return Array.Empty<WorldEffectInstance>();
        }

        return GetEffects(room).Where(instance => (instance.Tags & tag) != 0).ToArray();
    }

    public IReadOnlyList<WorldEffectInstance> GetEffectsByOwner(int ownerPlayerId)
    {
        return active.Values
            .Where(entry => entry.Instance.IsActive && entry.Instance.OwnerPlayerId == ownerPlayerId)
            .Select(entry => entry.Instance)
            .OrderBy(instance => instance.InstanceId, StringComparer.Ordinal)
            .ToArray();
    }

    public bool TryGet(string instanceId, out WorldEffectInstance? instance)
    {
        if (active.TryGetValue(instanceId, out RegisteredWorldEffect? effect) && effect.Instance.IsActive)
        {
            instance = effect.Instance;
            return true;
        }

        instance = null;
        return false;
    }

    public CleanseResult TryCleanse(CleanseRequest request)
    {
        if (request is null
            || request.RoundId <= 0
            || request.RoundId != CurrentRoundId)
        {
            return new CleanseResult(CleanseStatus.InvalidRound, reasonCode: "InvalidRound");
        }

        if (string.IsNullOrWhiteSpace(request.SourceAbilityId) || request.AllowedTags == WorldEffectTag.None)
        {
            return new CleanseResult(CleanseStatus.InvalidSource, reasonCode: "InvalidSource");
        }

        RegisteredWorldEffect[] matches = active.Values
            .Where(entry => entry.Instance.IsActive
                && entry.Instance.RoundId == request.RoundId
                && entry.Instance.Scope.Equals(request.Room)
                && (entry.Instance.Tags & request.AllowedTags) != 0)
            .OrderBy(entry => entry.Instance.InstanceId, StringComparer.Ordinal)
            .ToArray();

        if (matches.Length == 0)
        {
            return new CleanseResult(CleanseStatus.NoMatchingEffect, reasonCode: "NoMatchingEffect");
        }

        RegisteredWorldEffect[] cleanseable = matches.Where(entry => entry.Instance.IsCleanseable).ToArray();
        if (cleanseable.Length == 0)
        {
            return new CleanseResult(CleanseStatus.NotCleanseable, reasonCode: "NotCleanseable");
        }

        List<string> cleansedEffectIds = new List<string>();
        List<string> cleansedInstanceIds = new List<string>();
        bool failed = false;
        foreach (RegisteredWorldEffect effect in cleanseable)
        {
            string reason = $"Cleansed:{request.Reason}";
            try
            {
                effect.Behavior.Cleanup(reason);
                effect.Instance.MarkCleaned(reason);
                active.Remove(effect.Instance.InstanceId);
                cleansedEffectIds.Add(effect.Instance.EffectId);
                cleansedInstanceIds.Add(effect.Instance.InstanceId);
                EffectCleaned?.Invoke(effect.Instance, reason);
            }
            catch
            {
                failed = true;
            }
        }

        CleanseStatus status = cleansedInstanceIds.Count > 0
            ? CleanseStatus.Success
            : failed ? CleanseStatus.Failed : CleanseStatus.NotCleanseable;
        return new CleanseResult(status, cleansedEffectIds.AsReadOnly(), cleansedInstanceIds.AsReadOnly(), status.ToString());
    }

    public void Tick(long roundId, double now)
    {
        if (roundId <= 0 || roundId != CurrentRoundId)
        {
            return;
        }

        foreach (RegisteredWorldEffect effect in active.Values.ToArray())
        {
            if (!effect.Instance.IsActive || effect.Instance.RoundId != roundId)
            {
                continue;
            }

            if (effect.Instance.ExpiresAt.HasValue && now >= effect.Instance.ExpiresAt.Value)
            {
                Cleanup(effect, WorldEffectCleanupKind.Expired.ToString(), forceRemove: true);
                continue;
            }

            try
            {
                effect.Behavior.Tick(now);
            }
            catch
            {
                Cleanup(effect, WorldEffectCleanupKind.TickFailed.ToString(), forceRemove: true);
            }
        }
    }

    public void EndRound(long roundId, string reason)
    {
        if (CurrentRoundId == 0 || roundId != CurrentRoundId)
        {
            return;
        }

        string cleanupReason = string.IsNullOrWhiteSpace(reason) ? WorldEffectCleanupKind.RoundEnd.ToString() : reason.Trim();
        foreach (RegisteredWorldEffect effect in active.Values.ToArray())
        {
            Cleanup(effect, cleanupReason, forceRemove: true);
        }

        active.Clear();
        CurrentRoundId = 0;
        nextInstanceId = 0;
    }

    private void Cleanup(RegisteredWorldEffect effect, string reason, bool forceRemove)
    {
        if (!effect.Instance.IsActive)
        {
            active.Remove(effect.Instance.InstanceId);
            return;
        }

        try
        {
            effect.Behavior.Cleanup(reason);
            effect.Instance.MarkCleaned(reason);
            active.Remove(effect.Instance.InstanceId);
            EffectCleaned?.Invoke(effect.Instance, reason);
        }
        catch
        {
            if (forceRemove)
            {
                effect.Instance.MarkCleaned(reason);
                active.Remove(effect.Instance.InstanceId);
            }
        }
    }

    private sealed class RegisteredWorldEffect
    {
        public RegisteredWorldEffect(WorldEffectInstance instance, IWorldEffect behavior)
        {
            Instance = instance;
            Behavior = behavior;
        }

        public WorldEffectInstance Instance { get; }
        public IWorldEffect Behavior { get; }
    }
}
