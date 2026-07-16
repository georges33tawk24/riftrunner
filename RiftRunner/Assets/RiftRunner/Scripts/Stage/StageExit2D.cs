using System;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class StageExit2D : MonoBehaviour
{
    [SerializeField] private StageController stage;
    private bool consumed;

    public void Configure(StageController configuredStage)
    {
        stage = configuredStage != null
            ? configuredStage
            : throw new ArgumentNullException(nameof(configuredStage));
        consumed = false;
    }

    public bool TryEnter()
    {
        if (stage == null)
        {
            throw new InvalidOperationException(
                "StageExit2D requires an explicitly configured StageController.");
        }

        if (consumed || !stage.TryExit())
        {
            return false;
        }

        consumed = true;
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (stage != null && stage.IsPlayerCollider(other))
        {
            TryEnter();
        }
    }
}
}
