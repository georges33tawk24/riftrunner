using System.Collections.Generic;
using System.Collections.ObjectModel;
using RiftRunner.Stage;

namespace RiftRunner.Campaign
{
public static class CampaignBlueprints
{
    private static readonly ReadOnlyCollection<StageBlueprint> stages =
        new ReadOnlyCollection<StageBlueprint>(new List<StageBlueprint>
        {
            new StageBlueprint(
                "breach-alley", "Breach Alley", StageKind.Normal,
                228, 3, 4, 2, true, true, true, 6.5f, 1, 1103),
            new StageBlueprint(
                "neon-bazaar", "Neon Bazaar", StageKind.Normal,
                244, 3, 5, 3, true, true, true, 7.5f, 2, 2207),
            new StageBlueprint(
                "transit-spine", "Transit Spine", StageKind.Normal,
                260, 3, 5, 3, true, true, true, 8.2f, 3, 3313),
            new StageBlueprint(
                "flooded-undercity", "Flooded Undercity", StageKind.Normal,
                278, 4, 5, 4, true, true, true, 9f, 4, 4421),
            new StageBlueprint(
                "rift-foundry", "Rift Foundry", StageKind.Normal,
                304, 4, 6, 4, true, true, true, 10f, 5, 5531),
            new StageBlueprint(
                "core-citadel", "Core Citadel", StageKind.Boss,
                176, 2, 1, 2, false, false, false, 10f, 6, 6653)
        });

    public static IReadOnlyList<StageBlueprint> All
    {
        get { return stages; }
    }
}
}
