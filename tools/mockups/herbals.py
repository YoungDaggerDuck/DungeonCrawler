# What belongs to Agnete's green book beside its flowers (greenbook.py draws those; decision 0158): the crab that carries a garden, the crown of the queen of the slimes, each flower in a pot for a home, the vase with all eight on her table, what she brews, the
# book itself and the wreath. The crab, the pots and the small things are sculpted as the fishing gear is (sculpt.py, fishes.py), and seen as everything is, from high up with the light from the upper left.
#
#   python3 -W ignore tools/mockups/herbals.py sheet.png     all of it at five times its size

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import greenbook as B  # noqa: E402
import sculpt as S  # noqa: E402
from fishes import R as FR, seen  # noqa: E402
from sculpt import CUT, KEEP, ramp  # noqa: E402

R = dict(FR, coral=ramp("5a1f2c 8c3434 bc5038 e0764a f6a068 fdca92 fff0cc"), claw=ramp("6a2430 a03c38 d05e42 f08a56 fcb478 ffd8a4 fff6de"), clay=ramp("4e2a2c 74403a 9c5a46 c07a58 dc9e76 f0c4a0 fbe6cc"), soil=ramp("241820 36242a 4a3232 5e4240 765650 927066 b09080"), dark=FR["dark"],
         white=ramp("7a7e98 a2a8bc c6ccd8 e2e6ec f4f6f8 fcfdfe ffffff"), black=ramp("16121e 1e1828 2a2236 3a3048 564a66 80748e b4aac0"), paste=ramp("4a6a34 64883e 82a84c a2c45e c2dc7e dcee a6 f2fad4".replace("dcee a6", "dceea6")), tin=ramp("4a4a62 666a84 868ca4 a8b0c2 c8d0da e4e9ee fbfcfd"),
         amber=ramp("7a3414 a8501a d67a20 f2a634 fcca5a fee692 fffbd8"), night=ramp("1a1c48 262c6a 38428e 5060b2 7486d0 a2b2ea dce4fc"), cork=ramp("5a3a28 7c5438 a0744c c09666 d8b684 ead2aa f8ecd4"), cover=ramp("17403a 1f5a46 2c7850 44985a 6cb86c 9cd68a d4f0b8"), page=ramp("8c7a64 b0a084 d0c2a2 e6dcc0 f4eeda fcf9ee ffffff"),
         gold=FR["gold"], red=FR["red"], old=ramp("7a5e3c 9c7c50 c0a070 dcc294 eedcb4 f8eccc fff8e4"), petal=ramp("b0566e dc8096 f4aeb4 fdd2d0 ffeae2 fff8f2 ffffff"), brass=FR["brass"], verdigris=FR["verdigris"], paper=ramp("8c7a64 b0a084 d0c2a2 e6dcc0 f4eeda fcf9ee ffffff"), glass=FR["glass"], pot=ramp("3e4a78 5468a0 7490c4 9cb8de c4d8ee e4f0f8 ffffff"))
KINDS = ["shybell", "nightlamp", "emberwort", "skypad", "queens-petal", "crab-thrift", "echo-lily", "rockheart"]


def picture(s, wide, high, foot):
    im, _ = seen(s, R, canvas=(wide, high, foot, wide // 2)); return {(r + foot, c + wide // 2): t for (r, c), t in im.items() if 0 <= r + foot < high and 0 <= c + wide // 2 < wide}


def laid(out, sheet, at, x, foot):
    """A plant's sheet over a picture: its root at a column and a row of it."""
    H, W = sheet.on.shape; ox, oy = sheet.ox, sheet.oy
    for r in range(H):
        for c in range(W):
            if sheet.on[r, c]: out[(r - oy + foot - at, c - ox + x)] = tuple(int(np.clip(v, 0, 255)) for v in sheet.rgb[r, c])
    return out


# ---------------------------------------------------------------------------------------------------------- the crab
def crab(step=0, up=0.0, garden=True, sway=0.0):
    """It walks sideways on six legs and looks to the left and to the right; on its back sea thrift grows. `up`: how far it holds its claws up."""
    W, H, foot = 44, 46, 40; s = S.Sculpt(); f = S.Frame(big=0.92); g = lambda k=0.4: s.group(f, k); w = lambda k: math.sin(step * math.pi / 2 + k * math.pi * 0.66)
    for x in (-1, 1):
        for k, (y, out_, far) in enumerate(((4.2, 13.2, 0.9), (0.6, 14.6, 0.2), (-3.0, 13.4, -0.8))):
            lift = 1.8 * max(0, w(k + (1.5 if x > 0 else 0))); reach = out_ + 0.9 * w(k + 1) * x; g(0.2); s.bent((x * 6.4, y * 0.8, 4.0, 1.1), (x * (reach - 3.4), y + far * 2, 8.4 + lift, 1.0), (x * reach, y + far * 4.5, 0.2 + lift, 0.5), "coral", tone=-0.9)
    bumps = lambda p, n, a: np.where((np.abs(p[:, 0]) > 2.6) & (np.abs(np.abs(p[:, 0]) - 4.6) < 0.9) & (np.abs(p[:, 1] - 2.0) < 1.1), 1.2, 0.0)
    g(0.6); s.egg((0, -0.4, 5.0), (8.2, 6.0, 4.4), "coral", tone=0.45, tex=bumps); g(0.2); s.egg((0, 3.0, 2.9), (6.2, 4.0, 2.0), "claw", tone=1.4)
    for x in (-1, 1):
        big = 1.18 if x < 0 else 0.94; hx, hy, hz = x * (12.6 - 1.4 * up), 7.4 - 2.4 * up, 3.0 + 9.6 * up; g(0.3); s.bent((x * 6.6, 4.0, 4.4, 1.3), (x * 10.8, 5.4, 4.6 + 1.6 * up, 1.25), (hx, hy, hz, 1.2), "coral", tone=-0.2)
        g(0.3); s.egg((hx, hy + 0.8, hz + 1.7 * big), (2.9 * big, 2.3 * big, 2.5 * big), "claw", tone=0.7); s.egg((hx - x * 1.5 * big, hy + 1.0, hz + 4.4 * big), (1.15 * big, 1.1, 2.1 * big), "claw", tone=1.1, roll=x * 20); s.egg((hx + x * 1.6 * big, hy + 1.0, hz + 4.2 * big), (1.0 * big, 1.0, 1.9 * big), "claw", tone=0.5, roll=x * -24)
        s.egg((hx + x * 0.1, hy + 2.6, hz + 5.6 * big), (0.75, 2.4, 1.7 * big), "claw", op=CUT, k=0.2)
        g(0.2); s.limb((x * 2.7, 4.6, 7.0, 0.85), (x * 3.0, 5.4, 9.6, 0.8), "coral", tone=0.9); g(0.1); s.egg((x * 3.0, 5.8, 11.0), (1.9, 1.6, 1.95), "white", tone=1.2)
    out = picture(s, W, H, foot); at = lambda x, y, z: (int(round(foot - 0.5 + (y * 0.62 - z * 0.80) * 0.92)), int(round(W / 2 - 0.5 + x * 0.92)))
    rows = [r for (r, c), v in out.items() if abs(c - (W / 2 - 0.5 + 3.0 * 0.92)) < 1.2 and min(v) > 215]; top = min(rows) if rows else foot - 14
    for x in (-1, 1):
        c = int(round(W / 2 - 0.5 + x * 2.75 + (0.3 if x > 0 else -0.3) * 0))
        for dr in (1, 2): out[(top + dr, c)] = (30, 24, 40)
    if garden:
        t = B.crab_thrift(0.9, sway); over = {}; laid(over, t, 8, W // 2, foot)
        eyes = {(r, c) for (r, c) in out if top - 1 <= r <= top + 5 and abs(abs(c - (W / 2 - 0.5)) - 2.75) < 2.3}                                       # what it looks at one with is before the leaves
        out.update({k: v for k, v in over.items() if 0 <= k[0] < H and 0 <= k[1] < W and k not in eyes and k[0] < foot - 5})
    return out, W, H, foot


# ---------------------------------------------------------------------------------------------------------- the queen's crown
def crown(sway=0.0):
    """Her petal, upright like a hand held up in the middle of a crown of smaller ones, each lower and leaning further out; and drops of gold at their feet."""
    W, H, foot = 40, 34, 28; g = B.Bloom(W, H, H - foot)
    for x in (-1, 1):
        for k, (at, long, wide, rise, light) in enumerate(((9.4, 7.0, 4.0, 1.02, 0.9), (5.6, 10.5, 5.0, 1.22, 0.3))): g.petal(-0.5 if x > 0 else math.pi + 0.5, long, wide, rise, rise - 0.12 + 0.05 * sway * x, (x * at, 1.4 - 0.10 * at, 0.3), "oval", 0.25, 0, light - (1.5 if x > 0 else -0.5), along=1.3, rib=-0.5, bias=0.6 * k - 1.2)
    side = g.sheet(B.PAL["queen"], B.PAL["sun"]); out = laid({}, side, 0, W // 2, foot); laid(out, B.queens_petal(0.10 * sway, 0.70), 0, W // 2, foot)
    s = S.Sculpt(); f = S.Frame()
    for x, r in ((-9.0, 1.0), (-5.4, 1.2), (0, 1.75), (5.4, 1.2), (9.0, 1.0)): s.group(f, 0.1); s.egg((x, 3.2 - 0.02 * x * x, 1.0), (r, r * 0.8, r), "gold", tone=0.9)
    out.update(picture(s, W, H, foot)); return out, W, H, foot


# ---------------------------------------------------------------------------------------------------------- each in a pot
def pot(s, f, big=1.0, of="clay", bowl=False):
    g = lambda k=0.3: s.group(f, k)
    if bowl:
        g(0.5); s.turned((0, 0, 0.2), [(0.0, 3.6), (1.4, 5.8), (4.2, 7.9), (6.4, 8.4)], "night", tone=0.4, tex=lambda p, n, a: np.where(np.abs(p[:, 2] - 4.4) < 0.7, 1.4, 0.0)); g(0.2); s.ring((0, 0, 6.6), 8.0, 0.8, "night", tone=1.6); g(0.1); s.disc((0, 0, 6.5), 7.3, 0.4, "water", tone=-2.6); return 6.9
    g(0.5); s.turned((0, 0, 0.2), [(0.0, 3.9), (1.0, 4.2), (4.6, 5.4)], of, tone=0.1); g(0.2); s.turned((0, 0, 4.6), [(0.0, 6.1), (1.9, 6.2)], of, tone=0.7); g(0.1); s.disc((0, 0, 6.5), 5.0, 0.4, "soil", tone=0.6); return 6.6


def flower(kind, big, beat=0, bed=False):
    """One of the eight as it stands open."""
    return {"shybell": lambda: B.shybell(1, 0.5 * beat, big), "nightlamp": lambda: B.nightlamp(1, beat, big), "emberwort": lambda: B.emberwort(1, 1, beat * 2, big), "skypad": lambda: B.skypad(0.4 * beat, big), "queens-petal": lambda: B.queens_petal(0.12 * beat, big), "crab-thrift": lambda: B.crab_thrift(big, 0.5 * beat),
            "echo-lily": lambda: B.echo(3, 0.55, 0, big), "rockheart": lambda: B.rockheart(beat, big, bed)}[kind]()


SIZES = {"shybell": 0.76, "nightlamp": 0.66, "emberwort": 0.72, "skypad": 0.52, "queens-petal": 0.74, "crab-thrift": 0.84, "echo-lily": 0.66, "rockheart": 0.62}


def potted(kind, beat=0, lift=1.0):
    """A flower at home: in a pot of clay, the skypad in a bowl of water, the rockheart in one of stone."""
    W, H, foot = 44, 56, 52; s = S.Sculpt(); f = S.Frame(big=1.12); high = pot(s, f, of="stone" if kind == "rockheart" else "clay", bowl=kind == "skypad"); out = picture(s, W, H, foot)
    if kind == "queens-petal":
        g = B.Bloom(W, H, H - foot)
        for k in range(5): g.leaf(k * 1.257 + 0.3, 7.0 * lift, 3.6 * lift, 0.9, 0.1, light=0.3)
        laid(out, g.sheet(B.GREENS["fresh"]), int(round(8 * lift)), W // 2, foot)
    laid(out, flower(kind, SIZES[kind], beat), int(round((high * 0.80 * 1.12 + {"queens-petal": 1, "shybell": 3, "nightlamp": 3, "emberwort": 3, "crab-thrift": 1, "echo-lily": 2, "rockheart": 1}.get(kind, 0)) * lift)), W // 2, foot); return {k: v for k, v in out.items() if 0 <= k[0] < H and 0 <= k[1] < W}, W, H, foot


def vase(beat=0):
    """All eight in one vase, for a table."""
    W, H, foot = 40, 48, 45; s = S.Sculpt(); f = S.Frame(big=0.9); g = lambda k=0.3: s.group(f, k)
    g(0.5); s.turned((0, 0, 0.2), [(0.0, 3.6), (1.6, 5.6), (5.0, 6.4), (8.4, 4.8), (10.4, 3.4), (12.4, 4.4)], "pot", tone=0.2, tex=lambda p, n, a: np.where(np.abs(p[:, 2] - 5.4) < 0.8, -2.0, 0.0)); g(0.2); s.ring((0, 0, 12.6), 4.2, 0.7, "pot", tone=1.3)
    out = picture(s, W, H, foot); top = 10; back = B.Bloom(W, H, H - foot + top)
    for k in range(9): back.leaf(k * 0.698 + 0.2, 13.0, 4.6, 1.15, 0.1, light=0.1)
    laid(out, back.sheet(B.GREENS["deep"]), 0, W // 2, foot - top)
    for kind, x, y, big in (("queens-petal", 0, 13, 0.62), ("nightlamp", -9, 9, 0.50), ("emberwort", 9, 9, 0.52), ("echo-lily", 5, 5, 0.52), ("shybell", -6, 3, 0.54), ("skypad", 1, 4, 0.40), ("rockheart", 9, 1, 0.42), ("crab-thrift", -3, 0, 0.5)):
        q = flower(kind, big, beat if kind in ("nightlamp", "rockheart") else 0); laid(out, q, 0, W // 2 + x, foot - top - y)
    return {k: v for k, v in out.items() if 0 <= k[0] < H and 0 <= k[1] < W}, W, H, foot


# ---------------------------------------------------------------------------------------------------------- what lies in a bag
THINGS = ["green-book", "salve", "tonic", "night-drops", "flower-wreath"]; ERRANDS = ["old-letter", "ear-horn"]


def thing(name, n=16):
    """What she brews, the book, and the wreath: small, and large."""
    big = n / 16.0; s = S.Sculpt(); f = S.Frame(big=big); g = lambda k=0.4: s.group(f, k); foot = int(round(14.4 * big))
    if name == "salve":
        g(0.5); s.turned((0, 0, 0.6), [(0.0, 5.6), (0.6, 6.2), (4.4, 6.2), (5.2, 5.8)], "tin", tone=0.1); g(0.2); s.turned((0, 0, 2.2), [(0.0, 6.4), (1.8, 6.4)], "cover", tone=0.6); g(0.2); s.egg((0, 0, 6.2), (5.3, 5.0, 1.7), "paste", tone=0.4, tex=lambda p, _n, _a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * 0.8 - np.arctan2(p[:, 1], p[:, 0]) * 0.32 + 40, 2.0) < 0.6, 0.9, 0)); g(0.2); s.bent((1.0, 0, 7.0, 0.7), (3.4, -0.6, 10.6, 0.7), (6.2, -1.0, 13.6, 0.75), "wood", tone=0.6)
    elif name == "tonic":
        g(0.5); s.turned((0, 0, 0.6), [(0.0, 4.4), (0.8, 5.0), (5.6, 5.0), (7.4, 3.6), (8.6, 1.9), (10.4, 1.8)], "amber", tone=0.2, tex=lambda p, _n, _a: np.where(p[:, 2] > 7.0, 1.6, 0.0)); g(0.2); s.ring((0, 0, 10.8), 1.9, 0.7, "glass", tone=0.6); g(0.2); s.limb((0, 0, 11.4, 1.5), (0, 0, 13.2, 1.7), "cork", tone=0.5); g(0.1); s.box((0.2, 4.9, 4.0), (3.0, 0.5, 2.2), "paper", soft=0.3, tone=0.6); g(0.1); s.box((0.2, 5.5, 4.0), (1.7, 0.3, 0.5), "red", soft=0.2, tone=0.6)
    elif name == "night-drops":
        g(0.5); s.turned((0, 0, 0.6), [(0.0, 4.0), (0.8, 4.6), (4.2, 4.6), (5.8, 3.2), (6.8, 1.8), (7.8, 1.8)], "night", tone=1.1); g(0.2); s.turned((0, 0, 8.2), [(0.0, 2.5), (1.6, 2.4)], "black", tone=2.6); g(0.2); s.egg((0, 0, 12.0), (1.9, 1.8, 2.6), "red", tone=0.2); g(0.1); s.egg((-1.2, 4.2, 3.6), (1.5, 0.5, 1.5), "gold", tone=1.4); s.egg((-0.4, 4.6, 4.2), (1.3, 0.6, 1.3), "gold", op=CUT, k=0.1)
    elif name == "green-book":
        b = S.Frame(at=(0, 0, 0.8 * big), axes=S.turn(0, 0, -7), big=big); g2 = lambda k=0.3: s.group(b, k)
        g2(0.4); s.box((0, 0, 6.6), (5.6, 2.2, 6.6), "cover", soft=0.7, tone=0.2); g2(0.2); s.box((0.7, 0.2, 6.4), (5.3, 1.6, 6.0), "page", soft=0.3, tone=0.8); g2(0.2); s.box((-0.2, 2.3, 6.6), (5.4, 0.6, 6.6), "cover", soft=0.6, tone=0.7); g2(0.1); s.box((-4.7, 2.9, 6.6), (0.9, 0.5, 6.6), "cover", soft=0.4, tone=-0.9)
        for k in range(6): a = k * 1.047; g2(0.1); s.egg((0.9 + 2.0 * math.cos(a), 3.2, 7.4 + 2.0 * math.sin(a)), (1.25, 0.4, 1.25), "gold", tone=0.6)
        g2(0.1); s.egg((0.9, 3.5, 7.4), (1.1, 0.5, 1.1), "red", tone=0.9)
    elif name == "old-letter":                                                                                                                           # folded paper gone yellow, a seal of red wax, and the ring a cup has left on it
        b = S.Frame(at=(0, 0, 1.6 * big), axes=S.turn(0, 0, 9), big=big); g2 = lambda k=0.3: s.group(b, k)
        g2(0.3); s.box((0, 0, 4.9), (7.0, 0.9, 4.9), "old", soft=0.4, tone=1.0); g2(0.1); s.limb((-6.4, 1.3, 9.2, 0.35), (0, 1.5, 4.6, 0.35), "old", tone=-0.8).limb((6.4, 1.3, 9.2, 0.35), (0, 1.5, 4.6, 0.35), "old", tone=-0.8)
        g2(0.2); s.disc((0.1, 1.9, 4.6), 2.0, 0.7, "red", tone=0.4, pitch=90); g2(0.1); s.egg((-0.4, 2.7, 5.1), (0.7, 0.4, 0.7), "red", tone=1.8); g2(0.1); s.egg((5.0, 1.2, 1.8), (1.2, 0.3, 0.9), "petal", tone=0.6)
    elif name == "ear-horn":                                                                                                                              # brass gone green at its seams: a wide mouth, and a neck that bends to the ear
        g(0.5); s.bent((-6.0, 0, 1.6, 1.0), (-3.4, 0, 3.0, 1.2), (-0.6, 0, 6.2, 1.9), "brass", tone=0.1).limb((-0.8, 0, 6.0, 2.0), (2.4, 0, 9.4, 3.4), "brass", tone=0.3)
        m = S.Frame(at=(3.6 * big, 0.6 * big, 10.6 * big), axes=S.turn(0, 34, 42), big=big); s.group(m, 0.3); s.disc((0, 0, 0), 4.9, 0.8, "brass", tone=1.1); s.group(m, 0.1); s.disc((0, 0, 0.7), 3.7, 0.5, "dark", tone=-0.8)
        g(0.2); s.ring((-1.6, 0, 5.0), 2.0, 0.55, "verdigris", tone=0.6, roll=-46); g(0.2); s.egg((-6.4, 0, 1.4), (1.5, 1.3, 1.1), "verdigris", tone=0.4)
    elif name == "flower-wreath":
        pass
    out = {} if name == "flower-wreath" else picture(s, n, n, foot)
    if name == "flower-wreath":
        many = 22 if big > 1.5 else 14; ox, oy, rx, ry = n / 2 - 0.5, n / 2 + 0.4 * big, 5.9 * big, 5.4 * big
        for k in range(2 * many):                                                                                                                        # leaves plaited: one row leans out, the next in
            w = math.pi * k / many; lean = 0.55 if k % 2 else -0.55; x0, y0 = ox + rx * math.cos(w), oy + ry * math.sin(w); d = w + math.pi / 2 + lean; long, wide = 2.5 * big, 1.15 * big
            for i in range(-3 * int(big + 1), 3 * int(big + 1) + 1):
                for j in range(-3 * int(big + 1), 3 * int(big + 1) + 1):
                    r, c = int(round(y0)) + j, int(round(x0)) + i; u, v = (c - x0) * math.cos(d) + (r - y0) * math.sin(d), -(c - x0) * math.sin(d) + (r - y0) * math.cos(d)
                    if (u / long) ** 2 + (v / wide) ** 2 > 1 or not (0 <= r < n and 0 <= c < n): continue
                    m = 3.2 - 1.5 * ((c - ox) + (r - oy)) / (8 * big) + (0.9 if (math.cos(d + math.pi / 2) * v < 0) else -0.7) - (1.2 if big > 1.5 and abs(v) < 0.45 else 0) + (0.5 if k % 2 else -0.4); out[(r, c)] = tuple(int(q) for q in R["leaf"][int(np.clip(round(m), 0, 6))])
        for k, (a, c, d) in enumerate((("ss", (226, 236, 255), (110, 132, 214)), ("nl", (148, 168, 240), (255, 236, 150)), ("ew", (255, 156, 56), (255, 240, 170)), ("sp", (255, 255, 255), (255, 214, 92)), ("qp", (240, 104, 158), (170, 44, 104)), ("ct", (250, 184, 216), (255, 246, 250)), ("el", (198, 166, 251), (255, 226, 122)), ("rh", (246, 92, 104), (255, 214, 200)))):
            w = 2 * math.pi * (k + 0.5) / 8; x, y = n / 2 - 0.5 + 5.9 * big * math.cos(w), n / 2 + 0.4 * big + 5.4 * big * math.sin(w); r = 1.55 * big + 0.1
            for i in range(-4 * int(big + 1), 4 * int(big + 1) + 1):
                for j in range(-4 * int(big + 1), 4 * int(big + 1) + 1):
                    q = math.hypot(i, j); lobes = r * (1 + 0.16 * math.cos(5 * math.atan2(j, i) + k)) if big > 1.5 else r
                    if q <= lobes and 0 <= round(y) + j < n and 0 <= round(x) + i < n: m = d if q <= 0.42 * r else c; e = 0.80 if i + j > 0.9 * r else 1.0; out[(round(y) + j, round(x) + i)] = tuple(int(v * e) for v in m)
    return {k: v for k, v in out.items() if 0 <= k[0] < n and 0 <= k[1] < n}


def sheet(path, times=5):
    from PIL import Image
    rows = [[crab(k, 0, True, 0.3 * math.sin(k)) for k in range(4)] + [crab(0, 1), crab(1, 1), crab(0, 0, False)], [crown(0), crown(1), crown(-1), vase(), vase(1)], [potted(k) for k in KINDS], [(thing(t, 42), 42, 42, 42) for t in THINGS + ERRANDS], [(thing(t, 16), 16, 16, 16) for t in THINGS + ERRANDS]]
    W = max(sum(w + 3 for _, w, _, _ in r) for r in rows); Hs = [max(h_ for _, _, h_, _ in r) + 3 for r in rows]; im = np.zeros((sum(Hs), W, 3), np.uint8); im[:] = (112, 146, 74); im[sum(Hs[:3]):] = (40, 36, 54); y = 0
    for r, hh in zip(rows, Hs):
        x = 2
        for d, w, h_, _ in r:
            for (a, b), t in d.items(): im[y + hh - 1 - h_ + a, x + b] = t
            x += w + 3
        y += hh
    Image.fromarray(im).resize((W * times, sum(Hs) * times), 0).save(path)


if __name__ == "__main__": sheet(sys.argv[1])
