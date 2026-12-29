#!/usr/bin/env python3
"""
What one finds in chests and wears: thirty small things that each change what one can do (step 7 of the plan; the owner, 29 December 2026: "more chests around these with eg accessories", "think of terraria many accessories"; the plan had
them in its step 27). Each eighteen pixels or so, exact shapes in flat tones as everything in the bag is. Names and what they do are proposals.

    python3 -W ignore tools/mockups/trinkets.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import GOLD, LINEN, STRAW, Thing, ball, box, pad, rod  # noqa: E402
from block import ramp  # noqa: E402
from chests import BRASS, HIDE, IRON  # noqa: E402
from newplaces import BLACK_IRON, BLOOD, BONE, JELLY, RAVEN, VIOLET  # noqa: E402
from smallplaces import CLAY, EMBER, FLAME, GLOWCAP, MOSS_, SHELL, SLATE_, STONE, TIMBER, WAX  # noqa: E402

GLASS = ramp("#22485a", "#35707e", "#559ea2", "#86c8c0", "#b8e8da", "#e2fbee", "#ffffff")
WINGS = ramp("#4a3c48", "#74626a", "#a48e88", "#ccb6a0", "#e8d8bc", "#faf0da", "#ffffff")
YELLOW = ramp("#6a4210", "#a06c14", "#d49c1c", "#f6c834", "#ffe466", "#fff4a8", "#ffffff")
FOX = ramp("#4a1a10", "#7c3014", "#b4501c", "#e0782c", "#f8a24c", "#ffcc88", "#fff0d4")
LEAF = ramp("#16301e", "#254e28", "#3a7432", "#599a3e", "#84c052", "#b8e07c", "#ecfac0")
FROG = ramp("#5a1430", "#8c2444", "#c43e5c", "#ec6878", "#fc9c98", "#ffccc0", "#fff0ea")
SKY = ramp("#1c2c54", "#2c4a80", "#4670ac", "#6c9cd0", "#9cc6ea", "#d0eafa", "#ffffff")
flat = lambda t: (lambda x, y, z, n: t)
wide = lambda x, y, z, d=1.2: np.abs(y) - d
cap = lambda x, y, z, a, b, r, d=1.4: np.maximum(rod(x, 0 * y, z, (a[0], 0, a[1]), (b[0], 0, b[1]), r), np.abs(y) - d)


def out(v, high=20): return v.picture(w=24, back=4, front=4, high=high)


def boots():
    v = Thing()
    for a, b in ((-4.0, -1.0), (3.4, 1.0)): v.add(lambda x, y, z, a=a, b=b: np.minimum(pad(x, y, z, (a, b, 8.6), (2.7, 2.2, 5.0), 2.8), pad(x, y, z, (a + 1.6, b, 3.8), (4.4, 2.4, 2.1), 2.6)), HIDE, lambda x, y, z, n: np.where(z > 11.6, 1.4, 0.3)); v.add(lambda x, y, z, a=a, b=b: pad(x, y, z, (a + 1.6, b, 1.6), (5.0, 2.6, 1.0), 2.4), SKY, flat(0.8))
    for a, u in ((-8.6, 1.0), (9.4, 1.4), (0, 0.6)): v.add(lambda x, y, z, a=a, u=u: ball(x, y, z, (a, 2, u), 0.9), SKY, flat(2.4))
    return out(v)


def hook():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x + 1.0, z - 6.4) - 4.6) - 1.1, np.maximum(np.abs(y) - 1.1, z - 7.6 + 0.7 * (x < 0))), IRON, flat(0.9)); v.add(lambda x, y, z: cap(x, y, z, (3.6, 7), (3.6, 15), 1.1), IRON, flat(0.9)); v.add(lambda x, y, z: cap(x, y, z, (-5.8, 7.0), (-4.0, 9.4), 0.9), IRON, flat(1.6)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 3.6, z - 16.4) - 1.9) - 0.7, np.abs(y) - 0.8), IRON, flat(0.6))
    for k in range(9): t = k / 8; a, u = 3.6 - 3.4 * t - 6 * t * t, 17.6 + 1.4 * np.sin(t * 5) - 4.4 * t * t; v.add(lambda x, y, z, a=a, u=u: ball(x, y, z, (a, -1.0, u), 0.95), STRAW, flat(0.8 if k % 2 else -0.2))
    return out(v)


def leg():
    v = Thing(); v.add(lambda x, y, z: cap(x, y, z, (-6.4, 3.0), (-0.6, 15.4), 1.0), LEAF, flat(0.2)); v.add(lambda x, y, z: np.maximum(pad(x * 0.86 + (z - 9.6) * 0.5, y, (z - 9.6) * 0.86 - x * 0.5 + 0.0, (3.4, 0, 0.6), (2.5, 1.6, 7.2), 2.0), -99), LEAF, flat(0.6)); v.add(lambda x, y, z: cap(x, y, z, (-6.4, 3.0), (-9.0, 1.4), 0.8), LEAF, flat(0.6))
    for k in range(4): a, u = -5.2 + 1.4 * k, 5.4 + 3.0 * k; v.add(lambda x, y, z, a=a, u=u: cap(x, y, z, (a, u), (a - 1.8, u + 0.6), 0.5), LEAF, flat(1.6))
    return out(v)


def mitts():
    v = Thing()
    for a, e in ((-4.6, -1), (4.6, 1)):
        v.add(lambda x, y, z, a=a: pad(x, y, z, (a, 0, 6.6), (4.0, 2.4, 4.6), 2.4), RAVEN, flat(0.6)); v.add(lambda x, y, z, a=a: pad(x, y, z, (a, 0, 2.6), (3.2, 2.2, 1.7), 2.6), BLOOD, flat(0.6))
        for k in (-1, 0, 1): v.add(lambda x, y, z, a=a, k=k: cap(x, y, z, (a + 2.5 * k, 10.4), (a + 2.9 * k, 15.4 - 0.9 * abs(k)), 1.05 - 0.0), BONE, flat(0.8))
    return out(v)


def wings():
    v = Thing()
    for e in (-1, 1): v.add(lambda x, y, z, e=e: pad(x * 0.9 + e * (z - 12) * -0.30, y, (z - 12.4) + 0.42 * e * x - 3.0, (e * 5.4, 0, 0), (5.4, 1.2, 4.0), 2.1), WINGS, lambda x, y, z, n, e=e: np.where(np.hypot(x - e * 5.6, z - 12.4) < 1.5, -3.0, np.where(np.hypot(x - e * 5.6, z - 12.4) < 2.6, 1.4, 0.2))); v.add(lambda x, y, z, e=e: pad(x, y, z, (e * 3.8, 0, 6.0), (3.6, 1.1, 3.6), 2.1), WINGS, flat(-0.4))
    v.add(lambda x, y, z: pad(x, y, z, (0, 0.6, 8.6), (1.2, 1.4, 5.4), 2.1), RAVEN, flat(0.8)); return out(v)


def bell():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, y) - 2.2 - 4.4 * np.clip((12 - z) / 9.4, 0, 1) ** 1.7 - 1.2 * np.clip((3.6 - z) / 1.4, 0, 1), np.maximum(z - 12.6, 2.2 - z)), BRASS, lambda x, y, z, n: np.where(np.abs(z - 4.6) < 0.7, -1.0, 0.4)); v.add(lambda x, y, z: ball(x, y, z, (0, 0.6, 1.6), 1.7), BLACK_IRON, flat(1.2)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 14.6) - 2.0) - 0.7, np.abs(y) - 0.8), BRASS, flat(0.6))
    v.add(lambda x, y, z: cap(x, y, z, (0, 16.4), (4.6, 18.4), 0.8), BLOOD, flat(1.0)); v.add(lambda x, y, z: cap(x, y, z, (0, 16.4), (5.4, 14.6), 0.8), BLOOD, flat(0.6)); return out(v)


def jar():
    v = Thing(); v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0, 0, 6.6), (6.0, 2.6, 6.6), 3.2), z - 12.6), GLASS, lambda x, y, z, n: np.where(np.hypot(x - 0.4, z - 6.4) < 3.6, 2.0, -0.6)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 4.6, np.abs(z - 13.8) - 1.6), np.abs(y) - 2.2), TIMBER, flat(0.8)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.4, z - 5.8) - 1.9, np.abs(y - 2.6) - 0.7), FLAME, flat(2.0)); v.add(lambda x, y, z: cap(x, y - 2.8, z, (0.4, 8.0), (0.4, 8.4), 1.2, 0.6), RAVEN, flat(0.0))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: cap(x, y - 2.6, z, (0.4 + e * 1.0, 7.6), (0.4 + e * 3.0, 9.2), 0.9, 0.6), LINEN, flat(1.6))
    return out(v)


def ear():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 0.12 * (z - 8)) - 6.6 * (1 - np.clip((z - 3) / 15, 0, 1)) ** 0.8, np.abs(y) - 1.4), 1.6 - z), HIDE, flat(-0.2)); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 0.12 * (z - 8)) - 4.2 * (1 - np.clip((z - 3.4) / 12, 0, 1)) ** 0.8, np.abs(y - 0.8) - 1.2), 3.0 - z), FROG, flat(0.2)); v.add(lambda x, y, z: cap(x, y - 2, z, (-3.8, 4.4), (0.4, 7.4), 0.55), HIDE, flat(-0.8)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 5.6, z - 3.4) - 2.0) - 0.7, np.abs(y - 1) - 0.8), GOLD, flat(1.0)); return out(v)


def canary():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 7.0, np.abs(z - 1.6) - 1.3), np.abs(y) - 2.4), BRASS, flat(0.2)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, np.maximum(z - 9.0, 0)) - 6.6) - 0.7, np.maximum(np.abs(y) - 1.0, 2 - z)), BRASS, flat(0.8)); [v.add(lambda x, y, z, a=a: np.maximum(np.maximum(np.abs(x - a) - 0.45, np.abs(y + 2.4) - 0.4), np.maximum(2 - z, np.hypot(x, np.maximum(z - 9.0, 0)) - 6.4)), BRASS, flat(-1.2)) for a in (-3.4, 0.0, 3.4)]
    v.add(lambda x, y, z: pad(x, y, z, (-0.8, 0, 6.6), (3.7, 1.8, 2.9), 2.1), YELLOW, flat(0.4)); v.add(lambda x, y, z: pad(x, y, z, (2.0, 0.4, 9.9), (2.3, 1.7, 2.2), 2.1), YELLOW, flat(0.9)); v.add(lambda x, y, z: cap(x, y - 1.2, z, (4.2, 9.8), (5.4, 9.3), 0.8, 0.8), EMBER, flat(1.6)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 2.6, z - 10.5) - 0.75, np.abs(y - 2.2) - 0.6), RAVEN, flat(-2.4)); v.add(lambda x, y, z: cap(x, y - 1.6, z, (-2.8, 6.4), (0.2, 5.6), 1.1, 0.6), YELLOW, flat(-1.0)); v.add(lambda x, y, z: cap(x, y, z, (-4.0, 5.6), (-5.4, 4.0), 0.8), YELLOW, flat(-0.6))
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 17.2) - 1.5) - 0.6, np.abs(y) - 0.7), BRASS, flat(1.0)); return out(v)


def eye():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 8.4), (7.0, 2.6, 6.8), 2.05), LINEN, flat(0.3)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.6, z - 8.0) - 4.1, np.abs(y - 2.2) - 1.0), GLASS, lambda x, y, z, n: np.where(np.hypot(x - 0.6, z - 8.0) > 3.1, -1.6, 0.4 + 0.2 * (z - 8))); v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.6, z - 8.0) - 1.8, np.abs(y - 2.8) - 0.8), RAVEN, flat(-3.0)); v.add(lambda x, y, z: np.maximum(np.hypot(x + 0.9, z - 10.2) - 1.15, np.abs(y - 3.2) - 0.7), LINEN, flat(3.0)); return out(v)


def lamplighter():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 6.8), (4.4, 2.4, 4.4), 2.6), HIDE, flat(0.4)); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 2.0), (4.8, 2.6, 1.6), 3.0), GOLD, flat(0.4))
    for k in range(4): a = -3.3 + 2.2 * k; v.add(lambda x, y, z, a=a, k=k: cap(x, y, z, (a, 9), (a * 1.1, 13.4 - (0.9 if k in (0, 3) else 0)), 1.1, 1.8), HIDE, flat(0.6 if k % 2 else 0.2))
    v.add(lambda x, y, z: cap(x, y, z, (4.0, 7), (7.0, 10.6), 1.2, 1.8), HIDE, flat(0.5)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 7.6 - 0.5 * np.sin(z), y) - 1.9 * np.clip(1.1 - (np.clip(z - 11.6, 0, None) / 6.0) ** 1.3, 0, 1), 11.0 - z), FLAME, flat(1.6)); return out(v)


def tooth():
    v = Thing(); v.add(lambda x, y, z: np.minimum(pad(x, y, z, (0, 0, 9.6), (4.8, 2.8, 4.0), 2.6), np.minimum(cap(x, y, z, (-2.8, 8), (-3.0, 3.0), 1.7, 2.0), cap(x, y, z, (2.8, 8), (3.0, 3.0), 1.7, 2.0))), GOLD, flat(0.5)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 14.6) - 1.7) - 0.6, np.abs(y) - 0.7), BRASS, flat(0.6)); v.add(lambda x, y, z: cap(x, y, z, (0, 16.2), (-6.0, 18.6), 0.55), HIDE, flat(1.0)); v.add(lambda x, y, z: cap(x, y, z, (0, 16.2), (6.0, 18.6), 0.55), HIDE, flat(1.0)); return out(v)


def stub():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, y) - 3.8 - 1.8 * np.exp(-np.maximum(z - 1.0, 0) / 1.2) - 0.7 * (np.sin(x * 2.4) > 0.4) * (z < 6), np.maximum(z - 9.4, -z)), WAX, flat(-0.2)); v.add(lambda x, y, z: np.maximum(np.hypot(x, y) - 0.6, np.abs(z - 10) - 1.2), RAVEN, flat(-1)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.5 * np.sin(z * 0.8), y) - 2.3 * np.clip(1.1 - (np.clip(z - 11.6, 0, None) / 6.8) ** 1.3, 0, 1), 10.6 - z), VIOLET, flat(1.8)); v.add(lambda x, y, z: np.maximum(np.hypot(x, y - 1.4) - 1.0, np.abs(z - 12.4) - 1.4), WAX, flat(2.4)); return out(v)


def echo():
    v = Thing()
    for q, t in ((7.4, -0.4), (5.2, 0.6), (3.0, 1.6)): v.add(lambda x, y, z, q=q: np.maximum(np.maximum(np.abs(x) * 0.92 + np.abs(z - 9) * 0.92 - q * 1.05, np.maximum(np.abs(x), np.abs(z - 9)) - q * 0.94), np.abs(y + 4 - 0.8 * (8 - q)) - 1.0), SLATE_ if q > 6 else (SKY if q > 4 else GLASS), flat(t))
    return out(v)


def collar():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x / 1.1, (z - 8.6)) - 5.4) - 1.5, np.abs(y) - 1.6), HIDE, flat(0.4))
    for a in np.radians((20, 65, 115, 160, 205, 335, 250, 290)): c, s_ = np.cos(a), np.sin(a); v.add(lambda x, y, z, c=c, s_=s_: np.maximum(np.maximum(np.abs(-(x * 1.0) * s_ + (z - 8.6) * c) - 1.6 * np.clip(1 - ((x * c + (z - 8.6) * s_) - 6.6) / 3.4, 0, 1), np.abs(y - 0.6) - 1.0), 6.0 - (x * c + (z - 8.6) * s_)), IRON, flat(1.2))
    v.add(lambda x, y, z: box(x, y, z, -1.8, 1.8, 0.4, 2.4, 1.2, 4.6, 0.4), BRASS, flat(0.8)); return out(v)


def heels():
    v = Thing(); v.add(lambda x, y, z: np.minimum(pad(x, y, z, (-1.0, 0, 10.4), (3.2, 2.4, 5.2), 2.8), pad(x, y, z, (1.6, 0, 5.0), (5.2, 2.6, 2.4), 2.6)), BLACK_IRON, lambda x, y, z, n: np.where(z > 13.6, 1.4, 0.5)); v.add(lambda x, y, z: pad(x, y, z, (1.6, 0, 2.6), (5.8, 2.8, 1.1), 2.4), EMBER, flat(1.4))
    for a, u, r in ((-5.4, 2.4, 2.0), (-8.2, 3.4, 1.5), (-6.8, 6.4, 1.3)): v.add(lambda x, y, z, a=a, u=u, r=r: np.maximum(np.hypot(x - a, y) - r * np.clip(1.1 - np.clip(z - u, 0, None) / (r * 2.6), 0, 1), u - r * 0.8 - z), FLAME, flat(1.0))
    return out(v)


def button():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 8.6) - 6.6, np.abs(y) - 2.0) - 0.5, JELLY, lambda x, y, z, n: np.where(np.hypot(x, z - 8.6) > 5.2, 1.0, 0.0)); 
    for a in (-1.9, 1.9):
        for u in (-1.9, 1.9): v.add(lambda x, y, z, a=a, u=u: np.maximum(np.hypot(x - a, z - 8.6 - u) - 1.0, np.abs(y - 2.2) - 0.8), JELLY, flat(-3.0))
    v.add(lambda x, y, z: cap(x, y - 2.4, z, (-3.8, 11.8), (-2.0, 13.4), 0.8), JELLY, flat(3.4)); return out(v)


def tongue():
    v = Thing()
    for k in range(26): t = k / 25; a = 5.6 * (1 - 0.86 * t); g = -1.2 + 7.6 * t; v.add(lambda x, y, z, p=(a * np.cos(g) - 0.6, 0.6 * t, 8.4 + a * np.sin(g)), r=1.7 - 0.7 * t: ball(x, y, z, p, r), FROG, flat(0.5 - 0.4 * (k % 3 == 0)))
    v.add(lambda x, y, z: pad(x, y, z, (5.6, 0.6, 3.0), (2.6, 1.6, 1.8), 2.2), FROG, flat(1.2)); return out(v)


def shell_():
    v = Thing()
    for k in range(34): t = k / 33; a = 5.6 * (1 - 0.90 * t); g = -0.4 + 9.4 * t; v.add(lambda x, y, z, p=(a * np.cos(g) + 0.6, 1.6 * t, 8.6 + a * np.sin(g)), r=2.5 - 1.3 * t: ball(x, y, z, p, r), SHELL if False else CLAY, flat(0.9 - 1.0 * (k % 5 == 0)))
    v.add(lambda x, y, z: pad(x, y, z, (-2.4, 0, 2.2), (7.0, 2.0, 1.5), 2.2), LINEN, flat(0.2)); v.add(lambda x, y, z: cap(x, y, z, (-8.0, 3), (-9.4, 6.2), 0.55), LINEN, flat(0.4)); return out(v)


def beetle():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 7.4), (6.6, 3.6, 6.4), 2.2), VIOLET, lambda x, y, z, n: np.where(np.abs(x) < 0.55, -2.2, np.where(np.hypot(np.abs(x) - 3.2, z - 8.6) < 1.3, 1.4, -0.2))); v.add(lambda x, y, z: pad(x, y, z, (0, 0.4, 14.0), (3.8, 2.6, 2.2), 2.2), RAVEN, flat(0.6)); v.add(lambda x, y, z: np.maximum(np.abs(np.abs(x) - 2.6 - 0.3 * (z - 15)) - 0.6, np.maximum(np.abs(y) - 0.8, np.abs(z - 17) - 1.6)), RAVEN, flat(1.0)); return out(v)


def puff():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 7.0), (6.4, 5.2, 5.6), 2.1), WINGS, lambda x, y, z, n: np.where((np.mod(np.floor(x * 0.8 + 40) * 5 + np.floor(z * 0.8 + 40) * 7, 9) < 1.4), 1.0, 0.0)); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 1.8), (2.6, 2.2, 1.8), 2.2), STRAW, flat(0.0)); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 12.4) - 1.5, np.abs(y - 1.6) - 2), HIDE, flat(-1.6))
    for a, u, r in ((-3.6, 15.4, 1.4), (0.6, 17.0, 1.7), (4.4, 15.2, 1.2), (7.2, 12.4, 0.9)): v.add(lambda x, y, z, a=a, u=u, r=r: ball(x, y, z, (a, 0, u), r), LEAF, flat(1.8))
    return out(v)


def feather():
    v = Thing(); X = lambda x, z: x + 0.5 * (z - 9) * -1.0; v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(X(x, z)) - 3.8 * np.sqrt(np.clip(1 - ((z - 10.4) / 7.4) ** 2, 0, 1)), np.abs(y) - 0.9), np.where(np.mod(z - 0.8 * np.abs(X(x, z)), 4.6) < 0.7, 0.4, -9)), SLATE_, lambda x, y, z, n: np.where(X(x, z) < 0, 1.8, 0.4)); v.add(lambda x, y, z: cap(x, y - 0.8, z, (-4.4, 1.0), (3.6, 16.6), 0.6), LINEN, flat(1.0)); return out(v)


def warmstone():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, 0, 7.4), (7.0, 4.4, 5.6), 2.3), SLATE_, lambda x, y, z, n: (np.where(np.abs(z - 7.4 - 2.2 * np.sin(x * 0.62)) < 0.85, 1.4, 0.0), np.where(np.abs(z - 7.4 - 2.2 * np.sin(x * 0.62)) < 0.85, 0, -1))); v.more = [EMBER]
    for a in (-3.4, 0.4, 4.0): v.add(lambda x, y, z, a=a: np.maximum(np.abs(x - a - 0.8 * np.sin(z * 1.2)) - 0.6, np.maximum(np.abs(y) - 0.6, np.abs(z - 16.2) - 1.9)), WINGS, flat(1.2))
    return out(v)


def dragonfly():
    v = Thing(); v.add(lambda x, y, z: cap(x, y - 1.4, z, (0, 12.4), (0.8, 1.6), 0.95), SKY, lambda x, y, z, n: np.where(np.mod(z, 2.6) < 0.7, -1.2, 0.6)); v.add(lambda x, y, z: pad(x, y, z, (0, 1.6, 12.6), (1.9, 1.7, 2.3), 2.1), SKY, flat(0.8)); [v.add(lambda x, y, z, e=e: ball(x, y, z, (e * 1.5, 2.4, 15.2), 1.3), LEAF, flat(1.0)) for e in (-1, 1)]
    for e in (-1, 1):
        for u, d in ((12.6, 0.16), (9.8, -0.18)): v.add(lambda x, y, z, e=e, u=u, d=d: pad(x, y, z - e * d * x, (e * 5.6, 0, u), (5.0, 0.8, 1.7), 2.1), GLASS, lambda x, y, z, n, e=e: np.where(np.mod(np.abs(x), 2.4) < 0.6, -0.8, 1.0))
    return out(v)


def mask():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (0, -1, 11.6), (6.2, 3.4, 5.0), 2.3), BONE, flat(-0.2)); v.add(lambda x, y, z: rod(x, y, z, (0, 1.6, 10.0), (0, 3.6, 2.4), 2.0) + 0.16 * (10 - z), BONE, flat(0.5)); [v.add(lambda x, y, z, e=e: np.maximum(np.hypot(x - e * 3.0, z - 12.2) - 1.9, np.abs(y - 2.4) - 1.2), RAVEN, flat(-2.4)) for e in (-1, 1)]; [v.add(lambda x, y, z, e=e: np.maximum(np.hypot(x - e * 3.0, z - 12.2) - 0.8, np.abs(y - 3.4) - 1.0), FLAME, flat(1.4)) for e in (-1, 1)]
    for e, u in ((-1, 0), (1, 0), (-0.4, 1.4), (0.4, 1.4)): v.add(lambda x, y, z, e=e, u=u: cap(x, y + 1.4, z, (e * 4.0, 15), (e * 6.6, 18.4 + u), 1.0), RAVEN, flat(1.0))
    return out(v, 22)


def cutpurse():
    v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (1.6, 0, 6.0), (5.6, 3.6, 5.4), 2.3), HIDE, flat(0.4)); v.add(lambda x, y, z: pad(x, y, z, (1.6, 0, 12.4), (2.6, 1.8, 1.8), 2.0), HIDE, flat(0.8)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 1.6, y) - 2.4) - 0.7, np.abs(z - 10.8) - 0.6), BLOOD, flat(1.0)); v.add(lambda x, y, z: cap(x, y - 3.4, z, (-1.2, 2.4), (3.6, 4.4), 0.6), RAVEN, flat(-1.4))
    for a, u in ((-6.0, 1.0), (-8.2, 1.0), (-7.0, 2.6)): v.add(lambda x, y, z, a=a, u=u: np.maximum(np.hypot(x - a, y - 1) - 1.7, np.abs(z - u) - 0.8), GOLD, flat(1.0))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs((x + 5.4) * 0.8 - (z - 10) * 0.6) - 1.0, np.abs(y - 2) - 0.8), np.abs((x + 5.4) * 0.6 + (z - 10) * 0.8) - 4.8), IRON, flat(1.6)); return out(v)


def paws():
    v = Thing()
    for a, u in ((-4.2, 3.4), (4.4, 6.4)):
        v.add(lambda x, y, z, a=a, u=u: pad(x, y, z, (a, 0, u + 1.4), (3.9, 2.4, 3.3), 2.3), FOX, flat(0.4)); v.add(lambda x, y, z, a=a, u=u: pad(x, y, z, (a, 1.8, u + 0.6), (1.9, 1.4, 1.5), 2.2), RAVEN, flat(0.0))
        for k in (-1, 0, 1): v.add(lambda x, y, z, a=a, u=u, k=k: ball(x, y, z, (a + 2.5 * k, 0.8, u + 4.6 + 0.9 * (k == 0)), 1.5), FOX, flat(0.8)); v.add(lambda x, y, z, a=a, u=u, k=k: ball(x, y, z, (a + 2.5 * k, 1.9, u + 4.6 + 0.9 * (k == 0)), 0.75), RAVEN, flat(0.0))
    return out(v)


def musicbox():
    v = Thing(); v.add(lambda x, y, z: box(x, y, z, -7.0, 7.0, -4, 3, 1.0, 8.4, 0.6), TIMBER, lambda x, y, z, n: np.where((n[..., 1] > 0.6) & (np.abs(np.hypot(x, z - 4.8) - 2.0) < 0.6), 2.6, 0.0)); v.add(lambda x, y, z: box(x, y, z, -7.4, 7.4, -5.6, -4.0, 8.0, 15.0, 0.6), TIMBER, flat(0.6)); v.add(lambda x, y, z: np.maximum(np.hypot(y + 1.4, z - 9.0) - 1.9, np.abs(x) - 4.8), BRASS, lambda x, y, z, n: np.where(np.mod(np.floor(x) * 3 + np.floor(z * 2), 5) < 1, 1.8, 0.2)); v.add(lambda x, y, z: cap(x, y - 1, z, (7.6, 5.4), (10.0, 5.4), 0.7), BRASS, flat(1.0)); v.add(lambda x, y, z: cap(x, y - 1, z, (10.0, 5.4), (10.0, 8.6), 0.7), BRASS, flat(1.0)); v.add(lambda x, y, z: ball(x, y, z, (10.0, 1, 9.4), 1.1), BLOOD, flat(1.4)); return out(v)


def gale():
    v = Thing(); v.add(lambda x, y, z: np.minimum(pad(x, y, z, (0, 0, 6.2), (5.6, 4.4, 5.8), 2.3), np.maximum(np.hypot(x, y) - 1.9, np.abs(z - 12.8) - 2.0)), GLASS, lambda x, y, z, n: np.where(np.abs(np.hypot(x - 0.4, z - 6.0) - 2.2 - 0.36 * np.arctan2(z - 6.0, x)) < 0.8, 2.2, -0.5)); v.add(lambda x, y, z: np.maximum(np.hypot(x, y) - 2.3, np.abs(z - 15.6) - 1.4), TIMBER, flat(0.8)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, y) - 2.4) - 0.6, np.abs(z - 12.0) - 0.6), STRAW, flat(0.8)); return out(v)


def coin():
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 8.8) - 7.4, np.abs(y) - 1.4) - 0.3, GOLD, lambda x, y, z, n: np.where(np.hypot(x, z - 8.8) > 6.0, 1.2, 0.0)); bird = lambda x, z: np.minimum(np.minimum(np.hypot((x + 0.8) / 1.25, z - 7.4) - 2.5, np.hypot(x - 1.6, z - 11.0) - 1.8), np.minimum(np.maximum(np.abs(z - 10.8 + 0.35 * (x - 3.0)) - 0.8, np.abs(x - 4.0) - 1.4), np.maximum(np.abs((z - 5.6) - 0.5 * (x + 4.0)) - 1.0, np.abs(x + 4.0) - 1.8)))
    v.add(lambda x, y, z: np.maximum(bird(x, z), np.abs(y - 1.6) - 0.8), RAVEN, flat(0.2)); v.add(lambda x, y, z: np.maximum(np.hypot(x - 2.0, z - 11.4) - 0.6, np.abs(y - 2.4) - 0.6), GOLD, flat(3.0)); return out(v)


ALL = [  # what it is called, what it does, how it is drawn: five sorts of six
    ("Skipping boots", "Run across water. Stop, and you are in it.", boots), ("Magpie's hook", "Throw it at rock and it pulls you there.", hook), ("Grasshopper leg", "Leap a hole, a fence or a beast.", leg), ("Mole mitts", "Every stroke digs two blocks deep.", mitts), ("Moth wings", "Walk on air for two seconds.", wings), ("Homeward bell", "Ring it and wake in your own bed.", bell),
    ("Firefly jar", "Flies ahead to a chest you have not opened.", jar), ("Bat's ear", "Hollow places behind rock light up.", ear), ("Canary", "Sings when ore or gems are close.", canary), ("Glass eye", "Shows false walls and buried things.", eye), ("Lamplighter's glove", "Sets your torches down as you walk.", lamplighter), ("Lucky tooth", "Every chest holds one thing more.", tooth),
    ("Dark candle", "The darker round you, the harder you hit.", stub), ("Echo stone", "Every fifth blow lands twice.", echo), ("Thorn collar", "What bites you is bitten.", collar), ("Ember heels", "Your dash leaves fire behind you.", heels), ("Slime button", "Your shots bounce once.", button), ("Frog's tongue", "Pulls loot and small beasts to you.", tongue),
    ("Snail shell", "Stand still, and it closes over you.", shell_), ("Beetle back", "The first blow from behind does nothing.", beetle), ("Puffball", "Hit you, and all round you fall asleep.", puff), ("Grey feather", "Once a day, you do not fall.", feather), ("Warm stone", "Hearts come back beside any fire.", warmstone), ("Dragonfly glass", "Shots slow down close to you.", dragonfly),
    ("Raven mask", "Thieves take you for one of theirs.", mask), ("Cutpurse knife", "Take what a sleeper has on him.", cutpurse), ("Fox paws", "No sleeper hears you.", paws), ("Old music box", "Beasts stop and listen.", musicbox), ("Bottled gale", "Blows everything away from you.", gale), ("Rook's coin", "Traders ask less, and show more.", coin)]

if __name__ == "__main__":
    from PIL import Image
    k, cw, ch = 7, 28, 28; o = np.zeros((5 * ch, 6 * cw, 3)); o[:] = (38, 34, 46)
    for i, (_, _, f) in enumerate(ALL):
        s = f(); ys, xs = np.nonzero(s.on); r, c = divmod(i, 6); y0, x0 = r * ch + (ch - (ys.max() - ys.min() + 1)) // 2 - ys.min(), c * cw + (cw - (xs.max() - xs.min() + 1)) // 2 - xs.min(); o[r * ch + 2:r * ch + ch - 2, c * cw + 2:c * cw + cw - 2] = (54, 48, 64)
        for y, x in zip(ys, xs): o[min(max(y + y0, 0), 5 * ch - 1), min(max(x + x0, 0), 6 * cw - 1)] = s.rgb[y, x]
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1])
