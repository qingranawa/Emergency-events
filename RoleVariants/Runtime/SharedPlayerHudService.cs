using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Features;
using MEC;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Only runtime owner of Player.ShowHint. Feature modules submit fragments.</summary>
public sealed class SharedPlayerHudService
{
    private const float RefreshSeconds = 1f;
    private readonly SharedHudComposer composer = new SharedHudComposer();
    private CoroutineHandle refreshHandle;
    private bool isRunning;
    private long loopGeneration;

    public void Start()
    {
        if (isRunning)
        {
            return;
        }

        isRunning = true;
        long generation = ++loopGeneration;
        refreshHandle = Timing.RunCoroutine(RefreshLoop(generation));
    }

    public void Stop()
    {
        if (isRunning)
        {
            Timing.KillCoroutines(refreshHandle);
        }

        isRunning = false;
        loopGeneration++;
        composer.ClearOwner("M07");
        composer.ClearOwner("M06.O4");
        foreach (Player player in Player.Enumerable.Where(candidate => candidate.IsConnected).ToArray())
        {
            RenderPlayer(player, Now);
        }
    }

    public void Publish(
        int playerId,
        string owner,
        string key,
        PlayerHudChannel channel,
        string text,
        int priority,
        double? durationSeconds = null)
    {
        double? expiresAt = durationSeconds.HasValue ? Now + Math.Max(0d, durationSeconds.Value) : null;
        composer.Upsert(playerId, new HudFragment(owner, key, channel, text, priority, expiresAt));
        Player? player = FindPlayer(playerId);
        if (player is not null && player.IsConnected)
        {
            RenderPlayer(player, Now);
        }
    }

    public void Clear(int playerId, string owner, string? key = null)
    {
        composer.Clear(playerId, owner, key);
        Player? player = FindPlayer(playerId);
        if (player is not null && player.IsConnected)
        {
            RenderPlayer(player, Now);
        }
    }

    public void ClearOwner(string owner)
    {
        composer.ClearOwner(owner);
        double now = Now;
        foreach (Player player in Player.Enumerable.Where(candidate => candidate.IsConnected).ToArray())
        {
            RenderPlayer(player, now);
        }
    }

    public string Render(int playerId) => composer.Render(playerId, Now);

    private IEnumerator<float> RefreshLoop(long generation)
    {
        while (isRunning && generation == loopGeneration)
        {
            double now = Now;
            foreach (Player player in Player.Enumerable.Where(candidate => candidate.IsConnected).ToArray())
            {
                RenderPlayer(player, now, clearWhenEmpty: false);
            }

            yield return Timing.WaitForSeconds(RefreshSeconds);
        }
    }

    private void RenderPlayer(Player player, double now, bool clearWhenEmpty = true)
    {
        string rendered = composer.Render(player.Id, now);
        if (!clearWhenEmpty && string.IsNullOrWhiteSpace(rendered))
        {
            return;
        }

        try
        {
            player.ShowHint(rendered, RefreshSeconds + 0.25f);
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][SharedHUD][HintRenderFailed] Player={player.Id};Reason={exception.GetType().Name}");
        }
    }

    private static Player? FindPlayer(int playerId) => Player.Enumerable.FirstOrDefault(player => player.Id == playerId);

    private static double Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000d;
}
