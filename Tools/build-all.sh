#!/usr/bin/env bash
# Release build for macOS hosts with Unity's target modules installed.
set -euo pipefail
cd "$(dirname "$0")/.."
Tests/simulation.sh
Tools/unity.sh StandaloneOSX Build.Player
Tools/unity.sh Win64 Build.Player
Tools/unity.sh Linux64 Build.Player
Tools/unity.sh WebGL Build.Player
Tools/build-android.sh
Tools/unity.sh iOS Build.Simulator
Tools/build-xcode.sh simulator
Tools/unity.sh iOS Build.Player
Tools/build-xcode.sh device
Tools/unity.sh StandaloneOSX Build.Prepare
Tools/package.sh
