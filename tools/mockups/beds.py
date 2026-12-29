#!/usr/bin/env python3
"""
The beds one wakes in at home (decision 0209), two tiles by two, and one that is rolled up and taken along, a tile by two: drawn as exact shapes, to the look of the chests (chests.py): frames of dark wood, cloth in a few flat tones, whatever is round lit from the upper left. The first of them were cubes (home.py; pictures 103 and 104), of which the owner
took all six (29 December 2026).

    python3 -W ignore tools/mockups/beds.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from block import field, h, ramp, specks  # noqa: E402
from chests import BRASS, CORD, HIDE, IRON, OAK, PALM, WALNUT  # noqa: E402
from solid import seen  # noqa: E402

LINEN = ramp("#6b5566", "#8f7683", "#b59c9c", "#d8c4b8", "#f2e4d0", "#fdf6e6", "#ffffff")
BARK = ramp("#1b1316", "#35241f", "#543a2b", "#765439", "#9a744d", "#c29a69", "#ead0a0")
CUT = ramp("#5a3a28", "#81573a", "#ab7b4e", "#cfa26b", "#ebc78f", "#fae3b4", "#fff5d8")
WITHY = ramp("#2c2118", "#54402a", "#7e633c", "#a88a52", "#ceb272", "#ead59c", "#fbf2cc")
MOSS = ramp("#12281f", "#1d412a", "#2f5f33", "#4a813d", "#70a54a", "#a2c95e", "#d8ee92")
FROND = ramp("#0b2a2c", "#12423c", "#1c6048", "#2f8456", "#52aa66", "#8fd084", "#d6f4b2")
PALE = ramp("#24483a", "#3c6e4c", "#649a62", "#93c480", "#bfe2a0", "#def4c0", "#f8ffe4")
STRAW = ramp("#4a3018", "#74501f", "#a2762b", "#cc9e3e", "#ebc45e", "#fbe394", "#fff8d4")
RED = ramp("#2e0c1c", "#541428", "#822234", "#b03840", "#d65c52", "#f08c72", "#fdc8a6")
BLUE = ramp("#0e1636", "#182858", "#25407f", "#385fa8", "#5786cc", "#8cb4e6", "#cfe4f8")
TEAL = ramp("#0c2a34", "#14444c", "#206468", "#348884", "#5cac9c", "#98d0b8", "#dcf4dc")
GOLD = ramp("#4a2814", "#7a4a18", "#ae7420", "#dca034", "#f6c858", "#fde694", "#fffbdc")
ROSE = ramp("#38102c", "#641e40", "#943454", "#c25268", "#e67e80", "#f8b2a4", "#ffe2d0")
PLUM = ramp("#1a1230", "#2e204e", "#483470", "#684e92", "#8e74b4", "#bca4d6", "#eadcf4")
OLIVE = ramp("#1a2016", "#2e3a22", "#475730", "#667842", "#8c9c5c", "#b8c486", "#e6ecc0")
TAN = ramp("#3a1a14", "#64301c", "#924c26", "#bc6e34", "#dc944e", "#f4be7e", "#fde8bc")

BACK = -31.0                                                                                                          # how far north the head of a bed is from its foot


def box(x, y, z, x0, x1, y0, y1, z0, z1, r=0.6):
    q = [np.abs(v - (a + b) / 2) - (b - a) / 2 + r for v, a, b in ((x, x0, x1), (y, y0, y1), (z, z0, z1))]; return np.sqrt(sum(np.maximum(v, 0) ** 2 for v in q)) + np.minimum(np.maximum(np.maximum(q[0], q[1]), q[2]), 0) - r


def ball(x, y, z, c, r): return np.sqrt((x - c[0]) ** 2 + (y - c[1]) ** 2 + (z - c[2]) ** 2) - r


def rod(x, y, z, a, b, r):
    a, b = np.asarray(a, float), np.asarray(b, float); d = b - a; t = np.clip(((x - a[0]) * d[0] + (y - a[1]) * d[1] + (z - a[2]) * d[2]) / (d @ d), 0, 1); return np.sqrt((x - a[0] - t * d[0]) ** 2 + (y - a[1] - t * d[1]) ** 2 + (z - a[2] - t * d[2]) ** 2) - r


def pad(x, y, z, c, half, p=2.6):
    """Something stuffed: round every way, its corners not quite."""
    q = [np.abs(v - m) / w + 1e-6 for v, m, w in zip((x, y, z), c, half)]; n = sum(v ** p for v in q) ** (1 / p); g = np.sqrt(sum((v ** (p - 1) * n ** (1 - p) / w) ** 2 for v, w in zip(q, half))); return (n - 1) / np.maximum(g, 1e-3) * 0.9


class Thing:
    """What stands there, part by part, each with a ramp of its own and what is painted on it."""
    def __init__(self): self.parts = []
    def add(self, f, tones, dress=None): self.parts.append((f, tones, dress)); return self
    def all(self, x, y, z): return np.stack([f(x, y, z) for f, _, _ in self.parts])
    def picture(self, w=36, back=36, front=4, high=22):
        def dress(x, y, z, n):
            d = self.all(x, y, z); which = d.argmin(0); t = np.zeros(x.shape); k = which.copy()
            for i, (_, _, g) in enumerate(self.parts):
                m = which == i
                if g is None or not m.any(): continue
                q = g(x[m], y[m], z[m], n[m])
                if isinstance(q, tuple): t[m], k[m] = q[0], np.where(q[1] < 0, i, len(self.parts) + q[1])                 # (one of the ramps in `more`, or its own)
                else: t[m] = q
            return t, k
        ramps = [t for _, t, _ in self.parts] + self.more; s = seen(lambda x, y, z: self.all(x, y, z).min(0), w, back, front, high, ramps, dress, fine=4, base=0.95, sun=3.5, fill=1.55, close=1.2, shade=0.45); s.ramps = ramps; return s
    more = []


def bent(s, part, top):
    """How many rows higher a cover lies in each column of its picture than it would with nobody under it: a pattern goes up with the cloth, a column at a time and whole, so that none of its lines breaks."""
    out = np.zeros(s.on.shape[1], int)
    for x in range(len(out)):
        ys = np.nonzero(s.on[:, x] & (s.kind[:, x] == part))[0]; z = [s.near[y, x] - (y - s.oy + 0.5) - top for y in ys if -26 <= y - s.oy <= -14]
        if z: out[x] = int(np.floor(np.mean(z) + 0.35))
    return np.maximum(out, 0)


def sewn(s, thing, part, by, top=None):
    """What is drawn pixel by pixel on a part once it is seen, thin lines that a look from nine places would lose: `by(column, row)`, from the middle and up from the foot, says how many tones lighter or darker."""
    part = part % len(thing.parts); tones = np.asarray(thing.parts[part][1]); ys, xs = np.nonzero(s.on & (s.kind == part))
    up = np.zeros(s.on.shape[1], int) if top is None else bent(s, part, top)
    for y, x in zip(ys, xs):
        d = by(x - s.ox, y - s.oy + (up[x] if y - s.oy < -10 else 0))
        if d: s.tone[y, x] = np.clip(s.tone[y, x] + d, 0, len(tones) - 1); s.rgb[y, x] = tones[s.tone[y, x]]
    return s


def planks(step=3.4, at=0.0, axis="z", dark=-0.9):
    """Boards that lie one over the other: a dark line between two, the upper edge of each in the light."""
    def g(x, y, z, n): v = {"z": z, "x": x, "y": y}[axis]; f = np.mod(v - at, step); return np.where(f < 0.8, dark, np.where(f > step - 0.9, 0.35, 0)) - 0.4
    return g


def frame(v, tones, head=14.5, foot=6.6, half=13.6, arch=2.2, knob=True, brass=None):
    """A bedstead of boards: a head that goes up in a bow, a low foot, rails between, and a post at each corner with a knob."""
    top = lambda x: head - 2.4 + arch * np.cos(np.clip(x / half, -1, 1) * 1.5)
    def carve(x, y, z, n):
        return np.where(np.abs(z - top(x) + 0.9) < 0.6, 0.5, 0) - 0.4
    v.add(lambda x, y, z: np.maximum(box(x, y, z, -half, half, BACK - 1.2, BACK + 1.0, 0, head + 3, 0.5), z - top(x)), tones, carve)
    for s in (-1, 1): v.add(lambda x, y, z, s=s: box(x, y, z, *sorted((s * (half - 2.0), s * half)), BACK, -1, 2.4, 6.0, 0.5), tones, lambda x, y, z, n: -0.1)
    v.add(lambda x, y, z: box(x, y, z, -half, half, -2.6, -0.4, 0.4, foot, 0.5), tones, planks(3.2, 0.6))
    for s in (-1, 1):
        for (y0, up) in ((BACK, head - 0.8), (-1.4, foot + 0.8)):
            v.add(lambda x, y, z, s=s, y0=y0, up=up: box(x, y, z, s * half - 1.7, s * half + 1.7, y0 - 1.7, y0 + 1.7, 0, up, 0.6), tones, lambda x, y, z, n: -0.2)
            if knob: v.add(lambda x, y, z, s=s, y0=y0, up=up: ball(x, y, z, (s * half, y0, up + 1.3), 1.9), brass or tones, lambda x, y, z, n: 0.3)


def made_up(v, pillow=LINEN, sheet=LINEN, half=12.2, z=8.0, wide=9.4, y1=-3.2):
    """A mattress in its sheet, and a pillow with a dent where a head lay."""
    v.add(lambda x, y, z_: box(x, y, z_, -half, half, BACK + 1.4, y1, 2, z, 1.8), sheet, lambda x, y, z_, n: -0.5)
    v.add(lambda x, y, z_: pad(x, y, z_, (0, BACK + 7.6, z + 1.6), (wide, 4.8, 3.2)) + 0.5 * np.exp(-((x / 4.0) ** 2 + ((y - BACK - 7.4) / 2.6) ** 2)), pillow, lambda x, y, z_, n: 0.1)


def edged(dress, half, lit=1.15, who=0, much=1.3):
    """What is painted on a cover, and the light that lies along its left edge, where it is turned to it; its right side is in the shade of itself."""
    def g(x, y, z, n):
        q = dress(x, y, z, n); t, k = q if isinstance(q, tuple) else (q, None); t = t + np.where((np.abs(x + half - 1.5) < 0.62) & (n[..., 2] > 0.25), lit, 0) - np.where(x > half - 1.9, 0.5, 0) + ((1.0 * np.clip(n[..., 0], 0, 1) + much * np.clip(-n[..., 0] - 0.05, 0, 1)) * (np.abs(x) < half - 2.6) if who else 0); return t if k is None else (t, k)
    return g


def melt(a, b, k):
    """Two shapes as one, the hollow between them filled as cloth fills it."""
    m = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1); return b * (1 - m) + a * m - k * m * (1 - m)


def lying(x, y, z, top, who, wide=1.0, foot=0.0):
    """Whoever lies under a cover whose upper side is so high: broad at the shoulders, narrower down to the feet, which stand up a little. `who` is 1 as they have breathed out and 2 as they have breathed in."""
    up = 1.0 * (who - 1); chest = pad(x, y, z, (0, -15.0, top - 2.6), (8.4 * wide, 6.6, 5.4 + up), 2.1); legs = pad(x, y, z, (0, -9.4 + foot, top - 2.6), (6.4 * wide, 6.4, 4.3 + 0.4 * up), 2.2); feet = pad(x, y, z, (0, -5.6 + foot, top - 2.4), (5.2 * wide, 2.4, 4.9), 2.2); return melt(melt(chest, legs, 3.0), feet, 2.0)


def over(flat, top, who, wide=1.0, foot=0.0): return flat if not who else lambda x, y, z: melt(flat(x, y, z), lying(x, y, z, top, who, wide, foot), 3.2)


def folded(turned, y0, top, who, wide=1.0, foot=0.0):
    """The end of a cover that is turned back: it lies on the cover, whatever that lies on."""
    return turned if not who else lambda x, y, z: melt(turned(x, y, z), np.maximum(lying(x, y, z, top, who, wide, foot) - 1.0, y - y0 - 2.2), 2.4)


def cover(v, tones, dress, half=13.0, y0=-18.6, y1=-2.4, z=9.8, low=2.4, back=LINEN, lit=1.15, who=0, round_=2.6, wide=1.0, foot=0.0):
    """What one lies under: thick, over both sides of the bed, and its upper end turned back so that its lining is seen. It lies in the same place and is as broad and as long on every bed; with somebody in it, it lies over them."""
    flat = lambda x, y, z_: box(x, y, z_, -half, half, y0, y1, low, z, round_); turned = lambda x, y, z_: box(x, y, z_, -half - 0.4, half + 0.4, y0 - 1.6, y0 + 2.2, low, z + 0.8, round_ - 0.7)
    v.add(over(flat, z, who, wide, foot), tones, edged(dress, half, lit, who))
    v.add(folded(turned, y0, z, who, wide, foot), back, edged(lambda x, y, z_, n: np.zeros(np.shape(x)) + 0.05, half, 0.0, who))


def side(y, z, top=9.8): return np.where(z > top - 1.4, y, y + (top - 1.4 - z))                                          # along a cover, over its edge and down its foot


def quilt(who=0):
    """3. A bedstead of dark oak with a heart cut into its head, and a quilt of squares."""
    v = Thing(); frame(v, OAK, head=17.4); made_up(v); v.more = [TEAL, GOLD, ROSE, PLUM, BLUE, LINEN]; step = 5.25; plan = [[0, 1, 0, 2, 0], [3, 0, 4, 1, 3], [0, 2, 0, 5, 0], [1, 0, 3, 0, 4]]
    def dress(x, y, z, n):
        s = side(y, z); i, j = np.clip(np.floor((x + 13.1) / step).astype(int), 0, 4), np.clip(np.floor((s + 16.4) / 4.3).astype(int), 0, 3); a, b = np.mod(x + 13.1, step), np.mod(s + 16.4, 4.3); seam = (a < 0.75) | (b < 0.75)
        which = np.array(plan)[j, i]; return np.where(seam, -1.7, np.where((a < 1.7) | (b < 1.7), -0.1, -0.7)) - 0.3 * (which == 5), which
    cover(v, TEAL, dress, lit=0.0, who=who); s = v.picture(high=25); heart = ("##..##", "######", ".####.", "..##..")
    for j, row in enumerate(heart):
        for i, c in enumerate(row):
            if c == "#": s.rgb[s.oy - 44 + j, s.ox - 3 + i] = np.asarray(OAK)[5 if j == 0 and i < 2 else 4 if i < 4 and j < 3 else 3]
    return s


def straw(who=0):
    """2. A low box of old boards full of straw, and a woollen blanket in stripes."""
    v = Thing(); half = 13.4
    boards = lambda x, y, z, n: np.where(np.mod(x + 61.95, 3.9) < 0.75, -1.5, -0.25)
    v.add(lambda x, y, z: box(x, y, z, -half + 0.6, half - 0.6, BACK - 0.8, BACK + 0.8, 0, 17.0 + 1.4 * np.cos(np.clip(x / half, -1, 1) * 1.5), 0.4), PALM, boards); v.add(lambda x, y, z: box(x, y, z, -half, half, -2.4, -0.4, 0, 5.8, 0.5), PALM, planks(3.0, 0.2))
    for s in (-1, 1): v.add(lambda x, y, z, s=s: rod(x, y, z, (s * (half - 0.4), BACK + 0.2, 0), (s * (half - 0.4), BACK + 0.2, 18.8), 1.7), PALM, lambda x, y, z, n: np.where(np.mod(z, 4.2) < 0.8, -1.8, 0.0)); v.add(lambda x, y, z, s=s: rod(x, y, z, (s * (half - 0.4), -1.6, 0), (s * (half - 0.4), -1.6, 7.4), 1.7), PALM, lambda x, y, z, n: np.where(np.mod(z, 4.2) < 0.8, -1.8, 0.0))
    for s in (-1, 1): v.add(lambda x, y, z, s=s: box(x, y, z, *sorted((s * (half - 1.8), s * half)), BACK, -1, 0.6, 5.6, 0.5), PALM, planks(3.0, 0.4))
    stalks = lambda x, y, z, n: np.where(specks(np.round((x + 60) / 4.0 + 0.37 * np.round(y)).astype(int), np.round(y - z + 60).astype(int), 5) > 0.55, 0.9, -0.5)
    v.add(lambda x, y, z: box(x, y, z, -half + 1.4, half - 1.4, BACK + 0.8, -2, 2, 7.8, 1.6) - 0.5 * (field(x + 40, y + 60 - z, 2.4, 5) - 0.5), STRAW, stalks)
    for k, (s, y, out, up) in enumerate(((-1, -29, 2.2, 5.6), (-1, -24.6, 1.6, 6.4), (-1, -21.4, 2.6, 5.4), (1, -28.2, 1.8, 6.0), (1, -25, 2.6, 5.2), (1, -21, 1.8, 6.2), (-1, -3.2, 2.2, 5.6), (1, -4.2, 2.4, 5.4))): v.add(lambda x, y_, z, s=s, y=y, out=out, up=up: rod(x, y_, z, (s * (half - 3), y, 7.4), (s * (half + out), y + 0.8, up), 0.62), STRAW, lambda x, y_, z, n: 0.7)
    v.add(lambda x, y, z: pad(x, y, z, (0, BACK + 7.4, 9.0), (8.8, 4.6, 3.0)) + 0.5 * np.exp(-((x / 3.8) ** 2 + ((y - BACK - 7.2) / 2.6) ** 2)), LINEN, lambda x, y, z, n: 0.0)
    v.more = [BLUE, LINEN]; navy, white = 0, 1
    def dress(x, y, z, n): s = side(y, z); k = np.where((np.abs(s + 13.4) < 1.0) | (np.abs(s + 6.0) < 1.0), white, np.where(np.abs(s + 9.7) < 1.5, navy, -1)); return np.where(k == navy, -1.4, np.where(k == white, -0.6, -1.0)) - 0.6 * (np.abs(np.mod(x + 40, 6.5) - 3.2) < 0.4), k
    cover(v, RED, dress, low=4.6, who=who)
    return v.picture()


def log(v, a, b, r, ends=True, seed=1, tone=0.0):
    """A log from place to place, its bark in long strips, its ends cut and pale with a ring in them."""
    a, b = np.asarray(a, float), np.asarray(b, float); d = (b - a) / np.linalg.norm(b - a)
    def bark(x, y, z, n): s = (x - a[0]) * d[0] + (y - a[1]) * d[1] + (z - a[2]) * d[2]; o = np.where(np.abs(d[0]) > 0.7, y - z, x - 0.2 * z); return np.where(np.mod(o + 0.7 * np.sin(s * 0.16 + seed) + 60, 2.6) < 0.62, -1.3, -0.35) + tone
    v.add(lambda x, y, z: rod(x, y, z, a, b, r), BARK, bark)
    if not ends: return
    for p, e in ((a, -d), (b, d)):
        if e[1] < -0.5: continue                                                                                          # one that looks north is not seen
        def disc(x, y, z, p=p, e=e): s = (x - p[0]) * e[0] + (y - p[1]) * e[1] + (z - p[2]) * e[2]; w = np.sqrt(np.maximum((x - p[0]) ** 2 + (y - p[1]) ** 2 + (z - p[2]) ** 2 - s * s, 0)); return np.maximum(np.abs(s - r * 0.45) - r * 0.62, w - r * 0.96)
        v.add(disc, CUT, lambda x, y, z, n, p=p, e=e: np.where(np.abs(np.sqrt(np.maximum((x - p[0]) ** 2 + (y - p[1]) ** 2 + (z - p[2]) ** 2 - ((x - p[0]) * e[0] + (y - p[1]) * e[1] + (z - p[2]) * e[2]) ** 2, 0)) - r * 0.5) < 0.42, -1.1, 0.5 if e[1] > 0.5 else 0.1))


def post(v, x0, y0, r, high, tones=BARK, seed=1):
    """An upright log: its bark in long strips, its top cut flat and pale, with a ring in it."""
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - r, np.maximum(z - high, -z)), tones, lambda x, y, z, n: np.where(n[..., 2] > 0.8, -2.0, np.where(np.mod(x - x0 + 0.5 * np.sin(z * 0.45 + seed) + 60, 2.4) < 0.75, -1.6, -0.6)))
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - r + 0.75, np.abs(z - high) - 0.35), CUT, lambda x, y, z, n: np.where(np.abs(np.hypot(x - x0, y - y0) - r * 0.36) < 0.32, -1.3, 0.2))


def woven(s, thing, part, tones, rows, top, shift=0.0, flat=None):
    """A pattern woven into a cover once it is seen, a letter a pixel, its first row so many rows up from the foot: the light and the shade that lie on the cloth lie on it too."""
    part = part % len(thing.parts); tones = np.asarray(tones); wide = len(rows[0])
    up = np.zeros(s.on.shape[1], int) if flat is None else bent(s, part, flat)
    for y, x in zip(*np.nonzero(s.on & (s.kind == part))):
        j = y - s.oy + up[x] + top
        if 0 <= j < len(rows) and rows[j][(x - s.ox + 10 * wide) % wide] == "#": s.rgb[y, x] = tones[int(np.clip(s.tone[y, x] + 1 + shift, 0, len(tones) - 1))]
    return s


def logs(who=0):
    """4. Of whole logs: four upright with their tops cut, others laid between them, and a thick blue blanket with a pattern woven into it."""
    v = Thing(); a = 12.3
    for z in (4.6, 9.4, 14.2): log(v, (-a, BACK + (0.5 if z < 14 else 0), z), (a, BACK + (0.5 if z < 14 else 0), z), 2.4, ends=False, seed=int(z), tone=0.0 if z > 14 else 0.7)
    for e in (-1, 1): log(v, (e * a, BACK, 4.6), (e * a, -2.0, 4.6), 2.2, ends=False, seed=4 + e); post(v, e * a, BACK + 0.2, 2.7, 17.8, seed=2 + e)
    made_up(v, half=11.8)
    cover(v, BLUE, lambda x, y, z, n: -0.95, low=3.0, y1=-2.8, who=who); cloth = len(v.parts) - 2
    for z, r in ((1.9, 1.7), (5.7, 2.3)): log(v, (-a, -1.6, z), (a, -1.6, z), r, ends=False, seed=9 + int(z))
    for e in (-1, 1): post(v, e * a, -1.4, 2.7, 8.6, seed=5 + e)
    s = v.picture(high=25)
    return woven(s, v, cloth, LINEN, ["..#.....#...", "............", ".....#.....#", "............", "############", "............", "#...#...#...", ".#.#.#.#.#.#", "..#...#...#.", "............", "############"], 25, flat=9.8)


def draped(way, half):
    """A sheet that hangs along a way in y and z, so broad to either side as `half` says of how far along it is (0 to 1)."""
    way = [np.asarray(p, float) for p in way]; long = [float(np.linalg.norm(q - p)) for p, q in zip(way, way[1:])]; whole = sum(long)
    def f(x, y, z):
        best, at, gone = np.full(np.shape(x), 99.0), np.zeros(np.shape(x)), 0.0
        for p, q, l in zip(way, way[1:], long): d = (q - p) / l; t = np.clip((y - p[0]) * d[0] + (z - p[1]) * d[1], 0, l); far = np.hypot(y - p[0] - t * d[0], z - p[1] - t * d[1]); at = np.where(far < best, (gone + t) / whole, at); best = np.minimum(far, best); gone += l
        return np.maximum(best - 0.85, (np.abs(x) - half(at)) * 0.7)
    return f


def moss(who=0):
    """1. The first bed there is: a frame of branches with withies woven between them, moss heaped in, and one great leaf to lie under, its upper end turned back and its tip hanging over the foot."""
    v = Thing(); a = 12.6; lump = lambda x, y, z: 1.5 * (field(x + 40, y + 60 - z, 3.4, 5) - 0.5) + 0.8 * (field(x + 10, y + 20 - z, 1.7, 8) - 0.5)
    tuft = lambda x, y, z, n: np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 7) > 0.88, 0.9, np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 9) < 0.10, -0.8, 0))
    bow = lambda x: 13.4 + 2.6 * np.cos(np.clip(x / 12.0, -1, 1) * 1.5)
    v.add(lambda x, y, z: np.maximum(box(x, y, z, -a + 0.4, a - 0.4, BACK - 0.7, BACK + 0.7, 2, 40, 0.3), z - bow(x)), BARK, lambda x, y, z, n: -1.0); head = len(v.parts) - 1
    arc = [(x, BACK + 0.2, float(bow(x)) + 0.5) for x in np.linspace(-a, a, 9)]
    for p_, q in zip(arc, arc[1:]): v.add(lambda x, y, z, p=p_, q=q: rod(x, y, z, p, q, 1.35), BARK, lambda x, y, z, n: 0.2)
    for e in (-1, 1): post(v, e * a, BACK + 0.4, 2.2, 17.8, seed=2 + e); log(v, (e * a, BACK, 4.0), (e * a, -1.8, 4.0), 2.0, ends=False, seed=4 + e)
    v.add(lambda x, y, z: box(x, y, z, -a + 0.4, a - 0.4, BACK + 1.6, -3.2, 0, 8.2, 2.4) - 0.7 * lump(x, y, z), MOSS, tuft)
    v.add(lambda x, y, z: pad(x, y, z, (0, BACK + 7.6, 9.8), (9.8, 5.0, 3.8)) - 0.6 * lump(x, y, z), MOSS, lambda x, y, z, n: tuft(x, y, z, n) + 0.4)
    wave = lambda y: 12.8 + 0.7 * np.cos(y * 1.25)
    v.add(over(lambda x, y, z: np.maximum(box(x, y, z, -13.6, 13.6, -18.6, -2.4, 3.2, 9.8, 2.6), np.abs(x) - wave(y)) * 0.85, 9.8, who), FROND, edged(lambda x, y, z, n: np.where(np.abs(x) < 0.7, 0.9, np.where(x < 0, -0.7, -1.1)), 13.2, 1.15, who, 0.3)); blade = len(v.parts) - 1
    v.add(folded(lambda x, y, z: np.maximum(box(x, y, z, -13.4, 13.4, -20.2, -16.4, 3.2, 10.6, 1.9), np.abs(x) - wave(y) - 0.3) * 0.9, -18.6, 9.8, who), PALE, lambda x, y, z, n: np.where(np.abs(x) < 0.7, 0.6, -0.2)); lining = len(v.parts) - 1
    v.add(lambda x, y, z: box(x, y, z, -a + 0.4, a - 0.4, -2.4, -1.2, 0.8, 5.6, 0.3), BARK, lambda x, y, z, n: -0.8); foot = len(v.parts) - 1; log(v, (-a, -1.4, 6.4), (a, -1.4, 6.4), 1.7, ends=False, seed=11)
    for e in (-1, 1): post(v, e * a, -1.2, 2.2, 8.2, seed=7 + e)
    v.add(draped([(-4.6, 9.4), (-2.2, 9.0), (-0.4, 8.6), (1.2, 7.0), (1.5, 1.6)], lambda t: 9.4 * np.clip(1.02 - t, 0, 1) ** 0.72), FROND, lambda x, y, z, n: np.where(np.abs(x) < 0.7, 1.0, np.where(x < 0, -0.5, -0.9))); tip = len(v.parts) - 1
    s = v.picture(high=25); rib = lambda c, r: 0 if c in (-1, 0) else 1 if (2 * r + 60 - abs(c)) % 10 in (0, 1) else -1 if (2 * r + 60 - abs(c)) % 10 in (2, 3) and abs(c) > 1 else 0
    crossed = ["##....##", ".##..##.", "..####..", "...##...", "..####..", ".##..##.", "##....##"]
    s = woven(woven(s, v, head, WITHY, crossed, 45, 1.0), v, foot, WITHY, crossed[1:], 6, 0.8); s = sewn(sewn(s, v, blade, rib, 9.8), v, tip, rib)
    for x, y, sprig in ((-9, 50, ("..45", ".454", "343.", "3...")), (5, 51, ("54..", "455.", ".343", "...3"))):                    # two of the withies have gone on growing
        for j, row in enumerate(sprig):
            for i, c in enumerate(row):
                if c != ".": s.rgb[s.oy - y + j, s.ox + x + i] = np.asarray(FROND)[int(c)]; s.on[s.oy - y + j, s.ox + x + i] = True
    return s


def iron(who=0):
    """5. A bedstead of wrought iron with brass knobs, and a red quilt sewn in diamonds."""
    v = Thing(); a = 13.2; made_up(v)
    dress = lambda x, y, z, n: -0.85 + np.interp(n[..., 1], (0.35, 0.75, 1.0), (0.0, 1.2, 2.2)) - 0.45 * (z < 3.6)
    cover(v, RED, dress, low=-3.0, y1=-2.5, lit=0.65, who=who); red = len(v.parts) - 2
    for (y, high, low, bars) in ((BACK - 1.0, 17.4, 5.0, (-8.6, -4.5, 4.5, 8.6)), (-1.2, 7.6, 0.6, (-6.6, 0.0, 6.6))):
        for x in bars: v.add(lambda X, Y, Z, x=x, y=y, high=high: rod(X, Y, Z, (x, y, low), (x, y, high - 0.6 - 0.010 * x * x), 0.80), IRON, lambda X, Y, Z, n: 0.8)
        bow = [(x, y, high - 0.5 - 0.013 * x * x) for x in np.linspace(-a, a, 9)]
        for p, q in zip(bow, bow[1:]): v.add(lambda X, Y, Z, p=p, q=q: rod(X, Y, Z, p, q, 1.12), IRON, lambda X, Y, Z, n: 0.45)
        v.add(lambda X, Y, Z, y=y, low=low: rod(X, Y, Z, (-a, y, low + 0.4), (a, y, low + 0.4), 0.8), IRON, lambda X, Y, Z, n: 0.2)
        for x in (-a, a): v.add(lambda X, Y, Z, x=x, y=y, high=high: rod(X, Y, Z, (x, y, 0.8), (x, y, high - 2.4), 1.45), IRON, lambda X, Y, Z, n: 0.2); v.add(lambda X, Y, Z, x=x, y=y, high=high: ball(X, Y, Z, (x, y, high - 0.2), 2.15), BRASS, lambda X, Y, Z, n: 0.2)
    ring = lambda X, Y, Z: np.sqrt((np.hypot(X, Z - 12.2) - 2.4) ** 2 + (Y - BACK + 0.2) ** 2) - 0.72                                            # a ring of brass in the middle of its head
    v.add(ring, BRASS, lambda X, Y, Z, n: 0.9)
    return sewn(v.picture(high=24), v, red, lambda c, r: -1 if (c in (-10, -4, 3, 9) if r > -10 else (c + r) % 6 == 0 or (c - r) % 6 == 0) else 0, 9.8)


def roll(who=0):
    """6. To take along: a mat, a blanket of hide on it with straps and buckles, its upper end rolled up for a pillow. It lies flat, a tile by two, as long as the beds are."""
    v = Thing(); a = 8.6; v.add(lambda x, y, z: box(x, y, z, -a - 0.4, a + 0.4, -31.0, -0.2, 0, 2.6, 1.0), OLIVE, lambda x, y, z, n: np.where(np.abs(np.abs(x) - a + 0.9) < 0.45, 0.9, 0) - 0.2)
    v.add(lambda x, y, z: rod(x, y, z, (-a + 2.0, -28.4, 3.8), (a - 2.0, -28.4, 3.8), 3.6), LINEN, lambda x, y, z, n: -0.6 * (np.abs(np.abs(x) - 4.6) < 0.5))
    v.more = [WALNUT, BRASS]
    def dress(x, y, z, n): s = side(y, z, 5.6); strap = (np.abs(s + 14.6) < 0.95) | (np.abs(s + 5.6) < 0.95); buckle = strap & (np.abs(x) < 1.6); k = np.where(buckle, 1, np.where(strap, 0, -1)); return np.where(buckle, 0.4, np.where(strap, -0.6, -1.0 - 0.7 * (np.abs(np.abs(x) - a + 1.6) < 0.4))), k
    cover(v, TAN, dress, half=a, y0=-21.4, y1=-0.8, z=5.6, low=1.0, lit=1.0, who=who, round_=1.9, wide=0.86, foot=1.4)
    return v.picture(w=24, high=14)


def little(wood, pillow, colour, second=None, head=5.6, foot=3.0, knob=None, squares=None, rib=False, tops=False):
    """One of them small enough for a slot of the bag; `second`: what is woven into its cover; `squares`: the colours of a cover sewn of them; `rib`: it is a leaf; `tops`: its posts are logs, cut pale."""
    v = Thing(); a, b = 6.2, -10.6; v.more = squares or ([second] if second is not None else [])
    v.add(lambda x, y, z: box(x, y, z, -a, a, b - 1.0, b + 0.6, 0, head, 0.4), wood, lambda x, y, z, n: -0.2); v.add(lambda x, y, z: box(x, y, z, -a, a, -1.4, 0.0, 0, foot, 0.4), wood, lambda x, y, z, n: -0.2)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x, y, z, *sorted((e * (a - 1.2), e * a)), b, -0.4, 0, 2.6, 0.3), wood, lambda x, y, z, n: -0.3)
    v.add(lambda x, y, z: box(x, y, z, -a + 0.9, a - 0.9, b + 0.4, -1.2, 0.8, 3.0, 0.6), pillow, lambda x, y, z, n: -0.6); v.add(lambda x, y, z: pad(x, y, z, (0, b + 2.9, 3.6), (4.4, 2.0, 1.6)), pillow, lambda x, y, z, n: 0.2)
    def cloth(x, y, z, n):
        if squares: i, j = np.floor((x + a) / 2.4).astype(int), np.floor(side(y, z, 3.8) / 2.0).astype(int); return np.full(np.shape(x), -0.8), np.where((i + j) % 2 == 0, -1, (i * 2 + j) % len(squares))
        if rib: return np.where(np.abs(x) < 0.9, 1.0, np.where(np.mod(2 * (y - z) - np.abs(x) + 60, 5) < 1.6, 0.0, np.where(x < 0, -0.8, -1.3)))
        if tops: k = np.where((np.abs(y + 2.7) < 0.55) | (np.abs(y + 4.7) < 0.55) & (np.mod(np.floor(x + 30), 3) == 0), 0, -1); return np.where(k == 0, -0.4, -0.9), k
        k = np.where(np.abs(y + 3.0) < 0.95, -1 if second is None else 0, -1); return np.where(k == 0, -0.7, -0.9), k
    v.add(lambda x, y, z: box(x, y, z, -a + 0.5, a - 0.5, -6.0, -1.2, 1.0, 3.8, 0.9), colour, cloth)
    if knob is not None:
        for e in (-1, 1): v.add(lambda x, y, z, e=e: ball(x, y, z, (e * (a - 0.5), b - 0.2, head + 0.4), 1.0), knob, lambda x, y, z, n: 0.5)
    if rib: v.add(lambda x, y, z: box(x, y, z, -a + 0.3, a - 0.3, -6.6, -5.0, 1.0, 4.4, 0.7), PALE, lambda x, y, z, n: 0.0)
    if tops:
        for e in (-1, 1):
            for q, up in ((b - 0.2, head + 0.5), (-0.8, foot + 0.9)): v.add(lambda x, y, z, e=e, q=q, up=up: np.maximum(np.maximum(np.abs(x - e * (a - 0.9)), np.abs(y - q)) - 1.0, np.abs(z - up / 2) - up / 2), tops, lambda x, y, z, n: np.where(n[..., 2] > 0.8, 0.6, -2.2))
    return v.picture(w=18, back=13, front=2, high=9)


def rolled():
    """The bedroll as one carries it: rolled up, two straps round it."""
    v = Thing(); v.add(lambda x, y, z: rod(x, y, z, (-4.8, -4.2, 4.4), (4.8, -4.2, 4.4), 4.2), TAN, lambda x, y, z, n: -0.8)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.hypot(y + 4.2, z - 4.4) - 3.6, np.abs(x - e * 6.4) - 0.9), LINEN, lambda x, y, z, n: np.where(np.abs(np.hypot(y + 4.2, z - 4.4) - 1.8) < 0.5, -1.4, -0.3)); v.add(lambda x, y, z, e=e: np.maximum(np.hypot(y + 4.2, z - 4.4) - 4.6, np.abs(x - e * 2.8) - 0.6), WALNUT, lambda x, y, z, n: 0.4)
    return v.picture(w=18, back=12, front=3, high=11)


HELD = dict(moss=lambda: little(BARK, MOSS, FROND, None, 5.6, 2.8, rib=True, tops=CUT), straw=lambda: little(PALM, LINEN, RED, BLUE, 6.2, 2.8), quilt=lambda: little(OAK, LINEN, TEAL, None, 7.0, squares=[GOLD, ROSE, BLUE]), logs=lambda: little(BARK, LINEN, BLUE, LINEN, 5.6, 3.0, tops=CUT), iron=lambda: little(IRON, LINEN, RED, None, 5.8, 3.4, BRASS), roll=rolled)
BEDS = dict(moss=moss, straw=straw, quilt=quilt, logs=logs, iron=iron, roll=roll)

if __name__ == "__main__":
    import home
    from PIL import Image
    s = [f() for f in BEDS.values()]; S = int(sys.argv[2]) if len(sys.argv) > 2 else 8
    if S == 1: Image.fromarray(np.concatenate([home.laid([f() for f in HELD.values()], 22, 22, 12, c, 3) for c in ((24, 18, 30), (150, 96, 62))], 0)).save(sys.argv[1]); sys.exit()
    Image.fromarray(np.concatenate([home.laid(s[:3], 44, 64, S, (150, 96, 62), 8), home.laid(s[3:], 44, 64, S, (150, 96, 62), 8)], 0)).save(sys.argv[1])
