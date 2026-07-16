using System;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class FragmentPickup2D : MonoBehaviour
{
    [SerializeField] private string stableId;
    [SerializeField] private StageController stage;

    public void Configure(string configuredStableId)
    {
        if (string.IsNullOrWhiteSpace(configuredStableId))
        {
            throw new ArgumentException("A fragment id is required.", nameof(configuredStableId));
        }

        stableId = configuredStableId;
    }

    public void Bind(StageController configuredStage)
    {
        stage = configuredStage != null
            ? configuredStage
            : throw new ArgumentNullException(nameof(configuredStage));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (stage != null && stage.IsPlayerCollider(other) && stage.CollectFragment(stableId))
        {
            gameObject.SetActive(false);
        }
    }
}
}
