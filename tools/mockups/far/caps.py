# The mushrooms of the Underglow (the owner, 1 January 2027: "I think the big mushrooms in the shroom land can be a little better! A little more plumb and fitting!"). Plump, as the small ones beside them are: a round cap whose edge rolls in under it, on a thick stalk that swells at its foot; a few broad pale patches, or folds that run down to a hem; skin that does not shine.
# Their light is under them: it shows as a line where the gills look at us, falls on the upper end of the stalk, and gathers at the hem of a bonnet in drops. A bun, a bonnet and three together, as high as trees; the same in little. And puffballs.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/caps.py <out.png> [great|middling|puff]

import math
import os
import random
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import h, ramp  # noqa: E402
from solid import seen  # noqa: E402
from space import Limb, Round, Stuff, row, see, sheet  # noqa: E402

F = np.float64; Y0 = -6.0
SKIN = dict(blue="#1b2a56 #24407a #30599c #4177b6 #5c97c8 #84b8d8 #b4d8e8", violet="#2c1e54 #40306f #58468f #7462ae #9382c4 #b4a6d8 #d6cdec", teal="#103640 #175052 #216a68 #33897c #55a892 #84c6ac #bce2cc", rose="#431c42 #632c55 #88406c #ab5a82 #c87c98 #dea2b2 #f2ccd2")
PATCH = dict(blue="#7593b8 #98b6d0 #bcd4e2 #dcebf0", violet="#8c80b6 #aca0cf #cdc4e4 #e9e3f2", teal="#6fa69c #94c4b4 #bbdecc #ddf2e6", rose="#b888a0 #d2a8b8 #e8c9d0 #f8e6e8")
GLOW = dict(blue="#4fb4ea #8fe2ff #defbff", violet="#9a72f0 #c8a8ff #f0e4ff", teal="#3fcfa8 #8af6d4 #e0fff4", rose="#f870aa #ffaccc #ffe6ef")
LIT = dict(blue="#4d6ea4 #6fa0d0 #9cd2ee #d6f6ff", violet="#6e5ba8 #947fd0 #bea8f0 #e8dcff", teal="#3f8484 #62b4a4 #94e2c8 #d8ffee", rose="#9a5a8a #c684ac #ecb0cc #ffe0ec")
STEM = "#4f4a70 #6b6690 #8b86ac #aca8c6 #cbc8dc #e6e4ee #faf8fb"


def stuffs(of):
    """What one of a colour is of: its skin, where a fold or a blotch makes it deeper and where a fold or its lip makes it lighter, patches and the shade under them, its light; its stalk, and how much of its light falls there."""
    skin = lambda base, more=3.8, **q: Stuff(SKIN[of], base=base, gain=more, **{**dict(dark=1.1, shut=1.3, vary=.3), **q}); half = [tuple(int(round(a * .55 + b * .45)) for a, b in zip(x, y)) for x, y in zip(row(STEM)[1:5], row(LIT[of]))]
    return dict(skin=skin(.85, 4.0), fold=skin(-.05), mott=skin(.35), lip=skin(1.45, dark=.9, shut=1.0), under=skin(-.9, 3.6, dark=1.0, shut=1.2, vary=.5), patch=Stuff(PATCH[of], base=-.2, gain=3.6, dark=.8, shut=.7, vary=0), glow=Stuff(GLOW[of], base=.2, gain=1.5, dark=.1, shut=.1, shines=True),
                lit=Stuff(LIT[of], base=.9, gain=2.4, dark=.3, shut=.3), dim=Stuff(half, base=.4, gain=2.9, dark=.4, shut=.4), stem=Stuff(STEM, base=.7, gain=3.7, dark=1.0, shut=.9, vary=.2), grain=Stuff(STEM, base=-.1, gain=3.6, dark=1.0, shut=.9, vary=.2))


def spots(seed, many, least, most, low=.05):
    """Places on a dome, as far from each other as they go: (direction, how broad, which way it is uneven)."""
    rng = random.Random(seed); S = []; off = rng.random() * 6.28
    for k in range(many): z = 1 - (k + .35) / many * (1 - low); th = off + k * 2.39996 + rng.uniform(-.25, .25); r = math.sqrt(max(0, 1 - z * z)); S.append((np.array([r * math.cos(th), r * math.sin(th), z]), rng.uniform(least, most) * (1.1 - .25 * k / many), rng.random() * 6.28))
    return S


def cap(c, R, H, seed, above, patches=None, folds=0, own=.5, whole=None):
    """A round of a cap, its edge rolled in under it, with patches on it or so many folds. `whole`: the middle and the size of all of the cap, which is put together of more than one round, so that what lies on it runs over from one to the next."""
    c = np.asarray(c, F); size = np.array([R, R * .90, H], F); C0, S0 = whole or (c, size); C0, S0 = np.asarray(C0, F), np.asarray(S0, F); P = spots(seed, *patches) if patches else []
    def unit(q): v = ((c + q * size) - C0) / S0; return v / np.maximum(np.linalg.norm(v, axis=1, keepdims=True), 1e-9)
    def up(q): return ((c + q * size)[:, 2] - C0[2]) / S0[2]
    def on(q, shift=0.):
        u = unit(q); m = np.zeros(len(u), bool)
        for d, r, a in P: e = d + np.array([.50, -.34, -.50]) * shift; e = e / np.linalg.norm(e); t = np.arctan2(u[:, 1] - e[1], u[:, 0] - e[0]); m |= np.arccos(np.clip(u @ e, -1, 1)) < r * (1 + .08 * np.cos(3 * t + a) + .05 * np.cos(5 * t + 2 * a))
        return m
    def run(q): u = unit(q); th = np.arctan2(u[:, 1], u[:, 0]); return np.cos(th * folds + seed + .5 * np.sin(th * 2 + seed)), u[:, 2]
    def deep(q, n): w, z = run(q); return w < -.50 - .25 * np.clip((z - .3) * 2, 0, 1.6)
    def light(q, n): w, z = run(q); return (w > .45) & (z < .62)
    def lip(q, n): u = unit(q); return (up(q) < above + .30) & (np.cos(np.arctan2(u[:, 1], u[:, 0]) * max(9, int(S0[0] * .9)) + seed) > -.35)
    def mott(q, n): u = unit(q); return field(u[:, 0] * S0[0] * .9 + 60 + seed * 7, u[:, 1] * S0[0] * .9 + 60, 7.5, seed) > .62
    M = [("mott", mott)] + ([("lip", light), ("fold", deep)] if folds else [("lip", lip)]) + ([("under", lambda q, n: on(q, .10) & ~on(q)), ("patch", lambda q, n: on(q))] if P else []) + [("glow", lambda q, n: (up(q) < above + 1.7 / S0[2]) & (q[:, 1] > -.05))]
    return Round(c, R, R * .90, H, of="skin", own=own, marks=M, above=above)


def stalk(x, y, top, r0, r1, bend=0., own=.4):
    """A thick stalk that swells at its foot, fibres down it; the light of the gills falls on its upper end."""
    a = np.array([x, y, -1.]); b = np.array([x + bend * .3, y, top * .34]); c = np.array([x + bend, y, top]); r = r0 * .45 + r1 * .55; grain = ("grain", lambda q, n: np.cos(q[:, 1] * r0 * 1.5 + abs(x) * 3.1) < -.72)
    return [Round((x, y, r0 * .30), r0 * 1.10, r0, r0 * .62, of="stem", own=own), Limb(a, b, r0 * 1.02, r, of="stem", own=own, marks=[grain, ("dim", lambda q, n: q[:, 0] > .40), ("lit", lambda q, n: q[:, 0] > .72)]), Limb(b, c, r, r1, of="lit", own=own)]


def bun(x, y, z, R, H, seed, patches, own=.5):
    """Plump: a broad cap with a rounder one sunk into it, a little to the side, so that it is no ball."""
    W = ((x, y, z), (R, R * .90, H * .94)); return [cap((x, y, z), R, H * .86, seed, -.34, patches, own=own, whole=W), cap((x - R * .07, y - R * .06, z + H * .10), R * .80, H * .94, seed, .10, patches, own=own, whole=W)]


def bonnet(x, y, z, R, H, seed, folds, own=.5):
    """High and soft, as of cloth, with a hem that stands out."""
    return [cap((x, y, z), R, H * .46, seed, -.36, folds=folds, own=own), cap((x, y - R * .03, z + H * .06), R * .90, H, seed, -.02, folds=folds, own=own, whole=((x, y, z), (R, R * .90, H)))]


SETS = dict(
    great=[lambda: [*stalk(0, 0, 26, 8.6, 6.6), *bun(0, 0, 25, 21.5, 18, 11, (8, .17, .27)), *stalk(-16, 7, 9, 4.6, 3.4, bend=-1.2, own=.7), *bun(-17.2, 7, 9.4, 9.6, 8.4, 23, (5, .24, .36), own=.7)],
           lambda: [*stalk(0, 0, 22, 8.2, 6.4, bend=.6), *bonnet(.6, 0, 23, 18.5, 23, 12, 9), *stalk(14.5, 6.5, 8, 4.4, 3.2, bend=1.0, own=.7), *bonnet(15.6, 6.5, 8.6, 8.6, 10.4, 25, 7, own=.7)],
           lambda: [*stalk(-5, -2, 33, 7.4, 5.6, bend=-3), *bun(-8, -2, 31, 17, 14.5, 31, (7, .19, .29)), *stalk(6.4, 1, 18, 6.6, 5.0, bend=4.6, own=.6), *bun(11, 1, 17.6, 13.8, 11.8, 37, (6, .20, .31), own=.6), *stalk(-14, 8, 5.4, 3.8, 2.8, bend=-1, own=.3), *bun(-15, 8, 5.8, 7.0, 6.2, 41, (4, .26, .40), own=.3)]],
    middling=[lambda: [*stalk(-1, 0, 12, 4.8, 3.7, bend=-.6), *bun(-1.6, 0, 12.4, 11.4, 9.6, 51, (7, .22, .34)), *stalk(8.6, 4.4, 4.6, 3.0, 2.2, bend=.6, own=.7), *bun(9.2, 4.4, 5, 6.0, 5.2, 53, (4, .28, .40), own=.7)],
              lambda: [*stalk(0, 0, 11, 4.7, 3.7, bend=.4), *bonnet(.4, 0, 11.8, 9.8, 12.2, 55, 7), *stalk(-8.6, 4.4, 4.4, 2.8, 2.1, bend=-.6, own=.7), *bonnet(-9.2, 4.4, 4.9, 5.2, 6.2, 57, 5, own=.7)],
              lambda: [*stalk(-3.4, -1, 16, 4.5, 3.3, bend=-2), *bun(-5.4, -1, 15.6, 9.0, 7.8, 61, (6, .24, .36)), *stalk(4.6, 1, 8.8, 4.1, 3.1, bend=2.4, own=.6), *bun(7, 1, 9, 7.6, 6.6, 63, (5, .26, .38), own=.6), *stalk(-9, 5.4, 3, 2.5, 1.8, bend=-.4, own=.3), *bun(-9.4, 5.4, 3.5, 4.3, 3.9, 67, (3, .32, .46), own=.3)]])
DROPS = dict(great=((-12, 3), (-9, 5), (-5, 2), (1, 3), (5, 5), (10, 3)), middling=((-5, 3), (-1, 2), (5, 3)))            # of a bonnet: (across, how long)


def made(kind, k, of):
    U = stuffs(of); big = kind == "great"; P = see(SETS[kind][k](), U, (-36, 37, -66, 14) if big else (-20, 21, -36, 10), sub=2 if big else 3, far=.8); o = {}
    for (r, c), (s, t, i) in P.items():
        down, side, up, left = (q not in P for q in ((r + 1, c), (r, c + 1), (r - 1, c), (r, c - 1)))
        if s != "glow":
            if s in ("stem", "lit", "grain") and P.get((r - 1, c), ("",))[0] == "glow": s, t = "lit", 3             # (right under its edge)
            if (down or side) and not (up or left): t = max(0, t - 1)
        o[r, c] = (s, t, i)
    for x, long in DROPS[kind] if k == 1 else ():
        at = [r for (r, c), v in o.items() if c == x and v[0] == "glow"]
        if not at: continue
        r = min(at)
        while o.get((r + 1, x), ("",))[0] == "glow": r += 1
        for n in range(1, long + 1):
            if o.get((r + n, x), ("",))[0] in ("skin", "lip", "fold", "mott"): break
            o[r + n, x] = ("glow", 0 if n < long - 1 else 1 if n < long else 2, -1)
    return sheet(o, U)


def great(k, of): return made("great", k, of)
def middling(k, of): return made("middling", k, of)


PUFF = ramp("#564c6c", "#756a8a", "#9a8ea6", "#bfb2be", "#ded2d2", "#f3e9e2", "#fffaf4")
PUFFS = [[(-3.0, 0, 6.2, 4.6, 1), (5.6, 2.8, 4.0, 3.0, 0)], [(.6, -.8, 7.2, 5.2, 1), (-7.2, 2.6, 3.6, 2.7, 0), (7.4, 3.6, 2.9, 2.2, 0)], [(-4.8, .4, 4.8, 3.6, 0), (3.2, -1.6, 5.8, 4.3, 1), (7.6, 3.4, 3.0, 2.3, 0), (-.8, 4.2, 2.8, 2.1, 0)]]


def puff(k):
    """Puffballs: round and pale, as soft as bread, small warts all over them in rows that come together at the top, where the old ones have torn open and what is in them is dark."""
    P = PUFFS[k]
    def parts(x, y, z): return [(x - a, (y - Y0 - b) / .80, z - t * .74, r, t, old) for a, b, r, t, old in P]
    def f(x, y, z):
        d = np.full(np.shape(x), 99.)
        for u, v, w, r, t, old in parts(x, y, z):
            s_ = np.sqrt(u * u + v * v + (w * r / t) ** 2) - r
            if old: hole = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); s_ = np.maximum(s_, -np.maximum(hole, t * .45 - w))
            d = np.minimum(d, s_)
        return d
    def dress(x, y, z, n):
        t, which = np.zeros(np.shape(x)), np.zeros(np.shape(x), int)
        for m, (u, v, w, r, top, old) in enumerate(parts(x, y, z)):
            on = np.abs(np.sqrt(u * u + v * v + (w * r / top) ** 2) - r) < .6; up = np.arccos(np.clip(w / top, -1, 1)); row = np.floor(up * r / 2.1 + .5); many = np.maximum(3, np.round(6.2832 * np.sin(np.clip(row * 2.1 / r, .2, 3)) * r / 2.3)); a = (np.arctan2(v, u) / 6.2832 + .5 * np.mod(row, 2) / many) * many; wart = (np.abs(np.mod(a, 1) - .5) < .24) & (np.abs(up * r / 2.1 - row) < .26) & (up > .30)
            t = np.where(on & wart, t - 1.15, t)
            if old: rim = np.hypot(u, v) - r * .20 * (1 + .45 * np.cos(5 * np.arctan2(v, u) + k)); t = np.where((rim < 1.1) & (rim > -.2) & (w > 0), t + .7, t); within = (rim < .1) & (w > 0); t = np.where(within, -1.2, t); which = np.where(within, 1, which)
        return t, which
    s = seen(f, 28, 16, 8, 16, [PUFF, ramp("#3a2f4c", "#4a3d5e", "#5e4f72", "#74648a")], dress, fine=4, base=.7, sun=3.9, fill=1.3, close=1.6, shade=.46, cast=False, stride=.7, steps=110); return s


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "great"; big = what == "great"; L = [(puff(k), .1) for k in range(3)] if what == "puff" else [(globals()[what](k, of), .1) for of in (("blue", "violet") if big else SKIN) for k in range(3)]
    print(board(L, sys.argv[1], ground="/tmp/edit/trees/thread.png", apart=66 if big else 40 if what == "middling" else 26, zoom=4 if big else 5, high=92 if big else 52 if what == "middling" else 32))
