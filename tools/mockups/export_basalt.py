# Writes what stands about of basalt into the game (decision 0172), from the mock-up the owner chose on 27 December 2026 ("that is 100% a go!"; basalt.py):
#
#   src/Game.Client/Art/BasaltDrawings.g.cs     stubs on one tile, stands on two, great ones on four, each cold or still hot, and by how much moss has taken them
#
# Each is basalt.stand: one function of place, seen from the game's own height, hard at its edges. A picture's foot is the middle of the south edge of the tiles it stands on. The wall and the floor of columns are painted by the game itself
# (src/Game.Client/Art/Terrain/TerrainPainter.Columns.cs), since they are told tile by tile.
#
# Run from the repository's root:
#   python3 -W ignore tools/mockups/export_basalt.py            writes them
#   python3 -W ignore tools/mockups/export_basalt.py out.png    shows them, large

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import basalt as B  # noqa: E402
from export_temple import drawing  # noqa: E402

HEAD = "// Written by tools/mockups/export_basalt.py from the basalt the owner chose (27 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.Basalt.cs says what each is."

# How green: bare, in part, all over; each with as many designs. (seed, how many columns, how many across, half as broad as one, how high)
STUB = [(67, 2, 1.3, 4.9, 10), (59, 3, 1.4, 4.9, 12), (52, 2, 1.3, 4.9, 10), (71, 3, 1.4, 4.9, 9), (78, 1, 1.2, 4.9, 11), (83, 3, 1.4, 4.9, 11)]
STAND = [(62, 6, 1.9, 5.6, 24), (50, 6, 1.9, 5.6, 18), (77, 6, 1.9, 5.6, 22), (47, 6, 1.9, 5.6, 22), (61, 5, 1.8, 5.6, 20), (52, 5, 1.8, 5.6, 24)]
GREAT = [(4, 17, 3.2, 5.8, 42), (37, 16, 3.2, 5.8, 39), (42, 17, 3.1, 5.8, 42)]
GREEN = (0.0, 0.55, 1.0)
EMBER_GREEN = (0.0, 0.40)


def one(q, moss, hot):
    seed, n, wide, r, tall = q
    return B.stand(seed, n, wide, r, tall, hot=hot, moss=moss)


def sets():
    for name, designs in (("Stub", STUB), ("Stand", STAND), ("Great", GREAT)):
        yield name, False, [one(q, m, 0.0) for m in GREEN for q in designs], len(designs)
        yield "Ember" + name, True, [one(q, m, 0.95) for m in EMBER_GREEN for q in designs], len(designs)


if len(sys.argv) > 1:
    from PIL import Image
    rows = [s for _, _, s, _ in sets()]; W, H = max(sum(x.on.shape[1] + 4 for x in r) for r in rows), sum(max(x.on.shape[0] for x in r) + 6 for r in rows); im = np.zeros((H, W, 3), np.uint8); im[:] = (70, 68, 80); y = 0
    for r in rows:
        x, high = 0, max(s.on.shape[0] for s in r)
        for s in r: h, w = s.on.shape; im[y + high - h:y + high, x:x + w][s.on] = s.rgb[s.on]; x += w + 4
        y += high + 6
    Image.fromarray(im).resize((W * 3, H * 3), 0).save(sys.argv[1]); sys.exit()

out = [HEAD, "", "namespace Game.Art;", "", "static class BasaltDrawings", "{"]
for name, hot, things, each in sets():
    for k, s in enumerate(things): out += drawing(f"{name}{k}", s, B.shining(s) if hot else None)
    out += [f"    /// <summary>{each} designs of each, by how green they are: {'bare, in part' if hot else 'bare, in part, all over'}.</summary>", f"    public static Drawing[] {name}s => [{', '.join(f'{name}{k}' for k in range(len(things)))}];", ""]
out += [f"    public const int StubDesigns = {len(STUB)}, StandDesigns = {len(STAND)}, GreatDesigns = {len(GREAT)}, Greens = {len(GREEN)}, EmberGreens = {len(EMBER_GREEN)};", "}", ""]
open("src/Game.Client/Art/BasaltDrawings.g.cs", "w").write("\n".join(out)); print("written")
