using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RiftRunner.UI
{
[DisallowMultipleComponent]
public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeSettingsButton;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string stageSelectScene = "StageSelect";

    public void Configure(
        Button configuredPlayButton,
        Button configuredSettingsButton,
        Button configuredCloseSettingsButton,
        GameObject configuredSettingsPanel,
        string configuredStageSelectScene)
    {
        playButton = configuredPlayButton;
        settingsButton = configuredSettingsButton;
        closeSettingsButton = configuredCloseSettingsButton;
        settingsPanel = configuredSettingsPanel;
        stageSelectScene = string.IsNullOrWhiteSpace(configuredStageSelectScene)
            ? throw new ArgumentException("A stage-select scene is required.", nameof(configuredStageSelectScene))
            : configuredStageSelectScene;
    }

    private void Awake()
    {
        playButton.onClick.AddListener(OpenStageSelect);
        settingsButton.onClick.AddListener(delegate { settingsPanel.SetActive(true); });
        closeSettingsButton.onClick.AddListener(delegate { settingsPanel.SetActive(false); });
        settingsPanel.SetActive(false);
    }

    private void OpenStageSelect()
    {
        SceneManager.LoadScene(stageSelectScene, LoadSceneMode.Single);
    }
}
}
