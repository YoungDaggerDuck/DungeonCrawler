# Writes what stands in the small places (milestone 31: an old farm, a graveyard, a ring of stones, a red wood, a village nobody lives in, the bones of a dragon) into src/Game.Client/Art/OpenDrawings.g.cs: ObjectArt.Open.cs says which is which. Each place has a script in tools/mockups/open with a list, WRITTEN, of what there is of it.
# The dragon is one picture cut into the tiles it stands on, each pixel to the tile whose ground it is over: so one walks behind a rib and before the next. Where each piece lies is written into src/Game.Sim/Content/DragonPlan.cs.
#
#   python3 -W ignore tools/mockups/export_open.py

import importlib
import math
import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.path[:0] = [HERE, os.path.join(HERE, "far"), os.path.join(HERE, "open")]
import numpy as np  # noqa: E402
from export_far import lit  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

PLACES = ("farm", "graves", "ring", "village", "wild", "reef", "heath", "marsh", "marble")


def dragon():
    """The pieces of the dragon and their shades, and where each lies: a tile's place from the middle of it all."""
    import dragon as d; pic, dark = d.picture(); own, shade = {}, {}
    for (r, c), (s, t, w, g) in pic.items(): own.setdefault((math.floor(c / 16 + .5), math.floor(g / 16)), {})[r, c] = d.STUFF[s].tones[t]
    for (r, c), k in dark.items():                                            # (its shade belongs to the piece that is nearest)
        x, y = math.floor(c / 16 + .5), math.floor(r / 16); shade.setdefault(min(own, key=lambda p: (abs(p[0] - x) + abs(p[1] - y), p)), {})[r, c] = k
    bones, shades, places = [], [], []
    for x, y in sorted(own, key=lambda p: (p[1], p[0])):
        mid, foot = 16 * x, 16 * (y + 1)                                       # (a piece's own place: the middle of its tile across, its near edge down)
        a = own[x, y]; b = shade.get((x, y)) or {max(a): 1}
        def laid(P, paint):
            rs, cs = [r for r, _ in P], [c for _, c in P]; r0, c0 = min(rs), min(cs); o = Sheet(max(cs) - c0 + 1, max(rs) - r0 + 1, mid - c0, foot - r0)
            for (r, c), v in P.items(): paint(o, r - r0, c - c0, v)
            return o
        def colour(o, r, c, v): o.rgb[r, c] = v; o.on[r, c] = True
        bones.append(lit(laid(a, colour))); s = laid(b, lambda o, r, c, v: (o.rgb.__setitem__((r, c), (28, 20, 48)), o.on.__setitem__((r, c), True))); s.alpha = np.zeros(s.on.shape, int)
        for (r, c), v in b.items(): s.alpha[r - min(q for q, _ in b), c - min(q for _, q in b)] = (0, 44, 78, 104, 120)[v]
        shades.append(s); low = sum(1 for (r, c), v in a.items() if foot - r < 30); places.append((x, y, low > 34))
    return bones, shades, places


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_open.py from " + ", ".join("open/" + f + ".py" for f in (*PLACES, "dragon")) + ". Never edited by hand: change those and run it again. ObjectArt.Open.cs says what each is.", "", "namespace Game.Art;", "", "static class OpenDrawings", "{"]; n = 0
    for f in PLACES:
        for name, things, note in importlib.import_module(f).WRITTEN: text += many(name, [lit(s) for s in things()], note); n += 1
    bones, shades, places = dragon(); text += many("DragonBones", bones, "The bones of the dragon, a piece to each tile they stand on, in the order of DragonPlan.Bones."); text += many("DragonShades", shades, "What each of those tiles has of its shade.")
    while text[-1] == "": text.pop()
    open(os.path.join(ROOT, "src", "Game.Client", "Art", "OpenDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
    rows = ["// Where the bones of the dragon lie (milestone 31), written by tools/mockups/export_open.py from open/dragon.py and never edited by hand: a piece to a tile, from the middle of it all, and whether one can walk there. A piece's state is its place in this list.", "", "namespace Game.Content;", "", "public static class DragonPlan", "{", "    public static readonly (int X, int Y, bool Blocks)[] Bones =", "    ["]
    for i in range(0, len(places), 10): rows.append("        " + " ".join(f"({x}, {y}, {'true' if b else 'false'})," for x, y, b in places[i:i + 10]))
    open(os.path.join(ROOT, "src", "Game.Sim", "Content", "DragonPlan.cs"), "w", newline="\n").write("\n".join(rows + ["    ];", "}"]) + "\n"); print(n, "kinds of things,", len(places), "pieces of the dragon")
