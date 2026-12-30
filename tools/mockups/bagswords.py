# The twelve swords there is only one of, as the bag shows them (decision 0238; the owner, 30 December: "Give all of them love, iterate, make better and more clean semi 3D"). As clean as the ordinary ones (swords.py, E): one blade with a side to the light and one from it, one thing that is its own
# in its outline, one spot of another colour, and nothing strewn over it. A pixel is told by how far along the diagonal it lies (a: 0 at the lower right corner, 17 at the upper left) and by which line beside the middle one it is on (b: more than 0 to the light), so an edge never saws.
#
#   python3 -W ignore tools/mockups/bagswords.py out.png ["title"]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import hexc  # noqa: E402

SIDE = 18


class Pic:
    """A picture under way: a tone to a pixel, and which of them give light."""

    def __init__(self): self.at = {}; self.light = set()

    def dot(self, x, y, c, light=False):
        if 0 <= x < SIDE and 0 <= y < SIDE:
            self.light.discard((x, y))
            if c is None: self.at.pop((x, y), None)
            else:
                self.at[x, y] = hexc(c) if isinstance(c, str) else np.array(c, float)
                if light: self.light.add((x, y))

    def rows(self, x0, y0, rows, light="", /, **tones):
        """Written out: a letter to a pixel, '.' leaves what is there, '_' takes it away."""
        for j, r in enumerate(rows):
            for i, q in enumerate(r):
                if q == "_": self.dot(x0 + i, y0 + j, None)
                elif q != ".": self.dot(x0 + i, y0 + j, tones[q], q in light)

    def along(self, f, light=False):
        for y in range(SIDE):
            for x in range(SIDE):
                c = f((34 - x - y) / 2, x - y)
                if c is not None: self.dot(x, y, c, light)

    def rgba(self):
        q = np.zeros((SIDE, SIDE, 4), np.uint8)
        for (x, y), c in self.at.items(): q[y, x, :3] = np.clip(np.round(c), 0, 255); q[y, x, 3] = 255
        return q


def ramp(s): return [hexc(c) for c in s.split()]
def steps(*of):
    """What holds from where on: pairs of how far along and how much."""
    def f(a):
        w = of[0][1]
        for at, n in of:
            if a >= at: w = n
        return w
    return f


def blade(p, tones, first, last, up, down, bend=lambda a: 0, glint=(), flat=0, root=1.2, tip=2.2, edge=True):
    """A blade from `first` to `last`: `up` lines to the light, `down` from it, counted from its middle, which `bend` moves aside. Its edge to the light is the lightest there is, the other the darkest; between them two planes, or three with a flat one `flat` broad to either side. The hand's shade
    lies on its root, and its point is a tone lighter."""
    def f(a, b):
        if a < first or a > last: return None
        b = b - bend(a); u, d = up(a), down(a)
        if b > u or -b > d: return None
        t = 4 if edge and b > u - 1 and u > 0 else 0 if edge and -b > d - 1 and d > 0 else 3 if b > flat else 1 if b < -flat else 2
        if a < first + root: t -= 1
        if a > last - tip: t += 1
        for g in glint:
            if g <= a <= g + 0.6: t = 5 if b >= 0 else 3
        return tones[int(np.clip(t, 0, 5))]
    p.along(f)


def grip(p, tones, first, last, half=1, turn=2):
    """What the hand holds, bound round and round."""
    def f(a, b):
        if a < first or a > last or abs(b) > half: return None
        k = int(np.floor(a * 1.0 + 0.25)) % turn; return tones[int(np.clip(2 + (1 if b > 0 else -1 if b < 0 else 0) + (1 if k == 0 else -1), 0, 5))]
    p.along(f)


def guard(p, t, kind="swept", stone=None, light=False):
    """What keeps the hand from the blade: two arms across it, lit along their upper side. `swept`: their ends drawn up toward the point; `straight`; `block`, short and thick; `horns`, their ends curled back. `stone`: dark, middle and light of what is set where they meet."""
    y, o, r, d = t[4], t[3], t[2], t[1]
    arms = dict(swept=((12, 10, y), (13, 10, o), (13, 9, y), (14, 9, o), (14, 8, y), (15, 8, o), (15, 7, y), (15, 6, y), (16, 7, r), (10, 12, o), (10, 13, r), (9, 13, o), (9, 14, r), (8, 14, o), (8, 15, r), (7, 15, o), (6, 15, o), (7, 16, d)),
                straight=((12, 10, y), (13, 10, o), (13, 9, y), (14, 9, o), (14, 8, y), (15, 8, o), (15, 7, y), (16, 7, o), (10, 12, o), (10, 13, r), (9, 13, o), (9, 14, r), (8, 14, o), (8, 15, r), (7, 15, o), (7, 16, d), (16, 8, r)),
                block=((12, 9, y), (13, 9, y), (12, 10, o), (13, 10, o), (13, 8, y), (14, 8, y), (14, 9, o), (15, 8, o), (14, 10, r), (15, 9, r), (9, 12, o), (9, 13, r), (10, 12, o), (10, 13, r), (8, 13, o), (8, 14, r), (9, 14, d), (8, 15, d), (10, 14, d)),
                horns=((12, 10, y), (13, 10, o), (13, 9, y), (14, 9, o), (14, 8, y), (15, 8, y), (15, 9, o), (16, 9, y), (16, 10, r), (10, 12, o), (10, 13, r), (9, 13, o), (9, 14, r), (8, 14, o), (8, 15, o), (9, 15, r), (9, 16, o), (10, 16, r)))[kind]
    for q in arms + ((11, 11, o), (12, 11, o), (11, 12, r), (12, 12, r)): p.dot(*q)
    if stone:
        for x_, y_, c in ((11, 11, stone[1]), (12, 11, stone[2]), (11, 12, stone[0]), (12, 12, stone[1])): p.dot(x_, y_, c, light)


def knob(p, tones, x=14, y=14, rows=(".dc", "dcb", "cba")):
    p.rows(x, y, rows, a=tones[1], b=tones[2], c=tones[3], d=tones[5])


GOLD = ramp("#5e3218 #96601e #cf9630 #f3c84c #ffe78e #fffbdc"); LEATHER = ramp("#3a2024 #5c3428 #875232 #b47a42 #dba964 #f3d69a"); SILVER = ramp("#3c4468 #64729c #96a6ca #c4d2ea #e8f0fc #ffffff"); IRON = ramp("#2e3048 #494c68 #6e7290 #9a9eb8 #c8ccde #f0f2fa")


def old_stone():
    """A slab of a tooth, broken off aslant, three signs alight down its middle, and a little moss at its foot."""
    p = Pic(); stone = ramp("#4a4560 #6e6888 #9690aa #c0bace #e6e2ee #ffffff"); mint = ("#46c49e", "#7cf0cc", "#e4fff4")
    blade(p, stone, 6.0, 15.6, steps((6, 4), (15.2, 3)), steps((6, 4), (12.4, 3), (13.4, 2), (14.4, 1), (15, 0)), flat=1, tip=0.5)
    for x, y in ((9, 8), (6, 6), (4, 3)): p.dot(x, y, mint[2], True); p.dot(x, y + 1, mint[1], True); p.dot(x + 1, y + 1, mint[0], True)
    grip(p, LEATHER, 2.5, 4.6); guard(p, ramp("#38344c #524c6a #78708e #a8a2ba #dcd8e6 #ffffff"), "block", mint, True); knob(p, stone, 14, 14)
    for x, y, c in ((6, 12, "#4c8034"), (7, 12, "#6fae3e"), (6, 11, "#8cc84a"), (7, 11, "#b0e264"), (7, 13, "#3c6a30"), (8, 12, "#8cc84a")): p.dot(x, y, c)
    return p


def ravens_quill():
    """A raven's feather: its shaft alight, two cuts in the vane, its point dipped in ink."""
    p = Pic(); vane = ramp("#282258 #3e3788 #5d55b8 #857ede #b4b0f8 #f4f2ff"); ink = ("#4a64ff", "#86a4ff", "#dfe9ff")
    blade(p, vane, 6.5, 17, steps((6, 1), (7.5, 2), (9.5, 3), (13.4, 2), (15.4, 1), (16.4, 0)), steps((6, 1), (7.5, 2), (9.5, 3), (13.4, 2), (15.4, 1), (16.4, 0)))
    for k in range(3, 12): p.dot(k, k, "#e9e6ff" if k < 9 else "#c4beee")
    for x, y in ((9, 6), (5, 8), (6, 9)): p.dot(x, y, None)
    for x, y, c in ((0, 0, ink[2]), (1, 0, ink[2]), (0, 1, ink[0]), (1, 1, ink[1]), (2, 1, ink[1]), (1, 2, ink[0]), (2, 2, ink[1])): p.dot(x, y, c, True)
    grip(p, ramp("#2a1c30 #43294a #62406a #8a6094 #b48cc0 #dcbce6"), 2.5, 4.6); guard(p, GOLD, "swept", ("#8c1c2c", "#e23a3e", "#ffa890")); knob(p, vane); return p


def gulper():
    """Jelly that has closed over a blade: the old blade seen in it, a coin, and one drop that runs."""
    p = Pic(); jelly = ramp("#1f6438 #35904a #58ba56 #8ade66 #c6f88c #f6ffd8"); wide = steps((6, 2), (7.5, 3), (14, 2), (15.8, 1))
    blade(p, jelly, 6.5, 16.6, wide, wide)
    for k in range(4, 10): p.dot(k, k, "#eafcee" if k < 7 else "#b4dcc4"); p.dot(k - 1, k, "#86bc9c")
    p.rows(9, 6, ("yg", "go"), y="#fff0a0", g="#f3c84c", o="#b07824")
    for x, y, c in ((5, 9, "#35904a"), (5, 10, "#58ba56"), (5, 11, "#8ade66"), (5, 12, "#58ba56"), (4, 11, "#c6f88c"), (4, 12, "#8ade66"), (4, 13, "#35904a"), (5, 13, "#1f6438"), (6, 10, "#1f6438")): p.dot(x, y, c)
    grip(p, LEATHER, 2.5, 4.6); guard(p, GOLD, "horns", ("#5e3218", "#cf9630", "#fffbdc")); knob(p, GOLD); return p


def wardens_lamp():
    """A lantern as long as an arm: glass with light in it, set in dark iron."""
    p = Pic(); iron = ramp("#34324e #4e4c6c #706e92 #9c9abc #cccbe2 #f4f4ff")
    blade(p, iron, 6.5, 16.6, steps((6, 3), (15, 2), (16, 1)), steps((6, 3), (15, 2), (16, 1)), tip=1.2)
    def light(a, b):
        if a < 7.5 or a > 14.6 or abs(b) > 1: return None
        m = abs(a - 11.0); k = 0 if m < 1.6 else 1 if m < 2.8 else 2; return hexc((("#fffdf0", "#fff3b4", "#ffd766"), ("#fff8d8", "#ffe88c", "#ffc24a"), ("#ffe896", "#ffcf58", "#f49a34"))[k][0 if b > 0 else 1 if b == 0 else 2])
    p.along(light, True)
    grip(p, ramp("#2a2438 #43395a #625680 #887aa8 #b4a6d0 #dcd2f0"), 2.5, 4.6); guard(p, iron, "swept", ("#f49a34", "#ffd766", "#fffdf0"), True); knob(p, ramp("#7a3c18 #b0601c #e89430 #ffc24a #ffe88c #fffdf0")); return p


def fifth_ember():
    """Charcoal, one edge of it still burning, and two cracks the fire has got into."""
    p = Pic(); char = ramp("#38262e #50363e #6a4a52 #84626a #a48288 #dcc4b8"); wide = steps((6, 3), (13.6, 2), (15.4, 1), (16.6, 0))
    blade(p, char, 6.5, 16.8, wide, wide, edge=True)
    p.along(lambda a, b: None if a < 7.4 or b < wide(a) - 1 or b > wide(a) or b < 0 else hexc(("#fff6c4" if a > 12.4 else "#ffe07a") if b == wide(a) else ("#ffb84c" if a > 11 else "#ff8c30")), True)
    for x, y, c in ((0, 0, "#fff6c4"), (1, 1, "#ffe07a"), (5, 5, "#ff8c30"), (4, 5, "#e05a2c"), (4, 6, "#b83c28"), (9, 9, "#ff8c30"), (8, 9, "#e05a2c"), (8, 10, "#b83c28")): p.dot(x, y, c, True)
    grip(p, LEATHER, 2.5, 4.6); guard(p, ramp("#4c2a1e #7c4626 #b06c32 #dc9a48 #f8cc78 #fff0c0"), "horns", ("#d8482a", "#ff9a34", "#ffe890"), True); knob(p, ramp("#7a2a1c #b8401f #f07028 #ffa83c #ffd870 #fff8d0")); return p


def geode_heart():
    """An amethyst cut to a blade, out of a stone with more of them in it."""
    p = Pic(); gem = ramp("#48288c #6c40bc #9560e2 #bd90fa #e6d0ff #ffffff"); rock = ramp("#3a3850 #55536e #7a7894 #a4a2bc #d0cee2 #f4f4ff")
    blade(p, gem, 6.5, 17, steps((6, 3), (12.6, 2), (14.6, 1), (16.4, 0)), steps((6, 3), (12.6, 2), (14.6, 1), (16.4, 0)), glint=(12.0,))
    for x, y in ((0, 0), (1, 1), (1, 0)): p.dot(x, y, "#ffe0f6")
    p.dot(0, 1, "#ff9ed8"); p.dot(1, 2, "#e07ad0")
    grip(p, ramp("#2c2a3c #46445a #66647e #8c8aa6 #b8b6ce #e0e0f0"), 2.5, 4.6); guard(p, rock, "block", ("#6c40bc", "#bd90fa", "#f4e6ff"))
    for x, y, c in ((15, 4, "#e8fdff"), (15, 5, "#b6f0ff"), (14, 6, "#e8fdff"), (15, 6, "#7edcf4"), (14, 7, "#b6f0ff"), (15, 7, "#3a9cd0"), (16, 6, "#e8fdff"), (16, 7, "#7edcf4"), (4, 15, "#e8fdff"), (5, 15, "#7edcf4"), (6, 14, "#e8fdff"), (6, 15, "#7edcf4"), (7, 14, "#7edcf4"), (7, 15, "#3a9cd0"), (6, 16, "#3a9cd0")): p.dot(x, y, c)
    knob(p, rock); p.dot(15, 15, "#7edcf4"); return p


def starfall():
    """The night sky as a blade: dark at the hand, morning at its point, and three stars in it."""
    p = Pic(); up = steps((6, 2), (8, 3), (13.4, 2), (15.2, 1), (16.4, 0)); night = ramp("#1c2466 #2c3f9e #4468d6 #6e9cff #b4dcff #ffffff")
    def sky(a, b):
        w = up(a)
        if a < 6.5 or a > 17 or abs(b) > w: return None
        t = (0 if a < 9 else 1 if a < 12.4 else 2 if a < 15 else 3) + (2 if b == w else 1 if b > 0 else 0 if b > -w else 0); return night[int(np.clip(t + (1 if b == 0 else 0), 0, 5))]
    p.along(sky)
    for x, y, c in ((4, 3, "#ffffff"), (7, 7, "#ffeea8"), (10, 8, "#ffffff"), (8, 10, "#9cc4ff")): p.dot(x, y, c, True)
    grip(p, ramp("#1c2050 #2c3476 #44509e #6c7cc8 #9cacf0 #d0dcff"), 2.5, 4.6); guard(p, SILVER, "swept", ("#e8a840", "#ffe48a", "#ffffff"), True); knob(p, ramp("#8a5a20 #c08a34 #f0c050 #ffe48a #fff6cc #ffffff")); return p


def tidecutter():
    """A captain's cutlass: bent as a wave is, foam along its edge, a gold basket for the hand."""
    p = Pic(); sea = dict(d="#175468", k="#23808e", m="#3cb0b0", l="#74dccc", f="#c8faec", w="#ffffff")
    p.rows(2, 0, (".fww....", "dmllw...", "dkmlfw..", ".dkmlfw.", "..dkmlfw", "...dkmlf", "...ddkml", "....dkml", ".....dkm", "......dk", "......dk"), **sea)
    for x, y, c in ((9, 6, "w"), (9, 7, "f"), (9, 8, "f"), (9, 9, "l"), (10, 9, "f"), (9, 10, "m"), (10, 10, "l"), (10, 7, "w"), (10, 8, "w")): p.dot(x, y, sea[c])
    grip(p, ramp("#4a1828 #762438 #a83a48 #d8605c #f49888 #ffd8c8"), 2.5, 4.6)
    for x, y, c in ((11, 9, 4), (12, 9, 4), (13, 8, 4), (14, 8, 4), (15, 9, 3), (15, 8, 4), (16, 9, 4), (16, 10, 3), (17, 11, 3), (16, 11, 2), (17, 12, 3), (17, 13, 2), (16, 14, 2), (17, 14, 1), (11, 10, 3), (12, 10, 2), (10, 11, 3), (10, 12, 2), (9, 12, 3), (9, 13, 2), (8, 13, 3), (8, 14, 1), (7, 13, 3), (11, 11, 3), (11, 12, 1)): p.dot(x, y, GOLD[c])
    p.rows(15, 15, ("wp", "pq"), w="#ffffff", p="#d8ccec", q="#9c8cb8"); return p


def petalfall():
    """Slim and a little bent, a whole blossom for a guard."""
    p = Pic(); pink = ramp("#8e2c5c #c04c80 #ec7ca8 #ffacc8 #ffd8e6 #ffffff"); b_ = lambda a: [0, 0, 0, 0, 0, 1, 1, 1, 2, 3, 4][int(np.clip(a - 6, 0, 10))]
    blade(p, pink, 7.0, 16.6, steps((6, 1), (16.0, 0)), steps((6, 1), (9, 2), (14, 1)), bend=b_)
    grip(p, ramp("#4a1430 #741e44 #a03058 #cc5478 #f08ca4 #ffc8d4"), 1.5, 4.6)
    p.rows(7, 7, ("...ww.w...", "...wlllm..", ".w.mllm.ww", "wllmmmmwll", "lllmyymlll", ".mlmyommlm", "..mmmmdmm.", ".wlld.dld.", ".llmd.dlld", "..md...md."), w="#ffffff", l="#ffd8e6", m="#ffa8c4", d="#d4608e", y="#fff0a0", o="#f0a83c"); p.rows(15, 15, ("yo", "og"), y="#ffe78e", o="#cf9630", g="#96601e"); return p


def honeysting():
    """A bee's sting: amber that thins to a needle, a cell of comb at the hand, and the bee's own stripes on the grip."""
    p = Pic(); amber = ramp("#8a4414 #bc6c1c #ec9c2c #ffc84c #ffe894 #fffbe0"); dark = ramp("#3c2220 #54302a #7a4a38 #a4705a #c89c84 #ecd0bc")
    blade(p, amber, 6.5, 14.4, steps((6, 3), (8.4, 2), (11.4, 1), (13.4, 0)), steps((6, 3), (8.4, 2), (11.4, 1), (13.4, 1)), glint=(10.0,), tip=0)
    for x, y, c in ((0, 0, dark[3]), (1, 0, dark[4]), (0, 1, dark[1]), (1, 1, dark[2]), (2, 1, dark[3]), (1, 2, dark[1]), (2, 2, dark[2]), (3, 2, amber[4]), (2, 3, amber[1])): p.dot(x, y, c)
    p.along(lambda a, b: None if a > 4.2 or a < 0.4 or abs(b) > (3 if 1.4 < a < 3.1 else 2 if 0.9 < a < 3.6 else 1) else hexc((("#fff0ac", "#ffd05a", "#d8902c"), ("#8a5a40", "#64402f", "#472b24"))[int(a + 0.4) % 2][0 if b > 0 else 1 if b == 0 else 2]))
    p.rows(8, 8, (".kkk..", "kyyyk.", "kywyok", "kyyook", ".kook.", "..kk.."), "yw", k="#7a4418", y="#ffc84c", w="#fff6c0", o="#e08c24"); return p


def railcutter():
    """Made of a rail: steel with a groove down its middle, two bolts, and a miner's lamp where the hand is."""
    p = Pic(); steel = ramp("#30384e #4c5872 #76849e #a6b4ca #d8e2f0 #ffffff")
    blade(p, steel, 6.5, 15.6, lambda a: 3, lambda a: 3, tip=1.2)
    p.along(lambda a, b: None if a < 7 or a > 14.6 or b not in (0, -1) else hexc("#46536f"))
    grip(p, ramp("#4a1c20 #742a2c #a43c36 #d0584a #f08c70 #ffc8ac"), 2.5, 4.6); guard(p, ramp("#3c2a20 #5e4026 #8a6034 #b88848 #e0b46c #fbe0a4"), "straight")
    p.rows(9, 9, (".kkk.", "kywyk", "kwwyk", "kyyok", ".kkk."), "ywo", k="#5e4026", y="#ffd860", w="#fffbd8", o="#f0a030"); knob(p, steel); return p


def whalebone():
    """A rib, worn smooth and bent, bound in blue, and a whale's tail to end in."""
    p = Pic(); c = dict(d="#94785e", k="#b89c7c", m="#dcc8a8", l="#f4e8d0", w="#ffffff")
    p.rows(0, 0, (".lww......", "dmllww....", ".dkmllw...", "...dkmlw..", "....dkmlw.", ".....dkmlw", ".....dkmll", "......dkml", "......dkml", ".......dkm", "........dk"), **c)
    for x, y, t in ((10, 6, "w"), (10, 7, "l"), (10, 8, "l"), (11, 8, "w"), (10, 9, "m"), (11, 9, "l"), (10, 10, "k"), (11, 10, "m")): p.dot(x, y, c[t])
    grip(p, ramp("#7c6450 #a08468 #ccb490 #ecdcbc #fff6e4 #ffffff"), 2.4, 5.6, turn=99)
    blue = dict(d="#1f5480", k="#3a86b4", l="#7cc8ec", w="#dcf6ff", c="#5ce0d0", g="#e4fffa", t="#2c9c9c")
    p.rows(8, 8, ("...wl.", "..wlk.", ".kcgl.", "kltck.", ".dkk..", "......"), "cg", **blue)
    for x, y, t in ((17, 11, "w"), (17, 12, "l"), (16, 12, "w"), (16, 13, "l"), (17, 13, "k"), (15, 14, "w"), (16, 14, "k"), (15, 15, "l"), (14, 15, "w"), (14, 16, "k"), (16, 15, "d"), (13, 16, "l"), (13, 17, "k"), (12, 16, "w"), (12, 17, "l"), (11, 17, "w"), (15, 16, "d")): p.dot(x, y, blue[t])
    return p


ALL = [("Old Stone's Tooth", old_stone), ("The Stranger's Quill", ravens_quill), ("Gulper", gulper), ("Warden's Lamp", wardens_lamp), ("Fifth Ember", fifth_ember), ("Geode Heart", geode_heart), ("Starfall", starfall), ("Tidecutter", tidecutter), ("Petalfall", petalfall), ("Honeysting", honeysting),
       ("Railcutter", railcutter), ("Whalebone", whalebone)]


def sheet(out, title, k=14, before=None):
    import glob
    from PIL import Image, ImageDraw, ImageFont
    F = lambda n: ImageFont.truetype(glob.glob("/usr/share/fonts/**/DejaVuSans-Bold.ttf", recursive=True)[0], n); n = SIDE * k; cell = n + 12; rows = 2; im = Image.new("RGB", (6 * cell + 12, 48 + rows * (n + 34)), (26, 24, 32)); d = ImageDraw.Draw(im); d.text((12, 9), title, fill=(244, 220, 160), font=F(23))
    for q, (name, f) in enumerate(ALL):
        x, y = 12 + (q % 6) * cell, 48 + (q // 6) * (n + 34); d.rectangle((x, y, x + n - 1, y + n - 1), fill=(58, 54, 70)); a = Image.fromarray(f().rgba(), "RGBA").resize((n, n), 0); im.paste(a, (x, y), a); d.text((x + 2, y + n + 3), name, fill=(255, 240, 210), font=F(14))
    im.save(out); print(im.size)


if __name__ == "__main__": sheet(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else "The twelve in the bag")
