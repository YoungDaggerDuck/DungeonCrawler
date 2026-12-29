# The picks of the metals (decision 0180), as they were shown to the owner on 28 December 2026 (picks.py: his own shapes, and for bronze a head poured in a mould), as rows of letters in src/Game.Client/Art/ToolArt.Picks.g.cs.
# Run from the repository's root: python3 -I tools/mockups/export_picks.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from picks import METAL, PICKS  # noqa: E402

out = ["// Written by tools/mockups/export_picks.py from the picks the owner saw on 28 December 2026 (tools/mockups/picks.py). Never edited by hand. ToolArt.cs is the hub.", "", "namespace Game.Art;", "", "public static partial class ToolArt", "{"]
for m in ("copper", "bronze", "iron"):
    name = m.capitalize(); letters = ", ".join("{ '%s', \"%s\" }" % (ch, c) for ch, c in zip("dmlwproy", METAL[m].split()))
    rows = [r.ljust(16, ".") for r in PICKS[m]]; above = (16 - len(rows)) // 2; rows = ["." * 16] * above + rows + ["." * 16] * (16 - above - len(rows))
    out += [f"    static Pal {name}Tones() => new() {{ {letters}, {{ 's', \"#efe6d2\" }} }};", "", f"    static readonly string[] {name}PickRows =", "    ["] + [f'        "{r}",' for r in rows] + ["    ];", ""]
out[-1] = "}"
open("src/Game.Client/Art/ToolArt.Picks.g.cs", "w").write("\n".join(out) + "\n")
