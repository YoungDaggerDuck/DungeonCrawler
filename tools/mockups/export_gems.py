# Writes what is carved into the fronts of rock (decision 0203), each picture with the piece of rock broken out round it, its foot the middle of the block's foot; TerrainPainter.Carved.cs lays them:
#
#   src/Game.Client/Art/Terrain/GemPictures.g.cs    the gems of deeprock (gemrock.py): of each of the seven four pictures of a few small ones and two of one cluster
#   src/Game.Client/Art/Terrain/OrePictures.g.cs    coal, iron and lodestone (orewall.py): six of each
#
#   python3 -W ignore tools/mockups/export_gems.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import gemrock as G  # noqa: E402
import orewall as W  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))


def sheet(rgb, who, oy):
    s = Sheet(rgb.shape[1], rgb.shape[0], 16, oy); s.on[:] = who >= 2; s.rgb[:] = np.clip(rgb, 0, 255).astype(int); return s


text = ["// Written by tools/mockups/export_gems.py from gemrock.py, as the owner approved them (29 December 2026). Never edited by hand: change the\n// script and run it again. TerrainPainter.Carved.cs says what each is.", "", "namespace Game.Art.Terrain;", "", "static class GemPictures", "{"]
for g in G.KINDS: text += many(g.capitalize(), [sheet(*G.drawn(*q)) for q in G.ALL[g]], "%s: four of a few small ones, two of a cluster." % g.capitalize())
text += ["    // The seven in the order of Gems.", "    public static readonly Drawing[][] All = [%s];" % ", ".join(g.capitalize() for g in G.KINDS), "",
         "    // Their colours from dark to light, a row to each.", "    public static readonly string[] Tones =", "    ["] + ['        "%s",' % " ".join("#%02x%02x%02x" % tuple(int(v) for v in c) for c in G.GEM[g]) for g in G.KINDS] + ["    ];", "}"]
open(os.path.join(ROOT, "src", "Game.Client", "Art", "Terrain", "GemPictures.g.cs"), "w", newline="\n").write("\n".join(text) + "\n")

text = ["// Written by tools/mockups/export_gems.py from orewall.py. Never edited by hand: change the script and run it again. TerrainPainter.Carved.cs says what each is.", "", "namespace Game.Art.Terrain;", "", "static class OrePictures", "{"]
for kind in W.MADE: text += many(kind.capitalize(), [sheet(*W.picture(kind, k)) for k in range(6)], "%s, in %s: six." % (dict(coal="Coal", iron="Iron", lode="Lodestone")[kind], W.LIES[kind]))
while text[-1] == "": text.pop()
open(os.path.join(ROOT, "src", "Game.Client", "Art", "Terrain", "OrePictures.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
