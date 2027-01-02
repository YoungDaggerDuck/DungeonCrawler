# A stroke as an arc, free of the sword's own picture. The sword is seen as it is drawn back and as it comes to rest; between the two there is only the arc, a hand's breadth from them to as far as it reaches, and its head is the blade.
import math

import numpy as np
from functools import lru_cache
from PIL import Image, ImageDraw, ImageFont
from body import *
from turn import Blade, hexs, rgb
import common, living, s01, s02, s03, s04, s05, s06, s07, s08, s09, s10, s11, s12
import slimes as SL
W, H, CX, CY = 176, 160, 88, 92
clamp = lambda x, a=0.0, b=1.0: max(a, min(b, x))
ease = lambda x: 1 - (1 - clamp(x)) ** 2
ease3 = lambda x: 1 - (1 - clamp(x)) ** 3
smooth = lambda x: clamp(x) ** 2 * (3 - 2 * clamp(x))
wrap = lambda d: (d + 180) % 360 - 180
SUB = (np.arange(3) + .5) / 3 - .5
FB = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; FR = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"


class Arm:
    def __init__(s, name, make, held, tones, reach, lasts, lands, heavy=0.0, style="clean", bits=None, two=False, row=None): s.name, s.blade, s.reach, s.lasts, s.lands, s.heavy, s.style, s.two, s.row = name, Blade(make(), held), reach, lasts, lands, heavy, style, two, row; s.tones = [np.array(rgb(c), float) for c in hexs(tones)]; s.bits = [np.array(rgb(c), float) for c in hexs(bits or "ffffff ffe9a0 dfeafd")]
MAKES = {                                                                        # as the owner picked them, 30 December 2026, 14:12
    "Iron sword": lambda: Arm("Iron sword", lambda: common.common("iron"), 8, "4c5a86 7d92c4 b4cbee dfeafd ffffff", 32, 20, 5),
    "Old Stone's Tooth": lambda: Arm("Old Stone's Tooth", s01.tooth_b, 13, "147a78 2fc4a8 7cf2d0 dcfff4 ffffff", 50, 32, 10, .6, "stones", "aaa5c2 807b9c 7cf2d0", True, row="smash"),
    "The Stranger's Quill": lambda: Arm("The Stranger's Quill", s02.quill_a, 11, "33285e 5246a6 8c7cec c8c0ff ffffff", 48, 22, 6, 0, "feather", "7e72de b8b0ff 58a0ff", row="spin"),
    "Gulper": lambda: Arm("Gulper", s03.gulper_a, 11, "1f6b3c 2f9444 58cf52 a4f484 efffe0", 46, 25, 7, .1, "slime", "98f07a 58cf52 ffd860"),
    "Warden's Lamp": lambda: Arm("Warden's Lamp", s04.lamp_b, 11, "a4481c f08c28 ffc44a ffeaa0 ffffff", 47, 22, 6, 0, "clean", "ffe894 ffc44a ffffff"),
    "Fifth Ember": lambda: Arm("Fifth Ember", s05.ember_b, 11, "9c2420 f0561c ffa030 ffd860 fffbe0", 48, 27, 7, .3, "fire", "ffd860 ffa030 f4681e", row="smash"),
    "Geode Heart": lambda: Arm("Geode Heart", s06.geode_a, 6, "4a2a90 8c54e0 c094fc eed6ff ffffff", 48, 25, 7, .2, "facet", "e0c4ff 90ecff ffb0e4"),
    "Starfall": lambda: Arm("Starfall", s07.star_a, 11, "20307e 3a5cd0 78a4ff c4e0ff ffffff", 48, 26, 7, .2, "star", "ffe9a0 ffffff 9cc4ff", row="spin"),
    "Tidecutter": lambda: Arm("Tidecutter", s08.tide_b, 8, "14566a 2090a4 60d0c4 b4f2e0 ffffff", 49, 24, 7, .1, "wave", "d8fbee 92e6d2 ffffff"),
    "Petalfall": lambda: Arm("Petalfall", s09.petal_b, 9, "a03a70 ee78a8 ffb0cc ffdce8 ffffff", 48, 20, 5, 0, "petal", "ffb0cc ffdce8 f082ae", row="lunge"),
    "Honeysting": lambda: Arm("Honeysting", s10.honey_a, 10, "8a4516 d8821e ffb83c ffe28a fffbe0", 46, 17, 4, 0, "honey", "ffc84c ffea98 ee9a2a"),
    "Railcutter": lambda: Arm("Railcutter", s11.rail_b, 9, "6a4a3c 906248 a6b6cc dae4f0 ffffff", 48, 32, 10, .6, "track", "ffe48c ffcc54 ffffff"),
    "Whalebone": lambda: Arm("Whalebone", s12.bone_b, 10, "2a5ea8 4aa4e4 d8ccb8 f8f0dc ffffff", 50, 27, 7, .2, "spine", "94d8f8 ffffff eee2ca"),
}
@lru_cache(None)
def arm(name): return MAKES[name]()


# ---- the arc ----
def polar(px, py):
    x = np.arange(W)[None, :, None, None] + SUB[None, None, None, :] - px; y = np.arange(H)[:, None, None, None] + SUB[None, None, :, None] - py; x, y = np.broadcast_arrays(x, y); return np.hypot(x, y), np.degrees(np.arctan2(y, x))
def vote(t, n=6):
    c = np.stack([(t == k).sum((2, 3)) for k in range(n)], -1); on = c.sum(-1) >= 5; return np.where(on, c.argmax(-1), -1)
def tidy(t):
    p = np.pad(t >= 0, 1).astype(int); near = p[:-2, 1:-1] + p[2:, 1:-1] + p[1:-1, :-2] + p[1:-1, 2:]; return np.where(near > 0, t, -1)
def some(c, n=0): q = np.sin(np.asarray(c, float) * 127.1 + n * 311.7) * 43758.5453; return q - np.floor(q)


def crescent(w, x, y, aim, side, tail, head, blade=0.0, gone=0.0, near=None):
    """
    From `tail` to `head` (degrees from the aim, as it goes round), its outer edge as far as it reaches. blade: 1 while the blade is flying: the head is then as broad as a blade is long, straight from the hand outward. gone: 0 to 1 as it dies: thinner, and it comes apart in streaks from its tail.
    """
    r, ang = polar(x, y); q = wrap(side * (ang - aim) - (head + tail) / 2) + (head + tail) / 2; v = (q - tail) / max(1e-6, head - tail); R = w.reach; big = R > 40; e = R - r; z = q
    # its edge, by what it is of: by the place, so that nothing of it runs along
    if w.style == "fire": p = (z / 15.0) % 1; e = e + 3.4 * (1 - p) * (.5 + .5 * some(np.floor(z / 15.0))) - 1.0
    elif w.style == "stone": c = np.floor(z / 11.0); e = e - 3.6 * some(c)
    elif w.style == "wave": p = (z / 12.0) % 1; e = e + 2.2 * np.sqrt(np.clip(1 - (2 * p - 1) ** 2, 0, 1)) - 1.2
    elif w.style == "petal": p = (z / 18.0) % 1; e = e + 3.0 * np.sqrt(np.clip(1 - (2 * p - 1) ** 2, 0, 1)) - 2.0
    elif w.style == "feather": p = (z / 9.0) % 1; e = e - 3.0 * p + .6
    elif w.style == "slime": e = e + 1.7 * np.sin(z / 9.0) + 1.1 * np.sin(z / 4.1 + 1) - 1.0
    elif w.style == "spine": p = np.abs((z / 9.0) % 1 - .5); e = e - 5.0 + 6.4 * np.clip(1 - p * 4.4, 0, 1) * np.clip(v * 1.6, 0, 1)
    elif w.style == "facet": p = (z / 19.0) % 1 - .5; e = R * math.cos(math.radians(9.5)) / np.cos(np.radians(p * 19)) - r + 1.4
    thick = (7.5 + .17 * R) * (1 - .62 * gone)
    if w.style == "honey": thick = thick * (.80 + .34 * np.maximum(0, np.sin(z / 6.5)) ** 2)
    if w.style == "slime": thick = thick * (.92 + .16 * np.sin(z / 7.0 + 2))
    shape = np.clip(v, 0, 1) ** .85 * np.sqrt(np.clip(1 - np.clip((v - .80) / .2001, 0, 1) ** 2, 0, 1)) if blade < .5 else np.clip(v, 0, 1) ** 1.15
    full = R - (near if near is not None else 11.0); nose = min(.45, 26 / max(1.0, head - tail)); T = thick * shape if blade < .5 else thick * shape + (full - thick) * np.clip((v - 1 + nose) / nose, 0, 1) ** 1.7
    q_ = e / np.maximum(T, 1e-6); rim = (1.9 if big else 1.5) - .5 * gone
    tone = np.where((v >= 0) & (v <= 1) & (e >= 0) & (q_ <= 1), np.where(e < rim, 4, np.where(q_ < .52, 3, 2)), -1)
    if w.style == "petal": p = (z / 18.0) % 1; tone = np.where((tone >= 0) & ((p < .06) | (p > .96)) & (e < 6), 1, tone)
    if w.style == "facet": p = (z / 19.0) % 1; f = np.where(np.floor(z / 19.0) % 2 == 0, p, 1 - p); tone = np.where((tone >= 0) & (e >= rim), np.where(f > .15 + .85 * np.clip(q_, 0, 1), 3, np.where(f > np.clip(q_, 0, 1) - .45, 2, 1)), tone)
    if w.style == "spine": c = R - 9.5 - r; tone = np.where((tone >= 0) & (np.abs(c) < .9) & (v > .12), 0, tone)
    if w.style == "stones": tone = np.where(tone == 2, 1, np.where(tone == 3, 2, tone))
    if w.style == "track":                                                       # two rails, and what lies under them
        p = (z / 9.0) % 1; inner = np.abs(e - np.maximum(T - 1.6, 3.4)) < 1.1; tie = (p < .36) & (e < T + 1.2) & (e > -1.2); on = (v >= 0) & (v <= 1) & (T > 3); tone = np.where((tone >= 0) | (on & (tie | inner)), np.where((e >= 0) & (e < rim + .3), 4, np.where(inner, 3, np.where(tie, 1, -1))), -1)
    # its tail is brushed out: a few streaks, each a little longer or shorter than the next
    lane = np.floor(e / (2.6 if big else 2.2)); start = (.30 + .55 * gone) * some(lane, 7) + 1.02 * max(0, gone - .35); tone = np.where((v < start) & (tone >= 0), -1, tone)
    if blade >= .5: tone = np.where((tone >= 0) & ((1 - v) * (head - tail) * math.pi / 180 * r < (2.4 if big else 2.0)), 4, tone)
    return tidy(vote(tone.astype(int)))


def tint(t, w, gone=0.0):
    o = np.zeros((H, W, 4))
    for k, a in ((0, 1.0), (1, 1.0), (2, .92), (3, 1.0), (4, 1.0)):
        c = w.tones[k] if gone < .5 or k == 0 else w.tones[max(1, k - 1)]; m = t == k; o[m, :3] = c; o[m, 3] = a * (1.0 if gone < .6 else .85)
    return o


# ---- what is laid where ----
def facing(a): a = wrap(a); return "side" if abs(a) <= 50 else "west" if abs(a) >= 130 else "front" if a > 0 else "back"
def blit(im, arr, x, y, alpha=1.0, only=None):
    h, w = arr.shape[:2]; x, y = int(round(x)), int(round(y)); X0, Y0, X1, Y1 = max(0, x), max(0, y), min(W, x + w), min(H, y + h)
    if X0 >= X1 or Y0 >= Y1: return
    q = arr[Y0 - y:Y1 - y, X0 - x:X1 - x]; m = (q[..., 3:] > 0) * alpha * (q[..., 3:] / 255 if arr.dtype == np.uint8 else q[..., 3:]); c = q[..., :3] if only is None else np.broadcast_to(np.array(only, float), q[..., :3].shape); im[Y0:Y1, X0:X1] = im[Y0:Y1, X0:X1] * (1 - m) + c * m
def lay(im, o, keep=None): a = o[..., 3:] if keep is None else o[..., 3:] * keep[..., None]; im[:] = im * (1 - a) + o[..., :3] * a
def sparkle(o, x, y, n, c, soft=None):
    """A star of four points."""
    x, y = int(round(x)), int(round(y))
    for k in range(-n, n + 1):
        for X, Y in ((x + k, y), (x, y + k)):
            if 0 <= X < W and 0 <= Y < H: o[Y, X] = [*c, 1.0]
    if n > 1:
        for X, Y in ((x - 1, y - 1), (x + 1, y - 1), (x - 1, y + 1), (x + 1, y + 1)):
            if 0 <= X < W and 0 <= Y < H: o[Y, X] = [*(soft if soft is not None else c), 1.0]


class Moment:
    def __init__(s): s.way = "front"; s.arm = 0.0; s.w = 0.0; s.dx = s.dy = s.up = 0.0; s.out = None; s.high = 0.0; s.sword = None; s.round = []; s.before = []; s.behind = []; s.floor = []; s.bits = []; s.puffs = []; s.shake = 0.0; s.two = None; s.deep = 1.0; s.wind = []; s.ghost = None


def times(w): return max(3, w.lands - 1), 3 + round(2 * w.heavy)                  # when the blade sets off, and how many ticks it flies
def specks(w, a, s, k, n=7, r0=.70, spread=70, far=15, life=13, seed=3):
    """A few bits of what it is of, thrown on the way it went, gone soon."""
    if k < 0 or k > life: return []
    rng = np.random.default_rng(seed + int((a % 360) * 7)); out = []
    for j in range(n):
        q = rng.uniform(-.4, 1.0) * spread; r = w.reach * rng.uniform(r0, .98); v = rng.uniform(.5, 1.0) * far; g = rng.uniform(.5, 1); lf = life * rng.uniform(.55, 1)
        if k > lf: continue
        u = ease(k / life); th = rad(a + s * q); tx, ty = -math.sin(th) * s, math.cos(th) * s; out.append((CX + r * math.cos(th) + (tx * v + math.cos(th) * v * .35) * u, CY - CHEST + r * math.sin(th) + (ty * v + math.sin(th) * v * .35) * u + g * 4 * u * u, w.bits[j % len(w.bits)], 2 if k < lf * .45 and j % 3 == 0 else 1))
    return out


# ---- an arc: from the right, or back from the left ----
def end_of(a, s):
    """Where a stroke leaves the arm and the blade, from the aim: low across them; or, if it goes up behind them, held high beside them, so that the hand is seen."""
    return (34, 97) if facing(a) in ("side", "west") and math.sin(rad(a + s * 60)) < -.2 else (62, 134)
WOUND = -138                                                                     # and where the arm is, drawn back: behind them, not behind their head
def cut(w, a, s, t, prev=None):
    m = Moment(); m.way = facing(a); E = end_of(a, s); go, fly = times(w); k = t - go; q = None
    if k < 0:
        u = smooth((t + 1) / go); h0, b0 = (-60, -70) if prev is None else prev; m.arm = h0 + (WOUND - h0) * u; m.sword = (b0 + (-168 - 10 * w.heavy - b0) * u, 1.0); m.w = -.35 - .65 * u
    elif k < fly:
        v = (k + 1) / fly; on = -120 + 208 * (.35 * v + .65 * ease(v)); m.arm = -100 + 156 * ease(v); m.w = -1 + 2 * ease(v); q = dict(tail=max(-124, on - 60 - 110 * v), head=on, blade=1.0, gone=0.0)
    else:
        g = k - fly; life = 6 + 2 * w.heavy; m.out = 11.5 if E[0] < 50 else None; m.arm = E[0] - 6 + 6 * smooth(g / 5); m.sword = (90 + (E[1] - 90) * ease((g + 1) / 6), 1.0); m.w = 1.0
        if g < life: n = (g + 1) / (life + 1); q = dict(tail=-86 + 128 * smooth(n), head=92 + 4 * n, blade=0.0, gone=n)
    far = -1.5 * smooth((t + 1) / go) if k < 0 else 4.0 * ease((k + 1) / 2) * (1 - smooth((k - fly - 6) / 7)); m.dx, m.dy = far * math.cos(rad(a)), far * math.sin(rad(a))
    if q:
        o = tint(crescent(w, CX + m.dx, CY + m.dy - CHEST - 1, a, s, q["tail"], q["head"], q["blade"], q["gone"]), w, q["gone"])
        if w.style == "star": stars(o, w, a, s, CX + m.dx, CY + m.dy - CHEST - 1, q["tail"], q["head"], q["gone"], (-58, -14, 26, 66))
        if w.style == "stones" and k < fly: m.round.append(o * np.array([1, 1, 1, .8])); o = stones(w, a, s, CX + m.dx, CY + m.dy - CHEST - 1, q["head"], .55 + .45 * smooth((k + 1) / fly), 34 * (1 - .5 * (k + 1) / fly))
        m.round.append(o)
    m.bits = specks(w, a, s, k - 1); return m


def stars(o, w, a, s, x, y, tail, head, gone, where):
    for j, z in enumerate(where):
        if tail + 6 < z < head - 2: r = w.reach - (5, 2, 7, 3)[j % 4]; sparkle(o, x + r * math.cos(rad(a + s * z)), y + r * math.sin(rad(a + s * z)), (2 if j % 2 else 1) if gone < .55 else 1, (255, 238, 170) if j % 2 else (255, 255, 255), (255, 214, 120) if j % 2 else None)


STONE_ = [np.array(rgb(c), float) for c in hexs("3d3955 6d6890 9d98b8 d6d2e6 ffffff")]
ROCKS = (((-4, -1.5), (-1.5, -4), (2.5, -3.6), (4.2, -.6), (3.2, 3), (-.6, 4.2), (-3.6, 2.4)), ((-3.4, -2.4), (.4, -3.8), (3.6, -1.8), (3.4, 2), (.2, 3.6), (-3.2, 2)), ((-3, -1.2), (-.6, -3.2), (2.8, -2.2), (3, 1.6), (0, 3.1), (-2.6, 1.8)), ((-3.6, -1), (-1, -4.6), (2.2, -3), (3.4, .6), (1, 3.8), (-2.6, 2.6)))
def rock(o, x, y, n, turn):
    """One of the stones, turned as it flies; its light side stays above."""
    P_ = ROCKS[n]; c, s_ = math.cos(rad(turn)), math.sin(rad(turn)); poly = [(x + a * c - b * s_, y + a * s_ + b * c) for a, b in P_]; x0, y0 = int(x) - 7, int(y) - 7; im = Image.new("L", (15 * 4, 15 * 4), 0); d = ImageDraw.Draw(im)
    d.polygon([((a - x0) * 4, (b - y0) * 4) for a, b in poly], fill=1); g = np.asarray(im).reshape(15, 4, 15, 4).sum((1, 3)) >= 8; yy, xx = np.mgrid[:15, :15]; q = (xx + x0 + .5 - x) * .5 + (yy + y0 + .5 - y); tone = np.where(q < -1.9, 3, np.where(q < .8, 2, 1)); p = np.pad(g, 1); edge = ~g & (p[:-2, 1:-1] | p[2:, 1:-1] | p[1:-1, :-2] | p[1:-1, 2:])
    for j, i in zip(*np.nonzero(g | edge)):
        if 0 <= y0 + j < H and 0 <= x0 + i < W: o[y0 + j, x0 + i] = [*(STONE_[0] if edge[j, i] else STONE_[4] if q[j, i] < -3.3 else STONE_[tone[j, i]]), 1.0]
def stones(w, a, s, x, y, on, out, lag):
    """All of them along the way the blade points: `out` from 0, as they lie in the sword, to 1, flown out as far as it reaches."""
    o = np.zeros((H, W, 4)); own = (16, 25, 33, 41); far = (18, 29, 39.5, w.reach - 3); pts = []
    for i in range(4): r = own[i] + (far[i] - own[i]) * out; th = rad(a + s * (on - lag * (i / 3.0) ** 1.3)); pts.append((x + r * math.cos(th), y + r * math.sin(th)))
    prev_ = (x + 8 * math.cos(rad(a + s * on)), y + 8 * math.sin(rad(a + s * on)))
    for i, (px, py) in enumerate(pts):
        n = int(max(abs(px - prev_[0]), abs(py - prev_[1]))) + 1
        for q in range(n + 1):
            X, Y = prev_[0] + (px - prev_[0]) * q / n, prev_[1] + (py - prev_[1]) * q / n
            for dx, dy, c in ((0, 0, w.tones[4]), (1, 0, w.tones[2]), (-1, 0, w.tones[2]), (0, 1, w.tones[2]), (0, -1, w.tones[2])):
                X_, Y_ = int(math.floor(X)) + dx, int(math.floor(Y)) + dy
                if 0 <= X_ < W and 0 <= Y_ < H and not (o[Y_, X_, 3] and (dx or dy)): o[Y_, X_] = [*c, 1.0]
        prev_ = (px, py)
    for i, (px, py) in enumerate(pts): rock(o, px, py, i, on * 1.4 + 70 * i)
    return o


# ---- right round ----
def spin(w, a, s, t, prev=None):
    m = Moment(); go, _ = times(w); go += 2; n = 10 + round(3 * w.heavy); k = t - go; q = None; R = w.reach
    if k < 0:
        u = smooth((t + 1) / go); h0, b0 = (-60, -70) if prev is None else prev; m.way = facing(a); m.arm = h0 + (WOUND - h0) * u; m.sword = (b0 + (-172 - b0) * u, 1.0); m.w = -.35 - .65 * u; m.dx, m.dy = -2 * u * math.cos(rad(a)), -2 * u * math.sin(rad(a))
    elif k < n:
        v = (k + 1) / n; on = -140 + 372 * (.25 * v + .75 * ease(v)); look = a + s * (on - 50); m.way = facing(look) if v < .9 else facing(a); m.arm = on - 20; m.w = .35; m.deep = .8; m.out = 9.2; m.up = 3.0 * math.sin(math.pi * v); far = 4 * ease(v); m.dx, m.dy = far * math.cos(rad(a)), far * math.sin(rad(a)); q = dict(tail=max(-140, on - 60 - 190 * min(1, v * 1.5)), head=on, blade=1.0, gone=0.0)
    else:
        g = k - n; life = 8; m.way = facing(a); m.arm = WOUND; m.w = -.6; m.sword = (-128 - 26 * ease((g + 1) / 6), 1.0); far = 4 * (1 - smooth((g - 4) / 8)); m.dx, m.dy = far * math.cos(rad(a)), far * math.sin(rad(a))
        if g < life: z = (g + 1) / (life + 1); q = dict(tail=-10 + 200 * smooth(z), head=232 + 6 * z, blade=0.0, gone=z)
    if q:
        x, y = CX + m.dx, CY + m.dy - CHEST - 1 - m.up * .5; o = tint(crescent(w, x, y, a, s, q["tail"], q["head"], q["blade"], q["gone"]), w, q["gone"])
        if w.style == "star": stars(o, w, a, s, x, y, q["tail"], q["head"], q["gone"], (-90, -40, 10, 60, 110, 160, 205))
        m.round.append(o)
    m.bits = specks(w, a, s, k - 3, n=9, spread=170); return m


# ---- a step in, and one straight line ----
def lunge(w, a, s, t, prev=None):
    m = Moment(); m.way = facing(a); go, _ = times(w); go += 2; k = t - go; c, n = math.cos(rad(a)), math.sin(rad(a)); step = 15; m.arm = 0.0
    if k < 0:
        u = smooth((t + 1) / go); m.out = 5 - 10 * u; m.w = -1.0 * u; far = -4 * u; m.sword = ((prev[1] if prev else -60) * (1 - ease((t + 1) / go * 1.4)), 1.0)
    else:
        o_ = ease3((k + 1) / 3); back = smooth((k - 9) / 9); m.out = -5 + 15.5 * o_ - 4 * back; m.w = -1 + 2 * o_ - 1.2 * back; far = -4 + (step + 4) * o_ - step * back; m.sword = (0.0, 1.0) if k >= 6 else None
    m.dx, m.dy = far * c, far * n; L = w.blade.long + step + 16; life = 10
    if 0 <= k < life:
        r, g = polar(CX, CY - CHEST - 1); x, y = r * np.cos(np.radians(g)), r * np.sin(np.radians(g)); u = x * c + y * n; v = (-x * n + y * c) * s; fade = smooth((k - 2) / (life - 2)); a0 = 6 + (L - 14) * fade; far_ = L * min(1, .72 + .14 * (k + 1)); p = (u - a0) / max(1e-6, far_ - a0); pp = np.clip(p, 0, 1)
        wide = (6.4 + .02 * w.reach) * np.minimum(1, (pp / .32) ** .8) * np.clip((1 - pp) / .68, 0, 1) ** .8 * (1 - .75 * fade)
        if w.style == "petal": wide = wide + (2.0 * np.sqrt(np.clip(1 - (2 * ((u / 8) % 1) - 1) ** 2, 0, 1)) * (pp > .1) * (pp < .8) - .6) * (1 - fade)
        q_ = np.abs(v) / np.maximum(wide, 1e-6); tone = np.where((p >= 0) & (p <= 1) & (q_ <= 1), np.where((q_ < .34) | (np.abs(v) > wide - 1.3), 4, np.where(v < 0, 3, 2)), -1); lane = np.floor((v + 20) / 2.4); tone = np.where((p < (.18 + .5 * fade) * some(lane, 9)), -1, tone); o = tint(tidy(vote(tone.astype(int))), w, fade * .8)
        (m.before if n > -.35 else m.behind).append(o)
        if 1 <= k < 5: l = np.zeros((H, W, 4)); sparkle(l, CX + (L - 3) * c, CY - CHEST - 1 + (L - 3) * n, (4, 6, 4, 2)[int(k) - 1], w.tones[4], w.tones[3]); m.before.append(l)
    if 0 <= k < 7: m.wind = [(CX + far * c - c * (9 + 3 * j + k * 1.2) + (-n) * (j - 1) * 6.0, CY - 11 + far * n - n * (9 + 3 * j + k * 1.2) + c * (j - 1) * 5.0, max(1, (11 - 3 * abs(j - 1)) * (1 - k / 8)), a) for j in range(3)]; m.ghost = (far - step * .55, .5 * (1 - k / 7), a)
    if 0 <= k < 13: m.puffs = [(CX - (3 + 8 * ease(k / 13) * (1 + .3 * j)) * math.cos(rad(a + (j - 1) * 38)), CY - (3 + 8 * ease(k / 13) * (1 + .3 * j)) * math.sin(rad(a + (j - 1) * 38)) * .8 - 2 * k / 13, (3.4 - .8 * (j % 2)) * (1 - k / 15), .7 * (1 - k / 13)) for j in range(3)]
    m.bits = specks(w, a, s, k - 1, n=7, spread=22, r0=.8); return m


def hull(p):
    p = sorted(set((round(x, 3), round(y, 3)) for x, y in p)); cross = lambda o, a, b: (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    def half(q):
        r = []
        for v in q:
            while len(r) > 1 and cross(r[-2], r[-1], v) <= 0: r.pop()
            r.append(v)
        return r[:-1]
    return half(p) + half(p[::-1]) if len(p) > 2 else p + p[:1]


# ---- over the head and down on the ground ----
def smash(w, a, s, t, prev=None):
    m = Moment(); m.way = facing(a); go, _ = times(w); go += 5; k = t - go; c, n = math.cos(rad(a)), math.sin(rad(a)); m.two = True; own = w.blade.long; heavy = w.heavy
    def up(k_):
        if k_ < 0: return 30 + 112 * smooth((k_ + go + 1) / go * 1.15)
        return 142 - 158 * clamp((k_ + 1) / 3) ** 1.4 if k_ < 2 else -16 + 7 * math.sin(math.pi * clamp((k_ - 2) / 5))
    def hands(e): q = rad(clamp(e, -20, 128)); x_ = 7.5 * math.cos(q); return x_, 12.5 + 10.5 * math.sin(q) - 4.0 * clamp((50 - e) / 60)
    e = up(k); x_, z_ = hands(e); far = -2.5 * smooth((t + 1) / go) if k < 0 else -2.5 + (8 + 2 * heavy) * ease((k + 1) / 3) - (5.5 + 2 * heavy) * smooth((k - 10 - 5 * heavy) / 9); m.dx, m.dy = far * c, far * n; m.up = 2.0 * smooth((t + 1) / go) if k < 0 else 2.0 * (1 - clamp((k + 1) / 2)); m.w = -smooth((t + 1) / go) if k < 0 else -1 + 2 * clamp((k + 1) / 3)
    side_ = dict(front=-1.5, back=1.5).get(m.way, 0.0); m.at = (x_ * c + side_, x_ * n - z_, (6.0 if e < 100 else -6.0) if m.way != "back" else -6.0)
    # Seen from before or behind, it comes over the shoulder: laid over a little, or it would be no more than a line.
    laid = (-.55 if m.way == "front" else .50) * abs(n) ** 1.5; tall = .80 if m.way != "back" else .42
    def seen_(e_, l): x, z = hands(e_); return CX + m.dx + side_ + (x + l * math.cos(rad(e_))) * c + laid * l * math.sin(rad(e_)), CY + m.dy - m.up - z + x * n + l * (math.cos(rad(e_)) * n - tall * math.sin(rad(e_)))
    vx, vy = math.cos(rad(e)) * c + laid * math.sin(rad(e)), math.cos(rad(e)) * n - tall * math.sin(rad(e)); size = max(.45, min(1.0, math.hypot(vx, vy)))
    if not 0 <= k < 2: m.sword = (s * (math.degrees(math.atan2(vy, vx)) - a), size)
    if 0 <= k < 7:
        e1 = up(min(k, 2)); e0 = 142 if k < 2 else 142 - 150 * smooth((k - 1) / 5); N = 22; im = Image.new("L", (W * 3, H * 3), 0); d = ImageDraw.Draw(im); reach = own + (w.reach - own) * .55; broad = 3.2 + 1.8 * heavy
        for i in range(N):
            ea, eb = e0 + (e1 - e0) * i / N, e0 + (e1 - e0) * (i + 1) / N; v = (i + 1) / N; inner = reach * (.86 - .62 * v ** 1.6) if k < 2 else reach * (.90 - .34 * v)
            for band, (la, lb) in enumerate(((inner, inner + (reach - inner) * .5), (inner + (reach - inner) * .5, reach - 2), (reach - 2.2, reach))):
                q = [(x + sx * -n * broad / 2, y + sx * c * broad / 2) for x, y in (seen_(ea, la), seen_(ea, lb), seen_(eb, lb), seen_(eb, la)) for sx in (-1, 1)]; val = {0: 2, 1: 3, 2: 4}[band]; val = 4 if v > .93 and k < 2 else val; d.polygon([((x + .5) * 3, (y + .5) * 3) for x, y in hull(q)], fill=val + 1)
        g = np.asarray(im).astype(int) - 1; o = tint(tidy(vote(g.reshape(H, 3, W, 3).swapaxes(1, 2))), w, 0 if k < 2 else (k - 1) / 6); (m.before if n > -.35 else m.behind).append(o)
    j = k - 2; rr = 7.5 + own * .93; ix, iy = CX + (far + rr) * c * .96, CY + (far + rr) * n * .92 - 1
    if j >= 0:
        l = np.zeros((H, W, 4)); rng = np.random.default_rng(11); grow = ease((j + 1) / 4); fade = clamp((j - 14) / 14); col = (38, 30, 40); big = heavy > .5
        for q in range(5 if big else 3):
            aa = rad(a + (-62 + 124 * q / (4 if big else 2)) + rng.uniform(-9, 9)); ln = (rng.uniform(12, 18) if big else rng.uniform(6, 10)) * grow; X, Y = ix, iy
            for i in range(int(ln)):
                X += math.cos(aa); Y += math.sin(aa) * .9
                if i % 4 == 3: aa += rng.uniform(-.75, .75)
                X_, Y_ = int(round(X)), int(round(Y))
                if 0 <= X_ < W and 0 <= Y_ < H:
                    l[Y_, X_] = [*col, .8 * (1 - fade)]
                    if i < ln * .45 and Y_ + 1 < H: l[Y_ + 1, X_] = [*col, .55 * (1 - fade)]
        m.floor.append(l); m.shake = max(0, (3 - j)) * .6 * (heavy + .3)
        if j < 12: m.puffs = [(ix + (6 + 12 * ease(j / 12) * (1 + .5 * heavy)) * math.cos(q), iy + (4 + 7 * ease(j / 12) * (1 + .5 * heavy)) * math.sin(q) - 3 * j / 12, (3.2 + 1.4 * heavy) * (1 - j / 13), .7 * (1 - j / 12)) for q in np.linspace(0, 2 * math.pi, 8, endpoint=False) + .3]
        for q in range(8 if big else 6):
            vx_, vy_ = rng.uniform(-1.5, 1.5), rng.uniform(1.6, 3.2) * (1 + .2 * heavy); z = vy_ * j - .20 * j * j
            if z > -1 and j < 30: m.bits.append((ix + vx_ * j * .8, iy + rng.uniform(-3, 3) - max(0, z), w.bits[q % len(w.bits)], 2 if q % 2 else 1))
    return m


KINDS = dict(cut=cut, spin=spin, lunge=lunge, smash=smash)
def ends(kind, a=0, s=1): return end_of(a, s) if kind == "cut" else (WOUND, -154) if kind == "spin" else None
def lasts(w, kind): return w.lasts + dict(cut=0, spin=14, lunge=12, smash=20)[kind]


def stand(m, w, a, s):
    """The figure as it stands then, and where its fist is."""
    two = w.two if m.two is None else m.two; out = m.out if m.out is not None else 9.4 if m.way in ("front", "back") else 8.6
    if hasattr(m, "at"):
        x, y, near = m.at; k = EX.hand(m.way); x, y = round(x), round(y - 1.5); b = round(m.w * 3) / 3; p = pose(m.way, a, b, s, True); p["hands"] = {k: seen(x, y, near), -k: seen(x * .8 + (-2 if m.way == "side" else 2 if m.way == "west" else 0), y + 1.5, near - 1)}; p["twist"] = 0; arr, ox, oy, f = figure(**p); return arr, ox, oy, f[k][0], f[k][1], near
    th = round((a + s * m.arm) / 15) * 15; b = round(m.w * 4) / 4; arr, ox, oy, f = figure(**pose(m.way, th, b, s, two, round(out * 2) / 2, 0.0, m.deep)); near = hand_at(m.way, th, out)[2]; x, y, _ = f[EX.hand(m.way)]; return arr, ox, oy, x, y, near


def draw(im, w, a, s, t, prev=None, kind="cut", foes=()):
    """The one who strikes, all that is seen of the stroke, and those round them: (x, y, a picture maker)."""
    m = KINDS[kind](w, a, s, t, prev); arr, ox, oy, hx, hy, near = stand(m, w, a, s); X, Y = CX + m.dx, CY + m.dy; cy = Y - CHEST - 1 - m.up * .5; yy, xx = np.mgrid[:H, :W]
    for o in m.floor: lay(im, o)
    for o in m.round + m.before + m.behind: sh = np.roll(o[..., 3] > .5, 9, 0); sh[:9] = False; im[sh] *= .84
    for x, y, _ in foes: im[((xx - x) / 7.5) ** 2 + ((yy - y) / 3.0) ** 2 <= 1] *= .70
    im[((xx - X) / (7.2 - .5 * m.up)) ** 2 + ((yy - Y) / 2.9) ** 2 <= 1] *= .68
    for x, y, r, al in m.puffs: q = ((xx - x) / r) ** 2 + ((yy - y) / (r * .8)) ** 2 <= 1; im[q] = im[q] * (1 - al) + np.array([236, 228, 206]) * al
    for x, y, one in sorted(foes, key=lambda q: q[1]):
        if y <= Y: one(im)
    if m.ghost: d, al, a_ = m.ghost; blit(im, arr, CX + d * math.cos(rad(a_)) - ox, CY + d * math.sin(rad(a_)) - oy, al, w.tones[3])
    for x, y, l_, a_ in m.wind:
        big = max(abs(math.cos(rad(a_))), abs(math.sin(rad(a_))))
        for i in range(int(l_ * big) + 1):
            X_, Y_ = int(round(x - i * math.cos(rad(a_)) / big)), int(round(y - i * math.sin(rad(a_)) / big))
            if 0 <= X_ < W and 0 <= Y_ < H: im[Y_, X_] = im[Y_, X_] * .3 + 255 * .7
    beyond = np.broadcast_to(yy < cy, (H, W))
    for o in m.behind: lay(im, o)
    for o in m.round: lay(im, o, beyond)
    def sword(): p, R = w.blade.turned(a + s * m.sword[0], m.sword[1], s < 0); blit(im, p, round(X) + hx - R, round(Y - m.up) + hy - R)
    front = near > -1.0
    if m.sword and not front: sword()
    blit(im, arr, round(X) - ox, round(Y - m.up) - oy)
    if m.sword and front:
        sword(); q = arr.copy(); q[..., 3] = 0; i, j = hx + ox, hy + oy; q[max(0, j - 1):j + 2, max(0, i - 1):i + 2, 3] = arr[max(0, j - 1):j + 2, max(0, i - 1):i + 2, 3]; blit(im, q, round(X) - ox, round(Y - m.up) - oy)
    for x, y, one in sorted(foes, key=lambda q: q[1]):
        if y > Y: one(im)
    for o in m.round: lay(im, o, ~beyond)
    for o in m.before: lay(im, o)
    for x, y, c, z in m.bits:
        X0, Y0 = int(round(x)), int(round(y))
        for j in range(z):
            for i in range(z):
                if 0 <= Y0 + j < H and 0 <= X0 + i < W: im[Y0 + j, X0 + i] = c
    return m


def strip(path, title, rows, Z=3, crop=(16, 12, 164, 156), cols=None):
    """rows: (label, sword, aim, side, what came before, kind, ticks)."""
    x0, y0, x1, y1 = crop; cw, ch = x1 - x0, y1 - y0; n = max(len(r[6]) for r in rows); out = Image.new("RGB", (n * cw * Z, len(rows) * ch * Z + 40), (26, 25, 33)); d = ImageDraw.Draw(out); d.text((10, 8), title, font=ImageFont.truetype(FB, 24), fill=(246, 224, 160))
    for j, (label, name, a, s, prev, kind, ts) in enumerate(rows):
        for i, t in enumerate(ts):
            im = np.ones((H, W, 3)) * np.array([112, 103, 100.]); draw(im, arm(name), a, s, t, prev, kind); q = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).crop(crop).resize((cw * Z, ch * Z), Image.NEAREST); out.paste(q, (i * cw * Z, 40 + j * ch * Z)); d.text((i * cw * Z + 6, 44 + j * ch * Z), "%s  %d" % (label, t), font=ImageFont.truetype(FR, 15), fill=(235, 230, 245))
    save(); out.save(path); print(out.size)
