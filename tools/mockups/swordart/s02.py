# The Stranger's Quill: four ways it might look, of which the owner chose A, one long feather. The others wait for another boss.
from lattice import *
RAVEN = hexs("241f45 382f6c 5246a6 7e72de b8b0ff f2f0ff"); BLUE = hexs("2c5ad0 58a0ff b4e4ff"); RED = hexs("6a1830 b02a44 f0546a ffb0a8"); INK = hexs("2a2150 4a34a0 7c5cf0 c4b4ff")


def moved(rows, tones): return rows, {str(i): t for i, t in enumerate(tones)}


# A: one long feather, held in a golden claw
def quill_a():
    s = Art(38); R = RAVEN
    mid = curve((22, 0), (40, 1), (58, 0), (73, -5)); wu = line((23, 1), (27, 5), (36, 6), (54, 5), (64, 3), (73, 0)); wl = line((23, 1), (28, 5), (40, 7), (54, 6), (63, 4), (72, 0))
    nick = {(-1, 33), (-1, 34), (-1, 47), (-1, 48), (-1, 58), (1, 37), (1, 38), (1, 51), (1, 52), (1, 60)}
    def vane(a, k, m, c):
        x, y = s.xy(a, c); d = c - mid(a); t = (a - 24) / 48
        if d == 0: return GOLD[4] if a < 62 else BLUE[2]
        if d == 1 and a < 60: return GOLD[2]
        if d < 0:
            if k == 0: return R[4] if t < .7 else BLUE[1]
            base = R[3] if x % 3 else R[2]
            return base if t < .72 else (BLUE[1] if x % 3 else BLUE[0])
        if m == 0: return R[1]
        base = R[2] if y % 3 else R[1]
        return base if t < .75 else (BLUE[0] if y % 3 else R[2])
    s.blade(23, 73, lambda a: mid(a) - wu(a), lambda a: mid(a) + wl(a), vane, "vane")
    # where the vane has come apart
    for side, a, n in ((-1, 34, 4), (-1, 50, 3), (1, 39, 5), (1, 54, 4)):
        for i in range(n):
            w = (wu if side < 0 else wl)(a)
            x, y = s.xy(a + (a + mid(a) + side * w) % 2, mid(a) + side * w)
            if side < 0: s.put(x, y + i, "-")
            else: s.put(x + i, y, "-")
    grip(s, 7, 18, RED[2::-1], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    x, y = s.xy(20, 0)
    s.arms(x, y, """
...4....
...43...
....43..
....432.
....432.
...4332.
.44332..
43332...
3322....
""", *[{str(i): GOLD[i - d] if i - d >= 0 else GOLD[0] for i in range(5)} for d in (0, 1)], "gold")
    gem(s, x - 1, y - 1, 3, RED, "gem")
    s.stamp(*[v - 1 for v in s.xy(4, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"vane": ("#4a3f94", "#241f45"), "grip": ("#6a1830", "#481428"), "gold": ("#8a5424", "#5a3420", "first"), "gem": ("#6a1830", "#481428")})
    return s


# B: a raven's head, and its beak is the blade
def quill_b():
    s = Art(38); R = RAVEN; S = hexs("2e2c50 4c4c80 7c80b8 b0b8e4 e2e8ff ffffff")
    mid = curve((22, -1), (40, -3), (56, -2), (73, 5)); w = curve((24, 5), (38, 4.4), (54, 3.2), (66, 2), (74, 0))
    def beak(a, k, m, c):
        if k == 0: return S[5]
        if k == 1: return S[4]
        if m == 0: return S[1]
        if m == 1: return S[2]
        return S[3] if k <= 3 else S[2]
    s.blade(26, 73, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), beak, "beak")
    # the lower half of it, short, a little open
    low = curve((24, 6), (32, 7), (40, 8)); lw = line((24, 2), (30, 2), (40, 0))
    s.blade(25, 40, lambda a: low(a) - lw(a), lambda a: low(a) + lw(a), lambda a, k, m, c: S[3] if k == 0 else S[1] if m == 0 else S[2], "beak")
    # the head
    cx, cy = s.xy(20, 0)
    s.stamp(cx - 6, cy - 6, """
...4433......
..4433332....
.443333322...
.4333333222..
43333333322..
.33333333221.
.332222333221
..32222332211
..2222223221.
...222222211.
....22221111.
......11111..
........1....
""", {str(i): R[i] for i in range(6)}, "head")
    # its eye, and gold where the beak begins
    s.stamp(cx - 2, cy - 4, "gGo\nGwr\norr", dict(g=GOLD[4], G=GOLD[3], o=GOLD[2], w="#ffffff", r=RED[2]), "head")
    for a, c, q in ((26, -5, 4), (26, -3, 3), (26, -1, 3), (26, 1, 2), (26, 3, 2), (27, -4, 4), (27, -2, 3), (27, 0, 3), (27, 2, 2), (26, 5, 1), (27, 4, 2)): s.dot(a, c, GOLD[q], "gold")
    grip(s, 6, 15, RED[2::-1], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    # feathers at its neck, swept back
    s.stamp(cx + 5, cy - 3, "4...\n34..\n234.\n.234\n..23\n...2", {str(i): R[i] for i in range(6)}, "head", under=True)
    s.stamp(cx - 3, cy + 5, "2.....\n332...\n.3322.\n..2321\n....21", {str(i): R[i] for i in range(6)}, "head", under=True)
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"beak": ("#5a5c94", "#2a284a"), "head": ("#4a3f94", "#241f45"), "grip": ("#6a1830", "#481428"), "gold": ("#8a5424", "#5a3420", "first")})
    return s


# C: a pen: the nib is the point, and its feather spreads back over the hand
def quill_c():
    s = Art(38); R = RAVEN; I = hexs("4a3c5c 9a869c dccbc8 fff4e6 ffffff")
    x0, y0 = s.xy(20, 0)
    # the feather: its barbs run back, straight to the right above and straight down below
    for i in range(0, 17):
        px, py = x0 - i, y0 - i
        n = (4, 6, 7, 8, 8, 8, 7, 7, 6, 6, 5, 5, 4, 3, 3, 2, 1)[i]; n -= 2 if i in (5, 10) else 0
        for t in range(1, n + 1):
            up = R[5] if t == n and i % 2 else R[4] if t >= n - 1 else R[3] if i % 3 else R[2]
            dn = R[2] if t >= n - 1 else R[2] if i % 3 else R[1]
            if t > n - 2 and i < 7: up, dn = BLUE[1] if i % 2 else BLUE[2], BLUE[0]
            s.put(px + t, py, up, "plume"); s.put(px, py + t, dn, "plume")
    s.blade(20, 56, lambda a: -1, lambda a: 1, lambda a, k, m, c: (I[4], I[3], I[1])[c + 1], "shaft")
    # the nib
    w = line((52, 2), (57, 5), (62, 5), (67, 3), (75, 0))
    def nib(a, k, m, c):
        if c == 0 and a >= 61: return INK[1]
        if k == 0: return GOLD[4]
        if m == 0: return GOLD[1]
        return GOLD[3] if c < 0 else GOLD[2]
    s.blade(53, 74, lambda a: -w(a), lambda a: w(a), nib, "gold")
    x, y = s.xy(60, 0); s.stamp(x - 1, y - 1, ".p.\npPp\n.p.", dict(p=INK[1], P=INK[2]), "gold")
    for a, c, q in ((73, 1, 2), (74, 0, 3), (72, 0, 2), (71, 1, 1)): s.dot(a, c, INK[q], "gold")
    grip(s, 5, 18, RED[2::-1], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    s.arms(*s.xy(19, 0), "..44\n.432\n4332\n332.", {str(i): GOLD[i] for i in range(5)}, {str(i): GOLD[max(0, i - 1)] for i in range(5)}, "gold")
    gem(s, x0, y0, 3, RED, "gold")
    s.stamp(*[v - 1 for v in s.xy(3, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"shaft": ("#8c7a94", "#4a3c5c"), "gold": ("#8a5424", "#5a3420"), "plume": ("#4a3f94", "#241f45"), "grip": ("#6a1830", "#481428")})
    return s


# D: a wing: feather beside feather, each shorter than the one before
def quill_d():
    s = Art(38); R = RAVEN; W = hexs("6a5a48 b8a07c ecd8ac fff6dc ffffff")
    spine = curve((22, -4), (40, -6), (58, -5), (74, 1))
    ends = (74, 65, 56, 47, 38)
    for i in reversed(range(5)):
        end = ends[i]; first = 4 * i
        def up(a, first=first): return spine(a) + first
        def lo(a, first=first, end=end): return spine(a) + first + (5 if a < end - 5 else 4 if a < end - 3 else 3 if a < end - 1 else 2)
        def f(a, k, m, c, end=end, i=i):
            tip = a > end - 9
            if m == 0: return BLUE[0] if tip else R[1]
            if tip: return BLUE[2] if k == 0 else BLUE[1]
            return R[3] if k <= 1 else R[2] if k <= 2 else R[1]
        s.blade(24 + i, end, up, lo, f, "vane")
    # short ones at the root, like scales
    for a, off in ((27, 3), (27, 8), (27, 13), (32, 5), (32, 10), (37, 3)):
        c = spine(a) + off; c += (a + c) % 2; x, y = s.xy(a, c); s.stamp(x - 1, y - 1, "44.\n432\n.21", {"4": R[4], "3": R[3], "2": R[2], "1": R[1]}, "vane")
    # the bone along its front
    s.blade(22, 73, lambda a: spine(a) - 2, lambda a: spine(a), lambda a, k, m, c: W[4] if k == 0 else W[3] if k == 1 else W[1], "bone")
    grip(s, 7, 18, RED[2::-1], [GOLD[3], GOLD[2], GOLD[1]], 5, 1)
    x, y = s.xy(20, 0)
    s.arms(x, y, """
.....44.
....433.
....432.
...4332.
.44332..
43332...
3322....
""", *[{str(i): GOLD[i - d] if i - d >= 0 else GOLD[0] for i in range(5)} for d in (0, 1)], "gold")
    gem(s, x - 1, y - 1, 3, RED, "gold")
    s.stamp(*[v - 1 for v in s.xy(4, 0)], "43.\n332\n.21", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"vane": ("#4a3f94", "#241f45"), "bone": ("#8a7a60", "#6a5a48"), "grip": ("#6a1830", "#481428"), "gold": ("#8a5424", "#5a3420", "first")})
    return s


def Smooth(u): u = max(0, min(1, u)); return u * u * (3 - 2 * u)


ALL = [("A", quill_a), ("B", quill_b), ("C", quill_c), ("D", quill_d)]
if __name__ == "__main__":
    from show import sheet
    import sys
    sheet(sys.argv[1], sys.argv[2], [(n, f()) for n, f in ALL])
