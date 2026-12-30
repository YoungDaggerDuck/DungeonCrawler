# The Geode Heart: four ways it might look, of which the owner chose A, one great crystal. The others wait for another boss.
from lattice import *
V = hexs("3a2070 5e34ac 8c54e0 b888fa e0c4ff ffffff"); P = hexs("a03890 e868c0 ffb0e4 ffe8fa"); CY = hexs("1f6a9c 38b4dc 90ecff e4fdff"); K = hexs("34304a 524c6c 7a7494 a8a2bc d8d4e4")


# A: one great crystal, cut by nature
def geode_a():
    s = Art(38)
    w = line((24, 5), (32, 6), (58, 6), (74, 0)); ridge = line((24, 1), (40, 0), (58, 1), (74, 0))
    def f(a, k, m, c):
        d = c - ridge(a); t = (a - 24) / 50
        hi, md, lo_, dk = (V[4], V[3], V[2], V[1]) if t < .62 else (P[3], P[2], P[1], P[0]) if t > .82 else (P[3], V[4], V[3], V[2])
        if k == 0: return V[5]
        if m == 0: return dk
        if d == 0 or d == -1: return hi
        if d < 0: return md if (a - 2 * c) % 34 > 7 else hi
        if m <= 2: return dk
        return lo_
    s.blade(25, 74, lambda a: -w(a), lambda a: w(a), f, "crystal")
    # smaller ones that grew beside it
    def shard(a0, a1, c0, dc, wide, t):
        for a in range(a0, a1 + 1):
            u = (a - a0) / (a1 - a0); mid = c0 + dc * u; ww = wide * min(1, (1 - u) * 2.2)
            for c in range(math.floor(mid - ww), math.ceil(mid + ww) + 1):
                if (a + c) % 2: continue
                s.dot(a, c, t[3] if c < mid - ww * .3 else t[2] if c < mid + ww * .35 else t[1], "small")
    shard(21, 38, -8, -5, 2.4, CY); shard(20, 33, 8, 5, 2.4, [CY[0]] + CY[:3]); shard(22, 32, -11, -5, 1.6, CY[:1] + CY[:3]); shard(20, 28, 11, 4, 1.4, [CY[0]] + CY[:3])
    # raw rock where the hand would be hurt
    x, y = s.xy(20, 0)
    s.stamp(x - 6, y - 6, """
.......443...
......44332..
.....4433321.
....443332...
...4433322...
..44333221...
.4433322211..
.433322211...
43322211.....
4322211......
.32211.......
..211........
...1.........
""", {str(i): K[i] for i in range(5)}, "rock")
    gem(s, x - 2, y - 2, 4, [P[0], P[1], P[2], P[3]], "gem")
    grip(s, 6, 15, [K[4], K[3], K[1]], [V[3], V[2], V[1]], 4, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, CY, "small")
    s.rim({"crystal": ("#7a48c8", "#3a2070"), "small": ("#2a7cac", "#1c4c78", "first"), "rock": ("#524c6c", "#2c2840"), "grip": ("#524c6c", "#2c2840"), "gem": ("#8a3080", "#5a2060")})
    return s


# B: cut from a geode: the rind along its back, crystals side by side, and their points are the edge
def geode_b():
    s = Art(38)
    up = lambda a: line((22, -6), (27, -8), (33, -7), (40, -9), (48, -7), (56, -7), (66, -4), (74, 1))(a)
    def lo(a):
        base = line((22, 4), (30, 5), (54, 5), (64, 4), (74, 1))(a); z = (a - 23) % 7
        return base + ((0, 1, 2, 3, 4, 3, 1)[z] if a < 60 else (0, 1, 1, 2, 2, 1, 0)[z] if a < 70 else 0)
    def f(a, k, m, c):
        z = (a - 23) % 7; d = c - up(a)
        if k == 0: return K[4]
        if d <= 2: return K[3] if (a * 5 + c) % 11 > 2 else K[2]
        if d <= 3: return K[1]
        if d <= 4: return "#fff4ff"
        if d <= 5: return V[4]
        if z <= 2: return V[1] if z == 0 else V[2]
        if z <= 4: return P[3] if m <= 1 else V[4] if z == 4 else V[3]
        return P[2] if m <= 1 else V[3] if z == 5 else V[2]
    s.blade(23, 74, up, lo, f, "geode")
    x, y = s.xy(20, 0)
    s.arms(x, y, "......443\n.....4332\n....43322\n...43322.\n..43322..\n.43322...\n43322....\n3322.....", {str(i): K[i] for i in range(5)}, {str(i): K[i - 1] for i in range(1, 5)}, "rock")
    gem(s, x - 2, y - 2, 5, [V[1], V[2], V[3], "#ffffff"], "gem")
    grip(s, 6, 17, [K[4], K[3], K[1]], [V[3], V[2], V[1]], 4, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): K[i] for i in range(5)}, "rock")
    s.rim({"geode": ("#5a5472", "#6a34b0"), "rock": ("#524c6c", "#2c2840"), "grip": ("#524c6c", "#2c2840"), "gem": ("#5e34ac", "#3a2070", "first")})
    return s


# C: a sheaf of splinters, blue at the hand and rose at the point
def geode_c():
    s = Art(38)
    R = [CY, [CY[0], "#5a7cf0", "#a8c0ff", "#f0f4ff"], [V[1], V[2], V[3], V[4]], [V[2], V[3], V[4], "#ffffff"], P]
    def shard(a0, a1, c0, dc, wide, t):
        for a in range(a0, a1 + 1):
            u = (a - a0) / (a1 - a0); mid = c0 + dc * u; ww = wide * min(1, .55 + u * 1.6, (1 - u) * 2.6)
            lo_, hi = math.floor(mid - ww), math.ceil(mid + ww)
            for c in range(lo_, hi + 1):
                if (a + c) % 2: continue
                s.dot(a, c, "#ffffff" if c == lo_ or (u > .86) else t[3] if c < mid - ww * .25 else t[2] if c < mid + ww * .3 else t[1] if c < hi else t[0], "c%d" % (a0 % 5))
    shard(24, 42, -5, -7, 2.6, R[0]); shard(24, 40, 5, 7, 2.6, R[0]); shard(30, 52, -4, -6, 2.8, R[1]); shard(29, 50, 4, 6, 2.8, R[1]); shard(38, 62, -2, -6, 2.8, R[2]); shard(37, 60, 2, 6, 2.6, R[2]); shard(23, 75, 0, 0, 4.4, R[2])
    # its heart goes from blue to rose
    for a in range(23, 76):
        for c in range(-6, 7):
            if (a + c) % 2 or s.xy(a, c) not in s.px: continue
            col, part = s.px[s.xy(a, c)]
            if part != "c%d" % (23 % 5): continue
            t = (a - 23) / 52; i = R[2].index(col) if col in R[2] else None
            if i is None: continue
            r = R[0] if t < .18 else R[1] if t < .38 else R[2] if t < .68 else R[4]; s.dot(a, c, r[i], part)
    x, y = s.xy(20, 0)
    s.arms(x, y, ".....443\n....4332\n...43322\n..43322.\n.43322..\n43322...\n3322....", {str(i): K[i] for i in range(5)}, {str(i): K[i - 1] for i in range(1, 5)}, "rock")
    gem(s, x - 2, y - 2, 5, CY, "gem")
    grip(s, 6, 17, [K[4], K[3], K[1]], [CY[2], CY[1], CY[0]], 4, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, P, "gem")
    rim = {"c%d" % i: ("#7a58d8", "#3a2070") for i in range(5)}; s.rim({**rim, "rock": ("#524c6c", "#2c2840"), "grip": ("#524c6c", "#2c2840"), "gem": ("#2a6a9c", "#1c4c78", "first")})
    return s


# D: a heart of rose crystal, and a blade so clear one sees through it
def geode_d():
    s = Art(38); S = hexs("4c4a70 8280ac bcbcdc ececfa ffffff"); G = hexs("6a4ab0 a484e8 d8c0ff f6ecff ffffff")
    w = line((27, 4), (56, 4), (64, 3), (75, 0))
    def f(a, k, m, c):
        if k == 0: return G[4]
        if m == 0: return G[0]
        z = (a - c) % 24
        if z in (0, 1, 2, 6): return G[4]
        if c == 0: return G[3]
        return G[2] if c < 0 else G[1]
    s.blade(27, 75, lambda a: -w(a), lambda a: w(a), f, "blade")
    x, y = s.xy(21, 0)
    # wings of silver round the heart
    s.arms(x, y, """
.......444..
.....443332.
....43332...
...4332.....
..4332......
.4332.......
4332........
332.........
""", {str(i): S[i] for i in range(5)}, {str(i): S[max(0, i - 1)] for i in range(5)}, "silver")
    # the heart, its point toward the hand
    s.stamp(x - 6, y - 6, """
.....333...
....33w332.
...33ww3322
..333w33222
.33w3333222
33ww3332221
33w33322221
33333222211
.3332222111
..222221110
""", {"w": "#ffffff", "3": "#ffb4e0", "2": "#f470c0", "1": "#c84298", "0": "#8c2a74"}, "heart")
    grip(s, 6, 15, [S[3], S[2], S[0]], [P[2], P[1], P[0]], 4, 1)
    s.stamp(*[v - 1 for v in s.xy(4, 0)], "43.\n332\n.21", {str(i): S[i] for i in range(5)}, "silver")
    s.rim({"blade": ("#8464d0", "#4a2e8c"), "silver": ("#6a6898", "#3c3a5c"), "heart": ("#c0489c", "#7a2868", "first"), "grip": ("#5c5a84", "#3c3a5c")})
    return s


ALL = [("A", geode_a), ("B", geode_b), ("C", geode_c), ("D", geode_d)]
