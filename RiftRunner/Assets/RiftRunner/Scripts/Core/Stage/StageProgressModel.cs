using System;
using System.Collections.Generic;

namespace RiftRunner.Stage
{
public sealed class StageProgressModel
{
    private readonly List<string> checkpointIds;
    private readonly HashSet<string> encounterIds;
    private readonly HashSet<string> completedEncounterIds;
    private readonly HashSet<string> fragmentIds;
    private readonly HashSet<string> collectedFragmentIds;
    private int latestCheckpointIndex;

    public StageProgressModel(
        IEnumerable<string> checkpointIds,
        IEnumerable<string> encounterIds,
        IEnumerable<string> fragmentIds)
    {
        this.checkpointIds = CopyUniqueIdentifiers(checkpointIds, nameof(checkpointIds), true);
        this.encounterIds = new HashSet<string>(
            CopyUniqueIdentifiers(encounterIds, nameof(encounterIds), false),
            StringComparer.Ordinal);
        this.fragmentIds = new HashSet<string>(
            CopyUniqueIdentifiers(fragmentIds, nameof(fragmentIds), false),
            StringComparer.Ordinal);
        completedEncounterIds = new HashSet<string>(StringComparer.Ordinal);
        collectedFragmentIds = new HashSet<string>(StringComparer.Ordinal);
        latestCheckpointIndex = 0;
    }

    public string RespawnCheckpointId
    {
        get { return checkpointIds[latestCheckpointIndex]; }
    }

    public string LatestCheckpointId
    {
        get { return RespawnCheckpointId; }
    }

    public int CompletedEncounterCount
    {
        get { return completedEncounterIds.Count; }
    }

    public int CollectedFragmentCount
    {
        get { return collectedFragmentIds.Count; }
    }

    public bool IsVictory { get; private set; }
    public bool IsDefeated { get; private set; }

    public bool CanExit
    {
        get { return !IsVictory && !IsDefeated && completedEncounterIds.Count == encounterIds.Count; }
    }

    public void ReachCheckpoint(string checkpointId)
    {
        EnsureActive();
        int checkpointIndex = FindCheckpointIndex(checkpointId);
        if (checkpointIndex > latestCheckpointIndex + 1)
        {
            throw new ArgumentException("Checkpoints must be reached in authored order.", nameof(checkpointId));
        }

        if (checkpointIndex > latestCheckpointIndex)
        {
            latestCheckpointIndex = checkpointIndex;
        }
    }

    public void CompleteEncounter(string encounterId)
    {
        EnsureActive();
        ValidateKnownIdentifier(encounterId, encounterIds, nameof(encounterId), "encounter");
        completedEncounterIds.Add(encounterId);
    }

    public void CollectFragment(string fragmentId)
    {
        EnsureActive();
        ValidateKnownIdentifier(fragmentId, fragmentIds, nameof(fragmentId), "fragment");
        collectedFragmentIds.Add(fragmentId);
    }

    public bool HasCollectedFragment(string fragmentId)
    {
        ValidateKnownIdentifier(fragmentId, fragmentIds, nameof(fragmentId), "fragment");
        return collectedFragmentIds.Contains(fragmentId);
    }

    public bool TryExit()
    {
        if (!CanExit)
        {
            return false;
        }

        IsVictory = true;
        return true;
    }

    public void MarkVictory()
    {
        if (!TryExit())
        {
            throw new InvalidOperationException("Victory requires an active stage with all encounters complete.");
        }
    }

    public void MarkDefeated()
    {
        if (IsVictory)
        {
            throw new InvalidOperationException("A victorious stage cannot be defeated.");
        }

        IsDefeated = true;
    }

    private static List<string> CopyUniqueIdentifiers(
        IEnumerable<string> identifiers,
        string parameterName,
        bool requireAtLeastOne)
    {
        if (identifiers == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        var copiedIdentifiers = new List<string>();
        var uniqueIdentifiers = new HashSet<string>(StringComparer.Ordinal);
        foreach (string identifier in identifiers)
        {
            ValidateIdentifier(identifier, parameterName);
            if (!uniqueIdentifiers.Add(identifier))
            {
                throw new ArgumentException("Identifiers must be unique.", parameterName);
            }

            copiedIdentifiers.Add(identifier);
        }

        if (requireAtLeastOne && copiedIdentifiers.Count == 0)
        {
            throw new ArgumentException("At least one checkpoint identifier is required.", parameterName);
        }

        return copiedIdentifiers;
    }

    private int FindCheckpointIndex(string checkpointId)
    {
        ValidateIdentifier(checkpointId, nameof(checkpointId));
        for (int index = 0; index < checkpointIds.Count; index++)
        {
            if (string.Equals(checkpointIds[index], checkpointId, StringComparison.Ordinal))
            {
                return index;
            }
        }

        throw new ArgumentException("Checkpoint identifier is not configured for this stage.", nameof(checkpointId));
    }

    private static void ValidateKnownIdentifier(
        string identifier,
        HashSet<string> configuredIdentifiers,
        string parameterName,
        string identifierKind)
    {
        ValidateIdentifier(identifier, parameterName);
        if (!configuredIdentifiers.Contains(identifier))
        {
            throw new ArgumentException(identifierKind + " identifier is not configured for this stage.", parameterName);
        }
    }

    private static void ValidateIdentifier(string identifier, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            throw new ArgumentException("Identifiers must be non-empty.", parameterName);
        }
    }

    private void EnsureActive()
    {
        if (IsVictory || IsDefeated)
        {
            throw new InvalidOperationException("Stage progress cannot change after a terminal transition.");
        }
    }
}
}
