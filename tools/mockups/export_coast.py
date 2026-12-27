# Writes the island's rocks into the game, from the coast the owner chose on 27 December 2026 ("love the rocks and pickets of sand etc."; coast.py):
#
#   src/Game.Client/Art/CoastDrawings.g.cs     the rocks that stand in the shallows, the crags two tiles long, and the boulders and pebbles on the strand
#
# Each is garden.stone, the owner's own kind of rock (look_rock.py), as coast.py sets them in its sea: a great one, smaller ones against it; wet along the foot where it stands in water. A picture's foot is the
# middle of its tile's south edge (for a crag, of its two tiles'); beside each is written where it meets the water: the middle of a round, off that foot, and half its breadth and half its depth, in pixels.
#
# Run from the repository's root:
#   python3 -I tools/mockups/export_coast.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import garden as G  # noqa: E402
from export_temple import drawing  # noqa: E402
from kit import Sheet  # noqa: E402

HEAD = "// Written by tools/mockups/export_coast.py from the coast the owner chose (27 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.Coast.cs says what each is."

# Each thing: its stones, as (across, down, seed, half as wide, how high), from its foot. A seed one over a multiple of three is a warm stone, any other a lavender one.
# A rock in the sea, on one tile.
ROCKS = [
    [(0, -5, 16, 8, 9)],
    [(-1, -6, 7, 7, 6)],
    [(1, -5, 10, 8, 7)],
    [(-2, -6, 40, 6, 6), (4, -2, 1, 4, 3)],
    [(1, -6, 19, 7, 10)],
    [(0, -5, 52, 7, 9)],
    [(2, -4, 28, 6, 5), (-4, -8, 13, 4, 4)],
    [(-1, -6, 5, 6, 5)],
    [(0, -5, 31, 8, 11)],
    [(-3, -4, 34, 5, 4), (3, -8, 22, 5, 5)],
    [(0, -5, 11, 8, 8)],
    [(1, -5, 25, 7, 6)],
]
# A crag, on two: the great one and what leans against it.
CRAGS = [
    [(-3, -6, 7, 13, 22), (7, -2, 10, 8, 8)],
    [(2, -5, 10, 14, 16), (-9, -2, 40, 6, 6)],
    [(-4, -5, 19, 12, 19), (6, -3, 52, 9, 9), (12, -1, 5, 4, 3)],
    [(1, -6, 22, 14, 20), (-8, -1, 55, 7, 6), (10, -2, 8, 5, 5)],
    [(-2, -5, 25, 11, 10), (9, -2, 3, 5, 4)],
    [(0, -5, 31, 12, 13), (-10, -2, 6, 5, 4)],
    [(-5, -4, 4, 11, 11), (5, -7, 13, 9, 15), (9, -1, 2, 5, 4)],
    [(3, -5, 16, 13, 18), (-7, -2, 1, 7, 7)],
]
# A boulder on the strand's sand, on one tile.
BOULDERS = [
    [(0, -4, 40, 9, 8)],
    [(0, -6, 14, 5, 4)],
    [(-1, -4, 43, 8, 8)],
    [(-3, -7, 46, 5, 4), (3, -3, 17, 4, 3)],
    [(0, -5, 46, 6, 5)],
    [(1, -5, 49, 7, 6)],
    [(0, -6, 20, 5, 4)],
    [(-2, -5, 7, 7, 7), (5, -2, 1, 3.5, 3)],
    [(1, -5, 22, 8, 10)],
    [(0, -5, 37, 6, 5)],
]
# Pebbles on the sand, a handful to a tile: the same stones, small.
PEBBLES = [
    [(-4, -9, 61, 3, 2.5), (2, -5, 64, 2.4, 2), (5, -10, 67, 2, 1.8)],
    [(-3, -5, 70, 2.6, 2.2), (3, -8, 7, 3.2, 2.6)],
    [(0, -7, 16, 3.4, 3), (-5, -4, 2, 2, 1.6), (5, -4, 13, 2.2, 1.8)],
    [(-2, -10, 19, 2.4, 2), (4, -6, 22, 3, 2.4), (-5, -4, 5, 2.2, 1.8), (1, -3, 25, 2, 1.6)],
    [(2, -6, 28, 3, 2.6)],
    [(-4, -7, 31, 2.6, 2.2), (4, -9, 34, 2.2, 2)],
]


def set_(stones, wet):
    """The stones of one thing on one sheet, the farther laid first; and where it meets the ground: the round about all their feet."""
    s = Sheet(96, 128, 48, 108); x0 = y0 = 1e9; x1 = y1 = -1e9
    for (dx, dy, seed, r, high) in sorted(stones, key=lambda q: q[1]):
        st = G.stone(seed, r, high, wet=wet); a, b = s.ox + dx - st.ox, s.oy + dy - st.oy; h, w = st.on.shape
        s.rgb[b:b + h, a:a + w][st.on] = st.rgb[st.on]; s.on[b:b + h, a:a + w] |= st.on
        # (coast.py: a stone's foot is a round half a pixel less than it across and 0.44 of that down, a third of it up from its foot.)
        x0, x1, y0, y1 = min(x0, dx - r + 0.5), max(x1, dx + r - 0.5), min(y0, dy - 0.78 * r), max(y1, dy + 0.10 * r)
    return s, ((x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2)


def written(name, things, wet, what):
    out, feet = [], []
    for k, stones in enumerate(things):
        s, foot = set_(stones, wet); out += drawing(f"{name}{k}", s); feet.append(foot)
    out += [f"    /// <summary>{what}</summary>", f"    public static Drawing[] {name}s => [{', '.join(f'{name}{k}' for k in range(len(things)))}];", ""]
    out += [f"    /// <summary>Where each meets the ground: the middle of a round, off its foot, and half its breadth and half its depth, in pixels.</summary>",
            f"    public static readonly (float X, float Y, float Across, float Down)[] {name}Feet =", "    ["]
    out += ["        " + " ".join(f"({x:.1f}f, {y:.1f}f, {a:.1f}f, {d:.1f}f)," for (x, y, a, d) in feet)]
    return out + ["    ];", ""]


out = [HEAD, "", "namespace Game.Art;", "", "static class CoastDrawings", "{"]
out += written("Rock", ROCKS, 0.9, "Rocks that stand in the shallows, a tile each: wet along the foot.")
out += written("Crag", CRAGS, 0.9, "Crags that stand in the shallows over two tiles: a great stone and what leans against it. Its foot is the middle of the south edge of the two.")
out += written("Boulder", BOULDERS, 0.0, "Boulders on the strand's sand, a tile each.")
out += written("Pebble", PEBBLES, 0.0, "Pebbles on the sand, a handful to a tile: the same stones, small.")
while out[-1] == "": out.pop()
out += ["}", ""]
open("src/Game.Client/Art/CoastDrawings.g.cs", "w").write("\n".join(out))
print("written: %d rocks, %d crags, %d boulders, %d handfuls of pebbles" % (len(ROCKS), len(CRAGS), len(BOULDERS), len(PEBBLES)))
