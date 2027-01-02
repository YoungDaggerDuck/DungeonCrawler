# Gulper: four ways it might look, of which the owner chose A, a sword it swallowed. The others wait for another boss.
from lattice import *
J = hexs("1b5a3a 2b8a46 4cc452 8ae870 ccffac ffffff"); WOOD = hexs("4a2a28 7a4632 a86c42 d09a5c"); GREY = hexs("41706a 6fa596 a8d8bc e0fbe0"); RED = hexs("6a1830 c02c48 ff6a78 ffd0d0")


def drip(s, a, c, n, wide=1):
    # What runs down, runs down as one sees it.
    x, y = s.xy(a + (a + c) % 2, c)
    for i in range(n):
        for w in range(wide): s.put(x + w, y + i, J[3] if w == 0 and i < n - 1 else J[1] if i == n - 1 else J[2], "jelly")
    s.put(x, y + n - 1, J[4], "jelly")


def jelly(s, a0, a1, up, lo, deep=1):
    def f(a, k, m, c):
        if k == 0: return J[4]
        if m == 0: return J[1]
        if k == 1: return J[3]
        if m == 1: return J[1]
        return J[2]
    s.blade(a0, a1, up, lo, f, "jelly")


# A: a sword it swallowed, still in there
def gulper_a():
    s = Art(38)
    up = lambda a: {0: -6, 1: -6, 2: -7, 3: -7, 4: -7, 5: -6}[(a // 3) % 6] if a < 56 else line((56, -6), (64, -5), (74, 0))(a); lo = lambda a: {0: 6, 1: 7, 2: 7, 3: 6, 4: 6, 5: 7}[(a // 3) % 6] if a < 54 else line((54, 6), (63, 5), (73, 0))(a)
    jelly(s, 22, 74, up, lo)
    w = line((22, 3), (56, 3), (64, 0))
    def steel(a, k, m, c):
        if m == 0: return J[0]
        if k == 0: return GREY[3]
        return GREY[2] if c <= 0 else GREY[1] if c < 2 else GREY[0]
    s.blade(22, 64, lambda a: -w(a), lambda a: w(a) + 1, steel, "jelly")
    # light on the jelly, and bubbles in it
    for a, c in ((30, -4), (31, -5), (32, -4), (33, -5), (34, -4), (44, -4), (45, -5), (46, -4), (58, -4), (59, -3)): s.dot(a, c, J[5], "jelly")
    for a, c in ((38, 5), (52, 5), (62, -2)): x, y = s.xy(a + (a + c) % 2, c); s.put(x, y, J[4], "jelly"); s.put(x + 1, y, J[3], "jelly"); s.put(x, y + 1, J[3], "jelly"); s.put(x + 1, y + 1, J[0], "jelly")
    drip(s, 30, 7, 5, 2); drip(s, 42, 7, 3); drip(s, 52, 6, 6, 2)
    grip(s, 7, 18, WOOD[::-1][:3], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    x, y = s.xy(20, 0)
    s.arms(x, y, """
......44.
.....4332
.....332.
....432..
...4332..
.44332...
43332....
3322.....
""", *[{str(i): GOLD[i - d] if i - d >= 0 else GOLD[0] for i in range(5)} for d in (0, 1)], "gold")
    gem(s, x - 2, y - 2, 4, RED, "gold")
    # a bit of it has run over the guard
    s.stamp(x + 1, y - 6, ".43\n4332\n332.\n.2..", {str(i): J[i] for i in range(6)}, "jelly")
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"jelly": ("#2f8a4a", "#18463a", "first"), "grip": ("#4a2a28", "#33202a"), "gold": ("#8a5424", "#5a3420")})
    return s


# B: what it ate: coins and a ruby, and the lid of the chest for a guard
def gulper_b():
    s = Art(38)
    up = lambda a: line((22, -5), (30, -6), (44, -7), (58, -8), (66, -6), (74, 0))(a); lo = lambda a: line((22, 5), (30, 6), (44, 7), (56, 8), (66, 6), (73, 0))(a)
    jelly(s, 24, 74, up, lo)
    coin = "442.\n4332\n3421\n.21."; C = {"4": GOLD[4], "3": GOLD[3], "2": GOLD[2], "1": GOLD[1]}
    for a, c in ((33, 1), (45, -2), (55, 3)):
        x, y = s.xy(a + (a + c) % 2, c); s.stamp(x - 2, y - 1, "." + "0000\n0....\n0....\n.0...".replace("0", "d")[1:], {"d": J[0]}, "jelly"); s.stamp(x - 1, y - 2, coin, C, "jelly")
    x, y = s.xy(63, -1); gem(s, x - 1, y - 2, 4, RED, "jelly")
    for a, c in ((36, -5), (37, -4), (38, -5), (39, -4), (40, -5), (50, -6), (51, -5), (52, -6), (53, -5), (62, -5), (63, -4)): s.dot(a, c, J[5], "jelly")
    for a, c in ((40, 5), (50, 5), (28, -3)): x, y = s.xy(a + (a + c) % 2, c); s.put(x, y, J[4], "jelly"); s.put(x + 1, y, J[1], "jelly")
    drip(s, 38, 7, 5, 2); drip(s, 50, 8, 3)
    # the lid
    def lid(a, k, m, c):
        z = abs(c)
        if z in (13, 12, 5, 4): return GOLD[4] if a == 25 else GOLD[3] if c < 0 else GOLD[2] if a > 19 else GOLD[1]
        if a >= 25: return WOOD[3]
        if a <= 19: return WOOD[0]
        return WOOD[2] if c < 0 else WOOD[1]
    s.blade(19, 25, lambda a: -13, lambda a: 13, lid, "wood")
    x, y = s.xy(22, 0); s.stamp(x - 2, y - 2, ".44..\n4332.\n43013\n.3022\n..32.", {**{str(i): GOLD[i] for i in range(5)}, "0": "#4a2a28"}, "gold")
    grip(s, 7, 18, WOOD[::-1][:3], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"jelly": ("#2f8a4a", "#18463a"), "wood": ("#5a3430", "#3a2228"), "grip": ("#4a2a28", "#33202a"), "gold": ("#8a5424", "#5a3420")})
    return s


# C: it looks at you
def gulper_c():
    s = Art(38)
    mid = curve((20, 0), (40, 0), (58, 1), (74, -5)); w = curve((18, 6), (26, 9), (36, 8.4), (52, 6), (64, 4), (75, 0))
    up = lambda a: round(mid(a) - w(a)); lo = lambda a: round(mid(a) + w(a))
    def f(a, k, m, c):
        if k == 0: return J[4]
        if m == 0: return J[1]
        if k <= 2: return J[3]
        if m <= 3: return J[1]
        return J[2]
    s.blade(18, 74, up, lo, f, "jelly")
    for a, c in ((30, -7), (31, -6), (32, -7), (33, -6), (34, -7), (35, -6), (31, -8), (33, -8), (48, -4), (49, -5), (50, -4), (51, -5), (52, -4), (64, -2), (65, -3)): s.dot(a, c, J[5], "jelly")
    for a, c in ((26, -4), (26, 4)):
        x, y = s.xy(a, c); s.stamp(x - 1, y - 1, "ddd\ndwd\nddd".replace("w", "w") if False else "dwd.\nwddd\ndddd\n.dd.", dict(d="#173a34", w="#ffffff"), "jelly")
    for a, c, q in ((33, -2, 0), (34, -1, 0), (34, 1, 0), (33, 2, 0), (34, 0, 0), (33, 0, 0)): s.dot(a, c, J[q], "jelly")
    for a, c in ((44, 3), (56, 2), (40, 5)): x, y = s.xy(a + (a + c) % 2, c); s.put(x, y, J[4], "jelly"); s.put(x + 1, y, J[3], "jelly"); s.put(x, y + 1, J[3], "jelly"); s.put(x + 1, y + 1, J[0], "jelly")
    drip(s, 34, 8, 5, 2); drip(s, 46, 7, 4); drip(s, 24, 8, 3, 2)
    grip(s, 6, 17, WOOD[::-1][:3], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    # a ring of gold round where the hand is
    s.blade(16, 20, lambda a: -7, lambda a: 7, lambda a, k, m, c: GOLD[4] if a == 20 and c < 3 else GOLD[3] if c < -2 else GOLD[1] if a == 16 or c > 4 else GOLD[2], "gold")
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"jelly": ("#2f8a4a", "#18463a"), "grip": ("#4a2a28", "#33202a"), "gold": ("#8a5424", "#5a3420")})
    return s


# D: the chest it ate, and what now lives in it puts out its tongue
def gulper_d():
    s = Art(38)
    grip(s, 6, 13, WOOD[::-1][:3], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    x, y = s.xy(19, 0)
    K = "#33202c"
    s.stamp(x - 8, y - 8, """
...ggwwwwwwwwgG..
..gGwWWWWWWWWbGg.
..gGWWbbbbbbbbGg.
..gGbbbbbbbbbbGD.
..gGggggGGGGGGGD.
...kTkkTkkTkkTk..
..kkkkkkkkkkkkk..
.kkkkkkkkkkkkkk..
.kTkkTkkTkkTkkTk.
gggggggggGGGGGGGD
gGwwwwgGGgwwwwGGD
gGWWWWGkkGWWWbGGD
gGWbbbGkkGbbbbGGD
gGbbbbbGGbbbbbGGD
.gGGGGGGGGGGGDDD.
""", dict(g=GOLD[4], G=GOLD[2], D=GOLD[1], w=WOOD[3], W=WOOD[2], b=WOOD[1], k=K, T="#ffffff"), "wood")
    mid = curve((22, -1), (30, 0), (42, 3), (56, 2), (66, -2), (75, -9)); w = curve((22, 4), (40, 5.4), (56, 5.2), (67, 3.8), (76, 0))
    up = lambda a: round(mid(a) - w(a)); lo = lambda a: round(mid(a) + w(a))
    def f(a, k, m, c):
        d = c - mid(a)
        if k == 0: return J[4]
        if m == 0: return J[1]
        if d in (0, 1) and a < 66: return J[0] if d == 0 else J[1]
        return J[3] if d < 0 else J[2]
    s.blade(22, 75, up, lo, f, "jelly")
    # it lies over the edge of the chest, so its shade does too
    for a, c in ((38, 0), (39, -1), (40, 0), (41, -1), (52, -2), (53, -3), (54, -2), (55, -3)): s.dot(a, c, J[5], "jelly")
    drip(s, 44, 8, 5, 2); drip(s, 57, 6, 4)
    s.stamp(*[v - 2 for v in s.xy(4, 0)], ".43.\n4332\n3321\n.21.", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"jelly": ("#2f8a4a", "#18463a", "first"), "wood": ("#6e4428", "#3a2228"), "grip": ("#4a2a28", "#33202a"), "gold": ("#8a5424", "#5a3420")})
    return s


ALL = [("A", gulper_a), ("B", gulper_b), ("C", gulper_c), ("D", gulper_d)]
if __name__ == "__main__":
    from show import sheet
    import sys
    sheet(sys.argv[1], sys.argv[2], [(n, f()) for n, f in ALL])
