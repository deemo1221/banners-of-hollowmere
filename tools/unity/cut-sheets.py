"""Cuts the painted buildings, places, villagers, scenery, effects and item icons out of art/painted/sheets for the Unity version.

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

def _row(names, lefts, top, right, bottom):
    """Pictures in a row, each on its own: names, left edges, and the width and height they share."""
    return [{name: (x, top, x + right, bottom)} for name, x in zip(names, lefts)]


PEOPLE = {
    **{f"t_villager{i}": (x, 30, x + 140, 232) for i, x in enumerate((90, 296, 500, 706, 915, 1120))},
    **{f"t_villager{i + 6}": (x, 272, x + 144, 474) for i, x in enumerate((50, 234, 421, 604, 791, 976))},
    "t_collector": (1160, 268, 1300, 474),
    "m_warlord": (420, 505, 616, 718), "m_warlord_atk": (692, 512, 910, 718),
}
PICTURES["townsfolk"] = [{name: box} for name, box in PEOPLE.items()]
PICTURES["scenery"] = [
    *_row([f"tree_vale{i}" for i in range(4)], (25, 187, 346, 505), 45, 150, 213),
    *_row([f"tree_frost{i}" for i in range(4)], (705, 867, 1027, 1187), 42, 115, 213),
    *_row([f"tree_ember{i}" for i in range(4)], (42, 203, 358, 520), 274, 116, 441),
    *_row([f"tree_gloom{i}" for i in range(4)], (691, 852, 1011, 1171), 274, 146, 441),
]
# Cut to what is painted instead of standing on the ground: remains, headstones, banners and shots
LOOSE = {
    "scenery": {
        **{f"r_{name}": (x, 498, x + 142, 578) for name, x in zip(("goblin", "beast", "spider", "bones", "cloth", "ice", "ember", "mud"), (32, 195, 358, 521, 683, 845, 1008, 1171))},
        "s_grave": (338, 636, 445, 721), "s_grave_veteran": (528, 606, 638, 721), "s_bounty": (732, 606, 800, 721), "s_bounty_scout": (915, 606, 988, 721),
    },
    "effects": {
        **{f"shot_{name}": (x, 66, x + 225, 164) for name, x in zip(("arrow", "bolt", "magic", "stone", "crude"), (45, 298, 560, 820, 1078))},
        **{f"shot_{name}": (x, 206, x + 225, 297) for name, x in zip(("hex", "ash", "ice", "fire", "web"), (52, 305, 560, 820, 1078))},
    },
}
PLAIN = {"shot_magic"}  # painted without colour, for the game to tint
# God powers: the box around each, and the middle of its ring, which becomes the middle of the picture
POWERS = {"effects": {
    "solarlance": ((28, 398, 238, 545), (136, 495)), "moonlitpath": ((236, 420, 432, 611), (330, 563)), "fallingstar": ((30, 568, 235, 713), (136, 663)),
    "stoneskin": ((462, 416, 672, 543), (567, 487)), "graspingroots": ((676, 396, 872, 543), (773, 495)), "soulharvest": ((570, 576, 774, 713), (672, 662)),
    "deephunger": ((905, 432, 1104, 611), (1010, 562)), "stareater": ((1100, 424, 1312, 543), (1206, 482)), "masqueofblood": ((1104, 590, 1306, 713), (1204, 662)),
}, "effects2": {  # the headings leave less room above the first of each row
    name: ((138 + 216 * i - 107, top - 17 * (i > 0), 138 + 216 * i + 107, bottom), (138 + 216 * i, middle))
    for names, top, bottom, middle in (
        (("dawnsmercy", "blindingnoon", "undertow", "hightide", "starsight", "constellation"), 60, 221, 153),
        (("tremor", "mountainsmend", "bloom", "thornstorm", "gravewhisper", "deathless"), 299, 463, 397),
        (("brinesurge", "drowningdream", "whispers", "unmaking", "royaldecree", "kingsbargain"), 540, 706, 641))
    for i, name in enumerate(names)
}}
POWER_HALF = 105  # the ring of a power reaches about 92 of these pixels to each side
ICONS = [
    "iron", "padded", "buckler", "steel", "chain", "kite", "runed", "plate", "aegis",
    "tonic", "ration", "knives", "gtonic", "draught", "flask", "elixir", "haste", "brew",
    "rward", "rmight", "rvigor", "rspell", "rswift", "rmend", "rarch", "rfire", "rlife",
]
def _around(*powers):
    return [POWERS["effects2"][name][0] for name in powers]


def _ellipse(power, size):
    x, y = POWERS["effects2"][power][1]
    turns = np.linspace(0, 2 * np.pi, 48)
    return list(zip(x + np.cos(turns) * 92 * size, y + np.sin(turns) * 92 * .6 * size))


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
    "effects": [[(236, 415), (432, 415), (432, 612), (236, 612)], [(100, 395), (172, 395), (172, 465), (100, 465)]],  # moonlight, the top of the sun's pillar
    "effects2": [[(x0, y0), (x1, y0), (x1, y1), (x0, y1)] for x0, y0, x1, y1 in _around(
        "dawnsmercy", "blindingnoon", "starsight", "constellation", "tremor", "mountainsmend", "gravewhisper", "deathless", "whispers", "unmaking", "royaldecree", "kingsbargain")],
}
# The glint over each coin pouch
_SPARKS = [(x0 + 108, y0 + 54 + 18 * (name == "t_villager3"), x0 + 138, y0 + 92 + 14 * (name == "t_villager3")) for name, (x0, y0, _, _) in PEOPLE.items() if "villager" in name]
# Boxes with light but no smoke in them. Elsewhere, see-through things are taken to be grey
LIGHT = {"effects2": _around("dawnsmercy", "blindingnoon", "starsight", "constellation"), "townsfolk": _SPARKS, "scenery": [(691, 370, 1320, 425)], "effects": [(545, 60, 805, 200), (0, 200, 300, 300), (545, 200, 805, 300), (1060, 200, 1343, 300), (0, 390, 456, 740), (570, 545, 1343, 740), (895, 390, 1343, 576)]}
# Boxes with threads of web, between which only a few pixels of green are left
WEB = {"scenery": [(691, 370, 1320, 425)], "effects": [(1060, 200, 1343, 300)]}
# Boxes where a glow touches solid things. It is see-through from the open green up to their dark outlines
HALO = {
    "guildhall-statue-tavern": [
        (468, 292, 546, 348), (120, 394, 146, 417), (192, 394, 213, 416), (106, 425, 124, 445), (211, 424, 237, 446),  # halo, candles
        (390, 600, 416, 655), (590, 600, 622, 650), (928, 600, 958, 645),  # hanging stars, lantern
        (80, 614, 89, 648), (751, 614, 760, 648), (1088, 614, 1097, 648),  # behind the tavern signs
    ],
    "places": [(80, 60, 262, 215), (330, 75, 500, 232), (345, 495, 373, 575), (466, 495, 500, 575), (556, 130, 606, 215), (745, 160, 790, 210), (784, 85, 1052, 262), (1062, 490, 1090, 560), (1122, 440, 1310, 510)],
    "decorations": [(118, 548, 156, 600), (1146, 168, 1218, 206)],
    "townsfolk": _SPARKS,
    "effects2": _around("undertow", "hightide", "drowningdream"),
    "scenery": [(683, 488, 835, 580), (528, 670, 638, 722), (1008, 490, 1150, 580), (41, 274, 640, 441)],
    "effects": [(0, 60, 1343, 300), (0, 390, 456, 740), (570, 576, 1343, 740), (895, 390, 1343, 576), (676, 440, 722, 543), (826, 440, 872, 543), (676, 515, 872, 543)],
}
# Moss, grass and stone that is nearly the colour of the sheet or stands in a glow, and must stay
KEEP = {
    "effects2": [_ellipse("undertow", .9), _ellipse("hightide", .95), _ellipse("drowningdream", .97)],
    "guildhall-statue-tavern": [
        [(776, 78), (793, 52), (812, 78)], [(900, 58), (935, 118), (942, 150), (905, 162), (862, 142), (800, 165), (776, 112), (860, 88)], [(700, 124), (735, 124), (735, 142), (700, 142)],
        [(845, 590), (905, 590), (905, 635), (845, 635)], [(493, 320), (512, 320), (514, 346), (490, 346)], [(532, 325), (540, 325), (540, 338), (532, 338)],
    ],
    "places": [
        [(980, 130), (1003, 134), (1010, 150), (1016, 165), (1000, 158), (990, 148), (984, 146)],
        [(1112, 492), (1128, 492), (1138, 505), (1120, 530), (1095, 525)], [(1155, 490), (1166, 482), (1178, 508), (1160, 512)], [(1205, 520), (1230, 500), (1285, 522), (1285, 530), (1210, 530)],
    ],
    "effects": [[(983, 522), (1022, 522), (1026, 545), (1030, 570), (984, 570)]],  # the arm in the Deep Hunger
    "decorations": [[(157, 562), (176, 543), (176, 575), (157, 572)]],
}
# The ruin, shrine and mound were painted twice: this many pixels further down they have no glow, which shows what is solid. The boxes leave out the smoke of the lower candles
TWIN = {"places": (359, (0, 60, 1052, 318), [(345, 130, 373, 202), (466, 130, 500, 202)])}
# The patch of earth people were painted on stays behind, or it would walk along with them
GROUND = {"townsfolk": [(x0, y1 - 47, x1, y1) for x0, _, x1, y1 in PEOPLE.values()]}
LEAFY = {"effects2": _around("bloom", "thornstorm")}  # thin green things, whose edges would go with the green
RINGS = ["solarlance", "fallingstar", "soulharvest", "deephunger", "masqueofblood"]  # powers with a dark band between two rings, to be seen through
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


def cut(sheet, soft, halo, keep, light, web, leafy, band, twin=None, ground=None):
    """The whole sheet with its green taken away, as colours and alpha."""
    c = np.asarray(sheet.convert("RGB")).astype(float)
    back = np.median(np.concatenate([c[:6].reshape(-1, 3), c[-6:].reshape(-1, 3)]), axis=0)
    if back.min() > 200:  # a sheet with a white border
        back = np.median(c.reshape(-1, 3), axis=0)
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
    green = (size[label] >= np.where(web, 4, 30)) & (label > 0)  # joined to the edge of the sheet, or seen through an arch, a fence or sails
    outside = label == np.argmax(size[1:]) + 1
    green = ndimage.binary_propagation(green, mask=green | ((rest < 7) & (shade > .55) & (shade < 1.02) & ~keep))
    green = ndimage.binary_propagation(green, mask=green | (halo & (glow_alpha < .4) & ~keep))
    green |= web & (glow_alpha < .4) & ndimage.binary_dilation(green, iterations=2)
    green |= band & ~keep & (glow_alpha < .5) & (greenness(c) > 6)
    earth = np.zeros_like(green)
    if ground is not None:  # up to the dark outlines of whoever stands on it
        red, grn, blu = np.moveaxis(c, 2, 0)
        soil = ground & (red > 62) & (red < 185) & (np.abs(red - grn) < 30) & (blu < red - 6)
        wide = ndimage.binary_erosion(green | soil, np.ones((3, 3)))  # too wide to slip through a gap in an outline
        earth = ndimage.binary_propagation(wide & green, mask=wide)
        earth = ndimage.binary_dilation(earth, np.ones((3, 3))) & soil
        rest_of_it, _ = ndimage.label(~(green | earth))
        loose = np.bincount(rest_of_it.ravel()) < 600  # pebbles and blades of grass
        earth |= ground & loose[rest_of_it] & (rest_of_it > 0)
    clear = green | soft | earth
    flat = outside & (np.abs(smooth - back).max(axis=2) < 5)

    # Everything else is solid. Its two outermost pixels are mixed with green: judge how much by the pixels beside them
    solid = ~clear
    depth = ndimage.distance_transform_cdt(solid, "chessboard")
    local = ndimage.maximum_filter(np.where(solid, glow_alpha, 0), 5)
    mixed = solid & (depth <= 2) & (local > .1)
    alpha = np.where(mixed, np.clip(glow_alpha / np.maximum(local, .1) * 1.15, 0, 1), solid * 1.)
    alpha = np.where(solid & leafy, np.clip(alpha * 2.5, 0, 1), alpha)
    colour = np.where(mixed[..., None], np.clip(back + (c - back) / np.maximum(alpha, .15)[..., None], 0, 255), c)

    bright_colour, bright_alpha = clear_colour(c, back)
    glow_colour, glow_alpha = clear_colour(c, back, grey=True)
    glow_colour, glow_alpha = np.where(light[..., None], bright_colour, glow_colour), np.where(light, bright_alpha, glow_alpha)
    colour = np.where(clear[..., None], glow_colour, colour)
    alpha = np.where(clear, np.where(flat & ~soft | earth, 0, glow_alpha), alpha)
    return colour, alpha


def drawn(size, polygons=(), boxes=()):
    mask = Image.new("1", size)
    for outline in polygons:
        ImageDraw.Draw(mask).polygon(outline, fill=1)
    for box in boxes:
        ImageDraw.Draw(mask).rectangle(box, fill=1)
    return np.asarray(mask)


def without_specks(a):
    label, n = ndimage.label(a > .04)
    size = ndimage.sum(a, label, np.arange(n + 1))
    return np.where((size < 4)[label], 0, a)


# The windmill's sails, as outlines in the finished picture, and what is behind them. The game turns the sails around the hub
SAILS = [np.array(outline) / 6 for outline in (
    [(165, 108), (200, 108), (288, 2), (328, 6), (342, 72), (416, 152), (518, 277), (614, 412), (545, 484), (620, 560), (570, 600), (400, 420), (160, 146)],
    [(620, 565), (1048, 92), (1090, 110), (1080, 148), (1190, 256), (1066, 358), (990, 426), (925, 495), (852, 552), (795, 606), (722, 520), (655, 600)],
    [(575, 640), (520, 690), (455, 614), (342, 740), (226, 850), (106, 944), (200, 1050), (190, 1085), (222, 1110), (566, 748), (620, 665)],
    [(665, 635), (752, 712), (1100, 1108), (1072, 1140), (1048, 1124), (960, 1234), (890, 1148), (845, 1088), (740, 962), (638, 805), (708, 745), (620, 665)],
)]
HUB, HUB_SIZE, SAILS_HALF = np.array((610, 615)) / 6, 55 / 6, 118
MILL = np.array([(783, 90), (443, 522), (446, 548), (505, 602), (500, 640), (425, 1160), (425, 1250), (1140, 1250), (1140, 1160), (1062, 622), (1120, 545), (1118, 525), (812, 150)]) / 6


def split_mill(mill):
    """The windmill without its sails, and the sails alone with the hub in the middle."""
    fine = 4  # smooth outlines
    big = (mill.width * fine, mill.height * fine)

    def share(*shapes):
        mask = Image.new("L", big)
        for shape in shapes:
            ImageDraw.Draw(mask).polygon([tuple(p * fine) for p in shape], fill=255)
        return np.asarray(mask.resize(mill.size, Image.BOX)) / 255
    turns = np.linspace(0, 2 * np.pi, 40)
    sail = share(*SAILS, np.stack([HUB[0] + np.cos(turns) * HUB_SIZE, HUB[1] + np.sin(turns) * HUB_SIZE], axis=1))
    whole = np.asarray(mill).astype(float)
    sails = whole.copy()
    sails[..., 3] *= sail
    # carry the roof and the wall on behind the sails
    hidden, tower = sail > .02, share(MILL)
    known = ~hidden & (tower > .98) & (whole[..., 3] > 250)
    _, (ys, xs) = ndimage.distance_transform_edt(~known, return_indices=True)
    behind = whole[ys, xs]
    for _ in range(3):
        behind = np.where(known[..., None], whole, ndimage.uniform_filter(behind, (3, 3, 1)))
    behind[..., 3] = tower * 255
    rim = (tower > .02) & (ndimage.minimum_filter(tower, 3) < .98)
    behind[rim, :3] = (40, 28, 20)
    left = np.where(hidden[..., None], behind, whole)
    x, y = np.round(HUB).astype(int)
    alone = Image.fromarray(sails.round().astype(np.uint8), "RGBA").crop((x - SAILS_HALF, y - SAILS_HALF, x + SAILS_HALF, y + SAILS_HALF))
    return Image.fromarray(left.round().astype(np.uint8), "RGBA"), alone


def main():
    count = 0

    def save(name, pixels):
        nonlocal count
        pixels.save(OUT / f"{name}.png")
        print(name, pixels.size)
        count += 1

    def piece(box, name="", fade=0):
        x0, y0, x1, y1 = box
        a = without_specks(alpha[y0:y1, x0:x1])
        if fade:  # a glow must not end in a straight line
            rows, columns = np.ogrid[:y1 - y0, :x1 - x0]
            a = a * np.clip(np.minimum(np.minimum(rows, y1 - y0 - 1 - rows), np.minimum(columns, x1 - x0 - 1 - columns)) / fade, 0, 1)
        rgb = colour[y0:y1, x0:x1]
        if name in PLAIN:
            rgb = np.repeat(rgb.max(axis=2, keepdims=True), 3, axis=2)
            rgb, a = np.where(a[..., None] < .98, np.maximum(rgb, 200), rgb), np.clip((a - .12) / .88, 0, 1)
        return Image.fromarray(np.dstack([rgb, a * 255]).round().astype(np.uint8), "RGBA")

    for sheet_name, groups in {**PICTURES, "effects": [], "effects2": []}.items():
        sheet = Image.open(SHEETS / f"{sheet_name}.jpeg")
        band = np.zeros(sheet.size[::-1], bool)
        rows, columns = np.ogrid[:sheet.height, :sheet.width]
        powers = POWERS.get(sheet_name, {})
        for x, y in (powers[name][1] for name in RINGS if name in powers):
            away = np.hypot(columns - x, (rows - y) / .48) / 92
            band |= (away > .68) & (away < 1.03)

        def boxes(of):
            return drawn(sheet.size, boxes=of.get(sheet_name, []))
        colour, alpha = cut(sheet, drawn(sheet.size, SOFT.get(sheet_name, [])), boxes(HALO), drawn(sheet.size, KEEP.get(sheet_name, [])), boxes(LIGHT), boxes(WEB), boxes(LEAFY), band,
                            TWIN.get(sheet_name), boxes(GROUND) if sheet_name in GROUND else None)
        for group in groups:
            parts = {}
            for name, (x0, y0, x1, y1) in group.items():
                a = alpha[y0:y1, x0:x1].copy()
                if name in FADE_TOP:
                    a *= np.clip((np.arange(a.shape[0]) + y0) / FADE_TOP[name], 0, 1)[:, None]
                a = without_specks(a)
                ys, xs = np.nonzero(a > .04)
                bottom = np.nonzero((a > .5).sum(axis=1) > 3)[0].max() + 1
                foot = np.nonzero((a[bottom - 60:bottom] > .5).any(axis=0))[0]
                middle = (foot.min() + foot.max() + 1) // 2
                parts[name] = (np.dstack([colour[y0:y1, x0:x1], a * 255]).round().astype(np.uint8), ys.min(), bottom, middle, max(middle - xs.min(), xs.max() + 1 - middle))
            half = max(p[4] for p in parts.values())
            for name, (pixels, top, bottom, middle, _) in parts.items():
                picture = Image.new("RGBA", (half * 2, bottom - top))
                picture.paste(Image.fromarray(pixels, "RGBA").crop((middle - half, top, middle + half, bottom)))
                if name == "b_mill":
                    for part, pixels in zip(("still", "sails"), split_mill(picture)):
                        save("b_mill_" + part, pixels)
                save(name, picture)
        for name, box in LOOSE.get(sheet_name, {}).items():
            picture = piece(box, name, 8 * name.startswith("shot_"))
            save(name, picture.crop(picture.getchannel("A").point(lambda v: 255 * (v > 10)).getbbox()))
        for name, (box, (x, y)) in powers.items():
            tall = max(y - box[1], box[3] - y)
            picture = Image.new("RGBA", (POWER_HALF * 2, tall * 2))
            picture.paste(piece(box, fade=5), (POWER_HALF - x + box[0], tall - y + box[1]))
            save("fx_" + name, picture)
    icons = Image.open(SHEETS / "icons.jpeg")
    for i, name in enumerate(ICONS):
        x, y = 24 + i % 9 * 145.4, 88 + i // 9 * 241
        save("i_" + name, icons.crop((round(x), y, round(x) + 132, y + 132)))
    print(f"Wrote {count} pictures to {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
