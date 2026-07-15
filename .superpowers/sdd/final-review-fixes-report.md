# Rift Runner Phase 1 Final Review Fixes

## Status

All three confirmed whole-branch findings are fixed. The final offline suite passes 63 tests, the .NET build is clean, all production Core types are under subsystem namespaces, and no unrelated files were changed.

## Confirmed root causes

1. `RiftRunner.Runtime.asmdef` set `rootNamespace`, but the existing C# declarations had no namespace blocks. The asmdef setting is an editor default and did not place those declarations in `RiftRunner.*` namespaces.
2. `DashTimer.CanDash` checked only `cooldownRemaining`, so a cooldown shorter than the active dash duration made `TryStart()` restart an in-progress dash.
3. `TargetSelector.Select()` replaced the current selection only for a strictly lower score, so equal-score results depended on caller order.

## RED/GREEN evidence

### Namespace contract

- RED test added first: `core types use their subsystem namespaces`, referencing representative fully qualified types in all six required namespaces.
- RED command: `dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj --no-restore`
- RED result: exit 1 with six `CS0246` errors because `RiftRunner.Input`, `RiftRunner.Movement`, `RiftRunner.Combat`, `RiftRunner.Enemies`, `RiftRunner.Stage`, and `RiftRunner.Progression` did not exist.
- GREEN change: wrapped every production Core declaration in its path-matching subsystem namespace and added test imports.
- GREEN result: `60 passed, 0 failed`.

### Active dash overlap

- RED test: `dash cannot restart while a longer current dash remains active`, using a 0.55-second dash and 0.20-second cooldown.
- RED result: `60 passed, 1 failed`; `CanDash` incorrectly became true while `IsDashing` remained true.
- GREEN change: `CanDash` now requires `!IsDashing && cooldownRemaining <= 0f`.
- GREEN result: `61 passed, 0 failed`.

### Equal-score target selection

- RED tests: symmetric candidates with identical scores were supplied in ascending and descending ID order. Both expected `alpha`, the ordinal-smallest ID.
- RED result: `62 passed, 1 failed`; descending caller order retained `zeta`.
- GREEN change: equal scores now replace the selection when `string.CompareOrdinal(candidate.Id, selected.Id) < 0`.
- GREEN result: `63 passed, 0 failed`.

## API migration notes

Core consumers must now import or fully qualify these subsystem APIs:

- `RiftRunner.Input`: `PlayerCommand`, `PlayerInputBuffer`
- `RiftRunner.Movement`: `DashTimer`, `JumpWindow`
- `RiftRunner.Combat`: `DamageKind`, `DamageInfo`, `HealthModel`, `Float2`, `TargetCandidate`, `TargetSelector`, `UpgradeStat`, `UpgradeStack`
- `RiftRunner.Enemies`: `EnemyState`, `EnemyBrain`, `BossPhase`, `BossPhaseModel`
- `RiftRunner.Stage`: `StageKind`, `LevelLayoutSummary`, `LevelValidationResult`, `LevelLayoutValidator`, `StageProgressModel`
- `RiftRunner.Progression`: `DailyObjectiveKind`, `DailyObjective`, `DailyObjectiveSelector`, `PlayerProgressData`, `ProgressionService`, `SaveSanitizer`, `StageRatingModel`, and the internal `ProgressionValidation` helper

This is an intentional compile-time API migration from global type names. The repository currently has no Unity C# adapters outside Core, so only the offline tests required consumer updates in this branch. Block-scoped namespaces preserve C# 9 compatibility.

## Changed files

Production Core:

- `RiftRunner/Assets/RiftRunner/Scripts/Core/Input/PlayerCommand.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Input/PlayerInputBuffer.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Movement/DashTimer.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Movement/JumpWindow.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/DamageInfo.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/Float2.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/HealthModel.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/TargetCandidate.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/TargetSelector.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Combat/UpgradeStack.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Enemies/BossPhaseModel.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Enemies/EnemyBrain.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelLayoutSummary.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelLayoutValidator.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/LevelValidationResult.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Stage/StageProgressModel.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/DailyObjectiveSelector.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/PlayerProgressData.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/ProgressionService.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/SaveSanitizer.cs`
- `RiftRunner/Assets/RiftRunner/Scripts/Core/Progression/StageRatingModel.cs`

Tests and handoff artifacts:

- `Tools/RiftRunner.CoreTests/CombatTests.cs`
- `Tools/RiftRunner.CoreTests/EnemyTests.cs`
- `Tools/RiftRunner.CoreTests/InputAndMovementTests.cs`
- `Tools/RiftRunner.CoreTests/ProgressionTests.cs`
- `Tools/RiftRunner.CoreTests/ProjectSmokeTests.cs`
- `Tools/RiftRunner.CoreTests/StageTests.cs`
- `RiftRunner/README.md`
- `artifacts/core-test-results.txt`
- `.superpowers/sdd/final-review-fixes-report.md`

## Final verification

- Offline suite: `dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj --no-restore` -> `63 passed, 0 failed`, exit 0.
- Build: `dotnet build Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj --no-restore` -> build succeeded with 0 warnings and 0 errors.
- Namespace audit: all 21 production Core `.cs` files contain exactly one required `RiftRunner.<Subsystem>` namespace declaration; no production Core file is missing one.
- Compatibility audit: `LangVersion` remains `9.0`.
- Scope/whitespace audit: `git diff --check` is clean; only authorized Core, test, README, verification artifact, and report files are changed.

## Self-review

- Re-read the requirements against the final diff; every requested regression test and implementation rule is represented directly.
- Checked the target tie branch for null safety: the first valid finite-score candidate always satisfies `score < double.PositiveInfinity`, so `selected.Id` is evaluated only after a selection exists.
- Checked dash boundary behavior: availability requires both counters to be ready, while equal dash/cooldown expiry still permits the next dash after the current dash ends.
- Confirmed the namespace migration includes public enums/structs/classes and the internal progression helper, with no file-scoped namespace syntax that would require C# 10.
- Confirmed existing behavior remains covered by the original 59 tests, all of which still pass.
- No blocking concerns remain. Unity Editor compilation was not run on this Mac; the supplied Phase 1 plan designates the offline Core suite and .NET build as this environment's verification path.
