# What the enemies are sculpted with: the beasts' own way (mossback.py), a larger canvas, eyes and small things told in letters, the skin of a wing.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math, os, sys
import numpy as np
import mossback as M, sculpt as S
from sculpt import Frame, Sculpt, ramp, turn, CUT
from PIL import Image, ImageDraw, ImageFont

WAYS = {0: 'south', 90: 'east', 180: 'north', 270: 'west'}
def hx(c): c = c.lstrip('#'); return tuple(int(c[i:i + 2], 16) for i in (0, 2, 4))


def new(): s = Sculpt(); s.far = {}; s.motion = {}; s.eyes = []; s.marks = []; s.hot = (); s.jaws = ("", 0, 0, (0, 0, 0)); return s


class Mark:
    """Something set by hand, pixel by pixel: rows of letters for whoever sees it from the front and from the side ('.' leaves what is there), a place it is laid at (the letter's row and column that lies there), its colours, and which of its letters shine."""
    def __init__(m, p, front, side, tones, at=(0, 0), sat=None, shines='', back=None): m.p, m.front, m.side, m.back, m.tones, m.at, m.sat, m.shines = p, front, side, back, tones, at, sat or at, shines
    def lay(m, im, shine, T, way):
        rows = {'south': m.front, 'north': m.back}.get(way, m.side)
        if not rows: return
        r, c = S.place(T(m.p)); ar, ac = m.at if way in ('south', 'north') else m.sat
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in '. ': continue
                k = (r + j - ar, c + ((i - ac) if way != 'west' else -(i - ac)))
                if ch == '-': im.pop(k, None); shine.pop(k, None); continue
                im[k] = hx(m.tones[ch])
                if ch in m.shines: shine[k] = im[k]


def look(made, yaw=0, room=(80, 80, 58, 40)):
    """What the game sees of one that looks a way: {(row, column): colour}, and which of its pixels shine."""
    s, dress = made; M.CANVAS = room; dress = {**dress, 'fang': dress.get('fang', M.FANG)}; im, shine = M.seen((s, dress), yaw); T = s.turned; hot = {tuple(int(v) for v in q) for g in s.hot for q in dress[g]}
    for k, q in im.items():
        if tuple(int(v) for v in q[:3]) in hot: shine[k] = q
    for m in s.marks: m.lay(im, shine, T, WAYS[yaw % 360])
    return im, shine


def bow(a, b, to, much=.45, n=9):
    """The edge of a skin between two fingers: a bow drawn in toward a third place."""
    a, b, to = (np.asarray(q, float) for q in (a, b, to)); c = (a + b) / 2; c = c + (to - c) * much; return [a * (1 - t) ** 2 + c * 2 * t * (1 - t) + b * t * t for t in np.linspace(0, 1, n)]


def filled(pts, fine=6):
    """Which pixels a flat piece covers, told by its corners as (row, column)."""
    P = np.array(pts, float); r0, c0 = np.floor(P.min(0)).astype(int) - 1; r1, c1 = np.ceil(P.max(0)).astype(int) + 1; w, h = (c1 - c0) * fine, (r1 - r0) * fine
    if w <= 0 or h <= 0: return set()
    pic = Image.new('L', (w, h), 0); ImageDraw.Draw(pic).polygon([((c - c0) * fine, (r - r0) * fine) for r, c in P], fill=1); a = np.asarray(pic).reshape(r1 - r0, fine, c1 - c0, fine).sum((1, 3)); return {(int(r + r0), int(c + c0)) for r, c in np.argwhere(a >= fine * fine * .5)}


def line(a, b):
    """The pixels of a line one broad."""
    (r0, c0), (r1, c1) = a, b; n = int(max(abs(r1 - r0), abs(c1 - c0)) * 2) + 1; return list(dict.fromkeys((int(math.floor(r0 + (r1 - r0) * t)), int(math.floor(c0 + (c1 - c0) * t))) for t in np.linspace(0, 1, n + 1)))


class Wing:
    """A skin stretched between fingers, painted flat in a few tones: root and elbow and wrist of the arm, the tips of its fingers from the outermost in, and where it is grown to the body. All of it told in the frame of the body. `near`: whether it lies over the body for whoever sees it from a side."""
    def __init__(w, f, k, root, elbow, wrist, tips, end, skin, arm, deep=.42, base=2.6, gain=1.6, thick=2, claw=None): w.f, w.k, w.root, w.elbow, w.wrist, w.tips, w.end, w.skin, w.arm, w.deep, w.base, w.gain, w.thick, w.claw = f, k, root, elbow, wrist, tips, end, skin, arm, deep, base, gain, thick, claw
    def lay(w, im, shine, T, way):
        P = lambda q: np.asarray(T(w.f(q)), float); see = lambda p: np.array([S.DEEP * p[1] - p[2], p[0]]); A, B, C, D = P(w.root), P(w.elbow), P(w.wrist), P(w.end); tips = [P(t) for t in w.tips]; got = {}
        near = (way == 'east' and w.k < 0) or (way == 'west' and w.k > 0) or way == 'north'                          # (whoever looks east has their right side to us: the side of x below nothing)
        near = (way == 'east' and T(np.array((w.k, 0, 0)))[1] > 0) or (way == 'west' and T(np.array((w.k, 0, 0)))[1] > 0) or way == 'north'
        for i in range(len(tips)):
            t, u = tips[i], (tips[i + 1] if i + 1 < len(tips) else D); edge = bow(t, u, C if i + 1 < len(tips) else (C + A) / 2, w.deep); poly = [C, *edge] + ([A, B] if i + 1 == len(tips) else []); n = np.cross(t - C, u - C); n = n / (np.linalg.norm(n) + 1e-9)
            v = np.array([0, 1.0, S.DEEP]); n = n if n @ v > 0 else -n; tone = w.base + w.gain * (max(0.0, float(n @ S.SUN)) - .45) - .35 * i
            for k in filled([see(q) for q in poly]): got[k] = tone
        for i, t in enumerate(tips):
            for k in line(see(C), see(t)):
                got[k] = w.base + 1.7
                if (k[0] + 1, k[1]) in got and got[(k[0] + 1, k[1])] < w.base + 1.6: got[(k[0] + 1, k[1])] -= .8
        edge = {k for k in got if (k[0] + 1, k[1]) not in got}; got = {k: v - (.7 if k in edge else 0) for k, v in got.items()}
        out = {k: w.skin[int(np.clip(round(v), 0, 6))] for k, v in got.items()}
        for a, b in ((A, B), (B, C)):
            for k in line(see(a), see(b)):
                for d in range(w.thick): out[(k[0] + d, k[1])] = w.arm[4 - min(2, d + (0 if a is A else 0))]
        if w.claw is not None:
            c = see(C); [out.__setitem__((int(math.floor(c[0])) - 1 - j, int(math.floor(c[1]))), w.claw[5 - j]) for j in range(2)]
        for k, q in out.items():
            if near or k not in im: im[k] = tuple(int(v) for v in q)
