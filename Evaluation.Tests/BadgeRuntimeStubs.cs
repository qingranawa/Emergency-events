using System;
using System.Collections.Generic;
using Exiled.API.Enums;

public sealed class NicknameSync { public PlayerInfoArea Network_playerInfoToShow; }

namespace Exiled.API.Enums
{
    [Flags] public enum PlayerInfoArea { None = 0, CustomInfo = 4 }
}
namespace Exiled.API.Features
{
    public sealed class Player
    {
        public static readonly List<Player> Players = new List<Player>();
        public static IEnumerable<Player> Enumerable => Players;
        public int Id { get; set; }
        public bool IsConnected { get; set; } = true;
        public string CustomInfo { get; set; } = string.Empty;
        public PlayerInfoArea InfoArea { get; set; }
        public FakeRole Role { get; } = new FakeRole();
        public FakeHub ReferenceHub { get; } = new FakeHub();
        public Dictionary<object, string> VisibleText { get; } = new Dictionary<object, string>();
        public int Sends { get; set; }
        public bool FailNextMask { get; set; }
    }
    public sealed class FakeRole { public string Type { get; set; } = "ClassD"; }
    public sealed class FakeHub { public object networkIdentity { get; } = new object(); }
    public static class Log { public static void Debug(string s) { } public static void Warn(string s) { } }
}
namespace Exiled.API.Extensions
{
    using Exiled.API.Features;
    public static class FakePlayerExtensions
    {
        public static void SetPlayerInfoForTargetOnly(this Player viewer, Player target, string text) { viewer.VisibleText[target.ReferenceHub.networkIdentity] = text; viewer.Sends++; }
        public static void SendFakeSyncVar(this Player viewer, object target, Type type, string name, PlayerInfoArea mask) { if (viewer.FailNextMask) { viewer.FailNextMask = false; throw new InvalidOperationException(); } viewer.Sends++; }
    }
}
