# What is large and of very many parts (a whole skeleton) is looked at as far/space.py looks at a thing, in the same light and the same tones, but each part is asked only of the rays that pass near it. And of each pixel it also says over which row of the ground the place it shows lies, so that a great thing can be cut into the tiles it stands on, each part behind and before what stands beside it.

import itertools
import math

import numpy as np
from space import AROUND, D, F, Hull, K, L, Limb, Round, tidied


def balls(p):
    """Rounds that hold all of a shape."""
    if isinstance(p, Limb): return p.balls
    if isinstance(p, Round): return [(p.c, float(p.size.max()))]
    far = 0
    for a, b, c in itertools.combinations(range(len(p.d)), 3):
        M = p.n[[a, b, c]]
        if abs(np.linalg.det(M)) < 1e-6: continue
        q = np.linalg.solve(M, p.d[[a, b, c]])
        if (p.n @ q <= p.d + 1e-6).all(): far = max(far, float(np.linalg.norm(q)))
    return [(p.c, far)]


def frame(way):
    w = way / np.linalg.norm(way); u = np.cross(w, (0, 0, 1.) if abs(w[2]) < .9 else (1., 0, 0)); u /= np.linalg.norm(u); return u, np.cross(w, u)


def near(shapes, O, way):
    """For each shape, which of the rays from places that go that way pass near it."""
    u, v = frame(way); a, b = O @ u, O @ v; cell = 8.; ga, gb = np.floor(a / cell).astype(int), np.floor(b / cell).astype(int); order = {}
    key = (ga - ga.min()) * 100000 + (gb - gb.min()); at = np.argsort(key, kind="stable"); ks = key[at]; cuts = np.flatnonzero(np.diff(ks)) + 1; starts = np.concatenate([[0], cuts]); ends = np.concatenate([cuts, [len(ks)]])
    for s, e in zip(starts, ends): order[int(ks[s])] = at[s:e]
    a0, b0 = ga.min(), gb.min(); out = []
    for p in shapes:
        cells = set()
        for c, r in p.held:
            x, y = c @ u, c @ v
            for i in range(int(math.floor((x - r) / cell)), int(math.floor((x + r) / cell)) + 1):
                for j in range(int(math.floor((y - r) / cell)), int(math.floor((y + r) / cell)) + 1): cells.add((i - a0) * 100000 + (j - b0))
        idx = [order[k] for k in cells if k in order]; out.append(np.concatenate(idx) if idx else np.zeros(0, int))
    return out


def struck(shapes, O, way, far):
    hit = np.zeros(len(O), bool)
    for p, idx in zip(shapes, near(shapes, O, way)):
        idx = idx[~hit[idx]]
        if len(idx): hit[idx] |= p.hit(O[idx], way) > far
    return hit


def see(shapes, stuffs, box, sub=2, far=.6):
    """A picture of shapes (space.see), and for each of its pixels the row of the ground that lies under it: {(row, column): (stuff, tone, shape, ground)}."""
    for p in shapes: p.held = balls(p)
    x0, x1, r0, r1 = box; W, H, S = x1 - x0, r1 - r0, sub
    C, R = np.meshgrid((np.arange(W * S) + .5) / S + x0 - .5, (np.arange(H * S) + .5) / S + r0 - .5); P = np.stack([C, np.zeros_like(C), -R], -1).reshape(-1, 3)
    best, who = np.full(len(P), -1e8), np.full(len(P), -1)
    for i, (p, idx) in enumerate(zip(shapes, near(shapes, P, D))):
        if len(idx): t = p.hit(P[idx], D); b = t > best[idx]; best[idx[b]] = t[b]; who[idx[b]] = i
    who[(who >= 0) & (P[:, 2] + best * K < 0)] = -1
    idx = np.where(who >= 0)[0]; Q = P[idx] + best[idx][:, None] * D; w = who[idx]; N = np.zeros_like(Q)
    for i in np.unique(w): m = w == i; N[m] = shapes[i].normal(Q[m])
    O = Q + N * .35; shaded = struck(shapes, O, L, far); shut = sum(struck(shapes, O, d, far).astype(float) for d in AROUND) / len(AROUND)
    lit = np.clip(N @ L, 0, 1); names = list(stuffs); of = np.array([names.index(p.of) for p in shapes])[w]; own = np.array([p.own for p in shapes])[w]
    for i in np.unique(w):
        p = shapes[i]; m = w == i
        if p.marks:
            q = p.local(Q[m]); o = of[m]
            for name, where in p.marks: o = np.where(where(q, N[m]), names.index(name), o)
            of[m] = o
        if p.over: of[m] = np.where((N[m][:, 2] > 1 - p.share + (0 if isinstance(p, Hull) else .07) * np.sin(Q[m][:, 0] * 1.9 + p.own * 40)) & (shut[m] < .62), names.index(p.over), of[m])
    place = np.full(len(P), -1); place[idx] = np.arange(len(idx)); out = {}; grid = place.reshape(H * S, W * S)
    for r in range(H):
        for c in range(W):
            k = grid[r * S:(r + 1) * S, c * S:(c + 1) * S].ravel(); k = k[k >= 0]
            if len(k) * 2 < S * S: continue
            o = of[k]; s = np.bincount(o).argmax(); k = k[o == s]; u = stuffs[names[s]]
            t = u.base + u.gain * float(lit[k].mean()) - u.dark * float(shaded[k].mean()) * (.5 + .5 * float(shut[k].mean())) - u.shut * float(shut[k].mean()) + u.vary * (float(own[k].mean()) - .5)
            out[(r + r0, c + x0)] = (names[s], int(np.clip(round(t), 0, len(u.tones) - 1)), int(w[k[0]]), float(Q[k][:, 1].mean() * K))
    plain = tidied({k: v[:3] for k, v in out.items()}, stuffs); return {k: (*plain[k], out[k][3]) for k in out}


def shade(shapes, box, way=(-.60, -.34, .72), sub=2):
    """Which pixels of the ground lie in the shade of it, and how dark: four flat steps from its edge in (decision 0262)."""
    x0, x1, r0, r1 = box; n = np.array(way, F) / np.linalg.norm(way); W, H = (x1 - x0) * sub, (r1 - r0) * sub
    C, R = np.meshgrid((np.arange(W) + .5) / sub + x0 - .5, (np.arange(H) + .5) / sub + r0 - .5); P = np.stack([C, R / K, np.zeros_like(C)], -1).reshape(-1, 3)
    dark = struck(shapes, P, n, .2).reshape(H, W).reshape(r1 - r0, sub, x1 - x0, sub).mean((1, 3)) > .5; far = np.zeros(dark.shape, int); d = dark.copy()
    for k in range(4):
        far[d] = k + 1; e = d.copy(); e[1:] &= d[:-1]; e[:-1] &= d[1:]; e[:, 1:] &= d[:, :-1]; e[:, :-1] &= d[:, 1:]; e[0] = e[-1] = False; d = e
    return {(r + r0, c + x0): int(far[r, c]) for r, c in zip(*np.nonzero(far))}
