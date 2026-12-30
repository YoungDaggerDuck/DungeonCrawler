#!/usr/bin/env python3
"""
The first wand one finds (decision 0237; the owner, 30 December 2026: "maybe the first wand here shoots leaves. So a mini leaf particle effect and pulverize into greens leaves/dust on hit"): a twig with three young leaves at its end, one leaf at a time that whirls as it flies, and what is left of
it where it hits: shreds of leaf and green dust. Everything is put down pixel by pixel in the flat greens the game's plants have, lit from the upper left. What flutters about it is Dust's (Rendering/Dust.cs). export_props.py writes it out.

    python3 -W ignore tools/mockups/leafwand.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from kit import Sheet, hexc  # noqa: E402

GREEN = [hexc(h) for h in ("#1d4430", "#2b6237", "#418a3b", "#66b03f", "#98d052", "#cdec7c", "#f2fcc4")]; BARK = [hexc(h) for h in ("#37231e", "#573829", "#7d5638", "#a67a4c", "#cda56c", "#ecd09a")]
SUB = (np.arange(5) + 0.5) / 5 - 0.5


def pic(w, h, ox, oy):
    s = Sheet(w, h, ox, oy); s.lit = np.zeros(s.on.shape, bool); s.cast = s.glow = None; return s


def put(s, x, y, tone, lit=False):
    x, y = int(round(x)), int(round(y))
    if 0 <= x + s.ox < s.on.shape[1] and 0 <= y + s.oy < s.on.shape[0]: s.put(x, y, tone); s.lit[y + s.oy, x + s.ox] = lit


def lay(s, inside, tone, share=0.5):
    """Every pixel that is at least half covered by a shape, in the tone it has at its middle; the shape is told of places in the picture, from its origin."""
    h, w = s.on.shape
    for py in range(h):
        for px in range(w):
            x, y = px - s.ox, py - s.oy; gx, gy = np.meshgrid(x + SUB, y + SUB)
            if inside(gx, gy).mean() >= share: put(s, x, y, tone(x, y))


def breadth(u):
    """How broad a leaf is so far along it, from its stem (-1) to its tip (1): broadest before its middle, and pointed."""
    u = np.clip(u, -1, 1); return np.power(1 + u, 0.62) * np.power(1 - u, 0.92) / 1.02


def leaf(s, cx, cy, a, long_, broad, up=1.0, tones=GREEN, base=3, vein=True):
    """One leaf, folded a little along its middle: the half that looks to the upper left is lighter. `up` says how much of its breadth is seen; under nothing it is its pale underside that is."""
    c, n = np.cos(a), np.sin(a); wide = max(abs(up), 0.36) * broad; along = lambda x, y: ((x - cx) * c + (y - cy) * n) / long_; across = lambda x, y: (-(x - cx) * n + (y - cy) * c)
    side = 1 if (-n) * -0.55 + c * -0.84 > 0 else -1; under = up < 0

    def tone(x, y):
        u, v = along(x, y), across(x, y) * side
        t = base + (1 if v > 0.28 else -1 if v < -0.55 else 0) + (1 if under else 0)
        if vein and wide > 1.7 and abs(v) <= 0.5 and u < 0.62: t = base + (1 if under else -1)
        if v > 0.5 and -0.35 < u < 0.30 and wide > 1.5: t = base + 2
        if u > 0.72: t = base + 1
        return tones[int(np.clip(t, 0, len(tones) - 1))]
    lay(s, lambda x, y: np.abs(across(x, y)) <= wide * breadth(along(x, y)) + 0.12, tone, 0.46)
    # Its stem.
    for k in range(1, 3): put(s, cx - c * (long_ + k - 0.4), cy - n * (long_ + k - 0.4), tones[max(base - 1, 0)])


def whirling(k):
    """The leaf on its way, one of twelve: round once, and over once as it goes."""
    s = pic(17, 17, 8, 8); leaf(s, 0, 0, k * np.pi / 6 + 0.2, 5.3, 3.3, np.cos(k * np.pi / 6 * 1.0 + 0.35)); return s


SHREDS = ("aab", "ab.|.aa", "a|b", "ba", "aa.|.ab", "ab|a.")


def shred(s, x, y, j, a, b):
    for r, row in enumerate(SHREDS[j % len(SHREDS)].split("|")):
        for c, ch in enumerate(row):
            if ch != ".": put(s, x + c - 1, y + r - 0.5, a if ch == "a" else b)


CRUMBS = ("a", "a", "b", "ab", "a|b", "aa|.b", ".a|ab", "aab|.b")


def crumb(s, x, y, j, a, b):
    """A bit of dust, one to four pixels of it."""
    for r, row in enumerate(CRUMBS[j].split("|")):
        for c, ch in enumerate(row):
            if ch != ".": put(s, x + c - 0.5, y + r - 0.5, a if ch == "a" else b)


def burst(k, large=False):
    """What is left of it where it hits, in six: a flash of pale green, leaves torn apart every way out of green dust, and the dust as it thins and is gone."""
    half = 27 if large else 16; s = pic(2 * half + 1, 2 * half + 1, half, half); u = 1.7 if large else 1.0; rng = np.random.default_rng(31 + large); n = 11 if large else 7; ways = [0.3 + j * 6.283 / n + rng.uniform(-0.25, 0.25) for j in range(n)]; own = [rng.uniform(0.72, 1.12) for _ in ways]; turns = [rng.uniform(-1.3, 1.3) for _ in ways]
    if k == 0:
        for a, o in zip(ways, own): leaf(s, (5.4 if large else 4.8) * o * np.cos(a) * (1.35 if large else 1), (5.4 if large else 4.8) * o * np.sin(a) * 0.9 * (1.35 if large else 1), a, 3.3 * o * (1.25 if large else 1), 1.7 * (1.15 if large else 1), 1.0, GREEN, 5 if not large else 4, False)
        lay(s, lambda x, y: np.hypot(x, y * 1.05) <= (4.0 if large else 3.0), lambda x, y: GREEN[6]); return s
    far = (0, 7.6, 10.4, 12.6, 14.0, 14.6)[k] * u; light, dark = ((5, 4), (5, 3), (4, 3), (3, 2), (3, 2))[k - 1]; many = (0, 40, 50, 36, 20, 8)[k] * (2 if large else 1)
    # The dust: thick about the middle as it begins, and further out and thinner each time.
    for j in range(many):
        q, r = rng.uniform(0, 6.283), far * np.sqrt(rng.uniform((0, 0.0, 0.10, 0.24, 0.34, 0.40)[k], (0, 0.55, 0.80, 0.95, 1.0, 1.0)[k])); size = (0, 8, 8, 6, 4, 2)[k]; crumb(s, r * np.cos(q), r * np.sin(q) * 0.88 + 0.35 * (k - 1), int(rng.integers(0, size)), GREEN[light if j % 3 else min(light + 1, 6)], GREEN[dark])
    if k == 1 and not large: lay(s, lambda x, y: np.hypot(x, y * 1.05) <= 1.9, lambda x, y: GREEN[6] if x + y < 1 else GREEN[5])
    for j, (a, o) in enumerate(zip(ways, own)):
        x, y = far * o * np.cos(a), far * o * np.sin(a) * 0.88 + (0.5 * (k - 1) ** 1.6); turn = a + turns[j] * (k - 1) * 0.8; b = 1.25 if large else 1.0
        if k <= 3: leaf(s, x, y, turn, (3.2, 2.9, 2.4)[k - 1] * b, (1.6, 1.5, 1.3)[k - 1] * b, 1.0 if j % 2 else 0.75, GREEN, (4 if j % 3 else 3, 3, 3)[k - 1], False)
        elif k == 4 and j % 3: shred(s, x, y, j + k, GREEN[4], GREEN[2])
    return s


def held(k):
    """The wand in a hand, one of sixteen ways: a crooked twig, lighter along its upper side, and three young leaves at its end."""
    a = k * np.pi / 8; c, n = np.cos(a), np.sin(a); s = pic(27, 27, 13, 13); at = lambda u, v: (c * u - n * v, n * u + c * v)
    for e, long_, broad in ((0.95, 2.7, 1.55), (-0.95, 2.7, 1.55), (0.0, 3.1, 1.6)):
        x, y = at(7.4 + long_ * np.cos(e) * 0.9, long_ * np.sin(e) * 0.95); leaf(s, x, y, a + e * 0.8, long_, broad, 1.0, GREEN, 4 if e == 0 else 3, False)
    bend = lambda u: 0.7 * np.sin(u * 0.62 + 0.5); up = (-n) * -0.55 + c * -0.84 > 0
    lay(s, lambda x, y: (np.abs(-(x) * n + y * c - bend(x * c + y * n)) <= 0.98) & (x * c + y * n >= -2.4) & (x * c + y * n <= 7.8), lambda x, y: BARK[4] if ((-(x) * n + y * c - bend(x * c + y * n)) > 0) == up else BARK[2], 0.5)
    x, y = at(3.4, bend(3.4) + (0.4 if up else -0.4)); put(s, x, y, BARK[1]); return s


def bag():
    """And in the bag, where there is room for it: the same twig from the lower left to the upper right, a knot in it, a tendril that has caught on to nothing, and its leaves."""
    s = pic(16, 16, 0, 15); d = 0.7071; bend = lambda u: 0.75 * np.sin(u * 0.55 - 0.2); along = lambda x, y: (x - y) * d; across = lambda x, y: (x + y) * d - bend((x - y) * d)
    leaf(s, 5.6, -11.2, -2.0, 3.1, 1.8, 1.0, GREEN, 3); leaf(s, 11.6, -6.3, 0.12, 2.8, 1.6, 1.0, GREEN, 2); leaf(s, 11.3, -11.2, -0.84, 5.0, 3.1, 1.0, GREEN, 3)
    lay(s, lambda x, y: (np.abs(across(x, y)) <= 1.12) & (along(x, y) >= 0.4) & (along(x, y) <= 11.6), lambda x, y: BARK[4] if across(x, y) < -0.3 else BARK[2] if across(x, y) > 0.5 else BARK[3])
    for x, y, t in ((6, -4, BARK[1]), (5, -4, BARK[1]), (7, -5, BARK[2]), (3, -5, GREEN[3]), (2, -6, GREEN[4]), (1, -7, GREEN[4]), (1, -8, GREEN[3]), (2, -9, GREEN[4]), (3, -8, GREEN[5])): put(s, x, y, t)
    return s


def bit(k):
    """A leaf no larger than a bit: what clings to whom it hit, one of six ways to lie there."""
    s = pic(9, 9, 4, 4); leaf(s, 0, 0, 0.4 + k * 1.05, (2.6, 2.3, 2.5)[k % 3], 1.45, (1.0, 0.7)[k % 2], GREEN, 3 + (k % 3 == 0), False); return s


WRITTEN = [("LeafWands", lambda: [held(k) for k in range(16)], "A leaf wand in the hand, in the sixteen ways from east round by south."), ("LeafShots", lambda: [whirling(k) for k in range(12)], "Its leaf on its way, once round."),
           ("LeafBursts", lambda: [burst(k) for k in range(6)], "What is left of it where it hits, in six."), ("LeafBlasts", lambda: [burst(k, True) for k in range(6)], "And when what it hits is full of leaves already."), ("LeafBits", lambda: [bit(k) for k in range(6)], "Leaves that cling to whom it hit.")]


if __name__ == "__main__":
    from PIL import Image
    rows = [[whirling(k) for k in range(12)], [held(k) for k in range(8)], [held(k) for k in range(8, 16)], [burst(k) for k in range(6)], [burst(k, True) for k in range(6)]]; W = max(sum(s.on.shape[1] + 2 for s in r) for r in rows); H = sum(max(s.on.shape[0] for s in r) + 3 for r in rows); o = np.zeros((H, W, 3)); o[:] = (92, 84, 66); y = 2
    for r in rows:
        x = 1
        for s in r: h, w = s.on.shape; o[y:y + h, x:x + w][s.on] = np.asarray(s.rgb)[s.on]; x += w + 2
        y += max(s.on.shape[0] for s in r) + 3
    im = Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)); im = im.resize((im.width * 4, im.height * 4), Image.NEAREST); b = bag(); q = np.zeros((18, 18, 3)); q[:] = (58, 54, 74); q[1:17, 1:17][b.on] = np.asarray(b.rgb)[b.on]; q = Image.fromarray(q.astype(np.uint8)).resize((198, 198), Image.NEAREST); im.paste(q, (im.width - 210, 8)); im.save(sys.argv[1]); print(im.size)
