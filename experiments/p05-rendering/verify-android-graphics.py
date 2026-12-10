"""Check actual native GL readback logs and Android screen captures."""
import json
from pathlib import Path
from PIL import Image

root=Path("evidence/android-graphics")
lines=(root/"graphics.txt").read_text().splitlines()
assert not any("FAIL:" in line for line in lines)
for order in ("forward","reverse"):
    assert f"DEPTH|{order}|1|PASS" in lines
frames=[line.split("|") for line in lines if line.startswith("FRAME|")]
canonical=next(f for f in frames if f[1]=="canonical")
forest=next(f for f in frames if f[1]=="forest" and f[2]=="1")
resumed=next(f for f in frames if f[1]=="forest" and int(f[2])>=2)
assert int(canonical[5])==6 and int(forest[5])>10000
assert forest[3:]==resumed[3:], "recreated context must retain fixture and geometry"
assert int(forest[3])<int(forest[4]), "portrait"
images={}
for name in ("canonical","forest","resumed"):
    image=Image.open(root/f"{name}.png").convert("RGB")
    colors=image.getcolors(maxcolors=image.width*image.height)
    assert colors and len(colors)>3
    if name=="canonical":
        for target in ((80,200,120),(64,160,96),(48,120,72)):
            assert any(n>10 and max(abs(a-b) for a,b in zip(color,target))<=2 for n,color in colors),target
    else:
        assert len(colors)>10
    images[name]={"size":image.size,"colors":len(colors)}
print(json.dumps({"result":"pass","environment":"Android x64 emulator, not physical hardware",
    "contexts":[x for x in lines if x.startswith("CONTEXT|")],"frames":frames,"images":images},indent=2))
