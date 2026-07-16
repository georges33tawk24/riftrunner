using System;

namespace RiftRunner.Progression
{
public static class SaveSanitizer
{
    public static PlayerProgressData Sanitize(PlayerProgressData source)
    {
        if (source == null || source.SchemaVersion != PlayerProgressData.CurrentSchemaVersion)
        {
            return new PlayerProgressData();
        }

        return new PlayerProgressData
        {
            SchemaVersion = PlayerProgressData.CurrentSchemaVersion,
            Coins = Clamp(source.Coins, 0, int.MaxValue),
            EnergyShards = Clamp(source.EnergyShards, 0, int.MaxValue),
            HighestUnlockedStage = Clamp(source.HighestUnlockedStage, 1, PlayerProgressData.StageCount),
            StageRatings = SanitizeRatings(source.StageRatings),
            StageFragments = SanitizeFragments(source.StageFragments),
            WeaponLevels = SanitizeWeaponLevels(source.WeaponLevels),
            HammerUnlocked = source.HammerUnlocked,
            JetpackUnlocked = source.JetpackUnlocked,
            HealthLevel = Clamp(source.HealthLevel, 1, 20),
            DamageLevel = Clamp(source.DamageLevel, 1, 20),
            DailyDate = ProgressionValidation.IsIsoDate(source.DailyDate) ? source.DailyDate : null
        };
    }

    private static int[] SanitizeRatings(int[] source)
    {
        var ratings = new int[PlayerProgressData.StageCount];
        if (source == null)
        {
            return ratings;
        }

        int count = source.Length < ratings.Length ? source.Length : ratings.Length;
        for (int index = 0; index < count; index++)
        {
            ratings[index] = Clamp(source[index], 0, 3);
        }

        return ratings;
    }

    private static int[] SanitizeWeaponLevels(int[] source)
    {
        var levels = new int[PlayerProgressData.WeaponCount];
        for (int index = 0; index < levels.Length; index++)
        {
            levels[index] = 1;
        }

        if (source == null)
        {
            return levels;
        }

        int count = source.Length < levels.Length ? source.Length : levels.Length;
        for (int index = 0; index < count; index++)
        {
            levels[index] = Clamp(source[index], 1, 20);
        }

        return levels;
    }

    private static bool[] SanitizeFragments(bool[] source)
    {
        var fragments = new bool[PlayerProgressData.StageCount];
        if (source == null)
        {
            return fragments;
        }

        int count = source.Length < fragments.Length ? source.Length : fragments.Length;
        Array.Copy(source, fragments, count);
        return fragments;
    }

    private static int Clamp(int value, int minimum, int maximum)
    {
        if (value < minimum)
        {
            return minimum;
        }

        return value > maximum ? maximum : value;
    }
}
}
