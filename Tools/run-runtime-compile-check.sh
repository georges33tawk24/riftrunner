#!/bin/sh
set -eu

case "$0" in
    */*) script_path=$0 ;;
    *) script_path=$(command -v "$0") ;;
esac

script_directory=$(CDPATH= cd -- "$(dirname "$script_path")" && pwd)
repository_root=$(CDPATH= cd -- "$script_directory/.." && pwd)
unity_managed_directory=${UNITY_WEBGL_MANAGED_DIRECTORY:-/Applications/Unity/Hub/Editor/2021.3.3f1/PlaybackEngines/WebGLSupport/Managed}
require_ugui=false

if [ -n "${DOTNET_COMMAND:-}" ]; then
    dotnet_command=$DOTNET_COMMAND
elif [ -x /usr/local/share/dotnet/dotnet ] && [ -d /usr/local/share/dotnet/packs/NETStandard.Library.Ref/2.1.0 ]; then
    # Prefer the SDK that already carries the netstandard2.1 reference pack so
    # the compile gate remains usable without a NuGet download.
    dotnet_command=/usr/local/share/dotnet/dotnet
else
    dotnet_command=$(command -v dotnet)
fi

if [ "${1:-}" = '--require-ugui' ]; then
    require_ugui=true
    shift
fi

if [ "$#" -ne 0 ]; then
    printf '%s\n' 'Usage: run-runtime-compile-check.sh [--require-ugui]' >&2
    exit 2
fi

unity_ugui_assembly_path=${UNITY_UGUI_ASSEMBLY:-$unity_managed_directory/UnityEngine.UI.dll}

missing_assemblies=''
for assembly in \
    UnityEngine.CoreModule.dll \
    UnityEngine.Physics2DModule.dll \
    UnityEngine.InputLegacyModule.dll
do
    if [ ! -f "$unity_managed_directory/$assembly" ]; then
        missing_assemblies="${missing_assemblies}\n  - $unity_managed_directory/$assembly"
    fi
done

if [ -n "$missing_assemblies" ]; then
    printf '%s\n' 'Unity runtime compile check cannot run because required Unity 2021.3 WebGL managed assemblies are missing:' >&2
    printf '%b\n' "$missing_assemblies" >&2
    printf '%s\n' 'Install the matching Unity WebGL support files; do not copy generated assembly files into this repository.' >&2
    exit 1
fi

if [ "$require_ugui" = true ] && [ ! -f "$unity_ugui_assembly_path" ]; then
    printf '%s\n' 'Strict uGUI runtime compile check cannot run because UnityEngine.UI.dll is missing:' >&2
    printf '%s\n' "  - $unity_ugui_assembly_path" >&2
    printf '%s\n' 'UnityEngine.UI.dll is supplied by com.unity.ugui and provides UnityEngine.UI and UnityEngine.EventSystems.' >&2
    printf '%s\n' 'UnityEngine.UIModule.dll is a built-in engine module and is not a substitute.' >&2
    printf '%s\n' 'Set UNITY_UGUI_ASSEMBLY to the package assembly produced or installed on the Unity publishing computer.' >&2
    exit 1
fi

if [ "$require_ugui" = false ]; then
    printf '%s\n' 'Local default mode excludes uGUI adapters: RiftRunner/Assets/RiftRunner/Scripts/Input/TouchActionButton.cs and RiftRunner/Assets/RiftRunner/Scripts/UI/**/*.cs.' >&2
fi

(
    cd "$repository_root"
    "$dotnet_command" build Tools/RiftRunner.UnityCompileCheck/RiftRunner.UnityCompileCheck.csproj \
        -p:UnityManagedDirectory="$unity_managed_directory" \
        -p:RequireUGUI="$require_ugui" \
        -p:UnityUGUIAssemblyPath="$unity_ugui_assembly_path"
)
