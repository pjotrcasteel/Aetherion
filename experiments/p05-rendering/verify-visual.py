"""Actual portrait captures and optional visual workload validation; no concept-art substitutes."""
import functools
import http.server
import io
import json
import math
import pathlib
import statistics
import threading
from PIL import Image, ImageChops
from playwright.sync_api import sync_playwright

root = pathlib.Path(__file__).resolve().parent
evidence = root / "evidence" / "visual"
evidence.mkdir(parents=True, exist_ok=True)
handler = functools.partial(http.server.SimpleHTTPRequestHandler, directory=str(root / "site"))

def info(page):
    return page.evaluate("window.probe.info()")

def capture(page, name, full=False):
    target = evidence / (name + ".png")
    raw = page.screenshot(path=str(target)) if full else page.locator("#canvasgl").screenshot(path=str(target))
    return Image.open(io.BytesIO(raw)).convert("RGB")

def same_world(a,b):
    assert a["worldDigest"] == b["worldDigest"]
    assert a["geometryDigest"] == b["geometryDigest"]
    assert a["revision"] == b["revision"] and a["uploads"] == b["uploads"]

def percentile(values,p):
    return sorted(values)[max(0,math.ceil(len(values)*p)-1)]

def summary(sample,enabled):
    intervals=sample["intervals"]
    assert intervals and sum(intervals)>=9990
    assert all(math.isfinite(x) and x>=0 for x in intervals+sample["submission"])
    assert sample["endRevision"]==sample["metadata"]["revision"]
    assert sample["endUploads"]==sample["metadata"]["uploads"]
    assert sample["drawCallsPerFrame"]==(3 if enabled else 2)
    return {"effects":enabled,"faces":sample["metadata"]["faceCount"],"frames":len(intervals),
            "p50":percentile(intervals,.5),"p95":percentile(intervals,.95),"p99":percentile(intervals,.99),
            "long":sum(x>33.333 for x in intervals),"submission_median":statistics.median(sample["submission"]),
            "prep_ms":sample["metadata"]["prepMs"],"upload_ms":sample["metadata"]["uploadMs"],
            "upload_bytes_total":sample["metadata"]["uploadBytes"],"draws":sample["drawCallsPerFrame"],
            "heap":sample["heap"],"gpu_ms":None}

with http.server.ThreadingHTTPServer(("127.0.0.1",0),handler) as server:
    threading.Thread(target=server.serve_forever,daemon=True).start()
    try:
        with sync_playwright() as pw:
            browser=pw.chromium.launch(args=["--use-gl=angle","--use-angle=swiftshader","--enable-unsafe-swiftshader"])
            tests,samples,errors=[],[],[]
            for w,h,dpr in [(390,844,1),(360,800,2)]:
                ctx=browser.new_context(viewport={"width":w,"height":h},device_scale_factor=dpr,is_mobile=True,has_touch=True)
                page=ctx.new_page()
                page.on("pageerror",lambda e: errors.append(str(e)))
                page.on("console",lambda msg:errors.append(msg.text) if msg.type=="error" else None)
                page.on("requestfailed",lambda req:errors.append(str(req.failure)))
                page.goto(f"http://127.0.0.1:{server.server_port}/Aetherion/")
                page.locator('#stage[data-ready="true"]').wait_for(timeout=90000)
                page.evaluate("window.probe.setScene(-2)")
                m=info(page)
                assert m["visual"] and not m["effects"] and m["faceCount"]==6
                img=capture(page,f"material-{w}")
                rx,ry=img.width/m["width"],img.height/m["height"]
                # Near cube at (1,1,1), independent C# texture lookup: top 220, right 255, left 232.
                for (dx,dy),color,tone in [((0,-12),(80,200,120),220),((12,6),(64,160,96),255),((-12,6),(48,120,72),232)]:
                    actual=img.getpixel((round((m["originX"]+dx)*rx),round((m["originY"]+dy)*ry)))
                    expected=tuple(round(v*tone/255) for v in color)
                    assert max(abs(a-b) for a,b in zip(actual,expected))<=1,(actual,expected)
                page.evaluate("window.probe.setScene(-1)")
                page.evaluate("window.probe.setEffects(false)")
                off=info(page)
                assert 224*224<off["voxelCount"]<55000 and off["treeCount"]==18 and off["vegetationCount"]>50
                assert off["spriteCount"]==off["treeCount"]+off["vegetationCount"]+1 and off["visual"] and len(off["fireFrames"])==8
                atlas=off["spriteAtlasInfo"]
                assert (atlas["width"],atlas["height"])==(256,128) and len(atlas["treeRegions"])==6 and len(atlas["vegetationRegions"])==4
                assert all(r["opaque"]>0 and r["transparent"]>0 and r["colors"]>=3 for r in atlas["treeRegions"])
                assert all(r["opaque"]>0 and r["transparent"]>0 and r["colors"]>=2 for r in atlas["vegetationRegions"])
                page.evaluate("window.probe.setSpritesVisible(false)")
                terrain_only=capture(page,f"terrain-only-{w}")
                same_world(off,info(page))
                page.evaluate("window.probe.setSpritesVisible(true)")
                dark=capture(page,f"forest-{w}-base")
                assert ImageChops.difference(terrain_only,dark).getbbox() is not None, "sprite pass must render actual pixels"
                capture(page,f"portrait-{w}-base",True)
                page.evaluate("window.probe.setEffects(true)")
                on=info(page)
                same_world(off,on)
                lit=capture(page,f"forest-{w}-lit")
                capture(page,f"portrait-{w}-lit",True)
                assert ImageChops.difference(dark,lit).getbbox() is not None
                assert len(lit.getcolors(lit.width*lit.height))>40
                frames=[]
                for phase in range(8):
                    page.evaluate("(p)=>window.probe.setPhase(p)",phase)
                    frame=capture(page,f"motion-{w}-{phase}")
                    frames.append(frame)
                    same_world(on,info(page))
                assert len({frame.tobytes() for frame in frames})>=4,"Fire frame animation did not change"
                frames[0].save(evidence/f"motion-{w}.gif",save_all=True,append_images=frames[1:],duration=125,loop=0,disposal=2)
                stage=page.locator("#stage").bounding_box()
                page.touchscreen.tap(stage["x"]+on["originX"],stage["y"]+stage["height"]*.6)
                page.wait_for_function("document.querySelector('#intent').dataset.x !== undefined")
                cdp=ctx.new_cdp_session(page)
                x,y=stage["x"]+stage["width"]/2,stage["y"]+stage["height"]*.6
                cdp.send("Input.dispatchTouchEvent",{"type":"touchStart","touchPoints":[{"x":x,"y":y}]})
                cdp.send("Input.dispatchTouchEvent",{"type":"touchMove","touchPoints":[{"x":x+20,"y":y+15}]})
                cdp.send("Input.dispatchTouchEvent",{"type":"touchEnd","touchPoints":[]})
                page.wait_for_function("(r)=>window.probe.info().revision>r",arg=on["revision"])
                shifted=info(page)
                assert shifted["worldDigest"]==on["worldDigest"] and shifted["geometryDigest"]!=on["geometryDigest"]
                assert abs(shifted["originX"]-on["originX"]-20)<1
                capture(page,f"forest-{w}-panned")
                page.evaluate("window.probe.setScene(-1)")
                stable=info(page)
                assert stable["geometryDigest"]==on["geometryDigest"]
                tests.append({"viewport":[w,h],"dpr":dpr,"world":on["worldDigest"],"geometry":on["geometryDigest"],
                              "faces":on["faceCount"],"voxels":on["voxelCount"],"sprites":on["spriteCount"],"trees":on["treeCount"],"vegetation":on["vegetationCount"],"sprite_atlas":atlas,"material_probes":3,"motion_frames":8})
                if w==390:
                    capabilities=stable["capabilities"]
                    for repeat in range(3):
                        for enabled in ([False,True] if repeat%2==0 else [True,False]):
                            page.evaluate("(e)=>window.probe.setEffects(e)",enabled)
                            raw=page.evaluate("window.probe.bench('webgl',3000,10000)")
                            assert raw["metadata"]["geometryDigest"]==stable["geometryDigest"]
                            assert raw["metadata"]["worldDigest"]==stable["worldDigest"]
                            sample=summary(raw,enabled)
                            samples.append(sample)
                            (evidence/f"frames-{repeat}-{enabled}.json").write_text(json.dumps(raw,indent=2))
                            print(json.dumps(sample),flush=True)
                # Bounded mutation baseline: compare real rendered pixels, not only digests.
                page.evaluate("window.probe.setScene(-3)")
                page.evaluate("window.probe.setEffects(false)")
                before=info(page)
                before_image=capture(page,f"impact-{w}-before")
                page.evaluate("window.probe.focusImpact(true)")
                close_before=info(page)
                close_before_image=capture(page,f"impact-{w}-close-before")
                assert close_before["worldDigest"]==before["worldDigest"] and close_before["scale"]>before["scale"]
                page.evaluate("window.probe.focusImpact(false)")
                before=info(page)
                reference_removed=page.evaluate("window.probe.impact(false)")
                reference=info(page)
                reference_image=capture(page,f"impact-{w}-reference")
                assert reference_removed>0 and before["voxelCount"]-reference["voxelCount"]==reference_removed
                assert before["worldDigest"]!=reference["worldDigest"] and before["geometryDigest"]!=reference["geometryDigest"]
                assert reference["impact"]["stoneRemoved"]>0 and reference["impact"]["groundRemoved"]>0
                assert before["elevatedVoxelCount"]-reference["elevatedVoxelCount"]==reference["impact"]["stoneRemoved"]
                assert reference["impact"]["stoneRemoved"]+reference["impact"]["groundRemoved"]==reference_removed
                assert ImageChops.difference(before_image,reference_image).getbbox() is not None
                page.evaluate("window.probe.setScene(-3)")
                page.evaluate("window.probe.setEffects(false)")
                reset=info(page)
                assert reset["worldDigest"]==before["worldDigest"] and reset["geometryDigest"]==before["geometryDigest"]
                local_removed=page.evaluate("window.probe.impact(true)")
                local=info(page)
                local_image=capture(page,f"impact-{w}-after")
                assert local_removed==reference_removed and local["worldDigest"]==reference["worldDigest"]
                assert local["geometryDigest"]==reference["geometryDigest"]
                assert ImageChops.difference(reference_image,local_image).getbbox() is None
                assert local["impact"]["candidateCells"]<reference["impact"]["candidateCells"]
                assert local["impact"]["stoneRemoved"]==reference["impact"]["stoneRemoved"]
                assert local["impact"]["groundRemoved"]==reference["impact"]["groundRemoved"]
                print(json.dumps({"reference_mode":reference["lastUploadMode"],"localized_mode":local["lastUploadMode"],
                    "before_capacity":reset["bufferCapacityBytes"],"after_capacity":local["bufferCapacityBytes"],
                    "patch":local["lastPatch"]}),flush=True)
                assert reference["lastUploadMode"]=="full" and local["lastUploadMode"]=="patch"
                transfer=local["uploadBytes"]-reset["uploadBytes"]
                reference_transfer=reference["uploadBytes"]-before["uploadBytes"]
                assert 0<transfer<reference_transfer
                assert transfer==local["lastPatch"]["transferredBytes"]
                assert local["lastPatch"]["newLength"]==reference_transfer
                assert local["lastPatch"]["capacityBytes"]>=reference_transfer
                assert local["lastPatch"]["newLength"]>local["lastPatch"]["oldLength"]
                assert local["lastPatch"]["capacityBytes"]==reset["bufferCapacityBytes"]==local["bufferCapacityBytes"]
                assert 0<reset["bufferCapacityBytes"]-local["lastPatch"]["oldLength"]<=1024*1024
                assert local["lastPatch"]["prefixBytes"]+transfer+local["lastPatch"]["suffixBytes"]==reference_transfer
                assert page.evaluate("window.probe.impact(true)")==0
                same_world(local,info(page))
                page.evaluate("window.probe.setEffects(true)")
                capture(page,f"impact-{w}-lit")
                same_world(local,info(page))
                tests[-1]["mutation"]={"removed":local_removed,"before_world":before["worldDigest"],
                    "after_world":local["worldDigest"],"geometry":local["geometryDigest"],
                    "reference":reference["impact"],"localized":local["impact"],
                    "reference_full_upload_bytes":reference["uploadBytes"]-before["uploadBytes"],
                    "localized_patch_upload_bytes":transfer,"patch":local["lastPatch"],
                    "reference_upload_ms":reference["uploadMs"],"localized_upload_ms":local["uploadMs"]}
                page.evaluate("window.probe.setEffects(false)")
                page.evaluate("window.probe.focusImpact(true)")
                close_after=info(page)
                close_after_image=capture(page,f"impact-{w}-close-after")
                assert close_after["worldDigest"]==local["worldDigest"]
                assert close_after["scale"]==close_before["scale"]
                assert ImageChops.difference(close_before_image,close_after_image).getbbox() is not None
                page.evaluate("window.probe.setEffects(true)")
                capture(page,f"impact-{w}-close-lit")
                same_world(close_after,info(page))
                # Compare the same committed scene and camera with culling disabled/enabled.
                # All sprites remain in the batch; terrain remains one draw.
                culling_results=[]
                for focused in [False,True]:
                    page.evaluate("window.probe.setCulling(false)")
                    page.evaluate("(f)=>window.probe.focusImpact(f)",focused)
                    for enabled in [False,True]:
                        page.evaluate("(e)=>window.probe.setEffects(e)",enabled)
                        page.evaluate("window.probe.setCulling(false)")
                        full=info(page)
                        full_img=capture(page,f"culling-{w}-{focused}-{enabled}-full")
                        page.evaluate("window.probe.setCulling(true)")
                        reduced=info(page)
                        reduced_img=capture(page,f"culling-{w}-{focused}-{enabled}-reduced")
                        assert full["worldDigest"]==reduced["worldDigest"]
                        assert full["voxelCount"]==reduced["voxelCount"] and full["spriteCount"]==reduced["spriteCount"]
                        assert 0<reduced["faceCount"]<full["faceCount"]
                        assert reduced["cullingMetrics"]["submittedFaces"]==reduced["faceCount"]
                        assert reduced["cullingMetrics"]["totalFaces"]==full["faceCount"]
                        assert ImageChops.difference(full_img,reduced_img).getbbox() is None
                        culling_results.append({"focused":focused,"effects":enabled,"full_faces":full["faceCount"],
                            "submitted_faces":reduced["faceCount"],"full_prep_ms":full["prepMs"],"culled_prep_ms":reduced["prepMs"],
                            "metrics":reduced["cullingMetrics"],"culled_upload_bytes":reduced["uploadBytes"]-full["uploadBytes"]})
                # Pan near a region boundary and verify again at exactly the same camera.
                page.evaluate("window.probe.setEffects(false)")
                stage=page.locator("#stage").bounding_box()
                page.mouse.move(stage["x"]+stage["width"]/2,stage["y"]+stage["height"]/2)
                page.mouse.down()
                page.mouse.move(stage["x"]+stage["width"]/2+37,stage["y"]+stage["height"]/2-21)
                page.mouse.up()
                page.wait_for_function("(r)=>window.probe.info().revision>r",arg=reduced["revision"])
                panned=info(page)
                panned_img=capture(page,f"culling-{w}-panned-reduced")
                page.evaluate("window.probe.setCulling(false)")
                panned_full=info(page)
                assert panned["originX"]==panned_full["originX"] and panned["originY"]==panned_full["originY"]
                assert panned["worldDigest"]==panned_full["worldDigest"]
                assert ImageChops.difference(panned_img,capture(page,f"culling-{w}-panned-full")).getbbox() is None
                # Combined mutation path from an already culled baseline.
                page.evaluate("window.probe.setScene(-3)")
                page.evaluate("window.probe.setEffects(false)")
                page.evaluate("window.probe.setCulling(true)")
                combined_before=info(page)
                assert page.evaluate("window.probe.impact(true)")==local_removed
                combined=info(page)
                assert combined["worldDigest"]==local["worldDigest"]
                assert combined["faceCount"]<local["faceCount"] and combined["culling"]
                cache=combined["cullingMetrics"]
                assert cache["cacheHit"] and 0<cache["rebuiltRegions"]<cache["reusedRegions"]
                assert cache["reusedRegions"]+cache["rebuiltRegions"]==cache["totalRegions"]
                combined_img=capture(page,f"culling-{w}-combined-impact")
                assert ImageChops.difference(combined_img,local_image).getbbox() is None
                tests[-1]["culling"]=culling_results
                tests[-1]["combined"]={"before_faces":combined_before["faceCount"],"after_faces":combined["faceCount"],
                    "mode":combined["lastUploadMode"],"transferred_bytes":combined["uploadBytes"]-combined_before["uploadBytes"],
                    "cache":cache}
                print(json.dumps({"viewport":w,"culling":culling_results,"combined":tests[-1]["combined"]}),flush=True)
                # Actual browser parity and alternating preparation samples after the impact.
                packing_samples=[]
                for focused in [False,True]:
                    page.evaluate("(f)=>window.probe.focusImpact(f)",focused)
                    for culled_mode in [False,True]:
                        page.evaluate("(e)=>window.probe.setCulling(e)",culled_mode)
                        page.evaluate("window.probe.setReferencePacking(false)")
                        expected=info(page)
                        expected_img=capture(page,f"packing-{w}-{focused}-{culled_mode}-direct")
                        for trial in range(3):
                            for reference_mode in ([True,False] if trial%2==0 else [False,True]):
                                page.evaluate("(e)=>window.probe.setReferencePacking(e)",reference_mode)
                                packed=info(page)
                                assert packed["referencePacking"]==reference_mode
                                assert packed["worldDigest"]==expected["worldDigest"] and packed["geometryDigest"]==expected["geometryDigest"]
                                assert packed["faceCount"]==expected["faceCount"]
                                packing_samples.append({"focused":focused,"culled":culled_mode,"trial":trial,
                                    "reference":reference_mode,"prep_ms":packed["prepMs"],"faces":packed["faceCount"]})
                        page.evaluate("window.probe.setReferencePacking(true)")
                        assert ImageChops.difference(expected_img,capture(page,f"packing-{w}-{focused}-{culled_mode}-reference")).getbbox() is None
                        page.evaluate("window.probe.setReferencePacking(false)")
                tests[-1]["packing"]=packing_samples
                print(json.dumps({"viewport":w,"packing":packing_samples}),flush=True)
                ctx.close()
            assert not errors,errors
            report={"result":"pass","browser":browser.version,"environment":"desktop Chromium SwiftShader software, not physical hardware",
                    "capabilities":capabilities,"tests":tests,"samples":samples,
                    "notes":"Base and lit use identical C# geometry; material sample actual mesh path, optional world-anchored dappled tint and approximate tree ground shade, depth-tested cosmetic flame. No physical shadow rays, volumetric rays or final artwork. GPU execution timing unavailable."}
            (evidence/"summary.json").write_text(json.dumps(report,indent=2))
            browser.close()
    finally:
        server.shutdown()
