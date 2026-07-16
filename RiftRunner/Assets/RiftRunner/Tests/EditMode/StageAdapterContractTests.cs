using NUnit.Framework;
using RiftRunner.Combat;
using RiftRunner.Stage;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
public sealed class StageAdapterContractTests
{
    [Test]
    public void CheckpointEncounterRespawnAndExitUseReviewedStageProgress()
    {
        GameObject stageObject = new GameObject("Stage");
        GameObject playerObject = new GameObject("Player");
        GameObject firstObject = new GameObject("Checkpoint 0");
        GameObject secondObject = new GameObject("Checkpoint 1");
        GameObject enemyObject = new GameObject("Encounter Enemy");
        GameObject gateObject = new GameObject("Encounter Gate");
        try
        {
            Rigidbody2D playerBody = playerObject.AddComponent<Rigidbody2D>();
            DamageableBehaviour playerHealth = playerObject.AddComponent<DamageableBehaviour>();
            playerHealth.Configure(10f, 0f);
            Checkpoint2D first = firstObject.AddComponent<Checkpoint2D>();
            Checkpoint2D second = secondObject.AddComponent<Checkpoint2D>();
            first.Configure("checkpoint-0", firstObject.transform);
            second.Configure("checkpoint-1", secondObject.transform);
            firstObject.transform.position = Vector3.zero;
            secondObject.transform.position = new Vector3(20f, 3f, 0f);

            DamageableBehaviour enemy = enemyObject.AddComponent<DamageableBehaviour>();
            enemy.Configure(5f, 0f);
            BoxCollider2D barrier = gateObject.AddComponent<BoxCollider2D>();
            EncounterGate2D gate = gateObject.AddComponent<EncounterGate2D>();
            gate.Configure("encounter-0", new[] { enemy }, new Collider2D[] { barrier });

            StageController stage = stageObject.AddComponent<StageController>();
            stage.Configure(
                playerObject.transform,
                playerBody,
                playerHealth,
                new[] { first, second },
                new[] { gate },
                new string[0]);

            Assert.That(stage.ActivateCheckpoint("checkpoint-1"), Is.True);
            playerObject.transform.position = new Vector3(100f, -10f, 0f);
            stage.RequestRespawn();
            Assert.That(playerObject.transform.position, Is.EqualTo(secondObject.transform.position));
            Assert.That(stage.CanExit, Is.False);

            enemy.ApplyDamage(new DamageInfo(5f, DamageKind.Kinetic));
            Assert.That(gate.IsLocked, Is.False);
            Assert.That(barrier.enabled, Is.False);
            Assert.That(stage.CanExit, Is.True);
            Assert.That(stage.TryExit(), Is.True);
            Assert.That(stage.TryExit(), Is.False);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(stageObject);
            UnityEngine.Object.DestroyImmediate(playerObject);
            UnityEngine.Object.DestroyImmediate(firstObject);
            UnityEngine.Object.DestroyImmediate(secondObject);
            UnityEngine.Object.DestroyImmediate(enemyObject);
            UnityEngine.Object.DestroyImmediate(gateObject);
        }
    }

    [Test]
    public void HazardDamagesThenRespawnsAtLatestCheckpoint()
    {
        GameObject stageObject = new GameObject("Hazard Stage");
        GameObject playerObject = new GameObject("Hazard Player");
        GameObject checkpointObject = new GameObject("Hazard Checkpoint");
        GameObject hazardObject = new GameObject("Hazard");
        try
        {
            Rigidbody2D body = playerObject.AddComponent<Rigidbody2D>();
            DamageableBehaviour health = playerObject.AddComponent<DamageableBehaviour>();
            health.Configure(10f, 0f);
            Checkpoint2D checkpoint = checkpointObject.AddComponent<Checkpoint2D>();
            checkpoint.Configure("start", checkpointObject.transform);
            checkpointObject.transform.position = new Vector3(2f, 4f, 0f);
            StageController stage = stageObject.AddComponent<StageController>();
            stage.Configure(
                playerObject.transform,
                body,
                health,
                new[] { checkpoint },
                new EncounterGate2D[0],
                new string[0]);
            Hazard2D hazard = hazardObject.AddComponent<Hazard2D>();
            hazard.Configure(stage, 4f, DamageKind.Explosive);

            playerObject.transform.position = new Vector3(50f, -20f, 0f);
            Assert.That(hazard.TriggerPlayer(), Is.True);
            Assert.That(playerObject.transform.position, Is.EqualTo(checkpointObject.transform.position));
            Assert.That(health.CurrentHealth, Is.EqualTo(10f));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(stageObject);
            UnityEngine.Object.DestroyImmediate(playerObject);
            UnityEngine.Object.DestroyImmediate(checkpointObject);
            UnityEngine.Object.DestroyImmediate(hazardObject);
        }
    }
}
}
