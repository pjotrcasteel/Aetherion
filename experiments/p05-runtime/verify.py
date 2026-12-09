"""Static browser-host verification; Python oracle is test-only, not a game runtime."""
import functools
import http.server
import json
import os
import platform
import pathlib
import statistics
import threading
import time

from playwright.sync_api import sync_playwright

EXPECTED = {
    (1, 1, 1): "f22889b5",
    (12345, 256, 120): "c21eae02",
    (12345, 4096, 240): "736e1ef5",
    (98765, 256, 120): "e5d23c02",
}

def parse(text):
    result = {}
    for line in text.splitlines():
        if not line.startswith("case|"):
            continue
        _, seed, count, ticks, repeat, digest, ms, allocated, heap = line.split("|")
        scenario = (int(seed), int(count), int(ticks))
        key = (*scenario, int(repeat))
        assert key not in result, key
        assert digest == EXPECTED[scenario], (scenario, digest)
        assert float(ms) >= 0 and int(allocated) >= -1 and int(heap) >= 0
        result[key] = {"digest": digest, "ms": float(ms),
                       "allocated": int(allocated), "managed_heap": int(heap)}
    assert set(result) == {(*case, r) for case in EXPECTED for r in range(5)}
    return result

def summarize(rows):
    return [{"case": list(case), "digest": EXPECTED[case],
             "median_ms": statistics.median(rows[(*case, r)]["ms"] for r in range(5)),
             "samples": [rows[(*case, r)] for r in range(5)]}
            for case in EXPECTED]

root = pathlib.Path(__file__).resolve().parent
evidence = root / "evidence"
site = root / "site"
published = site / "Aetherion"
handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(site))
with http.server.ThreadingHTTPServer(("127.0.0.1", 0), handler) as server:
    threading.Thread(target=server.serve_forever, daemon=True).start()
    try:
        with sync_playwright() as playwright:
            executable = os.environ.get("CHROMIUM_EXECUTABLE")
            browser = playwright.chromium.launch(**({"executable_path": executable} if executable else {}))
            context = browser.new_context(viewport={"width": 390, "height": 844}, has_touch=True, is_mobile=True)
            page = context.new_page()
            errors = []
            page.on("pageerror", lambda exc: errors.append(str(exc)))
            page.on("requestfailed", lambda request: errors.append(f"{request.url}: {request.failure}"))
            page.on("response", lambda response: errors.append(f"HTTP {response.status}: {response.url}") if response.status >= 400 else None)
            start = time.perf_counter()
            page.goto(f"http://127.0.0.1:{server.server_port}/Aetherion/", wait_until="load")
            result = page.locator('#result[data-ready="true"]')
            result.wait_for(timeout=90000)
            raw = result.inner_text()
            elapsed = (time.perf_counter() - start) * 1000
            (evidence / "browser.txt").write_text(raw + "\n", encoding="utf-8")
            assert not errors, errors
            headless = parse((evidence / "headless.txt").read_text(encoding="utf-8"))
            browser_rows = parse(raw)
            assert {key: value["digest"] for key, value in headless.items()} == {
                key: value["digest"] for key, value in browser_rows.items()}
            files = [p for p in published.rglob("*") if p.is_file()]
            report = {"result": "pass", "browser": browser.version,
                      "environment": "desktop Chromium, emulated portrait viewport; not physical mobile",
                      "platform": platform.platform(),
                      "startup_to_result_ms": elapsed,
                      "publish_total_bytes": sum(p.stat().st_size for p in files),
                      "publish_uncompressed_file_bytes": sum(p.stat().st_size for p in files if p.suffix not in {".br", ".gz"}),
                      "headless": summarize(headless), "browser_samples": summarize(browser_rows)}
            (evidence / "comparison.json").write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
            print(json.dumps(report, indent=2))
            browser.close()
    finally:
        server.shutdown()
