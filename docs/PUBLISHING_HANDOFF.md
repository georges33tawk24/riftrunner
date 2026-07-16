# Rift Runner Publishing Handoff

## What is automated

- deterministic generation of `MainMenu`, `StageSelect`, five normal stages, and the Core Citadel boss stage;
- build settings ordering with the main menu first;
- landscape-left/right orientation and application id `com.georges.riftrunner`;
- strict runtime/uGUI compilation, EditMode tests, PlayMode tests, and a Mac development smoke build;
- Android development APK, Android release AAB, and iOS Xcode-project generation entry points.

## One-command Unity verification

Open the repository on the Unity computer once so Unity imports packages and creates `Library/ScriptAssemblies/UnityEngine.UI.dll`. Then run from the repository root:

```bash
UNITY_EDITOR="/Applications/Unity/Hub/Editor/6000.3.0f1/Unity.app/Contents/MacOS/Unity" \
  Tools/run-unity-publishing-gates.sh
```

Use the actual installed Unity executable path if the version differs. Unity 2021.3.3f1 is the source compatibility baseline; Unity 6.3 may perform a one-time project upgrade.

## Platform outputs

After the verification command succeeds:

```bash
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" \
  -executeMethod RiftRunner.Editor.BuildAutomation.BuildAndroidDevelopment
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" \
  -executeMethod RiftRunner.Editor.BuildAutomation.BuildAndroidAppBundle
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD/RiftRunner" \
  -executeMethod RiftRunner.Editor.BuildAutomation.ExportIosXcodeProject
```

Outputs are written under `Builds/AndroidDevelopment`, `Builds/AndroidRelease`, and `Builds/iOS`.

## Unavoidable account and signing steps

These cannot be safely embedded in the repository:

- install Android and iOS build-support modules in Unity Hub if absent;
- select or create the Android release keystore and enter its private passwords in Unity/CI secrets;
- open the generated iOS project in Xcode, select the Apple developer team, and create the signed archive;
- create the App Store Connect and Google Play Console listings, provide privacy/support URLs and screenshots, complete content-rating/data-safety forms, and submit the signed builds.

Do not claim store readiness until strict compilation, scene generation, both Unity test suites, and target-platform builds all succeed on the publishing computer.
