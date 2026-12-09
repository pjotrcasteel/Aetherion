"""Summarize measured trials, without inferring actual game/device performance."""
import json
import math
import pathlib
import statistics
import sys

CASES = {
    (1, 1, 1): "f22889b5",
    (12345, 256, 120): "c21eae02",
    (12345, 4096, 240): "736e1ef5",
    (98765, 256, 120): "e5d23c02",
}

def median(values):
    assert values and all(math.isfinite(v) and v >= 0 for v in values)
    return statistics.median(values)

def summarize(directory):
    reports = [json.loads((directory / f"trial-{i}.json").read_text()) for i in range(1, 4)]
    results = {}
    for case, digest in CASES.items():
        samples = []
        for report in reports:
            assert report["result"] == "pass"
            assert len(report["browser_samples"]) == len(CASES)
            assert len(report["headless"]) == len(CASES)
            browser_case, = [c for c in report["browser_samples"] if tuple(c["case"]) == case]
            headless_case, = [c for c in report["headless"] if tuple(c["case"]) == case]
            for observed in (browser_case, headless_case):
                assert observed["digest"] == digest
                assert len(observed["samples"]) == 5
                assert all(s["digest"] == digest for s in observed["samples"])
            samples.extend(browser_case["samples"])
        results["/".join(map(str, case))] = {
            "digest": digest,
            "samples": len(samples),
            "median_ms": median([s["ms"] for s in samples]),
            "min_ms": min(s["ms"] for s in samples),
            "max_ms": max(s["ms"] for s in samples),
            "median_allocated_bytes": median([s["allocated"] for s in samples]) if all(s["allocated"] >= 0 for s in samples) else None,
        }
    first = reports[0]
    for report in reports:
        for key in ("browser", "platform", "publish_total_bytes", "publish_uncompressed_file_bytes"):
            assert report[key] == first[key], key
    return {
        "browser": first["browser"],
        "platform": first["platform"],
        "verified_browser_samples": sum(x["samples"] for x in results.values()),
        "median_startup_to_result_ms": median([r["startup_to_result_ms"] for r in reports]),
        "publish_total_bytes": first["publish_total_bytes"],
        "publish_uncompressed_file_bytes": first["publish_uncompressed_file_bytes"],
        "publish_seconds": float((directory / "publish-seconds.txt").read_text()),
        "cases": results,
    }

def main():
    root = pathlib.Path(sys.argv[1])
    il, aot = (summarize(root / mode) for mode in ("il", "aot"))
    assert il["browser"] == aot["browser"] and il["platform"] == aot["platform"]
    ratios = {}
    for case, baseline in il["cases"].items():
        candidate = aot["cases"][case]
        ratios[case] = baseline["median_ms"] / candidate["median_ms"] if candidate["median_ms"] > 0 and baseline["median_ms"] > 0 else None
    print(json.dumps({
        "result": "pass",
        "scope": "synthetic integer workload, desktop Chromium, same runner; not a mobile or gameplay benchmark",
        "il": il,
        "aot": aot,
        "il_over_aot_median_time_ratio": ratios,
        "uncompressed_size_ratio": aot["publish_uncompressed_file_bytes"] / il["publish_uncompressed_file_bytes"],
    }, indent=2, allow_nan=False))

if __name__ == "__main__":
    main()
