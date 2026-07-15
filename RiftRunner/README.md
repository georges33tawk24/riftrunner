# Rift Runner Foundation

## Verify the core rules

From the repository root, run:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

The dependency-free test runner validates the editor-independent gameplay core. A successful foundation run reports `59 passed, 0 failed`.

## Open on the Unity publishing computer

The Unity project is the repository's `RiftRunner/` directory. Source development is pinned to Unity `2021.3.3f1` and uses a compatibility-safe C# API subset.

Open `RiftRunner/` in the Unity editor on the publishing computer. If that computer uses Unity `6.3 LTS`, Unity is expected to offer a one-time project upgrade. Commit or copy the project before accepting it; after the upgrade, use the upgraded project for final Android and iOS verification.

Phase 2 adds Unity adapters and generated scenes around this tested core without changing the existing core APIs.
