# Mock-ups of the meadow's smaller things, for the owner to choose from (19 December 2026, after the trees: "Now let's work
# on smaller foliage! Rocks, flowers, trunks! 10 versions for me to evaluate!"). Looks only (docs/art/process.md, "Looks
# first"): nothing here is in the game until the owner picks.
#
# They are drawn to sit beside the owner's trees (docs/art/licensed/01-trees.png, the broadleaf stands in every sheet for
# scale): the same few tones a material, light from the upper left, the darkest tone only along a thing's foot and never
# black, texture in little clusters rather than smooth shading or dither, and leaves in the trees' own greens.
#
#   rocks     ten stones and boulders: faceted, a lit top, a shaded side, cracks, moss, a tuft at the foot
#   flowers   ten clumps: a tuft of leaves in the trees' greens and flowers of a kind on it
#   trunks    five stumps and five fallen logs: rings on a cut, bark streaked, roots, moss, a fungus
#
#   python3 -I tools/mockups/look_foliage.py [out folder]

import importlib.util
import math
import os
import sys

import numpy as np
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lic = load_module("look_trees_licensed")
lv = lic.lv
h, hexc = lv.h, lv.hexc


def ramp(*hexes):
    return [hexc(x) for x in hexes]


LEAF = ramp("#032c18", "#073d23", "#0d5b2a", "#1a7e3b", "#249c4c")
LEAF_LIGHT = ramp("#073d23", "#0d5b2a", "#1a7e3b", "#249c4c", "#3fb35a")
STONE = ramp("#262a33", "#3d424d", "#585e6a", "#767c88", "#979ca6", "#b8bcc3")
STONE_WARM = ramp("#2e2824", "#4a4038", "#655a4e", "#837665", "#a2947f", "#c0b39c")
STONE_MOSSY = ramp("#1f2a2a", "#34403f", "#4e5a57", "#6a7670", "#89958c", "#a8b2a6")
OAK = ramp("#2e180e", "#4a2616", "#61341e", "#785129", "#855a2f", "#96693d")
WOOD = ramp("#5e3a1c", "#7d5128", "#9c6c36", "#b98a4c", "#d2a866", "#e6c88c")  # cut wood, dark ring to light
BIRCH = ramp("#1b2033", "#434965", "#6d758d", "#8b93af", "#b3b9d1", "#cdd2e6")
GROUND = ramp("#2f6a2a", "#3e7f2e", "#4d9433", "#62a73a", "#86c450")
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]
L = np.array([-0.55, -0.6, 0.58])
L = L / np.linalg.norm(L)


class Canvas:
    def __init__(self, w, hgt):
        self.w, self.h = w, hgt
        self.rgb = np.zeros((hgt, w, 3))
        self.on = np.zeros((hgt, w), dtype=bool)

    def put(self, x, y, c):
        x, y = int(round(x)), int(round(y))
        if 0 <= x < self.w and 0 <= y < self.h:
            self.rgb[y, x] = c
            self.on[y, x] = True

    def get(self, x, y):
        return self.on[y, x] if 0 <= x < self.w and 0 <= y < self.h else False


def clamp(i, n):
    return max(0, min(n - 1, i))


# ------------------------------------------------------------------------------------------------------------ leaves

def leaf_tuft(cv, cx, cy, w, hgt, seed, leaves=LEAF, tips=True):
    """A low tuft of leaves in the trees' manner: a few toothed sprays, lit on their upper left, dark at the foot."""
    sprays = []
    n = max(2, int(w * hgt / 22))
    for k in range(n):
        sx = cx + (h(seed, k, 1) - 0.5) * w * 0.75
        sy = cy + (h(seed, k, 2) - 0.5) * hgt * 0.6
        sprays.append((sy, sx, 2.2 + h(seed, k, 3) * 1.6))
    sprays.sort()
    T = len(leaves)
    mask = np.zeros((cv.h, cv.w), dtype=bool)
    for sy, sx, r in sprays:
        for dy in range(-4, 5):
            for dx in range(-5, 6):
                x, y = int(round(sx)) + dx, int(round(sy)) + dy
                if not (0 <= x < cv.w and 0 <= y < cv.h):
                    continue
                ex, ey = dx / r, dy / (r * 0.8)
                ang = math.atan2(ey, ex)
                along = (ang + math.pi) * r * 0.55
                teeth = 0.35 * (1 - abs(along - math.floor(along) - 0.5) * 2) if tips else 0
                if ex * ex + ey * ey > (0.85 + teeth) ** 2:
                    continue
                s = ex + ey
                gy = (y - cy) / max(1, hgt / 2)
                k = 3 if gy < -0.2 else 2 if gy < 0.4 else 1
                tone = k + 1 if s < -0.6 else k - 1 if (ey > 0.45 or s > 0.9) else k
                cv.put(x, y, leaves[clamp(tone, T)])
                mask[y, x] = True
    # its foot: the darkest, a row of leaf tips
    for x in range(cv.w):
        col = [y for y in range(cv.h) if mask[y, x]]
        if col:
            y = max(col)
            cv.put(x, y, leaves[0])
    return mask


def grass_tuft(cv, x0, y0, seed, leaves=LEAF_LIGHT, blades=5, tall=5):
    """A few blades of grass at a foot, each a pixel wide, lit at its tip."""
    for b in range(blades):
        x = x0 + b - blades // 2 + (1 if h(seed, b, 5) < 0.3 else 0)
        t = 2 + int(h(seed, b, 6) * tall)
        lean = (b - blades // 2) * 0.35
        for k in range(t):
            cv.put(x + lean * k / t * 2, y0 - k, leaves[1] if k < t // 2 else leaves[2] if k < t - 1 else leaves[3])


# ------------------------------------------------------------------------------------------------------------ rocks

def rock(cv, cx, cy, rx, ry, stone, seed, facets=3, moss=0.0, cracks=1, height=1.0, flat=False):
    """A stone seen from above and to the south, as our walls are: a top, lit from the upper left in a few facets, its
    rim catching the light; under it a face, lighter on the left and darker to the right and down, a few cracks across;
    the foot the darkest. Its outline wanders by a few points round it, never a circle."""
    T = len(stone)
    rise = max(2, int(round(ry * 0.75 * height)))  # how tall the face is
    nv = 8
    verts = [(k / nv * 2 * math.pi + (h(seed, k, 10) - 0.5) * 0.5, 0.8 + 0.32 * h(seed, k, 11)) for k in range(nv)]

    def radius_at(a):
        a %= 2 * math.pi
        pts = sorted((va % (2 * math.pi), vr) for va, vr in verts)
        pts = pts + [(pts[0][0] + 2 * math.pi, pts[0][1])]
        for (a0, r0), (a1, r1) in zip(pts, pts[1:]):
            if a0 <= a <= a1 or a0 <= a + 2 * math.pi <= a1:
                aa = a if a0 <= a <= a1 else a + 2 * math.pi
                t = (aa - a0) / max(1e-6, a1 - a0)
                t = t * t * (3 - 2 * t)
                return r0 + (r1 - r0) * t
        return 1.0

    def in_top(x, y):
        # the top: the outline at the height of the face
        dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - (cy - rise)) / (ry * 0.8)
        return math.hypot(dx, dy) <= radius_at(math.atan2(dy, dx))

    def in_foot(x, y):
        dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / (ry * 0.8)
        return math.hypot(dx, dy) <= radius_at(math.atan2(dy, dx)) * 1.02

    top = np.zeros((cv.h, cv.w), dtype=bool)
    body = np.zeros((cv.h, cv.w), dtype=bool)
    for y in range(cv.h):
        for x in range(cv.w):
            top[y, x] = in_top(x, y)
            body[y, x] = top[y, x] or in_foot(x, y) or any(in_foot(x, y + k) and in_top(x, y + k - rise) for k in range(0, rise + 1))
    # fill the face: every column from the top's lowest pixel down to the foot's
    for x in range(cv.w):
        col_top = [y for y in range(cv.h) if top[y, x]]
        col_foot = [y for y in range(cv.h) if in_foot(x, y)]
        if col_top and col_foot:
            for y in range(max(col_top), max(col_foot) + 1):
                body[y, x] = True
    facets_at = [(cx + (h(seed, k, 12) - 0.5) * rx * 1.2, cy - rise + (h(seed, k, 13) - 0.5) * ry, (h(seed, k, 14) - 0.5) * 0.8, (h(seed, k, 15) - 0.5) * 0.6) for k in range(facets)]
    tone = np.zeros((cv.h, cv.w), dtype=int)
    for y in range(cv.h):
        for x in range(cv.w):
            if not body[y, x]:
                continue
            if top[y, x]:
                dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - (cy - rise)) / (ry * 0.8)
                q = min(1.0, math.hypot(dx, dy))
                nz = math.sqrt(max(0.0, 1 - q * q)) + 0.6
                best = min(range(facets), key=lambda k: (x - facets_at[k][0]) ** 2 + (y - facets_at[k][1]) ** 2)
                tx, ty = facets_at[best][2], facets_at[best][3]
                n = np.array([dx * 0.7 + tx, dy * 0.7 + ty, nz])
                n /= np.linalg.norm(n)
                t = 0.35 + 0.75 * max(0.0, float(n @ L))
            else:
                # the face: lit on its left, darker to the right and down
                col = [yy for yy in range(cv.h) if body[yy, x]]
                u = (x + 0.5 - (cx - rx)) / (2 * rx)
                depth = (y - max(yy for yy in col if top[yy, x]) if any(top[yy, x] for yy in col) else 0) / max(1, rise)
                t = 0.55 - 0.45 * u - 0.25 * depth
            t += (h((x + y // 2) // 2, y // 2, seed + 16) - 0.5) * 0.16
            tone[y, x] = clamp(int(round(t * (T - 1))), T)
    # facet seams on the top: the lower or righter side a tone darker for a pixel
    for y in range(cv.h):
        for x in range(cv.w):
            if not top[y, x]:
                continue
            k0 = min(range(facets), key=lambda k: (x - facets_at[k][0]) ** 2 + (y - facets_at[k][1]) ** 2)
            for ox, oy in ((-1, 0), (0, -1)):
                qx, qy = x + ox, y + oy
                if 0 <= qx and 0 <= qy and top[qy, qx]:
                    k1 = min(range(facets), key=lambda k: (qx - facets_at[k][0]) ** 2 + (qy - facets_at[k][1]) ** 2)
                    if k1 != k0:
                        tone[y, x] = clamp(tone[y, x] - 1, T)
    # cracks: short and bent, down the face from its lip, a dark pixel with a lit one to its left
    for k in range(cracks):
        x = cx + (h(seed, k, 17) - 0.3) * rx * 0.9
        col = [y for y in range(cv.h) if top[y, int(x)]] if 0 <= int(x) < cv.w else []
        if not col:
            continue
        y = max(col)
        for step in range(rise + 1 + int(h(seed, k, 19) * 2)):
            ix, iy = int(round(x)), int(round(y))
            if 0 <= ix < cv.w and 0 <= iy < cv.h and body[iy, ix]:
                tone[iy, ix] = 1
                if ix - 1 >= 0 and body[iy, ix - 1]:
                    tone[iy, ix - 1] = clamp(tone[iy, ix - 1] + 1, T)
            x += (1 if h(seed, step, 18 + k) < 0.4 else 0) * (1 if k % 2 else -1)
            y += 1
    # the rim: the top's upper edge lit; the lip where top meets face a tone lit; the foot darkest; the right side dark
    for y in range(cv.h):
        for x in range(cv.w):
            if not body[y, x]:
                continue
            above = y == 0 or not body[y - 1, x]
            below = y + 1 >= cv.h or not body[y + 1, x]
            right = x + 1 >= cv.w or not body[y, x + 1]
            left = x == 0 or not body[y, x - 1]
            t = tone[y, x]
            if below:
                t = 0
            elif top[y, x] and y + 1 < cv.h and not top[y + 1, x]:
                t = clamp(t + 1, T)  # the lip
            elif above or (left and top[y, x]):
                t = clamp(t + 1, T)
            elif right:
                t = min(t, 1)
            cv.put(x, y, stone[t])
    if moss > 0:
        for y in range(cv.h):
            for x in range(cv.w):
                if not top[y, x]:
                    continue
                field = lv.noise(x * 3, y * 4, 5, seed + 19) + (h((x + y // 2) // 2, y // 2, seed + 20) - 0.5) * 0.25
                if field > 1 - moss:
                    above = y == 0 or not body[y - 1, x]
                    lip = y + 1 < cv.h and not top[y + 1, x]
                    cv.put(x, y, LEAF[4] if above else LEAF[1] if lip else LEAF[3] if h(x, y, seed + 21) < 0.6 else LEAF[2])
                    # a drip of moss down the face
                    if lip and h(x, y, seed + 22) < 0.35:
                        cv.put(x, y + 1, LEAF[2])
                        cv.put(x, y + 2, LEAF[1])
    return body


def rocks():
    out = []
    # (name, builder)
    def make(name, fn):
        cv = Canvas(40, 30)
        fn(cv)
        out.append((name, cv))

    make("pebble-pair", lambda cv: (rock(cv, 15, 20, 5, 3.5, STONE, 101, facets=2, cracks=0),
                                    rock(cv, 23, 22, 4, 3, STONE, 102, facets=2, cracks=0)))
    make("stone", lambda cv: (rock(cv, 20, 19, 8, 6, STONE, 103, facets=3, cracks=1), grass_tuft(cv, 13, 24, 104, blades=3)))
    make("boulder", lambda cv: rock(cv, 20, 17, 12, 9, STONE, 105, facets=5, cracks=1))
    make("mossy-boulder", lambda cv: (rock(cv, 20, 17, 12, 9, STONE_MOSSY, 106, facets=4, moss=0.45, cracks=0),
                                      grass_tuft(cv, 30, 25, 107), grass_tuft(cv, 10, 25, 108, blades=4)))
    make("flat-slab", lambda cv: rock(cv, 20, 21, 13, 6, STONE_WARM, 109, facets=3, cracks=2, height=0.6))
    make("stacked", lambda cv: (rock(cv, 20, 21, 11, 6, STONE, 110, facets=3, cracks=0, height=0.7),
                                rock(cv, 18, 13, 7, 5, STONE, 111, facets=2, cracks=0)))
    make("warm-stone", lambda cv: (rock(cv, 20, 19, 9, 7, STONE_WARM, 112, facets=4, cracks=1), grass_tuft(cv, 28, 25, 113, blades=4)))
    make("cracked-boulder", lambda cv: rock(cv, 20, 17, 12, 9, STONE, 114, facets=6, cracks=3))
    make("three-stones", lambda cv: (rock(cv, 12, 21, 5, 4, STONE_WARM, 115, facets=2, cracks=0),
                                     rock(cv, 21, 17, 7, 5, STONE, 116, facets=3, cracks=1),
                                     rock(cv, 28, 23, 4, 3, STONE, 117, facets=2, cracks=0)))
    make("moss-cap-stone", lambda cv: (rock(cv, 20, 19, 9, 7, STONE_MOSSY, 118, facets=3, moss=0.65, cracks=0),
                                       grass_tuft(cv, 12, 25, 119, blades=3)))
    return out


# ------------------------------------------------------------------------------------------------------------ flowers

def flower(cv, x, y, kind, seed, colours):
    """One flower at (x, y): its petals lit on the upper left, shaded lower right, its heart."""
    p = colours
    if kind == "daisy":
        for dx, dy, t in ((0, -1, 2), (-1, 0, 2), (1, 0, 1), (0, 1, 1), (-1, -1, 2), (1, 1, 0)):
            cv.put(x + dx, y + dy, p[t])
        cv.put(x, y, p[3])
    elif kind == "cup":
        for dx, dy, t in ((-1, 0, 2), (0, 0, 2), (1, 0, 1), (-1, -1, 2), (1, -1, 1), (0, 1, 0)):
            cv.put(x + dx, y + dy, p[t])
        cv.put(x, y - 1, p[3])
    elif kind == "bell":
        for dx, dy, t in ((0, -1, 2), (-1, 0, 1), (0, 0, 2), (1, 0, 1), (-1, 1, 0), (1, 1, 0)):
            cv.put(x + dx, y + dy, p[t])
    elif kind == "star":
        for dx, dy, t in ((0, -2, 2), (-2, 0, 2), (2, 0, 1), (0, 2, 1), (0, -1, 2), (-1, 0, 2), (1, 0, 1), (0, 1, 1), (-1, -1, 2), (1, 1, 0)):
            cv.put(x + dx, y + dy, p[t])
        cv.put(x, y, p[3])
    elif kind == "dot":
        cv.put(x, y, p[2])
        cv.put(x + 1, y, p[1])
        cv.put(x, y + 1, p[0])


def spike(cv, x, y0, length, colours, seed):
    """A spike of small flowers up a stem: a lupine's."""
    for k in range(length):
        y = y0 - k
        t = 2 if k > length * 0.6 else 1
        cv.put(x, y, colours[t + (1 if h(x, y, seed) < 0.3 else 0)])
        if k % 2 == 0 and k < length - 1:
            cv.put(x - 1, y, colours[t])
            cv.put(x + 1, y, colours[max(0, t - 1)])
    cv.put(x, y0 - length, colours[3])


FLOWERS = {
    "white": ramp("#8e8a9a", "#c9c4d0", "#f4f1ea", "#f2c94c"),
    "yellow": ramp("#9a6a12", "#d8a82a", "#f6dc5a", "#fff4b0"),
    "pink": ramp("#8e3a5e", "#d86e96", "#f7a8c4", "#ffe066"),
    "violet": ramp("#4a2a78", "#7a52b8", "#a888e0", "#f2d05a"),
    "red": ramp("#6a1a1e", "#b8302e", "#e85a44", "#2a1a1e"),
    "blue": ramp("#22346e", "#3a5ab0", "#6a92e0", "#c8dcff"),
    "peach": ramp("#9a4e2e", "#e08a5a", "#f6b88c", "#fff0c8"),
    "lupine": ramp("#3a2468", "#6a48a8", "#9c7ad8", "#d6c4f4"),
}


FLOWER_LEAF = ramp("#0b3a1c", "#175a28", "#2a7a32", "#45983c", "#68b44a")


def flower_clump(cv, cx, foot, w, hgt, seed, kinds, count, spikes=0, spike_colours=None, stem=(2, 5)):
    """A clump: a low mound of leaves, and flowers held over it on stems a few pixels long, spaced, each of its kind."""
    mask = leaf_tuft(cv, cx, foot - hgt / 2, w, hgt, seed, leaves=FLOWER_LEAF)
    ys, xs = np.nonzero(mask)
    placed = []
    tries = 0
    while len(placed) < count and tries < 200:
        tries += 1
        k = len(placed)
        x = int(round(cx + (h(seed, tries, 30) - 0.5) * (w - 2)))
        col = [y for y in range(cv.h) if mask[y, x]] if 0 <= x < cv.w else []
        if not col:
            continue
        base = min(col) + int(h(seed, tries, 31) * 3)
        rise = stem[0] + int(h(seed, tries, 34) * (stem[1] - stem[0] + 1))
        fy = base - rise
        if any(abs(px - x) < 3 and abs(py - fy) < 3 for px, py in placed):
            continue
        for y in range(fy + 1, base + 1):
            cv.put(x, y, FLOWER_LEAF[1] if y > base - 1 else FLOWER_LEAF[2])
        # a leaf off the stem now and then
        if h(seed, tries, 35) < 0.5:
            side = 1 if h(seed, tries, 36) < 0.5 else -1
            cv.put(x + side, fy + 2, FLOWER_LEAF[3])
        kind, colours = kinds[k % len(kinds)]
        flower(cv, x, fy, kind, seed + k, colours)
        placed.append((x, fy))
    for k in range(spikes):
        x = int(cx + (k - (spikes - 1) / 2) * 3 + (h(seed, k, 32) - 0.5) * 2)
        col = [y for y in range(cv.h) if mask[y, x]] if 0 <= x < cv.w else [foot - hgt]
        spike(cv, x, min(col) + 1, 7 + int(h(seed, k, 33) * 5), spike_colours, seed + k)


def flowers():
    out = []

    def make(name, fn):
        cv = Canvas(40, 30)
        fn(cv)
        out.append((name, cv))

    F = FLOWERS
    make("daisies", lambda cv: flower_clump(cv, 20, 26, 16, 7, 201, [("daisy", F["white"])], 7))
    make("buttercups", lambda cv: flower_clump(cv, 20, 26, 15, 7, 202, [("cup", F["yellow"])], 7))
    make("pink-campion", lambda cv: flower_clump(cv, 20, 26, 16, 7, 203, [("star", F["pink"])], 4, stem=(3, 6)))
    make("violets", lambda cv: flower_clump(cv, 20, 26, 14, 6, 204, [("daisy", F["violet"])], 6, stem=(1, 3)))
    make("poppies", lambda cv: flower_clump(cv, 20, 26, 16, 7, 205, [("cup", F["red"])], 5, stem=(4, 7)))
    make("bluebells", lambda cv: flower_clump(cv, 20, 26, 14, 7, 206, [("bell", F["blue"])], 6, stem=(3, 5)))
    make("lupines", lambda cv: flower_clump(cv, 20, 27, 14, 6, 207, [("dot", F["lupine"])], 0, spikes=3, spike_colours=F["lupine"]))
    make("meadow-mix", lambda cv: flower_clump(cv, 20, 26, 18, 7, 208, [("daisy", F["white"]), ("cup", F["yellow"]), ("star", F["pink"])], 8))
    make("peach-stars", lambda cv: flower_clump(cv, 20, 26, 16, 7, 209, [("star", F["peach"])], 4, stem=(3, 6)))
    make("clover-blooms", lambda cv: flower_clump(cv, 20, 26, 16, 6, 210, [("dot", F["pink"]), ("dot", F["white"])], 9, stem=(0, 2)))
    return out


# ------------------------------------------------------------------------------------------------------------ trunks

def bark(u, x, y, seed, ramp_=OAK):
    """A pixel of bark across a trunk or log: lit on its left (or top), streaked, darkest on its far edge."""
    c = ramp_[5] if u < 0.18 else ramp_[4] if u < 0.4 else ramp_[3] if u < 0.68 else ramp_[2] if u < 0.88 else ramp_[1]
    if h(x, y // 3, seed) < 0.18 and 0.12 < u < 0.9:
        c = ramp_[2] if u > 0.35 else ramp_[3]
    return c


def rings(cv, cx, cy, rx, ry, seed, wood=WOOD, hollow=False):
    """The cut top of a stump or the end of a log: rings of light wood round a dark heart, a crack across."""
    for y in range(int(cy - ry) - 1, int(cy + ry) + 2):
        for x in range(int(cx - rx) - 1, int(cx + rx) + 2):
            dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
            d = math.hypot(dx, dy)
            if d > 1:
                continue
            if d > 0.82:
                c = OAK[2] if dy > 0 else OAK[4]  # the bark round the cut
            elif hollow and d < 0.45:
                c = OAK[0] if dy > -0.1 else OAK[1]
            else:
                ring = int(d * 4.5 + (h(int(x), int(y), seed) - 0.5) * 0.6)
                c = wood[[4, 3, 4, 2, 3][min(4, ring)]]
                if d < 0.15:
                    c = wood[1]
                if dx + dy < -0.9:
                    c = wood[5]
            cv.put(x, y, c)
    # a crack from the heart out
    a = h(seed, 1, 40) * 2 * math.pi
    for k in range(int(min(rx, ry) * 0.7)):
        cv.put(cx + math.cos(a) * k * rx / max(rx, ry), cy + math.sin(a) * k * ry / max(rx, ry), wood[0])


def stump(cv, cx, foot, r, tall, seed, ramp_=OAK, moss=0.0, broken=False, fungus=False, hollow=False):
    """A stump: a short trunk, its bark lit on the left, roots flaring at its foot, its cut top in rings (or broken)."""
    top = foot - tall
    for y in range(top, foot + 1):
        w = r * 2 + (3 if foot - y < 1 else 2 if foot - y < 3 else 0)
        for x in range(int(cx - w / 2), int(cx + w / 2) + 1):
            u = (x + 0.5 - (cx - w / 2)) / w
            cv.put(x, y, bark(u, x, y, seed, ramp_))
    # roots: tongues to either side at the foot
    for side, n in ((-1, 2), (1, 2)):
        for k in range(n):
            length = 3 + int(h(seed, k + side, 41) * 3)
            for i in range(length):
                x = cx + side * (r + 1 + i)
                y = foot - (1 if i < length - 2 else 0) - k * 0
                cv.put(x, y, ramp_[3] if side < 0 else ramp_[2])
                cv.put(x, y + 1, ramp_[1])
    if broken:
        # a jagged top: splinters of pale wood standing up, tallest on one side
        for x in range(int(cx - r), int(cx + r) + 1):
            u = (x - (cx - r)) / (2 * r)
            spl = int(2 + 5 * h(x, 1, seed + 42) * (1 - abs(u - 0.35)))
            for k in range(spl):
                c = WOOD[4] if k == spl - 1 else bark(u, x, top - k, seed, ramp_) if u > 0.2 else WOOD[3]
                cv.put(x, top - k, c)
        rings(cv, cx, top, r, r * 0.45, seed, hollow=True)
    else:
        rings(cv, cx, top, r + 0.5, r * 0.5, seed, hollow=hollow)
    if moss > 0:
        # moss on its shaded side and over the rim of its cut, in clumps, lit along their tops
        for y in range(top - 3, foot + 1, 2):
            for x in range(int(cx - r - 2), int(cx + r + 3), 2):
                if not cv.get(x, y) or lv.noise(x * 4, y * 4, 5, seed + 43) < 1 - moss or (x - cx) < -r * 0.2:
                    continue
                for dx in range(2):
                    for dy in range(2):
                        if cv.get(x + dx, y + dy):
                            cv.put(x + dx, y + dy, LEAF[4] if dy == 0 and dx == 0 else LEAF[3] if dy == 0 else LEAF[2])
    if fungus:
        for k in range(3):
            fx, fy = cx + r - 1, top + 3 + k * 2
            for dx in range(0, 3 - (k % 2)):
                cv.put(fx + dx, fy, hexc("#e8c48a") if dx == 0 else hexc("#c08a4a"))
            cv.put(fx + 1, fy + 1, hexc("#7a4e26"))


def log(cv, x0, y0, length, r, seed, ramp_=OAK, moss=0.0, hollow=False, stubs=1, fungus=False, birch=False):
    """A fallen log lying across: its bark lit along its top, streaked along its length, its cut end in rings."""
    br = BIRCH if birch else ramp_
    for x in range(x0, x0 + length):
        for y in range(int(y0 - r), int(y0 + r) + 1):
            v = (y + 0.5 - (y0 - r)) / (2 * r + 1)
            if birch:
                c = br[5] if v < 0.25 else br[4] if v < 0.55 else br[3] if v < 0.8 else br[2]
                if h(x // 2, y, seed + 45) < 0.12 and 0.15 < v < 0.85:
                    c = br[0] if h(x, y, seed + 46) < 0.5 else br[1]
            else:
                c = br[5] if v < 0.15 else br[4] if v < 0.35 else br[3] if v < 0.62 else br[2] if v < 0.86 else br[1]
                if h(x // 4, y, seed + 45) < 0.2 and 0.1 < v < 0.9:
                    c = br[2] if v > 0.4 else br[3]
            cv.put(x, y, c)
        cv.put(x, y0 + r + 1, br[0])
    # bumps of bark along its top, a knot or two in its side
    for x in range(x0, x0 + length):
        if h(x // 2, 0, seed + 49) < 0.3:
            cv.on[int(y0 - r), x] = False
        elif h(x // 3, 1, seed + 50) < 0.15:
            cv.put(x, y0 - r - 1, br[4])
    for k in range(2):
        kx, ky = x0 + 6 + int(h(seed, k, 51) * (length - 12)), int(y0 + (h(seed, k, 52) - 0.5) * r)
        cv.put(kx, ky, br[1])
        cv.put(kx + 1, ky, br[2])
        cv.put(kx, ky - 1, br[4])
    # the cut end on the right, facing a little toward us; the far end rounded off
    rings(cv, x0 + length, y0, r * 0.8, r + 0.5, seed, hollow=hollow)
    for y in range(int(y0 - r), int(y0 + r) + 1):
        if abs(y - y0) > r * 0.7:
            cv.on[y, x0] = False
    for k in range(stubs):
        sx = x0 + 4 + int(h(seed, k, 47) * (length - 10))
        for i in range(3):
            cv.put(sx + i // 2, y0 - r - 1 - i, br[3] if i < 2 else br[4])
            cv.put(sx + 1 + i // 2, y0 - r - 1 - i, br[2])
    if moss > 0:
        # moss along its top in clumps two pixels across, lit on top, a drip down the side here and there
        for x in range(x0, x0 + length, 2):
            if lv.noise(x * 3, 7, 6, seed + 48) < 1 - moss:
                continue
            top = int(y0 - r)
            for dx in range(2):
                cv.put(x + dx, top - 1, LEAF[4] if dx == 0 else LEAF[3])
                cv.put(x + dx, top, LEAF[3] if dx == 0 else LEAF[2])
            if h(x, 3, seed + 53) < 0.4:
                cv.put(x, top + 1, LEAF[2])
                cv.put(x, top + 2, LEAF[1])
    if fungus:
        # shelf fungi on its side: half rounds, pale on top, tan, a dark underside
        for k in range(3):
            fx = x0 + 6 + k * 6 + int(h(seed, k, 54) * 2)
            fy = int(y0 + (k % 2) * 2 - 1)
            for dx, c in ((-1, "#e8cc96"), (0, "#f4e0b4"), (1, "#e8cc96"), (2, "#d6aa66")):
                cv.put(fx + dx, fy, hexc(c))
            for dx, c in ((-2, "#c08a4a"), (-1, "#d6aa66"), (0, "#d6aa66"), (1, "#c08a4a"), (2, "#a8743a"), (3, "#8a5a2e")):
                cv.put(fx + dx, fy + 1, hexc(c))
            for dx in range(-1, 3):
                cv.put(fx + dx, fy + 2, hexc("#5a3a1e"))


def trunks():
    out = []

    def make(name, fn):
        cv = Canvas(40, 30)
        fn(cv)
        out.append((name, cv))

    make("stump", lambda cv: (stump(cv, 20, 25, 5, 6, 301), grass_tuft(cv, 12, 26, 302, blades=3)))
    make("old-mossy-stump", lambda cv: stump(cv, 20, 25, 6, 7, 303, moss=0.45, hollow=True))
    make("broken-stump", lambda cv: (stump(cv, 20, 25, 5, 9, 304, broken=True), grass_tuft(cv, 28, 26, 305, blades=4)))
    make("birch-stump", lambda cv: stump(cv, 20, 25, 4, 6, 306, ramp_=BIRCH))
    make("stump-with-fungus", lambda cv: stump(cv, 19, 25, 5, 8, 307, fungus=True))
    make("fallen-log", lambda cv: log(cv, 4, 19, 30, 4, 308, stubs=2))
    make("mossy-log", lambda cv: log(cv, 5, 19, 28, 4, 309, moss=0.5, stubs=1))
    make("hollow-log", lambda cv: log(cv, 6, 18, 26, 5, 310, hollow=True, stubs=1))
    make("birch-log", lambda cv: log(cv, 5, 19, 28, 3, 311, birch=True, stubs=2))
    make("log-with-fungus", lambda cv: (log(cv, 5, 19, 28, 4, 312, fungus=True, stubs=0), grass_tuft(cv, 30, 25, 313)))
    return out


# ------------------------------------------------------------------------------------------------------------ showing

def sheet(things, scale, folder, name, with_tree=True):
    """Things on our grass, five a row, each with its shade, and the owner's broadleaf at the end for scale."""
    cell_w, cell_h = 44, 34
    tree = lic.load()["broadleaf"] if with_tree else None
    cols = 5
    rows_n = (len(things) + cols - 1) // cols
    W = cols * cell_w + (56 if with_tree else 0)
    H = max(rows_n * cell_h, 84 if with_tree else 0)
    grass = lv.grass_plain(GROUND)
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = grass(x + 7, y + 3)
    for i, (label, cv) in enumerate(things):
        ox, oy = (i % cols) * cell_w + 2, (i // cols) * cell_h + 2
        ys, xs = np.nonzero(cv.on)
        if len(xs):
            sx, sy = ox + int(xs.mean()) + 1, oy + ys.max()
            wide = (xs.max() - xs.min()) / 2 + 2
            for y in range(sy - 3, sy + 3):
                for x in range(int(sx - wide), int(sx + wide) + 1):
                    if 0 <= x < W and 0 <= y < H and ((x - sx) / wide) ** 2 + ((y - sy) / 2.6) ** 2 <= 1:
                        img[y, x] = img[y, x] * 0.62 + np.array([10, 30, 14]) * 0.38
        for y in range(cv.h):
            for x in range(cv.w):
                if cv.on[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = cv.rgb[y, x]
        single = np.zeros((cell_h, cell_w, 3))
        for y in range(cell_h):
            for x in range(cell_w):
                single[y, x] = img[min(H - 1, oy - 2 + y), min(W - 1, ox - 2 + x)]
        Image.fromarray(np.clip(single, 0, 255).astype(np.uint8)).resize((cell_w * 8, cell_h * 8), Image.NEAREST).save(
            os.path.join(folder, f"{name}-{i + 1:02d}-{label}.png"))
    if with_tree:
        rgb, on = tree
        ox, oy = cols * cell_w + 4, H - on.shape[0] - 2
        for y in range(on.shape[0]):
            for x in range(on.shape[1]):
                if on[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                    img[oy + y, ox + x] = rgb[y, x]
    im = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB")
    im.resize((W * scale, H * scale), Image.NEAREST).save(os.path.join(folder, f"{name}.png"))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    sheet(rocks(), 4, folder, "rocks")
    sheet(flowers(), 4, folder, "flowers")
    sheet(trunks(), 4, folder, "trunks")
    print("look_foliage: rocks, flowers, trunks")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "foliage"))
