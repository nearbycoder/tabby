#!/usr/bin/env bash
# Build a local simulator app or a device binary ready for signing in Xcode.
set -eu
cd "$(dirname "$0")/.."
case "${1:-device}" in
  simulator) dir="Simulator"; sdk=iphonesimulator; destination="generic/platform=iOS Simulator" ;;
  device) dir="iOS"; sdk=iphoneos; destination="generic/platform=iOS" ;;
  *) echo 'Choose simulator or device.' >&2; exit 1 ;;
esac
log="$PWD/Builds/xcode-$dir.log"
xcodebuild -project "Builds/$dir/Unity-iPhone.xcodeproj" -scheme Unity-iPhone -configuration Release \
  -sdk "$sdk" -destination "$destination" -derivedDataPath "$PWD/Builds/Derived-$dir" \
  CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO CODE_SIGN_IDENTITY='' \
  ENABLE_USER_SCRIPT_SANDBOXING=NO build >"$log" 2>&1 || {
    grep -i -E 'error:|failed|xcodebuild: error' "$log" | cut -c1-260 | tail -24
    exit 1
  }
tail -3 "$log"
ls -dh "$PWD/Builds/Derived-$dir/Build/Products/Release-$sdk/"*.app
