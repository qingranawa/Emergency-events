using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Definitions;
using Exiled.API.Extensions;
using Exiled.API.Enums;
using Exiled.API.Features;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Projects variant overhead info only to viewers allowed by faction policy.</summary>
public sealed class VariantBadgeService
{
    private readonly Func<int, RoleFaction?> factionOverride;
    private readonly Dictionary<int, VariantBadgeDefinition> targets = new Dictionary<int, VariantBadgeDefinition>();
    private readonly Dictionary<(int ViewerId, int TargetId), BadgeProjectionSnapshot> previousInfo = new Dictionary<(int, int), BadgeProjectionSnapshot>();
    private readonly HashSet<int> reportedListProjectionGaps = new HashSet<int>();

    public VariantBadgeService(Func<int, RoleFaction?>? factionOverride = null)
    {
        this.factionOverride = factionOverride ?? (_ => null);
    }

    public void Register(Player target, VariantBadgeDefinition badge)
    {
        if (target is null || badge is null)
        {
            return;
        }

        targets[target.Id] = badge;
        ProjectTarget(target);
        Log.Debug($"[EmergencyEvents][M07][BadgeRegistered] Player={target.Id};Text={badge.Text};Visibility={badge.Visibility};Overhead={badge.ShowOverhead};PlayerList={badge.ShowInPlayerList}");
    }

    public void RefreshAll()
    {
        ClearAllProjections();
        foreach (int targetId in targets.Keys.ToArray())
        {
            Player? target = GetPlayer(targetId);
            if (target is not null && target.IsConnected)
            {
                ProjectTarget(target);
            }
        }
    }

    public void Remove(int targetId)
    {
        RestoreForTarget(targetId);
        targets.Remove(targetId);
    }

    public void RemoveViewer(int viewerId)
    {
        foreach (var pair in previousInfo.Keys.Where(pair => pair.ViewerId == viewerId).ToArray())
        {
            RestorePair(pair.ViewerId, pair.TargetId);
        }
    }

    public void Clear()
    {
        ClearAllProjections();
        targets.Clear();
        reportedListProjectionGaps.Clear();
    }

    private void ProjectTarget(Player target)
    {
        if (!targets.TryGetValue(target.Id, out VariantBadgeDefinition? badge))
        {
            return;
        }

        string targetFactionRole = target.Role.Type.ToString();
        foreach (Player viewer in Player.Enumerable.Where(candidate => candidate.IsConnected))
        {
            bool isSelf = viewer.Id == target.Id;
            bool areAllies = FactionIdentity.AreAllies(
                viewer.Role.Type.ToString(), factionOverride(viewer.Id),
                targetFactionRole, factionOverride(target.Id));
            bool overhead = VariantBadgePolicy.ShouldShowOverhead(badge, isSelf, areAllies);
            bool playerList = VariantBadgePolicy.ShouldShowInPlayerList(badge, isSelf, areAllies);
            if (overhead)
            {
                var identity = (viewer.Id, target.Id);
                if (!previousInfo.ContainsKey(identity))
                {
                    previousInfo[identity] = new BadgeProjectionSnapshot(target.CustomInfo ?? string.Empty, (int)target.InfoArea);
                }

                try
                {
                    ApplyProjection(viewer, target, previousInfo[identity].Project(badge.Text, true, (int)PlayerInfoArea.CustomInfo));
                    Log.Debug($"[EmergencyEvents][M07][BadgeProjectionApplied] Viewer={viewer.Id};Target={target.Id}");
                }
                catch (Exception exception)
                {
                    Log.Warn($"[EmergencyEvents][M07][BadgeProjectionFailed] Viewer={viewer.Id};Target={target.Id};Reason={exception.GetType().Name}");
                }
            }
            else
            {
                RestorePair(viewer.Id, target.Id);
            }

            if (playerList && !reportedListProjectionGaps.Contains(target.Id))
            {
                // EXILED 9.14.2 only exposes viewer-local CustomInfo projection; it has
                // no separate player-list surface API. Phase 1 badges never request it.
                reportedListProjectionGaps.Add(target.Id);
                Log.Warn($"[EmergencyEvents][M07][BadgeProjectionUnavailable] Target={target.Id};Reason=PlayerListViewerProjectionNotExposedByExiled9142");
            }
        }
    }

    private static void ApplyProjection(Player viewer, Player target, BadgeProjectionSnapshot projection)
    {
        viewer.SetPlayerInfoForTargetOnly(target, projection.Text);
        viewer.SendFakeSyncVar(target.ReferenceHub.networkIdentity, typeof(NicknameSync),
            nameof(NicknameSync.Network_playerInfoToShow), (PlayerInfoArea)projection.Mask);
    }

    private void ClearAllProjections()
    {
        foreach (var pair in previousInfo.Keys.ToArray())
        {
            RestorePair(pair.ViewerId, pair.TargetId);
        }
    }

    private void RestoreForTarget(int targetId)
    {
        foreach (var pair in previousInfo.Keys.Where(pair => pair.TargetId == targetId).ToArray())
        {
            RestorePair(pair.ViewerId, pair.TargetId);
        }
    }

    private void RestorePair(int viewerId, int targetId)
    {
        var identity = (viewerId, targetId);
        if (!previousInfo.TryGetValue(identity, out BadgeProjectionSnapshot? original))
        {
            return;
        }

        Player? viewer = GetPlayer(viewerId);
        Player? target = GetPlayer(targetId);
        if (viewer is not null && viewer.IsConnected && target is not null && target.IsConnected)
        {
            try
            {
                ApplyProjection(viewer, target, original);
                Log.Debug($"[EmergencyEvents][M07][BadgeProjectionRestored] Viewer={viewerId};Target={targetId}");
            }
            catch (Exception exception)
            {
                Log.Warn($"[EmergencyEvents][M07][BadgeCleanupFailed] Viewer={viewerId};Target={targetId};Reason={exception.GetType().Name}");
            }
        }

        previousInfo.Remove(identity);
    }

    private static Player? GetPlayer(int id) => Player.Enumerable.FirstOrDefault(player => player.Id == id);
}
