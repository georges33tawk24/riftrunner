using System;

namespace RiftRunner.Input
{
public readonly struct PlayerCommand
{
    public PlayerCommand(
        float move,
        bool jumpPressed,
        bool jumpHeld,
        bool fireHeld,
        bool dashPressed)
    {
        if (float.IsNaN(move) || float.IsInfinity(move))
        {
            throw new ArgumentOutOfRangeException(nameof(move));
        }

        Move = Math.Clamp(move, -1f, 1f);
        JumpPressed = jumpPressed;
        JumpHeld = jumpHeld;
        FireHeld = fireHeld;
        DashPressed = dashPressed;
    }

    public float Move { get; }

    public bool JumpPressed { get; }

    public bool JumpHeld { get; }

    public bool FireHeld { get; }

    public bool DashPressed { get; }
}
}
