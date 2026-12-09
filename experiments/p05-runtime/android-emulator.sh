#!/usr/bin/env bash
set -euo pipefail
mkdir -p evidence/android
sdk="${ANDROID_HOME:?Android SDK required}"
apk="$(find AndroidProbe/bin -type f -name '*-Signed.apk' -print -quit)"
test -n "$apk"
# Release APK must actually contain both ABIs; packaging does not prove arm64 execution.
python - "$apk" <<'PY' | tee evidence/android/apk-abis.txt
import sys,zipfile
with zipfile.ZipFile(sys.argv[1]) as z:
    names=z.namelist()
    for abi in ('x86_64','arm64-v8a'):
        libraries = [n for n in names if n.startswith('lib/'+abi+'/') and n.endswith('.so')]
        assert libraries, abi
        print(abi, len(libraries), 'native libraries')
PY
test -r /dev/kvm && test -w /dev/kvm
image='system-images;android-35;google_apis;x86_64'
"$sdk/cmdline-tools/latest/bin/sdkmanager" "platform-tools" "emulator" "$image"
export PATH="$sdk/platform-tools:$sdk/emulator:$PATH"
test -x "$sdk/platform-tools/adb"
adb version | tee evidence/android/adb-version.txt
qemu="$sdk/emulator/qemu/linux-x86_64/qemu-system-x86_64"
test -x "$qemu"
# The official launcher supplies its own bundled-library search paths.
# Direct QEMU ldd without that environment reports false missing libraries.
LD_LIBRARY_PATH="$sdk/emulator/lib64:$sdk/emulator/lib64/qt/lib:$sdk/emulator/lib64/gles_swiftshader" ldd "$qemu" | tee evidence/android/emulator-libraries.txt
# Keep ldd diagnostic only: the actual launcher, boot and app checks are authoritative.
"$sdk/emulator/emulator" -version 2>&1 | tee evidence/android/emulator-version.txt
"$sdk/emulator/emulator" -accel-check 2>&1 | tee evidence/android/acceleration.txt
adb start-server
printf 'no\n' | "$sdk/cmdline-tools/latest/bin/avdmanager" create avd --force -n aetherion-p05 -k "$image"
"$sdk/emulator/emulator" -avd aetherion-p05 -no-window -no-audio -no-snapshot -no-boot-anim -gpu swiftshader_indirect > evidence/android/emulator.txt 2>&1 &
emu=$!
trap 'adb logcat -d > evidence/android/full-logcat.txt 2>&1 || true; adb emu kill || true; kill "$emu" 2>/dev/null || true' EXIT
timeout 240 adb wait-for-device || { cat evidence/android/emulator.txt; exit 1; }
for i in $(seq 1 120); do
    if [[ "$(adb shell getprop sys.boot_completed | tr -d '\r')" == 1 ]]; then break; fi
    if ! kill -0 "$emu" 2>/dev/null; then cat evidence/android/emulator.txt; exit 1; fi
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
