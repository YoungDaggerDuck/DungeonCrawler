# People and player drawn anew, one way of drawing for all of them (the owner, 24 December 2026: "Draw by hand first - THEN in game art!", "We need 5 new versions! Learn from online, core keeper, etc.! Think we can overhaul character incl player design in general!").
#
# They are drawn by hand in curves, one unit to a pixel of the game, the ground at 0 and up being less; then every pixel of the game takes the one colour that fills most of it, a line counting for more than a plane, so that nothing is blurred and no colour is
# there that was not drawn. Eyes are set pixel by pixel after that. What was learnt: light falls from above on crowns, shoulders and the upper chest, and the dark lies under the chin, under the arms and between the legs; darks lean to purple and lights to yellow;
# an edge is its own colour's dark, never black; few tones in clean shapes; the face is the lightest place; nobody stands like a post.

import math
import os
import sys

import cairocffi as cairo
import numpy as np
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

SUB = 16                                                                                                          # how many times finer than the game it is drawn


def ramp(s): return ["#" + c for c in s.split()]


# a light, the body, a shade, a deep, an edge
SKIN = ramp("ffe6c0 f9c596 e39a6e bb6f54 8a4844"); TAN = ramp("f3c492 d99763 b46f4a 874a3a 5f3034"); DARK = ramp("c98e62 9c613f 74432f 532d28 3c1f24")
CHESTNUT = ramp("e0a052 b06c34 82472a 5b2e23 47231f"); GINGER = ramp("ffc466 f3943a d1652a 9f4325 722e22"); BLOND = ramp("fff2a6 f8d25c dda53a ad742e 7c4b2a"); RAVEN = ramp("8d93c4 5a5e94 3f406c 2f2d4e 2a2540"); SILVER = ramp("ffffff e2e0e8 b4b0c4 837d98 5b5570")
CREAM = ramp("fffbee f1e2c6 ccb498 9b8272 6e5757"); RED = ramp("ff936e e2514a b13444 7c2540 571c38"); LEATHER = ramp("cf965c 9c663c 72452f 4f2e2a 3a2126"); BLUE = ramp("8ba6ea 5570be 3c4d93 2b356a 222850"); GREEN = ramp("bfdb80 7fae54 53824a 385f45 27453a"); GOLD = ramp("fff3a8 f9cb50 cd8f36 90592c 6a3f26")
BOOT = ramp("a06e50 6f4639 4c2e2e 382126 2f1c24"); GLASS = ramp("d6fff4 58d0cc 2a8794 1f5a70 1c4258"); PLUM = ramp("d39ad8 9b60a8 6e4184 4b2d62 38224a"); STEEL = ramp("f2f7fb b6c4d8 8292b0 586484 424a66"); TEAL = ramp("9ce6cc 46b098 2f8080 245a66 1e4250")


def rgb(s): return tuple(int(s[i:i + 2], 16) / 255 for i in (1, 3, 5))


class Pen:
    """A hand drawing with flat colours, no softness at any edge; what it draws last lies on top."""
    def __init__(self, w=36, h=44, foot=38):
        self.w, self.h, self.foot = w, h, foot; self.sheet = cairo.ImageSurface(cairo.FORMAT_ARGB32, w * SUB, h * SUB); c = self.c = cairo.Context(self.sheet); c.set_antialias(cairo.ANTIALIAS_NONE); c.scale(SUB, SUB); c.translate(w / 2, foot); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); self.lines = set(); self.dots = {}

    def way(self, pts, closed=True, pull=1.0):
        n = len(pts); c = self.c; c.new_path(); c.move_to(*pts[0][:2])
        def t(i):
            p = pts[i % n]
            if len(p) > 2 and p[2] == 0: return 0.0, 0.0
            a, b = (pts[(i - 1) % n], pts[(i + 1) % n]) if closed else (pts[max(0, i - 1)], pts[min(n - 1, i + 1)]); return (b[0] - a[0]) * pull / 6, (b[1] - a[1]) * pull / 6
        for i in range(n if closed else n - 1): a, b, u, v = pts[i], pts[(i + 1) % n], t(i), t(i + 1); c.curve_to(a[0] + u[0], a[1] + u[1], b[0] - v[0], b[1] - v[1], b[0], b[1])
        if closed: c.close_path()

    def fill(self, pts, tone): self.way(pts); self.c.set_source_rgb(*rgb(tone)); self.c.fill()
    def line(self, pts, tone, w=0.7, closed=False): self.lines.add(tone); self.way(pts, closed); self.c.set_line_width(w); self.c.set_source_rgb(*rgb(tone)); self.c.stroke()

    def shape(self, pts, tones, shade=(), light=(), deep=(), edge=0.8, base=1, lift=(0.30, 0.34)):
        """
        A shape in one stuff: its body, then its shades, deeps and lights kept inside it. Its edge is its own dark, drawn within it: whole on the lower right, and none where the light comes from (moved by `lift`).
        """
        c = self.c; self.fill(pts, tones[base]); c.save(); self.way(pts); c.clip()
        for q in shade: self.fill(q, tones[2])
        for q in deep: self.fill(q, tones[3])
        for q in light: self.fill(q, tones[0])
        if edge: c.save(); c.translate(lift[0], lift[1]); self.line(pts, tones[4] if edge > 0 else tones[3], abs(edge) * 2, True); c.restore()
        c.restore()

    def oval(self, x, y, rx, ry, turn=0.0): return [(x + rx * math.cos(a) * math.cos(turn) - ry * math.sin(a) * math.sin(turn), y + rx * math.cos(a) * math.sin(turn) + ry * math.sin(a) * math.cos(turn)) for a in (i * math.pi / 6 for i in range(12))]
    def tube(self, a, b, r1, r2):
        """A limb from one place to another."""
        t = math.atan2(b[1] - a[1], b[0] - a[0]); n, d = (-math.sin(t), math.cos(t)), (math.cos(t), math.sin(t)); return [(a[0] + n[0] * r1, a[1] + n[1] * r1), (a[0] - d[0] * r1, a[1] - d[1] * r1), (a[0] - n[0] * r1, a[1] - n[1] * r1), (b[0] - n[0] * r2, b[1] - n[1] * r2), (b[0] + d[0] * r2, b[1] + d[1] * r2), (b[0] + n[0] * r2, b[1] + n[1] * r2)]
    def dot(self, x, y, tone): self.dots[(int(y), int(x))] = tone                                                 # one pixel, set by hand: column from the middle (0 is the first right of it), row over the ground (-1 the lowest)

    def pixels(self, line=1.7):
        """What the game shows: {(row, column): colour}, the row from the ground, the column from the middle."""
        a = np.frombuffer(bytes(self.sheet.get_data()), np.uint8).reshape(self.h * SUB, self.w * SUB, 4).astype(np.int64); code = np.where(a[..., 3] > 0, (a[..., 2] << 16) | (a[..., 1] << 8) | a[..., 0], -1); tones, idx = np.unique(code, return_inverse=True); idx = idx.reshape(code.shape); n = len(tones)
        g = (np.arange(SUB) + 0.5) / SUB - 0.5; soft = np.exp(-(g[:, None] ** 2 + g[None, :] ** 2) / 0.22); lines = {int(t[1:], 16) for t in self.lines}; heavy = np.array([line if t in lines else 1.0 for t in tones]); out = {}
        for r in range(self.h):
            for q in range(self.w):
                b = idx[r * SUB:(r + 1) * SUB, q * SUB:(q + 1) * SUB]
                if tones[0] == -1 and (b == 0).all(): continue
                w = np.bincount(b.ravel(), soft.ravel(), n)
                if tones[0] == -1 and w[0] > 0.52 * soft.sum(): continue
                if tones[0] == -1: w[0] = 0
                out[(r - self.foot, q - self.w // 2)] = "#%06x" % int(tones[int((w * heavy).argmax())])
        out.update(self.dots); return out


def clean(im, keep=()):
    """A pixel that stands alone in its colour takes the colour most common round it."""
    out = dict(im)
    for (r, c), t in im.items():
        if (r, c) in keep: continue
        near = [im.get((r + a, c + b)) for a in (-1, 0, 1) for b in (-1, 0, 1) if a or b]
        if t not in near:
            side = [q for q in (im.get((r - 1, c)), im.get((r + 1, c)), im.get((r, c - 1)), im.get((r, c + 1))) if q]
            if side: out[(r, c)] = max(set(side), key=side.count)
    return out


def show(rows, path, k=14, cell=26, high=34, dim=0.8):
    import tavern as V
    w, h = cell * max(map(len, rows)), high * len(rows); yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * dim
    for q, row in enumerate(rows):
        for i, f in enumerate(row):
            if not f: continue
            x0, y0 = cell * i + cell // 2, high * (q + 1) - 4; low = [c for r, c in f if r > -8]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
            for r in range(-3, 3):
                for c in range(-14, 15):
                    if ((c - mid - 1) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.2) ** 2 <= 1 and 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.62
            for (r, c), t in f.items():
                if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = [int(t[a:a + 2], 16) for a in (1, 3, 5)]
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0).save(path)


# ------------------------------------------------------------------------------------------------------------ how somebody is built

class Build:
    """How one of the ways of drawing people is made: half a head across and up, how long the trunk and the legs, how broad the shoulders and the hips, how thick an arm, a leg, a boot; how much hair, and what the eyes are."""
    def __init__(self, **k):
        self.hw, self.hh, self.trunk, self.legs, self.sh, self.hip, self.arm, self.leg, self.boot, self.over, self.puff, self.edge = 5.6, 5.2, 6.4, 4.0, 4.2, 3.9, 1.35, 1.45, 1.9, 0.72, 1.0, 0.72; self.eyes = "two"; self.apart = 3; self.eye = 0.30; self.nose = None; self.mouth = None; self.blush = False; self.turn = 2.4
        self.__dict__.update(k); self.top = -(self.legs + self.trunk); self.hy = self.top - self.hh * self.over


class Somebody:
    """A person under way, from one side."""
    def __init__(self, b, way, **k): self.b, self.way, self.d = b, way, Pen(); self.hx = {"side": 0.6}.get(way, 0.0); self.__dict__.update(k); self.side = way == "side"
    def H(self, *pts): b = self.b; return [(self.hx + p[0] * b.hw, b.hy + p[1] * b.hh, *p[2:]) for p in pts]
    def P(self, *pts): return [(p[0], p[1], *p[2:]) for p in pts]


def mirrored(half): return half + [(-p[0], *p[1:]) for p in reversed(half) if abs(p[0]) > 1e-6]


SKULL = mirrored([(0, -1), (.55, -.9), (.93, -.45), (1, .05), (.95, .45), (.74, .8), (.4, .98), (0, 1.02)])
TURNED = [(-.1, -1), (.45, -.92), (.85, -.55), (.97, -.1), (.92, .15), (.98, .42), (.86, .74), (.55, .96), (.15, 1.0), (-.25, .9), (-.5, .7), (-.8, .5), (-1, .1), (-1, -.35), (-.75, -.8)]


def legs(s, cloth, boots, stand=1.0):
    """Two legs, set a little apart, the feet turned out; the dark between them."""
    d, b = s.d, s.b; hipy = -b.legs; r = b.leg
    pairs = ((-1, -b.hip * 0.50, -b.hip * 0.62 * stand), (1, b.hip * 0.50, b.hip * 0.62 * stand)) if not s.side else ((1, 1.2, 1.9), (-1, -1.0, -1.7))
    for k, hx, fx in pairs:
        far = s.side and k > 0; d.shape(d.tube((hx, hipy - 1.0), (fx, -1.8), r + 0.25, r), cloth, shade=[[(fx + 0.3, -12), (fx + 5, -12), (fx + 5, 1), (fx + 0.1, 1)]] if k < 0 or far else [[(fx - 9, -12), (fx + 9, -12), (fx + 9, 1), (fx - 9, 1)]], deep=[[(fx - 5, hipy - 3), (fx + 5, hipy - 3), (fx + 5, hipy + 0.6), (fx - 5, hipy + 0.6)]], edge=b.edge)
        o = (0.35 * k if not s.side else 0.75); q = [(fx - b.boot * 0.85 + min(0, o), -2.6), (fx + b.boot * 0.85 + max(0, o) * 0.4, -2.6), (fx + b.boot + max(0, o), -1.1), (fx + b.boot * 0.8 + max(0, o), 0), (fx - b.boot * 0.8 + min(0, o), 0), (fx - b.boot + min(0, o), -1.1)]
        if s.way == "back": q = [(x, y) for x, y in q]
        d.shape(q, boots, shade=[[(fx + 0.4, -6), (fx + 6, -6), (fx + 6, 2), (fx - 0.2, 2)]], light=[d.oval(fx - 0.6, -2.1, 0.8, 0.5)] if s.way != "back" else [], edge=b.edge)


def arm(s, a, elbow, hand, cloth, skin, near=True, cuff=None, r=None, bare=False, glove=None):
    """A sleeve to the elbow and on to the wrist, and a hand."""
    d, b = s.d, s.b; r = r or b.arm; dark = 0 if near else 1; q = lambda w: [(-w, -60), (w, -60), (w, 60), (-w, 60)]
    low = cloth if not bare else skin; ax, ay = (hand[0] - elbow[0]), (hand[1] - elbow[1]); n = math.hypot(ax, ay) or 1; h = (hand[0] + ax / n * 0.7, hand[1] + ay / n * 0.7); H_ = glove or skin
    d.shape(d.oval(h[0], h[1], r * 1.02, r * 1.02), H_, shade=[d.oval(h[0] + 0.7, h[1] + 0.7, r * 0.9, r * 0.9)] if near else [d.oval(h[0], h[1], 9, 9)], edge=b.edge * 0.9)
    d.shape(d.tube(elbow, hand, r * 0.98, r * 0.86), low, shade=[[(max(elbow[0], hand[0]) + 0.35, -60), (60, -60), (60, 60), (max(elbow[0], hand[0]) + 0.1, 60)]] if near else [d.oval(elbow[0], elbow[1], 20, 20)], edge=b.edge)
    d.shape(d.tube(a, elbow, r * 1.12, r), cloth, shade=[[(max(a[0], elbow[0]) + 0.35, -60), (60, -60), (60, 60), (max(a[0], elbow[0]) + 0.1, 60)]] if near else [d.oval(a[0], a[1] + 2.4, 20, 2.6)], light=[d.oval(a[0] - 0.35, a[1] - 0.5, r * 0.7, r * 0.75)], edge=b.edge)
    if cuff: d.shape(d.tube((hand[0] - ax / n * 0.6, hand[1] - ay / n * 0.6), (hand[0] + ax / n * 0.1, hand[1] + ay / n * 0.1), r * 1.05, r * 1.05), cuff, edge=b.edge * 0.7)


def head(s, skin):
    """The bare head: ears, the face, and the shade that hair and chin throw."""
    d, b = s.d, s.b
    if s.way != "side":
        for k in (-1, 1): d.shape(d.oval(s.hx + k * b.hw * 1.02, b.hy + b.hh * 0.22, b.hw * 0.20, b.hh * 0.28), skin, shade=[d.oval(s.hx + k * b.hw * 1.02 + 0.3, b.hy + b.hh * 0.30, b.hw * 0.14, b.hh * 0.2)] if k < 0 else [d.oval(s.hx + k * b.hw * 1.02, b.hy + b.hh * 0.22, 3, 3)], edge=b.edge * 0.8)
    if s.way == "back": d.shape(s.H((-.42, .5), (.42, .5), (.46, 1.05), (0, 1.12), (-.46, 1.05)), skin, shade=[s.H((-2, .3), (2, .3), (2, 2), (-2, 2))], edge=b.edge); return
    d.shape(s.H(*(TURNED if s.side else SKULL)), skin, shade=[s.H((-.9, -.55), (0, -.62), (1, -.5), (1.1, -.12), (.5, -.2), (0, -.24), (-.5, -.2), (-1.1, -.1)), s.H((.62, .1), (1.4, 0), (1.4, 1.4), (-.6, 1.4), (-.1, .92), (.45, .82), (.74, .5)) if not s.side else s.H((-.9, .55), (-.4, .72), (.1, .86), (.6, .8), (.9, .5), (1.4, .9), (1, 1.4), (-1, 1.4))], edge=b.edge)
    if s.side: d.shape(d.oval(s.hx - b.hw * 0.46, b.hy + b.hh * 0.24, b.hw * 0.19, b.hh * 0.28), skin, shade=[d.oval(s.hx - b.hw * 0.42, b.hy + b.hh * 0.30, b.hw * 0.11, b.hh * 0.17)], edge=b.edge * 0.8)


def eyes(s, iris=GLASS, skin=SKIN, lash="#3a2230", glad=False):
    """Set pixel by pixel, on the grid."""
    d, b = s.d, s.b
    if s.way == "back": return
    top = int(math.floor(b.hy + b.hh * b.eye)); a = b.apart; w = 2 if b.eyes in ("two", "tall") else 1
    L = (-a - w + 1 - (w == 2) * 0, a - w + (w == 2) * 1 - (w == 2)) if not s.side else None
    left, right = (-a - 1, a - 1) if w == 2 else (-a, a - 1)
    if s.side: left, right = int(round(s.hx + b.turn)) - a - (w == 2), int(round(s.hx + b.turn)) + a - 1 - (w == 1) * 0
    white, wshade = "#ffffff", "#c9c3dc"
    for k, x in ((-1, left), (1, right)):
        if b.eyes == "two":                                                                                   # white and iris, two by two: the iris on the side one looks to
            for i in (0, 1): lit = i == (0 if not s.side else 0); d.dot(x + i, top, wshade if lit else iris[3]); d.dot(x + i, top + 1, white if lit else iris[1])
        elif b.eyes == "tall":                                                                                # three high, and they shine
            for i in (0, 1): d.dot(x + i, top, lash); d.dot(x + i, top + 1, white if i == 0 else iris[3]); d.dot(x + i, top + 2, iris[1])
        elif b.eyes == "dark": d.dot(x, top, lash); d.dot(x, top + 1, lash)
        elif b.eyes == "bright": d.dot(x, top, lash); d.dot(x, top + 1, lash); d.dot(x + k, top + 1, white)
    s.eyes_at = (left, right, top, w)
