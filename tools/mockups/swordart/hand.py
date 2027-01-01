"""
The swords as they are in the hand (decision 0244; the owner, 30 December 2026, 15:44: "Some of the swords can look a bit more natural when swinging (more in line with character art). And most please a tad smaller"): made as the
explorer is, not drawn. Each lies in its own two directions, `A` along it from the hand and `C` across it, in pixels, and is put together of parts that say what they are of and which way they face; the light then falls on it from
where it falls on the explorer, whichever way it points. It has no rim: what turns from the light is darker, as on them. The pictures for the bag are bag.py, the designs the owner picked s01.py to s12.py.
"""

import math

import numpy as np

Q = 4                                                                     # places it is known at, to a pixel, each way
LIGHT = (-0.44, -0.70, 0.56)                                              # right, down, up to us


def ramp(s): return [tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4)) for h in s.split()]


class Hand:
    """One sword: a map of what it is of (`of`, a ramp's number, -1 for nothing), which way that faces, along and across, how much lighter it is than that says, and a tone it has whatever the light."""

    def __init__(s, long, wide=13, back=9):
        s.long, s.back, s.wide, s.size = long, back, wide, 1.0; a = (np.arange((long + 6 + back) * Q) + .5) / Q - back; c = (np.arange(2 * wide * Q) + .5) / Q - wide; s.A, s.C = np.meshgrid(a, c, indexing="ij")
        s.of = np.full(s.A.shape, -1); s.na = np.zeros(s.A.shape); s.nc = np.zeros(s.A.shape); s.up = np.zeros(s.A.shape); s.own = np.full(s.A.shape, -1); s.keen = np.zeros(s.A.shape); s.lit = np.zeros(s.A.shape, bool); s.ramps = []

    def lay(s, on, tones, na=0.0, nc=0.0, up=0.0, own=None, lit=False, keen=0.0):
        """A part: where it is, its tones from dark to light, which way it faces, how much lighter it is than that says; `own`: a tone it keeps whatever the light; `lit`: it shines; `keen`: how much it glints toward the light, and darkens away from it."""
        if tones not in s.ramps: s.ramps.append(tones)
        k = s.ramps.index(tones)
        for to, v in ((s.of, k), (s.na, na), (s.nc, nc), (s.up, up), (s.own, -1 if own is None else own), (s.lit, lit), (s.keen, keen)): to[on] = np.broadcast_to(v, on.shape)[on]
        return s

    # ---- parts most of them have ----
    def rod(s, a0, a1, r, tones, c0=0.0, slant=0.0, up=0.0):
        """Something round that lies along it."""
        c = (s.C - c0 - slant * (s.A - a0)) / r; return s.lay((s.A >= a0) & (s.A <= a1) & (np.abs(c) <= 1), tones, nc=c * .95, up=up)

    def ball(s, a, c, r, tones, long=None, up=0.0, own=None, lit=False):
        u, v = (s.A - a) / (long or r), (s.C - c) / r; return s.lay(u * u + v * v <= 1, tones, na=u * .9, nc=v * .9, up=up, own=own, lit=lit)

    def bar(s, a, half, thick, tones, bow=0.0, ends=0.55, up=0.0):
        """A guard: a round bar across it, `half` to each side, that bows toward the point (or back) at its ends, thinner there."""
        q = np.clip(np.abs(s.C) / half, 0, 1); mid = a + bow * q ** 2; t = thick * (1 - (1 - ends) * q ** 1.5); u = (s.A - mid) / t; e = np.clip((q - .75) / .25, 0, 1) * np.sign(s.C)
        return s.lay((np.abs(s.C) <= half) & (np.abs(u) <= 1), tones, na=u * .85, nc=e * .5, up=up)

    def grip(s, a0, a1, r, tones, wound=None, every=2.6):
        s.rod(a0, a1, r, tones)
        if wound: c = s.C / r; on = (s.A >= a0) & (s.A <= a1) & (np.abs(c) <= 1) & (((s.A + .5 * s.C - a0) / every) % 1 < .42); s.lay(on, wound, nc=c * .95)
        return s

    def edge(s, tip, half, taper, power=.62):
        """How broad half a blade is, at each place along it: even, then drawn in to its point."""
        return half * np.clip((tip - s.A) / taper, 0, 1) ** power

    def blade(s, a0, tip, half, tones, taper=9.0, power=.62, facet=.50, keen=1.0, middle=0.0, ridge=0.0):
        """Two sides that meet along its middle, and its edges, which face out more."""
        w = s.edge(tip, half, taper, power); c = s.C - middle; on = (s.A >= a0) & (s.A <= tip) & (np.abs(c) <= w); side = np.where(c >= ridge, 1.0, -1.0); near = w - np.abs(c) < keen
        return s.lay(on, tones, nc=side * np.where(near, .90, facet), na=np.where(s.A > tip - taper * .4, .15, 0), keen=np.where(near, 1.0, 0))

    # ---- seen ----
    def tones(s, deg, flip=False):
        """The tone of each place of it, as it points so many degrees round (0 to the right, 90 down)."""
        t = math.radians(deg); ca, sa = math.cos(t), math.sin(t); k = -1.0 if flip else 1.0; la = LIGHT[0] * ca + LIGHT[1] * sa; lc = -LIGHT[0] * sa + LIGHT[1] * ca; lc = math.copysign(max(abs(lc), .46), lc) * k   # (never so that both its sides are alike)
        nz = np.sqrt(np.clip(1 - s.na ** 2 - s.nc ** 2, 0, 1)); light = s.na * la + s.nc * lc + nz * LIGHT[2]; n = np.array([len(r) for r in s.ramps] + [1])[s.of]
        # Most of it in the middle of its tones: the lightest is for what is keen, and the darkest for what turns away.
        q = n * .46 + (light - .49) * 3.0 * n / 5 + s.keen * (np.clip((light - .62) / .2, 0, 1) - .7 * np.clip((.30 - light) / .3, 0, 1)) + s.up
        return np.where(s.own >= 0, np.minimum(s.own, n - 1), np.clip(np.floor(q), 0, n - 1).astype(int))

    def seen(s, deg, bend=0.0, flip=False):
        """(a picture, how far the pixel it is held at is from its corner; what of it shines)."""
        R = int(s.long + 10); n = 2 * R + 1; far = s.long * s.size; sub = (np.arange(3) - 1) / 3.0; g = np.arange(n) - R; x = g[None, :, None, None] + sub[None, None, None, :]; y = g[:, None, None, None] + sub[None, None, :, None]; x, y = np.broadcast_arrays(x, y)
        turn = math.radians(deg) + math.radians(bend) * np.clip((np.hypot(x, y) - 6) / far, 0, 1.3) ** 1.5; al = x * np.cos(turn) + y * np.sin(turn); al = np.where(al > 4, 4 + (al - 4) / (far - 4) * (s.long - 4), al); ac = -x * np.sin(turn) + y * np.cos(turn)
        if flip: ac = -ac
        i = np.floor((al + s.back) * Q).astype(int); j = np.floor((ac + s.wide) * Q).astype(int); H, W = s.of.shape; ok = (i >= 0) & (i < H) & (j >= 0) & (j < W); i, j = np.clip(i, 0, H - 1), np.clip(j, 0, W - 1)
        key = np.where(ok & (s.of[i, j] >= 0), s.of[i, j] * 16 + s.tones(deg, flip)[i, j], -1); lit = ok & s.lit[i, j]; key = key.reshape(n, n, 9); lit = lit.reshape(n, n, 9)
        out = np.zeros((n, n, 4), np.uint8); shine = np.zeros((n, n), bool)
        for yy, xx in zip(*np.nonzero((key >= 0).sum(-1) >= 5)):
            v = key[yy, xx]; v = v[v >= 0]; c, m = np.unique(v, return_counts=True); best = c[m == m.max()]; mid = key[yy, xx, 4]; b = mid if mid in best else best[0]; out[yy, xx] = (*s.ramps[b // 16][b % 16], 255); shine[yy, xx] = lit[yy, xx].sum() >= 5
        return out, R, shine


    def chunk(s, a, c, r, tones, seed=0, long=1.0, corners=7, flat=.42):
        """A stone, broken: a flat top, and sides that fall away from it, each one tone."""
        h = np.random.default_rng(seed); turn = (np.arange(corners) + h.uniform(-.28, .28, corners)) * 2 * np.pi / corners; far = r * h.uniform(.84, 1.10, corners); ang = np.arctan2(s.C - c, (s.A - a) / long) % (2 * np.pi); d = np.hypot((s.A - a) / long, s.C - c)
        order = np.argsort(turn % (2 * np.pi)); turn, far = (turn % (2 * np.pi))[order], far[order]; P = np.stack([far * np.cos(turn), far * np.sin(turn)], 1); best = np.zeros(s.A.shape); face = np.zeros(s.A.shape, int); x, y = (s.A - a) / long, s.C - c; on = np.ones(s.A.shape, bool); worst = np.full(s.A.shape, -9.0)
        for k in range(corners):
            p, q = P[k], P[(k + 1) % corners]; n = np.array([q[1] - p[1], p[0] - q[0]]); n /= np.hypot(*n); out = (x - p[0]) * n[0] + (y - p[1]) * n[1]; size = p @ n; v = (out + size) / max(size, .1); on &= out <= 0; pick = v > worst; worst = np.where(pick, v, worst); face = np.where(pick, k, face)
        m = [((P[k] + P[(k + 1) % corners]) / 2) for k in range(corners)]; m = np.array([v / np.hypot(*v) for v in m]); top = worst < flat
        return s.lay(on, tones, na=np.where(top, 0, m[face, 0] * .80), nc=np.where(top, 0, m[face, 1] * .80), up=np.where(top, .75, 0), keen=np.where(top, 0, .8))


# ------------------------------------------------------------------------------------------------ those anybody can make: each in the colours of its picture in the bag
from common import STUFFS  # noqa: E402

def mid(a, b, t): return tuple(round(a[i] + (b[i] - a[i]) * t) for i in range(3))


LEATHER = ramp("4a2a26 704232 98613e bd8a5c"); GOLD = ramp("7a4c1a ae7224 dc9c38 f6c864 fff0b4"); STONE = ramp("474262 696487 928eb2 c2bedb f0ecfa"); MINT = ramp("1c8a80 2fc4a8 7cf2d0 dcfff4")


def common(stuff, long):
    S, G, J = (ramp(v) for v in STUFFS[stuff]); S, G = [S[1], S[2], mid(S[3], S[2], .25), mid(S[4], S[3], .30), mid(S[5], S[4], .25)], [G[1], G[2], G[3], G[4]]; h = Hand(long); A, C = h.A, h.C
    if stuff == "stone":
        w = h.edge(long, 2.9, 8, .7) - .7 * (((A > 11) & (A < 13)) | ((A > 18.5) & (A < 20))) * (C < 0) - .7 * ((A > 14.5) & (A < 16.5)) * (C > 0); on = (A > 4.5) & (A < long) & (np.abs(C) <= w); step = np.sin(A * 1.1) * .5
        h.lay(on, S, nc=np.where(C > step, 1, -1) * np.where(w - np.abs(C) < 1.1, .85, .45), keen=np.where(w - np.abs(C) < 1.0, .8, 0), up=np.where((A * .5 + C) % 4 < .8, -.5, 0))
    else:
        h.blade(4.4, long, 2.55, S, taper=8 if stuff != "wood" else 6, power=.62 if stuff != "wood" else .5)
        if stuff in ("iron", "steel", "bronze"): h.lay((A > 5) & (A < long - 9) & (np.abs(C) < .55), S, own=1)
        if stuff == "wood": h.lay((A > 8) & (A < long - 5) & (np.abs(C + .4 + .5 * np.sin(A * .4)) < .4), S, own=1)
    h.grip(-3.2, 3.2, 1.35, G[:3], G[1:]); h.ball(-4.2, 0, 1.75, G); h.bar(3.9, 5.0, 1.45, G, bow=1.1); h.ball(4.0, 0, 1.3, [J[1], J[2], J[4]]); return h


# ------------------------------------------------------------------------------------------------ those there is one of
def tooth(apart=0.0):
    """Old Stone's Tooth: a blade of stone, broken in four, that hangs together by the light between the pieces; `apart`: how far they fly from each other as it is swung, 1 at the most."""
    out = 1.9 * apart; h = Hand(39 + 3 * out, 14); C = h.C; cuts = ((13.2, .34), (21.6, -.42), (29.2, .36)); thin = 1 - .45 * apart; h.lay((h.A > 4) & (h.A < 33 + 3 * out) & (np.abs(C) < np.interp(h.A, (5, 33 + 3 * out), (3.4, 1.8)) * thin), MINT, own=np.where(np.abs(C) < 1.4 * thin, 3, 1), lit=True)
    for k in range(4):
        A = h.A - k * out; rough = .45 * np.sin(A * 1.9 + 2 * np.sign(C)) + .35 * np.sin(A * .83 + np.sign(C)); w = np.interp(A, (5, 8, 14, 22, 30, 36, 39), (3.4, 4.9, 4.7, 4.1, 3.3, 2.0, 0)) + rough * np.clip((39 - A) / 10, 0, 1); on = (A > 5) & (A < 39) & (np.abs(C) <= w); step = .5 * np.sin(A * .9)
        if k: on &= A > cuts[k - 1][0] + cuts[k - 1][1] * C + .98
        if k < 3: on &= A < cuts[k][0] + cuts[k][1] * C - .98
        chip = (np.abs(((A + 1.1 * C) / 6.3) % 1 - .5) < .07) & (np.abs(C) > 1.2); h.lay(on, STONE, nc=np.where(C > step, 1, -1) * np.where(w - np.abs(C) < 1.2, .88, .46), keen=np.where(w - np.abs(C) < 1.2, .9, 0), up=np.where(chip, -.9, 0) + np.where(np.sin(A * 2.3 + C * 1.7) > .93, .8, 0))
    A = h.A
    for k in (-1, 1): u = k * C - 1; h.lay((A > 2.2 - .20 * u) & (A < 5.6 - .50 * u) & (u > 0) & (u < 7.2), STONE, na=np.where(A > 3.9 - .35 * u, .60, -.60), nc=.25 * k, keen=.6)
    h.ball(4.2, 0, 1.9, MINT, own=1, lit=True); h.ball(4.2, 0, 1.1, MINT, own=3, lit=True); h.grip(-3.4, 2.4, 1.4, LEATHER, ramp("704232 98613e bd8a5c d8b080")); h.chunk(-4.6, 0, 2.0, STONE, 8); return h


def quill():
    """The Stranger's Quill: one long feather, bound in gold."""
    h = Hand(37); A, C = h.A, h.C; V = ramp("352a74 4c3e9a 6656c0 8270dc ae9ff6"); B = ramp("2a54b4 4a8af0 8cc6ff d6f2ff"); q = np.clip((A - 5) / 32, 0, 1); w = 4.7 * np.sin(np.pi * np.clip(q * .95 + .05, 0, 1) ** .60) ** .72; bow = 2.0 * np.sin(q * 2.2) - .5; c = C + bow
    line = (A + 1.35 * np.abs(c)) / 4.4; barb = line % 1; notch = (barb < .20) & (np.abs(c) > w * .62) & (np.floor(line) % 2 == 0); on = (A > 5) & (A < 37) & (np.abs(c) <= w) & ~notch
    h.lay(on, V, nc=np.sign(c) * (.30 + .5 * np.abs(c) / 4.7), up=np.where(barb < .22, -1.0, 0), keen=.5); tip = on & (A - .9 * np.abs(c) > 28.5); h.lay(tip, B, nc=np.sign(c) * .5); h.lay((A > 5) & (A < 34) & (np.abs(c) <= .80 - .013 * A), GOLD, own=3)
    h.grip(-3.2, 3.6, 1.35, ramp("6a1834 9c2a40 d0465a"), ramp("9c2a40 d0465a ee8a8c")); h.ball(-4.2, 0, 1.7, GOLD)
    for k in (-1, 1): h.ball(4.6, 2.6 * k, 1.45, GOLD, long=1.8); h.ball(6.2, 4.6 * k, 1.25, GOLD, long=2.0); h.ball(8.4, 5.2 * k, .8, GOLD, long=1.5)
    h.ball(4.5, 0, 1.6, ramp("8c1c3c d83c58 ff96a0")); return h


def gulper():
    """Gulper: a sword inside the jelly that swallowed it."""
    h = Hand(35); A, C = h.A, h.C; J = ramp("1b5c3e 2b8c44 48b04c 78d860 c8f6a0"); wob = .5 * np.sin(A * .62) + .3 * np.sin(A * 1.31 + 1); drip = np.zeros(A.shape)
    for at, far, broad in ((10.5, 3.2, 1.7), (17.5, 2.2, 1.5), (23.5, 3.0, 1.5)): drip = np.maximum(drip, far * np.clip(1 - ((A - at) / broad) ** 2, 0, 1) ** .6)
    w = np.where(C > 0, h.edge(35, 4.4, 8) + wob, h.edge(35, 4.2, 8) + wob * .6 + drip); on = (A > 5) & (A < 35) & (np.abs(C) <= w); v = np.abs(C) / np.maximum(w, .1)
    h.lay(on, J, nc=np.sign(C) * np.where(v > .74, .92, .45), na=np.clip((A - 29) / 6, 0, .6), keen=np.where(v > .74, .8, 0)); h.blade(5, 31, 1.9, ramp("3f6c6a 6b9a92 9cc4b4 d8f0e0"), taper=7, keen=.7, facet=.6)
    for a0, a1 in ((9, 14), (18, 20)): h.lay(on & (np.abs(C - 3.0) < .55) & (A > a0) & (A < a1), J, own=4)
    h.grip(-3.2, 3.4, 1.35, LEATHER[:3], LEATHER[1:]); h.ball(-4.2, 0, 1.75, GOLD); h.bar(4.2, 6.2, 1.5, GOLD, bow=1.7); h.ball(4.4, 0, 1.5, ramp("8c1c3c d83c58 ff96a0")); return h


def lamp():
    """The Warden's Lamp: four lit windows in a frame of iron."""
    h = Hand(35); A, C = h.A, h.C; I = ramp("3a3e56 5c627e 8a90aa bcc2d4 eceff6"); L = ramp("d8862a ffc24a ffe48c fff8d4"); h.blade(5, 35, 3.5, I, taper=7, power=.7, facet=.45)
    for k, a in enumerate((9.2, 15.4, 21.6, 27.4)): r = (2.25, 2.2, 2.1, 1.8)[k]; u, v = (A - a) / 2.35, C / r; d = np.maximum(np.abs(u), np.abs(v)) ** 4 * .5 + (u * u + v * v) * .5; h.lay(d <= 1, L, own=np.where(d < .16, 3, np.where(d < .55, 2, 1)), lit=True)
    h.grip(-3.2, 3.2, 1.35, ramp("6a3a24 9a5a2c c88440"), ramp("9a5a2c c88440 f0b464")); h.ball(-4.3, 0, 1.75, L, own=2, lit=True); h.ball(-4.3, 0, .8, L, own=3, lit=True); h.bar(4.0, 5.2, 1.5, I, bow=.6, ends=.7)
    for k in (-1, 1): h.ball(3.6, 5.3 * k, 1.7, I); h.lay((np.hypot(A - 3.6, C - 5.3 * k) < .6), I, own=0)
    return h


def geode():
    """The Geode Heart: one great crystal, small ones about its foot."""
    h = Hand(37); A, C = h.A, h.C; V = ramp("4a2896 6e3ec0 9464e2 bd92f8 f0e2ff"); R = ramp("4a3c60 74648c a294b6 cdc2dc"); w = np.minimum(3.6 + .014 * A, np.maximum(0, (37 - A) * .50)); on = (A > 6) & (A < 37) & (np.abs(C) <= w); end = (37 - A) * .50 < 3.6 + .014 * A
    side = np.where(C > 1.3, 1, np.where(C < -1.2, -1, 0)); h.lay(on, V, nc=side * .62 + .06, na=np.where(end, .40, 0), up=np.where(side == 0, .15, 0)); h.lay(on & ((np.abs(C - 1.3) < .45) | (np.abs(C + 1.2) < .35)) & ~end, V, nc=np.where(C > 0, .5, -.2), up=.9)
    h.lay(on & (np.abs(C - 2.5) < .5) & (((A > 11) & (A < 17)) | ((A > 20) & (A < 22))), V, own=4, lit=True)
    # Its guard: a crystal to each side, a light face and a dark one, and a glint at its point.
    B = ramp("17508c 2484c8 4cb8ec 9ce6fc f0fdff")
    for q in (-1, 1):
        lean = 1.02 * q; u, v = (A - 4.6) * math.cos(lean) + (C - 1.6 * q) * math.sin(lean), -(A - 4.6) * math.sin(lean) + (C - 1.6 * q) * math.cos(lean); inn = (u > -1) & (u < 8.6) & (np.abs(v) <= np.minimum(2.0, (8.6 - u) * .75)); f = np.where(v > .1, .75, -.75)
        h.lay(inn, B, nc=f * math.cos(lean), na=-f * math.sin(lean), keen=.5, up=.1); h.lay(inn & (u > 5.9) & (np.abs(v) < .7), B, own=4, lit=True)
    h.chunk(4.4, 0, 3.2, R, 4, .74); h.ball(4.8, 0, 1.4, ramp("c83c96 ff8cd0 ffe0f4"), own=1, lit=True); h.ball(5.0, .2, .6, ramp("c83c96 ff8cd0 ffe0f4"), own=2, lit=True); h.grip(-3.4, 2.2, 1.35, ramp("33285a 4c3f7c 6c5ea0"), ramp("4c3f7c 6c5ea0 9488c0")); h.ball(-4.4, 0, 1.7, B[:4]); return h


def star():
    """Starfall: a night sky, edged with light, a moon for its guard."""
    h = Hand(37); A, C = h.A, h.C; N = ramp("1c1e5c 26348a 3454c0 5080ea 8ab4fa"); E_ = ramp("6c7ac0 a2b2ea dce6ff ffffff"); w = h.edge(37, 3.5, 9, .66); on = (A > 5) & (A < 37) & (np.abs(C) <= w); rim = w - np.abs(C) < .95
    h.lay(on, N, nc=np.where(C > 0, 1, -1) * .35, up=np.clip((A - 13) / 15, -.8, 1.0)); h.lay(on & rim, E_, nc=np.sign(C) * .8, keen=.6)
    for a, c in ((11.5, .9), (15.5, -1.2), (25.5, -.7), (30, .5)): h.lay(np.maximum(np.abs(A - a), np.abs(C - c)) < .55, E_, own=3, lit=True)
    h.lay((np.abs(A - 20.5) < 1.5) & (np.abs(C - .5) < .5) | (np.abs(C - .5) < 1.5) & (np.abs(A - 20.5) < .5), E_, own=3, lit=True); h.grip(-3.2, 2.4, 1.35, ramp("26348a 3454c0 5080ea"), ramp("3454c0 5080ea 8ab4fa"))
    d1, d2 = np.hypot(A - 7.6, C), np.hypot(A - 10.0, C); h.lay((d1 <= 6.2) & (d2 >= 5.9) & (A < 11.5), ramp("7480c0 aab6e8 dfe6ff ffffff"), na=np.where(d1 > 4.9, -.5, .3), nc=C / 7.5, keen=.4); h.ball(3.4, 0, 1.75, GOLD); h.ball(3.5, 0, .9, GOLD, own=4, lit=True); h.ball(-4.4, 0, 1.75, GOLD); return h


def petal():
    """Petalfall: a branch in flower, and a blade as thin as a petal."""
    h = Hand(37); A, C = h.A, h.C; P = ramp("c4588e e98cb2 fbb4cc ffd4e0 fff6f8"); W = ramp("402632 5e3c40 845c4e a88068"); F = ramp("a83a74 dc5f98 f58ab6 ffb8d2 ffe4ee"); c = C - .0045 * (A - 6) ** 2 + 1.6; w = 2.7 * np.clip((37 - A) / 14, 0, 1) ** .75; on = (A > 5) & (A < 37) & (np.abs(c) <= w); near = w - np.abs(c) < .9
    h.lay(on, P, nc=np.where(c > .2, 1, -1) * np.where(near, .90, .45), keen=np.where(near, 1, 0)); twig = np.abs(C - 3.0 - .6 * np.sin(A * .45) + .012 * A) < .8; h.lay((A > 3) & (A < 26) & twig, W, nc=(C - 3.0) / 1.2); h.grip(-3.6, 5, 1.35, W[:3], W[1:], 3.2); h.ball(-4.4, 0, 1.6, W)
    for a, q, r in ((26.0, 3.0, 1.9), (18.6, 3.9, 2.7), (11.4, 3.2, 2.9), (8.0, -3.3, 2.5), (5.8, .4, 3.0)):
        ang = np.arctan2(C - q, A - a); d = np.hypot(A - a, C - q) / (r * (.80 + .24 * np.abs(np.cos(2.5 * ang + a)))); h.lay(d <= 1, F, na=(A - a) / r * .62, nc=(C - q) / r * .62, up=np.where(d > .80, -.7, .2)); h.ball(a, q, max(.75, r * .32), ramp("e8962a ffd05c"), own=1)
    return h


def honey():
    """Honeysting: a bee, and its sting is what one is hit with."""
    h = Hand(36, 15); A, C = h.A, h.C; H_ = ramp("9a5418 c87a1e eaa02e ffca5c fff2b8"); D = ramp("43292a 63403a 8a6044"); W = ramp("7fa8da aed2f2 d8f0ff ffffff"); w = np.where(A > 15, 3.1 * np.clip((36 - A) / 21, 0, 1) ** .78, 0); on = (A > 14) & (A < 36) & (np.abs(C) <= w); near = w - np.abs(C) < .9
    h.lay(on, H_, nc=np.sign(C) * np.where(near, .85, .30), keen=np.where(near, .8, 0), lit=A > 30)
    for k in (-1, 1):
        t = k * .92; u, v = (A - 8.0) * math.cos(t) + (C - 1.6 * k) * math.sin(t), -(A - 8.0) * math.sin(t) + (C - 1.6 * k) * math.cos(t); d = ((u - 5.2) / 5.4) ** 2 + (v / 2.9) ** 2; h.lay(d <= 1, W, nc=v / 5, up=np.where(d > .60, -.8, .4)); h.lay((d <= .7) & (np.abs(v - .2 * u + 1) < .38), W, own=0)
    r = 3.9 * np.sqrt(np.clip(1 - ((A - 11.2) / 6.4) ** 2, 0, 1)); on = (np.abs(C) <= r) & (A > 4); z = A - .035 * C * C; h.lay(on, H_, nc=C / 4.4, na=(A - 11.2) / 12, keen=.4); h.lay(on & (((z > 8.2) & (z < 10.0)) | ((z > 12.4) & (z < 14.2))), D, nc=C / 4.4)
    h.ball(4.8, 0, 2.3, ramp("a86a2c d89a48 fcd488 fff0c0")); h.grip(-3.4, 2.8, 1.3, D); h.ball(-4.4, 0, 1.7, H_); return h


def rail():
    """The Railcutter: a length of track that runs to a point, and the lamp off a cart. Two rails that shine, and sleepers far enough apart that one sees between them, however it is turned."""
    h = Hand(38); A, C = h.A, h.C; S = ramp("6a7090 9098b4 bcc2d8 e4e8f4 ffffff"); W = ramp("4a2c22 8a5838 b4825a d8a676"); L = ramp("e8962a ffcc54 fff0b0 fffdf0"); far = np.where(A < 26, 4.9, 4.9 * np.sqrt(np.clip(1 - ((A - 26) / 12.0) ** 2, 0, 1))); on = (A > 6) & (A < 38) & (np.abs(C) <= far); lie = ((A - 7.6) / 5.0) % 1
    h.lay(on, W, own=0); h.lay(on & (lie < .56), W, na=np.where(lie < .22, -.40, .22), nc=C / 9, up=.2); edge = far - np.abs(C); steel = on & ((edge < 2.1) | (A > 35)); lean = np.clip((A - 26) / 12, 0, .9); h.lay(steel, S, nc=np.sign(C) * np.where(edge < 1.15, .72, .10) * (1 - .4 * lean), na=lean * .6, keen=np.where(edge < 1.15, .8, 0), up=.35)
    h.grip(-3.4, 2.2, 1.35, LEATHER[:3], LEATHER[1:]); h.ball(-4.4, 0, 1.8, S); h.bar(3.0, 6.6, 1.4, S, bow=-.8, ends=.8); h.ball(4.8, 0, 2.9, S); h.ball(4.8, 0, 2.1, L, own=1, lit=True); h.ball(4.8, 0, 1.4, L, own=2, lit=True); h.ball(4.8, 0, .65, L, own=3, lit=True); return h


def bone():
    """Whalebone: a backbone on a blue cord. The longest there is."""
    h = Hand(44, 15); A, C = h.A, h.C; B = ramp("8c7c80 b9a9a2 dccfbc f3ebda fffdf5"); K = ramp("24569c 4696dc 9cdcfa e6faff"); h.lay((A > 4) & (A < 41) & (np.abs(C) < 1.1), K, own=np.where(np.abs(C) < .55, 2, 1), lit=True)
    for k in range(6, -1, -1):
        a = 9.6 + 5.0 * k; far = 7.6 - .74 * k; big = 1 - .066 * k
        for q in (-1, 1): u = q * C; t = 1.75 * big * np.clip(1.12 - u / far * .80, 0, 1); m = a - 1.0 + .60 * u; h.lay((u > .8) & (u < far) & (np.abs(A - m) < t), B, na=np.where(A > m + .3, .55, -.40), nc=.24 * q, keen=.4, up=.45)
        h.ball(a - .2, 0, 3.0 * big, B, long=1.95 * big + .2, up=.35)
    h.ball(42.0, 0, 1.4, B, long=2.2); h.grip(-3.4, 2.4, 1.35, ramp("5a3a2a 86583a b08050"), ramp("86583a b08050 d8b080")); h.ball(-4.6, 0, 2.0, B); h.bar(4.0, 6.6, 1.8, B, bow=.9, ends=.8); h.ball(4.0, 0, 1.5, K, own=2, lit=True); return h


def ember(t=0, N=8):
    """The Fifth Ember: it burns. The flames that stand up from it are laid over it in the stroke itself."""
    h = Hand(36); A, C = h.A, h.C; F = ramp("c43420 ee621e ffa034 ffd866 fff8d2"); I = ramp("382a34 57424c 80646a ac908c"); q = 2 * math.pi * t / N; m = 1.0 * np.sin(A * .34 - q) * np.clip((A - 7) / 12, 0, 1); w = 3.6 * np.clip((36 - A) / 13, 0, 1) ** .7 * np.clip((A - 3) / 4, 0, 1) ** .5
    lick = np.zeros(A.shape)
    for j in range(5): at = 8 + (6.2 * j + 31 * (t / N) * .2 * 5) % 31; side = 1 if j % 2 else -1; lick = np.maximum(lick, np.where(side * C > 0, 1.9 * np.clip(1 - np.abs(A - at - .5 * (np.abs(C) - 2)) / 2.4, 0, 1), 0))
    w = w + lick * np.clip((34 - A) / 6, 0, 1); d = np.abs(C - m) / np.maximum(w, .2) + .10 * np.sin(A * .8 - 2 * q); on = (A > 5) & (A < 36) & (d <= 1); h.lay(on, F, own=np.where(d < .30, 4, np.where(d < .56, 3, np.where(d < .82, 2, 1))), lit=True)
    h.grip(-3.2, 3.0, 1.35, I, ramp("8c3a24 c85a2a f08a3a")); h.ball(-4.4, 0, 1.75, I); h.bar(4.0, 5.6, 1.6, I, bow=-1.0, ends=.7)
    for k in (-1, 1): h.ball(6.4, 5.2 * k, 1.0, I, long=2.6)
    h.ball(4.2, 0, 1.4, F, own=2, lit=True); h.ball(4.3, .2, .7, F, own=4, lit=True); return h


def tide(t=0, N=12):
    """Tidecutter: waves that roll along it and break at its point."""
    h = Hand(37); A, C = h.A, h.C; T = ramp("155f70 1f8896 3cb4b2 7edccb c8f8e8"); W = ramp("9ee8dc dcfcf4 ffffff"); G = ramp("1f7c86 4ab8b0 9ae8d4 e6fff6"); p = ((A - 5) / 9.5 - t / N) % 1; top = 2.9 + 2.6 * np.where(p < .72, (p / .72) ** 1.5, np.clip((1 - p) / .28, 0, 1) ** .8); narrow = np.clip((37 - A) / 9, 0, 1) ** .65; up = top * narrow; low = (3.3 + .35 * np.sin(A * .7 + 6.28 * t / N)) * narrow
    on = (A > 5) & (A < 37) & (C <= up) & (C >= -low); h.lay(on, T, nc=np.where(C > .4, .5, -.45), up=.35 * np.sin(A * .8 - 6.28 * t / N * 2 + C)); foam = on & (up - C < .8 + 1.0 * np.clip(p - .35, 0, 1) * 1.6) & (C > 0); h.lay(foam, W, own=np.where(up - C < .9, 2, 1), lit=True); h.lay(on & (np.abs(C + .6 - .5 * np.sin(A * .55 - 6.28 * t / N)) < .42) & (((A * .5 - 8 * t / N) % 4) < 2.4), T, own=3)
    h.lay(on & (A > 32.5) & (np.sin(A * 3.1 + C * 2.3 + t * 1.7) > .1), W, own=2, lit=True)
    for j in range(3): a = 31 + 2.4 * j + 1.6 * math.sin(6.28 * (t / N + j * .33)); c = (3.4, 4.6, 2.8)[j] * (1 if j != 1 else -.8) * (.7 + .3 * math.cos(6.28 * (t / N + j * .33))); h.lay(np.maximum(np.abs(A - a), np.abs(C - c)) < .55, W, own=1, lit=True)
    h.grip(-3.2, 2.6, 1.35, ramp("8a4a22 bc7a34 e6ac5a"), ramp("bc7a34 e6ac5a ffd894")); h.ball(-4.4, 0, 1.8, ramp("9a8ac0 cfc4ec fbf6ff"))
    for k in (-1, 1): d = np.hypot(A - 5.0, C - 4.0 * k); h.lay((d < 2.7) & (d > 1.15), G, na=(A - 5.0) / 3, nc=(C - 4.0 * k) / 3, keen=.5); h.lay((np.abs(A - 3.2) < 1.2) & (k * C > 0) & (k * C < 3.4), G, na=(A - 3.2) / 1.5)
    h.ball(4.0, 0, 1.5, ramp("9a8ac0 cfc4ec fbf6ff"), own=2); return h


# How long those anybody can make are, from the hand; and how much shorter than they are drawn here the others are held: most of them a good deal shorter than they were (the owner: "a tad smaller").
LONG = dict(wood=21, stone=22, copper=23, bronze=23.5, iron=24.5, steel=25.5)
SIZE = dict(tooth=.89, quill=.92, gulper=.93, lamp=.94, ember=.93, geode=.92, star=.92, tide=.92, petal=.92, honey=.91, rail=.94, bone=.92)
FRAMES = dict(tooth=(0.0, 0.55, 1.0), ember=tuple(range(8)), tide=tuple(range(12)))          # those that are more than one picture
MAKERS = dict(tooth=tooth, quill=quill, gulper=gulper, lamp=lamp, ember=ember, geode=geode, star=star, tide=tide, petal=petal, honey=honey, rail=rail, bone=bone)


def made(name, frame=0):
    """One of them, at its size, and in one of its pictures."""
    if name in LONG: return common(name, LONG[name])
    if name in NETS: return NETS[name]()
    h = MAKERS[name](FRAMES[name][frame]) if name in FRAMES else MAKERS[name](); h.size = SIZE[name]; return h


ALL = {**{k: (lambda k=k: made(k)) for k in (*LONG, *MAKERS)}}

# ------------------------------------------------------------------------------------------------ and two nets, which go the same way (decision 0270)
def net(silk=False):
    """A pole, a hoop at its end, and the bag of mesh behind it, which hangs to one side."""
    long = 30 if silk else 26; r = 6.6 if silk else 5.2; h = Hand(long); A, C = h.A, h.C; P = ramp("6a4630 8a6040 b08458 d4ac78" if not silk else "8a6238 b48a4e d8b270 f0d69c"); H = ramp("7a4c1a ae7224 dc9c38 f6c864 fff0b4" if not silk else "5a8078 84aea4 b4dacb dcf4e6 ffffff"); M = ramp("7c8496 b2bac8 dde4ec ffffff")
    a0 = long - r; q = C + .0; cell = (np.floor((A + q) / 1.45) + np.floor((A - q) / 1.45)) % 2 < 1; reach = np.clip((A - (a0 - 9.5)) / 9.5, 0, 1); bag = (A > a0 - 9.5) & (A < a0 + r * .7) & (C > 0) & (C < 1.2 + (r + 1.2) * reach ** .8)
    h.lay(bag, M, own=np.where(cell, 2, 1)); d = np.hypot(A - a0, C); h.lay(d < r, M, own=np.where(cell, 3, 1)); h.rod(-4.5, a0 - r + .6, 1.0, P); u = (d - r) / 1.05; h.lay(np.abs(u) <= 1, H, na=(A - a0) / np.maximum(d, .1) * u * .9, nc=C / np.maximum(d, .1) * u * .9, up=.25); h.ball(a0 - r, 0, 1.45, H); return h


NETS = dict(net=lambda: net(), silknet=lambda: net(True))

# ------------------------------------------------------------------------------------------------ as the game keeps them
LETTERS = [chr(c) for c in range(33, 127) if chr(c) not in '.";\\']
FINE = 3                                                                  # places to a pixel, each way, in what is written out


def written(h, back=8):
    """(how long it is, how far back and to which side its map reaches, its ramps, its faces, its rows): a letter to a place, a face to a letter. A row runs along it; there are as many as it is broad. `back`: how far behind the hand it is written, in pixels."""
    long = h.long * h.size; a = (np.arange(int((long + 1 + back) * FINE)) + .5) / FINE - back; c = (np.arange(2 * h.wide * FINE) + .5) / FINE - h.wide; A, C = np.meshgrid(a, c, indexing="ij"); i = np.clip(np.floor((np.where(A > 4, 4 + (A - 4) / (h.size * h.long - 4) * (h.long - 4), A) + h.back) * Q).astype(int), 0, h.of.shape[0] - 1); j = np.clip(np.floor((C + h.wide) * Q).astype(int), 0, h.of.shape[1] - 1)
    of, own, lit = h.of[i, j], h.own[i, j], h.lit[i, j]; raw = [np.asarray(v[i, j], float) for v in (h.na, h.nc, h.up, h.keen)]; step = .10
    while True:
        q = [np.round(v / s_).astype(int) for v, s_ in zip(raw, (step, step, max(.15, step), max(.2, step)))]; q = [np.where(own >= 0, 0, v) for v in q]; keys = np.stack([of, *q, own, lit.astype(int)], -1).reshape(-1, 7); on = keys[:, 0] >= 0; faces, at, many = np.unique(keys[on], axis=0, return_inverse=True, return_counts=True)
        if len(faces) <= len(LETTERS): break
        step *= 1.25
    text = np.full(len(keys), "."); text[on] = np.array(LETTERS)[at.reshape(-1)]; text = text.reshape(of.shape); full = (text != ".").any(1).nonzero()[0]; side = (text != ".").any(0).nonzero()[0]; rows = ["".join(text[full[0]:full[-1] + 1, k]) for k in range(side[0], side[-1] + 1)]
    said = ["%s %d %d %d %d %d %d %d" % (LETTERS[k], f[0], round(f[1] * step * 100), round(f[2] * step * 100), round(f[3] * max(.15, step) * 100), round(f[4] * max(.2, step) * 100), f[5], f[6]) for k, f in enumerate(faces)]
    return long, full[0] - back * FINE, side[0] - h.wide * FINE, [" ".join("%02x%02x%02x" % c_ for c_ in r) for r in h.ramps], ";".join(said), rows
