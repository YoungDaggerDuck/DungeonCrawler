# Mock-ups of what one does with the people of the tavern, in the game's own windows and at the game's own size (427 by 240 of its pixels to a window of 1280 by 720): talking, trading, the notice board, somebody hired at one's side. For the owner to judge before it is built.
#
#   python3 -W ignore tools/mockups/little_talk.py talk|trade|board|friend out.png [times]
#
# The place is the game's own evening picture (TavernViewTests), the people little_folk.py, their portraits little_faces.py. Goods are sculpted here, as the people are.

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_faces as A  # noqa: E402
import little_folk as L  # noqa: E402
import sculpt as S  # noqa: E402
from sculpt import CUT, ramp, seen  # noqa: E402

W, H = 427, 240; hx = L.hx
STONE = [hx(c) for c in ("#1e1a2e", "#332d49", "#4c4767", "#6b6a8a", "#8f92ad", "#b6bccc", "#dde3ea")]; INK = hx("#1a1320"); PALE = hx("#f6eedc"); GAIN = hx("#ffd95a"); WARN = hx("#fbb85a"); GREEN = hx("#a5d14a")
FONT = os.path.join(L.HERE, "..", "..", "assets", "fonts", "Tiny5.ttf")


# ---------------------------------------------------------------------------------------------------- goods, sculpted

BREAD = ramp("6e3a24 95552c bb7434 d8943f ecb35a f8d080 ffe9b0"); CHEESE = ramp("8f5a1e b87a22 dd9f2c f3bf42 fbd968 ffec98 fff8cc"); GLASS = ramp("235a5e 2f7f7e 44a598 6fc8b2 a2e2c8 d2f5e0 f6fff6"); FLAME = ramp("b1431e d9661f f08a24 ffb13a ffd25e ffeb96 fffbdc")


def goods(name, big=1.0):
    """A thing somebody sells, sixteen pixels each way, as it lies in a well of the bag: {(row, column): colour}."""
    s = S.Sculpt(); f = S.Frame(big=big); s.group(f, 0.8); d = dict(wood=L.WOOD, brass=L.BRASS, iron=ramp("2f3044 44485e 62687e 878ea2 adb4c4 d0d6e0 f0f4f8"), red=L.RED, bread=BREAD, cheese=CHEESE, glass=GLASS, flame=FLAME, white=L.WHITE, cloth=L.CREAM, dark=ramp("1c1630 1e1834 221b3a 262042 2b254a 302a52 36305a"), blue=L.RAVENS, leaf=L.MOSS)
    if name == "lantern": s.turned((0, 0, 0), [(0.4, 4.6), (1.8, 4.4), (2.6, 3.4)], "iron", tone=-1.0); s.group(f, 0.3); s.turned((0, 0, 0), [(2.4, 3.2), (5.6, 3.9), (9.0, 3.0)], "flame", tone=1.0); [s.limb((3.7 * math.sin(a), 3.7 * math.cos(a), 2.2, 0.5), (3.2 * math.sin(a), 3.2 * math.cos(a), 9.4, 0.5), "iron", tone=-1.6) for a in (0.95, -0.95)]; s.group(f, 0.8); s.turned((0, 0, 0), [(9.0, 4.4), (10.2, 4.0), (12.2, 1.4)], "iron", tone=-0.8); s.group(f, 0.2); s.ring((0, 0, 13.8), 2.1, 0.55, "iron", pitch=90, tone=0.4)
    elif name == "bell": s.turned((0, 0, 0), [(1.4, 5.8), (2.6, 5.2), (4.6, 3.7), (8.4, 3.0), (10.6, 1.6)], "brass", tone=0.1, tex=lambda p, n, a: -1.5 * ((p[:, 2] > 3.2) & (p[:, 2] < 4.3))); s.group(f, 0.3); s.egg((0, 3.4, 1.0), (1.6, 1.6, 1.5), "iron", tone=-1.2); s.ring((0, 0, 12.4), 1.6, 0.7, "brass", pitch=90, tone=-0.6)
    elif name == "pan": s.disc((-1.2, 0, 4.6), 5.4, 1.0, "iron", tone=-0.8, pitch=34); s.ring((-1.2, 0.4, 5.2), 5.0, 0.9, "iron", tone=0.6, pitch=34); s.group(f, 0.4); s.limb((2.6, 0.4, 8.0, 1.0), (7.4, 0.4, 12.6, 1.2), "wood", tone=0.4)
    elif name == "rope": [s.ring((0, -0.6, 1.6 + 0.7 * k), r, 1.35, "bread", tone=0.5, tex=lambda p, n, a: 1.0 * (np.sin(np.arctan2(p[:, 0], p[:, 1] + 0.6) * 11 + p[:, 2] * 2.0) > 0.35) - 0.7) for k, r in enumerate((5.6, 3.1))] and s.group(f, 0.2) and s.ring((0, -0.6, 4.4), 5.4, 1.3, "bread", tone=0.9, tex=lambda p, n, a: 1.0 * (np.sin(np.arctan2(p[:, 0], p[:, 1] + 0.6) * 11 - p[:, 2] * 2.0) > 0.35) - 0.7); s.group(f, 0.3); s.bent((4.8, 1.6, 4.8, 1.2), (7.0, 4.0, 3.0, 1.2), (3.6, 7.4, 0.8, 1.0), "bread", tone=0.9)
    elif name == "cheese": s.turned((0, 0, 0), [(0.4, 6.2), (5.6, 6.2)], "red", tone=0.2).box((4.6, 4.6, 3.0), (5.0, 5.6, 7.0), "cheese", soft=0.1, op=CUT, k=0.1, tone=0.3, yaw=24); s.group(f, 0.2); s.turned((0, 0, 0), [(5.4, 5.6), (6.0, 5.4)], "cheese", tone=0.7).box((4.6, 4.6, 3.0), (5.0, 5.6, 7.0), "cheese", soft=0.1, op=CUT, k=0.1, tone=0.3, yaw=24); [s.egg((x, y, z), (r, r, r * 0.8), "cheese", tone=-1.8) for x, y, z, r in ((-2.6, 1.0, 5.8, 1.1), (1.0, -3.0, 5.8, 0.9), (-1.6, 3.4, 2.8, 1.0))]
    elif name == "spice": s.turned((0, 0, 0), [(0.4, 3.2), (2.0, 5.2), (4.6, 6.2)], "wood", tone=0.4); s.group(f, 0.5); s.turned((0, 0, 0), [(4.4, 5.4), (6.2, 4.4), (10.4, 0.6)], "flame", tone=-1.8, tex=lambda p, n, a: 1.2 * (np.sin(p[:, 0] * 2.3 + p[:, 2] * 1.7) * np.sin(p[:, 1] * 2.1 - p[:, 2]) > 0.55))
    elif name == "music": s.box((0, 0, 3.2), (5.2, 4.0, 2.8), "wood", soft=0.5, tone=-0.2); s.group(f, 0.3); s.box((0, 0, 6.6), (5.4, 4.2, 0.6), "wood", soft=0.4, tone=1.2); s.limb((5.4, 1.4, 3.6, 0.6), (7.4, 1.4, 3.6, 0.6), "brass"); s.limb((7.2, 1.4, 3.6, 0.5), (7.2, 1.4, 6.6, 0.8), "brass", tone=0.6); s.group(f, 0.6); s.egg((-0.2, 0.0, 9.0), (1.5, 1.2, 2.0), "white").egg((-0.2, 0.2, 12.0), (1.2, 1.2, 1.2), "white", tone=0.3); s.group(f, 0.3); s.turned((-0.2, 0, 0), [(7.0, 2.8), (8.6, 1.6), (9.6, 0.9)], "red", tone=0.6)
    elif name == "egg": s.egg((0, 0, 6.0), (4.6, 4.4, 5.8), "blue", tone=0.9, tex=lambda p, n, a: 1.5 * (np.sin(p[:, 0] * 1.7 + 1.3 * np.sin(p[:, 2] * 1.1)) * np.sin(p[:, 2] * 1.5 + 0.9) > 0.45)); s.group(f, 0.4); [s.bent((5.6 * math.sin(a), 5.0 * math.cos(a), 0.6, 0.9), (6.0 * math.sin(a + 0.5), 5.4 * math.cos(a + 0.5), 1.6, 0.9), (5.6 * math.sin(a + 1.0), 5.0 * math.cos(a + 1.0), 0.6, 0.6), "bread", tone=0.3 + 0.4 * (k % 2)) for k, a in enumerate(np.linspace(0, 5.4, 7))]
    elif name == "mug": s.turned((0, 0, 0), [(0.2, 3.8), (7.6, 3.6)], "wood", tone=0.2, tex=lambda p, n, a: -0.9 * ((np.mod(np.arctan2(p[:, 0], p[:, 1]) * 3.4, 1) < 0.2) & (n[:, 2] < 0.6))); s.group(f, 0.3); [s.ring((0, 0, z), 3.7, 0.5, "iron", tone=0.4) for z in (1.8, 6.0)]; s.ring((4.4, 0, 4.0), 2.2, 0.7, "wood", pitch=90, tone=0.5); s.group(f, 1.0); [s.egg((x, y, z), (1.9, 1.8, 1.5), "white", tone=0.6) for x, y, z in ((-1.6, 0.4, 8.6), (1.4, 0.8, 8.8), (0.0, -0.6, 9.8))]
    elif name == "stew": s.turned((0, 0, 0), [(0.4, 2.8), (2.4, 4.8), (5.0, 5.6)], "red", tone=0.1); s.group(f, 0.4); s.disc((0, 0, 5.2), 4.8, 0.5, "bread", tone=-0.6); [s.egg((x, y, 5.9), (1.3, 1.2, 0.9), c, tone=0.6) for x, y, c in ((-2.0, 1.2, "flame"), (1.6, 2.0, "leaf"), (0.6, -1.6, "bread"), (2.8, -0.2, "flame"))]
    elif name == "boot": s.bent((-1.0, 0, 11.0, 2.7), (-1.2, 0, 5.4, 2.6), (-0.6, 0, 2.4, 2.6), "wood", tone=-0.2).limb((-0.4, 0.6, 2.0, 2.2), (4.6, 1.4, 1.8, 2.1), "wood"); s.group(f, 0.3); s.ring((-1.0, 0, 12.4), 2.5, 0.8, "cloth", tone=0.4); [s.limb((0.6, 2.4, 6.0 + 2 * k, 0.4), (-2.6, 2.4, 6.6 + 2 * k, 0.4), "cloth", tone=0.6) for k in range(2)]
    elif name == "ring": s.ring((0, 0, 5.0), 3.8, 0.9, "brass", pitch=78, tone=0.4); s.group(f, 0.3); s.egg((0, 0.6, 10.0), (2.2, 1.8, 2.0), "glass", tone=0.6)
    elif name == "wool": s.limb((-6.2, 1.0, 13.4, 0.5), (3.0, 0.6, 5.0, 0.5), "wood", tone=1.4).limb((6.2, 1.0, 13.0, 0.5), (-2.0, 0.6, 5.2, 0.5), "wood", tone=1.0); s.group(f, 0.2); s.egg((0, 1.2, 5.0), (5.4, 5.2, 5.0), "red", tone=0.5, tex=lambda p, n, a: 1.0 * (np.sin(np.where(p[:, 0] + 0.6 * p[:, 2] > 3.2, p[:, 0] - p[:, 2], p[:, 0] * 0.6 + p[:, 2]) * 2.0) > 0.2) - 0.5)
    n = int(round(16 * big)); foot = int(round(14 * big)); im, _ = seen(s, d, canvas=(n, n, foot, n // 2)); return {(r + foot, c + n // 2): t for (r, c), t in im.items()}


ROWS = {  # small pictures, by rows: the coin, and what stands before each thing one can say
    "coin": (["..eeee..", ".eLyyye.", "eLyddyye", "eLydyyyo", "eyydyyyo", "eyyddyoo", ".eyyyoo.", "..eooo.."], dict(e="#b9762a", L="#fff2ae", y="#f6c648", d="#c88a2e", o="#d99a34")),
    "say": ([".wwwwwww.", "wwwwwwwww", "wwdwdwdww", "wwwwwwwww", ".wwwwwww.", "..ww.....", ".ww......"], dict(w="#f6eedc", d="#6b6a8a")),
    "map": (["pp.qq.pp.", "pppqqqppp", "pgpqqqprp", "ppgqqrppp", "pppgqqrpp", "pppqqqppp", ".pp.qq.pp"], dict(p="#ecd9a6", q="#cdb27a", g="#549a3f", r="#d8483a")),
    "gift": ([".rr...rr.", "..rr.rr..", "bbbbrbbbb", "bbbbrbbbb", ".cccrccc.", ".cccrccc.", ".cccrccc."], dict(r="#f6c648", b="#e2574a", c="#b13a40")),
    "bye": (["..oooooo.", "..oddddo.", "..oddddo.", "..oddddo.", "..odddyo.", "..oddddo.", "..oddddo.", "..oddddo."], dict(o="#d39a54", d="#82482e", y="#ffd95a")),
    "sword": ([".......ww", "......wwv", ".....wwv.", "b...wwv..", "bb.wwv...", ".bbwv....", "..bb.....", ".h.bb....", "h........"], dict(w="#f6f8ff", v="#8f92ad", b="#d9a23c", h="#82482e")),
    "heart": ([".ee...ee.", "eLme.emme", "eLmmmmmmd", "emmmmmmmd", ".emmmmmd.", "..emmmd..", "...emd...", "....d...."], dict(L="#f26a1c", m="#c8381f", d="#7a1f2b", e="#c8381f")),
    "drop": (["....e....", "...emm...", "..eLmmm..", "..eLmmd..", ".emmmmmd.", ".emmmmmd.", "..emmmd..", "...ddd..."], dict(L="#7cd2f4", m="#3f9fdc", d="#2c6cae", e="#3f9fdc")),
    "moon": (["..yyy.", ".yyy..", "yyy...", "yyy...", ".yyy.y", "..yyy."], dict(y="#ffd95a")),
    "point": (["w.......", "ww......", "www.....", "wwww....", "wwwww...", "wwwwww..", "wwwwwww.", "wwwwdddd", "wwdwd...", "wd.wd...", "d...wd..", "....wd..", ".....d.."], dict(w="#f6eedc", d="#9a8c90")),
}


class Page:
    """A window of the game: what is seen in it, and what is laid over that."""
    def __init__(self, back): self.a = np.array(back, float); self.H, self.W = self.a.shape[:2]

    def fill(self, x, y, w, h, c, k=1.0): x0, y0, x1, y1 = max(0, x), max(0, y), min(self.W, x + w), min(self.H, y + h); self.a[y0:y1, x0:x1] += (np.array(c, float) - self.a[y0:y1, x0:x1]) * k

    def panel(self, x, y, w, h, k=235 / 255): self.fill(x, y, w, h, STONE[0], k); self.fill(x, y, w, 1, STONE[3]); self.fill(x, y, 1, h, STONE[3]); self.fill(x, y + h - 1, w, 1, STONE[1]); self.fill(x + w - 1, y, 1, h, STONE[1])

    def well(self, x, y, mark="", size=20):
        a, b, inside = {"held": (PALE, PALE, INK), "over": (STONE[1], STONE[4], STONE[1])}.get(mark, (STONE[1], STONE[3], INK)); s = size; self.fill(x + 1, y + 1, s - 2, s - 2, inside, 0.8); self.fill(x + 1, y, s - 2, 1, a); self.fill(x, y + 1, 1, s - 2, a); self.fill(x + 1, y + s - 1, s - 2, 1, b); self.fill(x + s - 1, y + 1, 1, s - 2, b)

    def button(self, x, y, w, h, text, over=False, mark=None): self.fill(x, y, w, h, STONE[2] if over else STONE[1]); self.fill(x, y, w, 1, STONE[4] if over else STONE[3]); self.fill(x, y, 1, h, STONE[4] if over else STONE[3]); self.fill(x, y + h - 1, w, 1, STONE[0]); self.fill(x + w - 1, y, 1, h, STONE[0]); n = wide(text) + (11 if mark else 0); u = x + (w - n) // 2; (self.rows(u, y + (h - 8) // 2, mark), self.text(u + 11, y + h // 2 + 2, text)) if mark else self.text(u, y + h // 2 + 2, text)

    def text(self, x, y, s, c=PALE, ring=True, right=False, middle=False):
        """A line of the game's letters, its foot at y; ringed in ink, as the game's are."""
        from PIL import Image, ImageDraw, ImageFont
        f = ImageFont.truetype(FONT, 8); im = Image.new("L", (int(f.getlength(s)) + 6, 14), 0); d = ImageDraw.Draw(im); d.fontmode = "1"; d.text((2, 3), s, font=f, fill=255); m = np.asarray(im) > 128
        x -= wide(s) if right else wide(s) // 2 if middle else 0; r = np.zeros_like(m)
        for i in (-1, 0, 1):
            for j in (-1, 0, 1): r |= np.roll(np.roll(m, i, 0), j, 1)
        for mask, col in ((r & ~m, INK), (m, c)) if ring else ((m, c),):
            for v, u in np.argwhere(mask):
                p, q = y + v - 10, x + u - 2
                if 0 <= p < self.H and 0 <= q < self.W: self.a[p, q] = col

    def rows(self, x, y, name, dim=1.0):
        rows, tones = ROWS[name]
        for r, line in enumerate(rows):
            for c, ch in enumerate(line):
                if ch != "." and 0 <= y + r < self.H and 0 <= x + c < self.W: self.a[y + r, x + c] = np.array(hx(tones[ch])) * dim

    def lay(self, x, y, im, dim=1.0, crop=None):
        """A picture: {(row, column): colour}, or rows of colours and what of it is filled."""
        for (r, c), t in (im.items() if isinstance(im, dict) else (((r, c), im[0][r, c]) for r, c in np.argwhere(im[1]))):
            if 0 <= y + r < self.H and 0 <= x + c < self.W and (crop is None or (crop[0] <= x + c < crop[2] and crop[1] <= y + r < crop[3])): self.a[y + r, x + c] = np.array(t, float) * dim

    def glow(self, x, y, r, c, k): yy, xx = np.mgrid[0:self.H, 0:self.W]; d = np.clip(1 - np.hypot(xx - x, yy - y) / r, 0, 1); self.a += (np.array(c, float) * k) * (np.floor(d * 7) / 7)[..., None]

    def save(self, path, k=4): from PIL import Image; Image.fromarray(np.clip(self.a, 0, 255).astype(np.uint8)).resize((self.W * k, self.H * k), 0).save(path)


def wide(s):
    from PIL import ImageFont
    return int(ImageFont.truetype(FONT, 8).getlength(s))


def broken(s, w):
    """A sentence in lines no wider than w."""
    out = [""]
    for word in s.split():
        if out[-1] and wide(out[-1] + " " + word) > w: out.append(word)
        else: out[-1] = (out[-1] + " " + word).strip()
    return out


def vitals(p, hearts=10, drops=10):
    for k in range(10): p.rows(5 + 10 * k, 4, "heart", 1.0 if k < hearts else 0.35); p.rows(5 + 10 * k, 15, "drop", 1.0 if k < drops else 0.35)


def purse(p, x, y, n): s = str(n); p.text(x, y, s, GAIN, right=True); p.rows(x - wide(s) - 11, y - 8, "coin")


def back(who, x, y, w=W, h=H, picture="evening"):
    """What a window shows of the place, from its upper left corner."""
    return L.peopled(who, picture=picture)[y:y + h, x:x + w]


# ---------------------------------------------------------------------------------------------------- the windows

def without(*names): return [q for q in L.HALL if q[0] not in names]


def speech(p, x, y, name, trade, stays, mood=None):
    """Who is speaking, over what they say."""
    p.text(x, y, name, GAIN); p.text(x + wide(name) + 5, y, trade, STONE[4]); n = wide(name) + 5 + wide(trade) + 7
    if stays: p.rows(x + n, y - 7, "moon"); p.text(x + n + 8, y, stays, STONE[4])


def talk(out, k=4):
    """Talking to somebody: they lean into the window, one line at a time, and what one can say."""
    x0, y0 = 297, 158; who = without("explorer", "tilde", "knud") + [("explorer", "side", 484, 252, None, {}), ("bo", "west", 512, 252, None, dict(hands={1: "give"})), ("tilde", "side", 560, 262, None, dict(step=0.1, beat=0.1))]
    p = Page(back(who, x0, y0)); p.a *= 0.93; vitals(p, 9, 7); purse(p, W - 8, 13, 84)
    x, y, w, h = 47, 168, 333, 67; p.panel(x, y, w, h)
    p.fill(x + 4, y + 4, 74, h - 8, hx("#4a3038")); yy, xx = np.mgrid[0:h - 8, 0:74]; glow = np.floor(np.clip(1 - np.hypot(xx - 28, (yy - 26) * 1.1) / 58, 0, 1) * 5) / 5; p.a[y + 4:y + h - 4, x + 4:x + 78] += glow[..., None] * np.array((66, 36, 24.0)); p.fill(x + 4, y + 4, 74, 1, STONE[1]); p.fill(x + 4, y + 4, 1, h - 8, STONE[1]); p.fill(x + 4, y + h - 5, 74, 1, STONE[3]); p.fill(x + 77, y + 4, 1, h - 8, STONE[3])
    face = A.portrait("bo", way="west", wide=82, high=92, up=0.60, mouth="open"); p.lay(x + 1, y + h - 5 - 92, face, crop=(x + 5, 0, x + 77 + 8, y + h - 5))
    tx = x + 86; speech(p, tx, y + 13, "Bo", "draws maps", "2 days left")
    for n, line in enumerate(broken("I got lost eleven times today. The last time I came to a lake that sings. I drew it with my eyes shut.", 128)): p.text(tx, y + 27 + 10 * n, line)
    bx = x + w - 108
    for n, (mark, say) in enumerate((("map", "Where is that lake?"), ("coin", "What do you sell?"), ("say", "Tell me more"), ("gift", "This is for you"), ("bye", "Goodbye"))): p.button(bx, y + 4 + 12 * n, 104, 11, "", over=n == 0); p.rows(bx + 3, y + 6 + 12 * n - (1 if mark in ("coin", "bye") else 0), mark); p.text(bx + 16, y + 12 + 12 * n, say, PALE if n == 0 else STONE[5])
    p.rows(bx + 84, y + 11, "point"); p.save(out, k)


def framed(p, x, y, w, h, base="#4a3038", warm=(66, 36, 24.0)):
    """The little stage a portrait stands on: warm behind them, darker to its corners."""
    p.fill(x, y, w, h, hx(base)); yy, xx = np.mgrid[0:h, 0:w]; g = np.floor(np.clip(1 - np.hypot(xx - w * 0.38, (yy - h * 0.42) * 1.1) / (0.78 * w), 0, 1) * 5) / 5; p.a[y:y + h, x:x + w] += g[..., None] * np.array(warm); p.fill(x, y, w, 1, STONE[1]); p.fill(x, y, 1, h, STONE[1]); p.fill(x, y + h - 1, w, 1, STONE[3]); p.fill(x + w - 1, y, 1, h, STONE[3])


def owned(name):
    """A thing of the game's own, as it lies in the bag."""
    import look_items as I
    if not hasattr(owned, "all"): here = os.getcwd(); os.chdir(L.S.HERE + "/../.."); owned.all = dict(I.goods()); os.chdir(here)
    q = owned.all[name]; return {(int(r), int(c)): tuple(int(v) for v in q.rgb[r, c]) for r, c in np.argwhere(q.on)}


def from_the_game(shot, x, y, w, h):
    """A piece of one of the game's own pictures of its window, at its own size."""
    from PIL import Image
    return np.asarray(Image.open(os.path.join(L.HERE, "..", "..", "build", "shots", shot)).convert("RGB"), float)[1::3, 1::3][y:y + h, x:x + w]


def bag(p, x, y, things, coins):
    """The player's own bag, as it is, with what they earn beside it."""
    piece = from_the_game("interface/02-the-bag-open.png", 100, 141, 226, 98); p.a[y:y + 98, x:x + 226] = piece; p.panel(x, y, 226, 98, 1.0)
    for r in range(4):
        for c in range(10): p.well(x + 4 + 22 * c, y + 4 + 22 * r + (4 if r == 3 else 0), "held" if (r, c) == (3, 1) else "")
    p.fill(x + 4, y + 70, 218, 1, STONE[1]); hot = from_the_game("interface/02-the-bag-open.png", 100, 141, 226, 98)
    for c in (0, 1, 3): u, v = 4 + 22 * c, 74; p.a[y + v + 1:y + v + 19, x + u + 1:x + u + 19] = hot[v + 1:v + 19, u + 1:u + 19]
    for (r, c), (what, n, dim) in things.items():
        u, v = x + 4 + 22 * c, y + 4 + 22 * r + (4 if r == 3 else 0); p.lay(u + 2, v + 2, goods(what) if what in GOODS else owned(what), dim)
        if n > 1: p.text(u + 19, v + 18, str(n), right=True)


GOODS = ("lantern", "bell", "pan", "rope", "cheese", "spice", "music", "egg", "mug", "stew", "boot", "ring", "wool")


def trade(out, k=4):
    """Trading: what they have with them this time, what the player has, and the one thing looked at. What they are short of they pay double for."""
    x0, y0 = 402, 436; who = [("mikkel", "front", 454, 541, 542, dict(hands={1: "wide"}, mouth="open")), ("explorer", "back", 449, 581, None, {}), ("ida", "side", 486, 584, None, {})]
    p = Page(back(who, x0, y0)); vitals(p, 10, 8); x = 106; y = 34
    p.panel(x, y, 226, 104); framed(p, x + 4, y + 4, 74, 96); face = A.portrait("mikkel", wide=92, high=128, up=0.66, big=2.5, mouth="open"); p.lay(x - 5, y + 99 - 128, face, crop=(x + 5, 0, x + 85, y + 99))
    tx = x + 84; speech(p, tx, y + 13, "Mikkel", "pedlar", "3 days left")
    for n, l in enumerate(broken("Everything must go! Not the egg. No, you know what? The egg too.", 134)): p.text(tx, y + 25 + 9 * n, l)
    for n, (what, cost) in enumerate((("lantern", 24), ("rope", 6), ("pan", 18), ("bell", 8), ("egg", 60), ("music", 45), ("cheese", 5), ("spice", 9), ("wool", 7), ("mug", 4), ("ring", 95), ("boot", 2))):
        u, v = tx - 1 + 23 * (n % 6), y + 40 + 32 * (n // 6); p.well(u, v, "held" if what == "egg" else ""); p.lay(u + 2, v + 2, goods(what)); s = str(cost); p.text(u + 10 + 5, v + 29, s, GAIN if cost <= 84 else STONE[4], middle=True); c = "coin"; p.a[v + 23:v + 28, u + 10 - wide(s) // 2 - 3:u + 10 - wide(s) // 2 + 2] = p.a[v + 23:v + 28, u + 10 - wide(s) // 2 - 3:u + 10 - wide(s) // 2 + 2]; dot(p, u + 10 - wide(s) // 2 - 3, v + 23, cost <= 84)
    bag(p, x, 141, {(0, 0): ("wood", 12, 1), (0, 1): ("stone", 30, 1), (0, 2): ("moss", 8, 1), (0, 3): ("mushroom", 6, 1), (0, 4): ("ember", 4, 1), (0, 5): ("gel", 9, 1), (0, 6): ("blossom", 3, 1), (1, 0): ("bloom", 5, 1), (1, 1): ("stew", 2, 1), (3, 4): ("stone", 30, 1), (3, 5): ("moss", 12, 1), (3, 6): ("wood", 6, 1)}, 84)
    # what he is short of, and what he pays for it
    u, v = x + 4 + 22 * 4, 145; p.well(u, v, "over"); p.lay(u + 2, v + 2, owned("ember")); p.text(u + 19, v + 18, "4", right=True)
    # the one looked at
    cx, cw = x + 229, 86; p.panel(cx, y, cw, 205); framed(p, cx + 4, y + 4, cw - 8, 58, "#2c2a48", (52, 48, 78.0)); im = goods("egg", 2.6); p.glow(cx + cw // 2, y + 36, 24, (90, 96, 130), 0.35); p.lay(cx + cw // 2 - 21, y + 14, im); p.text(cx + 6, y + 75, "Strange egg", GAIN)
    for n, l in enumerate(broken("It is warm. It was cold when he bought it. Something in there knocks back.", cw - 12)): p.text(cx + 6, y + 87 + 9 * n, l, PALE)
    p.button(cx + 5, y + 146, cw - 10, 15, "Buy   60", True); p.rows(cx + 48, y + 149, "coin")
    p.fill(cx + 5, y + 166, cw - 10, 1, STONE[1]); p.text(cx + 6, y + 178, "He pays double:", WARN); p.lay(cx + 6, y + 182, owned("ember")); p.rows(cx + 26, y + 187, "coin"); p.text(cx + 37, y + 195, "14 each"); purse(p, x + 222, y - 3, 84); p.rows(cx + 62, y + 152, "point"); p.save(out, k)


def dot(p, x, y, on=True):
    """A coin as small as it gets."""
    for r, line in enumerate((".LL.", "LyyO", "LyyO", ".OO.")):
        for c, ch in enumerate(line):
            if ch != ".": p.a[y + r, x + c] = np.array(hx(dict(L="#fff2ae", y="#f6c648", O="#b9762a")[ch])) * (1 if on else 0.55)


if __name__ == "__main__":
    globals()[sys.argv[1]](sys.argv[2], *map(int, sys.argv[3:]))
