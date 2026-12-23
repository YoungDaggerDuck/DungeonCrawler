# The Painted Cave (milestone 20: something the lead wanted to explore). Whoever lived here long ago painted the bare rock of its floor with ochre, charcoal and chalk: a herd, birds, a
# water hole, a sun. The paintings stand still in the dark. In the light of a torch they move, and only there; so whoever walks with a torch has a herd running beside them.
#
# The painting breaks off where the rock is bare, and the herd stops there: a painted thing can only go where there is paint. By the bare place lies a pool of wet ochre. Whoever has stepped
# in it paints with their feet, and the herd goes along the line they leave. Led to the water hole, they drink, the painted sun is lit, every picture in the cave wakes, and one of the birds
# comes up off the rock. It lives in the light of whoever carries it.
#
# How it looks like paint: a picture is laid through the grain of the rock, and the grain stays where it is while the picture goes over it.
#
#   python3 -I tools/mockups/wonder_painted.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from brush import spline  # noqa: E402

LONG, FPS = 36.0, 24
RED, OCHRE, GOLD, COAL, CHALK, BLUE = [np.array(hexc(c), np.float32) for c in ("#9c3a22", "#c4682c", "#e0a040", "#2a1c1c", "#ecdcc0", "#5a8296")]
POOL = (330.0, 292.0)
WATER = (586.0, 262.0)
SUN = (560.0, 134.0)
PATH = [(0, (208, 470)), (3.2, (206, 292)), (4.0, (206, 268)), (5.2, (206, 268)), (8.4, (330, 262)), (9.8, (330, 262)), (10.6, (330, 290)), (11.8, (330, 292)), (12.6, (366, 268)), (13.2, (388, 236)), (13.9, (412, 210)), (14.5, (438, 195)), (15.1, (466, 189)), (15.7, (492, 196)), (16.3, (513, 213)), (16.9, (529, 236)), (17.5, (541, 262)), (18.4, (548, 300)), (19.4, (520, 316)), (25.2, (520, 316)), (26.6, (462, 290)), (60, (462, 290))]
WET = (11.4, 17.7)                                                                # from when to when his feet are wet
HOMES = [(172, 214), (124, 236), (216, 188), (150, 262), (104, 196), (190, 238), (138, 170)]
KINDS = ["horse", "horse", "deer", "ox", "deer", "horse", "horse"]
TINTS = [OCHRE, GOLD, RED, COAL * 0.6 + RED * 0.55, OCHRE, RED, OCHRE * 0.6 + GOLD * 0.4]
DRINK = [(540, 238), (524, 262), (556, 218), (534, 286), (636, 240), (640, 266), (622, 290)]
WAKE = 23.6
FREE = 27.6                                                                     # when the bird comes up off the rock


# ------------------------------------------------------------------------------------------------------------ how a beast is drawn

HORSE = dict(body=[(-17, 21), (-13, 24), (-4, 22.5), (5, 23.5), (11, 29), (16, 34.5), (19, 34.5), (22, 31), (26.5, 27), (25.5, 24.6), (21.5, 25.4), (18, 26.5), (15.5, 21), (13, 14.5), (6, 11.5), (-3, 10.5), (-10, 12.5), (-16, 14.5), (-18.5, 18)],
             drink=[(-17, 21), (-13, 24), (-4, 22.5), (6, 23.5), (14, 22), (20, 17), (23.5, 11.5), (27, 6), (29, 2.2), (27.5, 0), (24.6, 0.6), (21, 4.4), (17.6, 6.2), (15, 9.5), (11, 11), (6, 11), (-3, 10.5), (-10, 12.5), (-16, 14.5), (-18.5, 18)],
             hips=((-13, 15), (10, 14)), leg=(7.5, 7.5), size=1.0)
DEER = dict(body=[(-15, 21), (-11, 23), (-3, 21.5), (6, 22), (11, 28), (14, 34), (17, 35), (20, 32.5), (24, 29.5), (23.4, 27.8), (19.5, 28.2), (17, 28.4), (15, 21), (12, 15.5), (5, 13.5), (-4, 13.2), (-10, 14.5), (-14, 16), (-16.4, 19)],
            drink=[(-15, 21), (-11, 23), (-3, 21.5), (6, 22.5), (13, 20), (18, 14.5), (21, 10), (25, 5), (26.4, 2), (24.6, 0.4), (21.6, 1.6), (18, 5.6), (15, 8), (12, 13), (5, 13.5), (-4, 13.2), (-10, 14.5), (-14, 16), (-16.4, 19)],
            hips=((-12, 16), (9, 16)), leg=(8.5, 8.5), size=1.0)
OX = dict(body=[(-20, 20), (-16, 24), (-6, 23.5), (4, 28), (11, 29.5), (17, 27.5), (22, 25), (27, 19), (28, 15.4), (25, 14), (20, 16.5), (16, 14), (11, 10), (3, 9), (-5, 9), (-12, 11.5), (-18, 13.5), (-21, 17)],
          drink=[(-20, 20), (-16, 24), (-6, 23.5), (4, 28), (12, 28), (19, 24), (24, 18), (28, 11), (29.4, 5), (27.6, 2), (24, 2.4), (21, 6), (17.6, 7.4), (14, 7.6), (9, 9), (3, 9), (-5, 9), (-12, 11.5), (-18, 13.5), (-21, 17)],
          hips=((-15, 13), (12, 13)), leg=(6.5, 6.5), size=1.12)
KIND = {"horse": HORSE, "deer": DEER, "ox": OX}
W0, O0 = 88, 44
MADE = {}


def beast(kind, phase, tilt, left, down):
    """
    A beast from the side as the old ones drew them: a great body on thin legs, thick strokes of coal along its back and belly, its flank rubbed on in ochre and left thin in the middle.
    Gives how thick each thing lies: the ochre, the coal, the chalk.
    """
    k = (kind, int(phase * 12) % 12, int(round(tilt * 8)), left, down)
    if k in MADE: return MADE[k]
    q, B = KIND[kind], [np.zeros((W0, W0), np.uint8) for _ in range(3)]
    a = tilt if not left else -tilt
    def on(pts):
        P = np.array(pts, float) * q["size"]; x, y = P[:, 0], -(P[:, 1] - 14)
        X, Y = x * np.cos(a) - y * np.sin(a), x * np.sin(a) + y * np.cos(a)
        return np.stack([(-X if left else X) + O0, Y + O0 - 14 + 8], 1)
    def stroke(m, pts, w=1): cv2.polylines(m, [np.round(on(pts)).astype(np.int32)], False, 255, w)
    f = k[1] / 12 * 2 * np.pi
    (hx, hy), (sx, sy) = q["hips"]; u, l = q["leg"]
    bob = 0 if down else 1.4 * np.sin(f * 2) * 0.6
    for n, (x, y, off, far) in enumerate(((hx + 2.6, hy, 0.6, 1), (sx + 2.2, sy, 3.6, 1), (hx, hy, 0.0, 0), (sx, sy, 3.0, 0))):
        if down: t1, t2 = (-0.05, 0.12)[n % 2] + 0.16 * far, 0.0
        else: t1 = 0.95 * np.sin(f + off); t2 = t1 - 0.75 - 0.65 * np.cos(f + off) if n % 2 == 0 else t1 - 0.35 - 0.75 * np.cos(f + off) * (np.cos(f + off) > 0)
        k1 = (x + u * np.sin(t1), y - u * np.cos(t1) + bob); k2 = (k1[0] + l * np.sin(t2), k1[1] - l * np.cos(t2))
        stroke(B[1], [(x, y + bob), k1], 2 if not far else 1); stroke(B[1], [k1, k2], 1); stroke(B[1], [k2, (k2[0] + 1.6, k2[1])], 1)
    P = spline(on([(x, y + bob) for x, y in q["drink" if down else "body"]]), True, 6)
    body = np.zeros_like(B[0]); cv2.fillPoly(body, [np.round(P).astype(np.int32)], 255); body = body > 0
    B[1][body] = 0; B[0][body] = 255
    yy, xx = np.mgrid[0:W0, 0:W0]
    B[1][body & (~shifted(body, 0, 1) | ~shifted(body, 1 if not left else -1, 0))] = 255; B[1][body & ~shifted(body, 0, -1)] = 255
    B[1][body & ~shifted(body, 0, 2) & ((xx + yy) % 5 != 0)] = 210
    dt = cv2.distanceTransform(body.astype(np.uint8), cv2.DIST_L2, 5); belly = body & (dt > 3.2) & (yy > np.nonzero(body.any(1))[0].mean())
    B[2][belly] = 150
    if down: head = [(20, 10), (24, 3)]
    if kind == "horse":
        stroke(B[1], [(4, 23.5 + bob), (10, 29 + bob), (15, 35 + bob)] if not down else [(5, 23.5), (13, 22.4), (19, 17.6), (22.5, 12.4)], 3); stroke(B[1], [(-17.5, 20 + bob), (-22, 18 + bob + 2 * np.sin(f)), (-26, 12 + bob + 3 * np.sin(f))] if not down else [(-17.5, 20), (-20, 15), (-20.5, 8)], 2)
    elif kind == "deer":
        o = [(15, 34.5 + bob)] if not down else [(19.5, 12.4)]; X, Y = o[0]; r = 0.0 if not down else -0.75
        tw = lambda x, y: (X + x * np.cos(r) - y * np.sin(r), Y + x * np.sin(r) + y * np.cos(r))
        for beam in ([(0, 0), (-3, 4), (-6, 9), (-6, 15), (-3, 19)], [(-1.5, 2.5), (2.5, 5)], [(-5, 8), (-1, 11)], [(-6, 13), (-2, 15)], [(1.5, 0), (1, 5), (3.5, 11), (7, 15)], [(1.8, 7), (6, 9)]): stroke(B[1], [tw(*p) for p in beam], 1)
        stroke(B[2], [(-16, 20 + bob), (-18, 18 + bob)], 2)
    else:
        X, Y, r = (21, 25.5 + bob, 0.0) if not down else (24, 17, -0.75)
        tw = lambda x, y: (X + x * np.cos(r) - y * np.sin(r), Y + x * np.sin(r) + y * np.cos(r))
        for beam in ([(0, 0), (4, 1.5), (7, 5), (6, 9)], [(-2, 1), (1.5, 4), (3, 8), (1, 11.5)]): stroke(B[1], [tw(*p) for p in beam], 1)
        stroke(B[1], [(-20, 19 + bob), (-24, 14 + bob), (-24, 8 + bob)], 1)
    ex = (20.0, 31.5 + bob) if kind != "ox" else (22.5, 21.0 + bob)
    if not down: X, Y = np.round(on([ex])[0]).astype(int); B[1][Y, X] = 255
    MADE[k] = [b.astype(np.float32) / 255 for b in B]
    return MADE[k]


def bird(f, size=1.0, turn=0.0):
    """A bird seen from above or below, as nobody could say: a cross of a body and two long bent wings."""
    m = np.zeros((40, 40), np.uint8)
    w = 0.68 + 0.32 * np.sin(f)
    c, s = np.cos(turn), np.sin(turn)
    def on(P): P = np.array(P, float) * size; return np.round(np.stack([P[:, 0] * c - P[:, 1] * s + 20, P[:, 0] * s + P[:, 1] * c + 20], 1)).astype(np.int32)
    for sd in (-1, 1): cv2.fillPoly(m, [on([(3.4, 0), (3.6, sd * 3 * w), (2.6, sd * 7 * w), (-0.6, sd * 11 * w), (-5.6, sd * 14 * w), (-9, sd * 14.6 * w), (-5.0, sd * 11 * w), (-2.2, sd * 7.4 * w), (-1.4, sd * 3.4 * w), (-2, 0)])], 255)
    cv2.fillPoly(m, [on([(7.4, 0), (4.4, 1.7), (-2, 1.5), (-6, 1.2), (-11, 3.6), (-7.6, 0), (-11, -3.6), (-6, -1.2), (-2, -1.5), (4.4, -1.7)])], 255)
    return m > 0


HAND = ["..1.1......", "..1.1.1....", "1.1.1.1....", "1.1.1.1....", "1.1.1.1....", "1111111....", "1111111..11", "1111111.11.", "111111111..", ".1111111...", ".111111....", "..1111....."]


# ------------------------------------------------------------------------------------------------------------ the place

class Painted(Place):
    def __init__(self):
        super().__init__("painted")
        floor = self.area(self.at_("j"))
        d = cv2.distanceTransform(floor.astype(np.uint8), cv2.DIST_L2, 5)
        X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32)
        u = d + 24 * (field(X, Y, 26, 3) - 0.5) + 10 * (field(X, Y, 9, 4) - 0.5)
        shelf = floor & (u > 20) & ~(np.hypot((X - 206) / 46, (Y - 424) / 66) + 0.5 * (field(X, Y, 18, 8) - 0.5) < 1); self.shelf = shelf
        n = field(X, Y * 1.3, 44, 5) * 0.65 + field(X, Y * 1.3, 15, 6) * 0.35
        R = ramp("#6e4a3c", "#8a5f48", "#a07256", "#b28566", "#c29a7a")
        t = 1.0 + np.clip((n - 0.32) * 6.0, 0, 2.2); self.img[shelf] = tones(R, t)[shelf]
        for k in range(5):                                                         # long cracks, few
            x, y = 90 + 560 * h(k, 1, 31), 90 + 260 * h(k, 2, 31); a = h(k, 3, 31) * 3 - 1.5; P = []
            for _ in range(9): P.append((x, y)); a += (h(len(P), k, 32) - 0.5) * 1.1; x += np.cos(a) * 11; y += np.sin(a) * 7
            m = np.zeros((self.H, self.W), np.uint8); cv2.polylines(m, [np.round(P).astype(np.int32)], False, 255, 1); m = (m > 0) & shelf
            self.img[m] = np.asarray(R[0]) * 0.72; q = shifted(m, 0, 1) & shelf & ~m; self.img[q] = np.asarray(R[4])
        e = shelf & ~shifted(shelf, 0, 1); self.img[e] = np.asarray(R[4]); e = shifted(shelf, 0, 1) & floor & ~shelf; self.img[e] *= 0.62; e = shifted(shelf, 0, 2) & floor & ~shelf; self.img[e] *= 0.8
        self.raw = shelf & (np.abs(X - 420 - 26 * np.sin(Y / 40)) < 72 + 20 * field(X, Y, 14, 9))                       # where the painted skin of the rock has come away
        g_ = tones(ramp("#4a3c42", "#574850", "#64545a", "#746468"), 0.5 + field(X, Y * 1.4, 30, 14) * 2.4); self.img[self.raw] = g_[self.raw]
        e = self.raw & (~shifted(self.raw, 1, 0) | ~shifted(self.raw, 0, 1)) & shelf; self.img[e] *= 0.62; e = self.raw & (~shifted(self.raw, -1, 0) | ~shifted(self.raw, 0, -1)) & shelf; self.img[e] = np.asarray(hexc("#c29a7a"))
        self.grain = np.clip(0.55 + 0.75 * (field(X, Y, 3.2, 21) * 0.5 + field(X, Y, 9, 22) * 0.5) - 0.34 * (specks(self.xx, self.yy, 23) > 0.80), 0.10, 1.0) * shelf; self.grain[self.raw] *= 0.92
        self.stone[:] = True
        self.lie(); self.run(); self.still()

    def rub(self, img, m, colour, a=0.9, q=None):
        """Rubs a colour on the rock, through its grain. `m` how thick."""
        g = self.grain if q is None else self.grain[q]
        k = np.clip(m * a * g, 0, 1)[..., None]; img[:] = img * (1 - k) + colour * k

    def lie(self):
        """What never moves: hands, rows of dots, the water hole, and the bed of the pool."""
        rng = np.random.default_rng(5); X, Y = self.xx.astype(np.float32), self.yy.astype(np.float32)
        for (x, y, c, fl) in ((254, 322, RED, 0), (272, 336, OCHRE, 1), (238, 340, COAL, 0), (290, 322, RED, 0), (166, 330, OCHRE, 1), (150, 318, RED, 0), (134, 334, COAL, 1), (660, 192, RED, 0), (676, 206, OCHRE, 1)):
            r = np.hypot(X - x, (Y - y) * 0.9); m = np.clip(1.25 - r / 11, 0, 1) * (0.55 + 0.45 * (specks(self.xx, self.yy, int(x)) > 0.35))
            for j, row in enumerate(HAND):
                for i, ch in enumerate(row[::-1] if fl else row):
                    if ch == "1": m[int(y) - 6 + j, int(x) - 5 + i] = 0
            self.rub(self.img, m, c, 0.95)
        for (x0, y0, x1, y1, n, c) in ((96, 150, 236, 126, 15, RED), (100, 290, 196, 300, 11, COAL), (612, 112, 668, 160, 8, RED)):
            for k in range(n):
                x, y = x0 + (x1 - x0) * k / (n - 1), y0 + (y1 - y0) * k / (n - 1) + 5 * np.sin(k * 0.9)
                self.rub(self.img, (np.hypot(X - x, Y - y) < 2.3).astype(np.float32), c, 1.0)
        r = np.hypot((X - WATER[0]) / 40, (Y - WATER[1]) / 22); a = np.arctan2(Y - WATER[1], X - WATER[0]); self.water = (r, a)
        self.rub(self.img, (r < 1).astype(np.float32), BLUE, 0.85)
        for q, c in ((1.0, CHALK), (0.16, CHALK)): self.rub(self.img, (np.abs(r - q) < 0.05).astype(np.float32), c, 1.1)
        r = np.hypot((X - POOL[0]) / 19, (Y - POOL[1]) / 10.5) + 0.10 * np.sin(np.arctan2(Y - POOL[1], X - POOL[0]) * 3 + 1); m = r < 1
        self.img[m] = RED * 0.80; self.img[m & (r < 0.72)] = RED * 1.02; e = m & ~shifted(m, 0, 1); self.img[e] = RED * 0.5; q = m & (np.abs(Y - POOL[1] + 3 - 0.1 * (X - POOL[0])) < 0.6) & (np.abs(X - POOL[0] + 4) < 7); self.img[q] = CHALK
        e = shifted(m, 0, 1) & ~m; self.img[e] = np.asarray(hexc("#c29a7a")); self.pool = m

    def run(self):
        """The herd for the whole film: beside the light while there is paint, along the wet line after that, and to the water."""
        N = int(LONG * FPS) + 2; self.pos = np.zeros((N, 7, 2)); self.ran = np.zeros((N, 7)); self.down = np.zeros((N, 7), bool)
        ts = np.arange(WET[0] + 0.6, WET[1], 1 / 60); L = np.array([along(t, *PATH) for t in ts]); s = np.r_[0, np.cumsum(np.hypot(*np.diff(L, axis=0).T))]; self.line = L
        P = np.array(HOMES, float); gone = np.zeros(7); on = np.full(7, -1.0); dist = np.zeros(7)
        for n in range(N):
            t = n / FPS; who = np.array(along(t, *PATH)); old = P.copy()
            for i in range(7):
                near = np.hypot(*(who - P[i])) < 118 or t > WAKE
                if on[i] < 0:
                    want = np.array([np.clip(who[0] - 26 - 21 * (i % 4) + 8 * (i > 3), HOMES[i][0], 302 - 15 * i), HOMES[i][1] + 8 * np.sin(i * 2.1)]) if t > 4.6 else np.array(HOMES[i], float)
                    if near:
                        v = want - P[i]; far = np.hypot(*v); P[i] += v / max(far, 1e-3) * min(far, 62 / FPS)
                    if t > 12.4 + 0.55 * i:                                             # the line begins: go to its beginning
                        v = L[0] - P[i]; far = np.hypot(*v); P[i] += v / max(far, 1e-3) * min(far, 92 / FPS)
                        if far < 5: on[i] = 0.0
                elif on[i] < s[-1] - 34 - i * 2:
                    lead = s[min(len(s) - 1, max(0, int((t - ts[0]) * 60)))] - 30
                    ahead = min([on[j] for j in range(i) if on[j] >= 0] + [1e9]) if i else 1e9
                    on[i] = max(on[i], min(on[i] + 88 / FPS, lead, ahead - 24 if ahead < s[-1] - 60 else 1e9)); k = np.array([np.interp(on[i], s, L[:, 0]), np.interp(on[i], s, L[:, 1])]); P[i] = P[i] * 0.55 + (k + np.array([0, 3 * np.sin(i * 2.4)])) * 0.45
                else:
                    v = np.array(DRINK[i], float) - P[i]; far = np.hypot(*v)
                    if i >= 4 and P[i][0] < 610: v = np.array([612.0, 226 + 4 * i - 16]) - P[i]; far = np.hypot(*v) + 9            # round the far side of the water
                    P[i] += v / max(far, 1e-3) * min(far, 80 / FPS)
                    if far < 1.5: self.down[n, i] = True
            dist += np.hypot(*(P - old).T); self.pos[n], self.ran[n] = P, dist
        # each looks where it goes
        self.left = np.zeros((N, 7), bool)
        for i in range(7):
            l = False
            for n in range(N):
                dx = self.pos[min(N - 1, n + 4), i, 0] - self.pos[max(0, n - 4), i, 0]
                if abs(dx) > 1.2: l = dx < 0
                if self.down[n, i]: l = DRINK[i][0] > WATER[0]
                self.left[n, i] = l


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH)
    n = min(int(t * FPS), len(p.pos) - 1)
    cx = key(t, (0, 250.0), (4.0, 240.0), (8.4, 330.0), (11.5, 340.0), (15.0, 440.0), (18.0, 500.0)); cy = key(t, (0, 330.0), (4.0, 230.0), (8.4, 236.0), (11.5, 236.0), (15.0, 206.0), (18.0, 222.0), (22.0, 238.0), (60, 238.0))
    x0, y0 = int(np.clip(cx - w / 2, 0, p.W - w)), int(np.clip(cy - high / 2, 0, p.H - high))
    wake = float(np.clip((t - WAKE) * 260, 0, 900)); live = float(ease((t - WAKE) / 1.2))

    def paint(v):
        g = v.p.grain[v.q]; sl = v.p.shelf[v.q]
        X, Y = v.xx, v.yy
        got = np.clip((wake - np.hypot(X - SUN[0], Y - SUN[1])) / 40, 0, 1) if live > 0 else np.zeros_like(g)
        def rub(m, c, a=0.9, gl=0.0, q=None):
            G = g if q is None else g[q]; I = v.img if q is None else v.img[q]
            k = np.clip(m * a * np.maximum(G, 0.62 * (m > 0) * live), 0, 1)[..., None]; I[:] = I * (1 - k) + c * k
            W_ = v.glow if q is None else v.glow[q]; W_[:] = np.maximum(W_, (k[..., 0] * gl * (got if q is None else got[q])))
        lit = lambda a, b: np.hypot(a - x, b - y) < 112 or wake > np.hypot(a - SUN[0], b - SUN[1])
        # the sun: a disc of gold, and rays round it that are red; awake it turns
        r, a = np.hypot(X - SUN[0], (Y - SUN[1]) * 1.12), np.arctan2((Y - SUN[1]) * 1.12, X - SUN[0]) + (t * 0.35 if live else 0)
        rub((r < 17).astype(np.float32), GOLD, 1.0, 0.95); rub((np.abs(r - 17.5) < 1.3).astype(np.float32), RED, 1.0, 0.7); rub((np.abs(r - 9) < 0.9).astype(np.float32), RED, 0.9, 0.7)
        rays_ = (r > 21) & (r < 30 + 4 * (np.sin(a * 6) > 0) + (3 * np.sin(t * 3 + a * 2) if live else 0)) & (np.abs(np.mod(a, np.pi / 8) - np.pi / 16) * r < 1.5)
        rub(rays_.astype(np.float32), OCHRE, 1.0, 0.9)
        # rings on the painted water run while there is light on it
        r, a = v.p.water[0][v.q], v.p.water[1][v.q]
        go = t * 0.35 if lit(*WATER) else 0
        rub(((np.mod(r * 3.2 - go, 1) < 0.20) & (r < 0.94) & (np.mod(a * 9 / np.pi + np.floor(r * 3.2 - go), 2) < 1.35)).astype(np.float32), CHALK, 0.85, 0.6)
        # the line his feet leave
        L = v.p.line; m = int(np.clip((t - WET[0] - 0.6) * 60, 0, len(L)))
        if m > 6:
            M = np.zeros((v.H, v.W), np.uint8); cv2.polylines(M, [np.round(L[:m:3] - [v.x0, v.y0]).astype(np.int32)], False, 255, 6)
            thin = 0.80 + 0.35 * specks(X // 2, Y // 2, 41); v.img[M > 0] = (v.img * (1 - 0.70 * thin[..., None]) + RED * 1.12 * 0.70 * thin[..., None])[M > 0]
            for k in range(0, m, 13):
                a0, b0 = L[k]; s = 2.5 if (k // 13) % 2 else -2.5
                j = np.hypot(X - a0 - s, (Y - b0) * 1.3) < 2.4; v.img[j] = RED * 0.86
            v.glow = np.maximum(v.glow, (M > 0) * 0.42 * got)
        # folk: they stand in a row, and dance once the sun is up
        for k in range(8):
            a0, b0 = 526 + 18 * k + (4 * np.sin(t * 2.2 + 0.4) if live else 0), 349 + 3 * np.sin(k * 1.3) - (3.2 * abs(np.sin(t * 5 + k * 0.8)) if live else 0)
            M = np.zeros((v.H, v.W), np.uint8); X_, Y_ = a0 - v.x0, b0 - v.y0; s = np.sin(t * 5 + k * 0.8) if live else (k % 2) * 2 - 1
            ln = lambda *P: cv2.polylines(M, [np.round([(X_ + a, Y_ + b) for a, b in P]).astype(np.int32)], False, 255, 1)
            ln((0, -14), (0, -6)); ln((1, -14), (1, -6)); ln((0, -6), (-3 - s, -3), (-4 + s, 1)); ln((1, -6), (4 - s, -3), (4 + s, 1)); ln((-6, -14 - 3 * s), (-3, -11), (0, -13), (4, -11), (7, -14 + 3 * s)); cv2.circle(M, (int(round(X_)), int(round(Y_ - 17))), 2, 255, -1)
            rub((M > 0).astype(np.float32), COAL if k % 3 else RED, 1.15, 0.30)
        # birds: a flock by the sun, still until it is lit
        for k in range(15):
            a = k * 0.42 + (t - WAKE) * 0.55 * (live > 0) * live; R_ = 62 + 30 * h(k, 1, 51) + 16 * live
            if k == 4 and t > FREE: continue
            a0, b0 = 602 + np.cos(a) * R_ * 0.98, SUN[1] + 62 + np.sin(a) * R_ * 0.80
            m_ = bird(t * 9 + k if live else k * 1.3, 0.72 + 0.25 * h(k, 2, 51), a + np.pi / 2 if live else 0.3 + 0.5 * h(k, 3, 51) - 0.6)
            q = place(v, m_, a0, b0)
            if q: m_ = m_.copy(); m_[q[1]] &= (sl & ~v.p.raw[v.q])[q[0]]                           # nor a bird, where the rock is bare
            stamp(v, rub, m_.astype(np.float32), a0, b0, CHALK if k % 3 == 0 else COAL if k % 3 == 1 else RED, 1.1, 0.55)
        # the herd
        for i in sorted(range(7), key=lambda i: p.pos[n, i, 1]):
            a0, b0 = p.pos[n, i]; e = min(len(p.pos) - 1, n + 5); s = max(0, n - 5)
            dx, dy = p.pos[e, i] - p.pos[s, i]; moves = np.hypot(dx, dy) > 1.0
            tilt = float(np.clip(np.arctan2(dy, abs(dx) + 4), -0.5, 0.5)) if moves else 0.0
            B = beast(KINDS[i], p.ran[n, i] / 46 + i * 0.31, tilt if moves else 0.0, bool(p.left[n, i]), bool(p.down[n, i]))
            q = place(v, B[0], a0, b0)
            if q is None: continue
            (sv, sb) = q
            rub(B[0][sb], TINTS[i], 1.12, 0.62, sv); rub(B[2][sb], CHALK * 0.6 + TINTS[i] * 0.4, 0.55, 0.62, sv); rub(B[1][sb], COAL, 1.35, 0.0, sv)

    def air(v):
        if t > FREE:                                                                 # the bird, up off the rock: still a painting, and in the air
            u = t - FREE; k = float(ease(u / 2.4)); a = -0.9 + u * 1.75
            sx, sy = 548, 188
            tx, ty = x + np.cos(a) * 44, y - 34 + np.sin(a) * 21; hi = 26 * k
            bx, by = sx + (tx - sx) * k, sy + (ty - sy) * k
            bx2, by2 = sx + (x + np.cos(a + 0.05) * 44 - sx) * k, sy + (y - 34 + np.sin(a + 0.05) * 21 - sy) * k
            m = bird(t * 9, 1.35, float(np.arctan2(by2 - by, bx2 - bx))); ys, xs = np.nonzero(m)
            for a_, b_ in zip(ys, xs):
                U, V = int(bx) + b_ - 20 - v.x0, int(by + hi) + a_ - 20 - v.y0
                if 0 <= U < v.W and 0 <= V < v.H: v.out[V, U] *= 0.55
            e = m & ~shifted(m, 0, -1); i_ = m & shifted(m, 0, -2) & shifted(m, 0, 2) & shifted(m, 2, 0) & shifted(m, -2, 0)
            for a_, b_ in zip(ys, xs):
                U, V = int(bx) + b_ - 20 - v.x0, int(by) + a_ - 20 - v.y0
                if 0 <= U < v.W and 0 <= V < v.H: v.out[V, U] = RED * 1.35 if e[a_, b_] else GOLD * 1.12 if not i_[a_, b_] else CHALK
            for q in range(34):                                                       # it sheds a little of its colour as it goes
                z = (h(q, 1, 61) + t * 0.7) % 1; tt = u - z * 1.1
                if tt < 0: continue
                kk = float(ease(tt / 2.4)); aa = -0.9 + tt * 1.75
                add(v, sx + (x + np.cos(aa) * 44 - sx) * kk + (h(q, 2, 61) - 0.5) * 8, sy + (y - 34 + np.sin(aa) * 21 - sy) * kk + z * 9 + (h(q, 3, 61) - 0.5) * 6, GOLD, 0.9 * (1 - z))
        if 10.7 < t < 11.5: 
            for q in range(14): z = t - 10.7; an = h(q, 1, 71) * 6.28; add(v, POOL[0] + np.cos(an) * 26 * z, POOL[1] + np.sin(an) * 12 * z - 34 * z + 70 * z * z, RED * 1.3, 1 - z)
        motes(v, 34, 3, (x - 90, y - 80, x + 90, y + 50), (255, 196, 120), 6, 6, 0.45)
        if live: motes(v, 60, 6, (SUN[0] - 190, SUN[1] - 60, SUN[0] + 100, SUN[1] + 190), (255, 206, 120), 9, 6, 0.7 * live)
    flick = 0.92 + 0.05 * np.sin(t * 11) + 0.04 * np.sin(t * 17.3)
    lamps = [(x, y - 6, 10.5, (1.30, 0.92, 0.58), 1.02 * flick)]
    if live: lamps += [(SUN[0], SUN[1], 15.0, (1.25, 0.88, 0.46), 0.80 * live), (WATER[0] - 60, WATER[1] + 30, 11.0, (1.05, 0.80, 0.56), 0.40 * live)]
    im = p.picture(x0, y0, w, high, t, [(y + 1, f, x, y, None, True)], lamps, (0.14, 0.12, 0.165), paint=paint, air=air, bloom=0.22)
    return im * fades(t, LONG)


def place(v, B, a, b):
    """Where a stamp with its middle at (a, b) falls in the window, and which part of it."""
    X, Y = int(round(a)) - B.shape[1] // 2 - v.x0, int(round(b)) - B.shape[0] // 2 - v.y0
    x0, y0, x1, y1 = max(0, X), max(0, Y), min(v.W, X + B.shape[1]), min(v.H, Y + B.shape[0])
    return None if x1 <= x0 or y1 <= y0 else ((slice(y0, y1), slice(x0, x1)), (slice(y0 - Y, y1 - Y), slice(x0 - X, x1 - X)))


def stamp(v, rub, m, a, b, c, k, gl):
    q = place(v, m, a, b)
    if q: rub(m[q[1]], c, k, gl, q[0])


SAID = [(0.5, 3.8, "The Painted Cave", "Somebody was here, long ago."), (5.2, 8.6, "They move in your light", "And only there."), (8.9, 11.2, "Here the paint ends", "They cannot go where there is none."), (11.9, 15.6, "So paint", "Your feet are wet with ochre. They follow your line."), (24.2, 27.4, "Home", "Every picture in the cave wakes."), (29.0, 34.6, "And one comes with you", "A painted bird that lives in your light.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Painted()
    save(film_frame(p, 26.4), os.path.join(out, "painted.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "painted.mp4"), said=SAID)
