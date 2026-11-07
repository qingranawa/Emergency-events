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
    private readonly Func<bool> diagnosticsEnabled;
    private readonly Dictionary<int, VariantBadgeDefinition> targets = new Dictionary<int, VariantBadgeDefinition>();
    private readonly Dictionary<int, Player> targetSessions = new Dictionary<int, Player>();
    private readonly Dictionary<(int ViewerId, int TargetId), (Player Viewer, Player Target)> sessions = new Dictionary<(int, int), (Player, Player)>();
    private readonly Dictionary<(int ViewerId, int TargetId), BadgeProjectionSnapshot> previousInfo = new Dictionary<(int, int), BadgeProjectionSnapshot>();
    private readonly Dictionary<(int ViewerId,int TargetId),BadgeProjectionSnapshot> appliedInfo = new Dictionary<(int,int),BadgeProjectionSnapshot>();
    private readonly HashSet<(int ViewerId, int TargetId)> pendingRestores = new HashSet<(int, int)>();
    private readonly HashSet<int> reportedListProjectionGaps = new HashSet<int>();

    public VariantBadgeService(Func<int, RoleFaction?>? factionOverride = null,Func<bool>? diagnosticsEnabled = null)
    {
        this.factionOverride = factionOverride ?? (_ => null);
        this.diagnosticsEnabled=diagnosticsEnabled ?? (()=>false);
    }

    public void Register(Player target, VariantBadgeDefinition badge)
    {
        if (target is null || badge is null)
        {
            return;
        }

        if (targetSessions.TryGetValue(target.Id, out Player? previousTarget) && !ReferenceEquals(previousTarget, target)) Remove(target.Id);
        targets[target.Id] = badge;
        targetSessions[target.Id] = target;
        ProjectTarget(target);
        Log.Debug($"[EmergencyEvents][M07][BadgeRegistered] Player={target.Id};Text={badge.Text};Visibility={badge.Visibility};Overhead={badge.ShowOverhead};PlayerList={badge.ShowInPlayerList}");
    }

    public void RefreshAll()
    {
        foreach (var pair in pendingRestores.ToArray()) RestorePair(pair.ViewerId, pair.TargetId);
        foreach (int targetId in targets.Keys.ToArray())
        {
            Player? target = GetPlayer(targetId);
            if (target is not null && target.IsConnected && targetSessions.TryGetValue(targetId, out Player? session) && ReferenceEquals(target, session))
            {
                ProjectTarget(target);
            }
            else
            {
                Remove(targetId);
            }
        }
    }

    public void Remove(int targetId)
    {
        RestoreForTarget(targetId);
        targets.Remove(targetId);
        targetSessions.Remove(targetId);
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
        targetSessions.Clear();
        reportedListProjectionGaps.Clear();
    }

    public IReadOnlyList<string> GetDiagnostics(int targetId)
    {
        Player? target=GetPlayer(targetId);
        if (target is null) return new[]{"BadgeTarget=Disconnected"};
        targets.TryGetValue(targetId,out VariantBadgeDefinition? badge);
        return Player.Enumerable.Where(v=>v.IsConnected).OrderBy(v=>v.Id).Select(viewer=>
        {
            bool allies=FactionIdentity.AreAllies(viewer.Role.Type.ToString(),factionOverride(viewer.Id),target.Role.Type.ToString(),factionOverride(target.Id));
            bool expected=badge is not null && VariantBadgePolicy.ShouldShowOverhead(badge,viewer.Id==targetId,allies);
            bool applied=appliedInfo.TryGetValue((viewer.Id,targetId),out BadgeProjectionSnapshot? projected);
            int mask=projected?.Mask ?? (int)target.InfoArea;
            string info=(projected?.Text ?? target.CustomInfo ?? string.Empty).Replace("\n"," ").Replace("\r"," ");
            if (info.Length>80) info=info.Substring(0,80);
            return $"BadgeViewer={viewer.Id};Target={targetId};Expected={expected};Policy={badge?.Visibility.ToString() ?? "NONE"};Self={viewer.Id==targetId};Allies={allies};ProjectedByM07={applied};ProjectedCustomInfo={info};CustomInfoFlag={(mask & (int)PlayerInfoArea.CustomInfo)!=0};RankUntouchedByM07=true;ClientReceipt=Unverified";
        }).ToArray();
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
                if (pendingRestores.Contains(identity))
                {
                    RestorePair(viewer.Id, target.Id);
                    if (pendingRestores.Contains(identity)) continue;
                }
                if (sessions.TryGetValue(identity, out var existing) && (!ReferenceEquals(existing.Viewer, viewer) || !ReferenceEquals(existing.Target, target)))
                {
                    previousInfo.Remove(identity);
                    appliedInfo.Remove(identity);
                    sessions.Remove(identity);
                }
                if (!previousInfo.ContainsKey(identity))
                {
                    previousInfo[identity] = new BadgeProjectionSnapshot(target.CustomInfo ?? string.Empty, (int)target.InfoArea);
                    sessions[identity] = (viewer, target);
                }

                try
                {
                    BadgeProjectionSnapshot projected=new BadgeProjectionSnapshot(target.CustomInfo ?? string.Empty, (int)target.InfoArea).Project(badge.Text,true,(int)PlayerInfoArea.CustomInfo);
                    if (!appliedInfo.TryGetValue(identity, out BadgeProjectionSnapshot? prior)
                        || prior.Text != projected.Text || prior.Mask != projected.Mask)
                    {
                        ApplyProjection(viewer,target,projected);
                        appliedInfo[identity]=projected;
                        if (diagnosticsEnabled()) Log.Debug($"[EmergencyEvents][M07][BadgeProjectionApplied] Viewer={viewer.Id};Target={target.Id}");
                    }
                }
                catch (Exception exception)
                {
                    appliedInfo.Remove(identity);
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
        if (viewer is not null && viewer.IsConnected && target is not null && target.IsConnected
            && sessions.TryGetValue(identity, out var session) && ReferenceEquals(viewer, session.Viewer) && ReferenceEquals(target, session.Target))
        {
            try
            {
                ApplyProjection(viewer, target, new BadgeProjectionSnapshot(target.CustomInfo ?? string.Empty, (int)target.InfoArea));
                Log.Debug($"[EmergencyEvents][M07][BadgeProjectionRestored] Viewer={viewerId};Target={targetId}");
            }
            catch (Exception exception)
            {
                Log.Warn($"[EmergencyEvents][M07][BadgeCleanupFailed] Viewer={viewerId};Target={targetId};Reason={exception.GetType().Name}");
                pendingRestores.Add(identity);
                return;
            }
        }

        previousInfo.Remove(identity);
        appliedInfo.Remove(identity);
        sessions.Remove(identity);
        pendingRestores.Remove(identity);
    }

    private static Player? GetPlayer(int id) => Player.Enumerable.FirstOrDefault(player => player.Id == id);
}
