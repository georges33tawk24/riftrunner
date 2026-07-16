using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using RiftRunner.Stage;

namespace RiftRunner.Campaign
{
public sealed class StageBlueprint
{
    private readonly ReadOnlyCollection<string> checkpointIds;
    private readonly ReadOnlyCollection<string> encounterIds;
    private readonly ReadOnlyCollection<string> fragmentIds;

    public StageBlueprint(
        string id,
        string displayName,
        StageKind kind,
        int routeTileCount,
        int checkpointCount,
        int encounterCount,
        int traversalSetPieceCount,
        bool hasRewardBranch,
        bool hasFragmentBranch,
        bool branchesReconnect,
        float estimatedFirstClearMinutes,
        int difficulty,
        int generationSeed)
    {
        ValidateIdentifier(id, nameof(id));
        ValidateIdentifier(displayName, nameof(displayName));
        if (!Enum.IsDefined(typeof(StageKind), kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        if (routeTileCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(routeTileCount));
        }

        if (checkpointCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(checkpointCount));
        }

        if (encounterCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(encounterCount));
        }

        if (traversalSetPieceCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(traversalSetPieceCount));
        }

        if (estimatedFirstClearMinutes <= 0f ||
            float.IsNaN(estimatedFirstClearMinutes) ||
            float.IsInfinity(estimatedFirstClearMinutes))
        {
            throw new ArgumentOutOfRangeException(nameof(estimatedFirstClearMinutes));
        }

        if (difficulty < 1 || difficulty > 6)
        {
            throw new ArgumentOutOfRangeException(nameof(difficulty));
        }

        if (kind == StageKind.Normal && (routeTileCount < 220 || routeTileCount > 320))
        {
            throw new ArgumentOutOfRangeException(nameof(routeTileCount));
        }

        Id = id;
        DisplayName = displayName;
        Kind = kind;
        RouteTileCount = routeTileCount;
        TraversalSetPieceCount = traversalSetPieceCount;
        HasRewardBranch = hasRewardBranch;
        HasFragmentBranch = hasFragmentBranch;
        BranchesReconnect = branchesReconnect;
        EstimatedFirstClearMinutes = estimatedFirstClearMinutes;
        Difficulty = difficulty;
        GenerationSeed = generationSeed;
        checkpointIds = new ReadOnlyCollection<string>(CreateIds(id, "checkpoint", checkpointCount));
        encounterIds = new ReadOnlyCollection<string>(CreateIds(id, "encounter", encounterCount));
        fragmentIds = new ReadOnlyCollection<string>(
            hasFragmentBranch ? CreateIds(id, "fragment", 1) : new List<string>());

        LevelValidationResult validation = LevelLayoutValidator.Validate(CreateLayoutSummary());
        if (!validation.IsValid)
        {
            throw new ArgumentException(
                "Stage blueprint fails layout validation: " + string.Join(",", validation.ErrorCodes));
        }
    }

    public string Id { get; }
    public string DisplayName { get; }
    public StageKind Kind { get; }
    public int RouteTileCount { get; }
    public int TraversalSetPieceCount { get; }
    public bool HasRewardBranch { get; }
    public bool HasFragmentBranch { get; }
    public bool BranchesReconnect { get; }
    public float EstimatedFirstClearMinutes { get; }
    public int Difficulty { get; }
    public int GenerationSeed { get; }
    public IReadOnlyList<string> CheckpointIds { get { return checkpointIds; } }
    public IReadOnlyList<string> EncounterIds { get { return encounterIds; } }
    public IReadOnlyList<string> FragmentIds { get { return fragmentIds; } }

    public LevelLayoutSummary CreateLayoutSummary()
    {
        return new LevelLayoutSummary(
            Kind,
            RouteTileCount,
            checkpointIds.Count,
            encounterIds.Count,
            TraversalSetPieceCount,
            HasRewardBranch,
            HasFragmentBranch,
            BranchesReconnect,
            false,
            true);
    }

    private static List<string> CreateIds(string stageId, string kind, int count)
    {
        var ids = new List<string>(count);
        for (int index = 0; index < count; index++)
        {
            ids.Add(stageId + "-" + kind + "-" + index);
        }

        return ids;
    }

    private static void ValidateIdentifier(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A non-empty value is required.", parameterName);
        }
    }
}
}
