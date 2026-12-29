#!/usr/bin/env python3
"""
What grows round the blind lake and lives in it (milestone 29; the owner, 30 December 2026: "some nice smaller fish around in there and … something light that algae that lights up or something"): light weed, low tufts a tile wide with a bead at each tip, dim until somebody goes by; its light is told apart (`lit`), so that the game says how
much of it there is just now. The fish and the light in the water are the client's (OpenWater.Lights.cs).

    python3 -W ignore tools/mockups/lake.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from kit import Sheet  # noqa: E402

DIM = [[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in ("#1a3148", "#23465e", "#2f6276", "#418890", "#66b4ac")]
LIGHT = [[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in ("#1f7f92", "#30b4bc", "#66e4dc", "#c4fff2")]


def weed(k):
    """A tuft of it: strands that stand up out of one place and hang over, each with a bead at its tip. Twice: as it is in the dark, and what of it shines."""
    rng = np.random.default_rng(141 + 7 * k); W, H = 22, 20; dim, light = Sheet(W, H, 11, 17), Sheet(W, H, 11, 17)
    # Five or six of them, the tall ones in the middle, each bent its own way.
    many = 5 + k % 2; strands = []
    for n in range(many):
        u = (n + 0.5) / many * 2 - 1; strands.append((n % 2, u * 2.6, (11.5 - 5.0 * abs(u) + rng.uniform(-1.6, 1.0)), u * 5.4 + rng.uniform(-0.8, 0.8)))
    for x in range(-4, 5):
        for y in range(0, 2):
            if abs(x) + 2 * y < 5: r, c = dim.oy - y, dim.ox + x; dim.on[r, c] = True; dim.rgb[r, c] = DIM[0]
    for near, bx, long_, lean in sorted(strands):
        by = near * 1.0; steps = int(long_ * 4); c = r = 0
        for s in range(steps + 1):
            f = s / steps; x = bx + lean * f ** 2.0; y = by - long_ * f + 2.4 * f ** 5; c, r = dim.ox + int(np.floor(x + 0.5)), dim.oy + int(np.floor(y))
            if not (0 <= c < W and 0 <= r < H): continue
            t = 1 if f < 0.35 else 2 if f < 0.75 else 3
            dim.on[r, c] = True; dim.rgb[r, c] = DIM[t if near else max(0, t - 1)]
            if f > 0.30: light.on[r, c] = True; light.rgb[r, c] = LIGHT[0 if f < 0.62 else 1]
        way = 1 if lean >= 0 else -1
        for (dx, dy, t) in ((0, 0, 4), (way, 0, 3), (0, 1, 3), (way, 1, 2)):
            cc, rr = c + dx, r + dy
            if 0 <= cc < W and 0 <= rr < H: dim.on[rr, cc] = True; dim.rgb[rr, cc] = DIM[t]; light.on[rr, cc] = True; light.rgb[rr, cc] = LIGHT[3 if t == 4 else 2 if t == 3 else 1]
    for s_ in (dim, light): s_.lit = np.zeros(s_.on.shape, bool)
    return dim, light


WRITTEN = [("LightWeeds", lambda: [weed(k)[0] for k in range(5)], "Light weed, as it is in the dark."), ("LightWeedsLit", lambda: [weed(k)[1] for k in range(5)], "What of it shines when somebody goes by.")]


def held():
    """A sprig of it, lit, as it lies in the bag."""
    d, l = weed(1); d.rgb[l.on] = l.rgb[l.on]; return d


def heavy():
    """What hangs on a line that has hold of something heavy: a knot of weed on a ring of iron. (It is never in a bag.)"""
    s = Sheet(14, 14, 7, 13); s.lit = np.zeros((14, 14), bool); y, x = np.mgrid[0:14, 0:14]; r = np.hypot(x - 6.5, y - 6.5); m = np.abs(r - 4.2) < 1.2; s.on[m] = True; s.rgb[m] = [94, 104, 124]; up = m & (y < 6); s.rgb[up] = [150, 162, 178]; return s


HELD = [("light weed", held), ("something heavy", heavy)]


if __name__ == "__main__":
    from PIL import Image
    k = 7; back = (40, 56, 92); o = Image.new("RGB", (5 * 24 * k, 2 * 21 * k), back)
    for n in range(5):
        d, l = weed(n)
        for row, both in enumerate((False, True)):
            im = np.zeros((*d.on.shape, 3), np.uint8) + np.array(back, np.uint8); im[d.on] = d.rgb[d.on]
            if both: im[l.on] = l.rgb[l.on]
            o.paste(Image.fromarray(im).resize((im.shape[1] * k, im.shape[0] * k), Image.NEAREST), (n * 24 * k + 6, row * 21 * k + 6))
    o.save(sys.argv[1]); print(o.size)
