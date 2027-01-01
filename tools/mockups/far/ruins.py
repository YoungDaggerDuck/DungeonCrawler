# What is left of the city on the isle of ruins, gone over on 1 January 2027 (the owner: "take a round realle reviewing and stress testing all designs etc."): columns with flutes, drums and a capital of leaves, whole, broken and fallen; the gate, strong enough to have stood so long; the basin with water one can look into. The stone face, the cypresses, the walls and the floors were good.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/ruins.py <out.png> [column|fallen|gate|basin]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from solid import seen  # noqa: E402

F = np.float64
IVORY = ramp("#544e4c", "#716961", "#948a7a", "#b7ab94", "#d4c8ad", "#eae0c8", "#fbf6e8")
PALE = ramp("#4f4649", "#6f6364", "#97887f", "#c0b19c", "#ddd0b6", "#f2e8d0", "#fffaf0")
GREEN = ramp("#41562b", "#546b31", "#6a8138", "#829841", "#9bb04d", "#b6c862")
IVY = ramp("#1f3f34", "#2a5638", "#3b7340", "#57944a", "#82b855", "#b7da72")
Y0 = -7.0
LEAF = [["bl.", "llm", ".m."], [".bl", "llm", ".md"], ["bb.", "blm", ".ld"], [".b.", "blm", "lmd"], ["bl", "lm"], ["bl", "md"]]


def box(x, y, z, a, b, lo, hi): return np.maximum(np.maximum(np.abs(x) - a, np.abs(y) - b), np.maximum(lo - z, z - hi))


def ivy(s, way, many, seed, loose=2.2):
    """Ivy along a line of places (pixels from the foot, across and up): whole leaves, each over the last, dark where they lie on the stone; the stem itself is hidden."""
    V = np.asarray(IVY, F); P = np.asarray(way, F); T = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(P, axis=0).T))]); order = np.argsort([h(k, seed, 61) for k in range(many)])
    for k in order:
        t = T[-1] * (k + h(k, seed, 62)) / many; i = min(len(P) - 2, int(np.searchsorted(T, t, "right") - 1)); u = (t - T[i]) / max(1e-6, T[i + 1] - T[i]); x, y = P[i] * (1 - u) + P[i + 1] * u; x += loose * 2 * (h(k, seed, 63) - .5); y += loose * 1.4 * (h(k, seed, 64) - .5); rows = LEAF[int(h(k, seed, 65) * len(LEAF))]; a0, b0 = int(round(s.oy - y - 2)), int(round(s.ox + x - 1)); M = np.zeros_like(s.on); light = 0.9 * (h(k, seed, 66) - .5) - .035 * max(0, x)
        for j, r in enumerate(rows):
            for q, c in enumerate(r):
                if c != "." and 0 <= a0 + j < s.on.shape[0] and 0 <= b0 + q < s.on.shape[1]: M[a0 + j, b0 + q] = True; s.rgb[a0 + j, b0 + q] = V[int(np.clip(round(dict(b=4.2, l=3.2, m=2.2, d=1.4)[c] + light), 0, 5))]
        e = (np.roll(M, 1, 0) | np.roll(M, 1, 1)) & s.on & ~M; s.rgb[e] = (np.asarray(s.rgb, F)[e] * .74).round(); s.on |= M
    return s


def fluted(th, many=13): return np.cos(th * many)


COLUMNS = [dict(high=40, whole=True, seed=1), dict(high=40, whole=True, seed=4, chipped=True), dict(high=24, seed=2, slant=.55), dict(high=14, seed=3, slant=-.5), dict(high=18, seed=6, slant=.35)]


def column(k):
    """A column: a square foot, a round one, a shaft in drums with flutes down it, and, where it still has it, a capital of leaves under its slab. Two stand whole, one of them with a corner gone; three are broken off."""
    q = COLUMNS[k]; seed, high, whole = q["seed"], q["high"], q.get("whole", False); top = high - 9 if whole else high
    def around(x, y): u, v = x, (y - Y0) / .90; return np.hypot(u, v) + 1e-6, np.arctan2(v, u)
    def brk(x, y): return top + q.get("slant", 0) * x - .22 * (y - Y0) + 3.2 * (field(x * 1.0 + 40, y * 1.0 + 40, 2.6, seed) - .5) + 1.4 * np.sign(field(x + 9, y + 9, 1.7, seed + 1) - .5)
    def f(x, y, z):
        R, th = around(x, y); v = y - Y0; d = box(x, v, z, 7.4, 6.6, -1, 2.6); d = np.minimum(d, np.hypot(np.maximum(R - 5.2, 0), z - 3.9) - 1.3); d = np.minimum(d, np.maximum(R - 5.2, np.abs(z - 3.9) - 1.3)); r = 4.7 - .75 * np.clip(z / 34, 0, 1) + .16 * fluted(th); shaft = np.maximum(R - r, 4 - z)
        if whole:
            shaft = np.maximum(shaft, z - top - 1); d = np.minimum(d, shaft); d = np.minimum(d, np.hypot(np.maximum(R - 4.1, 0), z - top) - .85); up = np.clip((z - top) / 6.0, 0, 1); bell = 4.4 + 1.9 * up ** 1.6 + .8 * np.cos(8 * th) * np.clip(np.sin(up * 6.2832 * 1.0), 0, 1); d = np.minimum(d, np.maximum(np.maximum(R - bell, top - z), z - top - 6.2)); slab = box(x, v, z, 6.5 - .7 * np.exp(-(v / 2.6) ** 2), 5.2 - .7 * np.exp(-(x / 3.0) ** 2), top + 6.0, top + 8.8); slab = np.maximum(slab, -box(x - .3, v + .2, z, 1.5, 1.25, top + 7.2, top + 12)); d = np.minimum(d, slab)
            if q.get("chipped"): d = np.maximum(d, 4.4 - np.sqrt((x - 7.4) ** 2 + (v - 4.8) ** 2 + (z - top - 8.8) ** 2)); d = np.maximum(d, 2.6 - np.sqrt((x + 4.8) ** 2 + (v - 3.4) ** 2 + (z - 17) ** 2))
        else: d = np.minimum(d, np.maximum(shaft, (z - brk(x, y)) * .7))
        for n, (a, b, r_, z_) in enumerate(((9.0, 4.4, 2.6, 1.0), (-8.6, 5.2, 1.9, .6)) if not whole else ((8.8, 5.0, 1.7, .5),)): w = .8 * (field(x * 1.1 + 20 * n, y * 1.1 + z, 1.8, seed + 7 + n) - .5); d = np.minimum(d, (np.sqrt((x - a) ** 2 + ((v - b) / .9) ** 2 + ((z - z_) / .8) ** 2) - r_ + 1.6 * w) * .7)
        return d
    def dress(x, y, z, n):
        R, th = around(x, y); v = y - Y0; t = np.zeros(np.shape(x)); on = (R < 5.3) & (z > 5) & (z < top - .8) & (n[:, 2] < .6); t += on * (1.05 * np.clip(-fluted(th) - .1, 0, 1) * -1 + .35 * np.clip(fluted(th), 0, 1)); joints = (14.0, 24.0) if whole else (13.0,); t -= sum(1.3 * (on & (np.abs(z - j) < .45)) for j in joints); crack = on & (np.abs(x - 1.1 - .9 * np.sin(z * .55 + seed) - .10 * (z - 12)) < .36) & (z > 8) & (z < 21); t -= 1.5 * crack * (seed in (4, 2, 6))
        if whole: up = (z - top) / 6.0; bell = (up > 0) & (up < 1.02) & (R < 7.4); t += bell * (.9 * np.cos(8 * th + 3.14 * (up > .5)) - .8 * (np.abs(up - .5) < .09)); slab = z > top + 6.05; flat = slab & (n[:, 2] > .6); t += .2 * slab - .9 * (slab & (np.abs(z - top - 7.3) < .35) & (n[:, 2] < .5)); t -= .85 * (flat & (np.maximum(np.abs(x) - 5.0, np.abs(v) - 3.8) > -.55) & (np.maximum(np.abs(x) - 5.0, np.abs(v) - 3.8) < .1)) + .8 * (flat & (field(x * 1.0 + 12, v * 1.0 + 12, 2.2, seed + 6) < .30)) + 1.1 * (flat & (np.abs(x - 2.6 - .7 * np.sin(v * 1.3)) < .3) & (v > -1))
        else: face = (R < 5.2) & (n[:, 2] > .45) & (z > 7); t += .55 * face - .7 * (face & (field(x + 30, y + 30, 1.3, seed + 4) < .36))
        t -= .9 * (field(x * 1.0 + z * .3, z * 1.0 + y * .4, 2.6, seed + 9) < .24); return t
    s = seen(f, 30, 18, 6, 54, IVORY, dress, fine=4, base=1.35, sun=3.6, fill=1.3, close=1.5, shade=.44, cast=False, stride=.72, steps=120)
    if k == 0: ivy(s, [(-6, 3), (-4, 9), (1, 14), (4, 19), (3, 25), (-1, 29)], 24, 11)
    elif k == 1: ivy(s, [(6, 2), (5, 8), (2, 12)], 10, 12)
    elif k == 2: ivy(s, [(-6, 2), (-5, 9), (-2, 15), (3, 20)], 20, 13)
    elif k == 3: ivy(s, [(6, 2), (3, 8), (-3, 12)], 15, 14, 2.8)
    else: ivy(s, [(-5, 3), (0, 7), (4, 12), (3, 18)], 15, 15)
    return s


def fallen(k=0):
    """A column that came down: a length of it lies in the grass, its broken end toward us, and a drum beside it came to stand on its foot, so that one looks at its face and the hole the pin went in; over two tiles."""
    seed = 20 + k; r0, half, lean = 4.9, 8.6, -.30
    def lying(x, v): a = lean; x = x + 6.4; return x * np.cos(a) + v * np.sin(a), -x * np.sin(a) + v * np.cos(a)
    def upright(x, v): u, w = x - 10.6, (v - .6) / .92; return np.hypot(u, w) + 1e-6, np.arctan2(w, u)
    def f(x, y, z):
        v = y - Y0 - 1.0; u, w = lying(x, v); R, ph = np.hypot(w, z - r0 + .6) + 1e-6, np.arctan2(z - r0 + .6, w); rough = 2.2 * (field(w * 1.0 + 40, z * 1.0 + 40, 2.4, seed) - .5); d = np.maximum(R - r0 - .18 * np.cos(13 * ph), np.abs(u + rough * (u < 0)) - half)
        q, th = upright(x, v); top = 7.4 + .16 * (x - 10.6) - .10 * v; drum = np.maximum(q - 5.3 - .18 * np.cos(13 * th), (z - top) * .9); drum = np.maximum(drum, -np.maximum(np.maximum(np.abs(x - 10.4) - 1.1, np.abs(v - .4) - 1.0), top - 1.6 - z)); d = np.minimum(d, drum)
        for a, b, r_ in ((-.4, 5.4, 2.0), (3.8, 3.6, 1.4), (-15.4, 4.4, 1.3)): d = np.minimum(d, np.sqrt((x - a) ** 2 + (v - b) ** 2 + ((z - .6) / .8) ** 2) - r_)
        return np.maximum(d, -1 - z)
    def dress(x, y, z, n):
        v = y - Y0 - 1.0; u, w = lying(x, v); R, ph = np.hypot(w, z - r0 + .6) + 1e-6, np.arctan2(z - r0 + .6, w); t = np.zeros(np.shape(x)); on = (np.abs(u) < half - .9) & (np.abs(R - r0) < .8); t += on * (-1.5 * np.clip(-np.cos(13 * ph) - .1, 0, 1) + .35 * np.clip(np.cos(13 * ph), 0, 1)); end = (u < -half + 1.6) & (R < r0 - .2) & (n @ np.array([-np.cos(lean), -np.sin(lean), 0]) > .5); t += .9 * end; t -= 1.3 * (on & (np.abs(u - 1.6) < .4))
        q, th = upright(x, v); top = 7.4 + .16 * (x - 10.6) - .10 * v; side = (np.abs(q - 5.3) < .8) & (z < top - .6); t += side * (-1.3 * np.clip(-np.cos(13 * th) - .1, 0, 1) + .35 * np.clip(np.cos(13 * th), 0, 1)); flat = (q < 5.4) & (n[:, 2] > .6) & (z > 4); t -= .9 * (flat & (np.abs(q - 3.9) < .35)) + .9 * (flat & (np.abs(x - 12.4 - .6 * np.sin(v * 1.2)) < .32) & (v > -.5))
        t -= .9 * (field(x * 1.0, z * 1.0 + y * .6, 2.6, seed + 9) < .22); return t
    s = seen(f, 44, 18, 6, 18, IVORY, dress, fine=4, base=1.2, sun=3.6, fill=1.5, close=1.5, shade=.44, cast=False, stride=.72, steps=110); return ivy(s, [(-9, 3), (-6, 8), (-1, 12)], 15, 16, 2.4)


def gate(k=0):
    """The gate of the city: two piers of cut stone and the wall over them in one, its arch of wedges with a keystone, a cornice along its top, and its right shoulder come down; grass on its head and ivy from it. Over three tiles, the middle one the way through."""
    seed, wide, deep, spring, inner, top = 31, 22.6, 5.8, 29.0, 10.4, 50.0
    def head(x, v): return np.where(x < 4, 99.0, top + 3 - 1.05 * np.clip(x - 5.0, 0, 99) - 2.6 * np.floor(np.clip(x - 5.0, 0, 99) / 5.2) * .25 + 4.0 * (field(x * 1.0 + 40, v * .8 + 40, 3.0, seed) - .5))
    def f(x, y, z):
        v = y - Y0; arc = np.hypot(x, z - spring); body = box(x, v, z, wide, deep, -1, top); hole = np.where(z < spring, np.abs(x) - inner, arc - inner); body = np.maximum(body, -hole); ring = np.maximum(np.maximum(np.abs(arc - inner - 2.9) - 2.9, spring - z), np.abs(v) - deep - .8); key = np.maximum(np.maximum(np.abs(x) - 2.2 - .10 * (z - spring - inner), np.abs(z - spring - inner - 3.6) - 4.4), np.abs(v) - deep - 1.5); d = np.minimum(np.minimum(body, ring), key)
        for c in (-1, 1): u = x - c * (wide + inner) / 2; half = (wide - inner) / 2; d = np.minimum(d, box(u, v, z, half + 1.3, deep + 1.3, -1, 3.4)); d = np.minimum(d, box(u, v, z, half + .6, deep + .6, 3.4, 5.0)); d = np.minimum(d, box(u, v, z, half + 1.0, deep + 1.0, spring - 3.4, spring - .2))
        d = np.minimum(d, box(x, v, z, wide + 1.2, deep + 1.2, top - .6, top + 2.4)); d = np.maximum(d, (z - head(x, v)) * .6)
        for a, b, r_ in ((6.4, 9.0, 3.2), (11.6, 10.2, 2.0), (25.4, 5.6, 2.2)): w = .8 * (field(x * 1.1 + a, y * 1.1 + z, 1.8, seed + 7) - .5); d = np.minimum(d, (np.sqrt((x - a) ** 2 + ((v - b) / .9) ** 2 + ((z - .9) / .8) ** 2) - r_ + 1.8 * w) * .7)
        return d
    def dress(x, y, z, n):
        v = y - Y0; arc, an = np.hypot(x, z - spring), np.arctan2(z - spring, x); t = np.zeros(np.shape(x)); front = n[:, 1] > .5; over = z > spring; ring = over & (arc > inner - .2) & (arc < inner + 5.9); key = (np.abs(x) < 3.0) & (z > spring + inner - 1) & (z < spring + inner + 8.2)
        t -= 1.6 * (front & ring & ~key & (np.abs(np.mod(an / .3307 + .0, 1) - .5) > .5 - .36 / (.3307 * np.maximum(arc, 1)))) + 1.1 * (front & over & (np.abs(arc - inner - 5.9) < .45) & ~key); t += .5 * (front & key) + 1.15 * front + .35 * (front & ring)
        wall = front & ~ring & ~key & (z > 5.2) & (z < top - .8) & ~((z > spring - 3.6) & (z < spring)); row = np.floor((z - 5.2) / 5.4); t -= 1.5 * (wall & (np.mod(z - 5.2, 5.4) < .75)) + 1.35 * (wall & (np.abs(np.mod(x + 40 + 4.4 * np.mod(row, 2), 8.8) - 4.4) < .38)); own = np.vectorize(lambda a, b: h(int(a), int(b), seed))(np.floor((x + 40 + 4.4 * np.mod(row, 2)) / 8.8 + .5), row); t += wall * (1.5 * (own - .5)); t -= .9 * (front & (np.abs(z - top - .9) < .4))
        flat = (n[:, 2] > .55) & (z > 20); grassy = flat & (field(x * 1.0 + 70, v * 1.0 + 70, 3.4, seed + 3) + .05 * (v > 3) > .60) & (x < 8); t -= .9 * (~grassy & (field(x * 1.0 + .3 * z, z * 1.0 + y * .5, 3.0, seed + 9) < .24)); g = field(x * 2.2 + 9, v * 2.2 + 9, 1.0, seed + 5); slabs = flat & ~grassy & (z > top - 2); t -= .7 * slabs + 1.0 * (slabs & ((np.abs(np.mod(x + 40, 9.4) - 4.7) < .36) | (np.abs(v + .6) < .36))); return np.where(grassy, -1.0 + 2.2 * (g - .5), t), grassy.astype(int)
    s = seen(f, 62, 20, 8, 58, [PALE, GREEN], dress, fine=3, base=1.5, sun=3.7, fill=1.45, close=1.9, shade=.40, cast=False, stride=.72, steps=130)
    ivy(s, [(-21, 4), (-20, 14), (-17, 26), (-18, 38), (-14, 47)], 62, 41, 3.2); ivy(s, [(-9, 46), (-9.5, 38), (-8.5, 31)], 14, 42, 1.8); ivy(s, [(1, 46), (1.6, 40)], 7, 43, 1.6); ivy(s, [(20, 3), (21, 10), (18, 17)], 20, 44, 2.6); return s


WATER = ramp("#1f5a66", "#2a7279", "#3a8d8c", "#58a99d", "#86c6b2", "#bfe2cf", "#f2fbf2")


def basin(k=0):
    """A basin in eight sides that still holds its water, a bowl on a foot in its middle: one looks into both, at the steps on its floor and the far wall lying in it. Its middle is the picture's own; over three tiles by two."""
    R0, seed = 19.6, 52
    def eight(x, y): a = np.arctan2(y, x); c = np.pi / 4; b = np.mod(a + c / 2, c) - c / 2; return np.hypot(x, y) * np.cos(b)
    def f(x, y, z):
        v = y / .86; q, r, th = eight(x, v), np.hypot(x, v), np.arctan2(v, x); d = np.maximum(np.maximum(q - R0, z - 2.4), -1 - z); wall = np.maximum(np.maximum(q - R0 + 1.6, z - 8.0), R0 - 5.0 - q); lip = np.maximum(np.maximum(q - R0 + .7, np.abs(z - 8.4) - .9), R0 - 5.8 - q); d = np.minimum(np.minimum(d, wall), lip); d = np.minimum(d, z - 5.6 + 9 * (q > R0 - 4))
        d = np.minimum(d, np.maximum(r - 3.0 - 1.1 * np.exp(-((z - 6) / 2.0) ** 2), z - 14)); up = np.clip((z - 12.5) / 4.5, 0, 1); bowl = np.maximum(r - 2.6 - 6.2 * up ** .62 - .30 * np.cos(10 * th) * up, np.maximum(12.5 - z, z - 17.2)); d = np.minimum(d, np.maximum(bowl, -np.maximum(r - 7.0, 16.0 - z)))
        d = np.maximum(d, 3.6 - np.sqrt((x - 15.4) ** 2 + (v - 11.6) ** 2 + (z - 9.5) ** 2)); return d
    def dress(x, y, z, n):
        v = y / .86; q, r, th = eight(x, v), np.hypot(x, v), np.arctan2(v, x); t = np.zeros(np.shape(x)); front = (n[:, 2] < .5) & (v > 0); wet = ((np.abs(z - 5.6) < .35) & (q < R0 - 5.2) & (r > 3.6)) | ((z < 16.25) & (z > 15.6) & (r < 7.05)); t += 1.0 * (front & (q > R0 - 2.2)); c = np.pi / 4; b = np.mod(th + c / 2, c) - c / 2
        t -= 1.1 * (front & (z > 2.8) & (z < 7.2) & (q > R0 - 2.4) & (np.abs(np.abs(b) - c / 4) < .035)) + .9 * (front & (np.abs(z - 2.6) < .4)) + .9 * (front & (np.abs(z - 7.3) < .3) & (q > R0 - 2.4)); t += .9 * ((r < 9.5) & (z > 12) & (n[:, 2] < .5)); t += .9 * ((r < 4.4) & (z > 6) & (z < 12.5)); lid = (z > 8.9) & (q > R0 - 6); t -= .5 * lid + .9 * (lid & (np.abs(np.abs(b) - c / 2) < .035)); t -= .8 * (~wet & (field(x * 1.0 + 30, z * 1.0 + y * .7, 2.8, seed + 9) < .22))
        return np.where(wet, 0, t), wet.astype(int)
    s = seen(f, 46, 22, 18, 24, [IVORY, WATER], dress, fine=4, base=1.1, sun=3.6, fill=1.3, close=1.5, shade=.44, cast=False, stride=.72, steps=130); W = np.asarray(WATER, F)
    # the water, a place at a time: deep under the far wall, whose foot lies in it; the step that runs round its floor seen through it; a ring from a leaf that fell, and here and there the sky
    for a, b in np.argwhere(s.on & (s.kind == 1)):
        x, row = b + .5 - s.ox, a + .5 - s.oy; big = s.near[a, b] - row < 9; v = (row + (5.6 if big else 16.0)) / .86; q = float(eight(np.float64(x), np.float64(v))); th = np.arctan2(v - 3.5, x - 4)
        if big:
            far = np.clip((-v - 2.5 - .012 * x * x) / 6, 0, 1); w = 2.7 - 1.5 * far + .9 * np.clip((v + .35 * x) / 13, -1, 1); w += .75 * (abs(q - 10.2) < .5); w += 1.1 * (q > 13.3) * (v > 0); ring = np.hypot(x - 7.0, (v - 5.4) / .9); w += 1.5 * (abs(ring - 3.2) < .5) * (np.sin(np.arctan2(v - 5.4, x - 7) * 2 + 1) > -.5); w += 2.2 * ((abs(v - 8.6) < .55 and -7.5 < x < -3) or (abs(v - 4.2) < .55 and -11.5 < x < -8.5) or (abs(v + 1.2) < .55 and 9 < x < 12)); w -= 1.0 * (abs(x + .6) < 3.4) * (v > 3.4) * (v < 9) * (ring > 4)
        else: w = 2.9 - 1.3 * np.clip((-v - 1.0) / 4, 0, 1) + 1.0 * np.clip((v + .4 * x) / 6, -1, 1) + 2.0 * (abs(v - 2.6) < .55 and -4 < x < -.5)
        s.rgb[a, b] = W[int(np.clip(round(w), 0, 6))]
    # a few small leaves on it, and a flower
    L = {"g": (92, 140, 70), "G": (140, 184, 86), "d": (62, 104, 62), "w": (250, 244, 232), "y": (246, 204, 92)}
    for x, y, rows in ((-9, 1, [".GG.", "GGgg", ".gd."]), (-5, 4, ["Gg", "gd"]), (4, 8, [".GGg", "Gwgg", ".wyw", "..wd"])):
        for m, r in enumerate(rows):
            for n, c in enumerate(r):
                a, b = s.oy + y - 6 + m, s.ox + x + n
                if c != "." and s.on[a, b] and s.kind[a, b] == 1: s.rgb[a, b] = L[c]
    return ivy(ivy(s, [(-20, -8), (-17, -12), (-12, -14)], 14, 53, 2.0), [(-20, -2), (-20, -9)], 6, 54, 1.6)


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "column"; n = dict(column=5, fallen=1, gate=1, basin=1)[what]; f = globals()[what]; print(board([(f(k), .1) for k in range(n)], sys.argv[1], ground="/tmp/edit/trees/city.png", apart=dict(column=32, fallen=50, gate=70, basin=60)[what], zoom=7 if what == "column" else 8, high=dict(column=70, fallen=36, gate=86, basin=60)[what]))
