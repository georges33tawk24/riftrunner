using System;

namespace RiftRunner.Enemies
{
public enum EnemyState
{
    Idle,
    Pursue,
    Attack,
    Recovery,
    Hit,
    Dead
}

public sealed class EnemyBrain
{
    private readonly float attackDuration;
    private readonly float recoveryDuration;
    private float attackRemaining;
    private float recoveryRemaining;
    private float lastObservedDistance;
    private bool hasObservedDistance;

    public EnemyBrain(float detectionRange, float attackRange, float attackDuration, float recoveryDuration)
    {
        ValidatePositiveFinite(detectionRange, nameof(detectionRange));
        ValidatePositiveFinite(attackRange, nameof(attackRange));
        ValidatePositiveFinite(attackDuration, nameof(attackDuration));
        ValidatePositiveFinite(recoveryDuration, nameof(recoveryDuration));

        if (attackRange > detectionRange)
        {
            throw new ArgumentOutOfRangeException(nameof(attackRange));
        }

        DetectionRange = detectionRange;
        AttackRange = attackRange;
        this.attackDuration = attackDuration;
        this.recoveryDuration = recoveryDuration;
        State = EnemyState.Idle;
    }

    public float DetectionRange { get; }

    public float AttackRange { get; }

    public EnemyState State { get; private set; }

    public void ObserveDistance(float distance)
    {
        ValidateNonNegativeFinite(distance, nameof(distance));

        if (State == EnemyState.Dead)
        {
            return;
        }

        lastObservedDistance = distance;
        hasObservedDistance = true;

        switch (State)
        {
            case EnemyState.Idle:
                if (distance <= DetectionRange)
                {
                    State = EnemyState.Pursue;
                }
                break;
            case EnemyState.Pursue:
                if (distance > DetectionRange)
                {
                    State = EnemyState.Idle;
                }
                break;
            case EnemyState.Hit:
                State = distance <= DetectionRange ? EnemyState.Pursue : EnemyState.Idle;
                break;
        }
    }

    public bool BeginAttack()
    {
        if (State != EnemyState.Pursue || !hasObservedDistance || lastObservedDistance > AttackRange)
        {
            return false;
        }

        State = EnemyState.Attack;
        attackRemaining = attackDuration;
        return true;
    }

    public void ReceiveHit()
    {
        if (State == EnemyState.Dead)
        {
            return;
        }

        attackRemaining = 0f;
        recoveryRemaining = 0f;
        State = EnemyState.Hit;
    }

    public void MarkDead()
    {
        attackRemaining = 0f;
        recoveryRemaining = 0f;
        State = EnemyState.Dead;
    }

    public void Tick(float deltaTime)
    {
        ValidateNonNegativeFinite(deltaTime, nameof(deltaTime));

        if (State == EnemyState.Dead)
        {
            return;
        }

        if (State == EnemyState.Attack)
        {
            if (deltaTime < attackRemaining)
            {
                attackRemaining -= deltaTime;
                return;
            }

            deltaTime -= attackRemaining;
            attackRemaining = 0f;
            recoveryRemaining = recoveryDuration;
            State = EnemyState.Recovery;
        }

        if (State == EnemyState.Recovery)
        {
            if (deltaTime < recoveryRemaining)
            {
                recoveryRemaining -= deltaTime;
                return;
            }

            recoveryRemaining = 0f;
            State = EnemyState.Pursue;
        }
    }

    private static void ValidatePositiveFinite(float value, string parameterName)
    {
        if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    private static void ValidateNonNegativeFinite(float value, string parameterName)
    {
        if (value < 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
