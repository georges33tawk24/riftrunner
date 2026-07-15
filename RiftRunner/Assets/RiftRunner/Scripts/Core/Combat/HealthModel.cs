using System;

namespace RiftRunner.Combat
{
public sealed class HealthModel
{
    private readonly float invulnerabilityDuration;
    private float invulnerabilityRemaining;

    public HealthModel(float maxHealth, float invulnerabilityDuration)
    {
        ValidatePositiveFinite(maxHealth, nameof(maxHealth));
        ValidateNonNegativeFinite(invulnerabilityDuration, nameof(invulnerabilityDuration));

        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        this.invulnerabilityDuration = invulnerabilityDuration;
    }

    public float CurrentHealth { get; private set; }

    public float MaxHealth { get; }

    public bool IsInvulnerable
    {
        get { return invulnerabilityRemaining > 0f; }
    }

    public bool IsDead
    {
        get { return CurrentHealth <= 0f; }
    }

    public bool Apply(DamageInfo damage)
    {
        ValidateDamage(damage);

        if (IsDead || IsInvulnerable)
        {
            return false;
        }

        CurrentHealth = Math.Max(0f, CurrentHealth - damage.Amount);
        invulnerabilityRemaining = invulnerabilityDuration;
        return true;
    }

    public void Heal(float amount)
    {
        ValidatePositiveFinite(amount, nameof(amount));

        if (IsDead)
        {
            return;
        }

        CurrentHealth = Math.Min(MaxHealth, CurrentHealth + amount);
    }

    public void Tick(float deltaTime)
    {
        ValidateNonNegativeFinite(deltaTime, nameof(deltaTime));
        invulnerabilityRemaining = Math.Max(0f, invulnerabilityRemaining - deltaTime);
    }

    private static void ValidateDamage(DamageInfo damage)
    {
        ValidatePositiveFinite(damage.Amount, nameof(damage));

        if (!Enum.IsDefined(typeof(DamageKind), damage.Kind))
        {
            throw new ArgumentOutOfRangeException(nameof(damage));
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
