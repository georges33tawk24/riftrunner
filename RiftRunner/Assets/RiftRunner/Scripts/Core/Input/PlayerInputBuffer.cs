using System;

namespace RiftRunner.Input
{
public sealed class PlayerInputBuffer
{
    private float move;
    private bool jumpPressed;
    private bool jumpHeld;
    private bool fireHeld;
    private bool dashPressed;

    public void SetMove(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        move = Math.Clamp(value, -1f, 1f);
    }

    public void SetJumpHeld(bool value)
    {
        jumpHeld = value;
    }

    public void SetFireHeld(bool value)
    {
        fireHeld = value;
    }

    public void PressJump()
    {
        jumpPressed = true;
    }

    public void PressDash()
    {
        dashPressed = true;
    }

    public PlayerCommand Consume()
    {
        PlayerCommand command = new PlayerCommand(
            move,
            jumpPressed,
            jumpHeld,
            fireHeld,
            dashPressed);

        jumpPressed = false;
        dashPressed = false;
        return command;
    }
}
}
