#!/usr/bin/env python3
"""
The veins of marble as the owner draws them. He drew a white tile and said "veins closer to the other reference", "they
should be drawn so they blend nicely", "no this one obviously has too much shading that we don't need".

What makes his tile marble and not strokes on white: its strokes belong together. Laid beside itself they run on in lines
aslant, a little more than a tile from each other, broken all the time; where one is strong it is two or three pixels thick,
dark ones together in it, plain ones about them, a faint rim; from it a second leaves in a Y and often reaches the next. And
in the stone itself there is nothing.

`net` draws such veins over a floor of any size, out of numbers told by the place alone, over every tile's edge alike.

    strengths: 1 faint, 2 plain, 3 dark
"""

import numpy as np


class Pad:
    def __init__(self, x0, y0, w, h): self.x0, self.y0, self.w, self.h, self.a = x0, y0, w, h, np.zeros((h, w), np.uint8)
    def dab(self, x, y, l):
        i, j = int(np.floor(x)) - self.x0, int(np.floor(y)) - self.y0
        if 0 <= i < self.w and 0 <= j < self.h and self.a[j, i] < l: self.a[j, i] = l


def piece(P, r, pts, power, thick):
    """One stroke along a way: strong and thick in its middle or toward one end, thin where it begins and stops."""
    n = len(pts); mid = r.uniform(0.25, 0.75); last = None
    for k, (x, y) in enumerate(pts):
        u = max(0.0, 1 - abs(k / max(1, n - 1) - mid) / 0.70); s = power * (0.35 + 0.75 * u) * r.uniform(0.86, 1.14); l = 3 if s > 0.78 else 2 if s > 0.46 else 1; q = (int(np.floor(x)), int(np.floor(y)))
        if last and q == last: continue
        P.dab(x, y, l); wide = thick * (0.2 + 1.0 * u) * power
        if l == 3 and wide > 0.55: P.dab(x + 1, y, 3 if r.random() < 0.45 else 2)
        if wide > 0.45 and r.random() < 0.85: P.dab(x, y + 1, max(1, l - 1))
        if wide > 0.80 and r.random() < 0.70: P.dab(x, y - 1, max(1, l - 1))
        if wide > 0.62 and r.random() < 0.55: P.dab(x - 1, y + 1, 1)
        if wide > 0.95 and r.random() < 0.55: P.dab(x + 1, y - 1, 1)
        last = q


def way_(r, x, y, a, n, sway=0.42, crook=0.42):
    pts, turn, lean = [], 0.0, 0.0
    for k in range(n):
        if k % 6 == 0: lean = r.uniform(-sway, sway)
        turn += (lean - turn) * 0.3; b = a + turn + (r.uniform(-crook, crook) if k % 2 == 0 else 0); x += np.cos(b); y += np.sin(b); pts.append((x, y))
    return pts


def net(x0, y0, w, h, seed, apart=22.0, way=-0.60, on=(8, 22), off=(3, 10), links=0.55, power=(0.42, 1.05), thick=1.0, share=1.0):
    """`apart`: how far a line is from the next; `on` and `off`: how long a stroke is and the gap after it; `links`: how often a second leaves it; `power`: how strong the weakest is and the strongest."""
    P = Pad(x0, y0, w, h); c, s = np.cos(way), np.sin(way); X = np.array([x0, x0 + w, x0, x0 + w], float); Y = np.array([y0, y0, y0 + h, y0 + h], float); p, q = X * c + Y * s, -X * s + Y * c; L = 120.0
    for j in range(int(q.min() // apart) - 2, int(q.max() // apart) + 3):
        for i in range(int(p.min() // L) - 2, int(p.max() // L) + 3):                                       # a line in lengths of 120, each told by its own place
            r = np.random.default_rng([seed, i + 9000, j + 9000]); u, v = (i + r.uniform(-0.1, 0.1)) * L, (j + 0.5 + r.uniform(-0.34, 0.34)) * apart; x, y = u * c - v * s, u * s + v * c; k = 0; a = way + r.normal(0, 0.10); mood = r.uniform(0.75, 1.15)
            if r.random() > share: continue
            while k < L:
                n = int(r.integers(*on)); pts = way_(r, x, y, a, n); pw = min(1.12, r.uniform(*power) * mood); piece(P, r, pts, pw, thick)
                if r.random() < links and n > 6: (fx, fy) = pts[int(r.uniform(0.2, 0.8) * n)]; piece(P, r, way_(r, fx, fy, a + r.uniform(0.7, 1.7) * (1 if r.random() < 0.55 else -1), int(r.integers(4, 14)), 0.5), 0.86 * pw, 0.8 * thick)
                g = int(r.integers(*off)); x, y = pts[-1][0] + g * np.cos(a), pts[-1][1] + g * np.sin(a) + r.uniform(-1.5, 1.5); k += n + g
                d = -(-(x * s) + y * c - v) * 0.02; a = way + np.clip(d, -0.25, 0.25) + r.normal(0, 0.10)       # it does not stray into the next one's way for long
    return P.a


if __name__ == "__main__":
    import sys
    from PIL import Image
    C = lambda s: np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in s.split()], np.uint8); SETS = (C("#e6e3ea #d2cfdc #b4b3ca #8b8cae"), C("#e2e9ee #ccd8e1 #abc0d0 #7f9fb8")); W = Image.new("RGB", (1810, 1210), (20, 20, 20)); his = np.load("/tmp/probe/own/his.npy"); w, h = 150, 100
    for k, (c, kw) in enumerate(((SETS[1], None), (SETS[0], dict()), (SETS[0], dict(apart=30.0, links=0.7)), (SETS[0], dict(apart=26.0, power=(0.3, 0.95), on=(10, 30), off=(2, 7))))):
        a = np.tile(his, (4, 5))[:h, :w] if kw is None else net(400, 300, w, h, 5, **kw); W.paste(Image.fromarray(c[a]).resize((w * 6, h * 6), 0), ((k % 2) * 906, (k // 2) * 606))
    W.save(sys.argv[1])
