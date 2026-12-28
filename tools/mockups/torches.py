#!/usr/bin/env python3
"""
The torch that stands, drawn again. The owner, of a torch on the first marble floors: "What concerns me the most is how out
of place the torch looks. No doubt torch needs a new look too!"

What was the matter: the one in the game is a stick three pixels wide with a cup of iron on it, all of one tone down its
length, and it ends where it meets the floor, as if it had been pushed through it. So these have a body: something to burn
that one can see, light down one side and shade down the other, and a foot that stands on any floor, on stone as on earth.
The flame is the one the explorer carries (`torch.FIRE`, which the owner has approved), so that what one sets down is what
one had in the hand.

    python3 -W ignore torches.py <folder>
"""

import os
import sys

import numpy as np

import solid as V
import torch as T
from kit import Sheet, hexc

INK = {k: hexc(v) for k, v in dict([
    ("1", "#3b2230"), ("2", "#5b3530"), ("3", "#7f4d38"), ("4", "#a56c48"), ("5", "#cb945f"), ("6", "#e6bd86"),                  # wood
    ("A", "#4a2530"), ("B", "#72343a"), ("C", "#9c4a40"), ("D", "#c46a48"), ("E", "#e39a62"),                                    # cloth, soaked and singed
    ("a", "#2a2a3a"), ("b", "#44465c"), ("c", "#646a84"), ("d", "#8e98b0"), ("e", "#c2cddc"),                                    # iron
    ("p", "#46424f"), ("q", "#65616f"), ("r", "#8a8694"), ("s", "#b1aebb"), ("t", "#d4d2da"),                                    # stone
    ("g", "#2f5a3a"), ("h", "#4a8244"), ("i", "#7cae52"),                                                                        # moss
    ("u", "#a8401c"), ("v", "#e8782a"), ("w", "#ffb84a"), ("x", "#ffe9a6"),                                                      # what glows
    ("y", "#7d5c42"), ("z", "#b8915f"), ("Y", "#e8cf9a")]).items()}                                                              # rope

# Each: its rows, where its foot is in them (column), where the flame's foot is (column, row), and which of its pixels glow.
# They are seen as all that stands is, from high up (docs/art/view.md): one looks into what burns, and the flame comes out of the middle of it.
STANDS = dict(
    bound=(("...BCCBA...", "..C1uvu1A..", "..DuvwvuA..", "..DC1u1BA..", "..EDDCCBA..", "..DBEDCBA..", "..CEDBDCA..", "..BCDECBA..", "...YYzzy...", "....CDBC...", "....542B...", "....532....", "....642....", "...s542q...", "..tss42rqp.", "..rqtsrpqp.", "...ppqqpp.."), 5, (5, 2), "uvwx"),
    basket=(("...ceedc...", "..evvwvvc..", "..dvwxwvb..", "..euvwvub..", "..cduuubb..", "..bdeedcb..", "..dvbwbva..", "..dubvbua..", "...deccb...", "....dcb....", "....542....", "....532....", "....edb....", "...e542b...", "..ed.2.cb..", "..c..b..b.."), 5, (5, 2), "uvwx"),
    branch=(("...4.5.3...", "..5vvwvv3..", "..5vwxwu3..", "..54wwvu32.", "..554vu332.", "...i54432..", "..ihh432g..", "...h5432...", "....5432.3.", "....54232..", "...5432....", "...5432....", "...6432....", "..i5432hg..", "..hggghgg.."), 5, (5, 2), "uvwx"),
    bundle=(("...65654...", "..6vwxwv4..", "..5u1v1u3..", "..6565443..", "..5454332..", "..YYYzzyy..", "..5454332..", "...54432...", "...YYzzy...", "...54432...", "..5.543.3..", "..5.532.2..", ".54.542.32.", ".5..532..2.", "54..542..32", "4...532...2"), 5, (5, 1), "uvwx"),
)


def torch_(name, k):
    """One of them at a frame of its flame: the thing, and what of it shines."""
    rows, foot, (fx, fy), hot = STANDS[name]; w, h_ = max(len(r) for r in rows), len(rows); f = T.fire(k); up = f.oy + 1; s, g = Sheet(w + 10, h_ + up + 2, foot + 5, h_ + up), Sheet(w + 10, h_ + up + 2, foot + 5, h_ + up)
    for j, row in enumerate(rows):
        for i, c in enumerate(row):
            if c != ".":
                s.put(i - foot, j - h_ + 1, INK[c])
                if c in hot: g.put(i - foot, j - h_ + 1, INK[c])
    for j, i in zip(*np.nonzero(f.on)): x, y = i - f.ox + fx - foot, j - f.oy + fy - h_ + 3; s.put(x, y, f.rgb[j, i]); g.put(x, y, f.rgb[j, i])
    return s, g


# ------------------------------------------------------------------------------------------------------------ the branch again, from higher up, and its fire
#
# The owner: "I like before [the branch as first drawn] more, just improve fire and show more top down (higher angle)". So
# it is that branch: the same wood, its leaf, its twig, the moss at its foot. But one stands higher: its head is an oval
# that one looks into, embers in it, its near edge before the fire; what is under it is shorter; and the moss lies round
# its foot as a ring.

HIGH = ("....5665....", "...5uvvu4...", "..6uvwwvu4..", "..5uvwwvu3..", "..45uvvu33..", "...455433...", "....5432....", ".lL.5432.3..", "..lh543234..", "....5432....", "...54332....", "...5432.....", "..i5432h....", ".iih543hhg..", "..ihhhhgg...", "....ggg.....")
HIGH_FOOT, HIGH_FIRE, HIGH_BEFORE = (5, 13), (5, 2), (3, 5)                                              # where it stands, where the fire has its foot, and which rows of it lie before the fire
INK.update(l=hexc("#5f9a48"), L=hexc("#93c25c"))


def blaze(k):
    """The fire at one of eight frames: three tongues of which each has its own time, the middle one the highest; hot low down, red at its tips; and a spark that has come loose."""
    W, H_ = 13, 17; g = np.zeros((H_, W), int); t = k / 8.0 * 2 * np.pi
    for (off, high, broad, ph, lean, most) in ((-1.9, 5.6, 1.35, 0.9, -0.30, 3), (2.0, 6.8, 1.40, 3.3, 0.26, 3), (0.15, 11.4, 3.05, 0.0, 0.0, 5)):
        h_ = high + 1.15 * np.sin(t + ph) + 0.45 * np.sin(2 * t + ph)
        for y in range(int(np.ceil(h_)) + 1):
            u = y / max(1.0, h_)
            if u > 1: continue
            c = 6.0 + off + lean * y * 0.6 + 1.45 * u ** 1.25 * np.sin(t + ph - 0.60 * y); w = broad * ((0.56 + 1.57 * u) if u < 0.28 else (1.0 - ((u - 0.28) / 0.72) ** 1.15)) + 0.28
            for x in range(W):
                d = abs(x - c) / max(0.3, w)
                if d <= 1.0: m = 1 + (d < 0.84 - 0.34 * u) + (d < 0.70 - 0.60 * u) + (d < 0.56 - 1.02 * max(0.0, u - 0.04)) + (d < 0.36 - 1.75 * abs(u - 0.15)); g[H_ - 1 - y, x] = max(g[H_ - 1 - y, x], min(m, most))
    y, x = 12 + (k * 3) % 5, 6 + int(round(2.2 * np.sin(t * 2 + 1)))
    if k % 4 != 3 and not g[max(0, H_ - 2 - y):H_ + 1 - y, max(0, x - 1):x + 2].any(): g[H_ - 1 - y, x] = 2 if k % 2 else 3
    return g


HEAT = [None, hexc("#c43a1c"), hexc("#ee6a22"), hexc("#ffa032"), hexc("#ffd25a"), hexc("#fff4c4")]


def high(k):
    """The torch at a frame of its fire: the thing, and what of it shines."""
    fx, fy = HIGH_FOOT; s, g = Sheet(25, 40, 12, 32), Sheet(25, 40, 12, 32); put = lambda sh, x, y, c: sh.put(x - fx, y - fy, c)
    for part in (0, 1):                                                                                # first all of it, then, over the fire, the near edge of its head
        for j, row in enumerate(HIGH):
            if part == 1 and not HIGH_BEFORE[0] <= j <= HIGH_BEFORE[1]: continue
            for i, c in enumerate(row):
                if c == ".": continue
                put(s, i, j, INK[c])
                if c in "uvwx": put(g, i, j, INK[c])
        if part == 0:
            b = blaze(k)
            for j, i in zip(*np.nonzero(b)): x, y = i - 6 + HIGH_FIRE[0], j - b.shape[0] + 1 + HIGH_FIRE[1]; put(s, x, y, HEAT[b[j, i]]); put(g, x, y, HEAT[b[j, i]])
    return s, g


# ------------------------------------------------------------------------------------------------------------ the branch, as a body
#
# The owner: "Torch C is best but show a tad more from top-down and a tad more 3d look". So it is no longer drawn row by
# row but built, as all that grew is (`solid.py`): one skin, lit, and looked at from as high up as the walls are. One sees
# into what burns, and round it what holds it.

ROWS = lambda s: np.array([hexc(c) for c in s.split()], np.float32)
BARK, GLOW, MOSS_, CUT = ROWS("#3a2230 #593536 #7b4e3d #9f6b47 #c08d5a #dcb37d #f3daa8"), ROWS("#9c3216 #cc541a #ee7f28 #ffa840 #ffcc62 #ffe796 #fff6cf"), ROWS("#1e3a2c #2c5638 #437a40 #659c49 #97c05d #bfdc82"), ROWS("#5c3a30 #875c42 #b48457 #d8ad75 #efcf98 #fae7bf")


def barked(x, y, z, every=1.0): return np.where(np.mod(np.arctan2(y, x) * 2.6 * every + 0.35 * np.sin(z * 0.9) + 40, 2.0) < 0.75, -0.75, 0.15)


def of_parts(parts, dressing):
    """A thing of several stuffs: which of its parts one sees, and that part's own dress."""
    def dress(x, y, z, n): D = np.stack([f(x, y, z) for f in parts]); w = D.argmin(0); return np.select([w == i for i in range(len(parts))], [d(x, y, z, n) if callable(d) else np.full(x.shape, d, np.float32) for d in dressing]), w
    return dress


def fork():
    """A branch with three fingers, two of them tall as horns, and in their grip a lump of resin that burns; moss at its foot and up one side."""
    fingers = [(np.cos(a), np.sin(a), h, k) for a, h, k in zip(np.radians((176, 82, 4, 270)), (14.6, 10.9, 14.0, 14.0), (4.9, 3.9, 4.8, 4.0))]
    def wood(x, y, z):
        p = (x, y, z); d = V.limbs(p, [(0, 0, 0, 2.5), (-0.9, 0.0, 3.4, 2.1), (-0.3, 0.0, 6.4, 2.0), (0.2, 0.0, 9.0, 2.8)], 1.5)
        for (c, s, h, k) in fingers: d = V.join(d, V.limb(p, (0.2 + 1.8 * c, 1.8 * s, 8.6, 1.9), (0.2 + k * c, k * s, h, 1.15)), 1.0)
        return V.join(d, V.limb(p, (-1.4, 0.9, 4.6, 0.95), (-4.6, 1.9, 6.6, 0.75)), 0.9)
    lump = lambda x, y, z: V.egg((x, y, z), (0.2, 0.0, 12.0), (3.5, 3.4, 2.5)); moss = lambda x, y, z: np.minimum(V.egg((x, y, z), (0.0, 0.5, 0.0), (4.3, 2.5, 1.35)) + 0.35 * np.sin(x * 2.1 + 1) * np.sin(y * 2.3), V.egg((x, y, z), (1.6, 1.3, 5.2), (1.4, 1.2, 1.8)))
    return (wood, lump, moss), (lambda x, y, z, n: barked(x, y, z), -0.9, -0.55), (0.2, 12.6), 20, 18


def burl():
    """A branch that swelled to a knot at its end; the knot is hollow, and in the hollow it burns."""
    def wood(x, y, z):
        p = (x, y, z); d = V.limbs(p, [(0, 0, 0, 2.6), (0.9, 0.0, 3.4, 2.1), (0.2, 0.0, 6.4, 2.2)], 1.5); d = V.join(d, V.egg(p, (0.0, 0.0, 10.2), (5.3, 5.0, 3.9)) + 0.25 * np.sin(3 * np.arctan2(y, x) + 1), 1.6); d = np.maximum(d, -V.egg(p, (0.0, 0.0, 14.0), (3.9, 3.7, 3.7))); return V.join(d, V.limb(p, (1.6, 0.8, 4.4, 0.95), (4.6, 1.7, 6.2, 0.75)), 0.9)
    lump = lambda x, y, z: V.egg((x, y, z), (0.0, 0.0, 11.0), (3.5, 3.3, 1.5)); moss = lambda x, y, z: np.minimum(V.egg((x, y, z), (0.0, 0.5, 0.0), (4.3, 2.5, 1.35)) + 0.35 * np.sin(x * 2.1 + 1) * np.sin(y * 2.3), V.egg((x, y, z), (-3.9, 2.6, 9.6), (1.6, 1.6, 2.2)))
    return (wood, lump, moss), (lambda x, y, z, n: barked(x, y, z, 1.3), lambda x, y, z, n: -0.4 + 1.3 * (np.sin(x * 2.1 + 1) * np.sin(y * 2.4) > 0.1), -0.55), (0.0, 12.4), 20, 18


def log_():
    """A piece of a trunk set on its end, split across, that burns from within: one looks down on its rings, and the fire is in the clefts."""
    r = lambda x, y: 5.2 + 0.30 * np.sin(5 * np.arctan2(y, x) + 0.6) + 0.18 * np.sin(9 * np.arctan2(y, x)); cleft = lambda x, y: np.minimum(np.abs(x), np.abs(y * 0.96 - x * 0.28))
    def wood(x, y, z): q = np.hypot(x, y) - r(x, y); return np.maximum(np.maximum(np.maximum(q, z - 9.0), (q + z - 9.0) * 0.7071 + 0.45), -np.maximum(cleft(x, y) - 0.62, 4.2 - z))
    lump = lambda x, y, z: np.maximum(np.maximum(np.hypot(x, y) - r(x, y) + 0.8, z - 8.0), cleft(x, y) - 0.9); moss = lambda x, y, z: np.minimum(V.egg((x, y, z), (0.0, 0.5, 0.0), (6.6, 5.2, 1.3)) + 0.35 * np.sin(x * 2.1 + 1) * np.sin(y * 2.3), V.egg((x, y, z), (-4.6, 1.9, 5.0), (1.3, 1.7, 2.3)))
    def dress(x, y, z, n): D = np.stack([f(x, y, z) for f in (wood, lump, moss)]); w = D.argmin(0); up = (w == 0) & (n[:, 2] > 0.75); ring = np.where(np.mod(np.hypot(x, y) * 0.55, 1.0) < 0.34, -0.9, 0.3) - 1.2 * (np.hypot(x, y) < 2.2); return np.where(up, ring, np.where(w == 0, barked(x, y, z, 1.5), np.where(w == 1, 0.6, -0.55))), np.where(up, 3, w)
    return (wood, lump, moss), dress, (0.0, 9.4), 20, 16


def built(make, k):
    """One of these, at a frame of its flame: the thing, and what of it shines."""
    parts, d, (fx, fz), w, high = make(); f = lambda x, y, z: np.minimum(np.minimum(parts[0](x, y, z), parts[1](x, y, z)), parts[2](x, y, z)); s = V.seen(f, w, 9, 7, high, [BARK, GLOW, MOSS_, CUT], d if callable(d) else of_parts(parts, d), fine=5, base=0.95, sun=3.6, fill=2.1, close=1.15, shade=0.45, stride=0.7, steps=110); fl = T.fire(k); up = 12; o, g = Sheet(w, s.on.shape[0] + up, s.ox, s.oy + up), Sheet(w, s.on.shape[0] + up, s.ox, s.oy + up); o.on[up:], o.rgb[up:] = s.on, s.rgb; m = s.on & (s.kind == 1); g.on[up:], g.rgb[up:] = m, s.rgb; o.cast = np.pad(s.cast, ((up, 0), (0, 0))) if s.cast is not None else None
    for j, i in zip(*np.nonzero(fl.on)): x, y = i - fl.ox + int(round(fx)), j - fl.oy - int(round(fz)); o.put(x, y, fl.rgb[j, i]); g.put(x, y, fl.rgb[j, i])
    return o, g


BUILT = dict(fork=fork, burl=burl, log=log_)
_kept = {}


def standing(name, k):
    if name == "high": return high(k % 8)
    if name not in BUILT: return torch_(name, k)
    if (name, k % 8) not in _kept: _kept[name, k % 8] = built(BUILT[name], k)
    return _kept[name, k % 8]



# ------------------------------------------------------------------------------------------------------------ the same, half as tall
#
# The owner, 28 December 2026, of the new walls by torchlight: "Also torches way smaller actually". So it is the same branch and the same fire, thirteen pixels high: its head a small cup with embers in it, a little moss round its foot,
# and one flame with two small ones beside it. Its light is what it was.

SMALL = (".665.", "6vwv3", "5uvu3", ".543.", ".542.", ".532.", "h542g", ".hgg.")
SMALL_FOOT, SMALL_FIRE = (2, 7), (2, 1)
SMALL_TONGUES = ((-1.1, 3.2, 0.95, 0.9, -0.2, 3), (1.2, 3.9, 0.95, 3.3, 0.2, 3), (0.05, 6.6, 1.95, 0.0, 0.0, 5))


def small_blaze(k, W=9, H=12):
    """Its fire at one of eight moments: rows of numbers, 0 for none, 5 the hottest; its foot is the middle of the last."""
    g = np.zeros((H, W), int); t = k / 8.0 * 2 * np.pi; mid = (W - 1) / 2
    for off, high_, broad, ph, lean, most in SMALL_TONGUES:
        h_ = high_ + 0.75 * np.sin(t + ph) + 0.30 * np.sin(2 * t + ph)
        for y in range(int(np.ceil(h_)) + 1):
            u = y / max(1.0, h_)
            if u > 1: continue
            c = mid + off + lean * y * 0.6 + 0.95 * u ** 1.25 * np.sin(t + ph - 0.8 * y); w = broad * ((0.60 + 1.40 * u) if u < 0.28 else (1.0 - ((u - 0.28) / 0.72) ** 1.15)) + 0.28
            for x in range(W):
                d = abs(x - c) / max(0.3, w)
                if d <= 1.0: m = 1 + (d < 0.86 - 0.34 * u) + (d < 0.72 - 0.60 * u) + (d < 0.58 - 1.02 * max(0.0, u - 0.05)) + (d < 0.42 - 1.75 * abs(u - 0.16)); g[H - 1 - y, x] = max(g[H - 1 - y, x], min(m, most))
    y, x = int(SMALL_TONGUES[-1][1]) + 1 + (k * 3) % 3, int(round(mid + 1.6 * np.sin(t * 2 + 1)))  # a spark over it
    if k % 4 != 3 and 0 <= H - 1 - y and not g[max(0, H - 2 - y):H + 1 - y, max(0, x - 1):x + 2].any(): g[H - 1 - y, x] = 2 if k % 2 else 3
    return g


def small(k):
    """The small torch at a moment of its fire: the thing, and what of it shines. The cup's near edge stands before the fire."""
    s, g = Sheet(17, 24, 8, 18), Sheet(17, 24, 8, 18); (fx, fy), (bx, by) = SMALL_FOOT, SMALL_FIRE; b = small_blaze(k); mid = (b.shape[1] - 1) // 2
    for before in (False, True):
        for j, row in enumerate(SMALL):
            if before and not 2 <= j <= 3: continue
            for i, c in enumerate(row):
                if c == ".": continue
                s.put(i - fx, j - fy, INK[c])
                if c in "uvwx": g.put(i - fx, j - fy, INK[c])
        if before: continue
        for j, i in zip(*np.nonzero(b)):
            x, y = i - mid + bx - fx, j - b.shape[0] + 1 + by - fy; s.put(x, y, HEAT[b[j, i]]); g.put(x, y, HEAT[b[j, i]])
    return s, g


if __name__ == "__main__":
    from PIL import Image
    NAMES = ("branch",) + tuple(BUILT); z = 14; W = Image.new("RGB", (len(NAMES) * 24 * z, 46 * z), (86, 74, 84))
    for n, name in enumerate(NAMES):
        s, _ = standing(name, 0); a = np.zeros(s.on.shape + (4,), np.uint8); a[..., :3] = np.clip(s.rgb, 0, 255); a[..., 3] = s.on * 255; im = Image.fromarray(a).resize((s.on.shape[1] * z, s.on.shape[0] * z), 0); W.paste(im, ((n * 24 + 2) * z, 4 * z), im)
    W.save(os.path.join(sys.argv[1], "torches.png")); print(W.size)
