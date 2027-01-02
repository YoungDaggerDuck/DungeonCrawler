# The Railcutter: four ways it might look, of which the owner chose B, the track. The others wait for another boss.
from lattice import *
S = hexs("2c3250 4a5474 7484a4 a6b6cc dae4f0 ffffff"); RU = hexs("6a2e24 a4502e d88444"); WD = hexs("3e2a2e 644036 906248 bc8c62"); L = hexs("a4481c f08c28 ffc44a ffe894 ffffff"); BR = hexs("6a3c20 a86a2c dca040 ffd878 fff2c0")


# A: a length of rail, ground to an edge
def rail_a():
    s = Art(38)
    up = lambda a: -7 if a < 62 else round(-7 + (a - 62) * 8 / 12); lo = lambda a: 7 if a < 68 else round(7 - (a - 68) * 6 / 6)
    def f(a, k, m, c):
        if a >= 62 and k <= 1: return S[5] if k == 0 else S[4]
        if c <= -5: return S[5] if c == -7 else S[4] if c == -6 else S[3]
        if c == -4: return S[1]
        if c >= 5: return S[4] if c == 5 else S[2] if c == 6 else S[1]
        if c == 4: return S[1]
        return S[2] if c < 1 else S[1] if (a * 7 + c * 3) % 19 > 2 else RU[0]
    s.blade(23, 74, up, lo, f, "rail")
    for a in (30, 40, 50, 60):
        x, y = s.xy(a, 0); s.stamp(x - 1, y - 1, "54.\n432\n.21", {str(i): S[i] for i in range(6)}, "rail"); s.put(x + 1, y + 1, S[0], "rail")
    for a, c, q in ((34, 2, 1), (35, 3, 0), (36, 2, 1), (45, -2, 1), (46, -1, 0), (54, 2, 1), (55, 3, 1), (56, 2, 0), (26, -2, 1), (27, -1, 1)): s.dot(a, c, RU[q], "rail")
    # a sleeper across it, and two spikes
    def wood(a, k, m, c):
        if k == 0 or a == 24: return WD[3] if c < 6 else WD[2]
        if m == 0 or a == 17: return WD[0]
        return WD[1] if (c + (a % 3)) % 6 == 0 else WD[2] if c < 0 else WD[1]
    s.blade(17, 24, lambda a: -13, lambda a: 13, wood, "wood")
    for c in (-9, 9):
        x, y = s.xy(21 - (21 + c) % 2, c); s.stamp(x - 1, y - 1, "54.\n432\n.21", {str(i): S[i] for i in range(6)}, "wood")
    grip(s, 6, 16, [WD[3], WD[2], WD[1]], [S[3], S[2], S[1]], 4, 2)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".54.\n5432\n4321\n.21.", {str(i): S[i] for i in range(6)}, "rail")
    s.rim({"rail": ("#5c6888", "#2c3250"), "wood": ("#4a3230", "#2e2028", "first"), "grip": ("#4a3230", "#2e2028")})
    return s


# B: the line itself, running to a point
def rail_b():
    s = Art(38)
    half = lambda a: 6 if a < 58 else round(6 * (1 - (a - 58) / 17))
    # sleepers first
    for a0 in range(26, 60, 6):
        n = min(9, half(a0) + 3)
        s.blade(a0, a0 + 2, lambda a: -n, lambda a: n, lambda a, k, m, c: WD[3] if k <= 1 else WD[0] if m <= 1 else WD[2] if a > a0 else WD[1], "wood")
    for side in (-1, 1):
        def u(a): return side * half(a) - (1 if a < 70 else 0)
        s.blade(22, 75, lambda a: u(a), lambda a: u(a) + (2 if a < 70 else 0 if a > 73 else 1), lambda a, k, m, c: (S[5], S[4], S[2])[min(2, k)] if side < 0 else (S[4], S[3], S[1])[min(2, k)], "rail")
    s.blade(66, 75, lambda a: -half(a), lambda a: half(a), lambda a, k, m, c: S[5] if k == 0 else S[1] if m == 0 else S[4] if c < 0 else S[2], "rail")
    # the lamp of a cart, where the line comes from
    x, y = s.xy(19, 0)
    s.arms(x, y, "......54\n.....543\n....5432\n...5432.\n..5432..\n.5432...\n5432....\n432.....", {str(i): S[i] for i in range(6)}, {str(i): S[i - 1] for i in range(1, 6)}, "iron")
    s.stamp(x - 4, y - 4, "..5444...\n.543333..\n54wWWw32.\n4wWWWwy32\n43WWwyy22\n43wwyyo21\n.33yyo21.\n..32221..\n...221...", {**{str(i): BR[max(0, i - 1)] for i in range(6)}, "w": L[3], "W": L[4], "y": L[2], "o": L[1]}, "lamp")
    grip(s, 5, 13, [WD[3], WD[2], WD[1]], [S[3], S[2], S[1]], 4, 1)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "54.\n432\n.21", {str(i): S[i] for i in range(6)}, "iron")
    s.rim({"rail": ("#5c6888", "#2c3250", "first"), "wood": ("#4a3230", "#2e2028"), "iron": ("#5c6888", "#2c3250"), "lamp": ("#8a5424", "#5a3420", "first"), "grip": ("#4a3230", "#2e2028")})
    return s


# C: a pick's head for a guard, a chisel for a blade
def rail_c():
    s = Art(38)
    up = lambda a: -5 if a < 64 else round(-5 + (a - 64) * 4 / 10); lo = lambda a: 5 if a < 64 else round(5 - (a - 64) * 4 / 10)
    def f(a, k, m, c):
        if a >= 66: return S[5] if c < 0 else S[4] if a > 72 else S[3]
        if k == 0: return S[5]
        if m == 0: return S[0]
        if k == 1: return S[4]
        if m == 1: return S[1]
        if abs(c) <= 1: return S[1] if c <= 0 else S[3]
        return S[3] if c < 0 else S[2]
    s.blade(23, 74, up, lo, f, "steel")
    for a in (28, 36, 44, 52, 60): s.dot(a, 0, RU[1], "steel"); s.dot(a + 1, -1, RU[2], "steel"); s.dot(a + 1, 1, RU[0], "steel")
    x, y = s.xy(21, 0)
    s.arms(x, y, """
4..........
44.........
.443.......
..4433.....
...4433....
...54433...
...544332..
....544332.
....554332.
...5544332.
.55544332..
5554433322.
544433322..
43333222...
""", {"5": S[5], "4": S[4], "3": S[3], "2": S[2]}, {"5": S[4], "4": S[3], "3": S[2], "2": S[1]}, "pick")
    gem(s, x - 2, y - 2, 5, [L[1], L[2], L[3], L[4]], "lamp")
    grip(s, 5, 16, [WD[3], WD[2], WD[1]], [RU[2], RU[1], RU[0]], 5, 2)
    s.stamp(*[v - 2 for v in s.xy(4, 0)], ".54.\n5432\n4321\n.21.", {str(i): S[i] for i in range(6)}, "steel")
    s.rim({"steel": ("#5c6888", "#2c3250"), "pick": ("#5c6888", "#2c3250"), "lamp": ("#a4481c", "#6a3020", "first"), "grip": ("#4a3230", "#2e2028")})
    return s


# D: teeth like the mill's own saw
def rail_d():
    s = Art(38)
    up = lambda a: -5 if a < 60 else round(-5 + (a - 60) * 5 / 15); lo = lambda a: 4 if a < 60 else round(4 - (a - 60) * 4 / 14)
    def f(a, k, m, c):
        if k == 0: return S[4]
        if k <= 2: return BR[2] if k == 1 else BR[1]
        if k == 3: return S[1]
        if m == 0: return S[2]
        return S[3] if c < 1 else S[2]
    s.blade(23, 75, up, lo, f, "steel")
    for a in range(27, 60, 7):
        c = up(a) + 1; c += (a + c) % 2; s.dot(a, c, BR[4], "steel"); s.dot(a - 1, c + 1, BR[0], "steel")
    # the teeth lean toward the point
    for a, n in ((32, 6), (42, 6), (52, 6), (62, 5), (70, 3)):
        c = lo(a) + 1; c += (a + c) % 2; x, y = s.xy(a, c)
        for j in range(n):
            for h in range(-1, n - j):
                q = (x - h, y + j)
                if q in s.px: continue
                s.put(*q, S[5] if j == 0 else S[4] if h == n - j - 1 else S[3] if j < 3 else S[2], "teeth")
    x, y = s.xy(19, 0)
    # a cog
    s.stamp(x - 6, y - 6, """
....43.32....
..4.4333.3...
..44333332...
44433333333..
.4433222333.2
4333244323322
433244443322.
333243332333.
.33324322222.
4333222223322
..333333222..
..3.3322.22..
....32.22....
""", {str(i): BR[max(0, i - 1)] if i != 2 else BR[0] for i in range(5)}, "cog")
    grip(s, 4, 12, [WD[3], WD[2], WD[1]], [BR[3], BR[2], BR[1]], 4, 1)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "54.\n432\n.21", {str(i): S[i] for i in range(6)}, "steel")
    s.rim({"steel": ("#5c6888", "#2c3250"), "teeth": ("#5c6888", "#343c5c"), "cog": ("#8a5424", "#5a3420", "first"), "grip": ("#4a3230", "#2e2028")})
    return s


ALL = [("A", rail_a), ("B", rail_b), ("C", rail_c), ("D", rail_d)]
