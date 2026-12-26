# Five more detailed looks for the waking stone (23 December 2026; the owner: "show me 5 versions of the boss a little more detailed", with the bosses of a well known cave
# sandbox to learn from). It stays the square stone they chose: a block three tiles across with the game's own grass on it, a mask of pale stone, two hands that are blocks.
#
# What is taken from how such bosses are made, and nothing of how any of them looks:
#   - its outline alone tells it: something breaks out of the square;
#   - one thing on it shines, and that is where to look; the rest is quiet;
#   - two or three materials, each with a job, and every part throws its shade on the part under it;
#   - detail lies in clusters, at corners and round the face, with calm stone between.
#
#   1 carved    the temple's own mason work: a lintel of signs, pilasters, a plinth, a mask with a brow and a nose
#   2 grown     the glade has had it for a thousand years: roots over its shoulders, moss down its front, glowcaps and flowers
#   3 crystal   split open: the temple's light stands out of it in crystals and runs in its cracks
#   4 horned    a ram of stone: two great curled horns, bands of bronze, teeth
#   5 gate      a gatehouse that got up: two towers, a door for a face, lamps
#
# Each is fn(Pose) -> (sheet, what shines), as waking_stone.stone is: its origin the middle of its foot.   python3 -I tools/mockups/look_stone.py

import functools
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

from brush import Canvas, bark, field, rim, shifted, specks, tidy  # noqa: E402
from glade import AMBER, COPPER, FLAME, GLOW, LAV, REPO, Glade, block, sign  # noqa: E402
from kit import h, ramp  # noqa: E402
from overgrowth import MOSS, cushions  # noqa: E402
from simple_bosses import DARK, PALE, Pose, eye, onto, trimmed  # noqa: E402,F401
from waking_stone import lawn  # noqa: E402

BARK = ramp("#241a1c", "#372a21", "#513c29", "#705233", "#906b42", "#b68d57", "#dfba7e")
SIZE, ORIGIN = (170, 150), (85, 122)
HIGH, DEEP = 36, 34                                                              # its front and its top, in pixels


def small(name, ox, oy):
    """One of the game's own small things, from the stage."""
    import glob
    f = sorted(glob.glob(os.path.join(REPO, "build", "shots", "stages", "*", name)))
    return Glade.sprite(f[0], ox, oy) if f else None


FLOWER = lambda: small("thing-*.5.17.png", 5, 17)
SUN = lambda: small("thing-*.6.22.png", 6, 22)
CAPS = lambda: (small("thing-0.13.2.6.13.png", 6, 13), small("glow-0.13.2.6.13.png", 6, 13))


def caps(c, x, y):
    s, g = CAPS()
    if s is not None: onto(c, s, x, y)
    if g is not None: onto(c, g, x, y); c.shine |= shining(c, g, x, y)


def shining(c, g, x, y):
    m = np.zeros((c.H, c.W), bool)
    ys, xs = np.nonzero(g.on)
    m[ys - g.oy + int(y) + c.oy, xs - g.ox + int(x) + c.ox] = True
    return m


# ------------------------------------------------------------------------------------------------------------ mason work

def box(c, x0, x1, y0, y1):
    """The pixels from a place to a place."""
    return (c.x >= x0) & (c.x < x1) & (c.y >= y0) & (c.y < y1)


def ashlar(c, face, y, rows, seed=0, soft=1.0):
    """Courses of squared stones on a front: `rows` of (top, foot, joints). Every stone has a tone of its own, a lit upper edge, a dark lower one, and here and there a chip or a pit."""
    for r, (a, b, joints) in enumerate(rows):
        xs = [-99] + list(joints) + [99]
        for k in range(len(xs) - 1):
            m = face & box(c, xs[k], xs[k + 1], y + a, y + b)
            if not m.any(): continue
            c.tone[m] += (h(k, r, seed) - 0.5) * 1.1 * soft
            c.tone[m & (c.y < y + a + 1)] += 0.9; c.tone[m & (c.x < xs[k] + 1)] += 0.6
            c.tone[m & (c.y >= y + b - 1)] = 0.7; c.tone[m & (c.x >= xs[k + 1] - 1)] = 0.8
            if h(k, r, seed + 5) > 0.55 and b - a > 5 and xs[k] > -90:                 # a chip off its corner
                q = m & ((c.x - xs[k]) + (y + b - 1 - c.y) < 3.2); c.tone[q] = 1.0
    pits = face & (specks(c.x + 400, c.y - y + 400, seed + 9) > 0.965); c.tone[pits] -= 1.3


def sunk(c, m, by=1.5):
    """A panel cut into a front: in the shade along its top and left, light along its foot and right."""
    c.tone[m] -= by
    c.tone[m & ~shifted(m, 0, 1)] = 0.6; c.tone[m & ~shifted(m, 1, 0)] = 0.9
    c.tone[m & ~shifted(m, 0, -1)] += 2.4; c.tone[m & ~shifted(m, -1, 0)] += 1.8


def proud(c, m, by=0.8):
    """A piece that stands out of a front."""
    c.tone[m] += by
    c.tone[m & ~shifted(m, 0, 1)] += 1.6; c.tone[m & ~shifted(m, 1, 0)] += 1.0
    c.tone[m & ~shifted(m, 0, -1)] -= 1.5; c.tone[m & ~shifted(m, -1, 0)] -= 1.4
    for d in (1, 2):
        u = shifted(m, d // 2, d) & c.on & ~m; c.tone[u] -= 1.5 if d == 1 else 0.8


def cut(c, k, x, y, only, lit=0.0, tones=GLOW, big=1.0):
    """One of the lock's four signs cut into a stone, light in it by `lit`."""
    x, y = int(round(x)), int(round(y))
    for v in range(-6, 7):
        for u in range(-6, 7):
            X, Y = int(x + u + c.ox), int(y + v + c.oy)
            if not only[Y, X]: continue
            if sign(k, u / big, v / big): c.dot(x + u, y + v, 1.2 + 3.2 * lit, tones, True) if lit > 0.15 else c.dot(x + u, y + v, 0.6)
            elif sign(k, (u - 1) / big, (v - 1) / big): c.tone[Y, X] += 1.0


def crack(c, pts, only, w=1.0, lit=0.0, tones=GLOW):
    m = c.line(pts, tone=0.3, only=only, w=w)
    c.tone[shifted(m, 1, 1) & only & ~m] += 1.0
    if lit > 0:
        c.ramp[m] = c.of(tones); c.tone[m] = 1.6 + 2.6 * lit; c.shine[m] = True


def moss_on(c, amount, seed, only, down=0.0, y0=0):
    """The temple's moss on part of it, darker the lower it hangs."""
    on, tone = cushions(np.where(only, amount, 0), c.x + 700, c.y + 700, seed, cell=4.4)
    on &= only
    sh = c.on & ~on & (shifted(on, 0, 1) | shifted(on, 1, 1)); c.tone[sh] -= 1.5
    sh = c.on & ~on & shifted(on, 0, 2) & ~sh; c.tone[sh] -= 0.7
    c.tone[on] = np.clip(tone - down * np.clip((c.y - y0) / 24, 0, 1), 0.6, 6)[on]; c.ramp[on] = c.of(MOSS); c.shine[on] = False
    return on


def hanging(c, x0, x1, y, long, seed, only, every=3.4):
    """How far down moss hangs from a line, uneven, in tongues: a mask."""
    n = field(c.x + 60, c.y * 0 + 5, every, seed) * 1.5 - 0.25
    return only & (c.x >= x0) & (c.x < x1) & (c.y >= y) & (c.y < y + long * np.clip(n, 0, 1.1))


def body(c, y, w=27, high=HIGH, deep=DEEP, rows=None, seed=0, mid=4.2):
    """The block itself: its top, a front of courses, and a plinth it stands on."""
    top, face = block(c, -w, w, y, deep, high, LAV, mid)
    ashlar(c, face, y, rows or [(-high, -high + 11, (-15, 13)), (-high + 11, -5, (-20, 20)), (-5, 0, (-19, -7, 6, 17))], seed)
    c.tone[face & (c.y >= y - 5)] -= 0.5
    return top, face


# ------------------------------------------------------------------------------------------------------------ the mask

def left_of_mask(c, y, pieces):
    """What is left of the mask as its five pieces come off, one after another: whole but cracked, a corner gone, its right half gone, only a shard over one eye, nothing."""
    x, v = c.x, c.y - y
    if pieces <= 1: return np.ones((c.H, c.W), bool)
    if pieces == 2: return ~((x > 8.5 + 1.6 * np.sign(np.sin(v * 1.1))) & (v > -9 + (x - 8) * 0.25)) & ~((x > 15) & (v < -16))
    if pieces == 3: return x < 0.6 + 1.7 * np.sign(np.sin(v * 0.8 + 0.6))
    if pieces == 4: return (x < -2.6 + 1.4 * np.sign(np.sin(v * 1.0))) & (v < -6 + 1.5 * np.sign(np.sin(x * 0.9))) & (x + v * 0.4 > -26)
    return np.zeros((c.H, c.W), bool)


def mask(c, p, y, w=20, high=21, brow=0, nose=True, mouth=None, rim_=None, gem=None, tones=PALE, hood=None, cheeks=True):
    """
    The pale stone it wears, `y` its foot: a plate with a brow that stands out over two square holes, a nose, and what else a version gives it. It is lit from the upper left, each
    plane a tone, and its holes are deep: their upper and left edges are in the dark, their lower edge takes the light.
    """
    left = left_of_mask(c, y, p.mask)
    e = y - high * 0.56                                                              # the line of its eyes
    own = (np.abs(c.x + 0.5) < w) & (c.y >= y - high) & (c.y < y)
    if p.mask >= 2:                                                                  # its own face, dark, behind the mask
        c.lay(own, 0.7, LAV, 0); c.tone[own & (c.y < y - high + 2)] = 0.0; c.tone[own & (c.y > y - 3)] = 1.3
        for s in (-1, 1): eye(c, s * 9.5 - 0.5, e, 3.6, "glad" if p.eyes == "soft" else p.eyes, p.light, FLAME if p.eyes == "soft" else AMBER, s) if not left[int(e + c.oy), int(s * 9.5 + c.ox)] else None
        if p.mask >= 5 and p.eyes in ("soft", "off"):                                    # a small mouth, content
            if p.eyes == "off":                                                             # asleep and at ease: its eyes shut, and nothing of them shining
                for X in (-10, 9):
                    for u, q in ((-3, 0), (-2, 1), (-1, 1), (0, 1), (1, 1), (2, 0)): c.dot(X + u, e + q, 3.4, LAV)
            for u, q in ((-3, 0), (-2, 1), (-1, 1), (0, 1), (1, 1), (2, 0)): c.dot(u, y - 5.0 + q, 3.4, FLAME if p.eyes == "soft" else LAV, p.eyes == "soft")
    if p.mask >= 5: return own, e
    m = own & left
    if hood is not None: m &= hood(c, y)
    corner = (np.abs(c.x + 0.5) + np.abs(c.y - (y - high / 2 - 0.5))) < w + high / 2 - 2.2; m &= corner
    c.lay(m, 4.4 - 1.1 * np.clip(c.x / w, -0.3, 1) - 0.7 * (c.y > y - high * 0.42), tones, 3, 1.8, edge=(0.8, 6.0))
    for s in (-1, 1):
        x = s * 9.5 - 0.5
        ring_ = (np.abs(c.x - x) < 6.2) & (np.abs(c.y - e) < 5.8) & m
        hole = (np.abs(c.x - x) < 4.6) & (np.abs(c.y - e) < 4.2) & m
        c.tone[ring_ & ~hole] = 3.0
        c.tone[ring_ & (c.y > e + 4.6)] = 5.8; c.tone[ring_ & (c.x > x + 5) & ~hole] = 5.0 if s < 0 else 4.0
        c.lay(hole, 0.4, DARK, 0); c.tone[hole & (c.y > e + 2.8)] = 1.6
    b = m & (c.y < e - 4.4 + (np.abs(c.x + 0.5) < 5) * 2) & (c.y >= e - 7.6 + brow * 0)                    # its brow
    c.tone[b] = 5.0 - 1.1 * np.clip(c.x[b] / w, -0.2, 1); c.tone[b & ~shifted(b, 0, 1)] = 6.0; under = shifted(b, 0, 1) & ~b & m & (c.ramp == c.of(tones)); c.tone[under] -= 1.5
    if nose:
        n = m & (np.abs(c.x + 0.5) < 2.6) & (c.y >= e - 4) & (c.y < e + 6.4); c.tone[n] = 4.8
        c.tone[n & (c.x < -1.6)] = 6.0; c.tone[n & (c.x > 0.8)] = 3.0; c.tone[m & (np.abs(c.x + 0.5) < 3.2) & (np.abs(c.y - e - 6.8) < 0.6)] = 1.8
    if cheeks:
        for s in (-1, 1):
            for k in range(2): c.line([(s * (w - 3) - 0.5, e + 7 + k * 2.2), (s * (w - 9) - 0.5, e + 7 + k * 2.2)], tone=2.2, only=m)
    if mouth == "slit":
        q = m & (np.abs(c.x + 0.5) < 6) & (np.abs(c.y - y + 2.6) < 1.0); c.tone[q] = 0.8; c.tone[shifted(q, 0, 1) & m & ~q] = 5.8
    if mouth == "teeth":
        q = m & (np.abs(c.x + 0.5) < 13) & (c.y >= y - 6) & (c.y < y - 1.4); c.lay(q, 0.5, DARK, 0)
        for k in range(-6, 6):
            t = q & (c.x >= k * 2 + 0) & (c.x < k * 2 + 2); up = k % 2 == 0
            t &= (c.y < y - 3) if up else (c.y >= y - 3.6); c.lay(t & (c.x < k * 2 + 1.5 + up), 5.4 if up else 4.2, tones, 0)
    if gem is not None and p.eyes != "off" or gem == "dark":
        g = (np.abs(c.x + 0.5) + np.abs(c.y - e + 7.4) * 0.9) < 3.6; c.lay(g, 4.6 - (c.x > -0.5) * 1.4, GLOW, 1, shine=True); c.dot(-1, e - 9, 5, GLOW, True)
    if p.eyes != "off":
        for s in (-1, 1):
            if left[int(e + c.oy), int(s * 9.5 + c.ox)]: eye(c, s * 9.5 - 0.5, e, 2.8, p.eyes, p.light, AMBER if p.eyes == "cross" else GLOW, s)
    if p.mask >= 1: crack(c, [(3, y - high), (1, y - high * 0.74), (5, y - high * 0.5), (2, y - high * 0.26), (4, y)], m); crack(c, [(5, y - high * 0.5), (12, y - high * 0.30), (15, y - high * 0.26), (20, y - high * 0.36)], m)
    if p.mask >= 2: crack(c, [(-20, y - high * 0.34), (-14, y - high * 0.22), (-9, y - high * 0.26), (-6, y)], m); crack(c, [(-6, y - high), (-4, y - high * 0.82), (-7, y - high * 0.72)], m)
    return m, e


# ------------------------------------------------------------------------------------------------------------ its hands

def fist(c, X, low, i, p, how):
    """A hand, its foot at (X, low): a block a tile across with a sign on its framed top, fingers cut in its front, and the cuff that binds it. `how` dresses it as its version is dressed."""
    lit = p.light if p.eyes != "off" else 0.0
    t, f = block(c, X - 10, X + 10, low, 16, 15, LAV, 4.6)
    for q in (-5, 0, 5): c.line([(X + q, low - 7), (X + q, low - 1)], tone=0.5, only=f); c.line([(X + q + 1, low - 7), (X + q + 1, low - 2)], by=1.2, only=f)
    k = f & (c.y >= low - 7) & (c.y < low - 6); c.tone[k] += 1.3                                 # its knuckles take the light
    c.tone[f & (c.y >= low - 2)] -= 0.7
    fr = t & (np.abs(c.x - X + 0.5) < 7.4) & (c.y > low - 29.5) & (c.y < low - 16.5); sunk(c, fr, 0.6)
    burn = getattr(p, "warn", (0.0, 0.0))[i]
    cut(c, (1, 3)[i], X - 1, low - 23, fr, burn, AMBER)
    for sx in (-8, 7): c.dot(X + sx, low - 30, 2.4); c.dot(X + sx, low - 17, 2.4)
    st = p.cuffs[i]
    if st >= 2:                                                                      # its cuff is gone: a pale mark where it sat
        q = f & (c.y >= low - 14) & (c.y < low - 8); c.tone[q] += 0.9; c.tone[q & (c.y < low - 13)] = 0.8; c.tone[q & (c.y >= low - 9)] = 1.0
        if how: how(c, X, low, i, p, t, f, q)
        return
    band = (np.abs(c.x - X + 0.5) < 11) & (c.y >= low - 15) & (c.y < low - 8)
    c.lay(band, 4.6 - 1.5 * np.clip((c.x - X) / 10, -0.4, 1), PALE, 2, 1.5, edge=(0.8, 5.8))
    g = band & (np.abs(c.y - low + 11.5) < 0.6) & (np.abs(c.x - X + 0.5) < 9)
    c.lay(g, 4.0 * lit if lit > 0.3 else 1.0, GLOW if lit > 0.3 else PALE, 0, shine=lit > 0.3)
    for sx in (-7, 6): q = box(c, X + sx - 1, X + sx + 2, low - 14, low - 9); c.tone[q & band] = 5.4; c.tone[box(c, X + sx + 1, X + sx + 2, low - 14, low - 9) & band] = 2.0; c.ramp[q & band] = c.of(PALE); c.shine[q & band] = False
    if st == 1:                                                                      # cracked: a corner off it, its light broken
        gone = band & (c.x - X + (c.y - low + 15) * 0.7 > 9); c.ramp[gone & ~f] = -1; c.ramp[gone & f] = c.of(LAV); c.tone[gone & f] = 1.2; c.shine[gone] = False
        for a in ([(X - 5, low - 15), (X - 3, low - 12), (X - 5, low - 9)], [(X + 2, low - 15), (X + 4, low - 12), (X + 1, low - 9)]): q = c.line(a, tone=0.2, only=band & ~gone); c.ramp[q] = c.of(PALE); c.shine[q] = False
        q = band & ~gone & (np.abs(c.x - X - 1) < 1.6) & (np.abs(c.y - low + 11.5) < 0.6); c.ramp[q] = c.of(PALE); c.tone[q] = 1.0; c.shine[q] = False
    if how: how(c, X, low, i, p, t, f, band)


def hands(c, p, y, how=None):
    for i, at in enumerate((p.left, p.right)):
        if at is not None: fist(c, round(at[0]), round(at[1]) - round(at[2]) + 2, i, p, how)


def begin(p):
    c = Canvas(SIZE[0], SIZE[1] + 60, *ORIGIN)
    return c, 0


def corners_bare(c, top, y, a=9, b=8):
    """Two corners of the top where the stone shows through the grass."""
    back = y - HIGH - DEEP
    return top & ((((c.x + 27) + (c.y - back) * 0.9) < a + 2.4 * np.sin(c.x * 0.9)) | (((27 - c.x) + (y - HIGH - c.y) * 1.1) < b + 2.0 * np.sin(c.y * 1.1)))


# ------------------------------------------------------------------------------------------------------------ 1  carved

def carved(p):
    c, y = begin(p)
    a = p.light if p.eyes != "off" else 0.0
    top, face = body(c, y, seed=3)
    back = y - HIGH - DEEP
    inner = top & (np.abs(c.x + 0.5) < 22) & (c.y >= back + 5) & (c.y < y - HIGH - 4)              # the grass lies in a frame of stone
    lawn(c, inner, 3, 3)
    c.tone[top & ~inner] = 4.4 - 0.7 * (c.x[top & ~inner] > 20)
    for q in (-13, 1, 14): c.line([(q, back), (q, back + 4)], tone=1.4, only=top & ~inner); c.line([(q + 3, y - HIGH - 4), (q + 3, y - HIGH)], tone=1.4, only=top & ~inner)
    for q in (14, 25): c.line([(-27, back + q), (-23, back + q)], tone=1.4, only=top & ~inner); c.line([(22, back + q - 3), (27, back + q - 3)], tone=1.4, only=top & ~inner)
    edge_ = top & ~inner; c.tone[edge_ & ((c.y < back + 1) | (c.x < -26))] = 6.4; c.tone[edge_ & (shifted(inner, 0, 1) | shifted(inner, 1, 0))] = 5.8; c.tone[edge_ & (shifted(inner, 0, -1) | shifted(inner, -1, 0))] = 2.0
    c.tone[inner & (c.y < back + 7)] -= 1.4; c.tone[inner & (c.x < -20)] -= 1.0
    f = FLOWER()
    if f is not None: onto(c, f, -9, y - HIGH - 11)
    for s in (-1, 1):                                                                 # a pilaster at each corner: a base, a shaft with a panel in it, a cap
        x0 = -29 if s < 0 else 22
        shaft = box(c, x0, x0 + 7, y - 27, y - 5); c.lay(shaft, 3.7 - (s > 0) * 0.9, LAV, 0); proud(c, shaft, 0)
        sunk(c, box(c, x0 + 2, x0 + 5, y - 24, y - 8), 0.9)
        for (u0, u1, v0, v1) in ((-1, 8, -30, -26), (-1, 8, -5, 0)):
            q = box(c, x0 + u0, x0 + u1, y + v0, y + v1); c.lay(q, 4.4 - (s > 0) * 0.9, LAV, 1); proud(c, q, 0)
    for (x, v, k) in ((-24, back + 6, 0), (23, back + 6, 3), (-24, y - HIGH + 1, 1), (23, y - HIGH + 1, 2)):  # a stone on each corner of it, a sign on its top
        t, f_ = block(c, x - 7, x + 7, v, 12, 6, LAV, 4.7 - (x > 0) * 0.5)
        fr = t & (np.abs(c.x - x + 0.5) < 5) & (c.y > v - 17) & (c.y < v - 8); sunk(c, fr, 0.5); cut(c, k, x - 1, v - 12.4, fr, a * 0.6, big=0.6)
    lintel = box(c, -22, 22, y - 33, y - 25); c.lay(lintel, 4.2 - 0.7 * np.clip(c.x / 20, 0, 1), LAV, 2, 1.5); proud(c, lintel, 0)
    for k, x in enumerate((-15, -8, -1, 6, 13)): cut(c, k, x, y - 29.4, lintel, a * 0.8, big=0.62)       # five signs along the lintel
    m, e = mask(c, p, y - 2, 20, 22, mouth="slit", gem=None)
    if p.mask < 2: crack(c, [(14, y - 24), (12, y - 20), (15, y - 17)], m); crack(c, [(-19, y - 6), (-15, y - 5), (-13, y - 2)], m)
    crack(c, [(-27, y - 20), (-25, y - 16), (-27, y - 11)], face)
    moss_on(c, 0.62, 5, hanging(c, -31, -16, y - 6, 8, 3, c.on) | hanging(c, 15, 31, y - 5, 7, 8, c.on))
    hands(c, p, y)
    return trimmed(c, SIZE)


# ------------------------------------------------------------------------------------------------------------ 2  grown

def grown(p):
    c, y = begin(p)
    top, face = body(c, y, seed=8)
    lawn(c, top, 6, 7)
    m, e = mask(c, p, y - 3, 20, 21, mouth=None)
    crack(c, [(5, y - 24), (3, y - 19), (6, y - 13), (4, y - 8), (6, y - 3)], m)
    # moss: down both its sides from the grass, over a corner of the mask, a beard under it, cushions along its foot
    n = field(c.x + 60, c.y * 0 + 5, 3.0, 14)
    side = c.on & (c.y >= y - HIGH) & (c.y < y - HIGH + 9 + (np.abs(c.x) - 15) * 1.9 + 9 * n) & (np.abs(c.x) > 15) & ~(m & (c.x < 14))
    moss_on(c, 0.66, 21, side, 1.7, y - HIGH)
    moss_on(c, 0.55, 23, hanging(c, -15, 15, y - HIGH + 2, 8, 9, c.on & ~m, 2.6), 1.0, y - HIGH)
    beard = c.on & (c.y > y - 4.5 - 3.5 * field(c.x + 30, c.y * 0 + 3, 4.0, 5)) & (np.abs(c.x) < 21)
    moss_on(c, 0.72, 25, beard, 0.7, y - 6)
    moss_on(c, 0.70, 27, c.on & (c.disc(-23, y - 2, 8, 5) | c.disc(24, y - 1, 7, 4)))
    stump, rock, rocks = small("thing-*.26.9.14.png", 9, 14), small("thing-*.10.15.png", 10, 15), small("thing-*.8.13.png", 8, 13)
    caps_at = [(-31, y + 2)]
    for s, x, v in ((rock, -14, -20), (SUN(), 4, -17), (stump, 16, -12), (FLOWER(), -4, -8), (FLOWER(), -19, -5)):
        if s is not None:
            sh = np.zeros_like(top); ys, xs = np.nonzero(s.on); foot = ys.max()
            for u in range(-6, 9): sh |= box(c, x + u, x + u + 1, y - HIGH + v - 2, y - HIGH + v + 1)
            onto(c, s, x, y - HIGH + v)
    caps(c, 7, y - HIGH - 2)
    for q in caps_at: caps(c, *q)

    def how(c, X, low, i, p, t, f, band):
        moss_on(c, 0.70, 31 + i, t & ((c.x - X) * (1 if i else -1) > 3 + 2 * np.sin(c.y)), 0)
        moss_on(c, 0.68, 41 + i, hanging(c, X + (2 if i else -10), X + (10 if i else -2), low - 15, 11, 5 + i, c.on, 2.6), 1.0, low - 15)
        moss_on(c, 0.66, 45 + i, box(c, X - 10, X + 10, low - 3, low + 1) & c.on)
        if i == 0:
            s = FLOWER()
            if s is not None: onto(c, s, X - 4, low - 19)
    hands(c, p, y, how)
    return trimmed(c, SIZE)


# ------------------------------------------------------------------------------------------------------------ 3  crystal

def shard(c, x, y, long, w, lean=0.0, lit=1.0):
    """One crystal: a prism of two sides and a point, its left side bright, its right deep, an edge of light between them."""
    tip = (x + lean * long, y - long)
    left = c.solid([(x - w / 2, y), (x + lean * long * 0.72 - w / 2, y - long * 0.74), tip, (x + lean * long * 0.72 + w * 0.10, y - long * 0.66), (x + w * 0.10, y + 1)])
    right = c.solid([(x + w * 0.10, y + 1), (x + lean * long * 0.72 + w * 0.10, y - long * 0.66), tip, (x + lean * long * 0.72 + w / 2, y - long * 0.70), (x + w / 2, y)])
    k = np.clip((y - c.y) / long, 0, 1)
    c.lay(left | right, 2, GLOW, 2, 1.4)
    c.lay(right & ~left, (1.0 + 1.3 * k) * (0.5 + 0.5 * lit), GLOW, 0, shine=lit > 0.3)
    c.lay(left, (2.6 + 1.5 * k) * (0.45 + 0.55 * lit), GLOW, 0, shine=lit > 0.3)
    r = left & shifted(right, -1, 0); c.tone[r] = 5 * (0.4 + 0.6 * lit)
    c.tone[(left | right) & ~shifted(left | right, -1, 0) & (c.y > y - long * 0.7)] = 0.6
    c.dot(tip[0], tip[1] + 1, 5 * (0.4 + 0.6 * lit), GLOW, lit > 0.3)


def crystal(p):
    c, y = begin(p)
    a = p.light if p.eyes != "off" else 0.25
    top, face = body(c, y, seed=5)
    # its north-east shoulder is broken off, and what is in it stands out
    gap = (top | face) & ((c.x - 27) * 0.9 + (y - 47 - c.y) * 0.75 + 3.0 * np.sin(c.y * 0.7) + 1.5 * np.sin(c.x * 1.3) > -13) & (c.y < y - 26)
    lawn(c, top & ~gap & ~corners_bare(c, top, y, 9, 0), 9, 5)
    side = shifted(gap, -1, 0) & ~gap | shifted(gap, 0, -1) & ~gap | shifted(gap, 0, 1) & ~gap
    q = np.floor((c.x * 0.8 + c.y * 0.5 + 200) / 6) + np.floor((c.y * 0.9 - c.x * 0.4 + 200) / 7) * 3                    # torn stone, in a few planes
    c.tone[gap] = (1.2 + 1.6 * specks(q * 5, q * 0 + 3, 4))[gap]; c.ramp[gap] = c.of(LAV); c.shine[gap] = False
    c.lay(gap & (np.abs(c.x - 19) + np.abs(c.y - y + 52) * 0.8 < 13), 0.6, LAV, 0)
    side &= c.on; c.ramp[side] = c.of(LAV); c.tone[side] = 5.4; far = gap & (shifted(side, 0, 1) | shifted(side, 1, 0)); c.tone[far] = 0.6
    for q in ((25, y - 58, 13, 6, 0.34), (13, y - 63, 15, 6, -0.12), (19, y - 57, 25, 9, 0.10), (28, y - 47, 14, 6, 0.42), (13, y - 53, 11, 5, -0.2), (22, y - 45, 16, 7, 0.22)): shard(c, *q, lit=a)
    m, e = mask(c, p, y - 3, 20, 21, mouth=None, gem="dark" if p.eyes == "off" else True)
    crack(c, [(20, y - 34), (22, y - 27), (20, y - 21), (23, y - 14), (21, y - 8), (24, y)], face & ~m, lit=a, w=1.6)
    crack(c, [(-21, y - 30), (-24, y - 22), (-22, y - 15), (-25, y - 7), (-23, y)], face & ~m, lit=a * 0.7)
    crack(c, [(8, y - 24), (10, y - 20), (15, y - 18), (17, y - 14), (15, y - 10), (18, y - 4)], m, lit=a * 0.9)
    crack(c, [(-19, y - 7), (-14, y - 8), (-12, y - 4)], m)
    for q in ((-29, y + 1, 9, 5, -0.36), (-25, y + 2, 13, 5, -0.12), (27, y + 2, 8, 4, 0.3)): shard(c, *q, lit=a)
    f = FLOWER()
    if f is not None: onto(c, f, -14, y - HIGH - 9)

    def how(c, X, low, i, p, t, f, band):
        s = 1 if i else -1
        crack(c, [(X - s * 6, low - 7), (X - s * 3, low - 4), (X - s * 5, low)], f, lit=a * 0.8)
        for q in ((X + s * 8, low - 21, 10, 5, s * 0.30), (X + s * 4, low - 25, 13, 5, s * 0.12), (X + s * 9, low - 28, 8, 4, s * 0.4)): shard(c, *q, lit=a)
    hands(c, p, y, how)
    return trimmed(c, SIZE)


# ------------------------------------------------------------------------------------------------------------ 4  horned

def horn(c, s, y):
    """A ram's horn of the pale stone: out of the corner of its brow, round and down and forward to a point, ringed all along."""
    c.lay(c.disc(s * 32 - 0.5, y - 34, 8, 8), 0.4, PALE, 0)
    pts, ws = [], []
    for k in range(60):
        f = k / 59
        a = np.radians(-158 + 415 * f); r = 17.5 * (1 - f) ** 0.62 * 0.78 + 3.6
        pts.append((32 + r * np.cos(a), y - 35 + r * 0.98 * np.sin(a))); ws.append(12.5 * (1 - f) ** 0.6 + 2.2)
    pts = np.array(pts); ws = np.array(ws)
    val, at, over = np.full((c.H, c.W), -9.0), np.zeros((c.H, c.W)), np.full((c.H, c.W), -1.0)
    X = c.x * s
    for k in range(60):                                                              # drawn from its root to its tip, each piece over the last
        d = np.hypot(X - pts[k, 0], c.y - pts[k, 1]) / (ws[k] / 2)
        m = d < 1
        dx, dy = (c.x - pts[k, 0] * s) / (ws[k] / 2), (c.y - pts[k, 1]) / (ws[k] / 2)
        val = np.where(m, 0.60 - 0.42 * dx - 0.62 * dy - 0.55 * d ** 3, val); at = np.where(m, k, at); over = np.where(m, k, over)
    on = over >= 0
    t = 3.5 + 2.0 * (val - 0.3)
    ring_ = (at.astype(int) % 6) < 2; t = np.where(ring_, t - 1.5, t); t = np.where((at.astype(int) % 6) == 2, t + 0.7, t)
    jump = on & (np.abs(over - np.roll(over, 1, 1)) > 14) | on & (np.abs(over - np.roll(over, 1, 0)) > 14)
    c.lay(on, np.clip(t, 0.4, 6), PALE, 4, 1.8, edge=(0.4, 4.6)); c.tone[jump] = 0.3


def horned(p):
    c, y = begin(p)
    a = p.light if p.eyes != "off" else 0.0
    top, face = body(c, y, seed=14)
    lawn(c, top & ~corners_bare(c, top, y, 5, 0), 12, 5)
    for v0, v1 in ((-9, -4),):                                                       # a belt of bronze with studs in it
        b = face & (c.y >= y + v0) & (c.y < y + v1); c.lay(b, 3.0 - 1.1 * np.clip(c.x / 27, -0.3, 1), COPPER, 1); proud(c, b, 0)
        for x in range(-24, 26, 6): c.dot(x, y + v0 + 2, 5); c.dot(x + 1, y + v0 + 2, 3.6); c.dot(x, y + v0 + 3, 2.4); c.dot(x + 1, y + v0 + 3, 1.0)
    for x0 in (-3.5,):                                                               # a strap of bronze over the grass, front to back
        b = top & (np.abs(c.x + 0.5) < 4) | face & (np.abs(c.x + 0.5) < 4) & (c.y < y - 28)
        c.lay(b, 3.4 - 0.9 * np.clip((c.y - y + HIGH) / 6, 0, 1), COPPER, 2, 1.4); c.tone[b & (c.x < -3.4)] = 4.6; c.tone[b & (c.x > 2.4)] = 1.6
        for v in range(-66, -36, 7): c.dot(-1, y + v, 5); c.dot(0, y + v, 3.8); c.dot(-1, y + v + 1, 2.2); c.dot(0, y + v + 1, 1.2)
    for s in (-1, 1):
        horn(c, s, y + 1)
        q = c.shape([(s * 13, y - 41), (s * 19, y - 45), (s * 22, y - 37), (s * 21, y - 28), (s * 14, y - 27)]); c.lay(q, 3.2 - (s > 0) * 0.8, COPPER, 2, edge=(0.6, 4.8)); c.dot(s * 17, y - 40, 5); c.dot(s * 18, y - 33, 5)   # the socket each grows from
    m, e = mask(c, p, y - 1, 21, 27, mouth="teeth", gem="dark" if p.eyes == "off" else True, cheeks=False)
    edge_ = m & (np.abs(c.x + 0.5) > 18.4); c.lay(edge_, 3.4 - (c.x > 0) * 1.0, COPPER, 0); c.tone[edge_ & (np.abs(c.x + 0.5) > 20)] -= 0.9
    for s in (-1, 1): crack(c, [(s * 14, e + 6), (s * 12, e + 8), (s * 15, e + 10)], m)
    f = FLOWER()
    if f is not None: onto(c, f, -13, y - HIGH - 10)

    def how(c, X, low, i, p, t, f, band):
        for sx in (-10, 7):                                                          # bronze at its corners
            q = (t | f) & box(c, X + sx, X + sx + 3, low - 31, low); c.lay(q, 3.2 - (sx > 0) * 1.1 - (c.y > low - 15) * 0.8, COPPER, 0); c.tone[q & ~shifted(q, 1, 0)] += 1.4
            for v in (-28, -20, -5): c.dot(X + sx + 1, low + v, 5)
        fr = c.on & (np.abs(c.x - X + 0.5) < 11) & (c.y >= low - 15) & (c.y < low - 8); c.lay(fr, 4.6 - 1.5 * np.clip((c.x - X) / 10, -0.4, 1), PALE, 0, edge=(0.8, 5.8))
        g = fr & (np.abs(c.y - low + 11.5) < 0.6) & (np.abs(c.x - X + 0.5) < 9); c.lay(g, 4.0 * a if a > 0.3 else 1.0, GLOW if a > 0.3 else PALE, 0, shine=a > 0.3)
        for k in (-7, -2, 3, 8): c.lay(box(c, X + k - 2, X + k + 1, low - 4, low + 2) & (np.abs(c.x - X - k + 0.5) < (low + 2.5 - c.y) * 0.5), 5.2 - 0.2 * k, PALE, 0)            # claws
    hands(c, p, y, how)
    return trimmed(c, SIZE)


# ------------------------------------------------------------------------------------------------------------ 5  gate

def gate(p):
    c, y = begin(p)
    a = p.light if p.eyes != "off" else 0.0
    top, face = body(c, y, seed=21)
    back = y - HIGH - DEEP
    lawn(c, top, 15, 4)
    for k, x in enumerate(range(-14, 27, 10)):                                          # battlements along its far edge, one of them gone
        if k == 3: continue
        t, f = block(c, x - 3, x + 4, back + 6, 6, 6, LAV, 4.8 - 0.2 * k)
    def tower(x, up, broken=False):
        k = 0.8 if x > 0 else 0.0
        t, f = block(c, x - 8, x + 8, y + 2, 14, HIGH + up, LAV, 4.4 - k)
        ashlar(c, f, y + 2, [(-HIGH - up, -HIGH - up + 9, (x,)), (-HIGH - up + 9, -30, (x - 3,)), (-30, -20, (x + 2,)), (-20, -10, (x - 2,)), (-10, 0, (x + 3,))], int(x) + 60)
        sl = box(c, x - 4, x + 3, y - 29, y - 11) & f; sunk(c, sl, 1.0)
        cut(c, 0 if x < 0 else 2, x - 1, y - 20.5, sl, a * 0.8, big=0.72)
        if broken:                                                                 # its head is gone: the stones of its last courses stand at their own heights
            c.tone[t] = 1.4
            for (u, v, w, hi, d) in ((-8, 14, 6, 10, 6), (-2, 14, 5, 7, 7), (3, 14, 5, 3, 7), (-8, 5, 5, 5, 7), (-3, 4, 5, 3, 7), (2, 3, 6, 7, 6)):
                block(c, x + u, x + u + w, y - HIGH - up + 14 - v - 0, d, hi, LAV, 4.6 - k)
        else:
            t2, f2 = block(c, x - 10, x + 10, y - HIGH - up + 5, 17, 6, LAV, 4.8 - k)
            for q in range(-8, 9, 4): c.line([(x + q, y - HIGH - up), (x + q, y - HIGH - up + 4)], tone=1.2, only=f2)
            fr = t2 & (np.abs(c.x - x + 0.5) < 6.6) & (c.y > y - HIGH - up - 15) & (c.y < y - HIGH - up - 4); sunk(c, fr, 0.9)
            bowl = c.disc(x - 0.5, y - HIGH - up - 9, 4.8, 3.6)
            if a > 0.1: c.lay(bowl, 5.0 - 2.4 * np.hypot((c.x - x + 1) / 5, (c.y - y + HIGH + up + 10) / 4), GLOW, 0, shine=True)
            else: c.lay(bowl, 0.8, LAV, 0)
    tower(-26, 14); tower(26, 0, True)
    arch = box(c, -18, 18, y - 33, y); c.lay(arch, 3.9 - 0.8 * np.clip(c.x / 18, 0, 1), LAV, 1); proud(c, arch, 0)              # its doorway: an arch with a keystone, the mask in it
    for k in range(-3, 4): c.line([(k * 5.2, y - 33), (k * 4.4, y - 26)], tone=0.9, only=arch)
    m, e = mask(c, p, y, 16, 27, mouth=None, cheeks=False)
    q = m & (c.y > e + 6.6); c.lay(q, 0.5, DARK, 0)                                           # a grate under its eyes, as a gate has
    for x in range(-13, 14, 5): g = q & (np.abs(c.x - x + 0.5) < 1.6); c.lay(g, 3.4 - 0.05 * x, COPPER, 0); c.tone[g & (c.x < x - 1)] = 5; c.tone[g & (c.x >= x + 0.5)] = 1.4; c.tone[g & (c.y > y - 2)] = 1.0
    g = q & (np.abs(c.y - e - 9.5) < 1.6); c.lay(g, 3.6 - (c.x > 0) * 0.7, COPPER, 1); c.tone[g & ~shifted(g, 0, 1)] = 5; [c.dot(x - 0.5, e + 9.5, 1.0) for x in range(-13, 14, 5)]
    key = box(c, -5, 4, y - 36, y - 25); c.lay(key, 4.8, LAV, 1); proud(c, key, 0); cut(c, 1, -1, y - 30.5, key, a, big=0.74)
    moss_on(c, 0.70, 51, hanging(c, 25, 36, y - HIGH + 1, 24, 7, c.on & ~arch, 2.6), 1.6, y - HIGH)
    moss_on(c, 0.66, 53, hanging(c, -36, -18, y - 7, 9, 3, c.on & ~arch, 3.0))
    f = FLOWER()
    if f is not None: onto(c, f, 6, y - HIGH - 10)

    def how(c, X, low, i, p, t, f, band):
        for q in (-9, -3, 3): block(c, X + q, X + q + 5, low - 28, 4, 4, LAV, 5.0 - (q > 0) * 0.6)            # battlements along its far edge
    hands(c, p, y, how)
    return trimmed(c, SIZE)


VERSIONS = [("1  Carved", carved), ("2  Overgrown", grown), ("3  Crystal", crystal), ("4  Horned", horned), ("5  Gatehouse", gate)]
