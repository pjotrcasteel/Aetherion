"""Actual browser drawing, independent pixel probes, touch and controlled frame samples."""
import base64
import functools
import http.server
import io
import json
import math
import pathlib
import platform
import statistics
import threading
from PIL import Image
from playwright.sync_api import sync_playwright

root = pathlib.Path(__file__).resolve().parent
evidence = root / "evidence"
evidence.mkdir(exist_ok=True)
handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(root / "site"))

def near(actual, expected, tolerance=1):
    assert all(abs(a - b) <= tolerance for a, b in zip(actual, expected)), (actual, expected)

def info(page):
    return page.evaluate("window.probe.info()")

def pixel_probes(page, backend, name, far=False):
    page.evaluate("(name) => window.probe.choose(name)", backend)
    canvas = page.locator("#canvas2d" if backend == "canvas" else "#canvasgl")
    data = canvas.screenshot(path=str(evidence / f"{name}-{backend}.png"))
    img = Image.open(io.BytesIO(data)).convert("RGB")
    m = info(page)
    # Independent canonical expectations: near green cube at (1,1,1) overlaps far amber at (0,0,0).
    # Projection gives screen-center x, y-12 for top, x±12,y+6 for side interiors.
    rx, ry = img.width / m["width"], img.height / m["height"]
    colors = [(214,164,80),(171,131,64),(128,98,48)] if far else [(80,200,120),(64,160,96),(48,120,72)]
    for (dx, dy), color in zip([(0,-12),(12,6),(-12,6)],colors):
        near(img.getpixel((round((m["originX"]+dx)*rx), round((m["originY"]+dy)*ry))), color)
    near(img.getpixel((3,3)), (20,36,31))
    assert img.getcolors(maxcolors=img.width*img.height) is not None
    return {"backend":backend, "viewport":[m["width"],m["height"]],"dpr":m["dpr"],"geometry":m["geometryDigest"],"world":m["worldDigest"]}

def texture_probes(page, width):
    result = page.evaluate("window.probe.textureProbe()")
    palette = [(214,164,80),(80,200,120),(104,68,168),(226,185,140)]
    for backend in ("canvas","webgl"):
        raw = base64.b64decode(result[backend].split(",",1)[1])
        (evidence/f"texture-{width}-{backend}.png").write_bytes(raw)
        img = Image.open(io.BytesIO(raw)).convert("RGB")
        assert img.size == (result["size"],result["size"])
        for y in range(img.height):
            for x in range(img.width):
                expected = palette[(y>=img.height//2)*2+(x>=img.width//2)]
                near(img.getpixel((x,y)),expected,0)
    return {"viewport_width":width,"texels":4,"display_pixels_per_backend":result["size"]**2,"result":"pass"}

def percentile(values, p):
    s = sorted(values)
    return s[max(0, math.ceil(len(s)*p)-1)]

def summary(sample):
    f = sample["intervals"]
    assert f and all(math.isfinite(x) and x >= 0 for x in f + sample["submission"])
    assert sample["endRevision"] == sample["metadata"]["revision"]
    assert sample["endUploads"] == sample["metadata"]["uploads"]
    return {"backend":sample["backend"],"faces":sample["metadata"]["faceCount"],"frames":len(f),
            "frame_ms_p50":percentile(f,.5),"frame_ms_p95":percentile(f,.95),"frame_ms_p99":percentile(f,.99),
            "over_33_33ms":sum(x>33.333 for x in f),"cpu_submission_ms_median":statistics.median(sample["submission"]),
            "csharp_prep_ms":sample["metadata"]["prepMs"],"upload_ms":sample["metadata"]["uploadMs"],
            "upload_bytes_total":sample["metadata"]["uploadBytes"],"draw_calls_per_frame":sample["drawCallsPerFrame"],
            "gpu_ms":None,"js_heap":sample["heap"]}

with http.server.ThreadingHTTPServer(("127.0.0.1",0), handler) as server:
    threading.Thread(target=server.serve_forever,daemon=True).start()
    try:
        with sync_playwright() as pw:
            browser = pw.chromium.launch(args=["--use-gl=angle","--use-angle=swiftshader","--enable-unsafe-swiftshader"])
            tests, samples, depth_tests, texture_tests = [], [], [], []
            errors = []
            for width,height,dpr in [(390,844,1),(360,800,2)]:
                ctx = browser.new_context(viewport={"width":width,"height":height},device_scale_factor=dpr,is_mobile=True,has_touch=True)
                page = ctx.new_page()
                page.on("pageerror",lambda e: errors.append(str(e)))
                page.on("console",lambda msg: errors.append(msg.text) if msg.type=="error" else None)
                page.on("requestfailed",lambda req:errors.append(str(req.failure)))
                page.goto(f"http://127.0.0.1:{server.server_port}/Aetherion/")
                page.locator('#stage[data-ready="true"]').wait_for(timeout=90000)
                page.evaluate("window.probe.setScene(0)")
                original=info(page)
                assert original["faceCount"]==6 and original["voxelCount"]==2
                for backend in ("canvas","webgl"):
                    tests.append(pixel_probes(page,backend,f"canonical-{width}"))
                page.evaluate("window.probe.reverseFaces(true)")
                reverse=info(page)
                assert reverse["worldDigest"]==original["worldDigest"] and reverse["geometryDigest"]!=original["geometryDigest"]
                # Negative control: painter order changes the reference output; real depth test does not.
                depth_tests.append(pixel_probes(page,"canvas",f"reverse-{width}",far=True))
                depth_tests.append(pixel_probes(page,"webgl",f"reverse-{width}"))
                texture_tests.append(texture_probes(page,width))
                page.evaluate("window.probe.reverseFaces(false)")
                original=info(page)
                stage=page.locator("#stage").bounding_box()
                # Touch at projected ground origin maps to exactly (0,0), independently of DPR.
                page.touchscreen.tap(stage["x"]+original["originX"],stage["y"]+original["originY"])
                page.wait_for_function("document.querySelector('#intent').dataset.x !== undefined")
                actual=page.locator("#intent").evaluate("(e)=>[Number(e.dataset.x),Number(e.dataset.y)]")
                assert max(abs(x) for x in actual)<.06, actual
                # A genuine touch drag is delivered through Chromium CDP pointer events.
                cdp=ctx.new_cdp_session(page)
                x=stage["x"]+original["originX"]
                y=stage["y"]+original["originY"]
                cdp.send("Input.dispatchTouchEvent",{"type":"touchStart","touchPoints":[{"x":x,"y":y}]})
                cdp.send("Input.dispatchTouchEvent",{"type":"touchMove","touchPoints":[{"x":x+36,"y":y+24}]})
                cdp.send("Input.dispatchTouchEvent",{"type":"touchEnd","touchPoints":[]})
                page.wait_for_function("(r)=>window.probe.info().revision>r",arg=original["revision"])
                shifted=info(page)
                assert abs(shifted["originX"]-original["originX"]-36)<1
                assert abs(shifted["originY"]-original["originY"]-24)<1
                assert shifted["worldDigest"]==original["worldDigest"] and shifted["geometryDigest"]!=original["geometryDigest"]
                for backend in ("canvas","webgl"):
                    tests.append(pixel_probes(page,backend,f"panned-{width}"))
                # Resize actual viewport; projection recomputes but world identity remains fixed.
                page.set_viewport_size({"width":width-10,"height":height-20})
                page.wait_for_function("(r)=>window.probe.info().revision>r",arg=shifted["revision"])
                resized=info(page)
                assert resized["width"]==width-10 and resized["worldDigest"]==original["worldDigest"]
                for backend in ("canvas","webgl"):
                    tests.append(pixel_probes(page,backend,f"resized-{width}"))
                page.set_viewport_size({"width":width,"height":height})
                page.wait_for_function("(w)=>window.probe.info().width===w",arg=width)
                page.evaluate("window.probe.setScene(32)")
                for backend in ("canvas","webgl"):
                    page.evaluate("(b)=>window.probe.choose(b)",backend)
                    page.locator("#stage").screenshot(path=str(evidence/f"forest-{width}-{backend}.png"))
                if width==390:
                    capabilities=info(page)["capabilities"]
                    for size in (32,100,224):
                        page.evaluate("(s)=>window.probe.setScene(s)",size)
                        scene=info(page)
                        for repeat in range(3):
                            # Alternate backend order, same scene and camera.
                            for backend in (("canvas","webgl") if repeat%2==0 else ("webgl","canvas")):
                                raw=page.evaluate("([b])=>window.probe.bench(b,5000,15000)",[backend])
                                assert raw["metadata"]["geometryDigest"]==scene["geometryDigest"]
                                sample=summary(raw)
                                samples.append(sample)
                                (evidence/f"frames-{size}-{repeat}-{backend}.json").write_text(json.dumps(raw,indent=2))
                                print(json.dumps(sample),flush=True)
                ctx.close()
            assert not errors,errors
            report={"result":"pass","browser":browser.version,"environment":"desktop Chromium SwiftShader; emulated portrait, not physical hardware",
                    "platform":platform.platform(),"pixel_probe_runs":tests,"touch_and_resize_viewports":2,
                    "capabilities":capabilities,"samples":samples,"reversed_depth_tests":depth_tests,"texture_tests":texture_tests,
                    "notes":"Solid-color forest mesh; separate nearest-neighbor 2x2 texture diagnostic at two DPRs. GPU timing not instrumented; frame intervals are not GPU timing."}
            (evidence/"summary.json").write_text(json.dumps(report,indent=2))
            browser.close()
    finally:
        server.shutdown()
