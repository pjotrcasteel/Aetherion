"""Verify actual emulator hierarchy bounds and derive taps. No assumed coordinates."""
import pathlib, re, struct, sys, xml.etree.ElementTree as ET

mode, path = sys.argv[1:3]
out = pathlib.Path(path)
def bounds(node):
    match=re.fullmatch(r"\[(-?\d+),(-?\d+)\]\[(-?\d+),(-?\d+)\]",node["bounds"])
    assert match,node["bounds"]
    values=tuple(map(int,match.groups()))
    assert 0<=values[0]<values[2] and 0<=values[1]<values[3], values
    return values
def nodes(name):
    return [n.attrib for n in ET.parse(out/name).iter("node")]
def center(box):
    return (box[0]+box[2])//2, (box[1]+box[3])//2
if mode=="export":
    image=(out/"screenshot.png").read_bytes()
    width,height=struct.unpack(">II",image[16:24])
    ui=nodes("app-ui.xml")
    label,=[n for n in ui if "Aetherion P05.9" in n.get("text","") and "Destroyed" in n.get("text","")]
    button,=[n for n in ui if n.get("text","").lower()=="export local evidence" and n.get("clickable")=="true" and n.get("enabled")=="true"]
    stage,=[n for n in ui if n.get("content-desc")=="Native GLES preview"]
    status,b,render=bounds(label),bounds(button),bounds(stage)
    # Logged actual WindowInsets.Type.SystemBars|DisplayCutout values from the app's
    # native listener, not guessed bar dimensions. Independent raw dumpsys is retained.
    matches=re.findall(r"SAFE_INSETS\|(\d+)\|(\d+)\|(\d+)\|(\d+)",(out/"layout-insets.txt").read_text())
    assert matches,"Native safe-area listener did not report applied padding"
    left,top,right,bottom=map(int,matches[-1]);right=width-right;bottom=height-bottom
    assert 0<top<bottom<height,(top,bottom)
    for box in (status,b,render):
        assert left<=box[0]<box[2]<=right and top<=box[1]<box[3]<=bottom,(box,width,height,left,top,right,bottom)
    assert status[3]<=b[1] and b[3]<=render[1],(status,b,render)
    (out/"layout-verified.txt").write_text(f"PASS screen={width}x{height}, safe top/bottom={top}/{bottom}, status={status}, export={b}, GLES={render}\n")
    print(*center(b))
elif mode=="save":
    ui=nodes("picker-ui.xml")
    # Standard DocumentsUI CREATE_DOCUMENT save action; device image may use
    # either Google or AOSP package identity.
    options=[n for n in ui if "documentsui" in n.get("package","").lower() and n.get("enabled")=="true" and n.get("clickable")=="true"
              and (n.get("resource-id","").endswith("/action_menu_save") or n.get("text","").casefold()=="save")]
    assert len(options)==1,options
    print(*center(bounds(options[0])))
else:
    raise ValueError(mode)
