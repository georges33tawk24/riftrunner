public readonly struct PlayerCommand
{
    public PlayerCommand(
        float move,
        bool jumpPressed,
        bool jumpHeld,
        bool fireHeld,
        bool dashPressed)
    {
        Move = move;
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
