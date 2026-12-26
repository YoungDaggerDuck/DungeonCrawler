# Mock-ups of the meadow's grass, round 3 (19 December 2026, 19:06, the owner, with a second picture: "Still way off! Try
# again - look and almost just copy this image grass - it is mine!!"). Matched to that picture by eye and by measure, by
# rule, never traced: its tones were measured, and its marks looked at pixel by pixel.
#   - The ground is a mid olive green, and on it, about three or four pixels apart and in no grid, short marks: an
#     upright stroke two or three pixels tall (most), a little V of two strokes from one root, or a stroke on the slant.
#   - Marks are lighter or darker than the ground, few the same: the lighter a tone or two up (the tallest tipped with
#     the lightest), the darker a tone or two down. So it is three or four close tones, the ground showing between.
#   - Broad zones are lighter and yellower (where the sun lies) or darker and more olive (in shade, round tall grass), and
#     a zone's edge is made of marks, not a line: more light marks in a light zone, more dark in a dark one.
#   - Its darkest patches lie in the shade by tall grass, a deep olive whose marks are deeper still.
# Six versions round that, at the game's scale with the owner's broadleaf and birch and a figure; a pebble in one tile of
# twenty.
#
#   python3 -I tools/mockups/look_grass3.py [out folder]     writes grass3-01-....png to grass3-06-....png, grass3-all.png
#                                                            and grass3-close-up.png

import importlib.util
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


g1 = load_module("look_grass")
h, field, hexc = g1.h, g1.field, g1.hexc
TILE, TW, TH, W, H, SCALE = g1.TILE, g1.TW, g1.TH, g1.W, g1.H, g1.SCALE

# Seven tones, deep shade to the lightest tip, measured from the picture (olive to yellow green).
MEASURED = ["#40571d", "#5b7c2b", "#6b9131", "#7aa234", "#8db83e", "#a6c842", "#c0dc4a"]
COOLER = ["#2f5a22", "#46772b", "#578a31", "#689c37", "#7fb442", "#98c84c", "#b4dc5a"]
SUNNY = ["#4a6020", "#66872c", "#789d32", "#88ae36", "#9cc43e", "#b4d446", "#cde654"]

VERSIONS = [
    dict(name="matched", ramp=MEASURED, gap=3.3, zones=1.0, dark=0.16),
    dict(name="calmer", ramp=MEASURED, gap=4.0, zones=1.0, dark=0.14),
    dict(name="busier", ramp=MEASURED, gap=2.8, zones=1.0, dark=0.16, vees=0.3),
    dict(name="sunnier", ramp=SUNNY, gap=3.3, zones=1.4, dark=0.12),
    dict(name="cooler", ramp=COOLER, gap=3.3, zones=1.0, dark=0.16),
    dict(name="shadier", ramp=MEASURED, gap=3.3, zones=1.0, dark=0.30),
]


def zone(x, y, seed, v):
    """Where the sun lies (above 0) or the shade (below), smooth and broad."""
    z = (field(x, y, 64, seed + 1) - 0.5) * 1.6 + (field(x, y, 23, seed + 2) - 0.5) * 0.6
    return z * v["zones"]


def shade(x, y, seed, v):
    """The darkest patches: deep olive, a tile or two across, here and there."""
    p = field(x, y, 30, seed + 3) + 0.35 * field(x, y, 9, seed + 4)
    return p > 1.35 - v["dark"] * 2.0


def ground(v, seed=8):
    ramp = [hexc(c) for c in v["ramp"]]
    tone = np.full((H, W), 3, dtype=int)
    # the ground: mid olive, a tone lighter in the sun and darker in shade, its zones' edges broken into upright slivers
    # (each a pixel wide and three tall, as a blade is), never squares
    for y in range(H):
        for x in range(W):
            sy = (y + int(h(x, seed, 11) * 3)) // 3  # each column's slivers start at a height of their own
            z = zone(x, y, seed, v) + (h(x, sy, seed, 9) - 0.5) * 0.35
            t = 3 + (1 if z > 0.38 else 0) - (1 if z < -0.42 else 0)
            if shade(x + (h(x, sy, seed, 10) - 0.5) * 5, y, seed, v):
                t = 1
            tone[y, x] = t
    # the marks, about `gap` apart in no grid
    g = v["gap"]
    vees = v.get("vees", 0.15)
    for j in range(int(H / g) + 3):
        for i in range(int(W / g) + 2):
            x = int((i + 0.1 + 0.8 * h(i, j, seed, 1)) * g)
            y = int((j + 0.1 + 0.8 * h(i, j, seed, 2)) * g)
            if not (0 <= x < W and 0 <= y < H):
                continue
            base = tone[y, x]
            z = zone(x, y, seed, v)
            r = h(i, j, seed, 3)
            # lighter or darker than the ground it stands on: more light marks in the sun, more dark in the shade
            light = r < 0.55 + 0.25 * max(-1, min(1, z))
            step = 1 + (1 if h(i, j, seed, 4) < 0.35 else 0)
            t = min(6, base + step) if light else max(0, base - step)
            kind = h(i, j, seed, 5)
            L = 2 + (1 if h(i, j, seed, 6) < 0.45 else 0)
            pts = []
            if kind < vees:  # a V: two strokes from one root
                pts += [(x, y, t), (x - 1, y - 1, t), (x + 1, y - 1, t)]
                if L == 3:
                    pts += [(x - 1, y - 2, t), (x + 1, y - 2, t)]
            elif kind < vees + 0.15:  # on the slant
                d = 1 if h(i, j, seed, 7) < 0.5 else -1
                pts += [(x, y, t), (x + d, y - 1, t)]
            else:  # upright
                pts += [(x, y - k, t) for k in range(L)]
            if light and L == 3 and t < 6:  # the tallest tipped with the lightest
                tip = pts[-1]
                pts[-1] = (tip[0], tip[1], min(6, t + 1))
            for px, py, tt in pts:
                if 0 <= px < W and 0 <= py < H:
                    tone[py, px] = tt
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = ramp[tone[y, x]]
    # pebbles: one tile in twenty, set into the grass, a mark over its foot
    for ty in range(TH):
        for tx in range(TW):
            if h(tx, ty, seed, 90) < 0.05:
                pb = g1.PEBBLES[int(h(tx, ty, seed, 91) * len(g1.PEBBLES))]
                ox = tx * TILE + 3 + int(h(tx, ty, seed, 92) * 8)
                oy = ty * TILE + 4 + int(h(tx, ty, seed, 93) * 8)
                for y, row in enumerate(pb):
                    for x, ch in enumerate(row):
                        if ch != ".":
                            img[oy + y, ox + x] = g1.STONE[ch]
                for x in range(-1, len(pb[0]) + 1):
                    Y, X = oy + len(pb), ox + x
                    if 0 <= X < W and Y < H:
                        img[Y, X] = ramp[1]
                bx = ox + int(h(tx, ty, seed, 94) * len(pb[0]))
                img[oy + len(pb) - 2, bx] = ramp[5]
                img[oy + len(pb) - 1, bx] = ramp[4]
    return img


def main(folder):
    os.makedirs(folder, exist_ok=True)
    try:
        font = ImageFont.load_default(size=26)
    except TypeError:
        font = ImageFont.load_default()
    crops = []
    for i, v in enumerate(VERSIONS):
        g1.ground = lambda _v, v=v: ground(v)
        img = np.clip(g1.scene(v), 0, 255).astype(np.uint8)
        big = Image.fromarray(img).resize((W * SCALE, H * SCALE), Image.NEAREST)
        draw = ImageDraw.Draw(big)
        draw.rectangle((0, 0, 330, 44), fill=(24, 36, 30))
        draw.text((12, 8), f"{i + 1}  {v['name']}", fill=(240, 244, 232), font=font)
        big.save(os.path.join(folder, f"grass3-{i + 1:02d}-{v['name']}.png"))
        if i == 0:
            big.crop((560, 200, 960, 600)).resize((800, 800), Image.NEAREST).save(os.path.join(folder, "grass3-close-up.png"))
        crops.append(big.crop((W * SCALE // 4, H * SCALE // 4, W * SCALE * 3 // 4, H * SCALE * 3 // 4)))
    sheet = Image.new("RGB", (crops[0].width * 2, crops[0].height * 3))
    for i, c in enumerate(crops):
        sheet.paste(c, ((i % 2) * c.width, (i // 2) * c.height))
        ImageDraw.Draw(sheet).text(((i % 2) * c.width + 10, (i // 2) * c.height + 8), f"{i + 1} {VERSIONS[i]['name']}",
                                   fill=(240, 244, 232), font=font, stroke_width=3, stroke_fill=(24, 36, 30))
    sheet.save(os.path.join(folder, "grass3-all.png"))
    print(f"look_grass3: {len(VERSIONS)} versions")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "grass"))
