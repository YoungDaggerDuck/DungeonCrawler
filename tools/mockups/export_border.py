# What stands in the silver meadow and at the warm lagoon (decisions 0175 and 0176), written out of the mock-up the owner approved on 27 December 2026 (borderland2.py, silverbloom.py: "Like where we landed for silver and lagoon"):
#
#   src/Game.Client/Art/BorderDrawings.g.cs    the ember tree, and what has fallen from it; the low flower, warm and cold, and its leaves once it is picked; black boulders, bare and with moss over them, on the ground and with their foot in the water; and the great stone of an island
#
#   tools/check.sh --plain StageShots.ThingsMockUpsStandAmong && python3 -W ignore tools/mockups/export_border.py [sheet.png]      (some two minutes)

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import borderland2 as B  # noqa: E402
import garden as G  # noqa: E402
import silverbloom as SB  # noqa: E402
from brush import shifted  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet, h  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HEAD = "// Written by tools/mockups/export_border.py from the mock-up the owner approved (27 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.Borders.cs says what each is."
F = np.float32


def fewer(s, steps=4):
    """The same with its colours drawn together to the nearest of so many levels, so that there is a letter for each."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = np.clip(np.round(s.rgb / steps) * steps, 0, 255); return o


def fallen(seed):
    """What has fallen from the tree: flecks of ember, thick about its foot and thinner outward, in an oval. Its foot is the tree's."""
    W, H = 148, 104; s = Sheet(W, H, W // 2, H // 2 + 4)
    for y in range(H):
        for x in range(0, W, 2):
            X, Y = x - s.ox, y - s.oy; far = np.hypot(X / 1.15, (Y + 4) * 1.35)
            if h(x, y, 703 + seed) >= 0.16 * np.clip(1.05 - far / 64.0, 0, 1) ** 1.3: continue
            c = B.tones(B.EMBER, np.full((1, 1), 2.6 + 3.2 * h(x, y, 704 + seed)))[0, 0]; s.on[y, x:x + 2] = True; s.rgb[y, x:x + 2] = c
    return s


def alight(s):
    """
    What burns of it as the owner saw it and approved it, in the tree's own light: that lifted its leaves above their own tones, toward yellow. Light in the game only ever takes away, so they are painted so.
    """
    if s is None: return None
    r, g, b = (s.rgb[..., k] for k in range(3)); hot = s.on & (r > b + 40) & (r > 96); s.rgb[hot] = np.minimum(s.rgb[hot] * np.array([1.10, 1.26, 1.14], F), 255); return s


def rosette(big, seed):
    """The leaves of the flower alone, as they are once it is picked: low, silver, open to the middle, with the end of its stalk in it."""
    g = SB.Silver(48, 46, 14)
    for k in range(6): g.petal(k * 1.047 + 0.5 + seed, 10.5 * big, 4.6 * big, 0.45, -0.5, shape="spear", fold=0.45, pal=0, light=-0.8 + 0.4 * (k % 2), rib=0.7, inner=2 * big)
    g.stalk([(0, 0, 0), (0, 0, 2.2)], 1.1 * big, 0, 1.4); return g.drawn(SB.LEAF)


def sunk(s):
    """A stone that stands in the water: its foot rounded off, the lowest of it under water and the row over that wet."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; ys, xs = np.nonzero(s.on); low, mid, half = ys.max(), (xs.min() + xs.max()) / 2, (xs.max() - xs.min() + 1) / 2; yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]; o.on &= low - yy + 0.5 >= 6.0 * np.abs((xx - mid) / half) ** 2.6
    foot = np.where(o.on, yy, -99).max(0); d = foot[xx] - yy; q = o.on & (d < 2); o.rgb[q] = o.rgb[q] * 0.42 + np.array([64, 140, 156], F) * 0.58; q = o.on & (d >= 2) & (d < 4); o.rgb[q] = o.rgb[q] * 0.66; return o


def together(parts):
    """Several pictures as one, the farther laid first: (picture, across, down) from the foot of them all; each shades the one behind it at its edge."""
    o = Sheet(96, 96, 48, 80)
    for (s, x, y) in sorted(parts, key=lambda q: q[2]):
        a, b = np.nonzero(s.on); a_, b_ = a - s.oy + o.oy + y, b - s.ox + o.ox + x; here = np.zeros_like(o.on); here[a_, b_] = True; e = o.on & ~here & (shifted(here, 0, -1) | shifted(here, 1, 0) | shifted(here, -1, 0)); o.rgb[e] = o.rgb[e] * 0.72; o.on[a_, b_] = True; o.rgb[a_, b_] = s.rgb[a, b]
    return o


def stones():
    rocks = [B.sprite("sprites/strand-boulder-%d.*.png" % k) for k in range(7)] + [B.sprite("sprites/sea-rock-%d.*.png" % k) for k in (3, 7)]; bare = [B.tinted(q, B.LAVA) for q in rocks]; return bare, [B.mossed(q, 3 * k + 5) for k, q in enumerate(bare)]


def isles():
    bare, _ = stones(); out = []
    for (seed, r, high, second, small, x2) in ((9, 14.0, 20, 4, 2, 17), (14, 13.0, 17, 22, 5, -17), (31, 14.0, 23, 7, 0, 16)):
        big = B.mossed(B.tinted(G.stone(seed, r, high, False), B.LAVA), 4 + seed, 0.52); low = B.mossed(B.tinted(G.stone(second, 7.5, 8, False), B.LAVA), 6 + seed); out.append(together([(big, -3 if x2 > 0 else 3, -5), (low, x2 // 2 + (4 if x2 > 0 else -4), -1)]))
    return out


def main():
    looks = ((1.0, 0.3, 0.74, 0), (1.0, 0.6, 0.64, 1), (0.55, 0.2, 0.70, 2), (0.80, 0.4, 0.58, 4), (1.0, 0.8, 0.70, 3), (0.0, 0.4, 0.68, 3)); warm = [SB.emberheart(*q) for q in looks]; cold = [SB.emberheart(*q, heart=SB.MOON, petal=SB.PALE) for q in looks]; trees = [tuple(alight(q) for q in B.ember_tree(k)) for k in range(3)]; bare, mossy = stones()
    lists = (("Trees", trees, "The ember tree, and what of it shines."), ("Fallen", [alight(fallen(k)) for k in range(3)], "What has fallen from it."), ("Warm", [(q, q.shine) for q in warm], "The low flower with an ember in it: open, half open, and one shut."),
             ("Cold", [(q, q.shine) for q in cold], "The same with a cold light in it."), ("Leaves", [rosette(b, k) for (b, k) in ((0.70, 0), (0.62, 1), (0.74, 2))], "Its leaves once it is picked."), ("Bare", [fewer(q) for q in bare], "Black boulders."), ("Mossy", [fewer(q) for q in mossy], "The same with moss over them."),
             ("BareSunk", [fewer(sunk(q)) for q in bare], "And with their foot in the water."), ("MossySunk", [fewer(sunk(q)) for q in mossy], "With moss over them, and their foot in the water."), ("Isles", [fewer(q) for q in isles()], "The great stone of an island, over two tiles, a smaller one against it."))
    out = [HEAD, "", "namespace Game.Art;", "", "static class BorderDrawings", "{"]
    for (name, items, note) in lists: out += many(name, items, note)
    with open(os.path.join(ROOT, "src", "Game.Client", "Art", "BorderDrawings.g.cs"), "w") as f: f.write("\n".join(out).rstrip() + "\n}\n")
    if len(sys.argv) > 1:
        from PIL import Image
        rows = [[it if isinstance(it, tuple) else (it, None) for it in items] for (_, items, _) in lists]; W = 700; im = np.zeros((900, W, 3), F); im[:] = (100, 124, 132); y = 4; right = 0
        for r in rows:
            x, tall = 4, 0
            for (s, g) in r:
                ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1; q = im[y:y + b - a, x:x + d - c]; m = s.on[a:b, c:d]; q[m] = s.rgb[a:b, c:d][m]; x += d - c + 6; tall = max(tall, b - a); right = max(right, x)
            y += tall + 8
        Image.fromarray(np.clip(im[:y, :right], 0, 255).astype(np.uint8)).resize((right * 3, y * 3), 0).save(sys.argv[1])


if __name__ == "__main__": main()
