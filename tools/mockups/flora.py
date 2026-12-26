# What grows round the temple (22 December 2026, third round; the owner: "the foliage/shrubs and shrooms around the temple we can improve looks on as well").
#
# Each kind is a shape of its own that can be told across the screen: a fern's arching fronds, a broad-leaved plant's few great leaves, a fountain of blades, a
# leafy bush, a cushion of moss, ivy that hangs. Every leaf is drawn as a leaf, light on it, its rib dark, its edge its own dark (brush.py). A plant stands on a
# tile and its picture may rise over the one behind it. Origins are the middle of a plant's foot.
#
# Set aside: "a lot of the foliage and addons deviate too much from our standard tile-structure and trees" (the owner). What grows round a place is the game's own.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import *  # noqa: E402,F403
from brush import _lattice  # noqa: E402,F401

LEAFY = ramp("#16302b", "#1f4433", "#2c5f3e", "#3d7b43", "#57984a", "#7db54a", "#a8d052", "#d9ee86")          # the owner's trees' greens, a step past them at each end
DEEP = ramp("#102628", "#173a36", "#1f5145", "#2b6c50", "#3f8a5a", "#66ab64", "#9bcb78", "#d2ec9c")           # a cooler green, for what grows in shade
FROND = ramp("#18320f", "#25491a", "#3a6622", "#56852b", "#7aa534", "#a5c43e", "#cfe05a", "#f2f59a")          # the feather palm's, for ferns
BARKY = ramp("#2a1218", "#48211f", "#6e3529", "#974f2f", "#bd7238", "#dc9b4d", "#f3cb86")                    # their trunks', to the orange of reference 07's roots
STALK = ramp("#4a5a4c", "#7d9a80", "#b4cdae", "#dcead0", "#f8fff0")
TEALCAP = ramp("#0c2c3c", "#114a5a", "#17707a", "#249c96", "#54cfb2", "#a4f4d6", "#ecfff2")
AMBERCAP = ramp("#3a1218", "#6b221b", "#a43c1c", "#d9681f", "#f79e31", "#ffd460", "#fff5bc")
ROSECAP = ramp("#2c1240", "#4f1f63", "#80318a", "#b650ae", "#e286c8", "#fbc2e2", "#fff0fa")
CREAMCAP = ramp("#4a3038", "#7c5648", "#b0845f", "#dcb67e", "#f4dca8", "#fff4d6")
PINK = ramp("#7a2450", "#b84478", "#ec7ca6", "#ffb6cc", "#fff0f4")
GOLDY = ramp("#7a4316", "#c07c1e", "#f0b732", "#ffe274", "#fffbd0")
WHITE = ramp("#7c7a9a", "#b4b4cc", "#e4e6ee", "#ffffff", "#ffffff")
VIOLET = ramp("#3c2470", "#6540a8", "#9870dc", "#cbaef6", "#f4ebff")

CAPS = {"teal": (TEALCAP, True), "amber": (AMBERCAP, True), "rose": (ROSECAP, True), "cream": (CREAMCAP, False)}


# ------------------------------------------------------------------------------------------------------------ mushrooms

def mushroom(c, x, y, r, tall=6, kind="teal", lean=0.0, seed=0, dim=0.0, bell=False, shade=2):
    """
    A mushroom from a little above: the dome of its cap, its rim turned under and lit from within, a line of gills beneath, a stalk. The light is in its gills
    and its rim and the spots on it, not all over: a cap that is white all over is an egg. `dim` 0 lit, 1 out.
    """
    tones, glows = CAPS[kind]
    glows = glows and dim < 0.55
    sx, sy = x + lean * tall, y - tall
    if tall > 1:
        w = max(2.0, r * 0.46)
        st = c.stroke([(x, y, w * 1.25), ((x + sx) / 2 + lean * 1.5, y - tall * 0.5, w * 0.86), (sx, sy + 0.5, w * 0.9)], None)
        t = np.where(c.x < x + lean * (y - c.y) - w * 0.1, 2.9, 1.7) - np.clip((y - c.y) / tall, 0, 1) * 0.8 - dim * 1.2
        c.lay(st, t, STALK, shade, 1.0, edge=(0.6, 1.6))
    if r < 2.6:                                                         # a very small one: a few pixels
        for (dx, dy, t) in ((-1, -1, 5), (0, -1, 5), (1, -1, 4), (-2, 0, 3), (-1, 0, 4), (0, 0, 5), (1, 0, 3), (2, 0, 2)): c.dot(sx + dx, sy + dy, t - dim * 3, tones, glows)
        c.dot(sx, sy - 2, 5 - dim * 3, tones, glows)
        return
    hi = r * (1.35 if bell else 0.98)
    under = c.disc(sx, sy + r * 0.10, r * 0.90, r * 0.34)                 # the gills
    g = 3.6 + np.where((np.abs(c.x - sx) * 1.0 + (c.x - sx > 0)) % 2 < 1, 1.0, -0.6) - 2.6 * dim
    c.lay(under, g, tones, shade, 1.0, shine=glows, edge=None)
    dome = [(-r, 0.4), (-r * 0.93, -hi * 0.40), (-r * 0.56, -hi * 0.84), (0, -hi), (r * 0.58, -hi * 0.82), (r * 0.94, -hi * 0.38), (r, 0.4), (r * 0.55, r * 0.20), (0, r * 0.27), (-r * 0.55, r * 0.20)]
    m = c.solid(spline(moved(dome, sx, sy, turn=lean * 0.5)))
    s = c.lit(m, 0.9)
    v = np.clip((c.y - (sy - hi)) / (hi + r * 0.25), 0, 1)
    t = 1.9 + 1.5 * (s - 0.55) * 1.5 + 2.0 * np.clip(v - 0.62, 0, 1) * 2.4       # the cap's skin, and the light coming through toward its rim
    t = tidy(np.clip(t - dim * 0.9, 0, len(tones) - 1), m, 3, 1)
    c.lay(m, t, tones, 0, edge=(0.0, 1.2), shine=False)
    low = rim(m) & (c.y > sy - hi * 0.16)
    c.tone[low] = 4.4 - 3 * dim
    c.shine[low] = glows
    n = 3 if r < 5 else 5 if r < 8 else 8                                # spots, small ones toward the edge
    spots = [(-0.42, -0.52, 1.0), (0.18, -0.70, 1.0), (0.50, -0.34, 0.8), (-0.06, -0.34, 1.15), (-0.72, -0.20, 0.7), (0.30, -0.10, 0.8), (-0.36, -0.08, 0.7), (0.76, -0.12, 0.6)]
    for (u, q, k) in spots[:n]:
        px, py, pr = sx + u * r, sy + q * hi, max(0.55, r * 0.125 * k)
        d = c.disc(px, py, pr + 0.35, pr * 0.8 + 0.3) & m
        if not d.any(): c.dot(px, py, 5 - 3 * dim, tones, glows)
        else:
            c.tone[d], c.shine[d] = 5 - 3 * dim, glows
            c.dot(px - 0.4, py - 0.4, 6 - 3.4 * dim, tones, glows)
    if r >= 6:                                                           # a sheen on its skin
        for (u, q) in ((-0.62, -0.60), (-0.52, -0.72), (-0.40, -0.82)): c.dot(sx + u * r, sy + q * hi, 4.2 - dim, tones)


def shrooms(c, x, y, kind="teal", seed=0, n=4, big=6.0, dim=0.0, spread=1.0):
    """A family of them: one great, the rest smaller round it, and the smallest at its foot."""
    items = []
    for k in range(n):
        r = big * (1.0 if k == 0 else 0.66 - 0.10 * k + 0.16 * h(k, seed, 1))
        a = (h(k, seed, 2) - 0.5) * 2
        px = 0 if k == 0 else (1 if (k + seed) % 2 else -1) * big * (0.75 + 0.34 * k) * spread
        py = 0 if k == 0 else -2 + (h(k, seed, 3) - 0.35) * 6
        items.append((x + px, y + py, max(1.8, r), (big * 1.25 if k == 0 else 1.5 + r * 1.0) * (0.85 + 0.3 * h(k, seed, 4)), a * 0.16, k))
    for (px, py, r, tall, lean, k) in sorted(items, key=lambda i: i[1]): mushroom(c, px, py, r, tall, kind, lean, seed + k, dim)


def shelf(c, x, y, r, side=1, kind="cream", n=3, seed=0, dim=0.0):
    """Shelves of fungus on a trunk or a wall: half rounds one over another, their lit rims toward the eye."""
    tones, glows = CAPS[kind]
    glows = glows and dim < 0.5
    for k in range(n):
        q = r * (1 - 0.18 * k)
        px, py = x + side * (h(k, seed, 5) - 0.3) * 2.4, y - k * r * 0.86
        m = c.solid(spline([(px - side * q * 0.15, py - q * 0.38), (px + side * q * 0.62, py - q * 0.42), (px + side * q, py), (px + side * q * 0.55, py + q * 0.36), (px - side * q * 0.2, py + q * 0.24)]))
        d = np.hypot((c.x - px) / q, (c.y - py) / (q * 0.5))
        t = 2.0 + 2.2 * np.clip(d, 0, 1) - 1.4 * (np.sin(d * 9) > 0.6) - dim * 1.5
        c.lay(m, t, tones, 2, 1.0, edge=(0.0, 1.6))
        low = rim(m) & (c.y > py - 0.5)
        c.tone[low], c.shine[low] = len(tones) - 1.6 - 2.5 * dim, glows


# ------------------------------------------------------------------------------------------------------------ leaves

def broadleaf(c, x, y, size=1.0, tones=LEAFY, seed=0, n=8, lift=0.0, sway=0.0):
    """A plant of a few great leaves, each broadest near its end, set round one heart: the far ones stand up, the near ones lie out over its foot."""
    hx, hy = x, y - 6 * size
    ways = [(90, 1.00, -0.7), (52, 1.02, -0.4), (128, 1.02, -0.3), (14, 1.00, 0.2), (166, 1.00, 0.3), (-28, 0.86, 0.6), (208, 0.86, 0.7), (-72, 0.60, 0.9), (250, 0.62, 1.0)]
    keep = ways if n >= 9 else [ways[k] for k in {5: (1, 2, 3, 4, 7), 6: (0, 1, 2, 3, 4, 8), 7: (0, 1, 2, 3, 4, 5, 6)}.get(n, range(0, 8))]
    for k, (deg, long, light) in enumerate(keep):
        a = np.radians(deg + (h(k, seed, 1) - 0.5) * 22)
        L = size * 13.0 * long * (0.90 + 0.22 * h(k, seed, 2))
        dx, dy = np.cos(a) * L + sway * max(0, np.sin(a)), -np.sin(a) * L * 0.92
        leaf(c, hx + np.cos(a) * 1.0, hy - np.sin(a) * 0.8, hx + dx, hy + dy, size * (8.4 - 1.0 * (long < 0.8)) * (0.92 + 0.18 * h(k, seed, 3)), tones, bend=(h(k, seed, 4) - 0.5) * 2.0 + (1.6 if np.cos(a) > 0.2 else -1.6 if np.cos(a) < -0.2 else 0) * size,
             mid=3.35 + light * 1.0, gain=2.3, lift=lift, seed=k, belly=0.66, shade=2, dark=1.4)


def fern(c, x, y, size=1.0, tones=FROND, seed=0, n=7, lift=0.0, sway=0.0):
    """Fronds arching out of one place, each a rib with leaflets down both its sides; the far ones dark and upright, the near ones light and hanging over."""
    far = [(-0.62, 1), (0.64, 1), (-0.22, 1), (0.26, 1)]
    near = [(-1.0, 0), (1.0, 0), (-0.50, 0), (0.54, 0), (0.02, 0)]
    items = (far if n >= 7 else far[2:]) + (near if n >= 6 else near[:4])
    for k, (a, back) in enumerate(items):
        a = a + (h(k, seed, 1) - 0.5) * 0.16
        L = size * (19 if back else 15.5) * (0.90 + 0.22 * h(k, seed, 2))
        if back: P = [(x + a, y - 3 * size), (x + a * L * 0.34, y - 3 * size - L * 0.62), (x + a * L * 0.78, y - 3 * size - L * (0.98 - 0.22 * abs(a))), (x + a * L * 1.16 + sway, y - 3 * size - L * (0.80 - 0.34 * abs(a)))]
        else: P = [(x + a, y - 3 * size), (x + a * L * 0.40, y - 3 * size - L * (0.46 - 0.10 * abs(a))), (x + a * L * 0.86, y - 3 * size - L * (0.40 - 0.18 * abs(a))), (x + a * L * 1.12 + sway * 0.6, y - 3 * size + L * (0.04 + 0.10 * abs(a)))]
        if abs(a) < 0.2 and not back: P = [(x, y - 3 * size), (x + a * 6, y - 3 * size - L * 0.30), (x + a * 14 + 0.6, y - 3 * size - L * 0.12), (x + a * 18 + 1.0, y - 0.2 * size + L * 0.10)]
        frond(c, P, size, tones, (1.7 if back else 3.3) + lift, seed + k)


def frond(c, P, size=1.0, tones=FROND, mid=3.0, seed=0, wide=5.0, shade=2, dark=1.3):
    """One frond along a line: its leaflets longest a quarter of the way out, each pointing on toward the tip, those above the rib in the light and those below it not."""
    line = spline(P, closed=False, fine=26)
    seg = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(line, axis=0), axis=1))])
    total = seg[-1]
    d = np.gradient(line, axis=0)
    d = d / (np.linalg.norm(d, axis=1, keepdims=True) + 1e-9)
    m, t = np.zeros((c.H, c.W), bool), np.full((c.H, c.W), -9.0, np.float32)
    def spot(px, py, tone):
        X, Y = int(np.floor(px + 0.5)) + c.ox, int(np.floor(py + 0.5)) + c.oy
        if 0 <= X < c.W and 0 <= Y < c.H: m[Y, X] = True; t[Y, X] = max(t[Y, X], tone)
    s = 2.0 * size
    while s < total - 0.4:
        q = min(len(line) - 1, int(np.searchsorted(seg, s)))
        p, dd = line[q], d[q]
        nn = np.array([-dd[1], dd[0]])
        f = s / total
        ln = wide * size * min(1.0, 0.35 + f / 0.26) * (1 - f) ** 0.75 + 0.8
        for side in (-1, 1):
            way = nn * side + dd * 0.85
            way = way / np.linalg.norm(way)
            above = (nn * side)[1] < 0
            for i in np.arange(0.8, ln + 0.01, 0.5):
                z = p + way * i + np.array([0, 0.10 * i * i / max(1, ln)])
                spot(z[0], z[1], mid + (0.9 if above else -0.7) + (0.8 if i > ln * 0.55 and above else 0))
        s += 2.05 * max(0.85, size)
    for q in range(len(line)): spot(line[q][0], line[q][1], mid - 0.4 + 1.0 * seg[q] / total)
    c.lay(m, t, tones, shade, dark, edge=None)
    under = m & ~shifted(m, 0, -1) & (c.tone > 0.8)                         # what lies lowest is a tone down, so that one frond stands off the next
    c.tone[under] -= 0.8


def blades(c, x, y, size=1.0, tones=LEAFY, seed=0, n=11, tips=None, lift=0.0, sway=0.0, tall=1.0):
    """A fountain of long blades, each lit toward its end and dark at its foot, the outer ones bending over; `tips` a ramp for what they bear."""
    K = []
    for k in range(n):
        a = -1 + 2 * (k + 0.5) / n + (h(k, seed, 1) - 0.5) * 0.22
        near = k % 2 == 1
        L = size * (25 - 8 * abs(a)) * (0.80 + 0.30 * h(k, seed, 3)) * (0.74 if near else 1) * tall
        K.append((near, a, L, k))
    for (near, a, L, k) in sorted(K, key=lambda q: (q[0], -abs(q[1]))):
        ex = a * size * (7 + 9 * abs(a))
        P = [(x + a * 2.6 * size, y), (x + a * 3.6 * size + ex * 0.10, y - L * 0.46), (x + ex * 0.62 + sway * 0.5, y - L * 0.88), (x + ex * 1.18 + sway, y - L * (0.98 - 0.42 * abs(a) ** 1.5))]
        line, ws = limb_line([(p[0], p[1], w) for p, w in zip(P, (1.5 * size, 2.2 * size, 1.9 * size, 0.7))])
        m = c.solid(limb_outline(line, ws))
        if not m.any(): continue
        up_ = np.clip((y - c.y) / max(4, L), 0, 1)
        t = 0.6 + (0.9 if near else 0) + 4.2 * up_ ** 0.8 + lift
        ys, xs, u, v, dd, nn, w = limb_coords(c, line, ws, m)
        side = np.zeros((c.H, c.W), np.float32)
        side[ys, xs] = np.where(v * nn[:, 0] < 0, 0.6, -0.7)
        c.lay(m, t + side, tones, 1, 1.3, edge=None)
        if tips is not None and k % 2 == 0 and h(k, seed, 5) > 0.3:
            tx, ty = line[-1]
            for (dx, dy, q) in ((0, 0, 2), (0, -1, 3), (-1, 0, 2), (0, 1, 1), (1, 0, 1), (-1, -1, 3), (0, -2, 3), (1, 1, 0)): c.dot(tx + dx, ty + dy, q, tips)


def bush(c, x, y, w=22, high=17, tones=LEAFY, seed=0, bloom=None, n=7, berries=None, r=5.6):
    """A low bush: a mass of leaf with its lights, and what flowers in it."""
    a = [(-w / 2, -high * 0.30), (-w * 0.42, -high * 0.70), (-w * 0.16, -high * 0.98), (w * 0.18, -high), (w * 0.44, -high * 0.68), (w / 2, -high * 0.28), (w * 0.34, -0.5), (0, 0.5), (-w * 0.34, -0.5)]
    m = leafy(c, c.solid(spline(moved(a, x, y))), tones, r=r, seed=seed, mid=3.0, vol=1.6, heart=1.7, jag=2.0, shade=2)
    if bloom is not None:
        for k in range(n):
            px, py = x + ((k + 0.5) / n - 0.5) * w * 0.80 + (h(k, seed, 11) - 0.5) * 3, y - high * (0.24 + 0.60 * h(k * 7 + 3, seed, 12))
            blossom(c, px, py, bloom, big=k % 2 == 0)
    return m


def blossom(c, x, y, tones, big=False, heart=GOLDY, shine=False):
    """A flower seen from above: four or five petals round a gold heart."""
    if big:
        for (dx, dy, t) in ((0, -2, 3), (-2, -1, 3), (2, -1, 2), (-1, 1, 2), (1, 1, 1), (0, -1, 4), (-1, -1, 4), (1, -1, 3), (-1, 0, 3), (1, 0, 2), (0, 1, 2), (-2, 0, 2), (2, 0, 1), (0, 2, 0)): c.dot(x + dx, y + dy, t, tones, shine)
        c.dot(x, y, 3, heart, shine); c.dot(x, y - 1, 4, tones, shine)
    else:
        for (dx, dy, t) in ((0, -1, 3), (-1, 0, 3), (1, 0, 2), (0, 1, 1)): c.dot(x + dx, y + dy, t, tones, shine)
        c.dot(x, y, 3, heart, shine)


def cushion(c, x, y, w=18, high=8, tones=LEAFY, seed=0, stars=None):
    """A cushion of moss on the ground, with small flowers standing in it."""
    a = [(-w / 2, -1), (-w * 0.40, -high * 0.66), (-w * 0.12, -high), (w * 0.20, -high * 0.92), (w * 0.44, -high * 0.56), (w / 2, -0.6), (w * 0.24, 1.2), (-w * 0.26, 1.2)]
    m = leafy(c, c.solid(spline(moved(a, x, y))), tones, r=4.2, seed=seed, mid=3.3, vol=1.8, heart=1.2, jag=1.4, shade=1)
    if stars is not None:
        for k in range(max(2, int(w) // 6)):
            px, py = x + (h(k, seed, 21) - 0.5) * w * 0.7, y - high * (0.35 + 0.5 * h(k, seed, 22))
            c.dot(px, py + 1, 1.0); blossom(c, px, py - 1, stars)
    return m


def ivy(c, x, y, long=16, tones=LEAFY, seed=0, flowers=None, sway=0.0):
    """One stem of ivy hanging from an edge, a leaf to each side of it in turn, smaller toward its end."""
    s, k = h(seed, 5, 32) * 2.6, seed % 2
    px = x
    for q in range(int(s) + 1): c.dot(x + np.sin(q * 0.42 + seed) * 1.3, y + q, 1.4, tones)
    while s < long:
        f = s / long
        px = x + np.sin(s * 0.42 + seed) * 1.3 + sway * f
        side = 1 if k % 2 else -1
        w = 2 if f < 0.6 else 1
        c.dot(px, y + s, 1.6, tones); c.dot(px, y + s + 1, 1.2, tones)
        t = 3.2 + h(k, seed, 31) * 1.6 - f * 0.8
        big = [(1, 0, 0.6), (2, -1, 1.0), (2, 0, 0.2), (3, 0, 0), (2, 1, -0.9), (1, 1, -1.0), (3, 1, -1.2)] if w == 2 else [(1, 0, 0.6), (2, 0, 0.2), (1, 1, -0.8)]
        for (dx, dy, q) in big: c.dot(px + side * dx, y + s + dy, t + q, tones)
        if flowers is not None and k % 3 == seed % 3 and f > 0.15: blossom(c, px - side * 2, y + s + 1, flowers)
        s += 3.0 if w == 2 else 2.2
        k += 1


def curtain(c, x0, x1, y, long=14, tones=LEAFY, seed=0, flowers=None, every=4.5, sway=0.0, cover=5):
    """Ivy spilling over the top of a wall: a mass of leaf along its edge and stems hanging from it at their own lengths."""
    k, x = 0, x0
    while x <= x1:
        ivy(c, x, y, long * (0.35 + 0.75 * h(k, seed, 33)), tones, seed + k, flowers if h(k, seed, 34) > 0.45 else None, sway)
        x += every * (0.7 + 0.6 * h(k, seed, 35)); k += 1
    if cover:
        w = x1 - x0
        a = [(x0 - 3, y - 1), (x0 + w * 0.16, y - cover), (x0 + w * 0.5, y - cover * 1.2), (x0 + w * 0.84, y - cover * 0.9), (x1 + 3, y - 1), (x0 + w * 0.7, y + 2.5), (x0 + w * 0.3, y + 3)]
        leafy(c, c.solid(spline(a)), tones, r=4.6, seed=seed, mid=3.4, jag=2.0, shade=2)


def sprout(c, x, y, tones=LEAFY, seed=0):
    """A shoot with two leaves, or three, for a root or a crack to bear."""
    c.dot(x, y, 2, tones); c.dot(x, y - 1, 3, tones); c.dot(x, y - 2, 3, tones)
    for (dx, dy, t) in ((-1, -3, 5), (-2, -3, 5), (-3, -4, 6), (-2, -4, 6), (-3, -3, 4), (1, -3, 4), (2, -3, 4), (2, -4, 5), (3, -4, 5), (3, -5, 5)): c.dot(x + dx, y + dy, t, tones)


# ------------------------------------------------------------------------------------------------------------ the great ones, and those with a light of their own

HEART = [(0.00, 0.10), (-0.20, 0.02), (-0.46, 0.14), (-0.54, 0.42), (-0.36, 0.76), (0.00, 1.06, "c"), (0.36, 0.76), (0.54, 0.42), (0.46, 0.14), (0.20, 0.02)]


def heartleaf(c, x0, y0, x, y, big, turn_, tones=LEAFY, mid=3.4, seed=0, shade=3):
    """A heart-shaped leaf as broad as a hand and more, on its stalk: a pale rib down its middle, veins from it, the half toward the light a tone up."""
    st = [(x0, y0, 1.6), ((x0 + x) / 2 + (x - x0) * 0.12, (y0 + y) / 2 - abs(x - x0) * 0.18, 1.5), (x, y, 1.3)]
    c.lay(c.stroke(st, None), np.where(c.x < (x0 + x) / 2, 3.2, 2.2), tones, 1, 0.8)
    m = c.solid(spline(moved(HEART, x, y, big, turn=turn_)))
    if not m.any(): return m
    a, b = np.cos(turn_), np.sin(turn_)
    u, v = ((c.x - x) * a + (c.y - y) * b) / big, (-(c.x - x) * b + (c.y - y) * a) / big            # across it, and down it
    left = (a * -0.5 + b * -0.8) < 0                                                                # which half looks at the light
    t = mid + np.where((u < 0) == left, 0.9, -0.55) + 1.1 * np.clip(0.55 - v, -0.5, 0.5) - 1.0 * np.clip(np.abs(u) - 0.34, 0, 1) * 2
    vein = ((v - np.abs(u) * 0.75) * 4.4) % 1.0
    t = np.where((vein < 0.24) & (np.abs(u) > 0.06) & (np.abs(u) < 0.44) & (v < 0.9), t - 0.9, t)
    t = tidy(np.clip(t, 0, len(tones) - 1), m, 2, 1)
    c.lay(m, t, tones, shade, 1.4, edge=(0.2, 1.8))
    rib = m & (np.abs(u) * big < 0.62) & (v > 0.06) & (v < 0.94)
    c.tone[rib] = mid + 2.2
    return m


def elephant(c, x, y, size=1.0, tones=LEAFY, seed=0, n=6, sway=0.0):
    """A plant of few and very great leaves, two tiles across: the kind one could stand under in the rain."""
    ways = [(-0.30, -27, 11.5, 0.10, 2.5), (0.42, -26, 11.0, -0.12, 2.3), (-0.98, -19, 12.0, 0.62, 3.1), (1.00, -18, 11.6, -0.66, 2.7), (-0.52, -13, 11.4, 0.26, 3.7), (0.56, -12.4, 11.0, -0.30, 3.3), (0.02, -9.5, 9.0, -0.02, 3.9)]
    for k, (dx, dy, big, tn, mid) in enumerate(ways[:n] if n < 7 else ways):
        q = size * (0.92 + 0.18 * h(k, seed, 1))
        heartleaf(c, x + dx * 1.6, y - 2, x + dx * 15.5 * size + (h(k, seed, 2) - 0.5) * 2 + sway * (-dy / 27), y + dy * size, big * q, tn + (h(k, seed, 3) - 0.5) * 0.2, tones, mid, seed + k)


def fiddle(c, x, y, size=1.0, tones=FROND, seed=0, n=4, sway=0.0):
    """Young ferns not yet unrolled: stalks of their own heights, each ending in a coil."""
    for k in sorted(range(n), key=lambda k: h(k, seed, 7)):
        side = 1 if (k + seed) % 2 else -1
        px = x + (k - (n - 1) / 2) * 4.6 * size + (h(k, seed, 4) - 0.5) * 2
        L = size * (10 + 9 * h(k, seed, 5))
        r = size * (2.6 + 1.0 * h(k, seed, 6))
        P = [(px, y, 2.0 * size), (px - side * 1.2, y - L * 0.5, 1.8 * size), (px + side * 0.2 + sway * 0.6, y - L * 0.92, 1.6 * size)]
        cx, cy = px + side * r * 0.9 + sway, y - L
        coil = [(cx + np.cos(a) * r * q * side, cy + np.sin(a) * r * q) for a, q in ((np.pi * 1.0, 1.0), (np.pi * 1.5, 1.0), (np.pi * 2.0, 0.92), (np.pi * 2.5, 0.72), (np.pi * 3.0, 0.42))]
        m = c.stroke(P + [(a, b, w * size) for (a, b), w in zip(coil, (1.6, 1.6, 1.5, 1.4, 1.3))], None)
        t = 3.4 + np.where(c.x < px + side * r * 0.5, 0.9, -0.3) + 0.9 * np.clip((y - c.y) / (L + r), 0, 1)
        c.lay(m, tidy(np.clip(t, 0, 7), m, 2, 1), tones, 1, 1.2, edge=None)
        for q in (0.3, 0.55, 0.8): c.dot(px - side * 1.6, y - L * q, 5.4, tones)


def bells(c, x, y, size=1.0, kind="amber", seed=0, n=3, dim=0.0, sway=0.0, leaves=True):
    """Lamps that grow: a stalk that leans over with their weight, and hanging from it bells with a light inside."""
    tones, _ = CAPS[kind]
    side = 1 if seed % 2 else -1
    if leaves:
        for k, (dx, dy, q) in enumerate(((-9, -5, 0.2), (9, -4, 0.0), (-6, 1, 0.8), (6, 1.5, 0.6))): leaf(c, x, y - 2, x + dx * size, y + dy * size, 4.6 * size, LEAFY, bend=(1.5 if dx > 0 else -1.5), mid=3.0 + q, gain=2.0, seed=k, belly=0.6)
    L = size * 25
    P = [(x, y - 1), (x - side * 2.0 * size, y - L * 0.52), (x + side * 1.5 * size + sway * 0.4, y - L * 0.92), (x + side * 8 * size + sway, y - L * 0.98), (x + side * 13 * size + sway, y - L * 0.80)]
    line, ws = limb_line([(a, b, w * size) for (a, b), w in zip(P, (2.6, 2.2, 2.0, 1.6, 1.2))])
    m = c.solid(limb_outline(line, ws))
    c.lay(m, np.where(c.x < x, 4.2, 2.8) + 0.6 * np.clip((y - c.y) / L, 0, 1), LEAFY, 1, 1.0, edge=None)
    for k, f in enumerate((0.60, 0.80, 0.985)[3 - n:]):
        q = line[int(f * (len(line) - 1))]
        r = size * (3.0, 3.5, 3.1)[k % 3]
        bx, by = q[0] + (0 if k else -side * 0.6) + sway * 0.2, q[1] + 2.4 * size
        c.dot(bx, by - 1.6, 2.6, LEAFY); c.dot(bx, by - 0.6, 2.6, LEAFY)
        b = c.solid(spline([(bx - r * 0.50, by), (bx + r * 0.50, by), (bx + r * 0.80, by + r * 0.8), (bx + r * 1.12, by + r * 1.55), (bx, by + r * 1.78), (bx - r * 1.12, by + r * 1.55), (bx - r * 0.80, by + r * 0.8)]))
        v = np.clip((c.y - by) / (r * 1.7), 0, 1)
        t = 2.1 + 2.8 * v + np.where(c.x < bx - r * 0.1, 0.5, -0.5) - 2.6 * dim
        c.lay(b, tidy(np.clip(t, 0, 6), b, 2, 1), tones, 2, 1.0, edge=(1.0, 2.6), shine=dim < 0.5)
        low = b & (c.y > by + r * 1.30)
        c.tone[low] = 5.6 - 3.6 * dim
        c.dot(bx, by + r * 1.78 + 1, 6 - 4 * dim, tones, dim < 0.5)
        for dx in (-1, 0, 1): c.dot(bx + dx, by - 0.2, 3.4 - abs(dx) * 0.6, LEAFY)


def pads(c, x, y, seed=0, n=4, tones=LEAFY, bloom=PINK, r=6.4):
    """Lily pads lying on the water, each with its cut, one of them in flower."""
    at = [(0, 0, 1.0), (-1.75, 0.55, 0.74), (1.55, 0.95, 0.66), (1.30, -1.05, 0.56), (-1.05, -1.0, 0.46)]
    for k in range(min(n, len(at)) - 1, -1, -1):
        dx, dy, q = at[k]
        q *= r * (0.9 + 0.2 * h(k, seed, 1))
        flip = -1 if seed % 2 else 1
        px, py = x + flip * dx * r, y + dy * r * 0.8
        m = c.disc(px, py, q, q * 0.72)
        w = np.arctan2((c.y - py) / 0.72, c.x - px)
        cut_ = np.pi * (0.28 + 0.5 * h(k, seed, 2))
        d = np.abs((w - cut_ + np.pi) % (2 * np.pi) - np.pi)
        rr = np.hypot(c.x - px, (c.y - py) / 0.72) / q
        m &= ~((d < 0.42) & (rr > 0.16))
        t = 4.0 - 0.8 * (c.x - px + (c.y - py) * 1.3) / q - np.where((np.abs((w * 8 / (2 * np.pi)) % 1 - 0.5) > 0.38) & (rr > 0.3) & (rr < 0.92), 0.9, 0)
        c.lay(m, tidy(np.clip(t, 0, 7), m, 2, 1), tones, 0, edge=(1.6, 5.4))
        low = shifted(m, 0, 1) & ~m & ~c.on
        c.ramp[low] = c.of(DEEP); c.tone[low] = 0.4
        if k == 0 and bloom is not None:
            for (dx, dy, t) in ((-3, 0, 2), (3, 0, 1), (-2, -2, 3), (2, -2, 2), (0, -3, 3), (-1, -1, 4), (1, -1, 3), (0, -2, 4), (-2, -1, 3), (2, -1, 2), (0, 1, 1), (-1, 1, 2), (1, 1, 1), (-1, 0, 3), (1, 0, 2)): c.dot(px + dx, py - 1 + dy, t, bloom)
            c.dot(px, py - 1, 3, GOLDY); c.dot(px, py - 2, 4, GOLDY)


def reeds(c, x, y, size=1.0, tones=LEAFY, seed=0, n=7, sway=0.0):
    """Reeds at the water's edge: long leaves that lean out from one foot, and between them stalks that bear a brown head each."""
    K = []
    for k in range(n):
        a = (k - (n - 1) / 2) / max(1, (n - 1) / 2)
        K.append((h(k, seed, 6), k, a, size * (15 + 11 * h(k, seed, 1)) * (1 - 0.20 * abs(a)), (k + seed) % 3 == 1))
    for (_, k, a, L, head) in sorted(K):
        px = x + a * 2.6 * size
        ex = px + a * 7.5 * size + (h(k, seed, 2) - 0.5) * 3 + sway
        if head: L *= 1.22; ex = px + (ex - px) * 0.4
        m = c.stroke([(px, y, 1.9), (px + (ex - px) * 0.35, y - L * 0.5, 1.9 if not head else 1.3), (ex, y - L, 0.9)], None)
        c.lay(m, 1.7 + 3.3 * np.clip((y - c.y) / L, 0, 1) + (0.7 if k % 2 else 0), tones, 1, 1.0, edge=None)
        if head:
            tx, ty = ex - (ex - px) * 0.10, y - L + 3
            for j, row in enumerate(("abc", "aac", "aac", "abc", "bbc", ".c.")):
                for i_, ch in enumerate(row):
                    if ch != ".": c.dot(tx - 1 + i_, ty + j, {"a": 5.0, "b": 3.8, "c": 2.2}[ch], BARKY)
            c.dot(tx, ty - 1, 5.6, tones); c.dot(tx, ty - 2, 5.0, tones)


def clover(c, x, y, w=20, high=10, tones=LEAFY, seed=0, n=16, bloom=None):
    """A low carpet: small leaves in threes, close in the middle and strewn at its edges, a flower here and there."""
    for k in sorted(range(n), key=lambda k: h(k, seed, 2)):
        a, d = h(k, seed, 1) * 2 * np.pi, np.sqrt(h(k, seed, 3)) ** 1.2
        px, py = x + np.cos(a) * d * w / 2, y + (h(k, seed, 2) - 0.5) * high
        up_ = 0.7 if h(k, seed, 4) > 0.5 else 0
        c.dot(px, py + 1, 1.2, tones); c.dot(px + 1, py + 1, 0.8, tones)
        for (dx, dy, t) in ((-1, 0, 4.2), (-2, 0, 3.6), (1, 0, 3.2), (2, 0, 2.6), (0, -1, 4.8), (0, -2, 5.2), (-1, -1, 4.6), (1, -1, 3.8), (0, 0, 2.4)): c.dot(px + dx, py + dy, t + up_ - 0.6, tones)
        if bloom is not None and k % 5 == 0: blossom(c, px, py - 2, bloom)


# ------------------------------------------------------------------------------------------------------------ roots

def rootlet(line, ws, f, side, seed, long, wide):
    """Where a side root goes: out of the one it leaves, at a narrow angle, then bending back to run beside it, never straight."""
    n = int(f * (len(line) - 1))
    p = line[n]
    d = line[min(len(line) - 1, n + 6)] - line[max(0, n - 6)]
    d = d / (np.linalg.norm(d) + 1e-9)
    q = np.array([-d[1], d[0]]) * side
    out = [(p[0], p[1], wide)]
    a = 0.62 + 0.4 * h(seed, 1, 51)
    pos, way = p.copy(), d * np.cos(a) + q * np.sin(a)
    k = 4 if long > 26 else 3
    for i in range(k):
        pos = pos + way * long / k
        out.append((pos[0], pos[1], wide * (1 - (i + 1) / k) ** 0.8 + 0.9))
        turn = -side * (0.10 + 0.34 * h(seed, i, 52)) * (1 if i < k - 2 else -0.8) + (h(seed, i, 53) - 0.5) * 0.7
        c_, s_ = np.cos(turn), np.sin(turn)
        way = np.array([way[0] * c_ - way[1] * s_, way[0] * s_ + way[1] * c_])
    return out


def root(c, pts, seed=0, tones=BARKY, kids=5, mid=3.4, shade=3, dress=0.5, inside=None, deep=0):
    """
    A great root through places (x, y, width), and the lesser ones that leave it, each forking again if it is thick enough. Children are laid first and the parent
    over them, so that they come out of its side. `dress` how much moss, leaf and fungus sits on it.
    """
    line, ws = limb_line(pts)
    total = float(np.linalg.norm(np.diff(line, axis=0), axis=1).sum())
    for k in range(kids):
        f = 0.14 + 0.72 * (k + 0.5 + (h(k, seed, 54) - 0.5) * 0.7) / kids
        w = ws[int(f * (len(ws) - 1))] * (0.50 + 0.16 * h(k, seed, 55))
        if w < 1.5: continue
        long = min(total * 0.42, 15 + w * 5.2) * (0.72 + 0.56 * h(k, seed, 56))
        side = 1 if (k + seed) % 2 else -1
        q = rootlet(line, ws, f, side, seed * 13 + k, long, w)
        if deep < 1 and w > 3.4: root(c, q, seed * 17 + k + 3, tones, 2, mid - 0.2, shade, dress * 0.5, inside, deep + 1)
        else: bark(c, q, tones, seed * 7 + k, mid - 0.2, 2.2, shade, 1.2, (0.5, 2.2), grain=0.6, inside=inside)
    m = bark(c, pts, tones, seed, mid, 2.5, shade, 1.4, (0.4, 2.4), knots=2 if ws.max() > 9 else 0, inside=inside)
    if dress:
        n = int(total / 26 * dress * 2)
        for k in range(n):
            f = 0.10 + 0.78 * (k + h(k, seed, 57)) / max(1, n)
            i = int(f * (len(line) - 1))
            x, y = line[i]
            w = ws[i]
            if w < 4: continue
            z = h(k, seed, 58)
            if z < 0.42: cushion(c, x, y - w * 0.12, w * (1.5 + h(k, seed, 59)), 3.5 + w * 0.22, LEAFY, seed + k, [None, WHITE, PINK][int(h(k, seed, 60) * 3)])
            elif z < 0.62: sprout(c, x, y - w * 0.35, LEAFY)
            elif z < 0.82: mushroom(c, x, y - w * 0.3, 2.2 + 1.6 * h(k, seed, 61), 3, "teal", 0.1, k)
            else: ivy(c, x, y - 1, 5 + 5 * h(k, seed, 62), LEAFY, k + seed)
    return m
