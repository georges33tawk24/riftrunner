using System;

namespace RiftRunner.Stage
{
public enum StageKind
{
    Normal,
    Boss
}

public sealed class LevelLayoutSummary
{
    public StageKind StageKind { get; private set; }
    public int RouteTileCount { get; private set; }
    public int CheckpointCount { get; private set; }
    public int EncounterCount { get; private set; }
    public int TraversalSetPieceCount { get; private set; }
    public bool HasRewardBranch { get; private set; }
    public bool HasFragmentBranch { get; private set; }
    public bool BranchesReconnect { get; private set; }
    public bool HasShortcut { get; private set; }
    public bool HasExit { get; private set; }

    public LevelLayoutSummary(
        StageKind stageKind,
        int routeTileCount,
        int checkpointCount,
        int encounterCount,
        int traversalSetPieceCount,
        bool hasRewardBranch,
        bool hasFragmentBranch,
        bool branchesReconnect,
        bool hasShortcut,
        bool hasExit)
    {
        if (!Enum.IsDefined(typeof(StageKind), stageKind))
        {
            throw new ArgumentOutOfRangeException(nameof(stageKind));
        }

        ValidateNonNegative(routeTileCount, nameof(routeTileCount));
        ValidateNonNegative(checkpointCount, nameof(checkpointCount));
        ValidateNonNegative(encounterCount, nameof(encounterCount));
        ValidateNonNegative(traversalSetPieceCount, nameof(traversalSetPieceCount));

        StageKind = stageKind;
        RouteTileCount = routeTileCount;
        CheckpointCount = checkpointCount;
        EncounterCount = encounterCount;
        TraversalSetPieceCount = traversalSetPieceCount;
        HasRewardBranch = hasRewardBranch;
        HasFragmentBranch = hasFragmentBranch;
        BranchesReconnect = branchesReconnect;
        HasShortcut = hasShortcut;
        HasExit = hasExit;
    }

    private static void ValidateNonNegative(int value, string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
