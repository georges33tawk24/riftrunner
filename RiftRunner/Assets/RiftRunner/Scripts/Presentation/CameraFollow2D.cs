using System;
using RiftRunner.Movement;
using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private PlayerMotor2D facingSource;
    [SerializeField] private Vector2 lookAhead = new Vector2(2f, 0.5f);
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private Vector2 minimumCenter = new Vector2(-100f, -20f);
    [SerializeField] private Vector2 maximumCenter = new Vector2(100f, 20f);

    private Vector3 smoothVelocity;
    private float impulse;

    public void Configure(
        Transform configuredTarget,
        Vector2 configuredLookAhead,
        float configuredSmoothTime,
        Vector2 configuredMinimumCenter,
        Vector2 configuredMaximumCenter,
        PlayerMotor2D configuredFacingSource = null)
    {
        if (configuredTarget == null)
        {
            throw new ArgumentNullException(nameof(configuredTarget));
        }

        ValidateFinite(configuredLookAhead, nameof(configuredLookAhead));
        ValidateFinite(configuredMinimumCenter, nameof(configuredMinimumCenter));
        ValidateFinite(configuredMaximumCenter, nameof(configuredMaximumCenter));
        if (configuredSmoothTime <= 0f ||
            float.IsNaN(configuredSmoothTime) ||
            float.IsInfinity(configuredSmoothTime))
        {
            throw new ArgumentOutOfRangeException(nameof(configuredSmoothTime));
        }

        if (configuredMinimumCenter.x > configuredMaximumCenter.x ||
            configuredMinimumCenter.y > configuredMaximumCenter.y)
        {
            throw new ArgumentException(
                "Camera minimum bounds must not exceed maximum bounds.",
                nameof(configuredMinimumCenter));
        }

        target = configuredTarget;
        facingSource = configuredFacingSource;
        lookAhead = configuredLookAhead;
        smoothTime = configuredSmoothTime;
        minimumCenter = configuredMinimumCenter;
        maximumCenter = configuredMaximumCenter;
        smoothVelocity = Vector3.zero;
    }

    public Vector3 CalculateDesiredPosition(Vector3 targetPosition, float facing)
    {
        if (float.IsNaN(facing) || float.IsInfinity(facing))
        {
            throw new ArgumentOutOfRangeException(nameof(facing));
        }

        float facingSign = facing < 0f ? -1f : 1f;
        float desiredX = Mathf.Clamp(
            targetPosition.x + (lookAhead.x * facingSign),
            minimumCenter.x,
            maximumCenter.x);
        float desiredY = Mathf.Clamp(
            targetPosition.y + lookAhead.y,
            minimumCenter.y,
            maximumCenter.y);
        return new Vector3(desiredX, desiredY, transform.position.z);
    }

    public void SnapToTarget()
    {
        EnsureConfigured();
        float facing = facingSource == null ? 1f : facingSource.Facing;
        transform.position = CalculateDesiredPosition(target.position, facing);
        smoothVelocity = Vector3.zero;
    }

    public void AddImpulse(float strength)
    {
        if (strength < 0f || float.IsNaN(strength) || float.IsInfinity(strength))
        {
            throw new ArgumentOutOfRangeException(nameof(strength));
        }

        impulse = Mathf.Max(impulse, strength);
    }

    private void LateUpdate()
    {
        EnsureConfigured();
        float facing = facingSource == null ? 1f : facingSource.Facing;
        Vector3 desired = CalculateDesiredPosition(target.position, facing);
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired,
            ref smoothVelocity,
            smoothTime);
        if (impulse > 0f)
        {
            float time = Time.unscaledTime * 57f;
            transform.position += new Vector3(
                Mathf.Sin(time) * impulse,
                Mathf.Cos(time * 0.83f) * impulse * 0.65f,
                0f);
            impulse = Mathf.Max(0f, impulse - Time.unscaledDeltaTime * 1.8f);
        }
    }

    private void EnsureConfigured()
    {
        if (target == null)
        {
            throw new InvalidOperationException(
                "CameraFollow2D requires an explicitly configured target.");
        }
    }

    private static void ValidateFinite(Vector2 value, string parameterName)
    {
        if (float.IsNaN(value.x) || float.IsInfinity(value.x) ||
            float.IsNaN(value.y) || float.IsInfinity(value.y))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
