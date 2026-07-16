using System;
using NUnit.Framework;
using RiftRunner.Combat;
using RiftRunner.Pooling;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
public sealed class CombatAdapterContractTests
{
    [Test]
    public void SensorUsesStableOrdinalIdsForDeterministicTargets()
    {
        GameObject origin = new GameObject("Target Origin");
        GameObject targetAObject = new GameObject("Target A");
        GameObject targetBObject = new GameObject("Target B");
        try
        {
            origin.transform.position = Vector3.zero;
            targetAObject.transform.position = new Vector3(2f, 1f, 0f);
            targetBObject.transform.position = new Vector3(2f, -1f, 0f);
            Targetable2D targetA = CreateTarget(targetAObject, "alien-a");
            Targetable2D targetB = CreateTarget(targetBObject, "alien-b");
            TargetingSensor2D sensor = origin.AddComponent<TargetingSensor2D>();
            sensor.Configure(origin.transform, 10f);
            sensor.Register(targetB);
            sensor.Register(targetA);

            Assert.That(sensor.CandidateIds, Is.EqualTo(new[] { "alien-a", "alien-b" }));
            Assert.That(sensor.Select(1f), Is.SameAs(targetA));
            Assert.Throws<InvalidOperationException>(() =>
            {
                GameObject duplicateObject = new GameObject("Duplicate Target");
                try
                {
                    sensor.Register(CreateTarget(duplicateObject, "alien-a"));
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(duplicateObject);
                }
            });
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(origin);
            UnityEngine.Object.DestroyImmediate(targetAObject);
            UnityEngine.Object.DestroyImmediate(targetBObject);
        }
    }

    [Test]
    public void DamageableForwardsAcceptedDamageAndDiesOnce()
    {
        GameObject targetObject = new GameObject("Damageable Target");
        try
        {
            DamageableBehaviour target = targetObject.AddComponent<DamageableBehaviour>();
            target.Configure(10f, 0f);
            int accepted = 0;
            int deaths = 0;
            target.Damaged += delegate { accepted++; };
            target.Died += delegate { deaths++; };

            Assert.That(target.ApplyDamage(new DamageInfo(6f, DamageKind.Energy)), Is.True);
            Assert.That(target.CurrentHealth, Is.EqualTo(4f));
            Assert.That(target.ApplyDamage(new DamageInfo(5f, DamageKind.Energy)), Is.True);
            Assert.That(target.ApplyDamage(new DamageInfo(1f, DamageKind.Energy)), Is.False);
            Assert.That(accepted, Is.EqualTo(2));
            Assert.That(deaths, Is.EqualTo(1));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(targetObject);
        }
    }

    [Test]
    public void PoolRejectsDuplicateReleaseAndReusesComponent()
    {
        GameObject root = new GameObject("Pool Root");
        try
        {
            ComponentPool<BoxCollider2D> pool = new ComponentPool<BoxCollider2D>(
                () => new GameObject("Pooled Probe").AddComponent<BoxCollider2D>(),
                1,
                root.transform);

            BoxCollider2D first = pool.Acquire();
            Assert.That(first.gameObject.activeSelf, Is.True);
            Assert.That(pool.Release(first), Is.True);
            Assert.That(pool.Release(first), Is.False);
            BoxCollider2D reused = pool.Acquire();
            Assert.That(reused, Is.SameAs(first));
            Assert.That(pool.ActiveCount, Is.EqualTo(1));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    [Test]
    public void ProjectileCannotDamageOrDespawnTwice()
    {
        GameObject projectileObject = new GameObject("Projectile");
        GameObject targetObject = new GameObject("Projectile Target");
        try
        {
            Rigidbody2D body = projectileObject.AddComponent<Rigidbody2D>();
            CircleCollider2D collider = projectileObject.AddComponent<CircleCollider2D>();
            Projectile2D projectile = projectileObject.AddComponent<Projectile2D>();
            projectile.Configure(body, collider);
            DamageableBehaviour target = targetObject.AddComponent<DamageableBehaviour>();
            target.Configure(10f, 0f);
            projectile.Launch(
                Vector2.zero,
                Vector2.right,
                10f,
                new DamageInfo(3f, DamageKind.Energy),
                2f,
                projectileObject.transform,
                null);

            Assert.That(projectile.TryHit(target), Is.True);
            Assert.That(target.CurrentHealth, Is.EqualTo(7f));
            Assert.That(projectile.TryHit(target), Is.False);
            Assert.That(projectile.Despawn(), Is.False);
            Assert.That(target.CurrentHealth, Is.EqualTo(7f));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(projectileObject);
            UnityEngine.Object.DestroyImmediate(targetObject);
        }
    }

    private static Targetable2D CreateTarget(GameObject gameObject, string id)
    {
        DamageableBehaviour damageable = gameObject.AddComponent<DamageableBehaviour>();
        damageable.Configure(10f, 0f);
        Targetable2D targetable = gameObject.AddComponent<Targetable2D>();
        targetable.Configure(id, damageable);
        return targetable;
    }
}
}
