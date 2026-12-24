# Who the little folk are (sculpt.py says how they are made): everybody one flowing shape of their own. The keeper is a barrel, the girl who serves a bell, the player a small bundle of scarf and hair.
#
#   python3 -W ignore tools/mockups/little_folk.py out.png name,name [times]

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sculpt import *  # noqa: E402,F401,F403
import sculpt as S  # noqa: E402

TURN = dict(front=(0, 0), side=(46, 40), back=(180, 180), west=(-46, -40))


COAL = ramp("2b2340 342b4a 40365a 4f4568 65597e 877c9b bcb4c8")
def hx(c): return tuple(int(c[i:i + 2], 16) for i in (1, 3, 5))
def tilt(d): return S.turn(0, d, 0)


class Pose:
    """
    What somebody is doing at this moment; what is left out is as they stand. step: where they are in two steps (0 to 1); hands: where a hand is wanted ({-1: ..., 1: ...}, -1 the one to our left as they face us), a place of the body or a name and how far off it; holds: what is in it; roll: how far they lean to
    our right; lift: how high off the floor; lean: towards us; look, nod, tip: how the head is turned, bowed and laid over; beat: where they are in a small round of their own (0 to 1): what hangs loose moves with it; own: at their own work.
    """
    def __init__(self, step=None, hands=None, holds=None, roll=0.0, lift=0.0, lean=0.0, look=0.0, nod=0.0, tip=0.0, beat=0.0, own=False, eyes=None, mouth=None, sit=False, low=0.0): self.step, self.hands, self.holds, self.roll, self.lift, self.lean, self.look, self.nod, self.tip, self.beat, self.own, self.eyes, self.mouth, self.sit, self.low = step, hands or {}, holds or {}, roll, lift, lean, look, nod, tip, beat, own, eyes, mouth, sit, low


STAND = Pose()
def unit(v): return v / (np.linalg.norm(v) + 1e-9)
def swung(p, a, deg): """A place swung about the line through another from side to side, as an arm is."""; c, d = math.cos(math.radians(deg)), math.sin(math.radians(deg)); q = p - a; return a + np.array([q[0], q[1] * c - q[2] * d, q[1] * d + q[2] * c])


class One:
    """Somebody from one side: their body's frame, their head's, turned up a little to whoever looks down on them, and the frame of what hangs from it; and what is set by hand on their face. gait: how long their step is, how high the foot, how far they bob and roll with it, and how their arms swing."""
    def __init__(self, way="front", head=(0, 2.0, 18.0), size=1.0, big=1.0, nod=-20.0, roll=0.0, look=0.0, pose=None, gait=(2.6, 2.0, 0.9, 4.0, 24.0)):
        p = self.pose = pose or STAND; a, b = TURN[way]; b += (look + p.look) * (-1 if way == "back" else 1); self.way, self.s, self.size, self.gait, self.yaw = way, Sculpt(), size, gait, a; back = way == "back"; sway, up = p.roll, p.lift
        if p.step is not None: f = 2 * math.pi * p.step; sway += gait[3] * math.sin(f); up += gait[2] * abs(math.sin(f))
        self.body = Frame(at=(0, 0, up * size), axes=turn(0, p.lean, sway) @ turn(a), big=size); at = self.body((head[0], head[1], head[2] - p.low)); self.over = np.array(head, float); self.k = big
        self.head = Frame(at=at, axes=turn(0, 0, sway * 0.35) @ tilt((4.0 if back else nod) + p.nod) @ turn(b, 0, roll + p.tip), big=size * big); self.neck = Frame(at=at, axes=turn(0, 0, sway * 0.35) @ tilt(0 if back else (nod + p.nod) * 0.5) @ turn(b), big=size * big); self.marks, self.moved, self.bends, self.palms, self.arms = [], {-1: np.zeros(3), 1: np.zeros(3)}, {m: (np.zeros(3), np.eye(3)) for m in (-1, 1)}, {}, {}

    def wave(self, n=0.0, much=1.0): """How far what hangs loose has blown to one side or the other: nothing at the beginning of the round."""; return much * (math.sin(2 * math.pi * (self.pose.beat + n)) - math.sin(2 * math.pi * n))

    def foot(self, k):
        """A foot's frame: on the floor, turned as the body is, put forward and lifted as they walk."""
        p = self.pose; d = np.zeros(3)
        if p.step is not None: f = 2 * math.pi * p.step + (0 if k > 0 else math.pi); d = np.array(dict(front=(0, 1, 0), back=(0, -1, 0), side=(1, 0.3, 0), west=(-1, 0.3, 0))[self.way], float) * self.gait[0] * math.cos(f); d[2] = self.gait[1] * max(0.0, math.sin(f))
        elif p.sit: d = turn(self.yaw) @ np.array([0, 3.4, 1.6])
        else: d[2] = p.lift
        return Frame(at=d * self.size, axes=turn(self.yaw), big=self.size)

    def target(self, name, k, a):
        """Where a hand goes to: a place of the body, or a name and how far off that place."""
        off = np.zeros(3)
        if not isinstance(name, str) and isinstance(name[0], str): name, off = name[0], np.array(name[1], float)
        if not isinstance(name, str): return np.array(name, float)
        h, b = self.over, self.k; return off + np.array(dict(mouth=(k * 1.4, h[1] + 7.6 * b, h[2] - 4.6 * b), beard=(k * 1.6, h[1] + 9.4 * b, h[2] - 9.0 * b), brow=(k * 5.0, h[1] + 6.4 * b, h[2] + 1.6 * b), chest=(k * 2.6, 8.6, a[2] - 4.6), belly=(k * 3.4, 9.4, a[2] - 7.0), table=(k * 4.8, 10.0, a[2] - 6.0), up=(a[0] + k * 3.4, a[1] + 1.6, a[2] + 11.0), wave=(a[0] + k * 6.8, a[1] + 1.4, a[2] + 7.0), wide=(a[0] + k * 8.4, 5.0, a[2] - 2.0), give=(k * 3.4, 12.0, a[2] - 4.0), hip=(k * 6.0, 1.6, a[2] - 7.4))[name], float)

    def _reach(self, k, a, e, w, free):
        a, e, w = (np.array(q[:3], float) for q in (a, e, w)); p = self.pose
        if k in p.hands:
            t = self.target(p.hands[k], k, a); l1, l2 = np.linalg.norm(e - a), np.linalg.norm(w - e); d = t - a; far = np.linalg.norm(d); most = (l1 + l2) * 1.16
            if far > most: t = a + d * most / far; d = t - a; far = most
            if far > (l1 + l2) * 0.985: l1, l2 = l1 * far / (l1 + l2) / 0.985, l2 * far / (l1 + l2) / 0.985
            x = (l1 * l1 - l2 * l2 + far * far) / (2 * far); up = math.sqrt(max(0.0, l1 * l1 - x * x)); u = d / far; out = np.array([k * 0.9, -0.3, -0.55]); out = unit(out - u * (out @ u)); return a, a + u * x + out * up, t
        if p.step is not None: deg = (1.0 if free else 0.22) * self.gait[4] * math.cos(2 * math.pi * p.step + (math.pi if k > 0 else 0)); return a, swung(e, a, deg), swung(w, a, deg)
        return a, e, w

    def sleeve(self, m, a, e, w, of, free=False, **kw):
        """An arm that flows out of the body: from the shoulder through the elbow to the wrist, each a place and how thick it is there. m: which arm, -1 or 1."""
        a_, e_, w_ = self._reach(m, a, e, w, free); self._turned(m, e, w, e_, w_); self.palms[m] = w_ + unit(w_ - e_) * 1.5; self.s.bent((*a_, a[3]), (*e_, e[3]), (*w_, w[3]), of, **kw); return self.s

    def rolled(self, m, a, half, e, n, h, of, skin, **kw):
        """An arm whose sleeve is rolled up: the sleeve from the shoulder to the elbow; `bare` gives the rest."""
        a_, e_, h_ = self._reach(m, a, e, h, False); d1, d2 = e_ - np.array(e[:3], float), h_ - np.array(h[:3], float); self._turned(m, n[0], h, (np.array(n[0][:3], float) + (d1 + d2) / 2), h_); self.palms[m] = h_ + unit(h_ - e_) * 1.2; self.arms[m] = ((*e_, n[1][3]), (*(np.array(n[0][:3], float) + (d1 + d2) / 2), n[0][3]), (*h_, h[3]), skin); self.s.bent((*a_, a[3]), (*(np.array(half[:3], float) + d1 / 2), half[3]), (*e_, e[3]), of, **kw); return self.s
    def bare(self, m, **kw): p, q, r, of = self.arms[m]; return self.s.bent(p, q, r, of, **kw)

    def _turned(self, m, e, w, e_, w_):
        """Remembers how far a hand has moved from its rest, and how the arm before it has turned."""
        w = np.array(w[:3], float); a, b = unit(w - np.array(e[:3], float)), unit(w_ - e_); v, c = np.cross(a, b), float(a @ b); K = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]]); R = np.eye(3) if np.linalg.norm(v) < 1e-7 else np.eye(3) + K + K @ K / (1 + c + 1e-9); self.moved[m] = w_ - w; self.bends[m] = (w_ - R @ w, R)
    def wrist(self, m): """The frame of a hand itself: the body's, moved and turned as the arm before it is."""; return Frame(at=self.bends[m][0], axes=self.bends[m][1], within=self.body)
    def grip(self, m): """The frame of what a hand holds and keeps upright: the body's, moved as far as the hand has moved."""; return Frame(at=self.moved[m], within=self.body)

    def hold(self):
        """What the pose puts into a hand."""
        for k, what in self.pose.holds.items():
            f = Frame(at=self.palms[k], within=self.body, axes=turn(0, 0, 0)); s = self.s
            if what == "mug": s.group(f, 0.4); s.turned((0, 1.4, 0), [(-2.2, 2.0), (2.0, 2.1)], "_mug", tone=0.4).ring((k * 2.4, 1.4, -0.2), 1.3, 0.55, "_mug", tone=0.2, pitch=90); s.egg((0, 1.4, 2.4), (2.4, 2.3, 1.5), "_foam", tone=0.6, k=0)
            elif what == "cloth": s.group(f, 0.8); s.egg((0, 1.6, 0.4), (2.6, 1.6, 1.8), "_foam", tone=0.0).limb((0.8, 1.6, -1.0, 1.4), (1.6, 1.6, -4.0, 0.9), "_foam", tone=-0.3)
            elif what == "cup": s.group(f, 0.3); s.turned((0, 1.6, 0), [(-1.2, 1.1), (1.2, 1.9)], "_foam", tone=0.4)
            elif what == "coin": s.group(f, 0.2); s.disc((0, 1.8, 2.2), 1.7, 0.6, "_gold", pitch=-70, tone=1.4)

    def on(self, x, z, r):
        """Where on the face something is seen, as (row, column) not yet cut to pixels, and how squarely it is seen (None if it is on the far side)."""
        y = r[1] * math.sqrt(max(0.02, 1 - (x / r[0]) ** 2 - (z / r[2]) ** 2)); p = self.head((x, y, z)); out = self.head.A @ np.array([x / r[0] ** 2, y / r[1] ** 2, z / r[2] ** 2]); out = out / np.linalg.norm(out)
        return None if out[1] + out[2] * DEEP < 0.10 else (*place_(p), out[1])

    def eyes(self, kind="shine", x=2.9, z=0.0, r=(6.8, 6.4, 6.0), iris="#5a3550", lash="#2a1826", light="#ffffff"): self.marks.append((kind, x, z, r, iris, lash, light))
    def spot(self, kind, x, z, colour, r=(6.8, 6.4, 6.0)): self.marks.append((kind, x, z, r, colour, None, None))
    def at(self, frame, p, colour): self.marks.append(("at", frame(p), None, None, colour, None, None))                                # one pixel at a place, if nothing is before it

    def draw(self, dress, **k):
        self.hold(); im, far = seen(self.s, dict(dress, _mug=BRASS if False else WOOD, _foam=WHITE, _gold=BRASS), **k)
        for kind, x, z, r, iris, lash, light in self.marks:
            if lash is not None and self.pose.eyes: kind = self.pose.eyes if kind != "glow" else "gone"
            if kind in ("mouth", "smile", "grin") and lash is None and self.pose.mouth: kind = self.pose.mouth
            if kind == "at":
                row, col = place(x); k = (row + FOOT, col + W // 2)
                if (row, col) in im and x[1] + x[2] * DEEP > far[k] - 1.6: im[(row, col)] = hx(iris)
                continue
            if lash is None:
                q = self.on(x, z, r)
                if q is None: continue
                row, col = int(round(q[0])), int(math.floor(q[1])); put = lambda a, b: (row + a, col + b) in im and im.__setitem__((row + a, col + b), hx(iris))
                if kind == "blush": put(0, 0); put(0, -1 if x < 0 else 1)
                elif kind == "mouth": put(0, -1); put(0, 0)
                elif kind == "smile": put(0, -1); put(0, 0); put(-1, -2); put(-1, 1)
                elif kind == "grin": put(0, -1); put(0, 0); put(-1, -2); put(-1, 1)
                elif kind == "open": put(0, -1); put(0, 0); put(1, -1); put(1, 0)
                elif kind == "dot": put(0, 0)
                continue
            two = [(q, m) for m in (-1, 1) for q in (self.on(m * x, z, r),) if q]
            if not two: continue
            row = int(round(sum(q[0] for q, m in two) / len(two)))
            for (_, fc, sq), m in two:
                col = int(math.floor(fc)); put = lambda a, b, c: (row + a, col + b) in im and im.__setitem__((row + a, col + b), hx(c)); aslant = sq < 0.55 and self.way in ("side", "west")
                if kind == "shine": put(-1, 0, light); put(0, 0, lash); put(1, 0, iris)
                elif kind == "big":
                    o = 0 if fc - math.floor(fc) > 0.5 else -1
                    if aslant: put(-1, 0, light); put(0, 0, lash); put(1, 0, lash)                                          # the far one, seen aslant, is one broad
                    else:
                        for b in (0, 1): put(-1, o + b, lash); put(0, o + b, lash); put(1, o + b, lash)
                        put(-1, o, light); put(1, o + 1, iris)
                elif kind == "glasses":                                                                                      # half moons, low on the nose, and an eye that looks over them
                    put(-1, 0, light); put(0, 0, lash); [put(1, b, iris) for b in (-1, 1)]; put(1, 0, "#d8f2ea"); put(2, 0, iris)
                elif kind == "glow":                                                                                         # two lights in the dark
                    o = 0 if fc - math.floor(fc) > 0.5 else -1
                    for b in ((0,) if aslant else (0, 1)): put(0, o + b, light if b == 0 else lash); put(1, o + b, lash)
                    put(1, o if m > 0 else o + 1, iris)
                elif kind == "dots": put(0, 0, lash); put(1, 0, lash)
                elif kind == "smile": put(0, 0, lash); put(1, -1, lash); put(1, 1, lash)
                elif kind == "shut": put(1, 0, lash); put(1, -1 if m < 0 else 1, lash)
        glow = [q for kind, x, z, r, iris, lash, light in self.marks if kind == "glow" for m in (-1, 1) for q in (self.on(m * x, z, r),) if q]
        for (row, col), c in list(im.items()):
            for q in glow:
                d = math.hypot(row - q[0] - 0.5, col + 0.5 - q[1]); w = 0.34 * max(0.0, 1 - d / 6.0) ** 1.5
                if d > 1.2 and w > 0: c = tuple(int(a + (b - a) * w) for a, b in zip(c, (255, 150, 60)))
            im[(row, col)] = c
        return im


def cuff(at=0.86, deep=0.9): return lambda p, n, a: np.where(a > at, -deep, 0)
def boots(o, x=3.2, y=1.4, of="boot", r=(2.7, 3.6, 2.1), leg="cloth", z=6.0, w=2.7, tone=1.0):
    """Two short legs in boots: each from the hip to where its foot is."""
    s = o.s; s.group(o.body, 1.2)
    for k in (-1, 1): f = o.foot(k); s.at(f).limb((*f.back(o.body((k * (x - 0.3), -0.2, z))), w), (k * x, 0.2, 2.2, w - 0.2), leg, tone=0.5).egg((k * (x + 0.2), y, 1.7), r, of, tone=tone)


def skull(s, h_, r=(6.8, 6.4, 6.0), nose=(1.2, 1.1, 1.0), at=-1.0, ears=1.0, cheeks=0.0, k=1.4):
    """A head without hair: round, with soft cheeks, ears and a nose."""
    s.group(h_, k); s.egg((0, 0, 0), r, "face")
    if cheeks: [s.egg((x * r[0] * 0.50, r[1] * 0.52, -r[2] * 0.42), (cheeks, cheeks, cheeks * 0.9), "face", tone=0.1) for x in (-1, 1)]
    if ears: [s.egg((x * r[0] * 1.0, -0.4, -0.8), (1.3 * ears, 1.5 * ears, 1.9 * ears), "face", tone=-0.3) for x in (-1, 1)]
    s.egg((0, r[1] + 0.2, at), nose, "face", tone=0.6, k=0.6)


def holger(way="front", pose=None):
    """The keeper: a barrel. His sleeves pour down from his shoulders into arms that lie on his belly, and his beard over all of it."""
    o = One(way, (0, 1.8, 22.6), pose=pose, size=0.84, big=1.0, nod=-16); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 4.4, 1.8, "boot", (3.2, 4.2, 2.4), "moss", 5.6, 3.6)
    s.group(b, 3.4); s.egg((0, 0.4, 9.8), (9.0, 7.4, 7.0), "moss").egg((0, -0.8, 15.8), (7.8, 6.0, 5.0), "cream")
    for x in (-1, 1): o.rolled(x, (x * 5.8, -1.0, 17.6, 3.5), (x * 10.6, 0.0, 13.6, 3.6), (x * 10.0, 3.4, 10.4, 3.2), ((x * 8.0, 6.6, 9.8, 2.8), (0, 0, 0, 2.7)), (x * 4.2, 8.6, 10.4, 2.2), "cream", "skin", tex=cuff(0.88))
    s.group(b, 1.6)
    for x in (-1, 1): o.bare(x).at(o.wrist(x)).egg((x * 3.2, 8.9, 10.6), (2.4, 1.8, 2.1), "skin", tone=0.4).at(b)
    s.group(b, 0.8); s.egg((0, 0.5, 9.2), (9.5, 8.0, 7.9), "leather", tone=1.0).box((0, 6, 7.6), (6.8, 8.0, 7.4), "leather", soft=2.0, op=KEEP, k=0.5)
    skull(s, h_, (6.9, 6.5, 6.1), (2.2, 2.0, 1.7), -1.4, 1.15)                                                                    # bare above, ginger round it
    s.group(h_, 0.9); s.egg((0, -0.9, 0.5), (7.5, 6.9, 6.5), "hair", tex=grain(1.1)).egg((0, 3.2, 5.4), (5.5, 7.6, 5.4), "hair", op=CUT, k=0.8).egg((0, 7.0, -4.0), (7.4, 6.6, 7.6), "hair", op=CUT, k=0.8)
    s.group(n_, 0.9); s.egg((0, 4.6, -4.8), (6.0, 3.4, 3.4), "hair")
    for x, l, w in ((-5.0, -7.6, 1.7), (-3.2, -10.0, 1.9), (-1.1, -11.4, 2.0), (1.1, -11.4, 2.0), (3.2, -10.0, 1.9), (5.0, -7.6, 1.7)): s.bent((x * 1.12, 4.4, -2.6, w), (x * 1.06, 7.2, -6.2, w + 0.2), (x * 0.42, 7.8, l, 0.6), "hair", tone=0.25 - 0.05 * abs(x))
    s.group(h_, 0.7); [s.bent((x * 0.5, 7.9, -3.2, 1.4), (x * 3.4, 7.8, -3.4, 1.7), (x * 7.2, 4.8, -4.6, 0.5), "hair", tone=0.7) for x in (-1, 1)]; [s.bent((x * 1.6, 6.5, 2.5, 0.8), (x * 3.2, 6.6, 3.6, 1.0), (x * 5.4, 4.8, 2.4, 0.5), "hair", tone=0.4) for x in (-1, 1)]
    s.group(b, 0.6); s.bent((5.0, -4.6, 16.0, 1.7), (6.2, 0.0, 21.0, 1.8), (6.6, 4.8, 15.0, 1.6), "white", tex=lambda p, n, a: np.where(np.mod(a * 9, 1) < 0.25, -1.2, 0))      # a cloth over his shoulder
    o.eyes("shine", 2.9, 0.2); return o, dict(face=ROSY, skin=SKIN, hair=GINGER, cream=CREAM, leather=LEATHER, moss=MOSS, boot=BOOT, white=WHITE)


PETROL = ramp("1f2f4c 28496a 356882 4c8a9c 72adb4 a6d0ca def0e2")


def explorer(way="front", pose=None, coat=PETROL, scarf=RED, mitts=RED, roll=MOSS):
    """The player: a small bundle of a coat with a warm lining, wild hair, a scarf as long as himself, and all he owns on his back."""
    o = One(way, (0, 1.4, 20.8), pose=pose, size=0.84, big=1.02, nod=-16); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.1, 1.6, "boot", (2.9, 3.9, 2.5), "legs", 7.0, 2.8, 1.2)
    s.group(b, 2.2); s.turned((0, 0, 0), [(4.4, 7.4), (6.0, 7.0), (10.0, 5.7), (14.0, 4.8), (16.2, 3.0)], "coat", tex=folds(6, 0.8, 10), tone=0.2)
    for x in (-1, 1): o.sleeve(x, (x * 4.0, -0.4, 14.0, 3.0), (x * 8.2, 0.2, 10.8, 3.2), (x * 8.0, 3.4, 7.4, 2.6), "coat", True, tone=0.2)
    s.group(b, 0.7); s.ring((0, 0, 4.8), 6.7, 1.35, "fur", tone=0.8, narrow=0.9); [s.at(o.wrist(x)).ring((x * 7.8, 3.8, 6.8), 2.0, 1.15, "fur", tone=0.8, pitch=34, roll=x * -8) for x in (-1, 1)]
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 7.5, 4.9, 5.0), (2.2, 2.1, 2.1), "mitts", tone=0.4) for x in (-1, 1)]
    s.group(b, 0.4); [s.limb((x * 3.6, 4.4, 14.4, 0.9), (x * 3.4, 5.6, 8.6, 0.9), "boot", tone=1.0) for x in (-1, 1)]; s.box((0, 5.9, 8.6), (3.2, 0.7, 0.9), "boot", soft=0.3, tone=1.0); s.box((0.2, 6.6, 8.7), (1.2, 0.6, 1.2), "brass", soft=0.3, tone=0.9)
    s.group(b, 1.0); s.box((0, -6.6, 11.6), (5.4, 3.0, 5.0), "pack", soft=2.0, tone=0.3).limb((-5.8, -6.8, 17.6, 2.4), (5.8, -6.8, 17.6, 2.4), "roll", tone=0.2, tex=rings(6, 1.0, 0.3)); s.group(b, 0.3); s.box((0, -9.4, 10.4), (2.6, 0.9, 2.2), "pack", soft=0.6, tone=1.2); s.egg((0, -10.4, 11.6), (0.8, 0.6, 0.8), "brass", tone=1.0)
    s.group(b, 1.0); s.ring((0, 0.8, 15.6), 4.7, 2.7, "scarf", tex=ribbed(1.4, 0.9), narrow=0.95).bent((-3.0, 4.4, 15.0, 1.9), (-3.4 + o.wave(0, 0.5), 6.6, 11.4, 1.9), (-3.0 + o.wave(0.15, 1.2), 6.8, 7.4, 1.7), "scarf", tex=rings(6, 0.9, 0.42)).bent((3.4, -4.6, 16.0, 1.9), (8.4, -6.8, 15.6 + o.wave(0.2, 1.2), 2.2), (12.6, -8.0, 17.6 + o.wave(0, 2.4), 1.7), "scarf", tex=rings(6, 0.9, 0.42))
    skull(s, h_, (6.7, 6.3, 6.0), (1.0, 0.9, 0.8), -1.9, 1.0, 2.6)
    s.group(h_, 0.8); s.egg((0, -1.0, 1.2), (7.3, 6.7, 6.3), "hair").egg((0, 6.8, -2.0), (6.5, 6.0, 5.6), "hair", op=CUT, k=0.6)
    for a, l, w, up in ((-150, 8.6, 2.2, -1.0), (-120, 9.4, 2.2, 0.0), (-92, 9.8, 2.1, 1.4), (-64, 9.2, 2.0, 2.0), (-38, 8.8, 1.9, 2.4), (-14, 8.6, 1.9, 2.8), (12, 8.8, 1.9, 2.8), (36, 9.0, 1.9, 2.2), (62, 9.6, 2.1, 1.6), (92, 10.0, 2.1, 1.0), (120, 9.6, 2.2, -0.4), (150, 8.8, 2.2, -1.2), (180, 8.6, 2.3, -1.6)):
        c, d = math.sin(math.radians(a)), math.cos(math.radians(a)); s.bent((c * 2.0, -1.4 + d * 2.0, 7.0, 1.9), (c * 6.4, -0.6 + d * 5.6, 5.4, w), (c * l, -0.4 + d * (l - 1.2), up, 0.5), "hair", tone=0.25 if a < 0 else -0.05)
    s.bent((-1.0, -2.0, 7.4, 1.6), (1.6, -2.4, 10.2, 1.3), (4.6, -1.6, 10.6, 0.4), "hair", tone=0.4)
    s.group(h_, 0.4); s.ring((0, 0, 2.4), 7.5, 0.95, "boot", tone=0.6, narrow=0.94, pitch=-8); [s.egg((x * 2.9, 6.3, 3.5), (2.8, 1.7, 2.5), "brass", tone=0.4, pitch=-20, yaw=x * 16).egg((x * 3.05, 7.4, 3.9), (1.9, 1.2, 1.7), "glass", tone=0.5, pitch=-20, yaw=x * 16) for x in (-1, 1)]
    o.eyes("big", 2.9, -0.9, iris="#7a4a5e"); [o.spot("blush", x * 4.7, -3.0, "#f59a82") for x in (-1, 1)]
    return o, dict(face=SKIN, hair=CHESTNUT, coat=coat, fur=CREAM, scarf=scarf, mitts=mitts, legs=LEATHER, boot=BOOT, brass=BRASS, glass=GLASS, pack=WOOD, roll=roll)


def liv(way="front", pose=None):
    """She who serves: a bell of a skirt, sleeves like two buns, a plait over her shoulder, and always a tray on one hand."""
    o = One(way, (0, 1.0, 19.6), pose=pose, size=0.84, big=1.0, nod=-16, roll=-5); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.6, 3.4, 1.2), (2.0, 3.2, 1.5), "boot", tone=1.0) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.4, 8.8), (3.2, 8.7), (7.0, 6.7), (10.4, 4.7), (12.0, 4.4)], "rust", tex=folds(9, 1.0, 9)).turned((0, 0, 0), [(12.0, 4.3), (15.0, 4.8), (17.4, 3.4)], "cream", tone=1.6, k=0.4)
    o.rolled(-1, (-3.6, -0.2, 15.0, 2.3), (-7.6, 0.2, 13.0, 3.1), (-8.0, 2.6, 10.2, 1.9), ((-7.4, 4.6, 8.4, 1.5), (0, 0, 0, 1.5)), (-5.4, 5.6, 8.2, 1.5), "cream", "skin", k=1.4, tex=cuff()); o.rolled(1, (3.6, -0.2, 15.0, 2.3), (8.0, 0.2, 13.4, 3.1), (10.8, 1.6, 14.8, 1.9), ((12.4, 2.6, 17.6, 1.5), (0, 0, 0, 1.5)), (12.6, 3.0, 20.6, 1.4), "cream", "skin", k=1.4, tex=cuff())
    s.group(b, 0.6); s.ring((0, 0, 1.6), 8.2, 0.9, "white", narrow=0.9); s.turned((0, 0.3, 0), [(2.6, 9.0), (3.4, 9.0), (7.0, 7.0), (10.6, 5.0), (11.4, 4.9)], "cream", tone=0.3).box((0, 6, 6.0), (4.4, 7.0, 4.6), "cream", soft=1.4, op=KEEP, k=0.4)
    s.group(b, 0.4); s.egg((0, 4.7, 13.4), (1.0, 0.8, 0.9), "red", tone=1.0).limb((0, 4.7, 12.8, 0.6), (-0.9, 5.2, 10.8, 0.4), "red", tone=0.8); [s.egg((x * 2.4, -7.2, 10.6), (2.3, 1.1, 1.7), "white", tone=0.6, roll=x * 24).limb((x * 0.8, -7.4, 10.0, 0.9), (x * 1.8, -8.6, 5.4, 1.1), "white", tone=0.4) for x in (-1, 1)]
    s.group(b, 1.0); o.bare(-1, tone=0.3); o.bare(1, tone=0.3)
    s.group(o.grip(1), 0.3); s.disc((13.0, 3.0, 22.0), 6.4, 0.7, "wood", tone=0.8); [s.turned((x, y, 0), [(22.4, 1.7), (26.0, 1.8)], "honey", tone=0.4).egg((x, y, 26.6), (2.1, 2.0, 1.4), "white", tone=0.5) for x, y in ((10.6, 2.6), (15.2, 3.8))]
    skull(s, h_, (6.5, 6.1, 5.9), (0.9, 0.8, 0.7), -1.9, 0, 2.5)
    s.group(h_, 0.8); s.egg((0, -0.9, 0.8), (7.3, 6.7, 6.5), "hair", tex=grain(1.2, 0.6)).egg((0, 6.6, -2.2), (6.0, 5.6, 5.4), "hair", op=CUT, k=0.6)
    for x in (-1, 1): s.bent((x * 0.4, 4.8, 5.6, 1.4), (x * 4.6, 5.6, 3.4, 1.7), (x * 7.0, 2.4, -3.4, 0.9), "hair", tone=0.3)
    s.group(n_, 0.5); path = [(-6.0, -1.6, -2.8), (-7.2, 1.0, -5.2), (-6.8, 3.8, -7.6), (-5.6, 5.4, -10.0), (-4.8, 5.8, -12.2)]
    for k, q in enumerate(path): s.egg(q, (2.2 - 0.15 * k, 2.1 - 0.15 * k, 1.8), "hair", tone=0.5 - 0.5 * (k % 2))
    s.egg((-4.6, 6.0, -13.8), (1.3, 1.2, 0.9), "red", tone=0.6).egg((-4.4, 6.2, -15.2), (1.4, 1.3, 1.4), "hair", tone=0.2)
    s.group(h_, 0.4); [s.egg((x, y, z), (1.1, 0.9, 1.1), c, tone=0.8) for x, y, z, c in ((6.0, 3.0, 3.4, "rose"), (4.8, 4.0, 5.0, "white"), (6.6, 1.4, 5.2, "rose"))]
    o.eyes("big", 2.8, -1.0, iris="#5b6a9a"); [o.spot("blush", x * 4.5, -3.0, "#f58f80") for x in (-1, 1)]; o.spot("mouth", 0.4, -3.9, "#b4564c")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, rust=RUST, cream=CREAM, white=WHITE, wood=WOOD, honey=MUSTARD, boot=BOOT, rose=ROSE, red=RED)


def beard(s, n_, locks, of="hair", root=4.4, belly=7.4, k=0.9, tone=0.25, curl=1.06, tip=0.42):
    """A beard in locks that part and meet: each (how far out it starts, how far down it ends, how thick)."""
    s.group(n_, k); w = max(abs(l[0]) for l in locks); s.egg((0, root + 0.1, -4.6), (w + 1.0, 3.4, 3.2), of)
    for x, l, r in locks: s.bent((x * 1.12, root, -2.4, r), (x * curl, belly, l * 0.5, r + 0.2), (x * tip, belly + 0.6, l, 0.6), of, tone=tone - 0.05 * abs(x))


def ulf(way="front", pose=None):
    """The strong one: a mountain with a small head and hands like shovels, and a chick that lives on top of him."""
    o = One(way, (0, 3.2, 27.2), pose=pose, size=0.76, big=1.04, nod=-16); s, b, h_, n_ = o.s, o.body, o.head, o.neck; wool = lambda p, n, a: np.where(np.mod(p[:, 2] * 0.62 + 40, 2.0) < 0.9, -0.55, 0.3)
    boots(o, 5.2, 1.8, "boot", (3.8, 4.6, 2.8), "leather", 6.4, 4.4)
    s.group(b, 5.0); s.egg((0, 0, 13.0), (11.2, 8.4, 9.4), "wool", tex=wool).egg((0, -1.0, 20.4), (11.0, 7.0, 6.4), "wool", tex=wool)
    for x in (-1, 1): o.sleeve(x, (x * 8.6, -1.2, 21.4, 5.0), (x * 14.8, 0.0, 15.6, 5.1), (x * 13.6, 3.4, 9.4, 4.1), "wool", True, tex=wool)
    s.group(b, 1.4); [s.at(o.wrist(x)).limb((x * 13.4, 3.6, 8.8, 3.4), (x * 12.8, 4.8, 6.0, 3.3), "skin").egg((x * 12.4, 5.4, 4.8), (3.5, 3.3, 2.9), "skin", tone=0.3) for x in (-1, 1)]
    s.group(b, 0.5); s.turned((0, 0, 0), [(6.4, 11.0), (9.4, 11.6)], "leather", deep=0.78, tone=0.6); s.box((0, 9.0, 8.0), (2.2, 1.2, 1.9), "brass", soft=0.5, tone=0.7)
    s.group(b, 1.2); s.ring((0, 1.2, 24.2), 6.2, 2.0, "wool", tone=0.6, tex=ribbed(1.2, 0.8))
    skull(s, h_, (6.8, 6.4, 6.4), (2.3, 2.0, 1.8), -1.2, 1.1); s.group(h_, 0.8); [s.bent((x * 6.4, 1.6, 1.6, 1.0), (x * 7.0, 1.4, -1.0, 1.5), (x * 6.4, 3.0, -4.0, 1.8), "hair") for x in (-1, 1)]
    beard(s, n_, ((-6.0, -7.4, 1.9), (-3.8, -9.8, 2.1), (-1.3, -11.2, 2.2), (1.3, -11.2, 2.2), (3.8, -9.8, 2.1), (6.0, -7.4, 1.9)), tip=0.62)
    s.group(h_, 0.7); [s.bent((x * 0.5, 7.9, -3.2, 1.5), (x * 3.8, 7.7, -3.5, 1.8), (x * 7.6, 4.6, -4.6, 0.6), "hair", tone=0.7) for x in (-1, 1)]; [s.bent((x * 1.4, 6.6, 2.5, 0.9), (x * 3.3, 6.7, 3.4, 1.15), (x * 5.6, 4.8, 2.4, 0.5), "hair", tone=0.4) for x in (-1, 1)]
    s.group(h_, 1.0); s.egg((0, -1.0, 8.6), (3.6, 4.0, 3.0), "chick", tone=0.2).egg((0, 1.4, 12.0), (2.9, 2.8, 2.7), "chick", tone=0.5).bent((-0.6, -4.2, 9.4, 1.3), (-0.8, -5.4, 10.6, 1.0), (-1.0, -5.8, 12.2, 0.4), "chick"); s.egg((0, 4.3, 11.6), (0.9, 1.3, 0.8), "beak", k=0.1, tone=0.8); s.bent((0, 1.2, 14.2, 0.6), (0.4, 0.8, 15.4, 0.6), (1.4, 0.6, 16.2, 0.3), "chick", tone=0.4)
    o.eyes("shine", 2.9, 0.1); o.at(h_, (-1.5, 3.7, 12.6), "#2a1826"); o.at(h_, (1.5, 3.7, 12.6), "#2a1826")
    return o, dict(face=ROSY, skin=SKIN, wool=ramp("2c3350 3f4b6e 586a90 7890b0 9ab2cc c2d4e2 eaf2f6"), hair=ramp("4d1b28 74292a a03e2c c75d34 e38548 f5ae6c fcd6a0"), leather=LEATHER, boot=BOOT, brass=BRASS, chick=ramp("9a5a28 c88a2c f0b83a ffd84a ffec78 fff8a8 ffffe0"), beak=ramp("8a3a20 b84f22 e0702a f58a30 ffa848 ffc878 ffe6b8"))


def gudrun(way="front", pose=None):
    """She who wins at dice: a ball of wool with a face, knitting as she beats them."""
    o = One(way, (0, 3.6, 15.4), pose=pose, size=0.86, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck; yarn = lambda p, n, a: np.where(np.mod(p[:, 2] * 0.70 + np.abs(p[:, 0]) * 0.42 + 40, 2.0) < 0.8, -0.65, 0.25)
    s.group(b, 1.0); s.turned((0, 0, 0), [(0.6, 7.4), (2.4, 7.7), (6.0, 7.0)], "blue", tex=folds(8, 0.9, 6)); [s.at(o.foot(x)).egg((x * 2.6, 6.6, 1.1), (2.0, 2.6, 1.5), "boot", tone=1.2) for x in (-1, 1)]
    s.group(b, 3.0); s.egg((0, -0.2, 8.6), (9.2, 7.8, 6.2), "plum", tex=yarn)
    knits = o.wave(0, 0.7) if o.pose.own else 0.0
    for x in (-1, 1): o.sleeve(x, (x * 5.6, -0.4, 11.6, 3.2), (x * 8.8, 2.6, 8.4, 3.2), (x * 5.2, 6.8, 7.6, 2.4), "plum", tex=yarn)
    s.group(b, 0.6); s.ring((0, 0.2, 3.6), 8.1, 0.9, "rose", tex=rings(18, 1.1, 0.5), tone=0.4, narrow=0.88); [s.at(o.wrist(x)).egg((x * 3.2, 8.6, 8.0 + x * knits), (1.8, 1.6, 1.6), "skin", tone=0.4) for x in (-1, 1)]
    s.group(o.grip(-1), 0.2); s.box((0, 9.2, 5.6), (2.8, 0.7, 2.6), "honey", soft=0.4, tone=0.6, tex=lambda p, n, a: np.where(np.mod(p[:, 2] + 40, 2.0) < 1.0, -0.9, 0.2)); s.limb((-4.8, 9.8, 11.4 - knits * 1.6, 0.55), (1.6, 9.4, 7.6 + knits, 0.55), "wood", tone=2.4).limb((4.8, 9.8, 11.4 + knits * 1.6, 0.55), (-1.6, 9.4, 7.6 - knits, 0.55), "wood", tone=2.0)
    skull(s, h_, (6.6, 6.2, 5.8), (1.5, 1.4, 1.2), -1.6, 1.0, 2.6)
    s.group(h_, 0.9); s.egg((0, -1.0, 1.0), (7.3, 6.6, 6.2), "hair", tex=grain(1.2, 0.6)).egg((0, 6.4, -2.0), (5.9, 5.4, 5.2), "hair", op=CUT, k=0.6); s.egg((0, -2.0, 8.4), (3.8, 3.6, 3.2), "hair", tex=rings(3, 0.8, 0.4), tone=0.2); s.limb((-5.6, -2.4, 11.0, 0.5), (4.6, -1.6, 7.4, 0.5), "honey", tone=1.2).egg((-5.8, -2.4, 11.2), (1.0, 1.0, 1.0), "red", tone=1.0)
    o.eyes("glasses", 2.8, -0.2, iris="#b8762c"); [o.spot("blush", x * 4.8, -3.2, "#f59082") for x in (-1, 1)]; o.spot("smile", 0.4, -4.0, "#a84f4c")
    return o, dict(face=ROSY, skin=SKIN, hair=WHITE, plum=PLUM, blue=BLUE, rose=ROSE, honey=MUSTARD, wood=WOOD, boot=BOOT, red=RED)


def villads(way="front", pose=None):
    """The wizard who never got his papers: a tall cone with another on top, and a beard he could sweep the floor with."""
    o = One(way, (0, 2.0, 20.0), pose=pose, size=0.84, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 2.6); s.turned((0, 0, 0), [(0.6, 8.2), (2.0, 8.2), (7.0, 6.4), (13.0, 4.9), (16.6, 3.2)], "plum", tex=folds(7, 1.0, 10))
    o.sleeve(-1, (-3.6, -0.4, 15.0, 2.6), (-7.4, 1.6, 10.8, 3.3), (-3.6, 6.6, 8.4, 3.6), "plum", tex=cuff(0.92, 1.4)); o.sleeve(1, (3.6, -0.4, 15.0, 2.6), (8.4, 1.4, 12.6, 3.2), (10.0, 5.2, 12.4, 3.4), "plum", tex=cuff(0.92, 1.4))
    s.group(b, 0.8); s.at(o.wrist(-1)).egg((-1.2, 9.0, 8.6), (1.9, 1.6, 1.7), "skin", tone=0.4).at(o.wrist(1)).egg((10.4, 8.0, 12.6), (1.9, 1.7, 1.8), "skin", tone=0.4)
    s.group(o.grip(1), 0.6); s.limb((10.2, 8.6, 1.0, 0.8), (10.8, 7.6, 22.0, 0.9), "wood", tone=0.9).bent((10.8, 7.6, 22.0, 1.0), (13.4, 7.6, 25.6, 1.1), (9.4, 7.6, 27.8, 0.8), "wood", tone=0.9).bent((9.4, 7.6, 27.8, 0.8), (7.6, 7.6, 26.0, 0.8), (8.2, 7.6, 24.2, 0.6), "wood", tone=0.7); s.egg((10.4, 8.0, 25.2), (1.7, 1.5, 1.9), "glass", tone=1.6, k=0)
    s.group(b, 0.5); s.ring((0, 0, 1.4), 7.9, 0.9, "gold", narrow=0.9); [s.egg((x, y, z), (0.8, 0.8, 0.8), "gold", tone=1.2) for x, y, z in ((-5.8, 3.6, 5.4), (5.4, 3.8, 4.4), (-6.6, 0.2, 9.0), (0, -5.6, 11), (-3.4, -5.6, 6), (3.6, -5.2, 7.4))]
    skull(s, h_, (6.4, 6.1, 5.8), (2.0, 2.4, 1.6), -1.4)
    beard(s, n_, ((-4.6, -9.0, 1.7), (-2.8, -13.0, 1.9), (-0.9, -16.8, 2.0), (0.9, -16.8, 2.0), (2.8, -13.0, 1.9), (4.6, -9.0, 1.7)), root=4.2, belly=7.6, curl=1.0, tip=0.3, tone=0.4)
    s.group(h_, 0.7); [s.bent((x * 0.5, 7.4, -3.0, 1.2), (x * 3.6, 7.2, -3.8, 1.3), (x * 7.0, 5.6, -7.2, 0.4), "hair", tone=0.8) for x in (-1, 1)]; [s.bent((x * 1.4, 6.6, 1.6, 0.7), (x * 3.4, 6.8, 2.4, 1.0), (x * 7.2, 5.4, 1.4, 0.4), "hair", tone=0.7) for x in (-1, 1)]; [s.bent((x * 5.8, 0, 1.4, 2.0), (x * 7.2, -0.4, -2.4, 2.2), (x * 7.4, 0.4, -6.0, 0.8), "hair", tone=0.1) for x in (-1, 1)]
    s.group(h_, 1.6); s.disc((0, -1.4, 4.4), 10.6, 0.8, "plum", hang=1.2, pitch=-12, tone=0.2).bent((0, -2.0, 5.6, 5.4), (0.6, -3.6, 11.6, 3.1), (4.8 + o.wave(0, 1.0), -5.0, 17.0, 0.7), "plum")
    s.group(h_, 0.4); s.ring((0, -1.8, 5.8), 5.7, 0.95, "gold", pitch=-12, tone=0.4); s.egg((0, 4.3, 7.2), (1.5, 0.8, 1.5), "gold", tone=1.4); [s.egg(q, (0.8, 0.8, 0.8), "gold", tone=1.4) for q in ((-2.8, 0.8, 10.4), (2.2, -0.6, 13.0))]
    o.eyes("shine", 2.7, 0.0, iris="#4a5a8a"); return o, dict(face=ROSY, skin=SKIN, hair=STONEHAIR, plum=PLUM, gold=BRASS, wood=WOOD, glass=GLASS)


def knud(way="front", pose=None):
    """The old miner: a mushroom. A great copper hat with a candle stuck to it, a nose, a beard to his toes, and nobody has seen the rest."""
    o = One(way, (0, 2.4, 15.6), pose=pose, size=0.84, big=1.0, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 4.0, 2.4, "boot", (3.2, 4.4, 2.5), "blue", 5.0, 3.0, 1.2)
    s.group(b, 2.6); s.egg((0, 0, 8.0), (7.6, 6.4, 6.2), "moss")
    o.sleeve(-1, (-5.4, -0.4, 12.2, 2.9), (-9.4, 1.0, 9.2, 3.1), (-8.8, 4.2, 7.0, 2.6), "moss", True, tex=cuff()); o.sleeve(1, (5.4, -0.4, 12.2, 2.9), (9.6, 1.4, 10.6, 3.1), (8.6, 5.0, 12.2, 2.6), "moss", tex=cuff())
    s.group(b, 0.9); s.at(o.wrist(-1)).egg((-8.6, 5.4, 6.0), (2.5, 2.3, 2.4), "skin", tone=0.4).at(o.wrist(1)).egg((8.4, 6.2, 13.0), (2.5, 2.3, 2.4), "skin", tone=0.4)
    s.group(o.grip(1), 0.4); s.limb((8.0, 7.6, 9.6, 0.9), (9.6, 0.4, 24.0, 0.9), "wood", tone=0.8).bent((3.2, 0.6, 22.4, 0.5), (9.6, 0.2, 25.6, 1.4), (16.2, 0.4, 22.2, 0.5), "iron", tone=0.8)
    skull(s, h_, (6.6, 6.2, 5.8), (2.7, 2.4, 2.1), -1.6, 1.1)
    beard(s, n_, ((-5.6, -7.8, 1.9), (-3.6, -11.4, 2.1), (-1.2, -13.4, 2.2), (1.2, -13.4, 2.2), (3.6, -11.4, 2.1), (5.6, -7.8, 1.9)), root=4.2, belly=7.8, tip=0.55, tone=0.4)
    s.group(h_, 0.7); [s.bent((x * 0.6, 8.0, -3.4, 1.5), (x * 4.2, 7.8, -4.0, 1.7), (x * 8.6, 5.4, -6.4, 0.5), "hair", tone=0.9) for x in (-1, 1)]
    s.group(h_, 1.2); s.disc((0, -0.6, 3.0), 10.6, 0.9, "copper", hang=2.2, pitch=-10, tone=0.1).egg((0, -1.0, 4.0), (7.6, 7.2, 6.4), "copper", tone=0.2)
    s.group(h_, 0.3); s.ring((0, -0.8, 4.0), 7.6, 0.8, "boot", pitch=-10, tone=1.0); s.limb((0, 3.0, 9.0, 1.5), (0, 2.8, 11.6, 1.5), "wax", tone=0.8).egg((0, 3.2, 9.2), (2.7, 2.4, 1.1), "wax", tone=0.6).bent((1.2, 4.2, 12.6, 0.6), (1.6, 4.4, 11.2, 0.7), (1.6, 4.6, 9.8, 0.6), "wax", tone=0.9); s.group(h_, 0.8); s.egg((0, 2.8, 14.4), (1.9, 1.7, 2.0), "fire", tone=1.4).bent((0, 2.8, 15.4, 1.5), (0.2 + o.wave(0, 0.5), 2.8, 17.0, 1.1), (0.7 + o.wave(0.1, 1.4), 2.6, 19.0 + o.wave(0.6, 0.8), 0.3), "fire", tone=0.0)
    o.eyes("shine", 2.9, 0.0); return o, dict(face=ROSY, skin=SKIN, hair=STONEHAIR, moss=MOSS, blue=BLUE, boot=BOOT, wood=WOOD, iron=IRON, copper=ramp("4a1f30 78332f a94f34 d1733d ee9a50 fcc27a ffe6b4"), wax=ramp("a08a78 c8b490 e6d6b0 f6ecca fdf8e0 fffcf0 ffffff"), fire=ramp("c84a20 e8742a f8a030 ffc840 ffe668 fff6a8 ffffe8"))


def rune(way="front", pose=None):
    """The hunter: a hood with a long tail, a cape over one shoulder, and a bow as tall as himself."""
    o = One(way, (0, 1.4, 21.4), pose=pose, size=0.84, big=1.0, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 2.9, 1.4, "boot", (2.5, 3.6, 2.2), "boot", 8.6, 2.4, 1.0); s.group(b, 0.4); [s.at(o.foot(x)).ring((x * 2.8, 0.2, 7.4), 2.1, 0.8, "leather", tone=0.8) for x in (-1, 1)]
    s.group(b, 1.6); s.turned((0, 0, 0), [(5.4, 5.3), (7.0, 5.5), (10.4, 4.6), (15.0, 4.8), (17.0, 3.2)], "leather", tone=0.5, tex=folds(6, 0.8, 9)); s.group(b, 0.4); s.ring((0, 0.1, 9.8), 4.9, 0.8, "boot", tone=1.0); s.box((0.4, 5.2, 9.8), (1.1, 0.7, 1.1), "brass", soft=0.3, tone=0.8).limb((-4.4, 2.8, 15.8, 0.9), (4.6, 3.6, 10.0, 0.9), "boot", tone=1.2)
    s.group(b, 2.0); s.turned((0, -0.8, 0), [(2.4, 7.4), (4.0, 7.4), (10.0, 6.2), (15.0, 5.6), (17.4, 3.4)], "cape", tex=folds(7, 1.0, 12)).egg((-2.6, 8.0, 6.0), (6.4, 9.6, 12.0), "cape", op=CUT, k=0.8)
    s.group(b, 1.8); o.sleeve(-1, (-4.0, -0.2, 15.0, 2.6), (-7.6, 0.6, 12.4, 2.6), (-9.6, 4.0, 12.0, 2.1), "cape", tex=cuff()); s.group(o.wrist(-1), 0.8); s.limb((-9.4, 3.8, 12.0, 2.1), (-10.4, 4.8, 12.6, 1.9), "leather", tone=0.8).egg((-11.0, 5.4, 13.0), (1.8, 1.7, 1.8), "skin", tone=0.4)
    s.group(o.grip(-1), 0.2); s.bent((-10.2, 5.6, 2.0, 0.55), (-13.0, 5.8, 14.0, 0.95), (-10.2, 5.6, 27.0, 0.55), "wood", tone=1.2).limb((-10.0, 5.4, 2.2, 0.28), (-10.0, 5.4, 26.8, 0.28), "white", tone=0.4)
    s.group(b, 0.5); s.limb((2.0, -6.0, 9.0, 2.2), (6.4, -5.4, 19.4, 2.4), "leather", tone=0.4); [s.limb((6.2 + x, -5.4 + y, 19.0, 0.4), (7.6 + x * 1.4, -5.2 + y, 23.2, 0.4), "wood", tone=1.4).egg((7.8 + x * 1.4, -5.2 + y, 24.2), (0.9, 0.9, 1.9), c, tone=0.6, roll=18) for x, y, c in ((-1.4, 0.4, "red"), (0.6, 0.8, "white"), (1.4, -1.0, "red"))]
    s.group(b, 1.4); s.ring((0, 0.4, 16.6), 5.2, 2.0, "cape", tone=0.3)
    skull(s, h_, (6.4, 6.0, 5.8), (1.1, 1.1, 0.9), -1.6, 0, 1.8)
    s.group(h_, 0.7); s.egg((0, -0.6, 0.8), (6.9, 6.3, 6.2), "hair").egg((0, 6.4, -1.8), (5.6, 5.4, 5.0), "hair", op=CUT, k=0.5).bent((-2.8, 4.8, 5.0, 1.6), (-0.4, 6.6, 3.0, 1.5), (3.6, 6.0, 0.4, 0.4), "hair", tone=0.6).bent((-3.2, 4.6, 4.4, 1.4), (-4.6, 5.6, 1.6, 1.2), (-5.0, 4.8, -2.4, 0.4), "hair", tone=0.5)
    s.group(h_, 1.8); s.egg((0, -1.2, 1.0), (8.0, 7.2, 7.6), "cape", tone=0.2).bent((0, -4.0, 6.2, 3.6), (0.8, -8.6, 7.4, 2.4), (2.6, -12.4, 3.4, 0.5), "cape").egg((0, 7.4, -1.4), (6.4, 7.4, 6.8), "cape", op=CUT, k=0.9)
    o.eyes("shine", 2.7, -0.5, iris="#5a7a4a"); return o, dict(face=TAN, skin=TAN, hair=COAL, cape=ramp("1c3540 27504f 33705c 4a926a 74b37c a6d096 daeebc"), leather=LEATHER, boot=BOOT, wood=WOOD, white=WHITE, red=RED, brass=BRASS)


def stranger(way="front", pose=None):
    """Nobody knows him: a drop of night that stands in the corner, and two lights in it."""
    o = One(way, (0, 1.6, 19.6), pose=pose, size=0.86, big=1.0, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck; hem = lambda p, n, a: -1.0 * np.clip((13 - p[:, 2]) / 13, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * 8) > 0.2)
    s.group(b, 3.4); s.turned((0, 0, 0), [(0.0, 9.6), (1.6, 8.6), (6.0, 6.6), (12.0, 5.8), (16.0, 5.0)], "cloak", tex=hem, tone=-0.5)
    for x in (-1, 1): s.bent((x * 4.0, 0, 14.6, 3.0), (x * 7.8, 2.0, 10.4, 3.2), (x * 2.8, 7.0, 9.0, 2.8), "cloak", k=2.4, tone=-0.3)
    s.egg((0, -0.6, 20.0), (7.2, 7.0, 7.4), "cloak", tone=-0.3).bent((0, -2.0, 25.6, 3.6), (0.4, -4.4, 29.6, 2.0), (3.0, -7.6, 31.4, 0.5), "cloak", tone=-0.3); s.egg((0, 8.4, 17.8), (5.6, 6.6, 6.4), "cloak", op=CUT, k=0.9)
    for k in range(9): a = math.radians(40 * k + 14); s.egg((9.8 * math.sin(a), 9.2 * math.cos(a), -0.6), (1.6, 1.6, 2.6 + (k % 3) * 0.8), "cloak", op=CUT, k=0.4)
    s.group(b, 0.6); s.egg((0, 0.6, 17.8), (6.0, 4.8, 6.4), "dark");     o.eyes("glow", 2.6, -1.0, r=(6.0, 5.2, 6.0), iris="#e8862e", lash="#ffcf4a", light="#fff6b8")
    return o, dict(cloak=ramp("2c2446 372d5a 463a74 5a4e90 756aae 9a90cc cacaea"), dark=ramp("1c1630 1e1834 221b3a 262042 2b254a 302a52 36305a"), skin=ramp("5f5a78 837f9c a8a4bc c6c3d4 dedce6 efeef4 ffffff"), gold=BRASS, ruby=RED, card=CREAM)


def tilde(way="front", pose=None):
    """The smallest, and the bravest: a cooking pot for a helmet, a spoon for a sword, and her brother's coat."""
    o = One(way, (0, 1.2, 15.8), pose=pose, size=0.74, big=1.10, nod=-18); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 1.0); [s.at(o.foot(x)).limb((x * 2.8, 0.2, 4.0, 2.6), (x * 3.0, 0.4, 2.2, 2.7), "red").egg((x * 3.2, 2.2, 1.8), (3.1, 4.4, 2.4), "red", tone=0.8) for x in (-1, 1)]
    s.group(b, 2.4); s.turned((0, 0, 0), [(3.4, 7.6), (4.8, 7.7), (8.6, 6.0), (12.6, 4.6), (14.4, 3.0)], "honey", tex=folds(6, 0.9, 9), tone=0.2)
    o.sleeve(-1, (-3.4, 0, 12.4, 2.6), (-7.6, 0.6, 10.0, 3.0), (-9.0, 2.6, 5.6, 3.0), "honey", True, tex=cuff(0.84), tone=0.2); o.sleeve(1, (3.4, 0, 12.4, 2.6), (8.6, 1.0, 11.0, 2.9), (11.4, 3.0, 13.4, 2.7), "honey", tex=cuff(0.84), tone=0.3)
    s.group(b, 0.3); [s.egg((0.2, y, z), (1.0, 0.7, 1.0), "boot", tone=1.4) for y, z in ((7.0, 5.4), (5.8, 8.8))]
    s.group(o.wrist(1), 0.5); s.egg((11.8, 3.6, 15.4), (1.6, 1.4, 1.6), "face", tone=0.0); s.limb((11.4, 4.2, 13.8, 0.8), (13.6 + o.wave(0, 1.6), 3.6, 23.6, 0.9), "wood", tone=1.2).egg((14.2 + o.wave(0, 2.4), 3.4, 26.4), (2.3, 1.2, 3.1), "wood", tone=1.0, roll=12)
    skull(s, h_, (6.8, 6.4, 6.0), (0.9, 0.8, 0.7), -1.9, 0.9, 2.8)
    s.group(h_, 0.8); s.egg((0, -0.9, 1.0), (7.3, 6.7, 6.3), "hair", tex=grain(1.1, 0.6)).egg((0, 6.8, -2.4), (6.2, 5.8, 5.6), "hair", op=CUT, k=0.6); [s.bent((x, 5.6, 4.6, 1.4), (x * 1.05, 6.8, 3.0, 1.4), (x * 1.2, 6.6, 1.2, 0.4), "hair", tone=0.5) for x in (-3.6, -1.2, 1.4, 3.8)]
    for x in (-1, 1): s.bent((x * 6.6, -0.6, -0.4, 1.7), (x * 10.6, -0.4, 0.4 + o.wave(0, 0.8), 2.3), (x * 12.6, 0.6, -4.6 + o.wave(0, 2.0), 0.6), "hair", tone=0.3, tex=rings(3, 0.7, 0.3)); s.egg((x * 7.8, -0.6, 0.0), (1.4, 1.6, 1.6), "teal", tone=1.2, k=0.2)
    s.group(h_, 0.7); s.turned((0, -0.6, 0), [(3.4, 8.3), (4.6, 8.0), (9.0, 7.6), (10.6, 6.4)], "iron", tone=0.4, pitch=-8).egg((0, -0.6, 10.2), (6.6, 6.2, 1.6), "iron", tone=0.6, pitch=-8); s.group(h_, 0.4); s.ring((0, -0.8, 3.8), 8.0, 0.8, "iron", tone=1.4, pitch=-8, narrow=0.95); s.limb((-7.0, -1.0, 7.4, 1.1), (-14.0, -3.0, 8.8, 1.0), "boot", tone=1.0)
    o.eyes("big", 3.0, -1.0, iris="#5f8a54"); [o.spot("blush", x * 4.7, -3.2, "#f5907a") for x in (-1, 1)]; o.spot("grin", 0.4, -4.2, "#a8453f"); [o.spot("dot", x, z, "#e08a62") for x, z in ((-3.4, -2.6), (3.4, -2.6))]
    return o, dict(face=ROSY, honey=MUSTARD, red=RED, teal=TEAL, hair=GINGER, boot=BOOT, iron=IRON, wood=WOOD)


def ebbe(way="front", pose=None):
    """He who plays: thin as a string, a hat like a cartwheel, a feather longer than the song."""
    o = One(way, (0, 1.2, 22.6), pose=pose, size=0.84, big=0.96, nod=-14, roll=6); s, b, h_, n_ = o.s, o.body, o.head, o.neck; stripe = lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 5.0 + 40.5, 2.0) < 1.0, -1.4, 0.4)
    s.group(b, 1.0); [s.at(o.foot(x)).limb((*o.foot(x).back(b((x * 2.4, 0, 9.0))), 2.2), (x * 2.8, 0.4, 2.4, 1.6), "plum", tone=0.8).bent((x * 2.8, 0.6, 1.4, 1.6), (x * 3.2, 3.4, 1.2, 1.5), (x * 4.0, 6.0, 2.2, 0.6), "red", tone=0.6) for x in (-1, 1)]
    s.group(b, 1.4); [s.egg((x * 2.9, 0.0, 9.2), (3.5, 3.9, 3.1), "honey", tex=stripe, tone=0.3) for x in (-1, 1)]
    s.group(b, 1.6); s.turned((0, 0, 0), [(10.0, 4.0), (12.4, 4.0), (16.6, 4.8), (18.6, 3.2)], "teal", tone=0.2)
    strum = o.wave(0, 1.3) if o.pose.own else 0.0
    if o.pose.own and -1 not in o.pose.hands: o.pose.hands = {**o.pose.hands, -1: (-4.0, 6.6, 12.0 + strum)}
    o.sleeve(-1, (-3.8, -0.2, 17.0, 2.6), (-7.8, 1.6, 13.6, 2.7), (-4.0, 6.6, 12.0, 1.8), "teal", tex=cuff()); o.sleeve(1, (3.8, -0.2, 17.0, 2.6), (8.6, 1.4, 15.0, 2.7), (8.4, 5.6, 17.4, 1.8), "teal", tex=cuff())
    s.group(b, 0.5); s.egg((-1.4, 6.2, 11.4), (4.6, 2.2, 3.9), "wood", tone=0.9, roll=62).limb((1.8, 6.8, 13.4, 0.9), (9.6, 7.0, 19.0, 0.9), "wood", tone=0.4).limb((9.4, 7.0, 18.8, 1.1), (10.4, 5.8, 21.0, 1.0), "boot", tone=1.0); s.egg((-0.6, 8.2, 12.0), (1.2, 0.6, 1.2), "boot", tone=-0.4, k=0)
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-3.0, 8.2, 12.2), (1.7, 1.4, 1.5), "skin", tone=0.6).at(o.wrist(1)).egg((8.2, 7.6, 18.0), (1.6, 1.4, 1.5), "skin", tone=0.6)
    s.group(b, 0.8); s.ring((0, 0.6, 17.8), 4.2, 1.7, "cream", tex=ribbed(1.8, 1.1), tone=0.6)
    skull(s, h_, (6.2, 5.9, 5.8), (1.2, 1.3, 1.0), -1.6, 1.0, 1.8)
    s.group(h_, 0.8); s.egg((0, -1.2, 0.8), (6.9, 6.2, 6.0), "hair").egg((0, 6.2, -2.0), (5.6, 5.4, 5.2), "hair", op=CUT, k=0.6); [s.bent((x * 5.6, -0.6, 0.6, 2.0), (x * 6.6, -0.8, -4.0, 2.3), (x * 7.8, 0.4, -7.4, 0.8), "hair", tone=0.2) for x in (-1, 1)]
    s.group(h_, 0.4); [s.bent((x * 0.4, 6.6, -3.2, 0.6), (x * 2.2, 6.4, -3.4, 0.7), (x * 4.2, 5.4, -2.0, 0.3), "hair", tone=0.0) for x in (-1, 1)]; s.egg((0, 5.8, -5.6), (0.9, 0.9, 1.3), "hair")
    s.group(h_, 1.4); s.disc((0, -0.8, 4.4), 10.4, 0.9, "rust", hang=0.6, pitch=-14, roll=10, tone=0.2).egg((0, -1.2, 5.6), (6.2, 5.8, 4.2), "rust", tone=0.3); s.group(h_, 0.3); s.ring((0, -1.0, 5.2), 6.2, 0.9, "honey", pitch=-14, roll=10, tone=0.6)
    s.group(h_, 0.5); s.bent((5.2, 1.6, 6.4, 0.9), (9.4 + o.wave(0, 0.5), -1.0, 13.0, 2.0), (15.4 + o.wave(0.1, 1.0), -5.0, 11.4 + o.wave(0, 1.8), 0.5), "white", tone=0.6, tex=rings(9, 0.8, 0.3)); s.egg((5.0, 2.4, 6.0), (1.5, 1.3, 1.5), "brass", tone=0.8)
    o.eyes("shine", 2.7, -0.2); o.spot("mouth", 0.4, -4.4, "#7e3a34")
    return o, dict(face=BROWN, skin=BROWN, hair=COAL, teal=TEAL, honey=MUSTARD, plum=PLUM, red=RED, cream=CREAM, wood=WOOD, boot=BOOT, rust=RED, white=CREAM, brass=BRASS)


def rosa(way="front", pose=None):
    """She who dances: a cloud of hair, a rose in it, ruffles down to the floor and her hands on her hips."""
    o = One(way, (0, 1.0, 22.4), pose=pose, size=0.82, big=0.98, nod=-14, roll=-5); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 1.2); s.turned((0, 0, 0), [(1.0, 9.4), (2.6, 9.2), (3.4, 7.6), (5.0, 7.8), (5.8, 6.2), (7.4, 6.2), (8.2, 5.0), (11.0, 3.5), (13.6, 4.4), (14.2, 4.4)], "red", tex=lambda p, n, a: np.where((p[:, 2] < 8.4) & (np.mod(np.arctan2(p[:, 0], p[:, 1]) * 6 + 40, 2) < 0.8), -0.9, 0.1)); s.group(b, 1.4); s.turned((0, 0, 0), [(13.0, 4.0), (15.6, 4.3), (17.4, 2.8), (19.0, 2.2)], "skin", tone=0.9)
    s.group(b, 0.4); [s.ring((0, 0, z), r, 0.7, "gold", narrow=0.9, tone=0.4) for z, r in ((1.2, 8.9),)]; s.ring((0, 0, 10.6), 3.4, 0.8, "gold", tone=0.8)
    s.group(b, 0.9)
    for x in (-1, 1): o.sleeve(x, (x * 3.8, 0.4, 15.4, 1.7), (x * 9.6, 0.6, 11.6, 1.45), (x * 4.6, 3.6, 8.4, 1.4), "skin", tone=0.7).ring((x * 6.4, 0.6, 14.0), 1.6, 0.9, "red", tone=0.6, roll=x * 60, k=0.4)
    skull(s, h_, (6.2, 5.9, 5.8), (1.0, 0.9, 0.8), -1.7, 0, 2.0)
    s.group(h_, 1.0); s.egg((0, -2.0, 4.0), (10.2, 7.4, 8.4), "hair").egg((0, 7.6, -2.6), (5.6, 6.6, 5.4), "hair", op=CUT, k=0.6)
    rng = np.random.default_rng(5)
    for k in range(34):
        a, e = k * 2.39996, math.asin(1 - 2 * (k + 0.5) / 34); q = (10.8 * math.cos(e) * math.sin(a), 7.8 * math.cos(e) * math.cos(a) - 2.0, 8.6 * math.sin(e) + 4.4)
        if q[1] > 2.2 and abs(q[0]) < 6.2 and q[2] < 3.6: continue
        s.egg(q, (2.7, 2.7, 2.7), "hair", tone=0.35 * float(rng.uniform(-1, 1)))
    s.group(h_, 0.4); [s.egg((-7.4 + x, 3.6 + y, 5.2 + z), (1.7, 1.3, 1.7), "rose", tone=c) for x, y, z, c in ((0, 0.6, 0, 0.8), (1.6, 0, 0.8, -0.4), (-1.4, 0, 1.0, 0.0), (0.4, 0, -1.6, -0.8), (0, 0, 2.0, 0.2))]; s.egg((-9.6, 3.0, 3.6), (1.4, 0.8, 0.9), "moss", tone=0.8)
    s.group(h_, 0.2); [s.ring((x * 6.2, 2.6, -4.8), 1.5, 0.45, "gold", tone=1.6, pitch=-90) for x in (-1, 1)]
    o.eyes("big", 2.7, -0.9, iris="#8a5a3a"); o.spot("mouth", 0.4, -3.8, "#d2483e"); [o.spot("dot", x * 4.4, -2.8, "#b4604a") for x in (-1, 1)]
    return o, dict(face=BROWN, skin=BROWN, hair=ramp("271a34 3a2744 523756 6d4c68 8c6a7e ae8e98 d8bcbe"), red=RED, rose=ramp("5b1438 8a1c3c bc2a3c e63e3e f85e4c ff8468 ffb494"), gold=BRASS, moss=MOSS)


def signe(way="front", pose=None):
    """The guard for hire: a wall of a shield, a red cloak, and a plait she could knock you down with."""
    o = One(way, (0, 1.2, 22.8), pose=pose, size=0.84, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.4, 1.4, "iron", (2.7, 3.7, 2.3), "iron", 8.4, 2.7, 0.8)
    s.group(b, 1.6); s.turned((0, 0, 0), [(5.6, 6.4), (7.2, 6.6), (11.0, 4.6)], "red", tex=folds(8, 1.0, 11), tone=0.2).turned((0, 0, 0), [(10.4, 4.8), (12.0, 5.2), (15.6, 6.0), (17.8, 4.0)], "iron", tone=1.3, k=0.3)
    s.group(b, 2.0); s.turned((0, -2.6, 0), [(2.0, 8.8), (4.0, 8.6), (11.0, 7.2), (16.0, 6.2), (18.2, 4.2)], "cloak", tex=folds(8, 1.0, 14)).box((0, 9.4, 9.0), (14, 9.0, 14), "cloak", op=CUT, k=0.5, soft=1.0)
    s.group(b, 1.4); o.sleeve(-1, (-5.0, 0, 15.8, 2.6), (-8.6, 0.8, 12.0, 2.4), (-7.4, 3.6, 8.6, 2.1), "iron", True, tone=0.2); o.sleeve(1, (5.0, 0, 15.8, 2.6), (8.8, 1.8, 12.4, 2.4), (8.0, 5.4, 10.6, 2.1), "iron", tone=0.0); s.at(o.wrist(-1)).egg((-7.2, 4.2, 7.2), (2.1, 2.0, 2.1), "boot", tone=1.4)
    s.group(b, 0.6); [s.egg((x * 6.4, 0.0, 16.6), (3.6, 3.5, 3.0), "iron", tone=1.0).ring((x * 6.8, 0.0, 15.4), 3.2, 0.5, "brass", tone=0.6, roll=x * 24) for x in (-1, 1)]
    s.group(o.grip(1), 0.4); s.disc((7.4, 7.6, 9.2), 7.4, 1.0, "blue", hang=1.4, pitch=-78, tone=0.6, yaw=8); s.group(o.grip(1), 0.3); s.ring((7.4, 7.2, 9.2), 7.0, 0.95, "iron", pitch=-78, yaw=8, tone=1.2); s.egg((7.6, 9.2, 9.4), (2.2, 1.6, 2.2), "brass", tone=1.0); [s.limb((7.6 + 3.0 * math.cos(a), 8.9, 9.4 + 3.0 * math.sin(a), 0.6), (7.6 + 4.8 * math.cos(a), 8.3, 9.4 + 4.8 * math.sin(a), 0.45), "brass", tone=1.0) for a in (math.pi * k / 3 + 0.52 for k in range(6))]
    skull(s, h_, (6.4, 6.0, 5.8), (1.0, 1.0, 0.8), -1.7, 0.9, 1.9)
    s.group(h_, 0.8); s.egg((0, -0.9, 0.9), (7.0, 6.5, 6.3), "hair", tex=grain(1.1, 0.7)).egg((0, 6.4, -2.0), (5.7, 5.4, 5.2), "hair", op=CUT, k=0.6); [s.bent((x * 0.6, 4.6, 5.4, 1.4), (x * 4.4, 5.4, 3.2, 1.5), (x * 6.6, 2.4, -3.0, 0.9), "hair", tone=0.3) for x in (-1, 1)]
    s.group(n_, 0.5); [s.egg(q, (2.1 - 0.13 * k, 2.0 - 0.13 * k, 1.8), "hair", tone=0.6 - 0.6 * (k % 2)) for k, q in enumerate(((-6.0, -1.8, -2.4), (-7.4, 0.4, -4.8), (-7.2, 2.8, -7.2), (-6.4, 4.2, -9.6)))]; s.egg((-6.0, 4.6, -11.4), (1.2, 1.1, 1.2), "red", tone=1.0)
    s.group(h_, 0.3); s.ring((0, -0.5, 2.6), 6.7, 0.8, "brass", pitch=-10, tone=0.8, narrow=0.94); s.egg((0, 6.2, 3.8), (1.1, 0.8, 1.2), "red", tone=1.2)
    o.eyes("shine", 2.7, -0.4, iris="#5a3a3a"); [o.spot("dot", x, z, "#3a2c44") for x, z in ((-3.8, 1.6), (-2.6, 1.4), (3.8, 1.6), (2.6, 1.4))]; o.spot("mouth", 0.4, -4.0, "#9a4a3e")
    return o, dict(face=TAN, skin=TAN, hair=ramp("2e1c2c 3f2536 553242 70434e 916062 b48678 dcb8a0"), red=RED, cloak=RED, iron=IRON, blue=BLUE, brass=BRASS, boot=BOOT)


def mikkel(way="front", pose=None):
    """The pedlar: a shop on two legs. A chest of drawers on his back with a striped roof over it, pans and bells and a lamp, and him under it."""
    o = One(way, (0, 2.6, 17.0), pose=pose, size=0.80, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck; stripes = lambda p, n, a: np.where(np.mod(np.floor((p[:, 0] + 40) / 2.6), 2) < 1, 0.0, 9.0)
    boots(o, 3.2, 1.8, "boot", (2.8, 4.0, 2.3), "leather", 6.0, 2.8)
    s.group(b, 2.4); s.turned((0, 0.6, 0), [(3.6, 6.8), (5.0, 6.8), (9.0, 5.8), (13.0, 5.0), (15.0, 3.0)], "rust", tex=folds(7, 0.9, 10))
    for x in (-1, 1): o.sleeve(x, (x * 4.0, 0.2, 13.0, 2.6), (x * 7.8, 2.2, 10.4, 2.7), (x * 4.2, 6.6, 10.8, 2.1), "rust", tex=cuff())
    s.group(b, 0.5); [s.at(o.wrist(x)).egg((x * 3.6, 7.6, 11.2), (1.8, 1.6, 1.7), "skin", tone=0.4) for x in (-1, 1)]; s.at(b); [s.limb((x * 3.9, 6.8, 12.4, 0.9), (x * 4.0, 1.6, 15.6, 0.9), "boot", tone=1.4) for x in (-1, 1)]; [s.egg((0, 6.4 - 0.25 * k, 5.4 + 2.4 * k), (0.7, 0.5, 0.7), "brass", tone=1.2) for k in range(2)]
    s.group(b, 0.6); s.box((0, -8.2, 17.0), (9.4, 4.0, 11.6), "wood", soft=0.8, tone=-1.2); s.group(b, 0.2)
    for z in (8.6, 13.2, 17.8, 22.4): [s.box((x, -12.0, z), (4.1, 0.7, 1.65), "wood", soft=0.4, tone=1.0).egg((x, -13.0, z), (0.8, 0.6, 0.8), "brass", tone=1.4) for x in (-4.6, 4.6)]
    for m in (-1, 1):
        s.group(b, 0.4); s.box((0, -7.0 + m * 4.4, 30.6), (11.0, 5.2, 0.9), "roof", soft=0.5, tone=0.6, pitch=m * 30); s.group(b, 0.2); [s.box((-6.6 + 6.6 * k, -7.0 + m * 4.5, 31.0), (1.75, 5.2, 0.9), "cream", soft=0.4, tone=0.8, pitch=m * 30) for k in range(3)]
        [s.egg((-9.9 + 3.3 * k, -7.0 + m * 9.2, 27.6), (1.7, 0.8, 1.5), "roof" if k % 2 == 0 else "cream", tone=0.6) for k in range(7)]
    s.group(b, 0.3); s.limb((11.4, -1.0, 27.0, 0.35), (11.4, -1.0, 24.6, 0.35), "boot").egg((11.4, -1.0, 22.6), (1.9, 1.8, 2.2), "lamp", tone=1.4).disc((11.4, -1.0, 24.8), 2.0, 0.6, "brass", tone=0.4); s.limb((-11.0, -1.0, 27.0, 0.35), (-11.0, -1.0, 23.0, 0.35), "boot").disc((-11.2, -0.8, 19.6), 3.3, 0.6, "copper", pitch=-80, tone=0.8, yaw=-20).limb((-11.0, -1.0, 23.0, 0.55), (-11.0, -1.0, 21.0, 0.55), "copper", tone=0.4)
    s.group(b, 0.8); s.ring((0, 1.2, 13.8), 4.4, 2.2, "blue", tex=ribbed(1.4, 0.9), tone=1.2)
    skull(s, h_, (6.6, 6.2, 5.9), (1.5, 1.4, 1.2), -1.5, 1.0, 2.2)
    s.group(h_, 0.8); s.egg((0, -0.8, 0.6), (7.0, 6.5, 6.1), "hair").egg((0, 6.4, -1.8), (6.0, 5.6, 5.2), "hair", op=CUT, k=0.6); s.group(h_, 1.0); s.egg((0, -0.6, 2.6), (7.6, 7.0, 6.0), "honey", tex=knit).box((0, 0, -4.0), (12, 12, 6.0), "honey", op=CUT, k=0.3, soft=0.4); s.group(h_, 0.5); s.ring((0, -0.4, 2.6), 7.2, 1.3, "honey", tone=0.9, tex=ribbed(1.5, 0.9), pitch=-6); s.egg((0, -0.8, 9.6), (2.3, 2.2, 2.0), "cream", tone=0.8)
    s.group(h_, 0.5); [s.bent((x * 0.5, 7.2, -2.8, 0.9), (x * 2.8, 7.0, -3.0, 1.1), (x * 5.4, 5.6, -1.6, 0.4), "hair", tone=0.5) for x in (-1, 1)]
    o.eyes("shine", 2.8, 0.0, iris="#4a5a3a"); o.spot("mouth", 0.4, -4.6, "#a84f46")
    return o, dict(face=SKIN, skin=SKIN, hair=CHESTNUT, rust=ramp("2a3a4c 2f5560 3f7470 5f9680 88b896 b6d6b0 e2efcc"), leather=LEATHER, boot=BOOT, brass=BRASS, wood=WOOD, roof=RED, cream=CREAM, honey=MUSTARD, blue=BLUE, lamp=ramp("c06a2a e08a34 f8b048 ffd060 ffe88c fff8c4 ffffee"), copper=ramp("4a1f30 78332f a94f34 d1733d ee9a50 fcc27a ffe6b4"))


def birger(way="front", pose=None):
    """The fisherman: a yellow bell of oilskin, a pipe, and today's catch, which is longer than he says."""
    o = One(way, (0, 2.2, 19.2), pose=pose, size=0.84, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 1.0); [s.at(o.foot(x)).egg((x * 3.4, 2.4, 1.8), (3.0, 4.2, 2.3), "blue", tone=0.4) for x in (-1, 1)]
    s.group(b, 3.0); s.turned((0, 0, 0), [(2.2, 9.0), (3.8, 9.0), (9.0, 7.6), (13.6, 6.0), (16.2, 3.6)], "oil", tex=folds(7, 0.9, 10))
    for x in (-1, 1): o.sleeve(x, (x * 4.4, 0, 14.2, 3.0), (x * 8.8, 2.2, 10.8, 3.1), (x * 5.6, 7.0, 9.2, 2.5), "oil", tex=cuff())
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 5.0, 8.4, 9.4), (2.0, 1.7, 2.0), "skin", tone=0.4) for x in (-1, 1)]
    s.group(o.grip(-1), 0.9); s.bent((-9.4, 8.0, 9.8, 1.5), (0.4, 8.4, 8.4 + o.wave(0, 0.6), 3.0), (9.6, 7.8, 10.6 + o.wave(0, 1.2), 1.4), "fish", tone=0.3, tex=lambda p, n, a: np.where(p[:, 2] < 8.0, 1.3, 0) + np.where((np.abs(a - 0.26) < 0.02), -1.2, 0)).egg((12.4, 7.4, 12.6 + o.wave(0, 1.6)), (1.0, 0.7, 2.2), "fish", tone=0.2, roll=34).egg((12.6, 7.4, 9.2 + o.wave(0, 1.6)), (1.0, 0.7, 2.2), "fish", tone=-0.2, roll=-34).egg((0.6, 8.6, 11.4), (2.2, 0.5, 1.2), "fish", tone=-0.4)
    skull(s, h_, (6.6, 6.2, 5.8), (2.2, 2.1, 1.7), -1.4, 1.0)
    beard(s, n_, ((-5.4, -6.6, 1.8), (-3.4, -8.4, 2.0), (-1.1, -9.2, 2.1), (1.1, -9.2, 2.1), (3.4, -8.4, 2.0), (5.4, -6.6, 1.8)), root=4.2, belly=7.0, tip=0.7, tone=0.5)
    s.group(h_, 0.7); [s.bent((x * 0.5, 7.6, -3.2, 1.3), (x * 3.4, 7.4, -3.5, 1.5), (x * 6.4, 5.0, -4.8, 0.5), "hair", tone=0.9) for x in (-1, 1)]; [s.bent((x * 1.4, 6.6, 2.0, 0.8), (x * 3.2, 6.7, 2.7, 1.0), (x * 5.6, 5.0, 1.6, 0.4), "hair", tone=0.7) for x in (-1, 1)]
    s.group(h_, 1.4); s.disc((0, -2.0, 3.4), 9.8, 1.0, "oil", hang=2.6, pitch=-4, tone=0.3).egg((0, -0.8, 4.2), (6.9, 6.6, 5.4), "oil", tone=0.4); s.group(h_, 0.3); s.ring((0, -0.8, 4.6), 6.9, 0.6, "oil", tone=-1.4, pitch=-8)
    o.eyes("shine", 2.8, 0.0, iris="#3a5a7a"); o.at(b, (-6.8, 11.2, 10.4), "#2a2a48")
    return o, dict(face=ROSY, skin=SKIN, hair=STONEHAIR, oil=ramp("7a4426 a8642a d8942e f6ba3c ffd858 ffee8c fffac8"), fish=ramp("2c3a5a 3e5676 577a96 7a9fb4 a4c4cc d0e4e0 f4fbf4"), blue=BLUE, boot=BOOT)


def agnete(way="front", pose=None):
    """She who knows every herb and has read every book, and brings them all: a tower of books with curls on top."""
    o = One(way, (0, 1.4, 20.4), pose=pose, size=0.84, big=0.98, nod=-14, roll=5); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.6, 3.6, 1.2), (2.0, 3.0, 1.5), "boot", tone=1.0) for x in (-1, 1)]
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.2, 8.0), (2.8, 8.0), (7.6, 6.6), (12.0, 5.0), (15.6, 4.4), (17.2, 2.8)], "moss", tex=folds(8, 1.0, 10))
    for x in (-1, 1): o.sleeve(x, (x * 3.8, -0.2, 14.8, 2.5), (x * 8.0, 1.6, 10.8, 2.7), (x * 5.4, 6.4, 6.4, 2.1), "moss", tex=cuff())
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 4.6, 8.4, 5.8), (1.8, 1.7, 1.6), "skin", tone=0.4) for x in (-1, 1)]; s.group(b, 1.2); s.turned((0, 0.2, 0), [(11.0, 6.0), (13.6, 5.4), (16.6, 3.8)], "honey", tone=0.3, tex=lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 9 + 40, 2) < 0.7, -0.8, 0.1))
    s.group(b, 0.2)
    for k, (c, w, x, t_) in enumerate((("rust", 4.8, 0.0, 8), ("blue", 4.2, 0.6, -8), ("red", 4.8, -0.4, 5), ("teal", 3.8, 0.6, -12))): z = 7.6 + 2.9 * k; s.box((x, 7.4, z), (w, 3.0, 1.42), c, soft=0.3, tone=0.6, yaw=t_); [s.box((x + m * w * 0.62, 7.5, z), (0.45, 3.1, 1.46), "gold", soft=0.1, tone=0.8, yaw=t_) for m in (-1, 1)]
    s.box((0.6, 7.2, 18.0), (3.5, 2.6, 0.5), "cream", soft=0.2, tone=1.0, yaw=-12)
    skull(s, h_, (6.4, 6.1, 5.8), (1.4, 1.3, 1.1), -1.6, 0, 2.2)
    s.group(h_, 0.9); s.egg((0, -1.4, 1.6), (7.6, 6.6, 6.6), "hair").egg((0, 6.8, -2.0), (5.6, 5.6, 5.4), "hair", op=CUT, k=0.6)
    for k in range(26):
        a, e = k * 2.39996, math.asin(1 - 2 * (k + 0.5) / 26); q = (8.0 * math.cos(e) * math.sin(a), 6.6 * math.cos(e) * math.cos(a) - 1.4, 6.6 * math.sin(e) + 2.2)
        if q[1] > 1.6 and abs(q[0]) < 5.6 and q[2] < 3.0: continue
        s.egg(q, (2.5, 2.5, 2.4), "hair", tone=0.4 * (k % 3 - 1))
    s.group(h_, 0.3); s.limb((4.4, 1.6, 9.0, 0.45), (9.0, 1.0, 11.4, 0.45), "wood", tone=1.6).egg((10.4, 0.8, 12.2), (2.0, 0.8, 1.0), "white", tone=0.8, roll=-28)
    o.eyes("glasses", 2.7, -0.2, iris="#7a4a3a"); [o.spot("blush", x * 4.6, -3.2, "#e88a66") for x in (-1, 1)]; o.spot("smile", 0.4, -4.2, "#9a4a3e")
    return o, dict(face=TAN, skin=TAN, hair=ramp("5a5470 78728c 9c96aa bcb8c6 d8d4dc eeebee ffffff"), moss=MOSS, honey=MUSTARD, boot=BOOT, rust=RUST, blue=BLUE, red=RED, teal=TEAL, gold=BRASS, cream=CREAM, wood=WOOD, white=CREAM)


def magnus(way="front", pose=None):
    """The captain without a ship: shoulders like a door, a hat like a ship, a beard like the sea at night, and a parrot who does the talking."""
    o = One(way, (0, 2.4, 24.0), pose=pose, size=0.80, big=1.0, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 1.2); f = o.foot(-1); s.at(f).limb((*f.back(b((-3.4, 0, 9.0))), 3.0), (-3.6, 0.4, 3.0, 2.8), "cream", tone=0.2).egg((-3.8, 1.8, 2.0), (3.0, 4.0, 2.4), "boot", tone=1.0); f = o.foot(1); s.at(f).limb((*f.back(b((3.4, 0, 9.0))), 3.0), (3.4, 0.2, 6.4, 2.4), "cream", tone=0.2).limb((3.4, 0.2, 5.6, 1.5), (3.4, 0.2, 0.6, 1.0), "wood", tone=0.9)
    s.group(b, 3.0); s.turned((0, 0, 0), [(4.6, 8.0), (6.4, 7.6), (10.0, 6.0), (15.0, 7.4), (19.0, 7.8), (21.6, 4.6)], "navy", tex=folds(6, 0.9, 11)); s.egg((0, 9.6, 5.6), (4.6, 7.4, 9.6), "navy", op=CUT, k=0.6)
    s.group(b, 1.0); s.turned((0, 0, 0), [(7.0, 5.6), (10.0, 5.2), (16.0, 6.0), (20.0, 4.0)], "red", tone=0.4); s.group(b, 0.4); s.ring((0, 0.2, 10.2), 5.7, 1.0, "boot", tone=1.0, narrow=0.92); s.box((0, 6.0, 10.2), (1.8, 0.9, 1.6), "brass", soft=0.4, tone=0.9)
    s.group(b, 1.8)
    o.sleeve(-1, (-7.0, -0.4, 19.0, 3.7), (-11.4, 0.6, 14.4, 3.6), (-9.6, 4.0, 10.6, 2.9), "navy", True); o.sleeve(1, (7.0, -0.4, 19.0, 3.7), (11.4, 0.6, 14.4, 3.6), (9.6, 4.0, 10.6, 2.9), "navy", True)
    s.group(b, 0.5); [s.at(o.wrist(x)).ring((x * 9.9, 3.4, 11.4), 2.7, 1.2, "red", tone=0.6, pitch=36, roll=x * -18).at(b).egg((x * 7.4, 0.2, 21.6), (3.6, 3.0, 1.4), "brass", tone=0.8, roll=x * 22) for x in (-1, 1)]; [s.at(o.wrist(x)).egg((x * 9.0, 5.4, 8.6), (2.3, 2.1, 2.2), "skin", tone=0.4) for x in (-1, 1)]; s.at(b); [s.egg((x * 4.4, 6.6 - 0.1 * z, 9.0 + 2.6 * z), (0.7, 0.6, 0.7), "brass", tone=1.2) for x in (-1, 1) for z in (1, 2, 3)]
    skull(s, h_, (6.6, 6.2, 5.9), (2.0, 1.9, 1.6), -1.4, 1.0)
    s.group(h_, 0.8); s.egg((0, -1.2, 0.4), (7.2, 6.4, 6.0), "hair").egg((0, 6.6, -2.0), (6.2, 5.8, 5.4), "hair", op=CUT, k=0.6)
    beard(s, n_, ((-5.8, -8.4, 2.0), (-3.6, -11.4, 2.2), (-1.2, -12.8, 2.3), (1.2, -12.8, 2.3), (3.6, -11.4, 2.2), (5.8, -8.4, 2.0)), root=4.3, belly=7.6, tip=0.62, tone=0.7)
    s.group(h_, 0.7); [s.bent((x * 0.5, 7.7, -3.1, 1.3), (x * 3.8, 7.4, -3.2, 1.5), (x * 8.0, 5.0, -1.6, 0.5), "hair", tone=1.2) for x in (-1, 1)]; [s.bent((x * 1.4, 6.6, 1.9, 0.8), (x * 3.2, 6.7, 2.6, 1.0), (x * 5.6, 5.0, 1.8, 0.4), "hair", tone=0.6) for x in (-1, 1)]
    s.group(h_, 1.6); s.bent((-13.0, 1.4, 2.6, 0.9), (0, 3.4, 7.6, 4.4), (13.0, 1.4, 2.6, 0.9), "navy", tone=0.2).egg((0, 3.2, 9.6), (5.4, 2.0, 3.6), "navy", tone=0.2)
    s.group(h_, 0.3); s.bent((-13.2, 1.2, 3.6, 0.7), (-7.6, 3.4, 9.4, 0.8), (0, 3.6, 13.4, 0.9), "brass", tone=1.0).bent((13.2, 1.2, 3.6, 0.7), (7.6, 3.4, 9.4, 0.8), (0, 3.6, 13.4, 0.9), "brass", tone=0.6); s.egg((0, 7.4, 7.6), (1.9, 0.9, 1.7), "cream", tone=1.0).limb((-1.0, 7.4, 6.0, 0.6), (1.0, 7.4, 6.0, 0.6), "cream", tone=1.0); [s.egg((x * 0.8, 8.4, 7.8), (0.45, 0.4, 0.5), "navy", tone=-2.4, k=0) for x in (-1, 1)]
    s.group(b, 0.8); s.egg((14.0, 2.6, 24.8), (2.8, 2.8, 3.8), "parrot", tone=0.8).egg((13.6, 4.0, 29.4), (2.5, 2.5, 2.4), "parrot", tone=1.0).limb((14.6, 0.4, 22.6, 1.7), (15.8, -1.4, 15.6, 0.9), "parrot", tone=0.4); s.group(b, 0.3); s.egg((12.8, 6.6, 28.8), (1.0, 1.4, 1.3), "honey", tone=1.2).egg((16.2, 2.8, 24.2), (1.1, 2.2, 3.2), "teal", tone=1.4); o.at(b, (12.2, 6.0, 30.2), "#2a1826"); o.at(b, (14.8, 6.0, 30.2), "#2a1826")
    o.eyes("shine", 2.8, -0.1, iris="#3a5a6a"); return o, dict(face=TAN, skin=TAN, hair=COAL, navy=ramp("232650 2e3568 3e4a86 5468a4 7690c0 a2b8da d6e2f0"), red=RED, cream=CREAM, brass=BRASS, boot=BOOT, wood=WOOD, parrot=ramp("5b1438 8a1c3c c4303a ea4a3e fa6a4c ff9468 ffc49c"), teal=TEAL, honey=MUSTARD)


def nils(way="front", pose=None):
    """The lamplighter: a boy under a straw hat as wide as he is tall, with a light on a long pole."""
    o = One(way, (0, 1.2, 18.6), pose=pose, size=0.80, big=1.02, nod=-20); s, b, h_, n_ = o.s, o.body, o.head, o.neck; straw = lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * 0.62 + 40, 2.0) < 0.9, -0.6, 0.2)
    s.group(b, 1.0); [s.at(o.foot(x)).limb((*o.foot(x).back(b((x * 2.7, 0, 7.0))), 2.6), (x * 3.0, 0.2, 3.4, 2.7), "blue", tone=0.4).egg((x * 3.2, 1.8, 1.3), (2.2, 3.4, 1.5), "skin", tone=0.2) for x in (-1, 1)]; s.group(b, 0.4); [s.at(o.foot(x)).ring((x * 3.0, 0.2, 3.4), 2.4, 0.8, "blue", tone=1.8) for x in (-1, 1)]
    s.group(b, 1.8); s.turned((0, 0, 0), [(5.4, 5.2), (8.0, 5.0), (12.0, 4.4)], "blue", tone=0.4).turned((0, 0, 0), [(11.0, 4.3), (14.4, 3.8), (15.6, 2.6)], "cream", k=0.4)
    o.sleeve(-1, (-3.4, 0, 13.4, 2.3), (-7.0, 0.8, 10.4, 2.4), (-6.0, 3.8, 7.8, 1.8), "cream", True, tex=cuff()); o.sleeve(1, (3.4, 0, 13.4, 2.3), (7.4, 1.4, 11.6, 2.4), (8.4, 4.4, 12.4, 1.8), "cream", tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-5.6, 4.8, 6.8), (1.8, 1.7, 1.7), "skin", tone=0.4).at(o.wrist(1)).egg((8.6, 5.6, 12.8), (1.8, 1.7, 1.8), "skin", tone=0.4).at(b); [s.limb((x * 2.6, 4.3, 14.4, 0.8), (x * 2.4, 5.2, 9.6, 0.8), "blue", tone=1.0) for x in (-1, 1)]; s.box((0, 5.0, 8.4), (2.2, 0.8, 1.8), "blue", soft=0.3, tone=1.4)
    s.group(o.grip(1), 0.3); s.limb((7.6, 6.6, 2.0, 0.8), (12.0, 4.4, 31.0, 0.7), "wood", tone=1.0).bent((12.0, 4.4, 31.0, 0.7), (13.6, 4.4, 34.4, 0.7), (16.0, 4.4, 33.0, 0.6), "boot", tone=1.4); s.group(o.grip(1), 0.3); s.disc((16.2, 4.4, 31.6), 2.4, 0.7, "brass", tone=0.4).egg((16.2, 4.4, 28.8), (2.2, 2.0, 2.4), "lamp", tone=1.6).disc((16.2, 4.4, 26.4), 2.2, 0.6, "brass", tone=0.4)
    skull(s, h_, (6.6, 6.2, 5.9), (0.9, 0.9, 0.7), -1.9, 1.0, 2.6)
    s.group(h_, 0.8); s.egg((0, -0.8, 0.8), (7.2, 6.6, 6.2), "hair").egg((0, 6.6, -2.6), (6.0, 5.8, 5.6), "hair", op=CUT, k=0.6); [s.bent((x, 5.6, 4.0, 1.5), (x * 1.06, 6.9, 2.2, 1.5), (x * 1.25 + 0.6, 6.7, 0.2, 0.4), "hair", tone=0.6) for x in (-4.4, -1.8, 1.0, 3.6)]
    s.group(h_, 1.4); s.disc((0, -1.6, 4.6), 12.6, 0.8, "straw", hang=1.6, pitch=-8, tone=0.3, tex=straw).egg((0, -1.6, 5.8), (6.4, 6.0, 4.6), "straw", tone=0.5, tex=lambda p, n, a: np.where(np.mod(p[:, 2] * 0.8 + 40, 2.0) < 0.9, -0.5, 0.2)); s.group(h_, 0.3); s.ring((0, -1.5, 6.0), 6.5, 0.95, "red", pitch=-8, tone=0.6)
    o.eyes("big", 2.9, -1.1, iris="#4a7a9a"); [o.spot("blush", x * 4.6, -3.2, "#f59a82") for x in (-1, 1)]; o.spot("smile", 0.4, -4.1, "#b0564c")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, blue=BLUE, cream=CREAM, wood=WOOD, boot=BOOT, brass=BRASS, lamp=ramp("c06a2a e08a34 f8b048 ffd060 ffe88c fff8c4 ffffee"), straw=ramp("7a5232 a87c42 cfa455 ebc870 fae296 fff2be fffbe0"), red=RED)


def dagny(way="front", pose=None):
    """She who goes down first: a pack twice her size with everything one could need below, and rope for the rest."""
    o = One(way, (0, 3.0, 17.4), pose=pose, size=0.82, big=1.0, nod=-16); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.4, 1.8, "boot", (3.0, 4.2, 2.6), "leather", 6.4, 3.0)
    s.group(b, 2.4); s.turned((0, 0.4, 0), [(4.2, 6.4), (6.0, 6.6), (9.0, 5.8)], "teal", tone=0.4, tex=folds(6, 0.8, 9)).turned((0, 0.4, 0), [(8.4, 5.7), (13.6, 4.8), (15.4, 3.2)], "cream", tone=1.0, k=0.4)
    o.sleeve(-1, (-4.0, 0, 13.0, 2.6), (-8.0, 1.4, 10.0, 2.7), (-7.0, 4.6, 7.4, 2.2), "cream", True, tex=cuff()); o.sleeve(1, (4.0, 0, 13.0, 2.6), (8.2, 1.4, 10.6, 2.7), (6.6, 5.4, 10.6, 2.1), "cream", tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-6.6, 5.6, 6.4), (2.0, 1.9, 1.9), "skin", tone=0.4).at(o.wrist(1)).egg((5.4, 6.8, 11.0), (1.9, 1.7, 1.8), "skin", tone=0.4); s.group(b, 0.3); [s.limb((x * 3.4, 4.0, 14.6, 0.9), (x * 4.2, 5.4, 8.0, 0.9), "boot", tone=1.2) for x in (-1, 1)]; s.ring((0, 0.6, 7.6), 6.0, 0.8, "boot", tone=1.0, narrow=0.92); s.box((0, 6.7, 7.6), (1.4, 0.8, 1.2), "brass", soft=0.3, tone=0.8)
    s.group(o.grip(-1), 0.8); [s.ring((-6.8, 3.0, 5.2), r, 0.8, "honey", tone=0.4 + 0.3 * k, roll=70, pitch=0, yaw=-24) for k, r in enumerate((3.2, 2.2))]
    s.group(b, 2.0); s.egg((0, -8.0, 14.0), (9.2, 5.6, 10.0), "pack", tone=0.2).egg((0, -8.0, 23.0), (8.0, 5.0, 4.6), "pack", tone=0.4)
    s.group(b, 0.8); s.limb((-9.4, -7.6, 28.6, 2.9), (9.4, -7.6, 28.6, 2.9), "red", tone=0.4, tex=rings(5, 1.0, 0.24)); s.limb((-8.6, -7.0, 4.6, 2.3), (8.6, -7.0, 4.6, 2.3), "blue", tone=0.4, tex=rings(5, 1.0, 0.24)); s.group(b, 0.3); [s.bent((x * 4.6, -2.6, 27.6, 0.7), (x * 5.2, -13.0, 18.0, 0.7), (x * 4.6, -12.0, 6.0, 0.7), "boot", tone=1.0) for x in (-1, 1)]
    s.disc((10.6, -5.4, 15.4), 4.0, 0.7, "iron", tone=1.0, pitch=-70, yaw=34).limb((10.8, -5.4, 19.0, 0.7), (11.0, -5.8, 24.0, 0.6), "iron", tone=0.4); s.limb((-10.4, -5.0, 9.0, 0.8), (-11.0, -5.6, 27.0, 0.8), "wood", tone=1.0).bent((-14.6, -5.6, 24.6, 0.5), (-11.0, -5.6, 28.0, 1.2), (-6.8, -5.8, 26.0, 0.5), "iron", tone=0.8)
    skull(s, h_, (6.7, 6.3, 6.0), (1.3, 1.2, 1.0), -1.7, 1.0, 2.6)
    s.group(h_, 0.8); s.egg((0, -0.9, 0.8), (7.3, 6.7, 6.3), "hair", tex=grain(1.1, 0.7)).egg((0, 6.6, -2.2), (6.1, 5.7, 5.5), "hair", op=CUT, k=0.6); [s.bent((x * 0.5, 4.8, 5.4, 1.5), (x * 4.4, 5.8, 3.2, 1.6), (x * 7.0, 2.6, -2.6, 0.9), "hair", tone=0.4) for x in (-1, 1)]
    for x in (-1, 1): s.group(n_, 0.5); [s.egg((x * q[0], q[1], q[2]), (2.2 - 0.14 * k, 2.1 - 0.14 * k, 1.8), "hair", tone=0.6 - 0.6 * (k % 2)) for k, q in enumerate(((6.4, 0.6, -2.8), (7.0, 3.0, -5.2), (6.4, 5.0, -7.6), (5.6, 5.8, -9.8)))]; s.egg((x * 5.2, 6.0, -11.6), (1.3, 1.2, 1.2), "teal", tone=1.0)
    s.group(h_, 0.9); s.egg((0, -0.6, 2.8), (7.6, 7.0, 6.2), "leather", tone=0.4).box((0, 0, -3.6), (12, 12, 6.6), "leather", op=CUT, k=0.3, soft=0.4); s.group(h_, 0.4); s.ring((0, -0.4, 3.0), 7.4, 0.9, "boot", tone=1.0, pitch=-6); s.limb((0, 6.8, 5.0, 2.1), (0, 8.4, 5.8, 2.3), "brass", tone=0.6).egg((0, 9.2, 6.2), (1.8, 1.4, 1.8), "lamp", tone=1.8)
    o.eyes("big", 2.9, -1.0, iris="#5a7a4a"); [o.spot("blush", x * 4.7, -3.1, "#f5907a") for x in (-1, 1)]; o.spot("grin", 0.4, -4.2, "#a8453f")
    return o, dict(face=ROSY, skin=SKIN, hair=ramp("4d1b28 74292a a03e2c c75d34 e38548 f5ae6c fcd6a0"), teal=TEAL, cream=CREAM, leather=LEATHER, pack=ramp("45302e 664438 8a6040 ae8250 cda56a e6c88e f8e6ba"), boot=BOOT, brass=BRASS, honey=MUSTARD, red=RED, blue=BLUE, iron=IRON, wood=WOOD, lamp=ramp("c06a2a e08a34 f8b048 ffd060 ffe88c fff8c4 ffffee"))


def old(which):
    """The figures the game has today, to stand beside: the explorer from three sides (0 to 2) and the old man of the Blushgrove (3)."""
    import bases as B
    f = B.old_man() if which == 3 else B.explorer(which); R = max(r for r, c in f); m = (min(c for r, c in f) + max(c for r, c in f)) // 2; return {(r - R - 1, c - m): tuple(int(t[i:i + 2], 16) for i in (1, 3, 5)) if isinstance(t, str) else t for (r, c), t in f.items()}


PEOPLE = dict(explorer=explorer, holger=holger, liv=liv, ulf=ulf, gudrun=gudrun, villads=villads, knud=knud, rune=rune, stranger=stranger, tilde=tilde, ebbe=ebbe, rosa=rosa, signe=signe, mikkel=mikkel, birger=birger, agnete=agnete, magnus=magnus, nils=nils, dagny=dagny)


def show(cells, path, k=12, cell=34, high=42, dim=0.8, across=9):
    """Pictures of people on the boards of the hall, each with its shade."""
    from PIL import Image
    import tavern as V
    rows = [cells[i:i + across] for i in range(0, len(cells), across)]; w, h = cell * max(map(len, rows)), high * len(rows); yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * dim
    for q, row in enumerate(rows):
        for i, f in enumerate(row):
            if not f: continue
            x0, y0 = cell * i + cell // 2, high * (q + 1) - 6; low = [c for r, c in f if r > -9]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
            for r in range(-4, 4):
                for c in range(-18, 19):
                    if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1 and 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.60
            for (r, c), t in f.items():
                if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = t
    Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0).save(path)


def mirrored(im): return {(r, -1 - c): t for (r, c), t in im.items()}


HALL = [                                                                                                          # who stands where in the hall of an evening: (who, from which side, mirrored, column, row of the feet, the row the bar hides them from)
    ("holger", "front", 0, 432, 124, 115), ("birger", "side", 0, 396, 166, None), ("ulf", "back", 0, 452, 166, None), ("gudrun", "side", 0, 517, 236, None), ("knud", "side", 1, 566, 236, None), ("liv", "side", 0, 497, 212, None),
    ("explorer", "side", 1, 519, 286, None), ("tilde", "front", 0, 545, 262, None), ("villads", "front", 0, 590, 214, None), ("ebbe", "front", 0, 571, 296, None), ("rosa", "front", 0, 593, 268, None), ("rune", "side", 0, 391, 214, None),
    ("stranger", "front", 0, 404, 304, None), ("signe", "side", 0, 428, 232, None), ("agnete", "side", 0, 503, 156, None), ("magnus", "front", 0, 614, 246, None), ("mikkel", "front", 0, 476, 296, None), ("dagny", "side", 1, 446, 298, None)]


def hall(path, who=HALL, box=(378, 82, 636, 312), k=7, size=1.0):
    """The hall by evening, the game's own picture of it, with people in it, each in the light of the place."""
    from PIL import Image, ImageFilter
    src = Image.open(os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "shots", "tavern", "whole", "evening.png")).convert("RGB"); im = np.asarray(src, float).copy(); soft = np.asarray(src.filter(ImageFilter.GaussianBlur(16)), float); level = np.clip(soft.mean(-1) / 66.0, 0.62, 1.06)
    for name, way, flip, x, y, hid in sorted(who, key=lambda q: q[4]):
        o, dress = PEOPLE[name](way); f = o.draw(dress); f = mirrored(f) if flip else f; low = [c for r, c in f if r > -9]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1; l = level[min(y, 831), x]
        if hid is None:
            for r in range(-4, 4):
                for c in range(-22, 23):
                    if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1: im[y + r, x + c] *= 0.60
        for (r, c), t in f.items():
            if hid is None or y + r < hid: im[y + r, x + c] = np.array(t) * l * (1.02, 0.96, 0.88)
    a, b, c, d = box; out = np.clip(im[b:d, a:c], 0, 255).astype(np.uint8); Image.fromarray(out).resize(((c - a) * k, (d - b) * k), 0).save(path)


NAMES = dict(holger="Holger", liv="Liv", ulf="Ulf", gudrun="Gudrun", knud="Knud", villads="Villads", ebbe="Ebbe", rosa="Rosa", tilde="Tilde", rune="Rune", signe="Signe", stranger="The Stranger", mikkel="Mikkel", birger="Birger", agnete="Agnete", magnus="Magnus", nils="Nils", dagny="Dagny")


def sheet(path, k=7, cell=36, high=49):
    """Everybody on one sheet: the player from three sides and in three more coats, then each of the others from the front and turned."""
    from PIL import Image, ImageDraw, ImageFont
    import tavern as V
    cells, words = [], []
    for n, (way, kw) in enumerate((("front", {}), ("side", {}), ("back", {}), ("front", dict(coat=MOSS, mitts=LEATHER, roll=BLUE)), ("front", dict(coat=MUSTARD, scarf=TEAL, mitts=TEAL)), ("front", dict(coat=PLUM, scarf=MUSTARD, mitts=MUSTARD, roll=TEAL)))): o, dress = explorer(way, **kw); cells.append((n, 0, o.draw(dress)))
    words += [("You", 1.5, 0), ("or in another coat", 4.5, 0)]
    for q, (n, label) in enumerate(NAMES.items()):
        for m, way in enumerate(("front", "side")): o, dress = PEOPLE[n](way); cells.append((2 * (q % 3) + m, 1 + q // 3, o.draw(dress)))
        words.append((label, 2 * (q % 3) + 1, 1 + q // 3))
    w, h = cell * 6, high * 7 + 5; yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * 0.70
    for cx, cy, f in cells:
        x0, y0 = cell * cx + cell // 2, high * (cy + 1) - 5; low = [c for r, c in f if r > -9]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
        for r in range(-4, 4):
            for c in range(-20, 21):
                if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1 and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.58
        for (r, c), t in f.items():
            if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = t
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0); d = ImageDraw.Draw(big); font = ImageFont.truetype(os.path.join(os.path.dirname(os.path.dirname(HERE)), "assets", "fonts", "Tiny5.ttf"), 40)
    for t, cx, cy in words: x, y = cell * cx * k, (high * (cy + 1) - 1) * k; q = d.textlength(t, font=font); d.text((x - q / 2 + 3, y + 3 - 8), t, font=font, fill="#1c1118"); d.text((x - q / 2, y - 8), t, font=font, fill="#f6e3b8")
    big.save(path)


if __name__ == "__main__":
    if sys.argv[2] == "hall": hall(sys.argv[1], k=int(sys.argv[3]) if len(sys.argv) > 3 else 7); sys.exit()
    if sys.argv[2] == "sheet": sheet(sys.argv[1]); sys.exit()
    names = sys.argv[2].split(","); cells = []
    for n in names:
        for way in ("front", "side", "back"): o, dress = PEOPLE[n](way); cells.append(o.draw(dress))
    show(cells, sys.argv[1], int(sys.argv[3]) if len(sys.argv) > 3 else 14, across=6)
