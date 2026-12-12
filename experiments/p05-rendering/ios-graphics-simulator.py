"""Run a fresh real Apple simulator with explicit command deadlines and evidence."""
import json
import pathlib
import plistlib
import subprocess
import sys
import time

root = pathlib.Path(__file__).resolve().parent
evidence = root / "evidence" / "ios-graphics"
evidence.mkdir(parents=True, exist_ok=True)
bundle = "org.aetherion.iosgraphicsprobe"

def run(args, seconds=30, log=None):
    print("+", *args, flush=True)
    started = time.monotonic()
    outcome = "error"
    try:
        completed = subprocess.run(args, text=True, stdout=subprocess.PIPE,
                                   stderr=subprocess.PIPE, timeout=seconds)
        if log:
            (evidence / log).write_text(completed.stdout + completed.stderr)
        outcome = str(completed.returncode)
        if completed.returncode:
            raise RuntimeError(f"Command failed {completed.returncode}: {completed.stderr}\n{completed.stdout}")
        return completed.stdout
    except subprocess.TimeoutExpired as exc:
        outcome = "timeout"
        def decoded(value):
            return value.decode(errors="replace") if isinstance(value, bytes) else (value or "")
        if log:
            (evidence / log).write_text(decoded(exc.stdout) + decoded(exc.stderr)
                                        + f"\nTimed out after {seconds}s\n")
        raise
    finally:
        elapsed = round(time.monotonic() - started, 3)
        with (evidence / "commands.jsonl").open("a") as stream:
            stream.write(json.dumps({"args": args, "timeout_seconds": seconds,
                                     "elapsed_seconds": elapsed, "outcome": outcome}) + "\n")
        print(f"Command outcome: {outcome}, elapsed {elapsed}s", flush=True)


def sim(*args, seconds=30, log=None):
    return run(["xcrun", "simctl", *args], seconds, log)

def main():
    apps = list((root / "IosGraphics" / "bin" / "Release").glob("*/iossimulator-arm64/*.app"))
    assert len(apps) == 1, apps
    app = apps[0]
    with (app / "Info.plist").open("rb") as stream:
        info = plistlib.load(stream)
    assert info["CFBundleIdentifier"] == bundle
    executable = app / info["CFBundleExecutable"]
    arch = run(["lipo", "-archs", str(executable)], log="binary-arch.txt")
    assert arch.strip() == "arm64", arch
    platform = run(["xcrun", "vtool", "-show-build", str(executable)], log="binary-platform.txt")
    assert "IOSSIMULATOR" in platform.upper(), platform
    run(["du", "-sk", str(app)], log="app-size-kib.txt")
    runtimes = json.loads(sim("list", "runtimes", "-j", log="runtimes.json"))["runtimes"]
    compatible = [r for r in runtimes if r.get("isAvailable") and
                  r["identifier"] == "com.apple.CoreSimulator.SimRuntime.iOS-27-2"]
    assert compatible, "Xcode 27.2-compatible iOS 27.2 simulator runtime missing"
    runtime = sorted(compatible, key=lambda x: x["identifier"])[-1]
    devices = json.loads(sim("list", "devicetypes", "-j", log="devicetypes.json"))["devicetypes"]
    device_type = next((d for d in devices if d["identifier"] ==
                        "com.apple.CoreSimulator.SimDeviceType.iPhone-17"), None)
    assert device_type is not None, "iPhone 17 simulator profile unavailable"
    udid = sim("create", "Aetherion P05 Graphics", device_type["identifier"], runtime["identifier"],
               seconds=90, log="create.txt").strip()
    assert udid
    (evidence / "selected-device.json").write_text(json.dumps(
        {"udid": udid, "device_type": device_type, "runtime": runtime}, indent=2))
    try:
        sim("boot", udid, seconds=90, log="boot.txt")
        sim("bootstatus", udid, "-b", seconds=300, log="bootstatus.txt")
        # Global device enumeration can stall on a busy CoreSimulator service
        # even after this exact device has booted. Check the selected device,
        # not unrelated installed runtimes or simulator profiles.
        for attempt in range(1,3):
            try:
                sim("spawn", udid, "launchctl", "list", seconds=75,
                    log=f"services-before-install-{attempt}.txt")
                break
            except subprocess.TimeoutExpired:
                if attempt==2:
                    raise
                print("Selected-device readiness timed out once; retrying only the read-only probe", flush=True)
        sim("install", udid, str(app), seconds=300, log="install.txt")
        data = pathlib.Path(sim("get_app_container", udid, bundle, "data", log="container.txt").strip())
        result = data / "Documents" / "graphics-result.txt"
        names=("canonical","reverse","forest","repeated","grove","grove-terrain","grove-lit","grove-restored","grove-recreated")
        verifier=str(root / "verify-ios-graphics.py")
        def capture(destination,tag):
            destination.mkdir(parents=True,exist_ok=True)
            assert not result.exists(), "Stale app result"
            launched=sim("launch",udid,bundle,seconds=90,log=f"launch{tag}.txt")
            deadline=time.monotonic()+120
            while not result.is_file() and time.monotonic()<deadline:
                time.sleep(1)
            assert result.is_file(), "No result published by the launched native app"
            target=destination/"graphics.txt"
            target.write_bytes(result.read_bytes())
            result_lines=target.read_text().splitlines()
            if result_lines.count("PASS")!=1 or any("FAIL:" in line for line in result_lines):
                raise RuntimeError("Native Metal probe failed or incomplete:\n"+target.read_text())
            for name in names:
                (destination/(name+".rgba")).write_bytes((result.parent/(name+".rgba")).read_bytes())
            # The result file can appear before UIKit commits the preview to the screen.
            # Poll the actual screen against the raw lit frame, retaining failed attempts.
            # CoreSimulator screenshot itself can stall on a loaded hosted runner.
            # Retry only this read-only operation, with a unique capture per attempt.
            # Keep the unchanged visual comparison mandatory for both launches.
            for attempt in range(1,4):
                candidate=destination/f"screen-attempt-{attempt}.png"
                try:
                    sim("io",udid,"screenshot",str(candidate),seconds=60,log=f"screenshot{tag}-{attempt}.txt")
                    candidate.replace(destination/"simulator.png")
                    run([sys.executable,verifier,str(target),"--screen-ready"],seconds=15,log=f"screen{tag}-{attempt}.txt")
                    break
                except (subprocess.TimeoutExpired,RuntimeError) as exc:
                    screen=destination/"simulator.png"
                    if screen.exists():
                        screen.replace(destination/f"screen-rejected-{attempt}.png")
                    print(f"Capture attempt {attempt} failed: {exc}",flush=True)
                    if attempt==3:
                        raise
                    time.sleep(1)
            summary=run([sys.executable,verifier,str(target)],seconds=30,log=f"summary{tag}.json")
            print(summary)
            return launched.strip()
        first=capture(evidence,"")
        sim("terminate",udid,bundle,seconds=60,log="terminate.txt")
        # Remove every prior native output so a stale file cannot satisfy the new process.
        for path in [result,result.with_suffix(".txt.tmp"),*(result.parent/(name+".rgba") for name in names)]:
            path.unlink(missing_ok=True)
        relaunched=evidence/"relaunch"
        second=capture(relaunched,"-relaunch")
        assert first!=second, "Expected a new process identifier after terminate"
        assert (evidence/"graphics.txt").read_bytes()==(relaunched/"graphics.txt").read_bytes()
        for name in names:
            assert (evidence/(name+".rgba")).read_bytes()==(relaunched/(name+".rgba")).read_bytes(),name
        (evidence/"lifecycle.json").write_text(json.dumps({"result":"pass","first_launch":first,"second_launch":second,
            "exact_rgba_matches":len(names),"lifecycle":"terminate and cold process relaunch, not suspension/resumption"},indent=2))
    finally:
        for args, limit, log in [
            # Avoid global enumeration in cleanup; retain selected-device logs.
            (["spawn", udid, "log", "show", "--last", "10m", "--style", "compact", "--predicate",
              'process == "installd" OR process == "mobile_installation_proxy" OR subsystem == "com.apple.MobileInstallation"'], 45, "installation-log.txt"),
            (["spawn", udid, "log", "show", "--last", "5m", "--predicate",
              'process == "IosGraphics"'], 30, "app-log.txt"),
            (["shutdown", udid], 30, "shutdown.txt"),
            (["delete", udid], 30, "delete.txt"),
        ]:
            try:
                sim(*args, seconds=limit, log=log)
            except Exception as exc:
                print(f"Cleanup/diagnostic warning: {exc}", flush=True)

if __name__ == "__main__":
    main()
