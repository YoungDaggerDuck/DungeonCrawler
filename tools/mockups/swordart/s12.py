# Whalebone: four ways it might look, of which the owner chose B, the backbone. The others wait for another boss.
from lattice import *
W = hexs("5a4a60 94828c c8b8aa eee2ca fffbee ffffff"); B = hexs("173066 2a5ea8 4a9cdc 94d8f8 e0f8ff"); R = hexs("5a3c30 8e6442 c49a62 ecd096"); G = hexs("6e4220 b0782e e8b244 ffde7c fff6cc")


# A: one rib, with the sea cut into it
def bone_a():
    s = Art(38)
    mid = curve((22, 4), (38, 5), (54, 2), (66, -5), (74, -13)); w = curve((22, 4.4), (40, 5), (56, 4.4), (67, 2.8), (75, 0))
    def f(a, k, m, c):
        if k == 0: return W[5]
        if m == 0: return W[1]
        if m == 1: return W[2]
        return W[4] if k <= 2 else W[3]
    s.blade(23, 74, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), f, "bone")
    # the wave: three pixels along, one over, as a line of the sea goes; light under it
    x, y = s.xy(29, 5)
    for i, (dx, dy) in enumerate(((0, 0), (-1, 0), (-2, -1), (-2, -2), (-3, -3), (-4, -3), (-5, -4), (-5, -5), (-6, -6), (-7, -6), (-8, -7), (-8, -8), (-9, -9), (-10, -10), (-11, -10), (-11, -11), (-11, -12), (-12, -13), (-13, -14), (-13, -15), (-13, -16))):
        s.put(x + dx, y + dy, B[1], "bone")
        if (x + dx, y + dy + 1) in s.px and s.px[(x + dx, y + dy + 1)][0] != B[1]: s.put(x + dx, y + dy + 1, B[3], "bone")
    x, y = s.xy(20, 1)
    # a joint for a guard: a knob on either side
    s.stamp(x - 7, y - 7, """
.........554....
........554432..
.......55444332.
.......544433321
.......444333221
......5444332211
.554..544332.11.
5544454443321...
544444443321....
44444443321.....
344444332211....
.33333322111....
.2333322211.....
..2222111.......
....11..........
""", {str(i): W[i] for i in range(6)}, "joint")
    grip(s, 6, 17, [R[3], R[2], R[1]], [R[2], R[1], R[0]], 2, 1)
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [B[1], B[2], B[3], B[4]], "gem")
    s.rim({"bone": ("#a89498", "#4e4058"), "joint": ("#a89498", "#4e4058", "first"), "grip": ("#6a4a34", "#46302c"), "gem": ("#2a5ea8", "#173066")})
    return s


# B: a backbone, and it still bends
def bone_b():
    s = Art(38)
    mid = curve((22, 0), (40, 2), (58, 1), (75, -5))
    # the cord of light through it
    s.blade(22, 72, lambda a: mid(a) - 1, lambda a: mid(a) + 1, lambda a, k, m, c: B[4] if k <= 1 else B[2], "cord")
    for i, a0 in enumerate((24, 32, 40, 47, 54, 60, 66)):
        n = (5, 5, 4.6, 4, 3.4, 2.8, 2.2)[i]; long_ = (11, 11, 10, 9, 7, 6, 4)[i]; m0 = mid(a0 + 2)
        # its two spines, swept toward the point
        for side in (-1, 1):
            for j in range(int(n), long_ + 1):
                a = a0 + 2 + (j - int(n)) * 1; c = m0 + side * j
                for d in (0, 1) if j < long_ - 1 else (0,):
                    aa = a + d; aa += (aa + c) % 2; s.dot(aa, c, (W[5] if d else W[4]) if side < 0 else (W[3] if d else W[2]), "spine")
        ln = 5 if i < 4 else 4
        s.blade(a0, a0 + ln, lambda a: round(m0 - n + (1 if a in (a0, a0 + ln) else 0)), lambda a: round(m0 + n - (1 if a in (a0, a0 + ln) else 0)), lambda a, k, m, c: W[5] if k <= 1 else W[1] if m == 0 else W[2] if m <= 2 or a == a0 else W[4] if c < m0 else W[3], "spine")
    s.blade(70, 75, lambda a: mid(a) - (1 if a < 73 else 0), lambda a: mid(a) + (1 if a < 73 else 0), lambda a, k, m, c: W[5] if k == 0 else W[3], "spine")
    x, y = s.xy(19, 0)
    s.arms(x, y, """
......44.
.....443.
....4432.
....4432.
...4432..
..4432...
.4432....
4432.....
332......
""", {str(i): W[i] for i in range(6)}, {str(i): W[i - 1] for i in range(1, 6)}, "guard")
    gem(s, x - 2, y - 2, 5, [B[1], B[2], B[3], B[4]], "gem")
    grip(s, 5, 16, [R[3], R[2], R[1]], [R[2], R[1], R[0]], 2, 1)
    s.stamp(*[v - 2 for v in s.xy(4, 0)], ".54.\n5432\n4321\n.21.", {str(i): W[i] for i in range(6)}, "guard")
    s.rim({"spine": ("#8c7a88", "#4e4058", "first"), "cord": ("#2a5ea8", "#173066"), "guard": ("#8c7a88", "#4e4058"), "gem": ("#2a5ea8", "#173066", "first"), "grip": ("#6a4a34", "#46302c")})
    return s


# C: a whale's tail over the hand
def bone_c():
    s = Art(38)
    mid = curve((24, 0), (42, 2), (60, 1), (75, -6)); w = curve((24, 3.6), (40, 4.6), (58, 4), (68, 2.6), (76, 0))
    def f(a, k, m, c):
        if k == 0: return W[5]
        if m == 0: return B[2]
        if m == 1: return B[3]
        if m == 2: return W[2]
        return W[4] if k <= 2 else W[3]
    s.blade(26, 75, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), f, "bone")
    x, y = s.xy(20, 0)
    # its flukes, spread and swept toward the point
    s.arms(x, y, """
...4..........
...44.........
...4333.......
....33322.....
....333222....
.....332222...
.....3322222..
....3332221222
...33322211...
..333222111...
.33322211.....
3332221.......
33222.........
3221..........
""", {"4": B[4], "3": B[3], "2": B[2], "1": B[1]}, {"4": B[3], "3": B[2], "2": B[1], "1": B[0]}, "tail")
    for a, c, q in ((24, 0, 3), (25, 1, 2), (25, -1, 3), (26, 0, 3), (23, 1, 1), (23, -1, 3), (22, 0, 2), (24, 2, 1), (24, -2, 4), (22, 2, 1), (22, -2, 3), (21, 1, 1), (21, -1, 2)): s.dot(a, c, B[q], "tail")
    grip(s, 6, 18, [R[3], R[2], R[1]], [R[2], R[1], R[0]], 2, 1)
    gem(s, *[v - 2 for v in s.xy(4, 0)], 4, [W[1], W[3], W[4], W[5]], "bone")
    s.rim({"bone": ("#a89498", "#2a5088"), "tail": ("#2a5ea8", "#142a5a", "first"), "grip": ("#6a4a34", "#46302c")})
    return s


# D: a tusk, wound like a shell
def bone_d():
    s = Art(38)
    w = line((25, 6), (34, 6), (50, 5), (62, 3), (75, 0))
    def f(a, k, m, c):
        x, y = s.xy(a, c); z = (x + (1 if m <= 2 else 0) - (1 if k <= 1 else 0)) % 4
        if z == 0: return W[2] if k <= 2 else W[0] if m <= 2 else W[1]
        if z == 1: return W[5] if m > 4 else W[4] if m > 1 else W[2]
        if z == 2: return W[4] if m > 3 else W[3] if m > 1 else W[2]
        return W[3] if m > 3 else W[2] if m > 0 else W[1]
    s.blade(25, 75, lambda a: -w(a), lambda a: w(a), f, "bone")
    x, y = s.xy(20, 0)
    # two waves that meet
    s.arms(x, y, """
...444....
..43334...
..43..33..
.....333..
....4332..
...4332...
.44332....
443322....
43322.....
3322......
""", {"4": B[4], "3": B[3], "2": B[2], "1": B[1]}, {"4": B[3], "3": B[2], "2": B[1], "1": B[0]}, "wave")
    for a in range(22, 27):
        for c in range(-6, 7):
            if (a + c) % 2 == 0 and abs(c) <= 6 - (a - 22) // 2: s.dot(a, c, G[4] if c < -3 and a > 22 else G[3] if c < 0 else G[2] if c < 4 else G[1], "band")
    gem(s, x - 2, y - 2, 5, [B[1], B[2], B[3], B[4]], "wave")
    grip(s, 6, 17, [R[3], R[2], R[1]], [R[2], R[1], R[0]], 2, 1)
    s.stamp(*[v - 2 for v in s.xy(4, 0)], ".43.\n4332\n3321\n.21.", {str(i): G[i] for i in range(5)}, "band")
    s.rim({"bone": ("#a89498", "#4e4058"), "wave": ("#2a5ea8", "#173066"), "band": ("#8a5424", "#5a3420"), "grip": ("#6a4a34", "#46302c")})
    return s


ALL = [("A", bone_a), ("B", bone_b), ("C", bone_c), ("D", bone_d)]
