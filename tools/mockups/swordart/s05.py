# The Fifth Ember: four ways it might look, of which the owner chose B, living flame; as it burns, living.py. The others wait for another boss.
from lattice import *
C = hexs("2e2234 48343e 685058 927478 bfa09a"); F = hexs("8a1c22 cc3420 f4681e ffa030 ffd860 fff4bc"); O = hexs("2a2046 43346c 6a5498 a890d0 e8dcff")


# A: burnt wood that glows from inside
def ember_a():
    s = Art(38)
    up = lambda a: line((22, -4), (28, -6), (54, -6), (62, -4), (74, 0))(a); lo = lambda a: line((22, 4), (28, 6), (50, 6), (62, 4), (73, 0))(a)
    crack = {}
    # a crack from hand to point, with branches: the coals are where it is widest
    z = 0
    for a in range(24, 70):
        z = round(2.4 * math.sin(a * .42) + .8 * math.sin(a * 1.1)) if a < 60 else round(z * .7)
        crack[a] = z
    coals = (30, 38, 46, 54, 62)
    def f(a, k, m, c):
        if k == 0: return C[4]
        if m == 0: return C[0]
        d = abs(c - crack.get(a, 0)); near = min(abs(a - q) for q in coals); wide = 3 if near <= 1 else 2 if near <= 2 else 1 if near <= 3 else 0
        if d <= wide and a < 70: return F[5] if d == 0 and near <= 2 else F[4] if d <= 1 and near <= 2 else F[3] if d <= wide - 1 or near > 2 else F[2]
        if d == wide + 1: return F[1] if near <= 3 else C[1]
        if k <= 2: return C[3]
        if m <= 2: return C[1]
        return C[2]
    s.blade(23, 74, up, lo, f, "coal")
    for a, c in ((34, -6), (35, -5), (44, -6), (45, -5), (58, -5)): s.dot(a, c, C[1], "coal")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
......4..
.....44..
..4..543.
..44.543.
...4554..
..45543..
.45543...
45543....
5543.....
""", {str(i): F[i] for i in range(6)}, {str(i): F[i - 1] for i in range(1, 6)}, "fire")
    gem(s, x - 1, y - 1, 3, [F[2], F[3], F[4], F[5]], "fire")
    grip(s, 6, 17, [C[4], C[3], C[2]], [C[2], C[1], C[0]], 2, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, [F[1], F[2], F[4], F[5]], "fire")
    s.rim({"coal": ("#5a3a40", "#2e2234"), "fire": ("#b42c20", "#741c24"), "grip": ("#48343e", "#2e2234")})
    return s


# B: nothing but flame
def ember_b():
    s = Art(38)
    import math as M
    mid = lambda a: round(2.6 * M.sin((a - 22) * .30) * min(1, (a - 20) / 14)); wide = curve((22, 4), (32, 7), (48, 6), (62, 4), (75, 0))
    up = lambda a: mid(a) - round(wide(a)); lo = lambda a: mid(a) + round(wide(a))
    def f(a, k, m, c):
        d = abs(c - mid(a)) / max(1, wide(a))
        return F[5] if d < .28 else F[4] if d < .55 else F[3] if d < .8 else F[2] if m > 0 and k > 0 else F[1]
    s.blade(22, 74, up, lo, f, "fire")
    # tongues that lick off it, always up the screen
    def tongue(a, side, rows):
        c = (up if side < 0 else lo)(a); x, y = s.xy(a + (a + c) % 2, c); R = rows.strip("\n").split("\n")
        s.stamp(x, y - len(R) + 1, "\n".join(R), {str(i): F[i] for i in range(6)}, "fire", under=True)
    tongue(34, -1, "..2.\n..32\n.232\n2332\n332."); tongue(48, -1, ".2..\n.32.\n.232\n2332\n332."); tongue(60, -1, ".2.\n.32\n232\n33.")
    x, y = s.xy(30, 7); s.stamp(x - 3, y - 4, "2...\n32..\n332.\n2332\n.233", {str(i): F[i] for i in range(6)}, "fire", under=True)
    x, y = s.xy(46, 6); s.stamp(x - 3, y - 4, "2...\n32..\n232.\n2332\n.233", {str(i): F[i] for i in range(6)}, "fire", under=True)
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
    gem(s, x - 2, y - 2, 4, [F[1], F[2], F[4], F[5]], "fire")
    grip(s, 6, 17, [K[4], K[3], K[2]], [F[3], F[2], F[1]], 5, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): K[i] for i in range(5)}, "iron")
    s.rim({"fire": ("#d23a1e", "#8a1c22"), "iron": ("#48343e", "#2e2234"), "grip": ("#48343e", "#2e2234")})
    return s


# C: black glass with an edge that never cools
def ember_c():
    s = Art(38)
    pts_u = ((22, -5), (30, -6), (33, -7), (34, -5), (46, -6), (49, -7), (50, -5), (60, -4), (74, 1)); pts_l = ((22, 5), (36, 6), (54, 6), (64, 5), (73, 1))
    up, lo = line(*pts_u), line(*pts_l)
    def f(a, k, m, c):
        if m == 0: return F[5]
        if m == 1: return F[4]
        if m == 2: return F[2]
        if m == 3: return F[0]
        if k == 0: return O[4]
        z = (c * 2 + a) % 17
        if k <= 2: return O[3] if z < 9 else O[2]
        return O[1] if z < 11 else O[2]
    s.blade(23, 74, up, lo, f, "glass")
    for a, c in ((38, -3), (39, -2), (40, -1), (41, 0), (56, -3), (57, -2), (58, -1)): s.dot(a, c, O[3], "glass")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
.......4.
......43.
......43.
.....432.
....4332.
...4332..
.44332...
43332....
3322.....
""", {str(i): O[i] for i in range(5)}, {str(i): O[max(0, i - 1)] for i in range(5)}, "dark")
    gem(s, x - 2, y - 2, 4, [F[1], F[2], F[4], F[5]], "fire")
    grip(s, 6, 17, [O[3], O[2], O[1]], [F[3], F[2], F[1]], 5, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): O[i] for i in range(5)}, "dark")
    s.rim({"glass": ("#4a3a78", "#c0301e"), "dark": ("#43346c", "#2a2046"), "fire": ("#b42c20", "#741c24"), "grip": ("#43346c", "#2a2046")})
    return s


# D: five fires in a row on a bar of iron
def ember_d():
    s = Art(38); K = hexs("30283c 4c4458 746c80 a8a0b0 dcd6de ffffff")
    s.blade(22, 73, lambda a: 0 if a < 66 else 0, lambda a: 5 if a < 60 else round(5 - (a - 60) * 5 / 13), lambda a, k, m, c: K[5] if k == 0 else K[1] if m == 0 else K[4] if k == 1 else K[3] if k <= 3 else K[2], "iron")
    # the fires: each stands up the screen from the bar
    big = """
....2....
....32...
...232...
...2332..
..23432..
..234432.
.2345432.
.23455432
..2355432
...35543.
....554..
"""
    small = """
...2..
..232.
..2332
.23432
.2355.
...55.
"""
    for a, r in ((64, small), (55, big), (46, big), (37, big), (28, big)):
        x, y = s.xy(a, 0); R = r.strip("\n").split("\n"); s.stamp(x - (4 if r is big else 3), y - len(R) + 1, r, {str(i): F[i] for i in range(6)}, "fire", under=True)
    x, y = s.xy(20, 1)
    s.arms(x, y, "......44\n....4433\n...4332.\n..4332..\n.4332...\n4332....\n332.....", {str(i): K[i + 1] for i in range(5)}, {str(i): K[i] for i in range(5)}, "iron")
    grip(s, 6, 17, [C[4], C[3], C[2]], [F[3], F[2], F[1]], 5, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, [F[1], F[2], F[4], F[5]], "fire")
    s.rim({"iron": ("#5a5268", "#30283c", "first"), "fire": ("#c0301e", "#8a1c22"), "grip": ("#48343e", "#2e2234")})
    return s


ALL = [("A", ember_a), ("B", ember_b), ("C", ember_c), ("D", ember_d)]
if __name__ == "__main__":
    from show import sheet
    import sys
    sheet(sys.argv[1], sys.argv[2], [(n, f()) for n, f in ALL])
