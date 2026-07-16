using UnityEngine;
using UnityEngine.UI;

namespace RiftRunner.UI
{
[DisallowMultipleComponent]
public sealed class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private Slider controlsSlider;
    [SerializeField] private CanvasGroup touchControls;

    public void Configure(
        Slider configuredMusicSlider,
        Slider configuredEffectsSlider,
        Slider configuredControlsSlider,
        CanvasGroup configuredTouchControls = null)
    {
        musicSlider = configuredMusicSlider;
        effectsSlider = configuredEffectsSlider;
        controlsSlider = configuredControlsSlider;
        touchControls = configuredTouchControls;
    }

    private void Awake()
    {
        musicSlider.value = PlayerPrefs.GetFloat("music-volume", 0.55f);
        effectsSlider.value = PlayerPrefs.GetFloat("effects-volume", 0.8f);
        controlsSlider.value = PlayerPrefs.GetFloat("controls-opacity", 0.65f);
        musicSlider.onValueChanged.AddListener(SetMusic);
        effectsSlider.onValueChanged.AddListener(SetEffects);
        controlsSlider.onValueChanged.AddListener(SetControls);
        Apply();
    }

    private void SetMusic(float value)
    {
        PlayerPrefs.SetFloat("music-volume", value);
        Apply();
    }

    private void SetEffects(float value)
    {
        PlayerPrefs.SetFloat("effects-volume", value);
        Apply();
    }

    private void SetControls(float value)
    {
        PlayerPrefs.SetFloat("controls-opacity", value);
        Apply();
    }

    private void Apply()
    {
        AudioListener.volume = Mathf.Clamp01((musicSlider.value + effectsSlider.value) * 0.5f);
        if (touchControls != null)
        {
            touchControls.alpha = Mathf.Lerp(0.28f, 1f, controlsSlider.value);
        }
    }
}
}
