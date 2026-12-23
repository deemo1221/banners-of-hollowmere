"""Saves the painted sprites embedded in index.html as PNG files for the Unity version.

Run from anywhere: python3 tools/unity/export-sprites.py   (needs Pillow)
Gear (_g) and mutation (_m) looks and summoned pets are left out until the Unity version has those systems.
"""
import base64, io, json, re
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "unity/Assets/Hollowmere/Resources/Sprites"
html = (ROOT / "index.html").read_text(encoding="utf-8")

OUT.mkdir(parents=True, exist_ok=True)
for old in OUT.glob("*.png"):
    old.unlink()
count = 0
for table, prefix in (("SPR_SRC", ""), ("MSPR_SRC", "m_"), ("WSPR_SRC", "m_")):
    sprites = json.loads(re.search(r"const " + table + r"=(\{.*?\});?\n", html, re.S).group(1))
    for name, uri in sprites.items():
        if re.search(r"_[gm]\d$", name) or name.startswith("p_"):
            continue
        Image.open(io.BytesIO(base64.b64decode(uri.split(",", 1)[1]))).convert("RGBA").save(OUT / f"{prefix}{name}.png")
        count += 1
print(f"Wrote {count} sprites to {OUT.relative_to(ROOT)}")
