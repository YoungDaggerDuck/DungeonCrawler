# Writes the swords, daggers and spears of swords.py into the game (decision 0237): letters in src/Game.Client/Art/ToolArt.Swords.g.cs, and the tones they stand for. The owner chose the swords (30 December: "For the regular ore swords, I
# think E works well"); daggers and spears are of the same make. Those two are struck straight out, so each is there from its side as well.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/export_swords.py

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import swords as S  # noqa: E402

# From its side, pointing to the right: a dagger in a hand that is round its handle, a spear in one that is round its bound part.
DAGGER_OUT = [
    ".....y...........",
    "....yowwwwww.....",
    "gyoyogllllllwww..",
    "ropropgmmmmmmmlw.",
    "....orkkkkkk.....",
    ".....r...........",
]
SPEAR_OUT = [
    "....................y.........",
    "...................yogwwww....",
    "lwoooooooyoyoyoooooooogllllww.",
    "kmppppppprorororppppppgmmmmmlw",
    "...................orokkkk....",
    "....................r.........",
]


def rows(p): return ["".join(p.at.get((x, y), ".") for x in range(S.SIDE)) for y in range(S.SIDE)]


def hexed(c): return "#" + "".join("%02x" % int(round(float(v))) for v in c)


def table(name, said, pics):
    out = ["    // %s" % said, "    static readonly string[][] %s =" % name, "    ["]
    for what, p in pics: out += ["        [   // of %s" % what] + ['            "%s",' % r for r in rows(p)] + ["        ],"]
    return out + ["    ];", ""]


def flat(name, said, of): return ["    // %s" % said, "    static readonly string[] %s =" % name, "    ["] + ['        "%s",' % r for r in of] + ["    ];", ""]


stuffs = list(S.STUFFS); metals = stuffs[2:]
out = ["// Written by tools/mockups/export_swords.py from tools/mockups/swords.py: the swords the owner chose, and daggers and spears of the same make (decision 0237). Never edited by hand. ToolArt.cs is the hub.", "", "namespace Game.Art;", "", "public static partial class ToolArt", "{"]
out += table("SwordRows", "Of wood and of stone, and then of each metal in the order Metal has them.", [(s, S.five(s)) for s in stuffs])
out += table("DaggerRows", "Of each metal.", [(s, S.dagger(s)) for s in metals]) + table("SpearRows", "Of each metal.", [(s, S.spear(s)) for s in metals])
out += flat("DaggerOutRows", "A dagger from its side, as it is thrust.", DAGGER_OUT) + flat("SpearOutRows", "And a spear.", SPEAR_OUT)
out += ["    // The tones of each stuff: a blade from its dark edge to its light one, what the hand holds, and the stone in the guard.", "    static readonly string[][] SwordTones =", "    ["]
for s in stuffs: c = S.tones(s); out += ["        [%s],   // %s" % (", ".join('"%s%s"' % (k, hexed(v)) for k, v in c.items()), s)]
out += ["    ];", "}"]
open("src/Game.Client/Art/ToolArt.Swords.g.cs", "w", newline="\n").write("\n".join(out) + "\n"); print(len(out), "lines")
