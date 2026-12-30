# Tidecutter: four ways it might look, of which the owner chose B, a wave about to break; as it flows, living.py. The others wait for another boss.
from lattice import *
T = hexs("10485e 187a8e 34b2b6 78decc c6f8e8 ffffff"); B = hexs("6e4220 b0782e e8b244 ffde7c fff6cc"); R = hexs("5c1a30 9c2c3c d85050 ff9080"); CO = hexs("8a2844 d44458 ff7c70 ffb89c ffe4d0"); PE = hexs("8a84b4 cac6e8 f4f0ff ffffff")


def sea(a, k, m, c, mid):
    if k == 0: return T[5]
    if k == 1: return T[4]
    if m == 0: return T[0]
    if m == 1: return T[1]
    return T[3] if c < mid(a) - 1 else T[2]


# A: a captain's cutlass
def tide_a():
    s = Art(38)
    mid = curve((22, 1), (38, 3), (54, 2), (66, -3), (74, -9)); w = curve((22, 4), (40, 5), (56, 6), (66, 5), (75, 0))
    def f(a, k, m, c):
        z = c - mid(a) - 1 - (1 if (a // 3) % 4 in (1, 2) else -1)
        if z == 0 and a < 66 and k > 1 and m > 1: return T[5]
        if z == 1 and a < 66 and k > 1 and m > 1: return T[1]
        return sea(a, k, m, c, mid)
    s.blade(23, 74, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), f, "blade")
    grip(s, 6, 17, R[::-1][1:], [B[3], B[2], B[1]], 5, 1)
    # the bow round the hand
    pts = [(20, 5), (18, 8), (15, 10), (11, 10), (8, 8), (5, 5)]
    for (a0, c0), (a1, c1) in zip(pts, pts[1:]):
        n = 8
        for i in range(n + 1):
            a, c = round(a0 + (a1 - a0) * i / n), round(c0 + (c1 - c0) * i / n)
            for dc, q in ((0, 3), (1, 2), (2, 1)):
                aa = a + (a + c + dc) % 2; s.dot(aa, c + dc, B[q], "brass")
    x, y = s.xy(20, 0)
    s.arms(x, y, "...444.\n..43334\n...3.33\n..433..\n.4332..\n4332...\n332....", {str(i): B[i] for i in range(5)}, {str(i): B[max(0, i - 1)] for i in range(5)}, "brass")
    s.stamp(x - 2, y - 2, ".444.\n43332\n43332\n.332.", {str(i): B[i] for i in range(5)}, "brass")
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [PE[0], PE[1], PE[2], PE[3]], "pearl")
    s.rim({"blade": ("#2a94a0", "#0f3e54"), "brass": ("#8a5424", "#5a3420", "first"), "grip": ("#6a2034", "#481428"), "pearl": ("#6a64a0", "#4a4478")})
    return s


# B: a wave about to break
def tide_b():
    s = Art(38)
    # its back rises crest by crest; each falls away steeply toward the hand
    crest = [(22, -4), (26, -5), (34, -9), (36, -5), (40, -6), (48, -10), (50, -5), (54, -5), (62, -9), (64, -5), (68, -5), (75, -3)]
    lo = lambda a: round(curve((22, 5), (36, 7), (52, 6), (64, 3), (75, -2))(a))
    def f(a, k, m, c):
        z = c - (-3 + (1.5 * math.sin(a * .45)))
        if k <= 1: return T[5]
        if k == 2: return T[4]
        if m == 0: return T[5]
        if m == 1: return T[3]
        if m == 2: return T[1]
        if abs(z - 4) < 1: return T[1]
        return T[3] if z < 2 else T[2] if z < 6 else T[1]
    s.blade(23, 75, line(*crest), lo, f, "blade")
    # spray thrown off the crests
    for a, c in ((37, -10), (39, -12), (51, -11), (53, -9), (65, -10), (66, -8), (68, -9)):
        x, y = s.xy(a + (a + c) % 2, c); s.put(x, y, T[5], "spray")
    # the last one curls over
    x, y = s.xy(75, -3)
    grip(s, 6, 17, [B[4], B[3], B[1]], [T[3], T[2], T[1]], 4, 1)
    x, y = s.xy(20, 0)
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
    s.rim({"blade": ("#5cc8c4", "#125064"), "guard": ("#1c7488", "#0f3e54"), "grip": ("#8a5424", "#5a3420"), "pearl": ("#6a64a0", "#4a4478", "first"), "spray": ("#187a8e", "#187a8e")})
    return s


# C: coral and pearl, and a shell over the hand
def tide_c():
    s = Art(38)
    mid = curve((22, 0), (40, 3), (58, 2), (75, -7)); w = curve((22, 3), (40, 3.6), (58, 3), (68, 2), (76, 0))
    s.blade(24, 75, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), lambda a, k, m, c: sea(a, k, m, c, mid), "blade")
    grip(s, 6, 16, [CO[3], CO[2], CO[0]], [CO[4], CO[3], CO[1]], 4, 1)
    x, y = s.xy(20, 0)
    # coral
    s.arms(x, y, """
......33..
...3..32..
...32.32..
....3232.3
.....3322.
....3322..
...3322...
..3322....
.3322.....
3322......
""", {str(i): CO[i] for i in range(5)}, {str(i): CO[max(0, i - 1)] for i in range(5)}, "coral")
    # the shell: a fan, its hinge at the hand, its ribs straight as they are seen: up, across and between
    SH = hexs("a86a9c d8a0c0 f4d0dc fff4f0 ffffff")
    s.stamp(x - 10, y - 10, """
........33.33..
.....332.32.32.
...332.321.3232
..33232.32.3232
..3.3232322323.
.33232323.3221.
.3.32.32322321.
33232322323221.
3.32323.322211.
332.3232222111.
33222332221110.
.3322222211100.
...211111110...
.....1100......
""".replace(".3", "13").replace("1333", ".333") if False else """
.......3331....
....333133213..
...3331332133..
..3331331321332
.33331331321331
.3133133132132.
3331331331321..
33133133131321.
313313333132211
331331331322211
33333333222211.
.222222222211..
...1111111.....
""", {str(i): SH[i] for i in range(5)}, "shell")
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, PE, "shell")
    s.rim({"blade": ("#2a94a0", "#0f3e54"), "coral": ("#a03048", "#6a1c38"), "shell": ("#9a84b8", "#62548c", "first"), "grip": ("#a03048", "#6a1c38")})
    return s


# D: a shark's jaw for an edge, an anchor for a guard
def tide_d():
    s = Art(38); K = hexs("2c3c5c 4a6484 7c9cb4 b0ccd8 e4f4f8 ffffff")
    up = lambda a: line((22, -5), (52, -5), (64, -3), (75, 1))(a); lo = lambda a: line((22, 4), (50, 4), (64, 3), (74, 1))(a)
    def f(a, k, m, c):
        if k == 0: return K[4]
        if m == 0: return CO[0]
        if m == 1: return CO[1]
        return K[3] if k <= 2 else K[2] if m > 3 else K[1]
    s.blade(23, 75, up, lo, f, "blade")
    # teeth, each by itself, leaning toward the point
    for a, n in ((31, 4), (40, 4), (49, 4), (58, 4), (66, 3)):
        c = lo(a) + 1; c += (a + c) % 2; x, y = s.xy(a, c)
        for j in range(n):
            for h in range(-1, n - j):
                q = (x - h, y + j)
                if q not in s.px: s.put(*q, K[5] if j <= 1 else K[4], "teeth")
    s.dot(66, -1, "#ffffff", "blade"); s.dot(65, 0, K[0], "blade")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
...4......
..444.....
.4.433....
...4433...
....4432..
....4432..
...44322..
..44322...
44432.....
4322......
""", {str(i): B[i] for i in range(5)}, {str(i): B[max(0, i - 1)] for i in range(5)}, "brass")
    grip(s, 7, 17, hexs("ecd0a0 c89c64 8a6040"), hexs("a87c4c 80583a 5c3e30"), 2, 1)
    # the anchor's ring
    x, y = s.xy(4, 0); s.stamp(x - 3, y - 3, "..443..\n.4..32.\n4....3.\n4....2.\n3....2.\n.32.2..\n..222..".replace(" ", ""), {str(i): B[i] for i in range(5)}, "brass")
    s.rim({"blade": ("#4a6c8c", "#6a1c38"), "teeth": ("#8ca0b4", "#5a6c88"), "brass": ("#8a5424", "#5a3420", "first"), "grip": ("#6a4a34", "#46302c")})
    return s


ALL = [("A", tide_a), ("B", tide_b), ("C", tide_c), ("D", tide_d)]
