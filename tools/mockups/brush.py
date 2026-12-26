# A painting kit for living things (22 December 2026, third round, after the owner of the Moss Mother: "not quite a fan of the look of the boss").
#
# What was wrong with the second round was the way it was made: balls and tubes, each with a texture all over it, and so round and restless at once. The owner's
# own trees, palms and rocks are made another way, and so is everything here:
#
#   - a shape is an outline drawn through points, never a ball. It is filled out like a pillow (`inflate`), so its light follows its own outline;
#   - light falls on it in a few clear planes, whole patches of a tone, and a patch too small to matter is given to its neighbour (`tidy`);
#   - a part laid over another casts a dark line of shade on it, which is what holds the parts of a figure apart;
#   - an edge is the darkest tone of the thing's own colour, a step lighter where it faces the light;
#   - leaf and moss lie in lumps, each with a light heart and a jagged edge, as the crowns of the owner's trees do (docs/art/licensed/07-trees.png);
#   - bark is dark at its edges with a broken orange light down its middle, as their trunks are.
#
# A picture is kept in tones until it is done: each pixel knows its ramp and how light it is, so a shadow can fall on anything and a whole thing can be dimmed.

import functools
import os
import sys

import cv2
import numpy as np
from scipy import ndimage
from scipy.sparse import coo_matrix
from scipy.sparse.linalg import spsolve

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, hexc, ramp  # noqa: E402,F401

SS = 8                                                                 # an outline is laid at so many times its size, and a pixel is in it if more than half of it is
LIGHT = np.array([-0.46, -0.62, 0.64])                                 # from the upper left, and from the one who looks
LIGHT = LIGHT / np.linalg.norm(LIGHT)


# ------------------------------------------------------------------------------------------------------------ outlines

def spline(pts, closed=True, fine=10):
    """A smooth line through places. A place given a third value of "c" is a corner: the line turns there at once."""
    P = [np.array(p[:2], float) for p in pts]
    corner = [len(p) > 2 and p[2] == "c" for p in pts]
    n = len(P)
    out = []
    for i in range(n if closed else n - 1):
        a, b, c, d = P[(i - 1) % n], P[i], P[(i + 1) % n], P[(i + 2) % n]
        if not closed and i == 0: a = b
        if not closed and i == n - 2: d = c
        m0 = (c - b) * 0.5 if corner[i] else (c - a) * 0.5
        m1 = (c - b) * 0.5 if corner[(i + 1) % n] else (d - b) * 0.5
        k = max(2, int(np.linalg.norm(c - b) * fine / 6))
        for t in np.linspace(0, 1, k, endpoint=False):
            t2, t3 = t * t, t * t * t
            out.append((2 * t3 - 3 * t2 + 1) * b + (t3 - 2 * t2 + t) * m0 + (-2 * t3 + 3 * t2) * c + (t3 - t2) * m1)
    if not closed: out.append(P[-1])
    return np.array(out)


def mirrored(pts):
    """Half an outline, from the top down its right side, made whole: the left side is the same turned over."""
    back = [(-p[0], *p[1:]) for p in reversed(pts) if abs(p[0]) > 0.01]
    return list(pts) + back


def moved(pts, dx=0, dy=0, k=1.0, ky=None, turn=0.0, flip=False):
    c, s = np.cos(turn), np.sin(turn)
    out = []
    for p in pts:
        x, y = (-p[0] if flip else p[0]) * k, p[1] * (k if ky is None else ky)
        out.append((x * c - y * s + dx, x * s + y * c + dy, *p[2:]))
    return out[::-1] if flip else out


# ------------------------------------------------------------------------------------------------------------ fields

@functools.lru_cache(maxsize=256)
def _lattice(seed, n=64):
    return np.random.default_rng(seed * 7919 + 13).random((n, n)).astype(np.float32)


def field(x, y, size, seed=0):
    """A smooth field from 0 to 1 over arrays of places, its lumps about `size` across."""
    L = _lattice(seed)
    n = L.shape[0]
    X, Y = np.asarray(x, np.float32) / size + 100, np.asarray(y, np.float32) / size + 100
    i, j = np.floor(X).astype(int), np.floor(Y).astype(int)
    a, b = X - i, Y - j
    a, b = a * a * (3 - 2 * a), b * b * (3 - 2 * b)
    g = lambda p, q: L[q % n, p % n]
    return (g(i, j) * (1 - a) + g(i + 1, j) * a) * (1 - b) + (g(i, j + 1) * (1 - a) + g(i + 1, j + 1) * a) * b


def specks(x, y, seed=0, cell=1):
    """A number from 0 to 1 for each cell of so many pixels: no smoothness at all."""
    L = _lattice(seed + 500, 128)
    return L[(np.asarray(y) // cell).astype(int) % 128, (np.asarray(x) // cell).astype(int) % 128]


@functools.lru_cache(maxsize=4096)
def _pillow(key, shape):
    m = np.frombuffer(key, bool).reshape(shape)
    ys, xs = np.nonzero(m)
    n = len(ys)
    if n == 0: return np.zeros(shape, np.float32)
    at = -np.ones(shape, int)
    at[ys, xs] = np.arange(n)
    rows, cols, vals = [np.arange(n)], [np.arange(n)], [np.full(n, 4.0)]
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        Y, X = ys + dy, xs + dx
        ok = (Y >= 0) & (Y < shape[0]) & (X >= 0) & (X < shape[1])
        q = np.full(n, -1)
        q[ok] = at[Y[ok], X[ok]]
        k = q >= 0
        rows.append(np.nonzero(k)[0]); cols.append(q[k]); vals.append(np.full(k.sum(), -1.0))
    A = coo_matrix((np.concatenate(vals), (np.concatenate(rows), np.concatenate(cols))), shape=(n, n)).tocsc()
    u = np.zeros(shape, np.float32)
    u[ys, xs] = spsolve(A, np.ones(n))
    return np.sqrt(np.maximum(u, 0) * 4)


def inflate(mask):
    """How high a flat shape stands if it is blown up like a pillow: a disc becomes half a ball."""
    ys, xs = np.nonzero(mask)
    if len(ys) == 0: return np.zeros(mask.shape, np.float32)
    y0, y1, x0, x1 = max(0, ys.min() - 1), ys.max() + 2, max(0, xs.min() - 1), xs.max() + 2
    part = np.ascontiguousarray(mask[y0:y1, x0:x1])
    out = np.zeros(mask.shape, np.float32)
    out[y0:y1, x0:x1] = _pillow(part.tobytes(), part.shape)[:out[y0:y1, x0:x1].shape[0], :out[y0:y1, x0:x1].shape[1]]
    return out


def shifted(m, dx, dy, fill=False):
    """A mask moved over by whole pixels."""
    out = np.full_like(m, fill)
    H, W = m.shape
    ys, yd = (slice(0, H - dy), slice(dy, H)) if dy >= 0 else (slice(-dy, H), slice(0, H + dy))
    xs, xd = (slice(0, W - dx), slice(dx, W)) if dx >= 0 else (slice(-dx, W), slice(0, W + dx))
    out[yd, xd] = m[ys, xs]
    return out


def rim(m):
    """The pixels of a shape that touch what is not of it."""
    return m & ~(shifted(m, 1, 0) & shifted(m, -1, 0) & shifted(m, 0, 1) & shifted(m, 0, -1))


# ------------------------------------------------------------------------------------------------------------ the canvas

class Canvas:
    """A picture in tones. Places are given from its origin; a tone of 0 is the darkest of a ramp."""

    def __init__(self, w, high, ox, oy):
        self.W, self.H, self.ox, self.oy = w, high, ox, oy
        self.tone = np.zeros((high, w), np.float32)
        self.ramp = np.full((high, w), -1, np.int16)
        self.shine = np.zeros((high, w), bool)
        self.part = np.zeros((high, w), np.int16)
        self.ramps = []
        self.parts = 0
        yy, xx = np.mgrid[0:high, 0:w]
        self.x, self.y = (xx - ox).astype(np.float32), (yy - oy).astype(np.float32)          # where each pixel lies
        self.space = []
        self.ax = self.ay = 0                                            # noise is read from here: set to where a body is, what is on it moves with it and does not swim

    def anchor(self, x, y): self.ax, self.ay = int(round(x)), int(round(y))

    @property
    def u(self): return self.x - self.ax

    @property
    def v(self): return self.y - self.ay

    @property
    def on(self): return self.ramp >= 0

    def of(self, tones):
        for i, r in enumerate(self.ramps):
            if r is tones: return i
        self.ramps.append(tones)
        return len(self.ramps) - 1

    # ---- shapes ----
    def solid(self, outline):
        """The pixels inside an outline."""
        q = (np.asarray(outline, float) + (self.ox + 0.5, self.oy + 0.5)) * SS
        big = np.zeros((self.H * SS, self.W * SS), np.uint8)
        cv2.fillPoly(big, [np.round(q).astype(np.int32)], 255)
        return cv2.resize(big, (self.W, self.H), interpolation=cv2.INTER_AREA) > 127

    def shape(self, pts, closed=True): return self.solid(spline(pts, closed))

    def disc(self, x, y, rx, ry=None):
        ry = rx if ry is None else ry
        return ((self.x - x) / rx) ** 2 + ((self.y - y) / ry) ** 2 <= 1.0

    def stroke(self, pts, w):
        """A line of one width, or of a width at each of its places (x, y, w)."""
        line, ws = limb_line(pts, w)
        return self.solid(limb_outline(line, ws))

    # ---- laying ----
    def lay(self, mask, tone, tones, shade=2, dark=1.0, shine=False, edge=None, inside=None):
        """
        Lays a shape down in tones of a ramp, over what is there. What it covers partly is shaded beside it, down and to the right, by `shade` pixels. `edge`:
        (the tone of its edge in the shade, and in the light), or None for no edge. `inside`: only on these pixels.
        """
        if inside is not None: mask = mask & inside
        if not mask.any(): return mask
        if shade:
            cast = np.zeros_like(mask)
            near = shifted(mask, 0, 1) | shifted(mask, 1, 1) | shifted(mask, 1, 0)
            for k in range(1, shade + 1): cast |= shifted(mask, k // 2, k) | shifted(mask, (k + 1) // 2, k)
            cast &= self.on & ~mask
            self.tone[cast] -= dark
            self.tone[near & cast] -= dark * 0.6
        self.parts += 1
        self.tone[mask] = np.broadcast_to(tone, mask.shape)[mask]
        self.ramp[mask] = self.of(tones)
        self.shine[mask] = shine
        self.part[mask] = self.parts
        if edge is not None: self.edge(mask, *edge)
        return mask

    def edge(self, mask, dark=0.0, lit=1.0, where=None):
        """Darkens the rim of a shape: less where it faces the light."""
        r = rim(mask)
        if where is not None: r &= where
        soft = cv2.GaussianBlur(mask.astype(np.float32), (0, 0), 1.6)
        gx, gy = cv2.Sobel(soft, cv2.CV_32F, 1, 0, ksize=3), cv2.Sobel(soft, cv2.CV_32F, 0, 1, ksize=3)
        g = np.hypot(gx, gy) + 1e-6
        facing = (gx * 0.6 + gy * 0.8) / g                              # 1 where the edge faces up and left
        t = np.where(facing > 0.35, lit, np.where(facing > -0.15, (dark + lit) / 2, dark))
        self.tone[r] = np.minimum(self.tone[r], t[r])

    # ---- light ----
    def normals(self, mask, flat=1.0, bump=None):
        z = inflate(mask) * flat
        if bump is not None: z = z + bump
        z = cv2.GaussianBlur(z, (0, 0), 0.9)
        gx, gy = cv2.Sobel(z, cv2.CV_32F, 1, 0, ksize=3) / 8, cv2.Sobel(z, cv2.CV_32F, 0, 1, ksize=3) / 8
        n = np.dstack([-gx, -gy, np.ones_like(gx)])
        return n / np.linalg.norm(n, axis=2, keepdims=True)

    def lit(self, mask, flat=1.0, bump=None, light=LIGHT):
        """How the light falls on a shape filled out: about -0.6 to 1."""
        return self.normals(mask, flat, bump) @ np.asarray(light, np.float32)

    def form(self, mask, tones, mid=3.0, gain=2.6, flat=1.0, shade=2, dark=1.0, edge=(0.0, 1.0), least=5, bump=None, tint=0.0, inside=None, soft=0.0, top=None):
        """A shape filled out and lit in clean planes: `mid` the tone of what faces the eye, `gain` how far light and shade go from it."""
        s = self.lit(mask, flat, bump)
        t = mid + gain * (s - 0.62) + tint
        if soft: t = t + (field(self.x + 300, self.y + 300, 5, 91) - 0.5) * soft
        if top is not None: t = np.minimum(t, top)
        t = tidy(np.clip(t, 0, len(tones) - 1), mask, least)
        return self.lay(mask, t, tones, shade, dark, edge=edge, inside=inside)

    def shift(self, mask, by): self.tone[mask & self.on] += by

    def dot(self, x, y, tone, tones=None, shine=False):
        X, Y = int(round(x)) + self.ox, int(round(y)) + self.oy
        if not (0 <= X < self.W and 0 <= Y < self.H): return
        if tones is None and self.ramp[Y, X] < 0: return
        self.tone[Y, X] = tone
        if tones is not None: self.ramp[Y, X] = self.of(tones)
        if shine or tones is not None: self.shine[Y, X] = shine

    def rows(self, x, y, rows, key, flip=False):
        """Pixels written out. `key` gives for a letter (tone, ramp) or (tone, ramp, True) for what shines."""
        for j, row in enumerate(rows):
            for i, ch in enumerate(row[::-1] if flip else row):
                if ch in " .": continue
                k = key[ch]
                self.dot(x + i, y + j, k[0], k[1], len(k) > 2 and k[2])

    def line(self, pts, tone=None, by=None, only=None, tones=None, w=1.0):
        """A thin line cut into what is there: to a tone, or by so many tones."""
        m = np.zeros((self.H, self.W), bool)
        p = spline(pts, closed=False, fine=24) if len(pts) > 2 else np.linspace(pts[0][:2], pts[1][:2], max(2, int(np.hypot(pts[1][0] - pts[0][0], pts[1][1] - pts[0][1]) * 3)))
        for (x, y) in p:
            X, Y = int(np.floor(x + 0.5)) + self.ox, int(np.floor(y + 0.5)) + self.oy
            if 0 <= X < self.W and 0 <= Y < self.H: m[Y, X] = True
        if w > 1.4: m |= shifted(m, 1, 0)
        m &= self.on
        if only is not None: m &= only
        if tones is not None: self.ramp[m] = self.of(tones)
        if tone is not None: self.tone[m] = tone
        if by is not None: self.tone[m] += by
        return m

    # ---- out ----
    def done(self, dim=None):
        """The picture and what of it shines, as two sheets."""
        s, g = Sheet(self.W, self.H, self.ox, self.oy), Sheet(self.W, self.H, self.ox, self.oy)
        for i, r in enumerate(self.ramps):
            m = self.ramp == i
            if not m.any(): continue
            R = np.array(r)
            s.rgb[m] = R[np.clip(np.floor(self.tone[m] + 0.5).astype(int), 0, len(r) - 1)]
        s.on[:] = self.on
        g.rgb[:], g.on[:] = s.rgb, self.on & self.shine
        s.space = list(self.space)
        return s, g


def tidy(tone, mask, least=5, passes=2):
    """Whole patches: a patch of one tone smaller than `least` pixels takes the tone most common round it."""
    q = np.where(mask, np.floor(tone + 0.5).astype(int), -99)
    for _ in range(passes):
        for v in np.unique(q[mask]):
            lab, n = ndimage.label(q == v)
            if n == 0: continue
            size = ndimage.sum_labels(np.ones_like(lab), lab, np.arange(1, n + 1))
            for k in np.nonzero(size < least)[0] + 1:
                ys, xs = np.nonzero(lab == k)
                near = []
                for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
                    Y, X = np.clip(ys + dy, 0, q.shape[0] - 1), np.clip(xs + dx, 0, q.shape[1] - 1)
                    w = q[Y, X]
                    near.extend(w[(w != v) & (w != -99)])
                if near:
                    q[ys, xs] = int(np.argmax(np.bincount(np.array(near) + 60))) - 60
    return q.astype(np.float32)


# ------------------------------------------------------------------------------------------------------------ limbs, roots and boughs

def limb_line(pts, w=None):
    P = np.array([p[:2] for p in pts], float)
    ws = np.array([p[2] for p in pts], float) if w is None else np.full(len(pts), float(w))
    line = spline([tuple(p) for p in P], closed=False, fine=16)
    seg = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    # the width at each of the given places, eased between them
    near = [int(np.argmin(np.linalg.norm(line - p, axis=1))) for p in P]
    near[0], near[-1] = 0, len(line) - 1
    return line, np.interp(seg, seg[near], ws)


def limb_outline(line, ws):
    d = np.gradient(line, axis=0)
    d = d / (np.linalg.norm(d, axis=1, keepdims=True) + 1e-9)
    n = np.stack([-d[:, 1], d[:, 0]], 1)
    a, b = line + n * ws[:, None] / 2, line - n * ws[:, None] / 2
    cap = lambda c, r, t0: [c + r * np.array([np.cos(t0 + k / 6 * np.pi), np.sin(t0 + k / 6 * np.pi)]) for k in range(1, 6)]
    end = np.arctan2(n[-1][1], n[-1][0])
    start = np.arctan2(-n[0][1], -n[0][0])
    tip = cap(line[-1], ws[-1] / 2, end)
    tip = tip if np.dot(np.mean(tip, 0) - line[-1], d[-1]) > 0 else [line[-1] * 2 - p for p in cap(line[-1], ws[-1] / 2, end)][::-1]
    root = cap(line[0], ws[0] / 2, start)
    root = root if np.dot(np.mean(root, 0) - line[0], d[0]) < 0 else [line[0] * 2 - p for p in cap(line[0], ws[0] / 2, start)][::-1]
    return np.concatenate([a, np.array(tip), b[::-1], np.array(root)])


def limb_coords(c, line, ws, mask):
    """For the pixels of a limb: how far along it each is, and where across it, from -1 to 1; and which way it runs there."""
    ys, xs = np.nonzero(mask)
    P = np.stack([c.x[ys, xs], c.y[ys, xs]], 1)
    step = max(1, len(line) // 400)
    L, W = line[::step], ws[::step]
    dist = ((P[:, None, :] - L[None]) ** 2).sum(2)
    k = dist.argmin(1)
    d = np.gradient(L, axis=0)
    d = d / (np.linalg.norm(d, axis=1, keepdims=True) + 1e-9)
    n = np.stack([-d[:, 1], d[:, 0]], 1)
    seg = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(L, axis=0), axis=1))])
    off = P - L[k]
    v = (off * n[k]).sum(1) / np.maximum(0.8, W[k] / 2)
    u = seg[k] + (off * d[k]).sum(1)
    return ys, xs, u, np.clip(v, -1.2, 1.2), d[k], n[k], W[k]


def bark(c, pts, tones, seed=0, mid=2.6, gain=2.0, shade=3, dark=1.2, edge=(0.0, 1.0), knots=0.0, grain=1.0, inside=None, light=(-0.5, -0.85)):
    """
    A root, a bough or an arm of wood through places (x, y, width): dark at its edges, and down it, nearer the light, a broken streak of orange. It is never of one
    width: it swells and narrows as it goes.
    """
    line, ws = limb_line(pts)
    seg = np.linspace(0, 1, len(line))
    wob = field(seg * len(line) / 7.0, np.full(len(line), 3.0), 1.6, seed + 40) - 0.5
    ws = ws * (1 + wob * 0.30)
    m = c.solid(limb_outline(line, ws))
    if inside is not None: m &= inside
    if not m.any(): return m
    ys, xs, u, v, d, n, w = limb_coords(c, line, ws, m)
    facing = n[:, 0] * light[0] + n[:, 1] * light[1]                     # how far the +v side faces the light
    round_ = np.sqrt(np.maximum(0, 1 - np.minimum(1, v * v)))
    s = v * facing * 0.95 + round_ * 0.62
    t = mid + gain * (s - 0.50)
    if grain:
        big = np.clip((w - 3) / 5, 0, 1)
        g = field(u / 5.5 + seed * 3.1, v * 2.4 + seed, 1.0, seed + 41)
        t = t + np.where(g > 0.68, 1.0, np.where(g < 0.30, -1.0, 0)) * grain * big
        streak = field(u / 9.0 + seed * 1.7, v * 1.3 + 20, 1.0, seed + 42)
        t = t + np.where((s > 0.62) & (streak > 0.50), 1.0, 0) * big
    tone = np.zeros((c.H, c.W), np.float32)
    tone[ys, xs] = np.clip(t, 0, len(tones) - 1)
    tone = tidy(tone, m, 3, 1)
    c.lay(m, tone, tones, shade, dark, edge=edge)
    if knots:
        for k in range(int(knots)):
            q = int(len(line) * (0.18 + 0.64 * h(k, seed, 43)))
            x, y = line[q]
            r = ws[q] * 0.20
            if r < 1.2: continue
            c.tone[c.disc(x, y, r * 1.5, r * 1.1) & m] = mid - 1.4
            c.tone[c.disc(x + 0.4, y + 0.5, r * 0.8, r * 0.6) & m] = 0.4
            c.tone[c.disc(x - 0.6, y - r, r * 1.0, 0.8) & m] = mid + 1.2
    return m


# ------------------------------------------------------------------------------------------------------------ leaf and moss

def teeth(c, mask, seed=0, long=2.4, every=4.2, down=1.0):
    """The same shape with a leafy edge: its rim runs out in points and in again, further where it hangs."""
    far_out = ndimage.distance_transform_edt(~mask)
    far_in = ndimage.distance_transform_edt(mask)
    d = np.where(mask, -far_in + 0.5, far_out - 0.5)
    ys, xs = np.nonzero(mask)
    cx, cy = xs.mean() - c.ox, ys.mean() - c.oy
    a = np.arctan2(c.y - cy, c.x - cx)
    r = np.sqrt(len(ys) / np.pi)
    k = a * r / every
    saw = np.abs((k + field(a * r / 9.0 + 30, a * 0 + 7, 1.0, seed + 61) * 2.2) % 1 - 0.5) * 2                 # points of their own spacing
    amp = 0.45 + 0.55 * field(a * r / 6.0 + 60, a * 0 + 3, 1.0, seed + 62)
    low = np.clip((c.y - cy) / (r + 1e-6), -1, 1)
    out = (saw * amp - 0.42) * long * (1 + 0.5 * down * np.maximum(0, low))
    m = d < out
    lab, n = ndimage.label(m)
    if n > 1:                                                          # no crumbs
        size = ndimage.sum_labels(np.ones_like(lab), lab, np.arange(1, n + 1))
        m = lab == (1 + int(np.argmax(size)))
    return m


def lumps_in(mask, c, r, seed=0, jitter=0.45):
    """Hearts of lumps spread over a shape, about `r` apart, from the far side to the near."""
    ys, xs = np.nonzero(mask)
    x0, x1, y0, y1 = xs.min() - c.ox, xs.max() - c.ox, ys.min() - c.oy, ys.max() - c.oy
    out = []
    row = 0
    y = y0 + r * 0.35
    while y <= y1 + r * 0.4:
        x = x0 - r * 0.5 + (row % 2) * r * 0.75
        while x <= x1 + r * 0.8:
            k = len(out) + row * 57
            px, py = x + (h(k, seed, 71) - 0.5) * r * jitter * 2, y + (h(k, seed, 72) - 0.5) * r * jitter * 1.4
            X, Y = int(round(px)) + c.ox, int(round(py)) + c.oy
            if 0 <= X < c.W and 0 <= Y < c.H and mask[Y, X]: out.append((px, py, r * (0.86 + 0.36 * h(k, seed, 73))))
            x += r * 1.42
        y += r * 0.98
        row += 1
    out.sort(key=lambda q: q[1])
    return out


def leafy(c, mask, tones, r=8.0, seed=0, mid=3.0, vol=1.5, heart=1.5, shade=3, dark=1.2, edge=(0.0, 1.0), jag=2.2, flat=0.8, lumps=None, drop=0.0, mottle=1.0):
    """
    A mass of leaf or moss as the crowns of the owner's trees are: lumps of their own sizes that run into each other, each with a soft light heart up and to its
    left, mottled in small patches, deepening toward where the next one lies over it; and its edge in teeth. No line is drawn round a lump: lines make cobbles of
    them. `vol` is how much the light on the whole of it counts, `heart` on each lump.
    """
    m = teeth(c, mask, seed, jag) if jag else mask
    if not m.any(): return m
    s = c.lit(m, flat)
    base = mid + vol * (s - 0.60) * 1.7
    L = lumps if lumps is not None else lumps_in(m, c, r * 1.18, seed, 0.62)
    val = np.full(m.shape, -0.9, np.float32)
    wx, wy = (field(c.u + 240, c.v + 240, 5.0, seed + 63) - 0.5) * 5.0, (field(c.u + 340, c.v + 240, 5.0, seed + 66) - 0.5) * 4.0
    for k, (x, y, q) in enumerate(L):                                     # from the far side to the near: a near lump's light covers what is behind it, and its foot shades it
        q = q * (0.80 + 0.55 * h(k, seed, 74))
        dx, dy = (c.x + wx - x) / q, (c.y + wy - y) / (q * 0.95)
        d = np.sqrt(dx * dx + dy * dy)
        light = 1 - np.sqrt((dx + 0.24) ** 2 + (dy + 0.34) ** 2) * 1.02
        inside = d < 1.0
        val = np.where(inside, np.maximum(light, val - 0.30 * (1 - d)), val)
        behind = (~inside) & (d < 1.32) & (dy < 0.15)
        val = np.where(behind, val - 0.34 * (1.32 - d) / 0.32, val)
    t = base + heart * (np.clip(val, -0.75, 1) * 1.55 - 0.28)
    t = t + ((specks(c.u + 1000, c.v + 1000, seed, 2) - 0.5) * 1.0 + (field(c.u + 290, c.v + 290, 2.6, seed + 64) - 0.5) * 1.7) * mottle
    if drop: t = t - drop * np.clip((c.y - np.median(c.y[m])) / 30, -0.4, 1)
    t = tidy(np.clip(t, 0.6, len(tones) - 1), m, 2, 1)
    c.lay(m, t, tones, shade, dark, edge=edge)
    return m


def leaf(c, x0, y0, x1, y1, wide, tones, bend=0.0, mid=3.2, gain=1.6, shade=2, dark=1.0, edge=(0.0, 1.0), rib=True, lift=0.0, tipw=0.0, seed=0, inside=None, belly=0.42):
    """One broad leaf from its stalk to its tip, as the owner's palm has them: light runs down its upper half, its rib is a dark line, its edge its own dark."""
    a, b = np.array([x0, y0], float), np.array([x1, y1], float)
    d = b - a
    long = np.linalg.norm(d) + 1e-6
    n = np.array([-d[1], d[0]]) / long
    mid_ = (a + b) / 2 + n * bend
    L = np.array([(1 - t) ** 2 * a + 2 * t * (1 - t) * (2 * mid_ - (a + b) / 2) + t * t * b for t in np.linspace(0, 1, 40)])
    t_ = np.linspace(0, 1, 40)
    prof = np.where(t_ < belly, np.sin(np.clip(t_ / belly, 0, 1) * np.pi / 2) ** 0.8, np.maximum(0, 1 - np.maximum(0, (t_ - belly) / (1 - belly)) ** 2.0) ** 0.72)
    ws = np.maximum(0.7, wide * prof + tipw * (t_ > 0.9))
    m = c.solid(limb_outline(L, ws))
    if inside is not None: m &= inside
    if not m.any(): return m
    ys, xs, u, v, dd, nn, w = limb_coords(c, L, ws, m)
    facing = nn[:, 0] * -0.5 + nn[:, 1] * -0.86
    along = u / long
    t = mid + lift + gain * (v * facing * 0.62 + 0.40 * (1 - np.abs(v)) - 0.12) + 0.9 * np.clip(along - 0.15, 0, 0.7) - 0.3
    if rib and wide > 4: t = np.where((np.abs(v) < 1.1 / np.maximum(1.0, w / 2)) & (along < 0.86), t - 1.5, t)
    if wide > 8:                                                       # veins, a tone down, from the rib to the edge
        t = np.where(((along * long * 0.34 + np.abs(v) * 1.1 + seed * 0.3) % 1.4 < 0.30) & (np.abs(v) > 0.2) & (np.abs(v) < 0.8) & (along < 0.8), t - 0.8, t)
    tone = np.zeros((c.H, c.W), np.float32)
    tone[ys, xs] = np.clip(t, 0, len(tones) - 1)
    tone = tidy(tone, m, 2, 1)
    return c.lay(m, tone, tones, shade, dark, edge=edge)


def fringe(c, pts, tones, long=7, every=4.0, seed=0, mid=2.6, shade=2, dark=1.0, sway=0.0, lean=0.0):
    """Moss hanging along a line: strands in tufts of their own lengths, each lighter at its top and coming to a point."""
    line = spline(pts, closed=False, fine=20)
    seg = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    total = seg[-1]
    k, s = 0, 0.0
    items = []
    while s <= total:
        q = int(np.searchsorted(seg, s))
        x, y = line[min(q, len(line) - 1)]
        w = every * (0.8 + 0.7 * h(k, seed, 81))
        n = long * (0.45 + 0.85 * h(k, seed, 82))
        items.append((x, y, w, n, k))
        s += w * 0.72
        k += 1
    for (x, y, w, n, k) in sorted(items, key=lambda i: h(i[4], seed, 83)):
        dx = (h(k, seed, 84) - 0.5) * 2 + sway * n / long + lean * n
        out = [(x - w / 2, y - 1.5), (x + w / 2, y - 1.5), (x + w * 0.36 + dx * 0.5, y + n * 0.55), (x + dx, y + n, "c"), (x - w * 0.36 + dx * 0.4, y + n * 0.5)]
        m = c.solid(spline(out))
        if not m.any(): continue
        a = np.clip((c.y - y) / max(1, n), 0, 1)
        t = mid + 1.1 * (1 - a) - 1.2 * a + np.where(c.x < x + dx * a - w * 0.08, 0.7, -0.5)
        c.lay(m, tidy(np.clip(t, 0, len(tones) - 1), m, 2, 1), tones, shade, dark * 0.8, edge=(0.4, 1.4))


def plume(c, pts, tones, wide=8.0, seed=0, mid=3.0, shade=3, dark=1.3, stalk=None, tip=None):
    """A feather, a fluffy one: a body broadest a third of the way out, its edge in soft points that lean toward its tip, strands across it, and its stalk over it."""
    line = spline(pts, closed=False, fine=26)
    seg = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    total = seg[-1]
    f = seg / total
    ws = 2 * wide * np.minimum(1, 0.30 + f / 0.30) ** 0.8 * np.maximum(0.10, 1 - np.maximum(0, f - 0.30) / 0.72) ** 0.72
    m = c.solid(limb_outline(line, ws))
    if not m.any(): return m
    big = c.solid(limb_outline(line, ws + 5))
    ys, xs, u, v, dd, nn, w = limb_coords(c, line, ws, big)
    a = np.abs(v) * w / 2
    saw = ((u - a * 0.9) / 3.4 + field(u / 9 + seed, v * 0 + 4, 1.0, seed + 68) * 1.2) % 1
    keep = a < w / 2 - 1.6 + 3.4 * (1 - np.abs(saw - 0.42) * 2) * (0.75 + 0.5 * field(u / 5 + 40, v + 4, 1.0, seed + 69))
    m = np.zeros_like(big)
    m[ys[keep], xs[keep]] = True
    facing = nn[:, 0] * -0.5 + nn[:, 1] * -0.86
    k = np.clip(a / np.maximum(1, w / 2), 0, 1.2)
    t = mid - 1.2 + 2.5 * k + 1.1 * v * facing + np.where(saw < 0.30, -1.0, 0.15) * (k > 0.25)
    tone = np.zeros((c.H, c.W), np.float32)
    tone[ys, xs] = np.clip(t, 0, len(tones) - 1)
    lab, n = ndimage.label(m)
    if n > 1: m = lab == (1 + int(np.argmax(ndimage.sum_labels(np.ones_like(lab), lab, np.arange(1, n + 1)))))
    c.lay(m, tidy(tone, m, 2, 1), tones, shade, dark, edge=(0.2, 2.2))
    if stalk is not None:
        P = [(*line[int(q * (len(line) - 1))], w_) for q, w_ in ((0, stalk), (0.4, stalk * 0.72), (0.92, 1.4))]
        l2, w2 = limb_line(P)
        q = c.solid(limb_outline(l2, w2))
        c.form(q, tones, mid=mid + 0.6, gain=2.0, shade=1, least=2, edge=(mid - 1.8, mid))
    return m


def thatch(c, mask, tones, layers, seed=0, mid=3.0, vol=2.4, arch=8.0, point=9.0, wide=8.0, spread=0.5, shade=3, dark=1.4, streak=1.0, flat=0.8, cx=None, over=8.0, ramps=None, top=None, edge=(0.0, 1.2)):
    """
    Long hair as it hangs, in a few great layers: each a sheet of locks that run down and outward, light where it bends over what is under it, dark at its ends,
    and its ends in points of their own lengths. `layers` are the heights (down the screen) its layers end at, the topmost first; `ramps` a ramp for each, if they
    are not all of one colour. `arch` how far the ends lie lower in the middle than at the sides. The last layer hangs `over` past the shape.
    """
    ys, xs = np.nonzero(mask)
    if len(ys) == 0: return mask
    X0, X1, Y0 = xs.min() - c.ox, xs.max() - c.ox, ys.min() - c.oy
    cx = (X0 + X1) / 2 if cx is None else cx
    half = max(4.0, (X1 - X0) / 2)
    L = c.lit(mask, flat)
    reach = cv2.dilate(mask.astype(np.uint8), np.ones((3, 3), np.uint8), iterations=int(over)) > 0
    below = np.zeros_like(mask)                                             # the shape and what is straight under it, for the ends of the last layer
    acc = np.zeros(c.W, int)
    for y in range(c.H):
        acc = np.where(mask[y], int(over) + 1, np.maximum(0, acc - 1))
        below[y] = acc > 0
    low = np.where(mask.any(0), c.H - 1 - np.argmax(mask[::-1], axis=0), -1)                   # the lowest pixel of the shape in each column
    Lx = L.copy()
    for x in range(c.W):
        if low[x] >= 0: Lx[low[x] + 1:, x] = L[low[x], x] - 0.15
    fall = np.clip((c.y - Y0) / max(8.0, (layers[-1] - Y0)), 0, 1.3)
    u = (c.x - cx) / (0.55 + spread * fall)                                  # a number that stays the same down one lock
    whole = np.zeros_like(mask)
    prev = [Y0 - 4.0] + list(layers[:-1])
    for k in range(len(layers) - 1, -1, -1):
        q = u / wide + field(u / 19.0 + 9, u * 0 + k, 1.0, seed + k) * 1.4 + k * 0.37
        i = np.floor(q)
        f = q - i
        long_ = point * (0.55 + 0.75 * _lattice(seed + 71)[(i.astype(int) + 7 * k) % 64, k % 64])
        end = layers[k] - arch * ((c.x - cx) / half) ** 2 + long_ * (1 - np.abs(f - 0.46) * 2) - point * 0.5
        area = (below if k == len(layers) - 1 else mask) & (c.y <= end)
        if top is not None: area &= c.y >= top
        if not area.any(): continue
        depth = np.clip((c.y - (prev[k] - arch * ((c.x - cx) / half) ** 2)) / np.maximum(4, end - prev[k]), 0, 1)
        t = mid + vol * (Lx - 0.62) + 0.95 - 2.0 * depth ** 1.3
        t = t + np.where(f < 0.40, 0.55, np.where(f > 0.80, -0.95, -0.1)) * streak
        fine = field(u / 1.9 + 30, c.y / 13.0 + k * 3, 1.0, seed + 72 + k)
        t = t + np.where(fine > 0.70, 0.8, np.where(fine < 0.26, -0.8, 0)) * streak * 0.8
        r = tones if ramps is None or ramps[k] is None else ramps[k]
        t = tidy(np.clip(t, 0, len(r) - 1), area, 4)
        c.lay(area, t, r, shade, dark, edge=edge)
        whole |= area
    return whole
