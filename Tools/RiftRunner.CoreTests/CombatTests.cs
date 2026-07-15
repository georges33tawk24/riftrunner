using System;
using System.Collections.Generic;
using RiftRunner.Combat;

public static class CombatTests
{
    [CoreTest("health clamps lethal damage at zero")]
    public static void HealthClampsLethalDamageAtZero()
    {
        HealthModel health = new HealthModel(10f, 0f);

        health.Apply(new DamageInfo(15f, DamageKind.Kinetic));

        AssertEx.Near(0f, health.CurrentHealth, 0.0001f, "Expected lethal damage to clamp health at zero.");
        AssertEx.True(health.IsDead, "Expected zero health to be dead.");
    }

    [CoreTest("health ignores damage during invulnerability")]
    public static void HealthIgnoresDamageDuringInvulnerability()
    {
        HealthModel health = new HealthModel(10f, 0.25f);
        DamageInfo damage = new DamageInfo(4f, DamageKind.Kinetic);

        health.Apply(damage);
        health.Apply(damage);

        AssertEx.Near(6f, health.CurrentHealth, 0.0001f, "Expected invulnerability to reject the second hit.");
        AssertEx.True(health.IsInvulnerable, "Expected a successful hit to begin invulnerability.");

        health.Tick(0.25f);
        health.Apply(damage);

        AssertEx.Near(2f, health.CurrentHealth, 0.0001f, "Expected damage to apply after invulnerability expires.");
    }

    [CoreTest("health healing clamps at maximum")]
    public static void HealthHealingClampsAtMaximum()
    {
        HealthModel health = new HealthModel(10f, 0f);
        health.Apply(new DamageInfo(3f, DamageKind.Kinetic));

        health.Heal(10f);

        AssertEx.Near(10f, health.CurrentHealth, 0.0001f, "Expected healing to clamp at maximum health.");
    }

    [CoreTest("health and damage reject invalid numeric inputs")]
    public static void HealthAndDamageRejectInvalidNumericInputs()
    {
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new DamageInfo(0f, DamageKind.Kinetic),
            "Expected damage to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new DamageInfo(float.NaN, DamageKind.Kinetic),
            "Expected damage to reject NaN.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new DamageInfo(float.PositiveInfinity, DamageKind.Kinetic),
            "Expected damage to reject infinity.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new HealthModel(0f, 0f),
            "Expected maximum health to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new HealthModel(float.NaN, 0f),
            "Expected maximum health to reject NaN.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new HealthModel(10f, -0.01f),
            "Expected invulnerability duration to be non-negative.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new HealthModel(10f, float.PositiveInfinity),
            "Expected invulnerability duration to reject infinity.");

        HealthModel health = new HealthModel(10f, 0f);
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => health.Heal(0f),
            "Expected healing to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => health.Heal(float.NegativeInfinity),
            "Expected healing to reject infinity.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => health.Tick(-0.01f),
            "Expected ticks to reject negative time.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => health.Tick(float.NaN),
            "Expected ticks to reject NaN.");
    }

    [CoreTest("float vectors provide pure combat math")]
    public static void FloatVectorsProvidePureCombatMath()
    {
        Float2 vector = new Float2(3f, 4f);
        Float2 difference = vector - new Float2(1f, 1f);
        Float2 normalized = vector.Normalized;

        AssertEx.Near(25f, vector.SquaredMagnitude, 0.0001f, "Expected squared magnitude to avoid a Unity dependency.");
        AssertEx.Near(13f, difference.SquaredMagnitude, 0.0001f, "Expected vector subtraction to be component-wise.");
        AssertEx.Near(0.6f, normalized.X, 0.0001f, "Expected normalized X component.");
        AssertEx.Near(0.8f, normalized.Y, 0.0001f, "Expected normalized Y component.");
        AssertEx.Near(3f, Float2.Dot(new Float2(1f, 0f), new Float2(3f, 4f)), 0.0001f, "Expected dot product.");

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new Float2(float.NaN, 0f),
            "Expected Float2 to reject NaN components.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => new Float2(0f, float.PositiveInfinity),
            "Expected Float2 to reject infinite components.");
    }

    [CoreTest("float vector squared magnitude handles large coordinates safely")]
    public static void FloatVectorSquaredMagnitudeHandlesLargeCoordinatesSafely()
    {
        float large = 1e19f;
        float expected = large * large;

        AssertEx.Equal(
            expected,
            new Float2(large, 0f).SquaredMagnitude,
            "Expected representable large squared magnitude to remain finite and correct.");
        AssertEx.Throws<OverflowException>(
            () => { _ = new Float2(float.MaxValue, float.MaxValue).SquaredMagnitude; },
            "Expected unrepresentable squared magnitude to throw OverflowException.");
    }

    [CoreTest("float vector dot product handles large coordinates safely")]
    public static void FloatVectorDotProductHandlesLargeCoordinatesSafely()
    {
        float large = 1e19f;
        float expected = large * large;

        AssertEx.Equal(
            expected,
            Float2.Dot(new Float2(large, 0f), new Float2(large, 0f)),
            "Expected representable large dot product to remain finite and correct.");
        AssertEx.Throws<OverflowException>(
            () => { _ = Float2.Dot(new Float2(float.MaxValue, 0f), new Float2(2f, 0f)); },
            "Expected unrepresentable dot product to throw OverflowException.");
    }

    [CoreTest("float vector subtraction handles large coordinates safely")]
    public static void FloatVectorSubtractionHandlesLargeCoordinatesSafely()
    {
        Float2 difference = new Float2(float.MaxValue, 1f) - new Float2(0f, 1f);

        AssertEx.Equal(float.MaxValue, difference.X, "Expected representable large subtraction to remain finite and correct.");
        AssertEx.Near(0f, difference.Y, 0f, "Expected representable subtraction Y component.");
        AssertEx.Throws<OverflowException>(
            () => { _ = new Float2(float.MaxValue, 0f) - new Float2(-float.MaxValue, 0f); },
            "Expected unrepresentable subtraction to throw OverflowException.");
    }

    [CoreTest("float vector normalization remains finite for large coordinates")]
    public static void FloatVectorNormalizationRemainsFiniteForLargeCoordinates()
    {
        Float2 normalized = new Float2(float.MaxValue, float.MaxValue).Normalized;

        AssertEx.False(float.IsNaN(normalized.X) || float.IsInfinity(normalized.X), "Expected normalized X to be finite.");
        AssertEx.False(float.IsNaN(normalized.Y) || float.IsInfinity(normalized.Y), "Expected normalized Y to be finite.");
        AssertEx.Near(1f, normalized.SquaredMagnitude, 0.0001f, "Expected a large finite vector to normalize to unit length.");
    }

    [CoreTest("target selection prefers a forward target over a slightly nearer rear target")]
    public static void TargetSelectionPrefersForwardTargetOverSlightlyNearerRearTarget()
    {
        TargetCandidate rear = new TargetCandidate("rear", new Float2(-4.9f, 0f), true, true);
        TargetCandidate forward = new TargetCandidate("forward", new Float2(5f, 0f), true, true);

        TargetCandidate selected = TargetSelector.Select(
            new Float2(0f, 0f),
            new Float2(1f, 0f),
            10f,
            new List<TargetCandidate> { rear, forward });

        AssertEx.Equal(forward, selected, "Expected the forward target to win over a slightly nearer rear target.");
    }

    [CoreTest("target selection rejects invalid dead and out-of-range candidates")]
    public static void TargetSelectionRejectsInvalidDeadAndOutOfRangeCandidates()
    {
        TargetCandidate selected = TargetSelector.Select(
            new Float2(0f, 0f),
            new Float2(1f, 0f),
            10f,
            new List<TargetCandidate>
            {
                null,
                new TargetCandidate("invalid", new Float2(1f, 0f), false, true),
                new TargetCandidate("dead", new Float2(2f, 0f), true, false),
                new TargetCandidate("far", new Float2(11f, 0f), true, true)
            });

        AssertEx.Equal<TargetCandidate>(null, selected, "Expected invalid, dead, and out-of-range candidates to be rejected.");
    }

    [CoreTest("target selection equal-score ties choose ordinal-smallest id from ascending input")]
    public static void TargetSelectionEqualScoreTiesChooseOrdinalSmallestIdFromAscendingInput()
    {
        TargetCandidate alpha = new TargetCandidate("alpha", new Float2(3f, 4f), true, true);
        TargetCandidate zeta = new TargetCandidate("zeta", new Float2(3f, -4f), true, true);

        TargetCandidate selected = TargetSelector.Select(
            new Float2(0f, 0f),
            new Float2(1f, 0f),
            10f,
            new List<TargetCandidate> { alpha, zeta });

        AssertEx.Equal("alpha", selected.Id, "Expected equal scores to choose the ordinal-smallest target id.");
    }

    [CoreTest("target selection equal-score ties choose ordinal-smallest id from descending input")]
    public static void TargetSelectionEqualScoreTiesChooseOrdinalSmallestIdFromDescendingInput()
    {
        TargetCandidate alpha = new TargetCandidate("alpha", new Float2(3f, 4f), true, true);
        TargetCandidate zeta = new TargetCandidate("zeta", new Float2(3f, -4f), true, true);

        TargetCandidate selected = TargetSelector.Select(
            new Float2(0f, 0f),
            new Float2(1f, 0f),
            10f,
            new List<TargetCandidate> { zeta, alpha });

        AssertEx.Equal("alpha", selected.Id, "Expected equal scores to ignore caller order and choose the ordinal-smallest target id.");
    }

    [CoreTest("target selection rejects invalid numeric inputs")]
    public static void TargetSelectionRejectsInvalidNumericInputs()
    {
        List<TargetCandidate> candidates = new List<TargetCandidate>();

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => TargetSelector.Select(new Float2(0f, 0f), new Float2(1f, 0f), 0f, candidates),
            "Expected target selection to require a positive range.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => TargetSelector.Select(new Float2(0f, 0f), new Float2(1f, 0f), float.NaN, candidates),
            "Expected target selection to reject NaN range.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => TargetSelector.Select(new Float2(0f, 0f), new Float2(1f, 0f), float.PositiveInfinity, candidates),
            "Expected target selection to reject infinite range.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => TargetSelector.Select(new Float2(0f, 0f), new Float2(0f, 0f), 10f, candidates),
            "Expected target selection to require a non-zero forward vector.");
    }

    [CoreTest("upgrade stacks combine additively and multiplicatively independent of order")]
    public static void UpgradeStacksCombineAdditivelyAndMultiplicativelyIndependentOfOrder()
    {
        UpgradeStack first = new UpgradeStack();
        first.Add(UpgradeStat.Damage, 0.2f, 1.5f);
        first.Add(UpgradeStat.Damage, 0.1f, 2f);
        first.Add(UpgradeStat.FireRate, 0.25f, 1.2f);
        first.Add(UpgradeStat.Critical, 0.05f, 1.1f);
        first.Add(UpgradeStat.Coins, 0.5f, 1.25f);

        UpgradeStack second = new UpgradeStack();
        second.Add(UpgradeStat.Damage, 0.1f, 2f);
        second.Add(UpgradeStat.Damage, 0.2f, 1.5f);
        second.Add(UpgradeStat.FireRate, 0.25f, 1.2f);
        second.Add(UpgradeStat.Critical, 0.05f, 1.1f);
        second.Add(UpgradeStat.Coins, 0.5f, 1.25f);

        AssertEx.Near(3.9f, first.DamageMultiplier, 0.0001f, "Expected damage bonuses to add before multipliers multiply.");
        AssertEx.Near(first.DamageMultiplier, second.DamageMultiplier, 0.0001f, "Expected damage upgrades to be order-independent.");
        AssertEx.Near(1.5f, first.FireRateMultiplier, 0.0001f, "Expected fire-rate modifiers to combine.");
        AssertEx.Near(1.155f, first.CriticalMultiplier, 0.0001f, "Expected critical modifiers to combine.");
        AssertEx.Near(1.875f, first.CoinMultiplier, 0.0001f, "Expected coin modifiers to combine.");
    }

    [CoreTest("upgrade stacks aggregate three additive modifiers independent of order")]
    public static void UpgradeStacksAggregateThreeAdditiveModifiersIndependentOfOrder()
    {
        UpgradeStack first = new UpgradeStack();
        first.Add(UpgradeStat.Damage, 16777216f, 1f);
        first.Add(UpgradeStat.Damage, 1f, 1f);
        first.Add(UpgradeStat.Damage, 1f, 1f);

        UpgradeStack second = new UpgradeStack();
        second.Add(UpgradeStat.Damage, 1f, 1f);
        second.Add(UpgradeStat.Damage, 1f, 1f);
        second.Add(UpgradeStat.Damage, 16777216f, 1f);

        AssertEx.Equal(
            first.DamageMultiplier,
            second.DamageMultiplier,
            "Expected three additive modifiers to produce an identical result in every insertion order.");
    }

    [CoreTest("upgrade stacks aggregate three multiplicative modifiers independent of order")]
    public static void UpgradeStacksAggregateThreeMultiplicativeModifiersIndependentOfOrder()
    {
        UpgradeStack first = new UpgradeStack();
        first.Add(UpgradeStat.Damage, 0f, 1.7f);
        first.Add(UpgradeStat.Damage, 0f, 1.1f);
        first.Add(UpgradeStat.Damage, 0f, 1.3f);

        UpgradeStack second = new UpgradeStack();
        second.Add(UpgradeStat.Damage, 0f, 1.3f);
        second.Add(UpgradeStat.Damage, 0f, 1.7f);
        second.Add(UpgradeStat.Damage, 0f, 1.1f);

        AssertEx.Equal(
            first.DamageMultiplier,
            second.DamageMultiplier,
            "Expected three nontrivial multipliers to produce an identical result in every insertion order.");
        AssertEx.Near(2.431f, first.DamageMultiplier, 0.0001f, "Expected all three multipliers to contribute to the aggregate.");
    }

    [CoreTest("upgrade stacks reject aggregate underflow")]
    public static void UpgradeStacksRejectAggregateUnderflow()
    {
        UpgradeStack upgrades = new UpgradeStack();
        upgrades.Add(UpgradeStat.Damage, 0f, float.Epsilon);
        upgrades.Add(UpgradeStat.Damage, 0f, float.Epsilon);

        AssertEx.Throws<OverflowException>(
            () => { _ = upgrades.DamageMultiplier; },
            "Expected an unrepresentable positive aggregate to throw instead of exposing zero.");
    }

    [CoreTest("upgrade stacks reject unrepresentable aggregate results")]
    public static void UpgradeStacksRejectUnrepresentableAggregateResults()
    {
        UpgradeStack multiplicativeOverflow = new UpgradeStack();
        multiplicativeOverflow.Add(UpgradeStat.Damage, 0f, float.MaxValue);
        multiplicativeOverflow.Add(UpgradeStat.Damage, 0f, 2f);

        AssertEx.Throws<OverflowException>(
            () => { _ = multiplicativeOverflow.DamageMultiplier; },
            "Expected multiplicative overflow to throw instead of exposing infinity.");

        UpgradeStack additiveOverflow = new UpgradeStack();
        additiveOverflow.Add(UpgradeStat.Damage, float.MaxValue, 1f);
        additiveOverflow.Add(UpgradeStat.Damage, float.MaxValue, 1f);

        AssertEx.Throws<OverflowException>(
            () => { _ = additiveOverflow.DamageMultiplier; },
            "Expected additive overflow to throw instead of exposing infinity.");
    }

    [CoreTest("upgrade stacks reject invalid numeric modifiers")]
    public static void UpgradeStacksRejectInvalidNumericModifiers()
    {
        UpgradeStack upgrades = new UpgradeStack();

        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => upgrades.Add(UpgradeStat.Damage, -0.01f, 1f),
            "Expected additive modifiers to be non-negative.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => upgrades.Add(UpgradeStat.Damage, float.NaN, 1f),
            "Expected additive modifiers to reject NaN.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => upgrades.Add(UpgradeStat.Damage, 0f, 0f),
            "Expected multiplicative modifiers to be positive.");
        AssertEx.Throws<ArgumentOutOfRangeException>(
            () => upgrades.Add(UpgradeStat.Damage, 0f, float.PositiveInfinity),
            "Expected multiplicative modifiers to reject infinity.");
    }
}
