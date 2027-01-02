# The Warden's Lamp: four ways it might look, of which the owner chose B, lit windows. The others wait for another boss.
from lattice import *
I = hexs("2e2e4c 4a4e72 727ba0 a8b0d0 e0e6f6 ffffff"); L = hexs("a4481c f08c28 ffc44a ffe894 ffffff"); BRASS = hexs("6a3c20 a86a2c dca040 ffd878 fff2c0")


def steel(warm_to, flat=True):
    # A slim blade of steel, warm where the lamp is near.
    def f(a, k, m, c):
        w = max(0, 1 - (a - 26) / warm_to)
        if k == 0: t = I[5]
        elif k == 1: t = I[4]
        elif m == 0: t = I[1]
        elif m == 1: t = I[2]
        else: t = I[3] if c < 0 else I[2]
        if w > 0:
            q = L[4] if k <= 1 else L[3] if c <= 0 else L[2] if m > 0 else L[1]
            n = 1 if w > .72 else .6 if w > .45 else .3 if w > .2 else 0
            t = mix(t, q, n)
        return t
    return f


# A: a lamp in the guard, and its light runs up the blade
def lamp_a():
    s = Art(38)
    w = line((26, 3), (54, 3), (62, 2), (73, 0))
    s.blade(30, 73, lambda a: -w(a), lambda a: w(a), steel(34), "blade")
    # the lamp: a cage of iron, a flame in it
    cage = line((17, 3), (20, 6), (28, 6), (31, 3))
    def glass(a, k, m, c):
        if a <= 18 or a >= 31: return I[4] if c < -1 else I[2] if c > 1 else I[3]
        if k == 0: return I[4]
        if m == 0: return I[1]
        if a in (19, 30): return I[3] if c < 0 else I[1]
        r = abs(a - 24) / 5 + abs(c) / 5
        return L[4] if r < .5 else L[3] if r < .9 else L[2] if r < 1.4 else L[1]
    s.blade(17, 32, lambda a: -cage(a), lambda a: cage(a), glass, "lamp")
    for a in range(20, 30):
        for c in (-3, 3):
            if (a + c) % 2 == 0: s.dot(a, c, I[3] if c < 0 else I[1], "lamp")
    x, y = s.xy(18, 0)
    s.arms(x, y, "...4..\n...43.\n...432\n..4332\n.4332.\n4332..\n332...", {str(i): I[i + 1] for i in range(5)}, {str(i): I[i] for i in range(5)}, "iron", under=True, off=2)
    grip(s, 6, 16, [BRASS[3], BRASS[2], BRASS[1]], [I[2], I[1], I[0]], 3, 1)
    gem(s, *[v - 1 for v in s.xy(4, 0)], 4, [L[1], L[2], L[3], L[4]], "lampknob")
    s.rim({"blade": ("#6a7298", "#34365a"), "lamp": ("#5a6088", "#2e2e4c"), "iron": ("#5a6088", "#2e2e4c"), "grip": ("#6a3c20", "#43283a"), "lampknob": ("#a4481c", "#6a3020")})
    return s


# B: lit windows, one above the other
def lamp_b():
    s = Art(38)
    w = line((23, 5), (56, 5), (62, 4), (74, 0))
    def f(a, k, m, c):
        if k == 0: return I[5]
        if m == 0: return I[1]
        if k == 1: return I[4]
        if m == 1: return I[2]
        if a > 63: return I[4] if c < 0 else I[2]
        z = (a - 24) % 10
        if z <= 1 or a < 25: return I[4] if z == 1 and c < 0 else I[3] if c < 0 else I[2]
        n = abs(z - 5.5) / 4.5 + abs(c) / 5
        return L[4] if n < .55 else L[3] if n < 1.0 else L[2] if n < 1.35 else L[1]
    s.blade(23, 74, lambda a: -w(a), lambda a: w(a), f, "blade")
    x, y = s.xy(20, 0)
    s.arms(x, y, """
.....4443
....43333
...43.232
..432.22.
.4332....
.332.....
4332.....
332......
""", {str(i): I[i + 1] for i in range(5)}, {str(i): I[i] for i in range(5)}, "iron")
    gem(s, x - 2, y - 2, 5, [L[1], L[2], L[3], L[4]], "flame")
    grip(s, 6, 17, [BRASS[3], BRASS[2], BRASS[1]], [I[2], I[1], I[0]], 3, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): I[i + 1] for i in range(5)}, "iron")
    s.rim({"blade": ("#6a7298", "#2e2e4c"), "iron": ("#5a6088", "#2e2e4c"), "grip": ("#6a3c20", "#43283a"), "flame": ("#a4481c", "#6a3020", "first")})
    return s


# C: a lamp that hangs from the guard, and swings
def lamp_c():
    s = Art(38, 45, 7)
    mid = curve((22, 0), (40, 3), (56, 2), (74, -7)); w = curve((22, 3), (40, 4), (58, 3.4), (68, 2), (75, 0))
    def f(a, k, m, c):
        if k == 0: return I[4]
        if m == 0: return L[3] if a < 60 else L[2]
        if m == 1: return L[1] if a < 48 else I[2]
        return I[3] if k <= 2 else I[2]
    s.blade(23, 74, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), f, "blade")
    x, y = s.xy(20, 0)
    s.arms(x, y, "...444.\n..43334\n..32.23\n.432...\n4332...\n332....", {str(i): I[i + 1] for i in range(5)}, {str(i): I[i] for i in range(5)}, "iron")
    gem(s, x - 1, y - 1, 3, [BRASS[1], BRASS[2], BRASS[3], BRASS[4]], "brass")
    # the lamp hangs straight down
    lx, ly = x - 5, y + 6
    s.put(lx + 0, ly, BRASS[3], "brass")
    s.stamp(lx - 4, ly + 1, """
....b....
...bbb...
..bccdd..
..iwwyi..
.iwWWyoi.
.iwWWyoi.
.iwwyyoi.
..iyooi..
..bccdd..
...ddd...
""", dict(b=I[4], c=I[3], d=I[1], i=I[2], W=L[4], w=L[3], y=L[2], o=L[1]), "lamp")
    grip(s, 6, 17, [BRASS[3], BRASS[2], BRASS[1]], [I[2], I[1], I[0]], 3, 1)
    s.stamp(*[v - 2 for v in s.xy(5, 0)], ".43.\n4332\n3321\n.21.", {str(i): I[i + 1] for i in range(5)}, "iron")
    s.rim({"blade": ("#6a7298", "#8a4a24"), "iron": ("#5a6088", "#2e2e4c"), "grip": ("#6a3c20", "#43283a"), "brass": ("#8a5424", "#5a3420", "first"), "lamp": ("#5a6088", "#2e2e4c")})
    return s


# D: a ring of brass with a flame in it, like a small sun
def lamp_d():
    s = Art(38)
    w = line((28, 3), (58, 3), (66, 2), (74, 0))
    def f(a, k, m, c):
        if k == 0: return I[5]
        if m == 0: return I[1]
        if c == 0 and a < 64: return L[3] if a < 46 else L[2]
        if c == 1 and a < 60: return L[1]
        return I[4] if c < 0 else I[2]
    s.blade(29, 74, lambda a: -w(a), lambda a: w(a), f, "blade")
    cx, cy = s.xy(21, 0)
    s.stamp(cx - 6, cy - 6, """
....44444....
..444333332..
.4433...3322.
.43..w....21.
443.wWw...321
43..wWWw..322
43.wwWWWy.322
43.wWWWyy.321
43.ywWyyo.321
.33.yyyo..21.
.3222....211.
..322222111..
....22111....
""", {**{str(i): BRASS[i] for i in range(5)}, "W": L[4], "w": L[3], "y": L[2], "o": L[1]}, "ring")
    # rays
    for dx, dy, q in ((8, -8, 4), (7, -7, 3), (-8, 8, 3), (-7, 7, 2), (0, -9, 4), (0, -8, 3), (-9, 0, 3), (-8, 0, 3), (9, 0, 3), (8, 0, 2), (0, 9, 2), (0, 8, 1)): s.put(cx + dx, cy + dy, BRASS[q], "ring")
    for dx, dy in ((6, -6), (-6, 6)): s.put(cx + dx, cy + dy, BRASS[3], "ring")
    grip(s, 3, 13, [I[4], I[3], I[1]], [BRASS[3], BRASS[2], BRASS[1]], 4, 1)
    s.stamp(*[v - 1 for v in s.xy(2, 0)], "43.\n332\n.21", {str(i): BRASS[i] for i in range(5)}, "ring")
    s.rim({"blade": ("#6a7298", "#34365a"), "ring": ("#8a5424", "#5a3420", "first"), "grip": ("#4a4e72", "#2e2e4c")})
    return s


ALL = [("A", lamp_a), ("B", lamp_b), ("C", lamp_c), ("D", lamp_d)]
if __name__ == "__main__":
    from show import sheet
    import sys
    sheet(sys.argv[1], sys.argv[2], [(n, f()) for n, f in ALL])
