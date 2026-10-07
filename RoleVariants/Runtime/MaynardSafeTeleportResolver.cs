using System;
using System.Linq;
using EmergencyEvents.RoleVariants.Validation;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using UnityEngine;
namespace EmergencyEvents.RoleVariants.Runtime;
/// <summary>Bounded, deterministic ground/capsule probes on activation; never a room-center fallback.</summary>
internal static class MaynardSafeTeleportResolver
{
    public static bool TryResolve(Player player,Room room,out Vector3 point,out string report)
    {
        point=default;
        report="Reason=CapsuleUnavailable";
        CharacterController? capsule=player.ReferenceHub.GetComponentInChildren<CharacterController>();
        if (capsule is null || !capsule.enabled) return false;
        float height=capsule.height*Math.Abs(capsule.transform.lossyScale.y);
        float radius=capsule.radius*Math.Max(Math.Abs(capsule.transform.lossyScale.x),Math.Abs(capsule.transform.lossyScale.z));
        if (radius<=0 || height<radius*2) return false;
        Vector3 centerOffset=capsule.transform.TransformPoint(capsule.center)-player.Position;
        Vector3[] offsets={Vector3.zero,new Vector3(2,0,0),new Vector3(-2,0,0),new Vector3(0,0,2),new Vector3(0,0,-2),new Vector3(2,0,2),new Vector3(-2,0,2),new Vector3(2,0,-2),new Vector3(-2,0,-2)};
        Door[] doors=room.Doors.OrderBy(d=>Vector3.Distance(room.Position,d.Position)).Take(4).ToArray();
        if (doors.Length==0) { report="Reason=NoRoomDoorApproach"; return false; }
        // Door thresholds are known room-entry anchors; validate a small inward offset first.
        var doorCandidates=doors.Select(d=>d.Position+(room.Position-d.Position).normalized*1.5f);
        string last="Reason=NoSafeCandidate";
        Vector3 resolved=default;
        bool success=SafeTeleportPolicy.TrySelect(doorCandidates.Concat(offsets.Select(room.WorldPosition)),candidate =>
        {
            Vector3 start=candidate+Vector3.up*3f;
            RaycastHit[] hits=Physics.RaycastAll(start,Vector3.down,6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));
            RaycastHit? ground=hits.Where(h=>h.collider is not null && !h.collider.isTrigger && h.collider.GetComponentInParent<ReferenceHub>() is null).Select(h=>(RaycastHit?)h).FirstOrDefault();
            if (!ground.HasValue) { last=$"Candidate={candidate};Ground=false"; return false; }
            RaycastHit hit=ground.Value;
            Vector3 center=hit.point+Vector3.up*(height/2f+0.08f);
            Vector3 target=center-centerOffset;
            float halfSegment=height/2f-radius;
            bool overlap=Physics.OverlapCapsule(center+Vector3.up*halfSegment,center-Vector3.up*halfSegment,radius,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                .Any(c=>c is not null && c.GetComponentInParent<ReferenceHub>()!=player.ReferenceHub);
            bool sameRoom=Room.Get(target)==room && Room.Get(hit.point+Vector3.up*0.1f)==room;
            bool clearApproach=false;
            if (!overlap && sameRoom)
                foreach (Door door in doors)
                {
                    Vector3 direction=door.Position-center;
                    direction.y=0;
                    float length=direction.magnitude;
                    // Stop before the closed door plane; a door may itself be opened later.
                    float approachLength=Math.Max(0,length-radius-0.35f);
                    if (approachLength<=0.05f) { clearApproach=true; break; }
                    bool blocked=Physics.CapsuleCastAll(center+Vector3.up*halfSegment,center-Vector3.up*halfSegment,radius,
                        direction/length,approachLength,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                        .Any(h=>h.collider is not null && h.collider.GetComponentInParent<ReferenceHub>()!=player.ReferenceHub);
                    if (!blocked) { clearApproach=true; break; }
                }
            last=$"Candidate={candidate};Resolved={target};GroundDistance={hit.distance:0.###};NormalY={hit.normal.y:0.###};Overlap={overlap};SameRoom={sameRoom};ClearDoorApproach={clearApproach}";
            if (!SafeTeleportPolicy.Accept(true,hit.normal.y,hit.distance,overlap,sameRoom,clearApproach)) return false;
            resolved=target;
            return true;
        },out _);
        point=resolved;
        report=last;
        return success;
    }
}
