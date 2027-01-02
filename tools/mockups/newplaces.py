#!/usr/bin/env python3
"""
What stands in the places where something is going on (step 7 of the plan, second sheet; the owner, 29 December 2026: "enemy camps", "more chests", "feels alive - can be interacted with", "randomness and magic to it"): drawn as
the small places' things are (smallplaces.py), exact shapes in flat tones, light from the upper left.

    python3 -W ignore tools/mockups/newplaces.py out.png [names]
    python3 -W ignore tools/mockups/newplaces.py export folder [names]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import smallplaces as P  # noqa: E402
from beds import BARK, CUT, GOLD, LINEN, STRAW, Thing, ball, box, log, pad, rod  # noqa: E402
from block import field, ramp, specks  # noqa: E402
from chests import BRASS, IRON  # noqa: E402
from smallplaces import CLAY, EMBER, FLAME, GLOWCAP, LAIR, MOSS_, SLATE_, STONE, TIMBER, WAX, stone  # noqa: E402

RAVEN = ramp("#1a1824", "#262638", "#343850", "#46506c", "#61708c", "#8b9fb2", "#c4d6da")
PATCH = ramp("#2a1420", "#4a2030", "#6e3040", "#944854", "#b86c68", "#d89a86", "#f2ceb4")
BONE = ramp("#3c3040", "#645464", "#8e7e84", "#b6a8a0", "#d8ccb8", "#efe6d0", "#fffaea")
BLACK_IRON = ramp("#17161f", "#262632", "#3a3b4a", "#545768", "#777b8c", "#a4a9b6", "#dfe2e6")
BLOOD = ramp("#320c18", "#5a1420", "#8a202c", "#bc3432", "#e05c40", "#f8946a", "#ffd4ac")


def raven_tent():
    """A tent of the thieves: old sailcloth and dark hide sewn together over two crossed poles, feathers along its ridge, a bird's skull over the way in."""
    v = Thing(); w, d, up = 19.0, 11.0, 27.0
    slope = lambda x, y, z: (np.abs(x) - w * (1 - np.clip(z / up, 0, 1)) ** 0.92 - 0.3 * np.sin(z * 0.7 + np.sign(x)) ) * 0.80
    body = lambda x, y, z: np.maximum(np.maximum(slope(x, y, z), np.abs(y + d + 2) - d + 0.10 * np.clip(z - 8, 0, 30)), z - up)
    way = lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.6) - 6.4 * (1 - np.clip(z / 17.5, 0, 1)) ** 0.8, z - 17.5), -(y + 7))
    def cloth(x, y, z, n):
        s = np.where(np.abs(n[..., 0]) > 0.35, (y + 40) * 1.0, x + 60); seam = np.minimum(np.abs(np.mod(s + 0.25 * z, 8.6) - 4.3), np.abs(np.mod(z + 0.12 * s, 9.4) - 4.7)); q = specks(np.floor((s + 0.25 * z - 4.3) / 8.6).astype(int) + 40, np.floor((z + 0.12 * s - 4.7) / 9.4).astype(int) + 40, 9)
        return np.where(seam < 0.42, -1.2, np.where(seam < 1.1, 0.35, 0.0)) + 0.5 * (q > 0.62) - 1.1, np.where(q < 0.26, 0, -1)
    v.more = [PATCH]; v.add(lambda x, y, z: np.maximum(body(x, y, z), -way(x, y, z)), RAVEN, cloth)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.6) - 7.0, np.abs(y + 6.0) - 5.4), z - 0.6), RAVEN, lambda x, y, z, n: -3.0); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x + 0.6) - 6.6 * (1 - np.clip(z / 17.4, 0, 1)) ** 0.8, np.abs(y + 9.5) - 0.8), z - 17), RAVEN, lambda x, y, z, n: -3.2)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * -3.4, -1.0, up + 7.0), (e * (w - 1.0), -0.8, 0), 1.0), TIMBER, lambda x, y, z, n: 0.2)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (-0.6 + e * 0.5, -2.0, 17.4), (-0.6 + e * 6.6, -2.0, 0.6), 0.6), PATCH, lambda x, y, z, n: 0.9)
    # the skull over the way in, and the feathers
    v.add(lambda x, y, z: pad(x, y, z, (-0.6, 0.6, 21.6), (3.1, 2.2, 2.9), 2.1), BONE, lambda x, y, z, n: np.where(np.hypot(np.abs(x + 0.6) - 1.4, z - 21.6) < 0.95, -4.0, 0.3)); v.add(lambda x, y, z: rod(x, y, z, (-0.6, 1.4, 19.8), (-0.6, 2.6, 15.8), 0.9), BONE, lambda x, y, z, n: 0.2)
    for k, (a, l) in enumerate(((-7.4, 6), (-5.2, 7.6), (4.0, 7.4), (6.4, 6.2), (-3.6, 5.2), (2.4, 5.0))): v.add(lambda x, y, z, a=a, l=l: np.maximum(pad(x, y, z, (a, -0.6, 23.4 - abs(a) * 0.9 - l / 2 + 2), (1.0, 0.7, l / 2), 2.0), -99), (BLOOD if k % 3 == 0 else RAVEN), lambda x, y, z, n, k=k: 0.8)
    return v.picture(w=48, back=30, front=4, high=38)


def stakes(k=0, gate=False):
    """A tile of the thieves' palisade: logs set in the ground side by side, their ends cut to points, bound with a pole along them."""
    v = Thing(); ups = ((19, 22, 20), (21, 19, 23), (20, 23, 19))[k % 3]
    for i, up in enumerate(ups):
        a = -5.4 + 5.4 * i; f = lambda x, y, z, a=a, up=up: np.maximum(np.hypot(x - a, y + 4.0) - np.minimum(2.9, np.maximum(0.2, (up - z) * 0.62)), z - up)
        v.add(f, BARK, lambda x, y, z, n, a=a, up=up, i=i: np.where(z > up - 5.0, 2.0, np.where(np.mod(x - a + 20 + 0.6 * np.sin(z * 0.5 + i), 2.2) < 0.6, -1.0, 0.0)) - 0.1)
    v.add(lambda x, y, z: rod(x, y, z, (-9, -0.7, 11.4), (9, -0.7, 11.8), 1.05), TIMBER, lambda x, y, z, n: 0.3)
    for i in range(3): a = -5.4 + 5.4 * i; v.add(lambda x, y, z, a=a: np.maximum(np.hypot(y + 0.7, z - 11.5) - 1.6, np.abs(x - a) - 0.8), STRAW, lambda x, y, z, n: 0.2)
    return v.picture(w=18, back=8, front=2, high=26)


def cage(open_=False):
    """A cage of iron and thick poles, three tiles broad, with what they caught in it: it stands apart from what is in it, which is drawn between its back and its front (cage_front)."""
    v = Thing(); a, y0, y1, up = 21.0, -22.0, -2.0, 21.0
    v.add(lambda x, y, z: box(x, y, z, -a, a, y0, y1, 0, 1.6, 0.4), TIMBER, lambda x, y, z, n: np.where(np.mod(x + 60, 5.2) < 0.7, -1.6, -0.9))
    for x0 in np.linspace(-a + 1, a - 1, 9): v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(x - x0, y - y0) - 0.75, z - up), BLACK_IRON, lambda x, y, z, n: -0.5)
    v.add(lambda x, y, z: box(x, y, z, -a - 1, a + 1, y0 - 1.2, y0 + 1.2, up - 1.4, up + 1.2, 0.4), TIMBER, lambda x, y, z, n: 0.0)
    return v.picture(w=52, back=28, front=4, high=26)


def cage_front(open_=False):
    """The front of the cage, its roof beams, and its door, shut with a lock or swung open."""
    v = Thing(); a, y0, y1, up = 21.0, -22.0, -2.0, 21.0; door = 6.6
    for x0 in np.linspace(-a + 1, a - 1, 9):
        if open_ and abs(x0) < door: continue
        v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(x - x0, y - y1) - 0.8, z - up), BLACK_IRON, lambda x, y, z, n: 0.4)
    for e in (-1, 1):
        for y_ in (y0, y1): v.add(lambda x, y, z, e=e, y_=y_: np.maximum(np.hypot(x - e * a, y - y_) - 2.0, z - up - 2.4), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 1.0, 0.0))
        v.add(lambda x, y, z, e=e: box(x, y, z, e * a - 1.3, e * a + 1.3, y0, y1, up - 1.2, up + 1.2, 0.4), TIMBER, lambda x, y, z, n: 0.1)
    v.add(lambda x, y, z: box(x, y, z, -a - 1.4, a + 1.4, y1 - 1.2, y1 + 1.2, up - 1.4, up + 1.2, 0.4), TIMBER, lambda x, y, z, n: 0.3)
    for x0 in (-10.5, 0.0, 10.5): v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(x - x0, z - up) - 0.7, np.maximum(y0 - y, y - y1)), BLACK_IRON, lambda x, y, z, n: 0.2)
    for z0 in (4.4,):
        for (p, q) in (((-a, -door), (door, a)) if open_ else ((-a, a),)): v.add(lambda x, y, z, z0=z0, p=p, q=q: box(x, y, z, p, q, y1 - 0.4, y1 + 1.0, z0 - 0.7, z0 + 0.7, 0.3), BLACK_IRON, lambda x, y, z, n: 0.7)
    if open_:                                                                                                        # its door, swung out toward us
        for k in range(5): v.add(lambda x, y, z, k=k: np.maximum(np.hypot(x - door - 0.6 - 0.35 * k * 2.6, y - y1 - 2.6 * k) - 0.8, z - up + 2), BLACK_IRON, lambda x, y, z, n: 0.6)
        for z0 in (3.0, 10.6, 18.0): v.add(lambda x, y, z, z0=z0: rod(x, y, z, (door + 0.6, y1, z0), (door + 4.2, y1 + 10.4, z0), 0.7), BLACK_IRON, lambda x, y, z, n: 0.8)
    else:
        v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 13, z - 12.8) - 1.8) - 0.6, np.abs(y - y1 - 1.6) - 0.6), BRASS, lambda x, y, z, n: 0.6); v.add(lambda x, y, z: box(x, y, z, 10.4, 15.6, y1 + 0.8, y1 + 2.8, 7.4, 12.2, 0.7), BRASS, lambda x, y, z, n: np.where(np.hypot(x - 13, z - 10.0) < 0.9, -3.4, 0.4))
    return v.picture(w=52, back=28, front=12, high=26)


def strongbox(open_=False):
    """The thieves' strongbox: black iron, riveted, a raven's head on its lock; what it needs is the captain's key."""
    v = Thing(); a, y0, y1, up = 12.4, -13.6, -1.6, 9.6
    rivets = lambda u, w, su, sw: np.hypot(np.mod(u + su / 2, su) - su / 2, np.mod(w + sw / 2, sw) - sw / 2) < 0.75
    v.add(lambda x, y, z: box(x, y, z, -a, a, y0, y1, 0, up, 0.5), BLACK_IRON, lambda x, y, z, n: np.where((n[..., 1] > 0.6) & (np.abs(np.abs(x) - 8.6) > 1.6) & rivets(x, z - 4.6, 5.8, 6.4), 1.7, -0.1))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x, y, z, e * 8.6 - 1.5, e * 8.6 + 1.5, y0 - 0.5, y1 + 0.6, 0, up + 0.2, 0.3), BRASS, lambda x, y, z, n: -0.8)
    if not open_:
        lid = lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 0.6, np.abs(y - (y0 + y1) / 2) - 6.6), np.maximum(up - z, z - up - 4.6 + 0.045 * (y - (y0 + y1) / 2) ** 2)); v.add(lid, BLACK_IRON, lambda x, y, z, n: np.where((n[..., 2] > 0.5) & rivets(x + 2.9, y + 7.6, 5.8, 5.0), 1.0, np.where(np.abs(np.mod(y + 7.6 + 60, 4.4) - 2.2) < 0.3, -1.4, -0.7)))
        for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(lid(x, y, z) - 0.5, np.abs(x - e * 8.6) - 1.5), BRASS, lambda x, y, z, n: -0.4)
        v.add(lambda x, y, z: pad(x, y, z, (0, y1 + 1.0, up + 0.2), (3.4, 1.4, 3.8), 2.2), BRASS, lambda x, y, z, n: np.where(np.hypot(np.abs(x) - 1.3, z - up - 1.4) < 0.7, -3.6, 0.5)); v.add(lambda x, y, z: rod(x, y, z, (0, y1 + 2.0, up - 0.4), (0, y1 + 3.0, up - 4.2), 0.9), BRASS, lambda x, y, z, n: 0.9)
    else:
        v.add(lambda x, y, z: box(x, y, z, -a + 1.6, a - 1.6, y0 + 1.6, y1 - 1.6, up - 2.4, up + 0.3, 0.3), RAVEN, lambda x, y, z, n: -2.6); v.add(lambda x, y, z: box(x, y, z, -a - 0.4, a + 0.4, y0 - 2.6, y0 - 0.4, up - 1, up + 12, 0.7), BLACK_IRON, lambda x, y, z, n: -0.4)
        for (p, q, r, t) in ((-6, -8, 2.6, GOLD), (-1, -9, 3.0, GOLD), (4.4, -8, 2.6, GOLD), (8, -7, 2.0, GOLD), (-8.6, -6, 1.8, GOLD), (1.6, -6, 2.2, GLOWCAP)): v.add(lambda x, y, z, p=p, q=q, r=r: pad(x, y, z, (p, q, up - 0.4), (r, r * 0.8, r * 0.8), 2.0), t, lambda x, y, z, n: 0.6)
    return v.picture(w=34, back=20, front=4, high=26)


def banner():
    """A pole with the thieves' cloth on it: black, torn at its foot, a white eye on it."""
    v = Thing(); v.add(lambda x, y, z: rod(x, y, z, (-6.0, -3.0, 0), (-6.0, -3.0, 36), 1.05), TIMBER, lambda x, y, z, n: 0.2); v.add(lambda x, y, z: rod(x, y, z, (-7.4, -2.6, 33.0), (6.4, -2.6, 33.6), 0.8), TIMBER, lambda x, y, z, n: 0.4)
    tail = lambda x: 11.0 + 2.6 * np.abs(np.mod(x + 40, 4.6) - 2.3)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - 0.4) - 5.6, np.abs(y + 1.8 - 0.5 * np.sin(z * 0.35 + x * 0.3)) - 0.6), np.maximum(z - 32.6, tail(x) - z)), RAVEN, lambda x, y, z, n: np.where(np.hypot((x - 0.4) * 0.72, z - 24.0) < 2.7, np.where(np.hypot(x - 0.4, z - 24.0) < 1.15, -2.4, 5.0), 0.35 * np.sin(z * 0.35 + x * 0.6)))
    v.add(lambda x, y, z: pad(x, y, z, (-6.0, -3.0, 37.4), (2.4, 2.4, 2.2), 2.0), BONE, lambda x, y, z, n: 0.2)
    return v.picture(w=20, back=6, front=3, high=42)


def bell_post(cut=False):
    """What wakes the whole camp: a bell on a crooked post, and a rope down from its tongue."""
    v = Thing(); v.add(lambda x, y, z: rod(x, y, z, (6.0, -4.0, 0), (5.0, -4.0, 31), 1.7), BARK, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: rod(x, y, z, (6.4, -4.0, 29.4), (-6.0, -4.0, 31.6), 1.4), BARK, lambda x, y, z, n: 0.3); v.add(lambda x, y, z: rod(x, y, z, (4.8, -4.0, 22.4), (0.0, -4.0, 29.6), 0.9), BARK, lambda x, y, z, n: 0.0)
    prof = lambda z: 2.0 + 3.6 * np.clip((27.6 - z) / 8.4, 0, 1) ** 1.8 + 1.2 * np.clip((20.6 - z) / 1.4, 0, 1)
    v.add(lambda x, y, z: np.maximum(np.hypot(x + 4.0, y + 3.6) - prof(z), np.maximum(z - 28.2, 19.2 - z)), BRASS, lambda x, y, z, n: np.where(np.abs(z - 21.4) < 0.6, -0.9, 0.0)); v.add(lambda x, y, z: ball(x, y, z, (-4.0, -3.4, 18.4), 1.6), BLACK_IRON, lambda x, y, z, n: 0.6)
    v.add(lambda x, y, z: rod(x, y, z, (-4.0, -3.2, 17.6), (-4.6 if not cut else -4.0, -2.8, 4.0 if not cut else 12.4), 0.55), STRAW, lambda x, y, z, n: 0.5)
    if not cut: v.add(lambda x, y, z: ball(x, y, z, (-4.6, -2.8, 3.6), 1.3), STRAW, lambda x, y, z, n: 0.4)
    return v.picture(w=24, back=8, front=3, high=35)


def loot(k=0):
    """What the thieves have carried together: sacks, a candlestick, a crown, coins, somebody's clock."""
    v = Thing(); SACK = ramp("#2e2024", "#4e3a34", "#74594a", "#9a7c62", "#c0a37e", "#e2cda2", "#faf0d4")
    for (a, b, r, up) in ((-7.0, -8.4, 5.8, 9.4), (4.8, -9.6, 6.4, 11.0), (-0.6, -4.6, 4.6, 6.8)):
        v.add(lambda x, y, z, a=a, b=b, r=r, up=up: pad(x, y, z, (a, b, up * 0.42), (r, r * 0.8, up * 0.50), 2.3) - 0.5 * (field(x + 40, y - z + 60, 3.4, 5) - 0.5), SACK, lambda x, y, z, n: 0.0); v.add(lambda x, y, z, a=a, b=b, r=r, up=up: pad(x, y, z, (a, b, up * 0.98), (r * 0.42, r * 0.34, up * 0.16), 2.0), SACK, lambda x, y, z, n: 0.6); v.add(lambda x, y, z, a=a, b=b, r=r, up=up: np.maximum(np.abs(np.hypot(x - a, (y - b) * 1.1) - r * 0.36) - 0.6, np.abs(z - up * 0.88) - 0.6), BLOOD, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x - 11.4, y + 4.4) - 3.0) - 0.6, np.abs(z - 2.0) - 1.6 - 1.2 * (np.cos(np.arctan2(y + 4.4, x - 11.4) * 5) > 0.1)), GOLD, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.hypot(x + 13.0, y + 5.0) - 2.6 + 0.24 * np.clip(z, 0, 9), np.abs(z - 4.4) - 4.4), GOLD, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: rod(x, y, z, (-13, -5, 8), (-13, -5, 12.4), 0.9), WAX, lambda x, y, z, n: 0.8)
    rng = np.random.default_rng(4)
    for _ in range(12): a, b = rng.uniform(-8, 13), rng.uniform(-2.6, 0.6); v.add(lambda x, y, z, a=a, b=b: np.maximum(np.hypot(x - a, (y - b) * 1.2) - 1.3, np.abs(z - 0.5) - 0.5), GOLD, lambda x, y, z, n: 0.9)
    return v.picture(w=34, back=17, front=4, high=16)


def brazier(lit=True):
    """A bowl of black iron on three legs, coals in it, and a fire if somebody has lit it."""
    v = Thing()
    for a in np.radians((90, 210, 330)): v.add(lambda x, y, z, a=a: rod(x, y, z, (7.0 * np.cos(a), -6 + 5.0 * np.sin(a), 0), (3.6 * np.cos(a), -6 + 2.6 * np.sin(a), 11), 0.95), BLACK_IRON, lambda x, y, z, n: 0.2)
    bowl = lambda x, y, z: pad(x, y, z, (0, -6, 15.4), (8.6, 7.0, 6.0), 2.1)
    v.add(lambda x, y, z: np.maximum(np.maximum(bowl(x, y, z), z - 15.6), -(np.hypot(x, (y + 6) * 1.2) - 6.8) * 0.0 + np.where(z > 13.4, 6.6 - np.hypot(x, (y + 6) * 1.2), -9)), BLACK_IRON, lambda x, y, z, n: np.where(np.abs(z - 14.8) < 0.8, 1.0, -0.1))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 6) * 1.2) - 6.8, np.abs(z - 13.6) - 1.0) - 0.7 * (field(x + 40, y + 40, 2.6, 3) - 0.5), EMBER if lit else P.CHAR, lambda x, y, z, n: np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 5) > 0.6, 1.0, -0.4) if lit else np.where(specks(np.round(x + 60).astype(int), np.round(y - z + 80).astype(int), 5) > 0.8, 1.4, 0.0))
    if lit:
        for (a, b, r, up) in ((0, -6, 4.4, 15), (-3.4, -5, 2.8, 9), (3.6, -5.4, 2.6, 10.6)): v.add(lambda x, y, z, a=a, b=b, r=r, up=up: np.maximum(13.6 - z, np.hypot(x - a - 1.0 * np.sin((z - 14) * 0.5 + a), y - b) - r * np.clip(1.05 - (np.clip(z - 14, 0, None) / up) ** 1.4, 0, 1) * np.clip((z - 12.5) / 2.4, 0.2, 1)), FLAME, lambda x, y, z, n, up=up: 0.6 - 0.24 * (z - 14) + 1.6 * np.exp(-((x / 2.0) ** 2)) - 0.4)
    return v.picture(w=22, back=14, front=3, high=32)


def sealed_chest(open_=0):
    """A chest of pale stone and gold that nobody can force: five seals on it, and as many of them shine as fires burn round it."""
    PALE = ramp("#2c2a3a", "#4a485c", "#6f6c82", "#9894a4", "#c0bcc2", "#e2ded8", "#fffcf0"); v = Thing(); a, y0, y1, up = 14.0, -15.0, -1.8, 10.4
    v.add(lambda x, y, z: box(x, y, z, -a, a, y0, y1, 0, up, 0.8), PALE, lambda x, y, z, n: np.where((n[..., 1] > 0.6) & (np.abs(np.abs(z - 5.2) - 3.6) < 0.45), -1.1, -0.2)); v.add(lambda x, y, z: box(x, y, z, -a - 1.4, a + 1.4, y0 - 1, y1 + 1.2, 0, 1.6, 0.5), GOLD, lambda x, y, z, n: -0.3)
    lid = lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 0.9, np.abs(y - (y0 + y1) / 2) - 7.4), np.maximum(up - z, z - up - 6.4 + 0.060 * (y - (y0 + y1) / 2) ** 2))
    v.add(lid, PALE, lambda x, y, z, n: 0.1); v.add(lambda x, y, z: np.maximum(lid(x, y, z) - 0.5, np.abs(z - up - 0.8) - 0.9), GOLD, lambda x, y, z, n: 0.2)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.minimum(lid(x, y, z), box(x, y, z, -a, a, y0, y1, 0, up, 0.8)) - 0.6, np.abs(x - e * 11.0) - 1.2), GOLD, lambda x, y, z, n: 0.0)
    for k, x0 in enumerate((-7.6, -3.8, 0.0, 3.8, 7.6)):
        lit = k < open_; v.add(lambda x, y, z, x0=x0: np.maximum(np.hypot(x - x0, z - 5.4) - 1.75, np.abs(y - y1 - 0.4) - 0.5), FLAME if lit else SLATE_, lambda x, y, z, n, lit=lit: 1.2 if lit else -1.0)
    return v.picture(w=38, back=22, front=4, high=20)


def watcher(k=0, awake=False):
    """One of the watchers: a figure of old stone, hooded, its hands folded before it, or put out; nothing behind its face but two lights, when it is dark."""
    OLD = ramp("#1e1e2c", "#353646", "#525566", "#74788a", "#999ea8", "#c0c4c4", "#ebeadc"); v = Thing(); moss = lambda x, y, z: (field(x + 40 + 9 * k, y - z + 60, 4.4, 5 + k) + np.clip((8 - z) * 0.05, 0, 0.4)) > 0.72
    tex = lambda t: (lambda x, y, z, n: (np.where(moss(x, y, z), 0.0, np.where(np.abs(field(x + 50, y - z + 30 * k, 8.0, 4) - 0.5) < 0.022, -1.2, 0.0)) + t, np.where(moss(x, y, z), 0, -1))); v.more = [MOSS_]
    v.add(lambda x, y, z: box(x, y, z, -9.4, 9.4, -14.4, -0.8, 0, 3.4, 0.8), OLD, tex(-0.3))
    robe = lambda x, y, z: np.maximum(np.hypot(x, (y + 7.4) * 1.12) - (7.6 - 0.16 * np.clip(z, 0, 26) + 0.7 * (np.sin(np.arctan2(x, y + 7.4) * 7) > 0.3) * np.clip((16 - z) / 14, 0, 1)), np.maximum(z - 24.5, 2.5 - z)); v.add(robe, OLD, tex(0.0))
    v.add(lambda x, y, z: pad(x, y, z, (0, -7.6, 21.6), (7.6, 5.6, 4.6), 2.2), OLD, tex(0.1))
    hood = lambda x, y, z: pad(x, y, z, (0, -7.0, 28.6), (5.9, 5.8, 7.2), 2.1); v.add(lambda x, y, z: np.maximum(hood(x, y, z), -pad(x, y, z, (0, -1.2, 27.4), (3.9, 4.4, 4.8), 2.2)), OLD, tex(0.2)); v.add(lambda x, y, z: pad(x, y, z, (0, -5.6, 27.2), (3.9, 2.0, 4.6), 2.2), SLATE_, lambda x, y, z, n: -3.4)
    if k % 2 == 0:
        for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * 6.8, -5.0, 20.4), (e * 1.2, 0.0, 15.6), 2.0), OLD, tex(0.2))
        v.add(lambda x, y, z: pad(x, y, z, (0, 0.6, 15.2), (2.6, 1.6, 2.2), 2.2), OLD, tex(0.6))
    else:
        for e in (-1, 1): v.add(lambda x, y, z, e=e: rod(x, y, z, (e * 6.6, -5.0, 21.0), (e * 6.2, 5.0, 19.4), 1.9), OLD, tex(0.2)); v.add(lambda x, y, z, e=e: pad(x, y, z, (e * 6.2, 6.6, 19.2), (1.7, 2.0, 1.4), 2.2), OLD, tex(0.7))
    s_ = v.picture(w=24, back=17, front=6, high=37); row = s_.oy + int(round(-3.0 - 27.4))
    if awake:
        s_.lit = np.zeros(s_.on.shape, bool)
        for e in (-2, 1):
            for d in (0, 1):
                for j, k_ in ((0, 5), (1, 4)): s_.rgb[row + j, s_.ox + e + d] = GLOWCAP[k_]; s_.on[row + j, s_.ox + e + d] = s_.lit[row + j, s_.ox + e + d] = True
    return s_


def old_lantern(taken=False):
    """The lantern of yesterday: a cage of gold on a short stand of stone, a small steady flame in it, warmer than any other; and the stand alone once somebody carries it."""
    v = Thing(); v.add(lambda x, y, z: box(x, y, z, -5.4, 5.4, -10, -0.8, 0, 7.0, 0.8), STONE, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 0.3, -0.2)); v.add(lambda x, y, z: box(x, y, z, -6.4, 6.4, -11, 0.2, 6.2, 8.4, 0.6), STONE, lambda x, y, z, n: 0.3)
    if taken: v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 5.4) - 3.6, np.abs(z - 8.2) - 0.5), STONE, lambda x, y, z, n: -1.4); return v.picture(w=18, back=14, front=3, high=31)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 5.4) - 4.4, np.abs(z - 9.4) - 0.9), GOLD, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: pad(x, y, z, (0, -5.4, 14.6), (3.4, 3.2, 4.6), 2.2), FLAME, lambda x, y, z, n: 0.4 + 1.4 * np.exp(-((x / 1.5) ** 2 + ((z - 13.6) / 2.6) ** 2)))
    for a in np.radians((35, 145, 215, 325)): v.add(lambda x, y, z, a=a: rod(x, y, z, (4.0 * np.cos(a), -5.4 + 3.6 * np.sin(a), 9.6), (3.4 * np.cos(a), -5.4 + 3.0 * np.sin(a), 19.2), 0.6), GOLD, lambda x, y, z, n: 0.2)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 5.4) - 4.8 + 0.62 * np.clip(z - 19.0, 0, 9), np.maximum(18.8 - z, z - 25)), GOLD, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 27.2) - 2.2) - 0.6, np.abs(y + 5.4) - 0.7), GOLD, lambda x, y, z, n: 0.5)
    return v.picture(w=18, back=14, front=3, high=31)


def swap_well():
    """A round well of old stones, low, no roof over it: in it no water but something that shines and turns."""
    v = Thing(); r = lambda x, y: np.hypot(x, (y + 13) * 1.0)
    def ring(x, y, z, n): a = np.arctan2(y + 13, x); j = np.floor(z / 4.6); u = np.mod(a / (2 * np.pi) * 14 + 0.5 * np.mod(j, 2), 1); up = n[..., 2] > 0.7; return np.where(up, np.where(np.minimum(u, 1 - u) < 0.06, -1.3, 0.2 + 0.4 * (specks(np.floor(a / (2 * np.pi) * 14 + 40).astype(int), 0 * np.floor(z).astype(int) + 7, 3) > 0.6)), np.where((np.minimum(u, 1 - u) < 0.07) | (np.mod(z, 4.6) < 0.7), -1.3, -0.1 + 0.4 * (specks(np.floor(a / (2 * np.pi) * 14 + 0.5 * np.mod(j, 2) + 40).astype(int), j.astype(int) + 7, 5) > 0.6)))
    v.add(lambda x, y, z: np.maximum(np.maximum(r(x, y) - 15.4, 10.0 - r(x, y)), z - 9.6), STONE, ring)
    def deep(x, y, z, n): d, a = r(x, y), np.arctan2(y + 13, x); w = np.sin(a * 3 - d * 0.75 + 1.0); return np.where(w > 0.35, 1.7, np.where(w > -0.35, 0.6, -0.5)) + 1.4 * np.exp(-((d / 3.6) ** 2))
    v.add(lambda x, y, z: np.maximum(r(x, y) - 10.4, np.abs(z - 5.6) - 0.6), GLOWCAP, deep)
    for (a, b, t) in ((-9.5, -3.6, GOLD), (-7.0, -2.8, GOLD), (11.0, -4.8, GOLD)): v.add(lambda x, y, z, a=a, b=b: np.maximum(np.hypot(x - a, (y - b)) - 1.4, np.abs(z - 10.0) - 0.5), t, lambda x, y, z, n: 0.8)
    return v.picture(w=38, back=30, front=4, high=12)


def lone_door(light=GLOWCAP, open_=True):
    """A door in its frame, standing by itself: nothing behind it, and light from somewhere else in it."""
    v = Thing(); a, up = 8.6, 27.0
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x, y, z, *sorted((e * a, e * (a + 4.0))), -6.4, -1.0, 0, up, 0.6), SLATE_, lambda x, y, z, n: np.where(np.mod(z, 7.0) < 0.7, -1.2, 0.2)); v.add(lambda x, y, z, e=e: box(x, y, z, *sorted((e * (a - 0.4), e * (a + 4.8))), -7.2, -0.2, 0, 2.6, 0.5), SLATE_, lambda x, y, z, n: 0.5)
    v.add(lambda x, y, z: box(x, y, z, -a - 5.0, a + 5.0, -7.0, -0.4, up - 0.6, up + 4.4, 0.7), SLATE_, lambda x, y, z, n: np.where((np.abs(np.abs(x) - 5) < 1.0) & (np.abs(z - up - 2) < 1.0) & (n[..., 1] > 0.6), 2.6, 0.5)); v.add(lambda x, y, z: pad(x, y, z, (0, -0.4, up + 2.0), (2.0, 1.0, 2.0), 2.0), light, lambda x, y, z, n: 1.4)
    glow = lambda x, y, z, n: 0.6 + 1.7 * np.exp(-((x / 5.0) ** 2 + ((z - 11) / 10.0) ** 2)) + np.where(np.sin(x * 0.9 + z * 0.55 + 1.2 * np.sin(z * 0.3)) > 0.55, 0.7, 0.0)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a + 0.1, np.abs(y + 4.2) - 0.5), z - up + 0.4), light, glow)
    v.add(lambda x, y, z: box(x, y, z, -a + 0.2, a - 0.2, -4.4, 1.4, 0, 1.6, 0.5), SLATE_, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 2.0, 0.4))
    if open_:                                                                                                        # the door itself, swung open to the right
        v.add(lambda x, y, z: np.maximum(np.abs((x - a - 0.4) * 0.80 - (y + 0.6) * 0.60) - 0.9, np.maximum(np.maximum(-0.6 - y, y - 11.4), np.abs(z - 13.2) - 13.0)), TIMBER, lambda x, y, z, n: np.where(np.mod(z + 0.4, 8.6) < 1.6, 0.8, np.where(np.mod(y + 40, 3.6) < 0.7, -1.3, 0.0)))
    return v.picture(w=44, back=9, front=14, high=34)


def idol(taken=False):
    """A mole of gold, asleep on a stone that is made to know its weight."""
    v = Thing(); v.add(lambda x, y, z: box(x, y, z, -11.5, 11.5, -19, -1, 0, 3.4, 0.6), SLATE_, lambda x, y, z, n: np.where(np.mod(x + 40.5, 7.8) < 0.7, -1.1, -0.1)); v.add(lambda x, y, z: box(x, y, z, -8.4, 8.4, -16, -3.2, 3.0, 13.0 - (1.6 if taken else 0), 0.6), SLATE_, lambda x, y, z, n: np.where((n[..., 1] > 0.6) & (np.abs(np.hypot(x, z - 8.0) - 2.8) < 0.7), 2.4, 0.2))
    v.add(lambda x, y, z: box(x, y, z, -9.6, 9.6, -17.2, -2.2, 12.6 - (1.6 if taken else 0), 15.0 - (1.6 if taken else 0), 0.5), SLATE_, lambda x, y, z, n: 0.5)
    if not taken:
        g = 15.0; v.add(lambda x, y, z: pad(x, y, z, (0.6, -10, g + 4.2), (7.6, 5.4, 4.8), 2.15), GOLD, lambda x, y, z, n: -0.1); v.add(lambda x, y, z: pad(x, y, z, (-5.8, -7.4, g + 3.2), (3.8, 3.2, 3.2), 2.1), GOLD, lambda x, y, z, n: 0.2); v.add(lambda x, y, z: rod(x, y, z, (-8.0, -6.4, g + 2.8), (-10.4, -5.6, g + 2.2), 1.2), GOLD, lambda x, y, z, n: 0.4); v.add(lambda x, y, z: ball(x, y, z, (-10.9, -5.3, g + 2.3), 1.0), BLOOD, lambda x, y, z, n: 1.0)
        for (a, b) in ((-3.2, -4.6), (3.0, -4.6)): v.add(lambda x, y, z, a=a, b=b: pad(x, y, z, (a, b, g + 1.4), (2.0, 1.8, 1.3), 2.1), GOLD, lambda x, y, z, n: 0.7)
    return v.picture(w=26, back=21, front=3, high=26)


def plug():
    """A stopper of stone in the floor with an iron ring in it and a chain: whoever pulls it lets the water out."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 8) * 1.15) - 9.0, np.abs(z - 1.2) - 1.2), SLATE_, lambda x, y, z, n: np.where(np.abs(np.hypot(x, (y + 8) * 1.15) - 6.4) < 0.7, -1.2, 0.3)); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 8) * 1.15) - 3.0, np.abs(z - 3.0) - 1.2), BLACK_IRON, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 7.0) - 3.6) - 0.85, np.abs(y + 7.6) - 0.8), BLACK_IRON, lambda x, y, z, n: 1.0)
    for k in range(6): c = (3.4 + 1.9 * k, -5.6 + 0.9 * k + 0.8 * np.sin(k), 1.0); v.add(lambda x, y, z, c=c, k=k: np.maximum(np.abs(np.hypot((x - c[0]) / (1.3 if k % 2 else 0.9), y - c[1]) - 1.2) - 0.5, np.abs(z - 1.0) - 0.5), BLACK_IRON, lambda x, y, z, n: 1.2)
    return v.picture(w=34, back=18, front=4, high=12)


def bundle(k=0):
    """Something wound in grey thread, hung up by a rope of it: a chest by its corners, somebody by their boots, or who knows."""
    WEB = ramp("#3c3a4c", "#5e5c70", "#858396", "#aaa9b6", "#cccbd0", "#e8e6e4", "#ffffff"); v = Thing(); w, d, h_, up = ((6.6, 5.6, 11.0, 15.0), (9.6, 7.0, 7.6, 12.0), (5.6, 5.0, 8.4, 17.0), (8.0, 6.6, 9.4, 13.0))[k % 4]
    shape = lambda x, y, z: pad(x, y, z, (0, -6, up), (w, d, h_), 2.1 if k % 4 != 1 else 3.4)
    wound = lambda x, y, z, n: np.where(np.mod((z + 60) * 0.92 + 0.34 * x, 3.1) < 0.7, -1.2, np.where(np.mod((z + 60) * 0.8 - 0.42 * x, 4.3) < 0.6, 0.9, 0.0))
    v.add(lambda x, y, z: shape(x, y, z) - 0.4 * (field(x + 40, y - z + 60, 3.0, k) - 0.5), WEB, wound); v.add(lambda x, y, z: np.maximum(np.hypot(x - 0.3 * np.sin(z * 0.2), y + 6) - 0.7 - 2.2 * np.exp(-(z - up - h_ + 1.0) / 2.4), up + h_ - 2.5 - z), WEB, lambda x, y, z, n: 0.3 - 0.05 * (z - up - h_))
    if k % 4 == 0:
        for e in (-1, 1): v.add(lambda x, y, z, e=e: pad(x, y, z, (e * 2.4, -4.6, up - h_ - 0.4), (2.0, 3.0, 2.0), 2.2), BARK, lambda x, y, z, n: 0.4)
    if k % 4 == 1: v.add(lambda x, y, z: np.maximum(shape(x, y, z) - 0.3, np.maximum(np.abs(x + 2.4) - 2.6, np.abs(z - up + 2.0) - 2.4)), BRASS, lambda x, y, z, n: 0.4)
    if k % 4 == 2: v.add(lambda x, y, z: np.maximum(np.hypot(np.abs(x) - 1.9, (z - up - 1.6) * 0.9) - 0.95, np.abs(y - 0.0) - 6), GLOWCAP, lambda x, y, z, n: 2.0)
    return v.picture(w=24, back=13, front=3, high=int(up + h_ + 22))


JELLY = ramp("#0c3a4a", "#12586a", "#1c7f8c", "#34a8a6", "#66d0ba", "#a8efd2", "#eafff2")
BLADE = ramp("#2c3044", "#454c60", "#667084", "#8e9aaa", "#b8c4cc", "#dee8ea", "#ffffff")


def swallower(t=0.0, high=1.0, awake=False):
    """A slime as broad as five people that has had a chest for supper, and a sword, a boot, a fish and whoever wore the boot: one sees them hang in it. t: where it is in a breath, 0 to 1."""
    b = np.sin(2 * np.pi * t); w_, h_ = 38 + 1.2 * b, (37 - 1.6 * b) * high; y0 = -22; size = dict(w=92, back=46, front=8, high=46)
    v = Thing(); lift = 1.4 * b
    chest = lambda x, y, z: ((x + 9) * 0.96 + (z - 17 - lift) * 0.28, y - y0 - 4, -(x + 9) * 0.28 + (z - 17 - lift) * 0.96)
    def box_(x, y, z): X, Y, Z = chest(x, y, z); return np.maximum(np.maximum(np.abs(X) - 10.5, np.abs(Y) - 6.5), np.maximum(-Z - 6.4, Z - 2.0))
    def lid(x, y, z): X, Y, Z = chest(x, y, z); return np.maximum(np.maximum(np.abs(X) - 11.0, np.abs(Y) - 7.0), np.maximum(1.8 - Z, Z - 7.4 + 0.06 * Y ** 2))
    v.add(box_, TIMBER, lambda x, y, z, n: np.where(np.mod(chest(x, y, z)[2] + 40, 3.6) < 0.7, -1.2, 0.2)); v.add(lid, TIMBER, lambda x, y, z, n: 0.9)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.minimum(box_(x, y, z), lid(x, y, z)) - 0.6, np.abs(chest(x, y, z)[0] - e * 7.4) - 1.4), BRASS, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.hypot(chest(x, y, z)[0], chest(x, y, z)[2] - 1.6) - 2.3, np.abs(chest(x, y, z)[1] - 7.0) - 1.2), BRASS, lambda x, y, z, n: 1.2)
    # a sword, a skull, a boot, a fish's bones, coins
    v.add(lambda x, y, z: np.maximum(rod(x, y, z, (10, y0 + 6, 9 + lift), (19, y0 + 6, 28 + lift), 1.3), np.abs(y - y0 - 6) - 0.7), BLADE, lambda x, y, z, n: 0.8); v.add(lambda x, y, z: rod(x, y, z, (6.6, y0 + 6, 11.2 + lift), (13.6, y0 + 6, 7.8 + lift), 1.0), BRASS, lambda x, y, z, n: 0.6); v.add(lambda x, y, z: rod(x, y, z, (9.6, y0 + 6, 8 + lift), (8.0, y0 + 6, 4.6 + lift), 1.1), BLOOD, lambda x, y, z, n: 0.6)
    k = (22.5, y0 + 5, 14.5 - lift); v.add(lambda x, y, z: np.minimum(pad(x, y, z, k, (4.4, 3.6, 4.0), 2.1), pad(x, y, z, (k[0], k[1] + 0.8, k[2] - 3.8), (2.8, 2.4, 1.8), 2.4)), BONE, lambda x, y, z, n: np.where((np.hypot(np.abs(x - k[0]) - 1.7, z - k[2] + 0.4) < 1.25) & (y > k[1]), -5.0, 0.5))
    q = (-25.0, y0 + 5, 11.0 - lift); v.add(lambda x, y, z: np.minimum(pad(x, y, z, q, (2.6, 2.6, 4.2), 2.4), pad(x, y, z, (q[0] + 2.0, q[1], q[2] - 3.4), (4.4, 2.6, 1.9), 2.4)), P.BARK, lambda x, y, z, n: np.where(z > q[2] + 2.6, 1.4, 0.4))
    for j, (a, up) in enumerate(((-2, 7), (3.4, 5.4), (-15, 5.6), (17, 6.2), (-20, 24), (1, 29), (12, 31))): v.add(lambda x, y, z, a=a, up=up: np.maximum(np.hypot(x - a, z - up - lift * (1 if j % 2 else -1)) - 1.7, np.abs(y - y0 - 7) - 0.8), GOLD, lambda x, y, z, n: 1.2)
    f = (-13.0, y0 + 6, 29.5 + lift * 0.6); v.add(lambda x, y, z: np.minimum(rod(x, y, z, (f[0] - 6, f[1], f[2] - 1), (f[0] + 5, f[1], f[2] + 1), 0.7), np.minimum(np.maximum(np.abs(np.mod(x - f[0] + 40, 2.6) - 1.3) - 0.5, np.maximum(np.abs(z - f[2] - 0.17 * (x - f[0])) - 2.4 + 0.24 * np.abs(x - f[0]), np.maximum(np.abs(x - f[0]) - 4.4, np.abs(y - f[1]) - 0.7))), pad(x, y, z, (f[0] + 6.4, f[1], f[2] + 1.2), (2.2, 1.6, 1.9), 2.2))), BONE, lambda x, y, z, n: 0.4)
    inner = v.picture(**size)
    j = Thing(); skirt = lambda x, y, z: pad(x, y, z, (0, y0, 0), (w_ + 3.4 + 0.9 * np.sin(np.arctan2(y - y0, x) * 7), 22, 5.0), 2.3)
    j.add(lambda x, y, z: np.minimum(pad(x, y, z, (0, y0, 0), (w_, 20.5, h_), 2.25), skirt(x, y, z)), JELLY, lambda x, y, z, n: -0.7); s_ = j.picture(**size)
    on, tone = s_.on, s_.value; H, W = on.shape; edge = np.zeros_like(on)
    P1 = np.pad(on, 1); edge = on & ~(P1[:-2, 1:-1] & P1[2:, 1:-1] & P1[1:-1, :-2] & P1[1:-1, 2:]); P2 = np.pad(on & ~edge, 1); second = on & ~edge & ~(P2[:-2, 1:-1] & P2[2:, 1:-1] & P2[1:-1, :-2] & P2[1:-1, 2:])
    base = s_.rgb.copy(); rows, cols = np.mgrid[0:H, 0:W]; X, Y = cols - s_.ox + 0.5, rows - s_.oy + 0.5
    see = on & inner.on; depth = np.clip(1 - np.hypot(X / w_, (Y + 22) / 34), 0, 1); mix = np.where(see, 0.74 + 0.10 * depth, 0)[..., None]; rgb = base * (1 - mix) + inner.rgb * mix
    rgb = np.where((see & ~edge)[..., None], np.clip(rgb * np.array([1.0, 1.06, 1.0]) + np.array([4, 8, 8]), 0, 255), rgb)
    rgb[edge] = JELLY[1]; low = edge & (Y < -20) & (X < 10); rgb[low] = JELLY[4]; rgb[second & (X > 6) & (Y > -34)] = JELLY[4]
    arc = np.hypot(X / (w_ - 7), (Y + 24) / (h_ - 4)); ang = np.degrees(np.arctan2(-(Y + 24), X)); gloss = on & (np.abs(arc - 1.0) < 0.055) & (ang > 112) & (ang < 138); rgb[gloss] = JELLY[6]; gloss = on & (np.abs(arc - 1.0) < 0.05) & (ang > 144) & (ang < 150); rgb[gloss] = JELLY[6]; gloss = on & (np.abs(arc - 1.0) < 0.04) & (ang > 98) & (ang < 105); rgb[gloss] = JELLY[5]
    for a, r_, c in ((-30, -10, 1.6), (30, -20, 1.9), (24, -31, 1.3), (-31, -24, 1.2), (6, -12, 1.3)): m = on & (np.abs(np.hypot(X - a, Y - r_ - 2.0 * b) - c) < 0.55); rgb[m] = JELLY[5]
    eyes = tuple(tuple((c + d, r) for d, r in ((-3, -11), (-2, -10), (-1, -9), (0, -9), (1, -10), (2, -11))) for c in (-9, 10)) if not awake else tuple(tuple((c + d, r) for d in (-1, 0, 1) for r in (-13, -12, -11, -10)) for c in (-9, 10))
    for eye in eyes:
        for a, r_ in eye: rgb[s_.oy + r_ - 1, s_.ox + a] = (12, 40, 56)
    if awake:
        for a in (-10, 9): rgb[s_.oy - 14, s_.ox + a] = (255, 255, 255)
    s_.rgb = rgb; s_.shines = on & ((tone > 2.4) | edge); return s_


def old_shell(step=0.0, up=7.0):
    """The old shell, up on its feet: the hill one has walked past, with moss and glowcaps on it, and under its edge four legs like tree stumps and a head that has not been out for a hundred years. step: where it is in its walk."""
    SKIN = ramp("#1e2020", "#34382e", "#525a42", "#76805a", "#9ea678", "#c6caa0", "#ecead0"); v = Thing(); f = 2 * np.pi * step
    dome = lambda x, y, z: pad(x, y, z, (0, -16, 3 + up), (28, 17, 25), 2.25)
    def plates(x, y, z, n):
        a, b = x / 9.6, (y - (z - up) * 0.55 + 40) / 8.2; j = np.floor(b); u, w = np.mod(a + 0.5 * np.mod(j, 2), 1) - 0.5, np.mod(b, 1) - 0.5; edge = np.maximum(np.abs(u) * 9.6 - 3.9, np.abs(w) * 8.2 - 3.1)
        moss = (field(x + 40, y - z + up + 60, 6.0, 9) + 0.030 * (z - up - 12)) > 0.62; return np.where(moss, np.where(edge > 0, -0.8, 0.0) + 0.7 * (specks(np.round(x + 60).astype(int), np.round(y - z + up + 80).astype(int), 7) > 0.86), np.where(edge > 0, -1.5, np.where(edge < -2.4, 0.4, 0.0))), np.where(moss, 0, -1)
    v.more = [MOSS_]; v.add(lambda x, y, z: np.maximum(dome(x, y, z), up + 0.6 - z), P.SHELL, plates); v.add(lambda x, y, z: np.maximum(np.maximum(dome(x, y, z) - 1.2, np.abs(z - up - 2.2) - 1.8), -99), P.SHELL, lambda x, y, z, n: 0.9)
    for (a, b, k) in ((-19, -7, 0), (19, -7, 1), (-20, -24, 1), (20, -24, 0)):
        l = 2.4 * max(0.0, np.sin(f + np.pi * k)); d = 2.6 * np.cos(f + np.pi * k); v.add(lambda x, y, z, a=a, b=b, l=l, d=d: np.maximum(np.hypot(x - a, (y - b - d * np.clip(1 - z / up, 0, 1)) * 1.05) - 5.4 - 0.9 * np.exp(-np.maximum(z - l, 0) / 1.6), np.maximum(l - z, z - up - 5)), SKIN, lambda x, y, z, n, l=l: np.where(z - l < 1.5, 1.0, np.where(np.mod(z + 0.2 * x, 2.8) < 0.7, -0.9, 0.0)))
    h_ = (0, 1.4, up + 4.0 + 0.7 * np.sin(2 * f)); v.add(lambda x, y, z: rod(x, y, z, (0, -7, up + 2), (0, 0, h_[2] - 1), 4.6), SKIN, lambda x, y, z, n: np.where(np.mod(y + 40, 2.6) < 0.7, -1.0, -0.4)); v.add(lambda x, y, z: pad(x, y, z, h_, (6.6, 5.6, 5.0), 2.3), SKIN, lambda x, y, z, n: np.where((z < h_[2] - 1.6) & (z > h_[2] - 2.4), -1.6, 0.2))
    for e in (-1, 1): v.add(lambda x, y, z, e=e: ball(x, y, z, (e * 3.7, h_[1] + 3.6, h_[2] + 1.6), 1.7), SKIN, lambda x, y, z, n: 0.9); v.add(lambda x, y, z, e=e: ball(x, y, z, (e * 3.7, h_[1] + 4.7, h_[2] + 1.6), 1.15), GLOWCAP, lambda x, y, z, n: 1.6)
    v.add(lambda x, y, z: pad(x, y, z, (0, h_[1] + 3.4, h_[2] - 4.4), (3.4, 2.0, 2.6), 2.1), MOSS_, lambda x, y, z, n: 0.2)
    for (a, b, r) in ((-12, -15, 4.0), (-6.5, -20, 3.0), (13, -18, 3.4), (18.5, -12, 2.6)):
        top = up + 3 + 25 * np.sqrt(max(0, 1 - (a / 28) ** 2 - ((b + 16) / 17) ** 2)); v.add(lambda x, y, z, a=a, b=b, r=r, top=top: rod(x, y, z, (a, b, top - 1), (a, b, top + r * 1.1), r * 0.32), P.STALK, lambda x, y, z, n: 0.8); v.add(lambda x, y, z, a=a, b=b, r=r, top=top: np.maximum(pad(x, y, z, (a, b, top + r * 1.1), (r, r * 0.8, r * 0.8), 2.1), top + r * 0.8 - z), GLOWCAP, lambda x, y, z, n: 0.8)
    return v.picture(w=66, back=38, front=12, high=int(38 + up))


def rubble(k=0):
    """Rock that has just come down: three blocks and dust."""
    v = Thing()
    for i, (a, b, up, r, d, h_) in enumerate(((-3.0, -7.0, 3.6, 6.4, 5.0, 5.4), (4.6, -4.4, 2.6, 4.6, 3.8, 3.8), (3.4, -10.4, 3.2, 5.0, 4.0, 5.0), (-6.4, -2.6, 1.6, 2.8, 2.4, 2.2))): v.add(lambda x, y, z, c=(a, b, up), r=(r, d, h_), i=i: stone(x, y, z, c, r, 41 + i + 7 * k), SLATE_, lambda x, y, z, n, i=i: 0.3 * (i % 3 - 1))
    return v.picture(w=24, back=16, front=3, high=13)


VIOLET = ramp("#241440", "#44246c", "#6c3ca0", "#9a62d0", "#c694f0", "#ead0ff", "#ffffff")


def light_heap():
    """Everything that ever shone, in one heap: torches, lamps, candles, stones with a light in them, and at the top of it a star that somebody has lost."""
    v = Thing(); JUNK = ramp("#1c1418", "#362420", "#583a2a", "#7c5636", "#a27a48", "#caa468", "#efd6a0")
    v.add(lambda x, y, z: pad(x, y, z, (0, -14, 0), (25, 13.5, 12.5), 2.1) - 1.4 * (field(x + 40, y - z + 60, 3.2, 3) - 0.5), JUNK, lambda x, y, z, n: np.where(specks(np.round(x * 0.7 + 60).astype(int), np.round((y - z) * 0.7 + 80).astype(int), 7) > 0.72, 1.5, -0.3))
    flame = lambda c, r, up: (lambda x, y, z: np.maximum(np.hypot(x - c[0] - 0.8 * np.sin((z - c[2]) * 0.6 + c[0]), y - c[1]) - r * np.clip(1.08 - (np.clip(z - c[2], 0, None) / up) ** 1.4, 0, 1) * np.clip((z - c[2] + 1.6) / 2.0, 0.2, 1), c[2] - 1.2 - z))
    for (a, b, z0, da, dz) in ((-20, -8, 3, -4.0, 9), (-13, -5, 3, -2.6, 9.5), (13.5, -5.4, 3, 3.0, 9), (20.5, -9, 3, 4.4, 8), (-10, -14, 10, -3.4, 9.5), (9.6, -15, 10, 3.4, 10), (-3, -6, 7, -1.0, 9)):
        e = (a + da, b + 0.8, z0 + dz); v.add(lambda x, y, z, a=a, b=b, z0=z0, e=e: rod(x, y, z, (a, b, z0), e, 1.05), TIMBER, lambda x, y, z, n: 0.3); v.add(lambda x, y, z, e=e: ball(x, y, z, e, 1.6), P.CHAR, lambda x, y, z, n: 0.0); v.add(flame((e[0], e[1], e[2] + 1.4), 2.5, 8.0), FLAME, lambda x, y, z, n, e=e: 1.2 - 0.30 * (z - e[2] - 1))
    for (a, b, up) in ((-17.5, -12, 7.4), (17, -13, 7.4), (3.4, -5.4, 8.2)):
        v.add(lambda x, y, z, a=a, b=b, up=up: pad(x, y, z, (a, b, up + 3.4), (2.8, 2.6, 3.6), 2.2), FLAME, lambda x, y, z, n: 1.4)
        for t in np.radians((45, 135, 225, 315)): v.add(lambda x, y, z, a=a, b=b, up=up, t=t: rod(x, y, z, (a + 3.0 * np.cos(t), b + 2.8 * np.sin(t), up), (a + 2.6 * np.cos(t), b + 2.4 * np.sin(t), up + 7), 0.55), BRASS, lambda x, y, z, n: 0.2)
        v.add(lambda x, y, z, a=a, b=b, up=up: np.maximum(np.hypot(x - a, y - b) - 3.6 + 0.55 * np.clip(z - up - 7, 0, 9), np.maximum(up + 6.6 - z, z - up - 11.4)), BRASS, lambda x, y, z, n: 0.2)
    for (a, b, up, h_) in ((-7.5, -3.6, 3.4, 6), (8.2, -3.2, 3.2, 5), (-24, -6, 0.6, 5.4), (25, -6, 0.6, 6.4), (-1.0, -2.4, 1.8, 4.4)):
        v.add(lambda x, y, z, a=a, b=b, up=up, h_=h_: np.maximum(np.hypot(x - a, y - b) - 1.4 - 0.8 * np.exp(-np.maximum(z - up, 0) / 0.9), np.maximum(up - 1 - z, z - up - h_)), WAX, lambda x, y, z, n: 0.4); v.add(flame((a, b, up + h_ + 0.6), 1.3, 4.0), FLAME, lambda x, y, z, n: 1.6)
    for (a, b, up, t, l) in ((-14.0, -10.5, 10.4, GLOWCAP, 5.4), (14.4, -10.4, 10.0, VIOLET, 5.2), (6.0, -9.6, 12.2, GLOWCAP, 4.2), (-6.4, -9.8, 12.0, VIOLET, 3.8)): v.add(lambda x, y, z, a=a, b=b, up=up, l=l: (np.maximum(np.abs(x - a - 0.2 * (z - up)) * 1.2 + np.abs(y - b) * 0.8 + np.abs(z - up) * 0.55 - l * 0.62, -99)) * 0.62, t, lambda x, y, z, n: 1.0)
    def star(x, y, z): X, Z = x - 0.4, z - 23.5; r, t = np.hypot(X, Z), np.arctan2(X, Z); return np.maximum((r - 6.6 * (0.62 + 0.38 * np.cos(5 * t))) * 0.6, np.abs(y + 13.5) - 1.6)
    v.add(star, FLAME, lambda x, y, z, n: 2.2 + 1.2 * np.exp(-((np.hypot(x - 0.4, z - 23.5) / 2.6) ** 2)))
    return v.picture(w=66, back=30, front=4, high=34)


def web(k=0):
    """A web across the ground or in a corner, flat: threads and rings of threads."""
    from solid import Sheet
    s = Sheet(66, 44, 33, 22); WEB = ((96, 94, 112), (150, 148, 164), (202, 200, 208)); cx, cy = ((0, 0), (-28, -18))[k % 2]; rng = np.random.default_rng(k + 2); on = np.zeros((44, 66), bool)
    def dot(x, y, c):
        i, j = int(round(x)) + 33, int(round(y)) + 22
        if 0 <= i < 66 and 0 <= j < 44: s.rgb[j, i] = c; s.on[j, i] = True
    arms = np.linspace(0, 2 * np.pi, 11)[:-1] + rng.uniform(-0.12, 0.12, 10); far = rng.uniform(0.86, 1.0, 10)
    for q in range(1, 6):
        r = q / 5.4
        for i in range(10):
            a, b = arms[i], arms[(i + 1) % 10] + (2 * np.pi if i == 9 else 0); fa, fb = far[i], far[(i + 1) % 10]
            for t in np.linspace(0, 1, 40): m = (1 - t) * a + t * b; sag = 1 - 0.16 * np.sin(np.pi * t); R = ((1 - t) * fa + t * fb) * r * sag; dot(cx + 31 * R * np.cos(m), cy + 20 * R * np.sin(m), WEB[0] if (i + q) % 3 else WEB[1])
    for i in range(10):
        for t in np.linspace(0, 1, 60): dot(cx + 32 * far[i] * t * np.cos(arms[i]), cy + 21 * far[i] * t * np.sin(arms[i]), WEB[1] if i % 2 else WEB[2])
    s.ramps = []; s.kind = np.zeros((44, 66), int); s.tone = np.zeros((44, 66), int); s.cast = None; s.glow = None; return s


PAPER = dict(gold=ramp("#8a4410", "#c87820", "#f4aa38", "#ffd468", "#ffeea4", "#fffbd8", "#ffffff"), red=ramp("#6a1420", "#a82a30", "#e0503c", "#fc8450", "#ffba7c", "#ffe4b8", "#ffffff"), blue=ramp("#0e4660", "#187690", "#2ea8b0", "#62d6ca", "#a4f2e0", "#dcfff4", "#ffffff"), rose=ramp("#6a1c4c", "#a83a74", "#e0689a", "#fc9cb8", "#ffc8d2", "#ffe8ea", "#ffffff"))


def paper_lamp(v, c, r, tones, low=0.0):
    """A paper lantern hung in the air: ribs round it, a cap and a foot of wood."""
    a, b, z0 = c; v.add(lambda x, y, z: pad(x, y, z, c, (r, r * 0.92, r * 1.02), 2.15), tones, lambda x, y, z, n: np.where(np.mod(z - z0 + 40, 2.3) < 0.6, 0.2, 1.4) + 0.8 * np.exp(-(((x - a) / (r * 0.6)) ** 2 + ((z - z0) / (r * 0.6)) ** 2)) - 0.4)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.hypot(x - a, y - b) - r * 0.45, np.abs(z - z0 - e * r) - 0.6), TIMBER, lambda x, y, z, n: 0.2)


def lamp_pole(k=0):
    """A pole of the night market with paper lanterns on it, no two the same."""
    v = Thing(); v.add(lambda x, y, z: rod(x, y, z, (0, -2, 0), (0, -2, 41), 1.15), TIMBER, lambda x, y, z, n: 0.2); v.add(lambda x, y, z: rod(x, y, z, (-9, -2, 38.5), (9, -2, 38.5), 0.85), TIMBER, lambda x, y, z, n: 0.4); v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 2) - 3.2, np.abs(z - 1.2) - 1.2), STONE, lambda x, y, z, n: 0.2)
    a, b = (("gold", "red"), ("blue", "gold"), ("rose", "blue"), ("red", "rose"))[k % 4]
    for e, t, up in ((-1, a, 30.5), (1, b, 28.0)): v.add(lambda x, y, z, e=e, up=up: rod(x, y, z, (e * 8, -2, 38), (e * 8, -2, up + 4), 0.35), P.CHAR, lambda x, y, z, n: 0.6); paper_lamp(v, (e * 8, -1.6, up), 4.6, PAPER[t])
    return v.picture(w=30, back=6, front=3, high=43)


def garland(wide=64, k=0):
    """A line hung between two poles, small paper lanterns along it."""
    v = Thing(); sag = lambda x: 7.0 * (1 - (2 * x / wide) ** 2); up = 12.0
    v.add(lambda x, y, z: np.maximum(np.hypot(y, z - up + sag(x)) - 0.42, np.abs(x) - wide / 2), P.CHAR, lambda x, y, z, n: 1.0); names = ("gold", "red", "blue", "rose"); n_ = wide // 13
    for q in range(n_): x0 = (q - (n_ - 1) / 2) * 13.0; paper_lamp(v, (x0, 0.3, up - sag(x0) - 4.2), 3.0, PAPER[names[(q + k) % 4]])
    return v.picture(w=wide + 4, back=4, front=4, high=16)


def dice_crate():
    """A crate they play on: two dice, a heap of coins, a mug."""
    v = Thing(); a = 8.0; v.add(lambda x, y, z: box(x, y, z, -a, a, -14.0, -1.2, 0, 9.4, 0.5), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.7, np.where(np.mod(y + 0.4, 3.4) < 0.6, -1.5, 0.2), np.where(np.mod(z, 3.3) < 0.6, -1.3, -0.3)))
    for (p, q, t) in ((-3.0, -7.0, BONE), (1.0, -5.0, BONE)): v.add(lambda x, y, z, p=p, q=q: box(x, y, z, p - 1.4, p + 1.4, q - 1.4, q + 1.4, 9.2, 12.0, 0.4), t, lambda x, y, z, n, p=p, q=q: np.where(np.hypot(x - p, y - q) + np.abs(z - 12) < 0.8, -4.0, 0.8))
    for (p, q, u) in ((4.6, -9.6, 0), (5.4, -7.8, 0), (3.8, -8.4, 1), (4.8, -8.8, 2), (-5.4, -10.8, 0)): v.add(lambda x, y, z, p=p, q=q, u=u: np.maximum(np.hypot(x - p, y - q) - 1.5, np.abs(z - 9.9 - u) - 0.5), GOLD, lambda x, y, z, n: 0.7)
    v.add(lambda x, y, z: np.maximum(np.maximum(np.hypot(x + 5.6, y + 4.6) - 2.1, np.abs(z - 11.6) - 2.4), -np.maximum(np.hypot(x + 5.6, y + 4.6) - 1.4, 12.4 - z)), CLAY, lambda x, y, z, n: 0.4)
    return v.picture(w=22, back=16, front=3, high=16)


def bones(k=0):
    """What is left of somebody: ribs, a skull, a long bone or two."""
    v = Thing()
    if k == 0:
        for i in range(4): x0 = -2.0 + 3.2 * i; v.add(lambda x, y, z, x0=x0: np.maximum(np.abs(np.hypot(y + 5, z - 0.4) - 4.6) - 0.7, np.maximum(np.abs(x - x0) - 0.7, -z)), BONE, lambda x, y, z, n: 0.2)
        v.add(lambda x, y, z: rod(x, y, z, (-4, -5, 0.8), (10, -5, 0.8), 0.9), BONE, lambda x, y, z, n: 0.0)
    v.add(lambda x, y, z: pad(x, y, z, (-8.4, -4.4, 3.2), (3.6, 3.2, 3.3), 2.1), BONE, lambda x, y, z, n: np.where((np.hypot(np.abs(x + 8.4) - 1.5, z - 3.2) < 1.35) & (y > -5), -5.0, 0.4)); v.add(lambda x, y, z: rod(x, y, z, (2, 0.4, 0.8), (9, -1.4, 0.8), 0.8), BONE, lambda x, y, z, n: 0.3)
    return v.picture(w=30, back=12, front=4, high=8)


def rosette(lit=(0, 1, 4)):
    """What is cut into the floor of the place of five fires: a ring, a round about each fire and a channel from it to the middle; where a fire burns, it runs along its channel."""
    from solid import Sheet
    W_, H_ = 236, 172; s = Sheet(W_, H_, W_ // 2, H_ // 2); yy, xx = np.mgrid[0:H_, 0:W_]; X, Y = xx - W_ / 2 + 0.5, (yy - H_ / 2 + 0.5) / 0.74; r = np.hypot(X, Y); on = np.abs(r - 112) < 1.5; on |= np.abs(r - 106) < 0.8; on |= np.abs(r - 27) < 1.4; on |= np.abs(r - 32) < 0.8; rgb = np.zeros((H_, W_, 3)); rgb[:] = (58, 62, 78); glow = np.zeros_like(on)
    for k in range(5):
        a = 2 * np.pi * k / 5; along = X * np.sin(a) - Y * np.cos(a); off = np.abs(X * np.cos(a) + Y * np.sin(a)); way = (off < 2.4) & (along > 28) & (along < 88); edge = way & (off > 1.3); hot = way & ~edge; d = np.hypot(X - 97 * np.sin(a), Y + 97 * np.cos(a)); round_ = np.abs(d - 14) < 1.3; on |= way | round_; rgb[edge | round_] = (58, 62, 78)
        if k in lit: rgb[hot] = np.where((np.mod(along + 40, 7) < 3.5)[..., None], np.array([255, 206, 96]), np.array([250, 150, 54]))[hot]; glow |= hot; rgb[round_] = (214, 128, 60)
        else: rgb[hot] = (34, 36, 50)
    s.on[:] = on; s.rgb[:] = rgb; s.ramps = []; s.kind = np.zeros((H_, W_), int); s.tone = np.zeros((H_, W_), int); s.lit = glow; s.cast = None; s.glow = None; return s


def dust(k=0):
    """Dust where a rock has come down, for a picture that holds still."""
    v = Thing(); D = ramp("#3a3640", "#5a5460", "#7e7680", "#a29a9e", "#c4bcba", "#e2dad2", "#f8f2e6")
    for i, (a, b, up, r) in enumerate(((-10, -3, 3, 4.0), (-4, -1, 2.4, 3.4), (3, -2, 3.4, 4.2), (10, -3, 2.6, 3.6), (0, -5, 6.4, 3.4), (-13.6, -4, 6, 2.0), (13.6, -4, 6.6, 1.8))): v.add(lambda x, y, z, a=a, b=b, up=up, r=r: ball(x, y, z, (a, b, up), r), D, lambda x, y, z, n: 0.4)
    return v.picture(w=36, back=9, front=4, high=11)


def tok():
    """Three knocks, seen: arcs that go out from where somebody strikes the rock."""
    from solid import Sheet
    s = Sheet(40, 40, 20, 20); yy, xx = np.mgrid[0:40, 0:40]; X, Y = xx - 34.5, yy - 19.5; r, t = np.hypot(X, Y), np.degrees(np.arctan2(Y, -X)); on = np.zeros((40, 40), bool)
    for q in (8, 15, 22): on |= (np.abs(r - q) < 1.0) & (np.abs(t) < 34 + q)
    s.on[:] = on; s.rgb[:] = np.where((r < 11)[..., None], np.array([255, 236, 176]), np.where((r < 18)[..., None], np.array([240, 196, 116]), np.array([190, 138, 84]))); s.ramps = []; s.kind = np.zeros((40, 40), int); s.tone = np.zeros((40, 40), int); s.lit = on; s.cast = None; s.glow = None; return s


def hand_lamp(iron=None):
    """A pedlar's lamp set down on the ground, still burning; in gold it is the lantern of yesterday, carried."""
    iron = BLACK_IRON if iron is None else iron
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 4) - 3.8, np.abs(z - 0.9) - 0.9), iron, lambda x, y, z, n: 0.6); v.add(lambda x, y, z: pad(x, y, z, (0, -4, 5.6), (2.9, 2.8, 4.0), 2.2), FLAME, lambda x, y, z, n: 1.2)
    for a in np.radians((45, 135, 225, 315)): v.add(lambda x, y, z, a=a: rod(x, y, z, (3.3 * np.cos(a), -4 + 3.1 * np.sin(a), 1), (2.8 * np.cos(a), -4 + 2.6 * np.sin(a), 10), 0.55), iron, lambda x, y, z, n: 0.8)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, y + 4) - 3.9 + 0.7 * np.clip(z - 9.6, 0, 9), np.maximum(9.4 - z, z - 13.6)), iron, lambda x, y, z, n: 0.6); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 15.4) - 1.9) - 0.5, np.abs(y + 4) - 0.6), iron, lambda x, y, z, n: 1.0)
    return v.picture(w=14, back=10, front=3, high=19)


def risen_sword():
    """A sword that has come up out of the well in place of what was thrown in: it hangs in the air, point down, and turns."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x) + 0.4 * np.abs(y) - 1.9 * np.clip((z - 0.0) / 3.4, 0, 1), np.abs(y) - 0.8), z - 17.0), BLADE, lambda x, y, z, n: np.where(x < 0, 2.0, 0.6)); v.add(lambda x, y, z: box(x, y, z, -5.4, 5.4, -1.0, 1.0, 16.4, 18.6, 0.5), GOLD, lambda x, y, z, n: 0.8); v.add(lambda x, y, z: rod(x, y, z, (0, 0, 18), (0, 0, 23), 1.0), P.VIOLET if hasattr(P, "VIOLET") else VIOLET, lambda x, y, z, n: 0.6); v.add(lambda x, y, z: ball(x, y, z, (0, 0, 24.4), 1.8), GOLD, lambda x, y, z, n: 1.2)
    for (a, up) in ((-8.6, 6), (8.2, 12), (-7.4, 19), (7.6, 24), (9.4, 2)): v.add(lambda x, y, z, a=a, up=up: np.maximum(np.abs(x - a) + np.abs(z - up) - 1.5, np.abs(y) - 0.8) * 0.7, GLOWCAP, lambda x, y, z, n: 3.0)
    return v.picture(w=24, back=4, front=3, high=29)


def boot():
    """Somebody's old boot, laid down beside the well for luck."""
    v = Thing(); v.add(lambda x, y, z: np.minimum(pad(x, y, z, (-1.6, -3, 4.8), (2.7, 2.6, 4.6), 2.5), pad(x, y, z, (1.6, -2.6, 1.7), (4.8, 2.7, 1.9), 2.4)), BARK, lambda x, y, z, n: np.where(z > 7.6, 1.4, 0.5)); return v.picture(w=16, back=7, front=3, high=11)


def small_mole():
    """The golden mole, carried off."""
    v = Thing(); g = 0.0; v.add(lambda x, y, z: pad(x, y, z, (0.6, -4, g + 3.4), (5.4, 3.8, 3.4), 2.15), GOLD, lambda x, y, z, n: 0.1); v.add(lambda x, y, z: pad(x, y, z, (-4.2, -2.4, g + 2.6), (2.7, 2.3, 2.3), 2.1), GOLD, lambda x, y, z, n: 0.4); v.add(lambda x, y, z: ball(x, y, z, (-7.4, -1.6, g + 2.2), 0.9), BLOOD, lambda x, y, z, n: 1.0); return v.picture(w=20, back=9, front=3, high=9)


def flat_sheet(w, h, on, rgb, lit=None):
    """A picture that lies flat, from which pixels are there and what they are."""
    from solid import Sheet
    s = Sheet(w, h, w // 2, h // 2); s.on[:] = on; s.rgb[:] = rgb; s.ramps = []; s.kind = np.zeros((h, w), int); s.tone = np.zeros((h, w), int); s.lit = lit; s.cast = None; s.glow = None; return s


def track():
    """Where the snails race: three lanes of sand between ropes, a line to begin at and a chequered one to end at."""
    W_, H_ = 150, 46; yy, xx = np.mgrid[0:H_, 0:W_]; SAND = ramp("#4a3024", "#6e4a34", "#966a48", "#b88c60", "#d2ac7c", "#e8caa0", "#f8e6c8"); t = 3.2 + 1.1 * (field(xx * 1.0, yy * 1.6, 5.0, 3) - 0.5) - 0.8 * (specks(xx // 2, yy // 2, 5) > 0.93); k = np.clip(np.round(t), 0, 6).astype(int); rgb = np.asarray(SAND, float)[k]
    on = (np.abs(yy - H_ / 2 + 0.5) < H_ / 2 - 1.0 - 0.8 * np.sin(xx * 0.21)) & (xx > 1 + (yy % 3)) & (xx < W_ - 2 - (yy % 2))
    for y in (1, 16, 30, 44): m = np.abs(yy - y) < 1; rgb[m] = np.where(((xx + yy) % 5 < 2)[..., None], np.array([150, 104, 66]), np.array([222, 184, 122]))[m]; on |= m & (xx > 1) & (xx < W_ - 2)
    m = np.abs(xx - 14) < 1; rgb[m & on] = (246, 236, 214); m = (xx >= W_ - 22) & (xx < W_ - 16) & (yy > 1) & (yy < 44); rgb[m] = np.where((((xx - (W_ - 22)) // 3 + yy // 3) % 2 == 0)[..., None], np.array([250, 244, 230]), np.array([52, 44, 60]))[m]
    return flat_sheet(W_, H_, on, rgb)


def rug(k=0):
    """A trader's rug, his things laid out on it."""
    W_, H_ = ((64, 38), (72, 40), (56, 36))[k % 3]; yy, xx = np.mgrid[0:H_, 0:W_]; F_, E_, M_ = (((112, 34, 58), (214, 160, 72), (232, 200, 138)), ((38, 66, 104), (196, 208, 214), (96, 178, 178)), ((76, 46, 98), (220, 150, 150), (246, 214, 160)))[k % 3]
    rgb = np.zeros((H_, W_, 3)); rgb[:] = F_; d = np.minimum(np.minimum(xx, W_ - 1 - xx), np.minimum(yy, H_ - 1 - yy)); rgb[(d == 2) | (d == 5)] = E_; rgb[(d > 2) & (d < 5) & ((xx + yy) % 4 < 2)] = M_; c = np.abs(xx - W_ / 2 + 0.5) / 9 + np.abs(yy - H_ / 2 + 0.5) / 6; rgb[(np.mod(xx, 18) == 9) & (d > 7) & (np.mod(yy, 9) == 4)] = M_; rgb[(c < 1.0) & (c > 0.72)] = E_; rgb[c < 0.36] = M_; rgb *= (1 - 0.12 * (np.mod(yy, 2) == 0))[..., None]
    on = np.ones((H_, W_), bool); on[:, [0, W_ - 1]] = (np.arange(H_) % 2 == 0)[:, None]; return flat_sheet(W_, H_, on, rgb)


def cracks(k=0):
    """The floor or a wall giving way: cracks that run together."""
    rng = np.random.default_rng(k + 5); W_, H_ = 70, 40; on = np.zeros((H_, W_), bool); rgb = np.zeros((H_, W_, 3)); rgb[:] = (18, 18, 28)
    def run(x, y, a, n, w):
        for i in range(n):
            x, y = x + np.cos(a), y + 0.7 * np.sin(a); a += rng.uniform(-0.45, 0.45); q, r = int(round(x)), int(round(y))
            for d in range(w):
                if 0 <= q + d < W_ and 0 <= r < H_: on[r, q + d] = True
            if rng.random() < 0.10 and n - i > 8: run(x, y, a + rng.choice((-0.9, 0.9)), (n - i) // 2, max(1, w - 1))
    for j in range(6): run(W_ / 2, H_ / 2, j * 1.05 + rng.uniform(-0.3, 0.3), 30, 2)
    return flat_sheet(W_, H_, on, rgb)


def weed(k=0):
    """Water weed lying where the water was, wet and flat."""
    yy, xx = np.mgrid[0:18, 0:30]; on = np.zeros((18, 30), bool); rgb = np.zeros((18, 30, 3)); T_ = np.asarray(MOSS_, float)
    for j in range(5):
        for t in np.linspace(0, 1, 30): x = 3 + 24 * t; y = 9 + (j - 2) * 2.6 * t + 2.0 * np.sin(t * 7 + j * 1.3 + k); q, r = int(x), int(y); on[r, q] = on[min(17, r + 1), q] = True; rgb[r, q] = T_[4]; rgb[min(17, r + 1), q] = T_[2]
    return flat_sheet(30, 18, on, rgb)


def fish_out():
    """A fish that has had its water taken from under it."""
    SILVER = ramp("#2e4a5c", "#4a7082", "#6e98a4", "#98c0c2", "#c4e2d8", "#eafaf0", "#ffffff"); v = Thing(); v.add(lambda x, y, z: pad(x, y, z, (-1.0, -3, 2.2), (5.4, 2.6, 2.4), 2.0), SILVER, lambda x, y, z, n: np.where(np.hypot(x + 4.4, y + 2.4) < 0.9, -5.0, 0.3)); v.add(lambda x, y, z: np.maximum(np.abs(y + 3) - 0.9 - 0.62 * np.clip(x - 3.6, 0, 4), np.maximum(np.maximum(3.6 - x, x - 7.4), np.abs(z - 1.4) - 0.9)), SILVER, lambda x, y, z, n: -0.8); return v.picture(w=20, back=8, front=3, high=8)


def mossy_chest():
    """A chest that has lain under water: green with weed, a shell on it, its lock grown shut."""
    v = Thing(); a, y0, y1, up = 12.4, -13.6, -1.6, 9.0; w_ = lambda x, y, z: (field(x + 40, y - z + 60, 4.2, 3) + 0.02 * (z - 6)) > 0.56; v.more = [MOSS_]
    v.add(lambda x, y, z: box(x, y, z, -a, a, y0, y1, 0, up, 0.6), TIMBER, lambda x, y, z, n: (np.where(np.mod(z, 3.2) < 0.7, -1.3, -0.4), np.where(w_(x, y, z), 0, -1))); lid = lambda x, y, z: np.maximum(np.maximum(np.abs(x) - a - 0.6, np.abs(y - (y0 + y1) / 2) - 6.6), np.maximum(up - z, z - up - 5.0 + 0.055 * (y - (y0 + y1) / 2) ** 2)); v.add(lid, TIMBER, lambda x, y, z, n: (np.full(np.shape(x), -0.3), np.where(w_(x, y, z), 0, -1)))
    VERD = ramp("#0f2a2c", "#1b4745", "#2c675f", "#47897b", "#70ad9a", "#a5d2be", "#e4f7ea")
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.minimum(lid(x, y, z), box(x, y, z, -a, a, y0, y1, 0, up, 0.6)) - 0.5, np.abs(x - e * 8.4) - 1.5), VERD, lambda x, y, z, n: 0.2)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, z - up) - 2.6, np.abs(y - y1 - 0.6) - 0.9), VERD, lambda x, y, z, n: 1.0); v.add(lambda x, y, z: pad(x, y, z, (5.6, -5.4, up + 5.4), (2.6, 2.2, 1.9), 2.0), BONE, lambda x, y, z, n: np.where(np.mod(np.arctan2(x - 5.6, z - up - 3.6) * 5 + 40, 1) < 0.3, -1.4, 0.4)); return v.picture(w=34, back=20, front=4, high=20)


THINGS = dict(raven_tent=raven_tent, stakes=stakes, stakes2=lambda: stakes(1), stakes3=lambda: stakes(2), cage=cage, cage_front=cage_front, cage_open=lambda: cage_front(True), strongbox=strongbox, strongbox_open=lambda: strongbox(True), banner=banner, bell=bell_post, bell_cut=lambda: bell_post(True), loot=loot,
              brazier=brazier, brazier_out=lambda: brazier(False), sealed=sealed_chest, sealed3=lambda: sealed_chest(3), watcher=watcher, watcher2=lambda: watcher(1), watcher_awake=lambda: watcher(1, True), lantern=old_lantern, plinth=lambda: old_lantern(True), gold_lamp=lambda: hand_lamp(GOLD), well=swap_well,
              door_blue=lone_door, door_fire=lambda: lone_door(EMBER), idol=idol, idol_taken=lambda: idol(True), plug=plug, bundle=bundle, bundle2=lambda: bundle(1), bundle3=lambda: bundle(2), bundle4=lambda: bundle(3),
              swallower=swallower, old_shell=old_shell, rubble=rubble, rubble2=lambda: rubble(1), heap=light_heap, web=web, web2=lambda: web(1),
              pole=lamp_pole, pole2=lambda: lamp_pole(1), pole3=lambda: lamp_pole(2), pole4=lambda: lamp_pole(3), garland=garland, garland2=lambda: garland(80, 2), dice=dice_crate, bones=bones, skull=lambda: bones(1), rosette=rosette, dust=dust, tok=tok, hand_lamp=hand_lamp, risen=risen_sword, boot=boot, mole=small_mole,
              track=track, rug=rug, rug2=lambda: rug(1), rug3=lambda: rug(2), cracks=cracks, cracks2=lambda: cracks(3), weed=weed, weed2=lambda: weed(2), fish_out=fish_out, mossy_chest=mossy_chest)


def shown(names, path, across=6, k=8, w=62, h=66):
    """Some of them side by side, on two floors."""
    import home
    from PIL import Image
    s = [THINGS[n]() for n in names]; rows = [home.laid(s[i:i + across], w, h, k, (120, 78, 58), 12) for i in range(0, len(s), across)]; wide = max(r.shape[1] for r in rows)
    Image.fromarray(np.concatenate([np.pad(r, ((0, 0), (0, wide - r.shape[1]), (0, 0))) for r in rows], 0)).save(path)


if __name__ == "__main__":
    P.THINGS = THINGS; P.SHINE = [(t, 2) for t in PAPER.values()] + [(VIOLET, 4)]
    if sys.argv[1] == "export": P.export(sys.argv[2], sys.argv[3:]); sys.exit()
    shown(sys.argv[2:] or list(THINGS), sys.argv[1])
