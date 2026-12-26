# Mushrooms to choose from (the owner, 23 December 2026: "Next let's improve looks of mushrooms and other old foliage! Show me similar graphics style and something to choose from").
#
# In the low plants' own way (greenery.py, decision 0133): seen from high up, so that a cap is its top and not its side; a tile wide at the most; light from the upper left; each thing's edge a step deeper than itself and never a dark line.
# Three looks, A to C, each in the three kinds the game has: the meadow's brown ones, the amber ones that glow, and the glowcaps of the caves.
#
#   python3 -I tools/mockups/fungi.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from greenery import G, Plant, put, smooth  # noqa: E402
from kit import h, ramp  # noqa: E402

STALK = ramp("#8a6a58", "#a98a72", "#c6aa8c", "#dcc6a4", "#eeddbe", "#faf0d8", "#fffaea")
PALE = ramp("#6c7c98", "#8a9cb4", "#a8bccc", "#c4d6de", "#dcecec", "#f0fbf6", "#ffffff")
CAPS = {  # rim, gap, shade, body, light, bright, glint
    "brown": ramp("#6b3a26", "#85492c", "#a45f36", "#c07b44", "#d89a5a", "#ecbb7c", "#fbdca6"),
    "red": ramp("#7c1f2c", "#9c2832", "#c03a38", "#db5644", "#ee7a5c", "#fba684", "#ffd3b4"),
    "amber": ramp("#a8481c", "#c85e1e", "#e67f24", "#f8a236", "#ffc552", "#ffe284", "#fff7c8"),
    "teal": ramp("#1f6a78", "#26848e", "#31a3a6", "#4cc4ba", "#7ce0cc", "#b2f4de", "#e8fff4"),
    "violet": ramp("#4c3a7e", "#604a9a", "#7a60b8", "#977dd0", "#b69ce4", "#d5c2f4", "#f2e8ff"),
}


def over(p, M, t, pal, gap=1.4):
    """A shape over what is there, with a step of shade on what lies below and to the right of it, in that thing's own colour."""
    e = np.zeros_like(M); e[1:] |= M[:-1]; e[:, 1:] |= M[:, :-1]; q = e & p.on & ~M; p.t[q] = np.minimum(p.t[q], gap); p.on |= M; p.t[M] = np.clip(np.broadcast_to(t, M.shape)[M], 1.2, 6); p.pal[M] = pal


def flecks(p, M, x, y, wide, high, spots):
    for (a, b, n) in spots:
        i, j = int(np.floor(p.ox + x + a * wide / 2)), int(np.floor(p.oy - y - b * high / 2))
        for k in range(n):
            if M[j, i + k]: p.t[j, i + k] = 5.0 - (0.8 if a > 0.3 else 0); p.pal[j, i + k] = 1


def bun(p, x, y, wide, high, pal=2, spots=()):
    """A round cap seen from above and before: deepest along its lower right, a patch of light on its upper left; pale flecks by where they lie on it."""
    u, v = (p.X - x) / (wide / 2), (p.Y - y) / (high / 2); M = np.abs(u) ** 2.2 + np.abs(np.where(v < 0, v * 1.12, v)) ** 2.2 < 1.0; d = np.hypot(u + 0.30, (v - 0.34) * 1.05)
    over(p, M, 4.75 - 1.75 * smooth(0.15, 1.35, d) - 1.0 * smooth(0.35, 1.0, -v) + 0.9 * (d < 0.34), pal); flecks(p, M, x, y, wide, high, spots)


def bonnet(p, x, y, wide, high, pal=2):
    """
    A pointed cap seen from above: a point, its sides falling away from it in a curve, and a lip that bows down in front, as the near edge of a round thing does when one looks down on it. The light lies on its upper left, the folds run
    down from the point, a pale line follows the front of the lip and a line of dark lies under that.
    """
    u, bow = (p.X - x) / (wide / 2), max(1.6, wide * 0.26); lip = p.Y - y + bow * (np.sqrt(np.clip(1 - u * u, 0, 1)) - 0.25); top = p.Y - y - high * (1 - np.abs(u) ** 1.55); M = (np.abs(u) < 1) & (lip > 0) & (top < 0)
    f = np.clip((p.Y - y + bow * 0.7) / (high + bow * 0.7), 0, 1); t = 3.85 - 1.85 * u * (0.55 + 0.45 * (1 - f)) + 0.75 * f - 0.7 * ((np.abs(np.sin((u / (1.15 - 0.75 * f)) * 5.2)) > 0.86) & (f < 0.72)); t = np.where((np.hypot((u + 0.22) * 1.5, (f - 0.62) * 2.1) < 0.42), t + 0.9, t)
    t = np.where((lip <= 1.15) & (np.abs(u) < 0.9), 4.9 - 1.3 * np.clip(u, -0.4, 1), t); under = np.zeros_like(M); under[1:] |= M[:-1]; q = under & p.on & ~M; p.t[q] = 1.0; over(p, M, t, pal, 1.1)


def brim(p, x, y, wide, high, pal=2, knob=True):
    """A broad flat cap, seen well from above: a plate, a soft dip in its middle, its lip pale towards the light; its gills show under the front of it, light and dark by turns."""
    u, v = (p.X - x) / (wide / 2), (p.Y - y) / (high / 2); M = np.abs(u) ** 2.3 + np.abs(v) ** 2.3 < 1.0; w = (p.X - x) / (wide / 2 - 1.5); g = (np.abs(w) ** 2.3 + np.abs(v + 4.4 / high) ** 2.3 < 1.0) & ~M & (v < 0); over(p, g, np.where((p.xx % 2) == 0, 1.3, 3.4) - 0.5 * (u > 0.3), 1)
    t = 3.75 - 0.75 * u + 0.45 * v; edge = np.abs(u * 1.0) ** 2.3 + np.abs(v) ** 2.3 > 0.66; t = np.where(edge & (v - u > 0.35), 5.1, t); t = np.where(edge & (v < -0.35), t - 0.9, t)
    if knob: X, Y = (p.X - x), (p.Y - y - high * 0.08); c = np.hypot(X / (wide * 0.17), Y / (high * 0.15)); t = np.where(c < 1, t - 1.0, t); r = np.hypot((X - 0.6) / (wide * 0.17), (Y + 1.0) / (high * 0.15)); t = np.where((r < 1) & (c >= 1), t + 0.9, t)
    over(p, M, t, pal)


def stalk(p, x, y0, y1, wide=3, lean=0.0):
    """A stalk from the ground up into its cap: light on its left, a deep shade where the cap hangs over it."""
    for y in range(int(y0), int(y1) + 1):
        a = int(np.floor(p.ox + x + lean * (y - y0) - wide / 2 + 0.5)); w = wide + (1 if y == y0 and wide > 2 else 0)
        for k in range(w): p.on[p.oy - y - 1, a + k] = True; p.t[p.oy - y - 1, a + k] = (4.6 if k == 0 else 3.7 if k < w - 1 else 2.6) - (1.6 if y > y1 - 2 else 0) - (0.6 if y == y0 else 0); p.pal[p.oy - y - 1, a + k] = 1


def tufts(p, places, back=0.0):
    for (x, y) in places:
        s = 1 if x > 0 else -1; p.leaf([(x * 0.7, 0), (x * 0.9, y * 0.7), (x + s * 1.0, y)], 1, back, 1.0, dark=0.3)


SPOTS = [(-0.42, 0.30, 2), (0.12, 0.62, 1), (0.22, 0.02, 2), (-0.18, -0.34, 1), (0.62, 0.34, 1), (-0.74, -0.12, 1)]
FEW = [(-0.30, 0.34, 1), (0.30, 0.10, 1), (-0.10, -0.40, 1)]


def toadstool(kind, k=0, pale=STALK):
    """A: stout ones, a round bun of a cap with pale flecks on a thick stalk."""
    p = Plant(40, 40, 10); s = kind != "teal"
    for (x, y, w, hh, st, sp) in ([(0, 0, 12, 9, 4, SPOTS)], [(-2.0, 1, 11, 8, 4, SPOTS), (4.5, 0, 6, 5, 2, FEW)], [(1.0, 3, 10, 8, 4, SPOTS), (-4.5, 0, 7, 5.6, 2, FEW), (5.0, 0, 5, 4, 2, FEW[:1])])[k]:
        stalk(p, x, y, y + st + 1, 4 if w > 9 else 3 if w > 6 else 2); bun(p, x, y + st + hh * 0.42, w, hh, 2, sp)
    tufts(p, [(-4.6, 3), (3.4, 2.4)] if k == 0 else [(6.6, 3)] if k == 1 else [(-7, 2.6), (1.0, 2.0)]); return p.rim().sheet(G["leaf" if s else "teal"], pale, CAPS[kind])


def slender(kind, k=0, pale=STALK):
    """B: a cluster of slender ones out of one foot, seen from well above: broad pointed caps on thin stalks that lean apart, every one of another height."""
    p = Plant(40, 44, 10); s = kind != "teal"
    for (x, y, w, hh) in ([(4.6, 7, 6, 5), (-0.5, 11, 9, 7), (-5.0, 4, 7, 5), (4.5, 1.6, 5, 4)], [(1.5, 10.5, 9, 7), (-4.5, 6, 7, 6), (4.8, 3.4, 7, 5)], [(-2.0, 8.5, 9, 7), (4.4, 5, 7, 6), (-5.5, 1.6, 5, 4), (1.0, 1.6, 5, 4)], [(0.5, 5.5, 6, 5), (-3.0, 2.4, 5, 4)], [(-1.0, 4.4, 6, 5), (2.8, 2.2, 5, 4), (-3.6, 1.0, 3, 3)], [(0.0, 5.0, 7, 5)])[k]:
        x0 = x * 0.55 if y > 3 else x; stalk(p, x0, 0, y + 1, 2 if w > 5 else 1, (x - x0) / max(y, 1)); bonnet(p, x, y, w, hh)
    tufts(p, [(-6.4, 3), (6.6, 2.2)] if k == 0 else [(-5.6, 2.4), (1.2, 1.8)] if k == 1 else [(6.4, 3.0)] if k == 2 else [(3.4, 2.0)] if k == 3 else [(4.6, 1.8)] if k == 4 else [(-3.0, 2.0), (3.0, 1.6)]); return p.rim().sheet(G["leaf" if s else "teal"], pale, CAPS[kind])


def parasol(kind, k=0, pale=STALK):
    """C: broad flat ones seen well from above, a knob and streaks on each, its gills under the front of it; little ones at its foot."""
    p = Plant(40, 40, 10); s = kind != "teal"
    for (x, y, w, hh, st) in ([(0.5, 1, 15, 8.6, 5), (-5.5, 0, 5, 3.6, 1)], [(-2.0, 2, 12, 7.0, 7), (4.0, 0, 9, 5.4, 3)], [(1.0, 2, 13, 7.6, 7), (-4.5, 0, 8, 5.0, 3), (5.5, 0, 5, 3.4, 1)], [(-0.5, 0, 9, 5.6, 3)], [(-1.5, 1, 8, 5.0, 3), (3.4, 0, 5, 3.4, 1)], [(1.4, 1, 7, 4.6, 3), (-3.2, 0, 6, 4.0, 1)])[k]:
        stalk(p, x, y, y + st + 1, 3 if w > 8 else 2); brim(p, x, y + st + hh * 0.46, w, hh, 2, knob=w > 7)
    tufts(p, [(4.4, 3)] if k == 0 else [(-6, 3)] if k == 1 else [(-0.5, 2.4)] if k == 2 else [(3.0, 2.0)] if k == 3 else [(-4.0, 2.0)] if k == 4 else [(4.2, 2.0)]); return p.rim().sheet(G["leaf" if s else "teal"], pale, CAPS[kind])


LOOKS = {"A": toadstool, "B": slender, "C": parasol}
KINDS = ("brown", "red", "amber", "teal")


def old(name, k):
    """What the game had, from its own painter (a dump of its pictures, /tmp/dump/<id>_<name>_<design>_<origin across>_<origin down>_<flat>.png, made by hand when a sheet is)."""
    from PIL import Image
    import glob
    f = sorted(glob.glob(f"/tmp/dump/*_{name}_{k:02d}_*.png"))
    if not f: return np.zeros((1, 1, 4), np.uint8), 0, 0                       # no dump here: the column stays empty
    f = f[0]; a = np.asarray(Image.open(f).convert("RGBA")); ox, oy = (int(v) for v in f[:-4].split("_")[-3:-1]); return a, ox, oy


def paste(im, a, x, y):
    for j, i in np.argwhere(a[..., 3] > 0):
        if 0 <= y + j < im.shape[0] and 0 <= x + i < im.shape[1]: q = a[j, i, 3] / 255; im[y + j, x + i] = im[y + j, x + i] * (1 - q) + a[j, i, :3] * q


def glow(im, x, y, colour, reach=20, power=0.5):
    yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; f = np.clip(1 - np.hypot(xx - x, (yy - y) * 1.15) / reach, 0, 1) ** 1.6 * power; im += f[..., None] * np.asarray(colour, np.float32) * (0.35 + im / 255)


def grounds():
    from PIL import Image
    from wonderkit import REPO
    r = lambda *p: np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", *p)).convert("RGB")).astype(np.float32); g = np.tile(r("forest", "ground.png")[100:260, 100:330], (3, 4, 1)); m = r("mossdeep.png")[62:118, 4:124]; m = np.concatenate([m, m[::-1]]); m = np.tile(np.concatenate([m, m[:, ::-1]], 1), (3, 4, 1)); return g, m


def board(path, times=5):
    from PIL import Image, ImageDraw, ImageFont
    g, m = grounds(); W, step, head = 316, 23, 16; heights = {"brown": 32, "red": 32, "amber": 32, "teal": 38}; H = head + sum(heights.values()); im = np.zeros((H, W, 3), np.float32); im[:head] = 28; y = head
    for kind in KINDS:
        hh = heights[kind]; im[y:y + hh] = m[:hh, :W] * 0.62 if kind == "teal" else g[8:8 + hh, :W]; foot = y + hh - 7; name = {"brown": "mushrooms", "amber": "amber-caps", "teal": "glowcap"}.get(kind); things = []
        for k in range(2 if name else 0): 
            if name == "glowcap" and k: continue
            a, ox, oy = old(name, k); things.append((16 + k * 22, a, ox, oy))
        cells = [(80 + n * 82 + k * step + 4, LOOKS[L](kind, k, PALE if kind == "teal" else STALK)) for n, L in enumerate("ABC") for k in range(3)]
        if kind in ("amber", "teal"):
            for x in [t[0] for t in things] + [c[0] for c in cells]: glow(im, x, foot - 6, (255, 150, 50) if kind == "amber" else (70, 230, 200), 17 if kind == "amber" else 26, 0.42 if kind == "amber" else 0.62)
        for x, a, ox, oy in things: paste(im, a, x - ox, foot + 4 - oy)
        for x, s in cells: put(im, s, x, foot)
        y += hh
    out = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0); d = ImageDraw.Draw(out); f = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 34)
    for x, t in ((8, "Now"), (76, "A  stout"), (158, "B  slender"), (240, "C  broad")): d.text((x * times, 20), t, font=f, fill=(240, 240, 240))
    for x in (68, 150, 232): d.line([(x * times, head * times), (x * times, H * times)], fill=(28, 28, 28), width=3)
    out.save(path)


if __name__ == "__main__": board(sys.argv[1])
