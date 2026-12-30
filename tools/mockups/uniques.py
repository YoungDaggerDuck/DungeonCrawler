# Swords there is only one of (the owner, 30 December: "boss drops, unique swords, etc. they can look cooler and better"): what a great beast leaves, or a place gives once. Each is of the make of the regular ones (swords.py: along the diagonal, a pixel told by how far
# along it lies and by which line beside the middle), but in a shape, a stuff and a light of its own; and by its outline alone one knows whose it was.
#
#   python3 -W ignore tools/mockups/uniques.py out.png ["title"]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import hexc  # noqa: E402

SIDE = 18


class Pic:
    """A picture under way: colours on a square, and which of them give light."""

    def __init__(self, **tones): self.at = {}; self.tones = {k: hexc(v) for k, v in tones.items()}; self.lit = {}

    def dot(self, x, y, t):
        if 0 <= x < SIDE and 0 <= y < SIDE:
            if t is None: self.at.pop((x, y), None)
            else: self.at[x, y] = t

    def dots(self, *of):
        for x, y, t in of: self.dot(x, y, t)

    def along(self, f):
        for y in range(SIDE):
            for x in range(SIDE):
                t = f((32 - x - y) / 2, x - y)
                if t: self.at[x, y] = t

    def rows(self, x0, y0, rows):
        for j, r in enumerate(rows):
            for i, t in enumerate(r):
                if t == "_": self.dot(x0 + i, y0 + j, None)
                elif t != ".": self.dot(x0 + i, y0 + j, t)

    def shines(self, letters, k=1.0):
        for p, t in self.at.items():
            if t in letters: self.lit[p] = k

    def rgba(self):
        q = np.zeros((SIDE, SIDE, 4), np.uint8)
        for (x, y), t in self.at.items(): q[y, x, :3] = np.round(self.tones[t]); q[y, x, 3] = 255
        return q


def by(*steps):
    def half(a):
        w = -1
        for at, n in steps:
            if a >= at: w = n
        return w
    return half


def h2(x, y, s=0):
    n = (x * 374761393 + y * 668265263 + s * 2147483647) & 0xffffffff; n = ((n ^ (n >> 13)) * 1274126177) & 0xffffffff; return ((n ^ (n >> 16)) & 0xffff) / 65536


def grip(p, first, last, tones, half=1):
    """What the hand holds, bound round and round: `tones` light, middle, dark and the dark between."""
    y, o, r, k = tones
    def f(a, b):
        if a < first or a > last or abs(b) > half: return None
        turn = int(np.floor(a + 0.25)) % 2
        return (y, o)[turn] if b > 0 else (o, r)[turn] if b == 0 else (r, k)[turn]
    p.along(f)


def old_stone():
    """The waking stone's: a slab broken off it, moss along its back, and the sign that woke it burning down its middle."""
    p = Pic(w="#efebf4", v="#cbc5d4", l="#a7a1b5", e="#837d95", m="#645e78", k="#4a445c", G="#bfe862", g="#7fbb44", h="#4f8634", n="#365c36", R="#f4fff8", r="#9af8d0", q="#4cc4a4", Q="#2f7c78", y="#cfa062", o="#946640", b="#68442e", c="#472c2c")
    half = by((5.5, 3), (6.4, 4), (14.4, 3))
    def f(a, b):
        w = half(a)
        if w < 0 or a > 15 or abs(b) > w: return None
        if b == w: return "w"
        if b >= 2: return "v" if b == w - 1 else "l"
        if b == 1: return "e"
        if b >= -1: return ("R" if a < 8.4 else "r") if b == 0 else "r" if a < 8.4 else "q"
        if b == -2: return "m" if a > 13 else "G" if int(a * 2) % 5 < 2 else "g"
        return "g" if b == -3 and int(a * 2) % 7 else "h"
    p.along(f)
    # its light goes out toward its end
    p.dots((3, 3, "q"), (2, 3, "Q"), (3, 4, "q"), (2, 2, "e"), (1, 2, "l"), (2, 4, "m"), (1, 3, "e"), (4, 4, "r"))
    # broken off at its end, and a bite out of its edge
    p.dots((0, 2, None), (0, 3, None), (1, 1, None), (2, 0, None), (3, 0, None), (2, 1, "w"), (3, 1, "w"), (0, 4, None), (4, 0, None), (4, 1, "w"), (5, 1, None), (1, 4, "k"), (8, 4, None), (9, 5, "w"), (8, 5, "v"), (7, 4, "w"), (12, 8, None), (12, 9, "w"))
    # what hangs down from it
    p.dots((1, 5, None), (2, 6, "h"), (3, 8, "n"), (3, 9, "n"), (5, 10, "h"), (5, 11, "n"), (7, 12, "h"), (7, 13, "n"), (4, 8, "g"), (6, 10, "g"), (1, 5, "h"))
    grip(p, 1.5, 4.9, "yobc")
    # what is left of the block it came from, over the hand
    p.dots((9, 12, "l"), (9, 13, "m"), (8, 13, "e"), (10, 11, "l"), (10, 12, "e"), (11, 10, "v"), (11, 11, "e"), (12, 10, "l"), (13, 9, "v"), (13, 10, "m"), (12, 11, "m"), (11, 12, "k"), (10, 13, "k"), (14, 9, "e"), (13, 8, "w"), (14, 8, "v"), (8, 14, "k"), (10, 10, "l"), (9, 11, "e"), (10, 9, "l"), (11, 9, "v"))
    p.rows(14, 14, [".vl", "vrm", "lmk"]); p.shines("Rrq"); return p


def ravens_quill():
    """The Stranger's: one feather of his, as long as an arm, its shaft white, its end wet with what he writes in."""
    p = Pic(W="#fbf6ff", w="#cdc2e6", V="#a094dc", v="#6e64b6", l="#4f478c", m="#3c356c", k="#2e2752", s="#f4ecfa", S="#b6aad2", d="#827a9e", R="#ff9a7a", r="#e8443e", q="#a22642", b="#8ea0ff", B="#5468e8", y="#ecd08e", o="#b08a50", c="#6a4650", n="#3e2740")
    half = by((5.9, 1), (6.9, 2), (7.9, 3), (9.4, 4), (12.4, 3), (13.9, 2), (14.9, 1), (15.9, 0))
    def f(a, b):
        w = half(a)
        if w < 0 or abs(b) > w: return None
        if b == 0 or b == -1 and a < 9.6: return "W" if a < 12.6 and b == 0 else "w" if a < 14.4 else "V"
        # its barbs lie aslant, forward from the shaft
        c = int(np.floor(a - abs(b) * 0.5 + 0.01)) % 3
        if b > 0: return "V" if b == w else "v" if c else "l"
        return "k" if -b == w else "l" if c == 1 else "m"
    p.along(f)
    # two of them parted
    p.dots((9, 4, None), (8, 4, None), (9, 5, "V"), (5, 10, None), (5, 9, None), (6, 10, "k"))
    # wet at its end
    p.dots((0, 0, "b"), (1, 0, None), (0, 1, None), (1, 1, "b"), (2, 1, "V"), (1, 2, "B"), (2, 2, "w"))
    # down, where it begins
    p.dots((11, 7, "S"), (12, 7, "s"), (12, 8, "S"), (13, 7, "d"), (7, 11, "S"), (7, 12, "S"), (8, 12, "d"), (7, 13, "d"), (10, 8, "S"), (8, 10, "d"))
    grip(p, 1.5, 4.6, "yocn")
    # his eye, and gold that holds it as a claw does
    p.dots((10, 10, "R"), (11, 10, "r"), (10, 11, "r"), (11, 11, "q"), (11, 9, "Y" if False else "y"), (12, 9, "y"), (12, 10, "o"), (13, 9, "y"), (13, 8, "y"), (14, 8, "o"), (14, 7, "y"), (13, 10, "c"), (9, 11, "y"), (9, 12, "o"), (10, 12, "c"), (8, 13, "o"), (9, 13, "c"), (8, 14, "o"), (7, 14, "y"), (12, 11, "c"), (11, 12, "c"))
    p.rows(14, 14, [".yo", "yRr", "orq"]); p.shines("RrbB"); return p


def gulper():
    """The slime's that ate a chest: what it had not finished with, still in it. One sees the old blade through the green."""
    p = Pic(W="#fdfff0", w="#d6f790", l="#a2e05c", m="#74c24a", k="#4a9e48", K="#357842", s="#f2f7e2", S="#a6bca0", D="#5f8a5a", t="#9a6238", T="#cc8848", Y="#fff6b4", y="#fbd048", o="#cc922c", d="#80561f", b="#8e5a32", B="#603c28", c="#432a2c")
    half = by((5.9, 3), (6.9, 4), (13.4, 3), (14.4, 2), (15.4, 1))
    def f(a, b):
        w = half(a)
        if w < 0 or a > 15.9 or abs(b) > w: return None
        if a < 12.6:
            if b == 0: return "s"
            if b == -1: return "S"
            if b == -2: return "D"
        elif a < 13.2 and b in (0, -1): return "S"
        if b == w: return "w"
        if b >= w - 1: return "l"
        if -b == w: return "K"
        return "m" if b > 0 else "k"
    p.along(f)
    # rust has it at one place
    p.dots((7, 7, "T"), (6, 7, "t"), (8, 8, "s"))
    # a coin that swims in it, and light on it
    p.dots((8, 5, "Y"), (9, 5, "y"), (8, 6, "y"), (9, 6, "o"), (5, 1, "W"), (4, 1, "W"), (6, 2, "W"), (3, 1, "W"), (12, 8, "W"), (5, 2, "l"), (3, 5, "l"), (6, 9, "l"))
    # it runs: a drop hangs from it, and one has let go
    p.dots((4, 9, "l"), (4, 10, "m"), (4, 11, "K"), (5, 10, "k"), (4, 13, "w"), (4, 14, "m"), (5, 14, "k"), (5, 13, "l"))
    grip(p, 1.5, 4.6, "TbBc")
    # the lock of the chest for a guard
    p.dots((8, 14, "y"), (8, 13, "Y"), (9, 13, "y"), (9, 12, "Y"), (10, 12, "y"), (10, 11, "Y"), (11, 11, "c"), (11, 10, "Y"), (12, 10, "y"), (12, 9, "Y"), (13, 9, "y"), (13, 8, "Y"), (14, 8, "y"), (9, 14, "d"), (10, 13, "o"), (11, 12, "c"), (12, 11, "o"), (13, 10, "o"), (14, 9, "d"), (12, 12, "d"), (10, 10, "Y"), (11, 13, "d"), (13, 11, "d"))
    p.rows(14, 14, [".Yy", "Yyo", "yod"]); return p


def warden():
    """Of the hall of the watchers: two horns of their stone, and between them the light of a lamp that nobody has put out."""
    p = Pic(W="#fffdf0", Y="#fff0a8", y="#ffd75e", o="#f6a83a", O="#d0752c", w="#d2cce0", v="#a9a1be", l="#847c9c", m="#625a7c", k="#48415f", K="#383150", b="#7a5038", B="#54343a")
    def f(a, b):
        if a < 5.5 or a > 15.6: return None
        w = 3 if a < 13 else 2 if a < 14.4 else 1
        if abs(b) > w + (1 if 6 < a < 9 else 0): return None
        inner = abs(b) <= w - (2 if a < 13 else 1)
        if inner: return "W" if b == 0 and a < 11 else "Y" if a < 11.6 else "y" if a < 13.4 else "o"
        if b > 0: return "w" if b == w + (1 if 6 < a < 9 else 0) else "l"
        return "K" if -b == w + (1 if 6 < a < 9 else 0) else "m"
    p.along(f)
    # it is open at its end: the light goes out there
    p.dots((0, 0, "o"), (1, 1, "y"), (1, 0, None), (0, 1, None), (2, 0, "w"), (3, 0, "w"), (0, 2, "k"), (0, 3, "K"), (2, 1, "o"), (1, 2, "O"), (2, 2, "Y"), (3, 1, "l"), (1, 3, "m"))
    # cracks it shines through
    p.dots((9, 6, "o"), (5, 8, "O"), (6, 3, "o"))
    grip(p, 1.5, 4.4, "vlmK")
    # their hood over the hand
    p.dots((10, 10, "Y"), (11, 10, "l"), (10, 11, "m"), (11, 11, "v"), (12, 10, "v"), (12, 9, "w"), (13, 9, "v"), (13, 8, "w"), (14, 8, "l"), (13, 10, "m"), (12, 11, "l"), (11, 12, "k"), (10, 12, "l"), (9, 12, "v"), (9, 13, "l"), (8, 13, "v"), (8, 14, "m"), (10, 13, "k"), (14, 9, "k"), (9, 14, "K"))
    p.rows(14, 14, [".wv", "wYo", "voO"]); p.shines("WYyo"); return p


def fifth_ember():
    """Of the fifth fire: slag, dark outside and not yet cold within; the flame goes along with it."""
    p = Pic(W="#fffbdc", Y="#ffe680", y="#ffbe44", o="#f8862e", r="#dc4e2e", R="#9c343c", w="#b49aa2", v="#86666f", l="#64505a", m="#4d3a45", k="#3c2c39", b="#96623e", B="#623c32", c="#452b2e", g="#d2a862")
    half = by((5.5, 2), (6.9, 3), (12.9, 2), (14.4, 1), (15.4, 0))
    def f(a, b):
        b += 1; w = half(a)
        if w < 0 or a > 15.9: return None
        # flames: three tongues of them, each lying back from the edge
        if b > w:
            up = b - w; t = (a - 6.2) % 3.1
            if a < 6.2 or a > 15.2 or up > (4, 3, 1.6, 1)[int(t)]: return None
            return "Y" if up == 1 else "y" if up == 2 and t < 2 else "o" if up <= 3 else "r"
        if b < -w: return None
        if -1 <= b <= 0 and w > 0: return ("W" if a < 8.4 else "Y" if a < 10.9 else "y" if a < 13 else "o") if b == 0 else "y" if a < 8.4 else "o" if a < 12 else "r"
        if b > 0: return "w" if b == w else "l"
        return "k" if -b == w else "m"
    p.along(f)
    grip(p, 1.5, 4.6, "gbBc")
    p.dots((9, 11, "W"), (10, 10, "Y"), (10, 11, "y"), (11, 11, "o"), (11, 10, "v"), (12, 10, "l"), (12, 9, "w"), (13, 9, "v"), (13, 8, "w"), (14, 8, "v"), (14, 7, "w"), (15, 7, "v"), (12, 11, "m"), (11, 12, "k"), (13, 10, "k"), (14, 9, "k"), (10, 12, "l"), (9, 12, "v"), (9, 13, "l"), (8, 13, "w"), (8, 14, "l"), (7, 14, "v"), (7, 15, "l"), (10, 13, "k"), (9, 14, "k"), (8, 15, "k"))
    p.rows(14, 14, [".wv", "wYo", "vok"]); p.shines("WYyo"); return p


def geode():
    """Out of the heart of a geode: one long crystal, its own small ones about its foot, and the rind it broke from round the hand."""
    p = Pic(W="#ffffff", w="#f4d6ff", l="#d79cf6", m="#a868e0", d="#7a45b8", k="#552f8a", K="#40256a", C="#d8fbff", c="#8fe2f4", t="#4fa8d8", T="#3a6cae", P="#ffc0e4", p="#f486c4", s="#8f8a9e", S="#6b667c", r="#4c475c", R="#393446", o="#a06a44", b="#6e4434")
    half = by((5.5, 2), (6.9, 3), (12.4, 2), (13.9, 1), (15.4, 0))
    def f(a, b):
        w = half(a)
        if w < 0 or a > 15.9 or abs(b) > w: return None
        if b == w: return "W" if a > 9 else "w"
        if b >= 1: return "l"
        if b == 0: return "w" if a > 12.6 else "l"
        if -b == w: return "k"
        return "m" if b == -1 else "d"
    p.along(f)
    # six sides: a facet goes over from one to the next aslant; its end is rosy
    p.dots((1, 1, "P"), (2, 1, "W"), (0, 0, "P"), (1, 2, "p"), (2, 2, "P"), (3, 3, "l"), (6, 5, "W"), (7, 5, "W"), (6, 6, "w"), (5, 5, "w"), (7, 7, "m"), (8, 7, "l"), (8, 8, "m"), (9, 9, "m"), (6, 7, "m"), (4, 5, "l"))
    # small ones about its foot
    p.dots((12, 7, "C"), (13, 6, "C"), (13, 5, "W"), (12, 6, "W"), (13, 7, "c"), (12, 8, "c"), (11, 8, "t"), (11, 7, "c"), (14, 6, "t"), (14, 5, "c"), (14, 4, "C"), (13, 8, "T"), (7, 11, "l"), (7, 12, "m"), (6, 12, "l"), (6, 13, "m"), (5, 13, "w"), (5, 14, "m"), (7, 13, "d"), (8, 12, "m"), (8, 13, "k"), (6, 14, "k"), (4, 14, "l"), (8, 11, "w"))
    # its rind
    p.dots((10, 10, "s"), (11, 9, "s"), (12, 9, "s"), (11, 10, "S"), (12, 10, "r"), (13, 9, "S"), (14, 8, "s"), (14, 9, "r"), (10, 11, "S"), (9, 11, "s"), (9, 12, "S"), (10, 12, "r"), (9, 13, "S"), (8, 14, "S"), (9, 14, "R"), (10, 13, "R"), (13, 10, "R"), (15, 8, "r"), (11, 11, "p"))
    grip(p, 1.5, 4.4, "obrR"); p.rows(14, 14, [".cC", "scS", "SrR"]); p.dots((16, 14, "c"), (15, 15, "C"), (15, 14, "s")); p.shines("PpC"); return p


def starwell():
    """What the great whale left where the calf went up: night, as deep as the well, with an edge of light to it."""
    p = Pic(W="#ffffff", w="#d6ecff", l="#8fc0ff", L="#5a8cf0", m="#3452b8", d="#283a8c", k="#222a64", K="#1e2350", Y="#fff4bc", y="#ffd978", o="#d6a04c", O="#9a6a3a", s="#e8eef8", S="#aab6d4", g="#6e7ba4", G="#4a5480", v="#b79cff")
    half = by((5.5, 2), (12.9, 1), (14.4, 0))
    half = by((5.5, 2), (9.4, 3), (12.4, 2), (13.9, 1), (15.4, 0))
    def f(a, b):
        w = half(a)
        if w < 0 or a > 15.9 or abs(b) > w: return None
        if b == w: return "w"
        if -b == w: return "K"
        if b == w - 1: return "L"
        return "d" if b < 0 else "m"
    p.along(f)
    # stars in it, a few large
    p.dots((9, 8, "Y"), (7, 7, "W"), (6, 7, "l"), (7, 6, "l"), (8, 7, "l"), (7, 8, "l"), (4, 4, "Y"), (5, 3, "w"), (5, 6, "v"), (3, 5, "l"), (8, 10, "l"), (10, 9, "v"), (1, 1, "W"), (0, 0, "W"), (2, 1, "W"), (1, 2, "l"), (0, 1, "l"), (1, 0, "l"), (3, 2, "W"))
    # a moon for its guard, its horns toward the blade
    p.dots((14, 6, "s"), (15, 7, "S"), (15, 6, "s"), (14, 7, "W"), (14, 8, "s"), (13, 8, "W"), (13, 9, "s"), (12, 9, "W"), (12, 10, "s"), (13, 10, "S"), (14, 9, "S"), (11, 10, "s"), (11, 11, "W"), (10, 11, "S"), (10, 12, "s"), (11, 12, "S"), (12, 11, "S"), (9, 12, "S"), (9, 13, "S"), (10, 13, "g"), (8, 13, "S"), (8, 14, "g"), (7, 14, "S"), (9, 14, "G"), (6, 14, "S"), (6, 15, "g"), (7, 15, "G"), (10, 10, "Y"), (13, 11, "g"), (15, 8, "g"), (12, 12, "g"))
    grip(p, 1.5, 3.9, "LmdK"); p.rows(14, 14, [".Y.", "YWy", ".y."]); p.dots((14, 14, "l"), (16, 16, "o"), (14, 16, "o"), (16, 14, "y")); p.shines("WYyv"); return p


def tidecutter():
    """The captain's own: bent as a wave is before it breaks, gold round the hand, and a pearl at its end."""
    p = Pic(W="#ffffff", w="#dff8f4", l="#a6dce0", m="#6bacc0", d="#467c9c", k="#36587c", t="#6ff0dc", Y="#fff0b0", y="#f0c452", o="#b88234", O="#7c5228", b="#9a3a48", B="#6a2a40", c="#472034", D="#cc5a58", N="#fffaff", n="#dcccec", u="#a894c4")
    def f(a, b):
        if a < 5.5 or a > 15.9: return None
        c = round(2.7 * np.sin(min((a - 5.5) / 9.0, 1) * np.pi)); w0, w1 = (-1, 1) if a < 7 else (-2, 2) if a < 13.4 else (-2, 1) if a < 14.6 else (-1, 0); q = b - c
        if q > w1 or q < w0: return None
        if q == w1: return "W"
        if q == w1 - 1: return "w"
        if q == w0: return "k"
        return "l" if q >= 0 else "m"
    p.along(f)
    grip(p, 1.5, 4.6, "DbBc")
    # gold: a cup over the hand, and a bow from it round the fingers to the pearl
    p.dots((8, 11, "Y"), (9, 11, "y"), (9, 10, "Y"), (10, 10, "Y"), (10, 9, "Y"), (11, 9, "y"), (12, 9, "Y"), (12, 8, "Y"), (13, 8, "y"), (13, 9, "y"), (11, 10, "y"), (10, 11, "o"), (9, 12, "o"), (12, 10, "o"), (11, 11, "O"), (8, 12, "o"), (10, 12, "O"),
           (14, 9, "Y"), (15, 9, "y"), (15, 10, "Y"), (16, 10, "y"), (16, 11, "Y"), (16, 12, "y"), (17, 12, "o"), (17, 11, "o"), (17, 13, "o"), (16, 13, "y"), (14, 10, "o"), (15, 11, "O"))
    p.rows(14, 14, [".Nn", "NNu", "nu."]); return p


def petalfall():
    """The Blushgrove's: slim and a little bent, rose along its edge, and a blossom where the hand begins."""
    p = Pic(W="#ffffff", s="#f2ecf6", S="#c9bfd6", m="#e88aa8", d="#b8648c", P="#fff4f8", p="#ffc6d6", q="#f38fae", r="#c9567f", R="#93406a", Y="#fff0a8", y="#eeb048", c="#fbf2de", C="#d2b896", n="#b04468", N="#742f50")
    def f(a, b):
        if a < 5.5 or a > 15.9: return None
        c = round(1.6 * np.sin((a - 4.5) / 12.0 * np.pi)); w = 1 if a < 14.8 else 0; q = b - c
        if q > w or q < -w - (1 if a < 12.4 else 0): return None
        return "W" if q == 1 else "s" if q == 0 else "m" if q == -1 else "d"
    p.along(f)
    # white cord over red, crossed
    p.along(lambda a, b: None if a < 1 or a > 5 or abs(b) > 1 else ("c" if b > 0 else "C" if b < 0 else "c") if int(np.floor(a + 0.25)) % 2 else ("n" if b >= 0 else "N"))
    # a blossom, its five petals parted at the rim
    p.rows(8, 7, [
        "..P.p..",
        ".PPPpp.",
        "PPrYrpp",
        ".PYyYp.",
        "PprYrqq",
        "pppqqqr",
        ".p...q.",
    ])
    # two petals that go along
    p.dots((4, 10, "P"), (5, 10, "p"), (4, 11, "q"), (12, 3, "P"), (13, 3, "p"), (13, 4, "q"), (15, 15, "Y"), (16, 15, "y"), (15, 16, "y"), (16, 16, "y"), (17, 16, "R"), (16, 17, "R")); return p


def honeysting():
    """The bees' own: a sting as long as an arm, wings for a guard, and what the hand holds striped as they are."""
    p = Pic(W="#fffbe0", w="#ffe48c", l="#ffc848", m="#e8962e", d="#b2642a", k="#7a4428", Y="#ffe26a", y="#f6b832", o="#d08a26", b="#7a4a30", B="#58342c", A="#ffffff", a="#d8f2ff", c="#a4d6f0", C="#6ea6cc", h="#ffd45c", H="#c97f24")
    def f(a, b):
        if a < 5.5 or a > 16: return None
        w = 2 if a < 8.4 else 1 if a < 13.4 else 0
        if abs(b) > w and not (w == 0 and b == 1): return None
        if a > 14.4: return "k"
        if w == 0: return "m" if b == 0 else "w"
        if b == w: return "W"
        if b > 0: return "w"
        if b == 0: return "l"
        return "d" if -b == w else "m"
    p.along(f)
    # honey runs down from it
    p.dots((7, 9, "l"), (7, 10, "h"), (7, 11, "m"), (7, 12, "H"))
    # wings
    p.rows(11, 5, ["...aAA", "..aAAa", ".aAac.", "aAac..", ".cC..."])
    p.rows(5, 11, ["...aa.", "..aAAc", ".aAAc.", "aAac..", "AAc...", "Aa...."])
    p.dots((7, 11, "a"), (8, 11, "A"))
    # round and striped
    def g(a, b):
        w = 1 if a < 1.4 or a > 5.4 else 2
        if a < 0.4 or a > 5.9 or abs(b) > w: return None
        dark = int(np.floor(a + 0.1)) % 2 == 0
        return ("b" if b >= 0 else "B") if dark else "Y" if b > 0 else "y" if b == 0 else "o"
    p.along(g); p.dots((10, 10, "Y"), (11, 10, "y"), (10, 11, "o"), (16, 16, "B"), (9, 10, "w"), (10, 9, "W")); return p


def railcutter():
    """Of the mine that was given up: a length of rail ground to an edge, bolts and all, with a pitman's lamp let into it that still burns."""
    p = Pic(W="#ffffff", w="#e2e8f0", l="#b2bccc", m="#848ea2", d="#626c84", k="#4a5369", K="#3a4157", R="#d98444", r="#a85c38", q="#743c32", Y="#fffbd0", y="#ffd860", o="#ee9632", O="#b8642a", b="#a4714a", B="#744c34", c="#4e3230")
    def f(a, b):
        if a < 6.5 or a > 15.4 or b > 4 or b < -3: return None
        return {4: "W", 3: "w", 2: "l", 1: "k", 0: "k", -1: "k", -2: "l", -3: "d"}[b]
    p.along(f)
    # cut off aslant, and ground there too
    p.dots((0, 1, None), (0, 2, None), (0, 3, None), (1, 0, None), (2, 0, None), (3, 0, None), (1, 1, None), (2, 1, None), (1, 2, "w"), (3, 1, "W"), (4, 0, None), (2, 2, "W"), (1, 3, "w"), (1, 4, "d"), (5, 1, "W"), (4, 1, "W"), (2, 3, "l"))
    # bolts in its web, and rust along its foot
    p.dots((3, 3, "w"), (3, 4, "m"), (6, 6, "w"), (6, 7, "m"), (4, 6, "R"), (4, 7, "r"), (5, 7, "R"), (5, 8, "q"), (7, 9, "R"), (7, 10, "r"), (10, 7, "R"), (9, 7, "r"))
    grip(p, 1.5, 4.4, "bBcc")
    # the lamp, where the hand begins: iron, and glass between
    p.rows(8, 8, [
        "...lw..",
        "..lKKm.",
        ".lKYyKm",
        "lKYWyKk",
        "mKyyoKk",
        ".mKKKk.",
        "..mkk..",
    ])
    p.rows(14, 14, [".wl", "wld", "ldK"]); p.shines("Yyo"); p.lit[11, 11] = 1.0
    return p


def whalebone():
    """From the beach nobody knew of: a rib of the old whale, cut with waves, and sharks' teeth set along it."""
    p = Pic(W="#fffef6", w="#fff2d4", l="#ecdab2", m="#ccb088", d="#a08262", k="#745a4a", t="#62dccc", T="#2f98a0", s="#f6faff", S="#b4c6da", g="#7890ac", b="#4a90c4", B="#30609a", c="#284070", y="#e8c070", o="#a87840")
    def f(a, b):
        if a < 5.5 or a > 15.9: return None
        c = -round(2.2 * np.sin((a - 5.0) / 11.0 * np.pi)); w = 2 if a < 12.4 else 1 if a < 14.6 else 0; q = b - c
        # teeth, each two broad where it sits and one at its point
        if q > w:
            up = q - w; t = (a - 6.9) % 2.5
            if a < 6.9 or a > 14.2 or up > (3 if t < 1 else 2 if t < 1.6 else 0): return None
            return "S" if up == 1 else "s"
        if q < -w: return None
        if q == w: return "w"
        if q == -w: return "d"
        return "l" if q >= 0 else "m"
    p.along(f)
    # waves cut in it
    p.dots((8, 10, "t"), (8, 11, "T"), (6, 8, "t"), (6, 9, "T"), (4, 6, "t"), (4, 7, "T"), (2, 4, "T"))
    grip(p, 1.5, 4.9, "tbBc")
    p.dots((10, 10, "w"), (11, 10, "w"), (12, 9, "W"), (13, 9, "w"), (13, 8, "W"), (14, 8, "w"), (10, 11, "l"), (9, 12, "l"), (9, 13, "m"), (8, 13, "w"), (8, 14, "l"), (11, 11, "m"), (12, 10, "l"), (13, 10, "d"), (14, 9, "d"), (10, 12, "d"), (9, 14, "k"), (11, 12, "k"), (12, 11, "d"), (15, 7, "w"), (15, 8, "d"))
    p.rows(14, 14, [".Ww", "Wlm", "wmd"]); return p


ALL = [("Old Stone's Tooth", "From the waking stone", "Slow and heavy. Every third stroke makes the ground jump and throws back all who stand before you.", old_stone),
       ("The Stranger's Quill", "From the Stranger", "A hit looses a feather that finds the next one by itself.", ravens_quill),
       ("Gulper", "From the slime that ate a chest", "What it hits sticks fast for a moment. Now and then it spits out a coin.", gulper),
       ("Warden's Lamp", "Hall of the watchers", "Lights seven tiles around you, and hits half as hard again in the dark.", warden),
       ("Fifth Ember", "The fifth of the five fires", "Five hits light its coals. The stroke after that is a wall of fire.", fifth_ember),
       ("Geode Heart", "A rare chest in deeprock", "Whatever it ends bursts into splinters that hit the rest.", geode),
       ("Starfall", "The Starwell", "Every fourth stroke lets a star fall where you point.", starwell),
       ("Tidecutter", "A captain's chest", "Three cuts where others give two. Hits harder when you stand in water.", tidecutter),
       ("Petalfall", "The Blushgrove", "One step with every stroke: you are past them before they feel it.", petalfall),
       ("Honeysting", "The bees' tree", "Quick thrusts, and a sting that goes on hurting. Bees leave you alone.", honeysting),
       ("Railcutter", "The old mine", "Breaks off what a beast is making ready. Digs like a pick, too.", railcutter),
       ("Whalebone", "The hidden beach", "The longest reach of all. What it bites is slower for a while.", whalebone)]


def halo(p, k, size):
    """The light it gives, as large as the well it lies in."""
    glow = np.zeros((size, size, 3)); off = (size - SIDE * k) // 2; yy, xx = np.mgrid[0:size, 0:size]
    for (x, y), much in p.lit.items():
        cx, cy = off + (x + 0.5) * k, off + (y + 0.5) * k; d2 = ((xx - cx) ** 2 + (yy - cy) ** 2) / (k * 2.6) ** 2
        glow += p.tones[p.at[x, y]] / 255 * (np.exp(-d2) * 5.2 * much)[..., None]
    return np.minimum(glow, 60)


def sheet(out, title, k=14, cols=3, only=None):
    """Large, with the light each gives; small in a corner as the bag has it; and what it does."""
    from PIL import Image, ImageDraw, ImageFont
    import glob
    F = lambda n, b=True: ImageFont.truetype(glob.glob("/usr/share/fonts/**/DejaVuSans%s.ttf" % ("-Bold" if b else ""), recursive=True)[0], n)
    of = [ALL[i] for i in only] if only else ALL; well = 20 * k; gap = 16; W = gap + cols * (well + gap); row = well + 152; rows = (len(of) + cols - 1) // cols; im = Image.new("RGB", (W, 74 + rows * row), (26, 24, 32)); d = ImageDraw.Draw(im); d.text((16, 16), title, fill=(244, 220, 160), font=F(32))
    for n, (name, whose, does, f) in enumerate(of):
        p = f(); x, y = gap + (n % cols) * (well + gap), 70 + (n // cols) * row; q = p.rgba()
        a = np.zeros((well, well, 3)); a[:] = (37, 33, 50); a += halo(p, k, well); base = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)); big = Image.fromarray(q, "RGBA").resize((SIDE * k, SIDE * k), Image.NEAREST); base.paste(big, (k, k), big); im.paste(base, (x, y)); d.rounded_rectangle((x, y, x + well - 1, y + well - 1), 6, outline=(92, 84, 116), width=4)
        sx, sy = x + well - 66, y + 6; d.rectangle((sx, sy, sx + 59, sy + 59), fill=(30, 27, 41), outline=(92, 84, 116), width=2); small = Image.fromarray(q, "RGBA").resize((SIDE * 3, SIDE * 3), Image.NEAREST); im.paste(small, (sx + 3, sy + 3), small)
        d.text((x, y + well + 8), "%d  %s" % ((only[n] if only else n) + 1, name), fill=(255, 240, 210), font=F(20)); d.text((x, y + well + 34), whose, fill=(232, 190, 110), font=F(15, False))
        line, yy = "", y + well + 56
        for word in does.split() + [None]:
            if word is None or d.textlength(line + " " + word, font=F(16, False)) > well: d.text((x, yy), line, fill=(196, 190, 214), font=F(16, False)); yy += 20; line = word or ""
            else: line = (line + " " + word).strip()
    im.save(out); print(im.size)


def pictures(folder):
    """Each by itself, a pixel to a pixel, for trying them in the hand."""
    from PIL import Image
    os.makedirs(folder, exist_ok=True)
    for n, (_, _, _, f) in enumerate(ALL): Image.fromarray(f().rgba(), "RGBA").save("%s/%02d.png" % (folder, n + 1))


if __name__ == "__main__": sheet(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "Swords there is only one of")
