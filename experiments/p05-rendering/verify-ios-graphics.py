"""Verify actual Metal texture readback from launched iOS simulator app."""
import hashlib
import json
from pathlib import Path
import sys
from PIL import Image, ImageChops

target=Path(sys.argv[1])
root=target.parent
lines=target.read_text().splitlines()
assert not any("FAIL:" in line for line in lines),lines
assert lines.count("PASS")==1
assert "DEPTH|forward|PASS" in lines and "DEPTH|reverse|PASS" in lines
assert any(line.startswith("DEVICE|") and len(line)>7 for line in lines)
frames={p[1]:p for p in (line.split("|") for line in lines if line.startswith("FRAME|"))}
grove_names={"grove","grove-terrain","grove-lit","grove-restored","grove-recreated"}
assert set(frames)=={"canonical","reverse","forest","repeated"}|grove_names
grove=next(line.split("|") for line in lines if line.startswith("GROVE|"))
assert grove[1:3]==["174","0"]
assert all(frames[name][4:7]==["51584","00b9e9018794b592b57cb957343519cc183440104a1e470694722e98823e6e1e","6f1d24b2523c183488b7881c37289f884c6cd206825e458ae25362d273f93efd"] for name in grove_names)
assert frames["canonical"][2:6]==frames["reverse"][2:6] and frames["canonical"][6]!=frames["reverse"][6]
assert frames["forest"][2:]==frames["repeated"][2:]
assert frames["canonical"][4]=="6" and frames["forest"][4]=="12004"
# Exact shared C# scene and camera digests from verified Android artifact 16450703177.
assert frames["canonical"][5:7]==["4372d801a0b52d61b615987610e94fdfc43e919b0c0cf2a2869691c2de7598dc","b79e888ca8a367e960de7228888fda32cc59f131df920d7cc5ecf2c92a9f1511"]
assert frames["forest"][5:7]==["63610b79714b4f32abfc2ff801029b8edf0085acbeaf6814ff6567cfef174878","686215fb5ff4788eb54a14f2f30938f2fd54f86bd4faf3a9661718fc6e1a0ad8"]
images={}
for name,frame in frames.items():
    assert frame[2:4]==["320","640"]
    raw=(root/(name+".rgba")).read_bytes()
    assert len(raw)==320*640*4 and hashlib.sha256(raw).hexdigest()==frame[7]
    image=Image.frombytes("RGBA",(320,640),raw).convert("RGB")
    if name not in grove_names:
        assert image.getpixel((0,0))==(20,36,31)
    colors=image.getcolors(maxcolors=320*640)
    assert colors and len(colors)>3
    if name in ("canonical","reverse"):
        for target in ((80,200,120),(64,160,96),(48,120,72)):
            assert any(n>10 and max(abs(a-b) for a,b in zip(color,target))<=2 for n,color in colors),target
    else:
        assert len(colors)>10
    image.save(root/(name+".png"))
    images[name]=image
assert ImageChops.difference(images["canonical"],images["reverse"]).getbbox() is None
assert ImageChops.difference(images["forest"],images["repeated"]).getbbox() is None
assert ImageChops.difference(images["grove"],images["grove-terrain"]).getbbox() is not None
assert ImageChops.difference(images["grove"],images["grove-lit"]).getbbox() is not None
assert ImageChops.difference(images["grove"],images["grove-restored"]).getbbox() is None
assert ImageChops.difference(images["grove"],images["grove-recreated"]).getbbox() is None
screen=Image.open(root/"simulator.png").convert("RGB")
assert screen.width<screen.height and len(screen.getcolors(maxcolors=screen.width*screen.height))>10
print(json.dumps({"result":"pass","environment":"iOS ARM64 simulator, not physical hardware",
    "device":next(line for line in lines if line.startswith("DEVICE|")),"frames":frames,
    "screenshot_size":screen.size},indent=2))
