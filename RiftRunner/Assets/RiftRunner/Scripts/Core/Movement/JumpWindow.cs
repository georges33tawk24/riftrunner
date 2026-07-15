using System;

namespace RiftRunner.Movement
{
public sealed class JumpWindow
{
    private readonly float coyoteDuration;
    private readonly float inputBufferDuration;
    private float coyoteRemaining;
    private float inputBufferRemaining;

    public JumpWindow(float coyoteDuration, float inputBufferDuration)
    {
        ValidateDuration(coyoteDuration, nameof(coyoteDuration));
        ValidateDuration(inputBufferDuration, nameof(inputBufferDuration));

        this.coyoteDuration = coyoteDuration;
        this.inputBufferDuration = inputBufferDuration;
    }

    public void NotifyGrounded()
    {
        coyoteRemaining = coyoteDuration;
    }

    public void BufferJump()
    {
        inputBufferRemaining = inputBufferDuration;
    }

    public bool TryConsumeJump()
    {
        if (coyoteRemaining <= 0f || inputBufferRemaining <= 0f)
        {
            return false;
        }

        coyoteRemaining = 0f;
        inputBufferRemaining = 0f;
        return true;
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        coyoteRemaining = Math.Max(0f, coyoteRemaining - deltaTime);
        inputBufferRemaining = Math.Max(0f, inputBufferRemaining - deltaTime);
    }

    private static void ValidateDuration(float duration, string parameterName)
    {
        if (duration <= 0f || float.IsNaN(duration) || float.IsInfinity(duration))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
