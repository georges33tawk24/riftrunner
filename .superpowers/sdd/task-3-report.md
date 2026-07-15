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
