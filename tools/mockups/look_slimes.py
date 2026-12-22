# Mock-ups of eight slimes and what each can do (22 December 2026; the owner: "let's focus on a few enemis and what they can do!
# Try to work on some different slime enemies"). Each is played out in a room the game painted (tests/Game/StageShots.cs), with
# the explorer the owner chose (look_player.py) and their tools. Writes build/mockups/slimes/: the list, the five the
# owner chose frame by frame and as a film, and the three that wait.
#
# A room is 120 by 92 pixels, its floor from 20 down. Everything in it is drawn from the far side to the near, then lit: the
# dark of the cave, the light the player carries, and whatever a slime gives of itself.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from look_player import LOOKS, figure, slash
from look_tools import tool
from slimes import *

W, H, T = 120, 92, 48
HERO = LOOKS[1]
WHITE = hexc("#ffffff")


class Room:
    """One room at one moment."""

    def __init__(self, stage, dark):
        im = Image.open(f"build/shots/stages/{stage}.png").convert("RGB").crop((4, 20, 4 + W, 20 + H))
        self.img = np.asarray(im).astype(float).copy()
        self.dark, self.things, self.under, self.over, self.lights = dark, [], [], [], []

    def shade(self, x, y, wide):
        for v in range(-2, 3):
            for u in range(-wide, wide + 1):
                X, Y = int(x + u), int(y + v)
                if (u / max(1, wide / 2)) ** 2 + (v / 2.2) ** 2 <= 1 and 0 <= X < W and 0 <= Y < H: self.img[Y, X] *= np.array([0.60, 0.58, 0.66])

    def put(self, sheet, x, y, mirror=False, shadow=0, tint=None, amount=0.6, alpha=1.0, order=0):
        self.things.append((y, order, len(self.things), sheet, int(round(x)), int(round(y)), mirror, tint, amount, alpha))
        if shadow: self.shade(x, y - 1, shadow)

    def slime(self, kind, x, y, mirror=False, tint=None, amount=0.6, alpha=1.0, order=0, **how):
        go = {k: v for k, v in how.items() if k != "go"}
        lift = go.get("lift", 0)
        self.put(slime(kind, **go), x, y, mirror, max(6, int(go.get("w", 16) * (1.0 if lift < 3 else 0.7)) + 1), tint, amount, alpha, order)

    def hero(self, x, y, facing="side", step=None, held=None, mirror=False, tint=None, amount=0.45, lift=0, alpha=1.0, order=0):
        self.put(figure(HERO, facing, step, tool(*held) if held else None), x, y - lift, mirror, 11, tint, amount, alpha, order)

    def light(self, x, y, reach, colour): self.lights.append((x, y, reach, np.array(colour)))

    def dot(self, x, y, c, when="over"):
        X, Y = int(round(x)), int(round(y))
        if 0 <= X < W and 0 <= Y < H: self.img[Y, X] = c

    def draw(self):
        for f in self.under: f(self)
        for (_, _, _, s, x, y, mirror, tint, amount, alpha) in sorted(self.things, key=lambda t: (t[0] + (t[1] if abs(t[1]) >= 50 else 0), t[1], t[2])):
            for j, i in zip(*np.nonzero(s.on)):
                u = i - s.ox
                X, Y = x + (-u - 1 if mirror else u), y + j - s.oy
                if not (0 <= X < W and 0 <= Y < H): continue
                c = s.rgb[j, i]
                if tint is not None: c = c * (1 - amount) + tint * amount
                self.img[Y, X] = c if alpha >= 1 else self.img[Y, X] * (1 - alpha) + c * alpha
        for f in self.over: f(self)
        if self.dark is not None:
            yy, xx = np.mgrid[0:H, 0:W]
            total = np.zeros((H, W, 3)) + np.array(self.dark)
            for (x, y, reach, colour) in self.lights:
                d = np.clip(1 - np.hypot(xx - x, (yy - y) * 1.1) / reach, 0, 1) ** 1.25
                total += d[..., None] * colour
            self.img = self.img * np.minimum(total, 1.18)
        return np.clip(self.img, 0, 255)


# ---- What flies about ----

def droplets(kind, x, y, p, n=7, far=17, high=11):
    """Drops thrown out all round, p from 0 to 1: long as they leave, round as they fall, each with its own light and edge."""
    def f(room):
        t = KINDS[kind]
        for i in range(n):
            a = i / n * 2 * np.pi + 0.4
            X, Y = x + np.cos(a) * far * p, y - 3 + np.sin(a) * far * 0.5 * p - np.sin(np.pi * p) * high * (0.7 + 0.3 * (i % 3))
            long = 2 if p < 0.35 else 0
            for (u, v, c) in [(0, 0, 3), (1, 0, 2), (0, 1, 2), (1, 1, 1), (-1, 0, 0), (-1, 1, 0), (2, 0, 0), (2, 1, 0), (0, -1, 0), (1, -1, 0), (0, 2, 0), (1, 2, 0)]:
                room.dot(X + u, Y + v, t[c])
            for q in range(long): room.dot(X - np.cos(a) * (2 + q), Y - np.sin(a) * (2 + q), t[1])
            if p < 0.7: room.dot(X, Y, t[4])
    return f


def wave(x, y, r, colour, thick=1.6):
    """A ring running out over the floor."""
    def f(room):
        for Y in range(max(0, int(y - r)), min(H, int(y + r) + 1)):
            for X in range(max(0, int(x - r - 1)), min(W, int(x + r) + 2)):
                d = np.hypot(X - x, (Y - y) / 0.5)
                if abs(d - r) < thick: room.img[Y, X] = room.img[Y, X] * 0.25 + colour * 0.75
    return f


def fire(x, y, t, size=1.0):
    """A patch of burning ground."""
    s = Sheet(24, 24, 12, 20)
    rows = FLAME[t % 3]
    s.rows(-4, -6, rows, FIRE)
    if size > 1:
        s.rows(-9, -4, FLAME[(t + 1) % 3][2:], FIRE); s.rows(1, -4, FLAME[(t + 2) % 3][2:], FIRE)
    return s


def skull(turn):
    s = Sheet(16, 16, 8, 8)
    rows, colours = SKULL
    rows = [r for r in rows]
    if turn % 4 == 1: rows = ["".join(rows[7 - j][i] for j in range(8)) for i in range(8)]
    if turn % 4 == 2: rows = [r[::-1] for r in rows[::-1]]
    if turn % 4 == 3: rows = ["".join(rows[j][7 - i] for j in range(8)) for i in range(8)]
    s.rows(-4, -4, rows, colours)
    return s


def stars(x, y, t):
    def f(room):
        for i in range(3):
            a = t * 0.7 + i * 2.1
            X, Y = x + np.cos(a) * 8, y + np.sin(a) * 2.5
            for (u, v) in [(0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)]: room.dot(X + u, Y + v, hexc("#ffe06a") if (u, v) != (0, 0) else WHITE)
    return f


def spark(x, y, k):
    def f(room):
        for (u, v) in [(1, 0), (-1, 0), (0, 1), (0, -1), (0.7, 0.7), (-0.7, 0.7), (0.7, -0.7), (-0.7, -0.7)]:
            for d in range(1 + k, 4 + k * 2): room.dot(x + u * d, y + v * d, WHITE if d < 3 + k else hexc("#ffe06a"))
    return f


def cloud(x, y, r, strength, t):
    """Spores: round puffs drifting out, a colour of its own to the air within."""
    def f(room):
        rng = np.random.RandomState(7)
        for i in range(int(26)):
            a, d = rng.rand() * 2 * np.pi, np.sqrt(rng.rand()) * r
            X, Y = x + np.cos(a + t * 0.02) * d, y - 5 + np.sin(a + t * 0.02) * d * 0.55 - (t * 0.15 + i) % 4
            big = 2 + i % 3
            for v in range(-big, big + 1):
                for u in range(-big, big + 1):
                    if u * u + v * v > big * big + 0.8: continue
                    XX, YY = int(X + u), int(Y + v)
                    if not (0 <= XX < W and 0 <= YY < H): continue
                    c = hexc("#8ef0c4") if (u + v) < 0 else hexc("#4fc4a2")
                    room.img[YY, XX] = room.img[YY, XX] * (1 - 0.42 * strength) + c * 0.42 * strength
        for i in range(20):
            a, d = rng.rand() * 2 * np.pi, np.sqrt(rng.rand()) * r
            if (i + t) % 5 < 3 and strength > 0.3: room.dot(x + np.cos(a) * d, y - 6 + np.sin(a) * d * 0.55 - (t * 0.3 + i) % 6, hexc("#eafff0"))
    return f


def lying(wide, high, t, eyes=False):
    """The puddle slime as it lies in wait: a pool on the floor as any other, but that it bubbles."""
    s = Sheet(48, 24, 24, 12)
    tone = KINDS["puddle"]
    inside = lambda u, v: (u / (wide / 2)) ** 2 + (v / (high / 2)) ** 2 <= 1 - 0.10 * np.sin(u * 0.9 + 1)
    for v in range(-high, high + 1):
        for u in range(-wide, wide + 1):
            if not inside(u, v): continue
            rim = not (inside(u - 1, v) and inside(u + 1, v) and inside(u, v - 1) and inside(u, v + 1))
            a, b = u / wide * 2, v / high * 2
            n = 1 if rim and b < 0.2 else 5 if rim else 3 if (abs(b + 0.35 + a * 0.12) < 0.16 and -0.62 < a < 0.1) else 2
            s.put(u, v, tone[n])
    for (u, v) in [(-6, -2), (-5, -2), (-4, -2)]: s.put(u, v, tone[4])
    k = t % 9
    if k < 6: s.put(5, 1 - k // 3, tone[4]); s.put(6, 1 - k // 3, tone[3])
    if (t + 4) % 9 < 4: s.put(-2, 2, tone[4])
    if eyes:
        for u in (-6, -5, -1, 0): s.put(u, -1, EYE); s.put(u, 0, EYE)
        s.put(-6, -1, SHINE); s.put(-1, -1, SHINE)
    return s


def step(t, slow=2): return (t // slow) % 4


HURT = hexc("#ff5a5a")


# ---- The eight, each a function of the moment ----

def moss(t):
    r = Room("hollows", (0.60, 0.54, 0.58))
    y = 64
    if t < 8: r.slime("moss", 22, y, facing="side", t=t, **breathe(t))
    elif t < 20: h1 = hop((t - 8) / 12, up=12); r.slime("moss", lerp(22, 48, h1["go"]), y, facing="side", t=t, **h1)
    elif t < 36: h2 = hop((t - 20) / 16, up=30); r.slime("moss", lerp(48, 80, h2["go"]), y, facing="side", mood="angry", t=t, order=2, **h2)
    else: r.slime("moss", 80, y, facing="side", t=t, **breathe(t))
    struck = 32
    hx = 84 if t < struck else min(102, 84 + (t - struck) * 5)
    r.hero(hx, y, mirror=True, held=("sword", "Stone"), tint=HURT if struck <= t < struck + 4 and t % 2 == 0 else None, lift=3 if struck <= t < struck + 3 else 0)
    if 31 <= t < 40: r.over.append(droplets("moss", 80, y, (t - 31) / 9))
    if 31 <= t < 37: r.under.append(wave(80, y, 6 + (t - 31) * 3.4, hexc("#c8f4b0")))
    r.light(60, y - 8, 96, (0.58, 0.48, 0.34))
    return r.draw()


def petal(t):
    r = Room("meadow", None)
    y = 62
    held = ("sword", "Stone")
    if t < 14: h1 = hop(t / 14, up=13); r.slime("petal", lerp(98, 62, h1["go"]), y, mirror=True, facing="side", t=t, **h1)
    elif t < 18: r.slime("petal", 62, y, mirror=True, facing="side", t=t, tint=WHITE if t in (16, 17) else None, amount=0.8, w=16, high=13, mood="shut" if t >= 16 else "calm")
    else:
        for i, (x1, y1, bare) in enumerate([(88, 48, False), (84, 82, True)]):
            if t < 30: h2 = hop(0.26 + 0.74 * (t - 18) / 12, w=12, high=9, up=12); r.slime("petal", lerp(62, x1, min(1, (t - 18) / 9)), lerp(y, y1, min(1, (t - 18) / 9)), mirror=True, facing="side", t=t + i * 3, bare=bare, **h2)
            else: k = (t - 30 - i * 3) / 13; h3 = hop(k, w=12, high=9, up=9) if 0 <= k < 1 else {**breathe(t, 12, 9), "go": 0 if k < 0 else 1}; r.slime("petal", lerp(x1, 60, h3["go"]), lerp(y1, y + (-7 if i == 0 else 9), h3["go"]), mirror=True, facing="side", mood="angry", t=t + i * 3, bare=bare, **h3)
    blow = {13: "up", 14: "up", 15: "over", 16: "down", 17: "down", 18: "down"}.get(t)
    r.hero(40, y, step=blow, held=held)
    if t in (15, 16): r.over.append(lambda room: slash(room.img, 40, y, blow))
    if 18 <= t < 26: r.over.append(droplets("petal", 62, y - 4, (t - 18) / 8, far=20))
    return r.draw()


def puddle(t):
    r = Room("wet", (0.40, 0.42, 0.54))
    y, at_ = 66, 66
    walk = t < 20
    hx = lerp(10, 56, t / 20) if walk else 56
    if t < 17: r.put(lying(26, 11, t, eyes=t >= 13), at_, y - 3, order=-60)
    elif t < 20: r.slime("puddle", at_, y, mirror=True, facing="side", w=26 - (t - 17) * 2, high=5 + (t - 17) * 2, mood="angry")
    elif t < 25: k = (t - 20) / 5; r.slime("puddle", lerp(at_, 57, k), y, mirror=True, w=15, high=lerp(12, 24, k), lift=12 * np.sin(np.pi * k), foot="drop", mood="gape", order=2)
    elif t < 41:
        r.slime("puddle", 57, y + 1, w=24 + (t // 2) % 2 * 2, high=27 - (t // 2) % 2, mood="none", order=3)
        r.over.append(lambda room: [room.dot(57 + u + (i * 7) % 9 - 4, y - 4 - ((t + i * 5) * 0.8) % 20, hexc("#f0fdff")) for i in range(4) for u in (0, 1)])
    else: k = min(1, (t - 41) / 3); r.slime("puddle", lerp(57, 68, k), y, mirror=True, facing="side", w=20 if t < 44 else 16, high=9 if t < 44 else 13, t=t)
    if walk: r.hero(hx, y, step=step(t))
    elif t < 41: r.hero(56 + (0 if t < 25 else [-1, 0, 1, 0][t % 4]), y, facing="front" if t >= 25 else "side", lift=0 if t < 25 else 4, tint=KINDS["puddle"][2] if t >= 25 else None, amount=0.30, alpha=1.0 if t < 25 else 0.80, order=0 if t < 25 else 90)
    else: k = min(1, (t - 41) / 4); r.hero(lerp(54, 28, k), y, lift=8 * np.sin(np.pi * k), tint=HURT if t % 2 == 0 and t < 46 else None, amount=0.45)
    if 41 <= t < 47: r.over.append(droplets("puddle", 57, y - 6, (t - 41) / 6, far=22))
    r.light(hx if t < 41 else 40, y - 8, 78, (0.74, 0.66, 0.56))
    return r.draw()


def shroom(t):
    r = Room("mossdeep", (0.24, 0.28, 0.34))
    y = 66
    puff = 17
    if t < 9: r.slime("shroom", 46, y, facing="side", t=t, **breathe(t))
    elif t < puff: k = (t - 9) / 8; r.slime("shroom", 46, y, facing="side", mood="shut", w=lerp(16, 20, k), high=lerp(13, 17, k), t=t)
    elif t < puff + 5: r.slime("shroom", 46, y, facing="side", mood="gape", w=22, high=8 + (t - puff), t=t)
    else: r.slime("shroom", 46, y, facing="side", mood="calm", t=t, **breathe(t))
    inside = t > puff + 4
    hx = lerp(108, 76, min(1, t / 16)) if t < puff + 5 else 76 - (t - puff - 5) * 0.25
    r.hero(hx, y, step=step(t) if t < 16 else step(t, 5) if inside else None, mirror=True, tint=hexc("#5fd08a") if inside else None, amount=0.42, held=("sword", "Stone"))
    if t >= puff:
        k = (t - puff) / (T - puff)
        r.over.append(cloud(46, y, 10 + 34 * min(1, k * 3.2), 1.0 if k < 0.65 else max(0, 1 - (k - 0.65) / 0.35), t))
    if inside: r.over.append(stars(hx, y - 26, t))
    bright = 1.0 + (0.5 if puff <= t < puff + 8 else 0)
    r.light(46, y - 14, 62 * bright, (0.42, 0.92, 0.74))
    r.light(hx, y - 8, 52, (0.60, 0.54, 0.46))
    r.light(12, 24, 34, (0.3, 0.7, 0.55)); r.light(104, 24, 34, (0.3, 0.7, 0.55))
    return r.draw()


def ember(t):
    r = Room("cinderways", (0.20, 0.18, 0.24))
    y, spots = 64, [(100, 0), (74, 11), (52, 23)]
    for (x, t0) in spots:
        if t >= t0 + 2 and not (x == 52 and t < 38): r.put(fire(x, y, t + int(x), 1.4), x, y - 1); r.light(x, y - 4, 34 + t % 3, (0.75, 0.36, 0.12))
    if t < 11: h1 = hop(t / 11, up=11); x = lerp(100, 74, h1["go"]); r.slime("ember", x, y + 1, mirror=True, facing="side", t=t, **h1)
    elif t < 22: h1 = hop((t - 11) / 11, up=11); x = lerp(74, 52, h1["go"]); r.slime("ember", x, y + 1, mirror=True, facing="side", t=t, **h1)
    elif t < 34:
        k, x = (t - 22) / 12, 52
        r.slime("ember", x + (t % 2 if k > 0.4 else 0), y + 1, mirror=True, mood="angry", t=t, w=lerp(16, 25, k), high=lerp(13, 21, k), tint=hexc("#ffd890") if t % (3 if k < 0.6 else 2) == 0 else None, amount=0.65)
    else: x = 52
    boom = 34
    if 26 <= t < boom + 11:                                     # the floor cracks and glows under it
        grown = min(1, (t - 26) / 7)
        def cracks(room):
            for (u1, v1, bend) in [(-22, 4, 3), (-9, 10, -3), (12, 11, 3), (23, 2, -3), (2, -9, 2)]:
                for q in range(int(26 * grown)):
                    m = q / 26
                    X, Y = 52 + u1 * m + bend * np.sin(m * 7), y - 1 + v1 * m + 0.8 * np.sin(m * 11)
                    room.dot(X, Y, hexc("#f98a26") if (q + t) % 6 < 3 else hexc("#ffd04a")); room.dot(X, Y + 1, hexc("#3a2024"))
        r.under.append(cracks)
    if t >= boom:
        k = (t - boom) / 9
        if k < 1:
            def burst(room, k=k):
                for i in range(130):
                    a = i * 2.39996
                    d = 26 * k ** 0.6 * (0.45 + 0.55 * ((i * 37) % 100) / 100)
                    X, Y = 52 + np.cos(a) * d, y - 7 + np.sin(a) * d * 0.62 - 7 * k
                    c = FIRE["W" if k < 0.18 else "Y" if (i % 5) > 5 * k else "y" if (i % 7) > 6 * k else "o"]
                    n = 2 if k < 0.5 else 1
                    for u in range(n + (i % 2)):
                        for v in range(n + (i % 2)): room.dot(X + u, Y + v, c)
            r.over.append(burst)
            def spouts(room, k=k):
                for i, (u, v, tall) in enumerate([(-20, 3, 15), (-9, 9, 20), (11, 10, 17), (21, 1, 14), (2, -8, 18)]):
                    h1 = int(tall * np.sin(np.pi * min(1, k * 1.15 + 0.08)))
                    for q in range(h1):
                        wide = 2 if q < h1 * 0.6 else 3 if q < h1 - 2 else 2
                        for e in range(-wide // 2, wide - wide // 2 + 1):
                            edge = e in (-wide // 2, wide - wide // 2) or q == h1 - 1
                            room.dot(52 + u + e + (1 if (q + t) % 5 == 0 else 0), y + v - q, FIRE["o" if edge else "W" if (q + i + t) % 4 == 0 else "Y" if e <= 0 else "y"])
            r.over.append(spouts)
            r.under.append(wave(52, y, 8 + 26 * k, FIRE["Y"], 1.4))
        r.light(52, y - 6, 92 * max(0.35, 1 - k), (1.5, 0.9, 0.42))
    hx = 24 if t < boom else max(12, 24 - (t - boom) * 3)
    r.hero(hx, y, lift=5 if boom <= t < boom + 4 else 0, tint=HURT if boom <= t < boom + 6 and t % 2 == 0 else None, held=("sword", "Stone"))
    if t < boom: r.light(x, y - 8, 56 + (t % 3) + (max(0, t - 22) * 2), (1.0, 0.56, 0.24))
    r.light(hx, y - 8, 52, (0.56, 0.48, 0.42))
    return r.draw()


def bone(t):
    r = Room("barrow", (0.34, 0.32, 0.44))
    y = 66
    flying = 13 <= t < 41
    if t < 6: r.slime("bone", 94, y, mirror=True, facing="side", t=t, **breathe(t))
    elif t < 11: k = (t - 6) / 5; r.slime("bone", 94, y, mirror=True, facing="side", w=lerp(16, 21, k), high=lerp(13, 17, k), mood="gape")
    elif t < 13: r.slime("bone", 95, y, mirror=True, facing="side", w=20, high=11, mood="gape")
    elif flying: r.slime("bone", 94, y, mood="none", t=t, **breathe(t))
    else: r.slime("bone", 94, y, mirror=True, facing="side", w=20 if t < 43 else 16, high=10 if t < 43 else 13)
    hit = 25
    if flying:
        if t < hit: k = (t - 13) / (hit - 13); x, z = lerp(86, 32, k), 8 + 10 * np.sin(np.pi * k)
        else: k = (t - hit) / (41 - hit); x, z = lerp(32, 92, k), 8 + 22 * np.sin(np.pi * k)
        r.shade(x, y - 1, 6)
        r.put(skull(t // 2), x, y - z, order=4)
        for i in range(1, 4):
            px = x + (i * 5 if t < hit else -i * 5)
            r.over.append(lambda room, px=px, i=i, z=z: [room.dot(px + u, y - z, hexc("#d8c8ff")) for u in range(4 - i)])
    r.hero(26 if t < hit else 20, y, held=("bow", "Wood"), tint=HURT if hit <= t < hit + 5 and t % 2 == 1 else None, lift=2 if hit <= t < hit + 3 else 0)
    if hit <= t < hit + 4: r.over.append(spark(30, y - 12, t - hit))
    r.light(22, 24, 58, (0.86, 0.56, 0.30)); r.light(102, 24, 58, (0.86, 0.56, 0.30))
    r.light(24, y - 8, 56, (0.60, 0.52, 0.44)); r.light(94, y - 6, 34, (0.34, 0.24, 0.52))
    return r.draw()


def geode(t):
    r = Room("rimstone", (0.40, 0.40, 0.48))
    y = 66
    # The sword rings off it; it rolls up and comes; it strikes the wall and lies stunned; the pick breaks its shell.
    if t < 9: r.slime("geode", 84, y, mirror=True, facing="side", mood="calm" if t < 4 else "angry", t=t, **breathe(t))
    elif t < 12: r.slime("geode", 86, y, mirror=True, w=16, high=10, mood="shut")
    elif t < 17: r.slime("geode", 86 + (t % 2), y, foot="ball", w=16, high=16, turn=-t * 0.8)
    elif t < 27: k = (t - 17) / 10; r.slime("geode", lerp(86, 22, k ** 1.2), y, foot="ball", w=16, high=16, turn=-t * 1.1, order=1)
    elif t < 38: r.slime("geode", 23 + (2 if t < 29 else 0), y, w=17, high=12, mood="shut", facing="front", t=t)
    else: r.slime("soft", 23, y, mood="shut" if t < 42 else "calm", t=t, tint=WHITE if t == 38 else None, amount=0.7, **breathe(t))
    if t < 9:
        blow = ["up", "up", "over", "down", "down", "down", None, None, None][t]
        r.hero(64, y, step=blow, held=("sword", "Stone"))
        if t in (2, 3): r.over.append(lambda room: slash(room.img, 64, y, blow))
        if 3 <= t < 6: r.over.append(spark(78, y - 9, t - 3))
    elif t < 27: k = np.clip((t - 18) / 4, 0, 1); r.hero(64, y - 22 * k, step=step(t) if 0 < k < 1 else None, held=("sword", "Stone"))
    else:
        k = np.clip((t - 28) / 6, 0, 1)
        blow = {34: "up", 35: "up", 36: "over", 37: "down", 38: "down", 39: "down"}.get(t)
        r.hero(lerp(64, 44, k), lerp(y - 22, y, k), step=blow or (step(t) if 0 < k < 1 else None), held=("pick", "Stone"), mirror=True)
        if t in (36, 37): r.over.append(lambda room: mirrored(room, 44, y, blow))
    if 12 <= t < 27:
        x = 86 if t < 17 else lerp(86, 22, ((t - 17) / 10) ** 1.2)
        for i in range(5): r.over.append(lambda room, i=i: [room.dot(x + 7 + (t * 3 + i * 5) % 12 + u, y - 1 - (i * 2 + t) % 5, hexc("#b8b0a4")) for u in range(2)])
    if 27 <= t < 31: r.over.append(spark(17, y - 8, t - 27)); r.under.append(wave(20, y, 5 + (t - 27) * 4, hexc("#d8d4cc")))
    if 29 <= t < 38: r.over.append(stars(23, y - 19, t))
    if t >= 38:
        def gems(room):
            for i in range(7):
                k = min(1, (t - 38) / 7)
                a = i / 7 * 2 * np.pi + 0.3
                X, Y = 24 + np.cos(a) * 17 * k + 3 * k, y - 4 + np.sin(a) * 8 * k - np.sin(np.pi * k) * 14 + 3 * k
                if i % 2: [room.dot(X + u, Y + v, CRYSTAL["PqQ"[(u + v) % 3]]) for u in range(2) for v in range(3)]
                else: [room.dot(X + u, Y + v, KINDS["geode"][3 - v]) for u in range(3) for v in range(2)]
        r.over.append(gems)
    r.light(60, y - 8, 90, (0.74, 0.68, 0.62))
    return r.draw()


def mirrored(room, x, y, blow):
    flipped = room.img[:, ::-1].copy()
    slash(flipped, W - 1 - x, y, blow)
    room.img[:] = flipped[:, ::-1]


def mother(t):
    r = Room("den", (0.40, 0.44, 0.44))
    y, mx = 76, 82
    spits = [(9, 44, 60), (13, 30, 80), (17, 52, 86)]
    if t < 6: r.slime("moss", mx, y, w=38, high=28 + (t // 3) % 2, mood="calm", t=t)
    elif t < 22: near = min((t - s) for s, _, _ in spits if t - s >= -2) if any(t - s >= -2 for s, _, _ in spits) else 9; r.slime("moss", mx, y, w=36 if near < 0 else 41, high=31 if near < 0 else 25, mood="gape", t=t)
    elif t < 28: r.slime("moss", mx, y, w=44, high=lerp(27, 20, (t - 22) / 6), mood="angry", t=t)
    elif t < 37: k = (t - 28) / 9; r.slime("moss", mx, y, w=35, high=32 - 3 * k, lift=26 * np.sin(np.pi * k), foot="dome", mood="angry", t=t, order=3)
    elif t < 40: r.slime("moss", mx, y, w=48, high=18, mood="shut", t=t)
    else: r.slime("moss", mx, y, w=38, high=27 + (t // 3) % 2, mood="calm", t=t)
    for i, (s, x1, y1) in enumerate(spits):
        if t < s: continue
        k = (t - s) / 8
        if k < 1: r.slime("moss", lerp(mx - 8, x1, k), lerp(y - 4, y1, k), mirror=True, facing="side", w=10, high=9, lift=10 * (1 - k) + 16 * np.sin(np.pi * k), foot="drop" if k < 0.5 else "dome", t=t, order=4)
        else:
            p = ((t - s - 8) % 14) / 14
            n = (t - s - 8) // 14
            h1 = hop(p, w=11, high=8, up=7)
            r.slime("moss", x1 - 7 * (n + h1["go"]) * (1 if i != 1 else 0.3), y1, mirror=True, facing="side", w=max(8, h1["w"]), high=h1["high"], lift=h1["lift"], foot=h1["foot"], mood="angry", t=t + i)
    if 37 <= t < 46:
        r.under.append(wave(mx, y, 14 + (t - 37) * 5.2, hexc("#d8ffc0"), 2.2)); r.over.append(droplets("moss", mx, y, (t - 37) / 9, n=11, far=34, high=16))
    hx = 14 if t < 28 else max(8, 14 - (t - 28))
    r.hero(hx, 70, held=("sword", "Stone"), step=step(t) if 28 <= t < 34 else None)
    r.light(60, 60, 110, (0.60, 0.60, 0.46)); r.light(20, 24, 40, (0.3, 0.6, 0.45)); r.light(100, 24, 40, (0.3, 0.6, 0.45))
    return r.draw()


LIST = [
    (moss, "moss", dict(), "Moss slime", "Clay Hollows", "Squats, then jumps right on you.", "Step aside when it squats. It lands flat and is slow to get up.", "Moss", 1),
    (petal, "petal", dict(), "Petal slime", "Meadow edges", "Split it in two and both halves come for you.", "Halves die in one blow. Back into a corner so they come one by one.", "Blooms", 1),
    (puddle, "puddle", dict(), "Puddle slime", "Wet caves, by water", "Lies flat and looks like a puddle. Then it swallows you.", "Look for a puddle with bubbles. Hit it from inside to get out.", "Clear gel", 2),
    (shroom, "shroom", dict(), "Glowcap slime", "Mossdeep", "Puffs a cloud of spores that makes you slow and dizzy.", "Shoot it from far away. Its glow gives it away in the dark.", "Glowing cap", 2),
    (bone, "bone", dict(), "Bone slime", "Barrows", "Spits out its skull. It flies back like a boomerang.", "It is blind until the skull comes home. Rush it then!", "Bones", 3),
    (geode, "geode", dict(), "Geode slime", "Rimstone caves", "Swords bounce off. It rolls up and runs you down.", "Let it hit a wall, then crack its shell with your pick.", "Crystals", 3),
    (ember, "ember", dict(), "Ember slime", "Cinderways", "Leaves fire where it lands. Swells up and explodes.", "Run when it flashes, or finish it before it blows.", "Living coal", 3),
    (mother, "moss", dict(w=38, high=28), "Mother slime", "Deep dens (boss)", "Spits out her young, then leaps and shakes the ground.", "Get well away when she leaps, and clear the little ones first.", "A big surprise", 5),
]


def together(t):
    """The five side by side, breathing and blinking."""
    r = Room("hollows", (0.62, 0.56, 0.60))
    for i, (kind, x, y) in enumerate([("moss", 22, 54), ("puddle", 60, 54), ("petal", 98, 54), ("ember", 40, 84), ("bone", 80, 84)]):
        r.slime(kind, x, y, t=t + i * 2, blink=(t + i * 9) % 26 < 2, **breathe(t + i * 4))
    r.light(60, 50, 96, (0.56, 0.48, 0.36)); r.light(40, 74, 40, (0.4, 0.22, 0.08))
    return r.draw()


# The five the owner chose, and the three that wait.
FIVE = [
    (moss, "Moss slime", "Squats, then leaps right on you."),
    (puddle, "Puddle slime", "A harmless puddle, until it swallows you."),
    (petal, "Petal slime", "Cut it in two and both halves come for you."),
    (ember, "Ember slime", "Leaves fire, cracks the ground and blows up."),
    (bone, "Bone slime", "Spits its skull. It flies back like a boomerang."),
    (together, "Your five", "Ours, with crisper edges and better leaps."),
]
WAITING = [(shroom, "Glowcap slime", LIST[3][5]), (geode, "Geode slime", LIST[5][5]), (mother, "Mother slime", LIST[7][5])]


def film(plays, path):
    k, top, gap = 4, 62, 10
    rows = (len(plays) + 1) // 2
    frames = []
    for t in range(T):
        im = Image.new("RGB", (2 * W * k + 3 * gap, rows * (H * k + top) + (rows + 1) * gap), (24, 22, 34))
        for n, (play, name, does) in enumerate(plays):
            x, y = gap + n % 2 * (W * k + gap), gap + n // 2 * (H * k + top + gap)
            im.paste(image(play(t), k), (x, y + top - 6))
            words(im, x + 2, y, name, 25, "#ffcd75")
            words(im, x + 2, y + 31, does, 14.5, "#d8d4ea")
        frames.append(im)
    # One table of colours for the whole film, from its own pixels (a pixel of the picture is k across), and no dither.
    small = [f.resize((f.width // k, f.height // k), 0) for f in frames[::3]]
    every = Image.new("RGB", (small[0].width, small[0].height * len(small)))
    for n, f in enumerate(small): every.paste(f, (0, n * f.height))
    table = every.quantize(256, dither=0, kmeans=4)
    done = [f.quantize(palette=table, dither=0) for f in frames]
    done[0].save(path, save_all=True, append_images=done[1:], duration=85, loop=0)
    return frames


def frames_sheet():
    """The five frame by frame: from the front, the side and the back, through a leap, angry and shut."""
    how = [dict(), dict(facing="side"), dict(facing="back"), dict(mood="angry"), dict(w=19, high=9), dict(facing="side", pose="launch"), dict(facing="side", pose="apex", lift=5), dict(facing="side", pose="fall", lift=2), dict(facing="side", w=23, high=6), dict(mood="shut")]
    k, cw, ch = 5, 27, 30
    im = Image.new("RGB", (124 + len(how) * cw * k // 1, 60 + 5 * (ch * k + 8)), (24, 22, 34))
    words(im, 16, 14, "Your five slimes, frame by frame", 30)
    for j, kind in enumerate(("moss", "puddle", "petal", "ember", "bone")):
        y = 58 + j * (ch * k + 8)
        im.paste(Image.new("RGB", (len(how) * cw * k, ch * k), (110, 118, 92)), (116, y))
        words(im, 14, y + ch * k // 2 - 14, kind.capitalize(), 23, "#ffcd75")
        for n, h1 in enumerate(how):
            s = slime(kind, t=n, **h1)
            part = image(s.rgb[72 - 27:75, 48 - 14:48 + 13], k, s.on[72 - 27:75, 48 - 14:48 + 13])
            im.paste(part, (116 + n * cw * k, y), part)
    return im


def roster():
    k, high = 7, 208
    im = Image.new("RGB", (1100, 84 + len(LIST) * high), (24, 22, 34))
    words(im, 24, 20, "Eight slimes and what they do", 36)
    for n, (_, kind, how, name, where, does, beat, drops, hearts) in enumerate(LIST):
        y = 78 + n * high
        im.paste(Image.new("RGB", (1076, high - 12), (34, 32, 50)), (12, y))
        big = "w" in how
        kk = 4 if big else k
        s = slime(kind, **how)
        part = s.rgb[72 - 48:74, 48 - 26:48 + 26], s.on[72 - 48:74, 48 - 26:48 + 26]
        pic = image(part[0], kk, part[1])
        im.paste(pic, (118 - 26 * kk, y + high - 40 - 48 * kk), pic)
        words(im, 246, y + 14, name, 29, "#ffcd75")
        words(im, 1070, y + 20, where, 19, "#8fd0e8", anchor="ra")
        words(im, 246, y + 58, does, 20)
        words(im, 246, y + 92, beat, 17, "#a8a2c0", bold=False)
        words(im, 246, y + 136, "Danger", 16, "#8d86a2")
        for i in range(5): words(im, 322 + i * 24, y + 129, "\u25cf", 24, "#e8485a" if i < hearts else "#4a4662")
        words(im, 480, y + 136, "Drops: " + drops, 17, "#b8e08a")
    return im


if __name__ == "__main__":
    os.makedirs("build/mockups/slimes", exist_ok=True)
    roster().save("build/mockups/slimes/1-the-slimes.png")
    frames_sheet().save("build/mockups/slimes/2-frame-by-frame.png")
    shots = film(FIVE, "build/mockups/slimes/3-five.gif")
    film(WAITING, "build/mockups/slimes/4-waiting.gif")
    w, h1 = shots[0].width // 2, shots[0].height // 2
    strip = Image.new("RGB", (w * 4, h1 * 2))
    for i, t in enumerate((10, 15, 24, 27, 31, 36, 40, 46)): strip.paste(shots[t].resize((w, h1), 0), (i % 4 * w, i // 4 * h1))
    strip.save("build/mockups/slimes/strip.png")
