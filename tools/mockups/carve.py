# Things carved from rounds, seen the game's way (25 December 2026; the owner, of the tavern: "fireplace inside - large mole next to it, fire outside, and roof of stand can all be improved! Think 3d-like, top down, amazing pixel art!"). A thing is put together as somebody is in sculpt.py, from rounds that flow into each
# other, but stands as things stand: what lies on the ground is true to the ground, a height goes straight up the screen (docs/art/view.md), the sun comes over the north-west, and a fire may burn in the middle of it and light what is about it. Every stone of a wall is a stone. carve.c looks at it; here each pixel
# takes the stuff that fills most of it, in the one of its tones that fits the light there, and the edges are put right as one would by hand. A place is (x, y, z): to the east, to the south (0 is the foot), and up.

import ctypes
import math
import os
import subprocess
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet  # noqa: E402
from sculpt import Frame, turn  # noqa: E402,F401

HERE = os.path.dirname(os.path.abspath(__file__)); LIB = os.path.join(os.path.dirname(os.path.dirname(HERE)), "build", "sculpt", "libcarve.so"); SRC = os.path.join(HERE, "carve.c")
if not os.path.exists(LIB) or os.path.getmtime(LIB) < os.path.getmtime(SRC): os.makedirs(os.path.dirname(LIB), exist_ok=True); subprocess.run(["gcc", "-O3", "-march=native", "-ffast-math", "-shared", "-fPIC", "-o", LIB, SRC, "-lm"], check=True)
C = ctypes.CDLL(LIB); P = np.ctypeslib.ndpointer(np.float32, flags="C"); I, F = ctypes.c_int, ctypes.c_float
C.look.argtypes = [P, I, P, I, I, I, I, I, F, F, F, F, P, P, I, P]; C.shadow.argtypes = [P, I, P, I, I, I, I, F, F, P, P]
LIMB, EGG, BENT, DISC, RING, BOX, TURNED, CLOTH, DRAPE = range(9); JOIN, CUT, KEEP = range(3)
EAST, SOUTH = 0.6, 0.32; SUN = np.array([-EAST, -SOUTH, 1.0]) / math.sqrt(EAST ** 2 + SOUTH ** 2 + 1)
SHEET = 49                                                                                                        # a cloth's lie is told on so many places each way


def ramp(s): return np.array([[int(c[i:i + 2], 16) for i in (0, 2, 4)] for c in s.replace("#", "").split()], float)


class Carve:
    """A thing under way: rounds in groups. What a round is of is the name of a stuff, or a function of the places (in its own frame) and how the skin lies there that gives a name for each."""
    def __init__(self, seed=1): self.rounds, self.what, self.cloths, self.g, self.f, self.k, self.fires, self.rng = [], [], [], 0, Frame(), 1.5, [], np.random.default_rng(seed)
    def group(self, frame=None, k=1.5): self.g += 1; self.f = frame or Frame(); self.k = k; return self
    def fire(self, at, reach): self.fires.append([*at, reach]); return self
    def _add(self, kind, a, of, tone, tex, k, op): r = np.zeros(40, np.float32); r[:4] = kind, self.g, op, (self.k if k is None else k) * self.f.big; r[4:4 + len(a)] = a; self.rounds.append(r); self.what.append((of, tone, tex, self.f)); return self
    def _of(self, c, yaw, pitch, roll): return [*self.f(c), *(self.f.A @ turn(yaw, pitch, roll)).T.ravel()]
    def limb(self, a, b, of, tone=0.0, tex=None, k=None, op=JOIN): return self._add(LIMB, [*self.f(a[:3]), a[3] * self.f.big, *self.f(b[:3]), b[3] * self.f.big], of, tone, tex, k, op)
    def bent(self, a, b, c, of, tone=0.0, tex=None, k=None, op=JOIN): b3 = 2 * np.asarray(b[:3], float) - (np.asarray(a[:3], float) + np.asarray(c[:3], float)) / 2; r3 = 2 * b[3] - (a[3] + c[3]) / 2; return self._add(BENT, [*self.f(a[:3]), a[3] * self.f.big, *self.f(b3), r3 * self.f.big, *self.f(c[:3]), c[3] * self.f.big], of, tone, tex, k, op)
    def egg(self, c, r, of, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(EGG, self._of(c, yaw, pitch, roll) + [q * self.f.big for q in r], of, tone, tex, k, op)
    def disc(self, c, r, thick, of, hang=0.0, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0, narrow=1.0): return self._add(DISC, self._of(c, yaw, pitch, roll) + [r * self.f.big, thick * self.f.big, hang * self.f.big, 1 / narrow ** 2], of, tone, tex, k, op)
    def ring(self, c, r, thick, of, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0, narrow=1.0): return self._add(RING, self._of(c, yaw, pitch, roll) + [r * self.f.big, thick * self.f.big, 1 / narrow ** 2], of, tone, tex, k, op)
    def box(self, c, r, of, soft=0.8, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(BOX, self._of(c, yaw, pitch, roll) + [q * self.f.big for q in r] + [soft * self.f.big], of, tone, tex, k, op)
    def block(self, x0, x1, y0, y1, z0, z1, of, soft=0.8, **q): return self.box(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), ((x1 - x0) / 2, (y1 - y0) / 2, (z1 - z0) / 2), of, soft, **q)
    def turned(self, c, profile, of, deep=1.0, tone=0.0, tex=None, k=None, op=JOIN, yaw=0, pitch=0, roll=0): return self._add(TURNED, self._of(c, yaw, pitch, roll) + [deep, len(profile)] + [q * self.f.big for p in profile for q in p], of, tone, tex, k, op)
    def cloth(self, x0, x1, y0, y1, high, of, thick=0.7, **q):
        """Cloth over a part of the ground: `high(x, y)` how high it lies there."""
        X, Y = np.meshgrid(np.linspace(x0, x1, SHEET), np.linspace(y0, y1, SHEET)); self.cloths.append(np.broadcast_to(high(X, Y), X.shape).astype(np.float32)); return self._add(CLOTH, [x0, x1, y0, y1, len(self.cloths) - 1, thick], of, q.get("tone", 0.0), q.get("tex"), 0.0, JOIN)
    def drape(self, x0, x1, z0, z1, forward, of, thick=0.7, scallops=0, deep=0.0, **q):
        """Cloth that hangs: `forward(x, z)` how far south it lies there; its lower edge in so many scallops, so deep."""
        X, Z = np.meshgrid(np.linspace(x0, x1, SHEET), np.linspace(z0, z1, SHEET)); self.cloths.append(np.broadcast_to(forward(X, Z), X.shape).astype(np.float32)); return self._add(DRAPE, [x0, x1, z0, z1, len(self.cloths) - 1, thick, scallops, deep], of, q.get("tone", 0.0), q.get("tex"), 0.0, JOIN)

    def _told(self): R = np.array(self.rounds, np.float32).reshape(-1); K = np.ascontiguousarray(np.array(self.cloths, np.float32)).reshape(-1) if self.cloths else np.zeros(SHEET * SHEET, np.float32); return R, len(self.rounds), K


def up(a, dy, dx, fill, H, W): return np.pad(a, 1, constant_values=fill)[1 + dy:1 + dy + H, 1 + dx:1 + dx + W]


def seen(s, dress, w, back, front, high, fine=4, base=0.30, sunny=2.85, sky=1.75, south=0.90, close=1.7, edge=0.8, warm=2.4, rim=0.45, cast=True, soft=True, dark=()):
    """
    The picture of a thing `w` wide, `back` deep to the north of its foot and `front` to the south, and `high` high: a sheet with its origin at the foot, `cast` where its shadow falls, `fire` how much of the fire's light each pixel has. `dress` gives each stuff its ramp, or two: by day, and by the fire.
    `dark`: stuffs that nothing lights (a hole). The numbers are how much each light gives: the sun, the sky, what comes back from the ground before it; how much a corner loses, and an edge.
    """
    R, n, K = s._told(); W, H = w, back + high + front + 1; ox, oy = w // 2, back + high; q = np.zeros(W * H * fine * fine * 12, np.float32); fires = np.array(s.fires or [[0, 0, 0, 1]], np.float32).reshape(-1)
    C.look(R, n, K, SHEET, SHEET, W, H, fine, ox, oy, 1.0, float(high), SUN.astype(np.float32), fires, len(s.fires), q); q = q.reshape(H * fine, W * fine, 12); hit = q[..., 0] > 0; who = q[..., 1].astype(int); p = q[..., 2:5].astype(float); N = q[..., 5:8].astype(float); open_, sun, along, fire = (q[..., k].astype(float) for k in (8, 9, 10, 11))
    light = base + sunny * np.maximum(0, N @ SUN) * sun + sky * (0.42 + 0.58 * N[..., 2]) * (0.3 + 0.7 * open_) + south * np.maximum(0, N[..., 1]) * (0.35 + 0.65 * open_) - close * (1 - open_)
    names, of, near, own_ = [], np.full(hit.shape, -1), np.where(hit, p[..., 1] + p[..., 2], -999.0), np.zeros(hit.shape)
    def number(name):
        if name not in names: names.append(name)
        return names.index(name)
    for i, (stuff, tone, tex, frame) in enumerate(s.what):
        m = hit & (who == i)
        if not m.any(): continue
        a = frame.back(p[m]); b = frame.back(p[m] + N[m]) - a
        if callable(stuff): got = np.asarray(stuff(a, b, along[m])); of[m] = np.array([number(str(g)) for g in np.unique(got)])[np.unique(got, return_inverse=True)[1]]
        else: of[m] = number(stuff)
        light[m] += tone(a, b, along[m]) if callable(tone) else tone
        if tex: own_[m] += tex(a, b, along[m])
    for name in dark:
        if name in names: light[of == names.index(name)] = 0.0
    cell = lambda a: a.reshape(H, fine, W, fine).transpose(0, 2, 1, 3).reshape(H, W, fine * fine); O, Lg, D, T, Fi, Nz = cell(of), cell(light), cell(near), cell(own_), cell(fire), cell(N[..., 2]); count = np.stack([(O == k).sum(-1) for k in range(len(names))], -1); on = count.sum(-1) >= fine * fine * 0.5; best = np.where(on, count.argmax(-1), -1); same = O == best[..., None]
    many = np.maximum(1, same.sum(-1)); tone, far, own, fi, nz = ((a * same).sum(-1) / many for a in (Lg, D, T, Fi, Nz)); far[~on] = -999; U = lambda a, dy, dx, fill: up(a, dy, dx, fill, H, W)
    if soft:                                                                                                       # light lies in clean patches: smoothed within a stuff, where it is one surface
        total, weight = tone * 3, np.full(tone.shape, 3.0)
        for dy, dx, k in ((1, 0, 1.0), (-1, 0, 1.0), (0, 1, 1.0), (0, -1, 1.0), (1, 1, 0.5), (1, -1, 0.5), (-1, 1, 0.5), (-1, -1, 0.5)): ok = k * ((U(best, dy, dx, -1) == best) & (np.abs(U(far, dy, dx, -999) - far) < 1.6)); total += ok * U(tone, dy, dx, 0.0); weight += ok
        tone = total / weight
    tone = tone + own
    for dy, dx, k in ((1, 0, 1.0), (0, 1, 0.8)): tone -= edge * k * (on & ~U(on, dy, dx, False))                   # its own dark where it ends, on the side away from the light
    for dy, dx, k in ((-1, 0, 1.0), (0, -1, 0.8)): tone += rim * k * (on & (~U(on, dy, dx, False) | (far - U(far, dy, dx, -999) > 2.0)) & (nz > 0.25))      # and a line of light where it is turned to it
    for dy, dx, k in ((1, 0, 0.55), (0, 1, 0.3), (0, -1, 0.7), (-1, 0, 0.7)): tone -= k * (on & U(on, dy, dx, False) & (U(far, dy, dx, -999) - far > 2.0))   # what lies behind something is darker beside it
    tone += warm * fi; idx = np.clip(np.round(tone), 0, 6).astype(int); hot = np.digitize(fi, (0.12, 0.31))        # by day, by half the fire's light, by all of it
    for _ in range(2):                                                                                             # no pixel alone in its tone
        nb = np.stack([np.where(U(best, dy, dx, -1) == best, U(idx, dy, dx, -9), -9) for dy, dx in ((-1, 0), (1, 0), (0, -1), (0, 1))]); alone = on & ((nb == idx).sum(0) == 0) & ((nb >= 0).sum(0) >= 3); mode = np.zeros(idx.shape, int); most = np.zeros(idx.shape, int)
        for t in range(7): c = (nb == t).sum(0); mode = np.where(c > most, t, mode); most = np.maximum(c, most)
        idx = np.where(alone & (most > 0), mode, idx)
    o = Sheet(W, H, ox, oy); o.on[:] = on; o.glow = None; o.cast = None; o.fire = fi; o.kind = best; o.names = names; o.near = far; o.tone = idx; o.y = np.where(on, (far + np.arange(H)[:, None] - oy + 0.5) / 2, -999.0)
    for k, name in enumerate(names):
        d = dress[name]; two = isinstance(d, tuple); m = best == k
        if two:
            for q, tones in enumerate((d[0], np.round((d[0] + d[1]) / 2), d[1])): o.rgb[m & (hot == q)] = tones[idx[m & (hot == q)]]
        else: o.rgb[m] = d[idx[m]]
    if cast:
        cw, ch = W + int(EAST * high) + 2, H + int(SOUTH * high) + 2; c = np.zeros(cw * ch, np.float32); C.shadow(R, n, K, SHEET, SHEET, cw, ch, ox, oy, SUN.astype(np.float32), c); o.cast = c.reshape(ch, cw) > 0.5
    return o
