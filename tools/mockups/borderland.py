# Where two lands run into each other (the plan's second step, 27 December 2026; the plan: "Soft borders. Where two lands meet they are strewn among each other for 20 to 60 tiles", and "Borderlands: six kinds of border have things of their own").
# The first border is the one the game has: Mossdeep's loam and moss, the Cinderways' ash and basalt. One stretch of cave on the game's own rock (stages/border.layers, from stage_maps.py): moss at its head, ash at its foot, each strewn in the other, by the tile, with soft edges; and between them what the owner chose ("Love the BASALT suggestion - that is 100% a go!"):
# basalt that cooled slowly, in six-sided columns, which are the rock there, the ground and what stands about (basalt.py). Two more places along this border are in borderland2.py. (A first round of three is in the history: warm springs and a burnt wood, "not quite it".)
#
#   python3 -I tools/mockups/stage_maps.py border && tools/check.sh --plain StageShots.StagesInLayers && python3 -W ignore tools/mockups/borderland.py out-folder

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import basalt as C  # noqa: E402
import garden as G  # noqa: E402
import grounds as N  # noqa: E402
import lively as V  # noqa: E402

F = np.float32
SCORCH = ramp("#2b2325", "#382d2d", "#463836", "#54453f", "#64534b", "#77665b")
GOLD_LEAF = ramp("#3a2420", "#6e3a22", "#a65f26", "#d8942f", "#f3c44c", "#ffe88e")
RUST_LEAF = ramp("#34201f", "#5e2c22", "#933f24", "#c8602a", "#ea8f3e", "#ffc673")
MOSS_ = ramp("#1f3423", "#2f4c2b", "#466a33", "#648a3c", "#8bae4a")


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
    def __init__(self):
        super().__init__("border"); self.X, self.Y = self.xx.astype(F), self.yy.astype(F); self.g = np.array([list(r) for r in self.map]); self.floor_t = np.isin(self.g, list("jh")); rock = self.area(self.at_("kb")); self.wall = rock | shifted(rock, 0, -8); self.stone[:] = True; self.floor = ~self.wall; self.rays[:] = 0; self.day[:] = 0
        self.meeting(); self.causeway(); self.small()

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
        moss, ash = self.g == "j", self.g == "h"; far = lambda m: cv2.distanceTransform((~m).astype(np.uint8), cv2.DIST_L2, 5); whose = np.where(self.floor_t, ash, far(ash) < far(moss)); D = self.rounded(whose, seed=420); L, A = N.loam(self.X, self.Y), N.ash_b(self.X, self.Y); fl = self.floor; self.ash_d = D
        l = cv2.GaussianBlur(self.img.mean(2), (0, 0), 1.2); shade = np.ones_like(l)                                                 # the shade the walls throw is the game's own: how much darker it is there than its like
        for c in "jh":
            m = self.area(self.at_(c)) & fl
            if m.any(): shade[m] = np.clip(l[m] / np.percentile(l[m], 60), 0.45, 1.0)
        shade = np.where(shade > 0.93, 1.0, shade)
        self.img[fl] = np.where((D > 0)[..., None], A, L)[fl]; n = 3.4 + 4.0 * (field(self.X, self.Y, 12, 421) - 0.4); burnt = fl & (D <= 0) & (D > -n); l = L.mean(2); t = 2.0 + (l - np.median(l)) / 7.0 - 1.0 * (D > -1.6); self.img[burnt] = tones(SCORCH, t)[burnt]
        half = fl & (D <= -n) & (D > -n - 4.0) & (specks(self.xx, self.yy, 422) < 0.5 + (D + n + 4.0) / 16.0); self.img[half] = (self.img * 0.5 + tones(SCORCH, t + 0.6) * 0.5)[half]; e = fl & (D > 0) & (D < 1.4); self.img[e] = np.minimum(255, self.img[e] * 1.12)
        # and patches in them, a few tiles at a time, where they make sense: moss by the damp walls and the glowcaps, crust where the ash lies on what was hot, cinders by the walls
        inner = lambda m: m & (far(~m) > 1.4); ty, tx = np.mgrid[0:self.th, 0:self.tw]; caps = np.full((self.th, self.tw), 99.0)
        for (line, _, s, X, Y, shines, _, _) in self.items:
            if shines: caps = np.minimum(caps, np.hypot(tx - X // 16, ty - (Y - 4) // 16))
        self.moss_t = V.whole(inner(moss) & (caps < 2.6 + 1.6 * (field(tx * 1.0, ty * 1.0, 3.0, 425) - 0.5) * 2), 1) | N.blobs(self.tw, self.th, 431, 8, 0.50, 1.1, 1.9, inner(moss)); self.img = N.laid(self.img, self.moss_t, N.moss, self.X, self.Y, 432, fl); taken = cv2.dilate(self.moss_t.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
        for (what, on_, seed, every, share, a, b) in ((lambda x, y: N.loam(x, y, N.RAMPS["loam"][1]), moss, 441, 8, 0.6, 1.2, 1.9), (lambda x, y: N.ash_b(x, y, N.RAMPS["ash"][1]), ash, 451, 8, 0.85, 1.3, 2.2), (lambda x, y: N.ash_b(x, y, N.RAMPS["ash"][2]), ash, 461, 8, 0.5, 1.2, 1.8)):
            T = N.blobs(self.tw, self.th, seed, every, share, a, b, inner(on_) & ~taken); taken |= cv2.dilate(T.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; self.img = N.laid(self.img, T, what, self.X, self.Y, seed, fl)
        self.img[fl] *= shade[..., None][fl]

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
        pave = V.whole(self.floor_t & (near < 2.3 + 5.0 * m) & (far < 1.5), 2); self.pave = pave; self.told = (col, pave, damp, heat, dust, stands)
        rgb, on, lit = C.floor(pave, damp=lambda x, y: 0.9 * damp(x, y), heat=heat, dust=dust, seed=1); q = on & self.floor; self.img[q] = rgb[q]; self.hot = np.where(q, lit, 0.0); e = ~q & shifted(q, 0, 1) & self.floor; self.img[e] *= 0.84
        rgb, on, lit = C.wall(col, self.floor_t, damp=damp, heat=heat, seed=1); self.img[on] = rgb[on]; self.hot[on] = lit[on]; self.wall |= on; self.floor &= ~on; self.stone[:] = True
        foot = shifted(on, 0, 1) & ~on & self.floor; self.img[foot] *= 0.70; foot = shifted(on, 0, 3) & ~on & self.floor & ~foot; self.img[foot] *= 0.86                       # the ground at its foot is in its shade
        self.mossed(); own, self.items = self.items, []; self.stands = []
        for (seed, n_, wide, tall, hot, moss, x, y) in stands:
            s = C.stand(seed, n_, wide, tall=tall, hot=hot, moss=moss); self.put(s, x, y, glow=C.shining(s)); self.stands.append((x * 16, y * 16 - 10, s.on.shape[1] / 2 - 4, 20)); hot and self.light(x * 16, y * 16 - 4, 2.6 + 0.12 * n_, (1.0, 0.46, 0.18), 0.55 + 0.03 * n_, 0.10)
        ys, xs = np.nonzero((self.hot > 0) & (np.roll(self.hot, 1, 0) <= 0)); step = max(1, len(ys) // 30)
        for k in range(0, len(ys), step): self.light(xs[k], ys[k] + 6, 2.6, (1.0, 0.44, 0.16), 0.42, 0.10, see=False)
        self.stands += [(136, 462, 22, 16), (184, 464, 22, 16), (246, 476, 14, 12)]; self.beast(0, False, 90, 137, 468); self.beast(0, True, 270, 178, 470); self.light(158, 450, 5.0, (1.0, 0.72, 0.44), 0.9)
        near = lambda x, y, more=0: any(abs(x - a) < w + more and abs(y - b) < d_ + more for (a, b, w, d_) in self.stands); self.near = near; self.items += [i for i in own if not near(i[3], i[4], 4) and not (pave[min(th - 1, (i[4] - 4) // 16), min(tw - 1, i[3] // 16)] and h(i[3], i[4], 414) < 0.6)]

    # ---- what stands and lies about

    def small(self):
        fl = self.floor; ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]; caps = [(sprite("sprites/amber-%d.[0-9]*.png" % k), sprite("sprites/amber-%d-glow.*.png" % k)) for k in range(4)]; gold = [recoloured(s, p) for s in ferns for p in (GOLD_LEAF, RUST_LEAF)]; free = lambda x, y: fl[int(y), int(x)] and fl[max(0, int(y) - 6), int(x)]
        for (cx, cy, k, much, rust) in ((262, 300, 0, 4, 0), (92, 330, 1, 4, 0), (276, 420, 2, 4, 1), (78, 452, 3, 4, 1), (222, 500, 4, 3, 1), (270, 640, 5, 5, 0), (168, 560, 6, 4, 1), (292, 668, 7, 3, 0)):
            for i in range(much):
                a, r = 6.28 * h(i, k, 381), 22 * (i > 0) * (0.4 + 0.6 * h(i, k, 382)); x, y = cx + np.cos(a) * r, cy + np.sin(a) * r * 0.6
                if free(x, y) and not self.near(x, y): self.put(gold[int(h(i, k, 383) * 6)] if rust else ferns[int(h(i, k, 383) * 3)], x / 16, y / 16)
        for (x, y, k) in ((272, 352, 0), (92, 416, 1), (158, 440, 3), (270, 446, 2), (146, 548, 0), (300, 630, 1), (236, 612, 2), (212, 690, 3)):
            if free(x, y) and (k == 3 or not self.near(x, y)): self.put(caps[k][0], x / 16, y / 16, glow=caps[k][1]); self.light(x, y - 4, 3.2, (0.98, 0.60, 0.22), 0.8)
        for f in glob.glob(os.path.join(REPO, "build", "shots", "stages", "border", "glow-*.png")): _, x, y, _, _ = os.path.basename(f)[:-4].split("."); self.light(int(x) * 16 + 8, int(y) * 16 + 10, 4.6, (0.30, 0.86, 0.74), 0.95)
        self.items = [i for i in self.items if i[5] or (i[3] // 16, (i[4] - 4) // 16 + 1) not in self.column_t]                      # what lies just north of a wall of columns would be half behind its top

    def paint(self, v): v.glow[:] = np.maximum(v.glow, self.hot[v.q] * (0.80 + 0.20 * np.sin(v.t * 1.7 + v.xx / 23.0 + v.yy / 15.0)))

    def frame(self, t=2.0, x0=0, y0=0, w=None, high=None, ambient=(0.42, 0.42, 0.47), who=()):
        things = [(y + 1, sprite("sprites/explorer-%s-%d.*.png" % (f, s)), x, y, None, False) for (x, y, f, s) in who]
        return self.picture(x0, y0, w, high, t, things, [(x, y - 6, 6.0, (0.62, 0.60, 0.60), 0.55) for (x, y, _, _) in who], ambient, day=0.0, paint=self.paint, bloom=0.35)


def tiles(p):
    """
    The same place as the game's own tiles are told (stages/basalt.tiles, which tests/Game/StillfireTests.cs lays and draws beside this): what each is (`C` a wall of columns, `P` a floor of them on loam, `Q` on ash, else the stage's own letters), how green or
    dusted it is and how hot (Game.Sim's Basalt), and what stands there.
    """
    col, pave, damp, heat, dust, stands = p.told; H, W = p.g.shape; what, green, hot = [], [], []
    for y in range(H):
        a, b, c = "", "", ""
        for x in range(W):
            k = "C" if col[y, x] else ("P" if p.g[y, x] == "j" else "Q") if pave[y, x] else p.g[y, x]; g, d, t = damp(x + 0.5, y + 0.5), dust(x + 0.5, y + 0.5), heat(x + 0.5, y + 0.5); g = int(round(3 * g / 0.82)); d = 0 if g else int(round(4 * d / 0.8)); a += k; b += str(g if g else 3 + d if d else 0) if k in "CPQ" else "."; c += str(int(round(7 * t))) if k in "CPQ" else "."
        what.append(a); green.append(b); hot.append(c)
    kinds = [("great" if n > 12 else "stand" if n > 3 else "stub", bool(h_), moss, x, y) for (_, n, _, _, h_, moss, x, y) in stands]
    return "\n".join(what + [""] + green + [""] + hot + [""] + ["%s %d %.2f %.2f %.2f" % (k, h_, m, x, y) for (k, h_, m, x, y) in kinds]) + "\n"


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); p = Border().still(); save(p.frame(who=[(246, 476, "West", 0)]), os.path.join(out, "basalt.png"), 3); open(os.path.join(REPO, "tools", "mockups", "stages", "basalt.tiles"), "w").write(tiles(p))
