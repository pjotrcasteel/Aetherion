"""Desktop Chromium (emulated portrait touch viewport), not physical-device acceptance."""
import argparse
import csv
import functools
import http.server
import io
import json
from pathlib import Path
import threading
from playwright.sync_api import sync_playwright

p=argparse.ArgumentParser(); p.add_argument("wwwroot",type=Path); p.add_argument("evidence",type=Path); a=p.parse_args()
a.evidence.mkdir(parents=True,exist_ok=True)
handler=functools.partial(http.server.SimpleHTTPRequestHandler,directory=str(a.wwwroot.resolve()))
server=http.server.ThreadingHTTPServer(("127.0.0.1",0),handler)
threading.Thread(target=server.serve_forever,daemon=True).start()
console=[]; browser_errors=[]; page=None
try:
    with sync_playwright() as pw:
        browser=pw.chromium.launch()
        page=browser.new_page(viewport={"width":390,"height":844},is_mobile=True,has_touch=True,accept_downloads=True)
        page.on("pageerror",lambda error:browser_errors.append(str(error)))
        page.on("console",lambda message:console.append({"type":message.type,"text":message.text}))
        page.goto(f"http://127.0.0.1:{server.server_port}/")
        page.wait_for_selector('#status[data-ready="true"]',timeout=120000)
        page.locator('#calibrate').click();page.wait_for_function("Number(document.querySelector('#status').dataset.tick || 0) >= 20",timeout=120000)
        stage=page.locator('#stage').bounding_box();page.touchscreen.tap(stage['x']+stage['width']/2,stage['y']+stage['height']/2)
        page.screenshot(path=str(a.evidence/'desktop-touch-viewport.png'))
        page.locator('#pause').click();page.wait_for_selector('#status[data-state="paused"]');before=page.locator('#status').get_attribute('data-tick')
        page.wait_for_timeout(500);assert page.locator('#status').get_attribute('data-tick')==before
        page.locator('#pause').click();page.wait_for_function("n=>Number(document.querySelector('#status').dataset.tick || 0)>n",arg=int(before),timeout=120000)
        page.wait_for_selector('#status[data-state="complete"]',timeout=120000)
        with page.expect_download(timeout=120000) as download:
            page.locator('#export').click()
        download.value.save_as(a.evidence/'desktop-browser-export.json')
        report=json.loads((a.evidence/'desktop-browser-export.json').read_text())
        assert report['platform_claim']=='unverified_operator_observation' and not report['completed_5_min'] and report['completed_calibration']
        assert report['pressure_mode']=='calibrated-v1' and 25000<=report['pressure_threshold_us']<=100000
        assert all(sum(f['raf_interval_us'] for f in report['calibration_frames'] if f['phase']==phase)>=10000000 for phase in ('idle','render'))
        assert report['source_sha']==(a.wwwroot/'source-sha.txt').read_text().strip()
        assert len(report['protected_digest'])==64 and len(report['browser_frames'])>0
        assert any(row['pointer_type']=='touch' for row in csv.DictReader(io.StringIO(report['touch_csv'])))
        assert any(row['event']=='pause' for row in csv.DictReader(io.StringIO(report['lifecycle_csv'])))
        assert any(row['event']=='resume' for row in csv.DictReader(io.StringIO(report['lifecycle_csv'])))
        rows=list(csv.DictReader(io.StringIO(report['workload_csv'])));assert len(rows)==len(report['browser_frames'])
        assert not browser_errors,browser_errors
        browser.close()
    (a.evidence/'desktop-browser-checks.txt').write_text('PASS: C# host, idle/render/live calibration with observed browser callback samples, emulated touch, explicit pause/frozen tick/resume, exported evidence. NOT physical device, thermal or platform suspension evidence.\n')
    print('PASS desktop browser diagnostic')
finally:
    (a.evidence/'desktop-browser-console.json').write_text(json.dumps({'console':console,'page_errors':browser_errors},indent=2))
    server.shutdown();server.server_close()
