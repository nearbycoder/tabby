# Source this file from the project root to isolate test devices from existing AVDs.
export ANDROID_PLAYER="${ANDROID_PLAYER:-/Applications/Unity/Hub/Editor/6000.3.29f1/PlaybackEngines/AndroidPlayer}"
export ANDROID_HOME="$ANDROID_PLAYER/SDK"
export JAVA_HOME="$ANDROID_PLAYER/OpenJDK"
export ANDROID_AVD_HOME="$PWD/Builds/Android-Test/avds"
export PATH="$ANDROID_HOME/platform-tools:$ANDROID_HOME/cmdline-tools/21.0/bin:$ANDROID_HOME/build-tools/36.0.0:$ANDROID_HOME/emulator:$PATH"
export NIGHT_EMULATOR="Gizmo_Android_36"
mkdir -p "$ANDROID_AVD_HOME"
