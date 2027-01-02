#!/usr/bin/env python3
"""
What a raven camp is made of, as the game wants it (milestone 29, decision 0216; picture 118, which the owner chose): newplaces.py and the tavern's yard draw it; here it is put together for export_props.py: a fire in frames and gone out, a cage in two halves so that whoever sits in it is drawn between them, a
bell in three places of its swing.

    python3 -W ignore tools/mockups/campkit.py out.png [names]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import newplaces as N  # noqa: E402
import stoves  # noqa: E402
import tavern_rooms as R  # noqa: E402
import tavern_yard as Y  # noqa: E402
import tearoom as E  # noqa: E402
from beds import BARK, STRAW, Thing, ball, rod  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import BLACK_IRON, BONE, RAVEN  # noqa: E402

FRAMES = 6


def first(s): return s[0] if isinstance(s, tuple) else s


def copied(s):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.rgb[:], o.on[:] = s.rgb, s.on; return o


def hot(s):
    rgb = np.asarray(s.rgb, int); return s.on & (rgb[..., 0] > 190) & (rgb[..., 0] - rgb[..., 2] > 70)


def fire(k):
    """The fire in its ring of stones, a frame of its burning."""
    s = copied(first(Y.campfire(k / FRAMES))); rgb = np.asarray(s.rgb, int); s.lit = hot(s) & (np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][1] < s.ox + 13); return s


def cold():
    """The same, gone out: the stones behind the flames, ash, and a few black ends."""
    was, Y.flames = Y.flames, lambda *a, **k: None
    try: s = copied(first(Y.campfire(0.0)))
    finally: Y.flames = was
    h = hot(s) & (np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][1] < s.ox + 13); yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]; s.rgb[h] = (52, 47, 54); s.rgb[h & ((xx * 7 + yy * 13) % 5 == 0)] = (92, 86, 92); return s


BRASS = N.BRASS if hasattr(N, "BRASS") else stoves.GOLD


def bell(way=0):
    """What wakes the whole camp: a bell on a crooked post, and a rope down from its tongue; swung to one side or the other."""
    v = Thing(); turn = -0.30 * way; c, s_ = np.cos(turn), np.sin(turn); px, pz = -4.0, 29.4
    v.add(lambda x, y, z: rod(x, y, z, (6.0, -4.0, 0), (5.0, -4.0, 31), 1.7), BARK, lambda x, y, z, n: 0.0); v.add(lambda x, y, z: rod(x, y, z, (6.4, -4.0, 29.4), (-6.0, -4.0, 31.6), 1.4), BARK, lambda x, y, z, n: 0.3); v.add(lambda x, y, z: rod(x, y, z, (4.8, -4.0, 22.4), (0.0, -4.0, 29.6), 1.0), BARK, lambda x, y, z, n: 0.2)
    prof = lambda z: 2.0 + 3.6 * np.clip((27.6 - z) / 8.4, 0, 1) ** 1.8 + 1.2 * np.clip((20.6 - z) / 1.4, 0, 1)
    def hung(f): return lambda x, y, z: f(px + (x - px) * c - (z - pz) * s_, y, pz + (x - px) * s_ + (z - pz) * c)
    v.add(hung(lambda x, y, z: np.maximum(np.hypot(x + 4.0, y + 3.6) - prof(z), np.maximum(z - 28.2, 19.2 - z))), BRASS, lambda x, y, z, n: 0.0); v.add(hung(lambda x, y, z: ball(x, y, z, (-4.0 - 0.9 * way, -3.4, 18.4), 1.6)), BLACK_IRON, lambda x, y, z, n: 0.6)
    v.add(hung(lambda x, y, z: rod(x, y, z, (-4.0 - 0.9 * way, -3.2, 17.6), (-4.6 - 1.8 * way, -2.8, 5.0), 0.55)), STRAW, lambda x, y, z, n: 0.5); v.add(hung(lambda x, y, z: ball(x, y, z, (-4.6 - 1.8 * way, -2.8, 4.6), 1.3)), STRAW, lambda x, y, z, n: 0.4)
    return v.picture(w=26, back=8, front=3, high=35)


def feather():
    """In the bag: a feather out of a thief's mask."""
    v = Thing()
    a, b = np.array((-5.2, -1.0, 1.0)), np.array((5.6, -1.0, 13.0)); d = (b - a) / np.linalg.norm(b - a); side = np.array((d[2], 0, -d[0]))
    def vane(x, y, z):
        q = (x - a[0]) * d[0] + (z - a[2]) * d[2]; w = (x - a[0]) * side[0] + (z - a[2]) * side[2]; u = np.clip(q / 16.0, 0, 1); wide = 3.6 * np.sin(np.pi * np.clip((u - 0.12) / 0.88, 0, 1) ** 0.8) ** 0.8 * (u > 0.14)
        return np.maximum(np.abs(w) - wide, np.maximum(np.abs(y + 1) - 0.8, np.maximum(-q, q - 16.2))) * 0.8
    v.add(vane, RAVEN, lambda x, y, z, n: 1.2 + 1.4 * (((x - a[0]) * side[0] + (z - a[2]) * side[2]) < 0) - 1.4 * (np.mod((x - a[0]) * d[0] + (z - a[2]) * d[2] + 0.7 * np.abs((x - a[0]) * side[0] + (z - a[2]) * side[2]), 3.4) < 0.7))
    v.add(lambda x, y, z: rod(x, y, z, a - 1.6 * d, b - 2.0 * d, 0.55), BONE, lambda x, y, z, n: 0.4); return v.picture(w=18, back=4, front=2, high=18)


def shining(s, least):
    """What of a picture burns or glows, by how bright and warm it is."""
    rgb = np.asarray(s.rgb, int); s = copied(s); s.lit = s.on & (rgb[..., 0] > least) & (rgb[..., 0] - rgb[..., 2] > 60); return s


WRITTEN = [
    ("CampFires", lambda: [fire(k) for k in range(FRAMES)] + [cold()], "Their fire, in frames, and gone out."),
    ("CageBacks", lambda: [first(N.cage())], "A cage's floor and back."), ("CageFronts", lambda: [first(N.cage_front()), first(N.cage_front(True))], "Its front, shut and open."),
    ("CampBanners", lambda: [first(N.banner())], "Their cloth on a pole."), ("CampBells", lambda: [bell(w) for w in (0, -1, 1)], "The bell, still and swung either way."), ("CampLoots", lambda: [first(N.loot(0))], "What they have carried together."),
    ("CampDice", lambda: [first(N.dice_crate())], "A crate with a game on it."), ("CampBenches", lambda: [first(Y.log_seat(30))], "A log to sit on."), ("CampChairs", lambda: [first(R.porch_chair())], "Somebody's good chair."), ("CampSacks", lambda: [first(E.sack())], "A sack."),
]
HELD = [("raven-feather", feather)]
THINGS = {n: f for n, f, _ in WRITTEN}

if __name__ == "__main__":
    from PIL import Image
    k = 5; names = sys.argv[2:] or list(THINGS); row = [s for n in names for s in (THINGS[n]() if n in THINGS else [dict(HELD)[n]()])]; w = sum(s.on.shape[1] + 4 for s in row); h = max(s.on.shape[0] for s in row) + 4; o = np.zeros((h, w, 3)); o[:] = (120, 96, 70); x0 = 2
    for s in row:
        for y, x in zip(*np.nonzero(s.on)): o[h - 2 - s.on.shape[0] + y, x0 + x] = s.rgb[y, x]
        x0 += s.on.shape[1] + 4
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im.resize((im.width * k, im.height * k), 0).save(sys.argv[1]); print(im.size)
