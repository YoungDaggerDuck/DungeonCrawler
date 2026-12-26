# The trunk of the old cherry (the owner, 23 December 2026: "make it not many shapes - ONE COHERENT NICE TWISTED TRUNK"). One skin from the tips of the roots to the boughs (solid.py): five strands that go round one another once from the ground to the fork, as a cloth that is wrung; at the foot each runs out into the ground the way it was turning, above they part into
# four boughs. The bark's lines follow the turn. No hollow, no rope, nothing set on it.
#
#   python3 -W ignore tools/mockups/trunk.py out.png          the trunk alone, large, beside the explorer

import os
import sys

import numpy as np
from scipy.interpolate import CubicSpline

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import blossoms as B  # noqa: E402
from brush import field  # noqa: E402
from solid import F, join, limbs, seen  # noqa: E402

STRANDS, TURN, MID = 5, 3.9, -19.0
AT = np.linspace(-2, 100, 1021); EAST_, DEEP_ = CubicSpline([0, 8, 20, 32, 44, 58, 90], [1.0, 2.8, 5.2, 2.6, -2.0, -1.0, 0])(AT).astype(F), CubicSpline([0, 10, 22, 34, 46, 60, 90], [-19, -19, -18, -19.6, -20.6, -20, -20])(AT).astype(F)          # it leans one way and comes back


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def about(x, y, z):
    """Where a place lies round the trunk's middle: how far out, and on which strand, the turn taken off."""
    q = np.clip((z + 2) * 10, 0, 1019).astype(int); u, v = x - EAST_[q], (y - DEEP_[q]) / 0.84; up = np.clip(z, 0, 100); th = np.arctan2(v, u) - TURN * (up / 62) ** 0.95; return np.hypot(u, v) + 1e-6, th + 0.22 * np.sin(2 * th + 0.7), up


def column(x, y, z):
    r, th, up = about(x, y, z); ridge = np.abs(np.cos(STRANDS / 2 * th)); wide = (11.2 + 4.6 * np.exp(-(up / 9.0) ** 1.2) + 3.0 * np.exp(-up / 17.0) + 5.0 * smooth(32, 56, up)) * (1 + 0.12 * np.sin(th + 0.6)); cleft = 0.20 + 0.10 * np.exp(-up / 8.0) + 0.12 * smooth(32, 54, up); return np.maximum((r - wide * (1 - cleft * (1 - ridge ** 0.72))) * 0.62, z - 60)


def root(way, long, thick):
    c = lambda d, a, z, r: (1.0 + d * np.cos(a), MID + 0.80 * d * np.sin(a), z, r); return [c(7, way + 0.50, 15, thick), c(13, way + 0.26, 7.0, thick * 0.94), c(13 + 0.36 * long, way + 0.04, 2.9, thick * 0.76), c(13 + 0.72 * long, way - 0.16, 0.6, thick * 0.56), c(13 + long, way - 0.26, -2.4, thick * 0.44)]


ROOTS = [root(*q) for q in ((1.16, 20, 6.2), (2.12, 20, 6.0), (3.00, 24, 5.6), (0.22, 23, 6.0), (-0.70, 15, 3.8), (-1.9, 12, 4.4), (3.95, 15, 4.6), (1.66, 13, 4.4), (0.72, 13, 4.4), (2.58, 12, 4.0))]
BOUGHS = ([(-4, -19, 31, 8.4), (-15, -17, 41, 7.2), (-32, -17, 49, 5.8), (-60, -20, 60, 4.2)], [(3, -19, 32, 8.4), (16, -17, 41, 7.0), (36, -17, 48, 5.6), (62, -20, 58, 4.2)], [(-3, -21, 40, 8), (-10, -22, 58, 6.6), (-22, -22, 78, 4.6)], [(3, -18, 40, 8), (10, -18, 57, 6.4), (23, -19, 78, 4.6)])


def skin(x, y, z):
    p = (x, y, z); d = column(x, y, z)
    for r in ROOTS: d = join(d, limbs(p, r, 2.0), 4.6)
    for b in BOUGHS: d = join(d, limbs(p, b, 3.0), 6.0)
    return d


def bark(x, y, z, n):
    """Lines that go up it and turn with it, a dark cleft between every two strands; on the roots they run out with them, on the boughs along them."""
    r, th, up = about(x, y, z); ridge = np.abs(np.cos(STRANDS / 2 * th)); high, low = smooth(40, 50, z), smooth(9, 3, z); g = field(th * 8.0 + 60, up * 0.15 + 40, 1.8, 5); t = (np.where(g > 0.66, 0.85, 0) - np.where(g < 0.32, 1.0, 0) - 1.7 * np.clip(1 - ridge / 0.26, 0, 1)) * (1 - high) * (1 - low)
    u, v = x - 1, (y - MID) / 0.80; q = field(np.arctan2(v, u) * 9 + 60, np.hypot(u, v) * 0.16 + 40, 1.8, 7); t = t + low * (np.where(q > 0.68, 0.7, 0) - np.where(q < 0.30, 0.9, 0)); q = field((x + 0.5 * z) * 0.55 + 50, z * 0.55 - 0.4 * np.abs(x) + 60, 2.4, 9); return 0.25 + t + high * (np.where(q > 0.70, 0.6, 0) - np.where(q < 0.30, 0.8, 0))


def trunk(): return seen(skin, 156, 48, 16, 84, B.CHERRY, bark, base=1.02, close=1.35)


if __name__ == "__main__":
    from PIL import Image
    from blushgrove_stress import DAY, FRONT, ground, lay
    W, H = 190, 130; s = trunk(); im = lay(ground(W, H), np.ones((H, W, 3), F) * DAY, [(s, 95, 114), (FRONT, 28, 116)]); Image.fromarray(im.astype(np.uint8)).resize((W * 9, H * 9), 0).save(sys.argv[1])
