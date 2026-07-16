using System;
using UnityEngine;

namespace RiftRunner.Combat
{
[DisallowMultipleComponent]
public sealed class DamageableBehaviour : MonoBehaviour, IDamageable
{
    [SerializeField] private float maximumHealth = 100f;
    [SerializeField] private float invulnerabilityDuration = 0.12f;

    private HealthModel health;
    private bool deathRaised;

    public event Action<DamageInfo> Damaged;
    public event Action<float, float> HealthChanged;
    public event Action Died;

    public float CurrentHealth
    {
        get
        {
            EnsureInitialized();
            return health.CurrentHealth;
        }
    }

    public float MaximumHealth
    {
        get
        {
            EnsureInitialized();
            return health.MaxHealth;
        }
    }

    public bool IsAlive
    {
        get
        {
            EnsureInitialized();
            return !health.IsDead;
        }
    }

    public void Configure(float configuredMaximumHealth, float configuredInvulnerabilityDuration)
    {
        health = new HealthModel(
            configuredMaximumHealth,
            configuredInvulnerabilityDuration);
        maximumHealth = configuredMaximumHealth;
        invulnerabilityDuration = configuredInvulnerabilityDuration;
        deathRaised = false;
    }

    public bool ApplyDamage(DamageInfo damage)
    {
        EnsureInitialized();
        if (!health.Apply(damage))
        {
            return false;
        }

        Damaged?.Invoke(damage);
        HealthChanged?.Invoke(health.CurrentHealth, health.MaxHealth);
        if (health.IsDead && !deathRaised)
        {
            deathRaised = true;
            Died?.Invoke();
        }

        return true;
    }

    public void Heal(float amount)
    {
        EnsureInitialized();
        float before = health.CurrentHealth;
        health.Heal(amount);
        if (health.CurrentHealth != before)
        {
            HealthChanged?.Invoke(health.CurrentHealth, health.MaxHealth);
        }
    }

    public void ResetHealth()
    {
        health = new HealthModel(maximumHealth, invulnerabilityDuration);
        deathRaised = false;
        HealthChanged?.Invoke(health.CurrentHealth, health.MaxHealth);
    }

    public void Tick(float deltaTime)
    {
        EnsureInitialized();
        health.Tick(deltaTime);
    }

    private void Update()
    {
        Tick(Time.deltaTime);
    }

    private void EnsureInitialized()
    {
        if (health == null)
        {
            health = new HealthModel(maximumHealth, invulnerabilityDuration);
        }
    }
}
}
