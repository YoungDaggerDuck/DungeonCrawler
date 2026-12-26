# Mock-ups of the meadow's grass, round 2 (19 December 2026, 19:03, the owner: "Nooo this is too much like static noise!
# Please review and understand how my reference looks like actual grass!"). Round 1 scattered single pixels and tiny
# marks at random, which is what static is. The reference (studied, never copied or traced) is built otherwise:
#   - there is hardly a single loose pixel: every mark is an upright stroke, two to four pixels tall, a bright tip over a
#     body a tone down, one pixel wide;
#   - the strokes stand in columns two pixels apart, each column's strokes a little higher or lower than its neighbour's,
#     so they interlock like a weave of bricks, with the darker green showing between them in narrow upright gaps;
#   - a few blades curl, their tip a pixel to one side;
#   - only about four close tones of one yellow green: the texture is in the shapes, not in many colours;
#   - darker patches are clumps of taller, deeper grass, whose edge blades stand out over the lawn round them.
# This round paints those rules, six ways. A pebble lies in one tile of twenty.
#
#   python3 -I tools/mockups/look_grass2.py [out folder]     writes grass2-01-....png to grass2-06-....png and grass2-all.png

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

# Four tones each, from the deepest (a root's shade) through the gaps and the bodies to the tips, and the clumps' own
# deeper four.
BRIGHT = (["#5c8f10", "#7aac12", "#97c516", "#bddf2a"], ["#3f7218", "#4f851a", "#64981e", "#7eae24"])
MEADOW = (["#3f7a26", "#55922c", "#6eab34", "#92c848"], ["#2c5e24", "#386e28", "#47802c", "#5a9432"])
GOLDEN = (["#6a9410", "#86ae14", "#a4c81c", "#c8e03a"], ["#4a7418", "#5a861a", "#6e9a20", "#86ae28"])

VERSIONS = [
    dict(name="weave", tones=BRIGHT, cols=2, period=5, tall=(2, 3), curl=0.25),
    dict(name="weave-meadow", tones=MEADOW, cols=2, period=5, tall=(2, 3), curl=0.25),
    dict(name="tall-weave", tones=BRIGHT, cols=2, period=6, tall=(3, 4), curl=0.3),
    dict(name="open-weave", tones=BRIGHT, cols=3, period=5, tall=(2, 4), curl=0.4),
    dict(name="leaning", tones=BRIGHT, cols=2, period=5, tall=(3, 3), curl=0.0, lean=True),
    dict(name="weave-golden", tones=GOLDEN, cols=2, period=5, tall=(2, 3), curl=0.25),
]


def clumps(seed):
    """Where the darker clumps lie: a few round ones, about one to a hundred tiles of ground and a tile or two across."""
    out = []
    for cy in range(0, TH, 4):
        for cx in range(0, TW, 4):
            if h(cx, cy, seed, 40) < 0.45:
                x = (cx + h(cx, cy, seed, 41) * 4) * TILE
                y = (cy + h(cx, cy, seed, 42) * 4) * TILE
                r = 9 + h(cx, cy, seed, 43) * 9
                out.append((x, y, r))
    return out


def in_clump(cl, x, y):
    for cx, cy, r in cl:
        # a little lumpy, not a disc
        d = ((x - cx) ** 2 + ((y - cy) * 1.25) ** 2) ** 0.5
        if d < r * (0.85 + 0.3 * field(x, y, 6, 77)):
            return True
    return False


def ground(v, seed=5):
    lawn = [hexc(c) for c in v["tones"][0]]
    deep = [hexc(c) for c in v["tones"][1]]
    cl = clumps(seed)
    tone = np.full((H, W), 1, dtype=int)   # the gaps between the strokes
    clump = np.zeros((H, W), dtype=bool)
    # the clumps first, so their edge blades may stand over the lawn: their ground deep
    for y in range(H):
        for x in range(W):
            if in_clump(cl, x, y):
                clump[y, x] = True
    marks = []  # (x, y, tone, in clump), drawn in order, later over earlier
    sp, P = v["cols"], v["period"]
    for col in range(-1, W // sp + 2):
        x = col * sp + (1 if (col // 7) % 2 and sp == 3 else 0)
        off = int(h(col, seed, 1) * P)  # this column's strokes higher or lower than its neighbours'
        for j in range(-1, H // P + 3):
            base = j * P + off + (P // 2 if col % 2 else 0)
            if h(col, j, seed, 2) < 0.06:
                continue  # now and then a stroke missing, so the weave is never a grid
            inside = 0 <= x < W and 0 <= base < H and clump[min(H - 1, base), min(W - 1, max(0, x))]
            lo, hi = v["tall"]
            L = lo + int(h(col, j, seed, 3) * (hi - lo + 1))
            if inside:
                L += 2  # a clump's grass is taller
            curl = 0
            if h(col, j, seed, 4) < v["curl"]:
                curl = 1 if h(col, j, seed, 5) < 0.5 else -1
            for k in range(L):
                y = base - k
                xx = x
                if v.get("lean") and k >= 2:
                    xx = x + 1
                top = k == L - 1
                if top and curl:
                    xx = x + curl
                marks.append((xx, y, 3 if top else 2, inside))
            # a dark pixel at some roots, where the stroke goes into the ground
            if h(col, j, seed, 6) < 0.35:
                marks.append((x, base + 1, 0, inside))
    for x, y, t, inside in marks:
        if 0 <= x < W and 0 <= y < H:
            tone[y, x] = t
            if inside:
                clump[y, x] = True
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = (deep if clump[y, x] else lawn)[tone[y, x]]
    # pebbles: one tile in twenty, set into the grass, a stroke standing over its foot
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
                        img[Y, X] = lawn[0]
                bx = ox + int(h(tx, ty, seed, 94) * len(pb[0]))
                img[oy + len(pb) - 2, bx] = lawn[3]
                img[oy + len(pb) - 1, bx] = lawn[2]
    return img


def main(folder):
    os.makedirs(folder, exist_ok=True)
    try:
        font = ImageFont.load_default(size=26)
    except TypeError:
        font = ImageFont.load_default()
    crops = []
    for i, v in enumerate(VERSIONS):
        g1.ground = lambda _v, v=v: ground(v)  # the scene of round 1, this ground under it
        img = np.clip(g1.scene(v), 0, 255).astype(np.uint8)
        big = Image.fromarray(img).resize((W * SCALE, H * SCALE), Image.NEAREST)
        draw = ImageDraw.Draw(big)
        draw.rectangle((0, 0, 360, 44), fill=(24, 36, 30))
        draw.text((12, 8), f"{i + 1}  {v['name']}", fill=(240, 244, 232), font=font)
        big.save(os.path.join(folder, f"grass2-{i + 1:02d}-{v['name']}.png"))
        crops.append(big.crop((W * SCALE // 4, H * SCALE // 4, W * SCALE * 3 // 4, H * SCALE * 3 // 4)))
    sheet = Image.new("RGB", (crops[0].width * 2, crops[0].height * 3))
    for i, c in enumerate(crops):
        sheet.paste(c, ((i % 2) * c.width, (i // 2) * c.height))
        ImageDraw.Draw(sheet).text(((i % 2) * c.width + 10, (i // 2) * c.height + 8), f"{i + 1} {VERSIONS[i]['name']}",
                                   fill=(240, 244, 232), font=font, stroke_width=3, stroke_fill=(24, 36, 30))
    sheet.save(os.path.join(folder, "grass2-all.png"))
    print(f"look_grass2: {len(VERSIONS)} versions")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "grass"))
