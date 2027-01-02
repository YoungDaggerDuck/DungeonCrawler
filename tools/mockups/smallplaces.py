#!/usr/bin/env python3
"""
What stands in the small places (step 7 of the plan; milestone 29): each is one thing to walk up to, drawn as the chests and the beds are, as exact shapes looked at from where the game looks (solid.py), a flat tone to a side, light from the upper left.

    python3 -W ignore tools/mockups/smallplaces.py out.png [names]
    python3 -W ignore tools/mockups/smallplaces.py export folder          (each as name.originX.originY.png, for trying it in the game)
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import BARK, CUT, GOLD, LINEN, RED, STRAW, TAN, Thing, ball, box, log, melt, pad, planks, post, rod  # noqa: E402
from block import field, ramp, specks  # noqa: E402
from chests import BRASS, IRON, OAK, WALNUT  # noqa: E402

GLOWCAP = ramp("#0a2a3a", "#0f4a5c", "#167484", "#2aa6ac", "#58d4cc", "#a0f4e2", "#e8fff6")
GILL = ramp("#0c3a48", "#17606c", "#2c949c", "#56c8c4", "#92f0e0", "#c8fff0", "#ffffff")
STALK = ramp("#2a3a4c", "#466070", "#6c8c96", "#9ab8ba", "#c8dcd4", "#ecf6ea", "#ffffff")
TIMBER = ramp("#1d1216", "#38241f", "#573a2a", "#7b5538", "#a07648", "#c69c66", "#ecd2a0")
COPPER = ramp("#30140f", "#5c2616", "#94401e", "#cc662e", "#f09450", "#ffc78c", "#fff0d4")
STONE = ramp("#1e1c26", "#34313e", "#4f4b59", "#6f6a76", "#948e96", "#bcb5b6", "#e6e0da")


def great_glowcap():
    """A glowcap as tall as two people, its cap near three tiles broad, with pale spots; light falls from its gills down its stalk, and two small ones stand at its foot."""
    v = Thing()
    def cap(x, y, z):
        edge = 23.4 + 1.0 * np.cos(np.arctan2(y, x) * 5 + 0.6); return np.maximum(pad(x, y, z, (0, 0, 23.4), (22.5, 15.5, 10.6), 2.15), edge - z)
    spots = [(-8.5, -5.4, 4.2), (4.5, -8.0, 3.2), (10.5, 0.6, 3.6), (-2.0, 3.2, 3.0), (-15.0, 2.2, 2.7), (5.6, 8.0, 2.5), (17.0, -4.4, 2.2), (-9.5, 9.6, 2.2)]
    def freckled(x, y, z, n):
        d = np.min([np.hypot(x - a, (y - b) * 1.25) - r for a, b, r in spots], 0); top = n[..., 2] > 0.15; return np.where((d < 0) & top, 1.6, np.where((d < 0.9) & top, -0.6, 0.0)) - 0.35 - 0.5 * (z < 25.0)
    v.add(cap, GLOWCAP, freckled)
    v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0, 0, 22.2), (19.6, 12.8, 3.0), 2.2), 21.0 - z), GILL, lambda x, y, z, n: 2.4)
    stem = lambda x, y, z: np.hypot(x - 1.4 * np.sin(z * 0.14), y) - (4.6 + 3.0 * np.exp(-z / 3.4) + 1.2 * np.clip((z - 15) / 7, 0, 1))
    v.add(lambda x, y, z: np.maximum(stem(x, y, z) * 0.9, z - 22), STALK, lambda x, y, z, n: np.where(np.mod(x + 40 + 0.5 * np.sin(z * 0.4), 2.9) < 0.7, -0.8, 0) + 0.13 * (z - 6))
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 1.2, y) - 5.2 - 0.42 * np.clip(14.5 - z, 0, 9)) - 0.7, np.abs(z - 12.6) - 2.0), STALK, lambda x, y, z, n: 0.9)
    for (a, b, r, up) in ((-13.5, 1.5, 5.4, 8.0), (12.5, 3.0, 4.4, 6.0)):
        v.add(lambda x, y, z, a=a, b=b, r=r, up=up: np.maximum(pad(x, y, z, (a, b, up), (r, r * 0.72, r * 0.62), 2.2), up - 0.6 - z), GLOWCAP, lambda x, y, z, n, a=a, b=b: np.where(np.hypot(x - a + 1.4, y - b + 0.6) < 1.3, 1.5, 0.1)); v.add(lambda x, y, z, a=a, b=b, up=up: rod(x, y, z, (a, b, 0), (a, b, up - 0.5), 1.4), STALK, lambda x, y, z, n: 0.9)
    return v.picture(w=52, back=17, front=6, high=36)


def rails(way="across"):
    """A length of rail, a tile of it, flat on the ground: sleepers of old wood and two rails; `across`, `down`, or round a corner from the west to the south."""
    v = Thing(); 
    if way == "bend":
        r = lambda x, y: np.hypot(x + 8, y - 0)                                                                         # round the tile's south-west corner
        for a in np.radians((-78, -45, -12)): c, s = np.cos(a), np.sin(a); v.add(lambda x, y, z, c=c, s=s: box((x + 8) * c + y * s, -(x + 8) * s + y * c, z, 2.4, 13.6, -1.3, 1.3, 0, 0.9, 0.3), TIMBER, lambda x, y, z, n: -0.9)
        for k in (4.6, 11.4): v.add(lambda x, y, z, k=k: np.maximum(np.abs(r(x, y) - k) - 0.75, np.maximum(np.abs(z - 1.2) - 0.9, np.maximum(-8 - x, y))), IRON, lambda x, y, z, n: -0.7)
    else:
        turn = way == "down"
        for k in (-13.3, -8.0, -2.7): v.add(lambda x, y, z, k=k: (box(x, y, z, k + 4.7, k + 7.3 - 0.0 + 0.0, -14.0, -2.4, 0, 0.9, 0.3) if not turn else box(x, y, z, -5.8, 5.8, k - 1.3, k + 1.3, 0, 0.9, 0.3)), TIMBER, lambda x, y, z, n: -0.9 - 0.4 * (np.mod(np.round(x + y), 5) == 0))
        for k in (-3.4, 3.4): v.add(lambda x, y, z, k=k: (box(x, y, z, -8.2, 8.2, k - 8.8, k - 7.3, 0.4, 2.0, 0.3) if not turn else box(x, y, z, k - 0.75, k + 0.75, -16.2, 0.2, 0.4, 2.0, 0.3)), IRON, lambda x, y, z, n: -0.7)
    return v.picture(w=16, back=16, front=0, high=2)


def cart(load=COPPER):
    """A mine cart, its sides of boards bound with iron, heaped with ore."""
    v = Thing(); a, b0, b1 = 10.6, -13.6, -1.6
    slope = lambda z: 0.16 * (z - 4)
    def tub(x, y, z): return np.maximum(np.maximum(np.abs(x) - a - slope(z), np.abs(y - (b0 + b1) / 2) - (b1 - b0) / 2 - slope(z)) * 0.95, np.maximum(4.0 - z, z - 14.2))
    v.add(tub, TIMBER, lambda x, y, z, n: np.where(np.mod(z - 4.0, 3.4) < 0.75, -1.4, np.where(n[..., 2] > 0.8, -2.0, -0.1)))
    for x0 in (-7.4, 7.4): v.add(lambda x, y, z, x0=x0: np.maximum(np.maximum(np.abs(x - x0) - 1.0, tub(x, y, z) - 0.5), 13.6 - 10.4 - z), IRON, lambda x, y, z, n: np.where(n[..., 2] > 0.8, -2.0, 0.3))
    v.add(lambda x, y, z: np.maximum(np.maximum(tub(x, y, z) - 0.7, np.abs(z - 13.4) - 1.0), -(np.maximum(np.abs(x) - a, np.abs(y - (b0 + b1) / 2) - (b1 - b0) / 2) - 0.7)), IRON, lambda x, y, z, n: -0.9)
    for (x0, y0, z0, r, s) in ((-6.4, -9.4, 14.4, 4.6, 1), (0.4, -10.4, 15.6, 5.0, 2), (7.0, -9.2, 14.2, 4.4, 3), (-2.6, -5.4, 15.0, 4.6, 4), (4.4, -5.0, 14.4, 4.2, 5), (-8.2, -5.0, 13.6, 3.4, 6), (8.4, -4.4, 13.4, 3.0, 7)):
        rng = np.random.default_rng(s); faces = rng.normal(size=(11, 3)); faces /= np.linalg.norm(faces, axis=1)[:, None]
        v.add(lambda x, y, z, x0=x0, y0=y0, z0=z0, r=r, faces=faces: np.max([(x - x0) * f[0] + (y - y0) * f[1] + (z - z0) * f[2] - r * 0.86 for f in faces] + [np.sqrt((x - x0) ** 2 + (y - y0) ** 2 + (z - z0) ** 2) - r], 0), load if s % 3 else STONE, lambda x, y, z, n: 0.1 if load is not CHAR else -0.9)
    for x0 in (-6.6, 6.6): v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(x - x0, z - 3.2) - 3.2, np.abs(y - b1 - 0.4) - 1.0), IRON, lambda x, y, z, n, x0=x0: np.where(np.hypot(x - x0, z - 3.2) < 1.2, 1.4, np.where(np.hypot(x - x0, z - 3.2) > 2.3, 0.4, -0.6)))
    return v.picture(w=30, back=18, front=3, high=22)


def frame(wide=40, high=25):
    """Two props and a beam across them that hold a roof up, a lamp hung from it. One walks through under it."""
    v = Thing(); a = wide / 2 - 3
    for e in (-1, 1): log(v, (e * a, -3.0, 0.4), (e * (a - 0.6), -3.0, high - 3.4), 2.7, ends=False, seed=3 + e); v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (a - 1), -3.0, high - 12), (e * (a - 8), -3.0, high - 3.5), 1.5), TIMBER, lambda x, y, z, n: -0.2)
    log(v, (-a - 4.4, -3.0, high - 1.4), (a + 4.4, -3.0, high - 1.0), 3.0, seed=7)
    return v.picture(w=wide + 14, back=8, front=3, high=high + 4)


def crate(k=0):
    """A crate of boards, a tile broad."""
    v = Thing(); a = 6.8
    v.add(lambda x, y, z: box(x, y, z, -a, a, -13.0, -1.2, 0, 10.6, 0.5), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.7, np.where(np.mod(y + 0.4, 3.0) < 0.6, -1.7, -0.6), np.where(np.mod(z, 3.3) < 0.6, -1.3, -0.3)))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x, y, z, *sorted((e * (a - 1.9), e * (a + 0.4))), -13.4, -0.8, 0, 11.0, 0.4), TIMBER, lambda x, y, z, n: 0.1)
    v.add(lambda x, y, z: box(x, y, z, -a - 0.4, a + 0.4, -1.8, -0.6, 8.9, 11.0, 0.3), TIMBER, lambda x, y, z, n: 0.1); v.add(lambda x, y, z: box(x, y, z, -a - 0.4, a + 0.4, -1.8, -0.6, 0, 2.0, 0.3), TIMBER, lambda x, y, z, n: 0.2)
    if k: v.add(lambda x, y, z: np.maximum(np.abs((x * 0.62 + (z - 5.5)) * 0.85) - 1.0, np.maximum(np.abs(y + 1.2) - 0.5, np.maximum(np.abs(x) - a + 1.4, np.abs(z - 5.5) - 3.6))), TIMBER, lambda x, y, z, n: 0.6)
    return v.picture(w=18, back=15, front=2, high=13)


def stone(x, y, z, c, r, seed, faces=13, flat=0.86):
    """A stone broken along planes, so broad, so deep and so high."""
    rng = np.random.default_rng(seed); f = rng.normal(size=(faces, 3)); f /= np.linalg.norm(f, axis=1)[:, None]; k = min(r); p = [(v - m) / w for v, m, w in zip((x, y, z), c, r)]
    return np.maximum(np.max([p[0] * a + p[1] * b + p[2] * d - flat for a, b, d in f], 0), np.sqrt(p[0] ** 2 + p[1] ** 2 + p[2] ** 2) - 1) * k


MOSS_ = ramp("#12281f", "#1d412a", "#2f5f33", "#4a813d", "#70a54a", "#a2c95e", "#d8ee92")
SLATE_ = ramp("#1b1d2a", "#2c3040", "#434958", "#5f6672", "#80878e", "#a8adac", "#d8d9d0")
EGG = ramp("#4a5a4c", "#6e8066", "#94a683", "#bccba2", "#dfe6c2", "#f6f6de", "#ffffff")
CLAY = ramp("#2c1814", "#4e2a20", "#77422e", "#a2613f", "#c98558", "#e8b17e", "#fbdcb0")
EMBER = ramp("#5a1408", "#9c2a0c", "#dc4c14", "#fb8024", "#ffb440", "#ffe07a", "#fffbd8")
FLAME = ramp("#c8420e", "#ee7a1c", "#ffae38", "#ffd866", "#fff2a8", "#fffde2", "#ffffff")
LAIR = ramp("#1c1016", "#38190f", "#6a2c12", "#a84c18", "#e07c28", "#fdb44c", "#ffe8a0")
CHAR = ramp("#141218", "#221e26", "#332e38", "#49434e", "#666070", "#8c8794", "#c0bcc4")
SHELL = ramp("#1e1a20", "#352c2e", "#52433e", "#755f50", "#9a8066", "#c2a684", "#ead6b2")
POPPY = ramp("#4a0c18", "#821424", "#c4262c", "#ee4c34", "#ff7c44", "#ffb46c", "#ffe6b4")
STEM = ramp("#1a2a22", "#28402c", "#3e5e36", "#5a8044", "#7ea456", "#a8c874", "#d6e8a4")
WAX = ramp("#6a5a5c", "#94827c", "#bcaa98", "#dccdb2", "#f2e8cc", "#fdf8e4", "#ffffff")
FISH = ramp("#2a3848", "#3f5666", "#5e7c86", "#86a4a6", "#b2cac2", "#dcead8", "#ffffff")


def nest():
    """A nest of twigs and dry moss as broad as two tiles, three eggs in it."""
    v = Thing(); rng = np.random.default_rng(5)
    v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0, -9, 1.5), (18, 11.5, 6.4), 2.3), -pad(x, y, z, (0, -10, 9.6), (12.5, 7.6, 6.2), 2.2)) - 0.5 * (field(x + 40, y + 40 - z, 2.2, 7) - 0.5), STRAW, lambda x, y, z, n: -1.7 + 1.2 * (specks(np.round(x * 0.5 + 60).astype(int), np.round(y - z + 80).astype(int), 7) > 0.62))
    for k in range(26):
        a = rng.uniform(0, 2 * np.pi); r = rng.uniform(0.80, 1.0); c, s_ = np.cos(a), np.sin(a); t = a + np.pi / 2 + rng.uniform(-0.5, 0.5); l = rng.uniform(4, 7); m = (18 * r * c, -9 + 11 * r * s_, 5.0 + rng.uniform(-1.6, 1.8)); d = (np.cos(t) * l, np.sin(t) * l * 0.7, rng.uniform(-1.4, 2.0))
        v.add(lambda x, y, z, m=m, d=d: rod(x, y, z, tuple(np.subtract(m, d)), tuple(np.add(m, d)), 0.75), (BARK, STRAW, TIMBER)[k % 3], lambda x, y, z, n: 0.1)
    for (a, b, t) in ((-5.4, -9.6, 0.1), (5.6, -10.2, 0.0), (0.2, -6.2, 0.4)):
        v.add(lambda x, y, z, a=a, b=b: pad(x, y, z, (a, b, 7.2), (4.6, 4.0, 5.6), 2.0), EGG, lambda x, y, z, n, a=a: np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 3) > 0.84, -1.5, 0.0) - 0.2)
    return v.picture(w=46, back=24, front=5, high=16)


def great_shell():
    """The empty shell of a back as large as a hut, grown over: moss on its plates, glowcaps on the moss, and a way in where its head was."""
    v = Thing(); dome = lambda x, y, z: pad(x, y, z, (0, -16, 3), (28, 17, 25), 2.25)
    def plates(x, y, z, n):
        a, b = x / 9.6, (y - z * 0.55 + 40) / 8.2; j = np.floor(b); i = np.floor(a + 0.5 * np.mod(j, 2)); u, w = np.mod(a + 0.5 * np.mod(j, 2), 1) - 0.5, np.mod(b, 1) - 0.5; edge = np.maximum(np.abs(u) * 9.6 - 3.9, np.abs(w) * 8.2 - 3.1)
        moss = (field(x + 40, y - z + 60, 6.0, 9) + 0.030 * (z - 12)) > 0.62; return np.where(moss, np.where(edge > 0, -0.8, 0.0) + 0.7 * (specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 7) > 0.86), np.where(edge > 0, -1.5, np.where(edge < -2.4, 0.4, 0.0))), np.where(moss, 0, -1)
    v.more = [MOSS_]; mouth = lambda x, y, z: np.maximum(np.hypot(x * 1.0, np.maximum(z - 5.0, 0) * 1.1) - 7.4, -(y + 12))
    v.add(lambda x, y, z: np.maximum(dome(x, y, z), -mouth(x, y, z) * 0.9), SHELL, plates)
    v.add(lambda x, y, z: np.maximum(np.maximum(dome(x, y, z) - 1.0, np.abs(np.hypot(x, np.maximum(z - 5.0, 0) * 1.1) - 8.6) - 1.5), -(y + 7)), SHELL, lambda x, y, z, n: 1.0)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 7.8, np.abs(y + 6.4) - 7.0), z - 0.7), LAIR, lambda x, y, z, n: 0.3 + 3.2 * np.exp(-((x / 5.0) ** 2 + ((y + 6.5) / 5.0) ** 2)))
    for (a, b, r) in ((-12, -15, 4.0), (-6.5, -20, 3.0), (13, -18, 3.4), (18.5, -12, 2.6)):
        top = 3 + 25 * np.sqrt(max(0, 1 - (a / 28) ** 2 - ((b + 16) / 17) ** 2)); v.add(lambda x, y, z, a=a, b=b, r=r, top=top: rod(x, y, z, (a, b, top - 1), (a, b, top + r * 1.1), r * 0.32), STALK, lambda x, y, z, n: 0.8); v.add(lambda x, y, z, a=a, b=b, r=r, top=top: np.maximum(pad(x, y, z, (a, b, top + r * 1.1), (r, r * 0.8, r * 0.75), 2.2), top + r * 0.9 - z), GLOWCAP, lambda x, y, z, n: 0.8)
    return v.picture(w=62, back=36, front=4, high=36)


def poppy(k=0):
    """A flower that grows where the ground is hot: thin dark stems, petals like flames, a light in the middle."""
    v = Thing(); heads = (((-2.6, -3.0, 13.4, 3.6), (4.0, -1.6, 9.0, 3.0)), ((1.2, -3.0, 14.6, 3.8), (-4.4, -1.4, 8.6, 2.8), (5.2, -2.0, 7.0, 2.2)), ((0.0, -2.4, 11.6, 4.0),))[k % 3]
    for (a, b, up, r) in heads:
        v.add(lambda x, y, z, a=a, b=b, up=up: rod(x, y, z, (a * 0.3, -1.6, 0), (a, b, up - 1), 0.62), STEM, lambda x, y, z, n: 0.4)
        def petals(x, y, z, a=a, b=b, up=up, r=r): t = np.arctan2(y - b, x - a); far = np.hypot(x - a, (y - b) * 1.15); w = r * (0.80 + 0.24 * np.cos(4 * t + k)); return np.maximum(far - w, np.abs(z - up - 0.34 * far * far / r) - 0.75) * 0.8
        v.add(petals, POPPY, lambda x, y, z, n, a=a, b=b, r=r: 0.9 - 0.7 * (np.hypot(x - a, y - b) > r * 0.62)); v.add(lambda x, y, z, a=a, b=b, up=up: ball(x, y, z, (a, b, up + 0.7), 1.25), FLAME, lambda x, y, z, n: 2.4)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(rod(x, y, z, (0, -1.4, 0.4), (e * 4.4, -0.8, 2.6), 0.9), np.abs(y + 1.2) - 1.0), STEM, lambda x, y, z, n: 0.0)
    return v.picture(w=18, back=8, front=3, high=22)


def kiln():
    """A charcoal burner's mound: earth heaped over wood that smoulders for days, a door of stones with the fire behind it, and a hole at its top."""
    v = Thing(); mound = lambda x, y, z: pad(x, y, z, (0, -13, 0), (20, 14, 22), 2.05) - 0.9 * (field(x + 30, y - z + 50, 4.5, 3) - 0.5)
    crack = lambda x, y, z: np.abs(field(x + 30, y - z + 50, 7.0, 11) - 0.5) < 0.016
    door = lambda x, y, z: np.maximum(np.hypot(x, np.maximum(z - 4.0, 0)) - 5.2, -(y + 9))
    v.add(lambda x, y, z: np.maximum(np.maximum(mound(x, y, z), z - 19.4), -door(x, y, z) * 0.9), CLAY, lambda x, y, z, n: (np.where(crack(x, y, z) & (z > 3), 3.6, -0.6 - 0.5 * (field(x + 60, y - z + 30, 2.6, 5) > 0.62)), np.where(crack(x, y, z) & (z > 3), 0, -1))); v.more = [EMBER]
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, (y + 13) * 1.2) - 5.2) - 1.3, np.abs(z - 19.4) - 1.4), STONE, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 13) * 1.2) - 4.6, np.abs(z - 19.2) - 0.8), EMBER, lambda x, y, z, n: -0.6)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - 5.6, np.abs(y + 4.8) - 5.0), z - 0.8), EMBER, lambda x, y, z, n: 0.6 + 2.6 * np.exp(-((x / 4.0) ** 2 + ((y + 5.0) / 3.6) ** 2)))
    for a in np.radians((-14, 14, 42, 70, 98, 126, 154, 182, 194)): r = 6.4; v.add(lambda x, y, z, a=a, r=r: box(x, y, z, r * np.cos(a) - 2.0, r * np.cos(a) + 2.0, -2.0, 1.2, 4.0 + r * np.sin(a) - 1.9, 4.0 + r * np.sin(a) + 1.9, 0.9), STONE, lambda x, y, z, n: 0.2)
    return v.picture(w=46, back=28, front=5, high=24)


def billet(v, a, up, seed):
    """A length of split wood that lies toward us: bark, and a pale end with a ring in it."""
    r = 2.8; v.add(lambda x, y, z: np.maximum(np.hypot(x - a, z - up) - r, np.abs(y + 7.2) - 6.0), BARK, lambda x, y, z, n: np.where(np.mod(x + 60 + 0.4 * np.sin(y * 0.5 + seed), 2.3) < 0.6, -1.1, 0.0) - 0.2)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - a, z - up) - r + 0.35, np.abs(y + 1.1) - 0.5), CUT, lambda x, y, z, n: np.where(np.hypot(x - a, z - up) > r - 0.95, -2.6, np.where(np.abs(np.hypot(x - a, z - up) - 0.9) < 0.35, -0.6, 0.5)))


def woodpile():
    """Split logs piled crosswise, their cut ends toward us."""
    v = Thing()
    for j, n in enumerate((5, 4, 3)):
        for i in range(n): a = (i - (n - 1) / 2) * 5.6 + 0.3 * ((i * 7 + j) % 3 - 1); billet(v, a, 2.8 + 4.7 * j, i + 5 * j)
    return v.picture(w=34, back=16, front=3, high=18)


def skep():
    """A hive of straw in coils, on a stand of three legs."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 6) * 1.1) - 8.4, np.abs(z - 5.4) - 1.0), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 0.2, -0.3))
    for (a, b) in ((-6, -8), (6, -8), (0, 0)): v.add(lambda x, y, z, a=a, b=b: rod(x, y, z, (a, b, 0), (a * 0.8, b, 5), 1.1), TIMBER, lambda x, y, z, n: -0.4)
    coil = lambda z: np.abs(np.mod(z, 2.5) - 1.25)
    v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0, -6, 6.0), (7.8, 6.9, 12.6), 2.3) - 0.35 * np.cos(np.mod(z, 2.5) / 2.5 * 2 * np.pi), 6.2 - z), STRAW, lambda x, y, z, n: np.where(coil(z) > 0.9, -1.3, -0.1)); v.add(lambda x, y, z: np.maximum(np.hypot(x, z - 8.6) - 1.7, np.abs(y - 0.6) - 1.4), BARK, lambda x, y, z, n: -2.4)
    return v.picture(w=22, back=15, front=4, high=21)


def menhir(k=0):
    """A standing stone, taller than anybody, moss about its foot, a sign cut into it that has not quite gone out."""
    w, d, up, lean = ((7.2, 4.6, 30, 0.05), (6.2, 4.4, 24, -0.09), (8.4, 5.0, 26, 0.02), (5.6, 4.2, 33, -0.03), (7.6, 4.8, 19, 0.10))[k % 5]; v = Thing(); rng = np.random.default_rng(k + 3); cuts = [(rng.uniform(-0.5, 0.5), rng.uniform(-0.3, 0.6), 1.0, rng.uniform(0.80, 0.95)) for _ in range(5)]
    def f(x, y, z):
        X = x - lean * z; t = np.clip(z / up, 0, 1); b = box(X, y, z, -w * (1.06 - 0.24 * t), w * (1.06 - 0.24 * t), -2 * d - 0.5, -0.8, -3, up, 1.2)
        for a, c, e, m in cuts: l = np.sqrt(a * a + c * c + e * e); b = np.maximum(b, (X * a + (y + d) * c + (z - up * m) * e) / l)
        return np.maximum(b, np.maximum((X * 0.7 + (y + d) * 0.7) - w * 0.92, (-X * 0.7 + (y + d) * 0.7) - w * 0.92))
    signs = (("..#..", ".#.#.", "#...#", ".#.#.", "..#.."), ("#.#", "#.#", ".#.", ".#.", "###"), (".###.", "#...#", "#.#.#", "#....", ".###."), ("#..", "##.", "#.#", "#..", "#.."), ("#...#", ".#.#.", "..#..", "..#..", "..#.."))[k % 5]
    moss = lambda x, y, z: (field(x + 20 * k + 40, y - z + 60, 4.0, 5) + np.where(z > up - 5, 0.24, 0) + np.clip((6 - z) * 0.07, 0, 0.4)) > 0.70
    v.more = [MOSS_]; v.add(f, SLATE_, lambda x, y, z, n: (np.where(moss(x, y, z), 0.0, np.where(np.abs(field(x + 50, y - z + 20 * k, 9.0, 4) - 0.5) < 0.018, -1.1, 0.0)) - 0.1, np.where(moss(x, y, z), 0, -1)))
    s_ = v.picture(w=26, back=12, front=3, high=up + 3); top = s_.oy - int(up * 0.66); left = s_.ox + int(round(lean * up * 0.5)) - len(signs[0]) // 2
    for j, row in enumerate(signs):
        for i, c in enumerate(row):
            if c == "#" and s_.on[top + j, left + i]: s_.rgb[top + j, left + i] = GLOWCAP[5 if j < 3 else 4]
    return s_


def candle_stone(k=0):
    """A flat stone with candles burned down on it, their wax run over its edge."""
    v = Thing(); v.add(lambda x, y, z: stone(x, y, z, (0, -7, 2.6), (12.5 - k, 8.2, 5.4), 11 + k, 14, 0.80), STONE, lambda x, y, z, n: 0.0); rng = np.random.default_rng(k + 1)
    places = (((-7.0, -8.0, 6.4), (-2.6, -10.4, 9.6), (2.2, -7.4, 5.0), (6.6, -9.4, 7.8), (-4.4, -4.8, 3.6), (4.8, -4.4, 3.0)), ((-5.6, -9.4, 8.4), (0.4, -9.8, 11.0), (5.8, -8.0, 6.0), (-2.4, -5.2, 4.2)), ((-6.4, -7.0, 4.6), (-1.0, -10.0, 7.4), (4.6, -9.2, 10.0), (2.4, -4.8, 3.6), (7.6, -5.6, 3.0)))[k % 3]
    for (a, b, up) in places:
        v.add(lambda x, y, z, a=a, b=b, up=up: np.maximum(np.hypot(x - a, y - b) - 1.35 - 0.9 * np.exp(-np.maximum(z - 5.0, 0) / 0.9), np.abs(z - 4 - up / 2) - up / 2), WAX, lambda x, y, z, n, up=up: 0.10 * (z - 6)); v.add(lambda x, y, z, a=a, b=b, up=up: pad(x, y, z, (a, b, 5.9 + up), (0.95, 0.95, 2.0), 1.8), FLAME, lambda x, y, z, n: 2.0)
    return v.picture(w=30, back=17, front=4, high=24)


def rack():
    """Two posts and a line between them, fish hung on it to dry."""
    v = Thing(); a = 16.5
    for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * a, -2.6, 0), (e * (a - 0.8), -2.6, 21), 1.35), TIMBER, lambda x, y, z, n: 0.0); v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (a - 1), -2.6, 19), (e * (a + 2.4), -2.6, 23), 0.9), TIMBER, lambda x, y, z, n: 0.2)
    v.add(lambda x, y, z: rod(x, y, z, (-a - 1, -2.6, 20.4), (a + 1, -2.6, 20.4), 1.0), TIMBER, lambda x, y, z, n: 0.4)
    for i, x0 in enumerate((-11.0, -5.4, 0.2, 5.8, 11.2)):
        l = 9.0 + (i * 5) % 3; v.add(lambda x, y, z, x0=x0, l=l: pad(x, y, z, (x0, -2.2, 18.4 - l / 2), (2.1, 1.2, l / 2), 1.9), FISH, lambda x, y, z, n, x0=x0: np.where(x < x0 - 0.2, 0.6, -0.4)); v.add(lambda x, y, z, x0=x0, l=l: np.maximum(np.abs(x - x0) - 0.6 - 0.62 * np.clip(18.6 - l - z, 0, 3), np.maximum(np.abs(y + 2.2) - 0.7, np.abs(z - 17.0 + l) - 1.6)), FISH, lambda x, y, z, n: -0.3)
    return v.picture(w=44, back=6, front=3, high=26)


def swords():
    """A rack of wood with three blades in it, none of them finished."""
    v = Thing(); a = 9.5; STEEL = ramp("#1c2030", "#343c52", "#566078", "#8290a4", "#b4c0cc", "#e0e8ec", "#ffffff"); BRONZE = ramp("#3a1c10", "#6a3818", "#a05c22", "#cc8a34", "#ecb85a", "#fbe09a", "#fff8dc")
    for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * a, -2.4, 0), (e * a, -2.4, 19), 1.3), TIMBER, lambda x, y, z, n: 0.0)
    for up in (5.0, 16.0): v.add(lambda x, y, z, up=up: box(x, y, z, -a - 1, a + 1, -3.4, -1.6, up - 1.1, up + 1.1, 0.4), TIMBER, lambda x, y, z, n: 0.3)
    for x0, tones, top in ((-5.2, STEEL, 23), (0.2, BRONZE, 21), (5.4, IRON, 24)):
        v.add(lambda x, y, z, x0=x0, top=top: np.maximum(np.maximum((np.abs(x - x0) + 0.5 * np.abs(y + 1.0)) - 1.5 * np.clip((top - z) / 3.0, 0, 1), np.abs(y + 1.0) - 0.6), np.maximum(z - top, 6.6 - z)), tones, lambda x, y, z, n, x0=x0: np.where(x < x0, 1.6, 0.2)); v.add(lambda x, y, z, x0=x0: box(x, y, z, x0 - 2.6, x0 + 2.6, -1.8, -0.2, 5.8, 7.2, 0.4), WALNUT, lambda x, y, z, n: 0.8); v.add(lambda x, y, z, x0=x0: rod(x, y, z, (x0, -1.0, 2.2), (x0, -1.0, 5.8), 0.9), WALNUT, lambda x, y, z, n: 0.3)
    return v.picture(w=26, back=6, front=2, high=27)


def cairn():
    """Stones heaped over somebody, a pick set up among them and a miner's copper hat hung on it."""
    v = Thing()
    for k, (a, b, up, r, d, h_) in enumerate(((-8, -5, 2.4, 5.4, 4.2, 4.0), (0, -4, 2.6, 5.8, 4.4, 4.4), (8, -5.4, 2.2, 5.0, 4.0, 3.8), (-4, -9, 4.6, 5.6, 4.4, 4.6), (4.6, -9.4, 4.4, 5.4, 4.2, 4.4), (0.4, -11, 7.4, 4.8, 3.8, 3.8), (-12, -9, 1.6, 3.4, 2.8, 2.8), (12.4, -8.6, 1.6, 3.2, 2.6, 2.6))):
        v.add(lambda x, y, z, c=(a, b, up), r=(r, d, h_), k=k: stone(x, y, z, c, r, 21 + k), STONE, lambda x, y, z, n, k=k: 0.25 * (k % 3 - 1))
    v.add(lambda x, y, z: rod(x, y, z, (0.6, -10.6, 6), (0.6, -10.6, 29), 1.0), TIMBER, lambda x, y, z, n: 0.3)
    v.add(lambda x, y, z: np.maximum(np.abs(z - 27.0 + 0.045 * (x - 0.6) ** 2) - 1.5 + 0.10 * np.abs(x - 0.6), np.maximum(np.abs(y + 10.6) - 1.0, np.abs(x - 0.6) - 10.5)), IRON, lambda x, y, z, n: 0.7)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.6, (y + 9.4) * 1.1) - 6.6, np.abs(z - 21.0) - 0.8), COPPER, lambda x, y, z, n: -0.2); v.add(lambda x, y, z: np.maximum(pad(x, y, z, (0.6, -9.6, 21.4), (4.7, 4.3, 4.8), 2.2), 21.0 - z), COPPER, lambda x, y, z, n: -0.1)
    return v.picture(w=34, back=17, front=3, high=33)


def forge():
    """A smith's hearth for great work, two tiles broad and long cold: a bed of stones with ash in it, and a hood of bricks that went up into the rock, broken off."""
    v = Thing(); a = 15.4; brick = lambda x, y, z, n: np.where(np.mod(z, 3.4) < 0.7, -1.3, np.where(np.mod(x + 40 + 2.8 * np.mod(np.floor(z / 3.4), 2), 5.6) < 0.7, -1.1, -0.2 + 0.4 * (specks(np.floor((x + 40 + 2.8 * np.mod(np.floor(z / 3.4), 2)) / 5.6).astype(int), np.floor(z / 3.4).astype(int), 5) > 0.7)))
    v.add(lambda x, y, z: np.maximum(box(x, y, z, -a, a, -14, -1.0, 0, 9.4, 0.6), -box(x, y, z, -a + 3, a - 3, -11.5, -3.4, 7.0, 14, 0.4)), STONE, brick)
    v.add(lambda x, y, z: box(x, y, z, -a + 3, a - 3, -11.5, -3.4, 5.6, 7.6, 0.4) - 0.8 * (field(x + 40, y + 40, 2.4, 3) - 0.5), CHAR, lambda x, y, z, n: np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 7) > 0.80, 1.6, 0.0))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.maximum(np.abs(x) - (a - 0.45 * np.clip(z - 17, 0, 20)), np.abs(y + 10.0) - (5.0 - 0.10 * np.clip(z - 17, 0, 20))), np.maximum(16.6 - z, z - 31.0 + 1.8 * np.sin(x * 0.9 + 1) + 0.22 * x)), -box(x, y, z, -5.4, 5.4, -12, -7, 24, 60, 0.4)), CLAY, brick)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x, y, z, *sorted((e * (a - 3.4), e * a)), -14, -5.2, 8, 17.4, 0.5), STONE, lambda x, y, z, n: brick(x, y, z, n) - 0.2)
    v.add(lambda x, y, z: box(x, y, z, -a - 0.8, a + 0.8, -15, -4.4, 15.8, 18.2, 0.5), STONE, lambda x, y, z, n: 0.5)
    return v.picture(w=40, back=16, front=3, high=36)


def bees():
    """Bees in the air, for a picture that holds still."""
    v = Thing()
    for k, (a, b, up) in enumerate(((-14, -4, 14), (-6, -2, 22), (3, -6, 12), (9, -2, 20), (15, -5, 10), (-1, -3, 30))): v.add(lambda x, y, z, a=a, b=b, up=up: pad(x, y, z, (a, b, up), (1.4, 0.9, 1.1), 2.0), GOLD, lambda x, y, z, n, a=a: np.where(np.abs(x - a) < 0.5, -3.0, 0.8)); v.add(lambda x, y, z, a=a, b=b, up=up: pad(x, y, z, (a + 0.4, b, up + 1.5), (0.9, 0.5, 0.8), 2.0), WAX, lambda x, y, z, n: 1.0)
    return v.picture(w=38, back=8, front=2, high=34)


def altar_stone():
    """A flat stone, low, with a hollow in it that rain has filled, and signs round its edge."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.maximum(stone(x, y, z, (0, -9, 1.6), (16.5, 9.4, 6.2), 31, 15, 0.82), z - 6.2), -pad(x, y, z, (0, -9, 7.0), (6.6, 4.2, 2.6), 2.0)), SLATE_, lambda x, y, z, n: np.where((field(x + 40, y - z + 60, 4.0, 5) > 0.70), 0.0, 0.0))
    v.add(lambda x, y, z: np.maximum(np.hypot(x / 6.2, (y + 9) / 3.9) * 4 - 4, np.abs(z - 5.2) - 0.5), GLOWCAP, lambda x, y, z, n: 0.4)
    return v.picture(w=38, back=20, front=3, high=9)


THINGS = dict(glowcap=great_glowcap, rail_across=lambda: rails("across"), rail_down=lambda: rails("down"), rail_bend=lambda: rails("bend"), cart=cart, frame=frame, crate=crate, crate2=lambda: crate(1), nest=nest, shell=great_shell, poppy=poppy, poppy2=lambda: poppy(1), poppy3=lambda: poppy(2), kiln=kiln, woodpile=woodpile, skep=skep, menhir=menhir, menhir2=lambda: menhir(1), menhir3=lambda: menhir(2), menhir4=lambda: menhir(3), menhir5=lambda: menhir(4), candles1=candle_stone, candles2=lambda: candle_stone(1), candles3=lambda: candle_stone(2), rack=rack, swords=swords, cairn=cairn, forge=forge, bees=bees, coals=lambda: cart(CHAR), altar=altar_stone)


SHINE = []                                                                                                           # what else gives light of its own: (a ramp, from which tone up)


def export(folder, names=None):
    """Each picture by itself, its shadow with it."""
    from PIL import Image
    os.makedirs(folder, exist_ok=True)
    for n, f in THINGS.items():
        if names and n not in names: continue
        s = f(); ys, xs = np.nonzero(s.on); y0, y1, x0, x1 = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
        for old in os.listdir(folder):
            if old.startswith(n + "."): os.remove(os.path.join(folder, old))
        out = np.zeros((y1 - y0, x1 - x0, 4), np.uint8); out[..., :3] = np.clip(s.rgb[y0:y1, x0:x1], 0, 255); out[..., 3] = 255 * s.on[y0:y1, x0:x1]; Image.fromarray(out).save(f"{folder}/{n}.{s.ox - x0}.{s.oy - y0}.png")
        lit = np.zeros(s.on.shape, bool)                                                                                  # what gives light of its own is not darkened by the dark
        for k, r in enumerate(getattr(s, "ramps", [])):
            for shining, least in ((GLOWCAP, 3), (GILL, 3), (EMBER, 2), (LAIR, 2), (FLAME, 0), *SHINE):
                if r is shining: lit |= s.on & (s.kind == k) & (s.tone >= least)
        if getattr(s, "lit", None) is not None: lit |= s.lit & s.on
        if getattr(s, "shines", None) is not None: lit |= s.shines
        glow = f"{folder}/{n}-glow.png"
        if os.path.exists(glow): os.remove(glow)
        if lit.any(): out[..., 3] = 255 * lit[y0:y1, x0:x1]; Image.fromarray(out).save(glow)


if __name__ == "__main__":
    if sys.argv[1] == "export": export(sys.argv[2], sys.argv[3:]); sys.exit()
    import home
    from PIL import Image
    names = sys.argv[2:] or list(THINGS); s = [THINGS[n]() for n in names]
    Image.fromarray(np.concatenate([home.laid(s, 62, 66, 8, c, 12) for c in ((120, 78, 58), (58, 54, 66))], 0)).save(sys.argv[1])
