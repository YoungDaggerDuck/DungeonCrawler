# Writes what stands in the livelier places into the game (the owner, 23 December 2026: "Love it! ... Then show me again, then implement"): src/Game.Client/Art/PlaceDrawings.g.cs, from oasis.py. ObjectArt.Places.cs says what each is.
#   python3 -I tools/mockups/export_places.py
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import oasis as O  # noqa: E402
from export_temple import drawing, many  # noqa: E402
from kit import h  # noqa: E402
import lively as V  # noqa: E402
import stonework as S_  # noqa: E402
from stonework import Sheet  # noqa: E402

HEAD = "// Written by tools/mockups/export_places.py from the mock-ups the owner chose (23 December 2026). Never edited by hand: change the\n// mock-ups and run the script again. ObjectArt.Places.cs says what each is."


def fire(t, lit=True):
    """A fire in a ring of stones, its ash dark under it."""
    s, g = Sheet(32, 34, 16, 28), Sheet(32, 34, 16, 28); yy, xx = np.mgrid[0:34, 0:32]; fx, fy = 16, 23
    def lay(d, x, y):
        for (j, i) in np.argwhere(d.on):
            a, b = int(round(y)) - d.oy + j, int(round(x)) - d.ox + i
            if 0 <= a < 34 and 0 <= b < 32: s.on[a, b] = True; s.rgb[a, b] = d.rgb[j, i]
    for (rx, ry, c) in ((11, 6.5, (72, 50, 48)), (7, 4, (44, 32, 38))): m = ((xx - fx) / rx) ** 2 + ((yy - fy) / ry) ** 2 < 1; s.on |= m; s.rgb[m] = c
    ring = sorted(((fx + 11 * np.cos(k * 0.698), fy + 1 + 6.5 * np.sin(k * 0.698), k) for k in range(9)), key=lambda q: q[1])
    for (x, y, k) in ring:
        if y < fy: lay(V.STONE[1 if k % 3 else 0], x, y)
    for (x, y, c) in ((-5, 0, (92, 58, 40)), (-4, 0, (120, 76, 48)), (5, 1, (92, 58, 40)), (4, 0, (120, 76, 48))):      # two ends of wood
        for d in range(5): q = int(fx + x - np.sign(x) * d * 0.8), int(fy + 2 + y - d * 0.5); s.on[q[1], q[0]] = True; s.rgb[q[1], q[0]] = c
    f = O.flame(t, 0, 11, 19)
    for (j, i) in np.argwhere(f.on): a, b = fy + 2 - 19 + j, fx - 5 + i; s.on[a, b] = g.on[a, b] = True; s.rgb[a, b] = g.rgb[a, b] = f.rgb[j, i]
    for (x, y, k) in ring:
        if y >= fy: lay(V.STONE[1 if k % 3 else 0], x, y)
    g.on &= (s.rgb == g.rgb).all(2); return s, g


out = [HEAD, "", "namespace Game.Art;", "", "static class PlaceDrawings", "{"]
out += drawing("Tent", O.tent(), move=(0, 3), note="A tent of striped cloth, three tiles across, its door open to the south.")
out += many("Campfire", [fire(k * 0.13) for k in range(8)], "A fire in a ring of stones: eight frames.")
S_.GOLD = [c * 0.5 for c in map(np.asarray, S_.OAK)]                                       # what lay in it has been taken
out += drawing("Chest", S_.coffer(), note="A chest of planks.") + drawing("ChestOpen", S_.coffer(True), note="The same, open, and nothing left in it.")
while out[-1] == "": out.pop()
open("src/Game.Client/Art/PlaceDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))
print(len(out))
