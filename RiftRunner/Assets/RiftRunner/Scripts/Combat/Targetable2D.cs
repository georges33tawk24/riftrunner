using System;
using UnityEngine;

namespace RiftRunner.Combat
{
[DisallowMultipleComponent]
public sealed class Targetable2D : MonoBehaviour
{
    [SerializeField] private string stableId;
    [SerializeField] private MonoBehaviour damageableBehaviour;
    [SerializeField] private bool targetable = true;

    private IDamageable damageable;

    public string StableId
    {
        get
        {
            EnsureConfigured();
            return stableId;
        }
    }

    public bool IsTargetable
    {
        get { return targetable && isActiveAndEnabled; }
    }

    public bool IsAlive
    {
        get
        {
            EnsureConfigured();
            return damageable.IsAlive;
        }
    }

    public IDamageable Damageable
    {
        get
        {
            EnsureConfigured();
            return damageable;
        }
    }

    public void Configure(string configuredStableId, MonoBehaviour configuredDamageable)
    {
        if (string.IsNullOrWhiteSpace(configuredStableId))
        {
            throw new ArgumentException("A stable target id is required.", nameof(configuredStableId));
        }

        if (configuredDamageable == null)
        {
            throw new ArgumentNullException(nameof(configuredDamageable));
        }

        IDamageable typedDamageable = configuredDamageable as IDamageable;
        if (typedDamageable == null)
        {
            throw new ArgumentException(
                "Configured target health must implement IDamageable.",
                nameof(configuredDamageable));
        }

        stableId = configuredStableId;
        damageableBehaviour = configuredDamageable;
        damageable = typedDamageable;
    }

    public void SetTargetable(bool value)
    {
        targetable = value;
    }

    public TargetCandidate CreateCandidate()
    {
        EnsureConfigured();
        Vector3 position = transform.position;
        return new TargetCandidate(
            stableId,
            new Float2(position.x, position.y),
            IsTargetable,
            damageable.IsAlive);
    }

    private void EnsureConfigured()
    {
        if (string.IsNullOrWhiteSpace(stableId) || damageableBehaviour == null)
        {
            throw new InvalidOperationException(
                "Targetable2D requires an explicit stable id and damageable behaviour.");
        }

        if (damageable == null)
        {
            damageable = damageableBehaviour as IDamageable;
            if (damageable == null)
            {
                throw new InvalidOperationException(
                    "Targetable2D damageable behaviour must implement IDamageable.");
            }
        }
    }
}
}
