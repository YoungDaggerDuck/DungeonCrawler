# The waking stone (22 December 2026): the owner's choice for the temple's boss, "the 'square' boss looks nice for now". The same design as in simple_bosses.py, finished
# to stand in the hall of sanctuary.py: a block of the temple with grass and a flower on it, a mask of pale stone, and two hands that are blocks a tile across.
#
# What was added: its top is seen to have a thickness, lit along the back and the west and dimmer to the east and the front; two of its corners show the stone under the
# grass; a hand's top is framed as a pillar's cap is and bears one of the lock's signs, which burns before the hand comes down; and moss, not earth, closes over it.

import functools
import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from PIL import Image  # noqa: E402

from brush import Canvas, field, shifted  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from glade import AMBER, FLAME, GLOW, LAV, REPO, Glade, block, sign  # noqa: E402
from overgrowth import MOSS, cushions  # noqa: E402
from simple_bosses import DARK, PALE, Pose, ease, eye, mix, onto, trimmed  # noqa: E402,F401

HANDS = (1, 3)                                                                # which sign each hand bears


def flower():
    """One of the game's own white flowers."""
    found = sorted(glob.glob(os.path.join(REPO, "build", "shots", "stages", "*", "thing-*.5.17.png")))
    return Glade.sprite(found[0], 5, 17) if found else None


LAWN = ramp("#123a1c", "#2c6a24", "#5a8c26", "#88a82c", "#98b937", "#a9c93f", "#bdda49", "#d4f05b")         # the owner's grass tile: its five tones, and the dark of its blades


@functools.lru_cache(maxsize=1)
def lawn_tile():
    """The game's own grass, sixteen by sixteen, as tones of LAWN: the tile most common in a field of it, as the game painted it."""
    a = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "sanctuary", "grass.png")).convert("RGB")).astype(np.int32)[8:]
    seen = {}
    for y in range(0, a.shape[0] - 15, 16):
        for x in range(0, a.shape[1] - 15, 16):
            q = a[y:y + 16, x:x + 16]; seen.setdefault(q.tobytes(), [0, q])[0] += 1
    q = max(seen.values(), key=lambda v: v[0])[1]
    return np.abs(q[:, :, None] - np.array(LAWN)[None, None]).sum(3).argmin(2)


def lawn(c, top, seed=0, hang=5):
    """The game's own grass over the top of a stone, its tile unbroken from edge to edge; and its blades hanging over the front, dark at their ends, with their shade under them."""
    if not top.any(): return
    tile, k = lawn_tile(), c.of(LAWN)
    X, Y = c.x.astype(int), c.y.astype(int)
    tone = tile[Y % 16, X % 16]
    c.tone[top], c.ramp[top], c.shine[top] = tone[top], k, False
    for x in range(c.W):
        col = np.nonzero(top[:, x])[0]
        if len(col) == 0: continue
        low, n = col[-1], 1 + int(h(x // 2, seed, 5) * hang * 0.8) + (x % 2)
        for d in range(1, n + 3):
            y = low + d
            if y >= c.H or c.ramp[y, x] < 0 or c.ramp[y, x] == k: break
            if d <= n: c.tone[y, x], c.ramp[y, x], c.shine[y, x] = (max(2, tone[y, x] - 1.4) if d < n - 1 else 2 if d < n else 1), k, False
            else: c.tone[y, x] -= 1.7 if d == n + 1 else 0.9


def moss_shut(c, y0, grown, x0=-46, x1=46, seed=5):
    """Under the line y0 it is in the ground and not seen; along that line moss lies over it, `grown` from 0 to 1."""
    c.ramp[c.y > y0] = -1; c.shine[c.y > y0] = False
    if grown < 0.08 or not c.on.any(): return
    cols = np.nonzero(c.on.any(0))[0]
    a, b = cols[0] - c.ox - 3, cols[-1] - c.ox + 3
    n = field(c.x + 70, c.y * 0 + 9, 7.0, seed)
    band = (c.x > a) & (c.x < b) & (c.y > y0 - (2 + 6 * n) * grown) & (c.y <= y0 + 2)
    X, Y = c.x + 900, c.y + 900
    on, tone = cushions(np.where(band, 0.62, 0), X, Y, seed, cell=4.6)
    tone = np.where(on, tone, 2.0); on = (on | (c.y > y0 - 2.5 * grown)) & band
    shade = shifted(on, 0, -1) & c.on & ~on; c.tone[shade] -= 0.8
    k = c.of(MOSS)
    c.tone[on], c.ramp[on], c.shine[on] = tone[on], k, False


def fist(c, X, low, i, st, burn=0.0, light=1.0):
    """One of its hands on a canvas, its foot at (X, low): a block a tile across, its top framed about a sign that burns by `burn`, a cuff of pale stone round it."""
    t2, f2 = block(c, X - 9, X + 9, low, 15, 14, LAV, 4.8)
    for q in (-4.5, 0, 4.5): c.line([(X + q, low - 8), (X + q, low)], tone=0.8, only=f2)
    c.tone[f2 & (c.y >= low - 2)] -= 0.6
    frame = t2 & (np.abs(c.x - X + 0.5) < 6.6) & (c.y > low - 27.5) & (c.y < low - 15.5)
    c.tone[frame] = 3.8; c.tone[frame & ((c.y < low - 26) | (c.x < X - 6))] = 2.4; c.tone[frame & ((c.y > low - 17) | (c.x > X + 4.8))] = 5.8
    for v in range(-5, 6):
        for u in range(-5, 6):
            if sign(HANDS[i], u, v * 1.05) and frame[int(low - 22 + v + c.oy), int(X - 1 + u + c.ox)]:
                if burn > 0.1: c.dot(X - 1 + u, low - 22 + v, 1.4 + 3.4 * burn, AMBER, True)
                else: c.dot(X - 1 + u, low - 22 + v, 1.2)
    if st >= 2: return
    band = f2 & (c.y < low - 8.5) | (np.abs(c.x - X + 0.5) < 10) & (c.y >= low - 14) & (c.y < low - 8)
    c.lay(band, 4.6 - 1.5 * np.clip((c.x - X) / 9, -0.4, 1), PALE, 2, 1.5, edge=(0.8, 5.8))
    g = band & (np.abs(c.y - low + 11) < 0.6) & (np.abs(c.x - X + 0.5) < 8)
    if st == 1: g &= (np.abs(c.x - X + 3) > 1.2) & (np.abs(c.x - X - 4) > 1.2)
    c.lay(g, 4.0 * light if light > 0.3 else 1.0, GLOW if light > 0.3 else PALE, 0, shine=light > 0.3)
    if st == 1:
        c.line([(X - 4, low - 14), (X - 2, low - 11), (X - 4, low - 8)], tone=0.2, only=band); c.line([(X + 5, low - 14), (X + 3, low - 11), (X + 5, low - 8)], tone=0.2, only=band)


@functools.lru_cache(maxsize=512)
def hand(i, st, burn=0.0, light=1.0):
    """A hand alone, for a film: its foot at the origin."""
    c = Canvas(30, 46, 15, 38)
    fist(c, 0, 0, i, st, burn, light)
    return c.done()


def stone(p, size=(130, 130), origin=(65, 108)):
    """It, in a pose: its picture and what of it shines. `p.warn`, if given, is how bright the signs on its hands burn."""
    c = Canvas(size[0], size[1] + 60, *origin)
    r, br = ease(p.rise), round(np.sin(p.t * 1.7) * 0.6) if p.eyes != "off" else 0
    down = round(mix(12, 0, r) + p.sink * 14)
    y = down - br + round(p.bow * 6)
    warn = getattr(p, "warn", (0.0, 0.0))
    top, face = block(c, -27, 27, y, 36, 30, LAV, 4.4)
    for v in (-20, -9):                                                       # courses, so that it is masonry and not one stone
        c.line([(-27, y + v), (27, y + v)], by=-1.3, only=face); c.line([(-27, y + v + 1), (27, y + v + 1)], by=0.7, only=face)
    for (x, y0, y1) in ((-15, -30, -20), (14, -30, -20), (-21, -9, 0), (-6, -9, 0), (9, -9, 0), (20, -9, 0)):
        c.line([(x, y + y0), (x, y + y1)], by=-1.3, only=face); c.line([(x + 1, y + y0), (x + 1, y + y1)], by=0.7, only=face)
    c.tone[face & (c.y >= y - 3)] -= 0.7
    # the grass on it: whole but at two corners, where the stone shows
    bare = ((c.x + 27) + (c.y - y + 66) * 0.9 < 9 + 2.4 * np.sin(c.x * 0.9)) | ((27 - c.x) + (y - 30 - c.y) * 1.1 < 8 + 2.0 * np.sin(c.y * 1.1))
    bare = bare & top
    stood = c.ramp.copy()
    lawn(c, top & ~bare, 3)
    green = (c.ramp != stood) & top
    lip = green & (shifted(bare, 1, 0) | shifted(bare, 0, 1) | shifted(bare, -1, 0) | shifted(bare, 0, -1)); c.tone[lip] = 2
    c.tone[bare & shifted(green, 1, 0)] -= 1.2; c.tone[bare & shifted(green, 0, 1)] -= 1.2
    f = flower()
    if f is not None: onto(c, f, -13, y - 41)
    # its face: dark, and the mask before it
    c.lay((np.abs(c.x) < 21) & (c.y >= y - 25) & (c.y < y - 5), 0.6, LAV, 0)
    if p.mask >= 2:
        for s in ((1,) if p.mask == 2 else (-1, 1)): eye(c, s * 9, y - 15, 3.6, "glad" if p.eyes == "soft" else p.eyes, p.light, FLAME if p.eyes == "soft" else AMBER, s)
    if p.mask < 3:
        keep = np.ones((c.H, c.W), bool) if p.mask < 2 else c.x < 1.0 + 1.8 * np.sign(np.sin((c.y - y) * 0.8))
        m = (np.abs(c.x + 0.5) < 20) & (c.y >= y - 25) & (c.y < y - 5) & keep
        c.lay(m, 4.6 - 1.2 * np.clip(c.x / 20, 0, 1) - 0.7 * (c.y > y - 12), PALE, 3, 1.8, edge=(1.0, 6.0))
        for s in (-1, 1):
            hole = (np.abs(c.x - s * 9.5) < 4.6) & (np.abs(c.y - y + 15) < 4.6) & keep
            c.lay(hole, 0.6, DARK, 0)
            c.tone[m & ((np.abs(c.x - s * 9.5) < 5.6) & (np.abs(c.y - y + 15) < 5.6)) & ~hole & keep] = 2.8
            c.tone[m & (np.abs(c.x - s * 9.5) < 5.6) & (np.abs(c.y - y + 9.5) < 0.6) & keep] = 6.0
            if p.eyes != "off" and hole.any(): eye(c, s * 9.5, y - 15, 3.0, p.eyes, p.light, AMBER if p.eyes == "cross" else GLOW, s)
        if p.mask == 1: c.line([(3, y - 26), (6, y - 20), (2, y - 14), (5, y - 5)], tone=0.2, only=m); c.line([(-20, y - 11), (-12, y - 7), (-8, y - 5)], tone=0.2, only=m)
    grown = max((1 - r) * 0.75 if p.sink <= 0 else 0.0, min(1.0, p.sink * 2.5))
    if p.sink > 0 or r < 1: moss_shut(c, 1, grown)
    for i, (at, st) in enumerate(((p.left, p.cuffs[0]), (p.right, p.cuffs[1]))):
        if at is not None: fist(c, round(at[0] + (2 if i else -2)), round(at[1]) - round(at[2]) + 2, i, st, warn[i], p.light if p.eyes != "off" else 0.0)
    return trimmed(c, size)


# ------------------------------------------------------------------------------------------------------------ for the game alone

def cuff_tag(i, state):
    """A cuff as the corner of the screen shows it: whole, with its hand's sign in light, cracked, or an empty place."""
    s = Sheet(16, 16, 0, 0)
    for y in range(16):
        for x in range(16):
            edge = min(x, y, 15 - x, 15 - y)
            if state == 2:
                if edge == 0 and (x + y) % 2 == 0: s.put(x, y, LAV[1])
                continue
            c = PALE[6] if edge == 0 and (x == 0 or y == 0) else PALE[2] if edge == 0 else PALE[4]
            if edge > 1 and sign(HANDS[i], x - 7.5, y - 7.5): c = GLOW[2] if state == 0 else PALE[1]
            if state == 1 and abs(x - y * 0.6 - 4) < 0.8: c = PALE[0]
            s.put(x, y, c)
    return s


def mask_tag(state):
    """The mask as the corner of the screen shows it, a piece fewer each time: whole, cracked, a corner gone, half gone, a shard, and an empty place."""
    s = Sheet(30, 18, 0, 0)
    there = [lambda x, y: True, lambda x, y: True, lambda x, y: not (x > 18 + (y // 3 % 2) and y > 9), lambda x, y: x < 15 + (y // 3 % 2) * 2, lambda x, y: x < 13 - (y // 2 % 2) and y < 12 + (x // 3 % 2), lambda x, y: False][state]
    for y in range(18):
        for x in range(30):
            edge = min(x, y, 29 - x, 17 - y)
            if not there(x, y):
                if edge == 0 and (x + y) % 2 == 0: s.put(x, y, LAV[1])
                continue
            c = PALE[6] if edge == 0 and (x == 0 or y == 0) else PALE[2] if edge == 0 else PALE[5 if x < 16 else 4]
            if 3 <= y < 5 and edge > 1: c = PALE[6] if y == 3 else PALE[3]
            if 13 <= x < 17 and 5 <= y < 12: c = PALE[6] if x == 13 else PALE[3] if x == 16 else PALE[5]
            if y == 14 and 10 <= x < 20: c = PALE[1]
            if 5 <= y < 12 and (5 <= x < 12 or 18 <= x < 25): c = (AMBER[3] if state else GLOW[3]) if 7 <= y < 11 and (7 <= x < 10 or 20 <= x < 23) else np.array(DARK[1])
            if state >= 1 and abs(x - 16 - np.sin(y * 0.9) * 1.6) < 0.7: c = PALE[0]
            if state >= 2 and abs(y - 13 + (x - 2) * 0.35) < 0.6 and x < 10: c = PALE[0]
            s.put(x, y, c)
    return s
