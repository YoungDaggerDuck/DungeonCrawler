#!/usr/bin/env python3
"""
Ore in the rock's own blocks (the owner, 28 December 2026: "I think I like it in the Blocks! But we have to model it better visually ... Maybe smaller nubs? More lodged into it and less poking out? Give me 5 options"). The cave of ores.py, the game's own walls, five ways:

    one     small nubs close together, each in a hollow of its own
    two     nuggets wedged in the joints between the rock's stones, long the way the joint runs
    three   metal run into the joints, thicker where three of them meet
    four    cut flush with the stone, in two planes, the joints running on across
    five    the rock broken up in small stones, some of them metal

What holds for all of them: metal never lies *over* a joint of the rock nor over the edge of its top, or it looks glued on: it is in the stones or in the joints. The rock's lip shades its upper left side and is lit on the other. What lies at the brim of a block goes over it, and is brightest there.
On copper there is green in the hollows (what time puts on it) and now and then a tear of it down the front.

    python3 -W ignore tools/mockups/oreblocks.py out.png close|cave|strip [ways ...]
"""

import os
import sys

ARGS = sys.argv[1:]; sys.argv = [sys.argv[0], "none"]; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cv2  # noqa: E402
import numpy as np  # noqa: E402
import ores as O  # noqa: E402
from ores import A, F, H, field, pieces, number, shifted as sh  # noqa: E402

# Copper and tin from their shade to the light on them, and the green.
CU = A("#3a1a1c", "#6a2f26", "#9c4a31", "#c86d42", "#e99a62", "#ffcf9c", "#fff3da")
SN = A("#333a52", "#586683", "#8a9ab6", "#bac9dc", "#dfe9f3", "#f7fbff", "#ffffff")
PATINA = A("#14292a", "#1f4642", "#2f6a5c", "#4a8d77", "#6fae92", "#8abfa3", "#9ccbb1")
RAMP = dict(copper=CU, tin=SN)


class Ore(O.Cave):
    """A cave with ore in its rock. A way writes `M` (which pixels are metal), `T` (how light they are, 0 to 6) and `K` (what the rock round them is multiplied by); `done` lays it all on the picture."""

    def begun(self):
        """Where the rock has its joints, its brim (the last row of a top) and its foot; how far into the dark its top is seen."""
        z = lambda v=0.0: np.full((self.H, self.W), v, F); self.M, self.T, self.K = np.zeros((self.H, self.W), bool), z(3), z(1)
        self.up = self.wall & ~self.face; self.X_, self.Y_ = self.X + 0.5, self.Y + 0.5; lum = self.img @ np.array([.3, .59, .11], F); self.lum = lum
        self.fade = np.where(self.up, np.clip(1.25 * self.sees, 0, 1) ** 0.85 * (self.sees > 0.16), 1.0)
        med = cv2.medianBlur(np.clip(lum, 0, 255).astype(np.uint8), 5).astype(F); ox, oy = self.at0; here = self.area({(x, y) for y in range(oy, min(self.th, oy + O.HIGH)) for x in range(ox, min(self.tw, ox + O.WIDE))}) & self.face & (np.mod(self.yy, 16) < 13) & (np.mod(self.yy, 16) > 0) & (lum > 5); lo, mid_ = lum[here].min(), np.median(lum[here]); self.joint = self.wall & np.where(self.face, (lum < lo + 5) | (lum > 1.7 * mid_), (lum < 0.88 * med) & (med > 0.42 * mid_)); row = np.mod(self.yy, 16); self.edge = (self.up & sh(self.face, 0, -1)) | (self.face & (row >= 14)); self.free = self.wall & ~self.joint & ~self.edge
        row = np.mod(self.yy, 16); self.brim = self.up & sh(self.face, 0, -1); self.foot = self.face & (row >= 14); self.free = self.wall & ~self.joint & ~self.brim & ~self.foot; self.edge = self.foot; self.near = cv2.GaussianBlur(self.joint.astype(F), (0, 0), 1.5)
        own = self.area(self.ore); up8 = np.vstack([own[8:], own[-8:]]); self.own_ = ((own & self.face) | (up8 & self.up)) & ~self.foot

    def tiles_(self): return sorted(self.ore)
    def faced(self, x, y): return not self.isrock(x, y + 1)
    def q(self, a, b, k): return float(H(np.float32(a), np.float32(b), 300 + k))

    def shade(self, M):
        """Where the rock's lip shades it: the upper and left pixels of each piece."""
        n, w = M & ~sh(M, 0, 1), M & ~sh(M, 1, 0); s, e = M & ~sh(M, 0, -1), M & ~sh(M, -1, 0); return n, w, s, e

    def tidy(self, M, least=4):
        n, lab, st, _ = cv2.connectedComponentsWithStats(M.astype(np.uint8), connectivity=4); ok = st[:, 4] >= least; ok[0] = False; return ok[lab]

    def lie(self):
        """Which way the joints of the rock run, at every pixel of them."""
        g = cv2.GaussianBlur(self.joint.astype(F), (0, 0), 0.9); gx, gy = cv2.Sobel(g, cv2.CV_32F, 1, 0), cv2.Sobel(g, cv2.CV_32F, 0, 1); a, b, c = [cv2.GaussianBlur(v, (0, 0), 1.6) for v in (gx * gx, gy * gy, gx * gy)]; return 0.5 * np.arctan2(2 * c, a - b) + np.pi / 2

    K_ = {"#": 0.24, "x": 0.50, "-": 0.74, "+": 1.30}

    def stamp(self, art, X, Y, surf, over=False, worst=99):
        """A small drawing on a surface of the block, its upper left pixel at (X, Y). `over`: also over the joints of the rock. False if more than `worst` of it would be lost."""
        ok = surf & ~self.edge if over else surf & ~self.edge & ~self.joint; lost = sum(1 for j, r in enumerate(art) for i, c in enumerate(r) if c.isdigit() and not ok[Y + j, X + i])
        if lost > worst: return False
        for j, r in enumerate(art):
            for i, c in enumerate(r):
                if c == "." or not surf[Y + j, X + i] or self.edge[Y + j, X + i]: continue
                if c.isdigit():
                    if ok[Y + j, X + i] and not self.M[Y + j, X + i]: self.M[Y + j, X + i] = True; self.T[Y + j, X + i] = int(c)
                elif not self.M[Y + j, X + i]: self.K[Y + j, X + i] = self.K_[c]
        return True

    def down(self):
        m = RAMP[self.metal]; f = self.fade; img = self.img
        img[:] = np.where(self.M[..., None], img, np.minimum(255, img * self.K[..., None]))
        T = np.clip(np.round(self.T), 0, 6).astype(int); c = m[T]; k = np.where(self.face, 0.94, np.where(self.brim, 1.12, 1.0)) * f; tint = np.stack([k, k * (0.92 + 0.08 * f), k * (0.88 + 0.12 * f)], 2); img[self.M] = np.minimum(255, c * tint)[self.M]

    def done(self, lip=1.22, gap=0.74, left=False):
        """The rock's lips round all of it; and where metal goes over the brim of the block, the brim is metal, and bright."""
        M = self.M; over = self.brim & sh(M, 0, 1) & sh(M, 0, -1); self.M = M = (M & ~self.brim) | over; self.T = np.where(over, 5, self.T); self.T = np.where(M & self.up & ~over, self.T + 0.0, self.T); out = ~M & self.wall & ~self.joint & ~self.brim & ~self.foot; k = out & (sh(M, 0, 1) | sh(M, 1, 0)); self.K[k] = np.maximum(self.K[k], lip); k = ~M & self.wall & ~self.brim & ~self.foot & (sh(M, 0, -1) | (left & sh(M, -1, 0))); self.K[k] = np.minimum(self.K[k], gap); self.down(); self.aged()

    def aged(self, much=0.40):
        """What time puts on copper: green, in the hollows beside it, and here and there a tear of it down the front."""
        if self.metal != "copper": return
        M = self.M; ring = (cv2.dilate(M.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & ~M & self.wall & ~self.brim & ~self.foot; low = ring & (sh(M, 0, 1) | sh(M, 1, 0) | sh(M, 1, 1)); f = field(self.X, self.Y, 2.6, 5901); G = ring & (f > 1 - much) & (low | self.joint | (self.K < 0.9)); T = np.where(low, 2, 1); T = np.where(H(self.X, self.Y, 5902) > 0.72, T + 1, T); c = PATINA[np.clip(T, 0, 6)] * np.where(self.face, 0.92, 1.0)[..., None] * self.fade[..., None]; self.img[G] = c[G]; self.G = G
        for (b, a) in np.argwhere(self.face & sh(M, 0, 1) & ~M & (H(self.X, self.Y, 5903) > 0.80)):
            for j in range(1 + int(3 * float(H(np.float32(a), np.float32(b), 5904)))):
                if self.face[b + j, a] and not M[b + j, a] and not self.foot[b + j, a] and (b + j) % 16 > 1: self.img[b + j, a] = self.img[b + j, a] * (0.45 + 0.14 * j) + PATINA[3] * (0.55 - 0.14 * j)

    # ---- the five

    D1 = [[".....33...", "..3.3452..", "342.2431.3", "231..21.32", "..233..221", ".34532....", ".24421.34.", "..221..21."], ["..233.....", ".34532.34.", ".24421.221", "3.221.3...", "21..33.342", "...3452.21", "...2431...", "....21...."], ["34....233.", "221.234532", "..3..24421", ".342..221.", "3431.33...", ".21.3452..", "....2321..", ".....1...."], ["...34..33.", ".3.21.3452", "343...2431", "232.33.21.", ".1.3453...", "34.24421.3", "21..221.32", "........21"]]
    D2 = [["..233...34", ".34532.221", "..2221.3..", "34...34.21", "21..2321.."], ["34..233...", "21.34532.3", ".3..2221.2", "342.....34", ".21.34..21"], [".33...34..", "3452.2221.", "2221.3..34", "..33.21.21", ".2321....."]]

    def nest_(self, art, X, Y, surf):
        self.stamp(art, X, Y, surf & ~self.brim, True)

    def one(self):
        self.begun()
        for (x, y) in self.tiles_():
            fc = self.faced(x, y); X, Y = x * 16, y * 16; q = lambda k: self.q(x, y, 40 + k); pick = lambda L_, k: L_[int(q(k) * len(L_)) % len(L_)]
            if fc: self.nest_(pick(self.D1, 1), int(X + 1.5 + 4 * q(2)), int(Y + 2.0 + 3.6 * q(3)), self.face); self.nest_(pick(self.D2, 4), int(X + 1.5 + 4 * q(5)), Y - 6, self.up)
            else: self.nest_(pick(self.D1, 6), int(X + 1.5 + 4 * q(7)), int(Y - 6 + 5 * q(8)), self.up); self.stamp(["34", "21"], int(X + 1 + 12 * q(9)), Y + 5, self.up); self.stamp(["342", ".21"], int(X + 1 + 11 * q(10)), Y - 7, self.up)
        M = self.M; mid = ~M & self.wall & ((sh(M, 1, 0) & sh(M, -1, 0)) | (sh(M, 0, 1) & sh(M, 0, -1)) | (sh(M, 1, 1) & sh(M, -1, -1)) | (sh(M, -1, 1) & sh(M, 1, -1))); self.K[mid] = 0.46; self.done(1.26, 0.66, True)

    def two(self):
        self.begun(); way = self.lie(); near = self.near; rag = 0.42 * (field(self.X, self.Y, 1.8, 5610) - 0.5)
        for (x, y) in self.tiles_():
            fc = self.faced(x, y); X, Y = x * 16, y * 16; have = []
            for (surf, y0, y1, sizes, tall, salt) in (((self.face, Y + 1, Y + 13, (2.35, 1.95, 1.6, 1.3, 1.1, 0.9), 1.0, 60), (self.up, Y - 6, Y - 1, (1.8, 1.4, 1.1), 1.30, 80)) if fc else ((self.up, Y - 7, Y + 7, (2.2, 1.9, 1.6, 1.3, 1.1, 0.9), 1.15, 100),)):
                ok = np.zeros_like(self.wall); ok[y0:y1, X + 2:X + 14] = True; ok &= surf & self.own_ & ~self.brim; J = np.argwhere(ok & self.joint & (self.sees > 0.3))
                if not len(J): continue
                s = near[J[:, 0], J[:, 1]] + 0.45 * H(J[:, 1].astype(F), J[:, 0].astype(F), 5601 + salt); k0 = 0
                for k in np.argsort(-s):
                    b, a = J[k]
                    if k0 >= len(sizes): break
                    r = sizes[k0]
                    if any(np.hypot(a - c, (b - d) * tall) < r + e + 1.4 for (c, d, e) in have): continue
                    have.append((a, b, r)); k0 += 1; an = float(way[b, a]); u, v = self.X - a, (self.Y - b) * tall; p_, w_ = u * np.cos(an) + v * np.sin(an), -u * np.sin(an) + v * np.cos(an); d = np.sqrt((p_ / 1.28) ** 2 + (w_ / 0.84) ** 2) + rag if self.metal != "tin" else np.maximum(np.abs(p_) / 1.08, np.abs(w_) / 0.84) + 0.3 * rag; M = (d < r) & surf & self.own_ & ~self.brim & ~self.M; g = (u * 0.62 + v * 0.78) / r; T = np.where(g < -0.25, 4, np.where(g < 0.45, 3, 2)); ring = (d < r + 1.0) & ~M & surf & ~self.brim & ~self.foot; self.K[ring & ~self.joint & (g < 0.35)] = 0.62; self.T[M] = T[M]; self.M |= M
                    hot = M & (np.abs(u + 0.30 * r) < 0.6) & (np.abs(v + 0.30 * r) < 0.6); self.T[hot] = 5 if r > 1.3 else 4
        n, w, s, e = self.shade(self.M); self.T = np.where(n & w, 2, self.T); self.done(1.22, 0.70)

    def three(self, share=0.70):
        self.begun(); f = field(self.X, self.Y, 5.5, 5501); near = self.near; row = np.mod(self.yy, 16); mine = self.own_ & ~self.brim & (~self.face | (row < 12)); M = self.joint & mine & (f + 0.9 * (near - 0.40) > 1 - share); knot = (near + 0.24 * (field(self.X, self.Y, 2.0, 5504) - 0.5) > np.where(self.face, 0.54, 0.58)) & mine & (f > 0.30); M = self.tidy(M | knot, 5)
        for (x, y) in self.tiles_():                                                                         # (some of it on every side one sees of a block)
            for (surf, lo, hi) in ((self.face, 1, 12), (self.up, -7, -1)) if self.faced(x, y) else ((self.up, -7, 7),):
                q = (slice(y * 16 + lo, y * 16 + hi), slice(x * 16 + 1, x * 16 + 15))
                if M[q].sum() < 6: more = self.joint[q] & surf[q] & mine[q] & (np.abs(self.X[q] - x * 16 - 8) < 5.5); M[q] |= more if more.sum() < 22 else more & (f[q] > np.median(f[q]))
        M |= self.brim & sh(M, 0, 1) & sh(self.joint, 0, -1) & sh(M, 0, -1)
        n, w, s, e = self.shade(M); T = np.where(n & w, 1, np.where(n | (w & ~s), 2, 3)); T = np.where(M & (s | e) & ~(n | w), 4, T); T = np.where(knot & ~(n | w), np.where(H(self.X, self.Y, 5505) > 0.60, 5, 4), T); T = np.where(M & ~knot & (field(self.X, self.Y, 2.6, 5506) > 0.66), T + 1, T); self.T[M] = T[M]; self.M |= M; self.done(1.16, 1.0)

    def chosen(self, own, cx, cy, ok, n, salt, apart=0.0, near=False, least=6):
        got = np.zeros_like(self.wall); ids = np.round(own * 1e6).astype(np.int64)
        for (x, y) in self.tiles_():
            fc = self.faced(x, y); X, Y = x * 16, y * 16; q = lambda k: self.q(x, y, salt + k); have = []
            for (lo, hi, m, surf, j) in ((((0.5, 12.5, n[0], self.face, 0), (-6.2, -0.4, n[1], self.up, 1))) if fc else ((-6.5, 6.5, n[0], self.up, 2),)):
                k = (slice(Y - 9, Y + 17), slice(X - 2, X + 18)); w = ok[k] & surf[k] & (cx[k] > X + 1.5) & (cx[k] < X + 14.5) & (cy[k] > Y + lo) & (cy[k] < Y + hi); who, first, count = np.unique(ids[k][w], return_index=True, return_counts=True); big = count >= least; who, first = who[big], first[big]
                if not len(who): continue
                c_, d_ = cx[k][w][first], cy[k][w][first]; ax, ay = X + 5 + 6 * q(1 + j), Y + (lo + hi) / 2 + (hi - lo) * 0.24 * (q(5 + j) - 0.5) * 2; r_ = np.array([float(H(np.float32(i % 9973), np.float32(i // 9973), 5801)) for i in who]); order = np.argsort(((c_ - ax) ** 2 + ((d_ - ay) * 1.2) ** 2) if near else r_); m0 = 0
                for z in order:
                    if m0 >= m: break
                    if apart and any(np.hypot(c_[z] - a, d_[z] - b) < apart for (a, b) in have): continue
                    have.append((c_[z], d_[z])); m0 += 1; got[k] |= w & (ids[k] == who[z])
        return got

    def four(self, size=6.8):
        self.begun(); X, Y = self.X, self.Y; k_ = np.where(self.face, 1.10, 1.40); of = pieces(X, Y * 1.10, size, 5702, 0.98, 0.3); ot = pieces(X, Y * 1.40, size, 5712, 0.98, 0.3); own, e, u, v = [np.where(self.face, of[i], ot[i]) for i in (0, 2, 5, 6)]; v = v / k_; cx, cy = X + 0.5 - u, Y + 0.5 - v; ok = self.wall & ~self.joint & ~self.foot & ~self.brim; M = self.tidy(self.chosen(own, cx, cy, ok, (2, 1), 600, 7.4, False, 14), 5)
        for (x, y) in self.tiles_():                                                                         # (and a crumb or two beside them)
            fc = self.faced(x, y); q = lambda k: self.q(x, y, 640 + k); near = cv2.dilate(M.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0
            for k in range(2):
                for go in range(30):
                    a, b = int(x * 16 + 2 + 11 * q(100 * k + 2 * go)), int(y * 16 + ((1 + 11 * q(100 * k + 1 + 2 * go)) if fc else (-6 + 12 * q(100 * k + 1 + 2 * go)))); s = (slice(b, b + 2), slice(a, a + 2 + (k == 0)))
                    if ok[s].all() and not near[s].any(): M[s] = True; M[b + 1, a + 1 + (k == 0)] = k == 1; break
        a = (number(own, 6) - 0.5) * 1.2; line = u * (0.72 + 0.3 * a) + v * (0.70 - 0.3 * a) + (number(own, 8) - 0.5) * 2.4; T = np.where(line < -0.4, 4, np.where(line < 2.2, 3, 2)); T = np.where((np.abs(line + 0.4) < 0.5) & (number(own, 9) < 0.5), 5, T); n, w, s, e_ = self.shade(M); T = np.where(n & w, 2, np.where(n | w, np.minimum(T, 3), T)); self.T[M] = T[M]; self.M |= M; self.done(1.22, 0.80)

    def five(self, size=5.0):
        self.begun(); X, Y = self.X, self.Y; g = self.face; k_ = np.where(g, 1.05, 1.45); of = pieces(X, Y * 1.05, size, 4741, 0.95, 0.7); ot = pieces(X, Y * 1.45, size, 4751, 0.95, 0.5); own, e, dx, dy, u, v = [np.where(g, of[i], ot[i]) for i in (0, 2, 3, 4, 5, 6)]; v = v / k_; cx, cy = X + 0.5 - u, Y + 0.5 - v; ok = self.wall & ~self.brim & ~self.foot; cell = self.chosen(own, cx, cy, ok, (6, 3), 620, 0.0, True, 5); metal = cell & (e > np.where(g, 0.55, 0.42)) & (number(own, 3) < 0.76); metal = self.tidy(metal, 5)
        close = cv2.dilate(metal.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0; crack = cell & ~metal & close & (e < np.where(g, 0.62, 0.45)); now = np.maximum(self.lum, 4); base = np.where(g, 1.03 * np.median(self.lum[self.face & (self.lum > 5)]), 80.0 * np.clip(self.sees * 1.05, 0, 1)); self.K = np.where(crack, np.minimum(0.54 * base / now, 1.0), self.K)
        way = number(own, 5); a = (number(own, 6) - 0.5) * 1.4; line = u * (0.7 + 0.3 * a) + v * (0.7 - 0.3 * a) + (number(own, 8) - 0.5) * 1.6; T = np.where(way < 0.60, 3.0, np.where(way < 0.80, 4.0, 2.0)); T = np.where(line < -0.9, T + 1, np.where(line > 1.6, T - 1, T)); self.T[metal] = np.clip(T, 1, 5)[metal]; self.M |= metal; self.free &= ~crack; self.done(1.20, 1.0)


WAYS = [("1   small nubs, close together", "one"), ("2   nuggets wedged between the stones", "two"), ("3   run into the cracks", "three"), ("4   cut flush with the stone", "four"), ("5   broken up: small stones, some of copper", "five")]


def scene(how, rock="stone", metal="copper"):
    c = Ore(rock, metal, how); return c.lit(view=(0, 0, 336, 272), torch=((3.9, 6.4), (12.0, 8.3)), dig=(15.62, 10.05, "West", 5, "stone"), ambient=(0.46, 0.46, 0.54), lamps=((6.6 * 16, 5.4 * 16, 6.5, (1.0, 0.90, 0.76), 0.62),))


def close(how, **k):
    """Three blocks of a wall, and one that stands alone."""
    im = scene(how, **k); a, b = O.big(im[22:70, 74:138], 10), O.big(im[134:182, 212:260], 10); o = O.Image.new("RGB", (a.width + b.width + 10, a.height), (20, 18, 26)); o.paste(a, (0, 0)); o.paste(b, (a.width + 10, 0)); return o


def strip(how, rock="stone", metal="copper", scale=8):
    """Nine blocks side by side, no two alike."""
    c = Ore(rock, metal, how, {(x, y) for x in range(3, 12) for y in (8, 9)}, "oredig-0"); c.still(); return O.big(c.picture(44, 126, 152, 36, 0.0, [], [(120, 172, 13.0, (1.0, 0.86, 0.68), 1.0)], (0.46, 0.46, 0.54), day=0.0, bloom=0.15), scale)


if __name__ == "__main__":
    ways = [w for w in WAYS if len(ARGS) < 3 or w[1] in ARGS[2:]]; what = ARGS[1] if len(ARGS) > 1 else "close"
    if what == "close": O.titled([(n, close(h)) for n, h in ways], 1, 16, 58, 38).save(ARGS[0])
    if what == "cave": O.titled([(n, O.big(scene(h)[14:176, 56:292], 5)) for n, h in ways], 1, 16, 54, 36).save(ARGS[0])
    if what == "strip": O.titled([(n, strip(h)) for n, h in ways], 1, 10, 40, 26).save(ARGS[0])
