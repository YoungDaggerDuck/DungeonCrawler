#!/usr/bin/env python3
"""
The drowned room (milestone 29, decisions 0228 and 0243; the owner, 30 December: "Drowned room better art and visuals"): the floor under its water, one picture over fourteen by nine tiles. A great kraken laid of small stones, its eight arms all turning as the water turns, its mouth the drain; the wall one sees
at the far side, down which the water falls; the stone in the drain and the chain that lifts it; the post; weed; and the chest.

    python3 -W ignore tools/mockups/drowned.py out.png [DrownedFloor.g.cs]
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402

import chests as C  # noqa: E402
import newplaces as N  # noqa: E402
from beds import Thing, pad, rod  # noqa: E402
from block import field, ramp  # noqa: E402
from kit import Sheet  # noqa: E402
from newplaces import BLACK_IRON, SLATE_, box  # noqa: E402
from smallplaces import MOSS_  # noqa: E402

W, H = 14 * 16, 9 * 16
# The wall at its far side is seen over the first row of tiles; under that is the floor.
FACE = 16
# What it is laid of: each stone's own tone; those beside it are a shade darker and a shade lighter.
STONES = dict(cream="#e2d8bc", sand="#cdbd97", dusk="#a8966e", pale="#a9cfc4", teal="#5fa09c", deep="#3c7480", navy="#2b5069", night="#243b52", red="#c2543f", orange="#df7f4c", peach="#f2b487", wine="#8c3b3e", dark="#5f2c3a", gold="#e2b95c", ochre="#b5863c", kerb="#aab1bd", lit="#d6dce4", face="#4f8794", tile="#3b6c7e",
              foot="#4c5162", hole="#141822", bar="#5c6472", tooth="#f2ead6")
LETTERS = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!$*<>[]"
NAMES = list(STONES)

WAVE = ("......####......", "....#######.....", "...###...###....", "..###..#..##....", "..##..##..##....", ".###..####......", ".####..........#", "######.......###", "################")
# Where each arm begins to turn in upon itself, from the middle of the drain, and how large that turn is; and how far they are swung round as they go out.
ENDS = ((83, -31, 10), (88, 18, 10), (46, 42, 9), (-14, 46, 9), (-80, 31, 10), (-88, -18, 10), (-46, -42, 9), (14, -46, 9))
SWUNG, FLAT = 0.62, 0.55


def arm(ex, ey, curl):
    """The middle line of an arm: from the mouth out, turning as the water does, and round and round at its end."""
    A = np.hypot(ex, ey / FLAT); f = np.arctan2(ey / FLAT, ex); u = np.linspace(0, 1, 110); f = f - SWUNG + SWUNG * u ** 1.15; P = np.stack([np.cos(f) * (13 + (A - 13) * u), np.sin(f) * (13 + (A * FLAT - 13) * u)], 1)
    d = P[-1] - P[-4]; d = d / np.hypot(*d); c = P[-1] + np.array([-d[1], d[0]]) * curl; a = np.arctan2(P[-1, 1] - c[1], P[-1, 0] - c[0]); v = np.linspace(0, 1, 120)[1:]; r = curl * (1 - 0.80 * v); a = a + 2 * np.pi * 1.30 * v
    return np.concatenate([P, np.stack([c[0] + r * np.cos(a), c[1] + r * np.sin(a)], 1)])


def kraken():
    """Which stone lies where, by name; and what is laid lighter or darker of it."""
    yy, xx = np.mgrid[0:H, 0:W].astype(float); x, y = xx + 0.5 - W / 2, yy + 0.5 - FACE - (H - FACE) / 2; fy = yy - FACE; name = np.full((H, W), "sand", dtype=object); tone = np.zeros((H, W)); ring = np.hypot(x / 1.62, y)
    name[ring < 56] = "cream"
    for r, w in ((56.5, 1.0), (36, 0.7)): name[np.abs(ring - r) < w] = "pale"
    # Laid of small stones, four pixels each: here a lighter one, there a darker, and a joint between them that is hardly seen.
    gx = np.floor(xx / 4); off = 2 * (gx % 2); own = np.random.default_rng(5).random((60, 80))[(np.floor((yy + off) / 4) % 60).astype(int), (gx % 80).astype(int)]; tone[(np.mod(xx, 4) == 3) | (np.mod(yy + off, 4) == 3)] = -0.28; tone += np.where(own > 0.94, 0.4, np.where(own < 0.06, -0.4, 0))
    # The border: waves that run round it, between two lines of gold.
    inset = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(fy, H - 1 - yy)); lo, hi = 4, 17; band = (inset >= lo) & (inset < hi); name[band] = "night"; tone[band] = 0; line = (inset == lo) | (inset == hi - 1); name[line] = "gold"; name[(inset < lo) & (fy >= 0)] = "deep"; tone[(inset < lo) & (fy >= 0)] = 0
    w = np.array([[c == "#" for c in r] for r in WAVE])
    for m, along in ((H - 1 - yy == inset, xx), (fy == inset, W - 1 - xx), (xx == inset, yy), (W - 1 - xx == inset, H - 1 - yy)):
        high = inset - lo - 1.0; ok = band & m & (high >= 0) & (high < 9); on = ok & w[(8 - np.clip(high, 0, 8)).astype(int), np.mod(along, 16).astype(int)]; name[on] = "pale"; tone[on & (high == 0)] = -1
    co = (np.minimum(xx, W - 1 - xx) < hi) & (np.minimum(fy, H - 1 - yy) < hi) & band & ~line; u, v = np.minimum(xx, W - 1 - xx) - 10, np.minimum(fy, H - 1 - yy) - 10; name[co] = "night"; tone[co] = 0; name[co & (np.abs(u) + np.abs(v) < 5.2)] = "gold"; name[co & (np.abs(u) + np.abs(v) < 2.6)] = "red"
    # The arms: broad at the mouth, slim at their ends; lit from the upper left; suckers along the side they turn to.
    best = np.full((H, W), 1e9)
    for ex, ey, curl in ENDS:
        P = arm(ex, ey, curl); seg = np.concatenate([[0], np.cumsum(np.hypot(*np.diff(P, axis=0).T))]); L = seg[-1]; s = np.linspace(0, L, int(L * 2)); Q = np.stack([np.interp(s, seg, P[:, 0]), np.interp(s, seg, P[:, 1])], 1); T = np.gradient(Q, axis=0); T /= np.hypot(T[:, 0], T[:, 1])[:, None]; d = np.full((H, W), 1e9); at = np.zeros((H, W), int)
        for i in range(len(Q)): q = np.hypot(x - Q[i, 0], y - Q[i, 1]); m = q < d; d[m] = q[m]; at[m] = i
        half = 6.4 * (1 - s[at] / L) ** 0.85 + 1.5; aside = (y - Q[at, 1]) * T[at, 0] - (x - Q[at, 0]) * T[at, 1]; m = (d < half) & (d / half < best); best[m] = (d / half)[m]; n = np.sign(aside); lit = (0.6 * T[at, 1] - 0.8 * T[at, 0]) * n * (d / half); rim = d > half - 1.15; name[m] = "red"; tone[m] = 0
        name[m & (lit > 0.30)] = "orange"; name[m & (lit < -0.52)] = "wine"; name[m & rim & (lit < 0)] = "dark"; tone[m & (np.mod(s[at], 5) < 1.0) & ~rim] = -0.6
        inner = aside / half; near = np.hypot(np.mod(s[at], 6.2) - 3.1, (inner - 0.44) * half); on = m & (inner > 0.12) & (inner < 0.80) & (half > 2.4); hit = on & (near < np.minimum(0.40 * half, 2.1)); name[hit] = "peach"; tone[hit] = 0; name[on & (near < 0.8) & (half > 4.2)] = "wine"
    # Its mouth is the drain: the skin the arms begin from, a ring of stone, a beak of eight teeth, and a grate.
    r = np.hypot(x, y); a = np.arctan2(y, x) * 4 / np.pi + 8; m = (r < 18) & (best > 1); name[m] = "wine"; tone[m] = 0; m = r < 13.4; name[m] = "dark"; tone[m] = 0; name[r < 12.4] = "kerb"; name[(r < 12.4) & (r > 11.0) & (x + y < 0)] = "lit"; tone[(r < 12.4) & (r > 11.0) & (x + y > 3)] = -1.4; tone[(r < 12.4) & (np.abs(np.mod(a, 1.0) - 0.5) > 0.465)] = -1.6
    name[r < 9.0] = "foot"; tone[r < 9.0] = 0; name[r < 8.2] = "hole"; bars = (r < 8.2) & ((np.mod(xx, 4) == 3) | (np.mod(yy, 4) == 3)); name[bars] = "bar"; tone[bars & (np.mod(xx, 4) == 3) & (np.mod(yy, 4) == 3)] = 1; m = (r < 9.2) & (r > 5.0 + 9 * np.abs(np.mod(a + 0.5, 1.0) - 0.5)); name[m] = "tooth"; tone[m] = 0; tone[m & (x + y > 0)] = -1
    # A few stones are out, and what is under them is dusk.
    n = field(xx + 7, yy + 40, 7.0, 21); lost = (n[(np.floor((yy + off) / 4) * 4).clip(0, H - 1).astype(int), (gx * 4).clip(0, W - 1).astype(int)] > 0.90) & (r > 20) & (inset > hi) & (best > 1); name[lost] = "dusk"; tone[lost] = -0.6
    # The wall at its far side, of glazed tiles, under the kerb; two heads of bronze in it that water runs from; and its foot, that keeps the light off the floor.
    top = yy < FACE; name[top] = "face"; tone[top] = 0; tile = top & (yy >= 5); row = np.floor((yy - 5) / 5.5); joint = (np.mod(yy - 5, 5.5) < 1) | (np.mod(xx + 5 * (row % 2), 10) < 1); name[tile & (np.random.default_rng(9).random((4, 40))[row.clip(0, 3).astype(int), np.floor((xx + 5 * (row % 2)) / 10).astype(int)] > 0.62)] = "tile"; tone[tile & joint] = -1.4
    name[yy < 4] = "kerb"; name[yy < 1] = "lit"; tone[(yy < 4) & (yy >= 1)] = 0; tone[(yy == 3)] = -1; tone[(yy < 4) & (np.mod(xx, 16) == 7)] = -1.6; name[yy == 4] = "navy"; tone[yy == 4] = -1; name[(yy >= 14) & top] = "navy"; tone[(yy >= 14) & top] = 0; tone[(fy >= 0) & (fy < 3)] -= 1
    for cx in (56, 168):
        for j, q in enumerate(("..ooo..", ".oyYyo.", "oyYYyoo", "oykykyo", "ooyyyoo", ".okkko.", "..kkk..", "...k...")):
            for i, c in enumerate(q):
                if c != ".": name[5 + j, cx - 3 + i] = dict(o="ochre", y="gold", Y="gold", k="hole")[c]; tone[5 + j, cx - 3 + i] = dict(o=0, y=0, Y=1, k=0)[c]
    # Its kerb at the other three sides: light along the top of it.
    for m, e in ((xx < 3, xx), (xx >= W - 3, W - 1 - xx), (yy >= H - 4, H - 1 - yy)): name[m] = "kerb"; tone[m] = 0; along = np.where(yy >= H - 4, xx, yy); tone[m & (np.mod(along, 16) == 7)] = -1.6
    name[(xx == 0) | (yy == H - 4) & (xx > 1) & (xx < W - 2)] = "lit"; tone[(xx == 2) & (yy > 4) & (yy < H - 4) | (xx == W - 3) & (yy > 4) & (yy < H - 4)] = -1.4; tone[(xx == 0) | (yy == H - 4)] = 0
    return name, tone


def coloured():
    """Each pixel by the number of its colour, and what the colours are: a stone's own tone, in steps of a third of a shade."""
    name, tone = kraken(); t = np.clip(np.round(tone * 3), -5, 4).astype(int); rgb = np.zeros((H, W, 3))
    for k, c in STONES.items():
        for q in range(-5, 5): m = (name == k) & (t == q); rgb[m] = np.clip(np.round(np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)]) * (1 + 0.13 * q / 3)), 0, 255)
    flat = (rgb[..., 0] * 65536 + rgb[..., 1] * 256 + rgb[..., 2]).astype(int); used, index = np.unique(flat, return_inverse=True); return index.reshape(H, W), np.stack([used >> 16, used >> 8 & 255, used & 255], 1).astype(float)


def written():
    index, tones = coloured(); used = sorted(set(index.reshape(-1))); at = {u: LETTERS[k] for k, u in enumerate(used)}
    out = ["// Written by tools/mockups/drowned.py: the floor under the water of the drowned room (decision 0228), one picture over fourteen by nine tiles. Do not edit by hand.", "", "using Engine.Graphics;", "", "namespace Game.Art.Terrain;", "", "static class DrownedFloor", "{",
           f"    public const int Across = {W // 16}, Down = {H // 16};", "", f'    public const string Letters = "{"".join(at[u] for u in used)}";', "", "    /// <summary>The colour of each letter.</summary>", "    public static readonly Rgba[] Tones =", "    ["]
    out += ["        " + ", ".join('Rgba.Hex("#%02x%02x%02x")' % tuple(int(round(c)) for c in tones[u]) for u in used[k:k + 8]) + "," for k in range(0, len(used), 8)] + ["    ];", "", "    public static readonly string[] Rows =", "    ["]
    return "\n".join(out + ['        "' + "".join(at[i] for i in row) + '",' for row in index] + ["    ];", "}", ""])


def one(q): return q[0] if isinstance(q, tuple) else q


def told(s, lit=None):
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = np.asarray(s.rgb, float); o.lit = np.zeros(s.on.shape, bool) if lit is None else lit(o); return o


def post(pulled):
    """The post on the ledge: a drum of iron between two stones, the chain over it, and a handle that comes down as it is pulled."""
    v = Thing(); STONE_ = ramp("#23232f", "#3a3b4a", "#565868", "#767a8a", "#9a9fab", "#c0c5c8", "#ebebe0")
    for e in (-1, 1): v.add(lambda x, y, z, e=e: box(x - e * 6.0, y, z, -1.9, 1.9, -10.6, -2.6, 0, 12.0 - 0.02 * (y + 6) ** 2, 0.7), STONE_, lambda x, y, z, n: np.where(np.abs(z - 4.6) < 0.45, -1.0, 0.1))
    v.add(lambda x, y, z: box(x, y, z, -8.6, 8.6, -11.6, -1.6, 0, 2.2, 0.6), STONE_, lambda x, y, z, n: 0.3); v.add(lambda x, y, z: np.maximum(np.hypot(y + 6.6, z - 8.6) - 2.6, np.abs(x) - 4.4), BLACK_IRON, lambda x, y, z, n: np.where(np.mod(x + 40 + 1.6 * (np.arctan2(z - 8.6, y + 6.6)), 2.4) < 1.0, 1.6, -0.2))
    a = -0.7 + 2.0 * pulled; hx, hy, hz = 9.4, -6.6 + 5.4 * np.sin(a), 8.6 + 5.4 * np.cos(a); v.add(lambda x, y, z: rod(x, y, z, (9.0, -6.6, 8.6), (hx, hy, hz), 0.95), BLACK_IRON, lambda x, y, z, n: 0.9); v.add(lambda x, y, z: pad(x, y, z, (hx + 1.0, hy, hz), (1.7, 1.5, 1.5), 2.0), ramp("#5a1f22", "#8a2f2c", "#b8483a", "#dc6c4c", "#f29a6e", "#ffc8a0", "#ffe8d0"), lambda x, y, z, n: 0.6)
    return told(one(v.picture(w=28, back=16, front=3, high=20)))


def stopper():
    """The stone out of the drain, with its ring."""
    v = Thing(); v.add(lambda x, y, z: np.maximum(np.hypot(x, (y + 7) * 1.1) - 7.6 + 0.10 * z, np.abs(z - 1.8) - 1.8), SLATE_, lambda x, y, z, n: np.where(np.abs(np.hypot(x, (y + 7) * 1.1) - 5.4) < 0.6, -1.1, 0.5)); v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, z - 6.6) - 2.8) - 0.8, np.abs(y + 6.8) - 0.8), BLACK_IRON, lambda x, y, z, n: 1.0)
    return told(one(v.picture(w=22, back=16, front=3, high=12)))


def stamp(s, x0, y0, rows, tones):
    """Small things that have settled on something, put down pixel by pixel."""
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c != "." and 0 <= y0 + j < s.on.shape[0] and 0 <= x0 + i < s.on.shape[1]: s.on[y0 + j, x0 + i] = True; s.rgb[y0 + j, x0 + i] = [int(tones[c][q:q + 2], 16) for q in (1, 3, 5)]


KELP = ("#1f4f45", "#2f7352", "#4f9a55", "#86c866", "#c6ea94")


def weed(k):
    """Kelp that lies where the water was: a few long broad leaves from one foot, each lit along one edge."""
    s = Sheet(34, 20, 4, 11); s.rgb = np.zeros((20, 34, 3)); yy, xx = np.mgrid[0:20, 0:34].astype(float); rng = np.random.default_rng(40 + k); c = np.array([[int(q[i:i + 2], 16) for i in (1, 3, 5)] for q in KELP], float)
    leaves = (((-0.42, 24, 5.0), (0.36, 21, -4.0), (-0.06, 29, -3.6)), ((-0.30, 28, -4.6), (0.44, 24, 3.8), (0.08, 19, 3.0)), ((0.30, 28, 4.4), (-0.46, 20, 4.2), (-0.12, 26, -4.4)))[k % 3]
    for turn, long, sway in leaves:
        t = np.linspace(0, 1, 90); px = 3.5 + long * t * np.cos(turn); py = 10.5 + long * t * np.sin(turn) + sway * np.sin(t * 5.2 + turn * 4) * t; dx, dy = np.gradient(px), np.gradient(py); d = np.full(xx.shape, 1e9); at = np.zeros(xx.shape, int)
        for i in range(90): q = np.hypot(xx + 0.5 - px[i], yy + 0.5 - py[i]); m = q < d; d[m] = q[m]; at[m] = i
        half = (2.05 * np.sin(np.pi * np.clip(t * 0.93 + 0.07, 0, 1)) ** 0.7 + 0.3)[at]; side = (xx + 0.5 - px[at]) * dy[at] - (yy + 0.5 - py[at]) * dx[at]; side /= np.hypot(dx, dy)[at]; m = d < half; tone = np.where(side > 0.42 * half, 3, np.where(side < -0.35 * half, 1, 2)); tone = np.where((np.abs(side) < 0.55) & (half > 1.6), 1, tone); tone = np.where((side > 0.75 * half) & (np.mod(at, 17) < 6), 4, tone)
        s.on |= m; s.rgb[m] = c[tone][m]
    return told(s)


SODDEN = ramp("#161722", "#2c2a35", "#484047", "#685a53", "#8d7762", "#b49b7b", "#e2d0a8")
STARFISH = ("...S...", "..SsS..", "SSsOsSS", ".SOOOS.", "..OoO..", ".OO.OO.", ".o...o."), dict(S="#ffd699", s="#ffb869", O="#ef8a4a", o="#b8563c")
BARNACLES = (".WW..", "WkwWW", "WwwkW", ".WwWw", "..ww."), dict(W="#f6f3e6", w="#bcc4c0", k="#586670")
CORAL = ("..P....P.", ".Pp..P.Pp", "..Pp.PpPp", "P.Pp.PpP.", "Pp.PpPpp.", ".PpPpPp..", "..PpPpp..", "...Pppr..", "...Ppr...", "...Ppr...", "..Pppr...", "..pprr..."), dict(P="#ffb0bc", p="#e4657f", r="#9c3c5e")


def chest(turn):
    """A chest that has lain under water a long time: sodden boards, green bronze, a lock that is bright yet; a branch of coral has grown beside it, and there are barnacles and a starfish on it. (Its foot is in the western of its two tiles.)"""
    q = told(C.chest(tones=SODDEN, bands=C.VERDIGRIS, lock=C.BRASS, turn=turn)); h, w = q.on.shape; s = Sheet(w + 12, h + 4, q.ox + 4, q.oy); s.rgb = np.zeros((h + 4, w + 12, 3)); s.on[:h, 4:4 + w] = q.on; s.rgb[:h, 4:4 + w] = q.rgb; ys, xs = np.nonzero(s.on & (np.mgrid[0:h + 4, 0:w + 12][0] > s.oy - 10)); left, right, foot = xs.min(), xs.max(), ys.max()
    stamp(s, left - 1, foot - 5, *BARNACLES); stamp(s, left + 5, foot - 8, *STARFISH); stamp(s, right - 5, foot - 11, *CORAL); s.ox -= 8; return told(s)


WRITTEN = [("DrownedPosts", lambda: [post(k / 3) for k in range(4)], "The post the chain hangs on: at rest, and as it is pulled."), ("DrownedStoppers", lambda: [stopper()], "The stone out of the drain."), ("DrownedWeeds", lambda: [weed(k) for k in range(3)], "Weed that lies where the water was."),
           ("DrownedChests", lambda: [chest(t) for t in (0.0, 0.14, 0.30, 1.0)], "The chest that has lain down there: shut, its lid loosened once and twice, and open.")]

if __name__ == "__main__":
    from PIL import Image
    if len(sys.argv) > 2: open(sys.argv[2], "w").write(written())
    K = 4; index, tones = coloured(); o = np.zeros((H + 74, W + 100, 3)); o[:] = (92, 90, 108); o[66:66 + H, 12:12 + W] = tones[index]; x = 6
    for _, f, _ in WRITTEN:
        for s in f():
            ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
            if x + d - c > W + 98: continue
            q = o[60 - (b - a):60, x:x + d - c]; m = s.on[a:b, c:d]; q[m] = s.rgb[a:b, c:d][m]; x += d - c + 4
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((o.shape[1] * K, o.shape[0] * K), 0).save(sys.argv[1])
