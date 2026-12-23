# Bushes one looks down on (23 December 2026; the owner, of the fourth round of the Blushgrove: "I LOVE THE LEAVES - but better 3D near top"). The leaves are greenery.py's, one for one, laid from the back to the front as they were, so that each keeps its lit upper edge. What is new is what they lie on: the bush is given as a shape (solid.py), looked at as the game looks,
# and all of it, leaves and what lies between them, is lit as that shape is. So its top is broad and lies in the light, its side falls into its own shade, where two bushes meet it is dark, and along its back stand the tips of leaves and no rim.
#
#   python3 -W ignore tools/mockups/leafy.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import greenery as N  # noqa: E402
from kit import h  # noqa: E402
from solid import egg, join, seen  # noqa: E402


def skin(f, w, back, front, high):
    """What of a shape is seen at each pixel: its picture (`.value`, how light it lies), which way it faces there (east, south, up), how high it is, and the row its foot is on."""
    rows = back + front + high; oy = back + high; acc = [np.zeros(rows * w) for _ in range(5)]
    def note(x, y, z, n):
        c = np.clip(np.floor(y - z + oy).astype(int), 0, rows - 1) * w + np.clip(np.floor(x + w / 2).astype(int), 0, w - 1)
        for k, v in enumerate((n[:, 0], n[:, 1], n[:, 2], z, np.ones(len(x)))): acc[k] += np.bincount(c, v, minlength=rows * w)
        return 0.0
    s = seen(f, w, back, front, high, N.G["leaf"], note, fine=2, base=0.0, sun=2.6, fill=0.8, close=1.6, shade=0.55); c = np.maximum(acc[4], 1); nx, ny, nz, zs = [(a / c).reshape(rows, w) for a in acc[:4]]; long = np.maximum(np.sqrt(nx ** 2 + ny ** 2 + nz ** 2), 1e-6); return s, nx / long, ny / long, zs, oy


def tips(on, oy, seed, apart=4.0, out=0.3):
    """Places along the upper edge of a shape where a leaf stands out past it, and which way it points."""
    H, W = on.shape; pad = np.pad(on, 2); edge = [(a, b) for a in range(H) for b in range(W) if on[a, b] and not (pad[a + 1, b + 2] and pad[a + 2, b + 1] and pad[a + 2, b + 3])]; k = []
    for i in np.random.default_rng(seed + 900).permutation(len(edge)):
        a, b = edge[i]
        if any(np.hypot(a - c, b - d) <= apart for c, d, *_ in k): continue
        A, B = slice(max(0, a - 4), a + 5), slice(max(0, b - 4), b + 5); yy, xx = np.nonzero(on[A, B]); dy, dx = (a - A.start) - yy.mean(), (b - B.start) - xx.mean(); long = np.hypot(dx, dy) + 1e-6; k.append((a, b, dx / long, dy / long))
    return [(b - W // 2 + 0.5 + dx * out, oy - a - dy * out, "u" if abs(dx) < 0.38 else "ul" if dx < 0 and dy < -0.35 else "ur" if dx > 0 and dy < -0.35 else "l" if dx < 0 else "r") for a, b, dx, dy in k if dy < 0.45]


def leafy(f, w, back, front, high, seed=0, step=(4.6, 3.3), mid=1.62, least=-1.35, most=1.15, foot=1.6):
    """A bush of any shape: a greenery.Plant that may still be given flowers, `.cast` its shadow. `mid`: what light leaves a leaf as it is."""
    s, nx, ny, zs, oy = skin(f, w, back, front, high); on = s.on.copy(); H, W = on.shape; p = N.Plant(W, H, H - oy); p.lay(on, np.full(on.shape, 1.95, np.float32)); L = [(y + 1.5, name, x, y, 0.0) for x, y, name in tips(on, oy, seed) if y > foot + 3]
    for q in range(int(H / step[1]) + 1):
        for i in range(int(W / step[0]) + 2):
            x, y = (i + 0.5 * (q % 2)) * step[0] + 1.3 * (h(i, q, seed + 1) - 0.5), q * step[1] + 1.1 * (h(i, q, seed + 2) - 0.5); a, b = int(round(y)), int(round(x)); k = int(4 * h(i, q, seed + 3))
            if not (0 <= a < H and 0 <= b < W and on[a, b]) or zs[a, b] < foot + 1.6: continue
            L.append((oy - y, "l" if nx[a, b] < -0.62 else "r" if nx[a, b] > 0.62 else ("ul", "u", "ur", "f")[k] if ny[a, b] < -0.35 else ("f", "f", "l", "r")[k], x - W // 2 + 0.5, oy - y, 0.40 * (h(i, q, seed + 4) - 0.5)))
    for (_, name, x, y, light) in sorted(L, key=lambda q: -q[0]):
        rows = N.SPRIG[name]; M, T = np.zeros_like(p.on), np.zeros_like(p.t); a0, b0 = int(round(p.oy - y - len(rows) / 2)), int(round(p.ox + x - len(rows[0]) / 2))
        for b, row in enumerate(rows):
            for a, c in enumerate(row):
                if c != "." and 0 <= a0 + b < H and 0 <= b0 + a < W: M[a0 + b, b0 + a] = True; T[a0 + b, b0 + a] = dict(b=4.75, l=3.85, m=2.95)[c] + light
        p.lay(M, T, 0, 1.95, True)
    lit, known = np.where(on, np.clip(s.value - mid, least, most), 0.0), on.astype(float)                                          # the light of the shape, carried a little past its edge to the leaves that stand out there
    for _ in range(3):
        P, Q = np.pad(lit * known, 1), np.pad(known, 1); D = [(1 + a, 1 + b) for a in (-1, 0, 1) for b in (-1, 0, 1)]; n = sum(Q[a:H + a, b:W + b] for a, b in D); v = sum(P[a:H + a, b:W + b] for a, b in D); new = (known == 0) & (n > 0); lit[new] = v[new] / n[new]; known[new] = 1
    p.t[p.on] = np.clip(p.t[p.on] + lit[p.on], 0.2, 5.4); low = on & (zs < foot); p.t[low] = np.minimum(p.t[low], 0.8); p.cast = s.cast; return p


KINDS = {0: ("leaf", None), 1: ("deep", None), 6: ("leaf", N.ROSE), 7: ("deep", N.ROSE), 8: ("deep", N.WHITE), 9: ("leaf", N.WHITE)}


def bush(seed=0, wide=1.0):
    """A bush, a tile across: greenery's of the same number, by its greens and its flowers."""
    pal, bloom = KINDS.get(seed, KINDS[0]); f = lambda x, y, z: join(egg((x, y, z), (0, -5.0, 6.6), (7.7 * wide, 6.0, 6.2)), egg((x, y, z), (0, -4.4, 2.6), (6.4 * wide, 4.6, 3.8)), 2.0); p = leafy(f, 40, 16, 6, 20, seed, step=(4.5, 3.2))
    for k, (x, y) in enumerate(((-3.4, 14.0), (2.4, 14.8), (-5.6, 10.4), (5.2, 11.0), (0.0, 11.0), (-2.8, 7.4), (3.2, 7.4))):
        if bloom is not None and k != 2 + seed % 4: p.stamp([".a.", "aeb", ".b."] if k % 3 else [".aa.", "aeeb", ".bb."], x * wide + 1.6 * (h(k, 40, seed) - 0.5), y + 1.4 * (h(k, 41, seed) - 0.5), dict(a=5.0, b=3.4, e=3.0), 1, 2)
    s = p.rim().sheet(N.G[pal], bloom if bloom is not None else N.G[pal], N.SUN); s.cast, s.deep, s.glow = p.cast, None, None; return s


def hedge(n, seed=0):
    """Bushes side by side, `n` tiles of them, each a round back of its own, grown together."""
    w = n * 16
    def f(x, y, z):
        d = None
        for i in range(n): c = -w / 2 + 8 + 16 * i + 0.8 * (h(i, 1, seed + 50) - 0.5); tall = 6.4 + 0.7 * (h(i, 2, seed + 50) - 0.5); e = join(egg((x, y, z), (c, -6.0, tall * 0.92), (9.0, 6.4, tall)), egg((x, y, z), (c, -5.0, 2.8), (8.6, 5.4, 4.2)), 2.0); d = e if d is None else join(d, e, 2.0)
        return d
    return leafy(f, w + 18, 18, 6, 20, seed)


if __name__ == "__main__":
    from blushgrove_stress import DAY, FRONT, ground, lay
    from garden import tea_row
    from wonderkit import Image
    W, H = 184, 112; put = [(FRONT, 12, 34), (tea_row(5, 0), 66, 34), (tea_row(5, 3), 66, 68), (tea_row(5, 1, 2), 66, 102)] + [(N.of("Bush", k), 124 + 19 * i, 30) for i, k in enumerate((6, 7, 8))] + [(bush(k), 124 + 19 * (i % 3), 62 + 32 * (i // 3)) for i, k in enumerate((6, 7, 8, 9, 0, 1))]
    im = lay(ground(W, H), np.ones((H, W, 3), np.float32) * DAY, put); Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).resize((W * 8, H * 8), 0).save(sys.argv[1])
