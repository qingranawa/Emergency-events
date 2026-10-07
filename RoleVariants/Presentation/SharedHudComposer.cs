using System;
using System.Collections.Generic;
using System.Linq;

namespace EmergencyEvents.RoleVariants.Presentation;

public enum PlayerHudChannel
{
    RoleIdentity,
    ActiveAbilities,
    Warning,
    Event,
    Crisis,
    Debug,
}

public sealed class HudFragment
{
    public HudFragment(string owner, string key, PlayerHudChannel channel, string text, int priority, double? expiresAt)
    {
        Owner = owner;
        Key = key;
        Channel = channel;
        Text = text ?? string.Empty;
        Priority = priority;
        ExpiresAt = expiresAt;
    }

    public string Owner { get; }
    public string Key { get; }
    public PlayerHudChannel Channel { get; }
    public string Text { get; }
    public int Priority { get; }
    public double? ExpiresAt { get; }
}

/// <summary>Composes independently owned player text into one rendered Hint.</summary>
public sealed class SharedHudComposer
{
    private readonly Dictionary<(int PlayerId, string Owner, string Key), HudFragment> fragments =
        new Dictionary<(int PlayerId, string Owner, string Key), HudFragment>();

    public void Upsert(int playerId, HudFragment fragment)
    {
        fragments[(playerId, fragment.Owner, fragment.Key)] = fragment;
    }

    public void Clear(int playerId, string owner, string? key = null)
    {
        foreach (var identity in fragments.Keys
            .Where(identity => identity.PlayerId == playerId
                && string.Equals(identity.Owner, owner, StringComparison.Ordinal)
                && (key is null || string.Equals(identity.Key, key, StringComparison.Ordinal)))
            .ToArray())
        {
            fragments.Remove(identity);
        }
    }

    public void ClearOwner(string owner)
    {
        foreach (var identity in fragments.Keys
            .Where(identity => string.Equals(identity.Owner, owner, StringComparison.Ordinal))
            .ToArray())
        {
            fragments.Remove(identity);
        }
    }

    public IReadOnlyList<HudFragment> SnapshotFragments(int playerId,double now) => fragments.Where(p=>p.Key.PlayerId==playerId && (!p.Value.ExpiresAt.HasValue || p.Value.ExpiresAt.Value>now))
        .Select(p=>p.Value).OrderByDescending(p=>p.Priority).ThenBy(p=>p.Channel).ThenBy(p=>p.Owner,StringComparer.Ordinal).ThenBy(p=>p.Key,StringComparer.Ordinal).ToArray();

    public IReadOnlyList<HudFragment> GetFragments(int playerId, double now)
    {
        RemoveExpired(now);
        return fragments
            .Where(pair => pair.Key.PlayerId == playerId)
            .Select(pair => pair.Value)
            .OrderByDescending(fragment => fragment.Priority)
            .ThenBy(fragment => fragment.Channel)
            .ThenBy(fragment => fragment.Owner, StringComparer.Ordinal)
            .ThenBy(fragment => fragment.Key, StringComparer.Ordinal)
            .ToArray();
    }

    public string Render(int playerId, double now)
    {
        return string.Join("\n", GetFragments(playerId, now).Select(fragment => fragment.Text).Where(text => !string.IsNullOrWhiteSpace(text)));
    }

    public void RemoveExpired(double now)
    {
        foreach (var identity in fragments
            .Where(pair => pair.Value.ExpiresAt.HasValue && pair.Value.ExpiresAt.Value <= now)
            .Select(pair => pair.Key)
            .ToArray())
        {
            fragments.Remove(identity);
        }
    }
}
