# Things as solids, seen the game's way (23 December 2026; the owner: "We are getting there but think more top-down and 3D look for everything!"). A thing is built of little cubes, one to a pixel, as many as it takes: a table is a board on four legs, a jar is a
# turned pot with a lid. This then looks at it as the game does (docs/art/view.md): what lies on the ground is true to the ground, a height goes straight up the screen, so that of everything one sees its top and then its front. The light is the game's too, from
# the upper left and above, and falls 0.6 of a height to the east and 0.32 to the south. So each cube that is seen knows which way it faces, whether something stands in its light, and how closely it is hemmed in; that gives a tone of its own colours, and a few edges are drawn
# as a pixel artist would: a pale line round every top, the front's foot dark, a line of shade under whatever hangs over. The cast shadow comes from the same cubes.
#
# view.py does the like for the temple's stonework from formulas; this one takes any shape, sees into what is hollow, and shades one part by another.

import os
import sys

import numpy as np
from scipy.ndimage import gaussian_filter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, hexc, ramp  # noqa: E402,F401
from brush import field, specks  # noqa: E402

F = np.float32
EAST, SOUTH = 0.6, 0.32                                                         # how far a shadow falls for each pixel of height
SUN = np.array([-EAST, -SOUTH, 1.0]) / np.linalg.norm([EAST, SOUTH, 1.0])
FILL = np.array([-0.38, 0.78, 0.50]); FILL = FILL / np.linalg.norm(FILL)        # the light that comes back from the ground and the sky, so that a front is not black
DEEP = 0.8                                                                      # how deep a round top is to its width


class Part:
    def __init__(self, tones, tone, tex, soft, shine, flat, edge=1.0): self.tones, self.tone, self.tex, self.soft, self.shine, self.flat, self.edge = np.asarray(tones, F), tone, tex, soft, shine, flat, edge


class Vox:
    """
    A block of space `w` wide, reaching `back` to the north of the thing's foot and `front` to the south of it, `high` high and `under` below the ground. Places: x to the east from the middle, y to the south (0 the foot, less than 0 behind it), z up.
    """
    def __init__(self, w, back, high, front=3, under=0):
        self.W, self.D, self.H, self.back, self.under = w, back + front, high + under, back, under
        self.X, self.Y, self.Z = (np.arange(w) - w / 2 + 0.5).astype(F)[None, None, :], (np.arange(self.D) - back + 0.5).astype(F)[None, :, None], (np.arange(self.H) - under + 0.5).astype(F)[:, None, None]
        self.id = np.zeros((self.H, self.D, w), np.int16); self.parts = [None]

    # ---- shapes: which cubes are in them ----
    def box(self, x0, x1, y0, y1, z0, z1, r=0.0):
        X, Y, Z = self.X, self.Y, self.Z
        if r <= 0: return (X > x0) & (X < x1) & (Y > y0) & (Y < y1) & (Z > z0) & (Z < z1)
        a, b, c = np.maximum(np.abs(X - (x0 + x1) / 2) - (x1 - x0) / 2 + r, 0), np.maximum(np.abs(Y - (y0 + y1) / 2) - (y1 - y0) / 2 + r, 0), np.maximum(np.abs(Z - (z0 + z1) / 2) - (z1 - z0) / 2 + r, 0); return a * a + b * b + c * c < r * r

    def cyl(self, x, y, r, z0, z1, ry=None, r1=None, p=2.0):
        """A round one that stands: its plan is DEEP as deep as it is wide unless `ry` says otherwise; `r1` how wide it is at its top."""
        ry = r * DEEP if ry is None else ry; k = np.clip((self.Z - z0) / max(1e-6, z1 - z0), 0, 1) if r1 is not None else 0; s = 1 + ((r1 / r - 1) * k if r1 is not None else 0); return (np.abs((self.X - x) / (r * s)) ** p + np.abs((self.Y - y) / (ry * s)) ** p < 1) & (self.Z > z0) & (self.Z < z1)

    def turned(self, x, y, profile, deep=DEEP):
        """Turned on a wheel: (height, how wide from its middle) from the foot up."""
        zs, rs = np.array([q[0] for q in profile], float), np.array([q[1] for q in profile], float); r = np.interp(self.Z, zs, rs).astype(F); return ((self.X - x) / np.maximum(r, 1e-3)) ** 2 + ((self.Y - y) / np.maximum(r * deep, 1e-3)) ** 2 < np.where((self.Z > zs[0]) & (self.Z < zs[-1]) & (r > 0.05), 1, 0)

    def ball(self, x, y, z, rx, ry=None, rz=None, p=2.0): ry = rx * DEEP if ry is None else ry; rz = rx if rz is None else rz; return np.abs((self.X - x) / rx) ** p + np.abs((self.Y - y) / ry) ** p + np.abs((self.Z - z) / rz) ** p < 1

    def tube(self, points, r=1.0, step=0.5, squash=1.0):
        """A rod, a rope, a limb through its places (x, y, z) or (x, y, z, r)."""
        out = np.zeros(self.id.shape, bool); P = np.array([q if len(q) == 4 else (*q, r) for q in points], float)
        for a, b in zip(P, P[1:]):
            n = max(1, int(np.linalg.norm(b[:3] - a[:3]) / step))
            for q in np.linspace(a, b, n + 1):
                i0, i1 = int(q[0] - q[3] + self.W / 2) - 1, int(q[0] + q[3] + self.W / 2) + 2; j0, j1 = int(q[1] - q[3] + self.back) - 1, int(q[1] + q[3] + self.back) + 2; k0, k1 = int(q[2] - q[3] + self.under) - 1, int(q[2] + q[3] + self.under) + 2; i0, j0, k0 = max(0, i0), max(0, j0), max(0, k0)
                s = (slice(k0, max(k0, k1)), slice(j0, max(j0, j1)), slice(i0, max(i0, i1))); out[s] |= (self.X[..., s[2]] - q[0]) ** 2 + ((self.Y[:, s[1]] - q[1]) / squash) ** 2 + (self.Z[s[0]] - q[2]) ** 2 < q[3] ** 2
        return out

    # ---- building ----
    def add(self, m, tones, tone=0.0, tex=None, soft=0.0, shine=0.0, flat=False, only=None, edge=1.0):
        """
        Puts a part there, over whatever is there. `tones` its colours from dark to light; `tone` how much lighter or darker the whole of it is; `tex` a function of where a cube is, for boards and stitches; `soft` 0 for what has flat sides, or how round it is (1 a turned pot, 2 a
        cushion); `flat` a round thing with a flat top; `shine` how much it gives light; `edge` how strongly its own small steps are drawn (0 for cloth or a roof, which should be smooth).
        """
        m = np.broadcast_to(m, self.id.shape) if m.shape != self.id.shape else m
        if only is not None: m = m & only
        self.parts.append(Part(tones, tone, tex, soft, shine, flat, edge)); self.id[m] = len(self.parts) - 1; return m

    def cut(self, m): self.id[np.broadcast_to(m, self.id.shape)] = 0

    @property
    def full(self): return self.id > 0

    def window(self, x0, x1, y0, y1):
        """A part of the space to build in, in the same places: what is put there is put here."""
        o = object.__new__(Vox); a, b, c, d = max(0, int(np.floor(x0 + self.W / 2))), min(self.W, int(np.ceil(x1 + self.W / 2))), max(0, int(np.floor(y0 + self.back))), min(self.D, int(np.ceil(y1 + self.back))); o.X, o.Y, o.Z = self.X[..., a:b], self.Y[:, c:d], self.Z; o.id = self.id[:, c:d, a:b]; o.parts = self.parts; o.W, o.D, o.H, o.back, o.under = self.W, self.D, self.H, self.back, self.under; return o

    # ---- seeing ----
    def sheet(self, ground=True, sunk=False, places=False, lips=True, dim=0.0, cast=True, base=1.40, sun=2.62, fill=1.52, close=1.35, shade=1.15):
        """The picture: a sheet with its origin at the thing's foot; on it `cast`, where its shadow falls, and `glow`, a sheet of what shines."""
        O = self.id > 0; H, D, W = O.shape; rows = D + H; zi = np.full((rows, W), -1, np.int32)
        for k in range(H - 1, -1, -1): q = zi[H - 1 - k:H - 1 - k + D]; m = O[k] & (q < 0); q[m] = k
        oy = H - 1 + self.back - self.under
        if sunk: zi[oy + 1:] = -1                                               # what is let into the floor is not seen past its near edge
        on = zi >= 0; s = Sheet(W, rows, W // 2, oy + (0 if True else 0)); s.on[:] = on; s.cast = None; s.glow = None
        if not on.any(): return s
        rr, ii = np.nonzero(on); kk = zi[on]; jj = rr - (H - 1) + kk; part = self.id[kk, jj, ii]; up = np.where(kk + 1 < H, O[np.minimum(kk + 1, H - 1), jj, ii], False); fore = np.where(jj + 1 < D, O[kk, np.minimum(jj + 1, D - 1), ii], False)
        n = np.zeros((len(kk), 3), F); n[~up] = (0, 0, 1); n[up] = (0, 1, 0)
        for q in np.unique(part):
            p = self.parts[q]
            if p.soft <= 0: continue
            here = part == q; m = self.id == q; a, b, c = np.nonzero(m); w = int(3 * p.soft) + 2; lo = [max(0, v.min() - w) for v in (a, b, c)]; hi = [v.max() + w + 1 for v in (a, b, c)]; sl = tuple(slice(l, h_) for l, h_ in zip(lo, hi)); g = np.pad(m[sl].astype(F), 1); g = gaussian_filter(g, p.soft); gz, gy, gx = np.gradient(g); u = (kk[here] - lo[0] + 1, jj[here] - lo[1] + 1, ii[here] - lo[2] + 1); v = -np.stack([gx[u], gy[u], gz[u]], 1); size = np.linalg.norm(v, axis=1); ok = size > 0.012; v = v / np.maximum(size, 1e-6)[:, None]; old = n[here]; v = np.where(ok[:, None], v, old)
            if p.flat: v = np.where((~up[here])[:, None] & (v[:, 2:] > 0.35), np.array([0, 0, 1], F), v)
            n[here] = v
        x, y, z = ii - W / 2 + 0.5, jj - self.back + 0.5, kk - self.under + 0.5; top = n[:, 2] > 0.60
        # what stands in its light
        lit = np.maximum(n @ SUN.astype(F), 0); px, py, pz = ii + n[:, 0] * 1.1, jj + n[:, 1] * 1.1, kk + np.maximum(n[:, 2], 0.2) * 1.1; dark = np.zeros(len(kk), bool)
        for t in range(1, H + 2):
            a, b, c = np.round(px - EAST * t).astype(int), np.round(py - SOUTH * t).astype(int), np.round(pz + t).astype(int); ok = (a >= 0) & (a < W) & (b >= 0) & (b < D) & (c >= 0) & (c < H)
            if not ok.any(): break
            dark[ok] |= O[c[ok], b[ok], a[ok]]
        # how closely it is hemmed in
        G = O.astype(F)
        if ground and self.under == 0: G = np.concatenate([np.ones((6, D, W), F), G], 0); lift = 6
        else: lift = 0
        G = gaussian_filter(G, 2.4, mode="constant"); a, b, c = np.clip(np.round(ii + n[:, 0] * 2.2).astype(int), 0, W - 1), np.clip(np.round(jj + n[:, 1] * 2.2).astype(int), 0, D - 1), np.clip(np.round(kk + n[:, 2] * 2.2).astype(int) + lift, 0, G.shape[0] - 1); hem = np.clip((G[c, b, a] - 0.25) / 0.40, 0, 1)
        t = base + sun * lit * np.where(dark, 0.42, 1.0) + fill * np.maximum(n @ FILL.astype(F), 0) - close * hem - dim; t = t - np.where(dark & top, shade - 0.75, 0)
        for q in np.unique(part):
            p = self.parts[q]; here = part == q; d = p.tone(x[here], y[here], z[here], top[here]) if callable(p.tone) else p.tone; t[here] = t[here] + d + (p.tex(x[here], y[here], z[here], top[here]) if p.tex else 0)
            if p.shine: t[here] = 3.6 + (p.tex(x[here], y[here], z[here], top[here]) if p.tex else 0) + (d if not callable(p.tone) else d)
        # the edges, on the picture
        T = np.full((rows, W), -99.0, F); T[on] = t; near = np.full((rows, W), -999.0, F); near[on] = (y + z); tp = np.zeros((rows, W), bool); tp[on] = top; pt = np.zeros((rows, W), np.int32); pt[on] = part; hz = np.full((rows, W), -999.0, F); hz[on] = z; hy = np.full((rows, W), -999.0, F); hy[on] = y; fr = on & ~tp; soft = np.zeros((rows, W), F); edge = np.ones((rows, W), F); shine = np.zeros((rows, W), F)
        for q in np.unique(part): soft[pt == q] = self.parts[q].soft; edge[pt == q] = self.parts[q].edge; shine[pt == q] = self.parts[q].shine
        def by(a, dx, dy, fillv): r = np.full_like(a, fillv); r[max(0, -dy):rows - max(0, dy), max(0, -dx):W - max(0, dx)] = a[max(0, dy):rows - max(0, -dy), max(0, dx):W - max(0, -dx)]; return r
        if lips:
            nl, nr, nu, nd = (by(near, dx, dy, -999.0) for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1))); far = 2.6; hard = np.where(soft > 0, np.clip(1.15 - 0.45 * soft, 0.15, 1), 1.0) * edge; E = np.zeros((rows, W), F)
            E += np.where(tp & (near - nl > far), 0.85, 0) * hard + np.where(tp & (near - nu > far), 0.75, 0) * hard - np.where(tp & (near - nr > far), 0.45, 0) + np.where(fr & (near - nl > far), 0.45, 0) * hard - np.where(fr & (near - nr > far), 0.75, 0)
            tb, pb = by(tp, 0, 1, False), by(pt, 0, 1, 0); fb = by(fr, 0, 1, False); E += np.where(tp & fb & (pb == pt) & (np.abs(by(hy, 0, 1, -999.0) - hy) < 1.6), 0.95, 0) * hard                                                                 # the lip over its own front
            E -= np.where(fr & (nd < -900), 1.0, 0)                                                                                             # its foot
            own = by(pt, 0, -1, 0) == pt; E = np.where(own, E * np.maximum(edge, 0.3), E)
            for k, d in ((1, 1.0), (2, 0.5)): na = by(near, 0, -k, -999.0); E -= np.where(on & (na - near > 2.4 + k), d, 0)                                 # under what hangs over it
            E -= np.where(on & (nl - near > 3.0), 0.55, 0) + np.where(on & (nd - near > 3.0), 0.40, 0)                                              # beside and behind what stands before it
            T[on] += np.where(shine > 0, 0, E)[on]
        # whole tones, and no lone pixels
        K = np.round(T).astype(int)
        for _ in range(2):
            a, b, c, d = (by(K, dx, dy, -99) for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1))); same = np.stack([(by(pt, dx, dy, 0) == pt) for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1))]); V_ = np.stack([a, b, c, d]); differ = ((V_ != K) & same).sum(0) == same.sum(0); three = same.sum(0) >= 3; med = np.sort(np.where(same, V_, K), 0)[1]; lone = on & three & differ & (soft > 0); K[lone] = med[lone]
        for q in np.unique(part): m = pt == q; r = self.parts[q].tones; s.rgb[m] = r[np.clip(K[m], 0, len(r) - 1)]
        if places: s.place = hy.copy()
        if (shine > 0).any(): g = Sheet(W, rows, s.ox, s.oy); g.on[:] = shine > 0; g.rgb[:] = s.rgb; s.glow = g
        # where its shadow falls on flat ground
        if cast:
            a, b, c = np.nonzero(O); zz = a - self.under + 0.5; keep = zz > 0; a, b, c, zz = a[keep], b[keep], c[keep], zz[keep]; ch, cw = rows + int(SOUTH * H) + 4, W + int(EAST * H) + 4; m = np.zeros((ch, cw), bool); gy, gx = np.round(b - self.back + 0.5 + SOUTH * zz - 0.5 + s.oy).astype(int), np.round(c + EAST * zz).astype(int); ok = (gy >= 0) & (gy < ch) & (gx >= 0) & (gx < cw); m[gy[ok], gx[ok]] = True; m[1:-1] |= m[:-2] & m[2:]; m[:, 1:-1] |= m[:, :-2] & m[:, 2:]; s.cast = m
        return trimmed(s)


def trimmed(s):
    """The sheet without its empty rows; its shadow is kept with the same corner."""
    ys, xs = np.nonzero(s.on); y0, y1 = ys.min(), ys.max() + 1; o = Sheet(s.on.shape[1], y1 - y0, s.ox, s.oy - y0); o.on[:], o.rgb[:] = s.on[y0:y1], s.rgb[y0:y1]; o.glow = None; o.cast = None
    if hasattr(s, "place"): o.place = s.place[y0:y1]
    if s.glow is not None: g = Sheet(s.on.shape[1], y1 - y0, s.ox, s.oy - y0); g.on[:], g.rgb[:] = s.glow.on[y0:y1], s.glow.rgb[y0:y1]; o.glow = g
    if s.cast is not None: o.cast = s.cast[y0:]
    return o


# ------------------------------------------------------------------------------------------------------------ what a thing is made of

def wood(along="x", wide=4, seed=0, grain=0.7, nails=False, long=0):
    """Boards: a dark line between each two, the first pixel of each a little lighter, a grain that runs along them; `long` how long a board is before the next begins."""
    def tex(x, y, z, top):
        v = np.where(top, y, -z) if along == "x" else x; u = x if along == "x" else np.where(top, y, -z); v, u = v + 200, u + 200; k = np.floor(v / wide); e = np.mod(v, wide); g = specks(np.floor((u + 7 * k) / 5).astype(int), np.floor(v).astype(int), seed + 3) - 0.5; t = grain * g * 1.1 + 0.5 * (specks(k.astype(int), 0 * k.astype(int) + 3, seed + 8) - 0.5); t = np.where(e >= wide - 1, -1.35, np.where(e < 1, t + 0.45, t))
        if long: c = np.mod(u + k * long * 0.37, long); t = np.where((c < 1) & (e < wide - 1), -1.2, t); t = np.where(nails & (np.abs(c - 2.5) < 0.6) & (np.abs(e - wide / 2 + 0.5) < 0.6), -1.0, t)
        return t
    return tex


def lumps(size=4.0, much=1.0, seed=0): return lambda x, y, z, top: much * 1.6 * (field(x + 60, np.where(top, y, y - z) + 60, size, seed) - 0.5)


def bands(at, wide=1.0, tone=-1.0): return lambda x, y, z, top: np.where(np.min([np.abs(z - a) for a in at], 0) < wide, tone, 0.0)


def weave(a=2, b=2, much=0.8): return lambda x, y, z, top: much * (((np.floor((x + 200) / a) + np.floor((np.where(top, y, z) + 200) / b)) % 2) - 0.5)


def together(*parts):
    """Things that stand together, (sheet, x, y): one sheet, with one shadow and one glow; the later lie over the earlier."""
    x0 = min(x - s.ox for s, x, y in parts); y0 = min(y - s.oy for s, x, y in parts); x1 = max(x - s.ox + max(s.on.shape[1], s.cast.shape[1] if getattr(s, "cast", None) is not None else 0) for s, x, y in parts); y1 = max(y - s.oy + max(s.on.shape[0], s.cast.shape[0] if getattr(s, "cast", None) is not None else 0) for s, x, y in parts); w, high = int(x1 - x0), int(y1 - y0)
    o, g = Sheet(w, high, int(-x0), int(-y0)), Sheet(w, high, int(-x0), int(-y0)); c = np.zeros((high, w), bool)
    for s, x, y in parts:
        a, b = int(y - s.oy - y0), int(x - s.ox - x0); q = (slice(a, a + s.on.shape[0]), slice(b, b + s.on.shape[1])); o.rgb[q][s.on] = s.rgb[s.on]; o.on[q] |= s.on; g.on[q] &= ~s.on; k = getattr(s, "glow", None)
        if k is not None: g.rgb[q][k.on] = k.rgb[k.on]; g.on[q] |= k.on
        if getattr(s, "cast", None) is not None: c[a:a + s.cast.shape[0], b:b + s.cast.shape[1]] |= s.cast
    o.glow = g if g.on.any() else None; o.cast = c if c.any() else None; return o


def mirrored(s):
    """The same thing the other way round would be lit from the wrong side: so only what is flat or round is turned over by this, and its shadow is made anew by whoever calls it."""
    o = Sheet(s.on.shape[1], s.on.shape[0], s.on.shape[1] - 1 - s.ox, s.oy); o.on[:], o.rgb[:] = s.on[:, ::-1], s.rgb[:, ::-1]; o.cast = getattr(s, "cast", None); o.glow = None; return o


def mix(*ts): return lambda x, y, z, top: sum(t(x, y, z, top) for t in ts)
