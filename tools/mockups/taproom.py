# What stands in the tavern (24 December 2026; the owner: "Super engaging, nice, amazing and cozy place! Social and alive"). Each thing is a solid built with block.py and looked down on, as the tea house's are (tearoom.py, whose kitchen, books and barrels serve here too): the bar and the shelves behind it, the great
# hearth, tables with supper on them, benches and chairs to every side, beds for whoever stays the night. What lives there and is no person is one skin (solid.py): the mole the place is named for, asleep by the fire since before there was a door.
#
#   python3 -W ignore tools/mockups/taproom.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import DEEP, F, Vox, bands, field, h, lumps, mix, ramp, specks, together, weave, wood  # noqa: E402,F401
from kit import Sheet, hexc  # noqa: E402
import solid as SO  # noqa: E402
from tearoom import BLOOM, BRASS, CEDAR, CLAY, CREAM, FIRE, HONEY, INDIGO, IRON, LACQUER, LEAF, MADDER, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, STONE, STRAW, TEAL, WALNUT, books, bowl, candle, clock, jar  # noqa: E402,F401

OAK = ramp("#3a2523", "#54352b", "#714a35", "#906342", "#ae7f52", "#ca9c68", "#e6c18c")
FIELD = ramp("#3c3541", "#544a55", "#6f6269", "#8b7c7e", "#a79895", "#c4b7ae", "#e2d8ca")                    # stones of a field: warmer than the well's and the lanterns'
GLASS = ramp("#1f4a42", "#2f6a55", "#45896a", "#66aa82", "#92caa0", "#c3e6c2", "#f0fff0")
AMBER = ramp("#6a2c18", "#98461c", "#c86a22", "#ea9434", "#fbbd57", "#ffe08c", "#fff8d6")
WINE = ramp("#3a1626", "#5a2034", "#7e2e42", "#a24454", "#c4636a", "#e08f8c", "#f8c6b8")
PEWTER = ramp("#3a3d4c", "#535768", "#707586", "#8f95a3", "#afb5be", "#d0d5d8", "#f2f4f2")
CRUST = ramp("#6b3a20", "#8f5426", "#b57430", "#d49646", "#eab765", "#f8d892", "#fff2c8")
SLATE = ramp("#22252f", "#2f333f", "#3e4351", "#525867", "#6d7382", "#9197a2", "#c2c6cc")
MOSSY = ramp("#2a4434", "#395c3e", "#4d7449", "#688f57", "#8cab69", "#b7ca8a", "#e3ebbb")


# ------------------------------------------------------------------------------------------------------------ small things

def mug(v, x, y, z, foam=True, side=1, tones=HONEY):
    """A mug of staves with a pewter band, foam on it."""
    v.add(v.turned(x, y, [(z, 2.3), (z + 4.4, 2.5)]), tones, soft=0.6, flat=True, tone=0.3, tex=lambda X, Y, Z, top: np.where(~top & (np.abs(Z - z - 2.2) < 0.6), -1.7, 0)); v.add(v.tube([(x + side * 2.2, y, z + 3.4), (x + side * 4.0, y + 0.2, z + 2.8), (x + side * 2.2, y, z + 0.9)], 0.6), tones, tone=0.4)
    if foam: v.add(v.ball(x, y, z + 4.7, 2.5, 2.0, 1.4), CREAM, soft=0.8, tone=1.0)
    else: v.add(v.cyl(x, y, 1.7, z + 3.6, z + 4.5), WALNUT, tone=-0.6)


def bottle(v, x, y, z, tones=GLASS, high=8.0, r=1.7, label=None):
    v.add(v.turned(x, y, [(z, r), (z + high * 0.58, r), (z + high * 0.74, r * 0.5), (z + high, r * 0.46)]), tones, soft=0.7, flat=True, tone=0.1, tex=lambda X, Y, Z, top: np.where((X < x - r * 0.35) & (Z < z + high * 0.55), 1.3, 0)); v.add(v.cyl(x, y, r * 0.6, z + high, z + high + 1.0), CLAY, flat=True, tone=0.4)
    if label is not None: v.add(v.turned(x, y, [(z, r + 0.25), (z + high * 0.58, r + 0.25)]) & (v.Z > z + 1.4) & (v.Z < z + 4.0) & (v.Y > y), label, tone=0.6)


def bread(v, x, y, z, k=1.0): v.add(v.ball(x, y, z + 1.6 * k, 4.6 * k, 2.8 * k, 2.6 * k, 2.4), CRUST, soft=1.1, tone=0.2, tex=lambda X, Y, Z, top: np.where(top & (np.abs(np.mod(X + 0.5 * Y + 60, 3.0) - 1.5) < 0.5), 1.4, 0))


def plate(v, x, y, z, what=0):
    """A plate of supper: stew, a pie, cheese and an apple, or eaten bare."""
    v.add(v.cyl(x, y, 4.2, z, z + 1.0, ry=3.2), PEWTER, soft=0.5, flat=True, tone=0.5); v.add(v.cyl(x, y, 3.0, z + 0.6, z + 1.1, ry=2.2), PEWTER, flat=True, tone=-0.6)
    if what == 0: v.add(v.ball(x, y, z + 1.2, 2.8, 2.1, 1.0), RUSSETY, soft=0.6, tex=lambda X, Y, Z, top: 1.8 * (specks(np.round(X).astype(int), np.round(Y).astype(int), 3) > 0.7) - 0.5)
    elif what == 1: v.add(v.ball(x, y, z + 1.4, 3.0, 2.3, 1.6, 2.5), CRUST, soft=0.8, tone=0.4, tex=lambda X, Y, Z, top: np.where((np.mod(X + Y + 60, 3) < 1) | (np.mod(X - Y + 60, 3) < 1), 0.9, -0.5))
    elif what == 2: v.add(v.box(x - 2.6, x + 0.6, y - 1.4, y + 1.2, z + 1, z + 3.0), MUSTARD, tone=0.8, tex=lambda X, Y, Z, top: -1.3 * (specks(np.round(X).astype(int), np.round(Y - Z).astype(int), 8) > 0.84)); v.add(v.ball(x + 1.9, y, z + 2.2, 1.4, 1.2, 1.3), LACQUER, soft=0.7, tone=0.5)
    elif what == 3: v.add(v.ball(x + 0.6, y, z + 1.4, 1.2, 0.9, 0.7), CRUST, soft=0.4)


RUSSETY = ramp("#4c2228", "#70332e", "#954936", "#b86441", "#d58453", "#ecab74", "#fbd4a4")


def jug(v, x, y, z, tones=CLAY, k=1.0): v.add(v.turned(x, y, [(z, 2.4 * k), (z + 2.6 * k, 3.3 * k), (z + 5.6 * k, 2.6 * k), (z + 7.2 * k, 1.9 * k), (z + 8.4 * k, 2.4 * k)]), tones, soft=0.9, flat=True, tex=bands((z + 4.4 * k,), 0.7, 1.4)); v.add(v.tube([(x + 1.9 * k, y, z + 7.4 * k), (x + 4.6 * k, y, z + 6.0 * k), (x + 3.0 * k, y, z + 3.0 * k)], 0.75 * k), tones, tone=0.5)


# ------------------------------------------------------------------------------------------------------------ the bar

def back_bar(w=112, seed=3):
    """The shelves behind the bar: bottles of every colour on two boards, mugs that hang in a row from the third, two kegs lying on their sides with a tap each, and on top whatever guests have left behind."""
    v = Vox(w + 8, 16, 46, front=2); a = w / 2; T = (GLASS, AMBER, WINE, INDIGO, GLASS, CLAY, AMBER, TEAL, WINE, PEWTER)
    v.add(v.box(-a, a, -9, -7.8, 0, 28), WALNUT, tex=wood("y", 6, 3)); [v.add(v.box(x, x + 2.4, -9, 0.2, 0, 29), OAK, tone=0.1) for x in (-a, -14.4, 12, a - 2.4)]
    for z in (0, 10.6, 20.4, 28.4): v.add(v.box(-a - (z > 28), a + (z > 28), -9, 0.6 + 0.8 * (z > 28), z, z + 1.7), OAK, tone=0.6)
    # the kegs, in the middle
    for x in (-6.8, 6.4):
        r = 6.0; m = (np.hypot(v.X - x, v.Z - 8.2) < r) & (v.Y > -8) & (v.Y < 1.6); v.add(m, HONEY, soft=0.8, tone=-0.1, tex=lambda X, Y, Z, top, x=x: np.where(top, -1.4 * (np.abs(Y + 1.2) < 0.7) - 1.4 * (np.abs(Y + 5.4) < 0.7), 0)); face = (np.hypot(v.X - x, v.Z - 8.2) < r - 1.1) & (v.Y > 0.6) & (v.Y < 1.7); v.add(face, PALE, tone=0.0, tex=lambda X, Y, Z, top: np.where(np.mod(X + 60, 3) < 1, -0.9, 0)); v.add(v.box(x - 0.8, x + 0.8, 1.4, 4.0, 5.2, 6.6), BRASS, tone=0.8); v.add(v.box(x - 0.6, x + 0.6, 2.8, 3.8, 6.4, 8.8), BRASS, tone=1.2)
    v.add(v.box(-13, 12.6, -8, 1.0, 1.2, 3.0), OAK, tone=-0.2)
    # bottles, left and right
    for j, z in enumerate((1.7, 12.3)):
        for x0, x1 in ((-a + 3.4, -15.2), (15.4, a - 3.2)):
            x = x0 + 1.4
            while x < x1 - 1.0:
                k = h(int(x * 3), j, seed); c = T[int(10 * h(int(x * 3), j, seed + 1))]
                if k > 0.84 and x < x1 - 6: jar(v, x + 1.6, -4.0, z, 3.0, 4.6, (CLAY, TEAL, CREAM)[int(3 * h(int(x), j, 9))], label=True); x += 7.2; continue
                bottle(v, x, -4.2 + 1.4 * (h(int(x), j, 6) - 0.5), z, c, 6.2 + 2.0 * h(int(x * 3), j, seed + 2), 1.6 + 0.3 * (k < 0.3), CREAM if k > 0.45 else None); x += 4.1 + 0.8 * k
    # mugs on their hooks
    n = int((w - 34) / 2 / 6.6)
    for s in (-1, 1):
        for i in range(n): x = s * (17.4 + 6.6 * i); v.add(v.turned(x, -1.6, [(22.6, 1.9), (26.6, 2.1)]), PEWTER if (i + (s > 0)) % 3 else HONEY, soft=0.6, flat=True, tone=0.4); v.add(v.tube([(x, -1.6, 27), (x, -1.6, 28.6)], 0.5), IRON, tone=1.0)
    # on top
    jug(v, -a + 8, -4.4, 30, CLAY); jug(v, -a + 17, -4.2, 30, TEAL, 0.8); v.add(v.cyl(-a + 29, -7.0, 5.4, 30, 40, ry=0.9), PEWTER, soft=0.5, tone=0.6, tex=lambda X, Y, Z, top: np.where(np.abs(np.hypot(X + a - 29, Z - 35) - 3.4) < 0.6, -1.0, 0)); books(v, 24, -1.6, 30, 3, 5); clock(v, -1, -3.4, 30); bottle(v, 36, -4, 30, AMBER, 8.4, 2.0, CREAM); v.add(v.ball(a - 9, -4.4, 33.4, 4.2, 3.4, 3.6), GLASS, soft=1.0, tone=1.0); v.add(v.box(a - 12, a - 6, -5, -3.6, 32, 33.6), WALNUT, tone=0.6); v.add(v.tube([(a - 9, -4.3, 33), (a - 9, -4.3, 36)], 0.5), WALNUT); v.add(v.box(a - 10.6, a - 7.4, -4.6, -4, 34, 36), CREAM, tone=0.8)
    return v.sheet()


def bar(w=112):
    """The bar: panels of dark oak, a rail of brass for the feet, a board on top worn pale by elbows; a cloth, mugs waiting, nuts, pickled eggs in a glass, a bell, half a pie, a candle at each end."""
    v = Vox(w + 8, 24, 34, front=5); a = w / 2; v.add(v.box(-a, a, -12, 0, 0, 12), OAK, tone=-0.9); v.add(v.box(-a - 1, a + 1, -14, 2.0, 12, 14.8), HONEY, tone=0.25, tex=wood("x", 5, 9, long=52)); v.add(v.box(-a, a, -12, 0.9, 0, 1.8), WALNUT, tone=-0.4); v.add(v.box(-a, a, -12, 0.9, 10.4, 12), OAK, tone=0.0)
    n = int(round(w / 14.0))
    for i in range(n): x0, x1 = -a + w * i / n, -a + w * (i + 1) / n; v.add(v.box(x0 + 1.4, x1 - 1.4, -1, 0.9, 2.8, 9.8), OAK, tone=0.1); v.add(v.box(x0 + 3.0, x1 - 3.0, -1, 1.5, 4.2, 8.6), OAK, tone=0.7)
    v.add(v.tube([(-a + 3, 3.0, 3.2), (a - 3, 3.0, 3.2)], 0.9), BRASS, soft=0.4, tone=0.6); [v.add(v.tube([(x, 0, 3.2), (x, 3.0, 3.2)], 0.7), BRASS) for x in np.linspace(-a + 6, a - 6, 5)]
    x = -a + 9; candle(v, x, -6, 14.8); mug(v, x + 9, -7.4, 14.8); mug(v, x + 15, -9.0, 14.8, side=1); mug(v, x + 14, -4.6, 14.8, False)
    jar(v, x + 30, -8.0, 14.8, 3.6, 6.6, GLASS, label=False, lid=PALE); [v.add(v.ball(x + 30 + dx, -5.4, 16.6 + dz, 1.1, 0.9, 1.0), CREAM, tone=0.8) for dx, dz in ((-1.4, 0), (1.2, 0.4), (0, 2.2))]
    bowl(v, x + 43, -6, 14.8, 4.4, CLAY, CRUST); [v.add(v.ball(x + 43 + dx, -6 + dy, 18.4, 1.0, 0.9, 0.9), CRUST, tone=0.8 * (k % 2)) for k, (dx, dy) in enumerate(((-2, -1), (0.4, -1.6), (2, 0), (-0.6, 0.6), (1.0, 1.0)))]
    v.add(v.box(x + 53, x + 64, -10, 2.8, 14.2, 15.5) | v.box(x + 53, x + 64, 1.6, 3.0, 8.4, 15.4), LACQUER, tone=0.3, tex=lambda X, Y, Z, top: np.where((np.mod(X + 90, 4) < 1) | (np.mod(np.where(top, Y, -Z) + 90, 4) < 1), 1.5, 0))
    v.add(v.cyl(x + 73, -6.4, 6.2, 14.8, 16), PEWTER, flat=True, soft=0.5, tone=0.3); an = np.arctan2((v.Y + 6.4) / DEEP, v.X - x - 73); v.add(v.cyl(x + 73, -6.4, 5.0, 16, 19.4) & ~((an > 0.2) & (an < 1.7)), CRUST, soft=0.7, flat=True, tone=0.3, tex=lambda X, Y, Z, top: np.where(top & ((np.mod(X + Y + 60, 3) < 1) | (np.mod(X - Y + 60, 3) < 1)), 1.0, 0)); v.add(v.cyl(x + 73, -6.4, 4.2, 16, 18.6) & ~((an > 0.2) & (an < 1.7)) & (np.abs(an - 0.95) < 0.9), WINE, tone=0.4)
    v.add(v.turned(x + 84, -5, [(14.8, 2.6), (16.2, 2.4), (17.6, 0.8)]), BRASS, soft=0.7, tone=0.5); v.add(v.ball(x + 84, -5, 18.2, 0.8), BRASS, tone=1.2); mug(v, x + 91, -8, 14.8); candle(v, a - 4.6, -6, 14.8)
    return v.sheet()


def stool(tones=HONEY):
    """A stool with a round seat, worn in the middle."""
    v = Vox(18, 14, 10)
    for x in (-4.0, 4.0):
        for y in (-9, -3.2): v.add(v.tube([(x, y, 0), (x * 0.8, -6 + (y + 6) * 0.8, 5)], 1.0), OAK)
    v.add(v.cyl(0, -6, 5.6, 4.6, 6.8), tones, soft=0.6, flat=True, tone=0.2, tex=lambda x, y, z, top: np.where(top & (np.abs(np.hypot(x, (y + 6) / 0.8) - 3.4) < 0.5), -0.7, 0)); return v.sheet()


# ------------------------------------------------------------------------------------------------------------ the hearth

def fireplace(t=0.0, w=64):
    """The great hearth: a breast of field stones as broad as four people, an arch over the fire, a beam of oak across it with a life's worth of things on it, a cauldron on its chain, irons and a basket of wood beside."""
    v = Vox(w + 10, 30, 62, front=8); a = w / 2; st = lambda x, y, z, top: stones(x, np.where(top, y, y - z), z, top)
    v.add(v.box(-a, a, -16, 0, 0, 34, 1.5), FIELD, soft=0.8, tex=stones); v.add((np.abs(v.X) < a - np.clip((v.Z - 34) * 1.25, 0, 14)) & (v.Y > -16) & (v.Y < -2.0) & (v.Z > 33) & (v.Z < 58), FIELD, soft=0.8, tone=-0.2, tex=stones)
    # its mouth, black with soot within, and round the arch a ring of set stones
    hw, hh = 17.0, 13.0; arch = lambda e: (np.abs(v.X) < hw + e) & (v.Z < hh + (6.5 + e) * np.sqrt(np.clip(1 - (v.X / (hw + e)) ** 2, 0, 1)))
    v.add(arch(3.6) & (v.Y > -1) & (v.Y < 1.4) & ~arch(0), FIELD, soft=0.5, tone=0.7, tex=lambda x, y, z, top: np.where(np.mod(np.where(z > hh, np.arctan2(z - hh, x) * 7.4, z * 1.0) + 60, 4.6) < 0.9, -1.8, 0)); v.cut(arch(0) & (v.Y > -13)); v.add(arch(0.2) & (v.Y > -14.4) & (v.Y < -12.6), SLATE, tone=-1.5, tex=lambda x, y, z, top: 1.6 * np.exp(-((x / 9) ** 2) - ((z - 5) / 6) ** 2) + 0.7 * (specks(np.floor((x + 90) / 6).astype(int), np.floor(z / 4).astype(int), 2) - 0.5))
    v.add(v.box(-a - 1, a + 1, 0, 7.4, 0, 1.6), FIELD, tone=0.3, tex=lambda x, y, z, top: np.where(top & (np.mod(x + 90 + 7 * (y > 3.6), 14) < 1) | top & (np.abs(y - 3.6) < 0.5), -1.7, 0.4 * (specks(np.floor((x + 90) / 14).astype(int), np.floor(y / 4).astype(int), 6) - 0.5)))
    # the fire
    v.add(v.box(-17, 17, -13, 0, 0, 0.8), SLATE, tone=-1.2, tex=lambda x, y, z, top: 2.6 * np.exp(-((x / 11) ** 2) - ((y + 6) / 5) ** 2)); v.add(v.ball(0, -6.4, 0.8, 11.4, 3.8, 1.8), FIRE, shine=1, tone=-0.6, tex=lambda x, y, z, top: 2.4 * (field(x + 50, y * 2 + 50 + t * 1.4, 2.4, 5) - 0.45))
    for p, q in (((-10.4, -5.6, 1.8), (5.4, -2.4, 2.2)), ((10.6, -5.4, 1.8), (-4.4, -3.0, 4.6))): v.add(v.tube([p, q], 1.8), WALNUT, soft=0.8, tone=0.3, tex=lambda x, y, z, top: 1.6 * (specks(np.floor((x + 60) / 3).astype(int), np.floor((y + z) / 1.5).astype(int), 4) > 0.8)); v.add(v.ball(*q, 1.5, 1.4, 1.6), HONEY, tone=0.5)
    # the cauldron
    v.add(v.tube([(0, -9.4, 13), (0, -9.4, 19)], 0.6), IRON, tone=0.8)
    # the beam and what is on it
    v.add(v.box(-a - 2.4, a + 2.4, -15, 4.4, 24, 28.4), OAK, tone=0.4, tex=wood("x", 5, 5, long=44)); [v.add(v.box(x - 2, x + 2, 0, 3.6, 19.4, 24), OAK, tone=-0.2) for x in (-a + 4, a - 4)]
    candle(v, -a + 4, 0.6, 28.4); jug(v, -a + 13, 0, 28.4, CLAY, 0.8); v.add(v.box(-a + 20, -a + 27, 0.2, 1.8, 28.4, 35.4), OAK, tone=0.8); v.add(v.box(-a + 21.2, -a + 25.8, 1.4, 2.2, 29.6, 34.2), TEAL, tone=0.6, tex=lambda x, y, z, top: np.where(z < 31.4, -1.2, np.where(np.hypot(x + a - 24.4, z - 32.8) < 0.9, 3.4, 0)))
    small_mole(v, 3.4, 0.4, 28.4); books(v, 15.4, 2.6, 28.4, 2, 7); bottle(v, 22.6, 0.4, 28.4, GLASS, 7.0, 1.8, CREAM); candle(v, a - 4, 0.6, 28.4)
    # a shield over it, with the house's sign
    m = (np.abs(v.X) < 7.4 * np.sqrt(np.clip((v.Z - 37.4) / 8.0, 0, 1))) & (v.Z < 52.4) & (v.Z > 37.4) & (v.Y > -2.4) & (v.Y < -0.6); v.add(m, LACQUER, soft=0.4, tone=0.1, tex=lambda x, y, z, top: np.where(np.abs(x) > 7.4 * np.sqrt(np.clip((z - 37.4) / 8.0, 0, 1)) - 1.2, 2.4, 0) + np.where(z > 51.2, 2.4, 0)); v.add((np.hypot(v.X, (v.Z - 45.4) * 1.25) < 4.0) & (v.Y > -1.4) & (v.Y < -0.2), SLATE, tone=0.8, soft=0.5); v.add((np.hypot(v.X - 3.4, (v.Z - 44.8)) < 1.3) & (v.Y > -1.2) & (v.Y < 0.2), ROSE, tone=0.4)
    s = v.sheet(); flames(s, 0, -8, t, HEARTH, clear=lambda x, y: abs(x) < 16 and y > -24); return s


HEARTH = ((-8.6, 3.0, 8.5), (-3.6, 3.7, 13.5), (2.4, 3.9, 15.5), (7.8, 3.0, 10.0), (-6.0, 2.4, 6.5), (5.2, 2.6, 8.0), (-0.6, 3.0, 9.0))


def flames(s, x0, y0, t, tongues, clear=None):
    """Fire on a sheet: tongues, each narrow at its root, broad at a third of its height and ending in a point, that lean and lick by turns. Four tones, the palest at the heart; a spark or two over it."""
    H, W = s.on.shape; yy, xx = np.mgrid[0:H, 0:W]; X, U = xx - s.ox - x0 + 0.0, -(yy - s.oy - y0) + 0.5; heat = np.full((H, W), -1.0)
    for k, (x, r, g) in enumerate(tongues):
        a = np.sin(t * 4.6 + k * 2.3) + 0.5 * np.sin(t * 9.1 + k * 1.1); top = g * (1 + 0.16 * a); u = U / top; ok = (u >= 0) & (u < 1); lean = (1.6 * np.sin(t * 3.7 + k * 1.7) + 0.5) * np.clip(u, 0, 1) ** 1.6; w = r * np.sqrt(np.clip(u, 0, 1) + 0.10) * np.clip(1 - u, 0, 1) ** 0.85 * 2.05; q = 1 - np.abs(X - x - lean) / np.maximum(w, 0.35); heat = np.maximum(heat, np.where(ok & (q > 0), q * (1.15 - 0.95 * u) + 0.10, -1))
    lv = np.where(heat < 0, 0, np.where(heat < 0.24, 1, np.where(heat < 0.50, 2, np.where(heat < 0.80, 3, 4)))); on = lv > 0
    if clear is not None: on &= np.array([[clear(b - s.ox, a - s.oy) for b in range(W)] for a in range(H)])
    if s.glow is None: s.glow = Sheet(W, H, s.ox, s.oy)
    for n, c in ((1, FIRE[2]), (2, FIRE[3]), (3, FIRE[4]), (4, FIRE[5])): m = on & (lv == n); s.rgb[m] = c; s.on |= m; s.glow.on |= m; s.glow.rgb[m] = c
    for k in range(3):
        u = (t * 0.55 + k * 0.37) % 1.0; x, y = int(x0 + (k - 1) * 5 + 3 * np.sin(5 * u + k)), int(y0 - 9 - 15 * u)
        if clear is None or clear(x, y): s.put(x, y, FIRE[5 if u < 0.5 else 3]); s.glow.put(x, y, FIRE[5 if u < 0.5 else 3])


def stones(x, y, z, top):
    """Field stones, round, each its own tone, mortar between: a course to every six pixels."""
    q = np.where(top, y, -z) + 90; c = np.floor(q / 6.2); off = (c % 2) * 4.3 + 2.4 * (specks(c.astype(int), 0 * c.astype(int) + 5, 3) - 0.5); u = x + 90 + off; i = np.floor(u / 9.0); a, b = np.mod(u, 9.0) - 4.5, np.mod(q, 6.2) - 3.1; wide = 4.1 + 0.4 * (specks(i.astype(int), c.astype(int), 8) - 0.5); r = np.abs(a / wide) ** 2.6 + np.abs(b / 2.75) ** 2.6; t = 1.5 * (specks(i.astype(int), c.astype(int), 21) - 0.5) + np.where((a < -1.0) & (b < -0.8), 0.7, 0) - np.where((a > 1.8) | (b > 1.5), 0.45, 0); return np.where(r > 1, -2.0, t)


def small_mole(v, x, y, z):
    """The mole, carved, on the beam."""
    v.add(v.ball(x, y, z + 2.4, 3.8, 2.4, 2.6), WALNUT, soft=0.9, tone=0.2); v.add(v.ball(x + 3.6, y + 0.4, z + 1.8, 1.4, 1.2, 1.2), ROSE, soft=0.5, tone=0.2); v.add(v.ball(x - 0.4, y, z + 5.0, 1.8, 1.4, 1.2), LACQUER, soft=0.5, tone=0.4)


# ------------------------------------------------------------------------------------------------------------ tables, and what one sits on

def long_table(w=64, seed=0, laid_=True):
    """A long table of oak boards: supper on it, candles down its middle."""
    v = Vox(w + 8, 22, 28); a = w / 2
    for x in (-a + 6, a - 6): v.add(v.box(x - 1.6, x + 1.6, -13, -2, 0, 9), OAK, tone=-0.4); v.add(v.box(x - 2.0, x + 2.0, -14, -1, 0, 1.8), OAK, tone=-0.1)
    v.add(v.box(-a + 6, a - 6, -8.6, -6.4, 4, 6), OAK, tone=-0.6); v.add(v.box(-a, a, -15.4, 0.6, 9, 11.6), HONEY, tone=-0.15, tex=wood("x", 4, 4 + seed, long=38, nails=True))
    if laid_:
        n = int(w / 16)
        for i in range(n):
            x = -a + 8 + 16 * i
            if (i + seed) % 2 == 0: plate(v, x + 1.0, -3.2, 11.6, int(4 * h(i, seed, 5)))
            else: mug(v, x + 2.4, -3.8, 11.6, True)
            if (i + seed) % 3 == 1: plate(v, x + 1.4, -12.2, 11.6, int(4 * h(i, seed, 7)))
            elif (i + seed) % 3 == 0: mug(v, x - 3.4, -11.8, 11.6, True, -1)
        candle(v, -a + 18 + 10 * (seed % 2), -7.6, 11.6); bread(v, a - 20 - 8 * (seed % 2), -7.6, 11.6)
    else: candle(v, -4 + 6 * (seed % 2), -7.6, 11.6); bread(v, 8 - 20 * (seed % 2), -7.4, 11.6)
    return v.sheet()


def bench(w=64):
    v = Vox(w + 4, 12, 10); a = w / 2
    for x in (-a + 6, a - 6): v.add(v.box(x - 1.4, x + 1.4, -8, -1, 0, 5), OAK, tone=-0.3)
    v.add(v.box(-a + 1, a - 1, -9, 0, 5, 7), HONEY, tone=0.05, tex=wood("x", 5, 11, long=46)); return v.sheet()


def round_table(what="dice"):
    """A small round table on one leg: a game on it, a candle, or two cups."""
    v = Vox(34, 26, 24); v.add(v.turned(0, -11, [(0, 6.0), (1.6, 5.2), (2.6, 1.8), (9, 1.6)]), OAK, soft=0.8, flat=True); v.add(v.cyl(0, -11, 12.4, 9, 11.4), HONEY, soft=0.5, flat=True, tone=0.05, tex=lambda x, y, z, top: np.where(top & (np.mod(y + 60, 4) < 1), -1.0, 0) + np.where(top & (np.hypot(x, (y + 11) / 0.8) > 11.2), 0.6, 0))
    if what == "dice":
        candle(v, -1.0, -17.0, 11.4); v.add(v.turned(3.4, -5.8, [(11.4, 1.8), (14.6, 2.1)]), RUSSETY, soft=0.6, flat=True)
        for x, y in ((-0.8, -9.8), (1.4, -11.6), (-2.2, -12.4)): v.add(v.box(x - 0.9, x + 0.9, y - 0.8, y + 0.8, 11.4, 13.0), CREAM, tone=0.8, tex=lambda X, Y, Z, top, x=x, y=y: np.where(top & (np.hypot(X - x - 0.4, Y - y) < 0.6), -4, 0))
    elif what == "supper": candle(v, 0, -10.8, 11.4)
    elif what == "cards":
        candle(v, 0.4, -15.4, 11.4)
        for k, (x, y) in enumerate(((-5, -8), (-2.6, -10), (0.6, -7.4), (3.4, -10.4), (-6.0, -12.4))): v.add(v.box(x - 1.3, x + 1.3, y - 1.6, y + 1.6, 11.4, 12.0), CREAM, tone=0.8, tex=lambda X, Y, Z, top, x=x, y=y, k=k: np.where(np.hypot(X - x, Y - y) < 0.8, -3.0 if k % 2 else -2.2, 0))
    elif what == "board": v.add(v.box(-6.4, 6.4, -16, -6, 11.4, 12.8), WALNUT, tone=0.6, tex=lambda x, y, z, top: np.where(top & (np.abs(x) < 5.4) & (np.abs(y + 11) < 4.2), np.where((np.floor((x + 60) / 1.8) + np.floor((y + 60) / 1.4)) % 2 == 0, 2.6, -0.8), 0)); [v.add(v.turned(x, y, [(12.8, 0.9), (15.0, 0.5)]), c, tone=0.6, soft=0.3) for x, y, c in ((-4, -13.6, CREAM), (-1, -12.4, CREAM), (2.6, -14, CREAM), (-2.8, -8.6, LACQUER), (0.8, -9.6, LACQUER), (4, -8.0, LACQUER))]; candle(v, 0, -18.4, 11.4)
    return v.sheet()


def great_table():
    """Where whoever belongs there sits: a long oak top with round ends on two stout feet, boards within a rim pegged all round, three candles on a dish of iron, a pie with a piece gone and half a loaf on a checked cloth. One sits straight before it, behind it and at its ends."""
    v = Vox(70, 34, 30); c, e, r = -13.0, 18.0, 12.4; far = lambda x, y: np.hypot(np.maximum(np.abs(x) - e, 0), (y - c))
    for x in (-17, 17): v.add(v.turned(x, c, [(0, 5.6), (1.8, 5.0), (3.0, 2.2), (9, 2.0)]), OAK, soft=0.8, flat=True, tone=-0.2)
    grain = lambda x, y, z, top: np.where(top & (far(x, y) < 9.6) & (np.mod(y + 60.5, 5) < 1), -1.5, 0) + np.where(top & (np.abs(far(x, y) - 9.9) < 0.6), -1.4, 0) + np.where(top & (far(x, y) > 10.5), 0.7, 0) + np.where(top & (far(x, y) < 9.6) & (np.mod(x + 11 * np.floor((y + 60.5) / 5), 23) < 1), -1.2, 0) + np.where(~top, -0.5, 0)
    v.add(v.cyl(-e, c, r, 8.8, 11.6), HONEY, soft=0.5, flat=True, tex=grain); v.add(v.cyl(e, c, r, 8.8, 11.6), HONEY, soft=0.5, flat=True, tex=grain); v.add(v.box(-e, e, c - r, c + r, 8.8, 11.6), HONEY, soft=0.5, flat=True, tex=grain)
    v.add(v.turned(0, c - 0.6, [(11.6, 4.8), (12.4, 4.4)]), IRON, soft=0.4, flat=True, tone=0.4); [candle(v, x, c - 0.6 + y, 12.4) for x, y in ((-2.6, -1.2), (2.4, -1.8), (0.2, 1.6))]
    v.add(v.turned(-14.0, c + 1.6, [(11.6, 5.2), (12.2, 6.6)]), CREAM, soft=0.4, flat=True, tone=0.4); v.add(v.turned(-14.0, c + 1.6, [(12.0, 5.4), (14.2, 5.2), (15.0, 3.4)]), MUSTARD, soft=0.6, tone=0.7, flat=True, tex=lambda x, y, z, top: np.where(top & ((np.mod(x - y + 60, 4) < 1) | (np.mod(x + y + 60, 4) < 1)), 1.2, 0)); v.add(v.turned(-11.4, c + 3.4, [(14.0, 2.3), (15.4, 1.9)]), LACQUER, soft=0.4, flat=True, tone=0.4)
    v.add(v.box(9.4, 20.4, c - 3.0, c + 5.4, 11.6, 12.2, 0.4), CREAM, soft=0.3, tone=0.2, tex=lambda x, y, z, top: np.where(top & ((np.mod(x + 60, 4) < 1.2) | (np.mod(y + 60, 4) < 1.2)), -1.3, 0)); v.add(v.ball(14.8, c + 1.0, 13.8, 4.4, 2.8, 2.6), HONEY, soft=0.8, tone=1.6, tex=lambda x, y, z, top: np.where(np.mod(x + 60.6, 3) < 1.0, -2.0, 0))
    return v.sheet()


COLD = ramp("#24407c", "#3a66b4", "#5e96dc", "#96c8f4", "#ccecfc", "#f0fcff", "#ffffff")


def lonely_table():
    """His, in the dark end of the hall: small, square, older than the house, four scores across it as from claws, and a stub of a candle that burns blue."""
    v = Vox(34, 26, 28); [v.add(v.box(x - 1.1, x + 1.1, y - 1.1, y + 1.1, 0, 9.6), WALNUT, tone=-0.3) for x in (-9.4, 9.4) for y in (-14.0, -2.6)]
    v.add(v.box(-11.4, 11.4, -16.4, -0.8, 9.4, 11.4), WALNUT, soft=0.3, tone=-0.1, tex=lambda x, y, z, top: np.where(top & (np.mod(y + 60, 5) < 1), -1.0, 0) + np.where(top & (np.mod(x - 0.5 * y + 60.0, 3.0) < 1) & (np.abs(x + 3.0 - 0.5 * (y + 4)) < 6) & (y > -7.6) & (y < -2.0), 1.8, 0) + np.where(~top, -0.5, 0))
    v.add(v.turned(8.0, -4.4, [(11.4, 1.7), (12.2, 1.5), (13.6, 1.3)]), CREAM, soft=0.4, tone=0.0, flat=True); v.add(v.ball(6.6, -3.0, 11.6, 1.5, 1.0, 0.5), CREAM, tone=0.2); v.add(v.turned(8.0, -4.4, [(13.8, 1.0), (15.0, 1.4), (17.0, 0.7), (18.2, 0.3)]), COLD, shine=1, tone=1.0, flat=True)
    return v.sheet()


def bird_cage():
    """Beside his table, on a stand of its own: a cage of brass, its door open, with nothing in it but one black feather."""
    s = Sheet(20, 40, 10, 38); T = dict(zip("abcdef", ramp("#3a2430", "#5c3a34", "#8a5e34", "#b98a3e", "#e2b956", "#f8e39a"))); T.update(dict(zip("xyz", ramp("#232544", "#39436c", "#5c769a"))))
    s.rows(-6, -31, [
        ".....ee.....",
        "....e..d....",
        ".....dd.....",
        "...eeddcc...",
        "..ed.d.c.b..",
        ".e.d.d.c.cb.",
        "ee.d.d.c.c.b",
        "eedddddccccb",
        "e..d.d.c...b",
        "e..d.d.c.eeb",
        "e..d.d.ce..b",
        "e..d.dzce..b",
        "e..d.zyce..b",
        "e..dzyxc.eeb",
        "eeddddddcccb",
        ".edddccccbb.",
        "..cccbbbbb..",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        ".....db.....",
        "....edcb....",
        "...edccbb...",
        "..edcccbbb..",
        ".ddcccbbbba.",
        "..aaaaaaaa..",
    ], T); return s


def armchair(way="front", tones=MOSSY, seed=0, part=None):
    """A deep chair with wings, buttons in its back, its arms worn shiny, a cushion that does not match."""
    v = Vox(34, 28, 30, front=4); fig = lambda x, y, z, top: np.where(top, 0, 0.3) - 1.0 * ((np.hypot(np.mod(x + 60, 5) - 2.5, np.mod(z + 60, 5) - 2.5) < 0.8) & (z > 9))
    if way in ("front", "back"):
        s = 1 if way == "front" else -1; c = -9.0; yb = c - s * 6.4
        for x in (-7, 7):
            for y in (-15, -3): v.add(v.cyl(x, y, 1.3, 0, 3), WALNUT)
        v.add(v.box(-9, 9, c - 7, c + 7, 2.6, 7.0, 1.6), tones, soft=1.0, tone=-0.1); v.add(v.box(-7.4, 7.4, c - 5, c + 6.4, 6.0, 9.0, 1.8), (ROSE, MUSTARD, INDIGO)[seed % 3], soft=1.2, tone=0.2)
        v.add(v.box(-10, 10, yb - 2.4, yb + 2.4, 3, 22, 2.6), tones, soft=1.2, tone=0.1, tex=fig)
        for x in (-10.2, 10.2): v.add(v.box(x - 2.2, x + 2.2, c - 7, c + 7, 3, 12.4, 2.0), tones, soft=1.1, tone=0.4); v.add(v.box(x - 1.8, x + 1.8, min(yb, yb + s * 6), max(yb, yb + s * 6), 10, 20, 1.6), tones, soft=1.0, tone=0.2)
    else:
        s = 1 if way == "east" else -1; c = -9.0; xb = -s * 7.4
        if part != "arm":
            for x in (-8, 8): v.add(v.cyl(x, -15, 1.3, 0, 3), WALNUT)
            v.add(v.box(-9, 9, c - 7, c + 7, 2.6, 6.4, 1.6), tones, soft=1.0, tone=-0.1); v.add(v.box(-6, 9, c - 5.4, c + 5.6, 5.4, 8.4, 1.8) if s > 0 else v.box(-9, 6, c - 5.4, c + 5.6, 5.4, 8.4, 1.8), (ROSE, MUSTARD, INDIGO)[seed % 3], soft=1.2, tone=0.3)
            v.add(v.box(xb - 3.0, xb + 3.0, c - 8, c + 8, 3, 20, 2.8), tones, soft=1.3, tone=0.2, tex=fig); v.add(v.box(-9, 9, c - 9.2, c - 5.4, 3, 11.4, 1.8), tones, soft=1.1, tone=0.3)
        if part != "back": v.add(v.box(-9.4, 9.4, c + 5.2, c + 9.2, 3, 10.4, 1.9), tones, soft=1.2, tone=0.5); [v.add(v.cyl(x, -1.4, 1.3, 0, 3), WALNUT) for x in (-8, 8)]; v.add(v.ball(s * 8.4, c + 7.2, 7.6, 1.6, 2.2, 3.0), tones, soft=0.8, tone=0.8)
    return v.sheet()


# ------------------------------------------------------------------------------------------------------------ along the walls

def notice_board():
    """The board by the bar where everybody pins what they want: papers over papers, a red seal, a drawing of a lost cat; a little roof to keep the smoke off."""
    v = Vox(44, 10, 40, front=2)
    for x in (-15, 13): v.add(v.box(x, x + 2, -4, -2, 0, 30), OAK)
    v.add(v.box(-16, 16, -4, -2, 8, 28), CEDAR, tone=-0.5, tex=wood("x", 5, 4)); v.add((v.box(-17, 17, -4.4, -1.2, 7, 29)) & ~v.box(-14.6, 14.6, -5, 0, 9.4, 26.6), OAK, tone=0.5); v.add((v.Z > 28) & (v.Z < 34 - 0.30 * np.abs(v.X)) & (np.abs(v.X) < 19) & (v.Y > -7) & (v.Y < 1.4) & (v.Z > 31.6 - 0.30 * np.abs(v.X)), LACQUER, tone=0.1)
    for k, (x, z, w, hh, c, t) in enumerate(((-10.6, 20.6, 6.6, 7.6, CREAM, 0.4), (-2.6, 21.8, 7.4, 6.0, PALE, 0.8), (6.4, 20.0, 7.0, 8.4, CREAM, 0.6), (-9.0, 12.4, 7.6, 5.4, PALE, 0.3), (0.4, 13.0, 6.2, 7.0, CREAM, 0.7), (9.2, 11.8, 5.4, 5.4, MUSTARD, 1.0))):
        m = v.box(x - w / 2, x + w / 2, -2.4, -1.0, z - hh / 2, z + hh / 2); v.add(m, c, tone=t, tex=lambda X, Y, Z, top, x=x, z=z, w=w, hh=hh, k=k: np.where((np.mod(Z - z + 60, 2) < 1) & (np.abs(X - x) < w / 2 - 1.2) & (Z < z + hh / 2 - 1.6) & ((k != 2) | (Z < z - 1)), -2.0, 0)); v.add(v.ball(x, -0.9, z + hh / 2 - 0.9, 0.8, 0.6, 0.8), (LACQUER, BRASS)[k % 2], tone=0.8)
    v.add(v.ball(6.0, -0.8, 21.2, 1.8, 0.6, 1.5), WALNUT, tone=0.6); return v.sheet()


def slate():
    """A slate on legs: the day, the soup, and who sings."""
    v = Vox(28, 14, 30); v.add(v.tube([(-7, -2, 0), (-5.6, -5.4, 23)], 1.0), OAK, tone=0.4); v.add(v.tube([(7, -2, 0), (5.6, -5.4, 23)], 1.0), OAK, tone=0.4); v.add(v.tube([(0, -11, 0), (0, -6, 22)], 0.9), OAK); y = -2.0 - 3.4 * v.Z / 23; m = (np.abs(v.X) < 8.2) & (np.abs(v.Y - y - 0.6) < 1.0) & (v.Z > 5) & (v.Z < 22); v.add(m, OAK, tone=0.7); W_ = (np.mod(v.Z + 0.4, 4) < 1.2) & (v.Z < 18.6) & (v.Z > 7.4)
    def chalk(X, Y, Z, top): r = np.floor(Z / 4).astype(int); return np.where((np.mod(Z + 0.4, 4) < 1.1) & (Z < 19) & (Z > 7) & (np.abs(X + 0.6 * np.mod(r, 2)) < 5.0 - 0.9 * np.mod(r * 3, 3)) & (np.mod(X * 1.0 + r * 3 + 60, 5) > 1.0), 4.0, 0)
    v.add((np.abs(v.X) < 6.8) & (np.abs(v.Y - y - 1.0) < 1.2) & (v.Z > 6.4) & (v.Z < 20.6), SLATE, tone=0.2, tex=chalk); return v.sheet()


def dart_board():
    """A round of straw on the wall, three darts in it, and none where they should be."""
    v = Vox(26, 6, 34, front=3); r = np.hypot(v.X, v.Z - 21); v.add((r < 9.4) & (v.Y > -2.4) & (v.Y < 0), WALNUT, tone=0.2); an = np.arctan2(v.Z - 21, v.X); v.add((r < 7.8) & (v.Y > -1) & (v.Y < 0.8), STRAW, tone=0.3, tex=lambda x, y, z, top: np.where(np.hypot(x, z - 21) < 1.3, -3.6, np.where(np.abs(np.hypot(x, z - 21) - 4.6) < 0.6, -2.0, np.where(np.floor((np.arctan2(z - 21, x) + 3.3) / 0.63).astype(int) % 2 == 0, -0.9, 0.6))))
    for x, z, c in ((-3.0, 24.4, LACQUER), (4.8, 18.8, TEAL), (0.8, 16.0, LACQUER)): v.add(v.tube([(x, 0.6, z), (x + 0.6, 2.4, z + 0.8)], 0.55), IRON, tone=1.2); v.add(v.ball(x + 0.7, 2.6, z + 1.0, 0.9, 0.6, 0.9), c, tone=0.9)
    return v.sheet()


def side_bed(tones=INDIGO, who=False):
    """A bed along the wall, its head to the west: a frame of oak, a fat pillow, a quilt of squares, a blanket folded at the foot; `who` when somebody lies in it, the quilt is round over them."""
    v = Vox(64, 34, 22); a = 27; v.add(v.box(-a, a, -24, 0, 0, 6), OAK, tone=0.0, tex=wood("x", 5, 3)); v.add(v.box(-a - 1.6, -a + 1.4, -25, 0.8, 0, 15), OAK, tone=0.3); v.add(v.box(a - 1.4, a + 1.2, -25, 0.8, 0, 10), OAK, tone=0.2); [v.add(v.ball(x, y, z, 1.8), OAK, soft=0.6, tone=0.6) for x, z in ((-a, 16), (a, 11)) for y in (-24, 0)]
    v.add(v.box(-a + 1, a - 1, -23, -1, 5, 9.4, 2.0), CREAM, soft=1.0, tone=-0.2); v.add(v.box(-a + 2, -a + 13, -20, -4, 8.4, 12.8, 2.6), CREAM, soft=1.5, tone=0.5)
    q = v.box(-a + 15, a - 1.6, -24, 1.0, 5, 11.4, 2.6)
    if who: q = q | (v.ball(2, -11, 10.0, 21, 8.4, 6.4, 2.4) & (v.X > -a + 15))
    T = (tones, CREAM, tones, ROSE, MUSTARD, tones, TEAL)
    for i in range(6):
        for j in range(4):
            x0, y0 = -a + 15 + 6.4 * i, -24 + 6.4 * j; m = q & (v.X > x0) & ((v.X <= x0 + 6.4) | (i == 5)) & (v.Y > y0) & ((v.Y <= y0 + 6.4) | (j == 3)); v.add(m, T[int(7 * h(i, j, 31 + len(tones)))], soft=1.0, tone=0.1, tex=lambda X, Y, Z, top, x0=x0, y0=y0: np.where((np.mod(X - x0, 6.4) < 0.9) | top & (np.mod(Y - y0, 6.4) < 0.9), -0.9, 0))
    v.add(q & (v.X < -a + 18.4), CREAM, soft=1.0, tone=0.4); return v.sheet()


def bed(tones=INDIGO, who=0, wide=26, seed=0):
    """A bed, its head against the wall to the north: a frame of oak with knobs, a fat pillow, a quilt of squares turned back at the top. `who` when somebody lies in it (two in a broad one, 1 or 2 or 3 for both): the quilt is round over them, and their pillow has a hollow."""
    a = wide / 2; v = Vox(wide + 10, 48, 24); v.add(v.box(-a, a, -40, 0, 0, 6), OAK, tone=0.0, tex=wood("x", 5, 3)); v.add((np.abs(v.X) < a + 0.6) & (v.Y > -43) & (v.Y < -40) & (v.Z < 15 + 2.0 * np.cos(v.X / a * 1.4)), OAK, tone=0.4, tex=lambda x, y, z, top: np.where(~top & (np.mod(x + 60, 5) < 1), -1.0, 0)); v.add(v.box(-a, a, -1.6, 0.6, 0, 9.4), OAK, tone=0.3)
    for x in (-a, a): v.add(v.ball(x, -41.4, 16.4, 2.1), OAK, soft=0.8, tone=0.8); v.add(v.ball(x, -0.6, 10.2, 1.7), OAK, soft=0.8, tone=0.7)
    v.add(v.box(-a + 1, a - 1, -40, -2, 5, 9.4, 2.0), CREAM, soft=1.0, tone=-0.2); at = (0,) if wide < 34 else (-a / 2 + 0.6, a / 2 - 0.6); pw = a - 2.4 if wide < 34 else a / 2 - 1.6
    for x in at: v.add(v.box(x - pw, x + pw, -39, -28.6, 8.2, 13.0, 2.6), CREAM, soft=1.6, tone=0.6)
    q = v.box(-a - 0.6, a + 0.6, -24.6, -0.6, 4.6, 11.4, 2.6)
    for i, x in enumerate(at):
        if who >> i & 1: q = q | (v.ball(x, -14, 9.6, pw * 0.92, 13.4, 7.0, 2.5) & (v.Y > -24.6) & (v.Y < -0.6))
    T = (tones, CREAM, tones, ROSE, MUSTARD, tones, TEAL); sq = 6.5; n = int(np.ceil((wide + 1.2) / sq))
    for i in range(n):
        for j in range(4):
            x0, y0 = -a - 0.6 + sq * i, -24.6 + 6.2 * j; m = q & (v.X > x0) & ((v.X <= x0 + sq) | (i == n - 1)) & (v.Y > y0) & ((v.Y <= y0 + 6.2) | (j == 3)); v.add(m, T[int(7 * h(i, j, 31 + seed))], soft=1.0, tone=0.1, tex=lambda X, Y, Z, top, x0=x0, y0=y0: np.where((np.mod(X - x0, sq) < 0.9) | top & (np.mod(Y - y0, 6.2) < 0.9), -0.9, 0))
    v.add((q & (v.Y < -21.4)) | v.box(-a - 0.8, a + 0.8, -25.4, -21.6, 6, 12.4, 1.8), CREAM, soft=1.0, tone=0.5); s = v.sheet(); s.heads = [(int(round(x)), -36) for x in at]; return s


def night_stand(lit=True):
    """A small chest by a bed: a candle in a dish, a jug, a book somebody has not finished."""
    v = Vox(24, 16, 26); v.add(v.box(-7, 7, -11, 0, 1.4, 11), OAK, tone=0.0); v.add(v.box(-7.8, 7.8, -12, 0.8, 11, 12.8), OAK, tone=0.6); v.add(v.box(-5.6, 5.6, -1, 0.8, 3, 9.4), OAK, tone=0.4); v.add(v.box(-1, 1, 0, 1.8, 6, 7.4), BRASS, tone=0.8); [v.add(v.box(x - 1, x + 1, -10, -1, 0, 1.6), WALNUT) for x in (-6, 6)]
    if lit: candle(v, -3.6, -6.4, 12.8)
    jug(v, 3.6, -7.0, 12.8, TEAL, 0.62); return v.sheet()


def coat_stand():
    """By the door: a cloak, a scarf, two hats, and an umbrella that has seen no rain."""
    v = Vox(30, 22, 48); v.add(v.turned(0, -9, [(0, 5.4), (1.6, 4.6), (2.6, 1.5), (34, 1.2)]), WALNUT, soft=0.7, flat=True, tone=0.5)
    for a in range(5): q = a * 1.257 + 0.4; v.add(v.tube([(0, -9, 33), (5.6 * np.cos(q), -9 + 4.4 * np.sin(q), 35)], 0.8), WALNUT, tone=0.7)
    v.add(v.turned(-5.4, -6.4, [(9, 4.4), (16, 4.0), (26, 2.6), (33, 1.4)], 0.86), TEAL, soft=0.9, flat=True, tone=0.1, tex=lambda x, y, z, top: -0.9 * (np.mod(np.arctan2(y + 6.4, x + 5.4) * 2.6 + 30, 1.0) < 0.3) + np.where(z < 10.4, 0.9, 0))
    v.add(v.turned(5.4, -7.0, [(14, 3.6), (22, 3.2), (32, 1.4)], 0.8), RUSSETY, soft=0.9, flat=True, tone=0.1, tex=lambda x, y, z, top: -0.8 * (np.mod(np.arctan2(y + 7, x - 5.4) * 2.4 + 30, 1.0) < 0.3))
    v.add(v.tube([(1.4, -4.6, 34), (2.0, -4.0, 26), (1.4, -4.0, 17)], 1.3), MUSTARD, tone=0.4, tex=lambda x, y, z, top: np.where(np.mod(z, 5) < 1.6, -1.4, 0))
    v.add(v.turned(-1.0, -9.4, [(36, 5.8), (37.2, 5.8), (37.4, 3.4), (41, 2.9)], 0.8), OAK, soft=0.7, flat=True, tone=0.8, tex=lambda x, y, z, top: np.where((z > 37.2) & (z < 38.6), -2.2, 0)); v.add(v.ball(5.8, -7.4, 35.4, 3.6, 3.0, 2.4), INDIGO, soft=0.8, tone=0.5); return v.sheet()


def candle_stand():
    """Five candles on an arm of iron, as tall as a man."""
    v = Vox(28, 18, 52); v.add(v.turned(0, -7, [(0, 5.0), (1.4, 4.4), (2.4, 1.4), (12, 1.0), (13, 1.7), (14, 1.0), (28, 1.0)]), IRON, soft=0.7, flat=True, tone=0.8)
    for x, z in ((-9, 29), (-4.6, 31.4), (0, 33), (4.6, 31.4), (9, 29)): v.add(v.tube([(0, -7, 24), (x * 0.7, -7, 24.6), (x, -7, z)], 0.8), IRON, tone=0.9); v.add(v.cyl(x, -7, 1.9, z, z + 1), IRON, tone=1.2, flat=True); candle(v, x, -7, z + 0.4)
    return v.sheet()


def lute_stand():
    """Where the lute rests when nobody plays it."""
    v = Vox(24, 14, 32); [v.add(v.tube([(x, y, 0), (0, -6, 9)], 0.8), OAK, tone=0.3) for x, y in ((-5, -3), (5, -3), (0, -11))]; v.add(v.ball(0, -4.4, 11, 5.4, 2.6, 6.2), HONEY, soft=1.0, tone=0.3, tex=lambda x, y, z, top: np.where(np.mod(x + 60, 2.6) < 0.8, -0.6, 0)); v.add((np.hypot(v.X, v.Z - 11.6) < 1.6) & (v.Y > -3) & (v.Y < -1), WALNUT, tone=-0.6); v.add(v.tube([(0, -4.6, 16), (0, -6.4, 27)], 0.95), WALNUT, tone=0.4); v.add(v.box(-1.8, 1.8, -7.6, -5.8, 26, 29), OAK, tone=0.6); return v.sheet()


def cauldron_table():
    """The big table of the kitchen: dough under a cloth, flour, a rolling pin, carrots, a knife, a cabbage; a crock of butter."""
    from tearoom import cabbage, carrot
    v = Vox(66, 30, 30); a = 28
    for x in (-a + 3, a - 3):
        for y in (-19, -3): v.add(v.box(x - 1.6, x + 1.6, y - 1.6, y + 1.6, 0, 10), OAK, tone=-0.2)
    v.add(v.box(-a, a, -22, 0.6, 9.4, 12.4), PALE, tone=-0.3, tex=wood("x", 5, 8, long=40)); v.add(v.ball(-17, -12, 13.2, 7.4, 5.2, 3.6, 2.4), CREAM, soft=1.3, tone=0.6); v.add(v.box(-26, -8, -8.6, -5.6, 12.4, 13.4), CREAM, tone=0.9, tex=lambda x, y, z, top: 1.2 * (specks(np.round(x).astype(int), np.round(y).astype(int), 3) - 0.6)); v.add(v.tube([(-24, -5, 14.4), (-9, -4, 14.4)], 1.5), HONEY, soft=0.7, tone=0.6); v.add(v.tube([(-26.6, -5.2, 14.4), (-6.6, -3.8, 14.4)], 0.7), HONEY, tone=0.2)
    [carrot(v, 3 + 1.0 * k, -16 + 3.2 * k, 12.2, 0.1 * k) for k in range(3)]; v.add(v.box(9, 17, -7, -5.4, 12.4, 13.2), PEWTER, tone=1.4); v.add(v.box(16.6, 21, -7.2, -5.2, 12.4, 13.6), WALNUT); cabbage(v, 14, -15, 12.4); bowl(v, 23, -9, 12.4, 4.4, TEAL, MUSTARD); return v.sheet()


def hanging(w=44):
    """What hangs from a rod on the kitchen's wall: pans of copper, onions in a string, herbs."""
    v = Vox(w + 6, 7, 34, front=2); a = w / 2; v.add(v.tube([(-a, -2, 29), (a, -2, 29)], 0.8), IRON, tone=1.0)
    for k, x in enumerate(np.linspace(-a + 5, a - 5, 5)):
        if k in (0, 3): r = 4.0 - 0.6 * (k == 3); v.add((np.hypot(v.X - x, v.Z - 19) < r) & (v.Y > -2) & (v.Y < 0.6), ORANGE, soft=0.6, tone=-0.3, tex=lambda X, Y, Z, top, x=x: np.where((X < x - 1) & (Z > 19.6), 1.5, 0)); v.add(v.tube([(x, -1, 19 + r), (x, -1.6, 29)], 0.7), IRON, tone=0.8)
        elif k == 1: [v.add(v.ball(x + 1.3 * (-1) ** q, -0.6, 26 - 2.6 * q, 1.7, 1.4, 1.6), CRUST, soft=0.7, tone=0.3 * (q % 2)) for q in range(5)]
        else: v.add(v.tube([(x, -1, 28), (x, -1, 24)], 0.7), WALNUT); [v.add(v.ball(x + dx, -0.6, 21.6 + dz, 1.7, 1.2, 2.4), LEAF, soft=0.7, tone=0.4 + 0.4 * (q % 2)) for q, (dx, dz) in enumerate(((-1.6, 0.8), (1.6, 0.4), (0, -1.6)))]
    return v.sheet()


# ------------------------------------------------------------------------------------------------------------ the mole

FURRY = ramp("#2c2733", "#3a3342", "#4c4354", "#625869", "#7d7282", "#9d92a0", "#c4bac4")
SNOUT = ramp("#7c3a50", "#a4536a", "#cb7486", "#e898a2", "#f8bcbe", "#ffdcd8", "#fff2ec")


def mole(t=0.0, w=62):
    """The mole, asleep on a cushion of his own with his face to the room: his chin on the floor between his great pink hands, a nightcap over one ear, a quilt over his back. He breathes; that is all he has done for thirty years."""
    b = 0.5 + 0.5 * np.sin(t * 2 * np.pi); J = SO.join
    def cushion_(p): return SO.egg(p, (0, -15, 2.2), (27.5, 17.5, 4.6))
    def body(p): return SO.egg(p, (0, -20, 9.6 + 0.6 * b), (19.0 + 0.3 * b, 12.6, 10.4 + 1.0 * b))
    def head(p): d = SO.egg(p, (0, -8.6, 8.8 + 0.3 * b), (12.6, 9.0, 8.4)); return J(d, SO.egg(p, (0, -0.8, 5.6 + 0.3 * b), (6.4, 5.4, 4.6)), 3.0)
    def nose(p): return SO.egg(p, (0, 3.6, 7.4 + 0.3 * b), (3.1, 2.2, 2.2))
    def hands(p):
        q = (np.abs(p[0]), p[1], p[2]); d = SO.egg(q, (13.4, 0.0, 3.0), (5.4, 3.8, 2.6))
        for k in range(4): d = J(d, SO.limb(q, (10.2 + 2.3 * k, 2.0, 3.0, 1.35), (9.6 + 2.6 * k, 4.4 - 0.3 * abs(k - 1.5), 2.2, 0.8)), 0.6)
        return d
    def quilt(p): d = SO.egg(p, (0, -20.6, 10.0 + 0.6 * b), (20.6 + 0.3 * b, 13.4, 11.2 + 1.0 * b)); return np.maximum(d, p[1] + 13.6 + 0.10 * p[2] - 1.0 * np.cos(p[0] * 0.55))
    def cap(p): d = np.maximum(SO.egg(p, (2.4, -10.2, 11.8 + 0.3 * b), (9.6, 7.4, 7.0)), -(p[2] - 12.6 + 0.10 * p[0] - 0.30 * p[1] - 2.2)); return J(d, SO.limbs(p, [(4, -11, 17.4 + 0.3 * b, 5.0), (12, -9.6, 17.0 + 0.3 * b, 3.4), (18.4, -6.0, 11.6 + 0.4 * b, 2.0)], 2.2), 1.8)
    def brim(p): q = SO.egg(p, (2.2, -9.8, 11.4 + 0.3 * b), (10.8, 8.4, 7.0)); return np.maximum(q, np.abs(p[2] - 13.4 + 0.10 * p[0] - 0.30 * p[1] - 2.2) - 1.5)
    def pom(p): return SO.egg(p, (19.6, -4.4, 8.8 + 0.4 * b), (2.9, 2.6, 2.7))
    parts = (cushion_, body, head, nose, hands, quilt, cap, brim, pom); f = lambda x, y, z: np.min([q((x, y, z)) for q in parts], 0)
    def dress(x, y, z, n):
        d = np.stack([q((x, y, z)) for q in parts]); k = d.argmin(0); tone = np.zeros(len(x), F); r = np.array([1, 0, 0, 2, 2, 5, 3, 4, 4])[k]
        tone += np.where((k == 0) & (np.abs(z - 2.2) < 0.7), 1.0, 0); s_ = np.floor((x * 0.9 + z * 0.5 + 60) / 3.2).astype(int) % 2 == 0; r[(k == 6) & s_] = 4
        muzzle = (k == 2) & (np.hypot(x / 6.6, (z - 4.6) / 4.4) < 1) & (y > -3.4); r[muzzle] = 8; tone += np.where(muzzle, 0.3, 0)
        q = k == 5; vv = np.where(n[:, 2] > 0.35, y, y - z); i, j = np.floor((x + 60.0) / 6.0).astype(int), np.floor((vv + 60) / 5.6).astype(int); m = (i * 3 + j * 5) % 7; r[q] = np.array([5, 4, 6, 1, 7, 5, 6])[m[q]]; tone += np.where(q & ((np.mod(x + 60, 6.0) < 1.0) | (np.mod(vv + 60, 5.6) < 1.0)), -0.9, 0); hem = q & (y > -15.4); r[hem] = 4; tone += np.where(hem, 0.2, 0)
        tone += np.where((k == 1) | (k == 2) & ~muzzle, 0.5 * (specks(np.round(x).astype(int), np.round((y - z) / 2).astype(int), 5) - 0.5), 0); tone += np.where(k == 3, 0.8, 0); return tone, r
    s = SO.seen(f, w, 36, 9, 28, (FURRY, LACQUER, SNOUT, LACQUER, CREAM, TEAL, MUSTARD, INDIGO, DOWN), dress); o = int(round(0.3 * b))
    for e in (-1, 1):                                                                                                                                                    # his eyes, shut: two small smiles upside down
        for x, y in ((5, -11), (6, -10), (7, -10), (8, -11)): s.put(e * x - (1 if e < 0 else 0) + 0, y - o, EYE)
    for x, y in ((-1, -3), (0, -3)): s.put(x, y - o + 1, SNOUT[1])
    for e in (-1, 1):
        s.put(e * 7 - (1 if e < 0 else 0), -6 - o, SNOUT[2]); s.put(e * 8 - (1 if e < 0 else 0), -6 - o, SNOUT[2])
    s.glow = None; return s


DOWN = ramp("#5c4c56", "#7a6870", "#9a878a", "#b9a7a4", "#d6c6bd", "#ece0d4", "#fbf3e8")                                                                                       # the pale fur about his mouth
EYE = np.array([0x24, 0x1f, 0x2b], F)


# ------------------------------------------------------------------------------------------------------------ on the floor (24 December, the owner, of a round braided one and a red one with a pattern: they "don't really fit in")

BURGUNDY = ramp("#33191f", "#4a2327", "#62302f", "#7a4038", "#915345", "#ab6d57", "#c78e72")
SPRUCE = ramp("#1e2c2c", "#2a3d38", "#395245", "#4b6853", "#637f62", "#829878", "#a9b896")
NIGHT = ramp("#23263a", "#30364e", "#414a63", "#556077", "#6e798c", "#8d96a2", "#b2b7bc")
TOBACCO = ramp("#3b2822", "#533a2c", "#6d4f38", "#886646", "#a27e57", "#bb996e", "#d5b890")
DULLGOLD = ramp("#5c4028", "#7c5a32", "#9c773f", "#b99350", "#d0ae68", "#e2c78a", "#f0deb2")
UNDYED = ramp("#6e5a50", "#8c7665", "#a8927c", "#c1ad94", "#d6c5ab", "#e6dac3", "#f4ecda")


def pick_(tones, t): return np.asarray(tones, F)[np.clip(np.round(t), 0, len(tones) - 1).astype(int)].copy()


def wool_rug(w, d, field_=BURGUNDY, edge=None, motif=DULLGOLD, seed=0, along="x", fringe=True):
    """A thick rug of a farm's own wool: deep and quiet, a border with a row of small lozenges between two lines, a sprinkling of stitches in its middle, a fringe at both ends, its near edge in its own shade."""
    if along == "y": s = wool_rug(d, w, field_, edge, motif, seed, "x", fringe); o = Sheet(w, d, w // 2, d); o.on[:], o.rgb[:] = s.on.T, s.rgb.transpose(1, 0, 2); o.cast = o.glow = None; return o
    edge = field_ if edge is None else edge; s = Sheet(w, d, w // 2, d); y, x = np.mgrid[0:d, 0:w]; fr = 3 if fringe else 0; ex, ey = np.minimum(x, w - 1 - x) - fr, np.minimum(y, d - 1 - y); e = np.minimum(ex, ey); big = np.round(1.1 * (field(x + 31 * seed, y * 1.3, 15, 3 + seed) - 0.5) - 0.5 * (x / w - 0.5) - 0.5 * (y / d - 0.5)); rib = -0.5 * (y % 4 == 3)
    t = 2.6 + 0.8 * big + rib; c = pick_(field_, t); band = (e >= 1) & (e < 8); c[band] = pick_(edge, 1.9 + 0.5 * big)[band]; line = (e == 1) | (e == 7); c[line] = pick_(motif, 1.6 + 0.6 * big)[line]
    along_ = np.where(ey <= ex, x - w // 2, y - d // 2); off = np.abs(np.mod(along_ + 4, 8) - 4); k = off + np.abs(e - 4); corner = np.abs(ex - ey) < 5; c[band & (k <= 1.0) & ~corner] = pick_(motif, 2.6 + 0.6 * big)[band & (k <= 1.0) & ~corner]; c[band & (k == 0) & ~corner] = pick_(motif, 3.8 + 0 * t)[band & (k == 0) & ~corner]; mid = (ex >= 2) & (ey >= 2) & (np.abs(ex - 4) + np.abs(ey - 4) <= 2); c[mid] = pick_(motif, 2.6 + 0 * t)[mid]
    u, v = np.mod(x - w // 2 + 6 * (np.floor((y - d // 2) / 8) % 2), 12), np.mod(y - d // 2, 8); st = (e > 10) & (((u == 6) & (v == 4)) | ((u == 5) & (v == 4)) ); c[st] = pick_(field_, t + 1.5)[st]
    low = ey == 0; c[low] = pick_(field_, np.where(y > d / 2, 0.6, 2.0))[low]; s.on[:] = True
    if fringe:
        m = ex < 0; long = np.array([2 + (specks(np.full(d, 3), np.arange(d), 4 + seed) > 0.4), 2 + (specks(np.full(d, 5), np.arange(d), 7 + seed) > 0.4)]); reach = np.where(x < w / 2, long[0][y], long[1][y]); s.on[m] = ((y % 2 == 0) & (-ex <= reach))[m]; c[m] = pick_(UNDYED, 2.7 - 0.9 * (-ex - 1) + 0 * t)[m]
    s.rgb[:] = c; s.cast = s.glow = None; return s


def hide(w=84, d=56, seed=0, tones=("#5a3c30", "#77513d", "#93694c", "#ad835f", "#c49d77", "#d9b994", "#edd7b8"), pale=UNDYED):
    """The hide of a great deer laid on the boards: a dark back, brown sides, pale where the belly was, its legs to the four corners, a dapple of light spots, the fur in tufts at its edge."""
    s = Sheet(w, d, w // 2, d); yy, xx = np.mgrid[0:d, 0:w]; X, Y = xx - w / 2 + 0.5, yy - d / 2 + 0.5; k = w / 84.0
    def cap(ax, ay, bx, by, ra, rb): dx, dy = bx - ax, by - ay; u = np.clip(((X - ax) * dx + (Y - ay) * dy) / (dx * dx + dy * dy), 0, 1); return np.hypot(X - ax - dx * u, Y - ay - dy * u) - (ra + (rb - ra) * u)
    def melt(a, b, r=6.0): q = np.clip(0.5 + 0.5 * (b - a) / r, 0, 1); return b + (a - b) * q - r * q * (1 - q)
    D = cap(-17 * k, 0, 17 * k, 1 * k, 15.5 * k, 16.5 * k)
    for a in ((-20, -8, -33, -19, 7, 3.4), (-19, 9, -31, 21, 7, 3.4), (21, -8, 34, -18, 7.4, 3.6), (20, 9, 33, 20, 7.4, 3.6), (-28, 0, -37, 1, 7, 5.0), (29, 1, 38, 2, 4.4, 1.8)): D = melt(D, cap(*[v * k for v in a]))
    an = np.arctan2(Y * 1.4, X); D = D + 1.5 * (specks(np.floor((an + 4) * 15).astype(int), 0 * xx, 6 + seed) - 0.5) + 0.8 * np.sin(an * 5 + seed); s.on[:] = D < 0; depth = np.clip(-D / (14 * k), 0, 1); L = np.floor((an + 4) * 11).astype(int); fur = 1.1 * (specks(L, np.floor(depth * 6 + 2 * specks(L, 0 * L, 3)).astype(int), 5 + seed) - 0.5); light = -0.018 * X / k - 0.030 * Y / k; ridge = np.exp(-((Y - 0.5 - 1.2 * np.sin(X / 9)) / (4.4 * k)) ** 2) * (np.abs(X) < 31 * k)
    T = [hexc(v) for v in tones]; c = np.where((depth > 0.20 + 0.10 * fur)[..., None], pick_(T, 3.2 + 0.8 * fur + light * 1.6 - 1.5 * ridge), pick_(pale, 3.4 + 0.8 * fur + light * 1.4 - 1.0 * (D > -1.2)))
    for n in range(26):
        x, y = (h(n, seed, 1) - 0.5) * 56 * k, (h(n, seed, 2) - 0.5) * 28 * k
        if abs(y) < 4.5 * k: continue
        m = (np.abs(X - x) < 1.2) & (np.abs(Y - y) < 0.8) & (depth > 0.36); c[m] = pick_(T, 5.3 + 0 * fur)[m]
    s.rgb[:] = c; s.cast = s.glow = None; return s


# ------------------------------------------------------------------------------------------------------------ looking at them

def shown(put, W, H, times, path, light=None, floor=None):
    from PIL import Image
    from blushgrove_stress import DAY, ground, lay
    from teahouse import planks
    g = np.asarray(ground(W, H, floor or (lambda x, y: planks(x, y, OAK)))).astype(F).copy(); im = lay(g, np.ones((H, W, 3), F) * (DAY if light is None else light), put); Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0).save(path)


if __name__ == "__main__":
    import folk as K
    who = {w["name"]: w for w in K.FOLK}
    put = [(back_bar(), 62, 46), (bar(), 62, 74), (stool(), 20, 86), (stool(), 46, 86), (stool(), 78, 86), (stool(), 104, 86), (fireplace(0.4), 158, 62), (mole(0.2), 222, 60), (notice_board(), 276, 46), (slate(), 312, 46), (dart_board(), 340, 46),
           (long_table(64, 0), 44, 118), (bench(), 44, 132), (long_table(64, 1), 122, 118), (bench(), 122, 132), (round_table("dice"), 180, 116), (round_table("supper"), 216, 116), (round_table("cards"), 252, 116), (round_table("board"), 288, 116), (lute_stand(), 318, 116), (armchair("front"), 344, 116),
           (armchair("east", LACQUER, 1), 20, 172), (armchair("west", INDIGO, 2), 56, 172), (armchair("back", MOSSY, 0), 92, 172), (side_bed(), 144, 172), (side_bed(ROSE, True), 212, 172), (night_stand(), 256, 172), (cauldron_table(), 304, 172), (hanging(), 350, 150)]
    shown(put, 376, 182, 5, sys.argv[1])
