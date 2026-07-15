using System;
using UnityEngine;

namespace RiftRunner.Movement
{
public readonly struct PlayerContactState
{
    public PlayerContactState(bool isGrounded, int wallDirection)
    {
        IsGrounded = isGrounded;
        WallDirection = Math.Sign(wallDirection);
    }

    public bool IsGrounded { get; }
    public int WallDirection { get; }
}

[DisallowMultipleComponent]
public sealed class PlayerGroundProbe2D : MonoBehaviour
{
    [SerializeField] private Collider2D bodyCollider;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundProbeDistance = 0.12f;
    [SerializeField] private float wallProbeDistance = 0.1f;
    [SerializeField] private float probeScale = 0.85f;

    public void Configure(
        Collider2D configuredCollider,
        LayerMask configuredGroundMask,
        float configuredGroundDistance,
        float configuredWallDistance)
    {
        if (configuredCollider == null)
        {
            throw new ArgumentNullException(nameof(configuredCollider));
        }

        ValidatePositive(configuredGroundDistance, nameof(configuredGroundDistance));
        ValidatePositive(configuredWallDistance, nameof(configuredWallDistance));
        if (configuredGroundMask.value == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(configuredGroundMask));
        }

        bodyCollider = configuredCollider;
        groundMask = configuredGroundMask;
        groundProbeDistance = configuredGroundDistance;
        wallProbeDistance = configuredWallDistance;
    }

    public PlayerContactState Sample(float facing)
    {
        if (bodyCollider == null)
        {
            throw new InvalidOperationException(
                "PlayerGroundProbe2D requires an explicitly configured body collider.");
        }

        if (groundMask.value == 0)
        {
            throw new InvalidOperationException(
                "PlayerGroundProbe2D requires a non-empty ground layer mask.");
        }

        if (float.IsNaN(facing) || float.IsInfinity(facing))
        {
            throw new ArgumentOutOfRangeException(nameof(facing));
        }

        Bounds bounds = bodyCollider.bounds;
        Vector2 probeSize = new Vector2(
            Mathf.Max(0.01f, bounds.size.x * probeScale),
            Mathf.Max(0.01f, bounds.size.y * probeScale));
        bool grounded = HasHit(
            bounds.center,
            probeSize,
            Vector2.down,
            groundProbeDistance);

        bool wallLeft = HasHit(
            bounds.center,
            probeSize,
            Vector2.left,
            wallProbeDistance);
        bool wallRight = HasHit(
            bounds.center,
            probeSize,
            Vector2.right,
            wallProbeDistance);

        int wallDirection = 0;
        if (wallLeft && wallRight)
        {
            wallDirection = facing < 0f ? -1 : 1;
        }
        else if (wallLeft)
        {
            wallDirection = -1;
        }
        else if (wallRight)
        {
            wallDirection = 1;
        }

        return new PlayerContactState(grounded, wallDirection);
    }

    private bool HasHit(
        Vector2 origin,
        Vector2 size,
        Vector2 direction,
        float distance)
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            origin,
            size,
            0f,
            direction,
            distance,
            groundMask.value);
        return hit.collider != null && hit.collider != bodyCollider;
    }

    private static void ValidatePositive(float value, string parameterName)
    {
        if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
