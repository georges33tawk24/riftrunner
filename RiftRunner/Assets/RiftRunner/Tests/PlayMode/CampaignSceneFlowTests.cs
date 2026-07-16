using System.Collections;
using NUnit.Framework;
using RiftRunner.Campaign;
using RiftRunner.Combat;
using RiftRunner.Enemies;
using RiftRunner.Stage;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RiftRunner.Tests.PlayMode
{
public sealed class CampaignSceneFlowTests
{
    [UnityTest]
    public IEnumerator EveryGeneratedCampaignSceneHasItsRequiredRuntimeFlow()
    {
        for (int index = 0; index < CampaignBlueprints.All.Count; index++)
        {
            string sceneName = (index + 1).ToString("00") + "_" +
                CampaignBlueprints.All[index].DisplayName.Replace(" ", string.Empty);
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
            yield return null;

            Assert.That(Object.FindObjectOfType<StageController>(), Is.Not.Null, sceneName);
            Assert.That(GameObject.Find("Player"), Is.Not.Null, sceneName);
            Assert.That(GameObject.Find("Stage Exit"), Is.Not.Null, sceneName);
            Assert.That(Object.FindObjectsOfType<Checkpoint2D>().Length,
                Is.EqualTo(CampaignBlueprints.All[index].CheckpointIds.Count), sceneName);
            Assert.That(Object.FindObjectsOfType<EncounterGate2D>().Length,
                Is.EqualTo(CampaignBlueprints.All[index].EncounterIds.Count), sceneName);
        }
    }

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

    [UnityTest]
    public IEnumerator CoreCitadelUsesTheRealBossAndUnlocksOnDeath()
    {
        SceneManager.LoadScene("06_CoreCitadel", LoadSceneMode.Single);
        yield return null;

        BossController2D boss = Object.FindObjectOfType<BossController2D>();
        EncounterGate2D gate = Object.FindObjectOfType<EncounterGate2D>();
        StageController stage = Object.FindObjectOfType<StageController>();
        Assert.That(boss, Is.Not.Null);
        Assert.That(gate, Is.Not.Null);
        Assert.That(stage, Is.Not.Null);
        Assert.That(stage.CanExit, Is.False);

        DamageableBehaviour health = boss.GetComponent<DamageableBehaviour>();
        Assert.That(health.ApplyDamage(new DamageInfo(1000f, DamageKind.Energy)), Is.True);
        yield return null;

        Assert.That(health.IsAlive, Is.False);
        Assert.That(gate.IsLocked, Is.False);
        Assert.That(stage.CanExit, Is.True);
    }
}
}
