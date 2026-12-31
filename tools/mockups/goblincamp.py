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


def huts():
    """Hides over poles, two ways round; columns of basalt with a hide over them; half a boat."""
    import huts as K; return [sheet(K.H(m)) for m in (K.hides(), K.hides(-24, .9), K.columns(), K.columns(18), K.boat())]
def towers(): import towers as K; return [sheet(K.the_tower())]
def racks(): import towers as K; return [sheet(K.the_rack(q)) for q in (0, 1, 0, -1)]
def fires(): import towers as K; return [sheet(K.brazier(k / 6)) for k in range(6)]
def loots(): import towers as K; q = K.loot(); return [sheet(q if isinstance(q, tuple) else K.dic(q))]
def stakes(): import towers as K; return [sheet(K.the_totem())]
WRITTEN = [("GoblinHuts", huts, "The goblins' huts: hides over poles, two ways round; columns of basalt, two ways round; half a boat."), ("GoblinTowers", towers, "Their lookout tower."), ("GoblinRacks", racks, "Fish on a rack: four pictures as they swing."), ("GoblinFires", fires, "The witch's fire: six pictures."), ("GoblinLoots", loots, "What they took."), ("GoblinStakes", stakes, "A skull on a stake, with rags.")]
