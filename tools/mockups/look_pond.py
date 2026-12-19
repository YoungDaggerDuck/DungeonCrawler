# The pond's edge and wall, for the owner to choose (milestone 18, decision 0088). The meadow scene of look 1 (its plain
# grass with small flowers, its path of earth), and the pond painted six ways at its edge and six ways at its wall. A
# mock-up only: nothing here is the game's code.
#
#   python3 -I tools/mockups/look_pond.py [out folder]          (default build/mockups/pond)
#
# Smooth across tiles, as tile games blend: the pond's outline is not its tiles' steps but a field, the water's tiles
# blurred and cut at a level wobbled by a slow noise, so it runs round corners and across tile lines; every shade of the
# edge and the wall is read from distances to that outline, not from the tile a pixel is in.

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image

_here = os.path.dirname(os.path.abspath(__file__))
_spec = importlib.util.spec_from_file_location("look_variants", os.path.join(_here, "look_variants.py"))
lv = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(lv)

TS, PW, PH, W, H = lv.TS, lv.PW, lv.PH, lv.W, lv.H
h, noise, hexc, ramp = lv.h, lv.noise, lv.hexc, lv.ramp

G = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")
grass = lv.grass_plain(G)
D = ramp("#5d4433", "#7c5e45", "#8a6a4e", "#9f7d5e")
WATER = {"shallow": hexc("#3c8c94"), "deep": hexc("#1f5966"), "glint": hexc("#8fd3d6")}


def blur(a, sigma):
    r = int(sigma * 3)
    k = np.exp(-(np.arange(-r, r + 1) ** 2) / (2 * sigma * sigma))
    k /= k.sum()
    pad = np.pad(a, r, mode="edge")
    out = np.apply_along_axis(lambda m: np.convolve(m, k, mode="valid"), 1, pad)
    out = np.apply_along_axis(lambda m: np.convolve(m, k, mode="valid"), 0, out)
    return out


def water_field(sigma=5.0, wobble=0.16):
    tiles = np.zeros((PH, PW))
    for y in range(PH):
        for x in range(PW):
            tiles[y, x] = 1.0 if lv.tile(x // TS, y // TS) == "w" else 0.0
    f = blur(tiles, sigma)
    for y in range(PH):
        for x in range(PW):
            f[y, x] += (noise(x, y, 7, 31) - 0.5) * wobble + (noise(x, y, 3, 32) - 0.5) * wobble * 0.4
    return f > 0.5


def chamfer(inside):
    # Distance in pixels (3 across, 4 corner to corner, then divided by 3) from every pixel to the nearest `inside` pixel.
    big = 10 ** 6
    d = np.where(inside, 0, big).astype(np.int64)
    for y in range(PH):
        for x in range(PW):
            v = d[y, x]
            if x > 0: v = min(v, d[y, x - 1] + 3)
            if y > 0:
                v = min(v, d[y - 1, x] + 3)
                if x > 0: v = min(v, d[y - 1, x - 1] + 4)
                if x < PW - 1: v = min(v, d[y - 1, x + 1] + 4)
            d[y, x] = v
    for y in range(PH - 1, -1, -1):
        for x in range(PW - 1, -1, -1):
            v = d[y, x]
            if x < PW - 1: v = min(v, d[y, x + 1] + 3)
            if y < PH - 1:
                v = min(v, d[y + 1, x] + 3)
                if x < PW - 1: v = min(v, d[y + 1, x + 1] + 4)
                if x > 0: v = min(v, d[y + 1, x - 1] + 4)
            d[y, x] = v
    return d / 3.0


def above_run(water):
    # For each water pixel: how many rows up to the first ground pixel above it (the wall's depth so far).
    up = np.zeros((PH, PW), dtype=int)
    for x in range(PW):
        run = 99
        for y in range(PH):
            run = run + 1 if water[y, x] else 0
            up[y, x] = run if water[y, x] else 0
    return up


def below_run(water):
    # For each water pixel: how many rows down to the first ground pixel under it.
    down = np.zeros((PH, PW), dtype=int)
    for x in range(PW):
        run = 99
        for y in range(PH - 1, -1, -1):
            run = run + 1 if water[y, x] else 0
            down[y, x] = run if water[y, x] else 0
    return down


def side_run(water, step):
    out = np.zeros((PH, PW), dtype=int)
    for y in range(PH):
        run = 99
        xs = range(PW) if step > 0 else range(PW - 1, -1, -1)
        for x in xs:
            run = run + 1 if water[y, x] else 0
            out[y, x] = run if water[y, x] else 0
    return out


def mix(a, b, t):
    return a * (1 - t) + b * t


def dither(x, y, t):
    # True on a share t of pixels, in an ordered 4 by 4 pattern: tone steps blended as pixel art blends them.
    bayer = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]
    return (bayer[y % 4][x % 4] + 0.5) / 16 < t


# ------------------------------------------------------------------------------------------------- edges (grass side)
# Each takes the grass colour, the distance to the water (pixels), and the pixel, and gives the grass's colour there.

def edge_dither_steps(c, d, x, y):
    # Three dithered steps of darkening over six pixels, then the darkest tone a pixel wide at the brink.
    if d <= 1.0:
        return G[0] * 0.8
    if d < 7:
        t = 1 - (d - 1) / 6
        step = t * 3
        k = int(step)
        frac = step - k
        tones = [c, mix(c, G[1], 0.6), G[1] * 0.85, G[0] * 0.85]
        return tones[min(3, k + (1 if dither(x, y, frac) else 0))]
    return c


def edge_soft_gradient(c, d, x, y):
    # A smooth fall of light into the hole over ten pixels, the brink a shade darker still.
    if d < 10:
        t = (1 - d / 10) ** 1.6
        c = c * (1 - 0.55 * t)
    if d <= 1.0:
        c = c * 0.75
    return c


def edge_speckled(c, d, x, y):
    # As the owner's picture: a broad band where the grass is broken up by darker pixels, more of them nearer the edge,
    # warm brown-green among them, until the brink is nearly all dark.
    if d < 11:
        t = (1 - d / 11) ** 1.2
        r = h(x, y, 300)
        if r < t * 0.85:
            return mix(G[0], hexc("#3d3a1f"), 0.5) * (0.85 + 0.15 * h(x, y, 301)) if r < t * 0.5 else G[1] * 0.85
        return c * (1 - 0.3 * t)
    return c


def edge_clumps(c, d, x, y):
    # Handled by the clump pass (scalloped grass over the brink); here only a soft shade near the edge.
    if d < 6:
        return c * (1 - 0.35 * (1 - d / 6))
    return c


def edge_mud(c, d, x, y):
    # A margin of wet earth between grass and water: dithered into the grass, darker towards the water.
    if d < 3:
        return mix(hexc("#3b2a1d"), hexc("#55402b"), d / 3)
    if d < 7:
        return hexc("#55402b") if dither(x, y, 1 - (d - 3) / 4) else c * 0.82
    if d < 10:
        return c * (1 - 0.18 * (1 - (d - 7) / 3))
    return c


def edge_blades(c, d, x, y):
    # Blades of grass reach out over the brink (drawn by the blade pass); two steps of dark under them.
    if d < 3:
        return G[0] * 0.8
    if d < 6:
        return G[1] * 0.85 if dither(x, y, 0.6) else c * 0.8
    return c


EDGES = [
    ("A-dithered-steps", edge_dither_steps, None),
    ("B-soft-gradient", edge_soft_gradient, None),
    ("C-speckled-band", edge_speckled, None),
    ("D-scalloped-clumps", edge_clumps, "clumps"),
    ("E-mud-margin", edge_mud, None),
    ("F-blades-over", edge_blades, "blades"),
]


# ------------------------------------------------------------------------------------------------- walls (water side)
# Each takes the depth below the brink (pixels), the pixel, and how far the wall is from its ends, and gives its colour.

WALL = 11  # how tall the far bank's wall is, in pixels


EARTH = ramp("#8f6842", "#76532f", "#5e4126", "#47301c", "#33221a")


def stepped(tones, t, x, y):
    # A fall through a few tones, each step dithered into the next, as pixel art shades: no smooth gradient to band.
    t = max(0.0, min(0.999, t)) * (len(tones) - 1)
    k = int(t)
    return tones[min(len(tones) - 1, k + (1 if dither(x, y, t - k) else 0))]


def wall_plain(depth, x, y):
    return stepped(EARTH, (depth / WALL) ** 1.1, x, y)


def wall_strata(depth, x, y):
    bands = [hexc("#93693f"), hexc("#7a5434"), hexc("#86603a"), hexc("#634329"), hexc("#4c331f"), hexc("#3a2717")]
    k = min(len(bands) - 1, int(depth / WALL * len(bands) + (noise(x, y, 5, 40) - 0.5) * 1.2))
    k = max(0, k)
    return bands[k]


def wall_roots(depth, x, y):
    c = wall_plain(depth, x, y)
    # roots: columns that hang from the brink, wandering a pixel, ending at different depths
    col = (x + int(noise(x, y, 4, 41) * 2)) // 1
    if h(col, 0, 42) < 0.12 and depth < WALL * (0.5 + h(col, 1, 43) * 0.6):
        return hexc("#2e1f14")
    if h(x, y, 44) < 0.03:
        return hexc("#a88a62")
    return c


def wall_stones(depth, x, y):
    c = wall_plain(depth, x, y)
    # small stones bedded in the earth: lit on top, shaded at their foot
    cx, cy = x // 6, int(depth) // 5
    sx, sy = cx * 6 + 1 + h(cx, cy, 45) * 3, cy * 5 + 1 + h(cx, cy, 46) * 2
    if h(cx, cy, 47) < 0.35:
        dx, dy = x - sx, depth - sy
        if dx * dx / 4 + dy * dy / 2 <= 1:
            return hexc("#a5a29a") if dy < -0.3 else hexc("#77756f") if dy < 0.6 else hexc("#4f4d48")
    return c


def wall_crumbly(depth, x, y):
    # A ledge: a lit lip of earth at the top, a dark undercut beneath it, crumbs down the face.
    if depth < 2:
        return hexc("#a07448")
    if depth < 4:
        return hexc("#2f2115")
    c = stepped(ramp("#7a5636", "#5e4128", "#47301c", "#3a2818"), (depth - 4) / (WALL - 4), x, y)
    if h(x, y, 48) < 0.08:
        return c * 1.25
    return c


def wall_deep(depth, x, y):
    # As the owner's picture: earth that falls nearly to black, warm highlights here and there, the water far below.
    t = min(1.0, depth / (WALL + 6))
    c = stepped(ramp("#5a4126", "#3f2d1b", "#2a1e13", "#1a130c", "#110d08"), t ** 0.8, x, y)
    if depth < 4 and h(x, y, 49) < 0.25:
        c = mix(c, hexc("#8a6a34"), 0.6)
    return c


WALLS = [
    ("1-plain-earth", wall_plain, WALL),
    ("2-layered-strata", wall_strata, WALL),
    ("3-hanging-roots", wall_roots, WALL),
    ("4-bedded-stones", wall_stones, WALL),
    ("5-crumbly-ledge", wall_crumbly, WALL),
    ("6-deep-dark", wall_deep, WALL + 6),
]


# ------------------------------------------------------------------------------------------------- the scene

def paint(edge, extra, wall, wall_high, field):
    water = field
    to_water = chamfer(water)            # from ground to the water
    to_ground = chamfer(~water)           # from the water to the ground
    up, down = above_run(water), below_run(water)
    west, east = side_run(water, 1), side_run(water, -1)
    img = np.zeros((PH, PW, 3))
    for y in range(PH):
        for x in range(PW):
            k = lv.tile(x // TS, y // TS)
            if water[y, x]:
                # the water's body, darker away from its banks; a few ripples of light
                deep = min(1.0, to_ground[y, x] / 20)
                c = mix(WATER["shallow"], WATER["deep"], deep)
                if x % 5 < 3 and h(x // 5, y, 51) < 0.012 and to_ground[y, x] > 6:
                    c = WATER["glint"]
                # under a far bank: the wall, then a pale wavering line, then its reflection
                if up[y, x] <= wall_high:
                    c = wall(up[y, x] - 1, x, y)
                elif up[y, x] <= wall_high + 1:
                    c = WATER["glint"] if (x + int(noise(x, 0, 3, 52) * 3)) % 5 < 3 else WATER["deep"] * 0.7
                elif up[y, x] <= wall_high + 5:
                    c = c * (0.6 + 0.08 * (up[y, x] - wall_high - 1))
                # the sides: the wall seen edge on, a few pixels
                elif west[y, x] <= 2 or east[y, x] <= 2:
                    c = wall(WALL * 0.5, x, y) * (0.8 if west[y, x] <= 2 else 1.0)
                # the near bank's lip: a dark line in the water under it
                if down[y, x] <= 2 and up[y, x] > wall_high:
                    c = c * 0.65
                img[y, x] = c
            elif k == "d":
                img[y, x] = lv.dirt_plain(D)(x, y)
            else:
                img[y, x] = edge(grass(x, y), to_water[y, x], x, y)
    # the path of earth, as look 1 drew it
    for y in range(PH):
        for x in range(PW):
            if lv.tile(x // TS, y // TS) == "d" and not water[y, x]:
                d = lv.dist_to(x, y, "g", 1)
                reach = 3 + int(h(x, y, 33) * 3)
                if d < reach - 1:
                    img[y, x] = grass(x, y)
                elif d < reach:
                    img[y, x] = G[0]
                elif d < reach + 1:
                    img[y, x] = D[0] * 0.8
    if extra == "clumps":
        clumps(img, water, to_water)
    if extra == "blades":
        blades(img, water)
    # what grows, as look 1 had it, a little sparser so the edge shows
    for th in things():
        lv.put(img, *th)
    return lv.light(img, 1.0, pools=0.18, ao=0.0, vignette=0.25)


def clumps(img, water, to_water):
    # Rounded clumps of grass along the brink, each reaching over the water a few pixels, lit on its upper left.
    for y in range(PH):
        for x in range(PW):
            if water[y, x] or not (1.0 <= to_water[y, x] <= 1.5) or h(x, y, 60) > 0.18:
                continue
            r = 3 + h(x, y, 61) * 2
            for dy in range(-5, 6):
                for dx in range(-5, 6):
                    d = math.hypot(dx, dy * 1.1)
                    px, py = x + dx, y + dy
                    if d > r or not (0 <= px < PW and 0 <= py < PH):
                        continue
                    lit = dx + dy < -r * 0.4
                    under = dy > r * 0.4
                    img[py, px] = G[3] if lit else G[0] * 0.85 if under else G[2]


def blades(img, water):
    # Blades of grass hanging over the brink: from each ground pixel at the edge, now and then, a blade two to five long.
    for y in range(1, PH):
        for x in range(PW):
            if water[y, x] or not water[min(PH - 1, y + 1), x] or h(x, y, 62) > 0.55:
                continue
            n = 2 + int(h(x, y, 63) * 4)
            for k in range(n):
                py = y + 1 + k
                if py < PH:
                    img[py, x] = G[3] if k == n - 1 else G[2] if k < n - 2 else G[1]
    for x in range(PW):
        for y in range(PH - 1):
            if water[y, x] and not water[y + 1, x] and h(x, y, 64) < 0.5:
                for k in range(1 + int(h(x, y, 65) * 3)):
                    if y - k >= 0:
                        img[y - k, x] = G[2] if k == 0 else G[3]


def things():
    Pk = ramp("#f2b9cc", "#ffe48a", "#c97a95")
    R = ramp("#3a6a2a", "#4f8a36", "#7fb04a", "#c79a4e")
    PadC = ramp("#4f9a3c", "#3c7a30")
    L = ramp("#2c5a2a", "#3d7530", "#4f8f36", "#68a83f", "#93c95a")
    S = ramp("#3f4442", "#5d605b", "#7b7d76", "#a3a39b", "#7ccbd6")
    return [
        (lv.pad(PadC), 10 * TS + 4, 4 * TS + 9), (lv.pad(PadC), 12 * TS + 2, 5 * TS + 6), (lv.lily(Pk), 10 * TS + 4, 4 * TS + 8),
        (lv.reeds(R, 2), 15 * TS + 9, 5 * TS + 4),
        (lv.stone(S), 17 * TS + 8, 6 * TS + 12), (lv.bush(L), 3 * TS + 8, 3 * TS + 13), (lv.bush(L, 6), 18 * TS + 6, 9 * TS + 13),
        (lv.flowers(ramp("#f4ecd2", "#f3c94e"), G), 4 * TS + 6, 8 * TS + 6),
        (lv.clump(G, 10, 3), 6 * TS + 4, 4 * TS + 2), (lv.clump(G, 9, 7), 16 * TS + 2, 3 * TS + 14),
    ]


def sheet(pictures, path):
    cols = 2
    rows = (len(pictures) + cols - 1) // cols
    w, hgt = pictures[0].size
    s = Image.new("RGB", (cols * w + (cols + 1) * 12, rows * hgt + (rows + 1) * 12), (28, 24, 34))
    for i, im in enumerate(pictures):
        s.paste(im, (12 + (i % cols) * (w + 12), 12 + (i // cols) * (hgt + 12)))
    s.save(path)


def main():
    folder = sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "pond")
    os.makedirs(folder, exist_ok=True)
    field = water_field()
    # Crop to the pond and its banks, at four times, so the edge can be seen.
    box = (4 * TS, 1 * TS, 19 * TS, 9 * TS)
    edges, walls = [], []
    for name, edge, extra in EDGES:
        img = paint(edge, extra, wall_plain, WALL, field)
        im = Image.fromarray(img.astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, "edge-" + name + ".png"))
        edges.append(im)
        print("look_pond: edge", name)
    for name, wall, high in WALLS:
        img = paint(edge_dither_steps, None, wall, high, field)
        im = Image.fromarray(img.astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, "wall-" + name + ".png"))
        walls.append(im)
        print("look_pond: wall", name)
    sheet(edges, os.path.join(folder, "edges.png"))
    sheet(walls, os.path.join(folder, "walls.png"))


if __name__ == "__main__":
    main()
