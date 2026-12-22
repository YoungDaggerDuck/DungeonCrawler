# The game's view, as a tool (22 December 2026, the owner: "we for sure need to keep the top down and semi 3d (look rather than actual 3d) in
# mind"). A thing is described by plain solids standing on the ground, and this draws them as the game sees them: from above and a little from
# the south. What comes out is a picture in a few flat tones, with the edges a pixel artist would draw.
#
# The numbers are measured from the references (docs/art/view.md):
#   - what lies on the ground is as it is: a round thing on the floor is round;
#   - a height goes straight up the screen, a pixel to a pixel;
#   - the top of a standing thing is `depth` as deep as it is wide: 0.8 (a pillar of the references 0.84, a short one 0.73, an urn 0.65), and 1 for what is
#     three tiles or more, which must lie true on the tiles;
#   - light comes from the upper left: tops brightest, then west sides, fronts in the middle, east sides darkest; a pale line runs round every top.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, hexc, ramp  # noqa: E402,F401

LIGHT = np.array([-0.45, 0.30, 0.84])


def hashes(a, b, seed=0):
    """kit.h for whole arrays."""
    a, b = np.asarray(a).astype(np.int64), np.asarray(b).astype(np.int64)
    n = (a * 374761393 + b * 668265263 + seed * 1274126177) & 0xFFFFFFFF
    n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
    n = ((n ^ (n >> 16)) * 2246822519) & 0xFFFFFFFF
    return ((n ^ (n >> 15)) & 0xFFFFFF) / 0x1000000


def field(x, y, size, seed=0):
    """A smooth field from 0 to 1 over whole arrays, lumps about `size` across."""
    X, Y = np.asarray(x) / size, np.asarray(y) / size
    i, j = np.floor(X), np.floor(Y)
    a, b = X - i, Y - j
    a, b = a * a * (3 - 2 * a), b * b * (3 - 2 * b)
    n = lambda p, q: hashes(i + p, j + q, seed)
    return (n(0, 0) * (1 - a) + n(1, 0) * a) * (1 - b) + (n(0, 1) * (1 - a) + n(1, 1) * a) * b


# ---- Solids: how far a place is outside each (below zero inside) ----

def box(cx, cy, z0, z1, wx, wy, r=0.0):
    def f(x, y, z):
        qx, qy, qz = np.abs(x - cx) - wx / 2 + r, np.abs(y - cy) - wy / 2 + r, np.abs(z - (z0 + z1) / 2) - (z1 - z0) / 2 + r
        out = np.sqrt(np.maximum(qx, 0) ** 2 + np.maximum(qy, 0) ** 2 + np.maximum(qz, 0) ** 2)
        return out + np.minimum(np.maximum(np.maximum(qx, qy), qz), 0) - r
    return f


def drum(cx, cy, z0, z1, r0, r1=None):
    """A round one, r0 at its foot and r1 at its top."""
    r1 = r0 if r1 is None else r1
    def f(x, y, z):
        t = np.clip((z - z0) / max(1e-6, z1 - z0), 0, 1)
        return np.maximum(np.hypot(x - cx, y - cy) - (r0 + (r1 - r0) * t), np.abs(z - (z0 + z1) / 2) - (z1 - z0) / 2)
    return f


def turned(cx, cy, profile):
    """Turned on a wheel: (z, r) pairs from the foot up."""
    zs, rs = np.array([p[0] for p in profile], float), np.array([p[1] for p in profile], float)
    def f(x, y, z): return np.maximum(np.hypot(x - cx, y - cy) - np.interp(z, zs, rs), np.maximum(zs[0] - z, z - zs[-1]))
    return f


def lying(cy, cz, x0, x1, r, squash=1.0):
    """A round one on its side, along the screen."""
    return lambda x, y, z: np.maximum(np.hypot(y - cy, (z - cz) / squash) - r, np.maximum(x0 - x, x - x1))


def ball(cx, cy, cz, rx, ry=None, rz=None):
    ry, rz = rx if ry is None else ry, rx if rz is None else rz
    k = min(rx, ry, rz)
    return lambda x, y, z: (np.sqrt(((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 + ((z - cz) / rz) ** 2) - 1) * k


def turn(f, cx, cy, angle):
    c, s = np.cos(angle), np.sin(angle)
    return lambda x, y, z: f(cx + (x - cx) * c + (y - cy) * s, cy - (x - cx) * s + (y - cy) * c, z)


def _most(vs):
    a = vs[0]
    for b in vs[1:]: a = np.maximum(a, b)
    return a


def join(*fs): return lambda x, y, z: -_most([-f(x, y, z) for f in fs])
def cut(f, *gs): return lambda x, y, z: _most([f(x, y, z)] + [-g(x, y, z) for g in gs])
def both(*fs): return lambda x, y, z: _most([f(x, y, z) for f in fs])


def melt(k, *fs):
    """Joined softly, as flesh and cloth are."""
    def f(x, y, z):
        a = fs[0](x, y, z)
        for g in fs[1:]:
            b = g(x, y, z)
            q = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1)
            a = b * (1 - q) + a * q - k * q * (1 - q)
        return a
    return f


# ---- What a thing is made of: gives how much lighter or darker each pixel is ----

def plain(m): return np.zeros_like(m["x"])


def ashlar(high=5, wide=9, seed=0, around=None, wear=0.2):
    """Laid stone on its sides: `around` = (cx, cy, r) if it is round."""
    def tex(m):
        u = m["x"] + 200 if around is None else np.arctan2(m["y"] - around[1], m["x"] - around[0]) * around[2] + 200
        c = np.floor(m["z"] / high)
        u = u + (c % 2) * wide / 2 + hashes(c, 1, seed) * 3
        k, i, v = np.floor(u / wide), u % wide, m["z"] - c * high
        d = np.where(hashes(k, c, seed) > 0.78, 0.7, np.where(hashes(k, c, seed) < 0.2, -0.7, 0))
        d = np.where(v >= high - 1, d + 0.6, d)
        d = np.where((i < 1) | (v < 1), -1.7, d)
        crack = (hashes(k, c, seed + 3) < wear) & (np.abs(i - wide * 0.45 - (v - high / 2) * 0.5) < 0.6) & (v >= 1)
        return np.where(m["side"], np.where(crack, -1.5, d), 0)
    return tex


def framed(cx, cy, wx, wy, edge=2, drop=1.0, seed=0):
    """A top with a pale border round a sunk panel, as the references' pillars have."""
    def tex(m):
        d = np.minimum(wx / 2 - np.abs(m["x"] - cx), wy / 2 - np.abs(m["y"] - cy))
        inner = np.where(d < edge + 1, -1.9, -drop + np.where(hashes(np.floor(m["x"] / 3), np.floor(m["y"] / 3), seed) > 0.7, 0.45, 0))
        return np.where(m["top"], np.where(d < edge, 0.1, inner), 0)
    return tex


def segments(cx, cy, n, phase=0.0):
    """The stones of a ring, on its top."""
    def tex(m):
        a = (np.arctan2(m["y"] - cy, m["x"] - cx) / (2 * np.pi) * n + phase) % 1
        k = np.floor((np.arctan2(m["y"] - cy, m["x"] - cx) / (2 * np.pi) * n + phase))
        r = np.maximum(3, np.hypot(m["x"] - cx, m["y"] - cy))
        return np.where(m["top"], np.where(a * 2 * np.pi * r / n < 1.0, -1.9, np.where(hashes(k, 3, n) > 0.6, 0.2, -0.45)), 0)
    return tex


def drums(high=8, flutes=None, around=None):
    """The joints of a column, and its flutes."""
    def tex(m):
        v = m["z"] % high
        d = np.where(v < 1, -1.5, np.where(v >= high - 1, 0.6, 0))
        if flutes:
            a = np.arctan2(m["y"] - around[1], m["x"] - around[0]) / np.pi * flutes
            d = d + np.where((a % 1) < 0.34, -0.7, 0)
        return np.where(m["side"], d, 0)
    return tex


def wood(along="x", wide=4, seed=0):
    def tex(m):
        a, b = (m["x"], np.where(m["top"], m["y"], m["z"])) if along == "x" else (np.where(m["top"], m["y"], m["z"]), m["x"])
        k = np.floor(b / wide)
        g = field(a, k * 17 + b * 2, 5, seed)
        return np.where((b % wide) < 1, -1.2, np.where(g > 0.68, 0.5, np.where(g < 0.28, -0.6, 0)))
    return tex


def mixed(*texs): return lambda m: sum(t(m) for t in texs)


class Model:
    """A picture being made: for each pixel the nearest thing there, its place in the world and which way it faces."""

    def __init__(self, w, high, ox, oy, depth=0.8):
        self.w, self.high, self.ox, self.oy, self.depth = w, high, ox, oy, depth
        self.sx, self.sy = np.meshgrid(np.arange(w) - ox + 0.5, np.arange(high) - oy + 0.5)
        self.z = np.full((high, w), -1e9)
        self.n = np.zeros((high, w, 3))
        self.mat = np.full((high, w), -1)
        self.mats, self.space = [], []

    def material(self, tones, tex=plain, lift=0.0, contrast=3.3, moss=0.0, seed=0, glow=False):
        self.mats.append(dict(tones=np.array([np.asarray(t, float) for t in tones]), tex=tex, lift=lift, contrast=contrast, moss=moss, seed=seed, glow=glow))
        return len(self.mats) - 1

    def solid(self, f, mat, top, foot=0.0, step=0.5):
        """A solid between two heights."""
        found = np.zeros(self.z.shape, bool)
        z = top
        while z > foot - 1e-9:
            y = (self.sy + z) / self.depth
            hit = ~found & (z > self.z) & (np.broadcast_to(f(self.sx, y, z), self.z.shape) <= 0)
            if hit.any():
                found |= hit
                self.z[hit], self.mat[hit] = z, mat
            z -= step
        if not found.any(): return
        x, zz = self.sx[found], self.z[found]
        y, e = (self.sy[found] + zz) / self.depth, 0.35
        g = np.stack([f(x + e, y, zz) - f(x - e, y, zz), f(x, y + e, zz) - f(x, y - e, zz), f(x, y, zz + e) - f(x, y, zz - e)], axis=1)
        self.n[found] = g / np.maximum(1e-6, np.linalg.norm(g, axis=1, keepdims=True))

    def ellipsoid(self, cx, cy, cz, rx, ry, rz, mat):
        """One round lump, at once."""
        D = self.depth
        x0, x1 = max(0, int(cx - rx + self.ox) - 1), min(self.w, int(cx + rx + self.ox) + 2)
        reach = ry * D + rz
        y0, y1 = max(0, int(cy * D - cz - reach + self.oy) - 1), min(self.high, int(cy * D - cz + reach + self.oy) + 2)
        if x0 >= x1 or y0 >= y1: return
        s = (slice(y0, y1), slice(x0, x1))
        sx, sy = self.sx[s], self.sy[s]
        a = 1 / (D * D * ry * ry) + 1 / (rz * rz)
        q = sy / D - cy
        b = 2 * (q / (D * ry * ry) - cz / (rz * rz))
        c = ((sx - cx) / rx) ** 2 + (q / ry) ** 2 + (cz / rz) ** 2 - 1
        k = b * b - 4 * a * c
        z = np.where(k >= 0, (-b + np.sqrt(np.maximum(k, 0))) / (2 * a), -1e9)
        hit = (k >= 0) & (z > self.z[s]) & (z > -0.5)
        if not hit.any(): return
        y = (sy + z) / D
        n = np.stack([(sx - cx) / rx ** 2, (y - cy) / ry ** 2, (z - cz) / rz ** 2], axis=2)
        n /= np.maximum(1e-9, np.linalg.norm(n, axis=2, keepdims=True))
        self.z[s] = np.where(hit, z, self.z[s])
        self.mat[s] = np.where(hit, mat, self.mat[s])
        self.n[s] = np.where(hit[..., None], n, self.n[s])

    def tube(self, points, mat, dense=1.0):
        """A limb or a root through places (x, y, z, r), smooth between them."""
        p = np.array(points, float)
        out = []
        for i in range(len(p) - 1):
            a, b, c, d = p[max(0, i - 1)], p[i], p[i + 1], p[min(len(p) - 1, i + 2)]
            n = max(2, int(np.linalg.norm(c[:3] - b[:3]) / dense))
            for t in np.linspace(0, 1, n, endpoint=False):
                out.append(0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
        out.append(p[-1])
        for (x, y, z, r) in out: self.ellipsoid(x, y, z, max(0.6, r), max(0.6, r), max(0.6, r), mat)
        return out

    def fill(self, x0, x1, y0, y1, z0, z1): self.space.append((x0, x1, y0, y1, z0, z1))

    def paint(self, moss=None, edges=True, light=LIGHT):
        """The picture: a tone of its own stone for every pixel, and its edges drawn. Gives the sheet, and one of what glows."""
        D, on = self.depth, self.mat >= 0
        x, y, z = self.sx, (self.sy + self.z) / D, self.z
        n = self.n
        top = n[..., 2] > 0.62
        m = dict(x=x, y=y, z=z, n=n, top=top & on, side=~top & on, sx=self.sx, sy=self.sy)
        lit = n @ light
        tone = np.zeros(self.z.shape)
        for k, q in enumerate(self.mats):
            here = self.mat == k
            if not here.any(): continue
            tone[here] = (3 + (lit - 0.30) * q["contrast"] + q["tex"](m) + q["lift"])[here]
        def to(a, dx, dy, empty):
            r = np.full_like(a, empty)
            H, W = a.shape[:2]
            r[max(0, -dy):H - max(0, dy), max(0, -dx):W - max(0, dx)] = a[max(0, dy):H - max(0, -dy), max(0, dx):W - max(0, -dx)]
            return r
        if edges:
            zl, zr, zu, zd = (to(z, dx, dy, -1e9) for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)))
            tu, td = to(top & on, 0, -1, False), to(top & on, 0, 1, False)
            od, ol, orr = to(on, 0, 1, False), to(on, -1, 0, False), to(on, 1, 0, False)
            far = 1.6
            tone += np.where(top & on & (z - zl > far), 0.9, 0)
            tone += np.where(top & on & (z - zu > far), 0.9, 0)
            tone += np.where(top & on & (z - zr > far), -0.5, 0)
            tone += np.where(top & on & od & ~td & (zd <= z + 0.6), 1.0, 0)                 # the lip over a front
            tone += np.where(~top & on & ~ol, 0.6, 0) + np.where(~top & on & ~orr, -0.7, 0)
            tone += np.where(~top & on & ~od, -1.2, 0)                                      # its foot
            for k in (1, 2):                                                                # in the shade of what hangs over it
                za = to(z, 0, -k, -1e9)
                tone += np.where(on & (za > z + 2.2 + k) & (za > -1e8), -1.0 if k == 1 else -0.6, 0)
        s, g = Sheet(self.w, self.high, self.ox, self.oy), Sheet(self.w, self.high, self.ox, self.oy)
        for k, q in enumerate(self.mats):
            here = self.mat == k
            if not here.any(): continue
            t = np.clip(np.round(tone), 0, len(q["tones"]) - 1).astype(int)
            c = q["tones"][t]
            if q["moss"] and moss is not None:
                f = field(x + 300, y * 0.9 - z * 0.5 + 300, 6, q["seed"] + 30) * 0.7 + field(x + 300, y - z + 300, 2.6, q["seed"] + 31) * 0.3
                over = here & (f > 1 - q["moss"] * np.where(top, 1.3, 0.8))
                mt = np.clip(np.round(tone * 0.55 + np.where(hashes(self.sx + 99, self.sy + 99, 5) > 0.72, 0.8, 0)), 0, 4).astype(int)
                c = np.where(over[..., None], np.array([np.asarray(v, float) for v in moss])[mt], c)
            into = g if q["glow"] else s
            into.rgb[here], into.on[here] = c[here], True
            if q["glow"]: s.rgb[here], s.on[here] = c[here], True
        s.space = list(self.space)
        return s, g
