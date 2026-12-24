"""Cuts the painted Guild Hall, Statue, Tavern, town decorations and places in the wilds out of art/painted/sheets for the Unity version.

Run after export-sprites.py, which empties the folder: python3 tools/unity/cut-sheets.py   (needs Pillow, numpy and scipy)
The sheets are painted on flat green. Smoke, glows, mist and shadows are kept see-through, so they look right on any ground.
"""
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

ROOT = Path(__file__).resolve().parents[2]
SHEETS = ROOT / "art/painted/sheets"
OUT = ROOT / "unity/Assets/Hollowmere/Resources/Sprites"

# Sheet: picture -> the box around it, without its label (left, top, right, bottom). Pictures in one group share one width, so a building keeps its size when its look changes.
PICTURES = {
    "guildhall-statue-tavern": [
        {"b_guildhall": (15, 5, 325, 268), "b_guildhall_star": (345, 5, 660, 268), "b_guildhall_earth": (680, 5, 1000, 268), "b_guildhall_old": (1020, 5, 1330, 268)},
        {"b_statue": (70, 300, 265, 487), "b_statue_star": (420, 292, 605, 487), "b_statue_earth": (740, 300, 935, 487), "b_statue_old": (1080, 300, 1275, 487)},
        {"b_tavern": (35, 515, 305, 716), "b_tavern_star": (375, 512, 640, 716), "b_tavern_earth": (705, 515, 975, 716), "b_tavern_old": (1045, 515, 1310, 716)},
    ],
    "places": [
        {"place_ruin": (5, 0, 295, 318), "place_ruin_used": (5, 425, 295, 678)},
        {"place_shrine": (295, 75, 535, 318), "place_shrine_rest": (295, 445, 535, 678)},
        {"place_library": (536, 35, 788, 318), "place_library_used": (536, 395, 788, 678)},
        {"place_hoard": (784, 85, 1052, 318), "place_hoard_used": (790, 490, 1052, 678)},
        {"place_hamlet": (1048, 55, 1340, 318), "place_hamlet_held": (1048, 395, 1340, 678)},
    ],
    "decorations": [
        {"b_well": (1035, 85, 1305, 340)}, {"b_stalls": (5, 505, 287, 700)}, {"b_garden": (280, 470, 558, 700)},
        {"b_board": (555, 460, 750, 700)}, {"b_mill": (755, 390, 1012, 702)}, {"b_bakery": (1015, 410, 1338, 700)},
    ],
}
# Outlines around smoke, glows and mist that stand on the bare green: everything in them is see-through
SOFT = {
    "guildhall-statue-tavern": [
        [(435, 5), (482, 5), (482, 42), (460, 46), (435, 42)],  # star on the tower
        [(525, 512), (575, 512), (575, 547), (525, 547)],  # moon
    ],
    "places": [
        [(150, 0), (290, 0), (290, 135), (215, 135), (185, 88), (150, 88)],  # light over the ruin
        [(568, 130), (603, 130), (597, 212), (560, 212)], [(756, 160), (788, 160), (788, 200), (750, 200)],  # flying pages
        [(1112, 60), (1190, 60), (1190, 92), (1140, 122), (1112, 122)], [(1250, 85), (1310, 85), (1310, 110), (1272, 134), (1250, 134)],  # chimneys
        [(1125, 400), (1245, 400), (1245, 440), (1180, 467), (1125, 467)], [(1240, 420), (1338, 420), (1338, 465), (1290, 485), (1262, 477), (1240, 472)],  # fires
    ],
    "decorations": [[(1228, 410), (1338, 410), (1338, 465), (1260, 489), (1228, 489)]],  # oven smoke
}
# Boxes where a glow touches solid things. It is see-through from the open green up to their dark outlines
HALO = {
    "guildhall-statue-tavern": [
        (468, 292, 546, 348), (120, 394, 146, 417), (192, 394, 213, 416), (106, 425, 124, 445), (211, 424, 237, 446),  # halo, candles
        (390, 600, 416, 655), (590, 600, 622, 650), (928, 600, 958, 645),  # hanging stars, lantern
        (80, 614, 89, 648), (751, 614, 760, 648), (1088, 614, 1097, 648),  # behind the tavern signs
    ],
    "places": [(80, 60, 262, 215), (330, 75, 500, 232), (345, 495, 373, 575), (466, 495, 500, 575), (556, 130, 606, 215), (745, 160, 790, 210), (784, 85, 1052, 262), (1062, 490, 1090, 560), (1122, 440, 1310, 510)],
    "decorations": [(118, 548, 156, 600), (1146, 168, 1218, 206)],
}
# Moss, grass and stone that is nearly the colour of the sheet or stands in a glow, and must stay
KEEP = {
    "guildhall-statue-tavern": [
        [(776, 78), (793, 52), (812, 78)], [(900, 58), (935, 118), (942, 150), (905, 162), (862, 142), (800, 165), (776, 112), (860, 88)], [(700, 124), (735, 124), (735, 142), (700, 142)],
        [(845, 590), (905, 590), (905, 635), (845, 635)], [(493, 320), (512, 320), (514, 346), (490, 346)], [(532, 325), (540, 325), (540, 338), (532, 338)],
    ],
    "places": [
        [(980, 130), (1003, 134), (1010, 150), (1016, 165), (1000, 158), (990, 148), (984, 146)],
        [(1112, 492), (1128, 492), (1138, 505), (1120, 530), (1095, 525)], [(1155, 490), (1166, 482), (1178, 508), (1160, 512)], [(1205, 520), (1230, 500), (1285, 522), (1285, 530), (1210, 530)],
    ],
    "decorations": [[(157, 562), (176, 543), (176, 575), (157, 572)]],
}
# The ruin, shrine and mound were painted twice: this many pixels further down they have no glow, which shows what is solid. The boxes leave out the smoke of the lower candles
TWIN = {"places": (359, (0, 60, 1052, 318), [(345, 130, 373, 202), (466, 130, 500, 202)])}
FADE_TOP = {"place_ruin": 90}  # the light runs off the sheet, so it fades out over this many pixels


def greenness(c):
    return c[..., 1] - (c[..., 0] + c[..., 2]) / 2


def clear_colour(c, back, grey=False):
    """The least opaque colour that gives c when laid over the background: how glows and shadows were painted.
    With grey, at least as opaque as grey smoke would have to be to hide as much of the green."""
    d = c - back
    alpha = np.max(np.where(d > 0, d / (255 - back), -d / back), axis=2)
    if grey:
        hidden = 1 - greenness(ndimage.uniform_filter(c, (3, 3, 1))) / greenness(back)
        alpha = np.maximum(alpha, np.clip((hidden - .08) / .92, 0, 1))
    colour = back + d / np.maximum(alpha, 1e-3)[..., None]
    return np.clip(colour, 0, 255), np.clip((alpha - .03) / .97, 0, 1)


def cut(sheet, soft, halo, keep, twin=None):
    """The whole sheet with its green taken away, as colours and alpha."""
    c = np.asarray(sheet.convert("RGB")).astype(float)
    back = np.median(np.concatenate([c[:6].reshape(-1, 3), c[-6:].reshape(-1, 3)]), axis=0)
    smooth = ndimage.uniform_filter(c, (3, 3, 1))
    _, glow_alpha = clear_colour(c, back)

    # Open green, also where a shadow falls on it: the sheet's colour, only darker
    shade = (smooth * back).sum(axis=2) / (back * back).sum()
    rest = np.abs(smooth - shade[..., None] * back).max(axis=2)
    painted_green = (rest < 7) & (shade > .8) & (shade < 1.05)
    if twin:
        down, (x0, y0, x1, y1), smoke = twin
        plain, _ = ndimage.label(painted_green[y0 + down:y1 + down, x0:x1])
        solid = np.zeros_like(keep)
        solid[y0:y1, x0:x1] = (plain == 0) | (np.bincount(plain.ravel())[plain] < 400)  # all but the open green
        keep = keep | (solid & ~drawn(sheet.size, boxes=smoke))
    label, n = ndimage.label(painted_green & ~keep)
    size = np.bincount(label.ravel())
    green = (size >= 30)[label] & (label > 0)  # joined to the edge of the sheet, or seen through an arch, a fence or sails
    outside = label == np.bincount(np.concatenate([label[0], label[-1]])).argmax()
    green = ndimage.binary_propagation(green, mask=green | ((rest < 7) & (shade > .55) & (shade < 1.02) & ~keep))
    green = ndimage.binary_propagation(green, mask=green | (halo & (glow_alpha < .4) & ~keep))
    clear = green | soft
    flat = outside & (np.abs(smooth - back).max(axis=2) < 5)

    # Everything else is solid. Its two outermost pixels are mixed with green: judge how much by the pixels beside them
    solid = ~clear
    depth = ndimage.distance_transform_cdt(solid, "chessboard")
    local = ndimage.maximum_filter(np.where(solid, glow_alpha, 0), 5)
    mixed = solid & (depth <= 2) & (local > .1)
    alpha = np.where(mixed, np.clip(glow_alpha / np.maximum(local, .1) * 1.15, 0, 1), solid * 1.)
    colour = np.where(mixed[..., None], np.clip(back + (c - back) / np.maximum(alpha, .15)[..., None], 0, 255), c)

    glow_colour, glow_alpha = clear_colour(c, back, grey=True)
    colour = np.where(clear[..., None], glow_colour, colour)
    alpha = np.where(clear, np.where(flat & ~soft, 0, glow_alpha), alpha)
    return colour, alpha


def drawn(size, polygons=(), boxes=()):
    mask = Image.new("1", size)
    for outline in polygons:
        ImageDraw.Draw(mask).polygon(outline, fill=1)
    for box in boxes:
        ImageDraw.Draw(mask).rectangle(box, fill=1)
    return np.asarray(mask)


def main():
    count = 0
    for sheet_name, groups in PICTURES.items():
        sheet = Image.open(SHEETS / f"{sheet_name}.jpeg")
        colour, alpha = cut(sheet, drawn(sheet.size, SOFT[sheet_name]), drawn(sheet.size, boxes=HALO[sheet_name]), drawn(sheet.size, KEEP[sheet_name]), TWIN.get(sheet_name))
        for group in groups:
            parts = {}
            for name, (x0, y0, x1, y1) in group.items():
                a = alpha[y0:y1, x0:x1].copy()
                if name in FADE_TOP:
                    a *= np.clip((np.arange(a.shape[0]) + y0) / FADE_TOP[name], 0, 1)[:, None]
                # drop specks that belong to nothing
                label, n = ndimage.label(a > .04)
                size = ndimage.sum(a, label, np.arange(n + 1))
                a[(size < 4)[label]] = 0
                ys, xs = np.nonzero(a > .04)
                bottom = np.nonzero((a > .5).sum(axis=1) > 3)[0].max() + 1
                foot = np.nonzero((a[bottom - 60:bottom] > .5).any(axis=0))[0]
                middle = (foot.min() + foot.max() + 1) // 2
                parts[name] = (np.dstack([colour[y0:y1, x0:x1], a * 255]).round().astype(np.uint8), ys.min(), bottom, middle, max(middle - xs.min(), xs.max() + 1 - middle))
            half = max(p[4] for p in parts.values())
            for name, (pixels, top, bottom, middle, _) in parts.items():
                picture = Image.new("RGBA", (half * 2, bottom - top))
                picture.paste(Image.fromarray(pixels, "RGBA").crop((middle - half, top, middle + half, bottom)))
                picture.save(OUT / f"{name}.png")
                print(name, picture.size)
                count += 1
    print(f"Wrote {count} pictures to {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
