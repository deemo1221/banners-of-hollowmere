"""Saves the painted sprites embedded in index.html as PNG files for the Unity version.

Run from anywhere: python3 tools/unity/export-sprites.py   (needs Pillow and numpy)
Mutation (_m) looks, the bare and tier 1 gear looks (_g0, _g1) and summoned pets are left out until the Unity version has those systems.
"""
import base64, io, json, re
from pathlib import Path

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "unity/Assets/Hollowmere/Resources/Sprites"
html = (ROOT / "index.html").read_text(encoding="utf-8")

def spread(a):
    """The array plus its eight neighbours, added up."""
    p = np.pad(a, ((1, 1), (1, 1), (0, 0)))
    h, w = a.shape[:2]
    return sum(p[y:y + h, x:x + w] for y in range(3) for x in range(3))


def without_grass_edge(image):
    """Buildings and lairs were painted on grass, which left a thin green rim. Greens at the rim take their colour from further inside."""
    a = np.asarray(image).astype(float)
    solid = a[..., 3:] >= 250
    core = spread((spread(solid.astype(float)) > 8.5).astype(float)) > 8.5  # two pixels in from the edge
    colour, known = a[..., :3] * core, core.astype(float)
    for _ in range(6):
        near = spread(known)
        fresh = (known == 0) & (near > 0)
        colour = np.where(fresh, spread(colour) / np.maximum(near, 1), colour)
        known = np.maximum(known, fresh)
    green = a[..., 1:2] - np.maximum(a[..., :1], a[..., 2:3])
    fix = ~core & (known > 0) & (green > 4) & (a[..., 3:] > 0)
    a[..., :3] = np.where(fix, colour, a[..., :3])
    return Image.fromarray(a.round().astype(np.uint8), "RGBA")


OUT.mkdir(parents=True, exist_ok=True)
for old in OUT.glob("*.png"):
    old.unlink()
count = 0
for table, prefix in (("SPR_SRC", ""), ("MSPR_SRC", "m_"), ("WSPR_SRC", "m_")):
    sprites = json.loads(re.search(r"const " + table + r"=(\{.*?\});?\n", html, re.S).group(1))
    for name, uri in sprites.items():
        if re.search(r"_(g[01]|m\d)$", name) or name.startswith("p_"):
            continue
        image = Image.open(io.BytesIO(base64.b64decode(uri.split(",", 1)[1]))).convert("RGBA")
        if name.startswith(("b_", "l_")):
            image = without_grass_edge(image)
        image.save(OUT / f"{prefix}{name}.png")
        count += 1
print(f"Wrote {count} sprites to {OUT.relative_to(ROOT)}")
