# The kit for living plants, pots, spiders and the odd ones (the owner, 31 December 2026: "Heavy iterate for all! Shading, quality, 3d feel! Refine many times until best can be!"): the beasts' own light, but every pixel also knows where on the body it lies, so that what is painted on it follows its roundness and turns with it.
import os, sys
sys.path[:0] = [p for p in (os.path.dirname(os.path.abspath(__file__)), os.path.dirname(os.path.dirname(os.path.abspath(__file__)))) if p not in sys.path]
import math
import numpy as np
from kin import *
import mossback as M, sculpt as S
FINE = 6; HALFV = M.HALF


def fields(s, room):
    W, H, FOOT, MID = room; out = np.zeros(W * H * FINE * FINE * 11, np.float32); S.C.hide(np.zeros(1, np.int32), 0); S.C.look(np.array(s.rounds, np.float32).reshape(-1), len(s.rounds), W, H, FINE, MID, FOOT, S.DEEP, S.SUN.astype(np.float32), out); q = out.reshape(H * FINE, W * FINE, 11)
    return q[..., 0] > 0, np.where(q[..., 0] > 0, q[..., 1].astype(int), -1), q[..., 2:5].astype(float), q[..., 5:8].astype(float), q[..., 8].astype(float), q[..., 9].astype(float), q[..., 10].astype(float)


def shot(made, yaw=0, room=(80, 84, 62, 40), least=42.0, clean=2, contrast=1.0, tip=(0.0, 0.0), up=0.0, fill=0.0):
    """
    One as the game sees it, turned so far: {(row, column): colour}, and which of its pixels shine. made = (sculpture, stuffs[, looks]); looks: {stuff: dict(gloss=how much, sharp=how sharp, back=light from below, soft=how smooth, contrast=..., paint=f(p, n, tone) -> [(where, another stuff, a step of tone)])},
    p and n told in the one's own frame, so that what is painted turns with it; the last thing it is given is where all that lies as it is seen.
    """
    s, dress, *rest = made; looks = rest[0] if rest else {}; W, H, FOOT, MID = room; M.CANVAS = room; T = Frame((0, 0, up), turn(yaw=yaw) @ turn(pitch=tip[1], roll=tip[0])); s.turned = T                 # (tip: how far the whole of one leans just now, to a side and back; up: how high it is off the ground)
    if yaw % 360 or any(tip) or up:
        for r in s.rounds:
            kind = int(r[0])
            if kind == S.LIMB: r[4:7] = T(r[4:7]); r[8:11] = T(r[8:11])
            elif kind == S.BENT: r[4:7] = T(r[4:7]); r[8:11] = T(r[8:11]); r[12:15] = T(r[12:15])
            else: r[4:7] = T(r[4:7]); A = r[7:16].reshape(3, 3).copy(); r[7:16] = (A @ T.A.T).ravel()
    hit, who, p, N, open_, sun, along = fields(s, room)
    # (A stuff may take less of the shade that the rest of somebody throws on it: looks cast, from 1, all of it, to 0.)
    takes = np.ones(sun.shape)
    for i, w_ in enumerate(s.what):
        if 'cast' in looks.get(w_[0], {}): takes[who == i] = looks[w_[0]]['cast']
    sun = 1 - takes * (1 - sun); open_ = 1 - (.35 + .65 * takes) * (1 - open_)
    light = 0.75 + 3.1 * np.maximum(0, N @ S.SUN) * sun + 1.55 * (0.5 + 0.5 * N[..., 2]) * (0.35 + 0.65 * open_) + 0.6 * np.maximum(0, N[..., 1]) - 1.35 * (1 - open_) * np.clip(0.4 + p[..., 2] / 16, 0.4, 1)
    if fill: light += fill * np.maximum(0, N @ np.array((.62, .62, .48)))                                                     # (some light from the other side, for whoever turns a face away from the sun that is to be seen)
    light = 3.0 + (light - 3.0) * contrast; names = sorted({w[0] for w in s.what} | {q for l in looks.values() for q in l.get('also', ())}); of = np.array([names.index(w[0]) for w in s.what] + [-1])[who]; hard = np.zeros(light.shape)
    for i, (stuff, tone, tex, frame) in enumerate(s.what):
        m = who == i
        if not m.any(): continue
        l = looks.get(stuff, {})
        if stuff.startswith('face'): light[m] = np.maximum(2.9, 4.15 + (light[m] - 3.6) * 0.62)
        if 'contrast' in l: light[m] = 3.1 + (light[m] - 3.1) * l['contrast']
        gloss = l.get('gloss', M.GLOSS.get(stuff, 0.0)); sharp = l.get('sharp', (0.955, 0.03)); g = gloss * np.clip((N[m] @ HALFV - sharp[0]) / sharp[1], 0, 1) * np.where(sun[m] > .5, 1, .25); light[m] += tone + g; hard[m] = g
        if l.get('back'): light[m] += l['back'] * np.clip(N[m] @ np.array((0.80, 0.25, -0.55)) - .35, 0, 1) * 1.6
        if tex: q = frame.back(T.back(p[m])); light[m] += tex(q, frame.back(T.back(p[m] + N[m])) - q, along[m])
    depth = np.where(hit, p[..., 1] + p[..., 2] * S.DEEP, -99.0); n = FINE * FINE
    cell = lambda a: a.reshape(H, FINE, W, FINE).transpose(0, 2, 1, 3).reshape(H, W, n); O, L_, D = cell(of), cell(light), cell(depth); count = np.stack([(O == k).sum(-1) for k in range(len(names))], -1); on = count.sum(-1) >= n * .5; best = np.where(on, count.argmax(-1), -1); same = O == best[..., None]; many = np.maximum(1, same.sum(-1)); mean = lambda a: (cell(a) * same).sum(-1) / many
    tone, far = (L_ * same).sum(-1) / many, (D * same).sum(-1) / many; far[~on] = -99; P = np.stack([mean(p[..., k]) for k in range(3)], -1); V = np.stack([mean(N[..., k]) for k in range(3)], -1); Pb, Vb = T.back(P.reshape(-1, 3)).reshape(P.shape), T.back((P + V).reshape(-1, 3)).reshape(P.shape); Vb = Vb - Pb
    up = lambda a, dy, dx, fill: np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + H, 1 + dx:1 + dx + W]; keep = np.full(tone.shape, 6.0)
    for name, l in looks.items():
        if 'soft' in l and name in names: keep[best == names.index(name)] = l['soft']
    total, weight = tone * keep, keep.copy()
    for dy, dx, k in ((1, 0, 1.0), (-1, 0, 1.0), (0, 1, 1.0), (0, -1, 1.0), (1, 1, 0.5), (1, -1, 0.5), (-1, 1, 0.5), (-1, -1, 0.5)): ok = k * ((up(best, dy, dx, -1) == best) & (np.abs(up(far, dy, dx, -99) - far) < 1.6)); total += ok * up(tone, dy, dx, 0.0); weight += ok
    tone = total / weight; edge = np.zeros(tone.shape)
    for dy, dx, k in ((1, 0, 1.0), (0, 1, 1.0), (0, -1, 0.35)): edge += 0.95 * k * (on & ~up(on, dy, dx, False))
    for dy, dx in ((1, 0), (0, 1), (0, -1), (-1, 0)): edge += 0.6 * (on & up(on, dy, dx, False) & (up(far, dy, dx, -99) - far > 2.0))
    # (And its edge may be less dark than most, or not at all: looks edge.)
    for name, l in looks.items():
        if 'edge' in l and name in names: edge[best == names.index(name)] *= l['edge']
    tone = tone - edge; painted = best.copy()
    for name, l in looks.items():
        if 'paint' not in l or name not in names: continue
        m = best == names.index(name)
        if not m.any(): continue
        for where, other, step in l['paint'](Pb[m], Vb[m], tone[m], dict(P=P[m], N=V[m], T=T)):
            at = np.argwhere(m)[where]
            if other: painted[at[:, 0], at[:, 1]] = names.index(other)
            if isinstance(step, str): tone[at[:, 0], at[:, 1]] = float(step)
            else: tone[at[:, 0], at[:, 1]] += step
    idx = np.clip(np.round(tone), 0, 6).astype(int)
    for _ in range(clean):                                                                                # no pixel alone in its tone
        for y in range(1, H - 1):
            for x in range(1, W - 1):
                if not on[y, x]: continue
                near = [(idx[y + a, x + b]) for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1)) if on[y + a, x + b] and painted[y + a, x + b] == painted[y, x]]
                if len(near) >= 3 and idx[y, x] not in near: idx[y, x] = max(set(near), key=near.count)
    im = {(int(y - FOOT), int(x - MID)): tuple(int(c) for c in dress[names[painted[y, x]]][idx[y, x]]) for y, x in np.argwhere(on)}; shine = {}; hot = {tuple(int(v) for v in q) for g in s.hot for q in dress[g]}
    for k, q in im.items():
        if q in hot: shine[k] = q
    way = {0: 'south', 90: 'east', 180: 'north', 270: 'west'}.get(int(yaw) % 360, 'south'); s.im = im
    for m in s.marks: m.lay(im, shine, T, way)
    return rimmed(im, least), shine


def rimmed(im, least=42.0):
    out = dict(im)
    for (r, c), q in im.items():
        light = 0.299 * q[0] + 0.587 * q[1] + 0.114 * q[2]
        if light < least and any((r + a, c + b) not in im for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))): by = least / max(light, 8.0); out[(r, c)] = tuple(int(min(255, round(v * by))) for v in q[:3])
    return out


def ribs_(n, turnby=0.0, at=(0, 0), flat=.94, deep=1.5, crest=.35, least=2.4, side=.94, only=None):
    """Lines down a round body, a pixel broad wherever they lie, and light on the crests between them."""
    step = 2 * math.pi / n
    def f(p, nn, tone, w):
        def rib(q): return np.arctan2(q[:, 0] - at[0], (q[:, 1] - at[1]) / flat) / step - turnby + .5
        l_, r_ = (w['T'].back(w['P'] + np.array((d, 0, 0))) for d in (-.5, .5)); a, b, c = rib(l_), rib(r_), rib(p); rad = np.hypot(p[:, 0] - at[0], (p[:, 1] - at[1]) / flat); facing = w['N'][:, 1] > .12; ok = (rad > least) & (np.abs(a - b) < .8) & facing
        if only is not None: ok &= only(p)
        g = ok & (np.floor(a) != np.floor(b)); u = c - np.floor(c); return [(g, None, -deep), (ok & ~g & (np.abs(u - .42) < .2), None, crest)]
    return f


def decal(rows, z0, tones, a0=0.0, at=(0, 0), wide=1.0, axis=None):
    """Something painted on a round body: rows of letters laid on it, the middle of them at the angle a0, their top at z0; tones: letter -> (stuff or None, a step of tone, or a tone outright as text)."""
    W_, H_ = len(rows[0]), len(rows)
    def f(p, n, tone, w):
        q = p if axis is None else axis.back(p); a = np.angle(np.exp(1j * (np.arctan2(q[:, 0] - at[0], q[:, 1] - at[1]) - a0))); r = np.hypot(q[:, 0] - at[0], q[:, 1] - at[1]); c = np.floor(a * r / wide + W_ / 2).astype(int); v = .64 * r - q[:, 2]; near = np.argmin(np.abs(q[:, 2] - z0) + (np.abs(a) > .6) * 9) if len(q) else 0; rr = np.floor(v - (.64 * r[near] - z0)).astype(int); ok = (c >= 0) & (c < W_) & (rr >= 0) & (rr < H_) & (np.abs(a) < 1.45); out = []; ch = np.array(['.'] * len(p)); ch[ok] = np.array([list(row) for row in rows])[rr[ok], c[ok]]
        for k, (stuff, step) in tones.items(): out.append((ch == k, stuff, step))
        return out
    return f


def bands(*what, axis=None):
    """Bands round it: (from, to, stuff, step)."""
    def f(p, n, tone, w): z = (p if axis is None else axis.back(p))[:, 2]; return [((z > a) & (z < b), stuff, step) for a, b, stuff, step in what]
    return f


def half(way, h=44): return {45: h, -45: -h}.get(way, 0)


class Lights3(Lights):
    """The two lights of somebody who may be turned half away: the farther one is a pixel broad."""
    def lay(e, im, shine, T, way):
        if way == 'north': return
        P = [np.asarray(T(p), float) for p in e.places]; far = abs(P[0][1] - P[1][1]) > 1.2
        for i, q in enumerate(P):
            r, c = S.place(q); thin = far and q[1] < max(p[1] for p in P) - .5; right = q[0] > P[1 - i][0]; cols = [(0, 0), (1, 1)] if not thin else [(0, 1)]
            for dc, t in cols:
                for dr in (0, 1): k = (r + dr, c + dc - (1 if not thin and not right else 0)); im[k] = shine[k] = e.t[(0, 1)[t] if dr == 0 else (2, 3)[t]]


class Drawn:
    """A few letters laid on somebody at a place, pixel for pixel, each side its own rows; `on`: only where there is something of them. The rows for the left are written out, never turned over."""
    def __init__(m, f, p, front, right=None, left=None, back=None, at=(0, 0), rat=None, lat=None, bat=None, tones=None, shines='', on=True, out=''): m.f, m.p, m.rows, m.at, m.tones, m.shines, m.on, m.out = f, p, dict(f=front, r=right, l=left, b=back), dict(f=at, r=rat or at, l=lat or rat or at, b=bat or at), {**INK, **(tones or {})}, shines, on, out
    def lay(m, im, shine, T, way):
        o, u = np.asarray(T(m.f((0, 0, 0))), float), np.asarray(T(m.f((0, 4.0, 0))), float) - np.asarray(T(m.f((0, 0, 0))), float); k = 'b' if u[1] < -1 else 'f' if abs(u[0]) < 1.0 else 'r' if u[0] > 0 else 'l'; rows = m.rows[k]
        if not rows: return
        r, c = S.place(np.asarray(T(m.f(m.p)), float)); ar, ac = m.at[k]
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in '. ': continue
                q = (r + j - ar, c + i - ac)
                if m.on and q not in im and ch not in m.out: continue
                if ch == '-': im.pop(q, None); shine.pop(q, None); continue
                im[q] = hx(m.tones[ch]); shine.pop(q, None)
                if ch in m.shines: shine[q] = im[q]


def tuft_(s, f, of, places, tone=.0, thin=.22):
    for a, b, r in places: s.group(f, .5); s.limb((*a, r), (*b, thin), of, tone=tone)


def dark(p, tone=(24, 18, 30)):
    """The same with its lights gone out. (One that shines all over, as the glowing stoolie's cap does, keeps its shape as it goes dim: of one flat tone it would be a hole.)"""
    im, shine = p; dim = len(shine) * 4 > len(im); return {k: tone if k in shine and not dim else tuple(int(.25 * t + .40 * v) for t, v in zip(tone, q)) if k in shine else q for k, q in im.items()}, {}
