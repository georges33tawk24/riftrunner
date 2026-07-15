using System;

namespace RiftRunner.Movement
{
public sealed class DashTimer
{
    private readonly float dashDuration;
    private readonly float cooldownDuration;
    private float dashRemaining;
    private float cooldownRemaining;

    public DashTimer(float dashDuration, float cooldownDuration)
    {
        if (dashDuration <= 0f || float.IsNaN(dashDuration) || float.IsInfinity(dashDuration))
        {
            throw new ArgumentOutOfRangeException(nameof(dashDuration));
        }

        if (cooldownDuration <= 0f || float.IsNaN(cooldownDuration) || float.IsInfinity(cooldownDuration))
        {
            throw new ArgumentOutOfRangeException(nameof(cooldownDuration));
        }

        this.dashDuration = dashDuration;
        this.cooldownDuration = cooldownDuration;
    }

    public bool IsDashing
    {
        get { return dashRemaining > 0f; }
    }

    public bool CanDash
    {
        get { return !IsDashing && cooldownRemaining <= 0f; }
    }

    public bool TryStart()
    {
        if (!CanDash)
        {
            return false;
        }

        dashRemaining = dashDuration;
        cooldownRemaining = cooldownDuration;
        return true;
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        dashRemaining = Math.Max(0f, dashRemaining - deltaTime);
        cooldownRemaining = Math.Max(0f, cooldownRemaining - deltaTime);
    }
}
}
