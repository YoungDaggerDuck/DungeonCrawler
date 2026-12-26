# What the two places give (milestone 20; the owner: "Should give better items - maybe a spell each"). Both cost Glow, the second store the player has.
#
#   Bloom, from the keepers' house: the great flower opens in light under whoever casts it. What is hostile on its petals is rooted fast, whoever is friendly is mended, and then it bursts.
#   Breach, from the Starwell: a pool of the night sky opens on any ground, and she comes up out of it, over, and down on whatever is aimed at; the wave of it throws the rest aside.
#
#   python3 -I tools/mockups/spells.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import murals as U  # noqa: E402
import slimes as Sl  # noqa: E402
import water as W  # noqa: E402
import whale as Wh  # noqa: E402
from wonder_starwell import DEEP, LINES, MIST, Swimmer, rune  # noqa: E402

LONG, FPS = 27.0, 24
ME = (338.0, 236.0)
CAST, BURST = 4.2, 8.0                                                           # Bloom: when it opens, and when it bursts
SECOND = 11.0                                                                   # from here on it is Breach
CALL, LEAP, DOWN = 16.2, 17.5, 19.5
POOL, FALL = (262.0, 250.0), (474.0, 214.0)
CROWD = [("moss", 270, 214, 200, 160, 0.2), ("puddle", 398, 200, 500, 160, 0.0), ("petal", 392, 276, 500, 318, 0.4), ("bone", 284, 282, 190, 326, 0.1), ("ember", 340, 176, 350, 96, 0.5), ("moss", 420, 240, 540, 246, 0.3)]                     # who, where it is stopped, where it comes from, how late
CROWD2 = [("ember", 448, 196, 570, 150, 0.0), ("moss", 482, 232, 600, 250, 0.2), ("bone", 506, 190, 604, 190, 0.5), ("puddle", 456, 240, 560, 320, 0.3), ("petal", 508, 246, 590, 300, 0.7), ("moss", 470, 176, 540, 110, 0.6), ("ember", 432, 218, 500, 330, 0.9)]


def hopping(kind, to, frm, t0, t1, t, late):
    """A slime that comes hopping to where it is stopped: its picture and its place."""
    n = 6; u = np.clip((t - t0 - late * 0.4) / (t1 - t0 - late * 0.4 - 0.1), 0, 1) * n; k = int(min(u, n - 1e-3)); p = min(1.0, (u - k) * 1.0)
    side = to[0] < frm[0]
    H = Sl.hop(p, 16, 13, 13) if u < n else dict(Sl.breathe(t * 10 + late * 9)); g = H.pop("go", 0 if u < n else 0); f = (k + (g if u < n else 1)) / n
    s = Sl.slime(kind, facing="side", mood="angry", t=int(t * 10), **{q: v for q, v in H.items()})
    return (flipped(s) if side else s), frm[0] + (to[0] - frm[0]) * f, frm[1] + (to[1] - frm[1]) * f, H.get("lift", 0)


class Cave(Place):
    def __init__(self):
        super().__init__("casting")
        for (x, y) in ((250, 128), (424, 128), (338, 330)): self.light(x, y, 8.5, WARM, 0.72, 0.08); self.put(sprite("sprites/torch-0.*.png"), x / 16, y / 16, glow=sprite("sprites/torch-0-glow.*.png"))
        self.stone[:] = True
        flowers = ["starbloom", "sunburst", "veilorchid", "nightshade", "dewbud", "lotus", "bloodthorn"]
        rng = np.random.default_rng(4); self.grow = []
        ring_ = [(a, 84) for a in np.arange(0, 6.28, 0.42)] + [(a + 0.2, 50) for a in np.arange(0, 6.28, 1.05)]
        for k, (a, r) in enumerate(ring_):                                                       # where the flowers of the spell come up: on its petals, not on each other
            a, r = a + 0.16 * (rng.random() - 0.5), r + 7 * (rng.random() - 0.5); x, y = ME[0] + np.cos(a) * r, ME[1] + np.sin(a) * r * 0.86
            if all(np.hypot(x - q[0], (y - q[1]) * 1.4) > 9 for q in self.grow): self.grow.append((x, y, sprite("sprites/%s-%d.*.png" % (flowers[k % 7], k % 3)), r))
        X, Y = self.xx, self.yy
        self.sky = np.hypot((X - POOL[0]) / 54, (Y - POOL[1]) / 31), np.hypot((X - FALL[0]) / 66, (Y - FALL[1]) / 38)
        m = np.minimum(*self.sky) < 1.0; self.pond = m
        keys = [(CALL - 0.4, (150, 262)), (CALL + 0.6, (206, 258)), (LEAP, POOL), (DOWN, FALL), (DOWN + 0.6, (FALL[0] + 40, FALL[1] + 4)), (DOWN + 2.0, (FALL[0] + 90, FALL[1] + 14)), (38.0, (FALL[0] + 100, FALL[1] + 14))]
        zs = [(CALL - 0.4, -90), (LEAP - 0.5, -62), (LEAP, 0), (DOWN, 0), (DOWN + 0.4, -60), (DOWN + 2.0, -150), (38.0, -160)]
        self.her = Swimmer(keys, zs, CALL - 0.4, Wh.Whale(150.0), (LEAP, DOWN), 104.0, [(0, 0.0), (LEAP - 0.3, 0.0), (LEAP + 0.6, -1.25), (LEAP + 1.4, -1.6), (DOWN + 0.4, -0.9), (DOWN + 1.2, 0.0)])
        self.thrown = [W.Jets(LEAP - 0.03, *POOL, 15, 9, 108, 44, 64, (16, -3), (15, 8)), W.Splash(LEAP, *POOL, 40, 120, 50, 30, (20, -4), (14, 8)), W.Jets(DOWN - 0.02, *FALL, 26, 13, 184, 92, 60, (10, 0), (20, 11)), W.Jets(DOWN + 0.14, *FALL, 17, 11, 138, 60, 61, (8, 0), (17, 9)), W.Splash(DOWN, *FALL, 90, 165, 105, 63, (8, 0), (20, 11))]
        pond = W.Pond(m); self.w = np.zeros((int((LONG - CALL) * FPS) + 2, *pond.m.shape), np.float16)
        for (t, at, how, r) in ((CALL + 0.3, POOL, 1.0, 2.0), (LEAP, POOL, 1.8, 3.2), (LEAP + 1.0, FALL, 1.0, 2.0), (DOWN, FALL, 2.6, 4.2)): pond.ring(t, *at, how, r, 3, 0.28)
        for sp in self.thrown:
            for (t, x, y, b) in zip(*sp.lands()):
                if b > 0.45: pond.ring(t, x, y, 0.5, 1.2, 1, 0.12)
        for f in range(len(self.w)): pond.step(CALL + f / FPS, CALL + (f + 1) / FPS); self.w[f] = pond.keep()
        self.still()


def flung(s, u, x, y, a, speed, up):
    """A slime that has been hit: where it is after `u` seconds of flying, or nothing once it is gone."""
    z = up * u - 210 * u * u
    return None if z < 0 and u > 0.1 else (s, x + np.cos(a) * speed * u, y + np.sin(a) * speed * 0.62 * u, max(0, z))


def film_frame(p, t, w=480, high=270):
    x, y = ME; f = figure(LOOKS[1], "front", None, None)
    if t > SECOND: f = figure(LOOKS[1], "side", None, None)
    if CAST - 0.35 < t < CAST + 0.5 or CALL - 0.3 < t < CALL + 0.6: f = figure(LOOKS[1], "side", "up", Sheet(16, 16, 8, 8))
    shake = sum(m * max(0, 1 - (t - a) / 0.5) for a, m in ((BURST, 1.5), (DOWN, 4.0)) if t >= a)
    cx = key(t, (0, 338.0), (SECOND, 338.0), (SECOND + 2.0, 384.0)); x0, y0 = int(cx - w / 2 + shake * np.sin(t * 95)), int(226 - high / 2 + shake * np.cos(t * 81))
    things, lamps = [], [(x, y - 6, 5.6, WARM, 0.6)]
    opened = float(ease((t - CAST) / 0.7)) * (1 - float(ease((t - BURST) / 0.7)))
    pops = []
    if t < SECOND:
        for k, (kind, X, Y, fx, fy, late) in enumerate(CROWD):
            if t < CAST + 0.25: s, a, b, z = hopping(kind, (X, Y), (fx, fy), 0.2, CAST + 0.2, t, late); things.append((b, s, a, b, None, True)); continue
            if t < BURST + 0.05 * k:                                                # rooted fast: it strains against it
                g = np.sin(t * 9 + k); s = Sl.slime(kind, 16 + 2 * g, 13 - 2 * g, facing="side", mood="shut" if t < CAST + 0.8 else "angry", t=int(t * 10), lean=1.6 * np.sin(t * 6 + k)); things.append((Y, flipped(s) if fx > X else s, X, Y, None, True)); lamps.append((X, Y, 2.4, (0.8, 1.1, 0.6), 0.4))
            else: pops.append((BURST + 0.05 * k, X, Y, kind))
        for (X, Y, s, r) in p.grow:
            k = float(np.clip((t - CAST - 0.15 - r / 120) / 0.5, 0, 1)) * (1 - float(np.clip((t - BURST - 1.0 - 0.8 * h(int(X), int(Y))) / 0.7, 0, 1)))
            if k > 0.05:
                from keepers import sprouting
                things.append((Y, sprouting(s, float(ease(k))), X, Y, None, False))
        if opened > 0: lamps.append((x, y, 8.5, (0.95, 1.15, 0.72), 0.85 * opened))
    else:
        for k, (kind, X, Y, fx, fy, late) in enumerate(CROWD2):
            if t < DOWN: s, a, b, z = hopping(kind, (X, Y), (fx, fy), SECOND + 0.4, DOWN - 0.7, t, late); things.append((b, s, a, b, None, True)); continue
            a = np.arctan2((Y - FALL[1]) * 1.5, X - FALL[0]); q = flung(None, t - DOWN, X, Y, a, 150 + 40 * h(k, 3), 118 + 40 * h(k, 4))
            if q is None: pops.append((DOWN + (118 + 40 * h(k, 4)) / 210, *[g for g in (X + np.cos(a) * (150 + 40 * h(k, 3)) * (118 + 40 * h(k, 4)) / 210, Y + np.sin(a) * (150 + 40 * h(k, 3)) * 0.62 * (118 + 40 * h(k, 4)) / 210)], kind)); continue
            s = Sl.slime(kind, 15, 13, facing="side", mood="shut", foot="ball", t=int(t * 10), ring=False)
            things.append((q[2] + 200, s, q[1], q[2] - q[3] * 0.62, None, False))
    things.append((y + 1, f, x, y, None, True))
    out_ = (t > CALL) * float(ease((t - CALL) / 0.6)) * (1 - float(ease((t - LEAP - 1.5) / 0.7))), (t > LEAP) * float(ease((t - LEAP - 0.7) / 0.7)) * (1 - float(ease((t - DOWN - 2.6) / 1.2)))
    her = p.her.picture(t) if CALL < t < DOWN + 1.8 else None
    if out_[0] > 0: lamps.append((*POOL, 7.0, (0.34, 0.70, 1.15), 0.75 * out_[0]))
    if out_[1] > 0: lamps.append((*FALL, 8.5, (0.34, 0.70, 1.15), 0.80 * out_[1]))

    def paint(v):
        X, Y = v.xx, v.yy
        if opened > 0.02 or t < SECOND and CAST < t < BURST + 1.6:                       # the flower, in light on the ground: the house's own
            R = 102 * float(ease((t - CAST) / 0.55)); S = 70 / max(R, 1)
            pic, on, g = U.bloomfloor((X - x) * S + 74, (Y - y) * S * 1.16 + 74, 74, 74, awake=dict(leaf=1.0, sun=1.0, root=1.0), t=t)
            r = np.hypot(X - x, (Y - y) * 1.16); m = on & (r < R * 0.885) & (g > 0.12); a = opened * (0.72 + 0.10 * np.sin(t * 5))
            v.img[m] = v.img[m] * (1 - a) + pic[m] * a * 1.05; v.glow[m] = np.maximum(v.glow, g * opened)[m]
            m = np.abs(r - R * 0.93) < 1.3; v.img[m] = v.img[m] * (1 - opened) + np.array([240, 226, 150]) * opened; v.glow[m] = opened
        if max(out_) > 0:                                                               # the night sky, lying on the ground as water
            m = (p.sky[0][v.q] < out_[0]) | (p.sky[1][v.q] < out_[1]); e = m & ((~shifted(m, 0, 1)) | (~shifted(m, 1, 0)) | (~shifted(m, -1, 0)) | (~shifted(m, 0, -1)))
            r = np.minimum(np.where(out_[0] > 0.02, p.sky[0][v.q] / max(out_[0], 0.02), 9), np.where(out_[1] > 0.02, p.sky[1][v.q] / max(out_[1], 0.02), 9))
            v.img[m] = tones(DEEP, np.clip(0.8 + 2.6 * np.clip(r - 0.62, 0, 1) / 0.38, 0, 4))[m]; c = field(X.astype(np.float32), Y * 1.3, 24, 7) > 0.56; v.img[m & c & (r < 0.85)] = np.asarray(MIST[2]); v.glow[m] = 0.35
            st = m & (specks(X, Y, 91) > 0.982); v.img[st] = np.where((specks(X, Y, 92) > 0.6)[..., None], np.array([236, 246, 255]), np.array([130, 180, 236]))[st]; v.glow[st] = 0.8
            if her is not None:
                from wonder_starwell import under
                under(v, v.img, her, m, 1.0)
            k = p.w[int(np.clip((t - CALL) * FPS, 0, len(p.w) - 1))]; hgt, gx, gy = W.slope(k, p.H, p.W, t, v.q, 0.0)
            v.img[:] = W.bent(v.img, gx, gy, m); W.shine(v.img, v.glow, gx, gy, m, LINES, np.full((v.H, v.W, 3), 0.9, np.float32))
            for T, at, R, n in ((LEAP - 0.05, POOL, 34, 1), (DOWN - 0.05, FALL, 58, 3)): W.froth(v, m, t, T, *at, R, LINES, n)
            v.img[e] = np.asarray(DEEP[6]); v.glow[e] = 0.9; e2 = shifted(e, 0, -1) & m; v.img[e2] = np.asarray(DEEP[5]); v.glow[e2] = 0.7
        if her is not None and (her[2][her[1]] > 1).any():
            Q, N, K, G = p.her.whale.points(p.her.spine(t), p.her.turned(t), t, 1.6, 0.0, 1.25); o = Q[:, 2] > 2; a_, b_ = np.round(Q[o, 0]).astype(int) - v.x0 + 5, np.round(Q[o, 1] * Wh.FLAT).astype(int) - v.y0 + 3
            ok = (a_ >= 0) & (a_ < v.W) & (b_ >= 0) & (b_ < v.H); m = np.zeros((v.H, v.W), np.uint8); m[b_[ok], a_[ok]] = 1; m = cv2.morphologyEx(m, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8)) > 0; v.img[m] *= np.array([0.42, 0.42, 0.52])
        u = t - DOWN - 0.05                                                              # the wave of it, over the ground: a low front of water that opens, thins and is gone
        if 0 < u < 1.3:
            r = np.hypot(X - FALL[0], (Y - FALL[1]) * 1.6); a = np.arctan2(Y - FALL[1], X - FALL[0]); R = 58 + 210 * u - 62 * u * u + 3.0 * np.sin(a * 9 + t * 4) + 2.0 * np.sin(a * 23)
            wide = 13 * (1 - u / 1.3) + 1; d = (R - r) / wide; c = (field(X.astype(np.float32), Y * 1.0, 8, int(3)) - 0.5) * 0.9
            for lo, hi, n in ((0.0, 0.18, 3), (0.18, 0.45, 2), (0.45, 1.0 - 0.5 * u, 1)):
                m = (d + 0.35 * c > lo) & (d + 0.35 * c < hi) & ~v.p.pond[v.q]; k_ = [0, 0.55, 0.85, 1.0][n]; v.img[m] = v.img[m] * (1 - k_) + np.asarray(LINES[n]) * k_; v.glow[m] = 0.3 + 0.15 * n
        wetness = float(np.clip((t - DOWN - 0.3) * 3, 0, 1) * np.clip(1 - (t - DOWN - 2.5) / 5, 0, 1))
        if wetness > 0: r = np.hypot(X - FALL[0], (Y - FALL[1]) * 1.5) + 26 * (field(X.astype(np.float32), Y * 1.0, 16, 8) - 0.5); m = r < 128; v.img[m] *= 1 - 0.22 * wetness

    def air(v):
        if CAST < t < BURST + 1.2:
            u = t - CAST
            if u < 0.8: r = np.hypot(v.xx - x, (v.yy - y) * 1.5); v.out += (np.floor(np.clip(1 - np.abs(r - 160 * u) / 6, 0, 1) * 4) / 4 * (1 - u / 0.8))[..., None] * np.array([150, 170, 90])
            motes(v, 60, 5, (x - 80, y - 76, x + 80, y + 60), (214, 255, 160), 16, 5, 0.9 * opened)
            for n in range(12):                                                       # it mends whoever cast it
                q = (t * 0.8 + h(n, 1, 7)) % 1; a = n * 2.1 + t * 2; add(v, x + np.cos(a) * 11 * (1 - q), y - 4 - 26 * q, (150, 255, 150), opened * (1 - q)); add(v, x + np.cos(a) * 11 * (1 - q), y - 5 - 26 * q, (150, 255, 150), 0.6 * opened * (1 - q))
        if BURST < t < BURST + 1.6:
            from keepers import PETAL
            for n in range(120):
                a, sp, q = h(n, 1, 77) * 6.283, 30 + 105 * h(n, 2, 77), t - BURST; z = (50 + 60 * h(n, 3, 77)) * q - 62 * q * q
                X, Y = x + np.cos(a) * (30 + sp * q * (1 - 0.25 * q)), y + np.sin(a) * (30 + sp * q * (1 - 0.25 * q)) * 0.7 - max(z, 0) + np.sin(t * 6 + n) * 1.5
                if q > 0.9 + 0.7 * h(n, 4, 77): continue
                for (dx, dy) in PETAL[int(t * 7 + n) % 3]:
                    i, j = int(X) + dx - v.x0, int(Y) + dy - v.y0
                    if 0 <= i < v.W and 0 <= j < v.H: v.out[j, i] = np.asarray((U.JADE, U.GOLD, U.SKY, U.PALE)[n % 4][5 if dy < 0 else 4], np.float32)
        for (T, X, Y, kind) in pops:                                                      # a slime that is done for: it is drops, in its own colour
            u = t - T
            if 0 <= u < 0.7:
                for n in range(18):
                    a, sp = h(n, 1, int(X)) * 6.283, 24 + 52 * h(n, 2, int(X)); z = 62 * h(n, 3, int(X)) * u - 150 * u * u + 6
                    i, j = int(X + np.cos(a) * sp * u) - v.x0, int(Y + np.sin(a) * sp * u * 0.6 - max(z, 0)) - v.y0
                    for dx in range(2 if n % 3 else 3):
                        for dy in range(2 if n % 3 else 3):
                            if 0 <= i + dx < v.W and 0 <= j + dy < v.H: v.out[j + dy, i + dx] = np.asarray(Sl.KINDS[kind][2 + (dy == 0)], np.float32) * (1.0 if u < 0.5 else 0.7)
        if her is not None:
            P, on, z, (cx_, cy_) = her; a, b = cy_ - v.y0, cx_ - v.x0; ya, yb, xa, xb = max(0, a), min(v.H, a + on.shape[0]), max(0, b), min(v.W, b + on.shape[1])
            if ya < yb and xa < xb:
                s, d = (slice(ya - a, yb - a), slice(xa - b, xb - b)), (slice(ya, yb), slice(xa, xb)); up_ = on & (z > 0.5) if LEAP - 0.1 < t < DOWN + 1.4 else on & False; I = v.out[d]; I[up_[s]] = P[s][up_[s]]
                foam = up_ & (z < 5.0); I[foam[s]] = np.asarray(LINES[3]); v.out[d] = I
                S, seen, br = p.her.whale.stars(p.her.spine(t), p.her.turned(t))
                for (e, g, c_), s_, q in zip(S, seen, br):
                    if s_ and c_ > 0: add(v, e, g * Wh.FLAT - c_ * Wh.UP, (210, 244, 255), (0.35 + 0.65 * q) * (0.7 + 0.3 * np.sin(t * 3 + q * 40)))
                Q, N, K, G = p.her.whale.points(p.her.spine(t), p.her.turned(t), t, 1.6, 0.0, 1.25)
                for n in range(120):
                    i = int(h(n, 3, 5) * len(Q)); u = (t * 1.2 + h(n, 4, 5)) % 1
                    if Q[i, 2] > 8: yy_ = Q[i, 1] * Wh.FLAT - Q[i, 2] * Wh.UP + u * u * 58; add(v, Q[i, 0] - 10 * u, yy_, LINES[2], 1 - u); add(v, Q[i, 0] - 10 * u, yy_ + 1, LINES[1], 1 - u)
        for sp in p.thrown: sp.draw(v, t, LINES)
        for T, sign, cold in ((CAST, "bloom", False), (CALL, "whale", True)):                 # the sign shows over the hand that casts it
            u = t - T + 0.8
            if 0 < u < 1.2: rune(v, x, y - 42, t, sign, max(0.02, min(1, u / 0.4) * min(1, (1.2 - u) / 0.3)), cold)
    im = p.picture(x0, y0, w, high, t, things, lamps, (0.15, 0.14, 0.21), paint=paint, air=air, bloom=0.26)
    gate = min(1.0, abs(t - SECOND) / 0.45)
    return im * fades(t, LONG) * gate


SAID = [(0.4, 3.6, "Bloom", "From the keepers' house."), (4.6, 7.8, "What is hostile is rooted fast", "What is friendly is mended."), (11.7, 15.4, "Breach", "From the Starwell."), (21.4, 26.0, "She comes when you call", "")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Cave()
    save(film_frame(p, 18.5), os.path.join(out, "spells.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "spells.mp4"), said=SAID)
