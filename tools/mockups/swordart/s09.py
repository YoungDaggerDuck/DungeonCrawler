# Petalfall: four ways it might look, of which the owner chose B, a flowering branch. The others wait for another boss.
from lattice import *
P = hexs("8a2c62 c44a86 f082ae ffb0cc ffdce8 fff8fb"); WD = hexs("3a2434 5c3a46 8a5c60 bc9086"); PL = hexs("3c2044 5e3466 8c5490"); LF = hexs("3c6a3c 6ca84c b4e074")


def pale(a, k, m, c, mid):
    # A blade as pale as the blossom, rose where it was hardened.
    wave = (0, 0, 1, 1, 1, 0)[(a // 2) % 6]
    if k == 0: return "#ffffff"
    if m == 0: return P[2]
    if m <= 1 + wave: return P[3]
    return P[5] if k == 1 else P[4]


# A: slim and bent, a blossom before the hand
def petal_a():
    s = Art(38)
    mid = curve((22, 2), (40, 2), (58, -2), (75, -11)); w = curve((22, 2.6), (60, 2.4), (70, 1.8), (76, 0))
    s.blade(24, 75, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), lambda a, k, m, c: pale(a, k, m, c, mid), "blade")
    for a in range(5, 19):
        for c in (-1, 0, 1):
            if (a + c) % 2 == 0: s.dot(a, c, (P[4] if c < 0 else P[3]) if a % 6 in (0, 1) and c <= 0 else PL[1 - c] if c >= 0 else PL[2], "grip")
    # a ribbon at the end of it
    x, y = s.xy(5, 0); s.stamp(x - 9, y - 1, ".......443\n.44..4332.\n4334332...\n.2.332....\n...22.....", {str(i): P[i] for i in range(6)}, "ribbon", under=True)
    blossom(s, *s.xy(21, 1), 5.6, P[:5], -45 + 180)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"blade": ("#d8689c", "#8a2c62"), "grip": ("#4a2852", "#321a3a"), "bloom": ("#c44a86", "#7c2458", "first"), "gold": ("#8a5424", "#5a3420"), "ribbon": ("#a83c74", "#7c2458")})
    return s


# B: a branch that never stopped flowering
def petal_b():
    s = Art(38)
    mid = curve((22, 0), (44, 1), (60, 0), (76, -4)); w = curve((22, 3), (36, 4.4), (56, 4), (68, 2.6), (76, 0))
    s.blade(24, 75, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), lambda a, k, m, c: pale(a, k, m, c, mid), "blade")
    # the branch: hilt, then along the back of the blade
    way = curve((3, 1), (10, -1), (18, 0), (26, -5), (36, -6), (46, -5), (56, -7)); th = line((3, 2), (18, 2), (30, 1.4), (48, 1), (56, 0))
    s.blade(3, 56, lambda a: round(way(a) - th(a)), lambda a: round(way(a) + th(a)), lambda a, k, m, c: WD[3] if k == 0 and a % 5 else WD[0] if m == 0 else WD[2] if k <= 1 else WD[1], "branch")
    # twigs
    for a, c, n, side in ((22, 3, 5, 1), (40, -7, 4, -1), (14, 2, 3, 1)):
        x, y = s.xy(a + (a + c) % 2, c)
        for i in range(n): s.put(x - (i if side > 0 else 0), y + (0 if side > 0 else -i), WD[2] if i % 2 else WD[1], "branch")
    blossom(s, *s.xy(22, -3), 4.6, P[:5], 100); blossom(s, *s.xy(36, -9), 3.6, P[:5], -60); blossom(s, s.xy(24, 8)[0], s.xy(24, 8)[1], 3.6, P[:5], 30)
    for a, c in ((50, -9), (15, 5), (56, -8)):
        x, y = s.xy(a + (a + c) % 2, c); s.stamp(x, y, "43\n32", {str(i): P[i] for i in range(6)}, "bloom")
    s.rim({"blade": ("#d8689c", "#8a2c62"), "branch": ("#4a2e3c", "#2e1c2c"), "bloom": ("#c44a86", "#7c2458", "first")})
    return s


# C: petal upon petal, up one side and along the other
def petal_c():
    s = Art(38)
    # a petal that points up; and the same one lying to the left
    BIG = "..33..\n.3443.\n.3444.\n345443\n344432\n344432\n334322\n.33221\n..211."; MID = "..3..\n.344.\n3454.\n34443\n34432\n34432\n.3321\n..21."; SMALL = ".33.\n3453\n3443\n3443\n3432\n.321\n..1."
    turn_ = lambda r: "\n".join("".join(q[k] for q in r.split("\n")) for k in range(max(map(len, r.split("\n")))))
    tu = {str(i): P[i] for i in range(6)}; tl = {str(i): P[max(1, i - 1)] for i in range(6)}
    # from the point back to the hand, each over the one before
    for n, (a, r) in enumerate(((64, SMALL), (57, SMALL), (50, MID), (42, MID), (34, BIG), (27, MID))):
        x, y = s.xy(a + a % 2, 0); h = len(r.split("\n")); w = max(map(len, r.split("\n")))
        s.stamp(x - h + 1, y - 1, turn_(r), tl, "l%d" % (n % 2)); s.stamp(x - 1, y - h + 1, r, tu, "u%d" % (n % 2))
        for i in range(4): s.put(x + i, y + i, P[1] if i > 1 else P[2], "u%d" % (n % 2))
    # the last of them is the point
    s.blade(64, 75, lambda a: -line((64, 1), (68, 3), (71, 2), (75, 0))(a), lambda a: line((64, 1), (68, 3), (71, 2), (75, 0))(a), lambda a, k, m, c: P[5] if k == 0 or a > 72 else P[2] if m == 0 else P[4] if c <= 0 else P[3], "tip")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
...221...
..2332...
..2322...
..3221...
...21....
.222.....
221......
11.......
""", dict(zip("0123", LF[:1] + LF)), dict(zip("0123", LF[:1] + LF[:1] + LF[:2])), "leaf")
    blossom(s, x, y, 3.6, P[:5], 20)
    grip(s, 5, 16, [WD[3], WD[2], WD[1]], [LF[2], LF[1], LF[0]], 6, 1)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "43.\n332\n.21", {str(i): P[i] for i in range(6)}, "bloom")
    ed = ("#d8689c", "#94326a"); s.rim({"l0": ed, "l1": ed, "u0": ed, "u1": ed, "tip": ed, "leaf": ("#3c6a3c", "#274a30"), "grip": ("#4a2e3c", "#2e1c2c"), "bloom": ("#c44a86", "#7c2458", "first")})
    return s


# D: a needle out of an opening flower, petals on its wind
def petal_d():
    s = Art(38)
    s.blade(26, 75, lambda a: -2 if a < 66 else -1 if a < 72 else 0, lambda a: 2 if a < 62 else 1 if a < 70 else 0, lambda a, k, m, c: "#ffffff" if c <= -1 else P[4] if c == 0 else P[2] if c == 1 else P[1], "blade")
    # the cup
    def ww(a): return line((16, 2), (20, 6), (26, 8), (31, 10))(a)
    def cup(a, k, m, c):
        fold = abs(c) in (3, 4)
        if a >= 30: return P[5] if c < 5 else P[4]
        if k == 0: return P[5]
        if m == 0: return P[1]
        if fold: return P[2] if c < 0 else P[1]
        t = (a - 16) / 15
        return (P[3], P[4])[t > .55] if c < 0 else (P[2], P[3])[t > .55]
    def top(a):  # its edge: three petals' tips
        return a
    for a in range(16, 35):
        for c in range(-11, 12):
            if (a + c) % 2: continue
            lip = 32 - abs(((c + 11) % 7.4) - 3.7) * .9
            if a > lip or abs(c) > ww(min(a, 31)): continue
            k, m = c + ww(min(a, 31)), ww(min(a, 31)) - c
            s.dot(a, c, P[5] if a > lip - 2 else cup(a, k, m, c), "cup")
    s.blade(26, 40, lambda a: -1, lambda a: 1, lambda a, k, m, c: None if s.xy(a, c) in s.px and s.px[s.xy(a, c)][1] == "cup" and a < 31 else "#ffffff" if c <= 0 else P[2], "blade")
    # green that holds it
    for a in range(14, 19):
        for c in range(-3, 4):
            if (a + c) % 2 == 0 and abs(c) <= (a - 13): s.dot(a, c, LF[2] if c < -1 else LF[1] if c < 2 else LF[0], "leaf")
    grip(s, 5, 14, [LF[2], LF[1], LF[0]], [P[4], P[3], P[2]], 5, 1)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    for a, c, w in ((44, -8, 0), (52, 7, 1), (60, -6, 2), (66, 5, 0), (38, 9, 3)):
        x, y = s.xy(a + (a + c) % 2, c); petal(s, x - 1, y - 1, P, w)
    s.rim({"blade": ("#d8689c", "#8a2c62"), "cup": ("#d8689c", "#7c2458", "first"), "leaf": ("#3c6a3c", "#274a30"), "grip": ("#3c6a3c", "#274a30"), "gold": ("#8a5424", "#5a3420"), "bloom": ("#c44a86", "#94326a")})
    return s


ALL = [("A", petal_a), ("B", petal_b), ("C", petal_c), ("D", petal_d)]
