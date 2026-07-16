using System;
using RiftRunner.Combat;
using RiftRunner.Pooling;
using UnityEngine;

namespace RiftRunner.Enemies
{
[DisallowMultipleComponent]
public sealed class EnemyProjectileAttack2D : MonoBehaviour, IEnemyAttackAdapter
{
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform ownerRoot;
    [SerializeField] private Transform poolParent;
    [SerializeField] private Transform targetTransform;
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float telegraphDuration = 0.35f;
    [SerializeField] private float projectileSpeed = 9f;
    [SerializeField] private float projectileLifetime = 3f;
    [SerializeField] private int prewarmCount = 4;

    private ComponentPool<Projectile2D> pool;
    private IDamageable pendingTarget;
    private float telegraphRemaining;

    public bool IsTelegraphing
    {
        get { return pendingTarget != null; }
    }

    public void Configure(
        Projectile2D configuredProjectilePrefab,
        Transform configuredMuzzle,
        Transform configuredOwnerRoot,
        Transform configuredPoolParent,
        Transform configuredTargetTransform,
        float configuredDamage,
        float configuredTelegraphDuration,
        float configuredProjectileSpeed,
        float configuredProjectileLifetime,
        int configuredPrewarmCount)
    {
        projectilePrefab = configuredProjectilePrefab != null
            ? configuredProjectilePrefab
            : throw new ArgumentNullException(nameof(configuredProjectilePrefab));
        muzzle = configuredMuzzle != null
            ? configuredMuzzle
            : throw new ArgumentNullException(nameof(configuredMuzzle));
        ownerRoot = configuredOwnerRoot != null
            ? configuredOwnerRoot
            : throw new ArgumentNullException(nameof(configuredOwnerRoot));
        targetTransform = configuredTargetTransform != null
            ? configuredTargetTransform
            : throw new ArgumentNullException(nameof(configuredTargetTransform));
        ValidatePositive(configuredDamage, nameof(configuredDamage));
        ValidatePositive(configuredTelegraphDuration, nameof(configuredTelegraphDuration));
        ValidatePositive(configuredProjectileSpeed, nameof(configuredProjectileSpeed));
        ValidatePositive(configuredProjectileLifetime, nameof(configuredProjectileLifetime));
        if (configuredPrewarmCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(configuredPrewarmCount));
        }

        poolParent = configuredPoolParent;
        damageAmount = configuredDamage;
        telegraphDuration = configuredTelegraphDuration;
        projectileSpeed = configuredProjectileSpeed;
        projectileLifetime = configuredProjectileLifetime;
        prewarmCount = configuredPrewarmCount;
        pool = null;
        Cancel();
    }

    public bool Begin(IDamageable target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (pendingTarget != null || !target.IsAlive)
        {
            return false;
        }

        EnsureInitialized();
        pendingTarget = target;
        telegraphRemaining = telegraphDuration;
        return true;
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        if (pendingTarget == null)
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
        if (!target.IsAlive)
        {
            return;
        }

        Vector2 origin = muzzle.position;
        Vector2 direction = (Vector2)targetTransform.position - origin;
        if (direction.sqrMagnitude <= 0f)
        {
            direction = transform.localScale.x < 0f ? Vector2.left : Vector2.right;
        }

        Projectile2D projectile = pool.Acquire();
        projectile.Launch(
            origin,
            direction,
            projectileSpeed,
            new DamageInfo(damageAmount, DamageKind.Energy),
            projectileLifetime,
            ownerRoot,
            ReleaseProjectile);
    }

    public void Cancel()
    {
        pendingTarget = null;
        telegraphRemaining = 0f;
    }

    private void OnDisable()
    {
        Cancel();
    }

    private void EnsureInitialized()
    {
        if (projectilePrefab == null || muzzle == null || ownerRoot == null || targetTransform == null)
        {
            throw new InvalidOperationException(
                "EnemyProjectileAttack2D requires projectile, muzzle, owner, and target dependencies.");
        }

        if (pool == null)
        {
            pool = new ComponentPool<Projectile2D>(CreateProjectile, prewarmCount, poolParent);
        }
    }

    private Projectile2D CreateProjectile()
    {
        return UnityEngine.Object.Instantiate(projectilePrefab, poolParent);
    }

    private void ReleaseProjectile(Projectile2D projectile)
    {
        if (!pool.Release(projectile))
        {
            throw new InvalidOperationException("Enemy projectile returned to its pool more than once.");
        }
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
