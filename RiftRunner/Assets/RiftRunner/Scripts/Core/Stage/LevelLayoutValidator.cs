using System;
using System.Collections.Generic;

namespace RiftRunner.Stage
{
public static class LevelLayoutValidator
{
    public const int MinimumNormalRouteTileCount = 220;
    public const int MinimumNormalCheckpointCount = 3;
    public const int MinimumNormalEncounterCount = 4;
    public const int MinimumNormalTraversalSetPieceCount = 2;

    public static LevelValidationResult Validate(LevelLayoutSummary summary)
    {
        if (summary == null)
        {
            throw new ArgumentNullException(nameof(summary));
        }

        var errorCodes = new List<string>();
        if (summary.StageKind == StageKind.Normal)
        {
            AddNormalStageErrors(summary, errorCodes);
        }

        if (summary.HasShortcut)
        {
            errorCodes.Add("shortcut_detected");
        }

        if (!summary.HasExit)
        {
            errorCodes.Add("exit_missing");
        }

        return new LevelValidationResult(errorCodes);
    }

    private static void AddNormalStageErrors(LevelLayoutSummary summary, List<string> errorCodes)
    {
        if (summary.RouteTileCount < MinimumNormalRouteTileCount)
        {
            errorCodes.Add("route_too_short");
        }

        if (summary.CheckpointCount < MinimumNormalCheckpointCount)
        {
            errorCodes.Add("checkpoint_count");
        }

        if (summary.EncounterCount < MinimumNormalEncounterCount)
        {
            errorCodes.Add("encounter_count");
        }

        if (summary.TraversalSetPieceCount < MinimumNormalTraversalSetPieceCount)
        {
            errorCodes.Add("traversal_count");
        }

        if (!summary.HasRewardBranch)
        {
            errorCodes.Add("reward_branch_missing");
        }

        if (!summary.HasFragmentBranch)
        {
            errorCodes.Add("fragment_branch_missing");
        }

        if (!summary.BranchesReconnect)
        {
            errorCodes.Add("branch_does_not_reconnect");
        }
    }
}
}
