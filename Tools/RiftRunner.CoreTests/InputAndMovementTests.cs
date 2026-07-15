using System;
using RiftRunner.Input;
using RiftRunner.Movement;

public static class InputAndMovementTests
{
    [CoreTest("input buffer clamps horizontal movement")]
    public static void InputBufferClampsHorizontalMovement()
    {
        PlayerInputBuffer input = new PlayerInputBuffer();

        input.SetMove(2f);
        AssertEx.Near(1f, input.Consume().Move, 0.0001f, "Expected movement to clamp to 1.");

        input.SetMove(-2f);
        AssertEx.Near(-1f, input.Consume().Move, 0.0001f, "Expected movement to clamp to -1.");
    }

    [CoreTest("input buffer rejects NaN movement")]
    public static void InputBufferRejectsNaNMovement()
    {
        PlayerInputBuffer input = new PlayerInputBuffer();

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => input.SetMove(float.NaN),
            "Expected input buffer to reject NaN movement.");
    }

    [CoreTest("input buffer rejects infinite movement")]
    public static void InputBufferRejectsInfiniteMovement()
    {
        PlayerInputBuffer input = new PlayerInputBuffer();

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => input.SetMove(float.PositiveInfinity),
            "Expected input buffer to reject positive infinite movement.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => input.SetMove(float.NegativeInfinity),
            "Expected input buffer to reject negative infinite movement.");
    }

    [CoreTest("input buffer consumes one-shot presses and retains held inputs")]
    public static void InputBufferConsumesOneShotPressesAndRetainsHeldInputs()
    {
        PlayerInputBuffer input = new PlayerInputBuffer();
        input.SetMove(0.5f);
        input.SetJumpHeld(true);
        input.SetFireHeld(true);
        input.PressJump();
        input.PressDash();

        PlayerCommand first = input.Consume();
        AssertEx.Near(0.5f, first.Move, 0.0001f, "Expected movement to be retained.");
        AssertEx.True(first.JumpPressed, "Expected jump press to be reported once.");
        AssertEx.True(first.DashPressed, "Expected dash press to be reported once.");
        AssertEx.True(first.JumpHeld, "Expected held jump to be reported.");
        AssertEx.True(first.FireHeld, "Expected held fire to be reported.");

        PlayerCommand second = input.Consume();
        AssertEx.False(second.JumpPressed, "Expected consumed jump press to clear.");
        AssertEx.False(second.DashPressed, "Expected consumed dash press to clear.");
        AssertEx.True(second.JumpHeld, "Expected held jump to remain true.");
        AssertEx.True(second.FireHeld, "Expected held fire to remain true.");
    }

    [CoreTest("player command clamps finite movement")]
    public static void PlayerCommandClampsFiniteMovement()
    {
        PlayerCommand positive = CreatePlayerCommand(2f);
        PlayerCommand negative = CreatePlayerCommand(-2f);

        AssertEx.Near(1f, positive.Move, 0.0001f, "Expected player command to clamp movement to 1.");
        AssertEx.Near(-1f, negative.Move, 0.0001f, "Expected player command to clamp movement to -1.");
    }

    [CoreTest("player command rejects non-finite movement")]
    public static void PlayerCommandRejectsNonFiniteMovement()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => CreatePlayerCommand(float.NaN),
            "Expected player command to reject NaN movement.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => CreatePlayerCommand(float.PositiveInfinity),
            "Expected player command to reject positive infinite movement.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => CreatePlayerCommand(float.NegativeInfinity),
            "Expected player command to reject negative infinite movement.");
    }

    [CoreTest("jump window consumes one buffered jump inside coyote time")]
    public static void JumpWindowConsumesOneBufferedJumpInsideCoyoteTime()
    {
        JumpWindow jumpWindow = new JumpWindow(0.12f, 0.12f);
        jumpWindow.NotifyGrounded();
        jumpWindow.BufferJump();
        jumpWindow.Tick(0.11f);

        AssertEx.True(jumpWindow.TryConsumeJump(), "Expected a buffered jump inside coyote time to succeed.");
        AssertEx.False(jumpWindow.TryConsumeJump(), "Expected a buffered jump to be consumed only once.");
    }

    [CoreTest("jump window expires coyote and buffered input after 0.12 seconds")]
    public static void JumpWindowExpiresCoyoteAndBufferedInputAfterWindow()
    {
        JumpWindow jumpWindow = new JumpWindow(0.12f, 0.12f);
        jumpWindow.NotifyGrounded();
        jumpWindow.BufferJump();
        jumpWindow.Tick(0.12f);

        AssertEx.False(jumpWindow.TryConsumeJump(), "Expected jump to fail after coyote and input-buffer windows expire.");
    }

    [CoreTest("jump window rejects nonpositive durations")]
    public static void JumpWindowRejectsNonpositiveDurations()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0f, 0.12f),
            "Expected jump window to reject zero coyote duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(-0.01f, 0.12f),
            "Expected jump window to reject negative coyote duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0.12f, 0f),
            "Expected jump window to reject zero input-buffer duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0.12f, -0.01f),
            "Expected jump window to reject negative input-buffer duration.");
    }

    [CoreTest("jump window rejects non-finite durations")]
    public static void JumpWindowRejectsNonFiniteDurations()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(float.NaN, 0.12f),
            "Expected jump window to reject NaN coyote duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(float.PositiveInfinity, 0.12f),
            "Expected jump window to reject positive infinite coyote duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(float.NegativeInfinity, 0.12f),
            "Expected jump window to reject negative infinite coyote duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0.12f, float.NaN),
            "Expected jump window to reject NaN input-buffer duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0.12f, float.PositiveInfinity),
            "Expected jump window to reject positive infinite input-buffer duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new JumpWindow(0.12f, float.NegativeInfinity),
            "Expected jump window to reject negative infinite input-buffer duration.");
    }

    [CoreTest("jump window rejects invalid tick delta")]
    public static void JumpWindowRejectsInvalidTickDelta()
    {
        JumpWindow jumpWindow = new JumpWindow(0.12f, 0.12f);

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => jumpWindow.Tick(float.NaN),
            "Expected jump window to reject NaN delta time.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => jumpWindow.Tick(float.PositiveInfinity),
            "Expected jump window to reject positive infinite delta time.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => jumpWindow.Tick(float.NegativeInfinity),
            "Expected jump window to reject negative infinite delta time.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => jumpWindow.Tick(-0.01f),
            "Expected jump window to reject negative delta time.");
    }

    [CoreTest("dash waits for its cooldown before restarting")]
    public static void DashWaitsForCooldownBeforeRestarting()
    {
        DashTimer dashTimer = new DashTimer(0.2f, 0.55f);

        AssertEx.True(dashTimer.CanDash, "Expected a new dash timer to allow dashing.");
        AssertEx.True(dashTimer.TryStart(), "Expected the first dash to start.");
        AssertEx.True(dashTimer.IsDashing, "Expected dash to remain active for its duration.");
        AssertEx.False(dashTimer.CanDash, "Expected dash cooldown to begin with the dash.");
        AssertEx.False(dashTimer.TryStart(), "Expected dash restart to fail during cooldown.");

        dashTimer.Tick(0.2f);
        AssertEx.False(dashTimer.IsDashing, "Expected dash to end after its duration.");
        dashTimer.Tick(0.34f);
        AssertEx.False(dashTimer.CanDash, "Expected dash to remain unavailable during cooldown.");
        dashTimer.Tick(0.02f);

        AssertEx.True(dashTimer.CanDash, "Expected dash to become available after cooldown.");
        AssertEx.True(dashTimer.TryStart(), "Expected dash to restart after cooldown.");
    }

    [CoreTest("dash cannot restart while a longer current dash remains active")]
    public static void DashCannotRestartWhileLongerCurrentDashRemainsActive()
    {
        DashTimer dashTimer = new DashTimer(0.55f, 0.2f);
        dashTimer.TryStart();

        dashTimer.Tick(0.2f);

        AssertEx.True(dashTimer.IsDashing, "Expected the original dash to remain active after its shorter cooldown expires.");
        AssertEx.False(dashTimer.CanDash, "Expected an active dash to remain unavailable even when cooldown is ready.");
        AssertEx.False(dashTimer.TryStart(), "Expected dash restart to fail while the current dash remains active.");
    }

    [CoreTest("dash timer rejects invalid durations")]
    public static void DashTimerRejectsInvalidDurations()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new DashTimer(0f, 0.55f),
            "Expected dash timer to reject a zero dash duration.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new DashTimer(0.2f, 0f),
            "Expected dash timer to reject a zero cooldown duration.");
    }

    private static PlayerCommand CreatePlayerCommand(float move)
    {
        return new PlayerCommand(
            move,
            jumpPressed: false,
            jumpHeld: false,
            fireHeld: false,
            dashPressed: false);
    }
}
