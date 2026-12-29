# Rings, a charm and a compass: what gems and lodestone are made into (plan step 5; drawn to choose from, nothing of it is in the game).
#
#   python3 -W ignore tools/mockups/jewels.py out.png [times=12]
#
# Sixteen pixels a side, each looked at exactly once: x to the right, y up, z toward us, the light from the upper left. A cut stone is a few planes, each one flat tone (as the rocks and crystals of orerocks.py are); a band is a ring of metal
# marched to and laid in flat steps. In a stone the light goes through: low on the side away from it there is a spot where it comes out.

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


def even(k, r, turn=0.0): return [(turn + 2 * P * i / k, r) for i in range(k)]
def cushion(w, h, c): return [(0, w), (P / 2, h), (P, w), (-P / 2, h)] + [(x, math.hypot(w, h) * c) for x in (math.atan2(h, w), P - math.atan2(h, w), -math.atan2(h, w), math.atan2(h, w) - P)]
def oval(a, b, n=10): return [(x, 1 / math.hypot(math.cos(x) / a, math.sin(x) / b)) for x in [2 * P * (i + 0.5) / n for i in range(n)]]
def drop(w, h): return [(P / 2 - 0.62, h * 0.74), (P / 2 + 0.62, h * 0.74), (-0.1, w), (P + 0.1, w), (-P / 4 - 0.1, w), (-3 * P / 4 + 0.1, w), (-P / 2, w * 0.98)]


def eight(w, h, z, tones):
    """A crystal of eight faces, four of them toward us: upper left, upper right, lower left, lower right."""
    S = []
    for i, (sx, sy) in enumerate(((-1, 1), (1, 1), (-1, -1), (1, -1))): n = np.array([sx / w, sy / h, 1 / z], F); L = np.linalg.norm(n); n = n / L; S += [(n, 1 / L, tones[i]), (n * np.array([1, 1, -1]), 1 / L, 1)]
    return S


# ---- a ring -------------------------------------------------------------------------------------------------------------------------------------------------------------

# It stands, its hole toward us, and is looked at from a little above, stone and band from one and the same spot (the owner, 29 December 2026, of the first ones: "perspective is weird ... top further away than bottom ... but gem is facing the player"): so of its head the outside is seen and of its foot the inside,
# lit; and of the stone the flat top from above, and under that its sides. The band is drawn a pixel at a time, light from the upper left.
BAND = ("...554433...", "..55444332..", ".554....332.", "553......332", "54........42", "44........42", "434......541", ".3355665542.", "..23333221..", "...112111...")
TWISTED = ("...524252...", "..52442432..", ".425....523.", "254......352", "52........25", "25........52", "524......253", ".2536256352.", "..35241532..", "...214131...")
HIGH = 36 * D          # from how high it is looked at


def ring(gem, metal, outline, rows=BAND, steps=1, step=0.8, table=2.0, slope=0.9, low=0.35, under=0.95, top=4.4, sheen=((-1.2, 2.0),), y=4.7, crown=3.0, much=1.9):
    """
    `outline` is (angle, how far out) of each side of the stone, seen on its top; `steps` how many rings of sides lie between its edge and its flat top; `sheen` where light lies across that. The light comes from the left: a side is the lighter the more it looks there (crown, much), and low on the other side,
    where it comes out again, there is a spot of it. The stone's foot is seen between two claws, which come up from the band and over its edge.
    """
    c, q = math.cos(HIGH), math.sin(HIGH); out, back, right = unit(0, c, q), unit(0, q, -c), unit(1, 0, 0); s = Icon(); w = s.stuff(METALS[metal])
    for r, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch != ".": s.Z[6 + r, 2 + x] = 0.0; s.T[6 + r, 2 + x] = int(ch); s.W[6 + r, 2 + x] = w
    s.last = 1; S = [(out, table, top)]
    for (a, r) in outline:
        e, lit = math.cos(a) * right + math.sin(a) * back, -math.cos(a); S.append((e, r, crown + much * lit - 0.8)); n = unit(e - under * out); S.append((n, float(n @ (e * r)), 1.5 + 0.9 * lit + (2.2 if 0.2 < math.cos(a) < 0.9 and math.sin(a) < 0 else 0.0)))
        for k in range(steps): n = unit(e + slope * (1 + 0.8 * k) * out); S.append((n, float(n @ (e * (r - k * step) + out * (low + k * (table - low) / steps))), crown + much * lit + 0.5 * k))
    stone = s.planes(GEMS[gem], np.array((0.0, y, 6.0)), S)
    for (a, b) in sheen: k = s.X + (s.Y - y) * 0.9; s.T = np.where(stone & (s.S == 1) & (k > a) & (k < b), 6.0, s.T)
    ends = {r: (np.nonzero(stone[r])[0].min(), np.nonzero(stone[r])[0].max()) for r in range(N) if stone[r].any()}; most = max(b - a for a, b in ends.values()); edge = max(r for r, (a, b) in ends.items() if b - a >= most - 1)
    for r in range(edge, max(ends) + 1): a, b = ends[r]; s.dot(METALS[metal], a, r, 6 if r == edge else 5); s.dot(METALS[metal], b, r, 3 if r == edge else 2)
    return s


def torus(at, axis, R, t):
    a = unit(axis); c = np.array(at, F)
    def f(p): q = p - c[:, None, None]; h = np.tensordot(a, q, 1); r = np.sqrt(np.maximum((q * q).sum(0) - h * h, 1e-9)); return np.hypot(r - R, h) - t
    return f


def ball(at, r):
    c, r = np.array(at, F)[:, None, None], np.array(r, F)[:, None, None]; return lambda p: (np.sqrt((((p - c) / r) ** 2).sum(0)) - 1) * float(r.min())


RINGS = dict(
    ruby=lambda m="copper": ring("ruby", m, cushion(4.7, 4.0, 0.76)),
    emerald=lambda m="bronze": ring("emerald", m, cushion(4.8, 3.5, 0.90), steps=2, table=2.2, step=0.9, sheen=((-3.4, -1.4),)),
    amethyst=lambda m="steel": ring("amethyst", m, even(6, 4.2, P / 6)),
    topaz=lambda m="bronze": ring("topaz", m, even(8, 4.3, P / 8), table=2.3, sheen=((-1.6, 1.4),)),
    aqua=lambda m="tin": ring("aqua", m, drop(4.0, 4.8), table=1.9),
    sapphire=lambda m="steel": ring("sapphire", m, oval(4.9, 3.8), rows=TWISTED),
    moon=lambda m="tin": ring("moon", m, even(10, 4.2), table=2.6, slope=0.7, top=5.0, crown=3.2, much=2.2))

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
        x = left + i * (w + g); d.rounded_rectangle((x, y + 52, x + w - 1, y + 52 + c - 1), 10, fill=(62, 58, 84)); q = Image.fromarray(RINGS["ruby"](metal).picture()).resize((N * k, N * k), 0); im.paste(q, (x + (w - N * k) // 2, y + 60), q); d.text((x + w // 2, y + 52 + c + 24), "%s  %s" % (metal.capitalize(), much), font=t, fill=(214, 206, 216), anchor="mm")
    im.save(out); print(out, im.size)


if __name__ == "__main__":
    page(sys.argv[1], *(int(q.split("=")[1]) for q in sys.argv[2:]))
