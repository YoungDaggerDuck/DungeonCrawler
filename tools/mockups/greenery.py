# What grows low, a fourth time (23 December 2026; the owner on the third: "I like it a lot! Maybe generally a tad too wide/overlap blocks next to them etc.? I want you to carefully review specifically core keeper style and foliage and
# take inspiration heavily!").
#
# What the pictures they gave show of that game's plants, measured at their own pixels (docs/art/view.md, "What grows low"):
#   1. one tile wide and never more; what is large is tall;
#   2. a narrow dark foot, the lowest third dark, and leaves that go up and out from it and bend over at their tips like hooks;
#   3. seven to eleven leaves, two or three pixels broad, dark between each two;
#   4. four strong tones, the brightest at the tips;
#   5. hardly a shadow: a small dark patch under the foot.
# Nothing is copied from it: the plants, their shapes and their colours are ours. (The ferns, the grasses and the broad leaves were drawn once more on 1 January 2027; the owner: "make it more "up to date" with rest of game by making if more naturally come out of the ground rather than the harsh outline!", and of the great dock of Reedmere: "This one is great for example!!"
# So: few leaves, each whole and clear, a light side and a pale rib; no rim; greens between the trees' and the grass's; and a ragged foot, where one sees the turf itself between the blades, whatever turf it is: `rooted`.)
# What the owner liked of the third stays: the rim of a plant's own deepest tone, and greens cooler than the grass.
#
#   python3 -I tools/mockups/greenery.py out.png

import os
import random
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

# rim, gap, shade, body, light, bright, tip
G = {
    "leaf": ramp("#1c4032", "#22563a", "#2c7040", "#3f9148", "#62b551", "#93d45f", "#caf083"),
    "deep": ramp("#1b3d38", "#205048", "#286a52", "#36875a", "#52a863", "#80c970", "#b4e58c"),
    "teal": ramp("#1a3e48", "#20545c", "#2a7072", "#3b9088", "#5fb299", "#92d3b0", "#c9f0cd"),
    "palm": ramp("#24461f", "#315f25", "#437b2b", "#629632", "#8bb03a", "#b9c94a", "#e2e06c"),
    "agave": ramp("#1d3c52", "#27546a", "#347084", "#4b929c", "#76b6b4", "#aed8c8", "#e4f5e2"),
    "straw": ramp("#5e3420", "#824a24", "#a8682a", "#cc8c34", "#e8b148", "#f8d168", "#fff0a6"),
    "gold": ramp("#5c2a20", "#813c22", "#ab5726", "#d27a2c", "#eda03a", "#fac454", "#ffe88c"),
    "meadow": ramp("#2b5334", "#376a3a", "#4a833f", "#68a345", "#90c250", "#bedb68", "#e8f29a"),
    "rush": ramp("#2a4d36", "#356342", "#457a47", "#5f974c", "#86b857", "#b5d46e", "#e2efa2"),
    "fern": ramp("#2b5440", "#376848", "#4a8250", "#65a05a", "#8cc069", "#b3d67c", "#d6eca0"),
    "brook": ramp("#264c42", "#316352", "#427c5d", "#5c9a66", "#82b973", "#b0d489", "#e0efb4"),
}
RUST = ramp("#4e2a22", "#733c29", "#9a5330", "#be713c", "#dc9652", "#f0bc7c", "#fbe0b0")
BELL = ramp("#4e4f8e", "#6c70b4", "#8f96d4", "#b6bdec", "#dbe0fa", "#ffffff", "#f6cf4e")
BERRY = ramp("#5c1626", "#8f2030", "#c4313a", "#ea5048", "#ff927a", "#ffcdb8", "#ffffff")
CAT = ramp("#41241a", "#5e3421", "#7f4929", "#a06336", "#c28549", "#e0ad6c", "#f4d29a")
ROSE = ramp("#8a3058", "#b84a78", "#dc6f98", "#f29ab6", "#fcc4d2", "#ffe6ea", "#ffffff")
WHITE = ramp("#7484a0", "#9aa9c0", "#c0cbda", "#dfe6ec", "#f4f6f4", "#ffffff", "#ffffff")
SUN = ramp("#a05a1c", "#cc8426", "#eeae36", "#fbd052", "#ffe884", "#fff6bc", "#ffffff")


EDGE = os.environ.get("PLANT_EDGE", "soft")  # how a plant ends (the owner, 23 December: "show me a version without harsh outlines? Closer to e.g., our flowers"): "rim", its deepest tone all round it; "none", as a flower does, by its own light and shade; "soft", a rim a step deeper than each leaf it goes round


def smooth(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)


def grow(m):
    """A mask and the pixels beside it."""
    o = m.copy(); o[1:] |= m[:-1]; o[:-1] |= m[1:]; o[:, 1:] |= m[:, :-1]; o[:, :-1] |= m[:, 1:]; return o


class Plant:
    """A picture put together leaf by leaf from the back to the front. Places are pixels from the middle of its foot, across and up."""
    def __init__(self, wide=40, high=52, foot=8):
        self.W, self.H, self.ox, self.oy = wide, high, wide // 2, high - foot; self.on = np.zeros((high, wide), bool); self.t = np.zeros((high, wide), np.float32); self.pal = np.zeros((high, wide), int)
        self.yy, self.xx = np.mgrid[0:high, 0:wide]; self.X, self.Y = self.xx - self.ox + 0.5, self.oy - self.yy - 0.5

    def lay(self, M, t, pal=0, gap=1.0, all_round=False):
        """A shape over what is there, with a line of dark on what lies to its lower right (or all round it)."""
        e = np.zeros_like(M); e[1:] |= M[:-1]; e[:, 1:] |= M[:, :-1]
        if all_round: e = grow(M)
        q = e & self.on & ~M; self.t[q] = np.minimum(self.t[q], gap); self.pal[q] = 0; self.on |= M; self.t[M] = np.broadcast_to(t, M.shape)[M]; self.pal[M] = pal

    def leaf(self, P, wide=2, back=0.0, tip=1.2, dark=0.25, pal=0, thin=0.80, comb=0, gap=1.0, all_round=False, foot=1.2, under=0):
        """
        A leaf as a stroke of so many pixels along a line that bends (its root, one or two places it goes by, its tip): the side towards the light a tone up, the other a tone down, dark at its foot, brightest at its tip,
        and a pixel broad at the very end. `comb`: leaflets to both sides, every so many pixels; `under`: how many pixels long they hang from its under side alone, as a frond's do that arches.
        """
        P = np.asarray(P, float); u = np.linspace(0, 1, 240)[:, None]
        C = (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2] if len(P) == 3 else (1 - u) ** 3 * P[0] + 3 * u * (1 - u) ** 2 * P[1] + 3 * u * u * (1 - u) * P[2] + u ** 3 * P[3]
        M, V = np.zeros_like(self.on), np.zeros_like(self.t); step = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(C, axis=0), axis=1))]); D = np.gradient(C, axis=0)
        for i, (x, y) in enumerate(C):
            v = i / 239.0; w = wide if v < thin else max(1, wide - 1) if wide > 2 and v < thin + 0.12 else 1; a, b = int(np.floor(self.oy - y - (w - 1) / 2)), int(np.floor(self.ox + x - (w - 1) / 2)); M[a:a + w, b:b + w] = True; V[a:a + w, b:b + w] = v
        if comb:
            last = -9
            for i, (x, y) in enumerate(C):
                if step[i] - last < comb or i / 239.0 < 0.22 or i / 239.0 > 0.93: continue
                last = step[i]; d = D[i] / (np.linalg.norm(D[i]) + 1e-9); n = np.array([-d[1], d[0]]); r = 1.9 * (1 - 0.45 * i / 239.0)
                if under:
                    for z in range(1, under + 1 - (i / 239.0 > 0.72)): a, b = int(np.floor(self.oy - C[i][1])) + z, int(np.floor(self.ox + C[i][0])); M[a, b] = True; V[a, b] = i / 239.0 - 0.13 * z
                    continue
                for q in (-1, 1):
                    for z in (1.0, r): e = C[i] + n * q * z + d * 0.8 * z; a, b = int(np.floor(self.oy - e[1])), int(np.floor(self.ox + e[0])); M[a, b] = True; V[a, b] = i / 239.0
        lit = np.zeros_like(M); lit[1:] |= ~M[:-1]; lit[:, 1:] |= ~M[:, :-1]; low = np.zeros_like(M); low[:-1] |= ~M[1:]; low[:, :-1] |= ~M[:, 1:]; wide_ = np.where(low & ~lit, -1.0, np.where(lit & ~low, 0.75, 0.0))
        t = 3.1 + back + wide_ + tip * smooth(0.45, 0.80, V) + 0.5 * tip * (V > 0.90) - 2.2 * (1 - smooth(dark * 0.4, dark * 1.6, V)); self.lay(M, np.maximum(t, foot * 0.5), pal, gap, all_round)

    def disc(self, x, y, r, pal, light=0.0):
        d = np.hypot(self.X - x, self.Y - y); self.lay(d < r, 3.0 + light - 1.9 * ((self.X - x) * 0.5 - (self.Y - y) * 0.8) / r, pal, 1.0, True)

    def stamp(self, rows, x, y, tones, pal, heart=None):
        """A few pixels written out, their middle at a place: a flower, a berry."""
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c == ".": continue
                a, b = self.oy - int(round(y)) - len(rows) // 2 + j, self.ox + int(round(x)) - len(row) // 2 + i; self.on[a, b] = True; self.t[a, b] = tones[c]; self.pal[a, b] = heart if heart is not None and c == "e" else pal

    def rim(self):
        """Its own deepest tone all round it, in the colour of what it goes round; a tone lighter where it looks up to the light."""
        if EDGE != "rim": return self.bare() if EDGE == "none" else self.selfcoloured()
        o = grow(self.on) & ~self.on; H, W = o.shape; self.t[o] = 0; self.pal[o] = 0
        for a, b in np.argwhere(o):
            for dy, dx in ((-1, 0), (0, -1), (0, 1), (1, 0)):
                if 0 <= a + dy < H and 0 <= b + dx < W and self.on[a + dy, b + dx]: self.pal[a, b] = max(self.pal[a, b], self.pal[a + dy, b + dx])
            if a + 1 < H and self.on[a + 1, b] and not (b > 0 and self.on[a, b - 1]): self.t[a, b] = 0.55
        self.on |= o; return self

    def settle(self):
        """With no dark round it a plant stands off the grass by its body alone: its greens a little deeper, its darkest gaps less so."""
        g = self.pal == 0; self.t[g] = np.where(self.t[g] < 2.2, 1.0 + 0.5 * self.t[g], self.t[g] - 0.35)

    def bare(self):
        """No rim: what of its edge looks down or to the right is a tone deeper, what looks up to the light is as it was."""
        self.settle(); on = self.on; low = np.zeros_like(on); low[:-1] |= ~on[1:]; low[:, :-1] |= ~on[:, 1:]; up = np.zeros_like(on); up[1:] |= ~on[:-1]; up[:, 1:] |= ~on[:, :-1]; e = on & low & ~up; self.t[e] = np.maximum(1.0, self.t[e] - 1.0); return self

    def selfcoloured(self):
        """A rim of each leaf's own colour, a step or two deeper than the leaf; none on the side of the light but a step."""
        self.settle(); o = grow(self.on) & ~self.on; H, W = o.shape; was, t, pal = self.on.copy(), self.t.copy(), self.pal.copy()
        for a, b in np.argwhere(o):
            near = [(t[a + dy, b + dx], pal[a + dy, b + dx], 1.0 if (dy, dx) in ((1, 0), (0, 1)) else 2.0) for dy, dx in ((-1, 0), (0, -1), (0, 1), (1, 0)) if 0 <= a + dy < H and 0 <= b + dx < W and was[a + dy, b + dx]]
            self.t[a, b] = max(1.0, min(3.0, min(v - q for v, _, q in near))); self.pal[a, b] = max(n for _, n, _ in near)
        self.on |= o; return self

    def sheet(self, *pals, cast=0.36):
        P = np.stack([np.asarray(p, np.float32) for p in pals]); s = Sheet(self.W, self.H, self.ox, self.oy); s.on[:] = self.on; s.rgb[:] = P[self.pal, np.clip(np.round(self.t), 0, 6).astype(int)]
        xs = np.nonzero(self.on)[1]; w = xs.max() - xs.min() + 1; s.cast = ((self.X - 1.6) / (w * 0.50)) ** 2 + ((self.Y + 0.6) / (w * 0.21)) ** 2 < 1; s.deep = ((self.X - 0.6) / (w * cast)) ** 2 + ((self.Y + 0.2) / (w * 0.13)) ** 2 < 1; return s


def mirrored(P, side): return [(x * side, y) for x, y in P]


# ------------------------------------------------------------------------------------------------------------ the kinds

def rooted(s, seed):
    """Its foot is ragged, as what stands in grass is: where a blade of the turf would stand before it one sees the turf itself, whatever turf that is."""
    s.on[s.oy:] = False; cols = [c for c in range(s.on.shape[1]) if s.on[s.oy - 5:s.oy, c].any()]
    if not cols: return s
    x0, x1 = min(cols), max(cols); rng = random.Random(seed * 7 + 1); x = x0 + rng.choice((0, 1))
    while x <= x1:
        rows = np.nonzero(s.on[:, x])[0]; rows = rows[rows >= s.oy - 5]
        if len(rows):
            long = rng.choice((1, 2, 2, 3)) if abs(x - (x0 + x1) / 2) < (x1 - x0) * .30 else rng.choice((1, 1, 2)); last = rows.max()
            for i in range(long): s.on[last - i, x] = False
        x += rng.choice((2, 2, 3))
    return s


def curve(P, u): P, u = np.asarray(P, float), np.asarray(u, float)[:, None]; return (1 - u) ** 2 * P[0] + 2 * u * (1 - u) * P[1] + u * u * P[2]


def blade(p, P, wide, back, rib=True, fat=.42, root=.55, tip=.85, light=.95, edge=.9, dark=.30, gap=.9, fine=5):
    """A leaf along a line that bends, so wide where it is broadest (`fat` of its length out), run together at its `root` and `tip`: the half that looks to the light a tone up, the other a tone down, dark where it comes out of the foot, and a pale rib."""
    u = np.linspace(0, 1, 120); C = curve(P, u); D = np.gradient(C, axis=0); D /= np.linalg.norm(D, axis=1, keepdims=True) + 1e-9; w = np.maximum(wide / 2 * np.where(u < fat, np.clip(u / fat, 0, 1) ** root, np.clip((1 - u) / (1 - fat), 0, 1) ** tip), .42)
    yy, xx = np.mgrid[0:p.H * fine, 0:p.W * fine]; X = (xx + .5) / fine - p.ox; Y = p.oy - (yy + .5) / fine; d = np.full(X.shape, 99.); side, at = np.zeros(X.shape), np.zeros(X.shape)
    for (x, y), (dx, dy), r, v in zip(C, D, w, u): a, b = X - x, Y - y; q = np.hypot(a, b) / r; m = q < d; d[m] = q[m]; side[m] = ((a * -dy + b * dx) / r)[m]; at[m] = v
    on = d < 1; small = lambda A: A.reshape(p.H, fine, p.W, fine); M = small(on).mean((1, 3)) > .46; n = np.maximum(small(on).sum((1, 3)), 1); S = small(side * on).sum((1, 3)) / n; V = small(at * on).sum((1, 3)) / n; k = np.clip(np.round(V * 119).astype(int), 0, 119); lit = S * (D[k, 1] * .62 + D[k, 0] * .78)
    t = 3.1 + back + np.where(lit > .16, light, np.where(lit < -.16, -edge, 0)) + np.clip((V - .55) / .35, 0, 1) - 1.9 * (1 - np.clip((V - dark * .25) / (dark * 1.4), 0, 1)); p.lay(M, np.maximum(t, 1.0), 0, gap)
    for x, y in curve(P, np.linspace(.20, .90, 60)) if rib else ():
        a, b = int(np.floor(p.oy - y)), int(np.floor(p.ox + x))
        if M[a, b]: p.t[a, b] = min(6, 4.7 + back)


def fern(seed=0, pal="fern", tall=1.0):
    """Fronds out of one narrow foot: one stands, with leaflets down both sides; two arch out from it at each side, one over the other, their leaflets hanging, and air between them."""
    p = Plant(); j = lambda k, n: (h(k, n, seed) - 0.5)
    for n, (P, back, under) in enumerate((((( 0, 0), (.1, 10), (.3, 20)), .1, 0), (((-.8, 1), (-2.2, 14.5), (-5.4, 17.4), (-7.8, 12.2)), 0, 3), (((.8, 1), (2.4, 13.5), (5.4, 16.4), (7.8, 11.0)), -.3, 3), (((-.4, 1), (-2.8, 8.4), (-6.2, 9.8), (-9.0, 4.6)), .5, 3), (((.4, 1), (3.0, 7.8), (6.4, 9.2), (9.0, 4.0)), .15, 3))):
        P = [(x + (.9 * j(n, m) if m else 0), y * tall * .95 + (1.8 * j(n, m + 5) if m else 0)) for m, (x, y) in enumerate(P)]; p.leaf(P, 1, back + .9, .8, dark=.20, comb=2.05, under=under, gap=.9)
    return rooted(p.bare().sheet(G[pal]), seed)


TUFTS = [[((-1.2, 0), (-2.0, 15), (-4.0, 21.5), -.3), ((1.4, 0), (2.6, 14), (5.6, 20.0), -.6), ((-2.4, .4), (-5.4, 13.0), (-9.6, 13.6), 0), ((2.6, .4), (5.8, 12.0), (10.0, 12.0), -.4), ((.2, 0), (.6, 11), (1.2, 17.0), .15), ((-1.8, 0), (-4.8, 8.6), (-9.4, 6.4), .45), ((2.0, 0), (4.8, 7.8), (9.2, 5.0), .1), ((-.6, 0), (-1.6, 8.4), (-4.2, 12.6), .5), ((1.0, 0), (2.4, 7.2), (5.0, 10.2), .2)],
         [((.6, 0), (1.6, 15), (3.8, 21.5), -.4), ((-1.6, 0), (-3.2, 14), (-7.0, 18.0), -.1), ((2.4, .4), (5.6, 13.0), (9.8, 14.4), -.5), ((-2.6, .4), (-5.8, 10.8), (-10.2, 10.4), .1), ((-.4, 0), (-.6, 11), (-1.6, 16.4), .2), ((2.2, 0), (5.2, 8.6), (9.6, 7.0), 0), ((-2.0, 0), (-4.6, 6.6), (-8.8, 3.8), .5), ((1.0, 0), (2.2, 8.6), (4.8, 11.8), .3), ((-.6, 0), (-1.8, 6.8), (-4.0, 9.0), .55)],
         [((-.2, 0), (-.2, 16), (-1.4, 22.0), -.35), ((1.8, 0), (3.6, 14), (7.4, 17.4), -.5), ((-2.2, 0), (-4.4, 13.6), (-8.0, 16.4), 0), ((2.6, .4), (6.0, 10.2), (10.2, 9.2), -.35), ((-2.6, .4), (-5.6, 9.2), (-9.8, 7.6), .35), ((.8, 0), (1.6, 10.4), (3.4, 14.8), .2), ((-1.0, 0), (-2.2, 8.8), (-4.8, 11.6), .5), ((2.0, 0), (4.6, 6.6), (8.4, 4.0), .15), ((-.2, 0), (.2, 6.4), (-.6, 10.0), .6)]]


def tuft(seed=0, pal="meadow", tall=1.0, wide=1.0):
    """Long grass: nine blades out of one foot, the long ones behind, those before them lower and bending over to every side, each told from the next down to the ground."""
    p = Plant(); j = lambda k, n: (h(k, n, seed) - .5) * (seed > 2)
    for n, (a, b, c, back) in enumerate(TUFTS[seed % 3]): p.leaf([(a[0] * wide, a[1]), ((b[0] + .8 * j(n, 1)) * wide, b[1] * tall), ((c[0] + 1.6 * j(n, 2)) * wide, (c[1] + 2.0 * j(n, 3)) * tall)], 2, back - .05, 1.1, dark=.22, thin=.60, gap=1.0)
    return rooted(p.bare().sheet(G[pal]), seed)


def low(seed=0, pal="meadow", n=7):
    """A low tussock of the same grass, as broad as it is high."""
    return tuft(seed, pal, .58, .92)


HEART = {  # a broad leaf, pointing up, up and out, out, and down and out: b bright, l light, m its body, d dark, i the line down its middle
    "up": ["..l..", ".blm.", "bliml", "bliml", "bliml", ".lim.", "..i.."],
    "side": [".blll.", "bllllm", "iiiilm", "lmmmmd", ".mmdd."],
    "slant": ["....b", "..bbl", ".bbil", "bbilm", "bilmd", "lmmd.", ".d..."],
    "down": [".mim.", "mlimm", "bliml", "bbiml", ".blm.", "..l.."],
}


LOBES = [[(-1.6, 14.6, 100, 8.4, 7.0, -.3), (5.6, 11.8, 58, 7.6, 6.2, -.5), (-6.2, 9.6, 140, 7.8, 6.4, 0), (1.2, 9.4, 78, 7.6, 6.2, .25), (6.6, 5.8, 18, 7.4, 5.8, -.1), (-5.2, 4.6, 178, 7.2, 5.8, .5), (.8, 4.4, -62, 6.6, 5.8, .45)],
         [(2.0, 14.8, 80, 8.4, 7.0, -.3), (-4.8, 12.8, 122, 7.8, 6.4, -.1), (6.6, 8.8, 36, 7.8, 6.2, -.45), (-1.6, 9.2, 100, 7.4, 6.2, .3), (-6.6, 6.0, 165, 7.4, 5.8, .3), (4.4, 4.4, -8, 7.2, 5.8, .05), (-1.2, 4.0, -112, 6.4, 5.6, .5)],
         [(-.2, 15.4, 92, 8.4, 7.0, -.3), (-6.0, 10.6, 134, 7.6, 6.2, 0), (5.8, 10.8, 50, 7.8, 6.4, -.5), (-.8, 8.8, 96, 7.2, 6.0, .3), (6.4, 4.8, 4, 7.2, 5.8, 0), (-6.2, 4.8, 176, 7.0, 5.6, .5), (.6, 4.2, -84, 6.4, 5.8, .4)],
         [(-3.0, 13.8, 112, 8.0, 6.6, -.2), (3.4, 13.4, 70, 8.0, 6.8, -.45), (-7.0, 8.4, 152, 7.4, 6.0, .1), (7.0, 7.6, 28, 7.6, 6.0, -.3), (.4, 8.8, 88, 7.2, 6.0, .3), (-4.4, 3.8, -166, 7.0, 5.6, .5), (3.6, 3.8, -24, 7.0, 5.6, .15)]]


def broad(seed=0, pal="rush"):
    """Broad leaves like hearts, each whole, with a pale rib, on short stalks: those behind stand, those before lie over each other down to the ground."""
    p = Plant()
    for x, y, a, l, w, back in LOBES[seed % 4]:
        a = np.radians(a); dx, dy = np.cos(a), np.sin(a); A, Z = (x - dx * l * .46, y - dy * l * .46 * .9), (x + dx * l * .54, y + dy * l * .54 * .9 - .9); p.leaf([(A[0] * .2, .4), (A[0] * .6, A[1] * .6), A], 1, -.6, 0, dark=.2)
        blade(p, (A, ((A[0] + Z[0]) / 2, (A[1] + Z[1]) / 2 + 1.1), Z), w, back, fat=.36, root=.42, tip=.72, dark=.10, light=.8, edge=.8)
    return rooted(p.bare().sheet(G[pal]), seed)


def dock(k=0, tones=None, rust=None):
    """Great dock: leaves as long as an arm that stand up out of one foot and bend over, a pale rib down each; in two of the four a rusty spike of seed."""
    p = Plant(); flip = -1 if k % 2 else 1
    sets = [[((-.6, 0), (-1.4, 15), (-4.6, 20.5), -.2), ((.8, 0), (2.2, 13), (6.0, 18.5), -.6), ((-1.0, 0), (-4.4, 13.5), (-10.4, 10.0), .1), ((1.0, 0), (4.8, 12), (10.4, 8.4), -.4), ((0, 0), (.2, 9), (.9, 13.6), .5), ((-.6, 0), (-3.4, 7.2), (-8.6, 3.0), .6), ((.8, 0), (3.6, 6.4), (8.6, 2.2), .2)],
            [((.2, 0), (.8, 15), (1.6, 21.5), -.3), ((-.8, 0), (-3.0, 15), (-7.8, 16.0), 0), ((1.0, 0), (4.4, 14), (9.8, 12.4), -.5), ((-1.0, 0), (-4.2, 9.5), (-10.0, 5.2), .5), ((1.0, 0), (4.0, 8.0), (9.2, 3.6), .1), ((-.2, 0), (-.8, 7.4), (-2.2, 12.0), .6)]][k // 2]
    if k in (1, 2):
        x = 2.0 if k == 1 else -2.0; p.leaf([(0, 0), (x * .6, 14), (x, 25)], 1, 0, .2, pal=1, dark=.1)
        for n in range(15):
            w, c0 = 0 if n < 2 else 1, p.ox + int(round(x * (1 - .01 * n)))
            for c in range(-w, w + 1):
                if w and abs(c) == 1 and (n + (c > 0)) % 4 == 0: continue
                at = p.oy - 26 + n, c0 + c; p.on[at] = True; p.pal[at] = 1; p.t[at] = np.clip(3.9 - .10 * n + (.9 if c < 0 else -1 if c > 0 else 0) - (n % 3 == 1) * .9, 0, 6)
    for P0, P1, P2, back in sets:
        P = [(x * flip, y) for x, y in (P0, P1, P2)]; p.leaf(P, 3, back - .1, .9, dark=.34, thin=.80, gap=.3)
        for x, y in curve(P, np.linspace(.18, .86, 40)): p.t[int(np.floor(p.oy - y)), int(np.floor(p.ox + x))] = min(6, 4.6 + back)
    return rooted(p.bare().sheet(G["rush"] if tones is None else tones, RUST if rust is None else rust), k)


DAISIES = [([(-3.4, 19.4), (2.6, 21.6), (6.0, 16.6)], [((-.6, 0), (-2.4, 9.6), (-6.4, 12.6), -.3), ((.8, 0), (3.2, 9.4), (7.4, 11.2), -.55), ((.1, 0), (.4, 8), (.8, 13.0), -.1), ((-1.0, 0), (-4.4, 7.4), (-9.0, 6.0), .3), ((1.0, 0), (4.6, 6.6), (9.0, 4.8), -.1), ((-.4, 0), (-2.0, 5.0), (-4.8, 3.4), .6), ((.6, 0), (2.2, 4.6), (4.6, 2.6), .3)]),
           ([(-5.0, 17.4), (.6, 21.0), (5.4, 18.0)], [((.3, 0), (1.2, 9.4), (2.8, 13.6), -.35), ((-.8, 0), (-3.4, 9.0), (-7.4, 10.6), -.1), ((1.0, 0), (4.4, 8.0), (8.8, 8.6), -.5), ((-.4, 0), (-1.4, 7.4), (-2.8, 11.0), .2), ((-1.0, 0), (-4.6, 5.6), (-9.0, 3.6), .5), ((1.0, 0), (4.2, 5.0), (8.4, 2.8), .05), ((0, 0), (.6, 4.8), (1.4, 7.4), .5)]),
           ([(-4.2, 20.6), (2.0, 18.6), (6.4, 20.0)], [((-.2, 0), (-.8, 9.6), (-2.4, 13.4), -.3), ((.9, 0), (3.6, 9.4), (7.6, 12.0), -.5), ((-.9, 0), (-4.0, 8.4), (-8.2, 9.6), 0), ((.4, 0), (1.4, 7.2), (3.0, 10.4), .15), ((1.0, 0), (4.6, 5.8), (9.0, 4.4), -.05), ((-1.0, 0), (-4.0, 5.0), (-8.4, 3.0), .55), ((-.1, 0), (-.6, 4.8), (-1.0, 7.6), .5)])]


def daisies(k=0, pal="meadow"):
    """Three little white flowers on thin stalks over leaves like the dock's, in small."""
    p = Plant(); at, leaves = DAISIES[k]; at = sorted(at, key=lambda q: -q[1])
    for x, y in at: p.leaf([(x * .16, 0), (x * .55, y * .62), (x, y - 1)], 1, -.1, .3, dark=.1)
    for a, b, c, back in leaves: blade(p, (a, b, c), 3.3, back)
    for x, y in at: p.stamp([".ww.", "wwyw", "swws", ".s.."], x, y, {"w": 5, "s": 3, "y": 6}, 1)
    return rooted(p.bare().sheet(G[pal], BELL), k)


SPRIG = {  # one leaf of a bush: where it points
    "u": [".b.", "bbl", "blm", ".m."], "ul": [".b..", "bblm", ".lmm"], "ur": ["..b.", "bllm", "lmm."], "l": [".bb.", "bblm", ".mm."], "r": [".bl.", "bllm", ".mm."], "f": [".bb.", "bblm", "blmm", ".mm."],
}


def bush(seed=0, pal="leaf", fruit=False, bloom=None, wide=1.0):
    """
    A bush, a tile across: a ball of small leaves, each a whole little shape with its with its light on top and a step of shade round it, never a dark line (the owner: "a little less internal contrast"), laid as the seeds of a sunflower are, so that they never fall into rows; those of its edge point out of it.
    """
    p = Plant(44, 44, 8); cx, cy = 0.0, 8.6; ball = ((p.X / (7.0 * wide)) ** 2 + ((p.Y - cy) / 7.2) ** 2 < 1) | ((np.abs(p.X) < 3.8) & (p.Y > 0.4) & (p.Y < 5)); p.lay(ball, np.where(p.Y < 3, 1.0, 1.8).astype(np.float32)); leaves = []
    for k in range(20):
        r = 7.6 * np.sqrt((k + 0.55) / 20); a = k * 2.39996 + 6.28 * h(1, 2, seed); x, y = r * np.cos(a) * wide, r * np.sin(a) * 0.98; leaves.append((x + 0.7 * (h(k, 1, seed) - 0.5), y + cy + 0.7 * (h(k, 2, seed) - 0.5), r))
    for k, (x, y, r) in enumerate(sorted(leaves, key=lambda q: -q[2])):
        if y < 1.2: continue
        d = np.degrees(np.arctan2(y - cy, x)) % 360; name = "f" if r < 3.4 else "u" if 65 < d < 115 else "ur" if 25 < d <= 65 else "ul" if 115 <= d < 155 else "l" if 155 <= d < 235 else "r" if d <= 25 or d > 305 else "f"; rows = SPRIG[name]
        light = 0.09 * (y - cy) - 0.07 * x + 0.4 * (h(k, 5, seed) - 0.5) - 0.9 * smooth(5.5, 2.5, y) if y < 5.5 else 0.09 * (y - cy) - 0.07 * x + 0.4 * (h(k, 5, seed) - 0.5); M, T = np.zeros_like(p.on), np.zeros_like(p.t); a0, b0 = int(round(p.oy - y - len(rows) / 2)), int(round(p.ox + x - len(rows[0]) / 2))
        for b, row in enumerate(rows):
            for a, c in enumerate(row):
                if c != ".": M[a0 + b, b0 + a] = True; T[a0 + b, b0 + a] = min(5.0, dict(b=4.75, l=3.85, m=2.95)[c] + light)
        p.lay(M & (p.Y > 0.4 + 0.5 * (np.abs(p.X) > 3.8)), T, 0, 1.8, True)
    spots = [(-3.4, 12.6), (2.4, 13.4), (-5.4, 8.2), (5.0, 9.0), (0.0, 9.4), (-2.4, 4.8), (3.0, 4.8)]
    for k, (x, y) in enumerate(spots):
        x, y = x * wide + 1.6 * (h(k, 40, seed) - 0.5), y + 1.6 * (h(k, 41, seed) - 0.5)
        if fruit and k != 3 + seed % 3: p.stamp(["cb.", "bab", ".ba"] if k % 2 else ["cb", "ba"], x, y, dict(a=1.8, b=3.0, c=4.6), 1)
        if bloom is not None and k != 2 + seed % 4: p.stamp([".a.", "aeb", ".b."] if k % 3 else [".aa.", "aeeb", ".bb."], x, y, dict(a=5.0, b=3.4, e=3.0), 1, 2)
    return p.rim().sheet(G[pal], BERRY if fruit else bloom if bloom is not None else G[pal], SUN)


def agave(seed=0, stalk=False, pal="agave"):
    """Thick pointed leaves out of one heart, a pale edge along each and dark between them."""
    p = Plant(); j = lambda k, n: (h(k, n, seed) - 0.5)
    for k, (x, y, back) in enumerate(((-3.2, 15, -0.7), (3.8, 14.5, -0.8), (-6.2, 11.2, -0.1), (6.6, 10.6, -0.2), (0.2, 17, 0.15))): p.leaf([(x * 0.16, 1), (x * 0.40, y * 0.5), (x + 0.9 * j(k, 1), y + 1.6 * j(k, 2))], 3, back, 1.1, dark=0.24, thin=0.52)
    if stalk:
        p.leaf([(0.5, 6), (0.7, 15), (0.5, 27)], 1, 0.3, 0.4, dark=0.1)
        for (x, y) in ((-2.6, 20.5), (3.4, 22.5), (-2.4, 25.5), (3.0, 27.5), (0.4, 30.5)): p.stamp([".cb", "cbb", "bba"], x, y, dict(a=2.0, b=3.2, c=5.0), 1)
    for k, (x, y, back) in enumerate(((-7.0, 6.2, 0.2), (7.2, 5.6, 0.1), (-4.2, 1.6, 0.4), (4.6, 1.2, 0.3))): p.leaf([(x * 0.12, 5.6), (x * 0.52, 5.6), (x + 0.7 * j(k, 3), y + 1.0 * j(k, 4))], 3, back, 1.1, dark=0.20, thin=0.48)
    return p.rim().sheet(G[pal], SUN)


def fan(seed=0, pal="palm", tall=1.0):
    """A dwarf palm: a crown of narrow leaves that hook over and hang, air between them, on a short shaggy trunk."""
    p = Plant(44, 48, 8); j = lambda k, n: (h(k, n, seed) - 0.5); top = 12.0 * tall; M = (np.abs(p.X) < 1.9 + 0.8 * (p.Y < 2)) & (p.Y > 0) & (p.Y < top); p.lay(M, 3.0 - 0.75 * p.X + 1.2 * ((p.yy * 2 + p.xx) % 4 == 0) - 1.8 * smooth(top - 5, top, p.Y), 1)
    for k, (P, back) in enumerate((((-1.0, 4, -3.0, 7.4, -5.6, 7.0), -0.6), ((1.2, 4, 3.4, 7.2, 6.0, 6.6), -0.7), ((0, 4, 0.4, 7, 0.6, 9.4), -0.1), ((-3.4, 5.0, -7.6, 5.0, -8.6, 0.0), 0.2), ((3.6, 4.8, 7.8, 4.6, 8.6, -0.6), 0.1), ((-2.4, 3.2, -6.0, 2.0, -6.4, -4.6), 0.5), ((2.6, 3.0, 6.0, 1.8, 6.6, -5.0), 0.4), ((-0.8, 1.8, -2.4, 0.4, -2.8, -4.4), 0.6), ((1.0, 1.6, 2.8, 0.2, 3.2, -4.8), 0.5))):
        p.leaf([(0, top)] + [(P[m] + 0.9 * j(k, m), top + P[m + 1] + 1.0 * j(k, m + 3)) for m in (0, 2, 4)], 2, back, 1.2, dark=0.14, thin=0.76)
    return p.rim().sheet(G[pal], CAT)


def reeds(seed=0, tall=1.0, pal="brook", heads=3):
    """Reeds, a tile across and nearly two high: brown heads on bare stalks, well apart, out of a clump of blades that fan and let their tips fall."""
    p = Plant(40, 56, 8); j = lambda k, n: (h(k, n, seed) - 0.5)
    for k, (x, y) in enumerate(((-5, 16.5), (5, 19), (0, 23.5))[-heads:]):
        y = round((y + 2.4 * j(k, 7)) * tall); p.leaf([(x * 0.3, 0), (x * 0.8 + 0.5, y * 0.5), (x + 0.5, y)], 1, 0.6, 0.2, dark=0.3)
        # Its head: as thick as three pixels, round at both ends, light down its left; over it the dry tip of the stalk.
        for i in range(-1, 11):
            for c in (-1, 0, 1):
                if c and (i < 0 or i > 7 or i == 0 and c < 0 or i == 7 and c > 0): continue
                a, b = p.oy - y - i, p.ox + x + c; p.on[a, b] = True; p.t[a, b] = 4.8 if i > 8 else 2.0 if i < 0 else {-1: 4.2, 0: 3.3, 1: 1.9}[c] + (0.8 if i > 4 else 0); p.pal[a, b] = 0 if i < 0 else 1
    for k, (x, high, hx, hy) in enumerate(((-3.0, 14.5, -2.2, -1.6), (3.2, 13.5, 2.4, -1.8), (-5.4, 9.6, -1.8, -2.6), (5.6, 9.0, 1.8, -2.8), (0.4, 11.5, 1.4, -1.0), (-4.8, 4.6, -2.4, -2.0), (5.0, 4.2, 2.4, -2.0))): p.leaf([(x * 0.35, 0), (x * 0.5, high * 0.6), (x, high + 0.4), (x + hx, high + hy)], 2, 0.2 - 0.5 * (k == 4), 1.3, dark=0.26, thin=0.66)
    return rooted(p.bare().sheet(G[pal], CAT), seed)


# Every design that goes into the game (export_plants.py), kind by kind.
KINDS = {
    "Fern": [("whole", lambda: fern(0)), ("turned", lambda: fern(1)), ("low", lambda: fern(2, tall=0.84)), ("deep", lambda: fern(3, "brook")), ("tall", lambda: fern(4, "brook", 1.10))],
    "TallGrass": [("tall", lambda: tuft(0)), ("turned", lambda: tuft(1)), ("loose", lambda: tuft(2)), ("low", lambda: low(4)), ("low, turned", lambda: low(3))],
    "DryGrass": [("tall", lambda: tuft(0, "straw")), ("low", lambda: low(4, "straw")), ("turned", lambda: tuft(1, "straw", 0.94)), ("low, turned", lambda: low(3, "straw"))],
    "Broadleaf": [(n, lambda k=k: broad(k)) for k, n in enumerate(("whole", "turned", "high", "broad"))],
    "LongLeaf": [("whole", lambda: dock(0)), ("in seed", lambda: dock(1)), ("loose", lambda: dock(3))],
    "Daisies": [(n, lambda k=k: daisies(k)) for k, n in enumerate(("whole", "turned", "high"))],
    "Bush": [("green", lambda: bush(0)), ("turned", lambda: bush(1)), ("deep", lambda: bush(2, "deep")), ("broad", lambda: bush(3, "deep", wide=1.08)), ("in berry", lambda: bush(4, "leaf", fruit=True)), ("in berry, deep", lambda: bush(5, "deep", fruit=True)),
             ("in rose", lambda: bush(6, "leaf", bloom=ROSE)), ("in rose, deep", lambda: bush(7, "deep", bloom=ROSE)), ("in may", lambda: bush(8, "deep", bloom=WHITE)), ("in may, turned", lambda: bush(9, "leaf", bloom=WHITE)), ("gold", lambda: bush(10, "gold")), ("gold, turned", lambda: bush(11, "gold"))],
    "Reeds": [("whole", lambda: reeds(0)), ("two heads", lambda: reeds(1, 0.92, heads=2)), ("turned", lambda: reeds(3, 0.96))],
    "Agave": [("whole", lambda: agave(0)), ("turned", lambda: agave(1)), ("small", lambda: agave(3)), ("in flower", lambda: agave(2, stalk=True))],
    "DwarfPalm": [("whole", lambda: fan(0)), ("low", lambda: fan(1, tall=0.8)), ("turned", lambda: fan(2, tall=0.92))],
}
_made = {}


def of(kind, k):
    if (kind, k) not in _made: _made[kind, k] = KINDS[kind][k][1]()
    return _made[kind, k]


def put(im, s, x, y, tone=(0.60, 0.70, 0.66)):
    """A plant down on the ground with its foot at a place, and the shade under it."""
    X, Y = int(round(x)) - s.ox, int(round(y)) - s.oy; H, W = s.on.shape; a, b, c, d = max(0, -X), max(0, -Y), min(W, im.shape[1] - X), min(H, im.shape[0] - Y); q = im[Y + b:Y + d, X + a:X + c]
    m = s.cast[b:d, a:c]; q[m] = q[m] * np.asarray(tone); m = getattr(s, "deep", np.zeros_like(s.on))[b:d, a:c]; q[m] = q[m] * 0.78; m = s.on[b:d, a:c]; q[m] = s.rgb[b:d, a:c][m]


def board(path, times=5):
    """All of them on the game's grass and on sand, a tile and three quarters apart, with lines at the tiles' edges along the foot; the tree and the explorer beside them."""
    from wonderkit import LOOKS, REPO, Image, figure
    import calm
    g = np.asarray(Image.open(os.path.join(REPO, "build", "shots", "stages", "forest", "ground.png")).convert("RGB")).astype(np.float32); W, H = 368, 212; im = np.tile(g[100:260, 100:330], (3, 4, 1))[:H, :W].copy()
    im[164:] = np.tile(np.array([222, 182, 128], np.float32), (H - 164, W, 1)) * (1 + 0.05 * (field(*np.meshgrid(np.arange(W) * 1.0, np.arange(H - 164) * 2.0), 6, 3)[..., None] - 0.5))
    rgb, on, patch, ox, oy = calm.jungle_trees()[1]; t = calm.picture_of(rgb, on, ox, oy); t.cast = np.zeros_like(on); f = figure(LOOKS[1], "front", None, None); f.cast = np.zeros_like(f.on); put(im, t, 334, 148); put(im, f, 284, 131)
    for y, row in zip((44, 86, 134, 204), (("Fern", "TallGrass"), ("Bush",), ("Broadleaf", "DryGrass"), ("Reeds", "Agave", "DwarfPalm"))):
        k = 0
        for n in row:
            for i in range(len(KINDS[n])):
                x = 20 + 28 * k; put(im, of(n, i), x, y - 3); k += 1
                for e in (x - 8, x + 8): im[y:y + 2, e] *= 0.35                                            # the edges of its tile
    for k, (n, i) in enumerate((('Fern', 0), ('Bush', 4), ('TallGrass', 0), ('Bush', 6), ('Broadleaf', 0))):  # five side by side, a tile each
        x = 293 + 16 * k; put(im, of(n, i), x, 41)
        for e in (x - 8, x + 8): im[44:46, min(e, W - 1)] *= 0.35 if e == x - 8 or k == 4 else 1
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * times, H * times), 0).save(path)


if __name__ == "__main__": board(sys.argv[1])
