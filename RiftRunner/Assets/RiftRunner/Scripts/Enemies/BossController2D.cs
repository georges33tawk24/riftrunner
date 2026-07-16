using System;
using RiftRunner.Combat;
using RiftRunner.Pooling;
using RiftRunner.Presentation;
using UnityEngine;

namespace RiftRunner.Enemies
{
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class BossController2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private DamageableBehaviour health;
    [SerializeField] private Transform target;
    [SerializeField] private MonoBehaviour targetDamageableBehaviour;
    [SerializeField] private Projectile2D projectilePrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform poolParent;
    [SerializeField] private SpriteSequenceAnimator animator;
    [SerializeField] private SpriteRenderer warningRenderer;

    private IDamageable targetDamageable;
    private ComponentPool<Projectile2D> projectilePool;
    private BossPhaseModel phaseModel;
    private BossPatternScheduler scheduler;
    private BossAttackPattern pendingPattern;
    private float telegraphRemaining;
    private float cooldownRemaining;
    private bool telegraphing;
    private bool dead;

    public event Action<BossPhase> PhaseChanged;
    public event Action<BossAttackPattern> TelegraphStarted;
    public event Action<Projectile2D> ProjectileFired;

    public BossPhase CurrentPhase
    {
        get
        {
            EnsureInitialized();
            return phaseModel.Phase;
        }
    }

    public void Configure(
        Rigidbody2D configuredBody,
        DamageableBehaviour configuredHealth,
        Transform configuredTarget,
        MonoBehaviour configuredTargetDamageable,
        Projectile2D configuredProjectilePrefab,
        Transform configuredMuzzle,
        Transform configuredPoolParent,
        SpriteSequenceAnimator configuredAnimator,
        SpriteRenderer configuredWarningRenderer)
    {
        UnsubscribeHealth();
        body = configuredBody != null
            ? configuredBody
            : throw new ArgumentNullException(nameof(configuredBody));
        health = configuredHealth != null
            ? configuredHealth
            : throw new ArgumentNullException(nameof(configuredHealth));
        target = configuredTarget != null
            ? configuredTarget
            : throw new ArgumentNullException(nameof(configuredTarget));
        targetDamageableBehaviour = configuredTargetDamageable != null
            ? configuredTargetDamageable
            : throw new ArgumentNullException(nameof(configuredTargetDamageable));
        targetDamageable = configuredTargetDamageable as IDamageable;
        if (targetDamageable == null)
        {
            throw new ArgumentException(
                "Boss target health must implement IDamageable.",
                nameof(configuredTargetDamageable));
        }

        projectilePrefab = configuredProjectilePrefab != null
            ? configuredProjectilePrefab
            : throw new ArgumentNullException(nameof(configuredProjectilePrefab));
        muzzle = configuredMuzzle != null
            ? configuredMuzzle
            : throw new ArgumentNullException(nameof(configuredMuzzle));
        poolParent = configuredPoolParent;
        animator = configuredAnimator;
        warningRenderer = configuredWarningRenderer;
        phaseModel = new BossPhaseModel();
        scheduler = new BossPatternScheduler();
        projectilePool = null;
        telegraphRemaining = 0f;
        cooldownRemaining = 0.8f;
        telegraphing = false;
        dead = false;
        SetWarning(false, BossAttackPattern.Slam);
        SubscribeHealth();
        animator?.Play("Idle");
    }

    private void FixedUpdate()
    {
        EnsureInitialized();
        if (dead)
        {
            body.velocity = Vector2.zero;
            return;
        }

        float deltaTime = Time.fixedDeltaTime;
        if (telegraphing)
        {
            body.velocity = new Vector2(0f, body.velocity.y);
            telegraphRemaining -= deltaTime;
            if (telegraphRemaining <= 0f)
            {
                ResolveAttack();
            }

            return;
        }

        cooldownRemaining = Mathf.Max(0f, cooldownRemaining - deltaTime);
        Vector2 offset = target.position - transform.position;
        float distance = offset.magnitude;
        if (cooldownRemaining > 0f ||
            (phaseModel.Phase == BossPhase.PhaseOne && distance > 3.2f))
        {
            Pursue(offset.x);
            return;
        }

        BeginTelegraph(scheduler.Next(phaseModel.Phase));
    }

    private void BeginTelegraph(BossAttackPattern pattern)
    {
        pendingPattern = pattern;
        telegraphRemaining = TelegraphDuration(phaseModel.Phase, pattern);
        telegraphing = true;
        body.velocity = new Vector2(0f, body.velocity.y);
        animator?.Play("Attack");
        SetWarning(true, pattern);
        TelegraphStarted?.Invoke(pattern);
    }

    private void ResolveAttack()
    {
        telegraphing = false;
        SetWarning(false, pendingPattern);
        switch (pendingPattern)
        {
            case BossAttackPattern.Slam:
                if (Vector2.Distance(transform.position, target.position) <= 3.6f)
                {
                    targetDamageable.ApplyDamage(new DamageInfo(25f, DamageKind.Explosive));
                }
                break;
            case BossAttackPattern.Volley:
                FireVolley(phaseModel.Phase == BossPhase.PhaseThree ? 5 : 3);
                break;
            case BossAttackPattern.HazardPulse:
                if (Vector2.Distance(transform.position, target.position) <= 6.5f)
                {
                    targetDamageable.ApplyDamage(new DamageInfo(18f, DamageKind.Energy));
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        cooldownRemaining = phaseModel.Phase == BossPhase.PhaseOne
            ? 0.9f
            : phaseModel.Phase == BossPhase.PhaseTwo ? 0.68f : 0.46f;
        animator?.Play("Idle");
    }

    private void FireVolley(int projectileCount)
    {
        EnsureProjectilePool();
        Vector2 baseDirection = (Vector2)target.position - (Vector2)muzzle.position;
        if (baseDirection.sqrMagnitude <= 0f)
        {
            baseDirection = Vector2.left;
        }

        float baseAngle = Mathf.Atan2(baseDirection.y, baseDirection.x);
        for (int index = 0; index < projectileCount; index++)
        {
            float normalized = projectileCount == 1
                ? 0f
                : (float)index / (projectileCount - 1) - 0.5f;
            float angle = baseAngle + normalized * 0.48f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Projectile2D projectile = projectilePool.Acquire();
            projectile.Launch(
                muzzle.position,
                direction,
                phaseModel.Phase == BossPhase.PhaseThree ? 13f : 10f,
                new DamageInfo(14f, DamageKind.Energy),
                3.5f,
                transform,
                ReleaseProjectile);
            ProjectileFired?.Invoke(projectile);
        }
    }

    private void Pursue(float targetDeltaX)
    {
        float direction = Mathf.Abs(targetDeltaX) < 0.2f ? 0f : Mathf.Sign(targetDeltaX);
        float speed = phaseModel.Phase == BossPhase.PhaseOne
            ? 2.1f
            : phaseModel.Phase == BossPhase.PhaseTwo ? 2.55f : 3.15f;
        body.velocity = new Vector2(direction * speed, body.velocity.y);
        animator?.Play(Mathf.Abs(direction) > 0f ? "Move" : "Idle");
    }

    private void OnHealthChanged(float current, float maximum)
    {
        if (maximum <= 0f || dead)
        {
            return;
        }

        BossPhase before = phaseModel.Phase;
        phaseModel.Update(current / maximum);
        if (before != phaseModel.Phase)
        {
            cooldownRemaining = 0.25f;
            PhaseChanged?.Invoke(phaseModel.Phase);
        }
    }

    private void OnDied()
    {
        dead = true;
        telegraphing = false;
        cooldownRemaining = 0f;
        body.velocity = Vector2.zero;
        SetWarning(false, pendingPattern);
        animator?.Play("Dead");
    }

    private void OnDamaged(DamageInfo damage)
    {
        if (!dead && !telegraphing)
        {
            animator?.Play("Hit");
        }
    }

    private void OnEnable()
    {
        SubscribeHealth();
    }

    private void OnDisable()
    {
        UnsubscribeHealth();
        telegraphing = false;
        SetWarning(false, pendingPattern);
        if (body != null)
        {
            body.velocity = Vector2.zero;
        }
    }

    private void SubscribeHealth()
    {
        if (health == null)
        {
            return;
        }

        health.HealthChanged -= OnHealthChanged;
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
        health.HealthChanged += OnHealthChanged;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void UnsubscribeHealth()
    {
        if (health == null)
        {
            return;
        }

        health.HealthChanged -= OnHealthChanged;
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    private void EnsureInitialized()
    {
        if (body == null || health == null || target == null ||
            targetDamageableBehaviour == null || projectilePrefab == null || muzzle == null)
        {
            throw new InvalidOperationException(
                "BossController2D requires body, health, target, projectile, and muzzle dependencies.");
        }

        if (targetDamageable == null)
        {
            targetDamageable = targetDamageableBehaviour as IDamageable;
        }

        if (phaseModel == null)
        {
            phaseModel = new BossPhaseModel();
            scheduler = new BossPatternScheduler();
            SubscribeHealth();
        }
    }

    private void EnsureProjectilePool()
    {
        if (projectilePool == null)
        {
            projectilePool = new ComponentPool<Projectile2D>(
                CreateProjectile,
                10,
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
            throw new InvalidOperationException("Boss projectile returned to its pool more than once.");
        }
    }

    private void SetWarning(bool visible, BossAttackPattern pattern)
    {
        if (warningRenderer == null)
        {
            return;
        }

        warningRenderer.enabled = visible;
        warningRenderer.color = pattern == BossAttackPattern.Slam
            ? new Color(1f, 0.15f, 0.08f, 0.62f)
            : pattern == BossAttackPattern.Volley
                ? new Color(0.2f, 0.85f, 1f, 0.62f)
                : new Color(0.82f, 0.2f, 1f, 0.62f);
    }

    private static float TelegraphDuration(BossPhase phase, BossAttackPattern pattern)
    {
        float phaseDuration = phase == BossPhase.PhaseOne
            ? 0.72f
            : phase == BossPhase.PhaseTwo ? 0.55f : 0.38f;
        return pattern == BossAttackPattern.HazardPulse ? phaseDuration + 0.12f : phaseDuration;
    }
}
}
