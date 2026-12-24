# What lies on a stall in Amberhollow (25 December 2026): each of the six who trade lays out what is theirs, so that one sees from the road who sells there today. Everything stands on the stall's table (tavern_yard.stall), seen as steeply from above as all else.
# Whoever sells stands behind it, and is seen from the shoulders up: so nothing tall stands in the middle.
#
#   python3 -W ignore tools/mockups/tavern_wares.py out.png [how large]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import ramp  # noqa: E402
from taproom import AMBER, PEWTER, SLATE, bottle  # noqa: E402
from tearoom import BRASS, CLAY, CREAM, INDIGO, IRON, LACQUER, LEAF, MUSTARD, ORANGE, PALE, PAPERLIT, ROSE, TEAL, WALNUT  # noqa: E402

TOP = 15.4                      # how high the table is
SACK = ramp("#5c4636", "#7a6048", "#99805f", "#b89f7a", "#d2bc96", "#e8d8b6", "#f8eed4")
PEPPER = ramp("#6e1f1e", "#92281f", "#b93624", "#d94d2e", "#ee6d42", "#f99567", "#ffc49c")
SAFFRON = ramp("#7c4a12", "#a36716", "#c9871c", "#e8a926", "#f8c743", "#fde07a", "#fff4c2")
RUST = ramp("#542a1c", "#743a22", "#964d2a", "#b56536", "#cf824c", "#e5a572", "#f8cfa4")
SAGE = ramp("#36452c", "#4c5f38", "#657c46", "#829a58", "#a1b673", "#c2d29a", "#e4ecc8")
PLUM = ramp("#3e2440", "#583357", "#74466f", "#91608a", "#ae80a6", "#cba6c4", "#e8d2e4")
CHEESE = ramp("#80541c", "#a87424", "#cf9830", "#ecb944", "#f9d362", "#fde692", "#fff7cc")
RIND = ramp("#6a2a24", "#8c352a", "#b04532", "#cd5c40", "#e27d58", "#f2a57e", "#fcd2b4")
CHALK = ramp("#8f8474", "#b0a48f", "#ccc1a9", "#e2d9c2", "#f1ead7", "#faf6ea", "#ffffff")
COPPER = ramp("#5a2a24", "#7e3d2e", "#a55538", "#c97247", "#e39561", "#f5bb8a", "#ffe2c2")
GOLD = ramp("#7a4a14", "#a4691a", "#cc8e24", "#ecb236", "#fbd05a", "#fee694", "#fffad8")
LILAC = ramp("#4a3a66", "#65518a", "#836cab", "#a28cc6", "#c0addc", "#dccfee", "#f6f0fc")
HIDE = ramp("#3e2620", "#5a372b", "#784b37", "#966246", "#b47e5a", "#d0a07a", "#e8c8a6")
SILVER = ramp("#4e5464", "#6b7284", "#8a92a4", "#aab2c0", "#c8ced8", "#e2e6ec", "#ffffff")


def spices(v, a):
    """Yrsa's: open sacks at the back and bowls before them, each heaped with a colour of its own."""
    for k, x in enumerate((-18.8, -8.4, 8.4, 18.8)):
        c = (PEPPER, SAFFRON, SAGE, RUST)[k]; y = -12.6
        v.add(v.turned(x, y, [(TOP, 4.2), (TOP + 2.6, 5.3), (TOP + 5.2, 4.9)]), SACK, soft=1.0, flat=True, tone=0.0); v.add(v.turned(x, y, [(TOP + 4.6, 5.5), (TOP + 6.2, 5.5)]), SACK, soft=0.6, flat=True, tone=0.9)
        v.add(v.turned(x, y, [(TOP + 5.4, 4.5), (TOP + 6.6, 4.4), (TOP + 9.0, 1.6), (TOP + 9.8, 0.4)]), c, soft=1.1, tone=0.35)
    for k, x in enumerate(np.linspace(-a + 5.0, a - 5.0, 5)):
        c = (SAFFRON, PLUM, PEPPER, RUST, SAGE)[k]; y = -4.6; b = (TEAL, CREAM, INDIGO, TEAL, CREAM)[k]
        v.add(v.turned(x, y, [(TOP, 2.2), (TOP + 1.4, 3.6), (TOP + 3.0, 4.0)]), b, soft=0.8, flat=True, tone=0.3); v.add(v.turned(x, y, [(TOP + 2.4, 3.1), (TOP + 3.4, 3.0), (TOP + 5.2, 0.5)]), c, soft=0.9, tone=0.35)
    v.add(v.turned(0.0, -14.0, [(TOP, 1.8), (TOP + 1.0, 2.8), (TOP + 3.0, 3.0)]), BRASS, soft=0.6, flat=True, tone=0.3); v.add(v.tube([(0.6, -14.0, TOP + 3.0), (2.4, -14.6, TOP + 6.0)], 0.7), BRASS, tone=1.0)


def coins(v, a):
    """Torben's: a blue cloth, a box of gold, coins in piles, a pair of scales, and what people paid with instead."""
    v.add(v.box(-a + 2.4, a - 2.4, -17.6, -2.4, TOP, TOP + 0.9), INDIGO, tone=-0.6, soft=0.3)
    z = TOP + 0.9; x = -a + 9.4
    v.add(v.box(x - 5.6, x + 5.6, -16.6, -9.4, z, z + 5.0), WALNUT, tone=0.7); v.cut(v.box(x - 4.4, x + 4.4, -15.6, -10.4, z + 3.4, z + 5.1)); v.add(v.box(x - 0.9, x + 0.9, -9.6, -8.8, z + 1.6, z + 4.0), BRASS, tone=1.0)                                           # the box, heaped
    v.add(v.ball(x, -13.0, z + 3.4, 4.3, 2.7, 3.6), GOLD, soft=0.7, tone=0.4, tex=lambda X, Y, Z, top: np.where(np.mod(np.floor(X * 0.5 + 20) + np.floor((Z + Y) * 0.7 + 20), 2) < 1, 0.8, -0.7))
    for x, y, tall, c in ((-5.6, -13.4, 6, GOLD), (1.0, -13.4, 4, SILVER), (-19.0, -5.4, 3, COPPER), (-12.4, -5.4, 5, GOLD), (-5.8, -5.4, 2, SILVER)):
        for k in range(tall): v.add(v.cyl(x, y, 2.6, z + k, z + k + 1), c, flat=True, tone=0.5 if k == tall - 1 else -0.5 + 0.9 * (k % 2))
    v.add(v.cyl(a - 10.0, -13.8, 3.0, z, z + 1.0), PEWTER, flat=True, tone=0.0)
    for k, (xx, c) in enumerate(((2.0, LACQUER), (9.0, TEAL), (16.0, AMBER))): v.add(np.abs(v.X - xx) / 2.7 + np.abs(v.Y + 5.2) / 2.1 + np.abs(v.Z - z - 2.2) / 2.9 < 1, c, tone=0.9, tex=lambda X, Y, Z, top, xx=xx: np.where(X < xx, 1.1, -0.5))


def cheeses(v, a):
    """Osvald's: a great wheel with a piece gone, that piece on its board, a red one on another, one white as chalk, small ones, a knife."""
    def holes(seed): return lambda X, Y, Z, top: np.where(np.mod(np.sin(X * 1.9 + seed) + np.cos(Z * 2.3 + Y * 1.7 + seed), 2) < 0.22, -1.8, 0)
    x, y = -a + 10.0, -11.0; wedge = (v.X - x > 0.6) & (v.Y - y > 0.2 + 0.0 * v.X)
    v.add(v.turned(x, y, [(TOP, 7.8), (TOP + 1.2, 8.3), (TOP + 6.0, 8.3), (TOP + 7.2, 7.8)]) & ~wedge, CHEESE, soft=0.7, flat=True, tone=0.1)
    inside = v.turned(x, y, [(TOP, 7.2), (TOP + 6.4, 7.2)]) & ~wedge & (((v.X - x > -0.6) & (v.Y - y > 0)) | ((v.Y - y > -1.0) & (v.X - x > 0))); v.add(inside, CHEESE, tone=1.4, tex=holes(1))
    v.add(v.box(x + 2.0, x + 10.4, -6.6, -1.8, TOP, TOP + 1.2), WALNUT, tone=0.6)                                                         # the piece that is gone, on its board
    q = (v.X - x - 2.8 > 0) & (v.X - x < 9.4) & (np.abs(v.Y + 4.2) < 0.4 + (9.4 - (v.X - x)) * 0.34) & (v.Z > TOP + 1.2) & (v.Z < TOP + 5.2); v.add(q, CHEESE, tone=1.2, tex=holes(4)); v.add(q & (v.X - x < 3.8), CHEESE, tone=-0.4)
    for xx, yy, r, tall, c in ((5.0, -11.6, 5.8, 5.0, RIND), (17.2, -12.0, 5.8, 4.6, CHALK)): v.add(v.turned(xx, yy, [(TOP, r - 0.5), (TOP + 1.0, r), (TOP + tall - 1.0, r), (TOP + tall, r - 0.4)]), c, soft=0.7, flat=True, tone=0.1)
    v.add(v.cyl(5.0, -11.6, 2.6, TOP + 4.8, TOP + 5.5), CREAM, flat=True, tone=0.5)
    for k in range(3): v.add(v.turned(9.6 + 5.2 * k, -4.8, [(TOP, 2.0), (TOP + 0.6, 2.4), (TOP + 2.6, 2.4)]), (CHEESE, CHALK, RIND)[k], soft=0.5, flat=True, tone=0.4)
    v.add(v.box(2.4, 3.8, -8.4, -2.4, TOP, TOP + 0.8), SILVER, tone=0.8); v.add(v.box(2.2, 4.0, -4.4, -1.9, TOP, TOP + 1.2), WALNUT, tone=0.9)


def tinkerings(v, a):
    """Kaj's: a copper kettle, a clock that is also something else, a lantern, wheels with teeth, a pan."""
    x, y = -a + 6.8, -12.4; v.add(v.turned(x, y, [(TOP, 4.2), (TOP + 2.2, 5.8), (TOP + 5.0, 5.6), (TOP + 7.4, 3.4)]), COPPER, soft=1.2, flat=False, tone=0.2, tex=lambda X, Y, Z, top: np.where(np.hypot(X - x + 2.4, Z - TOP - 4.6) < 1.2, 1.8, 0)); v.add(v.cyl(x, y, 2.6, TOP + 7.0, TOP + 8.2), COPPER, flat=True, tone=0.8); v.add(v.ball(x, y, TOP + 9.0, 1.1), BRASS, soft=0.5, tone=0.8)
    v.add(v.tube([(x + 4.6, y + 1, TOP + 3.4, 1.4), (x + 7.4, y + 1, TOP + 6.4, 0.9)], 1.2), COPPER, soft=0.5, tone=0.4); v.add(v.tube([(x - 4.4, y, TOP + 6.0), (x - 3.4, y, TOP + 11.2), (x + 3.4, y, TOP + 11.2), (x + 4.4, y, TOP + 6.0)], 0.7), IRON, tone=1.0)
    x = 11.0; v.add(v.box(x - 5.0, x + 5.0, -16.4, -10.6, TOP, TOP + 2.0), WALNUT, tone=0.5); v.add(v.box(x - 4.2, x + 4.2, -15.8, -11.0, TOP + 2.0, TOP + 10.4, 1.6), WALNUT, tone=0.9)                                                 # the clock
    face = (np.hypot(v.X - x, v.Z - TOP - 6.4) < 3.3) & (v.Y > -11.4) & (v.Y < -10.2); v.add(face, CHALK, tone=0.7); v.add(face & (np.hypot(v.X - x, v.Z - TOP - 6.4) > 2.6), BRASS, tone=0.9); v.add(face & (np.abs(v.X - x) < 0.6) & (v.Z > TOP + 6.0) & (v.Z < TOP + 8.6), IRON, tone=0.0); v.add(face & (np.abs(v.Z - TOP - 6.2) < 0.5) & (v.X > x) & (v.X < x + 2.0), IRON, tone=0.0)
    for s in (-1, 1): v.add(v.ball(x + 2.6 * s, -13.4, TOP + 11.6, 1.7, 1.5, 1.5), BRASS, soft=0.7, tone=0.7)
    x, y = a - 4.8, -12.8; v.add(v.box(x - 3.4, x + 3.4, y - 2.8, y + 2.8, TOP, TOP + 1.6), IRON, tone=0.8); v.add(v.box(x - 2.6, x + 2.6, y - 2.2, y + 2.2, TOP + 1.6, TOP + 8.4), PAPERLIT, shine=1, tex=lambda X, Y, Z, top: 1.6 - 0.4 * np.hypot(X - x, (Z - TOP - 5) * 0.8)); v.add(v.box(x - 3.4, x + 3.4, y - 2.8, y + 2.8, TOP + 8.4, TOP + 9.8), IRON, tone=1.1); v.add(v.box(x - 1.8, x + 1.8, y - 1.6, y + 1.6, TOP + 9.8, TOP + 11.0), IRON, tone=1.2)
    for x, r in ((-a + 7.5, 3.4), (-a + 18.5, 2.6)): v.add(v.box(x - r, x + r, -5.4, -3.6, TOP, TOP + 2 * r), WALNUT, tone=-0.6)                                                              # what the wheels lean on, and what throws their shadow
    x, y = a - 10.4, -5.0; v.add(v.turned(x, y, [(TOP, 3.8), (TOP + 2.2, 4.7)]) & ~v.turned(x, y, [(TOP + 1.0, 2.9), (TOP + 2.4, 3.8)]), IRON, soft=0.4, flat=True, tone=0.7); v.add(v.tube([(x + 4.4, y, TOP + 1.6), (x + 9.0, y, TOP + 1.8)], 0.9), WALNUT, tone=1.0)


def flowers(v, a):
    """Pernille's: cut ones in pails to either side, a pail to a colour, a bunch that is tied already, and small pots before them."""
    for k, (x, y) in enumerate(((-18.6, -13.4), (-10.6, -10.8), (10.6, -10.8), (18.6, -13.4))):
        c = (ROSE, CHALK, MUSTARD, LILAC)[k]; v.add(v.turned(x, y, [(TOP, 2.7), (TOP + 4.6, 3.6)]), (PEWTER, CLAY, CLAY, PEWTER)[k], soft=0.7, flat=True, tone=0.3); v.add(v.ball(x, y, TOP + 6.6, 4.7, 3.6, 3.2), LEAF, soft=0.9, tone=-0.3)
        for i in range(9): q, r = i * 2.39996, 4.0 * ((i + 0.35) / 9) ** 0.5; xx, yy = x + r * np.cos(q), y + 0.72 * r * np.sin(q); v.add(v.ball(xx, yy, TOP + 9.6 - 0.09 * r * r, 1.4, 1.3, 1.3), c, soft=0.5, tone=0.5 + 0.5 * (i % 3 == 0))
    v.add(v.tube([(3.4, -14.6, TOP + 1.2), (-0.8, -13.8, TOP + 1.4)], 1.1), LEAF, tone=0.2); v.add(v.box(0.2, 1.4, -15.6, -12.6, TOP, TOP + 2.8), CREAM, tone=0.8)
    for i, (dx, dy) in enumerate(((0, 0), (-1.8, -1.2), (-1.8, 1.4), (-3.4, 0.1))): v.add(v.ball(-1.8 + dx, -13.9 + dy, TOP + 2.0, 1.4, 1.3, 1.4), (LACQUER, ROSE, ORANGE, LACQUER)[i], soft=0.5, tone=0.7)
    for k, x in enumerate(np.linspace(-a + 5.0, a - 5.0, 5)):
        c, f, y = (CLAY, TEAL, CREAM, CLAY, TEAL)[k], (ORANGE, ROSE, INDIGO, MUSTARD, LACQUER)[k], -4.4; v.add(v.turned(x, y, [(TOP, 2.0), (TOP + 3.0, 2.7)]), c, soft=0.7, flat=True, tone=0.2)
        for i, q in enumerate(np.linspace(0, 5, 5)): v.add(v.ball(x + 1.7 * np.cos(q), y + 1.1 * np.sin(q), TOP + 4.4 + 0.6 * (i % 2), 1.6, 1.4, 1.4), LEAF, soft=0.6, tone=0.4)
        v.add(v.ball(x, y, TOP + 6.2, 1.9, 1.6, 1.6), f, soft=0.6, tone=0.9)


def oddments(v, a):
    """Mikkel's: one of everything, and an old boot."""
    x, y = -a + 6.4, -13.0; v.add(v.ball(x, y, TOP + 5.2, 4.4, 3.7, 4.4), TEAL, soft=1.0, tone=0.8, tex=lambda X, Y, Z, top: np.where(np.hypot(X - x + 1.6, Z - TOP - 7.0) < 1.4, 2.4, 0)); v.add(v.cyl(x, y, 3.0, TOP, TOP + 1.6), BRASS, flat=True, tone=0.4)
    x = -10.5; v.add(v.ball(x, -13.6, TOP + 3.4, 3.7, 3.1, 3.3), CHALK, soft=0.9, tone=0.1)
    x = 10.0; v.add(v.box(x - 4.0, x + 4.0, -17.0, -10.6, TOP, TOP + 5.4), WALNUT, tone=0.7); v.add(v.box(x - 4.4, x + 4.4, -17.4, -10.2, TOP + 5.4, TOP + 7.0), WALNUT, tone=0.5); v.add(v.box(x - 3.2, x + 3.2, -15.8, -11.8, TOP + 7.0, TOP + 7.6), LACQUER, tone=0.4); v.add(v.ball(x, -10.2, TOP + 3.4, 1.2, 0.8, 1.2), BRASS, soft=0.5, tone=0.9)
    v.add(v.tube([(x - 4.2, -13.6, TOP + 3.0), (x - 6.4, -13.6, TOP + 3.0), (x - 6.4, -13.6, TOP + 5.2)], 0.7), BRASS, tone=0.8)
    bottle(v, a - 5.0, -13.8, TOP, ROSE, 9, 2.8)
    v.add(v.box(-a + 3.4, -a + 9.4, -6.0, -3.4, TOP, TOP + 5.0), HIDE, tone=-0.6); v.add(v.ball(-7.5, -5.0, TOP + 3.0, 3.3, 2.8, 3.0), LILAC, soft=0.9, tone=0.2)
    x = 5.6; v.add(v.turned(x, -5.0, [(TOP, 3.2), (TOP + 1.2, 2.8), (TOP + 4.0, 2.0), (TOP + 5.4, 0.9)]), BRASS, soft=0.8, tone=0.4); v.add(v.tube([(x, -5.0, TOP + 5.2), (x, -5.0, TOP + 8.0)], 0.9), WALNUT, tone=0.8)
    x = a - 7.4; v.add(v.tube([(x - 3.4, -5.0, TOP + 1.8, 1.7), (x + 0.4, -4.6, TOP + 1.8, 1.7), (x + 3.4, -5.4, TOP + 1.6, 0.8)], 1.4), PEPPER, soft=0.7, tone=0.6); v.add(v.tube([(x - 4.6, -5.4, TOP + 2.2), (x - 6.0, -6.4, TOP + 2.8)], 0.7), LEAF, tone=0.6)


# what is drawn by hand over them, a letter to a pixel: where its middle is, how far south it stands, and its rows, the last of them on the table
def by_hand(x, y, rows, colours): return x, y, rows, colours


BRASSY = dict(l="#fff0b4", m="#f4c04a", d="#b87a26", k="#5a3426")
STEELY = dict(l="#ffffff", m="#c4cad6", d="#8088a0", k="#4e3a3c")
SCALES = ["........l........", ".......lml.......", "..mllllmmmmmmmd..", "..m.....m.....d..", ".m.m....m....d.d.", ".m.m....m....d.d.", "m...m...m...d...d", "lllmmmm.m.lmmmmmd", ".mmmdd..m..mmddd.", "........m........", "........m........", "........m........", "......lmmd.......", ".....lmmmdd......"]
WHEEL = ["...llm...", ".l.lmm.m.", ".llmmmmm.", "llmkkkmmd", "lmmkkkmmd", "mmmkkkmdd", ".mmmmmdd.", ".m.mdd.d.", "...ddd..."]
COG = [".l.l.m.", "lllmmmm", ".lmkmm.", "llkkkmm", ".mmkmd.", "mmmmddd", ".m.d.d."]
BOOT = ["llllll....", "hhhhhd....", ".hmmmd....", ".hmmmd....", ".hmmmd....", ".hmmmmd...", ".hmmmmmmd.", ".hmmmmmmmd", ".kkkkkkkkk"]
SKULL = ["..www....", ".wwwwwg..", "wwwwwwwg.", "wwwwwwwg.", "wkkwkkwg.", "wkkwkkwg.", ".wwkwwg..", "..wwwg...", "..wgwg..."]
WOOL = ["..lllm......", ".lmlllmm....", "lmllmmlmd...", "llllmlmmd...", "lmmmllmmd...", "mlllmmmdd..l", ".mmmmddd..m.", "..mddd.mmm.."]
HAND = dict(torben=[by_hand(15.5, -13.6, SCALES, STEELY)],
            kaj=[by_hand(-17.5, -4.4, WHEEL, BRASSY), by_hand(-6.5, -4.4, COG, STEELY)],
            mikkel=[by_hand(-10.5, -11.4, SKULL, dict(w="#fbf4e2", g="#c4b49e", k="#4a3a40")), by_hand(-18.5, -3.4, BOOT, dict(l="#e8b888", h="#b9805a", m="#8f5a40", d="#6a3f30", k="#46302c")), by_hand(-6.0, -3.2, WOOL, dict(l="#e4d4f6", m="#a78fcc", d="#6d5896"))])

# whose they are, in the order of the people's own list (Folks.cs): by this the game finds them
WARES = dict(pernille=flowers, mikkel=oddments, yrsa=spices, torben=coins, osvald=cheeses, kaj=tinkerings)

if __name__ == "__main__":
    from PIL import Image

    import tavern_yard as Y
    Z = int(sys.argv[2]) if len(sys.argv) > 2 else 5; W, H = 74, 84; names = list(WARES); im = np.full((2 * H, 3 * W, 3), (104, 118, 62), np.uint8)
    for n, who in enumerate(names):
        s = Y.stall(who, n % 2); ys, xs = np.where(s.on); rgb, on = s.rgb[ys.min():ys.max() + 1, xs.min():xs.max() + 1], s.on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]; hh, ww = on.shape; y0, x0 = (n // 3) * H + H - hh - 2, (n % 3) * W + (W - ww) // 2; im[y0:y0 + hh, x0:x0 + ww][on] = np.clip(rgb[on] * (255 if rgb.max() <= 1.5 else 1), 0, 255)
    Image.fromarray(im).resize((im.shape[1] * Z, im.shape[0] * Z), 0).save(sys.argv[1])
