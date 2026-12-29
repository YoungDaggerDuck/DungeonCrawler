# The backs (decision 0170; the owner, 27 December 2026: "The mossback needs to look better too btw!", and of the four drawn for that: "Love them all! So let's keep all!"): beasts that carry a piece of their land about on them, four of Mossdeep and the same four of the Cinderways. Each is a sculpture as the people are
# (sculpt.py), so it is one and the same beast from its front, its back and its two sides, which is all that is ever seen of anybody (the owner: "front, back, and sides! No diagonal needed"). A place is told as in sculpt.py: to its right, towards where it looks, and up, from the ground under its middle.
# export_backs.py writes them out for the game.
#
#   python3 -W ignore tools/mockups/mossback.py out.png sheet                a sheet of all eight: from the front, the side and the back, and reared up
#   python3 -W ignore tools/mockups/mossback.py film.mp4 film                a film of them all, walking and biting (it wants tools/check.sh StageShots first, for the ground)
#   python3 -W ignore tools/mockups/mossback.py folder 1,2 walk big          one thing they do (walk, front, back, sides, bite; -cinder after it for the fire ones), so many times as large

import math
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import sculpt as S  # noqa: E402
from sculpt import Frame, Sculpt, ramp, turn  # noqa: E402

CANVAS = (48, 48, 34, 24)                                                                                          # as broad and high as it is looked at, where the ground under it is, its middle

# From a dark that leans to purple to a light that leans to yellow, as everybody's stuffs are.
SHELL = ramp("2b1c2e 49293a 6e3a3e 96543f bd7a48 dea55e f6d58c"); PLUM = ramp("221a34 352a52 51407a 7658a0 9f7cc0 cba8dc f2dcf4"); OCHRE = ramp("2c2030 4a3438 725040 9a734a c49c5c e6c67e faeab4"); HORN = ramp("2a1b2c 432838 5f3a42 7f544c a37a5e c8a57c ecd3a4"); MOSS = ramp("1c4236 25553b 2f7040 4a9443 74b64a a8d65c dcf08a"); DARK = ramp("1f1626 2f1f31 432c3c 5c3f49 7a5757 9b7a6c c2a78c")
STONE = ramp("23222f 35353f 4c4d53 686a69 878981 a9a999 cccbb4"); MAW = (74, 22, 34); EYE = ramp("a8481c f08a24 ffc848 fff0a0 fffbe0 ffffff ffffff"); GLOW = ramp("1b6a72 2c97a0 52c4c4 8ae6da c2faea f0fff8 ffffff"); CAP = ramp("123f4c 17606c 208a90 34b2ac 5cd4c4 9af0dc dcfff2"); STALK = ramp("2f5a5c 4a7f7c 6ca39a 94c4b4 bcdfcc def4e2 f4fff4"); LEAF = ramp("1d3f34 2a5f3c 3f8344 63a84c 92ca58 c4e672 eaf8a8")


HALF = S.SUN + np.array([0, 1, S.DEEP]) / math.hypot(1, S.DEEP); HALF = HALF / np.linalg.norm(HALF); GLOSS = dict(shell=1.7, horn=0.8, cap=1.2, leg=0.6)


def cushion(s, f, middle, size, many, r, seed=0, low=0.15, edge=None, back=None, of="moss", k=0.25, sink=0.16, tone=-0.15, vary=0.3, deep=1.7):
    """Moss as it grows: many small cushions close together over a round back, each lit on its own crown and dark where it meets the next; larger in the middle, small at the edge. low: how far down the round's side it goes; edge: how far forward it goes (both in the round's own measures), a function of how far to the
    right one is."""
    rng = np.random.default_rng(seed); s.part = "moss"; s.group(f, k=k); golden = math.pi * (3 - math.sqrt(5)); found = []
    for i in range(many):
        z = 1 - (1 - low) * (i + 0.5) / many; q = math.sqrt(max(0, 1 - z * z)); a = i * golden + rng.uniform(-0.25, 0.25); d = np.array([q * math.cos(a), q * math.sin(a), z])
        if edge and d[1] > edge(d[0]) or back and d[1] < back(d[0]): continue
        big = r * (1.12 - 0.34 * q) * rng.uniform(0.86, 1.14); found.append((np.asarray(middle) + np.asarray(size) * d - d * big * sink, big, rng.uniform(-vary, vary)))
    at, broad = np.array([p for p, _, _ in found]), np.array([b for _, b, _ in found])
    def cells(p, n, along):
        """Each cushion is its own: darker along the line where it meets the next, a little lighter on its crown."""
        far = np.sqrt(((p[:, None, :] - at[None]) ** 2).sum(-1)) / broad[None]; near = np.sort(far, 1); return np.interp(near[:, 1] - near[:, 0], (0.0, 0.16, 0.42), (-deep, -0.25 * deep, 0.35))
    for p, big, lean in found: s.egg(tuple(p), (big, big, big * 0.9), of, tone=tone + lean, tex=cells)


def shell(s, f, middle, size, seam=0.55, edge=None, low=0.16, lines=None, tone=0.0, k=0.7, lip=None, of="shell", part="body"):
    """Half a round, hard and smooth: a line down its middle where its two halves meet, a lip all round its foot, and shade on it under the edge of the moss."""
    m, z = np.asarray(middle, float), np.asarray(size, float)
    def tex(p, n, along):
        d = (p - m) / z; out = np.where((np.abs(p[:, 0]) < seam) & (d[:, 2] > 0.05), -1.8, 0.0)
        if lines: out = out + np.where((np.abs(np.abs(d[:, 0]) - lines) < 0.05) & (d[:, 2] > 0.12), -0.6, 0.0)
        if edge is not None: gap = d[:, 1] - edge(d[:, 0]); out = out - 1.5 * ((gap > -0.05) & (gap < 0.17) & (d[:, 2] > low))
        return out
    s.part = part; s.group(f, k=k); s.egg(middle, size, of, tex=tex, tone=tone)
    if lip: s.disc((middle[0], middle[1], middle[2] - lip[1]), size[0] * lip[0], 0.72, of, tone=1.0, narrow=size[1] / size[0])


def between(a, b, much): """A stuff between two: so much of the way from the first to the second."""; return a + (b - a) * much


# ------------------------------------------------------------------------------------------------------------ how they move
#
# The owner, of a first walk that was drawn afresh thirty times a second: "There seems to be a lot of twitching"; and of a second, one still body with legs that slid about under it: that its legs were "separate from the body like they are plastered on". So this is how the turkey, the crab and the
# slimes go, and what is said of beasts on four legs everywhere: few poses, each held about a twelfth of a second, and in each the whole beast. It strides, low and long, one half of its feet ahead and the other behind, its weight on one side; its feet pass, and it is high and short; it strides on its other side. Its head is a beat behind its
# chest, and what it carries on its back a beat behind that. The legs grow out of the body: a hip goes where the body goes, a foot stays where it was set down.

class Motion:
    """What becomes of a part: it is squashed about a place on the ground, turned and moved."""
    def __init__(s, squash=(1, 1, 1), yaw=0.0, pitch=0.0, roll=0.0, by=(0, 0, 0), about=(0, 0, 0)): s.S, s.R, s.t, s.o = np.asarray(squash, float), turn(yaw, pitch, roll), np.asarray(by, float), np.asarray(about, float)
    def __call__(s, p): return s.o + s.R @ (s.S * (np.asarray(p, float) - s.o)) + s.t
    def back(s, p): return ((p - s.o - s.t) @ s.R) / s.S + s.o


STILL = Motion(); POSES = 6; WAY = 21.0                                                                             # how many poses a walk has, and how far it goes in all of them, in pixels


CALM = 0.58                                                                                                        # how much of that it does (the owner, of all of it: "wobble a tad too much")


def walking(k, much=1.0):
    """Its parts in one of the poses of a walk: it strides at the first and in the middle, and its feet pass in between. `much`: how light on its feet it is."""
    at = k / POSES; m = CALM * much; bounce = lambda late=0.0: m * math.cos(4 * math.pi * (at - late)); sway = lambda late=0.0: m * math.cos(2 * math.pi * (at - late))      # most as it strides, least as its feet pass; most on its one side, least on its other
    body = Motion(squash=(1.005 + 0.025 * bounce(), 1.01 + 0.04 * bounce(), 0.99 - 0.06 * bounce()), yaw=2.6 * sway(), pitch=2.4 * bounce(0.03), roll=5.0 * sway(), by=(0.5 * sway(), 0, 0.1 - 0.75 * bounce()))
    head = Two(Motion(yaw=3.6 * sway(0.05), pitch=3.2 * bounce(0.07), by=(0, 0.25 + 0.45 * bounce(0.07), -0.35 * bounce(0.07)), about=(0, 4.0, 4.0)), body)
    moss = Two(Motion(squash=(1.01 - 0.01 * bounce(0.08), 1.01 - 0.01 * bounce(0.08), 1.0 + 0.05 * bounce(0.08)), roll=-2.0 * sway(0.08), by=(0, -0.05 - 0.25 * bounce(0.08), 0.3 * bounce(0.08)), about=(0, -1.0, 4.0)), body)
    cap = Two(Motion(roll=-8.0 * sway(0.10), by=(0, -0.1 - 0.3 * bounce(0.10), 0.5 * bounce(0.10)), about=(0, -3.0, 8.0)), body); return dict(body=body, head=head, moss=moss, cap=cap)


def breathing():
    """Its parts as it has drawn breath, standing: its back a little higher, what it carries a little higher still."""
    body = Motion(squash=(1.012, 1.0, 1.055), by=(0, 0, 0.12)); return dict(body=body, head=Two(Motion(by=(0, 0.15, 0.25)), body), moss=Two(Motion(squash=(1.0, 1.0, 1.02), by=(0, 0, 0.35)), body), cap=Two(Motion(by=(0, 0, 0.75)), body))


class Two:
    """One motion after another."""
    def __init__(s, first, then): s.a, s.b = first, then
    def __call__(s, p): return s.b(s.a(p))
    def back(s, p): return s.a.back(s.b.back(p))
    @property
    def R(s): return s.b.R @ s.a.R
    @property
    def S(s): return s.a.S * s.b.S


def moving(pose, much=1.0): """What its parts do in a pose: a step of a walk, breath drawn, or nothing."""; return {} if pose is None else breathing() if pose == "breath" else walking(pose, much)


def gait(k, side, pose, reach=3.7, high=2.2, wave=False):
    """How far forward and how high a foot is in a pose: half the feet carry, going back under it, while the other half go forward through the air; each has a neighbour of the other half on either side. `wave`: they go one after another instead, from the last to the first."""
    if pose is None or pose == "breath": return 0.0, 0.0
    u = (pose / POSES + (0.5 * ((k + (side > 0)) % 2) if not wave else 0.25 * k + 0.5 * (side > 0))) % 1.0; return (reach * (1 - 4 * u), 0.0) if u < 0.5 else (reach * (4 * u - 3), high * math.sin(math.pi * (2 * u - 1)))


def stubs(s, pose, body, up=0.0, at=(4.6, -0.6, -5.0), hip=4.6, knee=(6.2, 8.2, 6.8), foot=(6.9, 9.6, 7.8), fan=(1.9, -0.1, -0.9), high=3.4, thick=1.75, of="leg", reach=3.7, along=0.0):
    """Three pairs of short round legs (the owner: "simple yet quality"): the first beside the head, the second furthest out, the third behind it, so that from any side one sees each of them and a gap. They grow out of the body, whose motion is `body`. `up`: how far its front has risen, which takes the first pair along; `along`: how far
    they have gone forward with it as it bites."""
    s.part = "legs"
    for side in (-1, 1):
        for k, y in enumerate(at):
            y += along * (0.75, 0.9, 1.0)[k]; go, lift = gait(k, side, pose, reach); r = up if k == 0 else 0.0; a = body((side * hip, y, high)); c = np.array((side * (foot[k] + 0.5 * r), y + fan[k] + go + 0.8 * r, 0.75 + lift + 3.0 * r))
            b = body((side * knee[k], y + 0.45 * fan[k], high + 0.4 + 2.6 * r)); b = b + np.array((0, 0.5 * go, 0.55 * lift)); s.group(k=0.9); s.far[s.g] = side; s.limb((*a, thick * 1.08), (*b, thick), of); s.limb((*b, thick), (*c, thick * 0.82), of); s.egg((c[0] + 0.15 * side, c[1] + 0.35, c[2] - 0.05), (thick * 1.02, thick * 1.12, 0.95), of, tone=-0.35)


def posture(bite, back=0.6, tip=5.0, lunge=2.6, dip=4.0):
    """Where its body is: `bite` below nothing is how far it has reared up to warn, above it how far it has thrown itself forward."""
    up, fwd = max(0.0, -bite), max(0.0, bite); return Frame((0, lunge * fwd - back * up, 1.9 * up), turn(pitch=-tip * up * 3.4 + dip * fwd)), up, fwd


def sprout(s, f, x, y, z, tall=1.6, lean=0.3):
    """Two small leaves on a stalk, no taller than a fingernail."""
    s.part = "cap"; s.group(f, k=0.2); s.limb((x, y, z, 0.4), (x + lean, y, z + tall, 0.4), "leaf", tone=-0.4); s.limb((x + lean, y, z + tall, 0.5), (x + lean - 1.5, y, z + tall + 0.9, 0.45), "leaf", tone=1.3); s.limb((x + lean, y, z + tall, 0.5), (x + lean + 1.5, y, z + tall + 0.8, 0.45), "leaf", tone=0.7)


def glowcap(s, f, x, y, z, tall=2.2, wide=2.3, lean=0.2):
    """One of Mossdeep's glowcaps, small: a pale stalk, a round cap with its rim turned down."""
    s.part = "cap"; s.group(f, k=0.2); s.limb((x, y, z, 0.85), (x + lean, y + 0.2, z + tall, 0.75), "stalk", tone=0.2); s.group(f, k=0.2); s.egg((x + lean, y, z + tall + 0.2), (wide, wide * 0.96, wide * 0.72), "cap"); s.box((x + lean, y, z + tall - wide * 0.75), (wide * 1.3, wide * 1.3, wide * 0.75), "cap", soft=0.2, op=S.CUT)


def beetle(pose=None, bite=0.0):
    """1. A beetle, low and broad: a round shell in two halves with a lip all round, a cushion of moss that hangs down over the back of it, broad jaws, six legs."""
    s = Sculpt(); s.far = {}; f, up, fwd = posture(bite); s.motion = moving(pose); stubs(s, pose, s.motion.get("body", STILL), up, along=2.4 * fwd); s.part = "body"; edge = lambda x: 0.20 - 0.24 * x * x + 0.09 * np.sin(8.0 * x + 0.8)
    s.group(f, k=1.0); s.egg((0, 0.6, 3.0), (6.4, 6.6, 2.0), "dark"); shell(s, f, (0, -0.9, 4.0), (8.4, 7.4, 4.9), edge=edge, lip=(0.99, 0.9))
    s.part = "head"; s.group(f, k=0.9); s.egg((0, 6.6, 3.7), (4.6, 3.0, 2.8), "brow", tone=0.1); s.egg((0, 8.2, 3.4), (3.9, 2.6, 2.4), "cheek", tone=0.1); s.egg((0, 9.9, 3.0), (3.0, 2.3, 1.9), "dark", tone=0.35); shell(s, f, (0, 5.5, 4.6), (5.4, 2.4, 2.3), seam=0, tone=0.2, part="head")
    cushion(s, f, (0, -1.3, 4.3), (7.9, 7.2, 5.1), 20, 2.75, 21, low=0.24, edge=edge); sprout(s, f, -2.2, -2.8, 9.6, 1.3)
    s.jaws = "fangs", up, fwd, f((0, 11.2, 2.0)); s.eyes = [f((side * 2.6, 9.4, 4.9)) for side in (-1, 1)]; return s, dict(shell=SHELL, horn=HORN, dark=DARK, moss=MOSS, leaf=LEAF, leg=HORN, fang=FANG, brow=between(SHELL, DARK, 0.36), cheek=between(SHELL, DARK, 0.70))


def boulder(pose=None, bite=0.0, lies=0.0):
    """2. A stone that walks: its back is a boulder of the cave, grown over with moss, glowcaps on it; under its brow the dark, and two eyes in it; short thick legs. Asleep it is a stone like any other. `lies`: 1 as it lies there, a stone; a half as it looks up."""
    s = Sculpt(); s.far = {}; f, up, fwd = posture(bite, tip=4.0); f = Frame(f.at - np.array((0, 0, 2.3 * lies)), f.A); s.motion = moving(pose, 0.8)
    if lies < 1: stubs(s, pose, s.motion.get("body", STILL), up, thick=2.1, knee=(6.4, 8.2, 6.9), foot=(7.0, 9.4, 7.7), fan=(1.4, -0.1, -0.7), high=3.0 - 1.6 * lies, reach=3.3, along=2.4 * fwd)
    s.part = "body"
    if lies < 1: s.group(f, k=1.0); s.egg((0, 1.4, 3.2), (6.4, 6.0, 2.4), "dark", tone=-0.6)
    s.group(f, k=0.30); s.egg((0, -1.2, 4.6), (7.6, 7.0, 4.9), "stone"); s.box((-1.0, -1.6, 6.0), (4.6, 5.0, 3.7), "stone", soft=1.0, yaw=16, pitch=5, roll=4); s.box((-4.4, 1.0, 4.9), (3.6, 4.6, 2.9), "stone", soft=0.8, yaw=-24, roll=24, tone=0.4); s.box((4.6, -0.6, 4.8), (3.2, 4.8, 2.9), "stone", soft=0.8, yaw=24, roll=-26, tone=-0.35); s.box((0.8, 4.4, 5.0), (4.8, 2.0, 2.2), "stone", soft=0.6, pitch=26, yaw=-7, tone=0.55)
    s.part = "head"
    if lies < 1: s.group(f, k=0.6); s.egg((0, 6.4 - 2.6 * lies, 3.4), (4.6, 3.0, 2.4), "dark", tone=-0.4 - 1.6 * lies)
    if lies == 0: s.egg((0, 9.0, 2.9), (3.1, 2.5, 1.9), "dark", tone=0.35)
    cushion(s, f, (-0.4, -1.8, 5.3), (7.5, 6.8, 5.0), 24, 2.5, 11, low=0.02, edge=lambda x: 0.28 + 0.30 * np.sin(4.4 * x - 1.1) - (0.4 if x > 0.7 else 0))
    glowcap(s, f, 3.0, -2.6, 8.8, 3.8, 3.1); glowcap(s, f, -3.6, -3.6, 8.6, 2.4, 2.1, -0.3); glowcap(s, f, 0.0, -6.0, 7.8, 1.7, 1.5, 0.2)
    s.jaws = ("tusks" if lies == 0 else ""), up, fwd, f((0, 10.6, 1.9)); s.eyes = [f((side * 2.4, 8.8 - 3.2 * lies, 4.5 - 0.4 * lies)) for side in (-1, 1)] if lies < 1 else []; return s, dict(stone=STONE, horn=STONE, dark=DARK, moss=MOSS, cap=CAP, stalk=STALK, leaf=LEAF, leg=STONE, fang=FANG)


def plated(pose=None, bite=0.0):
    """3. A long back of plates that lie over one another, a wood of moss on it; feelers; eight short legs that go one after another."""
    s = Sculpt(); s.far = {}; f, up, fwd = posture(bite, tip=4.5); s.motion = moving(pose, 0.8); body = s.motion.get("body", STILL); s.part = "legs"
    for side in (-1, 1):
        for k, y in enumerate((5.2, 1.7, -1.8, -5.3)):
            go, lift = gait(k, side, pose, 2.3, 1.8, wave=True); r = up * max(0, 1 - 0.5 * k); q = (7.0, 6.8, 6.8, 6.9)[k]; a = body((side * 4.6, y, 2.6 + 2 * r)); b = body((side * (q + 0.5), y, 2.5 + 3 * r)) + np.array((0, 0.45 * go, 0.6 * lift)); c = np.array((side * (q + 1.7), y + go + (1.2, 0.4, -0.4, -1.2)[k], 0.65 + lift + 3.2 * r))
            s.group(k=0.7); s.far[s.g] = side; s.limb((*a, 1.3), (*b, 1.2), "leg", tone=0.3); s.limb((*b, 1.2), (*c, 1.05), "leg", tone=0.1)
    s.part = "body"
    s.group(f, k=1.0); s.egg((0, -0.4, 2.8), (5.8, 8.0, 1.8), "dark"); wide = (6.0, 7.3, 7.8, 7.7, 6.9, 5.2); high = (3.9, 5.4, 6.2, 6.1, 5.2, 3.6)
    for k in range(6):
        y = 5.2 - 2.75 * k; b = Frame(f.at * (1 - 0.16 * k), turn(pitch=(-15.0 * up + 4.0 * fwd) * (1 - 0.2 * k))); lip = lambda p, n, along, y=y: np.where(p[:, 1] > y + 0.75, 1.0, np.where(p[:, 1] < y - 0.9, -0.8, 0.0))
        s.group(b, k=0.3); s.egg((0, y - 0.6, 2.2), (wide[k], 2.45, high[k]), "shell", tex=lip)
        if k == 2: bed = b
    cushion(s, bed, (0, -1.3, 2.3), (7.6, 7.4, 6.1), 24, 2.6, 4, low=0.36, edge=lambda x: 0.40 - 0.20 * x * x + 0.08 * np.sin(8 * x), back=lambda x: -0.62 + 0.16 * x * x + 0.08 * np.sin(7 * x + 2)); sprout(s, bed, 1.8, -2.2, 8.2, 1.2, -0.3)
    s.part = "head"; s.group(f, k=0.8); s.egg((0, 7.5, 3.4), (4.5, 2.5, 2.4), "dark", tone=-0.4); s.egg((0, 6.8, 4.6), (4.9, 1.9, 1.7), "shell", tone=0.5)
    for side in (-1, 1): s.group(f, k=0.3); s.bent((side * 2.2, 9.2, 4.2, 0.6), (side * 4.4, 11.6, 6.2 + up, 0.5), (side * 6.4, 13.4, 4.6 + 2 * up, 0.42), "horn", tone=1.0)
    s.jaws = "fangs", up, fwd, f((0, 9.6, 1.7)); s.eyes = [f((side * 2.5, 9.4, 3.9)) for side in (-1, 1)]; return s, dict(shell=OCHRE, horn=HORN, dark=DARK, moss=MOSS, leaf=LEAF, leg=HORN, fang=FANG)


def horned(pose=None, bite=0.0, low=0.0):
    """4. A horned beetle, heavier: a great horn it rams with, a high neck, a dark shell with a wood of moss on it. `low`: its head down, to run at somebody."""
    s = Sculpt(); s.far = {}; f, up, fwd = posture(bite, tip=4.0, lunge=3.6, dip=6.0); s.motion = moving(pose, 1.0 + 0.3 * low); f = Frame(f.at + np.array((0, 0.6, -0.5)) * low, f.A @ turn(pitch=13.0 * low)); stubs(s, pose, s.motion.get("body", STILL), up, reach=3.7 + 0.8 * low, at=(4.2, -1.2, -6.0), fan=(1.9, -0.1, -1.0), thick=1.95, knee=(6.6, 8.6, 7.0), foot=(7.4, 10.2, 8.1), along=3.2 * fwd); s.part = "body"; edge = lambda x: 0.10 + 0.20 * np.sin(6 * x)
    s.group(f, k=1.0); s.egg((0, 0.2, 3.3), (6.4, 6.8, 2.1), "dark"); shell(s, f, (0, -2.4, 4.4), (8.4, 7.0, 5.2), edge=edge, lip=(0.99, 1.0)); shell(s, f, (0, 4.4, 4.8), (6.8, 3.7, 4.0), seam=0, k=1.2, tone=0.2); s.bent((0, 5.0, 6.8, 2.0), (0, 6.6, 8.2, 1.7), (0, 8.2, 8.8, 1.2), "shell", tone=0.9); s.limb((0, 8.1, 8.8, 1.2), (0, 10.2, 8.9, 0.8), "horn", tone=1.4)
    s.part = "head"; s.group(f, k=0.8); s.egg((0, 7.8, 3.7), (4.3, 2.5, 2.4), "dark", tone=-0.4); s.group(f, k=0.7); s.bent((0, 8.0, 4.6, 2.3), (0, 12.2, 5.2, 2.1), (0, 14.0, 9.4, 1.15), "horn", tone=1.1); [s.limb((0, 13.8, 8.8, 1.15), (q * 2.7, 14.6, 11.4, 0.7), "horn", tone=1.5) for q in (-1, 1)]
    cushion(s, f, (0, -2.8, 4.7), (7.9, 6.6, 5.4), 22, 2.75, 8, low=0.14, edge=edge); sprout(s, f, -2.8, -3.0, 9.8, 1.4)
    s.jaws = "fangs", up, fwd, f((0, 9.6, 1.9)); s.eyes = [f((side * 2.8, 9.3, 4.3)) for side in (-1, 1)]; return s, dict(shell=PLUM, horn=HORN, dark=DARK, moss=MOSS, leaf=LEAF, leg=HORN, fang=FANG)


FANG = ramp("3a2232 6e4440 9c6e54 c89e78 e8cfa2 f8ecca fffbea"); EMBERS = ramp("3a1016 7c1e18 bc3c18 ee7420 ffac40 ffdc84 fff8dc"); CINDERS = ramp("ffe08c ffa836 ee6a20 8e2a1e 2b2430 3d3646 5a5268"); BLACK = ramp("100e17 1c1925 2c2836 413c4e 5f596f 8f8aa0 d2cfdd"); BURNT = ramp("1a0e14 36151a 5e221d 8c361f ba5422 e4862f ffc06a"); LAVA = ramp("8a2016 c43a16 ee6a1c ff9a30 ffc858 ffe898 fffbe0"); COAL = ramp("15141d 23222e 353442 4c4b5d 6a6a7e 9697a9 d0d2de"); EMBER_HEAD = ramp("170b11 2e1117 50191b 7c2a1e ac4722 da742c ffb260")


SLATE = ramp("1b2234 2a344c 3d4b68 566684 7486a0 9cb0c2 d2e2ec"); ORE = ramp("3c1a1c 62292a 95472f c07048 d6a084 e8cfc0 fbf2ec")


def oreback(pose=None, bite=0.0, lies=0.0):
    """The stone that walks as it is in the slate (decision 0213): blue stone, and iron out of its back in broken lumps. Asleep it is a great lump of ore like those it lies among."""
    s = Sculpt(); s.far = {}; f, up, fwd = posture(bite, tip=4.0); f = Frame(f.at - np.array((0, 0, 2.3 * lies)), f.A); s.motion = moving(pose, 0.8)
    if lies < 1: stubs(s, pose, s.motion.get("body", STILL), up, thick=2.1, knee=(6.4, 8.2, 6.9), foot=(7.0, 9.4, 7.7), fan=(1.4, -0.1, -0.7), high=3.0 - 1.6 * lies, reach=3.3, along=2.4 * fwd)
    s.part = "body"
    if lies < 1: s.group(f, k=1.0); s.egg((0, 1.4, 3.2), (6.4, 6.0, 2.4), "dark", tone=-0.6)
    s.group(f, k=0.30); s.egg((0, -1.2, 4.6), (7.6, 7.0, 4.9), "stone"); s.box((-1.0, -1.6, 6.0), (4.6, 5.0, 3.7), "stone", soft=0.8, yaw=16, pitch=5, roll=4); s.box((-4.4, 1.0, 4.9), (3.6, 4.6, 2.9), "stone", soft=0.6, yaw=-24, roll=24, tone=0.4); s.box((4.6, -0.6, 4.8), (3.2, 4.8, 2.9), "stone", soft=0.6, yaw=24, roll=-26, tone=-0.35); s.box((0.8, 4.4, 5.0), (4.8, 2.0, 2.2), "stone", soft=0.5, pitch=26, yaw=-7, tone=0.1)
    # the iron: broken pieces that lean outward, the largest on the crown of it, small ones round that
    for (x, y, z), (a, b, c), yw, pt, rl, t in (((0.6, -2.4, 10.2), (2.5, 2.2, 3.2), 24, -10, 8, 0.25), ((-4.3, -1.6, 8.9), (1.9, 1.9, 2.7), -20, 2, -30, 0.45), ((4.6, -3.0, 8.3), (1.8, 2.0, 2.7), 40, -8, 34, -0.15), ((-1.6, 2.6, 8.8), (1.5, 1.3, 2.0), -12, 34, -10, -0.7), ((0.6, -6.8, 7.7), (2.1, 1.6, 2.3), 12, -36, 4, 0.0), ((3.6, 2.6, 7.6), (1.2, 1.1, 1.5), 10, 28, 24, 0.2)):
        s.group(f, k=0.02); s.box((x, y, z), (a, b, c), "cap", soft=0.12, yaw=yw, pitch=pt, roll=rl, tone=t)
    s.part = "head"
    if lies < 1: s.group(f, k=0.6); s.egg((0, 6.4 - 2.6 * lies, 3.4), (4.6, 3.0, 2.4), "dark", tone=-0.4 - 1.6 * lies)
    if lies == 0: s.egg((0, 9.0, 2.9), (3.1, 2.5, 1.9), "dark", tone=0.35)
    s.jaws = ("tusks" if lies == 0 else ""), up, fwd, f((0, 10.6, 1.9)); s.eyes = [f((side * 2.4, 8.8 - 3.2 * lies, 4.5 - 0.4 * lies)) for side in (-1, 1)] if lies < 1 else []; return s, dict(stone=SLATE, horn=SLATE, dark=DARK, moss=ORE, cap=ORE, stalk=ORE, leaf=ORE, leg=SLATE, fang=FANG)


def cinder(made):
    """Its cousin of the cinderways: the same beast, black, with cinders on its back that glow where they part, and what grew there on fire."""
    s, dress = made; s.what = [("face_cinders" if of == "moss" else of, tone * (1.0 if of != "moss" else 0.6) + (0.0 if of != "moss" else -0.15), (lambda p, n, along, tex=tex: 2.05 * tex(p, n, along)) if of == "moss" and tex else tex, fr) for of, tone, tex, fr in s.what]      # (lit evenly: what glows does not wait for the sun)
    s.what = [(of, tone - (1.3 if of == "dark" else 0.0), (lambda p, n, along: np.interp(p[:, 2], (0.6, 2.2, 4.6), (0.5, -0.7, -2.1))) if of == "leg" and "stone" not in dress else tex, fr) for of, tone, tex, fr in s.what]
    dress = {**dress, "face_cinders": CINDERS}; to = dict(shell=BLACK, horn=BURNT, dark=EMBER_HEAD, moss=CINDERS, leaf=LAVA, stone=COAL, cap=LAVA, stalk=BURNT, leg=COAL if "stone" in dress else BURNT, fang=EMBERS); to.update(brow=between(BLACK, EMBER_HEAD, 0.45), cheek=between(BLACK, EMBER_HEAD, 0.8)); return s, {k: to.get(k, v) for k, v in dress.items()}


# Fangs, by letters: m l w its tones from its root to its pale point, r the inside of its mouth. Seen from before (the middle of a row is its own middle), and from the side, where a row begins at its mouth. Three ways: as it goes, open as it rears, shut on something.
JAWS = dict(
    fangs=((["m....m", "lw..wl", ".w..w."], ["mrrrrm", "lrrrrl", "lw..wl", "w....w"], ["mlrrlm", ".lwwl.", "..ww.."]), (["ml.", ".lw", "..w"], [".lw", "ml.", "rr.", "ml.", ".lw"], ["mll", ".ww"])),
    tusks=((["ll..ll", "lw..wl", "w....w"], ["llrrrrll", "lrrrrrrl", "lw.rr.wl", "w......w"], ["llrrll", ".lwwl.", ".w..w."]), (["ll.", ".lw", "..w"], ["ll.", "rlw", "rr.", "ll."], ["lll", ".ww"])))
TONES = dict(d=1, m=3, l=4, w=6)


def moved(s):
    """The whole of it, each part as its motion has it: what a round is turned and squashed by, what lies on it is too."""
    for n, r in enumerate(s.rounds):
        m = s.motion.get(s.parts[int(r[1])])
        if m is None: continue
        kind = int(r[0])
        for at in {S.LIMB: (4, 8), S.BENT: (4, 8, 12)}.get(kind, (4,)): r[at:at + 3] = m(r[at:at + 3])
        if kind not in (S.LIMB, S.BENT): A = r[7:16].reshape(3, 3).copy(); r[7:16] = (A @ m.R.T).ravel(); r[16:19] *= m.S if kind in (S.EGG, S.BOX) else 1.0
    s.eyes = [s.motion["head"](p) for p in s.eyes] if s.motion else s.eyes; s.jaws = (*s.jaws[:3], s.motion["head"](s.jaws[3])) if s.motion else s.jaws


FINE = 4


def fields(s):
    """What sculpt.c sees, sixteen looks to a pixel: which round is met, where, how its skin lies, how open it is, how much sun it has."""
    W, H, FOOT, MID = CANVAS; out = np.zeros(W * H * FINE * FINE * 11, np.float32); S.C.hide(np.zeros(1, np.int32), 0); S.C.look(np.array(s.rounds, np.float32).reshape(-1), len(s.rounds), W, H, FINE, MID, FOOT, S.DEEP, S.SUN.astype(np.float32), out); q = out.reshape(H * FINE, W * FINE, 11)
    return q[..., 0] > 0, np.where(q[..., 0] > 0, q[..., 1].astype(int), -1), q[..., 2:5].astype(float), q[..., 5:8].astype(float), q[..., 8].astype(float), q[..., 9].astype(float), q[..., 10].astype(float)


def lights(s, F, rest=None):
    """
    The tone of every look, before it is cut into tones, as sculpt.py has it. `rest`: the same beast as it stands, (its rounds' picture, its tones): where a part has only been moved, it keeps the tones it has standing, so that a walk is one painting that moves and not a new one for every pose. (Drawn afresh, a third of
    its pixels changed with each step, and it shimmered.)
    """
    hit, who, p, N, open_, sun, along = F; light = 0.75 + 3.1 * np.maximum(0, N @ S.SUN) * sun + 1.55 * (0.5 + 0.5 * N[..., 2]) * (0.35 + 0.65 * open_) + 0.6 * np.maximum(0, N[..., 1]) - 1.35 * (1 - open_) * np.clip(0.4 + p[..., 2] / 16, 0.4, 1); T = s.turned
    for i, (stuff, tone, tex, frame) in enumerate(s.what):
        m = who == i
        if not m.any(): continue
        if stuff.startswith("face"): light[m] = np.maximum(2.9, 4.15 + (light[m] - 3.6) * 0.62)
        motion = s.motion.get(s.parts[int(s.rounds[i][1])]); a, b = T.back(p[m]), T.back(p[m] + N[m])
        if motion is not None: a, b = motion.back(a), motion.back(b)
        n0 = (b - a) @ T.A.T; light[m] += tone + GLOSS.get(stuff, 0.0) * np.clip((n0 @ HALF - 0.955) / 0.03, 0, 1)
        if tex: q = frame.back(a); light[m] += tex(q, frame.back(b) - q, along[m])
        if rest is not None and motion is not None:
            (_, who0, p0, *_), light0 = rest; at = a @ T.A.T; r = np.floor((S.DEEP * at[:, 1] - at[:, 2] + CANVAS[2]) * FINE).astype(int); c = np.floor((at[:, 0] + CANVAS[3]) * FINE).astype(int); ok = (r >= 0) & (r < light0.shape[0]) & (c >= 0) & (c < light0.shape[1]); r, c = np.where(ok, r, 0), np.where(ok, c, 0)
            same = ok & (who0[r, c] >= 0); same[same] &= np.array([s.rounds[k][1] for k in who0[r, c][same]]) == s.rounds[i][1]; same &= np.abs(p0[r, c] - at).max(1) < 0.9; light[m] = np.where(same, light0[r, c], light[m])
    return light


def cut(s, dress, F, light):
    """Pixels: each of the stuff that fills most of it, in one of its seven tones; tones in clean patches, dark where the beast ends on the side away from the sun and where one part lies behind another."""
    hit, who, p, *_ = F; W, H, FOOT, MID = CANVAS; names = sorted({w[0] for w in s.what}); of = np.array([names.index(w[0]) for w in s.what] + [-1])[who]; depth = np.where(hit, p[..., 1] + p[..., 2] * S.DEEP, -99.0)
    cell = lambda a: a.reshape(H, FINE, W, FINE).transpose(0, 2, 1, 3).reshape(H, W, FINE * FINE); O, L, D = cell(of), cell(light), cell(depth); count = np.stack([(O == k).sum(-1) for k in range(len(names))], -1); on = count.sum(-1) >= FINE * FINE * 0.5; best = np.where(on, count.argmax(-1), -1); same = O == best[..., None]; many = np.maximum(1, same.sum(-1)); tone, far = ((a * same).sum(-1) / many for a in (L, D)); far[~on] = -99
    up = lambda a, dy, dx, fill: np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + H, 1 + dx:1 + dx + W]; total, weight = tone * 6, np.full(tone.shape, 6.0)
    for dy, dx, k in ((1, 0, 1.0), (-1, 0, 1.0), (0, 1, 1.0), (0, -1, 1.0), (1, 1, 0.5), (1, -1, 0.5), (-1, 1, 0.5), (-1, -1, 0.5)): ok = k * ((up(best, dy, dx, -1) == best) & (np.abs(up(far, dy, dx, -99) - far) < 1.6)); total += ok * up(tone, dy, dx, 0.0); weight += ok
    tone = total / weight
    for dy, dx, k in ((1, 0, 1.0), (0, 1, 1.0), (0, -1, 0.35)): tone -= 0.95 * k * (on & ~up(on, dy, dx, False))
    for dy, dx in ((1, 0), (0, 1), (0, -1), (-1, 0)): tone -= 0.6 * (on & up(on, dy, dx, False) & (up(far, dy, dx, -99) - far > 2.0))
    idx = np.clip(np.round(tone), 0, 6).astype(int)
    for _ in range(2):                                                                                              # no pixel alone in its tone
        for y in range(1, H - 1):
            for x in range(1, W - 1):
                if not on[y, x]: continue
                near = [(idx[y + a, x + b]) for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)) if on[y + a, x + b] and best[y + a, x + b] == best[y, x]]
                if len(near) >= 3 and idx[y, x] not in near: idx[y, x] = max(set(near), key=near.count)
    return {(y - FOOT, x - MID): tuple(int(c) for c in dress[names[best[y, x]]][idx[y, x]]) for y, x in np.argwhere(on)}


def turned(made, yaw):
    """A beast that looks a way, its parts where their motion has them; from the side without the legs on the far side, which its body hides but for a knee that would come and go over its back."""
    s, dress = made; A = turn(yaw=yaw); s.turned = T = Frame((0, 0, 0), A); moved(s); keep = [n for n, r in enumerate(s.rounds) if not (yaw == 90 and s.far.get(int(r[1]), 0) > 0 or yaw == 270 and s.far.get(int(r[1]), 0) < 0)]; s.rounds, s.what = [s.rounds[n] for n in keep], [s.what[n] for n in keep]
    for r in s.rounds:                                                                                              # the whole of it turned: middles and axes
        kind = int(r[0])
        if kind == S.LIMB: r[4:7] = T(r[4:7]); r[8:11] = T(r[8:11])
        elif kind == S.BENT: r[4:7] = T(r[4:7]); r[8:11] = T(r[8:11]); r[12:15] = T(r[12:15])
        else: r[4:7] = T(r[4:7]); M = r[7:16].reshape(3, 3).copy(); r[7:16] = (M @ A.T).ravel()
    return s, dress


def seen(made, yaw=0, rest=None):
    """A beast as the game sees it when it looks a way (0 south, 90 east, 180 north, 270 west): {(row, column): colour}, its fangs and eyes set by hand, and which of its pixels shine. `rest`: the same one as it stands, if this is a step of its walk."""
    s, dress = turned(made, yaw); T = s.turned; way = {0: "south", 90: "east", 180: "north", 270: "west"}[int(yaw) % 360]; still = None
    if rest is not None: q, _ = turned(rest, yaw); G = fields(q); still = (G, lights(q, G))
    F = fields(s); im = cut(s, dress, F, lights(s, F, still)); shine = {}
    # its jaws, and its eyes over them
    if way != "north" and s.jaws[0]:
        kind, up, fwd, at = s.jaws; r, c = S.place(T(at)); front, side = JAWS[kind]; rows = (front if way == "south" else side)[1 if up > 0.45 else 2 if fwd > 0.45 else 0]
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch == ".": continue
                col = i - len(row) // 2 if way == "south" else c + (i if way == "east" else -i); q = MAW if ch == "r" else dress["fang"][TONES[ch]]; im[(r + j - (len(rows) // 2 if way != "south" and up > 0.45 else 0), col)] = tuple(int(v) for v in q)
                if ch in "lw" and dress["fang"] is EMBERS: shine[(r + j - (len(rows) // 2 if way != "south" and up > 0.45 else 0), col)] = tuple(int(v) for v in q)
    for p in s.eyes:
        if way == "north" or (way == "east" and p[0] < 0) or (way == "west" and p[0] > 0): continue
        r, c = S.place(T(p)); wide = 2 if way == "south" else 1; out = -1 if wide == 2 and p[0] < 0 else 0
        for dr in (0, 1):
            for dc in range(wide): q = tuple(int(v) for v in EYE[3 if (dr, dc) == (0, 0) else 2 if dr == 0 else 1]); im[(r + dr, c + out + dc)] = shine[(r + dr, c + out + dc)] = q
    if dress["fang"] is EMBERS:
        hot = {tuple(int(v) for v in q) for q in np.concatenate([CINDERS[:3], LAVA[2:]])}; glows = {p for p, q in im.items() if tuple(int(v) for v in q[:3]) in hot}
        for (r, c), q in list(im.items()):
            if (r, c) in glows or (r, c) in shine: continue
            near = sum((r + a, c + b) in glows for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)))
            if near: k = min(1.0, 0.55 + 0.25 * near); im[(r, c)] = tuple(int(min(255, v + k * w)) for v, w in zip(q, (46, 13, -2)))
    return rimmed(im), shine


LEAST = 42.0                                                                                                       # no edge of anything in the game is darker (the art lab's rule: nothing has an outline)


def rimmed(im):
    """The same with its edge no darker than that: a dark pixel at the rim is brought up to it in its own colour, so that black stone stands off the dark without a line round it. What lies inside keeps its depth."""
    out = dict(im)
    for (r, c), q in im.items():
        light = 0.299 * q[0] + 0.587 * q[1] + 0.114 * q[2]
        if light < LEAST and any((r + a, c + b) not in im for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))): by = LEAST / max(light, 8.0); out[(r, c)] = tuple(int(min(255, round(v * by))) for v in q[:3])
    return out


def picture(im, big=1, back=(0, 0, 0, 0)):
    from PIL import Image
    w, h, foot, mid = CANVAS; o = Image.new("RGBA", (w, h), back)
    for (r, c), q in im.items():
        if 0 <= r + foot < h and 0 <= c + mid < w: o.putpixel((c + mid, r + foot), (*q[:3], 255))
    return o.resize((w * big, h * big), Image.NEAREST)


# ------------------------------------------------------------------------------------------------------------ shown among the game's own things

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); STAGES = os.path.join(ROOT, "build", "shots", "stages"); RISE = 8
MADE = [beetle, boulder, plated, horned, oreback]; NAMES = ("beetle", "walking stone", "plated", "horned", "oreback"); _kept = {}


def pose(which, what, burnt=False):
    """One of them doing something: "stand", "breath", 0 to 5 a step of its walk, -1 to 1 rearing up to biting (a float), "stone" and "looks" for the walking stone, ("low", 0 to 5) for the horned one as it charges. And the same one standing, for what is a motion of that."""
    kin = lambda m: cinder(m) if burnt else m; rest = None
    if what == "stand": m = MADE[which](None, 0.0)
    elif what in ("stone", "looks") and not isinstance(what, float): m = (oreback if which == 4 else boulder)(None, 0.0, 1.0 if what == "stone" else 0.5)
    elif isinstance(what, tuple): m, rest = horned(what[1], 0.3, 1.0), horned(None, 0.3, 1.0)
    elif isinstance(what, float): m = MADE[which](None, what)
    else: m, rest = MADE[which](what, 0.0), MADE[which](None, 0.0)
    return kin(m), None if rest is None else kin(rest)


def looked(which, yaw=0, what="stand", burnt=False):
    """A beast as pixels, kept once it has been looked at: (colour, whether anything is there, whether it shines), its foot in the middle."""
    key = (which, int(yaw) % 360, what, burnt)
    if key not in _kept:
        m, rest = pose(which, what, burnt); im, shine = seen(m, key[1], rest); w, h, foot, mid = CANVAS; rgb, on, lit = np.zeros((h, w, 3)), np.zeros((h, w), bool), np.zeros((h, w), bool); hot = {tuple(int(v) for v in q) for q in (np.concatenate([CINDERS[:3], LAVA[1:]]) if burnt else CAP)}
        for (r, c), q in im.items():
            if 0 <= r + foot < h and 0 <= c + mid < w: rgb[r + foot, c + mid] = q[:3]; on[r + foot, c + mid] = True; lit[r + foot, c + mid] = (r, c) in shine or tuple(int(v) for v in q[:3]) in hot
        _kept[key] = rgb, on, lit
    return _kept[key]


class Scene:
    """A piece of a Mossdeep cave, a pixel to a pixel of the game: its ground, what stands on it and whoever walks there, in order from north to south, and light on it all."""
    def __init__(s, x0, y0, w, h, cave="mossdeep", ground=None):
        from PIL import Image
        import glob
        if ground is not None: s.x0, s.y0, s.w, s.h, s.ground, s.still, s.lamps = x0, y0, w, h, ground, [], []; return
        STAGE = os.path.join(STAGES, cave); g = np.asarray(Image.open(os.path.join(STAGE, "ground.png")).convert("RGB"), float); s.x0, s.y0, s.w, s.h = x0, y0, w, h; s.ground = g[y0 + RISE:y0 + RISE + h, x0:x0 + w].copy(); s.still, s.lamps = [], []
        for path in glob.glob(os.path.join(STAGE, "thing-*.png")):
            n, x, y, ox, oy = os.path.basename(path)[6:-4].split("."); a = np.asarray(Image.open(path).convert("RGBA")).astype(float); glow = os.path.join(STAGE, "glow-%s.%s.%s.%s.%s.png" % (n, x, y, ox, oy)); lit = np.asarray(Image.open(glow).convert("RGBA"))[..., 3] > 0 if os.path.exists(glow) else np.zeros(a.shape[:2], bool)
            px, py = int(x) * 16 + 8, (int(y) + 1) * 16; s.still.append((py, px - int(ox), py - int(oy), a[..., :3], a[..., 3] > 0, lit))
            if lit.any(): s.lamps.append((px, py - 6, 46.0, (0.10, 0.42, 0.40)))
    def drawn(s, movers, lamps=(), dark=(0.40, 0.44, 0.50), full=1.0):
        """`movers`: (x, y of its foot in the scene, (colour, on, lit) or a picture with its foot told, how broad its shadow is). Lamps: (x, y, how far, colour)."""
        out = s.ground.copy(); yy, xx = np.mgrid[0:s.h, 0:s.w]; every = [(py, l, u, rgb, on, lit, 0, 0) for py, l, u, rgb, on, lit in s.still]
        for x, y, (rgb, on, lit), foot, mid, wide in movers:
            m = ((xx + s.x0 - x) / (wide / 2)) ** 2 + ((yy + s.y0 - y + 0.5) / (wide * 0.21)) ** 2 < 1; out[m] *= (0.62, 0.60, 0.70); every.append((y, int(round(x)) - mid, int(round(y)) - foot, rgb, on, lit, 0, 0))
        light = np.ones((s.h, s.w, 3)) * np.asarray(dark)
        for x, y, far, c in [*s.lamps, *lamps]: d = np.clip(1 - np.hypot(xx + s.x0 - x, (yy + s.y0 - y) * 1.15) / far, 0, 1); light += (d * d * (3 - 2 * d))[..., None] * np.asarray(c)
        shining = np.zeros((s.h, s.w), bool)
        for py, l, u, rgb, on, lit, _, _ in sorted(every, key=lambda q: q[0]):
            r, c = np.nonzero(on); rr, cc = r + u - s.y0, c + l - s.x0; ok = (rr >= 0) & (rr < s.h) & (cc >= 0) & (cc < s.w); out[rr[ok], cc[ok]] = rgb[r[ok], c[ok]]; shining[rr[ok], cc[ok]] = lit[r[ok], c[ok]]
            # a thing is lit whole, by the light at its foot
            if len(r): fy, fx = min(s.h - 1, max(0, int(py) - s.y0)), min(s.w - 1, max(0, int(l + on.shape[1] / 2) - s.x0)); light[rr[ok], cc[ok]] = light[fy, fx]
        light = np.minimum(light, 1.12) * full; light[shining] = np.maximum(light[shining], 1.0); return np.clip(out * light, 0, 255).astype(np.uint8)


    def filmed(s, big, movers, lamps=(), dark=(0.40, 0.44, 0.50)):
        """As drawn, but as large as the window shows it: what moves lies on a whole pixel of the window, which is much finer than one of the art (View.MoverX)."""
        yy, xx = np.mgrid[0:s.h, 0:s.w]; light = np.ones((s.h, s.w, 3), np.float32) * np.asarray(dark, np.float32)
        for x, y, far, c in [*s.lamps, *lamps]: d = np.clip(1 - np.hypot(xx + s.x0 - x, (yy + s.y0 - y) * 1.15) / far, 0, 1); light += (d * d * (3 - 2 * d))[..., None].astype(np.float32) * np.asarray(c, np.float32)
        light = np.minimum(light, 1.12); out = np.clip(s.ground * light, 0, 255).astype(np.uint8).repeat(big, 0).repeat(big, 1)
        def laid(sprite, l, u, bright):
            rgb, on, lit = sprite; H, W = on.shape; r0, c0, r1, c1 = max(0, u), max(0, l), min(s.h * big, u + H * big), min(s.w * big, l + W * big)
            if r1 <= r0 or c1 <= c0: return
            col = np.where(lit[..., None], np.maximum(rgb * bright, rgb), rgb * bright) if bright is not None else rgb; col = np.clip(col, 0, 255).astype(np.uint8); ri, ci = (np.arange(r0, r1) - u) // big, (np.arange(c0, c1) - l) // big; m = on[ri][:, ci]; piece = out[r0:r1, c0:c1]; piece[m] = col[ri][:, ci][m]
        def lightat(x, y): return light[min(s.h - 1, max(0, int(y) - s.y0)), min(s.w - 1, max(0, int(x) - s.x0))]
        for x, y, _, _, _, wide in movers:
            a, b = wide / 2, wide * 0.21; yy2, xx2 = np.mgrid[-int(b) - 1:int(b) + 2, -int(a) - 1:int(a) + 2]; m = ((xx2 + 0.5) / a) ** 2 + ((yy2 + 0.5) / b) ** 2 < 1; m = m.repeat(big, 0).repeat(big, 1); l, u = int(round((x - s.x0) * big)) - (int(a) + 1) * big, int(round((y - s.y0) * big)) - (int(b) + 1) * big; r0, c0, r1, c1 = max(0, u), max(0, l), min(out.shape[0], u + m.shape[0]), min(out.shape[1], l + m.shape[1])
            if r1 > r0 and c1 > c0: piece = out[r0:r1, c0:c1]; k = m[r0 - u:r1 - u, c0 - l:c1 - l]; piece[k] = (piece[k] * np.array((0.62, 0.60, 0.70))).astype(np.uint8)
        every = [(py, 0, (rgb, on, lit), (l - s.x0) * big, (u - s.y0) * big, lightat(l + on.shape[1] / 2, py - 1)) for py, l, u, rgb, on, lit in s.still] + [(y, 1, q, int(round((x - s.x0) * big)) - mid * big, int(round((y - s.y0) * big)) - foot * big, lightat(x, y)) for x, y, q, foot, mid, _ in movers]
        for _, _, q, l, u, bright in sorted(every, key=lambda e: (e[0], e[1])): laid(q, l, u, bright)
        return out


def ash(w, h, top=18):
    """The floor of the cinderways and the rock behind it, as broad as is wanted, from the small room the game paints of them (StageShots)."""
    from PIL import Image
    a = np.asarray(Image.open(os.path.join(STAGES, "cinderways.png")).convert("RGB"), float)[top:top + h]; return np.concatenate([a[:, 18:110], a[:, 20:110]], 1)[:, :w]


def sprite(x, y, name, wide):
    """A thing of the game's own, from build/shots/sprites or build/shots/creatures: `name` is the start of its file's name."""
    from PIL import Image
    import glob
    path = sorted(glob.glob(os.path.join(ROOT, "build", "shots", name + ".*.png")))[0]; ox, oy = (int(q) for q in os.path.basename(path)[:-4].split(".")[1:3]); a = np.asarray(Image.open(path).convert("RGBA")).astype(float); return x, y, (a[..., :3], a[..., 3] > 0, np.zeros(a.shape[:2], bool)), oy, ox, wide


# ------------------------------------------------------------------------------------------------------------ a film of them all

FPS = 60; YAW = dict(E=90, S=0, W=270, N=180); PACE = (44.0, 32.0, 54.0, 40.0)                           # how fast each of them goes, in pixels a second


def stride(which): return WAY if which != 2 else 17.0


def played(which, burnt, plan, x, y):
    """What one does, frame by frame: `plan` is letters of the ways it walks with how far, `!` where it rears up and bites the way it looks, `.` with how long it stands, `s` with how long it lies there as a stone and then gets up, `c` with how far it charges. Gives (x, y, what it is seen doing)."""
    way, gone, t = "E", 0.0, 0; frames = lambda q: int(round(q * FPS))
    for what, much in plan:
        if what in YAW:
            way = what; n = frames(much / PACE[which]); dx, dy = dict(E=(1, 0), W=(-1, 0), S=(0, 1), N=(0, -1))[what]
            for i in range(n): x += dx * much / n; y += dy * much / n; gone += much / n; yield x, y, (which, YAW[way], int(gone / stride(which) * POSES) % POSES, burnt)
        elif what == ".":
            for i in range(frames(much)): yield x, y, (which, YAW[way], "breath" if i % 90 > 44 else "stand", burnt)
        elif what == "s":
            for i in range(frames(much)): yield x, y, (which, YAW[way], "stone", burnt)
            for i in range(frames(0.4)): yield x, y, (which, YAW[way], "looks", burnt)
        elif what == "c":
            dx, dy = dict(E=(1, 0), W=(-1, 0), S=(0, 1), N=(0, -1))[way]
            for i in range(frames(0.65)): yield x + 0.4 * math.sin(i * 0.9), y, (which, YAW[way], ("low", 0), burnt)
            n = frames(much / 175.0)
            for i in range(n): x += dx * much / n; y += dy * much / n; gone += much / n; yield x, y, (which, YAW[way], ("low", int(gone / 30.0 * POSES) % POSES), burnt)
        else:
            for bite, n in ((-0.5, 4), (-1.0, 26), (0.5, 2), (1.0, 10), (0.5, 4), ("stand", 8)):
                for i in range(n): yield x, y, (which, YAW[way], bite, burnt)


def film(path, still=False):
    import subprocess
    from PIL import Image, ImageDraw, ImageFont
    W, H = 1080, 1242; near = (9, 120, 68, [Scene(84, 52, 120, 68, "mossdeep"), Scene(0, 0, 120, 68, ground=ash(120, 68, 30))]); wide = (6, 180, 102, [Scene(60, 42, 180, 102, "mossdeep"), Scene(0, 0, 180, 102, ground=ash(180, 102))]); font = ImageFont.truetype(os.path.join(ROOT, "assets", "fonts", FONT), 48); small = ImageFont.truetype(os.path.join(ROOT, "assets", "fonts", FONT), 32)
    out = subprocess.Popen(["ffmpeg", "-y", "-loglevel", "error", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", "%dx%d" % (W, H), "-r", str(FPS), "-i", "-", "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "19", "-preset", "medium", "-movflags", "+faststart", path], stdin=subprocess.PIPE); clock = 0
    def put(rows, words, view=near):
        """`rows`: for each cave who is in it: (x, y, key) and pictures of the game's; `words`: (text, x, y, font) in pixels of the film."""
        nonlocal clock
        big, w, h, caves = view; clock += 1; t = clock / FPS; halves = []
        for cave, (beasts, others) in zip(caves, rows):
            lamps = [(cave.x0 + w * 0.60, cave.y0 + h * 0.66, 130, (0.36, 0.29, 0.20))]; movers = []
            for x, y, key in beasts:
                which, yaw, what, burnt = key; rgb, on, lit = looked(which, yaw, what, burnt); beat = 0.5 + 0.5 * math.sin(2.4 * t + which * 1.3 + 0.8 * math.sin(5.1 * t))
                if burnt: rgb = np.where(lit[..., None], np.clip(rgb * (0.80 + 0.28 * beat), 0, 255), rgb); lamps.append((cave.x0 + x, cave.y0 + y - 4, 30 + 4 * beat, (0.34, 0.15, 0.04)))
                elif which == 1: lamps.append((cave.x0 + x, cave.y0 + y - 8, 32, (0.03, 0.20, 0.19)))
                movers.append((cave.x0 + x, cave.y0 + y, (rgb, on, lit), CANVAS[2], CANVAS[3], (21, 20, 20, 22)[which]))
            for x, y, name, wide in others: movers.append(sprite(cave.x0 + x, cave.y0 + y, name, wide))
            halves.append(cave.filmed(big, movers, lamps, dark=(0.70, 0.71, 0.72)))
        o = np.concatenate([halves[0], np.full((2 * big, w * big, 3), 14, np.uint8), halves[1]]); im = Image.new("RGB", (W, H), (14, 14, 14)); im.paste(Image.fromarray(o), (0, (H - len(o)) // 2)); d = ImageDraw.Draw(im)
        for text, x, y, f in words: d.text((x + 3, y + 3), text, font=f, fill=(16, 12, 20)); d.text((x, y), text, font=f, fill=(250, 240, 222))
        out.stdin.write(im.tobytes()); return im
    if still: put([([(24, 62, (0, 90, 1, b)), (62, 62, (1, 0, -1.0, b))], [(100, 62, "sprites/explorer-West-0", 15)]) for b in (False, True)], []).save(path[:-4] + ".png"); out.stdin.close(); out.wait(); return None
    walk = [("E", 56), ("!", 0), (".", 0.2), ("S", 8), ("!", 0), (".", 0.2), ("W", 44), ("N", 22), ("S", 17), ("W", 12), (".", 0.3)]; stone = [("s", 1.0), *walk]; horned_ = [("E", 56), ("!", 0), (".", 0.2), ("S", 8), ("!", 0), (".", 0.2), ("W", 44), ("N", 22), ("S", 17), ("W", 12), (".", 0.3), ("E", 4), ("c", 62), (".", 0.9)]
    for n in range(4):
        plan = (walk, stone, walk, horned_)[n]
        for (a, b) in zip(played(n, False, plan, 20, 50), played(n, True, plan, 20, 50)): put([([a], [(101, 54, "sprites/explorer-West-0", 15)] if n < 3 else []), ([b], [(101, 54, "sprites/explorer-West-0", 15)] if n < 3 else [])], [("%d  %s" % (n + 1, NAMES[n].capitalize()), 36, 26, font), ("Mossback", 36, 84, small), ("Cinderback", 36, 70 * 9 + 26, small)])
    # and all of them: they come in one after another, turn to us, rear up once and stand
    begins = [int(round(sum(42 / PACE[k] for k in range(n + 1, 4)) * FPS)) for n in range(4)]; plans = [[("E", 47 + 42 * n)] for n in range(4)]; lines = [[list(played(n, burnt, plans[n], -20, 84)) for n in range(4)] for burnt in (False, True)]; end = max(len(lines[0][n]) + begins[n] for n in range(4)); tail = list(played(0, False, [("!", 0)], 0, 0))
    for i in range(end + 250):
        rows = []
        for burnt in (0, 1):
            who = []
            for n in range(4):
                j = i - begins[n]
                if j < 0: continue
                x, y, key = lines[burnt][n][min(j, len(lines[burnt][n]) - 1)]
                if i >= end + 16: k = i - end - 16 - 48; key = (n, 0, tail[k][2][2] if 0 <= k < len(tail) else "breath" if (i + 13 * n) % 90 > 44 else "stand", bool(burnt))
                elif j >= len(lines[burnt][n]): key = (n, 90, "stand", bool(burnt))
                who.append((x, y, key))
            rows.append((who, []))
        words = [("%d" % (n + 1), int((lines[0][n][-1][0] - 2) * 6), 42 * 6, font) for n in range(4)] if i >= end + 16 else []; last = put(rows, words, wide)
    out.stdin.close(); out.wait(); return last


def sheet(path, big=5):
    """All of them side by side: from before, from the side, from behind, and rearing up; on the left the mossback, on the right the cinderback."""
    from PIL import Image, ImageDraw, ImageFont
    cw, ch, w = 27, 36, 216; h = ch * 4 + 8; left = Scene(0, 0, w // 2, h, ground=Scene(150, 150, w // 2, h, "mossdeep").ground); floor = ash(w // 2, 102)[34:]; right = Scene(0, 0, w // 2, h, ground=np.concatenate([floor, floor[::-1], floor])[:h]); font = ImageFont.truetype(os.path.join(ROOT, "assets", "fonts", FONT), 40); halves = []
    for scene, burnt in ((left, False), (right, True)):
        movers, lamps = [], [(w * 0.25, h * 0.5, 170, (0.16, 0.13, 0.09))]
        for n in range(4):
            for k, (yaw, what) in enumerate(((0, "stand"), (90, "stand"), (180, "stand"), (0, -1.0))):
                x, y = cw * k + cw / 2 + 0.5, ch * n + 31; movers.append((x, y, looked(n, yaw, what, burnt), CANVAS[2], CANVAS[3], (21, 20, 20, 22)[n]))
                if burnt: lamps.append((x, y - 4, 24, (0.14, 0.06, 0.02)))
        halves.append(scene.drawn(movers, lamps, dark=(0.86, 0.86, 0.86)))
    o = Image.fromarray(np.concatenate(halves, 1).repeat(big, 0).repeat(big, 1)); d = ImageDraw.Draw(o)
    for n in range(4): d.text((9, ch * n * big + 7), str(n + 1), font=font, fill=(16, 12, 20)); d.text((6, ch * n * big + 4), str(n + 1), font=font, fill=(250, 240, 222))
    o.save(path)


FONT = sorted(f for f in os.listdir(os.path.join(ROOT, "assets", "fonts")) if f.lower().endswith((".ttf", ".otf")))[0]


if __name__ == "__main__":
    from PIL import Image
    if len(sys.argv) > 2 and sys.argv[2] == "sheet": sheet(sys.argv[1]); sys.exit()
    if len(sys.argv) > 2 and sys.argv[2] == "film": last = film(sys.argv[1], still=len(sys.argv) > 3); last and last.save(sys.argv[1][:-4] + ".png"); sys.exit()
    out = sys.argv[1] if len(sys.argv) > 1 else "/tmp/probe/mb"; which = [int(q) - 1 for q in sys.argv[2].split(",")] if len(sys.argv) > 2 else range(4); what = sys.argv[3] if len(sys.argv) > 3 else "sides"; big = int(sys.argv[4]) if len(sys.argv) > 4 else 7; box = (6 * big, 4 * big, 42 * big, 44 * big)
    SHOWN = dict(sides=[(y, "stand") for y in (0, 90, 180, 270)], walk=[(90, "stand"), *((90, k) for k in range(POSES))], front=[(0, "stand"), *((0, k) for k in range(POSES))], back=[(180, "stand"), *((180, k) for k in range(POSES))], bite=[(0, "stand"), (0, "breath"), (0, -1.0), (0, 1.0), (90, -1.0), (90, 1.0)])[what.split("-")[0]]
    o = Image.new("RGB", ((box[2] - box[0]) * len(SHOWN), (box[3] - box[1]) * len(which)), (40, 62, 44))
    for n, m in enumerate(which):
        for k, (yaw, q) in enumerate(SHOWN): a, r = pose(m, q, what.endswith("-cinder")); p = picture(seen(a, yaw, r)[0], big).crop(box); o.paste(p, (k * p.width, n * p.height), p)
    o.save(os.path.join(out, "look.png"))
