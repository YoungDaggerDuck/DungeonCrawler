# Writes what is made at the jeweller's bench (jewels.py; decision 0205) into src/Game.Client/Art/JewelDrawings.g.cs: the ring of each of the seven gems in a band of each of the four metals, the charm of lodestone, and the compass with its needle pointing each of sixteen ways.
# ItemArt.Jewels.cs says which is which.
#
#   python3 -W ignore tools/mockups/export_jewels.py

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import jewels as J  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
GEMS = ("ruby", "topaz", "emerald", "aqua", "sapphire", "amethyst", "moon"); METALS = ("copper", "bronze", "iron", "steel")


def sheet(icon, least=41.0):
    """An icon with nothing near black in it: on the dark well of a slot that would be an outline."""
    p = np.asarray(icon.picture()); s = Sheet(p.shape[1], p.shape[0], 0, 0); s.on[:] = p[..., 3] > 127; rgb = p[..., :3].astype(float); light = rgb @ np.array([0.299, 0.587, 0.114]); low = s.on & (light < least)
    rgb[low] = np.clip(rgb[low] * (least / np.maximum(light[low], 1.0))[:, None], 0, 255); s.rgb[:] = np.round(rgb / 3) * 3; s.rgb[~s.on] = 0; s.rgb[:] = np.clip(s.rgb, 0, 255); return s


text = ["// Written by tools/mockups/export_jewels.py from jewels.py. Never edited by hand: change the script and run it again. ItemArt.Jewels.cs says what each is.", "", "namespace Game.Art;", "", "static class JewelDrawings", "{"]
text += many("Rings", [sheet(J.RINGS[g](m)) for g in GEMS for m in METALS], "The rings: ruby, topaz, emerald, aquamarine, sapphire, amethyst and moonstone, each in copper, bronze, iron and steel.")
text += many("Charm", [sheet(J.charm())], "A lodestone capped with copper, on a cord.")
text += many("Compass", [sheet(J.compass(2 * math.pi * k / 16)) for k in range(16)], "The compass, its needle a sixteenth of a round farther each time, from straight up and on clockwise.")
while text[-1] == "": text.pop()
open(os.path.join(ROOT, "src", "Game.Client", "Art", "JewelDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
