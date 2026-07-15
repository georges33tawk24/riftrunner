using System;

namespace RiftRunner.Combat
{
public enum DamageKind
{
    Kinetic,
    Energy,
    Explosive
}

public readonly struct DamageInfo
{
    public DamageInfo(float amount, DamageKind kind)
    {
        if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (!Enum.IsDefined(typeof(DamageKind), kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        Amount = amount;
        Kind = kind;
    }

    public float Amount { get; }

    public DamageKind Kind { get; }
}
}
