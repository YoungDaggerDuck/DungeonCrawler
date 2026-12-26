# Old Glowback's hollow (milestone 20): giant caps in the green dark, and a small hill among them with a chest half sunk in it. The hill is a mossback as old as the caps: a mini boss, and its
# hollow is the weapon. It runs at whoever wakes it. A cap it runs into bends, throws it back and leaves it dazed. When it stamps, a ring of shaken ground goes out: the low caps throw whoever
# steps on one clean over it. It is not killed. It gives up, lets the chest go, and sleeps.
#
#   python3 -I tools/mockups/wonder_hollow.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import caps  # noqa: E402
import masonry as M  # noqa: E402
import simple_bosses as B  # noqa: E402

LONG = 27.0
HOME = (384, 262)
#        kind, foot, breadth, stalk, seed
TALL = [("teal", 214, 306, 48, 20, 1), ("teal", 160, 214, 42, 17, 3), ("teal", 296, 134, 50, 21, 5), ("teal", 466, 122, 40, 16, 2), ("teal", 572, 222, 48, 20, 4), ("teal", 548, 346, 38, 15, 6), ("teal", 244, 404, 40, 16, 7), ("teal", 650, 296, 42, 17, 8), ("teal", 112, 300, 36, 14, 9), ("teal", 388, 100, 34, 13, 10)]
LOW = [("amber", 410, 338, 28, 6, 1), ("amber", 312, 200, 24, 5, 2), ("amber", 502, 296, 24, 5, 3), ("amber", 280, 356, 24, 5, 4), ("amber", 486, 186, 24, 5, 5), ("amber", 430, 352, 20, 4, 6)]
HITS = [(7.05, 0, -1), (15.2, 4, 1)]                                             # when it runs into which cap, and which way
PATH = [(0, (384, 470)), (2.8, (384, 346)), (4.6, (384, 346)), (5.5, (296, 318)), (6.35, (296, 318)), (6.75, (318, 366)), (7.6, (318, 366)), (8.15, (302, 318)), (10.5, (302, 318)), (11.4, (384, 330)), (11.75, (404, 336)),
        (12.75, (520, 292)), (14.1, (516, 262)), (14.45, (516, 262)), (14.85, (478, 318)), (15.7, (478, 318)), (16.2, (482, 278)), (18.6, (482, 278)), (19.6, (470, 330)), (22.0, (440, 316)), (23.2, (428, 306)), (40, (428, 306))]
SWINGS = [(8.35, -1), (8.8, -1), (9.25, -1), (16.4, 1), (16.85, 1), (17.3, 1)]
FLY = (11.75, 12.75)                                                            # thrown by a low cap, and down again
STAMP = 11.35
OVER = 17.6


def beast(t):
    """Where its foot is, how far it is off the ground, and how it holds itself."""
    x, y = key(t, (0, HOME), (6.35, HOME), (6.36, HOME), (7.05, (252, 304)), (7.45, (292, 292)), (10.2, (292, 292)), (10.7, (384, 262)), (14.45, (384, 262)), (15.2, (534, 236)), (15.6, (494, 246)), (18.4, (494, 246)), (20.6, (384, 262)))
    if 6.36 <= t < 7.05: k = (t - 6.36) / 0.69; k = k * k; x, y = HOME[0] + (252 - HOME[0]) * k, HOME[1] + (304 - HOME[1]) * k
    if 14.45 <= t < 15.2: k = (t - 14.45) / 0.75; k = k * k; x, y = HOME[0] + (534 - HOME[0]) * k, HOME[1] + (236 - HOME[1]) * k
    up = 0.0
    for a, b, high in ((7.05, 7.45, 9), (15.2, 15.6, 9), (10.2, 10.7, 22), (10.95, STAMP, 26), (18.4, 19.0, 6), (19.2, 19.8, 6), (20.0, 20.6, 6)):
        if a <= t < b: u = (t - a) / (b - a); up = high * 4 * u * (1 - u)
    return x, y, up


def pose(t):
    x, y, up = beast(t)
    rise = key(t, (3.2, 0.0), (4.6, 1.0), (20.6, 1.0), (22.2, 0.12))
    mood = "off" if t < 3.9 else "calm" if t < 4.4 else "shut" if 7.1 < t < 9.9 or 15.3 < t < 17.5 else "soft" if t > OVER else "cross"
    if t > 21.6: mood = "shut"
    run = 6.36 < t < 7.05 or 14.45 < t < 15.2
    wind = 5.5 < t < 6.36 or 13.6 < t < 14.45
    a = np.sin(t * 34) if run else 0
    l, r = (-38, 4 + 3 * a, max(0, 5 * a)), (38, 4 - 3 * a, max(0, -5 * a))
    if wind: q = np.sin(t * 13); l = (-38, 4 + 2 * max(0, q), 6 * max(0, -q)); r = (38, 4, 0)
    if up > 2 and t < 18: l, r = (-36, 4, 6), (36, 4, 6)
    if t > 20.6 or t < 4.0: l = r = None
    bow = 1.0 if 7.45 < t < 9.8 or 15.6 < t < 17.5 else 0.4 if wind else 0.0
    return B.Pose(rise=rise, eyes=mood, mask=3, cuffs=(2, 2), left=l, right=r, bow=bow, t=t if t < 21 else t * 0.6, light=1.0)


def sprung(t, a, far):
    """How far something bends that was hit at `a`: over at once, and back and forth until it stands."""
    u = t - a
    return 0.0 if u < 0 else far * np.exp(-u * 2.3) * np.cos(u * 11.0) * min(1, u / 0.05)


def turfed(s, grass):
    """The beast's back in the game's own grass: the tile lies on it, and its roundness is that tile's own tones stepped down, a step at a time."""
    from glade import GRASS
    rgb = s.rgb
    m = s.on & (rgb[..., 1] > rgb[..., 0] * 1.05) & (rgb[..., 1] > rgb[..., 2] * 1.35)
    ys, xs = np.nonzero(m)
    yy, xx = np.mgrid[0:s.on.shape[0], 0:s.on.shape[1]]
    cx, cy, rx, ry = (xs.min() + xs.max()) / 2, ys.max() - (ys.max() - ys.min()) * 0.46, (xs.max() - xs.min()) / 2 + 1, (ys.max() - ys.min()) * 0.56 + 1
    nx, ny = (xx - cx) / rx, (yy - cy) / ry
    nz = np.sqrt(np.clip(1 - nx * nx - ny * ny, 0, 1))
    L = -0.50 * nx - 0.62 * ny + 0.52 * nz
    step = np.select([L > 0.80, L > 0.46, L > 0.12, L > -0.20, L > -0.48], [1.0, 0.0, -1.0, -2.0, -3.0], -4.0)
    G = np.asarray(GRASS, np.float32)
    tile = grass[:16, :16] @ np.array([0.3, 0.6, 0.1]); lums = G @ np.array([0.3, 0.6, 0.1])
    idx = np.argmin(np.abs(tile[..., None] - lums), -1)
    t = np.clip(np.round(idx[(yy - s.oy) % 16, (xx - s.ox) % 16] + step), 0, 6).astype(int)
    out = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); out.rgb[:], out.on[:] = rgb, s.on
    out.rgb[m] = G[t][m]
    return out


class Hollow(Place):
    def __init__(self):
        super().__init__("hollow")
        spots = [(x, y, 34) for _, x, y, *_ in TALL] + [(x, y, 22) for _, x, y, *_ in LOW] + [(*HOME, 60)]
        self.items = [i for i in self.items if min(np.hypot(i[3] - x, i[4] - y) / r for x, y, r in spots) > 1]
        self.still_caps = {}
        self.tile = self.grass[18 * 16 - 8 + 8:, 20 * 16:].copy()
        for k, (kind, x, y, wide, high, seed) in enumerate(TALL):
            s, g = caps.cap(kind, wide, high, seed)
            self.still_caps[k] = (s, g)
            self.light(x, y - 2, 7.6 if wide > 41 else 6.2, caps.LIGHTS[kind], 0.60)
        self.tall_lamps = 0
        for (kind, x, y, wide, high, seed) in LOW: self.light(x, y, 3.2, caps.LIGHTS[kind], 0.46)
        for it in list(self.items):
            if it[5]: self.light(it[3], it[4] - 4, 3.4, (0.34, 1.0, 0.85), 0.40)
        self.light(HOME[0], HOME[1], 13.0, (0.46, 0.66, 0.66), 0.34, see=False)
        self.stone[:] = False
        self.img = self.img * np.array([0.72, 0.80, 0.98], np.float32)                               # the cave's grass, away from the sky, is a deeper green
        self.box = M.coffer(False)
        self.sunk = tuple(Sheet(q.on.shape[1], q.on.shape[0], q.ox, q.oy) for q in self.box)                     # as it sits in its back: its foot is under the grass
        for a, b in zip(self.sunk, self.box): a.rgb[:], a.on[:] = b.rgb, b.on; a.on[b.oy - 3:] = False
        self.still()


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH, SWINGS)
    fly = 0.0
    if FLY[0] <= t < FLY[1]: u = (t - FLY[0]) / (FLY[1] - FLY[0]); fly = 62 * 4 * u * (1 - u)
    bx, by, up = beast(t)
    P = pose(t)
    shake = sum(q * np.exp(-(t - a) * 6) for a, q in [(7.05, 7), (15.2, 7), (STAMP, 7), (OVER, 4), (10.7, 3)] if t >= a) + (1.2 if 3.2 < t < 4.6 else 0) + sum(1.6 * max(0, 1 - (t - a - 0.2) / 0.15) for a, _ in SWINGS if t >= a + 0.2)
    cx = key(t, (0, 384.0), (4.6, 384.0), (6.6, 330.0), (9.8, 330.0), (11.6, 400.0), (14.4, 430.0), (18.4, 430.0), (21.0, 384.0), (40, 384.0))
    cy = key(t, (0, 350.0), (3.4, 256.0), (6.6, 262.0), (40, 250.0))
    x0, y0 = int(cx - w / 2 + shake * np.sin(t * 91)), int(cy - high / 2 + shake * np.cos(t * 73))
    things, lamps, L = [], [(x, y - 6, 4.6, WARM, 0.50)], {}
    calm = key(t, (19.0, 0.0), (22.5, 1.0))
    for k, (kind, X, Y, wide, hi, seed) in enumerate(TALL):
        b = sum(sprung(t, a, side * 17.0) for a, q, side in HITS if q == k) + sum(sprung(t, STAMP + np.hypot(X - HOME[0], Y - HOME[1]) / 330, 3.0 * np.sign(X - HOME[0] + 0.1)) for _ in (0,))
        s, g = p.still_caps[k] if abs(b) < 0.6 else caps.cap(kind, wide, hi, seed, bend=b)
        things.append((Y, s, X, Y, g, True, 1.0, 0.80))
        flash = sum(0.5 * np.exp(-(t - a) * 1.6) for a, q, _ in HITS if q == k and t >= a)
        L[k] = 0.86 + 0.14 * np.sin(t * 1.2 + k) + flash + 0.35 * calm * (0.5 + 0.5 * np.sin(t * 1.8 - np.hypot(X - HOME[0], Y - HOME[1]) * 0.012))
    for k, (kind, X, Y, wide, hi, seed) in enumerate(LOW):
        pr = 0.0
        if k == 0: pr = 0.9 * max(0, 1 - abs(t - 11.72) / 0.10) + (0 if t < 11.8 else -0.35 * np.exp(-(t - 11.8) * 4) * np.cos((t - 11.8) * 26))
        s, g = caps.cap(kind, wide, hi, seed, press=float(np.clip(pr, -0.5, 1)))
        things.append((Y, s, X, Y, g, True, 1.0, 0.86))
    s, g = B.old_mossback(P); s = turfed(s, p.tile)
    things.append((by, s, bx, by - up, g, True))
    # the chest in its back, until it gives it up
    if t < 20.7:
        r = B.ease(P.rise); down = round(B.mix(15, 0, r)); lift = round(B.mix(0, 4, r))
        cy_ = by - up - 33 + down - lift - round(np.sin(P.t * 1.7) * 0.6)
        tilt = 1 if up > 3 else 0
        things.append((by + 0.2, p.sunk[0], bx + 13, cy_ - tilt + 3, p.sunk[1], False))
    else:
        u = min(1, (t - 20.7) / 0.6)
        X, Y = bx + 13 + (52 - 13) * u, by - 22 + 34 * u - 26 * 4 * u * (1 - u) * 0.6
        things.append((by + 12, p.box[0], X, Y, p.box[1], u >= 1)); lamps.append((X, Y, 3.6, (1.2, 0.95, 0.5), 0.7 * u))
    if fly > 3:                                                                  # who is in the air has a shade on the ground under him
        sh = Sheet(13, 7, 6, 3); yy, xx = np.mgrid[0:7, 0:13]; sh.on[:] = ((xx - 6) / 6.2) ** 2 + ((yy - 3) / 3.0) ** 2 < 1; sh.rgb[:] = (14, 22, 24)
        things.append((y - 14, sh, x, y, None, False, 0.55))
        f2 = f if (t * 8) % 2 < 1 or True else flipped(f)
        things.append((y + 30, f2, x, y - fly, None, False))
    else: things.append((y + 1, f, x, y, None, True))
    if P.eyes in ("cross", "soft"): lamps.append((bx, by + 8, 4.0, (1.2, 0.74, 0.3), 0.42))
    lamps.append((bx, by - 8, 6.4, (0.62, 1.0, 0.72), 0.26))

    def paint(v):
        u = t - STAMP                                                             # the shaken ring: the ground lifts in it, tile by tile as everything goes
        if 0 <= u < 1.1:
            r = np.hypot(v.xx - HOME[0], (v.yy - HOME[1]) * 1.06); R = 30 + u * 230
            k = np.clip(1 - np.abs(r - R) / 9, 0, 1) * (1 - u / 1.1) ** 0.5
            lift = (np.round(k * 5)).astype(int)
            yy, xx = np.mgrid[0:v.H, 0:v.W]
            v.img[:] = v.img[np.clip(yy + lift, 0, v.H - 1), xx] * (1 + 0.55 * k)[..., None]
            back = (r < R - 7) & (r > R - 13); v.img[back] *= 0.62
            crack = (np.abs(r - R + 2) < 1.4) & (specks(v.xx // 3, v.yy // 3, 5) > 0.35); v.img[crack] = (190, 235, 170); v.glow[crack] = 0.6 * (1 - u / 1.1)
        for a, k, side in HITS:                                                   # where it dug in its feet as it ran
            if t > a:
                for q in range(16):
                    s_ = q / 15; X = HOME[0] + (TALL[k][1] - side * 44 - HOME[0]) * s_; Y = HOME[1] + 2 + (TALL[k][2] - 2 - HOME[1]) * s_
                    for d in (-26, 26):
                        m = (np.abs(v.xx - X - d) < 5) & (np.abs(v.yy - Y - (q % 2) * 2) < 2); v.img[m] *= 0.80

    def air(v):
        for a, k, side in HITS:                                                   # light shaken out of the cap: it comes down slowly
            u = t - a
            if 0 <= u < 4.5:
                kind, X, Y, wide, hi, seed = TALL[k]
                c = caps.CAPS[kind][5]
                for q in range(130):
                    a1, r1 = h(q, 1, k) * 6.28, wide * 0.5 * (0.3 + 1.1 * h(q, 2, k)); fast = 16 + 50 * h(q, 3, k)
                    out = 1 - np.exp(-u * 3)
                    xx, yy_ = X + side * 12 + np.cos(a1) * (r1 + fast * out * 0.7) + np.sin(u * 1.6 + q) * 4, Y - hi - wide * 0.4 + np.sin(a1) * r1 * 0.5 - fast * out * 0.4 + u * u * (3 + 3 * h(q, 4, k)) + u * 6
                    b = min(1, 4.5 - u) * (0.5 + 0.5 * np.sin(t * 6 + q)) * np.clip(1.5 - u * 0.3, 0, 1)
                    if yy_ < Y + 20: add(v, xx, yy_, c, b)
        for a, _ in SWINGS:
            u = t - a - 0.2
            if 0 <= u < 0.4:
                px, py = along(a, *PATH); s_ = dict(SWINGS)[a]
                for q in range(14): an, sp = h(q, 1, int(a * 9)) * 6.28, 30 + 50 * h(q, 2, 3); add(v, px + s_ * 15 + np.cos(an) * sp * u, py - 12 + np.sin(an) * sp * u * 0.6 - 40 * u + 160 * u * u, (240, 220, 180), 0.9)
        if P.eyes == "shut" and t < 18:                                           # dazed: three sparks go round its head
            for q in range(3): an = t * 5 + q * 2.09; X, Y = bx + np.cos(an) * 21, by - 24 + np.sin(an) * 6; [add(v, X + i, Y + j, (255, 230, 130), 1.0 if i == j == 0 else 0.5) for i, j in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))]
        for a in (STAMP, 10.7, 7.05, 15.2):
            u = t - a
            if 0 <= u < 0.6:
                X, Y, _ = beast(a)
                for q in range(34): an, sp = h(q, 5, int(a * 7)) * 6.28, 40 + 90 * h(q, 6, 2); add(v, X + np.cos(an) * (30 + sp * u), Y + np.sin(an) * (14 + sp * u * 0.6) - 30 * u + 60 * u * u, (120, 130, 90), 1 - u / 0.6)
        if t > OVER: motes(v, int(70 * min(1, (t - OVER) / 3)), 31, (180, 80, 600, 400), (190, 255, 210), 10, 8, 0.8, 1.6, 0.2)
        motes(v, 46, 3, (110, 60, 660, 420), (120, 240, 205), 5, 8, 0.55)
        if t > 22.4:                                                              # it is asleep: a small breath of light now and then
            for q in range(3): u = ((t - 22.4) * 0.5 + q / 3) % 1; add(v, bx + 20 + u * 12, by - 22 - u * 26, (190, 255, 225), np.sin(u * np.pi)); add(v, bx + 21 + u * 12, by - 22 - u * 26, (190, 255, 225), np.sin(u * np.pi) * 0.6)
    im = p.picture(x0, y0, w, high, t, things, lamps, (0.10, 0.125, 0.15), levels=L, paint=paint, air=air, bloom=0.22)
    return im * fades(t, LONG)


SAID = [(0.4, 3.0, "Old Glowback's hollow", "Caps as tall as trees, and a small hill with a chest in it."), (4.4, 6.4, "It is not a hill", ""), (7.2, 9.8, "Let it run into a cap", "The cap throws it back, and it is dazed."), (11.3, 13.4, "It stamps", "The low caps throw you over the ring."), (20.8, 25.6, "It gives up its chest", "And goes back to sleep.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Hollow()
    save(film_frame(p, 7.25), os.path.join(out, "hollow.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "hollow.mp4"), said=SAID)
