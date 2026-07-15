using System;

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
}
