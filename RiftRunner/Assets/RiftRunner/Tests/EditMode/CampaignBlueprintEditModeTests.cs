using NUnit.Framework;
using RiftRunner.Campaign;
using RiftRunner.Stage;

namespace RiftRunner.Tests.EditMode
{
public sealed class CampaignBlueprintEditModeTests
{
    [Test]
    public void EveryCampaignBlueprintAndGeneratedPlanIsValid()
    {
        Assert.That(CampaignBlueprints.All.Count, Is.EqualTo(6));
        for (int index = 0; index < CampaignBlueprints.All.Count; index++)
        {
            StageBlueprint blueprint = CampaignBlueprints.All[index];
            Assert.That(LevelLayoutValidator.Validate(blueprint.CreateLayoutSummary()).IsValid, Is.True);
            StageLayoutPlan plan = CampaignLayoutPlanner.Create(blueprint);
            Assert.That(plan.Checkpoints.Count, Is.EqualTo(blueprint.CheckpointIds.Count));
            Assert.That(plan.Encounters.Count, Is.EqualTo(blueprint.EncounterIds.Count));
        }
    }
}
}
