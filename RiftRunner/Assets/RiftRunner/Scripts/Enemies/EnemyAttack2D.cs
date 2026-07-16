using System;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Enemies
{
[DisallowMultipleComponent]
public sealed class EnemyAttack2D : MonoBehaviour, IEnemyAttackAdapter
{
    [SerializeField] private float damageAmount = 8f;
    [SerializeField] private DamageKind damageKind = DamageKind.Kinetic;
    [SerializeField] private float telegraphDuration = 0.25f;

    private IDamageable pendingTarget;
    private float telegraphRemaining;
    private bool telegraphing;

    public bool IsTelegraphing
    {
        get { return telegraphing; }
    }

    public void Configure(
        float configuredDamage,
        DamageKind configuredDamageKind,
        float configuredTelegraphDuration)
    {
        new DamageInfo(configuredDamage, configuredDamageKind);
        ValidatePositive(configuredTelegraphDuration, nameof(configuredTelegraphDuration));
        damageAmount = configuredDamage;
        damageKind = configuredDamageKind;
        telegraphDuration = configuredTelegraphDuration;
        Cancel();
    }

    public bool Begin(IDamageable target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (telegraphing || !target.IsAlive)
        {
            return false;
        }

        pendingTarget = target;
        telegraphRemaining = telegraphDuration;
        telegraphing = true;
        return true;
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        if (!telegraphing)
        {
            return;
        }

        telegraphRemaining -= deltaTime;
        if (telegraphRemaining > 0f)
        {
            return;
        }

        IDamageable target = pendingTarget;
        Cancel();
        if (target != null && target.IsAlive)
        {
            target.ApplyDamage(new DamageInfo(damageAmount, damageKind));
        }
    }

    public void Cancel()
    {
        pendingTarget = null;
        telegraphRemaining = 0f;
        telegraphing = false;
    }

    private void OnDisable()
    {
        Cancel();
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
