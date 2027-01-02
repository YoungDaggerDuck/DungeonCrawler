#!/usr/bin/env python3
"""
A palisade (the owner, 29 December 2026, of the bundles of stakes there were: "the spike fences - I think we can work better with them, they look a bit random"): logs with their points cut, side by side, bound to a rail with rope, that join from tile to tile and to the rock by themselves as every fence of the game does; and the gate
in one, two tall posts with a beam across, a skull and two lamps, under which one walks through.

A tile has thirty-two looks: sixteen by which of its four sides it goes on to, numbered as FenceShape numbers them (north 1, east 2, south 4, west 8), and each twice, for tiles that lie at even and at odd places, so that no two side by side are alike.

    python3 -W ignore tools/mockups/palisade.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import GOLD, Thing, rod  # noqa: E402
from block import ramp  # noqa: E402
from tents import MADDER, ROPE, skull  # noqa: E402
import stoves  # noqa: E402

LOG = ramp("#241719", "#3a2621", "#553a2b", "#775438", "#9b7549", "#c39d68", "#ebd3a3"); OLD = ramp("#2a201e", "#40332c", "#5c4b3e", "#7b6754", "#9c866c", "#bfa98a", "#e4d4b2")
POINT = ramp("#5a3f2c", "#7f5a3c", "#a87d52", "#cda570", "#e9c994", "#f8e5bc", "#fff7e0")
NORTH, EAST, SOUTH, WEST = 1, 2, 4, 8
STEP = 16 / 3


def stake(v, x0, y0, high, r=2.75, lean=0.0, k=0):
    """One log, its bark on, its point cut in long flat strokes; now and then one that has gone grey."""
    tip = 5.4; bark = OLD if k % 9 == 2 else LOG
    def f(x, y, z):
        cx = x0 + lean * z / high; d = np.hypot(x - cx, (y - y0) * 1.12); wide = np.where(z > high - tip, r * np.clip((high - z) / tip, 0, 1) ** 0.85, r * (1 + 0.10 * np.clip(1 - z / 3.0, 0, 1))); return np.maximum(d - wide, np.maximum(-z, z - high)) * 0.86
    v.add(lambda x, y, z: np.maximum(f(x, y, z), z - high + tip), bark, lambda x, y, z, n: 0.5 + 0.6 * (np.mod(z * 0.17 + k * 0.37, 1) < 0.15) - 0.7 * (np.abs(np.mod((x - x0) * 1.0 + k * 0.7, 2.2) - 1.1) < 0.24) * (n[..., 2] < 0.5) - 0.7 * (z < 1.6))
    v.add(lambda x, y, z: np.maximum(f(x, y, z), high - tip - z), POINT, lambda x, y, z, n: 0.2 - 0.5 * (k % 9 == 2))


def rail(v, a, b, r=1.1): v.add(lambda x, y, z: rod(x, y, z, a, b, r), LOG, lambda x, y, z, n: 1.2)


def tie(v, x0, y0, z0, r=2.6):
    """Rope round a log and its rail."""
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, (y - y0) * 1.1) - r, np.abs(z - z0) - 1.0), ROPE, lambda x, y, z, n: 0.2 - 0.9 * (np.mod(z * 1.0 + x * 0.35, 1.2) < 0.4))


HIGHS = ((17.2, 19.2, 16.6), (18.6, 16.8, 18.0)); LEANS = ((0.4, 0.0, -0.3), (-0.3, 0.3, 0.2))


def piece(sides, odd=0):
    v = Thing(); Y = -7.6; n, e, s, w = (sides & NORTH) > 0, (sides & EAST) > 0, (sides & SOUTH) > 0, (sides & WEST) > 0; high, lean = HIGHS[odd], LEANS[odd]
    # Three logs to a tile, the middle one always there; where the line turns, ends or stands alone the middle one is stouter, and higher.
    holds = sides not in (EAST | WEST, NORTH | SOUTH)
    stake(v, 0.0, Y, 21.4 if holds else high[1], r=3.3 if holds else 2.75, lean=0.0 if holds else lean[1], k=1 + odd * 7)
    if w: stake(v, -STEP, Y, high[0], lean=lean[0], k=0 + odd * 8)
    if e: stake(v, STEP, Y, high[2], lean=lean[2], k=2 + odd * 5)
    if n: stake(v, 0.0, Y - STEP, high[0] - 0.4, k=3 + odd)
    if s: stake(v, 0.0, Y + STEP, high[2], k=4 + odd * 5)
    # One rail along it on the side toward us, or to the right of one that runs down; and rope round the middle log.
    if e or w: rail(v, (-8.7 if w else 0.0, Y + 3.2, 8.4), (8.7 if e else 0.0, Y + 3.2, 8.4))
    if n or s: rail(v, (3.2, Y - 8.6 if n else Y, 8.4), (3.2, Y + 8.6 if s else Y, 8.4))
    if holds or not odd: tie(v, 0.0, Y + (0.8 if e or w else 0.0), 8.4, 4.1 if holds else 3.5)
    if not sides: stake(v, -4.6, Y + 1.0, 14.0, r=2.5, k=2, lean=0.8); stake(v, 4.6, Y + 1.2, 15.0, r=2.5, k=3, lean=-0.8)
    return v.picture(w=24, back=18, front=3, high=23)


def lamp(v, x0, y0, z0, burns=True):
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 2.0, np.abs(z - z0 + 0.4) - 2.9), stoves.FLAME if burns else OLD, lambda x, y, z, n: (0.4 + 1.2 * (np.abs(x - x0) < 0.9)) if burns else -1.6); v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 1.8 - 0.8 * (z < z0), np.minimum(np.abs(z - z0 - 3.0) - 0.7, np.abs(z - z0 + 3.4) - 0.6)), GOLD, lambda x, y, z, n: -0.2)
    v.add(lambda x, y, z: rod(x, y, z, (x0, y0, z0 + 3.0), (x0, y0, z0 + 7.4), 0.4), ROPE, lambda x, y, z, n: 0.3)


def gate(burns=True):
    """The gate: over three tiles, its posts on the outer edge of the two beside them. Its foot is the middle one's."""
    v = Thing(); Y = -7.5; A, H = 25.6, 34.0
    for e in (-1, 1):
        v.add(lambda x, y, z, e=e: np.maximum(np.hypot(x - e * A, (y - Y) * 1.1) - 3.2 - 0.4 * np.clip(1 - z / 4, 0, 1), np.maximum(-z, z - H - 3.0)) * 0.9, LOG, lambda x, y, z, n, e=e: np.where(n[..., 2] > 0.6, 2.2 + 0.9 * (np.hypot(x - e * A, y - Y) < 1.5), 0.4 + 0.6 * (np.mod(z * 0.12 + e * 0.2, 1) < 0.14) - 0.7 * (np.abs(np.mod(x * 1.0 + 0.4, 2.4) - 1.2) < 0.24)))
        tie(v, e * A, Y, H - 1.0, 4.2); tie(v, e * A, Y, 9.0, 3.9)
    v.add(lambda x, y, z: np.maximum(np.hypot((y - Y - 2.4) * 1.0, z - H + 0.6 + 0.0012 * x ** 2) - 2.4, np.abs(x) - A - 5.0) * 0.95, LOG, lambda x, y, z, n: 1.0 - 0.8 * (np.abs(np.mod(x + 60, 11.0) - 0.5) < 0.5))
    for x0, h_ in ((-16.0, 8.0), (-10.4, 9.6), (10.4, 9.0), (16.0, 8.4)): v.add(lambda x, y, z, x0=x0, h_=h_: np.maximum(np.hypot(x - x0, (y - Y - 1.4)) - 1.8 * np.clip((H + h_ - z) / h_, 0, 1), np.maximum(H - 1.0 - z, z - H - h_)) * 0.85, POINT, lambda x, y, z, n: 0.0)
    # Two rags in the thieves' red, a skull between them, and the lamps.
    for x0, l, w in ((-7.6, 7.4, 1.9), (7.4, 9.0, 2.1)): v.add(lambda x, y, z, x0=x0, l=l, w=w: np.maximum(np.maximum(np.abs(y - Y - 5.2 - 0.5 * np.sin(x * 1.6 + z * 0.3)) - 0.6, np.abs(x - x0) - w), np.maximum(z - H + 1.4, H - 1.4 - l + 1.6 * np.abs(np.sin(x * 1.5)) - z)) * 0.7, MADDER, lambda x, y, z, n: 0.4)
    skull(v, 0.0, Y + 5.6, H - 3.0, 1.3); lamp(v, -17.0, Y + 3.4, H - 10.4, burns); lamp(v, 17.0, Y + 3.4, H - 10.4, burns)
    return stoves.glows(v.picture(w=68, back=14, front=3, high=46), (stoves.FLAME, 1)) if burns else v.picture(w=68, back=14, front=3, high=46)


def held():
    """In the bag: three stakes on a rail."""
    v = Thing(); [stake(v, x, -4.0, h_, r=2.3, k=k) for k, (x, h_) in enumerate(((-4.7, 12.4), (0.0, 14.6), (4.7, 12.8)))]; rail(v, (-7.6, -1.2, 5.6), (7.6, -1.2, 5.6), 1.0); tie(v, 0.0, -3.4, 5.6, 2.9); return v.picture(w=18, back=8, front=1, high=16)


LOOKS = [(sides, odd) for odd in (0, 1) for sides in range(16)]
WRITTEN = [("Palisades", lambda: [piece(s, o) for s, o in LOOKS], "A palisade, a tile: by which sides it goes on to, as FenceShape numbers them, and then the same again for tiles at odd places."), ("CampGates", lambda: [gate(True), gate(False)], "The gate in one, over three tiles: its lamps burning, and out.")]
HELD = [("a palisade", held)]

if __name__ == "__main__":
    from PIL import Image
    # A little camp's front laid out of pieces, to see that they meet: rows of tiles, '#' a palisade, 'g' the gate's middle.
    MAP = ["....................", ".####...######......", ".#...........#......", ".#...........#..#...", ".#...........#..#...", ".####.g.######......", "................#...", "...................."]
    tiles = {}
    for y, r in enumerate(MAP):
        for x, c in enumerate(r):
            if c != "#": continue
            on = lambda a, b: 0 <= b < len(MAP) and 0 <= a < len(MAP[b]) and MAP[b][a] == "#"; tiles[x, y] = (NORTH * on(x, y - 1) | EAST * on(x + 1, y) | SOUTH * on(x, y + 1) | WEST * on(x - 1, y), (x + y) & 1)
    looks = {k: piece(*k) for k in set(tiles.values())}; W, H = 16 * len(MAP[0]), 16 * (len(MAP) + 1); o = np.zeros((H, W, 3)); o[:] = (98, 76, 58)
    def put(s, px, py):
        for yy, xx in zip(*np.nonzero(s.on)):
            a, b = py - s.oy + yy, px - s.ox + xx
            if 0 <= a < H and 0 <= b < W: o[a, b] = s.rgb[yy, xx]
    todo = [(y, x, looks[k]) for (x, y), k in tiles.items()] + [(y, x, gate()) for y, r in enumerate(MAP) for x, c in enumerate(r) if c == "g"] + [(6, 18, held())]
    for (y, x, s) in sorted(todo, key=lambda q: q[0]): put(s, x * 16 + 8, (y + 1) * 16 + 16)
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); k = 4; im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
