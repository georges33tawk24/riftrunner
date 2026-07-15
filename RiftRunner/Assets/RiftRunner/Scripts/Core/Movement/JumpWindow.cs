using System;

public sealed class JumpWindow
{
    private readonly float coyoteDuration;
    private readonly float inputBufferDuration;
    private float coyoteRemaining;
    private float inputBufferRemaining;

    public JumpWindow(float coyoteDuration, float inputBufferDuration)
    {
        if (coyoteDuration < 0f || float.IsNaN(coyoteDuration))
        {
            throw new ArgumentOutOfRangeException(nameof(coyoteDuration));
        }

        if (inputBufferDuration < 0f || float.IsNaN(inputBufferDuration))
        {
            throw new ArgumentOutOfRangeException(nameof(inputBufferDuration));
        }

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
        if (deltaTime < 0f || float.IsNaN(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        coyoteRemaining = Math.Max(0f, coyoteRemaining - deltaTime);
        inputBufferRemaining = Math.Max(0f, inputBufferRemaining - deltaTime);
    }
}
