"""
What a bow, a crossbow and a thrown thing need beside the parts of a sword (swordart/hand.py): rods along any line, rounds, folds of paper. Along the thing is A, to where it points, and across it C, both in pixels from the hand.
"""

import math
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [os.path.join(os.path.dirname(HERE), "swordart"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
from hand import GOLD, LEATHER, MINT, STONE, Hand, ramp  # noqa: E402,F401

pi = math.pi
BRASS = ramp("6a3e1c a06a24 d09a38 f4cc66 fff4bc")


def bend(pts, n=10, closed=False):
    """A line that goes through all of these, smoothly."""
    P = [tuple(map(float, p)) for p in pts]; m = len(P); out = []
    for i in range(m if closed else m - 1):
        g = (lambda k: P[k % m]) if closed else (lambda k: P[min(max(k, 0), m - 1)]); p0, p1, p2, p3 = g(i - 1), g(i), g(i + 1), g(i + 2)
        for k in range(n):
            t = k / n; out.append(tuple(.5 * (2 * p1[j] + (p2[j] - p0[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (3 * p1[j] - p0[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(len(p1))))
    return out if closed else out + [P[-1]]


def tube(h, pts, tones, up=0.0, own=None, lit=False, keen=0.0):
    """A round rod along a line through points (along, across, how thick), lit by which side of it one sees."""
    P = np.array(pts, float); best = np.full(h.A.shape, 9.0); na = np.zeros(h.A.shape); nc = np.zeros(h.A.shape)
    for (a0, c0, r0), (a1, c1, r1) in zip(P, P[1:]):
        da, dc = a1 - a0, c1 - c0; L2 = da * da + dc * dc
        if L2 < 1e-9: continue
        t = np.clip(((h.A - a0) * da + (h.C - c0) * dc) / L2, 0, 1); r = np.maximum(r0 + (r1 - r0) * t, .05); oa, oc = h.A - (a0 + da * t), h.C - (c0 + dc * t); d = np.hypot(oa, oc) / r; k = d < best
        best = np.where(k, d, best); na = np.where(k, oa / r, na); nc = np.where(k, oc / r, nc)
    on = best <= 1; h.lay(on, tones, na=na * .92, nc=nc * .92, up=up, own=own, lit=lit, keen=keen); return on


def inside(h, P):
    """Every place within a shape."""
    on = np.zeros(h.A.shape, bool); n = len(P); j = n - 1
    for i in range(n):
        ai, ci = P[i]; aj, cj = P[j]
        if ci != cj: on ^= ((ci > h.C) != (cj > h.C)) & (h.A < (aj - ai) * (h.C - ci) / (cj - ci) + ai)
        j = i
    return on


def ring(h, a, c, r, thick, tones, up=0.0, own=None, keen=.4):
    """A round bar bent into a ring."""
    da, dc = h.A - a, h.C - c; d = np.hypot(da, dc) + 1e-6; q = (d - r) / thick; h.lay(np.abs(q) <= 1, tones, na=q * da / d * .92, nc=q * dc / d * .92, up=up, own=own, keen=keen)


def dome(h, a, c, r, tones, high=.55, keen=0.0):
    da, dc = (h.A - a) / r, (h.C - c) / r; h.lay(da * da + dc * dc <= 1, tones, na=da * high, nc=dc * high, keen=keen)
