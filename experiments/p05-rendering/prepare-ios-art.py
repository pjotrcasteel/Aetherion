"""Decode original PNG artwork losslessly; shared C# owns crop and resample rules."""
from pathlib import Path
from PIL import Image
import hashlib

root=Path(__file__).resolve().parent
output=root/"IosGraphics"/"Generated"
output.mkdir(parents=True,exist_ok=True)
for name,size in (("live-trees",(768,448)),("forest-kit",(1024,833))):
    source=root/"Browser"/"wwwroot"/"art"/(name+".png")
    with Image.open(source) as image:
        assert image.size==size,(name,image.size)
        raw=image.convert("RGBA").tobytes()
    (output/(name+".rgba")).write_bytes(raw)
    print(name,hashlib.sha256(source.read_bytes()).hexdigest(),hashlib.sha256(raw).hexdigest())
