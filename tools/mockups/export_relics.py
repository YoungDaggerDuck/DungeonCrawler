#!/usr/bin/env python3
"""
Writes out the small things that the swords throw of which there is only one (decision 0238; relicbits.py) into src/Game.Client/Art/RelicDrawings.g.cs. The swords themselves are written out by export_swordart.py.

    python3 -W ignore tools/mockups/export_relics.py
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import relicbits as B  # noqa: E402
from export_temple import many  # noqa: E402

ART = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "src", "Game.Client", "Art")


def whole(q):
    for s in q if isinstance(q, tuple) else (q,): s.rgb = np.clip(np.round(np.asarray(s.rgb, float)), 0, 255).astype(int)
    return q


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_relics.py from relicbits.py. Never edited by hand: change that and run it again. RelicPictures.cs says what each is.", "", "namespace Game.Art;", "", "static class RelicDrawings", "{"]
    text += many("Fangs", [whole(B.fang(k)) for k in range(4)], "Teeth of rock.") + many("Feathers", [whole(B.FEATHER)], "A feather, its point to the right.") + many("Jellies", [whole(q) for q in B.JELLIES], "A lump of jelly: round, on its way up, and as it comes down.")
    text += many("Splinters", [whole(q) for q in B.SPLINTERS], "Splinters, their points to the right.") + many("Stars", [whole(q) for q in B.STARS], "A star, and as it twinkles.")
    while text[-1] == "": text.pop()
    open(os.path.join(ART, "RelicDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
