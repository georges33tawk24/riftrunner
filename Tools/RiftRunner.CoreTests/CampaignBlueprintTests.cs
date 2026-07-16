using System.Collections.Generic;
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
}
