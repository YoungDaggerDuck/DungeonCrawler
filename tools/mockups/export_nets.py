# Writes what goes with a net into the game (netthings.py draws it; decision 0270):
#
#   src/Game.Client/Art/NetDrawings.g.cs      what lies in the bag, sixteen pixels each way; a dome on each of the grounds somebody may have come from, and what of its glass is before them; and the jar of a lamp
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/export_nets.py

import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE]
import netthings as N  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402


def sheet(im):
    a = Sheet(40, 40, 20, 34)
    for (r, c), q in im.items(): a.on[34 + r, 20 + c] = True; a.rgb[34 + r, 20 + c] = q[:3]
    return a


text = ["// Written by tools/mockups/export_nets.py from tools/mockups/netthings.py (decision 0270). Never edited by hand: change that and run it again.", "", "namespace Game.Art;", "", "static class NetDrawings", "{"]
for k, (n, f) in enumerate(N.BAG): text += drawing(n, sheet(f()), note="As the bag shows them." if k == 0 else "")
for k, (n, f) in enumerate(N.WORLD): text += drawing(n, sheet(f()), note="As they stand in the world: a dome, by what it stands on." if k == 0 else "")
text += ["    public static Drawing[] Domes => [%s];" % ", ".join("Domes%d" % k for k in range(len(N.DOMES))), "}"]
open(os.path.join(os.path.dirname(os.path.dirname(HERE)), "src", "Game.Client", "Art", "NetDrawings.g.cs"), "w", newline="\n").write("\n".join(text) + "\n"); print(len(text), "lines")
