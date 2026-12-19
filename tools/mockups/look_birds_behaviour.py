# A mock-up of how the meadow's birds behave, for the owner to judge before it is built (19 December 2026, 16:40: "how we
# can have them sit in trees, fly if player gets too close (sometimes) a bit of randomness, and engaging! Can fly from one
# tree to another. not crowded with them, just a few around"). Behaviour only, filmed: the birds and their frames are
# look_birds.py's (the drawn wing poses of round 4), the trees the owner's broadleaf and birch. Nothing here is in the game.
#
# The rules, which the game will follow (see KINDS for each kind's numbers):
#   - A bird perches on top of a crown and blinks, flicks, chirps and looks about. Every few seconds it chooses: another
#     spot in the same tree, another tree within twenty tiles, or the grass, where it hops and pecks, then flies back up.
#     At most two birds to a tree; goldfinches go about in a pair, the second following the first.
#   - A flight is an arc, faster when frightened; small birds bound (beats, then wings shut); a shadow slides under it;
#     it lands with its wings raised.
#   - When the player comes near (on the grass about four tiles, in a tree two or three) the bird rolls its chance, from its
#     own boldness and how fast the player comes; nearer still, it rolls again. Frightened, it flies to the tree farthest
#     from the player; with none it leaves, and another bird comes later. Birds near a frightened one often go too, each a
#     moment later.
#   - A bold bird may come down to forage a few tiles from a player who has stood still a while.
#
# Round 2 (17:20, the owner: "Try to draw the scene of them sitting and flying away and to the ground etc again"): in flight
# each bird is now look_birds_3d.py's model, turned the way it flies (to the nearest of sixteen ways), its wings beating
# at its own pace (small birds in bursts, wings held between), raised as it lands, and its shadow its own shape, cast as
# the game casts every shadow. Perched and on the grass it is the picture the owner chose.
#
#   python3 -I tools/mockups/look_birds_behaviour.py [out folder]   writes birds-behaviour.mp4 (and a few stills)

import importlib.util
import math
import os
import random
import subprocess
import sys

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


lb = load_module("look_birds")
b3 = load_module("look_birds_3d")
f, lic, hexc = lb.f, lb.lic, lb.hexc

TILE = 16
FPS = 30
W, H = 480, 270
SCALE = 3
SECONDS = 34

# Each kind: speed in pixels a second, seconds it sits, the share of its choices that take it to the grass, how near the
# player may come on the grass and in a tree (tiles), its boldness (drawn between these as it arrives), and whether it
# bounds in flight.
KINDS = {
    "bluebird": dict(speed=105, sit=(4, 11), forage=0.35, ground=4.0, tree=2.5, bold=(0.25, 0.55)),
    "robin": dict(speed=100, sit=(4, 10), forage=0.5, ground=3.5, tree=2.0, bold=(0.75, 0.9)),
    "goldfinch": dict(speed=115, sit=(3, 8), forage=0.25, ground=4.5, tree=3.0, bold=(0.1, 0.3)),
    "cardinal": dict(speed=95, sit=(6, 14), forage=0.2, ground=4.0, tree=2.5, bold=(0.3, 0.5)),
}

# ----------------------------------------------------------------------------------------------------------- pictures


HEAD = set("HCRFEKMN")


def peck(rows):
    """Pecking: the head dipped a pixel forward and down, the body as it was."""
    w = max(len(r) for r in rows) + 1
    g = [list(r.ljust(w, ".")) for r in rows] + [["."] * w]
    out = [[c if c not in HEAD else "." for c in r] for r in g]
    for y, r in enumerate(g):
        for x, c in enumerate(r):
            if c in HEAD and x + 1 < w:
                out[y + 1][x + 1] = c
    for y in range(len(out)):  # a gap the head left over the back closes with back
        for x in range(w):
            if out[y][x] == "." and g[y][x] in HEAD and y + 1 < len(out) and out[y + 1][x] not in ".":
                out[y][x] = "B" if any(ch == "B" for row in rows for ch in row) else out[y + 1][x]
    return ["".join(r) for r in out if True][:len(rows)]


def bird_rows(name):
    for n, rows, colours in lb.BIRDS:
        if n == name:
            return rows, colours
    raise KeyError(name)


def as_sprite(frame, canvas, cx):
    rgb, on = frame
    return np.clip(rgb, 0, 255).astype(np.uint8), on, canvas.ox + cx, canvas.foot


class Sprites:
    """A kind's frames, each with its anchor: the middle of its body over its feet."""

    def __init__(self, name):
        rows, colours = bird_rows(name)
        xs = [x for r in rows for x, c in enumerate(r) if c != "."]
        cx = (min(xs) + max(xs)) // 2
        c = lb.Canvas(rows, colours)
        self.perch = {p: as_sprite(getattr(c, p)(), c, cx) for p in ("idle", "blink", "tail", "chirp", "flick")}
        pk = lb.Canvas(peck(rows), colours)
        self.perch["peck"] = as_sprite(pk.idle(), pk, cx)
        self.model = b3.Flat(name, colours)
        self.cache = {}
        for view in ("front", "back"):  # sitting turned toward the player or away
            rgb_, on_, (ax_, ay_) = self.model.painted(b3.VIEWS[view], perched=True)
            self.perch[view] = (np.clip(rgb_, 0, 255).astype(np.uint8), on_, ax_, ay_)

    BEAT = {"bluebird": 0.5, "robin": 0.55, "goldfinch": 0.32, "cardinal": 0.55}

    def flying(self, heading, t, landing):
        """The bird in flight, seen one of three ways by where it heads (side, mirrored for west; behind going north; in
        front coming south), `t` seconds into its flight, six frames a beat: its picture (a sprite whose anchor is the
        point under its body's middle), whether to mirror it, and the model's points, for its shadow."""
        dx, dy = math.cos(math.radians(heading)), math.sin(math.radians(heading))
        view = "side" if abs(dx) >= abs(dy) * 0.8 else ("back" if dy < 0 else "front")
        face = -1 if view == "side" and dx < 0 else 1
        beat = self.BEAT[self.name]
        glide = False
        if landing:
            k = 0  # wings raised as it comes down onto its perch
        else:
            n = t / beat
            if self.name == "goldfinch" and n % 4.5 > 3:  # bounding: three beats, then wings held a moment
                glide = True
            k = int((n % 1.0) * 6)
        key = (view, k, glide)
        if key not in self.cache:
            if glide:
                rgb, on, (ax, ay) = self.model.painted(b3.VIEWS[view], 0.0, glide=True)
            else:
                rgb, on, (ax, ay) = self.model.flight_view(view, k)
            self.cache[key] = ((np.clip(rgb, 0, 255).astype(np.uint8), on, ax, ay + 3), self.model.last)
        sprite, pts = self.cache[key]
        if face < 0:
            pts = pts * np.array([-1, 1, 1])
        return sprite, pts, face


def stamp(img, sprite, x, y, face):
    rgb, on, ax, ay = sprite
    if face < 0:
        rgb, on, ax = rgb[:, ::-1], on[:, ::-1], rgb.shape[1] - 1 - ax
    ox, oy = int(round(x)) - ax, int(round(y)) - ay
    h, w = on.shape
    x0, y0, x1, y1 = max(0, ox), max(0, oy), min(W, ox + w), min(H, oy + h)
    if x0 >= x1 or y0 >= y1:
        return
    sub = on[y0 - oy:y1 - oy, x0 - ox:x1 - ox]
    img[y0:y1, x0:x1][sub] = rgb[y0 - oy:y1 - oy, x0 - ox:x1 - ox][sub]


def shade(img, x, y, rx, ry, k):
    """A soft shadow on the grass."""
    for yy in range(int(y - ry - 1), int(y + ry + 2)):
        for xx in range(int(x - rx - 1), int(x + rx + 2)):
            if 0 <= xx < W and 0 <= yy < H:
                d = ((xx - x) / rx) ** 2 + ((yy - y) / ry) ** 2
                if d <= 1:
                    img[yy, xx] = (img[yy, xx] * (1 - k * (1 - 0.4 * d))).astype(np.uint8)


# The player: a plain stand-in figure, only so there is someone to walk through.
PLAYER = {"H": "#4a3022", "S": "#e8b890", "T": "#3f7a8c", "D": "#2f5c6a", "P": "#5a4232", "B": "#3a2a20"}
PLAYER_ROWS = [
    "..HHHH..", ".HHHHHH.", ".HSSSSH.", ".HSSSSH.", "..SSSS..", ".TTTTTT.", "TTTTTTTT", "STTTTTTS", "STDDDDTS",
    ".TTTTTT.", ".PPPPPP.", ".PP..PP.", ".PP..PP.", ".BB..BB.",
]
PLAYER_STEP = [
    "..HHHH..", ".HHHHHH.", ".HSSSSH.", ".HSSSSH.", "..SSSS..", ".TTTTTT.", "TTTTTTTT", "STTTTTTS", "STDDDDTS",
    ".TTTTTT.", ".PPPPPP.", ".PP.PP..", "PP...PP.", "BB....BB",
]


def player_sprite(rows):
    rgb, on = lb.paint(rows, PLAYER)
    return np.clip(rgb, 0, 255).astype(np.uint8), on, 4, len(rows) - 1


# --------------------------------------------------------------------------------------------------------- the meadow


class Tree:
    def __init__(self, kind, x, foot, pic):
        rgb, on = pic
        self.kind, self.rgb, self.on = kind, rgb, on
        self.x, self.foot = x, foot
        h, w = on.shape
        self.top = foot - h + 1
        self.cx = x + w // 2
        # perches: points along the crown's upper edge, a few pixels apart, near its top
        tops = []
        for c in range(5, w - 5):
            col = np.nonzero(on[:, c])[0]
            if len(col):
                tops.append((c, col.min()))
        best = min(t for _, t in tops)
        self.perches = []
        for c, t in tops:
            if t <= best + 10 and all(abs(c - pc) >= 9 for pc, _ in self.perches):
                self.perches.append((c, t))
        self.perches = [(x + c, self.top + t + 1) for c, t in self.perches]

    def draw(self, img):
        h, w = self.on.shape
        shade(img, self.cx + 4, self.foot + 1, w * 0.38, 4.5, 0.32)
        for y in range(h):
            for x in range(w):
                if self.on[y, x] and 0 <= self.x + x < W and 0 <= self.top + y < H:
                    img[self.top + y, self.x + x] = self.rgb[y, x]


def ground_dist(a, b):
    return math.hypot(a[0] - b[0], a[1] - b[1])


class Bird:
    def __init__(self, name, sprites, rnd, tree, perch, world):
        self.name, self.k, self.sp = name, KINDS[name], sprites
        self.bold = rnd.uniform(*self.k["bold"])
        self.world = world
        self.state = "perched"
        self.tree, self.perch = tree, perch
        px, py = world.trees[tree].perches[perch]
        self.gx, self.gy, self.h = px, world.trees[tree].foot, world.trees[tree].foot - py
        self.face = rnd.choice((-1, 1))
        self.timer = rnd.uniform(1.5, self.k["sit"][1])
        self.event, self.event_left, self.next_event = "idle", 0.0, rnd.uniform(0.5, 3)
        self.flight = None
        self.hop = None
        self.alarm = None
        self.near = self.closer = False
        self.leader = None  # a goldfinch's mate, which it follows
        self.gone = 0.0
        self.t_fly = 0.0

    # where the bird is, on the ground (for nearness) and on the screen
    def ground(self):
        return self.gx, self.gy

    def screen(self):
        return self.gx, self.gy - self.h


class World:
    def __init__(self, seed):
        self.rnd = random.Random(seed)
        pics = lic.load()
        layout = [("broadleaf", 12, 104), ("birch", 104, 128), ("broadleaf", 196, 96), ("birch", 296, 120), ("broadleaf", 392, 106)]
        self.trees = [Tree(k, x, y, pics[k]) for k, x, y in layout]
        self.taken = {}  # (tree, perch) -> bird
        sprites = {n: Sprites(n) for n in KINDS}
        for n, sp in sprites.items():
            sp.name = n
        start = [("bluebird", 0, 0), ("robin", 1, 1), ("goldfinch", 2, 0), ("goldfinch", 2, 2), ("cardinal", 3, 1)]
        self.birds = []
        for name, t, p in start:
            b = Bird(name, sprites[name], self.rnd, t, p, self)
            self.taken[(t, p)] = b
            self.birds.append(b)
        self.birds[3].leader = self.birds[2]
        self.time = 0.0
        self.log = []
        self.player = (-30.0, 212.0)
        self.player_speed = 0.0
        self.still_for = 0.0

    def say(self, text):
        self.log.append(f"{self.time:5.1f}s {text}")

    # ---- choosing where to go

    def free_perches(self, tree, bird):
        return [i for i in range(len(self.trees[tree].perches)) if self.taken.get((tree, i)) in (None, bird)]

    def birds_in(self, tree, bird):
        return sum(1 for (t, _), b in self.taken.items() if t == tree and b is not bird)

    def follower(self, bird):
        return next((o for o in self.birds if o.leader is bird and o.state != "away"), None)

    def room(self, tree, bird):
        """Whether a tree has room for the bird (and its mate, which comes too): two birds to a tree at most."""
        mate = self.follower(bird)
        there = sum(1 for (t, _), b in self.taken.items() if t == tree and b is not bird and b is not mate)
        return there + (2 if mate else 1) <= 2 and len(self.free_perches(tree, bird)) >= (2 if mate else 1)

    def tree_choices(self, bird, exclude, frightened=False):
        out = []
        for i, t in enumerate(self.trees):
            if i == exclude or not self.room(i, bird):
                continue
            d = ground_dist((bird.gx, bird.gy), (t.cx, t.foot))
            if d > 20 * TILE:
                continue
            dp = ground_dist(self.player, (t.cx, t.foot)) / TILE
            if dp < bird.k["tree"] + (3 if frightened else 1):
                continue
            out.append((i, d, dp))
        return out

    def ground_spot(self, bird, near_player=False):
        for _ in range(40):
            if near_player:
                a = self.rnd.uniform(0, 2 * math.pi)
                r = self.rnd.uniform(2.6, 3.4) * TILE
                x, y = self.player[0] + math.cos(a) * r, self.player[1] + math.sin(a) * r * 0.7
            else:
                x = bird.gx + self.rnd.uniform(-90, 90)
                y = self.rnd.uniform(150, 252)
            if not (16 < x < W - 16 and 148 < y < 256):
                continue
            if not near_player and ground_dist((x, y), self.player) < (bird.k["ground"] + 1.5) * TILE:
                continue
            return x, y
        return None

    # ---- moving

    def fly_to(self, bird, x, y, h, then, fast=False, tree=None, perch=None):
        if bird.state == "perched":
            self.taken.pop((bird.tree, bird.perch), None)
        if tree is not None:
            self.taken[(tree, perch)] = bird
        d = ground_dist((bird.gx, bird.gy), (x, y)) + abs(h - bird.h) * 0.5
        speed = bird.k["speed"] * (1.45 if fast else 1.0)
        dur = max(0.45, d / speed + 0.25)
        apex = min(34, 6 + d * 0.12) if then != "leave" else 20
        bird.flight = dict(x0=bird.gx, y0=bird.gy, h0=bird.h, x1=x, y1=y, h1=h, t=0.0, dur=dur, apex=apex, then=then,
                           tree=tree, perch=perch)
        bird.state, bird.t_fly = "flying", self.rnd.uniform(0, 1)
        if abs(x - bird.gx) > 2:
            bird.face = 1 if x > bird.gx else -1
        bird.near = bird.closer = False

    def to_tree(self, bird, tree, fast=False):
        frees = self.free_perches(tree, bird)
        p = self.rnd.choice(frees)
        px, py = self.trees[tree].perches[p]
        foot = self.trees[tree].foot
        self.fly_to(bird, px, foot, foot - py, "perched", fast, tree, p)
        return p

    def decide(self, bird):
        k, r = bird.k, self.rnd.random()
        if bird.state == "perched":
            if r < k["forage"]:
                spot = self.ground_spot(bird)
                if spot:
                    self.say(f"{bird.name} drops to the grass")
                    self.fly_to(bird, *spot, 0, "ground")
                    return
            if r < k["forage"] + 0.2 and len(self.free_perches(bird.tree, bird)) > 1:
                others = [i for i in self.free_perches(bird.tree, bird) if i != bird.perch]
                p = self.rnd.choice(others)
                px, py = self.trees[bird.tree].perches[p]
                foot = self.trees[bird.tree].foot
                self.fly_to(bird, px, foot, foot - py, "perched", False, bird.tree, p)
                return
            choices = self.tree_choices(bird, bird.tree)
            if choices:
                weights = [1 / (1 + d / 120) for _, d, _ in choices]
                t = self.rnd.choices([c[0] for c in choices], weights)[0]
                self.say(f"{bird.name} flies to tree {t}")
                self.to_tree(bird, t)
                return
            bird.timer = self.rnd.uniform(*k["sit"])
        elif bird.state == "ground":
            choices = self.tree_choices(bird, -1)
            if choices:
                t = min(choices, key=lambda c: c[1] * self.rnd.uniform(0.7, 1.3))[0]
                self.say(f"{bird.name} flies up to tree {t}")
                self.to_tree(bird, t)
            else:
                bird.timer = 2

    def frighten(self, bird, why):
        choices = self.tree_choices(bird, bird.tree if bird.state == "perched" else -1, frightened=True)
        if choices:
            t = max(choices, key=lambda c: c[2] - c[1] / TILE * 0.25)[0]
            self.say(f"{bird.name} takes fright ({why}) and flies to tree {t}")
            self.to_tree(bird, t, fast=True)
        else:
            self.say(f"{bird.name} takes fright ({why}) and leaves")
            x = -30 if self.player[0] > bird.gx else W + 30
            self.fly_to(bird, x, bird.gy - 40, 70, "leave", fast=True)
        for o in self.birds:
            if o is not bird and o.state in ("perched", "ground") and o.alarm is None \
                    and ground_dist(o.ground(), bird.ground()) < 5 * TILE and self.rnd.random() < 0.75 * (1 - 0.5 * o.bold):
                o.alarm = self.time + self.rnd.uniform(0.12, 0.6)

    # ---- a step

    def step(self, dt, player, speed):
        self.time += dt
        self.player, self.player_speed = player, speed
        self.still_for = self.still_for + dt if speed < 1 and 0 < player[0] < W else 0.0
        for b in self.birds:
            if b.state == "away":
                b.gone -= dt
                if b.gone <= 0:
                    self.arrive(b)
                continue
            # the player near?
            if b.state in ("perched", "ground"):
                d = ground_dist(b.ground(), player) / TILE
                limit = b.k["ground"] if b.state == "ground" else b.k["tree"]
                pace = min(1.0, speed / 70)
                if d < limit:
                    if not b.near:
                        b.near = True
                        if self.rnd.random() < (1 - b.bold) * (0.55 + 0.5 * pace) and b.alarm is None:
                            b.alarm = self.time + self.rnd.uniform(0.05, 0.2)
                        elif b.alarm is None:
                            self.say(f"{b.name} lets the player come ({d:.1f} tiles)")
                    elif d < limit * 0.55 and not b.closer:
                        b.closer = True
                        if self.rnd.random() < min(1.0, (1 - b.bold) * 0.9 + 0.45) and b.alarm is None:
                            b.alarm = self.time + self.rnd.uniform(0.05, 0.15)
                elif d > limit + 0.5:
                    b.near = b.closer = False
                if b.alarm is not None and self.time >= b.alarm:
                    b.alarm = None
                    self.frighten(b, "the player" if d < limit else "the others")
                    continue
            if b.state == "perched":
                self.idle(b, dt)
                b.timer -= dt
                # a bold bird, with the player standing still a while, may come down near them: a try each second
                if b.bold > 0.6 and self.still_for > 3 and int(self.time) != int(self.time - dt) \
                        and ground_dist(b.ground(), player) < 18 * TILE and self.rnd.random() < 0.45:
                    spot = self.ground_spot(b, near_player=True)
                    if spot:
                        self.say(f"{b.name} comes down near the still player")
                        self.fly_to(b, spot[0], spot[1], 0, "ground")
                        continue
                if b.leader is not None and b.leader.state == "flying" and b.leader.flight["then"] == "perched" \
                        and b.leader.flight["tree"] != b.tree and self.free_perches(b.leader.flight["tree"], b):
                    if b.timer > 0.6:
                        b.timer = self.rnd.uniform(0.25, 0.6)
                    if b.timer <= 0:
                        self.say(f"{b.name} follows its mate")
                        self.to_tree(b, b.leader.flight["tree"])
                        continue
                if b.timer <= 0:
                    self.decide(b)
            elif b.state == "ground":
                self.forage(b, dt)
                b.timer -= dt
                if b.timer <= 0 and b.hop is None:
                    self.decide(b)
            elif b.state == "flying":
                self.fly(b, dt)

    def idle(self, b, dt):
        if b.event_left > 0:
            b.event_left -= dt
            if b.event_left <= 0:
                b.event = "idle"
            return
        b.next_event -= dt
        if b.next_event <= 0:
            e = self.rnd.choices(["blink", "tail", "chirp", "flick", "turn", "front", "back"], [5, 3, 2, 1, 2, 2, 1])[0]
            if e == "turn":
                b.face = -b.face
            elif e in ("front", "back") and b.state == "perched":
                b.event, b.event_left = e, self.rnd.uniform(1.0, 2.5)
            else:
                b.event, b.event_left = e, {"blink": 0.12, "tail": 0.25, "chirp": 0.35, "flick": 0.3}[e]
            b.next_event = self.rnd.uniform(0.8, 3.0)

    def forage(self, b, dt):
        if b.hop:
            hp = b.hop
            hp["t"] += dt
            u = min(1, hp["t"] / hp["dur"])
            b.gx = hp["x0"] + (hp["x1"] - hp["x0"]) * u
            b.gy = hp["y0"] + (hp["y1"] - hp["y0"]) * u
            b.h = 3 * math.sin(math.pi * u)
            if u >= 1:
                b.hop, b.h = None, 0
            return
        if b.event_left > 0:
            b.event_left -= dt
            if b.event_left <= 0:
                b.event = "idle"
            return
        b.next_event -= dt
        if b.next_event <= 0:
            r = self.rnd.random()
            if r < 0.45:
                b.event, b.event_left = "peck", 0.22
            elif r < 0.85:
                dx, dy = self.rnd.uniform(-10, 10), self.rnd.uniform(-4, 4)
                x1, y1 = min(W - 16, max(16, b.gx + dx)), min(255, max(150, b.gy + dy))
                if abs(x1 - b.gx) > 1:
                    b.face = 1 if x1 > b.gx else -1
                b.hop = dict(x0=b.gx, y0=b.gy, x1=x1, y1=y1, t=0.0, dur=0.2)
            else:
                b.face = -b.face
            b.next_event = self.rnd.uniform(0.25, 0.9)

    def fly(self, b, dt):
        fl = b.flight
        fl["t"] += dt
        b.t_fly += dt
        u = min(1.0, fl["t"] / fl["dur"])
        e = u * u * (3 - 2 * u)
        b.gx = fl["x0"] + (fl["x1"] - fl["x0"]) * e
        b.gy = fl["y0"] + (fl["y1"] - fl["y0"]) * e
        b.h = fl["h0"] + (fl["h1"] - fl["h0"]) * e + fl["apex"] * math.sin(math.pi * u)
        b.h = min(b.h, b.gy - 10)  # the film's frame is the sky's limit
        if b.name in ("goldfinch",):  # bounding: up on the beats, down on the shut glide
            b.h += 2.5 * math.sin(2 * math.pi * b.t_fly * 1.3) * math.sin(math.pi * u)
        if u >= 1:
            then = fl["then"]
            b.flight = None
            if then == "perched":
                b.state, b.tree, b.perch = "perched", fl["tree"], fl["perch"]
                b.timer = self.rnd.uniform(*b.k["sit"])
                b.event, b.event_left, b.next_event = "idle", 0, self.rnd.uniform(0.4, 2)
            elif then == "ground":
                b.state, b.h = "ground", 0
                b.timer = self.rnd.uniform(5, 12)
                b.event, b.event_left, b.next_event = "idle", 0, 0.3
            else:
                b.state, b.gone = "away", self.rnd.uniform(5, 8)

    def arrive(self, b):
        choices = [c for c in self.tree_choices(b, -1) if c[2] > 6]
        if not choices:
            b.gone = 1
            return
        t = self.rnd.choice(choices)[0]
        side = self.rnd.choice((-1, 1))
        b.gx, b.gy, b.h = (-24 if side < 0 else W + 24), self.trees[t].foot - 20, 60
        b.state = "inbound"
        self.say(f"a {b.name} arrives")
        b.state = "perched"  # so to_tree frees nothing
        b.tree, b.perch = -1, -1
        self.to_tree(b, t)


# ------------------------------------------------------------------------------------------------------------- film

# Where the player walks: (seconds, x, y), walking straight between them.
PATH = [(0, -30, 212), (4, -30, 212), (8.5, 120, 200), (11, 150, 158), (21, 150, 158), (24.5, 330, 214),
        (25.5, 330, 214), (30.5, 500, 236)]

CAPTIONS = [
    (0, 8, "The birds go about their day: they perch, move from tree to tree, and drop to the grass"),
    (8, 13, "You walk up to a tree: its birds may fly off, or may not (each has its own boldness)"),
    (13, 21.5, "You stand still: a bold one may come down near you"),
    (21.5, 27, "You walk at the birds on the grass: they take flight, and the fright spreads"),
    (27, 99, "They settle in the trees farthest from you, and soon go about their day again"),
]


def player_at(t):
    for (t0, x0, y0), (t1, x1, y1) in zip(PATH, PATH[1:]):
        if t0 <= t <= t1:
            u = (t - t0) / max(1e-6, t1 - t0)
            sp = math.hypot(x1 - x0, y1 - y0) / max(1e-6, t1 - t0)
            return (x0 + (x1 - x0) * u, y0 + (y1 - y0) * u), sp, (1 if x1 >= x0 else -1)
    return (PATH[-1][1], PATH[-1][2]), 0.0, 1


def film(folder, seed=11):
    from PIL import Image, ImageDraw, ImageFont
    world = World(seed)
    base = f.grassed(W, H)
    for t in sorted(world.trees, key=lambda t: t.foot):
        t.draw(base)
    base = np.clip(base, 0, 255).astype(np.uint8)
    pl = [player_sprite(PLAYER_ROWS), player_sprite(PLAYER_STEP)]
    try:
        font = ImageFont.load_default(size=22)
    except TypeError:
        font = ImageFont.load_default()
    path = os.path.join(folder, "birds-behaviour.mp4")
    ff = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s",
                           f"{W * SCALE}x{H * SCALE}", "-r", str(FPS), "-i", "-", "-c:v", "libx264", "-preset", "veryfast",
                           "-crf", "20", "-pix_fmt", "yuv420p", path], stdin=subprocess.PIPE)
    stills = {int(s * FPS) for s in (6, 9, 17, 23, 24)}
    walked = 0.0
    for n in range(SECONDS * FPS):
        t = n / FPS
        (px, py), sp, pface = player_at(t)
        world.step(1 / FPS, (px, py), sp)
        walked += sp / FPS
        img = base.copy()
        # birds in the trees
        for b in world.birds:
            if b.state == "perched":
                stamp(img, b.sp.perch[b.event if b.event in b.sp.perch else "idle"], b.gx, b.gy - b.h, b.face)
        # shadows of what flies and walks
        shade(img, px, py + 1, 5, 2, 0.35)
        flying = {}
        for b in world.birds:
            if b.state == "ground":
                shade(img, b.gx, b.gy + 1, 3.5, 1.4, 0.3)
            elif b.state == "flying":
                fl = b.flight
                heading = math.degrees(math.atan2(fl["y1"] - fl["y0"], fl["x1"] - fl["x0"]))
                landing = fl["then"] != "leave" and fl["dur"] - fl["t"] < 0.16
                sprite, pts, face = b.sp.flying(heading, b.t_fly, landing)
                flying[id(b)] = (sprite, face)
                z = pts[:, 2] + b.h + 3
                X = np.floor(b.gx + pts[:, 0] + 0.6 * z).astype(int)
                Y = np.floor(b.gy + pts[:, 1] + 0.32 * z).astype(int)
                for x, y in set(zip(X.tolist(), Y.tolist())):
                    if 0 <= x < W and 0 <= y < H:
                        img[y, x] = (img[y, x] * 0.64 + np.array([18, 52, 30]) * 0.36).astype(np.uint8)
        # what is on the ground, back to front
        things = [(py, "player")] + [(b.gy, b) for b in world.birds if b.state == "ground"]
        for _, th in sorted(things, key=lambda p: p[0]):
            if th == "player":
                stamp(img, pl[int(walked / 9) % 2 if sp > 1 else 0], px, py, pface)
            else:
                stamp(img, th.sp.perch[th.event if th.event in th.sp.perch else "idle"], th.gx, th.gy - th.h, th.face)
        # what flies, over everything
        for b in world.birds:
            if b.state == "flying":
                sprite, face = flying[id(b)]
                stamp(img, sprite, b.gx, b.gy - b.h, face)
        big = Image.fromarray(np.repeat(np.repeat(img, SCALE, 0), SCALE, 1))
        caption = next(c for a, z, c in CAPTIONS if a <= t < z)
        draw = ImageDraw.Draw(big)
        draw.rectangle((0, H * SCALE - 40, W * SCALE, H * SCALE), fill=(24, 36, 30))
        draw.text((16, H * SCALE - 32), caption, fill=(236, 242, 230), font=font)
        if n in stills:
            big.save(os.path.join(folder, f"birds-behaviour-{n // FPS:02d}s.png"))
        ff.stdin.write(big.tobytes())
    ff.stdin.close()
    ff.wait()
    return world.log


def main(folder):
    os.makedirs(folder, exist_ok=True)
    log = film(folder, int(sys.argv[2]) if len(sys.argv) > 2 else 119)
    print("\n".join(log))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else os.path.join("build", "mockups", "birds"))
