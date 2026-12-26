# Cleaner water for the skywell's spring: mock-ups only (20 December 2026, 17:35, the owner: "Remove the shrubs though..
# And suggest some cleaner water textures").
#
# The spring as the game lays it now (decisions 0105 and 0106): tiles of water in the rippled sand, flat on it, a pale rim
# where they meet; the owner's palms round it. Only the water's body changes between the versions:
#   1 now: as the game paints it, mottled patches and grain, its deep further in, level glints;
#   2 calm: flat, a band of shallows, the deep a tone down, a few short glints;
#   3 tiled ripples: a tile of water sixteen pixels square repeated, as the grass and the sand are, soft level ripples;
#   4 bands: the depth in three clean steps from the shore in, nothing else but a rare glint;
#   5 sand below: the shallows show the sand's own ripples through them, then a flat body;
#   6 sheen: flat, with the sky's light lying on it in long slanting strokes.
#
#   python3 -I tools/mockups/look_water.py [folder]      (build/mockups/water by default)

import importlib.util
import math
import os
import sys

import numpy as np
from scipy import ndimage

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


sand = load_module("look_sand")
g4, ta, h, hexc, grid = sand.g4, sand.ta, sand.h, sand.hexc, sand.grid
TILE = 16
TW, TH = 26, 18
W, H = TW * TILE, TH * TILE

RIM = hexc("#a6e2d6")
SHALLOW = hexc("#6cc9c4")
BODY = [hexc(c) for c in ("#1f8a93", "#2a979d", "#35a3a7", "#41aeb0")]
DEEP = hexc("#1a7884")
GLINT = hexc("#c8f0e8")

# The spring's tiles, as a run of blobs would lay them: whole tiles, its edge by tiles.
POOL = [
    "..........................",
    "..........................",
    "..........................",
    "..........................",
    "..........................",
    "..........wwwwww..........",
    ".........wwwwwwww.........",
    "........wwwwwwwwwww.......",
    "........wwwwwwwwwwww......",
    "........wwwwwwwwwwww......",
    ".........wwwwwwwwwww......",
    "..........wwwwwwwww.......",
    "............wwwww.........",
    "..........................",
    "..........................",
    "..........................",
    "..........................",
    "..........................",
]


def ground(seed=5):
    grass_v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    for m in (g4, g4.g1):
        m.TW, m.TH, m.W, m.H = TW, TH, W, H
    img = g4.ground(grass_v, seed).astype(float)
    light = [hexc(c) for c in g4.LIGHT_TONES]
    c = np.array([[((i - 13) / 11.5) ** 2 + ((j - 9) / 8.2) ** 2 <= 1 for i in range(TW + 1)] for j in range(TH + 1)])
    sandy = np.zeros((H, W), bool)
    for ty in range(TH):
        for tx in range(TW):
            for y in range(TILE):
                for x in range(TILE):
                    sandy[ty * TILE + y, tx * TILE + x] = g4.dark_at(c, tx, ty, (x + 0.5) / TILE, (y + 0.5) / TILE)
    tones = [hexc(t) for t in sand.WARM]
    st = sand.sand_tile(True)
    gt = grid(g4.LIGHT)
    for y in range(H):
        for x in range(W):
            if sandy[y, x]:
                img[y, x] = tones[st[y % TILE, x % TILE]]
    for y in range(H):
        for x in range(W):
            if not sandy[y, x]:
                continue
            near = [(nx, ny) for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1), (x - 2, y), (x + 2, y), (x, y - 2), (x, y + 2))
                    if 0 <= nx < W and 0 <= ny < H and not sandy[ny, nx]]
            if near:
                lt = gt[y % TILE, x % TILE]
                if lt >= 3 and h(x, y, seed, 34) < 0.75:
                    img[y, x] = light[lt]
                elif any(abs(nx - x) + abs(ny - y) == 1 for nx, ny in near):
                    img[y, x] = tones[0]
    water = np.zeros((H, W), bool)
    for ty, row in enumerate(POOL):
        for tx, ch in enumerate(row):
            if ch == "w":
                water[ty * TILE:(ty + 1) * TILE, tx * TILE:(tx + 1) * TILE] = True
    return img, water, st, tones


def water_tile():
    """A tile of water sixteen pixels square: its body, and soft level ripples: a light stroke three to six pixels long
    over a pixel of shade, three to a tile, none two on a row."""
    t = np.full((16, 16), 1)
    strokes = [(3, 3, 5), (8, 10, 4), (13, 1, 5)]
    for y, x0, n in strokes:
        for k in range(n):
            x = (x0 + k) % 16
            t[y, x] = 3 if 0 < k < n - 1 else 2
            t[(y + 1) % 16, x] = 0 if 0 < k < n - 1 else t[(y + 1) % 16, x]
    return t


def paint(img, water, st, tones, v):
    img = img.copy()
    d = ndimage.distance_transform_cdt(water, metric="chessboard")
    wt = water_tile()
    for y in range(H):
        for x in range(W):
            if not water[y, x]:
                continue
            k = d[y, x]
            if k == 1:
                img[y, x] = RIM
                continue
            name = v["name"]
            if name == "now":
                if k <= 3:
                    c = SHALLOW
                else:
                    patch = g4.g1.field(x, y, 7, 3) + 0.5 * g4.g1.field(x, y, 3, 4)
                    tone = 1 if patch < 0.7 else 2
                    r = h(x, y, 11)
                    tone += 1 if r < 0.07 else -1 if r < 0.14 else 0
                    c = BODY[max(0, min(3, tone))]
                    if k > 14 + int(4 * g4.g1.field(x, y, 6, 5)):
                        c = BODY[max(0, tone - 1)] if tone > 0 else DEEP
                if k > 4 and h(x // 3, y, 61) < 0.012:
                    c = GLINT
            elif name == "calm":
                c = SHALLOW if k <= 3 else BODY[1] if k <= 12 else BODY[0]
                if k > 4 and (y % 7 == 3) and h(x // 4, y, 71) < 0.07:
                    c = GLINT
            elif name == "tiled ripples":
                c = SHALLOW if k <= 2 else [DEEP, BODY[1], BODY[3], hexc("#7fd3cc")][wt[y % 16, x % 16]]
            elif name == "bands":
                c = SHALLOW if k <= 3 else BODY[2] if k <= 7 else BODY[1] if k <= 13 else BODY[0]
                if k > 4 and (y % 9 == 4) and h(x // 5, y, 81) < 0.05:
                    c = GLINT
            elif name == "sand below":
                if k <= 8:
                    s = st[y % TILE, x % TILE]
                    c = [hexc("#4aa9a6"), hexc("#5cb9b4"), hexc("#6cc9c4"), hexc("#94dcd2"), hexc("#a6e4da")][s] if k <= 4 else \
                        [BODY[1], BODY[2], BODY[2], BODY[3], hexc("#5cbcb6")][s]
                else:
                    c = BODY[1]
            elif name == "sheen":
                c = SHALLOW if k <= 2 else BODY[1]
                u = (x + y * 2) % 23
                if k > 3 and u in (0, 1) and h((x + 2 * y) // 23, y // 6, 91) < 0.5:
                    c = BODY[3] if u == 1 else hexc("#8fd8cf")
            img[y, x] = c
    return img


def palms(img, water, seed=3):
    ps = sand.palms()
    spots = [(7, 6), (19, 6), (21, 11), (7, 12), (15, 15), (11, 4)]
    placed = []
    for k, (tx, ty) in enumerate(spots):
        rgb, bare, prgb, pon = ps[k % 4]
        placed.append((ty, tx, rgb, bare))
    for ty, tx, rgb, bare in sorted(placed):
        fx, fy = tx * TILE + 8, ty * TILE + 12
        hgt, wid = bare.shape
        low = max(y for y in range(hgt) if bare[y].any())
        cols = [x for x in range(wid) if bare[low, x]]
        foot = (min(cols) + max(cols) + 1) // 2
        ox, oy = fx - foot, fy - low
        for y in range(-3, 4):
            for x in range(-12, 13):
                if x * x / 144 + y * y / 9 <= 1 and 0 <= fy + y < H and 0 <= fx + x < W and not water[fy + y, fx + x]:
                    img[fy + y, fx + x] = img[fy + y, fx + x] * 0.84
        for y in range(hgt):
            for x in range(wid):
                if bare[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = rgb[y, x]
    return img


VERSIONS = [dict(name=n) for n in ("now", "calm", "tiled ripples", "bands", "sand below", "sheen")]


def main(folder):
    os.makedirs(folder, exist_ok=True)
    base, water, st, tones = ground()
    scenes = []
    for n, v in enumerate(VERSIONS, 1):
        img = palms(paint(base, water, st, tones, v), water)
        scenes.append(img)
        im = ta.to_image(img, 3)
        ta.label(im, f"{n} {v['name']}", 8, 6)
        im.save(os.path.join(folder, f"water-{n:02d}-{v['name'].replace(' ', '-')}.png"))
        print(f"look_water: water-{n:02d}")
    gap = 6
    sheet = np.full(((H + gap) * 3 + gap, (W + gap) * 2 + gap, 3), 28.0)
    for k, img in enumerate(scenes):
        y0, x0 = gap + (k // 2) * (H + gap), gap + (k % 2) * (W + gap)
        sheet[y0:y0 + H, x0:x0 + W] = img
    im = ta.to_image(sheet, 2)
    for k, v in enumerate(VERSIONS):
        ta.label(im, f"{k + 1} {v['name']}", 2 * (gap + (k % 2) * (W + gap)) + 8, 2 * (gap + (k // 2) * (H + gap)) + 6)
    im.save(os.path.join(folder, "water-all.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "water"))
