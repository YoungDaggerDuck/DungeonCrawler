# Ruins made by rule (22 December 2026): the stress test of the pieces in stonework.py, and the rule the game would lay ruins by.
#
# A ruin is a plan of whole tiles: rooms walled as they were built, then worn down. It has fallen in from one side, so its walls stand full on the far
# side, step down through two courses and one to nothing on the near, and always leave ways in. What stands in it has its own tiles and overlaps nothing, and
# everything worth reaching can be reached. `check` says so of any plan; look_stress.py asks it of a thousand and draws a few.

import os
import random
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from stagecraft import *  # noqa: E402,F403
from stagecraft import Set, sprite  # noqa: E402

F, H, L = 16, 11, 5
SIZE = dict(pillar=(1, 1), stump=(1, 1), round=(1, 1), fallen=(2, 1), well=(2, 2), watcher=(2, 2), brokenwatcher=(2, 2), head=(3, 3), coffer=(1, 1), jar=(1, 1), blocks=(1, 1), bowl=(1, 1), coldbowl=(1, 1))
WALKED = {"blocks"}                                                     # what one can step over


class Plan:
    def __init__(self, seed, kind=None):
        r = self.r = random.Random(seed)
        self.seed = seed
        self.kind = kind or r.choice(["tower", "hall", "court", "rooms"])
        w, d = dict(tower=(r.randint(6, 8), r.randint(6, 7)), hall=(r.randint(11, 14), r.randint(7, 9)), court=(r.randint(9, 12), r.randint(8, 10)), rooms=(r.randint(11, 14), r.randint(8, 10)))[self.kind]
        self.w, self.d = w, d
        built = {(x, y) for x in range(w) for y in range(d) if x in (0, w - 1) or y in (0, d - 1)}
        self.part = None
        if self.kind == "rooms":
            at = r.randint(4, w - 5)
            self.part = at
            built |= {(at, y) for y in range(1, d - 1)}
            y = r.randint(2, d - 4)
            built -= {(at, y), (at, y + 1)}
        self.gates, self.whole = [], set()
        # the gate, two tiles wide, in the south wall or the north; a court has a true archway in it
        x = r.randint(2, w - 4) if self.kind != "rooms" else r.choice([v for v in range(1, w - 2) if abs(v - self.part) > 1 and abs(v + 1 - self.part) > 1])
        side = d - 1
        self.gate = (x, side)
        built -= {(x, side), (x + 1, side)}
        self.whole |= {(x - 1, side), (x + 2, side)}
        self.arch = None
        if self.kind in ("court", "hall") and 2 <= x <= w - 4 and r.random() < 0.8:
            self.arch = (x - 1, side, r.random() < 0.4)
            built -= {(x - 1, side), (x + 2, side)}
            self.whole = {(x - 2, side), (x + 3, side)} & built
        # it has fallen in from one side
        a = r.uniform(-0.3, np.pi + 0.3)
        cx, cy = (w - 1) / 2 + np.cos(a) * w * 0.55, (d - 1) / 2 + np.sin(a) * d * 0.55
        reach = r.uniform(0.40, 0.62) * np.hypot(w, d)
        self.t = {}
        for (px, py) in built:
            q = (np.hypot(px - cx, py - cy) - reach) / 2.6 + (noise(px * 3 + 200, py * 3 + 200, 6, seed) - 0.5) * 3.4 + 1.1
            z = F if q > 0.75 else H if q > 0.25 else L if q > -0.35 else 0
            if z: self.t[px, py] = z
        self.settle()
        self.open_up(built)
        self.floor = {}
        for px in range(-1, w + 1):
            for py in range(-1, d + 2):
                inside = 0 < px < w - 1 and 0 < py < d - 1
                way = self.gate[0] <= px <= self.gate[0] + 1 and py >= d - 2
                n = noise(px * 5 + 60, py * 5 + 60, 11, seed + 3)
                k = 0.97 - max(0, n - 0.62) * 3.2 if inside or way else 0.55 - abs(n - 0.5) if (px, py) in built and (px, py) not in self.t else 0.0
                if self.kind == "court" and inside: k -= 0.28 * (abs(px - w / 2) > w * 0.28)
                if k > 0.05: self.floor[px, py] = k
        self.things = []
        self.taken = set(self.t)
        self.furnish()

    def settle(self):
        """No tile stands more than a course over all its neighbours, and none stands alone but as a stub."""
        near = lambda t: [(t[0] + a, t[1] + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]
        step = {0: 0, L: 1, H: 2, F: 3}
        back = {v: k for k, v in step.items()}
        for _ in range(3):
            for t in list(self.t):
                most = max([step[self.t.get(q, 0)] for q in near(t)])
                if step[self.t[t]] > most + 1: self.t[t] = back[most + 1]
        for t in list(self.t):
            if not any(q in self.t for q in near(t)) and self.r.random() < 0.6: del self.t[t]

    def open_up(self, built):
        """There is always a second way in: where no wall has fallen, the weakest two tiles of one do."""
        fallen = [t for t in built if t not in self.t]
        ends = lambda t: t[0] in (0, self.w - 1) and t[1] in (0, self.d - 1)
        if any(not ends(t) for t in fallen if self.part is None or t[0] != self.part): return
        pairs = [((x, y), (x + a, y + b)) for (x, y) in self.t for a, b in ((1, 0), (0, 1)) if (x + a, y + b) in self.t]
        pairs = [q for q in pairs if not any(ends(t) or t in self.whole for t in q) and all(t[0] in (0, self.w - 1) or t[1] in (0, self.d - 1) for t in q) and not (self.arch and any(abs(t[0] - self.gate[0]) < 4 and t[1] == self.d - 1 for t in q))]
        if self.part: pairs = [q for q in pairs if all(t[0] != self.part for t in q)]
        for t in min(pairs, key=lambda q: (sum(self.t[t] for t in q), noise(q[0][0] * 5, q[0][1] * 5, 4, self.seed))): del self.t[t]
        self.settle()

    def inside(self, x, y): return 0 < x < self.w - 1 and 0 < y < self.d - 1

    def lay(self, name, x, y, **more):
        """Puts a thing on tiles of its own (its far left one named), if they are free and nothing beyond it is cut off."""
        w, d = SIZE[name]
        mine = {(x + i, y + j) for i in range(w) for j in range(d)}
        if mine & self.taken or not all(self.inside(*t) or name == "blocks" for t in mine): return False
        gate = {(self.gate[0] + i, self.gate[1] - j) for i in (0, 1) for j in (0, 1, 2)}
        if mine & gate: return False
        if self.arch and mine & {(self.arch[0] + i, self.arch[1]) for i in range(4)}: return False
        if self.arch and name != "blocks" and any(self.arch[0] <= i < self.arch[0] + 4 and j >= self.d - 4 for i, j in mine): return False       # nothing is hidden behind the arch
        self.taken |= mine
        self.things.append((name, x, y, more))
        if not check(self):
            self.things.pop(); self.taken -= mine
            return False
        return True

    def furnish(self):
        r, w, d = self.r, self.w, self.d
        if self.arch: self.taken |= {(self.arch[0], self.arch[1]), (self.arch[0] + 3, self.arch[1])}
        mx, my = (w - 2) // 2, (d - 2) // 2
        # the one great thing of the place
        if self.kind == "court": self.lay(r.choice(["well", "well", "head"]), mx, my)
        if self.kind == "hall": self.lay("brokenwatcher" if r.random() < 0.3 else "watcher", mx, 1)
        if self.kind == "rooms":
            a, b = (1, self.part - 1), (self.part + 1, w - 2)
            big = a if a[1] - a[0] > b[1] - b[0] else b
            self.lay(r.choice(["head", "watcher", "well"]), (big[0] + big[1]) // 2 - 1, 1 + r.randint(0, 1))
        # pillars, in the places they were built, two by two
        if self.kind in ("hall", "court"):
            rnd = r.random() < 0.5
            for y in range(2, d - 2, 3 if d > 7 else 2):
                for x in (2, w - 3):
                    q = noise(x * 3 + 100, y * 3 + 90, 7, self.seed + 5)
                    if q > 0.30: self.lay("round" if rnd else "pillar", x, y)
                    elif self.lay("stump", x, y, round_=rnd) and r.random() < 0.6: self.lay("fallen", x + (1 if x == 2 else -2), y)
        # a chest against the far wall or in a corner, pots beside it, bowls by the great thing
        corners = [(1, 1), (w - 2, 1), (1, d - 3), (w - 2, d - 3), (2, 1), (w - 3, 1)]
        r.shuffle(corners)
        for (x, y) in corners:
            if self.t.get((x, y - 1)) in (F, H) or y > 1:
                if self.lay("coffer", x, y):
                    for (i, j) in ((1, 0), (-1, 0), (0, 1)):
                        if r.random() < 0.6: self.lay("jar", x + i, y + j, kind=r.randint(0, 2))
                    break
        n = 0
        for (x, y) in [(mx - 1, 1), (mx + 2, 1), (1, my), (w - 2, my), (mx, d - 3)]:
            if n < 2 and self.lay("bowl" if n == 0 or r.random() < 0.6 else "coldbowl", x, y): n += 1
        # fallen stones lie where the wall is lowest, on either side of it
        low = [(x, y) for x in range(-1, w + 1) for y in range(-1, d + 1) if (x, y) not in self.taken and any(self.t.get((x + a, y + b), 0) in (L, H) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
        r.shuffle(low)
        for (x, y) in low[:3 + w // 3]: self.lay("blocks", x, y, n=r.randint(3, 6))


def check(p):
    """Whether a plan keeps the rules: nothing on another's tiles, and every thing in it, and all its floor, open to someone who comes from outside."""
    seen = {}
    for (name, x, y, _) in p.things:
        w, d = SIZE[name]
        for t in ((x + i, y + j) for i in range(w) for j in range(d)):
            if t in seen or t in p.t: return False
            seen[t] = name
    shut = set(p.t) | {t for t, n in seen.items() if n not in WALKED}
    if p.arch: shut |= {(p.arch[0], p.arch[1]), (p.arch[0] + 3, p.arch[1])}
    todo, free = [(-2, -2)], {(-2, -2)}
    while todo:
        x, y = todo.pop()
        for t in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if t in free or t in shut or not (-2 <= t[0] <= p.w + 1 and -2 <= t[1] <= p.d + 2): continue
            free.add(t); todo.append(t)
    if any(p.inside(x, y) and (x, y) not in shut and (x, y) not in free for x in range(p.w) for y in range(p.d)): return False
    near = lambda t: any((t[0] + a, t[1] + b) in free for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))
    return all(near(t) for t, n in seen.items() if n in ("coffer", "jar", "bowl", "well"))


def build(p, plan, x0, y0, stone=OLD, moss=0.25, worn=0.3):
    """Stands a plan in a cave."""
    s = plan.seed
    fine = {(plan.gate[0] + i, plan.gate[1] - j) for i in (0, 1) for j in (0,)}
    flags(p.sc.img, p.on_ground({(x0 + x, y0 + y): k for (x, y), k in plan.floor.items()}), stone, seed=s, worn=worn, moss=moss * 0.45, fine={(x0 + x, y0 + y) for (x, y) in fine}, dark=1.02 if stone is OLD else 0.92)
    p.ruin(Ruin({(x0 + x, y0 + y): z for (x, y), z in plan.t.items()}, stone, moss, s, whole={(x0 + x, y0 + y) for (x, y) in plan.whole}))
    if plan.arch:
        x, y, broken = plan.arch
        p.put(gateway(stone, moss, s, broken), x0 + x + 2, y0 + y + 1 - 1 / 16, line=(y0 + y + 1) * TILE + 1, on=(x0 + x + 2, y0 + y + 1.2))
        p.solid |= {(x0 + x, y0 + y), (x0 + x + 3, y0 + y)}
    for k, (name, x, y, more) in enumerate(plan.things):
        w, d = SIZE[name]
        X, Y = x0 + x + w / 2, y0 + y + d - 1 / 16
        glow = lamp = None
        if name == "pillar": sheet = pillar(stone, 36, False, moss * 0.7, s + k, carved_=True)
        elif name == "round": sheet = pillar(stone, 26, False, moss * 0.7, s + k, round_=True)
        elif name == "stump": sheet = pillar(stone, 10 + int(h(s, k, 5) * 7), True, moss, s + k, round_=more.get("round_", False))
        elif name == "fallen": sheet = fallen_pillar(stone, 28, moss, s + k)
        elif name == "well": sheet = well(stone, moss, s, h(s, 3, 9) < 0.7)
        elif name == "watcher": sheet = watcher(stone, moss * 0.7, s)
        elif name == "brokenwatcher": sheet = watcher(stone, moss * 0.7, s, broken=True)
        elif name == "head": sheet = great_head(stone, 0.2 + moss * 0.7, s)
        elif name == "coffer": sheet = coffer()
        elif name == "jar": sheet = jar(more["kind"], s + k, moss * 0.4)
        elif name == "blocks": sheet = blocks(stone, more["n"], s + k, moss)
        else:
            sheet, glow = bowl(stone, FIRE, k)
            if name == "coldbowl": sheet, glow = bowl(stone, FIRE, k, low=True)[0], None
            else:
                lamp = "fires"
                p.lamp("fires", X, Y + 0.45, 7.6, (1.18, 0.86, 0.56), 1.05, 27)
        p.put(sheet, X, Y, glow=glow, lamp=lamp)
        if name in ("pillar", "round"): p.solid |= {(x0 + x + i, y0 + y + j) for i in range(w) for j in range(d)}
    for k in range(int(26 * moss) + 5):                                       # what grows in it
        X, Y = x0 + h(s, k, 31) * plan.w, y0 + h(s, k, 32) * (plan.d + 1)
        if (int(X - x0), int(Y - y0)) not in plan.taken: p.put(tuft(k), X, Y, shadow=False)
