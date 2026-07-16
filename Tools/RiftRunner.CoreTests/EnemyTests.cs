using System;
using System.Collections.Generic;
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

    [CoreTest("enemy roster defines five distinct supplied-art archetypes")]
    public static void EnemyRosterDefinesFiveDistinctArchetypes()
    {
        IReadOnlyList<EnemyProfile> profiles = EnemyProfiles.All;
        AssertEx.Equal(5, profiles.Count, "Expected the complete launch enemy roster.");
        var archetypes = new HashSet<EnemyArchetype>();
        var artFolders = new HashSet<string>();
        for (int index = 0; index < profiles.Count; index++)
        {
            AssertEx.True(archetypes.Add(profiles[index].Archetype),
                "Expected each profile to have a distinct gameplay archetype.");
            AssertEx.True(artFolders.Add(profiles[index].ArtFolder),
                "Expected each profile to use a distinct supplied alien character.");
            AssertEx.True(profiles[index].MaximumHealth > 0f && profiles[index].Damage > 0f,
                "Expected every enemy profile to have valid combat tuning.");
        }
    }

    [CoreTest("foundry encounter composition uses every alien archetype")]
    public static void FoundryCompositionUsesEveryArchetype()
    {
        var used = new HashSet<EnemyArchetype>();
        for (int encounterIndex = 0; encounterIndex < 6; encounterIndex++)
        {
            IReadOnlyList<EnemyProfile> composition = EnemyRosterPlanner.CreateComposition(
                5,
                encounterIndex,
                3);
            for (int enemyIndex = 0; enemyIndex < composition.Count; enemyIndex++)
            {
                used.Add(composition[enemyIndex].Archetype);
            }
        }

        AssertEx.Equal(5, used.Count, "Expected Rift Foundry to mix the complete alien roster.");
        AssertEx.Equal(1, EnemyRosterPlanner.CreateComposition(1, 0, 3).Count,
            "Expected Breach Alley to introduce a single readable archetype per composition.");
        AssertEx.True(EnemyProfiles.All[2].LeapImpulse > 0f,
            "Expected the ambusher profile to have a real leap movement pattern.");
        AssertEx.Equal(0f, EnemyProfiles.All[3].LeapImpulse,
            "Expected the armored bruiser to remain grounded and readable.");
    }

    [CoreTest("boss pattern scheduler escalates from slam to mixed attacks")]
    public static void BossPatternSchedulerEscalatesAcrossPhases()
    {
        var scheduler = new BossPatternScheduler();
        AssertEx.Equal(BossAttackPattern.Slam, scheduler.Next(BossPhase.PhaseOne),
            "Expected phase one to teach the telegraphed slam.");
        AssertEx.Equal(BossAttackPattern.Slam, scheduler.Next(BossPhase.PhaseOne),
            "Expected phase one to stay readable.");

        var phaseTwo = new HashSet<BossAttackPattern>();
        var phaseThree = new HashSet<BossAttackPattern>();
        for (int index = 0; index < 8; index++)
        {
            phaseTwo.Add(scheduler.Next(BossPhase.PhaseTwo));
        }

        for (int index = 0; index < 8; index++)
        {
            phaseThree.Add(scheduler.Next(BossPhase.PhaseThree));
        }

        AssertEx.True(phaseTwo.Contains(BossAttackPattern.Volley) &&
            phaseTwo.Contains(BossAttackPattern.HazardPulse),
            "Expected phase two to introduce ranged and arena-control attacks.");
        AssertEx.Equal(3, phaseThree.Count,
            "Expected phase three to mix every learned boss pattern.");
    }

    private static EnemyBrain CreateBrain()
    {
        return new EnemyBrain(5f, 1.5f, 0.2f, 0.3f);
    }
}
