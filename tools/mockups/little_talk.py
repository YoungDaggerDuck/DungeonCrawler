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
    x0, y0 = 300, 166; who = without("explorer", "tilde") + [("explorer", "side", 509, 271, None, {}), ("bo", "west", 537, 271, None, dict(hands={1: "give"})), ("tilde", "back", 622, 166, None, dict(hands={1: "give"}))]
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
    p.fill(x + 4, y + 70, 218, 1, STONE[1]); hot = from_the_game("crafting/04-the-crafting-window-at-the-workbench.png", 100, 141, 226, 98)
    for c in (0, 1, 3): u, v = 4 + 22 * c, 74; p.a[y + v + 1:y + v + 19, x + u + 1:x + u + 19] = hot[v + 1:v + 19, u + 1:u + 19]
    for (r, c), (what, n, dim) in things.items():
        u, v = x + 4 + 22 * c, y + 4 + 22 * r + (4 if r == 3 else 0); p.lay(u + 2, v + 2, goods(what) if what in GOODS else owned(what), dim)
        if n > 1: p.text(u + 19, v + 18, str(n), right=True)


GOODS = ("lantern", "bell", "pan", "rope", "cheese", "spice", "music", "egg", "mug", "stew", "boot", "ring", "wool")


def trade(out, k=4):
    """Trading: what they have with them this time, what the player has, and the one thing looked at. What they are short of they pay double for."""
    x0, y0 = 402, 436; who = [("mikkel", "front", 454, 541, 542, dict(hands={1: "wide"}, mouth="open")), ("explorer", "back", 449, 581, None, {}), ("ida", "side", 486, 584, None, {})]
    p = Page(back(who, x0, y0)); vitals(p, 10, 8); x = 106; y = 34
    p.panel(x, y, 226, 104); framed(p, x + 4, y + 4, 74, 96); face = A.portrait("mikkel", wide=92, high=128, up=0.70, big=3.0, mouth="open"); p.lay(x - 5, y + 99 - 128, face, crop=(x + 5, 0, x + 85, y + 99))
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
    p.button(cx + 5, y + 146, cw - 10, 15, "", True); p.text(cx + 12, y + 156, "Buy for 60"); p.rows(cx + 56, y + 149, "coin")
    p.fill(cx + 5, y + 166, cw - 10, 1, STONE[1]); p.text(cx + 6, y + 178, "He pays double:", WARN); p.lay(cx + 6, y + 182, owned("ember")); p.rows(cx + 26, y + 187, "coin"); p.text(cx + 37, y + 195, "14 each"); purse(p, x + 222, y - 3, 84); p.rows(cx + 66, y + 153, "point"); p.save(out, k)


S_ = lambda a, b: ((a * 374761393 + b * 668265263) ^ ((a * 374761393 + b * 668265263) >> 13)) % 1009 / 1009.0
PAPER = ramp("a07c58 c4a274 dcc094 ecd8b0 f6e8c8 fdf5dd fffbee"); WRITTEN = hx("#5a3a34"); FAINT = hx("#a5825e")


def sheet_of_paper(p, x, y, w, h, tilt=0, tone=0, pin="#d8483a"):
    """A note pinned up: a little askew, its light edge up and to the left, its shade on the boards, a pin with a head like a bead."""
    vv, uu = np.mgrid[y - 6:y + h + 8, x - 6:x + w + 8]; k = math.radians(tilt); inside = lambda u, v: ((u - x - w / 2) * math.cos(k) + (v - y - h / 2) * math.sin(k) + w / 2, -(u - x - w / 2) * math.sin(k) + (v - y - h / 2) * math.cos(k) + h / 2); keep = lambda m: m & (vv >= 0) & (vv < p.H) & (uu >= 0) & (uu < p.W)
    c, r = inside(uu - 2.0, vv - 2.0); m = keep((c >= 0) & (c < w) & (r >= 0) & (r < h)); p.a[vv[m], uu[m]] *= 0.55; c, r = inside(uu + 0.0, vv + 0.0); m = keep((c >= 0) & (c < w) & (r >= 0) & (r < h)); t = 4.0 + tone + 1.0 * ((r < 1) | (c < 1)) - 1.0 * ((r >= h - 1) | (c >= w - 1))
    p.a[vv[m], uu[m]] = PAPER[np.clip(np.round(t), 0, 6).astype(int)][m]; q = np.array(hx(pin), float); cx, cy = x + w // 2, y + 3; p.a[cy + 1:cy + 3, cx:cx + 3] *= 0.7; p.a[cy - 1:cy + 2, cx - 1:cx + 2] = q; p.a[cy - 1, cx - 1] = q * 0.4 + 153; p.a[cy + 1, cx + 1] = q * 0.6


def scribble(p, x, y, w, lines, seed=0):
    """Writing too small to read."""
    for n in range(lines):
        c = 0; end = w - (seed * 5 + n * 7) % (w // 3 + 1) if n == lines - 1 else w
        while c < end:
            long = 2 + (c * 7 + n * 5 + seed) % 5; p.a[y + 3 * n, x + c:x + min(c + long, end)] = FAINT; c += long + 1


def wall_of_boards(p, x, y, w, h):
    """The notice board as one stands before it: boards within a frame, and its little red roof."""
    W_ = L.WOOD
    for r in range(h):
        for c in range(w):
            plank = r // 17; seam = r % 17 == 0; e = min(c, w - 1 - c, r, h - 1 - r); knot = ((c + plank * 53) % 71 - 35) ** 2 / 14.0 + ((r % 17) - 9) ** 2 / 3.0
            t = 2.0 + 0.5 * ((plank * 7 + (c + plank * 31) // 83) % 3) + (0.55 if S_(c // 13 + 7 * (r % 17), r) > 0.80 else 0) - (1.6 if seam else 0) - (0.9 if knot < 2.0 and plank % 3 == 1 else 0) + (0.5 if r % 17 == 1 else 0)
            if e < 6: t = 3.4 + (1.2 if (c < 6 and c == 0) or (r < 6 and r == 0) else 0) - (1.6 if e == 5 else 0) - (1.0 if r > h - 3 or c > w - 3 else 0)
            elif e < 9 and (r < 10 or c < 9): t -= 0.9
            p.a[y + r, x + c] = W_[int(np.clip(round(t), 0, 6))]
    for cx, cy in ((x + 3, y + 3), (x + w - 5, y + 3), (x + 3, y + h - 5), (x + w - 5, y + h - 5)): p.a[cy:cy + 2, cx:cx + 2] = hx("#8f92ad"); p.a[cy + 1, cx + 1] = hx("#4c4767")
    R_ = L.RED
    for c in range(-6, w + 6):                                                                                      # the roof: two slopes, three rows of shingles, a board along its ridge
        up = int(round(9 * (1 - abs(c - w / 2) / (w / 2 + 6))))
        for r in range(-2, 18):
            if r > 15 and (c + 7) % 10 in (0, 9): continue
            row = max(0, r) // 6; u = (c + 5 * (row % 2) + 40) % 10; t = 3.6 - 0.5 * row + (1.2 if r % 6 == 0 else 0) - (1.7 if r % 6 == 5 or u == 0 else 0) + (0.5 if u in (2, 3) and r % 6 == 2 else 0) + 0.4 * (((c + 5 * (row % 2) + 40) // 10 * 7 + row * 3) % 3 - 1) - (0.5 if c > w / 2 else 0); a = y - 10 + r - up, x + c
            if 0 <= a[0] < p.H and 0 <= a[1] < p.W: p.a[a] = W_[4 if r == -2 else 2] if r < 0 else R_[int(np.clip(round(t), 0, 6))]
    p.a[y + 4:y + 7, x + 6:x + w - 6] *= 0.7


def board(out, k=4):
    """The notice board: who wants what. A note one takes is followed at the edge of the window, and one goes back to whoever wrote it."""
    x0, y0 = 440, 16; p = Page(back(without("explorer", "frode") + [("explorer", "back", 520, 126, None, {}), ("frode", "side", 524, 183, 174, dict(sit=True))], x0, y0)); p.a *= 0.86; vitals(p, 10, 9); purse(p, 126, 13, 84)
    x, y, w, h = 146, 27, 272, 204; wall_of_boards(p, x, y, w, h)
    notes = ((0, 0, 48, 52, 1, 0, "#d8483a", "mushroom", 20), (1, 0, 46, 50, -2, -1, "#f0b43c", "lantern", 35), (2, 0, 47, 48, 1, 1, "#6fa84a", "boot", 12), (0, 1, 46, 48, -1, -1, "#4a86c8", "blossom", 15), (1, 1, 50, 54, 2, 1, "#d8483a", "heart", 0), (0, 2, 50, 46, 2, 0, "#f0b43c", "cat", 0), (1, 2, 46, 48, -1, 0, "#6fa84a", "ring", 50))
    for n, (c, r, a, b, tilt, tone, pin, what, coins) in enumerate(notes):
        if c == 2: continue
        u, v = x + 14 + 56 * c + (n * 5) % 4, y + 14 + 62 * r + (n * 3) % 5; sheet_of_paper(p, u, v, a, b, tilt * 1.2, tone, pin)
        if what == "heart": [p.lay(u + 7 + 18 * i, v + 6, owned(q)) for i, q in enumerate(("bloom", "blossom"))]; p.rows(u + a // 2 - 5, v + 24, "heart")
        elif what == "cat": cat(p, u + 13, v + 9)
        else: p.lay(u + a // 2 - 8, v + 7, goods(what) if what in GOODS else owned(what))
        scribble(p, u + 7, v + 27 + (8 if what in ("heart", "cat") else 0), a - 14, 2 if what in ("heart", "cat") else 3, n)
        if coins: dot(p, u + a // 2 - 9, v + b - 11); p.text(u + a // 2 - 3, v + b - 5, str(coins), WRITTEN, ring=False)
    if True:                                                                                                        # the one that is looked at, taken down and held up
        u, v, a, b = x + 132, y + 10, 128, 185; sheet_of_paper(p, u, v, a, b, 0, 1, "#d8483a"); p.fill(u + 7, v + 8, a - 14, 62, hx("#6b4a3c")); framed(p, u + 7, v + 8, a - 14, 62, "#5a3a34", (70, 42, 26.0))
        face = A.portrait("berit", wide=96, high=100, up=0.60, big=2.5, mouth="smile"); p.lay(u - 4, v + 69 - 100, face, crop=(u + 8, v - 14, u + a, v + 69)); p.lay(u + 78, v + 22, {(r * 2 + i, c * 2 + j): t for (r, c), t in owned("mushroom").items() for i in (0, 1) for j in (0, 1)})
        p.text(u + 10, v + 84, "Eight mushrooms", WRITTEN, ring=False); p.fill(u + 9, v + 87, 74, 1, FAINT)
        for n, l in enumerate(broken("The red ones. NOT the blue ones. Last time the captain sang for two days.", a - 20)): p.text(u + 10, v + 99 + 10 * n, l, WRITTEN, ring=False)
        p.text(u + a - 12, v + 142, "Berit, in the kitchen", FAINT, ring=False, right=True); dot(p, u + 10, v + 154); p.text(u + 17, v + 159, "20", WRITTEN, ring=False); p.text(u + 30, v + 159, "and", FAINT, ring=False); p.lay(u + 48, v + 146, goods("stew")); p.button(u + 68, v + 150, 50, 14, "I'll do it", True); p.rows(u + 104, v + 158, "point")
        p.text(u + 10, v + 176, "You have 6 already", hx("#5d8a34"), ring=False)
    p.save(out, k)


def cat(p, x, y):
    """A cat, as Frode draws one."""
    for r, line in enumerate(("..#....#....", ".#.#..#.#...", ".#..##..#...", ".#......#..#", ".#.#..#.#.#.", ".#...#..#.#.", "..#.....##..", "..#......#..", "..#......#..", "...######...")):
        for c, ch in enumerate(line):
            if ch == "#": p.a[y + 2 * r:y + 2 * r + 2, x + 2 * c:x + 2 * c + 2] = WRITTEN


# ---------------------------------------------------------------------------------------------------- the Stranger's fight, told in pictures

def set_down(im, pic, x, y, dim=1.0, warm=(1.02, 0.96, 0.88), shade=None):
    """A picture stood somewhere in the place, with its shade."""
    if shade:
        for r in range(-6, 7):
            for c in range(-40, 41):
                if ((c - shade[0]) / shade[1]) ** 2 + (r / shade[2]) ** 2 <= 1: im[y + r, x + c] *= 0.58
    for (r, c), t in pic.items():
        if 0 <= y + r < im.shape[0] and 0 <= x + c < im.shape[1]: im[y + r, x + c] = np.array(t, float) * dim * np.array(warm)


def dusk(im, lights, floor=(0.34, 0.33, 0.56)):
    """The light gone: what is left of it, and a few lights in it, each (x, y, how far, its colour)."""
    yy, xx = np.mgrid[0:im.shape[0], 0:im.shape[1]]; k = np.ones(im.shape) * np.array(floor)
    for x, y, r, c in lights: d = np.floor(np.clip(1 - np.hypot(xx - x, (yy - y) * 1.15) / r, 0, 1) * 9) / 9; k += d[..., None] ** 1.2 * np.array(c)
    im *= np.minimum(k, 1.5)


def bubble(im, x, y, what):
    """Something said without words over somebody's head."""
    p = Page.__new__(Page); p.a, p.H, p.W = im, im.shape[0], im.shape[1]; w = 13
    for r in range(11):
        for c in range(w):
            if (r in (0, 10)) and c in (0, w - 1): continue
            im[y - 14 + r, x - w // 2 + c] = PALE if r < 9 else np.array(PALE) * 0.86
    im[y - 3, x - 1:x + 2] = np.array(PALE) * 0.86; im[y - 2, x] = np.array(PALE) * 0.8
    rows = {"!": ["ww", "ww", "ww", "ww", "..", "ww"], "?": [".ww.", "w..w", "..w.", ".w..", "....", ".w.."], "dice": ["wwwwww", "w.ww.w", "wwwwww", "w.ww.w", "wwwwww"], "shield": ["wwwwww", "ww..ww", "w....w", ".w..w.", "..ww.."], "heart": [".w.w.", "wwwww", "wwwww", ".www.", "..w.."], "note": ["..www", "..w.w", "..w.w", "www..", "www.."]}[what]; col = hx({"!": "#d8483a", "?": "#5a5f8a", "dice": "#7a4c36", "shield": "#4a6ca8", "heart": "#d8483a", "note": "#7a4c96"}[what])
    for r, line in enumerate(rows):
        for c, ch in enumerate(line):
            if ch == "w": im[y - 14 + 2 + r + (0 if len(rows) > 5 else 1), x - len(line) // 2 + c] = col


def feather(im, x, y, deg, lit=False):
    """One feather, flying or stuck in a board."""
    a = math.radians(deg); d = (math.cos(a), math.sin(a)); n = (-d[1], d[0]); tone = L.RAVENS
    for k in range(9):
        for m in (-1, 0, 1):
            if abs(m) == 1 and (k < 2 or k > 6): continue
            u, v = int(round(x + d[0] * (k - 4) + n[0] * m * 0.9)), int(round(y + d[1] * (k - 4) + n[1] * m * 0.9))
            if 0 <= v < im.shape[0] and 0 <= u < im.shape[1]: im[v, u] = tone[5 if m == 0 and k > 6 else 4 if m == 0 else 3 if m < 0 else 1]


def folk_at(im, who, x, y, way="front", hid=None, dim=1.0, warm=(1.02, 0.96, 0.88), shade=True, **pose):
    o, dress = L.PEOPLE[who](way, pose=L.Pose(**pose)); pic = {(r, c): t for (r, c), t in o.draw(dress).items() if hid is None or y + r < hid}; set_down(im, pic, x, y, dim, warm, (1, 9, 2.6) if shade and hid is None else None); return im


NIGHTBIRD = ramp("15152a 1b1c36 252848 32395f 46547c 66799e 98abc4")


def cold_candles(im, x, y, w, h):
    """Every flame in a part of the place turned blue."""
    a = im[y:y + h, x:x + w]; m = (a[..., 0] > 200) & (a[..., 0] - a[..., 2] > 60) & (a[..., 1] > 110) & (a[..., 0] > a[..., 1]); top = a[m].copy(); a[m] = np.stack([top[:, 0] * 0.42, top[:, 1] * 0.74, np.maximum(top[:, 0], 235)], -1)


def fight(out, k=3):
    """The Stranger, if one takes the chair before him: four moments."""
    x0, y0, w, h = 330, 90, 332, 222; panes = []; quiet = ("ulf", "hjalmar", "signe", "viggo", "liv", "gudrun", "knud", "frode", "agnete", "ebbe", "rosa", "osvald", "asta", "odd", "holger", "birger", "magnus", "dagny", "eske", "kaj", "yrsa", "tilde", "explorer", "stranger")
    # one: the chair is taken
    im = L.peopled(without("explorer", "tilde", "yrsa", "eske") + [("eske", "west", 397, 276, None, dict(sit=True, eyes="big")), ("yrsa", "west", 424, 297, None, {}), ("explorer", "back", 353, 313, 308, dict(sit=True)), ("tilde", "west", 505, 272, None, dict(hands={-1: "mouth"}, eyes="big"))]); dusk(im, [(366, 276, 90, (0.42, 0.44, 0.95)), (568, 130, 150, (0.75, 0.6, 0.35)), (436, 250, 70, (0.35, 0.28, 0.3))], (0.52, 0.48, 0.66)); cold_candles(im, 430, 236, 17, 17); g = Page(im); g.glow(364, 281, 16, (120, 140, 255), 0.5); g.glow(436, 248, 26, (90, 120, 255), 0.30)
    for x, y, what in ((397, 236, "!"), (477, 238, "?"), (420, 211, "?")): bubble(im, x, y, what)
    panes.append((im[190:190 + h // 2, 336:336 + w // 2].repeat(2, 0).repeat(2, 1), "Sit down across from him, and the candles burn blue."))
    # two: he gets up
    im = L.peopled([q for q in L.HALL if q[0] in ("frode", "agnete")]); dusk(im, [(492, 238, 130, (0.36, 0.40, 0.92)), (568, 130, 130, (0.7, 0.5, 0.25)), (478, 300, 50, (0.4, 0.34, 0.3))], (0.44, 0.40, 0.62)); cool = (0.90, 0.88, 1.02)
    folk_at(im, "holger", 408, 135, hid=114, warm=cool, eyes="big"); folk_at(im, "liv", 372, 156, "west", step=0.2, beat=0.2, warm=cool, eyes="big"); folk_at(im, "ulf", 384, 128, hid=114, warm=cool, eyes="big"); folk_at(im, "ebbe", 592, 232, "side", step=0.5, warm=cool, eyes="big"); folk_at(im, "rosa", 620, 222, "side", step=0.4, warm=cool, eyes="big"); folk_at(im, "magnus", 640, 172, "side", step=0.1, warm=cool); folk_at(im, "yrsa", 618, 178, "side", step=0.6, warm=cool, eyes="big"); folk_at(im, "kaj", 596, 186, "side", step=0.3, warm=cool); folk_at(im, "odd", 518, 306, "front", step=0.2, warm=cool, eyes="big"); folk_at(im, "asta", 497, 308, "front", step=0.7, warm=cool, eyes="big")
    for x in (406, 428, 446):                                                                                      # those under the long table: only their eyes
        for e in (0, 5): im[199:202, x + e:x + e + 2] = (250, 246, 226); im[200:202, x + e] = (44, 28, 44)
    folk_at(im, "tilde", 452, 292, "side", warm=cool, hands={1: "up"}); folk_at(im, "explorer", 474, 298, "back", hands={1: "up"}, holds={1: "sword"}, warm=cool); folk_at(im, "signe", 500, 296, "back", warm=cool); o, d = L.risen("front", spread=1.0, flap=0.3, high=3); set_down(im, o.draw(d, canvas=(112, 96, 78, 56)), 492, 246, 1.0, (1, 1, 1), (2, 17, 5)); g = Page(im); g.glow(492, 214, 44, (110, 120, 255), 0.28)
    for x, y, a in ((452, 226, 20), (536, 232, 160), (512, 262, 80), (440, 252, -30), (560, 214, 200)): feather(im, x, y, a)
    for x, y, what in ((452, 252, "shield"), (524, 144, "dice")): bubble(im, x, y, what)
    panes.append((im[y0:y0 + h, x0:x0 + w].copy(), "He gets up. Holger ducks behind the bar. Frode and Agnete finish their game."))
    # three: he comes apart
    im = L.peopled([q for q in L.HALL if q[0] in ("frode", "agnete")]); dusk(im, [(568, 130, 110, (0.62, 0.44, 0.22)), (488, 262, 74, (0.85, 0.66, 0.42)), (520, 200, 150, (0.20, 0.20, 0.30))], (0.40, 0.38, 0.60)); folk_at(im, "holger", 408, 137, hid=114, warm=cool, eyes="big"); folk_at(im, "explorer", 488, 268, "side", hands={1: "up"}, holds={1: "sword"}); folk_at(im, "signe", 462, 280, "side", warm=(0.98, 0.94, 0.94)); folk_at(im, "tilde", 510, 284, "side", hands={1: "up"}, warm=(0.98, 0.94, 0.94))
    birds = []; rnd = np.random.RandomState(5)
    for n in range(30): t = n / 30 * 2 * math.pi * 1.0 + rnd.uniform(-0.08, 0.08); rr = 1 + rnd.uniform(-0.20, 0.26); q = (492 + 122 * rr * math.cos(t), 214 + 64 * rr * math.sin(t), t, 10 + 14 * rnd.uniform()); far = math.hypot(q[0] - 488, (q[1] - q[3] - 246) * 1.0); birds += [q] if far > 34 and math.hypot(q[0] - 566, q[1] - q[3] - 240) > 34 else []
    for n, (x, y, t, up) in enumerate(sorted(birds, key=lambda q: q[1])):
        go = (-math.sin(t), math.cos(t)); way = "side" if go[0] > 0.45 else "west" if go[0] < -0.45 else "front" if go[1] > 0 else "back"; o, d = L.raven(way, (0.9, 0.4, -0.2, -0.7, 0.1)[n % 5], big=1.25); d = dict(d, feather=NIGHTBIRD); x, y = int(x), int(y)
        for r in range(-1, 2):
            for c in range(-6, 7):
                if (c / 6.5) ** 2 + (r / 1.7) ** 2 <= 1 and 0 <= y + r < 832: im[y + r, x + c] *= 0.72
        set_down(im, o.draw(d, canvas=(60, 60, 40, 30)), x, y - int(up), 1.0, (1, 1, 1))
    at = (566, 246); im[266:270, 556:577] *= 0.62; g = Page(im); g.glow(at[0], at[1], 40, (255, 140, 60), 0.34); o, d = L.raven("front", 0.55, eyes=True, big=2.0); set_down(im, o.draw(dict(d, feather=NIGHTBIRD), canvas=(90, 90, 56, 45)), at[0], at[1], 1.0, (1, 1, 1))
    for e in (-3, 2): im[at[1] - 5:at[1] - 3, at[0] + e:at[0] + e + 2] = (255, 196, 70); im[at[1] - 5, at[0] + e] = (255, 248, 200)
    g.glow(at[0], at[1] - 4, 13, (255, 130, 40), 0.42)
    for x, y, a in ((520, 246, 200), (536, 262, 190), (470, 238, 60), (446, 262, 30), (524, 286, 230), (474, 306, 90)): feather(im, x, y, a)
    panes.append((im[y0:y0 + h, x0:x0 + w].copy(), "He bursts into ravens. One of them has his eyes. Hit that one."))
    # four: he sits down again
    cheer = [q if q[0] in ("stranger", "frode", "agnete") else (q[0], q[1], q[2], q[3], q[4], dict(hands={1: "up"}, holds={1: "mug"}, mouth="open", eyes="smile")) for q in without("explorer", "tilde", "ebbe", "liv", "holger", "yrsa", "eske")]
    im = L.peopled(cheer + [("holger", "front", 408, 124, 114, dict(hands={-1: "up", 1: "up"}, holds={1: "mug"}, mouth="open", eyes="smile")), ("ebbe", "front", 570, 299, None, dict(own=True, beat=0.2)), ("liv", "side", 490, 200, None, dict(eyes="smile")), ("explorer", "back", 353, 313, 308, dict(sit=True, hands={1: "up"}, holds={1: "mug"})), ("tilde", "west", 392, 291, None, dict(hands={-1: "up"}, mouth="open", eyes="smile")), ("eske", "west", 397, 266, None, dict(mouth="open")), ("yrsa", "front", 448, 300, None, dict(eyes="smile"))]); g = Page(im)
    for x, y in ((346, 281), (349, 283), (344, 284), (351, 280)): dot(g, x, y)
    for x, y, what in ((436, 214, "heart"), (552, 264, "note"), (524, 144, "dice")): bubble(im, x, y, what)
    panes.append((im[y0:y0 + h, x0:x0 + w].copy(), "Beaten, he sits down again, pays for the glasses, and speaks for the first time."))
    gap, cap = 8, 20; sheet = np.zeros((2 * (h + cap) + gap * 2, 2 * w + 3 * gap, 3)); sheet[:] = hx("#1a1320"); p = Page(sheet)
    for n, (pic, line) in enumerate(panes): u, v = gap + (n % 2) * (w + gap), gap + (n // 2) * (h + cap); p.a[v:v + h, u:u + w] = pic; p.text(u + 2, v + h + 12, "%d" % (n + 1), GAIN); p.text(u + 12, v + h + 12, line)
    p.save(out, k)


def friend(out, k=4):
    """Somebody hired: they walk with the player, their face and hearts under the player's own, and what was promised to whom at the window's edge."""
    x0, y0 = 384, 470; who = [("explorer", "front", 542, 588, None, dict(step=0.15, beat=0.2)), ("signe", "front", 566, 612, None, dict(step=0.6, beat=0.5)), ("mikkel", "front", 454, 541, 542, dict(hands={1: "wave"}, mouth="smile")), ("nils", "side", 494, 612, None, dict()), ("jonas", "back", 600, 581, None, {}), ("pernille", "front", 611, 541, 542, dict(mouth="smile"))]
    p = Page(back(who, x0, y0)); vitals(p, 9, 10); purse(p, 126, 13, 54); beside(p, 5, 28, "signe", "Signe", 6, 8, "2 days"); follow(p, W - 104, 5, "Eight mushrooms", "Berit", "mushroom", "6 of 8"); follow(p, W - 104, 35, "The lake that sings", "Bo", None, "to the north-east")
    im = Page(p.a); bx, by = 572 - x0, 612 - y0 - 42; say = "Stay behind me."; n = wide(say) + 8; bx += 24; p.fill(bx - n // 2, by - 12, n, 13, PALE); p.fill(bx - n // 2 - 1, by - 11, n + 2, 11, PALE); p.fill(bx - n // 2, by + 1, n, 1, np.array(PALE) * 0.84); q = bx - 22; p.fill(q - 2, by + 1, 5, 2, PALE); p.fill(q - 1, by + 3, 3, 1, PALE); p.fill(q, by + 4, 1, 1, PALE); p.text(bx - n // 2 + 4, by - 2, say, WRITTEN, ring=False); hotbar(p); p.save(out, k)


def beside(p, x, y, who, name, hearts, of, stays):
    """Whoever walks with the player: a small face in a frame, a name, hearts, and for how long."""
    p.panel(x - 1, y - 1, 26 + max(72, 34 + wide(name) + wide(stays)), 26, 0.72); p.panel(x, y, 24, 24, 1.0); framed(p, x + 1, y + 1, 22, 22, "#4a3038", (56, 34, 24.0)); o, d = L.PEOPLE[who]("front", pose=L.Pose()); f = o.draw(d); top = min(r for r, c in f); mid = int(round(np.mean([c for r, c in f if r < top + 14]))); p.lay(x + 12 - mid, y + 2 - top, f, crop=(x + 2, y + 2, x + 22, y + 22)); p.text(x + 28, y + 8, name); p.rows(x + 28 + wide(name) + 6, y + 1, "moon"); p.text(x + 28 + wide(name) + 14, y + 8, stays, STONE[4])
    for k in range(of): heart(p, x + 28 + 8 * k, y + 13, k < hearts)


def heart(p, x, y, on=True):
    for r, line in enumerate((".L.m.", "LmmmO", "mmmmO", ".mmO.", "..O..")):
        for c, ch in enumerate(line):
            if ch != ".": p.a[y + r, x + c] = np.array(hx(dict(L="#ff8a50", m="#d8421f", O="#8a2320")[ch])) * (1 if on else 0.32)


def follow(p, x, y, what, whose, thing, how):
    """Something promised: what, to whom, and how far it has come."""
    p.panel(x, y, 100, 27, 0.72); p.text(x + 25, y + 11, what); p.text(x + 25, y + 22, how, GREEN); p.text(x + 96, y + 22, whose, STONE[4], right=True)
    if thing: p.lay(x + 4, y + 5, owned(thing))
    else:
        for r in range(17):                                                                                         # a needle that points there
            for c in range(17):
                d = math.hypot(r - 8, c - 8)
                if d < 8.4: p.a[y + 5 + r, x + 4 + c] = hx("#d9a23c") if d > 7.0 else hx("#f0e4c4") if d > 6 else hx("#e2d2a6")
        for q in range(-5, 6): u, v = x + 12 + int(round(q * 0.8)), y + 13 - int(round(q * 0.6)); p.a[v, u] = hx("#d8483a") if q > 0 else hx("#4c4767"); p.a[v, u + 1] = p.a[v, u]


def hotbar(p):
    x, y = (W - 218) // 2, H - 24; hot = from_the_game("crafting/04-the-crafting-window-at-the-workbench.png", 100, 141, 226, 98)
    for c in range(10): p.well(x + 22 * c, y, "held" if c == 0 else "")
    for c in (0, 1, 3): u = 4 + 22 * c; p.a[y + 1:y + 19, x + 22 * c + 1:x + 22 * c + 19] = hot[75:93, u + 1:u + 19]
    for c, (what, n) in {4: ("stone", 30), 5: ("moss", 12), 6: ("mushroom", 6), 8: ("stew", 2)}.items(): p.lay(x + 22 * c + 2, y + 2, goods(what) if what in GOODS else owned(what)); p.text(x + 22 * c + 19, y + 18, str(n), right=True)


def dot(p, x, y, on=True):
    """A coin as small as it gets."""
    for r, line in enumerate((".LL.", "LyyO", "LyyO", ".OO.")):
        for c, ch in enumerate(line):
            if ch != ".": p.a[y + r, x + c] = np.array(hx(dict(L="#fff2ae", y="#f6c648", O="#b9762a")[ch])) * (1 if on else 0.55)


if __name__ == "__main__":
    globals()[sys.argv[1]](sys.argv[2], *map(int, sys.argv[3:]))
