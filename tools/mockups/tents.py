#!/usr/bin/env python3
"""
Tents (the owner, 29 December 2026, of the flat ones there were: "The tents (and tents in our game in general)... can be better! Much more 3D modellen", and of the first of these: "Tent 1, 2, 3 can all work so we have variety (also both and more colors) ... Especially 2 so we dont show dark inner but something else. For all, inner of
tent dark and "shaded""): cloth over poles, as shapes that are looked at from high up as everything in the game is.

A cloth is a thin shell with a surface of its own. It is held where a pole or a peg holds it and hangs in between those, so that its folds run from the ridge to each peg: that, and which way each fold faces, is all its shading. What is inside lies in the tent's own shade, in the same colours let down toward violet, and the farther from the door
the darker (`Tent.within`).

    1  a ridge tent: a cloth over a ridge, two poles crossed at its door, whose curtains are tied back
    2  a round tent of hides on a bundle of poles: two ears at its smoke hole, laced down its front, a painted hide hung over its door with one corner turned up
    3  a lean-to: a cloth from a bar on two forked poles down to the ground behind, and somebody's things under it

    python3 -W ignore tools/mockups/tents.py out.png [colours, by commas] [numbers]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import GOLD, LINEN, Thing, ball, box, rod  # noqa: E402
from block import field, ramp  # noqa: E402
from newplaces import BONE  # noqa: E402
from smallplaces import TIMBER  # noqa: E402
import stoves  # noqa: E402

NIGHT = ramp("#1b1a2a", "#28283e", "#393d5a", "#4e5677", "#687595", "#8b9ab4", "#bdc9d6"); MADDER = ramp("#2c101b", "#4b1827", "#742531", "#9d383a", "#c25245", "#dc7b5a", "#f2ab80")
SAND = ramp("#54392f", "#7e5a45", "#a98261", "#cfaa80", "#e8cc9f", "#f6e4c0", "#fff5e0"); SEA = ramp("#123a48", "#1b5560", "#2a757a", "#439894", "#6dbaab", "#a5d9c5", "#dcf3e4")
MOSS = ramp("#182018", "#263524", "#3a4c2d", "#546a3b", "#768a4c", "#a0ac68", "#d0d294"); OCHRE = ramp("#3a2616", "#5a3c22", "#80592e", "#a67a40", "#c69b58", "#e0bd7e", "#f5deae")
PLUM = ramp("#1e1426", "#30203c", "#483056", "#654573", "#866291", "#a988b1", "#d4bcd4"); RUST = ramp("#341710", "#582616", "#843a1e", "#af552b", "#d27a40", "#eaa365", "#fad39c")
CREAM = ramp("#4c3c3a", "#7a6456", "#a68d74", "#ccb394", "#e6d3b2", "#f6ead0", "#fffaee"); HIDE = ramp("#2a1a14", "#452e1f", "#67482e", "#8a6442", "#ad865b", "#cdaa7c", "#ead2a8")
ROPE = ramp("#3a2a1e", "#5e4630", "#88694a", "#b09068", "#d2b68c", "#ecd8b4", "#fdf4dc"); EARTH = ramp("#2a1c18", "#402c22", "#5c4230", "#7a5a40", "#967254", "#b08c6a", "#ccaa88")
# A cloth, another for its hems, curtains and bands, and a third for what is painted on it.
COLOURS = dict(night=(NIGHT, MADDER, BONE), blood=(MADDER, NIGHT, BONE), hide=(HIDE, MADDER, CREAM), moss=(MOSS, OCHRE, CREAM), plum=(PLUM, OCHRE, CREAM), sea=(SAND, SEA, CREAM), rust=(RUST, CREAM, SEA)); PATCH = dict(night=PLUM, blood=HIDE, hide=OCHRE, moss=HIDE, plum=NIGHT)
THIEVES = ("night", "blood", "hide", "moss")
STRIPED = ("sea", "rust")
THICK = 0.55                                                                                                         # half of how thick a cloth is


def dusk(tones):
    """The same colours in the shade of a tent."""
    return np.clip(np.asarray(tones, float) * (0.60, 0.56, 0.68) + (8, 5, 15), 0, 255)


def shell(surface, inside, thick=THICK, slack=1.0):
    """A cloth: what is within `thick` of a surface z = surface(x, y), where inside(x, y, z) is under 0. slack: so that no look steps through it where it is steep."""
    def f(x, y, z):
        e = 0.4; h = surface(x, y); gx, gy = (surface(x + e, y) - surface(x - e, y)) / (2 * e), (surface(x, y + e) - surface(x, y - e)) / (2 * e)
        return np.maximum(np.abs(z - h) / np.sqrt(1 + np.minimum(gx ** 2 + gy ** 2, 60)) - thick, inside(x, y, z)) * slack
    return f


class Tent(Thing):
    """A thing one looks into. `more`: 0 its second colour, 1 its first, 2 what is painted, 3 its patches."""
    def __init__(self, colours):
        super().__init__(); self.main, self.other, self.paint = COLOURS[colours]; self.colours = colours; self.more = [self.other, self.main, self.paint, PATCH.get(colours, HIDE)]
    def within(self, f, tones, dress=None, door=0.0, deep=24.0, much=3.4):
        """What lies in it: in its shade, the farther from the door the darker."""
        def g(x, y, z, n):
            q = dress(x, y, z, n) if dress is not None else np.zeros(x.shape); return q + 0.9 - much * np.clip((door - y) / deep, 0, 1) - 0.8 * np.clip(-n[..., 1], 0, 1)
        return self.add(f, dusk(tones), g)


def patches(at):
    """Squares of another cloth sewn on: (across, along, half, half, turn). Which places they cover, and where their stitches run."""
    def q(a, b):
        on, edge = np.zeros(a.shape, bool), np.zeros(a.shape, bool)
        for (u, v, p, r, t) in at:
            c, s = np.cos(t), np.sin(t); m, n = (a - u) * c + (b - v) * s, -(a - u) * s + (b - v) * c; k = np.maximum(np.abs(m) - p, np.abs(n) - r); on |= k < 0; edge |= (np.abs(k + 0.5) < 0.5)
        return on, edge
    return q


def stones(v, at):
    for i, (a, b, r) in enumerate(at): v.add(lambda x, y, z, a=a, b=b, r=r: np.sqrt((x - a) ** 2 + ((y - b) * 1.15) ** 2 + ((z - r * 0.5) * 1.2) ** 2) - r, stoves.FIELD, lambda x, y, z, n, i=i: -0.9 - 0.4 * (i % 2))


def peg(v, x0, y0, side):
    """A peg driven in at a slant, and the loop of rope it holds."""
    v.add(lambda x, y, z: rod(x, y, z, (x0 + side * 0.4, y0 + 0.4, 0.0), (x0 + side * 1.0, y0 + 0.6, 2.2), 0.75), TIMBER, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: rod(x, y, z, (x0 - side * 1.6, y0 + 0.2, 0.9), (x0 + side * 0.6, y0 + 0.5, 1.3), 0.5), ROPE, lambda x, y, z, n: -0.6)


def skull(v, x0, y0, z0, k=1.0):
    """A raven's skull on a string: a pale round, a beak that points down."""
    v.add(lambda x, y, z: ball(x, y, z, (x0, y0, z0), 2.3 * k), BONE, lambda x, y, z, n: np.where((np.abs(np.abs(x - x0) - 1.0 * k) < 0.55 * k) & (np.abs(z - z0 - 0.1) < 0.7 * k) & (y > y0), -5.0, 0.6))
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0 - 1.6 * k - 0.35 * (z0 - z)) - 1.0 * k * np.clip(1 - (z0 - 0.8 * k - z) / (4.4 * k), 0, 1), np.maximum(z - z0 + 0.4 * k, z0 - 5.0 * k - z)) * 0.8, BONE, lambda x, y, z, n: 0.2)


def lamp(v, x0, y0, z0, k=1.0, hang=5.0):
    """A small lamp on a string: a flame in a frame of brass."""
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 1.7 * k, np.abs(z - z0) - 2.2 * k), stoves.FLAME, lambda x, y, z, n: 0.4 + 1.0 * (np.abs(x - x0) < 0.8 * k)); v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 2.1 * k, np.minimum(np.abs(z - z0 - 2.5 * k) - 0.6, np.abs(z - z0 + 2.5 * k) - 0.55)), GOLD, lambda x, y, z, n: -0.2)
    v.add(lambda x, y, z: rod(x, y, z, (x0, y0, z0 + 3.0 * k), (x0, y0, z0 + 3.0 * k + hang), 0.4), ROPE, lambda x, y, z, n: 0.0)


def folds(at, much=1.0, dark=0.40, light=0.70):
    """How a cloth is lit that hangs between places where it is held: `at` says how far on it is from one of them to the next, 0 to 1, southward or to the right. Just past where it is held it falls away from the light, before the next it comes up into it, and along the crease itself lies a line of light. (What faces away from us is seen narrow: hence `dark` and `light`, how much of the way each has.)"""
    p = np.mod(at + 40.0, 1.0); return much * (np.where(p < dark, -0.75, 0.0) + np.where(p > light, 0.45, 0.0) + np.where((p > 0.90) | (p < 0.03), 0.55, 0.0))


def ridge(colours="night"):
    """1. A cloth over a ridge, pegged at four places a side; one looks in between its curtains at a bed, a mat and a pack."""
    v = Tent(colours); W, H, D = 17.6, 25.0, 27.0; pitch = 8.4; striped = colours in STRIPED; thieves = colours in THIEVES
    pull = lambda y: 1 - np.abs(np.sin(np.pi * (y + 1.0) / pitch))                                                     # 1 at a peg, with a crease; 0 half way to the next
    wide = lambda y: W - 1.0 + 2.2 * pull(y)
    high = lambda y: H - 1.6 * np.maximum(np.sin(np.pi * np.clip(-y / D, 0, 1)), 0)
    def over(x, y): s = np.clip(np.abs(x) / wide(y), 0, 1); return high(y) * (0.42 * (1 - s) + 0.58 * (1 - s) ** 1.5) - 2.1 * (1 - pull(y)) * np.maximum(np.sin(np.pi * s), 0) ** 0.8
    held = lambda x, y, z: np.maximum(np.maximum(y + 0.4, -D - y), np.maximum(np.abs(x) - wide(y), -z))
    sewn = patches(((-10.0, -12.6, 3.3, 3.6, 0.10), (9.8, -17.6, 3.2, 3.4, -0.10)) if not striped else ())
    def dress(x, y, z, n):
        below = n[..., 2] < -0.05; on, edge = sewn(x, y); door, hem = y > -2.2, np.abs(x) > wide(y) - 1.8; band = np.mod((y + 1.0) / pitch + 20.0, 1) < 0.30 if striped else np.zeros(x.shape, bool); s = np.abs(x) / wide(y)
        t = -0.1 + folds((y + 1.0) / pitch, 1.0 if not striped else 0.6, 0.22, 0.50) * np.clip(s * 3.0 - 0.3, 0, 1) * np.where(x < 0, 1.0, 0.8) + 0.6 * ((x < -0.2) & (x > -1.2)) + 0.25 * on - 1.0 * (edge & (np.mod(x * 0.9 + y * 1.1, 2.2) < 1.2)) - 0.4 * (z < 1.4)
        return np.where(below, -1.6, t), np.where((door | hem | band) & ~below & ~(door & band), 0, np.where(on & ~below, 3, 1))
    v.add(shell(over, held, slack=0.70), v.main, dress)
    # Inside: the cloth that shuts its back, trodden earth, a mat, a bed whose pillow lies by the door, and somebody's pack.
    v.within(lambda x, y, z: np.maximum(np.maximum(np.maximum(np.abs(y + D - 1.4) - 0.6, np.abs(x) - W + 2.0), z - over(x, y) + 0.3), -z) * 0.7, v.main)
    v.within(lambda x, y, z: box(x, y, z, -W + 2.6, W - 2.6, -D + 1, -0.6, -0.6, 0.3, 0.2), EARTH, lambda x, y, z, n: 0.5, deep=18.0)
    v.within(lambda x, y, z: box(x, y, z, 1.4, 9.6, -20.0, -2.0, -0.4, 0.8, 0.3), v.other, lambda x, y, z, n: 0.5 - 0.9 * (np.abs(np.abs(x - 5.5) - 2.9) < 0.5) - 0.9 * (np.mod(y + 60, 4.4) < 0.9), deep=18.0)
    v.within(lambda x, y, z: box(x, y, z, -9.2, 0.6, -21.0, -2.4, 0, 3.0, 1.5), HIDE if not striped else v.main, lambda x, y, z, n: 0.7 + 0.9 * (np.mod(y + 60.6, 5.2) < 1.2), deep=18.0); v.within(lambda x, y, z: box(x, y, z, -8.4, -0.4, -7.6, -2.8, 1.0, 4.8, 1.6), LINEN, lambda x, y, z, n: 0.8, deep=18.0)
    v.within(lambda x, y, z: box(x, y, z, 2.6, 7.6, -13.4, -8.8, 0, 5.4, 1.8), HIDE, lambda x, y, z, n: 1.0 - 1.2 * (np.abs(z - 3.4) < 0.5) * (n[..., 2] < 0.6), deep=18.0)
    # Its poles: crossed over the door, crossed behind, and the ridge between them, of which only the ends are seen.
    for e in (-1, 1):
        v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W + 0.4), 0.7, 0.0), (-e * 3.2, 0.9 + 0.3 * e, H + 4.8), 1.05), TIMBER, lambda x, y, z, n: 0.9); v.add(lambda x, y, z, e=e: np.maximum(rod(x, y, z, (e * (W - 0.6), -D - 0.4, 0.0), (-e * 2.8, -D - 0.4 + 0.3 * e, H + 4.4), 1.0), H - 3.0 - z), TIMBER, lambda x, y, z, n: 0.5)
    v.add(lambda x, y, z: np.minimum(rod(x, y, z, (0, -2.0, H + 0.2), (0, 3.8, H + 0.5), 1.05), rod(x, y, z, (0, -D - 3.0, H + 0.2), (0, -D + 0.6, H), 1.0)), TIMBER, lambda x, y, z, n: 0.9)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, z - H - 0.4) - 1.8, np.abs(y - 0.9) - 1.3), ROPE, lambda x, y, z, n: 0.5 - 1.1 * (np.mod(y * 1.6 + x, 1.6) < 0.5))
    # Its curtains: from the ridge down each pole, drawn aside and tied.
    tie = 0.38
    for e in (-1, 1):
        def reach(z): u = np.clip(z / H, 0, 1); out = (W - 0.2) * (1 - u) + 0.2; part = np.where(u > tie, 0.66 * np.clip((1 - u) / (1 - tie), 0, 1) ** 0.5, 0.66 - 0.20 * np.clip((tie - u) / tie, 0, 1) ** 0.7); return u, out, out * part
        def curtain(x, y, z, e=e):
            u, out, inn = reach(z); a = e * x; w = np.clip((a - inn) / np.maximum(out - inn, 0.6), 0, 1); fold = 0.8 * np.sin(w * np.pi * 3.4 + 0.4) * np.clip(np.abs(u - tie) * 5.0, 0.15, 1); return np.maximum(np.maximum(np.abs(y - 0.7 - 1.0 * (1 - u) - fold) - 0.65, np.maximum(inn - a, a - out)), np.maximum(-z + 0.2, z - H * 0.95)) * 0.58
        def lit_(x, y, z, n, e=e): u, out, inn = reach(z); w = np.clip((e * x - inn) / np.maximum(out - inn, 0.6), 0, 1); return 0.3 + np.where(np.mod(w * 1.7 + (0.55 if e > 0 else 0.0), 1) < 0.45, 0.45, -0.45) - 0.5 * (z < 1.4)
        v.add(curtain, v.other, lit_); a0 = e * ((W - 0.2) * (1 - tie) * 0.83 + 0.2); v.add(lambda x, y, z, a0=a0: np.maximum(np.maximum(np.abs(x - a0) - 2.0, np.abs(z - H * tie) - 0.7), np.abs(y - 1.6) - 1.7), ROPE, lambda x, y, z, n: 0.5)
    if thieves: skull(v, 0.0, 4.0, H - 4.4)
    else: lamp(v, 0.0, 3.6, H - 6.6, 0.9, 3.6)
    for k in range(1, 4):
        for e in (-1, 1): peg(v, e * (W + 1.2), -1.0 - k * pitch, e)
    return stoves.glows(v.picture(w=48, back=31, front=5, high=33), (stoves.FLAME, 1))


FLAPS = dict(night=(CREAM, MADDER), blood=(CREAM, NIGHT), hide=(MADDER, CREAM), moss=(OCHRE, MOSS), plum=(CREAM, PLUM), sea=(SEA, CREAM), rust=(CREAM, RUST))


def hides(colours="hide"):
    """2. Round, of hides sewn over a bundle of poles that come out at its smoke hole; laced down its front with pins, teeth painted round its foot, and over its door a hide with a sign on it."""
    v = Tent(colours); R, H, Y, K = 19.0, 29.0, -15.2, 0.84; poles = 12; thieves = colours in THIEVES; door, mark = FLAPS[colours]
    def polar(x, y): return np.hypot(x, (y - Y) / K), np.arctan2((y - Y) / K, x)
    def radius(z, a): u = np.clip(z / H, 0, 1); return (R - 3.4) * (0.78 * (1 - u) + 0.22 * (1 - u) ** 2.4) * (1.045 - 0.080 * np.abs(np.sin((a - np.pi / 2) * poles / 2)) * (1 - 0.35 * u)) + 3.4 + 0.6 * np.clip(1 - z / 2.5, 0, 1)
    def cone(x, y, z): r, a = polar(x, y); return np.maximum(np.maximum(np.maximum(r - radius(z, a), z - H), -z), np.where(z > H - 7, radius(z, a) - 1.2 - r, -1.0)) * 0.74
    front = lambda z: Y + radius(z, np.full_like(z, np.pi / 2)) * K                                                    # where its front lies at a height
    def dress(x, y, z, n):
        r, a = polar(x, y); seg = (a - np.pi / 2) * poles / (2 * np.pi); p = np.mod(seg + 40.0, 1); tooth = 3.0 + 6.4 * (1 - np.abs(p - 0.5) * 2); teeth = z < tooth; line = np.abs(z - tooth - 0.9) < 0.75; rim = z > H - 1.6; seam = np.abs(z - 17.4 - 0.8 * np.sin(a * 3 + 1)) < 0.5
        lace = (np.abs(x) < 0.6) & (y > Y) & (z > 19); t = 0.05 + np.where(x < 0, 1.0, 0.85) * (np.where(p < 0.10, 0.55, 0) + np.where((p > 0.55) & (p < 0.96), -0.55, 0)) - 0.8 * (seam & ~teeth) - 0.4 * (z < 1.4) - 1.0 * lace + 0.4 * rim; return t, np.where(teeth | rim, 0, np.where(line, 2, 1))
    v.add(cone, v.main, dress)
    v.within(lambda x, y, z: np.maximum(polar(x, y)[0] - 3.4, np.abs(z - H + 5.0) - 0.5), v.main, lambda x, y, z, n: -1.4)       # what one sees down its smoke hole
    # The hide over the door: round at its top, hung from the lacing, its foot a little away from the tent, a seam all round it.
    top, foot, half = 19.6, 1.2, 7.4
    away = lambda z: 1.0 + 1.6 * np.clip(1 - z / top, 0, 1) ** 1.4
    at = lambda x, z: front(z) + away(z) - 0.034 * x ** 2 + 0.35 * np.sin(x * 0.95 + 0.4) * np.clip(1 - z / top, 0, 1)
    side = lambda z: half * np.sqrt(np.clip(1 - (np.clip(z, 0, None) / top) ** 2.6, 0, 1)) * (1 - 0.10 * np.clip(1 - z / 6.0, 0, 1))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(y - at(x, z)) - 0.7, np.abs(x) - side(z)), np.maximum(foot + 0.5 * np.cos(x * 0.8) - z, z - top)) * 0.60, door, None); part = len(v.parts) - 1
    v.parts[part] = (v.parts[part][0], door, lambda x, y, z, n: (0.35 - 0.5 * (x > 1.5) * (z < 13) + 0.35 * (x < -2.0) - 0.4 * (z < foot + 1.6), np.where((side(z) - np.abs(x) < 1.5) | (z > top - 1.2), 2, -1)))
    def sign(x, z):
        if thieves: u = z - 4.6; return (np.abs(x) < 0.8) & (u > 0) & (u < 9.6) | (np.abs(np.abs(x) - 0.62 * (u - 2.0)) < 0.85) & (u > 2.0) & (u < 7.8)
        r = np.hypot(x, (z - 9.4) * 0.80); return (np.abs(r - 3.4) < 0.75) | (r < 1.3)
    for z0 in (20.8, 22.8, 24.8): v.add(lambda x, y, z, z0=z0: rod(x, y, z, (-2.4, front(np.full(1, z0))[0] + 0.4, z0), (2.4, front(np.full(1, z0))[0] + 0.4, z0), 0.6), ROPE, lambda x, y, z, n: 0.9)
    for k in range(7):
        a = 2 * np.pi * k / 7 + 0.25; far = 5.6 + 0.9 * (k % 2); end = (-far * np.cos(a), Y - far * np.sin(a) * K, H + 7.0 + 1.3 * (k % 3)); low = (3.0 * np.cos(a), Y + 3.0 * np.sin(a) * K, H - 5.0); v.add(lambda x, y, z, low=low, end=end: rod(x, y, z, low, end, 0.9), TIMBER, lambda x, y, z, n: 0.9)
    v.add(lambda x, y, z: np.maximum(np.hypot(x, (y - Y) / K) - 2.6, np.abs(z - H - 1.6) - 0.9), ROPE, lambda x, y, z, n: 0.4)
    if thieves: skull(v, 0.0, front(np.full(1, 21.0))[0] + 2.6, 20.6, 1.0)
    stones(v, ((-14.4, -4.0, 1.8), (14.8, -4.6, 2.0), (-19.0, -13.4, 1.5), (10.8, -1.2, 1.5)))
    s = v.picture(w=50, back=35, front=5, high=42)
    # The sign is laid on pixel by pixel once the hide is seen, so that its lines are whole.
    tones = np.asarray(mark); ys, xs = np.nonzero(s.on & (s.kind == part))
    for y, x in zip(ys, xs):
        row = y - s.oy; z = [q for q in np.arange(foot, top, 0.25) if at(0.0, np.full(1, q))[0] - q <= row + 0.5]; z = z[0] if z else top
        if sign(np.float64(x - s.ox + 0.5), np.float64(z)): s.rgb[y, x] = tones[int(np.clip(s.tone[y, x] - 0.2, 1, 6))]
    return s


def lean_to(colours="moss"):
    """3. A cloth from a bar on two forked poles down to the ground behind; under it a bed, a crate and a lamp that burns."""
    v = Tent(colours); W, H, D = 18.4, 16.0, 34.0; striped = colours in STRIPED; pitch = 2 * W / 3
    pull = lambda x: 1 - np.abs(np.sin(np.pi * (x + W) / pitch))                                                        # held at its two ends and at two places between, at the bar and at the ground
    def over(x, y):
        u = np.clip((y + D) / (D - 3.0), 0, 1); return 0.8 + (H - 0.8) * (0.55 * u + 0.45 * np.sin(u * np.pi / 2)) - 3.0 * (1 - pull(x)) * np.maximum(np.sin(np.pi * u), 0) ** 0.9 - 0.9 * (1 - pull(x)) * u
    held = lambda x, y, z: np.maximum(np.maximum(y + 2.6, -D - 0.9 * pull(x) + 0.4 - y), np.abs(x) - W - 0.4 * np.cos(y * 0.5))
    sewn = patches(((-8.8, -13.6, 3.2, 4.6, 0.06), (9.0, -22.0, 3.2, 4.8, -0.08)) if not striped else ())
    def dress(x, y, z, n):
        below = n[..., 2] < -0.05; on, edge = sewn(x, y); hem = (y > -4.6) | (y < -D + 2.0) | (np.abs(x) > W - 1.6); band = np.mod(x + W + pitch * 20 + pitch / 4, pitch) < pitch / 2 if striped else np.zeros(x.shape, bool)
        t = folds((x + W) / pitch, 0.55) * np.sin(np.pi * np.clip((y + D) / D, 0, 1)) - 1.0 * (edge & (np.mod(x * 0.9 + y * 1.1, 2.2) < 1.2)) + 0.25 * on; return np.where(below, -1.6, t), np.where((hem | band) & ~below & ~(hem & band), 0, np.where(on & ~below, 3, 1))
    v.add(shell(over, held, slack=0.80), v.main, dress)
    # What hangs down before the bar, cut in points.
    edge_ = lambda x, y: over(x, np.full_like(y, -3.0))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(y + 2.2 - 0.3 * np.sin(x * 1.25)) - 0.65, np.abs(x) - W + 0.2), np.maximum(z - edge_(x, y) - 0.2, edge_(x, y) - 4.6 + 2.2 * np.abs(np.mod(x + 60, 5.0) - 2.5) / 2.5 - z)) * 0.7, v.other, lambda x, y, z, n: (0.3, np.where(np.mod(np.floor((x + 60) / 5.0), 2) == 0, 1, -1) if striped else -1 * np.ones(x.shape, int)))
    for e in (-1, 1):
        v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W - 0.8), -1.4, 0), (e * (W - 1.4), -2.4, H + 1.4), 1.2), TIMBER, lambda x, y, z, n: 0.6); v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W - 1.4), -2.4, H + 0.6), (e * (W + 0.8), -2.2, H + 4.6), 0.9), TIMBER, lambda x, y, z, n: 0.9); v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W - 1.4), -2.4, H + 0.6), (e * (W - 3.8), -2.2, H + 4.4), 0.9), TIMBER, lambda x, y, z, n: 0.9)
        v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W - 1.0), -2.4, H + 1.2), (e * (W + 3.4), 2.6, 1.4), 0.45), ROPE, lambda x, y, z, n: 0.7); v.add(lambda x, y, z, e=e: rod(x, y, z, (e * (W + 2.8), 2.4, 0.0), (e * (W + 3.8), 3.0, 2.8), 0.8), TIMBER, lambda x, y, z, n: 0.9)
        peg(v, e * (W - 0.6), -D - 0.2, e)
        v.add(lambda x, y, z, e=e: np.maximum(np.hypot((x - e * (W - 1.4)), (z - H - 0.8)) - 1.9, np.abs(y + 2.4) - 1.7), ROPE, lambda x, y, z, n: 0.3 - 1.0 * (np.mod(z * 1.4 + x, 1.6) < 0.5))
    v.add(lambda x, y, z: rod(x, y, z, (-W - 1.6, -2.4, H + 0.9), (W + 1.6, -2.4, H + 0.9), 1.0), TIMBER, lambda x, y, z, n: 0.9)
    # Under it: earth, a mat, a bed across, a crate, and a lamp that burns in the dark there.
    v.within(lambda x, y, z: box(x, y, z, -W + 1.4, W - 1.4, -D + 3, -2.6, -0.6, 0.3, 0.2), EARTH, lambda x, y, z, n: 0.5, door=-2.0, deep=20.0); v.within(lambda x, y, z: np.maximum(over(x, y) - 1.4 - z, np.maximum(np.maximum(y + 14.0, -D - y), np.abs(x) - W + 1)) * 0.0 + 9.0, v.main)
    v.within(lambda x, y, z: box(x, y, z, -14.8, 1.4, -13.4, -4.8, 0, 3.2, 1.5), HIDE if not striped else v.main, lambda x, y, z, n: 0.9 + 0.8 * (np.mod(x + 60, 5.2) < 1.2), door=-2.0, deep=20.0); v.within(lambda x, y, z: box(x, y, z, -15.2, -10.4, -12.6, -5.6, 1.4, 5.0, 1.6), LINEN, lambda x, y, z, n: 0.6, door=-2.0, deep=20.0)
    v.within(lambda x, y, z: box(x, y, z, 6.0, 14.0, -11.4, -4.8, 0, 6.4, 0.4), TIMBER, lambda x, y, z, n: 1.7 - 1.3 * (np.abs(np.mod(z, 3.2) - 0.3) < 0.4) * (n[..., 2] < 0.5) - 1.2 * (np.abs(np.mod(y + 60, 2.4) - 0.3) < 0.35) * (n[..., 2] > 0.5) + 0.8 * ((np.abs(x - 6.8) < 0.8) | (np.abs(x - 13.2) < 0.8)) * (n[..., 2] < 0.5), door=-2.0, deep=20.0)
    lamp(v, 3.8, -2.0, 8.4, 0.95, 4.0)
    return stoves.glows(v.picture(w=58, back=38, front=6, high=25), (stoves.FLAME, 1))


ALL = [ridge, hides, lean_to]
CLOTHS = ("night", "blood", "hide", "moss", "plum", "sea", "rust")                                                           # in the order of Content's Tents.cs
WRITTEN = [("Tents", lambda: [f(c) for c in CLOTHS for f in ALL], "Tents: three ways to pitch one, in each of seven cloths.")]

if __name__ == "__main__":
    from PIL import Image
    colours = (sys.argv[2] if len(sys.argv) > 2 else "night").split(","); which = [int(a) for a in sys.argv[3:]] or [1, 2, 3]; k = int(os.environ.get("ZOOM", 6)); rows = []
    for c in colours:
        row = [ALL[n - 1](c) for n in which]; w = sum(s.on.shape[1] + 4 for s in row); h = max(s.on.shape[0] for s in row) + 8; o = np.zeros((h, w, 3)); o[:] = (98, 76, 58); x0 = 2
        for s in row:
            top = h - 6 - s.on.shape[0]
            for y, x in zip(*np.nonzero(s.cast)):
                if 0 <= top + y < h and x0 + x < w: o[top + y, x0 + x] = (72, 52, 46)
            for y, x in zip(*np.nonzero(s.on)): o[top + y, x0 + x] = s.rgb[y, x]
            ys, xs = np.nonzero(s.on); print(c, "%d wide, %d high; left %d up %d" % (xs.max() - xs.min() + 1, ys.max() - ys.min() + 1, s.ox - xs.min(), s.oy - ys.min())); x0 += s.on.shape[1] + 4
        rows.append(o)
    w = max(o.shape[1] for o in rows); out = np.zeros((sum(o.shape[0] for o in rows), w, 3)); out[:] = (98, 76, 58); y0 = 0
    for o in rows: out[y0:y0 + o.shape[0], :o.shape[1]] = o; y0 += o.shape[0]
    im = Image.fromarray(np.clip(out, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
