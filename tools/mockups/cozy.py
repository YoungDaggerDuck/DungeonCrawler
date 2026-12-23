# The cosy things of the Blushgrove (the owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy! Go above and beyond for this! Mission critical task!"): the great old cherry, the tea house, the warm table under the
# tree, lanterns of stone and of paper, the cat, the capybaras in the hot spring, koi, a swing, a hammock. Everything is ours, in the way docs/art/view.md has it: seen from high up, a top about 0.8 as deep as it is wide, light from the upper left, an
# edge that is a step deeper than the thing itself and never black, on whole tiles, on flat ground. blushgrove.py puts them in the place.
#
#   python3 -W ignore tools/mockups/cozy.py out.png          all of them on a sheet

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import blossoms as B  # noqa: E402
from brush import Canvas, field, shifted, specks  # noqa: E402
from kit import Sheet, h, hexc, ramp  # noqa: E402

F = np.float32
STONE = ramp("#4a4458", "#69627a", "#8a8297", "#aba3b0", "#c9c2c8", "#e4dedd", "#f8f4ec")
MOSS = ramp("#2c4a2c", "#3f6a34", "#5a8c3c", "#7fac44", "#aacb58")
WOOD = ramp("#3f2528", "#5a3630", "#784a3a", "#986246", "#b67f56", "#d29f6e", "#ebc592")
DARKWOOD = ramp("#33222a", "#493036", "#614040", "#7c5449", "#986c56", "#b58a6a")
PAPER = ramp("#a4523e", "#d07646", "#ee9c58", "#fbbf78", "#ffd896", "#ffecbc")            # lit from within
ROSY = ramp("#8a3454", "#b54e70", "#d9718d", "#f09cae", "#fcc6cd", "#ffe8e6")
CREAM = ramp("#a88a7c", "#cdae98", "#e6cdb2", "#f5e4cb", "#fff5e2", "#ffffff")
STRAW = ramp("#6b4a34", "#8c6640", "#ad8450", "#c9a264", "#e0bf80", "#f2dba2", "#fdf0c8")
FUR = ramp("#4d3026", "#6a4430", "#8a5c3e", "#a9764e", "#c49464", "#dcb484", "#f0d3a8")
IRON = ramp("#2e2a3a", "#443f54", "#605a72", "#837c92", "#aaa3b2", "#d6d0d6")
TEAL = ramp("#255a5c", "#33797a", "#4a9c97", "#70bdb0", "#a4dbc9", "#dcf5e6")


def drawn(rows, pal, ox=None, oy=None):
    s = Sheet(max(map(len, rows)), len(rows), len(rows[0]) // 2 if ox is None else ox, len(rows) if oy is None else oy)
    for y, r in enumerate(rows):
        for x, c in enumerate(r):
            if c not in ". ": s.on[y, x] = True; s.rgb[y, x] = pal[c] if not isinstance(pal[c], str) else hexc(pal[c])
    return s


def toned(rows, tone, extra=None, ox=None, oy=None):
    """Rows of tone numbers of one ramp, with letters for whatever else is in them."""
    pal = {str(k): c for k, c in enumerate(tone)}; pal.update(extra or {}); return drawn(rows, pal, ox, oy)


def flip(s):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - 1 - s.ox, s.oy); o.rgb[:], o.on[:] = s.rgb[:, ::-1], s.on[:, ::-1]; return o


def onto(*parts):
    """Sheets laid over one another, (sheet, x, y) from the foot of the first: one sheet."""
    x0 = min(x - s.ox for s, x, y in parts); y0 = min(y - s.oy for s, x, y in parts); x1 = max(x - s.ox + s.on.shape[1] for s, x, y in parts); y1 = max(y - s.oy + s.on.shape[0] for s, x, y in parts); o = Sheet(int(x1 - x0), int(y1 - y0), int(-x0), int(-y0))
    for s, x, y in parts: a, b = int(y - s.oy - y0), int(x - s.ox - x0); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); o.rgb[q][s.on] = s.rgb[s.on]; o.on[q] |= s.on
    return o


def only(s, mask):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.rgb[:] = s.rgb; o.on[:] = s.on & mask; return o


# ------------------------------------------------------------------------------------------------------------ the great old cherry

def crown_of(seed, kind):
    """The crown of one of the game's cherries, alone: which pixel is a leaf, its tone, its colour."""
    s = B.cherry(seed, kind); m = s.on & (s.pal != 1); ys, xs = np.nonzero(m); q = (slice(ys.min(), ys.max() + 1), slice(xs.min(), xs.max() + 1)); return m[q], s.rgb[q].astype(F)


BIG = (  # where each crown lies in the great one: across and up from the foot of the trunk, which cherry, its seed; the far ones first
    (-6, 128, "A", 1), (34, 124, "C", 3), (-40, 118, "C", 13), (62, 104, "A", 15), (-68, 98, "A", 9), (14, 108, "A", 5), (-22, 102, "A", 17), (-86, 74, "C", 21), (84, 80, "C", 7), (44, 88, "A", 11), (-50, 80, "A", 19), (4, 82, "C", 23), (66, 66, "A", 25), (-68, 60, "C", 27), (-24, 66, "A", 29), (32, 64, "C", 31), (2, 70, "A", 33))


def old_cherry():
    """
    The oldest cherry there is: nine tiles across, its crown made of the same leaves as every other cherry's, clump over clump, a lighter cap and a deep warm underside; a trunk two tiles thick that has twisted as it grew, boughs one can see in under, roots that
    take hold of the ground, a rope of straw round it. Gives what stands, and the part of the crown that hangs over somebody under it.
    """
    W, H, ox, oy = 236, 196, 118, 178; s = Sheet(W, H, ox, oy); tr = B.Tree(4, W, H, H - oy)
    tr.bough([(-1, 16, 22), (2, 24, 21), (-1, 36, 21), (1, 48, 24)]); tr.bough([(-5, 34, 15), (-20, 47, 12), (-40, 57, 9), (-62, 68, 7)]); tr.bough([(6, 33, 15), (22, 45, 12), (44, 53, 9), (66, 64, 7)]); tr.bough([(-2, 40, 13), (-10, 60, 10), (-24, 78, 7)]); tr.bough([(3, 40, 13), (14, 60, 10), (24, 80, 7)]); tr.bough([(-26, 50, 7), (-30, 62, 5), (-46, 72, 4)]); tr.bough([(28, 48, 7), (36, 62, 5), (50, 74, 4)])
    # its foot: it spreads as it comes down and parts in toes, each round, lit on its left, with a dark cleft beside it
    X, Y = tr.X, tr.Y; f = np.clip((26 - Y) / 30, 0, 1); hw = 11 + 3 * f + 21 * np.clip((13 - Y) / 17, 0, 1) ** 2.2; u = (X + 0.5) / hw; toes = ((-0.98, -0.62, -1), (-0.62, -0.16, -5), (-0.16, 0.30, -7), (0.30, 0.68, -5), (0.68, 0.99, -1)); 
    for (a_, b_, low) in toes:
        k = (u - a_) / (b_ - a_); m = (k >= 0) & (k < 1) & (Y > low - 1 + 5.0 * np.abs(2 * k - 1) ** 2.4) & (Y < 27); tr.on |= m; tr.t[m] = (3.9 - 2.5 * k ** 1.6 - 0.9 * np.clip(u, -0.6, 1) - 1.0 * (k > 0.86) * f - 0.9 * (Y < low + 2) + 0.5 * (k < 0.3) * (k > 0.08))[m]
    # the bark: furrows that run up it and turn with it, bands across, a hollow, moss on the side away from the light
    X, Y = tr.X, tr.Y; b = tr.on; twist = field(X + 60 + 4 * np.sin(Y / 9), Y * 0.30 + 40, 3.6, 7); tr.t[b & (twist > 0.66)] += 0.7; tr.t[b & (twist < 0.33)] -= 0.9; tr.t = np.clip(tr.t, 0.4, 5.3); band = b & ((np.round(Y + 2 * np.sin(X / 5)) % 11) < 1.5) & (np.abs(X) < 9) & (Y > 8) & (field(X, Y, 6, 3) > 0.45); tr.t[band] -= 0.9
    hole = ((X - 1.5) / 3.4) ** 2 + ((Y - 25) / 5.6) ** 2 < 1; ring = ((X - 1.5) / 5.0) ** 2 + ((Y - 25.4) / 7.4) ** 2 < 1; tr.t[ring & ~hole] = np.clip(3.6 - 0.35 * (X - 1.5) + 0.2 * (Y - 25), 1.2, 5)[ring & ~hole]; tr.t[hole] = 0.1
    s.on[:] = b; s.rgb[:] = np.asarray(B.CHERRY, F)[np.clip(np.round(tr.t), 0, 6).astype(int)]; mo = b & ~hole & ~ring & (field(X, Y * 1.2, 5, 21) + 0.010 * X - 0.006 * Y > 0.80) & (Y < 20) & (X < 6); s.rgb[mo] = np.asarray(MOSS, F)[np.clip(np.round(tr.t * 0.62 + 0.1), 0, 3).astype(int)][mo]
    # the rope
    rope = b & (np.abs(Y - 16.5 + 0.018 * X * X) < 2.4) & (np.abs(X) < 15); u = np.round(X + Y).astype(int) % 5; s.rgb[rope] = np.asarray(STRAW, F)[np.clip(np.round(4.3 - 0.13 * X - 1.5 * (u < 1) - 0.9 * (Y < 14.4)), 0, 6).astype(int)][rope]
    for k, x in enumerate((-7, -1, 5)):                                                                      # tufts of straw and a folded paper between them
        for j in range(5 if k != 1 else 6):
            for i in (0, 1) if k != 1 else (0, 1, 2): a, c = int(oy - 13.4 + j - (abs(x) < 3)), int(ox + x + i + (j % 2 if k == 1 else 0)); s.rgb[a, c] = np.asarray(STRAW if k != 1 else CREAM, F)[(4 if i == 0 else 3) - (j > 3)]; s.on[a, c] = True
    # the crown, from the far clumps to the near
    tone = np.zeros((H, W), F); leaf = np.zeros((H, W), bool); col = np.zeros((H, W, 3), F); order = np.zeros((H, W), int)
    for k, (cx, cy, kind, seed) in enumerate(BIG):
        m, rgb = crown_of(seed, kind); hh, ww = m.shape; a, c = int(oy - cy - hh / 2), int(ox + cx - ww / 2); q = (slice(a, a + hh), slice(c, c + ww)); near = np.zeros((H, W), bool); near[q] = m; dark = np.zeros_like(near)
        for d in range(1, 5): dark |= shifted(near, 0, d) | shifted(near, 1, d) | shifted(near, -1, d)
        dark |= shifted(near, 2, 1) | shifted(near, 3, 2); e = dark & leaf & ~near; col[e] *= np.array([0.90, 0.60, 0.72]); col[q][m] = rgb[m]; leaf |= near; order[near] = k + 1
    high = np.clip((Y - 44) / 96, 0, 1); f = 0.80 + 0.27 * B.smooth(0.0, 0.75, high) - 0.10 * np.clip((X - 30) / 70, 0, 1); f = np.floor(f * 22 + 0.5) / 22; tint = np.stack([0.5 + 0.5 * f + 0.02, f * (0.93 + 0.07 * high), f * (0.985 + 0.015 * high)], -1); col *= tint
    under = leaf & ~shifted(leaf, 0, -7) & (Y < 66); col[under] *= np.array([0.80, 0.68, 0.76])
    s.on |= leaf; s.rgb[leaf] = np.clip(col, 0, 255)[leaf]; s.leafy = leaf; s.trunk = b & ~leaf; return s


def by_night(s, k):
    """The old cherry when it is dusk by `k`: its crown goes to violet from the top down, and stays warm below, where the lanterns are."""
    if k <= 0: return s
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); yy = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]][0]; high = np.clip((s.oy - yy - 46) / 70, 0, 1)[..., None] * k; high = np.floor(high * 8 + 0.5) / 8; o.on[:] = s.on; o.rgb[:] = s.rgb * (1 - high + high * np.array([0.94, 0.80, 0.98])); return o


# ------------------------------------------------------------------------------------------------------------ lanterns

def stone_lantern(seed=0, lit=1.0):
    """A lantern of stone: a broad cap with moss and petals on it, a chamber with a flame in it, a waist, a foot. What stands, and what shines."""
    rows = [
        ".......34.......",
        "......3553......",
        "......2432......",
        "....34555432....",
        "..345666555432..",
        ".34566666555432.",
        "3456666655554321",
        "3455666555554321",
        "2345555555543210",
        ".22333333333210.",
        "...1gggggggg0...",
        "...3ggGWGggg1...",
        "...3gGWWWGgg1...",
        "...3ggGWGggg1...",
        "...2gggggggg1...",
        "..344444443321..",
        "...2222222210...",
        ".....444321.....",
        ".....344321.....",
        ".....344321.....",
        "....34444321....",
        "..3455555432 1..".replace(" ", ""),
        "..3444443321 0..".replace(" ", ""),
        "...22222211.....",
    ]
    rows = [(r + "." * 16)[:16] for r in rows]; g = lambda a, b: hexc(a) * lit + hexc(b) * (1 - lit); s = toned(rows, STONE, dict(g=g("#ffb052", "#4a3a4a"), G=g("#ffdc86", "#5a4854"), W=g("#fff8d8", "#6a5660")), 8, 23)
    for y in range(3, 9):
        for x in range(16):
            if s.on[y, x] and field(np.array(x * 1.0 + 20 * seed), np.array(y * 1.5), 4.0, 5 + seed) > 0.60: s.rgb[y, x] = MOSS[2 + (y < 6) + (x < 7) - (x > 12)]
    for k in range(3): x, y = 3 + int(10 * h(k, 1, seed)), 4 + int(4 * h(k, 2, seed)); s.rgb[y, x] = B.PINK[5]; s.rgb[y, min(15, x + 1)] = B.PINK[4]
    glow = only(s, np.isin(np.array([[c for c in r] for r in rows]), list("gGW"))) if lit > 0.05 else None
    if glow is not None: s.rgb[~glow.on] = s.rgb[~glow.on] * (1 - lit * np.array([0.16, 0.22, 0.26]))
    return s, glow


LAMP = [
    "...22...",
    "..1111..",
    ".344443.",
    "34555543",
    "23444432",
    "45555554",
    "34444443",
    "45555544",
    "23444332",
    ".344432.",
    "..1111..",
    "...rr...",
    "...rR...",
    "...r....",
]


def paper_lantern(kind=0, lit=1.0):
    """A lantern of paper on a string: ribs round it, a cap and a foot of wood, a tassel. Cream, rose or amber."""
    pal = [PAPER, ramp("#96385a", "#c8506e", "#ea7488", "#fa989c", "#ffbcb0", "#ffdccc"), ramp("#9c4424", "#cc6026", "#ee8432", "#faa44c", "#ffc070", "#ffdca4")][kind % 3]; dim = np.array([0.62, 0.56, 0.62]) * (1 - lit) + lit; s = toned(LAMP, [np.asarray(c) * dim for c in pal], dict(r=ROSY[2], R=ROSY[1]), 4, 1)
    for x in range(8):
        for y in (1, 10):
            if s.on[y, x]: s.rgb[y, x] = DARKWOOD[1]
    m = np.zeros_like(s.on); m[2:10] = True; return s, only(s, m)


# ------------------------------------------------------------------------------------------------------------ the warm table

def quilted(w=54, d=30, lift=8):
    """
    A low table with a quilt under its board, so that who sits at it is warm to the waist (three tiles by two): the board seen from above, the quilt falling from it all round and spread out on the mat; roses and cream in a check, a flower in each square.
    """
    W_, H_ = w + 4, d + lift + 6; s = Sheet(W_, H_, W_ // 2, H_ - 3); yy, xx = np.mgrid[0:H_, 0:W_]; X, Y = xx - W_ // 2 + 0.5, yy - (H_ - 3) + 0.5; hw = w / 2
    r = np.maximum(np.abs(X) / hw, 0) ** 4 + np.maximum(np.abs(Y + d / 2) / (d / 2 + 2), 0) ** 4; wave = 0.05 * np.sin(X * 0.55 + 1) + 0.04 * np.sin(Y * 0.7); q = r < 1.0 + wave; edge = np.clip((1 - np.maximum(np.abs(X) / hw, np.abs(Y + d / 2) / (d / 2 + 2))) * hw, 0, 9)
    a, c = np.floor((X + 90) / 6).astype(int), np.floor((Y + 90) / 6).astype(int); chk = (a + c) % 2; u, v = (X + 90) % 6 - 3, (Y + 90) % 6 - 3; fall = 3.5 - 0.055 * X * (np.abs(X) > hw - 9) - 0.10 * (Y + d / 2) * (Y > -9) + 0.55 * np.sin(X * 0.42 + 0.6) * (Y > -9) - 0.9 * (edge < 1.4)
    s.on[:] = q; T = lambda ramp_, t: np.asarray(ramp_, F)[np.clip(np.round(t), 0, len(ramp_) - 1).astype(int)]; s.rgb[:] = np.where(chk[..., None] > 0, T(ROSY, fall - 0.4), T(CREAM, fall + 0.1)); fl = (np.abs(u) + np.abs(v) < 1.7); s.rgb[fl & (chk > 0)] = CREAM[4]; s.rgb[fl & (chk == 0)] = ROSY[3]; hem = q & (edge < 1.6); s.rgb[hem] = T(ROSY, fall - 1.3)[hem]
    # the board, a hand higher
    bw, bd = w - 20, d - 8; top = (np.abs(X) < bw / 2) & (Y > -d - lift + 7) & (Y < -d - lift + 7 + bd); y0 = -d - lift + 7; t = 4.4 + 0.5 * (np.floor((Y - y0) / 5.5) % 2) - 0.9 * (np.abs((Y - y0) % 5.5) < 0.9) + 0.6 * (specks(xx // 5, yy // 5, 4) - 0.5) - 0.02 * X; t[(np.abs(X) > bw / 2 - 1.2)] = 5.2; t[(Y < y0 + 1)] = 5.8; t[X > bw / 2 - 1.2] = 3.4; s.on |= top; s.rgb[top] = T(WOOD, t)[top]
    lip = (np.abs(X) < bw / 2) & (Y >= y0 + bd) & (Y < y0 + bd + 3); s.on |= lip; s.rgb[lip] = T(WOOD, 2.2 - 0.8 * (Y > y0 + bd + 1))[lip]; sh = (np.abs(X) < bw / 2 + 1) & (Y >= y0 + bd + 3) & (Y < y0 + bd + 5); s.rgb[sh] *= 0.72; s.board = (y0, bd); return s


def teapot():
    """A round pot of green-blue clay with its lid and knob, a handle of cane over it, a spout to the left."""
    return toned(["....hhhhhh......", "...h......h.....", "...h..44..h.....", "...h.1331.h.....", "...i445554i.....", "33.45555543 1...".replace(" ", ""), "443455555432 1..".replace(" ", ""), ".3444555443211..", "..344444433211..", "...3333332211...", "....22221111....", ".....111100....."], TEAL, dict(h=STRAW[2], i=STRAW[1]), 7, 12)
def cup(): return drawn([".aaaa.", "abttba", "cabbad", ".ccdd."], dict(a=CREAM[5], b=CREAM[3], c=CREAM[2], d=CREAM[1], t="#9ab04a"), 3, 4)
def oranges(): return drawn(["....gG.....", "...oOoO....", ".oOOOOOoO..", "oOOooOOOoo.", "wwwwwwwwwwv", ".wwwwwwwvv.", "..vvvvvv..."], dict(g="#4c8a3c", G="#7ab44c", o="#ee8a2c", O="#ffb048", w=CREAM[4], v=CREAM[2]), 5, 7)
def dango(): return drawn(["..pp......", ".pPPww....", ".pPwWWgg..", "..wwWgGGg.", "bbbbbgggb b".replace(" ", ""), ".cccccccc."], dict(p="#e8809c", P="#f8a8b8", w="#efe2cc", W="#fffaf0", g="#8cb050", G="#b8d474", b=WOOD[4], c=WOOD[2]), 5, 6)


def table():
    q = quilted(); y0, bd = q.board; return onto((q, 0, 0), (oranges(), -10, y0 + 12), (teapot(), 11, y0 + 13), (cup(), -3, y0 + 20), (cup(), 6, y0 + 21), (dango(), 0, y0 + 11))


def cushion(k=0):
    r = [ROSY, CREAM, TEAL][k % 3]; return toned(["..44444443..", ".4555555543.", "455544455532", "455433445542", "445544455432", ".4444444332.", "..11111111.."], [r[min(len(r) - 1, i)] for i in range(6)], None, 6, 7)


def mat(tw=6, th=4):
    """A mat of woven rushes, flat on the ground: two broad pieces with a dark green hem, its weave running along each."""
    w, d = tw * 16, th * 16; s = Sheet(w, d, w // 2, d // 2); yy, xx = np.mgrid[0:d, 0:w]; half = d // 2; pal = ramp("#7f8a4c", "#9aa35a", "#b3b96c", "#c9cb80", "#dcdb98", "#ecebb4"); t = 3.0 + 0.8 * (yy % 3 == 0) - 0.5 * (yy % 3 == 2) + 0.7 * (specks(xx // 7, yy, 4) - 0.5) + 0.5 * (field(xx * 1.0, yy * 2.0, 20, 5) - 0.5); s.on[:] = True; s.rgb[:] = np.asarray(pal, F)[np.clip(np.round(t), 0, 5).astype(int)]
    hem = (yy < 3) | (yy >= d - 3) | (np.abs(yy - half + 0.5) < 2); s.rgb[hem] = np.asarray(ramp("#4d2f45", "#6b3f57", "#8c546c", "#ad7084"), F)[np.clip(1.6 + 1.4 * ((xx // 3 + yy) % 4 == 0) - 0.6 * (yy % 2), 0, 3).astype(int)][hem]; s.on[[0, 0, -1, -1], [0, -1, 0, -1]] = False; s.rgb[-1] *= 0.8; s.rgb[:, -1] *= 0.9; return s


# ------------------------------------------------------------------------------------------------------------ who lives here

CAT = dict(o="#e8924a", O="#c06c34", l="#f7b46c", w="#fff6ea", W="#e3cdbf", k="#5b4450", K="#43303c", p="#f29aa8", e="#3a2630", g="#7cae54")
CAT_SLEEP = [
    ["......kkoo......", "....wkkkooool...", "..wwwkkooooolo..", ".wwwwwooollooOok", "wwwWwwwoooooookk", "wwWwwwwwowwookoo", "WwwwwwwweewwweeO", ".WwwwwwwwwppwwO.", "..WWoooOwwwwwO..", "....OOooooooO..."],
    ["................", "......kkoo......", "...wwkkkooool...", ".wwwwwkooooolook", "wwwWwwwoooooookk", "wwWwwwwwowwookoo", "WwwwwwwweewwweeO", ".WwwwwwwwwppwwO.", "..WWoooOwwwwwO..", "....OOooooooO..."],
]
CAT_SIT = [".o....k.....", ".oo..kk.....", ".ooookk.....", ".oeowek.....", ".wwppww.....", "..wwww......", "..wwwwo.....", ".wwwwwoo....", ".wwwwooko...", ".wwwwokkko..", ".wwwwookkoOo", ".wWwWoooo.OO", ".WW.WWOO...."]
CAT_WALK = [
    [".............O..", ".k..o........Oo.", ".kkoo.........oo", ".kekoe........oo", ".wwppwoookkoooO.", "..wwwwoookkkooO.", "...wwwwwoooooo..", "...wwwwwwwwwoo..", "...ww..w..oo.o..", "..ww...w.oo...o.", "..W....W.O....O."],
    ["..............O.", ".k..o.........Oo", ".kkoo.........oo", ".kekoe.......oo.", ".wwppwoookkoooO.", "..wwwwoookkkooO.", "...wwwwwoooooo..", "...wwwwwwwwwoo..", "...www....ooo...", "....w.....oo....", "....WW....OO...."],
]


def cat(what="sleep", k=0): return drawn({"sleep": CAT_SLEEP, "sit": [CAT_SIT], "walk": CAT_WALK}[what][k % len({"sleep": CAT_SLEEP, "sit": [CAT_SIT], "walk": CAT_WALK}[what])], CAT)


CAPY = dict(a=FUR[1], b=FUR[2], c=FUR[3], d=FUR[4], e=FUR[5], n=FUR[0], z="#3a221e", o="#ee8a2c", O="#ffb850", g="#5c9a44")
CAPYBARA = [  # in the water to its shoulders, looking at us and a little to the west, its eyes shut: a big square nose, small ears, a broad back behind it
    "...ab.....ba.......",
    "..abccddddcba......",
    "..cdeeeeeeddc......",
    ".cdeeffffeedcbbb...",
    ".deeeffffeeddccbbb.",
    ".dzzeffffezzdcccbbb",
    ".deeeefffeeddccccbb",
    ".deeeeeeeeeddccccbb",
    ".ddebbbbbbeddccccbb",
    "..dbnbbbbnbdcccccb.",
    "..ddbbnnbbddccccbb.",
    "...cddddddccccbbb..",
]
PUP = ["..a....a...", ".bcdddcba..", ".deeeeedbb.", ".zzeeezzcbb", ".deeeeedcbb", ".dbnbnbdccb", "..dbbbdccb.", "...ddddcb.."]


def capybara(fruit=True, small=False, ears=False):
    rows = PUP if small else CAPYBARA; s = drawn(rows, dict(CAPY, f=FUR[6]), 6 if not small else 4, len(rows))
    if ears and not small: s.on[0, 9:11] = False; s.on[0, 10:12] = True; s.rgb[0, 10:12] = FUR[1]
    if fruit: s = onto((s, 0, 0), (drawn(["...G.", "..gG.", ".oOOo", "oOWOo", "oOOoo", ".ooo."], dict(CAPY, G="#7cb84c", W="#ffe0a0"), 2, 5), 0 if not small else 0, -10 if not small else -6))
    return s


KOI = {"red": dict(a="#e8542c", b="#ff7e44", c="#fff4e6", d="#c23a24", e="#f0d8c8", t="#ffb890"), "white": dict(a="#f4e8e0", b="#ffffff", c="#ee5a34", d="#cbb8b8", e="#f9d9cc", t="#ffffff"), "gold": dict(a="#e8a02c", b="#ffd05a", c="#fff0b8", d="#b8741e", e="#ffe08a", t="#ffe9a0"), "ink": dict(a="#3a3850", b="#5c5a78", c="#f8ece4", d="#26243a", e="#e8603c", t="#a8a4bc")}


def koi(which="red", swing=0.0, turn=0.0, long=17):
    """A koi from above: a round head, a body that bends as it swims, fins at its sides, a tail like cloth. `turn` which way it goes, `swing` where its tail is."""
    p = KOI[which]; R = long // 2 + 6; s = Sheet(R * 2 + 1, R * 2 + 1, R, R); c, n = np.cos(turn), np.sin(turn); T = {}
    def put(u, v, col):
        bend = 0.028 * (0.5 * long - u) ** 2 * np.sin(swing) * 0.16; v = v + bend; x, y = u * c - v * n, (u * n + v * c); a, b = int(np.round(R + y)), int(np.round(R + x))
        if 0 <= a < 2 * R + 1 and 0 <= b < 2 * R + 1: s.on[a, b] = True; s.rgb[a, b] = hexc(p[col])
    for u in np.arange(-long * 0.62, long * 0.5, 0.45):
        f = (u + long * 0.5) / long; w = 2.6 * np.sin(np.clip(f, 0, 1) * np.pi * 0.86 + 0.28) ** 0.8 if f > 0.05 else 0.7
        for v in np.arange(-w, w + 0.01, 0.45): patch = np.sin(u * 0.9 + 1.2 * (which == "white")) + 0.5 * np.sin(v * 1.4 + u * 0.4) > 0.35; put(u, v, "d" if v > w - 0.6 else "c" if patch and abs(v) < w - 0.4 else "b" if v < 0 else "a")
    for u in np.arange(-long * 0.86, -long * 0.44, 0.5):                                                       # the tail: two soft lobes with a notch between, like cloth in the water
        f = (-long * 0.44 - u) / (long * 0.42); w = 0.6 + 2.5 * f ** 0.8; notch = max(0, f - 0.55) * 4.0
        for v in np.arange(-w, w + 0.01, 0.5):
            if abs(v) >= notch: put(u, v, "t" if abs(v) > w * 0.45 else "e")
    for sgn in (-1, 1):
        for k in range(3): put(long * 0.17 - k * 0.9, sgn * (2.4 + k * 0.6), "t" if k else "e")
        put(-long * 0.12, sgn * 2.6, "e")
    return s


# ------------------------------------------------------------------------------------------------------------ the tea house

THATCH = ramp("#4c3630", "#6a4a38", "#8a6444", "#a98154", "#c49e68", "#dcbc84", "#f0d9a6")


def tea_house(lit=1.0, night=0.0):
    """
    A tiny house for tea, six tiles by three on the ground: a great soft roof of thatch, which from up here is most of it, thick at its edge, with a ridge bound in bundles, moss, and petals that have settled; under it two paper windows with a light behind
    them, a cloth in the door, a porch of planks. Gives what stands and what shines.
    """
    W, H, ox, oy = 136, 116, 68, 104; s = Sheet(W, H, ox, oy); yy, xx = np.mgrid[0:H, 0:W]; X, Y = (xx - ox + 0.5).astype(F), (oy - yy - 0.5).astype(F); T = lambda r, t: np.asarray(r, F)[np.clip(np.round(t), 0, len(r) - 1).astype(int)]; glow = np.zeros((H, W), bool)
    def paint(m, r, t): s.on[m] = True; s.rgb[m] = T(r, np.broadcast_to(t, m.shape))[m]
    # the porch, flat on the ground, and the wall
    po = (np.abs(X) < 47) & (Y > -10) & (Y < 6); r_ = np.floor((6 - Y) / 4).astype(int); paint(po, WOOD, 4.3 + 0.35 * (r_ % 2) - 1.5 * ((6 - Y) % 4 > 2.9) + 0.6 * ((6 - Y) % 4 < 1) - 0.9 * (np.floor(X + 100 + r_ * 17) % 31 == 0) + 0.8 * (specks(xx // 7, r_, 3) - 0.5) - 1.2 * (Y > 2.4) + 0.5 * (X < -45) - 0.6 * (X > 45)); e = (np.abs(X) < 47) & (Y > -13) & (Y <= -10); paint(e, WOOD, 1.8 - 0.8 * (Y < -11.6) - 0.9 * (np.floor(X + 100) % 24 < 2))
    wall = (np.abs(X) < 43) & (Y > 5) & (Y < 34); paint(wall, CREAM, 2.7 - 1.1 * (Y > 24) - 0.8 * (Y > 28) + 0.5 * (field(X, Y, 9, 4) - 0.5) - 0.010 * X); paint(wall & (Y < 10), WOOD, 2.0 - 1.0 * (np.floor(X + 100) % 6 == 5) - 0.5 * (Y < 7))
    for x in (-42, -14, 13, 41): paint((np.abs(X - x) < 2) & (Y > 4) & (Y < 34), DARKWOOD, 3.0 - 1.2 * (X > x) - 0.9 * (Y > 26))
    for x0, x1 in ((-37, -19), (19, 37)):                                                                      # the windows: a frame, paper, bars
        fr = (X > x0) & (X < x1) & (Y > 10) & (Y < 28); paint(fr, DARKWOOD, 2.4); pa = (X > x0 + 1) & (X < x1 - 1) & (Y > 11) & (Y < 27); bar = pa & ((np.floor(X - x0) % 6 == 0) | (np.floor(Y - 11) % 6 == 5)); d = np.hypot((X - (x0 + x1) / 2) / 9, (Y - 18) / 9); warm = 4.6 - 1.7 * d; s.on |= pa; s.rgb[pa] = (T(PAPER, warm) * lit + T(CREAM, 1.8 - 0.4 * d) * np.array([0.86, 0.80, 0.86]) * (1 - lit))[pa]; s.rgb[bar] = T(DARKWOOD, np.full(X.shape, 2.6))[bar]; glow |= pa & ~bar
    door = (np.abs(X) < 12) & (Y > 5) & (Y < 29); s.on |= door; s.rgb[door] = (np.array([214, 128, 66]) * lit + np.array([62, 40, 50]) * (1 - lit)) * (1 - 0.030 * np.clip(Y - 5, 0, 12))[door][:, None]; glow |= door & (Y < 15)
    cl = (np.abs(X) < 11.5) & (Y > 14 + 0.9 * np.sin(X * 0.8)) & (Y < 28); slit = np.isin(np.floor(X).astype(int), (-4, 4)) & (Y < 25); paint(cl & ~slit, ROSY, 2.8 + 0.6 * np.sin(X * 0.8 + 0.5) - 0.9 * (Y > 26)); fl = np.minimum.reduce([np.hypot(X - 2.2 * np.cos(a), Y - 20.5 - 2.2 * np.sin(a)) for a in np.arange(5) * 1.2566 + 1.57]) < 1.6; s.rgb[fl & cl] = CREAM[4]; s.rgb[(np.hypot(X, Y - 20.5) < 1.1) & cl] = np.array([246, 190, 92])
    # the roof: from the ridge down to a thick soft edge, and the far slope beyond the ridge
    n = np.clip((Y - 28) / 62, -0.2, 1.2); half = 63 - 27 * np.clip(n, 0, 1) ** 1.25 + 1.4 * np.sin(Y * 0.5) * 0.3; low = 27 + 5.0 * (np.abs(X) / 62) ** 2.6 * 1.6 - 0.5 * np.sin(X * 0.7); roof = (np.abs(X) < half - 3.5 * np.clip((33 - Y) / 6, 0, 1) ** 2) & (Y > low) & (Y < 90 - 0.0016 * X * X * 3)
    run = (Y - low); lay = run + 1.6 * np.sin(X * 0.21 + 1) + 1.8 * (field(X, Y, 11, 6) - 0.5); row = np.floor((lay - 7) / 10); v = (lay - 7) % 10; stalk = specks((xx + (Y * X * 0.0016)).astype(int) // 1, row.astype(int), 12); jag = v + 2.6 * (stalk - 0.5)
    t = 3.7 + 0.9 * np.clip(-X / 60, -1, 1) + 0.55 * (n - 0.3) - 1.5 * (jag > 8.6) - 0.7 * (jag > 7.4) + 0.55 * (jag < 2.6) + 1.3 * (stalk - 0.5) + 0.6 * (field(X * 1.2, Y * 0.4, 7, 9) - 0.5); cut = run < 7; t = np.where(cut, 2.5 - 1.2 * (run < 2) + 1.0 * (run > 5.2) + 1.3 * (specks(xx, yy // 2, 6) - 0.5) - 0.012 * X, t)
    side = roof & (np.abs(X) > half - 9) & ~cut; t = t - 1.0 * side * (X > 0) + 0.45 * side * (X < 0); edge = roof & ~(shifted(roof, 1, 0) & shifted(roof, -1, 0) & shifted(roof, 0, 1) & shifted(roof, 0, -1)); t[edge] = np.minimum(t[edge], 2.2 - 0.6 * (X[edge] > 0)); paint(roof, THATCH, np.clip(t, 0.6, 6))
    sh = (np.abs(X) < 60) & (Y <= low) & (Y > low - 6) & s.on & (Y > 6); s.rgb[sh] *= np.array([0.60, 0.52, 0.62]); glow &= ~sh
    moss = roof & ~cut & ~edge & (field(X, Y * 1.5, 11, 31) + 0.0035 * X + 0.10 * n > 0.72); s.rgb[moss] = T(MOSS, 0.55 + 0.62 * t)[moss]
    ridge = (np.abs(X) < 37) & (Y > 84 - 0.002 * X * X) & (Y < 96 - 0.004 * X * X); paint(ridge, THATCH, 4.2 + 1.2 * (Y > 91 - 0.004 * X * X) - 1.4 * (Y < 87 - 0.002 * X * X) + 0.7 * (specks(xx // 3, yy, 8) - 0.5) - 0.012 * X)
    for x in range(-30, 31, 12): b = (np.abs(X - x) < 2.4) & (Y > 83 - 0.002 * X * X) & (Y < 97 - 0.004 * X * X); paint(b, THATCH, 2.0 - 1.0 * (X > x + 0.6) + 1.2 * (Y > 93) - 0.7 * (Y < 85))
    fallen = roof & ~edge & (field(X, Y, 8, 44) + 0.10 * (run < 14) - 0.05 * n > 0.64) & (specks(xx // 2, yy, 7) > 0.62); s.rgb[fallen] = np.asarray(B.PINK, F)[4 + (specks(xx, yy, 5) > 0.5)][fallen]
    high = (roof | ridge) & (Y > low + 3); s.rgb[high] = (s.rgb * (1 - night + night * np.array([0.52, 0.46, 0.66])))[high]; return s, only(s, glow) if lit > 0.05 else None


def bucket(): return toned([".55555554.", "5ccCCCcc53", "4cCCCCCc43", ".44444433.", "3455444321", "2222222211", "3455444321", ".34444321.", "..222221.."], WOOD, dict(c="#7cc4c0", C="#b8e8dc"), 5, 9)
def towel(): return toned([".5555554.", "555555543", "444444432", "rrrrrrrrs", "555555543", ".3333332."], CREAM, dict(r=ROSY[2], s=ROSY[1]), 4, 6)


def spout(tip=0.0):
    """A pipe of bamboo that fills from a thinner one, tips, pours out, and knocks back on its stone: `tip` 0 at rest to 1 tipped. Where its mouth is, too."""
    s = Sheet(44, 40, 20, 33); yy, xx = np.mgrid[0:40, 0:44]; X, Y = xx - 20 + 0.5, 33 - yy - 0.5; cane = ramp("#5c3f2a", "#86602f", "#b08640", "#d2ac5a", "#ebd08a", "#fbecbc")
    def put(m, r, t): s.on[m] = True; s.rgb[m] = np.asarray(r, F)[np.clip(np.round(np.broadcast_to(t, m.shape)), 0, len(r) - 1).astype(int)][m]
    put(((X + 10) / 6.5) ** 2 + ((Y - 2.6) / 3.8) ** 2 < 1, STONE, 3.6 - 0.25 * (X + 10) + 0.5 * (Y - 2.6)); put((np.abs(X + 15.5) < 2.1) & (Y > 0) & (Y < 31), cane, 3.2 - 1.1 * (X + 15.5) - 0.9 * (np.round(Y) % 9 == 4)); put((np.abs(Y - 26 + 0.12 * (X + 15)) < 2.0) & (X > -17) & (X < 7), cane, 3.4 + 0.8 * (Y - 26 + 0.12 * (X + 15)) - 0.9 * (np.round(X) % 8 == 1))
    put((np.abs(X + 2.5) < 1.3) & (Y > 0) & (Y < 13), DARKWOOD, 3.6 - 0.8 * (X + 2.5)); a = np.deg2rad(24 - 50 * tip); u, v = (X - 1) * np.cos(a) + (Y - 11) * np.sin(a), -(X - 1) * np.sin(a) + (Y - 11) * np.cos(a); tube = (u > -13) & (u < 13 + 1.2 * v) & (np.abs(v) < 3.3); put(tube, cane, 2.9 + 0.60 * v - 1.2 * (np.abs((np.round(u) + 13) % 9 - 4) < 0.6)); put(tube & (u > 10.6 + 1.2 * v) & (np.abs(v) < 1.6), DARKWOOD, 1.0); put((np.abs(X - 4.5) < 1.3) & (Y > 0) & (Y < 13), DARKWOOD, 4.0 - 0.9 * (X - 4.5)); put((np.abs(Y - 11.3) < 1) & (np.abs(X - 1) < 5), DARKWOOD, 2.6)
    s.mouth = (1 + 13 * np.cos(a), 11 + 13 * np.sin(a)); return s


def swing(x=0.0):
    """A swing: a board on two ropes, seen from high up in front; `x` how far it has swung."""
    s = Sheet(34, 46, 17, 45); pal = STRAW
    for k in range(40):
        y = 2 + k; f = k / 40.0; dx = x * f * f
        for r in (-7, 6): a = int(round(17 + r + dx)); s.on[y, a] = s.on[y, a + 1] = True; s.rgb[y, a] = pal[5 if (k // 2) % 2 else 4]; s.rgb[y, a + 1] = pal[1]
    for j, row in enumerate(["45555555555555 43".replace(" ", ""), "34444444444444 32".replace(" ", ""), "44444444444444 32".replace(" ", ""), "1111111111111110"]):
        for i, c in enumerate(row): a, b = 40 + j, int(round(17 - 8 + i + x)); s.on[a, b] = True; s.rgb[a, b] = WOOD[int(c)]
    return s


def hammock(wide=70, x=0.0, on_=False):
    """A hammock between two trees, seen from high up: its cloth sags in the middle, striped, with a fringe down its near side and a pillow at one end; `x` how far it rocks."""
    s = Sheet(wide + 2, 34, wide // 2, 30); yy, xx = np.mgrid[0:34, 0:wide + 2]; u = (xx - wide / 2) / (wide / 2); sag = 11 * (1 - u * u) + x * (1 - u * u); body = np.clip((0.80 - np.abs(u)) / 0.30, 0, 1) ** 0.7; top = 5 + sag - 3.0 * body; low = 5 + sag + 7.5 * body
    cloth = (np.abs(u) < 0.78) & (yy >= top) & (yy < low); v = (yy - top) / np.maximum(1, low - top); st = np.floor((u + 1) * 11).astype(int) % 4; t = 4.0 - 1.6 * np.abs(v - 0.35) - 0.6 * (v > 0.8) - 0.9 * np.abs(u) * (u > 0); s.on |= cloth; s.rgb[cloth] = np.where((st == 0)[..., None], np.asarray(ROSY, F)[np.clip(np.round(t - 0.6), 0, 5).astype(int)], np.where((st == 2)[..., None], np.asarray(TEAL, F)[np.clip(np.round(t - 0.2), 0, 5).astype(int)], np.asarray(CREAM, F)[np.clip(np.round(t), 0, 5).astype(int)]))[cloth]
    hem = cloth & (yy >= low - 1.6); s.rgb[hem] = np.asarray(CREAM, F)[2]; fr = (np.abs(u) < 0.74) & (yy >= low) & (yy < low + 2.6) & (xx % 3 == 0); s.on |= fr; s.rgb[fr] = CREAM[3]
    for q in (-1, 1):
        for k in (-0.35, 0.15, 0.7):
            for i in np.linspace(0, 1, 40): a, b = int(round(wide / 2 + q * (wide / 2) * (0.76 + 0.24 * i))), 5 + 11 * (1 - 0.76 ** 2) * (1 - i) + k * 7 * (1 - i); s.on[int(round(b)), min(wide + 1, max(0, a))] = True; s.rgb[int(round(b)), min(wide + 1, max(0, a))] = STRAW[3 if k < 0.5 else 2]
    pl = toned([".45554.", "4555544", "4555543", ".34333."], CREAM); a, b = int(5 + 11 * 0.65 + x * 0.6) - 3, int(wide / 2 - wide * 0.30); s.rgb[a:a + 4, b:b + 7][pl.on] = pl.rgb[pl.on]; s.on[a:a + 4, b:b + 7] |= pl.on; return s


def sheet(path, times=6):
    from PIL import Image
    from wonderkit import LOOKS, REPO, figure
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(F)[100:440, 100:460].copy(); W = g.shape[1]
    def put(s, x, y, shade=True):
        if shade:
            ys, xs = np.nonzero(s.on); w = (xs.max() - xs.min() + 1) / 2; yy, xx = np.mgrid[0:g.shape[0], 0:W]; m = ((xx - x - 2) / (w + 1)) ** 2 + ((yy - y) / (w * 0.42 + 1)) ** 2 < 1; g[m] *= np.array([0.55, 0.68, 0.62])
        for a, b in np.argwhere(s.on):
            i, j = int(y) - s.oy + a, int(x) - s.ox + b
            if 0 <= i < g.shape[0] and 0 <= j < W: g[i, j] = s.rgb[a, b]
    put(old_cherry(), 118, 186); f = figure(LOOKS[1], "front", None, None); put(mat(), 272, 62, False); put(cushion(0), 238, 62, False); put(cat(), 238, 60, False); put(f, 272, 52, False); put(table(), 272, 76)
    x = 246
    put(tea_house()[0], 300, 330 - 14)
    for q in (stone_lantern(0)[0], stone_lantern(1, 0.0)[0], stone_lantern(2)[0]): put(q, x, 120); x += 22
    for k in range(3): put(paper_lantern(k)[0], x, 108, False); x += 12
    put(paper_lantern(1, 0.0)[0], x, 108, False); x += 14; put(swing(3), x + 6, 122, False)
    x = 246
    for q in (cat("sleep"), cat("sleep", 1), cat("sit"), cat("walk"), cat("walk", 1)): put(q, x, 142, False); x += 20
    y0 = 152; g[y0:y0 + 26, 236:340] = np.array([120, 196, 192]); put(capybara(), 252, y0 + 20, False); put(capybara(False), 278, y0 + 20, False); put(capybara(True, True), 300, y0 + 17, False); put(bucket(), 350, y0 + 18); put(towel(), 350, y0 + 32)
    g[184:216, 236:356] = np.array([34, 76, 98])
    for k, (n, a) in enumerate((("red", 0), ("white", 0.6), ("gold", 1.57), ("ink", 3.14), ("red", -0.7), ("white", 2.4))): put(koi(n, k * 1.3, a), 248 + 19 * k, 200, False)
    put(oranges(), 330, 34); put(teapot(), 346, 34); put(dango(), 330, 48); put(cup(), 346, 48); put(cushion(1), 330, 64); put(cushion(2), 346, 64)
    Image.fromarray(np.clip(g, 0, 255).astype(np.uint8)).resize((W * times, g.shape[0] * times), 0).save(path)


if __name__ == "__main__": sheet(sys.argv[1])
