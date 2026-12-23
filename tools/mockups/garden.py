# What stands about the Blushgrove, third round (the owner, 23 December 2026: "We are getting there but think more top-down and 3D look for everything! ... Stress test everything! And drop the frog."). Every thing of the first two rounds is built again as a solid (block.py) and so looked down on: the cap of
# a lantern hides half of what is under it, a gate has a top as broad as its beam, one sees into a tub, a hammock hangs and its shadow lies under it. In the frog's place stands a bench under a great parasol, where the old man serves tea.
#
#   python3 -W ignore tools/mockups/garden.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, EAST, F, SOUTH, Vox, bands, field, h, lumps, mirrored, mix, ramp, specks, together, weave, wood  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
from tearoom import BLOOM, BRASS, CEDAR, CLAY, CREAM, FIRE, HONEY, INDIGO, IRON, LACQUER, LEAF, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, STONE, STRAW, TEAL, WALNUT, bowl, cup, dango, oranges, teapot  # noqa: E402,F401

GRANITE = ramp("#443f55", "#5e586e", "#7b7488", "#9a93a3", "#b8b1bc", "#d6d0d4", "#f1ede9")
MOSS = ramp("#2c4a34", "#3a5e38", "#51783e", "#719648", "#98b758", "#c0d576", "#e6eea6")
VERD = ramp("#234a4c", "#2f5f5c", "#437b70", "#5f9a87", "#84b9a0", "#b0d6bc", "#dcf0da")
CANE = ramp("#36472c", "#4c6032", "#69803c", "#8a9c4a", "#abb560", "#cbcf84", "#e9e8b4")
GHOST = ramp("#3f58b4", "#5a7bd2", "#80a8ec", "#aad0f8", "#d0ecfd", "#eefaff", "#ffffff")
FUR = ramp("#4e302a", "#6b4436", "#895b43", "#a57352", "#c08f67", "#d8b086", "#eed4ad")
VIOLET = ramp("#43285e", "#5e3c80", "#7e58a4", "#a07bc4", "#c2a2de", "#e0caf2", "#f8eefe")


def hung(s, top):
    """A thing that hangs: its place is where it is held, not its foot."""
    s.oy = top; g = getattr(s, "glow", None)
    if g is not None: g.oy = top
    s.cast = None; return s


# ------------------------------------------------------------------------------------------------------------ lights

def lantern(seed=0, lit=1.0, low=False, eve=0.0):
    """
    A lantern of granite, seen from above: a cap with six sides, each lit in its own way, a ridge of light between them, its rim as thick as a hand, a bud on its top; under it a square chamber with a window, a plate, a slender waist, a foot in two steps. `low`: on bowed legs, broader, that stands at water. A
    lit one lights what is below its cap; the cap itself stays in the evening, and so it does (`eve`) when somebody stands beside it with a torch.
    """
    v = Vox(44, 32, 54); y = -11.0; n = lumps(3.4, 0.45, seed); on = lit > 0.05
    if low:
        z0, high, R, cw, cd = 7.0, 10.4, 12.6, 6.8, 6.2
        for a in (0.62, 2.52, 4.71): c, s_ = np.cos(a), np.sin(a); v.add(v.tube([(3.4 * c, y + 2.7 * s_, z0, 2.2), (7.0 * c, y + 5.6 * s_, z0 - 2.4, 2.3), (7.8 * c, y + 6.2 * s_, 0.6, 1.9)]), GRANITE, soft=0.8, tone=-0.2, tex=n)
        v.add(v.cyl(0, y, 8.6, z0 - 2.0, z0), GRANITE, soft=0.5, flat=True, tone=0.0, tex=n)
    else:
        z0, high, R, cw, cd = 17.0, 10.4, 11.2, 5.4, 4.8; v.add(v.box(-6.6, 6.6, y - 5.4, y + 5.4, 0, 2.6, 0.8), GRANITE, soft=0.4, tex=n); v.add(v.box(-4.8, 4.8, y - 4, y + 4, 2.6, 4.8, 0.8), GRANITE, soft=0.4, tex=n); v.add(v.turned(0, y, [(4.8, 3.0), (7.6, 2.5), (12.6, 2.5), (15, 3.6)]), GRANITE, soft=0.8, tone=0.1, tex=n); v.add(v.cyl(0, y, 6.9, z0 - 2.2, z0), GRANITE, soft=0.5, flat=True, tone=0.1, tex=n)
    v.add(v.box(-cw, cw, y - cd, y + cd, z0, z0 + high), GRANITE, tone=-0.1, tex=mix(n, lambda X, Y, Z, top: np.where(np.abs(X) > cw - 1.2, 0.5, 0))); zw = z0 + 4.2; hole = (np.abs(v.X) < 3.1) & (np.abs(v.Z - zw) < 3.1) & (np.abs(v.X) + np.abs(v.Z - zw) < 5.4); v.cut(hole & (v.Y > y + cd - 1.6) & (v.Y < y + cd + 1))
    v.add((np.abs(v.X) < 3.6) & (np.abs(v.Z - zw) < 3.6) & (v.Y > y + cd - 2.8) & (v.Y < y + cd - 1.6), PAPERLIT if on else STONE, shine=1.0 if on else 0.0, tone=0.0 if on else -2.0, tex=(lambda X, Y, Z, top: 1.9 - 0.62 * np.hypot(X, Z - zw + 1.0)) if on else None)
    zc = z0 + high; q = np.maximum(v.Z - zc, 0); rr = np.where(q < 2.0, R, np.maximum(R - 0.7 - 2.0 * (q - 2.0), 0)); a = np.arctan2((v.Y - y) / DEEP, v.X); hexa = np.cos(np.pi / 6) / np.cos(np.mod(a, np.pi / 3) - np.pi / 6); dist = np.hypot(v.X, (v.Y - y) / DEEP); cap = (dist < rr * hexa * 1.05) & (v.Z > zc) & (v.Z < zc + 7.4); side = np.broadcast_to(np.floor(np.mod(a, 2 * np.pi) / (np.pi / 3)), v.id.shape); ridge = lambda X, Y: np.abs(np.mod(np.arctan2((Y - y) / DEEP, X) + np.pi / 6, np.pi / 3) - np.pi / 6) * np.hypot(X, (Y - y) / DEEP)
    for q_ in range(6): c_ = (q_ + 0.5) * np.pi / 3; v.add(cap & (side == q_), GRANITE, soft=0.0, edge=0.25, tone=0.0, tex=lambda X, Y, Z, top, c_=c_: np.where(Z > zc + 2.0, -0.05 - 1.35 * (0.90 * np.cos(c_) + 0.44 * np.sin(c_)) - np.where(top, 0, -1.0), 0.0) + 0.5 * n(X, Y, Z, top) + np.where((ridge(X, Y) < 0.80) & (Z > zc + 2.0), 0.8, 0) - np.where(Z < zc + 1.0, 0.5, 0))
    if seed % 3 != 1: mo = cap & (v.Z > zc) & (field(np.broadcast_to(v.X, v.id.shape) + 30 * seed + 50, np.broadcast_to(v.Y - v.Z, v.id.shape) * 1.1 + 50, 6.5, 8 + seed) + 0.030 * v.X > 0.68); v.add(mo, MOSS, soft=0.9, tone=-0.2, edge=0.4)
    v.add(v.cyl(0, y, 2.7, zc + 6.0, zc + 7.8), GRANITE, soft=0.5, flat=True, tone=0.2); v.add(v.ball(0, y, zc + 9.8, 2.3, 2.0, 2.5), GRANITE, soft=0.8, tone=0.5)
    for j in range(4): x_, y_ = -8 + 13 * h(j, 1, seed), y - 4 + 10 * h(j, 2, seed); m = v.box(x_, x_ + 2, y_, y_ + 1.2, 0, 60) & cap; top = m & ~np.roll(m | v.full, -1, 0); v.add(top, BLOOM, tone=0.4)
    s = v.sheet(places=True)
    z = s.place - (np.arange(s.on.shape[0])[:, None] - s.oy); roof = s.on & (z > zc - 0.6)
    if not on and eve > 0: s.rgb[roof] *= 1 - eve * (1 - np.array([0.46, 0.46, 0.58]))
    if on:
        s.rgb[roof] *= 1 - lit * (1 - np.array([0.60, 0.58, 0.70])); under = s.on & ~roof & ~s.glow.on; s.rgb[under] *= 1 - lit * (1 - np.array([0.98, 0.90, 0.82])); g = s.glow.on; s.glow.rgb[g] = s.glow.rgb[g] * (0.35 + 0.65 * lit) + np.array([60, 44, 66]) * 0.65 * (1 - lit); s.rgb[g] = s.glow.rgb[g]
    return s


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
    for x in (-10.5, 0, 10.5):
        for j in range(4): z = 26.4 + (0 if x == 0 else 1.6) - 2.0 * j; v.add(v.box(x - 1.8 + 1.5 * (j % 2), x + 0.8 + 1.5 * (j % 2), y + 1, y + 2.4, z - 2, z), CREAM, tone=0.6 - 0.8 * (j % 2))
    return v.sheet()


def shrine():
    """A little shrine: a plinth of granite, a body of cedar, its doors open on a light; over it a great roof of green copper that runs down to us and turns up at its corners; a chest to give into, a rope with a bell."""
    v = Vox(76, 44, 68); y = -18.0; v.add(v.box(-22, 22, -32, 0, 0, 5), GRANITE, soft=0.4, tex=mix(lumps(4, 0.6, 2), lambda X, Y, Z, top: np.where(~top & (np.mod(X + 91, 11) < 1), -1.4, 0) + np.where(top & ((np.mod(X + 91, 11) < 1) | (np.mod(Y + 91, 11) < 1)), -0.9, 0))); v.add(v.box(-13, 13, -28, -9, 5, 32), CEDAR, tone=-0.1, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X + 91, 4) < 1), -1.0, 0))
    for x in (-13, 10.6): v.add(v.box(x, x + 2.4, -11, -8, 5, 32), LACQUER, tone=0.1)
    v.cut(v.box(-7, 7, -13, -8, 6.4, 20)); v.add(v.box(-7, 7, -14, -13, 6.4, 20), PAPERLIT, shine=1, tex=lambda X, Y, Z, top: 1.6 - 0.16 * np.hypot(X, Z - 11)); v.add(v.box(-2.4, 2.4, -13.4, -12, 6.4, 8.4), WALNUT); v.add(v.cyl(0, -12.4, 2.0, 8.4, 13), FIRE, shine=1, tone=1.9)
    for s in (-1, 1): v.add((v.X * s > 7) & (v.X * s < 8.6) & (v.Y > -9) & (v.Y < -3) & (v.Z > 6.4) & (v.Z < 20), LACQUER, tone=0.5)
    zr = 45 - 0.58 * np.abs(v.Y - y) + 0.0046 * v.X ** 2 + 0.0035 * np.maximum(np.abs(v.Y - y) - 6, 0) ** 2; roof = (np.abs(v.X) < 26 - 0.05 * np.abs(v.Y - y)) & (v.Y > y - 17) & (v.Y < y + 15.4) & (v.Z < zr) & (v.Z > zr - 3.4); v.add(roof, VERD, soft=0.9, edge=0.25, tone=0.05, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 5) < 1, 0.9, np.where(np.mod(X + 90, 5) < 2, -0.9, 0)) - np.where((Y - y) > 14, 0.9, 0) + 0.7 * (field(X + 40, Y + 40, 6, 4) - 0.5)); v.add((np.abs(v.X) < 25) & (np.abs(v.Y - y) < 2.2) & (v.Z > 44.4 + 0.0046 * v.X ** 2) & (v.Z < 48.6 + 0.0046 * v.X ** 2), VERD, tone=0.7, edge=0.2)
    for x in (-23.6, 23.6): 
        for d in (-1, 1): v.add(v.tube([(x, y + d * 2, 47), (x, y - d * 5, 56)], 1.2), LACQUER, soft=0.6, tone=0.3)
    for x in (-12, -4, 4, 12): v.add(v.tube([(x, y - 3.4, 49.8), (x, y + 3.4, 49.8)], 1.5), LACQUER, soft=0.6, tone=0.4)
    P = [(x, -4.4, 26.4 - 2.6 * (1 - (x / 15) ** 2)) for x in np.linspace(-15, 15, 14)]; v.add(v.tube(P, 1.4), STRAW, soft=0.6, tex=lambda X, Y, Z, top: np.where(np.mod(X + Z + 60, 4) < 1.4, -1.3, 0.3)); v.add(v.box(-8, 8, -5, 1, 5, 10.4), CEDAR, tone=0.3, tex=lambda X, Y, Z, top: np.where(top & (np.mod(X + 90, 3) < 1), -2.2, 0)); return v.sheet()


def fox(what="stone", t=0.0):
    """The fox of the shrine, sitting: of stone on a pedestal with a bib of red, or of light."""
    light = what != "stone"; R = GHOST if light else GRANITE; b = 0 if light else 7; v = Vox(34, 24, 46); sh = 1.0 if light else 0.0; ad = lambda m, r=None, tone=0.0: v.add(m, R if r is None else r, soft=1.1, shine=0, tone=tone + (1.1 if light else 0.2))
    if not light: v.add(v.box(-9, 9, -15, -1, 0, 7), GRANITE, soft=0.4, tex=mix(lumps(4, 0.6, 6), lambda X, Y, Z, top: np.where(~top & (np.abs(Z - 4.6) < 0.6), -1.2, 0)))
    y = -7.0; ad(v.tube([(4, y - 3, b + 3, 2.6), (8.6, y - 3.4, b + 7, 3.2), (9.6, y - 3.8, b + 13, 3.1), (7.4, y - 4, b + 18, 1.6)]), tone=0.2); ad(v.ball(1.4, y - 1, b + 5.4, 5.6, 4.8, 5.4)); ad(v.tube([(0.2, y + 0.6, b + 5, 4.0), (-1.2, y + 1.0, b + 11, 3.4)]), tone=0.2)
    for x in (-3.0, 0.8): ad(v.tube([(x, y + 3, b + 8, 1.5), (x, y + 4.4, b + 0.6, 1.5)]))
    if not light: v.add(v.ball(-1.4, y + 2.4, b + 10.2, 4.2, 3.2, 2.6), LACQUER, soft=0.8, tone=0.3)
    hx, hy, hz = -1.8, y + 1.8, b + 16; ad(v.ball(hx, hy, hz, 4.7, 4.0, 3.9), tone=0.3); ad(v.ball(hx - 0.6, hy + 3.6, hz - 1.2, 1.9, 2.4, 1.6), tone=0.4)
    for s in (-1, 1): ad(v.tube([(hx + s * 2.8, hy - 1, hz + 2.4, 1.7), (hx + s * 3.6, hy - 1.6, hz + 6.6, 0.6)]))
    for s in (-1, 1): v.add(v.ball(hx - 0.4 + s * 2.1, hy + 3.2, hz + 0.6, 0.9, 1.0, 0.7), WALNUT if not light else INDIGO, tone=-0.4)
    v.add(v.ball(hx - 0.6, hy + 5.8, hz - 0.8, 0.9), WALNUT if not light else INDIGO); s = v.sheet()
    if light: g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.on[:], g.rgb[:] = s.on, s.rgb; s.glow = g; s.cast = None
    return s


def fox_run(k=0.0):
    """The fox of light at a run, eastward: `k` where it is in its stride, 0 to 1."""
    v = Vox(60, 18, 30); y = -6.0; a = 2 * np.pi * k; up = 2.0 * max(0, np.sin(a)); ad = lambda m, tone=0.0: v.add(m, GHOST, soft=1.1, tone=1.1 + tone); st = np.cos(a)
    ad(v.tube([(-8, y, 9 + up, 3.0), (0, y, 9.8 + up, 3.4), (7, y, 10 + up, 3.3)])); ad(v.tube([(-9, y, 9 + up, 1.8), (-15, y, 10.4 + up + st, 3.0), (-21, y, 12 + up + 2 * st, 2.7), (-25, y, 12.4 + up + 2.6 * st, 0.9)]), 0.3)
    for x, sg, dy in ((6, 1, 1.8), (6, -1, -1.8), (-7, -1, 1.8), (-7, 1, -1.8)): sw = 6.4 * st * sg if x > 0 else 6.0 * st * sg; ad(v.tube([(x, y + dy, 8 + up, 1.8), (x + sw * 0.5, y + dy, 4.4 + up * 0.7, 1.4), (x + sw, y + dy, 1.0 + up * 0.7 + 1.2 * abs(st), 1.1)]), -0.4 * (dy < 0))
    ad(v.ball(12.4, y + 0.4, 14 + up, 4.2, 3.6, 3.4), 0.3); ad(v.tube([(15, y + 0.6, 13 + up, 1.9), (18.6, y + 0.8, 12 + up, 0.9)]), 0.3)
    for d in (-1.8, 1.6): ad(v.tube([(11, y + d, 16.4 + up, 1.5), (9.4, y + d * 1.2, 20.4 + up, 0.6)]))
    v.add(v.ball(14.2, y + 3.4, 14.6 + up, 0.9), INDIGO); s = v.sheet(); g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.on[:], g.rgb[:] = s.on, s.rgb; s.glow = g; s.cast = None; return s


# ------------------------------------------------------------------------------------------------------------ where one sits

def parasol(t=0.0):
    """A bench under a great parasol of oiled paper, seen from above: red, a band of cream near its rim, its ribs like a wheel; on the bench a cloth of red felt, a tray with a pot and cups, a plate of dumplings; two round seats before it."""
    v = Vox(96, 58, 66, front=12); py = -20.0; v.add(v.cyl(0, py, 5.4, 0, 3), GRANITE, soft=0.6, flat=True); v.add(v.cyl(0, py, 1.5, 3, 56), CANE, soft=0.5, tex=bands((14, 24, 34, 44), 0.7, -1.3))
    for x in (-24, -20, 18, 22): v.add(v.box(x, x + 2.4, -13.4, -11, 0, 7) | v.box(x, x + 2.4, -3, -0.6, 0, 7), HONEY)
    v.add(v.box(-27, 27, -15, 0, 6.4, 9), HONEY, tone=0.2, tex=wood("x", 5, 3)); v.add(v.box(-21, 21, -15.4, 0.5, 8.4, 10) | v.box(-21, 21, -0.4, 0.8, 5.4, 10), LACQUER, tone=0.2, tex=lambda X, Y, Z, top: 0.5 * (specks(np.round(X).astype(int), np.round(Y - Z).astype(int), 4) - 0.5) - np.where(np.abs(np.abs(X) - 19.6) < 0.7, 1.0, 0)); v.add(v.box(-15, 1, -13, -3, 10, 11.4), WALNUT, tone=0.4); teapot(v, -9.4, -8, 11.4, INDIGO, 0.86); cup(v, -2.6, -5.2, 11.4); cup(v, -2.4, -10, 11.4); dango(v, 11.4, -7.4, 10, 2)
    R = 39.0; r = np.hypot(v.X, (v.Y - py) / DEEP); a = np.arctan2((v.Y - py) / DEEP, v.X); seg = a / (2 * np.pi) * 20; scal = 1 - 0.03 * np.abs(np.mod(seg, 1) - 0.5) * 2 + 0.03; zc = 57 - 0.0088 * r ** 2; m = (r < R * scal) & (v.Z < zc + 0.6) & (v.Z > zc - 1.5)
    def tex(X, Y, Z, top): q = np.hypot(X, (Y - py) / DEEP); s_ = np.arctan2((Y - py) / DEEP, X) / (2 * np.pi) * 20; e = np.abs(np.mod(s_, 1) - 0.5) * 2; rib = (1 - e) * q * np.pi / 20 < 0.62; return np.where(rib & (q > 4), -1.5, 0) + 0.45 * ((np.floor(s_) % 2) - 0.5) - np.where(q > R - 1.6, 1.2, 0)
    v.add(m, LACQUER, soft=1.6, tone=0.15, tex=tex, edge=0.0); v.add(m & (r > R * 0.70) & (r < R * 0.86), CREAM, soft=1.6, tone=-0.1, tex=tex, edge=0.0); v.add(m & (np.abs(r - R * 0.28) < 1.0), MUSTARD, soft=1.6, tone=0.3, edge=0.0); v.add(v.cyl(0, py, 3.4, 56, 58.4), MUSTARD, flat=True, soft=0.6, tone=0.4); v.add(v.ball(0, py, 59.8, 1.8), BRASS, soft=0.6, tone=0.5); return v.sheet()


def seat(k=0):
    """A round seat: a log with a cushion tied on it."""
    v = Vox(22, 18, 16); v.add(v.cyl(0, -7, 6.4, 0, 7), WALNUT, soft=1.0, flat=True, tone=0.5, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(X * 1.3 + 60, 3) < 1), -0.9, 0)); v.add(v.cyl(0, -7, 6.0, 6.6, 7.6), PALE, tone=0.2); v.add(v.ball(0, -7, 9, 6.0, 4.9, 2.4, 2.6), (ROSE, TEAL, INDIGO, MUSTARD)[k % 4], soft=1.1, tex=lambda X, Y, Z, top: -1.0 * (np.hypot(X, (Y + 7) / 0.8) < 1.6)); return v.sheet()


def table():
    """The warm table under the old cherry: a quilt in a check of rose and cream under its board, that falls in folds and spreads on the mat; on it oranges, the pot, dumplings, cups that steam."""
    v = Vox(72, 48, 34, front=4); cy = -19.0; k = np.clip(v.Z / 9.4, 0, 1); W_, D_ = 23.5 + 6.0 * (1 - k) ** 1.6, 15.0 + 5.0 * (1 - k) ** 1.6; an = np.arctan2((v.Y - cy) / 15.0, v.X / 23.5); fold = 1 + 0.016 * np.sin(an * 13) * (1 - k) ; q = (np.abs(v.X / (W_ * fold)) ** 5 + np.abs((v.Y - cy) / (D_ * fold)) ** 5 < 1) & (v.Z < 9.8)
    def chk(X, Y, Z, top): u, w = np.floor((X + 90) / 6), np.floor((np.where(top, Y, Y - Z) + 90) / 6); return ((u + w) % 2).astype(bool)
    g = np.broadcast_to((np.floor((v.X + 90) / 6) + np.floor((v.Y - v.Z + 90) / 6)) % 2, v.id.shape) > 0; dot = lambda X, Y, Z, top: np.where(np.abs(np.mod(X + 90, 6) - 2.5) + np.abs(np.mod(Y - Z + 90, 6) - 2.5) < 1.6, 1.2, 0) + 0.5 * np.sin(np.arctan2((Y - cy) / 15, X / 23.5) * 17 + 0.8) * (Z < 7); v.add(q & g, ROSE, soft=1.1, tone=0.2, tex=dot); v.add(q & ~g, CREAM, soft=1.1, tone=0.15, tex=lambda X, Y, Z, top: -dot(X, Y, Z, top) * 0.8); v.add(q & (v.Z < 1.5), ROSE, soft=0.8, tone=-0.8)
    v.add(v.box(-21, 21, cy - 13, cy + 13, 9.4, 12.6, 1.2), HONEY, tone=0.15, tex=wood("x", 6, 5, long=38)); oranges(v, -11.4, cy - 4.6, 12.6); teapot(v, 10, cy - 4.4, 12.6, TEAL); dango(v, -9, cy + 7.4, 12.6, 2); cup(v, 2.4, cy + 7, 12.6); cup(v, 9.4, cy + 7.8, 12.6, INDIGO); cup(v, 0, cy - 8.4, 12.6); return v.sheet()


def swing(x=0.0):
    """A swing on two ropes from the old cherry's bough: a broad board with a cushion tied on; under it its shadow, that goes to and fro."""
    v = Vox(52, 18, 66); up = 0.022 * x * x
    for r in (-11, 11): P = [(r + x * (1 - q) ** 1.2, -6, 8 + up + 54 * q) for q in np.linspace(0, 1, 16)]; v.add(v.tube(P, 1.15), STRAW, soft=0.5, tone=0.2, tex=lambda X, Y, Z, top: np.where(np.mod(Z + 60, 4) < 1.6, -1.4, 0.2))
    v.add(v.box(x - 14.5, x + 14.5, -10.4, -1.4, 7 + up, 9.4 + up), HONEY, tone=0.2, tex=wood("x", 4, 3)); v.add(v.ball(x, -6, 10.6 + up, 9.6, 4.6, 2.2, 3.0), ROSE, soft=1.0, tone=0.2, tex=lambda X, Y, Z, top: np.where((np.abs(np.mod(X - x + 60, 6.4) - 3.2) < 0.7) & (np.abs(Y + 6) < 0.8), 2.0, 0)); s = v.sheet(); return s


def hammock(wide=84, rock=0.0):
    """A hammock slung between two trees: a broad cloth in stripes that sags and curls at its edges, so that one looks down into it: a pillow, a book left open on its face, a blanket; a fringe along both sides; its shadow on the ground under it."""
    v = Vox(wide + 10, 30, 42, front=4); y0 = -12.0; u = np.clip(v.X / (wide / 2), -1, 1); w = 9.6 * np.clip((0.86 - np.abs(u)) / 0.40, 0, 1) ** 0.55; yc = v.Y - y0 - rock * (1 - u ** 2); zc = 7 + 19 * u ** 2; zs = zc + 0.050 * yc ** 2 * np.clip(1.4 - np.abs(u), 0, 1); m = (np.abs(yc) < w) & (np.abs(u) < 0.80) & (np.abs(v.Z - zs) < 1.1); st = np.broadcast_to(np.floor((v.X + 300) / 4) % 7, v.id.shape); T = lambda X, Y, Z, top: 0.35 * np.sin(X * 0.8) - np.where(np.abs(np.abs(Y - y0 - rock * (1 - (X / (wide / 2)) ** 2)) - 9.4 * np.clip((0.86 - np.abs(X / (wide / 2))) / 0.40, 0, 1) ** 0.55) < 0.9, 0.9, 0)
    for k, r in enumerate((ROSE, CREAM, TEAL, CREAM, INDIGO, CREAM, MUSTARD)): v.add(m & (st == k), r, soft=1.2, tone=0.1 if r is not CREAM else -0.1, tex=T)
    for s in (-1, 1):
        for q in (-1, -0.45, 0.1, 0.65, 1.0): x1 = s * wide * 0.39; v.add(v.tube([(s * wide / 2, y0, 27), (x1, y0 + 6.4 * q + rock * 0.3, 7 + 19 * 0.61 + 0.05 * (6.4 * q) ** 2)], 0.62), STRAW, tone=0.5)
        v.add(v.ball(s * wide / 2, y0, 27, 2.1), STRAW, soft=0.6)
    for x in np.arange(-wide * 0.36, wide * 0.36, 4.0): q = x / (wide / 2); e = 9.2 * np.clip((0.86 - abs(q)) / 0.40, 0, 1) ** 0.55; z = 7 + 19 * q * q + 0.05 * e * e; v.add(v.tube([(x, y0 + e + rock * (1 - q * q) + 0.6, z), (x, y0 + e + rock * (1 - q * q) + 1.4, z - 3.6)], 0.6), CREAM, tone=0.5)
    x = -wide * 0.24; z = 7 + 19 * 0.23; v.add(v.ball(x, y0 - 0.6 + rock, z + 3.4, 6.0, 5.4, 2.9, 2.8), CREAM, soft=1.4, tone=0.5); v.add(v.box(9, 17, y0 - 4 + rock, y0 + 3 + rock, 10.4, 11.6) & (np.abs(v.X - 13) > 0.4), INDIGO, tone=0.8); v.add(v.box(9.6, 16.4, y0 - 3.4 + rock, y0 + 2.4 + rock, 9.4, 10.6), CREAM); return v.sheet()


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


def float_light(k=0):
    """A small light one sets on the water: a square of paper on a raft of cedar, a flame in it; one looks down into it."""
    r = (PAPERLIT, ramp("#94345a", "#bf4c6e", "#e26e84", "#f8949a", "#ffb8ae", "#ffd6c8", "#fff0e6"))[k % 2]; v = Vox(16, 12, 12); v.add(v.box(-5, 5, -9, 0, 0, 1.6), CEDAR, tone=0.4); v.add(v.box(-3.7, 3.7, -7.8, -1.2, 1.6, 8), r, shine=1, tex=lambda X, Y, Z, top: np.where(top, 2.6 - 0.5 * np.hypot(X, Y + 4.4), 1.5 - 0.22 * np.hypot(X, Z - 4.4)) - np.where(~top & (np.abs(np.abs(X) - 3.2) < 0.5), 1.4, 0)); return v.sheet(cast=False)


# ------------------------------------------------------------------------------------------------------------ the tea garden, the bells, what lies about

NEWLEAF = ramp("#5b8a3c", "#7aa648", "#9bc256", "#bcd96c", "#d8ec8c", "#eef8b8", "#fbffe2")


def tea_row(n=5, seed=0, picked=0):
    """A clipped hedge of tea, `n` tiles long, round-backed as a loaf: old leaves dark at its sides, new ones bright along its top, a white flower here and there. Where it is `picked` (tiles from its west end, or, below nothing, from its east) the new leaves are gone."""
    w = n * 16; v = Vox(w + 6, 24, 20); a = w / 2 - 1; X, Y, Z = (np.broadcast_to(q, v.id.shape) for q in (v.X, v.Y, v.Z)); bump = 1.5 * (field(X + 90 * seed + 300, Y * 1.2 + 60, 6, 3) - 0.5) + 1.1 * (field(X + 40 * seed + 300, Z * 1.2 + Y + 60, 3, 5) - 0.5); q = (np.maximum(np.abs(X) - a + 7, 0) / (7 + bump)) ** 2.4 + (np.abs(Y + 9) / (8.4 + bump)) ** 2.4 + (np.maximum(Z, 0) / (13.0 + bump)) ** 2.6 < 1; leaf = lambda X_, Y_, Z_, top: 2.2 * (specks((np.round(X_).astype(int) + np.round(Y_ - Z_).astype(int) % 2) // 2, np.round(Y_ - Z_).astype(int), 11 + seed) - 0.5) - np.where(np.mod(X_ + a + 1, 16) < 1.2, 0.8, 0) * (Z_ < 11); v.add(q, LEAF, soft=2.0, tone=-0.35, tex=leaf); keep = (X > -a + picked * 16) if picked >= 0 else (X < a + picked * 16); s_ = specks((np.round(X).astype(int) + np.round(Y).astype(int) % 2) // 2, np.round(Y).astype(int), 12 + seed); new = q & ~np.roll(q, -1, 0) & (Z > 9.6) & keep & (s_ > 0.24); v.add(new, NEWLEAF, soft=0, tone=-0.5, tex=lambda X_, Y_, Z_, top: 1.6 * (specks(np.round(X_).astype(int) // 2, np.round(Y_).astype(int), 14 + seed) - 0.5))
    for j in range(n * 2):
        if h(j, 3, seed) > 0.55: x, y = -a + 7 + (2 * a - 14) * h(j, 1, seed), -13 + 9 * h(j, 2, seed); z = 13.2 - 0.02 * (y + 9) ** 2; v.add(v.ball(x, y, z, 1.9, 1.6, 1.2), CREAM, tone=0.9); v.add(v.ball(x, y, z + 1, 0.8), MUSTARD, tone=0.6)
    return v.sheet()


def tray():
    """Leaves spread to dry on a mat of cane, on a low stand."""
    v = Vox(44, 26, 14)
    for x in (-15, 13): v.add(v.box(x, x + 2, -19, -17, 0, 6) | v.box(x, x + 2, -3, -1, 0, 6), HONEY)
    v.add(v.box(-17, 17, -20.6, 0, 6, 8.4), STRAW, tone=0.3, tex=weave(2, 2, 1.0)); v.add(v.box(-15.4, 15.4, -19, -1.6, 7.6, 8.8), STRAW, tone=-0.7, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 3) < 1, -0.9, 0)); X, Y = np.broadcast_to(v.X, v.id.shape), np.broadcast_to(v.Y, v.id.shape); m = v.box(-14.4, 14.4, -18, -2.4, 8, 10) & (field(X + 50, Y + 50, 5, 3) > 0.36) & (specks(np.round(X).astype(int) // 2, np.round(Y).astype(int), 6) > 0.22); v.add(m, LEAF, tone=0.1, tex=lambda X_, Y_, Z_, top: 2.4 * (specks(np.round(X_).astype(int) // 2, np.round(Y_).astype(int), 5) - 0.5)); return v.sheet()


BELLS = (("rose", ROSE), ("gold", MUSTARD), ("teal", TEAL), ("blue", INDIGO), ("violet", VIOLET))


def bell(k=0, ring=0.0, lit=0.0):
    """A bellflower as tall as whoever rings it: leaves like tongues at its foot, a stalk that bends over, and one great bell with a frilled lip. `ring`: how far it swings; `lit`: how bright it glows."""
    v = Vox(46, 24, 54, front=6); y = -8.0; r = BELLS[k % 5][1]
    for q, w in ((0.25, 11), (1.35, 8.5), (2.75, 11.5), (4.0, 8), (5.3, 9)):
        c, s_ = np.cos(q), np.sin(q); U, W = (v.X + 3) * c + (v.Y - y) * s_, -(v.X + 3) * s_ + (v.Y - y) * c; bend = 3.6 * np.clip(U / w, 0, 1) - 3.4 * np.clip(U / w, 0, 1) ** 2.4 + 0.8; half = 2.9 * np.sin(np.clip(U / w, 0, 1) * np.pi) ** 0.7; m = (U > 0) & (U < w) & (np.abs(W) < half) & (np.abs(v.Z - bend) < 1.0); v.add(m, LEAF, soft=0.8, tone=0.2 + 0.5 * (s_ > 0), edge=0.3, tex=lambda X, Y, Z, top, c=c, s_=s_: np.where(np.abs(-(X + 3) * s_ + (Y - y) * c) < 0.6, 1.0, 0))
    v.add(v.tube([(-3, y, 1, 1.5), (-4.4, y, 16, 1.4), (-3.4, y, 30, 1.3), (1.2, y, 39.6, 1.3), (6.6, y, 40.4, 1.2), (9, y, 37, 1.2)]), LEAF, soft=0.7, tone=0.4, edge=0.3)
    hx, hz = 9.0, 37.0; a = 0.30 * ring; c, s_ = np.cos(a), np.sin(a); X, Z = v.X - hx, v.Z - hz; U, W = X * c - Z * s_, -(Z * c + X * s_); prof = np.interp(W, [-1, 0, 1.6, 5, 9, 12.4, 14.4], [0, 2.4, 4.6, 5.6, 6.4, 7.8, 9.2]); an = np.arctan2((v.Y - y) / DEEP, U); fr = 1 + 0.05 * np.cos(an * 5) * np.clip((W - 9) / 5, 0, 1); R_ = np.hypot(U, (v.Y - y) / DEEP); m = (R_ < prof * fr) & (W > -1) & (W < 14.2); v.add(m, r, soft=1.5, tone=0.35 + 1.0 * lit, edge=0.0, shine=1.0 if lit > 0.15 else 0.0, tex=lambda X_, Y_, Z_, top: np.where(np.abs(np.mod(np.arctan2((Y_ - y) / DEEP, (X_ - hx) * c - (Z_ - hz) * s_) * 5 / (2 * np.pi) + 0.5, 1) - 0.5) < 0.07, -1.0, 0) + np.where(-((Z_ - hz) * c + (X_ - hx) * s_) > 12.4, 0.8, 0) + (0 if lit <= 0.15 else -0.20 * np.abs(X_ - hx + 1)))
    v.add((np.hypot(U, (v.Y - y) / DEEP) < 3.4) & (W > -2.4) & (W < 1.0), LEAF, soft=0.8, tone=0.5, edge=0.2); v.add(v.ball(hx - 15.2 * s_ - 1.0 * ring, y + 3, hz - 15.6 * c, 2.0), BRASS, soft=0.7, tone=0.6, shine=1.0 if lit > 0.15 else 0); return v.sheet()


def paver(seed=0, r=8.0, high=3.0):
    """A flat stone one steps on: its top worn smooth, its side a little rough, moss on some, a petal."""
    v = Vox(28, 20, 8); X, Y = np.broadcast_to(v.X, v.id.shape), np.broadcast_to(v.Y, v.id.shape); ry = r * (0.72 + 0.10 * h(seed, 1)); y = -ry - 0.5; an = np.arctan2((Y - y) / ry, X / r); rr = np.abs(X / r) ** 2.7 + np.abs((Y - y) / ry) ** 2.7 + 0.13 * np.sin(3 * an + seed) + 0.12 * (field(X + 40 + 9 * seed, Y + 40, 5, seed % 30) - 0.5) + 0.03 * np.maximum(v.Z - high + 1.2, 0); m = (rr < 1) & (v.Z < high); c = SLATE[seed % 3]; v.add(m, c, soft=0.8, flat=True, tone=-0.35 + 0.5 * (h(seed, 3) - 0.5), tex=lambda X_, Y_, Z_, top: 1.3 * (field(X_ + 60 + 7 * seed, Y_ + 60, 6, 50 + seed % 20) - 0.5) - np.where(~top, 0.4, 0)); mo = m & (field(X + 30 + 5 * seed, Y - v.Z + 70, 5, 90 + seed % 20) + 0.016 * X > 0.66)
    if h(seed, 5) > 0.45: v.add(mo, MOSS, soft=0.9, tone=-0.3)
    s = v.sheet(); return s


def cobble(seed=0, r=8.0, high=4.4):
    """A boulder worn round by water, for a rim: broad, its back in the light."""
    v = Vox(34, 26, 18); X, Y, Z = (np.broadcast_to(q, v.id.shape) for q in (v.X, v.Y, v.Z)); ry = r * (0.66 + 0.10 * h(seed, 6)); y = -ry; n = 0.26 * (field(X + 40 + 11 * seed, Y * 1.1 + Z + 40, 6, seed % 30) - 0.5) * 2; m = np.abs(X / r) ** 2.3 + np.abs((Y - y) / ry) ** 2.3 + np.abs(Z / high) ** 2.4 < 1 + n; v.add(m, SLATE[seed % 3], soft=1.3, tone=0.0 + 0.6 * (h(seed, 3) - 0.5), tex=lambda X_, Y_, Z_, top: 0.9 * (field(X_ + 60 + 7 * seed, Y_ - Z_ + 60, 4, 50 + seed % 20) - 0.5)); mo = m & (field(X + 30 + 5 * seed, Y - Z + 70, 6, 90 + seed % 20) + 0.018 * X > 0.62)
    if h(seed, 5) > 0.40: v.add(mo, MOSS, soft=1.1, tone=-0.35)
    return v.sheet()


SLATE = (GRANITE, ramp("#4a4452", "#665e6a", "#857b84", "#a5999e", "#c3b6b6", "#ddd2cc", "#f4ece2"), ramp("#4c4648", "#6a605e", "#8a7d78", "#aa9b92", "#c8b8aa", "#e1d3c2", "#f6ecdc"))


def sign():
    """A board at the way in, a blossom cut into it, a little roof over it."""
    v = Vox(42, 18, 42)
    for x in (-11, 11): v.add(v.cyl(x, -6, 2.0, 0, 30), CEDAR, soft=0.7, flat=True)
    v.add(v.box(-15, 15, -7.4, -4.6, 8, 22), HONEY, tone=0.3, tex=lambda X, Y, Z, top: np.where(~top & (np.mod(Z + 60, 5) < 1), -1.0, 0)); f = np.minimum.reduce([np.hypot(v.X - 3.3 * np.cos(a), v.Z - 15 - 3.3 * np.sin(a)) for a in np.arange(5) * 1.2566 + 1.57]) < 2.5; v.add(f & (v.Y > -5.4) & (v.Y < -4), ROSE, tone=1.0); v.add((np.hypot(v.X, v.Z - 15) < 1.6) & (v.Y > -5) & (v.Y < -3.4), MUSTARD, tone=1.4); zr = 34 - 0.62 * np.abs(v.Y + 6); v.add((np.abs(v.X) < 18) & (v.Y > -14) & (v.Y < 0.4) & (v.Z < zr) & (v.Z > zr - 2.4), VERD, soft=1.0, edge=0.2, tex=lambda X, Y, Z, top: np.where(np.mod(X + 90, 5) < 1, 0.9, np.where(np.mod(X + 90, 5) < 2, -0.8, 0))); return v.sheet()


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


def bubble(what):
    """What somebody thinks of: a small cloud over their head with one thing in it, no words."""
    s = Sheet(24, 26, 12, 25); yy, xx = np.mgrid[0:26, 0:24]; X, Y = xx - 11.5, yy - 9.5; r = np.abs(X / 10.6) ** 2.7 + np.abs(Y / 9.0) ** 2.7; tail = (Y > 6) & (np.abs(X + 0.5) < 5.4 - (Y - 6) * 0.72) & (Y < 13.6); m = (r < 1) | tail; s.on[:] = m; c = np.asarray(CREAM, F); s.rgb[:] = c[5]; s.rgb[(Y > 4.4) & (r < 1) & ~tail] = c[4]; e = m & ~(np.roll(m, 1, 0) & np.roll(m, -1, 0) & np.roll(m, 1, 1) & np.roll(m, -1, 1)); s.rgb[e] = hexc("#8a6a78")
    P = dict(t=TEAL[3], a="#a8c04e", w=CREAM[2], r=LACQUER[3], R=LACQUER[5], g=LEAF[3], G=LEAF[5], n=WALNUT[1], b=WALNUT[3], o=WALNUT[4], y="#f58a24", Y="#ffc848", W="#fffaf0", p=ROSE[3], P=ROSE[5]); rows = THINGS[what]; x0, y0 = 12 - max(map(len, rows)) // 2, 10 - len(rows) // 2
    for j, q in enumerate(rows):
        for i, ch in enumerate(q):
            if ch != ".": s.rgb[y0 + j, x0 + i] = hexc(P[ch]) if isinstance(P[ch], str) else P[ch]
    s.cast = None; s.glow = None; return s


def sheet(path, times=4):
    from PIL import Image
    from wonderkit import LOOKS, REPO, figure
    from teahouse import old_man
    W, H = 480, 420; g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(F)[100:100 + H, 60:60 + W].copy()
    def put(s, x, y):
        c = getattr(s, "cast", None)
        if c is not None: q = np.argwhere(c) + [y - s.oy, x - s.ox]; q = q[(q[:, 0] >= 0) & (q[:, 0] < H) & (q[:, 1] >= 0) & (q[:, 1] < W)]; g[q[:, 0], q[:, 1]] *= np.array([0.58, 0.62, 0.68])
        for a, b in np.argwhere(s.on):
            i, j = y - s.oy + a, x - s.ox + b
            if 0 <= i < H and 0 <= j < W: g[i, j] = s.rgb[a, b]
    f = figure(LOOKS[1], "front", None, None); f.cast = None; put(f, 14, 50); g[230:276, 6:170] = np.array([124, 196, 194])
    for s, x, y in ((lantern(0), 40, 50), (lantern(1, 0.0), 74, 50), (lantern(2, 1.0, True), 112, 50), (paper(0), 142, 20), (paper(1), 158, 20), (paper(2), 174, 20), (paper(0, 0.0), 190, 20), (gate(), 240, 66), (shrine(), 326, 66), (fox(), 384, 50), (fox("light"), 414, 50), (sign(), 452, 50), (parasol(), 60, 130), (seat(0), 118, 132), (seat(1), 146, 132), (old_man("cane", 5.0), 170, 132), (table(), 222, 132), (swing(3), 290, 134), (hammock(), 370, 130), (fox_run(0.1), 446, 128), (fox_run(0.45), 446, 96),
                    (bath_screen(), 50, 180), (tubs(), 118, 180), (spout(0), 190, 184), (spout(1.0), 270, 184), (boat(), 370, 182), (block_and_axe(), 448, 180), (capybara(), 34, 262), (capybara(False), 88, 262), (capybara(True, True), 134, 260), (tea_row(5, 0), 226, 222), (tea_row(5, 1, 2), 226, 246), (tray(), 304, 224), (bed_of(), 370, 226), (bed_of("carrot"), 436, 226), (bench(), 170, 226)): put(s, x, y)
    for k, w in enumerate(THINGS): put(bubble(w), 300 + 26 * k, 330)
    for k in range(2): put(float_light(k), 20 + 20 * k, 246)
    for k in range(5): put(bell(k, (0, 0.6, -0.6, 0, 0.3)[k], float(k == 3)), 210 + 46 * k, 310)
    for k in range(9): put(paver(k, 7 + 2 * h(k, 9)), 20 + 21 * k, 306)
    for k in range(9): put(cobble(k, 7 + 3 * h(k, 8), 3.6 + 1.8 * h(k, 7)), 20 + 21 * k, 334)
    Image.fromarray(np.clip(g[:342], 0, 255).astype(np.uint8)).resize((W * times, 342 * times), 0).save(path)


if __name__ == "__main__": sheet(sys.argv[1])
