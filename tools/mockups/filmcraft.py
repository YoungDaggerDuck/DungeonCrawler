# What the films of the fights share: values that move from key to key, and small things in the air (chips, dust, motes of light), each worked out from the time alone, so
# that any frame can be made by itself and a film can be made on several cores.

import numpy as np

from kit import h


def ease(t): t = max(0.0, min(1.0, t)); return t * t * (3 - 2 * t)
def mix(a, b, t): return a + (b - a) * t


def _between(t, keys, how):
    if t <= keys[0][0]: return keys[0][1]
    for (t0, a), (t1, b) in zip(keys, keys[1:]):
        if t < t1:
            e = how((t - t0) / max(1e-6, t1 - t0))
            return tuple(p + (q - p) * e for p, q in zip(a, b)) if isinstance(a, tuple) else a + (b - a) * e
    return keys[-1][1]


def key(t, *keys):
    """A value that moves from key to key, (time, value or values), easing in and out."""
    return _between(t, keys, ease)


def line(t, *keys):
    """The same, at an even pace."""
    return _between(t, keys, lambda e: e)


def since(t, t0, long):
    """How far through a stretch of time we are, from 0 to 1; -1 outside it."""
    return -1 if not t0 <= t < t0 + long else (t - t0) / long


def burst(im, t, t0, x, y, tones, n=16, speed=70, long=0.6, seed=0, big=False, up=60, dim=1.0):
    """Chips thrown from a place."""
    u = t - t0
    if not 0 <= u < long: return
    for k in range(n):
        a = h(k, seed, 1) * 2 * np.pi
        v = speed * (0.35 + 0.65 * h(k, seed, 2))
        fall = long * (0.6 + 0.4 * h(k, seed, 3))
        if u > fall: continue
        X, Y = int(x + np.cos(a) * v * u), int(y + np.sin(a) * v * 0.7 * u - up * u + 150 * u * u)
        c = np.array(tones[int(h(k, seed, 4) * len(tones))]) * dim
        w = 1 + (h(k, seed, 5) > 0.55) + (2 if big and h(k, seed, 6) > 0.4 else 0)
        if 0 < X < im.shape[1] - 5 and 0 < Y < im.shape[0] - 5:
            im[Y:Y + w, X:X + w] = c
            im[Y + w - 1, X:X + w] = c * 0.6


def puff(im, t, t0, x, y, r, tones, long=0.55, dim=1.0, square=False):
    """Dust driven out over the floor in a ring, or in a square from under a square thing."""
    u = since(t, t0, long)
    if u < 0: return
    for k in range(70):
        a = k / 70 * 2 * np.pi
        far = 1 / max(abs(np.cos(a)), abs(np.sin(a))) if square else 1
        d = r * far * (0.35 + 0.65 * (1 - (1 - u) ** 2)) * (0.86 + 0.2 * h(k, 3, 7))
        w = int(5 * (1 - u) * (0.5 + h(k, 4, 7)))
        X, Y = int(x + np.cos(a) * d), int(y + np.sin(a) * d * 0.9 - u * 3)
        for q in range(w):
            for j in range(max(1, w - q)):
                if 0 <= X + j < im.shape[1] and 0 <= Y - q < im.shape[0]: im[Y - q, X + j] = np.array(tones[2 if q == w - q - 1 else 1 if j < 1 else 0]) * dim


def drawn(im, t, t0, t1, a, b, n, tone, seed=0):
    """Motes of light drawn from one place to another."""
    for k in range(n):
        s = t0 + (t1 - t0) * h(k, seed, 11)
        u = (t - s) / 0.9
        if not 0 <= u < 1: continue
        e = u * u * (3 - 2 * u)
        x = a[0] + (b[0] - a[0]) * e + np.sin(u * 5 + k) * 9 * (1 - u) + (h(k, seed, 12) - 0.5) * 14 * (1 - u)
        y = a[1] + (b[1] - a[1]) * e + np.cos(u * 4 + k * 2) * 7 * (1 - u) - np.sin(u * np.pi) * 22
        X, Y = int(x), int(y)
        if 1 < X < im.shape[1] - 3 and 1 < Y < im.shape[0] - 3:
            im[Y, X] = tone[4]; im[Y, X + 1] = tone[3]; im[Y + 1, X] = tone[3]
            x0, y0 = int(X - (b[0] - a[0]) * 0.03), int(Y - (b[1] - a[1]) * 0.03)
            if 1 < x0 < im.shape[1] - 3 and 1 < y0 < im.shape[0] - 3: im[y0, x0] = tone[2]
