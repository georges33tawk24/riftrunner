using System;
using System.IO;
using UnityEngine;

namespace RiftRunner.Progression
{
public sealed class LocalProgressSaveService
{
    [Serializable]
    private sealed class SaveDocument
    {
        public int schemaVersion;
        public int coins;
        public int energyShards;
        public int highestUnlockedStage;
        public int[] stageRatings;
        public bool[] stageFragments;
        public int[] weaponLevels;
        public bool hammerUnlocked;
        public bool jetpackUnlocked;
        public int healthLevel;
        public int damageLevel;
        public string dailyDate;
    }

    private readonly string path;

    public LocalProgressSaveService(string configuredPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            throw new ArgumentException("A save path is required.", nameof(configuredPath));
        }

        path = configuredPath;
    }

    public PlayerProgressData Load()
    {
        if (!File.Exists(path))
        {
            return new PlayerProgressData();
        }

        try
        {
            string json = File.ReadAllText(path);
            SaveDocument document = JsonUtility.FromJson<SaveDocument>(json);
            return SaveSanitizer.Sanitize(ToProgress(document));
        }
        catch (Exception exception) when (
            exception is IOException || exception is UnauthorizedAccessException ||
            exception is ArgumentException)
        {
            Debug.LogWarning("Rift Runner save could not be loaded; using clean progress. " + exception.Message);
            return new PlayerProgressData();
        }
    }

    public void Save(PlayerProgressData progress)
    {
        PlayerProgressData sanitized = SaveSanitizer.Sanitize(progress);
        string directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string temporaryPath = path + ".tmp";
        File.WriteAllText(temporaryPath, JsonUtility.ToJson(ToDocument(sanitized), true));
        File.Copy(temporaryPath, path, true);
        File.Delete(temporaryPath);
    }

    private static PlayerProgressData ToProgress(SaveDocument document)
    {
        if (document == null)
        {
            return null;
        }

        return new PlayerProgressData
        {
            SchemaVersion = document.schemaVersion,
            Coins = document.coins,
            EnergyShards = document.energyShards,
            HighestUnlockedStage = document.highestUnlockedStage,
            StageRatings = document.stageRatings,
            StageFragments = document.stageFragments,
            WeaponLevels = document.weaponLevels,
            HammerUnlocked = document.hammerUnlocked,
            JetpackUnlocked = document.jetpackUnlocked,
            HealthLevel = document.healthLevel,
            DamageLevel = document.damageLevel,
            DailyDate = document.dailyDate
        };
    }

    private static SaveDocument ToDocument(PlayerProgressData progress)
    {
        return new SaveDocument
        {
            schemaVersion = progress.SchemaVersion,
            coins = progress.Coins,
            energyShards = progress.EnergyShards,
            highestUnlockedStage = progress.HighestUnlockedStage,
            stageRatings = progress.StageRatings,
            stageFragments = progress.StageFragments,
            weaponLevels = progress.WeaponLevels,
            hammerUnlocked = progress.HammerUnlocked,
            jetpackUnlocked = progress.JetpackUnlocked,
            healthLevel = progress.HealthLevel,
            damageLevel = progress.DamageLevel,
            dailyDate = progress.DailyDate
        };
    }
}
}
