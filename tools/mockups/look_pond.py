# The pond's edge and wall, for the owner to choose (milestone 18, decision 0088). The meadow scene of look 1 (its plain
# grass with small flowers, its path of earth), and the pond painted six ways at its edge and six ways at its wall. A
# mock-up only: nothing here is the game's code.
#
#   python3 -I tools/mockups/look_pond.py [out folder]          (default build/mockups/pond)
#   python3 -I tools/mockups/look_pond.py boxy [out folder]     the pond on its tiles, as our walls are
#   python3 -I tools/mockups/look_pond.py clear [out folder]    its outline swayed, the water high and see-through
#   python3 -I tools/mockups/look_pond.py dark [out folder]     the first of those, its near bank dark, plants in it
#   python3 -I tools/mockups/look_pond.py pads [out folder]     the same, the edge lighter, small pads and a pink lily
#   python3 -I tools/mockups/look_pond.py floor [out folder]    pads' first, a floor of dirt and pebbles seen faintly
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


if __name__ == "__main__" and not (len(sys.argv) > 1 and sys.argv[1] in ("boxy", "clear", "dark", "pads", "floor")):
    main()


# ================================================================================================= boxy, as our walls
# The owner, 19 December 2026: keep the grass; the pond on our tiles, "same style, same boxy-ness" as our walls, "just
# down", with the same sides; and water clear enough to see its bottom. So the hole is the water's tiles, its outer
# corners rounded a little as rock's are, and its far bank is a wall's face turned down into it: stones of earth laid
# as our walls lay theirs, a lit line along the lip, a thin side along its west and east banks, the near bank's lip a
# dark line. The water shows its floor, clearest at its edges.

OCHRE = ramp("#24121c", "#432620", "#5c3a26", "#74492a", "#8c5e32", "#a87a44", "#c9a064")


def boxy_water():
    water = np.zeros((PH, PW), dtype=bool)
    for y in range(PH):
        for x in range(PW):
            tx, ty = x // TS, y // TS
            if lv.tile(tx, ty) != "w":
                continue
            lx, ly = x % TS, y % TS
            ok = True
            # round an outer corner of the hole by three pixels, as rock's outer corners are rounded
            for (cx, cy, ox, oy) in ((0, 0, -1, -1), (TS - 1, 0, 1, -1), (0, TS - 1, -1, 1), (TS - 1, TS - 1, 1, 1)):
                if lv.tile(tx + ox, ty) != "w" and lv.tile(tx, ty + oy) != "w":
                    dx, dy = abs(lx - cx), abs(ly - cy)
                    if dx < 3 and dy < 3 and (2 - dx) ** 2 + (2 - dy) ** 2 > 4:
                        ok = False
            water[y, x] = ok
    return water


def stones_face(depth, x, y, tones, mossy=False, rows=(0, 5, 10, 16)):
    # A pixel of a face laid in stones as our walls are: courses, each stone a few pixels wide on its own offset, a
    # dark joint round it, lit along its top, shaded at its foot; the face darker the deeper it goes.
    course = 0
    while course + 1 < len(rows) and depth >= rows[course + 1]:
        course += 1
    top, bottom = rows[course], (rows[course + 1] if course + 1 < len(rows) else rows[course] + 5)
    width = 7 + int(h(course, 0, 70) * 3)
    off = int(h(course, 1, 71) * width)
    cell = (x + off) // width
    w0 = cell * width - off
    # each stone's own width wobbles a pixel
    left = w0 + (1 if h(cell, course, 72) < 0.3 else 0)
    if depth == top or x == left:
        return tones[1]
    shade = 0 if depth == top + 1 else 2 if depth >= bottom - 1 else 1
    base = [tones[5], tones[4], tones[3]][shade]
    if depth > 10:
        base = [tones[4], tones[3], tones[2]][shade]
    if mossy and depth == top + 1 and h(x, course, 73) < 0.6:
        return G[2] if h(x, y, 74) < 0.5 else G[3]
    if h(x, y, 75) < 0.05:
        return tones[2]
    return base


def rock_face(depth, x, y, tones, mossy=False):
    # A face laid in stones as our walls' faces are: irregular stones of a few sides, each from a seed on a jittered
    # grid, a dark joint where two stones meet, lit along its upper left and shaded to its lower right; deeper, darker.
    best = second = 99.0
    sx = sy = 0.0
    gx, gy = x // 8, depth // 6
    for oy in (-1, 0, 1):
        for ox in (-1, 0, 1):
            cx, cy = gx + ox, gy + oy
            px = cx * 8 + 1 + h(cx, cy, 90) * 6
            py = cy * 6 + 1 + h(cx, cy, 91) * 4
            # distance squashed so stones lie wider than tall, as on our walls
            d = abs(x - px) * 0.8 + abs(depth - py) * 1.15
            if d < best:
                second, best, sx, sy = best, d, px, py
            elif d < second:
                second = d
    if second - best < 0.9 or depth == 0:
        return tones[1]
    lit = (x - sx) + (depth - sy) < -1.2
    dark = (x - sx) + (depth - sy) > 1.6
    k = 5 if lit else 3 if dark else 4
    if depth > 9:
        k -= 1
    if mossy and lit and depth < 6 and h(x, depth, 92) < 0.7:
        return G[3] if h(x, y, 93) < 0.5 else G[2]
    if h(x, y, 94) < 0.04:
        k -= 1
    return tones[k]


def strata_face(depth, x, y, tones):
    # Packed earth laid in long flat courses, each a few pixels high, its joints dark and broken here and there.
    rows = [0, 4, 8, 11, 14]
    for k, r in enumerate(rows):
        if depth == r and h(x // 5, k, 76) < 0.85:
            return tones[1]
    shade = min(len(rows) - 1, sum(1 for r in rows if depth > r))
    c = [tones[5], tones[4], tones[4], tones[3], tones[3]][shade - 1 if shade > 0 else 0]
    if h(x, y, 77) < 0.06:
        c = tones[2]
    return c


def bottom(x, y, kind):
    # The pond's floor: sand with pebbles, or sand with weed.
    sand = ramp("#c9b07c", "#b69c6a", "#9c8458")
    c = sand[0] if noise(x, y, 6, 80) > 0.5 else sand[1]
    if h(x, y, 81) < 0.04:
        c = sand[2]
    px, py = x // 7, y // 7
    sx, sy = px * 7 + 1 + h(px, py, 82) * 4, py * 7 + 1 + h(px, py, 83) * 4
    if h(px, py, 84) < 0.4 and (x - sx) ** 2 + (y - sy) ** 2 * 1.4 < 3:
        c = hexc("#8d8a80") if y < sy else hexc("#6a675f")
    if kind == "weed" and h(px, py, 85) < 0.25 and abs(x - sx) < 1 and 0 < sy - y < 5:
        c = hexc("#4f7a3a")
    return c


def boxy_paint(face_kind, face_high, clarity, floor, tones):
    water = boxy_water()
    to_ground = chamfer(~water)
    to_water = chamfer(water)
    up, down = above_run(water), below_run(water)
    west, east = side_run(water, 1), side_run(water, -1)
    tint, deep = hexc("#3aa0aa"), hexc("#1f6272")
    img = np.zeros((PH, PW, 3))
    for y in range(PH):
        for x in range(PW):
            k = lv.tile(x // TS, y // TS)
            if water[y, x]:
                u = up[y, x]
                if u <= face_high:
                    d = u - 1
                    img[y, x] = (strata_face(d, x, y, tones) if face_kind == "strata" else rock_face(d, x, y, tones, mossy=face_kind == "mossy")
                                 if face_kind in ("rock", "mossy") else stones_face(d, x, y, tones))
                    continue
                # the water: its floor seen through it, clearest at its edges and in its shallows
                depth = min(1.0, to_ground[y, x] / 22)
                see = clarity * (1 - depth * 0.75)
                # the floor seen through the water takes its colour: less red, a little more green and blue
                c = mix(mix(tint, deep, depth), bottom(x, y, floor) * np.array([0.62, 0.92, 0.98]), see * 0.7)
                # the far bank's shade on the water under it, and its dark joint where wall meets water
                if u <= face_high + 1:
                    c = OCHRE[0] * 0.9
                elif u <= face_high + 4:
                    c = c * (0.62 + 0.1 * (u - face_high - 2))
                # light across the surface: a few bright ripples, broken
                if (x + y // 2) % 9 < 3 and h(x // 9, y, 86) < 0.02 and to_ground[y, x] > 5:
                    c = hexc("#cfeef0")
                # the sides, as a wall's: seen edge on, three pixels, its lip lit
                if west[y, x] <= 3 and u > face_high:
                    c = tones[1] if west[y, x] == 3 else tones[3] if west[y, x] == 1 else tones[2]
                elif east[y, x] <= 3 and u > face_high:
                    c = tones[1] if east[y, x] == 3 else tones[4] if east[y, x] == 1 else tones[3]
                # the near bank: its lip a dark line on the water, as a wall's foot
                if down[y, x] == 1:
                    c = tones[1]
                elif down[y, x] == 2:
                    c = c * 0.75
                img[y, x] = c
            elif k == "d":
                img[y, x] = lv.dirt_plain(D)(x, y)
            else:
                c = grass(x, y)
                dw = to_water[y, x]
                # the lip: a lit line along the brink of a far bank, as the line along a wall's top
                if dw <= 1.0 and y + 1 < PH and water[y + 1, x]:
                    c = mix(c, hexc("#d8c08a"), 0.55)
                elif dw < 5:
                    c = edge_dither_steps(c, dw + 1, x, y)
                img[y, x] = c
    for y in range(PH):
        for x in range(PW):
            if lv.tile(x // TS, y // TS) == "d":
                d = lv.dist_to(x, y, "g", 1)
                reach = 3 + int(h(x, y, 33) * 3)
                if d < reach - 1:
                    img[y, x] = grass(x, y)
                elif d < reach:
                    img[y, x] = G[0]
                elif d < reach + 1:
                    img[y, x] = D[0] * 0.8
    for th in things():
        lv.put(img, *th)
    return lv.light(img, 1.0, pools=0.18, ao=0.0, vignette=0.25)


BOXY = [
    ("1-earth-stones-clear", "rock", 12, 0.95, "pebbles"),
    ("2-tall-earth-stones-deep", "rock", 16, 0.7, "pebbles"),
    ("3-packed-earth-courses", "strata", 13, 0.95, "pebbles"),
    ("4-mossy-stones-weed", "mossy", 12, 0.9, "weed"),
]


def boxy_main(folder):
    os.makedirs(folder, exist_ok=True)
    box = (4 * TS, 1 * TS, 19 * TS, 9 * TS)
    pictures = []
    for name, kind, high, clarity, floor in BOXY:
        img = boxy_paint(kind, high, clarity, floor, OCHRE)
        im = Image.fromarray(img.astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, "boxy-" + name + ".png"))
        pictures.append(im)
        print("look_pond: boxy", name)
    sheet(pictures, os.path.join(folder, "boxy.png"))


if __name__ == "__main__" and len(sys.argv) > 1 and sys.argv[1] == "boxy":
    boxy_main(sys.argv[2] if len(sys.argv) > 2 else os.path.join("build", "mockups", "pond"))


# ================================================================================================= translucent, natural
# The owner, 19 December 2026, after two more pictures: not square and unnatural; the pond's outline wavers as our walls'
# do; the water higher and see-through, so the wall goes on down under it and fades into the deep; better sides; more
# natural variation. So: the outline is the tiles' with a sway of a pixel or two and bumps along it (rock's way, not a
# blur); the far bank shows a short face of cobbles above a pale broken water line, then the same cobbles under the water,
# fading; the sides likewise; the water deep and clear, with ripple lines, glints, a sunk rock or two.

COBBLE = ramp("#2a1a14", "#4a2e20", "#6b442c", "#8a5a36", "#a8744a", "#c69466")


def swayed_water():
    water = np.zeros((PH, PW), dtype=bool)
    for y in range(PH):
        for x in range(PW):
            tx, ty = x // TS, y // TS
            near_water = lv.tile(tx, ty) == "w"
            # how far into its own tile from the nearest tile of the other kind, in pixels
            other = "g" if near_water else "w"
            d = lv.dist_to(x, y, other, 1)
            if d > 6:
                water[y, x] = near_water
                continue
            # the sway: a slow wander of up to two pixels, and bumps a pixel high every few pixels, by the place along
            sway = (noise(x, y, 11, 120) - 0.5) * 4 + (1 if h(x // 3, y // 3, 121) < 0.3 else 0)
            water[y, x] = (d > sway) if near_water else (d < -sway)
    return water


def cobble(x, y, depth):
    # Rounded cobbles as a wall's face: each from a seed on a jittered grid, round, a dark joint round it, lit on its top.
    best = second = 99.0
    sx = sy = 0.0
    gx, gy = x // 6, depth // 5
    for oy in (-1, 0, 1):
        for ox in (-1, 0, 1):
            cx, cy = gx + ox, gy + oy
            px = cx * 6 + 1 + h(cx, cy, 122) * 4
            py = cy * 5 + 1 + h(cx, cy, 123) * 3
            d = math.hypot((x - px) * 0.9, (depth - py) * 1.1)
            if d < best:
                second, best, sx, sy = best, d, px, py
            elif d < second:
                second = d
    if second - best < 0.85:
        return COBBLE[1]
    if depth - sy < -1.0:
        return COBBLE[5] if (x - sx) < 0.5 else COBBLE[4]
    if depth - sy > 1.2:
        return COBBLE[2]
    return COBBLE[3]


PebR = ramp("#4a4038", "#6e6253", "#958671", "#b9ab92")


def floor_under(x, y):
    # The pond's floor: our own dirt, and pebbles on it, each a little oval lit on its top left, a dark seam below.
    c = lv.dirt_plain(D)(x, y)
    for oy in (-1, 0, 1):
        for ox in (-1, 0, 1):
            cx, cy = x // 7 + ox, y // 7 + oy
            if h(cx, cy, 160) > 0.22:
                continue
            px, py = cx * 7 + 1 + h(cx, cy, 161) * 5, cy * 7 + 1 + h(cx, cy, 162) * 5
            rx, ry = 1.2 + h(cx, cy, 163) * 1.4, 0.9 + h(cx, cy, 164) * 0.9
            q = ((x - px) / rx) ** 2 + ((y - py) / ry) ** 2
            if q <= 1:
                lit = (x - px) + (y - py) < -0.5
                low = (y - py) > ry * 0.4
                return PebR[3] if lit else PebR[1] if low else PebR[2]
            if q <= 2.2 and y > py:
                c = D[0]
    return c


SEE_FLOOR = 0.0


def translucent_paint(above, under, water_cols, shafts, edge="pale", plants=None):
    water = swayed_water()
    to_ground = chamfer(~water)
    to_water = chamfer(water)
    up, down = above_run(water), below_run(water)
    west, east = side_run(water, 1), side_run(water, -1)
    shallow, deep = water_cols
    img = np.zeros((PH, PW, 3))
    for y in range(PH):
        for x in range(PW):
            if water[y, x]:
                u, wd, ed = up[y, x], west[y, x], east[y, x]
                body_depth = min(1.0, to_ground[y, x] / 24)
                c = mix(shallow, deep, body_depth ** 0.8)
                if SEE_FLOOR:
                    # the floor seen through: its light and dark carried into the water's own blue, and a little of its
                    # warmth, so the water stays blue and the dirt and pebbles show in it
                    fl = floor_under(x, y)
                    k = SEE_FLOOR * (1 - 0.5 * body_depth)
                    c = c * (1 + k * 1.6 * (fl.mean() / 118.0 - 1))
                    c = mix(c, fl * np.array([0.6, 0.8, 1.0]), k * 0.25)
                # under the water the banks go on down, seen through it and fading into the deep
                if u <= above:
                    img[y, x] = cobble(x, y, u - 1)
                    continue
                if u == above + 1:
                    # the water line: pale, broken
                    c = hexc("#d7eef2") if h(x // 2, y, 124) < 0.7 else hexc("#7fb7d0")
                    img[y, x] = c
                    continue
                sub = u - above - 1
                if sub < under:
                    t = (sub / under) ** 0.7
                    c = mix(mix(cobble(x, y, u - 1), shallow, 0.3), c, 0.1 + 0.9 * t)
                for side in (wd, ed):
                    if side <= 8:
                        t = (side / 8) ** 0.8
                        rock = mix(cobble(y, x, side + 20), shallow, 0.3)
                        if side == 1 and (edge == "pale" or edge in ("dark", "shadow") and down[y, x] > 4):
                            rock = hexc("#a8d4e0") if h(x, y // 2, 127) < 0.7 else rock
                        c = mix(rock, c, 0.15 + 0.85 * t)
                if edge == "pale":
                    if down[y, x] <= 1:
                        c = hexc("#c5e3ea")
                    elif down[y, x] <= 3:
                        c = c * 0.8
                else:
                    near = down[y, x] <= 1
                    if edge in ("sides", "overhang"):
                        near = near or wd <= 1 or ed <= 1
                    if near:
                        c = DARK_EDGE[0]
                    elif down[y, x] <= 3 or (edge != "dark" and edge != "shadow" and min(wd, ed) <= 2):
                        c = c * (0.62 if edge == "shadow" else 0.8)
                    elif edge == "shadow" and down[y, x] <= 5:
                        c = c * 0.8
                # a ripple: thin wavering lines of light
                rx = x + int(math.sin(y * 0.7 + x * 0.05) * 2)
                if h(rx // 7, y // 3, 125) < 0.06 and (y % 3 == 0) and to_ground[y, x] > 4:
                    c = mix(c, hexc("#9ccbe6"), 0.6)
                if h(x, y, 126) < 0.0012:
                    c = hexc("#e6f6ff")
                # light falling through in a broad slanting shaft
                if shafts:
                    band = (x - y * 0.5) % 90
                    if band < 26:
                        c = c * (1 + 0.12 * math.sin(math.pi * band / 26))
                img[y, x] = c
            elif lv.tile(x // TS, y // TS) == "d":
                img[y, x] = lv.dirt_plain(D)(x, y)
            else:
                c = grass(x, y)
                dw = to_water[y, x]
                if dw <= 1.0 and y + 1 < PH and water[y + 1, x]:
                    c = mix(c, hexc("#e3d3a0"), 0.5)
                elif dw < 5:
                    c = edge_dither_steps(c, dw + 1, x, y)
                img[y, x] = c
    for y in range(PH):
        for x in range(PW):
            if lv.tile(x // TS, y // TS) == "d":
                d = lv.dist_to(x, y, "g", 1)
                reach = 3 + int(h(x, y, 33) * 3)
                if d < reach - 1:
                    img[y, x] = grass(x, y)
                elif d < reach:
                    img[y, x] = G[0]
                elif d < reach + 1:
                    img[y, x] = D[0] * 0.8
    # a sunk rock or two, dim under the water
    for (rx, ry) in ((10 * TS + 2, 5 * TS + 4), (13 * TS + 6, 3 * TS + 12)):
        for dy in range(-3, 4):
            for dx in range(-3, 4):
                if dx * dx / 9 + dy * dy / 6 <= 1 and water[ry + dy, rx + dx]:
                    img[ry + dy, rx + dx] = mix(img[ry + dy, rx + dx], COBBLE[3] if dy < 0 else COBBLE[2], 0.45)
    if plants is None:
        for th in things():
            lv.put(img, *th)
    else:
        for th in things()[4:]:
            lv.put(img, *th)
        if edge == "overhang":
            overhang(img, water)
        for kind, px, py in plants:
            lv.put(img, PLANTS[kind](px, py), px, py)
    return lv.light(img, 1.0, pools=0.18, ao=0.0, vignette=0.25)


# The near bank, the owner's word: not a pale line but something dark, a very dark green.
DARK_EDGE = ramp("#1c3a24", "#25482c")


def overhang(img, water):
    # Grass over the brink: little runs of blades, dark, lapping a pixel or three onto the water at the near bank and sides.
    for y in range(1, PH - 1):
        for x in range(1, PW - 1):
            if not water[y, x] or water[y - 1, x] and water[y, x - 1] and water[y, x + 1]:
                continue
            if h(x // 2, y, 140) < 0.45:
                continue
            for k in range(1 + int(h(x, y, 141) * 3)):
                yy = y + k if not water[y - 1, x] else y
                xx = x if not water[y - 1, x] else x + (k if not water[y, x - 1] else -k)
                if 0 <= yy < PH and 0 <= xx < PW and water[yy, xx]:
                    img[yy, xx] = DARK_EDGE[1] if k == 0 else G[0]


PadR = ramp("#1e4a26", "#2f6a32", "#45893c", "#64a84a", "#8cc865")


def big_pad(px, py, notch=0):
    # A lily pad: round, a notch cut to its middle, lit on its top left, a dark rim on its lower right where it meets the water.
    s = {}
    r = 4 + (px * 7 + py) % 2
    for y in range(-r, r + 1):
        for x in range(-r - 1, r + 2):
            q = x * x / (r + 0.6) ** 2 + y * y / (r * 0.75 + 0.5) ** 2
            if q > 1:
                continue
            a = math.atan2(y, x) - notch
            a = (a + math.pi) % (2 * math.pi) - math.pi
            if abs(a) < 0.32 and q > 0.05:
                continue
            if q > 0.7 and x + y > 0:
                c = PadR[0]
            elif x + y < -r * 0.6:
                c = PadR[3] if q < 0.75 else PadR[4]
            else:
                c = PadR[2]
            if (x == 0 or y == 0) and 0.15 < q < 0.7 and abs(math.atan2(y, x) - notch) > 0.5:
                c = c if c is PadR[0] else PadR[1]
            s[(x, y)] = c
    return s


def pad_flower(px, py):
    # A water lily on its pad: white and pink petals round a yellow heart.
    s = big_pad(px, py, notch=0.9)
    P = ramp("#f7eef0", "#f2b6c8", "#d887a4", "#f5d35a")
    for (x, y), c in (((0, -2), 0), ((-2, 0), 0), ((2, 0), 0), ((-1, -1), 1), ((1, -1), 1), ((-1, 1), 2), ((1, 1), 2),
                      ((0, 1), 2), ((0, -1), 1), ((-1, 0), 1), ((1, 0), 1)):
        s[(x, y - 1)] = P[c]
    s[(0, -1)] = P[3]
    s[(0, -4)] = P[0]
    return s


def duckweed(px, py):
    # A raft of tiny leaves: pale green specks, a few doubled, scattered round a middle.
    s = {}
    D = ramp("#3f7d3a", "#6fae4e", "#a2d46a")
    for k in range(46):
        a = h(px + k, py, 150) * 2 * math.pi
        d = h(px, py + k, 151) ** 0.8 * 5
        x, y = int(round(math.cos(a) * d * 1.3)), int(round(math.sin(a) * d * 0.8))
        s[(x, y)] = D[1] if k % 3 else D[2]
        if k % 4 == 0:
            s[(x + 1, y)] = D[0]
    return s


def cattails(px, py):
    # Reeds standing in the shallows: thin stems, two with brown heads, a dark foot in the water.
    s = {}
    R = ramp("#2c5a2a", "#4a8a3a", "#7cb850", "#5a3a22", "#8a5a32")
    for b in range(4):
        bx = -3 + b * 2 + (1 if h(px, b, 152) < 0.3 else 0)
        top = 8 + int(h(py, b, 153) * 6)
        for k in range(top):
            lean = 1 if (b == 3 and k > top - 4) else -1 if (b == 0 and k > top - 4) else 0
            s[(bx + lean, -k)] = R[1] if k < top // 2 else R[2]
        if b in (1, 2):
            for k in range(3):
                s[(bx, -top - k)] = R[3] if k else R[4]
                s[(bx + 1, -top - k)] = R[3]
    for x in range(-4, 5):
        s[(x, 1)] = DARK_EDGE[1]
    return s


SmallR = ramp("#245a26", "#3a8a34", "#55b043", "#86d65e")
BudR = ramp("#f6d94c", "#e8962c", "#fff0a0")


def small_pad(x0, y0, s, bud=False, flip=False):
    # A small round pad, after the owner's reference: bright, lit on its top left, dark on its lower right, a nick cut in.
    for y in range(-2, 3):
        for x in range(-3, 4):
            if x * x / 10 + y * y / 5.5 > 1:
                continue
            if (x == (-1 if flip else 1)) and y == -2:
                continue
            c = SmallR[2]
            if x + y >= 2 or y == 2:
                c = SmallR[0] if y == 2 or x == 3 else SmallR[1]
            elif x + y <= -2:
                c = SmallR[3]
            s[(x0 + x, y0 + y)] = c
    if bud:
        for (x, y) in ((0, -1), (-1, 0), (1, 0), (0, 1)):
            s[(x0 + x, y0 + y - 1)] = BudR[0]
        s[(x0, y0 - 1)] = BudR[1]
        s[(x0 - 1, y0 - 2)] = BudR[2]


def pad_cluster(px, py):
    # Two or three small pads together, one budding yellow, as they float in the reference.
    s = {}
    n = 2 + (px + py) % 2
    spots = ((0, 0), (5, 3), (-2, 6))
    for k in range(n):
        dx, dy = spots[k]
        small_pad(dx, dy, s, bud=(k == (px // 3) % n), flip=k % 2 == 1)
    return s


def pink_lily(px, py):
    # The larger one: a broad pad and a pink water lily open on it, petals pale at their tips, deep at their roots.
    s = big_pad(px, py, notch=0.9)
    P = ramp("#fde8ef", "#f7b3c9", "#e27fa3", "#c2577f", "#f7d65a", "#e89a33")
    petals = {(0, -4): 0, (-1, -4): 1, (1, -4): 1, (-3, -2): 0, (-4, -1): 1, (3, -2): 0, (4, -1): 1,
              (-2, 1): 2, (-3, 1): 1, (2, 1): 2, (3, 1): 1, (0, 2): 2, (-1, 2): 3, (1, 2): 3,
              (-1, -3): 1, (0, -3): 1, (1, -3): 1, (-2, -2): 1, (-1, -2): 2, (1, -2): 2, (2, -2): 1,
              (-3, -1): 1, (-2, -1): 2, (2, -1): 2, (3, -1): 2, (-2, 0): 2, (-1, 0): 2, (1, 0): 3, (2, 0): 3,
              (-1, 1): 3, (0, 1): 3, (1, 1): 3, (0, -2): 1}
    for (x, y), c in petals.items():
        s[(x, y - 1)] = P[c]
    for (x, y) in ((0, -1), (-1, -1), (0, -2)):
        s[(x, y)] = P[4]
    s[(0, -1)] = P[5]
    return s


LILY = [
    "......W......",
    "...W..L..L...",
    "..WL.LML.MD..",
    ".WLLLMMMDMDD.",
    "...LMMYYOMD..",
    "WLLMMYYOODDDX",
    "...LMMOOODD..",
    ".LMMDMDDDXDX.",
    "..MD.DXD.XX..",
    "...D..X..X...",
]
LILY_TONES = {"W": "#fff4f7", "L": "#fbc3d4", "M": "#ef8fb0", "D": "#cf5f8a", "X": "#a3416c", "Y": "#ffe36a",
              "O": "#e9982c"}


def pink_lily_big(px, py):
    # The pink water lily, larger: a broad pad, then pointed petals drawn by hand, pale at their tips on the upper left and
    # deep toward the lower right, round a yellow heart.
    s = {}
    for y in range(-5, 6):
        for x in range(-8, 9):
            q = x * x / 64 + y * y / 26
            if q > 1:
                continue
            if y < 0 and 2 <= x <= 3 + (-y) // 2:
                continue
            c = PadR[2]
            if q > 0.7 and x + 2 * y > 2:
                c = PadR[0]
            elif q > 0.55 and x + 2 * y < -6:
                c = PadR[4]
            elif q > 0.4 and x + 2 * y < -3:
                c = PadR[3]
            elif (x * 3 + y * 7) % 11 == 0 and q > 0.2:
                c = PadR[1]
            s[(x, y)] = c
    for row, line in enumerate(LILY):
        for col, ch in enumerate(line):
            if ch != ".":
                s[(col - 6, row - 7)] = hexc(LILY_TONES[ch])
    return s


PLANTS = {"pad": lambda px, py: big_pad(px, py, notch=(px % 5) * 1.2), "lily": pad_flower, "weed": duckweed,
          "reeds": cattails, "pads": pad_cluster, "pink": pink_lily, "pink2": pink_lily_big}

_REF = [("pads", 9 * TS + 4, 2 * TS + 12), ("pads", 6 * TS + 7, 4 * TS + 6), ("pads", 9 * TS + 10, 7 * TS + 4),
        ("pads", 14 * TS + 6, 4 * TS + 4), ("pink", 12 * TS + 6, 3 * TS + 14)]
POND_PLANTS_2 = {
    "a": _REF,
    "b": _REF + [("pink", 8 * TS + 4, 6 * TS + 2)],
    "c": _REF + [("reeds", 7 * TS + 5, 6 * TS + 13)],
    "d": _REF + [("pink", 8 * TS + 4, 6 * TS + 2), ("reeds", 14 * TS + 9, 5 * TS + 13)],
}

POND_PLANTS = {
    "a": [("pad", 11 * TS + 2, 4 * TS + 6), ("lily", 13 * TS + 9, 5 * TS + 10), ("pad", 14 * TS + 6, 5 * TS + 3),
          ("lily", 7 * TS + 12, 5 * TS + 13), ("pad", 8 * TS + 9, 6 * TS + 4)],
    "b": [("pad", 11 * TS + 2, 4 * TS + 6), ("lily", 13 * TS + 9, 5 * TS + 10), ("weed", 9 * TS + 4, 5 * TS + 6),
          ("weed", 9 * TS + 9, 3 * TS + 11), ("pad", 8 * TS + 9, 6 * TS + 6)],
    "c": [("pad", 11 * TS + 2, 4 * TS + 6), ("lily", 13 * TS + 9, 5 * TS + 10), ("pad", 14 * TS + 6, 5 * TS + 3),
          ("reeds", 7 * TS + 5, 6 * TS + 13), ("reeds", 14 * TS + 9, 5 * TS + 13)],
    "d": [("pad", 11 * TS + 2, 4 * TS + 6), ("lily", 13 * TS + 9, 5 * TS + 10), ("weed", 9 * TS + 4, 5 * TS + 8),
          ("lily", 8 * TS + 9, 6 * TS + 4), ("reeds", 14 * TS + 9, 5 * TS + 13), ("weed", 14 * TS + 12, 4 * TS + 2)],
}

DARK = [
    ("1-dark-edge-pads-lilies", "dark", "a"),
    ("2-dark-shadow-duckweed", "shadow", "b"),
    ("3-dark-all-round-reeds", "sides", "c"),
    ("4-grass-over-the-brink-all-plants", "overhang", "d"),
]


def dark_main(folder):
    os.makedirs(folder, exist_ok=True)
    box = (4 * TS, 1 * TS, 19 * TS, 9 * TS)
    pictures = []
    name0, above, under, cols, shafts = TRANSLUCENT[0]
    for name, edge, plants in DARK:
        img = translucent_paint(above, under, cols, shafts, edge, (POND_PLANTS_2 if SECOND else POND_PLANTS)[plants])
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, ("pads-" if SECOND else "dark-") + name + ".png"))
        pictures.append(im)
        print("look_pond: dark", name)
    sheet(pictures, os.path.join(folder, "pads.png" if SECOND else "dark.png"))


SECOND = False
DARK_2 = [
    ("1-edge-small-pads-one-pink", "dark", "a"),
    ("2-edge-shade-two-pink", "shadow", "b"),
    ("3-edge-all-round-reeds", "sides", "c"),
    ("4-grass-over-two-pink-reeds", "overhang", "d"),
]


TRANSLUCENT = [
    ("1-blue-deep", 5, 16, (hexc("#3a76b8"), hexc("#16305e")), True),
    ("2-teal-clear", 5, 18, (hexc("#3e9fae"), hexc("#1b5368")), True),
    ("3-high-water-short-face", 3, 14, (hexc("#3a80b0"), hexc("#183c66")), False),
]


def translucent_main(folder):
    os.makedirs(folder, exist_ok=True)
    box = (4 * TS, 1 * TS, 19 * TS, 9 * TS)
    pictures = []
    for name, above, under, cols, shafts in TRANSLUCENT:
        img = translucent_paint(above, under, cols, shafts)
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, "clear-" + name + ".png"))
        pictures.append(im)
        print("look_pond: clear", name)
    sheet(pictures, os.path.join(folder, "clear.png"))


FLOORS = [("1-faint-floor", 0.32), ("2-clearer-floor", 0.48)]


def floor_main(folder):
    global SEE_FLOOR
    os.makedirs(folder, exist_ok=True)
    box = (4 * TS, 1 * TS, 19 * TS, 9 * TS)
    plants = [("pink2" if k == "pink" else k, x, y) for k, x, y in _REF]
    pictures = []
    name0, above, under, cols, shafts = TRANSLUCENT[0]
    for name, see in FLOORS:
        SEE_FLOOR = see
        img = translucent_paint(above, under, cols, shafts, "dark", plants)
        im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB").crop(box)
        im = im.resize((im.width * 4, im.height * 4), Image.NEAREST)
        im.save(os.path.join(folder, "floor-" + name + ".png"))
        pictures.append(im)
        print("look_pond: floor", name)
    sheet(pictures, os.path.join(folder, "floor.png"))
    # the lily alone, large, to judge its drawing
    lily = pink_lily_big(0, 0)
    tile = Image.new("RGB", (24, 22), tuple(int(v) for v in hexc("#1d3f73")))
    for (x, y), c in lily.items():
        if 0 <= x + 12 < 24 and 0 <= y + 11 < 22:
            tile.putpixel((x + 12, y + 11), tuple(int(v) for v in c))
    tile.resize((24 * 12, 22 * 12), Image.NEAREST).save(os.path.join(folder, "floor-lily-close.png"))


if __name__ == "__main__" and len(sys.argv) > 1 and sys.argv[1] == "floor":
    floor_main(sys.argv[2] if len(sys.argv) > 2 else os.path.join("build", "mockups", "pond"))

if __name__ == "__main__" and len(sys.argv) > 1 and sys.argv[1] == "pads":
    SECOND = True
    DARK[:] = DARK_2
    dark_main(sys.argv[2] if len(sys.argv) > 2 else os.path.join("build", "mockups", "pond"))

if __name__ == "__main__" and len(sys.argv) > 1 and sys.argv[1] == "dark":
    dark_main(sys.argv[2] if len(sys.argv) > 2 else os.path.join("build", "mockups", "pond"))

if __name__ == "__main__" and len(sys.argv) > 1 and sys.argv[1] == "clear":
    translucent_main(sys.argv[2] if len(sys.argv) > 2 else os.path.join("build", "mockups", "pond"))
