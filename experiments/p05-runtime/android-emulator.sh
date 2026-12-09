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
timeout -k 10s 240s "$sdk/cmdline-tools/latest/bin/sdkmanager" "platform-tools" "emulator" "$image"
export PATH="$sdk/platform-tools:$sdk/emulator:$PATH"
test -x "$sdk/platform-tools/adb"
adb version | tee evidence/android/adb-version.txt
qemu="$sdk/emulator/qemu/linux-x86_64/qemu-system-x86_64"
test -x "$qemu"
# The official launcher supplies its own bundled-library search paths.
# Direct QEMU ldd without that environment reports false missing libraries.
LD_LIBRARY_PATH="$sdk/emulator/lib64:$sdk/emulator/lib64/qt/lib:$sdk/emulator/lib64/gles_swiftshader" ldd "$qemu" | tee evidence/android/emulator-libraries.txt
# Keep ldd diagnostic only: the actual launcher, boot and app checks are authoritative.
timeout -k 5s 30s "$sdk/emulator/emulator" -version 2>&1 | tee evidence/android/emulator-version.txt
timeout -k 5s 30s "$sdk/emulator/emulator" -accel-check 2>&1 | tee evidence/android/acceleration.txt
# Explicit shared AVD paths for Java avdmanager and the native emulator launcher.
export ANDROID_USER_HOME="${RUNNER_TEMP:-$(mktemp -d)}/aetherion-android"
export ANDROID_AVD_HOME="$ANDROID_USER_HOME/avd"
mkdir -p "$ANDROID_AVD_HOME"
name=aetherion-p05
echo "Creating AVD in $ANDROID_AVD_HOME"
timeout -k 5s 30s adb start-server
printf 'no\n' | timeout -k 5s 120s "$sdk/cmdline-tools/latest/bin/avdmanager" create avd --force -n "$name" -k "$image" -p "$ANDROID_AVD_HOME/$name.avd"
timeout -k 5s 30s "$sdk/cmdline-tools/latest/bin/avdmanager" list avd | tee evidence/android/avdmanager-list.txt
find "$ANDROID_USER_HOME" -maxdepth 3 -type f -print > evidence/android/avd-files.txt
test -s "$ANDROID_AVD_HOME/$name.ini"
test -s "$ANDROID_AVD_HOME/$name.avd/config.ini"
cp "$ANDROID_AVD_HOME/$name.ini" evidence/android/avd-registration.txt
timeout -k 5s 30s "$sdk/emulator/emulator" -list-avds | tee evidence/android/emulator-avds.txt
grep -Fx "$name" evidence/android/emulator-avds.txt
echo "Launching verified AVD"
"$sdk/emulator/emulator" -avd "$name" -port 5554 -no-window -no-audio -no-snapshot -no-boot-anim -gpu swiftshader_indirect > evidence/android/emulator.txt 2>&1 &
emu=$!
device=emulator-5554
cleanup() {
    rc=$?
    trap - EXIT
    set +e
    timeout -k 5s 15s adb -s "$device" logcat -d > evidence/android/full-logcat.txt 2>&1
    timeout -k 5s 10s adb -s "$device" emu kill > evidence/android/emulator-stop.txt 2>&1
    kill "$emu" 2>/dev/null
    if [[ "$rc" != 0 ]]; then tail -100 evidence/android/emulator.txt; fi
    exit "$rc"
}
trap cleanup EXIT
# Poll bounded commands, check process liveness, never wait on a missing device.
deadline=$((SECONDS + 300))
while (( SECONDS < deadline )); do
    kill -0 "$emu" 2>/dev/null || { echo "Emulator exited before boot"; exit 1; }
    boot="$(timeout -k 2s 5s adb -s "$device" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r' || true)"
    if [[ "$boot" == 1 ]]; then break; fi
    sleep 3
done
test "${boot:-}" = 1
echo "Android boot completed"
timeout -k 5s 20s adb -s "$device" shell getprop > evidence/android/device.txt
timeout -k 5s 120s adb -s "$device" install "$apk" | tee evidence/android/install.txt
grep -Fx Success evidence/android/install.txt
timeout -k 5s 20s adb -s "$device" logcat -c
timeout -k 5s 60s adb -s "$device" shell am start -W -n org.aetherion.runtimeprobe/org.aetherion.runtimeprobe.MainActivity | tee evidence/android/launch.txt
deadline=$((SECONDS + 120))
while (( SECONDS < deadline )); do
    kill -0 "$emu" 2>/dev/null || { echo "Emulator exited during probe"; exit 1; }
    timeout -k 2s 10s adb -s "$device" logcat -d -s AETH_RUNTIME:I -v raw > evidence/android/runtime.txt
    if grep -Eq '^(PASS|FAIL:)' evidence/android/runtime.txt; then break; fi
    sleep 2
done
python verify-android.py evidence/android/runtime.txt | tee evidence/android/summary.json
