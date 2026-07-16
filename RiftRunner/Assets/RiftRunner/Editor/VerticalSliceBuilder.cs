using System;
using System.Collections.Generic;
using RiftRunner.Combat;
using RiftRunner.Enemies;
using RiftRunner.Input;
using RiftRunner.Movement;
using RiftRunner.Presentation;
using RiftRunner.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RiftRunner.Editor
{
public static class VerticalSliceBuilder
{
    public const string ScenePath = "Assets/RiftRunner/Scenes/VerticalSlice.unity";

    [MenuItem("Rift Runner/Build Vertical Slice")]
    public static void Build()
    {
        SuppliedAssetImporter.ApplyImportSettings();
        EnsureFolder("Assets/RiftRunner/Scenes");
        int groundLayer = EnsureLayer("Ground");
        Sprite whiteSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        Sprite tileSprite = SuppliedAssetImporter.LoadSprite("Environment/Tiles/Tile_01.png") ?? whiteSprite;
        Sprite heroSprite = SuppliedAssetImporter.LoadSprite("Hero/Idle/Idle_00.png") ?? whiteSprite;
        Sprite alienSprite = SuppliedAssetImporter.LoadSprite("Alien01/FlyIdle/Alien1-FlyIdle_0.png") ?? whiteSprite;
        Font font = AssetDatabase.GetBuiltinExtraResource<Font>("Arial.ttf");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject root = new GameObject("RiftRunner Vertical Slice");
        GameObject geometry = CreateChild(root.transform, "Geometry");
        GameObject actors = CreateChild(root.transform, "Actors");
        GameObject systems = CreateChild(root.transform, "Systems");

        CreateWorldGeometry(geometry.transform, tileSprite, groundLayer);
        PlayerBundle player = CreatePlayer(actors.transform, heroSprite, groundLayer);
        Projectile2D projectileTemplate = CreateProjectileTemplate(systems.transform, whiteSprite);
        AlienBundle alien = CreateAlien(
            actors.transform,
            alienSprite,
            player.Root.transform,
            player.Health,
            new Vector3(39f, 2f, 0f),
            "alien-slice-01",
            "Alien Encounter",
            new Vector2(1.4f, 1.4f),
            45f,
            12f,
            2.6f,
            false);
        player.Sensor.Register(alien.Targetable);

        StageController stage = CreateStageFlow(
            systems.transform,
            geometry.transform,
            whiteSprite,
            player,
            alien.Health);
        ConfigurePlayerBlaster(player, projectileTemplate, systems.transform);
        CreateMusic(systems.transform);
        CreateCamera(root.transform, player, 75f);
        CreateHudAndControls(
            root.transform, whiteSprite, font, player.Input, "RIFT RUNNER — BREACH ALLEY");

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            throw new InvalidOperationException("Failed to save generated vertical slice scene.");
        }

        EnsureBuildScene(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Rift Runner vertical slice generated at " + ScenePath);
    }

    internal static PlayerBundle CreatePlayer(
        Transform parent,
        Sprite whiteSprite,
        int groundLayer)
    {
        GameObject player = CreateSpriteObject(
            parent, "Player", whiteSprite, new Color(0.15f, 0.85f, 1f),
            new Vector3(2f, 2.2f, 0f), new Vector2(0.9f, 1.7f));
        Rigidbody2D body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3.2f;
        body.freezeRotation = true;
        CapsuleCollider2D collider = player.AddComponent<CapsuleCollider2D>();
        PlayerInputRouter input = player.AddComponent<PlayerInputRouter>();
        PlayerGroundProbe2D probe = player.AddComponent<PlayerGroundProbe2D>();
        probe.Configure(collider, 1 << groundLayer, 0.14f, 0.1f);
        PlayerMotor2D motor = player.AddComponent<PlayerMotor2D>();
        motor.Configure(body, probe, input);
        SpriteSequenceAnimator animator = player.AddComponent<SpriteSequenceAnimator>();
        animator.Configure(player.GetComponent<SpriteRenderer>());
        RegisterPlayerAnimations(animator);
        animator.Bind(motor);
        DamageableBehaviour health = player.AddComponent<DamageableBehaviour>();
        health.Configure(100f, 0.35f);
        HitFlash2D playerFlash = player.AddComponent<HitFlash2D>();
        playerFlash.Configure(player.GetComponent<SpriteRenderer>(), health);
        TargetingSensor2D sensor = player.AddComponent<TargetingSensor2D>();
        sensor.Configure(player.transform, 11f);
        GameObject muzzle = CreateChild(player.transform, "Muzzle");
        muzzle.transform.localPosition = new Vector3(0.65f, 0.25f, 0f);
        return new PlayerBundle(player, body, input, motor, health, sensor, muzzle.transform);
    }

    internal static Projectile2D CreateProjectileTemplate(Transform parent, Sprite whiteSprite)
    {
        GameObject projectile = CreateSpriteObject(
            parent, "Projectile Template", whiteSprite, new Color(1f, 0.25f, 0.8f),
            Vector3.zero, new Vector2(0.32f, 0.16f));
        Rigidbody2D body = projectile.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D collider = projectile.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        Projectile2D projectileComponent = projectile.AddComponent<Projectile2D>();
        projectileComponent.Configure(body, collider);
        projectile.SetActive(false);
        return projectileComponent;
    }

    internal static AlienBundle CreateAlien(
        Transform parent,
        Sprite whiteSprite,
        Transform player,
        DamageableBehaviour playerHealth,
        Vector3 position,
        string stableId,
        string objectName,
        Vector2 size,
        float maximumHealth,
        float contactDamage,
        float movementSpeed,
        bool useBossAnimations)
    {
        GameObject alien = CreateSpriteObject(
            parent, objectName, whiteSprite, Color.white, position, size);
        Rigidbody2D body = alien.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        alien.AddComponent<BoxCollider2D>();
        DamageableBehaviour health = alien.AddComponent<DamageableBehaviour>();
        health.Configure(maximumHealth, 0.12f);
        HitFlash2D alienFlash = alien.AddComponent<HitFlash2D>();
        alienFlash.Configure(alien.GetComponent<SpriteRenderer>(), health);
        Targetable2D targetable = alien.AddComponent<Targetable2D>();
        targetable.Configure(stableId, health);
        EnemyAttack2D attack = alien.AddComponent<EnemyAttack2D>();
        attack.Configure(contactDamage, DamageKind.Kinetic, 0.28f);
        SpriteSequenceAnimator animator = alien.AddComponent<SpriteSequenceAnimator>();
        animator.Configure(alien.GetComponent<SpriteRenderer>());
        if (useBossAnimations)
        {
            RegisterBossAnimations(animator);
        }
        else
        {
            RegisterAlienAnimations(animator);
        }
        EnemyController2D controller = alien.AddComponent<EnemyController2D>();
        controller.Configure(
            body, health, player, playerHealth, attack, animator,
            10f, 1.7f, 0.5f, 0.7f, movementSpeed);
        return new AlienBundle(alien, health, targetable);
    }

    internal static AlienBundle CreateProfiledAlien(
        Transform parent,
        EnemyProfile profile,
        Sprite fallbackSprite,
        Transform player,
        DamageableBehaviour playerHealth,
        Projectile2D projectileTemplate,
        Transform projectilePoolParent,
        Vector3 position,
        string stableId,
        float tuningScale)
    {
        if (profile == null)
        {
            throw new ArgumentNullException(nameof(profile));
        }

        Sprite[] idleFrames = SuppliedAssetImporter.LoadSequence(
            profile.ArtFolder + "/" + profile.IdleFolder);
        Sprite initialSprite = idleFrames.Length > 0 ? idleFrames[0] : fallbackSprite;
        GameObject alien = CreateSpriteObject(
            parent,
            profile.DisplayName,
            initialSprite,
            Color.white,
            position,
            new Vector2(profile.Width, profile.Height));
        Rigidbody2D body = alien.AddComponent<Rigidbody2D>();
        body.gravityScale = profile.IdleFolder == "FlyIdle" ? 0f : 3f;
        body.freezeRotation = true;
        alien.AddComponent<BoxCollider2D>();
        DamageableBehaviour health = alien.AddComponent<DamageableBehaviour>();
        health.Configure(profile.MaximumHealth * tuningScale, 0.12f);
        HitFlash2D alienFlash = alien.AddComponent<HitFlash2D>();
        alienFlash.Configure(alien.GetComponent<SpriteRenderer>(), health);
        Targetable2D targetable = alien.AddComponent<Targetable2D>();
        targetable.Configure(stableId, health);

        MonoBehaviour attackBehaviour;
        if (profile.AttackStyle == EnemyAttackStyle.Projectile)
        {
            GameObject muzzleObject = CreateChild(alien.transform, "Projectile Muzzle");
            muzzleObject.transform.localPosition = new Vector3(0.65f, 0.15f, 0f);
            EnemyProjectileAttack2D projectileAttack = alien.AddComponent<EnemyProjectileAttack2D>();
            projectileAttack.Configure(
                projectileTemplate,
                muzzleObject.transform,
                alien.transform,
                projectilePoolParent,
                player,
                profile.Damage * tuningScale,
                profile.TelegraphDuration,
                9f + tuningScale,
                3f,
                3);
            attackBehaviour = projectileAttack;
        }
        else
        {
            EnemyAttack2D contactAttack = alien.AddComponent<EnemyAttack2D>();
            contactAttack.Configure(
                profile.Damage * tuningScale,
                DamageKind.Kinetic,
                profile.TelegraphDuration);
            attackBehaviour = contactAttack;
        }

        SpriteSequenceAnimator animator = alien.AddComponent<SpriteSequenceAnimator>();
        animator.Configure(alien.GetComponent<SpriteRenderer>());
        RegisterAnimation(animator, "Idle", profile.ArtFolder + "/" + profile.IdleFolder, 12f, true);
        RegisterAnimation(animator, "Move", profile.ArtFolder + "/" + profile.MoveFolder, 14f, true);
        RegisterAnimation(animator, "Attack", profile.ArtFolder + "/" + profile.AttackFolder, 16f, false);
        RegisterAnimation(animator, "Recovery", profile.ArtFolder + "/" + profile.IdleFolder, 10f, true);
        RegisterAnimation(animator, "Hit", profile.ArtFolder + "/" + profile.AttackFolder, 12f, false);
        EnemyController2D controller = alien.AddComponent<EnemyController2D>();
        controller.Configure(
            body,
            health,
            player,
            playerHealth,
            attackBehaviour,
            animator,
            profile.DetectionRange,
            profile.AttackRange,
            profile.AttackDuration,
            profile.RecoveryDuration,
            profile.MovementSpeed,
            profile.LeapImpulse,
            profile.LeapCooldown);
        return new AlienBundle(alien, health, targetable);
    }

    internal static AlienBundle CreateBoss(
        Transform parent,
        Sprite bossSprite,
        Sprite warningSprite,
        Transform player,
        DamageableBehaviour playerHealth,
        Projectile2D projectileTemplate,
        Transform projectilePoolParent,
        Vector3 position,
        string stableId)
    {
        GameObject boss = CreateSpriteObject(
            parent,
            "Rift Warden",
            bossSprite,
            Color.white,
            position,
            new Vector2(3.8f, 3.4f));
        Rigidbody2D body = boss.AddComponent<Rigidbody2D>();
        body.gravityScale = 3f;
        body.freezeRotation = true;
        boss.AddComponent<BoxCollider2D>();
        DamageableBehaviour health = boss.AddComponent<DamageableBehaviour>();
        health.Configure(650f, 0.1f);
        HitFlash2D bossFlash = boss.AddComponent<HitFlash2D>();
        bossFlash.Configure(boss.GetComponent<SpriteRenderer>(), health);
        Targetable2D targetable = boss.AddComponent<Targetable2D>();
        targetable.Configure(stableId, health);
        SpriteSequenceAnimator animator = boss.AddComponent<SpriteSequenceAnimator>();
        animator.Configure(boss.GetComponent<SpriteRenderer>());
        RegisterBossAnimations(animator);
        GameObject muzzle = CreateChild(boss.transform, "Volley Muzzle");
        muzzle.transform.localPosition = new Vector3(-1.2f, 0.35f, 0f);
        GameObject warning = CreateSpriteObject(
            boss.transform,
            "Attack Telegraph",
            warningSprite,
            new Color(1f, 0.15f, 0.08f, 0.62f),
            boss.transform.position,
            new Vector2(5.8f, 0.55f));
        warning.transform.localPosition = new Vector3(0f, -1.5f, 0.1f);
        SpriteRenderer warningRenderer = warning.GetComponent<SpriteRenderer>();
        warningRenderer.enabled = false;
        BossController2D controller = boss.AddComponent<BossController2D>();
        controller.Configure(
            body,
            health,
            player,
            playerHealth,
            projectileTemplate,
            muzzle.transform,
            projectilePoolParent,
            animator,
            warningRenderer);
        return new AlienBundle(boss, health, targetable);
    }

    private static StageController CreateStageFlow(
        Transform systemsParent,
        Transform geometryParent,
        Sprite whiteSprite,
        PlayerBundle player,
        DamageableBehaviour alienHealth)
    {
        GameObject stageObject = CreateChild(systemsParent, "Stage Controller");
        StageController stage = stageObject.AddComponent<StageController>();
        Checkpoint2D start = CreateCheckpoint(
            systemsParent, "Checkpoint Start", "checkpoint-0", new Vector3(2f, 2.2f, 0f));
        Checkpoint2D market = CreateCheckpoint(
            systemsParent, "Checkpoint Market", "checkpoint-1", new Vector3(27f, 2.2f, 0f));

        GameObject barrier = CreatePlatform(
            geometryParent, "Encounter Barrier", whiteSprite,
            new Vector3(47f, 3f, 0f), new Vector2(0.7f, 6f),
            new Color(1f, 0.15f, 0.35f), LayerMask.NameToLayer("Ground"));
        EncounterGate2D gate = barrier.AddComponent<EncounterGate2D>();
        gate.Configure(
            "encounter-0",
            new[] { alienHealth },
            new Collider2D[] { barrier.GetComponent<BoxCollider2D>() });

        stage.Configure(
            player.Root.transform,
            player.Body,
            player.Health,
            new[] { start, market },
            new[] { gate },
            Array.Empty<string>());

        GameObject hazardObject = CreateTriggerBox(
            systemsParent, "Pit Hazard", new Vector3(18f, -5f, 0f), new Vector2(10f, 2f));
        Hazard2D hazard = hazardObject.AddComponent<Hazard2D>();
        hazard.Configure(stage, 35f, DamageKind.Explosive);

        GameObject exitObject = CreateTriggerBox(
            systemsParent, "Stage Exit", new Vector3(73f, 2f, 0f), new Vector2(2f, 4f));
        StageExit2D exit = exitObject.AddComponent<StageExit2D>();
        exit.Configure(stage);
        SpriteRenderer exitRenderer = exitObject.AddComponent<SpriteRenderer>();
        exitRenderer.sprite = whiteSprite;
        exitRenderer.color = new Color(0.8f, 0.25f, 1f, 0.65f);
        return stage;
    }

    internal static void ConfigurePlayerBlaster(
        PlayerBundle player,
        Projectile2D projectileTemplate,
        Transform poolParent)
    {
        PlayerBlaster blaster = player.Root.AddComponent<PlayerBlaster>();
        blaster.Configure(
            projectileTemplate,
            player.Muzzle,
            player.Root.transform,
            poolParent,
            player.Sensor,
            player.Motor,
            player.Input);
        blaster.ConfigureTuning(12f, 4.5f, 19f, 2.2f, 10);
    }

    internal static CameraFollow2D CreateCamera(Transform parent, PlayerBundle player, float maximumX)
    {
        GameObject cameraObject = CreateChild(parent, "Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.backgroundColor = new Color(0.025f, 0.035f, 0.08f);
        cameraObject.transform.position = new Vector3(2f, 3f, -10f);
        CameraFollow2D follow = cameraObject.AddComponent<CameraFollow2D>();
        follow.Configure(
            player.Root.transform,
            new Vector2(2.2f, 0.6f),
            0.16f,
            new Vector2(0f, -1f),
            new Vector2(maximumX, 10f),
            player.Motor);
        follow.SnapToTarget();
        return follow;
    }

    private static void CreateWorldGeometry(Transform parent, Sprite sprite, int groundLayer)
    {
        Color ground = new Color(0.12f, 0.32f, 0.48f);
        CreatePlatform(parent, "Platform 01", sprite, new Vector3(5f, 0f, 0f), new Vector2(14f, 1f), ground, groundLayer);
        CreatePlatform(parent, "Platform 02", sprite, new Vector3(14.5f, 1.2f, 0f), new Vector2(4f, 0.8f), ground, groundLayer);
        CreatePlatform(parent, "Platform 03", sprite, new Vector3(24f, 0f, 0f), new Vector2(10f, 1f), ground, groundLayer);
        CreatePlatform(parent, "Platform 04", sprite, new Vector3(35f, 0f, 0f), new Vector2(11f, 1f), ground, groundLayer);
        CreatePlatform(parent, "Platform 05", sprite, new Vector3(47f, 0f, 0f), new Vector2(10f, 1f), ground, groundLayer);
        CreatePlatform(parent, "Platform 06", sprite, new Vector3(58f, 1.5f, 0f), new Vector2(8f, 0.8f), ground, groundLayer);
        CreatePlatform(parent, "Platform 07", sprite, new Vector3(69f, 0f, 0f), new Vector2(13f, 1f), ground, groundLayer);
        CreatePlatform(parent, "Wall Jump Left", sprite, new Vector3(54f, 4f, 0f), new Vector2(1f, 7f), ground, groundLayer);
        CreatePlatform(parent, "Wall Jump Right", sprite, new Vector3(62f, 5f, 0f), new Vector2(1f, 8f), ground, groundLayer);
    }

    internal static void CreateHudAndControls(
        Transform parent,
        Sprite whiteSprite,
        Font font,
        PlayerInputRouter router,
        string stageTitle)
    {
        GameObject eventSystemObject = CreateChild(parent, "EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<StandaloneInputModule>();

        GameObject canvasObject = new GameObject(
            "HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(parent, false);
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        CreateLabel(canvasObject.transform, font, stageTitle, new Vector2(0f, -45f));
        CreateHealthArt(canvasObject.transform);
        CreateControl(canvasObject.transform, whiteSprite, font, router, TouchActionButton.Action.Left, "LEFT", new Vector2(140f, 140f), false);
        CreateControl(canvasObject.transform, whiteSprite, font, router, TouchActionButton.Action.Right, "RIGHT", new Vector2(330f, 140f), false);
        CreateControl(canvasObject.transform, whiteSprite, font, router, TouchActionButton.Action.Jump, "JUMP", new Vector2(-150f, 160f), true);
        CreateControl(canvasObject.transform, whiteSprite, font, router, TouchActionButton.Action.Fire, "FIRE", new Vector2(-350f, 125f), true);
        CreateControl(canvasObject.transform, whiteSprite, font, router, TouchActionButton.Action.Dash, "DASH", new Vector2(-545f, 160f), true);
    }

    private static void RegisterPlayerAnimations(SpriteSequenceAnimator animator)
    {
        RegisterAnimation(animator, "Idle", "Hero/Idle", 12f, true);
        RegisterAnimation(animator, "Run", "Hero/Walk", 14f, true);
        RegisterAnimation(animator, "JumpRise", "Hero/Jump", 12f, false);
        RegisterAnimation(animator, "Fall", "Hero/Jump", 12f, false);
        RegisterAnimation(animator, "Dash", "Hero/Roll or DoubleJump", 16f, false);
        RegisterAnimation(animator, "WallSlide", "Hero/Slide", 12f, true);
    }

    private static void RegisterAlienAnimations(SpriteSequenceAnimator animator)
    {
        RegisterAnimation(animator, "Idle", "Alien01/FlyIdle", 12f, true);
        RegisterAnimation(animator, "Move", "Alien01/FlyMove", 14f, true);
        RegisterAnimation(animator, "Attack", "Alien01/Attack", 16f, false);
    }

    internal static void RegisterBossAnimations(SpriteSequenceAnimator animator)
    {
        RegisterAnimation(animator, "Idle", "BossCharacter3/Idle", 10f, true);
        RegisterAnimation(animator, "Move", "BossCharacter3/Moving", 12f, true);
        RegisterAnimation(animator, "Attack", "BossCharacter3/Hit_Step1", 12f, false);
        RegisterAnimation(animator, "Recovery", "BossCharacter3/Hit_Step2", 10f, false);
        RegisterAnimation(animator, "Hit", "BossCharacter3/Hit_Step3", 12f, false);
        RegisterAnimation(animator, "Dead", "BossCharacter3/Die", 10f, false);
    }

    internal static void RegisterAnimation(
        SpriteSequenceAnimator animator,
        string stateName,
        string folder,
        float framesPerSecond,
        bool loop)
    {
        Sprite[] frames = SuppliedAssetImporter.LoadSequence(folder);
        if (frames.Length > 0)
        {
            animator.RegisterSequence(stateName, frames, framesPerSecond, loop);
        }
    }

    internal static AudioSource CreateMusic(Transform parent)
    {
        AudioClip music = SuppliedAssetImporter.LoadAudio(
            "Music/Main_theme_exclusion_zone_looped.wav");
        if (music == null)
        {
            return null;
        }

        GameObject audioObject = CreateChild(parent, "Cyberpunk Music");
        AudioSource source = audioObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.playOnAwake = true;
        source.volume = 0.55f;
        return source;
    }

    private static void CreateHealthArt(Transform parent)
    {
        Sprite fill = SuppliedAssetImporter.LoadSprite("UI/GreenHealthBar.png");
        Sprite frame = SuppliedAssetImporter.LoadSprite("UI/HealthBar.png");
        CreateHudImage(parent, "Health Fill", fill, new Vector2(190f, -85f));
        CreateHudImage(parent, "Health Frame", frame, new Vector2(190f, -85f));
    }

    private static void CreateHudImage(
        Transform parent,
        string name,
        Sprite sprite,
        Vector2 position)
    {
        if (sprite == null)
        {
            return;
        }

        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(320f, 60f);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
    }

    private static Sprite GetControlSprite(TouchActionButton.Action action)
    {
        switch (action)
        {
            case TouchActionButton.Action.Left:
                return SuppliedAssetImporter.LoadSprite("UI/LeftArrow.png");
            case TouchActionButton.Action.Right:
                return SuppliedAssetImporter.LoadSprite("UI/RightArrow.png");
            case TouchActionButton.Action.Jump:
                return SuppliedAssetImporter.LoadSprite("Controls/icon_jump.png");
            case TouchActionButton.Action.Fire:
                return SuppliedAssetImporter.LoadSprite("Controls/icon_target.png");
            case TouchActionButton.Action.Dash:
                return SuppliedAssetImporter.LoadSprite("Controls/button_circle.png");
            default:
                throw new ArgumentOutOfRangeException(nameof(action));
        }
    }

    private static void CreateControl(
        Transform parent,
        Sprite sprite,
        Font font,
        PlayerInputRouter router,
        TouchActionButton.Action action,
        string label,
        Vector2 position,
        bool anchorRight)
    {
        GameObject buttonObject = new GameObject(
            label, typeof(RectTransform), typeof(Image), typeof(TouchActionButton));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorRight ? new Vector2(1f, 0f) : Vector2.zero;
        rect.anchorMax = rect.anchorMin;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(150f, 150f);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = GetControlSprite(action) ?? sprite;
        image.color = new Color(0.12f, 0.8f, 1f, 0.42f);
        buttonObject.GetComponent<TouchActionButton>().Configure(router, action);
        CreateCenteredText(buttonObject.transform, font, label, 26);
    }

    private static void CreateLabel(Transform parent, Font font, string text, Vector2 position)
    {
        GameObject label = new GameObject("Stage Label", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(parent, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = rect.anchorMin;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(900f, 70f);
        Text uiText = label.GetComponent<Text>();
        uiText.font = font;
        uiText.text = text;
        uiText.fontSize = 34;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.color = new Color(0.25f, 0.95f, 1f);
    }

    private static void CreateCenteredText(Transform parent, Font font, string text, int size)
    {
        GameObject label = new GameObject("Label", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(parent, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Text uiText = label.GetComponent<Text>();
        uiText.font = font;
        uiText.text = text;
        uiText.fontSize = size;
        uiText.fontStyle = FontStyle.Bold;
        uiText.alignment = TextAnchor.MiddleCenter;
        uiText.color = Color.white;
    }

    internal static Checkpoint2D CreateCheckpoint(
        Transform parent,
        string objectName,
        string stableId,
        Vector3 position)
    {
        GameObject checkpointObject = CreateTriggerBox(parent, objectName, position, new Vector2(1.5f, 3f));
        Checkpoint2D checkpoint = checkpointObject.AddComponent<Checkpoint2D>();
        checkpoint.Configure(stableId, checkpointObject.transform);
        return checkpoint;
    }

    internal static GameObject CreatePlatform(
        Transform parent,
        string name,
        Sprite sprite,
        Vector3 position,
        Vector2 size,
        Color color,
        int layer)
    {
        GameObject gameObject = CreateChild(parent, name);
        gameObject.transform.position = position;
        gameObject.layer = layer;
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = size;
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = size;
        return gameObject;
    }

    internal static GameObject CreateTriggerBox(
        Transform parent,
        string name,
        Vector3 position,
        Vector2 size)
    {
        GameObject gameObject = CreateChild(parent, name);
        gameObject.transform.position = position;
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = size;
        collider.isTrigger = true;
        return gameObject;
    }

    internal static GameObject CreateSpriteObject(
        Transform parent,
        string name,
        Sprite sprite,
        Color color,
        Vector3 position,
        Vector2 size)
    {
        GameObject gameObject = CreateChild(parent, name);
        gameObject.transform.position = position;
        SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        Vector2 spriteSize = sprite == null ? Vector2.one : sprite.bounds.size;
        gameObject.transform.localScale = new Vector3(
            size.x / Mathf.Max(0.01f, spriteSize.x),
            size.y / Mathf.Max(0.01f, spriteSize.y),
            1f);
        return gameObject;
    }

    internal static GameObject CreateChild(Transform parent, string name)
    {
        GameObject gameObject = new GameObject(name);
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }

    internal static void EnsureBuildScene(string path)
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        for (int index = 0; index < scenes.Count; index++)
        {
            if (string.Equals(scenes[index].path, path, StringComparison.Ordinal))
            {
                scenes[index] = new EditorBuildSettingsScene(path, true);
                EditorBuildSettings.scenes = scenes.ToArray();
                return;
            }
        }

        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    internal static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int index = 1; index < parts.Length; index++)
        {
            string next = current + "/" + parts[index];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[index]);
            }

            current = next;
        }
    }

    internal static int EnsureLayer(string layerName)
    {
        int existing = LayerMask.NameToLayer(layerName);
        if (existing >= 0)
        {
            return existing;
        }

        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        for (int index = 8; index < 32; index++)
        {
            SerializedProperty layer = layers.GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(layer.stringValue))
            {
                layer.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return index;
            }
        }

        throw new InvalidOperationException("No free user layer is available for " + layerName + ".");
    }

    internal sealed class PlayerBundle
    {
        public PlayerBundle(
            GameObject root,
            Rigidbody2D body,
            PlayerInputRouter input,
            PlayerMotor2D motor,
            DamageableBehaviour health,
            TargetingSensor2D sensor,
            Transform muzzle)
        {
            Root = root;
            Body = body;
            Input = input;
            Motor = motor;
            Health = health;
            Sensor = sensor;
            Muzzle = muzzle;
        }

        public GameObject Root { get; }
        public Rigidbody2D Body { get; }
        public PlayerInputRouter Input { get; }
        public PlayerMotor2D Motor { get; }
        public DamageableBehaviour Health { get; }
        public TargetingSensor2D Sensor { get; }
        public Transform Muzzle { get; }
    }

    internal sealed class AlienBundle
    {
        public AlienBundle(GameObject root, DamageableBehaviour health, Targetable2D targetable)
        {
            Root = root;
            Health = health;
            Targetable = targetable;
        }

        public GameObject Root { get; }
        public DamageableBehaviour Health { get; }
        public Targetable2D Targetable { get; }
    }
}
}
