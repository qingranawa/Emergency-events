using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using Exiled.API.Features;
using Exiled.API.Features.Core.UserSettings;
using UnityEngine;
using UserSettings.ServerSpecific;

namespace EmergencyEvents.RoleVariants.Runtime;

/// <summary>One plugin-lifetime definition set; per-player received input and visibility.</summary>
public sealed class AbilityBindingService : IDisposable
{
    private readonly Dictionary<int, PlayerBindings> bindings = new Dictionary<int, PlayerBindings>();
    private readonly AbilityInputEdges edges = new AbilityInputEdges();
    private readonly HeaderSetting header = new HeaderSetting(AbilitySlotSettings.HeaderId, AbilitySlotSettings.HeaderLabel);
    private readonly Dictionary<ActiveAbilitySlot, KeybindSetting> definitions = new Dictionary<ActiveAbilitySlot, KeybindSetting>();
    private SettingBase[] registered = Array.Empty<SettingBase>();
    private bool disposed;
    public Action<int,long,int,ActiveAbilitySlot,double>? InputObserved { get; set; }

    public AbilityBindingService()
    {
        // 9.14.2 Unregister removes native definitions but retains SettingBase.List.
        // Remove only our prior definitions, so reload cannot dispatch to a stale callback.
        SettingBase[] stale = SettingBase.List.Where(IsM07Definition).ToArray();
        if (stale.Length > 0)
        {
            SettingBase.Unregister(_ => false, stale);
            RemoveDefinitions(stale);
        }
        if ((ServerSpecificSettingsSync.DefinedSettings ?? Array.Empty<ServerSpecificSettingBase>())
            .Any(setting => setting.SettingId >= AbilitySlotSettings.HeaderId && setting.SettingId <= AbilitySlotSettings.HeaderId + 3))
        {
            Log.Warn("[EmergencyEvents][M07][AbilityBindingUnavailable] Reason=StableSettingIdConflict");
            disposed = true;
            return;
        }
        foreach (ActiveAbilitySlot slot in Enum.GetValues(typeof(ActiveAbilitySlot)))
        {
            definitions[slot] = new KeybindSetting(AbilitySlotSettings.Id(slot), AbilitySlotSettings.Label(slot),
                (KeyCode)((int)KeyCode.Alpha1 + (int)slot - 1), preventInteractionOnGUI: true,
                allowSpectatorTrigger: false, hintDescription: AbilitySlotSettings.Description(slot),
                collectionId: 0, header: header, onChanged: null);
        }
        registered = SettingBase.Register(definitions.Values.Cast<SettingBase>(), _ => false).ToArray();
        ServerSpecificSettingsSync.ServerOnSettingValueReceived += HandleNativeReceived;
    }

    public void Bind(Player player, long roundId, IEnumerable<ActiveAbilitySlot> availableSlots, Action<Player, long, ActiveAbilitySlot> onPressed)
    {
        AbilitySlotSettings.RequireAvailable(!disposed);
        ActiveAbilitySlot[] slots = availableSlots.Distinct().OrderBy(slot => slot).ToArray();
        edges.Bind(player.Id, roundId, slots);
        bindings.Remove(player.Id);
        if (slots.Length > 0) bindings[player.Id] = new PlayerBindings(player, roundId, slots, onPressed);
        AbilitySlotSettings.RequireAvailable(RefreshClient(player));
        Log.Debug($"[EmergencyEvents][M07][AbilityBindingRegistered] Player={player.Id};RoundId={roundId};Slots={slots.Length}");
    }

    private void HandleNativeReceived(ReferenceHub hub, ServerSpecificSettingBase received)
    {
        // EXILED 9.14.2 skips OnChanged for the first keybind response.
        // The official native received event includes that response and its actual
        // pressed state. Use one input route, with per-player/slot rising edges.
        if (disposed || hub.IsHost || received is not SSKeybindSetting
            || !AbilitySlotSettings.TrySlot(received.SettingId, out _)) return;
        Player? player = Player.Get(hub);
        if (player is not null) HandleReceived(player, SettingBase.Create(received));
    }

    private void HandleReceived(Player player, SettingBase receivedSetting)
    {
        if (disposed || !player.IsConnected || !player.IsAlive || receivedSetting is not KeybindSetting received
            || !bindings.TryGetValue(player.Id, out PlayerBindings? binding)
            || !ReferenceEquals(player, binding.Player)
            || !AbilitySlotSettings.TrySlot(received.Id, out ActiveAbilitySlot slot)
            || !edges.Receive(player.Id, binding.RoundId, received.Id, received.IsPressed)) return;
        try
        {
            Log.Debug($"[EmergencyEvents][M07][AbilityBindingInput] Player={player.Id};RoundId={binding.RoundId};Slot={slot}");
            InputObserved?.Invoke(player.Id,binding.RoundId,received.Id,slot,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/1000d);
            binding.OnPressed(player, binding.RoundId, slot);
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][M07][AbilityBindingUnavailable] Player={player.Id};Reason={exception.GetType().Name}");
        }
    }

    public bool RefreshClient(Player player)
    {
        if (disposed || !player.IsConnected) return false;
        try
        {
            // Explicit send is a complete client list. Preserve every other plugin definition.
            IEnumerable<ServerSpecificSettingBase> settings = (ServerSpecificSettingsSync.DefinedSettings ?? Array.Empty<ServerSpecificSettingBase>())
                .Where(setting => !registered.Any(owned => ReferenceEquals(owned.Base, setting)));
            if (bindings.TryGetValue(player.Id, out PlayerBindings? binding))
                settings = settings.Concat(new ServerSpecificSettingBase[] { header.Base }).Concat(binding.Slots.Select(slot => definitions[slot].Base));
            ServerSpecificSettingsSync.SendToPlayer(player.ReferenceHub, settings.ToArray());
            return true;
        }
        catch (Exception exception)
        {
            Log.Warn($"[EmergencyEvents][M07][AbilityBindingUnavailable] Player={player.Id};Reason={exception.GetType().Name}");
            return false;
        }
    }

    public void Unbind(int playerId)
    {
        edges.Unbind(playerId);
        if (!bindings.TryGetValue(playerId, out PlayerBindings? binding)) return;
        bindings.Remove(playerId);
        RefreshClient(binding.Player);
    }

    // EXILED exposes SuggestedKey, not the user's configured key. Use a truthful slot label.
    public string DescribeSlot(int playerId, ActiveAbilitySlot slot) => $"A{(int)slot}";

    public void Clear()
    {
        foreach (int id in bindings.Keys.ToArray()) Unbind(id);
        edges.Clear();
    }

    public void Dispose()
    {
        if (disposed) return;
        Clear();
        disposed = true;
        ServerSpecificSettingsSync.ServerOnSettingValueReceived -= HandleNativeReceived;
        foreach (SettingBase setting in registered) setting.OnChanged = null!;
        SettingBase.Unregister(_ => false, registered);
        RemoveDefinitions(registered);
        registered = Array.Empty<SettingBase>();
    }

    private static bool IsM07Definition(SettingBase setting) =>
        (setting is HeaderSetting && setting.Id == AbilitySlotSettings.HeaderId && setting.Label == AbilitySlotSettings.HeaderLabel)
        || (setting is KeybindSetting && Enumerable.Range(1, 3).Any(slot => setting.Label == $"Active Skill {slot}"
            && setting.HintDescription == $"Emergency Events active ability slot {slot}."))
        || (setting is KeybindSetting && AbilitySlotSettings.TrySlot(setting.Id, out ActiveAbilitySlot slot)
            && setting.Label == AbilitySlotSettings.Label(slot) && setting.Header?.Label == AbilitySlotSettings.HeaderLabel);

    private static void RemoveDefinitions(IEnumerable<SettingBase> owned)
    {
        // This public collection is backed by List<SettingBase> in EXILED 9.14.2.
        // No reflection and no deletion of unrelated definitions or player received values.
        if (SettingBase.List is ICollection<SettingBase> registry)
            foreach (SettingBase setting in owned) registry.Remove(setting);
    }

    private sealed class PlayerBindings
    {
        public PlayerBindings(Player player, long roundId, ActiveAbilitySlot[] slots, Action<Player, long, ActiveAbilitySlot> onPressed)
        { Player = player; RoundId = roundId; Slots = slots; OnPressed = onPressed; }
        public Player Player { get; }
        public long RoundId { get; }
        public ActiveAbilitySlot[] Slots { get; }
        public Action<Player, long, ActiveAbilitySlot> OnPressed { get; }
    }
}
