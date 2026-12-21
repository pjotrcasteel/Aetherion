"""Minimal runtime diagnostic; strict C# replay is a separate required check."""
import json,sys,pathlib
p=pathlib.Path(sys.argv[1])
r=json.loads((p/"native-smoke.json").read_text())
assert r["platform"]==sys.argv[2] and r["source_sha"]==sys.argv[3]
assert r["error"] is None and r["active_elapsed_us"]>=3_000_000 and not r["completed_5_min"]
assert sum(f["submitted"] for f in r["native_frames"])>=20
assert r["native_frames"][-1]["tick"]>0
assert (p/"screenshot.png").read_bytes().startswith(b"\x89PNG\r\n\x1a\n")
print("PASS short native runtime submissions and screenshot capture; NOT physical or pacing acceptance")
