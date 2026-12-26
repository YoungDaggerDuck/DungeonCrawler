# Sand for the oasis: mock-ups only (20 December 2026, 15:59, the owner: "For the oasis we need more sandy tiles as well.
# Can you try to create some of those for me to review?").
#
# A sand tile is sixteen pixels square in five tones, as the owner's grass tile is (look_grass4), and of the same hand:
# its marks are found where the grass tile has its own (a grain of light where the grass has a bright blade, a speck of
# shade where it has its darkest), only fewer and flatter, since sand is smoother than grass. Six versions:
#   1 warm: plain warm sand, a few grains of light and specks of shade;
#   2 ripples: the same, with low ripples the wind leaves, a lit crest and a shaded trough every four rows;
#   3 pebbled: warm, with a small pebble in one tile of four;
#   4 pale: a cooler, paler sand, near the skywell's silt now;
#   5 golden: a deeper, yellower sand;
#   6 tufted: warm, with a tuft of grass in one tile of six.
# Each is shown at an oasis: the spring in the middle, a wide shore of sand round it, the meadow's grass beyond lapping
# over the sand's edge as it does over bare earth (areas decided at tiles' corners, cut straight or at 45 degrees), a band
# of wet sand at the water, and the owner's four palms on the sand (their patch of grass left off there).
#
#   python3 -I tools/mockups/look_sand.py [folder]      (build/mockups/sand by default)

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


g4 = load_module("look_grass4")
ta = load_module("look_trees_angle")
ex = load_module("export_trees")
fin = ex.fin
h, hexc, grid = g4.g1.h, g4.g1.hexc, g4.grid
TILE = 16
TW, TH = 30, 20
W, H = TW * TILE, TH * TILE

WARM = ["#a88454", "#bf9a64", "#d0ad76", "#dfc089", "#ecd4a2"]
PALE = ["#a3977e", "#b8ad92", "#c9c0a6", "#d8d1ba", "#e8e3d0"]
GOLDEN = ["#b07a36", "#c78f43", "#d8a554", "#e6bb69", "#f2d184"]


def sand_tile(ripples=False):
    """Sand of the grass's hand: body tone 2; a grain of light (3, now and then 4) at half the grass's bright marks; a
    speck of shade (1) at its darkest; with ripples, a lit crest and a shaded trough every four rows, wavering."""
    t = grid(g4.LIGHT)
    s = np.full((16, 16), 2)
    for y in range(16):
        for x in range(16):
            if t[y, x] == 4 and h(x, y, 41) < 0.45:
                s[y, x] = 4 if h(x, y, 42) < 0.25 else 3
            elif t[y, x] == 0 and h(x, y, 43) < 0.6:
                s[y, x] = 1
    if ripples:
        for x in range(16):
            wave = int(round(1.2 * math.sin(2 * math.pi * x / 16)))
            for k in range(4):
                crest = (4 * k + wave) % 16
                s[crest, x] = 3
                s[(crest + 1) % 16, x] = 1 if h(x, k, 44) < 0.8 else 2
    return s


def tuft():
    return [".a..b", ".ab.b", "aabbb", ".ccc."]


def palms():
    out = []
    for name, rgb, on in ex.designs()["PalmDesignsTable"]:
        ys, xs = np.nonzero(on)
        sl = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1))
        rgb, on = rgb[sl], on[sl]
        leaves, bark, patch = ex.parts(rgb, on)
        out.append((rgb, on & ~patch, rgb, on))
    return out


def corners(fn):
    return np.array([[fn(i, j) for i in range(TW + 1)] for j in range(TH + 1)], bool)


def area(c):
    m = np.zeros((H, W), bool)
    for ty in range(TH):
        for tx in range(TW):
            for y in range(TILE):
                for x in range(TILE):
                    m[ty * TILE + y, tx * TILE + x] = g4.dark_at(c, tx, ty, (x + 0.5) / TILE, (y + 0.5) / TILE)
    return m


def pool(i, j):
    """Inside the spring: three blobs, in tiles."""
    for cx, cy, rx, ry in ((14.5, 10, 5.2, 3.6), (18.5, 8.5, 3.4, 3.0), (11.5, 11.5, 3.0, 2.6)):
        if ((i - cx) / rx) ** 2 + ((j - cy) / ry) ** 2 <= 1:
            return True
    return False


def scene(v, seed=5):
    grass_v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    g4.TW, g4.TH, g4.W, g4.H = TW, TH, W, H
    g4.g1.TW, g4.g1.TH, g4.g1.W, g4.g1.H = TW, TH, W, H
    img = g4.ground(grass_v, seed).astype(float)
    light = [hexc(c) for c in g4.LIGHT_TONES]
    water_c = corners(pool)
    reach = lambda i, j: min(math.hypot((i - a) / 1.0, (j - b) / 1.0) for a in range(TW + 1) for b in range(TH + 1) if water_c[b, a])
    sand_c = corners(lambda i, j: reach(i, j) <= 2.6 + 2.2 * g4.g1.field(i, j, 3.5, seed + 7))
    water = area(water_c)
    sand = area(sand_c) | water
    tones = [hexc(c) for c in v["tones"]]
    st = sand_tile(v.get("ripples", False))
    for y in range(H):
        for x in range(W):
            if sand[y, x]:
                img[y, x] = tones[st[y % TILE, x % TILE]]
    # the grass laps over the sand's edge: its bright blades over it, a line of shade on the sand under them
    for y in range(H):
        for x in range(W):
            if not sand[y, x] or water[y, x]:
                continue
            near = [(nx, ny) for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1), (x - 2, y), (x + 2, y), (x, y - 2), (x, y + 2))
                    if 0 <= nx < W and 0 <= ny < H and not sand[ny, nx]]
            if not near:
                continue
            lt = grid(g4.LIGHT)[y % TILE, x % TILE]
            if lt >= 3 and h(x, y, seed, 34) < 0.75:
                img[y, x] = light[lt]
            elif any(abs(nx - x) + abs(ny - y) == 1 for nx, ny in near):
                img[y, x] = tones[0]
    # details: pebbles, tufts
    if v.get("pebbles") or v.get("tufts"):
        for ty in range(TH):
            for tx in range(TW):
                ox, oy = tx * TILE + 4 + int(h(tx, ty, 92) * 7), ty * TILE + 5 + int(h(tx, ty, 93) * 6)
                if not all(sand[oy + dy, ox + dx] and not water[oy + dy, ox + dx] for dy in range(-2, 7) for dx in range(-2, 8)):
                    continue
                if v.get("pebbles") and h(tx, ty, 90) < 0.25:
                    pb = g4.g1.PEBBLES[int(h(tx, ty, 91) * len(g4.g1.PEBBLES))]
                    for yy, row in enumerate(pb):
                        for xx, ch in enumerate(row):
                            if ch != ".":
                                img[oy + yy, ox + xx] = g4.g1.STONE[ch]
                    for xx in range(-1, len(pb[0]) + 1):
                        img[oy + len(pb), ox + xx] = tones[1]
                if v.get("tufts") and h(tx, ty, 95) < 1 / 6:
                    cols = {"a": light[4], "b": light[2], "c": tones[1]}
                    for yy, row in enumerate(tuft()):
                        for xx, ch in enumerate(row):
                            if ch != ".":
                                img[oy + yy, ox + xx] = cols[ch]
    # the spring: wet sand round it, then a pale line, shallows and the deep
    dist = np.full((H, W), 99)
    from scipy import ndimage
    dist = ndimage.distance_transform_cdt(water, metric="taxicab")
    outside = ndimage.distance_transform_cdt(~water, metric="taxicab")
    deep, mid, shallow, line = hexc("#1f8a93"), hexc("#2a979d"), hexc("#41aeb0"), hexc("#6cc9c4")
    for y in range(H):
        for x in range(W):
            if water[y, x]:
                d = dist[y, x]
                c = line if d == 1 else shallow if d <= 3 else mid if d <= 9 else deep
                if d > 4 and h(x // 3, y, 61) < 0.012:
                    c = hexc("#a6e4dc")
                img[y, x] = c
            elif sand[y, x] and outside[y, x] <= 2:
                img[y, x] = tones[st[y % TILE, x % TILE]] * (0.76 if outside[y, x] == 1 else 0.85)
    # palms on the sand, back to front
    ps = palms()
    spots = [(6, 6), (23, 5), (24, 13), (8, 15), (19, 16), (4, 10)]
    placed = []
    for k, (tx, ty) in enumerate(spots):
        rgb, bare, prgb, pon = ps[k % 4]
        placed.append((ty, tx, rgb, bare, pon))
    for ty, tx, rgb, bare, pon in sorted(placed):
        fx, fy = tx * TILE + 8, ty * TILE + 12
        hgt, wid = bare.shape
        low = max(y for y in range(hgt) if bare[y].any())
        cols = [x for x in range(wid) if bare[low, x]]
        foot = (min(cols) + max(cols) + 1) // 2
        on_sand = sand[min(H - 1, fy), min(W - 1, fx)]
        shown = bare if on_sand else pon
        ox, oy = fx - foot, fy - low
        # on sand: a soft shade first, from the foot down and to the right, flat
        if on_sand:
            for y in range(-2, 4):
                for x in range(-7, 16):
                    if (x - 4) ** 2 / 120 + (y - 0.5) ** 2 / 7 <= 1:
                        yy, xx = fy + y, fx + x
                        if 0 <= yy < H and 0 <= xx < W and sand[yy, xx] and not water[yy, xx]:
                            img[yy, xx] = img[yy, xx] * 0.84
        for y in range(hgt):
            for x in range(wid):
                if shown[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = rgb[y, x]
    return img


VERSIONS = [
    dict(name="warm", tones=WARM),
    dict(name="ripples", tones=WARM, ripples=True),
    dict(name="pebbled", tones=WARM, pebbles=True),
    dict(name="pale", tones=PALE),
    dict(name="golden", tones=GOLDEN),
    dict(name="tufted", tones=WARM, tufts=True),
]


def main(folder):
    os.makedirs(folder, exist_ok=True)
    scenes = []
    for n, v in enumerate(VERSIONS, 1):
        img = scene(v)
        im = ta.to_image(img, 3)
        ta.label(im, f"{n} {v['name']}", 8, 6)
        im.save(os.path.join(folder, f"sand-{n:02d}-{v['name']}.png"))
        scenes.append(img)
        print(f"look_sand: sand-{n:02d}-{v['name']}.png")
    # all six at twice the size, two across
    gap = 6
    sheet = np.full(((H + gap) * 3 + gap, (W + gap) * 2 + gap, 3), 28.0)
    for k, img in enumerate(scenes):
        y0, x0 = gap + (k // 2) * (H + gap), gap + (k % 2) * (W + gap)
        sheet[y0:y0 + H, x0:x0 + W] = img
    im = ta.to_image(sheet, 2)
    for k, v in enumerate(VERSIONS):
        ta.label(im, f"{k + 1} {v['name']}", 2 * (gap + (k % 2) * (W + gap)) + 8, 2 * (gap + (k // 2) * (H + gap)) + 6)
    im.save(os.path.join(folder, "sand-all.png"))
    # the tiles alone, four by three of each, beside the grass's
    tiles = []
    for v in VERSIONS:
        st = sand_tile(v.get("ripples", False))
        tones = [hexc(c) for c in v["tones"]]
        tiles.append(np.array([[tones[st[y % 16, x % 16]] for x in range(64)] for y in range(48)]))
    gt = grid(g4.LIGHT)
    gl = [hexc(c) for c in g4.LIGHT_TONES]
    tiles.append(np.array([[gl[gt[y % 16, x % 16]] for x in range(64)] for y in range(48)]))
    strip = np.full((52, len(tiles) * 68 + 4, 3), 28.0)
    for k, t in enumerate(tiles):
        strip[2:50, 4 + k * 68:4 + k * 68 + 64] = t
    im = ta.to_image(strip, 4)
    for k, name in enumerate([v["name"] for v in VERSIONS] + ["grass"]):
        ta.label(im, f"{k + 1 if k < len(VERSIONS) else ''} {name}".strip(), 4 * (4 + k * 68) + 4, 8)
    im.save(os.path.join(folder, "sand-tiles.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "sand"))
