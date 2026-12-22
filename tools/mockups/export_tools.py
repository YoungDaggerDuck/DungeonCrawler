# Writes the owner's tools into the game (decision 0113): the shapes and colours of look_tools.py that the game has items for,
# as rows of letters in src/Game.Client/Art/ToolArt.g.cs. Run from the repository's root: python3 -I tools/mockups/export_tools.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from look_tools import CHIPS, MATERIALS, SHAPES

WANTED = [("WoodSword", "sword", 1, "Wood"), ("StoneSword", "sword", 2, "Stone"), ("WoodPick", "pick", 1, "Wood"), ("StonePick", "pick", 2, "Stone"), ("WoodBow", "bow", 1, "Wood")]

out = ["// Written by tools/mockups/export_tools.py from the owner's own drawing of tools (docs/art/licensed/09-tools.png, read in",
       "// tools/mockups/owner_tools.py). Never edited by hand. ToolArt.cs is the hub.", "", "namespace Game.Art;", "", "public static partial class ToolArt", "{"]
for m in ("Wood", "Stone"):
    letters = ", ".join("{ '%s', \"%s\" }" % (ch, c) for ch, c in zip("dmlwproy", MATERIALS[m].split()))
    out += [f"    static Pal {m}Tones() => new() {{ {letters}, {{ 's', \"#efe6d2\" }} }};", ""]
for name, tool, size, material in WANTED:
    rows = [list(r) for r in SHAPES[tool, size]]
    if material == "Stone":
        for x, y, ch in CHIPS.get(tool, []): rows[y][x] = ch
    above = (16 - len(rows)) // 2
    rows = ["." * 16] * above + ["".join(r) for r in rows] + ["." * 16] * (16 - above - len(rows))
    out += [f"    static readonly string[] {name}Rows =", "    ["] + [f'        "{r}",' for r in rows] + ["    ];", ""]
out[-1] = "}"
open("src/Game.Client/Art/ToolArt.g.cs", "w").write("\n".join(out) + "\n")
