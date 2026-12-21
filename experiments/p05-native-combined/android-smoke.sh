#!/usr/bin/env bash
set -euo pipefail
out=evidence/android
sdk="${ANDROID_HOME:?}"
app=org.aetherion.nativecombined
apk="$(find Android/bin -name '*-Signed.apk' -type f -print -quit)"
test -n "$apk"
test -r /dev/kvm && test -w /dev/kvm
image='system-images;android-35;google_apis;x86_64'
timeout 300 "$sdk/cmdline-tools/latest/bin/sdkmanager" "platform-tools" "emulator" "$image"
export PATH="$sdk/platform-tools:$sdk/emulator:$PATH"
export ANDROID_USER_HOME="$RUNNER_TEMP/aetherion-native-combined"
export ANDROID_AVD_HOME="$ANDROID_USER_HOME/avd"
mkdir -p "$ANDROID_AVD_HOME"
printf 'no\n' | timeout 120 "$sdk/cmdline-tools/latest/bin/avdmanager" create avd --force -n combined -k "$image" -p "$ANDROID_AVD_HOME/combined.avd"
timeout 30 adb start-server
emulator -avd combined -port 5554 -no-window -no-audio -no-snapshot -no-boot-anim -gpu swiftshader_indirect > "$out/emulator.log" 2>&1 &
emu=$!
device=emulator-5554
cleanup() {
  set +e
  timeout 15 adb -s "$device" logcat -d > "$out/logcat.txt"
  timeout 10 adb -s "$device" emu kill
  kill "$emu" 2>/dev/null
}
trap cleanup EXIT
deadline=$((SECONDS+300))
while ((SECONDS<deadline)); do
  kill -0 "$emu"
  boot="$(timeout 5 adb -s "$device" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r' || true)"
  [[ "$boot" == 1 ]] && break
  sleep 3
done
test "${boot:-}" = 1
timeout 30 adb -s "$device" shell getprop > "$out/device.txt"
timeout 120 adb -s "$device" install "$apk" | tee "$out/install.txt"
grep -Fx Success "$out/install.txt"
timeout 60 adb -s "$device" shell am start -W -n "$app/$app.MainActivity" --ez native-smoke true | tee "$out/launch.txt"
path="/sdcard/Android/data/$app/files/native-smoke.json"
deadline=$((SECONDS+120))
while ((SECONDS<deadline)); do
  kill -0 "$emu"
  if timeout 10 adb -s "$device" pull "$path" "$out/native-smoke.json" > "$out/pull.txt" 2>&1; then break; fi
  sleep 2
done
test -s "$out/native-smoke.json"
timeout 10 adb -s "$device" exec-out screencap -p > "$out/screenshot.png"
test -s "$out/screenshot.png"
