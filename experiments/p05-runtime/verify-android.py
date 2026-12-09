"""Verify native Android logcat output; no simulated substitution."""
import pathlib
import math
import statistics
import json
import sys

expected = {(1,1,1):"f22889b5",(12345,256,120):"c21eae02",
            (12345,4096,240):"736e1ef5",(98765,256,120):"e5d23c02"}
lines = pathlib.Path(sys.argv[1]).read_text().splitlines()
assert not any("FAIL:" in line for line in lines), "Native app reported failure"
assert sum(line.strip() == "PASS" for line in lines) == 1, "Missing or duplicate completion"
seen = {}
for line in lines:
    if not line.startswith("case|"):
        continue
    _, seed, count, ticks, repeat, digest, ms, allocated, heap = line.split("|")
    case = (int(seed), int(count), int(ticks))
    key = (*case, int(repeat))
    assert key not in seen
    assert digest == expected[case], (case, digest)
    elapsed = float(ms)
    assert math.isfinite(elapsed) and elapsed >= 0
    assert int(allocated) >= -1 and int(heap) >= 0
    seen[key] = {"ms":elapsed,"allocated":int(allocated),"heap":int(heap)}
assert set(seen) == {(*case,r) for case in expected for r in range(5)}
print(json.dumps({"result":"pass","verified_samples":len(seen),
    "environment":"Android x64 emulator, not physical hardware",
    "cases":[{"case":list(case),"digest":digest,"median_ms":statistics.median(
        seen[(*case,r)]["ms"] for r in range(5))} for case,digest in expected.items()]},indent=2))
