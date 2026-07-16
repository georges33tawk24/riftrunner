using System;
using RiftRunner.Combat;
using RiftRunner.Presentation;
using UnityEngine;

namespace RiftRunner.Enemies
{
public readonly struct EnemyAdapterIntent
{
    public EnemyAdapterIntent(float moveDirection, bool attackActive, string animationName)
    {
        MoveDirection = moveDirection;
        AttackActive = attackActive;
        AnimationName = animationName;
    }

    public float MoveDirection { get; }
    public bool AttackActive { get; }
    public string AnimationName { get; }

    public static EnemyAdapterIntent FromState(EnemyState state, float targetDeltaX)
    {
        if (!Enum.IsDefined(typeof(EnemyState), state))
        {
            throw new ArgumentOutOfRangeException(nameof(state));
        }

        if (float.IsNaN(targetDeltaX) || float.IsInfinity(targetDeltaX))
        {
            throw new ArgumentOutOfRangeException(nameof(targetDeltaX));
        }

        switch (state)
        {
            case EnemyState.Idle:
                return new EnemyAdapterIntent(0f, false, "Idle");
            case EnemyState.Pursue:
                return new EnemyAdapterIntent(Mathf.Sign(targetDeltaX), false, "Move");
            case EnemyState.Attack:
                return new EnemyAdapterIntent(0f, true, "Attack");
            case EnemyState.Recovery:
                return new EnemyAdapterIntent(0f, false, "Recovery");
            case EnemyState.Hit:
                return new EnemyAdapterIntent(0f, false, "Hit");
            case EnemyState.Dead:
                return new EnemyAdapterIntent(0f, false, "Dead");
            default:
                throw new ArgumentOutOfRangeException(nameof(state));
        }
    }
}

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class EnemyController2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private DamageableBehaviour health;
    [SerializeField] private Transform target;
    [SerializeField] private MonoBehaviour targetDamageableBehaviour;
    [SerializeField] private MonoBehaviour attackBehaviour;
    [SerializeField] private SpriteSequenceAnimator animator;
    [SerializeField] private float detectionRange = 9f;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackDuration = 0.45f;
    [SerializeField] private float recoveryDuration = 0.6f;
    [SerializeField] private float movementSpeed = 3f;
    [SerializeField] private float leapImpulse;
    [SerializeField] private float leapCooldown = 1f;

    private IDamageable targetDamageable;
    private IEnemyAttackAdapter attack;
    private EnemyBrain brain;
    private float facing = 1f;
    private float leapCooldownRemaining;
    private EnemyState presentedState = (EnemyState)(-1);

    public event Action<EnemyState> StateChanged;

    public EnemyState State
    {
        get
        {
            EnsureInitialized();
            return brain.State;
        }
    }

    public float Facing
    {
        get { return facing; }
    }

    public void Configure(
        Rigidbody2D configuredBody,
        DamageableBehaviour configuredHealth,
        Transform configuredTarget,
        MonoBehaviour configuredTargetDamageable,
        MonoBehaviour configuredAttack,
        SpriteSequenceAnimator configuredAnimator,
        float configuredDetectionRange,
        float configuredAttackRange,
        float configuredAttackDuration,
        float configuredRecoveryDuration,
        float configuredMovementSpeed,
        float configuredLeapImpulse = 0f,
        float configuredLeapCooldown = 1f)
    {
        if (configuredBody == null)
        {
            throw new ArgumentNullException(nameof(configuredBody));
        }

        if (configuredHealth == null)
        {
            throw new ArgumentNullException(nameof(configuredHealth));
        }

        if (configuredTarget == null)
        {
            throw new ArgumentNullException(nameof(configuredTarget));
        }

        if (configuredTargetDamageable == null)
        {
            throw new ArgumentNullException(nameof(configuredTargetDamageable));
        }

        IDamageable typedTarget = configuredTargetDamageable as IDamageable;
        if (typedTarget == null)
        {
            throw new ArgumentException(
                "Enemy target health must implement IDamageable.",
                nameof(configuredTargetDamageable));
        }

        if (configuredAttack == null)
        {
            throw new ArgumentNullException(nameof(configuredAttack));
        }

        IEnemyAttackAdapter typedAttack = configuredAttack as IEnemyAttackAdapter;
        if (typedAttack == null)
        {
            throw new ArgumentException(
                "Enemy attack behaviour must implement IEnemyAttackAdapter.",
                nameof(configuredAttack));
        }

        ValidatePositive(configuredMovementSpeed, nameof(configuredMovementSpeed));
        if (configuredLeapImpulse < 0f || float.IsNaN(configuredLeapImpulse) ||
            float.IsInfinity(configuredLeapImpulse))
        {
            throw new ArgumentOutOfRangeException(nameof(configuredLeapImpulse));
        }

        if (configuredLeapImpulse > 0f)
        {
            ValidatePositive(configuredLeapCooldown, nameof(configuredLeapCooldown));
        }
        EnemyBrain configuredBrain = new EnemyBrain(
            configuredDetectionRange,
            configuredAttackRange,
            configuredAttackDuration,
            configuredRecoveryDuration);

        UnsubscribeHealth();
        body = configuredBody;
        health = configuredHealth;
        target = configuredTarget;
        targetDamageableBehaviour = configuredTargetDamageable;
        targetDamageable = typedTarget;
        attackBehaviour = configuredAttack;
        attack = typedAttack;
        animator = configuredAnimator;
        detectionRange = configuredDetectionRange;
        attackRange = configuredAttackRange;
        attackDuration = configuredAttackDuration;
        recoveryDuration = configuredRecoveryDuration;
        movementSpeed = configuredMovementSpeed;
        leapImpulse = configuredLeapImpulse;
        leapCooldown = configuredLeapCooldown;
        leapCooldownRemaining = 0f;
        brain = configuredBrain;
        presentedState = (EnemyState)(-1);
        SubscribeHealth();
        PresentState();
    }

    private void FixedUpdate()
    {
        EnsureInitialized();
        if (brain.State == EnemyState.Dead)
        {
            StopPermanently();
            return;
        }

        float deltaTime = Time.fixedDeltaTime;
        leapCooldownRemaining = Mathf.Max(0f, leapCooldownRemaining - deltaTime);
        Vector2 offset = target.position - transform.position;
        float distance = offset.magnitude;
        brain.ObserveDistance(distance);
        if (brain.State == EnemyState.Pursue && brain.BeginAttack())
        {
            attack.Begin(targetDamageable);
        }

        if (brain.State == EnemyState.Attack && distance > brain.AttackRange)
        {
            attack.Cancel();
        }

        attack.Tick(deltaTime);
        brain.Tick(deltaTime);
        EnemyAdapterIntent intent = EnemyAdapterIntent.FromState(brain.State, offset.x);
        if (Mathf.Abs(intent.MoveDirection) > 0f)
        {
            facing = intent.MoveDirection;
        }

        if (leapImpulse > 0f && brain.State == EnemyState.Pursue &&
            leapCooldownRemaining <= 0f && Mathf.Abs(body.velocity.y) <= 0.08f &&
            Mathf.Abs(offset.x) > brain.AttackRange && Mathf.Abs(offset.x) < brain.DetectionRange)
        {
            body.velocity = new Vector2(body.velocity.x, leapImpulse);
            leapCooldownRemaining = leapCooldown;
        }

        body.velocity = new Vector2(
            intent.MoveDirection * movementSpeed,
            body.velocity.y);
        PresentState();
    }

    private void OnEnable()
    {
        SubscribeHealth();
    }

    private void OnDisable()
    {
        UnsubscribeHealth();
        if (attack != null)
        {
            attack.Cancel();
        }

        if (body != null)
        {
            body.velocity = Vector2.zero;
        }
    }

    private void OnDamaged(DamageInfo damage)
    {
        if (brain == null || brain.State == EnemyState.Dead)
        {
            return;
        }

        attack.Cancel();
        brain.ReceiveHit();
        PresentState();
    }

    private void OnDied()
    {
        if (brain == null)
        {
            return;
        }

        brain.MarkDead();
        StopPermanently();
        PresentState();
    }

    private void StopPermanently()
    {
        attack.Cancel();
        body.velocity = Vector2.zero;
    }

    private void PresentState()
    {
        if (brain == null || brain.State == presentedState)
        {
            return;
        }

        presentedState = brain.State;
        EnemyAdapterIntent intent = EnemyAdapterIntent.FromState(brain.State, 0f);
        if (animator != null)
        {
            animator.Play(intent.AnimationName);
        }

        StateChanged?.Invoke(brain.State);
    }

    private void EnsureInitialized()
    {
        if (body == null || health == null || target == null ||
            targetDamageableBehaviour == null || attackBehaviour == null)
        {
            throw new InvalidOperationException(
                "EnemyController2D requires explicit body, health, target, target damageable, and attack dependencies.");
        }

        if (targetDamageable == null)
        {
            targetDamageable = targetDamageableBehaviour as IDamageable;
            if (targetDamageable == null)
            {
                throw new InvalidOperationException(
                    "Enemy target damageable behaviour must implement IDamageable.");
            }
        }

        if (attack == null)
        {
            attack = attackBehaviour as IEnemyAttackAdapter;
            if (attack == null)
            {
                throw new InvalidOperationException(
                    "Enemy attack behaviour must implement IEnemyAttackAdapter.");
            }
        }

        if (brain == null)
        {
            brain = new EnemyBrain(
                detectionRange,
                attackRange,
                attackDuration,
                recoveryDuration);
            SubscribeHealth();
            PresentState();
        }
    }

    private void SubscribeHealth()
    {
        if (health == null)
        {
            return;
        }

        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void UnsubscribeHealth()
    {
        if (health == null)
        {
            return;
        }

        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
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
