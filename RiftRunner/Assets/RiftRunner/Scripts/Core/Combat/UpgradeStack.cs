using System;

public enum UpgradeStat
{
    Damage,
    FireRate,
    Critical,
    Coins
}

public sealed class UpgradeStack
{
    private Modifier damage;
    private Modifier fireRate;
    private Modifier critical;
    private Modifier coins;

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

    private struct Modifier
    {
        private float additiveTotal;
        private float multiplicativeTotal;

        public float Value
        {
            get
            {
                float multiplier = multiplicativeTotal == 0f ? 1f : multiplicativeTotal;
                return (1f + additiveTotal) * multiplier;
            }
        }

        public void Add(float additiveBonus, float multiplier)
        {
            additiveTotal += additiveBonus;
            multiplicativeTotal = multiplicativeTotal == 0f
                ? multiplier
                : multiplicativeTotal * multiplier;
        }
    }
}
