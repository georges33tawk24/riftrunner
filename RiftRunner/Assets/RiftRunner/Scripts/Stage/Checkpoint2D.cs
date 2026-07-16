using System;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class Checkpoint2D : MonoBehaviour
{
    [SerializeField] private string stableId;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private StageController stage;

    public string StableId
    {
        get
        {
            EnsureAuthored();
            return stableId;
        }
    }

    public Vector3 SpawnPosition
    {
        get
        {
            EnsureAuthored();
            return spawnPoint.position;
        }
    }

    public void Configure(string configuredStableId, Transform configuredSpawnPoint)
    {
        if (string.IsNullOrWhiteSpace(configuredStableId))
        {
            throw new ArgumentException("Checkpoint id is required.", nameof(configuredStableId));
        }

        stableId = configuredStableId;
        spawnPoint = configuredSpawnPoint != null
            ? configuredSpawnPoint
            : throw new ArgumentNullException(nameof(configuredSpawnPoint));
    }

    public void Bind(StageController configuredStage)
    {
        stage = configuredStage != null
            ? configuredStage
            : throw new ArgumentNullException(nameof(configuredStage));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (stage != null && stage.IsPlayerCollider(other))
        {
            stage.ActivateCheckpoint(StableId);
        }
    }

    private void EnsureAuthored()
    {
        if (string.IsNullOrWhiteSpace(stableId) || spawnPoint == null)
        {
            throw new InvalidOperationException(
                "Checkpoint2D requires an explicit id and spawn point.");
        }
    }
}
}
