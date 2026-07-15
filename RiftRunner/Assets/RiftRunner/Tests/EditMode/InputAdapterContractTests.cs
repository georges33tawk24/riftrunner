using System;
using System.Collections.Generic;
using NUnit.Framework;
using RiftRunner.Input;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
public sealed class InputAdapterContractTests
{
    private readonly List<GameObject> createdObjects = new List<GameObject>();

    [TearDown]
    public void TearDown()
    {
        foreach (GameObject createdObject in createdObjects)
        {
            UnityEngine.Object.DestroyImmediate(createdObject);
        }

        createdObjects.Clear();
    }

    [Test]
    public void KeyboardHeldInputsPersistWhileOneShotInputsAreConsumedOnce()
    {
        FakeKeyboardInputSource keyboard = new FakeKeyboardInputSource();
        keyboard.Hold(KeyCode.A, KeyCode.Space, KeyCode.J);
        keyboard.Press(KeyCode.Space, KeyCode.K);

        IPlayerInputSource input = CreateRouter(keyboard, out PlayerInputRouter router);
        router.PollKeyboard();

        PlayerCommand first = input.ConsumeCommand();
        Assert.That(first.Move, Is.EqualTo(-1f));
        Assert.That(first.JumpPressed, Is.True);
        Assert.That(first.JumpHeld, Is.True);
        Assert.That(first.FireHeld, Is.True);
        Assert.That(first.DashPressed, Is.True);

        PlayerCommand second = input.ConsumeCommand();
        Assert.That(second.Move, Is.EqualTo(-1f));
        Assert.That(second.JumpPressed, Is.False);
        Assert.That(second.JumpHeld, Is.True);
        Assert.That(second.FireHeld, Is.True);
        Assert.That(second.DashPressed, Is.False);
    }

    [TestCase(KeyCode.A, -1f)]
    [TestCase(KeyCode.LeftArrow, -1f)]
    [TestCase(KeyCode.D, 1f)]
    [TestCase(KeyCode.RightArrow, 1f)]
    public void KeyboardMovementSupportsLetterAndArrowBindings(KeyCode key, float expectedMove)
    {
        FakeKeyboardInputSource keyboard = new FakeKeyboardInputSource();
        keyboard.Hold(key);
        CreateRouter(keyboard, out PlayerInputRouter router);

        router.PollKeyboard();

        Assert.That(router.ConsumeCommand().Move, Is.EqualTo(expectedMove));
    }

    [Test]
    public void TouchButtonsProduceTheSameCommandsAsKeyboardBindings()
    {
        FakeKeyboardInputSource keyboard = new FakeKeyboardInputSource();
        keyboard.Hold(KeyCode.D, KeyCode.Space, KeyCode.J);
        keyboard.Press(KeyCode.Space, KeyCode.K);
        CreateRouter(keyboard, out PlayerInputRouter keyboardRouter);
        keyboardRouter.PollKeyboard();

        PlayerInputRouter touchRouter = CreateRouter();
        TouchActionButton right = CreateButton(touchRouter, TouchActionButton.Action.Right);
        TouchActionButton jump = CreateButton(touchRouter, TouchActionButton.Action.Jump);
        TouchActionButton fire = CreateButton(touchRouter, TouchActionButton.Action.Fire);
        TouchActionButton dash = CreateButton(touchRouter, TouchActionButton.Action.Dash);

        right.OnPointerDown(null);
        jump.OnPointerDown(null);
        fire.OnPointerDown(null);
        dash.OnPointerDown(null);

        AssertCommandsEqual(keyboardRouter.ConsumeCommand(), touchRouter.ConsumeCommand());
        AssertCommandsEqual(keyboardRouter.ConsumeCommand(), touchRouter.ConsumeCommand());

        right.OnPointerUp(null);
        jump.OnPointerUp(null);
        fire.OnPointerUp(null);

        PlayerCommand released = touchRouter.ConsumeCommand();
        Assert.That(released.Move, Is.Zero);
        Assert.That(released.JumpHeld, Is.False);
        Assert.That(released.FireHeld, Is.False);
    }

    [Test]
    public void TouchButtonRequiresExplicitRouterConfiguration()
    {
        TouchActionButton button = CreateComponent<TouchActionButton>("Unconfigured Touch Button");

        Assert.Throws<InvalidOperationException>(() => button.OnPointerDown(null));
        Assert.Throws<ArgumentNullException>(
            () => button.Configure(null, TouchActionButton.Action.Jump));
    }

    private IPlayerInputSource CreateRouter(
        IKeyboardInputSource keyboard,
        out PlayerInputRouter router)
    {
        router = CreateRouter();
        router.ConfigureKeyboard(keyboard);
        return router;
    }

    private PlayerInputRouter CreateRouter()
    {
        return CreateComponent<PlayerInputRouter>("Player Input Router");
    }

    private TouchActionButton CreateButton(
        PlayerInputRouter router,
        TouchActionButton.Action action)
    {
        TouchActionButton button = CreateComponent<TouchActionButton>(action + " Touch Button");
        button.Configure(router, action);
        return button;
    }

    private T CreateComponent<T>(string objectName)
        where T : Component
    {
        GameObject gameObject = new GameObject(objectName);
        createdObjects.Add(gameObject);
        return gameObject.AddComponent<T>();
    }

    private static void AssertCommandsEqual(PlayerCommand expected, PlayerCommand actual)
    {
        Assert.That(actual.Move, Is.EqualTo(expected.Move));
        Assert.That(actual.JumpPressed, Is.EqualTo(expected.JumpPressed));
        Assert.That(actual.JumpHeld, Is.EqualTo(expected.JumpHeld));
        Assert.That(actual.FireHeld, Is.EqualTo(expected.FireHeld));
        Assert.That(actual.DashPressed, Is.EqualTo(expected.DashPressed));
    }

    private sealed class FakeKeyboardInputSource : IKeyboardInputSource
    {
        private readonly HashSet<KeyCode> heldKeys = new HashSet<KeyCode>();
        private readonly HashSet<KeyCode> pressedKeys = new HashSet<KeyCode>();

        public bool IsHeld(KeyCode key)
        {
            return heldKeys.Contains(key);
        }

        public bool WasPressedThisFrame(KeyCode key)
        {
            return pressedKeys.Contains(key);
        }

        public void Hold(params KeyCode[] keys)
        {
            foreach (KeyCode key in keys)
            {
                heldKeys.Add(key);
            }
        }

        public void Press(params KeyCode[] keys)
        {
            foreach (KeyCode key in keys)
            {
                pressedKeys.Add(key);
            }
        }
    }
}
}
