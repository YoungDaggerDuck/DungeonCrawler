# Rings, a charm and a compass: what gems and lodestone are made into (plan step 5; drawn to choose from, nothing of it is in the game).
#
#   python3 -W ignore tools/mockups/jewels.py out.png [times=12]
#
# Sixteen pixels a side, each looked at exactly once: x to the right, y up, z toward us, the light from the upper left. A cut stone is a few planes, each one flat tone (as the rocks and crystals of orerocks.py are); a band is a ring of metal
# marched to and laid in flat steps. In a stone the light goes through: the sides toward it and those right across from it are the lit ones.

import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

F = np.float64
N = 16
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"


def ramp(*h): return np.array([[int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in " ".join(h).split()], F)
def unit(*v): v = np.array(v if len(v) > 1 else v[0], F); return v / np.linalg.norm(v)


SUN = unit(-0.55, 0.62, 0.56)
GEMS = dict(
    ruby=ramp("#4a0a28 #7a0e34 #ab1a3c #d83046 #f4585a #ff8f80 #ffc9b4 #fff4ea"),
    topaz=ramp("#5e2c0c #8f4c10 #c27a18 #eaa628 #fcd050 #ffe88e #fff7cc #ffffff"),
    emerald=ramp("#08352a #0d573c #15824f #2aad68 #55d284 #92eeaa #cffbd0 #f6fff2"),
    aqua=ramp("#0f3a54 #165f7a #2089a0 #3cb8c2 #72dcd8 #aef4e8 #e0fff8 #ffffff"),
    sapphire=ramp("#121c60 #1d3092 #2c4ec2 #4678e8 #74a2fc #aacaff #daeaff #ffffff"),
    amethyst=ramp("#2c105a #46208a #683cb8 #8c50e2 #b07cf8 #d4aaff #eed8ff #ffffff"),
    moon=ramp("#4c5488 #6c78ae #929fce #b6c2e6 #d2dcf6 #e8eefe #f8faff #ffffff"))
METALS = dict(
    copper=ramp("#3a1420 #6a2424 #a04428 #d4703a #f49c5c #ffd09a #fff2d8"),
    bronze=ramp("#33201a #5c3a1c #8a6024 #bc8c34 #e4bc58 #f8e292 #fffbe0"),
    iron=ramp("#24242e #3e404e #5e6070 #868998 #b2b5c0 #dcdfe4 #ffffff"),
    steel=ramp("#1c2438 #344460 #54708e #7e9cb8 #aec8dc #dcecf4 #ffffff"),
    tin=ramp("#2a2a3a #4a4c5e #6e7284 #979cac #c0c6d0 #e4e8ec #ffffff"))


class Icon:
    """What is drawn so far: how near each pixel is, which stuff it is of, and its tone."""
    def __init__(s, n=N):
        s.n = n; r, x = np.mgrid[0:n, 0:n].astype(F); s.X, s.Y = x + 0.5 - n / 2, n / 2 - r - 0.5; s.Z = np.full((n, n), -1e9); s.T = np.zeros((n, n)); s.W = np.full((n, n), -1); s.S = np.full((n, n), -1); s.ramps = []; s.last = 0; s.shades = False

    def stuff(s, tones): s.ramps.append(tones); return len(s.ramps) - 1

    # ---- stone ----
    def planes(s, tones, at, sides):
        """A convex stone: sides are (which way, how far from `at`, tone). Each is one flat tone; where two meet the upper left one's edge is a step lighter."""
        w = s.stuff(tones); hi, lo = np.full(s.X.shape, 1e9), np.full(s.X.shape, -1e9); a = np.zeros(s.X.shape, int); ok = np.ones(s.X.shape, bool)
        for k, (n, d, _) in enumerate(sides):
            o = n[0] * (s.X - at[0]) + n[1] * (s.Y - at[1]) - n[2] * at[2] - d
            if abs(n[2]) < 1e-9: ok &= o <= 0; continue
            z = -o / n[2]
            if n[2] > 0: m = z < hi; hi = np.where(m, z, hi); a = np.where(m, k, a)
            else: lo = np.maximum(lo, z)
        m = ok & (hi > lo + 1e-6) & (hi > s.Z); t = np.array([q[2] for q in sides])[a]; s.Z = np.where(m, hi, s.Z); s.T = np.where(m, t, s.T); s.W = np.where(m, w, s.W); s.S = np.where(m, s.last + a, s.S); s.last += len(sides); return m

    # ---- metal ----
    def march(s, tones, field, base=1.0, sun=4.4, z0=12.0, steps=60, shift=None):
        """Something round, by how far off it is; its light in flat steps."""
        w = s.stuff(tones); Z = np.full(s.X.shape, z0); f = lambda x, y, z: field(np.stack([x, y, z]))
        for _ in range(steps): Z = Z - np.clip(f(s.X, s.Y, Z), -1, 2) * 0.8
        d = f(s.X, s.Y, Z); m = (np.abs(d) < 0.08) & (Z > s.Z) & (Z > -11); e = 0.12
        g = np.stack([f(s.X + e, s.Y, Z) - f(s.X - e, s.Y, Z), f(s.X, s.Y + e, Z) - f(s.X, s.Y - e, Z), f(s.X, s.Y, Z + e) - f(s.X, s.Y, Z - e)]); g = g / np.maximum(np.linalg.norm(g, axis=0), 1e-9)
        t = base + sun * np.maximum(np.tensordot(SUN, g, 1), 0) + 0.5 * np.maximum(g[1], 0)
        if shift is not None: t = t + shift(s.X, s.Y, Z)
        s.Z = np.where(m, Z, s.Z); s.T = np.where(m, t, s.T); s.W = np.where(m, w, s.W); s.S = np.where(m, s.last, s.S); s.last += 1; return m

    def dot(s, tones, x, y, tone, z=50.0):
        """One pixel, by its column and row."""
        w = s.stuff(tones); s.Z[y, x], s.T[y, x], s.W[y, x], s.S[y, x] = z, tone, w, s.last; s.last += 1

    def picture(s):
        o = np.zeros((s.n, s.n, 4), np.uint8); W, Z = np.pad(s.W, 1, constant_values=-1), np.pad(s.Z, 1, constant_values=-1e9); L = np.zeros(s.T.shape)
        for dy, dx, k in ((0, -1, 1.0), (0, 1, 0.6)):          # what stands before another throws a little shade on it
            a, z = W[1 + dy:s.n + 1 + dy, 1 + dx:s.n + 1 + dx], Z[1 + dy:s.n + 1 + dy, 1 + dx:s.n + 1 + dx]; L = np.where(s.shades & (a >= 0) & (a != s.W) & (z > s.Z + 0.3) & (z < 40), np.maximum(L, k), L)
        for y in range(s.n):
            for x in range(s.n):
                if s.W[y, x] >= 0: r = s.ramps[s.W[y, x]]; o[y, x, :3] = np.clip(r[int(np.clip(round(s.T[y, x] - 1.4 * L[y, x]), 0, len(r) - 1))], 0, 255); o[y, x, 3] = 255
        return o


# ---- the stones ---------------------------------------------------------------------------------------------------------------------------------------------------------

P = math.pi
D = P / 180


def frame(d, up=(0, 1, 0)):
    d = unit(d); u = unit(np.cross(up, d)); return u, np.cross(d, u), d


def through(n):
    """The light in a side of a stone: bright toward the light, and again right across from it, where it comes out."""
    q = n[0] * SUN[0] + n[1] * SUN[1]; L = math.hypot(n[0], n[1]); c = q / max(L * math.hypot(SUN[0], SUN[1]), 1e-6); return 2.6 + 2.6 * max(c, 0) ** 1.2 + 1.5 * max(-c, 0) ** 1.5 - 1.3 * (1 - abs(c))


def cut(outline, d=(-0.10, 0.26, 1.0), table=3.5, slope=0.9, low=1.6, top=5.0):
    """The sides of a cut stone: `outline` is (angle, how far out) of each side of its girdle, `table` how high its flat top lies; from the one to the other runs a side for each."""
    u, v, d = frame(d); S = [(d, table, top)]
    for (a, r) in outline:
        s = math.cos(a) * u + math.sin(a) * v; S.append((s, r, through(s) - 0.6)); n = unit(s + slope * d); S.append((n, float(n @ (s * r + d * low)), through(n))); n = unit(s - 0.9 * d); S.append((n, float(n @ (s * r)), 1.0))
    return S


def even(k, r, turn=0.0): return [(turn + 2 * P * i / k, r) for i in range(k)]
def oval(w, h, c=0.80): return [(0, w), (P / 2, h), (P, w), (-P / 2, h)] + [(a, math.hypot(w, h) * c) for a in (P / 4, 3 * P / 4, -P / 4, -3 * P / 4)]


def point(to, r, long, sides=4, turn=P / 4, tip=1.4, dim=0.0):
    """A crystal as it grew, with a point to it."""
    u, v, d = frame(to, up=(0.1, 0.2, 1)); S = []
    for i in range(sides):
        a = turn + 2 * P * i / sides; s = math.cos(a) * u + math.sin(a) * v; S.append((s, r, through(s) - 0.5 - dim)); n = unit(s + d / tip); S.append((n, float(n @ (d * long)), through(n) + 0.9 - dim))
    S.append((-d, 0.5, 1)); return S


def eight(w, h, z, tones):
    """A crystal of eight faces, four of them toward us: upper left, upper right, lower left, lower right."""
    S = []
    for i, (sx, sy) in enumerate(((-1, 1), (1, 1), (-1, -1), (1, -1))): n = np.array([sx / w, sy / h, 1 / z], F); L = np.linalg.norm(n); n = n / L; S += [(n, 1 / L, tones[i]), (n * np.array([1, 1, -1]), 1 / L, 1)]
    return S


# ---- the metal ----------------------------------------------------------------------------------------------------------------------------------------------------------

AXIS, MIDDLE, OUT = unit(0.12, 0.85, 1.0), np.array((0.0, -2.3, 0.0)), 4.9          # a ring lies there, seen from on high: its outside before, its stone at its far side
EAST = unit(np.cross((0, 1.0, 0), AXIS)); NORTH = np.cross(AXIS, EAST)


def round_it(q): return np.arctan2(np.tensordot(NORTH, q, 1), np.tensordot(EAST, q, 1))          # 0 to the right, a quarter turn where the stone sits


def band(wide=1.5, thick=0.85, shape=None):
    def f(p):
        q = p - MIDDLE[:, None, None]; h = np.tensordot(AXIS, q, 1); r = np.sqrt(np.maximum((q * q).sum(0) - h * h, 1e-9)); w, t = (wide, thick) if shape is None else shape(round_it(q))
        x, y = np.abs(r - OUT) - t + 0.45, np.abs(h) - w + 0.45; return np.minimum(np.maximum(x, y), 0) + np.hypot(np.maximum(x, 0), np.maximum(y, 0)) - 0.45
    return f


def torus(at, axis, R, t):
    a = unit(axis); c = np.array(at, F)
    def f(p): q = p - c[:, None, None]; h = np.tensordot(a, q, 1); r = np.sqrt(np.maximum((q * q).sum(0) - h * h, 1e-9)); return np.hypot(r - R, h) - t
    return f


def ball(at, r):
    c, r = np.array(at, F)[:, None, None], np.array(r, F)[:, None, None]; return lambda p: (np.sqrt((((p - c) / r) ** 2).sum(0)) - 1) * float(r.min())


def twisted(x, y, z):
    q = np.stack([x, y, z]) - MIDDLE[:, None, None]; return 1.3 * np.sign(np.sin(7 * round_it(q) + 1.6 * np.tensordot(AXIS, q, 1))) - 0.2


def broad(a): return 1.5 + 0.9 * np.exp(-((a - P / 2) / 0.9) ** 2), 0.8 + 0 * a
def leaves(a): return 1.15 + 0.4 * np.abs(np.sin(3.5 * (a - P / 2))) * (np.abs(a + P / 2) > 0.7), 0.8 + 0 * a


def ring(gem, metal, stones, shift=None, **b):
    s = Icon(); s.march(METALS[metal], band(**b), base=0.9, sun=4.4, shift=shift); s.shades = len(stones) > 1
    for at, sides in stones: s.planes(GEMS[gem], at, sides)
    return s


def moonstone():
    """A round stone, not cut: the light lies in it as a new moon does."""
    s = Icon(); s.march(METALS["tin"], band(wide=1.35, thick=0.8), base=0.9, sun=4.4)
    moon = lambda x, y, z: np.where(np.hypot(x - 1.5, y - 2.7) > 3.35, 3.4, np.where(np.hypot(x + 1.0, y - 4.3) > 3.5, -0.9, 0.0)); s.march(GEMS["moon"], ball((0.0, 3.5, 3.0), (3.7, 3.7, 4.4)), base=2.6, sun=0.4, z0=9.5, shift=moon); return s


AT = (0.0, 3.5, 3.0)
RINGS = dict(
    ruby=lambda: ring("ruby", "copper", [(AT, cut(even(6, 3.7, P / 6)))]),
    topaz=lambda: ring("topaz", "bronze", [(AT, cut(even(4, 3.1, P / 4), table=3.2))], shape=broad),
    emerald=lambda: ring("emerald", "bronze", [(AT, cut(oval(2.9, 3.6)))], shape=leaves),
    aqua=lambda: ring("aqua", "tin", [((0.0, 3.2, 3.0), cut([(30 * D, 2.55), (150 * D, 2.55), (-14 * D, 3.1), (194 * D, 3.1), (-52 * D, 3.3), (232 * D, 3.3), (-90 * D, 3.2)], table=3.4))]),
    sapphire=lambda: ring("sapphire", "steel", [((0.0, 3.4, 3.0), cut(oval(4.3, 2.9, 0.72), table=3.4))], shift=twisted),
    amethyst=lambda: ring("amethyst", "steel", [((-2.3, 1.6, 2.4), point((-0.46, 1.0, 0.30), 1.45, 4.9)), ((2.3, 1.6, 2.4), point((0.46, 1.0, 0.30), 1.45, 4.5)), ((0.0, 1.2, 3.4), point((0.02, 1.0, 0.36), 1.7, 7.6))], wide=1.35),
    moon=moonstone)

LODE = ramp("#23263c #30344f #434966 #5b6388 #7a83ac #a2accf #d0d9f0 #f4f8ff")
CORD = ramp("#2c1a1c #4c2e28 #75492f #9c6a40 #c4925c #e6bc84")
FACE = ramp("#8a7460 #b8a184 #ddcba8 #f2e6c8 #fff8e4 #ffffff")
RED = ramp("#6a1420 #a82230 #e04038 #ff7a60")
BLUE = ramp("#1c2a50 #30508a #4c7cc0 #88b4e4")


def charm():
    """A lodestone as it grows, in eight faces, capped with copper, on a cord."""
    s = Icon(); s.march(CORD, torus((0, 4.9, -1.0), (0.0, 0.25, 1.0), 2.9, 0.5), base=1.6, sun=3.2); s.planes(LODE, (0.0, -2.5, 1.0), eight(5.2, 5.8, 4.0, (6, 4, 3, 1.6)))
    s.march(METALS["copper"], ball((0, 2.0, 1.6), (2.2, 1.4, 2.4)), base=0.9, sun=4.4); s.march(METALS["copper"], torus((0, 3.7, 2.4), (0.9, 0.2, 1.0), 0.9, 0.5), base=1.4, sun=4.0); return s


def compass(turn=0.5):
    """A round box of bronze, its lid off: a dial with four marks and a needle, red the way it points."""
    s = Icon(); a = unit(0.0, 0.62, 1.0); c = np.array((0.0, -1.0, 0.0))
    def box(p):
        q = p - c[:, None, None]; h = np.tensordot(a, q, 1); r = np.sqrt(np.maximum((q * q).sum(0) - h * h, 1e-9)); x, y = r - 6.2, np.abs(h) - 1.2; f = np.minimum(np.maximum(x, y), 0) + np.hypot(np.maximum(x, 0), np.maximum(y, 0)) - 0.5; return np.maximum(f, -np.maximum(r - 5.3, 1.1 - h))
    s.march(METALS["bronze"], box, base=0.8, sun=4.2); u, v, _ = frame(a); z = (1.1 - (a[0] * (s.X - c[0]) + a[1] * (s.Y - c[1]))) / a[2]; q = np.stack([s.X - c[0], s.Y - c[1], z]); on = np.sqrt((q * q).sum(0) - 1.21) < 5.2
    w = s.stuff(FACE); s.W[on] = w; x, y = np.tensordot(u, q, 1), np.tensordot(v, q, 1); s.T[on] = np.where((x * SUN[0] + y * SUN[1]) / math.hypot(SUN[0], SUN[1]) > 4.0, 1.4, 3.0)[on]
    for (px, py) in ((0, 4.2), (4.2, 0), (0, -4.2), (-4.2, 0)): s.T.flat[np.argmin(np.where(on, (x - px) ** 2 + (y - py) ** 2, 1e9))] = 0.6
    dx, dy = math.sin(turn), math.cos(turn); along, off = x * dx + y * dy, x * dy - y * dx; needle = on & (np.abs(off) < (1.0 - np.abs(along) / 5.0) * 1.35); r, b = s.stuff(RED), s.stuff(BLUE); s.W[needle & (along >= 0)] = r; s.W[needle & (along < 0)] = b; s.T[needle] = np.where(off < 0, 2.2, 1.0)[needle]
    s.march(METALS["bronze"], torus((0, 5.7, 0.4), (0.0, 0.3, 1.0), 1.3, 0.5), base=1.2, sun=4.0); return s


# What each gives (the owner, 29 December 2026: "I want them to be a tad more useful.. buff magical damage, melee, ranged, mana regen, hp regen"): one number a ring, by the metal of its band: copper, bronze, iron, steel. Worked out from the game's own: a tenth more harm is hardly felt, a fifth is one blow in six fewer.
GIVES = (("ruby", "Ruby", "+10 to 25 % melee damage", "swords, spears, hammers, fists"), ("emerald", "Emerald", "+10 to 25 % ranged damage", "bows, guns, everything thrown"), ("amethyst", "Amethyst", "+10 to 25 % magic damage", "all wands"),
         ("topaz", "Topaz", "8 to 20 % of hits count double", "whatever you hit with"), ("aqua", "Aquamarine", "A heart back every 20 to 10 s", "in the middle of a fight too"), ("sapphire", "Sapphire", "Glow back 25 to 70 % faster", "so you can cast more often"), ("moon", "Moonstone", "+1 to 3 hearts", "for as long as you wear it"))
BANDS = (("copper", "10 %"), ("bronze", "15 %"), ("iron", "20 %"), ("steel", "25 %"))


def drawn(name): return (charm() if name == "charm" else compass() if name == "compass" else RINGS[name]()).picture()


def page(out, k=11):
    c, g, left, top = N * k + 16, 12, 28, 26; W, H = 900, top + len(GIVES) * (c + g) + 330; im = Image.new("RGB", (W, H), (40, 37, 56)); d = ImageDraw.Draw(im); f, b, t = ImageFont.truetype(FONT, 36), ImageFont.truetype(FONT, 29), ImageFont.truetype(FONT.replace("-Bold", ""), 26)
    for i, (name, title, one, two) in enumerate(GIVES):
        y = top + i * (c + g); d.rounded_rectangle((left, y, left + c - 1, y + c - 1), 10, fill=(62, 58, 84)); q = Image.fromarray(drawn(name)).resize((N * k, N * k), 0); im.paste(q, (left + 8, y + 8), q); tone = tuple(int(v) for v in GEMS[name][5])
        d.text((left + c + 26, y + 30), title, font=f, fill=(244, 236, 220)); d.text((left + c + 26, y + 84), one, font=b, fill=tone); d.text((left + c + 26, y + 126), two, font=t, fill=(178, 170, 188))
    y = top + len(GIVES) * (c + g) + 16; d.text((left, y), "The better the band, the more it gives", font=b, fill=(244, 236, 220)); w = (W - 2 * left - 3 * g) // 4
    for i, (metal, much) in enumerate(BANDS):
        x = left + i * (w + g); d.rounded_rectangle((x, y + 52, x + w - 1, y + 52 + c - 1), 10, fill=(62, 58, 84)); q = Image.fromarray(ring("ruby", metal, [(AT, cut(even(6, 3.7, P / 6)))]).picture()).resize((N * k, N * k), 0); im.paste(q, (x + (w - N * k) // 2, y + 60), q); d.text((x + w // 2, y + 52 + c + 24), "%s  %s" % (metal.capitalize(), much), font=t, fill=(214, 206, 216), anchor="mm")
    im.save(out); print(out, im.size)


if __name__ == "__main__":
    page(sys.argv[1], *(int(q.split("=")[1]) for q in sys.argv[2:]))
