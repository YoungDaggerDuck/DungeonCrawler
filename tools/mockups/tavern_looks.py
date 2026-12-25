# The great things of the tavern of the Sleepy Mole, carved anew (carve.py; 25 December 2026, the owner: "fireplace inside - large mole next to it, fire outside, and roof of stand can all be improved! Think 3d-like, top down, amazing pixel art!", "Jacuzzis can look a tad better", "Large beer keg in the brewery room maybe some small
# bubbling or particle animation?"). Each is a sheet with its origin at its foot, its shadow `cast` and what shines in it `glow`, as those of block.py are, and stands where the one before it stood. What moves comes round: `t` goes from 0 to 1 and is then where it began.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import carve as K  # noqa: E402
from block import field, specks  # noqa: E402
from kit import Sheet, hexc  # noqa: E402

TAU = 2 * np.pi


# ------------------------------------------------------------------------------------------------------------ what things are made of: by day, and by the light of a fire

def R(*c): return K.ramp(" ".join(c))


STONE = R("3c3541", "544a55", "6f6269", "8b7c7e", "a79895", "c4b7ae", "e2d8ca"); STONE_HOT = R("4a2523", "71392a", "9c5732", "c67c40", "e6a456", "fac87c", "ffecba")
WARMSTONE = R("40343a", "5c4a4b", "7b655f", "998076", "b59c8b", "d0baa3", "ebdac0"); BLUESTONE = R("363546", "4c4b60", "66667a", "828392", "9fa1a9", "bdbfc0", "dddcd4"); SLAB = R("463e48", "625660", "7f7276", "9d9089", "b8ab9f", "d2c8b8", "ebe3d2")
MORTAR = R("2a242e", "362e38", "443a43", "54484f", "665960", "7a6c70", "90827f"); MORTAR_HOT = R("38191a", "54281f", "783f27", "a05a30", "c47c40", "e0a058", "f4c684"); SOOT = R("17131c", "1e1822", "261e28", "2f252d", "3a2d32", "473638", "554140"); SOOT_HOT = R("24131a", "421c1c", "6c2f20", "9b4a26", "c86c30", "ea9540", "fcc060")
OAK = R("3a2523", "54352b", "714a35", "906342", "ae7f52", "ca9c68", "e6c18c"); OAK_HOT = R("4a2219", "6e3620", "985029", "c07236", "e09748", "f6bd66", "ffe39c"); WALNUT = R("2e2024", "43302f", "5b4238", "755643", "916d53", "ad8867", "cda884"); BARK = R("2b1f26", "3e2d30", "55403c", "6f574b", "8a705e", "a78c75", "c8ad90"); BARK_HOT = R("35191a", "52261d", "7a3a23", "a5562c", "cf7a3a", "ee9f4e", "fcc874")
CUTWOOD = R("6b4530", "8c6040", "ae7f54", "cc9e6c", "e2ba86", "f2d4a4", "fdebc6"); IRON = R("23222c", "31313d", "434451", "595b69", "747785", "979aa4", "c4c6c8"); IRON_HOT = R("2e1c20", "4a2a24", "70412c", "9c6036", "c78746", "ecb05e", "fdd88c"); BRASS = R("4e3020", "7a4d24", "a8712a", "d09a36", "ecc050", "fbe07e", "fff6c4")
COPPER = R("4e2722", "7a3a28", "a65532", "cd7a42", "e89f5e", "f8c78a", "ffeecb"); CREAM = R("8a7468", "ae9682", "cdb59b", "e4cfb3", "f2e2ca", "fbf1df", "fffbf2"); WAX = R("a88860", "c9a878", "e2c694", "f2deb2", "fbeecb", "fff8e2", "fffdf4")
RED = R("4c1c26", "71282c", "983833", "bd4e3c", "d96d4c", "ee9268", "fbbd92"); GREEN = R("1f3a34", "2a4f42", "376650", "4a7f5f", "669a74", "8db892", "c0dcbc"); LEAFGREEN = R("2a4434", "395c3e", "4d7449", "688f57", "8cab69", "b7ca8a", "e3ebbb"); GOLD = R("6a3f1a", "94601f", "bd8428", "dfa838", "f4c952", "fde384", "fff7c6"); RUSTLEAF = R("4c2228", "70332e", "983f2e", "c15a34", "e07f45", "f6a968", "ffd6a4")
FLAME = [hexc(c) for c in ("#8e2a1c", "#d24a1e", "#f27a24", "#fbab36", "#ffd75c", "#fff3b0", "#fffdf0")]


def grain(p, n, along):
    """Boards seen along: long streaks that run with them."""
    v = np.where(n[:, 2] > 0.6, p[:, 1], p[:, 2]); return 0.9 * (field(p[:, 0] / 9 + 40, v * 1.15 + 40, 1.6, 7) - 0.5) - 0.55 * (field(p[:, 0] / 14 + 9, v * 0.9 + 70, 1.1, 21) > 0.70)


def rough(much=0.7, size=2.2, seed=3): return lambda p, n, along: much * (field(p[:, 0] + 90, np.where(n[:, 2] > 0.6, p[:, 1], p[:, 2]) + 90, size, seed) - 0.5) * 2


def bark(p, n, along): return -0.9 * (field(along * 5 + 30, np.arctan2(p[:, 2] - 4, p[:, 1]) * 3.2 + 40, 0.9, 4) > 0.62) + 0.35


def shine(s, x, y, c):
    """A pixel that gives light."""
    s.put(x, y, c)
    if s.glow is None: s.glow = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    s.glow.put(x, y, c)


# ------------------------------------------------------------------------------------------------------------ fire

def heat_of(s, x0, y0, t, tongues):
    """How hot it is over a sheet where fire stands on it, its root at (x0, y0): tongues (where, how broad, how high, how it sways, turns to a round), that run into one another, with flakes that break off their tips."""
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, U = xx - s.ox - x0 + 0.5, -(yy - s.oy - y0) + 0.5; heat = np.zeros((H, W))
    for k, (x, r, g, sway, turns) in enumerate(tongues):
        a = TAU * (turns * t + 0.37 * k); top = g * (1 + 0.13 * np.sin(a) + 0.06 * np.sin(2 * a + k)); u = np.clip(U / top, 0, 1.2); mid = x + sway * u ** 1.4 * np.sin(a - 3.4 * u + k) + 0.8 * np.sin(a * 1.0 + k) * u; wide = r * (0.55 + 1.35 * u) * np.clip(1 - u, 0, 1) ** 0.80 * 1.55
        q = 1 - (np.abs(X - mid) / np.maximum(wide, 0.3)) ** 1.35; here = (U > 0) & (u < 1) & (q > 0); heat = np.where(here, 1 - (1 - heat) * (1 - np.clip(q, 0, 1) * (1.0 - 0.72 * u)), heat)
        b = (turns * t + 0.37 * k + 0.45) % 1.0; fx, fu, fr = x + sway * 1.1 * np.sin(a - 4 + k), g * (0.86 + 0.52 * b), 1.7 * (1 - b) + 0.3; d = 1 - np.hypot((X - fx) / fr, (U - fu) / (fr * 1.7)); heat = np.where((d > 0) & (b < 0.8), np.maximum(heat, 0.16 + 0.4 * np.clip(d, 0, 1) * (1 - b)), heat)
    return np.where(U > 0, heat, 0)


def burn(s, heat):
    """Paints how hot it is: five tones, the palest where it is hottest, and all of it gives light."""
    H, W = s.on.shape; lv = np.digitize(heat, (0.035, 0.24, 0.47, 0.70, 0.90))
    if s.glow is None: s.glow = Sheet(W, H, s.ox, s.oy)
    for n in range(1, 6): m = lv == n; s.rgb[m] = FLAME[n]; s.on |= m; s.glow.on |= m; s.glow.rgb[m] = FLAME[n]


def blaze(s, x0, y0, t, tongues, clear=None, sparks=3, seed=0):
    """Fire over a sheet, its root at (x0, y0), with sparks over it."""
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; heat = heat_of(s, x0, y0, t, tongues); burn(s, heat if clear is None else np.where(clear(xx - s.ox, yy - s.oy), heat, 0))
    for k in range(sparks):
        u = (t + k / max(1, sparks) + 0.13 * k) % 1.0; g = max(q[2] for q in tongues); px, py = int(round(x0 + (k - (sparks - 1) / 2) * 4.6 + 3.2 * np.sin(TAU * u + k * 2 + seed))), int(round(y0 - g * 0.8 - g * 0.8 * u))
        if clear is None or clear(px, py): shine(s, px, py, FLAME[4 if u < 0.45 else 2])


def embers(p, t, hot=0.0): return 2.2 * (field(p[:, 0] * 1.0 + 50, p[:, 1] * 1.5 + 50, 1.7, 5) - 0.5) + 0.7 * np.sin(TAU * (t + field(p[:, 0] + 20, p[:, 1] * 1.4 + 20, 3.0, 8))) + hot


# ------------------------------------------------------------------------------------------------------------ stonework

def coursed(c, x0, x1, z0, z1, front, of=("stone", "warm", "blue"), tall=6.4, broad=(7.5, 12.5), out=2.3, skip=None, seed=1, back=None, lift=0.0, soft=2.5):
    """A wall of field stones, laid in courses as well as they would lie: each a stone of its own, rounded, a little higher or lower, further in or out than the next. `front(z)` where the wall's face is; `skip(x, z, w, h)` where none is to be."""
    r = np.random.default_rng(seed); n = max(1, int(round((z1 - z0) / tall))); hs = r.uniform(0.82, 1.18, n); hs = hs / hs.sum() * (z1 - z0); z = z0
    for q in hs:
        a, b = x0(z + q / 2) if callable(x0) else x0, x1(z + q / 2) if callable(x1) else x1; x = a; ws = []
        while x < b - 0.1: w = min(r.uniform(*broad), b - x); w = b - x if b - x - w < broad[0] * 0.55 else w; ws.append((x, w)); x += w
        for x, w in ws:
            cx, cz = x + w / 2, z + q / 2
            if skip is not None and skip(cx, cz, w, q): continue
            y = front(cz); d = r.uniform(-0.5, 0.6); deep = 0 if back is None else back(cx, w) if callable(back) else back; c.group(k=0.6).box((cx + r.uniform(-0.2, 0.2), y - 1.6 + d - deep, cz), (w / 2 - 0.32, 2.4 + deep, q / 2 - 0.3), of[r.choice(len(of), p=(0.5, 0.3, 0.2)[:len(of)])], soft=min(soft, q / 2 - 0.5), tone=r.uniform(-0.55, 0.45) + lift, roll=r.uniform(-2.5, 2.5), tex=rough(0.32, 2.4, int(r.integers(90))))
        z += q


STONES = {"stone": (STONE, STONE_HOT), "warm": (WARMSTONE, STONE_HOT), "blue": (BLUESTONE, STONE_HOT), "slab": (SLAB, STONE_HOT), "mortar": (MORTAR, MORTAR_HOT), "soot": (SOOT, SOOT_HOT), "oak": (OAK, OAK_HOT), "bark": (BARK, BARK_HOT), "cut": CUTWOOD, "iron": (IRON, IRON_HOT), "brass": BRASS, "copper": COPPER, "cream": CREAM, "wax": WAX, "red": RED, "green": GREEN, "leaf": LEAFGREEN,
          "gold": GOLD, "rust": RUSTLEAF, "ember": R("4a1a16", "8e2a1c", "d24a1e", "f27a24", "fbab36", "ffd75c", "fff3b0"), "walnut": WALNUT, "coal": R("1b161c", "241c20", "302426", "43302c", "5b4034", "775442", "967058")}


def rings_of(cx, cz, r): return lambda p, n, along: np.where(np.mod(np.hypot(p[:, 0] - cx + 0.3, p[:, 2] - cz - 0.2), 1.5) < 0.55, -0.95, 0.25)


MOUTH = (17.4, 10.6)


def hearth_stone(t=0.0):
    """All of the great hearth that is not fire: it stands still."""
    c = K.Carve(); r = np.random.default_rng(5); A, Z = MOUTH                                                       # the mouth's half breadth, and where its arch begins
    for k, (a, b) in enumerate(((-40, -25), (-25, -9), (-9, 7), (7, 23), (23, 40))): c.group(k=0.8).block(a + 0.3, b - 0.3, -3, 9.2 - 0.6 * (k in (0, 4)), -2, 2.8, "slab", soft=1.3, tone=r.uniform(-0.25, 0.25) - 1.7 * (k == 0), tex=rough(0.4, 3.0, 20 + k))
    inside = lambda x, z, e=0.0: (np.abs(x) < A + e) & (z < Z) | (np.hypot(x, z - Z) < A + e)
    c.group(k=0.3).block(-36.0, 36.0, -19, -2.4, 0, 35, lambda p, n, along: np.where(inside(p[:, 0], p[:, 2], 0.4), "soot", "mortar"), soft=0.4); c.limb((0, -15.5 + 3, Z, A), (0, 12, Z, A), "soot", op=K.CUT, k=0.2); c.block(-A, A, -15.5, 12, -4, Z, "soot", op=K.CUT, k=0.2, soft=0.3)
    c.limb((-29.8, -13, 7.4, 4.9), (-29.8, 8, 7.4, 4.9), "soot", op=K.CUT, k=0.2); c.block(-34.7, -24.9, -17, 8, 2.8, 7.4, "soot", op=K.CUT, k=0.2, soft=0.3)
    niche = lambda x, z, w, h: abs(x + 29.8) < 5.7 and z < 13.0
    coursed(c, -36.4, 36.4, 2.6, 33.6, lambda z: 0.0, lift=0.15, skip=lambda x, z, w, h: bool(inside(np.array(abs(x) - w * 0.32), np.array(z - h * 0.2), 4.4)) or niche(x, z, w, h), seed=11, tall=6.2)
    m = 11; q = A + 2.9                                                                                              # the ring of set stones round the mouth, its keystone the largest
    for k in range(m):
        a = np.pi * (k + 0.5) / m; key = k == m // 2; f = K.Frame((q * np.cos(a), -0.4 + 0.5 * key, Z + q * np.sin(a)), K.turn(0, 0, 0)); u = np.array([np.cos(a), 0, np.sin(a)]); v = np.array([-np.sin(a), 0, np.cos(a)]); f.A = np.stack([u, np.array([0, 1, 0]), v], 1); c.group(f, k=0.5).box((0.5 * key, 0, 0), (3.0 + 0.9 * key, 2.6, np.pi * q / m / 2 - 0.22), "slab" if k % 2 else "warm", soft=1.1, tone=r.uniform(-0.25, 0.35), tex=rough(0.35, 2.0, 40 + k))
    for e in (-1, 1):
        for k, (z0, z1) in enumerate(((2.8, 7.0), (7.0, Z))): c.group(k=0.5).block(min(e * A, e * (A + 6.2)) + 0.2, max(e * A, e * (A + 6.2)) - 0.2, -3.0, 2.2, z0 + 0.15, z1 - 0.15, "warm" if (k + (e > 0)) % 2 else "slab", soft=1.1, tone=r.uniform(-0.2, 0.3))
    for x, z, q in ((-32.3, 5.2, 2.3), (-27.4, 5.1, 2.35), (-29.8, 9.2, 2.3)):                                       # wood for the evening: three round ends, and what fits between
        c.group(k=0.1).limb((x, -12, z, q), (x, -2.2 - q, z, q), "bark").disc((x, -1.7, z), q - 0.05, 0.75, lambda p, n, along, x=x, z=z, q=q: np.where(np.hypot(p[:, 0] - x, p[:, 2] - z) > q - 0.75, "bark", "cut"), pitch=90, tone=0.55, tex=lambda p, n, along, x=x, z=z: np.where(np.abs(np.hypot(p[:, 0] - x, p[:, 2] - z) - 0.95) < 0.35, -1.2, 0))
    # what burns, and what it lies on
    c.group(k=1.5).egg((0, -6.6, 1.2), (13.6, 6.4, 2.0), "coal", tex=lambda p, n, along: 1.6 * (field(p[:, 0] + 50, p[:, 1] * 1.4 + 50, 1.6, 5) - 0.5))
    for e in (-1, 1): c.group(k=0.6).limb((e * 11.6, 0.6, 1.4, 0.95), (e * 11.6, 0.6, 8.6, 0.85), "iron", tone=0.4).limb((e * 11.6, 0.6, 3.6, 0.9), (e * 10.6, -11, 3.6, 0.9), "iron"); c.group().egg((e * 11.6, 0.8, 10.0), (1.35, 1.35, 1.35), "brass", tone=0.0)
    for a, b, g in (((-13.6, -3.2, 5.0), (13.2, -2.2, 4.6), 2.4), ((-12.4, -10.0, 4.4), (12.8, -9.6, 4.8), 2.5), ((-11.4, -5.0, 6.4), (6.0, -8.6, 8.2), 2.1)): c.group(k=0.3).limb((*a, g), (*b, g), lambda p, n, along: np.where(np.abs(n[:, 0]) > 0.72, "cut", "bark"), tex=lambda p, n, along: np.where(np.abs(n[:, 0]) > 0.72, 0, -1.0 * (field(p[:, 0] * 0.8 + 50, p[:, 2] * 2 + 50, 1.5, 9) > 0.6)))
    # the beam over it, on two brackets
    for e in (-1, 1): c.group(k=1.4).block(e * 29.4 - 2.6, e * 29.4 + 2.6, -2, 3.4, 27.2, 34, "oak", soft=1.1, tone=-0.2).egg((e * 29.4, 2.4, 28.6), (2.3, 2.0, 2.4), "oak")
    c.group(k=0.6).block(-38.4, 38.4, -15, 6.0, 33.4, 39.2, "oak", soft=1.3, tex=grain, tone=0.15); H0 = 39.2
    # the breast over the beam, and the crown one looks down into
    half = 20.6; slope = lambda z: float(np.clip((54.4 - z) / 15.2, 0, 1)); wide = lambda z: half + 11.5 * slope(z) ** 0.85; face = lambda z: -4.7 + 2.9 * slope(z)
    for z0, z1 in ((H0 - 1, 43.2), (43.2, 47.0), (47.0, 50.8), (50.8, 54.6)): w = wide(z1) - 1.6; c.group(k=0.2).block(-w, w, -19.2, face(z1) - 2.2, z0, z1, "mortar", soft=0.3)
    c.block(-13, 13, -14.6, -8.6, 45, 70, "soot", op=K.CUT, k=0.2, soft=1.0); coursed(c, lambda z: -wide(z), wide, H0, 54.4, face, seed=23, tall=5.1, broad=(6.4, 11), back=lambda x, w: 0.2 if abs(x) - w / 2 < 13.0 else 4.4, lift=0.75, soft=2.0)
    for x0, x1, y0, y1 in ((-20.8, -12.4, -20.2, -13.2), (-12.4, -3.0, -20.2, -14.8), (-3.0, 6.0, -20.2, -14.8), (6.0, 13.6, -20.2, -14.8), (13.6, 20.8, -20.2, -12.6), (-20.8, -13.0, -13.2, -8.4), (13.2, 20.8, -12.6, -7.8), (-20.8, -11.4, -8.4, -2.8), (-11.4, -1.6, -8.4, -2.8), (-1.6, 7.0, -8.4, -2.8), (7.0, 15.4, -8.4, -2.8), (15.4, 20.8, -7.8, -2.8)):
        c.group(k=0.5).block(x0 + 0.25, x1 - 0.25, y0 + 0.25, y1 - 0.25, 54.4, 58.2 + r.uniform(-0.3, 0.4), ("slab", "warm", "stone")[r.choice(3, p=(0.5, 0.3, 0.2))], soft=1.3, tone=r.uniform(-0.55, -0.05), tex=rough(0.4, 2.6, int(r.integers(90))))
    # what is on the beam: candles, a clock, books, a jug of twigs, the mole carved in walnut, ivy that hangs over its end
    for x, y, h_ in ((-34.4, 1.8, 6.2), (-31.0, 3.2, 4.0), (34.6, 1.6, 5.4), (31.4, 3.2, 3.4)): c.group(k=0.7).turned((x, y, H0), [(0, 2.0), (0.8, 2.0)], "brass", tone=0.3).turned((x, y, H0), [(0.6, 1.25), (h_, 1.1)], "wax", tone=0.6)
    q = -12.6; c.group(k=0.6).block(q - 4.6, q + 4.6, -3.4, 1.8, H0, H0 + 1.8, "walnut", soft=0.6, tone=0.4).block(q - 3.7, q + 3.7, -3.2, 1.0, H0 + 1.4, H0 + 8.0, "walnut", soft=1.4, tone=0.5).egg((q, -1.2, H0 + 8.0), (3.5, 2.0, 2.2), "walnut", tone=0.5); c.group().disc((q, 1.2, H0 + 5.4), 2.7, 0.5, "cream", pitch=90, tone=0.5); c.group().ring((q, 1.3, H0 + 5.4), 2.9, 0.5, "brass", pitch=90, tone=0.6)
    for k, (x, w, h_, col) in enumerate(((11.4, 1.05, 6.8, "red"), (13.6, 1.15, 7.6, "green"), (16.0, 1.05, 6.2, "gold"))): c.group().block(x - w, x + w, -3.2, 1.4, H0, H0 + h_, col, soft=0.5, tone=0.2, tex=lambda p, n, along, h_=h_: np.where(np.abs(p[:, 2] - H0 - h_ + 1.9) < 0.45, 1.6, 0))
    c.group(k=1.4).egg((23.4, 0.4, H0 + 2.7), (3.9, 2.7, 2.8), "walnut", tone=0.5).egg((26.8, 1.4, H0 + 2.2), (1.9, 1.6, 1.5), "walnut", tone=0.5); c.group().egg((28.7, 1.8, H0 + 2.4), (0.95, 0.9, 0.9), "red", tone=1.2); c.group(k=0.8).egg((22.8, -0.2, H0 + 5.6), (2.5, 2.0, 1.4), "red", tone=0.5).egg((21.0, 0.6, H0 + 5.0), (1.1, 1.0, 1.0), "cream", tone=0.5)
    c.group(k=0.8).turned((-24.4, -0.4, H0), [(0, 1.9), (2.4, 3.0), (5.2, 2.4), (6.4, 1.6), (7.4, 2.1)], "green", tone=0.4)
    for k, (x, y, z, q) in enumerate(((-27.8, -1.6, 13.0, 1.5), (-25.0, -2.0, 15.4, 1.6), (-22.2, -1.4, 13.8, 1.5), (-20.8, 0.4, 11.0, 1.3), (-28.6, 0.6, 10.4, 1.3))): c.group(k=0.4).limb((-24.4, -0.4, H0 + 6, 0.4), (x, y, H0 + z - 1, 0.35), "bark", tone=0.6); c.group(k=0.5).egg((x, y, H0 + z), (q * 1.25, q, q), ("gold", "rust", "red")[k % 3], tone=0.5).egg((x + 1.2, y + 0.3, H0 + z - 1.5), (q, q * 0.8, q * 0.8), ("rust", "gold", "gold")[k % 3], tone=0.3)
    # a rope of autumn leaves under the beam's edge
    for k in range(50):
        x = -36.4 + 72.8 * k / 49; hang = 3.8 * np.sin(np.pi * ((x + 36.4) / 18.2 % 1.0)) ** 0.8; o = r.uniform(-0.5, 0.5); col = ("gold", "rust", "red", "rust", "gold", "red", "leaf", "rust")[k * 3 % 8]; c.group(k=0.3).egg((x + o, 6.5 + r.uniform(-0.2, 0.7), 34.2 - hang + r.uniform(-0.8, 0.8)), (1.55, 0.9, 1.3), col, tone=r.uniform(0.0, 0.9), roll=r.uniform(-60, 60))
    for x in (-36.6, -18.2, 0, 18.2, 36.6): c.group(k=0.4).egg((x, 7.0, 35.0), (1.5, 1.0, 1.5), "red", tone=1.0).egg((x - 1.3, 7.0, 33.2), (0.8, 0.7, 1.6), "red", tone=0.6, roll=20).egg((x + 1.3, 7.0, 33.2), (0.8, 0.7, 1.6), "red", tone=0.6, roll=-20)
    # the house's sign on the breast: a round of oak, a ring of brass
    f = K.Frame((0, -4.0, 49.4)); c.group(f, k=0.4).disc((0, 0, 0), 6.4, 1.0, "green", pitch=90, tone=-0.1); c.group(f).ring((0, 0.5, 0), 6.4, 0.95, "brass", pitch=90, tone=0.3)
    c.fire((0, -4.0, 13.0), 17); c.fire((0, 0.0, 6.0), 5.5); c.fire((0, -10.6, 46.0), 7)
    s = K.seen(c, STONES, 104, 22, 14, 62); s.glow = None
    # by hand: the hands of the clock, the mole on the sign
    y = lambda yy, zz: int(round(yy - zz))
    for dx, dz in ((0, 0), (0, 1), (1, 0)): s.put(dx - 13, y(1.4, H0 + 5.4) - dz, OAK[0])
    m = ["...mmm...", ".mmllmm..", "mmmmmmmmp", "dmmmmkmpP", ".dPdddPd."]; s.rows(-4, y(-3.2, 49.4) - 2, m, {"d": hexc("#3a3142"), "m": hexc("#6d6076"), "l": hexc("#8d8096"), "p": hexc("#e898a2"), "P": hexc("#f8bcbe"), "k": hexc("#2b2430")})
    s.beam = H0; return s


CANDLES = ((-34.4, 1.8, 6.2), (-31.0, 3.2, 4.0), (34.6, 1.6, 5.4), (31.4, 3.2, 3.4))
HEARTHFIRE = ((-10.2, 1.9, 9.0, 1.3, 1), (-6.2, 2.5, 14.5, 1.8, 1), (-0.8, 3.4, 21.0, 2.3, 1), (4.6, 2.8, 16.5, 1.9, 1), (9.0, 2.1, 10.5, 1.5, 1), (-3.4, 2.4, 13.0, 1.3, 2), (2.2, 2.4, 12.0, 1.3, 2))


def copy_of(s): o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; o.cast = s.cast; o.glow = None; return o


_kept = {}


def hearth(t=0.0):
    """The great hearth: a mouth of set stones with logs on iron dogs, wood in a niche beside it, a beam of oak with a life's worth of things on it, and a breast of field stones one looks down into."""
    if "hearth" not in _kept: _kept["hearth"] = hearth_stone()
    s_kept = _kept["hearth"]; s = copy_of(s_kept); A, Z = MOUTH; mouth = lambda x, y: (np.abs(np.asarray(x)) < A - 0.6) & (np.asarray(y) > -32) & ((-np.asarray(y) < Z + 2) | (np.hypot(np.asarray(x), -np.asarray(y) - Z - 1.0) < A - 0.4))
    still = copy_of(s); front = s_kept.y > -5.4                                                                       # what lies before the fire: the first log, the irons
    blaze(s, 0, -9, t, HEARTHFIRE, clear=mouth, sparks=2)
    s.rgb[front], s.on[front] = still.rgb[front], still.on[front]; s.glow.on &= ~front
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, Y = xx - s.ox, yy - s.oy; heat = field(X + 50.0, Y * 1.5 + 50.0, 1.7, 5) + 0.10 * np.sin(TAU * (t + field(X + 20.0, Y + 20.0, 3.0, 8)))      # the wood glows in its cracks, and the coals under it
    lies = (np.abs(X) < 13.4 - 0.12 * Y ** 2 * (Y > -4)) & (s_kept.y > -10) & (s_kept.y < 0.4) & (Y > -13) & (Y < 0) & s_kept.on & np.isin(s_kept.kind, [s_kept.names.index(q) for q in ("bark", "coal") if q in s_kept.names])
    for lo, c in ((0.66, 1), (0.71, 2), (0.77, 4)): m = lies & (heat > lo); s.rgb[m] = FLAME[c]; s.glow.rgb[m] = FLAME[c]; s.glow.on |= m
    for k, (x, y, h_) in enumerate(CANDLES):                                                                         # a flame on each candle
        X, Y = int(np.floor(x)), int(round(y - s_beam(s) - h_)); lean = int(round(0.7 * np.sin(TAU * (t + 0.3 * k)))); shine(s, X, Y - 1, FLAME[5]); shine(s, X, Y - 2, FLAME[4]); shine(s, X + lean, Y - 3, FLAME[3])
    return s


def s_beam(s): return 39.2
def _r(k, salt): return float(specks(np.array([k * 7 + 3]), np.array([salt * 13 + 1]), 77)[0])


# ------------------------------------------------------------------------------------------------------------ the mole

FUR = R("2e2838", "3f3649", "554a60", "6e6178", "8b7d92", "aa9cae", "cdc1cc"); MUZZLE = R("5c4c56", "7a6870", "9c888b", "bdaaa6", "dbcbc0", "efe3d6", "fcf5ea"); PINK = R("7c3a50", "a4536a", "cb7486", "e898a2", "f8bcbe", "ffdcd8", "fff2ec")
VELVET = R("4a1a28", "772638", "a63640", "cc4c48", "e36c56", "f39a78", "fdcaa6"); PIPING = R("6a3f1a", "8f5c20", "b9842c", "dba83c", "f0c858", "fce28a", "fff6c8"); TEAL = R("1f3f48", "2c5a62", "3f7a7e", "5d9a97", "86bab0", "b4d6c8", "e0f0e2"); INDIGO = R("2a2a4a", "3a3f68", "505a88", "6d7aa6", "93a0c2", "bcc6da", "e4e8ee")
FURRY = {"fur": FUR, "muzzle": MUZZLE, "pink": PINK, "velvet": VELVET, "piping": PIPING, "cream": CREAM, "red": RED, "teal": TEAL, "gold": GOLD, "rust": RUSTLEAF, "indigo": INDIGO, "leaf": LEAFGREEN, "claw": CREAM}
PATCHES = ("teal", "gold", "indigo", "cream", "rust", "leaf", "red")


def quilt(cx, cz, wide=7.4, deep=5.6):
    """A quilt of patches over something round that lies along the y axis: which patch a place is of, and how it is puffed up between its seams."""
    def uv(p): u = np.arctan2(p[:, 0] - cx, p[:, 2] - cz + 4) * 17.0; return u + 300 + wide / 2, p[:, 1] + 300 - 11.4 + 0.0
    def of(p, n, along): u, v = uv(p); i, j = np.floor(u / wide).astype(int), np.floor(v / deep).astype(int); return np.array(PATCHES)[(i * 2 + j * 3 + 2) % len(PATCHES)]
    def tex(p, n, along):
        u, v = uv(p); a, b = np.mod(u, wide) / wide, np.mod(v, deep) / deep; i, j = np.floor(u / wide).astype(int), np.floor(v / deep).astype(int); k = (i * 2 + j * 3 + 2) % len(PATCHES); seam = np.minimum(np.minimum(a, 1 - a) * wide, np.minimum(b, 1 - b) * deep); puff = 1.1 * (np.sin(np.pi * a) * np.sin(np.pi * b)) - 0.45
        dots = (k % 4 == 1) & (np.hypot(np.mod(u, wide) - wide / 2, np.mod(v, deep) - deep / 2) < 1.15); lines = (k % 4 == 2) & (np.abs(np.mod(u, 2.5) - 1.2) < 0.55); return np.where(seam < 0.55, -1.25, puff + 1.0 * dots - 0.75 * lines)
    return of, tex


def mole_shape(b):
    """The mole with so much of a breath in him, from 0 to 1."""
    c = K.Carve(2); y0 = -16.0; q = 0.9 * b
    c.group(k=2.0).ring((0, y0, 4.8), 22.4, 5.4, "velvet", narrow=0.70, tex=lambda p, n, along: np.where(np.abs(np.mod(along * 14 / TAU + 0.25, 1.0) - 0.5) < 0.07, -1.1, 0.25 * np.cos(along * 14)), tone=0.1).egg((0, y0, 4.0), (22, 15.5, 5.4), "velvet", tone=-0.4)
    c.group().ring((0, y0, 3.2), 27.2, 0.75, "piping", narrow=0.735, tone=0.4)
    c.group(k=4.0).egg((0, -20.5, 14.4 + q), (17.8 + 0.3 * b, 12.2, 11.4 + q), "fur")
    # his quilt, drawn up to his ears: it lies on him everywhere, over his back, over the back of his head and down both his sides on to the cushion, and its hem is of it (the owner, 25 December 2026: "looks a bit weird that cloth floating around it")
    of, tex = quilt(0, 14.4 + q); about = lambda p: (p[:, 1] > -13.0) & ((p[:, 0] / 13.4) ** 2 + ((p[:, 2] - 15.4 - 0.5 * q) / 9.8) ** 2 < 1.26); hem = lambda p, n, along: np.where(about(p), "indigo", of(p, n, along)); sewn = lambda p, n, along: np.where(about(p), 0.5 - 0.9 * (np.mod(np.arctan2(p[:, 0], p[:, 2] - 15) * 5.2 + 40, 1.0) < 0.2), tex(p, n, along))
    Q = c.group(k=3.2); Q.egg((0, -21.0, 14.4 + q), (19.0 + 0.3 * b, 13.2, 12.4 + q), hem, tex=sewn, tone=0.15).egg((0, -4.6, 15.4 + 0.5 * q), (14.5, 10.6, 10.8), hem, tex=sewn, tone=0.15)
    for x in (-1, 1): Q.egg((x * 15.4, -16.0, 8.6), (6.0, 9.0, 6.2), hem, tex=sewn, tone=0.05)
    Q.block(-40, 40, -60, -8.0, 3.0, 60, hem, op=K.KEEP, k=2.6, soft=2.4)
    # his head, his chin on the edge of the cushion
    h = K.Frame((0, 0, 0.5 * q)); face = lambda p, n, along: np.where(np.hypot((p[:, 0] + 1.8) / 6.2, (p[:, 1] - p[:, 2] + 4.4) / 6.6) < 1, "muzzle", "fur")
    c.group(h, k=5.0).egg((0, -4.0, 15.6), (13.4, 9.6, 9.8), face, tone=0.1, tex=rough(0.35, 2.0, 5)).limb((-0.8, 3.0, 13.6, 6.0), (-2.4, 9.2, 11.8, 3.3), face)
    c.group(h, k=0.8).egg((-2.9, 12.6, 12.6), (3.0, 2.0, 2.2), "pink", tone=0.5)
    for x, y, turned_ in ((12.6, 3.4, 10), (-15.2, 2.6, -14)):                                                       # his hands over the edge: broad, pink, made for digging, and quite still
        f = K.Frame((x, y, 10.0), K.turn(turned_)); c.group(f, k=1.4).egg((0, 0, 0), (5.4, 4.6, 2.9), "pink", tone=0.1)
        for k in range(4): c.limb((2.5 * (k - 1.5), 2.6, -0.2, 1.7), (3.1 * (k - 1.5), 6.2 - 0.4 * abs(k - 1.5), -2.6, 1.3), "pink", tone=0.15, k=0.5)
        for k in range(4): c.group(f, k=0.3).limb((3.1 * (k - 1.5), 6.9 - 0.4 * abs(k - 1.5), -3.4, 1.05), (3.2 * (k - 1.5), 7.5 - 0.4 * abs(k - 1.5), -5.0, 0.6), "claw", tone=0.5)
    # a nightcap, worn at the back of his head, that has slipped to one side
    n_ = c.group(h, k=2.2); stripe = lambda p, n, along: np.where(np.mod(along * 4.6 + 0.1, 1.0) < 0.5, "red", "cream"); n_.bent((3.0, -8.0, 22.6, 6.8), (12.6, -9.0, 26.0, 4.7), (20.4, -4.0, 15.4, 2.0), stripe, tone=0.1); c.group(h, k=0.5).ring((2.2, -5.8, 21.4), 7.7, 1.9, "cream", pitch=-38, roll=14, narrow=0.84, tone=0.35, tex=lambda p, n, along: 1.2 * (field(along * 6 + 40, p[:, 2] + 40, 1.0, 3) - 0.5))
    c.group(h, k=0.5).egg((21.8, -1.4, 12.2), (3.3, 3.0, 3.1), "cream", tone=0.55, tex=rough(0.7, 1.3, 9)); return c


def mole(t=0.0):
    """The mole of the Sleepy Mole, asleep on his cushion by the fire, a quilt over his back and a cap that has slipped; he breathes, slowly, and at the end of a breath there is a bubble at his nose."""
    b = 0.5 - 0.5 * np.cos(TAU * t); s = K.seen(mole_shape(b), FURRY, 72, 38, 14, 40); q = int(round(0.45 * b)); eye = hexc("#241f2b"); at = lambda x, y, c: s.put(x, y - q, c)
    for x, y in ((-10, -15), (-9, -14), (-8, -14), (-7, -14), (-6, -15)): at(x, y, eye)                              # two eyes, shut
    for x, y in ((3, -15), (4, -14), (5, -14), (6, -14), (7, -15)): at(x, y, eye)
    for x, y in ((-11, -12), (-10, -12), (-10, -11), (-9, -11), (6, -11), (7, -11), (7, -12), (8, -12)): at(x, y, PINK[2])                # and red cheeks
    at(-4, 0, PINK[1]); at(-2, 0, PINK[1])
    r = 0.6 + 2.5 * max(0.0, np.sin(np.pi * np.clip((t - 0.45) / 0.45, 0, 1))) if 0.45 < t < 0.90 else 0.0           # the bubble: out with the breath, and gone
    if r > 1.0:
        cx, cy = -5.4 - r * 0.7, 1.6 - q + r * 0.3; H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; d = np.hypot(xx - s.ox + 0.5 - cx, yy - s.oy + 0.5 - cy); ring_ = np.abs(d - r) < 0.62; full = d < r; s.rgb[full] = hexc("#8fb2bc"); s.rgb[full & (xx - s.ox + yy - s.oy + 1 > cx + cy + r * 0.5)] = hexc("#aecdd3"); s.rgb[ring_] = hexc("#d8eeee"); s.on |= ring_ | full; s.put(int(np.floor(cx - r * 0.45)), int(np.floor(cy - r * 0.45)), hexc("#ffffff"))
    return s


# ------------------------------------------------------------------------------------------------------------ the fire outside

FIELDFIRE = {**STONES, "ash": R("2a2428", "3a3236", "4d4346", "63575a", "7d7070", "9a8c88", "bab0a8"), "grass": R("2a4434", "3f6038", "5a7d3e", "7b9c48", "a0b956", "c6d474", "e8eca4")}


def camp_stone():
    """The ring of the fire outside and all in it that is not fire: boulders, each its own, logs that lean together over a bed of embers, a kettle keeping warm on a flat stone."""
    c = K.Carve(3); r = np.random.default_rng(8); y0 = -15.0
    c.group(k=1.0).egg((0, y0, 0.2), (17.0, 11.6, 1.5), "ash", tex=lambda p, n, along: 1.3 * (field(p[:, 0] + 50, p[:, 1] * 1.4 + 50, 2.2, 5) - 0.5) + 0.6 * (specks(np.floor(p[:, 0] + 60).astype(int), np.floor(p[:, 1] + 60).astype(int), 4) > 0.9))
    n = 12
    for k in range(n):
        a = TAU * (k + 0.5 * r.uniform(-0.3, 0.3)) / n + 0.13; g = r.uniform(0.88, 1.18); x, y = 19.6 * np.cos(a), y0 + 13.2 * np.sin(a); of = ("stone", "warm", "blue", "slab")[r.choice(4, p=(0.4, 0.3, 0.15, 0.15))]; o = r.uniform(-0.35, 0.35); w = r.uniform(-30, 30)
        c.group(k=2.2).box((x, y, 2.4 * g), (4.8 * g, 3.2 * g, 2.9 * g), of, soft=2.4, tone=o, yaw=w, tex=rough(0.4, 2.4, int(r.integers(90)))).box((x + r.uniform(-1.6, 1.6), y - 0.3, 4.0 * g), (3.2 * g, 2.2 * g, 2.1 * g), of, soft=1.9, tone=o, yaw=w + 20)
        if k % 3 == 1: c.group(k=0.5).egg((x * 1.02 - 0.8, y - 1.0, 6.0 * g), (2.6, 1.6, 0.9), "leaf", tone=0.2, tex=rough(0.8, 1.2, k))
    for k in range(6):                                                                                                # logs, leaning together
        a = TAU * k / 6 + 0.42; q = 12.0 + r.uniform(-1.0, 1.0); foot = (q * np.cos(a), y0 + 0.74 * q * np.sin(a), 2.0); head = (-1.8 * np.cos(a), y0 - 1.6 * np.sin(a), 8.6 + r.uniform(-1.4, 1.2)); d = np.array(head) - np.array(foot); tip = np.array(foot) - 0.09 * d
        c.group(k=0.4).limb((*foot, 2.35), (*head, 1.75), lambda p, n, along: np.where(along > 0.62, "coal", "bark"), tex=bark).limb((*tip, 2.0), (*foot, 2.05), "cut", tone=0.35)
    c.group(k=1.0).egg((24.6, -9.2, 0.8), (6.6, 4.8, 2.3), "slab", tone=0.1); c.group(k=0.8).turned((24.6, -9.6, 2.6), [(0, 3.4), (1.4, 4.9), (4.4, 5.1), (6.0, 3.8), (6.8, 3.4)], "iron", deep=0.86, tone=0.3).disc((24.6, -9.6, 9.6), 3.9, 0.6, "iron", narrow=0.86, tone=0.9).egg((24.6, -9.6, 10.9), (1.1, 1.1, 1.1), "brass", tone=0.4); c.group(k=0.6).bent((19.4, -9.0, 5.6, 1.2), (16.6, -8.4, 7.0, 0.95), (15.8, -7.8, 9.4, 0.8), "iron", tone=0.6); c.group(k=0.4).bent((20.4, -9.6, 9.4, 0.6), (24.6, -9.6, 18.0, 0.6), (28.8, -9.6, 9.4, 0.6), "brass", tone=0.2)
    c.fire((0, y0 + 0.4, 9.0), 13); c.fire((0, y0, 18.0), 15); return K.seen(c, FIELDFIRE, 72, 34, 8, 40)


CAMPFIRE = ((-7.4, 2.8, 12.5, 1.7, 1), (-3.4, 3.8, 19.0, 2.2, 1), (1.4, 4.4, 24.5, 2.6, 1), (6.2, 3.2, 16.5, 2.0, 1), (-0.8, 3.6, 16.0, 1.4, 2), (4.0, 2.8, 12.5, 1.4, 2), (-10.4, 1.7, 7.5, 1.2, 1), (9.8, 2.0, 9.0, 1.3, 1))
CAMPLICKS = ((-5.6, 1.6, 7.0, 1.0, 1), (-1.6, 1.9, 9.0, 1.2, 2), (3.0, 1.7, 7.5, 1.0, 1), (6.4, 1.3, 5.0, 0.8, 2))
CAMPONE = ((-5.8, 1.6, 8.0, 1.0, 1), (-2.6, 2.3, 17.0, 1.2, 1), (1.2, 2.7, 20.0, 1.4, 1), (4.4, 1.9, 13.0, 1.1, 2), (7.0, 1.3, 5.5, 0.8, 2)); ONE = os.environ.get("FIRE") == "one"      # FIRE=one: its two flames grown together (shown to the owner on 25 December 2026 as "2")


def campfire(t=0.0):
    """A fire in a ring of boulders."""
    if "camp" not in _kept: _kept["camp"] = camp_stone()
    s_kept = _kept["camp"]; s = copy_of(s_kept); still = copy_of(s); names = s_kept.names; wood_ = np.isin(s_kept.kind, [names.index(q) for q in ("bark", "coal", "cut") if q in names]); front = (s_kept.y > -14.2) & s_kept.on; blaze(s, 0, -17, t, CAMPFIRE, sparks=4, clear=lambda x, y: np.ones(np.shape(x), bool)); s.rgb[front], s.on[front] = still.rgb[front], still.on[front]; s.glow.on &= ~front
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, Y = xx - s.ox, yy - s.oy; heat = field(X + 50.0, Y * 1.4 + 50.0, 1.7, 5) + 0.10 * np.sin(TAU * (t + field(X + 20.0, Y + 20.0, 3.0, 8))); near = np.hypot(X / 13.0, (Y + 15) / 9.0); ash = s_kept.kind == names.index("ash"); coal = s_kept.kind == names.index("coal")
    for lo, c in ((0.46, 1), (0.56, 2), (0.66, 3), (0.76, 4)): m = front & ((ash & (heat - 0.28 * near > lo - 0.10)) | (coal & (heat > lo + 0.12))); s.rgb[m] = FLAME[c]; s.glow.rgb[m] = FLAME[c]; s.glow.on |= m
    rocks = (s_kept.y > -7.6) & s_kept.on
    if ONE:                                                                                                           # the tongues before the logs go up over the place where the logs meet, and are there the same flame as the one behind
        behind, before = heat_of(s, 0, -17, t, CAMPFIRE), heat_of(s, 0, -10, t + 0.3, CAMPONE); before[rocks] = 0; over = front & (np.abs(X - 0.5) < np.clip((-16 - Y) * 1.3, 0, 7.5)) & (Y > -34)
        before = np.where((before > 0.035) | over, np.maximum(before, behind * np.clip((-17.0 - Y) / 9.0, 0, 1) * 0.92), 0); burn(s, np.where(before > 0.035, np.maximum(before, np.where(front, 0, behind)), 0)); return s
    ahead = copy_of(s); lit = s.glow.on.copy(); blaze(s, 0, -10, t + 0.3, CAMPLICKS, sparks=0); s.rgb[rocks], s.on[rocks] = ahead.rgb[rocks], ahead.on[rocks]; s.glow.on[rocks] = lit[rocks]   # and little ones that lick about the logs before them
    return s


def year_rings(cx, cy, r, deep=1.0): return lambda p, n, along: np.where(np.hypot(p[:, 0] - cx, (p[:, 1] - cy) / deep) > r - 0.9, -1.5, np.where(np.mod(np.hypot(p[:, 0] - cx + 0.7, (p[:, 1] - cy) / deep + 0.3), 1.9) < 0.55, -0.95, 0.30))


INDIGO_ = R("23233f", "31365a", "454f78", "61709a", "8796b4", "b2bed2", "dfe5ee")
SEATS = {**FIELDFIRE, "plaid": R("4c1c26", "71282c", "983833", "bd4e3c", "d96d4c", "ee9268", "fbbd92"), "dusk": INDIGO_, "cap": R("6a2a1c", "933c22", "bd5a2c", "dc7f3c", "f0a454", "fac882", "ffe8b8")}


def log_seat(k=0):
    """A log to sit on: its bark rough, its upper side hewn flat and worn, a knot, moss where nobody sits; one with a blanket over it, one with mushrooms at its foot."""
    c = K.Carve(30 + k); f = K.Frame((0, -5.4, 0), K.turn((-4, 5)[k])); worn = lambda p, n: (n[:, 2] > 0.86) & (p[:, 2] > 7.6); end = lambda n: np.abs(n[:, 0]) > 0.8; what = lambda p, n, along: np.where(worn(p, n) | end(n), "cut", "bark")
    def tex(p, n, along): return np.where(worn(p, n), -1.15 + 2.6 * (field(p[:, 0] / 8 + 40, p[:, 1] * 1.25 + 40, 1.0, 6 + k) - 0.5) - 1.0 * (np.abs(p[:, 1] - 0.4 - 0.5 * np.sin(p[:, 0] * 0.3 + k)) < 0.42) * (np.abs(p[:, 0] - 3 + 6 * k) < 8), np.where(end(n), np.where(np.mod(np.hypot(p[:, 1], p[:, 2] - 4.0), 1.6) < 0.5, -1.2, 0), 0.75 - 1.1 * (field(p[:, 0] * 0.55 + 40, np.arctan2(p[:, 2] - 4, p[:, 1]) * 4.4 + 40, 1.1, 14 + k) > 0.58)))
    g = c.group(f, k=0.7); g.limb((-17, 0, 4.1, 5.1), (17, 0, 4.0, 4.8), what, tone=0.35, tex=tex).egg((-6.4, 4.0, 4.4), (1.9, 1.4, 1.7), "bark", tone=0.5); g.block(-30, 30, -9, 9, 8.25, 16, "cut", op=K.CUT, k=0.9, soft=0.3); g.block(-15.0, 15.0, -12, 12, -4, 12, "cut", op=K.KEEP, k=0.2, soft=0.3)
    for x, y, q in ((-11.5, 4.0, 2.6), (4.6, 4.4, 2.2), (11.8, 4.0, 2.9)): c.group(f, k=0.8).egg((x, y, 1.0), (q, 1.3, 1.2), "leaf", tone=0.4, tex=rough(0.8, 1.2, int(q * 10)))
    if k == 0:
        down = lambda p: np.where(p[:, 2] > 7.4, p[:, 1], 12.6 - p[:, 2]); plaid = lambda p, n, along: np.where((np.mod(p[:, 0] + 30.6, 5.0) < 1.0) | (np.mod(down(p) + 30.4, 5.0) < 1.0), "cream", np.where((np.mod(p[:, 0] + 33.1, 5.0) < 1.0) & (np.mod(down(p) + 32.9, 5.0) < 1.0), "dusk", "plaid")); c.group(f, k=0.6).block(3.4, 13.0, -3.8, 5.0, 7.2, 9.2, plaid, soft=0.7, tone=-0.5).block(3.4, 13.0, 4.4, 5.9, 1.8, 8.8, plaid, soft=0.6, tone=0.5)
    else:
        for x, z, q in ((-13.6, 2.2, 1.7), (-11.0, 3.2, 2.1), (-9.4, 1.6, 1.2)): c.group(f, k=0.3).limb((x, 5.6, 0, 0.55), (x, 5.6, z, 0.5), "cream", tone=0.3).egg((x, 5.6, z + 0.5), (q, q * 0.9, q * 0.62), "cap", tone=0.5)
    return K.seen(c, SEATS, 46, 14, 6, 14)


def stump(k=0):
    """A block of a trunk to sit on: bark, a foot of roots, its rings, a crack."""
    c = K.Carve(40 + k); y0, D = -6.0, 0.84; r = np.random.default_rng(6 + k); furrow = lambda p, n, along: np.where(np.mod((np.arctan2((p[:, 1] - y0) / D, p[:, 0]) / TAU + 1) * 17 + 0.10 * p[:, 2], 1.0) < 0.26, -1.0, 0.25) + 0.6 * (field(p[:, 0] + 40, p[:, 2] + 40, 1.8, 3) - 0.5)
    g = c.group(k=1.6).turned((0, y0, 0), [(0, 7.0), (2.0, 6.3), (7.4, 6.2)], "bark", deep=D, tone=1.05, tex=furrow)
    for a in (0.5, 1.7, 2.9, 4.4): a += r.uniform(-0.25, 0.25); g.limb((4.4 * np.cos(a), y0 + 4.4 * D * np.sin(a), 1.9, 1.9), (8.4 * np.cos(a), y0 + 8.0 * D * np.sin(a), 0.3, 1.0), "bark", tone=0.8, tex=furrow)
    c.group(k=0.2).turned((0, y0, 0), [(6.6, 5.7), (7.7, 5.6)], "cut", deep=D, tone=-0.65, tex=lambda p, n, along: 1.25 * year_rings(0, y0, 5.7, D)(p, n, along) - 1.1 * ((np.abs(p[:, 1] - y0 - 0.5 * (p[:, 0] - 0.6)) < 0.4) & (p[:, 0] > 0.6)))
    if k: c.group(k=0.7).egg((-4.6, y0 + 3.6, 6.8), (2.4, 1.5, 1.0), "leaf", tone=0.45, tex=rough(0.8, 1.2, 5)).egg((5.4, y0 + 4.0, 0.8), (2.4, 1.4, 1.3), "leaf", tone=0.3, tex=rough(0.8, 1.2, 7))
    return K.seen(c, SEATS, 26, 14, 5, 13)


def log0(t=0.0): return log_seat(0)
def log1(t=0.0): return log_seat(1)
def stump0(t=0.0): return stump(0)
def stump1(t=0.0): return stump(1)


# ------------------------------------------------------------------------------------------------------------ the stalls in the yard

AWNINGS = (("red", "cream"), ("teal", "cream"))
STALLED = {**STONES, "teal": TEAL, "lamp": R("a85a1c", "d07a26", "f0a038", "fcc254", "ffe07c", "fff2b0", "fffce0"), "cedar": R("402726", "5e3a30", "7e523e", "9d6d50", "b98a66", "d3a881", "ebcba6"), "rope": R("5e4632", "80633f", "a28353", "c0a26c", "d8be8a", "ead8ac", "f8edd0")}
STRIPE = 7.25


def striped(two, trim=None):
    """Cloth in broad stripes down it, sewn, each a little fuller than its seams."""
    def of(p, n, along): v = np.array(two)[np.mod(np.floor((p[:, 0] + 200 * STRIPE + STRIPE / 2) / STRIPE), 2).astype(int)]; return v if trim is None else np.where(trim(p), "gold", v)
    def tex(p, n, along): a = np.mod((p[:, 0] + 200 * STRIPE + STRIPE / 2) / STRIPE, 1.0); return 0.55 * np.sin(np.pi * a) - 0.30 - 0.55 * ((a < 0.09) | (a > 0.93))
    return of, tex


def stall(awning=0, bare=True):
    """A cart to sell from on two wheels, its roof of striped cloth hung over a ridge pole and full of wind, scallops along its edge and a lamp at each corner; bare but for a folded cloth, or with room for what whoever is there lays out (tavern_wares.py). The board lies where it always lay."""
    c = K.Carve(5 + awning); two = AWNINGS[awning]; a = 25.0; r = np.random.default_rng(14 + awning)
    # the cart
    for e in (-1, 1):
        x = e * (a + 2.4); c.group(k=0.4).ring((x, -10, 7.4), 6.6, 1.15, "oak", yaw=90, pitch=90, tone=0.2, tex=lambda p, n, along: np.where(np.mod(along * 8 / TAU, 1.0) < 0.12, -0.9, 0)); c.f = K.Frame()
        for k in range(4): q = np.pi * k / 4 + 0.3; c.limb((x, -10 + 6.4 * np.cos(q), 7.4 + 6.4 * np.sin(q), 0.55), (x, -10 - 6.4 * np.cos(q), 7.4 - 6.4 * np.sin(q), 0.55), "oak")
        c.group().egg((x + e * 0.4, -10, 7.4), (1.5, 1.9, 1.9), "brass", tone=0.0)
    boards = lambda p, n, along: np.where(np.abs(np.mod(np.where(n[:, 2] > 0.6, p[:, 1], p[:, 2]) + 200.4, 4.0) - 0.2) < 0.45, -1.2, 0) + grain(p, n, along)
    c.group(k=0.4).block(-a, a, -20, -0.4, 4.6, 13.4, "cedar", soft=0.6, tex=boards); c.group(k=0.4).block(-a - 1.4, a + 1.4, -21.2, 1.2, 12.8, 15.4, "oak", soft=0.9, tone=0.1, tex=grain); c.group(k=0.2).block(-a + 1.2, a - 1.2, -19, -1.2, 14.2, 15.6, "walnut", soft=0.3, tex=boards, tone=0.35)
    for x in (-a + 2, a - 2): c.group().block(x - 1.5, x + 1.5, -3, 0.6, 0, 13, "oak", soft=0.7, tone=-0.1)
    of, tex = striped(two, trim=lambda p: (p[:, 2] < 6.4 + 0.45 * np.abs(np.mod(p[:, 0] + 200.5, 3.0) - 1.5)) & (p[:, 2] > 4.8)); c.group().drape(-10.9, 10.9, 4.6, 15.6, lambda X, Z: 1.0 + 0.35 * np.sin(X * 0.9) * (15.6 - Z) / 11, of, thick=0.5, tex=tex, tone=0.2)
    if bare: c.group(k=0.5).block(-a + 4, -a + 16, -15, -5.4, 15.4, 18.4, "cream", soft=1.3, tone=-0.35, tex=lambda p, n, along: np.where((n[:, 1] > 0.5) & (np.mod(p[:, 2], 1.5) < 0.5), -0.9, 0)); c.group().block(-a + 8.6, -a + 11.2, -15.2, -5.2, 17.8, 18.8, two[0], soft=0.4)
    # its posts, and the roof: a tent of four slopes over a short ridge, the stripes running up it from the edge
    X1, Yc, By, eaves, tall, hip = 31.5, -38.0, 13.0, 35.6, 9.6, 17.5; Y1 = Yc + By
    for x in (-a - 1.6, a + 1.6): c.group(k=0.5).limb((x, -27.4, 0, 1.35), (x, -27.4, 36, 1.25), "oak", tone=0.2).ring((x, -27.4, 19.4), 1.5, 0.6, "rope", tone=0.6).ring((x, -27.4, 20.8), 1.5, 0.6, "rope", tone=0.6)
    def inward(X, Y): u, v = (X1 - np.abs(X)) / hip, (By - np.abs(Y - Yc)) / By; k = 0.10; m = np.clip(0.5 + 0.5 * (v - u) / k, 0, 1); return np.clip(v + (u - v) * m - k * m * (1 - m) * 1.0, 0, 1), u, v
    def lane(X, Y): d, u, v = inward(X, Y); side = u < v; along = np.where(side, np.sign(X) * (X1 + 200) + (Y - Yc) * By / np.maximum(By * (1 - np.clip(u, 0, 0.98)), 0.4) * np.where(X > 0, 1, -1), X * X1 / np.maximum(X1 - hip * np.clip(v, 0, 1), 1)); return d, along, side
    def high(X, Y): d, along, side = lane(X, Y); w = np.mod((along + 200 * STRIPE + STRIPE / 2) / STRIPE, 1.0); return eaves + tall * (0.86 * d + 0.14 * d ** 2.4) - 1.3 * np.sin(np.pi * d) + 0.75 * np.sin(np.pi * w) * (1 - 0.55 * d) * np.minimum(1, 0.15 + 5 * d) - 0.3
    def of(p, n, along_): return np.array(two)[np.mod(np.floor((lane(p[:, 0], p[:, 1])[1] + 200 * STRIPE + STRIPE / 2) / STRIPE), 2).astype(int)]
    def tex(p, n, along_): w = np.mod((lane(p[:, 0], p[:, 1])[1] + 200 * STRIPE + STRIPE / 2) / STRIPE, 1.0); return -0.45 * ((w < 0.08) | (w > 0.94))
    c.group().cloth(-X1, X1, Yc - By, Y1, high, of, thick=0.75, tex=tex, tone=0.30)
    for e in (-1, 1): c.group(k=0.6).limb((e * (X1 - hip - 0.4), Yc, eaves + tall, 0.9), (e * (X1 - hip - 0.4), Yc, eaves + tall + 3.0, 0.7), "brass", tone=0.3).egg((e * (X1 - hip - 0.4), Yc, eaves + tall + 3.8), (1.7, 1.7, 1.7), "brass", tone=0.6)
    foot = lambda x: 28.4 + 2.9 - 2.9 * np.abs(np.sin(np.pi * (x + X1) / (2 * X1) * 8.7)); of2, tex2 = striped(two, trim=lambda p: p[:, 2] < foot(p[:, 0]) + 1.15)
    c.group().drape(-X1, X1, 28.4, eaves + 0.5, lambda X, Z: Y1 - 0.2 + 0.5 * np.sin(X * 0.87 + 0.6) * np.clip((eaves - Z) / 7, 0, 1), of2, thick=0.55, scallops=8.7, deep=2.9, tex=tex2, tone=0.45)
    c.group(k=0.2).limb((-X1, Y1, eaves + 0.3, 0.7), (X1, Y1, eaves + 0.3, 0.7), "rope", tone=0.4, tex=lambda p, n, along: np.where(np.mod(along * 30, 1.0) < 0.3, -0.8, 0)); X0, yr = -X1, Yc
    # what the wind has laid on it, and a lamp at each corner
    for k in range(9): x, y = r.uniform(X0 + 3, X1 - 3), r.uniform(yr + 2, Y1 - 2); c.group(k=0.3).egg((x, y, float(high(np.array(x), np.array(y))) + 0.8), (1.5, 1.0, 0.7), ("gold", "rust", "red" if awning else "gold")[k % 3], tone=0.8, yaw=r.uniform(-60, 60))
    for e in (-1, 1): x = e * 27.4; c.group(k=0.3).limb((x, -23.4, 35, 0.4), (x, -23.4, 29.4, 0.4), "iron", tone=0.6); c.group(k=0.5).turned((x, -23.4, 23.6), [(0, 1.7), (1.2, 2.5), (4.0, 2.4), (5.4, 1.6)], "lamp", tone=1.0); c.group(k=0.3).disc((x, -23.4, 29.2), 2.4, 0.6, "iron", tone=0.9).disc((x, -23.4, 23.4), 2.0, 0.5, "iron", tone=0.4)
    s = K.seen(c, STALLED, 76, 52, 6, 52); m = s.kind == s.names.index("lamp"); s.glow = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); s.glow.on[:] = m; s.glow.rgb[m] = STALLED["lamp"][np.clip(s.tone[m] + 1, 0, 6)]; return s


def stall0(t=0.0): return stall(0)
def stall1(t=0.0): return stall(1)


# ------------------------------------------------------------------------------------------------------------ what bubbles

def turns(x, y, t, size, seed, vx=0.0, vy=0.0):
    """A smooth field that drifts and comes round: two of it, one fading into the other."""
    a, b = (field(x - vx * q + 60 + 37 * k, y - vy * q + 60 + 23 * k, size, seed) for k, q in ((0, t), (0, t - 1.0))); return a * (1 - t) + b * t


def bubbling(s, stuff, water, foam, t, middle, wide, deep, high, jets, bubbles=16, seed=1, froth=0.0, edge=0.30, big=2.7, keep=None, lift=0.0):
    """Paints the face of what is in a tub: darker under its rim, lighter where it is open; froth that wells up over each jet and drifts outwards, more along the edge, and bubbles that come up, swell and burst."""
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, Y = xx - s.ox + 0.5, yy - s.oy + 0.5 + high - middle; m = s.kind == s.names.index(stuff); d = np.hypot(X / wide, Y / deep); a = np.arctan2(Y / deep, X / wide)
    under = np.hypot((X - 2.6) / wide, (Y - 3.0) / deep) > 1.0                                                      # the rim's shade, on the side the light comes from
    lie = 2.9 + lift + 0.8 * np.clip(1 - d, 0, 1) - 1.25 * under + 1.0 * (turns(X + 2 * np.cos(TAU * t), Y * 1.5 + 2 * np.sin(TAU * t), 0.0, 6.0, seed) - 0.5); w1 = np.abs(field(X + 40 + 2.2 * np.cos(TAU * t), Y * 1.6 + 40 + 2.2 * np.sin(TAU * t), 5.6, seed + 3) - 0.5); lie = lie + 1.25 * (w1 < 0.030)
    wells = np.zeros((H, W))
    for k, (jx, jy, jr) in enumerate(jets):
        r = np.hypot(X - jx, (Y - jy) * 1.2); wells = np.maximum(wells, np.clip(1.25 - r / jr, 0, 1)); ripple = np.mod(r / 4.2 - 2 * t + 0.3 * k, 1.0); lie = lie + 0.8 * (ripple < 0.22) * np.clip(1.6 - r / (jr * 1.7), 0, 1) * (r > jr * 0.55)
    q = np.clip(np.round(lie), 0, 6).astype(int); s.rgb[m] = water[q[m]]
    out = 0.72 * turns(X, Y * 1.35, t, 3.3, seed + 7, 0, 0) + 0.28 * turns(X * 1.0, Y * 1.35, (2 * t) % 1.0, 2.2, seed + 9, 1.5, 0.0); fr = out + 0.62 * wells + edge * np.clip((d - 0.80) / 0.2, 0, 1) + 0.16 * np.sin(a * 5 + 1.5 * np.sin(a * 3 + TAU * t)) * (d > 0.7) + froth - 0.93; is_ = m & (fr > 0)
    for _ in range(2): nb = sum(K.up(is_, dy, dx, False, H, W).astype(int) for dy, dx in ((-1, 0), (1, 0), (0, -1), (0, 1))); is_ = m & ((is_ & (nb >= 2)) | (nb >= 3))      # froth lies in flakes, not in specks
    U = lambda A, dy, dx: K.up(A, dy, dx, False, H, W); lv = np.where(fr > 0.16, 5, 4); lv = np.where(is_ & (~U(is_, -1, 0) | ~U(is_, 0, -1)), 6, lv); lv = np.where(is_ & (~U(is_, 1, 0) | ~U(is_, 0, 1)), 3, lv); s.rgb[is_] = foam[np.clip(lv[is_], 0, 6)]; below = m & ~is_ & U(is_, -1, 0); s.rgb[below] = water[np.clip(q[below] - 1, 0, 6)]
    for k in range(bubbles):
        u = (t * (1 + k % 2) + _r(k, seed)) % 1.0; g, o = np.sqrt(_r(k, seed + 1)) * 0.80, TAU * _r(k, seed + 2); x, y = g * wide * np.cos(o), g * deep * np.sin(o)
        if jets and k % 3: j = jets[k % len(jets)]; x, y = j[0] + (x / wide) * j[2] * 1.5, j[1] + (y / deep) * j[2] * 1.2
        px, py = int(np.floor(x)), int(np.floor(y + middle - high)); ok = lambda i, j: 0 <= j + s.oy < H and 0 <= i + s.ox < W and m[j + s.oy, i + s.ox] and (keep is None or not keep(i, j)); large = big * (0.55 + 0.45 * _r(k, seed + 3))
        def dot(i, j, c):
            if ok(px + i, py + j): s.put(px + i, py + j, c)
        if u < 0.16: dot(0, 0, foam[5])
        elif u < 0.34: [dot(i, j, c) for i, j, c in ((0, 0, water[5]), (1, 0, foam[4]), (0, 1, foam[4]), (1, 1, water[3]))]
        elif u < 0.62:
            r_ = 1.5 if large < 2.1 else 2.1
            for j in range(-3, 4):
                for i in range(-3, 4):
                    e = np.hypot(i, j)
                    if e < r_ - 0.5: dot(i, j, water[5])
                    elif e < r_ + 0.5: dot(i, j, foam[6] if i + j < 0 else foam[3])
            dot(-1, -1, foam[6])
        elif u < 0.70: [dot(i, j, foam[6]) for i, j in ((-2, -1), (2, -1), (-2, 1), (2, 1), (0, -3), (0, 2))]


BATHED = {**STONES, "cedar": STALLED["cedar"], "bath": R("1d4a58", "286270", "3a8086", "56a09e", "80c0b6", "b2ded0", "e4f7ee"), "teal": TEAL, "duck": R("9a5a18", "c98420", "eeb12e", "fdd44e", "ffe984", "fff6c0", "fffde8"), "beak": R("8a3a1a", "b8521e", "e07428", "f59a40", "fdbc6c", "ffd89c", "fff0d0")}
FOAM = R("5f8c94", "84aeb2", "abcccb", "cde2de", "e4f1ec", "f5fbf7", "ffffff"); BEER = R("6a3012", "8f4a18", "b46c22", "d29032", "e8b04c", "f6d07c", "ffebb8"); HEAD = R("a8743c", "caa05e", "e4c388", "f3dcae", "fbecd0", "fff7e6", "ffffff")


def staves(x0, y0, deep, n=34, much=1.15, grainy=0.5):
    """Staves round a tub, each its own tone."""
    def tex(p, n_, along): a = (np.arctan2((p[:, 1] - y0) / deep, p[:, 0] - x0) / TAU + 1.5) * n; e = np.mod(a, 1.0); k = np.floor(a).astype(int); return np.where(e < 0.17, -much, 0.0) + grainy * 1.4 * (specks(k, 0 * k + 9, 5) - 0.5) + 0.35 * (field(k * 3.0 + 40, p[:, 2] + 40, 2.5, 6) - 0.5)
    return tex


def tub_stone():
    """A tub as broad as a cart: staves in two hoops of copper, a rim one can sit on, a step to get in by, a towel over its edge, a candle."""
    c = K.Carve(4); y0, D = -17.8, 0.82; c.group(k=0.5).turned((0, y0, 0), [(0, 19.4), (5, 21.2), (13, 21.6)], "cedar", deep=D, tex=staves(0, y0, D), tone=0.80); c.turned((0, y0, 0), [(3.0, 18.4), (20, 19.2)], "cedar", deep=D, op=K.CUT, k=0.2)
    for z in (3.2, 9.2): c.group().ring((0, y0, z), 20.9 + 0.045 * z, 1.05, "copper", narrow=D, tone=0.85)
    c.group().ring((0, y0, 12.9), 20.2, 1.55, "oak", narrow=D, tone=1.15, tex=staves(0, y0, D, 26, 0.95, 0.3)); c.group().turned((0, y0, 0), [(2, 18.9), (WATERED, 18.9)], "bath", deep=D)
    c.group(k=0.5).block(6.6, 20.6, -3.4, 3.6, 0, 5.6, "oak", soft=0.7, tex=grain, tone=0.1).block(7.6, 9.2, -2.4, 3.9, -1, 4.0, "oak").block(18.0, 19.6, -2.4, 3.9, -1, 4.0, "oak")
    f = K.Frame((-13.4, y0 + 12.6, 13.4), K.turn(-32)); c.group(f, k=0.8).box((0, 0, 0.7), (4.6, 3.4, 1.0), "cream", soft=0.9, tone=0.35); c.box((0, 3.4, -3.4), (4.6, 1.0, 4.4), lambda p, n, along: np.where((np.abs(p[:, 2] + 5.4) < 0.75) | (np.abs(p[:, 2] + 3.4) < 0.45), "teal", "cream"), soft=0.8, tone=0.45)
    c.group(k=0.6).turned((14.8, y0 - 11.4, 14.0), [(0, 2.3), (0.9, 2.3)], "brass", tone=0.2).turned((14.8, y0 - 11.4, 14.0), [(0.6, 1.35), (5.4, 1.15)], "wax", tone=0.6); return K.seen(c, BATHED, 60, 38, 8, 22)


WATERED = 11.6


def lay_over(s, o, x, y):
    """One sheet's pixels over another's."""
    yy, xx = np.nonzero(o.on); Y, X = yy - o.oy + y + s.oy, xx - o.ox + x + s.ox; k = (Y >= 0) & (Y < s.on.shape[0]) & (X >= 0) & (X < s.on.shape[1]); s.rgb[Y[k], X[k]] = o.rgb[yy[k], xx[k]]; s.on[Y[k], X[k]] = True


def duck():
    """A duck somebody carved, to bathe with."""
    c = K.Carve(); c.group(k=1.2).egg((0, -1.4, 1.6), (3.3, 2.3, 2.0), "duck", tone=0.4).egg((2.6, -1.4, 2.6), (1.2, 1.0, 1.0), "duck", tone=0.4).egg((-1.6, -1.0, 4.6), (1.95, 1.75, 1.75), "duck", tone=0.5); c.group().egg((-3.6, -0.6, 4.2), (1.1, 0.9, 0.6), "beak", tone=0.6); s = K.seen(c, BATHED, 14, 6, 4, 10, cast=False); s.put(-2, -5, hexc("#2b2430")); return s


def tub(t=0.0):
    """A tub of hot water that bubbles."""
    if "tub" not in _kept: _kept["tub"], _kept["duck"] = tub_stone(), duck()
    s0 = _kept["tub"]; s = copy_of(s0); s.kind, s.names = s0.kind, s0.names; bubbling(s, "bath", BATHED["bath"], FOAM, t, -17.8, 18.9, 18.9 * 0.82, WATERED, ((-7.5, -3.0, 5.6), (6.0, -5.5, 5.2), (-0.5, 5.5, 4.8)), bubbles=22, seed=3, lift=0.45)
    lay_over(s, _kept["duck"], int(round(9.4 + 1.2 * np.sin(TAU * t))), int(round(-17.8 + 7.6 - WATERED + 0.6 * np.cos(TAU * t)))); X, Y = 14, int(round(-17.8 - 11.4 - 14.0 - 5.4)); lean = int(round(0.7 * np.sin(TAU * t))); shine(s, X, Y - 1, FLAME[5]); shine(s, X, Y - 2, FLAME[4]); shine(s, X + lean, Y - 3, FLAME[3])
    glints(s, s0, "bath", X - 2, Y + 11, t); return s


def glints(s, s0, stuff, x, y, t, n=6):
    """A flame seen again in what lies under it: short strokes that come and go, the further from it the fewer."""
    m = s0.kind == s0.names.index(stuff)
    for k in range(n):
        if np.sin(TAU * (t * (1 + k % 2) + 0.37 * k)) < -0.15: continue
        a, b = x + int(round(1.3 * np.sin(TAU * (t + 0.21 * k)) - 0.4 * k)), y + 2 * k
        for i in range(3 - k // 3):
            if 0 <= b + s.oy < m.shape[0] and 0 <= a + i + s.ox < m.shape[1] and m[b + s.oy, a + i + s.ox]: shine(s, a + i, b, FLAME[5 if k < 2 else 4 if k < 4 else 3])


def vat_stone():
    """A great open vat, hooped in iron, taller than the tubs, with a paddle in it and a tap at its foot."""
    c = K.Carve(4); y0, D = -15.8, 0.82; c.group(k=0.5).turned((0, y0, 0), [(0, 16.4), (9, 18.0), (19, 17.0)], "oak", deep=D, tex=staves(0, y0, D, 28), tone=0.65); c.turned((0, y0, 0), [(6.0, 14.6), (30, 14.8)], "oak", deep=D, op=K.CUT, k=0.2)
    for z, r in ((2.8, 17.0), (9.2, 17.9), (15.6, 17.4)): c.group().ring((0, y0, z), r, 1.0, "iron", narrow=D, tone=1.2)
    c.group().ring((0, y0, 18.9), 15.9, 1.5, "oak", narrow=D, tone=1.15, tex=staves(0, y0, D, 22, 0.95, 0.3)); c.group().turned((0, y0, 0), [(2, 14.9), (POURED, 14.9)], "beer", deep=D)
    c.group(k=0.6).limb((7.4, y0 - 2.0, 12, 1.0), (13.6, y0 - 8.6, 37, 0.95), "cut", tone=-0.5).limb((13.4, y0 - 8.4, 36, 1.35), (13.9, y0 - 8.9, 38, 1.35), "cut", tone=0.2)
    c.group(k=0.6).limb((-8.6, -1.2, 5.6, 1.5), (-9.4, 2.4, 5.6, 1.35), "brass", tone=0.3).limb((-9.4, 2.4, 5.6, 1.2), (-9.5, 3.0, 3.6, 1.0), "brass").limb((-9.2, 1.0, 7.0, 0.7), (-9.2, 1.0, 9.0, 0.9), "brass", tone=0.6)
    x, y = LANTERN; c.group(k=0.4).block(x - 2.3, x + 2.3, y - 1.8, y + 1.8, 20.0, 21.2, "iron", soft=0.4, tone=1.0).block(x - 1.7, x + 1.7, y - 1.2, y + 1.2, 21.0, 25.4, "brass", soft=0.4, tone=1.0).block(x - 2.3, x + 2.3, y - 1.8, y + 1.8, 25.2, 26.4, "iron", soft=0.5, tone=1.2); c.group().ring((x, y, 27.6), 1.5, 0.45, "iron", pitch=90, tone=1.2); return K.seen(c, {**BATHED, "beer": BEER}, 50, 36, 8, 40)


POURED, LANTERN = 17.7, (-10.4, -24.6)


def vat(t=0.0):
    """What is brewing: it works, it throws up a head, and bubbles burst on it."""
    if "vat" not in _kept: _kept["vat"] = vat_stone()
    s0 = _kept["vat"]; s = copy_of(s0); s.kind, s.names = s0.kind, s0.names; bubbling(s, "beer", BEER, HEAD, t, -15.8, 14.9, 14.9 * 0.82, POURED, ((-5.0, 1.8, 6.0), (4.4, -3.6, 5.0), (4.0, 5.6, 3.6)), bubbles=20, seed=11, froth=0.12, edge=0.40, lift=0.4); x, y = int(np.floor(LANTERN[0])), int(round(LANTERN[1] - 23.4)); low = np.sin(TAU * 2 * t) > 0.3
    for j in range(-2, 3):
        for i in range(-1, 2): shine(s, x + i, y + j, FLAME[(4, 5, 4)[i + 1] if abs(j) < 2 else (3, 4, 3)[i + 1]] if not (low and j == -2) else FLAME[3])
    glints(s, s0, "beer", x + 2, y + 13, t, 5); return s


# ------------------------------------------------------------------------------------------------------------ the brewing kettle

BRICK = R("4a2a2a", "6a3b34", "8c5142", "aa6a52", "c48768", "dba985", "f0d0ac"); BRICK_HOT = R("5a2320", "82382a", "b05634", "d67c42", "f0a656", "fcca7c", "ffecba")


def bricked(c, x0, x1, z0, z1, front, skip=None, seed=1, tall=3.55, long=7.6):
    """A wall of bricks, every other course set half a brick on."""
    r = np.random.default_rng(seed); n = int(round((z1 - z0) / tall)); h_ = (z1 - z0) / n
    for j in range(n):
        x = x0 - (long / 2 if j % 2 else 0)
        while x < x1 - 0.4:
            a, b = max(x, x0), min(x + long, x1); x += long
            if skip is not None:                                                                                     # a brick is cut to where the mouth's ring begins
                e = skip(z0 + (j + 0.5) * h_)
                if e > 0 and a > -e and b < e: continue
                if e > 0 and a < e < b and a > -e: a = e
                if e > 0 and a < -e < b and b < e: b = -e
            if b - a < 1.4: continue
            c.group(k=0.2).block(a + 0.28, b - 0.28, front - 5.0, front + r.uniform(-0.15, 0.3), z0 + j * h_ + 0.25, z0 + (j + 1) * h_ - 0.2, "brick", soft=0.7, tone=r.uniform(-0.55, 0.5))


KETTLED = {**BATHED, "brick": (BRICK, BRICK_HOT), "copper": (COPPER, R("5e2720", "8e3f28", "bd5c32", "e08544", "f6ae62", "fdd492", "fff2cc")), "beer": BEER, "glassrim": BRASS}
KETTLEFIRE = ((-3.8, 1.6, 6.0, 0.8, 1), (0.2, 2.0, 9.0, 1.0, 1), (3.8, 1.5, 5.6, 0.8, 1), (-1.6, 1.4, 5.0, 0.6, 2))
PORT = (0.0, 30.6, 5.7)                                                                                              # the round window in it: where, how high, how large


def kettle_stone():
    """The brewing kettle: a great onion of copper over a hearth of bricks, bands riveted round it, a round window one sees it work through, its neck bent over into the wall."""
    c = K.Carve(6)
    c.group(k=0.3).block(-22, 22, -26, -1.6, 0, 14, "mortar", soft=0.3); c.limb((0, -12, 5.2, 7.2), (0, 9, 5.2, 7.2), "soot", op=K.CUT, k=0.2); c.block(-7.2, 7.2, -14, 9, -4, 5.2, "soot", op=K.CUT, k=0.2, soft=0.2)
    bricked(c, -22.4, 22.4, 0, 14, 0.0, skip=lambda z: 10.6 if z < 5.2 else float(np.sqrt(max(0.0, 10.6 ** 2 - (z - 5.2) ** 2))), seed=3)
    for k in range(9): a = np.pi * (k + 0.5) / 9; q = 9.1; f = K.Frame((q * np.cos(a), 0.0, 5.2 + q * np.sin(a))); u, v = np.array([np.cos(a), 0, np.sin(a)]), np.array([-np.sin(a), 0, np.cos(a)]); f.A = np.stack([u, np.array([0, 1, 0]), v], 1); c.group(f, k=0.2).box((0, 0, 0), (1.75, 1.9, 1.35), "brick", soft=0.6, tone=0.5 if k % 2 else 0.1)
    c.group(k=0.6).block(-23.6, 23.6, -27.4, 1.4, 13.8, 16.8, "slab", soft=1.1, tone=-0.2, tex=lambda p, n, along: np.where(np.abs(np.mod(p[:, 0] + 23.6, 15.75) - 0.1) < 0.6, -1.3, 0) + 0.5 * (field(p[:, 0] + 50, p[:, 1] + 50, 3.0, 13) - 0.5)); c.group(k=1.0).egg((0, -6.0, 0.2), (6.8, 5.0, 1.2), "coal"); c.group(k=0.3).limb((-5.6, -5.4, 1.6, 1.2), (5.0, -4.8, 1.8, 1.1), "bark")
    y0, D = -13.6, 0.80; c.group(k=1.2).turned((0, y0, 0), [(16.4, 13.8), (18.4, 17.0), (23, 19.4), (30, 19.8), (37, 16.8), (43, 11.0), (48, 6.4), (53, 4.6)], "copper", deep=D, tone=0.25)
    for z, r in ((21.0, 18.8), (38.4, 15.8)): c.group().ring((0, y0, z), r, 0.95, "copper", narrow=D, tone=0.9, tex=lambda p, n, along: np.where(np.mod(along * 26 / TAU, 1.0) < 0.30, 0.9, -0.3))
    c.group(k=1.5).bent((0, y0, 51, 4.6), (1.0, y0 - 1.5, 62, 4.0), (12, y0 - 4, 60, 3.2), "copper", tone=0.3).bent((12, y0 - 4, 60, 3.2), (21, y0 - 6, 57, 2.8), (24, y0 - 12, 47, 2.5), "copper", tone=0.3); c.group().ring((0, y0, 50.6), 4.9, 1.0, "brass", narrow=0.9, tone=0.3); c.group().ring((12.6, y0 - 4.1, 60.0), 3.2, 0.95, "brass", yaw=90, pitch=90, tone=0.3)
    fy = y0 + 19.6 * D - 0.6; px, pz, pr = PORT; c.group().disc((px, fy, pz), pr, 1.0, "beer", pitch=90, tone=0.0); c.group().ring((px, fy + 0.9, pz), pr + 0.4, 1.05, "brass", pitch=90, tone=0.5, tex=lambda p, n, along: np.where(np.mod(along * 8 / TAU, 1.0) < 0.2, 1.0, 0))
    c.group(k=0.6).limb((-14.6, -1.6, 21.4, 1.35), (-17.0, 3.4, 20.4, 1.2), "brass", tone=0.3).limb((-17.0, 3.4, 20.4, 1.2), (-17.1, 3.8, 17.0, 1.0), "brass"); c.group().ring((-16.0, 1.0, 24.0), 1.7, 0.6, "red", narrow=1.0, tone=0.9)
    c.group(k=0.8).turned((-17.0, 5.0, 0), [(0, 2.6), (4.6, 3.6), (8.0, 3.2), (9.4, 3.5)], "copper", tone=0.2); c.fire((0, -4.4, 5.0), 7.5); return K.seen(c, KETTLED, 68, 36, 12, 68)


def kettle(t=0.0):
    """And at work."""
    if "kettle" not in _kept: _kept["kettle"] = kettle_stone()
    s0 = _kept["kettle"]; s = copy_of(s0); H, W = s.on.shape; mouth = lambda x, y: (np.abs(np.asarray(x) + 0.5) < 6.8) & (np.asarray(y) < 0) & ((-np.asarray(y) < 6.5) | (np.hypot(np.asarray(x) + 0.5, -np.asarray(y) - 6.5) < 6.8)); still = copy_of(s); blaze(s, 0, -5, t, KETTLEFIRE, clear=mouth, sparks=1); front = (s0.y > -5.0) & s0.on; s.rgb[front], s.on[front] = still.rgb[front], still.on[front]; s.glow.on &= ~front
    yy, xx = np.mgrid[0:H, 0:W]; m = (s0.kind == s0.names.index("beer")); ys, xs = np.nonzero(m); cx, cy = xs.mean(), ys.mean(); X, Y = xx - cx, yy - cy; lv = np.clip(np.round(2.6 + 0.28 * Y * -1 + 1.0 * (turns(X * 1.0, Y * 1.0, t, 2.6, 4, 0.0, -7.0) - 0.4)), 1, 5).astype(int); lv = np.where(Y < -2.6, 6, lv); s.rgb[m] = BEER[lv[m]]; s.glow.on |= m & (lv < 6); s.glow.rgb[m] = BEER[lv[m]]
    for k in range(5):                                                                                                # bubbles behind the glass, on their way up
        u = (t * (1 + k % 2) + 0.21 * k) % 1.0; x, y = int(round(cx + (k - 2) * 1.7 + 0.8 * np.sin(TAU * u + k))), int(round(cy + 4 - 7 * u))
        if 0 <= y < H and m[y, x] and lv[y, x] < 6: s.rgb[y, x] = HEAD[5]; s.glow.rgb[y, x] = HEAD[5]
    s.put(int(round(cx)) - s.ox - 2, int(round(cy)) - s.oy - 2, hexc("#ffffff")); u = (2 * t) % 1.0                    # the light on the glass; and a drop at the tap
    if u > 0.35: shineless = int(round(-14 + 8.0 * ((u - 0.35) / 0.65) ** 2)); s.put(-18, shineless, BEER[5]); s.put(-18, shineless + 1, BEER[4])
    return s
