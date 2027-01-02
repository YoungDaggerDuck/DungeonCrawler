# The goblins' camp as the game has it (decision 0258): foes/huts.py and foes/towers.py draw it; export_props.py writes it out.
import os, sys
sys.path[:0] = [p for p in (os.path.join(os.path.dirname(os.path.abspath(__file__)), "foes"),) if p not in sys.path]
import numpy as np
from kit import Sheet


def sheet(p):
    """A picture told as {(row over the ground, column from the middle): colour}, and what of it shines, as a sheet."""
    im, lit = p; rs, cs = [k[0] for k in im], [k[1] for k in im]; s = Sheet(max(cs) - min(cs) + 1, max(rs) - min(rs) + 1, -min(cs), -min(rs)); s.lit = np.zeros(s.on.shape, bool)
    for (r, c), q in im.items(): s.put(c, r, tuple(int(v) for v in q[:3])); s.lit[r - min(rs), c - min(cs)] = (r, c) in lit
    return s


BOATS = ((-26, 1, None, None, None, 0), (24, -1, "PAINTR", "HULLG", "DOORB", 1), (-17, 1, "PAINTY", None, "DOORG", 2))


def shades():
    """The shade each of the seven throws: how much, over whatever ground it lies on (foes/sunk.py)."""
    import sunk; out = []
    for one in [sunk.shade(sunk.HIDES, 12)] * 2 + [sunk.shade(sunk.COLUMNS, 12)] * 2 + [sunk.shade(sunk.BOATS, 1.2, b[0]) for b in BOATS]:
        s = sheet(({k: sunk.PLUM for k in one}, set())); s.alpha = np.zeros(s.on.shape); r0, c0 = min(k[0] for k in one), min(k[1] for k in one)
        for (r, c), much in one.items(): s.alpha[r - r0, c - c0] = much
        out.append(s)
    return out


def huts():
    """Hides over poles, two ways round; columns of basalt with a hide over them; half a boat, three of them, as they stand in the sand."""
    import huts as K, sunk; of = lambda n: n if n is None or isinstance(n, int) else getattr(K, n)
    return [sheet(K.H(m)) for m in (K.hides(), K.hides(-24, .9), K.columns(), K.columns(18))] + [sheet(sunk.standing(K.H(K.boat(*(of(q) for q in b))), k, sunk.shade(sunk.BOATS, 1.2, b[0]))) for k, b in enumerate(BOATS)]


def towers(): import towers as K; return [sheet(K.the_tower())]
def racks(): import towers as K; return [sheet(K.the_rack(q)) for q in (0, 1, 0, -1)]
def fires(): import towers as K; return [sheet(K.brazier(k / 6)) for k in range(6)]
def loots(): import towers as K; q = K.loot(); return [sheet(q if isinstance(q, tuple) else K.dic(q))]
def stakes(): import towers as K; return [sheet(K.the_totem())]
WRITTEN = [("GoblinHuts", huts, "The goblins' huts: hides over poles, two ways round; columns of basalt, two ways round; half a boat, three of them."), ("GoblinShades", shades, "The shade each of the huts throws, half clear."), ("GoblinTowers", towers, "Their lookout tower."), ("GoblinRacks", racks, "Fish on a rack: four pictures as they swing."), ("GoblinFires", fires, "The witch's fire: six pictures."), ("GoblinLoots", loots, "What they took."), ("GoblinStakes", stakes, "A skull on a stake, with rags.")]


# ---- In the bag: the chief's key, a horned skull with a bit of iron for a jaw; and an iron basket with the witch's fire in it, to take home.
KEY = ("h........g..", "hh.ett..gg..", ".hhtttsgg...", "...ktks.....", "...ttsr.....", "....srcb....", ".....cdcb...", "......cdcb..", ".......cdcb.", "......cb.dcb", ".......cb.b.", "........b...")
KEY_ = dict(e="#fffaf0", t="#fbf3e0", s="#e4d3b6", r="#c2aa8c", k="#2f2229", h="#e8c78c", g="#b08650", d="#d2d6de", c="#8e95a6", b="#565d70")
FIRE = (".......w........", "...o...y..o.....", ".......yo.......", "..o...oyo..o....", "......yWy.......", ".....oyWyo.o....", "....eyyWWyyc....", "...e.oyWWyo.c...", "...eoyyWWyyoc...", "...dbyoWWoybc...", "...ddcccccccb...", "....dcbbbbcb....", ".....dccccb.....", "....dccbbbcb....", "...dc..cb..cb...", "..dc...b....cb..")
FIRE_ = dict(w="#ffffff", W="#f0fff0", y="#98f4b0", o="#46d488", e="#d6dae0", d="#a4aab6", c="#6d737b", b="#474c57")


def lettered(rows, tones):
    s = Sheet(len(rows[0]), len(rows), len(rows[0]) // 2, len(rows))
    for j, row in enumerate(rows):
        for i, c in enumerate(row):
            if c != ".": s.rgb[j, i] = [int(tones[c][k:k + 2], 16) for k in (1, 3, 5)]; s.on[j, i] = True
    return s


HELD = [("the goblin chief's key", lambda: lettered(KEY, KEY_)), ("the witch's fire", lambda: lettered(FIRE, FIRE_))]
