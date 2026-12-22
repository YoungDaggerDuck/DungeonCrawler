# Moss and broken slabs: what time does to a built floor (22 December 2026, fifth round; the owner: "instead of reusing grass tiles have some broken tiles/moss
# etc."). Both follow the tiles:
#
#   - moss is a number to a tile, how far it has grown. It begins in the joints between slabs, where water stands, and in corners; it swells to cushions round
#     them; at last it covers the slab and its joints can only be guessed. A cushion is a small round dome, lit on its upper left, so moss is soft and low where
#     grass is blades. It hangs over the edge of whatever it grows on;
#   - a slab is whole, cracked, broken in pieces, or has pieces missing, by one number to a tile again. What is under it shows in the gaps, a step lower: the
#     slab's own thickness is seen at its south side and its shade falls into the gap at the other two.
#
# All of it is worked out from the place alone, so that a tile can be drawn by itself and meets its neighbours.

import numpy as np

from brush import field, shifted, specks
from kit import h, ramp

MOSS = ramp("#12302a", "#1b4a33", "#2b6637", "#41833a", "#67a53c", "#95c544", "#cdea6a")


# ------------------------------------------------------------------------------------------------------------ moss

def cushions(amount, X, Y, seed=0, cell=5.0, snap=0, dark=0.0, bare=None):
    """
    Moss over an array of places: which of them it covers, and their tone. `amount` is how much grows at each, from 0 to about 1; under 0.2 there is none.
    `X`, `Y` are the places' own pixels in the world. `snap` is how far apart the joints of the slabs are, for moss to run along them;
    `bare` where there are no slabs and so no joints.
    """
    H, W = amount.shape
    x0, y0 = int(X.min()), int(Y.min())
    high, tone, on = np.full((H, W), -1.0, np.float32), np.zeros((H, W), np.float32), np.zeros((H, W), bool)
    i0, i1, j0, j1 = int(x0 // cell) - 1, int((X.max()) // cell) + 2, int(y0 // cell) - 1, int((Y.max()) // cell) + 2
    ii, jj = np.meshgrid(np.arange(i0, i1), np.arange(j0, j1))
    cx = (ii + 0.5 + (specks(ii, jj, seed + 1) - 0.5) * 1.0) * cell
    cy = (jj + 0.5 + (specks(ii, jj, seed + 2) - 0.5) * 1.0) * cell
    if snap:
        q = np.round((cx + 1) / snap) * snap - 1; near = np.abs(cx - q) < 3.2; cx = np.where(near, q + (specks(ii, jj, seed + 6) - 0.5) * 2, cx)
        q = np.round((cy + 1) / snap) * snap - 1; near = np.abs(cy - q) < 3.2; cy = np.where(near, q + (specks(ii, jj, seed + 7) - 0.5) * 2, cy)
    ax, ay = np.clip(np.round(cx - x0).astype(int), 0, W - 1), np.clip(np.round(cy - y0).astype(int), 0, H - 1)
    a = amount[ay, ax]
    size = specks(ii, jj, seed + 3)
    r = np.where(a < 0.20, 0, 1.2 + 3.4 * np.clip((a - 0.20) / 0.6, 0, 1) + (size - 0.45) * (1.0 + 1.6 * np.clip(a, 0, 1)))
    lift = specks(ii, jj, seed + 4) * 1.4
    i, j = np.floor(X / cell).astype(int) - i0, np.floor(Y / cell).astype(int) - j0
    n, m = ii.shape[1], ii.shape[0]
    for dj in (-1, 0, 1):
        for di in (-1, 0, 1):
            p, q = np.clip(i + di, 0, n - 1), np.clip(j + dj, 0, m - 1)
            R = r[q, p]
            dx, dy = X - cx[q, p], (Y - cy[q, p]) * 1.12
            d2 = dx * dx + dy * dy
            inside = d2 < R * R
            z = np.sqrt(np.maximum(0, R * R - d2)) + lift[q, p]
            top = inside & (z > high)
            nx, ny, nz = dx / np.maximum(R, 0.1), dy / np.maximum(R, 0.1), np.sqrt(np.maximum(0, 1 - d2 / np.maximum(R * R, 0.01)))
            t = 3.0 + 2.2 * (-0.55 * nx - 0.62 * ny + 0.56 * nz - 0.42) + (size[q, p] - 0.5) * 0.8
            tone = np.where(top, t, tone)
            high = np.where(top, z, high)
            on |= inside
    if snap:                                                                # between two cushions the joint itself is green
        jx, jy = (X + 1) % snap < 1, (Y + 1) % snap < 1
        run = (jx | jy) & (amount > 0.27) & ~on
        if bare is not None: run &= ~bare
        tone = np.where(run, 1.7 + (specks(X, Y, seed + 8) > 0.6), tone); on |= run
    # a carpet is calm: where much grows the domes sink into it, and only the swell of the whole and a few tips are left
    calm = np.clip((amount - 0.62) / 0.35, 0, 0.72)
    tone = tone * (1 - calm) + calm * (3.35 + (field(X, Y, 11.0, seed + 12) - 0.5) * 1.7)
    s = specks(X + 7, Y + 3, seed + 9)
    tone = tone + np.where(s > 0.93, 1.1, 0) - np.where(s < 0.07, 0.8, 0) + (field(X, Y, 23.0, seed + 5) - 0.5) * 1.3 - dark
    below, above, left = ~shifted(on, 0, -1), ~shifted(on, 0, 1), ~shifted(on, 1, 0)
    below[-1], above[0], left[:, 0] = False, False, False
    tone = tone - np.where(on & below, 1.4, 0) + np.where(on & above, 0.7, 0) + np.where(on & left & ~below, 0.3, 0)
    return on, np.clip(tone, 0, 6)


def painted(tone, tones=MOSS): return np.asarray(tones, np.float32)[np.clip(np.round(tone), 0, len(tones) - 1).astype(int)]


# ------------------------------------------------------------------------------------------------------------ slabs

def slab(w, high, hurt=0.0, seed=0, mid=3.6, pits=0.022):
    """
    One slab, `w` by `high` pixels with its joint along its right and its foot: its tones, and where pieces of it are gone. `hurt` is what has happened to it: under
    0.2 nothing, then a crack, from 0.36 it lies in pieces, from 0.5 pieces are missing, near 1 little is left.
    """
    v, u = np.mgrid[0:high, 0:w]
    n = h(seed, 1, 11)
    t0 = mid + (0.6 if n > 0.80 else -0.6 if n < 0.20 else 0)
    t = np.full((high, w), t0, np.float32)
    t[(specks(u + seed * 37 % 911, v + seed * 53 % 877, 13) > 1 - pits)] -= 1.0
    gone = np.zeros((high, w), bool)
    body = (u < w - 1) & (v < high - 1)
    if hurt < 0.36:
        t[v == 0] = t0 + 1.3; t[(u == 0) & (v > 0)] = t0 + 0.8
        t[(u == w - 2) & (v > 0)] = t0 - 0.8; t[(v == high - 2)] = t0 - 0.8
        t[(u == w - 2) & (v == 0)] = t0 + 0.3
        if hurt > 0.2:                                                      # one crack across it: straight stretches, a turn at each
            along, across = (w, high) if h(seed, 2) < 0.6 or w > high else (high, w)
            many = max(3, along // 6)
            a0, a1 = 2 + h(seed, 20) * (across - 5), 2 + h(seed, 21) * (across - 5)
            at = [a0 + (a1 - a0) * q / many + (h(seed, 22 + q) - 0.5) * 4.4 for q in range(many + 1)]
            stop = along if h(seed, 3) < 0.6 else int(along * 0.62)
            p, o = (u, v) if along == w else (v, u)
            c = np.interp(p, np.linspace(0, along, len(at)), at)
            m = (np.abs(o - c) < 0.75) & body & (p < stop)
            t[m] = 1.4
            t[(np.abs(o - 1 - c) < 0.75) & body & ~m & (p < stop)] = t0 + 0.9
        t[~body] = 1.5
        return t, gone
    # in pieces: each takes the ground nearest to its own middle
    area = w * high / 256
    many = max(3, int(round(area * (2.6 + 2.6 * min(1, (hurt - 0.36) / 0.4)))))
    pts, k = [], 0
    while len(pts) < many and k < 200:
        q = (1.5 + h(seed, k, 31) * (w - 4), 1.5 + h(seed, k, 32) * (high - 4)); k += 1
        if all(np.hypot(q[0] - a, q[1] - b) > 5.0 - k * 0.02 for a, b in pts): pts.append(q)
    d = np.stack([np.hypot(u - a, (v - b) * 1.06) for a, b in pts])
    order = np.sort(d, axis=0)
    label = np.argmin(d, axis=0)
    split = (order[1] - order[0]) < (1.25 if hurt < 0.55 else 1.7)
    lost = np.array([h(seed, q, 33) < (hurt - 0.42) * 1.5 for q in range(len(pts))])
    if hurt < 0.5: lost[:] = False
    elif hurt < 0.75 and lost.all(): lost[0] = False
    gone = lost[label]
    lean = np.array([(h(seed, q, 34) - 0.5) * 1.3 for q in range(len(pts))])
    t += lean[label]
    solid = body & ~gone & ~split
    lab = np.where(solid, label, -1)
    up, left = np.full_like(lab, -2), np.full_like(lab, -2)
    up[1:], left[:, 1:] = lab[:-1], lab[:, :-1]
    dn, rt = np.full_like(lab, -2), np.full_like(lab, -2)
    dn[:-1], rt[:, :-1] = lab[1:], lab[:, 1:]
    t = np.where(solid & (up != lab), t + 1.2, np.where(solid & (left != lab), t + 0.7, np.where(solid & ((dn != lab) | (rt != lab)), t - 0.9, t)))
    t[split & ~gone & body] = 1.1
    t[~body] = 1.5
    # a joint between two missing pieces is gone with them
    near = shifted(gone, 1, 0) | shifted(gone, 0, 1) | gone
    gone = gone & body | (~body & near) | (split & (shifted(gone, 1, 0) | shifted(gone, -1, 0) | shifted(gone, 0, 1) | shifted(gone, 0, -1)))
    return t, gone


def sunk(img, gone, under, tones, stone):
    """
    What lies under the slabs, where they are gone: `under` the picture of it. Over its north edge the slab's thickness is seen, then its shade; along its west edge its
    shade alone. Chips of the slab lie in it.
    """
    solid = stone & ~gone
    H, W = gone.shape
    img[gone] = under[gone] * 0.86
    face = gone & shifted(solid, 0, 1)
    dim = gone & ~face & (shifted(solid, 0, 2) | shifted(solid, 1, 0) | shifted(face, 1, 0))
    soft = gone & ~face & ~dim & (shifted(solid, 0, 3) | shifted(solid, 2, 0))
    img[dim] = img[dim] * 0.56; img[soft] = img[soft] * 0.78
    img[face] = np.array(tones[1])
    ys, xs = np.nonzero(gone)
    for y, x in zip(ys, xs):
        n = h(x, y, 71)
        if n > 0.975 and 3 < x < W - 4 and 3 < y < H - 4:
            wide = 2 + int(h(x, y, 72) * 2.4)
            if not gone[y - 1:y + 2, x:x + wide + 1].all(): continue
            img[y, x:x + wide] = tones[5]; img[y, x + wide - 1] = tones[4]
            img[y + 1, x:x + wide] = tones[2]
            img[y + 2, x + 1:x + wide + 1] *= 0.6
