#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "$0")/.." && pwd)"
project_path="$repo_root/RiftRunner"
artifacts="$repo_root/artifacts"
unity_editor="${UNITY_EDITOR:?Set UNITY_EDITOR to the Unity executable on the publishing computer.}"
ugui_assembly="${UNITY_UGUI_ASSEMBLY:-$project_path/Library/ScriptAssemblies/UnityEngine.UI.dll}"

mkdir -p "$artifacts"

UNITY_UGUI_ASSEMBLY="$ugui_assembly" "$repo_root/Tools/run-runtime-compile-check.sh" --require-ugui
"$unity_editor" -batchmode -quit -projectPath "$project_path" \
  -executeMethod RiftRunner.Editor.BuildAutomation.PreparePublishingProject \
  -logFile "$artifacts/generate-campaign.log"
"$unity_editor" -batchmode -quit -projectPath "$project_path" \
  -runTests -testPlatform EditMode -testResults "$artifacts/editmode.xml" \
  -logFile "$artifacts/editmode.log"
"$unity_editor" -batchmode -quit -projectPath "$project_path" \
  -runTests -testPlatform PlayMode -testResults "$artifacts/playmode.xml" \
  -logFile "$artifacts/playmode.log"
"$unity_editor" -batchmode -quit -projectPath "$project_path" \
  -executeMethod RiftRunner.Editor.BuildAutomation.BuildMacDevelopment \
  -logFile "$artifacts/mac-development-build.log"

echo "Unity verification gates passed. Reports are in $artifacts."
