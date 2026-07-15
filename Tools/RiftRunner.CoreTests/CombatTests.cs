using System;
using System.Collections.Generic;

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
