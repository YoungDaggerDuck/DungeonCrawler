#!/usr/bin/env python3
"""
The light thieves (milestone 29; the owner chose them of picture 120, 29 December 2026): knee-high, of wax that has run down round its own foot, a flame for hair, two great dark eyes. Drawn again as one body for the game, since what walks keeps its colours: a candle has no legs, so it hops, low as it lands and a little longer as it is up,
and that is all its walk is. Its flame is a picture of its own, laid on by the game, since it burns whatever its owner does; and is out while it has something on its head, so as not to burn it.

    python3 -W ignore tools/mockups/wick.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import stoves  # noqa: E402
from beds import Thing, ball, rod  # noqa: E402
from block import ramp  # noqa: E402
from smallplaces import TIMBER  # noqa: E402

WAX = ramp("#8a5a52", "#b67c60", "#dba476", "#f2c894", "#fce3b8", "#fff3d8", "#fffcf0"); WICK = ramp("#2a1c22", "#3a2830", "#4c363c", "#5e464a", "#725a5a", "#8a7070", "#a68c88")
EYE, GLINT, BLUSH = (38, 22, 34), (255, 255, 255), (238, 150, 112)
SIZE = 0.80                                                                                                          # knee-high to the explorer
WAYS = ("south", "east", "west", "north"); HOLDS = ("free", "torch", "tray"); SHAPES = ("rest", "low", "long")


def body(way="south", holds="free", shape="rest", shut=False):
    """One of them. holds: nothing; a torch in one hand; both hands up under something on its head. shape: as it stands, as it lands, as it is up."""
    turn = dict(south=0.0, east=90.0, west=-90.0, north=180.0)[way]; c, s_ = np.cos(np.radians(turn)), np.sin(np.radians(turn)); wide, tall = dict(rest=(1.0, 1.0), low=(1.12, 0.86), long=(0.93, 1.09))[shape]
    # Its own places: x to its left hand as one looks at it, y forward; turned the way it goes.
    def own(x, y): return (x * c - y * s_, x * s_ + y * c)
    def at(a, b): return (a * c + b * s_, -a * s_ + b * c)
    v = Thing(); y0 = -5.2
    def lump(t): return 0.75 * np.sin(3 * t + 0.6) + 0.45 * np.sin(5 * t + 2.0)
    def wax(x, y, z):
        a, b = own(x, y - y0); a, b, z = a / wide, b / wide, z / tall; r = np.hypot(a, b); t = np.arctan2(b, a)
        foot = np.sqrt((r / (6.5 + lump(t))) ** 2 + (z / 3.4) ** 2 + 1e-9) - 1; foot = foot * 3.0
        side = np.interp(z, (0, 2, 5, 8, 10.5, 13.4, 15.2, 16.4), (5.3, 5.0, 4.5, 4.7, 5.1, 4.9, 4.2, 3.2)); tube = np.maximum(np.maximum(r - side, z - 15.6 + 0.22 * np.maximum(0, 3.4 - r)), -z)
        # What has run down its sides.
        for (q, low, w) in ((0.9, 9.4, 1.0), (2.5, 7.6, 1.15), (3.9, 9.8, 0.95), (5.4, 6.8, 1.1)):
            px, py = 4.6 * np.cos(q), 4.6 * np.sin(q); drip = np.maximum(np.hypot(a - px, b - py) - w, np.maximum(low - z, z - 15.0)); tube = np.minimum(tube, np.minimum(drip, np.sqrt((a - px) ** 2 + (b - py) ** 2 + (z - low) ** 2) - w * 1.12))
        k = 1.6; h_ = np.clip(0.5 + 0.5 * (tube - foot) / k, 0, 1); return (tube * (1 - h_) + foot * h_ - k * h_ * (1 - h_)) * 0.72 * min(wide, tall)
    # (Wax lets light through: nearest its flame it is brightest, whichever way it faces.)
    v.add(wax, WAX, lambda x, y, z, n: -0.25 + 1.5 * np.clip((z / tall - 5.0) / 9.0, 0, 1) + 0.3 * (z > 14.4 * tall))
    def arm(e, up):
        (ax, ay), (bx, by) = at(e * 4.4 * wide, 0.6), at(e * (6.9 if not up else 6.5) * wide, 2.4 if not up else 1.0); hi = (3.2 if not up else 13.8 if holds == "torch" else 15.6) * tall
        v.add(lambda x, y, z: np.minimum(rod(x, y, z, (ax, y0 + ay, 7.4 * tall), (bx, y0 + by, hi), 1.35), ball(x, y, z, (bx, y0 + by, hi), 1.65)), WAX, lambda x, y, z, n: 0.35)
        return bx, by, hi
    aside = way in ("east", "west")
    if holds == "torch" and aside:
        # From a side it holds it out before it.
        (ax, ay), (bx, by), hi = at(0.0, 3.6), at(0.0, 7.4), 9.6 * tall; v.add(lambda x, y, z: np.minimum(rod(x, y, z, (ax, y0 + ay + 2.0, 7.4 * tall), (bx, y0 + by + 1.6, hi), 1.35), ball(x, y, z, (bx, y0 + by + 1.6, hi), 1.65)), WAX, lambda x, y, z, n: 0.35); left = (bx, by + 1.6, hi)
    else:
        left = arm(1 if way != "east" else -1, holds in ("torch", "tray"))
        if not aside: arm(-1, holds == "tray")
    if aside and holds == "free": (bx, by) = at(0.4, 1.8); v.add(lambda x, y, z: np.minimum(rod(x, y, z, (0.0, y0 + 3.6, 7.6 * tall), (bx * 1.4, y0 + 5.4, 3.6 * tall), 1.35), ball(x, y, z, (bx * 1.4, y0 + 5.4, 3.6 * tall), 1.6)), WAX, lambda x, y, z, n: 0.4)
    if holds == "torch":
        bx, by, hi = left; (ox, oy) = at(2.0, 0.6) if not aside else at(0.0, 2.2); v.add(lambda x, y, z: rod(x, y, z, (bx - 0.2 * ox, y0 + by, hi - 3.2), (bx + 0.5 * ox, y0 + by + 0.5 * oy, hi + 5.4), 1.05), TIMBER, lambda x, y, z, n: 0.5); v.add(lambda x, y, z: rod(x, y, z, (bx + 0.42 * ox, y0 + by + 0.42 * oy, hi + 4.4), (bx + 0.55 * ox, y0 + by + 0.55 * oy, hi + 6.4), 1.5), WICK, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: rod(x, y, z, (0, y0, 14.6 * tall), (0.4, y0, 17.2 * tall), 0.62), WICK, lambda x, y, z, n: 0.2)
    v.parts = [(lambda x, y, z, f=f: f(x / SIZE, y / SIZE, z / SIZE) * SIZE, t, (lambda x, y, z, n, g=g: g(x / SIZE, y / SIZE, z / SIZE, n)) if g else None) for f, t, g in v.parts]
    q = v.picture(w=26, back=12, front=4, high=26); q.lit = np.zeros(q.on.shape, bool)
    # Its eyes: by hand, each two broad and three high, a glint in the upper left of each.
    row = q.oy + int(round((y0 - 9.4 * tall + (0 if way != "south" else 3.6)) * SIZE))
    def eye(x):
        for j in range(3):
            for i in range(2):
                yy, xx = row - 1 + j, q.ox + x + i
                if q.on[yy, xx]: q.rgb[yy, xx] = EYE if not shut or j == 1 else q.rgb[yy, xx]
        if not shut: q.rgb[row - 1, q.ox + x] = GLINT
    if way == "south": eye(-3); eye(1); q.rgb[row + 2, q.ox - 4] = q.rgb[row + 2, q.ox + 3] = BLUSH
    if way == "east": eye(1); q.rgb[row + 2, q.ox] = BLUSH
    if way == "west": eye(-3); q.rgb[row + 2, q.ox - 1] = BLUSH
    return q


FLAMES = [
    ["...w...", "...y...", "..yw...", "..ywy..", ".oywwy.", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
    ["....w..", "...y...", "...yw..", "..ywy..", "..ywwyo", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
    ["..w....", "...y...", "...wy..", "..ywy..", ".oywwy.", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
    [".......", "...w...", "...y...", "..ywy..", "..ywwy.", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
    ["...w...", ".......", "...yw..", "..yww..", ".oywwy.", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
    ["...y...", "...w...", "..yw...", "..ywy..", ".oywwyo", ".oywwyo", ".oywwyo", "..oyyo.", "...oo.."],
]
FIRE = dict(o=(255, 158, 48), y=(255, 216, 98), w=(255, 248, 214))


def flame(k):
    from kit import Sheet
    rows = FLAMES[k]; q = Sheet(7, 9, 3, 9); q.lit = np.zeros((9, 7), bool)
    for y, r in enumerate(rows):
        for x, ch in enumerate(r):
            if ch in FIRE: q.on[y, x] = q.lit[y, x] = True; q.rgb[y, x] = FIRE[ch]
    return q


HILL = ramp("#6a4038", "#94604a", "#bd8860", "#dcae7e", "#f0d0a0", "#fbe8c6", "#fffaea"); BRASS = ramp("#3c2414", "#6a421a", "#9c6a22", "#cc9632", "#f0c254", "#fce492", "#fffbd8"); IRONS = ramp("#1e1a22", "#302a34", "#484050", "#665c6c", "#8a8090", "#b2aab4", "#dcd6da")
BLUEY = ramp("#0f3a4c", "#17586a", "#24868e", "#3cb8b0", "#7ce4cc", "#c4fae6", "#ffffff"); ROSY = ramp("#3a1a48", "#5a2a74", "#8444a4", "#b06ccc", "#d8a0ea", "#f2d2fa", "#ffffff")
SMALL = [["..w..", ".yw..", ".ywy.", ".oyo.", "..o.."], ["..w..", "..wy.", ".ywy.", ".oyo.", "..o.."], [".....", "..w..", ".ywy.", ".oyo.", "..o.."], ["...w.", "..wy.", ".ywy.", ".oyo.", "..o.."], ["..w..", ".yw..", ".yww.", ".oyo.", "..o.."], [".w...", ".yw..", ".ywy.", ".oyo.", "..o.."]]


def hill():
    """Their heap, three tiles by two: a hill of all the wax that ever ran down there, in steps, and stuck in it whatever has a light: torches, two lanterns, candles, crystals; and on its top a star that somebody has lost. What burns is laid on it afterwards, a frame at a time."""
    v = Thing(); y0 = -14.0; fires = []
    def step(x, y, z, rx, ry, low, high, seed):
        t = np.arctan2((y - y0) / ry, x / rx); r = np.sqrt((x / rx) ** 2 + ((y - y0) / ry) ** 2) + 1e-9; edge = 1 + 0.035 * np.sin(5 * t + seed) + 0.030 * np.sin(9 * t + 2.3 * seed); d = (r - edge) * min(rx, ry); drop = np.maximum(0, np.sin(11 * t + seed * 3.1)) ** 2 * 1.4
        return np.maximum(d - 0.10 * np.maximum(high - z, 0) - drop * np.clip((high - z) / 4, 0, 1) * 0.6, np.maximum(z - high, low - z))
    def soft(a, b, k): m = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1); return b * (1 - m) + a * m - k * m * (1 - m)
    def wax(x, y, z): return soft(soft(step(x, y, z, 23.5, 13.6, -1, 3.6, 0.4), step(x, y, z, 17.5, 10.0, 0, 8.4, 1.7), 1.2), step(x, y, z, 10.6, 6.2, 0, 13.2, 3.1), 1.2) * 0.78
    v.add(wax, HILL, lambda x, y, z, n: 0.25 + 0.06 * z + 0.5 * (n[..., 2] > 0.8))
    def torch(a, b, z0, da, up):
        tip = (a + da, b + 0.6, z0 + up); v.add(lambda x, y, z: rod(x, y, z, (a, b, z0 - 2), tip, 1.15), TIMBER, lambda x, y, z, n: 0.5); v.add(lambda x, y, z: rod(x, y, z, (tip[0] - 0.12 * da, tip[1], tip[2] - 1.4), tip, 1.7), WICK, lambda x, y, z, n: 0.4); fires.append((tip[0], tip[1] - tip[2] - 0.6, 7))
    def candle(a, b, z0, h_, r=1.5): v.add(lambda x, y, z: np.minimum(np.maximum(np.hypot(x - a, y - b) - r, np.maximum(z0 - 1 - z, z - z0 - h_)), np.sqrt((x - a) ** 2 + (y - b) ** 2 + ((z - z0) * 1.4) ** 2) - r - 1.0), WAX, lambda x, y, z, n: 0.3 + 0.10 * (z - z0)); fires.append((a, b - z0 - h_ - 0.4, 5))
    def lantern(a, b, z0):
        v.add(lambda x, y, z: np.maximum(np.hypot(x - a, y - b) - 2.5, np.abs(z - z0 - 3.8) - 2.8), stoves.FLAME, lambda x, y, z, n: 0.6 + 1.0 * (np.abs(x - a) < 1.0)); v.add(lambda x, y, z: np.minimum(np.maximum(np.hypot(x - a, y - b) - 3.3, np.abs(z - z0 - 0.4) - 0.8), np.maximum(np.hypot(x - a, y - b) - 3.4 + 0.55 * np.clip(z - z0 - 6.6, 0, 9), np.abs(z - z0 - 8.4) - 1.9)), BRASS, lambda x, y, z, n: 0.3)
        for q in (0.8, 2.4, 3.9, 5.5): v.add(lambda x, y, z, q=q: rod(x, y, z, (a + 2.8 * np.cos(q), b + 2.8 * np.sin(q), z0), (a + 2.8 * np.cos(q), b + 2.8 * np.sin(q), z0 + 7), 0.45), BRASS, lambda x, y, z, n: 0.4)
    def gem(a, b, z0, l, w, tones, lean): v.add(lambda x, y, z: np.maximum(np.abs((x - a - lean * (z - z0)) * 0.9 + (y - b) * 0.35), np.abs((y - b) * 0.9 - (x - a - lean * (z - z0)) * 0.35)) * 0.9 - w * np.clip((z0 + l - z) / (l * 0.45), 0, 1), tones, lambda x, y, z, n: 0.9) if False else v.add(lambda x, y, z: np.maximum(np.maximum(np.abs((x - a - lean * (z - z0)) * 0.9 + (y - b) * 0.35), np.abs((y - b) * 0.9 - (x - a - lean * (z - z0)) * 0.35)) - w * np.clip((z0 + l - z) / (l * 0.45), 0, 1), z0 - 2 - z) * 0.8, tones, lambda x, y, z, n: 0.9)
    torch(-19.0, -12.0, 3.0, -3.6, 11.0); torch(18.4, -13.0, 3.0, 4.0, 10.0); torch(-9.4, -16.4, 8.0, -3.0, 12.0); torch(9.8, -17.0, 8.0, 3.4, 11.4)
    lantern(-13.6, -7.4, 3.4); lantern(14.4, -7.0, 3.4)
    candle(-5.6, -5.0, 3.4, 5.0); candle(-1.6, -3.4, 3.4, 3.2); candle(6.4, -4.6, 3.4, 4.2); candle(-20.4, -5.6, 0.6, 4.6, 1.6); candle(20.8, -5.0, 0.6, 5.6, 1.6); candle(3.4, -8.4, 8.2, 3.6); candle(-5.2, -10.4, 8.2, 4.4)
    gem(-9.0, -9.4, 7.6, 7.6, 1.9, BLUEY, -0.18); gem(9.2, -9.8, 7.6, 6.6, 1.8, ROSY, 0.2); gem(2.4, -2.6, 3.0, 4.6, 1.5, BLUEY, 0.1); gem(-17.0, -3.2, 0.4, 4.4, 1.5, ROSY, -0.1)
    def star(x, y, z): X, Z = x - 0.2, z - 21.6; r, t = np.hypot(X, Z), np.arctan2(X, Z); return np.maximum((r - 7.4 * (0.54 + 0.46 * np.cos(5 * t))) * 0.6, np.abs(y - y0 - 0.4) - 1.6)
    v.add(star, stoves.FLAME, lambda x, y, z, n: 2.0 + 1.4 * np.exp(-((np.hypot(x - 0.2, z - 21.6) / 2.6) ** 2)))
    s = v.picture(w=58, back=30, front=3, high=34); s.fires = fires; stoves.glows(s, (stoves.FLAME, 1)); s.lit |= s.on & (s.kind == 0) & (s.tone >= 5); return s                    # (light comes up through the wax, too)


def heap(k, base=[None]):
    """The heap, a frame of its burning."""
    from kit import Sheet
    if base[0] is None: base[0] = hill()
    b = base[0]; q = Sheet(b.on.shape[1], b.on.shape[0], b.ox, b.oy); q.rgb[:], q.on[:] = b.rgb, b.on; q.lit = b.lit.copy()
    for i, (x, row, size) in enumerate(b.fires):
        rows = (FLAMES if size == 7 else SMALL)[(k + i * 2) % 6]; w, h_ = len(rows[0]), len(rows)
        for y, r in enumerate(rows):
            for a, ch in enumerate(r):
                yy, xx = q.oy + int(round(row)) - h_ + 1 + y, q.ox + int(round(x)) - w // 2 + a
                if ch in FIRE and 0 <= yy < q.on.shape[0] and 0 <= xx < q.on.shape[1]: q.on[yy, xx] = q.lit[yy, xx] = True; q.rgb[yy, xx] = FIRE[ch]
    return q


def stump(k):
    """Candles burned down on a stone, their wax run over its edge: three ways, each in six frames."""
    from kit import Sheet
    v = Thing(); y0 = -6.4; fires = []; at = [((-3.4, -7.6, 6.0), (2.2, -9.0, 8.4), (4.4, -4.6, 3.6), (-0.8, -4.2, 4.2)), ((-2.6, -8.6, 7.6), (3.6, -7.6, 4.8), (0.2, -4.4, 3.0)), ((0.4, -8.4, 9.0), (-4.2, -5.6, 4.0), (4.2, -5.4, 5.4))][k // 6]
    v.add(lambda x, y, z: np.sqrt((x / 7.4) ** 2 + ((y - y0) / 5.4) ** 2 + (z / 3.6) ** 2 + 1e-9) * 4 - 4, stoves.FIELD, lambda x, y, z, n: -0.4)
    def run(x, y, z): t = np.arctan2(y - y0, x); return np.maximum(np.sqrt((x / (6.2 + 0.9 * np.sin(5 * t + k // 6))) ** 2 + ((y - y0) / (4.7 + 0.7 * np.sin(5 * t + k // 6))) ** 2 + ((z - 2.0) / 2.6) ** 2 + 1e-9) * 3.4 - 3.4, -z)
    v.add(run, HILL, lambda x, y, z, n: 0.5)
    for (a, b, h_) in at: v.add(lambda x, y, z, a=a, b=b, h_=h_: np.minimum(np.maximum(np.hypot(x - a, y - b) - 1.5, np.maximum(2 - z, z - 3.4 - h_)), np.sqrt((x - a) ** 2 + (y - b) ** 2 + ((z - 4.0) * 1.3) ** 2) - 2.4), WAX, lambda x, y, z, n: 0.3 + 0.10 * z); fires.append((a, b - 3.8 - h_))
    q = v.picture(w=20, back=14, front=2, high=22); q.lit = np.zeros(q.on.shape, bool)
    for i, (x, row) in enumerate(fires):
        rows = SMALL[(k % 6 + i * 2) % 6]
        for y, r in enumerate(rows):
            for a, ch in enumerate(r):
                yy, xx = q.oy + int(round(row)) - 4 + y, q.ox + int(round(x)) - 2 + a
                if ch in FIRE and 0 <= yy < q.on.shape[0] and 0 <= xx < q.on.shape[1]: q.on[yy, xx] = q.lit[yy, xx] = True; q.rgb[yy, xx] = FIRE[ch]
    return q


LOOKS = [(w, h, s) for h in HOLDS for s in SHAPES for w in WAYS] + [(w, "free", "shut") for w in WAYS]
WRITTEN = [("Wicks", lambda: [body(w, h, s) if s != "shut" else body(w, h, "rest", True) for w, h, s in LOOKS], "A light thief: with free hands, a torch in one, and both up under what lies on its head; of each as it stands, lands and is up; of each from the south, east, west and north; and then with its eyes shut."), ("WickFlames", lambda: [flame(k) for k in range(len(FLAMES))], "The flame on its head, burning."),
           ("WickHeaps", lambda: [heap(k) for k in range(6)], "Their heap, three tiles by two, burning."), ("WickCandles", lambda: [stump(k) for k in range(18)], "Candles burned down on a stone: three ways, each in six frames.")]

if __name__ == "__main__":
    from PIL import Image
    k = 7; cell, high = 28, 40; rows = [[(w, h, "rest") for w in WAYS] for h in HOLDS] + [[("south", "free", s) for s in SHAPES] + [("south", "free", "shut")], [("east", "tray", s) for s in SHAPES]]; im = np.zeros((high * len(rows), cell * 4, 3)); im[:] = (98, 76, 58)
    for j, r in enumerate(rows):
        for i, (w, h, s) in enumerate(r):
            q = body(w, h, s if s != "shut" else "rest", s == "shut"); y0, x0 = (j + 1) * high - 5, i * cell + cell // 2
            for y, x in zip(*np.nonzero(q.on)): im[y0 - q.oy + y, x0 - q.ox + x] = q.rgb[y, x]
            if h != "tray":
                f = flame((i + j) % 6); tall = dict(rest=1.0, low=0.86, long=1.09).get(s, 1.0); top = y0 + int(round((-5.2 - 16.6 * tall) * SIZE))
                for y, x in zip(*np.nonzero(f.on)): im[top - f.oy + y + 1, x0 - f.ox + x] = f.rgb[y, x]
    im = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
