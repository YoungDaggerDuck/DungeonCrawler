# Writes what the places of people and of old things are furnished with (milestone 29, decision 0215) into src/Game.Client/Art/PropDrawings.g.cs: ObjectArt.Props.cs says which is which. Each script keeps a list, WRITTEN, of a name, what draws it and a word on it.
#
#   python3 -W ignore tools/mockups/export_props.py          (a script's pictures are kept in build/sculpt/props by what the script says, so that only what has changed is drawn again)

import hashlib
import importlib
import os
import pickle
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE)); SHELF = os.path.join(ROOT, "build", "sculpt", "props"); os.makedirs(SHELF, exist_ok=True)
FROM = ("nook", "campkit", "tents", "palisade", "gulp", "lake", "drowned", "boards", "trinketbits", "usefulbits", "leafwand", "stuckswords", "goblincamp", "lonelamps", "laidjaws")
BESIDE = {"laidjaws": ("foes/snapper.py", "foes/living.py", "goblincamp.py"), "lonelamps": ("foes/graves.py", "foes/kit4.py", "goblincamp.py"), "goblincamp": ("foes/huts.py", "foes/sunk.py", "foes/towers.py", "foes/kin.py", "foes/gob.py", "foes/goblins.py", "stoves.py", "tents.py", "palisade.py", "newplaces.py"), "stuckswords": ("sites.py", "swordart/s10.py", "swordart/s12.py", "swordart/lattice.py", "swordart/turn.py"), "usefulbits": ("usefuls.py", "trinkets.py", "sites.py", "newplaces.py", "smallplaces.py", "chests.py"), "nook": ("stoves.py",), "campkit": ("newplaces.py", "tavern_yard.py", "stoves.py"), "tents": ("newplaces.py", "stoves.py", "smallplaces.py", "solid.py"), "watchers": ("newplaces.py", "beds.py"), "gulp": ("newplaces.py", "chests.py", "smallplaces.py", "solid.py"), "palisade": ("newplaces.py", "stoves.py", "tents.py", "solid.py")}                                                    # what else a script draws with


def lit(s):
    if not getattr(s, "lit", np.zeros(1, bool)).any(): return s
    g = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); g.rgb[:], g.on[:] = s.rgb, s.lit; return s, g


def of(script):
    mark = hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in (script + ".py", "beds.py", "block.py", "kit.py", *BESIDE.get(script, ())))).hexdigest(); path = os.path.join(SHELF, script + ".pkl")
    if os.path.exists(path): m, kept = pickle.load(open(path, "rb")); return kept if m == mark else drawn(script, mark, path)
    return drawn(script, mark, path)


def drawn(script, mark, path):
    kept = [(name, [plain(s) for s in things()], note) for name, things, note in importlib.import_module(script).WRITTEN]; pickle.dump((mark, kept), open(path, "wb")); return kept


def plain(s):
    """A picture, and what of it shines, with nothing else hanging on it, so that it can be kept."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.rgb[:], o.on[:] = np.clip(np.round(np.asarray(s.rgb, float)), 0, 255), s.on; o.cast = o.glow = None; o.lit = np.array(getattr(s, "lit", np.zeros(s.on.shape, bool))); o.alpha = getattr(s, "alpha", None); return o


if __name__ == "__main__":
    text = ["// Written by tools/mockups/export_props.py from " + ", ".join(f + ".py" for f in FROM) + ". Never edited by hand: change those and run it again. ObjectArt.Props.cs says what each is.", "", "namespace Game.Art;", "", "static class PropDrawings", "{"]; n = 0
    for f in FROM:
        for name, things, note in of(f): text += many(name, [lit(s) for s in things], note); n += 1
    # And what comes from there in the bag: each script's HELD, one after another.
    held = [(n, f) for m in FROM for n, f in getattr(importlib.import_module(m), "HELD", [])]; from export_trinkets import trimmed
    text += many("Held", [trimmed(f()) for _, f in held], "In the bag: " + ", ".join(n for n, _ in held) + ".")
    while text[-1] == "": text.pop()
    open(os.path.join(ROOT, "src", "Game.Client", "Art", "PropDrawings.g.cs"), "w", newline="\n").write("\n".join(text + ["}"]) + "\n"); print(n, "kinds of things")
