using System;
using System.Collections.Generic;

namespace EmergencyEvents.RoundCore;

/// <summary>
/// 从合法 SCP 候选池随机生成开局角色。
/// 默认语义由调用方指定一个可重复角色；其他角色只会出现一次。
/// </summary>
public static class ScpRolePolicy
{
    public static List<T> BuildRoles<T>(
        int count,
        IReadOnlyList<T> pool,
        T repeatableRole,
        int maximumRepeatableCount,
        Random random)
    {
        if (count <= 0)
        {
            return new List<T>();
        }

        if (pool is null || pool.Count == 0)
        {
            throw new ArgumentException("SCP role pool cannot be empty.", nameof(pool));
        }

        if (maximumRepeatableCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maximumRepeatableCount), "Maximum repeatable count cannot be negative.");
        }

        if (random is null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        List<T> candidateTickets = new List<T>(pool.Count + maximumRepeatableCount);
        HashSet<T> seenNonRepeatableRoles = new HashSet<T>(comparer);
        bool containsRepeatableRole = false;
        foreach (T role in pool)
        {
            if (comparer.Equals(role, repeatableRole))
            {
                containsRepeatableRole = true;
                continue;
            }

            if (seenNonRepeatableRoles.Add(role))
            {
                candidateTickets.Add(role);
            }
        }

        if (!containsRepeatableRole)
        {
            throw new ArgumentException("The repeatable SCP role must be present in the role pool.", nameof(repeatableRole));
        }

        for (int index = 0; index < maximumRepeatableCount; index++)
        {
            candidateTickets.Add(repeatableRole);
        }

        if (count > candidateTickets.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(count), $"Requested {count} SCP roles, but the policy can provide at most {candidateTickets.Count}.");
        }

        List<T> roles = new List<T>(count);
        for (int index = 0; index < count; index++)
        {
            int selectedIndex = random.Next(candidateTickets.Count);
            roles.Add(candidateTickets[selectedIndex]);
            candidateTickets.RemoveAt(selectedIndex);
        }

        return roles;
    }
}
