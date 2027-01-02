# What grows and stands in the far lands is built in space and looked at with the game's own camera (milestone 30): rounds and limbs, each of some stuff, in tones that go by the light that falls on a place, by what stands in its way, and by how shut in it is.
# So whatever it is, a fir under snow, a willow, a mushroom as tall as a house, its top is seen from above, its parts lie over each other as they would, and it is lit from the upper left as all else is.
#
#   row = .64 y - z, column = x             (y toward us, z up; lengths are the game's own pixels)
#   light from (-.52, .42, .74)
#
# A picture is {(row, column): (stuff, tone, shape)}, its foot at row 0, column 0; `sheet` makes the export's Sheet of it (kit.py), with what of it shines.

import math
import os
import random
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
from kit import Sheet  # noqa: E402

F = np.float64; K = .64
L = np.array([-.52, .42, .74]); L = L / np.linalg.norm(L)
D = np.array([0, 1, K])
AROUND = [np.array(d, F) / np.linalg.norm(d) for d in ((0, 0, 1), (-.6, .3, .8), (.6, .3, .8), (0, .9, .5), (-.9, .2, .4), (.9, .2, .4))]


def row(s): return [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in s.split()]


class Stuff:
    """
    What a thing is of: its tones, dark to light; the tone it has in no light at all (`base`), how many more in full light (`gain`), how many fewer in the shade of something (`dark`) and shut in (`shut`); how unlike its pieces are (`vary`).
    `shines`: it gives light of its own, and is as light in the dark as by day. `soft`: under which tone a step counts only for so much of one (a pair), so that in the dark too one leaf is told from the next.
    """
    def __init__(s, tones, base=1.2, gain=4.0, dark=1.3, shut=1.6, vary=.5, shines=False, edge=None, soft=None):
        s.tones, s.base, s.gain, s.dark, s.shut, s.vary, s.shines, s.edge, s.soft = row(tones) if isinstance(tones, str) else tones, base, gain, dark, shut, vary, shines, edge, soft


class Round:
    """An ellipsoid: its middle, half as long, broad and thick as it is, which way it goes (`yaw`) and how far its far end hangs down (`pitch`). `above`: only what of it lies over that height is there; `wave` how much higher or lower that is, place by place."""
    def __init__(s, c, a, b, h, yaw=0., pitch=0., roll=0., of='x', over=None, share=0., own=.5, marks=None, above=None, wave=None):
        s.c, s.of, s.over, s.share, s.own, s.marks, s.above, s.wave = np.array(c, F), of, over, share, own, marks, above, wave
        cy, sy, cp, sp, cr, sr = math.cos(yaw), math.sin(yaw), math.cos(pitch), math.sin(pitch), math.cos(roll), math.sin(roll)
        u = np.array([cy * cp, sy * cp, -sp]); v = np.array([-sy, cy, 0.]); w = np.cross(u, v); v, w = v * cr + w * sr, w * cr - v * sr
        s.axes = np.stack([u, v, w]); s.size = np.array([a, b, h], F); s.M = s.axes / s.size[:, None]

    def hit(s, P, way):
        q = (P - s.c) @ s.M.T; d = s.M @ way; A = d @ d; B = q @ d; C = (q * q).sum(-1) - 1; disc = B * B - A * C; root = np.sqrt(np.maximum(disc, 0)); t = np.where(disc >= 0, (-B + root) / A, -1e9)
        if s.above is not None:                                                # only what of it lies over a height of its own (a cap is half a round)
            least = (s.above + (s.wave(s.local(P + np.maximum(t, -1e6)[:, None] * way)) if s.wave else 0)) * s.size[2]; z = (P + t[:, None] * way - s.c) @ s.axes[2]; low = (t > -1e8) & (z < least); e = s.axes[2] @ way
            if abs(e) > 1e-6:                                                  # the flat underside
                f = (least - (P - s.c) @ s.axes[2]) / e; Q = (P + f[:, None] * way - s.c) @ s.M.T; t = np.where(low, np.where(((Q * Q).sum(-1) <= 1) & (disc >= 0), f, -1e9), t)
            else: t = np.where(low, -1e9, t)
        return t

    def normal(s, P):
        q = (P - s.c) @ s.M.T; n = q @ s.M; n = n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-9)
        if s.above is not None: n = np.where((((P - s.c) @ s.axes[2]) <= s.above * s.size[2] + .02)[:, None], -s.axes[2], n)
        return n

    def local(s, P): return (P - s.c) @ s.M.T


class Limb:
    """A limb from one place to another, so thick at the one and so at the other."""
    def __init__(s, p, q, r0, r1, of='x', over=None, share=0., own=.5, marks=None):
        s.p, s.q, s.r0, s.r1, s.of, s.over, s.share, s.own, s.marks = np.array(p, F), np.array(q, F), r0, r1, of, over, share, own, marks
        n = max(2, int(np.linalg.norm(s.q - s.p) / .55) + 1); s.balls = [(s.p + (s.q - s.p) * k / (n - 1), r0 + (r1 - r0) * k / (n - 1)) for k in range(n)]

    def hit(s, P, way):
        best = np.full(len(P), -1e9); A = way @ way
        for c, r in s.balls: q = P - c; B = q @ way; disc = B * B - A * ((q * q).sum(-1) - r * r); best = np.maximum(best, np.where(disc >= 0, (-B + np.sqrt(np.maximum(disc, 0))) / A, -1e9))
        return best

    def normal(s, P):
        e = s.q - s.p; k = np.clip(((P - s.p) @ e) / max(e @ e, 1e-9), 0, 1); n = P - (s.p + k[:, None] * e); return n / np.maximum(np.linalg.norm(n, axis=-1, keepdims=True), 1e-9)

    def local(s, P): e = s.q - s.p; k = ((P - s.p) @ e) / max(e @ e, 1e-9); n = P - (s.p + k[:, None] * e); return np.stack([k, np.arctan2(n[:, 1], n[:, 0]), n[:, 2]], -1)


class Hull:
    """What is cut by planes: a stone, a crystal. Each side is one flat face. `sides`: (which way it looks, how far out it is) from its middle."""
    def __init__(s, c, sides, of='x', over=None, share=0., own=.5, marks=None):
        s.c, s.of, s.over, s.share, s.own, s.marks = np.array(c, F), of, over, share, own, marks; s.n = np.array([np.array(n, F) / np.linalg.norm(n) for n, _ in sides]); s.d = np.array([d for _, d in sides], F)

    def range(s, P, way):
        up = s.n @ way; over = s.d - (P - s.c) @ s.n.T; top, low = np.full(len(P), 1e9), np.full(len(P), -1e9); face = np.zeros(len(P), int)
        for k in range(len(s.d)):
            if up[k] > 1e-9: t = over[:, k] / up[k]; b = t < top; top[b] = t[b]; face[b] = k
            elif up[k] < -1e-9: low = np.maximum(low, over[:, k] / up[k])
            else: top = np.where(over[:, k] < 0, -1e9, top)
        return np.where(top >= low, top, -1e9), face

    def hit(s, P, way): return s.range(P, way)[0]

    def normal(s, P): k = np.argmin(np.abs(s.d - (P - s.c) @ s.n.T), axis=1); return s.n[k]

    def local(s, P): return P - s.c


def stone(c, a, b, h, seed, sides=15, of='x', over=None, share=0., own=.5, flat=0., rough=.20, turn=0.):
    """A stone: so long, broad and high to each side of its middle, cut by planes that lie round it in no order; the ones that look up are broader (`flat`)."""
    rng = random.Random(seed); S = []
    for k in range(sides):
        z = 1 - 2 * (k + .5) / sides; r = math.sqrt(1 - z * z); w = k * 2.39996 + turn + rng.uniform(-.3, .3); n = np.array([r * math.cos(w) + rng.uniform(-.14, .14), r * math.sin(w) + rng.uniform(-.14, .14), z + rng.uniform(-.12, .12)]); n /= np.linalg.norm(n)
        e = np.array([n[0] / 1, n[1] / 1, n[2] / 1]); S.append((e, math.sqrt((a * e[0]) ** 2 + (b * e[1]) ** 2 + (h * e[2]) ** 2) * (1 - rough * rng.random() - (flat if e[2] > .8 else 0))))
    return Hull(c, S, of, over, share, own)


def drum(c, r, high, of='x', over=None, share=0., own=.5, n=14, lean=0., top=None):
    """What is round and flat on top: a stump, a post."""
    S = [((0, 0, 1), high), ((0, 0, -1), 0)] + [((math.cos(6.283 * k / n), math.sin(6.283 * k / n), lean), r) for k in range(n)]; return Hull(c, S, of, over, share, own, [(top, lambda q, m: (m[:, 2] > .9))] if top else None)


def crystal(c, long, wide, yaw, lean, of='x', own=.5, sides=6, tip=1.05, turn=.3, over=None, share=0.):
    """A crystal that grows out of a place, so long and broad, leaning that way: a prism with a point."""
    d = np.array([math.cos(yaw) * math.sin(lean), math.sin(yaw) * math.sin(lean), math.cos(lean)]); u = np.cross(d, (0, 0, 1)) if lean > .02 else np.array([1., 0, 0]); u /= np.linalg.norm(u); v = np.cross(d, u); S = [(-d, 0.)]
    for k in range(sides):
        a = turn + 6.283 * k / sides; s_ = math.cos(a) * u + math.sin(a) * v; S.append((s_, wide)); e = s_ * math.sin(tip) + d * math.cos(tip); S.append((e, (long - wide * .2) * math.cos(tip)))
    return Hull(c, S, of, over, share, own)


def see(shapes, stuffs, box, sub=2, far=.6, tidy=True, sunk=True):
    """A picture of shapes: box is (first column, last, first row, last). `sunk`: what is under the ground is not seen."""
    x0, x1, r0, r1 = box; W, H, S = x1 - x0, r1 - r0, sub
    C, R = np.meshgrid((np.arange(W * S) + .5) / S + x0 - .5, (np.arange(H * S) + .5) / S + r0 - .5); P = np.stack([C, np.zeros_like(C), -R], -1).reshape(-1, 3)
    best, who = np.full(len(P), -1e8), np.full(len(P), -1)
    for i, p in enumerate(shapes): t = p.hit(P, D); b = t > best; best[b] = t[b]; who[b] = i
    if sunk: who[(who >= 0) & (P[:, 2] + best * K < 0)] = -1
    idx = np.where(who >= 0)[0]; Q = P[idx] + best[idx][:, None] * D; w = who[idx]; N = np.zeros_like(Q)
    for i, p in enumerate(shapes):
        m = w == i
        if m.any(): N[m] = p.normal(Q[m])
    O = Q + N * .35; shaded, shut = np.zeros(len(idx), bool), np.zeros(len(idx))
    for p in shapes: shaded |= p.hit(O, L) > far
    for d in AROUND:
        h = np.zeros(len(idx), bool)
        for p in shapes: h |= p.hit(O, d) > far
        shut += h / len(AROUND)
    lit = np.clip(N @ L, 0, 1); names = list(stuffs); of = np.array([names.index(p.of) for p in shapes])[w]; own = np.array([p.own for p in shapes])[w]
    # What lies on it where it looks up, and what is drawn on it.
    for i, p in enumerate(shapes):
        m = w == i
        if not m.any(): continue
        if p.marks:
            q = p.local(Q[m]); o = of[m]
            for name, where in p.marks: o = np.where(where(q, N[m]), names.index(name), o)
            of[m] = o
        if p.over: of[m] = np.where((N[m][:, 2] > 1 - p.share + (0 if isinstance(p, Hull) else .07) * np.sin(Q[m][:, 0] * 1.9 + p.own * 40)) & (shut[m] < .62), names.index(p.over), of[m])
    place = {int(k): n for n, k in enumerate(idx)}; out = {}
    for r in range(H):
        for c in range(W):
            k = [place[q] for a in range(S) for b in range(S) if (q := (r * S + a) * W * S + c * S + b) in place]
            if len(k) * 2 < S * S: continue
            o = of[k]; s = np.bincount(o).argmax(); k = [q for q in k if of[q] == s]; u = stuffs[names[s]]
            t = u.base + u.gain * float(lit[k].mean()) - u.dark * float(shaded[k].mean()) * (.5 + .5 * float(shut[k].mean())) - u.shut * float(shut[k].mean()) + u.vary * (float(own[k].mean()) - .5)
            if u.soft and t < u.soft[0]: t = u.soft[0] - (u.soft[0] - t) * u.soft[1]
            out[(r + r0, c + x0)] = (names[s], int(np.clip(round(t), 0, len(u.tones) - 1)), int(w[k[0]]))
    return tidied(out, stuffs) if tidy else out


def shade(shapes, size, way=(-.60, -.34, .72), sub=2):
    """The shade a thing throws on the ground, as all things' in the game falls: to the right and a little toward us. A Sheet of one tone, its origin the thing's foot. For what is hollow, or stands on a broad foot: for the rest the game works it out from the picture."""
    x0, x1, r0, r1 = size; n = np.array(way, F) / np.linalg.norm(way); W, H = (x1 - x0) * sub, (r1 - r0) * sub
    C, R = np.meshgrid((np.arange(W) + .5) / sub + x0 - .5, (np.arange(H) + .5) / sub + r0 - .5); P = np.stack([C, R / K, np.zeros_like(C)], -1).reshape(-1, 3); dark = np.zeros(len(P), bool)
    for p in shapes: dark |= p.hit(P, n) > .2
    dark = dark.reshape(H, W).reshape(r1 - r0, sub, x1 - x0, sub).mean((1, 3)) > .5; o = Sheet(x1 - x0, r1 - r0, -x0, -r0); o.on[:] = dark; o.rgb[dark] = (28, 20, 48); far = np.zeros(dark.shape, int); d = dark.copy()
    for k in range(4):                                                     # (it fades out in flat steps, as all shade does: decision 0262)
        far[d] = k + 1; e = d.copy(); e[1:] &= d[:-1]; e[:-1] &= d[1:]; e[:, 1:] &= d[:, :-1]; e[:, :-1] &= d[:, 1:]; e[0] = e[-1] = False; d = e
    o.alpha = np.array([0, 44, 78, 104, 120])[far]; return o


def tidied(pic, stuffs):
    """A pixel that is alone in its tone among its own takes theirs; and what is white keeps a tone for its edge, or it is lost on white ground."""
    new = {}
    for (r, c), (s, t, w) in pic.items():
        near = [pic[q] for q in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)) if q in pic]; same = [v[1] for v in near if v[0] == s]
        if len(same) >= 3 and t not in same: t = sorted(same)[len(same) // 2]
        e = stuffs[s].edge
        if e is not None and ((r, c - 1) not in pic or (r, c + 1) not in pic or (r - 1, c) not in pic): t = min(t, e)
        new[(r, c)] = (s, t, w)
    return new


def ragged(pic, stuff, seed, share=.42):
    """The lower edge of what has needles or leaves is ragged: a pixel of it hangs down here and there."""
    rng = random.Random(seed); new = dict(pic)
    for (r, c), (s, t, w) in pic.items():
        if s == stuff and (r + 1, c) not in pic and rng.random() < share: new[(r + 1, c)] = (s, max(0, t - 1), w)
    return new


def colours(pic, stuffs): return {k: stuffs[s].tones[t] for k, (s, t, w) in pic.items()}


def sheet(pic, stuffs, pad=1):
    """What the exporters take: a Sheet with its foot where the picture's is, and what of it shines."""
    rs, cs = [r for r, _ in pic], [c for _, c in pic]; r0, c0 = min(rs) - pad, min(cs) - pad; s = Sheet(max(cs) - c0 + 1 + pad, max(rs) - r0 + 1 + pad, -c0, -r0); s.lit = np.zeros(s.on.shape, bool)
    for (r, c), (o, t, w) in pic.items(): s.rgb[r - r0, c - c0] = stuffs[o].tones[t]; s.on[r - r0, c - c0] = True; s.lit[r - r0, c - c0] = stuffs[o].shines
    return s


def board(pics, path, zoom=6, ground=(219, 230, 245), gap=8, high=None, dark=None):
    """For looking: pictures side by side on a flat ground, {(row, column): colour} each, their feet on one line."""
    from PIL import Image
    wide = [(min(c for _, c in p), max(c for _, c in p), min(r for r, _ in p), max(r for r, _ in p)) for p in pics]; W = sum(b - a + gap for a, b, _, _ in wide) + gap; up, dn = -min(w[2] for w in wide) + 4, max(w[3] for w in wide) + 5
    im = Image.new('RGB', (W, up + dn), ground); x = gap
    for p, (a, b, _, _) in zip(pics, wide):
        for (r, c), v in p.items(): im.putpixel((x + c - a, up + r), tuple(int(q) for q in v))
        x += b - a + gap
    im = im.resize((im.width * zoom, im.height * zoom), 0); im.save(path); return im.size
