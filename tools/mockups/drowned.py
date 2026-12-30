#!/usr/bin/env python3
"""
The drowned room (milestone 29, decision 0228; the owner chose it of picture 115: "Pull the plug. The water sinks, ring by ring, and what lay under it is dry"): the floor under its water, a mosaic of two fish that swim round the drain, one picture over fourteen by nine tiles; the stone in the drain and the chain that lifts it; the post the chain hangs on; weed that lies where the water was; and the chest that has lain down there.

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
# What it is laid of: each stone's own tone, the one beside it a shade darker and one a shade lighter.
STONES = dict(cream="#ddd2b4", sand="#c2b08a", dusk="#a8966e", pale="#a3c8ba", teal="#6aa59c", deep="#437b7e", navy="#2f5068", night="#26394f", red="#bf5640", orange="#d9834a", gold="#dcb258", wine="#83393a", kerb="#a6adb8", face="#6f7687", foot="#4c5162", hole="#171a24", bar="#5a6070")
LETTERS = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
NAMES = list(STONES)

WAVE = ("................", ".....####.......", "...##....##.....", "..#..###...#....", ".#..#...#..#....", ".#..#..##..#....", ".#...##...#.....", "..#......#....##", "###....##...##..", "################")


def two_fish():
    """Which stone lies where, by name; and what is laid lighter or darker of it."""
    yy, xx = np.mgrid[0:H, 0:W].astype(float); x, y = xx + 0.5 - W / 2, yy + 0.5 - H / 2; name = np.full((H, W), "sand", dtype=object); tone = np.zeros((H, W))
    # Rings on the water, round the drain.
    ring = np.hypot(x / 1.5, y)
    for r, w in ((17, 1.3), (23.5, 1.1), (55, 1.2), (62, 1.0)): name[np.abs(ring - r) < w] = "pale"
    name[(ring > 24.6) & (ring < 53.8)] = "cream"; name[(np.abs(ring - 37.5) < 0.8)] = "pale"
    # Two fish, each half way round, on an ellipse.
    A, B = 60.0, 36.5; t = np.linspace(0, 2 * np.pi, 720, endpoint=False); cx, cy = A * np.cos(t), B * np.sin(t); seg = np.hypot(np.diff(np.append(cx, cx[0])), np.diff(np.append(cy, cy[0]))); run = np.concatenate([[0], np.cumsum(seg)[:-1]]); whole = seg.sum()
    fish = np.zeros((H, W), bool)
    for k, (back, side, belly, fin) in enumerate((("red", "orange", "cream", "wine"), ("navy", "deep", "pale", "night"))):
        d = np.full((H, W), 1e9); s = np.zeros((H, W)); across = np.zeros((H, W)); start = whole * (0.02 + 0.5 * k)
        for i in range(720):
            dist = np.hypot(x - cx[i], y - cy[i]); m = dist < d; d[m] = dist[m]; s[m] = np.mod(run[i] - start, whole); nx, ny = cx[i] / A ** 2, cy[i] / B ** 2; n = np.hypot(nx, ny); across[m] = ((x - cx[i]) * nx / n + (y - cy[i]) * ny / n)[m]
        long = whole * 0.40; u = s / long; uu = np.clip(u, 0, 1); swell = np.clip((uu - 0.10) / 0.48, 0, 1); body = np.where((u > 0.0) & (u < 1.0), np.where(uu < 0.80, 2.2 + 8.6 * swell * swell * (3 - 2 * swell), 10.8 * np.sqrt(np.clip(1 - ((uu - 0.80) / 0.20) ** 2, 0, 1))), 0); sway = 2.2 * np.sin(u * 7.0); v = across - sway
        tail = (u > -0.0) & (u < 0.17); wide = 3.0 + 12.0 * np.clip((0.15 - u) / 0.15, 0, 1) ** 0.8; notch = np.abs(v) > 7.5 * np.clip((0.05 - u) / 0.05, 0, 1); m = tail & (np.abs(v) < wide) & notch; fish |= m
        name[m] = fin; tone[m & (np.mod(np.floor(v * 0.5 + 40), 2) < 1)] = 1; edge = m & (np.abs(v) > wide - 2.0); name[edge] = side
        for uf, ln, sgn in ((0.66, 9.5, 1), (0.66, 9.5, -1), (0.40, 6.0, 1), (0.40, 6.0, -1)):                         # its fins, swept back
            q = (u - uf) * long + 0.55 * (np.abs(v) - 9); f = (np.sign(v) == sgn) & (np.abs(v) > 6) & (np.abs(v) < 9 + ln * np.clip(1 - np.abs(q) / 6.5, 0, 1)) & (np.abs(q) < 6.5); fish |= f; name[f] = fin; tone[f & (np.mod(np.floor(q + 60), 3) < 1)] = 1
        m = np.abs(v) < body; fish |= m; name[m] = side; name[m & (v > 0.36 * body)] = belly; name[m & (v < -0.30 * body)] = back
        sc = m & (u > 0.14) & (u < 0.76) & (np.hypot(np.mod(s + 3.5 * (np.floor(v / 4) % 2), 7) - 3.5, np.mod(v + 80, 4) - 2.2) > 3.0); tone[sc] = -1                                          # scales
        head = m & (u > 0.80); name[head] = back; name[head & (v > 0.2 * body)] = side; gill = m & (np.abs(u - 0.795 + 0.0009 * v ** 2) < 0.012); name[gill] = "cream"; name[(np.abs((u - 0.90) * long) < 1.6) & (np.abs(v - 1.2) < 1.6)] = "cream"; name[(np.abs((u - 0.902) * long) < 0.9) & (np.abs(v - 1.2) < 0.9)] = "hole"
    P = np.pad(fish, 1); rimmed = ~fish & (P[:-2, 1:-1] | P[2:, 1:-1] | P[1:-1, :-2] | P[1:-1, 2:]); tone[rimmed] = -2                    # a joint round each of them
    # A shell to either side.
    for e in (-1, 1):
        px, py = x - e * 80.5, y + 0; r = np.hypot(px, py); a = np.arctan2(py, px * e); turn = np.mod(r / 3.6 - a / (2 * np.pi), 1.0); m = r < 8.4; name[m] = "teal"; name[m & (turn < 0.32)] = "cream"; name[m & (r > 7.2)] = "deep"; name[m & (r < 1.6)] = "gold"
        for j in (-1, 1): m = np.hypot(px * 1.1, py - j * 26) < 4.6; name[m] = "gold"; name[m & (np.hypot(px * 1.1, py - j * 26) < 2.6)] = "red"
    # The border: waves that run round it, between two lines of gold.
    inset = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy)); lo, hi = 7, 22
    band = (inset >= lo) & (inset < hi); name[band] = "night"; name[(inset == lo) | (inset == hi - 1) | (inset == lo + 1)] = "gold"; tone[inset == lo + 1] = -1
    top, bottom, left, right = (yy == inset), (H - 1 - yy == inset), (xx == inset), (W - 1 - xx == inset); w = np.array([[c == "#" for c in r] for r in WAVE])
    for m, along, high in ((bottom, xx, inset - lo - 2.0), (top, W - 1 - xx, inset - lo - 2.0), (left, yy, inset - lo - 2.0), (right, H - 1 - yy, inset - lo - 2.0)):
        ok = band & m & (high >= 0) & (high < 10); r = (9 - np.clip(high, 0, 9)).astype(int); c = np.mod(along, 16).astype(int); on = ok & w[r, c]; name[on] = "pale"
    corner = (np.minimum(xx, W - 1 - xx) < hi) & (np.minimum(yy, H - 1 - yy) < hi) & band; cx_, cy_ = np.minimum(xx, W - 1 - xx) - 14.5, np.minimum(yy, H - 1 - yy) - 14.5; name[corner & (inset > lo + 1) & (inset < hi - 1)] = "night"; name[corner & (np.abs(cx_) + np.abs(cy_) < 5.5)] = "gold"; name[corner & (np.abs(cx_) + np.abs(cy_) < 3.2)] = "red"
    # The stones it is laid of, four pixels each: here a lighter one, there a darker, and a joint between them that is hardly seen.
    gx = np.floor(xx / 4); gy = np.floor((yy + 2 * (gx % 2)) / 4); rng = np.random.default_rng(4); own = rng.random((60, 80))[(gy % 60).astype(int), (gx % 80).astype(int)]; plain = np.isin(name, ["sand", "cream", "night", "navy", "deep", "orange", "red"])
    tone += np.where(plain & (own > 0.90), 1, np.where(plain & (own < 0.10), -1, 0)); joint = ((np.mod(xx, 4) == 3) | (np.mod(yy + 2 * (gx % 2), 4) == 3)) & np.isin(name, ["sand", "cream"]); tone[joint] -= 0.5
    # The drain: a ring of stone, and a grate in it.
    r = np.hypot(x, y * 1.04); name[r < 12.4] = "kerb"; tone[r < 12.4] = 0; tone[(r < 12.4) & (r > 11.2)] = -1; tone[(r < 12.4) & (np.abs(np.mod(np.arctan2(y, x) * 4 / np.pi + 8, 1.0) - 0.5) > 0.46)] = -2; name[r < 8.4] = "foot"; name[r < 7.6] = "hole"; tone[r < 8.4] = 0; name[(r < 7.6) & (np.mod(xx, 4) == 1)] = "bar"; name[(r < 7.6) & (np.mod(yy, 6) == 2)] = "bar"
    # A few stones are out, and what is under them is dusk.
    n = field(xx + 7, yy + 40, 7.0, 21); lost = (n[(gy * 4).clip(0, H - 1).astype(int), (gx * 4).clip(0, W - 1).astype(int)] > 0.885) & (r > 16) & (inset > 6); name[lost] = "dusk"; tone[lost] = -1.5
    # Its edge: the kerb it is set in, whose wall is seen at the far side.
    name[inset < 3] = "kerb"; tone[inset < 3] = 0; tone[inset == 0] = 1; tone[(inset < 3) & (np.mod(np.where(top | bottom, xx, yy), 16) == 7)] = -1; name[(yy >= 3) & (yy < 7) & (xx >= 3) & (xx < W - 3)] = "face"; tone[(yy >= 3) & (yy < 7)] = np.where(np.mod(xx + 4, 12) < 1, -2, 0)[(yy >= 3) & (yy < 7)]; name[(yy == 7) & (xx >= 3) & (xx < W - 3)] = "foot"; tone[yy == 7] = 0
    for m in ((xx >= 3) & (xx < 5), (xx >= W - 5) & (xx < W - 3)): name[m & (yy > 6) & (yy < H - 3)] = "face"; tone[m & (yy > 6) & (yy < H - 3)] = -1
    name[(yy >= H - 5) & (yy < H - 3) & (xx >= 3) & (xx < W - 3)] = "foot"; tone[(yy >= H - 5) & (yy < H - 3)] = 0
    return name, tone


def coloured():
    name, tone = two_fish(); t = np.clip(np.round(tone), -2, 1).astype(int) + 2; n = np.vectorize(NAMES.index)(name)
    tones = [[np.clip(np.array([int(STONES[k][i:i + 2], 16) for i in (1, 3, 5)]) * by, 0, 255) for by in (0.74, 0.87, 1.0, 1.10)] for k in NAMES]; return n * 4 + t, np.array(tones).reshape(-1, 3)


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


def weed(k): return told(one(N.weed(k)))


def chest(turn):
    """A chest that has lain under water: grey wood, green bronze, weed over its lid. (Its foot is in the western of its two tiles.)"""
    def moss(what, x, a, b): return None
    s = told(C.chest(tones=C.DRIFT, bands=C.VERDIGRIS, lock=C.VERDIGRIS, turn=turn)); T = np.asarray(MOSS_, float); yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]].astype(float); n = field(xx + 12, yy + 31, 4.6, 8); top = s.on & (yy < s.oy - 12); lum = s.rgb @ np.array([0.3, 0.55, 0.15])
    m = s.on & (n > np.where(top, 0.60, 0.72)); s.rgb[m] = T[np.clip(np.round(lum / 46), 1, 5).astype(int)][m] * 0.92
    if turn > 0.9: ys, xs = np.nonzero(s.on & (s.rgb.sum(-1) < 150)); inner = (ys > ys.min() + 12) & (np.abs(xs - s.ox) < 11); s.rgb[ys[inner], xs[inner]] = s.rgb[ys[inner], xs[inner]] * 0.4 + np.array([120, 190, 170]) * 0.6
    s.ox -= 8; return s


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
