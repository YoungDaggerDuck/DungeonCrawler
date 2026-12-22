# The Moss Mother (22 December 2026): the keeper of the overgrown temple. One body, as every slime is (slimes.py), grown so old that a whole hill lives
# on her: moss in tufts laid like scales, ferns, blossoms and three great glowcaps for a crown. Asleep she is that hill and
# nothing more. Every pixel is ours. look_temple.py lays her in her temple and shows what she does.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from places import *  # noqa: E402,F403
from slimes import body  # noqa: E402

FUR = ramp("#173a38", "#1f5a4c", "#2f7f56", "#46a463", "#74c86f", "#abe688", "#e2fbb4")
GLOW = ramp("#1c5f6c", "#2b9a94", "#58d6b4", "#a4f6d4", "#f0fff6")
STEM = ramp("#8fb8a4", "#cfe8d0", "#f4fff0")
PINK = ramp("#a03a70", "#e06a9c", "#ffa8c4", "#fff0f2")
EYE, SHINE = hexc("#16202e"), hexc("#ffffff")


def cap(s, x, y, w, tall=5, lean=0, seed=0):
    """A glowcap with its foot at (x, y): a dome of light on a pale stem."""
    for k in range(tall):
        q = x + lean * k // max(1, tall)
        s.put(q - 1, y - k, STEM[2]); s.put(q, y - k, STEM[1]); s.put(q + 1, y - k, STEM[0])
    cx, top = x + lean, y - tall
    high = w * 5 // 9
    for r in range(high):
        half = int(round(w / 2 * np.sqrt(1 - ((high - 1 - r) / high) ** 2.2)))
        for i in range(-half, half + 1):
            a = i / max(1, w / 2)
            t = 3 if a < -0.1 and r < high * 0.6 else 2
            if r == high - 1: t = 0 if i % 2 else 1
            elif a > 0.62 or r == high - 2: t = 1
            if r <= 1 and a < 0.3: t = 3
            s.put(cx + i, top - high + 1 + r, GLOW[t])
    for (a, b) in [(-0.45, 0.42), (0.15, 0.3), (0.5, 0.62), (-0.1, 0.68)]:
        i, r = int(a * w / 2), int(b * high)
        s.put(cx + i, top - high + 1 + r, GLOW[4])
        if w > 12: s.put(cx + i + 1, top - high + 1 + r, GLOW[4])


def fern(s, x, y, long, side, tones=None):
    """A frond arching out to one side."""
    t = tones or FUR
    for k in range(long):
        a = k / long
        px, py = int(round(x + side * k * 0.9)), int(round(y - np.sin(a * 2.3) * long * 0.62))
        s.put(px, py, t[4])
        n = max(1, int(np.sin((a * 0.9 + 0.1) * 3.1) * long * 0.30))
        if k % 2 == 0:
            for q in range(1, n + 1): s.put(px - side * (q // 2), py + q, t[4 if q == 1 else 3 if q < n else 2])
            for q in range(1, n): s.put(px - side * (q // 3), py - q, t[6 if q == n - 1 else 5])


def bloom(s, x, y, tones=PINK, big=False):
    r = [(0, -1), (1, 0), (0, 1), (-1, 0)] if not big else [(0, -2), (1, -1), (2, 0), (1, 1), (0, 2), (-1, 1), (-2, 0), (-1, -1), (0, -1), (1, 0), (0, 1), (-1, 0)]
    for (i, j) in r: s.put(x + i, y + j, tones[3 if i + j < 0 else 2 if i + j < 2 else 1])
    s.put(x, y, GOLD[3])
    if big: s.put(x + 1, y, GOLD[2])


def mother(w=66, high=44, mood="calm", lift=0, seed=3, crown=1.0, lean=0, look=0, bare=False):
    """She at one moment; the origin is the ground under her middle. Moods: calm, angry, gape, asleep."""
    s = Sheet(150, 140, 75, 120)
    rows = body(w, high)
    asleep = mood == "asleep"
    half = w / 2
    # Her moss lies in tufts, each row over the one below it, as leaves do; a tuft is lit at its top and dark under its lip.
    for v, r in enumerate(rows):
        for x in range(-int(r), int(r) + 1):
            a, b = x / half, (v + 0.5) / high
            # The rows sag over her as over a dome; each tuft is of its own breadth and hangs to its own depth.
            sag = v + a * a * high * 0.16
            row = int(sag // 7)
            q = sag - row * 7
            u = x + 200 + int(h(row, seed, 1) * 13)
            k, at_ = u // 11, u % 11
            cut = 5 + int(h(k, row, seed) * 3)
            n, i, wide = (k * 2, at_, cut) if at_ < cut else (k * 2 + 1, at_ - cut, 11 - cut)
            across = (i + 0.5) / wide * 2 - 1
            lip = (h(n, row, seed, 3) - 0.3) * 2.2 + across * across * 2.6
            up = q - lip
            light = -a * 0.78 + (b - 0.44) * 1.3
            t = 3 + (1 if light > 0.36 else 0) + (1 if light > 0.95 else 0) - (1 if light < -0.26 else 0) - (1 if light < -0.70 else 0)
            if up < 0: t -= 1                                     # in the shade under the lip of the tuft above it
            elif up > 3.4 and across < 0.1 and h(n, row, seed, 5) < 0.55: t += 1
            edge = abs(x) > r - 1.2 or v == 0
            if edge: t = 1 if a < 0.1 and b > 0.25 else 0
            if v < 2: t = min(t, 1)
            s.put(x + int(round(lean * b)), -1 - v - lift, FUR[max(0, min(6, t))])
    for x in range(-int(rows[0]) - 1, int(rows[0]) + 2):          # moss hanging to the ground all round her foot
        n = 1 + int(h(x // 2, seed, 9) * 4)
        for k in range(n):
            s.put(x, -n + k - lift + (1 if n > 2 else 0), FUR[(2 if x < 0 else 1) if k < n - 1 else 0])
    top = high + lift
    at = lambda a, b: (int(a * half) + int(round(lean * b)), -int(b * high) - lift)
    if not bare:
        # what grows on her: ferns out of her sides, blossoms, and her crown
        k = 1 if not asleep else 0.8
        for (a, b, long, side) in [(-0.52, 0.80, 15, -1), (0.55, 0.78, 14, 1), (-0.30, 0.94, 12, -1), (0.34, 0.93, 13, 1)]:
            x, y = at(a, b); fern(s, x, y, int(long * k), side)
        for (a, w_, tall, le) in [(-0.33, 11, 5, -2), (0.36, 13, 6, 2), (0.02, 19, 8, 0)]:
            b = 0.99 - abs(a) * 0.22
            x, y = at(a, b); cap(s, x, y + 1, int(w_ * crown), int(tall * crown * k), le)
        for n, (a, b) in enumerate([(-0.62, 0.62), (0.68, 0.56), (-0.16, 0.86), (0.22, 0.80), (-0.80, 0.30), (0.84, 0.26), (-0.42, 0.72), (0.50, 0.66)]):
            x, y = at(a, b)
            if asleep or n < 6: bloom(s, x, y, PINK if n % 3 else ramp("#8c7ad0", "#c0b0f4", "#f0eaff", "#ffffff"), big=n in (1, 2))
    # ---- her face ----
    ex, ey = int(w * 0.20), int(high * (0.40 if not asleep else 0.36))
    fx = int(round(lean * 0.4)) + look
    big = max(6, w // 9)
    if asleep:
        for side in (-1, 1):
            for i in range(-big // 2, big // 2 + 1):
                s.put(fx + side * ex + i, -ey - lift + (1 if abs(i) < big // 2 else 0), EYE); s.put(fx + side * ex + i, -ey - lift + (2 if abs(i) < big // 2 else 1), FUR[1])
        return s
    tall = big + 3 - (2 if mood == "gape" else 0)
    for side in (-1, 1):
        for j in range(-1, tall + 1):
            for i in range(-1, big + 1):
                x, y = fx + side * ex - big // 2 + i, -ey - lift - tall // 2 + j
                corner = (i in (-1, big)) and (j in (-1, tall)) or (i in (-1, big) and j in (0, tall - 1)) or (j in (-1, tall) and i in (0, big - 1))
                if corner: continue
                rim = i in (-1, big) or j in (-1, tall)
                inner = i if side < 0 else big - 1 - i            # towards her middle is high
                if mood in ("angry", "gape") and j < (inner + 1) // 2 + 0:                      # a heavy brow
                    s.put(x, y, FUR[5 if j == (inner + 1) // 2 - 1 else 3] if not rim or j < 0 else FUR[2]); continue
                if rim: s.put(x, y, FUR[1]); continue
                s.put(x, y, EYE)
                di, dj = i - (big - 1) / 2 - look * 0.15, j - tall * 0.58
                if (di / (big * 0.36)) ** 2 + (dj / (tall * 0.34)) ** 2 < 1: s.put(x, y, GLOW[2] if dj < 0.5 else GLOW[3] if mood != "calm" else GLOW[1])
        sx, sy = fx + side * ex - big // 2 + 1, -ey - lift - tall // 2 + (1 if mood == "calm" else 3)
        if mood in ("angry", "gape") and side < 0: sx += 0
        for (i, j) in ((0, 0), (1, 0), (0, 1)): s.put(sx + i, sy + j, SHINE)
    my = min(-ey - lift + tall // 2 + 3, -lift - (7 if mood == 'angry' else 12 if mood == 'gape' else 4))
    if mood == "calm":
        for i in range(-4, 5): s.put(fx + i, my + (1 if abs(i) < 3 else 0), EYE)
    elif mood == "angry":
        for i in range(-8, 9):
            for j in range(3): s.put(fx + i, my + j + (0 if abs(i) < 6 else 1), EYE)
        for i in (-6, -3, 0, 3, 6): s.put(fx + i, my, STEM[2]); s.put(fx + i, my + 1, STEM[1])
    else:
        for j in range(9):
            n = int(10 * np.sqrt(1 - ((j - 4) / 5) ** 2))
            for i in range(-n, n + 1): s.put(fx + i, my - 1 + j, EYE if j < 6 else hexc("#4a2348") if abs(i) < n - 1 else EYE)
        for i in (-7, -4, 4, 7): s.put(fx + i, my - (0 if abs(i) > 5 else 1), STEM[2]); s.put(fx + i, my + 1 - (0 if abs(i) > 5 else 1), STEM[1])
    s.fill(-int(half * 0.8), int(half * 0.8), -10, 0, lift, lift + high)
    return s
