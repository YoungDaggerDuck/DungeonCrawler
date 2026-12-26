# Mock-ups of the meadow's grass, round 5: details in the grass (19 December 2026, 20:21, the owner, with two crops of their
# licensed picture: "Can we try to create a version of the grass with a few rare built in pebbles, flowers, etc. scattered
# for a little more variance - but as part of the grass tile not on it. That is different from the stones in the grass ...
# Part of the tiles potential look, but relatively rare!! Just like corresponding to ~5-10 on a meadow").
#
# So these are painted into the ground, flat, like the grass's own marks, never standing on it: no shadow cast, nothing to
# pick up. Each lies inside one tile and is chosen by the tile's place, about one tile in 140, so a meadow of some 1,400
# tiles holds about ten: a trio of small daisies or buttercups (each a cross of five pixels: four petals round a heart),
# a mixed trio as in the picture, a sprout of two or three bright leaves round a pink bud, two or three flat pebbles, a
# fallen twig. The grass's own bright blade tips cross their lower edge, so they sit in it. The rule of decision 0086 (no
# flower nor coloured speck in the grass) is the owner's to set aside, and they have.
#
#   python3 -I tools/mockups/look_grass5.py [out folder]      writes grass5-meadow.png, grass5-close-up.png, grass5-details.png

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


g4 = load_module("look_grass4")
g1 = g4.g1
h, hexc = g1.h, g1.hexc
TILE = 16
ONE_IN = 140

C = {
    "w": hexc("#f6f3e4"), "W": hexc("#dcd8c6"),           # a daisy's petal, lit and in its own shade
    "y": hexc("#f6e46a"), "Y": hexc("#dcbf3c"),           # a buttercup's
    "o": hexc("#e8a83a"), "g": hexc("#c9d860"),           # a heart: warm, or a daisy's pale green-gold
    "L": hexc("#8ee64e"), "l": hexc("#62c23a"), "d": hexc("#3f8c2c"),  # a sprout's leaves: lit, body, shade
    "p": hexc("#f4b6c6"), "P": hexc("#e0849c"),           # its bud
    "s": hexc("#d4cebd"), "m": hexc("#a8a290"), "n": hexc("#7f7a6b"),  # a pebble: lit, body, shade
    "b": hexc("#8a6440"), "B": hexc("#6a4a2e"),           # a twig
}

# Each detail: rows of letters ('.' is the grass), its kind.
DAISY = [".w.", "wgw", ".W."]
BUTTERCUP = [".y.", "yoy", ".Y."]


def trio(flowers, spots):
    """Three small flowers at the given offsets, in a box of their own."""
    w = max(x for x, _ in spots) + 3
    hgt = max(y for _, y in spots) + 3
    grid = [["."] * w for _ in range(hgt)]
    for f, (x, y) in zip(flowers, spots):
        for j, row in enumerate(f):
            for i, ch in enumerate(row):
                if ch != ".":
                    grid[y + j][x + i] = ch
    return ["".join(r) for r in grid]


DETAILS = [
    ("daisies", trio([DAISY, DAISY, DAISY], [(0, 0), (5, 2), (1, 5)])),
    ("daisies", trio([DAISY, DAISY], [(0, 1), (4, 0)])),
    ("buttercups", trio([BUTTERCUP, BUTTERCUP, BUTTERCUP], [(1, 0), (5, 3), (0, 5)])),
    ("mixed", trio([DAISY, DAISY, BUTTERCUP], [(0, 0), (6, 1), (1, 5)])),
    ("sprout", ["..L..", ".LlL.", "Llpld", ".dPd.", "..d.."]),
    ("sprout", [".LL.L", "Lllld", ".dpd.", "..d.."]),
    ("pebbles", ["ssm..", "mmn..", ".....", "..ssm", "..mmn"]),
    ("pebbles", ["ssm...", "mmn.sm", "....mn"]),
    ("twig", ["b....", ".bb..", "...bB", "..b.."]),
]


def scene(W_T=40, H_T=24, seed=31):
    v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=1.05, designs=4, pebbles=False)
    g1.TW, g1.TH, g1.W, g1.H = W_T, H_T, W_T * TILE, H_T * TILE
    g4.TW, g4.TH, g4.W, g4.H = W_T, H_T, W_T * TILE, H_T * TILE
    img = g4.ground(v, seed)
    light = [hexc(c) for c in g4.LIGHT_TONES]
    tile = g4.grid(g4.LIGHT)
    placed = []
    for ty in range(H_T):
        for tx in range(W_T):
            if h(tx, ty, seed, 300) * ONE_IN >= 1:
                continue
            name, rows = DETAILS[int(h(tx, ty, seed, 301) * len(DETAILS))]
            paint(img, rows, tx, ty, seed, tile, light, name in ("daisies", "buttercups", "mixed", "sprout"))
            placed.append((tx, ty, name))
    return img, placed


def paint(img, rows, tx, ty, seed, tile, light, grows=True):
    w, hh = len(rows[0]), len(rows)
    ox = tx * TILE + 1 + int(h(tx, ty, seed, 302) * max(1, TILE - w - 2))
    oy = ty * TILE + 1 + int(h(tx, ty, seed, 303) * max(1, TILE - hh - 2))
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            if ch != ".":
                img[oy + j, ox + i] = C[ch]
    # the grass's own bright blade tips over the lower edge of what grows, so it sits in the grass (a stone or a twig lies
    # on the ground whole)
    for i in range(w if grows else 0):
        y = oy + hh - 1
        x = ox + i
        t = tile[y % TILE, x % TILE]
        if t >= 3 and h(x, y, seed, 304) < 0.35 and rows[hh - 1][i] != ".":
            img[y, x] = light[t]


def main(folder):
    os.makedirs(folder, exist_ok=True)
    try:
        font = ImageFont.load_default(size=24)
    except TypeError:
        font = ImageFont.load_default()
    # a stretch with a typical number of them (about ten to a meadow): the first seed from 31 that gives six to nine
    seed = 31
    while True:
        img, placed = scene(seed=seed)
        if 6 <= len(placed) <= 9:
            break
        seed += 1
    print(f"look_grass5: {len(placed)} details in {40 * 24} tiles, about {len(placed) * 1400 / 960:.0f} to a meadow of 1,400")
    out = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8))
    out.resize((out.width * 3, out.height * 3), Image.NEAREST).save(os.path.join(folder, "grass5-meadow.png"))
    # a close-up round the first few
    crops = []
    for tx, ty, name in placed[:4]:
        x0, y0 = max(0, tx * TILE - 16), max(0, ty * TILE - 16)
        c = out.crop((x0, y0, x0 + 48, y0 + 48)).resize((48 * 8, 48 * 8), Image.NEAREST)
        ImageDraw.Draw(c).text((8, 6), name, fill=(240, 244, 232), font=font, stroke_width=3, stroke_fill=(24, 36, 30))
        crops.append(c)
    sheet = Image.new("RGB", (48 * 8 * 2, 48 * 8 * ((len(crops) + 1) // 2)))
    for i, c in enumerate(crops):
        sheet.paste(c, ((i % 2) * 48 * 8, (i // 2) * 48 * 8))
    sheet.save(os.path.join(folder, "grass5-close-up.png"))
    # every detail on a tile of grass, large
    g1.TW, g1.TH, g1.W, g1.H = len(DETAILS), 1, len(DETAILS) * TILE * 2, TILE * 2
    g4.TW, g4.TH, g4.W, g4.H = len(DETAILS) * 2, 2, len(DETAILS) * TILE * 2, TILE * 2
    v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    base = g4.ground(v, 5)
    light = [hexc(c) for c in g4.LIGHT_TONES]
    tile = g4.grid(g4.LIGHT)
    for k, (name, rows) in enumerate(DETAILS):
        paint(base, rows, k * 2, 0, 5, tile, light, name in ("daisies", "buttercups", "mixed", "sprout"))
    big = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8)).resize((base.shape[1] * 8, base.shape[0] * 8), Image.NEAREST)
    draw = ImageDraw.Draw(big)
    for k, (name, _) in enumerate(DETAILS):
        draw.text((k * TILE * 2 * 8 + 6, TILE * 2 * 8 - 30), name, fill=(240, 244, 232), font=font, stroke_width=3, stroke_fill=(24, 36, 30))
    big.save(os.path.join(folder, "grass5-details.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "grass"))
