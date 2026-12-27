# What the chests of the shore hold, and what is made of what the sea brings (milestone 23; the owner, 27 December 2026, of the finds: "Some of it should give parts (i.e., not the suggested lamps straight away, but crafted with a torch fx it does) … some of it (i.e. anchor)
# could just be wood and iron etc. … Chests should be interesting and generally not just gold! E.g., like terraria!"): each as it lies in a slot of the bag, sixteen pixels each way, sculpted as the tavern's wares are (little_talk.py), and as large as a card shows it.
#
#   python3 -W ignore tools/mockups/treasure.py <sheet.png>

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_folk as L  # noqa: E402
import sculpt as S  # noqa: E402
from sculpt import CUT, ramp, seen  # noqa: E402

RUST = ramp("3a1f22 5a2d28 7e3f2d a35735 c47844 de9d62 f2c690"); IRON = ramp("2b2c40 42455c 60657c 868ca2 aeb5c6 d2d8e2 f2f5f9"); BLEACH = ramp("5e524c 7d6f64 9c8d7d b9aa96 d3c6ae e9dfc9 f7f0de"); ROPE = ramp("54402f 735a40 937653 b1946b cbb188 e0cca6 f3e6c8")
GREEN = ramp("0f4a4a 1a6c68 2a938a 48b8a8 7fdac6 bdf3e2 f4fff8"); AMBER = ramp("6a3412 944e18 bf7222 e09a36 f4c25c ffe298 fffbe0"); BLUE = ramp("17365e 224f84 2f70a6 4a98c6 7cc2e0 b6e4f4 f6ffff"); JELLY = ramp("4a2a86 6a3fae 8f5cd0 b684e6 d8b0f4 f0d8fc ffffff")
PEARLY = ramp("8580c4 a89fe0 ccbcf2 eed4f2 ffeaf0 fffaf4 ffffff"); MOONLY = ramp("27306e 3a4a9a 5470c8 7c9ee6 aecbf8 dcecff ffffff"); SHELL = ramp("7a4038 a35c48 c97f5e e3a47d f2c6a0 fbe2c4 fff6e6"); PINK = ramp("a04a5c c66876 e38b92 f2adae fbcdc8 ffe6e0 fff6f2")
CORAL = ramp("6a1f2a 96303a c24a3f e36d4c f59468 ffc094 ffe6c8"); NAVY = ramp("1c2038 272d4e 363f6a 4a5688 6674a6 8f9cc6 c4cee6"); GOLD = ramp("6b3a1c 96561f c17f27 e3ab38 f7d25c ffec9c fffbe0"); PAPER = ramp("8a6844 ab8557 c9a673 dfc493 efdcb4 f9edd0 fffaf0"); WINE = ramp("5c1a28 8a2632 b83c3e dc5f50 f08a70 ffc0a8 ffe6da"); SEAS = ramp("1f5b7e 2f7d9e 47a2b8 6cc4c8 9fe0d6 cdf3e4 f4fff8"); LEAF = L.MOSS
TONES = dict(rust=RUST, iron=IRON, bleach=BLEACH, rope=ROPE, green=GREEN, amber=AMBER, blue=BLUE, jelly=JELLY, pearl=PEARLY, moon=MOONLY, shell=SHELL, pink=PINK, coral=CORAL, navy=NAVY, gold=GOLD, paper=PAPER, wine=WINE, sea=SEAS, leaf=LEAF, wood=L.WOOD, brass=L.BRASS, white=L.WHITE, cream=L.CREAM, red=L.RED)


def glass(p, n, a):                                                                                       # dark where it turns away, the light that has gone through it low on the far side, and a spark where the sun is
    u, v = n[:, 0], (n[:, 1] - n[:, 2]) * 0.7071; return -1.1 + 2.6 * np.clip(1 - np.hypot(u - 0.42, v - 0.46) / 0.42, 0, 1) + np.where(np.hypot(u + 0.42, v + 0.50) < 0.26, 3.4, 0) - 0.6 * (np.hypot(u, v) > 0.86)


def sheen(p, n, a): u, v = n[:, 0], (n[:, 1] - n[:, 2]) * 0.7071; return 0.2 + np.where(np.hypot(u + 0.36, v + 0.44) < 0.30, 2.2, 0) - 0.9 * (np.hypot(u, v) > 0.88) + 0.5 * (np.hypot(u - 0.5, v - 0.5) < 0.30)


ROCK = ramp("2a2638 3c384e 565069 74708a 9490a8 b6b2c4 d6d4de"); COPPER = ramp("5a2416 8a3a1c c05c28 e88a40 ffb468 ffd8a0 fff2d8"); TIN = ramp("3c4c5c 566c7c 7a94a2 a2bcc6 c8dce0 e6f2f2 ffffff"); SILVER = ramp("5a5e86 7e84ae a8b0d2 cfd6ea ecf0fa ffffff ffffff")
BREAD = ramp("5a3420 86542e b57c44 d8a464 eec488 fae0b0 fff4da"); LEAD = ramp("30324a 3a3d56 474a62 686c86 9298ae c4c8d6 f4f6fa"); CLAW = ramp("5a1826 8a2a36 b83c3e dc6048 f28a62 ffb88c ffe4c4")
TONES.update(rock=ROCK, copper=COPPER, tin=TIN, silver=SILVER, bread=BREAD, lead=LEAD, claw=CLAW)


def pincer(s, big, tilt=-34, at=(-3.6, 0, 1.6), wide=6.4, high=8.2, gap=4.0, off=-1.0, low=4.4, lean=-1.6):
    """A crab's claw, a cap of brass on it: one swollen shell, a wedge cut out of it so that it is two fingers, the thinner with its hinge, and their teeth."""
    a = math.radians(tilt); R = np.array([[math.cos(a), 0, math.sin(a)], [0, 1, 0], [-math.sin(a), 0, math.cos(a)]]); f = S.Frame(at=tuple(v * big for v in at), axes=R.T, big=big); s.group(f, 0.8); g = lambda k=0.3: s.group(f, k)
    s.limb((0.4, 0, -0.8, 1.9), (0.4, 0, 0.6, 2.3), "gold", tone=0.4); g(0.2)
    def tex(p, n, al):
        x, z = p[:, 0], p[:, 2]; t = np.where(z > 2 * high - 3.0, -1.3, 0.0); t = np.where((np.abs(z - (low + 0.8) - 0.55 * (x + 2.2)) < 0.45) & (x < off + 0.2), -1.5, t)
        for fx, fz in ((2.6, 6.2), (3.6, 9.0), (1.0, 4.2)): t = np.where(np.hypot(x - fx, z - fz) < 0.75, 1.4, t)
        return t
    s.egg((0, 0, high), (wide, 4.0, high), "claw", tone=0.25, tex=tex); s.egg((wide * 0.42, 0.1, high * 0.86), (wide * 0.62, 3.6, high * 0.72), "claw", tone=0.25, k=1.0, tex=tex)
    for t in np.arange(-6, 6.1, 1.5): s.limb((off, t, low + t, 0.42), (off + lean, t, 2 * high + 2.0 + t, gap), "claw", op=CUT, k=0.1)
    g(0.05)
    for q, side in ((0.34, 1), (0.62, 1), (0.48, -1)): z = low + (2 * high + 2.0 - low) * q * 0.62; s.egg((off + lean * q * 0.62 + side * (0.42 + (gap - 0.42) * q * 0.62) * 0.95, 1.6, z + 1.6), (0.75, 0.7, 0.75), "white", tone=0.6, k=0.05)


def ore(s, g, metal):
    """A lump of dark rock with metal in it, in broken pieces with flat faces."""
    s.egg((-0.6, 0, 4.4), (6.2, 4.4, 4.4), "rock", tone=-1.2).egg((2.8, 0.6, 3.2), (4.2, 3.4, 3.2), "rock", tone=-1.5, k=0.8).egg((-1.4, -0.6, 8.2), (3.9, 2.8, 2.8), "rock", tone=-0.8, k=0.9); g(0.12)
    for x, y, z, r, roll, yaw in ((-3.0, 3.4, 5.0, 2.0, 24, 20), (1.6, 2.2, 8.0, 1.9, -30, -20), (3.6, 3.6, 3.0, 1.7, 40, 30), (-1.0, 4.6, 1.4, 1.2, -12, 0)): s.box((x, y, z), (r, r * 0.7, r * 0.8), metal, soft=0.35, tone=0.6, roll=roll, yaw=yaw, pitch=18)
    s.box((-2.6, 0.8, 10.0), (1.0, 0.8, 0.8), metal, soft=0.3, tone=0.6, roll=30, pitch=18)


def goods(name, big=1.0):
    """One of them: {(row, column): colour}."""
    s = S.Sculpt(); f = S.Frame(big=big); s.group(f, 0.6); g = lambda k=0.3: s.group(f, k); sin, cos, pi = math.sin, math.cos, math.pi
    if name.startswith("float"):                                                                          # a glass float, its cord about it
        c = name.split()[1]; s.egg((0, 0, 5.8), (6.3, 4.4, 4.7), c, tone=0.5, tex=glass); g(0.05); s.bent((-1.0, 0.6, 10.9, 0.5), (-3.4, 5.2, 6.6, 0.5), (-1.6, 3.6, 1.6, 0.5), "rope", tone=0.6); s.bent((1.0, 0.6, 10.9, 0.5), (4.2, 4.8, 6.6, 0.5), (2.4, 3.6, 1.6, 0.5), "rope", tone=0.1); s.bent((-6.0, 1.0, 5.8, 0.5), (0, 6.2, 3.2, 0.5), (6.0, 1.0, 5.8, 0.5), "rope", tone=0.3); g(0.2); s.egg((0, 0, 11.4), (1.6, 1.3, 1.0), "rope", tone=0.8); s.limb((0.4, 0, 11.8, 0.5), (2.2, 0, 13.8, 0.5), "rope", tone=0.6)
    elif name.startswith("lamp"):                                                                         # a float lamp, as it lies in the bag: the top of its crook, the float in it alight
        c = name.split()[1]; s.bent((-4.6, 0, 0.2, 1.2), (-5.4, 0, 5.6, 1.1), (-4.6, 0, 9.6, 1.0), "bleach", tone=0.3); s.bent((-4.6, 0, 9.4, 1.0), (-3.0, 0.2, 12.9, 0.95), (2.6, 0.4, 11.4, 0.7), "bleach", tone=0.7); g(0.2); s.limb((2.2, 0.5, 11.2, 0.5), (2.2, 0.6, 8.8, 0.5), "rope", tone=0.6); g(0.1)
        s.egg((2.2, 0.6, 4.9), (4.7, 3.3, 3.7), c, tone=0.7, tex=lambda p, n, a: 2.2 * np.clip(1 - np.hypot(p[:, 0] - 2.2, (p[:, 2] - 4.6) - 0.6 * (p[:, 1] - 0.6)) / 3.2, 0, 1) - 0.9 * (np.hypot(n[:, 0], (n[:, 1] - n[:, 2]) * 0.7071) > 0.86)); g(0.05)
        s.bent((1.8, 1.0, 8.9, 0.45), (0.4, 4.2, 5.6, 0.45), (1.2, 3.0, 1.4, 0.45), "rope", tone=0.2); s.bent((2.7, 1.0, 8.9, 0.45), (4.4, 4.0, 5.6, 0.45), (3.4, 3.0, 1.4, 0.45), "rope", tone=-0.3)
    elif name.startswith("claw "): s = S.Sculpt(); pincer(s, 0.86 * big, **PINCERS[name.split()[1]])
    elif name.endswith(" ore"): ore(s, g, name.split()[0])
    elif name == "biscuit":                                                                               # hard as a board
        s.disc((0, 0, 5.8), 6.4, 1.5, "bread", tone=0.1, pitch=58, tex=lambda p, n, a: np.where(np.hypot(p[:, 0], p[:, 1] * 0.6 + (p[:, 2] - 5.8)) > 5.0, -0.8, 0)); g(0.05)
        for x, y in ((-2.4, 1.7), (2.4, 1.7), (-2.4, -1.9), (2.4, -1.9), (0, 0)): s.egg((x, 1.7 - 0.5 * y, 7.0 + 0.86 * y), (0.95, 0.7, 0.8), "bread", tone=-2.4)
    elif name == "bullets":                                                                               # round, of lead
        for x, y, z in ((-3.4, 1.4, 2.7), (2.8, 2.2, 2.6), (-0.2, -1.2, 6.6)): s.egg((x, y, z), (3.0, 2.3, 2.5), "lead", tone=-0.9, tex=lambda p, n, a: np.where(np.hypot(n[:, 0] + 0.45, (n[:, 1] - n[:, 2]) * 0.7071 + 0.42) < 0.36, 3.4, 0)); g(0.2)
    elif name == "moon pearl":                                                                            # and one with the moon in it
        s.egg((0, 0, 6.2), (5.8, 5.2, 5.5), "moon", tone=0.1, tex=lambda p, n, a: sheen(p, n, a) - 0.5 + 2.6 * ((np.hypot(p[:, 0] + 0.2, p[:, 2] - 6.6 - 0.62 * p[:, 1]) < 3.7) & (np.hypot(p[:, 0] - 1.5, p[:, 2] - 7.6 - 0.62 * p[:, 1]) > 3.1)))
    elif name == "horn":                                                                                  # the great shell, a mouthpiece of brass set on its point, a cord to carry it by
        s.egg((-2.6, 0, 5.6), (4.6, 3.8, 4.4), "shell", tone=0.4, tex=lambda p, n, a: np.where(np.mod(p[:, 0] * 0.9 + p[:, 2] * 0.35 + 40, 2.6) < 0.9, -0.8, 0.3)); s.limb((0.6, -0.2, 7.0, 3.3), (3.4, -0.4, 9.0, 1.9), "shell", tone=0.4, tex=lambda p, n, a: np.where(np.mod(a * 2.4, 1.0) < 0.36, -0.8, 0.3)); g(0.2)
        s.egg((-4.4, 2.6, 4.2), (2.7, 1.6, 2.6), "pink", tone=0.9, tex=lambda p, n, a: -1.6 * (np.hypot(p[:, 0] + 4.4, p[:, 2] - 4.0) < 1.5)); g(0.2); s.limb((3.6, -0.4, 9.2, 1.5), (6.4, -0.6, 11.4, 1.0), "gold", tone=0.6); g(0.2); s.bent((4.6, 0.6, 9.0, 0.5), (4.0, 1.4, 2.0, 0.55), (-1.0, 2.6, 1.0, 0.5), "wine", tone=0.7)
    elif name == "whistle":                                                                               # a little gull of fired clay, to be blown at its tail
        s.egg((0.4, 0, 5.4), (4.9, 3.5, 3.5), "white", tone=0.6); s.egg((-3.8, 0.2, 9.4), (2.5, 2.3, 2.3), "white", tone=0.8, k=1.4); s.limb((3.8, 0, 6.2, 1.9), (7.0, 0, 7.6, 1.2), "white", tone=0.5, k=1.2); g(0.2); s.egg((1.4, 2.2, 6.4), (3.7, 1.6, 2.1), "navy", tone=1.8, roll=-8); g(0.15); s.limb((-5.8, 0.8, 9.2, 0.9), (-7.5, 1.0, 8.3, 0.5), "amber", tone=0.8); s.egg((-4.5, 2.3, 9.9), (0.6, 0.5, 0.7), "navy", tone=-1.4); s.egg((0.2, 3.3, 4.2), (0.75, 0.5, 0.7), "navy", tone=-1.2); g(0.1); s.ring((1.0, -1.2, 11.6), 2.0, 0.45, "wine", pitch=90, tone=0.8)
    elif name == "letter":                                                                                # what was in the bottle: a curled sheet, a cross on it
        s.box((0, 0, 6.8), (4.4, 0.5, 5.4), "paper", soft=0.3, tone=1.0, pitch=-12, roll=8, tex=lambda p, n, a: np.where((np.mod(p[:, 2] + 0.14 * p[:, 0], 2.2) < 0.7) & (p[:, 2] > 7.6) & (np.abs(p[:, 0]) < 3.2), -1.8, 0)); g(0.1); s.limb((-1.7, 1.6, 6.2, 0.6), (1.7, 1.0, 3.0, 0.6), "wine", tone=0.4).limb((1.7, 1.6, 6.4, 0.6), (-1.7, 1.0, 2.8, 0.6), "wine", tone=0.4); g(0.2); s.limb((-4.2, 1.4, 0.9, 1.0), (4.4, 1.4, 1.9, 1.0), "paper", tone=0.1)
    elif name == "compass":                                                                               # a brass case, the dial white, the needle red and blue
        s.disc((0, 0, 6.6), 6.3, 1.4, "gold", tone=0.1, pitch=72); g(0.1); s.disc((0, 1.6, 6.9), 4.7, 0.5, "white", tone=0.9, pitch=72, tex=lambda p, n, a: -1.3 * ((np.hypot(p[:, 0], p[:, 2] - 6.9) > 3.6) & (np.minimum(np.abs(p[:, 0]), np.abs(p[:, 2] - 6.9)) < 0.5))); g(0.05); s.limb((0, 2.8, 7.0, 0.95), (2.7, 2.4, 10.0, 0.3), "wine", tone=0.3); s.limb((0, 2.8, 7.0, 0.95), (-2.7, 3.2, 4.0, 0.3), "blue", tone=-0.2); g(0.1); s.egg((0, 3.4, 7.1), (0.8, 0.6, 0.8), "gold", tone=1.0); g(0.2); s.egg((0, 0, 13.0), (1.3, 1.0, 1.0), "gold", tone=0.8)
    elif name == "jelly":                                                                                 # a jelly in a jar: it shines, and seems to know one
        s.turned((0, 0, 0), [(0.2, 4.4), (1.2, 5.2), (8.6, 5.2), (10.4, 3.8), (11.2, 3.6)], "sea", tone=-0.6, tex=lambda p, n, a: np.where(n[:, 0] < -0.72, 2.6, np.where(np.abs(n[:, 0]) < 0.62, -1.5, 0.4))); g(0.05); s.egg((0.2, 3.9, 7.4), (3.0, 1.6, 2.4), "jelly", tone=1.4, tex=lambda p, n, a: -1.2 * (p[:, 2] < 6.0)); [s.bent((-1.8 + 1.3 * k, 4.6, 5.6, 0.62), (-2.2 + 1.4 * k + 0.7 * (-1) ** k, 5.0, 3.6, 0.55), (-1.8 + 1.3 * k, 4.9, 1.7, 0.45), "jelly", tone=0.9 + 0.5 * (k % 2)) for k in range(4)]; g(0.2); s.turned((0, 0, 10.8), [(0.0, 3.3), (2.4, 3.6), (2.9, 2.8)], "wood", tone=0.8)
    elif name == "string":                                                                                # pearls on a string, the largest in front
        for k in range(11): a = 2 * pi * k / 11 + pi / 2; r = 1.15 + 0.45 * max(0, -sin(a)); g(0.01); s.egg((5.4 * cos(a), 0.5 * -sin(a), 6.9 + 5.0 * sin(a)), (r, r * 0.9, r * 0.95), "pearl", tone=0.5, tex=sheen)
        g(0.1); s.egg((0, -0.2, 12.4), (1.2, 0.9, 0.9), "gold", tone=0.6)
    elif name == "pendant":                                                                               # the moon's own, in a crescent of silver
        s.bent((-5.0, -0.4, 14.0, 0.5), (-4.6, 0, 9.6, 0.5), (-0.8, 0.4, 8.6, 0.5), "iron", tone=1.6); s.bent((5.0, -0.4, 14.0, 0.5), (4.6, 0, 9.6, 0.5), (0.8, 0.4, 8.6, 0.5), "iron", tone=1.2); g(0.2); s.ring((0, 0.6, 4.6), 3.7, 0.95, "iron", pitch=80, tone=1.4); g(0.1); s.egg((0, 0.9, 4.6), (2.9, 2.4, 2.8), "moon", tone=0.7, tex=sheen); g(0.1); s.egg((0, 0.6, 8.8), (0.9, 0.8, 0.9), "gold", tone=0.8)
    elif name == "driftwood":                                                                             # a pale billet, as the other woods are drawn, a bit of weed on it
        s.limb((-3.4, 0.6, 3.6, 3.3), (4.4, -0.6, 4.4, 2.9), "bleach", tone=0.1, tex=lambda p, n, a: np.where(np.mod((p[:, 1] * 0.7 - p[:, 2]) * 0.8 + 0.4 * np.sin(p[:, 0] * 0.5) + 40, 2.2) < 0.7, -1.0, 0.2)); g(0.1); s.disc((-6.4, 1.0, 3.4), 2.7, 0.5, "bleach", tone=1.2, pitch=90, yaw=-78, tex=lambda p, n, a: -1.2 * (np.abs(np.hypot(p[:, 1] - 1.0, p[:, 2] - 3.4) - 1.4) < 0.45)); g(0.3); s.bent((1.0, 1.6, 7.2, 0.8), (2.4, 1.4, 10.6, 0.9), (0.6, 1.0, 12.6, 0.4), "leaf", tone=0.4); s.bent((1.6, 1.6, 7.0, 0.8), (4.6, 1.4, 8.8, 0.9), (5.6, 1.0, 11.2, 0.4), "leaf", tone=0.9)
    n = int(round(16 * big)); foot = int(round(14.6 * big)); im, _ = seen(s, TONES, canvas=(n, n, foot, n // 2)); im = {(r + foot, c + n // 2): t for (r, c), t in im.items()}
    if name == "biscuit": im = {(r, c): t for (r, c), t in im.items() if sum((r + a, c + b) in im for a, b in ((0, 1), (0, -1), (1, 0), (-1, 0))) > 1 and sum((r + a, c + b) in im for a in (-1, 0, 1) for b in (-1, 0, 1)) > 4}      # (no pixel that stands alone past a round thing's edge)
    return im


def lamp(c, lit=True):
    """A lamp of a glass float (made of one, a torch and some wood): a crook of driftwood stuck in a foot of stones, the float hung from it in its cord, the light in it. (its picture from its foot, which of its pixels shine)."""
    s = S.Sculpt(); f = S.Frame(big=1.0); s.group(f, 1.0); glow = {}
    for x, y, r in ((-5.6, 1.2, 2.5), (-1.6, 2.2, 2.3), (-3.8, -1.8, 2.4)): s.egg((x, y, 1.2), (r, r * 0.9, r * 0.72), "stone", tone=0.4)
    s.group(f, 1.2); s.bent((-3.6, 0, 1.0, 1.55), (-5.2, 0, 13.0, 1.35), (-4.4, 0, 23.0, 1.25), "bleach", tone=0.2, tex=lambda p, n, a: np.where(np.mod(a * 5.0, 1.0) < 0.22, -0.9, 0.1)); s.bent((-4.4, 0, 22.6, 1.25), (-3.4, 0.2, 29.4, 1.15), (3.6, 0.4, 26.4, 0.8), "bleach", tone=0.6); s.limb((-4.9, 0.2, 15.0, 0.9), (-7.4, 0.4, 18.2, 0.45), "bleach", tone=0.4)
    s.group(f, 0.2); s.limb((3.4, 0.5, 26.0, 0.5), (3.4, 0.6, 21.6, 0.5), "rope", tone=0.6); s.egg((3.4, 0.6, 21.2), (1.5, 1.2, 1.0), "rope", tone=0.6); s.group(f, 0.1)
    s.egg((3.4, 0.6, 15.4), (5.2, 3.7, 4.0), c, tone=1.5 if lit else 0.3, tex=(lambda p, n, a: 1.8 * np.clip(1 - np.hypot(p[:, 0] - 3.4, (p[:, 2] - 15.0) - 0.6 * (p[:, 1] - 0.6)) / 3.4, 0, 1) - 0.9 * (np.hypot(n[:, 0], (n[:, 1] - n[:, 2]) * 0.7071) > 0.86)) if lit else glass)
    s.group(f, 0.05); s.bent((2.6, 1.0, 20.2, 0.45), (0.2, 4.8, 16.2, 0.45), (1.8, 3.4, 11.4, 0.45), "rope", tone=0.2); s.bent((4.2, 1.0, 20.2, 0.45), (7.0, 4.6, 16.2, 0.45), (5.2, 3.4, 11.4, 0.45), "rope", tone=-0.3); s.bent((-1.6, 1.2, 15.0, 0.45), (3.4, 5.6, 12.6, 0.45), (8.4, 1.2, 15.0, 0.45), "rope", tone=0.0)
    im, _ = seen(s, dict(TONES, stone=ramp("3c384e 565069 74708a 9490a8 b6b2c4 d6d4de f2f0f4"))); shine = {tuple(int(v) for v in t) for t in TONES[c]}; return im, {k for k, t in im.items() if tuple(int(v) for v in t) in shine}


def jelly(beat):
    """The jelly out of its jar, as it floats along beside whoever carries it: its bell draws together and opens (`beat` from 0 to 1, once round), its arms trail behind that."""
    s = S.Sculpt(); f = S.Frame(big=1.0); p = 0.5 - 0.5 * math.cos(2 * math.pi * beat); w = 1.12 - 0.26 * p; h = 0.92 + 0.22 * p; s.group(f, 0.8)
    s.egg((0, 0, 11.6), (5.9 * w, 4.4 * w, 3.9 * h), "jelly", tone=-0.7, tex=lambda q, n, a: 1.9 * np.clip(1 - np.hypot(q[:, 0], q[:, 2] - 11.0 - 0.5 * q[:, 1]) / 3.0, 0, 1) - 0.8 * (np.abs(np.mod(np.arctan2(q[:, 0], q[:, 1]) * 2.6 + 40, 1.0) - 0.5) < 0.16) * (n[:, 2] < 0.7)).egg((0, 0, 9.2 - 0.6 * p), (4.4 * w, 3.8 * w, 2.6), "jelly", op=CUT, k=0.3)
    s.group(f, 0.3); s.ring((0, 0, 10.2 - 0.4 * p), 5.0 * w, 0.75, "pinks", tone=0.4, narrow=0.86)
    for k in range(5):
        a = -1.15 + 0.575 * k; sway = 1.3 * math.sin(2 * math.pi * (beat - 0.22) + k * 1.1); x = 3.6 * w * math.sin(a); l = 5.8 + 1.6 * (k % 2) + 1.4 * p; s.group(f, 0.2); s.bent((x, 1.6, 9.8, 0.8), (x * 1.15 + sway * 0.7, 2.0, 9.4 - l * 0.55, 0.62), (x * 0.8 + sway, 1.8, 9.4 - l, 0.4), "pinks" if k % 2 else "jelly", tone=0.5)
    im, _ = seen(s, dict(TONES, pinks=ramp("8a3f9e b45fc0 dc8cda f4b8ec fcdcf6 fff2fc ffffff"))); return im


# Two that are swung or thrown, drawn as the owner's own tools are (ToolArt.g.cs): the head to the upper left, the grip to the lower right.
CUTLASS = [
    "................",
    ".ww.............",
    ".lww............",
    ".mlww...........",
    ".mllw...........",
    "..mlww..........",
    "..mllww.........",
    "...mllww..gg....",
    "...dmllwwgGGg...",
    "....dmlllGgrG...",
    ".....dmmgGkrGg..",
    "......ddGg.rkG..",
    "........gG..rkg.",
    ".........gGGGgG.",
    "...........gggg.",
    "................"]
HARPOON = [
    "www.............",
    "wllw............",
    "wlmlwm..........",
    ".wllmdm.........",
    "..wmmddl........",
    "..mddLso........",
    "...mlsLso.......",
    "......oLro......",
    ".......oLro.....",
    "........oLro....",
    ".........oLro...",
    "..........oLrs..",
    "...........osss.",
    "............s..s",
    "............s..s",
    ".............ss."]
# And two that are better drawn than sculpted.
CHART = [
    ".yPPPPPPPPPPPPy.",
    ".qPPPPPPPPPPPPq.",
    "..qqqqqqqqqqqq..",
    "..cppsSSSSsppc..",
    "..cpsSSSSSSspc..",
    "..csSSSsslSSsc..",
    "..cSSSslllsSSc..",
    "..cSSSslLlsSSc..",
    "..csSSSsslSSsc..",
    "..cpsSSSrSrSsc..",
    "..cppsSSsrsspc..",
    "..cppppprprppc..",
    "..cppppppppppc..",
    ".yPPPPPPPPPPPPy.",
    ".qPPPPPPPPPPPPq.",
    "..qqqqqqqqqqqq.."]
CHAIN = [
    "................",
    "..rrrr..........",
    ".rLhhhr.........",
    ".rhrrhhr........",
    ".rh..rhr........",
    ".rhr.rmLr.......",
    "..rhhmLhmr......",
    "...rrmhhrm......",
    ".....rmhrrrr....",
    "......rmLhhhr...",
    ".......rmrrmhr..",
    ".......rh..rhr..",
    ".......rmr.rhr..",
    "........rmhhmr..",
    ".........rrrr...",
    "................"]
HAT = [
    "............ww..",
    "...........wWWw.",
    "....nnnnn..wWWw.",
    "..nnNLLNNnnwWWw.",
    ".nNLLNNNNNNnWw..",
    ".nNLNNNNNNNNwn..",
    ".nNNNNNNNNNNNn..",
    "GnNNNNNNNNNNNnG.",
    "gGnNNNNNNNNNnGg.",
    "ngGGnNNNNNnGGgn.",
    "nNggGGnnnGGggdn.",
    ".nNNggGGGggNNd..",
    "..nNNNgGgNNdd...",
    "...nnNNgNddn....",
    ".....nnnnn......",
    "................"]
PEARL = [
    "................",
    "............G...",
    "............G...",
    ".....wwww.GGWGG.",
    "...wwWWWwwp.G...",
    "..wWWWWWwppaG...",
    "..wWWWWwwppaa...",
    ".wwWWWwwwpppaa..",
    ".wwwWwwwpppama..",
    ".wwwwwwpppammb..",
    ".pwwwwppppammb..",
    ".appppppaammtb..",
    "..aapppaammtb...",
    "..baaaaammtbb...",
    "....bbbbtbb.....",
    "................"]
CLAW = [
    ".....rrrr.......",
    "...rrhhhhr......",
    "..rhLhhhoor.....",
    ".rhLhhoorr..rr..",
    ".rhhhor....rhor.",
    "rhhhor.....rhor.",
    "rhhhor....rhhor.",
    "rhhhhor..rhhor..",
    "rhhhhhorrhhoor..",
    ".rhhhhhhhhooD...",
    ".rhhhhhhhooD....",
    "..rohhhooDD.....",
    "...rDooDD.......",
    "...gGGGGg.......",
    "...gGgggd.......",
    "................"]
# The pirate's gun, pixel by pixel, as it was first sculpted: after several others the owner went back to it (27 December 2026: "go back to this one!").
GUN = [
    "................",
    ".aab............",
    "aaab............",
    "aaacb...........",
    "baccbcd.........",
    ".eeebfffd.......",
    "....gdfffd......",
    "......dffffhhf..",
    "......ijfffhhk..",
    ".......ljjhhlll.",
    "........ijjiijji",
    "........cbiiijji",
    "........e..iiiji",
    "........eb.g.iji",
    ".........ee.bjjl",
    "............bcim"]
GUN_TONES = dict(a="#ffec9c", b="#e3ab38", c="#f7d25c", d="#868ca2", e="#c17f27", f="#aeb5c6", g="#96561f", h="#d2d8e2", i="#a87040", j="#ca9252", k="#3a2028", l="#825034", m="#5c332c")
TOOLS = dict(Y="#ffe79a", w="#eef3f8", l="#b4bfd0", m="#77839c", d="#4b526c", g="#a8671f", G="#e9b23e", r="#6b3a2c", k="#9c5a34", L="#d0a060", o="#7e4a2e", s="#e4cfa4")


DRAWN = dict(N="#3d4878", n="#20263f", w="#fff2ee", W="#ffffff", p="#fbdaea", a="#dcc6f4", m="#bfe8ee", t="#9ad8d6", b="#9a90d4", G="#ffd96a", r="#8f2f38", h="#f0805a", L="#ffc49a", o="#cf5444", D="#6f2030", g="#a8671f", d="#7a4416")


def tool(name): rows = {"cutlass": CUTLASS, "harpoon": HARPOON, "gun": GUN}[name]; TOOLS = GUN_TONES if name == "gun" else globals()["TOOLS"]; return {(r, c): tuple(int(TOOLS[ch][k:k + 2], 16) for k in (1, 3, 5)) for r, row in enumerate(rows) for c, ch in enumerate(row) if ch != "."}


def drawn(name):
    tones = dict(DRAWN, **{"pearl": dict(G="#ffe27a"), "iron": dict(r="#4a2426", h="#c47844", L="#eec08a", m="#8c4a30"), "hat": dict(L="#6b7cb4", d="#2c345a", w="#d8d2dc", G="#ffd35c", g="#c17f27"), "chart": dict(P="#fff1cc", p="#f0dcae", y="#dfc493", q="#b8925c", c="#d2b27c", S="#4fb0c0", s="#b6e8dc", l="#8cc05c", L="#5c9440", r="#c8302c")}.get(name, dict(G="#e9b23e"))); return {(r, c): tuple(int(tones[ch][k:k + 2], 16) for k in (1, 3, 5)) for r, row in enumerate({"pearl": PEARL, "claws": CLAW, "iron": CHAIN, "hat": HAT, "chart": CHART}[name]) for c, ch in enumerate(row) if ch != "."}


GOODS = ["float green", "float amber", "float blue", "iron", "driftwood", "pearl", "moon pearl", "letter", "horn", "whistle", "chart", "compass", "jelly", "claws", "hat", "string", "pendant"]


# How the claw may be held: the owner's to choose.
PINCERS = dict(a=dict(), b=dict(tilt=24, at=(2.8, 0, 1.2), gap=3.8, off=-1.4, lean=-1.0, high=8.0, wide=6.2), c=dict(tilt=-18, at=(-2.0, 0, 0.8), gap=4.4, low=4.0, off=-1.2, lean=-0.8, high=8.0, wide=6.6))


def icon(name): return tool(name) if name in ("cutlass", "harpoon", "gun") else drawn(name) if name in ("pearl", "claws", "iron", "hat", "chart") else goods(name)


# What each is called and what it does, for the owner to judge. "one": one of these lies in every chest, never the same twice until all have been had.
SHOWN = [
    ("One of these in every chest", [
        ("hat", "Captain's hat", ["What you beat drops coins.", "You see it on you."]), ("cutlass", "Cutlass", ["Quick: three cuts where", "a sword gives two."]), ("harpoon", "Harpoon", ["Throw it. What it hits", "comes back to you."]), ("compass", "Captain's compass", ["Points to the nearest thing", "nobody has found yet."]),
        ("jelly", "Jelly in a jar", ["It floats along with you", "and lights the way."]), ("whistle", "Gull whistle", ["Three gulls dive at", "whatever you point at."]), ("claws", "Crab claw", ["You swing everything", "a fifth faster."]), ("chart", "Sea chart", ["Draws the coast near you", "on your map."])]),
    ("From the shells and the clams", [
        ("horn", "Shell horn", ["Blow it: what hunts you", "stands still for a while."]), ("string", "String of pearls", ["Four pearls. Traders give", "you a better price."]), ("pendant", "Moon pendant", ["The violet clam's pearl.", "In water you heal."]), ("lamp", "Float lamps", ["A glass float, a torch", "and driftwood."])]),
]


def board(path):
    from PIL import Image, ImageDraw, ImageFont
    import explorer as E
    B, R = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"; f1, f2, f3 = ImageFont.truetype(B, 27), ImageFont.truetype(R, 22), ImageFont.truetype(B, 32)
    cw, ch, pad = 500, 176, 16; H = pad + sum(64 + ((len(c) + 1) // 2) * (ch + pad) for _, c in SHOWN); im = Image.new("RGB", (2 * cw + 3 * pad, H), (22, 19, 28)); d = ImageDraw.Draw(im); y = pad
    def put(pic, x, y, k, w, h, foot=None):                                                                       # in the middle of a well
        if not pic: return
        r0, r1, c0, c1 = min(r for r, _ in pic), max(r for r, _ in pic), min(c for _, c in pic), max(c for _, c in pic); a = np.zeros((r1 - r0 + 1, c1 - c0 + 1, 4), np.uint8)
        for (r, c), t in pic.items(): a[r - r0, c - c0] = (*[int(np.clip(v, 0, 255)) for v in t], 255)
        q = Image.fromarray(a).resize((a.shape[1] * k, a.shape[0] * k), 0); im.paste(q, (int(x + (w - q.width) / 2), int(y + (h - q.height) / 2)), q)
    for title, cards in SHOWN:
        d.text((pad + 4, y + 10), title, font=f3, fill=(255, 236, 190)); y += 64
        for k, (what, name, lines) in enumerate(cards):
            x, v = pad + (k % 2) * (cw + pad), y + (k // 2) * (ch + pad); d.rectangle([x, v, x + cw - 1, v + ch - 1], fill=(38, 33, 46)); d.rectangle([x, v, x + ch - 1, v + ch - 1], fill=(48, 42, 62))
            if what == "hat": o, dress = E.explorer("front", E.Pose(), "tricorn"); put(o.draw(dress), x, v, 5, ch, ch)
            elif what == "jelly": put(icon("jelly"), x - 34, v + 26, 6, ch, ch); put(jelly(0.1), x + 40, v - 22, 5, ch, ch)
            elif what == "lamp":
                for n, c in enumerate(("green", "amber", "blue")): put(lamp(c)[0], x - 56 + 56 * n, v, 4, ch, ch)
            else: put(icon(what), x, v, 9, ch, ch)
            d.text((x + ch + 14, v + 30), name, font=f1, fill=(255, 236, 190))
            for n, l in enumerate(lines): d.text((x + ch + 14, v + 76 + 30 * n), l, font=f2, fill=(222, 214, 226))
        y += ((len(cards) + 1) // 2) * (ch + pad)
    im.save(path)


# And the second lot (27 December 2026: "Maybe 1-2 more items! And they also should contain maybe a few ores, some good, etc.! And also some currency", "Crab claw looks a bit like shrimp", "pirates gun is perfect! And small bullets perhaps - these can be crafted from som ores in the future too").
MORE = [
    ("The crab claw again: which one?", 3, [("claw a", "A", []), ("claw b", "B", []), ("claw c", "C", [])]),
    ("New in the chests", 2, [
        ("gun", "Pirate's gun", ["A fan of small balls.", "Slow, and it knocks", "everything back."]), ("bullets", "Bullets", ["One for each shot.", "Made from old iron,", "later from ore."]),
        ("copper ore", "Copper ore", ["A few in a chest."]), ("tin ore", "Tin ore", ["A few in a chest."]), ("silver ore", "Silver ore", ["Only in the captain's", "own chest."]), ("biscuit", "Ship's biscuit", ["Hard as a board.", "Two hearts back."])]),
]


def more(path):
    from PIL import Image, ImageDraw, ImageFont
    B, R = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"; f1, f2, f3 = ImageFont.truetype(B, 30), ImageFont.truetype(R, 24), ImageFont.truetype(B, 34)
    W, ch, pad = 1040, 176, 16; H = pad + sum(66 + ((len(c) + n - 1) // n) * (ch + pad) for _, n, c in MORE); im = Image.new("RGB", (W, H), (22, 19, 28)); d = ImageDraw.Draw(im); y = pad
    for title, n, cards in MORE:
        cw = (W - (n + 1) * pad) // n; d.text((pad + 4, y + 10), title, font=f3, fill=(255, 236, 190)); y += 66
        for k, (what, name, lines) in enumerate(cards):
            x, v = pad + (k % n) * (cw + pad), y + (k // n) * (ch + pad); d.rectangle([x, v, x + cw - 1, v + ch - 1], fill=(38, 33, 46)); d.rectangle([x, v, x + ch - 1, v + ch - 1], fill=(48, 42, 62)); a = np.zeros((16, 16, 4), np.uint8)
            for (r, c), t in icon(what).items():
                if 0 <= r < 16 and 0 <= c < 16: a[r, c] = (*[int(np.clip(q, 0, 255)) for q in t], 255)
            q = Image.fromarray(a).resize((160, 160), 0); im.paste(q, (x + 8, v + 8), q); d.text((x + ch + 16, v + (30 if lines else 66)), name, font=f1, fill=(255, 236, 190))
            for m, l in enumerate(lines): d.text((x + ch + 16, v + 74 + 30 * m), l, font=f2, fill=(222, 214, 226))
        y += ((len(cards) + n - 1) // n) * (ch + pad)
    im.save(path)


if __name__ == "__main__": (more if len(sys.argv) > 2 else board)(sys.argv[1])
