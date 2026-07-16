using System;
using RiftRunner.Input;
using UnityEngine;

namespace RiftRunner.Movement
{
public readonly struct PlayerMotorSettings
{
    public PlayerMotorSettings(
        float runSpeed,
        float groundAcceleration,
        float airAcceleration,
        float jumpSpeed,
        float jumpCutMultiplier,
        float maxFallSpeed,
        float wallSlideSpeed,
        float dashSpeed,
        float dashDuration,
        float dashCooldown,
        float coyoteDuration,
        float jumpBufferDuration)
    {
        ValidatePositive(runSpeed, nameof(runSpeed));
        ValidatePositive(groundAcceleration, nameof(groundAcceleration));
        ValidatePositive(airAcceleration, nameof(airAcceleration));
        ValidatePositive(jumpSpeed, nameof(jumpSpeed));
        ValidatePositive(maxFallSpeed, nameof(maxFallSpeed));
        ValidatePositive(wallSlideSpeed, nameof(wallSlideSpeed));
        ValidatePositive(dashSpeed, nameof(dashSpeed));
        ValidatePositive(dashDuration, nameof(dashDuration));
        ValidatePositive(dashCooldown, nameof(dashCooldown));
        ValidatePositive(coyoteDuration, nameof(coyoteDuration));
        ValidatePositive(jumpBufferDuration, nameof(jumpBufferDuration));
        if (!IsFinite(jumpCutMultiplier) || jumpCutMultiplier <= 0f || jumpCutMultiplier >= 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(jumpCutMultiplier));
        }

        RunSpeed = runSpeed;
        GroundAcceleration = groundAcceleration;
        AirAcceleration = airAcceleration;
        JumpSpeed = jumpSpeed;
        JumpCutMultiplier = jumpCutMultiplier;
        MaxFallSpeed = maxFallSpeed;
        WallSlideSpeed = wallSlideSpeed;
        DashSpeed = dashSpeed;
        DashDuration = dashDuration;
        DashCooldown = dashCooldown;
        CoyoteDuration = coyoteDuration;
        JumpBufferDuration = jumpBufferDuration;
    }

    public static PlayerMotorSettings Default
    {
        get
        {
            return new PlayerMotorSettings(
                7f, 55f, 35f, 12f, 0.5f, 18f, 4f,
                15f, 0.14f, 0.55f, 0.12f, 0.12f);
        }
    }

    public float RunSpeed { get; }
    public float GroundAcceleration { get; }
    public float AirAcceleration { get; }
    public float JumpSpeed { get; }
    public float JumpCutMultiplier { get; }
    public float MaxFallSpeed { get; }
    public float WallSlideSpeed { get; }
    public float DashSpeed { get; }
    public float DashDuration { get; }
    public float DashCooldown { get; }
    public float CoyoteDuration { get; }
    public float JumpBufferDuration { get; }

    private static void ValidatePositive(float value, string parameterName)
    {
        if (!IsFinite(value) || value <= 0f)
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}

public readonly struct PlayerMotionFrame
{
    public PlayerMotionFrame(
        Vector2 velocity,
        float facing,
        bool isDashing,
        bool dashStarted,
        bool jumped,
        string motionState)
    {
        Velocity = velocity;
        Facing = facing;
        IsDashing = isDashing;
        DashStarted = dashStarted;
        Jumped = jumped;
        MotionState = motionState;
    }

    public Vector2 Velocity { get; }
    public float Facing { get; }
    public bool IsDashing { get; }
    public bool DashStarted { get; }
    public bool Jumped { get; }
    public string MotionState { get; }
}

public sealed class PlayerMotionModel
{
    private readonly PlayerMotorSettings settings;
    private readonly JumpWindow jumpWindow;
    private readonly DashTimer dashTimer;
    private float facing = 1f;
    private bool previousJumpPressed;
    private bool previousDashPressed;
    private bool previousJumpHeld;

    public PlayerMotionModel(PlayerMotorSettings settings)
    {
        this.settings = settings;
        jumpWindow = new JumpWindow(settings.CoyoteDuration, settings.JumpBufferDuration);
        dashTimer = new DashTimer(settings.DashDuration, settings.DashCooldown);
    }

    public PlayerMotionFrame Tick(
        PlayerCommand command,
        bool grounded,
        int wallDirection,
        Vector2 currentVelocity,
        float deltaTime)
    {
        if (deltaTime <= 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        jumpWindow.Tick(deltaTime);
        dashTimer.Tick(deltaTime);
        if (grounded)
        {
            jumpWindow.NotifyGrounded();
        }

        bool jumpEdge = command.JumpPressed && !previousJumpPressed;
        bool dashEdge = command.DashPressed && !previousDashPressed;
        if (jumpEdge)
        {
            jumpWindow.BufferJump();
        }

        if (Mathf.Abs(command.Move) > 0.01f)
        {
            facing = Mathf.Sign(command.Move);
        }

        bool dashStarted = dashEdge && dashTimer.TryStart();
        previousJumpPressed = command.JumpPressed;
        previousDashPressed = command.DashPressed;

        if (dashTimer.IsDashing)
        {
            previousJumpHeld = command.JumpHeld;
            return new PlayerMotionFrame(
                new Vector2(facing * settings.DashSpeed, 0f),
                facing,
                true,
                dashStarted,
                false,
                "Dash");
        }

        float acceleration = grounded
            ? settings.GroundAcceleration
            : settings.AirAcceleration;
        float targetVelocityX = command.Move * settings.RunSpeed;
        float velocityX = Mathf.MoveTowards(
            currentVelocity.x,
            targetVelocityX,
            acceleration * deltaTime);
        float velocityY = Mathf.Max(currentVelocity.y, -settings.MaxFallSpeed);

        bool jumped = jumpWindow.TryConsumeJump();
        if (jumped)
        {
            velocityY = settings.JumpSpeed;
        }

        bool releasedJump = previousJumpHeld && !command.JumpHeld;
        if ((releasedJump || (jumped && !command.JumpHeld)) && velocityY > 0f)
        {
            velocityY *= settings.JumpCutMultiplier;
        }

        int normalizedWallDirection = Math.Sign(wallDirection);
        bool wallSliding = !grounded && normalizedWallDirection != 0 && velocityY < 0f;
        if (wallSliding)
        {
            velocityY = Mathf.Max(velocityY, -settings.WallSlideSpeed);
        }

        previousJumpHeld = command.JumpHeld;
        string motionState = ResolveMotionState(
            grounded && !jumped,
            wallSliding,
            command.Move,
            velocityY);
        return new PlayerMotionFrame(
            new Vector2(velocityX, velocityY),
            facing,
            false,
            dashStarted,
            jumped,
            motionState);
    }

    private static string ResolveMotionState(
        bool grounded,
        bool wallSliding,
        float move,
        float velocityY)
    {
        if (wallSliding)
        {
            return "WallSlide";
        }

        if (!grounded)
        {
            return velocityY > 0f ? "JumpRise" : "Fall";
        }

        return Mathf.Abs(move) > 0.01f ? "Run" : "Idle";
    }
}

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMotor2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private PlayerGroundProbe2D groundProbe;
    [SerializeField] private MonoBehaviour inputSourceBehaviour;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float groundAcceleration = 55f;
    [SerializeField] private float airAcceleration = 35f;
    [SerializeField] private float jumpSpeed = 12f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float maxFallSpeed = 18f;
    [SerializeField] private float wallSlideSpeed = 4f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.14f;
    [SerializeField] private float dashCooldown = 0.55f;
    [SerializeField] private float coyoteDuration = 0.12f;
    [SerializeField] private float jumpBufferDuration = 0.12f;

    private IPlayerInputSource inputSource;
    private PlayerMotionModel motionModel;
    private float facing = 1f;
    private string motionState = "Idle";

    public event Action<string> MotionStateChanged;
    public event Action Jumped;
    public event Action DashStarted;

    public float Facing
    {
        get { return facing; }
    }

    public string MotionState
    {
        get { return motionState; }
    }

    public void Configure(
        Rigidbody2D configuredBody,
        PlayerGroundProbe2D configuredGroundProbe,
        MonoBehaviour configuredInputSource)
    {
        if (configuredBody == null)
        {
            throw new ArgumentNullException(nameof(configuredBody));
        }

        if (configuredGroundProbe == null)
        {
            throw new ArgumentNullException(nameof(configuredGroundProbe));
        }

        if (configuredInputSource == null)
        {
            throw new ArgumentNullException(nameof(configuredInputSource));
        }

        IPlayerInputSource typedInputSource = configuredInputSource as IPlayerInputSource;
        if (typedInputSource == null)
        {
            throw new ArgumentException(
                "Configured input behaviour must implement IPlayerInputSource.",
                nameof(configuredInputSource));
        }

        body = configuredBody;
        groundProbe = configuredGroundProbe;
        inputSourceBehaviour = configuredInputSource;
        inputSource = typedInputSource;
        motionModel = null;
    }

    public void ResetMotion()
    {
        motionModel = CreateMotionModel();
        facing = 1f;
        SetMotionState("Idle");
        if (body != null)
        {
            body.velocity = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        EnsureInitialized();
        PlayerContactState contacts = groundProbe.Sample(facing);
        PlayerMotionFrame frame = motionModel.Tick(
            inputSource.ConsumeCommand(),
            contacts.IsGrounded,
            contacts.WallDirection,
            body.velocity,
            Time.fixedDeltaTime);

        body.velocity = frame.Velocity;
        facing = frame.Facing;
        SetMotionState(frame.MotionState);
        if (frame.Jumped)
        {
            Jumped?.Invoke();
        }

        if (frame.DashStarted)
        {
            DashStarted?.Invoke();
        }
    }

    private void OnDisable()
    {
        motionModel = null;
        if (body != null)
        {
            body.velocity = Vector2.zero;
        }
    }

    private void EnsureInitialized()
    {
        if (body == null || groundProbe == null || inputSourceBehaviour == null)
        {
            throw new InvalidOperationException(
                "PlayerMotor2D requires explicitly configured body, ground probe, and input source.");
        }

        if (inputSource == null)
        {
            inputSource = inputSourceBehaviour as IPlayerInputSource;
            if (inputSource == null)
            {
                throw new InvalidOperationException(
                    "PlayerMotor2D input behaviour must implement IPlayerInputSource.");
            }
        }

        if (motionModel == null)
        {
            motionModel = CreateMotionModel();
        }
    }

    private PlayerMotionModel CreateMotionModel()
    {
        return new PlayerMotionModel(new PlayerMotorSettings(
            runSpeed,
            groundAcceleration,
            airAcceleration,
            jumpSpeed,
            jumpCutMultiplier,
            maxFallSpeed,
            wallSlideSpeed,
            dashSpeed,
            dashDuration,
            dashCooldown,
            coyoteDuration,
            jumpBufferDuration));
    }

    private void SetMotionState(string nextState)
    {
        if (string.Equals(motionState, nextState, StringComparison.Ordinal))
        {
            return;
        }

        motionState = nextState;
        MotionStateChanged?.Invoke(nextState);
    }
}
}
