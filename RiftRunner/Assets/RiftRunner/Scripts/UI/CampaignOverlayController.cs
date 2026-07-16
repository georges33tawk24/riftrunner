using System;
using RiftRunner.Progression;
using RiftRunner.Stage;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RiftRunner.UI
{
[DisallowMultipleComponent]
public sealed class CampaignOverlayController : MonoBehaviour
{
    [SerializeField] private StageController stage;
    [SerializeField] private CampaignProgressController progress;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private Text resultsText;

    public void Configure(
        StageController configuredStage,
        CampaignProgressController configuredProgress,
        Button configuredPauseButton,
        Button configuredResumeButton,
        Button configuredQuitButton,
        Button configuredContinueButton,
        GameObject configuredPausePanel,
        GameObject configuredResultsPanel,
        Text configuredResultsText)
    {
        stage = configuredStage;
        progress = configuredProgress;
        pauseButton = configuredPauseButton;
        resumeButton = configuredResumeButton;
        quitButton = configuredQuitButton;
        continueButton = configuredContinueButton;
        pausePanel = configuredPausePanel;
        resultsPanel = configuredResultsPanel;
        resultsText = configuredResultsText;
    }

    private void Awake()
    {
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        quitButton.onClick.AddListener(OpenStageSelect);
        continueButton.onClick.AddListener(OpenStageSelect);
        pausePanel.SetActive(false);
        resultsPanel.SetActive(false);
        stage.Victory += ShowResults;
    }

    private void OnDestroy()
    {
        if (stage != null)
        {
            stage.Victory -= ShowResults;
        }

        Time.timeScale = 1f;
    }

    private void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    private void ShowResults()
    {
        PlayerProgressData data = progress.CurrentData;
        resultsText.text = "RIFT SEALED\nRATING " + data.StageRatings[progress.StageNumber - 1] +
            "/3\nCOINS " + data.Coins + "   SHARDS " + data.EnergyShards;
        resultsPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OpenStageSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StageSelect", LoadSceneMode.Single);
    }
}
}
