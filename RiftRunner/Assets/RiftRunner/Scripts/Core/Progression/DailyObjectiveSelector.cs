using System;
using System.Collections.Generic;
using System.Globalization;

namespace RiftRunner.Progression
{
public enum DailyObjectiveKind
{
    CompleteStage,
    EarnThreeRating,
    CollectFragment
}

public sealed class DailyObjective : IEquatable<DailyObjective>
{
    public DailyObjective(DailyObjectiveKind kind, int stageNumber)
    {
        if (!Enum.IsDefined(typeof(DailyObjectiveKind), kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        ProgressionValidation.ValidateStageNumber(stageNumber, nameof(stageNumber));
        Kind = kind;
        StageNumber = stageNumber;
    }

    public DailyObjectiveKind Kind { get; private set; }
    public int StageNumber { get; private set; }

    public bool Equals(DailyObjective other)
    {
        return other != null && Kind == other.Kind && StageNumber == other.StageNumber;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as DailyObjective);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return ((int)Kind * 397) ^ StageNumber;
        }
    }
}

public sealed class DailyObjectiveSelector
{
    private readonly int seed;

    public DailyObjectiveSelector(int seed)
    {
        this.seed = seed;
    }

    public IReadOnlyList<DailyObjective> Select(string dailyDate, IEnumerable<int> completedStages)
    {
        if (!ProgressionValidation.IsIsoDate(dailyDate))
        {
            throw new ArgumentException("Daily dates must use the yyyy-MM-dd format.", nameof(dailyDate));
        }

        if (completedStages == null)
        {
            throw new ArgumentNullException(nameof(completedStages));
        }

        var completed = new HashSet<int>();
        foreach (int stageNumber in completedStages)
        {
            ProgressionValidation.ValidateStageNumber(stageNumber, nameof(completedStages));
            completed.Add(stageNumber);
        }

        if (completed.Count == 0)
        {
            throw new ArgumentException("At least one completed stage is required.", nameof(completedStages));
        }

        var candidates = new List<DailyObjective>();
        for (int stageNumber = 1; stageNumber <= PlayerProgressData.StageCount; stageNumber++)
        {
            if (!completed.Contains(stageNumber))
            {
                continue;
            }

            candidates.Add(new DailyObjective(DailyObjectiveKind.CompleteStage, stageNumber));
            candidates.Add(new DailyObjective(DailyObjectiveKind.EarnThreeRating, stageNumber));
            candidates.Add(new DailyObjective(DailyObjectiveKind.CollectFragment, stageNumber));
        }

        var random = new DeterministicRandom(CombineSeed(seed, dailyDate, completed));
        for (int index = candidates.Count - 1; index > 0; index--)
        {
            int swapIndex = random.Next(index + 1);
            DailyObjective swapped = candidates[index];
            candidates[index] = candidates[swapIndex];
            candidates[swapIndex] = swapped;
        }

        DailyObjective[] selected = new DailyObjective[3];
        candidates.CopyTo(0, selected, 0, selected.Length);
        return Array.AsReadOnly(selected);
    }

    private static uint CombineSeed(int selectorSeed, string dailyDate, HashSet<int> completedStages)
    {
        unchecked
        {
            uint value = (uint)selectorSeed;
            for (int index = 0; index < dailyDate.Length; index++)
            {
                value = (value * 16777619u) ^ dailyDate[index];
            }

            for (int stageNumber = 1; stageNumber <= PlayerProgressData.StageCount; stageNumber++)
            {
                if (completedStages.Contains(stageNumber))
                {
                    value = (value * 16777619u) ^ (uint)stageNumber;
                }
            }

            return value;
        }
    }

    private sealed class DeterministicRandom
    {
        private uint state;

        public DeterministicRandom(uint seed)
        {
            state = seed == 0u ? 0x6D2B79F5u : seed;
        }

        public int Next(int exclusiveUpperBound)
        {
            if (exclusiveUpperBound <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveUpperBound));
            }

            uint value = state;
            value ^= value << 13;
            value ^= value >> 17;
            value ^= value << 5;
            state = value;
            return (int)(value % (uint)exclusiveUpperBound);
        }
    }
}

internal static class ProgressionValidation
{
    public static void ValidateStageNumber(int stageNumber, string parameterName)
    {
        if (stageNumber < 1 || stageNumber > PlayerProgressData.StageCount)
        {
            throw new ArgumentOutOfRangeException(parameterName);
        }
    }

    public static bool IsIsoDate(string value)
    {
        DateTime parsedDate;
        return value != null && DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out parsedDate);
    }
}
}
