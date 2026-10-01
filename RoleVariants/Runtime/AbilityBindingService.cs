using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Definitions;
using Exiled.API.Features;
using Exiled.API.Features.Core.UserSettings;
using MEC;
using UnityEngine;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>Per-player SSS bindings for the three stable active ability slots.</summary>
public sealed class AbilityBindingService
{
    private const float PollSeconds = 0.05f;
    private readonly Dictionary<int, PlayerBindings> bindings = new Dictionary<int, PlayerBindings>();
    private CoroutineHandle pollHandle;
    private bool pollRunning;
    private long pollGeneration;

    public void Bind(Player player, long roundId, IEnumerable<ActiveAbilitySlot> availableSlots, Action<Player, long, ActiveAbilitySlot> onPressed)
    {
        Unbind(player.Id);
        List<ActiveAbilitySlot> slots = availableSlots.Distinct().OrderBy(slot => slot).ToList();
        if (slots.Count == 0)
        {
            return;
        }

        Dictionary<ActiveAbilitySlot, KeybindSetting> settings = new Dictionary<ActiveAbilitySlot, KeybindSetting>();
        foreach (ActiveAbilitySlot slot in slots)
        {
            int slotNumber = (int)slot;
            int id = (int)(12000L + (Math.Abs((long)player.Id) % 700_000_000L) * 3L + slotNumber);
            KeyCode suggested = slot switch
            {
                ActiveAbilitySlot.ActiveSlot1 => KeyCode.Alpha1,
                ActiveAbilitySlot.ActiveSlot2 => KeyCode.Alpha2,
                ActiveAbilitySlot.ActiveSlot3 => KeyCode.Alpha3,
                _ => KeyCode.None,
            };
            settings[slot] = new KeybindSetting(
                id,
                $"Active Skill {slotNumber}",
                suggested,
                preventInteractionOnGUI: true,
                allowSpectatorTrigger: false,
                hintDescription: $"Emergency Events active ability slot {slotNumber}.",
                collectionId: 0,
                header: null,
                onChanged: null);
        }

        PlayerBindings playerBindings = new PlayerBindings(player, roundId, settings, onPressed);
        try
        {
            SettingBase.Register(player, settings.Values.Cast<SettingBase>());
            bindings[player.Id] = playerBindings;
        }
        catch (Exception exception)
        {
            try
            {
                SettingBase.Unregister(player, settings.Values.Cast<SettingBase>());
            }
            catch
            {
                // Keep the original registration failure as the actionable diagnostic.
            }

            Log.Warn($"[EmergencyEvents][M07][AbilityBindingUnavailable] Player={player.Id};RoundId={roundId};Reason={exception.GetType().Name}");
            return;
        }

        EnsurePollLoop();
    }

    public void Unbind(int playerId)
    {
        if (!bindings.TryGetValue(playerId, out PlayerBindings? playerBindings))
        {
            return;
        }

        if (playerBindings.Player.IsConnected)
        {
            try
            {
                SettingBase.Unregister(playerBindings.Player, playerBindings.Settings.Values.Cast<SettingBase>());
            }
            catch (Exception exception)
            {
                Log.Warn($"[EmergencyEvents][M07][AbilityBindingCleanupFailed] Player={playerId};RoundId={playerBindings.RoundId};Reason={exception.GetType().Name}");
            }
        }

        bindings.Remove(playerId);
        if (bindings.Count == 0 && pollRunning)
        {
            Timing.KillCoroutines(pollHandle);
            pollRunning = false;
            pollGeneration++;
        }
    }

    public string DescribeSlot(int playerId, ActiveAbilitySlot slot)
    {
        int slotNumber = (int)slot;
        if (!bindings.TryGetValue(playerId, out PlayerBindings? playerBindings)
            || !playerBindings.Settings.TryGetValue(slot, out KeybindSetting? setting))
        {
            return $"未绑定/槽位{slotNumber}";
        }

        string key = FormatKeyCode(setting.KeyCode);
        return $"{key}/槽位{slotNumber}";
    }

    public void Clear()
    {
        foreach (int playerId in bindings.Keys.ToArray())
        {
            Unbind(playerId);
        }
    }

    private void EnsurePollLoop()
    {
        if (pollRunning)
        {
            return;
        }

        pollRunning = true;
        long generation = ++pollGeneration;
        pollHandle = Timing.RunCoroutine(PollLoop(generation));
    }

    private IEnumerator<float> PollLoop(long generation)
    {
        while (pollRunning && generation == pollGeneration)
        {
            foreach (PlayerBindings playerBindings in bindings.Values.ToArray())
            {
                if (!playerBindings.Player.IsConnected)
                {
                    Unbind(playerBindings.Player.Id);
                    continue;
                }

                foreach (KeyValuePair<ActiveAbilitySlot, KeybindSetting> setting in playerBindings.Settings)
                {
                    try
                    {
                        bool pressed = setting.Value.IsPressed;
                        bool wasPressed = playerBindings.WasPressed.Contains(setting.Key);
                        if (pressed && !wasPressed)
                        {
                            playerBindings.OnPressed(playerBindings.Player, playerBindings.RoundId, setting.Key);
                        }

                        if (pressed)
                        {
                            playerBindings.WasPressed.Add(setting.Key);
                        }
                        else
                        {
                            playerBindings.WasPressed.Remove(setting.Key);
                        }
                    }
                    catch (Exception exception)
                    {
                        Log.Warn($"[EmergencyEvents][M07][AbilityInputFailed] Player={playerBindings.Player.Id};RoundId={playerBindings.RoundId};Slot={setting.Key};Reason={exception.GetType().Name}");
                    }
                }
            }

            yield return Timing.WaitForSeconds(PollSeconds);
        }
    }

    private static string FormatKeyCode(KeyCode keyCode)
    {
        string value = keyCode.ToString();
        if (value.StartsWith("Alpha", StringComparison.Ordinal) && value.Length == 6)
        {
            return value.Substring(5);
        }

        if (value.StartsWith("Keypad", StringComparison.Ordinal) && value.Length == 7)
        {
            return "Num" + value.Substring(6);
        }

        return keyCode == KeyCode.None ? "未绑定" : value;
    }

    private sealed class PlayerBindings
    {
        public PlayerBindings(
            Player player,
            long roundId,
            Dictionary<ActiveAbilitySlot, KeybindSetting> settings,
            Action<Player, long, ActiveAbilitySlot> onPressed)
        {
            Player = player;
            RoundId = roundId;
            Settings = settings;
            OnPressed = onPressed;
        }

        public Player Player { get; }
        public long RoundId { get; }
        public Dictionary<ActiveAbilitySlot, KeybindSetting> Settings { get; }
        public HashSet<ActiveAbilitySlot> WasPressed { get; } = new HashSet<ActiveAbilitySlot>();
        public Action<Player, long, ActiveAbilitySlot> OnPressed { get; }
    }
}
