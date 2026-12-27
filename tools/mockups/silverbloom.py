# The flower of the silver meadow (27 December 2026; the owner, of the lanternflower that stood there: "flower in silver we can make much more suited for the area and much more interesting and enchanting looking!"), grown as the flowers of the green book are (greenbook.py).
#
# Three were drawn: a tall clock of seeds, a stem of bells, and a low cup of silver petals with a light shut in it. "The tall flowers i dont really like! Those low ones are great!" So there is one, the low one: by the tree that kept its fire each has shut an ember in, and farther off the light in it is cold, as of the moon.
#
#   python3 -W ignore tools/mockups/silverbloom.py sheet.png     all it can look like, large

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from greenbook import Bloom, bend, mix  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from plants import EYE  # noqa: E402

LEAF = ramp("#2e4753", "#3f5e6a", "#567885", "#7397a1", "#97babf", "#bfdad8", "#e6f4ee")
PETAL = ramp("#586f8c", "#7a94ae", "#9db6ca", "#bfd5e0", "#dcebee", "#f1faf6", "#ffffff")
PALE = ramp("#3f5080", "#566c9e", "#738dbc", "#94aed4", "#b6cce6", "#d6e6f3", "#f2f9fd")
MOON = ramp("#5a62b4", "#7d8ade", "#a4b2f6", "#c8d4ff", "#e2eaff", "#f5f9ff", "#ffffff")
EMBER = ramp("#94382a", "#cc5230", "#f27c3c", "#fea854", "#ffd080", "#ffecb4", "#fffbe8")


class Silver(Bloom):
    """The same, but that a point of light may stand alone; and what of it shines is told."""
    def drawn(self, *pals, shines=()):
        s = self.sheet(*pals); on = self.near > -1e8; lone = on & np.isin(self.pal, shines) & ~s.on; P = np.stack([np.asarray(p, np.float32) for p in pals]); s.on |= lone; s.rgb[lone] = P[self.pal, np.clip(np.round(self.tone), 0, 6).astype(int)][lone]
        g = Sheet(self.W, self.H, self.ox, self.oy); g.on[:] = s.on & np.isin(self.pal, shines); g.rgb[:] = s.rgb; s.shine = g; return s


def emberheart(open=1.0, beat=0.0, big=0.80, seed=0, heart=None, petal=None):
    """A low cup of silver petals with an ember shut in it. Shut, a line of its light shows between two petals; open, it lies in the middle of them like a coal in a hand."""
    g = Silver(48, 46, 14); o = open; b = big
    for k in range(6): g.petal(k * 1.047 + 0.5 + seed, 10.5 * b, 4.6 * b, 0.45, -0.5, shape="spear", fold=0.45, pal=0, light=-0.8 + 0.4 * (k % 2), rib=0.7, inner=5 * b)
    z = 3.4 * b; g.stalk([(0, 0, 0), (0, 0, z)], 1.2 * b, 0, -0.2)
    for ring, (n, long, wide, r0, f0, r1, f1, light, pal) in enumerate(((6, 13.0, 7.2, 0.95, 2.35, 0.34, -0.06, -1.9, 1), (6, 11.5, 6.4, 1.10, 2.25, 0.72, 0.42, -0.9, 1), (5, 9.0, 4.8, 1.25, 2.0, 1.08, 0.90, 0.1, 1))):
        for k in range(n):
            a = (k + 0.5 * (ring % 2)) * 2 * math.pi / n + 0.2 + seed; g.petal(a, long * b, wide * b, mix(r0, r1, o), mix(f0, f1, o), (0, 0, z), "oval", 0.38, pal, light + 0.3 * (k % 2) * (ring == 0), along=mix(0.8, 1.2, o), rib=-0.7 if ring < 2 else 0, turn=0.8)
    if o > 0.3:
        g.ball(0, 0.6 * b, z + 4.2 * b, 3.1 * b * o, 2, 0.2 + 1.2 * beat)
        for k in range(6): a = k * 1.047 + 0.2; r = 2.9 * b; g.stalk(bend((0, 0, z + 2 * b), (1.4 * math.cos(a) * b, 1.4 * math.sin(a) * b, z + 5 * b), (r * math.cos(a), r * 0.9 * math.sin(a), z + (6.6 + 0.7 * beat) * b * o)), 0.35 * b, 2, 1.2); g.ball(r * math.cos(a), r * 0.9 * math.sin(a), z + (6.6 + 0.7 * beat) * b * o, 0.7 * b, 2, 2.4)
    else:
        for k in range(3): a = 0.55 + k * 0.95; g.stalk(bend((3.0 * math.cos(a) * b, 2.6 * math.sin(a) * b, z + 1.5 * b), (6.0 * math.cos(a) * b, 5.4 * math.sin(a) * b, z + 5 * b), (0.8 * math.cos(a) * b, 0.7 * math.sin(a) * b, z + 10.5 * b)), 0.4 * b, 2, 1.0 + beat)
    return g.drawn(LEAF, PETAL if petal is None else petal, EMBER if heart is None else heart, shines=(2,))


# How far open, how bright its light is just now, how large, and which way it is turned.
LOOKS = ((0.0, 0.4, 0.70, 3), (0.45, 0.2, 0.70, 2), (0.80, 0.4, 0.58, 4), (1.0, 0.3, 0.74, 0), (1.0, 1.0, 0.90, 1), (1.0, 0.4, 0.64, 2))
ALL = (("EMBERHEART, BY THE TREE", lambda: [emberheart(*q) for q in LOOKS]), ("AND FARTHER OFF", lambda: [emberheart(*q, heart=MOON, petal=PALE) for q in LOOKS]))


if __name__ == "__main__":
    from PIL import Image, ImageDraw, ImageFont
    Z = 5; W, high = 300, 66; im = np.zeros((high * len(ALL), W, 3), np.float32); im[:] = (64, 84, 96); rs = np.random.RandomState(1); im += rs.randint(-5, 6, im.shape[:2])[..., None]
    for r, (name, make) in enumerate(ALL):
        for k, s in enumerate(make()):
            H, w = s.on.shape; y0, x0 = r * high + high - 4 - H, 4 + k * 49; q = im[y0:y0 + H, x0:x0 + w]; hh, ww = q.shape[:2]; q[s.cast[:hh, :ww]] *= 0.66; m = s.on[:hh, :ww]; q[m] = s.rgb[:hh, :ww][m]
    I = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * Z, high * len(ALL) * Z), 0); d = ImageDraw.Draw(I); f = ImageFont.truetype("assets/fonts/Tiny5.ttf", 48)
    for r, (name, _) in enumerate(ALL): d.text((12, r * high * Z + 4), name, font=f, fill=(255, 244, 222), stroke_width=4, stroke_fill=(24, 26, 36))
    I.save(sys.argv[1])
