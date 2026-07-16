using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RiftRunner.Combat;
using RiftRunner.Stage;
using UnityEngine;

namespace RiftRunner.Progression
{
[DisallowMultipleComponent]
public sealed class CampaignProgressController : MonoBehaviour
{
    [SerializeField] private int stageNumber = 1;
    [SerializeField] private StageController stage;
    [SerializeField] private DamageableBehaviour playerHealth;
    [SerializeField] private PlayerBlaster playerBlaster;

    private LocalProgressSaveService saveService;
    private ProgressionService progression;
    private bool completionRecorded;

    public PlayerProgressData CurrentData
    {
        get
        {
            EnsureInitialized();
            return progression.Data;
        }
    }

    public int StageNumber
    {
        get { return stageNumber; }
    }

    public void Configure(
        int configuredStageNumber,
        StageController configuredStage,
        DamageableBehaviour configuredPlayerHealth,
        PlayerBlaster configuredPlayerBlaster)
    {
        ProgressionValidation.ValidateStageNumber(configuredStageNumber, nameof(configuredStageNumber));
        UnsubscribeStage();
        stageNumber = configuredStageNumber;
        stage = configuredStage != null
            ? configuredStage
            : throw new ArgumentNullException(nameof(configuredStage));
        playerHealth = configuredPlayerHealth != null
            ? configuredPlayerHealth
            : throw new ArgumentNullException(nameof(configuredPlayerHealth));
        playerBlaster = configuredPlayerBlaster != null
            ? configuredPlayerBlaster
            : throw new ArgumentNullException(nameof(configuredPlayerBlaster));
        saveService = new LocalProgressSaveService(
            Path.Combine(Application.persistentDataPath, "rift-runner-save-v1.json"));
        progression = new ProgressionService(saveService.Load());
        completionRecorded = false;
        ApplyPersistentStats();
        SubscribeStage();
    }

    public IReadOnlyList<DailyObjective> GetDailyObjectives(DateTime utcDate)
    {
        EnsureInitialized();
        int[] ratings = progression.Data.StageRatings;
        var completed = new List<int>();
        for (int index = 0; index < ratings.Length; index++)
        {
            if (ratings[index] > 0)
            {
                completed.Add(index + 1);
            }
        }

        if (completed.Count == 0)
        {
            return Array.Empty<DailyObjective>();
        }

        string date = utcDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        progression.SetDailyDate(date);
        saveService.Save(progression.Data);
        return new DailyObjectiveSelector(1984).Select(date, completed);
    }

    public bool TryUpgradeHealth(int coinCost)
    {
        EnsureInitialized();
        if (!progression.TryUpgradeHealth(coinCost))
        {
            return false;
        }

        ApplyPersistentStats();
        saveService.Save(progression.Data);
        return true;
    }

    public bool TryUpgradeDamage(int coinCost)
    {
        EnsureInitialized();
        if (!progression.TryUpgradeDamage(coinCost))
        {
            return false;
        }

        ApplyPersistentStats();
        saveService.Save(progression.Data);
        return true;
    }

    private void OnVictory()
    {
        if (completionRecorded)
        {
            return;
        }

        completionRecorded = true;
        bool metHealthGoal = playerHealth.CurrentHealth >= playerHealth.MaximumHealth * 0.5f;
        bool collectedFragment = stage.CollectedFragmentCount > 0;
        progression.RecordStageCompletion(stageNumber, metHealthGoal, collectedFragment);
        progression.AddCurrency(80 + stageNumber * 25, collectedFragment ? 1 : 0);
        if (stageNumber == 2)
        {
            progression.UnlockHammer();
        }

        saveService.Save(progression.Data);
    }

    private void ApplyPersistentStats()
    {
        PlayerProgressData data = progression.Data;
        playerHealth.Configure(100f + (data.HealthLevel - 1) * 8f, 0.35f);
        playerBlaster.ApplyPersistentDamageLevel(data.DamageLevel);
    }

    private void OnEnable()
    {
        SubscribeStage();
    }

    private void OnDisable()
    {
        UnsubscribeStage();
    }

    private void SubscribeStage()
    {
        if (stage == null)
        {
            return;
        }

        stage.Victory -= OnVictory;
        stage.Victory += OnVictory;
    }

    private void UnsubscribeStage()
    {
        if (stage != null)
        {
            stage.Victory -= OnVictory;
        }
    }

    private void EnsureInitialized()
    {
        if (saveService == null || progression == null || stage == null ||
            playerHealth == null || playerBlaster == null)
        {
            throw new InvalidOperationException(
                "CampaignProgressController requires stage, player health, blaster, and save dependencies.");
        }
    }
}
}
