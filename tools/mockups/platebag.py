# Armour of plain metal as it lies in the bag (decision 0196): a helmet as it is worn, by itself, from the sculpture (plate.py); a breastplate and leggings laid out, a pixel at a time, for worn they are mostly arms and by themselves look like a loaf.
#
#   python3 -W ignore tools/mockups/platebag.py out.png       a look at them, all four metals
#   python3 -W ignore tools/mockups/platebag.py --export      src/Game.Client/Art/ItemArt.Metal.g.cs, of the metals the game has

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import plate as P  # noqa: E402

E, L, S = P.E, P.L, P.S; ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); L.S.SHELF = S.SHELF = os.path.join(ROOT, "build", "sculpt", "seen"); SLOT = 16
IN_THE_GAME = ("copper", "bronze")
# A digit is a tone of the metal, dark to light; C c k the cloth under it, light to dark; B b a belt; y its buckle.
CHEST = [".....CkkkkC.....", "..554.CkkC.433..", ".56645.CC.54432.", "5665366554424321", "5554266554324321", "4443255544323221", ".332.444332.221.", ".....355432.....", ".....444331.....", "....BbbyybBB....", "................", "................", "................", "................"]
UNDER = dict(copper=["....CCcccckk....", "....CCcccckk....", "...CCCccccckk...", "...ccckkkkkkk..."], bronze=["....54C54C43....", "....54C54C43....", "...543C43c321...", "...332k32k211..."], iron=["....55454433....", "....55454432....", "...5543.43321...", "...3322.32211..."], steel=["....66565543....", "....66565543....", "...6654.55432...", "...4433.43221..."])
LEGS = ["...Bbbbbbbbbb...", "..CCCcccccccck..", "..CCCcckkccckk..", ".455543..444332.", ".455543..444332.", ".344432..333221.", "..46653..35542..", "..55543..44431..", "..33321..22211..", ".456543..345432.", ".456543..345432.", "..45643..34532..", "..34532..23421..", ".456654..345543.", ".455543..444432.", "..3332....2221.."]          # straight from the front (the owner, 29 December 2026: "Can leg piece icons be more front view?")


def helmet(m):
    """As large as fits."""
    for size in np.arange(1.2, 0.4, -0.02):
        E.BUILD.update(size=float(size), big=1.0, wide=1.0, deep=1.0, thin=1.0, arms=0.0, goggles=0.0); o, dress = E.explorer("front", L.Pose(), head=P.CHOSEN[m]); o.hold(); s = o.s; keep = [k for k, r in enumerate(s.rounds) if s.parts[int(r[1])] == "hat"]; s.rounds, s.what = [s.rounds[k] for k in keep], [s.what[k] for k in keep]; o.marks = []; o.hold = lambda: None
        im = dict(o.draw(dress)); r, c = zip(*im); h, w = max(r) - min(r) + 1, max(c) - min(c) + 1
        if h <= SLOT - 1 and w <= SLOT - 1: return {(y - min(r) + (SLOT - h + 1) // 2, x - min(c) + (SLOT - w) // 2): tuple(int(q) for q in v) for (y, x), v in im.items()}


def laid(rows, m):
    metal, cloth, strap = np.asarray(E.DRESS[m]), np.asarray(E.DRESS[P.CLOTH[m]]), np.asarray(E.DRESS["strap"]); of = {str(k): metal[k] for k in range(7)}; of.update(C=cloth[4], c=cloth[3], k=cloth[1], b=strap[3], B=strap[1], y=np.asarray(E.DRESS["brass"])[5] if m in ("iron", "steel") else metal[6])
    return {(y, x): tuple(int(q) for q in of[ch]) for y, row in enumerate(rows) for x, ch in enumerate(row) if ch != "."}


def pieces(m): return (("Helmet", helmet(m)), ("Breastplate", laid(CHEST[:10] + UNDER[m], m)), ("Leggings", laid(LEGS, m)))


if __name__ == "__main__":
    if sys.argv[1] == "--export":
        letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
        out = ["// Written by tools/mockups/platebag.py: armour of plain metal as it lies in the bag (decision 0196). Never edited by hand. ItemArt.cs is the hub.", "", "using Engine.Graphics;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]
        for m in IN_THE_GAME:
            for name, im in pieces(m):
                tones = sorted(set(im.values()), key=sum); at = {t: letters[k] for k, t in enumerate(tones)}
                out += ["    internal static PixelCanvas %s%s() => Sprites.Sprite(" % (m.capitalize(), name), "    ["] + ['        "%s",' % "".join(at[im[r, c]] if (r, c) in im else "." for c in range(SLOT)) for r in range(SLOT)] + ["    ], new Pal { %s });" % ", ".join("{ '%s', \"#%02x%02x%02x\" }" % (at[t], *t) for t in tones), ""]
        out[-1] = "}"; open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Metal.g.cs"), "w", newline="\n").write("\n".join(out) + "\n"); sys.exit()
    from PIL import Image
    k = 18; d = np.zeros((4 * (SLOT + 4) + 4, 3 * (SLOT + 4) + 4, 3), np.uint8); d[:] = (40, 37, 56)
    for j, m in enumerate(P.METALS):
        for i, (_, im) in enumerate(pieces(m)):
            y0, x0 = 4 + j * (SLOT + 4), 4 + i * (SLOT + 4); d[y0:y0 + SLOT, x0:x0 + SLOT] = (62, 58, 84)
            for (r, c), v in im.items(): d[y0 + r, x0 + c] = v
    Image.fromarray(d).resize((d.shape[1] * k, d.shape[0] * k), 0).save(sys.argv[1])
