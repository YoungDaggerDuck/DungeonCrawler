# The keepers' murals and their wayfinder, for the ruins (23 December 2026, milestone 20). The people who bound the waking stone had four signs: a leaf, a sun, a hand and a root that
# drinks. Each had a room, and in it a mural of glazed tesserae in a frame of their stone, five tiles across and standing on the floor against the wall behind it, so that it shows its
# top like all that stands (docs/art/view.md). A tessera is three pixels, each a tone of its own, some gone and the grey bed under them seen. The motifs are our own.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import Canvas, field, shifted, specks  # noqa: E402
from glade import COPPER, GLOW, LAV, block, sign  # noqa: E402
from kit import h, ramp  # noqa: E402

JADE = ramp("#0e2f2e", "#15524a", "#1f7a5c", "#3fa568", "#7fcf6e", "#c9ee8c", "#f2ffd0")
CORAL = ramp("#3a1226", "#6e1f33", "#a8353a", "#d9573f", "#f0855a", "#fcb98a", "#ffe6c8")
GOLD = ramp("#3b2016", "#6e4220", "#a86c28", "#d99a34", "#f4c652", "#ffe791", "#fffbd8")
NIGHT = ramp("#0b1030", "#141f52", "#1f3478", "#2f55a4", "#4f86cc", "#93c4ea", "#e6f6ff")
SKY = ramp("#123048", "#1a4d66", "#247387", "#3a9da3", "#6fcab8", "#b5ebd2", "#f0fff2")
PALE = ramp("#5a4a5c", "#83707c", "#ab979a", "#cfbdb2", "#eadccb", "#f8f0e0", "#fffdf4")

W, HIGH, DEEP = 40, 44, 8                                                          # half its breadth, how high it stands, how deep its top is drawn


def frame(c, seed=0):
    """The stone it is set in: a foot, a frame with a lip all round, a cap. Gives the panel inside."""
    block(c, -W, W, 0, DEEP + 2, 4, mid=3.8, joint=4)
    top, face = block(c, -W + 2, W - 2, -4, DEEP, HIGH - 4, mid=4.9)
    cap, _ = block(c, -W, W, -HIGH + 2, DEEP, 5, mid=4.0, joint=5)
    run = cap & (np.abs(c.y - (-HIGH + 2 - 5 - DEEP / 2 + 0.5)) < 1.6) & (np.abs(c.x) < W - 3)                  # a groove along it, with a row of squares left standing
    c.tone[run] = 2.6; c.tone[run & (c.x.astype(int) % 8 < 3)] = 5.2
    c.tone[face & (c.y > -HIGH + 1) & (c.y < -HIGH + 5)] = 1.0
    panel = (np.abs(c.x + 0.5) < W - 7) & (c.y >= -HIGH + 7) & (c.y < -8)
    lip = (np.abs(c.x + 0.5) < W - 5) & (c.y >= -HIGH + 5) & (c.y < -6) & ~panel
    c.tone[lip] = 5.4; c.tone[lip & ((c.y < -HIGH + 6) | (c.x < -W + 6))] = 2.0; c.tone[lip & (c.y >= -8)] = 6.4
    for k in range(-4, 5):                                                          # small signs along its cap
        x = k * 8
        if abs(k) == 4: continue
        c.dot(x, -HIGH + 4, 1.0); c.dot(x - 1, -HIGH + 4, 1.0)
    return panel


def tesserae(c, panel, paint, seed=0, gone=0.10, shine=0.0):
    """Lays the panel a tessera at a time: `paint(x, y)` says a ramp and a tone for the middle of each. Those that are gone leave their bed, a step lower."""
    x0, y0 = -W + 7, -HIGH + 7
    ii, jj = np.floor((c.x - x0) / 3).astype(int), np.floor((c.y - y0) / 3).astype(int)
    lost = np.zeros((c.H, c.W), bool)
    for j in range(0, 12):
        for i in range(0, 23):
            q = panel & (ii == i) & (jj == j)
            if not q.any(): continue
            x, y = x0 + i * 3 + 1, y0 + j * 3 + 1
            n = float(field(np.array(x + 90.0 + seed * 31), np.array(y + 60.0), 11, seed + 5))
            if n + (h(i, j, seed + 6) - 0.5) * 0.30 > 1.0 - gone * 1.9 or h(i, j, seed + 7) < gone * 0.10:
                c.ramp[q] = c.of(LAV); c.tone[q] = 1.6 + (h(i, j, 8) - 0.5); lost |= q; continue
            tones, t = paint(x, y)
            t += (h(i, j, seed + 9) - 0.5) * 0.9
            c.ramp[q], c.tone[q], c.shine[q] = c.of(tones), t, False
            c.tone[q & ((c.x - x0) % 3 == 0) & ((c.y - y0) % 3 == 0)] += 0.8
            c.tone[q & ((c.y - y0) % 3 == 2)] -= 0.7
    edge = lost & ~shifted(lost, 0, 1); c.tone[edge] = 0.6
    c.tone[panel & (c.y < -HIGH + 8)] -= 0.9; c.tone[panel & (c.x < -W + 8)] -= 0.7
    return lost


def inlay(c, mask, tones, tone, lost, shine=False):
    """A piece of one stone or metal let into the tesserae, whole across their joints: lit along its top, shaded under it."""
    m = mask & ~lost
    under = shifted(m, 0, 1) & ~m & c.on; c.tone[under] -= 1.0
    c.ramp[m] = c.of(tones); c.tone[m] = np.broadcast_to(tone, m.shape)[m]; c.shine[m] = shine
    c.tone[m & ~shifted(m, 0, 1)] += 1.0; c.tone[m & ~shifted(m, 0, -1)] -= 0.8


def leaf(seed=1, gone=0.10, lit=0.0):
    """The leaf: a tree that is one leaf, ribbed in gold, over hills, with a smaller one either side."""
    c = Canvas(96, 80, 48, 66)
    p = frame(c, seed)
    hill = lambda x: -12 - 3.4 * np.cos(x * 0.16) - 0.004 * x * x
    lost = tesserae(c, p, lambda x, y: (JADE, 1.2 + 0.05 * (y + 38)) if y > hill(x) else (SKY, 1.6 + (y + 34) * 0.08 + 1.2 * np.exp(-(x * x) / 260)), seed, gone)
    for (cx, k) in ((-22, 0.62), (22, 0.62), (0, 1.0)):
        foot, top = -9.5, -9.5 - 26.0 * k
        u, v = (c.x - cx) / (12.5 * k), (c.y - (foot + top) / 2 + 1.0 * k) / (12.6 * k)
        body = (np.abs(u) ** 1.35 + np.abs(v) ** 1.9 < 1) & p
        inlay(c, body, JADE, 3.2 + (c.x < cx) * 1.0 - 0.5 * np.clip(v, 0, 1), lost)
        ribs = body & ((np.abs(c.x - cx) < 0.6) | ((np.round(np.abs(c.x - cx) * 0.8 + c.y) % 5 == 0) & (np.abs(c.x - cx) > 1)))
        c.ramp[ribs & ~lost] = c.of(GOLD); c.tone[ribs & ~lost] = 4.0; c.shine[ribs & ~lost] = lit > 0.5
        stem = (np.abs(c.x - cx) < 0.9 * k + 0.2) & (c.y > foot - 3) & (c.y < foot + 1) & p
        inlay(c, stem, GOLD, 3.0, lost)
    return c.done()


def sun(seed=2, gone=0.12, lit=0.0):
    """The sun: half of it risen, rays in two reds going out to the frame, and a bird's row of small lozenges under it."""
    c = Canvas(96, 80, 48, 66)
    p = frame(c, seed)
    def paint(x, y):
        a = np.arctan2(-(y + 11), x)
        r = np.hypot(x, (y + 11))
        if y > -12: return (NIGHT, 1.7)
        ray = int(np.floor(a / (np.pi / 13))) % 2
        return (CORAL, 2.0 + 1.3 * ray + 1.2 * np.exp(-r / 16)) if ray == 0 or r < 14 else (GOLD, 2.0 + 1.6 * np.exp(-r / 20))
    lost = tesserae(c, p, paint, seed, gone)
    r = np.hypot(c.x + 0.5, c.y + 12)
    half = p & (c.y < -11)
    inlay(c, half & (r < 17), GOLD, 3.6, lost); inlay(c, half & (r < 14), CORAL, 3.2, lost); inlay(c, half & (r < 11), GOLD, 4.4, lost, lit > 0.5)
    for s in (-1, 1): inlay(c, half & (np.abs(c.x + 0.5 - s * 3.4) < 1.1) & (np.abs(c.y + 15.5) < 0.9), CORAL, 1.4, lost)              # it looks out, sleepy
    for k in range(-5, 6): inlay(c, p & (np.abs(c.x + 0.5 - k * 6) + np.abs(c.y + 10) < 2.4) & (c.y > -12), GOLD if k % 2 else SKY, 4.0, lost)
    return c.done()


def root(seed=3, gone=0.08, lit=0.0):
    """The root that drinks: a moon over dark water, and under the water a root that forks and forks again, silver, down to three drops."""
    c = Canvas(96, 80, 48, 66)
    p = frame(c, seed)
    line = -HIGH + 20
    lost = tesserae(c, p, lambda x, y: (NIGHT, 0.9 + 1.6 * np.exp(-((x + 15) ** 2 + (y - line + 8) ** 2) / 200)) if y < line else (SKY if (int(np.floor((x + 200) / 6)) + int(np.floor((y + 1.6 * np.sin(x * 0.35)) / 3))) % 3 == 0 else NIGHT, 2.6 - (y - line) * 0.07), seed, gone)
    moon = p & (np.hypot(c.x + 15.5, c.y - line + 8.5) < 4.7); inlay(c, moon, PALE, 4.8 - (c.x > 1) * 0.9, lost, lit > 0.5)
    for (x, y) in ((-29, -33), (-25, -27), (-3, -34), (5, -29), (12, -34), (19, -29), (27, -33), (-6, -26), (24, -26), (30, -28)):
        c.dot(x, y, 5.6, NIGHT, True)
    wave = p & (np.abs(c.y - line - np.round(np.sin(c.x * 0.45) * 0.9)) < 0.8); inlay(c, wave, SKY, 5.0, lost)
    def limb(x, y, dx, long, w):
        for t in np.linspace(0, 1, 40): 
            q = p & (np.abs(c.x - (x + dx * t)) < w) & (np.abs(c.y - (y + long * t)) < 0.8); m[q] = True
        return x + dx, y + long
    m = np.zeros_like(p)
    x, y = limb(0, line + 1, 0, 4, 1.4)
    for s in (-1, 1):
        a, b = limb(x, y, s * 9, 4, 1.0); a2, b2 = limb(a, b, s * 8, 3, 0.8); limb(a, b, -s * 2, 5, 0.8); limb(a2, b2, s * 5, 2, 0.6); limb(a2, b2, -s * 1, 3, 0.6)
    limb(x, y, 0, 9, 1.0)
    inlay(c, m, PALE, 4.4, lost)
    return c.done()


def hand(seed=4, gone=0.10, lit=0.0):
    """The hand: open, with an eye of light in its palm, between two others that are only outlines."""
    c = Canvas(96, 80, 48, 66)
    p = frame(c, seed)
    lost = tesserae(c, p, lambda x, y: (NIGHT, 1.4 + 1.5 * np.exp(-(x * x + (y + 20) ** 2) / 300)) if (abs(x) // 3 + (y // 3)) % 2 else (SKY, 1.6 + 0.9 * np.exp(-(x * x + (y + 20) ** 2) / 300)), seed, gone)
    def palm(cx, k):
        m = ((c.x - cx) / (6.4 * k)) ** 2 + ((c.y + 14) / (5.6 * k)) ** 2 < 1
        for (a, long) in ((-0.62, 13), (-0.22, 17), (0.16, 17.4), (0.54, 14.6)): 
            u, v = c.x - cx, c.y + 15
            t = np.clip((u * np.sin(a) - v * np.cos(a)) / (long * k), 0, 1); m |= np.hypot(u - np.sin(a) * t * long * k, v + np.cos(a) * t * long * k) < 1.7 * k
        u, v = c.x - cx, c.y + 13
        t = np.clip((u * 0.86 - v * 0.5) / (9 * k), 0, 1); m |= np.hypot(u - 0.86 * t * 9 * k, v + 0.5 * t * 9 * k) < 1.7 * k
        return m & p
    big = palm(0, 1.0); inlay(c, big, GOLD, 3.7 - (c.x > 2) * 0.7, lost)
    for cx in (-22, 22):
        q = palm(cx, 0.7); inlay(c, q & ~(shifted(q, 1, 0) & shifted(q, -1, 0) & shifted(q, 0, 1) & shifted(q, 0, -1)), GOLD, 2.8, lost)
    eye = p & (np.hypot((c.x) / 1.4, c.y + 13.5) < 2.4); inlay(c, eye, GLOW, 4.0 if lit > 0.3 else 1.6, lost, lit > 0.3)
    return c.done()


KINDS = dict(leaf=leaf, sun=sun, root=root, hand=hand)


# ------------------------------------------------------------------------------------------------------------ the wayfinder in the floor

STARS = [(-31, -22, 2, "leaf"), (-20, -34, 1, "leaf"), (-6, -26, 1, "leaf"), (-14, -13, 1, "leaf"), (-33, -5, 1, "leaf"),
         (22, -30, 2, "sun"), (36, -17, 1, "sun"), (29, -2, 1, "sun"), (13, -17, 1, "sun"), (8, -40, 1, "sun"),
         (-36, 12, 2, "root"), (-22, 26, 1, "root"), (-8, 37, 1, "root"), (9, 27, 1, "root"), (25, 32, 2, "root"), (37, 17, 1, "root")]
LINKS = [(0, 1), (1, 2), (2, 3), (3, 4), (4, 0), (9, 5), (5, 6), (6, 7), (7, 8), (8, 5), (10, 11), (11, 12), (12, 13), (13, 14), (14, 15)]
STAR_TONES = {"leaf": JADE, "sun": GOLD, "root": SKY}


def wayfinder(xx, yy, cx, cy, R=70.0, turn=-0.9, awake=None, aim=None, t=0.0, power=0.0):
    """
    A round in the floor, nine tiles across: the world as the keepers knew it, in blue glaze. Every star in it is a place, where it truly lies from here: green for groves and glades, gold for
    temples and what is hidden, pale blue for the water's wonders. A room that is awake wakes its own stars (`awake`, from 0 to 1 each). Whoever steps on a star (`aim`) turns the needle to
    it. Gives the picture, where it is, and how strongly it shines.
    """
    awake = awake or {}
    X, Y = xx - cx, yy - cy
    r, a = np.hypot(X, Y), np.arctan2(Y, X)
    out, on, glow = np.zeros((*xx.shape, 3), np.float32), r < R, np.zeros(xx.shape, np.float32)
    def put(m, tones, t_, shines=0.0):
        out[m] = np.asarray(tones, np.float32)[np.clip(np.round(np.broadcast_to(t_, m.shape)[m]), 0, len(tones) - 1).astype(int)]
        glow[m] = shines
    up = -(X + Y)
    put(on, LAV, 4.2 - (specks(xx, yy, 13) > 0.97) * 1.0)
    put((r >= R - 1), LAV, 1.0); put((r >= R - 2.4) & (r < R - 1), LAV, np.where(up > 0, 6.4, 5.0))
    # its band, a tessera to every five pixels of its round, a quarter to each room and one to the door
    band = (r >= R - 15) & (r < R - 6)
    n = 80; k = np.floor((a + np.pi) / (2 * np.pi) * n).astype(int) % n; ring = np.floor((r - (R - 15)) / 3).astype(int)
    q = ((a + np.pi * 0.25) % (2 * np.pi)) // (np.pi / 2)
    tone = 2.5 + (specks(k, ring, 21) - 0.5) * 1.6 + ((k + ring) % 2) * 0.7
    for i, (tones, who) in enumerate(((GOLD, "sun"), (LAV, None), (JADE, "leaf"), (NIGHT, "root"))):
        w = awake.get(who, 0) if who else 0
        put(band & (q == i), tones, tone + 1.1 * w, 0.0); glow[band & (q == i)] = 0.42 * w
    f = (a + np.pi) / (2 * np.pi) * n
    seam = band & (((f % 1) < 1 / (np.maximum(r, 1) * 2 * np.pi / n)) | ((((r - (R - 15)) % 3) < 1) & (r > R - 14)))
    put(seam, LAV, 1.4); put(band & (specks(k, ring, 22) > 0.91), LAV, 2.2)
    for e in (R - 16, R - 6): put((r >= e) & (r < e + 1.2), GOLD, np.where(up > 0, 4.6, 3.0))
    put((r >= R - 17) & (r < R - 16), LAV, 0.8)
    # the ground of it: dark glaze, with a lighter drift across it as the sky has
    sky = r < R - 17
    cell = np.floor(xx / 4).astype(int), np.floor(yy / 4).astype(int)
    drift = np.exp(-((X * 0.55 + Y * 0.84 + 9 * np.sin(X / 21)) / 15) ** 2)
    base = 1.2 + (specks(cell[0], cell[1], 31) - 0.5) * 0.9 + 1.5 * drift
    put(sky, NIGHT, base); put(sky & ((xx % 4 == 3) | (yy % 4 == 3)), NIGHT, base - 0.8)
    for (i, j) in LINKS:
        (x0, y0, _, kind), (x1, y1, _, _) = STARS[i], STARS[j]
        w = awake.get(kind, 0)
        L = np.hypot(x1 - x0, y1 - y0)
        s_ = ((X - x0) * (x1 - x0) + (Y - y0) * (y1 - y0)) / (L * L)
        d = np.abs((X - x0) * (y1 - y0) - (Y - y0) * (x1 - x0)) / L
        put(sky & (s_ > 0) & (s_ < 1) & (d < 0.55) & ((np.floor(s_ * L).astype(int) % 4) < 2), STAR_TONES[kind], 1.8 + 2.0 * w, 0.6 * w)
    for i, (x, y, size, kind) in enumerate(STARS):
        w = awake.get(kind, 0)
        tw = 0.86 + 0.14 * np.sin(t * 2.2 + i * 1.7)
        T = STAR_TONES[kind]
        d = np.abs(X - x) + np.abs(Y - y)
        put(sky & (d < 1.4 + size * 1.25), T, 2.0 + 2.2 * w, 0.95 * w * tw)
        put(sky & (np.hypot(X - x, Y - y) < 0.9), T, 3.0 + 3.0 * w, w)
        if aim == i and power > 0:                                                   # the one somebody stands on: a ring round it
            rr = np.hypot(X - x, Y - y); put(sky & (np.abs(rr - 7.5 - 0.8 * np.sin(t * 4)) < 0.8), T, 5.4, power)
    # the needle: a long blade of gold, its other half dark, and a boss of the keepers' stone with an eye in it
    u, v = X * np.cos(turn) + Y * np.sin(turn), -X * np.sin(turn) + Y * np.cos(turn)
    wide = lambda u_: np.interp(u_, [-26, -12, 0, 10, 47], [2.0, 5.0, 4.0, 6.0, 0.4])
    du, dv = 2 * np.cos(turn) + 2 * np.sin(turn), -2 * np.sin(turn) + 2 * np.cos(turn)
    put((np.abs(v - dv) < wide(u - du)) & (u - du > -26) & (u - du < 48) & sky, NIGHT, 0.2)
    blade = (np.abs(v) < wide(u)) & (u > -26) & (u < 48) & sky
    lit_side = v * (1 if -np.sin(turn) * -0.6 + np.cos(turn) * -0.8 > 0 else -1) > 0
    put(blade & (u > 0), GOLD, np.where(lit_side, 5.0, 3.0), 0.25 * power); put(blade & (u <= 0), LAV, np.where(lit_side, 5.4, 2.6))
    if power > 0: put(blade & (u > 47 - 42 * power) & (np.abs(v) < 1.6), GLOW, 5, 0.9)
    put(r < 9.4, LAV, 1.0); put(r < 8.4, LAV, np.where(up > 0, 6.0, 4.4)); put(r < 6.2, LAV, 2.0); put(r < 5.2, GLOW, 1.4 + 3.0 * power, power)
    put(r < 2.0, GLOW, 2.2 + 2.6 * power, power)
    return out, on, glow


PETALS = [(k * 30 - 90, "root" if abs((k + 6) % 12 - 6) <= 1 else "seed" if k == 6 else "sun" if k < 6 else "leaf") for k in range(12)]                          # each great petal's bearing, and the room it is of


def bloomfloor(xx, yy, cx, cy, R=70.0, awake=None, open_=0.0, t=0.0, power=0.0):
    """
    The heart of the house: a flower nine tiles across, laid flat in the floor of its hall. Twelve great petals: four of them the garden's, four the sun's, three the water's, and a pale one
    toward the door that is nobody's. A room that wakes lights its own, one after another. In the middle eight blades of stone lie shut over a round hole; when every petal is lit they
    draw aside (`open_`), flat as they lie, and there is light under them. Gives the picture, where it is, and how strongly it shines.
    """
    awake = awake or {}
    X, Y = xx - cx, yy - cy
    r, a = np.hypot(X, Y), np.arctan2(Y, X)
    out, on, glow = np.zeros((*xx.shape, 3), np.float32), r < R, np.zeros(xx.shape, np.float32)
    def put(m, tones, t_, shines=0.0):
        out[m] = np.asarray(tones, np.float32)[np.clip(np.round(np.broadcast_to(t_, m.shape)[m]), 0, len(tones) - 1).astype(int)]
        glow[m] = np.broadcast_to(shines, m.shape)[m]
    up = -(X + Y)
    whole = float(np.clip(sum(awake.get(k, 0) for k in ("leaf", "sun", "root")) - 2, 0, 1))
    put(on, LAV, 4.2 - (specks(xx, yy, 13) > 0.97) * 1.0)
    put(r >= R - 1, LAV, 1.0); put((r >= R - 2.4) & (r < R - 1), LAV, np.where(up > 0, 6.4, 5.0))
    for e in (R - 6, ): put((r >= e) & (r < e + 1.4), GOLD, np.where(up > 0, 4.6, 3.0))
    put((r >= R - 7) & (r < R - 6), LAV, 0.8)
    ground = r < R - 7
    cell = np.floor(xx / 4).astype(int), np.floor(yy / 4).astype(int); chance = specks(cell[0], cell[1], 31); joint = (xx % 4 == 3) | (yy % 4 == 3)
    put(ground, NIGHT, 1.3 + (chance - 0.5) * 1.0); put(ground & joint, NIGHT, 0.6)
    TINTS = {"leaf": JADE, "sun": GOLD, "root": SKY, "seed": PALE}
    # behind the great petals, between every two, a narrow one of dark glaze with a gold rib
    for k in range(12):
        b = np.deg2rad(k * 30 - 75); u, w = X * np.cos(b) + Y * np.sin(b), np.abs(-X * np.sin(b) + Y * np.cos(b))
        m = ground & (u > 18) & (w < 6.0 * np.sin(np.clip((u - 18) / 43, 0, 1) * np.pi) ** 0.8); put(m, NIGHT, 2.9 + (chance - 0.5) * 0.9 - 0.7 * (w > 4)); put(m & joint, NIGHT, 1.6)
        put(m & (w < 0.8) & (u < 52), GOLD, 2.6 + 1.6 * whole, 0.6 * whole)
    order = {}
    for k, (deg, who) in enumerate(PETALS):
        n = order.get(who, 0); order[who] = n + 1
        lit = float(np.clip(awake.get(who, 0) * 4 - n, 0, 1)) if who != "seed" else whole
        T = TINTS[who]; b = np.deg2rad(deg); u, w = X * np.cos(b) + Y * np.sin(b), -X * np.sin(b) + Y * np.cos(b)
        half = lambda q: 12.2 * np.sin(np.clip((q - 15) / 46.5, 0, 1) ** 1.15 * np.pi) ** 0.62                      # wide past its middle, and pointed
        aw = np.abs(w); m = ground & (u > 15) & (u < 61.5) & (aw < half(u))
        if not m.any(): continue
        put(ground & ~m & (np.abs(-(X - 1.5) * np.sin(b) + (Y - 2) * np.cos(b)) < half((X - 1.5) * np.cos(b) + (Y - 2) * np.sin(b))) & (u > 17) & (u < 61), NIGHT, 0.2)                             # its shade: it lies over what is behind it
        q = np.floor(u / 4).astype(int), np.floor((w + 40) / 4).astype(int); c = specks(q[0], q[1] + k * 9, 23)                    # its tesserae lie along it, not along the hall
        seam = (np.mod(u, 4) < 0.95) | (np.mod(w + 40, 4) < 0.95)
        side = 0.8 if (-np.sin(b) * -0.6 + np.cos(b) * -0.8) > 0 else -0.8                                   # the half that faces the light is a tone up
        tone = 2.1 + (c - 0.5) * 1.1 + 0.55 * np.sign(w) * side + 0.9 * np.clip((u - 26) / 34, 0, 1) + 1.5 * lit
        glows = lit * (0.50 + 0.22 * np.sin(u * 0.16 - t * 2.4 + k))
        put(m, T, tone, glows); put(m & seam, T, tone - 1.3, glows * 0.6); put(m & (c > 0.955), LAV, 2.4)
        put(m & (aw < 1.0) & (u < 54), GOLD if who != "sun" else CORAL, 3.0 + 1.4 * lit, 0.7 * lit)
        put(m & (aw > half(u) - 1.3), GOLD, np.where(w * side > 0, 4.6, 2.8) + 0.8 * lit, 0.35 * lit)
    # the middle: a ring, and eight blades that shut like a hand
    put(r < 19.5, LAV, 1.0); put(r < 18.5, LAV, np.where(up > 0, 6.0, 4.4)); put((r < 16.6), GOLD, np.where(up > 0, 2.8, 4.4)); put(r < 15.2, NIGHT, 0.0)
    hole = r < 15.2
    if open_ > 0: k = np.floor(np.clip(1.15 - r / 15, 0, 1) * 5); put(hole, PALE, 2.0 + k, 1.0)
    n = 8; turn = open_ * 1.25                                                       # each blade is a half of the round, moved out along its own edge: what none covers is the hole
    top = np.full(xx.shape, -1); far = 13.5 * open_
    for k in range(n):
        b = k / n * 2 * np.pi + turn; d = X * np.cos(b) + Y * np.sin(b) - far; m = hole & (d > 0) & (X * -np.sin(b) + Y * np.cos(b) > -9 - 9 * open_); top[m] = k
    for k in range(n):
        m = top == k; b = k / n * 2 * np.pi + turn; d = X * np.cos(b) + Y * np.sin(b) - far
        if m.any(): put(m, LAV, 3.6 + 1.4 * np.cos(b + 2.3) + 0.9 * (d < 1.2) - (specks(xx, yy, 60 + k) > 0.95), 0.0)
    e = hole & (top >= 0) & ((shifted(top, 1, 0) != top) | (shifted(top, 0, 1) != top)); put(e, LAV, 1.6)
    if open_ < 0.05: put(r < 2.4, PALE, 3.0 + 2.0 * whole, 0.9 * whole)
    return out, on, glow


def sunfloor(xx, yy, cx, cy, R=45.0, lit=0.0):
    """The sun in the floor of its room, that lay under the sand: rays of gold and coral, a tessera to every four pixels, round a grate."""
    X, Y = xx - cx, yy - cy
    r, a = np.hypot(X, Y), np.arctan2(Y, X)
    out, on, glow = np.zeros((*xx.shape, 3), np.float32), r < R, np.zeros(xx.shape, np.float32)
    def put(m, tones, t_, shines=0.0):
        out[m] = np.asarray(tones, np.float32)[np.clip(np.round(np.broadcast_to(t_, m.shape)[m]), 0, len(tones) - 1).astype(int)]; glow[m] = shines
    up = -(X + Y)
    put(on, LAV, np.where(up > 0, 6.0, 4.6)); put(r >= R - 1, LAV, 1.2)
    cell = specks(np.floor(xx / 4).astype(int), np.floor(yy / 4).astype(int), 41)
    joint = (xx % 4 == 3) | (yy % 4 == 3)
    body = r < R - 4
    n = 12; f = ((a / (2 * np.pi) * n) % 1); wave = np.abs(f - 0.5) * 2                     # 0 in the middle of a ray, 1 between two
    long = 40 - 17 * wave ** 0.8
    t = 2.2 + (cell - 0.5) * 1.3
    put(body, CORAL, t + 0.5 * lit, 0.25 * lit)
    ray = body & (r < long); put(ray, GOLD, t + 1.4 + 0.8 * lit, 0.75 * lit)
    side = ray & (f > 0.5); put(side, GOLD, t + 0.5 + 0.8 * lit, 0.75 * lit)
    put(body & joint, LAV, 1.4)
    for e, T, tt in ((R - 5, GOLD, 4.2), (17, CORAL, 3.4), (15, GOLD, 4.8)): put((r >= e) & (r < e + 1.6), T, tt + (up > 0) * 0.6, 0.6 * lit)
    put(r < 15, GOLD, 3.6 + (cell - 0.5) * 0.8 + lit, 0.8 * lit); put((r < 15) & joint, GOLD, 2.4, 0.4 * lit)
    put(r < 8.6, LAV, np.where(up > 0, 5.6, 4.0)); put(r < 7, LAV, 0.4)
    return out, on, glow


def poolfloor(xx, yy, cx, cy):
    """The bottom of the court's water: a round of waves, and two long fish that swim after each other round the island."""
    X, Y = xx - cx, yy - cy
    r, a = np.hypot(X, Y * 1.35), np.arctan2(Y * 1.35, X)
    cell = specks(np.floor(xx / 4).astype(int), np.floor(yy / 4).astype(int), 43)
    joint = (xx % 4 == 3) | (yy % 4 == 3)
    w = np.sin((r + 3.0 * np.sin(a * 9)) * 0.42)
    pick = lambda T, t_: np.asarray(T, np.float32)[np.clip(np.round(t_), 0, 6).astype(int)]
    out = pick(NIGHT, 2.6 + (cell - 0.5) * 1.2)
    out = np.where((w > 0.55)[..., None], pick(SKY, 2.8 + (cell - 0.5) * 1.2), out)
    for k, T in ((0, CORAL), (1, PALE)):
        d = (a - (0.35 + k * np.pi) + np.pi) % (2 * np.pi) - np.pi                          # along it, from its middle
        s_ = d * 58
        body = np.abs(r - 60) < np.interp(s_, [-34, -26, -10, 14, 28, 33], [0, 1.4, 4.0, 7.4, 5.0, 0])
        tail = (s_ < -28) & (s_ > -42) & (np.abs(r - 60) < (-28 - s_) * 0.62 + 1)
        fin = (np.abs(s_ - 4) < 5) & (np.abs(np.abs(r - 60) - 9) < 2.4)
        m = body | tail | fin
        out = np.where(m[..., None], pick(T, 3.6 + (cell - 0.5) * 1.0 - (r > 62) * 0.8), out)
        out = np.where((body & (np.abs(s_ - 24) < 1.6) & (np.abs(r - 58) < 1.6))[..., None], pick(NIGHT, np.full(X.shape, 0.6)), out)
    return np.where(joint[..., None], out * 0.62, out)


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((230, 330, 3), np.float32) + np.array([70, 62, 90])
    for k, f in enumerate(KINDS.values()):
        s, g = f(lit=1.0)
        ys, xs = np.nonzero(s.on); im[ys - s.oy + 62 + (k // 2) * 62, xs - s.ox + 52 + (k % 2) * 90] = s.rgb[ys, xs]
    yy, xx = np.mgrid[0:230, 0:330]
    w, on, _ = wayfinder(xx, yy, 252, 76, awake=dict(leaf=1, sun=1, root=1), power=1.0, aim=5); im[on] = w[on]
    w, on, _ = sunfloor(xx, yy, 60, 190, 38 + 7, 1.0); im[on & (yy > 150)] = w[on & (yy > 150)]
    w = poolfloor(xx, yy, 180, 190); m = (np.abs(xx - 180) < 66) & (np.abs(yy - 190) < 40) & (yy > 150); im[m] = w[m]
    Image.fromarray(im.astype(np.uint8)).resize((1650, 1150), 0).save(sys.argv[1])
