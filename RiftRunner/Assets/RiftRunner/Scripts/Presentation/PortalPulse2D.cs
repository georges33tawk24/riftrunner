using System;
using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class PortalPulse2D : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float speed = 2.4f;
    private Color baseColor;

    public void Configure(SpriteRenderer configuredRenderer)
    {
        spriteRenderer = configuredRenderer != null
            ? configuredRenderer
            : throw new ArgumentNullException(nameof(configuredRenderer));
        baseColor = spriteRenderer.color;
    }

    private void Update()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * speed);
        spriteRenderer.color = new Color(
            Mathf.Lerp(baseColor.r, 0.35f, pulse),
            Mathf.Lerp(baseColor.g, 0.9f, pulse),
            1f,
            Mathf.Lerp(0.5f, baseColor.a, pulse));
    }
}
}
