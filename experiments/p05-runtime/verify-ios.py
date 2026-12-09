"""Verify the actual iOS app's atomic result file; never generate substitute evidence."""
import json
import math
import pathlib
import statistics
import sys
from oracle import CASES, reference

def verify(raw):
    expected = {(seed, count, ticks): digest for seed, count, ticks, digest in CASES}
    for case, digest in expected.items():
        assert reference(*case) == digest
    lines = raw.splitlines()
    assert not any(line.startswith("FAIL:") for line in lines), "App reported failure"
    assert lines and lines[-1] == "PASS", "Missing completion"
    assert lines.count("PASS") == 1, "Duplicate completion"
    seen = {}
    for line in lines[:-1]:
        tag, seed, count, ticks, repeat, digest, ms, allocated, heap = line.split("|")
        assert tag == "case"
        case = (int(seed), int(count), int(ticks))
        key = (*case, int(repeat))
        assert key not in seen, key
        assert digest == expected[case], (case, digest)
        elapsed = float(ms)
        assert math.isfinite(elapsed) and elapsed >= 0
        assert int(allocated) >= -1 and int(heap) >= 0
        seen[key] = {"ms": elapsed, "allocated": int(allocated), "heap": int(heap)}
    assert set(seen) == {(*case, r) for case in expected for r in range(5)}
    return {"result": "pass", "verified_samples": len(seen),
            "environment": "iOS ARM64 simulator, not physical hardware",
            "cases": [{"case": list(case), "digest": digest,
                       "median_ms": statistics.median(seen[(*case, r)]["ms"] for r in range(5)),
                       "samples": [seen[(*case, r)] for r in range(5)]}
                      for case, digest in expected.items()]}

if __name__ == "__main__":
    print(json.dumps(verify(pathlib.Path(sys.argv[1]).read_text()), indent=2, allow_nan=False))
