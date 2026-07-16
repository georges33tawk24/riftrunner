using System;
using System.Collections.Generic;
using System.Globalization;
using RiftRunner.Campaign;
using RiftRunner.Combat;
using RiftRunner.Enemies;
using RiftRunner.Progression;
using RiftRunner.Presentation;
using RiftRunner.Stage;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RiftRunner.Editor
{
public static class CampaignSceneBuilder
{
    public const string SceneFolder = "Assets/RiftRunner/Scenes/Campaign";

    [MenuItem("Rift Runner/Build Full Campaign")]
    public static void BuildAll()
    {
        SuppliedAssetImporter.ApplyImportSettings();
        VerticalSliceBuilder.EnsureFolder(SceneFolder);
        int groundLayer = VerticalSliceBuilder.EnsureLayer("Ground");
        Sprite fallbackSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        Sprite heroSprite = SuppliedAssetImporter.LoadSprite("Hero/Idle/Idle_00.png") ?? fallbackSprite;
        Sprite bossSprite = SuppliedAssetImporter.LoadSprite(
            "BossCharacter3/Idle/skeleton-Idle_0.png") ?? fallbackSprite;
        Font font = AssetDatabase.GetBuiltinExtraResource<Font>("Arial.ttf");

        string[] scenePaths = GetScenePaths();
        for (int index = 0; index < CampaignBlueprints.All.Count; index++)
        {
            BuildStage(
                CampaignBlueprints.All[index],
                scenePaths[index],
                index,
                groundLayer,
                fallbackSprite,
                heroSprite,
                bossSprite,
                font);
        }

        GameUiSceneBuilder.BuildMenuScenes();

        string[] buildScenePaths = GetBuildScenePaths();
        var buildScenes = new EditorBuildSettingsScene[buildScenePaths.Length];
        for (int index = 0; index < buildScenePaths.Length; index++)
        {
            buildScenes[index] = new EditorBuildSettingsScene(buildScenePaths[index], true);
        }

        EditorBuildSettings.scenes = buildScenes;
        AssetDatabase.SaveAssets();
        Debug.Log("Rift Runner campaign generated: " + string.Join(", ", scenePaths));
    }

    public static string[] GetScenePaths()
    {
        var paths = new string[CampaignBlueprints.All.Count];
        for (int index = 0; index < CampaignBlueprints.All.Count; index++)
        {
            paths[index] = SceneFolder + "/" + (index + 1).ToString("00", CultureInfo.InvariantCulture) +
                "_" + ToSceneName(CampaignBlueprints.All[index].DisplayName) + ".unity";
        }

        return paths;
    }

    public static string[] GetBuildScenePaths()
    {
        string[] campaign = GetScenePaths();
        var paths = new string[campaign.Length + 2];
        paths[0] = GameUiSceneBuilder.MainMenuScenePath;
        paths[1] = GameUiSceneBuilder.StageSelectScenePath;
        Array.Copy(campaign, 0, paths, 2, campaign.Length);
        return paths;
    }

    private static void BuildStage(
        StageBlueprint blueprint,
        string scenePath,
        int stageIndex,
        int groundLayer,
        Sprite fallbackSprite,
        Sprite heroSprite,
        Sprite bossSprite,
        Font font)
    {
        StageLayoutPlan plan = CampaignLayoutPlanner.Create(blueprint);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("RiftRunner Campaign - " + blueprint.DisplayName);
        GameObject backdrop = VerticalSliceBuilder.CreateChild(root.transform, "Backdrop");
        GameObject geometry = VerticalSliceBuilder.CreateChild(root.transform, "Geometry");
        GameObject actors = VerticalSliceBuilder.CreateChild(root.transform, "Actors");
        GameObject systems = VerticalSliceBuilder.CreateChild(root.transform, "Systems");
        GameObject encountersRoot = VerticalSliceBuilder.CreateChild(actors.transform, "Encounters");

        CreateBackdrop(backdrop.transform, plan.ExitX + 12f, stageIndex, fallbackSprite);
        CreateRoute(geometry.transform, plan, stageIndex, groundLayer, fallbackSprite);
        CreateTraversalSetPieces(geometry.transform, plan, stageIndex, groundLayer, fallbackSprite);
        List<FragmentPickup2D> fragmentPickups = CreateBranches(
            geometry.transform, plan, groundLayer, fallbackSprite);

        float playerY = plan.SurfaceAt(plan.PlayerStartX) + 1.1f;
        VerticalSliceBuilder.PlayerBundle player = VerticalSliceBuilder.CreatePlayer(
            actors.transform,
            heroSprite,
            groundLayer);
        player.Root.transform.position = new Vector3(plan.PlayerStartX, playerY, 0f);

        Projectile2D projectileTemplate = VerticalSliceBuilder.CreateProjectileTemplate(
            systems.transform,
            fallbackSprite);
        VerticalSliceBuilder.ConfigurePlayerBlaster(player, projectileTemplate, systems.transform);

        var gates = new List<EncounterGate2D>(plan.Encounters.Count);
        for (int index = 0; index < plan.Encounters.Count; index++)
        {
            gates.Add(CreateEncounter(
                encountersRoot.transform,
                geometry.transform,
                plan,
                plan.Encounters[index],
                index,
                player,
                blueprint,
                bossSprite,
                fallbackSprite,
                groundLayer,
                projectileTemplate,
                systems.transform));
        }

        var checkpoints = new List<Checkpoint2D>(plan.Checkpoints.Count);
        for (int index = 0; index < plan.Checkpoints.Count; index++)
        {
            StageAnchorPlan checkpoint = plan.Checkpoints[index];
            checkpoints.Add(VerticalSliceBuilder.CreateCheckpoint(
                systems.transform,
                "Checkpoint " + (index + 1).ToString("00", CultureInfo.InvariantCulture),
                checkpoint.StableId,
                new Vector3(checkpoint.X, checkpoint.Y, 0f)));
        }

        GameObject stageObject = VerticalSliceBuilder.CreateChild(systems.transform, "Stage Controller");
        StageController stage = stageObject.AddComponent<StageController>();
        stage.Configure(
            player.Root.transform,
            player.Body,
            player.Health,
            checkpoints.ToArray(),
            gates.ToArray(),
            CopyIds(blueprint.FragmentIds));
        for (int index = 0; index < fragmentPickups.Count; index++)
        {
            fragmentPickups[index].Bind(stage);
        }

        GameObject progressObject = VerticalSliceBuilder.CreateChild(systems.transform, "Campaign Progress");
        CampaignProgressController campaignProgress =
            progressObject.AddComponent<CampaignProgressController>();
        campaignProgress.Configure(
            stageIndex + 1,
            stage,
            player.Health,
            player.Root.GetComponent<PlayerBlaster>());

        CreateHazardFloor(systems.transform, plan, stage);
        CreateExit(systems.transform, plan, stage, fallbackSprite);
        AudioSource music = VerticalSliceBuilder.CreateMusic(systems.transform);
        CameraFollow2D cameraFollow = VerticalSliceBuilder.CreateCamera(
            root.transform, player, plan.ExitX + 2f);
        CreateStageAudio(systems.transform, music, player, stage, cameraFollow);
        VerticalSliceBuilder.CreateHudAndControls(
            root.transform,
            fallbackSprite,
            font,
            player.Input,
            "RIFT RUNNER - " + blueprint.DisplayName.ToUpperInvariant());
        GameUiSceneBuilder.CreateCampaignOverlay(
            root.transform,
            stage,
            campaignProgress,
            SuppliedAssetImporter.LoadSprite("UI/BigBgBox.png") ?? fallbackSprite,
            font);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, scenePath))
        {
            throw new InvalidOperationException("Failed to save generated campaign scene: " + scenePath);
        }
    }

    private static void CreateBackdrop(
        Transform parent,
        float worldWidth,
        int stageIndex,
        Sprite fallbackSprite)
    {
        Color[] tones =
        {
            new Color(0.11f, 0.18f, 0.32f),
            new Color(0.22f, 0.08f, 0.28f),
            new Color(0.07f, 0.18f, 0.25f),
            new Color(0.04f, 0.14f, 0.18f),
            new Color(0.24f, 0.08f, 0.12f),
            new Color(0.12f, 0.03f, 0.18f)
        };

        Sprite far = SuppliedAssetImporter.LoadSprite("Environment/Background/Night/1.png") ?? fallbackSprite;
        Sprite middle = SuppliedAssetImporter.LoadSprite(
            "Environment/Background/Night/" + (2 + stageIndex % 4) + ".png") ?? fallbackSprite;
        Sprite lights = SuppliedAssetImporter.LoadSprite("Environment/Background/Overlay_illumination.png");
        CreateBackdropStrip(parent, "Far Skyline", far, worldWidth, 18f, 8f, -20, tones[stageIndex]);
        CreateBackdropStrip(parent, "Market Skyline", middle, worldWidth, 15f, 6f, -15, Color.white);
        if (lights != null)
        {
            CreateBackdropStrip(parent, "Neon Illumination", lights, worldWidth, 15f, 6f, -10,
                new Color(1f, 1f, 1f, 0.72f));
        }
    }

    private static void CreateBackdropStrip(
        Transform parent,
        string name,
        Sprite sprite,
        float width,
        float height,
        float y,
        int sortingOrder,
        Color color)
    {
        GameObject strip = VerticalSliceBuilder.CreateChild(parent, name);
        strip.transform.position = new Vector3(width * 0.5f, y, 4f);
        SpriteRenderer renderer = strip.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(width * 2.4f, height);
        renderer.sortingOrder = sortingOrder;
        renderer.color = color;
        ParallaxLayer2D parallax = strip.AddComponent<ParallaxLayer2D>();
        parallax.Configure(sortingOrder <= -20 ? 0.05f : 0.11f);
    }

    private static void CreateRoute(
        Transform parent,
        StageLayoutPlan plan,
        int stageIndex,
        int groundLayer,
        Sprite fallbackSprite)
    {
        Color[] routeColors =
        {
            new Color(0.68f, 0.83f, 0.9f),
            new Color(0.95f, 0.65f, 0.92f),
            new Color(0.5f, 0.82f, 0.92f),
            new Color(0.45f, 0.72f, 0.76f),
            new Color(1f, 0.56f, 0.46f),
            new Color(0.82f, 0.52f, 1f)
        };

        for (int index = 0; index < plan.Platforms.Count; index++)
        {
            PlatformPlan platform = plan.Platforms[index];
            string tileNumber = platform.TileVariant.ToString("00", CultureInfo.InvariantCulture);
            Sprite tile = SuppliedAssetImporter.LoadSprite(
                "Environment/Tiles/Tile_" + tileNumber + ".png") ?? fallbackSprite;
            VerticalSliceBuilder.CreatePlatform(
                parent,
                "Route " + (index + 1).ToString("00", CultureInfo.InvariantCulture),
                tile,
                new Vector3(platform.StartX + platform.Width * 0.5f, platform.SurfaceY - 0.5f, 0f),
                new Vector2(platform.Width, 1f),
                routeColors[stageIndex],
                groundLayer);
        }
    }

    private static void CreateTraversalSetPieces(
        Transform parent,
        StageLayoutPlan plan,
        int stageIndex,
        int groundLayer,
        Sprite fallbackSprite)
    {
        Sprite accentTile = SuppliedAssetImporter.LoadSprite(
            "Environment/Tiles/Tile_" + (81 + stageIndex * 3).ToString("00", CultureInfo.InvariantCulture) + ".png") ?? fallbackSprite;
        Color color = Color.Lerp(Color.cyan, Color.magenta, stageIndex / 5f);
        for (int index = 0; index < plan.TraversalSetPieces.Count; index++)
        {
            TraversalSetPiecePlan setPiece = plan.TraversalSetPieces[index];
            Transform group = VerticalSliceBuilder.CreateChild(
                parent,
                "Traversal " + (index + 1).ToString("00", CultureInfo.InvariantCulture) + " - " + setPiece.Kind).transform;
            switch (setPiece.Kind)
            {
                case TraversalSetPieceKind.WallJumpTower:
                    VerticalSliceBuilder.CreatePlatform(group, "Left Wall", accentTile,
                        new Vector3(setPiece.X - 3f, setPiece.SurfaceY + 3f, 0f),
                        new Vector2(0.8f, 6f), color, groundLayer);
                    VerticalSliceBuilder.CreatePlatform(group, "Right Wall", accentTile,
                        new Vector3(setPiece.X + 3f, setPiece.SurfaceY + 4f, 0f),
                        new Vector2(0.8f, 7f), color, groundLayer);
                    break;
                case TraversalSetPieceKind.StaggeredCanopies:
                    CreateAscendingPlatforms(group, accentTile, setPiece.X, setPiece.SurfaceY, color, groundLayer, 1f);
                    break;
                case TraversalSetPieceKind.HazardGauntlet:
                    CreateAscendingPlatforms(group, accentTile, setPiece.X, setPiece.SurfaceY, color, groundLayer, -1f);
                    break;
                case TraversalSetPieceKind.VerticalDrop:
                    VerticalSliceBuilder.CreatePlatform(group, "Upper Ledge", accentTile,
                        new Vector3(setPiece.X - 2.5f, setPiece.SurfaceY + 4f, 0f),
                        new Vector2(5f, 0.7f), color, groundLayer);
                    VerticalSliceBuilder.CreatePlatform(group, "Drop Wall", accentTile,
                        new Vector3(setPiece.X + 2.5f, setPiece.SurfaceY + 2f, 0f),
                        new Vector2(0.7f, 4f), color, groundLayer);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    private static void CreateAscendingPlatforms(
        Transform parent,
        Sprite sprite,
        float originX,
        float surfaceY,
        Color color,
        int groundLayer,
        float direction)
    {
        for (int step = 0; step < 4; step++)
        {
            VerticalSliceBuilder.CreatePlatform(
                parent,
                "Canopy Step " + (step + 1),
                sprite,
                new Vector3(originX + direction * (step - 1.5f) * 2.4f, surfaceY + 1.5f + step * 1.1f, 0f),
                new Vector2(3.2f, 0.55f),
                color,
                groundLayer);
        }
    }

    private static List<FragmentPickup2D> CreateBranches(
        Transform parent,
        StageLayoutPlan plan,
        int groundLayer,
        Sprite fallbackSprite)
    {
        var pickups = new List<FragmentPickup2D>();
        Sprite branchTile = SuppliedAssetImporter.LoadSprite("Environment/Tiles/Tile_96.png") ?? fallbackSprite;
        for (int index = 0; index < plan.Branches.Count; index++)
        {
            StageBranchPlan branch = plan.Branches[index];
            Transform group = VerticalSliceBuilder.CreateChild(parent, branch.Kind + " Branch").transform;
            float routeSurface = plan.SurfaceAt(branch.StartX);
            Color color = branch.Kind == BranchKind.Fragment
                ? new Color(0.55f, 0.25f, 1f)
                : new Color(1f, 0.78f, 0.2f);
            for (int step = 0; step < 3; step++)
            {
                VerticalSliceBuilder.CreatePlatform(group, "Entry Step " + (step + 1), branchTile,
                    new Vector3(branch.StartX + step * 2.4f, routeSurface + 1.2f + step * 1.2f, 0f),
                    new Vector2(2.8f, 0.55f), color, groundLayer);
            }

            float branchWidth = branch.RejoinX - branch.StartX - 7f;
            VerticalSliceBuilder.CreatePlatform(group, "Branch Walkway", branchTile,
                new Vector3(branch.StartX + 3.5f + branchWidth * 0.5f, routeSurface + branch.Height, 0f),
                new Vector2(branchWidth, 0.7f), color, groundLayer);
            for (int step = 0; step < 3; step++)
            {
                VerticalSliceBuilder.CreatePlatform(group, "Rejoin Step " + (step + 1), branchTile,
                    new Vector3(branch.RejoinX - step * 2.4f, routeSurface + 1.2f + step * 1.2f, 0f),
                    new Vector2(2.8f, 0.55f), color, groundLayer);
            }

            GameObject marker = VerticalSliceBuilder.CreateSpriteObject(
                group,
                branch.MarkerId,
                fallbackSprite,
                color,
                new Vector3((branch.StartX + branch.RejoinX) * 0.5f, routeSurface + branch.Height + 1.2f, -0.2f),
                new Vector2(0.9f, 0.9f));
            marker.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
            if (branch.Kind == BranchKind.Fragment)
            {
                CircleCollider2D collider = marker.AddComponent<CircleCollider2D>();
                collider.isTrigger = true;
                FragmentPickup2D pickup = marker.AddComponent<FragmentPickup2D>();
                pickup.Configure(branch.MarkerId);
                pickups.Add(pickup);
            }
        }

        return pickups;
    }

    private static EncounterGate2D CreateEncounter(
        Transform actorsParent,
        Transform geometryParent,
        StageLayoutPlan plan,
        StageAnchorPlan encounter,
        int encounterIndex,
        VerticalSliceBuilder.PlayerBundle player,
        StageBlueprint blueprint,
        Sprite bossSprite,
        Sprite fallbackSprite,
        int groundLayer,
        Projectile2D projectileTemplate,
        Transform projectilePoolParent)
    {
        Transform group = VerticalSliceBuilder.CreateChild(
            actorsParent,
            "Encounter " + (encounterIndex + 1).ToString("00", CultureInfo.InvariantCulture)).transform;
        float arenaSurface = encounter.Y - 1.1f;
        float arenaWidth = blueprint.Kind == StageKind.Boss ? 34f : 20f;
        VerticalSliceBuilder.CreatePlatform(
            geometryParent,
            "Arena Floor - " + encounter.StableId,
            fallbackSprite,
            new Vector3(encounter.X, arenaSurface - 0.5f, 0f),
            new Vector2(arenaWidth, 1f),
            blueprint.Kind == StageKind.Boss
                ? new Color(0.42f, 0.08f, 0.55f)
                : new Color(0.12f, 0.38f, 0.5f),
            groundLayer);
        int requestedEnemyCount = blueprint.Kind == StageKind.Boss
            ? 1
            : 1 + Math.Min(2, (blueprint.Difficulty + encounterIndex) / 2);
        IReadOnlyList<EnemyProfile> composition = blueprint.Kind == StageKind.Boss
            ? Array.Empty<EnemyProfile>()
            : EnemyRosterPlanner.CreateComposition(
                blueprint.Difficulty,
                encounterIndex,
                requestedEnemyCount);
        int enemyCount = blueprint.Kind == StageKind.Boss ? 1 : composition.Count;
        var health = new List<DamageableBehaviour>(enemyCount);
        for (int enemyIndex = 0; enemyIndex < enemyCount; enemyIndex++)
        {
            bool boss = blueprint.Kind == StageKind.Boss;
            float offset = (enemyIndex - (enemyCount - 1) * 0.5f) * 3.2f;
            string targetId = encounter.StableId + "-enemy-" + enemyIndex;
            VerticalSliceBuilder.AlienBundle enemy;
            if (boss)
            {
                enemy = VerticalSliceBuilder.CreateBoss(
                    group,
                    bossSprite,
                    fallbackSprite,
                    player.Root.transform,
                    player.Health,
                    projectileTemplate,
                    projectilePoolParent,
                    new Vector3(encounter.X + offset, encounter.Y + 1f, 0f),
                    targetId);
            }
            else
            {
                enemy = VerticalSliceBuilder.CreateProfiledAlien(
                    group,
                    composition[enemyIndex],
                    fallbackSprite,
                    player.Root.transform,
                    player.Health,
                    projectileTemplate,
                    projectilePoolParent,
                    new Vector3(encounter.X + offset, encounter.Y, 0f),
                    targetId,
                    1f + (blueprint.Difficulty - 1) * 0.08f);
            }
            health.Add(enemy.Health);
            player.Sensor.Register(enemy.Targetable);
        }

        float surface = arenaSurface;
        GameObject barrier = VerticalSliceBuilder.CreatePlatform(
            geometryParent,
            "Barrier - " + encounter.StableId,
            fallbackSprite,
            new Vector3(encounter.X + 8f, surface + 5.5f, 0f),
            new Vector2(0.7f, 12f),
            new Color(1f, 0.08f, 0.34f, 0.78f),
            groundLayer);
        EncounterGate2D gate = barrier.AddComponent<EncounterGate2D>();
        gate.Configure(
            encounter.StableId,
            health.ToArray(),
            new Collider2D[] { barrier.GetComponent<BoxCollider2D>() });
        return gate;
    }

    private static void CreateHazardFloor(Transform parent, StageLayoutPlan plan, StageController stage)
    {
        GameObject hazardObject = VerticalSliceBuilder.CreateTriggerBox(
            parent,
            "World Fall Hazard",
            new Vector3(plan.ExitX * 0.5f, -8.5f, 0f),
            new Vector2(plan.ExitX + 20f, 3f));
        Hazard2D hazard = hazardObject.AddComponent<Hazard2D>();
        hazard.Configure(stage, 35f, DamageKind.Explosive);
    }

    private static void CreateExit(
        Transform parent,
        StageLayoutPlan plan,
        StageController stage,
        Sprite fallbackSprite)
    {
        float y = plan.SurfaceAt(plan.ExitX) + 2f;
        GameObject exitObject = VerticalSliceBuilder.CreateTriggerBox(
            parent,
            "Stage Exit",
            new Vector3(plan.ExitX, y, 0f),
            new Vector2(2f, 4f));
        StageExit2D exit = exitObject.AddComponent<StageExit2D>();
        exit.Configure(stage);
        SpriteRenderer renderer = exitObject.AddComponent<SpriteRenderer>();
        renderer.sprite = fallbackSprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(1.2f, 4f);
        renderer.color = new Color(0.72f, 0.18f, 1f, 0.72f);
        PortalPulse2D pulse = exitObject.AddComponent<PortalPulse2D>();
        pulse.Configure(renderer);
    }

    private static void CreateStageAudio(
        Transform parent,
        AudioSource music,
        VerticalSliceBuilder.PlayerBundle player,
        StageController stage,
        CameraFollow2D cameraFollow)
    {
        GameObject audio = VerticalSliceBuilder.CreateChild(parent, "Stage Audio");
        AudioSource effects = audio.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.loop = false;
        StageAudioController controller = audio.AddComponent<StageAudioController>();
        controller.Configure(
            music,
            effects,
            SuppliedAssetImporter.LoadAudio("SFX/Shot_1.wav"),
            SuppliedAssetImporter.LoadAudio("SFX/Punch_1.wav"),
            SuppliedAssetImporter.LoadAudio("SFX/Pumpkin_portal_magic.wav"),
            player.Root.GetComponent<PlayerBlaster>(),
            player.Health,
            stage,
            cameraFollow);
    }

    private static string[] CopyIds(IReadOnlyList<string> ids)
    {
        var copy = new string[ids.Count];
        for (int index = 0; index < ids.Count; index++)
        {
            copy[index] = ids[index];
        }

        return copy;
    }

    private static string ToSceneName(string displayName)
    {
        return displayName.Replace(" ", string.Empty);
    }
}
}
