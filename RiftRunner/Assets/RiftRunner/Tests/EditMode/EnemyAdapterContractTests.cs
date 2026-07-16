using NUnit.Framework;
using RiftRunner.Combat;
using RiftRunner.Enemies;
using RiftRunner.Presentation;
using UnityEngine;

namespace RiftRunner.Tests.EditMode
{
public sealed class EnemyAdapterContractTests
{
    [TestCase(EnemyState.Idle, 0f, false, "Idle")]
    [TestCase(EnemyState.Pursue, 1f, false, "Move")]
    [TestCase(EnemyState.Attack, 0f, true, "Attack")]
    [TestCase(EnemyState.Recovery, 0f, false, "Recovery")]
    [TestCase(EnemyState.Hit, 0f, false, "Hit")]
    [TestCase(EnemyState.Dead, 0f, false, "Dead")]
    public void EveryEnemyStateMapsToStableAdapterIntent(
        EnemyState state,
        float expectedMove,
        bool expectedAttack,
        string expectedAnimation)
    {
        EnemyAdapterIntent intent = EnemyAdapterIntent.FromState(state, 5f);

        Assert.That(intent.MoveDirection, Is.EqualTo(expectedMove));
        Assert.That(intent.AttackActive, Is.EqualTo(expectedAttack));
        Assert.That(intent.AnimationName, Is.EqualTo(expectedAnimation));
    }

    [Test]
    public void TelegraphedAttackDealsDamageOnceAndCancelPreventsDamage()
    {
        GameObject attackObject = new GameObject("Enemy Attack");
        GameObject targetObject = new GameObject("Attack Target");
        try
        {
            EnemyAttack2D attack = attackObject.AddComponent<EnemyAttack2D>();
            attack.Configure(3f, DamageKind.Kinetic, 0.2f);
            DamageableBehaviour target = targetObject.AddComponent<DamageableBehaviour>();
            target.Configure(10f, 0f);

            Assert.That(attack.Begin(target), Is.True);
            attack.Tick(0.19f);
            Assert.That(target.CurrentHealth, Is.EqualTo(10f));
            attack.Tick(0.02f);
            attack.Tick(1f);
            Assert.That(target.CurrentHealth, Is.EqualTo(7f));

            Assert.That(attack.Begin(target), Is.True);
            attack.Cancel();
            attack.Tick(1f);
            Assert.That(target.CurrentHealth, Is.EqualTo(7f));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(attackObject);
            UnityEngine.Object.DestroyImmediate(targetObject);
        }
    }

    [Test]
    public void MissingSpriteSequencePreservesGameplayState()
    {
        GameObject presentationObject = new GameObject("Enemy Presentation");
        try
        {
            SpriteRenderer renderer = presentationObject.AddComponent<SpriteRenderer>();
            SpriteSequenceAnimator animator = presentationObject.AddComponent<SpriteSequenceAnimator>();
            animator.Configure(renderer);

            Assert.That(animator.Play("Attack"), Is.False);
            Assert.That(animator.CurrentState, Is.EqualTo("Attack"));
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(presentationObject);
        }
    }
}
}
