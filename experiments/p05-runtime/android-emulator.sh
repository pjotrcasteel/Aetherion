#!/usr/bin/env bash
set -euo pipefail
mkdir -p evidence/android
sdk="${ANDROID_HOME:?Android SDK required}"
apk="$(find AndroidProbe/bin -type f -name '*-Signed.apk' -print -quit)"
test -n "$apk"
# Release APK must actually contain both ABIs; packaging does not prove arm64 execution.
python - "$apk" <<'PY'
import sys,zipfile
with zipfile.ZipFile(sys.argv[1]) as z:
    names=z.namelist()
    for abi in ('x86_64','arm64-v8a'):
        assert any(n.startswith('lib/'+abi+'/') and n.endswith('.so') for n in names), abi
PY
test -r /dev/kvm && test -w /dev/kvm
image='system-images;android-35;google_apis;x86_64'
"$sdk/cmdline-tools/latest/bin/sdkmanager" "$image"
printf 'no\n' | "$sdk/cmdline-tools/latest/bin/avdmanager" create avd --force -n aetherion-p05 -k "$image"
"$sdk/emulator/emulator" -avd aetherion-p05 -no-window -no-audio -no-snapshot -no-boot-anim -gpu swiftshader_indirect > evidence/android/emulator.txt 2>&1 &
emu=$!
trap 'adb logcat -d > evidence/android/full-logcat.txt 2>&1 || true; adb emu kill || true; kill "$emu" 2>/dev/null || true' EXIT
timeout 240 adb wait-for-device
for i in $(seq 1 120); do
    if [[ "$(adb shell getprop sys.boot_completed | tr -d '\r')" == 1 ]]; then break; fi
    sleep 2
done
test "$(adb shell getprop sys.boot_completed | tr -d '\r')" == 1
adb shell getprop > evidence/android/device.txt
adb install "$apk"
adb logcat -c
adb shell am start -W -n org.aetherion.runtimeprobe/org.aetherion.runtimeprobe.MainActivity
for i in $(seq 1 60); do
    adb logcat -d -s AETH_RUNTIME:I -v raw > evidence/android/runtime.txt
    if grep -Eq '^(PASS|FAIL:)' evidence/android/runtime.txt; then break; fi
    sleep 2
done
python verify-android.py evidence/android/runtime.txt | tee evidence/android/summary.json
