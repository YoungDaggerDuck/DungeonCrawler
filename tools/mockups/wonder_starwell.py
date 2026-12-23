# The Starwell (milestone 20): a sheet of water a hand deep in a round cavern, so black and so still that the lights of the roof lie in it. It is only to be looked at. Every step in it
# rings, and the rings shine (a real wave runs over the water, a cell to three pixels). Whoever stands still in its middle sees the stars draw together: something swims there, made of them.
#
#   python3 -I tools/mockups/wonder_starwell.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403

LONG, FPS = 24.0, 24
MID = (23.5 * 16, 15.6 * 16)
PATH = [(0, (374, 440)), (2.4, (374, 372)), (3.0, (374, 352)), (6.2, (374, 256)), (30, (374, 256))]
DROPS = [(0.8, 250, 200), (1.9, 470, 260), (3.4, 300, 300), (4.6, 500, 190), (7.4, 270, 190), (8.6, 460, 300)]
C = 3
DEEP = ramp("#02030c", "#050a1e", "#0a1636", "#12285a", "#1f4a86", "#3a8cc0", "#8fe0ee", "#f0ffff")


def swims(t):
    """How far the whole of it has come out of the stars, and where along its round it is."""
    out = key(t, (8.6, 0), (11.0, 1), (20.6, 1), (22.8, 0))
    return out, 2.6 + 0.62 * max(0, t - 8.6)


def spine(a):
    """Its way under the water: round whoever stands there, wider than it is deep."""
    return MID[0] + 128 * np.cos(a), MID[1] + 6 + 66 * np.sin(a) + 7 * np.sin(2 * a)


def body():
    """Its outline and what fills it, in its own measure: how far from its nose (0 to 1), how far to a side (in pixels), how bright."""
    pts = []
    wide = lambda s: np.interp(s, [-0.045, -0.04, -0.02, 0.02, 0.09, 0.24, 0.42, 0.60, 0.78, 0.92, 1.0], [0, 5, 10.5, 15, 19, 22, 22, 15, 7, 2.8, 2.0])
    for side in (-1, 1):
        for s in np.r_[-0.045, -0.04, -0.028, -0.01, 0.015, np.linspace(0.05, 0.97, 36)]: pts.append((s, side * wide(s), 1.0))
        for k, u in enumerate(np.linspace(0, 1, 9)): pts.append((0.34 + 0.20 * u, side * (20 + 27 * np.sin(u * 1.75)), 0.95)); pts.append((0.42 + 0.13 * u, side * (20 + 26 * np.sin(u * 1.75) * (0.62 + 0.38 * u)), 0.6))
        for u in np.linspace(0, 1, 9): pts.append((0.98 + 0.10 * u - 0.03 * np.sin(u * 3.1), side * (2 + 23 * u), 1.0)); pts.append((1.02 + 0.07 * u, side * (1 + 22 * u), 0.7))
        pts += [(0.115, side * 11, 2.0), (0.13, side * 11, 1.6), (0.115, side * 12.5, 1.6)]
    for k in range(150):
        s = 0.16 + 0.74 * h(k, 1, 4); pts.append((s, (h(k, 2, 4) * 2 - 1) * wide(s) * 0.82, 0.30 + 0.45 * h(k, 3, 4)))
    for s in np.linspace(0.12, 0.86, 16): pts.append((s, 0.0, 0.7))
    return np.array(pts)


LENGTH = 150.0


def shape_at(pts, a, t):
    """Where each point of it is on the water, its back bending as it swims."""
    ds = pts[:, 0] * LENGTH
    A = a - ds / 100.0                                                          # its body follows the way its nose went
    x, y = spine(A); x1, y1 = spine(A + 0.02)
    nx, ny = -(y1 - y), (x1 - x); L = np.hypot(nx, ny); nx, ny = nx / L, ny / L
    bend = 3.6 * np.sin(t * 2.2 - pts[:, 0] * 4.2) * np.maximum(pts[:, 0], 0) ** 1.4
    flap = np.where((np.abs(pts[:, 1]) > 23) & (pts[:, 0] < 0.7), 1 + 0.13 * np.sin(t * 1.7), 1.0)
    return x + nx * (pts[:, 1] * flap + bend), y + ny * (pts[:, 1] * flap + bend) * 0.92


class Well(Place):
    def __init__(self):
        super().__init__("starwell")
        lake = self.area(self.at_("~"))
        self.lake = lake
        d = cv2.distanceTransform(lake.astype(np.uint8), cv2.DIST_L2, 5)
        self.open = lake & (d > 2.5)
        g = self.img.mean(2) / 90.0
        k = np.clip((d - 2) / 26, 0, 1)
        t = 3.4 * np.clip(g, 0.5, 1.6) - 3.0 * k + (field(self.xx, self.yy * 1.5, 34, 4) - 0.5) * 1.1
        edge = lake & (d < 3)
        self.img[lake & ~edge] = tones(DEEP, np.clip(t, 0, 4))[lake & ~edge]
        self.img[edge] = self.img[edge] * np.array([0.55, 0.9, 1.35])
        rng = np.random.default_rng(11)
        ys, xs = np.nonzero(self.open)
        band = np.exp(-(((xs - MID[0]) * 0.42 + (ys - MID[1]) * 0.9 + 30 * np.sin(xs / 60)) / 34) ** 2)                 # thicker along a band, as the sky's own are
        pr = 0.25 + band * 1.6; pr /= pr.sum()
        pick = rng.choice(len(xs), 1500, replace=False, p=pr)
        self.sx, self.sy = xs[pick].astype(np.float32), ys[pick].astype(np.float32)
        self.sb = rng.random(1500) ** 3.2 * 0.95 + 0.10
        self.sc = np.array([(150, 220, 255), (225, 240, 255), (170, 160, 255), (130, 255, 235)], np.float32)[rng.choice(4, 1500, p=[0.4, 0.34, 0.12, 0.14])]
        self.mist = np.clip(np.exp(-(((self.xx - MID[0]) * 0.42 + (self.yy - MID[1]) * 0.9 + 30 * np.sin(self.xx / 60)) / 40.0) ** 2) * (field(self.xx, self.yy, 26, 7) * 1.5 - 0.3), 0, 1) * self.open
        caps = [(sprite('sprites/glowcap-%d.*.png' % k), sprite('sprites/glowcap-%d-glow.*.png' % k)) for k in range(4)]
        for k, (x, y) in enumerate(((7.2, 12.2), (8.0, 12.9), (6.6, 13.0), (39.0, 9.6), (39.9, 10.4), (13.6, 25.2), (12.8, 24.6), (33.8, 25.0), (34.7, 24.6), (34.2, 25.8), (20.0, 5.0), (40.6, 17.0))):
            c, g = caps[k % 4]; self.put(c, x, y, glow=g); self.light(x * 16, y * 16 - 4, 3.6, (0.30, 0.86, 0.80), 0.42)
        for (x, y, r, a) in ((250, 240, 9, 0.6), (374, 190, 9, 0.6), (500, 240, 9, 0.6), (374, 320, 8, 0.6)): self.light(x, y, r, (0.22, 0.46, 0.85), a, see=False)
        self.pts = body()
        rng = np.random.default_rng(3)
        near = np.argsort((self.sx - MID[0]) ** 2 + ((self.sy - MID[1]) * 1.6) ** 2)[:700]
        self.of = rng.choice(near, len(self.pts), replace=False)                     # which star each point of it is
        self.waves()
        self.still()

    def waves(self):
        """The wave over the water, for the whole film: rings from every step, from drops off the roof, and from what swims under it."""
        hgt, w = self.H // C, self.W // C
        inn = cv2.resize(self.lake.astype(np.uint8), (w, hgt), interpolation=cv2.INTER_NEAREST) > 0
        a, b = np.zeros((hgt, w), np.float32), np.zeros((hgt, w), np.float32)
        self.film_w = np.zeros((int(LONG * FPS) + 2, hgt, w), np.float16)
        gone, last = 0.0, along(0, *PATH)
        def push(x, y, how, r=1.6):
            i, j = int(x / C), int(y / C)
            yy, xx = np.mgrid[max(0, j - 4):min(hgt, j + 5), max(0, i - 4):min(w, i + 5)]
            a[yy, xx] += how * np.exp(-((xx - x / C) ** 2 + (yy - y / C) ** 2) / r)
        steps = 3
        soft = np.clip(cv2.distanceTransform(inn.astype(np.uint8), cv2.DIST_L2, 5) / 7, 0, 1) ** 0.25 * inn                  # its shore gives nothing back
        for n in range(self.film_w.shape[0]):
            t = n / FPS
            for (when, x, y) in DROPS:
                if abs(t - when) < 0.5 / FPS: push(x, y, -1.0)
            at = along(t, *PATH); gone += np.hypot(at[0] - last[0], at[1] - last[1]); last = at
            if gone > 9: push(at[0] + (3 if int(t * 5) % 2 else -3), at[1], -0.85); gone = 0
            k, ang = swims(t)
            if k > 0.5 and n % 5 == 0:
                X, Y = shape_at(self.pts[:1], ang, t); push(X[0], Y[0], -0.45 * k, 2.4)
                X, Y = shape_at(np.array([[1.05, 14, 1], [1.05, -14, 1]]), ang, t); push(X[0], Y[0], -0.35 * k); push(X[1], Y[1], -0.35 * k)
            for _ in range(steps):
                lap = cv2.filter2D(a, cv2.CV_32F, np.array([[1, 4, 1], [4, -20, 4], [1, 4, 1]], np.float32) / 6)       # even all ways round, so that a ring is a ring
                a, b = ((2 * a - b) + 0.20 * lap) * 0.985, a
                a *= soft
            self.film_w[n] = a


def frame(p, t, w=480, high=270, whole=False):
    x, y, f = walker(t, PATH)
    x0, y0 = int(MID[0] - w / 2), int(key(t, (0, 230.0), (5.6, MID[1] - 14)) - high / 2)
    wet = p.lake[int(y), int(x)]
    k, ang = swims(t)
    H = cv2.resize(p.film_w[min(int(t * FPS), len(p.film_w) - 1)].astype(np.float32), (p.W, p.H), interpolation=cv2.INTER_CUBIC)
    gx, gy = cv2.Sobel(H, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(H, cv2.CV_32F, 0, 1, ksize=3) / 8
    if wet:
        s = Sheet(f.on.shape[1], f.on.shape[0], f.ox, f.oy); s.rgb[:], s.on[:] = f.rgb, f.on
        s.on[f.oy - 3:] = False; s.oy = f.oy - 3; up = f
        f = s
    gather = ease((k - 0.0) / 1.0)
    SX, SY = p.sx.copy(), p.sy.copy()
    B = p.sb * (0.72 + 0.28 * np.sin(t * 1.6 + np.arange(len(SX)) * 1.7)) * (1 - 0.45 * gather)
    X, Y = shape_at(p.pts, ang, t)
    on_ = p.open[np.clip(Y.astype(int), 0, p.H - 1), np.clip(X.astype(int), 0, p.W - 1)]
    late = np.clip(k * 1.5 - (np.arange(len(X)) % 17) / 34, 0, 1); late = late * late * (3 - 2 * late)
    SX[p.of], SY[p.of] = SX[p.of] * (1 - late) + X * late, SY[p.of] * (1 - late) + Y * late
    B[p.of] = np.maximum(p.sb[p.of], 0.25) * (1 - late) + p.pts[:, 2] * late * on_

    def paint(v):
        q = v.q
        op, Hq = p.open[q], H[q]
        base = v.img
        m = p.mist[q][..., None] * (0.9 + 0.1 * np.sin(t * 0.5)) * (1 - 0.35 * gather)
        base += (np.floor(m * 5 + 0.3) / 5) * np.array([26, 34, 84], np.float32)
        if gather > 0.02:                                                       # the dark of its body, a little lighter than the water: what the stars lie on
            half = np.array([[s, d * np.interp(s, [-0.045, -0.04, -0.02, 0.02, 0.09, 0.24, 0.42, 0.60, 0.78, 0.92, 1.0], [0, 5, 10.5, 15, 19, 22, 22, 15, 7, 2.8, 2.0]), 0] for s, d in [(s, 1) for s in np.linspace(-0.045, 1, 44)] + [(s, -1) for s in np.linspace(1, -0.045, 44)]])
            polys = [half]
            for side in (-1, 1):
                polys.append(np.array([[0.34 + 0.20 * u, side * (19 + 27 * np.sin(u * 1.75)), 0] for u in np.linspace(0, 1, 9)] + [[0.42 + 0.13 * u, side * (19 + 26 * np.sin(u * 1.75) * (0.62 + 0.38 * u)), 0] for u in np.linspace(1, 0, 9)]))
                polys.append(np.array([[0.98 + 0.10 * u - 0.03 * np.sin(u * 3.1), side * (2 + 23 * u), 0] for u in np.linspace(0, 1, 9)] + [[1.03 + 0.07 * u, side * (1 + 22 * u), 0] for u in np.linspace(1, 0, 9)]))
            mask = np.zeros((v.H, v.W), np.uint8)
            for P in polys:
                a, b = shape_at(P, ang, t); cv2.fillPoly(mask, [np.stack([np.round(a - v.x0), np.round(b - v.y0)], 1).astype(np.int32)], 255)
            mk = (mask > 0) & op
            soft = cv2.GaussianBlur((mask > 0).astype(np.float32), (0, 0), 7)
            base += np.where(op, soft, 0)[..., None] * np.array([8, 40, 62], np.float32) * gather
            shade_ = 1.6 + 1.6 * cv2.GaussianBlur((mask > 0).astype(np.float32), (0, 0), 4) - 0.8
            c = tones(DEEP, shade_ + 0.6)
            base[mk] = base[mk] * (1 - 0.85 * gather) + c[mk] * 0.85 * gather
            v.glow[mk] = np.maximum(v.glow[mk], 0.55 * gather)
        # rings: what of the wave stands up shines, in steps
        up_ = np.clip(Hq * 5.0 - 0.10, 0, 1) * op
        lv = np.floor(up_ * 5 + 0.25)
        m = lv > 0
        v.img[m] = tones(DEEP, 2 + lv)[m]; v.glow[m] = np.maximum(v.glow[m], (lv / 5)[m])
        dn = op & (Hq < -0.05); v.img[dn] *= 0.72
        # stars, moved by the slope of the water
        jx, jy = SX.astype(int).clip(0, p.W - 1), SY.astype(int).clip(0, p.H - 1)
        U, V = np.round(SX + gx[jy, jx] * 46).astype(int) - v.x0, np.round(SY + gy[jy, jx] * 46).astype(int) - v.y0
        ok = (U >= 1) & (U < v.W - 1) & (V >= 1) & (V < v.H - 1)
        for i in np.nonzero(ok)[0]:
            a, b, br = V[i], U[i], B[i]
            if not op[a, b] or br < 0.06: continue
            c = p.sc[i] * min(1.0, 0.35 + br)
            if br > v.img[a, b].max() / 255 * 0.6: v.img[a, b] = np.maximum(v.img[a, b], c); v.glow[a, b] = max(v.glow[a, b], min(1, 0.4 + br))
            if br > 0.72:
                for da, db in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                    if op[a + da, b + db]: v.img[a + da, b + db] = np.maximum(v.img[a + da, b + db], p.sc[i] * 0.42 * br); v.glow[a + da, b + db] = max(v.glow[a + da, b + db], 0.5)
        if wet:                                                                  # and who stands there, upside down
            ys, xs = np.nonzero(up.on)
            r = up.oy - 3 - ys
            U2 = xs - up.ox + int(x) - v.x0 + np.round(np.sin(r * 0.8 + t * 3) * 0.7).astype(int); V2 = int(y) + 1 + r - v.y0
            ok2 = (r > 0) & (U2 >= 0) & (U2 < v.W) & (V2 >= 0) & (V2 < v.H)
            v.img[V2[ok2], U2[ok2]] = v.img[V2[ok2], U2[ok2]] * 0.45 + up.rgb[ys[ok2], xs[ok2]] * np.array([0.22, 0.32, 0.5])

    def air(v):
        motes(v, 60, 9, (130, 90, 620, 380), (120, 200, 255), 5, 7, 0.55)
    lamps = [(x, y - 6, 4.6, WARM, 0.55 if not wet else 0.34)]
    if gather > 0: lamps.append((*[float(q[0]) for q in shape_at(np.array([[0.4, 0, 1]]), ang, t)], 7.0, (0.3, 0.7, 1.0), 0.6 * gather))
    im = p.picture(x0, y0, w, high, t, [(y + 1, f, x, y, None, not wet)], lamps, (0.075, 0.085, 0.16), paint=paint, air=air, bloom=0.45)
    return im


film_frame = lambda p, t: frame(p, t) * fades(t, LONG)
SAID = [(0.5, 4.2, "The Starwell", "Water a hand deep. The lights of the roof lie in it."), (4.6, 7.8, "Every step rings", "A real wave runs over the water, and shines."), (9.4, 13.4, "Stand still", "Something swims there, made of stars.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Well()
    save(frame(p, 15.0), os.path.join(out, "starwell.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "starwell.mp4"), said=SAID)
