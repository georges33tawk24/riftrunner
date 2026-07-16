using System;
using RiftRunner.Input;
using RiftRunner.Movement;
using RiftRunner.Pooling;
using UnityEngine;

namespace RiftRunner.Combat
{
[DisallowMultipleComponent]
public sealed class PlayerBlaster : MonoBehaviour
{
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform ownerRoot;
    [SerializeField] private Transform poolParent;
    [SerializeField] private TargetingSensor2D targetingSensor;
    [SerializeField] private PlayerMotor2D facingSource;
    [SerializeField] private MonoBehaviour inputSourceBehaviour;
    [SerializeField] private float damage = 12f;
    [SerializeField] private float shotsPerSecond = 4f;
    [SerializeField] private float projectileSpeed = 18f;
    [SerializeField] private float projectileLifetime = 2f;
    [SerializeField] private int prewarmCount = 8;

    private IPlayerInputSource inputSource;
    private ComponentPool<Projectile2D> projectilePool;
    private float cooldownRemaining;

    public event Action<Projectile2D> Fired;

    public void Configure(
        Projectile2D configuredProjectilePrefab,
        Transform configuredMuzzle,
        Transform configuredOwnerRoot,
        Transform configuredPoolParent,
        TargetingSensor2D configuredTargetingSensor,
        PlayerMotor2D configuredFacingSource,
        MonoBehaviour configuredInputSource)
    {
        if (configuredProjectilePrefab == null)
        {
            throw new ArgumentNullException(nameof(configuredProjectilePrefab));
        }

        if (configuredMuzzle == null)
        {
            throw new ArgumentNullException(nameof(configuredMuzzle));
        }

        if (configuredOwnerRoot == null)
        {
            throw new ArgumentNullException(nameof(configuredOwnerRoot));
        }

        if (configuredTargetingSensor == null)
        {
            throw new ArgumentNullException(nameof(configuredTargetingSensor));
        }

        if (configuredFacingSource == null)
        {
            throw new ArgumentNullException(nameof(configuredFacingSource));
        }

        if (configuredInputSource == null)
        {
            throw new ArgumentNullException(nameof(configuredInputSource));
        }

        IPlayerInputSource typedInput = configuredInputSource as IPlayerInputSource;
        if (typedInput == null)
        {
            throw new ArgumentException(
                "Configured input behaviour must implement IPlayerInputSource.",
                nameof(configuredInputSource));
        }

        projectilePrefab = configuredProjectilePrefab;
        muzzle = configuredMuzzle;
        ownerRoot = configuredOwnerRoot;
        poolParent = configuredPoolParent;
        targetingSensor = configuredTargetingSensor;
        facingSource = configuredFacingSource;
        inputSourceBehaviour = configuredInputSource;
        inputSource = typedInput;
        projectilePool = null;
    }

    public void ConfigureTuning(
        float configuredDamage,
        float configuredShotsPerSecond,
        float configuredProjectileSpeed,
        float configuredProjectileLifetime,
        int configuredPrewarmCount)
    {
        ValidatePositive(configuredDamage, nameof(configuredDamage));
        ValidatePositive(configuredShotsPerSecond, nameof(configuredShotsPerSecond));
        ValidatePositive(configuredProjectileSpeed, nameof(configuredProjectileSpeed));
        ValidatePositive(configuredProjectileLifetime, nameof(configuredProjectileLifetime));
        if (configuredPrewarmCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(configuredPrewarmCount));
        }

        damage = configuredDamage;
        shotsPerSecond = configuredShotsPerSecond;
        projectileSpeed = configuredProjectileSpeed;
        projectileLifetime = configuredProjectileLifetime;
        prewarmCount = configuredPrewarmCount;
    }

    public bool TryFire()
    {
        EnsureInitialized();
        if (cooldownRemaining > 0f)
        {
            return false;
        }

        float facing = facingSource.Facing;
        Targetable2D selectedTarget = targetingSensor.Select(facing);
        Vector2 origin = muzzle.position;
        Vector2 direction = selectedTarget == null
            ? new Vector2(facing < 0f ? -1f : 1f, 0f)
            : (Vector2)selectedTarget.transform.position - origin;
        if (direction.sqrMagnitude <= 0f)
        {
            direction = new Vector2(facing < 0f ? -1f : 1f, 0f);
        }

        Projectile2D projectile = projectilePool.Acquire();
        projectile.Launch(
            origin,
            direction,
            projectileSpeed,
            new DamageInfo(damage, DamageKind.Energy),
            projectileLifetime,
            ownerRoot,
            ReleaseProjectile);
        cooldownRemaining = 1f / shotsPerSecond;
        Fired?.Invoke(projectile);
        return true;
    }

    public void ApplyPersistentDamageLevel(int level)
    {
        if (level < 1 || level > 20)
        {
            throw new ArgumentOutOfRangeException(nameof(level));
        }

        damage = 12f * (1f + (level - 1) * 0.08f);
    }

    private void Update()
    {
        EnsureInitialized();
        cooldownRemaining = Mathf.Max(0f, cooldownRemaining - Time.deltaTime);
        if (inputSource.ConsumeCommand().FireHeld)
        {
            TryFire();
        }
    }

    private void OnDisable()
    {
        cooldownRemaining = 0f;
    }

    private void EnsureInitialized()
    {
        if (projectilePrefab == null || muzzle == null || ownerRoot == null ||
            targetingSensor == null || facingSource == null || inputSourceBehaviour == null)
        {
            throw new InvalidOperationException(
                "PlayerBlaster requires explicit projectile, muzzle, owner, targeting, facing, and input dependencies.");
        }

        if (inputSource == null)
        {
            inputSource = inputSourceBehaviour as IPlayerInputSource;
            if (inputSource == null)
            {
                throw new InvalidOperationException(
                    "PlayerBlaster input behaviour must implement IPlayerInputSource.");
            }
        }

        if (projectilePool == null)
        {
            ConfigureTuning(damage, shotsPerSecond, projectileSpeed, projectileLifetime, prewarmCount);
            projectilePool = new ComponentPool<Projectile2D>(
                CreateProjectile,
                prewarmCount,
                poolParent);
        }
    }

    private Projectile2D CreateProjectile()
    {
        return UnityEngine.Object.Instantiate(projectilePrefab, poolParent);
    }

    private void ReleaseProjectile(Projectile2D projectile)
    {
        if (!projectilePool.Release(projectile))
        {
            throw new InvalidOperationException("Projectile returned to its pool more than once.");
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
