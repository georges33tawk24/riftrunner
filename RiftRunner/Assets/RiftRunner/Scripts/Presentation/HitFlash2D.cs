using System;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class HitFlash2D : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private DamageableBehaviour damageable;
    [SerializeField] private float duration = 0.1f;

    private Color baseColor = Color.white;
    private float remaining;

    public void Configure(SpriteRenderer configuredRenderer, DamageableBehaviour configuredDamageable)
    {
        spriteRenderer = configuredRenderer != null
            ? configuredRenderer
            : throw new ArgumentNullException(nameof(configuredRenderer));
        damageable = configuredDamageable != null
            ? configuredDamageable
            : throw new ArgumentNullException(nameof(configuredDamageable));
        baseColor = spriteRenderer.color;
        Subscribe();
    }

    private void Update()
    {
        if (remaining <= 0f)
        {
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f && spriteRenderer != null)
        {
            spriteRenderer.color = baseColor;
        }
    }

    private void OnDamaged(DamageInfo damage)
    {
        remaining = duration;
        spriteRenderer.color = new Color(1f, 0.3f, 0.38f, baseColor.a);
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (damageable != null)
        {
            damageable.Damaged -= OnDamaged;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = baseColor;
        }
    }

    private void Subscribe()
    {
        if (damageable != null)
        {
            damageable.Damaged -= OnDamaged;
            damageable.Damaged += OnDamaged;
        }
    }
}
}
