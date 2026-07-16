using System;
using System.Collections.Generic;
using RiftRunner.Combat;
using UnityEngine;

namespace RiftRunner.Stage
{
[DisallowMultipleComponent]
public sealed class StageController : MonoBehaviour
{
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Rigidbody2D playerBody;
    [SerializeField] private DamageableBehaviour playerHealth;
    [SerializeField] private Checkpoint2D[] checkpoints = Array.Empty<Checkpoint2D>();
    [SerializeField] private EncounterGate2D[] encounters = Array.Empty<EncounterGate2D>();
    [SerializeField] private string[] fragmentIds = Array.Empty<string>();

    private readonly Dictionary<string, Checkpoint2D> checkpointsById =
        new Dictionary<string, Checkpoint2D>(StringComparer.Ordinal);
    private readonly HashSet<string> completedEncounters =
        new HashSet<string>(StringComparer.Ordinal);
    private StageProgressModel progress;
    private bool respawning;

    public event Action<string> CheckpointReached;
    public event Action<string> EncounterCompleted;
    public event Action Respawned;
    public event Action Victory;
    public event Action Defeated;

    public bool CanExit
    {
        get
        {
            EnsureConfigured();
            return progress.CanExit;
        }
    }

    public int CollectedFragmentCount
    {
        get
        {
            EnsureConfigured();
            return progress.CollectedFragmentCount;
        }
    }

    public void Configure(
        Transform configuredPlayerRoot,
        Rigidbody2D configuredPlayerBody,
        DamageableBehaviour configuredPlayerHealth,
        Checkpoint2D[] configuredCheckpoints,
        EncounterGate2D[] configuredEncounters,
        string[] configuredFragmentIds)
    {
        if (configuredPlayerRoot == null)
        {
            throw new ArgumentNullException(nameof(configuredPlayerRoot));
        }

        if (configuredPlayerBody == null)
        {
            throw new ArgumentNullException(nameof(configuredPlayerBody));
        }

        if (configuredPlayerHealth == null)
        {
            throw new ArgumentNullException(nameof(configuredPlayerHealth));
        }

        if (configuredCheckpoints == null || configuredCheckpoints.Length == 0)
        {
            throw new ArgumentException("At least one checkpoint is required.", nameof(configuredCheckpoints));
        }

        if (configuredEncounters == null)
        {
            throw new ArgumentNullException(nameof(configuredEncounters));
        }

        if (configuredFragmentIds == null)
        {
            throw new ArgumentNullException(nameof(configuredFragmentIds));
        }

        List<string> checkpointIds = new List<string>(configuredCheckpoints.Length);
        checkpointsById.Clear();
        for (int index = 0; index < configuredCheckpoints.Length; index++)
        {
            Checkpoint2D checkpoint = configuredCheckpoints[index];
            if (checkpoint == null)
            {
                throw new ArgumentException("Checkpoints cannot contain null.", nameof(configuredCheckpoints));
            }

            checkpointIds.Add(checkpoint.StableId);
            if (!checkpointsById.TryAdd(checkpoint.StableId, checkpoint))
            {
                throw new ArgumentException("Checkpoint ids must be unique.", nameof(configuredCheckpoints));
            }
        }

        List<string> encounterIds = new List<string>(configuredEncounters.Length);
        for (int index = 0; index < configuredEncounters.Length; index++)
        {
            EncounterGate2D encounter = configuredEncounters[index];
            if (encounter == null)
            {
                throw new ArgumentException("Encounters cannot contain null.", nameof(configuredEncounters));
            }

            encounterIds.Add(encounter.StableId);
        }

        StageProgressModel configuredProgress = new StageProgressModel(
            checkpointIds,
            encounterIds,
            configuredFragmentIds);
        UnsubscribePlayer();
        playerRoot = configuredPlayerRoot;
        playerBody = configuredPlayerBody;
        playerHealth = configuredPlayerHealth;
        checkpoints = (Checkpoint2D[])configuredCheckpoints.Clone();
        encounters = (EncounterGate2D[])configuredEncounters.Clone();
        fragmentIds = (string[])configuredFragmentIds.Clone();
        progress = configuredProgress;
        completedEncounters.Clear();
        SubscribePlayer();

        for (int index = 0; index < checkpoints.Length; index++)
        {
            checkpoints[index].Bind(this);
        }

        for (int index = 0; index < encounters.Length; index++)
        {
            encounters[index].Bind(this);
        }
    }

    public bool ActivateCheckpoint(string checkpointId)
    {
        EnsureConfigured();
        string before = progress.LatestCheckpointId;
        progress.ReachCheckpoint(checkpointId);
        bool changed = !string.Equals(before, progress.LatestCheckpointId, StringComparison.Ordinal);
        if (changed)
        {
            CheckpointReached?.Invoke(progress.LatestCheckpointId);
        }

        return changed;
    }

    public bool CompleteEncounter(string encounterId)
    {
        EnsureConfigured();
        if (!completedEncounters.Add(encounterId))
        {
            return false;
        }

        try
        {
            progress.CompleteEncounter(encounterId);
        }
        catch
        {
            completedEncounters.Remove(encounterId);
            throw;
        }

        EncounterCompleted?.Invoke(encounterId);
        return true;
    }

    public bool CollectFragment(string fragmentId)
    {
        EnsureConfigured();
        if (progress.HasCollectedFragment(fragmentId))
        {
            return false;
        }

        progress.CollectFragment(fragmentId);
        return true;
    }

    public void RequestRespawn()
    {
        EnsureConfigured();
        if (respawning || progress.IsVictory || progress.IsDefeated)
        {
            return;
        }

        respawning = true;
        try
        {
            RespawnAtLatestCheckpoint();
        }
        finally
        {
            respawning = false;
        }
    }

    public bool ApplyPlayerDamage(DamageInfo damage)
    {
        EnsureConfigured();
        return playerHealth.ApplyDamage(damage);
    }

    public bool ApplyHazardAndRespawn(DamageInfo damage)
    {
        EnsureConfigured();
        if (respawning || progress.IsVictory || progress.IsDefeated)
        {
            return false;
        }

        respawning = true;
        try
        {
            bool accepted = playerHealth.ApplyDamage(damage);
            RespawnAtLatestCheckpoint();
            return accepted;
        }
        finally
        {
            respawning = false;
        }
    }

    public bool TryExit()
    {
        EnsureConfigured();
        if (!progress.TryExit())
        {
            return false;
        }

        Victory?.Invoke();
        return true;
    }

    public void MarkDefeated()
    {
        EnsureConfigured();
        if (progress.IsDefeated)
        {
            return;
        }

        progress.MarkDefeated();
        Defeated?.Invoke();
    }

    public bool IsPlayerCollider(Collider2D candidate)
    {
        EnsureConfigured();
        return candidate != null &&
            (candidate.transform == playerRoot || candidate.transform.IsChildOf(playerRoot));
    }

    private void OnEnable()
    {
        SubscribePlayer();
    }

    private void OnDisable()
    {
        UnsubscribePlayer();
    }

    private void OnPlayerDied()
    {
        RequestRespawn();
    }

    private void RespawnAtLatestCheckpoint()
    {
        Checkpoint2D checkpoint = checkpointsById[progress.RespawnCheckpointId];
        playerBody.velocity = Vector2.zero;
        playerRoot.position = checkpoint.SpawnPosition;
        playerHealth.ResetHealth();
        Respawned?.Invoke();
    }

    private void SubscribePlayer()
    {
        if (playerHealth == null)
        {
            return;
        }

        playerHealth.Died -= OnPlayerDied;
        playerHealth.Died += OnPlayerDied;
    }

    private void UnsubscribePlayer()
    {
        if (playerHealth != null)
        {
            playerHealth.Died -= OnPlayerDied;
        }
    }

    private void EnsureConfigured()
    {
        if (progress == null || playerRoot == null || playerBody == null || playerHealth == null)
        {
            throw new InvalidOperationException(
                "StageController requires explicit player, checkpoint, and encounter configuration.");
        }
    }
}
}
