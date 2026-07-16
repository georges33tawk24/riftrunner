using System.Collections.Generic;
using System.Linq;
using RiftRunner.Campaign;
using RiftRunner.Stage;

public static class CampaignBlueprintTests
{
    [CoreTest("campaign defines five substantial normal stages and one boss stage")]
    public static void CampaignDefinesSixValidatedStages()
    {
        IReadOnlyList<StageBlueprint> stages = CampaignBlueprints.All;
        AssertEx.Equal(6, stages.Count, "Expected the complete first-release campaign.");

        var ids = new HashSet<string>();
        for (int index = 0; index < stages.Count; index++)
        {
            StageBlueprint stage = stages[index];
            AssertEx.True(ids.Add(stage.Id), "Expected unique stable stage ids.");
            LevelValidationResult validation = LevelLayoutValidator.Validate(stage.CreateLayoutSummary());
            AssertEx.True(validation.IsValid, "Expected every campaign blueprint to pass layout validation.");
            AssertEx.True(stage.EstimatedFirstClearMinutes >= 6f, "Expected no short first-clear stage.");

            if (index < 5)
            {
                AssertEx.Equal(StageKind.Normal, stage.Kind, "Expected the first five stages to be normal maps.");
                AssertEx.True(stage.RouteTileCount >= 220 && stage.RouteTileCount <= 320,
                    "Expected normal route length inside the authored production range.");
                AssertEx.True(stage.CheckpointIds.Count >= 3, "Expected at least three checkpoints.");
                AssertEx.True(stage.EncounterIds.Count >= 4 && stage.EncounterIds.Count <= 6,
                    "Expected four to six normal-stage encounters.");
            }
        }

        AssertEx.Equal(StageKind.Boss, stages[5].Kind, "Expected Core Citadel to be the boss stage.");
        AssertEx.True(stages[5].EstimatedFirstClearMinutes >= 8f,
            "Expected the boss stage to target a substantial first clear.");
    }

    [CoreTest("campaign difficulty and route scale increase toward the foundry")]
    public static void CampaignDifficultyScalesAcrossNormalStages()
    {
        IReadOnlyList<StageBlueprint> stages = CampaignBlueprints.All;
        for (int index = 1; index < 5; index++)
        {
            AssertEx.True(stages[index].RouteTileCount > stages[index - 1].RouteTileCount,
                "Expected each normal route to grow across the campaign.");
            AssertEx.True(stages[index].Difficulty >= stages[index - 1].Difficulty,
                "Expected non-decreasing authored difficulty.");
        }
    }

    [CoreTest("campaign layout planner is deterministic and materializes authored counts")]
    public static void CampaignLayoutPlannerMaterializesBlueprints()
    {
        for (int stageIndex = 0; stageIndex < CampaignBlueprints.All.Count; stageIndex++)
        {
            StageBlueprint blueprint = CampaignBlueprints.All[stageIndex];
            StageLayoutPlan first = CampaignLayoutPlanner.Create(blueprint);
            StageLayoutPlan second = CampaignLayoutPlanner.Create(blueprint);

            AssertEx.Equal(first.Fingerprint, second.Fingerprint,
                "Expected stable scene geometry for the authored generation seed.");
            AssertEx.Equal(blueprint.CheckpointIds.Count, first.Checkpoints.Count,
                "Expected every authored checkpoint to have a scene anchor.");
            AssertEx.Equal(blueprint.EncounterIds.Count, first.Encounters.Count,
                "Expected every authored encounter to have a scene anchor.");
            AssertEx.Equal(blueprint.TraversalSetPieceCount, first.TraversalSetPieces.Count,
                "Expected every traversal set piece to be materialized.");
            AssertEx.True(first.Platforms.Sum(platform => platform.Width) >= blueprint.RouteTileCount,
                "Expected the generated solid route to meet the blueprint length.");
            AssertEx.True(first.ExitX > first.PlayerStartX + blueprint.RouteTileCount,
                "Expected gaps to extend world distance beyond the solid route length.");
        }
    }

    [CoreTest("normal layouts contain separated encounters and two reconnecting branches")]
    public static void NormalCampaignLayoutsHavePacingAndBranches()
    {
        for (int stageIndex = 0; stageIndex < 5; stageIndex++)
        {
            StageLayoutPlan plan = CampaignLayoutPlanner.Create(CampaignBlueprints.All[stageIndex]);
            for (int encounterIndex = 1; encounterIndex < plan.Encounters.Count; encounterIndex++)
            {
                float spacing = plan.Encounters[encounterIndex].X - plan.Encounters[encounterIndex - 1].X;
                AssertEx.True(spacing >= 24f, "Expected encounters to have traversal breathing room.");
            }

            AssertEx.Equal(2, plan.Branches.Count,
                "Expected reward and fragment branches in every normal stage.");
            AssertEx.True(plan.Branches[0].RejoinX > plan.Branches[0].StartX,
                "Expected the reward branch to reconnect after its entrance.");
            AssertEx.True(plan.Branches[1].RejoinX > plan.Branches[1].StartX,
                "Expected the fragment branch to reconnect after its entrance.");
            AssertEx.True(plan.Branches[1].StartX > plan.Branches[0].RejoinX,
                "Expected branches to be distinct authored beats instead of overlapping shortcuts.");
        }
    }
}
