using System;
using UnityEngine;

namespace RiftRunner.Combat
{
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public sealed class Projectile2D : MonoBehaviour
{
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Collider2D projectileCollider;

    private DamageInfo damage;
    private Transform owner;
    private Action<Projectile2D> returnToPool;
    private float lifetimeRemaining;
    private bool activeProjectile;
    private bool damageAttempted;

    public bool IsActive
    {
        get { return activeProjectile; }
    }

    public void Configure(Rigidbody2D configuredBody, Collider2D configuredCollider)
    {
        if (configuredBody == null)
        {
            throw new ArgumentNullException(nameof(configuredBody));
        }

        if (configuredCollider == null)
        {
            throw new ArgumentNullException(nameof(configuredCollider));
        }

        body = configuredBody;
        projectileCollider = configuredCollider;
        projectileCollider.isTrigger = true;
    }

    public void Launch(
        Vector2 position,
        Vector2 direction,
        float speed,
        DamageInfo configuredDamage,
        float lifetime,
        Transform configuredOwner,
        Action<Projectile2D> configuredReturnToPool)
    {
        EnsureConfigured();
        ValidateFinite(position, nameof(position));
        ValidateFinite(direction, nameof(direction));
        if (direction.sqrMagnitude <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(direction));
        }

        ValidatePositive(speed, nameof(speed));
        ValidatePositive(lifetime, nameof(lifetime));
        if (configuredOwner == null)
        {
            throw new ArgumentNullException(nameof(configuredOwner));
        }

        DamageInfo validatedDamage = new DamageInfo(
            configuredDamage.Amount,
            configuredDamage.Kind);
        if (activeProjectile)
        {
            throw new InvalidOperationException("Cannot launch an active projectile twice.");
        }

        transform.position = position;
        damage = validatedDamage;
        owner = configuredOwner;
        returnToPool = configuredReturnToPool;
        lifetimeRemaining = lifetime;
        damageAttempted = false;
        activeProjectile = true;
        projectileCollider.enabled = true;
        gameObject.SetActive(true);
        body.velocity = direction.normalized * speed;
    }

    public bool TryHit(IDamageable target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (!activeProjectile || damageAttempted)
        {
            return false;
        }

        damageAttempted = true;
        bool accepted = target.ApplyDamage(damage);
        Despawn();
        return accepted;
    }

    public bool Despawn()
    {
        if (!activeProjectile)
        {
            return false;
        }

        activeProjectile = false;
        lifetimeRemaining = 0f;
        if (body != null)
        {
            body.velocity = Vector2.zero;
        }

        if (projectileCollider != null)
        {
            projectileCollider.enabled = false;
        }

        Action<Projectile2D> release = returnToPool;
        returnToPool = null;
        if (release != null)
        {
            release(this);
        }
        else
        {
            gameObject.SetActive(false);
        }

        return true;
    }

    private void Update()
    {
        if (!activeProjectile)
        {
            return;
        }

        lifetimeRemaining -= Time.deltaTime;
        if (lifetimeRemaining <= 0f)
        {
            Despawn();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!activeProjectile || other == null || IsOwnedCollider(other.transform))
        {
            return;
        }

        MonoBehaviour[] behaviours = other.GetComponentsInParent<MonoBehaviour>();
        for (int index = 0; index < behaviours.Length; index++)
        {
            IDamageable target = behaviours[index] as IDamageable;
            if (target != null)
            {
                TryHit(target);
                return;
            }
        }

        Despawn();
    }

    private bool IsOwnedCollider(Transform candidate)
    {
        return owner != null &&
            (candidate == owner || candidate.IsChildOf(owner));
    }

    private void EnsureConfigured()
    {
        if (body == null || projectileCollider == null)
        {
            throw new InvalidOperationException(
                "Projectile2D requires explicitly configured body and collider dependencies.");
        }
    }

    private static void ValidatePositive(float value, string parameterName)
    {
        if (value <= 0f || float.IsNaN(value) || float.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    private static void ValidateFinite(Vector2 value, string parameterName)
    {
        if (float.IsNaN(value.x) || float.IsInfinity(value.x) ||
            float.IsNaN(value.y) || float.IsInfinity(value.y))
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
}
