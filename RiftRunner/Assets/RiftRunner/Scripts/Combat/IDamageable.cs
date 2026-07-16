namespace RiftRunner.Combat
{
public interface IDamageable
{
    bool IsAlive { get; }

    bool ApplyDamage(DamageInfo damage);
}
}
