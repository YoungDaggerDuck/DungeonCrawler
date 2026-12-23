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
    cap, _ = block(c, -W, W, -HIGH + 2, DEEP, 5, mid=4.4, joint=5)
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

def wayfinder(xx, yy, cx, cy, R=70.0, turn=-0.9, lit=0.0, seed=0):
    """
    A round in the floor, nine tiles across: the night sky in blue glaze with stars of gold in it, a band of tesserae in the four rooms' colours, and a needle that turns. It points to
    a temple (`turn`). Gives the picture, where it is, and where it shines.
    """
    X, Y = xx - cx, yy - cy
    r, a = np.hypot(X, Y), np.arctan2(Y, X)
    out, on, glow = np.zeros((*xx.shape, 3), np.float32), r < R, np.zeros(xx.shape, bool)
    def put(m, tones, t, shines=False):
        out[m] = np.asarray(tones, np.float32)[np.clip(np.round(np.broadcast_to(t, m.shape)[m]), 0, len(tones) - 1).astype(int)]
        glow[m] = shines
    grain = specks(xx, yy, 13)
    stone = 4.2 - (grain > 0.97) * 1.0
    up = -(X + Y)
    put(on, LAV, stone)
    put((r >= R - 1), LAV, 1.0); put((r >= R - 2.4) & (r < R - 1), LAV, np.where(up > 0, 6.4, 5.0))
    # the band: a tessera to every five pixels of its round, in four quarters, a colour to a room
    band = (r >= R - 15) & (r < R - 6)
    n = 80; k = np.floor((a + np.pi) / (2 * np.pi) * n).astype(int) % n; ring = np.floor((r - (R - 15)) / 3).astype(int)
    q = ((a + np.pi * 0.25) % (2 * np.pi)) // (np.pi / 2)
    tone = 2.7 + (specks(k, ring, 21) - 0.5) * 1.6 + ((k + ring) % 2) * 0.7
    for i, tones in enumerate((CORAL, GOLD, JADE, NIGHT)):
        put(band & (q == i), tones, tone)
    f = (a + np.pi) / (2 * np.pi) * n
    put(band & (((f % 1) < 1 / (r * 2 * np.pi / n))), LAV, 1.2); put(band & (((r - (R - 15)) % 3) < 1) & (r > R - 14), LAV, 1.6)
    gone = band & (specks(k, ring, 22) > 0.90); put(gone, LAV, 2.2)
    for e in (R - 16, R - 6): put((r >= e) & (r < e + 1.2), GOLD, np.where(up > 0, 4.6, 3.0))
    put((r >= R - 17) & (r < R - 16), LAV, 0.8)
    # the sky
    sky = r < R - 17
    cell = np.floor(xx / 4).astype(int), np.floor(yy / 4).astype(int)
    t = 1.4 + (specks(cell[0], cell[1], 31) - 0.5) * 0.9 + 1.1 * np.exp(-((X - 14) ** 2 + (Y + 20) ** 2) / 900) + 0.9 * np.exp(-((X + 24) ** 2 + (Y - 18) ** 2) / 700)
    put(sky, NIGHT, t)
    put(sky & ((xx % 4 == 3) | (yy % 4 == 3)), NIGHT, t - 0.8)
    stars = [(-34, -20, 2), (-22, -31, 1), (-8, -38, 2), (9, -34, 1), (24, -29, 2), (36, -14, 1), (40, 6, 2), (30, 22, 1), (17, 34, 2), (-2, 39, 1), (-19, 32, 2), (-33, 19, 1), (-42, 1, 2), (-14, -16, 1), (18, -12, 1), (15, 15, 1), (-16, 14, 1)]
    links = [(0, 1), (1, 2), (2, 3), (3, 4), (4, 5), (5, 6), (6, 7), (7, 8), (8, 9), (9, 10), (10, 11), (11, 12), (12, 0), (1, 13), (4, 14), (8, 15), (11, 16)]
    for (i, j) in links:
        (x0, y0, _), (x1, y1, _) = stars[i], stars[j]
        L = np.hypot(x1 - x0, y1 - y0)
        s = ((X - x0) * (x1 - x0) + (Y - y0) * (y1 - y0)) / (L * L)
        d = np.abs((X - x0) * (y1 - y0) - (Y - y0) * (x1 - x0)) / L
        put(sky & (s > 0) & (s < 1) & (d < 0.55) & ((np.floor(s * L).astype(int) % 4) < 2), SKY, 4.0, lit > 0.5)
    for (x, y, k) in stars:
        put(sky & (np.abs(X - x) + np.abs(Y - y) < 1.2 + k * 1.2), GOLD, 4.4, lit > 0.4); put(sky & (np.hypot(X - x, Y - y) < 0.8), GOLD, 6.0, lit > 0.4)
    # the needle: a long blade of gold, its other half dark, and a boss of the keepers' stone with a hand's eye in it
    u, v = X * np.cos(turn) + Y * np.sin(turn), -X * np.sin(turn) + Y * np.cos(turn)
    shade_ = lambda dx, dy: ((np.abs((v - (-dx * np.sin(turn) + dy * np.cos(turn)))) < np.interp(u - (dx * np.cos(turn) + dy * np.sin(turn)), [-26, -12, 0, 10, 47], [2.0, 5.0, 4.0, 6.0, 0.4])) & (u > -26) & (u < 48))
    put(shade_(2, 2) & sky, NIGHT, 0.2)
    blade = shade_(0, 0) & sky
    ny = np.cos(turn)
    lit_side = v * (1 if -np.sin(turn) * -0.6 + ny * -0.8 > 0 else -1) > 0
    put(blade & (u > 0), GOLD, np.where(lit_side, 5.0, 3.0), False); put(blade & (u <= 0), LAV, np.where(lit_side, 5.4, 2.6))
    if lit > 0: put(blade & (u > 47 - 42 * lit) & (np.abs(v) < 1.6), GLOW, 5, True)
    put(r < 9.4, LAV, 1.0); put(r < 8.4, LAV, np.where(up > 0, 6.0, 4.4)); put(r < 6.2, LAV, 2.0); put(r < 5.2, GLOW, 1.4 + 3.0 * lit, lit > 0.1)
    put(r < 2.0, GLOW, 2.2 + 2.6 * lit, lit > 0.1)
    return out, on, glow


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((230, 330, 3), np.float32) + np.array([70, 62, 90])
    for k, f in enumerate(KINDS.values()):
        s, g = f(lit=1.0)
        ys, xs = np.nonzero(s.on); im[ys - s.oy + 62 + (k // 2) * 62, xs - s.ox + 52 + (k % 2) * 90] = s.rgb[ys, xs]
    yy, xx = np.mgrid[0:230, 0:330]
    w, on, _ = wayfinder(xx, yy, 252, 80, lit=0.0); im[on] = w[on]
    Image.fromarray(im.astype(np.uint8)).resize((1650, 1150), 0).save(sys.argv[1])
