using System;
using RiftRunner.Enemies;

public static class EnemyTests
{
    [CoreTest("enemy enters pursuit when it observes a target inside detection range")]
    public static void EnemyEntersPursuitInsideDetectionRange()
    {
        EnemyBrain brain = CreateBrain();

        brain.ObserveDistance(5f);

        AssertEx.Equal(EnemyState.Pursue, brain.State, "Expected an idle enemy to pursue a detected target.");
    }

    [CoreTest("enemy starts an attack only after observing a target inside attack range")]
    public static void EnemyStartsAttackInsideAttackRange()
    {
        EnemyBrain brain = CreateBrain();
        brain.ObserveDistance(5f);

        AssertEx.False(brain.BeginAttack(), "Expected attacks outside attack range to be rejected.");

        brain.ObserveDistance(1f);

        AssertEx.True(brain.BeginAttack(), "Expected a pursuing enemy to begin attacking inside attack range.");
        AssertEx.Equal(EnemyState.Attack, brain.State, "Expected a successful attack to enter the attack state.");
    }

    [CoreTest("enemy attack advances through recovery before pursuing again")]
    public static void EnemyAttackAdvancesThroughRecovery()
    {
        EnemyBrain brain = CreateBrain();
        brain.ObserveDistance(1f);
        brain.BeginAttack();

        brain.Tick(0.2f);
        AssertEx.Equal(EnemyState.Recovery, brain.State, "Expected attack duration to end in recovery.");

        brain.Tick(0.3f);
        AssertEx.Equal(EnemyState.Pursue, brain.State, "Expected recovery duration to return to pursuit.");
    }

    [CoreTest("enemy hit interrupts attack and resumes from a fresh observation")]
    public static void EnemyHitInterruptsAttack()
    {
        EnemyBrain brain = CreateBrain();
        brain.ObserveDistance(1f);
        brain.BeginAttack();

        brain.ReceiveHit();

        AssertEx.Equal(EnemyState.Hit, brain.State, "Expected a hit to interrupt an active attack.");
        brain.ObserveDistance(5f);
        AssertEx.Equal(EnemyState.Pursue, brain.State, "Expected a fresh observation to move a hit enemy back to pursuit.");
    }

    [CoreTest("enemy death is permanent")]
    public static void EnemyDeathIsPermanent()
    {
        EnemyBrain brain = CreateBrain();
        brain.MarkDead();
        brain.ObserveDistance(1f);
        brain.BeginAttack();
        brain.ReceiveHit();
        brain.Tick(10f);

        AssertEx.Equal(EnemyState.Dead, brain.State, "Expected dead enemies to ignore all later state changes.");
    }

    [CoreTest("enemy brain rejects invalid public numeric inputs")]
    public static void EnemyBrainRejectsInvalidPublicNumericInputs()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(0f, 1f, 0.2f, 0.3f),
            "Expected detection range to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(float.NaN, 1f, 0.2f, 0.3f),
            "Expected detection range to reject NaN.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(5f, float.PositiveInfinity, 0.2f, 0.3f),
            "Expected attack range to reject infinity.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(1f, 2f, 0.2f, 0.3f),
            "Expected attack range to fit inside detection range.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(5f, 1f, 0f, 0.3f),
            "Expected attack duration to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new EnemyBrain(5f, 1f, 0.2f, float.NegativeInfinity),
            "Expected recovery duration to reject infinity.");

        EnemyBrain brain = CreateBrain();
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => brain.ObserveDistance(float.NaN),
            "Expected distance observations to reject NaN.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => brain.ObserveDistance(-0.01f),
            "Expected distance observations to be non-negative.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => brain.Tick(float.PositiveInfinity),
            "Expected ticks to reject infinity.");
    }

    [CoreTest("boss phases advance below thresholds and do not regress after healing")]
    public static void BossPhasesAdvanceWithoutRegression()
    {
        BossPhaseModel boss = new BossPhaseModel();

        boss.Update(0.7f);
        AssertEx.Equal(BossPhase.PhaseOne, boss.Phase, "Expected exactly 70 percent health to remain phase one.");

        boss.Update(0.699f);
        AssertEx.Equal(BossPhase.PhaseTwo, boss.Phase, "Expected health below 70 percent to enter phase two.");

        boss.Update(0.4f);
        AssertEx.Equal(BossPhase.PhaseTwo, boss.Phase, "Expected exactly 40 percent health to remain phase two.");

        boss.Update(0.399f);
        AssertEx.Equal(BossPhase.PhaseThree, boss.Phase, "Expected health below 40 percent to enter phase three.");

        boss.Update(1f);
        AssertEx.Equal(BossPhase.PhaseThree, boss.Phase, "Expected healing not to regress a boss phase.");
    }

    [CoreTest("boss phase model rejects health fractions outside the finite unit interval")]
    public static void BossPhaseModelRejectsInvalidHealthFractions()
    {
        BossPhaseModel boss = new BossPhaseModel();

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => boss.Update(float.NaN),
            "Expected boss phases to reject NaN health.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => boss.Update(float.PositiveInfinity),
            "Expected boss phases to reject infinite health.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => boss.Update(-0.01f),
            "Expected boss phases to reject negative health.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => boss.Update(1.01f),
            "Expected boss phases to reject health above one.");
    }

    private static EnemyBrain CreateBrain()
    {
        return new EnemyBrain(5f, 1.5f, 0.2f, 0.3f);
    }
}
