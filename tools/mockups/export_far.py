# Writes what grows and stands in the far lands (milestone 30) into src/Game.Client/Art/FarDrawings.g.cs: ObjectArt.Far.cs says which is which. Each land has a script in tools/mockups/far with a list, WRITTEN, of what there is of it.
#
#   python3 -W ignore tools/mockups/export_far.py

import importlib
import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); sys.path[:0] = [HERE, os.path.join(HERE, "far")]
import numpy as np  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

LANDS = [f for f in ("whitefell", "reedmere", "underglow", "isles", "rime") if os.path.exists(os.path.join(HERE, "far", f + ".py"))]


def lit(s):
    """What shines of it, as the exporter takes it: a second picture. And nothing of it is darker than what may be at an edge."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); rgb = np.asarray(s.rgb, float); deep = rgb @ np.array([.2126, .7152, .0722]); o.rgb[:] = np.clip(np.round(rgb * np.where(deep < 38, 38 / np.maximum(deep, 7), 1)[..., None]), 0, 255); o.on[:] = s.on
    if getattr(s, "alpha", None) is not None: o.rgb[:], o.alpha = rgb, s.alpha; return o               # (a shade)
    shines = getattr(s, "lit", None)
    if shines is None or not shines.any(): return o
    g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.rgb[:], g.on[:] = o.rgb, shines; return o, g


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_far.py from " + ", ".join("far/" + f + ".py" for f in LANDS) + ". Never edited by hand: change those and run it again. ObjectArt.Far.cs says what each is.", "", "namespace Game.Art;", "", "static class FarDrawings", "{"]; n = 0
    for f in LANDS:
        for name, things, note in importlib.import_module(f).WRITTEN: text += many(name, [lit(s) for s in things()], note); n += 1
    while text[-1] == "": text.pop()
    open(os.path.join(ROOT, "src", "Game.Client", "Art", "FarDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n"); print(n, "kinds of things")
