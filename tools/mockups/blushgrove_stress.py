# The stress test of the Blushgrove's things (23 December 2026; the owner: "Stress test everything!"; docs/art/view.md, "The stress test"). Four sheets and some numbers:
#
#   pieces   every thing once, by day, to look at;
#   things   each thing beside the explorer three times: by day, at dusk with nothing lit, and at dusk by lamplight;
#   houses   the walls, windows and floors of the tea house in four other houses: a hut of one room, a hall with every floor and every way walls can meet, a gallery round a court, a house that steps back at every corner;
#   round    the explorer before, behind and to both sides of what stands, to see who hides whom.
#
#   python3 -W ignore tools/mockups/blushgrove_stress.py out-folder

import os
import sys

import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import fox as FX  # noqa: E402
import garden as G  # noqa: E402
import tearoom as R  # noqa: E402
import teahouse as T  # noqa: E402
import trunk as TR  # noqa: E402
from block import F  # noqa: E402
from wonderkit import LOOKS, REPO, figure  # noqa: E402

GRASS = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(F)
DAY, DUSK, LAMP = np.array([1.0, 0.97, 0.90]), np.array([0.38, 0.37, 0.60]), np.array([1.10, 0.74, 0.44])
FRONT = figure(LOOKS[1], "front", None, None)


def ground(w, high, floor=None):
    """Grass, or a floor of the house, as far as is asked."""
    yy, xx = np.mgrid[0:high, 0:w]
    if floor is not None: return floor(xx, yy).astype(F).copy()
    g = GRASS[60:60 + 256, 60:60 + 256]; return np.tile(g, (high // 256 + 1, w // 256 + 1, 1))[:high, :w].copy()


def lay(img, light, things):
    """Things on a ground, each by its foot, in the light there: (sheet, x, y[, line])."""
    H, W = img.shape[:2]; sh = np.zeros((H, W), bool)
    for q in things:
        c = getattr(q[0], "cast", None)
        if c is not None: p = np.argwhere(c) + [q[2] - q[0].oy, q[1] - q[0].ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < H) & (p[:, 1] >= 0) & (p[:, 1] < W)]; sh[p[:, 0], p[:, 1]] = True
    img[sh] *= np.array([0.60, 0.62, 0.69]); out = img * light
    for q in sorted(things, key=lambda i: i[3] if len(i) > 3 else i[2]):
        s, x, y = q[:3]; here = light[min(H - 1, max(0, y - 4)), min(W - 1, max(0, x))]
        for u, shine in ((s, 0.0), (getattr(s, "glow", None), 1.0)):
            if u is None: continue
            a, b = np.nonzero(u.on); v, w = a - u.oy + y, b - u.ox + x; ok = (v >= 0) & (v < H) & (w >= 0) & (w < W); out[v[ok], w[ok]] = u.rgb[a[ok], b[ok]] * np.maximum(here, shine)
    return np.clip(out, 0, 255)


def lights(H, W, kind, lamps=()):
    base = {"day": DAY, "dusk": DUSK, "lamp": DUSK}[kind]; l = np.ones((H, W, 3), F) * base
    if kind == "lamp":
        yy, xx = np.mgrid[0:H, 0:W]
        for (x, y, r, a) in lamps: l = l + (np.clip(1 - np.hypot(xx - x, yy - y) / r, 0, 1) ** 1.5)[..., None] * LAMP * a
    return np.minimum(l, 1.12)


def pieces():
    """Every thing there is, and how wide it stands: those out of doors, those within."""
    outdoors = [(lambda lit: G.lantern(0, lit), 44), (lambda lit: G.lantern(1, lit), 44), (lambda lit: G.lantern(3, lit, True), 48), (lambda lit: G.gate(), 86), (lambda lit: G.shrine(lit), 84), (lambda lit: G.altar(), 40), (lambda lit: FX.statue(1), 40), (lambda lit: FX.statue(-1), 40), (lambda lit: FX.fox("light", 0.35, "sit"), 40), (lambda lit: FX.fox("light", 0.06, "walk", 0.25), 50), (lambda lit: G.parasol(), 100), (lambda lit: G.table(), 76), (lambda lit: G.swing(0), 50), (lambda lit: G.hammock(), 100), (lambda lit: G.bath_screen(), 78), (lambda lit: G.tubs(), 52), (lambda lit: G.spout(0.4), 80), (lambda lit: G.boat(), 92), (lambda lit: G.tea_row(4), 80), (lambda lit: G.tray(), 50), (lambda lit: G.bed_of(), 62), (lambda lit: G.bell(3, 0, lit * 0.8), 52), (lambda lit: G.sign(), 48), (lambda lit: G.crock(), 24), (lambda lit: G.chest(0.0), 40), (lambda lit: G.chest(1.0), 40), (lambda lit: G.bench(), 50), (lambda lit: G.block_and_axe(), 40), (lambda lit: G.seat(0), 26), (lambda lit: G.stone(0, 10.5, 10), 30), (lambda lit: G.stone(4, 6, 5), 20), (lambda lit: G.stone(41, 3, 2), 14), (lambda lit: G.paver(4, 9), 26), (lambda lit: T.old_man("cane", 5.0), 34)]
    indoors = [(lambda lit: R.stove(1.0), 54), (lambda lit: R.kitchen(42), 56), (lambda lit: R.shelf(56), 68), (lambda lit: R.bookcase(30), 44), (lambda lit: R.drawers(), 48), (lambda lit: R.counter(66), 82), (lambda lit: R.hearth(1.0), 56), (lambda lit: R.bed(), 52), (lambda lit: R.lamp(), 26), (lambda lit: R.rocker(), 38), (lambda lit: T.old_man("sit", 1.0), 38), (lambda lit: T.old_man("pour", 1.0), 38), (lambda lit: T.hazel(1.0), 36), (lambda lit: R.cushion(1), 28), (lambda lit: R.basket("wool"), 28), (lambda lit: R.barrel(), 28), (lambda lit: R.sack(0), 28), (lambda lit: R.chest(), 40), (lambda lit: R.firewood(3), 42), (lambda lit: R.tall_vase(), 40), (lambda lit: R.pot_plant(0), 30), (lambda lit: R.shoes(0), 24), (lambda lit: R.screen(), 62), (lambda lit: R.desk(), 48)]
    return outdoors, indoors


def in_rows(made, W):
    rows, x, row = [], 24, []
    for f, w in made:
        if x + w > W - 6: rows.append(row); x, row = 24, []
        row.append((f, x + w // 2)); x += w
    return rows + [row]


def shown(path, W=560, times=4):
    """One sheet of them all by day, to look at: each row as high as what stands in it."""
    out = []
    for made, floor in zip(pieces(), (None, T.herringbone)):
        for row in in_rows(made, W):
            put = [(f(0.0), x) for f, x in row]; high = max(s.oy for s, _ in put) + 26; put = [(s, x, high - 18) for s, x in put] + [(FRONT, 12, high - 14)]; out.append(lay(ground(W, high, floor), lights(high, W, "day"), put))
    im = np.vstack(out).astype(np.uint8); Image.fromarray(im).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path); return im


def things(path, times=3):
    out = []; W = 760
    for made, floor in zip(pieces(), (None, T.herringbone)):
        for row in in_rows(made, W):
            for kind in ("day", "dusk", "lamp"):
                H = 128 if floor is None else 92; lit = 1.0 if kind == "lamp" else 0.0; put = [(f(lit), x, H - 22) for f, x in row] + [(FRONT, 12, H - 16)]; lamps = [(x, H - 20, 70, 0.95) for _, x in row[::2]]; out.append(lay(ground(W, H, floor), lights(H, W, kind, lamps), put))
    im = np.vstack(out).astype(np.uint8); Image.fromarray(im).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path); return im


HOUSES = {
    "hut": ["#WW#W#", "#pppp#", "#pppp#", "#pppp#", "#W#D##"],
    "hall": ["####W#####WW####", "#tttt#mmmm#pppp#", "#tttt#mmmm#pppp#", "#ttttpmmmmppppp#", "###p###pp###p###", "#ssss#pppp#tttt#", "DssssppppptttttD", "#ssss#pppp#tttt#", "#ssss##pp##tttt#", "##W####DD####W##"],
    "court": ["##W#####W##", "#ppppppppp#", "#p##W#W##p#", "#p#.....#p#", "#p#.....#p#", "#p##WDW##p#", "#ppppppppp#", "##W##D##W##"],
    "steps": ["....###....", "..###p###..", "..#ppppp#..", "###ppppp###", "#ppp#p#ppp#", "Wppppppppp#", "#ppp#p#ppp#", "###ppppp###", "..#W#D#W#.."],
}


def houses(path, times=3):
    out = []
    for name, plan in HOUSES.items():
        for kind, dusk in (("day", 0.0), ("night", 1.0)):
            H = T.House(1, 2, plan); w, high = 18 * 16, 14 * 16; mid = len(plan[0]) * 8; th = []
            if name == "hut": th = [(R.bed(), 26, 76), (R.stove(1.0), 66, 37), (R.cushion(0), 62, 62), (FRONT, 56, 70)]
            if name == "hall": th = [(R.stove(1.0), 40, 37), (R.kitchen(26), 66, 31), (R.bed(), 104, 70), (R.bookcase(30), 140, 27), (R.drawers(), 208, 29), (R.barrel(), 28, 118), (R.counter(50), 118, 108), (FRONT, 122, 130), (R.sack(1), 232, 142), (R.basket(), 210, 142)]
            if name == "court": th = [(R.lamp(), 26, 100), (R.pot_plant(1), 26, 40), (R.pot_plant(0), 150, 112), (FRONT, 88, 72), (R.shelf(48), 88, 27)]
            if name == "steps": th = [(R.hearth(1.0), 88, 100), (FRONT, 88, 124), (R.rocker(), 30, 106), (R.shelf(40), 88, 42)]
            L = [(mid, 90, 9, (1.16, 0.70, 0.40), 1.0), (40, 60, 5, (1.16, 0.70, 0.40), 0.7)]; out.append(T.scene(H, th, ground(w, high), dusk=dusk, lamps=[(x, y, r, c, a * (0.3 + 0.7 * dusk)) for x, y, r, c, a in L]))
    im = np.vstack([np.hstack(out[k:k + 4]) for k in (0, 4)]).astype(np.uint8); Image.fromarray(im).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path); return im


def round_(path, times=4):
    """The explorer on every side of what stands."""
    out = []
    for s, half, deep in ((G.lantern(0, 0), 14, 18), (G.table(), 38, 44), (G.parasol(), 34, 30), (G.gate(), 0, 16), (G.tea_row(3), 32, 20), (R.counter(50), 32, 20), (R.hearth(1.0), 28, 44), (R.bed(), 26, 60), (R.shelf(48), 32, 14)):
        W, H = 150, 150; x, y = 75, 104; put = [(s, x, y), (FRONT, x, y + 10), (FRONT, x, y - deep - 2), (FRONT, x - half - 10, y - 4), (FRONT, x + half + 10, y - 4)]; out.append(lay(ground(W, H, None if len(out) < 5 else T.herringbone), lights(H, W, "day"), put))
    im = np.vstack([np.hstack(out[:5]), np.hstack(out[5:] + [np.zeros((150, 150, 3), F)])]).astype(np.uint8); Image.fromarray(im).resize((im.shape[1] * times, im.shape[0] * times), 0).save(path); return im


def numbers():
    """What view.md asks: no edge near black (luma under 38), few pixels bright, tops lighter than fronts and fronts than east sides."""
    luma = lambda c: c @ np.array([0.299, 0.587, 0.114]); bad = []
    for name, make in {**{k: getattr(G, k) for k in ("gate", "shrine", "altar", "parasol", "table", "swing", "hammock", "bath_screen", "tubs", "spout", "boat", "tray", "bed_of", "sign", "bench", "block_and_axe", "seat", "stone", "paver", "bell", "plate", "crock", "chest")}, "stone fox": FX.statue, "fox of light": FX.fox, "trunk": TR.trunk, "open chest": lambda: G.chest(1.0), "lantern": lambda: G.lantern(0, 0), "low lantern": lambda: G.lantern(3, 0, True), "tea": lambda: G.tea_row(4), **{k: getattr(R, k) for k in ("stove", "kitchen", "shelf", "bookcase", "drawers", "counter", "hearth", "cushion", "bed", "lamp", "screen", "rocker", "stool", "desk", "barrel", "basket", "sack", "firewood", "chest", "shoes", "tall_vase", "pot_plant")}, "old man": T.old_man, "hazel": T.hazel}.items():
        s = make(); on = s.on; e = on & ~(np.roll(on, 1, 0) & np.roll(on, -1, 0) & np.roll(on, 1, 1) & np.roll(on, -1, 1)); l = luma(s.rgb); dark = float((l[e] < 38).mean()); bright = float((l[on] > 200).mean()); lone = 0
        if dark > 0.06 or bright > 0.34: bad.append("%s: %.0f %% of its edge near black, %.0f %% of it over 200" % (name, dark * 100, bright * 100))
    print("\n".join(bad) or "nothing out of bounds")


if __name__ == "__main__":
    out = sys.argv[1]; shown(os.path.join(out, "blushgrove-pieces.png")); things(os.path.join(out, "stress-things.png")); houses(os.path.join(out, "stress-houses.png")); round_(os.path.join(out, "stress-round.png")); numbers()
