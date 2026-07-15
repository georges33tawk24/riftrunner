using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RiftRunner.Input
{
public sealed class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Action
    {
        Left,
        Right,
        Jump,
        Fire,
        Dash
    }

    [SerializeField] private PlayerInputRouter router;
    [SerializeField] private Action action;

    private bool isPressed;

    public void Configure(PlayerInputRouter inputRouter, Action configuredAction)
    {
        if (inputRouter == null)
        {
            throw new ArgumentNullException(nameof(inputRouter));
        }

        router = inputRouter;
        action = configuredAction;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        EnsureConfigured();
        if (isPressed)
        {
            return;
        }

        isPressed = true;
        ApplyPressedState(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        EnsureConfigured();
        if (!isPressed)
        {
            return;
        }

        isPressed = false;
        ApplyPressedState(false);
    }

    private void OnDisable()
    {
        if (!isPressed || router == null)
        {
            return;
        }

        isPressed = false;
        ApplyPressedState(false);
    }

    private void ApplyPressedState(bool pressed)
    {
        switch (action)
        {
            case Action.Left:
                router.SetTouchLeftHeld(pressed);
                break;
            case Action.Right:
                router.SetTouchRightHeld(pressed);
                break;
            case Action.Jump:
                router.SetTouchJumpHeld(pressed);
                break;
            case Action.Fire:
                router.SetTouchFireHeld(pressed);
                break;
            case Action.Dash:
                if (pressed)
                {
                    router.PressTouchDash();
                }

                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(action), action, null);
        }
    }

    private void EnsureConfigured()
    {
        if (router == null)
        {
            throw new InvalidOperationException(
                "TouchActionButton requires an explicitly configured PlayerInputRouter.");
        }
    }
}
}
