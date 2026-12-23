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


def chest(open_=0.0):
    """A chest of rose lacquer, bound in brass, a blossom for its lock; its lid goes back on its hinges, and what is in it shines."""
    v = Vox(40, 34, 34, front=4); wd, yb, yf, zt = 13.0, -19.0, -1.0, 10.0
    tex = lambda X, Y, Z, top: 0.4 * np.sin(X * 0.5) * 0
    v.add(v.box(-wd, wd, yb, yf, 0, zt, 0.8), ROSE, tone=-0.55, tex=tex)
    if open_ > 0.05:
        v.cut(v.box(-wd + 1.8, wd - 1.8, yb + 1.8, yf - 1.8, 3, zt + 1)); v.add(v.box(-wd + 1.8, wd - 1.8, yb + 1.8, yf - 1.8, 3, 7.4), MUSTARD, shine=1, tex=lambda X, Y, Z, top: 2.6 - 0.30 * np.hypot(X * 0.7, Y + 10))
    for x in (-wd, -1.2, wd - 2.4): v.add((v.box(x, x + 2.4, yb - 0.4, yf + 0.5, 0, zt + 0.2) & ~v.box(-wd + 1.8, wd - 1.8, yb + 1.8, yf - 1.8, 3, zt + 1)) if open_ > 0.05 else v.box(x, x + 2.4, yb - 0.4, yf + 0.5, 0, zt + 0.2), BRASS, tone=0.1)
    v.add(v.box(-wd - 0.5, wd + 0.5, yb - 0.4, yf + 0.5, 0, 1.6), BRASS, tone=-0.4)
    a = 1.75 * open_; c, s_ = np.cos(a), np.sin(a); Y, Z = v.Y - yb, v.Z - zt; yy, zz = Y * c + Z * s_, -Y * s_ + Z * c; back = (np.abs(v.X) < wd + 0.4) & (v.Y > yb - 1.4) & (v.Y < yb + 1.8) & (v.Z > 0) & (v.Z < zt + 0.8); L = yf - yb + 0.6; q = (yy - L / 2) / (L / 2); lid = (np.abs(v.X) < wd + 0.4) & (yy > -0.4) & (yy < L) & (zz > 0) & (zz < 3.0 + 4.6 * np.clip(1 - np.abs(q) ** 2.4, 0, 1) ** 0.6); inner = (np.abs(v.X) < wd - 1.4) & (yy > 1.4) & (yy < L - 1.6) & (zz > -0.1) & (zz < 1.6 + 4.4 * np.clip(1 - np.abs(q) ** 2.4, 0, 1) ** 0.6)
    if open_ > 0.05: v.add(back, ROSE, tone=-0.9)
    v.add(lid & ~(inner & (open_ > 0.05)), ROSE, tone=-0.2, soft=0.7, edge=0.6)
    for x in (-wd - 0.4, -1.2, wd - 2.0): v.add(lid & ~(inner & (open_ > 0.05)) & (v.X > x) & (v.X < x + 2.4), BRASS, tone=0.2, soft=0.5, edge=0.5)
    if open_ < 0.4: v.add(v.box(-2.8, 2.8, yf + 0.2, yf + 1.6, zt - 3.6, zt + 2), BRASS, tone=0.7); v.add(v.box(-0.8, 0.8, yf + 1.0, yf + 2.2, zt - 2.2, zt), WALNUT)
    return v.sheet()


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
    """A clipped hedge of tea, `n` tiles long, seen from above: leaves laid over one another as the bushes' are, old ones deep down its side, along its broad back this year's, in pairs, light as butter. Where it is `picked` (tiles from its west end, or, below nothing, from its east) the young ones are gone."""
    w = n * 16; p = N.Plant(w + 20, 50, 10); a = w / 2 - 1.0; X, Y = p.X, p.Y; high = lambda x: 21.0 + 0.7 * np.sin(x * 0.31 + seed) + 0.5 * np.sin(x * 0.12 + 2 * seed); e = np.clip((np.abs(X) - a + 7) / 7, 0, 1); body = (np.abs(X) < a) & (Y > 0.4 + 2.4 * e ** 2) & (Y < high(X) - 6.5 * e ** 2.0); p.lay(body, np.where(Y < 3.5, 0.8, np.where(Y < 9, 1.5, 2.3)).astype(np.float32))
    for q, (y, step, li) in enumerate(((19.4, 4.6, 0.15), (16.0, 4.6, 0.25), (12.6, 4.6, 0.20), (9.2, 4.6, -0.15), (5.6, 4.6, -0.75), (2.6, 4.6, -1.25))):
        for i in range(int(2 * a / step) + 1):
            x = -a + 1.8 + step * (i + 0.5 * (q % 2)) + 1.3 * (h(i, q, seed + 1) - 0.5); y1 = y + 1.2 * (h(i, q, seed + 2) - 0.5); k = abs(x) - a + 7
            if abs(x) > a - 1.2 or k > 0 and (y1 < 1.8 + 0.05 * k * k or y1 > high(x) - 1.6 - 0.13 * k * k): continue
            name = "l" if x < -a + 5 else "r" if x > a - 5 else (("ul", "u", "ur", "f") if q < 1 else ("f", "f", "l", "r"))[int(4 * h(i, q, seed + 3))]; rw = N.SPRIG[name]; light = li + 0.45 * (h(i, q, seed + 4) - 0.5) - 0.014 * x * (40 / a); M, T = np.zeros_like(p.on), np.zeros_like(p.t); a0, b0 = int(round(p.oy - y1 - len(rw) / 2)), int(round(p.ox + x - len(rw[0]) / 2))
            for b, r in enumerate(rw):
                for c, ch in enumerate(r):
                    if ch != ".": M[a0 + b, b0 + c] = True; T[a0 + b, b0 + c] = min(5.0, dict(b=4.6, l=3.75, m=2.9)[ch] + light)
            p.lay(M, T, 0, 1.7 if q < 4 else 1.2, True)
    keep = (lambda x: x > -a + picked * 16) if picked >= 0 else (lambda x: x < a + picked * 16)
    for q, (y0, step) in enumerate(((20.4, 6.4), (16.6, 6.8), (12.6, 7.2))):
        for i in range(int(2 * (a - 3) / step) + 1):
            x = -a + 4.5 + step * (i + 0.37 * q) + 2.0 * (h(i, q, seed + 7) - 0.5); y = y0 + 1.8 * (h(i, q, seed + 8) - 0.5)
            if not keep(x) or abs(x) > a - 4.5 or h(i, q, seed + 9) < 0.10: continue
            p.stamp([("b..a", "bba.", ".c.."), ("a..b", ".abb", "..c."), ("b.b", "abc", ".c.")][int(3 * h(i, q, seed + 10))], x, y, dict(a=4.3, b=5.3, c=3.0), 1)
    for j in range(n):
        x, y = -a + 9 + (2 * a - 18) * h(j, 1, seed + 20), 7 + 9 * h(j, 2, seed + 20)
        if h(j, 3, seed + 20) > 0.45: p.stamp([".a.", "aeb", ".b."], x, y, dict(a=5.0, b=3.4, e=3.0), 2, 3)
    s = p.rim().sheet(N.G["leaf"], TIPS, N.WHITE, N.SUN); H, W = s.on.shape; m = np.zeros((H + 12, W + 18), bool)
    for z in range(0, 14): y = s.oy - 3 + int(round(0.32 * z)); m[y - 8:y + 3, s.ox - int(a) + int(0.6 * z):s.ox + int(a) + int(0.6 * z)] = True
    s.cast = m; s.deep = None; s.glow = None; return s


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


def cobble(seed=0, r=8.0, high=4.4):
    """A boulder worn round by water, for a rim; on some a cushion of moss sits on the back."""
    ry = r * (0.68 + 0.10 * h(seed, 6)); y0 = -ry; mossy = h(seed, 5) > 0.74
    def f(x, y, z): w = 1 + 0.10 * (field(x + 40 + 11 * seed, y * 1.1 + z + 40, 7, seed % 30) - 0.5) * 2; return egg((x, y, z), (0, y0, 0), (r * w, ry * w, high * 1.05 * w))
    def top(x, y, z): return field(x * 1.0 + 30 + 5 * seed, y * 1.2 + 70, 5, 90 + seed % 20) + 0.05 * (z - high * 0.6)
    def dress(x, y, z, n):
        k = np.zeros(x.shape, int); t = 0.5 * (h(seed, 3) - 0.5) + 0.8 * (field(x + 60 + 7 * seed, y - z + 60, 4.5, 50 + seed % 20) - 0.5)
        if mossy: q = n[:, 2] + 0.9 * (field(x * 1.0 + 30 + 5 * seed, (y - z) * 1.0 + 70, 3.2, 90 + seed % 20) - 0.5); m = q > 0.66; k[m] = 1; t = np.where(m, -0.25 + 1.5 * (field(x * 1.0 + 10 + 3 * seed, (y - z) * 1.2 + 30, 1.9, 20 + seed % 20) - 0.5) - np.where(q < 0.74, 0.8, 0), t)
        return t, k
    return seen(f, 34, 26, 3, 12, [SLATE[seed % 3], MOSS], dress, fine=4, base=1.25, sun=2.7, fill=1.35, close=0.7)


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
    "tea": ["...w..w...", "..w..w....", "...w..w...", "tttttttt..", "taaaaaatt.", "tttttttt.t", "tttttttt.t", ".ttttttt..", "..ttttt..."], "heart": [".rr..rr..", "rRRrrrrr.", "rRrrrrrr.", "rrrrrrrr.", ".rrrrrr..", "..rrrr...", "...rr...."], "leaf": ["......GG", "....gGGG", "..ggGGgG", ".gGGGgGg", ".gGgGGg.", ".ggggg..", "gg......", "g......."],
    "note": ["...nnnnnn", "...nnnnnn", "...n....n", "...n....n", ".nnn..nnn", "nnnn.nnnn", ".nn...nn."], "torch": ["....y....", "...yYy...", "..yYWYy..", "...yYy...", "...obo...", "....b....", "....b....", "....b...."], "dango": ["......bb.", ".pp..b...", "pPPpww...", "pppwWWw..", ".ppwwwgg.", "...wwgGGg", ".....gggg", "......gg."],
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
    P = dict(t=TEAL[3], a="#a8c04e", w=CREAM[2], r=LACQUER[3], R=LACQUER[5], g=LEAF[3], G=LEAF[5], n=WALNUT[1], b=WALNUT[3], o=WALNUT[4], y="#f58a24", Y="#ffc848", W="#fffaf0", p=ROSE[3], P=ROSE[5]); rows = THINGS[what]; x0, y0 = 12 - max(map(len, rows)) // 2, 10 - len(rows) // 2
    for j, q in enumerate(rows):
        for i, ch in enumerate(q):
            if ch != ".": s.rgb[y0 + j, x0 + i] = hexc(P[ch]) if isinstance(P[ch], str) else P[ch]
    s.cast = None; s.glow = None; return s


if __name__ == "__main__":
    from blushgrove_stress import shown
    shown(sys.argv[1])
