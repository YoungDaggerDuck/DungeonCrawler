# Ten oases with the chosen water: mock-ups only (20 December 2026, 19:52, the owner on A3: "Very nice! Have more sand
# around though! And some small grass patches in the sand (like pebbles in the old grass). And show me 10 examples").
#
# Each oasis is drawn from a seed of its own, as the game would lay it:
#   - the spring: two or three blobs of tiles, every tile in a square of four (as the game's pools are), its edge natural
#     (look_water_alive.natural: the tiles' corners and steps rounded as the game's blocks are, a slow wobble);
#   - the water as the owner chose it (A3): clear, the wet sand floor showing through with shells, a starfish and pebbles,
#     ripples and glints, the pale rim still; shown here as one frame;
#   - sand round it four to six tiles wide (more than before), its edge decided at tiles' corners as grounds meet in the
#     game, the meadow's grass beyond lapping over it;
#   - small patches of grass in the sand, one tile in eight away from the water and the grass's edge, as the grass holds
#     its rare details (decision 0096): a tuft, a pair of tufts, or a little patch, each with a pixel of shade on the sand;
#   - the owner's palms, five to seven, on the sand within three tiles of the water (their foot ten pixels from it at
#     the least) and apart from each other.
#
#   python3 -I tools/mockups/look_oasis10.py [folder]      (build/mockups/oasis10 by default)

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


la = load_module("look_water_alive")
lw = la.lw
g4, ta, h, hexc = lw.g4, lw.ta, lw.h, lw.hexc
TILE = 16
TW, TH = 34, 24
W, H = TW * TILE, TH * TILE
for m in (la, lw):
    m.W, m.H = W, H

TUFTS = [
    [".a.a.", "aabaa", ".bcb."],
    ["a..a", "ab.ab", ".c..c"],
    [".a..", "aaba", "abba", ".cc."],
    ["..a.a..", ".aabaa.", "abbcbba", ".cc.cc."],
]


def pool_tiles(rng):
    """The spring's tiles: two or three squashed blobs near the middle, then every tile in a square of four."""
    m = np.zeros((TH, TW), bool)
    cx, cy = TW / 2 + rng.uniform(-1.5, 1.5), TH / 2 + rng.uniform(-1, 1)
    for k in range(int(rng.integers(2, 4))):
        bx, by = cx + rng.uniform(-3.5, 3.5), cy + rng.uniform(-2, 2)
        rx, ry = rng.uniform(2.6, 4.6), rng.uniform(1.8, 3.2)
        yy, xx = np.mgrid[0:TH, 0:TW]
        m |= ((xx + 0.5 - bx) / rx) ** 2 + ((yy + 0.5 - by) / ry) ** 2 <= 1
    # every tile in a square of four: grow, then keep only squares
    sq = np.zeros_like(m)
    for y in range(TH - 1):
        for x in range(TW - 1):
            if m[y:y + 2, x:x + 2].sum() >= 3:
                sq[y:y + 2, x:x + 2] = True
    lab, n = ndimage.label(sq)
    if n > 1:
        sizes = ndimage.sum(sq, lab, range(1, n + 1))
        sq = lab == (int(np.argmax(sizes)) + 1)
    return ndimage.binary_fill_holes(sq)


def ground(seed, pool):
    grass_v = dict(name="standard", light=g4.LIGHT_TONES, dark=g4.DARK_TONES, scale=5, cut=9, designs=4, pebbles=False)
    for m in (g4, g4.g1):
        m.TW, m.TH, m.W, m.H = TW, TH, W, H
    img = g4.ground(grass_v, seed).astype(float)
    light = [hexc(c) for c in g4.LIGHT_TONES]
    # sand: corners within four to six tiles of the spring, by a slow field
    py, px = np.nonzero(pool)
    def corner(i, j):
        dist = np.min(np.hypot(px + 0.5 - i, py + 0.5 - j))
        return dist <= 4.2 + 1.8 * g4.g1.field(i, j, 4.0, seed + 7)
    c = np.array([[corner(i, j) for i in range(TW + 1)] for j in range(TH + 1)])
    sandy = np.zeros((H, W), bool)
    for ty in range(TH):
        for tx in range(TW):
            for y in range(TILE):
                for x in range(TILE):
                    sandy[ty * TILE + y, tx * TILE + x] = g4.dark_at(c, tx, ty, (x + 0.5) / TILE, (y + 0.5) / TILE)
    tones = [hexc(t) for t in lw.sand.WARM]
    st = lw.sand.sand_tile(True)
    gt = lw.grid(g4.LIGHT)
    yy, xx = np.mgrid[0:H, 0:W]
    img[sandy] = np.array(tones)[st[yy % TILE, xx % TILE]][sandy]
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
    return img, sandy, tones


def tufts(img, sandy, water_tiles, seed, tones):
    """Small patches of grass in the sand, one tile in eight, away from the water and from the grass's edge."""
    near_water = ndimage.binary_dilation(water_tiles, iterations=2)
    cols = {"a": hexc(g4.LIGHT_TONES[4]), "b": hexc(g4.LIGHT_TONES[2]), "c": hexc(g4.DARK_TONES[1])}
    placed = []
    for ty in range(TH):
        for tx in range(TW):
            if near_water[ty, tx] or h(tx, ty, seed, 95) >= 1 / 8:
                continue
            t = TUFTS[int(h(tx, ty, seed, 96) * len(TUFTS))]
            ox = tx * TILE + 3 + int(h(tx, ty, seed, 97) * 6)
            oy = ty * TILE + 4 + int(h(tx, ty, seed, 98) * 6)
            hh, ww = len(t), len(t[0])
            if not sandy[oy - 4:oy + hh + 4, ox - 4:ox + ww + 4].all():
                continue
            for y, row in enumerate(t):
                for x, ch in enumerate(row):
                    if ch != ".":
                        img[oy + y, ox + x] = cols[ch]
            for x in range(ww):
                if t[-1][x] != "." and img[oy + hh, ox + x + 1].sum() > 0:
                    img[oy + hh, ox + x + 1] = hexc(lw.sand.WARM[1])
            placed.append((ty, tx))
    return placed


def palms(img, water, water_tiles, sandy, rng, avoid):
    ps = lw.sand.palms()
    dist = ndimage.distance_transform_edt(~water_tiles)
    clear = ndimage.distance_transform_edt(~water)   # in pixels, from the water as drawn
    cands = [(ty, tx) for ty in range(1, TH - 1) for tx in range(1, TW - 1)
             if 1.4 <= dist[ty, tx] <= 3.4 and sandy[ty * TILE + 12, tx * TILE + 8] and (ty, tx) not in avoid
             and clear[ty * TILE + 12, tx * TILE + 8] >= 10]
    rng.shuffle(cands)
    chosen = []
    want = int(rng.integers(5, 8))
    for ty, tx in cands:
        if all((ty - a) ** 2 + (tx - b) ** 2 >= 3.2 ** 2 for a, b in chosen):
            chosen.append((ty, tx))
        if len(chosen) >= want:
            break
    for k, (ty, tx) in enumerate(sorted(chosen)):
        rgb, bare, prgb, pon = ps[int(rng.integers(4))]
        fx, fy = tx * TILE + 8, ty * TILE + 12
        hgt, wid = bare.shape
        low = max(y for y in range(hgt) if bare[y].any())
        cols = [x for x in range(wid) if bare[low, x]]
        foot = (min(cols) + max(cols) + 1) // 2
        ox, oy = fx - foot, fy - low
        for y in range(-3, 4):
            for x in range(-12, 13):
                yy, xx = fy + y, fx + x
                if x * x / 144 + y * y / 9 <= 1 and 0 <= yy < H and 0 <= xx < W and not water[yy, xx] and sandy[yy, xx]:
                    img[yy, xx] = img[yy, xx] * 0.84
        for y in range(hgt):
            for x in range(wid):
                if bare[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = rgb[y, x]
    return len(chosen)


def oasis(seed):
    rng = np.random.default_rng(seed)
    pool = pool_tiles(rng)
    img, sandy, tones = ground(seed, pool)
    tiles = np.zeros((H, W), bool)
    for ty, tx in zip(*np.nonzero(pool)):
        tiles[ty * TILE:(ty + 1) * TILE, tx * TILE:(tx + 1) * TILE] = True
    water = la.natural(tiles, seed=seed)
    avoid = tufts(img, sandy & ~ndimage.binary_dilation(water, iterations=6), pool, seed, tones)
    d = ndimage.distance_transform_cdt(water, metric="chessboard").astype(float)
    things = la.floor_things(water, rng_seed=seed)
    fl, thing = la.floor(water, things)
    pal = la.palette(la.SHELL_COLOURS.values())
    img = la.frame(img, water, d, fl, thing, pal, 0.15, 12.0, np.zeros_like(water), caustics=False)
    n = palms(img, water, pool, sandy, rng, set(avoid))
    return img, len(avoid), n


def main(folder):
    os.makedirs(folder, exist_ok=True)
    shots = []
    for k in range(10):
        img, tuft_count, palm_count = oasis(101 + k * 7)
        im = ta.to_image(img, 2)
        ta.label(im, f"{k + 1}", 8, 6)
        im.save(os.path.join(folder, f"oasis-{k + 1:02d}.png"))
        shots.append(img)
        print(f"look_oasis10: oasis {k + 1}: {tuft_count} patches of grass, {palm_count} palms")
    gap = 6
    sheet = np.full(((H + gap) * 5 + gap, (W + gap) * 2 + gap, 3), 28.0)
    for k, img in enumerate(shots):
        y0, x0 = gap + (k // 2) * (H + gap), gap + (k % 2) * (W + gap)
        sheet[y0:y0 + H, x0:x0 + W] = img
    im = ta.to_image(sheet, 1)
    for k in range(10):
        ta.label(im, f"{k + 1}", gap + (k % 2) * (W + gap) + 6, gap + (k // 2) * (H + gap) + 4)
    im.save(os.path.join(folder, "oases-10.png"))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join(REPO, "build", "mockups", "oasis10"))
