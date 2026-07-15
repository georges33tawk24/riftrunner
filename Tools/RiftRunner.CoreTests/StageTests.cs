using System;
using System.Collections.Generic;
using RiftRunner.Stage;

public static class StageTests
{
    [CoreTest("normal level layout accepts all required substantial content")]
    public static void NormalLevelLayoutAcceptsRequiredContent()
    {
        LevelValidationResult result = LevelLayoutValidator.Validate(CreateValidNormalLevel());

        AssertEx.True(result.IsValid, "Expected a complete normal level layout to pass validation.");
        AssertEx.Equal(0, result.ErrorCodes.Count, "Expected a valid layout to have no error codes.");
    }

    [CoreTest("normal level layout reports each stable requirement code")]
    public static void NormalLevelLayoutReportsEachStableRequirementCode()
    {
        LevelLayoutSummary layout = new LevelLayoutSummary(
            StageKind.Normal,
            219,
            2,
            3,
            1,
            false,
            false,
            false,
            true,
            false);

        LevelValidationResult result = LevelLayoutValidator.Validate(layout);

        AssertEx.False(result.IsValid, "Expected a layout below every normal-stage floor to fail validation.");
        AssertEx.Equal(9, result.ErrorCodes.Count, "Expected one stable code for each failed layout rule.");
        AssertEx.True(result.HasError("route_too_short"), "Expected the route length error code.");
        AssertEx.True(result.HasError("checkpoint_count"), "Expected the checkpoint count error code.");
        AssertEx.True(result.HasError("encounter_count"), "Expected the encounter count error code.");
        AssertEx.True(result.HasError("traversal_count"), "Expected the traversal count error code.");
        AssertEx.True(result.HasError("reward_branch_missing"), "Expected the reward branch error code.");
        AssertEx.True(result.HasError("fragment_branch_missing"), "Expected the fragment branch error code.");
        AssertEx.True(result.HasError("branch_does_not_reconnect"), "Expected the branch reconnection error code.");
        AssertEx.True(result.HasError("shortcut_detected"), "Expected the shortcut error code.");
        AssertEx.True(result.HasError("exit_missing"), "Expected the exit error code.");
    }

    [CoreTest("boss level layout waives normal content floors but keeps universal exit rules")]
    public static void BossLevelLayoutWaivesNormalContentFloorsButKeepsUniversalExitRules()
    {
        LevelLayoutSummary bossLayout = new LevelLayoutSummary(
            StageKind.Boss,
            1,
            0,
            0,
            0,
            false,
            false,
            false,
            true,
            false);

        LevelValidationResult result = LevelLayoutValidator.Validate(bossLayout);

        AssertEx.False(result.IsValid, "Expected a boss stage without an exit to fail validation.");
        AssertEx.Equal(2, result.ErrorCodes.Count, "Expected boss-stage validation to retain only universal rules.");
        AssertEx.True(result.HasError("shortcut_detected"), "Expected boss stages to reject shortcuts.");
        AssertEx.True(result.HasError("exit_missing"), "Expected boss stages to require an exit.");
        AssertEx.False(result.HasError("route_too_short"), "Expected boss stages to waive the normal route minimum.");
        AssertEx.False(result.HasError("checkpoint_count"), "Expected boss stages to waive the normal checkpoint minimum.");
        AssertEx.False(result.HasError("encounter_count"), "Expected boss stages to waive the normal encounter minimum.");
        AssertEx.False(result.HasError("traversal_count"), "Expected boss stages to waive the normal traversal minimum.");
        AssertEx.False(result.HasError("reward_branch_missing"), "Expected boss stages to waive the reward branch requirement.");
        AssertEx.False(result.HasError("fragment_branch_missing"), "Expected boss stages to waive the fragment branch requirement.");
        AssertEx.False(result.HasError("branch_does_not_reconnect"), "Expected boss stages to waive branch reconnection requirements.");
    }

    [CoreTest("boss level layout accepts its focused encounter structure")]
    public static void BossLevelLayoutAcceptsFocusedEncounterStructure()
    {
        LevelLayoutSummary bossLayout = new LevelLayoutSummary(
            StageKind.Boss,
            1,
            1,
            2,
            0,
            false,
            false,
            false,
            false,
            true);

        LevelValidationResult result = LevelLayoutValidator.Validate(bossLayout);

        AssertEx.True(result.IsValid, "Expected a boss stage with its checkpoint, encounters, and exit to pass validation.");
        AssertEx.Equal(0, result.ErrorCodes.Count, "Expected a valid boss stage to have no error codes.");
    }

    [CoreTest("stage progress blocks exits until every configured encounter is completed")]
    public static void StageProgressBlocksExitUntilEveryConfiguredEncounterIsCompleted()
    {
        StageProgressModel progress = CreateProgress();

        AssertEx.False(progress.CanExit, "Expected exits to remain blocked before encounters are complete.");
        AssertEx.False(progress.TryExit(), "Expected a blocked exit attempt to return false.");

        progress.CompleteEncounter("encounter-a");
        AssertEx.False(progress.CanExit, "Expected exits to remain blocked while an encounter remains.");

        progress.CompleteEncounter("encounter-b");
        AssertEx.True(progress.CanExit, "Expected exits to open after every encounter is complete.");
        AssertEx.True(progress.TryExit(), "Expected an open exit attempt to succeed.");
        AssertEx.True(progress.IsVictory, "Expected a successful exit to mark the stage victorious.");
    }

    [CoreTest("stage progress respawns at the latest authored checkpoint")]
    public static void StageProgressRespawnsAtLatestAuthoredCheckpoint()
    {
        StageProgressModel progress = CreateProgress();

        AssertEx.Equal("start", progress.RespawnCheckpointId, "Expected the initial checkpoint to be the respawn point.");
        progress.ReachCheckpoint("checkpoint-one");
        AssertEx.Equal("checkpoint-one", progress.RespawnCheckpointId, "Expected the first reached checkpoint to become the respawn point.");
        progress.ReachCheckpoint("checkpoint-two");
        AssertEx.Equal("checkpoint-two", progress.RespawnCheckpointId, "Expected the latest checkpoint to become the respawn point.");
    }

    [CoreTest("stage progress validates checkpoint encounter and fragment identifiers")]
    public static void StageProgressValidatesCheckpointEncounterAndFragmentIdentifiers()
    {
        StageProgressModel progress = CreateProgress();

        AssertEx.Throws<ArgumentException>(
            () => progress.ReachCheckpoint("checkpoint-two"),
            "Expected checkpoints reached out of authored order to be rejected.");
        AssertEx.Throws<ArgumentException>(
            () => progress.ReachCheckpoint("unknown"),
            "Expected unknown checkpoint identifiers to be rejected.");
        AssertEx.Throws<ArgumentException>(
            () => progress.CompleteEncounter("unknown"),
            "Expected unknown encounter identifiers to be rejected.");
        AssertEx.Throws<ArgumentException>(
            () => progress.CollectFragment("unknown"),
            "Expected unknown fragment identifiers to be rejected.");

        progress.ReachCheckpoint("checkpoint-one");
        progress.CollectFragment("fragment-a");
        AssertEx.True(progress.HasCollectedFragment("fragment-a"), "Expected a configured fragment collection to be tracked.");
        AssertEx.Equal(1, progress.CollectedFragmentCount, "Expected fragments to be counted only once.");
        progress.CollectFragment("fragment-a");
        AssertEx.Equal(1, progress.CollectedFragmentCount, "Expected repeated fragment collection to be idempotent.");
    }

    [CoreTest("stage progress validates public construction and terminal transitions")]
    public static void StageProgressValidatesPublicConstructionAndTerminalTransitions()
    {
        AssertEx.Throws<ArgumentNullException>(
            () => new StageProgressModel(null, new[] { "encounter" }, new[] { "fragment" }),
            "Expected checkpoint identifiers to be required.");
        AssertEx.Throws<ArgumentException>(
            () => new StageProgressModel(new[] { "start", "start" }, new[] { "encounter" }, new[] { "fragment" }),
            "Expected duplicate checkpoint identifiers to be rejected.");
        AssertEx.Throws<ArgumentException>(
            () => new StageProgressModel(new[] { "start" }, new[] { "encounter", "encounter" }, new[] { "fragment" }),
            "Expected duplicate encounter identifiers to be rejected.");
        AssertEx.Throws<ArgumentException>(
            () => new StageProgressModel(new[] { "start" }, new[] { "encounter" }, new[] { "fragment", "fragment" }),
            "Expected duplicate fragment identifiers to be rejected.");

        StageProgressModel progress = CreateProgress();
        progress.MarkDefeated();

        AssertEx.True(progress.IsDefeated, "Expected defeat to be tracked.");
        AssertEx.False(progress.CanExit, "Expected defeat to prevent exit after defeat.");
        AssertEx.False(progress.TryExit(), "Expected exit attempts after defeat to fail.");
        AssertEx.Throws<InvalidOperationException>(
            () => progress.MarkVictory(),
            "Expected victory after defeat to be rejected.");
    }

    private static LevelLayoutSummary CreateValidNormalLevel()
    {
        return new LevelLayoutSummary(
            StageKind.Normal,
            220,
            3,
            4,
            2,
            true,
            true,
            true,
            false,
            true);
    }

    private static StageProgressModel CreateProgress()
    {
        return new StageProgressModel(
            new List<string> { "start", "checkpoint-one", "checkpoint-two" },
            new List<string> { "encounter-a", "encounter-b" },
            new List<string> { "fragment-a" });
    }
}
