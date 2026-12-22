# Looks for the Moss Mother (22 December 2026, third round; the owner of the fight: "I REALLY love how creative the boss fight is! But not quite a fan of the
# look of the boss unfortunately!"). The fight stays: three stones bind her, a mask and a cuff on each wrist; her hands come down and stick; she goes under the
# moss with only what she wears on her back above it; she drinks light; she is freed with the pick. Each look here is a creature that would do those things of
# itself. They are painted with brush.py, by parts, so that each can be moved.
#
# Set aside: the owner asked for a simpler boss, and simple_bosses.py has four. These five are kept: each could be the bound guardian of a place of its own.

import functools
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from scipy import ndimage  # noqa: E402

from flora import *  # noqa: E402,F403

STONE = ramp("#2f2438", "#554660", "#81738a", "#aea3b0", "#d5ccce", "#f0e9de", "#fffdf2")          # the binding stone: pale, plum in its shade, as the owner's rocks are
GLOW = ramp("#0d3742", "#125e68", "#1e938f", "#46cdb4", "#9df4d6", "#ecfff4")
AMBER = ramp("#4a1420", "#a3341c", "#ee7a1c", "#ffbe3c", "#ffe98a", "#fffbe0")
GOLDEYE = ramp("#3a1420", "#8a3a1c", "#d8761e", "#fbb42c", "#ffe266", "#fffbd0")
DARK = ramp("#0e0a14", "#1a1320", "#2a1f30")
UMBER = ramp("#21131d", "#40262d", "#673f39", "#8f5f45", "#b78455", "#dbb074", "#f5dda6")          # her hide: the brown of their bark
BLUSH = ramp("#7c3a3c", "#a8564a", "#cf7a5e")
TONGUE = ramp("#5e1a38", "#9c2f4e", "#d8566c", "#f58a90", "#ffc2bc", "#fff0ea")
BELLY = ramp("#5e4040", "#94705a", "#c69f77", "#ebcc9b", "#faebc6", "#fffbe8")


def limb(c, pts, tones, mid=3.0, gain=2.5, shade=3, dark=1.2, flat=1.0, least=5, edge=(0.0, 1.0)):
    line, ws = limb_line(pts)
    m = c.solid(limb_outline(line, ws))
    c.form(m, tones, mid=mid, gain=gain, flat=flat, shade=shade, dark=dark, least=least, edge=edge)
    return m


def cuff_back(c, x, y, r, high=9, state=0, turn=0.0):
    """The far side of a cuff: drawn before the arm that goes down into it."""
    if state >= 2: return
    P = lambda pts: spline(moved(pts, x, y, turn=turn))
    top = c.solid(P([(-r, -high * 0.46), (-r * 0.6, -high * 0.80), (0, -high * 0.92), (r * 0.6, -high * 0.80), (r, -high * 0.46), (r * 0.6, -high * 0.10), (0, high * 0.04), (-r * 0.6, -high * 0.10)]))
    c.lay(top, 5.4 - 1.2 * np.clip((c.x - x) / r, -1, 1), STONE, 2, 1.0, edge=(1.0, 5.6))
    c.lay(c.solid(P([(-r * 0.76, -high * 0.46), (0, -high * 0.78), (r * 0.76, -high * 0.46), (0, -high * 0.14)])), 0.6, STONE, 0, edge=None)


def cuff_front(c, x, y, r, high=9, state=0, turn=0.0, lit=1.0):
    """The near side of it: a thick band, signs cut into it that shine. 1: cracked. 2: gone."""
    if state >= 2: return
    P = lambda pts: spline(moved(pts, x, y, turn=turn))
    u = (c.x - x) / r
    body = [(-r, -high * 0.46), (-r * 1.02, high * 0.42), (-r * 0.6, high * 0.80), (0, high * 0.95), (r * 0.6, high * 0.80), (r * 1.02, high * 0.42), (r, -high * 0.46), (r * 0.6, -high * 0.12), (0, high * 0.02), (-r * 0.6, -high * 0.12)]
    m = c.solid(P(body))
    t = 4.5 - 2.0 * np.clip(u, -1, 1) - 1.4 * np.clip(np.abs(u) - 0.62, 0, 1) * 2
    c.lay(m, t, STONE, 3, 1.3, edge=(0.6, 6.0))
    for k in range(-2, 3):                                              # signs: a stroke and a dot in turn
        px, py = x + k * r * 0.40, y + high * (0.46 - 0.05 * k * k * 0.6)
        for d in ((-1, 0, 1) if k % 2 == 0 else (0,)):
            c.dot(px, py + d, 3.4 * lit if lit > 0.3 else 1.4, GLOW if lit > 0.3 else STONE, lit > 0.3)
    if state == 1:
        for a in (-0.5, 0.45):
            c.line([(x + a * r, y - high * 0.6), (x + a * r + 1.5, y - high * 0.1), (x + a * r - 1, y + high * 0.3), (x + a * r + 1, y + high * 0.8)], tone=0.0, only=m)


def cuff(c, x, y, r, high=9, state=0, turn=0.0, lit=1.0, arm=None):
    """A cuff of the pale stone round a wrist; `arm` draws the limb that goes down into it."""
    cuff_back(c, x, y, r, high, state, turn)
    if arm is not None: arm(c)
    cuff_front(c, x, y, r, high, state, turn, lit)


def crack(c, pts, only, lit=True):
    """A crack in stone: a dark line, and its far lip catching the light."""
    m = c.line(pts, tone=0.2, only=only)
    if lit:
        q = shifted(m, 1, 0) & only & ~m
        c.tone[q] = np.minimum(6, c.tone[q] + 1.0)
    return m


class Pose:
    """She at one moment. Lengths are pixels from the middle of her foot; a hand is (x, y, z), or None while it is under the ground."""
    def __init__(self, **k):
        self.rise = 1.0          # 0 asleep, a hill; 1 up
        self.sink = 0.0          # 1 wholly under the moss
        self.bow = 0.0           # 1 her face down at the floor in front of her
        self.left = self.right = None
        self.grip = 0.0          # how far her fingers are dug in
        self.cuffs = (0, 0)      # 0 whole, 1 cracked, 2 gone
        self.stage = 0           # her mask: 0 whole, 1 cracked, 2 half gone, 3 gone
        self.eyes = "mild"       # mild, amber, soft (her own), off, shut
        self.light = 1.0         # how bright what glows on her is
        self.t = 0.0
        self.sway = 0.0
        self.bloom = 0.0         # flowers opened all over her
        self.tongue = None       # where the end of her tongue is, (x, y), if it is out
        self.__dict__.update(k)


def ease(t): t = max(0.0, min(1.0, t)); return t * t * (3 - 2 * t)
def mix(a, b, t): return a + (b - a) * t


def bury(c, p, y0, wide=62.0, seed=9):
    """
    The ground closes over what is under it. Where she sleeps the moss has crept up over the place where she goes into it, with flowers and small caps in it, so that
    nobody would think her anything but a hill; as she gets up it is torn away. Under the moss (`sink`) a little of it heaves round what is still above.
    """
    line = y0 - (c.x / wide) ** 2 * 15 + (field(c.x + 50, c.y * 0 + 5, 5, seed) - 0.5) * 3
    g = c.y > line
    near = c.on & ~g & (c.y > line - 9)
    c.ramp[g] = -1; c.shine[g] = False
    grown = max((1 - ease(p.rise)) if p.sink <= 0 else 0.0, 0.42 * min(1.0, p.sink * 3))
    if grown < 0.12: return
    cols = np.nonzero(near.any(0))[0]
    if len(cols) < 6: return
    x0, x1 = cols[0] - c.ox, cols[-1] - c.ox
    n = field(c.x + 70, c.y * 0 + 9, 9.0, seed + 1)
    ends = np.clip(np.minimum(c.x - x0 + 7, x1 + 7 - c.x) / 12, 0, 1)
    band = (c.x > x0 - 6) & (c.x < x1 + 6) & (c.y > line - (3.0 + 13 * n) * grown * ends) & (c.y < line + (2.0 + 4.5 * (1 - n)) * grown * ends + 1)
    band = max_part(band)
    if band.sum() < 20: return
    leafy(c, band, LEAFY, r=7, seed=seed + 2, mid=3.3, jag=2.6, shade=3)
    if grown > 0.7:
        for k in range(9):
            x = x0 + (x1 - x0) * (k + 0.5 + (h(k, seed, 3) - 0.5) * 0.6) / 9
            y = y0 - (x / wide) ** 2 * 15 - 4.5 * h(k, seed, 4)
            if k % 4 == 1: mushroom(c, x, y, 2.6 + 1.6 * h(k, seed, 5), 3, "teal", 0.06, k, dim=1 - p.light)
            else: blossom(c, x, y - 1, [WHITE, PINK, VIOLET][k % 3], k % 2 == 0)


def max_part(m):
    lab, n = ndimage.label(m)
    return m if n < 2 else lab == (1 + int(np.argmax(ndimage.sum_labels(np.ones_like(lab), lab, np.arange(1, n + 1)))))


# ------------------------------------------------------------------------------------------------------------ 1  the toad

def toad_eye(c, x, y, r, s, mood, lids=0.0):
    """A great golden eye with a level pupil, in its own dome of hide. `lids` 1 shut."""
    m = c.disc(x, y, r, r * 0.96)
    c.form(m, UMBER, mid=3.5, gain=2.5, shade=3)
    if mood in ("shut", "off") or lids > 0.8:
        for i in range(-int(r * 0.66), int(r * 0.66) + 1): c.dot(x + i, y + r * 0.36 - 0.045 * i * i + 1, 0.3); c.dot(x + i, y + r * 0.36 - 0.045 * i * i, 1.4)
        return
    top = y - r * mix(0.42, -0.1, lids)
    b = c.disc(x + s * 0.3, y + 1.2, r * 0.76, r * 0.74)
    c.lay(b, 3.0 + np.clip((c.y - y - 1) / r, -1, 1) * 1.9 + np.where(np.hypot(c.x - x, c.y - y - 1) > r * 0.60, -0.9, 0), GOLDEYE, 0, edge=(0, 0.4))
    p = c.disc(x + s * 0.3, y + 1.4, r * 0.53, r * 0.40)
    c.lay(p, 0, DARK, 0, edge=None)
    lid = m & (c.y < top - 0.030 * (c.x - x) ** 2 * (1 if mood == "soft" else -0.4) + (0 if mood == "soft" else (c.x - x) * s * -0.34))
    c.lay(lid, tidy(np.clip(4.1 - (c.x - x) * 0.11 + (y - r * 0.5 - c.y) * 0.12, 0, 6), lid, 4), UMBER, 0, edge=None)
    low = shifted(lid, 0, 1) & ~lid & m
    c.tone[low] = 0.4
    c.ramp[low] = c.of(UMBER)
    c.edge(m, 0, 1.0)
    for (dx, dy) in ((-3, -1), (-2, -1), (-3, 0), (-2, 0), (-1, -1)): c.dot(x + s * 0.3 + dx, y + dy, 5, GOLDEYE, True)
    for (dx, dy) in ((3, 3), (2, 3)): c.dot(x + s * 0.3 + dx, y + dy, 4, GOLDEYE, True)


def toad_hand(c, x, y, s, up=False, tones=UMBER):
    """A hand of four fingers that end in round pads. Down, it is seen from above; up, from beneath, pale."""
    way = [(-18, 4), (-8.5, 12.5), (5, 13.5), (16.5, 7)] if not up else [(-18, 7), (-8.5, 18), (5, 19), (17, 11)]
    m = c.disc(x, y, 11.6, 8.6)
    for (dx, dy) in way: m |= c.stroke([(x + s * dx * 0.2, y + dy * 0.1, 9.5), (x + s * dx, y + dy, 6.4)], None)
    pads = [c.disc(x + s * dx, y + dy + 0.3, 5.0, 4.5) for (dx, dy) in way]
    for q in pads: m |= q
    c.form(m, tones if not up else BELLY, mid=3.1 if not up else 2.7, gain=2.3, shade=3, dark=1.3, least=4)
    for (dx, dy), q in zip(way, pads):
        c.tone[q & ~rim(m)] = np.maximum(c.tone[q & ~rim(m)], 3.6 if not up else 3.4)
        for (a, b) in ((-1.6, -1.8), (-0.6, -2.0), (-1.8, -0.8), (-0.8, -1.0)): c.dot(x + s * dx + a, y + dy + b, 5.0 if not up else 4.6)
    if not up:
        for (a, b) in (((-18, 4), (-8.5, 12.5)), ((-8.5, 12.5), (5, 13.5)), ((5, 13.5), (16.5, 7))):
            u = (np.array(a) + np.array(b)) / 2
            c.line([(x + s * u[0] * 0.44, y + u[1] * 0.40), (x + s * u[0] * 0.70, y + u[1] * 0.72)], by=-1.4)


def toad_mask(c, hx, hy, p, stone=STONE):
    """The stone they carved in her likeness: two great rings for her eyes, a lock of green light between them, a crest of three leaves, and a row of teeth that holds her mouth shut."""
    if p.stage >= 3: return
    lit = p.eyes != "off"
    G = GLOW if p.eyes != "amber" else AMBER
    gone = None
    if p.stage == 2: gone = c.x - hx > 3 + 3.6 * np.sin((c.y - hy) * 0.30) + 1.6 * np.sign(np.sin((c.y - hy) * 0.62))
    keep = np.ones((c.H, c.W), bool) if gone is None else ~gone
    P = lambda pts: c.shape(moved(mirrored(pts), hx, hy)) & keep
    crest = P([(0, -88), (5, -80), (6, -70), (0, -64)])
    for s in (-1, 1):
        q = c.shape(moved([(4, -66), (7, -78), (15, -84), (15, -74), (12, -65)], hx, hy, flip=s < 0)) & keep
        c.form(q, stone, mid=3.9 if s < 0 else 3.0, gain=1.8, flat=0.7, shade=3, least=3)
        c.line([(hx + s * 14, hy - 81), (hx + s * 9, hy - 68)], by=-1.4, only=q)
    c.form(crest, stone, mid=4.4, gain=1.8, flat=0.7, shade=2, least=3)
    c.line([(hx, hy - 84), (hx, hy - 67)], by=-1.5, only=crest)
    plate = P([(0, -67), (10, -68), (20, -73), (31, -74), (41, -69), (45, -58), (43, -47), (47, -37), (43, -26), (32, -17), (16, -12), (0, -11)])
    c.form(plate, stone, mid=4.2, gain=1.9, flat=0.5, shade=4, dark=1.5, least=8)
    # the snout, a plane to each side of its ridge
    left, right = c.shape(moved([(0, -52, "c"), (-9, -44), (-12, -32), (0, -29, "c")], hx, hy)) & keep, c.shape(moved([(0, -52, "c"), (9, -44), (12, -32), (0, -29, "c")], hx, hy)) & keep
    c.lay(left, 5.4, stone, 0, edge=None); c.lay(right, 3.0, stone, 0, edge=None)
    for s in (-1, 1):
        for d in range(3): c.dot(hx + s * (4 + d), hy - 34 - d * 0.5, 0.4)
    # the mouth: a cut band, and teeth from above and below that meet in it
    band = P([(0, -26), (14, -27), (27, -31), (37, -38, "c"), (38, -31), (29, -23), (15, -18), (0, -17)])
    c.lay(band, 0.4, stone, 0, edge=None)
    for k in range(-5, 6):
        x = hx + k * 6.4
        y = hy - 26.5 - 0.0072 * (k * 6.4) ** 2
        tooth = c.shape([(x - 2.7, y - 1, "c"), (x + 2.7, y - 1, "c"), (x + (1.9 if k % 2 else 2.4), y + (6.2 if k % 2 else 8.2), "c"), (x - (1.9 if k % 2 else 2.4), y + (6.2 if k % 2 else 8.2), "c")]) & band
        c.lay(tooth, np.where(c.x < x + 0.6, 5.3, 3.6) - (0.9 if k > 1 else 0), stone, 0, edge=None)
    # the rings of her eyes
    for s in (-1, 1):
        x, y = hx + s * 28, hy - 59
        ring_ = c.disc(x, y, 13.4, 12.8) & keep
        c.form(ring_, stone, mid=4.4, gain=2.4, shade=3, dark=1.4, flat=0.9, least=5)
        c.lay(c.disc(x, y, 9.6, 9.0) & keep, 1.6, stone, 0, edge=None)
        hole = c.disc(x + 0.3, y + 0.5, 8.6, 8.0) & keep
        c.lay(hole, 0, DARK, 0, edge=None)
        for k in range(12):                                             # small cuts round the ring
            a = k / 12 * 2 * np.pi + 0.26
            c.dot(x + np.cos(a) * 11.5, y + np.sin(a) * 11.0, 1.6)
        if lit:
            angry = p.eyes == "amber"
            e = c.disc(x + 0.3, y + 1.0, 6.4, 5.4) & hole
            if angry: e &= c.y > y - 2.6 - (c.x - x) * s * 0.42
            else: e &= c.y > y - 3.4
            d = np.hypot((c.x - x) / 6.4, (c.y - y - 1) / 5.4)
            c.lay(e, 4.6 - 3.0 * d, G, 0, edge=None, shine=True)
            c.lay(c.disc(x + 0.3, y + 1.2, 3.8, 1.5) & e, 0, DARK, 0, edge=None)
    # the lock
    gem = c.shape(moved([(0, -67, "c"), (5, -60, "c"), (0, -52, "c"), (-5, -60, "c")], hx, hy)) & keep
    setting = c.shape(moved([(0, -70, "c"), (7.5, -60, "c"), (0, -49, "c"), (-7.5, -60, "c")], hx, hy)) & keep
    c.lay(setting, 1.0, stone, 1, edge=None)
    c.lay(gem, np.where(c.x < hx, 4.4, 2.8) + np.where(c.y < hy - 60, 0.6, -0.7), G if lit else GLOW, 0, edge=None, shine=lit)
    if not lit: c.tone[gem] -= 2.4
    # signs cut in its cheeks: three strokes, longer inward
    for s in (-1, 1):
        for k, n in enumerate((2, 4, 6)):
            for d in range(n):
                x, y = hx + s * (40 - k * 3.4), hy - 45 + k * 0.6 + d - n * 0.3
                if not keep[min(c.H - 1, max(0, int(y) + c.oy)), min(c.W - 1, max(0, int(x) + c.ox))]: continue
                c.dot(x, y, (3.4 if d < n - 1 else 2.4) if lit else 1.2, G if lit else stone, lit)
                c.dot(x + 1, y, 6.0, stone)
    c.edge(plate, 0.0, 5.6)
    if p.stage >= 1:
        for pts in ([(4, -74), (8, -64), (5, -52), (11, -42), (8, -30), (13, -20), (11, -11)], [(-44, -52), (-32, -44), (-22, -46), (-12, -38), (-4, -40)], [(8, -30), (20, -34), (31, -30), (44, -34)]):
            crack(c, [(hx + a, hy + b) for a, b in pts], (plate | crest) & keep)
    if p.stage == 2:                                                      # the broken edge: how thick it is
        whole = plate | crest
        e = whole & shifted(gone, -1, 0) & keep
        c.tone[e] = 5.4
        c.shine[e] = False; c.ramp[e] = c.of(stone)
        for k in (1, 2):
            e2 = shifted(whole & keep, k, 0) & ~keep & c.on
            c.tone[e2] -= 1.2


def toad(p, size=(230, 190), origin=(115, 142)):
    """The Moss Mother as a toad, very old and as large as a house: the moss has grown over her, and what were her warts are glowcaps."""
    c = Canvas(*size, *origin)
    r = ease(p.rise)
    down = mix(46, 0, r) + p.sink * 58
    breath = np.sin(p.t * 1.7) * 0.9
    by = round(down - breath * 0.7)                                         # her back; whole pixels, so that she moves and does not boil
    hx, hy = round(p.sway * 1.2), round(down + mix(3, 0, r) + p.bow * 15)      # her head
    sw = round(p.sway * 0.6)
    c.anchor(0, by)
    own = p.stage >= 3
    dim = 1 - p.light
    # hind legs
    for f in (False, True):
        s = -1 if f else 1
        th = c.shape(moved([(24, -46), (40, -50), (56, -40), (62, -24), (57, -10), (42, -5), (26, -16)], 0, by, flip=f))
        c.form(th, UMBER, mid=2.5, gain=2.5, shade=0)
        for (x, y, q) in ((48, -34, 2.6), (54, -26, 1.8), (43, -24, 1.6)): c.tone[c.disc(s * x, by + y, q, q * 0.8) & th] -= 1.0
        for (dx, dy) in ((67, -9), (67, -3), (60, 1)): limb(c, [(s * 51, by - 8, 7), (s * dx, by + dy, 5)], UMBER, mid=2.7, shade=1, least=3)
    body = c.shape(moved(mirrored([(0, -84), (22, -81), (40, -69), (50, -50), (50, -28), (38, -10), (0, -4)]), 0, by))
    c.form(body, UMBER, mid=2.5, gain=2.2)
    # what grows on her
    back = [(-30, -84, "fern", 0.95), (33, -82, "fern", 0.85), (0, -90, "fern", 0.8)]
    for k, (x, y, kind, q) in enumerate(back): fern(c, x + sw, by + y + 6, q, DEEP if k == 2 else FROND, k + 3, 6, lift=-0.4, sway=np.sin(p.t * 1.1 + k) * 1.2)
    moss = c.shape(moved(mirrored([(0, -90), (24, -87), (43, -74), (54, -54), (54, -38), (46, -33), (34, -42), (0, -46)]), 0, by))
    moss = leafy(c, moss, LEAFY, r=10, seed=3, mid=3.1)
    for (x, y, q, t, k) in ((-40, -60, 6, 4, 1), (42, -64, 7, 5, 2), (-22, -79, 8.5, 7, 3), (25, -80, 6.5, 5, 4), (1, -86, 11, 9, 5), (-8, -70, 4.5, 3, 6), (14, -72, 5, 3, 7), (-49, -47, 4, 2, 8), (50, -48, 4, 2, 9)):
        mushroom(c, x + sw, by + y, q, t, "teal", 0.05 * np.sign(x), k, dim=dim)
    if p.bloom > 0 or own:
        spots = [(-30, -70), (-14, -84), (12, -84), (32, -72), (-46, -56), (47, -56), (-36, -48), (38, -50), (-4, -78), (20, -66), (-18, -66), (0, -62)]
        for k, (x, y) in enumerate(spots):
            if k / len(spots) < max(p.bloom, 0.25): blossom(c, x, by + y, [PINK, WHITE, VIOLET, GOLDY][k % 4], True)
    # her arms, from behind her head
    hands = [(p.left, -1), (p.right, 1)]
    def arm_of(hand, s):
        X, Y, Z = hand
        sh = (s * 32, by - 24)
        w = (X + s * 3, Y - Z - 9)
        el = ((sh[0] + w[0]) / 2 + s * mix(13, 6, min(1, Z / 50)), min((sh[1] + w[1]) / 2 - 3, sh[1] + 6) - Z * 0.10)
        return sh, el, w
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        sh, el, w = arm_of(hand, s)
        limb(c, [(*sh, 24), (*el, 21), (mix(el[0], w[0], 0.5), mix(el[1], w[1], 0.5), 17)], UMBER, mid=2.8, gain=2.6, shade=3)
    # her throat, and her head
    puff = round(1.4 * max(0, np.sin(p.t * 1.7)))
    c.anchor(hx, hy)
    th = c.shape(moved(mirrored([(0, -22), (26, -24), (37, -20), (35, -7 + puff), (20, 1 + puff), (0, 3 + puff)]), hx, hy))
    c.form(th, BELLY, mid=2.9, gain=2.4, shade=3, least=8)
    c.line([(hx - 26, hy - 7), (hx - 12, hy - 2.6), (hx, hy - 1.6), (hx + 12, hy - 2.6), (hx + 26, hy - 7)], by=-1.0, only=th)
    head = c.shape(moved(mirrored([(0, -60), (14, -59), (30, -58), (42, -48), (47, -36), (44, -24), (32, -15), (16, -10), (0, -9)]), hx, hy))
    c.form(head, UMBER, mid=3.2, gain=2.4, shade=3, dark=1.4, least=9)
    lip = c.shape(moved(mirrored([(0, -17.5), (18, -19), (34, -24), (45, -31, "c"), (44, -23), (32, -14), (16, -9), (0, -8)]), hx, hy)) & head
    c.form(lip, BELLY, mid=2.6, gain=2.2, shade=0, edge=None)
    c.edge(head, 0, 1.0)
    smile = 2.0 if own else 0
    c.line([(hx - 46, hy - 32 - smile), (hx - 34, hy - 24), (hx - 18, hy - 19), (hx, hy - 17.5), (hx + 18, hy - 19), (hx + 34, hy - 24), (hx + 46, hy - 32 - smile)], tone=0.3)
    for s in (-1, 1):
        toad_eye(c, hx + s * 28, hy - 60, 12.5, s, "soft" if own and p.eyes == "soft" else "shut" if p.eyes in ("off", "shut") else "stern", lids=0.0)
        for d in (0, 1): c.dot(hx + s * (4 + d), hy - 30, 0.5); c.dot(hx + s * (4 + d), hy - 31, 4.4)
        for (x, y, q) in ((37, -42, 2.6), (32, -35, 1.7), (41, -34, 1.5), (17, -49, 1.9), (12, -43, 1.4), (24, -40, 1.3)):
            m = c.disc(hx + s * x, hy + y, q, q * 0.8) & head
            c.tone[m] -= 1.0
    if own:                                                              # a wreath where the mask was
        for s in (-1, 1):                                                 # a little colour in her cheeks
            for (dx, dy) in ((-3, 0), (-1, 0), (1, 0), (3, 0), (-2, 1), (0, 1), (2, 1), (-2, -1), (0, -1), (2, -1)): c.dot(hx + s * 38 + dx, hy - 34 + dy, 1.6, BLUSH)
    tuft = c.shape(moved([(-13, -61), (-7, -69), (3, -72), (12, -67), (14, -60), (6, -54), (-4, -55), (-12, -57)], hx, hy))
    leafy(c, tuft, LEAFY, r=6, seed=8, mid=3.6, jag=2)
    if own or p.bloom > 0:
        for (x, y, b) in ((-7, -64, 1), (3, -68, 0), (9, -61, 2), (-1, -58, 1)): blossom(c, hx + x, hy + y, [PINK, WHITE, VIOLET][b], True)
    toad_mask(c, hx, hy, p)
    if p.tongue is not None:                                             # out of the side of her mouth that is free: it sticks to a light and brings it in
        tx, ty = p.tongue
        m = c.shape([(hx + 3, hy - 20), (hx + 20, hy - 22), (hx + 38, hy - 28), (hx + 36, hy - 18), (hx + 22, hy - 9), (hx + 5, hy - 7)])
        c.lay(m, 0.4 + (c.y > hy - 13), ramp("#2a0f1e", "#4c1a2c", "#7a2c40"), 0, edge=None)
        q = [(hx + 19, hy - 15, 11), (mix(hx + 19, tx, 0.30) + 3, mix(hy - 15, ty, 0.24), 9), (mix(hx + 19, tx, 0.72) + 1, mix(hy - 15, ty, 0.70), 7), (tx, ty - 2, 8)]
        limb(c, q, TONGUE, mid=2.7, gain=2.4, shade=3, least=3)
        c.form(c.disc(tx, ty, 6.6, 5.0), TONGUE, mid=2.9, gain=2.4, shade=2, least=3)
        for (dx, dy) in ((-3, -2), (-2, -3), (-1, -2)): c.dot(tx + dx, ty + dy, 5)
    # the ground closes over what is under it
    if down > 1: bury(c, p, 3, 62.0)
    # her hands, nearest of all
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        X, Y, Z = hand
        sh, el, w = arm_of(hand, s)
        fore = lambda q, a=el, b=w, z=s: limb(q, [(*a, 19), (mix(a[0], b[0], 0.6), mix(a[1], b[1], 0.6), 16), (b[0] + z * 0.2, b[1] + 3.6, 13.5)], UMBER, mid=2.9, gain=2.6, shade=2)
        toad_hand(c, X, Y - Z + p.grip, s, up=Z > 14)
        if p.cuffs[n] >= 2: fore(c)
        else: cuff(c, X + s * 2.4, Y - Z - 8.5, 11.4, 10, p.cuffs[n], arm=fore)
        for k, (a, b, q) in enumerate(((-6, -7, 1.9), (0, -4, 1.5), (-9, -1, 1.3), (4, -9, 1.2))):                   # warts along her arm
            c.dot(el[0] - s * a, el[1] + b, 4.6); c.dot(el[0] - s * a + 1, el[1] + b + 1, 1.2)
    c.space = [(-46, 47, -26, 0, 0, 30)]
    return c.done()


BOUND = dict(left=(-49, 4, 0), right=(49, 4, 0))
ASLEEP = dict(rise=0.0, eyes="off", light=0.75)


# ------------------------------------------------------------------------------------------------------------ 2  the salamander

ROSE = ramp("#3c1830", "#6c2e48", "#a65064", "#d67f80", "#f2b09e", "#ffd8c2", "#fff2e2")                  # her skin: pale, as what lives in caves is
GILL = ramp("#3f0f34", "#7c1c4c", "#bf3364", "#ec5f84", "#ff9bac", "#ffd2d4", "#fff2ee")
FINNY = ramp("#5a2a4c", "#8c4a68", "#c27a88", "#eeb0a8", "#ffdcc8", "#fff4e4")


def gill(c, pts, seed, dim, wide=8.5):
    """One of her gills: a feather as soft as fern, and light in its tip."""
    plume(c, pts, GILL, wide, seed, 3.0, stalk=5.4)
    x, y = pts[-1]
    m = c.disc(x, y, 3.4, 3.2)
    c.lay(m, 4.2 - np.hypot(c.x - x + 0.8, c.y - y + 0.8) * 0.6 - 3.0 * dim, GLOW, 1, edge=None, shine=dim < 0.5)
    c.dot(x - 1, y - 1, 5 - 3 * dim, GLOW, dim < 0.5)


def salamander_mask(c, hx, hy, p):
    """A broad low plate with a carved grin from side to side, two small deep eyes, and the lock on its brow."""
    if p.stage >= 3: return
    lit, G = p.eyes != "off", GLOW if p.eyes != "amber" else AMBER
    gone = c.x - hx > 2 + 3.4 * np.sin((c.y - hy) * 0.32) + 1.6 * np.sign(np.sin((c.y - hy) * 0.62)) if p.stage == 2 else None
    keep = np.ones((c.H, c.W), bool) if gone is None else ~gone
    P = lambda pts: c.shape(moved(mirrored(pts), hx, hy)) & keep
    for (x0, hi, w) in ((0, 13, 6), (15, 11, 5.4), (29, 8, 5)):              # a crest of points along its top
        for s in ((-1, 1) if x0 else (1,)):
            y0 = -46 + 0.006 * x0 * x0
            q = c.shape(moved([(x0 - w, y0 + 5), (x0 - w * 0.6, y0 - hi * 0.4), (x0 + x0 * 0.06, y0 - hi, "c"), (x0 + w * 0.6, y0 - hi * 0.4), (x0 + w, y0 + 5)], hx, hy, flip=s < 0)) & keep
            c.form(q, STONE, mid=4.0 - 0.6 * (s > 0) * (x0 > 0), gain=1.6, flat=0.6, shade=2, least=3)
    plate = P([(0, -48), (16, -47), (32, -44), (43, -35), (47, -23), (43, -12), (30, -4), (14, -0.5), (0, 0)])
    c.form(plate, STONE, mid=4.2, gain=1.9, flat=0.5, shade=4, dark=1.5, least=8)
    band = P([(0, -15), (16, -16.5), (31, -22), (41, -31, "c"), (42, -23), (32, -13.5), (16, -7.5), (0, -6.5)])
    c.lay(band, 0.4, STONE, 0, edge=None)
    for k in range(-6, 7):
        x = hx + k * 6.0
        y = hy - 15.6 - 0.0068 * (k * 6.0) ** 2
        t = c.shape([(x - 2.9, y - 1.6, "c"), (x + 2.9, y - 1.6, "c"), (x + 0.2, y + 5.6, "c")]) & band
        c.lay(t, np.where(c.x < x + 0.4, 5.4, 3.6) - (0.9 if k > 1 else 0), STONE, 0, edge=None)
        t = c.shape([(x + 3.0 - 2.7, y + 10.5, "c"), (x + 3.0 + 2.7, y + 10.5, "c"), (x + 3.0, y + 4.4, "c")]) & band
        c.lay(t, np.where(c.x < x + 3.2, 4.8, 3.0) - (0.9 if k > 1 else 0), STONE, 0, edge=None)
    for s in (-1, 1):
        x, y = hx + s * 29, hy - 32
        ring_ = c.shape(moved([(-10, 0), (-7, -7), (2, -8.5), (10, -4), (10, 4), (3, 8), (-6, 6.5)], x, y, flip=s < 0)) & keep
        c.form(ring_, STONE, mid=4.7, gain=2.0, shade=2, dark=1.2, flat=0.8, least=4)
        hole = c.shape(moved([(-6.5, 0), (-4, -4.4), (2, -5), (7, -2), (6.6, 3), (1, 5), (-4, 4)], x, y, flip=s < 0)) & keep
        c.lay(hole, 0, DARK, 0, edge=None)
        if lit:
            e = c.disc(x + s * 0.4, y + 0.6, 4.2, 3.6) & hole
            if p.eyes == "amber": e &= c.y > y - 1.6 - (c.x - x) * s * 0.4
            c.lay(e, 4.8 - 0.62 * np.hypot(c.x - x, c.y - y), G, 0, edge=None, shine=True)
            for d in (-1, 0, 1): c.dot(x + s * 0.4 + d, y + 0.6, 0, DARK)
    setting = c.shape(moved([(0, -45, "c"), (7, -36, "c"), (0, -26, "c"), (-7, -36, "c")], hx, hy)) & keep
    gem = c.shape(moved([(0, -42, "c"), (4.6, -36, "c"), (0, -29, "c"), (-4.6, -36, "c")], hx, hy)) & keep
    c.lay(setting, 1.0, STONE, 1, edge=None)
    c.lay(gem, np.where(c.x < hx, 4.4, 2.8) + np.where(c.y < hy - 36, 0.6, -0.7) - (0 if lit else 2.4), G if lit else GLOW, 0, edge=None, shine=lit)
    for s in (-1, 1):
        for d in range(3): c.dot(hx + s * (5 + d), hy - 20 + d * 0.5, 0.6)
    c.edge(plate, 0.0, 5.6)
    if p.stage >= 1:
        for pts in ([(4, -48), (9, -38), (4, -28), (11, -18), (8, -8), (12, 0)], [(-46, -28), (-36, -22), (-22, -26), (-12, -20), (-3, -24)], [(9, -20), (24, -24), (45, -18)]):
            crack(c, [(hx + a, hy + b) for a, b in pts], plate & keep)
    if p.stage == 2:
        e = plate & shifted(gone, -1, 0) & keep
        c.tone[e] = 5.4; c.ramp[e] = c.of(STONE); c.shine[e] = False
        for k in (1, 2): c.tone[shifted(plate & keep, k, 0) & ~keep & c.on] -= 1.2


def salamander(p, size=(230, 190), origin=(115, 142)):
    """A cave salamander grown old: pale, blind to nothing, with gills like fern and a cloak of moss and flowers down her back. She smiles without meaning to."""
    c = Canvas(*size, *origin)
    r = ease(p.rise)
    down = mix(34, 0, r) + p.sink * 44
    breath = np.sin(p.t * 1.7) * 0.9
    by, hx, hy = down - breath * 0.6, p.sway * 1.4, down + mix(3, 0, r) + p.bow * 8
    own, dim = p.stage >= 3, 1 - p.light
    sw = np.sin(p.t * 1.3)
    body = c.shape(moved(mirrored([(0, -80), (20, -77), (36, -64), (44, -46), (44, -26), (34, -8), (0, -2)]), 0, by))
    c.form(body, ROSE, mid=2.9, gain=2.2)
    for f in (False, True):                                               # hind feet
        s = -1 if f else 1
        limb(c, [(s * 38, by - 26, 17), (s * 54, by - 24, 13), (s * 60, by - 14, 9)], ROSE, mid=2.6, shade=2)
        for (dx, dy) in ((68, -14), (66, -8), (60, -5)): limb(c, [(s * 60, by - 14, 5.6), (s * dx, by + dy, 4)], ROSE, mid=2.8, shade=1, least=3)
    # moss, and what grows in it
    for k, (x, y, q) in enumerate(((-26, -76, 0.9), (20, -80, 0.85))): fern(c, x, by + y + 6, q, FROND, k + 5, 6, lift=-0.3, sway=sw)
    moss = leafy(c, c.shape(moved(mirrored([(0, -87), (20, -84), (38, -70), (48, -52), (49, -38), (41, -33), (30, -40), (0, -44)]), 0, by)), LEAFY, r=10, seed=6, mid=3.15)
    for (x, y, q, t, k) in ((-33, -66, 6, 4, 1), (8, -84, 8, 6, 2), (-10, -80, 6, 5, 3), (30, -70, 7, 5, 4), (42, -52, 4.5, 3, 5), (-43, -50, 4.5, 3, 6)): mushroom(c, x, by + y, q, t, "teal", 0.05 * np.sign(x), k + 20, dim=dim)
    for k, (x, y) in enumerate(((-22, -68), (0, -70), (20, -62), (-38, -56), (38, -60), (-14, -58), (-28, -52), (28, -52))):
        if k % 2 == 0 or p.bloom > 0.3 or own: blossom(c, x, by + y, [PINK, WHITE, VIOLET, GOLDY][k % 4], True)
    # gills, three a side, from behind the head
    for s in (-1, 1):
        for k, pts in enumerate(([(24, -40), (32, -60), (44, -76), (60, -86)], [(32, -34), (50, -48), (68, -56), (84, -58)], [(36, -24), (54, -30), (70, -30), (84, -24)])):
            q = [(hx + s * x, hy + y - (1.6 * sw * s * (i / 3))) for i, (x, y) in enumerate(pts)]
            gill(c, q, k + 3, dim)
    # arms from behind her head
    hands = [(p.left, -1), (p.right, 1)]
    def joints(hand, s):
        X, Y, Z = hand
        sh, w = (s * 26, by - 14), (X + s * 2, Y - Z - 8)
        return sh, ((sh[0] + w[0]) / 2 + s * 8, min((sh[1] + w[1]) / 2 - 2, sh[1] + 4) - Z * 0.1), w
    for hand, s in hands:
        if hand is None: continue
        sh, el, w = joints(hand, s)
        limb(c, [(*sh, 19), (*el, 16), (mix(el[0], w[0], 0.5), mix(el[1], w[1], 0.5), 13)], ROSE, mid=3.0, gain=2.4, shade=3)
    # her head: broad and flat, her mouth from one side of it to the other
    head = c.shape(moved(mirrored([(0, -46), (16, -46), (32, -42), (43, -33), (47, -22), (43, -9), (30, 0), (14, 3.5), (0, 4)]), hx, hy))
    c.form(head, ROSE, mid=3.6, gain=2.2, shade=3, dark=1.4, least=9)
    low = c.shape(moved(mirrored([(0, -9), (16, -10), (31, -15), (45, -26, "c"), (43, -8), (30, 1), (14, 4), (0, 4.5)]), hx, hy)) & head
    c.form(low, FINNY, mid=3.2, gain=1.8, shade=0, edge=None)
    c.edge(head, 0, 1.2)
    c.line([(hx - 45, hy - 28), (hx - 39, hy - 20), (hx - 26, hy - 13), (hx, hy - 9), (hx + 26, hy - 13), (hx + 39, hy - 20), (hx + 45, hy - 28)], tone=0.4)
    for s in (-1, 1):
        x, y = hx + s * 30, hy - 27
        if p.eyes in ("off", "shut"):
            for i in range(-4, 5): c.dot(x + i, y + 1.6 - 0.12 * i * i, 0.4)
        else:
            e = c.disc(x, y, 5.6, 5.4)
            c.lay(e, 0, DARK, 1, edge=None)
            for (dx, dy, t) in ((-2, -3, 5), (-1, -3, 5), (-2, -2, 5), (-1, -2, 5), (-3, -2, 5), (2, 2, 3), (1, 3, 3), (2, 3, 2)): c.dot(x + dx, y + dy, t, WHITE if t == 5 else GLOW, True)
        for (dx, dy) in ((-3, 0), (-1, 0), (1, 0), (3, 0), (-2, 1), (0, 1), (2, 1)): c.dot(hx + s * 34 + dx, hy - 17 + dy, 2.6, GILL)
        c.dot(hx + s * 4, hy - 20, 0.8); c.dot(hx + s * 5, hy - 20, 1.4)
        for (a, b) in ((14, -36), (20, -33), (9, -31), (24, -38), (16, -41)): c.dot(hx + s * a, hy + b, 2.2)
    if own or p.bloom > 0:
        for (x, y, b) in ((-10, -45, 0), (-3, -48, 1), (5, -47, 2), (12, -44, 1), (-17, -43, 2)): blossom(c, hx + x, hy + y, [PINK, WHITE, VIOLET][b], True)
    salamander_mask(c, hx, hy + 3, p)
    if down > 1: bury(c, p, 5, 70.0)
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        X, Y, Z = hand
        sh, el, w = joints(hand, s)
        fore = lambda q, a=el, b=w, z=s: limb(q, [(*a, 15), (mix(a[0], b[0], 0.6), mix(a[1], b[1], 0.6), 12.5), (b[0] + z * 0.2, b[1] + 3.6, 11)], ROSE, mid=3.1, gain=2.4, shade=2)
        way = [(-17, 4), (-7.5, 13.5), (5, 14.5), (16, 7)]
        m = c.disc(X, Y - Z, 9.4, 7.0)
        for (dx, dy) in way: m |= c.stroke([(X + s * dx * 0.2, Y - Z + dy * 0.1, 7.5), (X + s * dx * 0.7, Y - Z + dy * 0.7, 5.6), (X + s * dx, Y - Z + dy, 4.4)], None)
        c.form(m, ROSE if Z < 14 else FINNY, mid=3.6 if Z < 14 else 3.0, gain=2.2, shade=3, dark=1.3, least=4)
        if p.cuffs[n] >= 2: fore(c)
        else: cuff(c, X + s * 1.6, Y - Z - 7.5, 10, 9, p.cuffs[n], arm=fore)
    c.space = [(-42, 43, -26, 0, 0, 26)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 3  the sloth

FUR = ramp("#1f171c", "#3a2e30", "#5b4b45", "#80705d", "#a69678", "#ccc09a", "#ebe3c4")                  # her hair: grey-brown, bleached at its ends
FACE = ramp("#5a4438", "#94765a", "#c8ab82", "#ecd8ac", "#fbf0d2", "#fffdf0")
HORN = ramp("#3a2c30", "#6c5a50", "#a49278", "#d6c8a2", "#f4ecca", "#fffdee")


def sloth_face(c, hx, hy, mood):
    """Her own face: pale and round, a dark stripe running down and out from each eye, a wet nose, and a mouth that is always a smile."""
    f = c.shape(moved(mirrored([(0, -19), (10, -18), (18, -10), (20, 0), (16, 11), (8, 17), (0, 18.5)]), hx, hy))
    c.form(f, FACE, mid=3.2, gain=2.0, shade=2, dark=1.2, least=6)
    for s in (-1, 1):
        stripe = c.shape(moved([(4, -5), (9, -8), (14, -4), (19, 5), (17, 9), (12, 6), (6, 1)], hx, hy, flip=s < 0)) & f
        c.lay(stripe, 1.4 + (c.y < hy - 2) * 0.6, FUR, 0, edge=(0.6, 1.8))
        x, y = hx + s * 9, hy - 2.6
        if mood in ("shut", "off"):
            for i in range(-3, 4): c.dot(x + i, y + 1.2 - 0.14 * i * i, 5.4, FUR)
        elif mood == "happy":
            for i in range(-4, 5): c.dot(x + i, y - 1.6 + 0.20 * i * i, 5.6, FUR); c.dot(x + i, y - 0.6 + 0.20 * i * i, 0.4, FUR)
        else:
            e = c.disc(x, y, 4.0, 3.8)
            c.lay(e, 0, DARK, 0, edge=None)
            for (dx, dy, t) in ((-2, -2, 5), (-1, -2, 5), (-2, -1, 5), (-1, -1, 5)): c.dot(x + dx, y + dy, t, WHITE, True)
            c.dot(x + 1, y + 2, 3, GOLDY, True); c.dot(x + 2, y + 1, 2, GOLDY, True)
    nose = c.shape(moved(mirrored([(0, 1), (4, 1.4), (5, 4), (2.6, 6.6), (0, 7.2)]), hx, hy))
    c.form(nose, DARK, mid=1.4, gain=1.2, shade=1, least=2, edge=None)
    c.dot(hx - 2, hy + 2, 3, FUR); c.dot(hx - 1, hy + 2, 4, FUR)
    c.line([(hx, hy + 7), (hx, hy + 9.5)], tone=0.6, only=f)
    c.line([(hx - 11, hy + 7), (hx - 7, hy + 10.6), (hx, hy + 11), (hx + 7, hy + 10.6), (hx + 11, hy + 7)], tone=0.4, only=f)
    for s in (-1, 1): c.dot(hx + s * 12, hy + 6, 1.4)
    return f


def sloth_mask(c, hx, hy, p):
    """The stone face they gave her: round, staring, its stripes cut deep, and its mouth turned down."""
    if p.stage >= 3: return
    lit, G = p.eyes != "off", GLOW if p.eyes != "amber" else AMBER
    gone = c.x - hx > 1 + 3.0 * np.sin((c.y - hy) * 0.32) + 1.4 * np.sign(np.sin((c.y - hy) * 0.7)) if p.stage == 2 else None
    keep = np.ones((c.H, c.W), bool) if gone is None else ~gone
    P = lambda pts: c.shape(moved(mirrored(pts), hx, hy)) & keep
    for a in (-64, -38, -13, 13, 38, 64):                                  # rays round it, as a sun has
        x, y = np.sin(np.radians(a)), -np.cos(np.radians(a))
        q = c.solid(spline([(hx + x * 21 - y * -5, hy - 1 + y * 21 + x * -5), (hx + x * 34, hy - 1 + y * 33, "c"), (hx + x * 21 - y * 5, hy - 1 + y * 21 + x * 5)])) & keep
        c.form(q, STONE, mid=3.8 - 0.8 * (a > 0), gain=1.6, flat=0.6, shade=2, least=3)
    plate = P([(0, -27), (12, -25), (22, -15), (25.5, 0), (21, 14), (11, 23), (0, 25)])
    c.form(plate, STONE, mid=4.2, gain=2.0, flat=0.55, shade=4, dark=1.5, least=8)
    inner = P([(0, -21), (10, -19.5), (17, -11), (20, 0), (16, 11), (8, 18), (0, 19.5)])
    e = rim(inner) & plate
    c.tone[e] = 2.0
    c.tone[shifted(e, 1, 1) & plate & ~e] = 6.0
    for s in (-1, 1):                                                     # the stripes, sunk, and the eyes in them
        st = c.shape(moved([(3, -5), (9, -10), (16, -6), (20, 6), (17, 11), (12, 7), (5, 1.5)], hx, hy, flip=s < 0)) & keep
        c.lay(st, 1.2, STONE, 0, edge=None)
        c.tone[shifted(st, 0, 1) & plate & ~st] = 6.0
        x, y = hx + s * 10, hy - 3
        hole = c.disc(x, y, 5.2, 4.8) & keep
        c.lay(hole, 0, DARK, 0, edge=None)
        if lit:
            q = c.disc(x, y + 0.4, 4.0, 3.6) & hole
            if p.eyes == "amber": q &= c.y > y - 1.8 - (c.x - x) * s * 0.5
            c.lay(q, 4.8 - 0.66 * np.hypot(c.x - x, c.y - y), G, 0, edge=None, shine=True)
            c.dot(x, y + 0.4, 0, DARK); c.dot(x, y + 1.4, 0, DARK)
    n = P([(0, 0), (4, 1), (5, 4.6), (0, 7)])
    c.lay(n, np.where(c.x < hx, 5.4, 2.6), STONE, 1, edge=None)
    band = P([(0, 9), (7, 10), (12, 14.5, "c"), (7, 14), (0, 13.4)])
    c.lay(band, 0.4, STONE, 0, edge=None)
    for k in (-2, -1, 0, 1, 2): c.lay(c.shape([(hx + k * 4 - 1.5, hy + 9, "c"), (hx + k * 4 + 1.5, hy + 9, "c"), (hx + k * 4 + 1.2, hy + 12.6, "c"), (hx + k * 4 - 1.2, hy + 12.6, "c")]) & band, np.where(c.x < hx + k * 4 + 0.4, 5.4, 3.8), STONE, 0, edge=None)
    setting = c.shape(moved([(0, -24, "c"), (5.5, -17, "c"), (0, -9.5, "c"), (-5.5, -17, "c")], hx, hy)) & keep
    gem = c.shape(moved([(0, -22, "c"), (3.8, -17, "c"), (0, -11.6, "c"), (-3.8, -17, "c")], hx, hy)) & keep
    c.lay(setting, 1.0, STONE, 1, edge=None)
    c.lay(gem, np.where(c.x < hx, 4.4, 2.8) + np.where(c.y < hy - 17, 0.6, -0.7) - (0 if lit else 2.4), G if lit else GLOW, 0, edge=None, shine=lit)
    c.edge(plate, 0.0, 5.6)
    if p.stage >= 1:
        for pts in ([(3, -27), (7, -16), (2, -8), (6, 2), (3, 12), (6, 25)], [(-26, 2), (-17, 4), (-10, 0), (-2, 4)], [(6, 2), (15, 0), (26, 5)]):
            crack(c, [(hx + a, hy + b) for a, b in pts], plate & keep)
    if p.stage == 2:
        e = plate & shifted(gone, -1, 0) & keep
        c.tone[e] = 5.4; c.ramp[e] = c.of(STONE); c.shine[e] = False
        for k in (1, 2): c.tone[shifted(plate & keep, k, 0) & ~keep & c.on] -= 1.2


def claws(c, X, Y, s, dig=0.0, tones=HORN, long=17.0):
    """Three great hooks."""
    for k, (dx, a) in enumerate(((-7.5, -0.16), (0, 0.0), (7.5, 0.18))):
        L = long * (0.94 if k != 1 else 1.06) - dig
        pts = [(X + s * dx, Y - 1, 6.0), (X + s * (dx + a * 14) - s * 1.2, Y + L * 0.45, 5.2), (X + s * (dx + a * 24) - s * 0.4, Y + L * 0.80, 3.6), (X + s * (dx + a * 26) + s * 1.4, Y + L, 1.0)]
        limb(c, pts, tones, mid=3.2, gain=2.4, shade=2, dark=1.2, least=2, edge=(0.4, 2.2))


def sloth(p, size=(230, 190), origin=(115, 142)):
    """A ground sloth as old as the caves. Moss grows in a sloth's hair of itself; in hers a garden has. Her arms are longer than she is, and end in hooks."""
    c = Canvas(*size, *origin)
    r = ease(p.rise)
    down = mix(40, 0, r) + p.sink * 52
    breath = np.sin(p.t * 1.7) * 0.9
    by, hx, hy = down - breath * 0.6, p.sway * 1.4, down - 33 + mix(6, 0, r) + p.bow * 20
    own, dim = p.stage >= 3, 1 - p.light
    for k, (x, y, q) in enumerate(((-30, -84, 0.95), (31, -82, 0.85), (2, -92, 0.8))): fern(c, x + p.sway * 0.4, by + y + 6, q, FROND if k != 2 else DEEP, k + 8, 6, lift=-0.4, sway=np.sin(p.t * 1.1 + k))
    # her feet, drawn up beside her
    for s in (-1, 1):
        claws(c, s * 38, by - 4, s, 5, long=12)
        m = c.shape(moved([(22, -28), (36, -32), (50, -24), (52, -12), (44, -4), (28, -4)], 0, by, flip=s < 0))
        thatch(c, m, FUR, [by - 14, by - 3], seed=5 + s, mid=2.6, arch=3, point=6, wide=6, over=2, shade=1)
    body = c.shape(moved(mirrored([(0, -88), (20, -85), (38, -74), (49, -56), (51, -34), (42, -14), (24, -6), (0, -4)]), 0, by))
    thatch(c, body, FUR, [by - 44, by - 26, by - 8], seed=2, mid=3.1, arch=12, point=12, wide=9, over=6)
    moss = c.shape(moved(mirrored([(0, -91), (22, -88), (41, -76), (52, -58), (52, -46), (30, -52), (0, -54)]), 0, by))
    fringe(c, [(-51, by - 48), (-36, by - 50), (-18, by - 54), (0, by - 55), (18, by - 54), (36, by - 50), (51, by - 48)], LEAFY, long=11, every=6.0, seed=7, mid=2.8)
    leafy(c, moss, LEAFY, r=10, seed=12, mid=3.1)
    for (x, y, q, t, k) in ((-34, -70, 6.5, 5, 1), (36, -66, 6, 4, 2), (-14, -84, 8, 6, 3), (14, -86, 10, 8, 4), (0, -76, 4.5, 3, 5), (27, -79, 5, 4, 6), (-46, -54, 4.5, 3, 7), (46, -53, 4, 3, 8)): mushroom(c, x, by + y, q, t, "teal", 0.05 * np.sign(x), k + 40, dim=dim)
    for k, (x, y) in enumerate(((-24, -76), (24, -66), (-40, -62), (41, -60), (-26, -62), (8, -72), (-8, -68), (-4, -84), (36, -76))):
        if k % 3 == 0 or p.bloom > 0.3 or own: blossom(c, x, by + y, [PINK, WHITE, VIOLET, GOLDY][k % 4], True)
    hands = [(p.left, -1), (p.right, 1)]
    def joints(hand, s):
        X, Y, Z = hand
        sh, w = (s * 33, by - 52), (X + s * 1, Y - Z - 17)
        el = ((sh[0] + w[0]) / 2 + s * mix(16, 8, min(1, Z / 50)), (sh[1] + w[1]) / 2 - 5 - Z * 0.06)
        return sh, el, w
    # her head, in a ruff of hair
    ruff = c.shape(moved(mirrored([(0, -28), (14, -26), (24, -17), (27, -2), (24, 12), (14, 20), (0, 22)]), hx, hy))
    thatch(c, ruff, FUR, [hy - 4, hy + 12, hy + 22], seed=9, mid=3.6, vol=2.2, arch=10, point=9, wide=6.5, over=5, cx=hx, spread=0.8)
    sloth_face(c, hx, hy, "happy" if own and p.eyes == "soft" else "shut" if p.eyes in ("off", "shut") else "open")
    crown = c.shape(moved([(-19, -17), (-13, -26), (-2, -30), (10, -28), (19, -18), (12, -17), (4, -20), (-6, -20), (-13, -16)], hx, hy))
    leafy(c, crown, LEAFY, r=6, seed=4, mid=3.5, jag=2.0)
    if own or p.bloom > 0:
        for (x, y, b) in ((-14, -20, 0), (-7, -25, 1), (1, -27, 2), (9, -24, 0), (15, -19, 1)): blossom(c, hx + x, hy + y, [PINK, WHITE, VIOLET][b], True)
    sloth_mask(c, hx, hy, p)
    if down > 1: bury(c, p, 2, 62.0)
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        X, Y, Z = hand
        sh, el, w = joints(hand, s)
        cuff_back(c, X + s * 0.6, Y - Z - 13, 13, 10, p.cuffs[n])
        line, ws = limb_line([(*sh, 25), (*el, 25), (mix(el[0], w[0], 0.55), mix(el[1], w[1], 0.55), 21), (w[0], w[1] + 5, 17)])
        m = c.solid(limb_outline(line, ws))
        thatch(c, m, FUR, [mix(sh[1], el[1], 0.6) + 8, mix(el[1], w[1], 0.45) + 6, w[1] + 5], seed=12 + n, mid=3.4, vol=2.4, arch=0, point=12, wide=7.5, spread=0.25, over=4 if p.cuffs[n] < 2 else 9, cx=(el[0] + w[0]) / 2)
        cap = c.shape(moved([(-15, 0), (-12, -9), (-2, -14), (10, -12), (17, -5), (17, 3), (8, 5), (-4, 4)], sh[0] + s * 3, sh[1] - 3, flip=s < 0))
        fringe(c, [(sh[0] + s * 3 - 14, sh[1] + 0), (sh[0] + s * 4, sh[1] + 2), (sh[0] + s * 3 + 15, sh[1] + 0)], LEAFY, long=9, every=5.0, seed=41 + n, mid=2.8)
        leafy(c, cap, LEAFY, r=8, seed=14 + n, mid=3.2, jag=2.0, shade=1)
        claws(c, X, Y - Z - 5, s, p.grip * 4)
        paw = c.shape(moved([(-12, -7), (-6, -12), (6, -12), (12, -7), (12, 2), (0, 5), (-12, 2)], X, Y - Z - 5))
        thatch(c, paw, FUR, [Y - Z + 1], seed=51 + n, mid=3.0, arch=2, point=5, wide=5, over=2, shade=2)
        cuff_front(c, X + s * 0.6, Y - Z - 13, 13, 10, p.cuffs[n])
    c.space = [(-46, 47, -26, 0, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 4  the mole

VELVET = ramp("#141022", "#241d3a", "#382e56", "#544a7a", "#7a71a4", "#a9a2cc", "#d9d5ee")                # her coat: dark violet, with a sheen
PAW = ramp("#4a1c34", "#83384c", "#c0635f", "#e8967c", "#fbc6a4", "#ffe8d0")


def star(c, x, y, r, dim=0.0, t=0.0, kind=GILL, n=11):
    """Her nose: a star of soft fingers round two nostrils, a light in the end of each."""
    ends = []
    for k in range(2 * n):
        a = -np.pi / 2 + (k + 0.5) / (2 * n) * 2 * np.pi
        w = np.sin(t * 2.2 + k * 1.7) * 0.05
        q = r * (1.0 if k % 2 == 0 else 0.80) * (0.92 + 0.16 * h(k, 3, 7))
        ends.append((k % 2 == 0, x + np.cos(a + w) * q, y + np.sin(a + w) * q * 0.92, a, k))
    for (far, ex, ey, a, k) in sorted(ends, key=lambda e: (not e[0], e[2])):
        m = c.stroke([(x + np.cos(a) * r * 0.22, y + np.sin(a) * r * 0.2, 2.6), (x + (ex - x) * 0.6, y + (ey - y) * 0.6, 3.0), (ex, ey, 3.4)], None)
        c.lay(m, 3.0 + 0.9 * (np.sin(a) < 0) - 0.6 * (np.cos(a) > 0) + (0.4 if far else 1.0) - np.hypot(c.x - x, c.y - y) / r * 0.2, kind, 1, 1.0, edge=(1.2, 2.8))
        if dim < 0.6:
            c.dot(ex, ey, 4.2 - dim * 3, GLOW, True); c.dot(ex - np.sign(np.cos(a)) * 0, ey - 1, 5 - dim * 3, GLOW, True)
    m = c.disc(x, y, r * 0.40, r * 0.38)
    c.form(m, kind, mid=3.6, gain=2.0, shade=2, least=3)
    for s in (-1, 1): c.lay(c.disc(x + s * r * 0.17, y + 0.4, 1.3, 1.7), 0, DARK, 0, edge=None)


def mole_mask(c, hx, hy, p):
    """A pointed helm of stone, cut round with one long groove like a drill, small eyes high in it: it leaves her only her nose."""
    if p.stage >= 3: return
    lit, G = p.eyes != "off", GLOW if p.eyes != "amber" else AMBER
    gone = c.x - hx > 1 + 3.0 * np.sin((c.y - hy) * 0.30) + 1.5 * np.sign(np.sin((c.y - hy) * 0.6)) if p.stage == 2 else None
    keep = np.ones((c.H, c.W), bool) if gone is None else ~gone
    P = lambda pts: c.shape(moved(mirrored(pts), hx, hy)) & keep
    for s in (-1, 1):                                                     # two swept horns, like the ears she has not
        q = c.shape(moved([(17, -52), (24, -62), (35, -72), (45, -76, "c"), (42, -62), (34, -50), (26, -43)], hx, hy, flip=s < 0)) & keep
        c.form(q, STONE, mid=3.8 - 0.5 * (s > 0), gain=2.0, flat=0.7, shade=3, least=4)
        for d in (0.3, 0.6): c.line([(hx + s * (20 + 22 * d), hy - 57 - 16 * d), (hx + s * (27 + 16 * d), hy - 46 - 14 * d)], by=-1.4, only=q)
    plate = P([(0, -62), (14, -60), (26, -52), (31, -40), (28, -27), (19, -16), (11, -9), (0, -7)])
    c.form(plate, STONE, mid=4.2, gain=2.2, flat=0.7, shade=4, dark=1.5, least=8)
    for k, (y, w) in enumerate(((-24, 25), (-17, 19), (-11.5, 13))):          # the groove, going round
        pts = [(hx - w, hy + y - 4), (hx - w * 0.4, hy + y + 1), (hx + w * 0.3, hy + y + 0.6), (hx + w, hy + y - 6)]
        m = c.line(pts, tone=1.0, only=plate)
        c.tone[shifted(m, 0, 1) & plate & ~m] = 5.8
    for s in (-1, 1):
        x, y = hx + s * 16, hy - 40
        ring_ = c.shape(moved([(-9, 2), (-7, -5), (0, -8), (8, -6), (11, 0), (7, 6), (-3, 7)], x, y, flip=s < 0)) & keep
        c.form(ring_, STONE, mid=4.6, gain=2.2, shade=2, dark=1.2, flat=0.8, least=4)
        hole = c.shape(moved([(-6, 2), (-4, -3), (1, -5), (6, -3.6), (7.4, 0.4), (4, 4), (-2, 5)], x, y, flip=s < 0)) & keep
        c.lay(hole, 0, DARK, 0, edge=None)
        if lit:
            e = c.disc(x + s * 0.8, y + 0.4, 4.2, 3.4) & hole
            if p.eyes == "amber": e &= c.y > y - 1.4 - (c.x - x) * s * 0.5
            c.lay(e, 4.8 - 0.66 * np.hypot(c.x - x - s * 0.8, c.y - y - 0.4), G, 0, edge=None, shine=True)
    setting, gem = c.shape(moved([(0, -58, "c"), (6, -49, "c"), (0, -39, "c"), (-6, -49, "c")], hx, hy)) & keep, c.shape(moved([(0, -55.4, "c"), (4.2, -49, "c"), (0, -42, "c"), (-4.2, -49, "c")], hx, hy)) & keep
    c.lay(setting, 1.0, STONE, 1, edge=None)
    c.lay(gem, np.where(c.x < hx, 4.4, 2.8) + np.where(c.y < hy - 49, 0.6, -0.7) - (0 if lit else 2.4), G if lit else GLOW, 0, edge=None, shine=lit)
    c.edge(plate, 0.0, 5.6)
    if p.stage >= 1:
        for pts in ([(3, -62), (7, -50), (3, -42), (8, -32), (4, -20), (7, -9)], [(-30, -36), (-20, -31), (-10, -34), (-2, -30)], [(8, -32), (18, -28), (28, -30)]):
            crack(c, [(hx + a, hy + b) for a, b in pts], plate & keep)
    if p.stage == 2:
        e = plate & shifted(gone, -1, 0) & keep
        c.tone[e] = 5.4; c.ramp[e] = c.of(STONE); c.shine[e] = False
        for k in (1, 2): c.tone[shifted(plate & keep, k, 0) & ~keep & c.on] -= 1.2


def spade(c, X, Y, s, dig=0.0, up=False):
    """A digging hand, as broad as a door: five thick claws along its edge."""
    for k in range(5):
        a = -0.62 + k * 0.33
        bx, by = X + s * (-9 + k * 4.8), Y + 5 - 0.6 * (k - 2) ** 2
        L = (13.5 - 1.3 * abs(k - 2)) - dig
        limb(c, [(bx, by, 6.0), (bx + s * np.sin(a) * L * 0.6, by + L * 0.55, 5.0), (bx + s * np.sin(a) * L * 0.95, by + L, 1.2)], HORN, mid=3.4, gain=2.4, shade=2, least=2, edge=(0.4, 2.2))
    m = c.shape(moved([(-15, 0), (-12, -9), (-3, -12), (8, -11), (15, -4), (15, 3), (9, 8), (0, 9.5), (-10, 7)], X, Y, flip=s < 0))
    c.form(m, PAW, mid=2.9 if not up else 3.3, gain=2.4, shade=2, dark=1.2, least=5)
    for k in range(4):
        x = X + s * (-6.6 + k * 4.8)
        c.line([(x, Y + 3), (x + s * (k - 1.5) * 0.4, Y + 8)], by=-1.2, only=m)


def mole(p, size=(230, 190), origin=(115, 142)):
    """A star-nosed mole as large as a house. She has no use for eyes: all she knows of the world comes in through the star, and light tastes sweet to it."""
    c = Canvas(*size, *origin)
    r = ease(p.rise)
    down = mix(40, 0, r) + p.sink * 54
    breath = np.sin(p.t * 1.7) * 0.9
    by, hx, hy = down - breath * 0.6, p.sway * 1.5, down + mix(4, 0, r) + p.bow * 9
    own, dim = p.stage >= 3, 1 - p.light
    for s in (-1, 1):                                                     # hind feet
        for k in range(3): limb(c, [(s * (42 + k * 5), by - 6, 5), (s * (46 + k * 7), by + 1, 3.4)], PAW, mid=2.6, shade=1, least=2)
    for k, (x, y, q) in enumerate(((-28, -82, 0.9), (30, -80, 0.85), (-4, -89, 0.75))): fern(c, x + p.sway * 0.4, by + y + 6, q, FROND if k != 2 else DEEP, k + 14, 6, lift=-0.4, sway=np.sin(p.t * 1.1 + k))
    body = c.shape(moved(mirrored([(0, -86), (20, -83), (38, -72), (50, -52), (52, -30), (44, -11), (26, -3), (0, -1)]), 0, by))
    c.form(body, VELVET, mid=2.6, gain=2.6, least=9)
    sh = body & (c.lit(body) > 0.55) & (field(c.x / 2.0 + 60, c.y / 9.0 + 60, 1.0, 5) > 0.66)
    c.tone[sh] += 0.8                                                     # the nap of it
    moss = c.shape(moved(mirrored([(0, -91), (22, -88), (42, -76), (54, -56), (54, -42), (44, -40), (28, -50), (0, -56)]), 0, by))
    fringe(c, [(-48, by - 42), (-30, by - 49), (-14, by - 54), (14, by - 54), (30, by - 49), (48, by - 42)], LEAFY, long=8, every=5.4, seed=17, mid=2.7)
    leafy(c, moss, LEAFY, r=10, seed=15, mid=3.05)
    for (x, y, q, t, k) in ((-36, -68, 6.5, 5, 1), (38, -66, 6, 4, 2), (12, -85, 9.5, 8, 3), (-16, -82, 7, 5, 4), (28, -78, 5, 4, 5), (-48, -52, 4, 3, 6), (48, -50, 4.4, 3, 7), (-2, -72, 4.2, 3, 8)): mushroom(c, x, by + y, q, t, "teal", 0.05 * np.sign(x), k + 60, dim=dim)
    for k, (x, y) in enumerate(((-26, -76), (22, -68), (-42, -60), (42, -58), (-22, -64), (4, -76), (30, -62), (-8, -88))):
        if k % 3 == 1 or p.bloom > 0.3 or own: blossom(c, x, by + y, [PINK, WHITE, VIOLET, GOLDY][k % 4], True)
    hands = [(p.left, -1), (p.right, 1)]
    def joints(hand, s):
        X, Y, Z = hand
        sh_, w = (s * 30, by - 26), (X - s * 2, Y - Z - 10)
        return sh_, ((sh_[0] + w[0]) / 2 + s * 7, (sh_[1] + w[1]) / 2 - 4 - Z * 0.08), w
    for hand, s in hands:
        if hand is None: continue
        a, el, w = joints(hand, s)
        limb(c, [(*a, 25), (*el, 22), (mix(el[0], w[0], 0.5), mix(el[1], w[1], 0.5), 19)], VELVET, mid=2.9, gain=2.6, shade=3)
    # her head: a wedge, all of it leading to her nose
    head = c.shape(moved(mirrored([(0, -58), (15, -56), (27, -48), (31, -36), (27, -23), (18, -12), (11, -5), (0, -3)]), hx, hy))
    c.form(head, VELVET, mid=3.3, gain=2.6, shade=4, dark=1.5, least=9)
    for s in (-1, 1):                                                     # cheeks, where her coat is palest
        q = c.shape(moved([(8, -36), (17, -40), (26, -34), (25, -22), (16, -14), (9, -20)], hx, hy, flip=s < 0)) & head
        c.tone[q & ~rim(head)] += 0.9
    muzzle = c.shape(moved(mirrored([(0, -27), (8, -26), (14, -18), (13, -8), (8, -2), (0, 0)]), hx, hy)) & head
    c.form(muzzle, VELVET, mid=4.3, gain=2.0, shade=1, dark=0.8, edge=(2.0, 4.6), least=5)
    for s in (-1, 1):
        for (a, b) in ((7, -18), (9, -14), (5, -14), (8, -10)): c.dot(hx + s * a, hy + b, 2.2, VELVET)
    c.edge(head, 0, 1.2)
    for s in (-1, 1):
        x, y = hx + s * 17, hy - 30
        if own and p.eyes == "soft":
            for i in range(-5, 6): c.dot(x + i, y - 2.4 + 0.17 * i * i, 0.0, VELVET); c.dot(x + i, y - 1.4 + 0.17 * i * i, 0.4, VELVET)
        elif p.eyes in ("off", "shut"):
            for i in range(-3, 4): c.dot(x + i, y + 1.0 - 0.13 * i * i, 0.2, VELVET)
        else:
            c.lay(c.disc(x, y, 3.8, 3.6), 0, DARK, 0, edge=None)
            for (dx, dy) in ((-2, -2), (-1, -2), (-2, -1), (-1, -1)): c.dot(x + dx, y + dy, 4, WHITE, True)
        for d in range(3): c.line([(hx + s * 11, hy - 15 + d * 3), (hx + s * (23 + d * 1.5), hy - 21 + d * 6)], tone=5.0, tones=VELVET, only=c.on)
        for (dx, dy) in ((-3, 0), (-1, 0), (1, 0), (3, 0), (-2, 1), (0, 1), (2, 1)): c.dot(hx + s * 20 + dx, hy - 22 + dy, 2.2, PAW)
    if own or p.bloom > 0:
        for (x, y, b) in ((-13, -55, 0), (-6, -59, 1), (2, -60, 2), (10, -57, 0), (17, -53, 1)): blossom(c, hx + x, hy + y, [PINK, WHITE, VIOLET][b], True)
    mole_mask(c, hx, hy, p)
    star(c, hx, hy - 3, 14.5, dim, p.t)
    if down > 1: bury(c, p, 4, 62.0)
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        X, Y, Z = hand
        a, el, w = joints(hand, s)
        cuff_back(c, X - s * 1.4, Y - Z - 12, 13, 10, p.cuffs[n])
        limb(c, [(*el, 21), (mix(el[0], w[0], 0.6), mix(el[1], w[1], 0.6), 19), (w[0], w[1] + 1, 17)], VELVET, mid=3.2, gain=2.6, shade=2)
        spade(c, X, Y - Z, s, p.grip * 4, Z > 14)
        cuff_front(c, X - s * 1.4, Y - Z - 12, 13, 10, p.cuffs[n])
    c.space = [(-46, 47, -26, 0, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 5  the stag

HIDE = ramp("#1f1418", "#3a2428", "#5c3a34", "#835640", "#ac7a52", "#d4a876", "#f2d8ac")
ANTLER = ramp("#2e1a1c", "#57342a", "#8a5a38", "#b98a50", "#dfb878", "#f6dfae", "#fff6dc")


def antler(c, hx, hy, s, dim, t):
    """One side of her crown: a great bough sweeping out and up, four tines on it, moss in its forks, caps where a stag has points."""
    sw = np.sin(t * 1.1) * 0.6
    main = [(hx + s * 7, hy - 70, 8.5), (hx + s * 19, hy - 80, 7.6), (hx + s * 35, hy - 84, 6.6), (hx + s * 51, hy - 94 + sw, 5.4), (hx + s * 60, hy - 110 + sw, 4.2), (hx + s * 60, hy - 126 + sw, 1.6)]
    tines = [[(hx + s * 17, hy - 79, 6), (hx + s * 16, hy - 92, 4.6), (hx + s * 22, hy - 106, 1.6)], [(hx + s * 33, hy - 84, 6), (hx + s * 34, hy - 100, 4.8), (hx + s * 41, hy - 117 + sw, 1.6)],
             [(hx + s * 47, hy - 90, 5.4), (hx + s * 60, hy - 91, 4.4), (hx + s * 73, hy - 100 + sw, 1.6)], [(hx + s * 25, hy - 82, 5), (hx + s * 34, hy - 72, 4), (hx + s * 47, hy - 69, 1.6)]]
    for q in tines: bark(c, q, ANTLER, seed=int(q[0][0]) % 17 + 3, mid=3.0, gain=2.2, shade=2, dark=1.0, edge=(0.6, 2.0), grain=0.7)
    bark(c, main, ANTLER, seed=9 + s, mid=3.1, gain=2.2, shade=2, dark=1.0, edge=(0.6, 2.0), grain=0.8)
    for (x, y, w) in ((20, -83, 14), (41, -88, 15), (55, -100, 10)):
        cushion(c, hx + s * x, hy + y, w, 6, LEAFY, int(x))
    for (x0, y0, x1, y1, n, k) in ((13, -76, 27, -80, 11, 1), (34, -82, 48, -88, 14, 2), (52, -95, 60, -104, 9, 3)):
        fringe(c, [(hx + s * x0, hy + y0), (hx + s * (x0 + x1) / 2, hy + (y0 + y1) / 2 + 1), (hx + s * x1, hy + y1)], LEAFY, long=n, every=4.2, seed=k + (s > 0) * 5, mid=2.9, sway=np.sin(t * 1.2 + k) * 1.2)
    for (x, y, q, k) in ((22, -106, 5, 1), (41, -117, 6, 2), (60, -126, 7, 3), (73, -100, 5.4, 4), (47, -69, 4.2, 5)): mushroom(c, hx + s * x, hy + y + 2 + sw, q, 3, "teal", 0.1 * s, k + 80, dim=dim)


def stag_mask(c, hx, hy, p):
    """A long stone face, narrow as a blade, cut with one line down it, long shut-looking eyes, and rays round its brow."""
    if p.stage >= 3: return
    lit, G = p.eyes != "off", GLOW if p.eyes != "amber" else AMBER
    gone = c.x - hx > 1 + 2.6 * np.sin((c.y - hy) * 0.26) + 1.4 * np.sign(np.sin((c.y - hy) * 0.6)) if p.stage == 2 else None
    keep = np.ones((c.H, c.W), bool) if gone is None else ~gone
    P = lambda pts: c.shape(moved(mirrored(pts), hx, hy)) & keep
    for s in (-1, 1):                                                     # leaves of stone at its temples
        for k, (a, b, d, e) in enumerate(((15, -66, 31, -74), (17, -58, 35, -60), (17, -50, 32, -47))):
            q = c.shape(moved([(a, b - 4), ((a + d) / 2, (b + e) / 2 - 5), (d, e, "c"), ((a + d) / 2, (b + e) / 2 + 4), (a, b + 4)], hx, hy, flip=s < 0)) & keep
            c.form(q, STONE, mid=3.8 - 0.6 * (s > 0), gain=1.8, flat=0.6, shade=2, least=3)
            c.line([(hx + s * a, hy + b), (hx + s * (d - 3), hy + e)], by=-1.3, only=q)
    plate = P([(0, -80), (8, -77), (16, -68), (19.5, -56), (17, -43), (13, -30), (11.5, -17), (9, -8), (0, -5)])
    c.form(plate, STONE, mid=4.2, gain=2.3, flat=0.7, shade=4, dark=1.5, least=7)
    lf, rt = c.shape(moved([(0, -54, "c"), (-5, -44), (-6.5, -26), (-7, -12), (0, -8, "c")], hx, hy)) & keep, c.shape(moved([(0, -54, "c"), (5, -44), (6.5, -26), (7, -12), (0, -8, "c")], hx, hy)) & keep
    c.lay(lf, 5.5, STONE, 0, edge=None); c.lay(rt, 3.1, STONE, 0, edge=None)
    for s in (-1, 1):
        eye = c.shape(moved([(4, -46, "c"), (9, -53), (16, -57, "c"), (15, -49), (9, -45)], hx, hy, flip=s < 0)) & keep
        rim_ = cv2.dilate(eye.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
        c.lay(rim_ & plate & ~eye, np.where(c.y < hy - 50, 1.6, 6.0), STONE, 0, edge=None)
        c.lay(eye, 0, DARK, 0, edge=None)
        if lit:
            x, y = hx + s * 10, hy - 50.5
            q = c.shape(moved([(5.5, -47), (9.5, -52), (14.5, -55), (13, -49.4), (9, -46.6)], hx, hy, flip=s < 0)) & eye
            c.lay(q, 4.8 - 0.6 * np.hypot(c.x - x, c.y - y), G, 0, edge=None, shine=True)
        for k, n in enumerate((3, 5, 3)):
            for d in range(n): c.dot(hx + s * (9.4 - k * 0.8), hy - 38 + k * 8 + d, 3.2 if lit else 1.2, G if lit else STONE, lit)
        c.dot(hx + s * 4, hy - 13, 0.4); c.dot(hx + s * 5, hy - 13, 0.4); c.dot(hx + s * 5, hy - 12, 0.4)
    c.line([(hx - 6, hy - 8.5), (hx, hy - 7.5), (hx + 6, hy - 8.5)], tone=0.4, only=plate)
    setting, gem = c.shape(moved([(0, -76, "c"), (6, -66, "c"), (0, -55, "c"), (-6, -66, "c")], hx, hy)) & keep, c.shape(moved([(0, -73, "c"), (4, -66, "c"), (0, -58, "c"), (-4, -66, "c")], hx, hy)) & keep
    c.lay(setting, 1.0, STONE, 1, edge=None)
    c.lay(gem, np.where(c.x < hx, 4.4, 2.8) + np.where(c.y < hy - 66, 0.6, -0.7) - (0 if lit else 2.4), G if lit else GLOW, 0, edge=None, shine=lit)
    c.edge(plate, 0.0, 5.6)
    if p.stage >= 1:
        for pts in ([(3, -79), (7, -66), (2, -54), (6, -40), (3, -26), (6, -14), (4, -6)], [(-19, -56), (-12, -42), (-5, -40), (-2, -34)], [(6, -40), (12, -36), (16, -42)]):
            crack(c, [(hx + a, hy + b) for a, b in pts], plate & keep)
    if p.stage == 2:
        e = plate & shifted(gone, -1, 0) & keep
        c.tone[e] = 5.4; c.ramp[e] = c.of(STONE); c.shine[e] = False
        for k in (1, 2): c.tone[shifted(plate & keep, k, 0) & ~keep & c.on] -= 1.2


def hoof(c, X, Y, s, dig=0.0):
    """A cloven hoof, moss hanging over it."""
    for k in (-1, 1):
        q = c.shape(moved([(0.6, -9), (7, -9), (10, -1), (9, 4.5 - dig * 0.4), (1.2, 5.5 - dig * 0.4)], X, Y, flip=k < 0))
        c.form(q, HORN, mid=2.4, gain=2.4, shade=2, least=4)
    fringe(c, [(X - 10, Y - 10), (X, Y - 8.5), (X + 10, Y - 10)], LEAFY, long=6, every=4.4, seed=int(X) % 13, mid=3.0)


def stag(p, size=(230, 230), origin=(115, 176)):
    """A stag as old as the wood that grew over her. She wears it: a mane of leaf, a crown that has taken root in her brow, and lights in it."""
    c = Canvas(*size, *origin)
    r = ease(p.rise)
    down = mix(58, 0, r) + p.sink * 74
    breath = np.sin(p.t * 1.7) * 0.9
    by, hx, hy = down - breath * 0.6, p.sway * 1.5, down + mix(4, 0, r) + p.bow * 16 - 4
    own, dim = p.stage >= 3, 1 - p.light
    # her back behind her, all grown over
    back = c.shape(moved(mirrored([(0, -100), (16, -98), (32, -88), (42, -70), (44, -50), (38, -30), (0, -20)]), 0, by))
    c.form(back, HIDE, mid=2.2, gain=2.2, least=9)
    for k, (x, y, q) in enumerate(((-26, -94, 0.9), (27, -93, 0.85), (0, -102, 0.8))): fern(c, x, by + y + 6, q, FROND if k < 2 else DEEP, k + 24, 6, lift=-0.4, sway=np.sin(p.t + k))
    fringe(c, [(-43, by - 58), (-34, by - 62), (0, by - 66), (34, by - 62), (43, by - 58)], LEAFY, long=9, every=5.4, seed=27, mid=2.6)
    leafy(c, c.shape(moved(mirrored([(0, -106), (17, -104), (35, -93), (46, -74), (47, -58), (36, -60), (0, -66)]), 0, by)), LEAFY, r=10, seed=25, mid=2.9)
    for (x, y, q, t, k) in ((-36, -78, 5.5, 4, 1), (37, -76, 5, 4, 2), (-14, -100, 6.5, 5, 3), (15, -99, 6, 5, 4)): mushroom(c, x, by + y, q, t, "teal", 0.05 * np.sign(x), k + 90, dim=dim)
    hands = [(p.left, -1), (p.right, 1)]
    def joints(hand, s):
        X, Y, Z = hand
        a, w = (s * 23, by - 42), (X, Y - Z - 12)
        return a, ((a[0] + w[0]) / 2 + s * mix(5, 9, min(1, Z / 40)), (a[1] + w[1]) / 2 - 3 - Z * 0.10), w
    # her mane: rings of leaf round her face, the far ones first
    antler_first = [(-1), (1)]
    for s in antler_first: antler(c, hx, hy, s, dim, p.t)
    for s in (-1, 1):                                                     # ears
        leaf(c, hx + s * 12, hy - 66, hx + s * 41, hy - 77 + np.sin(p.t * 1.9 + s) * 0.8, 14, HIDE, bend=-3.4 * s, mid=3.4, gain=2.2, belly=0.40, shade=3)
        leaf(c, hx + s * 17, hy - 67, hx + s * 36, hy - 74, 6.4, BLUSH + [hexc("#f0b08a"), hexc("#ffd8b4")], bend=-1.6 * s, mid=2.2, gain=1.0, belly=0.4, shade=0, rib=False)
    # a cloak of great leaves, laid in rows from the hem up
    rows_ = ((9, 45, 2, 20, 9.5, 2.3), (8, 41, -14, 21, 10, 2.8), (7, 34, -30, 21, 10.5, 3.2), (6, 26, -45, 20, 10, 3.6))
    under = c.shape(moved(mirrored([(0, -60), (22, -56), (37, -40), (42, -20), (36, -4), (18, 4), (0, 6)]), hx * 0.6, by))
    c.lay(under, 1.0, LEAFY, 3, 1.2, edge=None)
    for k, (n, half, y, long_, wide_, mid_) in enumerate(rows_):
        xs_ = np.linspace(-1, 1, n)
        for q in sorted(range(n), key=lambda q: -abs(xs_[q])):
            u = xs_[q]
            x0, y0 = hx * 0.6 + u * half * 0.86, by + y - long_ + 5.5 * (1 - u * u) - 2
            leaf(c, x0, y0, x0 + u * 9 + np.sin(p.t * 1.2 + q + k) * 0.7, y0 + long_ * (1.02 - 0.10 * abs(u)), wide_, LEAFY, bend=-1.4 * u, mid=mid_, gain=2.0, lift=-0.5 * max(0, u), belly=0.52, seed=q + k * 9, shade=3, dark=1.4)
    leafy(c, c.shape(moved(mirrored([(0, -66), (14, -65), (27, -58), (29, -48), (18, -44), (0, -43)]), hx * 0.8, by)), LEAFY, r=8, seed=23, mid=3.5, jag=3.0)
    for k, (x, y) in enumerate(((-28, -36), (30, -34), (-20, -8), (21, -6), (-35, -18), (36, -16), (-1, 5), (-24, -52), (25, -52), (10, -2))):
        if k % 4 == 0 or p.bloom > 0.3 or own: blossom(c, hx * 0.6 + x, by + y, [PINK, WHITE, VIOLET, GOLDY][k % 4], True)
    # her face
    face = c.shape(moved(mirrored([(0, -79), (8, -77), (14.5, -69), (17, -58), (14.5, -47), (9.6, -36), (7.8, -24), (7.6, -14), (5.4, -7.6), (0, -6)]), hx, hy))
    c.form(face, HIDE, mid=3.7, gain=2.6, shade=4, dark=1.5, least=7)
    for s in (-1, 1):                                                     # pale round the eye and down the cheek
        q = c.shape(moved([(7, -61), (13, -63), (16, -56), (13, -47), (8, -47), (5, -54)], hx, hy, flip=s < 0)) & face
        c.tone[q & ~rim(face)] += 0.9
    blaze = c.shape(moved(mirrored([(0, -70), (2.2, -62), (2.0, -44), (3.6, -28), (6.2, -17), (4.6, -9), (0, -8)]), hx, hy)) & face
    c.form(blaze, BELLY, mid=3.8, gain=1.4, shade=0, edge=None, least=5)
    nose = c.shape(moved(mirrored([(0, -15.4), (4.4, -15), (5.6, -12), (3.4, -8.6), (0, -8)]), hx, hy)) & face
    c.form(nose, DARK, mid=1.6, gain=1.2, shade=0, edge=None, least=2)
    c.dot(hx - 2, hy - 14, 4, VELVET); c.dot(hx - 1, hy - 14, 5, VELVET)
    for s in (-1, 1):
        x, y = hx + s * 11.5, hy - 54
        if p.eyes in ("off", "shut"):
            for i in range(-4, 5): c.dot(x + i, y + 1.6 - 0.10 * i * i, 0.4)
        else:
            e = c.shape(moved([(-4.6, 1.4), (-3, -3), (1.5, -4.6), (4.6, -1.6), (4, 2.6), (0, 4.4), (-3.4, 3.6)], x, y, flip=s < 0))
            c.lay(e, 0, DARK, 0, edge=None)
            q = e & (c.y > y + 0.8) & ~rim(e)
            c.lay(q, 2.0 + (c.y > y + 2) * 1.0, GOLDEYE, 0, edge=None)
            for (dx, dy) in ((-2, -3), (-1, -3), (-2, -2), (-1, -2), (0, -2)): c.dot(x + dx, y + dy, 4, WHITE, True)
            for i in range(-3, 4): c.dot(x + s * i, y + 5.4 - 0.12 * (i + 0.5) ** 2, 5.6, HIDE)
            for (dx, dy) in ((5, -3), (6, -4)): c.dot(x + s * dx, y + dy, 0.4, HIDE)
        if own:
            for (a, b) in ((8, -40), (11, -43), (7, -34)): c.dot(hx + s * a, hy + b, 5.8, HIDE)
    tuft = c.shape(moved([(-11, -74), (-5, -83), (4, -84), (12, -75), (5, -68), (0, -62), (-5, -68)], hx, hy))
    leafy(c, tuft, LEAFY, r=5, seed=28, mid=3.7, jag=2.2)
    if own or p.bloom > 0:
        for (x, y, b) in ((-9, -76, 0), (-3, -80, 1), (4, -81, 2), (10, -76, 0)): blossom(c, hx + x, hy + y, [PINK, WHITE, VIOLET][b], True)
    stag_mask(c, hx, hy, p)
    if down > 1: bury(c, p, 8, 62.0)
    for n, (hand, s) in enumerate(hands):
        if hand is None: continue
        X, Y, Z = hand
        a, el, w = joints(hand, s)
        cuff_back(c, X, Y - Z - 14, 10.5, 9, p.cuffs[n])
        limb(c, [(a[0] + s * 9, a[1] + 10, 19), (*el, 16.5), (mix(el[0], w[0], 0.6), mix(el[1], w[1], 0.6), 13), (w[0], w[1] + 3, 12)], HIDE, mid=3.1, gain=2.6, shade=3)
        for q in (-1, 0, 1): leaf(c, a[0] + s * 9 + q * 6, a[1] - 2 + abs(q) * 2, a[0] + s * 10 + q * 10, a[1] + 21 - abs(q) * 2, 10.5, LEAFY, bend=0.8 * q, mid=3.3, gain=2.0, belly=0.5, seed=q + 5, shade=3, dark=1.4)
        hoof(c, X, Y - Z, s, p.grip * 4)
        cuff_front(c, X, Y - Z - 14, 10.5, 9, p.cuffs[n])
    c.space = [(-40, 41, -26, 0, 0, 30)]
    return c.done()
