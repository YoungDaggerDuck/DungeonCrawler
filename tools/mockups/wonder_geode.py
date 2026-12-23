# The Singing Geode (milestone 20): a hollow lined with crystals. Struck with a pick, a crystal rings and sends a ray of light to the next one it faces; struck again, it turns. When the
# ray has gone all the way round, the stone egg in the middle opens, and the chest is in it. Light bends in every crystal, so each lights the cave in its own colour.
#
#   python3 -I tools/mockups/wonder_geode.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from crystals import GLOWS, HUES, cluster, shards, spire  # noqa: E402
from brush import Canvas, tidy  # noqa: E402
import masonry as M  # noqa: E402

LONG = 22.0
RING = [("rose", 13.6, 19.2), ("violet", 9.6, 13.0), ("blue", 14.8, 7.8), ("aqua", 27.4, 7.8), ("jade", 32.6, 13.0), ("gold", 28.6, 19.2)]
EGG = (21.1 * 16, 15.6 * 16)
PATH = [(0, (340, 440)), (2.6, (250, 330)), (3.0, (240, 314)), (5.6, (240, 314)), (8.4, (262, 146)), (11.0, (262, 146)), (12.6, (300, 268)), (13.4, (337, 300)), (40, (337, 300))]
SWINGS = [(3.2, -1), (8.9, -1)]
WHEN = [3.4, 4.1, 4.8, 9.9, 10.6, 11.3]                                          # when the ray comes to each of them
TURN = (9.1, 9.8)                                                                # when the blue one, which faced the wall, is turned
OPENS = 12.4
ROCK = ramp("#10141f", "#1c2636", "#2e3d50", "#46596b", "#667c89", "#8ea5ab", "#bfd2ce")
place = lambda k: (RING[k][1] * 16, RING[k][2] * 16)
heart = lambda k: (place(k)[0], place(k)[1] - 24)


def egg(open_=0.0, lit=0.0, t=0.0):
    """
    The egg: a round stone four tiles across, rough and grey, cracked down its middle. As it opens its halves slide apart, and in the hollow of each stand small crystals, points
    inward. Gives the two halves and what lies between.
    """
    out = []
    for side in (-1, 1):
        c = Canvas(110, 84, 55, 66)
        gap = round(24 * open_)
        cx = side * gap
        X, Y = c.x - cx, c.y
        seam = 2.4 * np.sin(Y * 0.55) + 1.6 * np.sin(Y * 0.23 + 1)
        dome = (np.abs(X) / 30.5) ** 2.1 + (np.abs(Y + 23) / 25.5) ** 2.1 < 1
        half = dome & ((X * side) > seam * side)
        n = field(X + 200, Y + 200, 7, 5)
        s_ = c.lit(dome if gap == 0 else half, 0.9)
        L = 3.0 + 2.7 * (np.clip(-X / 30 * 0.55 - (Y + 23) / 25 * 0.75 + 0.15, -1, 1)) + (n - 0.5) * 2.2
        c.lay(half, tidy(np.clip(L, 0.4, 6), half, 6), ROCK, 0)
        for (x, y, r) in ((-18, -30, 6), (-8, -40, 5), (14, -34, 6), (20, -18, 5), (-22, -14, 5), (6, -12, 5), (-6, -22, 4), (24, -30, 4)):          # pits
            d = np.hypot((X - x) / r, (Y - y) / (r * 0.8)); m = half & (d < 1); c.tone[m] -= 1.1 * (1 - d[m]) + 0.4; c.tone[half & (d >= 1) & (d < 1.25) & (Y > y)] += 0.8
        c.tone[half & ~shifted(half, 0, -1) & (Y > -10)] = 0.2
        edge = half & ((X * side) < seam * side + 3.2)
        if open_ > 0.02:                                                          # the broken face of it, a line of light yet
            c.ramp[edge] = c.of(HUES["violet"]); c.tone[edge] = 5.4; c.shine[edge] = True
        else:
            c.ramp[edge] = c.of(HUES["violet"]); c.tone[edge] = np.where((X * side) < seam * side + 1.4, 1.0 + 4 * lit, 0.8 + 1.6 * lit)[edge]; c.shine[edge] = lit > 0.1
        out.append(c.done())
    return out


def bowls(seed=0, lit=1.0, t=0.0):
    """The two halves rolled over, hollow side up: a grey rind, a pale line, bands of blue and violet, and in the hollow points of crystal, each a facet with a tone of its own."""
    out = []
    for side in (-1, 1):
        c = Canvas(80, 64, 40, 46)
        X, Y = c.x, c.y + 17
        r = np.hypot(X / 27.0, Y / 19.5) + 0.05 * np.sin(np.arctan2(Y, X) * 5 + side) + 0.03 * np.sin(np.arctan2(Y, X) * 9 + 2 * side)
        side_ = (np.hypot(X / 27.0, (Y - 9) / 19.5) + 0.04 * np.sin(np.arctan2(Y, X) * 7) < 1) | (r < 1)
        c.lay(side_, 1.6 - 0.06 * Y - 0.03 * X + (field(X + 90, Y + 90, 5, 3) - 0.5) * 1.6, ROCK, 0); c.tone[side_ & ~shifted(side_, 0, -1)] = 0.2      # its outside, going down to the floor
        rim_ = r < 1; c.lay(rim_, 5.2 - 0.8 * (X + Y > 8), ROCK, 0)
        c.lay(r < 0.90, 2.0, HUES["violet"], 0)
        cells = [(h(k, 1, 7 + side) * 60 - 30, h(k, 2, 7 + side) * 44 - 22) for k in range(120)]
        d = np.stack([np.hypot(X - a, (Y - b) * 1.25) for a, b in cells]); q = np.argmin(d, 0); o = np.sort(d, 0)
        face = np.array([h(k, 3, 7) for k in range(120)])[q]
        sun = np.array([(-(a - 0) * 0.02 - b * 0.03) for a, b in cells])[q]                   # what faces the light, on the far side of the hollow, is brighter
        for lo, hi, hue, tt in ((0.0, 0.46, "violet", 1.7), (0.46, 0.68, "violet", 2.9), (0.68, 0.80, "blue", 3.8), (0.80, 0.90, "aqua", 4.6)):
            m = (r >= lo) & (r < hi)
            c.ramp[m] = c.of(HUES[hue]); c.tone[m] = (tt + (face - 0.5) * 2.6 - sun * (1 - r) * 2.2 - 0.5 + 0.9 * ((o[1] - o[0]) < 0.9) * (face > 0.5))[m]
        tip = (r < 0.72) & (d.min(0) < 0.9) & (face > 0.45); c.tone[tip] = 6.4
        c.shine[r < 0.90] = lit > 0.2
        out.append(c.done())
    return out


class Geode(Place):
    def __init__(self):
        super().__init__("geode")
        self.items = [i for i in self.items if min(np.hypot(i[3] / 16 - a, i[4] / 16 - b) for _, a, b in RING) > 2.2 and np.hypot(i[3] - EGG[0], (i[4] - EGG[1])) > 62]
        self.big = {}
        for k, (hue, x, y) in enumerate(RING):
            self.big[k] = [cluster(hue, k + 3, 1.12, q / 4 * 0.62) for q in range(5)]
            self.put(self.big[k][0][0], x, y)
        self.first = len(self.items) - 6
        # the rim: lesser ones along the wall, wherever there is wall to the north or at a side
        n = 0
        names = list(HUES)
        for y in range(2, self.th - 3):
            for x in range(2, self.tw - 2):
                if self.map[y][x] != ";": continue
                near = sum(self.map[y + j][x + i] == "%" for i in (-1, 0, 1) for j in (-1, 0, 1))
                if near < 2 or h(x, y, 77) > 0.50: continue
                if min(np.hypot(x + 0.5 - a, y + 0.6 - b) for _, a, b in RING) < 2.6 or abs(x - 21) < 4 and y > 20: continue
                a = np.arctan2(y - 14, x - 21); hue = names[(int((a + np.pi) / (2 * np.pi) * 6 + 0.5 + h(x, y, 5) * 1.3)) % 6]
                s, g = cluster(hue, n + 9, 0.42 + 0.34 * h(x, y, 6), 0.0, 4) if h(x, y, 7) < 0.62 else shards(hue, n, 0.0)
                self.put(s, x + 0.2 + 0.6 * h(x, y, 8), y + 0.9); n += 1
                if n % 2 == 0: self.light(x * 16 + 8, y * 16 + 6, 3.4, GLOWS[hue], 0.44)
        for k, (hue, x, y) in enumerate(RING): self.light(x * 16, y * 16 + 4, 7.4, GLOWS[hue], 0.72)
        self.lamps_from = len(self.lights) - 6
        self.light(EGG[0], EGG[1] + 4, 8.0, (0.85, 0.7, 1.25), 0.9); self.lamp_egg = len(self.lights) - 1
        self.eggs = {q: egg(q / 12, 1.0 if q else 0.0) for q in range(13)}
        self.bowls = bowls()
        self.warm = [egg(0, 0.5), egg(0, 1.0)]
        self.box = M.coffer(False)
        self.stone[:] = True
        self.still()


def ray(v, a, b, tones_, k=1.0, t=0.0, wide=3.0):
    """A ray from one place to another: a white thread in a sheath of its colour, with motes running along it."""
    ax, ay, bx, by = a[0] - v.x0, a[1] - v.y0, b[0] - v.x0, b[1] - v.y0
    X, Y = v.xx - v.x0, v.yy - v.y0
    L = np.hypot(bx - ax, by - ay)
    if L < 1: return
    s = ((X - ax) * (bx - ax) + (Y - ay) * (by - ay)) / L
    d = np.abs((X - ax) * (by - ay) - (Y - ay) * (bx - ax)) / L
    on = (s >= 0) & (s <= L)
    puls = 0.86 + 0.14 * np.sin(s * 0.35 - t * 16)
    v.out[on & (d < 0.75)] = np.asarray(tones_[6]) * min(1, k * 1.1) + v.out[on & (d < 0.75)] * max(0, 1 - k * 1.1)
    for w, c, q in ((1.8, 4, 0.55), (3.6, 3, 0.26), (7.0, 2, 0.12)):
        m = on & (d >= 0.75) & (d < w * wide / 3); v.out[m] += (np.asarray(tones_[c]) * q * k * puls[m][..., None])
    for q in range(int(L // 14)):
        u = (h(q, 1, 3) + t * (1.2 + h(q, 2, 3))) % 1 * L; w = (h(q, 3, 3) - 0.5) * 7
        x, y = a[0] + (bx - ax) / L * u - (by - ay) / L * w, a[1] + (by - ay) / L * u + (bx - ax) / L * w
        add(v, x, y, tones_[5], 0.7 * k)


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH, SWINGS)
    lit = [key(t, (a, 0.0), (a + 0.16, 1.0)) if t < 20 else 1.0 for a in WHEN]
    ring_ = [np.exp(-(t - a) * 2.0) if t >= a else 0 for a in WHEN]
    op = key(t, (OPENS, 0.0), (OPENS + 1.5, 1.0))
    cx, cy = key(t, (0, 300.0), (3.0, 268.0), (5.2, 268.0), (8.0, 300.0), (10.4, 337.0), (40, 337.0)), key(t, (0, 340.0), (3.0, 262.0), (5.2, 232.0), (8.0, 170.0), (9.6, 176.0), (12.0, 196.0), (40, 196.0))
    shake = sum(2.4 * max(0, 1 - (t - a - 0.2) / 0.2) for a, _ in SWINGS if t >= a + 0.2) + (1.6 * (1 - op) if 0 < op < 1 else 0)
    x0, y0 = int(cx - w / 2 + shake * np.sin(t * 90)), int(cy - high / 2 + shake * np.cos(t * 71))
    things = []
    L = {}
    for k in range(6):
        q = lit[k] * (0.80 + 0.20 * np.sin(t * 3 + k * 1.3)) + 0.25 * ring_[k]
        s, g = p.big[k][int(np.clip(round(q * 4), 0, 4))]
        X, Y = place(k)
        sh = int(round(1.4 * np.sin(t * 80) * (ring_[k] > 0.35)))
        things.append((Y + 0.2, s, X + sh, Y, g if q > 0.1 else None, False))
        L[p.lamps_from + k] = min(1.25, q)
    total = sum(lit)
    if op <= 0.0: (a, ag), (b, bg) = (p.warm[1] if t > OPENS - 0.7 else p.warm[0]) if t > WHEN[5] + 0.5 else p.eggs[0]
    else: (a, ag), (b, bg) = p.eggs[int(round(op * 12))]
    X, Y = EGG
    if op > 0.2: things.append((Y - 4, p.box[0], X, Y - 6, p.box[1], False))
    if op < 0.62: things += [(Y, a, X, Y, ag, True), (Y + 0.1, b, X, Y, bg, op > 0)]
    else:
        roll = (op - 0.62) / 0.38
        for q, side in ((0, -1), (1, 1)): things.append((Y + 0.1 * q, p.bowls[q][0], X + side * (29 + 9 * roll), Y + 2, p.bowls[q][1], True, 1.0, 0.82))
    things.append((y + 1, f, x, y, None, True))
    L[p.lamp_egg] = 0.18 * (total > 5.5) + 0.95 * op

    def air(v):
        # the ray, from one to the next as far as it has come
        for k in range(6):
            if lit[k] <= 0: continue
            hue = HUES[RING[k][0]]
            if k == 2 and t < TURN[1]:                                               # the blue one faces the wall, until it is struck
                go = key(t, (WHEN[2] + 0.15, 0.0), (WHEN[2] + 0.35, 1.0))
                turned = key(t, (TURN[0], 0.0), (TURN[1], 1.0))
                ang = -2.0 + turned * (2.0 + np.arctan2(heart(3)[1] - heart(2)[1], heart(3)[0] - heart(2)[0]))
                far = (70 if turned < 0.15 else 180) * go
                a = heart(2); ray(v, a, (a[0] + np.cos(ang) * far, a[1] + np.sin(ang) * far), hue, 0.85, t)
                if turned < 0.05 and go > 0.9:
                    for q in range(5): add(v, a[0] + np.cos(ang) * far + (h(q, int(t * 12), 1) - 0.5) * 9, a[1] + np.sin(ang) * far + (h(q, int(t * 12), 2) - 0.5) * 9, hue[6], 0.9)
                continue
            if k < 5:
                a, b = heart(k), heart(k + 1)
                go = key(t, ((WHEN[k] + 0.15) if k != 2 else TURN[1], 0.0), (WHEN[k + 1], 1.0)) if k != 2 or t < WHEN[3] else 1.0
                ray(v, a, (a[0] + (b[0] - a[0]) * go, a[1] + (b[1] - a[1]) * go), hue, 0.85, t)
            go = key(t, (WHEN[5] + 0.45, 0.0), (WHEN[5] + 0.8, 1.0))
            if go > 0:                                                                # and from all six to the egg
                a, b = heart(k), (EGG[0], EGG[1] - 24)
                kk = 0.85 * (1 - 0.75 * op)
                ray(v, a, (a[0] + (b[0] - a[0]) * go, a[1] + (b[1] - a[1]) * go), hue, kk, t)
        for k in range(6):                                                           # each rings: a circle of its colour goes out
            q = t - WHEN[k]
            if 0 <= q < 0.8:
                X, Y = heart(k); r = np.hypot(v.xx - X, (v.yy - Y) * 1.1)
                v.out += (np.clip(1 - np.abs(r - 8 - q * 70) / 2.6, 0, 1) * (1 - q / 0.8))[..., None] * np.asarray(HUES[RING[k][0]][4]) * 0.9
        for a, side in SWINGS:
            q = t - a - 0.2
            if 0 <= q < 0.45:
                for k in range(18):
                    an, sp = h(k, 1, int(a * 9)) * 6.28, 30 + 60 * h(k, 2, 3)
                    add(v, x + side * 15 + np.cos(an) * sp * q, y - 14 + np.sin(an) * sp * q * 0.6 - 50 * q + 170 * q * q, (255, 220, 240), 0.9)
        if op > 0:
            X, Y = EGG[0], EGG[1] - 22                                                  # white light goes up out of it, and the crystals' air bends it to a bow all round
            r = np.hypot(v.xx - X, (v.yy - Y) * 1.12)
            v.out += (np.clip(1 - r / 58, 0, 1) ** 1.8 * op)[..., None] * np.array([44, 36, 60])
            u = np.clip((r - (54 + 10 * op)) / 17, 0, 1)
            bow = np.where((u > 0) & (u < 1), np.sin(u * np.pi), 0) * op * (0.75 + 0.12 * np.sin(t * 1.3))
            k = np.floor(u * 6); col = np.array([(255, 90, 90), (255, 170, 70), (240, 235, 90), (110, 230, 130), (90, 170, 255), (190, 110, 255)], np.float32)[np.clip(5 - k, 0, 5).astype(int)]
            v.out += bow[..., None] * col * 0.36
            motes(v, 40, 12, (X - 60, Y - 70, X + 60, Y + 30), (255, 240, 255), 16, 4, 0.9 * op)
        for k in range(6):
            if lit[k] > 0.3:
                X, Y = place(k); motes(v, 12, 60 + k, (X - 40, Y - 60, X + 40, Y + 12), HUES[RING[k][0]][5], 9, 4, 0.8 * lit[k])
        motes(v, 40, 3, (110, 60, 570, 360), (190, 170, 255), 4, 6, 0.4)
    im = p.picture(x0, y0, w, high, t, things, [(x, y - 6, 4.8, WARM, 0.6)], (0.085, 0.085, 0.15), levels=L, air=air, bloom=0.28, hide=set(range(p.first, p.first + 6)))
    return im * fades(t, LONG)


SAID = [(0.4, 3.0, "The Singing Geode", "Every crystal is a note, and a lens."), (4.9, 8.6, "The ray stops short", "One of them faces the wall."), (9.0, 11.6, "Struck, it turns", "And the light goes on."), (13.8, 18.0, "The egg opens", "")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Geode()
    save(film_frame(p, 16.0), os.path.join(out, "geode.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "geode.mp4"), said=SAID)
