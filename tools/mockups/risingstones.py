#!/usr/bin/env python3
"""
Stones that dig themselves up out of the ground: what comes of Old Stone's Tooth's third stroke (decision 0245; the owner, 30 December 2026: "more 3d looking stones popping ACTUALLY up of the ground. So they fucking DIG OUT OF THE GROUND coming up clean - but
then their shape is a tad simpler closer to our stones", and of the tries shown to him "Stone 1 but add one more stone/range in the end").

Round, as the game's own rocks are: a few broad sides, each one flat tone, a little light where the top turns over. The ground lifts and breaks round each, plates of the floor and earth; it comes up through it a little too high, settles, and what lay on it
slides off, until it stands clean; then it goes down again and the ground closes. All of it stands in space and is looked at exactly, so what is under the ground is not seen. The plates and the earth are of the ground's own colour, which the game gives them.

    python3 -W ignore tools/mockups/risingstones.py out.png        a look at them; export_stones.py writes them out
"""

import math
import sys

import numpy as np
from PIL import Image

def R(*h): return np.array([[int(q[i:i + 2], 16) for i in (0, 2, 4)] for q in " ".join(h).split()], float)
STONE = R("372d3e 4d4256 685c72 84788e 9f94a5 bbb1be d5ccd6")
SUN = np.array([-.52, -.34, .78]); SUN /= np.linalg.norm(SUN); VIEW = np.array([0, .62, .78]); VIEW /= np.linalg.norm(VIEW); UP = .80; FLAT = .72
GROUND = {}

# The four of a stroke, nearest first: how broad, how high, and its number.
ROW = ((6.6, 10.5, 5), (7.8, 12.5, 7), (8.8, 14.5, 11), (9.6, 16.0, 23))
# The moments of one that are written out, in sixtieths of a second since its ground first moved: it stands from the 26th to the 42nd.
TIMES = tuple(range(0, 26, 2)) + (30,) + tuple(range(43, 57, 2))

def smooth(v): v = min(max(v, 0), 1); return v * v * (3 - 2 * v)
def out(v): v = min(max(v, 0), 1); return 1 - (1 - v) ** 3
class Lump:
    """Something round: how broad, how high; its sides (`sides` ways they face), and what it is of."""
    def __init__(s, r, high, seed, ramp, fine=True):
        g = np.random.default_rng(seed); s.r, s.high, s.ramp = r, high, ramp; n = int(18 + 9 * r); th, ph = np.meshgrid(np.linspace(0, 2 * np.pi, n * 3, endpoint=False), np.linspace(0, np.pi, n + 8), indexing='ij'); p = .80
        w = 1 + .10 * np.sin(2 * th + g.uniform(0, 6)) + .07 * np.sin(3 * th + g.uniform(0, 6)) + .05 * np.sin(2 * ph + g.uniform(0, 6)) * np.sin(th + g.uniform(0, 6)); f = lambda v: np.sign(v) * np.abs(v) ** p; x, y, z = f(np.cos(th)) * f(np.sin(ph)) * w, f(np.sin(th)) * f(np.sin(ph)) * w, f(np.cos(ph)); lean = g.uniform(-.10, .10); s.P = np.stack([(x + lean * z) * r, y * r * .92, z], -1).reshape(-1, 3); N = np.stack([np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph) * r / max(high, .1) * 1.2], -1).reshape(-1, 3); N /= np.linalg.norm(N, axis=1, keepdims=True)
        a0 = g.uniform(0, 6.28); W = [(.06, -.05, 1.0)]
        if fine:
            for k in range(3): a = a0 + 2.094 * k + g.uniform(-.35, .35); e = g.uniform(.55, .85); W.append((math.sqrt(1 - e * e) * math.cos(a), math.sqrt(1 - e * e) * math.sin(a), e))
            for k in range(5): a = a0 + .7 + 1.257 * k + g.uniform(-.3, .3); W.append((math.cos(a), math.sin(a), g.uniform(-.05, .22)))
        else:
            for k in range(4): a = a0 + 1.571 * k; W.append((.9 * math.cos(a), .9 * math.sin(a), .35))
        W = np.array(W); W /= np.linalg.norm(W, axis=1, keepdims=True); s.side = (N @ W.T).argmax(1); s.W = W; s.N = N
def draw(lumps, S=64, deep=0.0):
    """Lumps that stand in and on the ground: (what, x, y, how high its middle is over the ground, how large). What is under the ground is not seen."""
    cz = np.full((S, S), -1e9); rgb = np.zeros((S, S, 3)); on = np.zeros((S, S), bool); who = np.full((S, S), -1); side = np.full((S, S), -1); high = np.zeros((S, S)); c = S // 2
    for q, (l, x, y, z0, size) in enumerate(lumps):
        P = l.P * np.array([size, size, size * l.high]) + np.array([x, y, z0]); ok = P[:, 2] >= -.05; P, sd = P[ok], l.side[ok]
        if not len(P): continue
        u, v = P[:, 0], P[:, 1] * FLAT - P[:, 2] * UP; i, j = np.floor(v + .5).astype(int) + c, np.floor(u + .5).astype(int) + c; near = P[:, 1] * VIEW[1] + P[:, 2] * VIEW[2]; o = np.argsort(near, kind='stable'); i, j, near, sd, h = i[o], j[o], near[o], sd[o], P[o, 2]; m = (i >= 0) & (i < S) & (j >= 0) & (j < S)
        a = np.full((S, S), -1e9); b = np.full((S, S), -1); hh = np.zeros((S, S)); a[i[m], j[m]] = near[m]; b[i[m], j[m]] = sd[m]; hh[i[m], j[m]] = h[m]; win = a > cz; cz = np.where(win, a, cz); who = np.where(win, q, who); side = np.where(win, b, side); high = np.where(win, hh, high); on |= win & (a > -1e8)
    tone = np.zeros((S, S))
    for q, (l, *_) in enumerate(lumps):
        t = 1.55 + 3.3 * np.clip(l.W @ SUN, -.12, 1) + .45 * np.clip(l.W[:, 2], 0, 1); m = who == q; n = len(l.ramp); tone[m] = (t[side[m]] / 6 * (n - 1) if n != 7 else t[side[m]])
    # one line of light where a side turns over from the top toward the shade, a seam where one stands before another, a darker foot
    sh = lambda a, dy, dx, f: np.pad(a, 1, constant_values=f)[1 + dy:S + 1 + dy, 1 + dx:S + 1 + dx]
    turn = on & (sh(who, 1, 0, -1) == who) & (sh(side, 1, 0, -1) != side) & (sh(tone, 1, 0, 0) < tone - .6); big = np.array([l.r > 4 for (l, *_) in lumps] + [False])[who]; tone = np.where(turn & big, tone + .55, tone)
    tone = np.where(on & big & (high < 1.7), tone - 1.0, tone); tone = np.where(on & (sh(who, 0, -1, -1) != who) & (sh(who, 0, -1, -1) >= 0) & (sh(cz, 0, -1, -1e9) > cz + 1), tone - .8, tone)
    index = np.full((S, S), -1)
    for q, (l, *_) in enumerate(lumps): m = who == q; t = np.clip(np.round(tone[m]), 0, len(l.ramp) - 1).astype(int); rgb[m] = l.ramp[t]; index[m] = {'stone': 0, 'floor': 10, 'earth': 20}[l.stuff] + t
    class S_: pass
    s = S_(); s.on, s.rgb, s.ox, s.oy, s.index = on, rgb, c, c, index; return s
_l = {}
def lump(*k):
    if k not in _l: r, h, seed, stuff, fine = k; _l[k] = Lump(r, h, seed, STONE if stuff == 'stone' else np.clip(np.array(GROUND.get('floor', (104, 94, 104)), float) * np.array(dict(floor=(.62, .84, 1.06, 1.26), earth=(.44, .60, .78, .96))[stuff])[:, None] * (np.array([1.08, .94, .86]) if stuff == 'earth' else 1), 0, 255), fine); _l[k].stuff = stuff
    return _l[k]
def moment(t, r, high, seed, rate=1.0):
    """One stone, `t` ticks after the ground first moved: to 5 the ground lifts and breaks, to 10 the stone comes through and up, a little too high, to 14 it settles with the earth sliding off it, it stands clean to 42, and to 56 it goes down and the ground closes."""
    g = np.random.default_rng(900 + seed); L = []; up = 0 if t < 4 else 1.12 * out((t - 4) / 6) if t < 10 else 1.12 - .12 * smooth((t - 10) / 4) if t < 42 else 1 - smooth((t - 42) / 13) ** 1.3; heave = smooth((t + 1) / 5) if t < 42 else 1 - smooth((t - 46) / 12); m = 8 if r > 6 else 7
    # the earth it stands in, and the plates of the floor it has pushed aside: a ring, low, broken
    for k in range(m):
        a = 2 * math.pi * (k + .35 * g.random()) / m; q = r * g.uniform(.30, .44); far = r * (.70 + .46 * heave) * g.uniform(.94, 1.08); z = q * (-.95 + .95 * heave * g.uniform(.7, 1.0)); L.append((lump(1.0, 1.0, int(g.integers(3, 60)), 'floor' if k % 3 else 'earth', False), far * math.cos(a), far * math.sin(a) * .95, z, q))
    if up > .02: L.append((lump(r, high, seed, 'stone', True), 0, 0, (up - 1) * high * 1.02 + .0, 1.0))
    if 0 < up and 4 <= t < 17:                                                                                # what lay on it, and slides off
        for k in range(6):                                                                                    # (never two side by side in front, one as fast as the other: they were eyes)
            a = 2 * math.pi * (k + .52 + .3 * g.random()) / 6; s = min(1, (t - 4) / 13 * (.84 + .32 * (k * 5 % 6) / 5)); far = r * (.30 + 1.05 * s ** 1.3); z = up * high * (1.0 - .9 * max(0, s - .25) ** 1.6 * 1.6) - .5
            if z > -.5: L.append((lump(1.0, 1.0, 70 + k, 'earth', False), far * math.cos(a), far * math.sin(a), z, 1.7 - .7 * s))
    if 4 <= t < 26:                                                                                           # what flies
        for k in range(8):
            a = 2 * math.pi * (k + .7 * g.random()) / 8; s = (t - 4) / 60; far = r * .8 + (46 + 40 * g.random()) * s; z = 4 + (105 + 60 * g.random()) * s - 430 * s * s
            if z > -.5: L.append((lump(1.0, 1.0, 80 + k, 'floor' if k % 2 else 'earth', False), far * math.cos(a), far * math.sin(a), z, 1.25 if k % 3 else 1.8))
    return draw(L)
def lay(ground, s, x, y):
    ys, xs = np.nonzero(s.on); H, W = ground.shape[:2]; shade = np.zeros((H, W), bool); low = s.on & (np.arange(s.on.shape[0])[:, None] > s.oy - 8)
    for q in range(1, 5): a, b = np.nonzero(low); a, b = a + y - s.oy + (q + 1) // 2, b + x - s.ox + q; ok = (a >= 0) & (a < H) & (b >= 0) & (b < W); shade[a[ok], b[ok]] = True
    ground[shade] *= .68; a, b = ys + y - s.oy, xs + x - s.ox; ok = (a >= 0) & (a < H) & (b >= 0) & (b < W); ground[a[ok], b[ok]] = s.rgb[ys[ok], xs[ok]]
if __name__ == "__main__":
    GROUND["floor"] = (112, 99, 108); Z = 5; S = 52; W = np.zeros((len(ROW) * S, len(TIMES) * S, 3)) + np.array(GROUND["floor"])
    for r, (rad, high, seed) in enumerate(ROW):
        for c, t in enumerate(TIMES): g = np.zeros((S, S, 3)) + np.array(GROUND["floor"]); lay(g, moment(t, rad, high, seed), S // 2, S // 2 + 9); W[r * S:r * S + S, c * S:c * S + S] = g
    Image.fromarray(np.clip(W, 0, 255).astype(np.uint8)).resize((W.shape[1] * Z // 2, W.shape[0] * Z // 2), 0).save(sys.argv[1])
