using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RiftRunner.Enemies
{
public static class EnemyProfiles
{
    private static readonly ReadOnlyCollection<EnemyProfile> profiles =
        new ReadOnlyCollection<EnemyProfile>(new List<EnemyProfile>
        {
            new EnemyProfile(
                EnemyArchetype.FlyingShooter, EnemyAttackStyle.Projectile,
                "Rift Wasp", "Alien01", "FlyIdle", "FlyMove", "Attack",
                58f, 10f, 3f, 12f, 8f, 0.65f, 1.05f, 0.4f, 0f, 0f, 1.5f, 1.45f),
            new EnemyProfile(
                EnemyArchetype.GroundChaser, EnemyAttackStyle.Contact,
                "Neon Stalker", "Alien02", "Idle", "Walk", "Attack",
                72f, 13f, 3.5f, 10f, 1.8f, 0.5f, 0.7f, 0.26f, 0f, 0f, 1.45f, 1.65f),
            new EnemyProfile(
                EnemyArchetype.LeapingAmbusher, EnemyAttackStyle.Contact,
                "Vault Hunter", "Alien03", "Idle", "Walk", "Attack",
                54f, 16f, 4.1f, 11f, 2.2f, 0.42f, 0.82f, 0.2f, 8.5f, 1.6f, 1.35f, 1.5f),
            new EnemyProfile(
                EnemyArchetype.ArmoredBruiser, EnemyAttackStyle.Contact,
                "Chrome Maw", "Alien04", "FlyIdle", "FlyMove", "Attack",
                138f, 22f, 1.85f, 9f, 2f, 0.75f, 1.1f, 0.48f, 0f, 0f, 1.9f, 1.8f),
            new EnemyProfile(
                EnemyArchetype.EliteSkirmisher, EnemyAttackStyle.Projectile,
                "Rift Reaver", "Alien05", "Idle", "Walk", "Attack",
                108f, 19f, 3.7f, 13f, 7f, 0.5f, 0.65f, 0.24f, 0f, 0f, 1.6f, 1.75f)
        });

    public static IReadOnlyList<EnemyProfile> All
    {
        get { return profiles; }
    }
}
}
