# The donkey and its stall, carved as the great things of the tavern are (carve.py, tavern_looks.py). The owner, 25 December 2026: "for the outside donkey. Can we make that a little nicer looking and a tad smaller? Most animals in our game tend to be a tad smaller. So maybe try
# smaller, better shading/3d effect, and then show me the donkey stall again!", and of a first one with a roof of straw: "No roof on donkey shed please. just to keep it a bit simple!" So it is open to the sky: a low wall of boards behind, a rail at each side, and in it what a donkey
# wants and what the boy wants who sleeps there. Everything is told from one place, the middle of its open side: (x to the east, y to the south, z up), in pixels.
#
#   python3 -W ignore tools/mockups/stable.py out.png [times]        the stall by itself, the donkey with its head up and at its hay

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import carve as K  # noqa: E402
import tavern_looks as L  # noqa: E402
from block import field, specks  # noqa: E402
from kit import Sheet, hexc  # noqa: E402

TAU = 2 * np.pi; R = lambda s: K.ramp(s)
DRESS = dict(hide=R("43323e 5e4a50 7e6864 9d857a bba292 d6c1ae eddfce"), pale=R("8f786e ae988a ccb9a8 e2d3c2 f0e6d8 faf4ea fffdf6"), mane=R("2a1f2b 38292f 4b3a3c 604d4a 786259 927b6d ae9886"), hoof=R("1e1822 2a222a 3a3036 4e4244 645654 7e6e68 9a8a80"),
             rug=R("5c1a26 84252c ad3634 cf4c3c e46c4c f4966a fcc294"), hem=R("8c7258 b0966e d0b88a e6d4a8 f4e8c6 fcf6e0 fffdf4"), inner=R("7a4a4c 9a605c bc7c72 d89a8a ebb8a6 f6d4c4 fdeade"), brass=L.GOLD,
             hay=R("7a5a24 a07a2c c39c3a dfbc50 f0d470 fae89c fff6cc"), wood=R("3a2326 543230 74483a 966246 b67f56 d3a274 ecc79c"), oak=R("4a2f28 6a4531 8c6040 ab7d50 c79a66 dfba86 f3dab0"), cut=R("8a5c38 ab7a4c c79a66 dcb682 eccd9e f6e2be fcf2dc"),
             blanket=R("232448 30335e 414878 566294 7484b0 9cacca c8d4e4"), sack=R("5c4a3c 7c6650 9c8668 bca684 d6c4a2 eadcc0 f8f0dc"), carrot=R("8a3a16 b4501a d96a20 f0882e fbaa48 ffcc78 ffe8b0"), leafy=R("2a4a2e 3a663a 528644 72a650 98c264 c0da86 e4f0b8"),
             iron=R("24242e 34363f 4a4d57 666a74 868b94 aab0b6 d2d6d8"), water=R("1f4a5c 2a6474 3c828c 56a0a4 7cc0bc aadcd2 dcf4ea"))
EYES = dict(k="#2a1c2a", w="#fffaf0", n="#7a5c58", p="#e2d3c2"); WIDE = 112                                                          # what its eyes and its nostril are set in, by hand


# ------------------------------------------------------------------------------------------------------------ the donkey

def beast(bowed=0.0, breath=0.0, ear=0.0, tail=0.0, chew=0.0, shut=False):
    """The donkey, turned a little towards us, so that both its ears are seen: short legs, a round belly, a head as great as our people have. bowed: how far its head is down, from up to at its hay; ear: how far the near one is laid back; tail: which way it swings."""
    c = K.Carve(4); f = K.Frame((-1, -9, 0), K.turn(-26)); q = 0.35 * breath; mix = lambda a, b: tuple(np.asarray(a, float) * (1 - bowed) + np.asarray(b, float) * bowed); belly = lambda p, n, along: np.where((p[:, 2] < 8.4) & (n[:, 2] < 0.0), "pale", "hide")
    c.group(f, k=1.4)
    for x, y in ((-7.2, -3.2), (6.4, -3.0), (-6.2, 3.6), (7.2, 3.4)): c.limb((x, y, 7.4, 2.7), (x + 0.2, y, 2.6, 2.0), "hide", tone=0.25).limb((x + 0.3, y, 1.8, 2.0), (x + 0.6, y, 0.9, 2.3), "hoof")
    c.group(f, k=3.4).egg((-3.8, 0, 11.4 + q), (7.6, 6.6, 6.3), belly, tone=0.4).egg((4.6, 0, 11.8 + q), (6.6, 6.0, 6.2), belly, tone=0.4); c.group(f, k=0.3).egg((-0.6, 0, 17.2 + q), (8.6, 0.9, 0.8), "mane", tone=0.4)              # a dark line along its back
    c.group(f, k=0.5).bent((-10.8, 0.4, 13.6, 1.1), (-13.6, 0.8 + tail, 10.8, 1.0), (-13.8 - 0.3 * tail, 1.2 + 2.4 * tail, 6.6, 0.9), "hide", tone=-0.2); c.group(f, k=0.4).egg((-13.9 - 0.3 * tail, 1.4 + 2.8 * tail, 5.0), (1.7, 1.7, 2.6), "mane")
    rug = lambda p, n, along: np.where(np.abs(np.abs(p[:, 0] + 1.4) - 4.6) < 0.9, "hem", "rug"); c.group(f, k=0.4).egg((-1.4, 0, 11.9 + q), (8.8, 7.4, 6.9), rug, tone=0.1); c.block(-6.9, 4.1, -20, 20, 8.0, 40, rug, op=K.KEEP, k=0.4, soft=0.4)
    n0, n1, at = mix((7.4, 0, 13.8), (7.8, 0, 12.8)), mix((10.4, 0.8, 18.4), (12.6, 0.8, 12.6)), mix((12.2, 1.6, 21.6 + 0.5 * q), (15.2, 1.4, 10.8 + 0.4 * chew))
    c.group(f, k=2.4).limb((*n0, 5.0), (*n1, 4.2), "hide", tone=0.2); c.group(f, k=0.5).bent((n0[0] - 3.6, 0, n0[2] + 4.6, 1.3), ((n0[0] + n1[0]) / 2 - 3.9, 0.3, (n0[2] + n1[2]) / 2 + 4.7, 1.8), (n1[0] - 2.4, 0.7, n1[2] + 6.4, 1.7), "mane")
    h = K.Frame(f(at), f.A @ K.turn(-20)); a = np.radians(30 + 22 * bowed); fx, fz = np.cos(a), -np.sin(a); face = lambda p, n, along: np.where(p[:, 0] * fx + p[:, 2] * fz > 6.2, "pale", "hide")
    c.group(h, k=2.6).egg((0, 0, 0), (6.0, 5.7, 5.6), face, tone=0.55).limb((2.0 * fx, 0, 2.0 * fz, 4.4), (7.6 * fx, 0, 7.6 * fz, 3.5 + 0.12 * chew), face, tone=0.4)
    for s, lean in ((-1, 0.0), (1, ear)):                                                                                             # its ears, long and soft, pale within: the far one stands up, the near one lies back a little
        root = np.array((-1.6, s * 2.8, 4.0)); mid = np.array(mix((-1.6, -4.4, 9.2), (-3.0, -3.6, 8.6)) if s < 0 else mix((-4.2 - lean, 3.4 + 0.6 * lean, 9.0 - 1.6 * lean), (-5.2 - 0.6 * lean, 3.6, 7.8 - lean))); tip = np.array(mix((-1.4, -5.2, 15.0), (-5.0, -4.4, 13.6)) if s < 0 else mix((-7.4 - 1.8 * lean, 3.2 + 1.2 * lean, 13.8 - 4.6 * lean), (-9.6 - lean, 3.6 + lean, 11.0 - 2.6 * lean)))
        c.group(h, k=0.5).bent((*root, 1.5), (*mid, 2.5), (*tip, 0.6), lambda p, n, along: np.where(along > 0.88, "mane", "hide"), tone=0.35); fr = np.array((1.25, 0.55 if s > 0 else 0.1, 0.35)); c.group(h, k=0.2).bent((*(root + fr * 0.7), 0.5), (*(mid + fr * 1.05), 1.45), (*(root + (tip - root) * 0.80 + fr * 0.6), 0.35), "inner")
    c.group(h, k=0.4).bent((-1.6, 0, 5.2, 1.5), (1.8, 0.2, 6.4, 1.6), (4.6, 0.4, 3.6, 0.6), "mane", tone=0.3)
    if bowed < 0.5: c.group(f, k=0.2).egg((11.4, 1.8, 10.6), (1.7, 1.6, 1.8), "brass", tone=0.6)                                     # a bell under its chin
    s = K.seen(c, DRESS, 56, 26, 8, 44); s.glow = None
    def put(at, rows):
        x, y = int(np.floor(at[0])), int(np.floor(at[1] - at[2]))
        for j, row in enumerate(rows): [s.put(x + i, y + j, hexc(EYES[ch])) for i, ch in enumerate(row) if ch != "."]
    e = h(mix((3.0 * fx + 1.6, 4.6, 3.0 * fz + 1.6), (2.4 * fx + 1.0, 4.4, 2.4 * fz + 3.0))); put((e[0] - 1, e[1], e[2] + 1), ["...", "kk."] if shut else ["pp.", "wkp", "kkp", "kkp"]); put(h((7.6 * fx + 2.4, 1.6, 7.6 * fz + 0.8)), ["n"]); return s


def donkey(t=0.0, head="up"):
    """The donkey at a moment of a round: it breathes, swings its tail, now lays an ear back, now shuts its eyes; or eats."""
    tail = 0.9 * np.sin(TAU * 2 * t) * (1.0 if t < 0.5 else 0.25); ear = float(0.60 < t < 0.74); shut = 0.86 < t < 0.94
    return beast(0.0, 0.5 - 0.5 * np.cos(TAU * t), ear, tail, shut=shut) if head == "up" else beast(1.0, 0.0, float(0.30 < t < 0.42), 0.6 * np.sin(TAU * t), 0.5 + 0.5 * np.sin(TAU * 4 * t), shut)


def bows(v): """On the way from up to down."""; return beast(v)


# ------------------------------------------------------------------------------------------------------------ the stall

def straws(seed, much=1.5): return lambda p, n, along: much * (specks(np.floor(p[:, 0] * 0.9 + 90).astype(int), np.floor((p[:, 1] - p[:, 2]) * 0.5 + 90).astype(int), seed) - 0.5)


def boards(p, n, along): return np.where(np.mod(p[:, 0] + 92, 6.1) < 0.9, -1.2, 0.5 * (specks(np.floor((p[:, 0] + 92) / 6.1).astype(int), np.zeros(len(p), int), 4) - 0.5) + 0.7 * (field(p[:, 0] * 1.2 + 30, p[:, 2] * 0.28 + 30, 1.4, 6) - 0.5))


def back():
    """What stands at the back of it: a low wall of boards between posts with a rail along its top, a rack full of hay, two bales, and on the wall a horseshoe for luck."""
    c = K.Carve(7); a = 47.0; c.group(k=0.3).block(-a + 1, a - 1, -41.6, -38.4, 0, 17.0, "wood", tex=boards, soft=0.4, tone=0.75); c.group(k=0.4).block(-a - 0.6, a + 0.6, -42.6, -37.4, 17.0, 20.4, "oak", tone=0.15, soft=0.9, tex=L.grain)
    for x in (-a + 0.6, -15.4, 15.4, a - 0.6): c.group(k=0.3).block(x - 2.4, x + 2.4, -43.0, -36.8, 0, 22.4, "oak", soft=0.9); c.group(k=0.2).block(x - 1.9, x + 1.9, -42.4, -37.4, 22.0, 23.4, "cut", soft=0.8, tone=-0.5)
    c.group(k=1.6).egg((-30, -34.4, 14.2), (12.4, 3.8, 4.6), "hay", tex=straws(5), tone=-0.2).egg((-24, -33.4, 12.2), (6.0, 3.4, 4.0), "hay", tex=straws(8), tone=-0.2)
    c.group(k=0.3); [c.limb((x, -34.0, 5.0, 0.75), (x + 0.4, -30.4, 14.6, 0.75), "oak", tone=0.4) for x in np.linspace(-41, -19, 7)]; c.limb((-42.6, -30.6, 14.8, 1.05), (-17.4, -30.6, 14.8, 1.05), "oak", tone=0.5); c.limb((-42, -34.2, 5.0, 1.0), (-18, -34.2, 5.0, 1.0), "oak")
    for x0, x1, y1, z0, z1, w in ((20, 42, -25.6, 0, 9.4, 3), (22.5, 41.5, -27.0, 9.4, 17.6, 5)): c.group(k=0.5).block(x0, x1, -36.6, y1, z0, z1, "hay", soft=1.7, tone=-0.3, tex=straws(w, 1.7)); c.group(k=0.15); [c.block(x - 0.55, x + 0.55, -37.0, y1 + 0.45, z0, z1 + 0.35, "wood", soft=0.3, tone=0.6) for x in (x0 + (x1 - x0) * 0.27, x0 + (x1 - x0) * 0.73)]
    c.group(k=0.2).ring((-9.6, -36.0, 10.0), 2.4, 0.8, "iron", pitch=90, tone=1.6).block(-10.7, -8.5, -38, -34, 5.0, 9.2, "iron", op=K.CUT, k=0.1, soft=0.1)
    return K.seen(c, DRESS, WIDE, 50, 4, 46)


def side(way):
    """The rails at one side of it: -1 to the west, 1 to the east."""
    c = K.Carve(8); x = 46.0 * way; c.group(k=0.3); [c.limb((x, -36.5, z, 1.25), (x, -3.0, z, 1.25), "oak", tone=0.35) for z in (5.4, 10.8)]
    for y, h in ((-19.5, 12.6), (-2.6, 15.0)): c.group(k=0.3).block(x - 2.0, x + 2.0, y - 2.0, y + 1.8, 0, h, "oak", tone=0.1, soft=0.8).block(x - 1.5, x + 1.5, y - 1.5, y + 1.3, h - 1.0, h + 0.6, "cut", soft=0.6, tone=-0.5)
    return K.seen(c, DRESS, WIDE, 46, 4, 22)


def bed():
    """Where the stable boy sleeps: straw heaped by the rails, a blanket on it with its upper edge turned down, a sack for a pillow."""
    c = K.Carve(9); r = np.random.default_rng(4); c.group(k=1.6).block(-46, -22.6, -23.6, -4.2, 0, 3.0, "hay", soft=1.5, tex=straws(11, 1.8), tone=0.1); c.group(k=0.2)
    for _ in range(26): a = r.uniform(0, TAU); x, y = -34.3 + 12.4 * np.cos(a), -13.9 + 10.2 * np.sin(a); b = a + r.uniform(-0.9, 0.9); c.limb((x, y, 1.4, 0.75), (x + 3.0 * np.cos(b), y + 2.4 * np.sin(b), 0.7, 0.5), "hay", tone=r.uniform(-0.3, 0.9))
    of = lambda p, n, along: np.where((np.abs(p[:, 1] + 6.6) < 0.75) | (np.abs(p[:, 1] + 9.4) < 0.55), "sack", "blanket"); folds = lambda p, n, along: 0.55 * np.sin(p[:, 0] * 0.62 + 0.5 * np.sin(p[:, 1] * 0.5))
    c.group(k=0.6).block(-44.4, -24.2, -15.4, -3.4, 2.2, 5.6, of, soft=1.9, tex=folds, tone=-0.1); c.group(k=0.3).block(-44.8, -23.8, -17.4, -14.4, 3.0, 6.4, "sack", soft=1.3, tone=0.6); c.group(k=0.8).egg((-34.6, -20.2, 5.0), (6.4, 2.7, 2.3), "sack", tone=0.3); return K.seen(c, DRESS, WIDE, 40, 6, 16)


def heap(x=11, y=-3, wide=8.4):
    """Hay on the ground before the donkey, a straw here and there out of it."""
    c = K.Carve(10); r = np.random.default_rng(6); long = lambda p, n, along: 1.9 * (specks(np.floor((p[:, 0] * 0.8 + p[:, 1] * 0.5) * 0.55 + 90).astype(int), np.floor((p[:, 1] - p[:, 2] - p[:, 0] * 0.35) * 0.95 + 90).astype(int), 21) - 0.55)
    c.group(k=1.8).egg((x, y, 0.0), (wide, 4.6, 2.5), "hay", tex=long, tone=-0.45).egg((x - 1.2, y - 0.8, 1.4), (wide * 0.55, 2.8, 1.9), "hay", tex=long, tone=-0.25); c.group(k=0.15)
    for _ in range(34): a = r.uniform(0, TAU); d = r.uniform(0.25, 1.0); p0 = (x + wide * d * np.cos(a), y + 4.6 * d * np.sin(a), 0.4 + 2.2 * (1 - d)); b = a + r.uniform(-1.1, 1.1); c.limb((*p0, 0.65), (p0[0] + 3.4 * np.cos(b), p0[1] + 2.0 * np.sin(b), max(0.4, p0[2] + r.uniform(-0.9, 0.7)), 0.45), "hay", tone=r.uniform(-1.2, 0.6))
    return K.seen(c, DRESS, WIDE, 40, 8, 14)


def pail(x=37, y=-7):
    """A pail of carrots."""
    c = K.Carve(12); c.group(k=0.4).turned((x, y, 0), [(0, 3.6), (3.0, 4.2), (6.6, 4.9)], "wood", tone=0.4, tex=lambda p, n, along: np.where(np.mod(np.arctan2(p[:, 1], p[:, 0]) * 3.0 + 30, 1.0) < 0.2, -0.9, 0)); c.group(k=0.2).ring((x, y, 4.6), 4.75, 0.55, "iron", tone=0.8)
    for dx, dy, ex, ey, high in ((-2.2, -0.8, -3.6, -1.4, 10.4), (1.8, -1.4, 3.0, -2.4, 10.8), (0.2, 1.2, 0.4, 2.0, 9.8)): c.group(k=0.2).limb((x + dx * 0.5, y + dy * 0.5, 5.0, 1.0), (x + dx, y + dy, 8.6, 1.7), "carrot", tone=0.4); c.group(k=0.2).limb((x + dx, y + dy, 9.0, 0.8), (x + ex, y + ey, high + 1.8, 1.2), "leafy", tone=0.6)
    return K.seen(c, DRESS, WIDE, 40, 6, 20)


def trough():
    """A log hollowed out, on two blocks, water in it. By itself, from its own foot."""
    c = K.Carve(15); [c.group(k=0.3).block(a - 2.2, a + 2.2, -9.6, -0.8, 0, 3.2, "oak", tone=-0.4, soft=0.6) for a in (-10, 10)]
    c.group(k=0.6).limb((-13.4, -5.2, 6.4, 5.0), (13.4, -5.2, 6.4, 5.0), "wood", tex=L.bark, tone=0.5).block(-22, 22, -14, 4, 8.6, 20, "wood", op=K.CUT, k=0.3, soft=0.2); c.block(-12.4, 12.4, -8.6, -1.8, 5.6, 14, "cut", op=K.CUT, k=0.4, soft=1.3)
    c.group(k=0.2).block(-12.2, 12.2, -8.6, -1.8, 5.0, 7.4, "water", soft=0.3, tone=-0.1, tex=lambda p, n, along: 1.5 * (np.abs(np.sin(p[:, 0] * 0.34 + 1.3 * np.sin(p[:, 1] * 0.7))) > 0.93)); return K.seen(c, DRESS, 44, 18, 6, 14)


def bale():
    """A bale of hay, tied twice. By itself, from its own foot."""
    c = K.Carve(16); c.group(k=0.5).block(-12.4, 12.4, -12.4, -0.6, 0, 11.4, "hay", soft=2.0, tone=-0.35, tex=straws(31, 1.8)); c.group(k=0.15); [c.block(a - 0.6, a + 0.6, -12.9, -0.1, 0, 11.9, "wood", soft=0.3, tone=0.7) for a in (-6.2, 6.2)]; r = np.random.default_rng(3); c.group(k=0.15)
    for _ in range(16): a = r.uniform(-12, 12); s = r.choice((-1, 1)); c.limb((a, -0.8, r.uniform(0.5, 9), 0.6), (a + 2.4 * s, 0.6, r.uniform(0.3, 6), 0.4), "hay", tone=r.uniform(-0.6, 0.8))
    return K.seen(c, DRESS, 40, 20, 6, 16)


# ------------------------------------------------------------------------------------------------------------ what lies on the ground

SHADE = np.array([0.62, 0.62, 0.66]); BEAST = (-8, -9)                                                                                 # where the donkey stands


def strewn(g, x, y):
    """On the ground, the middle of its open side at (x, y): straw, thick by the walls and thin where one goes, and the shade of all that stands there."""
    r = np.random.default_rng(12); H, W = g.shape[:2]; hay = DRESS["hay"]
    for _ in range(430):
        u, v = r.uniform(-45, 45), r.uniform(-37, 1); thick = 0.22 + 0.75 * max(0, (abs(u) - 22) / 24) + 0.6 * max(0, (-v - 22) / 16) + 0.55 * (field(np.array([[u + 60]]), np.array([[v + 60]]), 9, 3)[0, 0] - 0.45)
        if r.random() > thick: continue
        a = r.choice((0.0, 0.0, 0.45, -0.45, 0.9, -0.9)); n = int(r.integers(3, 6)); tone = int(r.choice((2, 3, 3, 4, 5)))
        for q in range(n): g[y + int(round(v + q * np.sin(a) * 0.8)), x + int(round(u + q * np.cos(a)))] = hay[tone if q else max(1, tone - 1)]
    dark = np.zeros((H, W), bool)
    for s, dx, dy in ((back(), 0, 0), (side(-1), 0, 0), (side(1), 0, 0), (bed(), 0, 0), (heap(), 0, 0), (pail(), 0, 0), (beast(), *BEAST)):
        at = np.argwhere(s.cast) + [y + dy - s.oy, x + dx - s.ox]; at = at[(at[:, 0] >= 0) & (at[:, 0] < H) & (at[:, 1] >= 0) & (at[:, 1] < W)]; dark[at[:, 0], at[:, 1]] = True
    g[dark] *= SHADE


def scene(head="up"):
    """The stall by itself on trodden earth, for looking at."""
    W, H = 190, 104; r = np.random.default_rng(1); tones = lambda cs, p, h, w: np.array([hexc(c) for c in cs], float)[r.choice(len(cs), (h, w), p=p)]; g = tones(("#aaa634", "#bcb83a", "#98942c"), (0.5, 0.3, 0.2), H, W); x, y = 100, 84; g[y - 42:y + 4, x - 48:x + 48] = tones(("#74543e", "#7e5c44", "#684a38"), (0.6, 0.2, 0.2), 46, 96); strewn(g, x, y)
    for s, dx, dy in ((trough(), -68, 13), (bale(), 78, 6)): at = np.argwhere(s.cast) + [y + dy - s.oy, x + dx - s.ox]; at = at[(at[:, 0] < H) & (at[:, 1] < W)]; g[at[:, 0], at[:, 1]] *= SHADE
    for s, dx, dy in ((back(), 0, 0), (bed(), 0, 0), (donkey(0.0, head), *BEAST), (heap(), 0, 0), (pail(), 0, 0), (side(-1), 0, 0), (side(1), 0, 0), (trough(), -68, 13), (bale(), 78, 6)):
        for a, b in np.argwhere(s.on):
            if 0 <= a + y + dy - s.oy < H and 0 <= b + x + dx - s.ox < W: g[a + y + dy - s.oy, b + x + dx - s.ox] = s.rgb[a, b]
    return np.clip(g, 0, 255).astype(np.uint8)


if __name__ == "__main__":
    from PIL import Image
    z = int(sys.argv[2]) if len(sys.argv) > 2 else 5; a = np.concatenate([scene("up"), scene("down")], 1); Image.fromarray(a).resize((a.shape[1] * z, a.shape[0] * z), 0).save(sys.argv[1]); print(a.shape)
