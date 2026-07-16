using System;
using System.Collections.Generic;
using UnityEngine;

namespace RiftRunner.Combat
{
[DisallowMultipleComponent]
public sealed class TargetingSensor2D : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [SerializeField] private float range = 9f;
    [SerializeField] private List<Targetable2D> registeredTargets = new List<Targetable2D>();

    public IReadOnlyList<string> CandidateIds
    {
        get
        {
            List<Targetable2D> sorted = GetSortedTargets();
            List<string> ids = new List<string>(sorted.Count);
            for (int index = 0; index < sorted.Count; index++)
            {
                ids.Add(sorted[index].StableId);
            }

            return ids;
        }
    }

    public void Configure(Transform configuredOrigin, float configuredRange)
    {
        if (configuredOrigin == null)
        {
            throw new ArgumentNullException(nameof(configuredOrigin));
        }

        if (configuredRange <= 0f || float.IsNaN(configuredRange) || float.IsInfinity(configuredRange))
        {
            throw new ArgumentOutOfRangeException(nameof(configuredRange));
        }

        origin = configuredOrigin;
        range = configuredRange;
    }

    public void Register(Targetable2D target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        string id = target.StableId;
        for (int index = 0; index < registeredTargets.Count; index++)
        {
            Targetable2D existing = registeredTargets[index];
            if (existing == target)
            {
                return;
            }

            if (existing != null && string.Equals(existing.StableId, id, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Duplicate stable target id: " + id);
            }
        }

        registeredTargets.Add(target);
    }

    public bool Unregister(Targetable2D target)
    {
        return target != null && registeredTargets.Remove(target);
    }

    public Targetable2D Select(float facing)
    {
        EnsureConfigured();
        if (float.IsNaN(facing) || float.IsInfinity(facing) || facing == 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(facing));
        }

        List<Targetable2D> sorted = GetSortedTargets();
        List<TargetCandidate> candidates = new List<TargetCandidate>(sorted.Count);
        for (int index = 0; index < sorted.Count; index++)
        {
            candidates.Add(sorted[index].CreateCandidate());
        }

        Vector3 originPosition = origin.position;
        TargetCandidate selected = TargetSelector.Select(
            new Float2(originPosition.x, originPosition.y),
            new Float2(facing < 0f ? -1f : 1f, 0f),
            range,
            candidates);
        if (selected == null)
        {
            return null;
        }

        for (int index = 0; index < sorted.Count; index++)
        {
            if (string.Equals(sorted[index].StableId, selected.Id, StringComparison.Ordinal))
            {
                return sorted[index];
            }
        }

        return null;
    }

    private List<Targetable2D> GetSortedTargets()
    {
        List<Targetable2D> sorted = new List<Targetable2D>();
        for (int index = 0; index < registeredTargets.Count; index++)
        {
            Targetable2D target = registeredTargets[index];
            if (target != null)
            {
                sorted.Add(target);
            }
        }

        sorted.Sort(delegate(Targetable2D left, Targetable2D right)
        {
            return string.CompareOrdinal(left.StableId, right.StableId);
        });
        return sorted;
    }

    private void EnsureConfigured()
    {
        if (origin == null)
        {
            throw new InvalidOperationException(
                "TargetingSensor2D requires an explicitly configured origin.");
        }
    }
}
}
