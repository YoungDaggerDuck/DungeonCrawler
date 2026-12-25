# Things that grew, or live, seen the game's way (23 December 2026; the owner, of the old cherry: "make it not many shapes - ONE COHERENT NICE TWISTED TRUNK", and of the fox that it "went a little too fast"). block.py builds of cubes, which is right for what was made with a saw; a trunk, a fox has no parts and no edges. So it is given here as one
# surface: a function that says of every place how far it lies from the thing's skin, less than nothing inside it. Limbs run into one another (`join`), a trunk turns round itself. This looks at it as the game does (docs/art/view.md: the ground true to the ground, a height straight up the screen), nine looks to a pixel, lights it from the upper left, and
# gives a tone of its own ramp to each pixel that is more than half covered: few tones, a clean edge, no lone pixels.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import EAST, FILL, SOUTH, SUN, F  # noqa: E402
from kit import Sheet  # noqa: E402

LOOK = np.array([0, -1, -1], F) / np.sqrt(2)                                    # the way one looks: a step down is a step to the north


# ------------------------------------------------------------------------------------------------------------ shapes: how far a place lies from them

def join(a, b, k=2.0):
    """Two shapes that run into one another over about `k` pixels."""
    q = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1); return b + (a - b) * q - k * q * (1 - q)


def limb(p, a, b):
    """A limb from `a` to `b`, each (x, y, z, how thick)."""
    a, b = np.asarray(a, F), np.asarray(b, F); d = b[:3] - a[:3]; q = [p[i] - a[i] for i in range(3)]; u = np.clip((q[0] * d[0] + q[1] * d[1] + q[2] * d[2]) / max(1e-6, float(d @ d)), 0, 1); return np.sqrt((q[0] - d[0] * u) ** 2 + (q[1] - d[1] * u) ** 2 + (q[2] - d[2] * u) ** 2) - (a[3] + (b[3] - a[3]) * u)


def limbs(p, points, k=1.5):
    d = limb(p, points[0], points[1])
    for a, b in zip(points[1:], points[2:]): d = join(d, limb(p, a, b), k)
    return d


def egg(p, c, r):
    """A round body about `c`, as wide, deep and high as `r`."""
    q = [(p[i] - c[i]) / r[i] for i in range(3)]; n = np.sqrt(q[0] ** 2 + q[1] ** 2 + q[2] ** 2) + 1e-6; m = np.sqrt((q[0] / r[0]) ** 2 + (q[1] / r[1]) ** 2 + (q[2] / r[2]) ** 2) + 1e-6; return n * (n - 1) / m


# ------------------------------------------------------------------------------------------------------------ seeing

def seen(f, w, back, front, high, tones, dress=None, fine=3, base=1.30, sun=2.75, fill=1.45, close=1.5, shade=0.40, cast=True, steps=70, least=0.5, stride=0.9, around=None):
    """
    The picture of `f(x, y, z)`: places as in block.py, x east from the middle, y south (0 its foot), z up; it reaches `back` north, `front` south and `high` up. `tones` its ramp; `dress(x, y, z, n)` gives for each place seen how much lighter or darker it is, and may give another ramp too: (tone, which ramp of `tones`).
    A sheet with its origin at the foot, `cast` its shadow, `n` and `at` for whoever paints on it. `around`, if there is one, is what stands in its light and hems it in, itself included: the head over a body that is drawn without it.
    """
    g = around or f; rows = back + front + high; oy = back + high; W, H = w * fine, rows * fine; xs = (np.arange(W) + 0.5) / fine - w / 2; rs = (np.arange(H) + 0.5) / fine - oy; R_, X = np.meshgrid(rs, xs, indexing="ij"); X, R_ = X.ravel().astype(F), R_.ravel().astype(F)
    top = np.full(X.shape, float(high), F); z = np.minimum(top, front - R_); live = np.nonzero(z > 0)[0]; hit = np.zeros(X.shape, bool)
    for _ in range(steps):
        if not len(live): break
        d = f(X[live], R_[live] + z[live], z[live]); near = d < 0.06; hit[live[near]] = True; z[live] -= np.maximum(d, 0.04) * stride / np.sqrt(2); live = live[~near & (z[live] > 0) & (R_[live] + z[live] > -back - 2)]
    i = np.nonzero(hit)[0]; s = Sheet(w, rows, w // 2, oy); s.cast = None; s.glow = None
    if not len(i): return s
    x, zz = X[i], np.maximum(z[i], 0.02); y = R_[i] + zz; e = 0.35; n = np.stack([f(x + e, y, zz) - f(x - e, y, zz), f(x, y + e, zz) - f(x, y - e, zz), f(x, y, zz + e) - f(x, y, zz - e)], 1); n /= np.maximum(np.linalg.norm(n, axis=1), 1e-6)[:, None]
    dark = np.zeros(len(i), F); px, py, pz = x + n[:, 0] * 0.9, y + n[:, 1] * 0.9, zz + n[:, 2] * 0.9                               # what stands in its light
    for k in range(1, 15): t = 1.1 * k; d = g(px + SUN[0] * t, py + SUN[1] * t, pz + SUN[2] * t); dark = np.maximum(dark, np.clip(0.9 - d / (0.10 * t + 0.2), 0, 1))
    hem = np.zeros(len(i), F)                                                                                                       # how closely it is hemmed in; the ground hems it in too
    for t, k in ((1.5, 0.34), (3.0, 0.33), (5.5, 0.33)): d = np.minimum(g(x + n[:, 0] * t, y + n[:, 1] * t, zz + n[:, 2] * t), np.maximum(zz + n[:, 2] * t, 0)); hem += k * np.clip(1 - d / t, 0, 1)
    tone = base + sun * np.maximum(n @ SUN.astype(F), 0) * (1 - (1 - shade) * dark) + fill * np.maximum(n @ FILL.astype(F), 0) - close * hem; which = np.zeros(len(i), int)
    if dress is not None:
        q = dress(x, y, zz, n)
        if isinstance(q, tuple): tone, which = tone + q[0], np.broadcast_to(q[1], tone.shape).astype(int)
        else: tone = tone + q
    # nine looks make a pixel: it is there if half of them met something, its tone is theirs on the whole, its ramp the one most of them saw
    jj, ii = np.divmod(i, W); cell = (jj // fine) * w + ii // fine; n_ = rows * w; cover = np.bincount(cell, minlength=n_) / fine ** 2; total = np.bincount(cell, tone, minlength=n_) / np.maximum(np.bincount(cell, minlength=n_), 1); many = isinstance(tones, (list, tuple)) and np.asarray(tones[0]).ndim == 2; ramps = [np.asarray(r, F) for r in tones] if many else [np.asarray(tones, F)]; votes = np.stack([np.bincount(cell, which == k, minlength=n_) for k in range(len(ramps))]); kind = votes.argmax(0).reshape(rows, w)
    on = (cover > least).reshape(rows, w); T = np.where(on, total.reshape(rows, w), -9); K = np.round(T).astype(int)
    for _ in range(2):                                                                                                              # no lone pixels
        P = np.pad(K, 1, mode="constant", constant_values=-99); O = np.pad(on, 1); Q = np.pad(kind, 1, constant_values=-1); N = [(P[1 + a:rows + 1 + a, 1 + b:w + 1 + b], O[1 + a:rows + 1 + a, 1 + b:w + 1 + b] & (Q[1 + a:rows + 1 + a, 1 + b:w + 1 + b] == kind)) for a, b in ((-1, 0), (1, 0), (0, -1), (0, 1))]; same = sum((v == K) & o for v, o in N); there = sum(o for _, o in N); V = np.sort(np.stack([np.where(o, v, K) for v, o in N]), 0)[1]; lone = on & (there >= 3) & (same == 0); K[lone] = V[lone]
    s.on[:] = on
    for k, r in enumerate(ramps): m = on & (kind == k); s.rgb[m] = r[np.clip(K[m], 0, len(r) - 1)]
    s.kind = kind; s.tone = K; s.value = np.where(on, total.reshape(rows, w), 0.0); s.near = np.where(on, (np.bincount(cell, y, minlength=n_) / np.maximum(np.bincount(cell, minlength=n_), 1)).reshape(rows, w), -999)                                             # how far south what is seen there lies, so that an eye is drawn only where one would see it
    if cast:
        gx, gy, gz = np.meshgrid(np.arange(w) - w / 2 + 0.5, np.arange(back + front) - back + 0.5, np.arange(0, high, 1.0) + 0.5, indexing="ij"); inside = f(gx.ravel().astype(F), gy.ravel().astype(F), gz.ravel().astype(F)).reshape(gx.shape) < 0; a, b, c = np.nonzero(inside); cw, ch = w + int(EAST * high) + 4, rows + int(SOUTH * high) + 4; m = np.zeros((ch, cw), bool); u, v = np.round(a + EAST * (c + 0.5)).astype(int), np.round(b - back + 0.5 + SOUTH * (c + 0.5) - 0.5 + oy).astype(int); ok = (u >= 0) & (u < cw) & (v >= 0) & (v < ch); m[v[ok], u[ok]] = True; m[1:-1] |= m[:-2] & m[2:]; m[:, 1:-1] |= m[:, :-2] & m[:, 2:]; s.cast = m
    return s
