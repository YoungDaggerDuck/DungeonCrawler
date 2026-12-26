# Where the brook comes from (24 December 2026; the owner, of the fifth round of the Blushgrove: "the river source the water comes from/initial waterfall can look better!"). It was an arch drawn on the rock with stripes in it. Now the water comes out of the dark on top of the rock, in a channel one looks down into, goes over the edge between great stones, falls the
# height of the wall in strands, a stone in it parts it in two, and it breaks white at the foot, throws up a mist and runs off as foam. Seen as all else is: the top, then the front.
#
# What moves is a loop of sixteen frames, twelve a second, so that the game can keep it as pictures. Places are pixels from the middle of where the water lands, across and down.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, h, ramp  # noqa: E402

N, RUN = 16, 64                                                                 # frames in the loop, and how many pixels the water falls in it
WATER = ramp("#16343f", "#23545f", "#357a80", "#52a09c", "#7fc6b8", "#b8e6d6", "#e6f9ee", "#ffffff")
LIP, FAR = -27, -47                                                             # the edge of the rock, over the landing; how far back one sees the channel
W, H, OX, OY = 72, 84, 36, 62
STONE = (6.5, -21)                                                                # the foot of the stone that parts it


def noise(a, b, seed, period):
    """Smooth noise along `b`, a lane to each whole number of `a`, that comes round after `period` steps."""
    a = np.floor(a).astype(int); i = np.floor(b).astype(int); f = b - i; f = f * f * (3 - 2 * f); t = _table(seed); return t[a % 64, i % period] * (1 - f) + t[a % 64, (i + 1) % period] * f


_kept = {}


def _table(seed):
    if seed not in _kept: _kept[seed] = np.random.default_rng(seed).random((64, 64))
    return _kept[seed]


def water(k):
    """The channel, the edge and the fall, at frame `k`: one sheet, with hard edges."""
    s = Sheet(W, H, OX, OY); yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - OX + 0.5, yy - OY + 0.5; go = RUN * (k % N) / N; T = np.full((H, W), -9.0)
    # the channel, seen from above: it comes towards us out of the dark, narrow at first, smooth, a few long gleams on it
    q = np.clip((v - FAR) / (LIP - FAR), 0, 1); half = 10.5 + 5.6 * q ** 0.9 + 0.7 * np.sin(v * 0.42 + 1); mid = 2.0 * (1 - q); m = (v > FAR) & (v < LIP + 1) & (np.abs(u - mid) < half); lane = (u - mid) / half * 5.5 + 32; n = noise(lane, (v - go) / 16.0, 3, RUN // 16); side = np.clip((half - np.abs(u - mid)) / 3.2, 0, 1); t = -0.9 + 4.6 * q ** 0.80 - (0.5 + 0.8 * q) * (1 - side) + 0.35 * q * np.sin((u - mid) * 0.55) - 1.2 * (1 - q) * ((u - mid) / half) ** 2; t = np.where((n > 0.74) & (side > 0.6), t + 1.0 * q, t); T[m] = np.maximum(t, 0)[m]; T[m & (t < -0.35)] = -9.0
    # the fall: strands, each two or three pixels broad, light where one stands out, dark between two; streaks run down them, longer the lower
    edge = LIP + 1.6 * (np.abs(u) / 16.0) ** 2.5; half = 16.4 + 2.2 * np.clip((v - LIP) / 27.0, 0, 1) ** 1.6 + 0.8 * np.sin(v * 0.5 + 6.2832 * k / N); m = (v > edge) & (v < 1) & (np.abs(u) < half); d = v - edge; fall = d * (1 - 0.0065 * d); strand = 0.62 * np.sin(u * 0.92 + 0.8) + 0.50 * np.sin(u * 0.43 + 2.1); lane = (u + 40 + 0.5 * np.sin(v * 0.23)) / 1.9; n = 0.62 * noise(lane, (fall - go) / 8.0, 5, RUN // 8) + 0.38 * noise(lane * 0.5 + 9, (fall - go) / 4.0, 6, RUN // 4)
    t = 3.35 + strand + 2.6 * (n - 0.5) - 0.045 * u - 1.3 * np.clip((np.abs(u) - half + 3.2) / 3.2, 0, 1) - 0.8 * np.exp(-((d - 5.5) / 2.4) ** 2) + 1.3 * np.clip((v + 9) / 9.0, 0, 1) ** 1.5; t = np.where(n > 0.70, t + 1.3, t); t = np.where(d < 1.2, 6.2 + 0.6 * strand, np.where(d < 2.6, 5.2 + 0.5 * strand, t)); T[m] = t[m]
    lee = np.clip(1 - (v - STONE[1]) / (9.5 + 3.0 * np.sin(u * 1.9 + 0.6)), 0, 1); gap = m & (d > 1.5) & (np.abs(u - STONE[0]) < 4.6 * lee ** 0.7) & (v > STONE[1] - 3); T[gap] = np.where(n > 0.58, 3.0, 1.35 + 1.3 * (1 - lee) + 0.5 * (np.abs(u - STONE[0]) > 2.4))[gap]
    on = T > -8; s.on[:] = on; s.rgb[:] = np.asarray(WATER)[np.clip(np.round(T), 0, 7).astype(int)]; s.cast = s.glow = None; return s


def _heads(many, wide, low, r, seed): return [(x, low + 3.4 * (1 - (x / 20.0) ** 2) + 2.6 * (h(i, 2, seed) - 0.5), r * (0.62 + 0.70 * h(i, 3, seed)) * (1 - 0.34 * (x / 20.0) ** 2), h(i, 4, seed)) for i, x in ((i, -wide + 2 * wide * i / (many - 1.0) + 2.4 * (h(i, 1, seed) - 0.5)) for i in range(many))]


PUFFS = _heads(9, 17.5, -3.0, 4.1, 31) + _heads(8, 15.0, 0.9, 3.6, 32) + _heads(6, 11.5, 4.4, 2.5, 33)


def foam(k):
    """Where it breaks: white heads that swell and sink, each lit on its upper left, and what comes off them and goes down the brook."""
    s = Sheet(W, H, OX, OY); yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - OX + 0.5, yy - OY + 0.5; T = np.full((H, W), -9.0); p = (k % N) / N
    for j in range(26):                                                         # bubbles that run off, and go out
        a = (p + h(j, 1, 41)) % 1.0; turn = 3.1416 * (0.10 + 0.80 * h(j, 2, 41)); far = 6 + (15 + 13 * h(j, 3, 41)) * a; x, y = 17 * (h(j, 4, 41) - 0.5) + far * np.cos(turn), 3 + 0.92 * far * np.sin(turn); r = 1.5 * (1 - a) + 0.45; m = np.hypot(u - x, (v - y) * 1.35) < r; T[m] = 6.4 - 1.6 * a
    for (x, y, r, f) in sorted(PUFFS, key=lambda q: q[1]):
        r = r * (0.86 + 0.24 * np.sin(6.2832 * (p + f))); y = y - 1.1 * np.sin(6.2832 * (p + f)); x = x + 0.6 * np.sin(6.2832 * (p + 2 * f)); d = np.hypot(u - x, (v - y) * 1.15) / r; m = d < 1; t = 5.9 - 2.3 * ((u - x) * 0.50 + (v - y) * 0.80) / r - 0.8 * (d > 0.76) * ((v - y) + (u - x) > 0); T[m] = np.clip(t, 3.0, 7)[m]
    for j in range(7):                                                          # drops thrown up
        a = (p * 2 + h(j, 1, 51)) % 1.0; x, y = -15 + 30 * h(j, 2, 51) + 5 * (h(j, 3, 51) - 0.5) * a, -3 - (9 + 6 * h(j, 4, 51)) * 4 * a * (1 - a); m = (np.abs(u - x) < 0.6) & (np.abs(v - y) < 0.6); T[m] = 6.6
    s.on[:] = T > -8; s.rgb[:] = np.asarray(WATER)[np.clip(np.round(T), 0, 7).astype(int)]; s.cast = s.glow = None; return s


def mist(k):
    """The mist over the foot, in three soft steps: (sheet, how much of it)."""
    out = []; yy, xx = np.mgrid[0:H, 0:W]; u, v = xx - OX + 0.5, yy - OY + 0.5; p = 6.2832 * (k % N) / N; d = np.minimum(np.hypot((u + 8 + 1.5 * np.sin(p)) / 17, (v + 3 + 0.8 * np.cos(p)) / 10), np.hypot((u - 9 + 1.5 * np.cos(p)) / 16, (v + 4 - 0.8 * np.sin(p)) / 11))
    for far, a in ((1.0, 0.13), (0.74, 0.14), (0.48, 0.14)): s = Sheet(W, H, OX, OY); s.on[:] = d < far; s.rgb[:] = np.array([236, 250, 244]); s.cast = s.glow = None; out.append((s, a))
    return out


# What stands about it: the great stones at both its sides, those on the rock along the channel, half in the dark; (across, down, how broad, how high, which, moss, how light; the line it stands on, where that is not its foot)
STONES = ((-34, -4, 8.0, 12, 9, False, 0.92, None), (33, -6, 8.0, 12, 2, False, 0.92, None), (25, 1, 11.5, 21, 8, False, 1.0, None), (-25, 2, 12.5, 24, 1, True, 1.0, None), (-30, 8, 8.0, 9, 5, False, 1.0, None), (31, 9, 8.5, 9, 12, True, 1.0, None), (-20, 9, 5.5, 5, 14, False, 1.0, None), (20, 10, 5.0, 4, 3, False, 1.0, None),
          (-13, -38, 3.6, 5, 7, False, 0.30, -1.9), (16, -37, 4.2, 6, 9, False, 0.34, -1.9), (-19, -30, 5.0, 8, 3, False, 0.62, -1.8), (20, -29, 5.6, 8, 16, False, 0.66, -1.8), (*STONE, 4.6, 6, 3, False, 1.0, -1.7))


def stones(make):
    """Those stones as sheets, by `make` (garden.stone): (sheet, across, down, line)."""
    for (x, y, r, high, seed, moss, light, line) in STONES:
        q = make(seed, r, high, moss); s = Sheet(q.on.shape[1], q.on.shape[0], q.ox, q.oy); s.on[:], s.rgb[:] = q.on, q.rgb * light; s.cast, s.glow = (q.cast if line is None else None), None; yield s, x, y, (y if line is None else line)


def lay(things, k, x, y):
    """The water of frame `k`, its foam and its mist, into the list of what stands in a frame."""
    things.append((y - 2, water(k), x, y, None, False)); things.append((y + 11.5, foam(k), x, y, None, False))
    for j, (s, a) in enumerate(mist(k)): things.append((y + 11.6 + 0.1 * j, s, x, y, None, False, a))
