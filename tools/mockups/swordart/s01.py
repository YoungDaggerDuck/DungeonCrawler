# Old Stone's Tooth: four ways it might look, of which the owner chose B, stones held by light (30 December 2026). The others wait for another boss.
from lattice import *


def rough(a, c, k=7): return ((a * 73856093) ^ (c * 19349663) ^ (k * 83492791)) % 101 / 100


# A: a slab somebody carved long ago
def tooth_a():
    s = Art(38); T = STONE
    up = lambda a: -6; lo = lambda a: 6 if a <= 60 else round(6 - (a - 60) * 12 / 13)
    def slab(a, k, m, c):
        if k == 0: return T[5]
        if k == 1: return T[4]
        if a > 60 and m <= 1: return T[4] if m == 0 else T[3]
        if m == 0: return T[0]
        if m in (1, 2): return T[1]
        return T[3] if k <= 4 else T[2]
    s.blade(24, 73, up, lo, slab, "stone")
    # chips off its edges
    for a, c in ((41, -6), (42, -6), (43, -6), (56, -6), (57, -6)): s.dot(a, c, "-")
    for a, c in ((40, -5), (41, -5), (42, -5), (43, -5), (44, -5), (56, -5), (57, -5), (58, -5)): s.dot(a, c, T[5])
    for a, c in ((41, -4), (42, -4), (43, -4), (57, -4)): s.dot(a, c, T[2])
    for a, c in ((48, 6), (49, 6), (50, 6), (34, 6), (35, 6)): s.dot(a, c, "-")
    for a, c in ((48, 5), (49, 5), (50, 5), (51, 5), (34, 5), (35, 5), (36, 5)): s.dot(a, c, T[0])
    # what is carved in it, and gives light
    def rune(a, rows):
        x, y = s.xy(a, 0); h = len(rows)
        for jj, r in enumerate(rows):
            for ii, ch in enumerate(r):
                if ch != ".": s.put(x + ii, y + jj + 1, T[1], "stone")
        for jj, r in enumerate(rows):
            for ii, ch in enumerate(r):
                if ch != ".": s.put(x + ii - 1, y + jj, MINT[3] if ch == "w" else MINT[2] if ch == "m" else MINT[1], "stone")
    rune(34, ("mwm", "m.m", ".m.")); rune(44, (".w.", "mmm", "m.m")); rune(54, ("wm.", ".mm", "m.m")); rune(64, ("mwm", ".m."))
    grip(s, 9, 19, LEATHER[::-1][:3] + [LEATHER[0]], [LEATHER[1], LEATHER[0], LEATHER[0]], 3, 2)
    # its guard: a block with a lip
    s.blade(19, 24, lambda a: -12, lambda a: 12, lambda a, k, m, c: T[5] if a == 24 and c < 6 else T[4] if a >= 23 and c < 8 else T[0] if m <= 1 else T[4] if k <= 1 else T[1] if a <= 20 else T[3] if c < -3 else T[2], "guard")
    s.dot(22, 0, MINT[3], "guard"); s.dot(21, 1, MINT[1], "guard"); s.dot(21, -1, MINT[2], "guard"); s.dot(23, -1, MINT[2], "guard"); s.dot(23, 1, MINT[2], "guard"); s.dot(22, -2, MINT[2], "guard"); s.dot(22, 2, MINT[1], "guard"); s.dot(20, 0, MINT[1], "guard")
    s.blade(3, 9, lambda a: -3, lambda a: 3, lambda a, k, m, c: T[4] if k <= 1 else T[1] if m <= 1 else T[2], "guard")
    # moss that has crept up from the guard
    for a, c, q in ((26, 5, 3), (27, 5, 2), (28, 5, 3), (28, 6, 2), (29, 6, 1), (30, 6, 2), (27, 6, 1), (25, 7, 2), (26, 7, 1), (27, 7, 1), (28, 7, 1), (24, 8, 3), (25, 8, 2), (26, 8, 1), (23, 9, 3), (24, 9, 2), (25, 9, 1), (22, 10, 3), (23, 10, 2), (24, 10, 1), (29, 5, 3), (30, 5, 3), (31, 5, 2), (31, 4, 3), (29, 4, 3), (27, 4, 3), (25, 6, 3), (26, 6, 2), (22, 11, 2), (23, 11, 1), (21, 11, 2), (21, 10, 2), (32, 5, 2), (33, 4, 3), (32, 4, 3), (30, 3, 3), (28, 3, 3), (26, 3, 4), (24, 5, 4), (24, 6, 3), (25, 5, 4), (24, 7, 3), (23, 8, 4)):
        if (a + c) % 2 == 0: s.dot(a, c, MOSS[q], "moss")
    s.rim({"stone": ("#6d6890", "#2f2b48"), "guard": ("#6d6890", "#2f2b48"), "grip": ("#4c2c28", "#33202a"), "moss": ("#3a7034", "#23462c", "first")})
    return s


# B: stones that only light holds together
def tooth_b():
    s = Art(38); T = STONE
    s.blade(22, 66, lambda a: -3, lambda a: 3, lambda a, k, m, c: MINT[4] if abs(c) <= 1 else MINT[3] if c == -2 else MINT[2] if abs(c) == 2 else MINT[1], "light")
    # each a rock with flat sides: (from, to, its light edge by points, its dark edge by points, where the ridge between its light and its dark side runs)
    rocks = (
        (26, 34, ((26, -5), (28, -8), (32, -8), (34, -5)), ((26, 5), (28, 7), (32, 8), (34, 4)), ((26, 2), (30, -2), (34, 1))),
        (39, 46, ((39, -4), (41, -7), (44, -7), (46, -4)), ((39, 5), (41, 7), (44, 6), (46, 3)), ((39, -2), (42, 1), (46, -1))),
        (51, 57, ((51, -4), (53, -6), (55, -6), (57, -3)), ((51, 3), (53, 5), (55, 5), (57, 3)), ((51, 1), (54, -1), (57, 0))),
        (62, 74, ((62, -3), (64, -5), (67, -5), (74, 0)), ((62, 3), (64, 5), (67, 4), (73, 0)), ((62, 0), (66, 0), (74, 0))),
    )
    for a0, a1, u, l, r in rocks:
        up, lo, ridge = line(*u), line(*l), line(*r)
        def face(a, k, m, c, a0=a0, a1=a1, ridge=ridge):
            d = c - ridge(a)
            if k == 0: return T[5]
            if m == 0: return T[0] if a < a1 - 1 else T[1]
            if a >= a1 - 1: return T[5] if d < 0 else T[3]
            if a <= a0 + 1: return T[2] if d < 0 else T[1]
            return T[4] if d < 0 else T[2] if d < 3 else T[1]
        s.blade(a0, a1, up, lo, face, "stone")
    for a, c, q in ((30, 2, 1), (31, 3, 1), (43, 3, 1)): s.dot(a, c, T[q], "stone")
    # crumbs that float along
    for x, y, q in ((s.xy(36, -8) + (4,)), (s.xy(48, 8) + (3,)), (s.xy(60, -8) + (4,)), (s.xy(36, 10) + (2,))): s.put(x, y, T[q], "stone"); s.put(x + 1, y, T[q - 1], "stone")
    grip(s, 9, 18, LEATHER[::-1][:3] + [LEATHER[0]], [LEATHER[1], LEATHER[0], LEATHER[0]], 3, 2)
    x, y = s.xy(21, 0)
    s.arms(x, y, """
.......a
......ab
.....abb
....abbc
...abbc.
..aabcc.
.aabbc..
aabbcc..
abbcc...
""", dict(a=T[5], b=T[3], c=T[2]), dict(a=T[3], b=T[2], c=T[1]), "guard")
    s.stamp(x - 2, y - 2, ".22..\n2331.\n23421\n.1221\n..11.", {str(i): MINT[i] for i in range(5)}, "light")
    s.stamp(*[v - 2 for v in s.xy(6, 0)], ".ab..\nabbc.\nbbbcd\n.bccd\n..dd.", dict(a=T[5], b=T[3], c=T[2], d=T[1]), "guard")
    s.rim({"stone": ("#6d6890", "#2f2b48", "first"), "guard": ("#6d6890", "#2f2b48", "first"), "grip": ("#4c2c28", "#33202a"), "light": ("#2a9c92", "#1a6a70")})
    return s


# C: a tooth
def tooth_c():
    s = Art(38); T = hexs("4c3f58 7e6a7c b89e94 e2ccaa faf0d2 ffffff")
    mid = curve((22, -3), (38, 1.2), (54, 1), (72, -8)); wide = curve((22, 5.6), (32, 6.2), (48, 4.8), (60, 3.0), (73, 0))
    up = lambda a: round(mid(a) - wide(a)); lo = lambda a: round(mid(a) + wide(a))
    def bone(a, k, m, c):
        bow = a + abs(c - mid(a)) * .5; ring = any(abs(bow - q) < .8 for q in (34, 43, 51, 58))
        if k == 0: return T[5]
        if m == 0: return T[0]
        if m == 1: return T[1]
        if ring and k > 1: return T[2] if m > 3 else T[1]
        if k <= 3: return T[4]
        if m <= 3: return T[2]
        return T[3]
    s.blade(23, 72, up, lo, bone, "tooth")
    grip(s, 9, 18, LEATHER[::-1][:3] + [LEATHER[0]], [LEATHER[1], LEATHER[0], LEATHER[0]], 3, 2)
    x, y = s.xy(20, 0); G = STONE
    s.arms(x, y, """
...........a
.........aab
........abb.
.......abbc.
......abbc..
....aabbc...
..aabbbcc...
.abbbbcc....
abbbccc.....
bbccc.......
""", dict(a=G[5], b=G[3], c=G[2]), dict(a=G[3], b=G[2], c=G[1]), "guard")
    s.stamp(*[v - 2 for v in s.xy(6, 0)], ".ab..\nabbc.\nbbbcd\n.bccd\n..dd.", dict(a=G[5], b=G[3], c=G[2], d=G[1]), "guard")
    x, y = s.xy(23, 0)
    s.stamp(x - 6, y - 5, """
......4.....
.....433....
....43323...
...4332.32..
..433223....
..33211.....
.4321.......
.321........
.21.........
""", {str(i): MOSS[i] for i in range(5)}, "moss")
    s.rim({"tooth": ("#b89e94", "#43364e"), "guard": ("#6d6890", "#2f2b48", "first"), "grip": ("#4c2c28", "#33202a"), "moss": ("#3a7034", "#23462c")})
    return s


# D: the waking stone's own head, small, and the blade grows out of it
def tooth_d():
    s = Art(38); T = STONE; K = "#2f2b48"
    up = lambda a: -4 if a < 60 else round(-4 * (1 - (a - 60) / 14)); lo = lambda a: 4 if a < 58 else round(4 * (1 - (a - 58) / 15))
    def steel(a, k, m, c):
        if k == 0: return T[5]
        if m == 0: return T[0]
        z = c - (1 if (a // 8) % 2 else -1)
        if z in (0, 1) and a > 32: return MINT[3] if z == 0 else MINT[2]
        if z == 2 and a > 32: return MINT[0]
        return T[4] if c < 0 else T[2]
    s.blade(26, 74, up, lo, steel, "stone")
    grip(s, 6, 13, LEATHER[::-1][:3] + [LEATHER[0]], [LEATHER[1], LEATHER[0], LEATHER[0]], 3, 2)
    x, y = s.xy(20, 0)
    s.stamp(x - 7, y - 7, """
..55555555555..
.5554444444444.
555444444444443
554444444444433
444444444444433
333333333333322
3kkkk33333kkkk2
3kWMMk333kWMMk2
3kMMmk333kMMmk2
33kkk32223kkk22
333333333333322
333kkkkkkkkk322
333k5k5k5k5k322
.3322222222222.
..22211111111..
""", {**{str(i): T[i] for i in range(6)}, "k": K, "W": MINT[4], "M": MINT[2], "m": MINT[1]}, "face")
    s.stamp(x - 1, y - 10, """
...33......
..4332.....
.44332233..
4433322332.
.3322212221
..21.1.1.1.
""", {str(i): MOSS[i] for i in range(5)}, "moss")
    s.stamp(x + 4, y - 2, "..32\n..21\n...1", {str(i): MOSS[i] for i in range(5)}, "moss")
    s.stamp(*[v - 2 for v in s.xy(4, 0)], ".ab..\nabbc.\nbbbcd\n.bccd\n..dd.", dict(a=T[5], b=T[3], c=T[2], d=T[1]), "face")
    s.rim({"stone": ("#6d6890", "#2f2b48"), "face": ("#6d6890", "#2f2b48"), "grip": ("#4c2c28", "#33202a"), "moss": ("#3a7034", "#23462c")})
    return s


ALL = [("A", tooth_a), ("B", tooth_b), ("C", tooth_c), ("D", tooth_d)]
if __name__ == "__main__":
    from show import sheet
    import sys
    sheet(sys.argv[1], sys.argv[2], [(n, f()) for n, f in ALL])
