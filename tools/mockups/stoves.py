#!/usr/bin/env python3
"""
What warms the hermit's room (the owner, 29 December 2026, of the iron stove with its tall pipe: "Not the biggest fan of this. Maybe shorten a bit and redesign"): low things, broad and round, to choose from.

    1  a hearth of field stones under an oak beam, two tiles broad
    2  a pot-bellied iron stove with a copper kettle on it, one tile
    3  a clay oven that is a toadstool, as his hat is, one tile
    4  a plain clay oven, one tile

He chose the second ("2 is perfect there").

    python3 -W ignore tools/mockups/stoves.py out.png [numbers]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import GOLD, Thing, ball, box, log, rod  # noqa: E402
from block import field, ramp  # noqa: E402
from smallplaces import CLAY, COPPER, EMBER, FLAME, GLOWCAP, LAIR, STONE, TIMBER, WAX  # noqa: E402

IRON = ramp("#17161f", "#282834", "#3d3e4d", "#575a6a", "#7a7f8e", "#a8adb8", "#dde0e4")
CAP = ramp("#3c1012", "#6a1c18", "#9c3020", "#cc5030", "#ee7e4e", "#ffb084", "#ffe2c4")
CREAM = ramp("#5c4a40", "#86705c", "#ae967a", "#d0ba98", "#e8d8b8", "#f8eed8", "#ffffff")


def stones(x, h, across=6.2, up=4.6, seed=0):
    """Field stones laid in courses: how light each is, and dark between them."""
    row = np.floor(h / up); a = x + 200 + across * 0.5 * np.mod(row, 2) + 1.3 * np.sin(row * 2.1 + seed); col = np.floor(a / across); u, w = np.mod(a, across) - across / 2, np.mod(h, up) - up / 2
    n = np.maximum(np.abs(u) / (across / 2), np.abs(w) / (up / 2)); corner = np.hypot(np.maximum(np.abs(u) - (across / 2 - 1.5), 0), np.maximum(np.abs(w) - (up / 2 - 1.5), 0)); own = np.mod(np.sin(col * 12.9898 + row * 78.233 + seed) * 43758.5453, 1)
    return np.where((n > 0.86) | (corner > 1.05), -1.7, (own - 0.5) * 1.3 + 0.55 * (w > up / 2 - 1.9) - 0.35 * (w < -up / 2 + 1.5))


def tongues(v, at, seed=0):
    """Flames: tear-shaped, the hot heart of each paler."""
    for i, (x0, y0, z0, r, h) in enumerate(at):
        def f(x, y, z, x0=x0, y0=y0, z0=z0, r=r, h=h, i=i):
            u = np.clip((z - z0) / h, 0, 1); wide = r * np.sqrt(np.clip(u * 3.4, 0, 1)) * (1 - u) ** 0.72 + 0.12; sway = 0.8 * np.sin(u * 4 + i * 1.7 + seed)
            return np.maximum(np.hypot(x - x0 - sway * u, (y - y0) * 1.1) - wide, np.maximum(z0 - z, z - z0 - h)) * 0.8
        v.add(f, FLAME, lambda x, y, z, n, x0=x0, z0=z0, h=h, r=r: 1.7 - 2.6 * ((z - z0) / h) - 1.1 * (np.abs(x - x0) > r * 0.5))


def glows(s, *ramps):
    s.lit = np.zeros(s.on.shape, bool)
    for r_, least in ramps:
        for c in np.asarray(r_, int)[least:]: s.lit |= s.on & (np.abs(np.asarray(s.rgb, int) - c).sum(-1) < 3)
    return s


FIELD = ramp("#2c2832", "#48424c", "#6a636a", "#8e868a", "#b0a8a6", "#d0c9c2", "#f0ebe0")


def hearth():
    """1. Low and broad, of stones out of the cave; an old oak beam over the fire, and on it what one leaves on such a beam."""
    v = Thing()
    arch = lambda x, z: np.where(z < 6.4, np.abs(x) - 7.4, np.hypot(x * 0.96, z - 6.4) - 7.1)
    warm = lambda x, z: 1.1 * np.exp(-np.maximum(arch(x, z), 0) / 2.4)
    body = lambda x, y, z: np.maximum(box(x, y, z, -14.8, 14.8, -9.0, -1.0, 0.0, 16.6, 1.6), -np.maximum(np.maximum(arch(x, z), -y - 6.6), 1.6 - z))
    v.add(body, FIELD, lambda x, y, z, n: np.where(n[..., 2] > 0.6, stones(x, y + 60, 7.4, 5.2, 3), stones(x, z, 7.4, 5.2, 1)) * 0.9 + warm(x, z) * (n[..., 2] < 0.5) - 0.3)
    v.add(lambda x, y, z: box(x, y, z, -8.6, 8.6, -7.6, -6.2, 1.0, 15.0), LAIR, lambda x, y, z, n: 2.2 - z * 0.30 - np.abs(x) * 0.10)
    v.add(lambda x, y, z: box(x, y, z, -15.6, 15.6, -9.0, 1.8, 0.0, 1.6, 0.8), FIELD, lambda x, y, z, n: stones(x, y + 61, 7.8, 5.4, 5) * 0.7 + 0.5)
    v.add(lambda x, y, z: box(x, y, z, -15.8, 15.8, -9.4, 0.2, 16.4, 19.0, 0.9), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.5, -0.2 - 1.0 * (np.abs(np.mod(y + 40.9, 4.8) - 2.4) > 2.0) + 0.4 * (np.sin(x * 0.7 + np.floor((y + 40.9) / 4.8) * 2.0) > 0.86), 0.2 - 0.9 * (np.abs(np.abs(x) - 11.4) < 0.5) + 0.5 * (z > 18.0)))
    log(v, (-5.4, -3.4, 2.8), (5.0, -4.4, 2.7), 1.5, seed=3); log(v, (-3.8, -2.0, 3.0), (4.4, -2.4, 3.3), 1.35, seed=8)
    tongues(v, ((-3.5, -3.4, 3.2, 2.2, 7.4), (0.3, -3.0, 3.2, 2.9, 10.0), (4.0, -3.6, 3.2, 2.0, 6.6)))
    # On the beam: a jar of dust that still glows, a small toadstool in a pot, a candle.
    v.add(lambda x, y, z: np.maximum(np.hypot(x + 10.4, y + 4.4) - 2.2, np.abs(z - 21.4) - 2.4), GLOWCAP, lambda x, y, z, n: 1.0 + 1.0 * (np.abs(x + 11.1) < 0.8)); v.add(lambda x, y, z: np.maximum(np.hypot(x + 10.4, y + 4.4) - 1.8, np.abs(z - 24.3) - 0.7), TIMBER, lambda x, y, z, n: 0.9)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 10.4, y + 4.6) - 1.35, np.abs(z - 21.2) - 2.2), WAX, lambda x, y, z, n: 0.5)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 10.4, y + 4.6) - 0.8, np.abs(z - 25.0) - 1.6), FLAME, lambda x, y, z, n: 0.8)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 1.4, y + 4.8) - 2.3, np.abs(z - 20.2) - 1.4), CREAM, lambda x, y, z, n: 0.1); v.add(lambda x, y, z: np.maximum(np.sqrt((x - 1.4) ** 2 + (y + 4.8) ** 2 + ((z - 21.8) * 1.15) ** 2) - 3.1, 21.4 - z), CAP, lambda x, y, z, n: np.where(np.hypot(x - 0.4, y + 4.0) < 0.9, 2.8, np.where(np.hypot(x - 3.2, y + 5.6) < 0.7, 2.4, 0.2)))
    return glows(v.picture(w=36, back=14, front=4, high=28), (FLAME, 1), (LAIR, 4), (GLOWCAP, 5))


def potbelly():
    """2. Iron, squat and round as a pot, on short feet, its door open; a stub of pipe, and one ring on its top."""
    v = Thing(); Y = -7.0
    shape = lambda z: np.interp(z, [1.6, 2.4, 6.0, 9.4, 12.0, 13.0], [5.6, 6.6, 8.0, 7.8, 6.6, 6.2])
    round_ = lambda x, y, r: (np.hypot(x, (y - Y) / 0.88) - r)
    door = lambda x, z: np.where(z < 7.4, np.abs(x) - 4.3, np.hypot(x, z - 7.4) - 4.3)
    v.add(lambda x, y, z: np.maximum(np.maximum(round_(x, y, shape(z)), np.maximum(1.6 - z, z - 13.0)), -np.maximum(np.maximum(door(x, z), 3.4 - z), -y - 3.2)) * 0.85, IRON, lambda x, y, z, n: 0.4 + 0.9 * ((door(x, z) > 0) & (door(x, z) < 1.3) & (y > Y) & (z > 2.4) & (z < 13)))
    v.add(lambda x, y, z: box(x, y, z, -5.0, 5.0, -5.0, -3.8, 2.4, 12.2), LAIR, lambda x, y, z, n: 3.0 - (z - 3) * 0.34)
    tongues(v, ((-2.0, -2.8, 3.4, 1.6, 5.0), (1.2, -2.4, 3.4, 2.0, 7.0))); log(v, (-3.4, -1.9, 3.6), (3.2, -1.6, 3.5), 1.0, seed=4)
    v.add(lambda x, y, z: np.maximum(round_(x, y, 7.2), np.abs(z - 13.8) - 0.9), IRON, lambda x, y, z, n: 0.6 - 1.2 * (np.abs(np.hypot(x, (y - Y) / 0.88) - 4.4) < 0.55) * (n[..., 2] > 0.6))
    for (a, b) in ((-5.4, -3.2), (5.4, -3.2), (0, -12)): v.add(lambda x, y, z, a=a, b=b: rod(x, y, z, (a * 0.9, b, 2.6), (a * 1.15, b + 0.8, 0.5), 1.2), IRON, lambda x, y, z, n: 0.0)
    v.add(lambda x, y, z: rod(x, y, z, (0.0, -11.2, 14.4), (0.0, -12.4, 18.2), 2.2), IRON, lambda x, y, z, n: 0.3 + 1.0 * (np.abs(z - 16.4) < 0.6))
    v.add(lambda x, y, z: ball(x, y, z, (5.4, -1.0, 7.6), 0.8), GOLD, lambda x, y, z, n: 0.8)
    return glows(v.picture(w=24, back=16, front=3, high=22), (FLAME, 1), (LAIR, 4))


def toadstool():
    """3. An oven of clay in the shape of what he wears on his head: a glazed cap with pale spots, on a pale foot with the fire in it."""
    v = Thing(); Y = -6.6
    round_ = lambda x, y, r: np.hypot(x, (y - Y) / 0.9) - r
    mouth = lambda x, z: np.where(z < 6.2, np.abs(x) - 4.4, np.hypot(x, z - 6.2) - 4.4)
    foot = lambda z: np.interp(z, [0.0, 1.6, 6.0, 12.0, 14.0], [8.2, 7.6, 6.9, 6.3, 6.6])
    v.add(lambda x, y, z: np.maximum(np.maximum(round_(x, y, foot(z)), np.maximum(-z, z - 14.0)), -np.maximum(np.maximum(mouth(x, z), 1.4 - z), -y - 4.2)) * 0.85, CREAM, lambda x, y, z, n: 0.2 - 1.0 * ((mouth(x, z) > 0) & (mouth(x, z) < 1.1) & (y > Y)) - 1.0 * (z > 11.6))
    v.add(lambda x, y, z: box(x, y, z, -5.0, 5.0, -6.0, -4.6, 0.6, 11.4), LAIR, lambda x, y, z, n: 2.9 - (z - 1) * 0.34)
    tongues(v, ((-2.0, -2.8, 1.8, 1.7, 5.6), (1.3, -2.4, 1.8, 2.1, 7.8)))
    log(v, (-3.6, -1.9, 1.9), (3.4, -1.5, 1.8), 1.1, ends=True, seed=5)
    # The cap: broad and flat, its edge turned under; its spots lie in the glaze and stand up no higher than it.
    H = 7.2; Z = 13.2; cap = lambda x, y, z: (np.sqrt((x / 9.4) ** 2 + ((y - Y) / 8.2) ** 2 + ((z - Z) / H) ** 2) - 1) * 7.2
    spots = ((-3.4, 1.2, 1.9), (3.4, 2.8, 1.7), (1.4, -3.4, 1.8), (6.9, -1.6, 1.4), (-6.9, -2.4, 1.3), (-1.0, 5.6, 1.5), (-6.2, 4.0, 1.1), (6.4, 4.6, 0.9))
    def glaze(x, y, z, n):
        t = 0.15 - 0.9 * (z < Z + 0.7); on = np.zeros(x.shape, bool)
        for (a, b, r) in spots: on |= np.hypot(x - a, (y - Y - b) * 1.0) < r
        return np.where(on, 6.0, t), np.where(on, 0, -1)
    v.more = [CREAM]
    v.add(lambda x, y, z: np.maximum(cap(x, y, z), Z - 0.8 - z), CAP, lambda x, y, z, n: (np.where(glaze(x, y, z, n)[1] == 0, 0.9, glaze(x, y, z, n)[0]), glaze(x, y, z, n)[1]))
    return glows(v.picture(w=24, back=16, front=3, high=24), (FLAME, 1), (LAIR, 4))


def clay():
    """4. The same oven without the hat: a dome of clay smoothed by hand, stones round its foot, a row of pale dots pressed into it."""
    v = Thing(); Y = -7.0
    mouth = lambda x, z: np.where(z < 5.2, np.abs(x) - 4.5, np.hypot(x, z - 5.2) - 4.5)
    dome = lambda x, y, z: (np.sqrt((x / 9.0) ** 2 + ((y - Y) / 7.2) ** 2 + ((z - 1.0) / 14.0) ** 2) - 1) * 7.8
    around = lambda x, y: np.arctan2(y - Y, x)
    v.more = [CREAM]
    def hands(x, y, z, n):
        dots = (np.abs(z - 11.4) < 0.8) & (np.mod(around(x, y) * 5.4 + 0.5, 1.9) < 1.0); t = 0.9 + 0.9 * (field(x + 60, z * 1.4 + y + 60, 5.0, 4) - 0.5) - 1.0 * ((mouth(x, z) > 0) & (mouth(x, z) < 1.2) & (y > Y))
        return np.where(dots, 0.8, t), np.where(dots, 0, -1)
    v.add(lambda x, y, z: np.maximum(np.maximum(dome(x, y, z), -z), -np.maximum(np.maximum(mouth(x, z), 1.4 - z), -y - 4.0)) * 0.9, CLAY, hands)
    v.add(lambda x, y, z: box(x, y, z, -5.0, 5.0, -5.8, -4.4, 0.6, 10.4), LAIR, lambda x, y, z, n: 2.9 - (z - 1) * 0.36)
    tongues(v, ((-2.0, -2.6, 1.7, 1.7, 5.4), (1.3, -2.2, 1.7, 2.1, 7.4))); log(v, (-3.6, -1.7, 1.8), (3.4, -1.3, 1.7), 1.1, ends=True, seed=5)
    for i, (a, r) in enumerate(((-8.4, 1.9), (-6.0, 1.4), (6.2, 1.5), (8.6, 1.8))): v.add(lambda x, y, z, a=a, r=r: ball(x, y, z, (a, -2.2 + 0.16 * (8.4 - abs(a)), 0.9), r), FIELD, lambda x, y, z, n, i=i: 0.6 - 0.5 * (i % 2))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.hypot(x, y - Y + 2.0) - 2.4, np.abs(z - 14.8) - 1.7), -np.maximum(np.hypot(x, y - Y + 2.0) - 1.3, 15.0 - z)), CLAY, lambda x, y, z, n: 1.1 * (z > 15.8))
    return glows(v.picture(w=24, back=16, front=3, high=22), (FLAME, 1), (LAIR, 4))


ALL = [hearth, potbelly, toadstool, clay]

if __name__ == "__main__":
    from PIL import Image
    which = [int(a) for a in sys.argv[2:]] or [1, 2, 3, 4]; k = 8; row = [ALL[n - 1]() for n in which]; w = sum(s.on.shape[1] + 6 for s in row); h = max(s.on.shape[0] for s in row) + 4; o = np.zeros((h, w, 3)); o[:] = (120, 84, 52); x0 = 3
    for s in row:
        for y, x in zip(*np.nonzero(s.on)): o[h - 2 - s.on.shape[0] + y, x0 + x] = s.rgb[y, x]
        x0 += s.on.shape[1] + 6
        ys = np.nonzero(s.on)[0]; xs = np.nonzero(s.on)[1]; print(xs.max() - xs.min() + 1, "by", ys.max() - ys.min() + 1)
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
