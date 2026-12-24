# Who they are, the forty-two of the Sleepy Mole, each a few lines in the wardrobe of everybody.py (24 December 2026). In the order of the game's own table (Game.Sim's Folk).
#
#   python3 -W ignore tools/mockups/cast.py out.png [all | sides | poses]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from everybody import *  # noqa: E402,F401,F403
import everybody as E  # noqa: E402

FOLK = []


def one(name, skin, shape, cloth, looks, **k): w = dict(name=name, skin=SKIN[skin], shape=shape, cloth=cloth, looks=looks, **k); FOLK.append(w); return w


def bicorne(m):
    """The captain's hat: broad from the front, its brim turned up before and behind, gold along the edge."""
    if m.flank:
        near = m.near * 3.0; dome(OAK, 5.8, 2.8, 4.0, tone=-0.2)(m); m.head(lambda p: m.look.limbs(p, [(near, -7.0, 5.4, 1.0), (near, -3.0, 6.6, 2.0), (near, 2.0, 6.8, 2.0), (near, 7.6, 5.6, 1.0)]), OAK, 0.5); m.head(lambda p: m.look.limbs(p, [(near, -6.8, 6.4, 0.8), (near, -2.8, 8.6, 0.8), (near, 2.2, 8.8, 0.8), (near, 7.4, 6.6, 0.8)]), GOLD, 0.6); return
    b = -1 if m.way == "back" else 1; dome(OAK, 5.8, 5.4, 3.6, tone=-0.2)(m); m.head(lambda p: m.look.limbs(p, [(-9.6, b * 1.4, 4.8, 1.0), (-4.8, b * 3.2, 6.8, 2.1), (0, b * 3.8, 7.8, 2.4), (4.8, b * 3.2, 6.8, 2.1), (9.6, b * 1.4, 4.8, 1.0)]), OAK, 0.5); m.head(lambda p: m.look.limbs(p, [(-9.4, b * 1.4, 5.8, 0.8), (-4.8, b * 2.6, 8.8, 0.9), (0, b * 3.0, 10.4, 0.9), (4.8, b * 2.6, 8.8, 0.9), (9.4, b * 1.4, 5.8, 0.8)]), GOLD, 0.6)


line = lambda a=1.4, b=0.0, c=0.0: (lambda r: a + b * r + c * r * r)            # a hairline: how high in the middle, how far it slopes, how it curves

# ---- the house
one("Holger", "rosy", ROUND, MOSS, [hair(GINGER, line(4.6, 0, 0.05), 0.5, 5.0), ears, beard(GINGER, -9.4, 6.8, 2.0), nose(2.0)], wide=1.16, tall=1.06, up=14.0, sleeve=CREAM, arm=dict(w=1.16), wear=(apron(LEATHER, 5.0, 8.6),), hair=GINGER, pose="rest", face=dict(brows=((-2, -1), (-1, -1), (0, -1))))
one("Berit", "rosy", GOWN, BLUE, [hair(GINGER, line(1.6, 0, 0.06), 0.7, 4.8, -2.6), cap(RED, 3.0, 1.7, 5.2, 0.4, 0.2, lambda r, u, z, n: np.where((np.mod(r + 60.6 + 2.0 * (np.floor((z - 0.8 * u + 60) / 2.4) % 2), 4) < 1.25) & (np.mod(z - 0.8 * u + 60, 2.4) < 1.2), 2.4, 0)), knot(RED), nose(1.6)], wide=1.12, wear=(apron(CREAM, 4.6, 7.4), bib(CREAM, 3.0)), hair=GINGER, pose="rest")
one("Liv", "fair", GOWN, RUST, [hair(BLOND, line(1.2, 0.28), 0.9, 4.6, -4.0), plait(BLOND, 1), nose(1.2)], wide=0.90, tall=0.98, sleeve=CREAM, arm=dict(w=0.92), wear=(apron(CREAM, 3.6, 7.2), scarf(CREAM, 1.2, 4.0)), hair=BLOND, face=dict(mouth=1))
one("Ebbe", "brown", COAT, MUSTARD, [hair(BLACK, line(1.8), 0.8, 4.4, -4.2), cap(TEAL, 3.0, 2.0, 5.6, 1.4, 0.1), feather(RED, 1), nose(1.5), stache(BLACK, 3.8, 0.4, 0.9, -1.2)], wide=0.92, sleeve=TEAL, legs=PLUM, wear=(scarf(RED, 1.6, 3.9, -1), sash(RED, 3.6, 5.0)), hair=BLACK)
one("Nils", "fair", COAT, BLUE, [hair(BLOND, line(1.4, -0.2), 0.8, 4.6, -3.0), brim(STRAW, 10.0, 2.8), dome(STRAW, 5.6, 3.2, 4.2), band(RED, 6.0, 3.9), nose(1.3)], wide=0.88, tall=0.94, up=13.0, sleeve=CREAM, arm=dict(w=0.92), legs=BLUE, wear=(opened(CREAM, 1.6, 7.0),), hair=BLOND)

# ---- who live near and come of an evening
one("Knud", "rosy", COAT, OAK, [tufts(WHITE, 2.0), hair(WHITE, line(2.4), 0.6, 4.8, -3.0), cap(SLATE, 2.8, 2.0, 5.8, 1.8), visor(SLATE), beard(WHITE, -7.4, 6.2, 1.8), nose(2.0)], hunch=2.2, up=12.6, legs=SLATE, wear=(scarf(RED, 1.7, 4.0), opened(MOSS, 1.8)), hair=WHITE)
one("Gudrun", "pale", BELL, SLATE, [hair(WHITE, line(1.8, 0, 0.05), 0.9, 4.8, -3.4), bun(WHITE, 3.0), nose(1.5)], hunch=2.2, up=12.4, wear=(shawl(PLUM, 3.6, 1.0), scarf(PLUM, 1.3, 4.2)), sleeve=PLUM, hair=WHITE, pose="fold", face=dict(glasses=hexc("#c79a4c")))
one("Frode", "rosy", ROUND, TEAL, [tufts(WHITE, 1.9), stache(WHITE, 5.2, -1.8, 1.7), nose(2.1)], hunch=2.4, up=12.4, legs=OAK, wear=(opened(CREAM, 2.4, 1.0),), hair=WHITE, face=dict(mouth=0))
one("Agnete", "warm", GOWN, MOSS, [curls(GREY, 2.4, 30, 2.7, -4.0, 1.4), nose(1.5), bead(RED, (4.6, 2.4, 6.4, 2.0)), bead(CREAM, (4.0, 3.8, 7.0, 0.7), (5.8, 3.4, 6.2, 0.6))], hunch=1.8, up=12.6, wear=(scarf(MUSTARD, 1.5, 4.0), apron(LEATHER, 3.4, 6.8)), hair=GREY, pose="fold", face=dict(glasses=hexc("#4a3a3c")))
one("Villads", "pale", BELL, PLUM, [beard(STEELHAIR, -10.0, 6.0, 1.2), tufts(STEELHAIR, 1.9), brim(PLUM, 9.4, 2.2, 0.5, 0.9), cone(PLUM, 11.5, (4.4, -4.0), 5.8), band(GOLD, 6.2, 3.4), nose(1.9)], hunch=1.8, up=12.8, wear=(hem(GOLD, 1.4), sash(GOLD, 4.4, 5.8)), hair=STEELHAIR, pose="fold")

# ---- who can be hired
one("Signe", "tan", COAT, NAVY, [hair(BLACK, line(1.6, 0.25), 1.0, 4.6, -4.6), nose(1.4)], wide=0.98, tall=1.02, legs=IRON, sleeve=RED, wear=(plate(STEEL), cloak(RED, 1.1, 4.4), pads(STEEL, 2.9)), hair=BLACK, face=dict(brows=((-1, -1), (0, 0), (1, 0)), stern=1))
one("Rune", "warm", COAT, LEATHER, [hair(BLACK, line(1.6, -0.2), 0.7, 4.4, -4.0), hood(MOSS, 1.9, 5.0, 2.2, -6.0), nose(1.4)], wide=0.92, legs=OAK, sleeve=MOSS, wear=(cloak(MOSS, 1.1, 2.4), sash(OAK, 4.2, 5.4)), hair=BLACK)
one("Dagny", "rosy", COAT, MUSTARD, [hair(AUBURN, line(1.4), 0.9, 4.6, -3.6), plait(AUBURN, 1), plait(AUBURN, -1), cap(LEATHER, 3.0, 1.9, 5.6, 1.2), lambda m: m.head(lambda p: m.look.limbs(p, [(0, 2.0, 5.6, 1.5), (0, 1.8, 8.6, 1.4)]), CREAM, 0.6), bead(GOLD, (0, 1.6, 10.6, 1.0), (0, 1.4, 12.0, 0.6)), nose(1.5)], wide=0.98, tall=0.92, up=12.8, legs=OAK, wear=(sash(LEATHER, 3.8, 5.4),), hair=AUBURN)
one("Freja", "dark", BELL, TEAL, [cap(CREAM, 1.8, 1.7, 4.8, -4.6), fall(CREAM, -6.8, 5.6, 1.8), fillet(GOLD, 2.0, 2.0, 0.8), nose(1.4)], wide=0.94, tall=1.02, wear=(sash(CREAM, 4.4, 6.0), hem(CREAM, 1.4)), hair=BLACK, pose="fold", face=dict(brow=hexc("#3a2226")))
one("Ulf", "rosy", ROUND, SLATE, [ears, beard(AUBURN, -8.8, 7.0, 2.4), nose(2.2), chick], wide=1.34, tall=1.22, up=14.2, big=1.10, legs=OAK, arm=dict(w=1.36, rolled=True), wear=(sash(LEATHER, 3.4, 5.2), dots(GOLD, ((0, 9.6, 4.4, 1.5),))), hair=AUBURN, face=dict(brows=((-2, -1), (-1, -1), (0, -1))))

# ---- who trade for a living
one("Pernille", "brown", GOWN, ROSE, [hair(BROWN, line(1.4), 1.1, 4.4, -5.0), brim(STRAW, 10.2, 2.6), dome(STRAW, 5.6, 3.0, 3.8), band(LEAF, 6.0, 3.9), bead(ROSE, (-4.4, 3.0, 6.4, 1.6), (4.2, 3.2, 6.6, 1.5)), bead(CREAM, (-0.6, 4.6, 7.0, 1.5)), nose(1.4)], wide=0.96, sleeve=CREAM, wear=(apron(LEAF, 3.8, 7.4), hem(CREAM, 1.2)), hair=BROWN, pose="fold")
one("Mikkel", "fair", COAT, RUST, [hair(AUBURN, line(1.2, -0.25), 0.9, 4.6, -3.4), cap(MUSTARD, 3.0, 2.2, 5.6, 0.6, 0.2, ribs), prop("pompom", 0, -1.4, 5.4), nose(1.5)], legs=OAK, wear=(scarf(BLUE, 1.8, 4.0, 1), sash(LEATHER, 3.6, 5.0), dots(GOLD, ((6.0, 5.4, 3.4, 1.7),))), hair=AUBURN)
one("Yrsa", "tan", GOWN, ROSE, [hair(BLACK, line(1.6), 0.8, 4.4, -3.4), cap(PLUM, 2.6, 1.8, 5.0, -3.6), fall(PLUM, -6.0, 5.8, 1.6), nose(1.4)], wear=(hem(GOLD, 1.4), lambda m: m.body(lambda p: m.trunk(p, 0.4, 1.8, 4.0), BLUE, 0.1), sash(TEAL, 4.8, 6.6), scarf(GOLD, 1.2, 4.0)), hair=BLACK, pose="fold")
one("Bo", "fair", COAT, SLATE, [curls(BROWN, 1.9, 34, 2.4, -2.6, 0.2), nose(1.6)], wide=0.90, legs=OAK, wear=(opened(MUSTARD, 1.8), lambda m: [m.body(lambda p, s=s: limb(p, (s * 1.6 - 2.0, -6.6, 4.0 + m.z, 1.6), (s * 2.6 - 1.0, -6.0, 13.0 + m.z, 1.6)), CREAM, 0.2 + 0.2 * s) for s in (-1, 1)]), hair=BROWN, face=dict(glasses=hexc("#4a3a3c")))
one("Torben", "warm", ROUND, PLUM, [hair(BLACK, line(2.8, 0.2), 0.9, 4.8, -3.2), beard(BLACK, -6.4, 5.8, 2.0), nose(1.8)], wide=1.04, legs=IRON, wear=(opened(GOLD, 1.9, 1.0), scarf(PLUM, 1.8, 4.2)), hair=BLACK, pose="fold", face=dict(glasses=None))
one("Odd", "pale", COAT, TEAL, [hair(STEELHAIR, line(1.8), 0.8, 4.6, -3.6), brim(BLUE, 8.8, 2.2, 0.5), tall(BLUE, 4.7, 2.8, 6.6), band(RED, 5.6, 4.0), stache(STEELHAIR, 5.0, 0.8, 1.0), goatee(STEELHAIR, -7.0), nose(1.7)], legs=PLUM, wear=(opened(RED, 2.4), sash(GOLD, 3.8, 4.8)), hair=STEELHAIR, face=dict(patch=1))

# ---- who travel
one("Jonas", "dark", BELL, MUSTARD, [ears, nose(1.8)], hunch=1.6, wear=(sash(RED, 4.4, 5.8), scarf(RUST, 1.5, 4.2)), hair=BLACK, pose="fold", face=dict(brow=hexc("#2e1a1e")))
one("Ida", "fair", GOWN, ROSE, [hair(BROWN, line(1.6, 0.0, 0.05), 1.0, 4.4, -5.0), fall(BROWN, -7.6, 5.8, 2.0), wreath((CREAM, ROSE, CREAM, LEAF), 12, 2.0, 6.6, 1.3), nose(1.1)], wide=0.86, tall=0.96, wear=(sash(CREAM, 5.4, 6.8), hem(CREAM, 1.2)), hair=BROWN, pose="fold")
one("Emil", "fair", COAT, CREAM, [hair(BLOND, line(1.4, 0.42), 1.1, 4.8, -2.8), nose(1.5)], wide=0.92, legs=OAK, wear=(opened(BLUE, 3.4, 1.2),), hair=BLOND)
one("Lone", "pale", COAT, CREAM, [hair(BLACK, line(1.4), 1.0, 4.4, -5.0), cap(RED, 3.4, 2.2, 6.0, 2.4), bead(RED, (2.6, -1.0, 7.0, 1.0)), nose(1.2)], wide=0.94, legs=SLATE, wear=(scarf(TEAL, 1.8, 4.0, -1), dots(BLUE, ((2.4, 6.6, 4.2, 1.0),)), dots(GOLD, ((-1.4, 6.9, 5.8, 0.9),)), dots(ROSE, ((3.6, 6.0, 6.6, 0.9),))), hair=BLACK)
one("Stranger", "pale", BELL, NIGHT, [lambda m: m.head(lambda p: m.look.skull(p, 0.9), R("0e0e1c 14142a 1a1a34 20203e 262648 2c2c50 32325a"), -1.2), hood(NAVY, 2.2, 5.0, 2.6, -6.4, 0.8)], hunch=1.6, up=13.2, wear=(cloak(NAVY, 1.1, 1.6), scarf(RED, 1.9, 4.4, 1)), hair=BLACK, pose="fold", glows=True)
one("Asta", "tan", GOWN, RED, [hair(BLACK, line(1.6), 1.0, 4.2, -5.0), fall(BLACK, -7.0, 5.8, 1.9), cap(PLUM, 3.0, 1.8, 5.2, 0.6), fillet(GOLD, 1.2, 1.9, 0.7), nose(1.5)], wear=(shawl(GOLD, 7.0, 0.8, 1.4), sash(PLUM, 5.0, 6.6), hem(GOLD, 1.2)), hair=BLACK, pose="fold")
one("Birger", "rosy", ROUND, MUSTARD, [hair(STEELHAIR, line(2.4), 0.7, 4.8, -3.0), beard(STEELHAIR, -8.0, 6.4, 2.0), brim(MUSTARD, 9.6, 2.0, 0.54, 1.0, -1.0), dome(MUSTARD, 6.0, 2.6, 4.2), nose(2.1)], wide=1.10, boots=OAK, legs=OAK, hair=STEELHAIR)
one("Tilde", "rosy", GOWN, LEAF, [hair(GINGER, line(1.2, 0.0, 0.04), 0.9, 4.6, -3.0), pigtails(GINGER), nose(1.0)], wide=0.70, tall=0.62, up=13.6, big=0.92, sleeve=CREAM, arm=dict(w=0.72), wear=(apron(CREAM, 2.6, 6.8),), hair=GINGER)
one("Kaj", "fair", COAT, CREAM, [hair(BROWN, line(1.4), 0.8, 4.6, -3.0), cap(LEATHER, 2.8, 1.8, 5.4, -0.8), bead(GOLD, (-2.6, 3.6, 5.8, 1.9), (2.6, 3.6, 5.8, 1.9), hid=True), bead(BLUE, (-2.6, 4.6, 6.6, 1.3), (2.6, 4.6, 6.6, 1.3), hid=True), stache(BROWN, 4.0, -0.8, 1.3), nose(1.7)], legs=OAK, wear=(apron(LEATHER, 4.6, 8.8), pack(IRON, RED)), hair=BROWN)
one("Rosa", "dark", GOWN, RED, [curls(BLACK, 2.6, 32, 2.8, -4.2, 1.8), bead(ROSE, (5.4, 2.8, 5.4, 2.0), far=True), bead(GOLD, (5.6, 4.6, 5.8, 0.8), far=True), nose(1.3)], wide=0.92, wear=(hem(GOLD, 1.5), sash(GOLD, 5.6, 6.6)), hair=BLACK, sleeve=SKIN["dark"], face=dict(brow=hexc("#2a181c")))
one("Balder", "rosy", COAT, BLUE, [hair(WHITE, line(2.4), 0.7, 4.8, -3.0), cap(STEEL, 2.6, 1.6, 5.4, -1.0), fillet(GOLD, 1.8, 1.9, 0.6), crest(RED), beard(WHITE, -8.0, 6.2, 1.8), nose(2.0)], hunch=2.0, up=13.0, wide=1.04, legs=IRON, sleeve=STEEL, wear=(plate(STEEL), pads(STEEL, 3.0), sash(GOLD, 3.4, 4.8)), hair=WHITE)
one("Edda", "fair", BELL, NAVY, [hair(BLOND, line(1.6, 0, 0.05), 1.0, 4.4, -4.8), feather(CREAM, 1, (5.4, 0, 3.4), (8.0, -2.4, 9.4)), nose(1.3)], wide=0.92, wear=(shawl(CREAM, 7.2, 0.8, 1.6), sash(LEATHER, 4.2, 5.4)), hair=BLOND, pose="fold", face=dict(glasses=hexc("#4a3444")))
one("Osvald", "rosy", ROUND, CREAM, [hair(BROWN, line(3.4, 0, -0.05), 0.8, 4.8, -2.8), nose(2.2)], wide=1.22, tall=1.02, legs=OAK, wear=(apron(RED, 4.6, 8.4), lambda m: m.body(lambda p: egg(p, (-8.6, 4.2, 3.8 + m.z), (3.0, 4.2, 3.9)), GOLD, 0.3)), hair=BROWN, face=dict(), arm=dict(w=1.14))
one("Mo", "dark", BELL, R("5c4a3c 7e6a50 a08c68 bfab82 d8c69e ecdfbc faf3da"), [brim(STRAW, 10.6, 2.6), dome(STRAW, 5.4, 3.0, 3.8), lambda m: m.flank or m.head(lambda p: np.maximum(m.look.limbs(p, [(0, -1.2, -2.4, 6.7), (0, -1.6, -5.0, 6.4)]), np.minimum(4.8 - np.abs(m.look.at(p)[0]), m.look.at(p)[1] + 0.5) if not m.flank else m.look.at(p)[1] + 0.4), WOOL, 0.4), nose(1.5)], wear=(sash(GOLD, 4.4, 5.8),), hair=BLACK, pose="fold", face=dict(brow=hexc("#2a181c")))
one("Viggo", "fair", COAT, BLUE, [hair(BLOND, line(1.4), 0.7, 4.8, -2.4), cap(BLUE, 3.4, 2.1, 5.8, 1.8), lambda m: m.way == "back" or fillet(RED, 1.7, 2.1, 0.7)(m), visor(NAVY), nose(1.5)], wide=0.94, legs=NAVY, wear=(sash(LEATHER, 3.8, 5.2), dots(GOLD, ((0, 6.6, 7.6, 0.9),)), lambda m: m.body(lambda p: egg(p, (-6.4 * m.wide, 3.6, 3.6 + m.z), (3.0, 2.8, 2.8)), LEATHER, 0.5)), hair=BLOND)
one("Alma", "pale", GOWN, PLUM, [hair(BLACK, line(1.8, 0.0, 0.06), 1.0, 4.4, -3.6), bun(BLACK, 3.2, (0, -1.2, 6.2)), prop("star", 4.2, 3.0, 5.0), nose(1.3)], wide=0.94, sleeve=NIGHT, wear=(cloak(NIGHT, 1.2, 2.8), dots(GOLD, ((-6.0, 5.2, 4.2, 0.8), (6.2, 4.6, 6.0, 0.8), (-5.0, 5.2, 8.0, 0.7))), scarf(GOLD, 1.0, 4.4)), hair=BLACK, pose="fold")
one("Theo", "warm", COAT, CREAM, [hair(BLACK, line(2.6, 0.12), 0.7, 5.0, -2.2), stache(BLACK, 4.6, 0.9, 0.8, -1.2), nose(1.6)], wide=0.90, tall=1.02, legs=PLUM, wear=(opened(RED, 1.7, 5.0), scarf(RED, 1.4, 3.8)), hair=BLACK, pose="fold")
one("Hjalmar", "rosy", ROUND, MOSS, [hair(GINGER, line(2.4), 0.7, 4.8, -3.0), beard(GINGER, -7.4, 6.6, 2.4), brim(LEAF, 9.0, 2.4, 0.5), dome(LEAF, 5.6, 3.0, 5.0), band(OAK, 6.0, 3.9), feather(RUST, 1, (5.0, -1.0, 4.6), (7.8, -4.0, 11.4), 1.5), nose(2.1)], wide=1.10, legs=OAK, wear=(sash(LEATHER, 3.6, 5.2), scarf(OAK, 1.8, 4.2)), hair=GINGER)
one("Nanna", "pale", GOWN, ROSE, [hair(WHITE, line(1.8, 0, 0.05), 0.8, 4.6, -3.6), cap(CREAM, 3.2, 1.7, 5.4, 0.0), fillet(RED, 1.6, 2.2, 0.8), plait(WHITE, -1, -7.0, 1.6), nose(1.4)], hunch=2.0, up=12.4, wear=(sash(LEAF, 5.0, 6.4), pack(LEATHER, BLUE), scarf(LEAF, 1.2, 4.0)), hair=WHITE, pose="fold")
one("Eske", "warm", BELL, LEATHER, [hair(BROWN, line(1.2, -0.25), 0.9, 4.6, -4.0), brim(R("453e42 5e5558 7a6f70 968a88 b2a69f cec3b8 e8dfd2"), 9.6, 2.4, 0.5, 1.0), dome(R("453e42 5e5558 7a6f70 968a88 b2a69f cec3b8 e8dfd2"), 5.6, 3.0, 3.8), nose(1.6)], wear=(scarf(SLATE, 1.8, 4.2), lamb), hair=BROWN, pose="fold")
one("Magnus", "warm", COAT, NAVY, [hair(BLACK, line(1.6), 0.8, 4.6, -4.0), beard(BLACK, -8.2, 6.0, 2.0), bicorne, nose(1.9)], wide=1.04, legs=IRON, wear=(opened(RED, 2.6), sash(GOLD, 3.8, 5.0), lambda m: m.body(lambda p: egg(p, (-7.0, 0.4, 13.0 + m.z), (2.0, 2.0, 2.9)), RED, 0.4), lambda m: m.body(lambda p: egg(p, (-7.0, -1.0, 9.8 + m.z), (1.2, 1.4, 2.2)), BLUE, 0.4)), hair=BLACK)

WHO = {w["name"]: w for w in FOLK}
# from the side, drawn by hand (heads.py): hair, beard, what grows on the lip, the nose; and whether an ear is seen
SIDE = dict(
    Holger=dict(hair=("thin", GINGER), beard=("full", GINGER), nose="broad"), Berit=dict(hair=("bob", GINGER), nose="snub", under=-3), Liv=dict(hair=("mop", BLOND), plait=BLOND, nose="snub"), Ebbe=dict(hair=("crop", BLACK), lip=("fine", BLACK), nose="plain", under=-3), Nils=dict(hair=("crop", BLOND), nose="snub", under=-3),
    Knud=dict(hair=("tufts", WHITE), beard=("full", WHITE), nose="broad", under=-3, peak=SLATE), Gudrun=dict(hair=("swept", WHITE), bun=WHITE, nose="snub"), Frode=dict(hair=("tufts", WHITE), lip=("walrus", WHITE), nose="broad"), Agnete=dict(open=-1, ear=False, nose="plain"), Villads=dict(hair=("tufts", STEELHAIR), beard=("long", STEELHAIR), nose="broad", under=-3),
    Signe=dict(hair=("bob", BLACK), nose="snub"), Rune=dict(hair=("crop", BLACK), nose="plain", under=-3), Dagny=dict(hair=("bob", AUBURN), plait=AUBURN, nose="snub", under=-3), Freja=dict(veil=CREAM, nose="snub", under=-3), Ulf=dict(beard=("full", AUBURN), nose="broad"),
    Pernille=dict(hair=("bob", BROWN), nose="plain", under=-3), Mikkel=dict(hair=("mop", AUBURN), nose="plain", under=-3), Yrsa=dict(hair=("crop", BLACK), veil=PLUM, nose="plain", under=-3), Bo=dict(open=0, ear=False, nose="plain"), Torben=dict(hair=("crop", BLACK), beard=("short", BLACK), nose="broad"), Odd=dict(hair=("crop", STEELHAIR), lip=("brush", STEELHAIR), beard=("goatee", STEELHAIR), nose="sharp", under=-3),
    Jonas=dict(nose="broad"), Ida=dict(hair=("long", BROWN), nose="snub"), Emil=dict(hair=("mop", BLOND), nose="plain"), Lone=dict(hair=("bob", BLACK), nose="snub", under=-3), Stranger=dict(), Asta=dict(hair=("long", BLACK), nose="plain", under=-3), Birger=dict(hair=("tufts", STEELHAIR), beard=("full", STEELHAIR), nose="broad", under=-3),
    Tilde=dict(hair=("bob", GINGER), nose="snub", small=True, tail=GINGER), Kaj=dict(hair=("crop", BROWN), lip=("brush", BROWN), nose="broad", under=-3), Rosa=dict(open=0, ear=False, nose="plain"), Balder=dict(hair=("tufts", WHITE), beard=("full", WHITE), nose="broad", under=-3), Edda=dict(hair=("bob", BLOND), nose="snub"), Osvald=dict(hair=("crop", BROWN), nose="broad"),
    Mo=dict(veil=WOOL, nose="plain", under=-3), Viggo=dict(hair=("crop", BLOND), nose="plain", under=-3, peak=NAVY), Alma=dict(hair=("swept", BLACK), bun=BLACK, nose="snub"), Theo=dict(hair=("crop", BLACK), lip=("fine", BLACK), nose="sharp"), Hjalmar=dict(hair=("tufts", GINGER), beard=("full", GINGER), nose="broad", under=-3), Nanna=dict(hair=("swept", WHITE), nose="snub", under=-3), Eske=dict(hair=("mop", BROWN), nose="plain", under=-3), Magnus=dict(hair=("crop", BLACK), beard=("full", BLACK), nose="broad", under=-3))
for w in FOLK: w["side"] = SIDE[w["name"]]


# ------------------------------------------------------------------------------------------------------------ seeing them

def sheet(rows, out, times=6, cell=(30, 46), dim=0.80):
    """Rows of (who, how) on the boards of the hall."""
    from PIL import Image
    import tavern as V
    H, Wd = cell[1] * len(rows), cell[0] * max(map(len, rows)); yy, xx = np.mgrid[0:H, 0:Wd]; im = V.boards(xx, yy).astype(np.float64) * dim
    for r, row in enumerate(rows):
        for c, q in enumerate(row):
            if q is None: continue
            s = q if isinstance(q, Sheet) else E.figure(WHO[q[0]], **q[1]); x, y = int(cell[0] * (c + 0.5)), cell[1] * (r + 1) - 7
            if s.cast is not None: p = np.argwhere(s.cast) + [y - s.oy, x - s.ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < H) & (p[:, 1] >= 0) & (p[:, 1] < Wd)]; im[p[:, 0], p[:, 1]] *= 0.66
            a, b = np.nonzero(s.on); v, u = a - s.oy + y, b - s.ox + x; ok = (v >= 0) & (v < H) & (u >= 0) & (u < Wd); im[v[ok], u[ok]] = s.rgb[a[ok], b[ok]]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((Wd * times, H * times), 0).save(out)


if __name__ == "__main__":
    what = sys.argv[2] if len(sys.argv) > 2 else "all"; names = [w["name"] for w in FOLK]
    if what == "all": sheet([[(n, {}) for n in names[k:k + 11]] for k in range(0, len(names), 11)], sys.argv[1])
    elif what == "poses":
        do = [dict(step=0), dict(step=1), dict(way="east", step=0), dict(way="east", step=1), dict(way="east", step=2), dict(way="back", step=0), dict(pose="talk", mouth="talk"), dict(pose="talks", mouth="talk"), dict(pose="mug"), dict(pose="drink", eyes="shut"), dict(pose="cheer", mouth="laugh", eyes="glad"), dict(pose="clap", mouth="smile"), dict(pose="claps", mouth="smile"), dict(pose="arms", mouth="laugh", eyes="glad"), dict(pose="hips"), dict(pose="waves", mouth="smile"), dict(pose="point", mouth="talk")]
        sit = [dict(seat=6.0, pose="rest"), dict(seat=6.0, way="east", pose="rest"), dict(seat=6.0, way="back", pose="rest"), dict(seat=6.0, pose="talk", mouth="talk"), dict(seat=6.0, way="east", pose="talk", mouth="talk"), dict(seat=6.0, way="back", pose="talk"), dict(seat=6.0, pose="mug"), dict(seat=6.0, pose="drink", eyes="shut"), dict(seat=6.0, way="east", pose="drink"), dict(seat=6.0, pose="eat"), dict(seat=6.0, way="east", pose="mug"), dict(seat=6.0, pose="cheer", mouth="laugh", eyes="glad"), dict(seat=6.0, pose="clap", mouth="smile"), dict(seat=6.0, way="back", pose="mug"), dict(seat=6.0, pose="strum", mouth="talk"), dict(way="east", pose="talk", mouth="talk"), dict(way="back", pose="cheer")]
        sheet([[(n, k) for k in row] for n in sys.argv[3].split(",") for row in (do, sit)], sys.argv[1], 5, (31, 46))
    elif what == "near": who = sys.argv[3].split(","); sheet([[(n, dict(way=w)) for n in who[k:k + 3] for w in ("front", "east", "back")] for k in range(0, len(who), 3)], sys.argv[1], 13, (23, 42))
    elif what == "final": sheet([[(n, dict(way=w)) for n in names[k:k + 6] for w in ("front", "east", "back")] for k in range(0, len(names), 6)], sys.argv[1], 6, (23, 42))
    elif what == "flank":
        L = [[(n, dict(way="east", **k)) for n in names[a:a + 7] for k in ({},)] + [(n, dict(way="east", eyes="glad", mouth="laugh")) for n in names[a:a + 7]] for a in range(0, len(names), 7)]; sheet(L, sys.argv[1], 8, (24, 40))
    elif what == "sides": sheet([[(n, dict(way=w)) for n in names[k:k + 4] for w in ("front", "east", "back")] for k in range(0, len(names), 4)], sys.argv[1], 5)
