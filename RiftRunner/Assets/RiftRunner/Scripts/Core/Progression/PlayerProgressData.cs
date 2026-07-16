using System;

namespace RiftRunner.Progression
{
public sealed class PlayerProgressData
{
    public const int CurrentSchemaVersion = 1;
    public const int StageCount = 6;
    public const int WeaponCount = 3;

    private int[] stageRatings;
    private bool[] stageFragments;
    private int[] weaponLevels;

    public PlayerProgressData()
    {
        SchemaVersion = CurrentSchemaVersion;
        Coins = 0;
        EnergyShards = 0;
        HighestUnlockedStage = 1;
        stageRatings = new int[StageCount];
        stageFragments = new bool[StageCount];
        weaponLevels = new[] { 1, 1, 1 };
        HammerUnlocked = false;
        JetpackUnlocked = false;
        HealthLevel = 1;
        DamageLevel = 1;
        DailyDate = null;
    }

    public int SchemaVersion { get; set; }
    public int Coins { get; set; }
    public int EnergyShards { get; set; }
    public int HighestUnlockedStage { get; set; }

    public int[] StageRatings
    {
        get { return CopyArray(stageRatings); }
        set { stageRatings = CopyArray(value); }
    }

    public int[] WeaponLevels
    {
        get { return CopyArray(weaponLevels); }
        set { weaponLevels = CopyArray(value); }
    }

    public bool[] StageFragments
    {
        get { return CopyArray(stageFragments); }
        set { stageFragments = CopyArray(value); }
    }

    public bool HammerUnlocked { get; set; }
    public bool JetpackUnlocked { get; set; }
    public int HealthLevel { get; set; }
    public int DamageLevel { get; set; }
    public string DailyDate { get; set; }

    public PlayerProgressData Copy()
    {
        return new PlayerProgressData
        {
            SchemaVersion = SchemaVersion,
            Coins = Coins,
            EnergyShards = EnergyShards,
            HighestUnlockedStage = HighestUnlockedStage,
            StageRatings = stageRatings,
            StageFragments = stageFragments,
            WeaponLevels = weaponLevels,
            HammerUnlocked = HammerUnlocked,
            JetpackUnlocked = JetpackUnlocked,
            HealthLevel = HealthLevel,
            DamageLevel = DamageLevel,
            DailyDate = DailyDate
        };
    }

    private static int[] CopyArray(int[] values)
    {
        if (values == null)
        {
            return null;
        }

        int[] copy = new int[values.Length];
        Array.Copy(values, copy, values.Length);
        return copy;
    }

    private static bool[] CopyArray(bool[] values)
    {
        if (values == null)
        {
            return null;
        }

        bool[] copy = new bool[values.Length];
        Array.Copy(values, copy, values.Length);
        return copy;
    }
}
}
