# Rift Runner Foundation

## Verify the core rules

From the repository root, run:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

The dependency-free test runner validates the editor-independent gameplay core. A successful foundation run reports `63 passed, 0 failed`.

## Compile-check Unity runtime adapters

From any directory, run:

```bash
/path/to/repository/Tools/run-runtime-compile-check.sh
```

The command compiles the runtime scripts against the Unity `2021.3.3f1` WebGL managed assemblies installed at `/Applications/Unity/Hub/Editor/2021.3.3f1/PlaybackEngines/WebGLSupport/Managed`. It checks C# references only. It does not validate Unity serialization, scenes, physics execution, or Play Mode.

The command fails with the missing assembly paths when the required local Unity WebGL support files are not installed. It never copies Unity-generated assemblies into the repository.

## Core API namespaces

Core APIs are organized by subsystem and are not available from the global namespace:

- `RiftRunner.Input`
- `RiftRunner.Movement`
- `RiftRunner.Combat`
- `RiftRunner.Enemies`
- `RiftRunner.Stage`
- `RiftRunner.Progression`

Unity adapters should import the namespaces for the subsystems they consume.

## Open on the Unity publishing computer

The Unity project is the repository's `RiftRunner/` directory. Source development is pinned to Unity `2021.3.3f1` and uses a compatibility-safe C# API subset.

Open `RiftRunner/` in the Unity editor on the publishing computer. If that computer uses Unity `6.3 LTS`, Unity is expected to offer a one-time project upgrade. Commit or copy the project before accepting it; after the upgrade, use the upgraded project for final Android and iOS verification.

Phase 2 adds Unity adapters and generated scenes around these tested subsystem APIs.
