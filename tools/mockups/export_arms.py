# Writes the weapons of the metals into the game (decision 0196): the rows of metalarms.py, a spear as it is thrust, and a hammer and an axe swung over the head (chop.py), as letters in src/Game.Client/Art/ToolArt.Arms.g.cs. Run from the repository's root:
#
#   python3 -W ignore tools/mockups/export_arms.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import chop  # noqa: E402
from look_tools import SHAPES  # noqa: E402
from metalarms import ARMS, DAGGER_OUT, METALS, SPEAR_OUT  # noqa: E402

KINDS = ("leaf", "dagger", "spear", "hammer", "axe", "bow")                                                       # in the order ArmKind has them


def rows(kind, bronze):
    r = SHAPES["sword" if kind == "broad" else kind, 3 if bronze else 2] if kind in ("broad", "axe", "bow") else ARMS[kind]; r = ["".join(q) for q in r]; above = (16 - len(r)) // 2
    return ["." * 16] * above + r + ["." * 16] * (16 - above - len(r))


TONES = "    static Pal %sArmTones() => new() { %s, { 's', \"#efe6d2\" } };"
out = ["// Written by tools/mockups/export_arms.py from tools/mockups/metalarms.py and chop.py: the weapons of copper and of bronze (decision 0196), in the letters of the owner's own tools. Never edited by hand. ToolArt.cs is the hub.", "", "namespace Game.Art;", "",
       "public static partial class ToolArt", "{", "    // The six kinds in copper, and then in bronze, in the order ArmKind has them.", "    static readonly string[][] ArmRows =", "    ["]
for bronze in (False, True):
    for k in KINDS: out += ["        [   // %s, of %s" % (k, "bronze" if bronze else "copper")] + ['            "%s",' % r for r in rows(k, bronze)] + ["        ],"]
out += ["    ];", "", "    // What a hand holds is bound in the colour of the cloth under the armour: red of bronze, brown leather of iron, blue of steel. (Copper's are the owner's own, as its pick has them. Iron and steel have the shapes of bronze.)", *[TONES % (m.capitalize(), ", ".join("{ '%s', \"%s\" }" % (k, c) for k, c in zip("dmlwproy", METALS[m].split()))) for m in ("bronze", "iron", "steel")], "", "    // A spear as it is thrust, from its side, pointing to the right.", "    static readonly string[] SpearOutRows =", "    ["] + ['        "%s",' % r for r in SPEAR_OUT] + ["    ];", "", "    // And a dagger.", "    static readonly string[] DaggerOutRows =", "    ["] + ['        "%s",' % r for r in DAGGER_OUT] + ["    ];", ""]
for head in ("hammer", "axe"):
    for way, name in (("front", "Toward"), ("back", "Away")):
        out += ["    static readonly string[][] %s%s =" % (head.capitalize(), name), "    ["]
        for over in chop.STROKE[way]: out += ["        ["] + ['            "%s",' % r for r in chop.rows(chop.pick(way, over, head))] + ["        ],"]
        out += ["    ];", ""]
out[-1] = "}"
open("src/Game.Client/Art/ToolArt.Arms.g.cs", "w", newline="\n").write("\n".join(out) + "\n")
