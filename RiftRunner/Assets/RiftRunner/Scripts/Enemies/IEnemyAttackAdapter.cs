using RiftRunner.Combat;

namespace RiftRunner.Enemies
{
public interface IEnemyAttackAdapter
{
    bool Begin(IDamageable target);
    void Tick(float deltaTime);
    void Cancel();
}
}
