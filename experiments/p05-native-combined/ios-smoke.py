"""Native simulator only; no physical-device claim."""
import json
import pathlib
import plistlib
import subprocess
import time


def run(*args, timeout=30):
    return subprocess.check_output(args, text=True, stderr=subprocess.STDOUT, timeout=timeout)


def sim(*args, timeout=30):
    return run("xcrun", "simctl", *args, timeout=timeout)


def app_container(udid, bundle, query=sim, sleep=time.sleep):
    """Resolve an existing app data directory, retrying only transient timeouts."""
    for attempt in range(3):
        try:
            value = query("get_app_container", udid, bundle, "data", timeout=30).strip()
            try:
                container = pathlib.Path(value)
                valid = bool(value) and container.is_absolute() and container.is_dir()
            except (OSError, ValueError):
                valid = False
                container = None
            if not valid:
                raise RuntimeError("Invalid simulator data container: " + repr(value))
            return container
        except subprocess.TimeoutExpired:
            if attempt == 2:
                raise
            print(f"Simulator container lookup timed out; retry {attempt + 1}/2", flush=True)
            sleep(2)


def main():
    out = pathlib.Path("evidence/ios")
    app, = list(pathlib.Path("Ios/bin/Release").glob("*/iossimulator-arm64/*.app"))
    info = plistlib.loads((app / "Info.plist").read_bytes())
    bundle = info["CFBundleIdentifier"]
    assert bundle == "org.aetherion.nativecombined.ios"
    executable = app / info["CFBundleExecutable"]
    arch = run("lipo", "-archs", str(executable))
    assert arch.strip() == "arm64", arch
    platform = run("xcrun", "vtool", "-show-build", str(executable))
    assert "IOSSIMULATOR" in platform.upper(), platform
    (out / "binary-platform.txt").write_text(platform)
    runtimes = sim("list", "runtimes", "-j")
    (out / "runtimes.json").write_text(runtimes)
    runtime = "com.apple.CoreSimulator.SimRuntime.iOS-27-2"
    assert any(r["identifier"] == runtime and r["isAvailable"] for r in json.loads(runtimes)["runtimes"])
    udid = sim("create", "Aetherion P05 native combined", "com.apple.CoreSimulator.SimDeviceType.iPhone-17", runtime, timeout=90).strip()
    try:
        (out / "boot.txt").write_text(sim("boot", udid, timeout=90))
        (out / "bootstatus.txt").write_text(sim("bootstatus", udid, "-b", timeout=300))
        (out / "install.txt").write_text(sim("install", udid, str(app), timeout=300))
        data = app_container(udid, bundle)
        (out / "launch.txt").write_text(sim("launch", udid, bundle, "--native-smoke", timeout=90))
        result = data / "Documents" / "native-smoke.json"
        deadline = time.monotonic() + 120
        while not result.is_file() and time.monotonic() < deadline:
            time.sleep(1)
        assert result.is_file(), "No native simulator evidence"
        (out / "native-smoke.json").write_bytes(result.read_bytes())
        (out / "screenshot.txt").write_text(sim("io", udid, "screenshot", str(out / "screenshot.png")))
    finally:
        try:
            sim("shutdown", udid, timeout=60)
        finally:
            sim("delete", udid, timeout=60)


if __name__ == "__main__":
    main()
