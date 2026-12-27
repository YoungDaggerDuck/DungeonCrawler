# Where two lands run into each other (the plan's second step, 27 December 2026; the plan: "Soft borders. Where two lands meet they are strewn among each other for 20 to 60 tiles", and "Borderlands: six kinds of border have things of their own").
# The first border is the one the game has: Mossdeep's loam and moss, the Cinderways' ash and basalt. Today one ends at a line and the other begins.
#
# One stretch of cave on the game's own ground (stages/border.layers, from stage_maps.py): moss at its head, ash at its foot, and some twenty tiles between. In each of the looks the two lie strewn in each other, and between them the ground is
# neither: loam the heat has been at, dark and brown. What is different is what the middle has of its own:
#
#   1  strewn        nothing: each land's own things, thinning out into the other
#   2  warm springs  water from under the ash comes up through the moss: pools blue in the middle and gold and rust at the rim, a pale crust round them, steam; moss and ferns gone to gold
#   3  the burnt wood  a wood stood here and the fire took it: black trunks with a glow in their cracks, seams of ember in the ground, and the moss coming back over all of it
#
#   python3 -I tools/mockups/stage_maps.py border && tools/check.sh --plain StageShots.StagesInLayers && python3 -I tools/mockups/borderland.py out-folder [look ...]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import basalt as C  # noqa: E402
import burnt as W  # noqa: E402
import garden as G  # noqa: E402
import grounds as N  # noqa: E402
import sinter as S  # noqa: E402
import lively as V  # noqa: E402

F = np.float32
SCORCH = ramp("#2b2325", "#382d2d", "#463836", "#54453f", "#64534b", "#77665b")
GOLD_LEAF = ramp("#3a2420", "#6e3a22", "#a65f26", "#d8942f", "#f3c44c", "#ffe88e")
RUST_LEAF = ramp("#34201f", "#5e2c22", "#933f24", "#c8602a", "#ea8f3e", "#ffc673")
CRUST = ramp("#6d5f58", "#8c7c70", "#aa9a8a", "#c6b7a4", "#dfd3bf", "#f3ebd9")
# a warm spring from its rim to its middle: the pale crust under a hand of water, rust, orange, gold, green, and then the blue one cannot see the bottom of
SPRING = ramp("#e8d6b4", "#8e4128", "#bd6630", "#d99a46", "#cfc06a", "#86b277", "#3ea18f", "#218799", "#186b92", "#134f7b", "#0f3960")
MOSS_ = ramp("#1f3423", "#2f4c2b", "#466a33", "#648a3c", "#8bae4a")
EMBER = ramp("#5a1a1e", "#a8321f", "#e8641f", "#ffa632", "#ffe07a", "#fff6cc")
CHAR = ramp("#17131a", "#241d22", "#33292c", "#453836", "#5c4b45", "#7a665b")
BASALT = ramp("#2a2830", "#393640", "#4a4652", "#5e5a68", "#777384", "#9490a2")


def recoloured(s, to, keep=None):
    """A picture of the game's own in another land's tones: each of its tones to one as light, in a few steps. `keep(r, g, b)` says which pixels stay as they are."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; c = s.rgb.astype(F); l = c @ np.array([0.30, 0.59, 0.11], F); on = s.on
    if not on.any(): return o
    a, b = np.percentile(l[on], 3), np.percentile(l[on], 97); t = np.clip((l - a) / max(1, b - a), 0, 1) * (len(to) - 1); o.rgb[:] = tones(to, t)
    if keep is not None: q = keep(c[..., 0], c[..., 1], c[..., 2]); o.rgb[q] = s.rgb[q]
    return o


def around(blobs, tw, th):
    m = np.zeros((th, tw), bool); yy, xx = np.mgrid[0:th, 0:tw]
    for (x, y, rx, ry) in blobs: m |= ((xx + 0.5 - x) / rx) ** 2 + ((yy + 0.5 - y) / ry) ** 2 < 1
    return m


class Border(Place):
    def __init__(self, look):
        super().__init__("border"); self.look = look; X, Y = self.xx.astype(F), self.yy.astype(F); self.X, self.Y = X, Y; img = self.img; tw, th = self.tw, self.th; g = np.array([list(r) for r in self.map]); self.g = g
        self.floor_t = np.isin(g, list("jh")); rock = self.area(self.at_("kb")); self.wall = rock | shifted(rock, 0, -8); self.stone[:] = True; self.floor = ~self.wall; self.rays[:] = 0; self.day[:] = 0
        self.items = [i for i in self.items]; self.warm = []; self.puffs = []; self.anim = []; self.bath = []; self.moths = []
        self.meeting()
        if look > 1: self.scorch()
        if look == 1: self.causeway()
        if look == 2: self.springs()
        if look == 3: self.burnt()
        self.small()

    # ---- the ground between

    def sheet_of(self, letter, size=3):
        """A ground of the game's own as far as one likes: a square of it that nothing lies on, laid side by side."""
        g, th, tw = self.g, self.th, self.tw; bare = (g == letter) & ~np.array([[any(abs(i[3] // 16 - x) < 1 and abs((i[4] - 4) // 16 - y) < 1 for i in self.items) for x in range(tw)] for y in range(th)])
        for n in range(size, 0, -1):
            at = [(y, x) for y in range(1, th - n - 1) for x in range(1, tw - n - 1) if (g[y - 1:y + n + 1, x - 1:x + n + 1] == letter).all() and bare[y:y + n, x:x + n].all()] or [(y, x) for y in range(th - n) for x in range(tw - n) if (g[y:y + n, x:x + n] == letter).all() and bare[y:y + n, x:x + n].all()]
            if at: y, x = at[len(at) // 2]; t = self.img[y * 16:(y + n) * 16, x * 16:(x + n) * 16].copy(); k = n * 16; return np.tile(t, (self.H // k + 2, self.W // k + 2, 1))[: self.H, : self.W]
        raise ValueError(letter)

    def rounded(self, tiles, sigma=4.6, sway=(5.0, 3.0), seed=330):
        """How far each pixel lies inside a set of tiles. One can count the tiles by it (the owner: "some randomness and curves but needs closer to tiles"): their corners are rounded, and the edge is a little restless between them."""
        big = cv2.GaussianBlur(np.repeat(np.repeat(tiles, 16, 0), 16, 1).astype(F), (0, 0), sigma); on = (big > 0.50).astype(np.uint8); D = cv2.distanceTransform(on, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - on, cv2.DIST_L2, 5); return D + sway[0] * (field(self.X, self.Y, 17, seed) - 0.5) + sway[1] * (field(self.X, self.Y, 6, seed + 1) - 0.5)

    def meeting(self):
        """Loam and ash side by side: the edge round and wandering, the loam burnt brown for a hand's breadth before it, a little of the ash blown over that."""
        moss, ash = self.g == "j", self.g == "h"; far = lambda m: cv2.distanceTransform((~m).astype(np.uint8), cv2.DIST_L2, 5); whose = np.where(self.floor_t, ash, far(ash) < far(moss)); D = self.rounded(whose, seed=420); L, A = N.loam(self.X, self.Y), N.ash(self.X, self.Y); fl = self.floor; self.ash_d = D
        shade = np.clip(self.img.mean(2) / np.maximum(1, self.plain.mean(2)), 0.45, 1.0)                                          # the shade the walls throw is the game's own
        self.img[fl] = np.where((D > 0)[..., None], A, L)[fl]; n = 3.4 + 4.0 * (field(self.X, self.Y, 12, 421) - 0.4); burnt = fl & (D <= 0) & (D > -n); l = L.mean(2); t = 2.0 + (l - np.median(l)) / 7.0 - 1.0 * (D > -1.6); self.img[burnt] = tones(SCORCH, t)[burnt]
        half = fl & (D <= -n) & (D > -n - 4.0) & (specks(self.xx, self.yy, 422) < 0.5 + (D + n + 4.0) / 16.0); self.img[half] = (self.img * 0.5 + tones(SCORCH, t + 0.6) * 0.5)[half]; e = fl & (D > 0) & (D < 1.4); self.img[e] = np.minimum(255, self.img[e] * 1.12)
        # and patches in them, a few tiles at a time, where they make sense: moss by the damp walls and the glowcaps, crust where the ash lies on what was hot, cinders by the walls
        inner = lambda m: m & (far(~m) > 1.4); ty, tx = np.mgrid[0:self.th, 0:self.tw]; caps = np.full((self.th, self.tw), 99.0)
        for (line, _, s, X, Y, shines, _, _) in self.items:
            if shines: caps = np.minimum(caps, np.hypot(tx - X // 16, ty - (Y - 4) // 16))
        self.moss_t = V.whole(inner(moss) & (caps < 2.6 + 1.6 * (field(tx * 1.0, ty * 1.0, 3.0, 425) - 0.5) * 2), 1) | N.blobs(self.tw, self.th, 431, 8, 0.50, 1.1, 1.9, inner(moss)); self.img = N.laid(self.img, self.moss_t, N.moss, self.X, self.Y, 432, fl); taken = cv2.dilate(self.moss_t.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
        for (what, on_, seed, every, share, a, b) in ((N.peat, moss, 441, 8, 0.45, 1.0, 1.5), (N.crust, ash, 451, 8, 0.80, 1.2, 2.0), (N.cinders, ash, 461, 7, 0.50, 1.0, 1.5)):
            T = N.blobs(self.tw, self.th, seed, every, share, a, b, inner(on_) & ~taken); taken |= cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; self.img = N.laid(self.img, T, what, self.X, self.Y, seed, fl)
        self.img[fl] *= shade[..., None][fl]

    def scorch(self):
        """Loam the heat has been at, wherever one land's ground lies near the other's: dark and brown, in patches, its texture the game's own stone's."""
        g, th, tw = self.g, self.th, self.tw; ty, tx = np.mgrid[0:th, 0:tw]
        moss, ash = np.isin(g, list("j")), np.isin(g, list("h")); near = lambda m: cv2.distanceTransform((~m).astype(np.uint8), cv2.DIST_L2, 5)
        d = np.where(moss, near(ash), near(moss)); n = field(tx * 1.0 + 20, ty * 1.0 + 20, 4.0, 331) - 0.5; belt = np.clip(1 - np.abs(ty - 25) / 15.0, 0, 1)
        s = V.whole((d < 1.2 + 3.2 * belt * (0.62 + 1.7 * n)) & (self.floor_t) & (belt > 0.06), 2) | ((d < 1.6) & self.floor_t & (n > -0.12)); self.scorch_t = s & self.floor_t
        spread = cv2.dilate(self.scorch_t.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; spread = self.scorch_t | (spread & ~self.floor_t)              # under the foot of a wall it goes on
        D = self.rounded(spread); q = (D > 0) & self.floor; self.scorch_d = D
        c = N.handfuls(N.clods(self.X, self.Y, SCORCH, 335, 10.0, 2.4, 0.9, 1.1, 0.9, 0.44, 0.7, 3.0), self.X, self.Y, 336, 30, 0.6, SCORCH)
        self.img[q] = c[q]; e = (D > -1.4) & (D <= 0) & self.floor; self.img[e] *= 0.80; e = q & (D < 1.3); self.img[e] = self.img[e] * 0.86                     # the edge of a ground: its own dark, and the lip of what lies over it
        self.shade_walls(); self.mossed()

    def mossed(self):
        """Basalt near the moss has moss on it: cushions along the edge of its top and hanging a little way down its face; fewer the farther off."""
        X, Y = self.X, self.Y; b = self.area(self.at_("b") - getattr(self, "column_t", set())); top = shifted(b, 0, -8) & ~shifted(self.area(self.at_("jh")), 0, 0); ty, tx = np.mgrid[0:self.th, 0:self.tw]; d = cv2.distanceTransform((~np.isin(self.g, list("jk"))).astype(np.uint8), cv2.DIST_L2, 5)
        near = cv2.resize(np.clip(1.15 - d / 6.5, 0, 1).astype(F), (self.W, self.H), interpolation=cv2.INTER_LINEAR); lum = self.img.mean(2); seen = self.wall & (lum > 26) & (shifted(b, 0, -8) | b); n = field(X, Y * 1.2, 7, 401) * 0.6 + field(X, Y, 3.2, 402) * 0.4
        m = seen & (n > 0.80 - 0.40 * near) & (near > 0.05); t = 1.6 + 3.2 * (field(X, Y, 3.0, 403) - 0.5) + 1.2 * (~shifted(m, 1, 1) & m) - 1.3 * (m & ~shifted(m, -1, -1)); self.img[m] = tones(MOSS_, np.clip(t, 0, 4))[m]; e = ~m & shifted(m, 0, 1) & seen; self.img[e] *= 0.62

    def shade_walls(self):
        up = shifted(self.area(self.at_("kb")), 0, 6) & self.floor; self.img[up] *= np.array([0.84, 0.84, 0.88], F)

    # ---- 1: strewn

    def cushions(self, m, seed):
        """Moss that has crept over other ground: cushions, lit from the upper left, a dark line of shade at their foot."""
        t = 1.9 + 3.0 * (field(self.X, self.Y, 4.6, seed) - 0.5) + 0.9 * (m & ~shifted(m, 1, 1)) - 1.2 * (m & ~shifted(m, -1, -1)); self.img[m] = tones(MOSS_, np.clip(t, 0, 4))[m]; e = ~m & shifted(m, 0, 1) & self.floor; self.img[e] *= 0.62

    def beast(self, which, burnt, yaw, x, y, what="stand"):
        """One of the backs, as it is in the game."""
        import mossback as M
        rgb, on, lit = M.looked(which, yaw, what, burnt); w, h_, foot, mid = M.CANVAS; s = Sheet(w, h_, mid, foot); s.rgb[:], s.on[:] = rgb, on; g = Sheet(w, h_, mid, foot); g.rgb[:], g.on[:] = rgb, on & lit; self.put(s, x / 16, y / 16, glow=g)

    def causeway(self):
        """
        Where the fire once ran up under the moss and cooled slowly: basalt in six-sided columns. They are the rock there (a block of its own, four columns to a tile), they stand about in stands on their own tiles, and where they broke off level they are the ground. Green toward the moss, bare in the middle, dusted with ash and still aglow low down toward the fire.
        """
        X, Y, th, tw = self.X, self.Y, self.th, self.tw; g = self.g; ty, tx = np.mgrid[0:th, 0:tw]; n = field(tx * 1.0 + 20, ty * 1.0 + 20, 5.0, 411) - 0.5; m = field(tx * 1.0 + 20, ty * 1.0 + 20, 3.0, 412) - 0.5
        damp = lambda x, y: float(np.clip((27.5 - y) / 13.0 + 0.5 * (field(np.float32(x * 16), np.float32(y * 16), 70, 413) - 0.5), 0, 0.82)); heat = lambda x, y: float(np.clip((y - 18.0) / 8.0, 0, 1)); dust = lambda x, y: float(np.clip((y - 23.5) / 12.0, 0, 0.8))
        far = np.abs(ty - 25.0) - 9.0 - 16.0 * n; rock = np.isin(g, list("kb")); col = rock & (far < 0); self.column_t = {(x, y) for y, x in zip(*np.nonzero(cv2.dilate(col.astype(np.uint8), np.ones((3, 1), np.uint8)) > 0))}
        # the stands, by the tile their middle foot is on, how many tiles they take, and what they are
        stands = [(4, 17, 3.2, 42, 0.9, 0.40, 13.5, 25.0), (1, 7, 2.0, 26, 0.9, 0.30, 19.0, 21.0), (2, 4, 1.7, 18, 0.0, 0.75, 7.5, 22.5), (3, 3, 1.4, 14, 0.0, 0.0, 11.5, 32.0), (6, 5, 1.7, 22, 0.9, 0.0, 10.6, 37.4), (7, 3, 1.4, 12, 0.0, 1.0, 10.5, 19.0), (8, 5, 1.8, 20, 0.0, 0.8, 9.0, 11.6)]
        near = cv2.distanceTransform((~col).astype(np.uint8), cv2.DIST_L2, 5)
        for (_, _, wide, _, _, _, x, y) in stands: near = np.minimum(near, np.hypot(tx + 0.5 - x, ty + 1.0 - y) - wide * 0.5)
        pave = V.whole(self.floor_t & (near < 2.3 + 5.0 * m) & (far < 1.5), 2); self.pave = pave
        rgb, on, lit = C.floor(pave, damp=lambda x, y: 0.9 * damp(x, y), heat=heat, dust=dust, seed=1); q = on & self.floor; self.img[q] = rgb[q]; self.hot = np.where(q, lit, 0.0); e = ~q & shifted(q, 0, 1) & self.floor; self.img[e] *= 0.84
        rgb, on, lit = C.wall(col, self.floor_t, damp=damp, heat=heat, seed=1); self.img[on] = rgb[on]; self.hot[on] = lit[on]; self.wall |= on; self.floor &= ~on; self.stone[:] = True
        foot = shifted(on, 0, 1) & ~on & self.floor; self.img[foot] *= 0.70; foot = shifted(on, 0, 3) & ~on & self.floor & ~foot; self.img[foot] *= 0.86                       # the ground at its foot is in its shade
        self.mossed(); own, self.items = self.items, []; self.stands = []
        for (seed, n_, wide, tall, hot, moss, x, y) in stands:
            s = C.stand(seed, n_, wide, tall=tall, hot=hot, moss=moss); self.put(s, x, y, glow=W.shining(s)); self.stands.append((x * 16, y * 16 - 10, s.on.shape[1] / 2 - 4, 20)); hot and self.light(x * 16, y * 16 - 4, 2.6 + 0.12 * n_, (1.0, 0.46, 0.18), 0.55 + 0.03 * n_, 0.10)
        ys, xs = np.nonzero((self.hot > 0) & (np.roll(self.hot, 1, 0) <= 0)); step = max(1, len(ys) // 30)
        for k in range(0, len(ys), step): self.light(xs[k], ys[k] + 6, 2.6, (1.0, 0.44, 0.16), 0.42, 0.10, see=False)
        self.stands += [(136, 462, 22, 16), (184, 464, 22, 16), (246, 476, 14, 12)]; self.beast(0, False, 90, 137, 468); self.beast(0, True, 270, 178, 470); self.light(158, 450, 5.0, (1.0, 0.72, 0.44), 0.9)
        near = lambda x, y, more=0: any(abs(x - a) < w + more and abs(y - b) < d_ + more for (a, b, w, d_) in self.stands); self.near = near; self.items += [i for i in own if not near(i[3], i[4], 4) and not (pave[min(th - 1, (i[4] - 4) // 16), min(tw - 1, i[3] // 16)] and h(i[3], i[4], 414) < 0.6)]

    # ---- 2: warm springs

    BASINS = []
    RING = np.array([2.2, 4.6, 7.4, 10.6, 14.5, 19.5, 26.0, 34.0, 44.0])

    def springs(self):
        """
        Pools the warm water has built itself: a lip of pale crust round each, a hand high, its top in the light, its near side a face, the far one going down into the water; a floor of crust about it, thin and broken; and runnels where it
        runs over, rust and gold along their sides. The water is blue in its middle and has the colours of what lives in it toward its rim.
        """
        blobs = [[(13.7, 22.3, 3.5, 2.4), (15.9, 23.5, 2.5, 1.9), (12.0, 23.2, 2.0, 1.6)], [(8.4, 29.2, 2.2, 1.35), (9.6, 29.9, 1.7, 1.45)], [(18.6, 17.9, 1.6, 1.25)]]
        P = np.zeros((self.th, self.tw), bool)
        for b in blobs: P |= around(b, self.tw, self.th)
        P &= self.floor_t; X, Y, th, tw = self.X, self.Y, self.th, self.tw; ty, tx = np.mgrid[0:th, 0:tw]
        # the rock round them is what the water has left: basins on basins (a block of its own), green toward the damp
        far = cv2.distanceTransform((~P).astype(np.uint8), cv2.DIST_L2, 5); rock = np.isin(self.g, list("kb")); lime = rock & (far < 4.4 + 5.0 * (field(tx * 1.0 + 20, ty * 1.0 + 20, 5.0, 431) - 0.5)); self.column_t = {(x, y) for y, x in zip(*np.nonzero(cv2.dilate(lime.astype(np.uint8), np.ones((3, 1), np.uint8)) > 0))}
        rgb, on, lit = S.wall(lime, self.floor_t, seed=2, green=lambda x, y: np.clip((21.0 - y) / 9.0, 0.0, 0.7)); self.wall_new = (rgb, on, lit); D = V.tiled(P, X, Y, 21, 1.5).astype(F); self.pool_t = P; an = field(X, Y, 5.2, 341) - 0.5
        # (By its tiles, as every shore of the game is, and rounder than they are.)
        big = cv2.GaussianBlur(np.repeat(np.repeat(P, 16, 0), 16, 1).astype(F), (0, 0), 6.0); on = (big > 0.50).astype(np.uint8); D = cv2.distanceTransform(on, cv2.DIST_L2, 5) - cv2.distanceTransform(1 - on, cv2.DIST_L2, 5); D = D + (4.0 * (field(X, Y, 24, 338) - 0.5) + 4.0 * (field(X, Y, 11, 339) - 0.5)) * np.exp(-np.abs(D) / 16.0)
        E = D.copy(); small = np.zeros((self.H, self.W), bool)
        for (cx, cy, rx, ry) in self.BASINS: d = (1 - np.hypot((X - cx) / rx, (Y - cy) / ry)) * min(rx, ry); q = d > np.maximum(D, -5.2); E[q] = 9.0 + 2.6 * d[q]; D = np.maximum(D, np.where(d > -9, d, -99)); small |= d > 0
        D = D - 0.6 + 3.0 * an * np.exp(-np.abs(D) / 9.0) * np.where(small, 0.4, 1.0) + 1.6 * (field(X, Y, 11, 342) - 0.5); self.pool_d = D; lip = 4.2 + 2.0 * (field(X, Y, 13, 343) - 0.5); H_ = 3
        top_, water = (D > -lip) & (D <= 0), D > 0                                                             # as they lie on the ground; what stands up is seen a hand higher
        up = lambda m, k: shifted(m, 0, -k)
        self.run = np.full_like(D, 99.0); self.stream = np.zeros(D.shape, bool)
        # the crust on the ground round it: thin plates, whole near the lip, in pieces farther out
        c = D + lip + 8.0 + 11.0 * (field(X, Y, 24, 344) - 0.5) + 5.0 * (field(X, Y, 8, 345) - 0.5); plate = np.abs(field(X * 1.0, Y * 1.2, 8.5, 346) - 0.5) < 0.030; crust = (c > 0) & self.floor & ~(plate & (c < 9)) & (self.run > 0)
        near = np.clip(c / 14.0, 0, 1); t = 1.0 + 1.5 * near + 1.1 * (field(X, Y, 9, 347) - 0.5) + 0.8 * (specks(self.xx, self.yy, 348) > 0.985) - 0.9 * (specks(self.xx, self.yy, 350) > 0.985)
        self.img[crust] = tones(CRUST, np.clip(t, 0, 3.4))[crust]; e = ~crust & shifted(crust, 0, 1) & self.floor; self.img[e] *= 0.70; e = crust & ~shifted(crust, 1, 1); self.img[e] = np.minimum(255, self.img[e] * 1.10)
        rgb, on, lit = self.wall_new; self.img[on] = rgb[on]; self.wall_lit = np.where(on, lit, 0.0); self.floor &= ~on; foot = shifted(on, 0, 1) & ~on & self.floor; self.img[foot] *= 0.66; foot = (shifted(on, 0, 2) | shifted(on, 0, 3)) & ~on & self.floor & ~foot; self.img[foot] *= 0.84; self.mossed()
        # the lip
        face = up(top_, 0) & ~up(top_, H_) & ~up(water, H_) & self.floor; self.lip_top = up(top_, H_) & self.floor; self.lip_face = face & ~self.lip_top
        lt = (D + lip) / np.maximum(lip, 1); t = 3.4 + 0.9 * (np.sin(np.arctan2(-1, 1) + 0) * 0) + 1.2 * (field(X, Y, 6.5, 351) - 0.5) - 0.5 * (specks(self.xx, self.yy, 352) > 0.95); t = shifted(t, 0, -H_); self.lip_t = t
        self.img[self.lip_top] = tones(CRUST, np.clip(t, 2, 5))[self.lip_top]
        lit = self.lip_top & ~shifted(self.lip_top, 1, 1); self.img[lit] = np.asarray(CRUST[5], F); low = self.lip_top & ~shifted(self.lip_top, -1, -1); self.img[low] = np.asarray(CRUST[2], F)
        d = np.zeros_like(D)
        for k in range(1, H_ + 1): d += shifted(self.lip_top, 0, k)
        self.img[self.lip_face] = tones(CRUST, np.clip(d - 1.6 + 0.6 * (field(X * 1.6, Y * 0.3, 3, 353) - 0.5), 0, 2))[self.lip_face]; e = shifted(self.lip_face, 0, 1) & ~self.lip_face & ~self.lip_top & self.floor; self.img[e] *= 0.62; e = shifted(e, 1, 1) & self.floor & ~self.lip_top & ~self.lip_face; self.img[e] *= 0.82
        # the water stands a finger under the lip: the far side of the lip goes down into it
        self.water = water & ~self.lip_top & self.floor; self.far = self.water & (shifted(self.lip_top, 0, 1) | shifted(self.lip_top, 0, 2) | shifted(self.lip_top, 0, 3)); self.pool_e = np.where(small, E, D + 3.0 * (field(X, Y, 15, 354) - 0.5) * np.clip(D / 9, 0, 1))
        for b in blobs:
            x, y = np.mean([q[0] for q in b]) * 16, np.mean([q[1] for q in b]) * 16; r = max(q[2] for q in b)
            self.light(x, y, 3.4 + 1.6 * r, (0.20, 0.60, 0.68), 0.85); self.light(x, y + 6, 4.4 + 1.7 * r, (0.60, 0.42, 0.24), 0.55)
            for k in range(2 + int(r * 1.6)): a = 6.28 * h(k, int(x), 358); self.puffs.append((x + np.cos(a) * r * 13 * h(k, int(x), 359), y + np.sin(a) * r * 8 * h(k, int(x), 360), h(k, int(x), 361), 0.8 + 0.5 * h(k, int(x), 362)))
        # nothing of the game's own stands in the water or on the lip
        keep = lambda i: not (D[min(self.H - 1, i[4] - 3), min(self.W - 1, i[3])] > -13 or self.run[min(self.H - 1, i[4] - 3), min(self.W - 1, i[3])] < 5); self.items = [i for i in self.items if keep(i) and not (D[max(0, i[4] - 24), min(self.W - 1, i[3])] > -4)]
        self.stands = []
        put = lambda s, x, y, wide=10, high=12: (self.put(s, x / 16, y / 16, glow=S.shining(s)), self.stands.append((x, y - high / 2, wide, high)))
        put(S.terrace(), 226, 330, 40, 40); self.light(226, 300, 6.0, (0.30, 0.66, 0.68), 0.7); self.light(226, 334, 5.0, (0.78, 0.60, 0.40), 0.5); self.puffs += [(222, 270, 0.13, 1.0), (240, 276, 0.63, 0.9), (206, 280, 0.41, 0.8)]
        for (k, x, y, full) in ((0, 104, 424, True), (1, 282, 424, True), (2, 226, 474, True), (4, 172, 506, False), (5, 316, 344, True), (6, 128, 332, True), (7, 230, 520, True)):
            if self.floor[y - 4, x] and D[y - 4, x] < -9: put(S.bowl(k, full), x, y); full and self.light(x, y - 8, 2.4, (0.55, 0.62, 0.50), 0.5)
        for k, (x, y) in enumerate(((196, 556), (292, 440), (104, 520), (90, 352))):
            if self.floor[y - 4, x] and D[y - 4, x] < -9: put(S.vent(k), x, y); self.puffs.append((x, y - 13, h(k, 1, 363), 0.9))
        self.stands.append((188, 458, 14, 12)); near = lambda x, y, more=0: any(abs(x - a) < w + more and abs(y - b) < d_ + more for (a, b, w, d_) in self.stands); self.near = near; self.bathing(0, False, 90, 192, 382); self.bathing(0, True, 270, 238, 384); own = [i for i in self.items if i[5]]; self.items = [i for i in self.items if i[3:5] in [[a, b + c] for (a, b, w, c2) in self.stands for c in (0,)] or not near(i[3], i[4], 3) or getattr(i[2], "kind", None) is not None or i[5]]

    def bathing(self, which, burnt, yaw, x, y, deep=2):
        """One of the backs in the water up to its belly; it lets the warm water do its work, and fights nobody."""
        import mossback as M
        rgb, on, lit = M.looked(which, yaw, "stand", burnt); w, h_, foot, mid = M.CANVAS; s = Sheet(w, h_, mid, foot); s.rgb[:], s.on[:] = rgb, on; s.on[foot - deep:] = False; g = Sheet(w, h_, mid, foot); g.rgb[:], g.on[:] = rgb, s.on & lit; self.put(s, x / 16, y / 16, glow=g, shade=False); xs = np.nonzero(s.on.any(0))[0]; self.bath.append((x + (xs.min() + xs.max()) / 2 - mid, y - deep - 1, (xs.max() - xs.min()) / 2 + 2.5))

    # ---- 3: the burnt wood

    HEARTH = (232, 402)

    def patch(self, tiles, img, seed, edge=0.74, lap=True):
        """A ground laid on a set of tiles over what is there: by the tiles, their corners round, a dark line under its southern edge."""
        D = self.rounded(tiles, seed=seed); m = (D > 0) & self.floor; self.img[m] = img[m]; e = ~m & shifted(m, 0, 1) & self.floor
        if lap: self.img[e] *= edge
        return m

    def burnt(self):
        """
        A wood stood here so close that its trunks are the rock, and the fire took it. The ground is char and pale ash; here and there a tile of it still smoulders; moss comes back in patches from the damp side, and with it fireweed. One great trunk never went out.
        """
        X, Y, th, tw = self.X, self.Y, self.th, self.tw; ty, tx = np.mgrid[0:th, 0:tw]; hx, hy = self.HEARTH; n = lambda size, seed: field(tx * 1.0 + 20, ty * 1.0 + 20, size, seed) - 0.5; rock = np.isin(self.g, list("kb")); wood = rock & (np.abs(ty - 25.0) - 9.0 - 16.0 * n(5.0, 411) < 0); self.column_t = {(x, y) for y, x in zip(*np.nonzero(cv2.dilate(wood.astype(np.uint8), np.ones((3, 1), np.uint8)) > 0))}
        damp = lambda x, y: float(np.clip((26.0 - y) / 13.0, 0, 0.75)); q = (self.scorch_d > 0) & self.floor; self.img[q] *= 0.90
        # a tile here and there that still smoulders: split into plates, the fire in the splits, brightest in its middle
        far = np.hypot(tx + 0.5 - hx / 16, (ty + 0.5 - hy / 16)); E = self.scorch_t & (n(1.7, 441) > 0.23) & (np.abs(ty - 27) < 9) & (far > 1.5); E |= self.scorch_t & (far < 2.4) & (ty + 0.5 > hy / 16) & (n(1.6, 442) > 0.02); E &= self.floor_t; D = self.rounded(E, seed=443); P = [(x * 6.4 + 5.0 * (h(x, y, 444) - 0.5), y * 6.4 + 5.0 * (h(x, y, 445) - 0.5)) for y in range(self.H // 6 + 2) for x in range(self.W // 6 + 2)]
        near, second = np.full_like(X, 1e9), np.full_like(X, 1e9); ys, xs = np.nonzero(cv2.dilate(E.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0); hot = (D > -2) & self.floor; pts = np.array([p for p in P if E[min(th - 1, int(max(0, p[1]) // 16)), min(tw - 1, int(max(0, p[0]) // 16))] or cv2.dilate(E.astype(np.uint8), np.ones((3, 3), np.uint8))[min(th - 1, int(max(0, p[1]) // 16)), min(tw - 1, int(max(0, p[0]) // 16))]], F).reshape(-1, 2); b, a = np.nonzero(hot)
        if len(b): d = np.sort(np.hypot(a[:, None] - pts[None, :, 0], (b[:, None] - pts[None, :, 1]) * 1.1), axis=1); near[b, a], second[b, a] = d[:, 0], d[:, 1]
        crack = (second - near) * 0.5; heat = np.clip(D / 9.0, 0, 1) * np.clip(0.10 + 1.25 * (field(X, Y, 8, 446) - 0.22), 0, 1); plate = hot & (D > -1); self.seam = hot & (D > 1.0) & (crack < 0.62) & (heat > 0.24); self.hot = np.clip(heat, 0, 1); self.img[plate] = tones(W.COAL, 0.9 + 1.4 * (field(X, Y, 5, 447) - 0.5) + 0.8 * (crack < 1.8))[plate]; split = plate & (crack < 0.62) & ~self.seam; self.img[split] = np.asarray(W.COAL[0], F); self.img[self.seam] = tones(W.GLOW, 0.2 + 3.4 * heat)[self.seam]
        for (y, x) in zip(*np.nonzero(E)): self.light(x * 16 + 8, y * 16 + 8, 2.4, (1.0, 0.42, 0.15), 0.42, 0.2, see=False)
        # moss comes back over it, in patches, by the tile
        M = self.floor_t & ~E & self.scorch_t & (n(3.4, 448) + 0.30 * np.clip((25.5 - ty) / 8.0, -0.4, 1.0) > 0.16) & (far > 2.2); M = V.whole(M, 1); before = self.img; self.img = N.laid(self.img, M, N.moss, X, Y, 449, self.floor); self.moss = np.abs(self.img - before).sum(2) > 1
        rgb, on, lit = W.wall(wood, self.floor_t, seed=3, heat=lambda x, y: float(np.clip((y - 17.0) / 30.0, 0.0, 0.20)), green=damp); self.img[on] = rgb[on]; self.wall_lit = np.where(on, lit, 0.0); self.wall |= on; self.floor &= ~on; foot = shifted(on, 0, 1) & ~on & self.floor; self.img[foot] *= 0.66; foot = (shifted(on, 0, 2) | shifted(on, 0, 3)) & ~on & self.floor & ~foot; self.img[foot] *= 0.84; self.mossed()
        ys, xs = np.nonzero((self.wall_lit > 0) & (np.roll(self.wall_lit, 1, 0) <= 0)); step = max(1, len(ys) // 26)
        for k in range(0, len(ys), step): self.light(xs[k], ys[k] + 9, 2.6, (1.0, 0.44, 0.16), 0.36, 0.10, see=False)
        # what stands: the great one, and a few that stood apart
        own, self.items = self.items, []; put = lambda s, x, y, reach=0.0, a=0.0, up=10: (self.put(s, x / 16, y / 16, glow=W.shining(s)), reach and self.light(x, y - up, reach, (1.0, 0.52, 0.20), a, 0.18)); self.stands = [(hx, hy, 34, 26)]; put(W.hearth(), hx, hy, 8.0, 0.95, 0); self.light(hx, hy + 14, 4.6, (1.0, 0.62, 0.28), 0.45, 0.2)
        for (k, x, y, hot_) in ((2, 296, 352, 1.0), (0, 152, 360, 0.0), (1, 104, 424, 1.0), (0, 184, 296, 0.0), (1, 264, 500, 0.0), (2, 136, 500, 1.0)): put(W.snag(k, hot_), x, y, 3.4 * hot_, 0.65, 14); self.stands.append((x, y, 12, 10))
        for (k, x, y, hot_) in ((0, 184, 440, 1.0), (1, 280, 424, 0.0), (2, 216, 528, 1.0), (1, 88, 360, 0.0), (0, 264, 312, 0.0)): put(W.stump(k, hot_), x, y, 2.8 * hot_, 0.65, 4); self.stands.append((x, y, 12, 10))
        self.stands.append((218, 462, 14, 12)); near = lambda x, y, more=0: any(abs(x - a) < w + more and abs(y - b) < d_ + more for (a, b, w, d_) in self.stands); self.near = near; self.items += [i for i in own if not (near(i[3], i[4], 4) or self.seam[max(0, i[4] - 8):i[4] + 2, max(0, i[3] - 6):i[3] + 6].any())]
        self.smoke = [(hx + 2, hy - 66, 0.31, 1.25), (hx - 8, hy - 60, 0.77, 1.0)] + [(x, y - 36, h(int(x), 1, 385), 0.6) for (k, x, y, hot_) in ((2, 296, 352, 1.0), (1, 104, 424, 1.0), (2, 136, 500, 1.0))]

    # ---- what stands and lies about

    def small(self):
        g = self.g; fl = self.floor; ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]; caps = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]
        self.gold = [recoloured(s, p) for s in ferns for p in (GOLD_LEAF, RUST_LEAF)]
        free = lambda x, y: fl[int(y), int(x)] and fl[max(0, int(y) - 6), int(x)] and (self.look != 2 or (self.pool_d[int(y), int(x)] < -14 and not self.near(x, y)))
        n = 0
        if self.look == 1:
            for (cx, cy, k, much, rust) in ((262, 300, 0, 4, 0), (92, 330, 1, 4, 0), (276, 420, 2, 4, 1), (78, 452, 3, 4, 1), (222, 500, 4, 3, 1), (270, 640, 5, 5, 0), (168, 560, 6, 4, 1), (292, 668, 7, 3, 0)):
                for i in range(much):
                    a, r = 6.28 * h(i, k, 381), 22 * (i > 0) * (0.4 + 0.6 * h(i, k, 382)); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * 0.6
                    if free(x, y) and not self.near(x, y): self.put(self.gold[int(h(i, k, 383) * 6)] if rust else ferns[int(h(i, k, 383) * 3)], x / 16, y / 16)
            for (x, y, k) in ((272, 352, 0), (92, 416, 1), (158, 440, 3), (270, 446, 2), (146, 548, 0), (300, 630, 1), (236, 612, 2), (212, 690, 3)):
                if free(x, y) and (k == 3 or not self.near(x, y)): self.put(caps[k][0], x / 16, y / 16, glow=caps[k][1]); self.light(x, y - 4, 3.2, (0.98, 0.60, 0.22), 0.8)
        if self.look == 3:
            for (cx, cy, k, much) in ((184, 396, 0, 5), (296, 388, 1, 4), (136, 424, 2, 4), (232, 330, 3, 4), (268, 460, 4, 5), (104, 330, 5, 4), (170, 484, 6, 3), (322, 316, 7, 4), (240, 508, 8, 3)):
                for i in range(much):
                    a, r = 6.28 * h(i, k, 386), 24 * (i > 0) * (0.45 + 0.55 * h(i, k, 387)); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * 0.62
                    if free(x, y) and self.scorch_d[int(y), int(x)] > 2 and not self.near(x, y) and not self.seam[int(y) - 4:int(y) + 2, int(x) - 5:int(x) + 5].any(): self.put(W.fireweed(int(h(i, k, 388) * 97)), x / 16, y / 16)
            for i in range(90):
                x, y = 60 + 290 * h(i, 1, 389), 250 + 290 * h(i, 2, 389)
                if free(x, y) and self.scorch_d[int(y), int(x)] > 3 and not self.near(x, y, 2) and not self.seam[int(y) - 3:int(y) + 2, int(x) - 4:int(x) + 4].any() and h(i, 3, 389) < 0.55: self.put(W.shoot(i), x / 16, y / 16)
        if self.look == 2:
            for (cx, cy, k) in ((168, 306, 0), (322, 340, 1), (258, 452, 2), (100, 446, 3), (112, 352, 4), (196, 512, 5), (300, 428, 6)):
                for i in range(5):
                    a, r = 6.28 * h(i, k, 381), 21 * (i > 0) * (0.4 + 0.6 * h(i, k, 382)); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * 0.6
                    if not free(x, y): continue
                    s = self.gold[int(h(i, k, 383) * 6)]; self.put(s, x / 16, y / 16); n += 1
            for (x, y, k) in ((186, 318, 0), (330, 356, 1), (116, 462, 2), (276, 444, 3), (206, 498, 0), (92, 362, 1), (284, 268, 2)):
                if free(x, y): self.put(caps[k][0], x / 16, y / 16, glow=caps[k][1]); self.light(x, y - 4, 3.0, (0.98, 0.62, 0.24), 0.75)

    def paint(self, v):
        t = v.t; X, Y = v.xx, v.yy
        if self.look == 2:
            w = self.water[v.q]; E = self.pool_e[v.q] + 0.7 * np.sin(X / 9.0 + t * 0.7) + 0.6 * np.sin(Y / 7.0 - t * 0.6); b = np.searchsorted(self.RING, E.ravel()).reshape(E.shape) + 1; c = tones(SPRING, b)
            q = (specks(v.xx, v.yy, 390) > 0.5) & (np.searchsorted(self.RING, (E - 0.9).ravel()).reshape(E.shape) + 1 != b); c[q] = tones(SPRING, b - 1)[q]                     # one colour goes over into the next in a grain, not at a line
            v.img[w] = c[w]; f_ = self.far[v.q]; v.img[f_] = v.img[f_] * 0.50 + np.asarray(CRUST[0], F) * 0.30
            g = field(X * 1.0 + 3 * np.sin(t * 0.8), Y * 4.6 + 5 * t, 9, 391); m = w & (g > 0.79) & (b > 4); m &= ~shifted(m, 0, 1); v.img[m] = v.img[m] * 0.35 + np.array([214, 244, 236], F) * 0.65; v.glow[w] = np.maximum(v.glow[w], 0.26); v.glow[m] = 0.45
            for n, (bx, by, r) in enumerate(self.bath):                                                                            # rings about whoever is in it
                for k in range(2): u = (t * 0.35 + 0.5 * k + 0.3 * n) % 1.0; d = np.hypot((X - bx) / (r + 7 * u), (Y - by) / ((r + 7 * u) * 0.42)); m = w & (np.abs(d - 1) < 0.9 / (r + 7 * u)) & (specks(v.xx // 3, v.yy, 393 + k) > 0.25 + 0.5 * u); v.img[m] = v.img[m] * (0.4 + 0.4 * u) + np.array([206, 240, 232], F) * (0.6 - 0.4 * u)
                m = w & (((X - bx) / (r + 1)) ** 2 + ((Y - by - 1) / (r * 0.40)) ** 2 < 1); v.img[m] *= 0.72
            v.glow[:] = np.maximum(v.glow, self.wall_lit[v.q]); s_ = self.stream[v.q]; n = field(X * 1.6, Y * 1.0 - t * 14, 4, 392); v.img[s_] = np.where((n > 0.62)[..., None], np.array([170, 226, 206], F), np.array([84, 170, 150], F))[s_]; v.glow[s_] = 0.22
        if self.look == 1: k = 0.80 + 0.20 * np.sin(t * 1.7 + X / 23.0 + Y / 15.0); v.glow[:] = np.maximum(v.glow, self.hot[v.q] * k)
        if self.look == 3: s = self.seam[v.q]; k = 0.85 + 0.15 * np.sin(t * 2.1 + X / 17.0 + Y / 11.0); v.img[s] = tones(W.GLOW, 0.2 + 3.4 * self.hot[v.q] * k)[s]; v.glow[:] = np.maximum(v.glow, self.wall_lit[v.q]); v.glow[s] = 0.95

    def air(self, v):
        """Steam: thin veils that go up off the water, lean, open and are gone; in two flat tones, and never so much that the water is not seen."""
        t = v.t
        if self.look == 3:
            hx, hy = self.HEARTH; motes(v, 26, 396, (hx - 26, hy - 92, hx + 30, hy - 4), (255, 150, 60), rise=20.0, sway=7.0, a=0.95, twinkle=2.2, big=0.35); motes(v, 26, 397, (70, 280, 340, 540), (255, 120, 44), rise=12.0, sway=9.0, a=0.7, twinkle=1.8, big=0.15)
            for k, (mx, my) in enumerate(((196, 368), (306, 366), (150, 402), (262, 432), (246, 312))):
                x, y = mx + 9 * np.sin(t * 0.9 + 2 * k), my + 5 * np.sin(t * 1.3 + 1.7 * k); open_ = 0.5 + 0.5 * np.sin(t * 11 + k)
                for (dx, dy, c) in ((0, 0, (90, 62, 52)), (0, 1, (90, 62, 52)), (-1, 0, (255, 214, 132)), (1, 0, (255, 196, 110)), (-1, -1, (255, 236, 176)), (1, -1, (255, 220, 150))) + (((-2, -1, (255, 206, 120)), (2, -1, (246, 180, 96))) if open_ > 0.4 else ()):
                    a, b = int(round(x + dx)) - v.x0, int(round(y + dy)) - v.y0
                    if 0 <= a < v.W and 0 <= b < v.H: v.out[b, a] = np.asarray(c, F)
        for (x, y, k, big) in self.puffs + getattr(self, "smoke", []):
            high, a0 = 50 * big, 0.72; x0, x1, y0, y1 = int(x - 16 - v.x0), int(x + 26 - v.x0), int(y - high - v.y0), int(y + 2 - v.y0); x0, y0, x1, y1 = max(0, x0), max(0, y0), min(v.W, x1), min(v.H, y1)
            if x1 <= x0 or y1 <= y0: continue
            q = (slice(y0, y1), slice(x0, x1)); X, Y = v.xx[q].astype(F), v.yy[q].astype(F); u = np.clip((y - Y) / high, 0, 1); c = x + 9 * u + 4.5 * np.sin(Y / 8.5 + t * 1.3 + k * 9) * (0.3 + u); w = (1.6 + 6.5 * u) * big
            d = np.abs(X - c) / w; n = field(X * 1.2 + 60 * k, Y * 0.8 + t * 15, 6.0, 395); body = (d < 1) & (n > 0.36 + 0.34 * u + 0.12 * d); core = (d < 0.55) & (n > 0.50 + 0.26 * u)
            l = np.clip(v.light[q], 0.45, 1.0); a = a0 * np.clip(u * 7, 0, 1) * (1 - u) ** 0.8; o = v.out[q]
            for m, c_, k_ in ((body, (196, 210, 208), 0.62), (core, (236, 242, 234), 0.62)) if self.look != 3 else ((body, (128, 116, 116), 0.42), (core, (156, 142, 138), 0.36)): z = (a * k_)[..., None]; o[m] = (o * (1 - z) + np.array(c_, F) * l * z)[m]

    def frame(self, t=2.0, x0=0, y0=0, w=None, high=None, ambient=(0.42, 0.42, 0.47), who=()):
        things = [(y + 1, sprite("sprites/explorer-%s-%d.*.png" % (f, s)), x, y, None, False) for (x, y, f, s) in who]
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 6.0, (0.62, 0.60, 0.60), 0.55) for (x, y, _, _) in who], ambient, day=0.0, paint=self.paint, air=self.air if self.look > 1 else None, bloom=0.35)


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    for look in [int(a) for a in sys.argv[2:]] or [1, 2, 3]:
        p = Border(look)
        for (x, y) in p.at_("j"):
            if p.map[y][x] == "j" and False: pass
        # the glowcaps' own light
        for f in glob.glob(os.path.join(REPO, "build", "shots", "stages", "border", "glow-*.png")):
            _, x, y, _, _ = os.path.basename(f)[:-4].split("."); p.light(int(x) * 16 + 8, int(y) * 16 + 10, 4.6, (0.30, 0.86, 0.74), 0.95)
        p.items = [i for i in p.items if i[5] or not any((i[3] // 16 + a, (i[4] - 4) // 16 + 1) in getattr(p, "column_t", set()) for a in (0,)) or i[2].on.shape[0] > 14 and False]
        p.still(); save(p.frame(who=[(246, 476, "West", 0)] if look == 1 else [(188, 462, "North", 0)] if look == 2 else [(218, 462, "North", 0)]), os.path.join(out, "border-%d.png" % look), 3); print(look, flush=True)
