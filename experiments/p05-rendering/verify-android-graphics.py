"""Check actual native GL readback logs and Android screen captures."""
import json
import sys
from pathlib import Path
from PIL import Image

def require_canonical_colors(colors):
    for target in ((80,200,120),(64,160,96),(48,120,72)):
        assert any(n>10 and max(abs(a-b) for a,b in zip(color,target))<=2 for n,color in colors),target

# Native GL readback can complete before Android removes its launch overlay.
# Use the exact same screenshot content gate for capture readiness and final verification.
if len(sys.argv)==3 and sys.argv[1]=="--canonical-ready":
    image=Image.open(sys.argv[2]).convert("RGB")
    colors=image.getcolors(maxcolors=image.width*image.height)
    assert colors and len(colors)>3
    require_canonical_colors(colors)
    sys.exit(0)

root=Path("evidence/android-graphics")
lines=(root/"graphics.txt").read_text().splitlines()
assert not any("FAIL:" in line for line in lines)
for order in ("forward","reverse"):
    assert f"DEPTH|{order}|1|PASS" in lines
frames=[line.split("|") for line in lines if line.startswith("FRAME|")]
canonical=next(f for f in frames if f[1]=="canonical")
forest=next(f for f in frames if f[1]=="forest" and f[2]=="1")
grove=next(f for f in frames if f[1]=="grove" and f[2]=="1")
resumed=next(f for f in frames if f[1]=="grove" and int(f[2])>=2)
grove_probes=[line.split("|") for line in lines if line.startswith("GROVE|")]
first=next(p for p in grove_probes if p[1]=="1")
second=next(p for p in grove_probes if int(p[1])>=2)
assert 69<int(first[2]) and first[3]!=first[4] # vegetation count may change when intact rocks move
trail_probes=[line.split("|") for line in lines if line.startswith("TRAIL|")]
assert {p[1] for p in trail_probes}>={"1",second[1]} and all(p[2]=="0" for p in trail_probes)
assert first[2:]==second[2:], "native sprite and terrain GPU pixels must survive context recreation"
atlases=[line.split("|") for line in lines if line.startswith("ATLAS|")]
assert len(atlases)>=2 and len({a[2] for a in atlases})==1
assert 224*224<int(grove[5])<55000 # real grove geometry; placement intentionally changed
assert int(canonical[5])==6 and int(forest[5])>10000
assert grove[3:]==resumed[3:], "recreated context must retain fixture and geometry"
assert int(forest[3])<int(forest[4]), "portrait"
images={}
for name in ("canonical","forest","grove","resumed","grove-lit"):
    image=Image.open(root/f"{name}.png").convert("RGB")
    colors=image.getcolors(maxcolors=image.width*image.height)
    assert colors and len(colors)>3
    if name=="canonical":
        require_canonical_colors(colors)
    else:
        assert len(colors)>10
    images[name]={"size":image.size,"colors":len(colors)}
from PIL import ImageChops
assert ImageChops.difference(Image.open(root/"grove.png").convert("RGB"),Image.open(root/"resumed.png").convert("RGB")).getbbox() is None
lights=[line.split("|") for line in lines if line.startswith("LIGHT|")]
assert lights
for probe in lights:
    assert probe[2]==probe[3], "lighting must not upload geometry"
    assert probe[4]==first[3], "lighting off must reproduce verified grove framebuffer"
    phases=probe[5].split(",")
    assert len(phases)==8 and len(set(phases))>=4 and probe[4] not in phases
assert ImageChops.difference(Image.open(root/"grove.png").convert("RGB"),Image.open(root/"grove-lit.png").convert("RGB")).getbbox() is not None
print(json.dumps({"lighting":lights,"grove_probes":grove_probes,"atlases":atlases,"result":"pass","environment":"Android x64 emulator, not physical hardware",
    "contexts":[x for x in lines if x.startswith("CONTEXT|")],"frames":frames,"images":images},indent=2))
