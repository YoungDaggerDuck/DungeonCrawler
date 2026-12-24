# What stands before the tavern (24 December 2026; the owner: "Also a smaller outside area!"): the sign with the sleeping mole, lamps on posts, a fire to sit round, a long table under a string of lights, the stall a trader sets up while they are here, the donkey and the hens, pumpkins, a well. It is autumn there, always:
# the owner's own tree in amber, gold and russet, and leaves that come down.
#
#   python3 -W ignore tools/mockups/tavern_yard.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, F, Vox, bands, field, h, lumps, mix, ramp, specks, together, weave, wood  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
import solid as SO  # noqa: E402
import blossoms as B  # noqa: E402
from taproom import flames, AMBER, CRUST, FIELD, GLASS, MOSSY, OAK, PEWTER, RUSSETY, SLATE, SNOUT, bottle, jug, mug, stones  # noqa: E402
from tearoom import BRASS, CEDAR, CLAY, CREAM, FIRE, HONEY, INDIGO, IRON, LACQUER, LEAF, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, STONE, STRAW, TEAL, WALNUT, basket, candle, jar  # noqa: E402,F401

# rim, gap, shade, body, light, bright, glint
AMBERLEAF = ramp("#5e2a1a", "#8c421e", "#ba6124", "#dd8730", "#f3ac44", "#fdd06c", "#fff2ba")
GOLDLEAF = ramp("#5c3f18", "#89601e", "#b68728", "#d9ab38", "#efca54", "#fce48a", "#fffbd4")
RUSSETLEAF = ramp("#4e1f22", "#75302a", "#9c4330", "#c25e3a", "#de804a", "#f4a86c", "#ffd8a8")
OLIVE = ramp("#39401f", "#525a28", "#707834", "#929842", "#b5b856", "#d8d67e", "#f4f2ba")


def autumn(kind=0, seed=1):
    """The owner's tree, its leaves turned: amber, gold or russet; four of them, two on the cherry's trunks."""
    crown = (AMBERLEAF, GOLDLEAF, RUSSETLEAF, OLIVE)[kind % 4]; return B.ours(seed, crown, flowered=0) if seed % 2 else B.cherry(seed, "AC"[seed // 2 % 2], crown, flowered=0)


# ------------------------------------------------------------------------------------------------------------ the sign, and lamps

EMBLEM = [
    "................zz...",
    ".................z...",
    "............zz..zz...",
    ".............z.......",
    ".......RRR..zz.......",
    "......RRwRRR.........",
    "....wwRRRRwRM........",
    "....wMMMMMRRMM.......",
    "...MMLLMMMMMMMM......",
    "..MMLLMMMMMMkkMMM....",
    "..MMMMMMMMMMMMMMPP...",
    "..MMMMMMMMMMMMMMPp...",
    "..mMMMMMMMMPPPMM.....",
    "...mmMMMMmPPpPPp.....",
]
SIGN = dict(z="#ffe9a8", R="#c8463e", w="#fff2dc", M="#5c5268", L="#8a7f94", m="#3e3648", k="#241d2c", P="#f0a0a8", p="#c06c7c")


OLDBARK = ramp("#33222a", "#4a3132", "#65443d", "#835c4b", "#a2785e", "#c09876", "#dfbf9a")
CLUMPS = ((-2, 88, 0, 2), (-27, 76, 1, 4), (26, 77, 0, 1), (2, 72, 1, 3), (-38, 58, 0, 1), (38, 58, 2, 4), (-15, 58, 0, 4), (17, 56, 1, 2), (0, 46, 0, 3))                  # where each of the crowns lies in the great one: across, up, which colour, its seed


def court_tree():
    """The tree of the court, older than the house: a maple as broad as six tiles, its crown laid of the owner's own trees in amber and gold, clump over clump, on one stout trunk; a few boughs go up into its shade."""
    J = SO.join; W, H, ox, oy = 150, 150, 75, 134; o = Sheet(W, H, ox, oy)
    def skin(p):
        x, y, z = p; d = SO.limbs(p, [(0, -11, -2, 9.4), (0.6, -11, 6, 7.4), (0.2, -11.4, 18, 6.6), (-0.6, -12, 30, 7.0)], 3.0)
        for a, long, r in ((0.5, 15, 3.6), (1.5, 12, 3.4), (2.5, 15, 3.6), (3.5, 13, 3.0), (-0.6, 13, 3.0)): c, s_ = np.cos(a), np.sin(a); d = J(d, SO.limbs(p, [(4 * c, -11 + 3.2 * s_, 6.0, r), (0.6 * long * c, -11 + 0.5 * long * s_, 2.4, r * 0.8), (long * c, -11 + 0.8 * long * s_, 0.0, r * 0.45)], 1.4), 3.4)
        for q in ([(-1, -12, 26, 5.6), (-12, -12, 36, 4.4), (-28, -13, 46, 3.0)], [(1, -12, 26, 5.6), (13, -12, 35, 4.2), (29, -13, 45, 3.0)], [(0, -13, 30, 5.0), (-3, -14, 46, 3.6), (4, -14, 60, 2.6)]): d = J(d, SO.limbs(p, q, 2.0), 4.0)
        return d
    def bark(x, y, z, n): a = np.arctan2(y + 11, x); g = field(a * 7 + 60, z * 0.16 + 40, 1.7, 5); return np.where(g > 0.66, 0.8, 0) - np.where(g < 0.33, 1.1, 0)
    t = SO.seen(lambda x, y, z: skin((x, y, z)), 84, 40, 14, 66, OLDBARK, bark, base=1.0, close=1.3); a, c = np.nonzero(t.on); o.on[a - t.oy + oy, c - t.ox + ox] = True; o.rgb[a - t.oy + oy, c - t.ox + ox] = t.rgb[a, c]; b = o.on.copy(); leaf = np.zeros((H, W), bool); col = np.zeros((H, W, 3), F); sh = lambda m, dx, dy: np.roll(np.roll(m, dy, 0), dx, 1)
    for x, up, kind, seed in CLUMPS:
        q = autumn(kind, seed); green = (q.pal != 1) & q.on if hasattr(q, "pal") else q.on; ys, xs = np.nonzero(green); y0, x0, y1, x1 = ys.min(), xs.min(), ys.max() + 1, xs.max() + 1; m = np.zeros((H, W), bool); hh, ww = y1 - y0, x1 - x0; top, left = int(oy - up - hh / 2), int(ox + x - ww / 2); m[top:top + hh, left:left + ww] = green[y0:y1, x0:x1]; dark = np.zeros_like(m)
        for d in range(1, 4): dark |= sh(m, 0, d) | sh(m, 1, d) | sh(m, -1, d)
        e = dark & leaf & ~m; col[e] *= np.array([0.80, 0.66, 0.62]); z = np.zeros((H, W, 3), F); z[top:top + hh, left:left + ww] = q.rgb[y0:y1, x0:x1]; col[m] = z[m]; leaf |= m
    import cv2
    n, part = cv2.connectedComponents((~leaf).astype(np.uint8), connectivity=4)
    for k in range(1, n):
        m = part == k
        if m.sum() < 50: ring = np.logical_or.reduce([sh(m, a_, b_) for a_, b_ in ((0, 1), (0, -1), (1, 0), (-1, 0))]) & leaf; col[m] = np.median(col[ring], 0) * np.array([0.66, 0.52, 0.52]); leaf |= m
    Y_, X = np.mgrid[0:H, 0:W]; high = np.clip((oy - Y_ - 34) / 74.0, 0, 1); f = 0.80 + 0.24 * np.clip(high / 0.8, 0, 1) - 0.12 * np.clip((X - ox - 12) / 46.0, 0, 1); f = np.floor(f * 20 + 0.5) / 20; col *= np.stack([0.4 + 0.6 * f, f * 0.96 + 0.04 * high, f], -1); o.rgb[b & ~leaf & (Y_ < oy - 28)] *= 0.74; o.on |= leaf; o.rgb[leaf] = np.clip(col, 0, 255)[leaf]; o.leafy = leaf
    o.cast = np.zeros((H, W), bool); o.cast[:] = ((X - ox - 8) / 47.0) ** 2 + ((Y_ - oy - 2) / 13.0) ** 2 + 0.16 * (field(X, Y_, 5, 3) - 0.5) < 1; o.glow = None; return o


HUNG = ((-40, 42, 0), (-24, 33, 1), (22, 32, 2), (38, 41, 0), (6, 29, 1))                       # jars that hang under it: across, how far up, which


def sign(sway=0.0):
    """The sign of the Sleepy Mole, that hangs from an arm of iron on a post of oak, with a lamp over it."""
    v = Vox(58, 12, 62, front=6); v.add(v.box(-22, -17, -4, 1, 0, 50), OAK, tone=0.0, tex=lambda x, y, z, top: 0.8 * (specks(np.floor(x).astype(int), np.floor(z / 5).astype(int), 4) - 0.5)); v.add(v.box(-23, -16, -5, 2, 0, 4), FIELD, tone=0.0, tex=stones); v.add(v.box(-23, -16, -5, 2, 49, 51.4), OAK, tone=0.7); v.add(v.tube([(-20, -1.5, 45), (18, -1.5, 45)], 1.2), IRON, tone=0.8, soft=0.4); v.add(v.tube([(-19, -1.5, 34), (-10, -1.5, 44.6)], 0.9), IRON, tone=0.5); a = np.linspace(0, 1.5 * np.pi, 12); v.add(v.tube([(20 + 2.2 * np.cos(q), -1.5, 46.4 + 2.2 * np.sin(q)) for q in a], 0.7), IRON, tone=0.9)
    dx = sway * 1.2
    for x in (-8, 12): v.add(v.tube([(x, -1.5, 45), (x + dx * 0.4, -1.5, 40)], 0.55), IRON, tone=1.4)
    c = 2 + dx; m = (np.abs(v.X - c) < 14.4) & (np.abs(v.Y + 1.5) < 1.6) & (v.Z > 17.0 + 0.012 * (v.X - c) ** 2) & (v.Z < 40.4 + 1.6 * np.cos((v.X - c) / 5.2)); v.add(m, OAK, tone=0.5); i = (np.abs(v.X - c) < 12.6) & (np.abs(v.Y + 1.0) < 1.6) & (v.Z > 19.0 + 0.012 * (v.X - c) ** 2) & (v.Z < 38.4 + 1.6 * np.cos((v.X - c) / 5.2)); v.add(i, TEAL, tone=-0.6, tex=lambda x, y, z, top: 0.5 * (specks(np.floor(x).astype(int), np.floor(z / 3).astype(int), 8) - 0.5))
    s = v.sheet(); x0, y0 = int(round(c)) - 10, -38 - 1                                                          # the mole on it, painted
    for j, r in enumerate(EMBLEM):
        for k, ch in enumerate(r):
            if ch != ".": s.put(x0 + k, y0 + j, hexc(SIGN[ch]))
    return s


def lamp_post(lit=1.0, high=30):
    """A lantern of iron and amber glass on a post."""
    v = Vox(24, 12, high + 18, front=5); v.add(v.box(-1.8, 1.8, -3.6, 0, 0, high), OAK, tone=0.1); v.add(v.box(-3, 3, -5, 1.2, 0, 3), FIELD, tex=stones); z = high; v.add(v.box(-4.2, 4.2, -6, 2.4, z, z + 1.6), IRON, tone=0.8); v.add(v.box(-3.2, 3.2, -5, 1.4, z + 1.6, z + 9), PAPERLIT if lit else GLASS, shine=1 if lit else 0, tone=0.2 if lit else -0.8, tex=(lambda x, y, z_, top: 2.0 - 0.30 * np.hypot(x * 1.1, z_ - z - 4.4)) if lit else None)
    for x in (-3.8, 2.8):
        for y in (-5.4, 0.8): v.add(v.box(x, x + 1.0, y, y + 1.0, z + 1.6, z + 9.4), IRON, tone=0.6)
    v.add((np.abs(v.X) < 5.4 - 1.5 * (v.Z - z - 9)) & (np.abs(v.Y + 1.8) < 5.0 - 1.5 * (v.Z - z - 9)) & (v.Z > z + 9) & (v.Z < z + 12), IRON, tone=0.9); v.add(v.ball(0, -1.8, z + 12.6, 1.0), IRON, tone=1.4); return v.sheet()


def glass_light(k=0, lit=1.0):
    """A jar with a candle in it, that hangs on a string: the pixel it hangs from is its origin."""
    v = Vox(14, 6, 16, front=4); c = (AMBER, PAPERLIT, ORANGE)[k % 3]; v.add(v.turned(0, 0, [(1, 2.6), (3, 3.1), (7.4, 3.0), (8.4, 2.2)]), c if lit else GLASS, soft=0.7, flat=True, shine=1 if lit else 0, tone=0.0 if lit else -0.4, tex=(lambda x, y, z, top: 1.8 - 0.42 * np.hypot(x * 1.1, z - 4.0)) if lit else None); v.add(v.cyl(0, 0, 2.5, 8.4, 9.8), IRON, flat=True, tone=0.8); v.add(v.tube([(0, 0, 9.8), (0, 0, 12.6)], 0.5), IRON, tone=0.8); s = v.sheet(cast=False); s.oy = 0; s.cast = None
    if s.glow is not None: s.glow.oy = 0
    return s


# ------------------------------------------------------------------------------------------------------------ to sit and to warm oneself

def campfire(t=0.0):
    """A fire in a ring of stones, a kettle keeping warm beside it."""
    v = Vox(52, 34, 40, front=6)
    for k in range(13): a = k * 0.483; v.add(v.ball(12.6 * np.cos(a), -13 + 9.4 * np.sin(a), 1.6, 3.3, 2.6, 2.7 + 0.5 * h(k, 2)), FIELD, soft=1.0, tone=0.9 * (h(k, 3) - 0.5))
    v.add(v.cyl(0, -13, 10.6, 0, 0.8, ry=7.6), SLATE, tone=-0.8, tex=lambda x, y, z, top: 2.4 * np.exp(-((x / 6) ** 2) - ((y + 13) / 4) ** 2)); v.add(v.ball(0, -13, 1.0, 8, 4.4, 1.8), FIRE, shine=1, tone=-0.6, tex=lambda x, y, z, top: 2.6 * (field(x + 50, y + 50 + t * 1.4, 2.4, 5) - 0.45))
    for p, q in (((-8.4, -12, 1.8), (6, -8.4, 2.4)), ((8.6, -12, 1.8), (-5, -8.8, 4.6)), ((0.6, -6.8, 1.6), (0, -13, 5.0))): v.add(v.tube([p, q], 1.8), WALNUT, soft=0.8, tone=0.3, tex=lambda x, y, z, top: 1.6 * (specks(np.floor((x + 60) / 3).astype(int), np.floor((y + z) / 1.5).astype(int), 4) > 0.8)); v.add(v.ball(*q, 1.5, 1.3, 1.5), HONEY, tone=0.5)
    v.add(v.turned(18.4, -7.4, [(1.6, 2.6), (2.8, 4.0), (5.6, 3.8), (7.6, 2.4)]), IRON, soft=1.0, flat=True, tone=0.9); v.add(v.ball(18.4, -7.4, 8.4, 1.0), BRASS, tone=0.6); v.add(v.ball(18.4, -7.4, 0.6, 5.0, 3.6, 1.6), FIELD, soft=0.6, tone=0.4); v.add(v.tube([(14.6, -7.0, 4), (12.6, -6.4, 6.6)], 0.8), IRON, tone=1.0)
    s = v.sheet(); flames(s, 0, -15, t, CAMP); return s


CAMP = ((-5.4, 2.8, 9.0), (-1.8, 3.6, 16.0), (2.6, 3.4, 13.0), (5.8, 2.6, 8.0), (0.4, 3.0, 9.0))


def stump(k=0):
    """A block of a trunk to sit on."""
    v = Vox(24, 18, 14); v.add(v.cyl(0, -6, 6.4, 0, 7, ry=5.2), WALNUT, soft=0.8, flat=True, tone=0.5, tex=lambda x, y, z, top: np.where(top, 0, 0.9 * (specks(np.floor((np.arctan2(y + 6, x) + 4) * 5).astype(int), np.floor(z / 4).astype(int), 4 + k) - 0.5))); v.add(v.cyl(0, -6, 5.6, 6.6, 7.4, ry=4.5), HONEY, flat=True, tone=0.3, tex=lambda x, y, z, top: np.where(np.mod(np.hypot(x - 0.6, (y + 6) * 1.24), 2.2) < 0.7, -1.0, 0)); return v.sheet()


def leaf_heap(seed=0, w=34):
    """Leaves raked together: a soft mound of them, a few strayed to its foot."""
    s = Sheet(w + 14, 30, (w + 14) // 2, 25); H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, Y_ = xx - s.ox, yy - s.oy; rim = lambda x, y: (np.abs(x) / (w / 2.0)) ** 2.2 + (np.abs(y + 8.0) / 9.4) ** 2.2; cast = Sheet(W, H, s.ox, s.oy); s.cast = rim(X - 3.0, Y_ - 2.6) < 1.0; C = (AMBERLEAF, GOLDLEAF, RUSSETLEAF); order = []
    for n in range(330):
        a, r = 6.283 * h(n, seed, 1), np.sqrt(h(n, seed, 2)) * (1.0 if n > 26 else 1.45); x, y = w / 2.0 * r * np.cos(a), -8.0 + 9.4 * r * np.sin(a); order.append((y + 3.2 * h(n, seed, 3), x, y - 7.0 * max(0.0, 1 - r * r) ** 0.8, r, n))
    for _, x, y, r, n in sorted(order):
        c = C[int(3 * h(n, seed, 4))]; lit = 3.1 + 1.5 * (-0.55 * x / (w / 2.0) - 0.75 * (y + 11) / 9.0) + 0.9 * (h(n, seed, 5) - 0.5) - (0.8 if r > 0.92 and r <= 1.0 else 0); q = ((0, 0, 0.6), (1, 0, 0.2), (0, 1, -0.5), (1, 1, -1.0)) if n % 3 else ((0, 0, 0.7), (1, 0, 0.3), (2, 0, -0.4), (1, 1, -1.0))
        for a, b, k in q: s.put(int(round(x)) + a, int(round(y)) + b, c[int(np.clip(round(lit + k), 0, 6))])
    return s


def rake():
    v = Vox(16, 18, 34); v.add(v.tube([(-1.4, -3, 5), (1.8, -10, 30)], 0.8), OAK, tone=0.9); v.add(v.box(-5, 3, -3.6, -2.2, 3.6, 5.2), OAK, tone=0.4); [v.add(v.box(x, x + 0.9, -3.4, -2.4, 0, 3.8), IRON, tone=1.4) for x in (-4.8, -3.0, -1.2, 0.6, 2.2)]; return v.sheet()


def wheelbarrow():
    """With two pumpkins in it."""
    v = Vox(44, 24, 20); v.add(v.box(-9, 9, -15, -3, 5, 6.4), OAK, tone=-0.3); [v.add(v.box(-10, 10, y, y + 1.4, 5, 10.6), OAK, tone=0.4, tex=wood("x", 3, 5)) for y in (-15.6, -3.4)]; [v.add(v.box(x, x + 1.4, -15, -3, 5, 10.6), OAK, tone=0.2) for x in (-10, 8.8)]
    [v.add(v.tube([(8, y, 6), (18.4, y, 7.4)], 0.9), OAK, tone=0.8) for y in (-13.6, -4.6)]; [v.add(v.box(6, 7.6, y, y + 1.4, 0, 5), OAK) for y in (-14, -4.6)]; v.add((np.hypot(v.X + 12.6, v.Z - 3.8) < 4.0) & (np.abs(v.Y + 9) < 1.2), WALNUT, tone=0.8, tex=lambda x, y, z, top: np.where(np.hypot(x + 12.6, z - 3.8) < 1.4, 1.4, 0))
    for x, y, r in ((-4, -9.4, 5.0), (4.4, -8.6, 4.2)): v.add(v.ball(x, y, 9.4, r, r * 0.86, r * 0.8), ORANGE, soft=0.9, tone=0.3, tex=lambda X, Y, Z, top, x=x, y=y: np.where(np.mod(np.arctan2(Y - y, X - x) * 1.6 + 30, 1.0) < 0.22, -1.0, 0)); v.add(v.box(x - 0.8, x + 0.8, y - 1, y + 0.6, 9.4 + r * 0.7, 9.4 + r * 0.7 + 2), LEAF, tone=0.4)
    return v.sheet()


def log_seat(w=30, seed=0):
    """A log to sit on, its bark worn off along the top."""
    v = Vox(w + 8, 14, 12); a = w / 2; m = (np.hypot(v.Y + 5, v.Z - 3.8) < 4.4) & (np.abs(v.X) < a); v.add(m, WALNUT, soft=1.0, tone=0.5, tex=lambda x, y, z, top: np.where(z > 6.6, 1.3, 0) + 0.9 * (specks(np.floor(x / 4).astype(int), np.floor(y - z).astype(int), 4 + seed) - 0.5)); v.add((np.hypot(v.Y + 5, v.Z - 3.8) < 3.6) & (v.X > a - 1.0) & (v.X < a + 0.8), HONEY, tone=0.4); [v.add(v.ball(x, -1.2, 1.0, 1.8, 1.4, 1.4), MOSSY, soft=0.6, tone=0.3) for x in (-a + 5, a - 8)]; return v.sheet()


def trestle(w=80):
    """The long table out of doors: rough boards on crossed legs, a lantern on it, mugs, a loaf, a bowl of apples."""
    v = Vox(w + 8, 22, 28); a = w / 2
    for x in (-a + 9, a - 9): v.add(v.tube([(x - 3, -13, 0), (x + 3, -2, 9)], 1.3), OAK, tone=-0.1); v.add(v.tube([(x - 3, -2, 0), (x + 3, -13, 9)], 1.3), OAK, tone=0.1)
    v.add(v.box(-a, a, -15, 0.6, 9, 11.4), CEDAR, tone=0.4, tex=wood("x", 4, 9, long=36, nails=True)); mug(v, -a + 10, -4, 11.4); mug(v, -a + 22, -11.4, 11.4, True, -1); mug(v, a - 12, -4.4, 11.4); mug(v, a - 24, -11, 11.4, False); v.add(v.box(-3.4, 3.4, -10.4, -4.4, 11.4, 12.8), IRON, tone=0.7); v.add(v.box(-2.6, 2.6, -9.6, -5.2, 12.8, 18.4), PAPERLIT, shine=1, tex=lambda x, y, z, top: 1.8 - 0.3 * np.hypot(x, z - 15.4)); v.add(v.box(-3.4, 3.4, -10.4, -4.4, 18.4, 19.8), IRON, tone=0.9)
    from taproom import bread, plate
    bread(v, -a + 30, -6.0, 11.4); v.add(v.turned(a - 26, -4.0, [(11.4, 2.6), (14.0, 4.4)]), WALNUT, soft=0.7, flat=True, tone=0.6); [v.add(v.ball(a - 26 + dx, -4 + dy, 14.6 + dz, 1.7, 1.5, 1.6), LACQUER, soft=0.8, tone=0.5) for dx, dy, dz in ((-1.8, -0.6, 0), (1.6, -0.8, 0), (0, 0.8, 0.4))]; plate(v, a - 38, -11.0, 11.4, 2); return v.sheet()


def barrel_table():
    """A barrel one stands at, two mugs and a candle on it."""
    v = Vox(24, 20, 34); v.add(v.turned(0, -8, [(0, 6), (4, 7.4), (8.5, 7.9), (13, 7.5), (17, 6.4)]), HONEY, soft=1.0, flat=True, tone=-0.2, tex=mix(lambda x, y, z, top: np.where(~top & (np.mod(np.arcsin(np.clip(x / 8.4, -1, 1)) * 5 + 20, 1) < 0.2), -1.0, 0), bands((3.4, 13.2), 1.0, -2.0))); v.add(v.cyl(0, -8, 8.6, 17, 18.8), OAK, soft=0.5, flat=True, tone=0.8, tex=lambda x, y, z, top: np.where(top & (np.mod(x + 60, 4) < 1), -1.0, 0)); mug(v, -3.8, -6, 18.8, True, -1); mug(v, 4.0, -9.8, 18.8); candle(v, 1.4, -4.6, 18.8); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ the stall of whoever is here to trade

def stall(kind="plants"):
    """A cart on two wheels, its awning up, laid out with what its owner sells."""
    v = Vox(66, 48, 44); a = 25; C = dict(plants=(MOSSY, CREAM), lamps=(MUSTARD, INDIGO), cloth=(ROSE, CREAM), maps=(TEAL, CREAM), gems=(LACQUER, MUSTARD), odd=(INDIGO, LACQUER), herbs=(TEAL, CREAM), none=(LACQUER, CREAM), empty=(TEAL, CREAM))[kind]
    for x in (-a - 1, a + 1): v.add((np.hypot(v.Y + 9, v.Z - 7) < 7.6) & (np.abs(v.X - x) < 1.3) & ~((np.hypot(v.Y + 9, v.Z - 7) < 5.6) & (np.hypot(v.Y + 9, v.Z - 7) > 1.8) & (np.minimum(np.abs(v.Y + 9), np.abs(v.Z - 7)) > 0.9)), OAK, tone=0.3)
    v.add(v.box(-a, a, -20, 0, 6, 14), CEDAR, tone=-0.1, tex=wood("x", 4, 5, long=30)); v.add(v.box(-a - 1, a + 1, -21, 1, 13, 15), OAK, tone=0.6); v.add(v.box(-a + 1.4, a - 1.4, -19, -1.4, 14, 15.4), WALNUT, tone=-0.3)
    for x in (-a - 1, a + 1): v.add(v.box(x - 1.1, x + 1.1, -28, -26, 0, 33), OAK, tone=0.3)
    m = (np.abs(v.X) < a + 4) & (v.Y > -44) & (v.Y < -26) & (np.abs(v.Z - 32.0 + 0.42 * (v.Y + 26)) < 1.2) | (np.abs(v.X) < a + 4) & (v.Y > -27.4) & (v.Y < -26) & (v.Z < 33) & (v.Z > 30.4 - 2.6 * np.abs(np.sin((v.X + 90) * np.pi / 7.0))); v.add(m, C[0], tone=0.45); v.add(m & (np.mod(np.floor((v.X + 90.0) / 7.0), 2) == 0), C[1], tone=0.45)
    put = np.linspace(-a + 5, a - 5, 5)
    if kind == "plants":
        for k, x in enumerate(put):
            for y in (-14.4, -5.4): c = (CLAY, TEAL, CLAY)[int(3 * h(k, int(-y), 3))]; v.add(v.turned(x, y, [(15.4, 2.2), (19.4, 3.1)]), c, soft=0.7, flat=True); f = (ROSE, MUSTARD, LEAF, ORANGE, INDIGO)[int(5 * h(k, int(-y), 4))]; [v.add(v.ball(x + 1.7 * np.cos(q), y + 1.2 * np.sin(q), 21.4 + 0.8 * (i % 2), 1.7, 1.5, 1.6), LEAF, soft=0.6, tone=0.3) for i, q in enumerate(np.linspace(0, 5, 5))]; v.add(v.ball(x, y, 23.8, 1.9, 1.7, 1.7), f, soft=0.6, tone=0.7)
    elif kind == "lamps":
        for k, x in enumerate(put):
            for y in (-14, -5.4): g = 6 + 3 * h(k, int(-y), 5); v.add(v.box(x - 2.6, x + 2.6, y - 2.2, y + 2.2, 15.4, 16.8), IRON, tone=0.7); v.add(v.box(x - 2.0, x + 2.0, y - 1.6, y + 1.6, 16.8, 16.8 + g), (PAPERLIT, AMBER)[k % 2], shine=1, tex=lambda X, Y, Z, top, x=x, g=g: 1.8 - 0.4 * np.hypot(X - x, (Z - 16.8 - g / 2) * 0.8)); v.add(v.box(x - 2.6, x + 2.6, y - 2.2, y + 2.2, 16.8 + g, 18.2 + g), IRON, tone=1.0)
    elif kind == "cloth":
        for k, x in enumerate(np.linspace(-a + 5, a - 5, 7)): c = (ROSE, INDIGO, MUSTARD, TEAL, LACQUER, CREAM, MOSSY)[k]; v.add((np.hypot(v.X - x, v.Z - 18.6) < 3.0) & (v.Y > -18) & (v.Y < -2.4), c, soft=0.8, tone=0.3, tex=lambda X, Y, Z, top, k=k: np.where(np.mod(Y + 60, 4) < 1, 0.9 * (k % 2), 0)); v.add((np.hypot(v.X - x, v.Z - 18.6) < 1.3) & (v.Y > -3) & (v.Y < -1.8), c, tone=-1.6)
    elif kind == "maps":
        for k, x in enumerate(np.linspace(-a + 4, a - 22, 6)): v.add((np.hypot(v.X - x, v.Z - 17.2 - 2.4 * (k % 2)) < 1.9) & (v.Y > -18) & (v.Y < -3), CREAM, soft=0.7, tone=0.5, tex=lambda X, Y, Z, top: np.where(np.abs(Y + 10) < 0.8, -2.6, 0))
        v.add(v.box(a - 19, a - 3, -16, -3, 15.4, 16.6), CREAM, tone=0.7, tex=lambda X, Y, Z, top: np.where(np.abs(field(X + 40, Y * 1.4 + 40, 7, 3) - 0.5) < 0.04, -2.8, np.where(np.hypot(X - a + 8, Y + 8) < 1.0, -3.4, 0))); v.add(v.turned(a - 5, -14, [(16.6, 2.0), (18.6, 2.0)]), BRASS, soft=0.5, flat=True, tone=0.8)
    elif kind == "gems":
        v.add(v.box(-a + 3, a - 3, -17, -3, 15.4, 16.4), INDIGO, tone=-0.4, soft=0.4)
        for k in range(15): x, y = -a + 6 + 7.8 * (k % 5) + 2 * (k // 5 % 2), -14.6 + 4.6 * (k // 5); c = (TEAL, LACQUER, GLASS, AMBER, ROSE, PEWTER)[int(6 * h(k, 7))]; v.add((np.abs(v.X - x) / 2.1 + np.abs(v.Y - y) / 1.8 + np.abs(v.Z - 17.4) / 2.4 < 1), c, tone=1.2, tex=lambda X, Y, Z, top, x=x: np.where(X < x, 1.0, -0.4))
    elif kind in ("none", "empty"): v.add(v.box(-a + 4, -a + 16, -15, -5, 15.4, 18.4), CREAM, soft=0.8, tone=-0.4, tex=lambda X, Y, Z, top: np.where(np.mod(Y + 60, 3) < 1, -0.8, 0))
    elif kind == "herbs":
        for k, x in enumerate(put): bottle(v, x, -14.6, 15.4, (GLASS, AMBER, ROSE, TEAL, LACQUER)[k], 7.6, 2.0, CREAM); jar(v, x, -5.4, 15.4, 2.8, 4.8, (CLAY, TEAL, CREAM, LEAF, ROSE)[k], label=True)
    else:
        small_things(v, a)
    return v.sheet()


def small_things(v, a):
    """One of everything."""
    v.add(v.ball(-19, -13, 19.6, 3.8, 3.2, 3.8), TEAL, soft=1.0, tone=0.8, tex=lambda x, y, z, top: np.where(np.hypot(x + 20.4, z - 21) < 1.2, 2.4, 0)); v.add(v.cyl(-19, -13, 2.6, 15.4, 16.8), BRASS, flat=True, tone=0.4); v.add(v.ball(-9, -14, 18.2, 3.2, 2.8, 2.8), CREAM, soft=0.9, tone=0.3); [v.add(v.ball(-9 + s * 1.2, -11.4, 18.4, 0.8, 0.6, 0.9), SLATE, tone=-0.8) for s in (-1, 1)]
    v.add(v.box(0, 7, -17, -11, 15.4, 20.4), WALNUT, tone=0.6); v.add(v.box(0, 7, -17, -10.6, 20.4, 22.0), WALNUT, tone=1.2); v.add(v.box(2.8, 4.4, -11, -10.2, 17.6, 19.6), BRASS, tone=1.0); bottle(v, 13, -14, 15.4, ROSE, 8, 2.4); v.add(v.tube([(19, -14, 15.4), (19, -14, 26)], 0.8), BRASS, tone=0.6); v.add(v.ball(19, -14, 27, 2.0), LACQUER, soft=0.6, tone=0.8)
    for k, (x, c) in enumerate(((-20, MUSTARD), (-13, LACQUER), (-5, GLASS), (2, INDIGO), (9, BRASS), (17, CLAY))): v.add(v.ball(x, -5.4, 17.6, 2.4 - 0.3 * (k % 2), 1.9, 2.2), c, soft=0.8, tone=0.5)


# ------------------------------------------------------------------------------------------------------------ the beasts

ASS = ramp("#3b3540", "#524a54", "#6d626a", "#8a7d82", "#a89b9b", "#c6bab4", "#e6dcd2")
PALEHAIR = ramp("#80747a", "#a0949a", "#beb2b2", "#d8cec8", "#ece4da", "#faf4ea", "#fffdf6")


def donkey(t=0.0, head="up", w=62):
    """The donkey, from its side, its head to the east: long soft ears, a pale nose and belly, a dark cross over its shoulders, a rug on its back. `head` up, or down at the hay."""
    J = SO.join; sw = np.sin(t * 2.1); ear = 0.8 * (np.sin(t * 1.3) > 0.7); up = head == "up"; hx, hz = (17.4, 26.0 + 0.4 * sw) if up else (20.0, 12.4 + 0.8 * abs(sw)); y = -9.0
    def body(p): d = SO.egg(p, (-3, y, 16.4), (13.4, 6.8, 7.0)); d = J(d, SO.egg(p, (8, y, 17.2), (7.0, 6.2, 7.0)), 3.0); return J(d, SO.limbs(p, [(9.6, y, 18.6, 4.8), (hx - 3.4, y, hz - 2.4, 3.6)], 2.0), 3.0)
    def legs(p): return np.min([SO.limbs(p, [(x, yy, 12.0, 2.7), (x + 0.4, yy, 6.0, 1.9), (x + 0.2, yy, 1.4, 1.8)], 1.0) for x, yy in ((-11.4, y + 3.4), (-9.4, y - 3.4), (9.6, y + 3.2), (11.6, y - 3.2))], 0)
    def face(p): e = (hx + 7.6, y + 0.4, hz - (4.6 if up else 5.6)); return J(SO.egg(p, (hx, y, hz), (4.4, 3.8, 4.2)), SO.limb(p, (hx + 1.6, y, hz - 0.8, 3.3), (*e, 2.7)), 1.6)
    def ears(p): return np.minimum(SO.limbs(p, [(hx - 1.6, y + 1.8, hz + 3.0, 1.2), (hx - 3.4 - ear, y + 3.4, hz + 7.4, 1.8), (hx - 4.4 - ear, y + 4.0, hz + 11.4, 0.7)], 0.8), SO.limbs(p, [(hx - 1.0, y - 1.8, hz + 3.0, 1.2), (hx - 1.6, y - 3.4, hz + 7.8, 1.8), (hx - 1.4, y - 4.0, hz + 11.8, 0.7)], 0.8))
    def tail(p): return SO.limbs(p, [(-15.6, y, 18.6, 1.1), (-18.0, y + 0.8 * sw, 13.4, 0.9), (-18.4 - 0.8 * sw, y + 1.6 * sw, 8.0, 1.8)], 0.8)
    def rug(p): d = SO.egg(p, (-4, y, 16.8), (9.4, 7.7, 7.8)); return np.maximum(d, np.maximum(np.abs(p[0] + 3.6) - 7.4, 12.0 - p[2]))
    parts = (body, legs, face, ears, tail, rug); f = lambda x, yy, z: np.min([q((x, yy, z)) for q in parts], 0)
    def dress(x, yy, z, n):
        k = np.stack([q((x, yy, z)) for q in parts]).argmin(0); r = np.zeros(len(x), int); tone = np.zeros(len(x), F); muzzle = (k == 2) & (np.hypot(x - hx - 7.6, z - hz + (4.6 if up else 5.6)) < 4.0); r[muzzle] = 1; tone[(k == 0) & (z < 11.4)] += 1.2; r[(k == 1) & (z < 2.0)] = 2; tone[(k == 4) & (z < 10.6)] -= 1.6; mane = (k == 0) & (np.abs(yy - y) < 1.4) & (x > 7) & (n[:, 2] > 0.2); tone[mane] -= 1.8; r[k == 5] = 3; q = k == 5; tone[q] += np.where(np.mod(x[q] + 60, 4.4) < 1.2, 1.6, 0) + np.where(z[q] < 13.2, 1.8, 0); tone[(k == 3) & (n[:, 1] > 0.3)] += 0.6; return tone, r
    s = SO.seen(f, w, 24, 8, 42, (ASS, PALEHAIR, IRON, LACQUER), dress); ex, ey = hx + 1.6, y + 3.4 - hz - 0.4
    for a, b in ((0, 0), (0, 1), (1, 0), (1, 1)): s.put(round(ex) + a, round(ey) + b, hexc("#241e28"))
    s.put(round(ex), round(ey), hexc("#f6eee6")); s.put(round(hx + 9), round(y + 2.6 - hz + (4.6 if up else 5.6)), hexc("#5a4650")); return s


HEN = dict(stand=["....rr......", "...rrww.....", "...ewwwW....", "..owwwwW...w", "...rwwwww.wW", "...wwwwwwwwW", "...wwWWWwwW.", "...wwwWWWW..", "....WWWWW...", ".....o.o....", ".....o.o...."],
           peck=["............", "..........w.", "......www.wW", "....wwwwwwwW", "...wwwwwwwwW", "..wwwWWWwwW.", ".rwwwwWWWW..", "rewww.WWW...", ".oww..o.o...", ".o....o.o...", "............"])


def hen(look="stand", k=0, way=1):
    """A hen, white, brown or speckled."""
    c = (dict(w="#fbf4e6", W="#d3c4b8"), dict(w="#c97a42", W="#94502e"), dict(w="#8c8492", W="#5e5768"))[k % 3]; c = {**c, "r": "#d8453c", "o": "#eda23a", "e": "#2c2028"}; rows = HEN[look]; s = Sheet(14, 12, 7, 10); rows = rows if way < 0 else [r[::-1] for r in rows]
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch != ".": s.put(i - 6, j - 10, hexc(c[ch]))
    s.cast = np.zeros((14, 20), bool); s.cast[8:11, 5:15] = True; s.glow = None; return s


# ------------------------------------------------------------------------------------------------------------ the yard

def well():
    """A well of field stones, a beam over it on two posts, a bucket on its rope."""
    v = Vox(46, 34, 44, front=4); ring = v.cyl(0, -12, 14.4, 0, 10.4, ry=11.2) & ~v.cyl(0, -12, 10.2, -1, 12, ry=7.6); v.add(ring, FIELD, soft=0.6, flat=True, tone=0.1, tex=lambda x, y, z, top: np.where(top, -1.5 * (np.mod(np.arctan2(y + 12, x) * 3.8 + 30, 1) < 0.16), stones(np.arctan2(x, y + 20) * 18, y, z, top))); v.add(v.cyl(0, -12, 10.2, 0, 1.6, ry=7.6), TEAL, tone=-1.6, tex=lambda x, y, z, top: 1.4 * (field(x + 30, y + 30, 4, 3) > 0.62))
    for x in (-15.4, 15.4): v.add(v.box(x - 1.6, x + 1.6, -13.6, -10.4, 0, 33), OAK, tone=0.2)
    v.add(v.tube([(-17, -12, 32), (17, -12, 32)], 1.7), OAK, soft=0.5, tone=0.5); v.add(v.tube([(17, -12, 32), (20, -12, 32), (20, -9, 29)], 0.8), IRON, tone=0.9); v.add((np.hypot(v.Y + 12, v.Z - 32) < 2.6) & (np.abs(v.X) < 3.4), PALE, soft=0.6, tone=0.2, tex=lambda x, y, z, top: np.where(np.mod(x + 60, 2) < 1, -1.0, 0)); v.add(v.tube([(0, -10, 31), (0, -10, 20)], 0.55), PALE, tone=0.3); v.add(v.turned(0, -10, [(12, 2.8), (18, 3.6)]), HONEY, soft=0.7, flat=True, tone=0.1, tex=bands((13.6, 16.8), 0.6, -1.8)); v.add(v.cyl(0, -10, 2.7, 17, 18.2), TEAL, tone=0.2); return v.sheet()


def pumpkin(k=0):
    """Pumpkins: a great one, a middling one, two small ones with a leaf."""
    v = Vox(30, 20, 20); L = (((0, -7, 9.4, 6.6),), ((0, -6, 6.6, 5.0),), ((-4.4, -6, 4.6, 3.6), (4.6, -4.4, 3.8, 3.2)))[k % 3]
    for x, y, r, z in L: an = lambda X, Y, x=x, y=y: np.arctan2(X - x, Y - y + 3); v.add(v.ball(x, y, z * 0.92, r, r * 0.84, z, 2.3), ORANGE, soft=1.3, tone=0.1, tex=lambda X, Y, Z, top, x=x, r=r: -1.3 * (np.abs(np.mod((X - x) / r * 2.6 + 60.5, 1) - 0.5) < 0.13)); v.add(v.tube([(x, y, z * 1.7), (x + 0.8, y, z * 1.92 + 1.4)], 1.0), MOSSY, tone=0.2)
    if k % 3 == 2: v.add(v.ball(0.6, -1.4, 1.2, 3.0, 2.0, 1.0), MOSSY, soft=0.7, tone=0.6)
    return v.sheet()


def hay(round_=False):
    v = Vox(34, 20, 20); tex = lambda x, y, z, top: 1.7 * (specks(np.floor((x + 90) / 3).astype(int), np.floor(np.where(top, y, z) + 60).astype(int), 5) - 0.5)
    v.add(v.box(-13, 13, -14, 0, 0, 11, 1.6), STRAW, soft=0.7, tone=0.1, tex=tex); [v.add(v.box(x - 0.8, x + 0.8, -14.6, 0.7, 0, 11.7), CLAY, tone=-0.4) for x in (-6, 6)]; return v.sheet()


def trough():
    """A trough for the beasts, water in it."""
    v = Vox(44, 16, 14); v.add(v.box(-17, 17, -10, 0, 1.6, 8), OAK, tone=0.0, tex=wood("x", 3, 6, long=30)); v.cut(v.box(-15.4, 15.4, -8.4, -1.6, 4, 9)); v.add(v.box(-15.4, 15.4, -8.4, -1.6, 3.6, 5.4), TEAL, tone=0.2, tex=lambda x, y, z, top: 1.6 * (field(x + 30, y * 2 + 30, 5, 3) > 0.62)); [v.add(v.box(x - 1.4, x + 1.4, -10.6, 0.8, 0, 6), OAK, tone=-0.4) for x in (-12, 12)]; return v.sheet()


def stable(w=96, part=None):
    """The stable, open to the yard and from above: a wall of boards behind and at both ends, a rack of hay, straw on the floor, a halter on its nail."""
    v = Vox(w + 8, 46, 30); a = w / 2; b = wood("y", 6, 4, long=40); back = part != "front"; front = part != "back"; back and v.add(v.box(-a, a, -42, -38.6, 0, 17), CEDAR, tone=-0.2, tex=lambda x, y, z, top: np.where(np.mod(x + 90, 6) < 1, -1.3, 0.5 * (specks(np.floor((x + 90) / 6).astype(int), 0 * np.floor(z).astype(int), 4) - 0.5))); back and v.add(v.box(-a - 1, a + 1, -43, -37.8, 17, 19.4), OAK, tone=0.6)
    for x in (-a, a - 3) if front else (): v.add(v.box(x, x + 3, -40, -2, 0, 12), CEDAR, tone=-0.1, tex=lambda X, Y, Z, top: np.where(np.mod(Z + 60, 5) < 1, -1.2, 0)); v.add(v.box(x - 0.8, x + 3.8, -40, -1, 12, 14), OAK, tone=0.6)
    for x in (-a + 1.5, a - 1.5) if front else (): v.add(v.box(x - 2.6, x + 2.6, -4.6, 0.6, 0, 20), OAK, tone=0.3)
    if not back: return v.sheet()
    v.add(v.box(-a + 10, -a + 40, -38, -33, 8, 10), OAK, tone=0.2); [v.add(v.tube([(x, -33.4, 6), (x, -36.6, 15)], 0.7), OAK, tone=0.5) for x in np.linspace(-a + 11, -a + 39, 8)]; v.add(v.ball(-a + 25, -35.6, 12.6, 14.6, 2.6, 4.2, 2.6), STRAW, soft=0.8, tone=0.2, tex=lambda x, y, z, top: 1.7 * (specks(np.floor(x).astype(int), np.floor((y - z) / 2).astype(int), 5) - 0.5)); v.add(v.tube([(a - 16, -37.8, 13), (a - 18, -37, 8), (a - 14, -37, 8), (a - 16, -37.8, 13)], 0.7), WALNUT, tone=1.2); return v.sheet()


def straw_floor(w=88, d=34):
    """Straw strewn on the stable's floor: flat."""
    s = Sheet(w, d, w // 2, d); yy, xx = np.mgrid[0:d, 0:w]; e = np.minimum(np.minimum(xx, w - 1 - xx), np.minimum(yy, d - 1 - yy)); m = (field(xx, yy, 7, 3) > 0.34 - 0.03 * np.minimum(e, 8)) & (e > 3 * field(xx, yy, 5, 9)); t = 3.2 + 1.9 * (specks(xx // 3, yy, 6) - 0.5) + 1.2 * (field(xx, yy, 9, 4) - 0.5); s.on[:] = m; s.rgb[:] = np.asarray(STRAW)[np.clip(np.round(t), 1, 6).astype(int)]; s.cast = s.glow = None; return s


def target():
    """A round of straw on a stand, to shoot at."""
    v = Vox(32, 14, 36); [v.add(v.tube([(x, 0, 0), (x * 0.4, -4, 28)], 1.1), OAK, tone=0.2) for x in (-9, 9)]; v.add(v.tube([(0, -11, 0), (0, -5, 26)], 1.0), OAK); r = np.hypot(v.X, v.Z - 18); m = (r < 11.4) & (np.abs(v.Y + 3) < 2.0); v.add(m, STRAW, tone=0.3, tex=lambda x, y, z, top: np.where(np.hypot(x, z - 18) < 2.2, 9, np.where(np.abs(np.hypot(x, z - 18) - 5.6) < 1.4, -9, 0.4 * np.sin(np.hypot(x, z - 18) * 3)))); v.add((r < 2.4) & (v.Y > -1.2) & (v.Y < -0.4), LACQUER, tone=0.8); v.add((np.abs(r - 6.0) < 1.5) & (v.Y > -1.2) & (v.Y < -0.6), LACQUER, tone=0.3); [v.add(v.tube([(x, -0.6, z), (x + 1.4, 4.4, z + 1.6)], 0.6), PALE, tone=0.8) for x, z in ((2.4, 20), (-3.4, 15.4))]; return v.sheet()


def dummy():
    """A man of straw to hit: a sack for a head, a pot for a helmet."""
    v = Vox(34, 12, 40); v.add(v.box(-1.4, 1.4, -4.4, -1.6, 0, 26), OAK); v.add(v.box(-6, 6, -5, 0, 0, 2), OAK, tone=-0.3); v.add(v.tube([(-11, -3, 19), (11, -3, 19)], 1.3), OAK, tone=0.3); v.add(v.turned(0, -3, [(8, 4.4), (13, 5.8), (19, 5.4), (21.6, 3)]), STRAW, soft=1.1, tone=0.1, tex=lambda x, y, z, top: 1.6 * (specks(np.floor(x).astype(int), np.floor(z / 3).astype(int), 4) - 0.5) - 1.6 * (np.abs(z - 13.6) < 0.7)); [v.add(v.ball(s * 10.6, -3, 19, 2.2, 1.8, 2.0), STRAW, soft=0.8, tone=0.4) for s in (-1, 1)]; v.add(v.ball(0, -3, 25.6, 4.6, 4.0, 4.6), CREAM, soft=1.1, tone=-0.6); v.add(v.ball(0, -3, 28.4, 5.2, 4.6, 3.4) & (v.Z > 27.4), PEWTER, soft=0.9, tone=0.3); s = v.sheet(); [s.put(x, y, hexc("#4a3434")) for x, y in ((-3, -26), (-1, -26), (-2, -25), (-3, -24), (-1, -24), (2, -26), (2, -25))]; return s


def scarecrow():
    """It has Holger's old coat on, and a pumpkin for a head. The hens sit on it."""
    v = Vox(40, 12, 46); v.add(v.box(-1.3, 1.3, -4.4, -1.8, 0, 24), OAK); v.add(v.tube([(-14, -3, 22.6), (14, -3, 21.4)], 1.2), OAK, tone=0.2); v.add(v.turned(0, -3, [(6, 6.4), (12, 5.6), (20, 5.6), (24, 3.4)]), RUSSETY, soft=1.1, tone=-0.1, tex=lambda x, y, z, top: np.where(np.abs(x) < 0.7, -1.4, 0)); v.add(v.box(2, 5, -1, 3, 10, 13), MUSTARD, tone=0.2, only=v.turned(0, -3, [(6, 6.8), (12, 6.0), (20, 6.0), (24, 3.8)])); [v.add(v.tube([(s * 4.6, -3, 21.4, 2.6), (s * 11.6, -3, 21.8, 2.2)]), RUSSETY, soft=0.9, tone=0.2) for s in (-1, 1)]; [v.add(v.ball(s * 14, -3, 21.6, 1.8, 1.4, 1.8), STRAW, tone=0.6, soft=0.5) for s in (-1, 1)]
    v.add(v.ball(0, -3, 28.4, 5.6, 4.6, 4.8), ORANGE, soft=1.1, tone=0.1, tex=lambda X, Y, Z, top: -1.1 * (np.abs(np.mod(X / 5.6 * 2.6 + 60.5, 1) - 0.5) < 0.12)); v.add(v.cyl(0, -3, 8.4, 31.4, 32.8, ry=6.4), STRAW, soft=0.5, flat=True, tone=0.3); v.add(v.turned(0, -3, [(32.4, 5.0), (37, 3.6)]), STRAW, soft=0.8, flat=True, tone=0.1, tex=bands((33.6,), 0.8, -2.0)); s = v.sheet(); [s.put(x, y, hexc("#4a1c14")) for x, y in ((-3, -27), (-2, -27), (-2, -28), (2, -28), (2, -27), (3, -27), (-2, -24), (-1, -24), (0, -23), (1, -24), (2, -24))]; return s


def planter(w=30, seed=0):
    """A box under a window: small round flowers of autumn, in rust and gold."""
    v = Vox(w + 8, 8, 16, front=3); a = w / 2; v.add(v.box(-a, a, -4, 0, 0, 5), OAK, tone=0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 2.4) < 0.5), -1.2, 0)); v.add(v.box(-a + 1, a - 1, -3.4, -0.6, 4, 5.4), WALNUT, tone=-0.6)
    for k in range(int(w / 2.4)): v.add(v.ball(-a + 2 + (w - 4) * h(k, 1, seed), -3 + 2.6 * h(k, 2, seed), 5 + 3.0 * h(k, 3, seed), 2.0, 1.7, 1.6), MOSSY, soft=0.8, tone=0.3 * h(k, 4, seed))
    for k in range(int(w / 2.1)): z = 6.4 + 3.4 * h(k, 7, seed); y = -2.6 + 2.8 * h(k, 6, seed); v.add(v.ball(-a + 2 + (w - 4) * h(k, 5, seed), y, z - 1.4 * (y > -0.6), 1.7, 1.4, 1.4), (ORANGE, MUSTARD, RUSSETY, ORANGE)[k % 4], soft=0.6, tone=0.6)
    return v.sheet()


def shown(put, W, H, times, path, light=None):
    from PIL import Image
    from blushgrove_stress import DAY, ground, lay
    g = np.asarray(ground(W, H)).astype(F).copy(); im = lay(g, np.ones((H, W, 3), F) * (DAY if light is None else light), put); Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0).save(path)


if __name__ == "__main__":
    put = [(autumn(0, 1), 34, 78), (autumn(1, 2), 92, 78), (autumn(2, 3), 150, 78), (autumn(3, 4), 208, 78), (sign(), 268, 74), (lamp_post(), 304, 74), (well(), 340, 74), (campfire(0.4), 30, 124), (log_seat(), 70, 124), (trestle(), 122, 122), (barrel_table(), 180, 122), (stall("plants"), 226, 122), (stall("lamps"), 290, 122), (stall("cloth"), 354, 122),
           (donkey(0.4), 36, 172), (donkey(1.0, "down"), 100, 172), (hen(), 136, 170), (hen("peck", 1), 152, 172), (hen("stand", 2, -1), 168, 170), (pumpkin(0), 190, 172), (pumpkin(1), 212, 172), (pumpkin(2), 236, 172), (hay(), 266, 172), (trough(), 306, 172), (target(), 344, 172), (dummy(), 372, 172), (stall("maps"), 34, 226), (stall("gems"), 98, 226), (stall("odd"), 162, 226), (stall("herbs"), 226, 226), (scarecrow(), 278, 224), (planter(), 316, 222), (stable(), 352, 226)]
    shown(put, 404, 236, 5, sys.argv[1])
