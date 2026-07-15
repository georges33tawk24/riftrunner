# Task 5 Report: Stage Progress and Large-Level Validation

## Status

Implemented the pure C# stage layout validator and stage progress model.

## RED evidence

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Before the production models existed, compilation failed as expected with `CS0246` for `LevelLayoutSummary` and `StageProgressModel` referenced by `StageTests.cs`.

## GREEN evidence

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Final result: `52 passed, 0 failed`.

## Coverage delivered

- Normal-stage enforcement: 220 route tiles, 3 checkpoints, 4 encounters, 2 traversal set pieces, reward and fragment branches, reconnecting routes, no shortcuts, and an exit.
- Exact stable error codes: `route_too_short`, `checkpoint_count`, `encounter_count`, `traversal_count`, `reward_branch_missing`, `fragment_branch_missing`, `branch_does_not_reconnect`, `shortcut_detected`, and `exit_missing`.
- Boss-stage exception: normal-content requirements are waived; shortcuts and missing exits still fail.
- Stage progress: validates configured checkpoint, encounter, and fragment IDs; preserves authored checkpoint order; respawns at the latest checkpoint; collects fragments idempotently; gates exit until all required encounters complete; and tracks victory/defeat terminal state.

## Self-review

All implementation files are pure C# 9 and use no Unity APIs, filesystem access, clocks, or global randomness. Public inputs are validated, and validation results expose immutable error-code collections.

## Concerns

The offline `dotnet` run emitted the environment-level `CSSM_ModuleLoad()` warning, but the process completed successfully with all 52 tests passing. Pre-existing generated `Tools/RiftRunner.CoreTests/bin/` and `obj/` directories remain unmodified and uncommitted.

## Review follow-up verification

Command:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

Output:

```text
PASS boss level layout accepts its focused encounter structure
53 passed, 0 failed
```
