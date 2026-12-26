# The eight flowers of Agnete's green book (decision 0158; milestone 22): shybell, nightlamp, emberwort, skypad, queen's petal, crab-thrift, echo lilies and rockheart. Each is grown as the plants are (plants.py): every leaf and petal
# is one in three directions, folded along its middle, seen from high up with the light from the upper left, and drawn in seven tones; and each can do what makes it what it is, from shut to open. The same flower a good deal larger
# is what lies pressed in the book.
#
#   python3 -W ignore tools/mockups/greenbook.py sheet.png     all of them in all their states, at four times their size

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import h, ramp  # noqa: E402
from plants import EYE, GREENS, L, Grown, SUN  # noqa: E402

PAL = dict(
    fresh=GREENS["fresh"], wood=GREENS["wood"], deep=GREENS["deep"], blue=GREENS["blue"], sun=SUN,
    bell=ramp("#4a5a98", "#6a80c0", "#92aade", "#b8cef0", "#d8e8fa", "#f0f8fe", "#ffffff"), stem=ramp("#1f3a24", "#2f5c2c", "#4a8232", "#6fa838", "#98c842", "#c2e054", "#eaf47e"),
    night=ramp("#262a5e", "#343c80", "#4854a4", "#6474c4", "#8c9ce0", "#b8c4f0", "#e0e8fa"), glow=ramp("#2c70a4", "#3c98c8", "#58c0e0", "#86e0ee", "#b8f2f6", "#defcfa", "#ffffff"),
    coal=ramp("#30262a", "#41333a", "#56464a", "#6f5e5e", "#8e7c78", "#b0a096", "#d0c4b8"), flame=ramp("#8e2a1a", "#c43e1c", "#ec6822", "#fc962e", "#ffc24a", "#ffe684", "#fffbd8"),
    sky=ramp("#5c7cba", "#7ea0d4", "#a4c4e8", "#c8e0f4", "#e4f2fa", "#f8fdff", "#ffffff"), pad=ramp("#1e4a44", "#2a6854", "#3e885c", "#5ea664", "#88c274", "#b4da8c", "#def0b8"), padunder=ramp("#4a2a44", "#6c3a56", "#8e4e66", "#b06a78", "#cc8c8e", "#e4b2a8", "#f6d8c8"),
    queen=ramp("#7c2050", "#aa2c68", "#d64a82", "#f0769e", "#fca6be", "#ffd2de", "#fff4f6"), thrift=ramp("#8c3c7c", "#b65498", "#da76b2", "#f09ec8", "#fac4de", "#fee4f0", "#fffafc"),
    ruby=ramp("#641630", "#941e38", "#c62e46", "#ea505c", "#fa847c", "#ffc0ac", "#fff2e6"), rock=ramp("#34303e", "#4a4656", "#646072", "#827e90", "#a4a0ae", "#c8c6d0", "#eae8ec"),
    rose=ramp("#8a2c4e", "#b83e62", "#de5c7a", "#f48698", "#fdb2b8", "#ffd8d8", "#fff4f0"), amber=ramp("#8a4a1e", "#b8681e", "#e08e28", "#f8b63e", "#ffd666", "#ffec9c", "#fffce0"),
    mint=ramp("#1e5a5a", "#2c7e74", "#42a68a", "#68c8a0", "#98e2b8", "#c8f4d4", "#effeee"), violet=ramp("#4a2a80", "#6440a8", "#8560cc", "#a888e4", "#c8b0f2", "#e4d6fa", "#f8f2ff"),
)


class Bloom(Grown):
    """A flower: petals whose tone may go from their root to their tip."""
    def petal(self, way, long, wide, rise, fall, root=(0, 0, 0), shape="oval", fold=0.35, pal=0, light=0.0, along=0.0, rib=0.0, inner=0.0, bias=0.0, turn=0.9, lit=1.0):
        n = int(long * 3) + 6; u = np.linspace(0, 1, n); a = rise + (fall - rise) * u ** turn; d = long / n; r, z = np.cumsum(np.cos(a)) * d, np.cumsum(np.sin(a)) * d; c, s = math.cos(way), math.sin(way)
        mid = np.stack([root[0] + r * c, root[1] + r * s, root[2] + z], 1); T = np.stack([np.cos(a) * c, np.cos(a) * s, np.sin(a)], 1); S = np.array([-s, c, 0.0]); N = np.cross(T, np.broadcast_to(S, T.shape)); N *= np.where((N @ EYE) < 0, -1, 1)[:, None]
        w = {"oval": np.sin(np.pi * np.clip(u * 0.94 + 0.05, 0, 1)) ** 0.75, "blade": (1 - u) ** 0.7 * np.clip(u * 9 + 0.5, 0, 1), "spear": np.clip(0.5 + u * 1.5, 0, 1) * (1 - u ** 2.4) ** 0.9, "bell": np.clip(0.62 + 0.5 * u, 0, 1) * (1 - u ** 7) ** 0.6,
             "spoon": np.clip(0.3 + 0.9 * u ** 1.4, 0, 1) * (1 - u ** 5) ** 0.6, "drop": np.sin(np.pi * np.clip(u, 0, 1) ** 1.5) ** 0.8}[shape] * wide / 2
        q = np.linspace(-1, 1, max(5, int(wide * 3))); P = mid[:, None] + S[None, None] * (w[:, None] * q[None])[..., None] + N[:, None] * (fold * np.abs(q)[None] * w[:, None])[..., None]; side = np.where(q < 0, 1, -1); m = N[:, None] + S[None, None] * (fold * side)[None, :, None]
        m = np.broadcast_to(m, P.shape) / (np.linalg.norm(m, axis=-1, keepdims=True) + 1e-9); t = 1.5 + 3.6 * np.clip(m @ L, -0.2, 1) * lit + light + along * u[:, None]
        if rib: t = np.where(np.abs(q)[None] * w[:, None] < 0.5, t + rib, t)
        if inner: t = t - 1.6 * np.clip(1 - np.hypot(P[..., 0] - root[0], P[..., 1] - root[1]) / inner, 0, 1)
        self.add(P, t, pal, bias)

    def stalk(self, points, r, pal, light=0.0):
        """A stem through some places."""
        p = np.asarray(points, float); out = []
        for k in range(len(p) - 1):
            for q in np.linspace(0, 1, max(2, int(np.linalg.norm(p[k + 1] - p[k]) * 2)), endpoint=False): out.append(p[k] + (p[k + 1] - p[k]) * q)
        out.append(p[-1]); self.n += 1; n0 = self.n
        for x, y, z in out: self.ball(x, y, z, r, pal, light); self.n = n0


def bend(a, b, c, n=9):
    a, b, c = (np.asarray(q, float) for q in (a, b, c)); return [(1 - t) ** 2 * a + 2 * t * (1 - t) * b + t * t * c for t in np.linspace(0, 1, n)]


def mix(a, b, t): return a + (b - a) * t


# ------------------------------------------------------------------------------------------------------------ the eight
def shybell(open=1.0, sway=0.0, big=1.0):
    """Two white bells on an arched stem out of a few broad leaves; shy: the bells draw in, the stem goes down among the leaves, and they fold over it like hands."""
    g = Bloom(int(48 * big), int(52 * big), int(10 * big)); o = open; b = big
    for k, (way, long) in enumerate(((0.25, 11), (1.25, 10), (2.4, 11), (3.5, 10.5), (4.5, 9), (5.5, 10))):
        g.petal(way, long * b, 5.0 * b, mix(1.30, 0.75, o), mix(2.35, -0.5, o), shape="oval", fold=0.5, pal=0, light=mix(0.0, -0.7, o) + 0.3 * math.sin(k * 2.1), rib=0.5, inner=5 * b * o, turn=0.8)
    if o > 0.12:
        up = mix(4, 30, (o - 0.12) / 0.88) * b; lean = sway * 1.5 * b; top = (-2.0 * b * o + lean * 0.6, 0, up); tip = (9.5 * o * b + lean, 1.5 * b, up - 3.0 * o * b); mid = (3.8 * b * o + lean * 0.8, 0.6, up + 5.0 * o * b)
        g.stalk(bend((0, 0, 1), (-2.5 * b * o, 0, up * 0.6), top) + bend(top, mid, tip), 0.75 * b, 0, 0.3)
        for x, y, z, size in ((tip[0], tip[1], tip[2], 1.0), (top[0] - 1.2 * b * o, 0.4 * b, top[2] - 0.5 * b, 0.86)):
            s = size * (0.42 + 0.58 * o) * b; g.stalk([(x, y, z), (x + 0.4 * b, y + 0.3, z - 2.0 * b * o)], 0.55 * b, 0, 0.2); z -= 2.0 * b * o; x += 0.4 * b + sway * 0.7 * b; g.ball(x, y, z - 0.6 * s, 1.5 * s, 0, 0.3)
            for q in range(6):                                                                                       # its far side is in its own shade: one looks a little into it
                a = q * math.pi / 3 + 0.52; near = math.sin(a) > 0.1; g.petal(a, 9.6 * s, 5.4 * s, -1.02, mix(-1.7, -0.75, o), (x, y, z), "bell", 0.12, 1, (0.25 if math.cos(a) < 0.1 else -0.9) if near else -2.6, along=1.0, bias=0 if near else -3)
            if o > 0.5: g.ball(x + sway * 1.2 * b, y + 1.0 * b, z - 8.6 * s, 1.15 * b, 2, 1.6)
    return g.sheet(PAL["stem"], PAL["bell"], PAL["sun"])


def nightlamp(open=1.0, beat=0.0, big=1.0):
    """A heavy bud, dark as the pond; where no other light is, it opens, and has a lamp in it."""
    g = Bloom(int(50 * big), int(46 * big), int(14 * big)); o = open; b = big
    for k in range(5): g.petal(k * 1.257 + 0.5, 12 * b, 5.8 * b, 0.55, -0.5, shape="oval", fold=0.4, pal=0, light=-1.0 + 0.2 * (k % 2), rib=0.6, inner=6 * b)
    z = 5 * b; g.stalk([(0, 0, 0), (0, 0, z)], 1.4 * b, 0, -0.2)
    for ring, (n, long, wide, r0, f0, r1, f1, light, pal) in enumerate(((7, 14.0, 6.6, 0.90, 2.45, 0.42, 0.02, -1.5, 1), (7, 12.5, 5.6, 1.05, 2.30, 0.85, 0.52, -0.5, 1), (6, 10.5, 4.6, 1.25, 2.1, 1.10, 0.95, 0.2 + 0.6 * beat, 2))):
        for k in range(n): g.petal((k + 0.5 * (ring % 2)) * 2 * math.pi / n + 0.2, long * b, wide * b, mix(r0, r1, o), mix(f0, f1, o), (0, 0, z), "oval", 0.35, pal, light + ((0.8 if ring == 1 else 0.7) * o if ring else 0.3 * (1 - o)), along=mix(0.2, -0.8 if ring == 2 else 1.4, o), rib=0.5 if ring < 2 else 0, turn=0.8)
    if o > 0.4:
        for k in range(5): a = k * 1.257; g.stalk(bend((0, 0, z + 2 * b), (1.2 * math.cos(a) * b, 1.2 * math.sin(a) * b, z + 6 * b), (3.2 * math.cos(a) * b, 2.6 * math.sin(a) * b, z + (8 + beat) * b * o)), 0.4 * b, 2, 2.0); g.ball(3.2 * math.cos(a) * b, 2.6 * math.sin(a) * b, z + (8 + beat) * b * o, 0.95 * b, 3, 2.2)
        g.ball(0, 0, z + 3.5 * b, 2.3 * b * o, 2, 2.4 + beat)
    return g.sheet(PAL["blue"], PAL["night"], PAL["glow"], PAL["sun"])


def emberwort(open=1.0, heat=1.0, flick=0, big=1.0):
    """A bud of cinder, black and curled; held to a flame its seams begin to glow, and it opens in tongues."""
    g = Bloom(int(46 * big), int(50 * big), int(12 * big)); o = open; b = big; lit = min(1.0, max(0.0, (o - 0.15) / 0.35))
    for k in range(6): g.petal(k * 1.047 + 0.3, 10 * b, 4.0 * b, 0.55, -0.9 + 0.5 * h(k, 3), shape="spear", fold=0.6, pal=0, light=-0.5, along=0.5, inner=4 * b)
    z = 3 * b
    for k in range(7):
        a = k * 2 * math.pi / 7 + 0.25; wob = 0.16 * math.sin(flick * 2.1 + k * 2.6) * lit
        if lit < 0.5: g.petal(a, 14.5 * b, 6.4 * b, mix(0.78, 0.7, o), mix(2.75, 1.4, o), (0, 0, z), "oval", 0.55, 0, 0.1 - 0.4 * (k % 2), along=0.9, turn=0.75)
        else: g.petal(a, (13 + 1.6 * h(k, 1)) * b, 5.4 * b, 0.62, 0.55 + wob, (0, 0, z), "spear", 0.5, 1, 0.1, along=-1.7, rib=1.3, turn=0.8)
    if lit >= 0.5:
        for k in range(6):
            a = k * 1.047 + 0.7; wob = 0.20 * math.sin(flick * 2.6 + k * 1.9); g.petal(a, (12.5 + 1.5 * math.sin(flick * 1.7 + k)) * b * (0.5 + 0.5 * o), 4.2 * b, 1.12, 1.16 + wob, (0, 0, z + b), "spear", 0.35, 1, 1.4, along=-1.3, rib=0.9, bias=1.0)
        g.ball(0, 0, z + 4.5 * b, 2.8 * b * o, 1, 2.8)
        for k in range(4): a = k * 1.571 + 0.3 + flick; g.ball(2.4 * math.cos(a) * b, 2.0 * math.sin(a) * b, z + (8 + 2 * math.sin(flick * 2 + k)) * b * o, 0.8 * b, 1, 3.0)
    elif heat > 0.1:                                                                                                 # the seams glow before it opens
        for k in range(7):
            a = (k + 0.5) * 2 * math.pi / 7 + 0.25; r = mix(5.0, 7.0, o); g.stalk(bend((2.0 * math.cos(a) * b, 1.8 * math.sin(a) * b, z + 1.5 * b), (r * 1.25 * math.cos(a) * b, r * 1.2 * math.sin(a) * b, z + 5.5 * b), (0.6 * math.cos(a) * b, 0.6 * math.sin(a) * b, z + 13 * b)), 0.55 * b, 1, -1.4 + 4.0 * heat)
    return g.sheet(PAL["coal"], PAL["flame"])


def skypad(sway=0.0, big=1.0, open=1.0):
    """A star of the sky on its round leaf, out on the water."""
    g = Bloom(int(52 * big), int(46 * big), int(18 * big)); b = big; n = int(22 * b); r = 12.0 * b
    for part, (cut, light) in enumerate(((0.0, 0.0),)):
        xs = np.linspace(-1, 1, n * 3); X, Y = np.meshgrid(xs, xs); R = np.hypot(X, Y); A = np.arctan2(Y, X); notch = np.abs(np.mod(A - 0.7 + math.pi, 2 * math.pi) - math.pi) < 0.22 * (R > 0.25); on = (R < 1 + 0.03 * np.sin(A * 9)) & ~notch
        rim = R > 0.88; vein = np.abs(np.mod(A * 9 / (2 * math.pi), 1) - 0.5) < 0.10 / (R + 0.3); t = 3.0 - 1.1 * (X * 0.6 + Y * 0.6) + np.where(vein, 0.9, 0) - np.where(R < 0.3, 1.2, 0); pts = np.stack([X[on] * r, Y[on] * r * 0.82, np.full(on.sum(), 0.4) + np.where(rim[on], 0.9, 0)], 1)
        g.add(pts[~rim[on]], t[on][~rim[on]], 0); g.add(pts[rim[on]], t[on][rim[on]] + 0.5, 1)
    z = 2.0 * b; c = (sway * 0.8, -1 * b, z)
    for ring, (m, long, wide, rise, fall, light) in enumerate(((9, 11.5, 3.9, 0.42, 0.22, -0.7), (8, 10.0, 3.6, 0.85, 0.65, 0.1), (6, 7.6, 3.0, 1.2, 1.12, 0.7))):
        for k in range(m): g.petal((k + 0.5 * (ring % 2)) * 2 * math.pi / m, long * b, wide * b, mix(1.4, rise, open), mix(1.6, fall, open), c, "spear", 0.45, 2, light, along=0.7, inner=3.5 * b if ring == 0 else 0)
    for k in range(7): a = k * 0.898; g.ball(c[0] + 1.6 * math.cos(a) * b, c[1] + 1.4 * math.sin(a) * b, z + 4.4 * b, 0.8 * b, 3, 1.4)
    g.ball(c[0], c[1], z + 5.0 * b, 1.1 * b, 3, 2.2)
    return g.sheet(PAL["pad"], PAL["padunder"], PAL["sky"], PAL["sun"])


def queens_petal(tilt=0.0, big=1.0, stand=1.0):
    """One great petal, hollow like a hand, dark at its root and nearly white at its rim, which curls."""
    g = Bloom(int(44 * big), int(42 * big), int(12 * big)); b = big; n = int(26 * b * 2.5); u, q = np.meshgrid(np.linspace(0, 1, n), np.linspace(-1, 1, n), indexing="ij")
    wide = (np.sin(np.pi * np.clip(0.04 + 0.60 * u, 0, 1)) ** 1.1) * 9.8 * b * np.where(u > 0.82, np.sqrt(np.clip(1 - ((u - 0.82) / 0.20) ** 2, 0, 1)), 1); notch = 1 - 0.13 * np.exp(-(q / 0.16) ** 2)                       # a notch where it ends
    r, z = mix(17.0, 6.0, stand) * b * u * notch, (mix(2.0, 21.0, stand) * b * np.sin(u * 1.45) - mix(0, 3.0, stand) * b * np.clip((u - 0.7) / 0.3, 0, 1) ** 2) * notch; cup = 5.2 * b * (q ** 2) * np.sin(np.pi * np.clip(u, 0.05, 1) * 0.8); x = wide * q; y = -r * 0.9 + cup * stand
    z = z + (1 - stand) * cup * 0.7; c, s = math.cos(tilt), math.sin(tilt); Q = np.stack([x * c + z * s * 0.6, y, z * mix(1, c, stand) - x * s * 0.6 + 0.6], -1); N = np.cross(np.gradient(Q, axis=0), np.gradient(Q, axis=1)); N /= np.linalg.norm(N, axis=-1, keepdims=True) + 1e-9; N = np.where((N @ EYE)[..., None] < 0, -N, N)
    curl = np.clip((np.abs(q) - 0.80) / 0.2, 0, 1) + np.clip((u - 0.90) / 0.1, 0, 1); t = 0.4 + 2.2 * np.clip(N @ L, -0.2, 1) + 2.6 * u ** 1.3 + 1.3 * np.clip(curl, 0, 1) - 0.9 * np.exp(-((np.abs(q) - 0.42) / 0.07) ** 2) * (u > 0.12) * (u < 0.8) - 0.8 * np.exp(-(q / 0.06) ** 2) * (u < 0.86)
    g.add(Q, t, 0); g.ball(0, 0.4, 0.9, 1.5 * b, 1, 0.8); return g.sheet(PAL["queen"], PAL["sun"])


def thrift(g, at, b=1.0, pal=(0, 1), sway=0.0):
    """Sea thrift: a cushion of fine leaves, and round pink heads on thin stems over it."""
    x0, y0, z0 = at
    for k in range(15): a = k * 2.399; g.petal(a, (6.5 + 1.5 * h(k, 5)) * b, 1.7 * b, 1.1, 0.0, (x0, y0, z0), "blade", 0.3, pal[0], 0.4)
    for k, (x, y, z, r) in enumerate(((-6.6, 0.6, 12.0, 2.7), (6.4, 0.4, 13.0, 2.8), (0.2, -0.8, 19.0, 3.3), (-2.6, 2.4, 7.0, 2.1), (3.6, 2.8, 6.6, 2.0))):
        lean = sway * z * 0.10; g.stalk(bend((x0, y0, z0), (x0 + x * 0.3 * b, y0 + y * 0.4 * b, z0 + z * 0.6 * b), (x0 + (x + lean) * b, y0 + y * b, z0 + z * b)), 0.6 * b, pal[0], 1.0); cx, cy, cz = x0 + (x + lean) * b, y0 + y * b, z0 + z * b
        g.ball(cx, cy, cz, r * b, pal[1], -0.5)
        for q in range(9): a = q * 2.399; e = 0.15 + 0.13 * q; g.ball(cx + r * 0.75 * math.cos(a) * math.cos(e) * b, cy + r * 0.75 * math.sin(a) * math.cos(e) * b, cz + r * 0.75 * math.sin(e) * b, 1.0 * b, pal[1], 0.9 if q % 2 else -0.2)


def crab_thrift(big=1.0, sway=0.0):
    g = Bloom(int(40 * big), int(42 * big), int(9 * big)); thrift(g, (0, 0, 0), big, sway=sway); return g.sheet(PAL["blue"], PAL["thrift"])


ECHOES = ("rose", "amber", "mint", "violet")


def echo(which=0, open=0.3, lean=0.0, big=1.0):
    """A lily like the bell of a horn; at rest it hangs its head, and when it sings it lifts it and opens wide."""
    g = Bloom(int(40 * big), int(62 * big), int(9 * big)); o = open; b = big
    for k, (way, long) in enumerate(((0.5, 17), (2.7, 16), (4.0, 12), (5.6, 13), (1.6, 9))): g.petal(way, long * b, 3.4 * b, 1.3, 0.0 - 0.3 * (k % 2), shape="blade", fold=0.5, pal=0, light=-0.2, rib=0.4, inner=3 * b)
    face = mix(-0.95, 0.42, min(1, o * 1.15)); nod = max(0.0, -face); top = ((lean + 3.2 * nod) * b, (0.5 + 1.0 * nod) * b, (27 + 2 * o - 2.5 * nod) * b); g.stalk(bend((0, 0, 0), (-2.0 * b, 0, 14 * b), (top[0] - 3.4 * nod * b, 0, top[2] + 1.0 * nod * b)) + bend((top[0] - 3.4 * nod * b, 0, top[2] + 1.0 * nod * b), (top[0] - 1.2 * nod * b, 0.3, top[2] + 2.8 * nod * b), top), 0.95 * b, 0, 0.1)
    ax = np.array([(lean * 0.25 + 0.35 * nod), math.cos(face), math.sin(face)]); ax = ax / np.linalg.norm(ax); u = np.cross(ax, [1.0, 0, 0]); u /= np.linalg.norm(u); v = np.cross(ax, u); r0, r1, deep = 1.6 * b, mix(4.2, 8.4, o) * b, mix(11.0, 7.5, o) * b; g.ball(top[0], top[1], top[2], 1.7 * b, 0, 0.3)
    # The horn: rings about its axis, wider and wider, its rim in six points that curl back.
    ts, an = np.linspace(0, 1, 34), np.linspace(0, 2 * math.pi, 110, endpoint=False); T, A = np.meshgrid(ts, an, indexing="ij"); rim = 1 + 0.28 * np.cos(A * 6) * np.clip((T - 0.62) / 0.38, 0, 1) * (0.5 + 0.5 * o); R = (r0 + (r1 - r0) * T ** mix(0.9, 2.1, o)) * rim; back = deep * (T - 0.32 * o * np.clip((T - 0.7) / 0.3, 0, 1) ** 2)
    Q = np.array(top) + ax * back[..., None] + (u * np.cos(A)[..., None] + v * np.sin(A)[..., None]) * R[..., None]; dT = np.gradient(Q, axis=0); dA = np.gradient(Q, axis=1); N = np.cross(dT, dA); N /= np.linalg.norm(N, axis=-1, keepdims=True) + 1e-9
    out = (N * (Q - (np.array(top) + ax * back[..., None]))).sum(-1, keepdims=True); N = N * np.where(out < 0, -1, 1); inside = (N @ EYE) < 0; tone = np.where(inside, 3.4 + 1.8 * T - 2.2 * (1 - T) * (T < 0.8) + 1.2 * ((-N) @ L) * T, 1.6 + 3.4 * np.clip(N @ L, -0.2, 1)) + np.where(np.cos(A * 6) > 0.86, 0.7, 0) * T + 0.9 * np.clip(o - 0.6, 0, 1) * 2
    g.add(Q, tone, 1)
    for k in range(4): a = k * 1.571 + 0.4; p = np.array(top) + ax * deep * mix(1.05, 1.02, o) + (u * math.cos(a) + v * math.sin(a)) * 1.5 * b; g.ball(p[0], p[1], p[2], 0.85 * b, 2, 1.8)
    return g.sheet(PAL["deep"], PAL[ECHOES[which]], PAL["sun"])


def rockheart(beat=0.0, big=1.0, bed=True):
    """In a broken stone, a flower of red crystal that beats: with each beat it lifts itself and is lit from within."""
    g = Bloom(int(48 * big), int(46 * big), int(15 * big)); b = big; s = 1 + 0.12 * beat
    if bed:
        for k in range(12): a = k * 2 * math.pi / 12; r = 13 + 1.6 * h(k, 2); g.ball(r * math.cos(a) * b, r * 0.80 * math.sin(a) * b, 0.8 + 1.2 * h(k, 7), (2.7 + 1.3 * h(k, 4)) * b, 1, -0.6 + 0.8 * h(k, 9))
    for ring, (n, long, wide, rise, light) in enumerate(((8, 12.5, 6.4, 0.36, -1.3), (7, 11.5, 5.8, 0.80, -0.4), (5, 9.5, 4.8, 1.18, 0.6))):
        for k in range(n): g.petal((k + 0.5 * (ring % 2)) * 2 * math.pi / n + 0.3, long * s * b, wide * s * b, rise, rise + 0.12, (0, 0, 1.0), "spear", 0.85, 0, light + (0.6 + 0.4 * ring) * beat, along=1.0, turn=1.0, bias=0.6 * ring)
    g.ball(-1.5 * b * s, 0, 7.6 * b, 2.3 * b * s, 0, 1.2 + 1.8 * beat); g.ball(1.5 * b * s, 0, 7.6 * b, 2.3 * b * s, 0, 1.0 + 1.8 * beat); g.ball(0, 1.4 * b, 5.6 * b, 2.2 * b * s, 0, 0.8 + 1.8 * beat)
    return g.sheet(PAL["ruby"], PAL["rock"])


def sheet():
    rows = [("shybell", [shybell(q) for q in (0, 0.25, 0.5, 0.75, 1)] + [shybell(1, 1), shybell(1, -1)]), ("nightlamp", [nightlamp(q) for q in (0, 0.25, 0.5, 0.75, 1)] + [nightlamp(1, 1)]),
            ("emberwort", [emberwort(0, 0), emberwort(0, 0.4), emberwort(0.2, 0.9), emberwort(0.5, 1), emberwort(1, 1, 0), emberwort(1, 1, 1), emberwort(1, 1, 2)]), ("skypad", [skypad(0), skypad(1), skypad(-1)]), ("queen", [queens_petal(), queens_petal(0.5), queens_petal(0, 1, 0.3)]),
            ("thrift", [crab_thrift(), crab_thrift(1, 1)]), ("echo", [echo(k, q) for k in range(4) for q in (0.15, 1.0)]), ("rockheart", [rockheart(0), rockheart(0.5), rockheart(1)])]
    return rows


if __name__ == "__main__":
    from PIL import Image
    Z = 4; rows = sheet(); high = [max(s.on.shape[0] for s in r) + 4 for _, r in rows]; im = np.zeros((sum(high), 400, 3), np.float32); im[:] = (104, 150, 62); rs = np.random.RandomState(1); im += rs.randint(-7, 8, im.shape[:2])[..., None]; y = 0
    for (name, r), hh in zip(rows, high):
        x = 4
        for s in r:
            H, W = s.on.shape; q = im[y + hh - H:y + hh, x:x + W]; q[s.cast[:, :q.shape[1]]] *= np.array((0.60, 0.68, 0.70)); m = s.on[:, :q.shape[1]]; q[m] = s.rgb[:, :q.shape[1]][m]; x += W + 4
        y += hh
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((400 * Z, sum(high) * Z), 0).save(sys.argv[1])
