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
    our right; lift: how high off the floor; lean: towards us; look, nod, tip: how the head is turned, bowed and laid over; beat: where they are in a small round of their own (0 to 1): what hangs loose moves with it; own: at their own work; far: how much further than their arm is long a hand may go; stance: how far apart their feet are set, for a blow; twist: how far their body is turned from the way they look.
    """
    def __init__(self, step=None, hands=None, holds=None, roll=0.0, lift=0.0, lean=0.0, look=0.0, nod=0.0, tip=0.0, beat=0.0, own=False, eyes=None, mouth=None, sit=False, low=0.0, far=1.0, stance=0.0, twist=0.0): self.far, self.stance, self.twist = far, stance, twist; self.step, self.hands, self.holds, self.roll, self.lift, self.lean, self.look, self.nod, self.tip, self.beat, self.own, self.eyes, self.mouth, self.sit, self.low = step, hands or {}, holds or {}, roll, lift, lean, look, nod, tip, beat, own, eyes, mouth, sit, low


STAND = Pose()
BLADE = ramp("3a4058 565e7a 7c86a0 a2adc0 c6d0dc e4ebf0 ffffff")
def unit(v): return v / (np.linalg.norm(v) + 1e-9)
def swung(p, a, deg): """A place swung about the line through another from side to side, as an arm is."""; c, d = math.cos(math.radians(deg)), math.sin(math.radians(deg)); q = p - a; return a + np.array([q[0], q[1] * c - q[2] * d, q[1] * d + q[2] * c])


ZOOM = 1.0                                                                                                         # how large they are made: larger for a portrait (little_faces.py)


# The colours of eyes: the colour itself, and a very, very dark one of the same kind in place of black (the owner, 24 December 2026: "same darkness perhaps, but we can try different colors", "not COMPLETELY black"). All are as dark as each other (0.49 and 0.30 in OKLab's lightness), so nobody's stare is harder than another's.
IRIS = dict(brown=("#8a5530", "#412614"), copper=("#983f29", "#43241c"), amber=("#835300", "#3d290f"), olive=("#5e651c", "#2d3111"), green=("#2a6f3e", "#1a3520"), teal=("#036d6d", "#023535"), blue=("#1c62a0", "#192f46"), indigo=("#5054a7", "#282b47"),
            violet=("#704899", "#342742"), plum=("#8f3e68", "#412331"), grey=("#5c5e6a", "#2c2d35"))
# An eye, told in pixels from where the head has it: (down, outwards, colour); outwards is towards the temple, or, from a side, away from the nose. "own" and "deep" are the person's colour and its very dark one, None what eyes(low=…) says. far: how the far one looks from a side, if not like the near one; shine: in which row the pixel further left is white, in both eyes alike, since the light comes from there.
EYE = dict(three=dict(near=((-1, 0, "#ffffff"), (0, 0, "#2a1826"), (1, 0, None))),                                       # Holger's and the other big beards', which the owner calls perfect
           wide=dict(near=((-1, 0, "deep"), (0, 0, "own"), (-1, 1, "#fff1d8"), (0, 1, "#ffffff"))),                      # his 22: the white beside the colour; an open look, for most
           round=dict(near=((-1, 0, "deep"), (-1, 1, "deep"), (0, 0, "own"), (0, 1, "own")), far=((-1, 0, "#ffffff"), (0, 0, "deep")), shine=-1),     # his 25: two by two, with a shine; for those with something up their sleeve
           none=dict(near=()))


class One:
    """Somebody from one side: their body's frame, their head's, turned up a little to whoever looks down on them, and the frame of what hangs from it; and what is set by hand on their face. gait: how long their step is, how high the foot, how far they bob and roll with it, and how their arms swing."""
    def __init__(self, way="front", head=(0, 2.0, 18.0), size=1.0, big=1.0, nod=-20.0, roll=0.0, look=0.0, pose=None, gait=(2.6, 2.0, 0.9, 4.0, 24.0)):
        size *= ZOOM; p = self.pose = pose or STAND; a, b = TURN[way]; a += p.twist; b += (look + p.look) * (-1 if way == "back" else 1); self.way, self.s, self.size, self.gait, self.yaw = way, Sculpt(), size, gait, a; back = way == "back"; sway, up = p.roll, p.lift
        if p.step is not None: f = 2 * math.pi * p.step; sway += gait[3] * math.sin(f); up += gait[2] * abs(math.sin(f))
        self.fit, self.painted, self.low, self.turned, self.eye, self.up, self.tilt = {}, 0, "#5a3550", False, "three", 0, 0; self.real = tuple; self.body = Frame(at=(0, 0, up * size), axes=turn(0, p.lean, sway) @ turn(a), big=size); at = self.body((head[0], head[1], head[2] - p.low)); self.over = np.array(head, float); self.k = big
        self.rest = Frame(at=Frame(at=(0, 0, 0), axes=turn(a), big=size)(head), axes=tilt(4.0 if back else nod) @ turn(b, 0, roll), big=size * big)      # the head while they stand still: a face is laid out on it once and moves as one (draw)
        self.head = Frame(at=at, axes=turn(0, 0, sway * 0.35) @ tilt((4.0 if back else nod) + p.nod) @ turn(b, 0, roll + p.tip), big=size * big); self.neck = Frame(at=at, axes=turn(0, 0, sway * 0.35) @ tilt(0 if back else (nod + p.nod) * 0.5) @ turn(b), big=size * big); self.marks, self.moved, self.bends, self.palms, self.arms = [], {-1: np.zeros(3), 1: np.zeros(3)}, {m: (np.zeros(3), np.eye(3)) for m in (-1, 1)}, {}, {}

    def wave(self, n=0.0, much=1.0): """How far what hangs loose has blown to one side or the other: nothing at the beginning of the round."""; return much * (math.sin(2 * math.pi * (self.pose.beat + n)) - math.sin(2 * math.pi * n))

    def foot(self, k):
        """A foot's frame: on the floor, turned as the body is, put forward and lifted as they walk."""
        p = self.pose; d = np.zeros(3)
        if p.step is not None: f = 2 * math.pi * p.step + (0 if k > 0 else math.pi); d = np.array(dict(front=(0, 1, 0), back=(0, -1, 0), side=(1, 0.3, 0), west=(-1, 0.3, 0))[self.way], float) * self.gait[0] * math.cos(f); d[2] = self.gait[1] * max(0.0, math.sin(f))
        elif p.sit: d = turn(self.yaw) @ np.array([0, 3.4, 1.6])
        elif p.stance: d = np.array(dict(front=(0.5 * k, k, 0), back=(0.5 * k, -k, 0), side=(-k, 0.3 * k, 0), west=(-k, -0.3 * k, 0))[self.way], float) * p.stance
        else: d[2] = p.lift
        return Frame(at=d * self.size, axes=turn(self.yaw), big=self.size)

    def target(self, name, k, a):
        """Where a hand goes to: a place of the body, or a name and how far off that place; or ("seen", (x, y, how near us)): where it is to be seen, from their feet."""
        off = np.zeros(3)
        if not isinstance(name, str) and name[0] == "seen": x, y, near = name[1]; return self.body.back(np.array([x, near, DEEP * near - y]))
        if not isinstance(name, str) and isinstance(name[0], str): name, off = name[0], np.array(name[1], float)
        if not isinstance(name, str): return np.array(name, float)
        h, b = self.over, self.k; return off + np.array(dict(mouth=(k * 1.4, h[1] + 7.6 * b, h[2] - 4.6 * b), beard=(k * 1.6, h[1] + 9.4 * b, h[2] - 9.0 * b), brow=(k * 5.0, h[1] + 6.4 * b, h[2] + 1.6 * b), chest=(k * 2.6, 8.6, a[2] - 4.6), belly=(k * 3.4, 9.4, a[2] - 7.0), table=(k * 4.8, 10.0, a[2] - 6.0), up=(a[0] + k * 3.4, a[1] + 1.6, a[2] + 11.0), wave=(a[0] + k * 6.8, a[1] + 1.4, a[2] + 7.0), wide=(a[0] + k * 8.4, 5.0, a[2] - 2.0), give=(k * 3.4, 12.0, a[2] - 4.0), hip=(k * 6.0, 1.6, a[2] - 7.4))[name], float)

    def _reach(self, k, a, e, w, free):
        a, e, w = (np.array(q[:3], float) for q in (a, e, w)); p = self.pose
        if k in p.hands:
            t = self.target(p.hands[k], k, a); l1, l2 = np.linalg.norm(e - a), np.linalg.norm(w - e); d = t - a; far = np.linalg.norm(d); most = (l1 + l2) * 1.16 * p.far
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
        self.s.part = "body"
        for k, what in self.pose.holds.items():
            f = Frame(at=self.palms[k], within=self.body, axes=turn(0, 0, 0)); s = self.s
            if what == "mug": s.group(f, 0.4); s.turned((0, 1.4, 0), [(-2.2, 2.0), (2.0, 2.1)], "_mug", tone=0.4).ring((k * 2.4, 1.4, -0.2), 1.3, 0.55, "_mug", tone=0.2, pitch=90); s.egg((0, 1.4, 2.4), (2.4, 2.3, 1.5), "_foam", tone=0.6, k=0)
            elif what == "cloth": s.group(f, 0.8); s.egg((0, 1.6, 0.4), (2.6, 1.6, 1.8), "_foam", tone=0.0).limb((0.8, 1.6, -1.0, 1.4), (1.6, 1.6, -4.0, 0.9), "_foam", tone=-0.3)
            elif what == "cup": s.group(f, 0.3); s.turned((0, 1.6, 0), [(-1.2, 1.1), (1.2, 1.9)], "_foam", tone=0.4)
            elif what == "sword": s.group(f, 0.25); s.limb((0, 1.8, 1.0, 1.0), (k * 1.2, 4.0, 13.0, 0.75), "_steel", tone=0.9); s.limb((-2.3, 1.8, 0.9, 0.8), (2.3, 1.8, 0.9, 0.8), "_gold", tone=0.6).limb((0, 1.6, 0.4, 0.7), (0, 1.2, -2.4, 0.8), "_mug", tone=-0.4)
            elif what == "coin": s.group(f, 0.2); s.disc((0, 1.8, 2.2), 1.7, 0.6, "_gold", pitch=-70, tone=1.4)

    def on(self, x, z, r, head=None):
        """Where on the face something is seen, as (row, column) not yet cut to pixels, and how squarely it is seen (None if it is on the far side). head: another frame than the head's own."""
        head = head or self.head; y = r[1] * math.sqrt(max(0.02, 1 - (x / r[0]) ** 2 - (z / r[2]) ** 2)); p = head((x, y, z)); out = head.A @ np.array([x / r[0] ** 2, y / r[1] ** 2, z / r[2] ** 2]); out = out / np.linalg.norm(out)
        return None if out[1] + out[2] * DEEP < 0.10 else (*place_(p), out[1])

    def eyes(self, kind="shine", x=2.9, z=0.0, r=(6.8, 6.4, 6.0), iris="#5a3550", lash="#2a1826", light="#ffffff", fit=None, painted=2, low="#5a3550", near=4.5, turned=None, eye=None, up=None, tilt=None, colour="brown"):
        """
        Their eyes, told in pixels (EYE) in a colour of their own (IRIS), as the owner chose on 24 December 2026 from 36 kinds of them on one face, and then from eleven colours. kind, iris, lash and light are for a portrait (little_faces.py) and are not seen on a figure.
        eye: which of EYE they have. "wide", the white beside the colour, is an open look and most people's; "round", two by two with a shine, is for those with something up their sleeve; "three", a white, a dark and one of the person's own (low), is the big beards', and the Stranger's. colour: which of IRIS.
        up: how many rows higher than the head has them they sit: 1 for a bare face, 0 where a fringe, a hat or brows hang low. tilt: how many rows higher still the far one sits from a side: looked at from above, what is farther off is higher.
        fit: how many whole pixels they are moved from where the head has them, by the side they are seen from: (down, across for the one to our left, across for the one to our right). It is set by eye for each person so that from a side the far one is the last pixel of their face, two or three pixels from the near one ("His eyes also are at the VERY
        outer pixel of his face from the side"), and it is the same whatever they do, so that no eye ever jumps. turned: from a side no skin is seen beyond the far eye (draw); so it is for all but those whose sculpture was right as it was.
        painted: how their face is shaded (_painted): 2 as it is under hair or a hat, 1 under a bare head, 0 as the sculpture has it, which is best where a beard leaves little of a face. near: how far before the face something must be to hide what is painted on it: farther than their own hat's brim.
        """
        self.marks.append((kind, x, z, r, iris, lash, light)); self.fit, self.painted, self.low, self.near, self.turned = fit or {}, painted, low, near, painted > 0 if turned is None else turned; self.eye, self.up, self.tilt = eye or ("wide" if painted else "three"), up if up is not None else int(painted > 0), tilt if tilt is not None else int(painted > 0); self.own, self.deep = IRIS[colour]

    def spot(self, kind, x, z, colour, r=(6.8, 6.4, 6.0)): self.marks.append((kind, x, z, r, colour, None, None))
    def at(self, frame, p, colour): self.marks.append(("at", frame(p), None, None, colour, None, None))                                # one pixel at a place, if nothing is before it

    def _painted(self, im, dress, row, laid):
        """
        Shades the face as one paints a small one (the owner, 24 December 2026: "for some of the others we try TOO MUCH with also eyebrows, mouths, etc. despite not having space. Let's focus more on eg. Shading and look rather than forcing a mouth"): one middle tone; what light the sculpture has as one calm
        patch, without crumbs; the shade of the hair or the hat that hangs over it, darkest where it touches, as long as there is room above the eyes; the chin and the edge away from the light a tone darker; and a touch of light for a nose. Gives the pixels of the face.
        """
        ramp = [tuple(int(v) for v in c) for c in dress["face"]]; tone = {c: k for k, c in enumerate(ramp)}; cols = sorted(laid.values()); mid = sum(cols) / len(cols); r = next(m[3] for m in self.marks if m[5] is not None)
        chin = max(place_(self.head((0, r[1] * math.cos(a), -r[2] * math.sin(a))))[0] for a in np.linspace(0, 1.57, 24)) - 0.4                # the lowest row of the head itself: what is below is their neck
        near = {k: tone[c] for k, c in ((k, tuple(int(v) for v in c)) for k, c in im.items() if abs(k[1] - mid) < 9 and row - 9 < k[0] <= chin) if c in tone}; face, todo = {}, [k for k in near if abs(k[0] - row) <= 2 and abs(k[1] - mid) <= 3]
        while todo:                                                                                                  # what hangs together with the pixels round the eyes: no hand, though it is of the same skin
            k = todo.pop()
            if k in face or k not in near: continue
            face[k] = near[k]; todo += [(k[0] + a, k[1] + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))]
        if not face or not self.painted: return set(face)
        m = sorted(face.values())[len(face) // 2]; lit = {k for k, v in face.items() if v > m}
        for _ in range(2): lit = {k for k in face if sum((k[0] + a, k[1] + b) in lit for a in (-1, 0, 1) for b in (-1, 0, 1) if a or b) + (2 if k in lit else 0) >= 5}
        to = {k: m + (k in lit) for k in face}
        for r, c in face:
            if (r - 1, c) not in face and (r - 1, c) in im and r <= row and self.painted > 1:
                deep = r <= row - 3; to[r, c] = m - 1 - deep
                if (r + 1, c) in face and r + 1 < row: to[r + 1, c] = min(to[r + 1, c], m - deep)
        for r, c in face:
            if ((r, c + 1) not in face and r <= row + 2 and c > cols[-1]) or ((r + 1, c) not in face and r >= row + 2): to[r, c] = min(to[r, c], m - 1)
        if len(cols) > 1:
            for c in ((int(math.floor(mid)), int(math.floor(mid)) + 1) if self.way == "front" else (cols[0] + (2 if self.way == "side" else 1),)):
                if (row + 1, c) in face: to[row + 1, c] = max(to[row + 1, c], m) + 1
        for k, v in to.items(): im[k] = ramp[max(0, min(len(ramp) - 1, v))]
        # what is right under the chin is never in its own deepest shade: a dark bar there is read as a mouth
        of = {tuple(int(v) for v in c): (q, k) for q in dress.values() for k, c in enumerate(q)}
        for c in range(cols[0] - 2, cols[-1] + 3):
            under = [r for r, e in face if e == c and r >= row + 2]
            for r in ((max(under) + 1, max(under) + 2) if under else ()):
                q, k = of.get(tuple(int(v) for v in im[r, c]), (None, 9)) if (r, c) in im and (r, c) not in face else (None, 9)
                if k < 2: im[r, c] = tuple(int(v) for v in q[2])
        return set(face)

    def draw(self, dress, **k):
        self.hold(); im, far = seen(self.s, {**dict(_mug=WOOD, _foam=WHITE, _gold=BRASS, _steel=BLADE), **dress}, **k); self.far = far; FOOT, MID = (k["canvas"][2], k["canvas"][3]) if k.get("canvas") else (S.FOOT, S.W // 2)
        # Their face is laid out once, as they stand still, in whole pixels; and whatever they do it moves as one, to where the two eyes are then. So no eye ever comes nearer the other, and no brow or mouth slips.
        eyes = next((m for m in self.marks if m[5] is not None), None); sides = (-1, 1) if not getattr(self, "one", 0) else (self.one,); laid, down, over_ = {}, 0, 0
        if eyes:
            pairs = {m: (a, b) for m in sides for a, b in ((self.on(m * eyes[1], eyes[2], eyes[3], self.rest), self.on(m * eyes[1], eyes[2], eyes[3])),) if a and b}
            if pairs:
                fit = self.fit.get(self.way, (0, 0, 0)); first = min(pairs, key=lambda m: pairs[m][0][1]); laid = {m: math.floor(a[1]) + (fit[1] if m == first else fit[2]) for m, (a, b) in pairs.items()}; n = len(pairs)
                still = int(round(sum(a[0] for a, b in pairs.values()) / n)) + fit[0]; now = int(round(sum(b[0] for a, b in pairs.values()) / n)) + fit[0]; down = now - still; bent = sum(b[1] + (fit[1] if m == first else fit[2]) for m, (a, b) in pairs.items()) / n; over_ = int(round(bent - sum(laid.values()) / n - 0.5))
                row_, laid = now, {m: c + over_ for m, c in laid.items()}
        face = self._painted(im, dress, row_, laid) if laid and "face" in dress else set()
        if self.turned and self.way in ("side", "west") and len(laid) > 1 and face:
            # From a side the far eye is the last thing there is of a face, as on Holger's (the owner, 24 December 2026: "His eyes also are at the VERY outer pixel of his face from the side"): what skin there is beyond it goes, in the rows of the eye, and what is behind is seen. More of it than two is a hand.
            s, edge = (1, max(laid.values())) if self.way == "side" else (-1, min(laid.values()))
            for r in range(row_ - self.up - self.tilt + min(0, min((q[0] for q in EYE[self.eye]["near"]), default=0)), row_ + 2):
                out = sorted((c for a, c in face if a == r and (c - edge) * s > 0), key=lambda c: -c * s)
                if len(out) > 2: continue
                for c in out:
                    if (r, c + s) in im: im[r, c] = im[r, c + s]
                    else: im.pop((r, c))
                    face.discard((r, c))
        before = (lambda p: p[1] + p[2] * DEEP)(self.head((0, eyes[3][1], eyes[2]))) + self.near if eyes else 0.0                      # a hand, a sleeve or a mug held before a face hides what is painted on it; a brow, a fringe or a beard does not
        told = EYE[self.eye]["near"]; edge_ = (max if self.way == "side" else min)(laid.values()) if laid else 0                              # their eyes; and in which column the far one is, from a side
        rim = 1 if self.turned and self.way == "side" else -1 if self.turned and self.way == "west" else 0                         # the far eye stays, too, where the head ends a pixel sooner in some step
        open_ = lambda r, c: ((r, c) in im or rim != 0 and (r, c - rim) in im) and far[r + FOOT, c + MID] < before
        for kind, x, z, r, iris, lash, light in sorted(self.marks, key=lambda m: m[5] is not None):                          # the eyes last: no brow lies over the white of one
            if lash is not None:                                                                                             # one kind of eye for everybody (the owner, 24 December 2026: "We need same type for all!!"); shut or laughing only while they are; larger ones, and glasses, are for a portrait (little_faces.py)
                if self.pose.eyes: kind = self.pose.eyes if kind not in ("glow", "glower", "coals") else "gone"
                elif kind in ("big", "shut", "smile", "glasses"): kind = "shine"
            if kind in ("mouth", "smile", "grin") and lash is None and self.pose.mouth: kind = self.pose.mouth
            if kind == "at":
                row, col = place(x); k = (row + FOOT, col + MID)
                if (row, col) in im and x[1] + x[2] * DEEP > far[k] - 1.6: im[(row, col)] = hx(iris)
                continue
            if lash is None:
                q = self.on(x, z, r, self.rest)
                if q is None: continue
                row, col = int(round(q[0])) + down, int(math.floor(q[1])) + over_; put = lambda a, b: open_(row + a, col + b) and im.__setitem__((row + a, col + b), hx(iris))
                if kind == "blush":                                                                                          # soft, and never off the face
                    for q in ((row, col), (row, col + (-1 if x < 0 else 1))):
                        if q in face: im[q] = tuple(int(round(a + (b - a) * 0.45)) for a, b in zip(self.real(im[q]), hx(iris)))
                elif self.pose.mouth and kind == "open":                                                                     # a mouth is only there while it speaks or laughs, and brows, freckles and the like are for a portrait: there is no room for them
                    for up in (0, 1, 2):
                        q = [(row - up + a, col + b) for a in (0, 1) for b in (-1, 0) if (row - up + a, col + b) in face and open_(row - up + a, col + b)]
                        if len(q) > 1: [im.__setitem__(k, hx(iris)) for k in q]; break
                continue
            if self.eye in ("wide", "round"): lash = self.deep                                                                # shut or laughing, a line as dark as the eye was
            for m in laid:
                _, fc, sq = pairs[m][1]; row, col = row_ - self.up - (self.tilt if self.way != "front" and laid[m] == edge_ else 0), laid[m]; put = lambda a, b, c: open_(row + a, col + b) and im.__setitem__((row + a, col + b), hx(c)); aslant = sq < 0.55 and self.way in ("side", "west"); foot = max((q[0] for q in told), default=1)             # where their eyes end: there they close
                if kind == "shine":
                    own = dict(own=self.own, deep=self.deep); one_ = EYE[self.eye]; out = dict(side=-1, west=1).get(self.way, m); lies = one_.get("far", told) if self.way != "front" and laid[m] == edge_ else told
                    for dy, dx, c in lies: put(dy, dx * out, "#ffffff" if dy == one_.get("shine") and dx * out == min(q[1] * out for q in lies) else own.get(c, c) or self.low)
                elif kind == "big":
                    o = 0 if fc - math.floor(fc) > 0.5 else -1
                    if aslant: put(-1, 0, light); put(0, 0, lash); put(1, 0, lash)                                          # the far one, seen aslant, is one broad
                    else:
                        for b in (0, 1): put(-1, o + b, lash); put(0, o + b, lash); put(1, o + b, lash)
                        put(-1, o, light); put(1, o + 1, iris)
                elif kind == "glow":                                                                                         # two lights in the dark
                    o = 0 if fc - math.floor(fc) > 0.5 else -1
                    for b in ((0,) if aslant else (0, 1)): put(0, o + b, light if b == 0 else lash); put(1, o + b, lash)
                    put(1, o if m > 0 else o + 1, iris)
                elif kind == "glower":                                                                                       # two slits that slope to the nose
                    if aslant: put(-1, 0, lash); put(0, 0, light)
                    else: a_, b_ = (0, 1) if m < 0 else (0, -1); put(-1, a_, iris); put(0, a_, lash); put(0, b_, light); put(1, b_, iris)
                elif kind == "coals":                                                                                        # a light deep in each socket
                    put(0, 0, light); put(0, 1 if m < 0 else -1, lash); put(1, 0, iris)
                elif kind == "dots": put(0, 0, lash); put(1, 0, lash)
                elif kind == "smile":                                                                                        # laughing: an arc; from the side the far one is only its farther half, or the two would run together
                    put(foot - 1, 0, lash); put(foot, -1 if m < 0 else 1, lash)
                    if (m < 0) == (self.way == "side") or self.way == "front": put(foot, 1 if m < 0 else -1, lash)
                elif kind == "shut": put(foot, 0, lash); put(foot, -1 if m < 0 else 1, lash)
        glow = [q for kind, x, z, r, iris, lash, light in self.marks if kind in ("glow", "glower", "coals") and self.pose.eyes != "shut" for m in (-1, 1) for q in (self.on(m * x, z, r),) if q]
        glow += [place_(p) for p in getattr(self, "lit", [])]
        for (row, col), c in list(im.items()):
            for q in glow:
                d = math.hypot(row - q[0] - 0.5, col + 0.5 - q[1]); w = getattr(self, "glows", 0.34) * max(0.0, 1 - d / 6.0) ** 1.5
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
    o.eyes("shine", 2.9, 0.2, painted=0); return o, dict(face=ROSY, skin=SKIN, hair=GINGER, cream=CREAM, leather=LEATHER, moss=MOSS, boot=BOOT, white=WHITE)


PETROL = ramp("1f2f4c 28496a 356882 4c8a9c 72adb4 a6d0ca def0e2")


def explorers_face(o):
    """The player's eyes and blush, here and in the game's own drawing of them (explorer.py), which puts them together from parts."""
    o.eyes("big", 2.9, -0.9, iris="#7a4a5e", fit=dict(side=(0, 0, 1), west=(0, -1, 0)), colour="brown", near=7.0); [o.spot("blush", x * 4.7, -3.0, "#f59a82") for x in (-1, 1)]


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
    explorers_face(o)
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
    o.eyes("big", 2.8, -1.0, iris="#5b6a9a", fit=dict(side=(0, 1, 0), west=(0, 0, -1)), colour="blue"); [o.spot("blush", x * 4.5, -3.0, "#f58f80") for x in (-1, 1)]; o.spot("mouth", 0.4, -3.9, "#b4564c")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, rust=RUST, cream=CREAM, white=WHITE, wood=WOOD, honey=MUSTARD, boot=BOOT, rose=ROSE, red=RED)


def beard(s, n_, locks, of="hair", root=4.4, belly=7.4, k=0.9, tone=0.25, curl=1.06, tip=0.42, way="front"):
    """
    A beard in locks that part and meet: each (how far out it starts, how far down it ends, how thick). way: the side it is seen from, for a beard that turns with the head (the owner, 24 December 2026: "The side view still looks too much like
    front beard ... think 3D!"): its far half goes round the jaw, so little of it shows and none beside the eye, and its point goes where he looks.
    """
    far = dict(side=1, west=-1).get(way, 0); s.group(n_, k); w = max(abs(l[0]) for l in locks)
    if not far: s.egg((0, root + 0.1, -4.6), (w + 1.0, 3.4, 3.2), of)
    else: s.egg((-far, root - 0.3, -4.6), (w - 0.8, 3.4, 3.2), of)
    for x, l, r in locks:
        if not far: s.bent((x * 1.12, root, -2.4, r), (x * curl, belly, l * 0.5, r + 0.2), (x * tip, belly + 0.6, l, 0.6), of, tone=tone - 0.05 * abs(x)); continue
        q, back, low = (0.7, 3.4 * (x / w) ** 2, 3.0 * abs(x) / w) if x * far > 0 else (1.0, 0.0, 0.0)
        s.bent((x * 1.12 * q, root - back, -2.4 - low, r), (x * curl * q, belly - back, l * 0.5 - low * 0.5, r + 0.2), (x * tip * q + far * 1.4, belly + 1.6, l, 0.6), of, tone=tone - 0.05 * abs(x))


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
    o.eyes("shine", 2.9, 0.1, painted=0); o.at(h_, (-1.5, 3.7, 12.6), "#2a1826"); o.at(h_, (1.5, 3.7, 12.6), "#2a1826")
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
    o.eyes("glasses", 2.8, -0.2, iris="#b8762c", colour="amber", eye="round"); [o.spot("blush", x * 4.8, -3.2, "#f59082") for x in (-1, 1)]; o.spot("smile", 0.4, -4.0, "#a84f4c")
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
    o.eyes("shine", 2.7, 0.0, iris="#4a5a8a", painted=0, low="#4a5a8a"); return o, dict(face=ROSY, skin=SKIN, hair=STONEHAIR, plum=PLUM, gold=BRASS, wood=WOOD, glass=GLASS)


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
    o.eyes("shine", 2.9, 0.0, painted=0, near=7.0); return o, dict(face=ROSY, skin=SKIN, hair=STONEHAIR, moss=MOSS, blue=BLUE, boot=BOOT, wood=WOOD, iron=IRON, copper=ramp("4a1f30 78332f a94f34 d1733d ee9a50 fcc27a ffe6b4"), wax=ramp("a08a78 c8b490 e6d6b0 f6ecca fdf8e0 fffcf0 ffffff"), fire=ramp("c84a20 e8742a f8a030 ffc840 ffe668 fff6a8 ffffe8"))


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
    o.eyes("shine", 2.7, -0.5, iris="#5a7a4a", up=0, colour="green"); return o, dict(face=TAN, skin=TAN, hair=COAL, cape=ramp("1c3540 27504f 33705c 4a926a 74b37c a6d096 daeebc"), leather=LEATHER, boot=BOOT, wood=WOOD, white=WHITE, red=RED, brass=BRASS)


RAVENS = ramp("242242 2b2c4c 353c64 44547c 5c7698 86a4ba c4d8dc"); GLOOM = ramp("26203c 2c2648 342c56 40376a 524a82 716aa4 a49ecb")


def plumes(wide=4.6, high=5.0, k=9.6, deep=1.7):
    """Feathers that lie on one another like tiles on a roof: each round below, dark under its edge, lit along its left side."""
    def tex(p, n, a):
        v = (30.0 - p[:, 2]) / high; row = np.floor(v); v = v - row; u = np.arctan2(p[:, 0], p[:, 1]) * k / wide + 0.5 * np.mod(row, 2) + 40; u = u - np.floor(u) - 0.5; edge = 1.0 - 1.5 * np.abs(u) ** 2; w = u if False else u * np.sign(1)
        return np.where(v > edge - 0.19, -deep, np.where(np.abs(u) > 0.42, -0.9, np.where(w * np.sign(np.mean(n[:, 1]) + 1e-9) < -0.10, 0.7, -0.1)))
    return tex


def stranger(way="front", pose=None, up=0.0, mug=True):
    """Nobody knows him, and nobody sits down beside him: a heap of raven feathers under a deep hood, a bird's skull for a face with a coal in each socket, and long pale hands round a mug that is never empty. up: how far he has risen."""
    o = One(way, (0, 5.0, 19.4 + up), pose=pose, size=0.90, big=1.0, nod=-4); s, b, h_, n_ = o.s, o.body, o.head, o.neck; u = up; o.glows = 0.13
    # the cloak, heavy to the floor and torn where it has dragged
    s.group(b, 3.0); s.turned((0, 0, 0), [(0.0, 11.2), (2.0, 10.2), (7.0, 8.6), (12.0 + u, 8.0), (17.0 + u, 5.6)], "cloak", tone=-0.3, tex=lambda p, n, a: -1.0 * np.clip((13 - p[:, 2]) / 13, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * 9) > 0.2)); [s.egg((11.6 * math.sin(math.radians(33 * k + 9)), 10.6 * math.cos(math.radians(33 * k + 9)), -0.6), (1.8, 1.8, 2.6 + (k % 3) * 1.0), "cloak", op=CUT, k=0.4) for k in range(11)]
    for x in (-1, 1): o.sleeve(x, (x * 5.0, 0.4, 15.4 + u, 3.2), (x * 9.4, 3.6, 12.6 + u, 3.4), (x * 5.2, 9.4, 14.0 + u, 2.6), "cloak", k=2.4, tone=-0.5, tex=cuff(0.9, 1.0))
    # feathers over his shoulders and down his back, the longest hanging free
    w = 0.3 * o.wave(0, 1.0); s.group(b, 1.6); s.turned((0, -0.6, 0), [(7.6 + u, 11.4), (9.4 + u, 11.2), (13.4 + u, 10.6), (17.0 + u, 9.4), (20.4 + u, 5.6)], "feather", tex=plumes(), tone=-0.1).egg((0, 12.6, 9.0 + u), (4.4, 8.0, 9.4), "feather", op=CUT, k=0.8); s.group(b, 0.3)
    for x in (-1, 1): [s.egg((x * r, y, z + u + (w if k % 2 else -w)), (1.3, 1.5, l), "feather", tone=t_, roll=x * a) for k, (r, y, z, l, a, t_) in enumerate(((9.6, 1.0, 17.6, 3.6, 62, 0.9), (11.0, 2.0, 15.4, 3.8, 48, 0.2), (11.8, 2.6, 12.8, 3.8, 32, 0.6), (11.8, 3.4, 10.0, 3.6, 16, -0.2), (7.6, 5.4, 15.8, 3.2, 40, 0.7), (8.8, 6.0, 13.0, 3.4, 26, 0.0)))]
    for k in range(13): a = math.radians(-126 + 252 * k / 12 + 180); l = 3.0 + 1.5 * ((k * 5) % 3) / 2; s.egg((10.5 * math.sin(a), -0.6 + 9.8 * math.cos(a), 7.4 + u - 0.5 * l + (w if k % 2 else -w)), (1.5, 0.8, l), "feather", tone=(0.3 if k % 2 else -0.5), yaw=math.degrees(a))
    # long pale hands, and what they hold
    if mug: s.group(b, 0.3); s.turned((0, 13.4, 0), [(12.4 + u, 2.0), (16.4 + u, 2.2)], "horn", tone=0.0).ring((0, 13.4, 16.4 + u), 1.9, 0.5, "horn", tone=1.6); s.egg((0, 13.4, 16.2 + u), (1.7, 1.7, 0.6), "dark", tone=0.0, k=0)
    s.group(b, 0.5)
    for x in (-1, 1): f = o.wrist(x); s.at(f).egg((x * 3.9, 11.6, 13.8 + u), (1.7, 1.8, 1.4), "pale", tone=0.2); [s.at(f).limb((x * 3.6, 12.8, 14.7 + u - 0.9 * k, 0.6), (x * 1.6, 15.4, 14.8 + u - 1.0 * k, 0.42), "pale", tone=0.6 - 0.4 * k) for k in range(3)]
    # the hood, deep, bent forward at its peak
    s.group(h_, 2.2); s.egg((0, -1.2, 1.0), (8.0, 7.8, 7.8), "cloak", tone=-0.5).bent((0, -3.4, 5.6, 3.8), (0.2, 2.4, 9.2, 2.6), (0.8, 9.4, 7.0, 0.6), "cloak", tone=-0.4); s.egg((0, 8.4, -2.0), (5.7, 7.0, 7.0), "cloak", op=CUT, k=0.8); s.group(h_, 0.6); s.egg((0, 0.4, -1.0), (6.6, 5.2, 7.0), "dark")
    # the skull
    s.group(h_, 1.2); s.egg((0, 3.8, 0.8), (4.8, 3.2, 4.4), "bone").bent((0, 5.6, -0.4, 2.7), (0, 9.6, -1.8, 1.7), (0, 12.4, -6.2, 0.4), "bone", tone=0.5); [s.egg((x * 2.7, 6.6, 1.0), (1.8, 1.9, 1.7), "bone", op=CUT, k=0.4) for x in (-1, 1)]; s.group(h_, 0.2); [s.egg((x * 2.6, 4.7, 1.0), (1.8, 1.3, 1.7), "dark") for x in (-1, 1)]
    seen_ = dict(front=(-1, 1), side=(-1,), west=(1,), back=())[way]
    if o.pose.eyes != "shut": [o.at(h_, (x * a, 6.0, z), c) for x in seen_ for a, z, c in ((2.8, 1.3, "#fff0a8"), (1.9, 1.3, "#ffb63e"), (2.8, 0.2, "#e07a2c"))]; o.lit = [h_((x * 2.6, 6.4, 1.0)) for x in seen_]
    return o, dict(cloak=GLOOM, feather=RAVENS, bone=ramp("544a62 7a7086 a39aa8 c6bebf dfd9ca f1ecda fbf7ea"), dark=ramp("1c1630 1e1834 221b3a 262042 2b254a 302a52 36305a"), pale=ramp("4e4a6c 6e6c8c 918fac b2b1c8 cfcfdd e6e6ee fafafc"), horn=ramp("2c2030 432e38 60443f 825f49 a88458 ccab78 ead2a4"))


def raven(way="front", flap=0.0, eyes=False, big=1.0, at=0.0):
    """One of the ravens he comes apart into. flap: its wings, from 1 (up) to -1 (down); eyes: this is the one that is him; at: how far it leans into a turn."""
    o = One(way, (0, 4.6, 3.6), size=0.62 * big, big=0.62, nod=0, roll=at); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.body = b
    s.group(b, 1.4); s.egg((0, 0, 1.0), (3.0, 6.2, 2.8), "feather", tone=0.1).limb((0, 3.0, 2.0, 2.2), (0, 6.6, 3.4, 2.2), "feather", tone=0.3); s.bent((0, -4.0, 0.6, 1.8), (0, -8.0, 0.0, 2.2), (0, -11.6, -0.4, 1.5), "feather", tone=-0.4)
    s.group(b, 0.3); s.bent((0, 8.2, 3.6, 1.1), (0, 10.6, 3.2, 0.8), (0, 12.2, 2.0, 0.25), "bone")
    for x in (-1, 1):
        A = np.array((x * 1.6, 1.4, 2.0)); W_ = np.array((x * 7.4, 3.4, 2.0 + 6.4 * flap)); F_ = np.array((x * 12.4, 1.6, 2.0 + 8.6 * flap - 1.6 * abs(flap))); s.group(b, 0.3)
        for k in range(9): v = k / 8; p0 = A + (W_ - A) * v / 0.5 if v < 0.5 else W_ + (F_ - W_) * (v - 0.5) / 0.5; l = 6.4 + 2.4 * v; t = math.radians(10 + 62 * max(0, v - 0.35)); d = np.array((x * math.sin(t), -math.cos(t), -0.1 * flap)); p2 = p0 + d * l; s.bent((*p0, 1.5), (*(p0 + d * l * 0.55), 1.3), (*p2, 0.35), "feather", tone=-0.5 + (0.5 if k % 2 else 0.0))
        s.group(b, 0.8); s.bent((*A, 1.7), (*((A + W_) / 2 + np.array((0, 0.6, 0.4))), 1.4), (*W_, 1.2), "feather", tone=0.8).limb((*W_, 1.2), (*F_, 0.5), "feather", tone=1.0)
    if eyes: [o.at(b, (x * 1.5, 7.0, 4.6), "#ffc84e") for x in dict(front=(-1, 1), side=(-1,), west=(1,), back=())[way]]; o.lit = [b((x * 1.5, 7.2, 4.6)) for x in dict(front=(-1, 1), side=(-1,), west=(1,), back=())[way]]; o.glows = 0.14
    return o, dict(feather=RAVENS, bone=ramp("4a4258 6a6078 938a98 b8b0b2 d6d0c4 ebe5d6 f8f4e8"))


def risen(way="front", pose=None, spread=1.0, flap=0.0, reach=0.0, high=0.0):
    """
    The Stranger once the chair before him has been taken: up from his table and twice as tall. His sleeves are wings; the hood has fallen back from the skull, and he does not quite touch the floor. spread: how far his wings are out (0: about him, as a cloak);
    flap: how far up they are; reach: how far they are thrown forward; high: how far he is off the floor.
    """
    u = high; o = One(way, (0, 5.6, 33.0 + u), pose=pose, size=0.92, big=1.14, nod=-8); s, b, h_, n_ = o.s, o.body, o.head, o.neck; o.glows = 0.16; e = spread
    # a long cloak that ends in rags, clear of the floor
    folds = lambda p, n, a: -1.1 * np.clip((24 + u - p[:, 2]) / 20, 0, 1) * (np.sin(np.arctan2(p[:, 0], p[:, 1]) * 8 + 0.18 * p[:, 2]) > 0.25)
    s.group(b, 3.4); s.turned((0, 0, 0), [(3.0 + u, 9.0), (6.0 + u, 8.6), (12.0 + u, 7.0), (19.0 + u, 6.4), (25.0 + u, 7.8), (30.0 + u, 5.4)], "cloak", tone=-0.2, tex=folds)
    for k in range(9): a = math.radians(40 * k + 12); l = 2.6 + 2.2 * ((k * 4) % 3) / 2; s.bent((7.6 * math.sin(a), 7.0 * math.cos(a), 6.0 + u, 2.5), (9.0 * math.sin(a), 8.2 * math.cos(a), 3.4 + u, 1.9), (10.6 * math.sin(a + 0.16), 9.4 * math.cos(a + 0.16), 4.0 + u - l, 0.3), "cloak", tone=-0.3 - 0.5 * (k % 2), k=1.2)
    # the wings: his arms, out of his shoulders in one line; long feathers fan from the wrist, shorter ones hang from the arm, small ones cover the bone
    for x in (-1, 1):
        A = np.array((x * 4.2, 0.2, 27.0 + u)); W_ = np.array((x * (9.6 + 7.4 * e), 7.0 * reach + 3.4 * (1 - e), 20.0 + 16.0 * e + 7.0 * flap + u)); F_ = W_ + np.array((x * (-4.2 + 12.6 * e), 3.0 * reach + 4.4 * (1 - e), -5.6 * (1 - e) + 0.6 * e + 2.6 * flap)); down = lambda t: np.array((x * math.sin(t), 0.16 * reach, -math.cos(t)))
        s.group(b, 0.3); n = 8
        for k in range(n):                                                                                         # the long ones, from the wrist outward, their ends apart like fingers
            v = k / (n - 1); t = math.radians(4 + (10 + 72 * v) * e + 26 * flap * v); l = (13.0 + 5.4 * math.sin(math.pi * (0.35 + 0.5 * v))) * (0.82 + 0.18 * e); p0 = W_ + (F_ - W_) * v; d = down(t); p1, p2 = p0 + d * l * 0.55, p0 + d * l + np.array((x * 1.2 * v * e, 0, 1.0 * v * e)); s.bent((*p0, 1.9), (p1[0], p1[1] - 0.4, p1[2], 1.75), (p2[0], p2[1] - 0.6, p2[2], 0.35), "feather", tone=-0.7 + (0.55 if k % 2 else 0.0) + 0.5 * v)
        for k in range(6):                                                                                         # those along the arm
            v = (k + 0.4) / 6; t = math.radians(2 + 12 * v * e); l = 9.6 + 2.6 * v; p0 = A + (W_ - A) * v; d = down(t); p1, p2 = p0 + d * l * 0.55, p0 + d * l; s.bent((*p0, 2.0), (p1[0], p1[1] - 0.2, p1[2], 1.9), (p2[0], p2[1] - 0.4, p2[2], 0.6), "feather", tone=-0.6 + (0.5 if k % 2 else 0.0))
        for k in range(10):                                                                                        # a row over the roots of both
            v = (k + 0.5) / 10; p0 = A + (W_ - A) * v / 0.62 if v < 0.62 else W_ + (F_ - W_) * (v - 0.62) / 0.38; t = math.radians(4 + (8 if v < 0.62 else 12 + 60 * (v - 0.62) / 0.38) * e); d = down(t); p2 = p0 + d * (6.0 + 1.4 * (k % 2)); s.limb((p0[0], p0[1] + 1.3, p0[2], 1.7), (p2[0], p2[1] + 0.9, p2[2], 0.9), "feather", tone=0.7 + (0.45 if k % 2 else 0.0))
        s.group(b, 2.6); s.bent((*A, 3.6), (*((A + W_) / 2 + np.array((0, 1.0, 1.4))), 2.6), (*W_, 2.0), "feather", tone=1.3).limb((*W_, 2.0), (*F_, 0.9), "feather", tone=1.6)
    # a ruff of feathers, the hood behind the skull
    s.group(b, 0.35); [s.egg((r * math.sin(math.radians(a + q)), 0.4 + (r - 0.6) * math.cos(math.radians(a + q)), z + u), (1.8, 0.9, l), "feather", tone=(0.8 if k % 2 else 0.0) + t_, yaw=a + q, pitch=-24) for r, z, l, q, t_ in ((8.6, 25.0, 3.6, 11, -0.4), (7.6, 28.4, 3.4, 0, 0.3)) for k, a in enumerate(range(-156, 157, 24))]
    s.group(h_, 1.8); s.egg((0, -2.6, 0.6), (7.2, 6.2, 7.2), "cloak", tone=-0.4).egg((0, 5.0, 0.2), (6.2, 5.6, 6.8), "cloak", op=CUT, k=0.8)
    s.group(h_, 1.4); s.egg((0, 1.2, 1.4), (5.7, 5.6, 5.5), "bone").bent((0, 5.6, -0.4, 3.1), (0, 10.4, -1.2, 2.2), (0, 14.2, -6.6, 0.4), "bone", tone=0.4); [s.egg((x * 2.9, 6.2, 1.2), (2.1, 2.3, 2.0), "bone", op=CUT, k=0.4) for x in (-1, 1)]; s.group(h_, 0.2); [s.egg((x * 2.9, 4.4, 1.2), (2.1, 1.4, 2.0), "dark") for x in (-1, 1)]
    s.group(h_, 0.3); [s.bent((x * 1.7, -1.6, 5.2 - 0.6 * abs(x), 1.5), (x * 3.0, -5.6, 7.2 - 0.9 * abs(x), 1.5), (x * 4.6, -11.0, 7.4 - 1.5 * abs(x), 0.4), "feather", tone=0.3 - 0.6 * (k % 2)) for k, x in enumerate((-1.6, 1.6, -0.8, 0.8, 0.0))]
    seen_ = dict(front=(-1, 1), side=(-1,), west=(1,), back=())[way]; [o.at(h_, (x * a, 6.2, z), c) for x in seen_ for a, z, c in ((3.1, 1.8, "#fff6c0"), (2.2, 1.8, "#ffc84e"), (3.1, 0.8, "#ffb040"), (2.2, 0.8, "#e07a2c"))]; o.lit = [h_((x * 2.8, 6.4, 1.2)) for x in seen_]
    return o, dict(cloak=GLOOM, feather=RAVENS, bone=ramp("544a62 7a7086 a39aa8 c6bebf dfd9ca f1ecda fbf7ea"), dark=ramp("1c1630 1e1834 221b3a 262042 2b254a 302a52 36305a"), pale=ramp("6e6c8c 918fac b2b1c8 cfcfdd e6e6ee f4f4f8 fafafc"))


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
    o.eyes("big", 3.0, -1.0, iris="#5f8a54", colour="green", near=7.0, eye="round"); [o.spot("blush", x * 4.7, -3.2, "#f5907a") for x in (-1, 1)]; o.spot("grin", 0.4, -4.2, "#a8453f"); [o.spot("dot", x, z, "#e08a62") for x, z in ((-3.4, -2.6), (3.4, -2.6))]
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
    o.eyes("shine", 2.7, -0.2, fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="copper", near=7.0); o.spot("mouth", 0.4, -4.4, "#7e3a34")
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
    s.group(h_, 0.2); [s.ring((x * 6.2, 2.6, -4.8), 1.5, 0.45, "gold", tone=1.6, pitch=-90) for x in dict(side=(-1,), west=(1,)).get(way, (-1, 1))]      # from a side only the near one: the far one would stand right beside her eye
    o.eyes("big", 2.7, -0.9, iris="#8a5a3a", colour="brown"); o.spot("mouth", 0.4, -3.8, "#d2483e"); [o.spot("dot", x * 4.4, -2.8, "#b4604a") for x in (-1, 1)]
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
    o.eyes("shine", 2.7, -0.4, iris="#5a3a3a", colour="copper", eye="round"); [o.spot("dot", x, z, "#3a2c44") for x, z in ((-3.8, 1.6), (-2.6, 1.4), (3.8, 1.6), (2.6, 1.4))]; o.spot("mouth", 0.4, -4.0, "#9a4a3e")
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
    o.eyes("shine", 2.8, 0.0, iris="#4a5a3a", colour="olive"); o.spot("mouth", 0.4, -4.6, "#a84f46")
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
    o.eyes("shine", 2.8, 0.0, iris="#3a5a7a", painted=0); o.at(b, (-6.8, 11.2, 10.4), "#2a2a48")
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
    o.eyes("glasses", 2.7, -0.2, iris="#7a4a3a", fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="brown", eye="round"); [o.spot("blush", x * 4.6, -3.2, "#e88a66") for x in (-1, 1)]; o.spot("smile", 0.4, -4.2, "#9a4a3e")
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
    o.eyes("shine", 2.8, -0.1, iris="#3a5a6a", painted=0); return o, dict(face=TAN, skin=TAN, hair=COAL, navy=ramp("232650 2e3568 3e4a86 5468a4 7690c0 a2b8da d6e2f0"), red=RED, cream=CREAM, brass=BRASS, boot=BOOT, wood=WOOD, parrot=ramp("5b1438 8a1c3c c4303a ea4a3e fa6a4c ff9468 ffc49c"), teal=TEAL, honey=MUSTARD)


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
    o.eyes("big", 2.9, -1.1, iris="#4a7a9a", colour="blue", near=7.0); [o.spot("blush", x * 4.6, -3.2, "#f59a82") for x in (-1, 1)]; o.spot("smile", 0.4, -4.1, "#b0564c")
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
    o.eyes("big", 2.9, -1.0, iris="#5a7a4a", fit=dict(side=(0, 1, 0), west=(0, 0, -1)), colour="green"); [o.spot("blush", x * 4.7, -3.1, "#f5907a") for x in (-1, 1)]; o.spot("grin", 0.4, -4.2, "#a8453f")
    return o, dict(face=ROSY, skin=SKIN, hair=ramp("4d1b28 74292a a03e2c c75d34 e38548 f5ae6c fcd6a0"), teal=TEAL, cream=CREAM, leather=LEATHER, pack=ramp("45302e 664438 8a6040 ae8250 cda56a e6c88e f8e6ba"), boot=BOOT, brass=BRASS, honey=MUSTARD, red=RED, blue=BLUE, iron=IRON, wood=WOOD, lamp=ramp("c06a2a e08a34 f8b048 ffd060 ffe88c fff8c4 ffffee"))


def fringe(s, h_, xs, of="hair", tone=0.5, r=1.4): [s.bent((x, 5.6, 4.6, r), (x * 1.05, 6.8, 3.0, r), (x * 1.2, 6.6, 1.0, 0.4), of, tone=tone) for x in xs]
def cap_of_hair(s, h_, of="hair", r=(7.3, 6.7, 6.4), at=(0, -0.9, 0.8), face=(6.1, 5.7, 5.5), low=-2.2, tex=None):
    """Hair all round a head, open before the face."""
    s.group(h_, 0.8); s.egg(at, r, of, tex=tex).egg((0, 6.6, low), face, of, op=CUT, k=0.6)
def tash(s, h_, out=(5.6, 5.0, -3.4), w=1.4, of="hair", tone=0.7, y=7.6, z=-3.0, way="front"):                                              # way: as for a beard; the far half of it is short
    s.group(h_, 0.7); far = dict(side=1, west=-1).get(way, 0)
    for x in (-1, 1): q, u = (0.5, 0.8) if x == far else (1.0, 0.0); s.bent((x * 0.5, y, z, w * 0.9), (x * out[0] * 0.55 * q, y - 0.3, z - 0.3, w), (x * out[0] * q, out[1] + u, out[2], 0.4), of, tone=tone)
def brows(s, h_, z=2.4, of="hair", tone=0.4, w=0.95, up=0.9, end=2.0): s.group(h_, 0.7); [s.bent((x * 1.4, 6.6, z, w * 0.8), (x * 3.2, 6.7, z + up, w), (x * 5.5, 4.9, end, 0.4), of, tone=tone) for x in (-1, 1)]


def berit(way="front", pose=None):
    """She who cooks: round above and round below, a spotted cloth on her hair, and a pot in her arms that has been on since the morning."""
    o = One(way, (0, 1.6, 20.6), pose=pose, size=0.84, big=0.98, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.8, 3.8, 1.2), (2.1, 3.2, 1.6), "boot", tone=1.2) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.4, 8.6), (3.0, 8.7), (7.4, 8.0), (10.6, 6.2)], "blue", tex=folds(9, 1.0, 9)).egg((0, 0.4, 13.0), (7.2, 6.2, 5.2), "blue", tone=0.1)
    for x in (-1, 1): o.rolled(x, (x * 5.2, -0.4, 15.0, 3.0), (x * 9.4, 0.6, 12.6, 3.2), (x * 9.2, 3.4, 10.0, 2.6), ((x * 8.2, 6.4, 8.8, 2.2), (0, 0, 0, 2.3)), (x * 6.6, 8.8, 9.2, 1.9), "blue", "skin", tex=cuff())
    s.group(b, 0.6); s.turned((0, 0.3, 0), [(2.4, 8.9), (3.2, 8.9), (7.6, 8.3), (10.8, 6.5), (13.0, 7.2), (16.0, 6.2)], "cream", tone=0.4).box((0, 7, 8.6), (5.0, 8.0, 7.0), "cream", soft=1.6, op=KEEP, k=0.4)
    s.group(b, 1.0); [o.bare(x) for x in (-1, 1)]; s.group(b, 0.5); [s.at(o.wrist(x)).egg((x * 6.6, 9.4, 9.6), (2.3, 2.0, 2.2), "rose", tone=0.4) for x in (-1, 1)]
    s.group(o.grip(1), 0.4); s.turned((0, 9.6, 0), [(5.6, 4.6), (7.0, 5.6), (10.4, 6.0), (12.0, 5.4)], "iron", tone=0.0).ring((0, 9.6, 12.0), 5.2, 0.8, "iron", tone=1.2); s.group(o.grip(1), 0.6); s.egg((0, 9.6, 12.0), (4.9, 4.6, 1.2), "stew", tone=0.6); [s.egg((x, y, 12.9), (1.2, 1.1, 0.8), c, tone=0.8) for x, y, c in ((-2.2, 9.0, "red"), (1.8, 10.8, "cream"), (0.4, 8.0, "moss"), (2.8, 8.6, "red"))]
    s.group(o.grip(1), 0.4); s.limb((2.6, 8.8, 12.0, 0.6), (5.8, 7.6, 17.4, 0.7), "wood", tone=1.2)
    skull(s, h_, (6.8, 6.4, 6.0), (1.4, 1.3, 1.1), -1.8, 0.9, 2.8); cap_of_hair(s, h_, tex=grain(1.1, 0.6)); [s.bent((x * 0.6, 5.2, 5.0, 1.4), (x * 4.4, 5.8, 3.0, 1.6), (x * 6.8, 3.0, -2.0, 0.8), "hair", tone=0.3) for x in (-1, 1)]
    dots_ = lambda p, n, a: np.where((np.mod(p[:, 0] + 40 + 1.9 * (np.floor((p[:, 2] + 40) / 2.4) % 2), 3.8) < 1.3) & (np.mod(p[:, 2] + 40, 2.4) < 1.3), 3.2, 0)
    s.group(h_, 0.9); s.egg((0, -1.2, 2.2), (7.7, 7.0, 6.4), "red", tex=dots_).box((0, 7.6, -3.0), (12, 6.4, 6.4), "red", op=CUT, k=0.5, soft=1.0); s.group(h_, 0.6); s.egg((0, 3.0, 8.6), (1.6, 1.5, 1.4), "red", tone=0.8); [s.egg((x * 2.6, 2.8, 9.8), (2.3, 1.1, 1.4), "red", tone=0.5, roll=x * -26) for x in (-1, 1)]
    o.eyes("big", 2.9, -0.9, iris="#5a7a4a", fit=dict(side=(0, 1, 1), west=(0, -1, -1)), colour="olive"); [o.spot("blush", x * 4.7, -3.0, "#f58a74") for x in (-1, 1)]; o.spot("smile", 0.4, -4.4, "#a84840")
    return o, dict(face=ROSY, skin=SKIN, hair=GINGER, blue=BLUE, cream=CREAM, rose=ROSE, iron=IRON, stew=ramp("5a2a20 8a4426 b8642c d8883a eca850 f8c878 ffe6b0"), red=RED, moss=MOSS, wood=WOOD, boot=BOOT)


def frode(way="front", pose=None):
    """The oldest at the bar: a head like an egg, a moustache one could hang a hat on, and a cat who thinks he is a chair."""
    o = One(way, (0, 4.2, 18.4), pose=pose, size=0.84, big=0.98, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 3.0, 1.8, "boot", (2.6, 3.8, 2.1), "leather", 5.6, 2.7)
    s.group(b, 2.6); s.turned((0, 0.4, 0), [(3.4, 7.6), (5.0, 7.6), (9.0, 6.8), (13.0, 6.2), (15.6, 3.8)], "teal", tex=folds(7, 0.9, 10))
    o.sleeve(-1, (-4.8, 0, 13.4, 2.8), (-9.0, 1.2, 10.0, 2.9), (-7.6, 5.0, 7.6, 2.3), "teal", True, tex=cuff()); o.sleeve(1, (4.8, 0, 13.4, 2.8), (9.0, 2.4, 10.6, 2.9), (8.6, 6.8, 10.0, 2.3), "teal", tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-7.2, 6.0, 6.4), (2.0, 1.9, 1.9), "skin", tone=0.4).at(o.wrist(1)).egg((8.6, 8.0, 10.2), (2.0, 1.9, 1.9), "skin", tone=0.4)
    s.group(o.grip(1), 0.4); s.limb((8.8, 9.0, 0.8, 0.8), (8.8, 8.4, 12.6, 0.9), "wood", tone=0.8).bent((8.8, 8.4, 12.6, 0.9), (10.4, 8.4, 14.8, 0.9), (12.0, 8.4, 12.8, 0.8), "wood", tone=0.9)
    s.group(b, 0.3); [s.egg((0, 7.2 - 0.12 * z, z), (0.8, 0.6, 0.8), "brass", tone=1.0) for z in (5.6, 8.6)]
    # the cat, all round his neck
    tab = lambda p, n, a: np.where(np.mod(a * 11, 1) < 0.34, -1.1, 0.2)
    s.group(b, 1.2); s.bent((-6.6, 2.6, 14.8, 2.6), (0, -4.4, 17.0, 3.2), (6.6, 2.6, 14.8, 2.4), "cat", tex=tab, tone=0.3).egg((-7.6, 5.0, 14.2), (2.9, 2.7, 2.5), "cat", tone=0.5); [s.egg((-7.6 + x * 1.7, 4.4, 16.6), (0.9, 0.7, 1.3), "cat", tone=0.4) for x in (-1, 1)]; s.bent((6.6, 2.6, 14.6, 1.6), (8.6, 4.6, 11.0 + o.wave(0, 0.6), 1.3), (7.0 + o.wave(0.1, 2.2), 6.4, 8.0, 0.8), "cat", tex=tab, tone=0.2); s.egg((-7.6, 7.4, 13.4), (1.3, 0.9, 0.9), "cream", tone=0.8)
    skull(s, h_, (6.6, 6.4, 6.6), (2.2, 2.1, 1.7), -1.6, 1.2); s.group(h_, 0.8); [s.egg((x * 6.2, -0.6, -0.4), (2.0, 2.8, 2.8), "hair").egg((x * 7.6, 0.4, 0.2), (1.6, 1.9, 1.7), "hair", tone=0.3) for x in (-1, 1)]
    tash(s, h_, (9.0, 4.6, -5.8), 2.2, tone=0.9); brows(s, h_, 2.6, tone=0.9, w=1.1); o.eyes("shut", 2.9, -0.2, lash="#5a3a40", painted=0, turned=True, colour="grey", eye="round", up=0, tilt=1); [o.spot("blush", x * 4.8, -2.4, "#f59082") for x in (-1, 1)]
    o.at(b, (-8.8, 7.6, 14.6), "#3a2a2c"); o.at(b, (-6.4, 7.6, 14.6), "#3a2a2c")
    return o, dict(face=ROSY, skin=SKIN, hair=WHITE, teal=TEAL, leather=LEATHER, boot=BOOT, wood=WOOD, brass=BRASS, cat=ramp("6a3426 99502c c97838 eb9d4c f8bd6c fdd898 fff0cc"), cream=CREAM)


def freja(way="front", pose=None):
    """The healer: tall and still as a candle, white cloth down her back, and a flower on her staff that shines by itself."""
    o = One(way, (0, 0.8, 26.4), pose=pose, size=0.82, big=0.94, nod=-14, gait=(1.6, 1.2, 0.5, 2.0, 14.0)); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.6, 1.0), (1.8, 2.8, 1.3), "gold", tone=0.4) for x in (-1, 1)]
    s.group(b, 2.2); s.turned((0, 0, 0), [(0.8, 7.4), (2.4, 7.2), (8.0, 5.4), (15.0, 4.4), (20.0, 5.0), (22.8, 3.0)], "teal", tex=folds(8, 1.0, 14))
    o.sleeve(-1, (-4.0, -0.2, 20.0, 2.5), (-7.2, 1.6, 16.0, 2.9), (-3.4, 6.2, 14.6, 2.9), "teal", tex=cuff(0.9, -1.6)); o.sleeve(1, (4.0, -0.2, 20.0, 2.5), (8.0, 1.6, 17.4, 2.9), (8.8, 5.2, 17.8, 2.9), "teal", tex=cuff(0.9, -1.6))
    s.group(b, 0.6); s.ring((0, 0, 1.6), 7.0, 0.9, "cream", tone=0.6, narrow=0.9); s.turned((0, 0.2, 0), [(1.0, 7.6), (3.0, 7.3), (8.0, 5.6), (15.0, 4.6), (18.0, 4.9)], "cream", tone=0.8).box((0, 6, 8.0), (1.7, 7.0, 10.0), "cream", soft=0.6, op=KEEP, k=0.3); s.ring((0, 0.2, 14.4), 4.5, 1.0, "gold", tone=0.6)
    s.group(b, 0.8); s.at(o.wrist(-1)).egg((-1.6, 7.8, 15.0), (1.7, 1.5, 1.6), "skin", tone=0.5).at(o.wrist(1)).egg((9.0, 7.0, 18.4), (1.7, 1.6, 1.7), "skin", tone=0.5)
    s.group(o.grip(1), 0.5); s.limb((9.4, 8.0, 1.0, 0.75), (9.2, 7.0, 28.0, 0.8), "wood", tone=1.0).bent((9.2, 7.0, 28.0, 0.8), (10.0, 7.0, 33.0, 0.8), (13.6, 7.0, 32.0, 0.6), "wood", tone=1.0); s.group(o.grip(1), 0.4); sw = o.wave(0, 0.8); [s.egg((13.8 + sw + 1.7 * math.cos(a), 7.0 + 1.2 * math.sin(a), 28.6), (1.4, 1.2, 2.2), "glow", tone=0.8) for a in (0, 1.57, 3.14, 4.71)]; s.egg((13.8 + sw, 7.0, 30.6), (1.3, 1.2, 1.2), "moss", tone=0.8); s.egg((13.8 + sw, 7.6, 26.6), (0.9, 0.9, 0.9), "gold", tone=2.0)
    skull(s, h_, (6.3, 6.0, 5.9), (1.2, 1.1, 0.9), -1.7, 0, 1.8)
    s.group(h_, 1.0); s.egg((0, -0.9, 1.2), (7.2, 6.7, 6.6), "cream", tone=0.3).egg((0, 6.8, -2.0), (5.8, 5.6, 5.8), "cream", op=CUT, k=0.6); s.group(n_, 2.0); [s.bent((x * 5.6, -1.4, 1.0, 2.4), (x * 7.0, -1.8, -6.0, 2.5), (x * 6.6, -1.6, -13.0, 1.8), "cream", tone=0.2 - 0.3 * (x > 0)) for x in (-1, 1)]; s.bent((0, -5.4, 2.0, 4.6), (0, -5.0, -6.0, 5.0), (0, -5.0, -14.0, 4.4), "cream", tone=0.1)
    s.group(h_, 0.3); s.ring((0, -0.4, 2.8), 7.0, 0.75, "gold", tone=0.8, pitch=-10, narrow=0.94); s.egg((0, 6.4, 4.0), (1.0, 0.8, 1.3), "glow", tone=1.0)
    o.eyes("shine", 2.7, -0.4, iris="#6a4a3a", colour="brown"); [o.spot("dot", x * 3.0, 1.9, "#3a2226") for x in (-1, 1)]; o.spot("mouth", 0.4, -4.0, "#a04a44")
    return o, dict(face=BROWN, skin=BROWN, teal=TEAL, cream=CREAM, gold=BRASS, wood=WOOD, moss=MOSS, glow=ramp("5a7a9a 7ab0c8 a4dce0 c8f6ea e2fff2 f6fffa ffffff"))


def pernille(way="front", pose=None):
    """She who sells flowers, and is mostly behind them."""
    o = One(way, (0, 1.0, 20.6), pose=pose, size=0.84, big=0.96, nod=-16); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.6, 3.4, 1.1), (2.0, 3.0, 1.4), "boot", tone=1.0) for x in (-1, 1)]
    s.group(b, 2.2); s.turned((0, 0, 0), [(1.2, 7.4), (3.0, 8.4), (6.4, 8.0), (10.4, 4.8), (12.4, 4.2), (15.4, 4.6), (17.0, 2.8)], "rose", tex=folds(6, 1.0, 11))
    for x in (-1, 1): o.sleeve(x, (x * 3.8, -0.2, 15.0, 2.5), (x * 8.0, 0.8, 11.8, 2.9), (x * 5.2, 5.6, 9.6, 1.9), "cream", tex=cuff())
    s.group(b, 0.6); s.turned((0, 0.3, 0), [(2.6, 8.7), (6.4, 8.3), (10.6, 5.1), (11.6, 4.6)], "moss", tone=0.6).box((0, 6, 6.4), (4.2, 7.0, 5.0), "moss", soft=1.4, op=KEEP, k=0.4); [s.at(o.wrist(x)).egg((x * 4.0, 7.0, 9.0), (1.7, 1.6, 1.6), "skin", tone=0.5) for x in (-1, 1)]
    # the armful
    g = o.grip(1); s.group(g, 0.6); s.bent((0.6, 8.6, 3.4, 1.0), (0, 8.6, 7.0, 2.2), (0, 8.2, 11.0, 3.0), "cream", tone=0.6)
    s.group(g, 0.8); [s.egg((4.6 * math.sin(a), 8.0 + 0.8 * math.cos(a), 13.0 + 1.8 * math.cos(a * 2)), (2.0, 1.4, 1.0), "moss", tone=0.4, roll=math.degrees(a) * 0.3) for a in (k * 0.9 for k in range(7))]; s.group(g, 0.25)
    for k, (x, z, c) in enumerate(((-4.8, 13.2, "red"), (-2.0, 15.4, "honey"), (1.2, 14.0, "white"), (4.2, 15.2, "red"), (-0.4, 12.0, "plum"), (3.0, 12.2, "honey"), (-3.4, 11.4, "white"), (5.6, 12.8, "plum"), (-5.6, 15.6, "plum"), (2.0, 16.6, "rose"))): s.egg((x, 9.6 - 0.04 * x * x, z + 0.2), (1.75, 1.2, 1.65), c, tone=0.8).egg((x, 10.6 - 0.04 * x * x, z + 0.3), (0.65, 0.5, 0.65), "honey" if c != "honey" else "rust", tone=1.2, k=0)
    skull(s, h_, (6.4, 6.1, 5.8), (1.0, 0.9, 0.8), -1.8, 0, 2.2); cap_of_hair(s, h_); [s.bent((x * 5.6, 0.2, 0.0, 2.0), (x * 6.6, 0.4, -4.4, 2.2), (x * 6.8, 1.8, -8.4, 0.8), "hair", tone=0.2) for x in (-1, 1)]
    straw = lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * 0.62 + 40, 2.0) < 0.9, -0.6, 0.2)
    s.group(h_, 1.4); s.disc((0, -1.4, 4.2), 10.6, 0.8, "straw", hang=1.4, pitch=-10, roll=-6, tone=0.4, tex=straw).egg((0, -1.4, 5.6), (6.4, 6.0, 4.4), "straw", tone=0.5); s.group(h_, 0.3); s.ring((0, -1.3, 5.6), 6.4, 0.9, "moss", pitch=-10, tone=0.8); [s.egg((x, y, z), (1.6, 1.3, 1.5), c, tone=0.8) for x, y, z, c in ((-4.8, 3.6, 7.0, "rose"), (-2.4, 4.8, 7.6, "white"), (-6.2, 1.6, 6.8, "white"))]
    o.eyes("big", 2.7, -0.8, iris="#7a5a3a", colour="amber"); [o.spot("blush", x * 4.4, -2.8, "#c86a56") for x in (-1, 1)]; o.spot("smile", 0.4, -3.8, "#8e3c34")
    return o, dict(face=BROWN, skin=BROWN, hair=ramp("2a1a26 3f2730 5a3a3c 7a5248 9a6e58 bc9074 dcb898"), rose=ROSE, cream=CREAM, moss=MOSS, white=WHITE, red=RED, honey=MUSTARD, plum=PLUM, rust=RUST, boot=BOOT, straw=ramp("7a5232 a87c42 cfa455 ebc870 fae296 fff2be fffbe0"))


def yrsa(way="front", pose=None):
    """She who sells spices: a yoke over her shoulders and a bowl at each end of it, red, gold and orange."""
    o = One(way, (0, 1.0, 21.6), pose=pose, size=0.84, big=0.96, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.2, 1.1), (1.9, 2.8, 1.4), "honey", tone=0.0) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.0, 6.8), (2.8, 6.8), (8.0, 5.6), (11.4, 4.4), (16.0, 4.6), (18.0, 3.0)], "plum", tex=folds(8, 1.0, 11), tone=0.2)
    for x in (-1, 1): o.sleeve(x, (x * 3.8, -0.2, 15.8, 2.3), (x * 7.6, 0.6, 13.0, 2.4), (x * 8.0, 2.6, 17.4, 1.9), "honey", tone=0.2, tex=cuff())
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 8.0, 3.4, 18.8), (1.6, 1.5, 1.7), "skin", tone=0.5) for x in (-1, 1)]; s.ring((0, 0, 1.4), 6.4, 0.9, "honey", narrow=0.9, tone=0.4); s.turned((0, 0.1, 0), [(9.6, 5.4), (12.0, 4.8)], "teal", tone=0.6); s.limb((2.0, 4.8, 10.4, 1.0), (3.2, 5.6, 4.4, 0.8), "teal", tone=0.8)
    s.group(b, 0.4); s.bent((-15.6, 0.6, 17.6, 0.8), (0, -0.8, 20.6, 1.2), (15.6, 0.6, 17.6, 0.8), "wood", tone=0.9)
    for x, c in ((-1, "spice"), (1, "saffron")):
        sw = o.wave(0.1, 0.9); s.group(b, 0.2); [s.limb((x * 15.4, 0.6, 17.6, 0.35), (x * 15.2 + sw + d, 1.0, 9.6, 0.35), "boot", tone=2.0) for d in (-3.2, 3.2)]; s.group(b, 0.4); s.egg((x * 15.2 + sw, 1.0, 8.6), (4.6, 4.2, 2.8), "wood", tone=0.4).box((x * 15.2 + sw, 1.0, 12.4), (8, 8, 3.2), "wood", op=CUT, k=0.2, soft=0.2); s.group(b, 0.8); s.egg((x * 15.2 + sw, 1.0, 9.2), (4.0, 3.7, 1.4), c, tone=0.4).limb((x * 15.2 + sw, 1.0, 9.4, 2.4), (x * 15.2 + sw, 1.0, 12.4, 0.5), c, tone=0.5)
    skull(s, h_, (6.3, 6.0, 5.8), (1.1, 1.0, 0.9), -1.7, 0, 2.0); cap_of_hair(s, h_, r=(6.9, 6.4, 6.2)); fringe(s, h_, (-3.0, -0.6, 2.0))
    s.group(h_, 1.0); s.egg((0, -1.4, 2.0), (7.6, 7.0, 6.8), "rose", tone=0.2, tex=folds(5, 0.7, 6)).box((0, 7.4, -3.2), (12, 6.2, 6.6), "rose", op=CUT, k=0.6, soft=1.0); s.group(n_, 1.6); s.bent((3.6, -5.0, 0.0, 2.6), (6.6, -4.0, -6.0, 2.6), (7.8 + o.wave(0, 0.8), -2.0, -12.0, 1.2), "rose", tone=0.2); s.group(h_, 0.2); [s.egg((x, 6.0 - 0.10 * x * x, 3.6), (0.75, 0.6, 0.9), "honey", tone=1.6) for x in (-4.4, -2.2, 0, 2.2, 4.4)]
    o.eyes("big", 2.7, -0.7, iris="#6a4a2a", colour="copper"); o.spot("mouth", 0.4, -3.9, "#a83c3c"); [o.spot("dot", 0.4, 2.0, "#d8483e")]
    return o, dict(face=TAN, skin=TAN, hair=COAL, plum=PLUM, honey=MUSTARD, teal=TEAL, wood=WOOD, boot=BOOT, rose=ROSE, spice=ramp("5b1b28 8a2a2a b83c2a da5a30 f0803c fba858 ffd08a"), saffron=ramp("7a3a1c a85a20 d8862a f6b03a ffd056 ffe886 fff6c0"))


def bo(way="front", pose=None):
    """He who draws maps and is always a little lost: rolls of them stand out behind him like a peacock's tail, and he is looking at one."""
    o = One(way, (0, 1.6, 20.4), pose=pose, size=0.84, big=0.96, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 2.8, 1.5, "boot", (2.4, 3.6, 2.0), "leather", 6.4, 2.5)
    s.group(b, 2.2); s.turned((0, 0, 0), [(4.0, 6.6), (5.6, 6.6), (10.0, 5.4), (14.6, 4.6), (16.4, 3.0)], "honey", tex=folds(6, 0.9, 10))
    for x in (-1, 1): o.sleeve(x, (x * 3.8, -0.2, 14.4, 2.5), (x * 7.8, 1.4, 11.6, 2.6), (x * 6.4, 5.8, 11.0, 1.9), "honey", tex=cuff())
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 5.8, 7.4, 11.0), (1.7, 1.5, 1.7), "skin", tone=0.5) for x in (-1, 1)]
    s.group(o.grip(1), 0.2); s.box((0, 8.4, 10.6), (5.6, 0.5, 3.8), "paper", soft=0.3, tone=0.6, pitch=-20); [s.box((x, 9.0 + 0.2 * z, 10.8 + z), (w, 0.5, 0.45), c, soft=0.1, tone=1.0, pitch=-20) for x, z, w, c in ((-2.4, 1.2, 1.6, "moss"), (1.6, 0.6, 2.0, "blue"), (-1.0, -0.8, 1.8, "red"), (2.4, -1.6, 1.0, "moss"))]
    s.group(b, 0.6); s.box((0, -5.2, 11.0), (4.4, 2.0, 4.6), "leather", soft=1.2, tone=0.4); s.group(b, 0.3)
    for k, (x, a, l, c) in enumerate(((-3.6, -20, 17.6, "paper"), (-0.6, -4, 21.4, "sky"), (2.4, 9, 18.8, "paper"), (4.8, 27, 15.6, "blush"))):
        q, w = math.sin(math.radians(a)), math.cos(math.radians(a)); e = (x + l * q, -5.6, 12.0 + l * w); s.group(b, 0.2); s.limb((x, -5.6, 12.0, 2.1), (*e, 2.1), c, tone=0.5).egg((e[0] + 1.2 * q, -5.2, e[2] + 1.8 * w), (1.2, 1.1, 0.9), "boot", tone=0.6, roll=a); s.ring((x + 0.60 * l * q, -5.6, 12.0 + 0.60 * l * w), 2.0, 0.55, ("red", "honey", "blue", "moss")[k], tone=0.8, roll=a)
    s.group(b, 0.8); s.ring((0, 0.8, 14.8), 4.2, 1.8, "blue", tex=ribbed(1.4, 0.9), tone=0.8)
    skull(s, h_, (6.4, 6.1, 5.8), (1.1, 1.2, 0.9), -1.6, 1.0, 2.0); cap_of_hair(s, h_)
    for k in range(20):
        a, e = k * 2.39996, math.asin(1 - 2 * (k + 0.5) / 20); q = (7.0 * math.cos(e) * math.sin(a), 6.2 * math.cos(e) * math.cos(a) - 0.8, 6.2 * math.sin(e) + 1.6)
        if q[1] > 1.8 and q[2] < 2.6: continue
        s.egg(q, (2.3, 2.3, 2.1), "hair", tone=0.45 * (k % 3 - 1))
    o.eyes("glasses", 2.7, -0.3, iris="#4a3a3c", colour="grey"); [o.spot("blush", x * 4.6, -3.0, "#f59a82") for x in (-1, 1)]; o.spot("mouth", 0.4, -4.2, "#b0564c")
    return o, dict(face=SKIN, skin=SKIN, hair=CHESTNUT, honey=MUSTARD, leather=LEATHER, boot=BOOT, paper=ramp("8a6a4c b0905f d2b47e ead2a0 f6e6c0 fdf4dc fffdf2"), sky=ramp("5a6a88 7a90ac 9ab4c8 b8d0da d2e4e6 e8f4f0 fafffa"), blush=ramp("8a5a5c b07a72 d29c8a eabca2 f6d6be fdeada fff8f0"), red=RED, blue=BLUE, moss=MOSS, rust=RUST)


def torben(way="front", pose=None):
    """The changer of coins: mostly a fur collar, with a small pleased head on top and a pair of scales that never quite agree with yours."""
    o = One(way, (0, 1.8, 21.0), pose=pose, size=0.84, big=0.94, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck; fur = lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 7.0 + p[:, 2] * 0.8 + 40, 2.0) < 0.8, -0.7, 0.3)
    s.group(b, 1.0); [s.at(o.foot(x)).egg((x * 3.0, 3.0, 1.3), (2.2, 3.6, 1.6), "boot", tone=0.6) for x in (-1, 1)]
    s.group(b, 3.0); s.turned((0, 0, 0), [(1.8, 7.6), (3.4, 8.4), (8.0, 9.0), (12.4, 7.8), (16.2, 5.0)], "plum", tex=folds(6, 0.8, 8))
    o.sleeve(-1, (-5.0, 0, 13.6, 3.0), (-10.0, 1.6, 10.6, 3.2), (-5.0, 7.6, 9.4, 2.5), "plum"); o.sleeve(1, (5.0, 0, 13.6, 3.0), (10.0, 2.0, 11.6, 3.2), (10.2, 6.0, 14.0, 2.5), "plum")
    s.group(b, 0.8); s.at(o.wrist(-1)).ring((-5.6, 7.0, 9.6), 2.3, 1.2, "fur", roll=70, tone=0.4).egg((-2.8, 9.0, 9.2), (2.0, 1.7, 1.8), "skin", tone=0.4).at(o.wrist(1)).ring((10.2, 5.8, 13.2), 2.3, 1.2, "fur", tone=0.4).egg((10.2, 6.8, 15.8), (1.9, 1.7, 1.9), "skin", tone=0.4)
    s.group(b, 0.6); s.ring((0, 0.2, 2.6), 8.0, 1.4, "fur", narrow=0.9, tex=fur, tone=0.4); s.limb((0, 9.0, 4.0, 1.3), (0, 6.6, 13.0, 1.3), "fur", tex=fur, tone=0.5); s.group(b, 1.6); s.ring((0, 0.6, 16.0), 6.0, 3.0, "fur", tex=fur, tone=0.5); s.group(b, 0.3); s.egg((0, 8.4, 13.6), (1.3, 0.8, 1.3), "gold", tone=1.4)
    sw = o.wave(0, 0.7); g = o.grip(1); s.group(g, 0.25); s.limb((10.4, 7.6, 16.4, 0.5), (10.4, 7.6, 19.6, 0.5), "gold", tone=0.6).limb((5.4, 7.6, 18.8 + sw, 0.55), (15.4, 7.6, 18.8 - sw, 0.55), "gold", tone=1.0); [s.limb((x, 7.6, 18.6 + d, 0.28), (x, 7.6, 13.4 + d, 0.28), "gold", tone=0.2).disc((x, 7.6, 12.8 + d), 2.5, 0.6, "gold", hang=-0.6, tone=0.8) for x, d in ((5.4, sw), (15.4, -sw))]; s.egg((15.4, 7.8, 13.8 - sw), (1.4, 1.2, 0.8), "gold", tone=2.0)
    skull(s, h_, (6.2, 6.0, 5.8), (1.6, 1.4, 1.2), -1.5, 0.9, 2.4); cap_of_hair(s, h_, r=(6.8, 6.4, 6.0), face=(5.7, 6.0, 5.8), low=-1.4)
    beard(s, n_, ((-4.8, -5.2, 1.7), (-3.0, -6.4, 1.8), (-1.0, -7.0, 1.9), (1.0, -7.0, 1.9), (3.0, -6.4, 1.8), (4.8, -5.2, 1.7)), root=4.0, belly=6.4, tip=0.75, tone=0.5, way=way); tash(s, h_, (6.6, 5.0, -1.6), 1.0, tone=1.0, y=7.2, way=way)
    s.group(h_, 0.8); s.turned((0, -0.6, 0), [(3.0, 5.8), (4.6, 5.8), (9.6, 4.8)], "red", tone=0.4); s.group(h_, 0.3); s.limb((0, -0.6, 9.8, 0.6), (4.4, 0.6, 9.6, 0.5), "gold", tone=1.0).limb((4.4, 0.6, 9.6, 0.5), (5.6 + o.wave(0, 0.8), 1.4, 5.6, 0.9), "gold", tone=1.0)
    o.eyes("shine", 2.6, -0.2, painted=0, turned=True, fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="amber", eye="round", up=0, tilt=1); return o, dict(face=TAN, skin=TAN, hair=COAL, plum=PLUM, fur=ramp("4a2c2c 6e4538 976748 bf8f62 dcb482 f0d2a6 fdebcc"), gold=BRASS, red=RED, boot=BOOT)


def odd(way="front", pose=None):
    """He with one eye and three stories about the other: thin as a poker, a hat like a chimney, tails to his heels and a cane he does not need."""
    o = One(way, (0, 1.4, 23.8), pose=pose, size=0.82, big=0.94, nod=-14, roll=3); s, b, h_, n_ = o.s, o.body, o.head, o.neck; stripe = lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1] + 1e-6) * 5.0 + 40, 2.0) < 1.0, -1.2, 0.4)
    boots(o, 2.2, 1.6, "boot", (2.0, 4.2, 1.8), "plum", 10.0, 2.0, 0.6)
    s.group(b, 1.8); s.turned((0, 0, 0), [(8.4, 4.2), (10.6, 4.0), (15.0, 4.6), (18.8, 4.8), (20.4, 3.0)], "teal"); [s.bent((x * 2.6, -2.6, 11.0, 2.2), (x * 3.4, -4.0, 7.0, 2.4), (x * 4.4 + o.wave(0, 0.8), -4.6, 1.8, 0.6), "teal", tone=-0.2) for x in (-1, 1)]
    o.sleeve(-1, (-4.2, -0.2, 18.2, 2.4), (-8.2, 0.4, 14.6, 2.4), (-5.2, 4.2, 12.0, 1.9), "teal"); o.sleeve(1, (4.2, -0.2, 18.2, 2.4), (8.2, 1.4, 14.6, 2.4), (8.6, 5.4, 13.2, 1.9), "teal")
    s.group(b, 0.4); s.at(o.wrist(-1)).ring((-5.6, 3.6, 12.2), 1.9, 0.9, "red", tone=0.6, roll=50).egg((-4.0, 5.4, 11.4), (1.6, 1.5, 1.6), "skin", tone=0.4).at(o.wrist(1)).ring((8.5, 4.6, 13.4), 1.9, 0.9, "red", tone=0.6, pitch=60).egg((8.6, 6.8, 13.2), (1.7, 1.5, 1.6), "skin", tone=0.4)
    s.group(o.grip(1), 0.3); s.limb((9.4, 8.4, 0.8, 0.6), (8.6, 7.2, 15.0, 0.6), "boot", tone=0.6).egg((8.6, 7.2, 16.0), (1.4, 1.3, 1.4), "gold", tone=1.2)
    s.group(b, 0.5); s.turned((0, 0.7, 0), [(10.4, 3.9), (15.0, 4.4), (18.4, 4.2)], "red", tex=stripe).box((0, 6, 14.0), (2.2, 7.0, 5.0), "red", soft=0.8, op=KEEP, k=0.3); [s.egg((0, 5.6, z), (0.6, 0.5, 0.6), "gold", tone=1.4) for z in (12.0, 14.4)]; s.egg((0, 5.6, 17.8), (2.0, 1.0, 1.2), "cream", tone=1.0)
    skull(s, h_, (6.0, 5.8, 6.0), (1.2, 1.6, 1.1), -1.2, 1.0, 0); s.group(h_, 0.8); [s.bent((x * 5.6, -0.4, 2.0, 1.6), (x * 6.8, -0.2, -1.6, 2.0), (x * 8.0, 0.6, -4.8, 0.6), "hair", tone=0.2) for x in (-1, 1)]; s.egg((0, -1.4, 0.6), (6.5, 5.8, 5.8), "hair")
    tash(s, h_, (6.8, 4.8, -0.6), 0.9, y=6.8, z=-3.0, tone=0.9); s.group(h_, 0.5); s.bent((0, 5.6, -4.8, 1.4), (0, 6.6, -7.0, 1.2), (0.4, 6.4, -9.6, 0.4), "hair", tone=0.8)
    s.group(h_, 0.7); s.disc((0, -0.8, 3.8), 8.6, 0.8, "hat", hang=-1.0, pitch=-10, roll=6, tone=0.2).turned((0.4, -1.4, 0), [(4.0, 5.2), (6.0, 5.0), (13.0, 5.6), (15.6, 6.2)], "hat", tone=0.2, pitch=-8, roll=4); s.group(h_, 0.3); s.ring((0.6, -1.4, 5.8), 5.2, 1.1, "red", pitch=-10, roll=5, tone=0.6); s.box((4.2, 2.8, 8.0), (1.3, 0.3, 1.8), "cream", soft=0.2, tone=1.0, roll=18)
    s.group(h_, 0.3); s.egg((2.6, 5.0, 0.2), (1.9, 1.0, 1.7), "coal", tone=-0.4).bent((0.6, 5.6, 1.6, 0.4), (-3.0, 4.8, 3.0, 0.4), (-6.0, 1.0, 3.2, 0.4), "coal", tone=-0.4)
    o.eyes("shine", 2.6, 0.0, r=(6.0, 5.8, 6.0), painted=0); o.one = -1; return o, dict(face=SKIN, skin=SKIN, hair=STONEHAIR, teal=TEAL, plum=PLUM, red=RED, cream=CREAM, gold=BRASS, hat=NIGHT, boot=BOOT, coal=COAL)


def jonas(way="front", pose=None):
    """The monk: round, bare of head and easy of mind, beads as big as apples, and his feet not always quite on the floor."""
    o = One(way, (0, 2.4, 18.6), pose=pose, size=0.86, big=0.98, nod=-12, gait=(1.8, 1.2, 1.4, 2.0, 10.0)); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.8, 4.4, 1.0), (2.0, 3.0, 1.3), "skin", tone=0.2) for x in (-1, 1)]
    s.group(b, 3.0); s.turned((0, 0, 0), [(1.0, 8.0), (2.8, 8.0), (8.0, 7.0), (12.4, 6.4), (15.4, 4.0)], "honey", tex=folds(7, 1.0, 10))
    for x in (-1, 1): o.sleeve(x, (x * 4.8, 0, 13.2, 3.0), (x * 9.0, 2.0, 9.6, 3.6), (x * 3.0, 7.4, 8.4, 3.2), "honey", k=2.6)
    s.group(b, 0.8); s.bent((-5.4, 2.0, 15.2, 2.2), (0, 6.8, 11.0, 2.4), (6.8, 4.4, 5.8, 2.6), "red", tone=0.3, tex=lambda p, n, a: np.where(np.mod(a * 7, 1) < 0.24, -0.8, 0.1)); s.group(b, 0.3); s.ring((0, 0, 1.4), 7.6, 0.8, "red", narrow=0.9, tone=0.2)
    s.group(b, 0.2)
    for k in range(13):
        a = math.radians(-120 + 20 * k); s.egg((6.6 * math.sin(a), 2.4 + 6.4 * math.cos(a), 14.6 - 4.6 * max(0, math.cos(a))), (1.75, 1.6, 1.65), "wood", tone=0.8 - 0.6 * (k % 2))
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 1.3, 10.4, 7.6), (1.2, 1.2, 2.0), "skin", tone=0.6) for x in (-1, 1)]
    skull(s, h_, (6.9, 6.6, 6.4), (1.7, 1.6, 1.3), -1.5, 1.4, 2.6); s.group(h_, 0.5); [s.limb((x * 1.8, 6.4, 2.6, 0.45), (x * 4.2, 5.6, 2.7, 0.45), "brow") for x in (-1, 1)]
    o.eyes("smile", 3.0, 0.0, lash="#2a1620", painted=1, up=0, colour="brown"); o.spot("smile", 0.4, -4.4, "#5a2a2c"); return o, dict(face=ramp("3d2029 5d3433 7a4638 9c6248 bc855e d8a87c f0cda4"), skin=ramp("3d2029 5d3433 7a4638 9c6248 bc855e d8a87c f0cda4"), honey=MUSTARD, red=RED, wood=WOOD, brow=ramp("2a1620 2a1620 2e1a22 321c24 3a2228 42282c 4a2e30"))


def ida(way="front", pose=None):
    """Just married: hair down to the floor with the whole meadow in it."""
    o = One(way, (0, 1.0, 20.2), pose=pose, size=0.82, big=0.98, nod=-16, roll=4); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.2, 1.0), (1.7, 2.7, 1.3), "white", tone=0.4) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.0, 7.8), (2.8, 7.6), (7.6, 6.0), (11.0, 4.2), (15.2, 4.4), (17.0, 2.8)], "rose", tex=folds(8, 1.0, 11), tone=0.2)
    for x in (-1, 1): o.sleeve(x, (x * 3.6, -0.2, 14.8, 2.2), (x * 7.0, 1.0, 11.8, 2.4), (x * 3.6, 5.8, 10.0, 1.8), "rose", tone=0.4, tex=cuff(0.86, -1.6))
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 1.6, 7.2, 10.0), (1.6, 1.4, 1.5), "skin", tone=0.5) for x in (-1, 1)]; s.ring((0, 0, 1.4), 7.4, 0.9, "white", narrow=0.9, tone=0.2); s.ring((0, 0.1, 11.4), 4.3, 0.9, "white", tone=0.4); s.group(o.grip(1), 0.2); [s.egg((x, 8.6, z), (1.2, 0.9, 1.1), c, tone=0.8) for x, z, c in ((-1.0, 12.0, "white"), (1.0, 12.6, "honey"), (0.2, 13.6, "rose"), (2.2, 11.8, "white"))]
    # her hair: a cloak of it
    s.group(b, 2.2); s.turned((0, -3.6, 0), [(1.6, 7.6), (4.0, 7.8), (10.0, 6.8), (16.0, 6.6), (20.0, 6.0)], "hair", tex=grain(1.5, 0.8)); s.box((0, 8.4, 9.0), (16, 8.6, 15), "hair", op=CUT, k=0.6, soft=1.0); [s.bent((x * 5.8, -1.0, 17.0, 2.6), (x * 7.8 + o.wave(0, 0.5), 0.6, 10.6, 2.6), (x * 7.0 + o.wave(0.1, 1.2), 1.0, 3.0, 1.4), "hair", tone=0.2) for x in (-1, 1)]
    skull(s, h_, (6.4, 6.1, 5.9), (0.8, 0.8, 0.7), -1.9, 0, 2.5); cap_of_hair(s, h_, tex=grain(1.2, 0.6)); [s.bent((x * 0.4, 4.8, 5.6, 1.4), (x * 4.6, 5.6, 3.2, 1.7), (x * 7.0, 2.2, -4.4, 1.2), "hair", tone=0.3) for x in (-1, 1)]
    s.group(h_, 0.25)
    for k in range(9): a = math.radians(-100 + 25 * k); s.egg((7.0 * math.sin(a), 6.0 * math.cos(a) - 0.6, 3.6 + 1.0 * math.cos(a)), (1.45, 1.25, 1.35), ("white", "rose", "moss")[k % 3], tone=0.8)
    s.group(b, 0.2); [s.egg((x, y, z), (1.1, 1.0, 1.1), c, tone=0.9) for x, y, z, c in ((-7.6, 2.8, 12.0, "white"), (7.8, 2.8, 8.6, "rose"), (-7.0, 3.0, 6.0, "honey"), (0, -11.4, 13.0, "white"), (-3.8, -10.8, 8.0, "rose"), (3.6, -10.8, 5.0, "honey"), (3.0, -10.8, 16.0, "rose"))]
    o.eyes("big", 2.8, -1.0, iris="#5a7a8a", fit=dict(side=(0, 1, 0), west=(0, 0, -1)), colour="teal"); [o.spot("blush", x * 4.5, -3.0, "#f58a80") for x in (-1, 1)]; o.spot("smile", 0.4, -4.0, "#b4504c")
    return o, dict(face=SKIN, skin=SKIN, hair=ramp("3a1c26 5c2e2c 84492f ac6a3c cc8c4e e8b272 fcdca4"), rose=ROSE, white=WHITE, honey=MUSTARD, moss=MOSS)


def emil(way="front", pose=None):
    """Just married too, and carrying everything: a suit cut for his uncle, a bow tie, a suitcase in each hand and two more on his back."""
    o = One(way, (0, 1.2, 21.6), pose=pose, size=0.82, big=0.96, nod=-16, gait=(2.6, 1.8, 0.8, 5.0, 6.0)); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 2.8, 1.5, "boot", (2.4, 3.6, 2.0), "blue", 8.0, 2.8)
    s.group(b, 2.2); s.turned((0, 0, 0), [(6.0, 6.0), (8.0, 5.8), (12.0, 5.0), (16.0, 5.2), (17.8, 3.2)], "blue", tone=0.2)
    for x in (-1, 1): o.sleeve(x, (x * 4.4, -0.2, 15.6, 2.7), (x * 8.0, 0.4, 12.0, 2.8), (x * 8.8, 1.6, 8.8, 2.3), "blue", tone=0.2)
    s.group(b, 0.5); s.turned((0, 0.6, 0), [(8.0, 5.6), (12.0, 4.9), (17.0, 4.4)], "cream", tone=0.6).box((0, 6, 14.0), (1.9, 7.0, 6.0), "cream", soft=0.6, op=KEEP, k=0.3); [s.at(o.wrist(x)).ring((x * 8.9, 1.8, 7.8), 1.9, 0.7, "cream", tone=1.0).egg((x * 9.0, 2.0, 6.8), (1.7, 1.6, 1.6), "skin", tone=0.5) for x in (-1, 1)]
    s.group(b, 0.3); [s.egg((x * 1.9, 5.8, 15.6), (1.9, 0.9, 1.4), "red", tone=0.8, roll=x * -14) for x in (-1, 1)]; s.egg((0, 6.2, 15.6), (0.8, 0.8, 0.8), "red", tone=0.2)
    for x, c in ((-1, "leather"), (1, "rust")): f = o.grip(x); s.group(f, 0.3); s.box((x * 10.0, 2.2, 3.0), (3.0, 4.4, 2.9), c, soft=0.7, tone=0.5); [s.box((x * 10.0, 2.2 + y, 3.0), (3.15, 0.45, 3.05), "boot", soft=0.3, tone=0.8) for y in (-2.0, 2.0)]; s.limb((x * 9.6, 0.8, 6.4, 0.4), (x * 9.6, 3.6, 6.4, 0.4), "boot", tone=0.6)
    s.group(b, 0.4); s.box((0, -6.8, 10.0), (6.4, 2.8, 3.4), "moss", soft=0.7, tone=0.4); s.box((0.6, -6.8, 16.8), (5.0, 2.6, 2.8), "leather", soft=0.7, tone=0.8); [s.box((x, -7.0, 12.6), (0.5, 3.4, 6.6), "boot", soft=0.3, tone=0.8) for x in (-3.4, 3.4)]
    skull(s, h_, (6.4, 6.0, 5.8), (1.0, 1.0, 0.8), -1.7, 1.1, 2.2); cap_of_hair(s, h_, low=-1.4); s.group(h_, 0.8); s.bent((-4.6, 4.2, 5.0, 1.9), (0.4, 6.6, 7.2, 2.5), (6.4, 4.6, 7.0, 0.7), "hair", tone=0.6).bent((4.4, 4.2, 4.6, 1.6), (5.8, 4.0, 1.6, 1.4), (6.0, 3.0, -1.4, 0.4), "hair", tone=0.1)
    o.eyes("big", 2.7, -0.9, iris="#5a7aa0", fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="blue"); [o.spot("blush", x * 4.5, -3.0, "#f58f80") for x in (-1, 1)]; o.spot("smile", 0.4, -4.0, "#b0564c")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, blue=BLUE, cream=CREAM, red=RED, leather=LEATHER, rust=RUST, moss=MOSS, boot=BOOT)


def lone(way="front", pose=None):
    """The painter: a beret like a plate, half the picture on her smock, a palette, and an easel on her back that catches on doors."""
    o = One(way, (0, 1.2, 20.6), pose=pose, size=0.84, big=0.98, nod=-14, roll=4); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    blots = lambda p, n, a: np.zeros(len(p))
    boots(o, 2.6, 1.5, "boot", (2.3, 3.4, 1.9), "blue", 5.6, 2.3)
    s.group(b, 2.2); s.turned((0, 0, 0), [(3.0, 8.0), (4.6, 8.0), (9.0, 6.4), (13.4, 5.2), (16.6, 3.0)], "cream", tex=folds(8, 1.0, 11), tone=0.2)
    o.sleeve(-1, (-3.8, -0.2, 14.6, 2.7), (-7.8, 1.0, 11.4, 3.0), (-7.6, 5.0, 9.6, 2.1), "cream", tex=cuff()); o.sleeve(1, (3.8, -0.2, 14.6, 2.7), (8.0, 1.0, 13.0, 3.0), (9.2, 4.4, 14.6, 2.1), "cream", tex=cuff())
    s.group(b, 0.2); [s.egg((x, y, z), (r, 0.7, r), c, tone=0.8) for x, y, z, r, c in ((-3.0, 6.4, 6.4, 1.3, "blue"), (1.6, 6.6, 5.0, 1.0, "red"), (3.8, 5.4, 8.2, 1.2, "honey"), (-1.0, 5.8, 9.6, 0.9, "moss"), (-5.4, 4.8, 9.2, 0.9, "rose"), (5.6, 5.2, 4.4, 0.9, "teal"))]
    s.group(b, 0.5); s.at(o.wrist(-1)).egg((-7.4, 6.2, 9.0), (1.7, 1.6, 1.6), "skin", tone=0.5).at(o.wrist(1)).egg((9.4, 5.2, 16.0), (1.6, 1.5, 1.7), "skin", tone=0.5)
    f = o.grip(-1); s.group(f, 0.3); s.disc((-8.6, 8.6, 9.8), 4.6, 0.6, "wood", tone=1.0, pitch=-36, narrow=0.8); s.group(f, 0.2); [s.egg((-8.6 + 2.9 * math.cos(q), 8.8 + 1.6 * math.sin(q), 10.6 - 1.2 * math.sin(q)), (1.1, 0.9, 0.8), c, tone=1.0) for q, c in ((0.3, "red"), (1.3, "honey"), (2.3, "teal"), (3.3, "blue"), (4.3, "cream"))]
    s.group(o.grip(1), 0.3); s.limb((9.6, 6.0, 14.6, 0.5), (11.2, 5.2, 21.0, 0.5), "wood", tone=1.4).egg((11.6, 5.0, 22.8), (0.9, 0.8, 1.6), "red", tone=1.0, roll=14)
    s.group(b, 0.3); [s.limb((x0, -5.6, 2.6, 0.7), (x1, -6.0, 26.4, 0.7), "wood", tone=0.8) for x0, x1 in ((-6.4, -1.6), (6.4, 1.6))]; s.limb((-6.8, -5.4, 9.0, 0.7), (6.8, -5.4, 9.0, 0.7), "wood", tone=1.0); s.box((0, -6.8, 16.0), (6.0, 0.6, 5.0), "canvas", soft=0.2, tone=0.8); s.group(b, 0.2); s.box((0, -7.6, 14.0), (5.2, 0.4, 2.2), "moss", soft=0.2, tone=0.6).egg((2.4, -7.6, 18.2), (1.4, 0.5, 1.4), "honey", tone=1.4, k=0)
    s.group(b, 0.8); s.ring((0, 0.8, 15.0), 4.0, 1.8, "teal", tex=ribbed(1.4, 0.9), tone=0.6).bent((-2.6, 4.0, 14.6, 1.4), (-3.8 + o.wave(0, 0.4), 5.8, 11.8, 1.5), (-4.4 + o.wave(0.1, 1.0), 6.4, 8.6, 1.2), "teal", tex=rings(5, 0.9, 0.42), tone=0.6)
    skull(s, h_, (6.5, 6.1, 5.9), (0.9, 0.9, 0.8), -1.8, 0, 2.3); cap_of_hair(s, h_); [s.bent((x * 6.0, 0.4, 1.0, 1.8), (x * 6.9, 0.6, -2.4, 2.0), (x * 6.0, 2.2, -5.6, 0.9), "hair", tone=0.2) for x in (-1, 1)]; fringe(s, h_, (-3.8, -1.3, 1.2, 3.6), tone=0.3)
    s.group(h_, 1.2); s.egg((1.2, -1.2, 5.6), (9.4, 8.2, 3.0), "red", tone=0.2, roll=12); s.group(h_, 0.4); s.ring((0, -0.4, 4.2), 6.8, 0.8, "red", tone=-0.8, pitch=-6); s.limb((2.0, -1.6, 8.4, 0.6), (2.6, -1.8, 10.0, 0.5), "red", tone=0.6)
    o.eyes("big", 2.8, -1.0, iris="#4a6a6a", fit=dict(west=(0, 0, 1)), colour="teal", near=7.0); o.spot("dot", -4.4, -2.6, "#4a7ac0"); o.spot("dot", 4.6, -2.4, "#e0903a"); o.spot("mouth", 0.4, -4.1, "#b4504c")
    return o, dict(face=SKIN, skin=SKIN, hair=COAL, cream=CREAM, canvas=WHITE, blue=BLUE, red=RED, honey=MUSTARD, moss=MOSS, rose=ROSE, teal=TEAL, wood=WOOD, boot=BOOT)


def asta(way="front", pose=None):
    """She who knows what happens next: a tent of shawls, coins that ring when she turns her head, and a ball that is lit from inside."""
    o = One(way, (0, 1.8, 20.6), pose=pose, size=0.84, big=0.98, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck; tassel = lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 11 + 40, 2.0) < 0.9, -1.0, 0.4)
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.0, 1.0), (1.8, 2.8, 1.3), "gold", tone=0.2) for x in (-1, 1)]
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.0, 9.0), (2.8, 8.8), (8.0, 7.0), (12.0, 5.4)], "red", tex=folds(9, 1.1, 10)); s.group(b, 0.3); s.ring((0, 0, 1.4), 8.4, 0.9, "gold", narrow=0.9, tone=0.4)
    s.group(b, 2.4); s.turned((0, 0, 0), [(8.6, 8.8), (10.0, 8.4), (14.0, 6.2), (17.6, 3.8)], "plum", tone=0.3, tex=lambda p, n, a: np.where(np.mod(p[:, 2] * 0.6 + 40, 2) < 0.6, 0.9, 0))
    for x in (-1, 1): o.sleeve(x, (x * 4.6, 0.4, 14.6, 2.8), (x * 8.6, 2.2, 11.0, 3.0), (x * 4.0, 7.6, 10.0, 2.0), "plum", tone=0.3)
    s.group(b, 0.4); s.ring((0, 0, 8.8), 8.2, 0.9, "gold", tex=tassel, narrow=0.9, tone=0.4); s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 3.2, 9.6, 9.6), (1.8, 1.6, 1.7), "skin", tone=0.5) for x in (-1, 1)]; s.group(b, 0.2); [s.at(o.wrist(x)).ring((x * 4.0, 8.2, 9.8), 1.7, 0.6, "gold", tone=1.2, roll=x * 70) for x in (-1, 1)]
    s.group(b, 0.3); s.egg((0, 11.2, 13.4 + o.wave(0, 0.7)), (3.4, 3.2, 3.3), "ball", tone=1.4, tex=lambda p, n, a: 0.9 * np.sin(p[:, 0] * 1.5 + p[:, 2] * 1.1 + 6.28 * o.pose.beat)); s.ring((0, 10.8, 9.8), 2.2, 0.8, "gold", tone=0.8)
    skull(s, h_, (6.4, 6.1, 5.8), (1.2, 1.2, 1.0), -1.6, 0, 2.0); cap_of_hair(s, h_); [s.bent((x * 5.6, 0.2, 0.0, 2.2), (x * 7.4, 0.8, -5.0, 2.4), (x * 7.0, 2.6, -10.0, 0.8), "hair", tone=0.3, tex=rings(4, 0.6, 0.3)) for x in (-1, 1)]
    s.group(h_, 1.0); s.egg((0, -1.2, 2.0), (7.6, 6.9, 6.6), "plum", tone=0.0).box((0, 7.4, -3.4), (12, 6.0, 6.8), "plum", op=CUT, k=0.5, soft=1.0); s.group(h_, 0.2); s.ring((0, -0.4, 3.0), 7.1, 0.6, "gold", pitch=-8, tone=0.6); [s.egg((x, 6.6 - 0.11 * x * x, 2.2 + 0.03 * x * x), (0.85, 0.5, 1.0), "gold", tone=1.6) for x in (-5.0, -2.6, 0, 2.6, 5.0)]; [s.ring((x * 6.4, 2.4, -4.6), 1.6, 0.45, "gold", tone=1.6, pitch=-90) for x in (-1, 1)]
    o.eyes("big", 2.8, -0.9, iris="#7a5aa0", fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="violet"); o.spot("mouth", 0.4, -3.9, "#b03440"); o.spot("dot", 2.0, -3.0, "#6a3a34")
    return o, dict(face=TAN, skin=TAN, hair=COAL, red=RED, plum=PLUM, gold=BRASS, ball=ramp("3a4a9a 5a78c8 80a8e6 a8d2f6 cdeefc eafcff ffffff"))


def kaj(way="front", pose=None):
    """The tinkerer: half of him is on his back, and it smokes. A lamp on a jointed arm hangs over his own head, so that he always has light."""
    o = One(way, (0, 2.6, 17.4), pose=pose, size=0.82, big=1.0, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck; w = o.wave(0, 1.0)
    boots(o, 3.2, 1.8, "boot", (3.0, 4.2, 2.6), "blue", 6.0, 2.9)
    s.group(b, 2.4); s.turned((0, 0.4, 0), [(4.2, 6.4), (6.0, 6.6), (10.0, 5.8), (13.4, 4.8), (15.2, 3.0)], "cream")
    for x in (-1, 1): o.rolled(x, (x * 4.2, 0, 13.2, 2.7), (x * 7.8, 0.8, 11.2, 2.7), (x * 8.2, 2.6, 9.4, 2.3), ((x * 7.8, 4.6, 8.2, 1.9), (0, 0, 0, 1.9)), (x * 6.4, 6.6, 8.2, 1.7), "cream", "skin", tex=cuff())
    s.group(b, 0.8); [o.bare(x) for x in (-1, 1)]; s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 5.8, 7.6, 8.2), (2.2, 2.0, 2.0), "leather", tone=1.0) for x in (-1, 1)]
    s.group(b, 0.6); s.turned((0, 0.8, 0), [(3.6, 7.0), (6.0, 6.9), (10.0, 6.1), (13.0, 5.2)], "leather", tone=0.6).box((0, 6, 8.0), (4.4, 7.0, 6.4), "leather", soft=1.2, op=KEEP, k=0.4); s.group(b, 0.3); s.box((0, 7.6, 6.2), (2.6, 0.7, 1.8), "leather", soft=0.4, tone=1.4); [s.limb((x, 8.2, 6.4, 0.5), (x + d, 8.2, 10.0, 0.6), c, tone=1.0) for x, d, c in ((-1.4, -0.4, "iron"), (0.2, 0, "wood"), (1.6, 0.4, "iron"))]
    s.group(o.grip(-1), 0.3); s.limb((-6.4, 8.8, 7.4, 0.8), (-7.0, 9.2, 14.0, 0.8), "iron", tone=0.8); s.ring((-7.2, 9.2, 15.8), 1.7, 0.75, "iron", pitch=-90, tone=1.0)
    # the machine
    s.group(b, 0.8); s.egg((0, -7.2, 14.0), (8.0, 4.6, 7.6), "copper", tone=0.3, tex=lambda p, n, a: np.where(np.abs(np.mod(p[:, 2] + 40, 5.0) - 2.5) < 0.5, -1.0, 0.1)); s.group(b, 0.3); s.ring((0, -7.2, 14.0), 7.0, 0.9, "brass", tone=0.6, pitch=90, narrow=0.92); [s.egg((x, -11.4, z), (2.0, 0.8, 2.0), c, tone=1.0) for x, z, c in ((-3.2, 16.4, "cream"), (3.0, 15.8, "glass"))]; s.limb((-3.2, -12.2, 16.4, 0.4), (-2.2 + w, -12.2, 17.6, 0.3), "red", tone=1.0)
    s.limb((-6.4, -6.6, 18.0, 1.6), (-7.6, -6.6, 27.0, 1.6), "iron", tone=0.4).ring((-7.7, -6.6, 27.4), 1.6, 0.8, "iron", tone=1.2); s.group(b, 0.8); [s.egg((-7.8 + 2.2 * math.sin(u * 5 + k), -6.6, 29.0 + 9.0 * u), (1.2 + 1.6 * u,) * 3, "smoke", tone=0.8 - 0.8 * u) for k in range(3) for u in (((o.pose.beat + k / 3.0) % 1.0),)]
    s.group(b, 0.3); s.limb((5.6, -6.6, 18.0, 0.9), (9.6, -5.0, 25.0 + 0.4 * w, 0.8), "brass", tone=0.6).limb((9.6, -5.0, 25.0 + 0.4 * w, 0.8), (6.0, 4.4, 29.4 + 0.6 * w, 0.7), "brass", tone=0.8).egg((9.6, -5.0, 25.0 + 0.4 * w), (1.4, 1.4, 1.4), "iron", tone=1.0); s.disc((6.0, 5.0, 28.4 + 0.6 * w), 2.8, 0.7, "copper", hang=1.0, tone=0.8).egg((6.0, 5.4, 26.6 + 0.6 * w), (1.8, 1.7, 1.7), "lamp", tone=2.0)
    skull(s, h_, (6.6, 6.2, 5.9), (1.7, 1.6, 1.3), -1.5, 1.1, 2.0); cap_of_hair(s, h_, low=-1.8)
    s.group(h_, 0.9); s.egg((0, -0.7, 2.4), (7.5, 6.9, 6.0), "leather", tone=0.6).box((0, 0, -4.2), (12, 12, 6.0), "leather", op=CUT, k=0.3, soft=0.4); s.group(h_, 0.5); [s.egg((x * 7.0, -0.2, -0.6), (1.4, 2.4, 3.0), "leather", tone=0.2) for x in (-1, 1)]; s.group(h_, 0.3); [s.egg((x * 2.9, 6.0, 4.4), (2.7, 1.6, 2.4), "brass", tone=0.6, pitch=-20, yaw=x * 16).egg((x * 3.05, 7.1, 4.7), (1.8, 1.1, 1.6), "red" if x < 0 else "glass", tone=0.9, pitch=-20, yaw=x * 16) for x in (-1, 1)]
    tash(s, h_, (6.6, 5.0, -1.0), 1.3, tone=0.5, y=7.4, z=-3.2); o.eyes("shine", 2.8, -0.4, iris="#4a6a5a", painted=0, turned=True, colour="teal", eye="round", up=0, tilt=1); o.spot("dot", -4.6, -2.4, "#6a4a44"); o.spot("dot", 4.8, -3.0, "#6a4a44")
    return o, dict(face=SKIN, skin=SKIN, hair=CHESTNUT, cream=CREAM, leather=LEATHER, blue=BLUE, boot=BOOT, iron=IRON, wood=WOOD, brass=BRASS, red=RED, glass=GLASS, copper=ramp("4a1f30 78332f a94f34 d1733d ee9a50 fcc27a ffe6b4"), smoke=ramp("6a6478 847e90 a09aaa bab4c0 d2ced6 e6e4e8 f6f6f8"), lamp=ramp("c06a2a e08a34 f8b048 ffd060 ffe88c fff8c4 ffffee"))


def balder(way="front", pose=None):
    """The last of the old knights: a suit of plate that fitted once, a red plume, a beard out through the visor, and a sword he leans on more than he lifts."""
    o = One(way, (0, 2.6, 19.4), pose=pose, size=0.86, big=0.98, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck; plates = lambda p, n, a: np.where(np.mod(p[:, 2] + 40, 3.2) < 0.7, -1.2, 0.2)
    boots(o, 3.6, 1.6, "iron", (3.0, 4.2, 2.4), "iron", 6.6, 3.2, 0.6)
    s.group(b, 1.2); s.turned((0, 0, 0), [(5.0, 8.0), (6.6, 7.6), (10.0, 6.0)], "iron", tex=plates, tone=0.4).egg((0, 0.6, 13.0), (7.4, 6.6, 5.4), "iron", tone=0.9, k=0.5); s.group(b, 0.3); s.ring((0, 0.2, 9.4), 6.5, 0.9, "boot", tone=1.0, narrow=0.92); s.box((0, 6.8, 9.4), (1.5, 0.8, 1.3), "brass", soft=0.3, tone=1.0); s.egg((0, 7.0, 14.0), (2.4, 0.8, 2.6), "brass", tone=0.6)
    for x in (-1, 1): o.sleeve(x, (x * 6.0, 0, 15.0, 2.8), (x * 9.6, 1.8, 11.4, 2.7), (x * 3.2, 8.0, 10.6, 2.3), "iron", tex=rings(5, 1.0, 0.24), tone=0.3)
    s.group(b, 0.6); [s.egg((x * 7.2, -0.2, 16.0), (4.0, 3.9, 3.3), "iron", tone=1.2).ring((x * 7.6, -0.2, 14.6), 3.4, 0.55, "brass", tone=0.6, roll=x * 22) for x in (-1, 1)]; s.group(b, 0.5); [s.at(o.wrist(x)).egg((x * 1.7, 9.6, 11.2 + x), (2.0, 1.8, 1.8), "iron", tone=1.4) for x in (-1, 1)]
    f = o.grip(1); s.group(f, 0.2); s.box((0, 10.4, 4.6), (1.3, 0.4, 5.2), "steel", soft=0.2, tone=1.2).limb((-4.0, 10.4, 9.4, 0.9), (4.0, 10.4, 9.4, 0.9), "brass", tone=0.8).egg((0, 10.6, 13.8), (1.3, 1.2, 1.3), "ruby", tone=1.0)
    skull(s, h_, (6.4, 6.0, 5.8), (2.0, 1.9, 1.6), -1.6, 0)
    beard(s, n_, ((-5.2, -7.6, 1.9), (-3.2, -10.0, 2.1), (-1.1, -11.4, 2.2), (1.1, -11.4, 2.2), (3.2, -10.0, 2.1), (5.2, -7.6, 1.9)), root=4.4, belly=7.6, tip=0.55, tone=0.6); tash(s, h_, (7.4, 5.0, -5.4), 1.6, tone=1.0)
    s.group(h_, 0.8); s.egg((0, -0.8, 1.6), (7.7, 7.2, 7.4), "iron", tone=0.9).egg((0, 7.4, -3.6), (5.8, 5.6, 5.6), "iron", op=CUT, k=0.5); s.group(h_, 0.5); s.egg((0, 0.8, 4.0), (8.0, 7.0, 3.0), "iron", tone=0.3, pitch=-24).box((0, -5.6, 2), (10, 5, 10), "iron", op=CUT, k=0.3); s.group(h_, 0.2); [s.egg((x * 7.6, 0.4, 2.0), (1.0, 1.3, 1.3), "brass", tone=1.0) for x in (-1, 1)]; [s.box((x, 7.0, 4.6), (0.5, 1.0, 0.9), "coal", soft=0.2, tone=-0.6, pitch=-24) for x in (-3.6, -1.2, 1.2, 3.6)]
    s.group(h_, 1.4); s.bent((0, -2.0, 8.6, 1.8), (0.4, -5.6, 13.6, 2.8), (1.4 + o.wave(0, 1.0), -12.0, 9.0, 0.8), "red", tone=0.5, tex=rings(6, 0.8, 0.3))
    o.eyes("shine", 2.7, -0.4, iris="#4a6a8a", painted=0); return o, dict(face=ROSY, skin=SKIN, hair=WHITE, iron=IRON, steel=ramp("4a5068 68708a 8c96ae b0bacb d0d8e2 e8eef2 ffffff"), brass=BRASS, boot=BOOT, ruby=RED, red=RED, coal=COAL)


def edda(way="front", pose=None):
    """She who writes it all down: quills in her hair like a hedgehog, ink to the elbows, and a scroll that has been behind her since the last town."""
    o = One(way, (0, 1.2, 20.8), pose=pose, size=0.84, big=0.98, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck; lines = lambda p, n, a: np.where(np.mod(a * 13, 1) < 0.34, -1.6, 0.2)
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.2, 1.1), (1.9, 2.9, 1.4), "boot", tone=1.0) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.0, 7.0), (2.8, 6.9), (8.0, 5.6), (12.0, 4.4), (16.0, 4.6), (18.0, 3.2)], "navy", tex=folds(8, 1.0, 11), tone=0.3)
    o.sleeve(-1, (-3.8, -0.2, 15.6, 2.4), (-7.8, 1.2, 12.2, 2.5), (-4.6, 6.4, 11.6, 1.9), "navy", tone=0.4, tex=cuff()); o.sleeve(1, (3.8, -0.2, 15.6, 2.4), (8.0, 1.8, 13.0, 2.5), (5.2, 6.4, 14.0, 1.9), "navy", tone=0.4, tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-3.2, 7.8, 11.4), (1.7, 1.5, 1.6), "skin", tone=0.5).at(o.wrist(1)).egg((3.8, 7.8, 14.4), (1.6, 1.5, 1.6), "skin", tone=0.5)
    f = o.grip(-1); s.group(f, 0.3); s.bent((-0.6, 9.4, 13.6, 2.6), (-1.0, 10.4, 7.6, 2.7), (-3.2, 10.6, 1.6, 2.6), "paper", tone=0.8, tex=lines).bent((-3.2, 10.6, 1.2, 2.4), (-9.0, 5.0, 0.6, 2.3), (-13.0 + o.wave(0, 0.6), -3.0, 0.8, 1.9), "paper", tone=0.3, tex=lines); s.limb((-3.6, 9.6, 14.2, 1.2), (2.4, 9.6, 14.2, 1.2), "paper", tone=1.2)
    s.group(o.grip(1), 0.3); s.limb((3.0, 9.6, 14.0, 0.35), (6.4 + o.wave(0, 1.0), 8.6, 20.0, 0.5), "white", tone=0.6).bent((4.6, 9.0, 17.0, 0.7), (7.4 + o.wave(0, 1.2), 8.4, 22.0, 1.7), (7.0 + o.wave(0, 1.6), 8.0, 27.0, 0.4), "white", tone=0.6)
    s.group(b, 0.6); s.ring((0, 0.6, 17.2), 3.8, 1.5, "cream", tex=ribbed(1.8, 1.1), tone=0.8); s.egg((0, 5.0, 15.6), (1.0, 0.8, 1.2), "red", tone=1.0)
    skull(s, h_, (6.4, 6.1, 5.8), (1.0, 1.0, 0.8), -1.7, 0.9, 1.8); cap_of_hair(s, h_, tex=grain(1.2, 0.6)); [s.bent((x * 0.4, 4.8, 5.4, 1.3), (x * 4.6, 5.6, 3.2, 1.5), (x * 6.7, 2.8, -1.8, 0.8), "hair", tone=0.3) for x in (-1, 1)]; s.egg((0, -3.6, 6.6), (4.2, 4.0, 3.8), "hair", tex=rings(3, 0.8, 0.4), tone=0.3)
    s.group(h_, 0.2); [s.limb((1.0 * math.sin(math.radians(a)), -3.4, 7.0, 0.35), (10.4 * math.sin(math.radians(a)), -3.6, 6.4 + 10.0 * math.cos(math.radians(a)), 0.3), "white", tone=0.6).limb((7.0 * math.sin(math.radians(a)), -3.6, 6.4 + 6.8 * math.cos(math.radians(a)), 1.0), (10.0 * math.sin(math.radians(a)), -3.6, 6.4 + 9.6 * math.cos(math.radians(a)), 0.5), c, tone=0.7) for a, c in ((-52, "red"), (-20, "white"), (16, "teal"), (50, "white"))]
    o.eyes("glasses", 2.7, -0.2, iris="#4a3444", colour="plum"); [o.spot("blush", x * 4.6, -3.1, "#f59a88") for x in (-1, 1)]; o.spot("mouth", 0.4, -4.3, "#b0564c")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, navy=ramp("232650 2e3568 3d4c88 556aa6 7690c0 a2b8da d6e2f0"), cream=CREAM, boot=BOOT, paper=ramp("8a6a4c b0905f d2b47e ead2a0 f6e6c0 fdf4dc fffdf2"), white=WHITE, red=RED, teal=TEAL)


def osvald(way="front", pose=None):
    """The cheesemonger: the one round thing carries the other, and a mouse sees to it that he does not drop it."""
    o = One(way, (0, 2.0, 21.6), pose=pose, size=0.84, big=0.96, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 4.0, 1.7, "boot", (3.0, 4.0, 2.2), "blue", 5.8, 3.4)
    s.group(b, 3.2); s.egg((0, 0.4, 9.6), (9.0, 7.6, 6.8), "cream").egg((0, -0.6, 15.0), (7.4, 5.8, 4.8), "cream")
    o.rolled(-1, (-5.4, -0.8, 16.6, 3.2), (-9.8, 0.2, 13.0, 3.3), (-9.6, 3.2, 9.8, 2.8), ((-8.0, 6.4, 8.6, 2.5), (0, 0, 0, 2.5)), (-4.8, 8.6, 8.8, 2.1), "cream", "skin", tex=cuff(0.88)); o.rolled(1, (5.4, -0.8, 16.6, 3.2), (10.0, 0.2, 15.6, 3.3), (12.4, 1.8, 17.8, 2.8), ((13.2, 2.6, 20.6, 2.4), (0, 0, 0, 2.5)), (12.4, 3.2, 23.4, 2.0), "cream", "skin", tex=cuff(0.88))
    s.group(b, 0.8); [o.bare(x) for x in (-1, 1)]; s.at(o.wrist(-1)).egg((-3.8, 9.0, 9.0), (2.2, 1.8, 2.0), "skin", tone=0.4).at(b)
    s.group(b, 0.8); s.egg((0, 0.6, 9.0), (9.5, 8.2, 7.6), "red", tone=0.3, tex=lambda p, n, a: np.where(np.mod(np.floor(p[:, 0] / 1.9 + 40), 2) < 1, 0, 1.0)).box((0, 6, 7.4), (6.4, 8.0, 7.0), "red", soft=2.0, op=KEEP, k=0.5)
    f = o.grip(1); s.group(f, 0.4); s.egg((9.6, 0.4, 26.2), (7.8, 6.6, 3.7), "cheese", tone=0.5, roll=-10).box((9.6, 0.4, 26.0), (12, 12, 3.1), "cheese", op=KEEP, k=0.4, soft=0.4, roll=-10); s.group(f, 0.2); [s.egg((x, y, z), (r, 0.9, r * 0.8), "hole", tone=0.0) for x, y, z, r in ((6.8, 6.6, 26.6, 1.2), (10.6, 6.6, 27.0, 0.9), (13.6, 5.2, 25.0, 1.1), (9.0, 6.8, 25.0, 0.7))]
    s.group(f, 0.4); m = o.wave(0, 0.5); s.egg((7.4, 0.0, 31.0), (2.4, 2.3, 1.9), "mouse", tone=0.4).egg((6.2, 1.8, 32.4 + m), (1.6, 1.6, 1.4), "mouse", tone=0.7); [s.egg((6.2 + x * 1.5, 1.2, 33.8 + m), (1.0, 0.6, 1.0), "rose", tone=0.8) for x in (-1, 1)]; o.at(f, (5.6, 3.2, 32.6 + m), "#2a1826"); o.at(f, (7.0, 3.2, 32.6 + m), "#2a1826")
    skull(s, h_, (6.9, 6.5, 6.0), (2.1, 1.9, 1.6), -1.4, 1.1, 3.2); s.group(h_, 0.9); s.egg((0, -0.9, 0.7), (7.4, 6.8, 6.2), "hair", tex=grain(1.1)).egg((0, 3.0, 5.6), (5.6, 7.4, 5.4), "hair", op=CUT, k=0.8).egg((0, 7.0, -4.0), (7.6, 6.8, 7.4), "hair", op=CUT, k=0.8); brows(s, h_, 2.6, tone=0.0); s.group(h_, 0.6); s.bent((-1.4, 1.0, 6.4, 0.7), (0.6, 2.4, 7.6, 0.8), (3.4, 2.6, 6.6, 0.3), "hair", tone=0.2)
    o.eyes("smile", 3.0, 0.2, painted=1, up=0, colour="olive"); [o.spot("blush", x * 4.8, -2.4, "#f4806c") for x in (-1, 1)]; o.spot("grin", 0.4, -4.2, "#a4443c")
    return o, dict(face=ROSY, skin=SKIN, hair=CHESTNUT, cream=CREAM, red=RED, blue=BLUE, boot=BOOT, cheese=ramp("9a5a24 cc8628 f0b43a ffd458 ffe888 fff6bc ffffe6"), hole=ramp("8a4a20 a85c22 c47428 d88a30 e29a3c e8a648 eeb458"), mouse=STONEHAIR, rose=ROSE)


def mo(way="front", pose=None):
    """The beekeeper: a hat with a house round it, a hive under one arm, and always three or four of them along."""
    o = One(way, (0, 1.0, 20.4), pose=pose, size=0.84, big=0.96, nod=-14); s, b, h_, n_ = o.s, o.body, o.head, o.neck; coil = lambda p, n, a: np.where(np.mod(p[:, 2] * 0.95 + 40, 2.0) < 0.8, -0.8, 0.3)
    boots(o, 2.8, 1.6, "boot", (2.5, 3.7, 2.1), "cream", 6.0, 2.6)
    s.group(b, 2.4); s.turned((0, 0, 0), [(3.0, 7.6), (4.6, 7.6), (9.0, 6.4), (13.4, 5.2), (16.4, 3.0)], "cream", tex=folds(7, 0.9, 10), tone=0.1)
    o.sleeve(-1, (-3.8, -0.2, 14.4, 2.7), (-7.8, 0.6, 11.4, 2.8), (-7.0, 3.8, 8.8, 2.3), "cream", True, tex=cuff()); o.sleeve(1, (3.8, -0.2, 14.4, 2.7), (9.6, 0.4, 13.0, 2.8), (12.0, 3.4, 9.0, 2.3), "cream", tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-6.6, 4.8, 7.6), (2.0, 1.9, 1.9), "honey", tone=0.2); s.at(o.wrist(1)).egg((12.0, 5.0, 7.4), (2.0, 1.9, 1.9), "honey", tone=0.2); s.at(b).ring((0, 0, 8.6), 6.2, 0.8, "boot", tone=1.2, narrow=0.9)
    f = o.grip(-1); s.group(f, 0.3); s.limb((-7.4, 6.6, 7.2, 1.7), (-7.4, 6.6, 3.8, 1.7), "iron", tone=0.8).limb((-7.4, 6.8, 7.4, 1.2), (-5.4, 8.4, 9.4, 0.5), "iron", tone=1.0); s.group(f, 0.8); [s.egg((-4.8 + 1.8 * math.sin(4 * u + k), 8.6, 10.4 + 6.4 * u), (0.8 + 1.4 * u,) * 3, "smoke", tone=0.9 - 0.6 * u) for k in range(2) for u in (((o.pose.beat + k / 2.0) % 1.0),)]
    f = o.grip(1); s.group(f, 0.8); s.turned((9.0, 4.0, 0), [(3.4, 5.0), (6.4, 5.4), (10.4, 4.4), (13.4, 1.8)], "straw", tex=coil, tone=0.3); s.group(f, 0.2); s.egg((9.0, 8.8, 5.8), (1.5, 0.8, 1.3), "boot", tone=0.0)
    skull(s, h_, (6.4, 6.1, 5.8), (1.4, 1.3, 1.1), -1.6, 0, 2.0)
    s.group(h_, 1.4); s.disc((0, -0.8, 4.2), 11.0, 0.9, "straw", hang=1.0, pitch=-8, tone=0.4, tex=lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * 0.62 + 40, 2.0) < 0.9, -0.6, 0.2)).egg((0, -0.8, 5.6), (6.4, 6.0, 4.4), "straw", tone=0.5); s.group(h_, 0.3); s.ring((0, -0.7, 5.6), 6.5, 0.9, "boot", pitch=-8, tone=1.0)
    s.group(n_, 0.8); s.turned((0, -0.8, 0), [(-8.6, 8.4), (-6.0, 8.8), (0, 9.2), (3.4, 9.6)], "veil", tone=0.2, tex=lambda p, n, a: np.where(np.mod(np.arctan2(p[:, 0], p[:, 1]) * 7 + 40, 2) < 0.7, -0.7, 0.2)).box((0, 8.4, -2.0), (6.8, 6.4, 6.2), "veil", op=CUT, k=0.4, soft=1.0)
    for k in range(4):
        u = 2 * math.pi * (o.pose.beat + k / 4.0); o.bees = getattr(o, "bees", []) + [(12.0 * math.sin(u + k), 6.0 * math.cos(u + k) + 2.0, 26.0 - 5.0 * k + 2.4 * math.sin(2 * u + k))]
    for q in o.bees: s.group(b, 0.2); s.egg(q, (1.25, 0.9, 0.95), "honey", tone=1.4); s.egg((q[0], q[1], q[2] + 1.4), (0.9, 0.5, 0.6), "white", tone=1.0)
    o.eyes("shine", 2.7, -0.4, iris="#5a3a2a", up=0, colour="brown"); [o.spot("dot", x * 3.0, 1.8, "#2e1a1e") for x in (-1, 1)]; o.spot("smile", 0.4, -4.2, "#7a3630")
    return o, dict(face=ramp("3d2029 5d3433 7a4638 9c6248 bc855e d8a87c f0cda4"), cream=CREAM, honey=MUSTARD, boot=BOOT, iron=IRON, straw=ramp("7a5232 a87c42 cfa455 ebc870 fae296 fff2be fffbe0"), veil=ramp("8a7a78 a89a90 c6bca8 dcd4bc ece6d0 f8f4e4 fffff6"), white=WHITE, smoke=ramp("6a6478 847e90 a09aaa bab4c0 d2ced6 e6e4e8 f6f6f8"))


def viggo(way="front", pose=None):
    """The postman, who is late: leaning into the wind indoors too, letters out of every pocket, and a pigeon who lives on his cap."""
    o = One(way, (0, 2.6, 20.8), pose=pose, size=0.84, big=0.96, nod=-14, gait=(3.2, 2.4, 1.2, 4.0, 34.0)); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 2.8, 1.8, "boot", (2.5, 3.8, 2.3), "navy", 7.0, 2.6)
    s.group(b, 2.2); s.turned((0, 0.4, 0), [(5.4, 6.2), (7.0, 6.0), (11.0, 5.0), (15.0, 4.8), (16.8, 3.0)], "blue", tone=0.2)
    o.sleeve(-1, (-3.9, 0, 14.6, 2.6), (-7.6, -0.4, 11.4, 2.7), (-7.8, 2.0, 8.2, 2.1), "blue", True, tone=0.2, tex=cuff()); o.sleeve(1, (3.9, 0, 14.6, 2.6), (8.0, 1.6, 13.0, 2.7), (8.4, 5.2, 15.0, 2.1), "blue", tone=0.2, tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-7.6, 2.8, 6.8), (1.8, 1.7, 1.7), "skin", tone=0.4).at(o.wrist(1)).egg((8.4, 6.2, 16.4), (1.7, 1.6, 1.8), "skin", tone=0.4); s.group(b, 0.3); [s.egg((0, 5.2, z), (0.7, 0.5, 0.7), "gold", tone=1.2) for z in (8.6, 11.0, 13.4)]; s.limb((4.6, 3.2, 16.0, 0.9), (-5.6, 4.6, 8.4, 0.9), "boot", tone=1.4)
    s.group(b, 0.6); s.box((-6.6, 3.2, 6.8), (4.0, 2.6, 3.4), "leather", soft=0.9, tone=0.8, yaw=-24); s.group(b, 0.2); [s.box((-6.6 + x, 3.4 + y, 11.0 + z), (1.9, 0.3, 1.5), "paper", soft=0.2, tone=t_, yaw=-24, roll=r) for x, y, z, t_, r in ((-1.6, 0.4, 0.2, 1.0, -14), (0.6, -0.4, 0.8, 0.6, 8), (1.9, 0.6, -0.4, 1.0, 20))]
    s.group(o.grip(1), 0.2); s.box((9.0, 7.4, 19.4), (3.0, 0.4, 2.1), "paper", soft=0.2, tone=1.0, roll=-10); s.egg((9.0, 8.0, 19.2), (0.9, 0.4, 0.9), "red", tone=1.0, k=0)
    s.group(b, 1.4); s.turned((0, -1.0, 0), [(10.0, 7.6), (12.0, 7.2), (16.6, 4.4)], "navy", tone=0.6).box((0, 7.0, 12.0), (12, 6.2, 8), "navy", op=CUT, k=0.5, soft=0.6); s.group(b, 0.6); s.ring((0, 0.6, 15.6), 4.0, 1.5, "red", tone=0.4).bent((2.0, -4.0, 15.6, 1.4), (5.6, -7.0, 16.0 + o.wave(0.2, 1.0), 1.6), (9.4, -9.0, 18.2 + o.wave(0, 2.2), 1.0), "red", tone=0.2)
    skull(s, h_, (6.4, 6.0, 5.8), (1.2, 1.1, 0.9), -1.7, 1.1, 2.1); cap_of_hair(s, h_, low=-1.8); fringe(s, h_, (-3.6, 3.4), tone=0.2)
    s.group(h_, 0.9); s.egg((0.4, -0.8, 5.4), (8.0, 7.2, 3.4), "blue", tone=0.4, roll=5); s.group(h_, 0.4); s.ring((0, -0.4, 3.4), 6.9, 1.0, "red", tone=0.6, pitch=-6); s.egg((0, 6.0, 3.0), (5.0, 3.4, 0.9), "boot", tone=0.6, pitch=16); s.egg((0, 6.6, 4.8), (1.2, 0.7, 1.3), "gold", tone=1.4)
    w = o.wave(0, 0.5); s.group(h_, 0.8); s.egg((0.8, -1.6, 10.6), (3.4, 3.6, 2.7), "dove", tone=0.4).egg((0.4, 1.2, 13.2 + w), (2.0, 2.0, 1.9), "dove", tone=0.8).limb((1.2, -4.6, 10.8, 1.6), (1.6, -7.8, 11.6, 0.8), "dove", tone=0.0); s.group(h_, 0.2); s.egg((0.4, 3.4, 12.8 + w), (0.6, 1.0, 0.5), "honey", tone=1.0); [o.at(h_, (0.4 + x * 1.3, 2.8, 13.8 + w), "#2a1826") for x in (-1, 1)]
    o.eyes("big", 2.7, -0.8, iris="#4a7a9a", colour="blue", eye="round"); [o.spot("blush", x * 4.5, -3.0, "#f58a78") for x in (-1, 1)]; o.spot("open", 0.4, -3.8, "#a8463e")
    return o, dict(face=SKIN, skin=SKIN, hair=BLOND, blue=BLUE, navy=NIGHT, red=RED, gold=BRASS, leather=LEATHER, boot=BOOT, paper=ramp("8a6a4c b0905f d2b47e ead2a0 f6e6c0 fdf4dc fffdf2"), dove=ramp("4a4e6e 6a7090 8e96b2 b0b8cc cdd4e0 e6eaf0 fafcff"), honey=MUSTARD)


def alma(way="front", pose=None):
    """She who counts the stars: a cloak with the sky in it, the right one for tonight, and a telescope longer than her patience."""
    o = One(way, (0, 1.0, 21.4), pose=pose, size=0.84, big=0.96, nod=-20, look=0); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.4, 3.4, 1.0), (1.8, 2.8, 1.3), "gold", tone=0.0) for x in (-1, 1)]
    s.group(b, 2.0); s.turned((0, 0, 0), [(1.0, 6.6), (2.8, 6.6), (8.0, 5.2), (12.0, 4.3), (16.4, 4.4), (18.0, 3.0)], "plum", tex=folds(7, 1.0, 11), tone=0.3)
    s.group(b, 2.4); s.turned((0, -1.2, 0), [(0.8, 10.0), (3.0, 9.4), (9.0, 7.4), (15.0, 6.0), (18.0, 4.0)], "sky").egg((0, 9.6, 6.0), (5.4, 9.0, 13.0), "sky", op=CUT, k=0.8)
    o.sleeve(-1, (-4.0, 0, 16.0, 2.6), (-8.0, 1.6, 12.8, 2.8), (-6.4, 6.2, 12.4, 2.0), "plum", tone=0.3, tex=cuff()); o.sleeve(1, (4.0, 0, 16.0, 2.6), (8.4, 1.6, 14.6, 2.8), (8.0, 5.4, 17.8, 2.0), "plum", tone=0.3, tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-5.6, 7.6, 12.6), (1.7, 1.6, 1.6), "skin", tone=0.5).at(o.wrist(1)).egg((7.6, 6.4, 19.2), (1.7, 1.6, 1.7), "skin", tone=0.5)
    s.group(b, 0.2); tw = o.pose.beat; [s.egg((r * math.sin(math.radians(a)), -1.2 + 0.9 * r * math.cos(math.radians(a)), z), (q, q, q), "gold", tone=1.6 if (k * 0.37 + tw) % 1.0 < 0.7 else -0.4) for k, (a, r, z, q) in enumerate(((-64, 8.6, 5.0, 0.9), (-76, 7.4, 9.6, 0.7), (70, 8.8, 4.0, 0.8), (80, 7.2, 9.0, 0.9), (150, 7.6, 8.0, 0.9), (-150, 8.6, 5.0, 0.8), (180, 6.4, 13.0, 1.0), (-168, 9.2, 2.6, 0.7), (162, 9.0, 3.6, 0.9), (-135, 7.0, 11.4, 0.7), (130, 6.6, 13.0, 0.7)))]
    f = o.grip(-1); s.group(f, 0.2); s.limb((-9.6, 9.0, 8.6, 1.7), (-1.0, 9.4, 14.4, 1.7), "gold", tone=0.4).limb((-1.0, 9.4, 14.4, 2.0), (6.0, 8.0, 19.0, 2.1), "wood", tone=0.6).limb((6.0, 8.0, 19.0, 2.3), (11.4, 7.0, 22.6, 2.5), "gold", tone=0.6).egg((12.4, 7.2, 23.4), (1.7, 1.5, 1.9), "glass", tone=1.2, roll=30)
    skull(s, h_, (6.3, 6.0, 5.8), (0.9, 0.9, 0.7), -1.8, 0.9, 1.9); cap_of_hair(s, h_, tex=grain(1.2, 0.5)); [s.bent((x * 0.4, 4.8, 5.4, 1.3), (x * 4.6, 5.4, 3.0, 1.5), (x * 6.8, 2.4, -3.2, 0.9), "hair", tone=0.3) for x in (-1, 1)]; [s.egg((x * 5.0, -1.4, 6.2), (3.2, 3.0, 3.0), "hair", tex=rings(3, 0.8, 0.4), tone=0.4) for x in (-1, 1)]
    s.group(h_, 0.2); [s.limb((1.4, 5.6, 5.4, 0.8), (1.4 + 2.2 * math.sin(math.radians(a)), 5.7, 5.4 + 2.2 * math.cos(math.radians(a)), 0.3), "gold", tone=1.6) for a in range(0, 360, 72)]
    o.eyes("big", 2.7, -0.9, iris="#6a6ab0", fit=dict(side=(0, 1, 0), west=(0, 0, -1)), colour="indigo"); [o.spot("blush", x * 4.5, -3.0, "#f09a96") for x in (-1, 1)]; o.spot("mouth", 0.4, -3.9, "#ac4a56")
    return o, dict(face=SKIN, skin=SKIN, hair=COAL, plum=PLUM, sky=ramp("232652 2c3166 394080 4a549c 6270b8 8896d0 b8c4ea"), gold=BRASS, wood=WOOD, glass=GLASS)


def theo(way="front", pose=None):
    """He who dances with Rosa, or would like to: all shoulders and no hips, sleeves like sails and a cape he throws about."""
    o = One(way, (0, 0.8, 23.8), pose=pose, size=0.82, big=0.94, nod=-14, roll=-4); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    boots(o, 2.0, 1.4, "boot", (2.0, 3.6, 2.2), "plum", 11.0, 2.4, 0.4)
    s.group(b, 1.6); s.turned((0, 0, 0), [(8.8, 4.2), (11.6, 3.5)], "plum").turned((0, 0, 0), [(13.4, 3.5), (17.4, 5.2), (19.6, 5.0), (21.0, 3.0)], "white", tone=0.0, k=0.3); s.group(b, 0.5); s.turned((0, 0, 0), [(11.0, 3.9), (14.0, 3.9)], "red", tone=0.4, tex=folds(6, 0.7, 30)); s.limb((-3.0, 2.8, 12.0, 1.0), (-4.6 + o.wave(0, 0.6), 4.0, 5.4, 0.8), "red", tone=0.4)
    for x in (-1, 1): o.sleeve(x, (x * 4.6, -0.2, 18.6, 2.8), (x * 10.0, 0.4, 16.4, 3.6), (x * 6.4, 3.4, 12.6, 2.0), "white", tone=0.0, tex=cuff())
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 4.8, 4.4, 11.8), (1.7, 1.6, 1.6), "skin", tone=0.5) for x in (-1, 1)]; s.group(b, 0.8); s.egg((0, 4.6, 18.4), (1.9, 1.0, 2.8), "skin", tone=0.4)
    s.group(b, 1.8); s.bent((-4.6, -2.8, 20.4, 1.8), (-7.6, -5.0, 13.0, 3.4), (-11.0 + o.wave(0, 1.4), -5.0, 4.0 + o.wave(0.2, 1.0), 2.6), "red", tone=-0.2, tex=rings(3, 0.7, 0.3)).bent((4.0, -3.2, 20.4, 1.8), (2.0, -5.6, 13.0, 4.0), (-2.0 + o.wave(0, 1.0), -5.4, 4.4, 3.4), "red", tone=-0.2)
    s.group(b, 0.6); s.ring((0, 0.4, 20.2), 3.6, 1.2, "red", tone=0.6)
    skull(s, h_, (6.2, 5.9, 5.9), (1.4, 1.5, 1.1), -1.5, 1.0, 0); s.group(h_, 0.8); s.egg((0, -1.2, 1.4), (6.8, 6.0, 6.2), "hair", tex=rings(1, 0.0)).egg((0, 6.4, -1.6), (5.6, 5.4, 5.4), "hair", op=CUT, k=0.6).bent((-4.4, 3.6, 4.6, 1.7), (0, 5.4, 6.6, 2.0), (5.6, 3.6, 5.2, 0.9), "hair", tone=0.8).bent((0, -5.4, 2.0, 2.4), (0, -7.4, -2.0, 1.8), (0.6, -7.8, -6.4, 0.6), "hair")
    tash(s, h_, (6.0, 5.0, -1.4), 0.8, tone=-0.6, y=6.8, z=-3.2); s.group(h_, 0.4); s.egg((0, 6.0, -5.6), (0.9, 0.8, 1.2), "hair", tone=0.4)
    s.group(h_, 0.25); s.limb((-3.4, 7.2, -3.8, 0.35), (4.6, 7.4, -4.4, 0.35), "moss", tone=0.4); [s.egg((5.4 + x, 7.4 + y, -4.2 + z), (1.3, 1.0, 1.2), "rose", tone=c) for x, y, z, c in ((0, 0.4, 0, 0.8), (1.2, 0, 0.8, 0.0), (0.2, 0, 1.4, 0.4))]
    o.eyes("shine", 2.6, -0.2, r=(6.2, 5.9, 5.9), fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour="amber", eye="round"); [o.spot("dot", x, 1.8, "#3a2c44") for x in (-3.8, -2.6, 2.6, 3.8)]
    return o, dict(face=TAN, skin=TAN, hair=COAL, white=CREAM, plum=ramp("2a1f38 3a2a4c 503a64 6a5080 8a70a0 ae98c2 d6c8e4"), red=RED, boot=BOOT, moss=MOSS, rose=ramp("5b1438 8a1c3c bc2a3c e63e3e f85e4c ff8468 ffb494"))


def hjalmar(way="front", pose=None):
    """The forester. Some say he took the bear's coat; he says they swapped."""
    o = One(way, (0, 2.8, 21.4), pose=pose, size=0.86, big=0.96, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck; pelt = lambda p, n, a: np.where(np.mod(np.floor(p[:, 0] * 0.55 + 40) + np.floor(p[:, 2] * 0.42 + 40), 2) < 1, -0.45, 0.35)
    boots(o, 3.8, 1.8, "boot", (3.2, 4.2, 2.6), "moss", 6.2, 3.4)
    s.group(b, 3.0); s.egg((0, 0.4, 10.4), (8.0, 7.0, 6.8), "moss", tone=0.3); s.group(b, 0.4); s.ring((0, 0.4, 8.2), 7.6, 1.0, "boot", tone=1.2, narrow=0.9); s.box((0.2, 7.6, 8.2), (1.7, 0.9, 1.4), "brass", soft=0.4, tone=0.9)
    s.group(b, 3.4); s.turned((0, -2.0, 0), [(3.0, 10.0), (5.0, 9.8), (12.0, 9.2), (17.0, 7.6), (20.0, 4.6)], "bear", tex=pelt).egg((0, 10.6, 8.0), (6.2, 9.2, 11.0), "bear", op=CUT, k=1.2)
    for x in (-1, 1): o.sleeve(x, (x * 6.4, -0.4, 16.6, 3.7), (x * 11.2, 0.8, 12.4, 3.9), (x * 9.4, 4.4, 8.8, 3.0), "bear", True, tex=pelt)
    s.group(b, 0.8); [s.at(o.wrist(x)).egg((x * 8.8, 5.8, 7.0), (2.5, 2.3, 2.3), "skin", tone=0.4) for x in (-1, 1)]
    f = o.grip(1); s.group(f, 0.3); s.limb((9.2, 7.2, 1.0, 0.8), (9.6, 5.6, 19.6, 0.8), "wood", tone=0.9); s.group(f, 0.4); s.egg((12.4, 5.6, 18.4), (3.2, 0.7, 3.0), "iron", tone=1.0).egg((8.0, 5.6, 18.4), (1.7, 0.8, 1.4), "iron", tone=0.4).egg((13.2, 5.6, 22.0), (2.8, 2.0, 1.8), "iron", op=CUT, k=0.3)
    skull(s, h_, (6.6, 6.2, 5.8), (2.1, 1.9, 1.6), -1.5, 0)
    beard(s, n_, ((-5.8, -7.2, 1.9), (-3.6, -9.6, 2.1), (-1.2, -10.8, 2.2), (1.2, -10.8, 2.2), (3.6, -9.6, 2.1), (5.8, -7.2, 1.9)), tip=0.6, way=way); tash(s, h_, (7.0, 4.8, -4.8), 1.6, way=way); brows(s, h_, 2.0, tone=0.4, w=1.1, end=1.4)
    s.group(h_, 1.6); s.egg((0, -1.2, 2.2), (8.6, 7.6, 7.6), "bear", tone=0.2).egg((0, 7.4, -3.4), (6.2, 6.8, 6.8), "bear", op=CUT, k=0.8).egg((0, 5.2, 7.4), (3.6, 3.4, 2.4), "bear", tone=0.6); [s.egg((x * 6.0, -1.0, 9.0), (2.7, 1.8, 2.7), "bear", tone=0.3) for x in (-1, 1)]; s.group(h_, 0.2); [s.egg((x * 6.0, 0.5, 9.0), (1.5, 0.8, 1.5), "rose", tone=-0.6) for x in (-1, 1)]; s.egg((0, 8.4, 7.8), (1.5, 0.9, 1.1), "coal", tone=0.0); [o.at(h_, (x * 3.2, 5.6, 9.0), "#1e1428") for x in (-1, 1)]
    o.eyes("shine", 2.8, 0.0, iris="#4a6a3a", painted=0); return o, dict(face=ROSY, skin=SKIN, hair=GINGER, moss=MOSS, boot=BOOT, brass=BRASS, bear=ramp("35202a 4e2f33 6c443e 8c5e4a ad7f5e cda680 ecd0aa"), wood=WOOD, iron=IRON, rose=ROSE, coal=COAL)


def nanna(way="front", pose=None):
    """The smallest old woman on the longest road, and Fru Hansen, a goose, who decides where they go."""
    o = One(way, (0, 3.4, 16.2), pose=pose, size=0.84, big=0.96, nod=-10); s, b, h_, n_ = o.s, o.body, o.head, o.neck; tick = lambda p, n, a: np.where((np.floor(p[:, 0] / 1.7 + 40) % 2 == 0) & (np.floor(p[:, 2] / 1.7 + 40) % 2 == 0), 1.6, 0)
    s.group(b, 0.8); [s.at(o.foot(x)).egg((x * 2.6, 4.0, 1.1), (2.0, 3.0, 1.5), "wood", tone=0.6) for x in (-1, 1)]
    s.group(b, 2.4); s.turned((0, 0, 0), [(1.0, 8.0), (2.8, 8.0), (8.0, 7.0), (12.0, 5.4), (14.4, 3.4)], "moss", tex=folds(8, 1.0, 9), tone=0.2); s.group(b, 0.6); s.turned((0, 0.2, 0), [(1.8, 8.3), (8.0, 7.3), (9.4, 6.8)], "rose", tone=0.6, tex=tick).box((0, 6, 5.4), (4.8, 7.0, 4.6), "rose", soft=1.4, op=KEEP, k=0.4)
    for x in (-1, 1): o.sleeve(x, (x * 4.4, 0, 11.6, 2.6), (x * 8.0, 2.0, 8.6, 2.8), (x * 4.4, 7.4, 7.4, 2.0), "moss", tone=0.3, tex=cuff())
    s.group(b, 2.0); s.turned((0, 0, 0), [(9.4, 7.2), (12.0, 6.0), (15.0, 3.6)], "blue", tone=0.4)
    # the goose; from the west she lies lower, or she would have the old woman's eye
    f = b if (pose and pose.hands.get(1)) else o.grip(1); w = o.wave(0, 0.9); dx, dy, dz = (3.6, -0.6, -3.4) if way == "west" else (0.0, 0.0, 0.0); s.group(f, 1.2); s.egg((0.6, 9.2, 9.0), (4.6, 3.6, 3.6), "white", tone=0.2).bent((3.4, 9.2, 10.4, 2.0), (6.8 + 0.6 * dx, 9.4 + 0.4 * dy, 13.6 + 0.4 * dz, 1.4), (6.0 + w + dx, 9.6 + dy, 18.6 + dz, 1.4), "white", tone=0.4).egg((6.2 + w + dx, 10.2 + dy, 19.8 + dz), (1.9, 2.0, 1.7), "white", tone=0.7).limb((-3.4, 8.8, 9.4, 1.8), (-6.6, 8.6, 11.0 + 0.4 * w, 0.8), "white", tone=0.2); s.group(f, 0.3); s.egg((7.8 + w + dx, 11.2 + dy, 19.2 + dz), (1.8, 1.2, 0.8), "honey", tone=0.8, roll=14); s.group(f, 0.6); s.egg((-0.6, 11.4, 9.6), (3.4, 1.4, 2.3), "white", tone=-0.3, roll=12); o.at(f, (6.6 + w + dx, 11.8 + dy, 20.4 + dz), "#2a1826"); s.group(f, 0.2); s.ring((6.4 + 0.6 * w + 0.8 * dx, 9.4 + 0.7 * dy, 15.6 + 0.7 * dz), 1.5, 0.6, "red", tone=0.8)
    s.group(b, 0.6); [s.at(o.wrist(x)).egg((x * 3.4, 9.6, 7.2), (1.7, 1.6, 1.5), "skin", tone=0.5) for x in (-1, 1)]
    skull(s, h_, (6.5, 6.1, 5.7), (1.7, 1.5, 1.2), -1.6, 0, 2.6); cap_of_hair(s, h_, r=(6.9, 6.4, 6.0), low=-1.6)
    s.group(h_, 1.0); s.egg((0, -1.2, 1.4), (7.8, 7.0, 7.0), "red", tone=0.1, tex=lambda p, n, a: np.where((np.mod(p[:, 0] + 40 + 2.1 * (np.floor((p[:, 2] + 40) / 2.6) % 2), 4.2) < 1.2) & (np.mod(p[:, 2] + 40, 2.6) < 1.2), 3.0, 0)).box((0, 7.6, -1.6), (5.9, 6.6, 5.6), "red", op=CUT, k=0.8, soft=2.4); s.group(n_, 0.6); [s.egg((x * 2.0, 6.0, -6.8), (2.1, 1.1, 1.3), "red", tone=0.6, roll=x * 24) for x in (-1, 1)]
    o.eyes("smile", 2.8, -0.2, fit=dict(side=(0, 0, 1), west=(0, -1, 0)), colour="grey"); [o.spot("blush", x * 4.6, -2.6, "#f58a7a") for x in (-1, 1)]; o.spot("smile", 0.4, -4.0, "#a84f4c")
    return o, dict(face=ROSY, skin=SKIN, hair=WHITE, moss=MOSS, rose=ROSE, blue=BLUE, red=RED, white=WHITE, honey=ramp("8a3a20 b84f22 e0702a f58a30 ffa848 ffc878 ffe6b8"), wood=WOOD)


def eske(way="front", pose=None):
    """The shepherd: a long quiet felt cloak, a hat the rain knows, and across his shoulders the one that always strays."""
    o = One(way, (0, 1.4, 22.2), pose=pose, size=0.84, big=0.95, nod=-12); s, b, h_, n_ = o.s, o.body, o.head, o.neck; curl = lambda p, n, a: 0.5 * np.sign(np.sin(p[:, 0] * 2.6) * np.sin(p[:, 2] * 2.6 + 1) + 0.1)
    s.group(b, 1.0); [s.at(o.foot(x)).egg((x * 2.8, 2.6, 1.4), (2.3, 3.4, 1.8), "boot", tone=1.0) for x in (-1, 1)]
    s.group(b, 2.6); s.turned((0, 0, 0), [(1.8, 8.6), (3.4, 8.4), (9.0, 6.8), (14.0, 5.8), (17.6, 3.6)], "felt", tex=folds(6, 1.1, 13), tone=0.2)
    o.sleeve(-1, (-4.2, 0, 15.2, 2.9), (-8.2, 1.4, 11.4, 3.1), (-5.4, 6.2, 10.4, 2.3), "felt", tone=0.2, tex=cuff()); o.sleeve(1, (4.2, 0, 15.2, 2.9), (8.6, 1.6, 13.0, 3.1), (9.4, 5.2, 12.4, 2.3), "felt", tone=0.2, tex=cuff())
    s.group(b, 0.6); s.at(o.wrist(-1)).egg((-4.4, 7.6, 10.6), (1.8, 1.6, 1.7), "skin", tone=0.4).at(o.wrist(1)).egg((9.4, 6.8, 12.4), (1.9, 1.7, 1.8), "skin", tone=0.4)
    s.group(o.grip(1), 0.4); s.limb((9.8, 8.0, 0.8, 0.75), (9.6, 6.4, 26.0, 0.8), "wood", tone=1.0).bent((9.6, 6.4, 26.0, 0.8), (12.0, 6.4, 31.0, 0.9), (14.6, 6.4, 27.0, 0.7), "wood", tone=1.0)
    s.group(b, 1.4); s.bent((-7.6, 3.6, 15.6, 2.4), (0, -4.6, 18.4, 3.9), (7.6, 3.0, 15.8, 2.6), "lamb", tex=curl, tone=0.4); s.group(b, 0.8); s.egg((-9.4, 5.4, 17.6), (2.7, 3.0, 2.6), "dark", tone=0.8).egg((-9.2, 3.8, 20.0), (2.6, 2.4, 1.7), "lamb", tone=0.9); [s.egg((-9.4 + x * 3.2, 4.4, 18.6), (1.7, 0.8, 0.9), "dark", tone=0.4, roll=x * 26) for x in (-1, 1)]; [s.limb((x, 5.6, 14.8, 1.2), (x * 0.9, 7.4, 11.6, 1.0), "lamb", tone=0.2) for x in (6.6, 8.6)]; o.at(b, (-10.6, 8.0, 18.2), "#2a1826"); o.at(b, (-8.0, 8.0, 18.2), "#2a1826")
    skull(s, h_, (6.3, 6.0, 5.8), (1.5, 1.4, 1.2), -1.5, 1.0, 1.8); cap_of_hair(s, h_, low=-1.8); [s.bent((x * 5.6, 0.4, 0.4, 1.7), (x * 6.6, 0.8, -3.0, 1.9), (x * 5.8, 2.6, -6.0, 0.8), "hair", tone=0.2) for x in (-1, 1)]
    s.group(h_, 1.4); s.disc((0, -1.0, 4.0), 11.0, 0.9, "hat", hang=2.6, pitch=-8, tone=0.2).egg((0, -1.0, 5.4), (6.2, 5.8, 4.6), "hat", tone=0.3).egg((0, 0.4, 10.6), (3.0, 4.4, 1.8), "hat", op=CUT, k=1.0); s.group(h_, 0.3); s.ring((0, -0.9, 5.2), 6.3, 0.8, "boot", pitch=-8, tone=0.8); s.limb((5.4, 2.6, 5.4, 0.5), (8.4, 1.4, 9.4, 0.5), "honey", tone=1.0)
    o.eyes("shine", 2.7, -0.3, iris="#4a5a3a", fit=dict(side=(0, -1, 0), west=(0, 0, 1)), up=0, colour="olive", near=7.0); o.spot("mouth", 0.4, -4.0, "#8e4438"); [o.spot("dot", x, z, "#7a4a3a") for x, z in ((-2.4, -4.4), (2.8, -4.4), (-3.4, -3.8), (3.8, -3.8))]
    return o, dict(face=TAN, skin=TAN, hair=CHESTNUT, felt=ramp("2e2a30 45403f 5f5a50 7e7764 a09a7e c2bd9e e4e0c6"), hat=ramp("3a2a30 543d3e 72564e 927264 b3947e d2b89e eedcc4"), boot=BOOT, wood=WOOD, lamb=CREAM, dark=ramp("4a2f34 6a4844 8c665a ae8872 c8a68c dec4aa f2e2cc"), honey=MUSTARD)


def linnea(way="front", pose=None, hold="net"):
    """She counts everything that has legs. A hat like a sunshade with a beetle on it that has never left, glasses, a coat that is all pockets, a light in a jar at her belt, and the net."""
    STRAWH = ramp("6a4a2c 94703e bf9852 dfbd74 f2dc9c fcefc4 fffbea"); SAGEC = ramp("26342e 3a5042 54705a 749074 9ab292 c4d2b4 ebf0d8"); COPPERH = ramp("4e2420 7a3a28 a85632 cf7a44 eaa062 f8c890 ffecc8"); PINKR = ramp("6a2440 983a54 c4566c e47e86 f6aaa2 fdd2c2 fff0e6"); GLASSJ = ramp("4a6a78 6a8e9a 8eb2ba b2d2d4 d2e8e6 eaf8f4 ffffff"); LAMPJ = ramp("8cb428 b4dc3c dcf864 f0ff9a fbffc8 ffffff ffffff"); MESH = ramp("7a7e88 9a9fa8 bcc1c6 d8dcdd ecefec f8f9f4 ffffff"); BEETLE = ramp("123c44 1c5e62 2a8a86 4cb8a8 8ae0cc ccf6ea ffffff"); POLEW = ramp("3a2624 583a30 7c563e a27650 c69a6c e2c094 f8e4c4"); PAPER = ramp("7a6a5c a08e7a c6b49c e4d4bc f6ecd8 fdf8ee ffffff"); SKINL = ramp("a8604a c47e60 dc9c78 eeb892 f8d0ac fde4c8 fff4e4")
    def net(s, f, at, lean=(5.4, -1.0), long=16.5, r=4.9, low=-6.6):
        """A pole, a hoop at its end, and the bag that hangs behind it."""
        X, Y, Z = at; tx, ty, tz = X + lean[0], Y + lean[1], Z + long; s.group(f, .3); s.limb((X - lean[0] * .4, Y, Z + low, .75), (tx, ty, tz, .75), 'pole', tone=.5); cx, cz = tx + 1.2, tz + r - .4; grid = lambda p, n, a: np.where((np.mod(p[:, 0] * 1.0 + p[:, 2] * .55 + 60, 2.1) < .7) | (np.mod(p[:, 0] * 1.0 - p[:, 2] * .55 + 60, 2.1) < .7), .9, -1.1)
        s.group(f, .2); s.bent((cx + .2, ty - 1.4, cz - .4, r * .80), (cx + 4.2, ty - 4.4, cz - 3.2, r * .50), (cx + 5.8, ty - 5.2, cz - 9.0, .7), 'mesh', tone=.2, tex=grid); s.group(f, .15); s.egg((cx, ty - .2, cz), (r * .86, 1.0, r * .92), 'mesh', tone=-.6, tex=grid); s.group(f, .15); s.ring((cx, ty + .5, cz), r, .62, 'brass', tone=.8, pitch=84)
    o = One(way, (0, 1.6, 18.6), pose=pose, size=.84, big=1.02, nod=-15); s, b, h_, n_ = o.s, o.body, o.head, o.neck
    if pose is not None and pose.sit: hold = "jar"                                                                              # at a table she has put the net away, and looks at what is in the jar
    boots(o, 2.9, 1.8, 'boot', (2.6, 3.9, 2.1), 'boot', 6.0, 2.4); s.group(b, 2.2); s.turned((0, 0, 0), [(2.6, 7.4), (4.0, 7.2), (8.2, 5.9), (12.6, 4.9), (15.0, 3.0)], 'sage', tex=folds(6, .9, 9)); s.group(b, .4); s.ring((0, .1, 7.8), 6.0, .9, 'boot', tone=1.0); s.egg((0, 6.0, 7.8), (1.3, .7, 1.2), 'brass', tone=.9)
    s.group(b, .4); [s.limb((0, 5.2 - .16 * (z - 8), z, .45), (0, 5.2 - .16 * (z - 8), z + .3, .5), 'brass', tone=.8) for z in (10.2, 12.4)]
    s.group(b, .6); s.box((-3.6, 5.9, 4.9), (2.3, 1.0, 1.8), 'sage', tone=.5, soft=.4); s.group(b, .15); s.turned((-3.6, 6.4, 6.0), [(0, 1.0), (1.6, 1.0)], 'glass', tone=.6); s.egg((-3.6, 6.4, 8.0), (1.05, .9, .5), 'pole', tone=.6)
    s.group(b, .3); s.turned((4.4, 5.4, 2.6), [(0, 1.7), (1.0, 2.1), (3.2, 2.1), (3.8, 1.5)], 'glass', tone=.4); s.group(b, .05); s.egg((4.4, 7.0, 4.2), (1.2, .8, 1.3), 'lamp', tone=1.2); s.group(b, .15); s.egg((4.4, 5.6, 6.8), (1.6, 1.5, .7), 'pole', tone=.8)
    for x in (-1, 1): s.group(b, .9); o.sleeve(x, (x * 3.9, 0, 13.0, 2.4), (x * 7.6, 1.4, 10.0, 2.4), (x * 6.4, 5.4, 7.6, 1.9), 'sage', tex=cuff(.84), tone=.1)
    s.group(b, .5); [s.at(o.wrist(x)).egg((x * 6.2, 6.8, 7.2), (1.8, 1.7, 1.7), 'skin', tone=.4) for x in (-1, 1)]; s.group(n_, .8); s.ring((0, .6, -5.4), 3.9, 1.3, 'pink', tone=.4); s.bent((1.6, 3.8, -5.8, 1.2), (2.8, 5.0, -8.0, 1.3), (2.2 + o.wave(0, .8), 5.2, -10.0, .6), 'pink', tone=.5)
    skull(s, h_, (6.5, 6.2, 5.8), (1.0, .9, .8), -1.6, .9, 2.4); s.group(h_, .8); s.egg((0, -1.0, .8), (7.1, 6.4, 6.1), 'hair', tex=grain(1.1, .6)).egg((0, 6.7, -2.2), (6.0, 5.7, 5.5), 'hair', op=CUT, k=.6); [s.bent((x, 5.4, 4.2, 1.3), (x * 1.06, 6.6, 2.8, 1.2), (x * 1.25, 6.4, 1.4, .4), 'hair', tone=.5) for x in (-3.4, -1.2, 1.2, 3.4)]
    for x in (-1, 1):                                                                                                          # two plaits, a ribbon at the end of each
        P = [(x * 6.4, .6, -1.6, 1.7), (x * 7.6, 2.2, -4.2, 1.75), (x * 7.4, 3.6, -7.0, 1.6), (x * 6.8 + .5 * o.wave(0, 1.4), 4.4, -9.6, 1.3)]; [(s.group(h_, .25), s.egg(q[:3], (q[3], q[3], q[3] * .95), 'hair', tone=.5 - .35 * (i % 2))) for i, q in enumerate(P)]; s.group(h_, .15); s.egg((P[-1][0], P[-1][1] + .2, P[-1][2] - 1.0), (1.3, 1.1, .7), 'pink', tone=1.0); s.egg((P[-1][0], P[-1][1] + .1, P[-1][2] - 2.4), (.95, .9, 1.1), 'hair', tone=.6)
    s.group(h_, .5); s.disc((0, -.8, 5.0), 11.2, .7, 'straw', hang=2.0, tone=.2, pitch=-7, tex=lambda p, n, a: np.where(np.mod(np.hypot(p[:, 0], p[:, 1]) * .52, 1.0) < .30, -.7, .15)); s.group(h_, .35); s.turned((0, -1.0, 5.0), [(0, 6.2), (2.8, 5.8), (4.6, 4.6), (5.4, 2.6)], 'straw', tone=.2, tex=rings(2.4, .5, .3), pitch=-7); s.group(h_, .2); s.ring((0, -.9, 6.0), 6.2, .9, 'pink', tone=.3, pitch=-7)
    s.group(h_, .1); s.egg((-5.0, 4.8, 6.4), (2.0, 1.5, 1.2), 'beetle', tone=.6, yaw=30); s.egg((-6.8, 5.8, 6.2), (.9, .8, .7), 'boot', tone=.6)
    if hold == 'net': net(s, o.grip(1), (6.6, 7.8, 7.4), **(dict(lean=(10.5, -6.0), long=15.5) if way == 'west' else {}))
    if hold == 'jar': f = o.grip(1); s.group(f, .3); s.turned((6.4, 8.8, 7.6), [(0, 2.0), (1.0, 2.5), (4.4, 2.5), (5.2, 1.8)], 'glass', tone=.5); s.group(f, .05); s.egg((6.4, 10.8, 9.8), (1.4, .8, 1.5), 'lamp', tone=1.2); s.group(f, .15); s.egg((6.4, 9.0, 13.2), (2.0, 1.8, .8), 'pole', tone=.8)
    o.eyes('glasses', 2.7, -.9, iris='#4e7a52', fit=dict(side=(0, -1, 0), west=(0, 0, 1)), colour='green', near=7.0, eye='round'); [o.spot('blush', x * 4.6, -3.4, '#f08c74') for x in (-1, 1)]; o.spot('smile', .4, -4.3, '#a04a42'); [o.spot('dot', x, z, '#d98a62') for x, z in ((-3.2, -2.8), (3.2, -2.8), (0, -.6))]
    return o, dict(face=ROSY, skin=ROSY, hair=COPPERH, sage=SAGEC, straw=STRAWH, pink=PINKR, boot=BOOT, brass=BRASS, pole=POLEW, glass=GLASSJ, lamp=LAMPJ, mesh=MESH, beetle=BEETLE)


def old(which):
    """The figures the game has today, to stand beside: the explorer from three sides (0 to 2) and the old man of the Blushgrove (3)."""
    import bases as B
    f = B.old_man() if which == 3 else B.explorer(which); R = max(r for r, c in f); m = (min(c for r, c in f) + max(c for r, c in f)) // 2; return {(r - R - 1, c - m): tuple(int(t[i:i + 2], 16) for i in (1, 3, 5)) if isinstance(t, str) else t for (r, c), t in f.items()}


PEOPLE = dict(explorer=explorer, holger=holger, liv=liv, ulf=ulf, gudrun=gudrun, villads=villads, knud=knud, rune=rune, stranger=stranger, tilde=tilde, ebbe=ebbe, rosa=rosa, signe=signe, mikkel=mikkel, birger=birger, agnete=agnete, magnus=magnus, nils=nils, dagny=dagny, berit=berit, frode=frode, freja=freja, pernille=pernille, yrsa=yrsa, bo=bo, torben=torben, odd=odd, jonas=jonas, ida=ida, emil=emil, lone=lone, asta=asta, kaj=kaj, balder=balder, edda=edda, osvald=osvald, mo=mo, viggo=viggo, alma=alma, theo=theo, hjalmar=hjalmar, nanna=nanna, eske=eske, linnea=linnea)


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


def parted(o, dress, high=11.2):
    """A picture in two: what of somebody is higher than the board of the table before them, and the rest, which it hides."""
    where = []; im = o.draw(dress, places=where); over = {q: t for q, t in im.items() if where[1][q[0] + FOOT, q[1] + W // 2] > high}; return {q: t for q, t in im.items() if q not in over}, over


def wings(t=0.0, wide=37, high=31):
    """The shadow behind the Stranger, which is not quite his: {(row, column): how dark}, from the foot of whoever throws it."""
    out = {}; lift = 0.10 * math.sin(2 * math.pi * t)
    for r in range(-high, 3):
        for c in range(-wide, wide + 1):
            u, v = abs(c) / wide, -r / high; top = 0.34 + 0.62 * math.sin(math.pi * min(1.0, u * 1.18) ** 0.8) * (1 + lift) - 0.30 * u; k = u * 7.0; low = 0.06 + 0.40 * u ** 1.3 - 0.20 * (1 - abs(2 * (k - math.floor(k)) - 1)) * (u > 0.12); body = math.hypot(c / 8.5, (v - 0.42) / 0.50) < 1 or math.hypot((c - 1) / 4.4, (v - 0.98) / 0.15) < 1 or (4 <= c <= 13 and abs(v - 1.0 + 0.012 * (c - 4)) < 0.075 * (1 - (c - 4) / 10.0))
            if (u < 1 and low < v < top) or body: out[(r, c)] = 1.0 - 0.35 * v
    return out


HALL = [                                                                                                          # who is where in the hall of an evening: (who, from which side, column, row of the feet, the row something hides them from, what they are doing)
    ("holger", "front", 408, 124, 114, dict(hands={-1: ("chest", (1.0, 0.6, 7.0)), 1: ("chest", (-1.6, 1.6, 8.4))}, holds={-1: "mug", 1: "cloth"})), ("birger", "side", 345, 199, None, dict(hands={1: "table"})), ("ulf", "back", 452, 166, None, dict(hands={1: "up"}, holds={1: "mug"})), ("hjalmar", "front", 407, 188, 181, dict(hands={-1: ("table", (0, 0, 5.0))}, holds={-1: "mug"})), ("signe", "front", 429, 188, 181, dict(hands={-1: "mouth"}, holds={-1: "mug"}, eyes="shut")), ("viggo", "front", 451, 188, 181, dict(hands={-1: "wave"}, mouth="open")),
    ("liv", "side", 490, 200, None, {}), ("gudrun", "side", 516, 236, None, dict(own=True, beat=0.2)), ("knud", "west", 566, 236, None, {}), ("frode", "side", 524, 183, 174, dict(sit=True)), ("agnete", "west", 575, 184, 174, {}), ("tilde", "side", 545, 262, None, dict(step=0.1, beat=0.1)), ("explorer", "back", 512, 290, None, dict(step=0.3, beat=0.3)), ("ebbe", "front", 570, 299, None, dict(own=True, beat=0.2)), ("rosa", "front", 594, 268, None, dict(roll=5)), ("osvald", "side", 482, 160, None, {}),
    ("asta", "front", 621, 207, 197, {}), ("odd", "side", 598, 218, None, {}), ("magnus", "front", 420, 250, 243, dict(hands={1: "up"}, mouth="open")), ("dagny", "front", 452, 250, 243, dict(hands={-1: "mouth"}, holds={-1: "mug"}, eyes="smile")), ("eske", "side", 397, 276, None, dict(sit=True)), ("kaj", "west", 477, 276, None, dict(sit=True)), ("yrsa", "back", 421, 297, None, dict(sit=True)), ("stranger", "front", 353, 276, None, {})]


def peopled(who, shadow=0.55, picture="evening", dim=1.0, made=None):
    """The whole place, the game's own picture of it, with people in it, each in the light of where they are; and one at a table of his own. As numbers. made: pictures of people already drawn, by their line of the list."""
    from PIL import Image, ImageFilter
    src = Image.open(os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "shots", "tavern", "whole", picture + ".png")).convert("RGB"); im = np.asarray(src, float).copy(); soft = np.asarray(src.filter(ImageFilter.GaussianBlur(16)), float); level = np.clip(soft.mean(-1) / 66.0, 0.62, 1.06)
    for name, way, x, y, hid, doing in sorted(who, key=lambda q: q[3]):
        kw = dict(doing); coat = {k: kw.pop(k) for k in ("up", "mug") if k in kw}; o, dress = PEOPLE[name](way, pose=Pose(**kw), **coat); alone = name == "stranger" and not coat; f, over = parted(o, dress) if alone else (o.draw(dress), {}); low = [c for r, c in f if r > -9 and abs(c) < 13]; mid, wide = ((max(low) + min(low)) / 2, max(low) - min(low) + 1) if low else (0, 1); l = level[min(y, 831), x] * dim; warm = np.array((1.02, 0.96, 0.88)); board = lambda r, c: alone and 341 <= c <= 365 and 266 <= r <= 300
        if alone: l, warm = 0.94, np.array((1.0, 1.0, 1.0))
        if hid is None:
            for r in range(-4, 4):
                for c in range(-22, 23):
                    if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1 and not board(y + r, x + c): im[y + r, x + c] *= 0.60
        for (r, c), t in f.items():
            if (hid is None or y + r < hid) and not board(y + r, x + c): im[y + r, x + c] = np.array(t) * l * warm
        for (r, c), t in over.items(): im[y + r, x + c] = np.array(t) * l * warm
    return im


def hall(path, who=HALL, box=(322, 78, 662, 314), k=6):
    """The hall by evening, full of people."""
    from PIL import Image
    a, b, c, d = box; Image.fromarray(np.clip(peopled(who)[b:d, a:c], 0, 255).astype(np.uint8)).resize(((c - a) * k, (d - b) * k), 0).save(path)


NAMES = dict(holger="Holger", liv="Liv", ulf="Ulf", gudrun="Gudrun", knud="Knud", villads="Villads", ebbe="Ebbe", rosa="Rosa", tilde="Tilde", rune="Rune", signe="Signe", mikkel="Mikkel", birger="Birger", agnete="Agnete", magnus="Magnus", nils="Nils", dagny="Dagny",
             berit="Berit", frode="Frode", freja="Freja", pernille="Pernille", yrsa="Yrsa", bo="Bo", torben="Torben", odd="Odd", jonas="Jonas", ida="Ida", emil="Emil", lone="Lone", asta="Asta", kaj="Kaj", balder="Balder", edda="Edda", osvald="Osvald", mo="Mo", viggo="Viggo", alma="Alma", theo="Theo", hjalmar="Hjalmar", nanna="Nanna", eske="Eske", linnea="Linnea")


def sheet(path, names, k=7, cell=38, high=49, across=3, you=False):
    """People on one sheet, each from the front and turned, with their names; the player first if he is wanted, from three sides and in three more coats."""
    from PIL import Image, ImageDraw, ImageFont
    import tavern as V
    cells, words, first = [], [], 0
    if you:
        for n, (way, kw) in enumerate((("front", {}), ("side", {}), ("back", {}), ("front", dict(coat=MOSS, mitts=LEATHER, roll=BLUE)), ("front", dict(coat=MUSTARD, scarf=TEAL, mitts=TEAL)), ("front", dict(coat=PLUM, scarf=MUSTARD, mitts=MUSTARD, roll=TEAL)))): o, dress = explorer(way, **kw); cells.append((n, 0, o.draw(dress)))
        words += [("You", 1.5, 0), ("or in another coat", 4.5, 0)]; first = 1
    for q, n in enumerate(names):
        for m, way in enumerate(("front", "side")): o, dress = PEOPLE[n](way); cells.append((2 * (q % across) + m, first + q // across, o.draw(dress)))
        words.append((NAMES[n], 2 * (q % across) + 1, first + q // across))
    rows = first + (len(names) + across - 1) // across; w, h = cell * 2 * across, high * rows + 5; yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * 0.70
    for cx, cy, f in cells:
        x0, y0 = cell * cx + cell // 2, high * (cy + 1) - 5; low = [c for r, c in f if r > -9 and abs(c) < 13]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
        for r in range(-4, 4):
            for c in range(-20, 21):
                if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1 and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.58
        for (r, c), t in f.items():
            if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = t
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0); d = ImageDraw.Draw(big); font = ImageFont.truetype(os.path.join(os.path.dirname(os.path.dirname(HERE)), "assets", "fonts", "Tiny5.ttf"), 40)
    for t, cx, cy in words: x, y = cell * cx * k, (high * (cy + 1) - 1) * k; q = d.textlength(t, font=font); d.text((x - q / 2 + 3, y + 3 - 8), t, font=font, fill="#1c1118"); d.text((x - q / 2, y - 8), t, font=font, fill="#f6e3b8")
    big.save(path)


def _seen(job): n, way = job; o, dress = PEOPLE[n](way); return job, o.draw(dress)


def everybody(path, names, ways=("front", "side", "west", "back"), k=6, cell=36, high=54, across=3):
    """All of them with their names, each from every side, on the tavern's floor."""
    import multiprocessing
    from PIL import Image, ImageDraw, ImageFont
    import tavern as V
    with multiprocessing.Pool() as pool: got = dict(pool.map(_seen, [(n, w) for n in names for w in ways]))
    one = cell * len(ways) + 8; rows = (len(names) + across - 1) // across; w, h = one * across, high * rows + 6; yy, xx = np.mgrid[0:h, 0:w]; im = V.boards(xx, yy).astype(np.float64) * 0.70
    for q, n in enumerate(names):
        for m, way in enumerate(ways):
            f = got[n, way]; x0, y0 = one * (q % across) + 4 + cell * m + cell // 2, high * (q // across + 1) - 10; low = [c for r, c in f if r > -9 and abs(c) < 13]; mid, wide = (max(low) + min(low)) / 2, max(low) - min(low) + 1
            for r in range(-4, 4):
                for c in range(-20, 21):
                    if ((c - mid - 1.5) / (wide / 2 + 0.8)) ** 2 + ((r + 0.4) / 2.9) ** 2 <= 1 and 0 <= x0 + c < w: im[y0 + r, x0 + c] *= 0.58
            for (r, c), t in f.items():
                if 0 <= y0 + r < h and 0 <= x0 + c < w: im[y0 + r, x0 + c] = t
    big = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((w * k, h * k), 0); d = ImageDraw.Draw(big); font = ImageFont.truetype(os.path.join(os.path.dirname(os.path.dirname(HERE)), "assets", "fonts", "Tiny5.ttf"), 40)
    for q, n in enumerate(names):
        t = NAMES.get(n, "You"); x, y = (one * (q % across) + 6) * k, (high * (q // across + 1) - 2) * k - 10; d.text((x + 3, y + 3), t, font=font, fill="#1c1118"); d.text((x, y), t, font=font, fill="#f6e3b8")
    big.save(path); print(big.size)


if __name__ == "__main__":
    if sys.argv[2] == "hall": hall(sys.argv[1]); sys.exit()
    if sys.argv[2] == "alone": hall(sys.argv[1], box=(384, 208, 496, 312), k=14); sys.exit()
    if sys.argv[2] == "sheet": sheet(sys.argv[1], list(NAMES)[:17], you=True); sys.exit()
    if sys.argv[2] == "rest": sheet(sys.argv[1], list(NAMES)[17:]); sys.exit()
    if sys.argv[2] == "everybody": everybody(sys.argv[1], ["explorer"] + [n for n in NAMES if n != "stranger"]); sys.exit()
    names = sys.argv[2].split(","); cells = []
    for n in names:
        for way in ("front", "side", "back"): o, dress = PEOPLE[n](way); cells.append(o.draw(dress))
    show(cells, sys.argv[1], int(sys.argv[3]) if len(sys.argv) > 3 else 14, across=6)
