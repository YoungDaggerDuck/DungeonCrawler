# Swords as solid things (decision 0238; the owner, 30 December: "Give all of them love, iterate, make better and more clean semi 3D ... examine and analyze core keeper and stardew valley as they have same top-down approach!"). A sword here is no picture: it says of each point of it what it is
# made of and which way it faces. What one sees is worked out for each way it points: every plane has one flat tone, by how it faces the light, which comes from the upper left as it does on everything. So a blade turns in the light as it is swung: the side that was bright goes dark, and the other
# lights up. RelicArt.cs does the same in the game from what export_relics.py writes.
#
# What was learned from the swords of games one knows (measured, 30 December; nothing of them is copied): one clear outline that is narrow at the hand, broader before the point; two or three planes with a clean line between them and no specks on them; darker at the hand and brightest at the
# point; a guard of another colour, small and curled; a stone where they meet; and the end of the handle in the blade's own colour. Seven to fourteen tones for all of it.
#
#   python3 -W ignore tools/mockups/blades.py out.png ["title"]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import hexc  # noqa: E402

FINE = 3                                                                      # points to a pixel, each way
LIGHT = np.array([-0.52, -0.66, 0.54]); LIGHT /= np.linalg.norm(LIGHT)        # where the light is: left, up the screen, and toward us
IN_BAG = np.array([0.50, -0.66, 0.56])                                       # in the bag, where they all point up to the left, it comes from the other side, or both sides of a blade would look alike
LEAST = 0.40                                                                  # its two sides never look alike: as it points right at the light the brightness leaps from one to the other
SLOPES, TURNS = (0.0, 0.3, 0.55, 0.62, 0.78, 1.1, 1.5, 2.4), 12                    # written out, a side leans one of so many steps in one of so many directions
STEPS = (-0.20, 0.14, 0.42, 0.68, 0.90)                                       # from how much light on each of the six tones is taken



def coded(s):
    """Which way each point of a sword faces, as a number: 0 is flat, then by how steep it is and in which direction."""
    n = s.n; sx, st = n[..., 0] / n[..., 2], n[..., 1] / n[..., 2]; k = np.argmin(np.abs(np.hypot(sx, st)[..., None] - np.array(SLOPES)), -1); a = np.round(np.arctan2(st, sx) / (2 * np.pi) * TURNS).astype(int) % TURNS; return np.where(k == 0, 0, 1 + a + TURNS * (k - 1))


class Sword:
    """`long` pixels from the end of the handle to the point, held `hold` from there. Across, 0 is its middle and what is to the right as it points up is more than 0. Every stuff is a row of six tones, dark to light; one that ends in a * gives light, and is a tone lighter than it would be, never darker than its third."""

    def __init__(self, long, hold, wide=30, **stuffs):
        self.long, self.hold, self.wide, self.guard = long, hold, wide, 10.0; self.names = list(stuffs); self.ramps = [[hexc(c) for c in v.rstrip("*").split()] for v in stuffs.values()]; self.glows = [v.endswith("*") for v in stuffs.values()]
        h, w = int(np.ceil((long + 2) * FINE)), wide * FINE; self.T = ((np.arange(h) + 0.5) / FINE - 1)[:, None] * np.ones(w); self.X = ((np.arange(w) + 0.5) / FINE - wide / 2)[None, :] * np.ones((h, 1))
        self.stuff = np.full((h, w), -1); self.n = np.zeros((h, w, 3)); self.n[..., 2] = 1

    def put(self, where, stuff, across=0.0, along=0.0):
        """What is there, and how it leans: across (to its right) and along (to its point), as slopes."""
        a, b = np.broadcast_to(across, self.T.shape), np.broadcast_to(along, self.T.shape); k = np.sqrt(a * a + b * b + 1); self.stuff[where] = self.names.index(stuff)
        for i, v in enumerate((a / k, b / k, 1 / k)): self.n[..., i][where] = v[where]

    # ---- parts ----

    def blade(self, half, stuffs, axis=None, ridge=0.0, lean=0.5, edge=1.1, steep=1.7, flat=0.0, right=None):
        """A blade: how broad it is to either side at so far along ((t, half), ...); two planes that meet at a ridge, or three with a flat one `flat` broad to either side of it; an edge that falls away steeply. `stuffs` says of what it is from where on."""
        T, X = self.T, self.X - (axis(self.T) if axis else 0.0); l = np.interp(T[:, 0], [p[0] for p in half], [p[1] for p in half])[:, None]; r = l if right is None else np.interp(T[:, 0], [p[0] for p in right], [p[1] for p in right])[:, None]
        on = (T >= half[0][0]) & (T <= half[-1][0]) & (X >= -l) & (X <= r); s = np.where(np.abs(X - ridge) <= flat, 0.0, np.where(X < ridge, -lean, lean)); s = np.where(X < -l + edge, -steep, np.where(X > r - edge, steep, s))
        for k, (t, stuff) in enumerate(stuffs): self.put(on & (T >= t - 0.35 * np.abs(X)) if k else on, stuff, s)
        return on

    def tube(self, points, radius, stuff, round_=1.0):
        """Something round along a line from point to point ((across, along), ...), so thick at its beginning and at its end."""
        P = np.array(points, float); best = np.full(self.T.shape, 1e9); sx, st, rr = (np.zeros(self.T.shape) for _ in range(3)); n = len(P) - 1; lens = np.concatenate([[0], np.cumsum(np.hypot(*(P[1:] - P[:-1]).T))]); rad = np.array(radius if hasattr(radius, "__len__") else [radius, radius], float)
        for k in range(n):
            a, d = P[k], P[k + 1] - P[k]; L = np.hypot(*d); u = np.clip(((self.X - a[0]) * d[0] + (self.T - a[1]) * d[1]) / (L * L), 0, 1); dx, dt = self.X - a[0] - u * d[0], self.T - a[1] - u * d[1]; far = np.hypot(dx, dt); near = far < best
            r = np.interp((lens[k] + u * L) / lens[-1], np.linspace(0, 1, len(rad)), rad); best = np.where(near, far, best); sx, st, rr = np.where(near, dx, sx), np.where(near, dt, st), np.where(near, r, rr)
        on = best <= rr; q = np.clip(best / np.maximum(rr, 1e-6), 0, 0.96); up = np.sqrt(1 - q * q); self.put(on, stuff, round_ * sx / np.maximum(rr, 1e-6) / np.maximum(up, 0.35), round_ * st / np.maximum(rr, 1e-6) / np.maximum(up, 0.35)); return on

    def ball(self, x, t, r, stuff, tall=1.0):
        dx, dt = (self.X - x) / r, (self.T - t) / (r * tall); q = dx * dx + dt * dt; on = q <= 1; up = np.sqrt(np.clip(1 - q, 0.10, 1)); self.put(on, stuff, dx / up, dt / up); return on

    def shard(self, x0, t0, x1, t1, r, stuff, turn=0.0):
        """A crystal that comes out there and has its point there: three sides of it are seen, and its end is cut to a point."""
        d = np.array((x1 - x0, t1 - t0), float); L = np.hypot(*d); d /= L; u = (self.X - x0) * d[0] + (self.T - t0) * d[1]; v = (self.X - x0) * d[1] - (self.T - t0) * d[0]; half = np.where(u < L * 0.62, r * (0.82 + 0.18 * np.clip(u / (L * 0.4), 0, 1)), r * (L - u) / (L * 0.38)); on = (u >= 0) & (u <= L) & (np.abs(v) <= half)
        lean = np.where(v < -r * 0.34 + turn, -0.85, np.where(v > r * 0.34 + turn, 0.85, 0.0)); end = np.where(u > L * 0.62, 0.5, 0.0); self.put(on, stuff, lean * d[1] + end * d[0], -lean * d[0] + end * d[1]); return on

    def flat(self, where, stuff): self.put(where, stuff, 0.0, 0.0)

    def gem(self, x, t, r, stuff, dark=None):
        """A cut stone in a setting: four planes and a flat top."""
        dx, dt = self.X - x, self.T - t; q = np.abs(dx) + np.abs(dt)
        if dark: self.ball(x, t, r + 1.0, dark)
        self.put(q <= r * 1.25, stuff, np.sign(dx) * 0.9, np.sign(dt) * 0.9); self.put(q <= r * 0.55, stuff, 0, 0)

    def glass(self, x, t, r, stuff, ring=None):
        """A round glass with light in it: brightest in its middle, a little over to where the light comes from, and deeper at its rim."""
        if ring: self.ball(x, t, r + 1.1, ring)
        q = np.hypot(self.X - x, self.T - t) / r; self.put(q <= 1, stuff, 0, 0); self.put((q <= 1) & (q > 0.66), stuff, 1.4 * (self.X - x) / r, 1.4 * (self.T - t) / r)

    def star(self, x, t, r, stuff, arms=None):
        """A star of four points: its middle, and its arms fainter."""
        a, b = np.abs(self.X - x), np.abs(self.T - t); self.flat((a + b * 3.2 <= r) | (b + a * 3.2 <= r), arms or stuff); self.flat(a + b <= r * 0.42, stuff)

    def grip(self, t0, t1, a, b, r=1.35, turn=2.2):
        """What the hand holds: bound round and round, light and dark."""
        q = np.clip(self.X / r, -0.96, 0.96); on = (np.abs(self.X) <= r) & (self.T >= t0) & (self.T <= t1); s = q / np.sqrt(1 - q * q); first = ((self.T + 0.45 * self.X) % turn) < turn * 0.55; self.put(on & first, a, s); self.put(on & ~first, b, s)

    # ---- what is seen ----

    def short(self, guard, to):
        """The same sword with its blade drawn together, for the bag: as it is up to `guard`, and `to` long in all."""
        s = Sword.__new__(Sword); s.__dict__.update(self.__dict__); h = int(np.ceil((to + 2) * FINE)); t = (np.arange(h) + 0.5) / FINE - 1; T = np.where(t <= guard, t, guard + (t - guard) * (self.long - guard) / (to - guard)); i = np.clip(np.floor((T + 1) * FINE).astype(int), 0, len(self.stuff) - 1)
        s.stuff, s.n, s.long = self.stuff[i], self.n[i], to; s.T, s.X = t[:, None] * np.ones(self.X.shape[1]), self.X[:1] * np.ones((h, 1)); return s

    def seen(self, turn, mirrored=False, size=1.0, tidy=True, sun=LIGHT):
        """The picture as it points a way (radians, 0 to the right, as the clock turns), and the pixel that is held. Each pixel is what most of nine points in it are."""
        dx, dy = np.cos(turn), np.sin(turn); rx, ry = (-dy, dx) if not mirrored else (dy, -dx); far = int(np.ceil(max(self.long - self.hold, self.hold) * size + self.wide / 2 * size)) + 2; side = 2 * far + 1; g = np.arange(side) - far
        votes = np.zeros((side, side, len(self.names)), int); light = np.zeros((side, side, len(self.names)))
        n = self.n; ls = sun[0] * rx + sun[1] * ry, sun[0] * dx + sun[1] * dy, sun[2]; ls = (np.copysign(max(abs(ls[0]), LEAST), ls[0]), ls[1], ls[2]); lit = n[..., 0] * ls[0] + n[..., 1] * ls[1] + n[..., 2] * ls[2]; h, w = self.stuff.shape
        for oy in (-1, 0, 1):
            for ox in (-1, 0, 1):
                px, py = np.meshgrid(g + ox / 3, g + oy / 3); t = (px * dx + py * dy) / size + self.hold; x = (px * rx + py * ry) / size; i = np.floor((t + 1) * FINE).astype(int); j = np.floor((x + self.wide / 2) * FINE).astype(int); ok = (i >= 0) & (j >= 0) & (i < h) & (j < w); ii, jj = np.where(ok, i, 0), np.where(ok, j, 0); st = np.where(ok, self.stuff[ii, jj], -1); v = lit[ii, jj]
                for k in range(len(self.names)): m = st == k; votes[..., k] += m; light[..., k] += np.where(m, v, 0)
        full = votes.sum(-1); on = full >= 5
        if tidy:                                                              # no pixel alone, and no hole of one
            p = np.pad(on, 1).astype(int); near = p[:-2, 1:-1] + p[2:, 1:-1] + p[1:-1, :-2] + p[1:-1, 2:]; on = (on & (near > 0)) | (~on & (near == 4) & (full > 0))
        k = votes.argmax(-1); v = np.take_along_axis(light, k[..., None], -1)[..., 0] / np.maximum(np.take_along_axis(votes, k[..., None], -1)[..., 0], 1); step = np.digitize(v, STEPS); out = np.zeros((side, side, 4), np.uint8)
        for q in range(len(self.names)):
            m = on & (k == q); s = np.clip(step + 1, 2, 5) if self.glows[q] else step
            for b in range(6): z = m & (s == b); out[z, :3] = np.clip(np.round(self.ramps[q][b]), 0, 255); out[z, 3] = 255
        return out, far
