# Mock-ups of the meadow's smaller things, for the owner to choose from (19 December 2026, after the trees: "Now let's work
# on smaller foliage! Rocks, flowers, trunks! 10 versions for me to evaluate!"). Looks only (docs/art/process.md, "Looks
# first"): nothing here is in the game until the owner picks.
#
# They are drawn to sit beside the owner's trees (docs/art/licensed/01-trees.png, the broadleaf stands in every sheet for
# scale): the same few tones a material, light from the upper left, the darkest tone only along a thing's foot and never
# black, texture in little clusters rather than smooth shading or dither, and leaves in the trees' own greens.
#
#   rocks     ten stones and boulders, each within a tile across: faceted, a lit top, a shaded side, cracks, moss
#   flowers   ten clumps, each within a tile across: a low mound of leaves and flowers of a kind held up on stems
#   trunks    five stumps a tile across and five fallen logs over two tiles: rings, bark, roots, moss, fungi
#
# Round 2 sets each into the meadow (settle: turf over its foot, a clod of earth where it broke out, a pebble or chip)
# and lets the light cast its shadow (cast), apart from the picture. Sheets are 5 times size; each thing alone at 8
# times; all-on-tiles.png shows all thirty over the tile grid.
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

def leaf_tuft(cv, cx, cy, w, hgt, seed, leaves=LEAF, tips=True, dark_foot=True):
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
    for x in range(cv.w if dark_foot else 0):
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
    verts = [(k / nv * 2 * math.pi + (h(seed, k, 10) - 0.5) * 0.5, 0.88 + 0.2 * h(seed, k, 11)) for k in range(nv)]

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
    mask = leaf_tuft(cv, cx, foot - hgt / 2, w, hgt, seed, leaves=FLOWER_LEAF, dark_foot=False)
    ys, xs = np.nonzero(mask)
    placed = []
    tries = 0
    while len(placed) < count and tries < 200:
        tries += 1
        k = len(placed)
        x = int(round(cx + (h(seed, tries, 30) - 0.5) * (w - 5)))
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
        col = ([y for y in range(cv.h) if mask[y, x]] if 0 <= x < cv.w else []) or [foot - hgt // 2]
        spike(cv, x, min(col) + 1, 7 + int(h(seed, k, 33) * 5), spike_colours, seed + k)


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
                c = OAK[1] if dy > 0 or dx > 0.4 else OAK[2]  # the bark round the cut, dark against the grass
            elif hollow and d < 0.62:
                c = OAK[2] if (dx > 0.2 and dy > 0.1) else OAK[0]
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


def darken_rim(cv, before, ramps, ends=()):
    """Takes the edge of what was drawn since `before` a tone darker against the grass (the owner, 19 December 2026: "make
    the edges a little darker brown (specially each end of logs) to give a depth perception on the grass"): two steps down
    its own ramp where it faces down or right, one where it faces the light, never to the darkest tone; the columns in
    `ends` two steps all the way down, and the column inside them one."""
    drawn = cv.on & ~before
    H, W = drawn.shape
    out = {}
    for y in range(H):
        for x in range(W):
            if not drawn[y, x]:
                continue
            c = cv.rgb[y, x]
            ramp, i = None, -1
            for r in ramps:
                for k, t in enumerate(r):
                    if (abs(t - c) < 0.5).all():
                        ramp, i = r, k
            if ramp is None:
                continue
            up = y == 0 or not cv.on[y - 1, x]
            left = x == 0 or not cv.on[y, x - 1]
            down = y + 1 >= H or not cv.on[y + 1, x]
            right = x + 1 >= W or not cv.on[y, x + 1]
            step = 0
            if down or right:
                step = 2
            elif up or left:
                step = 1
            if x in ends:
                step = 2
            elif any(abs(x - e) == 1 for e in ends):
                step = max(step, 1)
            if step:
                out[(y, x)] = ramp[max(1, i - step)]
    for (y, x), c in out.items():
        cv.rgb[y, x] = c


def stump(cv, cx, foot, r, tall, seed, ramp_=OAK, moss=0.0, broken=False, fungus=False, hollow=False):
    """A stump: a short trunk, its bark lit on the left, roots flaring at its foot, its cut top in rings (or broken)."""
    before = cv.on.copy()
    top = foot - tall
    for y in range(top, foot + 1):
        w = r * 2 + (3 if foot - y < 1 else 2 if foot - y < 3 else 0)
        for x in range(int(cx - w / 2), int(cx + w / 2) + 1):
            u = (x + 0.5 - (cx - w / 2)) / w
            cv.put(x, y, bark(u, x, y, seed, ramp_))
    # roots: tongues to either side at the foot, two pixels thick by the trunk and thinning, lit along their tops,
    # diving into the ground at their ends
    for side in (-1, 1):
        length = 1 + int(h(seed, side, 41) * 2)
        for i in range(length):
            x = cx + side * (r + 1 + i) - (1 if side > 0 else 0)
            thick = 2 if i < length - 1 else 1
            for k in range(thick):
                y = foot - k
                upper = k == thick - 1
                cv.put(x, y, (ramp_[4] if side < 0 else ramp_[3]) if upper else (ramp_[2] if side < 0 else ramp_[1]))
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
        # moss on its shaded side and over the rim of its cut, in cushions, lit where nothing of it is above
        mossy = np.zeros((cv.h, cv.w), dtype=bool)
        for y in range(top - 3, foot + 1):
            for x in range(int(cx - r - 2), int(cx + r + 3)):
                if cv.get(x, y) and (x - cx) > -r * 0.3 and lv.noise(x * 2, y * 2, 5, seed + 43) + (h(x, y, seed + 44) - 0.5) * 0.15 > 1 - moss:
                    mossy[y, x] = True
        for y in range(cv.h):
            for x in range(cv.w):
                if mossy[y, x]:
                    lit = not mossy[y - 1, x]
                    cv.put(x, y, LEAF[4] if lit and (x - cx) < r * 0.4 else LEAF[3] if lit else LEAF[2] if mossy[y + 1, x] else LEAF[1])
    if fungus:
        for k in range(3):
            fx, fy = cx + r - 1, top + 3 + k * 2
            for dx in range(0, 3 - (k % 2)):
                cv.put(fx + dx, fy, hexc("#e8c48a") if dx == 0 else hexc("#c08a4a"))
            cv.put(fx + 1, fy + 1, hexc("#7a4e26"))
    darken_rim(cv, before, [ramp_, WOOD])


def log(cv, x0, y0, length, r, seed, ramp_=OAK, moss=0.0, hollow=False, stubs=1, fungus=False, birch=False):
    """A fallen log lying across: its bark lit along its top, streaked along its length, its cut end in rings."""
    before = cv.on.copy()
    br = BIRCH if birch else ramp_
    for x in range(x0, x0 + length):
        for y in range(int(y0 - r), int(y0 + r) + 1):
            v = (y + 0.5 - (y0 - r)) / (2 * r + 1)
            if birch:
                c = br[5] if v < 0.25 else br[4] if v < 0.55 else br[3] if v < 0.8 else br[2]
            else:
                c = br[5] if v < 0.15 else br[4] if v < 0.35 else br[3] if v < 0.62 else br[2] if v < 0.86 else br[1]
                if h(x // 4, y, seed + 45) < 0.2 and 0.1 < v < 0.9:
                    c = br[2] if v > 0.4 else br[3]
            cv.put(x, y, c)
        cv.put(x, y0 + r + 1, br[0])
    if birch:
        # a birch's marks: dark lenticels of a pixel to three across, few, never in a row; and a patch of grey bark
        x = x0 + 2
        while x < x0 + length - 2:
            y = int(round(y0 - r * 0.5 + h(seed, x, 45) * r * 1.4))
            n = 1 + int(h(seed, x, 46) * 3)
            for i in range(n):
                cv.put(x + i, y, br[0] if i == n // 2 else br[1])
            x += n + 2 + int(h(seed, x, 47) * 5)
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
        # moss over its top in soft cushions: as wide as the field gives, one or two pixels high, lit along their
        # tops, hanging down its side in a drip here and there
        top = int(y0 - r)
        for x in range(x0 + 1, x0 + length - 1):
            field = lv.noise(x * 3, 5, 9, seed + 48) + (h(x, 0, seed + 55) - 0.5) * 0.2
            if field < 1 - moss:
                continue
            tall = 1 + (1 if field > 1.1 - moss * 0.6 else 0)
            for i in range(tall):
                cv.put(x, top - i, LEAF[4] if i == tall - 1 and h(x, i, seed + 56) < 0.7 else LEAF[3])
            cv.put(x, top + 1, LEAF[2])
            if h(x, 3, seed + 53) < 0.25:
                cv.put(x, top + 2, LEAF[2])
                cv.put(x, top + 3, LEAF[1])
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
    # its two ends darkest: the far end's first columns and the cut end's last bark column
    end = x0 + length
    darken_rim(cv, before, [br, OAK, WOOD], ends=(x0, x0 + 1, end - 1))




# ------------------------------------------------------------------------------------------------------------ settling
# Round 2 (the owner, 19 December 2026: "more natural and fitting shadows and have the grass/dirt around them feel more
# natural so they are breaking out a little bit … fit rocks and flowers within 1 tile (can be taller) and trunks standing
# 1 and lying maybe 2"; then "Shadows should leverage existing lighting system - so not be part of the drawing but
# shading still can of course!"). So a thing is three layers, as the game would draw them:
#
#   ground   what is painted with the ground under it: earth broken open round its foot, a pebble or chip
#   shadow   cast by the light, never drawn into the picture: one rule for every thing, from its own outline (cast)
#   picture  what stands: the thing with its own shading, and blades of the meadow's grass grown up over its foot

TILE = 16
CW, CH = 48, 64          # a thing's canvas: three tiles across, four down (the last for its shadow)
TILE_X, TILE_Y = 16, 32  # the tile it stands on (a log lies on this one and the one to its left)
FOOT = 44                # where a thing's foot is, down its tile
EARTH = ramp("#4a3628", "#5d4433", "#7c5e45", "#8a6a4e", "#9f7d5e")  # the meadow's own earth, dark to light
G = GROUND
SHADE_GREEN = hexc("#123a1c")  # ArtLibrary.ShadeGreen, the trees' shade
SHADE = (150, 104, 66)         # alphas: at its foot, the rest, its frayed edge


class Thing:
    def __init__(self, name, tiles=1):
        self.name, self.tiles = name, tiles
        self.obj = Canvas(CW, CH)
        self.ground = Canvas(CW, CH)
        self.body = None
        self.feet = {}


def EARTH_KIND(c):
    return any((c == e).all() for e in EARTH)


def feet_of(body):
    return {x: int(np.nonzero(body[:, x])[0].max()) for x in range(body.shape[1]) if body[:, x].any()}


def blade(cv, x, y, tall, lean, seed, over=None, ramp_=None):
    """A blade of the meadow's grass from (x, y) up: dark at its root, lit at its tip; only on empty pixels unless over."""
    g = ramp_ or G
    for k in range(tall):
        px = int(round(x + lean * k / max(1, tall - 1)))
        py = y - k
        c = g[1] if k == 0 else g[2] if k < tall - 1 else g[3]
        if over or not cv.get(px, py):
            cv.put(px, py, c)


def settle(t, seed, dirt=0.6, pebbles=2, front=0.5, sides=3, behind_top=0, chips=0, specks=0, ground_only=False):
    """Sets a thing into the meadow: the ground broken open round its foot, grass up its sides and over its foot."""
    body = t.obj.on.copy()
    t.body = body
    feet = feet_of(body)
    if ground_only:
        # only the columns that reach the ground: a flower's bloom overhangs, and its edge is no foot
        lowest = max(feet.values())
        feet = {x: y for x, y in feet.items() if y >= lowest - 2}
    t.feet = feet
    xs = sorted(feet)
    x0, x1 = xs[0], xs[-1]
    mid, half = (x0 + x1) / 2, max(1, (x1 - x0) / 2)
    gr = t.ground
    # earth: a clod heaped at either end of its foot where it broke the turf, lit on its upper left
    for side in (-1, 1):
        if h(seed, side, 60) > dirt + 0.25:
            continue
        end = x0 if side < 0 else x1
        f = feet[end]
        lit = side < 0
        clod = [(side, 0, 3 if lit else 2), (side, 1, 2 if lit else 1), (side * 2, 1, 3 if lit else 1)]
        if h(seed, side, 61) < dirt:
            clod.append((side * 2, 0, 4 if lit else 2))
        for dx, dy, tone in clod:
            if not body[clamp(f + dy, CH), clamp(end + dx, CW)]:
                gr.put(end + dx, f + dy, EARTH[tone])
    # the turf it broke: lit where its lip faces up and left, over the earth
    for y in range(1, CH - 1):
        for x in range(1, CW - 1):
            if gr.on[y, x] or body[y, x]:
                continue
            if gr.on[y + 1, x] and EARTH_KIND(gr.rgb[y + 1, x]) and h(x, y, seed + 79) < 0.7:
                gr.put(x, y, G[3])
            elif gr.on[y - 1, x] and EARTH_KIND(gr.rgb[y - 1, x]) and h(x, y, seed + 80) < 0.5:
                gr.put(x, y, G[1])
    # pebbles near its ends: a lit pixel and a shaded one
    for k in range(pebbles):
        side = -1 if k % 2 == 0 else 1
        px = int(mid + side * (half + 1 + h(seed, k, 64) * 3))
        py = feet.get(clamp(px - side * 2, CW), FOOT) + 1 + int(h(seed, k, 65) * 2)
        gr.put(px, py, STONE[4])
        gr.put(px + 1, py, STONE[2])
        if h(seed, k, 66) < 0.5:
            gr.put(px, py + 1, STONE[1])
    # chips of pale wood, or specks of earth, scattered round
    for k in range(chips + specks):
        a = h(seed, k, 67) * math.pi
        px = int(mid + math.cos(a) * (half + 2 + h(seed, k, 68) * 3))
        py = FOOT + 1 + int(h(seed, k, 69) * 3)
        gr.put(px, py, WOOD[4] if k < chips else EARTH[2])
        if k < chips and h(seed, k, 70) < 0.5:
            gr.put(px + 1, py, WOOD[2])
    # grass up its sides, behind it: a short upright tuft at either end, lit at its tip
    for side in (-1, 1):
        for k in range(sides):
            x = (x0 - 1 if side < 0 else x1 + 1) + side * (k // 2)
            f = feet[min(feet, key=lambda fx: abs(fx - x))]
            tall = 2 + int(h(seed, k * 3 + side, 71) * 2)
            for i in range(tall):
                if not t.obj.get(x, f - i):
                    t.obj.put(x, f - i, G[3] if i == tall - 1 else G[2])
    # blades behind a lying thing, poking up over its far edge
    for k in range(behind_top):
        x = x0 + 2 + int(h(seed, k, 72) * (x1 - x0 - 4))
        col = np.nonzero(body[:, x])[0]
        if len(col):
            top = int(col.min())
            tall = 2 + int(h(seed, k, 73) * 2)
            for i in range(tall):
                if not t.obj.get(x, top - 1 - i):
                    t.obj.put(x, top - 1 - i, G[4] if i == tall - 1 else G[3])
    # turf grown up over its foot, a wavy edge of the ground's own grass, so that it stands in the turf and not on
    # it: pointed where blades stand up, open here and there on the earth it rises from; never above a quarter of
    # its height, and darker on its shaded right, where the light does not reach
    rows = np.nonzero(body.any(axis=1))[0]
    reach = 1 if rows.max() - rows.min() < 9 else 2
    for x in xs:
        f = feet[x]
        wave = lv.noise(x * 5, 3, 7, seed + 82) * 0.7 + h(x, 1, seed + 83) * 0.45
        c = min(reach, int(wave * (reach + 1) * front * 1.6))
        if c <= 0:
            if h(x // 2, 2, seed + 84) < 0.22:
                t.obj.put(x, f, EARTH[1] if x > mid else EARTH[2])
            continue
        shaded = (x - mid) / half > 0.2
        for i in range(c):
            top = i == c - 1 and c >= 2
            t.obj.put(x, f - i, (G[1] if top else G[0]) if shaded else (G[2] if top else G[1]))
    return t


def cast(t):
    """The shadow the light casts from a thing (as the lighting system would, from the picture's own pixels): each pixel
    falls from its height over its foot to the lower right, away from the light at the upper left; deep along the foot,
    lighter beyond, frayed at its edge. Nothing of it is in the picture."""
    deep = np.zeros((CH, CW), dtype=bool)
    lit = np.zeros((CH, CW), dtype=bool)
    on = t.obj.on
    feet = feet_of(on)
    reach = getattr(t, "cast_reach", None)
    for x, f in feet.items():
        col = np.nonzero(on[:, x])[0]
        for H in range(0, f - int(col.min()) + 1):
            if reach is not None and H > reach:
                break
            if not on[f - H, x] and H > 0:
                continue
            sx, sy = int(round(x + 0.6 * H + 0.5)), int(round(f + 1 + 0.32 * H))
            if 0 <= sx < CW and 0 <= sy < CH:
                (deep if H <= 2 else lit)[sy, sx] = True
    shadow = deep | lit
    # whole: each row filled from its first pixel to its last, then a pixel with neighbours above and below filled
    for y in range(CH):
        xs = np.nonzero(shadow[y])[0]
        if len(xs):
            shadow[y, xs.min():xs.max() + 1] = True
    grown = shadow.copy()
    grown[1:-1, :] |= shadow[:-2, :] & shadow[2:, :]
    shadow = grown
    # round: a corner pixel (open on two sides that meet) goes, twice over, away from the thing itself
    for _ in range(2):
        cut = shadow.copy()
        for y in range(1, CH - 1):
            for x in range(1, CW - 1):
                if shadow[y, x] and not on[y, x]:
                    open_ = [not shadow[y, x - 1], not shadow[y, x + 1], not shadow[y - 1, x], not shadow[y + 1, x]]
                    if (open_[0] or open_[1]) and (open_[2] or open_[3]) and not deep[y, x]:
                        cut[y, x] = False
        shadow = cut
    alpha = np.zeros((CH, CW))
    for y in range(CH):
        for x in range(CW):
            if not shadow[y, x]:
                continue
            edge = any(not (0 <= x + dx < CW and 0 <= y + dy < CH and shadow[y + dy, x + dx]) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            if edge and (x + y) % 2 == 1 and not deep[y, x]:
                continue  # frayed: every other pixel of its edge
            alpha[y, x] = SHADE[2] if edge else SHADE[0] if deep[max(0, y - 1):y + 2, max(0, x - 1):x + 2].any() else SHADE[1]
    return alpha


# ------------------------------------------------------------------------------------------------------------ the ten

SHIFT = 0  # added to every seed of the ten: export_foliage.py grows more versions of a design by moving it


def rock_thing(name, seed, parts, **settling):
    seed += SHIFT
    t = Thing(name)
    for cx, rx, ry, stone, kw in parts:
        rock(t.obj, cx, FOOT - 0.9 * ry, rx, ry, stone, seed, **kw)
        seed += 1
    return settle(t, seed, **settling)


def rocks():
    S, W, M = STONE, STONE_WARM, STONE_MOSSY
    c = TILE_X + 8
    out = [
        rock_thing("pebbles", 101, [(c - 3, 3.5, 2.6, S, dict(facets=2, cracks=0)), (c + 4, 2.8, 2.2, S, dict(facets=2, cracks=0))], dirt=0.4, pebbles=2),
        rock_thing("stone", 103, [(c, 5, 4, S, dict(facets=3, cracks=1))], dirt=0.6, pebbles=1),
        rock_thing("boulder", 105, [(c, 6.8, 6, S, dict(facets=4, cracks=1, height=1.2))], dirt=0.7, pebbles=2),
        rock_thing("mossy-boulder", 106, [(c, 6.8, 6, M, dict(facets=4, moss=0.45, cracks=0, height=1.2))], dirt=0.5, sides=4, front=0.7),
        rock_thing("flat-slab", 109, [(c, 7.0, 4.5, W, dict(facets=3, cracks=2, height=0.6))], dirt=0.5, pebbles=1),
    ]
    t = Thing("stacked")
    rock(t.obj, c, FOOT - 0.9 * 4.2, 6.8, 4.2, S, 110 + SHIFT, facets=3, cracks=0, height=0.7)
    rock(t.obj, c - 1, FOOT - 9.5, 4.5, 3.4, S, 111 + SHIFT, facets=2, cracks=0)
    out.append(settle(t, 112 + SHIFT, dirt=0.6, pebbles=1))
    out += [
        rock_thing("warm-stone", 113, [(c, 5.6, 4.6, W, dict(facets=4, cracks=1))], dirt=0.6, pebbles=2),
        rock_thing("standing-stone", 115, [(c, 4.4, 3.6, S, dict(facets=2, cracks=2, height=3.2))], dirt=0.8, pebbles=2, sides=4),
        rock_thing("three-stones", 117, [(c - 4, 3, 2.4, W, dict(facets=2, cracks=0)), (c + 1, 4.2, 3.6, S, dict(facets=3, cracks=1)),
                                         (c + 6, 2.2, 1.8, S, dict(facets=2, cracks=0))], dirt=0.5, pebbles=1),
        rock_thing("moss-cap-stone", 120, [(c, 6, 5, M, dict(facets=3, moss=0.7, cracks=0, height=1.1))], dirt=0.4, sides=4, front=0.7),
    ]
    return out


def flower_thing(name, seed, kinds, count, **kw):
    seed += SHIFT
    t = Thing(name)
    spikes = kw.pop("spikes", 0)
    flower_clump(t.obj, TILE_X + 8, FOOT, kw.pop("w", 13), kw.pop("hgt", 6), seed, kinds, count, spikes=spikes,
                 spike_colours=kw.pop("spike_colours", None), stem=kw.pop("stem", (2, 5)))
    return settle(t, seed + 50, dirt=0.15, pebbles=0, front=0.8, sides=2, specks=1)


def flowers():
    F = FLOWERS
    return [
        flower_thing("daisies", 201, [("daisy", F["white"])], 6),
        flower_thing("buttercups", 202, [("cup", F["yellow"])], 6),
        flower_thing("pink-campion", 203, [("star", F["pink"])], 3, stem=(3, 6)),
        flower_thing("violets", 204, [("daisy", F["violet"])], 5, stem=(1, 3), w=12, hgt=5),
        flower_thing("poppies", 205, [("cup", F["red"])], 4, stem=(4, 7)),
        flower_thing("bluebells", 206, [("bell", F["blue"])], 5, stem=(3, 5), w=12),
        flower_thing("lupines", 207, [("dot", F["lupine"])], 0, spikes=3, spike_colours=F["lupine"], w=12),
        flower_thing("meadow-mix", 208, [("daisy", F["white"]), ("cup", F["yellow"]), ("star", F["pink"])], 6, w=14),
        flower_thing("peach-stars", 209, [("star", F["peach"])], 3, stem=(3, 6)),
        flower_thing("clover-blooms", 210, [("dot", F["pink"]), ("dot", F["white"])], 7, stem=(0, 2), hgt=5),
    ]


def trunks():
    c = TILE_X + 8
    out = []

    def stand(name, seed, **kw):
        seed += SHIFT
        t = Thing(name)
        stump(t.obj, c, FOOT, kw.pop("r", 4), kw.pop("tall", 7), seed, **kw)
        out.append(settle(t, seed + 50, dirt=0.75, pebbles=0, chips=2, sides=2, front=0.6))

    def lie(name, seed, **kw):
        seed += SHIFT
        t = Thing(name, tiles=2)
        r = kw.pop("r", 4)
        log(t.obj, TILE_X - 15, FOOT - r - 1, 27, r, seed, **kw)
        out.append(settle(t, seed + 50, dirt=0.7, pebbles=1, sides=2, front=0.55, behind_top=4))

    stand("stump", 301, r=5, tall=8)
    stand("old-mossy-stump", 303, r=5, tall=8, moss=0.5, hollow=True)
    stand("broken-stump", 304, r=5, tall=9, broken=True)
    stand("birch-stump", 306, r=4, tall=7, ramp_=BIRCH)
    stand("stump-with-fungus", 307, r=5, tall=9, fungus=True)
    lie("fallen-log", 308, stubs=2)
    lie("mossy-log", 309, moss=0.5)
    lie("hollow-log", 310, hollow=True)
    lie("birch-log", 311, r=3, birch=True, stubs=2)
    lie("log-with-fungus", 312, fungus=True, stubs=0)
    return out


# ------------------------------------------------------------------------------------------------------------ showing

def lay(img, t, ox, oy, grass):
    """Draws a thing as the game would: its ground, the shadow the light casts, then its picture."""
    alpha = cast(t)
    for y in range(CH):
        for x in range(CW):
            X, Y = ox + x, oy + y
            if not (0 <= X < img.shape[1] and 0 <= Y < img.shape[0]):
                continue
            c = t.ground.rgb[y, x] if t.ground.on[y, x] else img[Y, X]
            a = alpha[y, x] / 255
            c = c * (1 - a) + SHADE_GREEN * a
            if t.obj.on[y, x]:
                c = t.obj.rgb[y, x]
            img[Y, X] = c


def grassed(W, H):
    grass = lv.grass_plain(G)
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            img[y, x] = grass(x, y)
    return img


def save(img, scale, path):
    Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB").resize((img.shape[1] * scale, img.shape[0] * scale), Image.NEAREST).save(path)


def tiles_marked(img):
    """A faint line round every tile, to show what fits in one."""
    out = img.copy()
    for y in range(img.shape[0]):
        for x in range(img.shape[1]):
            if (x % TILE == 0 or y % TILE == 0) and (x + y) % 2 == 0:
                out[y, x] = img[y, x] * 0.72 + np.array([255, 255, 255]) * 0.08
    return out


def sheet(things, scale, folder, name):
    """Ten things on our grass, five a row, a cell three tiles square each, and the owner's broadleaf for scale."""
    rgb, on = lic.load()["broadleaf"]
    cols = 5
    TOP, SHOWN = 16, 48  # a cell shows rows 16 to 64 of a thing's canvas: whole tiles, so the grid falls on them
    W, H = cols * CW + 64, 2 * SHOWN
    img = grassed(W, H)
    for i, t in enumerate(things):
        ox, oy = (i % cols) * CW, (i // cols) * SHOWN - TOP
        lay(img, t, ox, oy, None)
        save(img[oy + TOP:oy + TOP + SHOWN, ox:ox + CW], 8, os.path.join(folder, f"{name}-{i + 1:02d}-{t.name}.png"))
    ox, oy = cols * CW + 6, H - on.shape[0] - 3
    for y in range(on.shape[0]):
        for x in range(on.shape[1]):
            if on[y, x] and 0 <= oy + y < H and 0 <= ox + x < W:
                img[oy + y, ox + x] = rgb[y, x]
    save(img, scale, os.path.join(folder, f"{name}.png"))
    return img[:, :cols * CW]


def main(folder):
    os.makedirs(folder, exist_ok=True)
    parts = [sheet(rocks(), 5, folder, "rocks"), sheet(flowers(), 5, folder, "flowers"), sheet(trunks(), 5, folder, "trunks")]
    save(tiles_marked(np.concatenate(parts, axis=0)), 3, os.path.join(folder, "all-on-tiles.png"))
    print("look_foliage: rocks, flowers, trunks")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "foliage"))
