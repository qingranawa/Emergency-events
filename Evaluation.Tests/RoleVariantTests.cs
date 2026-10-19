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
using EmergencyEvents.RoleVariants.Validation;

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
        yield return ("M07 Maynard's SCP faction override applies to faction and ally resolution", FactionIdentityHonorsMaynardOverride);
        yield return ("M07 shared HUD composes priority and expires fragments", SharedHudComposesAndExpiresFragments);
        yield return ("M07 ability runtime binds one slot and isolates cooldown by RoundId", AbilityRuntimeBindsSlotAndRound);
        yield return ("M07 disabled preserves the existing M01 opening allocator path", M07DisabledReturnsNoOpeningPlan);
        yield return ("M07 current 16-45 composition rows preserve totals and have no odd Security pools", CompositionRowsPublishCombinedSecurityPool);
        yield return ("M07 consumes M01 slots and produces stable per-round Guard and Infiltrator split", OpeningAllocationConsumesContract);
        yield return ("M07 selection excludes spectator, tutorial, and zombie roles", CatalogExcludesUnsupportedNonScps);
        yield return ("M07 allocator applies max-per-round and eligibility constraints", AllocatorAppliesSelectionConstraints);
        yield return ("M07 opening plan is repeatable with an injected seeded random source", OpeningAllocationIsDeterministic);
        yield return ("M07 role-change cleanup clears cooldown and passive runtime state", VariantStateCleanupClearsCooldownAndRoundBinding);
        yield return ("M07 denied role-change events are ignored by lifecycle handling", DeniedRoleChangeEventsAreIgnored);
        yield return ("M07 all disabled 939 variants preserve a vanilla 939 candidate", AllDisabled939VariantsUseVanillaFallback);
        yield return ("M07 human special quota follows the frozen small-roster table", HumanVariantQuotaUsesFrozenTable);
        yield return ("M07 human allocator is repeatable with an injected random source", HumanVariantAllocationUsesInjectedRandomSource);
        yield return ("M07 human allocator falls back to vanilla when unique pool is exhausted", HumanVariantAllocationFallsBackWhenPoolIsExhausted);
        yield return ("M07 D-Class catalog exposes eight unique Phase 2 identities", DClassCatalogDefinesUniqueVariants);
        yield return ("M07 Scientist catalog separates ordinary, named and SCP identities", ScientistCatalogDefinesBadgeAndFactionPolicies);
        yield return ("M07 one Scientist slot selects exactly one Horseman", ScientistAllocationSelectsOneHorseman);
        yield return ("M07 Maynard requires 079 and two special Scientist slots", MaynardRequires079AndTwoSpecialSlots);
        yield return ("M07 scientist allocation respects vanilla fallback and unique specialists", ScientistAllocationFallsBackWithoutDuplicates);
        yield return ("M07 opening allocation assigns each D-Class and Scientist slot once", OpeningAllocationAssignsHumanVariantsWithoutChangingSlots);
        yield return ("M07 modifier leases compose, expire and remove by source", M07ModifierLeasesAreSourceOwned);
        yield return ("M07 effect ownership preserves pre-existing and shared effects", M07EffectOwnershipPreservesOtherSources);
        yield return ("M07 D-9341 blocks only its first fatal hit", D9341SurvivalInstinctIsSingleUse);
        yield return ("M07 Veteran damage policy filters firearm bullets only", VeteranReductionFiltersDamageKind);
        yield return ("M07 Lucky damage immunity uses deterministic 15 percent rolls", LuckyImmunityUsesInjectedRandomSource);
        yield return ("M07 disaster boost follows warhead and bounded CASSIE windows", DisasterBoostEntersAndExits);
        yield return ("M07 infection explosion converts only each explosion-killed human once", InfectionExplosionIsBoundedPerTarget);
        yield return ("M07 poison refresh resets one source duration without stacking", InfectionPoisonRefreshesWithoutStacking);
        yield return ("M07 Bright transfer does not consume an unsupported commit", BrightTransferCountsOnlySupportedCommits);
        yield return ("M07 Clef proximity trigger respects its internal cooldown", ClefProximityUsesCooldown);
        yield return ("M07 Kondraki healing stops at exactly 150 HP", KondrakiHealingUses150Ceiling);
        yield return ("M07 Maynard kill growth maps current role families and caps at 300", MaynardHealthGrowthMapsRolesAndCaps);
        yield return ("M07 Maynard safe mode blocks both damage directions and expires", MaynardSafeModeBlocksAndExpires);
        yield return ("M07 shared Research SCP item pool is exact and deterministic", ResearchScpItemPoolUsesInjectedRandomSource);
        yield return ("M07 Research SCP items that cannot be generated leave the shared pool", ResearchScpItemPoolRemovesUnavailableItems);
        yield return ("M07 failed room/inventory checks do not pay or start cooldown", MaynardFailedActivationDoesNotCommit);
        yield return ("M07 Veteran suppression refreshes fire effects without exceeding window plus five seconds", VeteranSuppressionBoundsFireWindow);
        yield return ("M07 Experimenter only intercepts an identified SCP-207 or SCP-018 negative effect once", ExperimenterImmunityIsScopedToNegativeEffect);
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

    private static void FactionIdentityHonorsMaynardOverride()
    {
        AssertEqual(RoleFaction.Scp, FactionIdentity.Resolve("Scientist", RoleFaction.Scp), "Maynard retains Scientist BaseRole but M07 identity resolves as SCP.");
        AssertTrue(FactionIdentity.AreAllies("Scp939", null, "Scientist", RoleFaction.Scp), "SCP ability targeting treats Maynard as an ally.");
        AssertTrue(!FactionIdentity.AreAllies("Scientist", null, "Scientist", RoleFaction.Scp), "Foundation targeting treats Maynard as hostile.");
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

    private static void DeniedRoleChangeEventsAreIgnored()
    {
        AssertTrue(!RoleChangeEventPolicy.ShouldProcess(false), "Denied role-change events must not enter M07 lifecycle cleanup.");
        AssertTrue(RoleChangeEventPolicy.ShouldProcess(true), "Allowed role-change events must keep the existing M07 lifecycle path.");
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

    private static void HumanVariantQuotaUsesFrozenTable()
    {
        MethodInfo calculate = RequiredStaticMethod("EmergencyEvents.RoleVariants.Allocation.HumanVariantQuotaPolicy", "GetSpecialCount");
        (int Slots, int Special)[] expected =
        {
            (0, 0), (1, 1), (2, 1), (3, 2), (4, 3), (5, 3),
            (6, 4), (7, 5), (8, 6), (9, 6), (10, 7),
            (11, 8), (12, 8), (13, 9), (14, 10),
        };

        foreach ((int slots, int special) in expected)
        {
            object? actual = calculate.Invoke(null, new object[] { slots });
            AssertEqual(special, Convert.ToInt32(actual), $"The frozen quota for {slots} human slots must match.");
            if (slots >= 2)
            {
                AssertTrue(Convert.ToInt32(actual) <= slots - 1, "At least one slot remains vanilla when there are two or more players.");
            }
        }
    }

    private static void HumanVariantAllocationUsesInjectedRandomSource()
    {
        RoleVariantDefinition[] candidates =
        {
            CreatePolicyVariant("human.alpha", unique: true, maxPerRound: 1),
            CreatePolicyVariant("human.bravo", unique: true, maxPerRound: 1),
            CreatePolicyVariant("human.charlie", unique: true, maxPerRound: 1),
        };
        RoleVariantSelectionContext context = new RoleVariantSelectionContext(22, 8, "E");
        object first = AllocateHumans(5, candidates, new SeededRandomSource(404), context);
        object second = AllocateHumans(5, candidates, new SeededRandomSource(404), context);
        string[] firstIds = ReadSelectedDefinitions(first).Select(definition => definition.VariantId).ToArray();
        string[] secondIds = ReadSelectedDefinitions(second).Select(definition => definition.VariantId).ToArray();

        AssertSequenceEqual(firstIds, secondIds, "Equal seeds, candidate order and slots produce the same variants.");
        AssertEqual(3, firstIds.Length, "Five D-Class slots target three special variants.");
        AssertEqual(firstIds.Length, firstIds.Distinct(StringComparer.Ordinal).Count(), "Unique VariantIds cannot repeat in one roster.");
        AssertEqual(2, Read<int>(first, "VanillaCount"), "The remaining two slots stay vanilla.");
    }

    private static void HumanVariantAllocationFallsBackWhenPoolIsExhausted()
    {
        RoleVariantDefinition[] candidates =
        {
            CreatePolicyVariant("human.only", unique: true, maxPerRound: 1),
        };
        object allocation = AllocateHumans(
            4,
            candidates,
            new SeededRandomSource(77),
            new RoleVariantSelectionContext(23, 4, "E"));

        AssertEqual(1, ReadSelectedDefinitions(allocation).Count, "A unique candidate fills no more than one opening slot.");
        AssertEqual(3, Read<int>(allocation, "VanillaCount"), "Unfillable special slots fall back to vanilla.");
        AssertEqual("VariantPoolExhaustedFallback", Read<string?>(allocation, "FallbackReason"), "Pool exhaustion is explicit for diagnostics.");
    }

    private static object AllocateHumans(
        int slots,
        IReadOnlyList<RoleVariantDefinition> candidates,
        IRandomSource random,
        RoleVariantSelectionContext context)
    {
        MethodInfo allocate = RequiredStaticMethod("EmergencyEvents.RoleVariants.Allocation.HumanOpeningVariantAllocator", "Allocate");
        return allocate.Invoke(null, new object[] { slots, candidates, random, context })
            ?? throw new InvalidOperationException("HumanOpeningVariantAllocator.Allocate returned null.");
    }

    private static IReadOnlyList<RoleVariantDefinition> ReadSelectedDefinitions(object allocation)
    {
        object? value = allocation.GetType().GetProperty("SelectedVariants")?.GetValue(allocation);
        return value as IReadOnlyList<RoleVariantDefinition>
            ?? throw new InvalidOperationException("Human allocation must expose SelectedVariants.");
    }

    private static void DClassCatalogDefinesUniqueVariants()
    {
        IReadOnlyList<object> catalog = CreateHumanCatalog("EmergencyEvents.RoleVariants.Humans.DClassVariantCatalog");
        string[] expectedIds =
        {
            "dclass.d9341.survivor",
            "dclass.d11424.veteran",
            "dclass.d7294.musician",
            "dclass.d00341.observer",
            "dclass.d20384.experimenter",
            "dclass.d11424.lucky",
            "dclass.d2179.disaster-survivor",
            "dclass.d217.infection-carrier",
        };
        AssertSequenceEqual(expectedIds, catalog.Select(definition => Read<string>(definition, "VariantId")), "The Phase 2 D-Class pool uses the eight frozen stable IDs in catalog order.");

        foreach (object definition in catalog)
        {
            AssertEqual("ClassD", Read<string>(definition, "BaseRoleId"), "Every D-Class Variant retains the native ClassD role.");
            AssertEqual(RoleFaction.ClassD, Read<RoleFaction>(definition, "Faction"), "Every D-Class Variant is a ClassD ally.");
            AssertEqual(1, Read<int>(definition, "MaxPerRound"), "D-Class Variants are single-use per round.");
            object badge = Read<object>(definition, "Badge");
            AssertEqual(BadgeVisibility.AlliesOnly, Read<BadgeVisibility>(badge, "Visibility"), "D-Class special identity is allies-only.");
            AssertTrue(Read<bool>(badge, "ShowOverhead"), "D-Class special identity is overhead-visible.");
            AssertTrue(!Read<bool>(badge, "ShowInPlayerList"), "Ordinary D-Class Variants never request player-list badges.");
        }

        AssertEqual(100, Read<int>(FindHumanVariant(catalog, "dclass.d9341.survivor"), "InitialHealth"), "D-9341 keeps its configured initial HP.");
        AssertEqual(120, Read<int>(FindHumanVariant(catalog, "dclass.d11424.veteran"), "InitialHealth"), "Veteran keeps 120 HP.");
        AssertEqual(85, Read<int>(FindHumanVariant(catalog, "dclass.d11424.lucky"), "InitialHealth"), "The same display-number lucky role remains a distinct 85 HP Variant.");
        AssertEqual("D-11424", Read<string>(FindHumanVariant(catalog, "dclass.d11424.lucky"), "DisplayName").Split(' ')[0], "The duplicate source display number is preserved.");
        AssertTrue(catalog.All(definition => Read<object>(definition, "HumanVariantKind").ToString() == "DClass"), "D-Class definitions declare their human variant class.");
    }

    private static void ScientistCatalogDefinesBadgeAndFactionPolicies()
    {
        IReadOnlyList<object> catalog = CreateHumanCatalog("EmergencyEvents.RoleVariants.Humans.ScientistVariantCatalog");
        string[] expectedIds = { "doctor.bright", "doctor.clef", "doctor.kondraki", "doctor.gears", "scientist.iceberg", "scientist.light", "scientist.maynard" };
        AssertSequenceEqual(expectedIds, catalog.Select(definition => Read<string>(definition, "VariantId")), "All seven Phase 2 Scientist Variants use stable IDs.");
        AssertEqual(7, catalog.Select(definition => Read<string>(definition, "VariantId")).Distinct(StringComparer.Ordinal).Count(), "Every Scientist Variant ID is unique.");

        foreach (object definition in catalog)
        {
            AssertEqual("Scientist", Read<string>(definition, "BaseRoleId"), "Every Phase 2 doctor uses the native Scientist role.");
            AssertEqual(1, Read<int>(definition, "MaxPerRound"), "Scientist Variants cannot duplicate within a round.");
        }

        foreach (string id in new[] { "doctor.bright", "doctor.clef", "doctor.kondraki", "doctor.gears" })
        {
            object variant = FindHumanVariant(catalog, id);
            AssertEqual("NamedDoctor", Read<object>(variant, "HumanVariantKind").ToString(), "Four Horsemen are classified as NamedDoctor.");
            AssertEqual(BadgeVisibility.Global, Read<BadgeVisibility>(Read<object>(variant, "Badge"), "Visibility"), "Named doctors use Global badges.");
            AssertTrue(Read<bool>(Read<object>(variant, "Badge"), "ShowInPlayerList"), "Named doctors express Global player-list visibility in the badge model.");
        }

        foreach (string id in new[] { "scientist.iceberg", "scientist.light" })
        {
            object badge = Read<object>(FindHumanVariant(catalog, id), "Badge");
            AssertEqual(BadgeVisibility.AlliesOnly, Read<BadgeVisibility>(badge, "Visibility"), "Specialist Scientists are allied-only.");
            AssertTrue(!Read<bool>(badge, "ShowInPlayerList"), "Specialist Scientists do not request player-list badges.");
        }

        object maynard = FindHumanVariant(catalog, "scientist.maynard");
        AssertEqual(RoleFaction.Scp, Read<RoleFaction>(maynard, "Faction"), "Maynard is SCP to M07 while retaining Scientist BaseRole.");
        AssertEqual(BadgeVisibility.Global, Read<BadgeVisibility>(Read<object>(maynard, "Badge"), "Visibility"), "Maynard has a Global badge.");
        AssertEqual(2, Enumerate(Read<object>(maynard, "ActiveAbilities")).Count, "Maynard occupies only Active Slots 1 and 2.");
        AssertTrue(catalog.All(definition => Read<object>(definition, "ActiveAbilities") is IEnumerable), "Every Scientist role exposes data-driven active slots.");
    }

    private static void ScientistAllocationSelectsOneHorseman()
    {
        IReadOnlyList<object> catalog = CreateHumanCatalog("EmergencyEvents.RoleVariants.Humans.ScientistVariantCatalog");
        object first = AllocateScientists(1, catalog, new DeterministicRandomSource(0d), scp079Present: false, maynardRoomAvailable: true);
        object second = AllocateScientists(1, catalog, new DeterministicRandomSource(0.999999d), scp079Present: false, maynardRoomAvailable: true);
        object firstVariant = ReadHumanSelection(first).Single();
        object secondVariant = ReadHumanSelection(second).Single();

        AssertEqual("NamedDoctor", Read<object>(firstVariant, "HumanVariantKind").ToString(), "One special Scientist slot belongs to a Horseman.");
        AssertEqual("NamedDoctor", Read<object>(secondVariant, "HumanVariantKind").ToString(), "Every eligible single-slot selection belongs to a Horseman.");
        AssertTrue(Read<string>(firstVariant, "VariantId") != Read<string>(secondVariant, "VariantId"), "The injected random value selects different equal-weight Horsemen.");

        object full = AllocateScientists(10, catalog, new SeededRandomSource(18), scp079Present: true, maynardRoomAvailable: true);
        AssertEqual(1, ReadHumanSelection(full).Count(variant => Read<object>(variant, "HumanVariantKind").ToString() == "NamedDoctor"), "A round can never receive two Horsemen.");
    }

    private static void MaynardRequires079AndTwoSpecialSlots()
    {
        IReadOnlyList<object> catalog = CreateHumanCatalog("EmergencyEvents.RoleVariants.Humans.ScientistVariantCatalog");
        object without079 = AllocateScientists(3, catalog, new SeededRandomSource(88), scp079Present: false, maynardRoomAvailable: true);
        object oneSpecial = AllocateScientists(1, catalog, new SeededRandomSource(89), scp079Present: true, maynardRoomAvailable: true);
        object eligible = AllocateScientists(3, catalog, new SeededRandomSource(90), scp079Present: true, maynardRoomAvailable: true);
        object noRoom = AllocateScientists(3, catalog, new SeededRandomSource(90), scp079Present: true, maynardRoomAvailable: false);

        AssertTrue(ReadHumanSelection(without079).All(variant => Read<string>(variant, "VariantId") != "scientist.maynard"), "Maynard is ineligible unless SCP-079 appears in the selected opening roster.");
        AssertTrue(ReadHumanSelection(oneSpecial).All(variant => Read<string>(variant, "VariantId") != "scientist.maynard"), "The sole special slot gives priority to a Horseman.");
        AssertTrue(ReadHumanSelection(eligible).Any(variant => Read<string>(variant, "VariantId") == "scientist.maynard"), "079 plus two special slots requires Maynard.");
        AssertTrue(ReadHumanSelection(noRoom).All(variant => Read<string>(variant, "VariantId") != "scientist.maynard"), "No safe 079 room means no Maynard assignment.");
        AssertTrue(Enumerate(Read<object>(noRoom, "FallbackReasons")).Any(reason => Convert.ToString(reason) == "MaynardSpawnRoomUnavailable"), "The safe spawn fallback has a stable reason code.");
    }

    private static void ScientistAllocationFallsBackWithoutDuplicates()
    {
        IReadOnlyList<object> catalog = CreateHumanCatalog("EmergencyEvents.RoleVariants.Humans.ScientistVariantCatalog");
        object allocation = AllocateScientists(8, catalog, new SeededRandomSource(933), scp079Present: false, maynardRoomAvailable: true);
        string[] selected = ReadHumanSelection(allocation).Select(variant => Read<string>(variant, "VariantId")).ToArray();
        AssertEqual(selected.Length, selected.Distinct(StringComparer.Ordinal).Count(), "No Scientist Variant repeats.");
        AssertEqual(1, selected.Count(id => id.StartsWith("doctor.", StringComparison.Ordinal)), "The Four Horsemen category contributes at most one doctor.");
        AssertEqual(8 - selected.Length, Read<int>(allocation, "VanillaCount"), "All unused special quota is vanilla Scientist fallback.");
        AssertEqual(HumanVariantQuotaPolicy.GetSpecialCount(8), Read<int>(allocation, "TargetSpecialCount"), "Scientist and D-Class use the same quota table.");
    }

    private static IReadOnlyList<object> CreateHumanCatalog(string typeName)
    {
        Type catalogType = RequiredType(typeName);
        MethodInfo create = catalogType.GetMethod("Create", BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"Expected {typeName}.Create().");
        return Enumerate(create.Invoke(null, Array.Empty<object>()));
    }

    private static void OpeningAllocationAssignsHumanVariantsWithoutChangingSlots()
    {
        const int classDSlots = 4;
        const int scientistSlots = 3;
        int total = 3 + 4 + classDSlots + scientistSlots;
        OpeningRoleAllocationContract contract = new OpeningRoleAllocationContract(
            31,
            Enumerable.Range(1, total),
            scpSlots: 3,
            securityOpeningPoolSlots: 4,
            classDSlots: classDSlots,
            scientistSlots: scientistSlots,
            openingPopulation: total,
            populationTier: "E");
        M07OpeningAllocationService service = new M07OpeningAllocationService(new RoleVariantConfig(), new SeededRandomSource(3131));

        AssertTrue(service.TryAllocate(contract, out OpeningRoleAllocationResult? result) && result is not null, "The active M07 allocator returns the complete opening plan.");
        AssertEqual(total, result!.Assignments.Count, "M07 preserves every M01 opening slot exactly once.");
        AssertEqual(classDSlots, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.ClassD), "Every ClassD slot is emitted by M07.");
        AssertEqual(scientistSlots, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.Scientist), "Every Scientist slot is emitted by M07.");
        AssertEqual(3, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.ClassD && assignment.VariantId is not null), "Four D-Class slots allocate three unique special Variants.");
        AssertEqual(2, result.Assignments.Count(assignment => assignment.Kind == OpeningRoleAssignmentKind.Scientist && assignment.VariantId is not null), "Three Scientist slots allocate two special Variants.");
        AssertEqual(0, result.RemainingPlayerIds.Count, "A complete M07 allocation does not leave assigned opening slots behind.");
        AssertEqual(3, ReadStringList(result, "SelectedDClassVariantIds").Count, "D-Class roster diagnostics identify selected Variants.");
        AssertEqual(2, ReadStringList(result, "SelectedScientistVariantIds").Count, "Scientist roster diagnostics identify selected Variants.");
    }

    private static void M07ModifierLeasesAreSourceOwned()
    {
        Type type = RequiredType("EmergencyEvents.RoleVariants.Abilities.M07ModifierLeaseService");
        object service = Activator.CreateInstance(type) ?? throw new InvalidOperationException("Could not create modifier lease service.");
        Type kindType = RequiredType("EmergencyEvents.RoleVariants.Abilities.VariantModifierKind");
        object speedKind = Enum.Parse(kindType, "MovementSpeed");
        type.GetMethod("SetMultiplier")!.Invoke(service, new object[] { 44, "light.aura", speedKind, 1.05d, 2d });
        type.GetMethod("SetMultiplier")!.Invoke(service, new object[] { 44, "d9341.escape", speedKind, 1.30d, 8d });
        MethodInfo get = type.GetMethod("GetCombinedMultiplier")!;

        AssertNear(1.365d, Convert.ToDouble(get.Invoke(service, new object[] { 44, speedKind, 1d })), 0.000001d, "Independent source leases compose multiplicatively.");
        AssertNear(1.30d, Convert.ToDouble(get.Invoke(service, new object[] { 44, speedKind, 3d })), 0.000001d, "Expired leases stop contributing without affecting another source.");
        type.GetMethod("Release")!.Invoke(service, new object[] { 44, "d9341.escape" });
        AssertNear(1d, Convert.ToDouble(get.Invoke(service, new object[] { 44, speedKind, 3d })), 0.000001d, "Releasing one source preserves only remaining active leases.");
    }

    private static void M07EffectOwnershipPreservesOtherSources()
    {
        Type type = RequiredType("EmergencyEvents.RoleVariants.Abilities.M07EffectLeaseBook");
        object book = Activator.CreateInstance(type) ?? throw new InvalidOperationException("Could not create effect lease book.");
        MethodInfo acquire = type.GetMethod("Acquire")!;
        MethodInfo release = type.GetMethod("Release")!;

        AssertTrue(!(bool)acquire.Invoke(book, new object[] { 8, "Scp1853", "musician.passive", true })!, "An effect already active before M07 is not claimed or re-applied.");
        AssertTrue(!(bool)release.Invoke(book, new object[] { 8, "Scp1853", "musician.passive" })!, "M07 must not remove the pre-existing effect.");
        AssertTrue((bool)acquire.Invoke(book, new object[] { 9, "Fade", "clef.active", false })!, "M07 applies a new effect when no external source already has it.");
        AssertTrue(!(bool)acquire.Invoke(book, new object[] { 9, "Fade", "other.m07.source", true })!, "A second M07 source shares the existing effect without re-applying it.");
        AssertTrue(!(bool)release.Invoke(book, new object[] { 9, "Fade", "clef.active" })!, "The effect stays while another M07 source owns a lease.");
        AssertTrue((bool)release.Invoke(book, new object[] { 9, "Fade", "other.m07.source" })!, "Only the last M07-owned source asks the adapter to remove the effect.");
    }

    private static void D9341SurvivalInstinctIsSingleUse()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.D9341SurvivalState");
        MethodInfo prevent = state.GetType().GetMethod("TryPreventFatalHit")!;
        AssertTrue((bool)prevent.Invoke(state, new object[] { 8d, 12d })!, "The first would-be lethal hit is prevented.");
        AssertTrue(!(bool)prevent.Invoke(state, new object[] { 1d, 12d })!, "The life-saving passive never triggers twice.");
        AssertTrue(!(bool)prevent.Invoke(state, new object[] { 50d, 5d })!, "Non-fatal damage does not consume the one-time save.");
    }

    private static void VeteranReductionFiltersDamageKind()
    {
        Type kindType = RequiredType("EmergencyEvents.RoleVariants.Humans.DClassDamageKind");
        MethodInfo multiplier = RequiredStaticMethod("EmergencyEvents.RoleVariants.Humans.DClassAbilityPolicies", "GetVeteranDamageMultiplier");
        object bullet = Enum.Parse(kindType, "FirearmBullet");
        object scpMelee = Enum.Parse(kindType, "ScpMelee");
        object fall = Enum.Parse(kindType, "Fall");
        AssertNear(0.85d, Convert.ToDouble(multiplier.Invoke(null, new[] { bullet, (object)0.15d })), 0.000001d, "Veteran takes 15 percent less firearm bullet damage.");
        AssertNear(1d, Convert.ToDouble(multiplier.Invoke(null, new[] { scpMelee, (object)0.15d })), 0.000001d, "Veteran's passive does not reduce SCP melee.");
        AssertNear(1d, Convert.ToDouble(multiplier.Invoke(null, new[] { fall, (object)0.15d })), 0.000001d, "Veteran's passive does not reduce fall damage.");
    }

    private static void LuckyImmunityUsesInjectedRandomSource()
    {
        MethodInfo shouldAvoid = RequiredStaticMethod("EmergencyEvents.RoleVariants.Humans.DClassAbilityPolicies", "ShouldLuckyAvoidDamage");
        AssertTrue((bool)shouldAvoid.Invoke(null, new object[] { new DeterministicRandomSource(0.149999d), 0.15d })!, "A deterministic roll below 15 percent completely avoids the damage.");
        AssertTrue(!(bool)shouldAvoid.Invoke(null, new object[] { new DeterministicRandomSource(0.15d), 0.15d })!, "A roll exactly at the configured boundary does not trigger.");
    }

    private static void DisasterBoostEntersAndExits()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.DisasterBoostState");
        MethodInfo beginCassie = state.GetType().GetMethod("BeginCassieWindow")!;
        MethodInfo setWarhead = state.GetType().GetMethod("SetWarheadActive")!;
        MethodInfo active = state.GetType().GetMethod("IsActive")!;

        AssertTrue((bool)active.Invoke(state, new object[] { 0d })! == false, "No emergency gives no speed modifier.");
        setWarhead.Invoke(state, new object[] { true });
        AssertTrue((bool)active.Invoke(state, new object[] { 1d })!, "Active Alpha Warhead enables the boost.");
        setWarhead.Invoke(state, new object[] { false });
        beginCassie.Invoke(state, new object[] { 10d, 4d });
        AssertTrue((bool)active.Invoke(state, new object[] { 13d })!, "The bounded CASSIE announcement window enables the boost.");
        AssertTrue(!(bool)active.Invoke(state, new object[] { 14d })!, "The CASSIE boost expires rather than staying permanent.");
    }

    private static void InfectionExplosionIsBoundedPerTarget()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.InfectionExplosionState");
        MethodInfo record = state.GetType().GetMethod("TryRecordConversion")!;
        AssertTrue((bool)record.Invoke(state, new object[] { 50, true, true })!, "A human killed by this explosion is eligible for one conversion.");
        AssertTrue(!(bool)record.Invoke(state, new object[] { 50, true, true })!, "The same target cannot be hit or transformed twice.");
        AssertTrue(!(bool)record.Invoke(state, new object[] { 51, false, true })!, "An SCP, spectator, disconnected, or previously dead target is ineligible.");
        AssertTrue(!(bool)record.Invoke(state, new object[] { 52, true, false })!, "A surviving target is not transformed.");
    }

    private static void InfectionPoisonRefreshesWithoutStacking()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.TargetPoisonState");
        MethodInfo refresh = state.GetType().GetMethod("Refresh")!;
        MethodInfo remaining = state.GetType().GetMethod("GetRemaining")!;
        refresh.Invoke(state, new object[] { 9, 0d, 5d });
        refresh.Invoke(state, new object[] { 9, 3d, 5d });
        AssertNear(5d, Convert.ToDouble(remaining.Invoke(state, new object[] { 9, 3d })), 0.000001d, "A repeated hit refreshes five seconds from now instead of stacking duration.");
        AssertNear(0d, Convert.ToDouble(remaining.Invoke(state, new object[] { 9, 8d })), 0.000001d, "The poison lease expires after five seconds.");
    }

    private static void BrightTransferCountsOnlySupportedCommits()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.BrightTransferState");
        MethodInfo commit = state.GetType().GetMethod("TryCommitTransfer")!;
        PropertyInfo count = state.GetType().GetProperty("CommittedTransfers")!;
        AssertTrue(!(bool)commit.Invoke(state, new object[] { false })!, "No safe body-swap primitive means no possession commit.");
        AssertEqual(0, Convert.ToInt32(count.GetValue(state)), "Unsupported possession does not consume one of two uses.");
        AssertTrue((bool)commit.Invoke(state, new object[] { true })!, "A supported transfer consumes the first use.");
        AssertTrue((bool)commit.Invoke(state, new object[] { true })!, "A supported transfer consumes the second use.");
        AssertTrue(!(bool)commit.Invoke(state, new object[] { true })!, "A third transfer is prohibited.");
    }

    private static void ClefProximityUsesCooldown()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.ProximityCooldownState");
        MethodInfo trigger = state.GetType().GetMethod("TryTrigger")!;
        AssertTrue((bool)trigger.Invoke(state, new object[] { 0d, 40d })!, "The first SCP entry into range triggers the passive.");
        AssertTrue(!(bool)trigger.Invoke(state, new object[] { 39.9d, 40d })!, "One SCP waiting nearby cannot trigger repeatedly during the cooldown.");
        AssertTrue((bool)trigger.Invoke(state, new object[] { 40d, 40d })!, "The 40 second internal cooldown expires exactly.");
    }

    private static void KondrakiHealingUses150Ceiling()
    {
        MethodInfo heal = RequiredStaticMethod("EmergencyEvents.RoleVariants.Humans.ScientistAbilityPolicies", "KondrakiHeal");
        AssertNear(150d, Convert.ToDouble(heal.Invoke(null, new object[] { 145d, 10d })), 0.000001d, "Kondraki healing clamps at the exact 150 HP ceiling.");
        AssertNear(180d, Convert.ToDouble(heal.Invoke(null, new object[] { 180d, 10d })), 0.000001d, "Initial health above 150 is not reduced by the passive ceiling.");
    }

    private static void MaynardHealthGrowthMapsRolesAndCaps()
    {
        MethodInfo bonus = RequiredStaticMethod("EmergencyEvents.RoleVariants.Humans.MaynardMaxHealthPolicy", "GetKillBonus");
        AssertEqual(2, Convert.ToInt32(bonus.Invoke(null, new object[] { "ClassD" })), "Class-D kills add 2 MaxHP.");
        AssertEqual(2, Convert.ToInt32(bonus.Invoke(null, new object[] { "Scientist" })), "Scientist kills add 2 MaxHP.");
        AssertEqual(3, Convert.ToInt32(bonus.Invoke(null, new object[] { "FacilityGuard" })), "Facility Guard maps to the Guard/Tutorial category.");
        AssertEqual(5, Convert.ToInt32(bonus.Invoke(null, new object[] { "ChaosConscript" })), "Current Chaos Conscript maps to the rifleman/private category.");
        AssertEqual(5, Convert.ToInt32(bonus.Invoke(null, new object[] { "NtfSpecialist" })), "Current MTF Specialist uses the nearest private-equivalent damage role family.");
        AssertEqual(6, Convert.ToInt32(bonus.Invoke(null, new object[] { "ChaosMarauder" })), "Current Chaos Marauder keeps the Marauder category.");
        AssertEqual(8, Convert.ToInt32(bonus.Invoke(null, new object[] { "ChaosRepressor" })), "Current `ChaosRepressor` is the SCP:SL 14.2.7 role equivalent of the spec's Suppressor.");
        Type resultType = RequiredType("EmergencyEvents.RoleVariants.Humans.MaynardHealthChange");
        MethodInfo apply = RequiredStaticMethod("EmergencyEvents.RoleVariants.Humans.MaynardMaxHealthPolicy", "ApplyKill");
        object growth = apply.Invoke(null, new object[] { 298d, 298d, "ChaosRepressor" })!;
        AssertEqual(resultType, growth.GetType(), "Kill growth returns its max/current health delta together.");
        AssertNear(300d, Read<double>(growth, "MaxHealth"), 0.000001d, "Maynard never exceeds 300 MaxHP.");
        AssertNear(300d, Read<double>(growth, "Health"), 0.000001d, "Current HP increases by the same capped amount as MaxHP.");
    }

    private static void MaynardSafeModeBlocksAndExpires()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.MaynardSafeModeState");
        MethodInfo start = state.GetType().GetMethod("Start")!;
        MethodInfo incoming = state.GetType().GetMethod("BlocksIncomingDamage")!;
        MethodInfo outgoing = state.GetType().GetMethod("BlocksOutgoingDamage")!;
        start.Invoke(state, new object[] { 19L, 15d });
        AssertTrue((bool)incoming.Invoke(state, new object[] { 19L, 14d })!, "Safe mode blocks incoming damage before expiry.");
        AssertTrue((bool)outgoing.Invoke(state, new object[] { 19L, 14d })!, "Safe mode also blocks attacks before expiry.");
        AssertTrue(!(bool)incoming.Invoke(state, new object[] { 20L, 14d })!, "A stale RoundId cannot block a new round.");
        AssertTrue(!(bool)outgoing.Invoke(state, new object[] { 19L, 15d })!, "Both restrictions end at the 15 second boundary.");
    }

    private static void ResearchScpItemPoolUsesInjectedRandomSource()
    {
        Type type = RequiredType("EmergencyEvents.RoleVariants.Humans.ResearchScpItemPool");
        object pool = Activator.CreateInstance(type, new object[] { true, true, true, true })!
            ?? throw new InvalidOperationException("Could not create shared SCP item pool.");
        string[] names = Enum.GetNames(RequiredType("EmergencyEvents.RoleVariants.Humans.ResearchScpItem"));
        AssertSequenceEqual(new[] { "SCP207", "SCP018", "SCP268", "SCP1853" }, names, "Research items match the exact current SCP:SL 14.2.7 `ItemType` names.");
        MethodInfo select = type.GetMethod("Select")!;
        object first = select.Invoke(pool, new object[] { new DeterministicRandomSource(0d) })!;
        object last = select.Invoke(pool, new object[] { new DeterministicRandomSource(0.999999d) })!;
        AssertEqual("SCP207", first.ToString(), "The injected low boundary selects the first enabled item.");
        AssertEqual("SCP1853", last.ToString(), "The injected high boundary selects the last enabled item.");

        object filtered = Activator.CreateInstance(type, new object[] { false, true, false, false })!;
        AssertEqual("SCP018", select.Invoke(filtered, new object[] { new DeterministicRandomSource(0.5d) })!.ToString(), "Disabled items are removed before a deterministic selection.");
    }

    private static void ResearchScpItemPoolRemovesUnavailableItems()
    {
        Type type = RequiredType("EmergencyEvents.RoleVariants.Humans.ResearchScpItemPool");
        object pool = Activator.CreateInstance(type, new object[] { true, true, true, true })!
            ?? throw new InvalidOperationException("Could not create shared SCP item pool.");
        object unavailable = Enum.Parse(RequiredType("EmergencyEvents.RoleVariants.Humans.ResearchScpItem"), "SCP018");
        AssertTrue((bool)type.GetMethod("MarkUnavailable")!.Invoke(pool, new[] { unavailable })!, "A runtime generation failure removes that item.");
        AssertTrue(!(bool)type.GetMethod("MarkUnavailable")!.Invoke(pool, new[] { unavailable })!, "The same item is not removed twice.");
        object selected = type.GetMethod("Select")!.Invoke(pool, new object[] { new DeterministicRandomSource(0.999999d) })!;
        AssertEqual("SCP1853", selected.ToString(), "Deterministic selection uses the remaining eligible pool.");
    }

    private static void MaynardFailedActivationDoesNotCommit()
    {
        Type type = RequiredType("EmergencyEvents.RoleVariants.Humans.MaynardActivationPolicy");
        MethodInfo experiment = type.GetMethod("TryStartExperiment")!;
        object noRoom = experiment.Invoke(null, new object[] { false, 0d, 90d })!;
        object readyRoom = experiment.Invoke(null, new object[] { true, 0d, 90d })!;
        AssertEqual("MaynardSpawnRoomUnavailable", Read<string>(noRoom, "ReasonCode"), "A missing room rejects before cooldown is written.");
        AssertNear(0d, Read<double>(noRoom, "CooldownExpiresAt"), 0.000001d, "A failed room check keeps the ability ready.");
        AssertNear(90d, Read<double>(readyRoom, "CooldownExpiresAt"), 0.000001d, "Only a successful room check begins cooldown.");

        MethodInfo research = type.GetMethod("CanCommitResearch")!;
        AssertTrue(!(bool)research.Invoke(null, new object[] { 20, 20, false })!, "An inventory-full result does not commit health cost.");
        AssertTrue(!(bool)research.Invoke(null, new object[] { 20, 20, true })!, "The player must have strictly more HP than the 20 HP cost.");
        AssertTrue((bool)research.Invoke(null, new object[] { 21, 20, true })!, "A free inventory slot and HP >20 allow the item/cost transaction.");
    }

    private static void VeteranSuppressionBoundsFireWindow()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.VeteranSuppressionState");
        MethodInfo activate = state.GetType().GetMethod("Activate")!;
        MethodInfo fire = state.GetType().GetMethod("OnFire")!;
        MethodInfo shootingBoost = state.GetType().GetMethod("IsShootingBoostActive")!;
        MethodInfo effect = state.GetType().GetMethod("IsEffectActive")!;
        activate.Invoke(state, new object[] { 0d, 8d, 5d });
        AssertTrue(!(bool)shootingBoost.Invoke(state, new object[] { 1d })!, "The suppression window does not apply a firing effect before a shot.");
        AssertTrue((bool)fire.Invoke(state, new object[] { 7.9d })!, "A shot during the window refreshes the five-second firing effect.");
        AssertTrue((bool)shootingBoost.Invoke(state, new object[] { 7.9d })!, "The 1853/speed effect is active after fire refreshes it.");
        AssertTrue(!(bool)fire.Invoke(state, new object[] { 8.1d })!, "Firing after the eight-second window cannot extend the effect.");
        AssertTrue((bool)effect.Invoke(state, new object[] { 12.8d })!, "The final shot may leave up to five seconds of residue.");
        AssertTrue((bool)shootingBoost.Invoke(state, new object[] { 12.8d })!, "The final firing effect includes its bounded five-second speed residue.");
        AssertTrue(!(bool)effect.Invoke(state, new object[] { 12.9d })!, "The residue cannot exceed the original window end plus five seconds.");
    }

    private static void ExperimenterImmunityIsScopedToNegativeEffect()
    {
        object state = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.D20384AdaptationState");
        Type itemType = RequiredType("EmergencyEvents.RoleVariants.Humans.ResearchScpItem");
        object scp207 = Enum.Parse(itemType, "SCP207");
        object scp018 = Enum.Parse(itemType, "SCP018");
        MethodInfo intercept = state.GetType().GetMethod("TryPreventNegativeEffect")!;
        AssertTrue(!(bool)intercept.Invoke(state, new object[] { scp207, false })!, "An SCP-207 effect is not consumed before its item-specific negative damage is identified.");
        AssertTrue((bool)intercept.Invoke(state, new object[] { scp207, true })!, "The first identified SCP-207 negative effect is blocked.");
        AssertTrue(!(bool)intercept.Invoke(state, new object[] { scp018, true })!, "The passive is one-use per Variant life.");
        object fresh = CreatePolicyState("EmergencyEvents.RoleVariants.Humans.D20384AdaptationState");
        AssertTrue((bool)intercept.Invoke(fresh, new object[] { scp018, true })!, "An identified self-inflicted SCP-018 effect is supported.");
    }

    private static object CreatePolicyState(string typeName)
    {
        return Activator.CreateInstance(RequiredType(typeName))
            ?? throw new InvalidOperationException($"Could not create {typeName}.");
    }

    private static IReadOnlyList<string> ReadStringList(object target, string propertyName)
    {
        object? value = target.GetType().GetProperty(propertyName)?.GetValue(target);
        return Enumerate(value).Select(item => Convert.ToString(item) ?? string.Empty).ToArray();
    }

    private static object AllocateScientists(
        int slots,
        IReadOnlyList<object> candidates,
        IRandomSource random,
        bool scp079Present,
        bool maynardRoomAvailable)
    {
        MethodInfo allocate = RequiredStaticMethod("EmergencyEvents.RoleVariants.Allocation.ScientistOpeningAllocator", "Allocate");
        Type definitionType = RequiredType("EmergencyEvents.RoleVariants.Definitions.RoleVariantDefinition");
        object context = Activator.CreateInstance(RequiredType("EmergencyEvents.RoleVariants.Definitions.RoleVariantSelectionContext"), new object[] { 27L, slots, "E" })
            ?? throw new InvalidOperationException("Could not create Scientist selection context.");
        object? result = allocate.Invoke(null, new object[] { slots, CreateTypedArray(definitionType, candidates), random, context, scp079Present, maynardRoomAvailable });
        return result ?? throw new InvalidOperationException("ScientistOpeningAllocator.Allocate returned null.");
    }

    private static IReadOnlyList<object> ReadHumanSelection(object allocation)
    {
        object? value = allocation.GetType().GetProperty("SelectedVariants")?.GetValue(allocation);
        return Enumerate(value);
    }

    private static object FindHumanVariant(IReadOnlyList<object> variants, string variantId)
    {
        return variants.Single(variant => Read<string>(variant, "VariantId") == variantId);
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
