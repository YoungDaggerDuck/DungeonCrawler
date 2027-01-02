# Writes what the chests of the lands give (trinkets.py; decision 0211) into src/Game.Client/Art/TrinketDrawings.g.cs, as each lies in the bag. ItemArt.Found.cs says which is which.
#
#   python3 -W ignore tools/mockups/export_trinkets.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import trinkets as K  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); LEAST = 41.0


def trimmed(s):
    """Only what there is of it, and nothing in it near black: in the bag it lies on a dark well."""
    ys, xs = np.nonzero(s.on); o = Sheet(xs.max() - xs.min() + 1, ys.max() - ys.min() + 1, (xs.max() - xs.min() + 1) // 2, ys.max() - ys.min() + 1)
    o.on[:] = s.on[ys.min():ys.max() + 1, xs.min():xs.max() + 1]; rgb = np.asarray(s.rgb, float)[ys.min():ys.max() + 1, xs.min():xs.max() + 1]; light = rgb @ np.array([0.299, 0.587, 0.114]); low = o.on & (light < LEAST)
    rgb[low] = rgb[low] * (LEAST / np.maximum(light[low], 1.0))[:, None]; o.rgb[:] = np.clip(np.round(rgb), 0, 255).astype(int); return o


if __name__ == "__main__":
    K.SLOT = 18
    text = ["// Written by tools/mockups/export_trinkets.py from trinkets.py. Never edited by hand: change that and run it again. ItemArt.Found.cs says what each is.", "", "namespace Game.Art;", "", "static class TrinketDrawings", "{"]
    text += many("Held", [trimmed(f()) for _, _, f in K.GAME], "In the order of Content's Items.Found.cs.")
    while text[-1] == "": text.pop()
    open(os.path.join(ROOT, "src", "Game.Client", "Art", "TrinketDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n"); print(len(K.GAME), "of them")
