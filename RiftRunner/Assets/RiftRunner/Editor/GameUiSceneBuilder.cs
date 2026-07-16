using System;
using System.IO;
using RiftRunner.Campaign;
using RiftRunner.Progression;
using RiftRunner.Stage;
using RiftRunner.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RiftRunner.Editor
{
public static class GameUiSceneBuilder
{
    public const string MainMenuScenePath = "Assets/RiftRunner/Scenes/MainMenu.unity";
    public const string StageSelectScenePath = "Assets/RiftRunner/Scenes/StageSelect.unity";

    public static void BuildMenuScenes()
    {
        VerticalSliceBuilder.EnsureFolder("Assets/RiftRunner/Scenes");
        Sprite background = SuppliedAssetImporter.LoadSprite("UI/Background.png");
        Sprite panel = SuppliedAssetImporter.LoadSprite("UI/BigBgBox.png") ??
            SuppliedAssetImporter.LoadSprite("UI/BgPanelBox.png");
        Sprite button = SuppliedAssetImporter.LoadSprite("UI/Notifications.png") ?? panel;
        Font font = AssetDatabase.GetBuiltinExtraResource<Font>("Arial.ttf");
        BuildMainMenu(background, panel, button, font);
        BuildStageSelect(background, panel, button, font);
    }

    public static void CreateCampaignOverlay(
        Transform root,
        StageController stage,
        CampaignProgressController progress,
        Sprite panelSprite,
        Font font)
    {
        Canvas canvas = root.GetComponentInChildren<Canvas>();
        if (canvas == null)
        {
            throw new InvalidOperationException("Campaign HUD must exist before overlay generation.");
        }

        Button pauseButton = CreateButton(canvas.transform, "Pause", "II", font, panelSprite,
            new Vector2(-90f, -75f), new Vector2(110f, 90f), new Vector2(1f, 1f));
        GameObject pausePanel = CreatePanel(canvas.transform, "Pause Panel", panelSprite,
            new Vector2(620f, 560f), Vector2.zero, new Color(0.04f, 0.08f, 0.16f, 0.96f));
        CreateText(pausePanel.transform, "PAUSED", font, 54, new Vector2(0f, 170f), new Vector2(520f, 90f));
        Button resume = CreateButton(pausePanel.transform, "Resume", "RESUME", font, panelSprite,
            new Vector2(0f, 40f), new Vector2(360f, 92f), new Vector2(0.5f, 0.5f));
        Button quit = CreateButton(pausePanel.transform, "Quit", "STAGE SELECT", font, panelSprite,
            new Vector2(0f, -90f), new Vector2(360f, 92f), new Vector2(0.5f, 0.5f));

        GameObject resultsPanel = CreatePanel(canvas.transform, "Results Panel", panelSprite,
            new Vector2(720f, 610f), Vector2.zero, new Color(0.04f, 0.08f, 0.16f, 0.98f));
        Text resultsText = CreateText(resultsPanel.transform, "RIFT SEALED", font, 46,
            new Vector2(0f, 90f), new Vector2(620f, 260f));
        Button continueButton = CreateButton(resultsPanel.transform, "Continue", "CONTINUE", font, panelSprite,
            new Vector2(0f, -160f), new Vector2(380f, 96f), new Vector2(0.5f, 0.5f));

        CampaignOverlayController controller =
            canvas.gameObject.AddComponent<CampaignOverlayController>();
        controller.Configure(
            stage, progress, pauseButton, resume, quit, continueButton,
            pausePanel, resultsPanel, resultsText);
    }

    private static void BuildMainMenu(Sprite background, Sprite panel, Sprite button, Font font)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Transform root = new GameObject("Rift Runner Main Menu").transform;
        Canvas canvas = CreateCanvas(root, background);
        GameObject card = CreatePanel(canvas.transform, "Main Menu Card", panel,
            new Vector2(840f, 760f), Vector2.zero, new Color(0.03f, 0.07f, 0.15f, 0.94f));
        CreateText(card.transform, "RIFT RUNNER", font, 82, new Vector2(0f, 230f), new Vector2(760f, 130f));
        CreateText(card.transform, "LOST RENDER", font, 36, new Vector2(0f, 145f), new Vector2(700f, 70f));
        Button play = CreateButton(card.transform, "Play", "ENTER THE RIFT", font, button,
            new Vector2(0f, 15f), new Vector2(500f, 110f), new Vector2(0.5f, 0.5f));
        Button settings = CreateButton(card.transform, "Settings", "SETTINGS", font, button,
            new Vector2(0f, -125f), new Vector2(500f, 100f), new Vector2(0.5f, 0.5f));
        CreateText(card.transform, "A CYBERPUNK PLATFORMER", font, 24,
            new Vector2(0f, -255f), new Vector2(700f, 60f));

        GameObject settingsPanel = CreateSettingsPanel(canvas.transform, panel, button, font, out Button close);
        MainMenuController controller = root.gameObject.AddComponent<MainMenuController>();
        controller.Configure(play, settings, close, settingsPanel, "StageSelect");
        Save(scene, MainMenuScenePath);
    }

    private static void BuildStageSelect(Sprite background, Sprite panel, Sprite button, Font font)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Transform root = new GameObject("Rift Runner Stage Select").transform;
        Canvas canvas = CreateCanvas(root, background);
        CreateText(canvas.transform, "CHOOSE YOUR BREACH", font, 56,
            new Vector2(0f, -70f), new Vector2(1000f, 100f), new Vector2(0.5f, 1f));
        Text currency = CreateText(canvas.transform, "COINS 0   SHARDS 0", font, 28,
            new Vector2(-80f, -75f), new Vector2(620f, 70f), new Vector2(1f, 1f));

        var buttons = new Button[CampaignBlueprints.All.Count];
        var labels = new Text[CampaignBlueprints.All.Count];
        var sceneNames = new string[CampaignBlueprints.All.Count];
        string[] paths = CampaignSceneBuilder.GetScenePaths();
        for (int index = 0; index < buttons.Length; index++)
        {
            int row = index / 3;
            int column = index % 3;
            Vector2 position = new Vector2((column - 1) * 470f, 145f - row * 290f);
            buttons[index] = CreateButton(
                canvas.transform,
                "Stage " + (index + 1),
                CampaignBlueprints.All[index].DisplayName.ToUpperInvariant() + "\n---",
                font,
                button,
                position,
                new Vector2(410f, 230f),
                new Vector2(0.5f, 0.5f));
            labels[index] = buttons[index].GetComponentInChildren<Text>();
            sceneNames[index] = Path.GetFileNameWithoutExtension(paths[index]);
        }

        GameObject upgrades = CreatePanel(canvas.transform, "Upgrades", panel,
            new Vector2(920f, 190f), new Vector2(0f, -420f), new Color(0.05f, 0.1f, 0.2f, 0.94f));
        Text upgradeLabel = CreateText(upgrades.transform, "HEALTH LV.1   DAMAGE LV.1", font, 26,
            new Vector2(0f, 45f), new Vector2(820f, 55f));
        Button health = CreateButton(upgrades.transform, "Health Upgrade", "UPGRADE HEALTH", font, button,
            new Vector2(-220f, -35f), new Vector2(330f, 70f), new Vector2(0.5f, 0.5f));
        Button damage = CreateButton(upgrades.transform, "Damage Upgrade", "UPGRADE DAMAGE", font, button,
            new Vector2(220f, -35f), new Vector2(330f, 70f), new Vector2(0.5f, 0.5f));
        Button back = CreateButton(canvas.transform, "Back", "BACK", font, button,
            new Vector2(100f, -70f), new Vector2(220f, 80f), new Vector2(0f, 1f));

        StageSelectController controller = root.gameObject.AddComponent<StageSelectController>();
        controller.Configure(buttons, labels, sceneNames, currency, upgradeLabel, health, damage, back);
        Save(scene, StageSelectScenePath);
    }

    private static GameObject CreateSettingsPanel(
        Transform parent,
        Sprite panel,
        Sprite button,
        Font font,
        out Button close)
    {
        GameObject settings = CreatePanel(parent, "Settings Panel", panel,
            new Vector2(820f, 720f), Vector2.zero, new Color(0.03f, 0.07f, 0.15f, 0.98f));
        CreateText(settings.transform, "SETTINGS", font, 54, new Vector2(0f, 255f), new Vector2(700f, 90f));
        Slider music = CreateSlider(settings.transform, "Music", "MUSIC", font, new Vector2(0f, 115f));
        Slider effects = CreateSlider(settings.transform, "Effects", "EFFECTS", font, new Vector2(0f, -5f));
        Slider controls = CreateSlider(settings.transform, "Controls", "CONTROL OPACITY", font, new Vector2(0f, -125f));
        close = CreateButton(settings.transform, "Close", "CLOSE", font, button,
            new Vector2(0f, -255f), new Vector2(330f, 86f), new Vector2(0.5f, 0.5f));
        SettingsPanelController controller = settings.AddComponent<SettingsPanelController>();
        controller.Configure(music, effects, controls);
        return settings;
    }

    private static Canvas CreateCanvas(Transform root, Sprite background)
    {
        GameObject eventSystem = VerticalSliceBuilder.CreateChild(root, "EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
        GameObject canvasObject = new GameObject(
            "Menu Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(root, false);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(Image));
        backgroundObject.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = backgroundObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = backgroundObject.GetComponent<Image>();
        image.sprite = background;
        image.color = new Color(0.05f, 0.12f, 0.22f, 1f);
        image.preserveAspect = false;
        return canvas;
    }

    private static GameObject CreatePanel(
        Transform parent, string name, Sprite sprite, Vector2 size, Vector2 position, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = rect.anchorMin;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        Image image = panel.GetComponent<Image>();
        image.sprite = sprite;
        image.type = sprite == null ? Image.Type.Simple : Image.Type.Sliced;
        image.color = color;
        return panel;
    }

    private static Button CreateButton(
        Transform parent, string name, string text, Font font, Sprite sprite,
        Vector2 position, Vector2 size, Vector2 anchor)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = sprite;
        image.type = sprite == null ? Image.Type.Simple : Image.Type.Sliced;
        image.color = new Color(0.12f, 0.62f, 0.82f, 0.96f);
        CreateText(buttonObject.transform, text, font, 27, Vector2.zero, size - new Vector2(22f, 16f));
        return buttonObject.GetComponent<Button>();
    }

    private static Text CreateText(
        Transform parent, string value, Font font, int size, Vector2 position, Vector2 bounds,
        Vector2? anchor = null)
    {
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        Vector2 actualAnchor = anchor ?? new Vector2(0.5f, 0.5f);
        rect.anchorMin = actualAnchor;
        rect.anchorMax = actualAnchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = bounds;
        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.82f, 0.96f, 1f);
        return text;
    }

    private static Slider CreateSlider(Transform parent, string name, string label, Font font, Vector2 position)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.transform.SetParent(parent, false);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = rootRect.anchorMin;
        rootRect.anchoredPosition = position;
        rootRect.sizeDelta = new Vector2(650f, 90f);
        CreateText(root.transform, label, font, 24, new Vector2(-210f, 0f), new Vector2(210f, 60f));
        GameObject sliderObject = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
        sliderObject.transform.SetParent(root.transform, false);
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = sliderRect.anchorMin;
        sliderRect.anchoredPosition = new Vector2(110f, 0f);
        sliderRect.sizeDelta = new Vector2(360f, 45f);
        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(sliderObject.transform, false);
        Stretch(background.GetComponent<RectTransform>());
        background.GetComponent<Image>().color = new Color(0.08f, 0.15f, 0.24f);
        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(sliderObject.transform, false);
        Stretch(fill.GetComponent<RectTransform>());
        fill.GetComponent<Image>().color = new Color(0.2f, 0.9f, 1f);
        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.targetGraphic = fill.GetComponent<Image>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return slider;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Save(Scene scene, string path)
    {
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, path))
        {
            throw new InvalidOperationException("Failed to save generated UI scene: " + path);
        }
    }
}
}
