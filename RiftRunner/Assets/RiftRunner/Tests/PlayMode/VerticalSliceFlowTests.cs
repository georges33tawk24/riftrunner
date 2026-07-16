using System.Collections;
using NUnit.Framework;
using RiftRunner.Combat;
using RiftRunner.Input;
using RiftRunner.Stage;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RiftRunner.Tests.PlayMode
{
public sealed class VerticalSliceFlowTests
{
    [UnityTest]
    public IEnumerator GeneratedSliceSupportsInputCheckpointEncounterAndVictory()
    {
        SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
        yield return null;

        GameObject player = GameObject.Find("Player");
        GameObject stageObject = GameObject.Find("Stage Controller");
        GameObject alienObject = GameObject.Find("Alien Encounter");
        GameObject gateObject = GameObject.Find("Encounter Barrier");
        Assert.That(player, Is.Not.Null);
        Assert.That(stageObject, Is.Not.Null);
        Assert.That(alienObject, Is.Not.Null);
        Assert.That(gateObject, Is.Not.Null);

        PlayerInputRouter input = player.GetComponent<PlayerInputRouter>();
        input.SetTouchRightHeld(true);
        input.SetTouchJumpHeld(true);
        input.PressTouchDash();
        input.PollKeyboard();
        PlayerCommand command = input.ConsumeCommand();
        Assert.That(command.Move, Is.EqualTo(1f));
        Assert.That(command.JumpPressed, Is.True);
        Assert.That(command.DashPressed, Is.True);

        StageController stage = stageObject.GetComponent<StageController>();
        Assert.That(stage.ActivateCheckpoint("checkpoint-1"), Is.True);
        player.transform.position = new Vector3(70f, -10f, 0f);
        stage.RequestRespawn();
        Assert.That(player.transform.position.x, Is.EqualTo(27f).Within(0.01f));
        Assert.That(stage.CanExit, Is.False);

        DamageableBehaviour alienHealth = alienObject.GetComponent<DamageableBehaviour>();
        alienHealth.ApplyDamage(new DamageInfo(1000f, DamageKind.Energy));
        yield return null;
        Assert.That(gateObject.GetComponent<EncounterGate2D>().IsLocked, Is.False);
        Assert.That(stage.CanExit, Is.True);

        int victories = 0;
        stage.Victory += delegate { victories++; };
        Assert.That(stage.TryExit(), Is.True);
        Assert.That(stage.TryExit(), Is.False);
        Assert.That(victories, Is.EqualTo(1));
    }
}
}
