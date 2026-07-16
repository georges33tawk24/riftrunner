using System;
using System.Collections.Generic;
using RiftRunner.Stage;

namespace RiftRunner.Campaign
{
public static class CampaignLayoutPlanner
{
    public static StageLayoutPlan Create(StageBlueprint blueprint)
    {
        if (blueprint == null)
        {
            throw new ArgumentNullException(nameof(blueprint));
        }

        var random = new StableRandom(blueprint.GenerationSeed);
        List<PlatformPlan> platforms = CreatePlatforms(blueprint, random);
        float playerStartX = platforms[0].StartX + 2f;
        float exitX = platforms[platforms.Count - 1].EndX - 2f;
        var checkpoints = CreateAnchors(blueprint.CheckpointIds, platforms, playerStartX, exitX, true);
        var encounters = CreateAnchors(blueprint.EncounterIds, platforms, playerStartX, exitX, false);
        var traversal = CreateTraversal(blueprint, platforms, playerStartX, exitX);
        var branches = CreateBranches(blueprint, platforms, exitX);
        return new StageLayoutPlan(
            blueprint,
            platforms,
            checkpoints,
            encounters,
            traversal,
            branches,
            playerStartX,
            exitX);
    }

    private static List<PlatformPlan> CreatePlatforms(StageBlueprint blueprint, StableRandom random)
    {
        var platforms = new List<PlatformPlan>();
        int remainingTiles = blueprint.RouteTileCount;
        float cursor = 0f;
        float surfaceY = 0f;
        while (remainingTiles > 0)
        {
            int width = Math.Min(remainingTiles, 16 + random.Next(9));
            int tileVariant = 1 + random.Next(100);
            platforms.Add(new PlatformPlan(cursor, width, surfaceY, tileVariant));
            remainingTiles -= width;
            cursor += width;
            if (remainingTiles <= 0)
            {
                break;
            }

            cursor += 3 + random.Next(3);
            surfaceY = Clamp(surfaceY + (random.Next(3) - 1) * 0.75f, -0.75f, 2.25f);
        }

        return platforms;
    }

    private static List<StageAnchorPlan> CreateAnchors(
        IReadOnlyList<string> ids,
        IList<PlatformPlan> platforms,
        float playerStartX,
        float exitX,
        bool includeStart)
    {
        var anchors = new List<StageAnchorPlan>(ids.Count);
        for (int index = 0; index < ids.Count; index++)
        {
            float fraction;
            if (includeStart && index == 0)
            {
                fraction = 0f;
            }
            else if (includeStart)
            {
                fraction = (float)index / ids.Count;
            }
            else
            {
                fraction = (float)(index + 1) / (ids.Count + 1);
            }

            float target = playerStartX + (exitX - playerStartX) * fraction;
            PlatformPlan platform = FindPlatform(platforms, target);
            float x = Clamp(target, platform.StartX + 2f, platform.EndX - 2f);
            anchors.Add(new StageAnchorPlan(ids[index], x, platform.SurfaceY + 1.1f));
        }

        return anchors;
    }

    private static List<TraversalSetPiecePlan> CreateTraversal(
        StageBlueprint blueprint,
        IList<PlatformPlan> platforms,
        float playerStartX,
        float exitX)
    {
        var setPieces = new List<TraversalSetPiecePlan>(blueprint.TraversalSetPieceCount);
        for (int index = 0; index < blueprint.TraversalSetPieceCount; index++)
        {
            float fraction = (float)(index + 1) / (blueprint.TraversalSetPieceCount + 1);
            float target = playerStartX + (exitX - playerStartX) * fraction;
            PlatformPlan platform = FindPlatform(platforms, target);
            TraversalSetPieceKind kind = (TraversalSetPieceKind)(
                (index + blueprint.Difficulty - 1) % 4);
            setPieces.Add(new TraversalSetPiecePlan(kind, target, platform.SurfaceY));
        }

        return setPieces;
    }

    private static List<StageBranchPlan> CreateBranches(
        StageBlueprint blueprint,
        IList<PlatformPlan> platforms,
        float exitX)
    {
        var branches = new List<StageBranchPlan>();
        if (blueprint.Kind != StageKind.Normal)
        {
            return branches;
        }

        float rewardStart = FindPlatform(platforms, exitX * 0.24f).StartX + 3f;
        float rewardRejoin = rewardStart + 18f + blueprint.Difficulty;
        branches.Add(new StageBranchPlan(
            BranchKind.Reward,
            rewardStart,
            rewardRejoin,
            4.5f + blueprint.Difficulty * 0.25f,
            blueprint.Id + "-reward-cache"));

        float fragmentStart = FindPlatform(platforms, exitX * 0.66f).StartX + 3f;
        float fragmentRejoin = fragmentStart + 20f + blueprint.Difficulty;
        branches.Add(new StageBranchPlan(
            BranchKind.Fragment,
            fragmentStart,
            fragmentRejoin,
            5.5f + blueprint.Difficulty * 0.25f,
            blueprint.FragmentIds[0]));
        return branches;
    }

    private static PlatformPlan FindPlatform(IList<PlatformPlan> platforms, float x)
    {
        PlatformPlan closest = platforms[0];
        float closestDistance = float.MaxValue;
        for (int index = 0; index < platforms.Count; index++)
        {
            PlatformPlan platform = platforms[index];
            if (x >= platform.StartX && x <= platform.EndX)
            {
                return platform;
            }

            float distance = x < platform.StartX
                ? platform.StartX - x
                : x - platform.EndX;
            if (distance < closestDistance)
            {
                closest = platform;
                closestDistance = distance;
            }
        }

        return closest;
    }

    private static float Clamp(float value, float minimum, float maximum)
    {
        return Math.Max(minimum, Math.Min(maximum, value));
    }

    private sealed class StableRandom
    {
        private uint state;

        public StableRandom(int seed)
        {
            state = unchecked((uint)seed);
            if (state == 0)
            {
                state = 0x6d2b79f5u;
            }
        }

        public int Next(int exclusiveMaximum)
        {
            if (exclusiveMaximum <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveMaximum));
            }

            state = unchecked(state * 1664525u + 1013904223u);
            return (int)(state % (uint)exclusiveMaximum);
        }
    }
}
}
