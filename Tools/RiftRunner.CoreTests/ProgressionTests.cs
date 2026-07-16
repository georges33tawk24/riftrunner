using System;
using System.Collections.Generic;
using RiftRunner.Progression;

public static class ProgressionTests
{
    [CoreTest("stage ratings count completion health and fragment goals")]
    public static void StageRatingsCountThreeGoals()
    {
        AssertEx.Equal(0, StageRatingModel.Calculate(false, true, true), "Expected an incomplete stage to receive no rating.");
        AssertEx.Equal(1, StageRatingModel.Calculate(true, false, false), "Expected completion to earn the first rating.");
        AssertEx.Equal(2, StageRatingModel.Calculate(true, true, false), "Expected the health goal to earn the second rating.");
        AssertEx.Equal(3, StageRatingModel.Calculate(true, true, true), "Expected the fragment goal to earn the third rating.");
    }

    [CoreTest("progression retains best ratings and unlocks stages sequentially through six")]
    public static void ProgressionRetainsBestRatingsAndUnlocksSequentialStages()
    {
        ProgressionService progression = new ProgressionService(new PlayerProgressData());

        AssertEx.Throws<InvalidOperationException>(
            () => progression.RecordStageCompletion(2, true, true),
            "Expected locked stages to reject completion.");

        progression.RecordStageCompletion(1, true, true);
        AssertEx.Equal(3, progression.Data.StageRatings[0], "Expected the first clear to record its three-star rating.");
        AssertEx.True(progression.Data.StageFragments[0],
            "Expected collected fragments to persist independently from ratings.");
        AssertEx.Equal(2, progression.Data.HighestUnlockedStage, "Expected stage one to unlock stage two.");

        progression.RecordStageCompletion(1, false, false);
        AssertEx.Equal(3, progression.Data.StageRatings[0], "Expected a replay not to lower the best rating.");
        AssertEx.True(progression.Data.StageFragments[0],
            "Expected a fragment to remain collected after a replay without it.");

        for (int stageNumber = 2; stageNumber <= 6; stageNumber++)
        {
            progression.RecordStageCompletion(stageNumber, false, false);
        }

        AssertEx.Equal(6, progression.Data.HighestUnlockedStage, "Expected stage unlocks to stop at the sixth stage.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => progression.RecordStageCompletion(7, true, true),
            "Expected stages outside the authored range to be rejected.");
    }

    [CoreTest("progression currency never becomes negative and detects overflow")]
    public static void ProgressionCurrencyNeverBecomesNegativeAndDetectsOverflow()
    {
        ProgressionService progression = new ProgressionService(new PlayerProgressData());

        AssertEx.False(progression.TrySpendCoins(1), "Expected spending more coins than owned to fail.");
        AssertEx.Equal(0, progression.Data.Coins, "Expected failed spending not to create negative currency.");

        progression.AddCurrency(10, 4);
        AssertEx.True(progression.TrySpendCoins(7), "Expected an affordable spend to succeed.");
        AssertEx.Equal(3, progression.Data.Coins, "Expected successful spending to deduct exactly the requested coins.");
        AssertEx.Equal(4, progression.Data.EnergyShards, "Expected energy shards to be retained.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => progression.AddCurrency(-1, 0),
            "Expected negative currency awards to be rejected.");

        ProgressionService nearLimit = new ProgressionService(new PlayerProgressData { Coins = int.MaxValue });
        AssertEx.Throws<OverflowException>(
            () => nearLimit.AddCurrency(1, 0),
            "Expected currency addition to reject integer overflow.");
        AssertEx.Equal(int.MaxValue, nearLimit.Data.Coins, "Expected failed overflow additions to leave the save unchanged.");
    }

    [CoreTest("progression owns weapon upgrades and hammer unlocks")]
    public static void ProgressionOwnsWeaponUpgradesAndHammerUnlocks()
    {
        ProgressionService progression = new ProgressionService(new PlayerProgressData());
        progression.AddCurrency(10, 0);

        AssertEx.True(progression.TryUpgradeWeapon(0, 7), "Expected an affordable weapon upgrade to succeed.");
        AssertEx.Equal(2, progression.Data.WeaponLevels[0], "Expected an upgrade to increase exactly one weapon level.");
        AssertEx.Equal(3, progression.Data.Coins, "Expected an upgrade to deduct its coin cost.");
        AssertEx.False(progression.TryUpgradeWeapon(1, 4), "Expected unaffordable upgrades to leave progression unchanged.");
        AssertEx.Equal(1, progression.Data.WeaponLevels[1], "Expected a failed upgrade not to change a weapon level.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => progression.TryUpgradeWeapon(PlayerProgressData.WeaponCount, 1),
            "Expected invalid weapon indexes to be rejected.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => progression.TryUpgradeWeapon(0, -1),
            "Expected negative upgrade costs to be rejected.");

        progression.UnlockHammer();
        AssertEx.True(progression.Data.HammerUnlocked, "Expected the progression service to own hammer unlock mutations.");
    }

    [CoreTest("progression owns persistent health and damage upgrades")]
    public static void ProgressionOwnsHealthAndDamageUpgrades()
    {
        ProgressionService progression = new ProgressionService(new PlayerProgressData());
        progression.AddCurrency(40, 0);

        AssertEx.True(progression.TryUpgradeHealth(12),
            "Expected an affordable health upgrade to succeed.");
        AssertEx.True(progression.TryUpgradeDamage(18),
            "Expected an affordable damage upgrade to succeed.");
        AssertEx.Equal(2, progression.Data.HealthLevel,
            "Expected health progression to persist its new level.");
        AssertEx.Equal(2, progression.Data.DamageLevel,
            "Expected damage progression to persist its new level.");
        AssertEx.Equal(10, progression.Data.Coins,
            "Expected persistent upgrades to deduct exact costs.");
        AssertEx.False(progression.TryUpgradeDamage(11),
            "Expected an unaffordable persistent upgrade to leave data unchanged.");
    }

    [CoreTest("daily objectives are deterministic distinct and limited to completed stages")]
    public static void DailyObjectivesAreDeterministicDistinctAndLimitedToCompletedStages()
    {
        DailyObjectiveSelector selector = new DailyObjectiveSelector(1984);
        int[] completedStages = { 1, 3, 3 };

        IReadOnlyList<DailyObjective> first = selector.Select("2026-07-15", completedStages);
        IReadOnlyList<DailyObjective> second = selector.Select("2026-07-15", completedStages);

        AssertEx.Equal(3, first.Count, "Expected exactly three daily objectives.");
        AssertEx.Equal(first[0], second[0], "Expected the same date seed and stages to produce the same first objective.");
        AssertEx.Equal(first[1], second[1], "Expected the same date seed and stages to produce the same second objective.");
        AssertEx.Equal(first[2], second[2], "Expected the same date seed and stages to produce the same third objective.");

        var uniqueObjectives = new HashSet<DailyObjective>(first);
        AssertEx.Equal(3, uniqueObjectives.Count, "Expected daily objectives to be distinct.");
        for (int index = 0; index < first.Count; index++)
        {
            AssertEx.True(
                first[index].StageNumber == 1 || first[index].StageNumber == 3,
                "Expected every daily objective to use completed stage content only.");
        }

        completedStages[0] = 6;
        AssertEx.True(
            first[0].StageNumber == 1 || first[0].StageNumber == 3,
            "Expected returned objectives not to alias caller input.");
        AssertEx.Throws<ArgumentException>(
            () => selector.Select("2026-07-15", new int[0]),
            "Expected daily selection to require at least one completed stage.");
        AssertEx.Throws<ArgumentException>(
            () => selector.Select("invalid-date", new[] { 1 }),
            "Expected daily selection to require an ISO calendar date.");
    }

    [CoreTest("save sanitization repairs corrupt version one data without losing valid unlocks")]
    public static void SaveSanitizationRepairsCorruptVersionOneDataWithoutLosingValidUnlocks()
    {
        int[] sourceRatings = { -1, 2, 4, 99 };
        int[] sourceWeaponLevels = { 0, 13, 21 };
        PlayerProgressData corrupt = new PlayerProgressData
        {
            SchemaVersion = PlayerProgressData.CurrentSchemaVersion,
            Coins = -4,
            EnergyShards = -8,
            HighestUnlockedStage = 99,
            StageRatings = sourceRatings,
            StageFragments = new[] { true },
            WeaponLevels = sourceWeaponLevels,
            HammerUnlocked = true,
            JetpackUnlocked = true,
            HealthLevel = 99,
            DamageLevel = 0,
            DailyDate = "2026-07-15"
        };

        PlayerProgressData sanitized = SaveSanitizer.Sanitize(corrupt);
        sourceRatings[1] = 0;
        sourceWeaponLevels[1] = 1;

        AssertEx.Equal(0, sanitized.Coins, "Expected negative coins to clamp to zero.");
        AssertEx.Equal(0, sanitized.EnergyShards, "Expected negative shards to clamp to zero.");
        AssertEx.Equal(6, sanitized.HighestUnlockedStage, "Expected stage unlocks to clamp to stage six.");
        AssertEx.Equal(0, sanitized.StageRatings[0], "Expected ratings below zero to clamp to zero.");
        AssertEx.Equal(2, sanitized.StageRatings[1], "Expected valid ratings to be preserved without aliasing.");
        AssertEx.Equal(3, sanitized.StageRatings[2], "Expected ratings above three to clamp to three.");
        AssertEx.Equal(3, sanitized.StageRatings[3], "Expected all excessive ratings to clamp to three.");
        AssertEx.True(sanitized.StageFragments[0], "Expected collected fragments to survive sanitization.");
        AssertEx.Equal(6, sanitized.StageFragments.Length,
            "Expected sanitization to restore the authored fragment count.");
        AssertEx.Equal(6, sanitized.StageRatings.Length, "Expected sanitization to restore the authored rating count.");
        AssertEx.Equal(1, sanitized.WeaponLevels[0], "Expected weapon levels below one to clamp to one.");
        AssertEx.Equal(13, sanitized.WeaponLevels[1], "Expected valid weapon levels to be preserved without aliasing.");
        AssertEx.Equal(20, sanitized.WeaponLevels[2], "Expected weapon levels above twenty to clamp to twenty.");
        AssertEx.True(sanitized.HammerUnlocked, "Expected valid hammer unlocks to be preserved.");
        AssertEx.True(sanitized.JetpackUnlocked, "Expected valid jetpack unlocks to be preserved.");
        AssertEx.Equal(20, sanitized.HealthLevel, "Expected health upgrades to clamp at level twenty.");
        AssertEx.Equal(1, sanitized.DamageLevel, "Expected damage upgrades to clamp at level one.");
        AssertEx.Equal("2026-07-15", sanitized.DailyDate, "Expected a valid daily date to be preserved.");

        int[] returnedRatings = sanitized.StageRatings;
        returnedRatings[1] = 0;
        AssertEx.Equal(2, sanitized.StageRatings[1], "Expected save array accessors to prevent external mutation aliases.");

        PlayerProgressData unsupported = SaveSanitizer.Sanitize(new PlayerProgressData { SchemaVersion = 2, Coins = 50 });
        AssertEx.Equal(PlayerProgressData.CurrentSchemaVersion, unsupported.SchemaVersion, "Expected unsupported schemas to reset to version one.");
        AssertEx.Equal(0, unsupported.Coins, "Expected unsupported schemas not to retain incompatible currency.");
        AssertEx.Equal(1, unsupported.HighestUnlockedStage, "Expected unsupported schemas to reset to the first stage.");
    }
}
