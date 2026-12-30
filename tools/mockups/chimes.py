#!/usr/bin/env python3
"""
The singing stones of the geode (milestone 29, decision 0224): one great crystal with something shut up in its heart, in each of the four colours a geode comes in, whole and sprung open; and five crystals of colours of their own, from the lowest and largest to the highest and smallest, each of which rings with one note. They are
carved by the hand that carved the crystals of the deep rock (caveforms.py: gems), so that they are of one kind with those.

    python3 -W ignore tools/mockups/chimes.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import caveforms as C  # noqa: E402
from caveforms import ramp  # noqa: E402

RED = ramp("#4c0f24", "#7e1a30", "#b52c3a", "#e2504a", "#fa8468", "#ffbea0", "#fff0e2")
AMBER = ramp("#5a2a10", "#8e4a14", "#c8741c", "#f0a030", "#ffc858", "#ffe79a", "#fff9e0")
GREEN = ramp("#0e3a2a", "#155c38", "#22884a", "#40b45c", "#78dc78", "#b8f4a4", "#f0ffe2")
BLUE = ramp("#142456", "#1c3f8a", "#2a62bc", "#4490e4", "#72bcf8", "#b0e2ff", "#eefbff")
PALE = ramp("#3c4056", "#5c6480", "#8690ac", "#b2bcd0", "#d6dfea", "#f0f6fb", "#ffffff")
NOTES = (("Red", RED), ("Amber", AMBER), ("Green", GREEN), ("Blue", BLUE), ("Pale", PALE))
HEART = ramp("#a8541c", "#f0a43a", "#ffd878", "#fff6d0")


def lit(s):
    s.lit = s.glow.on.copy() if hasattr(s.glow, "on") else np.asarray(s.glow, bool).copy(); return s


def crowd_of(rows):
    """Crystals set down by hand: across and back from the middle, which way each leans, how thick and how tall, and how it is turned."""
    def f(rng):
        out = []
        for (x, y, lx, ly, r, tall, turn) in rows: to = np.array([lx, ly, 1.0], float); out.append([x, y, to / np.linalg.norm(to), r, tall, turn, rng.random(6) * 0.35, rng.random(6)])
        return out
    return f


WHOLE = [(0, 0, 0.03, 0.02, 8.6, 46, 0.32), (-9.5, 1.5, -0.24, 0.05, 4.8, 25, 0.1), (9.8, 0.5, 0.22, 0.04, 5.2, 29, 0.5), (-4.6, 7.0, -0.16, 0.22, 3.6, 15, 0.2), (6.4, 7.4, 0.22, 0.22, 3.4, 13, 0.7), (-15.2, 4.4, -0.5, 0.12, 2.8, 12, 0.3), (15.4, 4.6, 0.5, 0.14, 2.7, 11, 0.5), (1.4, 9.0, 0.02, 0.34, 2.4, 8, 0.1)]
SPRUNG = [(-6.4, 0, -0.36, 0.02, 6.4, 38, 0.32), (7.0, -0.4, 0.42, 0.0, 6.2, 35, 0.75), (-12.5, 2.5, -0.62, 0.08, 4.2, 20, 0.1), (13.4, 2.0, 0.66, 0.06, 4.4, 22, 0.5), (-5.0, 7.2, -0.22, 0.26, 3.4, 13, 0.2), (6.8, 7.6, 0.26, 0.24, 3.2, 12, 0.7), (-16.4, 5.0, -0.7, 0.14, 2.6, 10, 0.3), (16.6, 5.2, 0.7, 0.16, 2.5, 9, 0.5), (0.6, 8.6, 0.0, 0.34, 2.8, 9, 0.1)]


def great(tones, sprung=False):
    s = C.gems(3, len(SPRUNG if sprung else WHOLE), 8.6, 46, 17, tones, crowd=crowd_of(SPRUNG if sprung else WHOLE), root=1.0); s = lit(s); H, W = s.on.shape; rows, cols = np.mgrid[0:H, 0:W]; X, Y = cols - s.ox + 0.5, rows - s.oy + 0.5
    if not sprung:                                                              # what is shut in its heart shines through it
        u, v = X - 0.6, Y + 26; d = np.abs(u) / 3.4 + np.abs(v) / 8.5
        for (k, t) in ((2.05, None), (1.0, HEART[1]), (0.66, HEART[2]), (0.34, HEART[3])):
            m = s.on & (d < k) & (np.abs(X) < 7.4)
            if t is None: s.rgb[m] = np.clip(s.rgb[m] * 0.62 + np.array(HEART[1]) * 0.34, 0, 255)
            else: s.rgb[m] = t
            s.lit |= m
    else:                                                                       # and where it was, light still stands in the gap
        for (x0, w_, t) in ((0.4, 3.2, 1), (0.4, 1.7, 2), (0.4, 0.7, 3)):
            m = (np.abs(X - x0) < w_ * np.clip((-Y - 2) / 9, 0, 1) * np.clip((Y + 27) / 12, 0, 1)) & (Y < -8); m &= ~s.on | (Y > -20); s.on |= m; s.rgb[m] = HEART[t]; s.lit |= m
    return s


SIZES = ((4.3, 23, 7.4, 5, 0), (3.9, 20, 6.9, 5, 12), (3.6, 17, 6.4, 5, 20), (3.3, 16, 6.2, 5, 18), (3.1, 15.5, 5.6, 5, 14))


def note(k):
    r, tall, wide, n, seed = SIZES[k]; return lit(C.gems(seed, n, r, tall, wide, NOTES[k][1]))


def held(k):
    s = lit(C.gems(11, 3, 2.9, 10.5, 4.4, NOTES[k][1])); s.oy -= 0; return s


HELD = [(f"a singing crystal, {n.lower()}", lambda k=k: held(k)) for k, (n, _) in enumerate(NOTES)]
WRITTEN = [("GreatCrystals", lambda: [great(t) for t in (C.ROSE, C.VIOLET, C.AQUA, C.GOLD)], "The great crystal of a geode, something shut in its heart: in the four colours."),
           ("GreatCrystalsOpen", lambda: [great(t, True) for t in (C.ROSE, C.VIOLET, C.AQUA, C.GOLD)], "The same, sprung open."),
           ("ChimeCrystals", lambda: [note(k) for k in range(5)], "The five that sing, from the lowest: red, amber, green, blue, pale.")]

if __name__ == "__main__":
    from PIL import Image
    K = 5; things = [great(C.ROSE), great(C.VIOLET, True)] + [note(k) for k in range(5)] + [held(0), held(3)]; W, H, x, y, tall = 214, 150, 4, 4, 0; o = np.zeros((H, W, 3)); o[:] = (70, 42, 78)
    for s in things:
        ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
        if x + d - c > W - 2: x, y, tall = 4, y + tall + 6, 0
        q = o[y:y + b - a, x:x + d - c]; m = s.on[a:b, c:d]; q[m] = s.rgb[a:b, c:d][m]; x += d - c + 6; tall = max(tall, b - a)
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((W * K, H * K), 0).save(sys.argv[1])
