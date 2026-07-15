using System;
using System.Collections.Generic;

namespace RiftRunner.Combat
{
public static class TargetSelector
{
    public static TargetCandidate Select(
        Float2 origin,
        Float2 forward,
        float range,
        IReadOnlyList<TargetCandidate> candidates)
    {
        if (range <= 0f || float.IsNaN(range) || float.IsInfinity(range))
        {
            throw new ArgumentOutOfRangeException(nameof(range));
        }

        if (candidates == null)
        {
            throw new ArgumentNullException(nameof(candidates));
        }

        double forwardLengthSquared = ((double)forward.X * forward.X) + ((double)forward.Y * forward.Y);
        if (forwardLengthSquared == 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(forward));
        }

        double rangeSquared = (double)range * range;
        TargetCandidate selected = null;
        double bestScore = double.PositiveInfinity;

        for (int index = 0; index < candidates.Count; index++)
        {
            TargetCandidate candidate = candidates[index];
            if (candidate == null || !candidate.IsTargetable || !candidate.IsAlive)
            {
                continue;
            }

            double offsetX = candidate.Position.X - origin.X;
            double offsetY = candidate.Position.Y - origin.Y;
            double distanceSquared = (offsetX * offsetX) + (offsetY * offsetY);
            if (distanceSquared > rangeSquared)
            {
                continue;
            }

            double facingDot = (forward.X * offsetX) + (forward.Y * offsetY);
            double rearPenalty = facingDot < 0d ? rangeSquared : 0d;
            double score = distanceSquared + rearPenalty;
            if (score < bestScore ||
                (score == bestScore && string.CompareOrdinal(candidate.Id, selected.Id) < 0))
            {
                bestScore = score;
                selected = candidate;
            }
        }

        return selected;
    }
}
}
