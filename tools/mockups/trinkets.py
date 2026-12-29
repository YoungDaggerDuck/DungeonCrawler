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


SLOT = 0                                                                                                                    # the most pixels each way, or none said: a slot of the bag holds eighteen (export_trinkets.py)


def out(v, high=20):
    s = v.picture(w=24, back=4, front=4, high=high); k = 1.0
    while SLOT:
        ys, xs = np.nonzero(s.on); most = max(xs.max() - xs.min() + 1, ys.max() - ys.min() + 1)
        if most <= SLOT: break
        # The same thing, looked at from a little farther off.
        k *= min(0.97, SLOT / most); w = Thing()
        for f, tones, g in v.parts: w.add(lambda x, y, z, f=f: f(x / k, y / k, z / k) * k, tones, None if g is None else (lambda x, y, z, n, g=g: g(x / k, y / k, z / k, n)))
        w.more = v.more; s = w.picture(w=24, back=4, front=4, high=high)
    return s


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
    for a in np.radians((20, 65, 115, 160, 205, 335, 250, 290)): c, s_ = np.cos(a), np.sin(a); v.add(lambda x, y, z, c=c, s_=s_: np.maximum(np.maximum(np.abs(-(x * 1.0) * s_ + (z - 8.6) * c) - 1.6 * np.clip(1 - ((x * c + (z - 8.6) * s_) - 6.6) / 3.4, 0, 1), np.abs(y - 0.6) - 1.0), np.maximum(6.0 - (x * c + (z - 8.6) * s_), (x * c + (z - 8.6) * s_) - 9.7)), IRON, flat(1.2))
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


def shield():
    """A round shield of boards, its rim of iron and its boss of brass."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 9) - 7.0, np.abs(y) - 0.7) - 0.2, TIMBER, lambda x, y, z, n: np.where(np.mod(x + 61.8, 3.6) < 0.8, -1.2, 0.9 + 0.5 * (np.floor((x + 61.8) / 3.6) % 2)))
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 9) - 7.4) - 0.8, np.abs(y - 0.2) - 0.9), IRON, lambda x, y, z, n: np.where(np.mod(np.arctan2(z - 9, x) * 8 / np.pi + 40.0, 2) < 0.5, 2.6, 0.9)); v.add(lambda x, y, z: pad(x, y, z, (0, 1.0, 9), (2.5, 1.9, 2.5), 2.1), BRASS, flat(0.9)); return out(v)


def tusk():
    """A boar's tusk, capped with brass, on a red cord."""
    v = Thing()
    for k in range(24): t = k / 23; g = 0.15 + 2.35 * t; v.add(lambda x, y, z, p=(6.0 * np.cos(g) - 0.4, 0, 3.4 + 9.6 * np.sin(g) * (1 - 0.28 * t)), r=2.5 * (1 - 0.86 * t) + 0.35: ball(x, y, z, p, r), BONE, flat(0.4))
    v.add(lambda x, y, z: np.maximum(np.hypot((x - 5.6) * 0.96, y) - 2.9, np.abs(z - 3.2) - 1.9), BRASS, lambda x, y, z, n: np.where(np.abs(z - 3.2) < 0.6, -1.0, 0.6)); v.add(lambda x, y, z: cap(x, y, z, (5.6, 1.2), (8.6, 0.8), 0.7), BLOOD, flat(1.2)); v.add(lambda x, y, z: cap(x, y, z, (8.6, 0.8), (9.2, 4.6), 0.7), BLOOD, flat(0.8)); return out(v)


def quiver():
    """A quiver with three arrows in it."""
    v = Thing()
    for k, (a, b, t) in enumerate(((-0.6, 14.6, LINEN), (2.4, 15.8, BLOOD), (5.4, 13.6, LINEN))):
        v.add(lambda x, y, z, a=a, b=b: cap(x, y + 0.8, z, (a - 1.4, 7), (a + 1.0, b), 0.55), STRAW, flat(1.0))
        for e in (-1, 1): v.add(lambda x, y, z, a=a, b=b, e=e: np.maximum(np.maximum(np.abs((x - a - 0.9 - 1.0 * e) * 0.95 - (z - b) * 0.28) - 0.75, np.abs(y + 0.4) - 0.6), np.abs(z - b - 0.4 * np.abs(e)) - 1.9), t, flat(1.6 if e < 0 else 0.3))
    v.add(lambda x, y, z: np.maximum(rod(x, 0 * y, z, (-4.4, 0, 3.0), (0.8, 0, 9.2), 3.2), np.abs(y - 0.4) - 2.2), HIDE, lambda x, y, z, n: np.where(np.abs(x * 0.64 + z * 0.77 + 0.2) < 0.8, 2.0, np.where(np.abs(x * 0.64 + z * 0.77 - 8.4) < 0.9, 2.2, 0.4))); v.add(lambda x, y, z: cap(x, y - 2.4, z, (-6.2, 7.0), (-0.6, 3.4), 0.65), BRASS, flat(0.8)); return out(v)


def whetstone():
    """A stone to sharpen a pick on, worn hollow, and what flies off it."""
    v = Thing(); u = lambda x, z: x * 0.94 + (z - 7) * 0.34; w = lambda x, z: -(x) * 0.34 + (z - 7) * 0.94
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(u(x, z)) - 8.0, np.abs(w(x, z)) - 3.3 + 0.7 * np.exp(-(u(x, z) / 3.4) ** 2) * (w(x, z) > 0)), np.abs(y) - 2.2) - 0.3, SLATE_, lambda x, y, z, n: np.where(w(x, z) > 1.8, 2.0, np.where(np.abs(w(x, z) + 1.4) < 0.5, -0.9, 0.5)))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(u(x, z) + 5.4) - 1.9, np.abs(w(x, z)) - 3.9), np.abs(y) - 2.8), HIDE, lambda x, y, z, n: np.where(np.mod(w(x, z) + 60.0, 2.0) < 0.6, -0.9, 0.7))
    for a, b, r in ((1.6, 13.4, 1.0), (4.6, 15.6, 1.2), (7.4, 13.2, 0.8)): v.add(lambda x, y, z, a=a, b=b, r=r: np.maximum(np.minimum(np.abs(x - a) + 2.6 * np.abs(z - b), np.abs(z - b) + 2.6 * np.abs(x - a)) - 1.7 * r, np.abs(y) - 0.8), FLAME, flat(2.2))
    return out(v)


def locket():
    """A heart of red glass in gold, on a chain."""
    H = lambda x, z, k: np.minimum(np.minimum(np.hypot(x + 3.1 * k, z - 8.8) - 3.3 * k, np.hypot(x - 3.1 * k, z - 8.8) - 3.3 * k), np.maximum(np.abs(x) * 0.74 + (8.8 - z) * 0.68 - 4.7 * k, z - 9.0)); v = Thing()
    v.add(lambda x, y, z: np.maximum(H(x, z, 1.24), np.abs(y) - 0.8), GOLD, flat(0.9)); v.add(lambda x, y, z: np.maximum(H(x, z, 0.80), np.abs(y - 1.0) - 0.6), BLOOD, lambda x, y, z, n: np.where(np.hypot(x + 2.4, z - 9.8) < 1.1, 3.4, 1.2 - 0.12 * (9 - z)))
    for e in (-1, 1):
        for k in range(5): v.add(lambda x, y, z, e=e, k=k: ball(x, y, z, (e * (0.6 + 1.7 * k), 0, 12.6 + 1.25 * k - 0.05 * k * k), 0.72), GOLD, flat(0.4 + 1.1 * (k % 2)))
    return out(v)


def tongs():
    """Tongs with long arms, to reach what is further off."""
    v = Thing()
    for e in (-1, 1):
        v.add(lambda x, y, z, e=e: cap(x, y - 0.5 * e, z, (e * 4.6, 1.6), (-e * 3.0, 13.0), 1.05), IRON, flat(1.0)); v.add(lambda x, y, z, e=e: cap(x, y - 0.5 * e, z, (e * 4.8, 1.2), (e * 3.0, 5.2), 1.7, 1.7), TIMBER, flat(0.7))
        v.add(lambda x, y, z, e=e: cap(x, y - 0.5 * e, z, (-e * 3.0, 13.0), (-e * 4.2, 15.6), 1.05), IRON, flat(1.4)); v.add(lambda x, y, z, e=e: cap(x, y - 0.5 * e, z, (-e * 4.2, 15.6), (-e * 1.4, 18.0), 1.0), IRON, flat(1.8))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 8.2) - 1.7, np.abs(y - 1.2) - 1.0), BRASS, flat(1.0)); return out(v)


def egg():
    """An egg of somebody large, speckled, with a crack across it."""
    v = Thing(); r = lambda z: 6.4 * np.sqrt(np.clip(1 - ((z - 7.8) / np.where(z > 7.8, 9.0, 6.8)) ** 2, 0, 1)); spot = lambda x, z: np.min([np.hypot(x - a, z - b) - q for a, b, q in ((-3.6, 5.2, 0.9), (2.4, 3.8, 1.0), (3.9, 7.4, 0.7), (-0.6, 6.8, 0.6))], 0)
    crack = lambda x, z: np.abs(z - 11.2 - 2.2 * (np.abs(np.mod(x + 61.0, 4.0) - 2.0) - 1.0)) < 0.62
    v.add(lambda x, y, z: np.maximum(np.hypot(x, y * 1.7) - r(z), np.maximum(z - 16.8, 1.0 - z)), SKY, lambda x, y, z, n: np.where(crack(x, z), -4.2, np.where(spot(x, z) < 0, -1.8, 1.4))); return out(v)


def key():
    """The key to a strongbox: iron, its bow a raven's head, a red thread through its eye."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.minimum(np.hypot(x, z - 14.4) - 3.9, np.maximum(np.abs((z - 14.0) + 0.42 * (x - 4.2)) - 1.25 + 0.16 * np.clip(x - 3.0, 0, 9), np.abs(x - 5.0) - 3.4)), np.abs(y) - 1.0), IRON, lambda x, y, z, n: np.where(z > 15.4, 1.7, 0.7))
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 1.0, z - 15.0) - 1.1, np.abs(y - 1.0) - 0.7), EMBER, flat(2.0)); v.add(lambda x, y, z: cap(x, y, z, (-0.4, 11.0), (-0.4, 1.4), 1.15), IRON, flat(0.9))
    for u, w in ((2.0, 3.6), (4.6, 2.7)): v.add(lambda x, y, z, u=u, w=w: np.maximum(np.maximum(np.abs(x - 0.4 - w / 2) - w / 2, np.abs(z - u) - 0.95), np.abs(y) - 1.0), IRON, flat(1.3))
    v.add(lambda x, y, z: cap(x, y, z, (-3.4, 13.0), (-6.8, 9.4), 0.75), BLOOD, flat(1.0)); v.add(lambda x, y, z: cap(x, y, z, (-6.8, 9.4), (-6.2, 6.0), 0.75), BLOOD, flat(0.6)); return out(v)


# As the owner wants them (29 December 2026, 18:37: "Some should also just give e.g., move speed and defense, etc. Think more terraria accessories ... in that case explain better!"): what each does, said outright, with its numbers.
PLAIN = [
    ("Fox paws", "You walk 15% faster.", paws), ("Round shield", "4 armour, and no hit pushes you back.", shield), ("Beetle shell", "6 armour.", beetle), ("Snail shell", "10 armour, but you walk 10% slower.", shell_),
    ("Boar's tusk", "Your swords and axes hit 15% harder.", tusk), ("Quiver", "Your bows and guns hit 15% harder.", quiver), ("Violet candle", "Your wands hit 15% harder.", stub), ("Cutpurse knife", "Everything you beat drops coins.", cutpurse),
    ("Whetstone", "You dig 25% faster.", whetstone), ("Long tongs", "You reach 2 tiles further to dig and build.", tongs), ("Heart locket", "One heart comes back every 8 seconds.", locket), ("Warm stone", "Beside any fire, a heart comes back every 3 seconds.", warmstone),
    ("Speckled egg", "After a hit you cannot be hurt for twice as long.", egg), ("Dragonfly", "One hit in eight misses you.", dragonfly), ("Frog's tongue", "What lies on the ground flies to you from 8 tiles.", tongue), ("Lucky tooth", "Every chest has one more thing in it.", tooth)]
TRICKS = [
    ("Grasshopper leg", "Tap a direction twice and you dash that way.", leg), ("Skipping boots", "Keep running and you can run over water. Stop, and you fall in.", boots), ("Magpie's hook", "Throw it at a wall and it pulls you there, over holes and water.", hook), ("Mole mitts", "Your pick breaks two blocks at once: the one you hit and the one behind it.", mitts),
    ("Homeward bell", "Ring it, stand still for 3 seconds, and you are home in your bed.", bell), ("Firefly jar", "Open it: the firefly leads you to the nearest chest you have not opened.", jar), ("Lamplighter's glove", "Sets your torches down for you as you walk through the dark.", lamplighter), ("Canary", "Sings when ore or gems are hidden in the rock close to you.", canary),
    ("Echo stone", "Every fifth hit does double damage.", echo), ("Thorn collar", "Whoever hits you up close takes 15 damage.", collar), ("Slime button", "Your arrows and bullets bounce off walls once.", button), ("Bottled gale", "Open it and everything around you is blown away. Again after 10 seconds.", gale),
    ("Grey feather", "Once a day, a hit that would kill you leaves you with 2 hearts.", feather), ("Raven mask", "The raven thieves take you for one of theirs, until you hit or rob them.", mask)]
ALL = [  # what it is called, what it does, how it is drawn: five sorts of six
    ("Skipping boots", "Run across water. Stop, and you are in it.", boots), ("Magpie's hook", "Throw it at rock and it pulls you there.", hook), ("Grasshopper leg", "Leap a hole, a fence or a beast.", leg), ("Mole mitts", "Every stroke digs two blocks deep.", mitts), ("Moth wings", "Walk on air for two seconds.", wings), ("Homeward bell", "Ring it and wake in your own bed.", bell),
    ("Firefly jar", "Flies ahead to a chest you have not opened.", jar), ("Bat's ear", "Hollow places behind rock light up.", ear), ("Canary", "Sings when ore or gems are close.", canary), ("Glass eye", "Shows false walls and buried things.", eye), ("Lamplighter's glove", "Sets your torches down as you walk.", lamplighter), ("Lucky tooth", "Every chest holds one thing more.", tooth),
    ("Dark candle", "The darker round you, the harder you hit.", stub), ("Echo stone", "Every fifth blow lands twice.", echo), ("Thorn collar", "What bites you is bitten.", collar), ("Ember heels", "Your dash leaves fire behind you.", heels), ("Slime button", "Your shots bounce once.", button), ("Frog's tongue", "Pulls loot and small beasts to you.", tongue),
    ("Snail shell", "Stand still, and it closes over you.", shell_), ("Beetle back", "The first blow from behind does nothing.", beetle), ("Puffball", "Hit you, and all round you fall asleep.", puff), ("Grey feather", "Once a day, you do not fall.", feather), ("Warm stone", "Hearts come back beside any fire.", warmstone), ("Dragonfly glass", "Shots slow down close to you.", dragonfly),
    ("Raven mask", "Thieves take you for one of theirs.", mask), ("Cutpurse knife", "Take what a sleeper has on him.", cutpurse), ("Fox paws", "No sleeper hears you.", paws), ("Old music box", "Beasts stop and listen.", musicbox), ("Bottled gale", "Blows everything away from you.", gale), ("Rook's coin", "Traders ask less, and show more.", coin)]

# What is in the game, in the order of Content's Items.Found.cs (the owner, 29 December 2026, 18:45: "Out with grasshopper leg ... Skipping boots too OP. Mole mitts too op ... Bottled gale out"): the plain ones, those with a trick, and what is used from the hand.
OUT_ = {"Grasshopper leg", "Skipping boots", "Mole mitts", "Bottled gale"}; HAND = ("Homeward bell", "Firefly jar")
GAME = [a for a in PLAIN] + [a for a in TRICKS if a[0] not in OUT_ and a[0] not in HAND] + [a for a in TRICKS if a[0] in HAND] + [("Raven key", "", key)]

if __name__ == "__main__":
    from PIL import Image
    k, cw, ch = 7, 28, 28; o = np.zeros((5 * ch, 6 * cw, 3)); o[:] = (38, 34, 46)
    for i, (_, _, f) in enumerate(ALL):
        s = f(); ys, xs = np.nonzero(s.on); r, c = divmod(i, 6); y0, x0 = r * ch + (ch - (ys.max() - ys.min() + 1)) // 2 - ys.min(), c * cw + (cw - (xs.max() - xs.min() + 1)) // 2 - xs.min(); o[r * ch + 2:r * ch + ch - 2, c * cw + 2:c * cw + cw - 2] = (54, 48, 64)
        for y, x in zip(ys, xs): o[min(max(y + y0, 0), 5 * ch - 1), min(max(x + x0, 0), 6 * cw - 1)] = s.rgb[y, x]
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1])
