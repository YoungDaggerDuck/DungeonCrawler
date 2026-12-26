# The Moonlit Grove (milestone 20): a glade that has a night of its own. Its trees are the game's own birches and broadleaves with leaves of light. They are asleep until the pale stag goes
# by; each it passes wakes, and lets a few leaves fall. It is only to be looked at; whoever follows the stag is shown the way to another wonder.
#
#   python3 -I tools/mockups/wonder_grove.py out-folder [film]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
from brush import Canvas, tidy  # noqa: E402

LONG = 26.0
ICE = ramp("#10224a", "#1f3f7c", "#3569a8", "#5c9ccf", "#93cde8", "#c9eff6", "#ffffff")
LILAC = ramp("#231a50", "#43307e", "#6c4eae", "#9a78d6", "#c7a6f0", "#eccffc", "#ffffff")
COAT = ramp("#3a4676", "#6878ae", "#9cabd8", "#cbd7f0", "#ecf3fd", "#ffffff")
POND = (24.4 * 16, 15.1 * 16)
STAG = [(0, (300, 266)), (6.4, (300, 266)), (8.6, (372, 304)), (10.6, (462, 292)), (12.6, (506, 236)), (14.4, (478, 176)), (16.4, (386, 152)), (18.0, (314, 172)), (40, (314, 172))]
PATH = [(0, (392, 470)), (3.6, (392, 356)), (8.2, (392, 356)), (9.6, (420, 340)), (12.0, (470, 312)), (14.0, (470, 300)), (40, (470, 300))]
GONE = 19.6                                                                     # when it turns to light and goes


def stag(step=None, head=0.0, t=0.0):
    """
    The stag, looking east: a pale coat, slender legs, and antlers that are branches with buds of light. `step` where its legs are in a stride (0 to 1), or None for standing; `head` how
    far it has bent to drink.
    """
    c = Canvas(76, 84, 32, 66)
    bob = 0 if step is None else round(0.8 * np.sin(step * 4 * np.pi))
    def leg(x, ph, near):
        sw = 0 if step is None else np.sin((step + ph) * 2 * np.pi)
        up = 0 if step is None else max(0, np.cos((step + ph) * 2 * np.pi)) * 3.2
        knee = (x + sw * 2.6 + (0.8 if near else 0), -10.0 - up * 0.4)
        foot = (x + sw * 6.0, -0.6 - up)
        c.lay(c.stroke([(x, -19, 4.6), (*knee, 2.6), (*foot, 2.2)], None), 3.2 - 0.1 * (c.y + 18) * 0.6 if near else 1.4, COAT, 0, edge=(1.4 if near else 0.6, 4.4 if near else 1.8))
        c.dot(foot[0], foot[1], 0); c.dot(foot[0] + 1, foot[1], 0)
    for x, ph in ((-9, 0.55), (10, 0.05)): leg(x, ph, False)
    nx, ny = 15 + 7 * head, -37 + 27 * head
    neck = c.stroke([(9, -23 + bob, 10), (13 + 2 * head, -29 + 9 * head + bob, 7.4), (nx, ny + bob, 5.4)], None)
    body = c.shape([(-14, -25 + bob), (-9, -28 + bob), (0, -26.6 + bob), (8, -28.4 + bob), (13, -25 + bob), (12.4, -18.6 + bob), (6, -16 + bob), (-2, -17.4 + bob), (-9, -15.8 + bob), (-14, -18.4 + bob)])
    whole = body | neck
    s_ = c.lit(whole, 1.0)
    c.lay(whole, tidy(np.clip(3.5 + 2.4 * (s_ - 0.6) - 0.10 * (c.y + 22), 0.6, 5), whole, 5), COAT, 2, 1.0, edge=(1.4, 5))
    for (x, y) in ((-9, -25), (-6, -23), (-3, -25), (0, -22), (-11, -22), (3, -24), (-5, -20)): c.dot(x, y + bob, 5)
    c.lay(c.shape([(-14, -26 + bob), (-17.6, -23.6 + bob), (-16, -20 + bob), (-13.4, -22 + bob)]), 4.6, COAT, 0, edge=(2, 5))
    for x, ph in ((-11.4, 0.05), (8, 0.55)): leg(x, ph, True)
    hd = c.shape([(nx - 3.6, ny - 3.6 + bob), (nx + 1, ny - 4.8 + bob), (nx + 5, ny - 2.6 + 2.2 * head + bob), (nx + 9.4, ny + 0.4 + 3.4 * head + bob), (nx + 8.6, ny + 2.6 + 3.2 * head + bob), (nx + 3, ny + 2.4 + bob), (nx - 2.6, ny + 3 + bob)])
    c.lay(hd, 3.6 - 0.35 * (c.y - ny - bob), COAT, 1, 1.2, edge=(1.6, 5))
    c.dot(nx + 8.6, ny + 1 + 3.2 * head + bob, 0); c.dot(nx + 3, ny - 1.2 + 0.6 * head + bob, 0); c.dot(nx + 2.4, ny - 2 + 0.6 * head + bob, 5)
    c.lay(c.shape([(nx - 4, ny - 3 + bob), (nx - 8.4, ny - 5 + bob), (nx - 7, ny - 1.8 + bob)]), 3.0, COAT, 0, edge=(1.4, 4.4))
    # the antlers: two beams that sweep back and up, tines going forward from each
    a = 0.95 * head
    R = lambda x, y: (nx - 0.5 + x * np.cos(a) - y * np.sin(a), ny - 4 + bob + x * np.sin(a) + y * np.cos(a))
    for k, (dx, tone) in enumerate(((2.4, 3.0), (-1.0, 4.6))):
        beam = [(0, 0), (-3.6, -6), (-3.4, -13), (0.6, -19), (6, -22)]
        pts = [R(x + dx, y + (1 if k == 0 else 0)) for x, y in beam]
        q = [c.stroke([(*pts[0], 2.6), (*pts[2], 2.2), (*pts[4], 1.4)] if False else [(*p, w) for p, w in zip(pts, (2.6, 2.4, 2.2, 1.9, 1.4))], None)]
        for (x0, y0, x1, y1) in ((-3.6, -6, 2.6, -9.4), (-3.4, -13, 3.6, -15.4), (0.6, -19, 0.4, -25), (-3.5, -10, -8.4, -14.4), (-1.6, -16.6, -6.4, -21.6)):
            p0, p1 = R(x0 + dx, y0 + (1 if k == 0 else 0)), R(x1 + dx, y1 + (1 if k == 0 else 0)); q.append(c.stroke([(*p0, 1.9), (*p1, 1.2)], None))
            if k == 1 or x1 > 0: c.lay(c.disc(p1[0], p1[1], 1.3), 6, ICE, 0, shine=True)
        for m in q: c.lay(m, tone, ICE, 0, shine=True)
        for (x1, y1) in ((2.6, -9.4), (3.6, -15.4), (0.4, -25), (-8.4, -14.4), (-6.4, -21.6), (6, -22)):
            p1 = R(x1 + dx, y1 + (1 if k == 0 else 0))
            c.lay(c.disc(p1[0], p1[1], 1.25), 6, ICE, 0, shine=True)
    return c.done()


def night_tree(s, tones_):
    """The game's own tree in leaves of light: its trunk stays, its leaves take a new ramp tone for tone. Gives the tree and its leaves alone."""
    rgb = s.rgb.astype(np.float32)
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    leaf = s.on & ((g > r * 1.04) & (g > b * 1.02) | (b > r * 1.08) & (g > r))
    lum = rgb @ np.array([0.3, 0.55, 0.15])
    v = lum[leaf]; lo, hi = np.percentile(v, 2), np.percentile(v, 98)
    t = np.clip((lum - lo) / (hi - lo), 0, 1) * 4.3 + 0.2
    out, glow = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy), Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy)
    out.rgb[:], out.on[:] = s.rgb, s.on
    c = tones(tones_, t)
    out.rgb[leaf] = c[leaf] * 0.55
    glow.rgb[leaf], glow.on[:] = c[leaf], leaf
    return out, glow


class Grove(Place):
    def __init__(self):
        super().__init__("grove")
        rows = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "stages", "grove.layers")).read().split("\n")
        rows = rows[rows.index("") + 1:]
        keep, self.trees, self.leaf_items = [], [], {}
        for it in self.items:
            tx, ty = it[3] // 16, it[4] // 16 - 1
            ch = rows[ty][tx] if ty < len(rows) and tx < len(rows[ty]) else "."
            if ch in "BT": self.trees.append((it, ch))
            else: keep.append(it)
        self.items = keep
        self.stone[:] = False
        self.img = self.img * np.array([0.62, 0.86, 1.30], np.float32)                              # a night's green leans to blue
        for k, (it, ch) in enumerate(sorted(self.trees, key=lambda q: q[0][0])):
            a, g = night_tree(it[2], ICE if ch == "B" else LILAC)
            X, Y = it[3], it[4]
            self.put(a, X / 16, Y / 16, shade=False)
            self.put(g, X / 16, Y / 16, shade=False, shines=True); self.leaf_items[len(self.items) - 1] = k
            self.items[-1][0] += 0.05
            self.light(X, Y - 6, 5.4, (0.36, 0.72, 1.25) if ch == "B" else (0.80, 0.52, 1.25), 0.46, see=False)
        self.trees = [(it[3], it[4], ch, it[2]) for it, ch in sorted(self.trees, key=lambda q: q[0][0])]
        self.light(POND[0], POND[1], 9.0, (0.42, 0.62, 1.10), 0.62, see=False)
        w = self.area(self.at_("&"))
        c = self.img
        self.water = w & (c[..., 2] > c[..., 0] * 1.5) & (cv2.distanceTransform(w.astype(np.uint8), cv2.DIST_L2, 5) > 3)
        # when the stag has gone by each tree: the moment it is nearest to it on its round
        ts = np.arange(6.6, 18.4, 0.05)
        P = np.array([along(q, *STAG) for q in ts])
        self.when = []
        for (X, Y, ch, _) in self.trees:
            a = np.arctan2((Y - 10 - POND[1]) * 1.25, X - POND[0]); b = np.arctan2((P[:, 1] - POND[1]) * 1.25, P[:, 0] - POND[0])
            d = np.abs((b - a + np.pi) % (2 * np.pi) - np.pi); self.when.append(ts[np.argmin(d)] + 0.15)
        self.still()


def film_frame(p, t, w=480, high=270):
    x, y, f = walker(t, PATH)
    level = [key(t, (a, 0.0), (a + 0.9, 1.0)) for a in p.when]
    cx, cy = key(t, (0, 392.0), (40, 392.0)), key(t, (0, 384.0), (4.2, 268.0), (8.0, 256.0), (12.0, 226.0), (40, 226.0))
    x0, y0 = int(cx - w / 2), int(cy - high / 2)
    things = [(y + 1, f, x, y, None, True)]
    sx, sy = along(t, *STAG)
    lamps = [(x, y - 6, 4.4, WARM, 0.42)]
    fade = key(t, (GONE, 1.0), (GONE + 1.3, 0.0))
    if fade > 0.02:
        sx2, _ = along(t + 0.05, *STAG)
        walking = 6.4 < t < 18.0
        gone = sum(np.hypot(b[1][0] - a[1][0], b[1][1] - a[1][1]) * max(0, min(1, (t - a[0]) / (b[0] - a[0]))) for a, b in zip(STAG, STAG[1:]) if t > a[0])
        head = key(t, (0, 1.0), (4.2, 1.0), (5.2, 0.0))
        s, g = stag((gone / 40) % 1 if walking else None, head, t)
        west = t > 12.7 and (sx2 < sx - 0.01 or t > 18.0) or 12.6 < t <= 12.7
        if t > 18.7: west = False                                                    # it looks back once
        if west: s, g = flipped(s), flipped(g)
        things.append((sy + 1, s, sx, sy, g, fade > 0.6, fade))
        lamps.append((sx, sy - 24, 5.6, (0.80, 0.96, 1.25), 0.72 * fade))
    L = {k: 0.10 + 1.0 * level[k] * (0.92 + 0.08 * np.sin(t * 1.4 + k)) for k in range(len(p.trees))}

    def paint(v):
        w_ = p.water[v.q]
        X, Y = v.xx, v.yy
        v.img[w_] = v.img[w_] * np.array([0.42, 0.52, 0.85])
        if w_.any():
            # the moon in it, broken by whatever moves the water
            stir = 0.5 + 2.2 * np.exp(-max(0, t - 4.6) * 0.6) * (t > 4.4)
            wob = np.sin(Y * 0.55 + t * 2.0) * stir * 0.9 + np.sin(Y * 0.23 - t * 1.3) * stir
            r = np.hypot(X - POND[0] - wob, (Y - POND[1] + 4))
            moon = w_ & (r < 12.5)
            v.img[moon] = tones(ICE, 5.2 - 0.03 * (X + Y - POND[0] - POND[1] + 10) - 1.0 * (np.hypot(X - POND[0] - 4 - wob, Y - POND[1] + 7) < 3.2) - 1.0 * (np.hypot(X - POND[0] + 4 - wob, Y - POND[1] - 1) < 2.2))[moon]; v.glow[moon] = 0.80
            glim = w_ & ~moon & (np.abs(X - POND[0] - wob * 2) < 15 + (Y - POND[1]) * 0.35) & (np.floor(Y / 2 + t * 1.5).astype(int) % 3 == 0) & (Y > POND[1] + 7) & (specks(X // 5, Y // 2 + int(t * 3), 5) > 0.45)
            v.img[glim] = np.asarray(ICE[4]); v.glow[glim] = 0.8
            star = w_ & ~moon & (specks(X, Y, 41) > 0.990); v.img[star] = ICE[5]; v.glow[star] = 0.5 + 0.4 * np.sin(t * 2 + X[star])
            if t < 6.2:                                                               # rings from where it drinks
                for q in range(3):
                    u = (t * 0.5 + q / 3) % 1; r = np.hypot(X - 330, (Y - 256) * 1.4); m = w_ & (np.abs(r - u * 34) < 0.8); v.img[m] = v.img[m] * u + np.asarray(ICE[5]) * (1 - u); v.glow[m] = 0.6 * (1 - u)

    def air(v):
        shaft(v, POND[0], POND[1] + 2, 60, 190, (30, 44, 78), 1.0, lean=0.30, seed=2)
        for k, (X0, Y0, ch, s0) in enumerate(p.trees):                                    # leaves of light come down from every tree that has woken
            a = t - p.when[k]
            if a < 0: continue
            c = np.asarray((ICE if ch == "B" else LILAC)[5], np.float32)
            for q in range(13):
                long = 3.6 + 2.6 * h(q, k, 1); u = (a / long + h(q, k, 2) * 0.9 - 0.9)
                if u < 0: continue
                u = u % 1 if q > 5 else u
                if u > 1: continue
                X = X0 + (h(q, k, 3) - 0.5) * 40 + np.sin(t * 1.7 + q * 2 + k) * 5 + u * 14; Yy = Y0 - 46 + 30 * h(q, k, 4) + u * (44 - 20 * h(q, k, 4))
                b = min(1, u * 6) * min(1, (1 - u) * 5) * 0.95
                add(v, X, Yy, c, b); add(v, X + (1 if np.sin(t * 5 + q) > 0 else -1), Yy + (1 if np.sin(t * 5 + q) > 0.5 else 0), c, b * 0.7)
        motes(v, 54, 21, (120, 70, 660, 420), (214, 255, 150), 3, 12, 0.85, 1.9, 0.3)
        if t > GONE:                                                                 # the stag goes up as light
            q = t - GONE
            for k in range(150):
                a = h(k, 1, 9); z = q * (12 + 26 * h(k, 2, 9)) + 2
                b = min(1, q * 1.5) * max(0, 1 - q / (2.4 + 2.6 * h(k, 3, 9)))
                X = sx + (h(k, 4, 9) - 0.5) * 34 + np.sin(q * 2 + k) * (2 + 5 * q); Yy = sy - 10 - 34 * h(k, 5, 9) - z
                add(v, X, Yy, (190, 230, 255), b)
                if k % 4 == 0: add(v, X + 1, Yy, (190, 230, 255), b * 0.5); add(v, X, Yy + 1, (190, 230, 255), b * 0.5)
    im = p.picture(x0, y0, w, high, t, things, lamps, (0.075, 0.10, 0.22), day=np.array((0.045, 0.075, 0.17), np.float32), levels=L, paint=paint, air=air, bloom=0.22,
                   shines=lambda k, X, Y: 0.20 + 0.62 * level[p.leaf_items[k]] if k in p.leaf_items else 1.0)
    return im * fades(t, LONG)


SAID = [(0.5, 4.0, "The Moonlit Grove", "A glade with a night of its own."), (5.2, 9.0, "The pale stag", "Every tree it passes wakes."), (14.8, 18.6, "Follow it", "It knows the way to the next wonder.")]

if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    p = Grove()
    save(film_frame(p, 17.4), os.path.join(out, "grove.png"), 4)
    if len(sys.argv) > 2: film(lambda t: film_frame(p, t), LONG, os.path.join(out, "grove.mp4"), said=SAID)
