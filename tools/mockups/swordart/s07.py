# Starfall: four ways it might look, of which the owner chose A, a night sky and a moon. The others wait for another boss.
from lattice import *
N = hexs("161c56 1f2f86 2c4cb8 4376e8 78acff bcdeff ffffff"); S = hexs("56649a 8c9cca c2d0ee f2f7ff ffffff"); G = hexs("8a4a1e d8922c ffcc50 fff0a4 ffffff"); VI = hexs("3a2a86 6a4cd0 a486ff")
STAR = "..w..\n..y..\nwywyo\n..yo.\n..o.."


def star(s, x, y, r, part="gold"):
    # A star of four points.
    for i in range(-r, r + 1):
        q = G[4] if abs(i) <= r // 2 else G[3] if i < 0 else G[2]
        s.put(x + i, y, q, part); s.put(x, y + i, q, part)
    if r > 1:
        for dx, dy, q in ((-1, -1, 3), (1, -1, 3), (-1, 1, 3), (1, 1, 2)): s.put(x + dx, y + dy, G[q], part)


# A: the night between two edges of silver, and the moon for a guard
def star_a():
    s = Art(38)
    up = line((24, -5), (58, -5), (66, -3), (75, 0)); lo = line((24, 5), (56, 5), (64, 3), (74, 0))
    def f(a, k, m, c):
        if a >= 73: return N[6]
        if k == 0: return S[4]
        if m == 0: return S[1]
        if k == 1: return S[2]
        if m == 1: return S[0]
        t = (a - 24) / 46
        if m == 2: return N[0] if t < .5 else N[1]
        return VI[0] if t < .14 else N[0] if t < .3 else N[1] if t < .5 else N[2] if t < .72 else N[3] if t < .88 else N[4]
    s.blade(24, 75, up, lo, f, "blade")
    for a, c, q in ((30, 0, 5), (33, -3, 6), (37, 1, 4), (41, -1, 6), (45, 1, 5), (52, 0, 6), (57, -1, 5), (62, 0, 6), (48, -2, 4)): s.dot(a, c, N[q], "blade")
    x, y = s.xy(48, 2); 
    # one larger star half way
    x, y = s.xy(46, 0)
    for dx, dy, q in ((0, 0, 6), (1, 0, 5), (-1, 0, 5), (0, 1, 5), (0, -1, 5)): s.put(x + dx, y + dy, N[q], "blade")
    grip(s, 8, 18, [N[4], N[3], N[1]], [G[3], G[2], G[1]], 5, 1)
    x, y = s.xy(21, 0)
    # the moon, its horns toward the point
    s.arms(x, y, """
..4......
..44.....
...43....
...443...
...4432..
...4332..
..44332..
444332...
33322....
""", {str(i): S[i] for i in range(5)}, {str(i): S[max(0, i - 1)] for i in range(5)}, "moon")
    star(s, x, y, 3); star(s, *s.xy(4, 0), 2)
    s.rim({"blade": ("#5a6cb4", "#1c2460"), "grip": ("#26348a", "#161c56"), "moon": ("#5c6ca8", "#343e74"), "gold": ("#a8642a", "#6e3a1c", "first")})
    return s


# B: a comet: its head at the hand, its tail the blade
def star_b():
    s = Art(38)
    wu = curve((22, 6), (34, 7), (50, 5), (62, 3), (75, 0)); wl = curve((22, 6), (34, 7), (50, 5), (62, 3), (75, 0))
    def f(a, k, m, c):
        z = abs(c); t = (a - 22) / 52
        if t > .9: return N[6]
        if z == 0: return G[4] if t < .5 else N[6]
        if z == 1: return G[3] if t < .32 else N[6] if t < .6 else N[5]
        if z == 2: return G[2] if t < .24 else N[5]
        if z <= 4: return N[4] if c < 0 else N[3]
        return N[3] if c < 0 else N[2]
    s.blade(23, 75, lambda a: -round(wu(a)), lambda a: round(wl(a)), f, "tail")
    # it frays: streaks that come loose toward the point
    for c, a0, a1 in ((-7, 40, 48), (7, 36, 47), (-6, 52, 60), (6, 50, 57), (-4, 62, 70), (4, 60, 68), (-9, 34, 41), (9, 30, 38)):
        for a in range(a0, a1 + 1):
            if (a + c) % 2 == 0: s.dot(a, c, N[4] if c < 0 else N[3], "tail")
    for a in range(30, 75):
        for c in (-8, 8):
            pass
    x, y = s.xy(20, 0)
    # the head: a great star
    s.stamp(x - 8, y - 8, """
........4........
........4........
.......343.......
.......343.......
.......343.......
......23432......
....2233433222...
..3334434443332..
44444444444444433
..3332444442332..
....2233433222...
......23432......
.......243.......
.......232.......
.......232.......
........2........
........2........
""", {str(i): G[i] for i in range(5)}, "gold")
    grip(s, 5, 14, [N[4], N[3], N[1]], [S[3], S[2], S[0]], 4, 1)
    gem(s, *[v - 1 for v in s.xy(3, 0)], 3, [N[2], N[3], N[5], N[6]], "knob")
    s.rim({"tail": ("#2c4cb8", "#1b2470"), "gold": ("#b06a26", "#7a401c", "first"), "grip": ("#26348a", "#161c56"), "knob": ("#26348a", "#161c56")})
    return s


# C: the moon itself, a star hung in its hollow
def star_c():
    s = Art(38)
    mid = curve((20, 6), (34, -3), (52, -5), (66, 0), (75, 8)); w = curve((20, 2), (32, 5), (48, 6), (62, 4), (75, 0))
    def f(a, k, m, c):
        if k == 0: return S[4]
        if k == 1: return S[3]
        if m == 0: return N[4]
        if m == 1: return N[3]
        if m == 2: return N[1]
        return S[2] if k <= 3 else S[1]
    s.blade(22, 75, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), f, "moon")
    for a, c in ((36, -5), (43, -7), (44, -6), (54, -7)): s.dot(a, c, S[1], "moon")
    grip(s, 6, 20, [N[4], N[3], N[1]], [G[3], G[2], G[1]], 5, 1)
    x, y = s.xy(20, 0)
    s.arms(x, y, "....44\n...433\n..4332\n.4332.\n4332..\n332...", {str(i): G[i] for i in range(5)}, {str(i): G[max(0, i - 1)] for i in range(5)}, "gold")
    gem(s, x - 1, y - 1, 3, [N[2], N[3], N[5], N[6]], "knob")
    sx, sy = s.xy(43, 8)
    star(s, sx, sy, 3, "gold")
    for i in range(1, 5): s.put(sx, sy - 3 - i, S[2] if i % 2 else S[0], "chain")
    star(s, *s.xy(4, 0), 2)
    s.rim({"moon": ("#6a7ab4", "#1f2f86"), "gold": ("#a8642a", "#6e3a1c"), "grip": ("#26348a", "#161c56"), "knob": ("#26348a", "#161c56", "first"), "chain": ("#343e74", "#343e74")})
    return s


# D: a stone that fell from there, still hot
def star_d():
    s = Art(38); M = hexs("262a4e 3e4678 6472ac 98a8dc dce6ff ffffff")
    up = lambda a: line((22, -5), (30, -7), (34, -6), (42, -8), (50, -7), (56, -5), (64, -4), (74, 0))(a); lo = lambda a: line((22, 5), (32, 7), (38, 6), (46, 7), (56, 5), (66, 3), (73, 0))(a)
    pits = ((31, -3, 2.2), (41, 2, 2.6), (47, -4, 1.8), (56, 1, 1.6), (34, 4, 1.6))
    def f(a, k, m, c):
        if k == 0: return M[5]
        for pa, pc, r in pits:
            dx, dy = (a - pa) * .707, (c - pc) * .707; d = math.hypot(dx, dy)
            if d < r * .7: return G[3] if d < r * .3 else G[2]
            if d < r: return "#e06a28" if dy + dx * .2 > 0 else M[0]
        if m == 0: return M[0]
        if k <= 2: return M[4]
        if m <= 2: return M[1]
        return M[3] if (a * 3 + c * 5) % 13 < 5 else M[2]
    s.blade(23, 74, up, lo, f, "stone")
    for a, c in ((66, -1), (67, 0), (68, -1), (69, 0), (70, -1), (71, 0), (72, 0)): s.dot(a, c, G[3], "stone")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
......4..
......44.
.....443.
....4433.
...4433..
..4433...
.4433....
4433.....
332......
""", {str(i): G[i] for i in range(5)}, {str(i): G[max(0, i - 1)] for i in range(5)}, "gold")
    star(s, x, y, 2); grip(s, 7, 17, [N[4], N[3], N[1]], [G[3], G[2], G[1]], 5, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, [N[2], N[3], N[5], N[6]], "knob")
    s.rim({"stone": ("#4c5890", "#262a4e"), "gold": ("#a8642a", "#6e3a1c", "first"), "grip": ("#26348a", "#161c56"), "knob": ("#26348a", "#161c56")})
    return s


ALL = [("A", star_a), ("B", star_b), ("C", star_c), ("D", star_d)]
