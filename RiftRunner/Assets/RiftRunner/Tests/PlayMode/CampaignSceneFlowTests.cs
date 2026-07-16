using System.Collections;
using NUnit.Framework;
using RiftRunner.Campaign;
using RiftRunner.Stage;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RiftRunner.Tests.PlayMode
{
public sealed class CampaignSceneFlowTests
{
    [UnityTest]
    public IEnumerator GeneratedBreachAlleyMaterializesTheValidatedPlan()
    {
        SceneManager.LoadScene("01_BreachAlley", LoadSceneMode.Single);
        yield return null;

        StageLayoutPlan plan = CampaignLayoutPlanner.Create(CampaignBlueprints.All[0]);
        StageController stage = Object.FindObjectOfType<StageController>();
        Checkpoint2D[] checkpoints = Object.FindObjectsOfType<Checkpoint2D>();
        EncounterGate2D[] encounters = Object.FindObjectsOfType<EncounterGate2D>();
        GameObject player = GameObject.Find("Player");
        GameObject exit = GameObject.Find("Stage Exit");

        Assert.That(stage, Is.Not.Null);
        Assert.That(player, Is.Not.Null);
        Assert.That(exit, Is.Not.Null);
        Assert.That(checkpoints.Length, Is.EqualTo(plan.Checkpoints.Count));
        Assert.That(encounters.Length, Is.EqualTo(plan.Encounters.Count));
        Assert.That(player.transform.position.x, Is.EqualTo(plan.PlayerStartX).Within(0.01f));
        Assert.That(exit.transform.position.x, Is.EqualTo(plan.ExitX).Within(0.01f));
        Assert.That(exit.transform.position.x - player.transform.position.x, Is.GreaterThan(220f));
    }
}
}
