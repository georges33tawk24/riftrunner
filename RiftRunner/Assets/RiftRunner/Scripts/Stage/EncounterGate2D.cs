using System;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class EncounterGate2D : MonoBehaviour
{
    [SerializeField] private string stableId;
    [SerializeField] private DamageableBehaviour[] enemies = Array.Empty<DamageableBehaviour>();
    [SerializeField] private Collider2D[] barriers = Array.Empty<Collider2D>();
    [SerializeField] private StageController stage;

    private bool subscribed;

    public event Action Unlocked;

    public string StableId
    {
        get
        {
            EnsureAuthored();
            return stableId;
        }
    }

    public bool IsLocked { get; private set; } = true;

    public void Configure(
        string configuredStableId,
        DamageableBehaviour[] configuredEnemies,
        Collider2D[] configuredBarriers)
    {
        if (string.IsNullOrWhiteSpace(configuredStableId))
        {
            throw new ArgumentException("Encounter id is required.", nameof(configuredStableId));
        }

        if (configuredEnemies == null || configuredEnemies.Length == 0)
        {
            throw new ArgumentException("An encounter requires at least one enemy.", nameof(configuredEnemies));
        }

        if (configuredBarriers == null)
        {
            throw new ArgumentNullException(nameof(configuredBarriers));
        }

        for (int index = 0; index < configuredEnemies.Length; index++)
        {
            if (configuredEnemies[index] == null)
            {
                throw new ArgumentException("Encounter enemies cannot contain null.", nameof(configuredEnemies));
            }
        }

        for (int index = 0; index < configuredBarriers.Length; index++)
        {
            if (configuredBarriers[index] == null)
            {
                throw new ArgumentException("Encounter barriers cannot contain null.", nameof(configuredBarriers));
            }
        }

        Unsubscribe();
        stableId = configuredStableId;
        enemies = (DamageableBehaviour[])configuredEnemies.Clone();
        barriers = (Collider2D[])configuredBarriers.Clone();
        IsLocked = true;
        SetBarriers(true);
    }

    public void Bind(StageController configuredStage)
    {
        stage = configuredStage != null
            ? configuredStage
            : throw new ArgumentNullException(nameof(configuredStage));
        Subscribe();
        EvaluateCompletion();
    }

    private void OnEnable()
    {
        Subscribe();
        if (stage != null)
        {
            EvaluateCompletion();
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void OnEnemyDied()
    {
        EvaluateCompletion();
    }

    private void EvaluateCompletion()
    {
        if (!IsLocked || stage == null)
        {
            return;
        }

        for (int index = 0; index < enemies.Length; index++)
        {
            if (enemies[index].IsAlive)
            {
                return;
            }
        }

        IsLocked = false;
        SetBarriers(false);
        stage.CompleteEncounter(StableId);
        Unlocked?.Invoke();
    }

    private void SetBarriers(bool enabled)
    {
        for (int index = 0; index < barriers.Length; index++)
        {
            if (barriers[index] != null)
            {
                barriers[index].enabled = enabled;
            }
        }
    }

    private void Subscribe()
    {
        if (subscribed || enemies == null)
        {
            return;
        }

        for (int index = 0; index < enemies.Length; index++)
        {
            if (enemies[index] != null)
            {
                enemies[index].Died += OnEnemyDied;
            }
        }

        subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!subscribed)
        {
            return;
        }

        for (int index = 0; index < enemies.Length; index++)
        {
            if (enemies[index] != null)
            {
                enemies[index].Died -= OnEnemyDied;
            }
        }

        subscribed = false;
    }

    private void EnsureAuthored()
    {
        if (string.IsNullOrWhiteSpace(stableId) || enemies == null || enemies.Length == 0)
        {
            throw new InvalidOperationException(
                "EncounterGate2D requires an explicit id and enemy list.");
        }
    }
}
}
