#!/usr/bin/env python3
"""Cuts flags, floating eyes, suns, moons and rocks out of the pictures of buildings, lairs and places, so the Unity version can move them.
Run after cut-sheets.py: python3 tools/unity/cut-moving-parts.py   (needs Pillow, numpy and scipy)

The whole picture stays as it is, for the menus. The map uses <name>_still.png with the parts laid over it, <name>_part0.png and so on.
Where each part goes is written to MovingParts.g.cs."""
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parents[2]
SPRITES = ROOT / "unity/Assets/Hollowmere/Resources/Sprites"
TABLE = ROOT / "unity/Assets/Hollowmere/Game/MovingParts.g.cs"

PURPLE, GOLD = (170, 110, 255), (255, 205, 90)
# How each kind is held (from the left and the top of the part)
HOLD = {"Flag": (0, .5), "FlagLeft": (1, .5), "Hanging": (.5, 0), "Eye": (.5, .5), "Sun": (.5, .5), "Floating": (.5, .5)}
# Kind and box in pixels: left, top, right, bottom
PARTS = {
    "b_keep1": [("Flag", (120, 5, 148, 23))],
    "b_keep2": [("Flag", (83, 3, 105, 15)), ("Flag", (202, 3, 224, 15)), ("Flag", (26, 58, 49, 73)), ("Flag", (260, 60, 281, 73))],
    "b_keep3": [("Flag", (145, 4, 172, 18)), ("Flag", (87, 56, 110, 71)), ("Flag", (206, 56, 229, 71)), ("Flag", (24, 117, 47, 133)), ("Flag", (266, 117, 287, 131))],
    "b_keep_earth": [("Flag", (107, 5, 131, 25))],
    "b_keep_old": [("Eye", (92, 1, 138, 34))],
    "b_keep_star": [("Sun", (86, 1, 122, 33))],
    "b_market3": [("Flag", (213, 6, 243, 29))],
    "b_market_old": [("Eye", (86, 2, 134, 36))],
    "b_guildhall": [("Flag", (105, 3, 137, 20))],
    "b_guildhall_earth": [("Flag", (105, 3, 138, 19))],
    "b_guildhall_star": [("Sun", (88, 0, 119, 28))],
    "b_hall": [("Flag", (200, 16, 227, 35))],
    "b_hall_old": [("Flag", (29, 23, 57, 45)), ("Flag", (201, 19, 229, 43))],
    "b_hall_star": [("Flag", (20, 24, 49, 47)), ("Flag", (192, 22, 219, 43))],
    "b_house_star": [("Sun", (36, 9, 60, 37))],
    "b_smithy_star": [("Sun", (117, 0, 153, 36))],
    "b_tavern_star": [("Floating", (156, 2, 182, 27))],
    "b_lodge_star": [("Floating", (79, 0, 118, 32))],
    "b_lodge_old": [("Eye", (87, 1, 137, 33))],
    "b_magic_star": [("Floating", (73, 1, 111, 36))],
    "b_magic_old": [("Eye", (71, 1, 118, 35))],
    "b_tidetemple": [("Floating", (90, 2, 127, 36))],
    "b_tower_old": [("Eye", (50, 1, 98, 36))],
    "b_tower_star": [("Floating", (43, 1, 58, 17))],
    "b_shrine_star": [("Sun", (52, 0, 108, 52))],
    "b_spire_earth": [("Flag", (34, 5, 57, 23))],
    "b_spire_old": [("Eye", (33, 2, 73, 31)), ("Floating", (1, 64, 19, 91)), ("Floating", (87, 64, 107, 91))],
    "b_spire_star": [("Sun", (39, 2, 68, 27)), ("Floating", (13, 38, 31, 58)), ("Floating", (72, 40, 91, 58)), ("Floating", (0, 72, 20, 97)), ("Floating", (83, 72, 107, 97))],
    "b_voidspire": [("Floating", (45, 92, 57, 111)), ("Floating", (29, 112, 52, 150)), ("Floating", (138, 111, 158, 154))],
    "l_gtower": [("Flag", (169, 34, 219, 64))],
    "l_warren2": [("Flag", (218, 5, 260, 28))],
    "l_warren3": [("Flag", (215, 4, 257, 30))],
    "l_warren5": [("FlagLeft", (75, 67, 112, 89)), ("Flag", (307, 67, 344, 89))],
    "place_hamlet": [("Hanging", (147, 35, 166, 77))],
}


def clean_glow(part, colour):
    """Older pictures kept a rim of dirty green where a glow lay on grass. It becomes a glow that fades outward."""
    a = np.asarray(part).astype(float)
    red, green, blue, alpha = np.moveaxis(a, 2, 0)
    dull = (green - np.minimum(red, blue) > 6) & (a[..., :3].max(axis=2) < 185) & (green > blue - 4)
    outside = ndimage.binary_propagation(alpha < 128, mask=(alpha < 128) | dull) & (alpha > 0)
    solid = (alpha > 128) & ~outside
    if not solid.any():
        return part
    away = ndimage.distance_transform_edt(~solid)
    rows, columns = np.ogrid[:a.shape[0], :a.shape[1]]
    edge = 1 + np.minimum(np.minimum(rows, a.shape[0] - 1 - rows), np.minimum(columns, a.shape[1] - 1 - columns))
    a[outside, :3] = colour
    a[..., 3] = np.where(outside, 150 * np.clip(1 - away / 11, 0, 1) * np.clip(edge / 4, 0, 1), alpha)
    return Image.fromarray(a.round().astype(np.uint8), "RGBA")


def main():
    # the sails are cut out by cut-sheets.py, see HUB there
    rows = ['      ["b_mill"] = new[] { new MovingPart(PartKind.Sails, "b_mill_sails", 101.7f, 102.5f, .5f, .5f) },']
    for name, parts in PARTS.items():
        whole = Image.open(SPRITES / f"{name}.png").convert("RGBA")
        still, entries = np.array(whole), []
        for i, (kind, (x0, y0, x1, y1)) in enumerate(parts):
            part = whole.crop((x0, y0, x1, y1))
            if kind in ("Eye", "Sun", "Floating"):
                part = clean_glow(part, PURPLE if "old" in name or "void" in name else GOLD)
            part.save(SPRITES / f"{name}_part{i}.png")
            still[y0:y1, x0:x1, 3] = 0
            left, top = HOLD[kind]
            entries.append(f'new MovingPart(PartKind.{kind}, "{name}_part{i}", {x0 + (x1 - x0) * left:g}f, {y0 + (y1 - y0) * top:g}f, {left:g}f, {top:g}f)')
        Image.fromarray(still, "RGBA").save(SPRITES / f"{name}_still.png")
        rows.append(f'      ["{name}"] = new[] {{ {", ".join(entries)} }},')
    TABLE.write_text("""// Written by tools/unity/cut-moving-parts.py. Do not edit.
using System.Collections.Generic;

namespace Hollowmere.Game
{
  public static partial class MovingParts
  {
    static readonly Dictionary<string, MovingPart[]> parts = new Dictionary<string, MovingPart[]>
    {
""" + "\n".join(rows) + """
    };
  }
}
""")
    print(f"Cut {sum(len(p) for p in PARTS.values())} parts out of {len(PARTS)} pictures")


if __name__ == "__main__":
    main()
