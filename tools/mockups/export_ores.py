# What the first metal needs (milestone 26, decisions 0187 to 0189), written out of the mock-ups the owner approved on 28 December 2026 (orelumps.py: "i like this version best, but maybe some more stone in there", "Love it!"; firstsmithy.py: "Love the direction and new drawing"):
#
#   src/Game.Client/Art/OreDrawings.g.cs      lumps of copper that have come up through the floor of stone, of loam, of ash and of earth, and of tin through rimstone's, in three sizes; what the floor round each does; where a star may stand on it
#   src/Game.Client/Art/SmithyDrawings.g.cs   the furnace, cold and through its fire, which comes round; the anvil, and with something hot on it; bars, and the two of them as they are carried
#
# What is broken in the floor round a lump is written as letters for so much dark or light over whatever floor it lies on (ObjectArt.Ores.cs).
#
#   python3 -W ignore tools/mockups/export_ores.py [ores] [smithy] [sheet=out.png]

import os
import sys

_ASKED = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import carve as K  # noqa: E402
import firstsmithy as FS  # noqa: E402
import orelumps as U  # noqa: E402
import lumps as V  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet  # noqa: E402
from tavern_looks import R  # noqa: E402

WAY = os.environ.get("LUMPS", "")                                                                            # (a try: lumps.py's clear, boulder or heap)
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HEAD = "// Written by tools/mockups/export_ores.py from the mock-ups the owner approved (28 December 2026). Never edited by hand: change the\n// script and run it again. %s says what each is."
SHOWN = []


def fewer(s, steps=3, keep=None):
    """The same with its colours drawn together to the nearest of so many levels, so that there is a letter for each."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on if keep is None else s.on & keep; o.rgb[:] = np.clip(np.round(s.rgb / steps) * steps, 0, 255); return o


def floor_of(g):
    """What the floor round a lump does: so many twentieths darker, or lighter, as blue on black and on yellow (Relief)."""
    xs, ys = [x for x, _ in g], [y for _, y in g]; x0, y0 = min(xs), min(ys); s = Sheet(max(xs) - x0 + 1, max(ys) - y0 + 1, -x0, -y0)
    for (x, y), k in g.items():
        n = int(round(abs(k - 1) * 20))
        if n: s.on[y - y0, x - x0] = True; s.rgb[y - y0, x - x0] = (0, 0, n) if k < 1 else (255, 255, n)
    return s


def ores():
    q, stars = {}, {}
    for (name, rock, metal, what) in (("Stone", "stone", "copper", "Copper through stone"), ("Moss", "moss", "copper", "Copper through loam"), ("Basalt", "basalt", "copper", "Copper through ash"), ("Rimstone", "rimstone", "tin", "Tin through rimstone"), ("Earth", "earth", "copper", "Copper through home's earth")):
        for (size, n, how) in ((0, len(U.SMALLS), "small"), (1, len(U.TILES), "middling"), (2, len(U.GREATS), "great")):
            got = [(V.made(rock, metal, size, k, WAY) if WAY else U.made(rock, metal, size, k)) for k in range(n)]; key = name + how.capitalize(); q[key] = ([fewer(s) for (s, _) in got], "%s, %s." % (what, how)); stars[key] = [FS.points(s, 3) for (s, _) in got]
            if name in ("Stone", "Rimstone"): q[("Copper" if metal == "copper" else "Tin") + how.capitalize() + "Floor"] = ([floor_of(g) for (_, g) in got], "And what the floor does round it.")
    text = [HEAD % "ObjectArt.Ores.cs", "", "namespace Game.Art;", "", "static class OreDrawings", "{"]
    for (n, (items, note)) in q.items(): text += many(n, items, note)
    text += ["    // Where a star may stand on each, from its foot (WorldRenderer.Ores.cs)."]
    for (n, lists) in stars.items(): text += ["    public static readonly (int X, int Y)[][] %sStars = [%s];" % (n, ", ".join("[%s]" % ", ".join("(%d, %d)" % p for p in one) for one in lists))]
    with open(os.environ.get("INTO") or os.path.join(ROOT, "src", "Game.Client", "Art", "OreDrawings.g.cs"), "w") as f: f.write("\n".join(text).rstrip() + "\n}\n")
    SHOWN.append(("ores", q))


def lit_part(s, of):
    """What of a carved thing shines: the stuffs named."""
    return fewer(s, keep=np.isin(s.kind, [s.names.index(n) for n in of if n in s.names]))


def smaller(make, big):
    """The same thing carved so much smaller, for the bag."""
    old = K.Frame.__init__
    def small(self, at=(0, 0, 0), axes=None, within=None, big_=big): old(self, at, axes, within, big_)
    K.Frame.__init__ = small
    try: return make()
    finally: K.Frame.__init__ = old


# (No tone as near black as an outline would be: a bar is all edge at this size.)
STUFF = dict(copper=R("4c221f", "6e3127", "9c4a31", "c86d42", "e99a62", "ffcf9c", "fff3da"), bronze=R("463022", "5a3a22", *("%02x%02x%02x" % tuple(int(v) for v in c) for c in np.asarray(FS.BRONZE)[2:])), tin=R("333a52", "586683", "8a9ab6", "bac9dc", "dfe9f3", "f7fbff", "ffffff"))


def bar(metal):
    """An ingot as it comes out of the mould, for the bag: broad below, narrower above, a hollow pressed in its upper side."""
    c = K.Carve(); long, wide, high = 7.0, 3.7, 3.6; f = K.Frame((0, -4.6, 0), K.turn(-26, 0, 0)); c.group(f, k=0.2)
    c.box((0, 0, high * 0.28), (long, wide, high * 0.28), metal, 0.3, tone=0.1).box((0, 0, high * 0.74), (long - 1.0, wide - 0.9, high * 0.28), metal, 0.3, tone=lambda p, n, along: np.where(n[:, 2] > 0.75, 0.15, 0.1))
    c.box((0, 0, high * 1.02), (long - 2.6, wide - 2.0, 0.9), metal, 0.15, op=K.CUT, k=0.05, tone=-1.4); return K.seen(c, STUFF, 22, 16, 6, 12, warm=0.0)


def smithy():
    n = 24; fire = [FS.furnace(k / n) for k in range(n)]; work = [FS.anvil(hot=1, t=k / 8) for k in range(8)]
    q = dict(Furnace=([fewer(FS.furnace(lit=False))], "The furnace, cold."), FurnaceLit=([(fewer(s), lit_part(s, ("molten", "ember"))) for s in fire], "And through its fire, a turn of two seconds that ends where it began."),
             Anvil=([fewer(FS.anvil())], "The anvil."), AnvilLit=([(fewer(s), lit_part(s, ("molten",))) for s in work], "With something hot on it."),
             FurnaceHeld=([fewer(smaller(lambda: FS.furnace(lit=False), 0.62))], "The furnace in the bag."), AnvilHeld=([fewer(smaller(FS.anvil, 0.74))], "The anvil in the bag."),
             Bars=([fewer(bar(m)) for m in ("copper", "bronze")], "A bar of copper, and one of bronze."))
    text = [HEAD % "ObjectArt.Ores.cs", "", "namespace Game.Art;", "", "static class SmithyDrawings", "{"]
    for (n, (items, note)) in q.items(): text += many(n, items, note)
    with open(os.path.join(ROOT, "src", "Game.Client", "Art", "SmithyDrawings.g.cs"), "w") as f: f.write("\n".join(text).rstrip() + "\n}\n")
    SHOWN.append(("smithy", q))


def sheet(path):
    from PIL import Image
    im = np.zeros((900, 640, 3), np.float32); im[:] = (92, 90, 112); y = 6
    for (_, q) in SHOWN:
        for (n, (items, _)) in q.items():
            if n.endswith("Floor"): continue
            x, tall = 6, 0
            for it in items[:12]:
                s = it[0] if isinstance(it, tuple) else it; ys, xs = np.nonzero(s.on); w, h = xs.max() - xs.min() + 1, ys.max() - ys.min() + 1
                if x + w > 630: break
                im[y + ys - ys.min(), x + xs - xs.min()] = s.rgb[ys, xs]; x += w + 8; tall = max(tall, h)
            y += tall + 6
    Image.fromarray(im[:y].astype(np.uint8)).resize((640 * 2, y * 2), 0).save(path)


if __name__ == "__main__":
    asked = [a for a in _ASKED if "=" not in a]; out = dict(a.split("=") for a in _ASKED if "=" in a)
    for (name, make) in (("ores", ores), ("smithy", smithy)):
        if not asked or name in asked: make()
    if "sheet" in out: sheet(out["sheet"])
