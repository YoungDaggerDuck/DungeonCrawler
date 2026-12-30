#!/usr/bin/env python3
"""
A stone off the roof (decision 0231): slate, cut by planes as the lumps of ore are (orerocks.py), in six pictures from small to as large as a head, seen as it comes down.

    python3 -W ignore tools/mockups/roofstone.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import orerocks as O  # noqa: E402

SIZES = ((2.6, 3.8, 3), (3.0, 4.4, 9), (3.9, 5.4, 16), (4.2, 5.2, 5), (5.4, 7.0, 13), (5.9, 7.4, 20))


def stone(k):
    r, high, seed = SIZES[k]
    return O.drawn([O.Rock("slate", (0.0, 0.0, 0.0), r, high, seed, 6, slope=0.6 if r > 3.5 else 0.0)], "slate")


WRITTEN = [("RoofStones", lambda: [stone(k) for k in range(len(SIZES))], "A stone off the roof of the mother lode, small to large.")]

if __name__ == "__main__":
    from PIL import Image
    o = np.zeros((26, 118, 3)); o[:] = (52, 60, 88); x = 4
    for s in WRITTEN[0][1]():
        ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; m = s.on[a:b, c:d]; o[22 - (b - a):22, x:x + d - c][m] = np.asarray(s.rgb)[a:b, c:d][m]; x += d - c + 5
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((118 * 8, 208), 0).save(sys.argv[1])
