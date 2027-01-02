# The twelve in the bag: the same swords, drawn again for eighteen pixels. Fewer things, each larger than it is; the same tones.
from lattice import *
import s01, s02, s03, s04, s05, s06, s07, s08, s09, s10, s11, s12, better6, better8
from s02 import RAVEN, BLUE, RED
N = 18


def small_grip(s, a0, a1, t, band=None, every=3):
    for a in range(a0, a1 + 1):
        for c in (-1, 0):
            if (a + c) % 2 == 0: q = band if band is not None and (a // 2) % every == 0 else t; s.dot(a, c, q[0] if c < 0 else q[-1], "grip")


def tooth():
    s = Art(N); T = STONE
    s.blade(10, 30, lambda a: -2, lambda a: 2, lambda a, k, m, c: MINT[4] if abs(c) <= 1 else MINT[2] if c < 0 else MINT[1], "light")
    for (a0, a1, u, l) in ((12, 16, 4, 4), (20, 24, 4, 3), (28, 34, 3, 3)):
        end = a1 == 34
        def up(a): return -round(u * (1 - max(0, a - a0 - 2) / (a1 - a0 - 2))) if end else -u + (1 if a in (a0, a1) else 0)
        def lo(a): return round(l * (1 - max(0, a - a0 - 2) / (a1 - a0 - 2))) if end else l - (1 if a in (a0, a1) else 0)
        s.blade(a0, a1, up, lo, lambda a, k, m, c: T[5] if k == 0 else T[1] if m == 0 else T[4] if c < 0 else T[2], "stone")
    x, y = s.xy(9, 0); s.arms(x, y, "...4\n..43\n.432\n432.", {"4": T[5], "3": T[3], "2": T[2]}, {"4": T[3], "3": T[2], "2": T[1]}, "guard"); s.stamp(x - 1, y - 1, ".3\n34\n", {"3": MINT[2], "4": MINT[4]}, "light"); s.put(x, y, MINT[4], "light"); s.put(x + 1, y, MINT[2], "light"); s.put(x, y + 1, MINT[2], "light")
    small_grip(s, 4, 7, [LEATHER[3], LEATHER[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "43\n32", {"4": T[5], "3": T[3], "2": T[1]}, "guard")
    s.rim({"stone": ("#5f5a80", "#2f2b48", "first"), "guard": ("#5f5a80", "#2f2b48"), "grip": ("#4c2c28", "#33202a"), "light": ("#2a9c92", "#1a6a70")}); return s


def quill():
    s = Art(N); R = RAVEN; mid = curve((10, 0), (20, 1), (34, -2)); wu = line((11, 2), (14, 4), (26, 3), (34, 0)); wl = line((11, 2), (15, 4), (25, 4), (33, 0))
    def vane(a, k, m, c):
        x, y = s.xy(a, c); d = c - mid(a); tip = a > 26
        if d == 0: return GOLD[4] if not tip else BLUE[2]
        if d < 0: return (R[5] if k == 0 else R[4] if x % 3 else R[3]) if not tip else BLUE[2] if k == 0 else BLUE[1]
        return (R[2] if m == 0 else R[3] if y % 3 else R[1]) if not tip else BLUE[0]
    s.blade(11, 34, lambda a: mid(a) - wu(a), lambda a: mid(a) + wl(a), vane, "vane")
    for a, c, side in ((17, 5, 1), (23, 5, 1), (18, -3, -1), (24, -2, -1)):
        x, y = s.xy(a + (a + c) % 2, c); s.put(x, y, "-")
    x, y = s.xy(9, 0); s.arms(x, y, ".4..\n..43\n..43\n.432\n332.", {str(i): GOLD[i] for i in range(5)}, {str(i): GOLD[max(0, i - 1)] for i in range(5)}, "gold"); s.put(x, y, RED[2], "gem")
    small_grip(s, 3, 7, [RED[2], RED[0]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "43\n32", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"vane": ("#4a3f94", "#241f45"), "grip": ("#6a1830", "#481428"), "gold": ("#8a5424", "#5a3420"), "gem": ("#8a5424", "#5a3420")}); return s


def gulper():
    s = Art(N); J = s03.J; G = s03.GREY; WOOD = s03.WOOD
    up = lambda a: (-4 if (a // 3) % 2 else -3) if a < 26 else line((26, -3), (34, 0))(a); lo = lambda a: (4 if (a // 3) % 2 else 3) if a < 25 else line((25, 3), (33, 0))(a)
    s.blade(11, 34, up, lo, lambda a, k, m, c: J[4] if k == 0 else J[1] if m == 0 else J[3] if k == 1 else J[2], "jelly")
    w = line((11, 1), (25, 1), (29, 0)); s.blade(11, 29, lambda a: -w(a), lambda a: w(a), lambda a, k, m, c: G[3] if c < 0 or a > 27 else G[2] if c == 0 else G[0], "jelly")
    for a, c in ((16, -3), (17, -2), (24, -2)): s.dot(a, c, J[5], "jelly")
    for a, c, n in ((15, 5, 3), (22, 5, 2)):
        x, y = s.xy(a, c)
        for i in range(n): s.put(x, y + i, J[3] if i < n - 1 else J[4], "jelly")
    x, y = s.xy(9, 0); s.arms(x, y, "...4\n..43\n.432\n332.", {str(i): GOLD[i] for i in range(5)}, {str(i): GOLD[max(0, i - 1)] for i in range(5)}, "gold"); s.stamp(x - 1, y - 1, "wr\nrd", dict(w="#ffd0d0", r="#ff6a78", d="#c02c48"), "gold")
    small_grip(s, 4, 7, [WOOD[3], WOOD[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "43\n32", {str(i): GOLD[i] for i in range(5)}, "gold")
    s.rim({"jelly": ("#2f8a4a", "#18463a", "first"), "grip": ("#4a2a28", "#33202a"), "gold": ("#8a5424", "#5a3420")}); return s


def lamp():
    s = Art(N); I = s04.I; L = s04.L; B = s04.BRASS; w = line((11, 3), (27, 3), (34, 0))
    s.blade(11, 34, lambda a: -w(a), lambda a: w(a), lambda a, k, m, c: I[5] if k == 0 else I[1] if m == 0 else I[4] if c < 0 else I[2], "blade")
    # three panes, as one sees them: squares set on their corner in the blade are squares in the picture
    for a in (14, 20, 26):
        x, y = s.xy(a, 0); r = ("wwy\nwyo\nyoo" if a < 26 else "wy\nyo")
        s.stamp(x - 1, y - 1, r, dict(w=L[4], y=L[3], o=L[2]), "blade")
    x, y = s.xy(9, 0)
    s.arms(x, y, "..44\n.4.3\n.43.\n443.\n33..", {str(i): I[i + 1] for i in range(5)}, {str(i): I[i] for i in range(5)}, "iron"); s.stamp(x - 1, y - 1, "43\n32", {"4": L[4], "3": L[3], "2": L[1]}, "flame")
    small_grip(s, 4, 7, [B[3], B[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "54\n42", {"5": I[5], "4": I[4], "2": I[2]}, "iron")
    s.rim({"blade": ("#6a7298", "#2e2e4c"), "iron": ("#5a6088", "#2e2e4c"), "grip": ("#6a3c20", "#43283a"), "flame": ("#a4481c", "#6a3020", "first")}); return s


def ember():
    s = Art(N); F = s05.F; C = s05.C; mid = lambda a: round(1.6 * math.sin((a - 10) * .52)); wide = curve((10, 3), (16, 4), (26, 3), (35, 0))
    s.blade(11, 34, lambda a: mid(a) - round(wide(a)), lambda a: mid(a) + round(wide(a)), lambda a, k, m, c: (lambda d: F[5] if d < .34 else F[4] if d < .62 else F[3] if d < .85 else F[2])(abs(c - mid(a)) / max(1, wide(a))), "fire")
    for a, side, r in ((17, -1, ".2\n32\n23"), (26, -1, "2.\n32"), (22, 1, "2.\n32\n.3")):
        c = mid(a) + side * round(wide(a)); x, y = s.xy(a + (a + c) % 2, c); s.stamp(x - (1 if side > 0 else 0), y - 2, r, {str(i): F[i] for i in range(6)}, "fire", under=True)
    x, y = s.xy(9, 0); s.arms(x, y, ".44.\n..43\n..42\n.432\n332.", {str(i): C[i] for i in range(5)}, {str(i): C[max(0, i - 1)] for i in range(5)}, "iron"); s.stamp(x - 1, y - 1, "54\n43", {str(i): F[i] for i in range(6)}, "fire")
    small_grip(s, 4, 7, [C[4], C[2]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "43\n32", {str(i): C[i] for i in range(5)}, "iron")
    s.rim({"fire": ("#d23a1e", "#8a1c22"), "iron": ("#48343e", "#2e2234"), "grip": ("#48343e", "#2e2234")}); return s


def geode():
    s = Art(N); V, P, CY, K = s06.V, s06.P, s06.CY, s06.K; w = line((10, 2), (14, 3), (27, 3), (34, 0))
    def f(a, k, m, c):
        if k == 0: return V[5]
        if a > 30: return P[3] if c < 0 else P[1]
        if m == 0: return V[1]
        return V[4] if c < 0 and a % 13 > 2 else V[3] if c <= 0 else V[2]
    s.blade(10, 34, lambda a: -w(a), lambda a: w(a), f, "crystal"); x, y = s.xy(9, 0)
    s.stamp(x + 1, y - 6, ".3.\n32.\n321\n321\n.21", {str(i): CY[i] for i in range(4)}, "small", under=True); s.stamp(x - 6, y + 1, ".332.\n32221\n.111.", {str(i): CY[i] for i in range(4)}, "small", under=True)
    s.stamp(x - 2, y - 2, "..43\n.432\n4321\n321.", {str(i): K[i] for i in range(5)}, "rock"); s.put(x - 1, y - 1, P[2], "rock"); s.put(x, y - 1, P[1], "rock"); s.put(x - 1, y, P[1], "rock")
    small_grip(s, 4, 6, [K[4], K[2]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], ".3.\n321\n.1.", {str(i): CY[i] for i in range(4)}, "small")
    s.rim({"crystal": ("#7a48c8", "#3a2070"), "small": ("#2a7cac", "#1c4c78", "first"), "rock": ("#524c6c", "#2c2840"), "grip": ("#524c6c", "#2c2840")}); return s


def starfall():
    s = Art(N); NN = s07.N; S = s07.S; G = s07.G; VI = s07.VI; up = line((11, -3), (26, -3), (34, 0)); lo = line((11, 3), (25, 3), (33, 0))
    def f(a, k, m, c):
        if a >= 33: return NN[6]
        if k == 0: return S[4]
        if m == 0: return S[1]
        t = (a - 11) / 22; return VI[0] if t < .12 else NN[1] if t < .42 else NN[2] if t < .7 else NN[3] if t < .9 else NN[4]
    s.blade(11, 34, up, lo, f, "blade")
    for a, c, q in ((14, 0, 5), (19, 1, 6), (22, -2, 4), (25, 1, 5), (18, -2, 6)): s.dot(a, c, NN[q], "blade")
    x, y = s.xy(9, 0); s.arms(x, y, ".4..\n.44.\n..43\n..43\n.432\n332.", {str(i): S[i] for i in range(5)}, {str(i): S[max(0, i - 1)] for i in range(5)}, "moon"); s.stamp(x - 2, y - 2, "..3..\n..3..\n33433\n..3..\n..2..", {str(i): G[i] for i in range(5)}, "gold")
    small_grip(s, 4, 6, [NN[4], NN[2]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], ".3.\n343\n.2.", {str(i): G[i] for i in range(5)}, "gold")
    s.rim({"blade": ("#5a6cb4", "#1c2460"), "grip": ("#26348a", "#161c56"), "moon": ("#5c6ca8", "#343e74"), "gold": ("#a8642a", "#6e3a1c", "first")}); return s


def tide():
    s = Art(N); T, B, PE = s08.T, s08.B, s08.PE; up = line((10, -2), (15, -5), (16, -2), (22, -5), (23, -2), (28, -4), (34, -1)); lo = line((10, 3), (20, 3), (28, 2), (34, -1))
    def f(a, k, m, c):
        if k == 0: return T[5]
        if m == 0: return T[4]
        if m == 1: return T[1]
        if k == 1: return T[4] if a % 7 > 1 else T[3]
        return T[3] if c < 0 else T[2] if c < 2 else T[1]
    s.blade(10, 34, up, lo, f, "blade"); x, y = s.xy(9, 0)
    s.arms(x, y, ".44.\n4..4\n..34\n.33.\n33..", {"4": T[4], "3": T[3]}, {"4": T[3], "3": T[2]}, "guard"); s.stamp(x - 1, y - 1, "32\n21", {str(i): PE[i] for i in range(4)}, "pearl")
    small_grip(s, 4, 6, [B[3], B[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], ".3.\n321\n.1.", {str(i): PE[i] for i in range(4)}, "pearl")
    s.rim({"blade": ("#2a94a0", "#125064"), "guard": ("#1c7488", "#0f3e54"), "grip": ("#8a5424", "#5a3420"), "pearl": ("#6a64a0", "#4a4478", "first")}); return s


def petal():
    s = Art(N); P = s09.P; WD = s09.WD; mid = curve((10, 0), (24, 0), (34, -2)); w = line((10, 2), (16, 3), (26, 2), (34, 0))
    s.blade(11, 34, lambda a: round(mid(a) - w(a)), lambda a: round(mid(a) + w(a)), lambda a, k, m, c: "#ffffff" if k == 0 else P[2] if m == 0 else P[3] if m == 1 else P[5] if k == 1 else P[4], "blade")
    s.blade(1, 21, lambda a: line((1, 0), (9, -1), (14, -4), (21, -4))(a), lambda a: line((1, 1), (9, 1), (14, -2), (21, -3))(a), lambda a, k, m, c: WD[3] if k == 0 else WD[1] if m == 0 else WD[2], "branch")
    blossom(s, *s.xy(10, 0), 3.1, P[:5], 100); blossom(s, *s.xy(18, -6), 2.4, P[:5], -60)
    x, y = s.xy(12, 6); s.stamp(x - 1, y - 1, "43\n32", {str(i): P[i] for i in range(6)}, "bloom"); x, y = s.xy(25, -5); s.stamp(x, y - 1, "4\n3", {str(i): P[i] for i in range(6)}, "bloom")
    s.rim({"blade": ("#d8689c", "#8a2c62"), "branch": ("#4a2e3c", "#2e1c2c"), "bloom": ("#c44a86", "#7c2458", "first")}); return s


def honey():
    s = Art(N); H = s10.H; D = s10.D; W = s10.W; w = line((16, 2), (24, 1), (34, 0))
    s.blade(15, 34, lambda a: -w(a), lambda a: w(a), lambda a, k, m, c: (D[1] if c > 0 else D[2]) if a > 30 else H[4] if k == 0 else H[1] if m == 0 and w(a) else H[3] if a < 24 else H[2], "sting")
    x, y = s.xy(8, 0); s.stamp(x, y - 7, ".33.\n3223\n3213\n3223\n323.\n.3..", {"3": W[3], "2": W[2], "1": W[1]}, "wing"); s.stamp(x - 7, y, ".332..\n32223.\n3212.3\n.2222.", {"3": W[2], "2": W[1], "1": W[0]}, "wing")
    b = line((9, 3), (12, 4), (17, 3)); s.blade(9, 17, lambda a: -b(a), lambda a: b(a), lambda a, k, m, c: (lambda r: r[0] if k == 0 else r[3] if m == 0 else r[1] if c < 1 else r[2])((H[5], H[3], H[2], H[1]) if ((a - 9) // 2) % 2 else (D[3], D[2], D[1], D[0])), "body")
    s.stamp(x - 1, y - 1, "443\n433\n322", {str(i): H[i] for i in range(6)}, "fur"); small_grip(s, 3, 6, [D[3], D[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "43\n32", {str(i): H[i] for i in range(6)}, "fur")
    s.rim({"sting": ("#b0581a", "#5a2612"), "body": ("#8a4a1c", "#3a2018"), "fur": ("#a8541c", "#5a2612", "first"), "wing": ("#6c9cc8", "#48709c"), "grip": ("#4e2c26", "#2e1a1e")}); return s


def rail():
    s = Art(N); S = s11.S; WD = s11.WD; L = s11.L; BR = s11.BR; half = lambda a: 4 if a < 26 else round(4 * (1 - (a - 26) / 9))
    for a0 in (12, 16, 20, 24): n = min(6, half(a0) + 2); s.blade(a0, a0 + 1, lambda a: -n, lambda a: n, lambda a, k, m, c: WD[3] if c < 0 else WD[2] if c < 3 else WD[1], "wood")
    for side in (-1, 1): s.blade(10, 34, lambda a: side * half(a) - (1 if side < 0 and a < 31 else 0), lambda a: side * half(a) + (1 if side > 0 and a < 31 else 0), lambda a, k, m, c: (S[5] if k == 0 else S[3]) if side < 0 else (S[4] if k == 0 else S[1]), "rail")
    s.blade(30, 34, lambda a: -half(a), lambda a: half(a), lambda a, k, m, c: S[5] if c <= 0 else S[3], "rail"); x, y = s.xy(8, 0)
    s.arms(x, y, "...5\n..54\n.543\n543.", {str(i): S[i] for i in range(6)}, {str(i): S[i - 1] for i in range(1, 6)}, "iron"); s.stamp(x - 2, y - 2, ".443.\n4wW32\n4WWy2\n3wyo1\n.321.", {**{str(i): BR[i] for i in range(5)}, "w": L[3], "W": L[4], "y": L[2], "o": L[1]}, "lamp")
    small_grip(s, 2, 5, [WD[3], WD[1]]); s.put(*s.xy(1, 1), S[4], "iron"); s.put(*s.xy(0, 0), S[2], "iron")
    s.rim({"rail": ("#5c6888", "#2c3250", "first"), "wood": ("#4a3230", "#2e2028"), "iron": ("#5c6888", "#2c3250"), "lamp": ("#8a5424", "#5a3420", "first"), "grip": ("#4a3230", "#2e2028")}); return s


def bone():
    s = Art(N); W = s12.W; B = s12.B; R = s12.R; mid = curve((10, 0), (22, 1), (34, -2)); s.blade(10, 32, lambda a: mid(a), lambda a: mid(a), lambda a, k, m, c: B[3], "cord")
    for a0, n, l in ((12, 3, 6), (18, 3, 6), (24, 2, 5), (29, 2, 3)):
        m0 = mid(a0 + 1)
        for j in range(n, l + 1):
            for side in (-1, 1): a = a0 + 1 + (j - n); c = m0 + side * j; a += (a + c) % 2; s.dot(a, c, W[5] if side < 0 else W[3], "spine")
        s.blade(a0, a0 + 3, lambda a: m0 - n + (1 if a in (a0, a0 + 3) else 0), lambda a: m0 + n - (1 if a in (a0, a0 + 3) else 0), lambda a, k, m, c: W[5] if k == 0 else W[2] if m == 0 else W[4] if c <= m0 else W[3], "spine")
    s.blade(32, 34, lambda a: mid(a) - (1 if a < 34 else 0), lambda a: mid(a), lambda a, k, m, c: W[5], "spine"); x, y = s.xy(9, 0)
    s.arms(x, y, "...4\n..43\n.432\n432.", {str(i): W[i] for i in range(6)}, {str(i): W[i - 1] for i in range(1, 6)}, "guard"); s.stamp(x - 1, y - 1, "43\n32", {str(i): B[i] for i in range(5)}, "gem")
    small_grip(s, 4, 7, [R[3], R[1]]); s.stamp(*[v - 1 for v in s.xy(2, 0)], "54\n42", {str(i): W[i] for i in range(6)}, "guard")
    s.rim({"spine": ("#8c7a88", "#4e4058", "first"), "cord": ("#2a5ea8", "#173066"), "guard": ("#8c7a88", "#4e4058"), "gem": ("#2a5ea8", "#173066", "first"), "grip": ("#6a4a34", "#46302c")}); return s


ALL = [("1  Old Stone's Tooth", tooth), ("2  Stranger's Quill", quill), ("3  Gulper", gulper), ("4  Warden's Lamp", lamp), ("5  Fifth Ember", ember), ("6  Geode Heart", geode), ("7  Starfall", starfall), ("8  Tidecutter", tide), ("9  Petalfall", petal), ("10  Honeysting", honey), ("11  Railcutter", rail), ("12  Whalebone", bone)]


def sheet(path, title, cols=3, z=15):
    from PIL import ImageDraw, ImageFont
    FB = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"; cell = 20 * z + 12; rows = (len(ALL) + cols - 1) // cols; out = Image.new("RGB", (cols * cell + 12, rows * (cell + 40) + 66 + 74), rgb("#1a1921")); d = ImageDraw.Draw(out); d.text((12, 12), title, font=ImageFont.truetype(FB, 34), fill=(246, 224, 160))
    for i, (n, f) in enumerate(ALL):
        a = f(); x, y = 12 + i % cols * cell, 64 + i // cols * (cell + 40); w = 20 * z; d.rounded_rectangle((x, y, x + w - 1, y + w - 1), 8, fill=rgb("#272334"), outline=rgb("#5a5474"), width=z // 3); im = a.image(); b = im.resize((im.width * z, im.height * z), Image.NEAREST); out.paste(b, (x + z, y + z), b); d.text((x + 4, y + w + 5), n, font=ImageFont.truetype(FB, 25), fill=(232, 228, 242))
        q = 3; X = 12 + i * (20 * q + 17); Y = out.height - 72; d.rectangle((X, Y, X + 20 * q - 1, Y + 20 * q - 1), fill=rgb("#272334"), outline=rgb("#5a5474")); c = im.resize((im.width * q, im.height * q), Image.NEAREST); out.paste(c, (X + q, Y + q), c)
    out.save(path); print(out.size)


if __name__ == "__main__":
    import sys; sheet(sys.argv[1], sys.argv[2])
