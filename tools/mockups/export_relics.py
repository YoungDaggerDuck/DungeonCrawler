#!/usr/bin/env python3
"""
Writes out the swords there is only one of (decision 0238): how the bag shows them (bagswords.py) and the small things they throw (relicbits.py) into src/Game.Client/Art/RelicDrawings.g.cs, and what each is as a solid thing (blades.py, relics.py) into SwordModels.g.cs, which SolidSword.cs lights and turns in the game.

    python3 -W ignore tools/mockups/export_relics.py
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import bagswords as G  # noqa: E402
import relicbits as B  # noqa: E402
import relics as R  # noqa: E402
from blades import SLOPES, TURNS, coded  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

ART = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "src", "Game.Client", "Art"); LEAST = 41.0


def lighter(rgb, on):
    """Nothing near black: in the bag it lies on a dark well, and in the hand before a dark cave."""
    light = rgb @ np.array([0.299, 0.587, 0.114]); low = on & (light < LEAST); rgb[low] = rgb[low] * (LEAST / np.maximum(light[low], 1.0))[:, None]; return np.clip(np.round(rgb), 0, 255).astype(int)


def held(p):
    q = p.rgba(); s = Sheet(G.SIDE, G.SIDE, 9, 9); s.on[:] = q[..., 3] > 0; s.rgb[:] = lighter(q[..., :3].astype(float), s.on); return s


def whole(q):
    for s in q if isinstance(q, tuple) else (q,): s.rgb = np.clip(np.round(np.asarray(s.rgb, float)), 0, 255).astype(int)
    return q


def model(name, say, s):
    """One written out: its stuffs, six tones each and a * for what gives light, and its rows, from the end of the handle to the point, each as runs: how many, of what, and which way it faces."""
    c = coded(s); rows = []; stuffs = []
    for r, g in zip(s.ramps, s.glows):
        q = lighter(np.array(r, float).reshape(1, -1, 3), np.ones((1, len(r)), bool))[0]; stuffs.append(" ".join("%02x%02x%02x" % tuple(v) for v in q) + ("*" if g else ""))
    for i in range(s.stuff.shape[0]):
        row = [(int(s.stuff[i, j]), int(c[i, j]) if s.stuff[i, j] >= 0 else 0) for j in range(s.stuff.shape[1])]; text, j = "", 0
        while j < len(row):
            k = j
            while k < len(row) and row[k] == row[j]: k += 1
            if row[j][0] < 0: text += "" if k == len(row) else chr(34 + k - j) + "."
            else: text += chr(34 + k - j) + chr(97 + row[j][0]) + chr(35 + row[j][1])
            j = k
        rows.append(text or "-")
    return ["    /// <summary>%s</summary>" % say, '    public static readonly SolidSword %s = new(%g, %g, %g, %d, "%s", """' % (name, s.long, s.hold, s.guard, s.wide, "|".join(stuffs))] + rows + ['""");', ""]


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_relics.py from bagswords.py and relicbits.py. Never edited by hand: change those and run it again. RelicArt.cs says what each is.", "", "namespace Game.Art;", "", "static class RelicDrawings", "{"]
    text += many("Held", [held(f()) for _, f in G.ALL], "As the bag shows them.")
    text += many("Fangs", [whole(B.fang(k)) for k in range(4)], "Teeth of rock.") + many("Feathers", [whole(B.FEATHER)], "A feather, its point to the right.") + many("Jellies", [whole(q) for q in B.JELLIES], "A lump of jelly: round, on its way up, and as it comes down.")
    text += many("Splinters", [whole(q) for q in B.SPLINTERS], "Splinters, their points to the right.") + many("Stars", [whole(q) for q in B.STARS], "A star, and as it twinkles.")
    while text[-1] == "": text.pop()
    open(os.path.join(ART, "RelicDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n")
    out = ["// Written by tools/mockups/export_relics.py from blades.py and relics.py. Never edited by hand: change those and run it again. SolidSword.cs says how it is read, lit and turned.", "", "namespace Game.Art;", "", "static class SwordModels", "{",
           "    /// <summary>How steeply what is not flat leans, a step each (slopes), and in how many directions.</summary>", "    public static readonly double[] Slopes = [%s];" % ", ".join("%g" % v for v in SLOPES[1:]), "", "    public const int Turns = %d;" % TURNS, ""]
    names = []
    for say, f in R.ALL: n = "".join(w[0].upper() + w[1:] for w in say.replace("'s", "s").split()); names.append(n); out += model(n, say + ".", f())
    out += ["    public static readonly SolidSword[] Relics = [%s];" % ", ".join(names), "}"]
    open(os.path.join(ART, "SwordModels.g.cs"), "w", newline="\n").write("\n".join(out) + "\n"); print(len(names), "of them", sum(len(v) for v in out), "letters")
