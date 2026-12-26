# Beasts in one skin (the owner, 25 December 2026, of the fish: "Better coherent quality! Not parts plastered together! Show them all love"). sculpt.py puts a figure together out of round parts, and one sees the seams. Here a body is one surface from its nose to its tail: a line through its
# middle, how high it is above and below that all along, and light on what that makes; colours are laid on the skin by where on it they are. A fin is a membrane between two lines, the first of which lies on the body: it leaves the body in the body's colour and turns into its own on the way out.
# Everything is drawn many times finer than a pixel and then decided pixel by pixel, in seven tones that lie in clean patches.
#
# A place is (x, z): towards the head, and up, from the middle of a square sixteen across.

import math

import numpy as np
from scipy.interpolate import PchipInterpolator

LIGHT = np.array([-0.24, 0.66, 0.70]); LIGHT = LIGHT / np.linalg.norm(LIGHT)
BOUNCE = np.array([0.25, 0.30, -0.92])


def curve(points, n=140):
    """A smooth line through some places, evenly walked along."""
    p = np.asarray(points, float)
    if len(p) == 2: q = p[0] + (p[1] - p[0]) * np.linspace(0, 1, n)[:, None]; return q
    d = np.concatenate([[0], np.cumsum(np.sqrt(np.hypot(*(p[1:] - p[:-1]).T)) + 1e-9)]); e = np.vstack([2 * p[0] - p[1], p, 2 * p[-1] - p[-2]]); de = np.concatenate([[-d[1]], d, [2 * d[-1] - d[-2]]]); out = []
    for t in np.linspace(0, d[-1], 6 * n):
        k = min(len(p) - 2, max(0, int(np.searchsorted(d, t, "right") - 1))); P, T = e[k:k + 4], de[k:k + 4]
        A = [P[i] * (T[i + 1] - t) / (T[i + 1] - T[i]) + P[i + 1] * (t - T[i]) / (T[i + 1] - T[i]) for i in range(3)]; B = [A[i] * (T[i + 2] - t) / (T[i + 2] - T[i]) + A[i + 1] * (t - T[i]) / (T[i + 2] - T[i]) for i in range(2)]; out.append(B[0] * (T[2] - t) / (T[2] - T[1]) + B[1] * (t - T[1]) / (T[2] - T[1]))
    q = np.array(out); s = np.concatenate([[0], np.cumsum(np.hypot(*(q[1:] - q[:-1]).T))]); w = np.linspace(0, s[-1], n); return np.stack([np.interp(w, s, q[:, 0]), np.interp(w, s, q[:, 1])], 1)


def keyed(keys):
    """A number that goes smoothly from one of its keys to the next, and never beyond them."""
    if callable(keys): return keys
    if np.isscalar(keys): return lambda u, k=float(keys): np.full(np.shape(u), k)
    k = np.asarray(keys, float); f = PchipInterpolator(k[:, 0], k[:, 1]); lo, hi = k[0, 0], k[-1, 0]; return lambda u: f(np.clip(u, lo, hi))


def step(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)


class Body:
    """One surface: a line through its middle, and how high it is above and below that all along, from 0 at the first end of the line to 1 at the last."""
    def __init__(s, skin, spine, top, bot, thick=0.85, flat=2.2, y0=0.0, cut=False):
        s.line = curve(spine); s.top, s.bot = keyed(top), keyed(bot); m = len(s.line); us = np.linspace(0, 1, m); s.long = float(np.hypot(*(s.line[1:] - s.line[:-1]).T).sum()); T = np.gradient(s.line, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True) + 1e-9; s.way = T
        # Its own up, whichever way it goes: that side of the line that the first of its places has above it.
        s.up = np.stack([T[:, 1], -T[:, 0]], 1); s.up *= 1 if s.up[0, 1] > 0 or abs(s.up[0, 1]) < 0.3 and s.up[m // 2, 1] > 0 else -1
        X, Z = skin.x, skin.z; best = np.full(X.shape, 1e9, np.float32); at = np.zeros(X.shape, np.int32)
        for k in range(m): d = (X - s.line[k, 0]) ** 2 + (Z - s.line[k, 1]) ** 2; near = d < best; best = np.where(near, d, best); at = np.where(near, k, at)
        dx, dz = X - s.line[at, 0], Z - s.line[at, 1]; along = (dx * T[at, 0] + dz * T[at, 1]) / s.long; s.u = np.clip(us[at] + along, 0, 1); side = np.where(dx * s.up[at, 0] + dz * s.up[at, 1] >= 0, 1.0, -1.0); r = np.where(side > 0, s.top(s.u), s.bot(s.u)); s.v = side * np.sqrt(best) / np.maximum(r, 1e-6)
        s.on = np.abs(s.v) <= 1; s.on &= us[at] + along <= 1 + 0.2 / s.long if cut else True; deep = thick * 0.5 * (s.top(s.u) + s.bot(s.u)); s.y = np.where(s.on, y0 + deep * np.maximum(0, 1 - np.abs(s.v) ** flat) ** (1 / flat), 0); s.y0 = y0

    def at(s, u, v=0.0):
        """Where something is that lies so far along and so far up (1 on its back, −1 on its belly)."""
        k = np.clip(u, 0, 1) * (len(s.line) - 1); i = np.clip(np.floor(k).astype(int), 0, len(s.line) - 2); f = np.asarray(k - i)[..., None]; p = s.line[i] * (1 - f) + s.line[i + 1] * f; n = s.up[i] * (1 - f) + s.up[i + 1] * f; h = np.where(np.asarray(v) >= 0, s.top(u), s.bot(u)); return p + n * (np.asarray(v) * h)[..., None]



def smooth(q, wide, skin):
    from scipy.ndimage import gaussian_filter
    return gaussian_filter(q.astype(float), wide / skin.cell)


class Joined:
    """Several bodies grown together into one: where two meet, the skin goes over from the one to the other, and the corner between them is filled in. It is where each of them is, along and up, for whatever is laid on it."""
    def __init__(s, skin, bodies, k=1.6, fillet=0.30, y0=0.0):
        ys = np.stack([np.where(b.on, b.y, 0) for b in bodies]); most = ys.argmax(0); s.y = np.log(np.exp(k * ys).sum(0) - (len(bodies) - 1)) / k; on = np.any([b.on for b in bodies], 0); s.on = smooth(on, fillet, skin) > 0.5 if fillet else on; s.y = np.where(s.on, np.maximum(0, smooth(s.y, 0.10, skin)), 0); pick = lambda f: np.take_along_axis(np.stack([getattr(b, f) for b in bodies]), most[None], 0)[0]
        s.u, s.v, s.of, s.first = pick("u"), pick("v"), most, bodies[0]; s.long = bodies[0].long; s.top, s.bot, s.at = bodies[0].top, bodies[0].bot, bodies[0].at


class Round:
    """A body about a middle, by how far its edge is from there each way: a disc, a star, a ball with spikes. Along is round about it (0 to the head, 0.25 up), up is how near to the middle: 1 there, −1 at the edge."""
    def __init__(s, skin, x, z, far, thick=0.6, flat=2.0):
        dx, dz = skin.x - x, skin.z - z; a = np.arctan2(dz, dx); s.u = np.mod(a / (2 * math.pi), 1.0); r = far(a); d = np.hypot(dx, dz) / r; s.on = d <= 1; s.t = d; s.v = 1 - 2 * np.minimum(d, 1); deep = thick * np.median(r); s.y = np.where(s.on, deep * np.maximum(0, 1 - d ** flat) ** (1 / flat), 0); s.long = 2 * np.median(r); s.x0, s.z0, s.far = x, z, far
        s.top = s.bot = lambda u: np.full(np.shape(u), np.median(r))

    def at(s, u, v=0.0): a = 2 * math.pi * np.asarray(u); r = s.far(a) * (1 - np.asarray(v)) / 2; return np.stack([s.x0 + r * np.cos(a), s.z0 + r * np.sin(a)], -1)


class Puffs:
    """Many small balls that are one cloud."""
    def __init__(s, skin, balls, k=1.5):
        ys = np.stack([np.sqrt(np.maximum(0, r * r - (skin.x - x) ** 2 - (skin.z - z) ** 2)) for x, z, r in balls]); s.on = ys.max(0) > 0; s.y = np.where(s.on, np.log(np.exp(k * ys).sum(0) - (len(balls) - 1)) / k, 0); lo, hi = min(x - r for x, _, r in balls), max(x + r for x, _, r in balls); zl, zh = min(z - r for _, z, r in balls), max(z + r for _, z, r in balls); s.u = np.clip((hi - skin.x) / (hi - lo), 0, 1); s.v = np.clip((skin.z - (zl + zh) / 2) / ((zh - zl) / 2), -1, 1); s.long = hi - lo; s.hi, s.lo, s.zl, s.zh = hi, lo, zl, zh
        s.top = s.bot = lambda u: np.full(np.shape(u), (zh - zl) / 2)

    def at(s, u, v=0.0): return np.stack([s.hi - np.asarray(u) * (s.hi - s.lo), (s.zl + s.zh) / 2 + np.asarray(v) * (s.zh - s.zl) / 2], -1)


class Flat:
    """A body by its outline, a closed line through these places, blown up like a pillow: how thick, and how far in from its edge it is so thick."""
    def __init__(s, skin, outline, thick=1.2, inward=2.2, soft=0.25):
        from scipy.ndimage import distance_transform_edt
        p = np.asarray(outline, float); q = curve(np.vstack([p[-2:], p, p[:2]]), 400); keep = slice(None); x, z = skin.x, skin.z; on = np.zeros(x.shape, bool); r = curve(np.vstack([p, p[:1]]), 420); n = len(r)
        for k in range(n):                                                                                           # inside or out, line by line
            (x1, z1), (x2, z2) = r[k], r[(k + 1) % n]; cross = (z1 > z) != (z2 > z); on ^= cross & (x < (x2 - x1) * (z - z1) / (z2 - z1 + 1e-12) + x1)
        d = distance_transform_edt(on) * skin.cell; h = np.minimum(d / inward, 1); s.on = on; s.y = np.where(on, np.maximum(0, smooth(thick * np.sqrt(np.maximum(0, 1 - (1 - h) ** 2)), soft, skin)), 0); s.d = d; lo, hi, zl, zh = p[:, 0].min(), p[:, 0].max(), p[:, 1].min(), p[:, 1].max(); s.u = np.clip((hi - x) / (hi - lo), 0, 1); s.v = np.clip((z - (zl + zh) / 2) / ((zh - zl) / 2), -1, 1); s.long = hi - lo; s.box = (lo, hi, zl, zh)
        s.top = s.bot = lambda u: np.full(np.shape(u), (zh - zl) / 2)

    def at(s, u, v=0.0): lo, hi, zl, zh = s.box; return np.stack([hi - np.asarray(u) * (hi - lo), (zl + zh) / 2 + np.asarray(v) * (zh - zl) / 2], -1)


class Glider:
    """A ray as one sees it from above: its whole outline, body and wings, is one surface. A ridge runs down its middle, and each wing goes up from there and down to its tip. `w` is how far out on a wing a place is (0 the middle, 1 the tip) and `r` how far back between its two edges."""
    def __init__(s, skin, outline, ridge=1.5, broad=1.3, bend=0.9, span=None):
        p = np.asarray(outline, float); q = curve(np.vstack([p, p[:1]]), 700) if len(p) < 200 else p; n = len(q); x, z = skin.x, skin.z; on = np.zeros(x.shape, bool)
        for k in range(n):
            (x1, z1), (x2, z2) = q[k], q[(k + 1) % n]; cross = (z1 > z) != (z2 > z); on ^= cross & (x < (x2 - x1) * (z - z1) / (z2 - z1 + 1e-12) + x1)
        hi, lo = q[:, 1].max(), q[:, 1].min(); s.on = on; s.w = np.clip(np.where(z >= 0, z / hi, z / lo), 0, 1); at = np.clip(np.floor((z + 9) / 0.05).astype(int), 0, 359); far, near = np.full(360, -99.0), np.full(360, 99.0); np.maximum.at(far, at[on], x[on]); np.minimum.at(near, at[on], x[on]); wide = np.maximum(0.3, far[at] - near[at]); s.r = np.where(on, np.clip((far[at] - x) / wide, 0, 1), 0)
        x0, x1 = q[:, 0].min(), q[:, 0].max(); mid = np.clip((x - x0) / (x1 - x0), 0, 1); s.y = np.where(on, smooth(ridge * np.exp(-(z / broad) ** 2) * np.sin(math.pi * np.clip(0.04 + 0.92 * mid, 0, 1)) ** 0.6 + bend * np.sin(math.pi * s.w ** 0.85) * (1 - 0.45 * s.r) + 0.35 * (1 - s.r) ** 2, 0.12, skin), 0); s.u, s.v = s.r, 1 - 2 * s.w; s.long = x1 - x0; s.top = s.bot = lambda u: np.full(np.shape(u), hi)
        from scipy.ndimage import distance_transform_edt
        s.d = distance_transform_edt(on) * skin.cell


class Skin:
    def __init__(s, ramps, n, tilt=0):
        s.ramps, s.names, s.n, s.S = ramps, sorted(ramps), n, 6 if n > 30 else 12; s.fine = n > 30; m = n * s.S; c = (np.arange(m) + 0.5) / m * 16 - 8; X, Z = np.meshgrid(c, -c); t = math.radians(tilt); s.x, s.z = X * math.cos(t) - Z * math.sin(t), X * math.sin(t) + Z * math.cos(t); s.tilt = t; s.cell = 16.0 / m; s.px = 16.0 / n
        s.on = np.zeros((m, m), bool); s.tone = np.zeros((m, m)); s.a = np.zeros((m, m), int); s.b = np.zeros((m, m), int); s.mix = np.zeros((m, m)); s.after = []

    def of(s, name): return s.names.index(name)

    def lay(s, on, tone, a, b=None, mix=0.0, shadow=0.0):
        """Lays something over all there is so far, with its shadow on that."""
        if shadow:
            dy, dx = int(round(0.55 / s.cell)), int(round(0.30 / s.cell)); cast = np.zeros_like(on); cast[dy:, dx:] = on[:-dy, :-dx]; s.tone[cast & s.on & ~on] -= shadow
        A = s.of(a) if isinstance(a, str) else a; B = A if b is None else s.of(b) if isinstance(b, str) else b
        for field, v in ((s.tone, tone), (s.a, A), (s.b, B), (s.mix, mix)): field[on] = np.broadcast_to(v, on.shape)[on]
        s.on |= on

    def light(s, y, gloss=0.0):
        """The tone of a surface by its height towards us: light from the upper left, a little of it back up from below, and a wet shine."""
        gy, gx = np.gradient(y, s.cell); N = np.stack([-gx, np.ones_like(y), gy], -1); N /= np.linalg.norm(N, axis=-1, keepdims=True); d = N @ LIGHT; t = 0.25 + 5.0 * np.maximum(0, d) + 1.0 * np.maximum(0, N @ BOUNCE)
        if gloss: t = t + gloss * step(0.955, 0.985, d)
        return t

    def zoned(s, zones, at):
        """One colour after another, by a number that goes from 0 to 1 over what is painted: each goes over into the next."""
        us, names = [q[0] for q in zones], np.array([s.of(q[1]) for q in zones]); k = np.clip(np.searchsorted(us, at) - 1, 0, len(us) - 2); u0, u1 = np.array(us)[k], np.array(us)[k + 1]; return names[k], names[k + 1], step(0.15, 0.85, np.clip((at - u0) / (u1 - u0), 0, 1))

    # ---- A body ----
    def body(s, b, a, belly=None, line=-0.25, soft=0.30, tone=0.0, marks=(), gloss=0.9, shadow=0.0, shade=None, head=None, lift=1.3, zones=None):
        """Its skin: `a` on the back and, from `line` on downwards, `belly`; and whatever marks are laid on it: each says where (on), and what is there (tone, and another stuff if it is one)."""
        t = s.light(b.y, gloss) + tone; A = np.full(b.on.shape, s.of(a)); B = np.full(b.on.shape, s.of(belly or a)); mix = np.zeros(b.on.shape)
        if belly: at = keyed(line)(b.u); mix = 1 - step(at - soft / 2, at + soft / 2, b.v); t = t + lift * mix
        if zones:                                                                                                    # one colour after another along it, each going over into the next
            A, B, mix = s.zoned(zones, getattr(b, "w", b.u))
        if head: name, where, w = head; h_ = 1 - step(where - w / 2, where + w / 2, b.u + 0.05 * (1 - b.v ** 2)); go = h_ > 0.02; use = go & (mix < 0.5); A = np.where(use, s.of(name), A); B = np.where(use, s.of(a), B); mix = np.where(use, 1 - h_, mix)
        if shade is not None: t = t + shade(b)
        for m in marks:
            got = m(s, b)
            if got is None: continue
            on, dt, stuff, much = got; t = t + np.where(on, dt, 0)
            if stuff is not None: A = np.where(on, s.of(stuff), A); B = np.where(on, s.of(stuff), B); mix = np.where(on, 0, mix)
        s.lay(b.on, t, A, B, mix, shadow); return b

    # ---- A fin ----
    def fin(s, base, edge, a, b, rays=6, tone=0.0, web=0.10, spiny=False, fade=(0.0, 0.7), shadow=0.0, bow=0.0, rise=1.2, deep=0.9, tip=0.5, lit=None, zones=None):
        """A membrane from a line on the body to a line outside it. `rays`: how many bones; `web`: how far the skin hangs back between them; `spiny`: they are spines, and stand out."""
        B0, E0 = (curve(q, 260) if len(q) < 200 else np.asarray(q) for q in (base, edge)); m = 260; k = 190; w = np.linspace(0, 1, m); r = np.linspace(0, 1, k); phase = w * rays; near = np.abs(phase - np.round(phase)); hang = 1 - web * (1 - np.abs(np.cos(math.pi * phase)) ** (1.4 if spiny else 2.0)); B1 = B0[np.linspace(0, len(B0) - 1, m).astype(int)]; E1 = E0[np.linspace(0, len(E0) - 1, m).astype(int)]
        D = E1 - B1; long = np.linalg.norm(D, axis=1); side = np.stack([-D[:, 1], D[:, 0]], 1) / (long[:, None] + 1e-9); R = r[None, :] * hang[:, None]; P = B1[:, None] + D[:, None] * R[..., None] + side[:, None] * (bow * 4 * R * (1 - R) * long[:, None])[..., None]
        # How far a place is from the next bone, in the picture's own measure: bones are a pixel wide wherever they are.
        apart = np.linalg.norm(np.gradient(P, axis=0), axis=-1) * m / max(rays, 1); from_ = near[:, None] * apart; up = (D[:, 1] / (long + 1e-9))[:, None]; t = 2.5 + tone + rise * r[None, :] ** 0.8 + 0.45 * up * np.ones_like(R)
        if s.fine and rays: bone = (from_ < 0.60 * s.px) & (apart > 1.9 * s.px); t = t + (np.where(bone, 0.9, -0.35) if spiny else np.where(bone, -deep, 0.25))
        t = t + tip * step(0.80, 0.98, r)[None, :]; mix = step(fade[0], fade[1], r)[None, :] * np.ones_like(R)
        if lit is not None: t = t + lit(w[:, None], r[None, :])
        c, z = (P[..., 0] * math.cos(s.tilt) + P[..., 1] * math.sin(s.tilt) + 8) / s.cell, (8 + P[..., 0] * math.sin(s.tilt) - P[..., 1] * math.cos(s.tilt)) / s.cell; ci, ri = np.floor(c).astype(int), np.floor(z).astype(int); ok = (ci >= 0) & (ri >= 0) & (ci < s.on.shape[0]) & (ri < s.on.shape[0]); on = np.zeros_like(s.on); T, M = np.zeros(s.on.shape), np.zeros(s.on.shape); on[ri[ok], ci[ok]] = True; T[ri[ok], ci[ok]] = t[ok]; M[ri[ok], ci[ok]] = mix[ok]; W = np.zeros(s.on.shape); W[ri[ok], ci[ok]] = np.broadcast_to(w[:, None], R.shape)[ok]
        for _ in range(2):                                                                                          # what lies between its own places
            hole = ~on; near_ = np.zeros(on.shape, int); st = np.zeros(on.shape); sm = np.zeros(on.shape); sw = np.zeros(on.shape)
            for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)): q = np.roll(on, (dy, dx), (0, 1)); near_ += q; sw += np.where(q, np.roll(W, (dy, dx), (0, 1)), 0); st += np.where(q, np.roll(T, (dy, dx), (0, 1)), 0); sm += np.where(q, np.roll(M, (dy, dx), (0, 1)), 0)
            fill = hole & (near_ >= 3); T[fill] = st[fill] / near_[fill]; M[fill] = sm[fill] / near_[fill]; W[fill] = sw[fill] / near_[fill]; on |= fill
        if zones: a, b, M = s.zoned(zones, W)                                                                        # one colour after another from its first bone to its last
        s.lay(on, T, a, b, M, shadow); return on

    def along(s, b, u0, u1, high, side=1, sink=0.35, lean=0.0, n=60):
        """The two lines of a fin that stands on a body's back (side 1) or under it (−1), from u0 to u1: how high it is all along, and how far it leans towards the tail, as a share of that."""
        w = np.linspace(0, 1, n); us = u0 + (u1 - u0) * w; root = b.at(us, np.full(n, float(side))); mid = b.at(us, np.zeros(n)); out = root - mid; out /= np.linalg.norm(out, axis=1, keepdims=True) + 1e-9; back = np.stack([np.interp(us, np.linspace(0, 1, len(b.way)), b.way[:, k]) for k in (0, 1)], 1); hs = keyed(high)(w); le = keyed(lean)(w); return root - out * sink, root + out * hs[:, None] + back * (hs * le)[:, None]

    def tube(s, points, r0, r1, a, b=None, tone=0.0, fade=(0.0, 0.5), shadow=0.0, gloss=0.3, rings=0):
        """Something thin: a whisker, a leg, a feeler. It leaves in the stuff `a` and goes over into `b`."""
        q = Body(s, points, [(0, r0), (1, r1)], [(0, r0), (1, r1)], 1.0, 2.0); t = s.light(q.y, gloss) + tone
        if rings and s.fine: t = t - np.where(np.mod(q.u * rings, 1.0) < 0.35, 0.9, 0)
        s.lay(q.on, t, a, b or a, step(fade[0], fade[1], q.u) if b else 0.0, shadow); return q

    def stroke(s, points, wide, stuff=None, dt=-1.6, only=True):
        """A line drawn on what is there: darker, or of another stuff."""
        p = curve(points, 90); d = np.full(s.on.shape, 1e9)
        for x, z in p: d = np.minimum(d, (s.x - x) ** 2 + (s.z - z) ** 2)
        on = (d <= (wide / 2) ** 2) & (s.on if only else True); s.tone[on] += dt
        if stuff: s.a[on] = s.of(stuff); s.b[on] = s.of(stuff); s.mix[on] = 0

    def patch(s, x, z, rx, rz, stuff=None, dt=0.0, soft=0.0):
        on = ((s.x - x) / rx) ** 2 + ((s.z - z) / rz) ** 2 <= 1; on &= s.on; s.tone[on] += dt
        if stuff: s.a[on] = s.of(stuff); s.b[on] = s.of(stuff); s.mix[on] = 0

    # ---- What comes of it ----
    def seen(s, edge=(0.95, 0.75, 0.25, 0.0)):
        """The picture: {(row, column): colour}."""
        n, S = s.n, s.S; cells = lambda q: q.reshape(n, S, n, S).transpose(0, 2, 1, 3).reshape(n, n, S * S); on = cells(s.on); cover = on.mean(-1) >= 0.5; key = cells(s.a * 1000 + s.b); keys = np.unique(key[on]); count = np.stack([((key == k) & on).sum(-1) for k in keys], -1); best = keys[count.argmax(-1)]; same = (key == best[..., None]) & on; many = np.maximum(1, same.sum(-1)); tone = (cells(s.tone) * same).sum(-1) / many; mix = (cells(s.mix) * same).sum(-1) / many
        up = lambda q, dy, dx, fill: np.pad(q, 1, constant_values=fill)[1 + dy:1 + dy + n, 1 + dx:1 + dx + n]; total, weight = tone * 2.6, np.full(tone.shape, 2.6)
        for dy, dx, k in ((1, 0, 0.5), (-1, 0, 0.5), (0, 1, 0.5), (0, -1, 0.5)): ok = k * (cover & up(cover, dy, dx, False) & (up(best, dy, dx, -1) == best) & (np.abs(up(tone, dy, dx, 0.0) - tone) < 1.1)); total += ok * up(tone, dy, dx, 0.0); weight += ok
        tone = total / weight
        for (dy, dx), k in zip(((1, 0), (0, 1), (0, -1), (-1, 0)), edge): tone = tone - k * (cover & ~up(cover, dy, dx, False))
        idx = np.clip(np.round(tone), 0, 6).astype(int); q4 = np.round(mix * 4).astype(int)
        for _ in range(2):                                                                                           # no pixel alone in its tone
            for y in range(1, n - 1):
                for x in range(1, n - 1):
                    if not cover[y, x]: continue
                    near = [idx[y + a, x + c] for a, c in ((-1, 0), (1, 0), (0, -1), (0, 1)) if cover[y + a, x + c]]
                    if len(near) >= 3 and idx[y, x] not in near and max(abs(idx[y, x] - q) for q in near) < 3: idx[y, x] = max(set(near), key=near.count)
        out = {}
        for y, x in np.argwhere(cover): A, B = divmod(best[y, x], 1000); ca, cb = np.array(s.ramps[s.names[A]][idx[y, x]], float), np.array(s.ramps[s.names[B]][idx[y, x]], float); w = q4[y, x] / 4; out[(int(y), int(x))] = tuple(int(round(v)) for v in ca * (1 - w) + cb * w)
        return out

    def pixel(s, x, z):
        """The pixel that a place falls on."""
        X, Z = x * math.cos(s.tilt) + z * math.sin(s.tilt), z * math.cos(s.tilt) - x * math.sin(s.tilt); return int(math.floor((8 - Z) / s.px)), int(math.floor((X + 8) / s.px))


# ------------------------------------------------------------------------------------------------- marks to lay on a skin
def bars(at, wide=0.045, top=1.0, low=-0.5, slant=0.0, dt=-1.5, stuff=None, taper=0.6, bend=0.03):
    """Bars across it, at these places along it: they bend round it as its scales do, and run out towards the belly."""
    def f(s, b):
        on = np.zeros(b.on.shape, bool)
        for u0 in at: w = wide * (1 - taper * step(top, low, b.v)); on |= (np.abs(b.u - u0 - slant * b.v + bend * (1 - b.v ** 2)) < w) & (b.v > low) & (b.v <= top)
        return on, dt, stuff, 1
    return f


def spots(places, dt=-1.5, stuff=None):
    """Spots at (along, up, how large)."""
    def f(s, b):
        on = np.zeros(b.on.shape, bool)
        for u, v, r in places: x, z = b.at(np.array(u), np.array(v)); on |= (s.x - x) ** 2 + (s.z - z) ** 2 < r * r
        return on, dt, stuff, 1
    return f


def strewn(many, r=0.32, dt=2.0, stuff=None, seed=1, u=(0.25, 0.95), v=(-0.3, 0.8), apart=1.0):
    """Spots here and there, never two together."""
    rs = np.random.RandomState(seed); places = []

    def f(s, b):
        if not places:
            for _ in range(900):
                if len(places) >= many: break
                q = (rs.uniform(*u), rs.uniform(*v), r * rs.uniform(0.8, 1.2)); x, z = b.at(np.array(q[0]), np.array(q[1]))
                if all((x - a) ** 2 + (z - c) ** 2 > apart ** 2 for _, _, _, a, c in places): places.append((*q, x, z))
        return spots([p[:3] for p in places], dt, stuff)(s, b)
    return f


def scales(rows=5, dt=-0.75, u=(0.26, 0.92), v=(-0.35, 0.85), size=1.25):
    """Rows of scales, each a small arc, where the light does not lie too bright; only large ones are seen."""
    def f(s, b):
        if not s.fine: return None
        a, c = b.u * b.long / size, (b.v * 0.5 + 0.5) * rows; row = np.floor(c); q = a + 0.5 * np.mod(row, 2); dx, dz = q - np.floor(q) - 0.5, c - row - 0.5; d = np.sqrt((dx * 0.9) ** 2 + dz ** 2); arc = (d > 0.40) & (d < 0.62) & (dx > 0.05) & (b.u > u[0]) & (b.u < u[1]) & (b.v > v[0]) & (b.v < v[1]); return arc, dt, None, 1
    return f


def gill(at=0.27, bulge=0.055, low=-0.75, high=0.62, dt=-1.5):
    """The edge of its cheek."""
    def f(s, b):
        q = b.u - at - bulge * (1 - (b.v / 0.9) ** 2); w = (0.62 if s.fine else 0.5) * s.px / b.long; return (np.abs(q) < w) & (b.v > low) & (b.v < high), dt, None, 1
    return f


def side_line(v=0.12, u=(0.3, 0.96), dt=0.9, wide=0.55, stuff=None):
    def f(s, b):
        if not s.fine: return None
        h_ = 0.5 * (b.top(b.u) + b.bot(b.u)); return (np.abs(b.v - v) * h_ < wide * s.px / 2) & (b.u > u[0]) & (b.u < u[1]), dt, stuff, 1
    return f


def shine(v=0.50, u=(0.30, 0.42, 0.47, 0.70), dt=1.0, wide=0.55):
    """Where it is wet: a light along its back, broken once or twice."""
    def f(s, b):
        if not s.fine: return None
        on = np.zeros(b.on.shape, bool)
        for k in range(0, len(u), 2): on |= (b.u > u[k]) & (b.u < u[k + 1])
        return on & (np.abs(b.v - v + 0.10 * (b.u - 0.5)) * b.top(b.u) < wide * s.px), dt, None, 1
    return f


def region(test, dt=0.0, stuff=None):
    return lambda s, b: (test(b.u, b.v), dt, stuff, 1)
