# Writes what stands at the sites (sites.py; decision 0213) into src/Game.Client/Art/SiteDrawings.g.cs, and what comes from there in the bag. ObjectArt.Sites.cs says which is which.
#
#   python3 -W ignore tools/mockups/export_sites.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import mine as M  # noqa: E402
import sites as S  # noqa: E402
from export_temple import many  # noqa: E402
from export_trinkets import trimmed  # noqa: E402
from kit import Sheet  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def lit(s):
    if not getattr(s, "lit", np.zeros(1, bool)).any(): return s
    g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.rgb[:], g.on[:] = s.rgb, s.lit; return s, g


text = ["// Written by tools/mockups/export_sites.py from sites.py. Never edited by hand: change that and run it again. ObjectArt.Sites.cs says what each is.", "", "namespace Game.Art;", "", "static class SiteDrawings", "{"]
for name, things, note in S.WRITTEN: text += many(name, [lit(s) for s in things()], note)
text += many("Held", [trimmed(f()) for _, f in S.HELD], "In the bag: " + ", ".join(n for n, _ in S.HELD) + ".")
while text[-1] == "": text.pop()
def mine():
    """What is in an old mine (mine.py; decision 0214), into MineDrawings.g.cs."""
    rows = ["// Written by tools/mockups/export_sites.py from mine.py. Never edited by hand: change that and run it again. ObjectArt.Mine.cs says what each is.", "", "namespace Game.Art;", "", "static class MineDrawings", "{"]
    for name, things, note in M.WRITTEN: rows += many(name, [lit(s) for s in things()], note)
    while rows[-1] == "": rows.pop()
    open(os.path.join(ROOT, "src", "Game.Client", "Art", "MineDrawings.g.cs"), "w", newline="\n").write("\n".join(rows + ["}"]) + "\n"); print(len(M.WRITTEN), "kinds in the mine")


mine()
open(os.path.join(ROOT, "src", "Game.Client", "Art", "SiteDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n"); print(len(S.WRITTEN), "kinds,", len(S.HELD), "in the bag")
