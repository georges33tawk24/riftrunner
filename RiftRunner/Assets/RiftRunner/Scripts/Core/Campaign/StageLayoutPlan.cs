using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace RiftRunner.Campaign
{
public enum TraversalSetPieceKind
{
    WallJumpTower,
    StaggeredCanopies,
    HazardGauntlet,
    VerticalDrop
}

public enum BranchKind
{
    Reward,
    Fragment
}

public sealed class PlatformPlan
{
    public PlatformPlan(float startX, float width, float surfaceY, int tileVariant)
    {
        if (width <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        StartX = startX;
        Width = width;
        SurfaceY = surfaceY;
        TileVariant = tileVariant;
    }

    public float StartX { get; }
    public float Width { get; }
    public float EndX { get { return StartX + Width; } }
    public float SurfaceY { get; }
    public int TileVariant { get; }
}

public sealed class StageAnchorPlan
{
    public StageAnchorPlan(string stableId, float x, float y)
    {
        if (string.IsNullOrWhiteSpace(stableId))
        {
            throw new ArgumentException("A stable id is required.", nameof(stableId));
        }

        StableId = stableId;
        X = x;
        Y = y;
    }

    public string StableId { get; }
    public float X { get; }
    public float Y { get; }
}

public sealed class TraversalSetPiecePlan
{
    public TraversalSetPiecePlan(TraversalSetPieceKind kind, float x, float surfaceY)
    {
        if (!Enum.IsDefined(typeof(TraversalSetPieceKind), kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        Kind = kind;
        X = x;
        SurfaceY = surfaceY;
    }

    public TraversalSetPieceKind Kind { get; }
    public float X { get; }
    public float SurfaceY { get; }
}

public sealed class StageBranchPlan
{
    public StageBranchPlan(BranchKind kind, float startX, float rejoinX, float height, string markerId)
    {
        if (!Enum.IsDefined(typeof(BranchKind), kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        if (rejoinX <= startX)
        {
            throw new ArgumentOutOfRangeException(nameof(rejoinX));
        }

        if (string.IsNullOrWhiteSpace(markerId))
        {
            throw new ArgumentException("A branch marker id is required.", nameof(markerId));
        }

        Kind = kind;
        StartX = startX;
        RejoinX = rejoinX;
        Height = height;
        MarkerId = markerId;
    }

    public BranchKind Kind { get; }
    public float StartX { get; }
    public float RejoinX { get; }
    public float Height { get; }
    public string MarkerId { get; }
}

public sealed class StageLayoutPlan
{
    public StageLayoutPlan(
        StageBlueprint blueprint,
        IList<PlatformPlan> platforms,
        IList<StageAnchorPlan> checkpoints,
        IList<StageAnchorPlan> encounters,
        IList<TraversalSetPiecePlan> traversalSetPieces,
        IList<StageBranchPlan> branches,
        float playerStartX,
        float exitX)
    {
        Blueprint = blueprint ?? throw new ArgumentNullException(nameof(blueprint));
        Platforms = Copy(platforms, nameof(platforms));
        Checkpoints = Copy(checkpoints, nameof(checkpoints));
        Encounters = Copy(encounters, nameof(encounters));
        TraversalSetPieces = Copy(traversalSetPieces, nameof(traversalSetPieces));
        Branches = Copy(branches, nameof(branches));
        PlayerStartX = playerStartX;
        ExitX = exitX;
        Fingerprint = BuildFingerprint();
    }

    public StageBlueprint Blueprint { get; }
    public IReadOnlyList<PlatformPlan> Platforms { get; }
    public IReadOnlyList<StageAnchorPlan> Checkpoints { get; }
    public IReadOnlyList<StageAnchorPlan> Encounters { get; }
    public IReadOnlyList<TraversalSetPiecePlan> TraversalSetPieces { get; }
    public IReadOnlyList<StageBranchPlan> Branches { get; }
    public float PlayerStartX { get; }
    public float ExitX { get; }
    public string Fingerprint { get; }

    public float SurfaceAt(float x)
    {
        PlatformPlan closest = null;
        float closestDistance = float.MaxValue;
        for (int index = 0; index < Platforms.Count; index++)
        {
            PlatformPlan platform = Platforms[index];
            if (x >= platform.StartX && x <= platform.EndX)
            {
                return platform.SurfaceY;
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

        return closest == null ? 0f : closest.SurfaceY;
    }

    private static ReadOnlyCollection<T> Copy<T>(IList<T> source, string parameterName)
    {
        if (source == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        return new ReadOnlyCollection<T>(new List<T>(source));
    }

    private string BuildFingerprint()
    {
        var value = new StringBuilder(Blueprint.Id);
        Append(value, PlayerStartX);
        Append(value, ExitX);
        for (int index = 0; index < Platforms.Count; index++)
        {
            PlatformPlan platform = Platforms[index];
            Append(value, platform.StartX);
            Append(value, platform.Width);
            Append(value, platform.SurfaceY);
            value.Append(':').Append(platform.TileVariant);
        }

        for (int index = 0; index < Checkpoints.Count; index++)
        {
            value.Append('|').Append(Checkpoints[index].StableId);
            Append(value, Checkpoints[index].X);
        }

        for (int index = 0; index < Encounters.Count; index++)
        {
            value.Append('|').Append(Encounters[index].StableId);
            Append(value, Encounters[index].X);
        }

        return value.ToString();
    }

    private static void Append(StringBuilder builder, float value)
    {
        builder.Append(':').Append(value.ToString("0.###", CultureInfo.InvariantCulture));
    }
}
}
