# Task 3 Report: Health, Damage, Targeting, and Upgrade Rules

## Summary

Implemented pure C# combat rules under `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat` with no Unity or ambient-system dependencies. The new models cover validated damage, health and invulnerability timing, finite 2D vector math, deterministic target selection, and order-independent upgrade aggregation.

## TDD Evidence

### Baseline

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Result: `19 passed, 0 failed`.

### RED

After adding `CombatTests.cs` and before adding production combat code, the same command failed to compile with `CS0246` / `CS0103` errors for the missing `HealthModel`, `DamageInfo`, `Float2`, `TargetCandidate`, `TargetSelector`, `UpgradeStack`, `DamageKind`, and `UpgradeStat` types. This was the expected missing-production-code failure.

### GREEN

After the minimal combat models were added, the same command passed all tests: `29 passed, 0 failed`.

## Behavior Covered

- Lethal damage clamps health to zero; healing clamps to maximum health.
- Damage starts invulnerability; hits during that duration are ignored; `Tick` expires it deterministically.
- Damage, health, healing, ticking, range, vector coordinates, and upgrade modifiers reject NaN, infinity, and invalid ranges at public numeric boundaries.
- Target selection ignores null, untargetable, dead, and out-of-range candidates, and applies a deterministic rear-facing penalty.
- Damage, fire-rate, critical, and coin upgrades combine additive bonuses before multiplicative factors, independent of insertion order.

## Self-Review

- Confirmed the six required combat files and `CombatTests.cs` are the only implementation/test changes.
- Confirmed production combat files contain no `UnityEngine`, filesystem, clock, or global-random use.
- Confirmed C# 9-compatible language features and the established public static CoreTest/AssertEx conventions.
- Confirmed all test cases were written before the combat models and observed failing due to missing types.

## Concerns

- The test host emits the pre-existing macOS `CSSM_ModuleLoad()` diagnostic before test output; it does not affect the zero exit code or pass count.
- `Tools/RiftRunner.CoreTests/bin/` and `obj/` are pre-existing generated, untracked outputs and are intentionally excluded from the commit.

## Review Fixes: Overflow-Safe Math and Deterministic Upgrade Aggregation

### Root Cause

- `Float2` calculated squared magnitude, dot product, and subtraction directly in `float`. Finite inputs could therefore create infinite results before validation, and normalization derived from an infinite squared magnitude collapsed to `(0, 0)`.
- `UpgradeStack` accumulated additive and multiplicative modifiers into running `float` totals. Floating-point non-associativity made three or more additions depend on insertion order, while multiplication could silently store and expose infinity.

### RED

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Result after adding regressions and before production changes: `29 passed, 6 failed`.

The six expected failures covered large-coordinate squared magnitude, dot product, subtraction, normalization, three-term additive reorder stability, and aggregate overflow rejection.

### GREEN

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Result after the fixes: `35 passed, 0 failed`.

### Review-Fix Changes

- `Float2` now calculates result-producing operations with double intermediates and throws `OverflowException` when the final value cannot be represented as a finite float.
- `Float2.Normalized` scales by the largest absolute component before computing magnitude, so vectors containing `float.MaxValue` normalize to finite unit vectors.
- `UpgradeStack` retains additive and multiplicative modifiers in deterministic sorted order, aggregates them in double precision, and validates the final double before conversion to float.
- Regression coverage includes both representable and overflowing large vector results, large-vector unit normalization, three reordered additions using `16777216f, 1f, 1f`, and both multiplicative and additive aggregate overflow.

### Review-Fix Self-Review and Concerns

- Changes remain within Task 3 scope: `Float2.cs`, `UpgradeStack.cs`, `CombatTests.cs`, and this report.
- All upgrade stat properties use the same canonical aggregation implementation.
- Production code remains C# 9-compatible and free of Unity, filesystem, clock, and random dependencies.
- The pre-existing `CSSM_ModuleLoad()` host diagnostic and untracked generated `bin/` / `obj/` directories remain the only concerns.

## Final Review Fix: Upgrade Multiplication Underflow

### Root Cause

`UpgradeStack` rejected non-finite and above-maximum aggregate results, but a positive double result below `float.Epsilon` passed validation and rounded to `0f` during conversion. Two valid `float.Epsilon` multipliers reproduced this path.

### RED

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Result after adding both tests and before changing production code: `36 passed, 1 failed`.

The three-factor multiplicative permutation coverage passed against the canonical ordering. The underflow regression failed because the aggregate exposed zero instead of throwing `OverflowException`.

### GREEN

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Result after adding minimum positive-float representability validation: `37 passed, 0 failed`.

### Final-Fix Changes and Review

- The final aggregate validation now rejects results below `float.Epsilon`, in addition to NaN, infinity, and results above `float.MaxValue`.
- Regression coverage uses two `float.Epsilon` multipliers and verifies that three nontrivial multipliers produce the same finite result in different insertion orders.
- Changes are limited to `UpgradeStack.cs`, `CombatTests.cs`, and this report, remain C# 9-compatible, and add no external dependencies.
- The pre-existing `CSSM_ModuleLoad()` diagnostic and untracked generated `bin/` / `obj/` directories remain the only concerns.
