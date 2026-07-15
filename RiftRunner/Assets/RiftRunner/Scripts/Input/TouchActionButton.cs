using System;
using System.Collections.Generic;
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

    private readonly HashSet<int> activePointerIds = new HashSet<int>();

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
        int pointerId = GetPointerId(eventData);
        if (!activePointerIds.Add(pointerId) || activePointerIds.Count != 1)
        {
            return;
        }

        ApplyPressedState(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        EnsureConfigured();
        int pointerId = GetPointerId(eventData);
        if (!activePointerIds.Remove(pointerId) || activePointerIds.Count != 0)
        {
            return;
        }

        ApplyPressedState(false);
    }

    private void OnDisable()
    {
        if (activePointerIds.Count == 0 || router == null)
        {
            return;
        }

        activePointerIds.Clear();
        ApplyPressedState(false);
    }

    private static int GetPointerId(PointerEventData eventData)
    {
        return eventData == null ? int.MinValue : eventData.pointerId;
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
