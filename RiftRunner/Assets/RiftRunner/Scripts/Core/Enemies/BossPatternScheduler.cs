using System;

namespace RiftRunner.Enemies
{
public enum BossAttackPattern
{
    Slam,
    Volley,
    HazardPulse
}

public sealed class BossPatternScheduler
{
    private static readonly BossAttackPattern[] phaseOne =
    {
        BossAttackPattern.Slam
    };

    private static readonly BossAttackPattern[] phaseTwo =
    {
        BossAttackPattern.Volley,
        BossAttackPattern.Slam,
        BossAttackPattern.HazardPulse,
        BossAttackPattern.Volley
    };

    private static readonly BossAttackPattern[] phaseThree =
    {
        BossAttackPattern.Slam,
        BossAttackPattern.Volley,
        BossAttackPattern.HazardPulse,
        BossAttackPattern.Volley,
        BossAttackPattern.Slam,
        BossAttackPattern.HazardPulse
    };

    private BossPhase currentPhase = (BossPhase)(-1);
    private int index;

    public BossAttackPattern Next(BossPhase phase)
    {
        if (!Enum.IsDefined(typeof(BossPhase), phase))
        {
            throw new ArgumentOutOfRangeException(nameof(phase));
        }

        if (phase != currentPhase)
        {
            currentPhase = phase;
            index = 0;
        }

        BossAttackPattern[] sequence = GetSequence(phase);
        BossAttackPattern pattern = sequence[index];
        index = (index + 1) % sequence.Length;
        return pattern;
    }

    private static BossAttackPattern[] GetSequence(BossPhase phase)
    {
        switch (phase)
        {
            case BossPhase.PhaseOne:
                return phaseOne;
            case BossPhase.PhaseTwo:
                return phaseTwo;
            case BossPhase.PhaseThree:
                return phaseThree;
            default:
                throw new ArgumentOutOfRangeException(nameof(phase));
        }
    }
}
}
