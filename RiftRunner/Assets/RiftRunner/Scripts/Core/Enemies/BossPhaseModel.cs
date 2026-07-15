using System;

namespace RiftRunner.Enemies
{
public enum BossPhase
{
    PhaseOne,
    PhaseTwo,
    PhaseThree
}

public sealed class BossPhaseModel
{
    public BossPhase Phase { get; private set; }

    public void Update(float healthFraction)
    {
        if (healthFraction < 0f || healthFraction > 1f || float.IsNaN(healthFraction) || float.IsInfinity(healthFraction))
        {
            throw new ArgumentOutOfRangeException(nameof(healthFraction));
        }

        BossPhase nextPhase = BossPhase.PhaseOne;
        if (healthFraction < 0.4f)
        {
            nextPhase = BossPhase.PhaseThree;
        }
        else if (healthFraction < 0.7f)
        {
            nextPhase = BossPhase.PhaseTwo;
        }

        if (nextPhase > Phase)
        {
            Phase = nextPhase;
        }
    }
}
}
