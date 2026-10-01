using System;
using System.Collections.Generic;
using System.Linq;
using EmergencyEvents.RoleVariants;
using EmergencyEvents.RoleVariants.Definitions;
using EmergencyEvents.RoleVariants.Scps;

namespace EmergencyEvents.Evaluation.Tests;

internal static class ScpAugmentationTests
{
    public static IEnumerable<(string Name, Action Body)> GetCases()
    {
        yield return ("M07 SCP-096 rage starts one speed lease and ends it once", Scp096RageIsIdempotent);
        yield return ("M07 SCP-106 movement bonus and unsupported stamina are explicit", Scp106CapabilitiesAreExplicit);
        yield return ("M07 SCP-079 starts at level two", Scp079InitialLevelIsTwo);
        yield return ("M07 SCP-079 adds five XP only to positive game grants", Scp079ExperienceBonusIsScoped);
        yield return ("M07 SCP-079 level four applies zero cost only to room blackout", Scp079LevelFourOnlyChangesRoomBlackout);
        yield return ("M07 SCP-079 level five halves area blackout and lockdown costs", Scp079LevelFiveHalvesAreaCosts);
        yield return ("M07 SCP-079 leaves unrelated ability costs unchanged", Scp079LeavesOtherCostsUnchanged);
        yield return ("M07 SCP-173 blink cooldown is multiplied by exactly 0.70", Scp173BlinkCooldownUsesMultiplier);
        yield return ("M07 SCP-173 collateral uses half current health and excludes primary victims", Scp173CollateralUsesCurrentHealth);
        yield return ("M07 SCP-173 collateral requires a hostile living human in radius", Scp173CollateralFiltersTargets);
        yield return ("M07 SCP-049-2 coordination refreshes ten seconds without stacking", Scp0492CoordinationRefreshesWithoutStacking);
        yield return ("M07 SCP-049 succession first inheritance uses configured health", First049SuccessionUsesConfiguredHealth);
        yield return ("M07 SCP-049 succession halves each inheritance and floors at 250", Later049SuccessionHalvesAndFloors);
        yield return ("M07 SCP-049 succession handles one death for each generation", SuccessionDeathIsHandledOncePerGeneration);
        yield return ("M07 SCP-049 succession selects highest HP then lowest player ID", SuccessionCandidateTieBreakIsStable);
        yield return ("M07 SCP-049-2 augmentation definition owns 700 HP and no active slots", Scp0492ProfileHasHealthAndNoActiveSlots);
        yield return ("M07 standard SCP augmentation catalog preserves all Phase 3 defaults", StandardScpCatalogPreservesPhase3Defaults);
        yield return ("M07 049 contamination cadence emits one tick and never catch-up bursts", ContaminationCadenceIsBounded);
        yield return ("M07 049 contamination targets hostile human factions only", ContaminationFiltersByFaction);
        yield return ("M07 173 door enhancement only raises damage for an allowed breakable door", Scp173DoorDamageRequiresBreakableAllowedDoor);
    }

    private static void Scp096RageIsIdempotent()
    {
        Scp096RageState state = new Scp096RageState();
        AssertTrue(state.TryBeginRage(), "First rage event should request the lease.");
        AssertFalse(state.TryBeginRage(), "Duplicate rage event must not request another lease.");
        AssertTrue(state.IsRaging, "Rage state should be active.");
        AssertTrue(state.EndRage(), "First calm event should release the lease.");
        AssertFalse(state.EndRage(), "Duplicate calm event must not release twice.");
    }

    private static void Scp106CapabilitiesAreExplicit()
    {
        AssertNear(1.15d, ScpAugmentationPolicy.Scp106MovementMultiplier(0.15d), 0.000001d, "106 speed multiplier follows configured +15%.");
        AssertEqual(ScpCapabilityStatus.UnsupportedByCurrentRole, ScpAugmentationPolicy.Scp106StaminaCapability, "Current SCP-106 role has no standard FPC sprint stamina drain surface.");
    }

    private static void Scp079InitialLevelIsTwo()
    {
        AssertEqual(2, ScpAugmentationPolicy.Scp079InitialLevel, "Opening 079 gets level two.");
    }

    private static void Scp079ExperienceBonusIsScoped()
    {
        AssertEqual(15, ScpAugmentationPolicy.ApplyScp079ExperienceBonus(10, isAllowed: true, isAdminGrant: false, 5), "A positive gameplay XP grant gains five XP.");
        AssertEqual(0, ScpAugmentationPolicy.ApplyScp079ExperienceBonus(0, isAllowed: true, isAdminGrant: false, 5), "Zero XP is unchanged.");
        AssertEqual(-3, ScpAugmentationPolicy.ApplyScp079ExperienceBonus(-3, isAllowed: true, isAdminGrant: false, 5), "Negative XP is unchanged.");
        AssertEqual(10, ScpAugmentationPolicy.ApplyScp079ExperienceBonus(10, isAllowed: false, isAdminGrant: false, 5), "Rejected XP grant is unchanged.");
        AssertEqual(10, ScpAugmentationPolicy.ApplyScp079ExperienceBonus(10, isAllowed: true, isAdminGrant: true, 5), "Admin XP grants are not increased.");
    }

    private static void Scp079LevelFourOnlyChangesRoomBlackout()
    {
        AssertNear(0d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(4, Scp079AbilityKind.RoomBlackout, 12d), 0.000001d, "Level four room blackout costs no auxiliary power.");
        AssertNear(12d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(4, Scp079AbilityKind.AreaBlackout, 12d), 0.000001d, "Area blackout is not reduced at level four.");
    }

    private static void Scp079LevelFiveHalvesAreaCosts()
    {
        AssertNear(25d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(5, Scp079AbilityKind.AreaBlackout, 50d), 0.000001d, "Area blackout is half cost at level five.");
        AssertNear(20d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(5, Scp079AbilityKind.AreaLockdown, 40d), 0.000001d, "Area lockdown is half cost at level five.");
    }

    private static void Scp079LeavesOtherCostsUnchanged()
    {
        AssertNear(23d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(5, Scp079AbilityKind.DoorInteraction, 23d), 0.000001d, "Door interaction keeps native power cost.");
        AssertNear(8d, ScpAugmentationPolicy.Get079AuxiliaryPowerCost(5, Scp079AbilityKind.CameraSwitch, 8d), 0.000001d, "Camera switch keeps native power cost.");
    }

    private static void Scp173BlinkCooldownUsesMultiplier()
    {
        AssertNear(7d, ScpAugmentationPolicy.Get173BlinkCooldown(10d, 0.70d), 0.000001d, "A ten-second native cooldown becomes seven seconds.");
    }

    private static void Scp173CollateralUsesCurrentHealth()
    {
        AssertNear(50d, ScpAugmentationPolicy.Get173CollateralDamage(100d, 0.50d), 0.000001d, "100 current HP yields 50 damage.");
        AssertNear(30d, ScpAugmentationPolicy.Get173CollateralDamage(60d, 0.50d), 0.000001d, "60 current HP yields 30 damage.");
    }

    private static void Scp173CollateralFiltersTargets()
    {
        AssertTrue(ScpAugmentationPolicy.Is173CollateralTarget(2d, 2d, primaryVictim: false, isAlive: true, isHuman: true, isHostile: true), "Hostile human at radius boundary is eligible.");
        AssertFalse(ScpAugmentationPolicy.Is173CollateralTarget(2.01d, 2d, primaryVictim: false, isAlive: true, isHuman: true, isHostile: true), "Outside target is rejected.");
        AssertFalse(ScpAugmentationPolicy.Is173CollateralTarget(1d, 2d, primaryVictim: true, isAlive: true, isHuman: true, isHostile: true), "Primary victim is excluded.");
        AssertFalse(ScpAugmentationPolicy.Is173CollateralTarget(1d, 2d, primaryVictim: false, isAlive: false, isHuman: true, isHostile: true), "Dead target is excluded.");
        AssertFalse(ScpAugmentationPolicy.Is173CollateralTarget(1d, 2d, primaryVictim: false, isAlive: true, isHuman: false, isHostile: true), "SCP target is excluded.");
        AssertFalse(ScpAugmentationPolicy.Is173CollateralTarget(1d, 2d, primaryVictim: false, isAlive: true, isHuman: true, isHostile: false), "Ally is excluded.");
    }

    private static void Scp0492CoordinationRefreshesWithoutStacking()
    {
        Scp0492CoordinationState state = new Scp0492CoordinationState();
        state.Refresh(7, 100d, 10d);
        state.Refresh(7, 105d, 10d);
        AssertTrue(state.IsActive(7, 114.999d), "Refresh renews ten-second lease.");
        AssertFalse(state.IsActive(7, 115d), "Lease expires ten seconds after refresh, with no stack.");
        AssertFalse(state.IsActive(8, 106d), "Lease does not cross RoundId.");
    }

    private static void First049SuccessionUsesConfiguredHealth()
    {
        Scp049SuccessionState state = new Scp049SuccessionState();
        AssertTrue(state.TryBeginDeath(), "First 049 death begins succession.");
        AssertNear(3700d, state.GetNextInheritanceStartHealth(3700d, 250d), 0.000001d, "First inheritance uses configured health.");
        AssertTrue(state.Commit(3700d), "Successful conversion commits the first generation.");
        AssertEqual(1, state.Generation, "First conversion is generation one.");
    }

    private static void Later049SuccessionHalvesAndFloors()
    {
        Scp049SuccessionState state = new Scp049SuccessionState();
        state.TryBeginDeath();
        state.Commit(3700d);
        state.TryBeginDeath();
        AssertNear(1850d, state.GetNextInheritanceStartHealth(3700d, 250d), 0.000001d, "Second generation halves first inheritance health.");
        state.Commit(1850d);
        state.TryBeginDeath();
        AssertNear(925d, state.GetNextInheritanceStartHealth(3700d, 250d), 0.000001d, "Third generation halves prior inheritance health.");
        state.Commit(925d);
        state.TryBeginDeath();
        state.Commit(462.5d);
        state.TryBeginDeath();
        AssertNear(250d, state.GetNextInheritanceStartHealth(3700d, 250d), 0.000001d, "Inheritance health floors at 250.");
        state.Commit(250d);
        state.TryBeginDeath();
        AssertNear(250d, state.GetNextInheritanceStartHealth(3700d, 250d), 0.000001d, "Later generations remain at the floor.");
    }

    private static void SuccessionDeathIsHandledOncePerGeneration()
    {
        Scp049SuccessionState state = new Scp049SuccessionState();
        AssertTrue(state.TryBeginDeath(), "First handling succeeds.");
        AssertFalse(state.TryBeginDeath(), "Duplicate event before commit is rejected.");
        AssertTrue(state.Commit(3700d), "Commit succeeds.");
        AssertTrue(state.TryBeginDeath(), "The next generation may begin one death.");
        AssertFalse(state.TryBeginDeath(), "Duplicate second-generation death is rejected.");
        AssertTrue(state.Commit(1850d), "A valid second-generation succession commits.");
        AssertFalse(state.Commit(925d), "Duplicate commit after completion is rejected.");
    }

    private static void SuccessionCandidateTieBreakIsStable()
    {
        Scp0492SuccessionCandidate? selected = Scp049SuccessionPolicy.SelectCandidate(new[]
        {
            new Scp0492SuccessionCandidate(9, 125d, true, true),
            new Scp0492SuccessionCandidate(4, 125d, true, true),
            new Scp0492SuccessionCandidate(2, 200d, false, true),
            new Scp0492SuccessionCandidate(1, 300d, true, false),
        });
        AssertTrue(selected is not null, "Eligible candidate exists.");
        AssertEqual(4, selected!.PlayerId, "Highest HP tie resolves to ascending player ID; ineligible candidates are ignored.");
    }

    private static void Scp0492ProfileHasHealthAndNoActiveSlots()
    {
        var profile = ScpAugmentationCatalog.CreateScp0492();
        AssertEqual(700, profile.InitialHealth, "All 049-2 augmentations use 700 initial/max HP.");
        AssertEqual(0, profile.ActiveAbilities.Count, "049-2 has no active ability slot.");
        AssertTrue(profile.PassiveAbilities.Any(ability => ability.AbilityId == "scp0492.succession"), "49-2 profile exposes succession.");
    }

    private static void StandardScpCatalogPreservesPhase3Defaults()
    {
        RoleVariantDefinition[] definitions = ScpAugmentationCatalog.Create(new RoleVariantConfig()).ToArray();
        RoleVariantDefinition Find(string id) => definitions.Single(definition => definition.VariantId == id);

        RoleVariantDefinition scp049 = Find("scp049.augmentation");
        AssertEqual(3700, scp049.InitialHealth, "SCP-049 starts at 3700 HP.");
        AssertEqual(1, scp049.ActiveAbilities.Count, "SCP-049 has only the replacement contamination active.");
        AssertEqual("scp049.contamination", scp049.ActiveAbilities[0].AbilityId, "Old plague infection is not registered beside contamination.");
        AssertEqual(90d, scp049.ActiveAbilities[0].CooldownSeconds, "Contamination defaults to 90-second cooldown.");
        AssertEqual(45d, scp049.ActiveAbilities[0].DurationSeconds, "Contamination defaults to 45 seconds.");
        AssertTrue(scp049.Badge is null, "Standard SCP enhancement does not add a special badge.");

        AssertEqual(3200, Find("scp096.augmentation").InitialHealth, "096 default health is preserved.");
        AssertEqual(3200, Find("scp106.augmentation").InitialHealth, "106 default health is preserved.");
        RoleVariantDefinition scp079 = Find("scp079.augmentation");
        AssertTrue(scp079.InitialHealth is null && scp079.ActiveAbilities.Count == 0, "079 remains a passive-only augmentation without changing native max health.");
        AssertTrue(scp079.PassiveAbilities.Any(ability => ability.AbilityId == "scp079.power_saver"), "079 includes the all-ability power saver passive.");
        AssertEqual(5000, Find("scp173.augmentation").InitialHealth, "173 default health is preserved.");
        AssertEqual(700, Find("scp0492.augmentation").InitialHealth, "049-2 default health is preserved.");
    }

    private static void ContaminationCadenceIsBounded()
    {
        Scp049ContaminationCadence cadence = new Scp049ContaminationCadence(0d, 1d);
        AssertFalse(cadence.TryAdvance(0.999d), "No damage tick occurs before one full second.");
        AssertTrue(cadence.TryAdvance(1d), "First tick occurs at one second.");
        AssertFalse(cadence.TryAdvance(1d), "A repeated scheduler call cannot damage twice in one tick.");
        AssertTrue(cadence.TryAdvance(8d), "A delayed scheduler turn still emits one damage tick.");
        AssertFalse(cadence.TryAdvance(8.1d), "A delayed turn does not cause a catch-up burst.");
    }

    private static void ContaminationFiltersByFaction()
    {
        AssertTrue(Scp049ContaminationPolicy.CanDamageFaction(RoleFaction.Foundation), "Foundation-aligned humans are hostile to SCP.");
        AssertTrue(Scp049ContaminationPolicy.CanDamageFaction(RoleFaction.Chaos), "Chaos humans are hostile to SCP.");
        AssertTrue(Scp049ContaminationPolicy.CanDamageFaction(RoleFaction.ClassD), "Class-D is hostile to SCP.");
        AssertFalse(Scp049ContaminationPolicy.CanDamageFaction(RoleFaction.Scp), "SCP allies, including 049-2 and Maynard's M07 faction, are immune.");
        AssertFalse(Scp049ContaminationPolicy.CanDamageFaction(RoleFaction.Unknown), "Unknown and non-human roles are not damaged.");
    }

    private static void Scp173DoorDamageRequiresBreakableAllowedDoor()
    {
        AssertTrue(ScpAugmentationPolicy.CanBoost173DoorDamage(isAllowed: true, isBreakable: true, isDestroyed: false), "An allowed breakable door can use the vanilla damage path.");
        AssertFalse(ScpAugmentationPolicy.CanBoost173DoorDamage(isAllowed: false, isBreakable: true, isDestroyed: false), "A cancelled door hit cannot be forced through.");
        AssertFalse(ScpAugmentationPolicy.CanBoost173DoorDamage(isAllowed: true, isBreakable: false, isDestroyed: false), "Unbreakable gates are untouched.");
        AssertFalse(ScpAugmentationPolicy.CanBoost173DoorDamage(isAllowed: true, isBreakable: true, isDestroyed: true), "Destroyed doors are not re-damaged.");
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

    private static void AssertTrue(bool value, string message)
    {
        if (!value)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertFalse(bool value, string message) => AssertTrue(!value, message);
}
