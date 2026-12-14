#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
mono="${MONO_BIN:-/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/bin}"
mkdir -p Builds
"$mono/mcs" -langversion:latest -optimize -out:Builds/Balance.exe Game/Assets/Scripts/{Catalog,Model,Progression,Spirits,Toys}.cs Tests/Balance.cs
"$mono/mono" Builds/Balance.exe "$@"
