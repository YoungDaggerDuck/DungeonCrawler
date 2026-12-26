# Everybody of the Sleepy Mole, in the old man's manner (people.py): what they wear, what is on their heads, their faces, and what they do with their hands. A person is a few lines: colours, how broad, how bent, hair, hat, and at most two things besides.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import heads as H  # noqa: E402
import people as Q  # noqa: E402
from block import F  # noqa: E402
from kit import Sheet, h, hexc, ramp  # noqa: E402
from people import DEEP, HR, HU, HZ, Look, Person, egg, join, laid, lathe, limb, limbs, picture  # noqa: E402

# ------------------------------------------------------------------------------------------------------------ colours: each from a cool dark to a warm light, few enough that a round reads as one

R = lambda s: ramp(*("#" + c for c in s.split()))
SKIN = dict(fair=R("a35a48 cf8a68 e3a57e f5c496 f5c496 ffe2bc ffe2bc"), rosy=R("9c4f46 cf8268 e79c7e f8bd98 f8bd98 ffdcbc ffdcbc"), warm=R("8a4838 b8704c d08a5e e6a876 e6a876 f6c894 f6c894"), tan=R("733a30 9c5a40 b8734e d0905f d0905f e6b07a e6b07a"), brown=R("522a2a 754334 915a40 ac7350 ac7350 c8926a c8926a"), dark=R("3e2228 5a3432 74483c 8e5e48 8e5e48 ad7c5c ad7c5c"), pale=R("9a5e58 cc9282 e4b09a f8d2b8 f8d2b8 ffe9d6 ffe9d6"))
WHITE = R("8d818a a89aa0 cdc0bd e8ded6 f6efe8 fffdf6 fffdf6"); GREY = R("55505f 726c7b 918a97 b1aab2 cbc4c8 e2dcdc f3efec"); STEELHAIR = R("4a4a5c 62637a 7d8096 9a9db0 b7bac8 d2d5de eceef2")
GINGER = R("7a3020 a04424 c95f28 e47c30 f39a44 fcbc66 ffdc96"); BLOND = R("80532a a87230 cc9540 e6b654 f5d06e fee694 fff4c2"); BROWN = R("3a2426 54332c 704634 8c5c3e a8764c c49262 dcb080"); BLACK = R("26222e 332e3e 443e52 585268 706a82 8e889e b0aabc"); AUBURN = R("4a2024 6e2e2a 924030 b25638 cc7046 e29260 f4b684"); DARKBROWN = R("2e2028 442c30 5c3c38 765044 906654 ac826a c8a088")
MOSS = R("2a4434 395c3e 4d7449 688f57 8cab69 b7ca8a e3ebbb"); LEAF = R("1f3d38 2b5545 3d7050 588e5c 7bac6a a8c986 dbe8b0"); TEAL = R("1f414a 2a5a62 3c7a7c 569a94 7cbaaa a9d8c2 d8f2e0"); BLUE = R("2c3458 3a4876 4c6096 647db2 86a0ca aec2e0 dae6f2"); NAVY = R("222a48 2e3a60 3f507c 566a98 7489b2 9db0ce ccd8e8"); PLUM = R("3c2444 55345c 734a76 936694 b288ae d0acc8 ecd4e0"); ROSE = R("713450 98486a c06482 de8698 f0a8ae fbcac8 ffe8e0"); RED = R("541c2e 7a2632 a6343a cc4a42 e46a52 f49272 fec4a0")
RUST = R("4c262a 6e362f 954d38 b86a45 d58a58 ecb07a fbd8a8"); MUSTARD = R("63391f 8c5626 b87a2e d99e3e f0c058 fbdc86 fff2c0"); CREAM = R("85706e a99088 c9b2a0 e2cfb6 f2e4ca fcf4e0 fffcf2"); WOOL = R("7a6c70 9c8d8a bcaea4 d8ccbe ece2d4 f8f2e8 fffdf8"); OAK = R("3a2628 54382f 704d3a 8d6648 a98058 c69e70 e2c090"); LEATHER = R("402a2c 5c3d36 7a5442 986c50 b48662 d0a67e eac8a2"); SLATE = R("2e3448 404a62 58657f 74839b 94a3b6 b8c4d0 dee6ea"); STEEL = R("3c4460 566282 7888a4 9daec2 c0cedb e0e9ee fafdfc"); IRON = R("2c2c3c 3d3e52 53566c 6e7288 8d92a4 b2b6c2 dadce2"); GOLD = R("6e4020 9c6226 cc8e30 eeb644 fcd668 ffee9c fffad2"); NIGHT = R("1e2044 292d58 383f72 4c5690 6874aa 919cc6 c4cce2"); STRAW = R("6b4e34 8f6d40 b48f50 d2b066 e8cc84 f6e4a8 fff6d2"); LIME = R("41522c 5a7034 7a9240 9cb250 bfce6c dee598 f6f6ca"); PEACH = R("80463e a6604c cc7e5e e89e76 f8bc92 ffd8b4 fff0da")
WOOD = OAK; BOOT = R("2e2026 423034 594340 725a50 8e7464 ab927e c8b29c")


# ------------------------------------------------------------------------------------------------------------ what is worn: each a function of the person being put together

class Made:
    """Somebody under way: their person, and where their trunk stands, how broad and how high it is."""
    def __init__(self, who, pose, step, seat, way="front"):
        self.who, self.pose, self.step, self.seat, self.way = who, pose, step, seat, way; self.flank = way in ("east", "west"); self.near = 1 if way == "west" else -1; self.tips = dict(front=1.0, back=-0.15).get(way, 0.30); self.roll = dict(east=-0.40, west=0.40).get(way, 0.0); self.lift = 2.4 if way in ("east", "west") else 0.0                          # how far a brim is tipped back: from the side less, and not from behind, or it is a dish
        self.wide, self.tall = who.get("wide", 1.0), who.get("tall", 1.0); self.z = (seat - 0.6) if seat else 0.0; self.bob = 0.0
        if step is not None: self.bob = (0.0, 0.9, 0.0, 0.9)[step % 4]
        self.z += self.bob; hunch = who.get("hunch", 1.4); up = who.get("up", 13.4); self.look = Look(hunch, up * self.tall + self.z, who.get("big", 1.0)); self.p = Person(self.look)

    def body(self, d, tones, tone=0.0, tex=None): self.p.body.append((d, tones, tone, tex))
    def head(self, d, tones, tone=0.0, tex=None): self.p.head.append((d, tones, tone, tex))
    def over(self, d, tones, tone=0.0, tex=None): self.p.over.append((d, tones, tone, tex))

    def trunk(self, p, grow=0.0, lo=None, hi=None):
        """The trunk's own round, larger by `grow`, of it only what is between two heights over its foot."""
        prof = [(z * self.tall + self.z, r * self.wide + grow) for z, r in self.who["shape"]]; d = lathe(p, prof)
        if lo is not None: d = np.maximum(d, lo * self.tall + self.z - p[2])
        if hi is not None: d = np.maximum(d, p[2] - hi * self.tall - self.z)
        return d


BELL = [(0.4, 7.2), (2.6, 7.6), (6.4, 6.8), (9.2, 5.6), (10.8, 3.2)]              # a robe, the old man's own
GOWN = [(0.4, 7.6), (2.2, 7.7), (5.6, 5.9), (7.4, 5.3), (9.3, 5.2), (10.8, 3.0)]  # a dress with a waist
COAT = [(1.6, 5.9), (3.4, 6.3), (6.6, 6.2), (9.2, 5.8), (10.9, 3.2)]              # a coat or a smock, boots under it
ROUND = [(1.4, 6.0), (3.4, 7.6), (6.0, 7.8), (8.8, 6.4), (10.8, 3.4)]             # a belly


def hem(tones, high=1.5): return lambda m: m.body(lambda p: m.trunk(p, 0.35, None, m.who["shape"][0][0] + high), tones, 0.2)
def sash(tones, lo=4.6, hi=6.6, grow=0.5): return lambda m: m.body(lambda p: m.trunk(p, grow, lo, hi), tones, 0.1)
def apron(tones, half=4.2, top=7.4, low=0.0): return lambda m: m.body(lambda p: np.maximum(np.maximum(m.trunk(p, 0.6, low, top), np.abs(p[0]) - half + 0.05 * (p[2] - m.z)), -p[1]), tones, 0.35)
def bib(tones, half=3.0): return lambda m: m.body(lambda p: np.maximum(np.maximum(m.trunk(p, 0.55, 6.6, 9.8), np.abs(p[0]) - half), -p[1]), tones, 0.35)
def opened(tones, half=2.4, lo=None, slope=0.18): return lambda m: m.body(lambda p: np.maximum(np.maximum(m.trunk(p, 0.40, lo), np.abs(p[0]) - half - slope * (p[2] - m.z - 6)), -p[1]), tones, 0.25)
def scarf(tones, thick=1.7, r=3.9, tail=0):
    def on(m):
        z = 10.0 * m.tall + m.z; m.body(lambda p: np.sqrt((np.sqrt(p[0] ** 2 + (p[1] - 0.6) ** 2) - r) ** 2 + (p[2] - z + 0.12 * p[1]) ** 2) - thick, tones, 0.35)
        if tail: m.body(lambda p: limb(p, (tail * 2.0, 4.6, z - 0.4, 1.6), (tail * 2.8, 6.6, z - 5.4, 1.5)), tones, 0.3)
    return on
def shawl(tones, lo=6.0, grow=0.9, point=2.2): return lambda m: m.body(lambda p: np.maximum(m.trunk(p, grow), (lo + point * np.minimum(1, np.abs(p[0]) / 5.0) * (p[1] > 0)) * m.tall + m.z - p[2]), tones, 0.25)
def lamb(m): m.carries = "lamb"                                                   # drawn by hand (heads.py): in the arms while they have nothing else in them


def cloak(tones, grow=1.0, half=2.6): return lambda m: m.body(lambda p: np.maximum(m.trunk(p, grow, 0.6), np.where(p[1] > 0, half + 0.30 * np.maximum(0, 9.0 * m.tall + m.z - p[2]) - np.abs(p[0]), -9)), tones, 0.05)
def pads(tones, r=2.9): return lambda m: [m.body(lambda p, s=s: egg(p, (s * 5.4 * m.wide, 0.4, 9.0 * m.tall + m.z), (r, r + 0.2, r - 0.4)), tones, 0.3) for s in (-1, 1)]
def plate(tones): return lambda m: m.body(lambda p: np.maximum(m.trunk(p, 0.45, 4.4, 10.0), -p[1] - 1), tones, 0.2)
def dots(tones, at): return lambda m: [m.body(lambda p, q=q: egg(p, (q[0], q[1], q[2] * m.tall + m.z), (q[3], q[3], q[3])), tones, 0.6) for q in at]
def pack(tones, roll=None):
    def on(m):
        z = 6.6 * m.tall + m.z; m.body(lambda p: egg(p, (0, -6.0 * m.wide, z), (4.4, 2.7, 3.7)), tones, 0.0); m.body(lambda p: egg(p, (0, -7.4 * m.wide, z - 0.9), (2.6, 1.7, 2.0)), tones, 0.7)
        if roll is not None: m.body(lambda p: limb(p, (-4.0, -6.4 * m.wide, z + 3.6, 1.7), (4.0, -6.4 * m.wide, z + 3.6, 1.7)), roll, 0.2, lambda r, u, z_, n: np.where(np.abs(np.abs(r) - 2.6) < 0.6, -1.3, 0))
    return on


# ------------------------------------------------------------------------------------------------------------ hands, and what is in them. (r, u, z) from a trunk's foot: the hand on our left, then on our right; and how far out the elbow stands

FOLD = ((-1.9, 7.2, 5.2), (1.9, 7.2, 5.2), 2.6); REST = ((-6.7, 2.9, 2.9), (6.7, 2.9, 2.9), 0.4); LAP = ((-2.4, 6.8, 2.6), (2.4, 6.8, 2.6), 0.4)
POSES = dict(rest=REST, fold=FOLD, lap=LAP, hips=((-5.4, 4.2, 4.0), (5.4, 4.2, 4.0), 3.2), talk=(REST[0], (6.6, 7.6, 9.0), 0.4), talks=((-6.4, 7.2, 7.8), (6.6, 7.2, 8.4), 0.6), point=(REST[0], (9.0, 7.0, 10.0), 0.2), arms=((-8.8, 2.6, 15.6), (8.8, 2.6, 15.6), 1.0), clap=((-0.9, 8.8, 8.2), (0.9, 8.8, 8.2), 0.8), claps=((-3.8, 8.2, 8.4), (3.8, 8.2, 8.4), 1.0),
             wave=(REST[0], (9.6, 2.8, 13.2), 0.6), waves=(REST[0], (7.8, 2.8, 15.0), 0.8), cheer=(REST[0], (8.6, 3.4, 14.6), 0.8), mug=(REST[0], (3.6, 8.4, 7.2), 0.6), drink=(REST[0], (2.2, 9.0, 9.6), (8.0, 4.4, 6.0)), eat=((-2.6, 7.6, 4.4), (1.6, 9.4, 9.0), (7.6, 4.6, 5.6)), both=((-2.4, 8.6, 6.0), (2.4, 8.6, 6.0), 0.8), strum=((-3.0, 7.8, 4.6), (6.4, 6.0, 7.6), 0.8), strums=((-2.4, 7.8, 2.8), (5.2, 6.4, 6.8), 0.8), lift=(REST[0], (8.4, 2.6, 14.4), 0.8),
             work=((-2.8, 8.2, 5.4), (3.2, 8.6, 5.4), 0.8), works=((-2.8, 8.2, 5.4), (0.2, 9.4, 5.6), 0.8), broom=((-1.6, 7.6, 8.0), (3.2, 7.8, 5.0), 0.8), brooms=((-0.4, 8.2, 8.4), (5.0, 7.8, 4.6), 0.8), pipe=((-2.4, 6.8, 2.6), (3.0, 8.6, 8.4), (7.4, 4.6, 5.0)))
# from the side a hand is held before the chest or the mouth, never before the eyes: the near one first
FLANK = dict(talk=(REST[0], (1.5, 8.8, 5.6), 0.4), talks=((-3.4, 8.0, 3.8), (2.0, 9.2, 6.2), 0.6), point=(REST[0], (1.0, 11.0, 6.8), 0.2), arms=((-4.4, 9.4, 10.4), (4.0, 10.6, 11.4), 0.4), wave=(REST[0], (2.2, 11.4, 9.6), 0.2), waves=(REST[0], (2.6, 9.8, 11.8), 0.2), cheer=(REST[0], (2.0, 10.6, 9.8), 0.2), clap=((-0.9, 9.2, 5.6), (0.9, 9.2, 5.8), 0.8), claps=((-2.8, 8.6, 5.0), (2.8, 8.8, 6.6), 1.0),
             mug=(REST[0], (1.0, 8.4, 3.8), 0.4), drink=(REST[0], (0.6, 9.0, 6.6), 0.4), eat=((-2.6, 7.6, 3.4), (0.6, 9.0, 7.2), 0.4), both=((-2.2, 8.8, 4.2), (2.2, 8.8, 4.2), 0.8), strum=((-3.0, 7.2, 3.6), (3.0, 8.8, 5.4), 0.8), strums=((-2.4, 7.4, 2.2), (2.6, 8.8, 4.8), 0.8), lift=(REST[0], (5.6, 3.4, 13.2), 0.8), work=((-2.6, 8.6, 3.8), (2.6, 9.4, 4.0), 0.8), works=((-2.6, 8.6, 3.8), (0.8, 10.2, 4.6), 0.8), pipe=((-2.4, 6.8, 2.2), (0.8, 8.8, 6.2), 0.4))
OVER = ("drink", "eat", "pipe")
CROWN = ("arms", "wave", "waves", "cheer", "lift")


def arms(m):
    """Both of them, from the shoulder to the hand; the sleeve all the way, or rolled up over the elbow."""
    who = m.who; a = who.get("arm", {}); side = m.way not in ("front",); thick = a.get("w", 1.0); cloth, skin = who.get("sleeve", who["cloth"]), a.get("glove", who["skin"]); hands = FLANK.get(m.pose, POSES[m.pose]) if m.flank else POSES[m.pose]; out = hands[2]; said = out if isinstance(out, tuple) else None; out = 0.6 if said else out; T, Zz = m.tall, m.z; swing = (0, 0, 0, 0) if m.step is None else (2.6, 0, -2.6, 0)
    for k, s in enumerate((-1, 1)):
        hr, hu, hz = hands[k]; low = hands[k] in REST
        if m.step is not None and low: hu += swing[m.step % 4] * (1 if s < 0 else -1)
        if m.flank and hands is FOLD: hz -= 1.8
        if m.seat and hands[k] is REST[k]: hr, hu, hz = s * 3.6, 5.6, 4.2
        wide = m.wide if abs(hr) > 4 else 1.0; sh = np.array([s * 5.0 * m.wide, 0.0, 8.5 * T + Zz]); hd = np.array([hr * wide, hu, hz * T + Zz]); mid_ = (sh + hd) / 2; bend = max(0.0, 9.6 - np.linalg.norm(hd - sh)) * 0.42; el = mid_ + np.array([s * (0.8 + out + 0.35 * bend), -0.2 * bend, -0.45 * bend]); el = np.array([said[0] * m.wide, said[1], said[2] * T + Zz]) if said and s > 0 else el; r1, r2, r3 = 2.2 * thick, 2.5 * thick, 2.35 * thick
        if m.pose in OVER and s > 0 and not side: into = m.over
        elif m.pose in CROWN and (s > 0 or m.pose == "arms"): into = m.body
        else: into = m.body
        if a.get("rolled"):
            half = sh + (el - sh) * 1.05; into(lambda p, sh=sh, half=half: limb(p, (*sh, r1), (*half, r2)), cloth, 0.40); into(lambda p, half=half, hd=hd: limb(p, (*half, r2 - 0.5), (*hd, r3 - 0.75)), who["skin"], 0.2)
        else: into(lambda p, sh=sh, el=el, hd=hd: limbs(p, [(*sh, r1), (*el, r2), (*hd, r3 * 0.94)], 1.6), cloth, 0.40)
        if a.get("cuff") is not None: d = (hd - el) / max(1e-3, np.linalg.norm(hd - el)); into(lambda p, hd=hd, d=d: limb(p, (*(hd - d * 0.4), r3 + 0.25), (*(hd + d * 0.6), r3 + 0.25)), a["cuff"], 0.4)
        d = (hd - el) / max(1e-3, np.linalg.norm(hd - el)); f = hd + d * 1.5; into(lambda p, f=f: egg(p, tuple(f), (1.65, 1.65, 1.55)), skin, 0.3); hold(m, into, k, f, s)


def hold(m, into, k, f, s):
    """What a hand has in it."""
    what = m.who.get("holds", {}).get(m.pose) or HELD.get(m.pose)
    if what is None or what[0] != k: return
    r, u, z = f; w = what[1]
    if w == "mug": into(lambda p: lathe(p, [(z - 1.6, 1.9), (z + 2.6, 2.1)], (r, u + 0.8)), HONEYWOOD, 0.4, lambda r_, u_, z_, n: np.where((n[:, 2] < 0.6) & (np.abs(z_ - z - 0.5) < 0.6), -1.4, 0)); into(lambda p: egg(p, (r, u + 0.8, z + 2.9), (2.0, 2.0, 1.3)), CREAM, 1.0)
    elif w == "spoon": into(lambda p: limb(p, (r, u, z, 0.7), (r - 1.4 * s, u + 0.4, z + 2.4, 0.9)), HONEYWOOD, 0.8)
    elif w == "tray":
        into(lambda p: np.maximum(np.sqrt(((p[0] - r) / 7.4) ** 2 + ((p[1] - u) / 6.2) ** 2) * 6 - 6, np.abs(p[2] - z - 1.8) - 0.8), OAK, 1.0)
        for a, b in ((-3.4, -1.6), (3.2, -1.4), (0, 2.6)): into(lambda p, a=a, b=b: lathe(p, [(z + 2.4, 1.7), (z + 5.8, 1.9)], (r + a, u + b)), HONEYWOOD, 0.4); into(lambda p, a=a, b=b: egg(p, (r + a, u + b, z + 6.2), (1.9, 1.9, 1.2)), CREAM, 1.0)
    elif w == "cloth": into(lambda p: egg(p, (r, u + 1.0, z - 0.6), (2.8, 2.2, 1.2)), CREAM, 0.5)
    elif w == "ladle": into(lambda p: limb(p, (r, u, z + 2.6, 0.7), (r - 0.8 * s, u + 1.6, z - 4.4, 0.7)), IRON, 1.4)
    elif w == "broom": into(lambda p: limb(p, (r - 2.6 * s, u - 0.4, z + 8.0, 0.8), (r + 1.0 * s, u + 1.0, 2.6, 0.8)), HONEYWOOD, 0.8); into(lambda p: np.maximum(egg(p, (r + 1.2 * s, u + 1.2, 1.8), (3.6, 2.2, 2.8)), 0.2 - p[2]), STRAW, 0.2, lambda r_, u_, z_, n: np.where(np.mod(r_ + 60, 2) < 0.8, -0.8, 0))
    elif w == "book": into(lambda p: np.maximum(np.maximum(np.abs(p[0]) - 4.4, np.abs(p[1] - u - 0.6) - 2.6), np.abs(p[2] - z - 0.4 - 0.10 * np.abs(p[0])) - 0.9), RED, 0.2); into(lambda p: np.maximum(np.maximum(np.abs(p[0]) - 3.8, np.abs(p[1] - u - 0.6) - 2.2), np.abs(p[2] - z - 1.4 - 0.10 * np.abs(p[0])) - 0.7), CREAM, 0.9, lambda r_, u_, z_, n: np.where(np.abs(r_) < 0.6, -1.5, 0))
    elif w == "cards":
        for q in range(3): into(lambda p, q=q: np.maximum(np.maximum(np.abs(p[0] - (q - 1) * 1.7) - 1.0, np.abs(p[1] - u - 0.8) - 0.5), np.abs(p[2] - z - 1.6) - 1.9), CREAM, 0.7 - 0.8 * (q % 2))
    elif w == "pipe": into(lambda p: limb(p, (r, u + 0.4, z + 0.8, 1.2), (r, u + 0.4, z + 2.2, 1.4)), OAK, 0.6); into(lambda p: limb(p, (r, u, z + 1.0, 0.6), (0, 7.2 + 0.4, z + 2.6, 0.6)), OAK, 1.0)
    elif w == "lute":
        into(lambda p: egg(p, (-1.6, 9.0, 4.6 * m.tall + m.z), (4.4, 2.0, 3.8)), HONEYWOOD, 0.5); into(lambda p: egg(p, (-1.4, 10.6, 4.9 * m.tall + m.z), (1.3, 1.0, 1.2)), OAK, -0.8); into(lambda p: limb(p, (1.4, 9.2, 6.0 * m.tall + m.z, 1.0), (8.6, 7.4, 9.8 * m.tall + m.z, 0.9)), OAK, 1.0)


HONEYWOOD = R("52301f 7a4c2a a26c38 c68e4c e0b068 f2d090 ffecbe")
HELD = dict(mug=(1, "mug"), drink=(1, "mug"), cheer=(1, "mug"), eat=(1, "spoon"), lift=(1, "tray"), strum=(0, "lute"), strums=(0, "lute"))


def feet(m):
    """Two boots; and legs, where what is worn ends over them."""
    who = m.who; boots = who.get("boots", BOOT); first = who["shape"][0][0]; legs = who.get("legs", who["cloth"])
    for k, s in enumerate((-1, 1)):
        u, z = 4.4, 0.9
        if m.step is not None: u, z = ((7.6, 0.9), (3.0, 0.9), (-1.0, 1.4), (3.4, 2.4))[(m.step + (0 if s < 0 else 2)) % 4]
        r = s * 2.9 * m.wide
        if m.way == "back" and not m.seat: u -= 7.4                                                                                                     # heels, under the back of what is worn
        if m.seat:                                                                                                                                    # short legs, that hang; under a robe one lap
            k_ = (s * 3.1 * m.wide, 5.8, m.z + 1.7); low = max(1.3, m.z - 3.4)
            if first > 1: m.body(lambda p, k_=k_, s=s: limb(p, (s * 2.8 * m.wide, 1.0, m.z + 2.2, 3.1), (*k_, 2.8)), legs, 0.25); m.body(lambda p, k_=k_, low=low: limb(p, (*k_, 2.6), (k_[0], 6.6, low + 0.9, 2.1)), legs, -0.1)
            elif s > 0: m.body(lambda p: np.maximum(join(egg(p, (0, 3.4, m.z + 2.2), (6.6 * m.wide, 5.8, 3.6)), egg(p, (0, 6.2, m.z - 0.4), (5.9 * m.wide, 3.6, 3.6)), 2.0), low + 0.6 - p[2]), who["cloth"], 0.1)
            m.body(lambda p, k_=k_, low=low: egg(p, (k_[0], 7.6, low), (2.3, 2.9, 1.6)), boots, 0.1); continue
        if first > 1: m.body(lambda p, r=r, u=u, z=z: limb(p, (r, (u - 4.4) * 0.5 + 0.8, 3.6 + m.bob, 2.4), (r, u - 1.0, z + 0.6, 2.1)), legs, -0.2)
        m.body(lambda p, r=r, u=u, z=z: egg(p, (r, u, z), (2.4, 3.0, 1.6)), boots, 0.1)


# ------------------------------------------------------------------------------------------------------------ heads

def skull(m): L = m.look; m.head(lambda p: L.skull(p), m.who["skin"], 0.0)
def nose(r=1.7, u=5.7, z=0.9, tone=-0.35):
    def on(m): m.who["face"].setdefault("nose", r); m.head(lambda p: m.look.egg(p, (0, u, z) if not m.flank else (0, 5.9, -1.5), (r, 1.5, 1.3) if not m.flank else (2.2, 1.0 + 0.45 * r, 1.0 + 0.2 * r)), m.who.get("nose", m.who["skin"]), tone if not m.flank else 0.0)
    return on
def ears(m): [m.head(lambda p, s=s: m.look.egg(p, (s * 6.3, 0.2, -1.4) if m.way == "front" else (s * 6.4, 1.2, -0.4) if not m.flank else (m.near * 5.6, -0.9, 2.3), (1.5, 1.8, 1.9) if m.way != "back" else (1.2, 1.4, 1.8)), m.who["skin"], -0.25) for s in (-1, 1)]
def locks(k=1.1, deep=0.55, lean=0.0): return lambda r, u, z, n: np.where(np.mod(r * k + lean * z + 0.4 * np.sin(z * 0.9) + 60, 2.6) < 0.8, -deep, 0)


def profile(m, r, z):
    """How far up the picture from the head's middle a place of it is seen, from the side."""
    return z + (0.69 * r if m.way == "east" else -0.69 * r)


def hair(tones, line=lambda r: 1.0 + 0 * r, grow=0.8, side=4.6, low=-3.4, nape=-4.4, tex=None, tone=0.0, cheek=1.5):
    """
    Hair that lies on the head: over the brow down to `line` (pixels over the head's middle, as one sees it from the front, by how far across), beside the face from `side` out down to `low` and forward to `cheek`, behind down to `nape`.
    """
    def on(m):
        L = m.look
        def d(p):
            r, u, z = L.at(p)
            if m.way == "back": return np.maximum(L.skull(p, grow), -np.minimum(np.minimum(2.6 - u, z - nape), 3.2 - z if m.who.get("side", {}).get("under") is not None else 9) * 0.8 * L.big)
            if m.flank: e = profile(m, r, z); return np.maximum(L.skull(p, grow), -np.maximum(np.minimum(e - 1.6 - 0.5 * (line(3.0) - 1.2) - 0.10 * u, 2.0), np.minimum(cheek - 2.1 - u, e - nape + 0.6)) * 0.8 * L.big)
            v = z - DEEP * u; keep = np.maximum(np.minimum(v - line(r), 2.0), np.minimum(np.minimum(np.abs(r) - side, z - low), cheek - u)); keep = np.maximum(keep, np.minimum(-u - 0.6, z - nape)); return np.maximum(L.skull(p, grow), -keep * 0.8 * L.big)
        m.head(d, tones, tone, tex or locks())
    return on


def fall(tones, low=-7.5, r=6.0, w=2.4, back=True, u=-0.6, tone=-0.1):
    """Long hair, down beside the face and behind."""
    def on(m):
        b = 2.2 if m.flank else 0.0
        for s in (-1, 1): m.head(lambda p, s=s: m.look.limbs(p, [(s * 5.4, u - b, 1.5, w), (s * r, u + 0.4 - b, -2.0, w), (s * (r - 0.4), u + 1.0 - b * 0.7, low, w - 0.7)]), tones, tone, locks())
        if back and m.way != "front": m.head(lambda p: m.look.limbs(p, [(0, -2.6, 0.0, 5.4), (0, -3.4, low * 0.6, 5.0), (0, -3.0, low, 4.0)]), tones, tone, locks())
    return on


def bun(tones, r=3.0, at=(0, -1.6, 6.0), tone=0.15): return lambda m: m.head(lambda p: m.look.egg(p, at, (r, r, r * 0.9)), tones, tone, locks(1.0, 0.5, 0.8))
def plait(tones, s=1, low=-8.5, w=1.9):
    def on(m):
        for k in range(4): t = k / 3; m.head(lambda p, t=t: m.look.egg(p, (s * (5.8 - 1.2 * t), 1.2 + 3.4 * t, -2.2 + (low + 2.2) * t), (w, w, w + 0.2)), tones, 0.2 - 0.25 * (t > 0.9))
    return on
def curls(tones, grow=2.2, n=26, r=2.5, low=-3.6, line=2.2, tone=0.05):
    """A head of curls: many small rounds on it, none before the face."""
    def on(m):
        at = []
        for k in range(n):
            a, b = 2.399963 * k, 1 - 1.55 * (k + 0.5) / n; s = np.sqrt(max(0, 1 - b * b)); q = np.array([s * np.cos(a) * (HR + grow - 1.4), s * np.sin(a) * (HU + grow - 1.4), b * (HZ + grow - 1.0)])
            if (profile(m, q[0], q[2]) < line + 1.2 and q[1] > -0.4) if m.flank else (q[2] - DEEP * q[1] < line + 1.0 and abs(q[0]) < 6.6 and q[1] > 0): continue
            at.append(q)
        def d(p):
            o = None
            for q in at: e = m.look.egg(p, tuple(q), (r, r, r)); o = e if o is None else np.minimum(o, e)
            return o
        m.head(d, tones, tone)
    return on
def tufts(tones, r=2.0): return lambda m: m.way == "back" and m.head(lambda p: (lambda q: np.maximum(m.look.skull(p, 0.8), np.maximum(q[2] - 1.2 + 0.05 * q[0] ** 2, q[1] - 1.0) * 0.8))(m.look.at(p)), tones, 0.0, locks()) or [m.head(lambda p, s=s: m.look.egg(p, (s * 6.2, -0.6, -0.8), (r, r + 0.8, r + 0.7)), tones, 0.1) for s in (-1, 1)]
def pigtails(tones, r=2.6): return lambda m: [m.head(lambda p, s=s: m.look.egg(p, (s * 6.8, -0.6, 1.6) if not m.flank else (m.near * 5.6, -4.4, 2.4), (r, r, r * 0.95)), tones, 0.15, locks(1.0, 0.5, 0.8)) for s in (-1, 1)]
def tail(tones, low=-7.0): return lambda m: m.head(lambda p: m.look.limbs(p, [(0, -5.6, 1.0, 2.6), (0, -7.2, -2.5, 2.4), (0, -6.8, low, 1.3)]), tones, 0.0, locks())


def beard(tones, low=-8.2, wide=6.3, tip=1.4, lip=True, tone=0.25, tex=None):
    """A beard round the jaw, down to `low`, and what grows on the lip."""
    def on(m):
        L = m.look; w = min(4.4, wide * 0.64); k = 1.9 if m.flank else 0.0; m.head(lambda p: join(L.egg(p, (0, 2.9 - 0.3 * k, -2.7 - k), (wide, 4.1, 3.0)), L.limbs(p, [(0, 4.3 - 0.4 * k, -4.2 - k * 0.8, w), (0, 5.2 - 0.6 * k, low + tip, tip)]), 2.0), tones, tone, tex or (lambda r, u, z, n: np.where((np.mod(r * 0.9 + 0.35 * z + 60, 3.4) < 0.8) & (n[:, 1] > 0), -0.6, 0)))
        if lip: [m.head(lambda p, s=s: L.limbs(p, [(s * 1.0, 6.2, -0.6 - 1.7 * k, 1.25), (s * 4.4, 4.8 - k, -1.3 - k, 1.0)]), tones, tone + 0.35) for s in (-1, 1)]
    return on
def stache(tones, wide=4.4, droop=-1.2, w=1.2, tone=0.3): return lambda m: [m.head(lambda p, s=s: m.look.limbs(p, [(s * 0.8, 6.2, -0.4 - 2.9 * m.flank, w), (s * wide * (0.4 if m.flank else 1), 4.9 - 1.6 * m.flank, -0.4 + droop - 2.2 * m.flank, w * 0.6)]), tones, tone) for s in (-1, 1)]
def goatee(tones, low=-6.6): return lambda m: m.head(lambda p: m.look.limbs(p, [(0, 5.0 - m.flank, -3.0 - 2.0 * m.flank, 2.0), (0, 5.4 - m.flank, low - m.flank, 0.9)]), tones, 0.2)
def visor(tones, up=1.7, u=5.4, wide=4.4): return lambda m: m.way != "front" or m.head(lambda p: m.look.limbs(p, [(-wide, u - 2.2, up + 0.3 + DEEP * (u - 2.2), 1.0), (0, u + 0.6, up + DEEP * (u + 0.6), 1.35), (wide, u - 2.2, up + 0.3 + DEEP * (u - 2.2), 1.0)], 1.0), tones, 0.1)
def crest(tones): return lambda m: m.head(lambda p: m.look.limbs(p, [(0, 1.2, 6.6, 0.8), (0, -0.6, 9.4, 2.3), (0, -4.2, 9.2, 2.6), (0, -7.4, 5.4, 2.0), (0, -8.4, 1.6, 0.8)]), tones, 0.4, lambda r, u, z, n: np.where(np.mod(u + 0.6 * z + 60, 3.0) < 0.9, -0.8, 0))


# ---- hats. A brim is tilted back, or one would see nothing of the face

def brim(tones, r=10.4, z=2.4, tilt=0.52, thick=0.9, u=-0.4, up=lambda a: 0 * a, tone=0.0):
    return lambda m: m.head(lambda p: (lambda q: np.maximum(np.sqrt(q[0] ** 2 + ((q[1] - u) / 0.94) ** 2) - r, np.abs(q[2] - z - m.lift - tilt * m.tips * (q[1] - u) - m.roll * q[0] - up(q[0])) - thick) * 0.8)(m.look.at(p)), tones, tone, lambda r_, u_, z_, n: np.where(n[:, 2] < 0.2, -0.6, 0))
def dome(tones, r=6.0, z=3.0, high=4.4, u=-0.8, p_=2.0, tone=0.0, tex=None): return lambda m: m.head(lambda p: np.maximum(m.look.egg(p, (0, u, z + m.lift), (r, r, high)), (z + m.lift - 0.6 - m.look.at(p)[2]) * 0.8), tones, tone, tex)
def band(tones, r=6.3, z=3.4, u=-0.8, thick=0.9, tilt=0.52): return lambda m: m.head(lambda p: (lambda q: np.maximum(np.sqrt(q[0] ** 2 + (q[1] - u) ** 2) - r, np.abs(q[2] - z - m.lift - tilt * m.tips * (q[1] - u) - m.roll * q[0]) - thick))(m.look.at(p)), tones, 0.3)
def big3(a, b, c): return np.maximum(np.maximum(a, b), c)
def fillet(tones, z=1.6, grow=2.1, thick=0.8, tilt=0.62): return lambda m: m.head(lambda p: (lambda q: big3(m.look.skull(p, grow - (0.16 * np.maximum(q[1], 0) if m.flank else 0)), (np.abs((profile(m, q[0], q[2]) - 0.9 - 0.5 * z - 0.10 * q[1]) if m.flank else (q[2] - z - tilt * m.tips * q[1] + (0.6 if m.way == "back" else 0))) - thick * (0.85 if m.flank else 1)) * 0.8 * m.look.big, (q[1] - 5.9) if m.flank else -99))(m.look.at(p)), tones, 0.3)
def wreath(tones, n=9, z=2.0, r=6.4, size=1.35, tilt=0.62):
    def on(m):
        for k in range(n): a = 2 * np.pi * (k + 0.5) / n; x, u = r * np.sin(a), (r - 0.4) * np.cos(a); up = z + tilt * m.tips * u + 0.6 if not m.flank else 2.6 + 0.20 * u + m.near * 0.69 * x; m.flank and x * m.near < -0.5 or m.head(lambda p, x=x, u=u, up=up: m.look.egg(p, (x, u, up), (size,) * 3), tones[k % len(tones)], 0.6)
    return on
def cap(tones, line=1.6, grow=1.3, side=5.4, low=-0.6, tone=0.1, tex=None):
    """A cloth, a cap or a helmet that lies close: over the head down to `line` in front and to `low` at the sides and behind."""
    def on(m):
        L = m.look
        def d(p):
            r, u, z = L.at(p)
            if m.flank: e = profile(m, r, z); keep = e - np.where(u > -1.0, 1.2 + 0.32 * (line - 1.4) + 0.12 * u, np.maximum(low - 1.4, 1.0 + 1.0 * (u + 1.0)))
            else: keep = np.where(u > 1.5, z - DEEP * u - line, z - low - 0.35 * (u + 6) * (u < 1.5))
            return np.maximum(L.skull(p, grow - (0.16 * np.maximum(u, 0) if m.flank else 0)), -keep * 0.7 * L.big)
        m.head(d, tones, tone, tex(m) if getattr(tex, "of", False) else tex)
    return on
def hood(tones, grow=2.0, open_=5.0, top=1.8, low=-6.4, point=0.0, tone=0.0):
    """A hood, open at the face."""
    def on(m):
        L = m.look
        def d(p):
            r, u, z = L.at(p); e = join(L.skull(p, grow), L.limbs(p, [(0, -2.0, -2.0, 6.6), (0, -1.0, low, 6.0)]), 2.0)
            if point: e = join(e, L.limbs(p, [(0, -3.0, 4.6, 3.6), (0, -5.4, 6.4 + point, 1.0)]), 2.5)
            if m.flank: face = np.minimum(np.minimum(top + 0.2 - profile(m, r, z), u + 0.6), profile(m, r, z) + 6.4)
            else: v = z - DEEP * u; face = np.minimum(np.minimum(open_ - np.abs(r), top - v), u + 0.2)
            return np.maximum(e, face * 0.8 * L.big)
            face = np.minimum(np.minimum(open_ - np.abs(r), top - v), u + 0.2); return np.maximum(e, face * 0.8 * L.big)
        m.head(d, tones, tone)
    return on
def knot(tones, u=-6.4, z=-1.6): return lambda m: [m.head(lambda p, s=s: m.look.limbs(p, [(0, u, z, 1.5), (s * 2.8, u - 1.0, z - 3.4, 1.2)]), tones, 0.1) for s in (-1, 1)]
def cone(tones, high=11.0, bend=(3.4, -3.0), r=5.6, tone=0.0): return lambda m: m.head(lambda p: np.maximum(m.look.limbs(p, [(0, -0.8, 3.0 + m.lift, r), (bend[0] * 0.25, -1.4, 3.0 + m.lift + high * 0.5, r * 0.52), (bend[0], bend[1], 3.0 + m.lift + high, 0.9)], 2.0), (2.6 + m.lift - m.look.at(p)[2]) * 0.8 if m.flank else -99), tones, tone)
def tall(tones, r=5.0, z=3.0, high=7.4, lean=0.30, tone=0.0): return lambda m: m.head(lambda p: (lambda q: np.maximum(np.sqrt(q[0] ** 2 + (q[1] + 0.8 + lean * (q[2] - z)) ** 2) - r - 0.10 * (q[2] - z), np.maximum(z + m.lift - 1 - q[2], q[2] - z - m.lift - high)) * 0.86)(m.look.at(p)), tones, tone)
def chick(m):
    """It sits on his head, and is drawn by hand: laid on after the rest (`props`)."""
    m.props.append(("chick", (0.4, -1.2, 5.2)))
def feather(tones, s=1, at=(5.2, -0.5, 4.4), to=(7.6, -3.4, 11.0), w=1.3): return lambda m: m.head(lambda p: m.look.limbs(p, [(s * at[0], at[1], at[2], 0.7), (s * (at[0] + to[0]) / 2 + 0.6 * s, (at[1] + to[1]) / 2, (at[2] + to[2]) / 2, w), (s * to[0], to[1], to[2], 0.6)]), tones, 0.4)
def bead(tones, *at, hid=False, far=False): return lambda m: hid and m.way == "back" or [m.head(lambda p, q=q: m.look.egg(p, q[:3], (q[3],) * 3), tones, 0.6) for q in at if far or not (m.flank and q[0] * m.near < -1.0)]
def prop(name, r, u, z): return lambda m: m.props.append((name, (r, u, z)))
def ribs(m): return lambda r, u, z, n: np.where(np.mod((u if m.flank else r) + 60, 3.0) < 1.0, -1.1, 0)
ribs.of = True


# ------------------------------------------------------------------------------------------------------------ faces, drawn by hand: from the front and from the side, as the old man's is

def mixed(a, b, k): return a * (1 - k) + b * k


def face(o, m, way, eyes="open", mouth=None):
    """Eyes, brows, mouth and a blush, laid on the head's sheet."""
    who, L = m.who, m.look; f = who.get("face", {}); s = who["skin"]; dark = hexc("#33202a"); K = getattr(o, "kind", None); bare = m.bare; swart = s[3].mean() < 135; lid = mixed(s[0], dark, 0.25); lips = mixed(s[0], hexc("#8a2c3a"), 0.45) if not swart else mixed(s[2], hexc("#c05a62"), 0.55); blush = mixed(s[3], hexc("#ee7a68"), 0.42); brow = f.get("brow"); brow = mixed(who.get("hair", BROWN)[2], s[2], 0.35) if brow is None else mixed(brow, s[2], 0.35) if brow is not False else brow; x0, y0 = o.ox, o.oy + int(round(DEEP * L.u + m.mid - L.z)) + f.get("down", 0); one = L.big < 0.9
    def put(x, y, c, free=False):
        a, b = y0 + y, x0 + x
        if 0 <= a < o.on.shape[0] and 0 <= b < o.on.shape[1] and o.on[a, b] and (free or K is None or K[a, b] in bare): o.rgb[a, b] = c
    if way == "back": return o
    if who.get("glows"):                                                                                                                          # two lights in the dark of a hood
        for x in ((-3, 2) if way == "front" else (4,) if way == "east" else (-5,)): [put(x + a, 2, hexc(c), True) for a, c in ((0, "#dff6ff"), (-1 if x < 0 else 1, "#8fd0f4"))] if eyes != "shut" else None
        return o
    far = f.get("apart", 0)
    if way == "front":
        L_, R_ = -3 - far, 2 + far; n_ = f.get("nose", 1.4); red, tip = mixed(s[2], s[3], 0.25), mixed(s[2], s[3], 0.65)
        [put(x, y, red) for x, y in (((-1, 3), (0, 3)) if n_ < 1.35 else ((-1, 3), (0, 3)) if n_ < 1.65 else ((-2, 3), (-1, 3), (0, 3), (1, 3), (-1, 4), (0, 4)))]; [put(x, 2, tip) for x in ((-1, 0) if n_ >= 1.35 else ())]
        if not f.get("noblush"): [put(x, 3, blush) for x in (L_ - 2, L_ - 1, R_ + 1, R_ + 2)]
        if brow is not False:
            up = 0 if eyes != "wide" else -1
            for x, t in f.get("brows", ((-1, -1), (0, -1))): put(L_ + x, up + t, brow); put(R_ - x, up + t, brow)
        for x, d in ((L_, -1), (R_, 1)):
            if f.get("patch") == d: [put(x + a, b, dark) for a in (-1, 0, 1) for b in (1, 2)]; [put(x + d * (1 + k), 0 - k, dark) for k in range(1, 4)]; put(x - 2 * d, 0, dark); put(x - 3 * d, -1, dark); continue
            if eyes == "shut": put(x, 2, lid); put(x + d, 2, lid)
            elif eyes == "glad": put(x, 1, dark); put(x - 1, 2, dark); put(x + 1, 2, dark)
            else:
                put(x, 1, dark); put(x, 2, dark)
                if eyes == "wide": put(x + d, 1, hexc("#fffaf0")); put(x + d, 2, hexc("#fffaf0"))
        if f.get("glasses") is not None:
            g = f["glasses"]
            for x in (L_, R_): [put(x + a, b, g, True) for a, b in ((-1, 0), (0, 0), (1, 0), (-2, 1), (2, 1), (-2, 2), (2, 2), (-1, 3), (0, 3), (1, 3))]
            [put(x, 1, g, True) for x in range(L_ + 3, R_ - 2)]
        y = 6 + f.get("lip", 0); half = f.get("mouth", 1); y += (half == 0)
        if mouth is None: [put(x, y, lips, True) for x in range(-half, half)]
        elif mouth == "smile": half and ([put(x, y, lips, True) for x in range(-half, half)], put(-half - 1, y - 1, lips, True), put(half, y - 1, lips, True))
        elif mouth == "talk": [put(x, y, hexc("#5c1a2a"), True) for x in range(-1, 1)]; [put(x, y + 1, lips, True) for x in range(-1, 1)]
        elif mouth == "oh": [put(x, b, hexc("#5c1a2a"), True) for x in range(-1, 1) for b in (y - 1, y)]
        elif mouth == "laugh": [put(x, y - 1, hexc("#fff4e4"), True) for x in range(-2, 2)]; [put(x, y, hexc("#5c1a2a"), True) for x in range(-2, 2)]; [put(x, y + 1, lips, True) for x in range(-1, 1)]
    else:
        d = 1 if way == "east" else -1; q = (lambda x: x) if d > 0 else (lambda x: -1 - x); x = f.get("aside", 4); y0 = o.oy + int(round(m.mid - L.z)) + f.get("down", 0); red = mixed(s[2], s[3], 0.45); put(q(6), 2, red)
        if not f.get("noblush"): put(q(x - 2), 3, blush); put(q(x - 1), 3, blush)
        if brow is not False: [put(q(x + a), (-1 if f.get("stern") else -2) - (eyes == "wide"), brow) for a in (0, 1)]
        if f.get("patch") == d: [put(q(x + a), b, dark) for a in (-1, 0, 1) for b in (0, 1)]; [put(q(x - 2 - k), -1, dark) for k in range(4)]
        elif eyes == "shut": put(q(x), 1, lid); put(q(x - 1), 1, lid)
        elif eyes == "glad": put(q(x), 0, dark); put(q(x - 1), 1, dark); put(q(x + 1), 1, dark)
        else:
            put(q(x), 0, dark); put(q(x), 1, dark)
            if swart: put(q(x - 1), 1, mixed(s[5], hexc("#fff6ea"), 0.55))
        if f.get("glasses") is not None: [put(q(x + a), b, f["glasses"], True) for a, b in ((-1, -1), (0, -1), (1, -1), (-2, 0), (-2, 1), (2, 0), (2, 1), (-1, 2), (0, 2), (1, 2), (-3, 0), (-4, 0))]
        y = 4 + f.get("lip", 0)
        if mouth in (None, "smile"): put(q(x + 1), y, lips, True); put(q(x), y, lips, True); (put(q(x - 1), y - 1, lips, True) if mouth else None)
        elif mouth == "talk": put(q(x + 1), y, hexc("#5c1a2a"), True); put(q(x), y, hexc("#5c1a2a"), True)
        elif mouth == "oh": [put(q(x + 1), b, hexc("#5c1a2a"), True) for b in (y - 1, y)]
        elif mouth == "laugh": [put(q(a), y - 1, hexc("#fff4e4"), True) for a in (x, x + 1)]; [put(q(a), y, hexc("#5c1a2a"), True) for a in (x - 1, x, x + 1)]
    return o


# ------------------------------------------------------------------------------------------------------------ all of somebody

def made(who, pose="rest", step=None, seat=False, way="front"):
    m = Made(who, pose, step, seat, way); m.mid = 0.0 if seat else Q.MID; feet(m); m.body(lambda p: m.trunk(p), who["cloth"], who.get("tone", 0.0), who.get("tex")); [q(m) for q in who.get("wear", ())]; arms(m); who.setdefault("face", {}); skull(m); m.hats, m.under, m.props = [], [], []
    for q in who["looks"]:
        n = len(m.p.head); q(m); kind = getattr(q, "__qualname__", "").split(".")[0]; (m.under if kind in ("curls", "bun", "pigtails") else m.hats if kind not in GROWN else []).extend(m.p.head[n:])
    m.bare = {k for k, q in enumerate(m.p.head) if q[1] is who["skin"]}; return m


GROWN = {"hair", "fall", "plait", "tufts", "tail", "beard", "stache", "goatee", "nose", "ears", "skull"}        # what heads.py draws by hand from the side


def aside(m, eyes, mouth):
    """The head from the side, looking east, drawn by hand (heads.py), with its hat on."""
    who = m.who; side = who.get("side", {}); L = m.look; o = Sheet(Q.W, Q.BACK + Q.FRONT + Q.HIGH, Q.W // 2, Q.BACK + Q.HIGH); o.cast = o.glow = None; x0, y0 = o.ox, o.oy + int(round(m.mid - L.z)) + 1; s = who["skin"]; f = who["face"]; mine = {}; mix = mixed; swart = s[3].mean() < 135
    tone = dict(h=s[5], s=s[3], S=s[2], d=s[1], n=mix(s[2], s[3], 0.35), b=mix(s[3], hexc("#ee7a68"), 0.36))
    def put(x, y, c, kind="skin", over=None):
        a, b = y0 + y, x0 + x
        if over is not None and mine.get((x, y)) not in over: return
        if 0 <= a < o.on.shape[0] and 0 <= b < o.on.shape[1]: o.on[a, b] = True; o.rgb[a, b] = c; mine[(x, y)] = kind
    def lay(d, kind): [put(x, y, c, kind) for (x, y), c in d.items()]
    def solid(parts):
        if parts: q = picture(parts, "east", (), m.mid + 1.0, cast=False, heads=True); a, b = np.nonzero(q.on); o.on[a, b] = True; o.rgb[a, b] = q.rgb[a, b]; [mine.__setitem__((int(v) - x0, int(u) - y0), "hat") for u, v in zip(a, b)]
    if who.get("glows"):                                                                                                                              # a hood with nobody in it but two lights
        solid(m.p.head); [put(x, 1, hexc(c), "eye") for x, c in ((3, "#dff6ff"), (4, "#8fd0f4"))] if eyes != "shut" else None; return o
    size = H.smaller if side.get("small") else (lambda r: r)
    def plate(only=lambda x, y: True): [put(x, y, tone[c]) for x, y, c in H.cells(size(H.FACE)) if only(x, y)]; [put(x, y, tone[c]) for x, y, c in H.NOSES[side.get("nose", "plain")]]
    plate((lambda x, y: y > -3 or x > -5) if side.get("under") is not None else (lambda x, y: True))
    if side.get("ear", True): [put(x, y, tone[c]) for x, y, c in H.EAR]
    if m.under: solid(m.under)
    if side.get("open") is not None: plate(lambda x, y: x > side["open"] and y > -4)                                                                               # curls stand back from the face
    over = side.get("under")
    if side.get("hair"): lay(H.shaded(size(H.HAIR[side["hair"][0]]), side["hair"][1], over=over), "hair")
    if side.get("tail") is not None: lay(H.shaded(H.PIGTAIL, side["tail"], 3.4, 1.2, 0.0), "hair")
    if side.get("veil") is not None: lay(H.shaded(H.VEIL, side["veil"], 2.8, 1.9, 1.0, 3.4, over=over), "hair")
    if side.get("bun") is not None: lay({(x, y - 4): c for (x, y), c in H.shaded(H.BUN, side["bun"], 2.6, 1.5, 0.0).items()}, "hair")
    if side.get("plait") is not None: lay(H.shaded(H.PLAIT, side["plait"], 3.2, 0.9, 0.0), "hair")
    if side.get("beard"): lay(H.shaded(H.BEARDS[side["beard"][0]], side["beard"][1], 3.3, 1.5, 0.8, 3.6, beard=True), "beard")
    if side.get("lip"): lay(H.shaded(H.BEARDS[side["lip"][0]], side["lip"][1], 4.0 if side["lip"][0] != "fine" else 1.6, 1.2, 0.0, beard=True), "lip")
    # what the face does
    dark = hexc("#2c1a24"); lid = mix(s[0], dark, 0.25); lips = mix(s[1], hexc("#a83a48"), 0.5) if not swart else mix(s[2], hexc("#b8505a"), 0.55); inside = hexc("#5c1a2a"); brow = f.get("brow"); brow = mix(who.get("hair", BROWN)[2], s[2], 0.30) if brow is None else mix(brow, s[2], 0.35) if brow is not False else brow; skin = ("skin",)
    if not f.get("noblush"): [put(x, 3, tone["b"], "skin", skin) for x in (0, 1)]
    x = 3
    if brow is not False: [put(x + a, (-1 if f.get("stern") else -2) - (eyes == "wide"), brow, "brow", skin) for a in (-1, 0, 1)]
    if eyes == "shut": [put(x + a, 1, lid, "eye", skin) for a in (-1, 0)]
    elif eyes == "glad": put(x, 0, dark, "eye", skin); [put(x + a, 1, dark, "eye", skin) for a in (-1, 1)]
    else:
        for b in (0, 1): put(x, b, dark, "eye", skin); (put(x + 1, b, hexc("#fffaf0"), "eye", skin) if eyes == "wide" else None)
    if f.get("glasses") is not None: [put(x + a, b, f["glasses"], "glasses") for a, b in ((-1, -1), (0, -1), (1, -1), (-2, 0), (-2, 1), (2, 0), (2, 1), (-1, 2), (0, 2), (1, 2), (-3, 0), (-4, 0), (-5, 0))]
    y = 5; on = ("skin", "beard", "lip"); big = side.get("lip", ("",))[0] == "walrus"
    if mouth in (None, "smile"):
        if not big: put(5, y, lips, "mouth", on); put(4, y, lips, "mouth", on); (put(3, y - 1, lips, "mouth", on) if mouth and not side.get("beard") else None)
    elif mouth == "talk": [put(a, y + big, inside, "mouth", on) for a in (4, 5)]
    elif mouth == "oh": [put(5, b + big, inside, "mouth", on) for b in (y - 1, y)]; put(4, y + big, inside, "mouth", on)
    elif mouth == "laugh": [put(a, y - 1 + big, hexc("#fff4e4"), "mouth", on) for a in (3, 4, 5)]; [put(a, y + big, inside, "mouth", on) for a in (3, 4, 5)]; put(4, y + 1 + big, inside, "mouth", on)
    solid(m.hats); props(o, m, "east")
    if side.get("peak") is not None: [put(x, y, side["peak"][3 + k], "hat") for x, y, k in H.PEAK]
    return o


def carried(b, m, way):
    """What somebody has in their arms, laid on their body."""
    what = getattr(m, "carries", None)
    if what is None or m.pose not in ("rest", "fold", "lap", "talk"): return b
    rows = getattr(H, what.upper())[{"front": "front", "back": "back"}.get(way, "side")]; pal = dict(w=hexc("#fff8ec"), W=hexc("#e2d2c0"), v=hexc("#b8a296"), k=hexc("#6e5c62"), e=hexc("#241820")); x, y = (-5, -9) if way == "front" else (1, -10); y += int(round(m.mid - Q.MID - m.z))
    for j, row in enumerate(rows):
        for i, c in enumerate(row[::-1] if way == "west" else row):
            if c != ".": a, q = b.oy + y + j, b.ox + (x + i if way != "west" else -1 - x - len(row) + 1 + i); b.on[a, q] = True; b.rgb[a, q] = pal[c]; b.near[a, q] = 50.0
    return b


def props(o, m, way):
    """What is small and drawn by hand, on a head: the chick."""
    for name, (r, u, z) in m.props:
        rows = getattr(H, name.upper())[{"front": "front", "back": "back"}.get(way, "side")]; pal = dict(Y=hexc("#fff0a0"), y=hexc("#fcd358"), O=hexc("#dc9c38"), e=hexc("#33202a"), k=hexc("#ea6a34"), w=hexc("#fffaf0"), W=hexc("#ead9c4"), v=hexc("#c4ad9c")); L = m.look; x, y = (r, u) if way == "front" else (-r, -u) if way == "back" else (u, 0.0); a, b = o.oy + int(round(m.mid + DEEP * (y * L.big + (L.u if way == "front" else -L.u if way == "back" else 0)) - L.z - z * L.big)), o.ox + int(round(x * L.big))
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c != ".": o.on[a - len(rows) + 1 + j, b - len(row) // 2 + i] = True; o.rgb[a - len(rows) + 1 + j, b - len(row) // 2 + i] = pal[c]
    return o


def turned_over(s): o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - 1 - s.ox, s.oy); o.on[:], o.rgb[:] = s.on[:, ::-1], s.rgb[:, ::-1]; o.cast = o.glow = None; return o


def parts_of(who, way="front", pose=None, step=None, seat=False, eyes="open", mouth=None, looks=None):
    """The trunk, the head and what is held before the face, a sheet each, their foot at the origin."""
    m = made(who, pose or who.get("pose", "rest"), step, seat, looks or way); P = m.p; b = carried(picture(P.body, way, P.head, m.mid), m, way); turn = looks or way
    if turn in ("east", "west"):
        e = made(who, pose or who.get("pose", "rest"), step, seat, "east"); hd = aside(e, eyes, mouth)
        if turn == "west": q = turned_over(hd); hd = Sheet(b.on.shape[1], b.on.shape[0], b.ox, b.oy); u = b.ox - q.ox; hd.on[:, max(0, u):], hd.rgb[:, max(0, u):] = q.on[:, :hd.on.shape[1] - max(0, u)], q.rgb[:, :hd.on.shape[1] - max(0, u)]
    else: hd = face(picture(P.head, turn, P.body, m.mid, cast=False, heads=True), m, turn, eyes, mouth); props(hd, m, turn); hidden(hd, b, way)
    ov = picture(P.over, way, (), m.mid, cast=False) if P.over else None; return b, hd, ov


def hidden(hd, b, way):
    """Of a head only what is not behind the shoulders: whichever of the two lies further south at a pixel stands before the other."""
    m = hd.on & b.on & (b.near > hd.near + (0.6 if way == "back" else 2.0)); hd.on[m] = False


def figure(who, way="front", pose=None, step=None, seat=False, eyes="open", mouth=None, looks=None):
    b, hd, ov = parts_of(who, way, pose, step, seat, eyes, mouth, looks); o = laid(b, hd)
    if ov is not None: o = laid(o, ov)
    return o
