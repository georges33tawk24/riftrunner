# Rift Runner Foundation

## Verify the core rules

From the repository root, run:

```bash
dotnet run --project Tools/RiftRunner.CoreTests/RiftRunner.CoreTests.csproj
```

The dependency-free test runner validates the editor-independent gameplay core, deterministic campaign layouts, five-profile enemy roster, three-phase boss scheduling, and persistent progression. The current suite contains 71 tests.

## Compile-check Unity runtime adapters locally

From any directory, run:

```bash
/path/to/repository/Tools/run-runtime-compile-check.sh
```

The default command is the local blocking gate for non-uGUI runtime adapters. It compiles Core plus every non-Editor runtime script, while excluding only `Scripts/Input/TouchActionButton.cs` and the future `Scripts/UI/**/*.cs` paths that require uGUI. It requires only the built-in Unity `2021.3.3f1` WebGL managed assemblies installed at `/Applications/Unity/Hub/Editor/2021.3.3f1/PlaybackEngines/WebGLSupport/Managed` and prints the excluded paths. The exclusion list is intentionally narrow so that another runtime adapter can never be skipped silently.

This is a C# compile gate only. It does not validate Unity serialization, scenes, physics execution, or Play Mode. The command fails with the missing assembly paths when the required local Unity WebGL support files are not installed, and it never copies Unity-generated assemblies into the repository.

The script prefers an installed SDK that already includes the `netstandard2.1` reference pack, keeping the check offline. Set `DOTNET_COMMAND` to an alternate `dotnet` executable when that SDK is installed elsewhere.

## Run the strict uGUI compile gate before publishing

After the publishing computer has imported `com.unity.ugui`, run the strict gate with its `UnityEngine.UI.dll` package assembly:

```bash
UNITY_UGUI_ASSEMBLY="/path/to/RiftRunner/Library/ScriptAssemblies/UnityEngine.UI.dll" \
  /path/to/repository/Tools/run-runtime-compile-check.sh --require-ugui
```

Strict mode is mandatory on the publishing computer: it requires `UNITY_UGUI_ASSEMBLY` or the default managed-directory `UnityEngine.UI.dll`, then compiles the uGUI/EventSystems smoke source and the excluded uGUI adapter paths in addition to the default runtime set. `UnityEngine.UIModule.dll` is not a substitute for the `UnityEngine.UI.dll` package assembly.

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

After package import, the strict uGUI compile gate above must pass before scene generation, Unity tests, or publishing claims. Full campaign generation creates `MainMenu`, `StageSelect`, five normal stages, and `CoreCitadel`, with menu, pause, settings, upgrade, and results UI wired from source.

Phase 2 adds Unity adapters and generated scenes around these tested subsystem APIs.

## Generate and verify the complete campaign source

From the repository root on the Unity-equipped Mac, set the editor path and run the gates in this order:

```bash
UNITY_EDITOR="/Applications/Unity/Hub/Editor/2021.3.3f1/Unity.app/Contents/MacOS/Unity"
mkdir -p artifacts
UNITY_UGUI_ASSEMBLY="$PWD/RiftRunner/Library/ScriptAssemblies/UnityEngine.UI.dll" Tools/run-runtime-compile-check.sh --require-ugui
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" -executeMethod RiftRunner.Editor.BuildAutomation.GenerateCampaign -logFile "$PWD/artifacts/generate-campaign.log"
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" -runTests -testPlatform EditMode -testResults "$PWD/artifacts/editmode.xml" -logFile "$PWD/artifacts/editmode.log"
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" -runTests -testPlatform PlayMode -testResults "$PWD/artifacts/playmode.xml" -logFile "$PWD/artifacts/playmode.log"
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" -executeMethod RiftRunner.Editor.BuildAutomation.BuildMacDevelopment -logFile "$PWD/artifacts/mac-build.log"
```

If the publishing computer upgrades the project to Unity 6.3, replace `UNITY_EDITOR` with that installed editor path and keep the same commands. Campaign generation is deterministic and recreates six scenes under `Assets/RiftRunner/Scenes/Campaign/` from tested layout plans. The older `GenerateVerticalSlice` entry point remains available as a focused smoke scene.

The same gates are wrapped by `Tools/run-unity-publishing-gates.sh`; see `docs/PUBLISHING_HANDOFF.md` for the one-command publishing-computer workflow and Android/iOS output entry points.
