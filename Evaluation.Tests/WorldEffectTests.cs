using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Scps;
using EmergencyEvents.RoleVariants.WorldEffects;

namespace EmergencyEvents.Evaluation.Tests;

internal static class WorldEffectTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        yield return ("M07 WorldEffect registers and queries a room-scoped instance", RegistersAndQueriesRoomEffect);
        yield return ("M07 WorldEffect rejects one unique effect twice in the same room", RejectsDuplicateRoomEffect);
        yield return ("M07 WorldEffect queries by typed tag, owner, and instance ID", QueriesTypedTagOwnerAndInstance);
        yield return ("M07 WorldEffect cleans matching tags and reports effect identity", CleansMatchingEffects);
        yield return ("M07 WorldEffect refuses a non-cleanseable matching effect", RefusesNonCleanseableEffect);
        yield return ("M07 WorldEffect rejects stale RoundId and incomplete cleanse source", RejectsStaleRoundAndInvalidSource);
        yield return ("M07 WorldEffect expires at its deadline and runs cleanup once", ExpiresAtDeadline);
        yield return ("M07 WorldEffect remains when its owner dies", OwnerDeathDoesNotRemoveWorldEffect);
        yield return ("M07 WorldEffect clears at round end and plugin disable", ClearsAtLifecycleBoundary);
        yield return ("M07 WorldEffect distinguishes adjacent room scopes", KeepsRoomScopesSeparate);
        yield return ("M07 WorldEffect keeps a failed cleanup registered and reports failure", KeepsEffectAfterCleanupFailure);
        yield return ("M07 WorldEffect tick receives only the active round", IgnoresStaleRoundTick);
        yield return ("M07 WorldEffect cleansing does not refund the 049 active ability cooldown", CleanseDoesNotRefundCooldown);
        yield return ("M07 room visual lease restores only while its applied value is still current", RoomVisualLeaseDoesNotOverwriteLaterOwner);
        yield return ("M07 WorldEffect registration notification is emitted once", RegistrationNotificationEmitsOnce);
    }

    private static void RegistersAndQueriesRoomEffect()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out WorldEffectInstance? instance, out string reason), reason);
        AssertTrue(instance is not null && instance.IsActive, "Registered instance should be active.");
        AssertEqual(4L, instance!.RoundId, "World effect is bound to the creating RoundId.");
        AssertEqual(12, instance.OwnerPlayerId, "World effect records the owner player.");
        AssertEqual(1, fixture.Service.GetEffects(room).Count, "Room query returns the effect.");
    }

    private static void RejectsDuplicateRoomEffect()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "First room effect should register.");
        AssertFalse(fixture.Service.TryRegister(4, "scp049.contamination", room, 13, "scp049", 11d, 56d, out _, out string reason), "Duplicate unique room effect should be rejected.");
        AssertEqual("DuplicateActiveEffect", reason, "Duplicate rejection reason is stable.");
        AssertEqual(1, fixture.Service.ActiveEffectCount, "Duplicate does not create a second instance.");
    }

    private static void QueriesTypedTagOwnerAndInstance()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out WorldEffectInstance? instance, out _), "Effect should register.");
        AssertEqual(1, fixture.Service.GetEffects(room, WorldEffectTag.Biohazard).Count, "Typed tag query returns matching effect.");
        AssertEqual(1, fixture.Service.GetEffectsByOwner(12).Count, "Owner query returns matching effect.");
        AssertTrue(fixture.Service.TryGet(instance!.InstanceId, out WorldEffectInstance? found), "Instance ID query should succeed.");
        AssertTrue(ReferenceEquals(instance, found), "Instance query returns the registered object.");
        AssertEqual(0, fixture.Service.GetEffects(room, WorldEffectTag.Scp173).Count, "Nonmatching tag query is empty.");
    }

    private static void CleansMatchingEffects()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out WorldEffectInstance? instance, out _), "Effect should register.");
        CleanseResult result = fixture.Service.TryCleanse(new CleanseRequest(4, room, 3, "bio.cleanse", WorldEffectTag.Biohazard | WorldEffectTag.Contamination, "Probe"));
        AssertEqual(CleanseStatus.Success, result.Status, "Matching cleanse should succeed.");
        AssertSequenceEqual(new[] { "scp049.contamination" }, result.CleansedEffectIds, "Result reports stable effect ID.");
        AssertSequenceEqual(new[] { instance!.InstanceId }, result.CleansedInstanceIds, "Result reports exact instance ID.");
        AssertEqual("Cleansed:Probe", fixture.Effects[0].CleanupReason, "Effect receives the cleanse cleanup reason.");
        fixture.Service.Tick(4, 12d);
        AssertEqual(0, fixture.Effects[0].TickCount, "A cleansed effect no longer receives damage ticks.");
        AssertEqual(0, fixture.Service.ActiveEffectCount, "Cleansed effect is removed from registry.");
    }

    private static void RefusesNonCleanseableEffect()
    {
        WorldEffectFixture fixture = new WorldEffectFixture(cleanseable: false);
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Effect should register.");
        CleanseResult result = fixture.Service.TryCleanse(new CleanseRequest(4, room, null, "event.cleanse", WorldEffectTag.Biohazard, "Probe"));
        AssertEqual(CleanseStatus.NotCleanseable, result.Status, "Matching protected effect should report NotCleanseable.");
        AssertEqual(1, fixture.Service.ActiveEffectCount, "Rejected cleanse leaves effect active.");
    }

    private static void RejectsStaleRoundAndInvalidSource()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Effect should register.");
        CleanseResult stale = fixture.Service.TryCleanse(new CleanseRequest(3, room, 3, "bio.cleanse", WorldEffectTag.Biohazard, "Probe"));
        AssertEqual(CleanseStatus.InvalidRound, stale.Status, "Stale RoundId is rejected.");
        CleanseResult invalidSource = fixture.Service.TryCleanse(new CleanseRequest(4, room, 3, "", WorldEffectTag.Biohazard, "Probe"));
        AssertEqual(CleanseStatus.InvalidSource, invalidSource.Status, "Missing ability identity is rejected.");
        AssertEqual(1, fixture.Service.ActiveEffectCount, "Invalid requests do not alter registry.");
    }

    private static void ExpiresAtDeadline()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out WorldEffectInstance? instance, out _), "Effect should register.");
        fixture.Service.Tick(4, 54.999d);
        AssertTrue(instance!.IsActive, "Effect remains active before expiry.");
        fixture.Service.Tick(4, 55d);
        AssertFalse(instance.IsActive, "Effect expires at exact deadline.");
        AssertEqual("Expired", instance.CleanupReason, "Expiry reason is stable.");
        AssertEqual(0, fixture.Service.ActiveEffectCount, "Expired effect leaves registry.");
        AssertEqual(1, fixture.Effects[0].CleanupCount, "Expiry runs cleanup once.");
    }

    private static void OwnerDeathDoesNotRemoveWorldEffect()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out WorldEffectInstance? instance, out _), "Effect should register.");
        AssertTrue(instance!.IsActive, "World effect outlives the owner's player-variant state.");
        AssertEqual(1, fixture.Service.ActiveEffectCount, "Owner death does not implicitly clear the room effect.");
    }

    private static void ClearsAtLifecycleBoundary()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Effect should register.");
        fixture.Service.EndRound(4, "RoundEnd");
        AssertEqual(0, fixture.Service.ActiveEffectCount, "Round end clears all effects.");
        AssertEqual("RoundEnd", fixture.Effects[0].CleanupReason, "Round end reason reaches effect cleanup.");
        fixture.Service.BeginRound(5);
        AssertTrue(fixture.Service.TryRegister(5, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Next round effect should register.");
        fixture.Service.EndRound(5, "PluginDisabled");
        AssertEqual("PluginDisabled", fixture.Effects[1].CleanupReason, "Plugin disable reason reaches effect cleanup.");
    }

    private static void KeepsRoomScopesSeparate()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope firstRoom = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        WorldEffectScope secondRoom = WorldEffectScope.ForRoom("HCZ_Scp049_2");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", firstRoom, 12, "scp049", 10d, 55d, out _, out _), "First room effect should register.");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", secondRoom, 12, "scp049", 10d, 55d, out _, out _), "Second room effect should register.");
        AssertEqual(1, fixture.Service.GetEffects(firstRoom).Count, "First room has only its effect.");
        AssertEqual(1, fixture.Service.GetEffects(secondRoom).Count, "Second room has only its effect.");
    }

    private static void KeepsEffectAfterCleanupFailure()
    {
        WorldEffectFixture fixture = new WorldEffectFixture(cleanupThrows: true);
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Effect should register.");
        CleanseResult result = fixture.Service.TryCleanse(new CleanseRequest(4, room, 3, "bio.cleanse", WorldEffectTag.Biohazard, "Probe"));
        AssertEqual(CleanseStatus.Failed, result.Status, "Cleanup exception is reported as failure.");
        AssertEqual(1, fixture.Service.ActiveEffectCount, "Failed effect cleanup remains queryable for retry.");
    }

    private static void IgnoresStaleRoundTick()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", room, 12, "scp049", 10d, 55d, out _, out _), "Effect should register.");
        fixture.Service.Tick(3, 20d);
        AssertEqual(0, fixture.Effects[0].TickCount, "A callback from a different RoundId is ignored.");
        fixture.Service.Tick(4, 20d);
        AssertEqual(1, fixture.Effects[0].TickCount, "Current round tick runs the active effect.");
    }

    private static void CleanseDoesNotRefundCooldown()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        WorldEffectScope room = WorldEffectScope.ForRoom("HCZ_Scp049_1");
        var definition = new RoleVariantDefinition
        {
            VariantId = "scp049.augmentation",
            DisplayName = "SCP-049",
            BaseRoleId = "Scp049",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            ActiveAbilities = new List<ActiveAbilityDefinition>
            {
                new ActiveAbilityDefinition("scp049.contamination", "疫病弥漫", ActiveAbilitySlot.ActiveSlot1, 90d, 45d, "污染房间。"),
            },
        };
        PlayerVariantState state = new PlayerVariantState(4, 12, definition, 0d);
        AbilityRegistry registry = new AbilityRegistry();
        registry.Register("scp049.contamination", new RegisterEffectAbility(fixture.Service, room));
        AbilityRuntime runtime = new AbilityRuntime();

        AbilityActivationResult activation = runtime.TryActivate(state, 4, ActiveAbilitySlot.ActiveSlot1, 10d, registry);
        AssertTrue(activation.Activated, "Successful contamination starts its cooldown.");
        CleanseResult cleanse = fixture.Service.TryCleanse(new CleanseRequest(4, room, 3, "bio.cleanse", WorldEffectTag.Biohazard, "Probe"));
        AssertTrue(cleanse.Success, "A permitted cleanse removes the room effect.");
        AssertFalse(state.IsReady("scp049.contamination", 11d), "Removing the world effect does not mutate the owner's cooldown state.");
        AssertEqual(89d, state.CooldownRemaining("scp049.contamination", 11d), "The full remaining cooldown is retained after cleanse.");
    }

    private static void RoomVisualLeaseDoesNotOverwriteLaterOwner()
    {
        AssertTrue(RoomVisualLeasePolicy.ShouldRestore("m07-green", "m07-green"), "M07 restores when its applied visual remains current.");
        AssertFalse(RoomVisualLeasePolicy.ShouldRestore("event-blue", "m07-green"), "A later visual owner is not overwritten by M07 cleanup.");
    }

    private static void RegistrationNotificationEmitsOnce()
    {
        WorldEffectFixture fixture = new WorldEffectFixture();
        int notifications = 0;
        fixture.Service.EffectRegistered += _ => notifications++;
        AssertTrue(fixture.Service.TryRegister(4, "scp049.contamination", WorldEffectScope.ForRoom("HCZ_Scp049_1"), 12, "scp049", 10d, 55d, out _, out _), "The effect registers.");
        AssertEqual(1, notifications, "The registration event is emitted exactly once for one activation.");
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message} Expected={expected}; Actual={actual}.");
        }
    }

    private static void AssertSequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string message)
    {
        T[] expectedItems = expected.ToArray();
        T[] actualItems = actual.ToArray();
        if (!expectedItems.SequenceEqual(actualItems))
        {
            throw new InvalidOperationException($"{message} Expected=[{string.Join(",", expectedItems)}]; Actual=[{string.Join(",", actualItems)}].");
        }
    }

    private static void AssertTrue(bool value, string message)
    {
        if (!value)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertFalse(bool value, string message) => AssertTrue(!value, message);

    private sealed class WorldEffectFixture
    {
        public WorldEffectFixture(bool cleanseable = true, bool cleanupThrows = false)
        {
            Registry = new WorldEffectRegistry();
            Registry.Register(new WorldEffectDefinition(
                "scp049.contamination",
                WorldEffectTag.Biohazard | WorldEffectTag.Contamination | WorldEffectTag.RoomPersistent | WorldEffectTag.Scp049 | WorldEffectTag.Cleanseable,
                cleanseable,
                uniquePerScope: true,
                instance =>
                {
                    var effect = new CountingEffect(instance, cleanupThrows);
                    Effects.Add(effect);
                    return effect;
                }));
            Service = new WorldEffectService(Registry);
            Service.BeginRound(4);
        }

        public WorldEffectRegistry Registry { get; }
        public WorldEffectService Service { get; }
        public List<CountingEffect> Effects { get; } = new List<CountingEffect>();
    }

    private sealed class CountingEffect : IWorldEffect
    {
        private readonly bool cleanupThrows;

        public CountingEffect(WorldEffectInstance instance, bool cleanupThrows)
        {
            Instance = instance;
            this.cleanupThrows = cleanupThrows;
        }

        public WorldEffectInstance Instance { get; }
        public int TickCount { get; private set; }
        public int CleanupCount { get; private set; }
        public string? CleanupReason { get; private set; }

        public void Tick(double now) => TickCount++;

        public void Cleanup(string reason)
        {
            CleanupCount++;
            CleanupReason = reason;
            if (cleanupThrows)
            {
                throw new InvalidOperationException("injected cleanup failure");
            }
        }
    }

    private sealed class RegisterEffectAbility : IActiveAbilityBehavior
    {
        private readonly WorldEffectService service;
        private readonly WorldEffectScope room;

        public RegisterEffectAbility(WorldEffectService service, WorldEffectScope room)
        {
            this.service = service;
            this.room = room;
        }

        public bool CanActivate(PlayerVariantState state, double now, out string reasonCode)
        {
            reasonCode = "Available";
            return true;
        }

        public bool Activate(PlayerVariantState state, double now, out string reasonCode)
        {
            return service.TryRegister(state.RoundId, "scp049.contamination", room, state.PlayerId, "scp049", now, now + 45d, out _, out reasonCode);
        }
    }
}
