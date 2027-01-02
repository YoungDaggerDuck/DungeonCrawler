#!/usr/bin/env python3
"""
A gallery that has been boarded up (decision 0232), in an old mine (mine.py): planks nailed across it from rock to rock, three tiles broad, the rails going on under them; the same cracked by a first blow; and what is left of it at either side
once a cart has gone through.

    python3 -W ignore tools/mockups/boards.py out.png
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import Thing, box, log  # noqa: E402
from block import ramp  # noqa: E402
from smallplaces import TIMBER  # noqa: E402

PALE = ramp("#2e1d1a", "#54362a", "#7e543a", "#a87650", "#cc9c6c", "#e4be90", "#f8e0b8")
GREY = ramp("#241e22", "#3e343a", "#5a4c50", "#786a6a", "#9a8c86", "#beb0a4", "#e0d6c8")
NAIL = ramp("#16121c", "#262230", "#3c3848", "#5a5668", "#8a869a", "#b8b4c6", "#e8e6f0")
CHALK = ramp("#b8b0a8", "#c8c0b6", "#d8d0c4", "#e4ddd2", "#eee8de", "#f6f1e8", "#fffaf2")


def plank(v, x0, x1, z0, z1, tilt=0.0, y=-3.4, thick=1.5, tones=None, tone=0.0, jag=None, seed=0):
    """A plank on edge that lies along the gallery's breadth, its middle where it says, a little aslant; `jag`: which end is broken off, and is splinters there."""
    xm, zm = (x0 + x1) / 2, (z0 + z1) / 2; c, s = math.cos(tilt), math.sin(tilt)
    def f(x, y_, z):
        a, b = (x - xm) * c + (z - zm) * s, -(x - xm) * s + (z - zm) * c; d = box(a, y_, b, x0 - xm, x1 - xm, y - thick / 2, y + thick / 2, z0 - zm, z1 - zm, 0.35)
        if jag: e = (x1 - xm) * jag; d = np.maximum(d, (a - e) * jag + 1.6 + 1.9 * np.abs(((b + 40 + seed) / 1.35) % 2 - 1))
        return d
    grain = lambda x, y_, z, n: tone + np.where(n[..., 2] > 0.7, 1.3, 0.0) - 0.7 * ((z - zm) - (x - xm) * s / c < (z0 - z1) / 2 + 1.0) * (n[..., 2] <= 0.7) - 0.55 * (np.abs(((z - zm) - (x - xm) * s / c) - 0.2 + 0.5 * np.sin(x / 5.0 + seed)) < 0.55) * (n[..., 2] <= 0.7)
    v.add(f, TIMBER if tones is None else tones, grain)


def nails(v, *spots):
    for x0, z0 in spots: v.add(lambda x, y, z, x0=x0, z0=z0: box(x, y, z, x0 - 0.7, x0 + 0.7, -2.8, -2.2, z0 - 0.6, z0 + 0.6, 0.2), NAIL, lambda x, y, z, n: 0.8)


def chalk(v, x0, z0, y=-2.55):
    """A cross somebody drew on it: no further."""
    for d in (-1, 1):
        for k in range(-3, 4): v.add(lambda x, yy, z, k=k, d=d: box(x, yy, z, x0 + k * 1.15 - 0.75, x0 + k * 1.15 + 0.75, y - 0.3, y + 0.35, z0 + d * k * 0.95 - 0.6, z0 + d * k * 0.95 + 0.6, 0.1), CHALK, lambda x, yy, z, n: 0.4)


def boards(cracked=False):
    v = Thing()
    for e in (-1, 1): log(v, (e * 20.4, -5.0, 0.4), (e * 20.0, -5.0, 23.0), 2.6, ends=False, seed=5 + e)
    if not cracked:
        plank(v, -23.6, 22.4, 3.2, 6.8, 0.02, tone=0.1, seed=1); plank(v, -22.0, 23.8, 8.2, 11.8, -0.025, tones=GREY, tone=-0.1, seed=2)
        plank(v, -23.0, 22.8, 13.4, 16.8, 0.02, tone=0.2, seed=3); plank(v, -21.4, 23.0, 18.4, 21.8, -0.03, tones=GREY, tone=-0.3, seed=4)
        plank(v, -23.0, 22.0, 10.2, 14.2, 0.36, y=-1.7, tones=PALE, tone=0.1, seed=6)
        nails(v, (-20.4, 5.0), (20.2, 4.6), (-19.8, 10.2), (20.6, 9.6), (-20.4, 15.0), (20.2, 15.2), (-19.6, 20.2), (20.4, 19.6))
        chalk(v, 7.0, 7.4, y=-2.55)
    else:
        plank(v, -23.6, 0.6, 3.2, 6.8, 0.12, tone=0.1, jag=1, seed=1); plank(v, 4.0, 22.4, 3.4, 7.0, -0.14, tone=0.1, jag=-1, seed=2)
        plank(v, -22.0, -2.0, 8.2, 11.8, -0.07, tones=GREY, tone=-0.1, jag=1, seed=2); plank(v, 1.6, 23.8, 8.0, 11.6, 0.10, tones=GREY, tone=-0.1, jag=-1, seed=5)
        plank(v, -23.0, 22.8, 13.4, 16.8, 0.02, tone=0.2, seed=3); plank(v, -21.4, 23.0, 18.4, 21.8, -0.03, tones=GREY, tone=-0.3, seed=4)
        plank(v, -23.0, 3.0, 6.6, 10.6, 0.36, y=-1.7, tones=PALE, tone=0.1, jag=1, seed=6)
        nails(v, (-20.4, 5.0), (20.2, 4.6), (-19.8, 10.2), (20.6, 9.6), (-20.4, 15.0), (20.2, 15.2), (-19.6, 20.2), (20.4, 19.6))
    return v.picture(w=54, back=10, front=3, high=26)


def stub(e):
    """What is left at one side: the post, and the ends of the planks, splinters where they broke."""
    v = Thing(); log(v, (e * 4.4, -5.0, 0.4), (e * 4.0, -5.0, 23.0), 2.6, ends=False, seed=5 + e)
    for k, (z0, z1, long_, tilt, tones) in enumerate(((3.2, 6.8, 7.5, 0.12, None), (8.2, 11.8, 4.6, -0.10, GREY), (13.4, 16.8, 8.6, 0.05, None), (18.4, 21.8, 5.2, -0.16, GREY))):
        a, b = (-7.6, -7.6 + long_ + 4) if e < 0 else (7.6 - long_ - 4, 7.6); plank(v, a, b, z0, z1, tilt * -e, tones=tones, tone=0.1, jag=-e, seed=k)
    nails(v, (e * 4.4, 5.6), (e * 4.2, 10.6), (e * 4.4, 15.6), (e * 4.2, 20.2))
    return v.picture(w=24, back=10, front=3, high=26)


WRITTEN = [("MineBoards", lambda: [boards(), boards(True)], "A gallery that has been boarded up, three tiles broad: whole, and cracked by a first blow."),
           ("MineBoardsLeft", lambda: [stub(-1), stub(1)], "What is left of it to the west and to the east, once a cart has gone through.")]

if __name__ == "__main__":
    from PIL import Image
    o = np.zeros((40, 170, 3)); o[:] = (58, 44, 40); x = 4
    for _, f, _ in WRITTEN:
        for s in f():
            ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; m = s.on[a:b, c:d]; o[36 - (b - a):36, x:x + d - c][m] = np.asarray(s.rgb)[a:b, c:d][m]; x += d - c + 6
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((170 * 8, 320), 0).save(sys.argv[1])
