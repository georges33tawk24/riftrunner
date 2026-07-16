using System;
using NUnit.Framework;
using RiftRunner.Input;
using RiftRunner.Movement;
using RiftRunner.Presentation;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
public sealed class MovementAdapterContractTests
{
    private static PlayerCommand NoCommand
    {
        get { return new PlayerCommand(0f, false, false, false, false); }
    }

    [Test]
    public void BufferedJumpFiresWhenGroundIsReachedInsideWindow()
    {
        PlayerMotionModel model = new PlayerMotionModel(PlayerMotorSettings.Default);
        PlayerCommand pressed = new PlayerCommand(0f, true, true, false, false);

        PlayerMotionFrame airborne = model.Tick(
            pressed, false, 0, new Vector2(0f, -2f), 0.02f);
        Assert.That(airborne.Jumped, Is.False);

        PlayerMotionFrame landed = model.Tick(
            NoCommand, true, 0, airborne.Velocity, 0.08f);
        Assert.That(landed.Jumped, Is.True);
        Assert.That(landed.Velocity.y, Is.EqualTo(PlayerMotorSettings.Default.JumpSpeed));
        Assert.That(landed.MotionState, Is.EqualTo("JumpRise"));
    }

    [Test]
    public void CoyoteJumpAndFrameLatchedPressTriggerOnlyOneJump()
    {
        PlayerMotionModel model = new PlayerMotionModel(PlayerMotorSettings.Default);
        model.Tick(NoCommand, true, 0, Vector2.zero, 0.02f);
        PlayerCommand pressed = new PlayerCommand(0f, true, true, false, false);

        PlayerMotionFrame coyoteJump = model.Tick(
            pressed, false, 0, new Vector2(0f, -1f), 0.06f);
        PlayerMotionFrame repeatedFrame = model.Tick(
            pressed, true, 0, coyoteJump.Velocity, 0.02f);

        Assert.That(coyoteJump.Jumped, Is.True);
        Assert.That(repeatedFrame.Jumped, Is.False);
    }

    [Test]
    public void DashCannotRestartBeforeReviewedCooldown()
    {
        PlayerMotionModel model = new PlayerMotionModel(PlayerMotorSettings.Default);
        PlayerCommand dash = new PlayerCommand(1f, false, false, false, true);

        PlayerMotionFrame started = model.Tick(dash, true, 0, Vector2.zero, 0.02f);
        Assert.That(started.IsDashing, Is.True);
        Assert.That(started.Velocity.x, Is.EqualTo(PlayerMotorSettings.Default.DashSpeed));

        model.Tick(NoCommand, false, 0, started.Velocity, 0.14f);
        PlayerMotionFrame rejected = model.Tick(dash, false, 0, Vector2.zero, 0.30f);
        Assert.That(rejected.IsDashing, Is.False);

        model.Tick(NoCommand, false, 0, rejected.Velocity, 0.12f);
        PlayerMotionFrame restarted = model.Tick(dash, false, 0, Vector2.zero, 0.02f);
        Assert.That(restarted.IsDashing, Is.True);
    }

    [Test]
    public void VariableJumpWallSlideAndFallSpeedRemainBounded()
    {
        PlayerMotionModel model = new PlayerMotionModel(PlayerMotorSettings.Default);

        PlayerMotionFrame held = model.Tick(
            new PlayerCommand(0f, false, true, false, false),
            false,
            0,
            new Vector2(0f, 10f),
            0.02f);
        PlayerMotionFrame cut = model.Tick(
            NoCommand,
            false,
            0,
            held.Velocity,
            0.02f);
        Assert.That(cut.Velocity.y, Is.EqualTo(5f));

        PlayerMotionFrame wallSlide = model.Tick(
            NoCommand,
            false,
            1,
            new Vector2(0f, -30f),
            0.02f);
        Assert.That(wallSlide.Velocity.y, Is.EqualTo(-PlayerMotorSettings.Default.WallSlideSpeed));
        Assert.That(wallSlide.MotionState, Is.EqualTo("WallSlide"));

        PlayerMotionFrame fall = model.Tick(
            NoCommand,
            false,
            0,
            new Vector2(0f, -30f),
            0.02f);
        Assert.That(fall.Velocity.y, Is.EqualTo(-PlayerMotorSettings.Default.MaxFallSpeed));
    }

    [Test]
    public void AdaptersRejectMissingOrInvalidConfiguration()
    {
        GameObject player = new GameObject("Movement Contract Player");
        GameObject cameraObject = new GameObject("Movement Contract Camera");
        try
        {
            Rigidbody2D body = player.AddComponent<Rigidbody2D>();
            BoxCollider2D collider = player.AddComponent<BoxCollider2D>();
            PlayerGroundProbe2D probe = player.AddComponent<PlayerGroundProbe2D>();
            PlayerMotor2D motor = player.AddComponent<PlayerMotor2D>();
            CameraFollow2D follow = cameraObject.AddComponent<CameraFollow2D>();

            Assert.Throws<ArgumentNullException>(
                () => probe.Configure(null, 1, 0.12f, 0.1f));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => probe.Configure(collider, 1, 0f, 0.1f));
            Assert.Throws<ArgumentNullException>(
                () => motor.Configure(body, probe, null));
            Assert.Throws<ArgumentOutOfRangeException>(
                () => follow.Configure(player.transform, Vector2.zero, 0f,
                    new Vector2(-1f, -1f), new Vector2(1f, 1f)));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(player);
            UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }

    [Test]
    public void CameraLookAheadIsClampedToAuthoredBounds()
    {
        GameObject cameraObject = new GameObject("Camera Contract");
        GameObject targetObject = new GameObject("Camera Target");
        try
        {
            CameraFollow2D follow = cameraObject.AddComponent<CameraFollow2D>();
            follow.Configure(
                targetObject.transform,
                new Vector2(3f, 1f),
                0.15f,
                new Vector2(-5f, -2f),
                new Vector2(5f, 2f));

            Vector3 desired = follow.CalculateDesiredPosition(new Vector3(4f, 3f, 0f), 1f);
            Assert.That(desired.x, Is.EqualTo(5f));
            Assert.That(desired.y, Is.EqualTo(2f));
            Assert.That(desired.z, Is.EqualTo(cameraObject.transform.position.z));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(cameraObject);
            UnityEngine.Object.DestroyImmediate(targetObject);
        }
    }
}
}
