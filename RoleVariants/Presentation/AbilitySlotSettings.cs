using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Definitions;

namespace EmergencyEvents.RoleVariants.Presentation;

/// <summary>Persistent client IDs. Never derive these from player, role or round IDs.</summary>
public static class AbilitySlotSettings
{
    public const int HeaderId = 12000;
    public static void RequireAvailable(bool available)
    {
        if (!available) throw new InvalidOperationException("Ability binding is unavailable.");
    }
    public const string HeaderLabel = "Emergency Events｜角色技能";
    public static int Id(ActiveAbilitySlot slot)
    {
        if ((int)slot < 1 || (int)slot > 3) throw new ArgumentOutOfRangeException(nameof(slot));
        return HeaderId + (int)slot;
    }
    public static bool TrySlot(int id, out ActiveAbilitySlot slot)
    {
        slot = (ActiveAbilitySlot)(id - HeaderId);
        return id > HeaderId && id <= HeaderId + 3;
    }
    public static string Label(ActiveAbilitySlot slot) => $"主动技能 {(int)slot}";
    public static string Description(ActiveAbilitySlot slot) => $"触发当前特殊角色的主动技能槽位 {(int)slot}。";
    public static string FormatKey(string key) => key switch
    {
        "None" => "未绑定", "LeftShift" => "左 Shift", "RightShift" => "右 Shift",
        "Mouse0" => "鼠标左键", "Mouse1" => "鼠标右键",
        _ => key.StartsWith("Alpha", StringComparison.Ordinal) && key.Length == 6 ? key.Substring(5)
            : key.StartsWith("Keypad", StringComparison.Ordinal) && key.Length == 7 ? "小键盘 " + key.Substring(6) : key,
    };
}

/// <summary>Only rising edges of a bound player's received input can activate a slot.</summary>
public sealed class AbilityInputEdges
{
    private readonly Dictionary<int, Binding> players = new Dictionary<int, Binding>();
    public void Bind(int playerId, long roundId, IEnumerable<ActiveAbilitySlot> slots) => players[playerId] = new Binding(roundId, slots);
    public void Unbind(int playerId) => players.Remove(playerId);
    public void Clear() => players.Clear();
    public bool Receive(int playerId, long roundId, int settingId, bool pressed)
    {
        if (!AbilitySlotSettings.TrySlot(settingId, out ActiveAbilitySlot slot)
            || !players.TryGetValue(playerId, out Binding? binding) || binding.RoundId != roundId || !binding.Slots.Contains(slot)) return false;
        if (!pressed) { binding.Held.Remove(slot); return false; }
        return binding.Held.Add(slot);
    }
    private sealed class Binding
    {
        public Binding(long roundId, IEnumerable<ActiveAbilitySlot> slots) { RoundId = roundId; Slots = new HashSet<ActiveAbilitySlot>(slots); }
        public long RoundId { get; }
        public HashSet<ActiveAbilitySlot> Slots { get; }
        public HashSet<ActiveAbilitySlot> Held { get; } = new HashSet<ActiveAbilitySlot>();
    }
}
