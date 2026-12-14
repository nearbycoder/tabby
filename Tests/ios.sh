#!/usr/bin/env bash
set -eu
cd "$(dirname "$0")/.."
if [[ ! -d Builds/gems/gems/xcodeproj-1.28.1 ]]; then
  gem install xcodeproj -v 1.28.1 -i "$PWD/Builds/gems" --no-document
fi
export GEM_PATH="$PWD/Builds/gems:$(gem env gempath)"
ruby Tests/iOS/project.rb
# Each test starts without previous shifts or Safari data. Only delete the
# simulator created by this invocation. Leave user devices alone.
device="$(xcrun simctl create "Gizmo Night Shift Test $$" com.apple.CoreSimulator.SimDeviceType.iPhone-17 ${GIZMO_IOS_RUNTIME:+"$GIZMO_IOS_RUNTIME"})"
remove_test_simulator() {
  xcrun simctl shutdown "$device" >/dev/null 2>&1 || true
  xcrun simctl delete "$device"
}
trap remove_test_simulator EXIT
xcrun simctl bootstatus "$device" -b >/dev/null
if [[ -n "${GIZMO_WEB_QA:-}" ]]; then
  xcrun simctl openurl "$device" "${SITE_URL:-https://nearbycoder.github.io/tabby/}play/"
else
  xcrun simctl install "$device" Builds/Derived-Simulator/Build/Products/Release-iphonesimulator/GizmosNightShift.app
fi
dir="$PWD/Builds/iOS-uitest"
result="$dir/test-$(date +%s)"
xcodebuild -project "$dir/TestNight.xcodeproj" -scheme NightScreens -destination "id=$device" \
  -parallel-testing-enabled NO -derivedDataPath "$dir/Derived" -resultBundlePath "$result.xcresult" \
  test > "$dir/test.log" 2>&1 || {
    grep -iE 'error:|failure|failed' "$dir/test.log" | tail -12 |cut -c1-250
    exit 1
  }
xcrun xcresulttool export attachments --path "$result.xcresult" --output-path "$result"
tail -10 "$dir/test.log"
