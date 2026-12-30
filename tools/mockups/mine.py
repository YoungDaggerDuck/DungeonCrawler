#!/usr/bin/env python3
"""
What is in an old mine (milestone 29, decision 0214): rails that join whichever way they run, a cart from every side it can be seen from, props under the roof with a jar of glowcap dust hung from each, crates, and what is left of the work.
The look is smallplaces.py's (picture 113, which the owner chose); here each is in every way the game needs it. export_mine.py writes them out.

    python3 -W ignore tools/mockups/mine.py out.png [names]
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import BARK, CUT, STRAW, Thing, ball, box, log, pad, rod  # noqa: E402
from block import ramp  # noqa: E402
from chests import IRON  # noqa: E402
from sites import lit_only  # noqa: E402
from smallplaces import COPPER, GLOWCAP, STONE, TIMBER, crate  # noqa: E402

RUST = ramp("#1a1218", "#33222a", "#553a3c", "#7c5a54", "#a78678", "#cfb8a4", "#f2e6d2")
GLASS = ramp("#16323c", "#1f4a56", "#2e6872", "#478a90", "#73b0b0", "#aed6d0", "#eafaf2")
LITGLASS = ramp("#1c6a78", "#2a98a0", "#4cc8c4", "#7ce8d8", "#b0f8e8", "#dcfff4", "#ffffff")
LAMPDIM = ramp("#11222a", "#183039", "#22434c", "#305a60", "#487678", "#6c9896", "#a2c0ba")
ROPE = ramp("#2a1c18", "#46301f", "#6a4a2c", "#90693e", "#b88c56", "#d8b27a", "#f2d8a8")
COAL = ramp("#0e0c14", "#1a1820", "#292631", "#3b3745", "#565162", "#7c7688", "#aca6b4")
IRONORE = ramp("#2a1c1c", "#4c2e26", "#74442e", "#a0623e", "#c88a5c", "#e8b88a", "#fce6c8")


# ---- rails: a tile of them, flat, seen from above ----

SHAPES = ("across", "down", "south-west", "south-east", "north-west", "north-east")


def rail(shape="across", worn=0):
    """A length of rail, a tile of it: sleepers of old wood, and two rails gone brown. `worn`: one sleeper broken short."""
    v = Thing(); gauge = 3.4
    def sleepers(f, spots):
        for i, k in enumerate(spots):
            short = worn and i == worn - 1
            v.add(f(k, 6.0 if not short else 3.4), TIMBER, lambda x, y, z, n, i=i: -0.35 + 0.4 * ((i * 7 + worn) % 3 - 1))
    if shape == "across":
        sleepers(lambda k, b: (lambda x, y, z: box(x, y, z, k - 1.3, k + 1.3, -8 - b, -8 + 6.0, 0, 0.9, 0.3)), (-5.3, 0.0, 5.3))
        for k in (-gauge, gauge): v.add(lambda x, y, z, k=k: box(x, y, z, -8.4, 8.4, k - 8.75, k - 7.25, 0.4, 2.0, 0.3), RUST, lambda x, y, z, n: np.where(n[..., 2] > 0.6, -0.4, -0.2))
    elif shape == "down":
        sleepers(lambda k, b: (lambda x, y, z: box(x, y, z, -6.0, b, k - 1.3, k + 1.3, 0, 0.9, 0.3)), (-13.3, -8.0, -2.7))
        for k in (-gauge, gauge): v.add(lambda x, y, z, k=k: box(x, y, z, k - 0.75, k + 0.75, -16.4, 0.4, 0.4, 2.0, 0.3), RUST, lambda x, y, z, n: np.where(n[..., 2] > 0.6, -0.4, -0.2))
    else:
        ns, ew = shape.split("-"); cx, cy = (8 if ew == "east" else -8), (0 if ns == "south" else -16); sx, sy = -np.sign(cx), (-1 if ns == "south" else 1)
        for i, a in enumerate(np.radians((14, 45, 76))):
            c, s = math.cos(a) * sx, math.sin(a) * sy; b = 5.6 if not (worn and i == worn - 1) else 2.8
            v.add(lambda x, y, z, c=c, s=s, b=b: box((x - cx) * c + (y - cy) * s, -(x - cx) * s + (y - cy) * c, z, 8 - 5.6, 8 + b, -1.3, 1.3, 0, 0.9, 0.3), TIMBER, lambda x, y, z, n, i=i: -0.35 + 0.4 * ((i * 5 + worn) % 3 - 1))
        for k in (8 - gauge, 8 + gauge): v.add(lambda x, y, z, k=k: np.maximum(np.abs(np.hypot(x - cx, y - cy) - k) - 0.75, np.maximum(np.abs(z - 1.2) - 0.8, np.maximum(-sx * (x - cx) - 0.4, -sy * (y - cy) - 0.4))), RUST, lambda x, y, z, n: np.where(n[..., 2] > 0.6, -0.4, -0.2))
    return v.picture(w=16, back=16, front=0, high=2)


def buffer(way="west"):
    """Where the rails end: a beam on two stakes, across them."""
    v = Thing()
    if way in ("west", "east"):
        x0 = -5.6 if way == "west" else 5.6
        for y0 in (-13.4, -2.6): v.add(lambda x, y, z, y0=y0: box(x, y, z, x0 - 1.6, x0 + 1.6, y0 - 1.6, y0 + 1.6, 0, 9.4, 0.5), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.8, 0.6, -0.3))
        v.add(lambda x, y, z: box(x, y, z, x0 - 1.0, x0 + 1.0, -15.4, -0.8, 4.6, 7.8, 0.4), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.8, 0.5, -0.1))
    else:
        y0 = -13.6 if way == "north" else -2.6
        for x0 in (-5.8, 5.8): v.add(lambda x, y, z, x0=x0: box(x, y, z, x0 - 1.6, x0 + 1.6, y0 - 1.6, y0 + 1.6, 0, 9.4, 0.5), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.8, 0.6, -0.3))
        v.add(lambda x, y, z: box(x, y, z, -7.8, 7.8, y0 - 1.0, y0 + 1.0, 4.6, 7.8, 0.4), TIMBER, lambda x, y, z, n: np.where(n[..., 2] > 0.8, 0.5, -0.1))
    return v.picture(w=20, back=18, front=3, high=12)


# ---- the cart ----

def turned(f, c, s): return lambda x, y, z: f(x * c + (y + 8) * s, -x * s + (y + 8) * c, z)


def cart(yaw=0, load=None):
    """A cart of boards bound with iron on four small wheels, empty or heaped. `yaw`: which way it stands, in degrees, 0 with the rails that run across, 90 with those that run down."""
    v = Thing(); c, s = math.cos(math.radians(yaw)), math.sin(math.radians(yaw)); a, b = 10.4, 6.1
    slope = lambda z: 0.15 * (z - 4)
    def outer(x, y, z): return np.maximum(np.maximum(np.abs(x) - a - slope(z), np.abs(y) - b - slope(z)) * 0.95, np.maximum(4.0 - z, z - 13.8))
    def inner(x, y, z): return np.maximum(np.maximum(np.abs(x) - a + 1.5 - slope(z), np.abs(y) - b + 1.5 - slope(z)), 5.6 - z)
    def put(f, tones, g):
        def dress(x, y, z, n): return g(x * c + (y + 8) * s, -x * s + (y + 8) * c, z, n)
        v.add(turned(f, c, s), tones, dress)
    def within(x, y, z): return (inner(x, y, z) < 0.35) & (z < 13.4)
    put(lambda x, y, z: np.maximum(outer(x, y, z), -inner(x, y, z)), TIMBER, lambda x, y, z, n: np.where(within(x, y, z), np.where(z < 6.2, -2.3 + 0.5 * (np.mod(x, 3.4) < 0.7), -1.7), np.where(np.mod(z - 4.0, 3.3) < 0.75, -1.4, np.where(n[..., 2] > 0.8, 0.2, -0.1))))
    for x0 in (-7.2, 7.2): put(lambda x, y, z, x0=x0: np.maximum(np.maximum(np.abs(x - x0) - 1.0, np.maximum(outer(x, y, z) - 0.55, -inner(x, y, z))), 4.2 - z), IRON, lambda x, y, z, n: np.where(within(x, y, z), -1.4, np.where(n[..., 2] > 0.7, -1.3, 0.1)))
    put(lambda x, y, z: np.maximum(np.maximum(outer(x, y, z) - 0.75, -inner(x, y, z) - 0.3), np.abs(z - 13.0) - 1.1), IRON, lambda x, y, z, n: np.where(n[..., 2] > 0.7, -1.3, -0.4))
    if load is not None:
        for k, (x0, y0, z0, r) in enumerate(((-6.2, -1.6, 13.6, 4.4), (0.6, -2.4, 14.6, 4.9), (6.8, -1.4, 13.6, 4.3), (-2.8, 2.4, 14.4, 4.4), (4.2, 2.6, 13.8, 4.1), (-7.6, 3.0, 12.8, 3.2), (8.2, 3.0, 12.6, 2.9))):
            rng = np.random.default_rng(k + 1); faces = rng.normal(size=(11, 3)); faces /= np.linalg.norm(faces, axis=1)[:, None]
            put(lambda x, y, z, x0=x0, y0=y0, z0=z0, r=r, faces=faces: np.max([(x - x0) * f[0] + (y - y0) * f[1] + (z - z0) * f[2] - r * 0.86 for f in faces] + [np.sqrt((x - x0) ** 2 + (y - y0) ** 2 + (z - z0) ** 2) - r], 0), load if k % 3 != 2 else STONE, lambda x, y, z, n: 0.1)
    for x0 in (-6.6, 6.6):
        for y0 in (-b - 0.2, b + 0.2): put(lambda x, y, z, x0=x0, y0=y0: np.maximum(np.hypot(x - x0, z - 3.3) - 3.3, np.abs(y - y0) - 1.1), IRON, lambda x, y, z, n, x0=x0: np.where(np.hypot(x - x0, z - 3.3) < 1.2, 1.5, np.where(np.hypot(x - x0, z - 3.3) > 2.5, 0.2, -1.0)))
    return v.picture(w=32, back=21, front=5, high=20)


# ---- what holds the roof ----

def prop(lit=False, k=0):
    """Two props and a beam across them, a rail's gallery broad; from the beam hangs a jar of glowcap dust, which wakes when it is shaken."""
    v = Thing(); wide, high = 44, 27; a = wide / 2 - 3
    for e in (-1, 1):
        log(v, (e * a, -3.0, 0.4), (e * (a - 0.6), -3.0, high - 3.4), 2.7, ends=False, seed=3 + e + 4 * k)
        v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (a - 1), -3.0, high - 12), (e * (a - 8), -3.0, high - 3.5), 1.5), TIMBER, lambda x, y, z, n: -0.2)
    log(v, (-a - 4.0, -3.0, high - 1.4), (a + 4.0, -3.0, high - 1.0 + 0.8 * k), 3.0, seed=7 + k)
    x0 = (7.5, -8.0)[k]; g = LITGLASS if lit else GLASS
    v.add(lambda x, y, z: rod(x, y, z, (x0, -0.4, high - 3), (x0, 0.4, high - 8.4), 0.45), ROPE, lambda x, y, z, n: 0.0)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - 0.6) - 1.9, np.abs(z - (high - 9.2)) - 0.8), ROPE, lambda x, y, z, n: 0.5)
    v.add(lambda x, y, z: pad(x, y, z, (x0, 0.6, high - 13.2), (3.1, 3.1, 3.9), 2.6), g, lambda x, y, z, n: (1.4 if lit else 0.4) + 0.9 * (z < high - 13.4) * (1 if lit else -1))
    s = v.picture(w=wide + 12, back=8, front=4, high=high + 4)
    return lit_only(s, [LITGLASS], 1) if lit else s


def beam(lit=False, k=0):
    """The same over a gallery that runs across: two logs side by side, bound together, laid from the rock behind to the rock before, over the rails and whoever goes along them. They rest on the rock itself and need no prop, so nothing stands in the way, and their cut ends are toward us (the owner, 30 December: "some of the logs still turn wrong way/are placed weird": before, a single thin one stood on a prop in the middle of the rails, and looked like a pole)."""
    v = Thing(); high = 21; far, near = -53.0, 11.0
    for e, long_ in ((-1, 0.0), (1, (2.2, -1.8)[k])):
        log(v, (e * 3.3 + 0.4 * k, far, high), (e * 3.3 - 0.4 * k, near + long_, high - 0.4), 3.2, seed=11 + 2 * k + e)
    v.add(lambda x, y, z: box(x, y, z, -1.6, 1.6, far + 1, near - 2.0, high - 2.4, high + 1.1, 0.3), TIMBER, lambda x, y, z, n: -0.9)                         # (no black between them)
    # Bound with rope near both ends, and once more somewhere between.
    for y0 in (far + 8, (-19.0, -26.0)[k], near - 5.5):
        for t in (-1.3, 0.3, 1.9): v.add(lambda x, y, z, y0=y0 + t: np.maximum(np.minimum(np.hypot(x + 3.3, z - high), np.hypot(x - 3.3, z - high)) - 3.9, np.abs(y - y0) - 0.62), ROPE, lambda x, y, z, n, t=t: 0.5 - 0.5 * (t > 1) + 0.3 * (x < -2))
    # A jar of glowcap dust, that wakes when it is shaken.
    y1 = (-27.0, -18.0)[k]; x1 = (9.6, -9.6)[k]; g = LITGLASS if lit else GLASS
    v.add(lambda x, y, z: rod(x, y, z, (x1 * 0.6, y1, high + 1.6), (x1, y1 + 1, high - 5.6), 0.55), ROPE, lambda x, y, z, n: 0.4)
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x1, y - y1 - 1) - 1.9, np.abs(z - (high - 6.4)) - 0.8), ROPE, lambda x, y, z, n: 0.5)
    v.add(lambda x, y, z: pad(x, y, z, (x1, y1 + 1, high - 10.4), (3.1, 3.1, 3.9), 2.6), g, lambda x, y, z, n: (1.4 if lit else 0.4) + 0.9 * (z < high - 10.6) * (1 if lit else -1))
    s = v.picture(w=44, back=60, front=18, high=high + 6)
    return lit_only(s, [LITGLASS], 1) if lit else s


def spoil(k=0):
    """A heap of what was broken out and never carried off, with a shovel left in it."""
    v = Thing(); rng = np.random.default_rng(5 + k)
    for i, (x0, y0, r, up) in enumerate(((-4.6, -6, 5.2, 4.0), (3.4, -7.4, 5.6, 5.0), (0.2, -3.6, 4.6, 3.4), (7.4, -4, 3.2, 2.4), (-8, -3, 2.8, 2.0), (-1.4, -9.6, 4.6, 6.4))):
        f = rng.normal(size=(12, 3)); f /= np.linalg.norm(f, axis=1)[:, None]
        v.add(lambda x, y, z, x0=x0, y0=y0, r=r, up=up, f=f: np.max([(x - x0) * q[0] + (y - y0) * q[1] + (z - up * 0.6) * q[2] * 1.25 - r * 0.82 for q in f] + [np.sqrt((x - x0) ** 2 + (y - y0) ** 2 + ((z - up * 0.6) * 1.2) ** 2) - r], 0), STONE if i % 3 != 1 else (IRONORE, COPPER)[k], lambda x, y, z, n: 0.0)
    if k == 0:
        v.add(lambda x, y, z: rod(x, y, z, (2.0, -7.0, 7), (6.6, -5.6, 21), 1.05), TIMBER, lambda x, y, z, n: 0.5)
        v.add(lambda x, y, z: rod(x, y, z, (4.4, -5.6, 21.2), (8.8, -5.6, 20.4), 0.95), TIMBER, lambda x, y, z, n: 0.7)
    return v.picture(w=26, back=18, front=3, high=23)


def stuck_pick():
    """A pick somebody drove into a stone and never pulled out."""
    v = Thing(); rng = np.random.default_rng(12); f = rng.normal(size=(13, 3)); f /= np.linalg.norm(f, axis=1)[:, None]
    v.add(lambda x, y, z: np.max([(x - 1) * q[0] / 1.3 + (y + 6.0) * q[1] + (z - 2.8) * q[2] * 1.2 - 5.0 for q in f] + [np.sqrt(((x - 1) / 1.3) ** 2 + (y + 6.0) ** 2 + ((z - 2.8) * 1.1) ** 2) - 6.0], 0), STONE, lambda x, y, z, n: -0.1)
    v.add(lambda x, y, z: rod(x, y, z, (-3.4, -4.4, 11.4), (8.6, -3.0, 17.6), 1.05), TIMBER, lambda x, y, z, n: 0.9)
    for q, w, t in (((-0.8, -5.0, 6.4), (-3.4, -4.4, 11.6), 1.5), ((-3.4, -4.4, 11.6), (-7.6, -4.4, 15.4), 1.2)): v.add(lambda x, y, z, q=q, w=w, t=t: rod(x, y, z, q, w, t), IRON, lambda x, y, z, n: 0.9)
    return v.picture(w=26, back=15, front=3, high=19)


# What export_mine.py writes out, in this order.
WRITTEN = [
    ("Rails", lambda: [rail(q) for q in SHAPES], "A tile of rail by which way it runs: across, down, and round a corner from the south to the west, south to east, north to west, north to east."),
    ("RailsWorn", lambda: [rail(q, 1 + i % 3) for i, q in enumerate(SHAPES)], "The same with a sleeper broken."),
    ("Buffers", lambda: [buffer(w) for w in ("east", "south", "west", "north")], "Where the rails end: to the east, south, west, north."),
    ("Carts", lambda: [cart(22.5 * k) for k in range(8)], "The cart empty, by which way it stands: an eighth of half a turn on from the rails that run across, each."),
    ("CartsFull", lambda: [cart(0, IRONORE), cart(90, IRONORE), cart(0, COPPER), cart(90, COPPER)], "Heaped with iron ore, across and down; with copper."),
    ("Props", lambda: [prop(False, 0), prop(False, 1)], "Props and a beam, their jar asleep; two of them."), ("PropsLit", lambda: [prop(True, 0), prop(True, 1)], "Their jar awake."),
    ("Beams", lambda: [beam(False, 0), beam(False, 1)], "Over a gallery that runs across, the beam seen along it: asleep, two of them."), ("BeamsLit", lambda: [beam(True, 0), beam(True, 1)], "Awake."),
    ("Crates", lambda: [crate(0), crate(1)], "Crates."), ("Spoil", lambda: [spoil(0), spoil(1)], "Heaps of what was broken out."), ("StuckPick", lambda: [stuck_pick()], "A pick in a stone."),
]
THINGS = {n: f for n, f, _ in WRITTEN}

if __name__ == "__main__":
    from PIL import Image
    k = 6; names = sys.argv[2:] or list(THINGS); rows = [THINGS[n]() for n in names]; w = max(sum(s.on.shape[1] + 4 for s in r) for r in rows); hs = [max(s.on.shape[0] for s in r) + 4 for r in rows]; o = np.zeros((sum(hs), w, 3)); o[:] = (128, 86, 66); y0 = 0
    for r, hh in zip(rows, hs):
        x0 = 2
        for s in r:
            for y, x in zip(*np.nonzero(s.on)): o[y0 + hh - 2 - s.on.shape[0] + y, x0 + x] = s.rgb[y, x]
            x0 += s.on.shape[1] + 4
        y0 += hh
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
