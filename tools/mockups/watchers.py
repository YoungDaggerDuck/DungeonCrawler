#!/usr/bin/env python3
"""
The watchers (milestone 29; the owner chose them of picture 122, 29 December 2026): figures of old stone, hooded, that move only while nobody looks at them. Sculpted once and looked at from four sides, in three bearings: hands folded; one put
out; and both raised. Their eyes are a picture of their own, since they are lit only while one looks away (Scene.Watchers.cs).

    python3 -W ignore tools/mockups/watchers.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from beds import Thing, ball, box, pad, rod  # noqa: E402
from brush import field, specks  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import GLOWCAP, MOSS_, SLATE_, ramp  # noqa: E402

OLD = ramp("#232332", "#3a3b4c", "#565969", "#787c8d", "#9ca1ab", "#c2c5c6", "#ebeadc")
BASE = ramp("#1e1e2c", "#30313f", "#474959", "#646777", "#868a98", "#aaafb4", "#d6d8d0")
SIDES = ("south", "east", "north", "west")   # (as Game.Content.SpotWay has them)
AXIS = -7.2                      # where the middle of one stands, up the screen from its foot


def turned(f, side):
    """A shape told as if it looked at us, looking to one of four sides."""
    def g(x, y, z):
        Y = y - AXIS
        lx, ly = {"south": (x, Y), "north": (-x, -Y), "east": (-Y, x), "west": (Y, -x)}[side]
        return f(lx, ly, z)
    return g


def watcher(pose, side):
    """One of them: `pose` 0 with its hands folded, 1 with one hand put out, 2 with both raised. The picture, and its eyes alone."""
    v = Thing(); v.more = [MOSS_]; seed = 3 * pose + SIDES.index(side)
    moss = lambda x, y, z: (field(x + 40, y - z + 60 + 31 * pose, 4.6, 5) + np.clip((7 - z) * 0.055, 0, 0.36)) > 0.735
    crack = lambda x, y, z: np.abs(field(x + 50 + 7 * seed, y - z + 90, 9.0, 4) - 0.5) < 0.020
    def tex(t, folds=None):
        def g(x, y, z, n):
            q = np.full(x.shape, float(t))
            if folds is not None: q = q + folds(x, y, z)
            q = np.where(crack(x, y, z), q - 1.1, q); m = moss(x, y, z)
            return np.where(m, -0.9 + 0.5 * (n[..., 2] > 0.4), q), np.where(m, 0, -1)
        return g
    add = lambda f, t, folds=None: v.add(turned(f, side), OLD, tex(t, folds))
    # What it stands on: a slab of its own, worn at its corners.
    v.add(lambda x, y, z: box(x, y, z, -8.6, 8.6, AXIS - 6.6, AXIS + 6.8, 0, 3.4, 0.9), BASE, lambda x, y, z, n: np.where(n[..., 2] > 0.7, np.where((y > AXIS + 5.4) | (x < -7.3), 0.4, -2.0), np.where(z > 2.5, 0.2, -0.9)) - 0.8 * crack(x, y, z))
    bow = (1.0, 0.6, 3.4)[pose]                    # how far it leans
    lean = lambda z: bow * np.clip((z - 6) / 22, 0, 1) ** 1.6
    # The robe: broad at its hem, drawn in at the cord, with folds that run down it and stand out at the foot.
    def robe(x, y, z):
        a = np.arctan2(x, y - lean(z)); w = np.clip((14 - z) / 11, 0, 1); f = np.abs(np.sin(a * 4 + 0.5))
        r = 5.3 + 0.7 * w ** 1.3 + 1.0 * w * (f ** 1.6 - 0.45)
        return np.maximum(np.hypot(x, (y - lean(z)) * 1.08) - r, np.maximum(z - 22.5, 3.0 - z))
    groove = lambda x, y, z: np.where(np.abs(np.sin(np.arctan2(*{"south": (x, y - AXIS), "north": (-x, AXIS - y), "east": (AXIS - y, x), "west": (y - AXIS, -x)}[side]) * 4 + 0.5)) < 0.26, -0.9, 0.1) * (z < 12.6)
    add(robe, 0.0, groove); add(lambda x, y, z: pad(x, y, z, (0, lean(19) - 0.3, 19.2), (6.7, 5.2, 4.8), 2.3), 0.1)
    add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, (y - lean(z)) * 1.08) - 5.6) - 0.9, np.abs(z - 13.6) - 0.75), 0.9)
    # The hood: a peak that hangs forward, cut away before the face; and in it nothing but the dark.
    hy, hz = lean(28) + 0.2, (27.4, 28.6, 28.2)[pose]
    cut = lambda x, y, z: y - (hy + 1.0 + 0.55 * (z - hz))
    hood = lambda x, y, z: np.minimum(pad(x, y, z, (0, hy, hz), (6.0, 5.9, 7.0), 2.15), pad(x, y, z, (0, hy - 4.0, hz + 4.4), (2.8, 4.2, 3.4), 2.0))
    brow = lambda x, y, z: pad(x, y, z, (0, hy + 3.4, hz + 4.2), (4.4, 3.6, 2.3), 2.2)
    add(lambda x, y, z: np.maximum(np.minimum(np.maximum(hood(x, y, z), cut(x, y, z)), brow(x, y, z)), -pad(x, y, z, (0, hy + 4.6, hz - 1.6), (4.2, 6.0, 5.0), 2.4)), 0.3)
    # (Round its opening the hood has a hem, a tone lighter.)
    add(lambda x, y, z: np.maximum(np.maximum(hood(x, y, z) - 0.35, np.abs(cut(x, y, z) + 0.5) - 0.75), -pad(x, y, z, (0, hy + 4.6, hz - 1.2), (4.2, 6.0, 5.2), 2.4)), 1.0)
    v.add(turned(lambda x, y, z: pad(x, y, z, (0, hy + 1.0, hz - 1.8), (4.4, 3.9, 5.0), 2.4), side), SLATE_, lambda x, y, z, n: -3.8)
    # Arms in sleeves that hang, and the hands.
    def arm(s, elbow, hand, fingers=0, hangs=0.0):
        sh = np.array((s * 5.7, lean(20) + 0.2, 20.6)); elbow, hand = np.array(elbow, float), np.array(hand, float)
        add(lambda x, y, z: rod(x, y, z, tuple(sh), tuple(elbow), 2.1), 0.2); add(lambda x, y, z: rod(x, y, z, tuple(elbow), tuple(hand), 2.3), 0.4)
        # (What hangs of the sleeve below the arm.)
        if hangs:
            for t in (0.35, 0.65, 0.95): p = elbow + (hand - elbow) * t; add(lambda x, y, z, p=p, t=t: rod(x, y, z, tuple(p), (p[0], p[1], p[2] - hangs * (0.45 + 0.6 * t)), 1.5), -0.2)
        d = hand - elbow; d /= max(1e-6, np.linalg.norm(d)); w = hand + d * 2.0; add(lambda x, y, z: ball(x, y, z, tuple(w), 1.6), 1.1)
        for k in range(fingers):
            side_ = np.array(((k - (fingers - 1) / 2) * 1.5, 0.0, 0.0)); a, b = w + side_ * 0.7 + d * 0.8, w + side_ * 1.6 + d * 4.6 + np.array((0, 0.8, 0.2))
            add(lambda x, y, z, a=a, b=b: rod(x, y, z, tuple(a), tuple(b), 0.62), 1.5)
    if pose == 0:
        for s in (-1, 1): arm(s, (s * 6.4, 2.4, 15.4), (s * 1.8, 5.6, 14.8), hangs=4.0)
    elif pose == 1:
        arm(-1, (-6.4, 2.0, 15.2), (-2.4, 5.4, 14.0), hangs=4.0); arm(1, (7.2, 3.8, 19.4), (6.2, 9.0, 21.6), fingers=3, hangs=5.0)
    else:
        for s in (-1, 1): arm(s, (s * 9.4, 3.4, 25.0), (s * 9.8, 6.4, 33.6), fingers=3, hangs=6.5)
    s_ = v.picture(w=34, back=22, front=10, high=44); s_.lit = np.zeros(s_.on.shape, bool)
    # Its eyes: two small lights in the dark of the hood, one from beside, none from behind.
    eyes = Sheet(s_.on.shape[1], s_.on.shape[0], s_.ox, s_.oy); eyes.lit = np.zeros(s_.on.shape, bool)
    up = hz - 0.6; places = {"south": ((-2.4, 0), (1.6, 0)), "north": (), "east": ((2.4, 0),), "west": ((-3.2, 0),)}[side]
    fx = {"south": 0.0, "north": 0.0, "east": hy, "west": -hy}[side]; fy = {"south": AXIS + hy + 3.0, "north": 0, "east": AXIS, "west": AXIS}[side]
    for x, _ in places:
        r, c = s_.oy + int(round(fy - up)), s_.ox + int(round(x + fx))
        for j, tone in ((0, 5), (1, 4)):
            for d in (0, 1):
                if s_.on[r + j, c + d]: eyes.on[r + j, c + d] = eyes.lit[r + j, c + d] = True; eyes.rgb[r + j, c + d] = GLOWCAP[tone]
    return s_, eyes


WRITTEN = [("Watchers", lambda: [watcher(p, s)[0] for p in range(3) for s in SIDES], "The watchers: hands folded, one put out, both raised; each looking south, east, north and west."),
           ("WatcherEyes", lambda: [watcher(p, s)[1] for p in range(3) for s in SIDES if s != "north"], "Their eyes, for each of those but the ones that look away.")]


if __name__ == "__main__":
    from PIL import Image
    k = 5; back = (70, 66, 78); W, H = 42, 62; o = Image.new("RGB", (4 * W * k, 3 * H * k), back)
    for p in range(3):
        for i, side in enumerate(SIDES):
            s_, eyes = watcher(p, side); im = np.zeros((*s_.on.shape, 3), np.uint8) + np.array(back, np.uint8)
            im[s_.on] = np.clip(s_.rgb[s_.on], 0, 255); im[eyes.on] = np.clip(eyes.rgb[eyes.on], 0, 255)
            im = im[s_.oy + 6 - H + 2:s_.oy + 6]; q = Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), Image.NEAREST); o.paste(q, (i * W * k + 6, p * H * k + 6))
    o.save(sys.argv[1]); print(o.size)
