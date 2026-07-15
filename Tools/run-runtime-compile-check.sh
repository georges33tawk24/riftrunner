#!/bin/sh
set -eu

case "$0" in
    */*) script_path=$0 ;;
    *) script_path=$(command -v "$0") ;;
esac

script_directory=$(CDPATH= cd -- "$(dirname "$script_path")" && pwd)
repository_root=$(CDPATH= cd -- "$script_directory/.." && pwd)
unity_managed_directory=${UNITY_WEBGL_MANAGED_DIRECTORY:-/Applications/Unity/Hub/Editor/2021.3.3f1/PlaybackEngines/WebGLSupport/Managed}

missing_assemblies=''
for assembly in \
    UnityEngine.CoreModule.dll \
    UnityEngine.Physics2DModule.dll \
    UnityEngine.InputLegacyModule.dll \
    UnityEngine.UI.dll
do
    if [ ! -f "$unity_managed_directory/$assembly" ]; then
        missing_assemblies="${missing_assemblies}\n  - $unity_managed_directory/$assembly"
    fi
done

if [ -n "$missing_assemblies" ]; then
    printf '%s\n' 'Unity runtime compile check cannot run because required Unity 2021.3 WebGL managed assemblies are missing:' >&2
    printf '%b\n' "$missing_assemblies" >&2
    printf '%s\n' 'UnityEngine.UI.dll supplies the UnityEngine.EventSystems interfaces used by this check.' >&2
    printf '%s\n' 'Install the matching Unity WebGL support files; do not copy generated assembly files into this repository.' >&2
    exit 1
fi

dotnet build "$repository_root/Tools/RiftRunner.UnityCompileCheck/RiftRunner.UnityCompileCheck.csproj" \
    -p:UnityManagedDirectory="$unity_managed_directory"
