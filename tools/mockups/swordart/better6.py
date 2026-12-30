# The Geode Heart three more ways, drawn when the owner asked for it to be better; he then kept the first (s06.py, A). They wait for another place.
from lattice import *
V = hexs("2a1760 482694 7440d4 a274f6 cfaaff f0e2ff ffffff"); P = hexs("a4348c ec6cc4 ffb0e6 ffe8fa ffffff"); CY = hexs("0f4676 1c80b4 46c4ea a0eeff f2ffff"); K = hexs("302c46 4c4664 736c90 a29cba d6d2e2 f6f4fa")


def facet(s, L0, C0, deg, long_, wide, t, part, tip=.62, flare=.86):
    """One crystal: from (L0, C0), leaning `deg` from the blade's own way; its lit face, its middle and its dark one, then the point. t: tones from dark to light, five."""
    ca, sa = math.cos(math.radians(deg)), math.sin(math.radians(deg)); at = lambda u, v: (L0 + u * ca - v * sa, C0 + u * sa + v * ca); h = wide / 2; sh = long_ * tip; b = h * flare
    e1, e2 = -h * .30, h * .42; q1, q2 = -b * .30, b * .42; end = at(long_, -h * .05)
    shape(s, [at(0, -b), at(sh, -h), end, at(sh * .96, e1), at(0, q1)], t[3], part, 12); shape(s, [at(0, q1), at(sh * .96, e1), end, at(sh * .92, e2), at(0, q2)], t[2], part, 12); shape(s, [at(0, q2), at(sh * .92, e2), end, at(sh * 1.02, h), at(0, b)], t[1], part, 12)
    # the point catches the light
    shape(s, [at(sh, -h), end, at(sh * .96, e1)], t[4], part, 12); shape(s, [at(sh * .96, e1), end, at(sh * .92, e2)], t[3], part, 13); return at


# 1: it grows out of a geode that has been cut open; ghosts of itself inside it
def one():
    s = Art(40); L = 54
    # what is behind: the crystals beside it
    for (l0, c0, deg, n, w) in ((15, -4.6, -30, 15.5, 5.2), (15, 4.6, 30, 14.5, 5.0), (12.5, -6.6, -56, 9.5, 3.8), (12.5, 6.6, 56, 9, 3.6)): facet(s, l0, c0, deg, n, w, CY, "small")
    # the great one, by its faces
    h = 5.4; base = 3.9; sh = 41; e1, e2 = -1.5, 2.3; tip = (L, -.2); mix_ = lambda i, l: (V if l < 33 else [mix(a, b, .45) for a, b in zip(V, ["#6a1c74", "#a4348c", "#d85cc0", "#f490d8", "#ffc4f0", "#ffeefc", "#ffffff"])])[i]
    shape(s, [(13, -base), (sh, -h), tip, (sh - 1.5, e1), (13, e1 * .8)], lambda l, c: mix_(4 if l + c * .9 > 20 else 3, l + c), "crystal", 12)
    shape(s, [(13, e1 * .8), (sh - 1.5, e1), tip, (sh - 3, e2), (13, e2 * .8)], lambda l, c: mix_(3 if l - c * .9 > 26 else 2, l - c), "crystal", 12)
    shape(s, [(13, e2 * .8), (sh - 3, e2), tip, (sh + .5, h), (13, base)], lambda l, c: mix_(2 if l - c > 30 else 1, l - c), "crystal", 12)
    # its point: three flat sides that meet
    shape(s, [(sh, -h), tip, (sh - 1.5, e1)], P[4], "crystal", 12); shape(s, [(sh - 1.5, e1), tip, (sh - 3, e2)], P[2], "crystal", 12); shape(s, [(sh - 3, e2), tip, (sh + .5, h)], P[1], "crystal", 12)
    # ghosts: where its point was when it was smaller
    for g in (31, 22): stroke_(s, [(g - 5, -h * .80), (g + 2.4, -1.0)], 1.0, V[6], "crystal", 9, only=("crystal",)); stroke_(s, [(g + 2.4, -1.0), (g - 3.5, 2.4)], 1.0, V[4] if g > 25 else V[3], "crystal", 9, only=("crystal",))
    stroke_(s, [(15, e1 * .85), (sh - 1.5, e1)], .9, V[5], "crystal", 11, only=("crystal",))
    stroke_(s, [(14, -base), (sh, -h)], 1.2, V[6], "crystal", 9, only=("crystal",))
    # the shell it grew in, cut open: rough rock outside, a white band and a violet one where it was cut
    rim_ = bend([(13.6, -9.4), (12.0, -6.4), (10.9, -3), (10.6, 0), (10.9, 3), (12.0, 6.4), (13.6, 9.4)], 5); back_ = [(10.4, 9.6), (7.0, 7.6), (5.0, 4.4), (4.2, 0), (5.0, -4.4), (7.0, -7.6), (10.4, -9.6)]
    shape(s, rim_ + back_, lambda l, c: K[4] if c < -5.5 else K[3] if c < -.6 else K[2] if c < 4.6 else K[1], "rock", 12)
    for poly, q in (([(9.6, -8.8), (7.2, -6.8), (8.4, -4.4), (10.4, -5.6)], 5), ([(7.6, -3.6), (5.6, -2.6), (6.0, .4), (8.4, -.6)], 4), ([(6.4, 2.2), (8.8, 1.6), (8.2, 4.8), (6.6, 4.8)], 1), ([(9.4, 5.6), (11.0, 7.4), (9.0, 8.2), (7.8, 6.6)], 1)): shape(s, poly, K[q], "rock", 12, only=("rock",))
    stroke_(s, [(l - .7, c) for l, c in rim_], 1.5, lambda l, c: "#ffffff" if c < 1 else V[5] if c < 5 else V[4], "rock", 11); stroke_(s, [(l + .9, c * .95) for l, c in rim_], 1.2, lambda l, c: V[2] if c < 0 else V[1], "rock", 12)
    x, y = s.xy(11, -1); gem(s, x - 1, y - 2, 4, [P[0], P[1], P[2], P[4]], "gem")
    grip(s, 2, 6, [K[4], K[3], K[1]], [V[4], V[3], V[1]], 4, 1); gem(s, *[v - 1 for v in s.xy(2, 0)], 3, [CY[1], CY[2], CY[3], CY[4]], "small")
    s.rim({"crystal": ("#8450d4", "#2a1760"), "small": ("#1f78ac", "#123f6c"), "rock": ("#4c4664", "#2a263e"), "grip": ("#4c4664", "#2a263e"), "gem": ("#8a2c78", "#5a1c58")}); return s


# 2: many that grew side by side, each to its own height: blue ones low, violet ones over them, the great one with a rose point
def two():
    s = Art(40)
    T = lambda k: [mix(a, b, k) for a, b in zip(V[1:6], P)]; B = lambda k: [mix(a, b, k) for a, b in zip(V[1:6], CY)]
    for l0, c0, deg, n, w, t, p in ((14, 6.0, 20, 14.5, 4.4, B(.85), 1), (14, -6.0, -20, 16.5, 4.6, B(.85), 1), (14, 4.2, 9, 24, 5.2, T(0), 2), (14, -4.2, -9, 27, 5.4, T(0), 2)): facet(s, l0, c0, deg, n, w, t, "c%d%d" % (p, c0 > 0), tip=.72)
    facet(s, 14, 0, 0, 40.5, 8.6, T(.35), "c0", tip=.70)
    for l, c in ((38, -2.2), (30, 1.5)): stroke_(s, [(l - 4, c - 1.6), (l + 2.0, c + .6)], 1.0, "#ffffff", "c0", 9, only=("c0",))
    shape(s, [(8, -6.6), (11, -8.8), (14.2, -7.6), (15.4, -4.6), (14.4, -2.2), (15.6, 0), (14.4, 2.4), (15.2, 4.8), (14, 7.6), (11, 8.6), (8, 6.2), (7, 2.6), (6.6, 0), (7, -3)], lambda l, c: (K[5] if l > 13 else K[4]) if c < -4.4 else (K[4] if l > 12.6 else K[3]) if c < 0 else (K[3] if l > 12.4 else K[2]) if c < 4 else K[1] if l < 12 else K[2], "rock", 12)
    for l0, c0, deg, n, w in ((11.5, -7.8, -62, 6, 3.2), (11.5, 7.8, 62, 5.6, 3.2)): facet(s, l0, c0, deg, n, w, CY, "small")
    x, y = s.xy(15, 0); gem(s, x - 2, y - 2, 5, [P[0], P[1], P[2], P[4]], "gem")
    grip(s, 3, 9, [K[4], K[3], K[1]], [V[4], V[3], V[1]], 4, 1); gem(s, *[v - 1 for v in s.xy(2, 0)], 3, [P[0], P[1], P[2], P[4]], "gem")
    ed = ("#8450d4", "#2a1760"); bl = ("#2a6cc0", "#1a3a7c"); s.rim({"c0": ed, "c20": ed, "c21": ed, "c10": bl, "c11": bl, "small": ("#1f78ac", "#123f6c"), "rock": ("#4c4664", "#2a263e"), "grip": ("#4c4664", "#2a263e"), "gem": ("#8a2c78", "#5a1c58", "first")}); return s


# 3: cut like a gem, light in one half and night in the other; silver round the heart
def three():
    s = Art(40); S = hexs("464468 7a78a4 b4b4d8 e6e8fa ffffff")
    a, b, c_, d_ = 14, 26, 42, 55; h = 5.6
    # flat sides, as a jeweller cuts them
    F = [([(a, -3), (b, -h), (b + 3, -1.2), (a, 0)], V[4]), ([(b, -h), (c_, -h * .86), (c_ - 5, -1.2), (b + 3, -1.2)], V[5]), ([(c_, -h * .86), (d_, 0), (c_ - 5, -1.2)], "#ffffff"), ([(a, 0), (b + 3, -1.2), (c_ - 5, -1.2), (d_, 0), (c_ - 5, 1.6), (b + 3, 1.6)], V[3]),
         ([(a, 0), (b + 3, 1.6), (b, h), (a, 3)], V[1]), ([(b + 3, 1.6), (c_ - 5, 1.6), (c_, h * .86), (b, h)], V[2]), ([(c_ - 5, 1.6), (d_, 0), (c_, h * .86)], P[1])]
    for poly, col in F: shape(s, poly, col, "crystal", 12)
    for p, q, col in (((b, -h), (b + 3, -1.2), V[6]), ((c_, -h * .86), (c_ - 5, -1.2), V[6]), ((b + 3, 1.6), (b, h), V[3]), ((c_ - 5, 1.6), (c_, h * .86), P[2])): stroke_(s, [p, q], .9, col, "crystal", 10, only=("crystal",))
    shape(s, [(b + 6, -1.2), (c_ - 9, -1.2), (c_ - 13, 1.6), (b + 10, 1.6)], V[4], "crystal", 12, only=("crystal",))
    x, y = s.xy(18, 0)
    # two crystals for quillons, silver that holds them
    facet(s, 11.5, -3.5, -72, 12, 4.6, CY, "small", tip=.66); facet(s, 11.5, 3.5, 72, 12, 4.6, [CY[0]] + CY[:4], "small", tip=.66)
    s.arms(x, y, "....34\n...34.\n..332.\n.3322.\n3322..\n322...", {str(i): S[i] for i in range(5)}, {str(i): S[max(0, i - 1)] for i in range(5)}, "silver"); gem(s, x - 2, y - 2, 5, [P[0], P[1], P[2], P[4]], "gem")
    grip(s, 4, 13, [S[3], S[2], S[0]], [V[4], V[3], V[1]], 4, 1); gem(s, *[v - 1 for v in s.xy(3, 0)], 4, [P[0], P[1], P[2], P[4]], "gem")
    s.rim({"crystal": ("#8450d4", "#2a1760"), "small": ("#1f78ac", "#123f6c"), "silver": ("#5c5a84", "#34325a"), "grip": ("#464468", "#2e2c4c"), "gem": ("#8a2c78", "#5a1c58", "first")}); return s


ALL = [("1", one), ("2", two), ("3", three)]
