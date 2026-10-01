using System;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Runtime;
using EmergencyEvents.RoleVariants.Scps;
using Exiled.API.Enums;
using Exiled.API.Features;

namespace EmergencyEvents.RoleVariants.WorldEffects;

/// <summary>Room-scoped, owner-independent SCP-049 contamination.</summary>
public sealed class Scp049ContaminationEffect : IWorldEffect
{
    private readonly Room room;
    private readonly RoomVisualLeaseService visuals;
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Scp049ContaminationCadence cadence;
    private readonly double damagePerTick;
    private readonly Action<string, string> log;
    private bool cleaned;

    public Scp049ContaminationEffect(
        WorldEffectInstance instance,
        Room room,
        RoomVisualLeaseService visuals,
        Func<int, RoleFaction?> factionOverride,
        double tickIntervalSeconds,
        double damagePerTick,
        Action<string, string> log)
    {
        Instance = instance ?? throw new ArgumentNullException(nameof(instance));
        this.room = room ?? throw new ArgumentNullException(nameof(room));
        this.visuals = visuals ?? throw new ArgumentNullException(nameof(visuals));
        this.factionOverride = factionOverride ?? throw new ArgumentNullException(nameof(factionOverride));
        cadence = new Scp049ContaminationCadence(instance.StartedAt, tickIntervalSeconds);
        this.damagePerTick = damagePerTick;
        this.log = log ?? throw new ArgumentNullException(nameof(log));
    }

    public WorldEffectInstance Instance { get; }

    public void Tick(double now)
    {
        if (cleaned || !cadence.TryAdvance(now))
        {
            return;
        }
        foreach (Player player in room.Players)
        {
            if (player is null || !player.IsConnected || !player.IsAlive || !IsHostileHuman(player))
            {
                continue;
            }

            try
            {
                player.Hurt((float)damagePerTick, DamageType.Scp049, WorldEffectIds.Scp049Contamination);
            }
            catch (Exception exception)
            {
                log("WorldEffectDamageFailed", $"Instance={Instance.InstanceId};Player={player.Id};Reason={exception.GetType().Name}");
            }
        }
    }

    public void Cleanup(string reason)
    {
        if (cleaned)
        {
            return;
        }

        cleaned = true;
        visuals.Release(Instance.InstanceId);
        log("WorldEffectCleanup", $"Effect={Instance.EffectId};Instance={Instance.InstanceId};Room={Instance.Scope.ScopeId};Reason={reason}");
    }

    private bool IsHostileHuman(Player player)
    {
        if (string.Equals(player.Role.Type.ToString(), "Scp049", StringComparison.Ordinal)
            || string.Equals(player.Role.Type.ToString(), "Scp0492", StringComparison.Ordinal))
        {
            return false;
        }

        RoleFaction faction = FactionIdentity.Resolve(player.Role.Type.ToString(), factionOverride(player.Id));
        return Scp049ContaminationPolicy.CanDamageFaction(faction);
    }
}
