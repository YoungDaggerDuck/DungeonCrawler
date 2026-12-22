# Mock-ups of the meadow's flowers as single magical blooms, for the owner to choose from (19 December 2026, after the
# small things went into the game: "We have a lot of clusters - ie a flower is many small ones! Can we work with flowers
# as one magical enchanting thing? Later to be used in potions etc.? … Give me 20 flower species numerators and I
# choose! Back to our art process!"). Looks only (docs/art/process.md, "Looks first"): nothing here is in the game until
# the owner picks. The names are working names, the owner's to change.
#
# A species is one bloom a tile across on a stem with its leaves, set into the turf as the small things are and shadowed
# by the light (look_foliage.settle and cast). A bloom is petals laid back to front, each shaded as a little dome lit from
# the upper left, a vein of light down its middle, a petal in front darkening the one behind along its edge; the bloom's
# outline lit where it faces up or left and a tone down where it faces down or right; never black. Each species has a
# ramp of its own whose shadows lean to blue and whose lights lean to yellow, and a heart, stamens or a glint of its own.
# Its glow (the second sheet, in the dark) is the light's, as a halo would be: not part of the picture.
#
#   python3 -I tools/mockups/look_flowers.py [out folder]   writes flowers.png, flowers-dark.png and one picture each

import colorsys
import importlib.util
import math
import os
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


f = load_module("look_foliage")
lv = f.lv
h = lv.h
Canvas, Thing = f.Canvas, f.Thing
CX = f.TILE_X + 8
FOOT = f.FOOT
L2 = np.array([-0.62, -0.78])  # the light on the screen, from the upper left
L3 = f.L


# ------------------------------------------------------------------------------------------------------------ colour

def hramp(hue, sat, lo, hi, n=5, lean=28.0, sat_ends=0.75):
    """A ramp of n tones from dark to light: lightness lo to hi, its dark end leaning toward blue-violet and its light end
    toward warm yellow by up to `lean` degrees, saturation strongest in the middle."""
    out = []
    for i in range(n):
        t = i / (n - 1)
        target = 250.0 if t < 0.5 else 55.0
        amount = lean * abs(t - 0.5) * 2
        d = ((target - hue + 540) % 360) - 180
        hh = (hue + max(-amount, min(amount, d))) % 360
        s = sat * (sat_ends + (1 - sat_ends) * (1 - abs(t - 0.5) * 2))
        l = lo + (hi - lo) * t
        r, g, b = colorsys.hls_to_rgb(hh / 360, l, s)
        out.append(np.array([r * 255, g * 255, b * 255]))
    return out


# Leaves and stalks a deep, cool green, darker and bluer than the meadow's yellow-green grass so that they stand off
# it (the owner: "stalk and leaves a little more contrast to the grass"), lit along their upper edges.
LEAF = [lv.hexc(c) for c in ("#113a2b", "#123f30", "#165638", "#25734a", "#5cae6a")]


# ------------------------------------------------------------------------------------------------------------ petals

def profile(kind, v):
    """How wide a petal is at v (0 its base, 1 its tip), as a share of its half width."""
    if kind == "lens":
        return math.sin(math.pi * v) ** 0.75
    if kind == "oval":
        return math.sqrt(max(0.0, 1 - (2 * v - 1) ** 2))
    if kind == "round":
        return math.sqrt(max(0.0, 1 - ((v - 0.58) / 0.58) ** 2))
    if kind == "blade":
        return min(1.0, v * 3.5) * (1 - v) ** 0.55
    if kind == "spoon":
        return math.sqrt(max(0.0, 1 - ((v - 0.66) / 0.66) ** 2)) * (0.45 + 0.55 * v)
    if kind == "flame":
        return min(1.0, v * 2.5) * (1 - v) ** 0.9 * 1.3
    return 1.0


class Bloom:
    """Shapes laid back to front onto a canvas; each pixel knows the shape it shows, its shade and its ramp."""

    def __init__(self, w=f.CW, hh=f.CH):
        self.w, self.h = w, hh
        self.owner = -np.ones((hh, w), dtype=int)
        self.tone = np.zeros((hh, w))
        self.ramps = []
        self.colour = {}  # (y, x) -> fixed colour, laid over the tones (hearts, glints)
        self.tips = {}    # (y, x) -> the ramp a petal's tip is painted in
        self.spots = {}   # (y, x) -> a fleck's colour on a petal

    def petal(self, base, angle, length, width, ramp, kind="oval", shade=0.0, vein=0.12, curl=0.0, notch=False, tip=None, spots=None):
        """A petal from base toward angle (degrees, 0 to the right, -90 up the screen)."""
        a = math.radians(angle)
        d = np.array([math.cos(a), math.sin(a)])
        p = np.array([-d[1], d[0]])
        idx = len(self.ramps)
        self.ramps.append(ramp)
        bx, by = base
        reach = int(length + width) + 2
        for y in range(int(by - reach), int(by + reach) + 1):
            for x in range(int(bx - reach), int(bx + reach) + 1):
                if not (0 <= x < self.w and 0 <= y < self.h):
                    continue
                q = np.array([x + 0.5 - bx, y + 0.5 - by])
                v = float(q @ d) / length
                u = float(q @ p) / (width / 2)
                if not (0 <= v <= 1):
                    continue
                pr = profile(kind, v)
                if pr <= 0.05 or abs(u) > pr:
                    continue
                if notch and v > 0.86 and abs(u) < 0.3:
                    continue
                nu = u / pr
                # Cel shading: the half of the petal whose side faces the light is lit, the other in shade; lighter
                # toward the tip, darker into the heart; a vein of light down its middle.
                side = float(p @ L2) * (1 if nu > 0 else -1)
                t = 0.55 + 0.22 * (1 if side > 0 else -1) * min(1.0, abs(nu) * 2.2) + 0.18 * (v - 0.5) + shade
                t += curl * max(0.0, v - 0.7) * 0.8
                if abs(nu) < 0.2 and 0.25 < v < 0.8:
                    t += vein
                if v < 0.22:
                    t -= 0.2
                self.owner[y, x] = idx
                self.tone[y, x] = t
                self.tips.pop((y, x), None)
                self.spots.pop((y, x), None)
                if tip is not None and v > 0.55:
                    self.tips[(y, x)] = tip
                if spots is not None and h(x, y, idx * 13 + 1) < 0.22 and abs(nu) < 0.7 and 0.3 < v < 0.8:
                    self.spots[(y, x)] = spots

    def disc(self, cx, cy, rx, ry, ramp, shade=0.0, dome=1.0):
        """A round body seen from above and the south: a bud, a pod, a heart."""
        idx = len(self.ramps)
        self.ramps.append(ramp)
        for y in range(int(cy - ry) - 1, int(cy + ry) + 2):
            for x in range(int(cx - rx) - 1, int(cx + rx) + 2):
                u, v = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
                r2 = u * u + v * v
                if r2 > 1 or not (0 <= x < self.w and 0 <= y < self.h):
                    continue
                n3 = np.array([u * dome, v * dome, math.sqrt(max(0.05, 1 - r2 * dome * dome))])
                n3 /= np.linalg.norm(n3)
                t = 0.2 + 0.8 * max(0.0, float(n3 @ L3)) + shade
                self.tips.pop((y, x), None)
                self.spots.pop((y, x), None)
                self.owner[y, x] = idx
                self.tone[y, x] = t

    def put(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.colour[(int(y), int(x))] = c

    def onto(self, cv):
        """Quantizes the tones into each shape's ramp, darkens a petal along the edge of the one in front of it, lights
        the outline where it faces up or left and takes it down where it faces down or right; then the fixed colours."""
        own = self.owner
        tone = np.clip(self.tone, 0, 0.999)
        idx = np.zeros(own.shape, dtype=int)
        for y in range(self.h):
            for x in range(self.w):
                o = own[y, x]
                if o < 0:
                    continue
                n = len(self.ramps[o])
                k = int(tone[y, x] * n)
                up = y == 0 or own[y - 1, x] < 0
                left = x == 0 or own[y, x - 1] < 0
                down = y + 1 >= self.h or own[y + 1, x] < 0
                right = x + 1 >= self.w or own[y, x + 1] < 0
                behind = any(0 <= y + dy < self.h and 0 <= x + dx < self.w and own[y + dy, x + dx] > o
                             for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
                if behind:
                    k -= 1
                if down or right:
                    k -= 1
                elif up or left:
                    k += 1
                idx[y, x] = max(0, min(n - 1, k))
                ramp = self.tips.get((y, x), self.ramps[o])
                cv.put(x, y, ramp[min(len(ramp) - 1, idx[y, x])])
        for (y, x), c in list(self.spots.items()) + list(self.colour.items()):
            cv.put(x, y, c)


# ------------------------------------------------------------------------------------------------------------ stem

def stem(cv, x0, y0, x1, y1, bend=0.0, leaves=(), seed=0):
    """A stem from the foot (x0, y0) up to the bloom (x1, y1), bowed by `bend`, lit on its left; and leaves off it, each
    (at, side, length, rise): a pointed leaf with a darker midrib, lit on its upper side."""
    n = max(1, int(abs(y1 - y0)))
    pts = []
    for i in range(n + 1):
        t = i / n
        x = x0 + (x1 - x0) * t + bend * math.sin(math.pi * t)
        y = y0 + (y1 - y0) * t
        pts.append((x, y))
        cv.put(x, y, LEAF[1] if i % 4 else LEAF[3])
    for at, side, length, rise in leaves:
        bx, by = pts[min(len(pts) - 1, int(at * n))]
        leaf(cv, bx, by, side, length, rise, seed + int(at * 10))
    return pts


def leaf(cv, bx, by, side, length, rise, seed):
    a = math.radians(-rise if side > 0 else 180 + rise)
    d = np.array([math.cos(a), math.sin(a)])
    p = np.array([-d[1], d[0]])
    width = max(3.0, length * 0.62)
    for y in range(int(by - length - 3), int(by + length + 3)):
        for x in range(int(bx - length - 3), int(bx + length + 3)):
            q = np.array([x + 0.5 - bx, y + 0.5 - by])
            v = float(q @ d) / length
            u = float(q @ p) / (width / 2)
            if not (0 <= v <= 1):
                continue
            pr = math.sin(math.pi * min(1.0, v * 1.1)) ** 0.8 * (1 - 0.25 * v)
            if abs(u) > pr or pr < 0.1:
                continue
            upper = (p[1] * u) < 0  # the half of the leaf that faces up the screen
            t = 2 if upper else 1
            if abs(u / pr) < 0.2 and 0.15 < v < 0.85:
                t = 0 if not upper else 1
            if abs(u / pr) > 0.7:
                t = 4 if upper else 0
            cv.put(x, y, LEAF[max(0, min(4, t))])


# ------------------------------------------------------------------------------------------------------------ species

WHITE = np.array([252, 250, 240])


def glint(b, x, y):
    b.put(x, y, WHITE)


def sparkle(cv, x, y, c):
    """A four-pointed glint off the flower: its magic, a pixel and its four neighbours."""
    for dx, dy in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
        cv.put(x + dx, y + dy, c if (dx, dy) != (0, 0) else WHITE)


def star_petals(b, cx, cy, n, length, width, ramp, kind="lens", turn=-90, squash=0.8, shade_back=-0.15, **kw):  # kw: tip, curl, vein
    """n petals round a heart, seen a little from the south: the back ones (pointing up) laid first and shaded."""
    order = sorted(range(n), key=lambda i: math.sin(math.radians(turn + 360 * i / n)))
    for i in order:
        a = turn + 360 * i / n
        dy = math.sin(math.radians(a))
        # squash: a petal pointing up or down the screen is foreshortened
        ln = length * (1 - (1 - squash) * abs(dy))
        b.petal((cx, cy), a, ln, width, ramp, kind=kind, shade=shade_back if dy < -0.3 else 0.0, **kw)


def heart(b, cx, cy, r, ramp, ry=None):
    b.disc(cx, cy, r, ry or r * 0.85, ramp)


def arch(cv, x0, y0, x1, y1, height):
    """A stem from the foot up and over to hang a bloom at (x1, y1): rising at x0, curving over in an arc to x1, then down
    a pixel or two to the bloom."""
    top = y1 - height
    r = abs(x1 - x0) / 2
    mid = (x0 + x1) / 2
    for y in range(y0, int(top + r) - 1, -1):
        cv.put(x0, y, LEAF[1] if (y0 - y) % 4 else LEAF[3])
    for k in range(13):
        a = math.pi - math.pi * k / 12
        x, y = mid + math.cos(a) * r, top + r - math.sin(a) * r * 1.1
        cv.put(int(round(x)), int(round(y)), LEAF[3] if k < 6 else LEAF[1])
    for y in range(int(top + r) + 1, y1):
        cv.put(x1, y, LEAF[1])


def round_body(b, cx, cy, rx, ry, ramp, ribs=0, shade=0.0):
    """A pod, a bud or a bell's body: a disc, ribbed down its length by darker lines when asked."""
    b.disc(cx, cy, rx, ry, ramp, shade=shade)
    for k in range(1, ribs + 1):
        rx_k = -rx + 2 * rx * k / (ribs + 1)
        for y in range(int(cy - ry) + 1, int(cy + ry)):
            v = (y + 0.5 - cy) / ry
            x = int(round(cx + rx_k * math.sqrt(max(0.0, 1 - v * v))))
            if 0 <= y < b.h and 0 <= x < b.w and b.owner[y, x] >= 0:
                b.tone[y, x] -= 0.22


VARIANT = 0  # export_foliage.py draws each species a few ways: its leaves and the turf at its foot differ


def varied(leaves):
    """The leaves of a species as VARIANT draws them: longer or shorter, steeper or flatter, higher or lower, sides swapped."""
    if VARIANT == 0:
        return leaves
    out = []
    for i, (at, side, length, rise) in enumerate(leaves):
        k = VARIANT * 7 + i * 3
        out.append((max(0.0, at + (h(k, 1, 51) - 0.5) * 0.2), -side if VARIANT % 2 else side,
                    max(5, length + int(h(k, 2, 52) * 3) - 1), max(5, rise + int((h(k, 3, 53) - 0.5) * 24))))
    return out


def species():
    out = []

    def make(name, fn, leaves=((0.05, -1, 8, 26), (0.2, 1, 7, 36)), stem_top=FOOT - 8, bend=0.0, hang=False):
        t = Thing(name)
        cv = t.obj
        leaves = varied(leaves)
        if not hang:
            stem(cv, CX, FOOT, CX, stem_top, bend=bend, leaves=leaves)
        else:
            for at, side, length, rise in leaves:
                leaf(cv, CX - 3, FOOT - int(at * 10), side, length, rise, 0)
        fn(cv)
        out.append(f.settle(t, 900 + len(out) * 13 + VARIANT * 101, dirt=0.15, pebbles=0, front=0.8, sides=2, specks=1, ground_only=True))

    gold = hramp(46, 0.95, 0.42, 0.93)

    # 1 Moonbell: a pale bell hung from a stem that arches over, its lip lit, its clapper a bead of light.
    def moonbell(cv):
        ramp = hramp(200, 0.6, 0.30, 0.92)
        arch(cv, CX - 4, FOOT, CX + 2, FOOT - 17, 4)
        b = Bloom()
        bx, top = CX + 2, FOOT - 17
        idx = len(b.ramps)
        b.ramps.append(ramp)
        for y in range(top, top + 12):
            k = (y - top) / 11
            half = 3.6 * math.sqrt(min(1.0, k * 3.2 + 0.08)) + 1.3 * k + (1.4 if y == top + 11 else 0.6 if y == top + 10 else 0)
            for x in range(int(bx - half - 1), int(bx + half + 2)):
                u = (x + 0.5 - bx) / half
                if abs(u) > 1:
                    continue
                b.owner[y, x] = idx
                b.tone[y, x] = 0.55 - 0.32 * u + (0.22 if y == top + 11 else 0) - 0.1 * k
        b.onto(cv)
        for x in range(int(bx - 4), int(bx + 5)):
            cv.put(x, top + 12, ramp[0])  # its mouth, dark inside
        cv.put(bx, top + 12, hramp(55, 0.9, 0.6, 0.97)[3])
        cv.put(bx, top + 13, WHITE)

    make("moonbell", moonbell, hang=True, leaves=((0.0, -1, 6, 25), (0.1, 1, 6, 40)))

    # 2 Emberlily: six narrow petals flaring up and curling back, red at the heart and gold at the tips, long stamens.
    def emberlily(cv):
        b = Bloom()
        cy = FOOT - 9
        red, fire = hramp(8, 0.85, 0.25, 0.62, lean=20), hramp(32, 0.97, 0.45, 0.9, lean=30)
        for a, ln, sh in ((-90, 9, -0.12), (-128, 9, -0.06), (-52, 9, -0.1), (-165, 8, 0.0), (-15, 8, -0.05), (-200, 6, 0.0)):
            b.petal((CX, cy), a, ln, 4.0, red, kind="lens", shade=sh, curl=0.5, tip=fire)
        b.onto(cv)
        for dx, dy in ((-2, -7), (0, -9), (2, -7), (3, -5)):
            n = abs(dy)
            for k in range(1, n):
                cv.put(CX + dx * k / n, cy - k, gold[1])
            cv.put(CX + dx, cy + dy, gold[4])

    make("emberlily", emberlily, stem_top=FOOT - 8)

    # 3 Starbloom: a white star of five pointed petals round a heart of gold.
    def starbloom(cv):
        b = Bloom()
        cy = FOOT - 13
        star_petals(b, CX, cy, 5, 8.0, 5.0, hramp(228, 0.32, 0.45, 0.97, lean=18), kind="lens")
        heart(b, CX, cy, 2.3, gold)
        b.onto(cv)
        cv.put(CX - 4, cy - 3, WHITE)

    make("starbloom", starbloom, stem_top=FOOT - 12)

    # 4 Duskrose: a rose, broad petals cupped round a spiral, plum in its depths and pink at its lips.
    def duskrose(cv):
        b = Bloom()
        cy = FOOT - 13
        ramp = hramp(338, 0.68, 0.24, 0.84)
        for a in (215, 270, 325):
            b.petal((CX, cy + 1), a, 6.5, 7.5, ramp, kind="round", shade=-0.12)
        for a in (160, 20, 110, 70):
            b.petal((CX, cy), a, 6.0, 7.0, ramp, kind="round", shade=0.05)
        b.disc(CX, cy - 0.5, 3.6, 3.0, ramp, shade=0.1)
        b.onto(cv)
        # the spiral of the inner petals: a line of shade winding in
        for k in range(18):
            a = math.radians(200 + k * 26)
            r = 3.2 - k * 0.16
            cv.put(int(round(CX + math.cos(a) * r)), int(round(cy - 0.5 + math.sin(a) * r * 0.8)), ramp[1])
        cv.put(CX - 2, cy - 3, ramp[4])

    make("duskrose", duskrose, stem_top=FOOT - 10, leaves=((0.1, -1, 7, 25), (0.35, 1, 6, 20)))

    # 5 Frostcup: a tulip of ice, three petals cupped round a dark inside, frost-white at their tips.
    def frostcup(cv):
        b = Bloom()
        base = FOOT - 8
        ice = hramp(192, 0.62, 0.30, 0.90, lean=22)
        b.petal((CX, base), -90, 12, 8.0, ice, kind="spoon", shade=-0.22, vein=0.0)
        b.petal((CX - 1, base), -97, 11, 6.0, ice, kind="spoon", shade=0.0)
        b.petal((CX + 1, base), -83, 11, 6.0, ice, kind="spoon", shade=-0.08)
        b.onto(cv)
        for x, y in ((CX, base - 11), (CX - 1, base - 10), (CX + 1, base - 10)):
            cv.put(x, y, ice[0])

    make("frostcup", frostcup, stem_top=FOOT - 8, leaves=((0.0, -1, 8, 58), (0.05, 1, 8, 62)))

    # 6 Sunburst: a ring of narrow golden petals round a broad heart of amber.
    def sunburst(cv):
        b = Bloom()
        cy = FOOT - 13
        star_petals(b, CX, cy, 12, 7.0, 2.8, hramp(44, 0.95, 0.40, 0.9), kind="lens", turn=-75)
        # its heart a soft brown, no specks on it (the owner, 19 December 2026, 19:47: "sunflower middle more brown without
        # red dots")
        heart(b, CX, cy, 3.3, hramp(30, 0.42, 0.16, 0.46, lean=6))
        b.onto(cv)

    make("sunburst", sunburst, stem_top=FOOT - 10)

    # 7 Twinwing: two broad petals spread like a moth's wings, teal with bright flecks, two small ones under.
    def twinwing(cv):
        b = Bloom()
        cy = FOOT - 12
        teal = hramp(176, 0.7, 0.25, 0.85)
        for a, ln, wd, sh in ((150, 4.5, 4.0, 0.0), (30, 4.5, 4.0, -0.08)):
            b.petal((CX, cy), a, ln, wd, teal, kind="round", shade=sh)
        b.petal((CX, cy), -150, 7.5, 7.0, teal, kind="round", shade=0.04, spots=hramp(60, 0.9, 0.7, 0.95)[2])
        b.petal((CX, cy), -30, 7.5, 7.0, teal, kind="round", shade=-0.08, spots=hramp(60, 0.9, 0.7, 0.95)[2])
        b.disc(CX, cy, 1.4, 2.6, hramp(280, 0.6, 0.2, 0.6))
        b.onto(cv)

    make("twinwing", twinwing, stem_top=FOOT - 11)

    # 8 Bloodthorn: a burst of sharp crimson petals, dark at the heart, pale where they point.
    def bloodthorn(cv):
        b = Bloom()
        cy = FOOT - 12
        crimson = hramp(352, 0.75, 0.18, 0.62, lean=22)
        star_petals(b, CX, cy, 8, 8.0, 3.0, crimson, kind="blade", turn=-90, tip=hramp(355, 0.6, 0.45, 0.85))
        heart(b, CX, cy, 1.8, hramp(300, 0.4, 0.12, 0.35))
        b.onto(cv)

    make("bloodthorn", bloodthorn, stem_top=FOOT - 10, leaves=((0.05, -1, 7, 20), (0.25, 1, 6, 30)))

    # 9 Lanternflower: a paper lantern hung from an arching stem, ribbed, glowing amber from within.
    def lanternflower(cv):
        arch(cv, CX - 4, FOOT, CX + 2, FOOT - 15, 4)
        b = Bloom()
        lamp = hramp(26, 0.95, 0.32, 0.88)
        round_body(b, CX + 2, FOOT - 9.5, 5.0, 5.6, lamp, ribs=3)
        b.onto(cv)
        for dx in (-1, 0, 1):
            cv.put(CX + 2 + dx, FOOT - 15, LEAF[3 if dx < 1 else 2])  # its cap
        cv.put(CX + 1, FOOT - 11, hramp(50, 0.9, 0.7, 0.97)[4])
        cv.put(CX + 2, FOOT - 4, lamp[1])

    make("lanternflower", lanternflower, hang=True, leaves=((0.0, -1, 6, 25), (0.1, 1, 7, 35)))

    # 10 Veilorchid: three slender sepals, two round petals and a broad lip, magenta, the lip pale and freckled.
    def veilorchid(cv):
        b = Bloom()
        cy = FOOT - 13
        mag, lip = hramp(318, 0.7, 0.30, 0.84), hramp(328, 0.6, 0.42, 0.92)
        for a, ln in ((-90, 8.5), (-160, 7.5), (-20, 7.5)):
            b.petal((CX, cy), a, ln, 3.8, mag, kind="lens", shade=-0.1)
        for a in (-148, -32):
            b.petal((CX, cy), a, 6.0, 5.6, mag, kind="round", shade=0.04)
        b.petal((CX, cy + 1), 90, 5.5, 7.4, lip, kind="round", shade=0.02, vein=0.0, spots=hramp(318, 0.7, 0.25, 0.55)[1])
        b.disc(CX, cy, 1.3, 1.8, gold)
        b.onto(cv)

    make("veilorchid", veilorchid, stem_top=FOOT - 11)

    # 11 Crownbloom: a golden cup of five pointed petals, standing like a crown.
    def crownbloom(cv):
        b = Bloom()
        base = FOOT - 8
        ramp = hramp(42, 0.9, 0.30, 0.92)
        for a, ln, sh in ((-90, 12, -0.18), (-116, 10.5, -0.1), (-64, 10.5, -0.16), (-138, 8, -0.05), (-42, 8, -0.12)):
            b.petal((CX, base - 1), a, ln, 3.4, ramp, kind="lens", shade=sh)
        b.disc(CX, base - 4, 5.2, 4.2, ramp, shade=0.05)
        b.onto(cv)
        for x in range(CX - 3, CX + 4):
            if abs(x - CX) < 3:
                cv.put(x, base - 8, ramp[1])  # its rim, the dark inside behind it
        cv.put(CX - 3, base - 5, WHITE)

    make("crownbloom", crownbloom, stem_top=FOOT - 8)

    # 12 Nightshade: five violet petals swept back from a bright cone, a star turned down.
    def nightshade(cv):
        b = Bloom()
        cy = FOOT - 13
        violet = hramp(272, 0.62, 0.22, 0.8)
        star_petals(b, CX, cy, 5, 7.5, 4.4, violet, kind="lens", turn=-90 + 36, squash=0.7)
        b.petal((CX, cy - 1), 90, 4.5, 2.6, gold, kind="lens", shade=0.05)
        b.onto(cv)

    make("nightshade", nightshade, stem_top=FOOT - 11)

    # 13 Skyiris: three petals standing and two falling, blue-violet, a stripe of gold down each fall.
    def skyiris(cv):
        b = Bloom()
        cy = FOOT - 11
        blue = hramp(238, 0.65, 0.28, 0.86)
        for a, ln in ((-90, 9.0), (-118, 7.5), (-62, 7.5)):
            b.petal((CX, cy), a, ln, 4.6, blue, kind="spoon", shade=-0.08)
        for a in (150, 30):
            b.petal((CX, cy), a, 7.0, 5.4, blue, kind="round", shade=0.05, vein=0.0)
        b.onto(cv)
        for side in (-1, 1):
            for k in range(1, 5):
                cv.put(CX + side * k, cy + int(k * 0.55), gold[3] if k < 3 else gold[1])

    make("skyiris", skyiris, stem_top=FOOT - 10)

    # 14 Cinderpoppy: broad scarlet petals round a dark heart ringed with pale stamens.
    def cinderpoppy(cv):
        b = Bloom()
        cy = FOOT - 12
        scarlet = hramp(4, 0.88, 0.28, 0.72)
        for a in (-140, -90, -40):
            b.petal((CX, cy), a, 6.2, 7.2, scarlet, kind="round", shade=-0.12)
        for a in (160, 20, 90):
            b.petal((CX, cy), a, 5.6, 7.0, scarlet, kind="round", shade=0.06)
        heart(b, CX, cy, 2.3, hramp(290, 0.35, 0.10, 0.32))
        b.onto(cv)
        for k in range(8):
            a = k * math.pi / 4
            cv.put(int(round(CX + math.cos(a) * 2.6)), int(round(cy + math.sin(a) * 2.1)), hramp(50, 0.6, 0.6, 0.95)[3])

    make("cinderpoppy", cinderpoppy, stem_top=FOOT - 9)

    # 15 Dewbud: a closed bud, coral, cupped in green, a bead of dew on it that holds the light.
    def dewbud(cv):
        b = Bloom()
        base = FOOT - 8
        coral = hramp(12, 0.75, 0.32, 0.86)
        b.petal((CX, base), -90, 11, 8.0, coral, kind="lens", shade=0.02)
        b.petal((CX, base), -82, 10, 5.0, coral, kind="lens", shade=-0.1)
        for a in (-125, -55):
            b.petal((CX, base + 1), a, 5.0, 3.0, LEAF, kind="lens", shade=0.0)
        b.onto(cv)
        dew = hramp(185, 0.7, 0.55, 0.97)
        for (dx, dy), c in (((-2, -8), dew[2]), ((-1, -8), dew[3]), ((-2, -7), dew[1]), ((-1, -7), WHITE)):
            cv.put(CX + dx, base + dy, c)

    make("dewbud", dewbud, stem_top=FOOT - 8)

    # 16 Thistlestar: a crown of fine magenta threads over a green cup of little spines.
    def thistlestar(cv):
        b = Bloom()
        cy = FOOT - 11
        threads = hramp(300, 0.65, 0.35, 0.88)
        for k in range(11):
            a = -165 + k * 15
            b.petal((CX, cy - 1), a, 7.0 - abs(k - 5) * 0.25, 1.9, threads, kind="blade", shade=-0.05 if k % 2 else 0.05, vein=0.0)
        round_body(b, CX, cy + 1.5, 3.0, 2.6, LEAF)
        b.onto(cv)
        for dx in (-3, -1, 1, 3):
            cv.put(CX + dx, cy + 4, LEAF[1])

    make("thistlestar", thistlestar, stem_top=FOOT - 8)

    # 17 Pearlpod: a shell of lavender opened in two, a pearl of light in it.
    def pearlpod(cv):
        b = Bloom()
        cy = FOOT - 11
        shell = hramp(262, 0.45, 0.30, 0.86)
        b.petal((CX, cy + 2), -152, 7.5, 7.5, shell, kind="round", shade=0.04)
        b.petal((CX, cy + 2), -28, 7.5, 7.5, shell, kind="round", shade=-0.08)
        b.disc(CX, cy - 0.5, 2.6, 2.4, hramp(200, 0.2, 0.62, 0.98))
        b.onto(cv)
        cv.put(CX - 1, cy - 2, WHITE)

    make("pearlpod", pearlpod, stem_top=FOOT - 9)

    # 18 Aurora lotus: two rings of pointed petals, cool aqua at their bases and pink at their tips.
    def auroralotus(cv):
        b = Bloom()
        base = FOOT - 9
        aqua, pink = hramp(178, 0.6, 0.35, 0.9), hramp(330, 0.7, 0.45, 0.92)
        for a in (-90, -125, -55, -160, -20):
            b.petal((CX, base), a, 8.5, 4.4, aqua, kind="lens", shade=-0.12, tip=pink)
        for a in (-108, -72, -145, -35):
            b.petal((CX, base + 1), a, 6.5, 4.4, aqua, kind="lens", shade=0.05, tip=pink)
        b.onto(cv)

    make("auroralotus", auroralotus, stem_top=FOOT - 8, leaves=((0.0, -1, 8, 10), (0.0, 1, 8, 10)))

    # 19 Trumpetvine: one long trumpet tipped up and out, cream at its flared mouth, its throat warm.
    def trumpetvine(cv):
        b = Bloom()
        base = FOOT - 7
        cream, throat = hramp(48, 0.65, 0.42, 0.95), hramp(24, 0.9, 0.35, 0.78)
        b.petal((CX, base), -84, 10, 4.6, cream, kind="spoon", shade=-0.04, vein=0.08)
        b.disc(CX + 1, base - 10, 5.0, 2.8, cream, shade=0.1)
        b.disc(CX + 1.3, base - 10, 2.8, 1.5, throat, shade=-0.3)
        b.onto(cv)
        for dx in (-4, 0, 4):  # the notches between its lobes
            cv.put(CX + 1 + dx, base - 13 + (0 if dx else 1), cream[1])
        cv.put(CX - 2, base - 11, WHITE)

    make("trumpetvine", trumpetvine, stem_top=FOOT - 7)

    # 20 Wishpuff: a globe of silver seeds, rayed, that shines.
    def wishpuff(cv):
        b = Bloom()
        cy = FOOT - 13
        silver = hramp(210, 0.18, 0.5, 0.98)
        b.disc(CX, cy, 5.6, 5.4, silver, dome=0.8)
        b.onto(cv)
        for k in range(12):
            a = k * math.pi / 6 + 0.2
            for r in (6.5, 7.2):
                cv.put(int(round(CX + math.cos(a) * r)), int(round(cy + math.sin(a) * r * 0.95)), silver[3] if k < 6 else silver[2])
        cv.put(CX - 2, cy - 2, WHITE)

    make("wishpuff", wishpuff, stem_top=FOOT - 8)

    # 21, 22: the starbloom smaller, for the owner to set beside it (19 December 2026, 15:25: "For the white flowers, can we
    # try making a smaller variant of them as well? Just so I can compare"): its petals shorter and narrower, its heart
    # smaller, its stalk shorter, its leaves a little smaller.
    def smaller_star(length, width, heart_r, lift, glint, ramp=None):
        def draw(cv):
            b = Bloom()
            cy = FOOT - lift
            star_petals(b, CX, cy, 5, length, width, ramp or hramp(228, 0.32, 0.45, 0.97, lean=18), kind="lens")
            heart(b, CX, cy, heart_r, gold)
            b.onto(cv)
            cv.put(CX - glint, cy - glint + 1, WHITE)
        return draw

    make("starbloom-medium", smaller_star(6.6, 4.3, 1.9, 11, 3), stem_top=FOOT - 10, leaves=((0.05, -1, 7, 26), (0.2, 1, 6, 36)))
    make("starbloom-small", smaller_star(5.2, 3.6, 1.5, 9, 2), stem_top=FOOT - 8, leaves=((0.05, -1, 6, 26), (0.25, 1, 5, 38)))
    # 23: the small one whitened (the owner, 15:33: "This smaller version is too dark it seems? Can we whiten it up a tad?"):
    # its shadows lighter and less violet, so that at this size, where most of a petal is its edge, it still reads white.
    # And lighter still (19:47: "make the white flower way lighter!"): its shadows nearly white, a cool grey at most.
    make("starbloom-small-white", smaller_star(5.2, 3.6, 1.5, 9, 2, ramp=hramp(215, 0.14, 0.80, 0.995, lean=6)),
         stem_top=FOOT - 8, leaves=((0.05, -1, 6, 26), (0.25, 1, 5, 38)))
    return out


# ------------------------------------------------------------------------------------------------------------ showing

def dark_ground(W, H):
    img = np.zeros((H, W, 3))
    for y in range(H):
        for x in range(W):
            n = lv.noise(x, y, 6, 77)
            img[y, x] = np.array([14, 22, 26]) + n * np.array([10, 16, 14])
    return img


def glow(img, t, ox, oy, strength=0.55):
    """The light's halo round a bloom, as the game would add it: soft, in the bloom's own lightest tone."""
    on = t.obj.on
    ys, xs = np.nonzero(on)
    top = ys.min()
    rows = ys < top + 12
    cx, cy = xs[rows].mean(), ys[rows].mean()
    cols = t.obj.rgb[on & (np.arange(f.CH)[:, None] < top + 12)]
    bright = cols[np.argsort(cols.sum(axis=1))[-max(1, len(cols) // 6):]].mean(axis=0)
    for y in range(img.shape[0]):
        for x in range(img.shape[1]):
            d = math.hypot(x - (ox + cx), (y - (oy + cy)) * 1.15)
            if d < 16:
                a = strength * (1 - d / 16) ** 2
                img[y, x] = img[y, x] + bright * a * 0.6


def sheet(things, folder, name, dark=False, scale=5):
    cols = 4 if len(things) == 8 else 5
    rows = (len(things) + cols - 1) // cols
    TOP, SHOWN = 16, 40
    W, H = cols * f.CW, rows * SHOWN
    img = dark_ground(W, H) if dark else f.grassed(W, H)
    for i, t in enumerate(things):
        ox, oy = (i % cols) * f.CW, (i // cols) * SHOWN - TOP
        if dark:
            glow(img, t, ox, oy)
            for y in range(f.CH):
                for x in range(f.CW):
                    if t.obj.on[y, x] and 0 <= oy + y < H:
                        img[oy + y, ox + x] = t.obj.rgb[y, x]
        else:
            f.lay(img, t, ox, oy, None)
            f.save(img[max(0, oy + TOP):oy + TOP + SHOWN, ox:ox + f.CW], 8, os.path.join(folder, f"{name}-{i + 1:02d}-{t.name}.png"))
    # numbers, as small marks in the corner of each cell: one dot a unit, a bar a five
    f.save(img, scale, os.path.join(folder, f"{name}.png"))


def zoom(things, folder, name):
    """Each bloom close: its tile and the one above, on grass, at eight times."""
    cols = 4 if len(things) == 8 else 5
    rows = (len(things) + cols - 1) // cols
    cw, ch = 28, 32
    img = f.grassed(cols * cw, rows * ch)
    for i, t in enumerate(things):
        ox, oy = (i % cols) * cw - 10, (i // cols) * ch - 16
        sub = f.grassed(f.CW, f.CH)
        f.lay(sub, t, 0, 0, None)
        img[(i // cols) * ch:(i // cols + 1) * ch, (i % cols) * cw:(i % cols + 1) * cw] = sub[16:16 + ch, 10:10 + cw]
    path = os.path.join(folder, f"{name}.png")
    f.save(img, 8, path)
    # Each one's number and working name, in its corner, for the owner to choose by.
    from PIL import Image, ImageDraw, ImageFont
    im = Image.open(path)
    draw = ImageDraw.Draw(im)
    try:
        font = ImageFont.load_default(size=20)
    except TypeError:
        font = ImageFont.load_default()
    for i, t in enumerate(things):
        x, y = (i % cols) * cw * 8 + 8, (i // cols) * ch * 8 + 6
        number = getattr(t, 'number', i + 1)
        label = f"{number}" if isinstance(number, str) else f"{number} {t.name}"
        draw.text((x + 2, y + 2), label, fill=(10, 30, 14), font=font)
        draw.text((x, y), label, fill=(250, 248, 236), font=font)
    im.save(path)


# The owner's choice of the twenty (19 December 2026, 14:45): "of these, i like: 3 6 8 9 10 12 15 18", and "Remove the
# weird flying particles around them!" (the glints off the blooms are gone from every species).
CHOSEN = [3, 6, 8, 9, 10, 12, 15, 18]


def sizes(folder):
    """The starbloom at its three sizes: close, each labelled, and a patch of five of each on the meadow at game size, each
    flower of a patch drawn a way of its own as the game's are."""
    global VARIANT
    names = ["starbloom", "starbloom-small", "starbloom-small-white"]
    ways = []
    for v in range(4):
        VARIANT = v
        made = {t.name: t for t in species()}
        ways.append([made[n] for n in names])
    VARIANT = 0
    for i, t in enumerate(ways[0]):
        t.number = ["large", "small", "small whiter"][i]
    zoom(ways[0], folder, "starbloom-sizes")
    # a patch of five of each, two tiles apart from the next patch, on grass
    W, H = 3 * 5 * f.TILE, 4 * f.TILE
    img = f.grassed(W, H)
    spots = [(0, 0), (1, 0), (2, 1), (0, 1), (1, 2)]
    for k in range(3):
        for j, (tx, ty) in enumerate(sorted(spots, key=lambda p: p[1])):
            t = ways[(j + k) % 4][k]
            ox = k * 5 * f.TILE + (tx + 1) * f.TILE - f.TILE_X
            oy = ty * f.TILE - f.TILE_Y + f.TILE // 2
            f.lay(img, t, ox, oy, None)
    f.save(img, 6, os.path.join(folder, "starbloom-patches.png"))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    every = species()
    for i, t in enumerate(every):
        t.number = i + 1
    zoom(every, folder, "zoom-all")
    things = [every[n - 1] for n in CHOSEN]
    zoom(things, folder, "zoom")
    sheet(things, folder, "flowers")
    sizes(folder)
    sheet(things, folder, "flowers-dark", dark=True)
    print(f"look_flowers: {len(things)} species")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "flowers"))
