# Writes what a home is furnished with (chests.py, logos.py, beds.py; decisions 0207 and 0209) and what one leaves where one falls (home.pack; decision 0210) into src/Game.Client/Art/HomeDrawings.g.cs: each chest shut, its lid on the way up and up, and as it lies in the bag; the logos one may have laid into a lid; the beds; and the rucksack. ObjectArt.Home.cs says which is which.
#
#   python3 -W ignore tools/mockups/export_home.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import beds as B  # noqa: E402
import chests as C  # noqa: E402
import found as F  # noqa: E402
import home as H  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402
from logos import LOGOS, ORDER, TONES  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def inked(s, least=41.0):
    """Nothing near black in it: in the bag it lies on a dark well."""
    rgb = np.asarray(s.rgb, float); light = rgb @ np.array([0.299, 0.587, 0.114]); low = s.on & (light < least); s.rgb[low] = np.clip(np.round(rgb[low] * (least / np.maximum(light[low], 1.0))[:, None]), 0, 255); return s


used = sorted({c for n in ORDER for r in LOGOS[n] for c in r} - {"."}); rows = [C.logo_rows(q) for q in (0.0, *C.TURNS[:2])]
text = ["// Written by tools/mockups/export_home.py from chests.py, logos.py, beds.py and home.py. Never edited by hand: change those and run it again. ObjectArt.Home.cs says what each is.", "", "namespace Game.Art;", "", "static class HomeDrawings", "{"]
LANDS = [k for k in F.KINDS if k != "oak"]; EVERY = list(C.KINDS.values()) + [F.KINDS[k] for k in LANDS]                 # those one makes, and those one finds out in the lands and takes home (decision 0212)
def lit(s): g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.rgb[:], g.on[:] = s.rgb, s.lit; return (s, g) if s.lit.any() else s
text += many("Chests", [C.chest(turn=q, **kind) for kind in C.KINDS.values() for q in (0.0, *C.TURNS)] + [lit(F.chest(k, turn=q, locked=False)) for k in LANDS for q in (0.0, *C.TURNS)], "The chests in the order of HomeChests, five pictures each: shut, and its lid a quarter, half, three quarters and all the way up.")
text += many("ChestsHeld", [inked(C.chest(small=True, **kind)) for kind in C.KINDS.values()] + [inked(F.chest(k, small=True)) for k in LANDS], "The same in the bag.")
text += many("ChestsSealed", [lit(F.chest(k, **a)) for k, a in F.SEALED], "How one is shut that nobody has opened, in the order of FoundChests.")
text += many("Beds", [f() for f in B.BEDS.values()], "The beds in the order of Beds: the middle of its foot is where its two tiles meet, but for the last, which is a tile broad.")
text += many("BedsSlept", [f(who) for f in B.BEDS.values() for who in (1, 2)], "The same with somebody in them, two of each: as they have breathed out, and in.")
text += many("BedsHeld", [inked(f()) for f in B.HELD.values()], "The same in the bag.")
fell = H.pack(); text += many("Packs", [(fell, fell.glow)], "What one leaves where one falls, and the light in its lantern.")
hexes = lambda r: "[%s]" % ", ".join('"#%02x%02x%02x"' % tuple(int(q) for q in c) for c in r)
text += ["    /// <summary>The wood of each, and what it is bound with, dark to light: its window is of the same.</summary>", "    public static readonly string[][] Woods = [%s];" % ", ".join(hexes(k["tones"]) for k in EVERY), "    public static readonly string[][] Bands = [%s];" % ", ".join(hexes(k.get("bands", C.IRON)) for k in EVERY), ""]
text += ["    /// <summary>The logos, in the order of Content's Logos, and what they are called there; a letter is a tone, a dot nothing.</summary>", "    public static readonly string[] LogoNames = [%s];" % ", ".join('"%s"' % n for n in ORDER), "    public static readonly string[][] Logos =", "    ["]
text += ["        [%s]," % ", ".join('"%s"' % r for r in LOGOS[n]) for n in ORDER] + ["    ];", '    public const string LogoLetters = "%s";' % "".join(used), "    public static readonly string[] LogoTones = [%s];" % ", ".join('"%s"' % TONES[c] for c in used), ""]
text += ["    /// <summary>Where a logo is seen on a lid that is shut, a quarter up and half: how many rows up from its foot the first of them is, and for that row and each under it which of the twelve rows a logo has room in is seen there, -1 for none.</summary>",
         "    public static readonly int[] LogoUp = [%s];" % ", ".join(str(r[0]) for r in rows), "    public static readonly int[][] LogoRows = [%s];" % ", ".join("[%s]" % ", ".join(map(str, r[1])) for r in rows)]
open(os.path.join(ROOT, "src", "Game.Client", "Art", "HomeDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")

# The chest with legs (decision 0212): four ways of eight each, standing, the six steps of its run, and out of breath with its lid up; and two of it getting up, toward us. Its lid claps as it runs. LeggedArt.cs says which is which.
CLAPS = (0, 1, 1, 0, 1, 1)
text = ["// Written by tools/mockups/export_home.py from found.py. Never edited by hand: change that and run it again. LeggedArt.cs says what each is.", "", "namespace Game.Art;", "", "static class LeggedDrawings", "{"]
text += many("Runs", [s for w in range(4) for s in [F.legged(w)] + [F.legged(w, k, CLAPS[k]) for k in range(6)] + [F.legged(w, None, 2)]], "Toward us, to the east, away and to the west.")
text += many("Rises", [F.legged(0, None, 0, 0.4), F.legged(0, None, 1, 0.8)], "It gets up.")
while text[-1] == "": text.pop()
open(os.path.join(ROOT, "src", "Game.Client", "Art", "LeggedDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
