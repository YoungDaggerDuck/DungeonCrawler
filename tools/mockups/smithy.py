#!/usr/bin/env python3
"""
What metal is made with (milestone 26, the plan's step 4): a furnace, and an anvil, three of each to choose from. Carved as the tavern's great hearth is (carve.py, tavern_looks.py), which the owner has approved: every stone a stone, seen from high up, so that one looks down into what glows.

    stones   the furnace of field stones: a mouth of set stones, a crown one looks down into
    clay     the kiln of clay: one round body on a ring of stones, the marks of the hands that made it
    bowl     the open one: a bowl of molten metal in its embers, a gutter, and the moulds it runs into

    python3 -W ignore tools/mockups/smithy.py out.png [scale]
"""

import os
import sys

import numpy as np
from PIL import Image  # noqa: E402

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import carve as K  # noqa: E402
import tavern_looks as L  # noqa: E402
from block import field  # noqa: E402
from tavern_looks import R, TAU  # noqa: E402

CLAY = R("4a2a28", "6e4136", "935c47", "b57a5c", "d09a76", "e6bc98", "f8dfc0"); CLAY_HOT = R("5a2320", "8a3a26", "bd5e30", "e2873f", "f8b45c", "ffd98c", "fff4cc"); BRONZE = R("3a2420", "5e3b24", "8a5a2c", "b57f3a", "d9a650", "f3cd7c", "fff0be"); BRONZE_HOT = R("4a2219", "7a3c22", "ac622c", "d68f3e", "f4bd62", "ffe08e", "fff6cc")
MOLTEN = R("c2331a", "e8561e", "fb8427", "ffb238", "ffd95e", "fff2a4", "fffdea"); METAL = R("4e2722", "7a3a28", "a65532", "cd7a42", "e89f5e", "f8c78a", "ffeecb")
STUFF = {**L.STONES, "clay": (CLAY, CLAY_HOT), "bronze": (BRONZE, BRONZE_HOT), "molten": MOLTEN, "copper": (METAL, L.STONES["stone"][1])}


def arch(c, half, z, stones=7, thick=2.6, of=("warm", "slab"), y=-0.4):
    """A ring of set stones round a mouth: its keystone the largest."""
    q = half + thick * 0.62
    for k in range(stones):
        a = np.pi * (k + 0.5) / stones; key = k == stones // 2; f = K.Frame((q * np.cos(a), y + 0.5 * key, z + q * np.sin(a)), K.turn(0, 0, 0)); u, v = np.array([np.cos(a), 0, np.sin(a)]), np.array([-np.sin(a), 0, np.cos(a)]); f.A = np.stack([u, [0, 1, 0], v], 1); c.group(f, k=0.4).box((0, 0, 0), (thick * 0.5 + 0.45 * key, 1.9 + 0.4 * key, np.pi * q / stones / 2 - 0.12), of[k % 2], 0.9, tone=0.1)


def _mouth(half, z): return lambda x, zz, e=0.0: (np.abs(x) < half + e) & (zz < z) | (np.hypot(x, zz - z) < half + e)


def stones(t=0.0, lit=True):
    """Two tiles broad. Field stones in courses; its mouth, where the fire is; a crown at the top that one looks down into, and there the metal goes in."""
    c = K.Carve(); half, z = 5.6, 4.6; inside = _mouth(half, z); c.group(k=0.8)
    for k, (a, b) in enumerate(((-16.4, -8.6), (-8.6, 0.6), (0.6, 8.0), (8.0, 16.4))): c.group(k=0.6).block(a + 0.2, b - 0.2, -3.5, 3.4 - 0.4 * (k % 2), -2, 1.9, "slab", soft=1.0, tone=0.2 * (k % 2) - 0.1)
    c.group(k=0.3).block(-13.6, 13.6, -14.5, -1.6, 0, 17.5, lambda p, n, along: np.where(inside(p[:, 0], p[:, 2], 0.4), "soot", "mortar"), soft=0.5); c.limb((0, -9.5, z, half), (0, 9, z, half), "soot", op=K.CUT, k=0.2); c.block(-half, half, -9.5 - half * 0.6, 9, 1.9, z, "soot", op=K.CUT, k=0.2, soft=0.3)
    L.coursed(c, -14.2, 14.2, 1.8, 18.0, lambda q: 0.0, tall=5.6, broad=(6.4, 9.8), skip=lambda x, q, w, h_: bool(inside(np.array(abs(x) - w * 0.30), np.array(q - h_ * 0.2), 0.9)), seed=9, back=3.0, soft=2.2); arch(c, half, z)
    for e in (-1, 1): c.group(k=0.4).block(min(e * half, e * (half + 3.0)), max(e * half, e * (half + 3.0)), -2.4, 1.6, 1.9, z, "slab", soft=0.8)
    # its shoulders: stones round the crown, seen from above
    r = np.random.default_rng(8); n = 13
    for k in range(n): a = TAU * k / n + 0.2; c.group(k=0.5).egg((10.6 * np.cos(a), -7.6 + 5.6 * np.sin(a), 18.0), (3.3 + 0.5 * r.random(), 2.7, 2.6), ("stone", "warm", "blue")[k % 3], tone=r.uniform(-0.2, 0.3))
    c.group(k=0.3).turned((0, -7.6, 0), ((15, 9.4), (18, 8.4), (22.5, 7.0), (25.4, 6.7), (26.0, 6.3)), "mortar", deep=0.80).turned((0, -7.6, 0), ((16.5, 4.6), (40, 5.0)), "soot", deep=0.80, op=K.CUT, k=0.2); n = 10
    for row, (zz, q) in enumerate(((19.6, 7.9), (24.4, 7.0))):
        for k in range(n): a = TAU * (k + 0.5 * row) / n; c.group(k=0.4).egg((q * np.cos(a), -7.6 + q * 0.80 * np.sin(a), zz), (2.6, 2.0, 2.5), ("warm", "stone", "slab")[(k + row) % 3], tone=r.uniform(-0.2, 0.3) + 0.15 * row)
    c.group().disc((0, -7.6, 21.2), 4.9, 0.5, "molten" if lit else "soot", tex=lambda p, n_, along: L.embers(p, t, 0.4) - 1.6 * (np.hypot(p[:, 0], (p[:, 1] + 7.6) / 0.8) > 3.6) if lit else 0 * along, narrow=0.8)
    c.group(k=1.2).egg((0, -4.6, 1.6), (5.0, 4.2, 1.9), "ember" if lit else "coal", tex=lambda p, n_, along: L.embers(p, t, 0.6) if lit else 0 * along)
    if lit: c.fire((0, 0.5, 5), 17).fire((0, -7.6, 26), 9)
    s = K.seen(c, STUFF, 38, 18, 5, 34, warm=2.6 if lit else 0.0)
    if lit: L.blaze(s, 0, -1, t, ((-2.2, 1.7, 7.5, 1.2, 1), (1.6, 1.9, 9.0, 1.4, 1), (0.0, 1.5, 6.0, 1.0, 2)), clear=lambda x, y: (np.abs(np.asarray(x)) < half) & (np.asarray(y) > -z - half), sparks=0)
    return s


PRINT = ("..x.x..", "x.x.x.x", "x.x.x.x", "x.xxx.x", "xxxxxxx", ".xxxxx.", "..xxx..")


def _print(s, x, y):
    """A hand pressed into the clay while it was wet: a tone and a half deeper, its lower edge catching the light. By the pixel, for there is no other way at such a size."""
    at = lambda j, i: 0 <= j < len(PRINT) and 0 <= i < len(PRINT[0]) and PRINT[j][i] == "x"
    for j in range(len(PRINT) + 1):
        for i in range(len(PRINT[0]) + 1):
            a, b = y + s.oy + j, x + s.ox + i
            if not s.on[a, b]: continue
            r = min((CLAY, CLAY_HOT), key=lambda q: np.abs(q - s.rgb[a, b]).sum(1).min()); k = int(np.abs(r - s.rgb[a, b]).sum(1).argmin())
            if at(j, i): s.rgb[a, b] = r[2 if at(j - 1, i) else 1]
            elif at(j - 1, i) or at(j - 1, i - 1): s.rgb[a, b] = r[min(len(r) - 1, k + 1)]


def clay(t=0.0, lit=True):
    """Two tiles broad. One body of clay that was built up by hand and fired by its own fire, on a ring of stones; its mouth has a lip, its top a hole; and there is a hand in it, of whoever made it."""
    c = K.Carve(); r = np.random.default_rng(3); n = 15; half, z = 4.8, 4.6
    for k in range(n): a = TAU * k / n + 0.1; c.group(k=0.6).egg((14.2 * np.cos(a), -7.8 + 8.6 * np.sin(a), 1.5), (3.2 + 0.7 * r.random(), 2.8, 2.6 + 0.6 * r.random()), ("stone", "blue", "warm")[k % 3], tone=r.uniform(-0.2, 0.3))
    coils = lambda p, n_, along: 0.42 * np.cos(p[:, 2] * TAU / 3.3 + 0.8 * field(p[:, 0] * 0.4 + 30, p[:, 2] * 0.3 + 30, 3.0, 4)) + 0.7 * (field(p[:, 0] + 50, p[:, 2] * 1.3 + p[:, 1] + 50, 3.2, 9) - 0.5) - 1.1 * (np.hypot(p[:, 0], p[:, 2] - z) < half + 4.6) * (p[:, 2] > 5) * np.clip(1 - np.abs(p[:, 0]) / 9, 0, 1)
    c.group(k=2.4).egg((0, -7.8, 2.0), (13.6, 9.6, 14.0), "clay", tex=coils).turned((0, -7.8, 0), ((11, 8.2), (14.5, 6.6), (17.0, 5.6), (19.0, 5.8), (19.8, 5.3)), "clay", deep=0.80, tex=coils)
    c.turned((0, -7.8, 0), ((12.5, 3.6), (40, 4.0)), "soot", deep=0.80, op=K.CUT, k=0.4); c.limb((0, -9, z, half), (0, 9, z, half), "soot", op=K.CUT, k=0.3); c.block(-half, half, -9 - half * 0.6, 9, 0.6, z, "soot", op=K.CUT, soft=0.3, k=0.3)
    c.group(k=0.8).bent((-half - 0.6, 1.2, 1.4, 1.5), (0, 1.6, z + half + 3.4, 1.7), (half + 0.6, 1.2, 1.4, 1.5), "clay", tone=0.45); c.group(k=0.6).block(-half - 2.0, half + 2.0, -1.0, 4.0, -1, 1.6, "slab", soft=0.9)
    c.group().disc((0, -7.8, 14.8), 3.9, 0.5, "molten" if lit else "soot", tex=lambda p, n_, along: L.embers(p, t, 0.4) if lit else 0 * along, narrow=0.8); c.group(k=1.2).egg((0, -4.4, 1.4), (4.4, 4.0, 1.8), "ember" if lit else "coal", tex=lambda p, n_, along: L.embers(p, t, 0.6) if lit else 0 * along)
    if lit: c.fire((0, 0.6, 5), 16).fire((0, -7.8, 18), 8)
    s = K.seen(c, STUFF, 40, 20, 6, 30, warm=2.5 if lit else 0.0)
    _print(s, -10, -20)
    if lit: L.blaze(s, 0, -1, t, ((-1.8, 1.5, 6.6, 1.0, 1), (1.4, 1.7, 8.0, 1.2, 1), (0.0, 1.3, 5.4, 0.9, 2)), clear=lambda x, y: (np.abs(np.asarray(x)) < half) & (np.asarray(y) > -z - half), sparks=0)
    return s


def _skin(x, y, t, r):
    """Molten metal from above: the palest where it wells up in the middle, a darker skin on it that breaks and goes round slowly, and duller at the rim."""
    d, a = np.hypot(x, y), np.arctan2(y, x) + 0.9 * TAU * t * 0.25; u, v = d * np.cos(a), d * np.sin(a); n = field(u * 0.9 + 50, v * 0.9 + 50, 2.6, 17); return -1.5 - 1.9 * (n > 0.56) - 1.1 * (np.abs(n - 0.56) > 0.16) * (n > 0.56) + 0.9 * (d < r * 0.35) - 1.4 * np.clip((d - r * 0.72) / (r * 0.28), 0, 1)


def bowl(t=0.0, lit=True):
    """Two tiles broad and open: a low hearth of stones full of embers, in it a bowl of clay with the metal in it, molten; a gutter of stone, and before it the moulds: one full, one going dull, one with a bar in it that is done."""
    c = K.Carve(); r = np.random.default_rng(6)
    c.group(k=0.3).block(-13.4, 13.4, -15.0, -3.4, 0, 7.4, "mortar", soft=0.6); L.coursed(c, -14.0, 14.0, 0.2, 9.0, lambda q: -2.0, tall=4.6, broad=(5.4, 8.6), seed=21, back=2.0, soft=2.0); n = 6
    for e in (-1, 1):
        for k in range(3): c.group(k=0.5).box((e * 13.0, -5.6 - 4.1 * k, 4.8), (1.9, 2.0, 4.2 + 0.4 * r.random()), ("stone", "warm", "blue")[k], 1.5, tone=r.uniform(-0.1, 0.3))
    for k in range(5): c.group(k=0.5).box((-11.2 + 5.6 * k, -15.6, 5.2), (2.7, 1.9, 4.6 + 0.6 * r.random()), ("warm", "stone", "slab", "blue", "stone")[k], 1.5, tone=r.uniform(-0.1, 0.3))
    c.group(k=1.0).block(-11.2, 11.2, -13.8, -4.4, 5.0, 7.6, "ember" if lit else "coal", soft=1.0, tex=lambda p, n_, along: L.embers(p, t, 0.5) + 1.2 * (field(p[:, 0] + 70, p[:, 1] * 1.2 + 70, 2.0, 14) - 0.5) if lit else 0 * along)
    c.group(k=0.4).turned((0, -9.0, 0), ((6.4, 4.0), (8.5, 6.0), (11.5, 7.4), (13.4, 7.7), (13.9, 7.3)), "clay", deep=0.80).turned((0, -9.0, 0), ((8.4, 4.4), (11.0, 5.8), (18, 6.4)), "soot", deep=0.80, op=K.CUT); c.block(-1.5, 1.5, -5.0, 2.0, 12.2, 18, "soot", op=K.CUT, soft=0.3)
    c.group().disc((0, -9.0, 12.2), 6.3, 0.5, "molten" if lit else "copper", tex=lambda p, n_, along: _skin(p[:, 0], (p[:, 1] + 9.0) / 0.8, t, 6.3) if lit else 0.4 * (field(p[:, 0] + 40, p[:, 1] + 40, 3.0, 17) - 0.5), narrow=0.8)
    # the gutter, going down to the moulds
    c.group(k=0.6).limb((0, -3.4, 10.0, 2.0), (0, 4.8, 3.6, 2.0), "slab"); [c.limb((e * 2.3, -3.6, 11.4, 1.05), (e * 2.3, 5.0, 5.0, 1.05), "slab", tone=0.2) for e in (-1, 1)]
    if lit: c.group(k=0.3).limb((0, -5.0, 12.4, 1.15), (0, 5.2, 4.9, 1.15), "molten", tone=lambda p, n_, along: -1.5 + 1.3 * np.cos(TAU * (2 * along - 2 * t))).limb((0, 5.2, 4.9, 1.1), (0, 6.4, 2.4, 1.0), "molten", tone=-1.0)
    c.group(k=0.4).block(-13.2, 13.2, 4.8, 13.6, -1, 3.2, "slab", soft=0.9, tex=L.rough(0.5, 2.0, 5))
    for x in (-8.6, 0.0, 8.6): c.g += 0; c.block(x - 3.3, x + 3.3, 6.5, 12.0, 1.9, 6, "soot", op=K.CUT, k=0.2, soft=0.5)
    for x, of, tone in ((0.0, "molten", -1.2), (-8.6, "molten", -3.4), (8.6, "copper", 0.0)): c.group(k=0.3).block(x - 3.0, x + 3.0, 6.9, 11.7, 1.0, 2.7 + 1.1 * (of == "copper" or not lit), of if lit else "copper", soft=0.9 if of == "copper" or not lit else 0.3, tone=tone if lit else 0.0, tex=lambda p, n_, along: 0.8 * (field(p[:, 0] + 40, p[:, 1] + 40, 2.0, 27) - 0.5))
    if lit: c.fire((0, -9, 16), 17).fire((0, 8, 5), 9).fire((-8.6, 9, 5), 5)
    s = K.seen(c, STUFF, 38, 20, 16, 24, warm=1.9 if lit else 0.0); return s


# ------------------------------------------------------------------------------------------------------------ what one strikes it on

def _hex(c, x, y, a, z0, z1, of, soft=0.6, **q):
    """A six-sided column that stands: what lies between three pairs of planes."""
    for k in range(3): c.box((x, y, (z0 + z1) / 2), (a, 30, (z1 - z0) / 2), of, soft, op=K.JOIN if k == 0 else K.KEEP, k=0.3, yaw=60 * k + 30, **q)


def _hammer(c, x, y, z, way, of="copper", long=8.0, head=(1.5, 2.8, 1.5)):
    a = np.radians(way); u = np.array([np.cos(a), np.sin(a)]); c.group(k=0.4).limb((x, y, z, 0.8), (x + u[0] * long, y + u[1] * long * 0.9, z, 0.75), "oak", tone=0.3); c.group(K.Frame((x, y, z + 0.4), K.turn(way, 0, 0)), k=0.4).box((0, 0, 0), head, of, 0.6, tone=0.3)


def anvil(which=0):
    """One tile. 0: of bronze, with a horn, on a stump; 1: a column of basalt, broken off and struck smooth, two lower ones by it, a hammer on it; 2: a flat boulder with a plate of copper let into it."""
    c = K.Carve(); dents = lambda much=0.9, size=2.0: lambda p, n_, along: much * (field(p[:, 0] + 20, p[:, 1] * 1.2 + 20, size, 6) - 0.5) * (n_[:, 2] > 0.7)
    if which == 0:
        c.group(k=1.4).turned((0, -5.4, 0), ((-1, 7.6), (1.0, 7.0), (4.6, 6.3), (7.4, 6.5)), "bark", deep=0.84, tone=0.4, tex=lambda p, n_, along: -1.0 * (field(np.arctan2(p[:, 1] + 5, p[:, 0]) * 4 + 40, p[:, 2] * 0.3 + 40, 0.8, 4) > 0.60)); c.group().disc((0, -5.4, 7.5), 6.4, 0.7, lambda p, n_, along: np.where(np.hypot(p[:, 0], (p[:, 1] + 5.4) / 0.84) > 5.5, "bark", "cut"), narrow=0.84, tex=lambda p, n_, along: np.where(np.mod(np.hypot(p[:, 0] + 0.4, (p[:, 1] + 5.6) / 0.84), 1.7) < 0.6, -0.8, 0.2))
        for a in (0.3, 1.4, 2.7): c.group(k=1.0).limb((6.6 * np.cos(a), -5.4 + 5.8 * np.sin(a), 0.6, 1.8), (4.2 * np.cos(a), -5.4 + 3.6 * np.sin(a), 3.8, 1.3), "bark", tone=0.3)
        c.group(k=0.8); [c.block(e * 3.9 - 1.5, e * 3.9 + 1.5, -8.6, -2.6, 7.8, 9.6, "bronze", soft=0.6) for e in (-1, 1)]; c.block(-3.6, 3.6, -7.8, -3.4, 8.0, 10.2, "bronze", soft=0.6).block(-2.2, 2.6, -7.2, -3.8, 9.6, 13.2, "bronze", soft=0.7).block(-4.4, 7.2, -8.6, -2.6, 12.8, 16.6, "bronze", soft=0.6, tone=0.15, tex=dents()).block(-6.2, -3.8, -8.0, -3.2, 12.8, 15.9, "bronze", soft=0.6).limb((-5.6, -5.6, 14.4, 1.9), (-11.4, -5.6, 15.3, 0.45), "bronze", k=1.0); c.block(4.6, 5.9, -6.6, -5.3, 15.6, 20, "soot", op=K.CUT, k=0.1, soft=0.1)
    elif which == 1:
        for (x, y, a, z, tone) in ((5.6, -9.4, 3.9, 7.0, -0.2), (-6.6, -4.4, 3.4, 4.6, -0.1)): c.group(k=0.3); _hex(c, x, y, a, -1, z, "blue", 0.5, tone=tone - 0.8)
        c.group(k=0.3); _hex(c, 0.6, -5.6, 6.6, -1, 11.6, "blue", 0.6, tone=-0.7, tex=lambda p, n_, along: (0.9 * (np.hypot(p[:, 0] - 0.4, (p[:, 1] + 5.8) / 0.8) < 4.4) + 0.6 * (field(p[:, 0] + 20, p[:, 1] * 1.2 + 20, 2.2, 6) - 0.5)) * (n_[:, 2] > 0.7)); _hammer(c, -1.8, -3.6, 12.6, -28)
    else:
        c.group(k=1.4).egg((0.2, -6.4, 2.0), (8.8, 6.8, 7.4), "warm", tex=L.rough(0.5, 3.0, 4)).egg((-5.8, -3.6, 1.0), (4.0, 3.4, 4.2), "warm", tone=-0.1).egg((5.8, -3.8, 1.0), (3.8, 3.2, 4.8), "warm", tone=-0.2); c.block(-20, 20, -20, 20, 8.0, 30, "warm", op=K.CUT, k=0.5, soft=0.3)
        c.group(k=0.3).block(-6.6, 6.8, -11.0, -2.8, 6.6, 10.0, "copper", soft=0.7, tone=lambda p, n_, along: 0.35 * (n_[:, 2] > 0.7), tex=lambda p, n_, along: 0.55 * (np.hypot(p[:, 0] + 1.5, (p[:, 1] + 7.6) / 0.8) < 3.4) * (n_[:, 2] > 0.7) - 0.9 * ((np.abs(np.abs(p[:, 0] - 0.1) - 5.3) < 0.65) & (np.abs(np.abs(p[:, 1] + 6.9) - 2.9) < 0.65) & (n_[:, 2] > 0.7)))
    return K.seen(c, STUFF, 30, 16, 4, 24, warm=0.0)


if __name__ == "__main__" and not sys.argv[1].endswith(".room.png"):
    S = int(sys.argv[2]) if len(sys.argv) > 2 else 8; rows = [[stones(), clay(), bowl()], [stones(lit=False), clay(lit=False), bowl(lit=False)], [anvil(0), anvil(1), anvil(2)]]; W, H = 44, 52; o = np.full((3 * H, 3 * W, 3), (98, 92, 112), float)
    for j, row in enumerate(rows):
        for i, s in enumerate(row):
            ys, xs = np.nonzero(s.on); a, b = ys - s.oy + j * H + H - 18, xs - s.ox + i * W + W // 2
            if s.cast is not None:
                try: cy, cx = np.nonzero(s.cast); m = (0 <= cy - s.oy + j * H + H - 18) & (cy - s.oy + j * H + H - 18 < o.shape[0]) & (cx - s.ox + i * W + W // 2 < o.shape[1]) & (cx - s.ox + i * W + W // 2 >= 0); o[(cy - s.oy + j * H + H - 18)[m], (cx - s.ox + i * W + W // 2)[m]] *= 0.62
                except Exception as e: print(e)
            ok = (a >= 0) & (a < o.shape[0]) & (b >= 0) & (b < o.shape[1]); o[a[ok], b[ok]] = s.rgb[ys[ok], xs[ok]]
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * S, o.shape[0] * S), 0).save(sys.argv[1])


# ------------------------------------------------------------------------------------------------------------ in a cave, at work

def room(t=0.0, burn=None, who=None, view=(44, 82, 272, 156), dark=(0.22, 0.22, 0.30)):
    """The three of them at work beside each other, in the stone cave of ores.py, the explorer among them and an anvil before each."""
    import ores as O
    if not hasattr(room, "cave"):
        c = O.Cave("stone", "copper", "none"); room.cave = c; room.at = ((5.2, 10.6), (10.2, 11.6), (15.0, 10.3)); room.loop = {}
        for k, (x, y) in enumerate(((7.6, 12.0), (12.6, 13.2), (16.9, 12.4))): c.put(anvil(k), x, y)
        for (x, y) in room.at: c.light(x * 16, y * 16 - 8, 5.6, (1.0, 0.66, 0.34), 1.0, 0.10)
        c.light(10 * 16, 9 * 16, 11.0, (0.70, 0.70, 0.86), 0.42, see=False); c.still()
    c, n = room.cave, 16; k = int(round(t * n)) % n
    if k not in room.loop: room.loop[k] = [f(k / n) for f in (stones, clay, bowl)]
    things = [(y * 16, s, x * 16, y * 16, s.glow, True) for (x, y), s in zip(room.at, room.loop[k])]
    from wonderkit import sprite
    things.append((10.75 * 16, sprite('sprites/explorer-East-0.*.png'), int(12.7 * 16), int(10.7 * 16), None, True))
    def air(v):
        for (x, y), top in zip(room.at, (42, 34, 26)):
            for q in range(4):                                                      # sparks that go up out of it
                u = (t + q / 4 + 0.17 * q) % 1.0; a, b = int(x * 16 + (q - 1.5) * 2.2 + 3 * np.sin(TAU * u + 2 * q)) - v.x0, int(y * 16 - top + 2 - 26 * u) - v.y0
                if 0 <= a < v.W and 0 <= b < v.H and u < 0.85: v.out[b, a] = np.array([255, 190 - 90 * u, 90 - 50 * u]) * (1 - 0.5 * u)
    return c.picture(view[0], view[1], view[2], view[3], t * 2, things, [], dark, day=0.0, bloom=0.5, air=air)


def told(img, scale=5):
    """With a number by each."""
    from PIL import ImageDraw, ImageFont
    o = Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).resize((img.shape[1] * scale, img.shape[0] * scale), 0); d = ImageDraw.Draw(o); f = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 38)
    for (name, x, y) in (("1", 5.2, 7.2), ("2", 10.2, 8.35), ("3", 15.0, 7.4), ("4", 8.75, 10.9), ("5", 13.9, 12.0), ("6", 17.6, 10.9)): d.text(((x * 16 - 44) * scale, (y * 16 - 82) * scale), name, fill=(240, 234, 222), font=f, anchor="mm", stroke_width=5, stroke_fill=(16, 14, 22))
    return o


if __name__ == "__main__" and sys.argv[1].endswith(".room.png"): told(room(0.3)).save(sys.argv[1])
