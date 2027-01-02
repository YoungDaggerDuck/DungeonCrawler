#!/usr/bin/env python3
"""
The great bell (decision 0234): bronze gone green, as tall as somebody and a half, hung from an oak beam between two posts of the old stone, three tiles broad; a rope to pull. In five pictures, from one side of its swing to the other.

    python3 -W ignore tools/mockups/greatbell.py out.png
"""

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from beds import Thing, ball, box, log, rod  # noqa: E402
from block import ramp  # noqa: E402
from chests import IRON  # noqa: E402
from mine import ROPE  # noqa: E402
from smallplaces import STONE, TIMBER  # noqa: E402

BRONZE = ramp("#23140f", "#472a18", "#734a20", "#a5742c", "#d2a044", "#f0ce78", "#fff6d2")
GREEN = ramp("#122622", "#1e3e38", "#2f5c50", "#488070", "#6ca694", "#9ccbb6", "#d6f0e0")
AT, PIVOT, Y0 = 0.0, 37.0, -7.0
PROFILE = ((6.6, 13.2), (8.4, 13.0), (10.6, 11.4), (14.0, 9.9), (19.0, 9.0), (24.0, 8.3), (27.0, 7.0), (29.0, 4.4), (30.0, 2.0))


def noise(x, y, z, s): return np.sin(x * 0.52 + s) * np.cos(y * 0.6 + 1.7 * s) + np.sin(z * 0.30 + x * 0.24 + 2.1 * s) + 0.45 * np.sin(x * 1.13 - z * 0.71 + s)


def bell(k=0.0, hangs=True):
    v = Thing(); a = 0.17 * k; c, s = math.cos(a), math.sin(a)
    for e in (-1, 1):
        v.add(lambda x, y, z, e=e: box(x, y, z, e * 21.5 - 3.2, e * 21.5 + 3.2, Y0 - 3.2, Y0 + 3.2, 0, 36.0, 0.8), STONE, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 1.3, 0.7) - 0.8 * (np.abs(np.mod(z + 1.0, 9.0) - 4.5) > 3.9) + 0.35 * np.sin(z * 0.7 + x))
        v.add(lambda x, y, z, e=e: box(x, y, z, e * 21.5 - 4.6, e * 21.5 + 4.6, Y0 - 4.6, Y0 + 4.6, 0, 4.2, 0.9), STONE, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 1.3, 0.5))
        v.add(lambda x, y, z, e=e: box(x, y, z, e * 21.5 - 4.2, e * 21.5 + 4.2, Y0 - 4.2, Y0 + 4.2, 34.4, 37.4, 0.7), STONE, lambda x, y, z, n: np.where(n[..., 2] > 0.7, 1.5, 0.8))
    log(v, (-28.0, Y0, 40.2), (28.0, Y0, 40.2), 3.3, ends=False, seed=11)
    for e in (-1, 1): v.add(lambda x, y, z, e=e: np.maximum(np.abs(x - e * 9.0) - 1.2, np.hypot(y - Y0, z - 40.2) - 3.8), IRON, lambda x, y, z, n: 0.3)

    def turned(x, z): dx, dz = x - AT, z - PIVOT; return dx * c + dz * s, -dx * s + dz * c + PIVOT

    def shell(x, y, z):
        u, w = turned(x, z); r = np.interp(w, [p[0] for p in PROFILE], [p[1] for p in PROFILE]); d = (np.hypot(u, (y - Y0) / 0.86) - r) * 0.6
        return np.maximum(d, np.maximum(PROFILE[0][0] - w, w - PROFILE[-1][0]))

    def cast(x, y, z, n):
        u, w = turned(x, z); t = np.where(n[..., 2] > 0.75, 0.5, 0.0)
        for z0, tone in ((9.4, 1.0), (10.6, -1.1), (13.2, 0.8), (14.3, -0.9), (24.6, 0.9), (25.8, -0.9)): t = t + tone * (np.abs(w - z0) < 0.55)
        # Three rings about a point, one in the other, in front: what it is for.
        r = np.hypot(u, (w - 19.2)); t = t + np.where((y > Y0) & (r < 4.6), np.where(np.abs(np.mod(r, 1.9) - 0.6) < 0.5, 1.5, -0.7), 0.0)
        return t
    v.add(shell, BRONZE, cast)
    v.add(lambda x, y, z: np.maximum(shell(x, y, z) - 0.12, 1.02 - noise(turned(x, z)[0], y, turned(x, z)[1], 3.0)), GREEN, lambda x, y, z, n: -0.1 + 0.4 * (n[..., 2] > 0.75))
    # What it hangs by; and its clapper, a little behind it.
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(turned(x, z)[0]) - 2.6, np.abs(y - Y0) - 1.5), np.abs(turned(x, z)[1] - 32.6) - 3.6), BRONZE, lambda x, y, z, n: -0.9)
    b = 0.24 * k if hangs else 0; px, pz = AT + math.sin(b) * 31.6, PIVOT - math.cos(b) * 31.6
    v.add(lambda x, y, z: ball(x, y, z, (px, Y0, pz), 2.5), IRON, lambda x, y, z, n: 0.2)
    # The rope, from the end of the beam down in front of the right post, with a knot to hold.
    v.add(lambda x, y, z: rod(x, y, z, (15.2 + 0.7 * k, Y0 + 3.6, 40.6), (15.0 - 0.4 * k, Y0 + 4.2, 11.0), 0.75), ROPE, lambda x, y, z, n: 0.9 * (np.mod(z + x, 2.4) < 1.0) - 0.3)
    v.add(lambda x, y, z: ball(x, y, z, (15.0 - 0.4 * k, Y0 + 4.2, 10.0), 1.9), ROPE, lambda x, y, z, n: 0.3)
    return v.picture(w=66, back=16, front=4, high=46)


WRITTEN = [("GreatBells", lambda: [bell(k) for k in (0, 1, 2, -1, -2)], "The great bell: at rest, and swung to one side and to the other.")]

if __name__ == "__main__":
    from PIL import Image
    o = np.zeros((66, 5 * 72, 3)); o[:] = (74, 66, 72); x = 4
    for s in WRITTEN[0][1]():
        ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; m = s.on[a:b, c:d]; o[62 - (b - a):62, x:x + d - c][m] = np.asarray(s.rgb)[a:b, c:d][m]; x += d - c + 6
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((5 * 72 * 5, 330), 0).save(sys.argv[1])
