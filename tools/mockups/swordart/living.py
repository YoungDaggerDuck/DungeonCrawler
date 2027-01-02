# Two blades that are never still: one burns, one flows. Each is drawn afresh for every moment `t` of a round of N; three ways of each to choose from.
import math
from lattice import *
import s05, s08
F, C = s05.F, s05.C; T, B, PE = s08.T, s08.B, s08.PE
NF, NW = 8, 12
clamp = lambda x, a=0.0, b=1.0: max(a, min(b, x)); frac = lambda x: x - math.floor(x)


def smooth_(*pts):
    """Round through points, not rounded to whole lines."""
    def f(a):
        n = len(pts)
        if a <= pts[0][0]: return pts[0][1]
        if a >= pts[-1][0]: return pts[-1][1]
        for i in range(n - 1):
            if a <= pts[i + 1][0]: break
        p0, p1, p2, p3 = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, n - 1)]; t = (a - p1[0]) / (p2[0] - p1[0]); m1 = (p2[1] - p0[1]) / max(p2[0] - p0[0], 1e-6) * (p2[0] - p1[0]); m2 = (p3[1] - p1[1]) / max(p3[0] - p1[0], 1e-6) * (p2[0] - p1[0])
        return (2 * t ** 3 - 3 * t * t + 1) * p1[1] + (t ** 3 - 2 * t * t + t) * m1 + (-2 * t ** 3 + 3 * t * t) * p2[1] + (t ** 3 - t * t) * m2
    return f


# ---- what of the fire sword does not burn ----
def ember_hilt(s, glow=0):
    x, y = s.xy(20, 0); K = C
    s.arms(x, y, """
...44....
...432...
....432..
....432..
...4332..
..4332...
.4332....
43321....
3321.....
""", {str(i): K[i] for i in range(5)}, {str(i): K[max(0, i - 1)] for i in range(5)}, "iron")
    gem(s, x - 2, y - 2, 4, [F[1], F[2], F[4], F[5]], "fire"); grip(s, 6, 17, [K[4], K[3], K[2]], [F[3], F[2], F[1]], 5, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): K[i] for i in range(5)}, "iron")
    s.rim({"fire": ("#d23a1e", "#8a1c22"), "iron": ("#48343e", "#2e2234"), "grip": ("#48343e", "#2e2234"), "loose": ("#cc3420", "#8a1c22")})
def heat(d, edge): return F[5] if d < .28 else F[4] if d < .55 else F[3] if d < .82 else F[1] if edge else F[2]


# A flame, upright on the screen whichever way the blade points: it grows, comes loose and goes out. Its foot is the middle of its last row.
FLAMES = ["..2..\n.232.\n.343.", "..2..\n.23..\n.232.\n23432\n.343.", "..1..\n..2..\n.22..\n.232.\n12332\n23432\n.343.", ".1...\n.12..\n..22.\n.232.\n.2332\n12332\n23432\n.343.", "..1..\n.12..\n.22..\n..22.\n.232.\n.2332\n.1331\n..33.\n.343.",
          "..1..\n.12..\n.232.\n.232.\n..2..\n.....\n..2..\n.232.\n.343.", ".1...\n.12..\n..2..\n.....\n.....\n.....\n.....\n..2..\n.333.", "..1..\n.....\n.....\n.....\n.....\n.....\n.....\n.....\n..3.."]


# 1: the blade as it was, its core shimmers, and tongues lick off its edges, run to the point and come loose
def ember_1(t):
    s = Art(48); q = 2 * math.pi * t / NF
    mid = lambda a: round(2.6 * math.sin((a - 22) * .30) * min(1, (a - 20) / 14)); wide = curve((22, 4), (32, 7), (48, 6), (62, 4), (75, 0)); up = lambda a: mid(a) - round(wide(a)); lo = lambda a: mid(a) + round(wide(a))
    def f(a, k, m, c): d = abs(c - mid(a) - .8 * math.sin(a * .5 - q * 2)) / max(1, wide(a)) + .10 * math.sin(a * .8 - q * 2); return heat(d, k == 0 or m == 0)
    s.blade(22, 74, up, lo, f, "fire")
    # (where along it, which side, when it begins)
    for a0, side, w in ((26, -1, 0), (36, -1, 3), (46, -1, 6), (56, -1, 1), (66, -1, 4), (32, 1, 5), (44, 1, 2), (57, 1, 7)):
        g = (t + w) % NF; a = a0 + g * 1.3; c = (up if side < 0 else lo)(min(73, a)); a = int(a); L = LICK[g] if side < 0 else LOW[g]
        for da, dc, tone in L:
            aa, cc = a + da, c + side * dc
            if (aa + cc) % 2: aa += 1
            x, y = s.xy(aa, cc)
            if (x, y) not in s.px: s.put(x, y, F[tone], "fire" if g < 5 else "loose")
    ember_hilt(s); return s
# how a tongue stands off the edge, moment by moment: (along, out, tone)
def _lick(h, lean, w):
    out = []
    for d in range(h + 1):
        half = w * (1 - d / (h + .8)) ** .8
        for da in range(-6, 7):
            z = da - lean * d
            if abs(z) <= half + .01: out.append((da, d, 3 if d < h * .35 and abs(z) < half * .6 else 2 if d < h * .8 else 1))
    return out
LICK = [_lick(1, .5, 1.6), _lick(3, .8, 2.2), _lick(5, 1.0, 2.6), _lick(7, 1.1, 2.6), _lick(8, 1.2, 2.2), [q for q in _lick(9, 1.2, 2.0) if q[1] > 4 or q[1] < 2], [(da + 1, d + 1, 1 if tone > 1 else 1) for da, d, tone in _lick(9, 1.2, 1.4) if 6 < d < 9], []]
LOW = [_lick(1, .6, 1.4), _lick(2, .9, 1.8), _lick(3, 1.2, 2.0), _lick(4, 1.4, 2.0), _lick(4, 1.5, 1.6), [q for q in _lick(5, 1.5, 1.4) if q[1] > 2], [], []]


# 2: all of it is one flame: it winds along itself, its edges run to the point in teeth, and the point leaps and lets go
def ember_2(t, still=False):
    s = Art(48); q = 2 * math.pi * t / NF; ramp = lambda a: clamp((a - 21) / 14)
    mid = lambda a: (2.1 * ramp(a) + 1.5 * clamp((a - 46) / 28)) * math.sin((a - 22) * .27 - q)
    end = 75 + 3.2 * math.sin(q + .6); base = smooth_((21, 3.6), (31, 6.2), (47, 5.6), (62, 3.9), (76, 0.2)); wide = lambda a: base(21 + (a - 21) * 55 / (end - 21))
    def tooth(a, speed, long, w): p = frac((a - speed * t) / long + w); return p ** 1.7 if p < .93 else (1 - p) / .07 * .9
    out_ = lambda a: clamp((end + 2 - a) / 18) * ramp(a)
    up = lambda a: mid(a) - wide(a) - 3.6 * out_(a) * tooth(a, 3.0, 12, 0); lo = lambda a: mid(a) + wide(a) + 2.6 * out_(a) * tooth(a, 2.0, 16, .45)
    def f(a, k, m, c): d = abs(c - mid(a)) / max(1.4, wide(a)) + .07 * math.sin(a * .7 - q * 2); return heat(d, k == 0 or m == 0)
    s.blade(21, round(end), up, lo, f, "fire")
    for j in range(2):                                                           # what the point lets go
        g = (t + 4 * j) % NF; a = end + 2 + 1.7 * g; c = mid(74) + (1.5 if j else -1.5) * g * .35; r = 1.9 - .28 * g
        for aa in range(int(a) - 3, int(a) + 4):
            for cc in range(int(c) - 3, int(c) + 4):
                if (aa + cc) % 2 == 0 and abs(aa - a) * .8 + abs(cc - c) <= r: s.dot(aa, cc, F[4] if g < 2 else F[3] if g < 4 else F[2] if g < 6 else F[1], "fire" if g < 4 else "loose")
    ember_hilt(s); return s


# 3: it burns as a branch does: flames stand up from it, whichever way it points (they are laid behind it on the screen; `flames`)
def ember_3(t):
    s = Art(48); q = 2 * math.pi * t / NF; mid = lambda a: 1.5 * clamp((a - 20) / 14) * math.sin((a - 22) * .30 - q * .5 * 2); wide = smooth_((22, 3.6), (32, 5.4), (48, 4.8), (62, 3.4), (75, 0))
    def f(a, k, m, c): d = abs(c - mid(a) - .7 * math.sin(a * .5 - q * 2)) / max(1.2, wide(a)); return F[5] if d < .34 else F[4] if d < .66 else F[3] if not (k == 0 or m == 0) else F[2]
    s.blade(22, 74, lambda a: mid(a) - wide(a), lambda a: mid(a) + wide(a), f, "fire"); ember_hilt(s); return s
def flames(t, deg, long):
    """Where flames stand on a blade that points `deg`: (x, y from the hand, which moment of its life, turned over)."""
    c, n = math.cos(math.radians(deg)), math.sin(math.radians(deg)); out = []
    for j, (r, w) in enumerate(((13, 0), (19, 5), (25, 2), (31, 7), (37, 4), (43, 1), (48, 6))):
        g = (t + w) % NF; side = 1.6 * (1 if j % 2 else -1); out.append((r * c - n * side * 1.7, r * n - abs(c) * 1.2 + c * side * .3, g, j % 2 == 1))
    return out


# ---- what of the wave sword is no water ----
def tide_hilt(s):
    grip(s, 6, 17, [B[4], B[3], B[1]], [T[3], T[2], T[1]], 4, 1); x, y = s.xy(20, 0)
    s.arms(x, y, """
...444...
..43334..
..43..34.
..4...34.
.....433.
....4332.
..44332..
443332...
33322....
""", {str(i): T[i + 1] for i in range(5)}, {str(i): T[i] for i in range(5)}, "guard")
    gem(s, x - 2, y - 2, 4, PE, "pearl"); gem(s, *[v - 2 for v in s.xy(4, 0)], 4, PE, "pearl")
    s.rim({"blade": ("#5cc8c4", "#125064"), "guard": ("#1c7488", "#0f3e54"), "grip": ("#8a5424", "#5a3420"), "pearl": ("#6a64a0", "#4a4478", "first")})
CREST = [(22, -4), (26, -5), (34, -9), (36, -5), (40, -6), (48, -10), (50, -5), (54, -5), (62, -9), (64, -5), (68, -5), (75, -3)]
LO = [(22, 5), (36, 7), (52, 6), (64, 3), (75, -2)]


# 1: the blade as it was, and light and foam run down it from the hand to the point
def tide_1(t):
    s = Art(48); run = 28.0 * t / NW; lo = lambda a: round(curve(*LO)(a))
    def f(a, k, m, c):
        z = c - (-3 + 1.6 * math.sin((a - run) * .4488)); p = frac((a - run) / 14)
        if k <= 1: return T[5] if k == 0 or p < .72 else T[4]
        if k == 2: return T[4]
        if m == 0: return T[5] if frac((a - run) / 9.333) < .62 else T[3]
        if m == 1: return T[3] if p < .5 else T[2]
        if m == 2: return T[1]
        if 0 <= z < 1.6 and p < .55: return T[5] if p < .30 else T[4]
        if abs(z - 4) < 1: return T[1]
        return T[3] if z < 2 else T[2] if z < 6 else T[1]
    s.blade(23, 75, line(*CREST), lo, f, "blade")
    for i, (a, c) in enumerate(((37, -10), (39, -12), (51, -11), (53, -9), (65, -10), (67, -11))):
        g = (t + i * 5) % NW
        if g < 7: a_, c_ = a + g * .7, c - (1 if 1 < g < 5 else 0); a_ = int(a_); x, y = s.xy(a_ + (a_ + c_) % 2, c_); s.put(x, y, T[5] if g < 5 else T[3], "spray")
    drops(s, t, 77, -3); tide_hilt(s); return s
def drops(s, t, a, c, n=2):
    """What the point lets go."""
    for j in range(n):
        g = (t + j * NW // n) % NW
        if g < 9:
            aa, cc = round(a + g * 1.1), round(c + g * (.25 if j else .55)); aa += (aa + cc) % 2; s.put(*s.xy(aa, cc), T[5] if g < 5 else T[4] if g < 7 else T[3], "spray")
            if g < 6: s.put(*s.xy(aa - 1, cc - 1), T[3], "spray")


# 2: waves roll along it: the crests themselves run from the hand to the point, steep before and long behind, and the last one breaks there
def tide_2(t):
    s = Art(48); run = 28.0 * t / NW; ramp = lambda a: clamp((a - 22) / 9); L = 14.0
    def up(a):
        p = frac((a - run) / L); h = (p / .84) ** 1.35 if p < .84 else ((1 - p) / .16) ** .8; return -3.9 - .6 * ramp(a) + 1.9 * clamp((a - 62) / 13) - (4.6 - 2.4 * clamp((a - 60) / 15)) * ramp(a) * h
    low = smooth_((22, 4.4), (36, 6.4), (52, 5.6), (64, 3.2), (76, -2)); lo = lambda a: low(a) + 1.0 * ramp(a) * math.sin((a - run) * .4488 + 1)
    def f(a, k, m, c):
        z = c - (-3 + 1.7 * math.sin((a - run) * .4488 + 2.2)); p = frac((a - run) / L)
        if k == 0: return T[5]
        if k == 1: return T[5] if p > .35 else T[4]
        if k == 2: return T[4] if p > .2 else T[3]
        if m == 0: return T[5] if frac((a - run) / 7) < .6 else T[3]
        if m == 1: return T[3] if p < .5 else T[2]
        if m == 2: return T[1]
        if abs(z - 4) < 1: return T[1]
        return T[3] if z < 1.4 else T[2] if z < 6 else T[1]
    s.blade(22, 76, up, lo, f, "blade")
    for a in range(30, 78):                                                      # spray off each crest, where it is steepest
        p = frac((a - run) / L)
        if .80 <= p < .80 + 1 / L:
            c = up(a)
            n = int((a - run) // L) % 3; g = (a - 30) % 14
            for da, dc, w in (((1, -3, 0), (4, -2, 1), (2, -5, 3)), ((2, -2, 1), (0, -4, 2)), ((3, -3, 0), (1, -2, 2), (5, -4, 3)))[n]:
                if (g + w) % 4 == 0: continue
                aa, cc = a + da, round(c) + dc; aa += (aa + cc) % 2
                if s.xy(aa, cc) not in s.px: s.put(*s.xy(aa, cc), T[5] if w < 2 else T[4], "spray")
    p = frac((76 - run) / L)
    if p > .55 or p < .12:                                                       # the last one curls over
        for aa, cc in ((78, -4), (79, -3), (80, -2), (79, -1)): s.dot(aa + (aa + cc) % 2, cc, T[5], "blade")
    drops(s, t, 79, -2); tide_hilt(s); return s


# 3: a ribbon of water: all of it sways, its bands run, and it drips (on the screen; `drips`)
def tide_3(t):
    s = Art(48); q = 2 * math.pi * t / NW; run = 28.0 * t / NW; ramp = lambda a: clamp((a - 22) / 52); mid = lambda a: 4.6 * ramp(a) ** 1.4 * math.sin((a - 22) * .085 - q); crest = smooth_(*[(a, c) for a, c in ((22, -4), (30, -6), (44, -7), (58, -6), (68, -4.4), (76, -1))]); low = smooth_((22, 4.6), (36, 6.4), (52, 5.4), (64, 3.4), (76, 0))
    up = lambda a: mid(a) + crest(a) - 1.2 * math.sin((a - run) * .4488) * ramp(a); lo = lambda a: mid(a) + low(a) + .8 * math.sin((a - run) * .4488 + 2)
    def f(a, k, m, c):
        z = c - mid(a) - (-2.4 + 1.4 * math.sin((a - run) * .4488 + 1)); p = frac((a - run) / 14)
        if k == 0: return T[5]
        if k == 1: return T[5] if p < .5 else T[4]
        if m == 0: return T[4] if p < .6 else T[3]
        if m == 1: return T[2]
        if 0 <= z < 1.6: return T[5] if p < .4 else T[4] if p < .75 else T[3]
        if 4 <= z < 5.6 and p > .3: return T[1]
        return T[3] if z < 0 else T[2] if z < 6 else T[1]
    s.blade(22, 76, up, lo, f, "blade"); tide_hilt(s); return s
def drips(t, deg, long):
    """Drops off its lower side: (x, y from the hand where one leaves, how far it has fallen in its life of a round)."""
    c, n = math.cos(math.radians(deg)), math.sin(math.radians(deg)); return [(r * c, r * n + abs(c) * 3.0, (t + w) % NW) for r, w in ((17, 0), (26, 7), (35, 3), (44, 10), (50, 5))]


FIRE = [("As it is", s05.ember_b), ("1", ember_1), ("2", ember_2), ("3", ember_3)]
WATER = [("As it is", s08.tide_b), ("1", tide_1), ("2", tide_2), ("3", tide_3)]
if __name__ == "__main__":
    from PIL import ImageDraw, ImageFont
    import sys
    FB = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; Z = 5; W_ = 50 * Z; which = sys.argv[2]; rows = (FIRE if which == "fire" else WATER)[1:]; N = NF if which == "fire" else NW; cols = [0, 1, 2, 3, 4, 5, 6, 7] if which == "fire" else [0, 1, 2, 3, 5, 7, 9, 11]
    out = Image.new("RGB", (len(cols) * W_ + 10, len(rows) * W_ + 46), (98, 90, 92)); d = ImageDraw.Draw(out); d.text((10, 10), "Rough: %s" % sys.argv[3], font=ImageFont.truetype(FB, 24), fill=(246, 224, 160))
    for j, (n, g) in enumerate(rows):
        for i, t in enumerate(cols): im = g(t).image(); im = im.resize((im.width * Z, im.height * Z), Image.NEAREST); out.paste(im, (8 + i * W_, 44 + j * W_), im)
    out.save(sys.argv[1]); print(out.size)
