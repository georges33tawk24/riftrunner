using UnityEngine;

namespace RiftRunner.Input
{
public interface IPlayerInputSource
{
    PlayerCommand ConsumeCommand();
}

public interface IKeyboardInputSource
{
    bool IsHeld(KeyCode key);

    bool WasPressedThisFrame(KeyCode key);
}
}
