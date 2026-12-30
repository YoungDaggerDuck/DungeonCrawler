# Tidecutter three more ways, drawn when the owner asked for it to be better; he then kept the first (s08.py, B). They wait for another place.
from lattice import *
T = hexs("0d3c56 14607c 2090a4 46c0bc 92e6d2 d8fbee ffffff"); PE = hexs("8a84b4 cac6e8 f4f0ff ffffff"); B = hexs("6e4220 b0782e e8b244 ffde7c fff6cc")


def crest(l, c, k=1.0, foot=-7.0, open_=True):
    """One wave that breaks toward the point, from where its foot lies: its outline, and the line of its foam. k: how large; foot: where it begins to rise."""
    t = lambda pts: [(l + x * k, c - y * k) for x, y in pts]
    out = [(foot, -1.2), (foot * .5, .6), (-1, 2.6), (1.4, 5.0), (3.4, 7.2), (6.0, 8.4), (8.8, 7.8), (10.4, 5.8), (10.2, 3.6), (9.0, 3.4), (8.4, 4.8), (7.0, 5.2), (5.8, 4.2), (5.6, 2.4), (6.8, .4), (9, -1.4)]
    if not open_: out = out[:9] + [(10.2, 2.0), (11.6, .2), (13.4, -1.2)]
    foam = [(foot * .5, 1.0), (-1, 3.0), (1.4, 5.4), (3.4, 7.4), (6.0, 8.4), (8.6, 7.8), (10.0, 5.8), (9.8, 4.0)]; return bend(t(out), 4), bend(t(foam), 4)


def water(s, up, low, bands, part="blade"):
    """A blade of water between two edges (points along and across): bands of one tone each, that run along it; `bands` says of a place how deep it lies."""
    shape(s, up + low[::-1], bands, part, 12)


def caps(s, waves):
    for (l, c, k, foot) in waves: o, f = crest(l, c, k, foot, k > 1); shape(s, o, lambda l_, c_: T[3], "blade", 12)
def foams(s, waves):
    for (l, c, k, foot) in waves:
        o, f = crest(l, c, k, foot, k > 1); n = len(f); w = [(.8 + 1.9 * min(1, i / (n * .55))) * (k ** .5) for i in range(n)]
        # shade under where it curls over, then the foam
        if k > 1: stroke_(s, [(l + 5.6 * k, c - 3.4 * k), (l + 6.2 * k, c - .8 * k), (l + 8.6 * k, c + .9 * k)], 1.5, T[1], "blade", 12, only=("blade",))
        else: shape(s, bend([(l + a * k, c - b * k) for a, b in ((9.6, 4.6), (7.6, 5.4), (5.6, 4.2), (5.4, 1.8), (7.4, .6), (9.6, 1.6))], 4, True), T[0], "blade", 12); stroke_(s, [(l + 5.0 * k, c - 3.6 * k), (l + 5.4 * k, c - 1.2 * k), (l + 7.6 * k, c + .2 * k), (l + 10.4 * k, c - .4 * k)], 1.2, T[1], "blade", 12, only=("blade",))
        stroke_(s, [(a + .2, b + 1.7 * k ** .5) for a, b in f[3:-6]], 1.5, T[4], "blade", 12, only=("blade",)); stroke_(s, f, w, T[6], "blade", 11)
def drops(s, where):
    for l, c, q in where: a, k = round(l * R2), round(c * R2); s.put(*s.xy(a + (a + k) % 2, k), T[q], "drop")


# 1: three waves run up its back, each a little larger, and it is sharp where they are going
def one():
    s = Art(42, 46); W = ((20.5, -2.0, .74, -7), (31, -2.4, .86, -8), (42.6, -2.2, .96, -9))
    low = bend([(13, 4.4), (20, 6.4), (30, 7.0), (40, 5.8), (49, 2.4), (56, -3.4)], 6); up = bend([(13, -3.4), (20, -3.2), (30, -3.4), (40, -3.4), (49, -3.6), (56, -3.4)], 6)
    caps(s, W); water(s, up, low, lambda l, c: (lambda z: T[3] if z < -.6 else T[2] if z < 2.4 else T[1] if z < 5.2 else T[2])(c + .9 * math.sin(l * .30) + max(0, l - 34) ** 2 * .008))
    stroke_(s, low, 1.5, lambda l, c: T[5], "blade", 11, only=("blade",)); foams(s, W); drops(s, ((33.4, -10.2, 6), (45, -11.2, 6), (47.4, -11.8, 5), (54.6, -9.6, 6), (24, -8.6, 5))); hilt(s); return s


def hilt(s):
    x, y = s.xy(16, 0)
    s.arms(x, y, """
...55....
..5445...
..4..44..
.....34..
.....34..
....334..
...3334..
.33334...
23333....
2222.....
""", {str(i): T[i] for i in range(7)}, {str(i): T[max(0, i - 1)] for i in range(7)}, "guard"); gem(s, x - 2, y - 2, 5, PE, "pearl")
    grip(s, 4, 12, [B[4], B[3], B[1]], [T[3], T[2], T[1]], 4, 1); gem(s, *[v - 2 for v in s.xy(3, 0)], 4, PE, "pearl")
    s.rim({"blade": ("#5fcabf", "#0e4258"), "guard": ("#14607c", "#0c3448"), "grip": ("#8a5424", "#5a3420"), "pearl": ("#6a64a0", "#4a4478", "first"), "drop": ("#14607c", "#14607c")})


# 2: one great wave, and it breaks at the point
def two():
    s = Art(43, 44)
    back_ = bend([(13, -3.4), (20, -5.4), (28, -8.0), (36, -10.0), (43, -10.6), (49.4, -9.0), (53.4, -5.0), (54.0, -.4), (52.0, 2.6)], 6); hollow = bend([(52.0, 2.6), (51.6, .2), (50.0, -2.8), (46.6, -4.4), (43.2, -3.4), (42.0, -.2), (43.4, 3.0)], 6); low = bend([(43.4, 3.0), (38, 5.4), (30, 6.6), (21, 6.2), (13, 4.2)], 6)
    def body(l, c):
        z = c - (3.4 - 5.0 * (max(0, l - 13) / 38) ** 1.4) + .8 * math.sin(l * .32); return T[1] if z > 1.8 else T[2] if z > -1.4 else T[3] if z > -4.6 else T[4]
    shape(s, back_ + hollow[1:] + low[1:], body, "blade", 12); stroke_(s, hollow[6:-3], 1.6, T[1], "blade", 11, only=("blade",)); stroke_(s, low, 1.5, T[5], "blade", 11, only=("blade",))
    m = len(back_) - 6; stroke_(s, back_[6:], [1.0 + 2.6 * i / m for i in range(m)], T[6], "blade", 11)
    # fingers of foam where it breaks
    for l, c, r in ((52.6, 3.2, 1.6), (54.8, .6, 1.3), (49.8, 1.6, 1.1), (55.0, -4.0, 1.3), (51.6, -8.4, 1.4), (45.6, -11.4, 1.4), (39.4, -11.2, 1.2), (33, -10.0, 1.1)): shape(s, [(l + r * math.cos(q * .785), c + r * math.sin(q * .785)) for q in range(8)], T[6], "blade", 11)
    drops(s, ((47.0, 1.2, 6), (49.6, 6.2, 6), (46.2, 5.4, 5), (54.6, 6.4, 6), (36.4, -13.0, 6), (43.0, -14.0, 6), (57.4, -2.0, 5))); hilt(s); return s


# 3: one long wave that rises from the hand and turns over once, and a slim point beyond it
def three():
    s = Art(41, 42); W = ((33.5, -2.2, 1.14, -16),)
    low = bend([(13, 3.6), (20, 5.0), (30, 5.6), (40, 4.8), (49, 2.0), (56, -3.0)], 6); up = bend([(13, -3.2), (20, -3.0), (30, -3.0), (40, -2.8), (49, -3.0), (56, -3.0)], 6)
    caps(s, W); water(s, up, low, lambda l, c: (lambda z: T[4] if z < -4.6 else T[3] if z < -.8 else T[2] if z < 2.0 else T[1])(c + .8 * math.sin(l * .28 + 1) + max(0, l - 38) ** 2 * .008))
    stroke_(s, low, 1.5, T[5], "blade", 11, only=("blade",)); stroke_(s, up[-14:], 1.3, T[5], "blade", 11, only=("blade",)); foams(s, W); drops(s, ((39, -13.4, 6), (42.4, -13.8, 5), (47.8, -10.6, 6), (49.8, -8.0, 6), (30, -8.6, 5))); hilt(s); return s


ALL = [("1", one), ("2", two), ("3", three)]
