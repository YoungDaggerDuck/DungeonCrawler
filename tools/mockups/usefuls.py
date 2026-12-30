#!/usr/bin/env python3
"""
What chests hold beside their treasure (step 7 of the plan; the owner chose the list on 29 December 2026: seventeen, all but the smoke pot): weapons one throws or blows, things used once, and drinks. As everything in the bag is: exact shapes in flat
tones, no larger than a slot. Drawn in the night of 30 December, for him to judge; nothing of it is in the game yet.

    python3 -W ignore tools/mockups/usefuls.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import trinkets as T  # noqa: E402
from beds import GOLD, LINEN, STRAW, Thing, ball, box, pad, rod  # noqa: E402
from block import ramp  # noqa: E402
from chests import BRASS, HIDE, IRON  # noqa: E402
from newplaces import BLACK_IRON, BLOOD, BONE  # noqa: E402
from smallplaces import CLAY, EMBER, FLAME, GLOWCAP, SLATE_, STONE, TIMBER  # noqa: E402
from trinkets import GLASS, LEAF, SKY, YELLOW, cap, flat, out  # noqa: E402

BIRDY = ramp("#3a2018", "#5e3826", "#875536", "#b07a4e", "#d6a878", "#f0d4b0", "#fff4e2")
AMBER = ramp("#4a1e0c", "#7c3a10", "#b4641a", "#e0922c", "#f8c04e", "#ffe28c", "#fff8dc")
SHEET_ = ramp("#4a3424", "#7c5a38", "#ac8450", "#d2ae74", "#ecd09a", "#f8e8c0", "#fff8e2")
SEA = ramp("#123448", "#1c5470", "#2c7c9c", "#4aa8c4", "#7ed0dc", "#baeeee", "#f0ffff")


def bottle(v, body, tones, liquid, level, neck=1.7, cork=True, top=13.4):
    """A vessel of glass with something in it, its cork; `body` is its shape, flat enough from front to back that a round one looks round; `level` how high what is in it stands."""
    v.add(lambda x, y, z: np.maximum(body(x, y, z), level - z), GLASS, lambda x, y, z, n: np.where(x < -1.4, 1.6, 0.2)); v.add(lambda x, y, z: np.maximum(body(x, y, z), z - level), tones, lambda x, y, z, n: np.where(z > level - 1.3, 2.4, np.where((x < -1.8) & (z > level - 5.4), 2.0, np.where(z < 2.4, -0.4, 0.7))))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - neck, np.abs(y) - 1.4), np.abs(z - top) - 1.8), GLASS, lambda x, y, z, n: np.where(x < 0, 1.8, 0.4)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - neck - 0.8, np.abs(y) - 1.5), np.abs(z - top - 1.0) - 0.6), GLASS, flat(2.2))
    if cork: v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - neck + 0.2, np.abs(y) - 1.2), np.abs(z - top - 2.9) - 1.3), HIDE, flat(1.4))


def throwing_stick():
    v = Thing(); v.add(lambda x, y, z: np.minimum(cap(x, y, z, (-7.0, 2.6), (-1.6, 13.2), 1.9), cap(x, y, z, (-1.6, 13.2), (8.0, 8.2), 1.9)), TIMBER, lambda x, y, z, n: np.where((np.abs(z - 5.0 - 0.5 * x * 0) < 0.8) & (x < -3) | (np.abs(x - 5.4) < 0.8) & (z < 13), -1.6, 1.0))
    for p, q in (((-6.6, 3.4), (-6.0, 4.6)), ((6.6, 8.9), (7.6, 8.4))): v.add(lambda x, y, z, p=p, q=q: cap(x, y - 0.4, z, p, q, 2.1), BLOOD, flat(1.2))
    v.add(lambda x, y, z: np.minimum(cap(x, y - 1.6, z, (-4.6, 7.8), (-2.4, 12.2), 0.5, 0.6), cap(x, y - 1.6, z, (-0.4, 12.4), (3.6, 10.4), 0.5, 0.6)), BONE, flat(1.6)); return out(v)


def blowpipe():
    v = Thing(); v.add(lambda x, y, z: cap(x, y, z, (-7.6, 1.6), (4.8, 14.0), 1.55), STRAW, lambda x, y, z, n: np.where(np.mod(x + z + 60.6, 7.0) < 1.0, -1.4, np.where(z - x > 9.6, 1.6, 0.4)))
    for a in (-4.4, 0.4): v.add(lambda x, y, z, a=a: cap(x, y - 0.4, z, (a - 0.8, a + 8.4), (a + 0.8, a + 10.0), 1.9), LEAF if a > 0 else BLOOD, flat(0.9))
    v.add(lambda x, y, z: cap(x, y, z, (6.6, 15.8), (9.0, 18.2), 0.5), IRON, flat(2.4)); v.add(lambda x, y, z: cap(x, y, z, (5.4, 14.8), (6.4, 15.6), 1.2), BLOOD, flat(2.0)); return out(v)


def slingshot():
    v = Thing()
    for e in (-1, 1): v.add(lambda x, y, z, e=e: cap(x, y, z, (0, 7.4), (e * 5.0, 14.4), 1.5), TIMBER, flat(0.9 if e < 0 else 0.2)); v.add(lambda x, y, z, e=e: ball(x, y, z, (e * 5.2, 0, 15.2), 1.7), HIDE, flat(0.8))
    v.add(lambda x, y, z: cap(x, y, z, (0, 1.6), (0, 7.6), 1.8), TIMBER, lambda x, y, z, n: np.where(np.mod(z + 60.0, 2.2) < 0.7, -0.9, 0.7))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: cap(x, y - 1.6, z, (e * 5.0, 15.0), (e * 1.8, 9.6), 0.6, 0.7), BLOOD, flat(1.4))
    v.add(lambda x, y, z: pad(x, y - 1.8, z, (0, 0, 9.4), (2.9, 1.2, 2.0), 2.4), HIDE, flat(0.2)); v.add(lambda x, y, z: ball(x, y, z, (0, 2.6, 10.2), 2.0), STONE, flat(1.6)); return out(v)


def throwing_knives():
    v = Thing()
    for a, y0 in ((-0.62, -0.8), (0.62, -0.4), (0.0, 0.6)):
        c, s = np.cos(a), np.sin(a); u = lambda x, z, c=c, s=s: x * c - (z - 2.0) * s; w = lambda x, z, c=c, s=s: x * s + (z - 2.0) * c + 2.0
        v.add(lambda x, y, z, u=u, w=w, y0=y0: np.maximum(np.maximum(np.abs(u(x, z)) - np.clip((17.4 - w(x, z)) * 0.42, 0, 1.7), np.abs(y - y0) - 0.6), np.maximum(7.4 - w(x, z), w(x, z) - 17.4)), IRON, lambda x, y, z, n, u=u: np.where(u(x, z) < 0, 2.2, 0.8))
        v.add(lambda x, y, z, u=u, w=w, y0=y0: np.maximum(np.maximum(np.abs(u(x, z)) - 1.3, np.abs(y - y0) - 0.9), np.abs(w(x, z) - 4.4) - 2.8), HIDE, lambda x, y, z, n, w=w: np.where(np.mod(w(x, z) + 60.0, 1.9) < 0.6, -0.8, 0.8)); v.add(lambda x, y, z, u=u, w=w, y0=y0: np.maximum(np.maximum(np.abs(u(x, z)) - 2.6, np.abs(y - y0) - 0.9), np.abs(w(x, z) - 7.4) - 0.6), BRASS, flat(1.0))
    return out(v)


def star(v, a, b, r, tones=FLAME, tone=2.4, y0=0.0): v.add(lambda x, y, z: np.maximum(np.minimum(np.abs(x - a) + 2.6 * np.abs(z - b), np.abs(z - b) + 2.6 * np.abs(x - a)) - 1.8 * r, np.abs(y - y0) - 0.8), tones, flat(tone))


def spark_stick():
    v = Thing(); v.add(lambda x, y, z: cap(x, y, z, (-7.0, 1.6), (2.2, 10.8), 1.35), TIMBER, lambda x, y, z, n: np.where(np.mod(x + z + 61.0, 5.2) < 0.9, -1.2, 0.6))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: cap(x, y, z, (1.8, 10.4), (3.4 + e * 2.2 + 0.6, 13.2 - e * 2.2 + 0.4), 0.9), TIMBER, flat(1.0))
    v.add(lambda x, y, z: ball(x, y, z, (4.4, 0.4, 13.0), 2.5), YELLOW, lambda x, y, z, n: np.where(np.hypot(x - 3.6, z - 13.8) < 1.1, 3.4, 1.0)); star(v, 8.6, 17.0, 1.3); star(v, 9.0, 11.0, 0.9); star(v, 1.0, 17.0, 1.0); return out(v)


def wren_staff():
    v = Thing(); v.add(lambda x, y, z: cap(x, y, z, (-1.0, 0.4), (-0.4, 7.4), 1.2), TIMBER, lambda x, y, z, n: np.where(np.mod(z + 60.0, 3.4) < 0.8, -1.0, 0.8))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.4) - 4.6 - 0.35 * (z - 7.6), np.abs(y) - 1.6), np.abs(z - 7.8) - 1.5), STRAW, lambda x, y, z, n: np.where(np.mod(1.7 * x + z + 60.0, 2.4) < 1.0, -0.6, 1.2))
    v.add(lambda x, y, z: pad(x, y - 0.4, z, (-0.6, 0, 12.2), (4.4, 1.6, 3.4), 2.1), BIRDY, lambda x, y, z, n: np.where((x > 0.2) & (z < 12.4), 3.0, np.where((np.abs(z - 12.4 + 0.3 * x) < 0.6) & (x < 0.6), -1.4, 0.2))); v.add(lambda x, y, z: pad(x, y - 0.6, z, (2.8, 0, 15.2), (2.7, 1.5, 2.5), 2.1), BIRDY, lambda x, y, z, n: np.where((z < 14.4) & (x > 2.6), 3.0, 0.7))
    v.add(lambda x, y, z: cap(x, y, z, (-4.2, 13.4), (-6.6, 18.0), 1.0, 0.8), BIRDY, flat(-0.8)); v.add(lambda x, y, z: cap(x, y - 0.6, z, (5.2, 15.2), (7.4, 14.8), 0.6, 0.6), AMBER, flat(2.0)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 3.4, z - 15.8) - 0.75, np.abs(y - 2.2) - 0.5), BLACK_IRON, flat(-1.0)); return out(v)


def bomb():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (-1.0, 0, 6.6), (6.6, 2.0, 5.6), 2.0), BLACK_IRON, lambda x, y, z, n: np.where(np.hypot(x + 3.6, z - 9.0) < 1.3, 4.0, np.where(np.hypot(x + 3.0, z - 8.6) < 2.6, 1.6, 0.4))); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 1.4 - 0.3 * (z - 12)) - 2.0, np.abs(y) - 1.4), np.abs(z - 12.4) - 1.2), IRON, flat(1.0))
    for k in range(6): t = k / 5; v.add(lambda x, y, z, p=(2.0 + 5.0 * t, 0, 14.0 + 2.6 * np.sin(t * 2.2)), k=k: ball(x, y, z, p, 0.85), STRAW, flat(1.6 if k % 2 else 0.2))
    star(v, 7.8, 16.6, 1.8, tone=1.4); star(v, 7.8, 16.6, 0.9, tone=4.0, y0=1.2); return out(v)


def fire_jar():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 5.0), (6.2, 1.8, 4.6), 2.2), CLAY, lambda x, y, z, n: np.where(np.abs(z - 5.2 - 0.8 * np.sin(1.7 * x)) < 0.7, 3.0, np.where((x < -2.4) & (z > 5.6), 1.8, 0.5))); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 3.6, np.abs(y) - 1.5), np.abs(z - 9.6) - 1.0), HIDE, lambda x, y, z, n: np.where(z > 9.8, 1.8, 0.6))
    for w, y0, b, h, t, tones in ((3.4, 0.0, 12.4, 3.4, 1.8, EMBER), (2.2, 0.8, 12.2, 2.4, 2.0, FLAME), (1.0, 1.4, 11.8, 1.6, 4.4, FLAME)): v.add(lambda x, y, z, w=w, y0=y0, b=b, h=h: np.maximum(np.minimum(np.hypot((x) / w, (z - b) / 2.4) * w - w, np.maximum(np.abs(x - 0.5) - w * 0.52, np.abs(z - b - h) - h * 0.7)), np.abs(y - y0) - 0.8), tones, flat(t))
    return out(v)


def straw_man():
    v = Thing(); v.add(lambda x, y, z: cap(x, y, z, (0, 0.2), (0, 4.0), 0.8), TIMBER, flat(0.6))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: cap(x, y, z, (e * 2.0, 8.4), (e * 7.4, 7.4), 1.0), STRAW, flat(1.6)); v.add(lambda x, y, z, e=e: cap(x, y - 0.2, z, (e * 1.6, 8.6), (e * 4.8, 8.0), 1.5), BLOOD, flat(0.4))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 2.9 - 0.12 * (9.6 - z), np.abs(y - 0.3) - 1.2), np.abs(z - 6.2) - 3.4), BLOOD, lambda x, y, z, n: np.where((np.abs(x - 1.5) < 1.0) & (np.abs(z - 4.8) < 1.0), 3.0, np.where(x < -1.6, 1.4, 0.7))); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 3.4, np.abs(y) - 1.0), np.abs(z - 2.4) - 0.7), STRAW, flat(1.0))
    v.add(lambda x, y, z: pad(x, y - 0.6, z, (0, 0, 11.6), (3.0, 1.2, 2.5), 2.3), LINEN, flat(0.8))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.hypot(x - e * 1.3, z - 11.8) - 0.7, np.abs(y - 2.0) - 0.5), BLACK_IRON, flat(-1.0))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 1.3, np.abs(z - 10.2) - 0.35), np.abs(y - 2.0) - 0.4), BLOOD, flat(-0.6)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 5.2, np.abs(y) - 0.9), np.abs(z - 14.0 + 0.04 * x * x) - 0.8), STRAW, flat(0.2)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.2 * (z - 14)) - 2.9 + 0.5 * np.maximum(z - 15.0, 0), np.abs(y) - 0.8), np.abs(z - 16.2) - 1.8), STRAW, flat(1.8)); return out(v)


def glow_berries():
    v = Thing(); v.add(lambda x, y, z: np.minimum(cap(x, y, z, (-5.0, 17.2), (0.4, 11.6), 0.75), np.minimum(cap(x, y, z, (0.4, 11.6), (4.6, 8.4), 0.6), cap(x, y, z, (-1.0, 13.0), (-3.6, 8.0), 0.6))), TIMBER, flat(0.8))
    for a, b, r, y0 in ((-3.8, 5.0, 3.1, 0.4), (4.8, 5.8, 3.3, 0.6), (0.6, 3.4, 2.9, 1.8)): v.add(lambda x, y, z, a=a, b=b, r=r, y0=y0: ball(x, y, z, (a, y0, b), r), GLOWCAP, lambda x, y, z, n, a=a, b=b: np.where(np.hypot(x - a + 1.0, z - b - 1.0) < 1.0, 3.6, np.where(z < b - 1.0, 0.4, 1.8)))
    for a, b, w in ((2.6, 14.4, 0.5), (-5.6, 13.0, -0.7)): c, s = np.cos(w), np.sin(w); v.add(lambda x, y, z, a=a, b=b, c=c, s=s: np.maximum(np.hypot(((x - a) * c + (z - b) * s) / 3.6, (-(x - a) * s + (z - b) * c) / 1.7) * 1.7 - 1.7, np.abs(y - 0.8) - 0.6), LEAF, lambda x, y, z, n, a=a, b=b, c=c, s=s: np.where(np.abs(-(x - a) * s + (z - b) * c) < 0.5, -0.6, 1.4))
    return out(v)


def roll_out_bridge():
    v = Thing(); spiral = lambda x, z: np.hypot(x + 2.4, z - 8.8) - 0.34 * np.mod(np.arctan2(z - 8.8, x + 2.4), 2 * np.pi)
    v.add(lambda x, y, z: np.maximum(np.hypot(x + 2.4, z - 8.8) - 6.6, np.abs(y) - 2.6), TIMBER, lambda x, y, z, n: np.where(np.mod(spiral(x, z) + 60.0, 2.14) < 0.75, -2.0, 1.0) + 0.5 * (n[..., 1] < 0.4))
    v.add(lambda x, y, z: np.maximum(np.maximum(x - 9.4, -2.0 - x), np.maximum(np.abs(y) - 2.6, np.abs(z - 2.6) - 0.9)), TIMBER, lambda x, y, z, n: np.where(np.mod(x + 60.4, 3.2) < 0.7, -1.8, 1.4))
    for y0 in (2.5,): v.add(lambda x, y, z, y0=y0: np.maximum(np.maximum(x - 9.8, -3.0 - x), np.hypot(y - y0, z - 3.6) - 0.6), STRAW, flat(1.6))
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x + 2.4, z - 8.8) - 6.8) - 0.5, np.abs(y - 2.0) - 0.8), STRAW, lambda x, y, z, n: np.where(np.mod(np.arctan2(z - 8.8, x + 2.4) * 9 + 60.0, 2.0) < 0.9, 0.0, 1.6)); return out(v)


def torn_map():
    v = Thing(); torn = lambda z: 7.0 + 1.5 * (np.abs(np.mod(z + 60.0, 3.6) - 1.8) - 0.9); v.add(lambda x, y, z: np.maximum(np.maximum(-7.8 - x, x - torn(z)), np.maximum(np.abs(y) - 0.7, np.abs(z - 9.0) - 7.0)), SHEET_, lambda x, y, z, n: np.where(np.abs(x - torn(z) + 0.6) < 0.6, 2.4, np.where((np.abs(z - 9.0) < 0.5) | (np.abs(x + 1.4) < 0.4), -0.8, 0.8)))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.maximum(np.abs(x + 0.4) - 7.2, np.hypot(y - 0.4, z - 9.0 - e * 7.2) - 1.0), -y - 9), SHEET_, flat(1.6 if e > 0 else -0.6))
    cross = lambda x, z: np.minimum(np.abs(x - z + 9.6), np.abs(x + z - 14.6)) * 0.707; v.add(lambda x, y, z: np.maximum(np.maximum(cross(x, z) - 0.85, np.maximum(np.abs(x - 2.5), np.abs(z - 12.1)) - 2.3), np.abs(y - 1.0) - 0.5), BLOOD, flat(1.4))
    for a, b in ((-5.8, 4.6), (-3.8, 5.6), (-2.0, 7.2), (-0.4, 9.0)): v.add(lambda x, y, z, a=a, b=b: np.maximum(np.maximum(np.abs(x - a), np.abs(z - b)) - 0.6, np.abs(y - 1.0) - 0.4), HIDE, flat(-1.0))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 4.6 - 0.5 * np.sin(z)) - 1.7, np.abs(z - 12.6) - 1.4), np.abs(y - 0.8) - 0.4), LEAF, flat(1.0)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 3.4) - 2.2, np.abs(z - 4.8 - 0.4 * np.sin(x * 1.4)) - 0.8), np.abs(y - 0.8) - 0.4), SEA, flat(1.0)); return out(v)


def stoneskin():
    v = Thing(); bottle(v, lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 5.8, np.abs(y) - 1.8), np.abs(z - 6.2) - 5.6) - 0.3, SLATE_, None, 9.4)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.maximum(np.abs(x) - 3.0, np.abs(z - 5.4) - 2.8), np.maximum(np.abs(x) + 0.8 * np.maximum(4.4 - z, 0) - 3.0, 0 * x - 1)), np.abs(y - 2.6) - 0.5), STONE, lambda x, y, z, n: np.where(np.abs(x) < 0.5, -0.8, np.where(x < 0, 3.0, 1.6))); return out(v)


def miners_brew():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x + 1.0, y) - 5.2 - 0.05 * (12 - z), np.abs(z - 6.6) - 6.0), TIMBER, lambda x, y, z, n: np.where(np.mod(x + 61.4, 3.0) < 0.7, -1.2, 0.8))
    for z0 in (2.8, 9.8): v.add(lambda x, y, z, z0=z0: np.maximum(np.abs(np.hypot(x + 1.0, y) - 5.5) - 0.6, np.abs(z - z0) - 0.9), IRON, flat(0.9))
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot((x - 5.6) * 1.0, z - 6.6) - 3.6) - 0.9, np.maximum(np.abs(y) - 1.2, 4.6 - x)), TIMBER, flat(0.4))
    for a, b, r in ((-4.2, 13.2, 2.1), (-1.0, 14.2, 2.6), (2.4, 13.2, 2.2), (4.0, 11.2, 1.3)): v.add(lambda x, y, z, a=a, b=b, r=r: ball(x, y, z, (a, 0.6, b), r), LINEN, flat(1.4))
    return out(v)


def ore_sight():
    v = Thing(); bottle(v, lambda x, y, z: pad(x, y, z, (0, 0, 6.2), (6.6, 1.8, 5.6), 2.0), AMBER, None, 9.6, top=12.6)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.hypot(x, z - 9.0) - 5.0, np.hypot(x, z - 2.6) - 5.0), np.abs(y - 2.4) - 0.5), LINEN, flat(2.4)); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 5.8) - 1.6, np.abs(y - 3.0) - 0.5), BLACK_IRON, lambda x, y, z, n: np.where((x < 0) & (z > 6.0), 5.0, -0.6)); return out(v)


def water_walking():
    v = Thing(); r = lambda z: np.interp(z, (0.8, 2.2, 4.6, 8.0, 11.0), (3.4, 5.6, 6.0, 3.2, 1.7)); bottle(v, lambda x, y, z: np.maximum((np.hypot(x, y * 3.0) - r(z)) * 0.7, np.maximum(0.8 - z, z - 12.0)), SEA, None, 6.4, top=12.4)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.2) - 3.2 + 1.2 * np.maximum(6.4 - z, 0), np.abs(z - 6.6) - 0.9), np.abs(y - 2.6) - 0.5), TIMBER, flat(1.6)); v.add(lambda x, y, z: np.maximum(np.maximum(np.maximum(x - 2.4 + 0.75 * (z - 7.6), -0.1 - x), np.maximum(7.6 - z, z - 11.0)), np.abs(y - 2.6) - 0.4), LINEN, flat(3.0))
    for a, b, q in ((-2.8, 3.2, 0.7), (2.2, 2.6, 0.6)): v.add(lambda x, y, z, a=a, b=b, q=q: np.maximum(np.hypot(x - a, z - b) - q, np.abs(y - 2.6) - 0.5), SEA, flat(4.2))
    return out(v)


def berserk():
    v = Thing()
    for k in range(26): t = k / 25; g = 0.05 + 2.1 * t; v.add(lambda x, y, z, p=(7.4 * np.cos(g) - 1.4, 0, 14.4 - 11.6 * np.sin(g * 0.86) + 0.6 * t), r=3.9 * (1 - 0.84 * t) + 0.3: ball(x, y, z, p, r), BONE, lambda x, y, z, n, t=t: 0.2 if t > 0.1 else 0.6)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 6.0, y) - 4.3, np.abs(z - 15.2) - 1.0), BRASS, flat(1.2)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 6.0, y) - 3.3, np.abs(z - 16.4) - 0.5), BLOOD, lambda x, y, z, n: np.where(x < 5.2, 2.8, 1.2)); v.add(lambda x, y, z: np.maximum(np.hypot(x + 3.6, z - 4.6) - 2.0, np.abs(y) - 2.4), BRASS, flat(0.8))
    for a, b, r in ((3.0, 12.6, 1.0), (2.8, 10.4, 0.7)): v.add(lambda x, y, z, a=a, b=b, r=r: ball(x, y, z, (a, 3.4, b), r), BLOOD, flat(1.8))
    return out(v)


SORTS = [
    ("Weapons one can find", [("Throwing stick", "Flies in a curve and comes back. It hits on both ways.", throwing_stick), ("Blowpipe", "Its darts are made at the workbench. Whatever is hit gets slow.", blowpipe), ("Slingshot", "Shoots loose stones. They bounce once.", slingshot),
                              ("Throwing knives", "Quick, three at a time. Pick them up again.", throwing_knives), ("Spark stick", "A small wand: three sparks that jump from foe to foe.", spark_stick), ("Wren staff", "Calls a wren that fights beside you.", wren_staff)]),
    ("Used up once", [("Bomb", "Breaks rock, ore and all, two tiles round. Hurts you too.", bomb), ("Fire jar", "Bursts where it lands. The floor burns for a while.", fire_jar), ("Straw man", "Set it up, and they all go for him instead.", straw_man),
                      ("Glow berries", "Throw one: it sticks and lights the place.", glow_berries), ("Roll-out bridge", "Rolls out over eight tiles of water or nothing.", roll_out_bridge), ("Torn map", "Shows where one chest lies buried.", torn_map)]),
    ("Drinks, a minute or two each", [("Stoneskin", "Half the harm.", stoneskin), ("Miner's brew", "Dig half as fast again.", miners_brew), ("Ore sight", "See ore through the rock.", ore_sight), ("Water-walking", "Walk over water.", water_walking), ("Horn of rage", "Hit much harder, and be hurt more.", berserk)]),
]
ALL = [t for _, ts in SORTS for t in ts]

if __name__ == "__main__":
    import glob
    from PIL import Image, ImageDraw, ImageFont
    T.SLOT = 18; F = lambda n, b=True: ImageFont.truetype(glob.glob('/usr/share/fonts/**/DejaVuSans%s.ttf' % ('-Bold' if b else ''), recursive=True)[0], n)
    W = 1290; cols = 3; cw, ch = W // cols, 138; rows = sum((len(t) + cols - 1) // cols for _, t in SORTS); H = 70 + rows * ch + len(SORTS) * 44 + 10; im = Image.new("RGB", (W, H), (28, 26, 34)); d = ImageDraw.Draw(im); y = 12
    title = sys.argv[2] if len(sys.argv) > 2 else "Rough: seventeen things for the chests"; d.text((20, y), title, fill=(244, 220, 160), font=F(27)); y += 50
    for name, things in SORTS:
        d.text((20, y), name, fill=(200, 196, 210), font=F(22)); y += 38
        for i, (what, does, f) in enumerate(things):
            x, yy = 10 + (i % cols) * cw, y + (i // cols) * ch; d.rounded_rectangle((x, yy, x + 122, yy + 122), 10, fill=(46, 42, 58), outline=(86, 78, 104), width=3); s = f(); ys, xs = np.nonzero(s.on); a, b, c, e = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
            tile = np.zeros((b - a, e - c, 4), np.uint8); tile[..., :3] = np.clip(np.asarray(s.rgb)[a:b, c:e], 0, 255); tile[..., 3] = 255 * s.on[a:b, c:e]; k = 6; t = Image.fromarray(tile).resize(((e - c) * k, (b - a) * k), 0); im.paste(t, (x + 61 - t.width // 2, yy + 61 - t.height // 2), t)
            d.text((x + 134, yy + 4), what, fill=(246, 238, 220), font=F(21)); words, line, ly = does.split(), "", yy + 34
            for w in words + [None]:
                if w is None or d.textlength(line + " " + w, font=F(18, False)) > cw - 146: d.text((x + 134, ly), line.strip(), fill=(196, 190, 204), font=F(18, False)); ly += 23; line = ""
                if w: line += " " + w
        y += (len(things) + cols - 1) // cols * ch + 8
    im.crop((0, 0, W, min(H, y + 6))).save(sys.argv[1]); print(im.size)
