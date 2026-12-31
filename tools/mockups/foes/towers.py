# What stands in a goblin camp beside the huts: their lookout tower, the rack for fish, what they took, the skull on a stake, the witch's fire in an iron basket. Made with the kit of the palisade and the tents: thick logs with cut points, rope, hides over a pole, all seen from high up, so that one looks down on the floor up there and on whoever stands on it.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import numpy as np
from beds import GOLD, Thing, ball, box, rod
from block import ramp
from tents import CREAM, HIDE, MADDER, ROPE, EARTH, dusk, shell, skull, stones, folds
from palisade import LOG, OLD, POINT, stake, rail, tie
from newplaces import BONE
import stoves
GREENL = ramp("#0c5a3c", "#148a58", "#28b874", "#5ce49a", "#a4f8c4", "#dcfff0", "#ffffff"); BOARD = ramp("#2a1c1a", "#46302a", "#6a4a36", "#8f6a48", "#b48c5e", "#d6b27e", "#f2dcb0"); IRONT = ramp("#1e1e2a", "#32343f", "#4c5059", "#6d737b", "#939a9e", "#bcc2c0", "#e6e8e0"); EMBR = ramp("#6e1c16", "#b03018", "#e4561c", "#fb8a2c", "#ffc050", "#ffe890", "#fff8d8"); WICK = ramp("#3a2416", "#5e3e22", "#8a6232", "#b48a48", "#d8b268", "#f0d494", "#fff2cc")


def dic(s, lit=()):
    """A sheet as the pages want it: {(row over the ground, column from the middle): colour}, and what shines."""
    im = {(int(y) - s.oy, int(x) - s.ox): tuple(int(v) for v in s.rgb[y, x]) for y, x in zip(*np.nonzero(s.on))}; return im, {k: im[k] for k in im if im[k] in lit}
def near(s): return {(int(y) - s.oy, int(x) - s.ox): float(s.near[y, x]) for y, x in zip(*np.nonzero(s.on))}


def post(v, a, b, r=2.4, k=0, cut=True):
    """A log from one place to another, bark on it, its upper end cut flat and pale."""
    a, b = np.array(a, float), np.array(b, float); L = np.linalg.norm(b - a); u = (b - a) / L; t = lambda x, y, z: (x - a[0]) * u[0] + (y - a[1]) * u[1] + (z - a[2]) * u[2]
    v.add(lambda x, y, z: np.maximum(rod(x, y, z, a, b, r), t(x, y, z) - L), LOG, lambda x, y, z, n: np.where((t(x, y, z) > L - .7) & (n[..., 2] > .5), 3.0, .3 + .6 * (np.mod(z * .13 + k * .37, 1) < .14) - .7 * (np.abs(np.mod((x - a[0]) + k * .7, 2.3) - 1.15) < .26) * (n[..., 2] < .5) - .6 * (z < 1.4)))


class Turned(Thing):
    """A thing turned a little about its own middle, so that one sees round it; and pressed a little out of true, as whatever goblins build is."""
    def __init__(v, yaw=0.0, mid=(0.0, -13.0), lean=(0.0, 0.0)): super().__init__(); a = math.radians(yaw); v.c, v.s, v.mid, v.lean_ = math.cos(a), math.sin(a), mid, lean
    def back(v, x, y, z): x, y = x - v.mid[0] - v.lean_[0] * z, y - v.mid[1] - v.lean_[1] * z; return x * v.c + y * v.s, -x * v.s + y * v.c + v.mid[1], z
    def add(v, f, tones, dress=None):
        def g(x, y, z): return f(*v.back(x, y, z))
        def h(x, y, z, n): m = np.stack([n[..., 0] * v.c + n[..., 1] * v.s, -n[..., 0] * v.s + n[..., 1] * v.c, n[..., 2]], -1); return dress(*v.back(x, y, z), m)
        return super().add(g, tones, h if dress else None)
    def at(v, x, y, z): """Where a place of its own is in the world."""; y = y - v.mid[1]; return x * v.c - y * v.s + v.mid[0] + v.lean_[0] * z, x * v.s + y * v.c + v.mid[1] + v.lean_[1] * z, z


def pointed(v, x0, y0, z0, long, r=1.9, k=0, lean=(0.0, 0.0), tip=4.6):
    """A stake with its point cut, from wherever it stands."""
    top = z0 + long
    def f(x, y, z): q = (z - z0) / long; d = np.hypot(x - x0 - lean[0] * q, (y - y0 - lean[1] * q) * 1.1); wide = np.where(z > top - tip, r * np.clip((top - z) / tip, 0, 1) ** .8, r); return np.maximum(d - wide, np.maximum(z0 - z, z - top)) * .84
    v.add(lambda x, y, z: np.maximum(f(x, y, z), z - top + tip), OLD if k % 5 == 3 else LOG, lambda x, y, z, n: .7 - .6 * (np.abs(np.mod(x - x0 + k * .7, 2.0) - 1.0) < .24) - .7 * (z < z0 + 1.2)); v.add(lambda x, y, z: np.maximum(f(x, y, z), top - tip - z), POINT, lambda x, y, z, n: .2)


def beast(v, x0, y0, z0, k=1.0):
    """The skull of something large with horns, nailed up where all can see it: broad at the brow, blunt at the nose, its horns out, down a little and up."""
    v.add(lambda x, y, z: np.sqrt(((x - x0) / 1.14) ** 2 + ((y - y0) / .8) ** 2 + ((z - z0) / .92) ** 2) - 4.3 * k, BONE, lambda x, y, z, n: np.where((((np.abs(x - x0) - 2.75 * k) / 1.15) ** 2 + ((z - z0 + 1.0 * k) / 1.15) ** 2 < (1.3 * k) ** 2) & (y > y0), -5.5, .9 + .5 * (z < z0 - 1.5)))
    half = lambda z: k * (2.7 - .7 * np.clip((z0 - 1.5 * k - z) / (3.0 * k), 0, 1) + .55 * np.clip((z0 - 5.0 * k - z) / (1.2 * k), 0, 1))
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(x - x0) - half(z), np.abs(y - y0 - 1.4 * k) - 2.4 * k), np.maximum(z - z0 + 1.0 * k, z0 - 7.0 * k - z)) * .8, BONE, lambda x, y, z, n: 1.3 - 5.0 * ((np.abs(np.abs(x - x0) - 1.2 * k) < .6 * k) & (z < z0 - 5.2 * k) & (z > z0 - 6.4 * k)) - .7 * (x > x0 + 1.0 * k))
    for e in (-1, 1):
        T = np.linspace(0, 1, 8); P = [(x0 + e * k * (3.2 + 8.6 * math.sin(t * 1.75)), y0 + 1.2 * t, z0 + k * (1.6 - 2.4 * math.sin(min(1, t * 1.6) * math.pi) * .7 + 9.4 * max(0, t - .32) ** 1.25 / .62)) for t in T]
        for i, (a, b) in enumerate(zip(P, P[1:])): r = (2.0 - 1.45 * (i / 6) ** 1.2) * k; v.add(lambda x, y, z, a=a, b=b, r=r: rod(x, y, z, a, b, r), WICK, lambda x, y, z, n, i=i: -.5 + .24 * i - .8 * (i < 4) * (np.mod(i, 2) == 1) * 0)


FLOOR = 19.0; HW, DEEP_ = 14.0, 20.0; Y0 = -3.6; Y1 = Y0 - DEEP_
SHADE = ramp("#17121a", "#1e1820", "#261e26", "#30262c", "#3a2e34", "#46383c", "#544446")
PATCHC = ramp("#3c1c18", "#602a22", "#883e2e", "#ae5a40", "#cf8058", "#eaae82", "#fbdcb8"); SKIN_ = ramp("#3a2c2a", "#5a463e", "#806656", "#a88a72", "#ccb092", "#e8d2b2", "#fbf0da")
def tower(burns=True, top='beast', den=True):
    """
    Seen straight on, as everything built is, and nothing on it true: one looks down on a floor of boards that do not match, one of them broken off; dark under it on the one side, where the ladder goes up, and a patched hide hung over the other, so that somebody can sleep there; stakes behind, and between two tall crooked logs the skull of something large.
    """
    v = Turned(0.0, (0.0, 0.0), (.0, 0.0)); y0, y1 = Y0, Y1; TALL = 41.0; low = lambda x: -.055 * x                          # it has sunk a little on the one side
    v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(y - y1 + 1.0) - .8, np.abs(x) - HW), np.maximum(-z, z - FLOOR)), SHADE, lambda x, y, z, n: .4 + folds(x / 7.0, .8)); v.add(lambda x, y, z: box(x, y, z, -HW, HW, y1, y0 - .5, -.5, .25, .2), SHADE, lambda x, y, z, n: 0 * x - .6)
    for i, (a, b, r) in enumerate((((-HW + .2, y1, 0), (-HW - 3.4, y1, TALL), 2.6), ((HW + 2.2, y1, 0), (HW + .6, y1, TALL - 4.0), 2.8), ((-HW - 2.6, y0, 0), (-HW + .2, y0, FLOOR), 3.0), ((HW + 2.2, y0, 0), (HW + .2, y0, FLOOR - 1), 3.0))): post(v, a, b, r, i)
    v.add(lambda x, y, z: rod(x, y, z, (-HW - 1.6, y0 + 2.4, 3.0), (1.0, y0 + 1.8, FLOOR - 2.4), 1.3), LOG, lambda x, y, z, n: .9)
    # the floor: a stout beam before, and boards that are each their own
    v.add(lambda x, y_, z: np.maximum(np.hypot(y_ - y0 - 1.0, z - FLOOR + 1.7 - low(x)) - 2.0, np.abs(x + .6) - HW - 5.4), LOG, lambda x, y_, z, n: np.where(np.abs(n[..., 0]) > .7, 2.8, 1.1 - .7 * (np.abs(np.mod(x + 41, 13.0) - 1) < .5)))
    N = 5; w = (DEEP_ + 3.6) / N; B = ((-2.2, -7.4, .3, .0), (1.2, 1.4, -.45, .5), (-.8, 2.6, .35, .0), (1.6, -.6, -.3, .6), (-1.6, .8, .1, .1))
    for i in range(N):
        yb = y0 + 2.4 - i * w; l, r, t, up = B[i]; jag = (lambda x, y, r=r: 1.2 * np.sin(y * 2.1 + 1)) if i == 0 else (lambda x, y: 0 * x)
        v.add(lambda x, y, z, yb=yb, l=l, r=r, up=up, jag=jag: box(x + jag(x, y) * (x > 0), y, z - low(x) - up, -HW - 3.0 + l, HW + 3.0 + r, yb - w + .75, yb, FLOOR, FLOOR + 1.8, .25), BOARD, lambda x, y, z, n, t=t, i=i: t + .1 - .9 * (np.abs(x - (-9.0, 8.0, 1.0, -9.0, 5.0)[i]) < .4) * (n[..., 2] > .5) + 1.0 * ((np.abs(np.abs(x) - HW - .4) < .55) & (n[..., 2] > .5)) - .9 * (n[..., 2] < .4))
    for i, x in enumerate((-10.8, -5.6, -.2, 5.2, 10.6)): pointed(v, x, y1 - .6, FLOOR - 1.0, (11.2, 14.6, 12.2, 15.4, 11.6)[i], 2.35, i + 1, ((i % 2) * 1.4 - .7, 0))
    v.add(lambda x, y, z: rod(x, y, z, (-HW - 2.0, y1 + 2.0, FLOOR + 7.4), (HW + 1.6, y1 + 2.0, FLOOR + 5.4), 1.05), LOG, lambda x, y, z, n: 1.5)
    # the sides: a rail with a hide thrown over it, and stakes
    e = 1; v.add(lambda x, y, z: rod(x, y, z, (HW + 1.4, y0 + 1.0, FLOOR + 4.6), (HW + 1.4, y1, FLOOR + 6.0), 1.1), LOG, lambda x, y, z, n: .9)
    pointed(v, HW + .8, y0 + .6, FLOOR - 1.5, 9.6, 2.2, 1, (.8, 0)); pointed(v, -HW - .4, y0 + .6, FLOOR, 8.2, 2.2, 2, (-1.0, 0)); [pointed(v, -HW - 1.0 - .3 * k, y0 - 5.6 - 5.4 * k, FLOOR - 1.0, (10.4, 8.8)[k], 2.2, 4 + k, (-1.0, 0)) for k in range(2)]
    if den:                                                                                                                    # a hide over the half of what is under it, sewn of three
        X0, X1 = .2, HW + 2.4; fall = lambda x, z: y0 + 2.6 + .8 * np.sin(x * 1.05 + .6) * np.clip((FLOOR - z) / 9, .15, 1) + 1.6 * np.clip(1 - z / 10, 0, 1) ** 1.6
        v.more = [PATCHC, HIDE, CREAM]; edge = lambda z: X0 + 3.6 * np.clip(1 - z / (FLOOR - 4), 0, 1) ** 1.3
        def dress(x, y, z, n): other = (x > 9.0 + .4 * np.sin(z)) & (z < 11.6); seam = (np.abs(x - 9.0) < .5) & (z < 11.6) | (np.abs(z - 11.6) < .5) & (x > 9.0); hem = (x < edge(z) + 1.2); return .5 + .85 * np.cos(x * 1.05 + .2) * np.clip((FLOOR - z) / 9, .2, 1) - 1.3 * (seam & (np.mod(x + z, 1.8) < 1.1)) - .5 * (z < 1.6) + .5 * hem - .8 * (z > FLOOR - 3.2), np.where(other & ~seam, 0, -1)
        v.add(lambda x, y, z: np.maximum(np.maximum(np.abs(y - fall(x, z)) - .7, np.maximum(edge(z) - x, x - X1)), np.maximum(z - FLOOR + .6, .5 + .5 * np.sin(x * 1.05) - z)) * .7, SKIN_, dress)
    # the ladder, one rung gone askew
    X = -5.4
    for x in (X - 3.2, X + 3.2): v.add(lambda x_, y, z, x=x: rod(x_, y, z, (x + (x - X) * .15 + .8, 6.0, 0), (x - .4, y0 + 3.6, FLOOR + 7.0), 1.1), POINT, lambda x_, y, z, n: -.5)
    for k in range(4): q = (k + .55) / 4.4; t = (.4, -.3, 1.1, -.2)[k]; v.add(lambda x, y, z, q=q, t=t: rod(x, y, z, (X - 4.4 + .8 * (1 - q), 6.9 + (y0 - 2.6) * q, (FLOOR + 7.0) * q + t), (X + 4.4 + .8 * (1 - q), 6.9 + (y0 - 2.6) * q, (FLOOR + 7.0) * q - t), .9), POINT, lambda x, y, z, n: .3)
    if top == 'beast': bar = TALL - 6.6; v.add(lambda x, y, z: rod(x, y, z, (-HW - 6.4, y1 + 2.2, bar + 1.6), (HW + 5.0, y1 + 2.2, bar - 1.6), 1.5), LOG, lambda x, y, z, n: np.where(np.abs(n[..., 0]) > .8, 2.6, 1.0)); beast(v, -.4, y1 + 5.0, bar + .8, 1.12); [v.add(lambda x, y, z, x0=x0, z0=z0: np.maximum(np.hypot(y - y1 - 1.0, z - z0) - 3.4, np.abs(x - x0) - 1.3), ROPE, lambda x, y, z, n: .2 - 1.0 * (np.mod(z + y, 1.5) < .5)) for x0, z0 in ((-HW - 2.8, bar + 1.2), (HW + 1.0, bar - 1.2))]
    v.add(lambda x, y, z: rod(x, y, z, (-HW - 5.4, y0 + 1.4, FLOOR - 4.6), (-HW - 5.4, y0 + 1.4, FLOOR - .6), .45), ROPE, lambda x, y, z, n: .6); lamp_(v, -HW - 5.4, y0 + 1.4, FLOOR - 7.8, burns); return v


def lamp_(v, x0, y0, z0, burns=True, tones=None):
    v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 2.1, np.abs(z - z0) - 2.7), (tones or GREENL) if burns else OLD, lambda x, y, z, n: .2 + 1.4 * (np.abs(x - x0) < .9) if burns else -1.6 + 0 * x); v.add(lambda x, y, z: np.maximum(np.hypot(x - x0, y - y0) - 2.4, np.minimum(np.abs(z - z0 - 3.0) - .7, np.abs(z - z0 + 3.0) - .6)), IRONT, lambda x, y, z, n: .2)
    v.add(lambda x, y, z: rod(x, y, z, (x0, y0, z0 + 3), (x0, y0, z0 + 7), .4), ROPE, lambda x, y, z, n: .4)


# ---------------------------------------------------------------------------------------------------------------- the rack
FISH_ = dict(
    bream=("e.....e", "de...ed", ".dd.dd.", "..cdd..", "...d...", "..bcd..", ".abcdd.", "abbccde", "abbccde", "abbccde", "abbccde", ".abdee.", ".abkcd.", "..abc..", "...b..."),
    herring=("d...d", "dd.dd", ".cdd.", "..d..", ".bcd.", ".bcd.", "abcde", "abcde", "abcde", "abcde", "abcde", ".bde.", ".bkd.", ".bcd.", "..c.."),
    pike=("d...d", "cd.dd", ".cdd.", "..d..", ".cdd.", ".bcde", ".bcd.", "abcd.", "abcde", "abcd.", "abcde", "abcd.", ".bde.", ".bkd.", ".bcd.", ".bcd.", "..c.."),
    split=(".d...d.", ".ce.ec.", "..cec..", "..beb..", ".abebc.", "abbebbc", "abcecbc", "abbebbc", "abcecbc", "abbebcd", ".abebc.", "..becd."))
SCALES = dict(silver=('#fbffff', '#d2e4e6', '#9cbcc8', '#64889c', '#3c5a74'), rosy=('#ffe8d0', '#fbb48e', '#e8745a', '#b84444', '#7a2236'), gold=('#fff4c4', '#f0cc72', '#cc9c3e', '#927030', '#5a4226'), green=('#f6f2c8', '#ced088', '#9ea25a', '#6c7444', '#424c36'), flesh=('#fff0dc', '#f4cfae', '#dca486', '#b87a66', '#7c4844'))
def hung(form, of): return {(r, c - len(row) // 2): hx_(dict(zip('abcde', SCALES[of]), k='#1e1a2c')[ch]) for r, row in enumerate(FISH_[form]) for c, ch in enumerate(row) if ch != '.'}
def hx_(c): return tuple(int(c[i:i + 2], 16) for i in (1, 3, 5))
RW, RD, FRONT_, BACK_ = 14.4, 12.0, 21.0, 24.0; RY0 = -3.0; RY1 = RY0 - RD
def rack(embers=True):
    """Four forked poles, two bars, sticks laid across from the one to the other: split fish dry on top, the rest hang before by their tails over a fire that only smokes."""
    v = Thing(); y0, y1 = RY0, RY1
    for i, (x, y, H, l) in enumerate(((-RW, y1, BACK_, -.6), (RW, y1, BACK_ + .6, .8), (-RW + .4, y0, FRONT_, -1.2), (RW - .2, y0, FRONT_ - .4, 1.4))):
        post(v, (x - l * .8, y, 0), (x + l * .4, y, H - 1.0), 1.75, i, cut=False)
        for e in (-1, 1): v.add(lambda x_, y_, z, x=x, y=y, H=H, l=l, e=e: rod(x_, y_, z, (x + l * .4, y, H - 1.6), (x + l * .4 + e * 2.7, y + .2, H + 3.4), 1.15), LOG, lambda x_, y_, z, n: 1.4)
        v.add(lambda x_, y_, z, x=x, y=y, H=H: np.maximum(np.hypot(x_ - x, y_ - y) - 2.5, np.abs(z - H + 2.0) - 1.2), ROPE, lambda x_, y_, z, n: .4 - 1.0 * (np.mod(z + x_ * .4, 1.3) < .45))
    for y, H, t in ((y1, BACK_ + .6, -.7), (y0, FRONT_ + .8, .5)): v.add(lambda x, y_, z, y=y, H=H, t=t: rod(x, y_, z, (-RW - 4.4, y, H + t), (RW + 4.6, y, H - t), 1.35), LOG, lambda x, y_, z, n: np.where(np.abs(n[..., 0]) > .8, 2.8, 1.6))
    for i, x in enumerate((-10.5, -6.5, -2.5, 1.5, 5.5, 9.5)): a_, b_ = (2.6, 3.4, 2.2, 3.8, 2.4, 3.0)[i], (2.4, 1.6, 2.8, 2.0, 2.6, 1.4)[i]; v.add(lambda x_, y, z, x=x, a_=a_, b_=b_: rod(x_, y, z, (x, y1 - a_, BACK_ + 2.2), (x, y0 + b_, FRONT_ + 2.2), .95), POINT, lambda x_, y, z, n, i=i: -.9 - .35 * (i % 2))
    if embers:
        for i, (x, y) in enumerate(((-6.4, -6.0), (-3.0, -3.9), (1.2, -3.5), (5.2, -4.4), (7.6, -7.4), (-6.8, -9.6), (6.0, -11.0), (0.4, -12.0), (-3.8, -11.8))): v.add(lambda x_, y_, z, x=x, y=y, i=i: np.sqrt((x_ - x) ** 2 + ((y_ - y) * 1.1) ** 2 + ((z - .8) * 1.2) ** 2) - (2.1, 2.3, 2.0, 2.3, 2.1, 2.0, 2.1, 1.9, 2.0)[i], stoves.FIELD, lambda x_, y_, z, n, i=i: .2 - .4 * (i % 2))
        v.add(lambda x, y, z: np.maximum(np.hypot(x - .4, (y + 7.6) * 1.2) - 5.6, np.abs(z - .3) - .5), EMBR, lambda x, y, z, n: -2.4 + 3.2 * (np.sin(x * 1.7 + 1.0) * np.sin(y * 1.9) > .25))
    return v
HANG = (('herring', 'silver', -10), ('bream', 'rosy', -4), ('pike', 'green', 3), ('herring', 'silver', 9)); FLAT = ((-7, -38), (1, -37), (8, -38))
def with_fish(s, hang=HANG, flat=FLAT, swing=0):
    """The fish themselves, set before the rack: each on its string, its shade on what is behind it; and those that are split lie on the sticks."""
    im, lit = dic(s, {tuple(int(v) for v in q) for q in np.asarray(EMBR)[2:]}); out = dict(im); dim = lambda q, k=.64: (int(q[0] * k), int(q[1] * (k - .03)), int(q[2] * (k + .05)))
    for x, top in flat:
        f = hung('split', 'flesh')
        for (r, c) in f:
            k = (top + r + 1, x + c + 1)
            if k in out and (r + 1, c + 1) not in f: out[k] = dim(out[k])
        for (r, c), q in f.items(): out[(top + r, x + c)] = q
    top = -int(round(FRONT_ - RY0 * .8)) + 1
    for i, (form, of, x) in enumerate(hang):
        f = hung(form, of); w = lambda r: int(round(swing * math.sin(i * 1.7 + swing) * r / 14)) if swing else 0
        for (r, c) in f:
            k = (top + 2 + r + 1, x + c + 2)
            if k in out and (r + 1, c + 2) not in f: out[k] = dim(out[k]); lit.pop(k, None)
        for r in range(-1, 2): out[(top + r, x)] = (214, 188, 146) if r % 2 else (150, 116, 80)
        for (r, c), q in f.items(): out[(top + 2 + r, x + c + w(r))] = q; lit.pop((top + 2 + r, x + c + w(r)), None)
    return out, lit


# ---------------------------------------------------------------------------------------------- the rest of what stands in a camp
GREENS_ = dict(zip('roOyYW', (tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in ('#0e6a48', '#1c9c60', '#3ccc80', '#80eca4', '#c4ffd4', '#ffffff'))))
def flames(im, lit, x0, y0, t, tongues, tones):
    """Fire as the tavern's hearth and the camp fire have it: tongues, narrow at the root, broad at a third of their height, that lean and lick by turns; four tones, the palest at the heart, and a spark or two."""
    for r in range(y0 - 26, y0 + 1):
        for c in range(x0 - 12, x0 + 13):
            U = y0 - r + .5; heat = -1.0
            for k, (x, w0, g) in enumerate(tongues):
                a = math.sin(t * 4.6 + k * 2.3) + .5 * math.sin(t * 9.1 + k * 1.1); top = g * (1 + .16 * a); u = U / top
                if not 0 <= u < 1: continue
                lean = (1.6 * math.sin(t * 3.7 + k * 1.7) + .5) * u ** 1.6; w = w0 * math.sqrt(u + .10) * (1 - u) ** .85 * 2.05; q = 1 - abs(c - x0 - x - lean) / max(w, .35)
                if q > 0: heat = max(heat, q * (1.15 - .95 * u) + .10)
            if heat >= 0: im[(r, c)] = lit[(r, c)] = tones[0 if heat < .24 else 1 if heat < .50 else 2 if heat < .80 else 3]
    for k in range(3): u = (t * .55 + k * .37) % 1.0; q = (int(y0 - 8 - 15 * u), int(x0 + (k - 1) * 4 + 3 * math.sin(5 * u + k))); im[q] = lit[q] = tones[3 if u < .5 else 1]
GREENF4 = [hx_(c) for c in ('#1c9c60', '#46d488', '#98f4b0', '#f0fff0')]
def brazier(t=0.0):
    """An iron basket on four short legs, and in it the witch's fire at a moment."""
    v = Thing(); Y = -5.4; L_ = 2.6
    for a in (-.82, .82, 2.3, -2.3): v.add(lambda x, y, z, a=a: rod(x, y, z, (7.4 * math.sin(a), Y + 6.4 * math.cos(a), 0), (4.0 * math.sin(a), Y + 3.4 * math.cos(a), 9.8 - L_), 1.15), IRONT, lambda x, y, z, n: .7); v.add(lambda x, y, z, a=a: ball(x, y, z, (7.5 * math.sin(a), Y + 6.5 * math.cos(a), .8), 1.35), IRONT, lambda x, y, z, n: .4)
    v.add(lambda x, y, z: np.maximum(np.abs(np.hypot(x, (y - Y) * 1.05) - (3.8 + .34 * np.clip(z - 8.0 + L_, 0, 7))) - .7, np.abs(z - 11.0 + L_) - 3.0) * .8, IRONT, lambda x, y, z, n: np.where(np.abs(z - 13.4 + L_) < .8, .5, np.where(np.mod(np.arctan2(x, y - Y) * 10 / (2 * np.pi) + .25, 1.0) < .40, .5, -2.6)))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, (y - Y) * 1.05) - 5.0, np.abs(z - 12.4 + L_) - .5), GREENL, lambda x, y, z, n: -.8 + 1.4 * (np.sin(x * 2.1) * np.sin(y * 2.3) > .1)); v.add(lambda x, y, z: np.maximum(np.hypot(x, y - Y) - 3.4, np.abs(z - 7.8 + L_) - .7), IRONT, lambda x, y, z, n: .6)
    im, lit = dic(v.picture(w=26, back=14, front=3, high=18), {tuple(int(q) for q in t_) for t_ in np.asarray(GREENL)[2:]}); flames(im, lit, 0, -13, t, ((-3.2, 1.9, 8.0), (3.4, 1.9, 9.5), (0.2, 2.7, 15.0)), GREENF4); return im, lit


COIN = ramp("#5e3414", "#8f5818", "#c4851e", "#eab030", "#fbd45c", "#fff0a0", "#fffbe0"); SILV = ramp("#3a4254", "#56627a", "#7e8ca4", "#a8b6c6", "#ccd8e0", "#e8f0f2", "#ffffff"); SACK_ = ramp("#3e2e26", "#61493a", "#8a6a50", "#b08e6c", "#d0b08a", "#ead0aa", "#faecd0")
COINS = {'flat': (".ab.", "abbc", ".cd."), 'edge': (".b.", "abc", "abd", ".c."), 'lean': (".ab", "abc", "bcd", "cd.")}
def loot():
    """What they have taken, thrown on a heap: a sack, a box with somebody's things in it, a sword stuck in, and coins one can count."""
    v = Thing(); X, Y = -7.4, -10.6; bag = lambda x, y, z: np.sqrt((x - X) ** 2 + ((y - Y) * 1.1) ** 2 + ((z - 4.6) * .90) ** 2) - 5.9
    v.add(lambda x, y, z: np.maximum(bag(x, y, z), -z) * .9, SACK_, lambda x, y, z, n: .2 - .7 * (np.abs(np.sin((x - X) * .75 + z * .25)) > .94) + .4 * (n[..., 0] < -.4)); v.add(lambda x, y, z: np.maximum(np.hypot(x - X + .4, y - Y) - 1.5 - .75 * np.clip(z - 11.0, 0, 3), np.abs(z - 11.8) - 2.0) * .7, SACK_, lambda x, y, z, n: .7 - .9 * (np.mod(np.arctan2(x - X, y - Y) * 1.3, 1) < .35)); v.add(lambda x, y, z: np.maximum(np.hypot(x - X + .4, y - Y) - 2.3, np.abs(z - 10.2) - .8), MADDER, lambda x, y, z, n: 1.4)
    a = -.16; c, s_ = math.cos(a), math.sin(a)
    def boxed(f): return lambda x, y, z: f((x - 7.2) * c - (y + 13.4) * s_, (x - 7.2) * s_ + (y + 13.4) * c, z)
    v.add(boxed(lambda x, y, z: np.maximum(box(x, y, z, -6.4, 6.4, -4.6, 4.6, 0, 7.6, .3), -box(x, y, z, -5.2, 5.2, -3.4, 3.4, 2.0, 12, .2))), BOARD, lambda x, y, z, n: .4 - 1.0 * (np.abs(z - 3.8) < .5) * (n[..., 2] < .5) + .9 * (n[..., 2] > .6) - 1.4 * ((np.abs(x) < 5.0) & (z < 7.0) & (n[..., 1] < -.2)))
    v.add(boxed(lambda x, y, z: np.sqrt(((x + 1.6) / 1.2) ** 2 + (y / 1.05) ** 2 + ((z - 6.6) * 1.2) ** 2) - 3.1), MADDER, lambda x, y, z, n: 1.0 + .8 * np.sin(x * 1.7)); v.add(boxed(lambda x, y, z: np.maximum(np.hypot(x - 2.8, y - .6) - np.where(z > 10.0, .9, 1.7), np.abs(z - 9.0) - 3.2)), GREENL, lambda x, y, z, n: np.where(z > 11.2, 2.0, -.4))
    v.add(lambda x, y, z: rod(x, y, z, (-.2, -10.0, 2.0), (1.6, -11.4, 14.0), 1.05), SILV, lambda x, y, z, n: .9 - 1.0 * (np.abs(x - 1.0 - .10 * (z - 8)) < .4)); v.add(lambda x, y, z: np.minimum(rod(x, y, z, (-1.6, -11.2, 14.6), (4.6, -11.2, 13.4), .95), np.minimum(rod(x, y, z, (1.7, -11.4, 14.4), (2.2, -11.6, 17.4), .85), ball(x, y, z, (2.3, -11.7, 18.4), 1.35))), GOLD, lambda x, y, z, n: .5)
    hill = lambda x, y: 5.4 * np.clip(1 - np.abs((x - .4) / 14.4) ** 2.2 - np.abs((y + 5.2) / 6.4) ** 2.2, 0, 1) ** .55 + .55 * np.sin(x * 1.15 + 1) * np.sin(y * 1.0)
    v.add(lambda x, y, z: np.maximum(np.maximum(z - hill(x, y), -z), (np.hypot((x - .4) / 14.4, (y + 5.2) / 6.4) - 1) * 5.0) * .55, COIN, lambda x, y, z, n: .35 + .5 * (n[..., 0] < -.3) - .5 * (z < 1.2))
    im, _ = dic(v.picture(w=44, back=24, front=3, high=20)); T = {'gold': ('#fffbe0', '#ffe684', '#e8ac34', '#96601e'), 'silver': ('#ffffff', '#dfe8ec', '#a2b2c2', '#5a687e')}
    # the coins one sees singly, each laid where it tells: on the crest, down the slope in the light, and a few that have rolled off
    for r, c, kind, of in ((-9, -5, 'flat', 'gold'), (-10, 3, 'edge', 'gold'), (-8, 9, 'flat', 'gold'), (-7, 0, 'flat', 'silver'), (-6, -9, 'lean', 'gold'), (-6, 6, 'lean', 'gold'), (-5, -3, 'flat', 'gold'), (-3, 3, 'flat', 'gold'), (-4, 11, 'flat', 'silver'), (-3, -8, 'flat', 'gold'), (-1, -2, 'flat', 'silver'), (0, 7, 'flat', 'gold'), (0, -12, 'flat', 'gold'), (1, 1, 'flat', 'gold'), (-1, 15, 'flat', 'gold')):
        tones = [hx_(q) for q in T[of]]; rows = COINS[kind]; cells = {(r - len(rows) + 1 + a_, c - len(rows[0]) // 2 + b_): 'abcd'.index(ch) for a_, row in enumerate(rows) for b_, ch in enumerate(row) if ch != '.'}
        for (a_, b_) in cells:
            for k in ((a_ + 1, b_), (a_, b_ + 1)):
                if k in im and k not in cells: q = im[k]; im[k] = (int(q[0] * .70), int(q[1] * .62), int(q[2] * .60))
        for k, t in cells.items(): im[k] = tones[t]
    return im, {}


def totem():
    """A stake with a skull on it and rags: here begins what is theirs."""
    v = Thing(); Y = -4.0; post(v, (0.6, Y, 0), (-.6, Y, 25.0), 2.1, 1); pointed(v, -.6, Y, 24.4, 6.0, 2.0, 1); v.add(lambda x, y, z: rod(x, y, z, (-9.4, Y + 1.8, 13.6), (9.0, Y + 1.8, 15.2), 1.25), LOG, lambda x, y, z, n: np.where(np.abs(n[..., 0]) > .8, 2.6, 1.3))
    v.add(lambda x, y, z: np.maximum(np.hypot(x, y - Y - .6) - 3.0, np.abs(z - 14.4) - 1.6), ROPE, lambda x, y, z, n: .4 - 1.0 * (np.mod(z * .9 + x * .5, 1.5) < .5)); beast(v, -.3, Y + 3.2, 24.0, 1.0)
    for x0, l, w, c in ((-6.6, 8.6, 2.2, MADDER), (6.2, 7.4, 2.0, MADDER), (-3.2, 6.0, 1.2, SKIN_)): v.add(lambda x, y, z, x0=x0, l=l, w=w: np.maximum(np.maximum(np.abs(y - Y - 3.0 - .6 * np.sin(x * 1.5 + z * .3)) - .65, np.abs(x - x0) - w + .05 * (14 - z)), np.maximum(z - 15.4 - .08 * x, 14.6 - l + 1.4 * np.abs(np.sin(x * 1.5)) - z)) * .7, c, lambda x, y, z, n: .7)
    stones(v, ((-3.8, -2.2, 2.3), (3.4, -1.6, 2.5), (.2, .2, 2.0), (4.6, -5.4, 2.0))); return v


def seen_(v, w=46, back=34, front=12, high=54): return v.picture(w=w * 2 if w < 48 else w, back=back, front=front, high=high)
def on(tower_, who, x=0, up=30):
    """Somebody up there."""
    (a, sa), (b, sb) = tower_, who; a, sa = dict(a), dict(sa)
    for (r, c), q in b.items(): a[(r - up, c + x)] = q; sa.pop((r - up, c + x), None)
    for (r, c), q in sb.items(): sa[(r - up, c + x)] = q
    return a, sa


def the_tower(): return dic(seen_(tower()), {tuple(int(q) for q in t) for t in np.asarray(GREENL)[2:]})
def the_rack(swing=0): return with_fish(rack().picture(w=60, back=26, front=5, high=34), swing=swing)
def the_totem(): return dic(totem().picture(w=40, back=12, front=4, high=40))
