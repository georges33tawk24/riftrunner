using System;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class Hazard2D : MonoBehaviour
{
    [SerializeField] private StageController stage;
    [SerializeField] private float damageAmount = 25f;
    [SerializeField] private DamageKind damageKind = DamageKind.Explosive;

    public void Configure(
        StageController configuredStage,
        float configuredDamage,
        DamageKind configuredDamageKind)
    {
        if (configuredStage == null)
        {
            throw new ArgumentNullException(nameof(configuredStage));
        }

        new DamageInfo(configuredDamage, configuredDamageKind);
        stage = configuredStage;
        damageAmount = configuredDamage;
        damageKind = configuredDamageKind;
    }

    public bool TriggerPlayer()
    {
        if (stage == null)
        {
            throw new InvalidOperationException(
                "Hazard2D requires an explicitly configured StageController.");
        }

        return stage.ApplyHazardAndRespawn(new DamageInfo(damageAmount, damageKind));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (stage != null && stage.IsPlayerCollider(other))
        {
            TriggerPlayer();
        }
    }
}
}
