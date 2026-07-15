using System;
using UnityEngine;

namespace RiftRunner.Input
{
public sealed class PlayerInputRouter : MonoBehaviour, IPlayerInputSource
{
    private readonly PlayerInputBuffer inputBuffer = new PlayerInputBuffer();
    private IKeyboardInputSource keyboard = LegacyKeyboardInputSource.Instance;
    private PlayerCommand currentCommand;

    private bool keyboardLeftHeld;
    private bool keyboardRightHeld;
    private bool keyboardJumpHeld;
    private bool keyboardFireHeld;
    private bool touchLeftHeld;
    private bool touchRightHeld;
    private bool touchJumpHeld;
    private bool touchFireHeld;

    public void ConfigureKeyboard(IKeyboardInputSource inputSource)
    {
        keyboard = inputSource ?? throw new ArgumentNullException(nameof(inputSource));
    }

    public void PollKeyboard()
    {
        keyboardLeftHeld = keyboard.IsHeld(KeyCode.A) || keyboard.IsHeld(KeyCode.LeftArrow);
        keyboardRightHeld = keyboard.IsHeld(KeyCode.D) || keyboard.IsHeld(KeyCode.RightArrow);
        keyboardJumpHeld = keyboard.IsHeld(KeyCode.Space);
        keyboardFireHeld = keyboard.IsHeld(KeyCode.J);

        if (keyboard.WasPressedThisFrame(KeyCode.Space))
        {
            inputBuffer.PressJump();
        }

        if (keyboard.WasPressedThisFrame(KeyCode.K))
        {
            inputBuffer.PressDash();
        }

        RefreshHeldInputs();
        currentCommand = inputBuffer.Consume();
    }

    public PlayerCommand ConsumeCommand()
    {
        return currentCommand;
    }

    public void SetTouchLeftHeld(bool held)
    {
        touchLeftHeld = held;
        RefreshHeldInputs();
    }

    public void SetTouchRightHeld(bool held)
    {
        touchRightHeld = held;
        RefreshHeldInputs();
    }

    public void SetTouchJumpHeld(bool held)
    {
        if (held && !touchJumpHeld)
        {
            inputBuffer.PressJump();
        }

        touchJumpHeld = held;
        RefreshHeldInputs();
    }

    public void SetTouchFireHeld(bool held)
    {
        touchFireHeld = held;
        RefreshHeldInputs();
    }

    public void PressTouchDash()
    {
        inputBuffer.PressDash();
    }

    private void Update()
    {
        PollKeyboard();
    }

    private void OnDisable()
    {
        keyboardLeftHeld = false;
        keyboardRightHeld = false;
        keyboardJumpHeld = false;
        keyboardFireHeld = false;
        touchLeftHeld = false;
        touchRightHeld = false;
        touchJumpHeld = false;
        touchFireHeld = false;

        RefreshHeldInputs();
        inputBuffer.Consume();
        currentCommand = default(PlayerCommand);
    }

    private void RefreshHeldInputs()
    {
        bool leftHeld = keyboardLeftHeld || touchLeftHeld;
        bool rightHeld = keyboardRightHeld || touchRightHeld;
        float move = (rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f);

        inputBuffer.SetMove(move);
        inputBuffer.SetJumpHeld(keyboardJumpHeld || touchJumpHeld);
        inputBuffer.SetFireHeld(keyboardFireHeld || touchFireHeld);
    }

    private sealed class LegacyKeyboardInputSource : IKeyboardInputSource
    {
        public static readonly LegacyKeyboardInputSource Instance =
            new LegacyKeyboardInputSource();

        private LegacyKeyboardInputSource()
        {
        }

        public bool IsHeld(KeyCode key)
        {
            return UnityEngine.Input.GetKey(key);
        }

        public bool WasPressedThisFrame(KeyCode key)
        {
            return UnityEngine.Input.GetKeyDown(key);
        }
    }
}
}
