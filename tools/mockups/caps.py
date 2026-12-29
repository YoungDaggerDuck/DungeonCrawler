#!/usr/bin/env python3
"""
The great glowcaps (milestone 29; the owner, 30 December 2026: "Big mushroom looks really bad! Can be improved drastically! Make all over… 3d much better"). Painted a pixel at a time, each by where it lies on a round thing: a cap like a bell with a rolled rim, spots that stand up out of it, gills that shine under it and throw their light
down a thick stalk, threads of light that hang from the rim. Three sorts: the great one, a tall one, and the low broad one that throws one into the air. Each also as it is with its dust shaken out.

    python3 -W ignore tools/mockups/caps.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from brush import field  # noqa: E402
from kit import Sheet  # noqa: E402


def tones(s): return np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in s.split()], float)


CAP = tones("#172550 #1b3a6e #1f5a88 #2580a0 #36a8b2 #62cfc2 #a4eed6 #eafff2")
CORAL = tones("#4a1c40 #7c2a50 #b2405c #de6266 #f68e7c #fcbc9e #ffe0c4 #fff4e2")          # what throws one is of another colour than what only shines
CREAM = tones("#c87a72 #f2b49a #ffe2c4 #fff8ea #fff8ea")
SPOT = tones("#3f9fae #7fdcc8 #c4f8dc #fbfff0 #fbfff0")
GILLS = tones("#1c6a86 #2f9cae #5fd4cc #a6f6e2 #eafff4")
STEM = tones("#262f56 #394a74 #55708f #7c9aa8 #a9c4c0 #d3e6d6 #f3fae8")
MOSS = tones("#1c3a2c #28563a #3a7a44 #58a04c #86c65a")
DIMCAP = tones("#141c36 #1a2a48 #20405c #2a566e #3a6e80 #548a92 #7ca8a6 #a8c6be")
DIMSPOT = tones("#38606e #4e7e88 #6e9ca0 #94b8b4 #94b8b4")
DIMGILLS = tones("#182a40 #20384e #2c4c60 #3c6072 #507686")
DIMSTEM = tones("#1e2542 #2c3858 #42566e #5e7684 #7e9698 #a0b2ac #c0ccc0")


class Canvas:
    def __init__(self, w, h, ox, oy):
        self.s = Sheet(w, h, ox, oy); self.s.lit = np.zeros((h, w), bool); r, c = np.mgrid[0:h, 0:w]; self.X, self.Y = c - ox + 0.5, r - oy + 0.5

    def put(self, m, ramp, tone, lit=None):
        """Tones, whole ones, on the pixels of a mask."""
        s = self.s; t = np.clip(np.round(tone), 0, len(ramp) - 1).astype(int); t = np.broadcast_to(t, m.shape); s.on |= m; s.rgb[m] = ramp[t[m]]
        s.lit[m] = False
        if lit is not None: s.lit[m] = np.broadcast_to(lit, m.shape)[m]


def bell(v, cx, rim, rx, tall, drop, ramp, spots, spot_ramp, seed=0, peak=0.0, shines=True, rolled=True):
    """The outside of a cap: `rim` the height of its rim's middle above the foot, `rx` half its breadth, `tall` how high it stands over the rim, `drop` how far the rim comes down before it."""
    X, Y = v.X - cx, v.Y + rim; u = np.clip(X / rx, -0.9999, 0.9999); inside = np.abs(X) < rx
    wave = 0.9 * np.sin(np.arccos(u) * 5 + seed) + 0.5 * np.sin(np.arccos(u) * 9 + 2 * seed)
    top = -tall * (1 - np.abs(u) ** 2.35) ** 0.58 * (1 + peak * np.exp(-(u / 0.16) ** 2)); low = drop * np.sqrt(1 - u ** 2) + wave * (1 - np.abs(u) ** 6)
    m = inside & (Y >= top) & (Y <= low); f = np.clip((Y - top) / np.maximum(1e-3, low - top), 0, 1)
    # How it is turned there: aside by where it lies across, toward us the nearer it is to the rim.
    ang = f ** 0.86 * 1.48; nx = u * np.sin(np.clip(ang + 0.30, 0, 1.57)) ; ny = np.sin(ang) * np.sqrt(np.clip(1 - nx ** 2, 0, 1)); nz = np.sqrt(np.clip(1 - nx ** 2 - ny ** 2, 0, 1))
    light = -0.56 * nx - 0.10 * ny + 0.80 * nz; t = 1.0 + 5.4 * np.clip(light, 0, 1) ** 1.15 + 0.35 * (field(X + 60, Y + 80 + 9 * seed, 7.5, 3 + seed) - 0.5) + (0.0 if shines else -0.3)
    t = t - 1.1 * np.clip((nx - 0.55) * 2.2, 0, 1); v.put(m, ramp, t)
    # Its rim, rolled over: a light line along it, dark under that.
    if rolled:
        lip = m & (Y > low - 2.2); v.put(lip, ramp, np.clip(5.6 - 3.0 * np.clip(u, 0, 1) - 0.8 * (np.abs(u) > 0.9), 1, 7) + (0 if shines else -0.8), shines); v.put(m & (Y > low - 3.2) & (Y <= low - 2.2), ramp, 2.2 - 1.2 * np.clip(u, 0, 1))
    # Spots that stand up out of it, flattened by where they lie.
    for (a, b, r) in spots:
        sx = a * rx; at = np.argmin(np.abs(X[0] - sx)); y0 = top[0, at] + b * (low[0, at] - top[0, at]); b_ang = b ** 0.86 * 1.48; wide = r * np.cos(np.arcsin(np.clip(a * np.sin(min(1.57, b_ang + 0.3)), -0.97, 0.97))); high = r * (0.42 + 0.56 * np.sin(b_ang * 0.9 + 0.45))
        d = np.hypot((X - sx) / max(0.9, wide), (Y - y0) / max(0.9, high)); on = m & (d < 1); edge = m & (d >= 1) & (np.hypot((X - sx - 0.9) / max(0.9, wide), (Y - y0 - 1.0) / max(0.9, high)) < 1)
        v.put(edge, ramp, 1.6 if a > 0.3 else 2.4); lx = (X - sx) / max(0.9, wide) + (Y - y0) / max(0.9, high); v.put(on, spot_ramp, np.where(lx < -0.35, 3, np.where(lx < 0.65, 2, 1)) - (a > 0.55), shines)
    return top, low, u, inside


def under(v, cx, rim, rx, low, drop, ramp, stem_half, shines=True):
    """What one sees of its gills below the rim: thin lines that run together toward the stalk, brightest there."""
    X, Y = v.X - cx, v.Y + rim; q = np.clip(X / (rx * 0.94), -0.9999, 0.9999); g = drop * 1.95 * np.sqrt(1 - q ** 2) - 0.5; m = (np.abs(X) < rx * 0.94) & (Y > low) & (Y <= g)
    a = np.arctan2((Y + 3.0) * 2.1, X); line = np.sin(a * 41) > 0.15; near = np.clip(1 - (np.abs(X) - stem_half) / (rx - stem_half), 0, 1); f = np.clip((Y - low) / np.maximum(1e-3, g - low), 0, 1)
    v.put(m, ramp, np.where(line, 1.4, 0.2) + 2.7 * near ** 1.2 * (0.55 + 0.45 * f) - 0.9 * (f < 0.18), shines)
    return g


def stalk(v, cx, bottom, top_, half, ramp, lean=0.0, glow=1.0, bulb=1.5, ring=None, seed=0):
    """A round stalk, broad at its foot and again under the cap; lit from the left, and from above by the gills."""
    X, Y = v.X, v.Y; h = -Y - bottom; H = top_ - bottom; f = np.clip(h / H, 0, 1); mid = cx + lean * np.sin(f * 2.6) ; w = half * (1 + (bulb - 1) * np.exp(-h / 5.0) + 0.42 * np.clip((f - 0.74) / 0.26, 0, 1) ** 1.6 + 0.05 * np.sin(h * 0.32 + seed))
    foot = np.sqrt(np.clip(1 - ((X - mid) / np.maximum(1, w)) ** 2, 0, 1)) * half * 0.42; m = (h > -foot) & (h < H) & (np.abs(X - mid) < w); n = (X - mid) / w
    fibre = np.sin((np.arcsin(np.clip(n, -1, 1)) * 7.5 + 0.5 * np.sin(h * 0.16 + seed)) * 2) > 0.90
    t = 1.3 + 3.2 * np.clip(0.62 - 0.72 * n - 0.30 * n ** 2, 0, 1) - 0.8 * fibre + 2.6 * glow * np.clip((f - 0.42) / 0.58, 0, 1) ** 1.5 - 0.9 * np.exp(-h / 3.0) * (n > -0.2)
    v.put(m, ramp, t, (f > 0.80) & (glow > 0))
    if ring:
        at, wide, deep = ring; Y2 = Y + bottom + at; q = np.clip((X - cx - lean * np.sin(at / H * 2.6)) / wide, -0.9999, 0.9999); inside = np.abs(X - cx - lean * np.sin(at / H * 2.6)) < wide; scallop = 1.1 * np.abs(np.sin(np.arccos(q) * 7)); hang = deep * np.sqrt(1 - q ** 2) + scallop
        v.put(inside & (Y2 > -deep * 0.5 * np.sqrt(1 - q ** 2)) & (Y2 < hang), ramp, np.where(Y2 > hang - 1.3, 5.4 - 2.2 * np.clip(q, 0, 1), 3.9 - 2.0 * np.clip(q + 0.1, 0, 1) - 0.6 * (np.sin(np.arccos(q) * 14) > 0.4)))
        v.put(m & (Y2 >= hang) & (Y2 < hang + 1.6), ramp, 1.0)


def threads(v, cx, rim, rx, low, drop, seed, shines, many=9, long_=(5, 15)):
    """Light that hangs from the rim in threads, a bead at the end of each."""
    if not shines: return
    rng = np.random.default_rng(seed)
    for k in range(many):
        u = -0.90 + 1.8 * (k + rng.uniform(0.2, 0.8)) / many; x = int(round(cx + u * rx)); y0 = -rim + drop * np.sqrt(1 - u ** 2) * (1.9 if abs(u) < 0.9 else 1.2) - 1; n = int(rng.integers(*long_)); c = v.s.ox + x
        if abs(x - cx) < 9: continue
        for j in range(n + 1):
            r = v.s.oy + int(y0) + j
            if 0 <= r < v.s.on.shape[0] and 0 <= c < v.s.on.shape[1] and (j % 3 != 1 or j > n - 2): v.s.on[r, c] = v.s.lit[r, c] = True; v.s.rgb[r, c] = GILLS[2 if j < n - 1 else 4]


def tuft(v, x, y, w, seed):
    """A little moss at its foot."""
    rng = np.random.default_rng(seed)
    for k in range(w):
        a = x - w / 2 + k; h = int(rng.integers(1, 4)); c = v.s.ox + int(a)
        for j in range(h + 1):
            r = v.s.oy + int(y) - j
            if 0 <= r < v.s.on.shape[0] and 0 <= c < v.s.on.shape[1]: v.s.on[r, c] = True; v.s.lit[r, c] = False; v.s.rgb[r, c] = MOSS[min(4, 1 + j + (k % 3 == 0))]


def one(v, cx, rim, rx, tall, drop, half, spots, seed, shines, lean=0.0, ring=None, foot=0.0, bulb=1.5, peak=0.0, hangs=0, of=None):
    cap, spot, gill, stem = of or ((CAP, SPOT, GILLS, STEM) if shines else (DIMCAP, DIMSPOT, DIMGILLS, DIMSTEM))
    X = v.X - cx; u = np.clip(X / rx, -0.9999, 0.9999); wave = 0.9 * np.sin(np.arccos(u) * 5 + seed) + 0.5 * np.sin(np.arccos(u) * 9 + 2 * seed); low = drop * np.sqrt(1 - u ** 2) + wave * (1 - np.abs(u) ** 6)
    under(v, cx, rim, rx, low, drop, gill, half * 1.3, shines); stalk(v, cx - lean, foot, rim - drop * 0.9, half, stem, lean, 1.0 if shines else 0.0, bulb, ring, seed)
    threads(v, cx, rim, rx, low, drop, 7 + seed, shines, hangs) if hangs else None
    bell(v, cx, rim, rx, tall, drop, cap, spots, spot, seed, peak, shines)


NEST = tones("#3a2430 #5e3c34 #8a5c3e #b88850 #dcb878 #f4e0a8")


def nest(v, x, y, full):
    """What some bird has built on top of it, where nobody comes: twigs, and in them an egg and something that shines; or nothing any more."""
    rows = ("....eEe..g...", "...eEEEe.Gg..", ".t.eEEEEegg.t", "tuteEEEeuutut", "utuutttuuttuu", ".uvuuvuuvuuv.", "..vv.vvvv.v..") if full else (".............", ".............", ".t..........t", "tut.vvvvv.tut", "utuutvvtuttuu", ".uvuuvuuvuuv.", "..vv.vvvv.v..")
    keys = dict(t=NEST[4], u=NEST[3], v=NEST[1], e=np.array([190, 214, 222.0]), E=np.array([238, 248, 244.0]), g=np.array([246, 198, 72.0]), G=np.array([255, 246, 190.0])); s = v.s
    for j, row in enumerate(rows):
        for i, ch in enumerate(row):
            r, c = s.oy + int(y) - 6 + j, s.ox + int(x) - 6 + i
            if ch != "." and 0 <= r < s.on.shape[0]: s.on[r, c] = True; s.rgb[r, c] = keys[ch]; s.lit[r, c] = ch in "Gg"


def great(k=0, shines=True, full=None):
    """The great one: more than five tiles broad, and as tall; small ones grow out of the ground at its foot. `full`: whether there is something yet in the nest on top of it."""
    v = Canvas(108, 116, 54, 108); side = 1 if k == 0 else -1
    # Behind it a tall young one, that leans away.
    one(v, 27 * side, 39, 13, 15, 3.4, 2.9, [(-0.42, 0.42, 2.6), (0.24, 0.24, 2.0), (0.42, 0.66, 2.2), (-0.10, 0.74, 1.9)], 3 + k, shines, lean=2.0 * side, foot=4, bulb=1.6)
    spots = [[(-0.58, 0.50, 5.4), (-0.20, 0.24, 4.2), (0.24, 0.40, 5.0), (0.02, 0.70, 4.0), (-0.36, 0.80, 3.0), (0.58, 0.62, 4.2), (0.45, 0.20, 2.8), (-0.80, 0.76, 2.8), (0.34, 0.84, 2.4), (0.84, 0.80, 2.2), (-0.06, 0.46, 1.9)],
             [(-0.44, 0.34, 5.0), (0.04, 0.22, 3.6), (-0.10, 0.58, 5.2), (0.40, 0.42, 4.6), (-0.70, 0.66, 4.0), (0.30, 0.78, 3.2), (-0.42, 0.84, 2.4), (0.72, 0.70, 3.4), (0.62, 0.28, 2.2), (-0.86, 0.84, 2.0), (0.10, 0.88, 1.9)]][k]
    one(v, 0, 60, 43, 34, 8.5, 7.4, spots, 1 + 2 * k, shines, lean=-2.4 * side, ring=(29, 13.0, 3.8), bulb=1.6, peak=0.05, hangs=10)
    if full is not None: nest(v, 2 - 3 * k, -92, full)
    # And before it the small ones, each its own size.
    one(v, -23 * side, 17, 9.5, 9, 2.6, 2.6, [(-0.30, 0.44, 2.3), (0.34, 0.56, 1.9), (0.02, 0.18, 1.5)], 5 + k, shines, lean=-0.8 * side, foot=-1.5, bulb=1.5)
    one(v, -13.5 * side, 9, 5.8, 5.6, 1.8, 1.7, [(-0.20, 0.44, 1.6), (0.46, 0.62, 1.2)], 7 + k, shines, foot=-4.5, bulb=1.5)
    one(v, 17 * side, 12, 7.2, 7, 2.0, 2.0, [(-0.32, 0.50, 1.9), (0.30, 0.30, 1.6)], 9 + k, shines, lean=0.6 * side, foot=-3.0, bulb=1.5)
    for (x, y, w) in ((-9 * side, 3, 8), (9 * side, 2, 9), (-25 * side, 3, 6), (28 * side, -3, 6), (1, 5, 5), (18 * side, 4, 5)): tuft(v, x, y, w, 11 + k + int(abs(x)))
    return v.s


def tall(k=0, shines=True):
    """One that is mostly stalk: a bell a good two tiles broad, higher than the great one's rim."""
    v = Canvas(56, 96, 28, 90); side = 1 if k == 0 else -1
    one(v, -12 * side, 18, 8, 8.5, 2.4, 2.2, [(-0.34, 0.46, 2.0), (0.36, 0.58, 1.6)], 4 + k, shines, lean=-1.0 * side, foot=2, bulb=1.5)
    one(v, 0, 56, 20, 25, 4.8, 4.4, [[(-0.46, 0.44, 3.6), (0.18, 0.30, 3.0), (0.44, 0.64, 2.8), (-0.14, 0.70, 2.6), (-0.66, 0.80, 1.9), (0.10, 0.88, 1.6)], [(-0.26, 0.28, 3.0), (0.36, 0.46, 3.4), (-0.48, 0.64, 3.0), (0.06, 0.66, 2.2), (0.62, 0.80, 1.8)]][k], 2 + 3 * k, shines, lean=3.0 * side, ring=(24, 8.0, 2.8), bulb=1.8, peak=0.12, hangs=5)
    for (x, y, w) in ((-5, 3, 7), (6, 2, 6), (-14 * side, 1, 5)): tuft(v, x, y, w, 23 + k + int(abs(x)))
    return v.s


def low(k=0, pressed=0):
    """The low broad one, that gives as somebody steps on it and throws them: at rest, pressed down, and sprung up."""
    v = Canvas(34, 26, 17, 20); rx, t, rim, drop = ((13.5, 9.5, 6.0, 4.6), (15.0, 5.4, 4.4, 4.8), (12.4, 12.4, 7.6, 4.4))[pressed]
    one(v, 0, rim, rx, t, drop, 5.4, [[(-0.44, 0.44, 2.9), (0.20, 0.32, 2.5), (0.52, 0.66, 2.2), (-0.10, 0.76, 1.9)], [(-0.18, 0.30, 2.6), (0.42, 0.48, 2.8), (-0.52, 0.62, 2.3), (0.10, 0.78, 1.8)]][k], 2 + k, True, foot=-2.0, bulb=1.1, of=(CORAL, CREAM, tones("#8a3c50 #c0606a #f0988a #ffd0b0 #fff0da"), STEM)); return v.s


def held():
    """One of the low ones, as it lies in the bag."""
    v = Canvas(18, 17, 9, 15); one(v, 0, 5.5, 7.6, 6.4, 2.4, 3.0, [(-0.40, 0.42, 1.9), (0.26, 0.34, 1.6), (0.10, 0.76, 1.3)], 2, True, foot=-0.5, bulb=1.1, of=(CORAL, CREAM, tones("#8a3c50 #c0606a #f0988a #ffd0b0 #fff0da"), STEM)); return v.s


HELD = [("a bounce cap", held)]
WRITTEN = [("GreatGlowcaps", lambda: [great(k, True, f) for f in (True, False) for k in range(2)], "The great glowcap, two of them, with something in the nest on top; and the same with nothing in it."),
           ("GreatGlowcapsDark", lambda: [great(k, False, f) for f in (True, False) for k in range(2)], "The same with their dust shaken out."),
           ("TallGlowcaps", lambda: [tall(0), tall(1)], "A tall one, two of them."), ("TallGlowcapsDark", lambda: [tall(0, False), tall(1, False)], "The same, dark."),
           ("BounceCaps", lambda: [low(k, p) for k in range(2) for p in range(3)], "The low broad one that throws whoever steps on it: at rest, pressed, sprung up; two of them.")]


if __name__ == "__main__":
    from PIL import Image
    k = 4; back = (38, 62, 52); things = [great(0, True, True), great(1, False, False), tall(0), tall(1), low(0), low(0, 1), low(0, 2), low(1)]; W = [t.on.shape[1] + 6 for t in things[:2]]; o = Image.new("RGB", (232 * k, 224 * k), back)
    def lay(s, x, y):
        im = np.zeros((*s.on.shape, 3), np.uint8) + np.array(back, np.uint8); im[s.on] = np.clip(s.rgb[s.on], 0, 255); q = Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), Image.NEAREST); mask = Image.fromarray((s.on * 255).astype(np.uint8)).resize(q.size, Image.NEAREST); o.paste(q, (x * k, y * k), mask)
    lay(things[0], 4, 4); lay(things[1], 118, 4); lay(things[2], 4, 122); lay(things[3], 60, 122); lay(things[4], 124, 130); lay(things[5], 160, 130); lay(things[6], 196, 130); lay(things[7], 124, 170)
    o.save(sys.argv[1]); print(o.size)
