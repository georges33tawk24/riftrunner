using System;
using System.Collections.Generic;

namespace RiftRunner.Enemies
{
public static class EnemyRosterPlanner
{
    public static IReadOnlyList<EnemyProfile> CreateComposition(
        int stageDifficulty,
        int encounterIndex,
        int requestedEnemyCount)
    {
        if (stageDifficulty < 1 || stageDifficulty > EnemyProfiles.All.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(stageDifficulty));
        }

        if (encounterIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(encounterIndex));
        }

        if (requestedEnemyCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(requestedEnemyCount));
        }

        int count = Math.Min(requestedEnemyCount, stageDifficulty);
        var composition = new List<EnemyProfile>(count);
        for (int index = 0; index < count; index++)
        {
            int profileIndex = (encounterIndex + index) % stageDifficulty;
            composition.Add(EnemyProfiles.All[profileIndex]);
        }

        return composition;
    }
}
}
