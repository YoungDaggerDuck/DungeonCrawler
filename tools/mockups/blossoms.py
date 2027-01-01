# Blossom trees to choose from (the owner, 23 December 2026: "help me create some amazing blossom trees - create like 5-10 for me to choose from! Rely heavily on core keeper and our existing game art").
#
# How ours that are liked are built (the owner's own tree and birch, docs/art/licensed), and what the reference game's forest shows (docs/art/references/cohesive/02, for study: nothing is copied from it):
#   1. a crown is a few clumps, back to front, each of small leaves that run out from its lit middle like shingles, dark where it goes under the next;
#   2. the whole crown has a lighter cap and a deep underside; its edge is the tips of leaves;
#   3. a dark crooked trunk that forks low, boughs seen in the gaps under the crown, roots that splay;
#   4. a flat leafy shade on the ground.
# Blossom adds: single flowers with a heart on the lit clumps, petals on the ground under it.
#
#   python3 -W ignore tools/mockups/blossoms.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, ramp  # noqa: E402

# rim, gap, shade, body, light, bright, glint
PINK = ramp("#74284d", "#9c3b66", "#c65a85", "#e282a4", "#f4a9c0", "#fccfda", "#fff2f3")
PALE = ramp("#80507a", "#a86f95", "#cc95b2", "#e6b8cb", "#f6d5df", "#fdecf0", "#ffffff")
ROSE = ramp("#561539", "#82204c", "#b02f62", "#d64a7b", "#ee7699", "#f9a7bb", "#ffdbe1")
SNOW = ramp("#66708f", "#8d99b5", "#b4bfd2", "#d3dbe6", "#eaeff3", "#fbfcfb", "#ffffff")
LILAC = ramp("#43307a", "#5e47a2", "#7f66c4", "#a288dc", "#c3aeee", "#e0d2f8", "#f8f2ff")
PEACH = ramp("#8c4038", "#b85f49", "#dd8763", "#f3ad83", "#fbcda6", "#ffe5c8", "#fff8ec")
GLOW = ramp("#4a2470", "#7a3796", "#b04fb4", "#dc74c8", "#f6a2da", "#ffd0ec", "#fff4fc")
LEAF = ramp("#244634", "#316343", "#3b7449", "#4c8849", "#5c9e50", "#86bf5c", "#bfe07c")
BARK = ramp("#2e1721", "#472631", "#623641", "#834d47", "#a86e55", "#cb9670", "#e8bf96")
BIRCH = ramp("#3a3c48", "#6a6c78", "#9a9ca4", "#c4c6c4", "#dfe1cd", "#f2f3e6", "#ffffff")
HEART = ramp("#9c2a50", "#b83a5c", "#d85a5c", "#f09a48", "#fbc84e", "#ffe486", "#fff6c0")


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


class Tree:
    """A tree put together from the back to the front. Places are pixels from the middle of its foot, across and up; `pal`: 0 the crown, 1 the bark, 2 leaves, 3 hearts, 4 a second blossom."""
    def __init__(self, seed, wide=96, high=100, foot=14):
        self.W, self.H, self.ox, self.oy, self.seed, self.n = wide, high, wide // 2, high - foot, seed, 0; self.on = np.zeros((high, wide), bool); self.t = np.zeros((high, wide), np.float32); self.pal = np.zeros((high, wide), int); self.leafy = np.zeros((high, wide), bool)
        self.yy, self.xx = np.mgrid[0:high, 0:wide]; self.X, self.Y = self.xx - self.ox + 0.5, self.oy - self.yy - 0.5

    def r(self): self.n += 1; return h(self.n, self.seed * 7 + 3, 911)

    def dot(self, x, y, t, pal, leafy=True):
        a, b = int(np.floor(self.oy - y)), int(np.floor(self.ox + x))
        if 0 <= a < self.H and 0 <= b < self.W: self.on[a, b] = True; self.t[a, b] = t; self.pal[a, b] = pal; self.leafy[a, b] = leafy

    def leaf(self, x, y, a, long, t, pal, fat=True):
        """A leaf or a petal: a few pixels along its way, two broad but for its tip, all of one tone."""
        dx, dy = np.cos(a), np.sin(a); side = (0, 1) if abs(dx) > abs(dy) else (1, 0)
        for k in range(int(round(long))):
            px, py = x + dx * k, y + dy * k; self.dot(px, py, t, pal)
            if fat and k < long - 1.2: self.dot(px + side[0], py + side[1], t, pal)

    def clump(self, x, y, rx, ry, light=0.0, pal=0, long=3.6, hang=0.30, fine=3.1, rough=0.66, seam=1.0, heart=2.2):
        """
        A clump, as the owner's tree has them: a bright heart, up and to the left of its middle, that fades to one calm tone, its leaves flecks that run out from there; its edge is leaf tips. What lies behind it darkens a little beside it (`seam`).
        """
        d = np.hypot((self.X - x) / (rx + 2.2), (self.Y - y + 0.8) / (ry + 2.2)); m = (d < 1) & self.leafy; self.t[m] = np.maximum(self.t[m] - seam, 0.6)
        hx, hy = x - 0.16 * rx, y + 0.24 * ry; steps = max(2, int(round(max(rx, ry) / 2.4)))
        tone = lambda px, py: 2.45 + heart * np.exp(-(((px - hx) / (0.52 * rx)) ** 2 + ((py - hy) / (0.50 * ry)) ** 2)) - 0.75 * np.clip((px - x) / rx * 0.55 - (py - y) / ry * 0.75, -0.25, 1) + light
        q = np.hypot((self.X - x) / (rx * 0.94), (self.Y - y) / (ry * 0.94)) < 1; self.on |= q; self.t[q] = tone(self.X, self.Y)[q] - 0.25; self.pal[q] = pal; self.leafy |= q
        for s in range(steps, -1, -1):
            f = s / steps; cx, cy = hx * (1 - f) + x * f, hy * (1 - f) + y * f; n = max(1, int(round(2 * np.pi * (rx + ry) / 2 * f / fine)))
            for k in range(n):
                a = 2 * np.pi * (k + 0.5 * (self.r() - 0.5) + 0.5 * (s % 2)) / n; px, py = cx + np.cos(a) * rx * f * 0.93, cy + np.sin(a) * ry * f * 0.93; way = np.arctan2(np.sin(a) - hang, np.cos(a) * 1.0); u = self.r()
                if s < steps and u < 0.24: continue                                                    # some left out: calm places between the flecks
                self.leaf(px, py, way, long * (0.75 + 0.5 * self.r()), tone(px, py) + rough * 2 * (self.r() - 0.42), pal)

    def bough(self, P, pal=1, light=0.0):
        """A trunk or a bough: a line through places, each with how broad it is; light down its left, dark at its edges."""
        P = np.asarray(P, float); out = []
        for i in range(len(P) - 1):
            n = int(3 * np.hypot(*(P[i + 1] - P[i])[:2])) + 2; out += [P[i] + (P[i + 1] - P[i]) * smooth(0, 1, k / n) * 0.35 + (P[i + 1] - P[i]) * (k / n) * 0.65 for k in range(n)]
        best = np.full((self.H, self.W), 9.0); side = np.zeros((self.H, self.W))
        for (x, y, w) in out:
            u = (self.X - x) / (w / 2 + 0.01); d = np.hypot(self.X - x, self.Y - y) / (w / 2 + 0.01); m = d < best; best[m] = d[m]; side[m] = u[m]
        M = best < 1.0; g = ((self.yy * 2 + self.xx * 5 + (self.xx * self.yy) % 3) % 7 == 0); t = 2.9 - 1.5 * np.clip(side + 0.15, -0.2, 1) - 1.7 * smooth(0.55, 1.0, best) + 0.9 * (np.abs(side + 0.25) < 0.34) - 0.6 * g + light; self.on |= M; self.t[M] = np.clip(t[M], 0, 5.4); self.pal[M] = pal; self.leafy[M] = False

    def roots(self, wide=1.0, pal=1):
        """The foot: the trunk spreads into roots, thick where they leave it, that go into the ground at their own places."""
        for (x, y, w) in ((-7.8, 1.2, 4.0), (8.0, 0.8, 4.0), (-4.4, -2.0, 4.0), (4.0, -2.4, 4.0), (0.0, -1.6, 4.0)): self.bough([(x * 0.18, 6.0, 5.0), (x * 0.55 * wide, 2.6, 4.4), (x * wide, y, w * 0.55)], pal)

    def strand(self, x, y, long, sway, t, pal=0, wide=2):
        """A spray that hangs: small bunches one under another along a line that swings a little, thinner to its end."""
        turn = int(4 * self.r())
        for k in range(int(long)):
            f = k / long; px = x + sway * np.sin(f * 2.4) * long * 0.10; b = 0.9 * ((k + turn) % 4 in (0, 1)) - 0.55 * ((k + turn) % 4 == 3) + 0.5 * (self.r() - 0.5); self.dot(px, y - k, t + b - 0.4 * f, pal)
            if f < 0.80 and wide > 1: self.dot(px + 1, y - k, t + b - 0.95 - 0.3 * f, pal)
            if wide > 2 and f < 0.55 and (k + turn) % 4 < 3: self.dot(px - 1, y - k, t + b - 0.1, pal)

    def flower(self, x, y, pal=0, t=6.0):
        """A single flower: four petals about a heart, a pixel each."""
        for a, b, d in ((0, 1, 0), (-1, 0, 0), (1, 0, -0.8), (0, -1, -0.9)): self.dot(x + a, y + b, t + d, pal)
        self.dot(x, y, 3.6, 3)

    def shade(self, low, high, deep=1.3, cap=0.5):
        """The whole crown: a lighter cap, a deep underside."""
        f = np.clip((self.Y - low) / (high - low), 0, 1); m = self.leafy; self.t[m] += (cap * smooth(0.55, 1.0, f) - deep * (1 - smooth(0.0, 0.42, f)))[m]

    def finish(self, crown, second=None, bark=BARK, petals=26, reach=1.0, fall=None, edge=1.0):
        """Its edge a step or two deeper than what it goes round (deepest under and to the right); then its shade and the petals round its foot."""
        on, t = self.on, self.t.copy(); H, W = on.shape
        for dy, dx, k in ((1, 0, 2.0), (0, 1, 1.7), (-1, 0, 0.9), (0, -1, 1.0)):
            o = np.zeros_like(on); a = np.roll(on, (-dy, -dx), (0, 1)); o = on & ~a; self.t[o] = np.minimum(self.t[o], np.maximum(0, t[o] - k * edge))
        s = Sheet(W, H, self.ox, self.oy); P = np.stack([crown, bark, LEAF, HEART, second if second is not None else crown]).astype(np.float32); s.on[:] = on; s.rgb[:] = P[self.pal, np.clip(np.round(self.t), 0, 6).astype(int)]; cols = np.nonzero(self.leafy.any(0))[0]; r = (cols.max() - cols.min()) / 2 * 0.86 * reach; mid = (cols.max() + cols.min()) / 2 - self.ox
        a = np.arctan2(self.Y * 2.2, self.X - mid); rag = 1 + 0.09 * np.sin(a * 11 + self.seed) + 0.07 * np.sin(a * 19 + 2) + 0.05 * np.sin(a * 5); q = np.hypot((self.X - mid) / r, (self.Y - 1.0) / (r * 0.46)); s.cast = q < rag; s.deep = q < 0.62 * rag; s.petals = []
        for k in range(petals): b, c = 6.283 * h(k, 5, self.seed), np.sqrt(h(k, 6, self.seed)) * 1.25; s.petals.append((mid + np.cos(b) * c * r, np.sin(b) * c * r * 0.5 + 1, (fall if fall is not None else crown)[3 + int(3 * h(k, 7, self.seed))], h(k, 8, self.seed) < 0.4))
        s.lit = self.leafy & (self.t > 3.4); s.pal = self.pal.copy(); return s


def put(im, s, x, y, tone=(0.52, 0.66, 0.60)):
    X, Y = int(round(x)) - s.ox, int(round(y)) - s.oy; H, W = s.on.shape; a, b, c, d = max(0, -X), max(0, -Y), min(W, im.shape[1] - X), min(H, im.shape[0] - Y); q = im[Y + b:Y + d, X + a:X + c]
    m = s.cast[b:d, a:c]; q[m] = q[m] * np.asarray(tone); m = s.deep[b:d, a:c]; q[m] = q[m] * 0.86
    for (px, py, col, two) in s.petals:
        i, j = int(round(y - py)), int(round(x + px))
        if 0 <= i < im.shape[0] and 0 <= j < im.shape[1] - 1: im[i, j] = col; im[i, j + 1] = col * 0.90 if two else im[i, j + 1]
    m = s.on[b:d, a:c]; q[m] = s.rgb[b:d, a:c][m]


def stand(im, f, x, y):
    """A figure, with no shade."""
    for a, b in np.argwhere(f.on):
        i, j = y - f.oy + a, x - f.ox + b
        if 0 <= i < im.shape[0] and 0 <= j < im.shape[1]: im[i, j] = f.rgb[a, b]


# ------------------------------------------------------------------------------------------------------------ the trees

def flowers(p, n, low, high, pal=0):
    """Single flowers on the lit parts of a crown, never two close together."""
    at = np.argwhere(p.leafy & (p.t > 3.3) & (p.Y > low) & (p.Y < high)); got = []
    for k in np.argsort([h(int(a), int(b), p.seed + 50) for a, b in at]):
        a, b = at[k]
        if all(abs(a - c) + abs(b - d) > 7 for c, d in got): got.append((a, b)); p.flower(b - p.ox + 0.5, p.oy - a - 0.5, pal)
        if len(got) >= n: break


def broadleaf():
    """The owner's own tree as the game had it (before/trees.txt): how light each of its leaves is (0 to 1; -1 for none), how light its bark, and the middle of its foot."""
    import re
    from wonderkit import REPO
    src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "before", "trees.txt")).read(); src = src[src.index("BroadleafDesignsTable"):]; tones = {k: np.array([int(c[i:i + 2], 16) for i in (0, 2, 4)]) @ np.array([0.3, 0.59, 0.11]) for k, c in re.findall(r"\('(.)', \"#([0-9a-f]{6})\"\)", src[:src.index("[", src.index("Rows") if "Rows" in src[:4000] else 0) + 3000])}
    rows = []
    for q in re.findall(r'"([^"]+)"', src):
        if q.startswith("#"): continue
        if rows and len(q) != len(rows[0]): break
        if len(q) > 20: rows.append(q)
        if len(rows) > 1 and rows[-1].strip(".") == "" and any(r.strip(".") for r in rows[:-1]): break
    return tones, rows


def ours(seed=1, crown=None, bare=False, flowered=9):
    """
    1, the owner's choice: the owner's own tree in bloom, its shape pixel for pixel, its greens turned to blossom. Its edge is softer than the green one's ("soften the edge just a little bit"): never its deepest tone, and on the side of the light hardly a step.
    `bare`: the same tree with its blossoms gathered: its boughs, some twigs, a few buds.
    """
    tones, rows = broadleaf(); p = Tree(seed); leafy = lambda c: c != "." and (c.islower() or c.isdigit()); high = max(j for j, r in enumerate(rows) if any(c != "." and not leafy(c) for c in r)); low = [i for i, c in enumerate(rows[high]) if c != "." and not leafy(c)]; foot = (low[0] + low[-1] + 1) // 2; lights = sorted({tones[c] for r in rows for c in r if leafy(c)}); H = len(rows)
    if bare:
        for P in ([(-3, 14, 4.4), (-9, 22, 3.4), (-15, 27, 2.6), (-18, 34, 2.0)], [(3, 14, 4.4), (9, 21, 3.4), (15, 25, 2.6), (18, 32, 2.0)], [(0, 14, 5), (-1.6, 24, 3.8), (0.8, 34, 3), (-1, 44, 2)], [(-9, 22, 2.6), (-8, 31, 2.2), (-11, 39, 1.8)], [(8, 21, 2.6), (8, 30, 2.2), (12, 38, 1.8)], [(-15, 27, 1.8), (-21, 29, 1.6)], [(15, 25, 1.8), (21, 28, 1.6)], [(0.6, 33, 1.8), (6, 41, 1.6)]): p.bough(P)
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c == "." or (bare and leafy(c)): continue
            y, x = p.oy - 1 - (high - j), p.ox - foot + i; p.on[y, x] = True; p.leafy[y, x] = leafy(c)
            if leafy(c): k = lights.index(tones[c]) / (len(lights) - 1); p.t[y, x] = 0.6 + 4.4 * k + 0.6 * (1 - j / H) - 0.3; p.pal[y, x] = 0
            else: p.t[y, x] = np.interp(tones[c], [30, 50, 70, 90, 115], [0, 1, 2, 3, 4.2]); p.pal[y, x] = 1
    if bare:
        for k, (x, y) in enumerate(((-18, 35), (18, 33), (-1, 45), (-11, 40), (12, 39), (-22, 30), (21, 29), (6, 42), (-8, 32), (9, 31), (-15, 29), (0, 36))): p.dot(x, y, 4.2 + (k % 3) * 0.8, 0); p.dot(x + 1, y + (k % 2), 3.2, 0)
        p.leafy[:] = p.pal == 0
    else:
        on, lit = p.on, p.leafy
        for dy, dx, least in ((-1, 0, 3.3), (0, -1, 3.0), (0, 1, 1.9), (1, 0, 1.7)): e = lit & ~np.roll(on, (-dy, -dx), (0, 1)); p.t[e] = np.maximum(p.t[e], least)
        flowers(p, flowered, 20, 56)
    s = p.finish(PINK if crown is None else crown, petals=30, edge=0.35)
    return s


CHERRY = ramp("#45232d", "#5a2b33", "#743a3c", "#96534a", "#ba7860", "#d9a07e", "#f0c8a4")       # a cherry's bark: redder than the meadow tree's, and banded across


def unrimmed(rows, lights, tones, leafy):
    """
    The owner's crown without its dark rim: where its edge looks up or to a side, the darkest leaf takes the tone of the lightest beside it that is no rim. Moved a pixel, the rim lay inside the crown as stray dark pixels (the owner, 17:44: "fix some of those random very dark pixel jitters"). The dark underside stays.
    """
    dark = [k for k, v in tones.items() if v == lights[0]]; H, W = len(rows), len(rows[0]); g = [list(r) for r in rows]; get = lambda j, i: g[j][i] if 0 <= j < H and 0 <= i < W else "."; low = max(j for j in range(H) if any(leafy(c) for c in g[j]))
    for _ in range(3):
        was = [r[:] for r in g]
        for j in range(H):
            for i in range(W):
                if was[j][i] not in dark or j > low - 19: continue
                if not any(not leafy(was[j + b][i + a]) if 0 <= j + b < H and 0 <= i + a < W else True for a in (-2, -1, 0, 1, 2) for b in (-2, -1, 0, 1, 2)): continue
                by = [was[j + b][i + a] for a in (-1, 0, 1) for b in (-1, 0, 1) if 0 <= j + b < H and 0 <= i + a < W and leafy(was[j + b][i + a]) and was[j + b][i + a] not in dark]
                if by: g[j][i] = sorted(by, key=lambda c: tones[c])[len(by) // 2]
    return ["".join(r) for r in g]


def mend(p):
    """
    Where moving the clumps apart left a bare spot of one tone between them (the owner, 17:50, of the left of C), a few leaves as everywhere else: a step lighter towards the light, a step deeper low down, running out from the crown's middle. And a dark pixel or two alone among
    lighter ones, up in the crown, takes the tone of those round it.
    """
    tone = lambda: np.where(p.leafy, np.clip(np.round(p.t), 0, 6), -1).astype(int); near = [(a, b) for a in (-1, 0, 1) for b in (-1, 0, 1) if a or b]
    for _ in range(3):
        g = tone(); dark = p.leafy & (g <= 1) & (p.Y > 24.5) & ((p.X < 4) | (p.Y > 36)); n = sum((np.roll(dark, d, (0, 1))).astype(int) for d in near)
        for y, x in np.argwhere(dark & (n <= 3)): by = sorted(p.t[y + a, x + b] for a, b in near if p.leafy[y + a, x + b] and g[y + a, x + b] > 1); p.t[y, x] = by[len(by) // 3] if by else p.t[y, x]
    spot = np.exp(-(((p.X + 17.5) / 4.6) ** 2 + ((p.Y - 35.5) / 5.0) ** 2)); low_ = p.leafy & (p.t < 3.2); p.t[low_] += (1.15 * spot)[low_]                                       # the spot is a small clump of its own: light on its upper left, as every other has
    laid = []
    for k in range(60):
        g = tone(); here = (g == 2) | (g == 3) & (spot > 0.25); flat = p.leafy & here & (p.Y > 26) & (p.X < 4)
        for d in near: flat &= np.roll(g, d, (0, 1)) == g
        at = [(y, x) for y, x in np.argwhere(flat) if all(abs(y - a) + abs(x - b) > 2 for a, b in laid)]
        if not at: break
        y, x = at[int(h(k, 3, p.seed + 40) * len(at))]; laid.append((y, x)); X, Y = x - p.ox + 0.5, p.oy - y - 0.5; way = np.arctan2(Y - 36 - 5, X - 2); lift = (1.25, 1.0, 2.0, 1.1, -0.9)[len(laid) % 5]; p.leaf(X, Y, way, 3 if k % 3 else 2, g[y, x] + lift, 0)


FEET = {  # a cherry's foot, tones by number: toes that go into the ground each at its own place, air between them
    "A": ["....1343210...", "...133432110..", "..13432332110.", ".134321342210.", "1343.01343.121", "24...0244...01", "......13......"],
    "B": ["...1343433210..", "..13432343210..", ".1343213432110.", "1343.013432.121", "24...02442...01", "......133......"],
    "C": ["....1343210....", "...1343321100..", "..134323432110.", ".1343.13431.121", "134...0244...01", ".2.....13......"],
}


def cherry(seed=1, trunk="A", crown=None, bare=False, flowered=9):
    """
    The owner's tree in bloom, made its own (17:36: "Maybe we make the trunk just a little different from existing tree? And VERY minor changes to leaf structure?"): the crown is theirs with its clumps nudged a pixel or two and its outline a little rounder; the trunk is a cherry's.
    Trunks: A bends once and forks into two boughs; B forks low, in two stems with air between them; C leans, with a bough low on one side.
    """
    tones, rows = broadleaf(); p = Tree(seed); leafy = lambda c: c != "." and (c.islower() or c.isdigit()); high = max(j for j, r in enumerate(rows) if any(c != "." and not leafy(c) for c in r)); low = [i for i, c in enumerate(rows[high]) if c != "." and not leafy(c)]; foot = (low[0] + low[-1] + 1) // 2; lights = sorted({tones[c] for r in rows for c in r if leafy(c)}); H, W = len(rows), len(rows[0])
    if trunk == "A":
        p.bough([(-0.4, 4, 6.4), (-1.9, 8, 5.6), (0.4, 13, 5.2), (0.8, 18, 5.4)]); p.bough([(0.0, 12, 4.4), (-5.6, 18, 3.6), (-12, 25, 2.8)]); p.bough([(1.0, 13, 4.4), (6.4, 18, 3.6), (13, 25, 2.8)]); tall = 17
    elif trunk == "B":
        p.bough([(-1.2, 3, 5.0), (-4.0, 9, 4.0), (-4.2, 15, 3.6), (-9.5, 22, 2.8)]); p.bough([(1.8, 3, 5.0), (3.8, 9, 4.0), (4.6, 15, 3.6), (11, 23, 2.8)]); tall = 17
    else:
        p.bough([(-0.8, 4, 6.2), (-1.0, 8, 5.2), (1.4, 13, 4.8), (2.6, 20, 4.6)]); p.bough([(-0.8, 8.5, 3.6), (-6.4, 13.5, 3.0), (-11, 20, 2.6), (-12, 26, 2.2)]); p.bough([(1.8, 14, 3.8), (8, 19, 3.0), (13, 25, 2.4)]); tall = 17
    foot_ = FEET[trunk]
    for j, r in enumerate(foot_):
        for i, c in enumerate(r):
            if c != ".": p.dot(i - len(r) // 2 + 0.5, len(foot_) - 1.5 - j, float(c) + 0.2, 1, False)
    for (x, y, w) in ((-1.6, 6.4, 3), (-0.4, 9.4, 3), (0.2, 12.4, 3), (0.6, 15.4, 2)):                                   # the bands across a cherry's bark
        for k in range(w):
            a, b = int(np.floor(p.oy - y)), int(np.floor(p.ox + x + k))
            if p.on[a, b] and p.t[a, b] > 1.4: p.t[a, b] -= 1.2
    if bare:
        for P in ([(-9, 21, 2.8), (-15, 27, 2.2), (-18, 34, 1.8)], [(9, 21, 2.8), (15, 26, 2.2), (18, 32, 1.8)], [(0.6, 15, 4.2), (-1.6, 25, 3.4), (0.8, 34, 2.6), (-1, 44, 1.9)], [(-9, 22, 2.4), (-8, 31, 2.0), (-11, 39, 1.7)], [(9, 20, 2.4), (8, 30, 2.0), (12, 38, 1.7)], [(-15, 27, 1.7), (-21, 29, 1.5)], [(15, 26, 1.7), (21, 28, 1.5)], [(0.6, 33, 1.7), (6, 41, 1.5)]): p.bough(P)
        for k, (x, y) in enumerate(((-18, 35), (18, 33), (-1, 45), (-11, 40), (12, 39), (-22, 30), (21, 29), (6, 42), (-8, 32), (9, 31), (-15, 29), (0, 36))): p.dot(x, y, 4.2 + (k % 3) * 0.8, 0); p.dot(x + 1, y + (k % 2), 3.2, 0)
        return p.finish(PINK if crown is None else crown, bark=CHERRY, petals=16, edge=0.35)
    # the crown: read from the owner's, a pixel or two aside by where it is
    rows = unrimmed(rows, lights, tones, leafy); at = np.full((p.H, p.W), ".")
    for y in range(p.H):
        for x in range(p.W):
            X, Y = x - p.ox + 0.5, p.oy - y - 0.5; near = lambda a, b, r: np.exp(-((X - a) ** 2 + (Y - b) ** 2) / r)
            if trunk != "C": dx = 0.9 * np.exp(-((X + 12) ** 2 + (Y - 40) ** 2) / 70) + 0.8 * np.sin(Y * 0.9) * (X < -14) * (Y > 34) - 1.4 * np.exp(-((X - 13) ** 2 + (Y - 46) ** 2) / 90) + 1.2 * np.exp(-((X - 18) ** 2 + (Y - 30) ** 2) / 70) - 1.2 * np.exp(-((X + 19) ** 2 + (Y - 27) ** 2) / 70); dy = -1.3 * np.exp(-((X - 1) ** 2 + (Y - 50) ** 2) / 60) + 1.2 * np.exp(-((X - 1) ** 2 + (Y - 24) ** 2) / 80) + 0.9 * np.exp(-((X + 16) ** 2 + (Y - 36) ** 2) / 60)
            else:                                                                            # C: the clumps go where its boughs do: the top leans over to the right and rises there, the upper left comes down, and the left one hangs low and out on its own bough
                over_ = smooth(27, 42, Y); dx = -3.4 * over_ + 2.6 * near(-19, 29, 110) - 1.4 * near(20, 38, 90) + 0.8 * np.sin(Y * 0.9) * (X < -12) * (Y > 40); dy = 5.4 * near(-19, 29, 120) + 3.4 * near(-13, 49, 130) - 2.4 * near(12, 54, 150) + 1.6 * near(3, 25, 60) - 1.4 * near(19, 32, 80)
            i, j = int(np.floor(X + dx)) + foot, high - int(np.floor(Y + dy))
            if 0 <= i < W and 0 <= j < H and leafy(rows[j][i]) and Y > tall + (0, 1, 0, 2, 1, 0, 1)[x % 7] + (0.012 * X * X if trunk != "C" else 0.02 * max(0, X - 3) ** 2 + 0.5 * (X < -3)): at[y, x] = rows[j][i]
    for y, x in np.argwhere(at != "."): k = lights.index(tones[at[y, x]]) / (len(lights) - 1); p.on[y, x] = True; p.leafy[y, x] = True; p.pal[y, x] = 0; p.t[y, x] = 0.6 + 4.4 * k + 0.6 * np.clip((p.oy - y) / H, 0, 1) - 0.3
    for _ in range(2):                                                                                               # no hole and no single pixel left by the nudging
        n = sum(np.roll(p.leafy, d, (0, 1)).astype(int) for d in ((1, 0), (-1, 0), (0, 1), (0, -1))); hole = ~p.leafy & (n >= 3); p.leafy |= hole; p.on |= hole; p.pal[hole] = 0; p.t[hole] = 2.4; lone = p.leafy & (n == 0); p.leafy &= ~lone; p.on &= ~lone
    if trunk == "C": mend(p)
    for _ in range(3):                                                                                               # the end of a bough that shows as a dark pixel or two beside the leaves
        bark = p.on & ~p.leafy; n = sum(np.roll(bark, (a, b), (0, 1)).astype(int) for a in (-1, 0, 1) for b in (-1, 0, 1)) - bark; end = bark & (n <= 2) & (p.Y > 16); p.on &= ~end
    on, lit = p.on, p.leafy
    for dy, dx, least in ((-1, 0, 3.3), (0, -1, 3.0), (0, 1, 1.9), (1, 0, 1.7)): e = lit & ~np.roll(on, (-dy, -dx), (0, 1)); p.t[e] = np.maximum(p.t[e], least)
    flowers(p, flowered, 20, 58); return p.finish(PINK if crown is None else crown, bark=CHERRY, petals=30, edge=0.35)


PINKSNOW = ramp("#a04a74", "#c8749a", "#e6a0ba", "#f7c6d4", "#fde0e7", "#fff3f5", "#ffffff")


def old_cherry(seed=2):
    """2: an old cherry, broad and low: a crooked trunk that forks near the ground, a wide crown in tiers."""
    p = Tree(seed); p.roots(1.15); p.bough([(0, 0, 9), (-1.5, 7, 7.4), (1.0, 13, 7), (0.4, 17, 7)]); p.bough([(0, 12, 5.6), (-6, 18, 4.6), (-12, 23, 3.6), (-16, 30, 2.6)]); p.bough([(0.6, 13, 5.6), (6, 19, 4.4), (11, 23, 3.6), (16, 30, 2.4)]); p.bough([(0, 16, 4.6), (1.6, 24, 3.6), (-1, 32, 3)])
    for c in ((-11, 47, 11, 8.6, -0.2), (12, 46.5, 11, 8.6, -0.6), (0.5, 51.5, 11.5, 8.4, 0.2), (-19.5, 36, 11, 8.6, 0.0), (20, 36.5, 10.6, 8.4, -0.7), (0, 38, 13, 10, 0.25)): p.clump(*c)
    p.shade(24, 60, 1.5, 0.6); flowers(p, 8, 28, 56); return p.finish(PINK, petals=34)


def clouds(seed=3):
    """3: clouds of pale blossom, each on a bough of its own, the boughs seen between them."""
    p = Tree(seed); p.roots(0.95); p.bough([(0, 0, 8), (2.4, 9, 6), (-1.4, 18, 5.4), (1.4, 27, 4.6), (-0.6, 37, 3.6), (0.6, 46, 2.6)]); p.bough([(1.0, 13, 4.2), (9, 19, 3.6), (18, 21.5, 2.6)]); p.bough([(-0.8, 20, 4.0), (-9, 25, 3.4), (-18, 27.5, 2.4)]); p.bough([(0.8, 30, 3.4), (8, 35, 2.8), (14, 37, 2.2)]); p.bough([(-0.4, 36, 3), (-7, 41, 2.4), (-11, 43, 2)])
    for c in ((13, 41, 10, 6.6, -0.2), (-12, 46, 10, 6.8, 0.1), (1, 54, 11.5, 7.6, 0.4), (-20, 31, 11, 6.6, 0.0), (20, 25.6, 11, 6.4, -0.3), (-14, 29, 7, 5, -0.1), (15, 24, 7, 4.8, -0.5)): p.clump(*c, long=3.2)
    p.shade(16, 62, 0.7, 0.4); flowers(p, 10, 22, 60); return p.finish(PALE, petals=26, reach=0.9)


def weeping(seed=4):
    """4: a weeping cherry: a round crown whose sprays hang nearly to the ground on both sides, light ones in front of dark, the trunk seen between them."""
    p = Tree(seed); p.roots(0.95); p.bough([(0, 0, 8), (-1.8, 9, 6.2), (1.4, 18, 5.6), (0, 30, 5)]); p.bough([(0, 24, 4), (-7, 32, 3), (-13, 38, 2.4)]); p.bough([(0.6, 25, 4), (7, 33, 3), (13, 38, 2.4)])
    side = lambda k, n, lo, hi: (lo + (hi - lo) * k / (n - 1)) * (1 if k % 2 else -1)
    for k in range(22): x = side(k, 22, 8.5, 24.5); f = abs(x) / 25; p.strand(round(x), 40 - 6 * f * f, 28 - 4 * abs(f - 0.72) * 6 + 8 * (h(k, 2, seed) - 0.5), 0.5 * np.sign(x), 2.3 - 0.3 * (x > 0), wide=3)
    for c in ((-10.5, 49, 11, 8.4, 0.0), (11, 48.5, 11, 8.4, -0.4), (0.5, 53, 11, 7.8, 0.2), (-17.5, 40, 8.8, 8, 0.1), (17.5, 40, 8.8, 8, -0.5), (0, 42.5, 12, 8.6, 0.25)): p.clump(*c, hang=0.6)
    for k in range(16): x = side(k, 16, 9.5, 24.0); f = abs(x) / 25; p.strand(round(x), 42 - 7 * f * f, 21 + 9 * (h(k, 4, seed) - 0.5) - 5 * (f < 0.5), 0.7 * np.sign(x), 4.1 - 0.7 * (x > 0), wide=3 if k % 3 else 2)
    for k, x in enumerate((-6, -3, 0, 3, 6)): p.strand(x, 38, 6 + 3 * h(k, 7, seed), 0.3, 3.2 - 0.1 * x, wide=3)
    p.t[p.leafy] += (0.5 * smooth(46, 60, p.Y))[p.leafy]; flowers(p, 7, 38, 59); return p.finish(PINK, petals=34, reach=0.95)

def plum(seed=5):
    """5: a plum in deep rose: small, dense and round, gold hearts all over it, a black crooked trunk."""
    p = Tree(seed); p.roots(0.9); p.bough([(0, 0, 7.6), (2.6, 7, 6), (-1.4, 14, 5.6), (0.6, 21, 5)]); p.bough([(-0.6, 16, 4.2), (-8, 21, 3.4), (-12, 28, 2.6)]); p.bough([(0.4, 18, 4), (8, 24, 3.2), (12, 30, 2.4)])
    for c in ((-9.5, 45.5, 10.6, 8.8, 0.0), (10, 45, 10.6, 8.8, -0.5), (0.5, 50, 10.6, 8, 0.25), (-14.5, 34.5, 10.4, 8.8, 0.0), (15, 35, 10.2, 8.6, -0.6), (0, 36, 12, 10, 0.25)): p.clump(*c, long=3.2, fine=2.3)
    p.shade(23, 58, 1.4, 0.5); flowers(p, 12, 26, 56); return p.finish(ROSE, bark=ramp("#22121c", "#36202c", "#4d2f3b", "#694247", "#8a5c55", "#ac7f6c", "#cda68a"), petals=26)


def apple(seed=6):
    """6: white blossom in round bunches among fresh green leaves, a blush of pink in their shade, as an apple tree has."""
    p = Tree(seed); p.roots(1.0); p.bough([(0, 0, 8.4), (-2, 8, 6.6), (0.6, 15, 6)]); p.bough([(-0.4, 12, 4.8), (-7, 19, 3.8), (-13, 27, 2.6)]); p.bough([(0.6, 13, 4.8), (6, 20, 3.8), (13, 28, 2.6)]); p.bough([(0.4, 14, 4.2), (0, 28, 3.4)])
    for c in ((-10, 46, 10.5, 8.4, -0.2), (10, 46, 10.5, 8.4, -0.5), (0, 50.5, 11, 8, 0.2), (-17, 36, 10, 8.4, 0.0), (17, 36, 10, 8.4, -0.5), (0, 40, 12, 9.4, 0.2), (-9, 30, 9, 6.4, -0.3), (9, 30, 9, 6.4, -0.6)): p.clump(*c, pal=2, long=3.8)
    p.shade(23, 58, 1.0, 0.2)
    for k, (x, y, r) in enumerate(((0, 54, 5), (-10, 50, 4.6), (9, 51, 4.4), (-19, 40, 4.8), (-9, 41, 5), (2, 45, 4.6), (12, 42, 4.8), (21, 38, 4.2), (-14, 32, 4.4), (-3, 34, 4.8), (7, 33.5, 4.4), (17, 30, 4))): p.clump(x, y, r, r * 0.80, 0.6 - 0.035 * x - (0.8 if y < 35 else 0), pal=0, long=2.0, fine=2.1, hang=0.2, seam=1.0, rough=0.25)
    flowers(p, 13, 26, 57); return p.finish(ramp("#8a5a80", "#b487a4", "#d9b4c6", "#efd6df", "#fbeef0", "#ffffff", "#ffffff"), petals=30)

def wisteria(seed=7):
    """7: wisteria: long lilac bunches that hang apart from each other in three rows, palest at their tops, from under a flat roof of leaves; two trunks twisted together."""
    p = Tree(seed); p.roots(1.05); p.bough([(3, 0, 5), (-2.6, 9, 4.6), (2.6, 18, 4.4), (-1.6, 27, 4)]); p.bough([(-3, 0, 5.4), (2.8, 9, 5), (-2.4, 18, 4.6), (1.8, 28, 4)]); p.bough([(0, 26, 4), (-9, 36, 3.2), (-17, 41, 2.4)]); p.bough([(0, 26, 4), (9, 36, 3.2), (17, 41, 2.4)])
    def bunch(x, y, high, w, t):
        m = (np.abs(p.X - x - 0.5) < w + 1.6) & (p.Y < y + 1) & (p.Y > y - high - 1) & p.leafy; p.t[m] -= 0.8
        for r in range(int(high)):
            f = r / high; half = w * (1 - f) ** 0.8 * (0.75 + 0.5 * min(1, f * 5))
            for k in range(-3, 4):
                if abs(k) <= half + 0.25: p.dot(x + k, y - r, t + 1.2 - 1.8 * f - 0.42 * k + 0.55 * ((r + abs(k) * 2) % 4 < 2) - 0.45, 0)
    for k in range(9): x = -22 + 5.5 * k; f = abs(x) / 25; bunch(x, round(42 - 5 * f * f), 17 + 5 * (h(k, 1, seed) - 0.5) - 6 * (abs(x) < 4), 2.0, 2.4 - 0.4 * (x > 8))
    for c in ((-10, 51, 11, 6.6, -0.3), (10, 51, 11, 6.6, -0.6), (0, 54.5, 11, 6.4, 0.1), (-18, 45, 9, 6, -0.2), (18, 45, 9, 6, -0.7), (0, 47, 12, 6, 0.0)): p.clump(*c, pal=2, long=3.8)
    for k in range(8): x = -19.5 + 5.6 * k; f = abs(x) / 25; bunch(round(x), round(46 - 6 * f * f), 13 + 5 * (h(k, 2, seed) - 0.5), 2.4, 3.6 - 0.5 * (x > 8))
    for k in range(5): x = -12 + 6 * k; bunch(round(x), round(53 - 0.02 * x * x), 9 + 3 * (h(k, 3, seed) - 0.5), 2.2, 4.1 - 0.5 * (x > 6))
    return p.finish(LILAC, petals=30, reach=0.95)

def two_tone(seed=8):
    """8: two trunks from one foot, a tall crown that is white at its top and turns to deep pink below."""
    p = Tree(seed); p.roots(1.0); p.bough([(-1.4, 0, 6.4), (-4.4, 9, 5), (-3.4, 18, 4.4), (-7.6, 28, 3.4)]); p.bough([(1.6, 0, 6.4), (3.4, 10, 5), (6.6, 19, 4.2), (6, 30, 3.2)]); p.bough([(-3.6, 16, 3.2), (-12, 24, 2.4)]); p.bough([(6, 17, 3.2), (13, 25, 2.4)])
    for c in ((0, 59, 9.6, 7.6, 0.1), (-9.5, 51, 11, 8.8, 0.0), (10, 50.5, 11, 8.8, -0.4), (-15, 38.5, 11, 9.4, 0.0), (15.5, 38.5, 11, 9.4, -0.6), (0, 43, 12.5, 10.4, 0.25), (-1, 31.5, 9, 6, -0.3)): p.clump(*c)
    m = p.leafy; f = smooth(36, 56, p.Y + 3.0 * np.sin(p.X * 0.7) + 2 * np.sin(p.X * 1.9 + p.Y)); p.pal[m & (f > 0.5) & (p.pal == 0)] = 4; p.shade(24, 66, 1.3, 0.0); flowers(p, 8, 30, 62, 4); return p.finish(PINK, PINKSNOW, petals=30)


def birch_blossom(seed=9):
    """9: a white trunk under peach blossom, as slim as our birch."""
    p = Tree(seed); p.roots(0.8, 1); p.bough([(0, 0, 7), (0.8, 10, 5.6), (-0.4, 20, 5), (0.6, 32, 4)], light=0.7); p.bough([(0, 19, 3.2), (-8, 27, 2.2)], light=0.4); p.bough([(0.4, 21, 3.2), (8, 29, 2.2)], light=0.2)
    for (x, y, w) in ((-1, 7, 3), (1, 12, 3), (-2, 16, 2), (0, 22, 3), (-1, 3, 2)):
        for k in range(w): p.dot(x + k, y, 0.3, 1, False)
    for c in ((0, 60, 9.4, 7.6, 0.2), (-9, 52, 10.4, 8.6, 0.0), (9.5, 51.5, 10.4, 8.6, -0.4), (-12.5, 40, 10.4, 8.6, 0.0), (13, 40, 10, 8.4, -0.6), (0.5, 44, 11.4, 9.6, 0.25), (0, 34, 10, 6.4, -0.2)): p.clump(*c, long=3.4)
    p.shade(26, 67, 1.1, 0.5); flowers(p, 8, 30, 64); return p.finish(PEACH, bark=BIRCH, petals=26, reach=0.9)


def night(seed=10):
    """10: one for a magic place: violet to pink, its flowers giving light, sparks going up from it."""
    p = Tree(seed); p.roots(1.25); p.bough([(0, 0, 10), (-3, 8, 8), (2.4, 16, 7), (-0.4, 22, 6)]); p.bough([(0, 15, 5), (-8, 21, 4), (-14, 21, 3), (-19, 31, 2.2)]); p.bough([(1, 17, 5), (8, 23, 4), (15, 24, 3), (20, 33, 2.2)]); p.bough([(0, 20, 4.4), (-1.6, 32, 3.4)])
    for c in ((-11, 48.5, 11, 8.4, -0.1), (12, 48.5, 11, 8.4, -0.5), (0.5, 53, 11.5, 8.2, 0.2), (-20, 37, 10.4, 7.8, 0.0), (20.5, 38.5, 10.4, 7.8, -0.6), (0, 40, 13, 10, 0.25)): p.clump(*c)
    p.shade(26, 62, 1.6, 0.4); flowers(p, 12, 28, 60); return p.finish(GLOW, bark=ramp("#1e1430", "#32224a", "#4a3464", "#66507e", "#8a7098", "#b094b4", "#d8c0d4"), petals=34)


TREES = [("Our tree in bloom", ours), ("Old cherry", old_cherry), ("Blossom clouds", clouds), ("Weeping cherry", weeping), ("Deep rose plum", plum), ("Apple blossom", apple), ("Wisteria", wisteria), ("White to pink", two_tone), ("Peach birch", birch_blossom), ("Magic bloom", night)]


def board(path, times=5):
    from PIL import Image, ImageDraw, ImageFont
    from wonderkit import LOOKS, REPO, figure
    import calm
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(np.float32)[100:260, 100:330]; CW, CH, N = 72, 88, 5; W, H = CW * N, CH * 2 + 4; im = np.tile(g, (3, 4, 1))[:H, :W].copy(); f = figure(LOOKS[1], "front", None, None)
    for k, (_, make) in enumerate(TREES): put(im, make(), CW * (k % N) + CW // 2, CH * (k // N) + CH - 8)
    for (x, y) in ((CW * 1 - 2, CH - 4), (CW * 3 - 2, CH * 2 - 2)): f.cast = np.zeros_like(f.on); stand(im, f, x, y)
    out = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0); d = ImageDraw.Draw(out); t = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 26)
    for k, (name, _) in enumerate(TREES): d.text((CW * (k % N) * times + 12, CH * (k // N) * times + 10), f"{k + 1}  {name}", font=t, fill=(255, 255, 255), stroke_width=4, stroke_fill=(30, 40, 24))
    out.save(path)


def scene(path, which, t=4.9, times=4):
    """A walk through them: the forest path of the game's mock-ups (its ground, brook and beasts), these trees in place of its own, the new low plants, petals for its leaves, and a lighter shade than a wood's, or the pinks go grey."""
    import forest as F
    import greenery as N
    import lively as V
    made = {k: (TREES[k - 1][1]() if k < 11 else cherry(k, "ABC"[k - 11])) for k in which}; last = {}                  # 11 to 13: the owner's choice on its three trunks
    def other(k, x, y, kind):
        c = [w for w in which if not any(w == q and abs(x - a) < 90 and abs(y - b_) < 60 for (a, b_), q in last.items())] or list(which); w = c[int(len(c) * h(k, 9, 5))]; last[(x, y)] = w; return made[w]
    F.OTHER = other; F.FALL = [tuple(int(v) for v in c) for k in (3, 4, 5) for c in (PINK[k], PALE[k])]
    hx = lambda c: "#%02x%02x%02x" % tuple(int(v) for v in c)
    V.LEAVES = [[V.drawn(r, p) for r in (["a.", ".b"], ["ab"], ["a"], ["b.", "a."], ["b"])] for p in (dict(a=hx(PINK[4]), b=hx(PINK[3])), dict(a=hx(PALE[5]), b=hx(PALE[4])), dict(a=hx(PINK[5]), b=hx(PINK[4])), dict(a=hx(PINK[4]), b=hx(ROSE[4])))]
    NEW = {"fern": "Fern", "broad": "Broadleaf", "tuft": "TallGrass", "bush": "Bush", "may": "Bush", "rose": "Bush", "berry": "Bush", "goldbush": "Bush", "reeds": "Reeds"}; WEAR = {"bush": (0, 4), "berry": (4, 2), "rose": (6, 2), "may": (8, 2), "goldbush": (8, 2)}; group = V.group
    def grouped(*a, **k):
        out = []
        for m, (x, y, s, n) in enumerate(group(*a, **k)):
            if n in NEW: lo, many = WEAR.get(n, (0, len(N.KINDS[NEW[n]]))); s = N.of(NEW[n], lo + int(many * h(int(x), int(y), 3)))
            out.append((x, y, s, n))
        return out
    V.group = grouped; p = F.Forest(); V.strew(p.img, ~p.water_, V.LEAVES[0] + V.LEAVES[1] + V.LEAVES[2], 260, 31, 9); p.day = (p.day * 0.34 + np.array([0.74, 0.69, 0.68], np.float32)).astype(np.float32); F.save(p.frame(t), path, times)


CHOSEN = ((1, "A"), (3, "C"), (5, "A"), (7, "C"))        # what goes into the game: the two trees, each in flower two ways


def trunks(path, times=8):
    """The owner's two: A, and C with a crown of its own."""
    from PIL import Image
    from wonderkit import REPO
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(np.float32)[100:178, 100:260].copy()
    for k, t in enumerate("AC"): put(g, cherry(CHOSEN[k][0], t), 40 + 80 * k, 70)
    Image.fromarray(np.clip(g, 0, 255).astype(np.uint8)).resize((g.shape[1] * times, g.shape[0] * times), 0).save(path)


if __name__ == "__main__": (scene(sys.argv[1], [int(k) for k in sys.argv[3].split(",")], float(sys.argv[4]) if len(sys.argv) > 4 else 4.9) if sys.argv[2:3] == ["scene"] else trunks(sys.argv[1]) if sys.argv[2:3] == ["trunks"] else board(sys.argv[1]))
