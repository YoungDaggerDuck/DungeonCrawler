# What stands about the Blushgrove, third round (the owner, 23 December 2026: "We are getting there but think more top-down and 3D look for everything! ... Stress test everything! And drop the frog."). Every thing of the first two rounds is built again as a solid (block.py) and so looked down on: the cap of
# a lantern hides half of what is under it, a gate has a top as broad as its beam, one sees into a tub, a hammock hangs and its shadow lies under it. In the frog's place stands a bench under a great parasol, where the old man serves tea.
#
#   python3 -W ignore tools/mockups/garden.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import F, Vox, field, h, lumps, mix, ramp, specks, together, wood  # noqa: E402
from kit import Sheet, hexc  # noqa: E402
import greenery as N  # noqa: E402
from leafy import hedge  # noqa: E402
from lively import SOIL, pick  # noqa: E402
from solid import egg, limb, seen  # noqa: E402
from tearoom import BLOOM, BRASS, CEDAR, CREAM, FIRE, HONEY, INDIGO, IRON, LACQUER, LEAF, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, STONE, STRAW, TEAL, WALNUT, cup, dango, oranges, teapot  # noqa: E402

GRANITE = ramp("#443f55", "#5e586e", "#7b7488", "#9a93a3", "#b8b1bc", "#d6d0d4", "#f1ede9")
MOSS = ramp("#2c4a34", "#3a5e38", "#51783e", "#719648", "#98b758", "#c0d576", "#e6eea6")
VERD = ramp("#234a4c", "#2f5f5c", "#437b70", "#5f9a87", "#84b9a0", "#b0d6bc", "#dcf0da")
CANE = ramp("#36472c", "#4c6032", "#69803c", "#8a9c4a", "#abb560", "#cbcf84", "#e9e8b4")
TIPS = ramp("#5b8a3c", "#6f9c42", "#8db54c", "#aace5a", "#c9e276", "#e6f29c", "#fbffd8")
FUR = ramp("#4e302a", "#6b4436", "#895b43", "#a57352", "#c08f67", "#d8b086", "#eed4ad")
VIOLET = ramp("#43285e", "#5e3c80", "#7e58a4", "#a07bc4", "#c2a2de", "#e0caf2", "#f8eefe")


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def lowered(part, whole):
    """The shadow of the lower part of a thing, for the whole of it."""
    c = part.cast; m = np.zeros((c.shape[0] + whole.oy - part.oy, c.shape[1]), bool); m[whole.oy - part.oy:] = c; return m


def hung(s, top):
    """A thing that hangs: its place is where it is held, not its foot."""
    s.oy = top; g = getattr(s, "glow", None)
    if g is not None: g.oy = top
    s.cast = None; return s


# ------------------------------------------------------------------------------------------------------------ lights

def cap(seed, R0, zc, top, y0, D):
    """The roof of a lantern: four clean sides that sweep up to a bud, a rim as thick as a hand, its corners turned up; a petal or two that lie on it."""
    def sq(u, v): return np.maximum(np.abs(u), np.abs(v))
    def f(x, y, z):
        u, v = x, (y - y0) / D; a = sq(u, v); lift = 1.6 * np.clip((np.hypot(u, v) / np.maximum(a, 1e-3) - 1.10) / 0.31, 0, 1) ** 2 * np.clip(a / R0, 0, 1) ** 3; q = z - zc - lift; R = 1.7 + (R0 - 1.7) * np.clip(1 - q / top, 0, 1) ** 1.4
        d = np.minimum(np.maximum(np.maximum((a - R) * 0.60, -q), q - top), np.maximum(a - R0, np.abs(q + 0.75) - 1.05)); r = np.hypot(u, v); return 0.9 * np.minimum(d, np.minimum(np.maximum(r - 2.7, np.abs(z - zc - top - 0.3) - 0.9), egg((u, v, z), (0, 0, zc + top + 3.0), (2.2, 2.2, 2.7))))
    P = [(-5.5 + 11 * h(j, 5, seed + 40), -5 + 11 * h(j, 6, seed + 40)) for j in range(2)]
    def dress(x, y, z, nn):
        u, v = x, (y - y0) / D; a = sq(u, v); t = 0.35 * (field(x + 60 + 17 * seed, (y - z) + 90, 4.0, seed + 3) - 0.5) * 2; k = np.zeros(x.shape, int); r = np.hypot(u, v); t = t + np.where((z > zc + 0.8) & (np.abs(np.abs(u) - np.abs(v)) < 0.8) & (r > 3) & (u < 0.5), 0.9, 0) + np.where((a > R0 - 1.2) & (nn[:, 2] > 0.5), 0.9, 0) - np.where((r > 3) & (r < 4.2), 0.5, 0)
        for (p, q) in P: m = (r > 3) & (np.abs(u - p) < 1.0) & (np.abs(v - q) < 0.6) & (nn[:, 2] > 0.3); k[m] = 1; t = np.where(m, 0.4, t)
        return t, k
    return seen(f, 34, 24, 8, int(zc + top + 8), [GRANITE, BLOOM], dress, fine=4, base=1.35, sun=2.75, fill=1.35, close=1.0, shade=0.42)


def lantern(seed=0, lit=1.0, low=False, eve=0.0):
    """
    A lantern of granite: a square chamber with a window, on a plate, a waist and a foot in two steps; over it a roof of one piece (`cap`). `low`: on four bowed legs, broader, that stands at water. A lit one lights what is below its roof; the roof itself stays in the evening, and so it does (`eve`) when somebody stands beside
    it with a torch.
    """
    v = Vox(38, 30, 34); y = -10.0; n = lumps(3.4, 0.45, seed); on = lit > 0.05
    if low:
        z0, high, R, cw, cd = 7.0, 12.6, 10.4, 6.2, 5.2
        for a, b in ((-1, -1), (1, -1), (-1, 1), (1, 1)): v.add(v.tube([(4.4 * a, y + 3.4 * b, z0 - 1, 2.0), (6.6 * a, y + 5.0 * b, z0 - 3.6, 2.1), (6.9 * a, y + 5.2 * b, 0.8, 1.8)]), GRANITE, soft=0.8, tone=-0.2, tex=n)
        v.add(v.box(-7.8, 7.8, y - 6.4, y + 6.4, z0 - 2.2, z0, 0.6), GRANITE, tone=0.0, tex=n)
    else:
        z0, high, R, cw, cd = 15.0, 12.6, 9.6, 5.2, 4.4; v.add(v.box(-6.6, 6.6, y - 5.4, y + 5.4, 0, 2.6, 0.8), GRANITE, soft=0.4, tex=n); v.add(v.box(-4.8, 4.8, y - 4, y + 4, 2.6, 4.6, 0.8), GRANITE, soft=0.4, tex=n); v.add(v.turned(0, y, [(4.4, 3.2), (6.4, 2.5), (10.8, 2.5), (13, 3.6)]), GRANITE, soft=0.8, tone=0.1, tex=n); v.add(v.box(-6.6, 6.6, y - 5.4, y + 5.4, z0 - 2.2, z0, 0.6), GRANITE, tone=0.1, tex=n)
    v.add(v.box(-cw, cw, y - cd, y + cd, z0, z0 + high), GRANITE, tone=-0.1, tex=mix(n, lambda X, Y, Z, top: np.where(np.abs(X) > cw - 1.2, 0.5, 0))); zw = z0 + 4.6; hole = (np.abs(v.X) < 3.1) & (np.abs(v.Z - zw) < 3.1); v.cut(hole & (v.Y > y + cd - 1.6) & (v.Y < y + cd + 1)); v.add(hole & (v.Y > y + cd - 2.8) & (v.Y < y + cd - 1.6), PAPERLIT if on else STONE, shine=1.0 if on else 0.0, tone=0.0 if on else -2.0, tex=(lambda X, Y, Z, top: 1.9 - 0.62 * np.hypot(X, Z - zw + 1.0)) if on else None)
    s = v.sheet(); c = cap(seed, R, z0 + high, 6.2, y, 0.82)
    if not on and eve > 0: c.rgb[c.on] *= 1 - eve * (1 - np.array([0.46, 0.46, 0.58]))
    if on: c.rgb[c.on] *= 1 - lit * (1 - np.array([0.60, 0.58, 0.70])); g = s.glow.on; b = s.on & ~g; s.rgb[b] *= 1 - lit * (1 - np.array([0.98, 0.90, 0.82])); s.glow.rgb[g] = s.glow.rgb[g] * (0.35 + 0.65 * lit) + np.array([60, 44, 66]) * 0.65 * (1 - lit); s.rgb[g] = s.glow.rgb[g]
    return together((s, 0, 0), (c, 0, 0))


def paper(kind=0, lit=1.0):
    """A lantern of paper on a cord, round as a plum, its ribs seen, a cap and a foot of wood, a tassel; cream, rose, amber."""
    r = (PAPERLIT, ramp("#94345a", "#bf4c6e", "#e26e84", "#f8949a", "#ffb8ae", "#ffd6c8", "#fff0e6"), ramp("#8e4422", "#b95f26", "#de8230", "#f7a646", "#ffc264", "#ffdc94", "#fff2cc"))[kind % 3]; v = Vox(18, 14, 22); v.add(v.ball(0, -5, 8.6, 5.6, 4.8, 5.2, 2.2), r, shine=1, tex=lambda X, Y, Z, top: 1.35 - 0.13 * np.hypot(X + 0.8, (Z - 8.6) * 0.9) ** 1.45 - np.where(np.abs(np.mod(Z + 0.2, 2.9) - 1.4) < 0.55, 0.8, 0)); v.add(v.cyl(0, -5, 3.0, 12.8, 14.6), WALNUT, flat=True, soft=0.4, tone=0.9); v.add(v.ball(0, -5, 15, 1.0), WALNUT, tone=0.4); v.add(v.cyl(0, -5, 3.0, 2.2, 4.0), WALNUT, flat=True, soft=0.4, tone=0.3); v.add(v.box(-0.6, 0.8, -2.6, -1.6, -3, 2.6), ROSE, tone=0.2); s = v.sheet(cast=False); g = s.glow.on; dull = s.rgb[g] * np.array([0.84, 0.83, 0.86]) + np.array([10, 8, 12]); s.rgb[g] = s.rgb[g] * lit + dull * (1 - lit); s.glow.rgb[g] = s.rgb[g]; return hung(s, 0)                    # unlit it is paper all the same


# ------------------------------------------------------------------------------------------------------------ the red gates and the fox

def gate(seed=0):
    """A red gate over the way: two round pillars in black shoes on stones, a beam through them, and over them a broad double lintel whose ends turn up; one looks down on its back. A rope of straw with folded papers hangs in it. One walks through."""
    v = Vox(82, 22, 64); c = 0.0042 * v.X ** 2; y = -8.0
    for x in (-22, 22): v.add(v.cyl(x, y, 5.6, 0, 3.4), GRANITE, soft=0.6, flat=True, tex=lumps(3, 0.6, 3)); v.add(v.cyl(x, y, 4.1, 3.4, 8.4), WALNUT, soft=0.9, tone=-0.2); v.add(v.cyl(x, y, 3.7, 8, 46), LACQUER, soft=1.1, tex=lambda X, Y, Z, top: np.where(np.abs(Z - 44) < 1.0, 0.8, 0)); v.add(v.cyl(x, y, 4.4, 43.6, 46), LACQUER, soft=0.6, flat=True)
    v.add(v.box(-29, 29, y - 2, y + 2, 33.6, 38.6), LACQUER, tone=0.1); 
    for x in (-29, 27.4): v.add(v.box(x, x + 1.6, y - 2, y + 2.2, 33.6, 38.6), WALNUT)
    for x in (-26.4, 18): v.add(v.box(x, x + 1.8, y - 1, y + 3, 35, 37.4) | v.box(x + 6.6, x + 8.4, y - 1, y + 3, 35, 37.4), HONEY, tone=0.4)
    v.add((np.abs(v.X) < 35) & (v.Y > y - 5) & (v.Y < y + 5) & (v.Z > 45.6 + c) & (v.Z < 50 + c), LACQUER, tone=0.15); v.add((np.abs(v.X) < 37) & (v.Y > y - 6.4) & (v.Y < y + 6.2) & (v.Z > 50 + c) & (v.Z < 52.6 + c), WALNUT, tone=0.3, edge=0.2); v.add((np.abs(v.X) < 35.6) & (v.Y > y - 5) & (v.Y < y + 4.6) & (v.Z > 50 + c) & (v.Z < 53.8 + c), LACQUER, tone=0.05, edge=0.2, tex=lambda X, Y, Z, top: np.where(top & (np.mod(X + 89, 17.8) < 1), -1.2, 0) + np.where(top & (np.abs(Y - y + 1.4) < 1.0), 0.8, 0) - np.where(top & (Y > y + 2.4), 0.7, 0))
    v.add(v.box(-4, 4, y - 1, y + 3.2, 38, 46), WALNUT); v.add(v.box(-2.8, 2.8, y + 2, y + 3.8, 39, 45), INDIGO, tone=0.4); v.add(v.box(-1, 1, y + 3, y + 4.2, 40, 44), BRASS, tone=1.0)
    P = [(x, y + 1.6, 31.6 - 4.4 * (1 - (x / 19) ** 2)) for x in np.linspace(-19, 19, 18)]; v.add(v.tube(P, 1.5), STRAW, soft=0.6, tex=lambda X, Y, Z, top: np.where(np.mod(X + Z + 60, 4) < 1.4, -1.3, 0.3))
    s = v.sheet()
    for x in (-11, 0, 11):                                                      # papers folded like lightning, two and two, cut out of one white sheet
        z = 26 + (0 if x == 0 else 2)
        for j_, q in enumerate(("ww..", "wwW.", ".wwW", "ww..", "wwW.", ".wW.")):
            for i_, ch in enumerate(q):
                if ch != ".": a, b = s.oy + int(y) + 3 - z + j_, s.ox + x - 2 + i_; s.on[a, b] = True; s.rgb[a, b] = np.asarray(CREAM, F)[6 if ch == "w" else 4]
    return s


def shrine(lit=1.0):
    """A little shrine: a plinth of granite, a body of cedar, its doors open, and behind them a lamp that burns once the altar before it does (`lit`); over it a great roof of green copper that runs down to us and turns up at its corners; a rope with a bell."""
    v = Vox(76, 44, 68); y = -18.0; v.add(v.box(-22, 22, -32, 0, 0, 5), GRANITE, soft=0.4, tex=mix(lumps(4, 0.6, 2), lambda X, Y, Z, top: np.where(~top & (np.mod(X + 91, 11) < 1), -1.4, 0) + np.where(top & ((np.mod(X + 91, 11) < 1) | (np.mod(Y + 91, 11) < 1)), -0.9, 0))); v.add(v.box(-13, 13, -28, -9, 5, 32), CEDAR, tone=-0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X + 91, 4) < 1), -1.0, 0))
    for x in (-13, 10.6): v.add(v.box(x, x + 2.4, -11, -8, 5, 32), LACQUER, tone=0.1)
    v.cut(v.box(-7, 7, -13, -8, 6.4, 20)); v.add(v.box(-7, 7, -14, -13, 6.4, 20), PAPERLIT if lit > 0 else WALNUT, shine=1.0 if lit > 0 else 0.0, tone=0.0 if lit > 0 else -2.4, tex=(lambda X, Y, Z, top: 1.6 * lit - 0.16 * np.hypot(X, Z - 11)) if lit > 0 else None); v.add(v.box(-2.4, 2.4, -13.4, -12, 6.4, 8.4), WALNUT); v.add(v.cyl(0, -12.4, 2.0, 8.4, 13), FIRE if lit > 0 else CREAM, shine=1.0 if lit > 0 else 0.0, tone=1.9 * lit if lit > 0 else -1.6)
    for s in (-1, 1): v.add((v.X * s > 7) & (v.X * s < 8.6) & (v.Y > -9) & (v.Y < -3) & (v.Z > 6.4) & (v.Z < 20), LACQUER, tone=0.5)
    zr = 45 - 0.58 * np.abs(v.Y - y) + 0.0046 * v.X ** 2 + 0.0035 * np.maximum(np.abs(v.Y - y) - 6, 0) ** 2; roof = (np.abs(v.X) < 26 - 0.05 * np.abs(v.Y - y)) & (v.Y > y - 17) & (v.Y < y + 15.4) & (v.Z < zr) & (v.Z > zr - 3.4); v.add(roof, VERD, soft=0.9, edge=0.25, tone=0.05, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 5) < 1, 0.9, np.where(np.mod(X + 90, 5) < 2, -0.9, 0)) - np.where((Y - y) > 14, 0.9, 0) + 0.7 * (field(X + 40, Y + 40, 6, 4) - 0.5)); v.add((np.abs(v.X) < 25) & (np.abs(v.Y - y) < 2.2) & (v.Z > 44.4 + 0.0046 * v.X ** 2) & (v.Z < 48.6 + 0.0046 * v.X ** 2), VERD, tone=0.7, edge=0.2)
    for x in (-23.6, 23.6): 
        for d in (-1, 1): v.add(v.tube([(x, y + d * 2, 47), (x, y - d * 5, 56)], 1.2), LACQUER, soft=0.6, tone=0.3)
    for x in (-12, -4, 4, 12): v.add(v.tube([(x, y - 3.4, 49.8), (x, y + 3.4, 49.8)], 1.5), LACQUER, soft=0.6, tone=0.4)
    P = [(x, -4.4, 26.4 - 2.6 * (1 - (x / 15) ** 2)) for x in np.linspace(-15, 15, 14)]; v.add(v.tube(P, 1.4), STRAW, soft=0.6, tex=lambda X, Y, Z, top: np.where(np.mod(X + Z + 60, 4) < 1.4, -1.3, 0.3)); v.add(v.box(-8, 8, -5, 1, 5, 10.4), CEDAR, tone=0.3, tex=lambda X, Y, Z, top: np.where(top & (np.mod(X + 90, 3) < 1), -2.2, 0)); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ where one sits

def umbrella():
    """The great parasol of oiled paper, from above: sixteen panels, each a flat piece, red, a band of cream near the rim, a ring of gold."""
    R = 38.0; D = 0.80; top = 57.0
    def f(x, y, z):
        u, v = x, y / D; r = np.hypot(u, v); an = np.arctan2(v, u); sg = np.abs(np.mod(an / (2 * np.pi) * 16, 1) - 0.5) * 2; zc = top - 0.0090 * r ** 2 - 0.35 * sg * (r / R) ** 1.0 * 2.0; e = R * (1 - 0.020 * sg); return np.maximum(np.abs(z - zc + 0.9) * 0.80 - 0.9, (r - e) * 0.8)
    def g(x, y, z): return np.minimum(f(x, y, z), np.minimum(limb((x, y / D, z), (0, 0, top - 1, 3.0), (0, 0, top + 1.4, 2.6)), egg((x, y / D, z), (0, 0, top + 3.4), (1.8, 1.8, 1.9))))
    def dress(x, y, z, n):
        u, v = x, y / D; r = np.hypot(u, v); an = np.arctan2(v, u); q = an / (2 * np.pi) * 16; pan = np.floor(q).astype(int); sg = np.abs(np.mod(q, 1) - 0.5) * 2; k = np.zeros(x.shape, int); band = (r > R * 0.68) & (r < R * 0.86); k[band] = 1; rib = (1 - sg) * r * np.pi / 16 < 0.55
        t = 0.22 * ((pan % 2) * 2 - 1) + np.where(rib & (r > 5), -0.9, 0) + np.where(r > R - 1.4, 0.9, 0) - np.where(band, 0.35, 0); ring_ = np.abs(r - R * 0.27) < 0.9; k[ring_] = 2; t = np.where(ring_, 0.2, t); kn = r < 3.4; k[kn] = 2; t = np.where(kn, 0.4, t); return t, k
    return seen(g, 84, 34, 34, 62, [LACQUER, CREAM, MUSTARD], dress, fine=3, base=1.15, sun=2.75, fill=1.2, close=0.0, shade=0.8)


def parasol(t=0.0):
    """A bench under a great parasol; on the bench a cloth of red felt, a tray with a pot and cups, a plate of dumplings."""
    v = Vox(96, 58, 66, front=12); py = -20.0; v.add(v.cyl(0, py, 5.4, 0, 3), GRANITE, soft=0.6, flat=True); v.add(v.cyl(0, py, 1.5, 3, 56), CANE, soft=0.5, tex=lambda X, Y, Z, top: np.where(np.mod(Z, 10) < 1.2, -1.3, 0))
    for x in (-24, -20, 18, 22): v.add(v.box(x, x + 2.4, -13.4, -11, 0, 7) | v.box(x, x + 2.4, -3, -0.6, 0, 7), HONEY)
    v.add(v.box(-27, 27, -15, 0, 6.4, 9), HONEY, tone=0.2, tex=wood("x", 5, 3)); v.add(v.box(-21, 21, -15.4, 0.5, 8.4, 10) | v.box(-21, 21, -0.4, 0.8, 5.4, 10), LACQUER, tone=0.2, tex=lambda X, Y, Z, top: -np.where(np.abs(np.abs(X) - 19.6) < 0.7, 1.0, 0)); v.add(v.box(-15, 1, -13, -3, 10, 11.4), WALNUT, tone=0.4); teapot(v, -9.4, -8, 11.4, INDIGO, 0.86); cup(v, -2.6, -5.2, 11.4); cup(v, -2.4, -10, 11.4); dango(v, 11.4, -7.4, 10, 2)
    s = v.sheet(); u = umbrella(); c = u.cast; u.cast = None; o = together((s, 0, 0), (u, 0, int(py))); m = np.zeros((max(o.on.shape[0] + 24, s.cast.shape[0] + o.oy - s.oy), max(o.on.shape[1] + 44, s.cast.shape[1] + o.ox - s.ox)), bool)
    for (q, dy) in ((s.cast, o.oy - s.oy), (c, o.oy - u.oy + int(py))):
        ys, xs = np.nonzero(q); ys, xs = ys + dy, xs + (o.ox - s.ox if q is s.cast else o.ox - u.ox); ok = (ys >= 0) & (ys < m.shape[0]) & (xs >= 0) & (xs < m.shape[1]); m[ys[ok], xs[ok]] = True
    o.cast = m; return o


def seat(k=0):
    """A round seat: a log with a cushion tied on it."""
    v = Vox(22, 18, 16); v.add(v.cyl(0, -7, 6.4, 0, 7), WALNUT, soft=1.0, flat=True, tone=0.5, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X * 1.3 + 60, 3) < 1), -0.9, 0)); v.add(v.cyl(0, -7, 6.0, 6.6, 7.6), PALE, tone=0.2); v.add(v.ball(0, -7, 9, 6.0, 4.9, 2.4, 2.6), (ROSE, TEAL, INDIGO, MUSTARD)[k % 4], soft=1.1, tex=lambda X, Y, Z, top: -1.0 * (np.hypot(X, (Y + 7) / 0.8) < 1.6)); return v.sheet()


def table():
    """The warm table under the old cherry: a quilt in a small check of rose and cream under its board, that falls in soft folds on the mat; on it oranges, the pot, dumplings, cups that steam."""
    v = Vox(72, 48, 34, front=4); cy = -19.0; k = np.clip(v.Z / 9.4, 0, 1); W_, D_ = 23.5 + 6.0 * (1 - k) ** 1.5, 15.0 + 5.0 * (1 - k) ** 1.5; an = np.arctan2((v.Y - cy) / 15.0, v.X / 23.5); fold = 1 + 0.012 * np.sin(an * 12) * (1 - k); q = (np.abs(v.X / (W_ * fold)) ** 6 + np.abs((v.Y - cy) / (D_ * fold)) ** 6 < 1) & (v.Z < 9.8)
    gx = np.broadcast_to(np.mod(np.floor((v.X + 90) / 4), 2) < 1, v.id.shape); gy = np.broadcast_to(np.mod(np.floor((v.Y - v.Z + 90) / 4), 2) < 1, v.id.shape); folds = lambda X, Y, Z, top: 0.30 * np.sin(np.arctan2((Y - cy) / 15, X / 23.5) * 12 + 0.8) * (Z < 7)
    v.add(q & ~(gx | gy), CREAM, soft=1.2, tone=0.35, edge=0.2, tex=folds); v.add(q & (gx ^ gy), ROSE, soft=1.2, tone=1.15, edge=0.2, tex=folds); v.add(q & gx & gy, ROSE, soft=1.2, tone=0.35, edge=0.2, tex=folds); v.add(q & (v.Z < 1.4), CREAM, soft=0.8, tone=0.2, edge=0.2)
    v.add(v.box(-21, 21, cy - 13, cy + 13, 9.4, 12.6, 1.2), HONEY, tone=0.15, tex=wood("x", 6, 5, long=38)); oranges(v, -11.4, cy - 4.6, 12.6); teapot(v, 10, cy - 4.4, 12.6, TEAL); dango(v, -9, cy + 7.4, 12.6, 2); cup(v, 2.4, cy + 7, 12.6); cup(v, 9.4, cy + 7.8, 12.6, INDIGO); cup(v, 0, cy - 8.4, 12.6); return v.sheet()


def swing(x=0.0, long=66):
    """A swing on two ropes from the old cherry's bough: a broad board with a cushion tied on; under it its shadow, that goes to and fro."""
    v = Vox(52, 18, long + 12); up = 0.022 * x * x
    for r in (-11, 11): P = [(r + x * (1 - q) ** 1.2, -6, 8 + up + long * q) for q in np.linspace(0, 1, 16)]; v.add(v.tube(P, 1.15), STRAW, soft=0.5, tone=0.2, tex=lambda X, Y, Z, top: np.where(np.mod(Z + 60, 4) < 1.6, -1.4, 0.2))
    v.add(v.box(x - 14.5, x + 14.5, -10.4, -1.4, 7 + up, 9.4 + up), HONEY, tone=0.2, tex=wood("x", 4, 3)); v.add(v.ball(x, -6, 10.6 + up, 9.6, 4.6, 2.2, 3.0), ROSE, soft=1.0, tone=0.2, tex=lambda X, Y, Z, top: np.where((np.abs(np.mod(X - x + 60, 6.4) - 3.2) < 0.7) & (np.abs(Y + 6) < 0.8), 2.0, 0)); s = v.sheet(); v.cut(v.Z > 14 + up); s.cast = lowered(v.sheet(), s); return s                    # its ropes are too thin for a shadow


def hammock(wide=84, rock=0.0):
    """A hammock slung between two trees: one broad cloth that sags, so that one looks down into it, a band of rose at both ends, a pillow, a blanket laid over it."""
    A = wide / 2; y0 = -12.0
    def mid(x): u = np.clip(x / A, -1, 1); return 7.5 + 19 * u ** 2, y0 + rock * (1 - u ** 2), 9.6 * np.clip((0.90 - np.abs(u)) / 0.36, 0.02, 1) ** 0.5
    def cloth(x, y, z): zc, yc, w = mid(x); q = y - yc; zs = zc + 0.055 * q * q; g = np.sqrt(1 + (38 * x / A ** 2) ** 2 + (0.11 * q) ** 2); return np.maximum(np.maximum(np.abs(z - zs) / g - 0.8, (np.abs(q) - w) * 0.8), np.abs(x) - 0.79 * A)
    ends = [[(s * A, y0, 26.5, 0.5), (s * A * 0.76, y0 + 6.2 * q + rock * 0.4, 7.5 + 19 * 0.58 + 0.055 * (6.2 * q) ** 2, 0.55)] for s in (-1, 1) for q in (-1, -0.5, 0, 0.5, 1)]
    def pillow(x, y, z): zc, yc, _ = mid(np.float32(-A * 0.42)); return egg((x, y, z), (-A * 0.42, yc - 0.6, zc + 3.4), (7.6, 5.8, 3.4))
    def f(x, y, z):
        d = np.minimum(cloth(x, y, z), pillow(x, y, z))
        for e in ends: d = np.minimum(d, limb((x, y, z), *e))
        for q in (-1, 1): d = np.minimum(d, egg((x, y, z), (q * A, y0, 26.5), (1.9, 1.7, 1.9)))
        return d
    def dress(x, y, z, n):
        k = np.zeros(x.shape, int); t = np.full(x.shape, -0.45, F); zc, yc, w = mid(x); a = np.abs(x); c = np.abs(cloth(x, y, z)) < 0.4; k[~c] = 3; t[~c] = 0.3; p = pillow(x, y, z) < 0.3; k[p] = 1; t[p] = 0.5
        r = c & (a > A * 0.56) & (a < A * 0.70); k[r] = 1; t[r] = 0.1; r = c & (a > A * 0.50) & (a < A * 0.535); k[r] = 1; t[r] = 0.1; bl = c & (x > 4) & (x < 17); k[bl] = 2; t[bl] = 0.55; r = bl & (np.abs(np.abs(x - 10.5) - 4.2) < 0.6); t[r] = 2.0
        e = c & (np.abs(y - yc) > w - 1.3); t[e] += 0.7; return t, k
    s = seen(f, wide + 12, 26, 8, 34, [CREAM, ROSE, INDIGO, STRAW], dress, fine=4, base=1.0, sun=2.7, fill=1.5, close=0.5, shade=0.55, stride=0.7, steps=110); return s


# ------------------------------------------------------------------------------------------------------------ at the spring and the water

CAPY = ["..bb.....", ".bccb....", ".bacbdddd", "..bddeeee", ".cdeeffff", ".deefffff", "cdeefffff", "cdeefffff", "cdaaaefff", "cdeeeefff", "cdeeedddd", ".deedcccc", ".ddecbacc", ".cddcbbbb", "..cddcccc", "...cccccc"]        # half a face, from its west side to its middle
PUP = [".bb....", "bacb...", ".bcdddd", ".cdeeee", "cdeefff", "cdeefff", "caaaeff", "cdeeeee", ".deeddd", ".cdcbac", "..cdccc"]


def capybara(fruit=True, small=False, t=0.0):
    """A capybara in the water, seen from above: its broad back behind, and turned to us its long square head, small ears, eyes shut, a nose like a loaf; an orange on its head, for luck."""
    k = 0.64 if small else 1.0; v = Vox(48, 28, 22, front=4); tx = lambda X, Y, Z, top: 0.8 * (specks(np.round(X).astype(int), np.round(Y - Z).astype(int) // 2, 5) - 0.5); v.add(v.ball(7.0 * k, -9 * k, 0, 13 * k, 8.6 * k, 8.4 * k, 2.3), FUR, soft=2.0, tone=-0.3, tex=tx); s = v.sheet(cast=False); up = 14; o = Sheet(s.on.shape[1], s.on.shape[0] + up + 4, s.ox, s.oy + up); o.on[up:up + s.on.shape[0]], o.rgb[up:up + s.on.shape[0]] = s.on, s.rgb; rows = PUP if small else CAPY; full = [r + r[-2::-1] for r in rows]; L = len(rows); W_ = len(full[0]); x0, y0 = o.ox - int(6 * k) - W_ // 2, o.oy - L + 1
    order = "abcdefg"; c_ = np.asarray(FUR, F)
    for j, r in enumerate(full):
        for i, ch in enumerate(r):
            if ch == ".": continue
            q = order.index(ch) - (1 if i > W_ * 0.70 and ch in "cdef" else 0); o.on[y0 + j, x0 + i] = True; o.rgb[y0 + j, x0 + i] = c_[q]
            if o.on[min(y0 + j + 1, o.on.shape[0] - 1), min(x0 + i + 1, o.on.shape[1] - 1)] and (i == W_ - 1 or full[j][min(i + 1, W_ - 1)] == "."): o.rgb[y0 + j, min(x0 + i + 1, o.on.shape[1] - 1)] *= 0.80          # its cheek's shade on its back
    o.cast = None; o.glow = None
    if fruit: w = Vox(14, 10, 12); w.add(w.ball(0, -3.6, 3.4, 3.8, 3.3, 3.5), ORANGE, soft=1.1); w.add(w.tube([(0, -3.6, 6.6), (0.6, -3.6, 8.4)], 0.6), WALNUT); w.add(w.ball(1.9, -3.6, 8.2, 1.7, 1.1, 0.8), LEAF, tone=0.7); q = w.sheet(cast=False); o = together((o, 0, 0), (q, x0 + W_ // 2 - o.ox, y0 - o.oy + (5 if not small else 4))); o.cast = None
    return o


def tubs():
    """Three tubs of pale wood bound with copper, two on the ground and one across them, water in one, a towel over another; a ladle."""
    v = Vox(46, 26, 34)
    for x, y, z, what in ((-8.6, -8, 0, "water"), (8.6, -9, 0, "cloth"), (0, -9.6, 9, "")):
        v.add(v.turned(x, y, [(z, 6.4), (z + 9, 7.6)]), PALE, soft=0.8, flat=True, tone=-0.1, tex=lambda X, Y, Z, top, x=x, z=z: np.where(~top & (np.mod(np.arcsin(np.clip((X - x) / 7.8, -1, 1)) * 5 + 20, 1) < 0.18), -1.0, 0) + np.where(~top & ((np.abs(Z - z - 2.4) < 0.8) | (np.abs(Z - z - 6.6) < 0.8)), -1.6, 0)); v.cut(v.cyl(x, y, 6.2, z + 3.0, z + 10)); v.add(v.cyl(x, y, 6.2, z + 2, z + (6.6 if what == "water" else 3)), TEAL if what == "water" else HONEY, tone=0.4 if what == "water" else -1.4, tex=(lambda X, Y, Z, top, x=x, y=y: 1.3 * (np.abs(np.hypot(X - x + 1, (Y - y) / 0.8) - 3) < 0.6)) if what == "water" else None)
    v.add(v.tube([(1, -9, 13), (9, -13, 23)], 1.0), HONEY, tone=0.6); v.add(v.ball(0.6, -9, 13.4, 3.0, 2.6, 1.8), HONEY, soft=0.8, tone=0.2); v.add(v.box(4.4, 13, -5, -1.2, 9, 10.4) | v.box(4.4, 13, -2.4, -1.0, 3, 10.4), CREAM, tone=0.5, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 5) < 0.8), -2.0, 0)); return v.sheet()


def bath_screen(w=64):
    """A screen of split cane before the bath, on four posts; robes and towels hang over its top; a basket for one's clothes at its foot."""
    v = Vox(w + 8, 18, 38); a = w / 2; v.add(v.box(-a, a, -7, -5, 2, 25), STRAW, tone=-0.1, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 3) < 1, -1.3, 0) + np.where(~top & (np.abs(np.mod(Z, 9) - 5) < 0.8), -1.0, 0))
    for x in np.linspace(-a, a, 4): v.add(v.cyl(x, -6, 2.1, 0, 28), CEDAR, soft=0.7, flat=True, tone=0.2)
    for z in (4, 22): v.add(v.box(-a, a, -5, -3.6, z, z + 2), CEDAR, tone=0.4)
    for x, c, d in ((-19, INDIGO, 15), (-8.6, CREAM, 10), (16, ROSE, 13)): f = lambda X, Y, Z, top, x=x, c=c, d=d: np.where(~top & (np.abs(Z - 26 + d - 2.4) < 0.9), 1.6 if c is not CREAM else -2.2, 0) + 0.5 * np.sin((X - x) * 1.1); v.add(v.box(x - 5, x + 5, -8, -3.2, 25, 27, 0.8) | v.box(x - 5, x + 5, -4, -2.6, 26 - d, 27), c, tone=0.3, tex=f)
    s = v.sheet(); return s


def spout(tip=0.0):
    """The bamboo that fills, tips and knocks: a green cane as thick as an arm on a stand of two posts, a thinner one that lets water into it, a hollowed stone before it. Where its mouth is, too."""
    v = Vox(74, 26, 52, front=8); y = -10.0; J = lambda p0, p1, every=10: (lambda X, Y, Z, top: np.where(np.mod(((X - p0[0]) * (p1[0] - p0[0]) + (Z - p0[2]) * (p1[2] - p0[2])) / max(1e-6, np.hypot(p1[0] - p0[0], p1[2] - p0[2])), every) < 1.0, -1.6, np.where(np.mod(((X - p0[0]) * (p1[0] - p0[0]) + (Z - p0[2]) * (p1[2] - p0[2])) / max(1e-6, np.hypot(p1[0] - p0[0], p1[2] - p0[2])), every) < 2.0, 0.9, 0)))
    v.add(v.turned(19, -7, [(0, 10), (3, 11.6), (7.4, 11), (8.6, 9.8)]), GRANITE, soft=1.3, flat=True, tone=0.1, tex=lumps(4, 0.7, 4)); v.cut(v.cyl(19, -7, 8.2, 5, 10)); v.add(v.cyl(19, -7, 8.2, 4, 6.4), TEAL, tone=0.3, tex=lambda X, Y, Z, top: 1.4 * (np.abs(np.hypot(X - 19, (Y + 7) / 0.8) - 4.6) < 0.6)); mo = v.turned(19, -7, [(0, 10.2), (3, 11.8), (7.4, 11.2), (8.6, 10)]) & (field(np.broadcast_to(v.X, v.id.shape) + 40, np.broadcast_to(v.Y - v.Z, v.id.shape) + 40, 5, 3) > 0.62) & v.full; v.add(mo & ~v.cyl(19, -7, 8.4, 5, 20), MOSS, soft=1.0, tone=-0.2)
    A, B_ = (-27, y - 2, 0), (-27, y - 2, 44); v.add(v.tube([A, B_], 2.4), CANE, soft=0.8, tex=J(A, B_, 12)); A, B_ = (-29, y - 2, 38), (8, y - 1, 32); v.add(v.tube([A, B_], 1.9), CANE, soft=0.7, tone=0.2, tex=J(A, B_, 9)); v.add(v.ball(8.6, y - 1, 31.8, 1.0, 1.3, 1.3), WALNUT)
    for d in (-5.4, 5.4): v.add(v.box(-6.6, -3.8, y + d - 1.2, y + d + 1.2, 0, 19), CEDAR, tone=0.2)
    v.add(v.ball(-20.4, y, 2.6, 5.4, 4.4, 3.4), GRANITE, soft=1.2); a = np.deg2rad(20 - 46 * tip); c, s_ = np.cos(a), np.sin(a); f = lambda q: (-5.2 + q * c, y, 16 + q * s_); A, B_ = f(-19), f(19); v.add(v.tube([A, B_], 3.7), CANE, soft=1.2, tone=0.1, tex=J(A, B_, 12)); v.add(v.ball(B_[0] + 1.8 * c, y, B_[2] + 1.8 * s_, 1.7, 2.6, 2.6), WALNUT, tone=-0.3); v.add(v.box(-6.4, -4, y - 6.6, y + 6.6, 15, 17), CEDAR, tone=0.5); s = v.sheet(); s.mouth = (B_[0] + 2 * c, y - B_[2] - 2 * s_ + 1); return s


def boat():
    """A small boat drawn up on the water, seen from above into it: two thwarts, an oar, a lantern in its bow, petals on its boards."""
    v = Vox(88, 38, 18, front=4); cy = -17.0; L = 38.0; u = np.clip(v.X / L, -1, 1); w = 13.4 * np.clip(1 - np.abs(u) ** 2.6, 0, 1) ** 0.62; q = np.abs(v.Y - cy) / np.maximum(w, 0.1); top = 8.4 + 3.4 * u ** 4; hull = (np.abs(v.X) < L) & (q < 0.72 + 0.28 * np.clip(v.Z / 7, 0, 1)) & (v.Z < top); v.add(hull, CEDAR, soft=1.2, tone=0.1, tex=lambda X, Y, Z, tp: np.where(~tp & (np.abs(np.mod(Z, 3.4) - 2) < 0.6), -1.1, 0)); inn = (np.abs(v.X) < L - 3.4) & (np.abs(v.Y - cy) < (w - 2.4) * (0.80 + 0.2 * np.clip(v.Z / 7, 0, 1))) & (v.Z > 2.6); v.cut(inn); v.add((np.abs(v.X) < L - 4) & (np.abs(v.Y - cy) < w - 2.8) & (v.Z > 1.6) & (v.Z < 3.0), HONEY, tone=-0.6, tex=wood("x", 4, 6)); rim_ = hull & (v.Z > top - 1.6) & ~inn; v.add(rim_, LACQUER, tone=0.3)
    for x in (-12, 12): v.add((np.abs(v.X - x) < 3) & (np.abs(v.Y - cy) < w - 1.6) & (v.Z > 6) & (v.Z < 7.8), HONEY, tone=0.5)
    v.add(v.tube([(-22, cy + 2, 6), (14, cy - 5, 9.4)], 1.1), PALE, tone=0.3); v.add(v.ball(-25, cy + 2.6, 5.6, 5.0, 2.4, 1.2), PALE, soft=0.6, tone=0.2)
    for k in range(16): x, y = -26 + 52 * h(k, 1, 6), cy - 7 + 13 * h(k, 2, 6); v.add(v.box(x, x + 2, y, y + 1.2, 2.8, 3.8), BLOOM, tone=0.5)
    return v.sheet()


def bridge(w=46, long=170):
    """The bridge, laid flat over the pond: broad boards across it, a red rail down each side on round posts with caps of brass. One looks down on it: the rails are seen from above, and through them the water."""
    v = Vox(w + 12, long + 8, 22, front=8); a = w / 2; v.add(v.box(-a, a, -long, 4, -1, 2.4), HONEY, tone=-0.55, tex=mix(wood("x", 7, 21, 0.9), lambda X, Y, Z, top: np.where(top & (np.abs(np.abs(X) - a + 7.5) < 0.6) & (np.abs(np.mod(Y + 703, 7) - 3) < 0.6), -1.6, 0)))
    for sd in (-1, 1):
        x = sd * (a - 2.4); v.add(v.box(x - 2.4, x + 2.4, -long, 4, 0, 3.6), LACQUER, tone=-0.55, soft=0.5, edge=0.6); n = 6
        v.add(v.box(x - 1.7, x + 1.7, -long, 3, 11.4, 14.4), LACQUER, soft=0.7, tone=0.25, edge=0.7, tex=lambda X, Y, Z, top: np.where(np.mod(Y + 700, 34) < 1, -1.0, 0))
        for k in range(n): y = 1.4 - (long - 4) * k / (n - 1); v.add(v.cyl(x, y, 3.0, 0, 16), LACQUER, soft=0.8, flat=True, tone=0.05); v.add(v.cyl(x, y, 3.5, 15, 17.4), BRASS, soft=0.6, flat=True, tone=0.1); v.add(v.ball(x, y, 18.6, 1.9, 1.6, 1.9), BRASS, soft=0.7, tone=0.4)
    return v.sheet(places=True)


def bench(w=36):
    """A bench against a wall in the sun: two broad boards, a cushion, a book left on it."""
    v = Vox(w + 8, 20, 18); a = w / 2
    for x in (-a + 2, a - 4.4): v.add(v.box(x, x + 2.4, -12, -9.6, 0, 7) | v.box(x, x + 2.4, -3, -0.6, 0, 7), CEDAR)
    v.add(v.box(-a, a, -13, 0, 6.4, 8.8), HONEY, tone=0.2, tex=wood("x", 6, 3)); v.add(v.ball(-a + 9, -6.6, 10, 6.4, 4.8, 2.4, 2.8), TEAL, soft=1.0, tex=lambda X, Y, Z, top: -1.0 * (np.hypot(X + a - 9, (Y + 6.6) / 0.8) < 1.6)); v.add(v.box(5, 12, -9, -4, 8.8, 10.4), LACQUER, tone=0.4); v.add(v.box(5.4, 12.3, -8.6, -4.4, 9.2, 10), CREAM); return v.sheet()


def plate():
    """A plate of dumplings, set down for somebody."""
    v = Vox(24, 18, 10); dango(v, 0, -7.4, 0, 2); return v.sheet()


PETALS = ("....cc....", "...cbbc...", ".ccnbbncc.", "cbbbmmbbbc", "cbbmMMmbba", ".abnmmnba.", "..bbnnbb..", "..bba.bba.", "..aa...aa.")


def chest(open_=0.0, lit=1.0):
    """
    The chest the bells give up: red lacquer with a round lid, bound in brass with nails in it, on brass feet; a blossom laid into the lid, a lock below it. Its lid turns back on its hinges, lined with quilted rose; `lit`: how much light there is in it.
    """
    wd, yb, yf, zt, tall = 13.0, -14.4, -1.6, 8.4, 7.2; ym, D = (yb + yf) / 2, (yf - yb) / 2; L = 2 * D + 0.9; a = 1.72 * open_; ca, sa = np.cos(a), np.sin(a); opened = open_ > 0.02
    def slab(q, half, r): d = [np.abs(v) - w + r for v, w in zip(q, half)]; return np.sqrt(sum(np.maximum(v, 0) ** 2 for v in d)) + np.minimum(np.maximum(np.maximum(d[0], d[1]), d[2]), 0) - r
    def body(x, y, z): k = 1 - 0.055 * (1 - np.clip(z / zt, 0, 1)); return slab((x / k, (y - ym) / k, z - zt / 2 - 0.4), (wd, D, zt / 2 - 0.4), 1.0)
    def room(x, y, z): return slab((x, y - ym, z - zt / 2 - 3.2), (wd - 1.9, D - 1.9, zt / 2 + 0.6), 0.8)
    def local(y, z): Y, Z = y - yb + 0.3, z - zt; return Y * ca + Z * sa, -Y * sa + Z * ca                                # a place as the lid has it: from its hinges forward, and up
    def barrel(x, u, v, g): r, t = L / 2 - g, tall - g; b = np.hypot((u - L / 2) / r, v / t) + 1e-6; m = np.hypot((u - L / 2) / r ** 2, v / t ** 2) + 1e-6; return np.maximum(np.maximum(b * (b - 1) / m * 0.8, -v - (9 if g else 0)), np.abs(x) - wd - 0.5 + g)
    def parts(x, y, z):
        u, v = local(y, z); b, l = body(x, y, z), barrel(x, u, v, 0); ax = np.abs(np.abs(x) - wd + 1.9) - 1.45; bb, lb = np.maximum(np.maximum(b - 0.55, -0.2 - z), ax), np.maximum(l - 0.55, ax); rim = np.maximum(l - 0.45, np.abs(v - 0.75) - 0.85); foot = np.sqrt((np.abs(x) - wd + 1.5) ** 2 + (np.abs(y - ym) - D + 1.5) ** 2 + (z - 1.5) ** 2) - 2.2
        if opened: hb, hl = -room(x, y, z), -barrel(x, u, v, 1.5); b, bb, l, lb, rim = np.maximum(b, hb), np.maximum(bb, hb), np.maximum(l, hl), np.maximum(lb, hl), np.maximum(rim, hl)
        plate = np.maximum(np.hypot(x, v + 0.2) - 3.0, np.abs(u - L - 0.2) - 0.95); return np.minimum(b, l), np.minimum(np.minimum(np.minimum(bb, lb), rim), np.minimum(foot, plate)), u, v
    def dress(x, y, z, n):
        wooden, brass, u, v = parts(x, y, z); k = np.where(brass < wooden + 0.05, 1, 0); t = np.zeros(x.shape); lid = (barrel(x, u, v, 0) < 0.9) & (v > -0.2); w = k == 0; arc = np.arctan2(v / tall, (u - L / 2) / (L / 2))
        t = np.where(w & lid & (np.mod(arc * 8.0 + 40, 5.0) < 0.75), -0.9, t); front = w & ~lid & (n[:, 1] > 0.5); t = np.where(front & (np.floor(z) == 4), -1.1, np.where(front & (np.floor(z) == 3), 0.5, t)); t = np.where(w & ~lid, t + 0.25, t)
        t = np.where(w & lid & (np.floor(u - v) == 0) & (x > -9.5) & (x < 4) & (np.floor(x) != 1), t + 1.0, t)                                                  # a gleam along the lacquer
        t = np.where((k == 1) & (np.abs(np.abs(x) - wd + 1.9) > 1.05), t - 0.35 * np.sign(np.abs(x) - wd + 1.9) * np.sign(x), t); plate = (k == 1) & (np.hypot(x, v + 0.2) < 3.2) & (u > L - 0.6); t = np.where(plate, 0.55, t)
        hole = plate & ((np.hypot(x, v - 0.2) < 0.95) | ((np.abs(x) < 0.55) & (v < 0.2) & (v > -2.0))); k, t = np.where(hole, 3, k), np.where(hole, -0.8, t); i, q = np.floor(x + 5).astype(int), np.floor(u - v + 0.6).astype(int); ok = lid & (k == 0) & (i >= 0) & (i < 10) & (q >= 0) & (q < len(PETALS)) & (v > 1.2)
        if ok.any(): ch = np.array([list(r) for r in PETALS])[np.clip(q, 0, len(PETALS) - 1), np.clip(i, 0, 9)]; m = ok & (ch != "."); k = np.where(m, np.where((ch == "m") | (ch == "M"), 4, 2), k); t = np.where(m, np.select([ch == "c", ch == "b", ch == "a", ch == "n", ch == "M"], [1.1, 0.3, -0.8, -1.6, 0.6], -0.3), t)
        if opened:
            inn = (room(x, y, z) < 0.45) & (z < zt - 0.3) & (k == 0); k, t = np.where(inn, 5, k), np.where(inn, 1.2 + 0.9 * lit + 0.12 * (zt - z) - 0.10 * np.abs(x) - 2.6 * (1 - lit), t)
            silk = (barrel(x, u, v, 1.5) < 0.45) & (v > 0.1) & (k == 0) & (n[:, 1] > -0.2) & (np.abs(x) < wd - 0.8); seam = (np.mod(x + u * 0.9 + 60, 5.2) < 0.8) | (np.mod(x - u * 0.9 + 60, 5.2) < 0.8); k, t = np.where(silk, 6, k), np.where(silk, 0.35 - 0.75 * seam + 0.8 * lit * np.clip(1 - u / 12, 0, 1), t)
        return t, k
    s = seen(lambda x, y, z: np.minimum(*parts(x, y, z)[:2]), 34, 24, 6, 28, [LACQUER, BRASS, BLOOM, WALNUT, MUSTARD, MUSTARD, ROSE], dress, fine=4, base=0.95, sun=3.5, fill=1.55, close=1.2, shade=0.45)
    on = s.on; gap = ~on & (np.cumsum(on, 1) > 0) & (np.cumsum(on[:, ::-1], 1)[:, ::-1] > 0) & (np.cumsum(on, 0) > 0) & (np.cumsum(on[::-1], 0)[::-1] > 0); s.rgb[gap] = np.array(LACQUER[1]); s.kind[gap] = 0; s.on |= gap          # where one looks in under the lid as it opens
    def nail(side, r):
        c, q = s.ox + (11 if side > 0 else -12), int(np.floor(s.oy + r))
        if 1 <= q < s.on.shape[0] - 1 and all(s.on[b, c] and s.kind[b, c] == 1 for b in (q, q + 1)): s.rgb[q, c], s.rgb[q + 1, c] = np.array(BRASS[6 if side < 0 else 5]), np.array(BRASS[2 if side < 0 else 1])
    for side in (-1, 1):
        nail(side, yf - 4.9)
        for th in (0.62, 1.12, 1.62, 2.12):
            u, v = L / 2 + (L / 2 + 0.5) * np.cos(th), (tall + 0.5) * np.sin(th)
            if np.cos(th + a) + np.sin(th + a) > 0.2: nail(side, yb - 0.3 + u * ca - v * sa - zt - u * sa - v * ca)
    if opened and lit > 0: g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.on[:] = s.on & (s.kind == 5); g.rgb[:] = s.rgb; s.glow = g
    return s


def crock():
    """A little crock of crumbs for the koi: a round pot, glazed, one sees into it."""
    def f(x, y, z): u, v = x, (y + 5.4) / 0.86; r = np.hypot(u, v); R = np.interp(z, [0, 1.5, 4.5, 7.5, 9.0], [4.2, 5.4, 6.2, 5.6, 5.9]); d = np.maximum((r - R) * 0.9, np.maximum(z - 9.0, -z)); return np.maximum(d, -np.maximum(r - 4.5, 7.0 - z))
    def dress(x, y, z, n): r = np.hypot(x, (y + 5.4) / 0.86); inn = (r < 4.7) & (z < 7.6); k = np.where(inn, 1, 0); return np.where(inn, 0.6 + 1.6 * (specks(np.round(x).astype(int), np.round(y).astype(int), 4) - 0.5), np.where(np.abs(z - 5.6) < 0.6, 1.0, 0.1) + np.where(z > 8.2, 0.7, 0)), k
    return seen(f, 22, 14, 4, 12, [TEAL, HONEY], dress, fine=4, base=1.2, sun=2.7, fill=1.4, close=0.9)


def float_light(k=0):
    """A small light one sets on the water: a square of paper on a raft of cedar, a flame in it; one looks down into it."""
    r = (PAPERLIT, ramp("#94345a", "#bf4c6e", "#e26e84", "#f8949a", "#ffb8ae", "#ffd6c8", "#fff0e6"))[k % 2]; v = Vox(16, 12, 12); v.add(v.box(-5, 5, -9, 0, 0, 1.6), CEDAR, tone=0.4); v.add(v.box(-3.7, 3.7, -7.8, -1.2, 1.6, 8), r, shine=1, tex=lambda X, Y, Z, top: np.where(top, 2.6 - 0.5 * np.hypot(X, Y + 4.4), 1.5 - 0.22 * np.hypot(X, Z - 4.4)) - np.where(~top & (np.abs(np.abs(X) - 3.2) < 0.5), 1.4, 0)); return v.sheet(cast=False)


# ------------------------------------------------------------------------------------------------------------ the tea garden, the bells, what lies about

NEWLEAF = ramp("#5b8a3c", "#7aa648", "#9bc256", "#bcd96c", "#d8ec8c", "#eef8b8", "#fbffe2")


def tea_row(n=5, seed=0, picked=0):
    """Tea, `n` bushes in a row, a tile each (leafy.hedge): old leaves deep down their sides, on their backs this year's, in pairs, light as butter. Where the row is `picked` (tiles from its west end, or, below nothing, from its east) the young ones are gone."""
    p = hedge(n, seed); a = n * 8; put = []
    for j in range(n):
        q = (-a + 8 + 16 * j + 7 * (h(j, 1, seed + 20) - 0.5), 9.0 + 6 * h(j, 2, seed + 20), -1)
        if h(j, 3, seed + 20) > 0.45: put.append(q); p.stamp([".a.", "aeb", ".b."], q[0], q[1], dict(a=5.0, b=3.4, e=3.0), 2, 3)
    for i in range(n):
        if (i < picked if picked >= 0 else i >= n + picked): continue
        for k in range(18):
            u = 13.5 * (h(i, k, seed + 60) - 0.5); x, y = -a + 8 + 16 * i + u, 10.0 + 7.5 * h(i, k, seed + 61) - 0.05 * u * u
            if sum(q[2] == i for q in put) >= 8 or any(abs(x - q[0]) < 3.4 and abs(y - q[1]) < 3.4 for q in put): continue
            put.append((x, y, i)); p.stamp([("b.b", "aba", ".c."), ("ba.", ".bc", ".c."), (".ab", "cb.", ".c.")][int(3 * h(i, k, seed + 63))], x, y, dict(a=3.7, b=4.9, c=2.7), 1)
    s = p.rim().sheet(N.G["leaf"], TIPS, N.WHITE, N.SUN); s.cast = p.cast; s.deep = None; s.glow = None; return s


def tea_bed(X, Y, x, foot, n):
    """The earth such a row stands in, heaped round before each bush's foot, blades of grass before its edge: where it is, and its colours. What of it is behind them their leaves hide."""
    u, v = X - x + 0.5, Y - foot + 0.5; lip = 4.9 + 0.9 * np.cos(2 * np.pi * (u + n * 8 - 8) / 16) + 1.5 * (field(X, 0 * Y + 3 * foot, 5, 4) - 0.5); end = n * 8 + 3.6 + 2.0 * (field(0 * X + x, Y, 4, 5) - 0.5)
    d = np.maximum(np.maximum(v - lip, np.abs(u) - end), np.hypot(np.maximum(v - lip + 4, 0), np.maximum(np.abs(u) - end + 4, 0)) - 4); on = (d < 0) & (v > -13); edge = lambda m: m & ~np.roll(m, -1, 0)
    g = specks(X.astype(int), 0 * X.astype(int) + 7 * int(foot), 77); on = on & ~(edge(on) & (g < 0.30)); on = on & ~(edge(on) & (g < 0.09))
    lump, up = field(X, Y * 1.35, 4.0, 17), field(X, (Y + 1) * 1.35, 4.0, 17); t = 4.6 + 1.6 * (field(X, Y * 1.3, 9, 13) - 0.5) + 0.9 * ((lump > 0.64) & (up <= 0.64)) - 0.9 * ((lump <= 0.64) & (up > 0.64)) - 0.7 * (v < 0.6)
    return on, pick(SOIL, np.where(edge(on), np.minimum(t, 2.4), t))


def tray():
    """Young leaves spread out to dry on a mat of cane, on a low stand."""
    v = Vox(44, 26, 14)
    for x in (-15, 13): v.add(v.box(x, x + 2, -19, -17, 0, 6) | v.box(x, x + 2, -3, -1, 0, 6), HONEY)
    v.add(v.box(-17, 17, -20.6, 0, 6, 8.4), STRAW, tone=0.3); v.add(v.box(-15.4, 15.4, -19, -1.6, 7.6, 8.8), STRAW, tone=-0.5, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 3) < 1, -0.7, 0)); s = v.sheet(); g = [np.asarray(NEWLEAF[2], F), np.asarray(NEWLEAF[4], F), np.asarray(NEWLEAF[1], F), np.asarray(NEWLEAF[0], F)]
    for j in range(5):
        for i in range(8):
            x = -14 + int(3.7 * i + (j % 2) * 1.8 + 1.2 * (h(i, j, 3) - 0.5)); y = -27 + 4 * j + int(round(1.2 * (h(i, j, 4) - 0.5)))
            if h(i, j, 5) < 0.10 or x > 12: continue
            q = [((0, 0, 1), (1, 0, 0), (1, 1, 2), (2, 1, 3)), ((0, 1, 1), (1, 0, 1), (1, 1, 0), (2, 0, 2)), ((0, 0, 1), (1, 0, 0), (2, 0, 2), (1, 1, 3))][int(3 * h(i, j, 6))]
            for a, b, c in q:
                if s.on[y + b + s.oy, x + a + s.ox]: s.rgb[y + b + s.oy, x + a + s.ox] = g[c]
    return s


BELLS = (("rose", ROSE), ("gold", MUSTARD), ("teal", TEAL), ("blue", INDIGO), ("violet", VIOLET))


def bell(k=0, ring=0.0, lit=0.0):
    """A bellflower as tall as whoever rings it: narrow leaves at its foot, a stalk that arches over, and one bell of five petals that flare at the lip. `ring`: how far it swings; `lit`: how bright it glows."""
    r = BELLS[k % 5][1]; sw = 0.30 * ring
    p = N.Plant(48, 64, 10); j = lambda a, b:(h(a, b, k + 3) - 0.5)
    for q, (x, y, b) in enumerate(((-9, 9.5, -0.7), (8.4, 9.0, -0.8), (-2.0, 12.5, -0.4))): p.leaf([(x * 0.10 - 3, 1.5), (x * 0.55 - 3, y + 1.5), (x - 3 + j(q, 1), y - 1.0)], 3, b, 1.0, dark=0.24, thin=0.62, all_round=True)
    p.leaf([(-3, 3), (-7.5, 28), (-1.0, 58), (8.4, 49.0)], 2, 0.1, 0.3, dark=0.10, thin=0.97)
    for q, (x, y, b) in enumerate(((-10.5, 3.2, 0.2), (9.5, 2.6, 0.1), (-4.6, 0.0, 0.4), (4.2, 0.2, 0.3))): p.leaf([(x * 0.10 - 3, 5.0), (x * 0.55 - 3, 6.0), (x - 3 + j(q, 2), y)], 3, b, 1.0, dark=0.20, thin=0.58, all_round=True)
    s = p.rim().sheet(N.G["leaf"])
    hx, hz = 9.0, 41.0; c, s_ = np.cos(sw), np.sin(sw)
    def at(x, y, z): X, Z = x - hx, z - hz; return X * c - Z * s_, y / 0.86, -(Z * c + X * s_)
    zs = np.array([-1, 0, 2, 5, 9, 12, 14.5]); rs = np.array([1.2, 2.6, 4.7, 5.9, 6.6, 8.0, 9.8])
    def f(x, y, z):
        u, v, w = at(x, y, z); an = np.arctan2(v, u); q = np.clip(w / 14.5, 0, 1); R = np.interp(w, zs, rs) * (1 + 0.075 * np.cos(5 * an + 0.9) * q ** 1.5); end = 13.4 + 1.3 * np.cos(5 * an + 0.9); r = np.hypot(u, v); d = np.maximum((r - R) * 0.80, np.maximum(w - end, -1.0 - w)); b = egg((u, v, w), (0, 1.5, 14.6), (1.9, 1.9, 2.1)); return np.minimum(d, b)
    def dress(x, y, z, n):
        u, v, w = at(x, y, z); an = np.arctan2(v, u); kd = np.zeros(x.shape, int); e = np.abs(np.mod((an * 5 + 0.9) / (2 * np.pi) + 0.5, 1) - 0.5); t = np.where((e > 0.44) & (w > 2.4), -0.8, 0) + np.where((e < 0.10) & (w > 4), 0.45, 0) + 0.5 * smooth(9, 13, w) - 0.4 * smooth(6, 0, w) + 1.1 * lit; cl = egg((u, v, w), (0, 1.5, 14.6), (1.9, 1.9, 2.1)) < 0.3; kd[cl] = 1; t = np.where(cl, 0.8, t); return t, kd
    b = seen(f, 48, 20, 6, 60, [r, BRASS], dress, fine=4, base=1.25, sun=2.6, fill=1.5, close=0.6, cast=True)
    # its cap of green, over the bell's shoulder
    capm = lambda x, y, z: egg(tuple(at(x, y, z)), (0, 0, 0.0), (3.4, 3.4, 1.9)); g = seen(capm, 48, 20, 6, 60, N.G["leaf"], None, fine=4, base=1.6, sun=2.7, cast=False)
    if lit > 0.15: gl = Sheet(b.on.shape[1], b.on.shape[0], b.ox, b.oy); gl.on[:], gl.rgb[:] = b.on, b.rgb; b.glow = gl
    ca = b.cast; b.cast = None; s.cast = None; o = together((s, 0, 0), (b, 0, -8), (g, 0, -8)); m = np.zeros((o.on.shape[0] + 26, o.on.shape[1] + 34), bool); a, q = o.oy - b.oy - 8 + 3, o.ox - b.ox; ys, xs = np.nonzero(ca); ys, xs = ys + a, xs + q; ok = (ys >= 0) & (ys < m.shape[0]) & (xs >= 0) & (xs < m.shape[1]); m[ys[ok], xs[ok]] = True; yy, xx = np.mgrid[0:m.shape[0], 0:m.shape[1]]; m |= ((xx - o.ox + 1) / 11.0) ** 2 + ((yy - o.oy - 0) / 4.0) ** 2 < 1; o.cast = m; return o


def paver(seed=0, r=8.0, high=2.6):
    """A flat stone to step on: one worn face, a pale edge where the light meets it, its near side in the shade."""
    v = Vox(28, 20, 8); X, Y = np.broadcast_to(v.X, v.id.shape), np.broadcast_to(v.Y, v.id.shape); ry = r * (0.72 + 0.10 * h(seed, 1)); y = -ry - 0.5; an = np.arctan2((Y - y) / ry, X / r); rr = np.abs(X / r) ** 2.7 + np.abs((Y - y) / ry) ** 2.7 + 0.13 * np.sin(3 * an + seed) + 0.12 * (field(X + 40 + 9 * seed, Y + 40, 5, seed % 30) - 0.5) + 0.03 * np.maximum(v.Z - high + 1.2, 0); m = (rr < 1) & (v.Z < high); c = SLATE[seed % 3]
    v.add(m, c, soft=0.8, flat=True, tone=-0.35 + 0.5 * (h(seed, 3) - 0.5), tex=lambda X_, Y_, Z_, top: 0.9 * (field(X_ + 60 + 7 * seed, Y_ + 60, 8, 50 + seed % 20) - 0.5) - np.where(~top, 0.4, 0)); return v.sheet()


# the owner's own rock: dark sides, a plum front, a lavender top; and the same in a warm grey; each with the light on its ridge
LAVENDER, WARMER = ramp("#3f3a46", "#4d4552", "#624659", "#7b586d", "#9487a4", "#ada1bb", "#cec4d8", "#e9e1ee"), ramp("#443a40", "#54474a", "#6b5150", "#87685f", "#a59084", "#bfab9b", "#dac9b6", "#f1e6d6")
RIDGE, RIDGE_WARM = ramp("#8f6c84", "#ab8aa0", "#c09fb2", "#d8bfcd", "#efdfe8"), ramp("#97776a", "#b3957f", "#cbb095", "#e0cbb0", "#f3e6cf")


def stone(seed=0, r=8.0, high=6.0, moss=False, wet=0.0):
    """
    A boulder or a pebble, by the owner's own rock (look_rock.py): a broad top that lies in the light, a pale ridge where it turns over, a plum front, dark sides; cut by planes, no two alike. `moss`: a cushion of it on the back; `wet`: how dark its foot is where it stands in water.
    """
    rng = np.random.default_rng(900 + seed); ry = r * (0.70 + 0.12 * rng.random()); y0 = -ry; P = []
    lean = 0.16 * (rng.random() - 0.5); P.append((np.array([lean - 0.12, 0.16 + 0.12 * rng.random(), 1.0]), 0.70 + 0.08 * rng.random()))                       # the top, nearly level
    n = 6 + int(rng.random() * 2); a0 = rng.random() * 6.28
    for k in range(n):
        a = a0 + 6.2832 * (k + 0.34 * (rng.random() - 0.5)) / n; P.append((np.array([np.cos(a), np.sin(a), 0.10 + 0.16 * rng.random()]), 0.90 + 0.10 * rng.random()))          # its sides
        b = a + 0.5 * (rng.random() - 0.5); P.append((np.array([0.86 * np.cos(b), 0.86 * np.sin(b), 0.50 + 0.22 * rng.random()]), 0.90 + 0.08 * rng.random()))                   # and where they turn over to the top
    N_ = np.array([p / np.linalg.norm(p) for p, _ in P]); D_ = np.array([d for _, d in P])
    def planes(x, y, z): q = np.stack([x / r, (y - y0) / ry, z / high]); return np.tensordot(N_, q, 1) - D_[:, None]
    def f(x, y, z): d = planes(x, y, z); k = 14.0; m = np.log(np.exp(np.clip(k * d, -40, 40)).sum(0)) / k; return m * min(r, ry, high) * 0.80
    def dress(x, y, z, nn):
        d = planes(x, y, z); o = np.sort(d, 0)[::-1]; first = d.argmax(0); second = np.argsort(d, 0)[-2]; edge = (o[0] - o[1]) < 0.55 / min(r, high); kd = np.zeros(x.shape, int); t = 0.55 * (field(x + 60 + 7 * seed, (y - z) + 60, 3.4, 50 + seed % 20) - 0.5) - 0.9 * np.clip(1 - z / 2.2, 0, 1)
        other = np.where(first == 0, second, first); rid = ((o[0] - o[1]) < 0.80 / min(r, high)) & ((first == 0) | (second == 0)) & (N_[other][:, 1] > 0.05 - 0.35 * (N_[other][:, 0] < 0)); kd[rid] = 1; t = np.where(rid, -1.5 if r < 4 else -1.2, t); t = np.where((first == 0) & ~rid, t + 0.35, t); t = np.where(edge & ~rid & (r > 7), t + 0.30, t)
        if r > 6.5: c = np.abs(field(x * 0.9 + 11 * seed + 40, (y - z) * 0.9 + 40, 5.5, seed + 3) - 0.5) < 0.022; t = np.where(c & ~rid, t - 1.2, t)
        if moss: q = nn[:, 2] + 1.0 * (field(x + 30 + 5 * seed, (y - z) + 70, 3.4, 90 + seed % 20) - 0.5); m = q > 0.72; kd[m] = 2; t = np.where(m, -0.4 + 1.5 * (field(x + 10 + 3 * seed, (y - z) * 1.2 + 30, 1.9, 20 + seed % 20) - 0.5) - np.where(q < 0.80, 0.8, 0), t)
        if wet: t = t - wet * np.clip(1 - z / 2.6, 0, 1)
        return t, kd
    A = (LAVENDER, RIDGE) if seed % 3 != 1 else (WARMER, RIDGE_WARM); w = int(2 * r) + 8
    return seen(f, w + w % 2, int(2 * ry) + 5, 4, int(high * 1.2) + 4, [A[0], A[1], MOSS], dress, fine=4, base=1.35, sun=3.6, fill=1.55, close=0.8, shade=0.45, stride=0.7, steps=90)


SLATE = (GRANITE, ramp("#4a4452", "#665e6a", "#857b84", "#a5999e", "#c3b6b6", "#ddd2cc", "#f4ece2"), ramp("#4c4648", "#6a605e", "#8a7d78", "#aa9b92", "#c8b8aa", "#e1d3c2", "#f6ecdc"))


BLOSSOM = (".....cc.....", "....cbbc....", "....bbba....", ".cc.nbbn.cc.", "cbbbnmmnbbba", "cbbbbmmbbbba", ".abnbmmbnba.", "..nbbnnbbn..", "..cbba.cbba.", "..bba...bba.", "...a.....a..")


def sign():
    """A board at the way in, a blossom cut into it, a little roof over it."""
    v = Vox(42, 18, 42)
    for x in (-11, 11): v.add(v.cyl(x, -6, 2.0, 0, 30), CEDAR, soft=0.7, flat=True)
    v.add(v.box(-15, 15, -7.4, -4.6, 8, 22), HONEY, tone=0.3, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(Z + 60, 5) < 1), -1.0, 0)); zr = 34 - 0.62 * np.abs(v.Y + 6); v.add((np.abs(v.X) < 18) & (v.Y > -14) & (v.Y < 0.4) & (v.Z < zr) & (v.Z > zr - 2.4), VERD, soft=1.0, edge=0.2, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 5) < 1, 0.9, np.where(np.mod(X + 90, 5) < 2, -0.8, 0))); s = v.sheet()
    for j_, q in enumerate(BLOSSOM):
        for i_, ch in enumerate(q):
            if ch != ".": a, b = s.oy - 5 - 20 + j_, s.ox - 6 + i_; s.on[a, b] = True; s.rgb[a, b] = np.asarray(dict(a=ROSE[3], b=ROSE[4], c=ROSE[5], m=MUSTARD[5], n=ROSE[2])[ch], F)
    return s


def block_and_axe():
    """A block to split wood on, its rings showing, an axe left in it, chips about it."""
    v = Vox(36, 22, 28); v.add(v.cyl(0, -8, 8.4, 0, 8), WALNUT, soft=1.0, flat=True, tone=0.5, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X * 1.2 + 60, 3) < 1), -0.9, 0)); v.add(v.cyl(0, -8, 7.6, 7.4, 8.6), PALE, tone=-0.1, tex=lambda X, Y, Z, top: np.where(np.abs(np.mod(np.hypot(X, (Y + 8) / 0.8), 2.6) - 1.3) < 0.5, -0.9, 0)); v.add(v.tube([(1, -7.6, 11), (11.6, -5, 20)], 1.1), HONEY, tone=0.5, soft=0.5); v.add(v.box(-3.4, 2.6, -8.6, -6.6, 8.2, 13), IRON, tone=0.8)
    for k in range(7): x, y = -14 + 28 * h(k, 1, 4), -6 + 6 * h(k, 2, 4); v.add(v.box(x, x + 3, y, y + 1.4, 0, 1.2), PALE, tone=0.2)
    return v.sheet()


def bed_of(what="cabbage"):
    """A raised bed, boards round dark earth: cabbages in two rows, or carrots."""
    v = Vox(56, 32, 16); v.add(v.box(-24, 24, -27, 0, 0, 5), CEDAR, tone=0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X + 90, 24) < 1), -1.2, 0)); v.add(v.box(-22, 22, -25, -2, 3, 5.4), WALNUT, tone=-0.7, tex=lambda X, Y, Z, top: 1.4 * (specks(np.round(X).astype(int) // 2, np.round(Y).astype(int), 5) - 0.5)); from tearoom import cabbage
    for j, y in enumerate((-19, -8)):
        for i in range(4 if what == "cabbage" else 6):
            if what == "cabbage": cabbage(v, -16.5 + 11 * i, y, 4.6)
            else:
                x = -18.4 + 7.4 * i; v.add(v.ball(x, y, 5.4, 1.7, 1.5, 1.4), ORANGE, tone=0.3)
                for q in range(4): a = q * 1.57 + 0.5 * i; v.add(v.tube([(x, y, 6), (x + 2.6 * np.cos(a), y + 2 * np.sin(a), 10.4)], 0.9), LEAF, tone=0.6 + 0.4 * (q % 2))
    return v.sheet()


THINGS = {
    "tea": ["...w..w...", "..w..w....", "...w..w...", "tttttttt..", "taaaaaatt.", "tttttttt.t", "tttttttt.t", ".ttttttt..", "..ttttt..."], "hat": ["....YYYY....", "...YYYYYY...", "...PPPPPP...", "WpYYYYYYYYY.", "pWpYYYYYYYYy", ".yyyyyyyyyy."], "heart": [".rr..rr..", "rRRrrrrr.", "rRrrrrrr.", "rrrrrrrr.", ".rrrrrr..", "..rrrr...", "...rr...."], "leaf": ["......GG", "....gGGG", "..ggGGgG", ".gGGGgGg", ".gGgGGg.", ".ggggg..", "gg......", "g......."],
    "note": ["...nnnnnn", "...nnnnnn", "...n....n", "...n....n", ".nnn..nnn", "nnnn.nnnn", ".nn...nn."], "torch": ["....y....", "...yYy...", "..yYWYy..", "...yYy...", "...obo...", "....b....", "....b....", "....b...."], "dango": ["......bb.", ".pp..b...", "pPPpww...", "pppwWWw..", ".ppwwwgg.", "...wwgGGg", ".....gggg", "......gg."],
    "koi": ["......yyy....", "yy..yyYYWWy..", "yyyyYWWYYYYy.", ".yyYWWWYYynY.", "yyyyWWYYYYyy.", "yy..WWWWWWw..", "......ww....."], "bell": ["..gG.....", ".g.gpp...", "..pPPPp..", "..pPPWp..", ".pPPPPWp.", ".pPPPPPp.", "pPPPPPPPp", "pp.pyp.pp", "...yYy..."], "lantern": ["....S....", "...SSs...", ".SSSSsss.", "SSsssssss", "..syYys..", "..sYWYs..", "..sssss..", "...Sss...", "..SSsss.."],
}


def flame(k=0.0, high=12.0):
    """A flame, seen in the air: broad at its foot, leaning as it burns, white at its heart, red at its tip."""
    s = Sheet(15, 22, 7, 20); yy, xx = np.mgrid[0:22, 0:15]; Y = (20 - yy - 0.5) / (high + 1.1 * np.sin(k * 6.28 * 2)); X = xx - 7.0 - 1.5 * Y * np.sin(k * 6.28 + Y * 2.6); q = np.clip(Y, 0, 1); w = 4.0 * (np.clip(q * 3.2, 0, 1) ** 0.6) * (1 - q ** 1.5) ** 0.9 * (1 + 0.10 * np.sin(k * 12.56 + q * 7)); m = (Y > 0) & (Y < 1) & (np.abs(X) < w); core = 1 - np.abs(X) / np.maximum(w, 0.1); t = 2.0 + 3.6 * core * (1 - 0.75 * q) + 1.3 * (1 - q) - 0.4; s.on[:] = m; s.rgb[:] = np.asarray(FIRE, F)[np.clip(np.round(t), 1, 6).astype(int)]; g = Sheet(15, 22, 7, 20); g.on[:], g.rgb[:] = s.on, s.rgb; s.glow = g; s.cast = None; return s


def altar():
    """The altar before the shrine: a block of granite with a slab over it, on the slab a bowl of bronze with ash in it, waiting for a flame, and a plate of dumplings somebody left."""
    v = Vox(38, 22, 20); y = -7.0; n = lumps(3.4, 0.5, 5); v.add(v.box(-11, 11, y - 4.4, y + 5, 0, 2.4), GRANITE, soft=0.4, tone=-0.2, tex=n); v.add(v.box(-9, 9, y - 3.4, y + 3.8, 2.4, 7.4), GRANITE, soft=0.3, tone=0.3); v.add(v.box(-13, 13, y - 6, y + 6.4, 7.4, 10, 0.5), GRANITE, soft=0.3, tone=0.2, tex=n)
    v.add(v.turned(0, y, [(10, 3.4), (11, 3.0), (12, 4.6), (14, 6.0), (15, 6.2)]), BRASS, soft=0.9, flat=True, tone=-0.1); v.cut(v.cyl(0, y, 4.9, 13.4, 16)); v.add(v.cyl(0, y, 4.9, 12.4, 13.8), STONE, tone=-0.6, tex=lambda X, Y, Z, top: 0.8 * (specks(np.round(X).astype(int), np.round(Y).astype(int), 6) - 0.5)); return v.sheet()


CAP_ = ("..ccccccccc..", ".cLLLLLLLLLc.", "cLffffffffflc", "cLffeeeeffflc", "cLffeffffFflc", "cLffeeeffFflc", "cLffeffffFflc", "cLffeeeeffflc", "cLffffffFfflc", ".clllllllllc.")
POINT = ("p........", "pp.......", "pwp......", "pwwp.....", "pwwwp....", "pwwwwp...", "pwwwwwp..", "pwwwwwwp.", "pwwwwpppp", "pwwpwp...", "pwp.pwp..", "pp..pwp..", ".....pp..")


def key_cap(down=False):
    """The key to press, over the thing it would use: a cap with an E on it, that goes down as it is pressed."""
    c = np.asarray(CREAM, F); P = dict(c=hexc("#8a6a78"), L=c[6], f=c[5], F=c[5], l=c[4], e=hexc("#6a3f58")); s = Sheet(13, 14, 6, 14); y0 = 3 if down else 0
    for j, q in enumerate(CAP_):
        for i, ch in enumerate(q):
            if ch != ".": s.on[y0 + j, i] = True; s.rgb[y0 + j, i] = P[ch]
    for j in range(y0 + 10, 14):                                                # its side, less of it when it is down
        for i in range(13 if j < 13 else 11): k = i + (j == 13); s.on[j, k] = True; s.rgb[j, k] = hexc("#8a6a78") if k in (0, 12) or j == 13 else hexc("#c79e94")
    for i in range(1, 12): s.on[y0 + 9, i] = True
    s.rgb[y0 + 9, 0] = s.rgb[y0 + 9, 12] = hexc("#8a6a78"); s.on[y0 + 9, 0] = s.on[y0 + 9, 12] = True; s.cast = None; s.glow = None; return s


def pointer(down=False):
    """The pointer of the mouse."""
    s = Sheet(9, 13, 0, 0)
    for j, q in enumerate(POINT):
        for i, ch in enumerate(q):
            if ch != ".": s.on[j, i] = True; s.rgb[j, i] = hexc("#5a3650") if ch == "p" else hexc("#fff6e4") if not down else hexc("#ffd9a0")
    s.cast = None; s.glow = None; return s


def bubble(what):
    """What somebody thinks of: a small cloud over their head with one thing in it, no words."""
    s = Sheet(24, 26, 12, 25); yy, xx = np.mgrid[0:26, 0:24]; X, Y = xx - 11.5, yy - 9.5; r = np.abs(X / 10.6) ** 2.7 + np.abs(Y / 9.0) ** 2.7; tail = (Y > 6) & (np.abs(X + 0.5) < 5.4 - (Y - 6) * 0.72) & (Y < 13.6); m = (r < 1) | tail; s.on[:] = m; c = np.asarray(CREAM, F); s.rgb[:] = c[5]; s.rgb[(Y > 4.4) & (r < 1) & ~tail] = c[4]; e = m & ~(np.roll(m, 1, 0) & np.roll(m, -1, 0) & np.roll(m, 1, 1) & np.roll(m, -1, 1)); s.rgb[e] = hexc("#8a6a78")
    P = dict(t=TEAL[3], a="#a8c04e", w=CREAM[2], r=LACQUER[3], R=LACQUER[5], g=LEAF[3], G=LEAF[5], n=WALNUT[1], b=WALNUT[3], o=WALNUT[4], y="#f58a24", Y="#ffc848", W="#fffaf0", p=ROSE[3], P=ROSE[5], s="#7d7c97", S="#b9bccd"); rows = THINGS[what]; x0, y0 = 12 - max(map(len, rows)) // 2, 10 - len(rows) // 2
    for j, q in enumerate(rows):
        for i, ch in enumerate(q):
            if ch != ".": s.rgb[y0 + j, x0 + i] = hexc(P[ch]) if isinstance(P[ch], str) else P[ch]
    s.cast = None; s.glow = None; return s


if __name__ == "__main__":
    from blushgrove_stress import shown
    shown(sys.argv[1])
