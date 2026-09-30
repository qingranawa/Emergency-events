using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using EmergencyEvents.Director;
using EmergencyEvents.RoleVariants.Abilities;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Presentation;
using EmergencyEvents.RoleVariants.Scps.Scp939;
using EmergencyEvents.RoleVariants.Allocation;
using EmergencyEvents.RoleVariants;
using EmergencyEvents.RoundCore;

namespace EmergencyEvents.Evaluation.Tests;

internal static class RoleVariantTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        yield return ("M07 Security pool uses 1:1 pairs and an odd-slot guard fallback", SecurityPoolUsesPairsAndOddFallback);
        yield return ("M07 odd opening pool returns the required Guard fallback reason", OpeningAllocationReportsOddSecurityFallback);
        yield return ("M07 SCP roster replaces the generic 939 candidate with three single-use variants", ScpRosterDefinesThreeSingleUse939Variants);
        yield return ("M07 SCP allocator permits all three 939 variants and rejects duplicate IDs", ScpAllocatorAllowsThreeUnique939Variants);
        yield return ("M07 SCP allocator is deterministic with an injected random source", ScpAllocatorUsesInjectedRandomSource);
        yield return ("M07 SCP allocator applies its compatibility hook", ScpAllocatorAppliesCompatibilityHook);
        yield return ("M07 role definition rejects more than three active slots", RoleDefinitionRejectsMoreThanThreeActiveSlots);
        yield return ("M07 939-53 ambush arms at three seconds and consumes one enemy hit", Scp93953AmbushUsesThreeSecondSingleHit);
        yield return ("M07 939-89 suppression refreshes a fixed 10 percent three-second slow", Scp93989RefreshesSuppression);
        yield return ("M07 939-101 regeneration waits five seconds and restarts after damage", Scp939101RegenerationWaitsAndRestarts);
        yield return ("M07 939-101 fear triggers once per radius entry", Scp939101FearTriggersOncePerEntry);
        yield return ("M07 939-101 synergy is one same-zone boolean buff", Scp939101SynergyIsSingleBooleanBuff);
        yield return ("M07 badge visibility separates overhead and player-list policy", BadgePolicySeparatesPresentationSurfaces);
        yield return ("M07 preserves configured Security and Chaos opening titles as allied overhead badges", OpeningTeamTitlesUseAllyOverheadPolicy);
        yield return ("M07 faction identity resolves current allies in one place", FactionIdentityResolvesAllies);
        yield return ("M07 shared HUD composes priority and expires fragments", SharedHudComposesAndExpiresFragments);
        yield return ("M07 ability runtime binds one slot and isolates cooldown by RoundId", AbilityRuntimeBindsSlotAndRound);
        yield return ("M07 disabled preserves the existing M01 opening allocator path", M07DisabledReturnsNoOpeningPlan);
        yield return ("M07 current 16-45 composition rows preserve totals and have no odd Security pools", CompositionRowsPublishCombinedSecurityPool);
        yield return ("M07 consumes M01 slots and produces stable per-round Guard and Infiltrator split", OpeningAllocationConsumesContract);
        yield return ("M07 selection excludes spectator, tutorial, and zombie roles", CatalogExcludesUnsupportedNonScps);
        yield return ("M07 allocator applies max-per-round and eligibility constraints", AllocatorAppliesSelectionConstraints);
        yield return ("M07 opening plan is repeatable with an injected seeded random source", OpeningAllocationIsDeterministic);
        yield return ("M07 role-change cleanup clears cooldown and passive runtime state", VariantStateCleanupClearsCooldownAndRoundBinding);
        yield return ("M07 all disabled 939 variants preserve a vanilla 939 candidate", AllDisabled939VariantsUseVanillaFallback);
    }

    private static void SecurityPoolUsesPairsAndOddFallback()
    {
        Type? allocatorType = typeof(Program).Assembly.GetType("EmergencyEvents.RoleVariants.Allocation.OpeningSecurityAllocator");
        if (allocatorType is null)
        {
            throw new InvalidOperationException("Expected M07 OpeningSecurityAllocator to allocate the opening Security pool.");
        }

        MethodInfo? allocate = allocatorType.GetMethod("Allocate", BindingFlags.Public | BindingFlags.Static);
        if (allocate is null)
        {
            throw new InvalidOperationException("Expected public static OpeningSecurityAllocator.Allocate(int).");
        }

        AssertSplit(allocate, 4, 2, 2, null);
        AssertSplit(allocate, 2, 1, 1, null);
        AssertSplit(allocate, 3, 2, 1, "SecuritySplitOddSlotFallback");
    }

    private static void OpeningAllocationReportsOddSecurityFallback()
    {
        M07OpeningAllocationService service = new M07OpeningAllocationService(new RoleVariantConfig(), new SeededRandomSource(33));
        OpeningRoleAllocationContract contract = CreateOpeningContract(roundId: 8, securitySlots: 3);
        AssertTrue(service.TryAllocate(contract, out OpeningRoleAllocationResult? result) && result is not null, "Odd Security pool still produces an opening allocation.");
        AssertEqual(2, result!.FacilityGuardCount, "The unmatched Security slot remains a vanilla Guard.");
        AssertEqual(1, result.ChaosInfiltratorCount, "One complete Security pair remains 1:1.");
        AssertEqual("SecuritySplitOddSlotFallback", result.SecurityFallbackReason, "The fallback reason is stable for diagnostics.");
    }

    private static void ScpRosterDefinesThreeSingleUse939Variants()
    {
        IReadOnlyList<object> roster = CreateScpRoster();
        string[] expectedIds = { "scp939.53", "scp939.89", "scp939.101" };
        foreach (string expectedId in expectedIds)
        {
            object variant = roster.Single(definition => Read<string>(definition, "VariantId") == expectedId);
            AssertEqual(1, Read<int>(variant, "MaxPerRound"), $"{expectedId} must be limited to one per round");
            AssertEqual("Scp939", Read<string>(variant, "BaseRoleId"), $"{expectedId} must use the current SCP-939 base role");
        }

        AssertTrue(!roster.Any(definition => Read<string>(definition, "BaseRoleId") == "Scp939"
            && !expectedIds.Contains(Read<string>(definition, "VariantId"))),
            "The old generic Scp939 candidate must be replaced by the three independent variants.");
    }

    private static void ScpAllocatorAllowsThreeUnique939Variants()
    {
        IReadOnlyList<object> roster = CreateScpRoster();
        object[] candidates = roster.Where(definition => Read<string>(definition, "VariantId").StartsWith("scp939.", StringComparison.Ordinal)).ToArray();
        IReadOnlyList<object> selected = AllocateScps(candidates, 3, seed: 939);
        AssertEqual(3, selected.Count, "All three independent 939 variants must fit in one roster.");
        AssertEqual(3, selected.Select(definition => Read<string>(definition, "VariantId")).Distinct(StringComparer.Ordinal).Count(), "VariantIds must remain unique.");

        object[] repeatedCandidate = { candidates[0], candidates[0], candidates[1] };
        IReadOnlyList<object> duplicateAttempt = AllocateScps(repeatedCandidate, 3, seed: 939);
        string[] selectedIds = duplicateAttempt.Select(definition => Read<string>(definition, "VariantId")).ToArray();
        AssertEqual(selectedIds.Length, selectedIds.Distinct(StringComparer.Ordinal).Count(), "A duplicate VariantId must not be selected twice.");
    }

    private static void ScpAllocatorUsesInjectedRandomSource()
    {
        IReadOnlyList<object> roster = CreateScpRoster();
        object[] candidates = roster.Where(definition => Read<string>(definition, "VariantId").StartsWith("scp939.", StringComparison.Ordinal)).ToArray();
        IReadOnlyList<object> first = AllocateScps(candidates, 2, seed: 3901);
        IReadOnlyList<object> second = AllocateScps(candidates, 2, seed: 3901);
        AssertSequenceEqual(
            first.Select(definition => Read<string>(definition, "VariantId")),
            second.Select(definition => Read<string>(definition, "VariantId")),
            "The same injected seed must produce the same selection order.");
    }

    private static void ScpAllocatorAppliesCompatibilityHook()
    {
        IReadOnlyList<object> roster = CreateScpRoster();
        object[] candidates = roster.Where(definition => Read<string>(definition, "VariantId").StartsWith("scp939.", StringComparison.Ordinal)).ToArray();
        MethodInfo allocate = RequiredStaticMethod("EmergencyEvents.RoleVariants.Allocation.ScpRosterAllocator", "Allocate");
        ParameterInfo[] parameters = allocate.GetParameters();
        if (parameters.Length < 5)
        {
            throw new InvalidOperationException("ScpRosterAllocator.Allocate must expose a compatibility hook.");
        }

        Type definitionType = candidates[0].GetType();
        Array typedCandidates = CreateTypedArray(definitionType, candidates);
        Type delegateType = parameters[4].ParameterType;
        Delegate rejectAll = BuildConstantDelegate(delegateType, false);
        object?[] arguments = BuildAllocationArguments(parameters, 3, typedCandidates, seed: 939, rejectAll);
        object? result = allocate.Invoke(null, arguments);
        AssertEqual(0, Enumerate(result).Count, "Compatibility rejection must leave no incompatible candidate selected.");
    }

    private static void RoleDefinitionRejectsMoreThanThreeActiveSlots()
    {
        object definition = CreateVariant("test.too-many-active", "Scp939", activeSlotCount: 4);
        Type registryType = RequiredType("EmergencyEvents.RoleVariants.Definitions.RoleVariantRegistry");
        object registry = Activator.CreateInstance(registryType) ?? throw new InvalidOperationException("Could not create role registry.");
        MethodInfo register = registryType.GetMethod("Register", BindingFlags.Public | BindingFlags.Instance)
            ?? throw new InvalidOperationException("Expected RoleVariantRegistry.Register(RoleVariantDefinition).");

        bool rejected = false;
        try
        {
            register.Invoke(registry, new[] { definition });
        }
        catch (TargetInvocationException exception) when (exception.InnerException is ArgumentException or InvalidOperationException)
        {
            rejected = true;
        }

        AssertTrue(rejected, "A variant definition with four active slots must fail validation.");
    }

    private static void Scp93953AmbushUsesThreeSecondSingleHit()
    {
        Scp93953AmbushState state = new Scp93953AmbushState();
        state.ObservePosition(0d, 0d, 0d, 0d);
        AssertTrue(!state.IsArmed(2.99d), "Less than three seconds stationary must not arm.");
        AssertTrue(state.IsArmed(3d), "Three seconds stationary must arm.");
        AssertTrue(!state.TryConsumeEnemyHit(3d, enemyTarget: false, out _), "An ally hit must not consume the charge.");
        AssertTrue(state.TryConsumeEnemyHit(3d, enemyTarget: true, out double multiplier), "The first enemy hit must consume the charge.");
        AssertNear(1.15d, multiplier, 0.000001d, "The hit must receive 15 percent bonus damage.");
        AssertTrue(!state.TryConsumeEnemyHit(3.1d, enemyTarget: true, out _), "The charge can trigger only once.");
        state.ObservePosition(4d, 1d, 0d, 0d);
        AssertTrue(!state.IsArmed(6.99d), "Real movement restarts the stationary clock.");
        AssertTrue(state.IsArmed(7d), "The stationary charge arms again after a full three seconds.");
    }

    private static void Scp93989RefreshesSuppression()
    {
        Scp93989SuppressionState state = new Scp93989SuppressionState();
        state.OnSuccessfulEnemyHit(12, 0d);
        AssertNear(0.10d, Scp93989SuppressionState.SlowFraction, 0.000001d, "Slow is fixed at 10 percent.");
        AssertTrue(state.IsActive(12, 2.9d), "Initial slow lasts three seconds.");
        state.OnSuccessfulEnemyHit(12, 2d);
        AssertTrue(state.IsActive(12, 4.9d), "A repeat hit refreshes the target's timer.");
        AssertTrue(!state.IsActive(12, 5d), "The refreshed slow expires three seconds after the latest hit.");
    }

    private static void Scp939101RegenerationWaitsAndRestarts()
    {
        Scp939101RegenerationState state = new Scp939101RegenerationState();
        state.OnDamage(0d);
        AssertEqual(0, state.Advance(2.99d), "No regeneration starts before three seconds out of combat and its first two-second interval.");
        AssertEqual(1, state.Advance(5d), "First 5 HP tick is due at five seconds.");
        AssertEqual(1, state.Advance(7d), "Next 5 HP tick is due two seconds later.");
        state.OnDamage(7.5d);
        AssertEqual(0, state.Advance(12.49d), "Damage restarts the out-of-combat timer and regeneration interval.");
        AssertEqual(1, state.Advance(12.5d), "Regeneration resumes five seconds after the latest hit.");
    }

    private static void Scp939101FearTriggersOncePerEntry()
    {
        Scp939101FearRadiusState state = new Scp939101FearRadiusState();
        AssertSequenceEqual(new[] { 8 }, state.Update(new[] { new KeyValuePair<int, double>(8, 2.9d) }, 3d), "Entering the radius triggers once.");
        AssertEqual(0, state.Update(new[] { new KeyValuePair<int, double>(8, 2d) }, 3d).Count, "Remaining inside must not trigger repeatedly.");
        state.Forget(8);
        AssertSequenceEqual(new[] { 8 }, state.Update(new[] { new KeyValuePair<int, double>(8, 2d) }, 3d), "Role lifecycle cleanup forgets a target so a later entry can trigger again.");
        state.Update(new[] { new KeyValuePair<int, double>(8, 3.1d) }, 3d);
        AssertEqual(0, state.Update(new[] { new KeyValuePair<int, double>(8, 3.1d) }, 3d).Count, "Leaving the radius only resets entry state.");
        AssertSequenceEqual(new[] { 8 }, state.Update(new[] { new KeyValuePair<int, double>(8, 2.8d) }, 3d), "Re-entering after leaving triggers again.");
    }

    private static void Scp939101SynergyIsSingleBooleanBuff()
    {
        AssertTrue(Scp939101SynergyPolicy.IsActive(hasOtherLiving939InSameZone: true), "One or more other living 939 in-zone activates synergy.");
        AssertTrue(!Scp939101SynergyPolicy.IsActive(hasOtherLiving939InSameZone: false), "No other living 939 disables synergy.");
        AssertNear(1.10d, Scp939101SynergyPolicy.MovementMultiplier, 0.000001d, "Movement buff is applied once.");
        AssertNear(1.03d, Scp939101SynergyPolicy.DamageMultiplier, 0.000001d, "Damage buff is applied once.");
    }

    private static void BadgePolicySeparatesPresentationSurfaces()
    {
        VariantBadgeDefinition allied = new VariantBadgeDefinition("SCP-939-53", BadgeVisibility.AlliesOnly, true, false);
        AssertTrue(VariantBadgePolicy.ShouldShowOverhead(allied, isSelf: false, areAllies: true), "Allied overhead badge should be visible.");
        AssertTrue(!VariantBadgePolicy.ShouldShowOverhead(allied, isSelf: false, areAllies: false), "Enemy overhead badge should be hidden.");
        AssertTrue(!VariantBadgePolicy.ShouldShowInPlayerList(allied, isSelf: true, areAllies: true), "Player-list visibility remains independently disabled.");
        VariantBadgeDefinition global = new VariantBadgeDefinition("Doctor", BadgeVisibility.Global, true, true);
        AssertTrue(VariantBadgePolicy.ShouldShowOverhead(global, isSelf: false, areAllies: false), "Global overhead is supported.");
        AssertTrue(VariantBadgePolicy.ShouldShowInPlayerList(global, isSelf: false, areAllies: false), "Global player-list badges are supported.");
    }

    private static void OpeningTeamTitlesUseAllyOverheadPolicy()
    {
        VariantBadgeDefinition security = OpeningTeamBadgeFactory.Create("安保人员");
        AssertTrue(VariantBadgePolicy.ShouldShowOverhead(security, isSelf: false, areAllies: true), "Security title is visible to Foundation allies.");
        AssertTrue(!VariantBadgePolicy.ShouldShowOverhead(security, isSelf: false, areAllies: false), "Security title is hidden from enemies.");
        AssertTrue(!VariantBadgePolicy.ShouldShowInPlayerList(security, isSelf: true, areAllies: true), "Opening team titles do not enter the player list.");

        VariantBadgeDefinition chaos = OpeningTeamBadgeFactory.Create("混沌渗透者");
        AssertTrue(VariantBadgePolicy.ShouldShowOverhead(chaos, isSelf: false, areAllies: true), "Chaos title is visible to Chaos allies.");
        AssertTrue(!VariantBadgePolicy.ShouldShowOverhead(chaos, isSelf: false, areAllies: false), "Chaos title is hidden from Foundation enemies.");
    }

    private static void FactionIdentityResolvesAllies()
    {
        AssertTrue(FactionIdentity.AreAllies("Scp939", "Scp049"), "SCP roles share the SCP faction.");
        AssertTrue(FactionIdentity.AreAllies("Scientist", "FacilityGuard"), "Scientists and Security share Foundation identity.");
        AssertTrue(FactionIdentity.AreAllies("ChaosConscript", "ChaosMarauder"), "Chaos roles share Chaos identity.");
        AssertTrue(!FactionIdentity.AreAllies("ChaosConscript", "FacilityGuard"), "Chaos and Foundation are enemies from round start.");
        AssertTrue(!FactionIdentity.AreAllies("UnknownRole", "UnknownRole"), "Unknown roles never become allies by default.");
    }

    private static void SharedHudComposesAndExpiresFragments()
    {
        SharedHudComposer hud = new SharedHudComposer();
        hud.Upsert(4, new HudFragment("M07", "identity", PlayerHudChannel.RoleIdentity, "SCP-939-53", 30, 5d));
        hud.Upsert(4, new HudFragment("M07", "abilities", PlayerHudChannel.ActiveAbilities, "[1] 隐秘潜伏 READY", 20, null));
        hud.Upsert(4, new HudFragment("M06.O4", "panel", PlayerHudChannel.Event, "O4 STATUS", 10, null));
        AssertEqual("SCP-939-53\n[1] 隐秘潜伏 READY\nO4 STATUS", hud.Render(4, 4.9d), "Fragments render by priority in one output.");
        AssertEqual("[1] 隐秘潜伏 READY\nO4 STATUS", hud.Render(4, 5d), "An expired identity fragment is removed without clearing other modules.");
        hud.Clear(4, "M07");
        AssertEqual("O4 STATUS", hud.Render(4, 5d), "Clearing M07 must preserve the O4 fragment.");
    }

    private static void AbilityRuntimeBindsSlotAndRound()
    {
        RoleVariantDefinition definition = RoleVariantCatalog.Create93953();
        PlayerVariantState state = new PlayerVariantState(10, 14, definition, 0d);
        AbilityRegistry registry = new AbilityRegistry();
        FakeAbilityBehavior behavior = new FakeAbilityBehavior();
        registry.Register("scp939.53.hidden_lurking", behavior);
        AbilityRuntime runtime = new AbilityRuntime();
        AbilityActivationResult first = runtime.TryActivate(state, 10, ActiveAbilitySlot.ActiveSlot1, 1d, registry);
        AssertTrue(first.Activated, "The registered behavior in slot 1 should activate.");
        AbilityActivationResult cooldown = runtime.TryActivate(state, 10, ActiveAbilitySlot.ActiveSlot1, 2d, registry);
        AssertEqual("AbilityCooldown", cooldown.ReasonCode, "Cooldown belongs to the ability runtime.");
        AbilityActivationResult wrongRound = runtime.TryActivate(state, 11, ActiveAbilitySlot.ActiveSlot1, 2d, registry);
        AssertEqual("VariantUnavailable", wrongRound.ReasonCode, "Callbacks from a different RoundId cannot use the state.");
        AssertEqual(1, behavior.ActivationCount, "Rejected activations must not run effects.");
    }

    private static void M07DisabledReturnsNoOpeningPlan()
    {
        RoleVariantConfig config = new RoleVariantConfig { Enabled = false };
        M07OpeningAllocationService service = new M07OpeningAllocationService(config, new SeededRandomSource(9));
        OpeningRoleAllocationContract contract = CreateOpeningContract(roundId: 5, securitySlots: 4);
        AssertTrue(!service.TryAllocate(contract, out OpeningRoleAllocationResult? result), "Disabled M07 must leave assignment ownership with the existing M01 path.");
        AssertTrue(result is null, "Disabled M07 must not partially assign any player.");
    }

    private static void CompositionRowsPublishCombinedSecurityPool()
    {
        List<int> oddPopulationRows = new List<int>();
        for (int population = CompositionResolver.MinimumSupportedPopulation; population <= CompositionResolver.MaximumSupportedPopulation; population++)
        {
            CompositionResolution resolution = CompositionResolver.GetComposition(population);
            RoundComposition composition = resolution.Composition ?? throw new InvalidOperationException($"Missing composition row {population}.");
            AssertEqual(population, composition.Total, $"Population row {population} must preserve total slots.");
            if (composition.SecurityOpeningPoolCount % 2 != 0)
            {
                oddPopulationRows.Add(population);
            }
        }

        AssertSequenceEqual(Array.Empty<int>(), oddPopulationRows, "No current 16-45 population composition has an odd Security pool.");
    }

    private static void OpeningAllocationConsumesContract()
    {
        RoleVariantConfig config = new RoleVariantConfig();
        M07OpeningAllocationService service = new M07OpeningAllocationService(config, new SeededRandomSource(4242));
        OpeningRoleAllocationContract contract = CreateOpeningContract(roundId: 5, securitySlots: 4);
        AssertTrue(service.TryAllocate(contract, out OpeningRoleAllocationResult? result) && result is not null, "M07 should resolve active opening slots.");
        AssertEqual(5L, result!.RoundId, "M07 must reuse M01's RoundId.");
        AssertEqual(2, result.FacilityGuardCount, "Four Security slots split into two Guards.");
        AssertEqual(2, result.ChaosInfiltratorCount, "Four Security slots split into two infiltrators.");
        AssertEqual(2, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.FacilityGuard), "The assignment plan should contain two vanilla Guards.");
        AssertEqual(2, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.ChaosInfiltrator), "The assignment plan should contain two Chaos Conscript infiltrators.");
        AssertEqual(2, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.ChaosInfiltrator
            && assignment.BaseRoleId == "ChaosConscript" && assignment.VariantId == "chaos.infiltrator"), "Infiltrators remain real Chaos roles with an explicit variant identity.");
        AssertEqual(9, result.CandidateScpVariantIds.Count, "Diagnostics expose six current vanilla SCP candidates plus all three 939 variants.");
        AssertTrue(result.CandidateScpVariantIds.Contains("scp939.53")
            && result.CandidateScpVariantIds.Contains("scp939.89")
            && result.CandidateScpVariantIds.Contains("scp939.101"),
            "The candidate pool diagnostic includes each independent 939 variant.");
    }

    private static OpeningRoleAllocationContract CreateOpeningContract(long roundId, int securitySlots)
    {
        const int scpSlots = 3;
        const int classDSlots = 4;
        const int scientistSlots = 3;
        int total = scpSlots + securitySlots + classDSlots + scientistSlots;
        return new OpeningRoleAllocationContract(
            roundId,
            Enumerable.Range(1, total),
            scpSlots,
            securitySlots,
            classDSlots,
            scientistSlots,
            total,
            "E");
    }

    private static void CatalogExcludesUnsupportedNonScps()
    {
        IReadOnlyList<RoleVariantDefinition> roster = RoleVariantCatalog.CreatePhase1ScpRoster(new[]
        {
            "Scp049", "Scp079", "Scp096", "Scp106", "Scp173", "Scp3114", "Scp939", "Scp0492", "Spectator", "Tutorial",
        });
        AssertTrue(!roster.Any(definition => definition.BaseRoleId is "Scp0492" or "Spectator" or "Tutorial"), "The opening pool omits zombie, spectator, and tutorial roles.");
        AssertEqual(3, roster.Count(definition => definition.BaseRoleId == "Scp939"), "The generic Scp939 pool entry is replaced by exactly three variants.");
    }

    private static void AllocatorAppliesSelectionConstraints()
    {
        RoleVariantDefinition ineligible = CreatePolicyVariant("test.ineligible", unique: true, maxPerRound: 1);
        ineligible.Eligibility = _ => false;
        RoleVariantDefinition eligible = CreatePolicyVariant("test.eligible", unique: true, maxPerRound: 1);
        RoleVariantDefinition repeatable = CreatePolicyVariant("test.repeatable", unique: false, maxPerRound: 2);
        IReadOnlyList<RoleVariantDefinition> eligibleResult = ScpRosterAllocator.Allocate(
            1,
            new[] { ineligible, eligible },
            new SeededRandomSource(1),
            new RoleVariantSelectionContext(5, 24, "D"));
        AssertEqual("test.eligible", eligibleResult.Single().VariantId, "Eligibility must remove variants before weighted draw.");
        IReadOnlyList<RoleVariantDefinition> cappedResult = ScpRosterAllocator.Allocate(3, new[] { repeatable }, new SeededRandomSource(4));
        AssertEqual(2, cappedResult.Count, "A repeatable definition stops at MaxPerRound.");
    }

    private static void OpeningAllocationIsDeterministic()
    {
        OpeningRoleAllocationContract contract = CreateOpeningContract(roundId: 52, securitySlots: 4);
        M07OpeningAllocationService firstService = new M07OpeningAllocationService(new RoleVariantConfig(), new SeededRandomSource(7331));
        M07OpeningAllocationService secondService = new M07OpeningAllocationService(new RoleVariantConfig(), new SeededRandomSource(7331));
        AssertTrue(firstService.TryAllocate(contract, out OpeningRoleAllocationResult? first) && first is not null, "First seeded allocation should succeed.");
        AssertTrue(secondService.TryAllocate(contract, out OpeningRoleAllocationResult? second) && second is not null, "Second seeded allocation should succeed.");
        AssertSequenceEqual(first!.Assignments.Select(assignment => $"{assignment.PlayerId}:{assignment.BaseRoleId}:{assignment.VariantId}"),
            second!.Assignments.Select(assignment => $"{assignment.PlayerId}:{assignment.BaseRoleId}:{assignment.VariantId}"),
            "Equal injected seeds and contracts yield the same opening plan.");
        AssertEqual(first.FoundationUsesElevatorA, second.FoundationUsesElevatorA, "Elevator A/B selection remains fixed for the round plan.");
    }

    private static void VariantStateCleanupClearsCooldownAndRoundBinding()
    {
        PlayerVariantState state = new PlayerVariantState(17, 81, RoleVariantCatalog.Create93953(), 0d);
        state.StartCooldown("scp939.53.hidden_lurking", 2d, 50d);
        AssertTrue(!state.IsReady("scp939.53.hidden_lurking", 3d), "Ability starts on cooldown after activation.");

        Scp93953AmbushState ambush = new Scp93953AmbushState();
        ambush.ObservePosition(0d, 0d, 0d, 0d);
        AssertTrue(ambush.IsArmed(3d), "Passive state is armed before cleanup.");
        Scp93989SuppressionState suppression = new Scp93989SuppressionState();
        suppression.OnSuccessfulEnemyHit(12, 0d);
        AssertTrue(suppression.IsActive(12, 1d), "Slow state is active before cleanup.");
        Scp939101RegenerationState regeneration = new Scp939101RegenerationState();
        regeneration.OnDamage(0d);
        Scp939101FearRadiusState fear = new Scp939101FearRadiusState();
        fear.Update(new[] { new KeyValuePair<int, double>(22, 2d) }, 3d);

        state.Cleanup();
        ambush.Reset();
        suppression.Clear();
        regeneration.Reset();
        fear.Clear();
        AssertTrue(!state.IsActive(17), "Cleanup invalidates this round-local variant state.");
        AssertNear(0d, state.CooldownRemaining("scp939.53.hidden_lurking", 3d), 0.000001d, "Cleanup discards cooldown state.");
        AssertTrue(!ambush.IsArmed(10d), "Cleanup clears the stationary charge.");
        AssertTrue(!suppression.IsActive(12, 10d), "Cleanup clears target slow leases.");
        AssertEqual(0, regeneration.Advance(10d), "Cleanup cancels pending regeneration.");
        AssertEqual(1, fear.Update(new[] { new KeyValuePair<int, double>(22, 2d) }, 3d).Count, "After cleanup, a later visit counts as a fresh radius entry.");
    }

    private static void AllDisabled939VariantsUseVanillaFallback()
    {
        RoleVariantConfig config = new RoleVariantConfig
        {
            Scp93953Enabled = false,
            Scp93989Enabled = false,
            Scp939101Enabled = false,
        };
        M07OpeningAllocationService service = new M07OpeningAllocationService(config, new SeededRandomSource(3939));
        OpeningRoleAllocationContract contract = new OpeningRoleAllocationContract(
            39,
            Enumerable.Range(1, 7),
            scpSlots: 7,
            securityOpeningPoolSlots: 0,
            classDSlots: 0,
            scientistSlots: 0,
            openingPopulation: 7,
            populationTier: "A");

        AssertTrue(service.TryAllocate(contract, out OpeningRoleAllocationResult? result) && result is not null,
            "Turning every 939 variant off must still leave enough candidates for a seven-SCP opening roster.");
        AssertTrue(result!.CandidateScpVariantIds.Contains("scp.scp939.vanilla"), "The vanilla 939 fallback must appear when all custom variants are disabled.");
        AssertEqual(7, result.SelectedScpVariantIds.Count, "The full seven-slot SCP roster remains allocatable.");
    }

    private static RoleVariantDefinition CreatePolicyVariant(string id, bool unique, int maxPerRound)
    {
        return new RoleVariantDefinition
        {
            VariantId = id,
            DisplayName = id,
            BaseRoleId = "Scp939",
            Faction = RoleFaction.Scp,
            Category = RoleVariantCategory.Scp,
            Unique = unique,
            MaxPerRound = maxPerRound,
            Weight = 1d,
        };
    }

    private sealed class FakeAbilityBehavior : IActiveAbilityBehavior
    {
        public int ActivationCount { get; private set; }

        public bool CanActivate(PlayerVariantState state, double now, out string reasonCode)
        {
            reasonCode = "Ready";
            return true;
        }

        public bool Activate(PlayerVariantState state, double now, out string reasonCode)
        {
            ActivationCount++;
            reasonCode = "Activated";
            return true;
        }
    }

    private static IReadOnlyList<object> CreateScpRoster()
    {
        Type catalogType = RequiredType("EmergencyEvents.RoleVariants.Definitions.RoleVariantCatalog");
        MethodInfo create = catalogType.GetMethod("CreatePhase1ScpRoster", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException("Expected RoleVariantCatalog.CreatePhase1ScpRoster.");
        string[] supportedRoles = { "Scp049", "Scp079", "Scp096", "Scp106", "Scp173", "Scp3114", "Scp939" };
        return Enumerate(create.Invoke(null, new object[] { supportedRoles }));
    }

    private static IReadOnlyList<object> AllocateScps(IReadOnlyList<object> candidates, int count, int seed)
    {
        MethodInfo allocate = RequiredStaticMethod("EmergencyEvents.RoleVariants.Allocation.ScpRosterAllocator", "Allocate");
        ParameterInfo[] parameters = allocate.GetParameters();
        if (parameters.Length < 3)
        {
            throw new InvalidOperationException("ScpRosterAllocator.Allocate must accept an injected random source.");
        }

        Array typedCandidates = CreateTypedArray(candidates[0].GetType(), candidates);
        object? result = allocate.Invoke(null, BuildAllocationArguments(parameters, count, typedCandidates, seed, null));
        return Enumerate(result);
    }

    private static object?[] BuildAllocationArguments(ParameterInfo[] parameters, int count, Array candidates, int seed, object? compatibility)
    {
        object?[] arguments = new object?[parameters.Length];
        arguments[0] = count;
        arguments[1] = candidates;
        arguments[2] = new SeededRandomSource(seed);
        if (arguments.Length > 3)
        {
            arguments[3] = null;
        }

        if (arguments.Length > 4)
        {
            arguments[4] = compatibility;
        }

        return arguments;
    }

    private static object CreateVariant(string variantId, string baseRoleId, int activeSlotCount)
    {
        Type definitionType = RequiredType("EmergencyEvents.RoleVariants.Definitions.RoleVariantDefinition");
        object definition = Activator.CreateInstance(definitionType) ?? throw new InvalidOperationException("Could not create role definition.");
        Set(definition, "VariantId", variantId);
        Set(definition, "DisplayName", variantId);
        Set(definition, "BaseRoleId", baseRoleId);
        Set(definition, "Weight", 1d);
        Set(definition, "MaxPerRound", 1);

        PropertyInfo activeAbilitiesProperty = definitionType.GetProperty("ActiveAbilities")
            ?? throw new InvalidOperationException("Expected RoleVariantDefinition.ActiveAbilities.");
        Type activeType = activeAbilitiesProperty.PropertyType.GetGenericArguments()[0];
        IList activeAbilities = (IList)(activeAbilitiesProperty.GetValue(definition)
            ?? throw new InvalidOperationException("ActiveAbilities must be initialized."));
        for (int index = 0; index < activeSlotCount; index++)
        {
            object ability = Activator.CreateInstance(activeType) ?? throw new InvalidOperationException("Could not create active ability definition.");
            Set(ability, "AbilityId", $"test.slot{index + 1}");
            Set(ability, "DisplayName", $"Test Slot {index + 1}");
            Set(ability, "Slot", index + 1);
            activeAbilities.Add(ability);
        }

        return definition;
    }

    private static Delegate BuildConstantDelegate(Type delegateType, bool value)
    {
        MethodInfo invoke = delegateType.GetMethod("Invoke") ?? throw new InvalidOperationException("Compatibility hook must be a delegate.");
        ParameterExpression[] parameters = Array.ConvertAll(invoke.GetParameters(), parameter => Expression.Parameter(parameter.ParameterType, parameter.Name));
        return Expression.Lambda(delegateType, Expression.Constant(value), parameters).Compile();
    }

    private static Array CreateTypedArray(Type elementType, IEnumerable<object> values)
    {
        object[] items = values.ToArray();
        Array array = Array.CreateInstance(elementType, items.Length);
        for (int index = 0; index < items.Length; index++)
        {
            array.SetValue(items[index], index);
        }

        return array;
    }

    private static Type RequiredType(string fullName)
    {
        return typeof(Program).Assembly.GetType(fullName)
            ?? throw new InvalidOperationException($"Expected type {fullName}.");
    }

    private static MethodInfo RequiredStaticMethod(string typeName, string methodName)
    {
        return RequiredType(typeName).GetMethod(methodName, BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"Expected public static {typeName}.{methodName}.");
    }

    private static T Read<T>(object target, string propertyName)
    {
        object? value = target.GetType().GetProperty(propertyName)?.GetValue(target);
        if (value is T typed)
        {
            return typed;
        }

        throw new InvalidOperationException($"Expected {propertyName} to be {typeof(T).Name}; got {value ?? "<null>"}.");
    }

    private static void Set(object target, string propertyName, object value)
    {
        PropertyInfo? property = target.GetType().GetProperty(propertyName);
        if (property is null)
        {
            throw new InvalidOperationException($"Expected property {propertyName}.");
        }

        object assigned = property.PropertyType.IsEnum ? Enum.ToObject(property.PropertyType, value) : value;
        property.SetValue(target, assigned);
    }

    private static IReadOnlyList<object> Enumerate(object? value)
    {
        if (value is not IEnumerable enumerable)
        {
            return Array.Empty<object>();
        }

        List<object> items = new List<object>();
        foreach (object? item in enumerable)
        {
            if (item is not null)
            {
                items.Add(item);
            }
        }

        return items;
    }

    private static void AssertSplit(MethodInfo allocate, int slots, int expectedGuards, int expectedInfiltrators, string? expectedReason)
    {
        object? result = allocate.Invoke(null, new object[] { slots });
        if (result is null)
        {
            throw new InvalidOperationException("Security allocation returned null.");
        }

        AssertProperty(result, "FacilityGuardCount", expectedGuards);
        AssertProperty(result, "ChaosInfiltratorCount", expectedInfiltrators);
        AssertProperty(result, "FallbackReason", expectedReason);
    }

    private static void AssertProperty(object target, string propertyName, object? expected)
    {
        PropertyInfo? property = target.GetType().GetProperty(propertyName);
        if (property is null)
        {
            throw new InvalidOperationException($"Expected allocation property {propertyName}.");
        }

        object? actual = property.GetValue(target);
        if (!Equals(expected, actual))
        {
            throw new InvalidOperationException($"Expected {propertyName}={expected ?? "<null>"}; got {actual ?? "<null>"}.");
        }
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message} Expected={expected}; Actual={actual}.");
        }
    }

    private static void AssertNear(double expected, double actual, double tolerance, string message)
    {
        if (Math.Abs(expected - actual) > tolerance)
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
}
