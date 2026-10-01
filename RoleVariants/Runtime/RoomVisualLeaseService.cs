using System;
using System.Collections.Generic;
using EmergencyEvents.RoleVariants.Scps;
using Exiled.API.Features;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Restores room lighting only while the M07-applied color remains current.</summary>
public sealed class RoomVisualLeaseService
{
    private readonly Dictionary<string, Lease> leases = new Dictionary<string, Lease>(StringComparer.Ordinal);

    public int LeaseCount => leases.Count;

    public bool TryAcquire(string sourceId, Room room, Color color)
    {
        if (string.IsNullOrWhiteSpace(sourceId) || room is null)
        {
            return false;
        }

        if (leases.ContainsKey(sourceId))
        {
            return true;
        }

        Color previous = Color.clear;
        bool hasPrevious = false;
        try
        {
            if (room.RoomLightController is null)
            {
                return false;
            }

            previous = room.Color;
            hasPrevious = true;
            if (previous == Color.clear)
            {
                return false;
            }

            room.Color = color;
            if (room.Color == Color.clear)
            {
                room.Color = previous;
                return false;
            }

            leases.Add(sourceId, new Lease(room, previous, color));
            return true;
        }
        catch
        {
            if (hasPrevious)
            {
                try
                {
                    room.Color = previous;
                }
                catch
                {
                    // The visual is optional; contamination gameplay remains active.
                }
            }

            return false;
        }
    }

    public void Release(string sourceId)
    {
        if (!leases.TryGetValue(sourceId, out Lease? lease))
        {
            return;
        }

        leases.Remove(sourceId);
        try
        {
            if (lease.Room.RoomLightController is not null && RoomVisualLeasePolicy.ShouldRestore(lease.Room.Color, lease.Applied))
            {
                lease.Room.Color = lease.Previous;
            }
        }
        catch
        {
            // A missing or replaced room controller cannot invalidate effect cleanup.
        }
    }

    public void Clear()
    {
        foreach (string sourceId in new List<string>(leases.Keys))
        {
            Release(sourceId);
        }
    }

    private sealed class Lease
    {
        public Lease(Room room, Color previous, Color applied)
        {
            Room = room;
            Previous = previous;
            Applied = applied;
        }

        public Room Room { get; }
        public Color Previous { get; }
        public Color Applied { get; }
    }
}
