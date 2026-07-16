using System;
using System.IO;
using RiftRunner.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RiftRunner.UI
{
[DisallowMultipleComponent]
public sealed class StageSelectController : MonoBehaviour
{
    [SerializeField] private Button[] stageButtons = Array.Empty<Button>();
    [SerializeField] private Text[] stageLabels = Array.Empty<Text>();
    [SerializeField] private string[] stageSceneNames = Array.Empty<string>();
    [SerializeField] private Text currencyLabel;
    [SerializeField] private Text upgradeLabel;
    [SerializeField] private Button healthUpgradeButton;
    [SerializeField] private Button damageUpgradeButton;
    [SerializeField] private Button backButton;

    private LocalProgressSaveService saveService;
    private ProgressionService progression;

    public void Configure(
        Button[] configuredStageButtons,
        Text[] configuredStageLabels,
        string[] configuredStageSceneNames,
        Text configuredCurrencyLabel,
        Text configuredUpgradeLabel,
        Button configuredHealthUpgradeButton,
        Button configuredDamageUpgradeButton,
        Button configuredBackButton)
    {
        stageButtons = configuredStageButtons;
        stageLabels = configuredStageLabels;
        stageSceneNames = configuredStageSceneNames;
        currencyLabel = configuredCurrencyLabel;
        upgradeLabel = configuredUpgradeLabel;
        healthUpgradeButton = configuredHealthUpgradeButton;
        damageUpgradeButton = configuredDamageUpgradeButton;
        backButton = configuredBackButton;
    }

    private void Awake()
    {
        saveService = new LocalProgressSaveService(
            Path.Combine(Application.persistentDataPath, "rift-runner-save-v1.json"));
        progression = new ProgressionService(saveService.Load());
        for (int index = 0; index < stageButtons.Length; index++)
        {
            int capturedIndex = index;
            stageButtons[index].onClick.AddListener(delegate { LoadStage(capturedIndex); });
        }

        healthUpgradeButton.onClick.AddListener(UpgradeHealth);
        damageUpgradeButton.onClick.AddListener(UpgradeDamage);
        backButton.onClick.AddListener(delegate { SceneManager.LoadScene("MainMenu"); });
        Refresh();
    }

    private void Refresh()
    {
        PlayerProgressData data = progression.Data;
        currencyLabel.text = "COINS " + data.Coins + "   SHARDS " + data.EnergyShards;
        upgradeLabel.text = "HEALTH LV." + data.HealthLevel + "   DAMAGE LV." + data.DamageLevel;
        int[] ratings = data.StageRatings;
        bool[] fragments = data.StageFragments;
        for (int index = 0; index < stageButtons.Length; index++)
        {
            bool unlocked = index + 1 <= data.HighestUnlockedStage;
            stageButtons[index].interactable = unlocked;
            string stars = new string('*', ratings[index]) + new string('-', 3 - ratings[index]);
            stageLabels[index].text = (unlocked ? "" : "LOCKED - ") +
                stageLabels[index].text.Split('\n')[0] + "\n" + stars +
                (fragments[index] ? "  FRAGMENT" : string.Empty);
        }

        healthUpgradeButton.interactable = data.HealthLevel < 20 && data.Coins >= HealthCost(data.HealthLevel);
        damageUpgradeButton.interactable = data.DamageLevel < 20 && data.Coins >= DamageCost(data.DamageLevel);
    }

    private void LoadStage(int index)
    {
        if (index >= 0 && index < stageSceneNames.Length && stageButtons[index].interactable)
        {
            SceneManager.LoadScene(stageSceneNames[index], LoadSceneMode.Single);
        }
    }

    private void UpgradeHealth()
    {
        int cost = HealthCost(progression.Data.HealthLevel);
        if (progression.TryUpgradeHealth(cost))
        {
            saveService.Save(progression.Data);
            Refresh();
        }
    }

    private void UpgradeDamage()
    {
        int cost = DamageCost(progression.Data.DamageLevel);
        if (progression.TryUpgradeDamage(cost))
        {
            saveService.Save(progression.Data);
            Refresh();
        }
    }

    private static int HealthCost(int level)
    {
        return 90 + level * 35;
    }

    private static int DamageCost(int level)
    {
        return 110 + level * 45;
    }
}
}
