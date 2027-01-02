# The forty fish of the game (decisions 0157 and 0159), each in one skin (oneskin.py; the owner, 25 December 2026: "scrutinize all fish again! Better coherent quality! Not parts plastered together! Show them all love"). They swim to our right. Each is a function that lays its fins behind it, its body, what is
# on the near side of it, and gives back its eyes, which are set by hand once the picture is made: an eye is what makes a fish somebody.

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import oneskin as K  # noqa: E402
from oneskin import Body, Flat, Joined, Puffs, Round, Skin, bars, gill, keyed, region, scales, shine, side_line, spots, step, strewn  # noqa: E402
from sculpt import ramp  # noqa: E402

SMALL, LARGE = 16, 42
INK, WHITE = (30, 24, 40), (255, 255, 255)

R = dict(
    cream=ramp("8a6e5c b0927a d0b698 e8d6b8 f6ecd4 fdf8ea ffffff"), rosy=ramp("9a5058 c4747a e29a98 f4bcb4 fcd8cc fff0e6 ffffff"), gold=ramp("8a5a24 b88030 dea640 f6c95c fde28a fff4bc fffce8"), silver=ramp("5a6c88 7c90aa a2b4c8 c6d4e0 e2eaf0 f6fafc ffffff"),
    olive=ramp("3e3a2a 5a5230 7c6c3a 9e8a4a bca662 d8c884 efe4b4"), tan=ramp("5e3e2c 865e3e ae8250 d0a46a e8c68e f6e0b4 fff6dc"), green=ramp("28453a 38653f 528a48 74ac54 9acb66 c4e288 eaf6bc"), lime=ramp("5a6a24 82902c aab83a cdd658 e8ea86 f8f8b8 fffee4"),
    orange=ramp("7a2c24 aa4428 d8642c f28a3a fcb254 fed484 fff0c4"), copper=ramp("5e2c28 8c4430 ba6438 de8a48 f4b064 fdd48e fff0c4"), bronze=ramp("4a2826 6e3a2e 965438 bc7646 dc9e60 f2c68a feeac0"), moss=ramp("253a30 345640 4c754c 6c965a 94b86e bed48e e6eec0"),
    dusky=ramp("243c44 33565c 487676 669692 8eb8ae b8d6c8 e2f0e2"), slate=ramp("2e3a4a 435468 5e7488 7e96a8 a4bac6 cadae0 eef6f6"), lips=ramp("6a3440 8e4a52 b26a68 d08e84 e8b4a4 f8d8c6 fff2e6"),
    pink=ramp("8a3a5c b45474 da788e f29ea8 fcc2c2 ffe0da fff6f0"), berry=ramp("6e2448 96345c c04e72 e2728a f69ca4 fdc8c4 fff0ea"), crimson=ramp("6a1c30 962a36 c6423e e8644c f88e68 febc94 ffe8cc"), pine=ramp("26443c 38624a 52845a 76a66c a0c686 cce2ac f0f8d8"),
    cloud=ramp("6c88b4 90accc b4cce2 d2e2f0 eaf4fb fafeff ffffff"), star=ramp("b8782c dea03a f8c650 ffe074 fff2a4 fffbd2 ffffff"), glow=ramp("c8963c ecc054 ffe27c fff3ac fffcd4 ffffff ffffff"),
    violet=ramp("302450 46366e 5e4c92 7c6ab4 9e8ed0 c4b8e6 ebe4fa"), plum=ramp("4a2450 6e3468 96487e bc6490 dc8aa4 f4b6bc fde2dc"), pale=ramp("9a6e80 bc8e98 dab2b4 f0d2ce fbe8e2 fff6f2 ffffff"), coral=ramp("8c3446 b84e54 dc7062 f29478 fcba98 ffdcc2 fff4e6"),
    sun=ramp("a4481e cc6a22 ee922e fcb844 ffd766 fff09c fffbd8"), dusk=ramp("2a2654 3e3a78 58549a 7a78ba 9e9ed4 c6c8ea eceefa"), ribbon=ramp("7c3462 a44c78 cc6c8c e890a0 f8b6b4 fdd8d0 fff2ea"),
    navy=ramp("1e2a52 2c3e74 425a98 6080b8 88a8d4 b8d0ea e8f2fa"), sail=ramp("9a8270 bca488 d8c4a2 ecdcbc f8eed6 fffaec ffffff"), red=ramp("701c2c 9c2a34 c84040 e8624c f88e66 febe92 ffe8ce"), sand=ramp("6a5038 8e6e48 b2925e d2b47c e8d2a0 f6e8c4 fffae6"), freckle=ramp("5a3c2c 7a5438 9a7048 ba8e60 d6ae80 ecd0a8 faecd2"),
    night=ramp("1e2450 2c3672 3e4e96 5a70b8 809ad4 b0c6ec e4eefa"), haze=ramp("5a6a9c 7a8cbc 9eb0d6 c2d0ea dfe8f6 f4f8fd ffffff"), stone=ramp("42424e 5a5a66 767680 94949c b2b2b6 d0d0d0 ecece8"), blue=ramp("223e6c 325c94 4a80ba 6ca6d8 98c8ec c4e4f8 eefafe"), needle=ramp("30584c 447a62 60a07c 88c29a b2dcb8 d8f0d6 f8fef4"),
)


# ------------------------------------------------------------------------------------------------------------- the parts
def fan(s, root, way, spread, long, a, b, wide=0.5, rays=5, n=60, **kw):
    """A fin out of a small root: which way it points (0 to the head, 90 up, 180 to the tail), how far it spreads, how long it is from its one edge to its other."""
    w = np.linspace(0, 1, n); q = np.radians(way + spread * (w - 0.5)); r = keyed(long)(w); across = np.array([math.sin(math.radians(way)), -math.cos(math.radians(way))]); root = np.asarray(root, float)
    base = root - across * wide * (w - 0.5)[:, None] * 2 * np.sign(spread) * 0.5; return s.fin(base, root + np.stack([np.cos(q), np.sin(q)], 1) * r[:, None], a, b, rays, **kw)


def tail(s, body, way, spread, long, a, b, rays=8, sink=0.5, **kw):
    """The fin its body ends in: as broad at the root as the body is there."""
    end = body.at(np.array(1.0), np.array(0.0)); t = body.way[-1]; wide = float(body.top(1.0) + body.bot(1.0)) * 0.92; return fan(s, end - t * sink, way, spread, long, a, b, wide, rays, **kw)


# An eye, by its size: r its rim, in the skin's own dark; w its white (or what colour it has); k the pupil; l the light in it.
EYES = {
    3: ("wkk", "wlk", "wkk"),
    4: (".rrr.", "rwkkr", "rwlkr", ".rrr."),
    5: (".rrr.", "rwkkr", "rwlkr", "rwkkr", ".rrr."),
    6: (".rrrr.", "rwwkkr", "rwklkr", "rwkkkr", "rwwkkr", ".rrrr."),
    7: ("..rrr..", ".rwwwr.", "rwwkkkr", "rwwklkr", "rwwkkkr", ".rwwwr.", "..rrr.."),
}


def eye(out, s, x, z, size=5, white=(252, 252, 248), rim=0.62, lid=None, back=False):
    """Set by hand once the picture is made. `lid`: which way its brow goes: "sad", "stern", "sleepy"; `back`: it looks behind it."""
    cy, cx = s.pixel(x, z)
    if not s.fine:
        bare = lambda a, b: any((a + i, b + j) not in out for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))); put = lambda a, b, t: out.__setitem__((a, b), (58, 50, 74) if t == INK and bare(a, b) else t) if (a, b) in out else None    # not black where its skin ends
        put(cy, cx, INK); put(cy + 1, cx, INK); put(cy, cx - 1, WHITE); put(cy + 1, cx - 1, tuple(white) if white != (252, 252, 248) else INK); return
    k = 4; near = [out[q] for q in ((cy, cx - k), (cy - k, cx), (cy - 3, cx - 3), (cy + 3, cx - 3)) if q in out] or [(110, 110, 120)]; skin = np.mean(near, 0); dark = rim if isinstance(rim, tuple) else tuple(int(q) for q in skin * rim); skin = tuple(int(q) for q in skin); rows = EYES[size]; h, w = len(rows), len(rows[0]); y0, x0 = cy - h // 2, cx - w // 2
    for a, row in enumerate(rows):
        for b, t in enumerate(row[::-1] if back else row):
            if t != "." and (y0 + a, x0 + b) in out: out[(y0 + a, x0 + b)] = {"r": dark, "w": tuple(white), "k": INK, "l": WHITE}[t]
    if lid:                                                                                                          # the skin over it comes down
        for b in range(w):
            line = {"sad": 2.3 - 0.55 * b, "stern": 0.2 + 0.50 * b, "sleepy": 1.6}[lid]
            for a in range(-1, h):
                if a > -1 and rows[a][b] == ".": continue
                if (y0 + a, x0 + b) not in out: continue
                if a < line - 0.5: out[(y0 + a, x0 + b)] = skin
                elif a < line + 0.5: out[(y0 + a, x0 + b)] = dark


def draw(out, s, x, z, rows, tones):
    """A few pixels by hand, from a place on: a mouth, a scar."""
    r, c = s.pixel(x, z)
    for a, row in enumerate(rows):
        for b, t in enumerate(row):
            if t in tones and (r + a, c + b) in out: out[(r + a, c + b)] = tones[t]


# -------------------------------------------------------------------------------------------------------------- the fish
def reed_perch(s):
    b = Body(s, [(7.7, -0.7), (4.2, -0.2), (0.0, 0.1), (-4.9, 0.2)], [(0, 0.2), (0.05, 1.0), (0.16, 2.1), (0.36, 3.4), (0.6, 2.6), (0.85, 1.15), (1, 0.85)], [(0, 0.25), (0.05, 0.8), (0.18, 1.7), (0.42, 2.8), (0.66, 2.0), (0.85, 1.0), (1, 0.8)], 0.8)
    s.fin(*s.along(b, 0.25, 0.60, [(0, 0.8), (0.18, 2.8), (0.45, 2.5), (1, 0.8)], lean=[(0, 0.2), (1, 0.7)]), "green", "lime", rays=6, spiny=True, web=0.45, fade=(0.0, 0.8), tone=-0.2); s.fin(*s.along(b, 0.62, 0.82, [(0, 1.0), (0.3, 1.9), (1, 0.5)], lean=0.7), "green", "lime", rays=4, tone=-0.2)
    tail(s, b, 180, 82, [(0, 4.0), (0.5, 2.5), (1, 3.9)], "green", "orange", rays=8, fade=(0.0, 0.5), tone=0.1); s.fin(*s.along(b, 0.62, 0.82, [(0, 1.0), (0.3, 2.2), (1, 0.5)], side=-1, lean=0.6, sink=0.8), "green", "orange", rays=4, fade=(0.1, 0.5)); s.fin(*s.along(b, 0.32, 0.43, [(0, 1.4), (0.5, 2.2), (1, 0.8)], side=-1, lean=0.9, sink=0.8), "green", "orange", rays=3, fade=(0.1, 0.5))
    s.body(b, "green", "cream", line=[(0, -0.05), (0.3, -0.40), (1, -0.55)], soft=0.35, marks=(bars((0.37, 0.50, 0.63, 0.76, 0.89), 0.045, low=-0.40, dt=-1.7, taper=0.75), gill(0.25)))
    fan(s, b.at(np.array(0.35), np.array(-0.36)), 212, 60, [(0, 2.2), (0.4, 2.8), (1, 1.4)], "green", "orange", 0.9, 4, fade=(0, 0.45), shadow=0.9, tone=0.5)
    return [dict(x=5.0, z=0.75)]


def P(b, u, v): return b.at(np.array(float(u)), np.array(float(v)))


def mudwink(s):
    b = Body(s, [(6.9, -1.1), (3.8, -0.3), (0.2, 0.1), (-3.9, 0.1)], [(0, 0.6), (0.05, 1.7), (0.16, 2.9), (0.36, 3.7), (0.6, 2.9), (0.84, 1.4), (1, 0.95)], [(0, 0.6), (0.05, 1.3), (0.18, 2.1), (0.42, 2.6), (0.66, 2.0), (0.86, 1.1), (1, 0.85)], 0.95)
    s.fin(*s.along(b, 0.27, 0.70, [(0, 1.0), (0.25, 2.0), (0.7, 1.7), (1, 0.7)], lean=[(0, 0.4), (1, 0.8)]), "olive", "tan", rays=7, web=0.12); tail(s, b, 180, 96, [(0, 3.3), (0.25, 4.0), (0.5, 3.7), (0.75, 4.0), (1, 3.3)], "olive", "tan", rays=8, web=0.08)
    s.fin(*s.along(b, 0.64, 0.82, [(0, 1.0), (0.4, 2.0), (1, 0.6)], side=-1, lean=0.7, sink=0.7), "olive", "tan", rays=3); s.fin(*s.along(b, 0.36, 0.47, [(0, 1.0), (0.5, 1.9), (1, 0.7)], side=-1, lean=0.9, sink=0.7), "olive", "tan", rays=3)
    s.tube([(6.2, -2.0), (7.3, -3.0), (6.9, -4.6)], 0.30, 0.18, "tan", tone=0.5); s.body(b, "olive", "cream", line=[(0, -0.20), (0.3, -0.35), (1, -0.45)], soft=0.4, marks=(strewn(6, 0.50, -1.1, None, 4, (0.40, 0.90), (0.10, 0.75), 1.9), gill(0.29), shine(0.55, (0.32, 0.44, 0.50, 0.62))))
    s.patch(3.6, -0.75, 0.80, 0.50, "rosy", 0.2); fan(s, P(b, 0.38, -0.34), 208, 64, [(0, 2.0), (0.4, 3.0), (1, 1.4)], "olive", "tan", 0.9, 4, shadow=0.9, tone=0.7); s.tube([(5.4, -2.0), (5.8, -3.3), (4.7, -4.5)], 0.30, 0.18, "tan", tone=0.9)
    s.after.append(lambda out: wink(out, s, 4.3, 1.05)); return []


def wink(out, s, x, z):
    """An eye that is shut, and pleased about it."""
    if s.fine: draw(out, s, x, z, (" kkk ", "k   k"), {"k": INK})
    else: draw(out, s, x, z, ("kk",), {"k": INK})


def copperback(s):
    b = Body(s, [(6.4, -0.3), (2.6, 0.0), (-1.0, 0.0), (-4.9, 0.0)], [(0, 0.45), (0.05, 1.9), (0.17, 3.6), (0.40, 4.9), (0.64, 4.0), (0.86, 1.9), (1, 1.0)], [(0, 0.45), (0.05, 1.5), (0.17, 3.0), (0.42, 4.4), (0.66, 3.6), (0.86, 1.7), (1, 0.95)], 0.6, 2.4)
    s.fin(*s.along(b, 0.30, 0.82, [(0, 0.7), (0.3, 1.5), (0.75, 1.6), (1, 0.5)], lean=[(0, 0.3), (1, 1.0)]), "copper", "bronze", rays=9, web=0.14); s.fin(*s.along(b, 0.46, 0.84, [(0, 0.6), (0.4, 1.4), (0.8, 1.4), (1, 0.4)], side=-1, lean=[(0, 0.3), (1, 1.0)]), "copper", "bronze", rays=7, web=0.14)
    tail(s, b, 180, 78, [(0, 3.0), (0.5, 2.5), (1, 3.0)], "copper", "bronze", rays=7)
    s.body(b, "copper", "gold", line=-0.55, soft=0.7, lift=0.4, marks=(scales(6, -0.95, (0.28, 0.90), (-0.72, 0.80), 1.5), gill(0.24, 0.05)), gloss=1.2); fan(s, P(b, 0.36, -0.22), 200, 62, [(0, 1.8), (0.4, 2.3), (1, 1.3)], "copper", "bronze", 0.8, 4, shadow=0.9, tone=1.3)
    return [dict(x=4.1, z=0.85, size=6)]


def moss_tench(s):
    b = Body(s, [(7.3, -0.5), (3.9, -0.1), (0.2, 0.1), (-3.8, 0.1)], [(0, 0.5), (0.05, 1.4), (0.16, 2.6), (0.38, 3.8), (0.62, 3.3), (0.85, 2.0), (1, 1.5)], [(0, 0.5), (0.05, 1.2), (0.18, 2.3), (0.42, 3.2), (0.66, 2.8), (0.86, 1.8), (1, 1.4)], 0.95)
    s.fin(*s.along(b, 0.38, 0.62, [(0, 1.2), (0.4, 2.5), (0.8, 2.3), (1, 1.0)], lean=0.6), "moss", "pine", rays=5, web=0.05); tail(s, b, 180, 84, [(0, 3.4), (0.3, 4.1), (0.7, 4.1), (1, 3.4)], "moss", "pine", rays=7, web=0.04)
    s.fin(*s.along(b, 0.64, 0.82, [(0, 1.3), (0.5, 2.4), (1, 1.1)], side=-1, lean=0.7, sink=0.7), "moss", "pine", rays=4, web=0.04); s.fin(*s.along(b, 0.36, 0.49, [(0, 1.4), (0.5, 2.4), (1, 1.2)], side=-1, lean=0.8, sink=0.7), "moss", "pine", rays=3, web=0.04)
    s.body(b, "moss", "gold", line=[(0, -0.25), (0.3, -0.38), (1, -0.45)], soft=0.55, marks=(gill(0.27), shine(0.42, (0.32, 0.46, 0.52, 0.80), 0.9))); fan(s, P(b, 0.36, -0.30), 205, 70, [(0, 2.3), (0.4, 3.1), (1, 1.7)], "moss", "pine", 0.9, 4, shadow=0.9, tone=0.8, web=0.04)
    for u, w, h_ in ((0.20, 0.15, 0.8), (0.70, 0.17, 0.8)): s.fin(*s.along(b, u, u + w, [(0, 0.1), (0.25, h_), (0.7, h_ * 0.9), (1, 0.1)], sink=1.0), "moss", "lime", rays=4, web=0.35, fade=(0.0, 0.8), tone=-0.6, spiny=True)
    return [dict(x=5.0, z=0.8, white=(248, 164, 92))]


def gloomgill(s):
    b = Body(s, [(6.4, -1.0), (3.4, 0.2), (-0.4, 0.5), (-4.0, -0.5)], [(0, 0.9), (0.06, 2.0), (0.18, 3.0), (0.38, 3.5), (0.62, 2.6), (0.85, 1.3), (1, 0.9)], [(0, 1.3), (0.06, 2.3), (0.18, 3.1), (0.36, 3.3), (0.6, 2.4), (0.85, 1.2), (1, 0.85)], 0.95)
    s.fin(*s.along(b, 0.26, 0.76, [(0, 0.7), (0.25, 2.1), (0.7, 1.9), (1, 0.6)], lean=[(0, 0.8), (1, 1.4)]), "dusky", "slate", rays=8, web=0.10); tail(s, b, 206, 84, [(0, 3.4), (0.4, 4.2), (1, 3.7)], "dusky", "slate", rays=7, web=0.08); s.fin(*s.along(b, 0.60, 0.82, [(0, 0.9), (0.5, 2.0), (1, 0.7)], side=-1, lean=1.1, sink=0.7), "dusky", "slate", rays=4)
    s.body(b, "dusky", "cream", line=[(0, -0.62), (0.3, -0.58), (1, -0.55)], soft=0.5, lift=0.9, marks=(gill(0.34, 0.05), shine(0.50, (0.36, 0.50, 0.56, 0.72), 0.9))); fan(s, P(b, 0.42, -0.25), 236, 58, [(0, 2.3), (0.4, 3.2), (1, 1.7)], "dusky", "slate", 0.9, 4, shadow=0.9, tone=0.7)
    return [dict(x=3.9, z=1.0, size=6, lid="sad")]


def blush_trout(s):
    b = Body(s, [(7.7, -0.3), (4.2, 0.0), (0.0, 0.1), (-4.9, 0.0)], [(0, 0.3), (0.05, 1.0), (0.16, 1.9), (0.40, 2.8), (0.66, 2.1), (0.87, 1.1), (1, 0.95)], [(0, 0.35), (0.05, 1.0), (0.18, 1.8), (0.42, 2.5), (0.66, 1.9), (0.87, 1.05), (1, 0.9)], 0.95)
    s.fin(*s.along(b, 0.38, 0.56, [(0, 1.2), (0.25, 2.2), (0.7, 1.6), (1, 0.6)], lean=0.6), "pink", "berry", rays=5); s.fin(*s.along(b, 0.76, 0.84, [(0, 0.3), (0.5, 0.9), (1, 0.6)], lean=0.9), "pink", "berry", rays=0); tail(s, b, 180, 84, [(0, 3.7), (0.5, 2.5), (1, 3.7)], "pink", "berry", rays=8)
    s.fin(*s.along(b, 0.66, 0.80, [(0, 1.0), (0.35, 1.8), (1, 0.5)], side=-1, lean=0.6, sink=0.7), "pink", "berry", rays=3); s.fin(*s.along(b, 0.44, 0.54, [(0, 1.0), (0.4, 1.6), (1, 0.5)], side=-1, lean=0.8, sink=0.7), "pink", "berry", rays=3)
    s.body(b, "pink", "cream", line=[(0, -0.20), (0.3, -0.30), (1, -0.35)], soft=0.7, marks=(strewn(12, 0.27, -1.7, "berry", 3, (0.33, 0.92), (0.0, 0.80), 1.15), gill(0.25), shine(0.36, (0.30, 0.50, 0.56, 0.78), 0.9)))
    s.patch(4.1, -0.70, 1.05, 0.70, "berry", 0.6); fan(s, P(b, 0.33, -0.40), 205, 54, [(0, 2.0), (0.4, 2.6), (1, 1.3)], "pink", "berry", 0.8, 4, shadow=0.8, tone=0.8)
    return [dict(x=5.2, z=0.7)]


def homecomer(s):
    b = Body(s, [(7.3, -0.1), (4.2, 0.1), (0.0, 0.5), (-4.4, 0.0)], [(0, 0.4), (0.05, 1.1), (0.18, 2.2), (0.40, 3.8), (0.66, 2.6), (0.87, 1.2), (1, 0.95)], [(0, 0.4), (0.05, 1.0), (0.18, 2.0), (0.42, 2.9), (0.66, 2.2), (0.87, 1.1), (1, 0.9)], 0.95)
    s.fin(*s.along(b, 0.44, 0.62, [(0, 1.1), (0.25, 2.1), (0.7, 1.6), (1, 0.5)], lean=0.6), "crimson", "pine", rays=5); s.fin(*s.along(b, 0.78, 0.86, [(0, 0.3), (0.5, 1.0), (1, 0.6)], lean=0.9), "crimson", "pine", rays=0); tail(s, b, 180, 92, [(0, 4.2), (0.5, 2.9), (1, 4.2)], "crimson", "pine", rays=8, fade=(0.1, 0.9))
    s.fin(*s.along(b, 0.67, 0.82, [(0, 1.0), (0.35, 2.0), (1, 0.5)], side=-1, lean=0.6, sink=0.7), "crimson", "pine", rays=3); s.fin(*s.along(b, 0.47, 0.57, [(0, 1.0), (0.4, 1.8), (1, 0.5)], side=-1, lean=0.8, sink=0.7), "crimson", "pine", rays=3)
    s.body(b, "crimson", None, head=("pine", 0.31, 0.12), marks=(strewn(8, 0.30, -1.7, "berry", 8, (0.42, 0.92), (0.15, 0.80), 1.4), gill(0.29), shine(0.44, (0.36, 0.50, 0.56, 0.74), 0.9)), shade=lambda q: 1.1 * step(-0.35, -0.75, q.v) * (q.u < 0.33)); s.tube([(5.4, 0.55), (7.2, 0.8), (7.8, -0.15)], 0.62, 0.26, "pine", tone=0.6, shadow=0.5)
    fan(s, P(b, 0.37, -0.42), 205, 54, [(0, 2.0), (0.4, 3.0), (1, 1.4)], "crimson", "pine", 0.8, 4, shadow=0.8, tone=0.8)
    return [dict(x=4.5, z=0.95, lid="stern")]


def saltnose(s):
    b = Body(s, [(7.9, 0.0), (5.0, 0.2), (1.0, 0.3), (-5.3, 0.1)], [(0, 0.12), (0.10, 0.40), (0.22, 0.95), (0.34, 1.8), (0.52, 2.2), (0.76, 1.4), (0.92, 0.55), (1, 0.45)], [(0, 0.12), (0.10, 0.34), (0.22, 0.90), (0.36, 1.7), (0.54, 2.0), (0.76, 1.25), (0.92, 0.5), (1, 0.42)], 0.95)
    s.fin(*s.along(b, 0.46, 0.60, [(0, 1.0), (0.12, 2.7), (0.5, 1.1), (1, 0.4)], lean=[(0, 0.4), (0.3, 1.0), (1, 1.6)]), "blue", "slate", rays=4, web=0.04); s.fin(*s.along(b, 0.76, 0.84, [(0, 0.5), (0.3, 1.0), (1, 0.3)], lean=0.9), "blue", "slate", rays=0); tail(s, b, 180, 116, [(0, 4.6), (0.22, 2.6), (0.5, 1.5), (0.78, 2.6), (1, 4.4)], "blue", "slate", rays=7, web=0.03)
    s.fin(*s.along(b, 0.70, 0.80, [(0, 0.8), (0.3, 1.5), (1, 0.3)], side=-1, lean=0.9, sink=0.6), "silver", "slate", rays=0)
    s.body(b, "blue", "silver", line=[(0, 0.0), (0.3, 0.0), (0.7, -0.05), (1, 0.0)], soft=0.18, lift=1.0, marks=(gill(0.36, 0.035), shine(0.52, (0.38, 0.52, 0.58, 0.78), 0.9)), gloss=1.1)
    fan(s, P(b, 0.42, -0.34), 214, 34, [(0, 2.0), (0.4, 3.0), (1, 1.4)], "slate", "blue", 0.7, 3, shadow=0.8, tone=0.6)
    return [dict(x=3.8, z=0.55, size=4)]


def brook_needle(s):
    b = Body(s, [(7.95, 0.5), (4.6, 0.15), (0.0, 0.0), (-5.6, 0.1)], [(0, 0.10), (0.10, 0.32), (0.21, 0.60), (0.32, 1.25), (0.55, 1.5), (0.80, 1.0), (0.95, 0.5), (1, 0.45)], [(0, 0.10), (0.10, 0.28), (0.21, 0.60), (0.34, 1.2), (0.55, 1.4), (0.80, 0.95), (0.95, 0.5), (1, 0.42)], 1.0)
    s.fin(*s.along(b, 0.70, 0.86, [(0, 0.9), (0.3, 1.6), (1, 0.4)], lean=0.9), "needle", "slate", rays=4); s.fin(*s.along(b, 0.70, 0.86, [(0, 0.8), (0.3, 1.5), (1, 0.3)], side=-1, lean=0.9), "needle", "slate", rays=4); tail(s, b, 180, 92, [(0, 2.6), (0.5, 1.5), (1, 2.6)], "needle", "slate", rays=6)
    s.body(b, "needle", "silver", line=[(0, -0.1), (0.3, -0.15), (1, -0.2)], soft=0.2, lift=1.1, marks=(side_line(0.10, (0.36, 0.95), -1.3, 0.8), gill(0.335, 0.02, dt=-1.2), shine(0.62, (0.36, 0.56, 0.62, 0.70), 0.9, 0.5)))
    fan(s, P(b, 0.42, -0.30), 208, 44, [(0, 1.2), (0.4, 1.7), (1, 0.8)], "needle", "slate", 0.6, 3, shadow=0.7, tone=0.7)
    return [dict(x=3.95, z=0.35, size=3)]


def reed_pike(s):
    b = Body(s, [(7.8, 0.0), (4.0, 0.1), (0.0, 0.2), (-5.2, 0.0)], [(0, 0.40), (0.05, 0.62), (0.18, 0.95), (0.30, 1.75), (0.52, 2.3), (0.78, 1.7), (0.93, 0.9), (1, 0.85)], [(0, 0.45), (0.05, 0.75), (0.18, 1.15), (0.32, 1.75), (0.54, 2.1), (0.78, 1.5), (0.93, 0.85), (1, 0.8)], 0.95)
    s.fin(*s.along(b, 0.70, 0.86, [(0, 1.2), (0.3, 2.3), (0.7, 1.9), (1, 0.7)], lean=0.7), "pine", "orange", rays=6, fade=(0.1, 0.8)); s.fin(*s.along(b, 0.72, 0.87, [(0, 1.0), (0.3, 2.0), (0.7, 1.6), (1, 0.6)], side=-1, lean=0.7, sink=0.6), "pine", "orange", rays=5, fade=(0.1, 0.8)); tail(s, b, 180, 88, [(0, 3.4), (0.5, 2.1), (1, 3.4)], "pine", "orange", rays=8, fade=(0.1, 0.8))
    s.fin(*s.along(b, 0.52, 0.60, [(0, 0.9), (0.4, 1.4), (1, 0.4)], side=-1, lean=0.8, sink=0.6), "pine", "orange", rays=3)
    s.body(b, "pine", "cream", line=[(0, -0.25), (0.3, -0.35), (1, -0.40)], soft=0.35, marks=(strewn(17, 0.25, 1.35, None, 6, (0.36, 0.95), (-0.20, 0.72), 1.05), gill(0.33, 0.03)), shade=lambda q: -0.5 * (q.u > 0.3) * step(-0.2, 0.2, q.v))
    fan(s, P(b, 0.40, -0.45), 206, 52, [(0, 1.6), (0.4, 2.2), (1, 1.1)], "pine", "orange", 0.7, 3, shadow=0.8, tone=0.6, fade=(0.0, 0.6))
    return [dict(x=3.9, z=0.80, lid="stern", white=(252, 230, 150))]


def cloudlet(s):
    s.lay((q := Puffs(s, [(-6.1, 1.5, 1.6), (-6.7, -0.9, 1.5), (-4.9, 0.2, 1.7)])).on, s.light(q.y, 0.4) - 0.5, "cloud"); b = Puffs(s, [(3.2, -0.5, 3.7), (0.6, 2.1, 3.2), (-1.8, 0.6, 2.8), (0.2, -1.6, 3.2), (3.6, 1.7, 2.7), (-2.6, -1.1, 2.2), (-0.7, 3.4, 2.0)], 1.4)
    s.body(b, "cloud", None, gloss=0.5, tone=-0.1, shade=lambda q: -1.0 * step(-0.1, -0.9, q.v)); s.lay((q := Puffs(s, [(-0.4, -1.5, 1.45), (-1.7, -2.0, 1.1)])).on, s.light(q.y, 0.4) - 0.1, "cloud", shadow=1.0)
    s.patch(3.0, -1.35, 0.95, 0.55, "rosy", 0.5)
    return [dict(x=4.3, z=0.75)]


def starling(s):
    arm = lambda a: 3.5 + 3.9 * np.maximum(0, np.cos(2.5 * np.mod(a - math.radians(98), 2 * math.pi / 5) * 1.0)) ** 2.2 if False else 3.35 + 4.2 * np.exp(-(np.abs(np.mod(a - math.radians(97) + math.pi / 5, 2 * math.pi / 5) - math.pi / 5) / 0.30) ** 1.55)
    b = Round(s, 0.0, -0.4, arm, 0.75, 2.0); s.body(b, "star", None, gloss=0.5, tone=0.1, shade=lambda q: -0.7 * step(0.4, 1.0, np.clip((-s.z + 0.2) / 7, 0, 1)))
    if s.fine:
        for k in range(5): a = math.radians(97 + 72 * k); s.patch(4.6 * math.cos(a), -0.4 + 4.6 * math.sin(a), 0.42, 0.42, "orange", 0.6); s.patch(5.9 * math.cos(a), -0.4 + 5.9 * math.sin(a), 0.28, 0.28, "orange", 0.8)
    s.patch(-2.3, -1.2, 0.75, 0.42, "rosy", 0.3); s.patch(2.9, -1.2, 0.75, 0.42, "rosy", 0.3)

    def face(out):
        if s.fine: draw(out, s, -1.7, 1.15, ("lk       lk", "kk       kk", "kk       kk"), {"k": INK, "l": WHITE})
        else: draw(out, s, -1.6, 0.9, ("k  k", "k  k"), {"k": INK})
    s.after.append(face); return []


def lampfish(s):
    b = Body(s, [(6.7, -0.9), (3.4, -0.1), (-0.4, 0.1), (-4.1, 0.1)], [(0, 0.8), (0.05, 2.0), (0.16, 3.3), (0.36, 4.1), (0.6, 3.1), (0.85, 1.4), (1, 0.95)], [(0, 1.0), (0.05, 1.9), (0.18, 2.9), (0.40, 3.3), (0.64, 2.5), (0.86, 1.2), (1, 0.85)], 0.85)
    s.fin(*s.along(b, 0.44, 0.72, [(0, 0.9), (0.3, 2.0), (0.75, 1.5), (1, 0.6)], lean=0.7), "violet", "plum", rays=6, web=0.30, spiny=True); tail(s, b, 180, 88, [(0, 3.4), (0.5, 3.2), (1, 3.4)], "violet", "plum", rays=7, web=0.22); s.fin(*s.along(b, 0.60, 0.82, [(0, 1.0), (0.4, 2.0), (1, 0.6)], side=-1, lean=0.7, sink=0.7), "violet", "plum", rays=4, web=0.25)
    s.tube([(2.9, 3.0), (2.7, 5.8), (4.6, 7.2), (6.5, 6.4)], 0.46, 0.22, "violet", tone=0.6); s.body(b, "violet", "plum", line=[(0, -0.42), (0.3, -0.45), (1, -0.35)], soft=0.6, marks=(gill(0.34, 0.05), shine(0.48, (0.30, 0.44, 0.50, 0.66), 0.9), spots(((0.44, -0.02, 0.30), (0.56, 0.03, 0.30), (0.68, 0.05, 0.28), (0.79, 0.05, 0.26), (0.89, 0.05, 0.22)), 1.6, "glow")))
    fan(s, P(b, 0.44, -0.36), 212, 58, [(0, 2.0), (0.4, 2.9), (1, 1.5)], "violet", "plum", 0.9, 4, shadow=0.9, tone=0.7)
    s.lay((q := Puffs(s, [(6.9, 5.6, 1.25)])).on, s.light(q.y, 0.6) + 1.2, "glow"); return [dict(x=4.5, z=0.8, size=6)]


def pale_blindling(s):
    b = Body(s, [(7.0, -0.2), (3.6, 0.3), (0.0, 0.0), (-3.6, -0.4), (-6.8, 0.2)], [(0, 0.7), (0.05, 1.5), (0.15, 2.0), (0.32, 2.2), (0.58, 1.7), (0.82, 0.9), (1, 0.25)], [(0, 0.7), (0.05, 1.4), (0.15, 1.9), (0.34, 2.1), (0.60, 1.5), (0.82, 0.75), (1, 0.22)], 0.95)
    s.fin(*s.along(b, 0.24, 1.0, [(0, 0.5), (0.15, 1.6), (0.5, 1.9), (0.8, 2.3), (1, 1.4)], lean=[(0, 0.4), (0.8, 0.8), (1, 1.1)]), "pale", "ribbon", rays=13, web=0.10, tone=0.5, fade=(0, 1.0)); s.fin(*s.along(b, 0.56, 1.0, [(0, 0.4), (0.3, 1.3), (0.75, 2.0), (1, 1.3)], side=-1, lean=[(0, 0.4), (1, 1.1)]), "pale", "ribbon", rays=8, web=0.10, tone=0.5, fade=(0, 1.0))
    s.body(b, "pale", None, marks=(gill(0.235, 0.045, dt=-1.0), shine(0.42, (0.30, 0.46, 0.52, 0.78), 0.8)), shade=lambda q: -0.9 * step(-0.1, -0.95, q.v)); s.patch(3.35, -0.35, 0.95, 0.75, "ribbon", 0.3); fan(s, P(b, 0.33, -0.42), 214, 54, [(0, 1.6), (0.4, 2.3), (1, 1.2)], "pale", "ribbon", 0.7, 3, shadow=0.7, tone=0.9, fade=(0, 0.9))
    if s.fine: s.after.append(lambda out: draw(out, s, 5.0, 0.95, ("  dd ", " d  d"), {"d": (170, 108, 120)}))
    return []


def sunscale(s):
    b = Body(s, [(7.0, -0.5), (3.8, 0.0), (0.4, 0.1), (-3.2, 0.1)], [(0, 0.35), (0.05, 1.2), (0.17, 2.3), (0.40, 3.2), (0.65, 2.3), (0.87, 1.1), (1, 0.8)], [(0, 0.35), (0.05, 1.0), (0.18, 2.0), (0.42, 2.8), (0.66, 2.0), (0.87, 1.0), (1, 0.75)], 0.95)
    s.fin(*s.along(b, 0.26, 0.76, [(0, 1.6), (0.2, 3.1), (0.6, 2.7), (1, 1.4)], lean=[(0, 0.1), (1, 0.9)]), "sun", "red", rays=8, spiny=True, web=0.55, fade=(0.1, 1.1), tone=0.3); s.fin(*s.along(b, 0.56, 0.80, [(0, 1.2), (0.3, 2.6), (1, 1.0)], side=-1, lean=0.9), "sun", "red", rays=4, spiny=True, web=0.45, fade=(0.1, 1.1))
    tail(s, b, 180, 124, [(0, 6.2), (0.22, 4.2), (0.5, 2.0), (0.78, 4.0), (1, 5.8)], "sun", "red", rays=10, web=0.06, fade=(0.2, 1.1), bow=0.0); s.body(b, "sun", None, marks=(scales(6, -0.8, (0.30, 0.90), (-0.60, 0.70), 1.3), gill(0.27), shine(0.45, (0.32, 0.50, 0.56, 0.70), 1.0)), shade=lambda q: 1.0 * step(-0.35, -0.75, q.v) - 0.2, gloss=1.2)
    fan(s, P(b, 0.38, -0.34), 206, 58, [(0, 1.9), (0.4, 3.0), (1, 1.4)], "sun", "red", 0.8, 4, shadow=0.9, tone=0.8, fade=(0.1, 1.2)); return [dict(x=4.6, z=0.75)]


def dusk_eel(s):
    b = Body(s, [(6.9, 2.6), (4.2, 3.5), (1.6, 2.2), (-0.2, -0.7), (-2.6, -3.1), (-5.6, -2.8), (-7.5, -0.2)], [(0, 0.45), (0.03, 0.95), (0.10, 1.45), (0.35, 1.45), (0.70, 1.05), (0.92, 0.45), (1, 0.12)], [(0, 0.45), (0.03, 0.85), (0.10, 1.30), (0.35, 1.35), (0.70, 0.95), (0.92, 0.40), (1, 0.12)], 1.0)
    s.fin(*s.along(b, 0.16, 1.0, [(0, 0.2), (0.10, 1.0), (0.55, 1.15), (0.9, 1.0), (1, 0.4)], lean=0.7), "dusk", "ribbon", rays=22, web=0.14, fade=(-0.2, 0.5)); s.fin(*s.along(b, 0.48, 1.0, [(0, 0.2), (0.2, 0.8), (0.8, 0.85), (1, 0.3)], side=-1, lean=0.7), "dusk", "ribbon", rays=12, web=0.14, fade=(-0.2, 0.5))
    s.body(b, "dusk", "ribbon", line=[(0, -0.35), (1, -0.35)], soft=0.45, lift=1.0, marks=(gill(0.145, 0.018, dt=-1.2), shine(0.40, (0.20, 0.34, 0.38, 0.58, 0.62, 0.76), 0.9, 0.5), side_line(0.0, (0.20, 0.95), 0.9, 0.5))); fan(s, P(b, 0.175, -0.10), 232, 60, [(0, 1.2), (0.4, 1.9), (1, 1.0)], "dusk", "ribbon", 0.7, 3, shadow=0.8, tone=0.8)
    return [dict(x=5.5, z=3.25, size=4)]


def little_sailor(s):
    b = Body(s, [(7.4, -2.2), (4.0, -1.7), (0.4, -1.7), (-4.2, -1.9)], [(0, 0.3), (0.05, 0.95), (0.18, 1.8), (0.40, 2.3), (0.66, 1.7), (0.88, 0.8), (1, 0.65)], [(0, 0.35), (0.05, 0.9), (0.18, 1.6), (0.42, 2.1), (0.66, 1.5), (0.88, 0.75), (1, 0.6)], 0.95)
    root, edge = s.along(b, 0.22, 0.80, [(0, 7.2), (0.12, 7.9), (0.45, 6.4), (0.8, 3.2), (1, 1.2)], lean=[(0, 0.16), (0.5, 0.40), (1, 1.0)]); s.fin(root, edge, "sail", "sail", rays=7, web=0.10, tone=0.9, rise=0.4); s.tube([root[0], edge[0]], 0.42, 0.24, "red", tone=0.5)
    tail(s, b, 180, 100, [(0, 4.2), (0.25, 2.9), (0.5, 1.9), (0.75, 2.9), (1, 4.2)], "navy", "navy", rays=7, web=0.04, tone=0.4); s.fin(*s.along(b, 0.62, 0.76, [(0, 0.9), (0.4, 1.7), (1, 0.4)], side=-1, lean=0.8, sink=0.6), "navy", "navy", rays=0, tone=0.2)
    s.body(b, "navy", "silver", line=[(0, -0.30), (0.3, -0.38), (1, -0.35)], soft=0.2, lift=1.2, marks=(bars((0.40, 0.54, 0.68, 0.81), 0.030, low=-0.36, dt=0.9, stuff="silver", taper=0.0), gill(0.27), shine(0.52, (0.30, 0.37, 0.44, 0.50), 0.8))); fan(s, P(b, 0.36, -0.30), 206, 50, [(0, 1.7), (0.4, 2.7), (1, 1.2)], "red", "red", 0.8, 3, shadow=0.9, tone=0.9)
    return [dict(x=5.0, z=-1.15)]


def flatlet(s):
    ring = lambda k: lambda a: k * 5.0 * 4.1 / np.sqrt((4.1 * np.cos(a)) ** 2 + (5.0 * np.sin(a)) ** 2); tail_ = fan(s, (-4.9, 0.0), 180, 74, [(0, 2.8), (0.5, 3.0), (1, 2.8)], "sand", "freckle", 1.6, 6, web=0.10)
    w = np.radians(np.linspace(30, 330, 90)); q = lambda k: np.stack([0.9 + k * 5.0 * np.cos(w), k * 4.1 * np.sin(w)], 1); s.fin(q(0.92), q(0.98 + 0.32 * np.sin(np.linspace(0, np.pi, 90)) ** 0.45), "sand", "freckle", rays=26, web=0.16, tone=0.0, fade=(0.0, 0.9)); b = Round(s, 0.9, 0.0, ring(1.0), 0.32, 2.6)
    s.body(b, "sand", None, tone=0.1, gloss=0.6, shade=lambda q: -0.7 * step(0, -4, s.z))
    for x, z, r in ((-2.4, 1.5, 0.85), (0.6, 2.3, 0.62), (-1.0, -1.4, 0.80), (1.9, -2.2, 0.60), (-3.3, -0.7, 0.48), (-0.6, 0.6, 0.42), (2.0, 0.2, 0.40)):
        s.patch(x, z, r, r, "freckle", -0.4)
        if r > 0.55: s.patch(x, z, r * 0.48, r * 0.48, "sand", 0.6)
    fan(s, (0.4, -0.5), 200, 60, [(0, 1.7), (0.4, 2.4), (1, 1.3)], "sand", "freckle", 0.8, 4, shadow=0.8, tone=0.8)
    return [dict(x=3.7, z=2.2), dict(x=4.5, z=0.0)]


def whistler(s):
    b = Body(s, [(6.5, -0.4), (3.4, 0.0), (0.0, 0.1), (-4.0, 0.0)], [(0, 0.45), (0.05, 1.5), (0.17, 2.7), (0.38, 3.3), (0.64, 2.3), (0.87, 1.05), (1, 0.8)], [(0, 0.45), (0.05, 1.3), (0.18, 2.4), (0.42, 2.9), (0.66, 2.0), (0.87, 0.95), (1, 0.75)], 0.95)
    for x, z, a, c, r in ((1.9, 2.7, 1.2, 6.4, 0.62), (0.2, 3.0, -1.5, 6.6, 0.56), (-1.4, 2.4, -3.9, 5.6, 0.50)): s.tube([(x, z), ((x + a) / 2 + 0.5, (z + c) / 2 + 0.6), (a, c)], 0.40, 0.18, "night", "haze", tone=0.8); s.lay((q := Puffs(s, [(a, c, r)])).on, s.light(q.y) + 0.9, "glow")
    s.fin(*s.along(b, 0.36, 0.76, [(0, 0.5), (0.3, 1.4), (0.8, 1.2), (1, 0.4)], lean=0.8), "night", "haze", rays=7, web=0.12); tail(s, b, 180, 112, [(0, 4.8), (0.25, 3.7), (0.5, 2.2), (0.75, 3.7), (1, 4.8)], "night", "haze", rays=9, web=0.06, fade=(0.1, 1.0)); s.fin(*s.along(b, 0.58, 0.82, [(0, 1.0), (0.35, 2.2), (1, 0.7)], side=-1, lean=0.8, sink=0.7), "night", "haze", rays=4)
    s.body(b, "night", "haze", line=[(0, -0.42), (0.3, -0.48), (1, -0.45)], soft=0.4, tone=-1.5, lift=2.6, gloss=0.7, marks=(gill(0.29), shine(0.50, (0.32, 0.46, 0.52, 0.66), 0.8))); fan(s, P(b, 0.40, -0.34), 210, 56, [(0, 1.9), (0.4, 2.9), (1, 1.4)], "night", "haze", 0.8, 4, shadow=0.9, tone=0.8)
    s.after.append(lambda out: stars_on(out, s, b, ((0.36, 0.46), (0.45, 0.10), (0.55, 0.42), (0.64, 0.02), (0.74, 0.30), (0.88, 0.05))))
    return [dict(x=4.1, z=0.8, size=6)]


def stars_on(out, s, b, at):
    """A figure of stars along its side: every other one large, with a faint ray each way."""
    for k, (u, v) in enumerate(at):
        if not s.fine and k % 2: continue
        r, c = s.pixel(*P(b, u, v)); out[(r, c)] = (255, 250, 226)
        if s.fine and k % 2 == 0:
            for a, d in ((1, 0), (-1, 0), (0, 1), (0, -1)): out[(r + a, c + d)] = (168, 186, 240)


def starry(out, s, seed, much, box, light=(255, 246, 206), other=(190, 208, 255)):
    """Small lights strewn over what is dark of it: never two together, and none at its edge."""
    own = dict(out); dark = lambda q: q is not None and q != INK and 0.3 * q[0] + 0.59 * q[1] + 0.11 * q[2] < 128; set_ = []; (r0, c0), (r1, c1) = s.pixel(box[0], box[3]), s.pixel(box[1], box[2])
    for r, c in sorted(own):
        q = math.sin(r * 12.9898 + c * 78.233 + seed * 3.7) * 43758.5453; q -= math.floor(q)
        if not (min(r0, r1) <= r <= max(r0, r1) and min(c0, c1) <= c <= max(c0, c1)) or q >= much * (1 if s.fine else 1.6) or not all(dark(own.get((r + a, c + b))) for a in (-1, 0, 1) for b in (-1, 0, 1)) or any(abs(r - a) + abs(c - b) < 4 for a, b in set_): continue
        set_.append((r, c)); out[(r, c)] = light if (r + 2 * c) % 3 else other


def pebbleback(s):
    b = Body(s, [(6.9, -1.6), (3.6, -0.6), (-0.4, -0.3), (-4.4, -1.0)], [(0, 0.5), (0.05, 1.3), (0.17, 2.4), (0.40, 3.6), (0.64, 2.9), (0.86, 1.3), (1, 0.85)], [(0, 0.5), (0.05, 0.9), (0.18, 1.5), (0.42, 2.0), (0.66, 1.7), (0.86, 1.0), (1, 0.75)], 1.0, 2.6)
    s.fin(*s.along(b, 0.52, 0.74, [(0, 0.8), (0.4, 1.9), (1, 0.7)], lean=0.8), "stone", "slate", rays=5); tail(s, b, 184, 80, [(0, 3.0), (0.5, 3.2), (1, 3.0)], "stone", "slate", rays=7, web=0.08); s.fin(*s.along(b, 0.64, 0.82, [(0, 0.8), (0.4, 1.6), (1, 0.5)], side=-1, lean=0.8, sink=0.6), "stone", "slate", rays=3); s.tube([(6.4, -2.2), (7.5, -2.8), (7.3, -4.0)], 0.26, 0.16, "slate", tone=0.8)
    s.body(b, "stone", "sail", line=[(0, -0.40), (0.3, -0.45), (1, -0.45)], soft=0.4, lift=0.8, marks=(spots(((0.40, 0.55, 1.05), (0.62, 0.35, 0.95), (0.52, -0.05, 0.75), (0.78, 0.30, 0.60), (0.30, 0.10, 0.55)), -0.8), spots(((0.46, 0.20, 0.55), (0.70, 0.62, 0.50), (0.33, 0.62, 0.45)), 0.9), strewn(9, 0.20, -1.3, None, 5, (0.30, 0.94), (-0.25, 0.85), 1.2), gill(0.27)))
    fan(s, P(b, 0.36, -0.40), 212, 64, [(0, 1.8), (0.4, 2.5), (1, 1.3)], "stone", "slate", 0.8, 4, shadow=0.9, tone=0.8); s.tube([(5.7, -2.3), (6.1, -3.4), (5.1, -4.2)], 0.26, 0.16, "slate", tone=1.0); s.stroke([(7.2, -1.9), (6.3, -2.2), (5.4, -2.0)], 0.36, dt=-1.9)
    for u, w, h_ in ((0.24, 0.17, 0.75), (0.42, 0.10, 0.55)): s.fin(*s.along(b, u, u + w, [(0, 0.1), (0.25, h_), (0.7, h_ * 0.9), (1, 0.1)], sink=1.1), "moss", "lime", rays=4, web=0.45, fade=(0.2, 1.3), tone=-0.5, spiny=True)
    return [dict(x=4.6, z=0.1)]


FISH = {"mudwink": mudwink, "reed-perch": reed_perch, "copperback": copperback, "moss-tench": moss_tench, "gloomgill": gloomgill, "blush-trout": blush_trout, "homecomer": homecomer, "saltnose": saltnose, "brook-needle": brook_needle, "reed-pike": reed_pike,
        "cloudlet": cloudlet, "starling": starling, "lampfish": lampfish, "pale-blindling": pale_blindling, "sunscale": sunscale, "dusk-eel": dusk_eel, "little-sailor": little_sailor, "flatlet": flatlet, "whistler": whistler, "pebbleback": pebbleback}


def fish(name, size=SMALL, tilt=0):
    """One of them: {(row, column): colour} in a square of so many pixels, its head so many degrees down."""
    s = Skin(R, size, tilt); eyes = FISH[name](s); out = s.seen()
    for f in s.after: f(out)
    for e in eyes: eye(out, s, **e)
    return out


def all_of():
    """The second half too, which asks this file for the colours and the eyes."""
    sys.modules.setdefault("fish_forty", sys.modules[__name__]); import fish_forty_more as M
    FISH.update(M.MORE); import fish_blind as B
    FISH.update(B.BLIND); return FISH


if __name__ == "__main__":
    all_of()
    from PIL import Image
    names = sys.argv[2:] or list(FISH); across = int(os.environ.get("ACROSS", 4)); z = int(os.environ.get("Z", 6)); im = np.zeros((46 * ((len(names) + across - 1) // across), 62 * min(across, len(names)), 3), np.uint8); im[:] = (38, 34, 54)
    for k, name in enumerate(names):
        x, y = 62 * (k % across), 46 * (k // across)
        for dx, dy, q in ((1, 2, fish(name, LARGE)), (44, 26, fish(name))):
            for (r, c), t in q.items(): im[y + dy + r, x + dx + c] = t
    Image.fromarray(im).resize((im.shape[1] * z, im.shape[0] * z), 0).save(sys.argv[1])
