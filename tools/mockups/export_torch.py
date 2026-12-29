# The torch that stands, half as tall since the evening of 28 December 2026 (torches.py, `small`: "torches way smaller actually"). It is the one the owner approved that morning (`high`: "I like before [the branch] more, just improve fire and show more top down (higher angle)"), written out for the game (decision 0186):
#
#   src/Game.Client/Art/TorchDrawings.g.cs    the torch at eight moments of its fire; the same with its fire out; its stick alone, for the shadow; the fire alone, as rows of digits, which is what the explorer carries in the hand; and what the bag shows
#
#   python3 -W ignore tools/mockups/export_torch.py [sheet.png]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import torches as T  # noqa: E402
from export_temple import drawing, many  # noqa: E402
from kit import Sheet, hexc  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HEAD = "// Written by tools/mockups/export_torch.py from the mock-up the owner approved (28 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.cs (Torch) and FigureArt.cs (Flame) make pictures of it."
COLD = dict(u=hexc("#2c2028"), v=hexc("#3b2c34"), w=hexc("#4c3a40"))


def stick(cold):
    """The branch with no fire on it: its head as it is when that is out, or left empty, for the shadow, which fire does not throw."""
    fx, fy = T.SMALL_FOOT; s = Sheet(17, 24, 8, 18)
    for j, row in enumerate(T.SMALL):
        for i, c in enumerate(row):
            if c != ".": s.put(i - fx, j - fy, COLD[c] if c in COLD else T.INK[c])
    return s


# (a to e: the fire, the hottest e; digits: the wood; u, v: embers; l, L, h: the leaf)
HELD = (".......a.....", ".......ba....", ".....a.cb....", ".....bacca.b.", ".....bcddb.a.", "....abdeedba.", "....bcdeedcb.", "....bcdeedb..", "....6cddc4...", "....5uvvu3...", "....65433....", "..lL5432.....", "...h5432.....", "...6543......", "...543.......", "..6543.......", "..543........")


def held():
    """As the bag shows it: the same, small enough for a slot, and leaning, so that how many there are does not hide its stick."""
    s = Sheet(13, len(HELD), 6, len(HELD) - 1); heat = {c: T.HEAT[k + 1] for k, c in enumerate("abcde")}
    for y, row in enumerate(HELD):
        for x, c in enumerate(row):
            if c not in ". ": s.on[y, x] = True; s.rgb[y, x] = heat[c] if c in heat else T.INK[c]
    return s


def main():
    out = [HEAD, "", "namespace Game.Art;", "", "static class TorchDrawings", "{"]
    out += many("Burning", [T.small(k) for k in range(8)], "The torch at eight moments of its fire."); out += drawing("Out", stick(True), note="With its fire out."); out += drawing("Held", held(), note="As the bag shows it.")
    out += ["    /// <summary>Its fire alone at the same moments, the hottest 5; its foot is the middle of the last row.</summary>", "    public static readonly string[][] Fire =", "    ["]
    for k in range(8): out += ["        ["] + [f'            "{"".join("." if v == 0 else str(int(v)) for v in row)}",' for row in T.small_blaze(k)] + ["        ],"]
    heat = " ".join("#%02x%02x%02x" % tuple(int(v) for v in c) for c in T.HEAT[1:]); out += ["    ];", "", "    /// <summary>The colours of those, from 1.</summary>", f'    public const string Heat = "{heat}";']
    with open(os.path.join(ROOT, "src", "Game.Client", "Art", "TorchDrawings.g.cs"), "w") as f: f.write("\n".join(out).rstrip() + "\n}\n")


if __name__ == "__main__": main()
