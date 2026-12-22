# What stands in the temple, in one stone (22 December 2026, fifth round): the altar with its spring, pillars whole and broken, drums of one that fell, stones out of a
# wall, a lamp on a post, jars; and the walls themselves where they have come down. Every piece is a top that takes the light, a front under it, a side in the shade
# (docs/art/view.md), stands on whole tiles, and may have moss on it (overgrowth.py). Nothing here is a step or a raised floor: the owner wants none.

import numpy as np
from scipy.interpolate import PchipInterpolator

from brush import Canvas, field, rim, shifted, specks, tidy
from glade import GRASS, GLOW, LAV, COPPER, block, lh, sign
from kit import Sheet, h, ramp
from overgrowth import MOSS, cushions

CLAY = ramp("#3a1c24", "#64312f", "#8e4c39", "#b66d46", "#d89660", "#f0c48c", "#fce6bd")


def overgrow(c, top, seed=0, share=0.7, hang=7, only=None):
    """Moss on what a canvas holds: cushions of it over `top`, and tongues of it hanging from the front edge of that. `share` is how much of the top it takes."""
    X, Y = c.x + 400 + seed * 37, c.y + 400 + seed * 11
    on, tone = cushions(np.where(top, field(X, Y, 9.0, seed + 3) * 1.3 - 0.75 + share * 1.1, 0), X, Y, seed + 17, cell=4.4)
    on &= top
    reach = np.zeros(c.W)
    lows = c.H - 1 - np.argmax(top[::-1], axis=0)
    for x in np.nonzero(top.any(0))[0]:
        if on[max(0, lows[x] - 1):lows[x] + 1, x].any(): reach[x] = 1.5 + hang * np.clip(field(np.array(x + 40.0 + seed * 5), np.array(3.0), 3.4, seed + 9) * 1.5 - 0.3, 0, 1)
    yy = np.arange(c.H)[:, None]
    under = c.on & ~top & (yy > lows[None, :]) & (yy <= lows[None, :] + reach[None, :]) & top.any(0)[None, :]
    if only is not None: under &= only
    o2, t2 = cushions(np.where(under, 0.62, 0), X, Y, seed + 23, cell=4.0, dark=0.3)
    t2 = np.where(o2, t2, 2.2) - 1.3 * np.clip((yy - lows[None, :]) / 9, 0, 1)
    end = under & ~shifted(under, 0, -1)
    t2 = np.where(end, 1.0, t2)
    below = c.on & ~top & ~under & (shifted(under, 0, 1) | shifted(under, 0, 2))
    c.tone[below] -= 1.3
    k = c.of(MOSS)
    edge = top & ~on & (shifted(on, 0, 1) | shifted(on, 1, 0))
    c.tone[edge] -= 1.2
    for m, t in ((on, tone), (under, t2)): c.tone[m], c.ramp[m], c.shine[m] = t[m], k, False


def carved(c, k, x, y, face=None, r=5):
    """One of the four signs cut into a front, its lower right side catching the light."""
    for v in range(-5, 6):
        for u in range(-5, 6):
            if abs(v) > r: continue
            if sign(k, u, v): c.dot(x + u, y + v, 0.6)
            elif sign(k, u - 1, v - 1): c.dot(x + u, y + v, 4.6)


# ------------------------------------------------------------------------------------------------------------ the altar

def altar(lit=1.0, t=0.0):
    """
    Three tiles by two: a stone table with a dish cut in its top, where something is to be laid. Out of the mouth of a small hooded face on its front the dish's water
    falls into the floor, where the light runs on to the lock.
    """
    c = Canvas(84, 84, 42, 66)
    block(c, -25, 25, 0, 21, 3, mid=3.4)
    _, body = block(c, -22, 22, -2, 17, 12, mid=4.4)
    top, lip = block(c, -26, 26, -14, 21, 5, mid=4.9)
    c.tone[body & (c.y < -12)] = 0.9                                          # under the slab it is dark
    c.tone[body & (c.y >= -12) & (c.y < -11)] -= 0.8
    for k, x in ((1, -14), (0, 13)):
        m = (np.abs(c.x - x) < 6.5) & (c.y >= -11.5) & (c.y < -2.5) & body
        c.tone[m] = 2.7; c.tone[m & (c.x < x - 5.5)] = 1.2; c.tone[m & (c.y >= -3.5)] = 4.4; c.tone[m & (c.x > x + 5.4)] = 3.9
        carved(c, k, x, -7, r=4)
    for x in range(-24, 25, 12):                                              # the slab is of several
        if x in (-24, 24): continue
        c.tone[(np.abs(c.x - x) < 0.5) & lip] = 1.8; c.tone[(np.abs(c.x - x - 1) < 0.5) & lip] += 0.6
    inner = top & (np.abs(c.x + 0.5) < 23) & (c.y > -38) & (c.y < -21)          # a line let into its top, all round
    c.tone[inner & ((c.y < -37) | (c.x < -22))] = 3.2
    c.tone[inner & ((c.y > -23) | (c.x > 21))] = 6.0
    c.lay(c.disc(0, -29.5, 11.0, 7.4), 6.7 - 0.8 * (c.x + c.y + 29 > 4), LAV, 0); c.lay(c.disc(0.2, -29, 9.2, 6.0), 0.8, LAV, 0)
    w = c.disc(0.2, -28, 8.2, 4.6)
    if lit > 0.2:
        c.lay(w, 1.5 + 2.3 * lit * (1 - np.hypot(c.x / 9.4, (c.y + 27.4) / 5.2)) + (c.y < -29) * 0.6, GLOW, 0, shine=True)
        r = np.hypot(c.x - 0.2, (c.y + 28) * 1.7)
        c.tone[w & (np.abs(r - 2 - (t * 3.2) % 6) < 0.6)] += 0.9
    else: c.lay(w, 1.4, LAV, 0)
    # the face in its front: a hood, the dark in it, two eyes, and the water out of its mouth
    hood = c.shape([(-5.4, -2), (-6.6, -8), (-5, -14), (0, -17.4), (5, -14), (6.6, -8), (5.4, -2)])
    c.lay(hood, 5.0 - 1.5 * np.clip((c.x + 1) / 6, 0, 1) + 0.9 * np.clip((-11 - c.y) / 6, 0, 1), LAV, 2, 1.6, edge=(1.4, 6.6))
    dark = c.disc(0, -8.0, 3.9, 5.2); c.lay(dark, 0.3, LAV, 0)
    c.tone[hood & ~dark & shifted(dark, 0, 1)] = 6.0
    for s in (-1, 1): c.dot(s * 2 - (s > 0) * 0, -9, 4.4 * max(0.25, lit), GLOW, lit > 0.2)
    fall = (np.abs(c.x) < 1.6) & (c.y >= -6) & (c.y < 1)
    if lit > 0.2: c.lay(fall, 2.6 + 1.6 * lit * (np.sin((c.y - t * 26) * 1.1 + c.x) > 0.1) - 0.5 * (np.abs(c.x) > 0.6), GLOW, 0, shine=True)
    else: c.lay(fall & (c.x < 0.5) & (c.x > -1), 1.2, LAV, 0)
    overgrow(c, top & (c.x < -9) & (np.hypot(c.x + 26, c.y + 18) < 17), 4, 0.9, 6)
    return c.done()


# ------------------------------------------------------------------------------------------------------------ pillars

def pillar(high=32, k=0, seed=0, moss=0.0, broken=False, lean=0.6):
    """
    A pillar on one tile: a square foot, a shaft with one of the lock's signs, and a cap whose top is framed. Or, broken, a shaft that ends in its own rough heart,
    lower on one side (`lean`, how much a pixel across).
    """
    c = Canvas(44, 88, 22, 76)
    foot, front = block(c, -9, 8, 0, 11, 4, mid=3.4)
    c.tone[foot & (c.x >= -8) & (c.x < 7) & (c.y > -14)] = 3.0
    y, u = -5, c.x + 0.5
    chip = np.round((specks(c.x + 50 + seed * 7, c.x * 0 + 2, seed, 3) - 0.5) * 3.0 + np.floor((c.x + 6) / 3) * 3 * lean - 6 * lean) if broken else 0
    shaft = (np.abs(u) < 6) & (c.y >= y - high + chip) & (c.y < y)
    c.lay(shaft, np.select([u < -4.5, u < -3, u < 2, u < 4], [5.4, 4.6, 3.8, 3.0], 1.9) - 0.9 * np.clip((c.y - y + 5) / 5, 0, 1), LAV, 0)
    c.tone[foot & c.on & ~shaft & (c.y >= y) & (c.y < y + 2) & (np.abs(c.x + 0.5) < 7)] -= 1.8              # its own shade on the foot
    c.tone[foot & ~shaft & (c.x > 5)] -= 1.0
    c.tone[shaft & (np.abs(c.y - y + 3) < 0.6)] -= 1.2; c.tone[shaft & (np.abs(c.y - y + 4) < 0.6)] += 0.6
    if high >= 26 or not broken:
        for v in range(-7, 8):
            for q in range(-5, 6):
                if sign(k, q, v * 0.9): c.dot(q, y - high / 2 + v + (3 if broken else 1), 1.0)
    if broken:
        up = (np.abs(u) < 6) & (c.y >= y - high - 9 + np.round(np.floor((c.x + 6) / 3) * 3 * lean - 6 * lean)) & (c.y < y - high + chip)
        c.lay(up, 5.0 - 0.9 * np.clip(u / 6, 0, 1), LAV, 0)
        c.tone[up & ~shifted(up, 1, 0)] = 6.2; c.tone[up & ~shifted(up, 0, 1)] = 6.4; c.tone[up & ~shifted(up, -1, 0)] = 3.4
        q = up & shifted(up, 2, 2) & shifted(up, -2, -2)                        # sunk in the middle, where its heart came out with the rest
        c.tone[q] = 3.4; c.tone[q & ~shifted(q, 0, 1)] = 2.2; c.tone[q & ~shifted(q, 0, -1)] = 4.4
        c.tone[shaft & (c.y < y - high + chip + 1)] = 2.6
        c.line([(3, y - high + 3), (1, y - high + 8), (3, y - high + 13)], by=-1.8, only=shaft)
        if moss: overgrow(c, up & (u > -1), seed, moss, 10, only=shaft)
        return c.done()[0]
    block(c, -8, 7, y - high + 3, 12, 3, mid=4.0)
    top, face = block(c, -10, 9, y - high, 15, 5, mid=4.8)
    c.tone[shaft & (c.y >= y - high + 3) & (c.y < y - high + 6)] = 1.0           # the cap's shade on the shaft
    inner = top & (np.abs(c.x + 0.5) < 6.6) & (c.y > y - high - 18) & (c.y < y - high - 7)
    c.tone[inner] = 4.0
    c.tone[inner & ((c.y < y - high - 16) | (c.x < -6))] = 2.4
    c.tone[inner & ((c.y > y - high - 9) | (c.x > 4.6))] = 5.6
    if moss: overgrow(c, top, seed, moss, 10)
    return c.done()[0]


def drum(long=24, seed=0, moss=0.0, r=6.4):
    """A length of a fallen shaft, lying across: round, so it is lightest a little under its top, and its broken end is seen at the right as a log's is."""
    c = Canvas(long + 24, 34, (long + 24) // 2, 22)
    yc, x0, x1 = -r + 0.6, -long / 2, long / 2 - 3
    v = (c.y - yc) / r
    curve = 3.2 * np.sqrt(np.clip(1 - v * v, 0, 1))
    body = (np.abs(v) <= 1) & (c.x >= x0 - curve * 0.55 + (specks(c.y + 9, c.y * 0 + seed, seed, 2) - 0.5) * 3) & (c.x <= x1)
    c.lay(body, np.select([v < -0.80, v < -0.42, v < -0.1, v < 0.25, v < 0.6], [4.8, 5.8, 4.7, 3.8, 2.9], 1.8), LAV, 0)
    for q in (-0.28, 0.12, 0.52): c.tone[body & (np.abs(v - q) < 0.09)] -= 0.9
    for x in np.arange(x0 + 11, x1 - 3, 12):
        c.tone[body & (np.abs(c.x - x - curve) < 0.6)] = 1.4; c.tone[body & (np.abs(c.x - x - curve - 1) < 0.6)] += 0.8
    end = ((c.x - x1) / 3.4) ** 2 + v * v <= 1.0
    c.lay(end, 3.5 - 0.8 * np.clip(v, 0, 1), LAV, 0, edge=(1.8, 5.6))
    c.lay(((c.x - x1) / 1.6) ** 2 + (v / 0.42) ** 2 <= 1, 0.8, LAV, 0)
    c.tone[c.on & (c.y >= yc + r - 1.2)] = 0.8
    if moss: overgrow(c, body & (v < -0.05), seed, moss, 5, only=body)
    return c.done()[0]


def cap(seed=0):
    """The cap of the pillar that fell, on its side: its framed top looks at us."""
    c = Canvas(34, 34, 17, 26)
    block(c, -9, 8, 0, 6, 15, mid=4.4)
    f = (np.abs(c.x + 0.5) < 6) & (c.y > -13) & (c.y < -2)
    c.tone[f] = 2.4; c.tone[f & ((c.y < -11) | (c.x < -5))] = 1.0; c.tone[f & (c.y > -3.4)] = 4.6
    return c.done()[0]


def chunk(w=10, deep=7, high=5, turn=0.0, seed=0, moss=0.0):
    """A stone out of the wall, lying as it fell: turned any way (`turn`, a part of a circle), so that two of its sides are seen under its top, the one to the west the lighter."""
    n = w + deep + high + 8
    c = Canvas(n + 8, n + 6, (n + 8) // 2, n - deep // 2)
    a = turn * 2 * np.pi
    at = lambda x, y: (x * np.cos(a) - y * np.sin(a) - 0.01, (x * np.sin(a) + y * np.cos(a)) * 0.92 - deep * 0.35)
    foot = [at(-w / 2, -deep / 2), at(w / 2, -deep / 2), at(w / 2, deep / 2), at(-w / 2, deep / 2)]
    tone = 0.5 * (h(seed, 1) - 0.5)
    for i in range(4):
        (x0, y0), (x1, y1) = foot[i], foot[(i + 1) % 4]
        nx, ny = (y1 - y0), -(x1 - x0)
        q = np.hypot(nx, ny); nx, ny = nx / q, ny / q
        if ny < 0.08: continue
        side = c.solid([(x0, y0), (x1, y1), (x1, y1 - high), (x0, y0 - high)])
        c.lay(side, 2.9 + tone - 1.5 * nx - 0.7 * np.clip((c.y - (y0 + y1) / 2 + high * 0.5) / high, -0.5, 0.8), LAV, 0)
    top = c.solid([(x, y - high) for x, y in foot])
    c.lay(top, 4.7 + tone, LAV, 0, edge=(3.4, 6.2))
    if h(seed, 3) > 0.45: c.line([at(-w * 0.2, -deep / 2 + 1), at(w * 0.05, deep / 2 - 1)], by=-1.4, only=shifted(top, 0, 0))
    chip = np.hypot(c.x - foot[seed % 4][0], c.y + high - foot[seed % 4][1]) < 1.7 + h(seed, 4)
    c.tone[chip & top] = 3.2
    if moss: overgrow(c, top, seed, moss, 4)
    return c.done()[0]


def chips(seed=0, n=5, wide=9):
    """What crumbled off: a few small bits."""
    c = Canvas(wide * 2 + 8, 16, wide + 4, 10)
    for k in range(n):
        x, y = int((h(seed, k, 1) - 0.5) * wide * 2), int((h(seed, k, 2) - 0.5) * 9)
        w = 1 + int(h(seed, k, 3) * 2.6)
        for d in range(w): c.lay((np.abs(c.x - x - d) < 0.5) & (np.abs(c.y - y) < 0.5), 5.6 - 0.8 * (d > 0), LAV, 0); c.lay((np.abs(c.x - x - d) < 0.5) & (np.abs(c.y - y - 1) < 0.5), 2.0, LAV, 0)
    return c.done()[0]


def post(lit=1.0):
    """A lamp on a post of stone, waist high: the keepers' lamp, for whoever came up the way."""
    c = Canvas(30, 48, 15, 40)
    block(c, -5, 5, 0, 8, 3, mid=4.2)
    s_ = (np.abs(c.x + 0.5) < 3) & (c.y >= -14) & (c.y < -4)
    c.lay(s_, np.select([c.x < -1.5, c.x < 1], [5.0, 3.8], 2.4) - 0.8 * (c.y > -6), LAV, 0)
    block(c, -5, 5, -13, 7, 3, mid=4.8)
    cage = c.shape([(-3.6, -29), (3.6, -29), (4.8, -23), (4.0, -17), (-4.0, -17), (-4.8, -23)]); c.lay(cage, 1.4, COPPER, 2, 1.6, edge=(0.4, 3))
    inner = c.shape([(-2.4, -27.4), (2.4, -27.4), (3.4, -23), (2.8, -18.4), (-2.8, -18.4), (-3.4, -23)])
    if lit > 0.15: c.lay(inner, 5.0 * min(1, 0.3 + lit) - 2.4 * np.hypot(c.x / 3.6, (c.y + 22.6) / 4.6), GLOW, 0, shine=True)
    else: c.lay(inner, 1.0, LAV, 0)
    c.lay((np.abs(c.x) < 0.5) & cage & (c.y > -28), 2.0, COPPER, 0)
    c.lay((np.abs(c.y + 29.2) < 0.6) & (np.abs(c.x) < 4.4), 4.4, COPPER, 0); c.lay((np.abs(c.y + 30.2) < 0.6) & (np.abs(c.x) < 2.6), 3.6, COPPER, 0)
    c.lay((np.abs(c.y + 16.8) < 0.6) & (np.abs(c.x) < 4.4), 3, COPPER, 0)
    return c.done()


GLAZE = ramp("#0f2c3a", "#15505c", "#1e7a7c", "#36a596", "#70d0b4", "#bdf2d8", "#f2fff6")
DEEP = 0.82                                                                 # how deep a round thing is drawn, to its breadth, seen from as high up as we are
LIT = np.array((-0.52, -0.46, 0.72))                                        # where the light comes from: the west, the north, and above

#          its outline from foot to lip, (height, half breadth); how far in the mouth is from the lip; where the paint is
POTS = {
    "round": ([(0, 4.4), (1, 5.4), (3.5, 8.4), (6, 9.4), (8.5, 8.4), (10.4, 5.6), (11.2, 4.7), (12.2, 4.8), (13, 5.9)], 1.5, "band"),
    "tall": ([(0, 3.6), (1, 4.4), (5, 6.4), (10.5, 7.8), (14, 7.0), (16.4, 4.4), (17.2, 3.6), (18.2, 3.7), (19, 4.8)], 1.4, "glaze"),
    "wide": ([(0, 5.6), (1, 6.8), (3.5, 9.4), (6, 10.4), (7.4, 10.2), (8.4, 9.8)], 1.7, "rings"),
    "small": ([(0, 3.0), (1, 3.8), (3, 5.8), (4.8, 6.2), (6.6, 4.8), (7.6, 3.4), (8.2, 3.4), (9, 4.4)], 1.3, "glaze"),
}


def pot(kind="round", seed=0, moss=0.0, tones=CLAY, fill=None):
    """
    A pot, turned on a wheel and seen from as high up as everything is: into its mouth, down over its shoulders all about, and of its belly what bulges out toward us.
    It is worked out as the round thing it is, slice on slice from the foot up, each pixel taking the tone of the way its surface faces; the paint lies on the surface
    too, so it goes round with it. `fill` is what lies in it, a ramp.
    """
    outline, inset, paint = POTS[kind]
    c = Canvas(40, 48, 20, 36)
    X, Y = c.x, c.y
    hs, rs = np.array([q[0] for q in outline], float), np.array([q[1] for q in outline], float)
    fine = np.arange(0, hs[-1] + 0.01, 0.25)
    R = PchipInterpolator(hs, rs)(fine)
    slope = np.gradient(R, fine)
    z, nx, ny, nz, turn, on = (np.zeros(X.shape) for _ in range(6))
    for h_, r_, s_ in zip(fine, R, slope):
        y = (Y + h_) / DEEP
        m = X * X + y * y <= r_ * r_
        d = np.maximum(np.hypot(X, y), 1e-6)
        q = np.sqrt(1 + s_ * s_)
        for arr, v in ((z, h_), (nx, X / d / q), (ny, y / d / q), (nz, -s_ / q), (turn, np.arctan2(y, X)), (on, 1.0)): arr[m] = (v[m] if isinstance(v, np.ndarray) else v)
    on = on > 0
    light = nx * LIT[0] + ny * LIT[1] + nz * LIT[2]
    t = 3.0 + 3.1 * light - 0.9 * np.clip(1 - z / (hs[-1] * 0.45), 0, 1)
    c.lay(on, tidy(np.clip(t, 0.6, 6), on, 3), tones, 0)
    k = z / hs[-1]
    a = turn / (2 * np.pi) + seed * 0.13
    if paint == "band":                                                       # two lines round the belly and a row of dots between them
        for q in (0.34, 0.60): c.tone[on & (np.abs(k - q) < 0.030)] -= 1.5
        c.tone[on & (np.abs(k - 0.47) < 0.055) & (np.abs((a * 14) % 1 - 0.5) < 0.2)] += 1.3
    elif paint == "rings":
        for q in (0.42, 0.62): c.tone[on & (np.abs(k - q) < 0.045)] -= 1.3
    else:                                                                    # glazed from the lip down, as far as it ran
        run = 0.50 + 0.10 * np.sin(a * 2 * np.pi * 5 + seed) + 0.05 * np.sin(a * 2 * np.pi * 9)
        g = on & (k > run)
        c.ramp[g] = c.of(GLAZE); c.tone[g] = np.clip(c.tone[g] - 0.4, 0, 6)
        c.tone[on & ~g & (k > run - 0.07)] -= 1.1                              # its edge stands off the clay a little
    top, r_in = hs[-1], rs[-1] - inset
    y = (Y + top) / DEEP
    lip = on & (X * X + y * y <= rs[-1] ** 2) & (z >= top - 0.3)
    hole = X * X + y * y <= r_in * r_in
    c.tone[lip & ~hole] = np.where((X * LIT[0] + y * LIT[1]) > 0, 5.4, 4.2)[lip & ~hole]
    c.tone[lip & ~hole & (y > r_in * 0.55)] = 5.0                              # the near lip, its edge toward us
    c.lay(hole, 0.0, tones, 0)
    for d in (4, 3, 2, 1):                                                   # the far wall of it inside, going down into the dark
        below = X * X + ((Y + top - d) / DEEP) ** 2 <= r_in * r_in
        c.tone[hole & ~below] = {1: 2.3, 2: 1.8, 3: 1.2, 4: 0.7}[d]
    c.tone[hole & (X > r_in * 0.3)] += 0.5
    if fill is not None:
        f = X * X + ((Y + top - 2.2) / DEEP) ** 2 <= (r_in - 0.4) ** 2
        c.lay(f & hole, 3.0 + (specks(X + 9, Y + 9, seed + 3) > 0.5) * 1.1 - 0.9 * (y < -r_in * 0.3), fill, 0)
    foot = on & ~shifted(on, 0, -1) & (np.abs(X) < rs[0] + 1.5); c.tone[foot] = 0.5
    if moss: overgrow(c, on & ~hole & (z > hs[-1] * 0.55) & (X < rs.max() * 0.3), seed, moss, 6)
    return c.done()[0]


def pot_broken(kind="round", seed=0):
    """What is left of one that was struck: the lower part of it standing, its broken edge in teeth, dark inside, and its shards round about."""
    outline, _, paint = POTS[kind]
    c = Canvas(48, 44, 24, 30)
    X, Y = c.x, c.y
    hs, rs = np.array([q[0] for q in outline], float), np.array([q[1] for q in outline], float)
    fine = np.arange(0, hs[-1] * 0.44, 0.25)
    R = PchipInterpolator(hs, rs)(fine); slope = np.gradient(R, fine)
    z, light, on = np.zeros(X.shape), np.zeros(X.shape), np.zeros(X.shape, bool)
    cut = lambda a: fine[-1] * (0.62 + 0.38 * np.abs(((a / (2 * np.pi) * 5 + h(seed, 1)) % 1) * 2 - 1) * (0.6 + 0.4 * np.sin(a * 2 + seed)))
    for h_, r_, s_ in zip(fine, R, slope):
        y = (Y + h_) / DEEP
        a = np.arctan2(y, X)
        m = (X * X + y * y <= r_ * r_) & (h_ <= cut(a))
        d, q = np.maximum(np.hypot(X, y), 1e-6), np.sqrt(1 + s_ * s_)
        z[m] = h_; on |= m
        light[m] = ((X / d * LIT[0] + y / d * LIT[1] - s_ * LIT[2]) / q)[m]
        inner = (X * X + y * y <= (r_ - 1.3) ** 2)                               # and inside it, the far wall seen going down
        light[m & inner] = -1.0 + 0.9 * h_ / fine[-1] * ((X / d * 0.6 + y / d * -0.6)[m & inner] > -0.3)
    c.lay(on, np.clip(3.0 + 3.1 * light - 0.9 * np.clip(1 - z / 3, 0, 1), 0.3, 6), CLAY, 0)
    rimmed = on & ((~shifted(on, 0, 1)) | (~shifted(on, 1, 0) & (Y < -2)) | (~shifted(on, -1, 0) & (Y < -2))); c.tone[rimmed] = 5.2
    c.tone[on & ~shifted(on, 0, -1)] = 0.6
    wide = R[-1]
    for q in range(6):
        an = (q / 6 + h(seed, q, 2) * 0.13) * 2 * np.pi
        x, y = np.cos(an) * (wide + 4.5 + 3 * h(seed, q, 3)), np.sin(an) * (wide * 0.7 + 3.6 + 2 * h(seed, q, 4)) - 1
        t, w = h(seed, q, 5) * 6.28, 2.4 + 1.5 * h(seed, q, 6)
        shard = c.solid([(x + np.cos(t + v) * w * (0.8 + 0.5 * h(seed, q, 7 + j)), y + np.sin(t + v) * w * 0.8) for j, v in enumerate((0, 1.9, 4.1))]) & ~on
        c.lay(shard, 3.6, GLAZE if paint == "glaze" and q % 2 else CLAY, 1, 1.6, edge=(1.2, 5.2))
    return c.done()[0]


def jar(seed=0, broken=False, moss=0.0):
    """The temple's pots by number: a round one, a tall one, or what is left of one."""
    if broken: return pot_broken("round", seed)
    return pot(tuple(POTS)[(seed - 1) % 4], seed, moss)


def rooted(s, seed=0, tones=GRASS, high=4):
    """The same thing set into the turf: blades of the meadow before its foot, as before the foot of every rock of the game."""
    rows = np.nonzero(s.on.any(1))[0]
    low = rows[-1]
    out = Sheet(s.on.shape[1] + 4, s.on.shape[0] + 4, s.ox + 2, s.oy)
    H, W = s.on.shape
    out.rgb[:H, 2:2 + W], out.on[:H, 2:2 + W] = s.rgb, s.on
    feet = H - 1 - np.argmax(s.on[::-1], axis=0)
    cols = [x for x in range(W) if s.on[:, x].any() and feet[x] > low - 7]
    for x in cols:
        n = 1 + int(h(x, seed, 91) * high) if (x + seed) % 3 else 1
        for d in range(n + 1):
            y = feet[x] + 1 - d
            t = (5.0 if h(x, seed, 92) > 0.6 else 3.6) - (n - d) * 0.0 - (1.6 if d == 0 else 0)
            if 0 <= y < H + 4: out.rgb[y, x + 2], out.on[y, x + 2] = tones[int(np.clip(round(t), 0, 6))], True
    for x in (cols[0] - 1, cols[-1] + 1):                                     # and at its two ends
        y = feet[min(max(x, cols[0]), cols[-1])]
        for d in (0, 1): out.rgb[y + 1 - d, x + 2], out.on[y + 1 - d, x + 2] = tones[4 - d], True
    return out


# ------------------------------------------------------------------------------------------------------------ walls that came down

def heights(tx, ty, aim, across=True):
    """
    How high each pixel of a wall's own tile still stands: a stone of a course is there if the wall stood so high at its middle (`aim`, of the place along the wall),
    and only on one that is there. So a break follows the stones' own joints and never cuts one.
    """
    out = np.zeros((16, 16), np.int16)
    if across:
        lay = {}
        for (x, y, w, high, _, seed) in lh.face_blocks(tx * 16, tx * 16 + 16, 0, lh.ASHLAR, None, 11):
            low = 16 - (y + high)                                              # from the ground up
            there = aim(x + w / 2) + (h(x, y, 77) - 0.5) * 3 >= low + high * 0.6
            for X in range(max(0, x - tx * 16), min(16, x + w - tx * 16)): lay[X, low] = (low + high, there)
        for X in range(16):
            z = 0
            for low in (0, 5, 11):
                top, there = lay.get((X, low), (0, False))
                if not there: break
                z = top
            out[:, X] = z
    else:
        for Y in range(16):
            stone = (ty * 16 + Y) // 9
            for X in range(16):
                a = aim(stone * 9 + 4.5) + (h(stone, X // 8, 78) - 0.5) * 4
                out[Y, X] = 16 if a >= 14 else 11 if a >= 8.4 else 5 if a >= 3 else 0
    return out


def fallen(height, tx, ty, strip, whole_picture, across=True):
    """
    A tile of wall that has come down in part. `height` is over the stage (its own ground, pixel by pixel), `whole_picture` the tile as it was. Where it stands at
    full height it is as it was; lower down its top is its rough heart, lit along its upper left, and each step of it shades the one below.
    """
    s = Sheet(48, 64, 16, 24)
    s.top = np.zeros(s.on.shape, bool)
    H = lambda x, y: int(height[y, x]) if 0 <= y < height.shape[0] and 0 <= x < height.shape[1] else 0
    for y in range(16):
        for x in range(16):
            X, Y = tx * 16 + x, ty * 16 + y
            z = H(X, Y)
            if z == 0: continue
            south, north, west, east = H(X, Y + 1), H(X, Y - 1), H(X - 1, Y), H(X + 1, Y)
            row = y - z
            was = whole_picture.get(x, row)
            if z == 16 and was is not None: col = was
            else:
                long, off = {5: (9, 3), 11: (11, 7)}.get(z, (10, 0))                # the stones of the course that is left, one deep
                u, v = (X + off) % long, y % 8
                if not across: u, v = (Y + off) % 9, x % 8
                t = 4.4 + (h((X + off) // long if across else (Y + off) // 9, z, 79) - 0.5) * 1.2
                if u == 0 or v == 0: t = 5.6
                if u == (long if across else 9) - 1 or v == 7: t = 2.4
                if west < z and west >= 0 or north < z: t = 6.2
                if east < z: t = 2.8
                if south < z: t = 5.0
                if north > z: t = 1.4
                for d in range(1, 7):                                                # what stands higher to the west of it shades it
                    if H(X - d, Y) - z > d * 1.4: t -= 1.8; break
                if t < 5 and float(specks(np.array(X), np.array(Y), 42)) > 0.93: t -= 1.0
                col = np.array(LAV[int(np.clip(round(t), 0, 7))])
            s.put(x, row, col); s.top[row + s.oy, x + s.ox] = True
            for q in range(max(south, 0), z):                                       # its front, where what is south of it is lower
                r = y - q
                face = strip[15 - q, X % 64].copy()
                if q == z - 1 and z < 16: face = np.array(LAV[2])
                s.put(x, r, face)
    return s


# ------------------------------------------------------------------------------------------------------------ for the game alone

def sherds(seed=0, glazed=False):
    """What a pot leaves on the floor when it breaks: two pieces of its side with straight broken edges, and a few bits, flat, inside one tile."""
    c = Canvas(18, 18, 9, 15)
    X, Y = c.x, c.y
    kinds = (((-5, -2), (-4, 2), (1, 3), (5, 0), (2, -3)), ((-4, -3), (-5, 1), (-1, 3), (4, 2), (3, -2)))
    west = seed % 2 == 0
    for k, (x0, y0, size) in enumerate(((-3, -9, 1.0), (3, -4, 0.72)) if west else ((2, -10, 1.0), (-4, -5, 0.72))):
        flip = -1 if (seed // 2 + k) % 2 else 1
        piece = c.solid([(x0 + flip * u * size, y0 + v * size) for u, v in kinds[(seed + k) % 2]])
        band = piece & (np.abs((Y - y0) - 0.35 * flip * (X - x0) + 0.4) < 1.1 * size)                    # a stripe of the pot's glaze, broken off with it
        c.lay(piece, 3.6, GLAZE if glazed else CLAY, 1, 1.6, edge=(1.2, 5.4))
        inner = piece & ~shifted(piece, 1, 1) & ~shifted(piece, 0, 1); c.tone[inner] = 5.2
        c.lay(band & shifted(piece, 1, 0) & shifted(piece, -1, 0), 4.4, CLAY if glazed else GLAZE, 0)
    for q in range(4):
        an = (q / 4 + 0.12 + h(seed, q, 2) * 0.12) * 2 * np.pi
        x, y = int(round(np.cos(an) * 6.2)), int(round(-7 + np.sin(an) * 5.4))
        for dx, dy, t in ((0, 0, 4.6), (1, 0, 3.4), (0, 1, 1.4), (1, 1, 1.2)) if h(seed, q, 7) > 0.4 else ((0, 0, 4.2), (0, 1, 1.2)):
            if not c.on[c.oy + y + dy, c.ox + x + dx]: c.dot(x + dx, y + dy, t, GLAZE if glazed and q % 2 else CLAY)
    c.ramp[(np.abs(X + 0.5) > 8) | (Y > 0) | (Y < -15)] = -1
    return c.done()[0]


def coffer(opened=False):
    """The chest of the temple, on one tile: a coffer of its stone with a sign on its lid; or with the lid pushed back and dark inside."""
    c = Canvas(30, 40, 15, 32)
    if not opened:
        block(c, -8, 8, 0, 11, 7, mid=3.8)
        top, lip = block(c, -9, 9, -7, 13, 4, mid=4.8)
        f = top & (np.abs(c.x + 0.5) < 6.6) & (c.y > -22.5) & (c.y < -12.5)
        c.tone[f] = 3.8; c.tone[f & ((c.y < -21) | (c.x < -6))] = 2.4; c.tone[f & ((c.y > -14) | (c.x > 4.8))] = 5.8
        for v in range(-4, 5):
            for u in range(-4, 5):
                if sign(1, u, v): c.dot(u - 1, -18 + v, 3.4, GLOW, True)
        c.lay((np.abs(c.x + 0.5) < 2) & (c.y >= -8) & (c.y < -3), 4.4 - (c.x > 0) * 1.4, COPPER, 1, 1.4, edge=(1, 5.4))
        return c.done()
    block(c, -9, 9, -9, 5, 9, mid=4.4)                                        # the lid, pushed back and leaning
    top, _ = block(c, -8, 8, 0, 11, 7, mid=4.4)
    hole = top & (np.abs(c.x + 0.5) < 6.4) & (c.y > -16.6) & (c.y < -8.4)
    c.lay(hole, 0.6, LAV, 0); c.tone[hole & (c.y < -15)] = 1.6
    return c.done()


def thicket(seed=0, grown=1.0):
    """Moss heaped up in a way until nobody can pass: a mound a tile across, as high as a man's waist, lit on its upper left. `grown` less than one as it draws back."""
    c = Canvas(34, 44, 17, 36)
    X, Y = c.x, c.y
    wide, high = 9.6 * (0.55 + 0.45 * grown), 17.0 * grown
    n = field(X + 90 + seed * 31, Y + 40, 5.0, seed + 3)
    r = np.hypot(X / wide, (Y + high * 0.5 + 3.5) / (high * 0.5 + 7.6 * (0.5 + 0.5 * grown))) + (n - 0.5) * 0.30
    m = (r < 1) & (Y <= 0)
    U, V = X + 300 + seed * 53, Y + 300 + seed * 17
    on, tone = cushions(np.where(m, 0.74, 0), U, V, seed + 5, cell=5.6)
    on |= m & (r < 0.86)
    up = np.clip((-Y) / max(4, high + 8), 0, 1)
    tone = np.where(tone > 0, tone, 2.0) + 1.5 * (up - 0.45) - 0.9 * np.clip(X / wide, 0, 1)
    c.lay(on & (Y <= 1), np.clip(tone, 0.4, 6), MOSS, 0)
    c.tone[c.on & ~shifted(c.on, 0, -1)] = 0.4
    if grown > 0.8:                                                          # a few small white flowers high on it, so that it is seen to live
        for q in range(2 + seed % 2):
            x, y = int((h(seed, q, 81) - 0.5) * 11), int(-high * (0.5 + 0.45 * h(seed, q, 82)) - 3)
            if c.on[int(y + c.oy), int(x + c.ox)]:
                for dx, dy, t in ((0, 0, 5), (1, 0, 7), (-1, 0, 7), (0, -1, 7), (0, 1, 6)): c.dot(x + dx, y + dy, t, LAV)
    return c.done()[0]


def pot_of_torches(seed=1):
    """A round pot with torches put away in it, heads up, none of them lit: what is in it is seen before it is broken."""
    body = pot("round", seed)
    c = Canvas(40, 56, 20, 44)
    rim = -13 - 1                                                            # its mouth's middle, over its foot
    WOOD, METAL, FLAX = ramp("#2e1a26", "#54302a", "#80492c", "#aa6a34", "#cf9548", "#ecc474"), ramp("#1c1a2a", "#33324a", "#55587a", "#8288a8", "#b4bcd2"), ramp("#4a2c30", "#7a5146", "#ab8060", "#d6b184", "#f3dcae")
    heads = ((-3, -1, 5), (3, -1, 6), (0, 1, 3))                             # each stick: how far across and down in the mouth it stands, how high its head is over it
    sticks = np.zeros(c.on.shape, bool)
    for (x, y, up) in heads:
        lean = 0.16 * np.sign(x)
        for k in range(up + 1):
            X = int(round(x + lean * k)); Y = rim + y - k
            for dx, t in ((0, 3.6), (1, 1.6)): c.dot(X + dx, Y, t, WOOD)
            sticks[c.oy + Y, c.ox + X] = sticks[c.oy + Y, c.ox + X + 1] = True
        X, Y = int(round(x + lean * up)), rim + y - up
        for dy, row in enumerate(((None, 3.8, 3.0, 2.2, None), (4.0, 3.4, 2.6, 2.0, 1.0), (4.0, 1.6, 2.8, 1.2, 1.2), (3.4, 3.8, 3.0, 2.2, 1.0), (None, 2.0, 1.6, 1.0, None))):    # its head: flax bound round, in an iron cup
            for dx, t in enumerate(row):
                if t is None: continue
                c.dot(X - 2 + dx, Y - 4 + dy, t, METAL if dy >= 3 else FLAX); sticks[c.oy + Y - 4 + dy, c.ox + X - 2 + dx] = True
    top = c.done()[0]
    out = Sheet(40, 56, 20, 44)
    dy = out.oy - body.oy
    ys, xs = np.nonzero(body.on); ok = ys + dy >= 0
    out.rgb[ys[ok] + dy, xs[ok]] = body.rgb[ys[ok], xs[ok]]; out.on[ys[ok] + dy, xs[ok]] = True
    near = np.zeros(out.on.shape, bool)                                       # the near lip of the pot stands before the sticks
    yy, xx = np.mgrid[0:56, 0:40]; u, v = xx - 20, (yy - 44 + 13) / DEEP
    near = (np.hypot(u, v) > 5.9 - 1.5 - 0.2) & (v > 0)
    m = top.on & ~near
    out.rgb[m] = top.rgb[m]; out.on |= m
    return out
