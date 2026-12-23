# The old whale of the hidden beach (23 December 2026, second round; the owner: "improve forest path and beach with fossil! We can make both better!"). The first round drew it as lines on the sand, and it lay
# there flat and thin. It lies on its back now, as a whale on a beach does: its back is under the sand, and its ribs stand up out of it like two rows of tusks, high enough to walk between. Every rib is a thing of
# its own with a foot of its own, so that whoever walks through is behind the near row and before the far one; and every bone is a round body in light from the upper left, that comes up out of the sand.
#
# A place is (x, y) on the sand and z up from it; it is seen at (x, y - 0.8 z), and its shadow falls at (x + 0.55 z, y + 0.28 z).

import os
import sys

import cv2
import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field, shifted, specks  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402

BONE = ramp("#54404a", "#7a5f5c", "#a08470", "#c6ab88", "#e2cda4", "#f4e6c6", "#fffaea")
RISE = 0.8
L = np.array([-0.50, -0.52, 0.69]); L = L / np.linalg.norm(L)


def tones(t): return np.asarray(BONE, np.float32)[np.clip(np.round(t), 0, len(BONE) - 1).astype(int)]


class Solid:
    """Points with a way they face, put together into a picture: of all that lie on one pixel the nearest shows, the one farthest south and then highest."""
    def __init__(self, wide, high, ox, oy):
        self.W, self.H, self.ox, self.oy = wide, high, ox, oy
        self.near = np.full((high, wide), -1e9); self.tone = np.full((high, wide), -1.0); self.z = np.zeros((high, wide)); self.shade = np.zeros((high, wide), bool)

    def add(self, x, y, z, tone, key=None):
        x, y, z, tone = (np.ravel(a) for a in np.broadcast_arrays(x, y, z, tone)); key = y + z * 0.02 if key is None else np.ravel(np.broadcast_to(key, x.shape))
        U, V = np.round(x + self.ox).astype(int), np.round(y - z * RISE + self.oy).astype(int)
        ok = (U >= 0) & (U < self.W) & (V >= 0) & (V < self.H); order = np.argsort(key[ok], kind="stable")
        u, v, k, t, zz = U[ok][order], V[ok][order], key[ok][order], tone[ok][order], z[ok][order]
        win = k > self.near[v, u]; u, v, k, t, zz = u[win], v[win], k[win], t[win], zz[win]
        self.near[v, u], self.tone[v, u], self.z[v, u] = k, t, zz                                      # sorted: the nearest is written last
        a, b = np.round(x + z * 0.55 + self.ox).astype(int), np.round(y + z * 0.28 + self.oy).astype(int); ok = (a >= 0) & (a < self.W) & (b >= 0) & (b < self.H); self.shade[b[ok], a[ok]] = True

    def rod(self, P, r, dark=0.0):
        """A round bone along places (x, y, z), so thick at each."""
        P, r = np.asarray(P, float), np.asarray(r, float); D = np.gradient(P, axis=0); D /= np.linalg.norm(D, axis=1)[:, None] + 1e-9
        fine = np.linspace(0, len(P) - 1, len(P) * 24); i = np.minimum(fine.astype(int), len(P) - 2); u = (fine - i)[:, None]
        p, d, q = P[i] * (1 - u) + P[i + 1] * u, D[i] * (1 - u) + D[i + 1] * u, r[i] * (1 - u[:, 0]) + r[i + 1] * u[:, 0]
        a = np.cross(d, [0, 0, 1.0]); a /= np.linalg.norm(a, axis=1)[:, None] + 1e-9; b = np.cross(a, d)
        th = np.linspace(0, 2 * np.pi, 40, endpoint=False); n = a[:, None] * np.cos(th)[None, :, None] + b[:, None] * np.sin(th)[None, :, None]
        at = p[:, None] + n * q[:, None, None]; lit = n @ L
        up = at[..., 2] > 0.2; low = np.clip(1 - at[..., 2] / 7, 0, 1)
        t = 3.15 + 2.75 * lit - 1.1 * low - dark
        self.add(at[..., 0][up], at[..., 1][up], at[..., 2][up], t[up])

    def sheet(self, sand=None):
        """What of it stands over the sand, as a picture; `sand`: how high the sand lies at each pixel of it."""
        on = self.tone > -0.9
        if sand is not None: on &= self.z > sand
        t = np.where(on, np.clip(np.round(self.tone), 0, 6), 255).astype(np.uint8)                          # whole patches of a tone: a lone pixel goes the way of those round it
        for _ in range(2):
            q = np.stack([shifted(t, i, j, 255) for i in (-1, 0, 1) for j in (-1, 0, 1)]).astype(np.float32); q[q > 6] = np.nan
            with np.errstate(all="ignore"): m = np.nanmedian(q, axis=0)
            few = (np.abs(q - t) < 0.5).sum(0) <= 3; t = np.where(on & few & ~np.isnan(m), np.floor(np.nan_to_num(m) + 0.5), t).astype(np.uint8)
        t = t.astype(np.float32); up = shifted(on, 0, 1); t[on & ~up] += 0.6                                 # its upper edge takes the light
        s = Sheet(self.W, self.H, self.ox, self.oy); s.on[:] = on; s.rgb[:] = tones(np.where(on, t, 0)); return s


def rib(x0, side, r, tall, lean, thick, end=1.0, seed=0):
    """A rib that stands: from the sand up, outward and then in over the one below, thinner to its tip. `side` -1 the far row, 1 the near one; `end` how much of it is left."""
    W_, H_ = 90, 110; s = Solid(W_, H_, 40, 84); n = 16; P, R = [], []
    for u in np.linspace(0, end, n):
        a = -0.22 + u * 1.62                                                                         # the arc of it: out a little at first, then up and in
        P.append((lean * np.sin(u * 2.25) ** 1.0 + 1.0 * np.sin(u * 5 + seed), side * (np.cos(a) - np.cos(-0.22)) * r, max(-2, (np.sin(a) + 0.22) / 1.21 * tall)))
        R.append(thick * (1 - 0.62 * u ** 1.7) * (1 + 0.16 * np.exp(-(u / 0.10) ** 2)))
    if end < 1: R[-1] *= 0.75
    s.rod(P, R, dark=0.45 if side < 0 else 0.0)
    yy, xx = np.mgrid[0:H_, 0:W_]; sand = 2.6 + 3.0 * field(xx * 1.0 + 31 * seed, yy * 1.0, 5.0, 3)
    out = s.sheet(sand)
    crack = out.on & (np.abs((yy - 84) + 5 * np.sin(xx * 0.9 + seed) + 14 + 9 * h(seed, 3)) < 0.6) & (h(seed, 9) < 0.7); out.rgb[crack] *= 0.70
    return out, s.shade


def skull(turn=0.16):
    """The skull, right way up, on the sand: a high round back to it, brows over deep eyes, a long snout that falls away to the west, and teeth all along it."""
    W_, H_ = 170, 120; s = Solid(W_, H_, 104, 70); q = 0.34
    X, Y = np.meshgrid(np.arange(-92, 44, q), np.arange(-40, 40, q))
    ball = lambda cx, cy, a, b, top, p=2.0: top * np.clip(1 - (np.abs((X - cx) / a) ** p + np.abs((Y - cy) / b) ** p), 0, 1) ** 0.5
    z = np.maximum(ball(14, 0, 25, 21, 30), ball(24, 0, 17, 17, 33))
    w = 5.5 + 12.5 * np.clip((X + 86) / 92, 0, 1) ** 0.8; snout = (8 + 15 * np.clip((X + 86) / 92, 0, 1) ** 1.5) * np.clip(1 - np.abs(Y / w) ** 2.6, 0, 1) ** 0.5 * np.clip((X + 88) / 5, 0, 1) ** 0.5 * (X < 14)
    z = np.maximum(z, snout)
    for k in (-1, 1): z = np.maximum(z, ball(2, 19 * k, 14, 6.5, 24)); z = np.maximum(z, ball(26, 20 * k, 10, 9, 19)); z = np.maximum(z, ball(-12, 15 * k, 12, 5, 17))
    z = cv2.GaussianBlur(z, (0, 0), 3.2) * (z > 0.5)
    z += 1.5 * np.exp(-(Y / 2.2) ** 2) * (X > -60) * (X < 20) * (z > 3) - 1.6 * np.exp(-((np.abs(Y) - 5.2 - 0.05 * (X + 60)) / 1.5) ** 2) * (X > -78) * (X < -8) * (z > 3)      # a ridge down its middle, a groove to each side of it
    holes = np.zeros_like(z)
    for k in (-1, 1):
        e = np.clip(1.3 - np.hypot((X - 10) / 8.4, (Y - 17.5 * k) / 7.4), 0, 1); holes = np.maximum(holes, e)
        n = np.clip(1.3 - np.hypot((X + 16) / 5.2, (Y - 3.6 * k) / 2.2), 0, 1); holes = np.maximum(holes, n * 0.8)
        f = np.clip(1.2 - np.hypot((X - 32) / 6.0, (Y - 13.0 * k) / 4.0), 0, 1); holes = np.maximum(holes, f * 0.6)
    whole = z > 0.8; z = np.where(whole, np.maximum(z - 8 * np.clip(holes * 2, 0, 1), 3.4), z)
    gx, gy = np.gradient(z, q, axis=1), np.gradient(z, q, axis=0); gx, gy = cv2.GaussianBlur(gx, (0, 0), 1.6), cv2.GaussianBlur(gy, (0, 0), 1.6); n = 1 / np.sqrt(1 + gx * gx + gy * gy)
    lit = (-gx * L[0] - gy * L[1] + L[2]) * n
    t = 2.9 + 2.7 * lit - 1.3 * np.clip(1 - z / 9, 0, 1) - 6.0 * np.clip(holes * 2.2 - 0.2, 0, 1)
    for a, b in ((-34, 0.35), (-3, -0.25)): t -= 0.9 * (np.abs(X - a - b * np.abs(Y) - 1.6 * np.sin(Y * 0.8)) < 0.55) * (z > 6)                                    # where its plates meet
    c, d = np.cos(turn), np.sin(turn); on = whole
    for f in np.linspace(0, 1, 22):
        zz = z[on] * f; dim = 0 if f > 0.97 else 1.0 * (1 - f) + 0.35
        s.add((X * c + Y * d)[on], (-X * d + Y * c)[on], zz, t[on] - dim, key=(-X * d + Y * c)[on] + zz * 0.02)
    for k in range(13):                                                                            # its teeth, down the near side, longer in the middle
        x = -80 + k * 6.0; y = 5.5 + 12.5 * np.clip((x + 86) / 92, 0, 1) ** 0.8 - 0.6; long = 8.5 + 3.5 * np.sin(k / 12 * np.pi) - (4 if k in (4, 9) else 0)
        P = [(x + 0.8 * u, y + 1.6 + 1.0 * np.sin(u * 3), 9.4 - u * long) for u in np.linspace(0, 1, 6)]; P = [(a * c + b * d, -a * d + b * c, z_) for a, b, z_ in P]; s.rod(P, [2.1, 2.1, 1.9, 1.6, 1.1, 0.5], dark=-0.5)
    yy, xx = np.mgrid[0:H_, 0:W_]; sand = 1.0 + 3.4 * field(xx * 1.0, yy * 1.0, 11, 5); out = s.sheet(sand)
    return out, s.shade


def backbone(k, r, turn, low):
    """A bone of the back, half in the sand: a round body with a wing to each side and a crest."""
    s = Solid(48, 44, 24, 26); c, d = np.cos(turn), np.sin(turn); at = lambda x, y, z: (x * c - y * d, x * d + y * c, z - low)
    s.rod([at(0, -r * 1.9, r * 0.35), at(0, -r, r * 0.6), at(0, r, r * 0.6), at(0, r * 1.9, r * 0.35)], [r * 0.25, r * 0.42, r * 0.42, r * 0.25])
    s.rod([at(-r * 0.62, 0, r * 0.65), at(0, 0, r * 0.75), at(r * 0.62, 0, r * 0.65)], [r * 0.80, r * 0.70, r * 0.80])
    s.rod([at(0.5, 0, r * 1.1), at(r * 0.45, 0, r * 2.0)], [r * 0.34, r * 0.20], dark=-0.3)
    yy, xx = np.mgrid[0:44, 0:48]; return s.sheet(0.4 + 1.8 * field(xx + 17.0 * k, yy * 1.0, 4, 7)), s.shade


def whale():
    """All of it: (sheet, x, y, shadow) for each bone, its place on the sand from the middle of its chest."""
    out = []; axis = lambda x: 0.0016 * (x - 20) ** 2 - 5
    sk, sh = skull(); out.append((sk, -112, axis(-70) - 8, sh, "skull"))
    for k in range(9):
        x = -52 + 17.5 * k; big = np.sin(np.clip(0.22 + k * 0.098, 0, 1) * np.pi) ** 0.75; r, tall = 27 * big + 3, 50 * big + 4; thick = 4.3 * (0.62 + 0.38 * big)
        for side in (-1, 1):
            end = {(2, -1): 0.52, (6, 1): 0.40, (8, -1): 0.7}.get((k, side), 1.0)
            if (k, side) == (4, 1): continue                                                       # one is gone, and there one goes in
            s, sh = rib(x, side, r, tall, 15 * (0.6 + 0.4 * big) + 3 * h(k, side + 3), thick, end, seed=k * 2 + (side > 0)); out.append((s, x + 1.5 * (h(k, side + 5) - 0.5), axis(x) + side * (r + 2), sh, "rib"))
    for k in range(20):
        x = -62 + 13.0 * k if k < 12 else 94 + 11.2 * (k - 12) - 0.35 * (k - 12) ** 2; r = 6.2 if k < 11 else 6.2 * (1 - 0.085 * (k - 10)); y = axis(x) + (0.0 if k < 12 else 0.055 * (k - 12) ** 2 * 6)
        if k in (3, 7): continue
        a, b = x, axis(x); s, sh = backbone(k, max(1.9, r), 0.0032 * (x - 20), low=r * (0.45 if k < 11 else 0.25) + 1.2 * h(k, 4)); out.append((s, x, y, sh, "back"))
    return out


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((230, 480, 3), np.float32) + np.array([206, 168, 108]); parts = whale(); cx, cy = 230, 140
    for s, x, y, sh, _ in parts:
        X, Y = int(round(cx + x)) - s.ox, int(round(cy + y)) - s.oy; q = im[Y:Y + sh.shape[0], X:X + sh.shape[1]]; m = sh[:q.shape[0], :q.shape[1]]; q[m] = np.array([140, 104, 84])
    for s, x, y, sh, w in sorted(parts, key=lambda p: (p[4] != "back", p[2])):
        X, Y = int(round(cx + x)) - s.ox, int(round(cy + y)) - s.oy; q = im[Y:Y + sh.shape[0], X:X + sh.shape[1]]; m = s.on[:q.shape[0], :q.shape[1]]; q[m] = s.rgb[:q.shape[0], :q.shape[1]][m]
    Image.fromarray(im.astype(np.uint8)).resize((1920, 920), 0).save(sys.argv[1])
