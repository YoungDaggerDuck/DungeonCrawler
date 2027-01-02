# The swords in the bag, drawn afresh (the owner, 30 December: "fix sword art in the inventory in general. Try to redraw from scratch and show me options!"). A blade lies along the diagonal, where a line of pixels is at its cleanest: a
# pixel is told by how far along it lies (from the pommel) and by which of the lines beside the middle one it is on, so an edge never saws. A blade has two sides that meet in a ridge, one to the light and one from it, and that is what makes
# it a thing and no strip. Five ways to draw them, each in the six stuffs there are.
#
#   python3 -W ignore tools/mockups/swords.py out.png ["title"]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import hexc  # noqa: E402

SIDE = 18
# Four tones of the blade, then four of what the hand holds; and one more of its own for a stone or a knob.
STUFFS = {
    "wood": "#6b3a2c #9c6234 #d09a50 #f6dc98 #43262c #744434 #9a6240 #c4935a #7fae4a",
    "stone": "#413c5c #67658a #9395b4 #dcdde8 #40263a #84463a #b87a48 #e4cb92 #c9a05a",
    "copper": "#7a2f38 #b4512f #ec8d4c #ffe0a8 #1d3550 #2b7180 #4fb4a4 #b6f0cc #ec8d4c",
    "bronze": "#4d3024 #87592a #c6963f #f7e39c #5c1c38 #862238 #b83040 #f0664c #f7e39c",
    "iron": "#2f303e #5a5e70 #9ba1b2 #f0f2f6 #4a2c2e #6a4438 #946044 #d9aa72 #9ba1b2",
    "steel": "#223050 #4c6c94 #94b6d4 #f4fbff #26346e #3658b0 #5480d8 #b8d6fc #8fe0ff",
}
NAMES = dict(wood="Wood", stone="Stone", copper="Copper", bronze="Bronze", iron="Iron", steel="Steel")


def tones(stuff):
    c = [hexc(q) for q in STUFFS[stuff].split()]; mix = lambda p, q, t=0.5: c[p] * (1 - t) + c[q] * t
    return dict(d=c[0], k=mix(0, 1), m=c[1], e=mix(1, 2), l=c[2], v=mix(2, 3), w=c[3], p=c[4], r=c[5], o=c[6], y=c[7], g=c[8], s=hexc("#efe6d2"))


class Pic:
    """A picture of a sword under way: letters of tones on a square."""

    def __init__(self): self.at = {}

    def dot(self, x, y, t):
        if 0 <= x < SIDE and 0 <= y < SIDE: self.at[x, y] = t

    def along(self, f):
        """What `f(a, b)` says of each pixel: `a` how far from the pommel, `b` which line beside the middle, those to the light above nought."""
        for y in range(SIDE):
            for x in range(SIDE):
                t = f((32 - x - y) / 2, x - y)
                if t: self.at[x, y] = t

    def rgba(self, stuff):
        c = tones(stuff); q = np.zeros((SIDE, SIDE, 4), np.uint8)
        for (x, y), t in self.at.items(): q[y, x, :3] = np.round(c[t]); q[y, x, 3] = 255
        return q


def by(*steps):
    """How broad a blade is as it goes on: pairs of how far along and how many lines to each side from there."""
    def half(a):
        w = 0
        for at, n in steps:
            if a >= at: w = n
        return w
    return half


def blade(p, first, last, half, tone, glint=()):
    """A blade from `first` to `last`; `tone(a, b, outer)` says what each of its lines is of, and `glint` where light runs across it: white on the side to the light, less on the other."""
    def f(a, b):
        w = half(a)
        if a < first or a > last or abs(b) > w: return None
        for g in glint:
            if g - 0.1 <= a <= g + 0.6: return "w" if b >= 0 else "v" if b > -w else "l"
        return tone(a, b, abs(b) + 1 > w)
    p.along(f)


# Two planes that meet in a ridge: the one to the light with a white edge, the other two tones deeper. A line one pixel broad down the middle of a slanted blade is no line but a chessboard: so where they meet is an edge between two tones, never a line.
def RIDGE(a, b, outer): return ("w" if outer else "l") if b >= 0 else "k" if outer else "m"
def WOODEN(a, b, outer): return ("w" if outer else "l") if b > 0 else "l" if b == 0 or not outer else "m"
def CHIPPED(a, b, outer):
    n = int(np.floor((a + 0.35 * b) / 1.6))
    return ("w" if outer else "vl"[n % 2]) if b >= 0 else "k" if outer and n % 2 else "me"[(n + 1) % 2] if not outer else "m"


def grip(p, first, last, half=1, wound=True):
    """What the hand holds, bound round and round."""
    def f(a, b):
        if a < first or a > last or abs(b) > half: return None
        turn = int(np.floor(a + 0.25)) % 2 if wound else 0
        return ("y", "o")[turn] if b > 0 else ("o", "r")[turn] if b == 0 else ("r", "p")[turn]
    p.along(f)


def bar(p, a0, reach, layers=3, bend=0, swell=False):
    """What keeps the hand from the blade: a bar across it, three lines deep, so that it is light along its top, darker under, and comes to a point at each end; its ends bent toward the blade from `bend` on; or broader at them (`swell`)."""
    def f(a, b):
        c = a0 + (0.5 * int(max(abs(b) - bend, 0) / 1.5) if bend else 0); far = reach + (0 if swell else abs(a - c) * 2 - (layers - 1)); deep = 0.5 * (layers - 1) + (0.5 if swell and abs(b) >= reach - 1 else 0)
        if abs(b) > (reach if swell else reach - abs(a - c - 0.25 * (layers - 1)) * 2 + 0.01) or a < c - 0.1 - (0.5 if swell and abs(b) >= reach - 1 else 0) or a > c + deep + 0.1: return None
        k = int(round((c + 0.5 * (layers - 1) - a) * 2)) + (1 if b < 0 else 0)
        return "yyorr"[max(k, 0) + 1] if b >= 0 else "yorrp"[min(max(k, 0) + 0, 3)]
    p.along(f)


def knob(p, kind, x=14, y=14, of="wlmk"):
    """What it ends in, at the lower right: `of` its tones from the light down."""
    rows = {"round": [".ab.", "abbc", "bbcd", ".cd."], "small": ["ab", "bd"], "bead": [".ab", "abc", "bcd"], "ring": [".aa.", "a..b", "b..c", ".bc."]}[kind]
    for j, r in enumerate(rows):
        for i, q in enumerate(r):
            if q != ".": p.dot(x + i, y + j, of["abcd".index(q)])


def written(rows):
    p = Pic()
    for y, r in enumerate(rows):
        for x, t in enumerate(r):
            if t != ".": p.dot(x, y, t)
    return p


SHINES = {"wood": (), "stone": (), "copper": (11,), "bronze": (11,), "iron": (11.5,), "steel": (12, 8)}
SKIN = {"wood": WOODEN}


def point(p, stuff):
    """The last pixels of a blade: one that shines, and no more."""
    for x, y, t in ((1, 1, "v"), (2, 1, "w"), (1, 2, "m")): p.dot(x, y, t)


def one(stuff):
    """Long and straight, slim, with a bar for a guard."""
    p = Pic(); blade(p, 5.5, 15, by((5, 2), (13.4, 1), (14.9, 0)), SKIN.get(stuff, RIDGE), SHINES[stuff]); point(p, stuff); grip(p, 1.5, 4.6); knob(p, "bead"); bar(p, 4.5, 6); return p


def two(stuff):
    """A leaf: slim at the guard, broad past its middle, quick to its point."""
    p = Pic(); blade(p, 5.5, 15, by((5, 1), (6.9, 2), (8.9, 3), (12.4, 2), (13.4, 1), (14.9, 0)), SKIN.get(stuff, RIDGE), SHINES[stuff]); point(p, stuff); grip(p, 1.5, 4.6); knob(p, "bead"); bar(p, 4.5, 4); return p


def three(stuff):
    """Stout: a broad blade, a short handle, a big round knob."""
    p = Pic(); blade(p, 5.5, 15, by((5, 3), (12.4, 2), (13.4, 1), (14.9, 0)), SKIN.get(stuff, RIDGE), SHINES[stuff]); point(p, stuff); grip(p, 2.5, 4.6); knob(p, "round", 13, 13, of="wlmk"); bar(p, 4.5, 6); return p


def five(stuff):
    """A hero's: its guard swept up toward the blade, a stone where they meet."""
    p = Pic(); blade(p, 6, 15.6, by((5, 2), (13.4, 1), (14.9, 0)), SKIN.get(stuff, RIDGE), SHINES[stuff]); point(p, stuff); grip(p, 1.5, 4.6); knob(p, "bead", of="ygor")
    for q in ((11, 11, "o"), (12, 11, "o"), (11, 12, "r"), (12, 10, "y"), (13, 10, "o"), (13, 9, "y"), (14, 9, "o"), (14, 8, "y"), (15, 8, "o"), (14, 7, "y"), (10, 12, "o"), (10, 13, "r"), (9, 13, "o"), (9, 14, "r"), (8, 14, "o"), (8, 15, "r"), (7, 14, "o"), (12, 12, "r"),
              (10, 10, "w"), (11, 10, "g"), (10, 11, "g")): p.dot(*q)
    return p


def dagger(stuff):
    """A dagger of the same make: a hand's length of blade, two short horns to its guard."""
    p = Pic(); blade(p, 7.5, 13, by((7, 2), (11.4, 1), (12.9, 0)), SKIN.get(stuff, RIDGE), {"iron": (10,), "steel": (10.5,), "copper": (10,), "bronze": (10,)}.get(stuff, ())); grip(p, 3.5, 6.6)
    for x, y, t in ((3, 3, "v"), (4, 3, "w"), (3, 4, "m")): p.dot(x, y, t)
    for x, y, t in ((13, 13, "y"), (12, 13, "o"), (13, 12, "g"), (14, 13, "o"), (13, 14, "o"), (14, 14, "r"), (12, 14, "r")): p.dot(x, y, t)
    for q in ((9, 9, "o"), (10, 9, "o"), (9, 10, "r"), (10, 8, "y"), (11, 8, "o"), (11, 7, "y"), (12, 7, "o"), (8, 10, "o"), (8, 11, "r"), (7, 11, "o"), (7, 12, "r"), (10, 10, "r"), (8, 8, "w"), (9, 8, "g"), (8, 9, "g")): p.dot(*q)
    return p


def spear(stuff):
    """A spear: a leaf of a blade as the swords have, two wings under it that keep a beast off the hand, and a shaft bound where it is held."""
    p = Pic()
    def shaft(a, b):
        if a > 9.2 or not -1 <= b <= 0: return None
        if 4 <= a <= 5.6: return ("y", "o")[int(np.floor(a * 2)) % 2] if b == 0 else ("o", "r")[int(np.floor(a * 2)) % 2]
        return "o" if b == 0 else "p"
    p.along(shaft); blade(p, 9.5, 15, by((9, 1), (9.9, 2), (13.4, 1), (14.9, 0)), SKIN.get(stuff, RIDGE), SHINES[stuff][:1]); point(p, stuff)
    for q in ((7, 7, "g"), (8, 7, "y"), (9, 7, "y"), (9, 6, "y"), (10, 6, "o"), (7, 8, "o"), (7, 9, "r"), (6, 9, "o"), (6, 10, "r"), (8, 8, "o"), (17, 17, "m"), (16, 16, "l"), (16, 17, "k")): p.dot(*q)
    return p


def four(stuff):
    """Each stuff a shape of its own, so that a better sword is told by its outline alone."""
    p = Pic()
    if stuff == "wood":
        # a plank cut to a sword, a stick lashed across it
        blade(p, 5, 13.6, by((5, 2),), WOODEN); grip(p, 0.5, 5, wound=False); bar(p, 5, 5, 2)
        for x, y, t in ((9, 11, "w"), (10, 11, "s"), (10, 10, "w"), (11, 10, "w"), (11, 9, "s"), (12, 10, "s"), (10, 12, "s")): p.dot(x, y, t)
        return p
    if stuff == "stone":
        # knapped: flakes struck off both its edges, bound to a branch with cord
        return written([
            "..................",
            ".vww..............",
            ".mllww............",
            ".kmllvww..........",
            "..kmlllvw.........",
            "..kmmlllww........",
            "...kkmmllvw.......",
            "....kmmmllww......",
            ".....kkmmllw......",
            "......kmmmllyo....",
            ".......kkmmyyoo...",
            "........kkooyyo...",
            ".........oroooy...",
            "..........oroyo...",
            "...........rrooy..",
            ".............rooy.",
            "..............roo.",
            "...............r..",
        ])
    if stuff == "copper": return two(stuff)
    if stuff == "bronze":
        # a sickle of a sword: straight from the hand, then a crescent with its edge outside
        return written([
            "..................",
            "......vwww........",
            "...vwwlllwww......",
            "..vllllllllww.....",
            ".vlmmkkkmmlllw....",
            ".kkk.....kmllvw...",
            "...........mllw...",
            "...........kmlw...",
            "...........kmlw...",
            "...........kmlwy..",
            "..........kmlwyo..",
            "..........mlyyo...",
            ".........oyooo....",
            "........orro.o....",
            "........r..ryoo...",
            "............orowv.",
            ".............rvllm",
            "..............wlmk",
        ])
    if stuff == "iron":
        blade(p, 5.5, 15, by((5, 3), (12.4, 2), (13.4, 1), (14.9, 0)), RIDGE, SHINES[stuff]); point(p, stuff); grip(p, 1.5, 4.6); knob(p, "bead"); bar(p, 4.5, 6); return p
    return five(stuff)


WAYS = (("A", "Long and straight", one), ("B", "A leaf: slim, then broad", two), ("C", "Stout, with a big knob", three), ("D", "Each its own shape", four), ("E", "A hero's: horned guard, a stone in it", five))


def sheet(out, title, now=None, k=9):
    """All of them large, and beside each name as small as the bag shows it; `now` a folder with the game's own pictures, for the first row."""
    from PIL import Image, ImageDraw, ImageFont
    import glob
    F = lambda n, b=True: ImageFont.truetype(glob.glob("/usr/share/fonts/**/DejaVuSans%s.ttf" % ("-Bold" if b else ""), recursive=True)[0], n)
    ways = ([("Now", "", lambda s: Image.open("%s/%s-sword.png" % (now, s)).convert("RGBA"))] if now else []) + [(n, name, lambda s, f=f: Image.fromarray(f(s).rgba(s), "RGBA")) for n, name, f in WAYS]
    well = 20 * k; gap = 12; stuffs = list(STUFFS); W = gap + len(stuffs) * (well + gap); row = well + 96; H = 70 + len(ways) * row + 6; im = Image.new("RGB", (W, H), (26, 24, 32)); d = ImageDraw.Draw(im)
    d.text((14, 14), title, fill=(244, 220, 160), font=F(32))
    for j, (n, name, f) in enumerate(ways):
        y = 70 + j * row; d.text((gap, y + 18), n, fill=(255, 226, 150), font=F(32)); d.text((gap + d.textlength(n, font=F(32)) + 16, y + 24), name, fill=(248, 240, 222), font=F(24))
        for i, s in enumerate(stuffs):
            q = f(s); x = gap + i * (well + gap); yy = y + 66; d.rounded_rectangle((x, yy, x + well - 1, yy + well - 1), 6, fill=(37, 33, 50), outline=(92, 84, 116), width=4)
            big = q.resize((q.width * k, q.height * k), Image.NEAREST); im.paste(big, (x + (well - big.width) // 2, yy + (well - big.height) // 2), big)
            if j == 0: d.text((x + 10, yy + well - 30), NAMES[s], fill=(170, 162, 190), font=F(18, False))
            sx = W - gap - (len(stuffs) - i) * 62; d.rounded_rectangle((sx, y, sx + 59, y + 59), 3, fill=(37, 33, 50), outline=(92, 84, 116), width=2); small = q.resize((q.width * 3, q.height * 3), Image.NEAREST); im.paste(small, (sx + (60 - small.width) // 2, y + (60 - small.height) // 2), small)
    im.save(out); print(im.size)


if __name__ == "__main__": sheet(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "Swords", sys.argv[3] if len(sys.argv) > 3 else None)
