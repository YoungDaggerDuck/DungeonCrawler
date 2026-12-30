#!/usr/bin/env python3
"""
The watchers (milestone 29; the owner chose them of picture 122, 29 December 2026): figures of old stone, hooded, that move only while nobody looks at them. Sculpted once and looked at from four sides, in three bearings: hands in their sleeves; an arm
stretched out; both raised. Their eyes are a picture of their own, since they are lit only while one looks away (Scene.Watchers.cs).

    python3 -W ignore tools/mockups/watchers.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from beds import Thing, ball, box, melt, pad, rod  # noqa: E402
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
    """One of them: `pose` 0 with its hands in its sleeves, 1 with an arm stretched out, 2 with both raised over its head. The picture, and its eyes alone. Few shapes and large ones: a robe that flares to its hem, a mantle over the shoulders, a hood with nothing in it but the dark, sleeves."""
    v = Thing(); v.more = [MOSS_]
    def here(x, y): Y = y - AXIS; return {"south": (x, Y), "north": (-x, -Y), "east": (-Y, x), "west": (Y, -x)}[side]
    # Where moss has settled: on a shoulder, on the back of a hood, at the foot; the same places from whichever side it is seen.
    beds = (((3.8, -2.2, 22.0), 4.0), ((-5.5, 6.0, 2.0), 4.2)), (((-4.8, -1.2, 21.6), 3.9), ((6.0, 4.6, 2.4), 4.2)), (((2.6, -4.6, 31.4), 3.2), ((1.0, 7.0, 2.2), 4.6))
    def mossy(lx, ly, z):
        rough = 6.0 * (field(lx + 40 + 23 * pose, ly - z + 90, 3.4, 5) - 0.5)
        return np.min([ball(lx, ly, z, c, r) for c, r in beds[pose]], axis=0) + rough < 0
    crack = lambda lx, ly, z: np.abs(lx * 0.75 + 0.62 * (z - (18, 10, 12)[pose]) + 1.1 * np.sin(z * 0.9) + (2, -1, 3)[pose]) < 0.42
    def tex(t, more=None, cracks=True):
        def g(x, y, z, n):
            q = np.full(x.shape, float(t)); lx, ly = here(x, y)
            if more is not None: q = q + more(lx, ly, z, n)
            if cracks: q = np.where(crack(lx, ly, z) & (ly > 0) & (z < (24, 17, 19)[pose]) & (z > (12, 5, 6)[pose]), q - 1.3, q)
            m = mossy(lx, ly, z)
            return np.where(m, -0.8 + 1.0 * (n[..., 2] > 0.7), q), np.where(m, 0, -1)
        return g
    add = lambda f, t, more=None, cracks=True: v.add(turned(f, side), OLD, tex(t, more, cracks))
    bow = (0.4, 2.2, 1.0)[pose]; lean = lambda z: bow * np.clip((z - 6) / 20, 0, 1) ** 1.5                          # how far it leans to whoever it looks at
    hy, hz = lean(27) + 0.3, 27.4
    # The hood: round, its peak fallen back; cut off aslant before the face, so that the dark in it is seen from beside too.
    whole = lambda x, y, z: melt(pad(x, y, z, (0, hy, hz), (6.5, 6.2, 6.6), 2.2), pad(x, y, z, (0, hy - 4.2, hz + 3.7), (2.8, 3.8, 2.7), 2.0), 2.6)
    cut = lambda x, y, z: (y - (hy + 2.6 + 0.62 * (z - hz))) * 0.85
    hollow = lambda x, y, z: pad(x, y, z, (0, hy + 4.6, hz - 1.2), (4.7, 7.0, 5.2), 2.3)
    hood = lambda x, y, z: np.maximum(np.maximum(whole(x, y, z), cut(x, y, z)), -hollow(x, y, z))
    # The mantle, and the hem that stands off the robe.
    hem = lambda x, y: 15.0 - 0.12 * y + 0.3 * np.sin(np.arctan2(x, y) * 5)
    def mantle(x, y, z):
        w = np.clip((24 - z) / 9, 0, 1); r = 3.2 + 4.3 * np.sin(w * 1.5708) ** 0.9
        return np.maximum(np.hypot(x * 0.95, y - lean(z)) - r, np.maximum(z - 24, hem(x, y) - z)) * 0.8
    # The robe, in five folds that run down it and spread at the foot.
    fold = lambda x, y, z: np.cos(np.arctan2(x, y - lean(z)) * 5)
    def robe(x, y, z):
        w = np.clip((15 - z) / 11.6, 0, 1); r = 4.6 + 2.3 * w ** 1.7 + (0.25 + 0.75 * w) * fold(x, y, z)
        return np.maximum(np.hypot(x, y - lean(z)) - r, np.maximum(z - 20, 3.2 - z)) * 0.75
    # What it stands on: a slab of its own.
    v.add(lambda x, y, z: box(x, y, z, -8.9, 8.9, AXIS - 7.0, AXIS + 8.0, 0, 3.4, 1.0), BASE, tex(0.1, lambda lx, ly, z, n: np.where(n[..., 2] > 0.7, np.where(robe(lx, ly, np.maximum(z, 3.6)) < 1.2, -2.2, 0.0), 0.0), False))
    add(robe, 0.0, lambda x, y, z, n: np.where(fold(x, y, z) < -0.35, -1.1, np.where(fold(x, y, z) > 0.75, 0.5, 0.0)) - 1.5 * (z > hem(x, y) - 2.4))
    add(mantle, 0.3, lambda x, y, z, n: np.where(z < hem(x, y) + 1.3, 0.9, 0.0) - 1.5 * (whole(x, y, z) < 1.7))
    add(hood, 0.35, lambda x, y, z, n: np.where((np.abs(cut(x, y, z)) < 1.0) | (hollow(x, y, z) < 0.9), 0.9, 0.0))
    v.add(turned(lambda x, y, z: pad(x, y, z, (0, hy + 1.0, hz - 1.0), (5.1, 4.7, 5.3), 2.3), side), SLATE_, lambda x, y, z, n: -3.8)
    def sleeve(s, elbow, hand, wide, hangs, bare=None):
        """An arm in a sleeve that widens to the wrist and hangs from it, dark within; and a hand of stone with three fingers."""
        sh = np.array((s * 4.6, lean(19) + 0.4, 19.4)); e, h = np.array(elbow, float), np.array(hand, float); long = np.linalg.norm(h - e); d = (h - e) / long
        along = lambda x, y, z: ((x - e[0]) * d[0] + (y - e[1]) * d[1] + (z - e[2]) * d[2]) / long
        def cloth(x, y, z):
            t = np.clip(along(x, y, z), 0, 1); r = 2.2 + (wide - 2.2) * t; cx, cy, cz = (e[i] + (h[i] - e[i]) * t for i in range(3)); dz = z - cz
            drop = np.where(dz < 0, np.maximum(-dz - hangs * (0.25 + 0.75 * t), 0), dz)
            return np.maximum(np.sqrt((x - cx) ** 2 + (y - cy) ** 2 + drop ** 2) - r, (along(x, y, z) - 1.0) * long) * 0.75
        add(lambda x, y, z: melt(rod(x, y, z, tuple(sh), tuple(e), 2.4), cloth(x, y, z), 1.0), 0.35, lambda x, y, z, n: np.where(np.abs((along(x, y, z) - 1) * long) < 1.2, 0.9, 0.0), False)
        v.add(turned(lambda x, y, z: pad(x, y, z, tuple(h + d * 0.2 + np.array((0, 0, -hangs * 0.45))), (wide * 0.66, wide * 0.66, wide * 0.5 + hangs * 0.45), 2.3), side), SLATE_, lambda x, y, z, n: -3.2)
        w = h + d * 2.2; across = np.array((1.0, 0, 0))
        if bare is not None:
            w = np.array(bare, float); add(lambda x, y, z: rod(x, y, z, tuple(h), tuple(w), 1.55), 0.6, None, False); d = (w - h) / np.linalg.norm(w - h)
        add(lambda x, y, z: pad(x, y, z, tuple(w), (1.9, 1.9, 1.8), 2.2), 0.8, None, False)
        for q in (-1, 0, 1):
            a_, b_ = w + across * q * 1.2 + d * 0.8, w + across * q * (1.9 if bare is None else 2.6) + d * (3.9 - 0.5 * abs(q)) + np.array((0, 0.0 if bare is None else 1.2, 0))
            add(lambda x, y, z, a=a_, b=b_: rod(x, y, z, tuple(a), tuple(b), 0.75), 1.2, None, False)
    joined = lambda s: ((s * 6.3, 4.4 + lean(13), 15.2), (s * 1.9, 8.4 + lean(12), 13.0))
    if pose == 0:
        # Its hands in its sleeves, before it.
        for s in (-1, 1):
            a, b = joined(s); add(lambda x, y, z, a=a, b=b: rod(x, y, z, a, b, 2.6), 0.9, lambda x, y, z, n: np.where(np.abs(x) < 0.7, -2.8, np.where(np.abs(x) < 1.9, 0.7, 0.0)), False)
    elif pose == 1:
        a, b = joined(-1); add(lambda x, y, z: rod(x, y, z, a, b, 2.6), 0.7, None, False)
        sleeve(1, (5.6, 5.0, 18.4), (4.2, 11.0, 19.6), 2.8, 3.4)
    else:
        # Raised: the sleeves have slid down to the elbows, and hang there; the arms are bare.
        for s in (-1, 1):
            sleeve(s, (s * 6.6, 3.0, 19.6), (s * 8.4, 5.4, 22.6), 2.9, 4.2, bare=(s * 9.8, 6.4, 35.6))
    s_ = v.picture(w=34, back=22, front=12, high=44); s_.lit = np.zeros(s_.on.shape, bool)
    # Its eyes: two small lights in the dark of the hood, one from beside, none from behind.
    eyes = Sheet(s_.on.shape[1], s_.on.shape[0], s_.ox, s_.oy); eyes.lit = np.zeros(s_.on.shape, bool)
    row = s_.oy + int(round({"south": AXIS + hy + 5.0, "north": 0, "east": AXIS + 1.0, "west": AXIS + 1.0}[side] - hz)); lie = {"south": (-3, 2), "north": (), "east": (int(round(hy)) + 3,), "west": (-int(round(hy)) - 5,)}[side]
    for x in lie:
        for j, tone in ((0, 5), (1, 4)):
            for d in (0, 1):
                r, c = row + j, s_.ox + x + d
                if s_.on[r, c]: eyes.on[r, c] = eyes.lit[r, c] = True; eyes.rgb[r, c] = GLOWCAP[tone]
    return s_, eyes


WRITTEN = [("Watchers", lambda: [watcher(p, s)[0] for p in range(3) for s in SIDES], "The watchers: hands in their sleeves, an arm stretched out, both raised; each looking south, east, north and west."),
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
