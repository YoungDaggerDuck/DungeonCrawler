# Honeysting: four ways it might look, of which the owner chose A, the bee. The others wait for another boss.
from lattice import *
H = hexs("6e2c12 b0581a ee9a2a ffc84c ffea98 fffce8"); D = hexs("2e1a1e 4e2c26 74452e 9c6a40"); W = hexs("6c9cc8 a8d0f0 dcf2ff ffffff"); WX = hexs("8a4a1c c8842c f0b848 ffe08a"); WOOD = hexs("4a2a28 7a4632 a86c42 d09a5c")


def wing(s, x, y, rows, dark=False, turn=False):
    R = rows.strip("\n").split("\n"); t = {"0": W[0], "1": W[0] if dark else W[1], "2": W[1] if dark else W[2], "3": W[2] if dark else W[3]}
    if turn: s.arms  # (kept simple: turned below)
    s.stamp(x, y, "\n".join(R), t, "wing", under=True)


def turned(rows): R = rows.strip("\n").split("\n"); n = max(map(len, R)); R = [r.ljust(n, ".") for r in R]; return "\n".join("".join(R[j][i] for j in range(len(R))) for i in range(n))


# A: a bee, from the far end: its sting the blade
def honey_a():
    s = Art(38)
    x, y = s.xy(20, 0)
    big = """
....333..
..332223.
.32213223
.32132213
322132223
321322123
32132213.
3132223..
332233...
.333.....
"""
    # wings up and wings to the left, folded toward the sting
    s.stamp(x + 1, y - 13, big, {"1": W[1], "2": W[2], "3": W[3]}, "wing"); s.stamp(x - 13, y + 1, turned(big), {"1": W[0], "2": W[1], "3": W[2]}, "wing")
    # the sting
    w = line((34, 4), (46, 3), (62, 2), (75, 0))
    def f(a, k, m, c):
        t = (a - 34) / 40
        r = (H[5], H[4], H[3], H[2], H[1]) if t < .3 else (H[4], H[3], H[2], H[1], H[0]) if t < .62 else (H[3], H[2], H[1], H[0], D[1])
        if t > .85: r = (H[2], D[3], D[2], D[1], D[0])
        i = 0 if k == 0 else 4 if m == 0 else 1 if c < 0 else 2 if c < 1 else 3
        return r[i]
    s.blade(32, 75, lambda a: -w(a), lambda a: w(a), f, "sting")
    # its body, in rings
    b = line((20, 4), (24, 6), (30, 6), (36, 4), (39, 3))
    def body(a, k, m, c):
        z = (a + abs(c) // 3 - 20) % 8; ye = z < 4
        r = (H[5], H[3], H[2], H[1]) if ye else (D[3], D[2], D[1], D[0])
        return r[0] if k == 0 else r[3] if m <= 1 else r[1] if c < 1 else r[2]
    s.blade(21, 39, lambda a: -b(a), lambda a: b(a), body, "body")
    # its shoulders, all fur
    s.stamp(x - 2, y - 2, ".443..\n44333.\n433332\n333322\n.33221\n..221.", {str(i): H[i] for i in range(6)}, "fur")
    grip(s, 6, 15, [D[3], D[2], D[0]], [H[4], H[3], H[2]], 4, 1)
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [H[1], H[2], H[3], H[5]], "fur")
    s.rim({"sting": ("#b0581a", "#5a2612"), "body": ("#8a4a1c", "#3a2018"), "fur": ("#a8541c", "#5a2612", "first"), "wing": ("#6c9cc8", "#48709c"), "grip": ("#4e2c26", "#2e1a1e")})
    return s


# B: a comb full of honey, and it runs over
def honey_b():
    s = Art(38)
    up = lambda a: line((22, -5), (30, -7), (56, -7), (66, -5), (75, 0))(a); lo = lambda a: line((22, 5), (30, 7), (54, 7), (65, 5), (74, 0))(a)
    # cells of six sides, five pixels broad and four high, every other row half a cell on
    CELL = {0: ".xxx.", 1: "xxxxx", 2: "xxxxx", 3: ".xxx."}
    def f(a, k, m, c):
        x, y = s.xy(a, c)
        if k == 0: return H[4]
        if m == 0: return WX[0]
        row = (y + 40) // 4; iy = (y + 40) % 4; ix = (x + (3 if row % 2 else 0) + 60) % 6
        if ix > 4 or CELL[iy][ix] == ".": return WX[3] if c < -3 else WX[2] if c < 3 else WX[1]
        if (ix, iy) == (1, 1): return H[5]
        if iy == 0 or ix == 0: return H[1] if c < 4 else H[0]
        if iy == 3 or ix == 4: return H[3] if c < 4 else H[2]
        return H[2] if c < 4 else H[1]
    s.blade(23, 75, up, lo, f, "comb")
    for a, c, n, w in ((32, 8, 6, 2), (43, 8, 4, 1), (53, 8, 7, 2), (63, 6, 3, 1)):
        x, y = s.xy(a + (a + c) % 2, c)
        for i in range(n):
            for j in range(w): s.put(x + j, y + i, H[4] if j == 0 and i < n - 2 else H[3] if i < n - 1 else H[2], "honey")
        s.put(x, y + n - 1, H[5], "honey")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
......443
.....4332
.....332.
....4322.
...4332..
.44332...
43332....
3322.....
""", {str(i): WOOD[max(0, i - 1)] for i in range(5)}, {str(i): WOOD[max(0, i - 2)] for i in range(5)}, "wood")
    s.stamp(x + 1, y - 7, ".543\n5432\n432.\n3...", {str(i): H[i] for i in range(6)}, "honey")
    gem(s, x - 2, y - 2, 4, [H[1], H[2], H[4], H[5]], "honey")
    grip(s, 7, 17, WOOD[::-1][:3], [H[4], H[3], H[2]], 5, 1)
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [H[1], H[2], H[4], H[5]], "honey")
    s.rim({"comb": ("#a8641c", "#6a3414"), "honey": ("#b0581a", "#7a3414", "first"), "wood": ("#5a3430", "#3a2228"), "grip": ("#5a3430", "#3a2228")})
    return s


# C: a straw hive for a guard, and what guards it
def honey_c():
    s = Art(38)
    w = line((32, 3), (54, 3), (64, 2), (75, 0))
    def f(a, k, m, c):
        if k == 0: return H[5]
        if m == 0: return H[0]
        if a > 66: return D[2] if c < 1 else D[1]
        return H[4] if c < 0 else H[2] if c < 2 else H[1]
    s.blade(32, 75, lambda a: -w(a), lambda a: w(a), f, "sting")
    b = lambda a: line((16, 9), (20, 10), (26, 9), (31, 7), (35, 4), (37, 2))(a)
    def hive(a, k, m, c):
        z = (a - 16) % 4
        q = 3 if k <= 1 else 2 if c < 1 else 1 if m > 1 else 0
        if z == 0: q = max(0, q - 1)
        return (WX[0], WX[1], WX[2], WX[3])[q] if not (z == 2 and q == 3) else "#fff0b8"
    s.blade(16, 37, lambda a: -b(a), lambda a: b(a), hive, "hive")
    x, y = s.xy(21, 0); s.stamp(x - 2, y - 2, ".00.\n0000\n0000\n.00.", {"0": D[0]}, "hive"); s.put(x - 2, y - 1, D[1], "hive")
    # two bees about it
    for bx, by in ((x + 7, y - 9), (x - 11, y + 4)):
        s.stamp(bx, by, ".w.w\n.ww.\nyDyD\n.yD.", dict(w=W[2], y=H[3], D=D[1]), "bee", under=True)
    grip(s, 6, 15, WOOD[::-1][:3], [H[4], H[3], H[2]], 5, 1)
    s.stamp(*[v - 1 for v in s.xy(4, 0)], "43.\n332\n.21", {str(i): H[i] for i in range(6)}, "sting")
    s.rim({"sting": ("#b0581a", "#5a2612"), "hive": ("#a8641c", "#6a3414"), "grip": ("#5a3430", "#3a2228"), "bee": ("#6a4a3a", "#4e2c26")})
    return s


# D: the queen's own needle, her crown for a guard
def honey_d():
    s = Art(38)
    s.blade(28, 75, lambda a: -3 if a < 56 else -2 if a < 66 else -1 if a < 72 else 0, lambda a: 3 if a < 54 else 2 if a < 64 else 1 if a < 70 else 0, lambda a, k, m, c: H[5] if k == 0 else H[0] if m == 0 else (D[2] if c < 0 else D[1]) if a > 68 else H[4] if c < 0 else H[3] if c == 0 else H[1], "sting")
    G = GOLD
    # the crown: a band, and five points toward the sting
    def crown(a, k, m, c):
        if a <= 21: return G[4] if a == 21 and c < 4 else G[3] if c < -3 else G[1] if c > 5 else G[2]
        return G[4] if k == 0 else G[1] if m == 0 else G[3] if c < 2 else G[2]
    s.blade(17, 23, lambda a: -11, lambda a: 11, crown, "crown")
    for c0, n in ((-10, 8), (-5, 6), (5, 6), (10, 8)):
        for a in range(23, 23 + n + 1):
            r = max(0, 2 - (a - 23) * 2 // n) if a < 23 + n else 0
            for c in range(c0 - r, c0 + r + 1):
                if (a + c) % 2 == 0: s.dot(a, c + (0), G[4] if c < c0 else G[3] if c == c0 else G[1], "crown")
        x, y = s.xy(23 + n + (n + 23 + c0) % 2, c0); s.stamp(x - 1, y - 1, "rR\nRr", dict(R="#ff6a78", r="#ffd0d0") if c0 < 0 else dict(R="#c02c48", r="#ff6a78"), "gem")
    for c in (-7, 0, 7):
        x, y = s.xy(20 - (20 + c) % 2, c); s.put(x, y, "#8af0d8" if c else "#ff6a78", "crown"); s.put(x, y - 1, "#e4fff8" if c else "#ffd0d0", "crown")
    # stripes on what she is held by
    for a in range(5, 17):
        for c in (-1, 0, 1):
            if (a + c) % 2 == 0: s.dot(a, c, ((H[5], H[3], H[1]) if (a // 3) % 2 else (D[3], D[2], D[0]))[c + 1], "grip")
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [G[1], G[2], G[3], G[4]], "crown")
    s.rim({"sting": ("#b0581a", "#5a2612"), "crown": ("#8a5424", "#5a3420"), "gem": ("#8a2038", "#5a1830", "first"), "grip": ("#4e2c26", "#2e1a1e")})
    return s


ALL = [("A", honey_a), ("B", honey_b), ("C", honey_c), ("D", honey_d)]
