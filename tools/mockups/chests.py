#!/usr/bin/env python3
"""
The chests one keeps things in at home (decision 0207), two tiles broad each, made after the chest the bells give up in the Blushgrove (garden.chest; the owner, 29 December 2026: "Maybe chests take up two tiles? closer to the flower chest already in game - but refine!"): a round lid, bound at both ends, a rim, a
lock, feet; every kind of a dark wood or a metal of its own, with a way of its own of being bound and shut. What is laid into the lid is whoever owns it's to choose (LOGOS).

    python3 -W ignore tools/mockups/chests.py out.png
"""

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
from block import field, h, ramp, specks  # noqa: E402,F401
from kit import Sheet  # noqa: E402
from logos import LOGOS, ORDER, TONES  # noqa: E402
from solid import seen  # noqa: E402

OAK = ramp("#1c1016", "#38201f", "#583326", "#7c4b31", "#a16b41", "#c9955d", "#efca8e")
PALM = ramp("#21160f", "#433018", "#684f23", "#8d6d31", "#b28f47", "#d6b56a", "#f4dfa2")
CHERRY = ramp("#210d18", "#431827", "#6b2633", "#943a3f", "#ba5a50", "#dc8872", "#f8c2a8")
PINE = ramp("#151a18", "#2c3529", "#465039", "#636c4c", "#868c64", "#aeb086", "#dad8b0")
DRIFT = ramp("#1c1f2a", "#363c48", "#545b67", "#767d86", "#9ba1a5", "#c3c7c3", "#ebece3")
WALNUT = ramp("#150e16", "#2b1c25", "#452e36", "#624546", "#84615a", "#ac8876", "#dcbea2")
IRON = ramp("#14141d", "#292a37", "#434556", "#64687a", "#8c91a2", "#bdc2ce", "#f0f2f5")
PLATE = ramp("#0e1428", "#1c2c4c", "#2e466e", "#466894", "#6a90b8", "#9cc0dc", "#dff0fa")
WROUGHT = ramp("#121118", "#24232c", "#3a3843", "#55525e", "#75717e", "#a19ca9", "#dcd8e2")
BRASS = ramp("#2e1711", "#5c3315", "#91601d", "#c98e2c", "#f0bc4c", "#fde48c", "#fffbe0")
COPPER = ramp("#2e1018", "#602321", "#9a3f2a", "#d06d3f", "#f29a61", "#ffd1a4", "#fff3e0")
BRONZE = ramp("#281812", "#533618", "#835b20", "#b48631", "#ddb556", "#f6df90", "#fffbe4")
STEEL = ramp("#151d30", "#2c3e5a", "#4a6685", "#7494b1", "#a7c3d6", "#daeaf3", "#ffffff")
CORD = ramp("#33211a", "#5a3f2a", "#836040", "#aa845a", "#cda97c", "#e9cfa6", "#fdf0d6")
HIDE = ramp("#24120f", "#47241b", "#6c3a28", "#935439", "#b87650", "#d9a076", "#f4cfab")
VELVET = ramp("#121230", "#1d2150", "#2c3575", "#40509c", "#5f74c0", "#8fa4de", "#cad6f6")
SILK = ramp("#2a0f1e", "#4c1a2e", "#742a40", "#9d4353", "#c4666c", "#e4958e", "#fbcdbc")
GEM = ramp("#10204e", "#183a86", "#2664bc", "#469ae0", "#80ccf6", "#c4f0ff", "#ffffff")

PEG = ramp("#3a2018", "#6a3f26", "#9a6236", "#c78a4c", "#e8b572", "#fbdca4", "#fff4d8")
SHELL = ramp("#5a3038", "#8a4c50", "#b87672", "#dca296", "#f4c8b6", "#ffe6d8", "#fffaf2")
VERDIGRIS = ramp("#0f2a2c", "#1b4745", "#2c675f", "#47897b", "#70ad9a", "#a5d2be", "#e4f7ea")
WD, YB, YF, ZT, TALL = 13.0, -14.4, -1.6, 8.4, 7.2                                                                     # half as broad as it is, its back, its front, how high its box is and how high its lid
HELD = 6.7, -8.0, -0.8, 5.0, 4.0                                                                                       # and as it lies in the bag
SUN_, FILL_ = np.array([-0.6, -0.32, 1.0]) / np.linalg.norm([0.6, 0.32, 1.0]), np.array([-0.38, 0.78, 0.50]) / np.linalg.norm([0.38, 0.78, 0.50])
STAVE = np.pi / 6                                                                                                    # how much of its round lid each of its boards is


def chest(tones=OAK, bands=IRON, lock=BRASS, lining=None, held="nails", shut="ring", rim=None, iron=False, turn=0.0, logo=None, small=False, over=None, way=0, size=None):
    """
    `turn` from 0, shut, to 1, its lid all the way up. `held`: how what binds it holds: with nails, as cord wound round, as leather sewn on, or with rivets. `shut`: what shuts it: a ring of a lock, a peg through a loop, a shell, a buckle, a stone. `rim`: of what the edge of its lid is, if not of what binds it.
    `iron`: of plates and not of boards. `over`: what has grown over it or runs through it (found.py): a ramp, and a function that says where it is and in which tone, from its lid or its front, how far across and how far round or up. `way`: which way it looks, in quarter turns from us round by the east (found.py: the one that runs). `size`: its measures, if they are not those of every chest.
    """
    wd, yb, yf, zt, tall = HELD if small else size or (WD, YB, YF, ZT, TALL); bx, bw, lr, STV = (1.1, 0.8, 1.75, np.pi / 4) if small else (1.9, 1.45, 3.0, STAVE); ym, D = (yb + yf) / 2, (yf - yb) / 2; L = 2 * D + 0.9; a = 1.72 * turn; ca, sa = np.cos(a), np.sin(a); opened = turn > 0.02; metal_rim = rim is None
    def slab(q, half, r): d = [np.abs(v) - w + r for v, w in zip(q, half)]; return np.sqrt(sum(np.maximum(v, 0) ** 2 for v in d)) + np.minimum(np.maximum(np.maximum(d[0], d[1]), d[2]), 0) - r
    low = 0.0 if small else 0.4
    def body(x, y, z): k = 1 - 0.055 * (1 - np.clip(z / zt, 0, 1)); return slab((x / k, (y - ym) / k, z - zt / 2 - low), (wd, D, zt / 2 - low), 0.4 if small else 1.0)
    def room(x, y, z): return slab((x, y - ym, z - zt / 2 - 3.2), (wd - 1.9, D - 1.9, zt / 2 + 0.6), 0.8)
    def local(y, z): Y, Z = y - yb + 0.3, z - zt; return Y * ca + Z * sa, -Y * sa + Z * ca
    def barrel(x, u, v, g): r, t = L / 2 - g, tall - g; b = np.hypot((u - L / 2) / r, v / t) + 1e-6; m = np.hypot((u - L / 2) / r ** 2, v / t ** 2) + 1e-6; return np.maximum(np.maximum(b * (b - 1) / m * 0.8, -v - (9 if g else 0)), np.abs(x) - wd - 0.5 + g)
    def catch(x, u, v):                                                                                               # what shuts it, at the front of its lid
        out = u - L - 0.2
        if shut == "peg": return np.maximum(np.hypot(v + 0.4, out - 0.6) - (1.0 if small else 1.5), np.abs(x) - (2.2 if small else 4.0))
        if shut == "shell": return np.maximum(np.hypot(x, v) - 1.9, np.abs(out) - 0.95) if small else 99 + 0 * x if not opened else np.maximum(np.maximum(np.hypot(x / 1.30, v - 0.2) - 3.1, -3.3 - v), np.abs(out) - 1.0)
        if shut == "buckle": return np.maximum(np.maximum(np.abs(x) - (1.6 if small else 2.4), np.abs(v + 0.6) - (1.7 if small else 2.7)), np.abs(out) - 0.95)
        return np.maximum(np.hypot(x, v + 0.2) - lr, np.abs(out) - 0.95)
    def parts(x, y, z):
        u, v = local(y, z); b, l = body(x, y, z), barrel(x, u, v, 0); ax = np.abs(np.abs(x) - wd + bx) - bw; out = 0.3 if small else 0.55
        if held == "cord": out = 0.5
        bb, lb = np.maximum(np.maximum(b - out, -0.2 - z), ax), np.maximum(l - out, ax); rm = np.maximum(l - (0.3 if small else 0.45), np.abs(v - (0.5 if small else 0.75)) - (0.55 if small else 0.85)); fr = 1.1 if small else 1.5; foot = np.sqrt((np.abs(x) - wd + fr) ** 2 + (np.abs(y - ym) - D + fr) ** 2 + (z - fr) ** 2) - (1.2 if small else 2.2)
        if opened: hb, hl = -room(x, y, z), -barrel(x, u, v, 1.5); b, bb, l, lb, rm = np.maximum(b, hb), np.maximum(bb, hb), np.maximum(l, hl), np.maximum(lb, hl), np.maximum(rm, hl)
        return np.minimum(b, l), np.minimum(np.minimum(bb, lb), foot), rm, catch(x, u, v), u, v
    cw, sw = [(1, 0), (0, 1), (-1, 0), (0, -1)][way]                                                                     # what is seen, turned back into its own places: about the middle of its foot
    def own(x, y): Y = y - ym; return x * cw - Y * sw, x * sw + Y * cw + ym
    sun, fill = [np.array([v[0] * cw - v[1] * sw, v[0] * sw + v[1] * cw, v[2]]) for v in (SUN_, FILL_)]
    def shade(n): return 3.5 * np.maximum(n @ sun, 0) + 1.55 * np.maximum(n @ fill, 0)
    def dress(x, y, z, n):
        wooden, bound, rm, lk, u, v = parts(x, y, z); near = np.minimum(np.minimum(wooden, bound), np.minimum(rm, lk)) + 0.05; k = np.where(lk < near, 2, np.where(bound < near, 1, np.where(rm < near, 4, 0))); t = np.zeros(x.shape); w = k == 0
        lid = (barrel(x, u, v, 0) < 0.9) & (v > -0.2); arc = np.arctan2(v / tall, (u - L / 2) / (L / 2)); on = w & lid & (np.abs(x) < wd + 0.3)
        # its lid: boards, each of one tone, a dark line between two, the upper edge of each in the light
        mid = (np.floor(arc / STV) + 0.5) * STV; f = np.mod(arc / STV, 1); ny, nz = np.cos(mid) / (L / 2), np.sin(mid) / tall; m = np.stack([0 * mid, ny * ca - nz * sa, ny * sa + nz * ca], -1); m = m / np.linalg.norm(m, axis=-1, keepdims=True); face = np.abs(n[:, 0]) < 0.5
        t = np.where(on & face, shade(m) - shade(n), t); t = np.where(on & face, t + np.where(f < 0.17, -1.0, np.where(f > 0.83, 0.45, 0)) * (0.0 if iron else 1.0), t)
        if iron: t = np.where(on & face & (np.abs(np.abs(x) - wd + 4.6) < 0.5), t - 0.8, t)
        front = w & ~lid & (n[:, 1] > 0.5); t = np.where(front & ~iron & (not small), np.where(np.floor(z) == 4, -1.0, np.where(np.floor(z) == 3, 0.4, 0)), t); t = np.where(w & ~lid, t - 0.35, t)
        edge = np.abs(x) - wd + bx; b = k == 1
        t = np.where(b & (np.abs(edge) > (0.2 if small else 1.05)), t - 0.35 * np.sign(edge) * np.sign(x), t)
        if held == "sewn": t = np.where(b & (np.abs(np.abs(edge) - 0.9) < 0.35) & (np.mod(np.where(lid, u - v, y - z) + 60, 2.0) < 1.0), t + 1.3, t)
        if held == "cord": q = np.mod(np.where(lid, u - v, y - z - 1.1) - 0.7 * edge * np.sign(x) + 60, 3.0); t = np.where(b, t + np.where(q < 1.0, -1.5, np.where(q < 2.0, 0.5, 0.0)), t)
        c = k == 2
        if shut in ("ring", "stone"):
            hole = c & ((np.abs(x) < 1.0) & (np.abs(v) < 0.6) if small else (np.hypot(x, v - 0.2) < 0.95) | ((np.abs(x) < 0.55) & (v < 0.2) & (v > -2.0))); t = np.where(c, 0.55, t)
            if shut == "ring": k, t = np.where(hole, 3, k), np.where(hole, -0.8, t)
            else: g = c & (np.hypot(x, v) < (1.1 if small else 1.75)); k, t = np.where(g, 5, k), np.where(g, 1.4 - 1.1 * (x + 0.8) - 0.7 * (0.6 - v), t)
        elif shut == "shell": t = np.where(c, 0.5 - 1.6 * (np.abs(np.abs(x) - 1.5) < 0.5), t)
        elif shut == "buckle": q = c & (np.abs(x) < (0.8 if small else 1.35)) & (np.abs(v + 0.6) < (0.8 if small else 1.6)); k, t = np.where(q, 1, k), np.where(q, np.where(np.abs(x) < 0.5, 1.2, -0.9), np.where(c, 0.5, t))
        elif shut == "peg": t = np.where(c, -0.5 - 1.2 * (np.abs(x) > 3.2), t); q = c & (np.abs(np.abs(x) - (0.0 if small else 1.5)) < 0.55); k, t = np.where(q, 1, k), np.where(q, 1.6, t)
        if opened:
            inn = (room(x, y, z) < 0.45) & (z < zt - 0.3) & (k == 0); under = (barrel(x, u, v, 1.5) < 0.45) & (v > 0.1) & (k == 0) & (n[:, 1] > -0.2) & (np.abs(x) < wd - 0.8)
            t = np.where(inn, -2.0 + 0.22 * z - 0.05 * np.abs(x), np.where(under, -1.3 + 0.10 * u, t))
            if lining is not None: k, t = np.where(under | inn, 6, k), np.where(under, -0.5 + 0.12 * u, np.where(inn, -0.9 + 0.12 * z, t))
        if over is not None: q, much = over[1](lid, x, arc, z); q = q & np.isin(k, (0, 1, 4)) & (lid | (n[:, 1] > 0.5) | (n[:, 2] > 0.7)); k, t = np.where(q, 7, k), np.where(q, much, t)
        return t, k
    f, d_ = lambda x, y, z: np.minimum.reduce(parts(x, y, z)[:4]), dress
    if way: f, d_ = lambda x, y, z: np.minimum.reduce(parts(*own(x, y), z)[:4]), lambda x, y, z, n: dress(*own(x, y), z, np.stack([n[:, 0] * cw - n[:, 1] * sw, n[:, 0] * sw + n[:, 1] * cw, n[:, 2]], -1))
    s = seen(f, 34, 24, 6 + 8 * (way % 2), 28, [tones, bands, lock, WALNUT, bands if rim is None else rim, GEM, lining if lining is not None else tones, tones if over is None else over[0]], d_, fine=4, base=0.95, sun=3.5, fill=1.55, close=1.2, shade=0.45)
    on = s.on; gap = ~on & (np.cumsum(on, 1) > 0) & (np.cumsum(on[:, ::-1], 1)[:, ::-1] > 0) & (np.cumsum(on, 0) > 0) & (np.cumsum(on[::-1], 0)[::-1] > 0); s.rgb[gap] = np.array(tones[1]); s.kind[gap] = 0; s.on |= gap
    def nail(side, r, at=11):
        c, q = s.ox + (at if side > 0 else -at - 1), int(np.floor(s.oy + r))
        if 1 <= q < s.on.shape[0] - 1 and all(s.on[b, c] and s.kind[b, c] in (1, 0) for b in (q, q + 1)): r_ = bands if s.kind[q, c] == 1 else tones; s.rgb[q, c], s.rgb[q + 1, c] = np.array(r_[6 if side < 0 else 5]), np.array(r_[2 if side < 0 else 1])
    if held in ("nails", "rivets") and not small and not way:
        for side in (-1, 1):
            nail(side, yf - 4.9)
            for th in (0.62, 1.12, 1.62, 2.12):
                u, v = L / 2 + (L / 2 + 0.5) * np.cos(th), (tall + 0.5) * np.sin(th)
                if np.cos(th + a) + np.sin(th + a) > 0.2: nail(side, yb - 0.3 + u * ca - v * sa - zt - u * sa - v * ca)
    if shut == "shell" and not opened and not small: stamp(s, SCALLOP, s.ox - 4, s.oy - 12, dict(zip("abcde", lock[1:6])), False)
    if logo: stamp(s, LOGOS[logo], s.ox - len(LOGOS[logo][0]) // 2 - len(LOGOS[logo][0]) % 2, s.oy - 26 + (12 - len(LOGOS[logo])) // 2, {c: [int(q[i:i + 2], 16) for i in (1, 3, 5)] for c, q in TONES.items()})
    return s


SCALLOP = ("..eeed..", ".ebeebd.", "eebeebdd", "eebeebdd", ".ebeebd.", ".cbeebc.", "..bddb..", ".bccccb.")


def stamp(s, rows, x0, y0, tones, sunk=True):
    """Lays a small picture into a thing, a line of shade under it."""
    for j, row in enumerate(rows):
        for i, c in enumerate(row):
            if c != ".": s.rgb[y0 + j, x0 + i] = tones[c]
            elif sunk and j and rows[j - 1][i] != ".": s.rgb[y0 + j, x0 + i] = s.rgb[y0 + j, x0 + i] * 0.62
        if sunk and j == len(rows) - 1:
            for i, c in enumerate(row):
                if c != "." and s.on[y0 + j + 1, x0 + i]: s.rgb[y0 + j + 1, x0 + i] = s.rgb[y0 + j + 1, x0 + i] * 0.62


KINDS = dict(oak=dict(tones=OAK), palm=dict(tones=PALM, bands=CORD, lock=PEG, held="cord", shut="peg"), cherry=dict(tones=CHERRY, bands=BRASS), pine=dict(tones=PINE, bands=HIDE, held="sewn", shut="buckle", rim=PINE), drift=dict(tones=DRIFT, bands=VERDIGRIS, lock=SHELL, shut="shell"),
             copper=dict(tones=OAK, bands=COPPER, lock=COPPER), bronze=dict(tones=WALNUT, bands=BRONZE), iron=dict(tones=WROUGHT, bands=IRON, held="rivets", iron=True), steel=dict(tones=PLATE, bands=STEEL, lining=VELVET, held="rivets", shut="stone", lock=STEEL, iron=True))
TURNS = (0.17, 0.44, 0.74, 1.0)

def logo_rows(turn):
    """Where what is laid into the lid is seen once it is turned so far: the first row of it, up from the chest's foot, and for that row and each under it which of the logo's twelve rows is seen there. (Shut, those twelve lie from the twenty-sixth row up.)"""
    D = (YF - YB) / 2; L = 2 * D + 0.9; a = 1.72 * turn; ca, sa = np.cos(a), np.sin(a); th = np.linspace(0.02, np.pi - 0.02, 4000); u, v = L / 2 * (1 + np.cos(th)), TALL * np.sin(th); y, z = YB - 0.3 + u * ca - v * sa, ZT + u * sa + v * ca; ny, nz = np.cos(th) / (L / 2), np.sin(th) / TALL
    seen_, row, was = (ny * ca - nz * sa) + (ny * sa + nz * ca) > 0, y - z, np.floor((YB - 0.3 + u) - (ZT + v)) + 26; rows = {}
    for r in range(-60, 0):
        k = np.nonzero(seen_ & (np.abs(row - r - 0.5) < 0.1))[0]
        if len(k) and 0 <= was[k[np.argmax(z[k])]] < 12: rows[r] = int(was[k[np.argmax(z[k])]])
    first = min(rows); return -first, [rows.get(r, -1) for r in range(first, max(rows) + 1)]


def shaded(s, margin=2):
    """What lies on the ground round its foot: (how dark, 0 to 1), for a pixel or two, darkest right at it, so that it stands on any floor."""
    H, W = s.on.shape; d = np.zeros((H, W)); foot = s.oy
    cols = np.nonzero(s.on[foot - 3:foot + 1].any(0))[0]; x0, x1 = cols.min(), cols.max()
    for y in range(foot - 9, foot + 3):
        for x in range(x0 - margin, x1 + margin + 1):
            out = max(x0 - x, x - x1, 0) + max(0, y - foot); d[y, x] = {0: 0.5, 1: 0.5, 2: 0.2}.get(out, 0) if y > foot - 9 + max(x0 - x, x - x1, 0) else 0
    return d


if __name__ == "__main__":
    import garden
    import home
    from PIL import Image
    some = ("log", "leaf", "flower", "mushroom", "fish", "pick", "coin", "sword", "gem"); what = list(KINDS.items())
    rows = [home.laid([garden.chest()] + [chest(logo=g, **k) for (_, k), g in zip(what[:4], some)], 34, 34, 8, (196, 146, 84), 6), home.laid([chest(logo=g, **k) for (_, k), g in zip(what[4:], some[4:])], 34, 34, 8, (146, 126, 134), 6), home.laid([chest(**k) for _, k in what[:4]] + [chest(turn=1, **KINDS["palm"])], 34, 46, 8, (124, 116, 64), 6), home.laid([chest(turn=q, **KINDS["cherry"]) for q in TURNS] + [chest(turn=1, **KINDS["steel"])], 34, 46, 8, (124, 116, 64), 6)]
    Image.fromarray(np.concatenate(rows, 0)).save(sys.argv[1])
