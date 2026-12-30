#!/usr/bin/env python3
"""
The stones that sink (decision 0230): columns of the basalt the owner chose (basalt.py), one to a tile and low, that stand in black water round a chest and go down under whoever stands on them; the cracks at their feet still hot.

    python3 -W ignore tools/mockups/sinkstone.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import basalt as B  # noqa: E402
from kit import Sheet  # noqa: E402

EMBER = np.array([(150, 44, 20), (232, 104, 30), (255, 190, 84)], float)


def step(seed):
    s = B.stand(seed, 1, 1.2, 7.4, 9, hot=0.0, moss=0.0); o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = np.asarray(s.rgb, float); o.lit = np.zeros(s.on.shape, bool)
    # Hot low down, where it comes out of the water: here and there along its foot.
    rng = np.random.default_rng(seed); ys, xs = np.nonzero(o.on)
    for x in range(xs.min(), xs.max() + 1):
        foot = ys[xs == x].max()
        if rng.random() < 0.72: k = int(rng.integers(0, 3)); o.rgb[foot, x] = EMBER[k]; o.lit[foot, x] = k > 0
        if rng.random() < 0.30: o.rgb[foot - 1, x] = EMBER[0]; o.lit[foot - 1, x] = False
    return o


WRITTEN = [("BasaltSteps", lambda: [step(k) for k in (3, 11, 24, 38)], "A stone in black water, to step on and be gone from.")]

if __name__ == "__main__":
    from PIL import Image
    o = np.zeros((40, 110, 3)); o[:] = (16, 32, 36); x = 4
    for s in WRITTEN[0][1]():
        ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; print(c - s.ox, d - s.ox, a - s.oy, b - s.oy); m = s.on[a:b, c:d]; o[34 - (b - a):34, x:x + d - c][m] = s.rgb[a:b, c:d][m]; x += d - c + 8
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((110 * 8, 320), 0).save(sys.argv[1])
