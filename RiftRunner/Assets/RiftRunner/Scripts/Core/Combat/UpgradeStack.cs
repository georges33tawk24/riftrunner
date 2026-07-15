using System;
using System.Collections.Generic;

namespace RiftRunner.Combat
{
public enum UpgradeStat
{
    Damage,
    FireRate,
    Critical,
    Coins
}

public sealed class UpgradeStack
{
    private readonly Modifier damage = new Modifier();
    private readonly Modifier fireRate = new Modifier();
    private readonly Modifier critical = new Modifier();
    private readonly Modifier coins = new Modifier();

    public float DamageMultiplier
    {
        get { return damage.Value; }
    }

    public float FireRateMultiplier
    {
        get { return fireRate.Value; }
    }

    public float CriticalMultiplier
    {
        get { return critical.Value; }
    }

    public float CoinMultiplier
    {
        get { return coins.Value; }
    }

    public void Add(UpgradeStat stat, float additiveBonus, float multiplier)
    {
        if (!Enum.IsDefined(typeof(UpgradeStat), stat))
        {
            throw new ArgumentOutOfRangeException(nameof(stat));
        }

        if (additiveBonus < 0f || float.IsNaN(additiveBonus) || float.IsInfinity(additiveBonus))
        {
            throw new ArgumentOutOfRangeException(nameof(additiveBonus));
        }

        if (multiplier <= 0f || float.IsNaN(multiplier) || float.IsInfinity(multiplier))
        {
            throw new ArgumentOutOfRangeException(nameof(multiplier));
        }

        switch (stat)
        {
            case UpgradeStat.Damage:
                damage.Add(additiveBonus, multiplier);
                break;
            case UpgradeStat.FireRate:
                fireRate.Add(additiveBonus, multiplier);
                break;
            case UpgradeStat.Critical:
                critical.Add(additiveBonus, multiplier);
                break;
            case UpgradeStat.Coins:
                coins.Add(additiveBonus, multiplier);
                break;
        }
    }

    private sealed class Modifier
    {
        private readonly List<float> additiveBonuses = new List<float>();
        private readonly List<float> multipliers = new List<float>();

        public float Value
        {
            get
            {
                double additiveTotal = 0d;
                for (int index = 0; index < additiveBonuses.Count; index++)
                {
                    additiveTotal += additiveBonuses[index];
                }

                double multiplicativeTotal = 1d;
                for (int index = 0; index < multipliers.Count; index++)
                {
                    multiplicativeTotal *= multipliers[index];
                }

                double result = (1d + additiveTotal) * multiplicativeTotal;
                if (double.IsNaN(result) || double.IsInfinity(result) || result > float.MaxValue || result < float.Epsilon)
                {
                    throw new OverflowException("Upgrade result cannot be represented as a positive finite float.");
                }

                return (float)result;
            }
        }

        public void Add(float additiveBonus, float multiplier)
        {
            InsertCanonical(additiveBonuses, additiveBonus);
            InsertCanonical(multipliers, multiplier);
        }

        private static void InsertCanonical(List<float> values, float value)
        {
            int index = values.BinarySearch(value);
            if (index < 0)
            {
                index = ~index;
            }

            values.Insert(index, value);
        }
    }
}
}
