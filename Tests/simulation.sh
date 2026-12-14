#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
mono="${MONO_BIN:-/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge/bin}"
mkdir -p Builds
"$mono/mcs" -langversion:latest -debug -out:Builds/Simulation.exe Game/Assets/Scripts/{Catalog,Model,Progression,Spirits,Toys}.cs Tests/Simulation.cs Tests/Tricks.cs
"$mono/mono" --debug Builds/Simulation.exe
