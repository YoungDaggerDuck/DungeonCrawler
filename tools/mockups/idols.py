# The statues and the face-rocks of the temple's people (22 December 2026, third round; the owner: "for the statues and face-rocks, we can make this more
# engaging and better as well!").
#
# Each is somebody or does something: one holds a lamp and looks at whoever comes, one weeps a spring, one has a tree growing out of its head and roots down its
# cheeks, one is a hand and no more, one is a giant asleep with its arms round its knees, and the gate is a mouth. They are cut of the pale violet stone the
# owner's rocks are of, in great plain planes with few cracks, so that green, orange root and the light of the caps stand out on them. Origins are the middle of
# a thing's foot; a tile is sixteen.
#
# Of these the owner chose the lamp keeper, which goes on in glade.py, drawn with more depth. The rest are set aside with temple_overgrown.py.

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from bosses import *  # noqa: E402,F403
from bosses import crack, limb  # noqa: E402
from brush import _lattice  # noqa: E402

LAV = ramp("#241c32", "#423652", "#655877", "#8b7f9a", "#b0a6b9", "#d0c8d2", "#eae5e6", "#fffdf6")
WATER = ramp("#123a4a", "#17606e", "#1f8a93", "#46b8b8", "#93dfd6", "#e4fbf2")
FLAME = ramp("#7a1f2b", "#c8381f", "#f26a1c", "#fca62a", "#ffd95a", "#fff6c8")
COPPER = ramp("#2a1c22", "#54362c", "#8a5c34", "#c08a42", "#ecc062", "#fdeaa6")


def slab(c, x0, x1, y, deep, high, tones=LAV, mid=4.0, seed=0, joints=0, lip=True):
    """A squared stone from x0 to x1, its near foot at y: its top, `deep` up the screen, and its front, `high`."""
    top = (c.x >= x0) & (c.x < x1) & (c.y >= y - high - deep) & (c.y < y - high)
    front = (c.x >= x0) & (c.x < x1) & (c.y >= y - high) & (c.y < y)
    u = (c.x - x0) / max(1, x1 - x0)
    n = (field(c.x + 60, c.y + 60, 6, seed) - 0.5) * 0.9
    c.lay(top, np.floor(mid + 1.4 - 0.5 * u + n + 0.5), tones, 0, edge=None)
    c.lay(front, np.floor(mid - 0.9 - 0.7 * u + n + 0.5), tones, 3, 1.2, edge=None)
    if lip: c.tone[front & (c.y < y - high + 1)] = min(len(tones) - 1, mid + 2.4)
    c.tone[top & (c.y < y - high - deep + 1)] = min(len(tones) - 1, mid + 2.2)
    c.tone[top & (c.x < x0 + 1)] = min(len(tones) - 1, mid + 2.0)
    c.tone[(top | front) & (c.x >= x1 - 1)] = mid - 2.2
    c.tone[front & (c.y >= y - 1)] = 0.6
    for k in range(joints):
        x = x0 + (x1 - x0) * (k + 1) / (joints + 1) + (h(k, seed, 3) - 0.5) * 3
        c.tone[(np.abs(c.x - np.round(x)) < 0.5) & (top | front)] = mid - 2.0
        c.tone[(np.abs(c.x - np.round(x) - 1) < 0.5) & (top | front)] += 0.8
    return top | front


def mossed(c, mask, tones=LEAFY, share=0.35, seed=0, high=0.55, hang=5, r=6.0):
    """Moss and leaf where a stone faces up: from its upper edge down, in lobes, some of it hanging."""
    top = np.full(c.W, 1e9)
    for x in range(c.W):
        col = np.nonzero(mask[:, x])[0]
        if len(col): top[x] = col[0]
    T = np.broadcast_to(top, mask.shape)
    d = (np.arange(c.H)[:, None] - T)
    n = field(c.x + 33, c.x * 0 + 11, 9.0, seed) * 0.62 + field(c.x + 33, c.x * 0 + 31, 3.4, seed + 1) * 0.38
    m = mask & (d >= 0) & (d < (n - (1 - share)) * hang * 5.2)
    lab, k = ndimage.label(m)
    for q in range(1, k + 1):
        if (lab == q).sum() < 8: m[lab == q] = False
    if m.any(): leafy(c, m, tones, r=r, seed=seed + 5, mid=3.5, jag=1.8, shade=2)
    return m


def chips(c, mask, n=5, seed=0, dark=1.8):
    """Where flakes have gone from its face: a few small dark bites, each with a pale lower lip."""
    ys, xs = np.nonzero(mask & ~rim(mask))
    if len(ys) == 0: return
    for k in range(n):
        q = int(h(k, seed, 7) * len(ys))
        x, y, r = xs[q] - c.ox, ys[q] - c.oy, 0.9 + h(k, seed, 8) * 1.5
        m = c.shape([(x - r, y - r * 0.5), (x + r * 0.4, y - r), (x + r, y + r * 0.2), (x, y + r)]) & mask
        c.tone[m] -= dark
        c.tone[shifted(m, 0, 1) & mask & ~m] += 0.9


# ------------------------------------------------------------------------------------------------------------ 1  the lamp keeper

def keeper(near=1.0, t=0.0, seed=0, fire="teal", tones=LAV, moss=0.42):
    """
    A hooded keeper on a block, two tiles by two, a lamp held out before it in both hands. The lamp burns; and in the dark of its hood two small lights come on as
    somebody comes near (`near`, 0 to 1).
    """
    c = Canvas(72, 96, 36, 84)
    slab(c, -16, 16, 0, 16, 9, tones, 4.0, seed + 3)
    for k in range(-5, 6):                                                # signs along the block
        for d in range(3 if k % 2 == 0 else 1): c.dot(k * 2.6, -5 + d - (0 if k % 2 == 0 else -1), 0.8)
    m = c.disc(1, -15, 13, 5); c.tone[m & c.on] -= 1.3
    F = {"teal": GLOW, "fire": FLAME}[fire]
    robe = c.shape([(-10, -12), (-13.5, -20), (-14, -32), (-9, -42), (9, -42), (14, -32), (13.5, -20), (10, -12), (3, -10), (-3, -10)])
    c.form(robe, tones, mid=3.7, gain=2.6, shade=3, least=6)
    for (x0, x1, by) in ((-8, -9.5, -1.3), (-4, -4.6, -1.4), (4.5, 5.0, -1.4), (8.5, 9.8, -1.3), (-6.4, -7.4, 1.0), (6.2, 7.0, 0.9)): c.line([(x0, -27), (x1, -11)], by=by, only=robe & ~rim(robe))
    # its hood, far the largest thing about it, drawn to a point that has begun to lean
    hood = c.shape([(-3, -72), (3, -73), (8, -69), (13, -60), (15, -49), (13, -40), (7, -35), (0, -33.5), (-7, -35), (-13, -40), (-15, -49), (-12.5, -61), (-8, -68)])
    c.form(hood, tones, mid=4.1, gain=2.8, shade=4, dark=1.4, least=7)
    for pts in ([(-1, -71), (-6, -62), (-10, -50)], [(4, -70), (8, -61), (11, -50)]): c.line(pts, by=-1.1, only=hood & ~rim(hood))
    hole = c.shape([(0, -58), (6, -55), (9, -48), (7.6, -40), (3.6, -36), (-3.6, -36), (-7.6, -40), (-9, -48), (-6, -55)])
    c.lay(hole, 0.0, tones, 0, edge=None)
    lip = (cv2.dilate(hole.astype(np.uint8), np.ones((3, 3), np.uint8)) > 0) & hood & ~hole
    c.tone[lip] = np.where((c.x < 3) & (c.y < -42), 7, 4.6)[lip]
    face = c.shape([(-4.6, -45), (0, -47), (4.6, -45), (4.4, -40), (0, -36.6), (-4.4, -40)]) & hole
    c.lay(face, 1.2 + (c.y > -41) * 0.9, tones, 0, edge=None)                # a face there, lit from below by the lamp
    c.dot(0, -42, 3.2); c.dot(0, -41, 3.4); c.dot(-1, -38.6, 0.4); c.dot(0, -38.6, 0.4); c.dot(1, -38.6, 0.4)
    for s in (-1, 1):
        if near > 0.05:
            for (dx, dy, q) in ((0, 0, 4), (1, 0, 5), (0, -1, 3), (1, -1, 4)): c.dot(s * 3 + (dx if s > 0 else -dx), -44 + dy, q * near, F, True)
        else: c.dot(s * 3, -44, 0.0); c.dot(s * 4, -44, 0.0)
    # sleeves, and the lamp between its hands
    for s in (-1, 1):
        sl = c.shape(moved([(13, -37), (15.5, -29), (12, -21), (5, -19.5), (3, -24.5), (7, -28), (8, -35)], flip=s < 0))
        c.form(sl, tones, mid=4.4 if s < 0 else 3.3, gain=2.4, shade=3, least=4)
        c.lay(c.shape(moved([(3, -24.5), (6.4, -25), (6, -19.8), (3.4, -19.6)], flip=s < 0)), 1.0, tones, 0, edge=None)
    glow_ = np.sin(t * 9) * 0.3
    ring_ = c.disc(0, -27, 2.6, 2.0) & ~c.disc(0, -27, 1.3, 0.9); c.lay(ring_, 3, COPPER, 0, edge=None)
    cage = c.shape([(-4, -25), (4, -25), (5.2, -20), (4.2, -14.5), (-4.2, -14.5), (-5.2, -20)])
    c.lay(cage, 1, COPPER, 3, 1.2, edge=(0.4, 3))
    inner = c.shape([(-2.8, -23.6), (2.8, -23.6), (3.8, -20), (3, -16), (-3, -16), (-3.8, -20)])
    d = np.hypot(c.x / 3.6, (c.y + 19) / 4.4)
    c.lay(inner, 5.2 + glow_ - 2.4 * d, F, 0, edge=None, shine=True)
    for x in (-2, 2): c.lay((np.abs(c.x - x) < 0.5) & cage & (c.y > -24), 1.6, COPPER, 0, edge=None)
    c.lay((np.abs(c.y + 25) < 0.6) & (np.abs(c.x) < 4.5), 4, COPPER, 0, edge=None)
    for (a, b, rr) in ((-7, -30, 5), (0, -29, 6), (7, -30, 5)):              # its light on the cloth and the hood
        q = c.disc(a, b, rr + 2, rr) & (robe | hood) & c.on & ~hole
        q &= c.part != 0
    mossed(c, hood, share=moss, seed=seed + 1, hang=5)
    mossed(c, robe & (c.y > -36), share=moss * 0.6, seed=seed + 2, hang=3)
    for (x, y, k) in ((-14, -9, 0), (13, -8, 1)): ivy(c, x, y - 1, 8, LEAFY, seed + k, PINK if k else None)
    c.space = [(-15, 16, -20, -1, 0, 9), (-10, 11, -17, -8, 9, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 2  the weeping face

def weeping(t=0.0, seed=0, tones=LAV, pool=True, wake=0.0):
    """
    A great face in the rock, four tiles wide, its eyes shut. Out of its mouth comes the spring that fills the pool, and out of each eye a thread of it. Orange
    roots hold its brow. `wake` 1: its eyes are open and lit.
    """
    c = Canvas(120, 110, 60, 92)
    back = c.shape([(-37, -4), (-40, -24), (-36, -48), (-26, -66), (-10, -74), (8, -75), (25, -68), (36, -52), (40, -28), (37, -4), (20, 1), (-20, 1)])
    c.form(back, tones, mid=3.5, gain=2.8, shade=3, flat=0.8, least=12)
    face = c.shape([(-27, -10), (-30, -28), (-27, -46), (-16, -58), (0, -61), (16, -58), (27, -46), (30, -28), (27, -10), (16, -2), (0, 0), (-16, -2)])
    c.form(face, tones, mid=4.3, gain=2.4, shade=3, flat=0.6, least=12, edge=(1.4, 6.0))
    brow = c.shape([(-26, -41), (-22, -48), (-12, -50), (-4, -45), (0, -42), (4, -45), (12, -50), (22, -48), (26, -41), (20, -40), (11, -43), (4, -38), (0, -35), (-4, -38), (-11, -43), (-20, -40)])
    c.form(brow, tones, mid=5.0, gain=2.2, shade=4, dark=1.6, least=6)
    for s in (-1, 1):
        lid = c.shape(moved([(6, -34), (10, -39.5), (17, -40), (23, -35), (20, -30.5), (13, -29.4), (8, -31)], flip=s < 0))
        c.form(lid, tones, mid=4.5 - 0.5 * (s > 0), gain=2.4, shade=2, least=4)
        if wake > 0.3:
            e = c.shape(moved([(8, -33.5), (12, -37), (17, -37), (21.6, -34), (17, -31), (11, -31)], flip=s < 0))
            c.lay(e, 0, DARK, 0, edge=None)
            q = c.disc(s * 15, -34, 3.4, 2.7) & e
            c.lay(q, 4.6 * wake - 0.7 * np.hypot(c.x - s * 15, c.y + 34), GLOW, 0, edge=None, shine=True)
        else: c.line([(s * 7, -32.6), (s * 11, -30.6), (s * 16, -30.2), (s * 22, -33)], tone=0.6, only=lid)
        cheek = c.disc(s * 17, -21, 8.4, 6.4)
        c.form(cheek & face, tones, mid=4.9 - 0.9 * (s > 0), gain=1.8, shade=0, edge=None, least=6)
    nose_l, nose_r = c.shape([(0, -42, "c"), (-3.6, -34), (-6.6, -23), (-5.4, -19.6), (0, -18.6, "c")]), c.shape([(0, -42, "c"), (3.6, -34), (6.6, -23), (5.4, -19.6), (0, -18.6, "c")])
    c.lay(nose_l, 6.2, tones, 0, edge=None); c.lay(nose_r, 3.0, tones, 3, 1.4, edge=None)
    for s in (-1, 1): c.dot(s * 3, -20, 0.6); c.dot(s * 4, -20, 0.8)
    lips = c.shape([(-14, -11), (-7, -16.4), (0, -14.6), (7, -16.4), (14, -11), (10, -4), (0, -1.4), (-10, -4)])
    c.form(lips, tones, mid=4.8, gain=2.0, shade=2, least=5)
    mouth = c.shape([(-9.6, -10.6), (0, -12.4), (9.6, -10.6), (7, -6), (0, -4.6), (-7, -6)])
    c.lay(mouth, 0, tones, 0, edge=None)
    for pts in ([(-20, -58), (-16, -50), (-19, -42), (-13, -33)], [(30, -44), (24, -38), (28, -28), (22, -20), (25, -12)]): crack(c, pts, face | back)
    chips(c, face | back, 9, seed + 2)
    # the spring
    fall = c.shape([(-6.4, -9.4), (6.4, -9.4), (7.0, -2), (8.0, 8), (5, 12), (-5, 12), (-8.0, 8), (-7.0, -2)])
    s = np.floor((c.x * 1.0 + np.sin(c.y * 0.2) * 0.8) / 1.6)
    n = _lattice(5)[(s.astype(int) + 7) % 64, (np.floor((c.y + 400 - t * 30) / 5.0).astype(int)) % 8]          # runs through once in twenty frames of a film
    c.lay(fall, 2.6 + 2.6 * (n - 0.35) + 0.8 * (np.abs(c.x) < 2.2), WATER, 1, 1.0, edge=(1.6, 4.4), shine=False)
    for sgn in (-1, 1) if wake < 0.5 else ():                             # a thread from each eye
        for y in np.arange(-30, -3, 1.0):
            x = sgn * (15 + 1.6 * np.sin(y * 0.16) - (y + 30) * 0.10)
            k = _lattice(9)[int(np.floor(y + 400 - t * 30)) % 20, 3 + (sgn > 0)]
            c.dot(x, y, 2.4 + 2.4 * k, WATER)
            if k > 0.7: c.dot(x + 1, y, 5, tones)
    # what has grown on it
    for (pts, k) in (([(26, -73, 8), (22, -60, 7), (27, -48, 6), (24, -34, 5), (30, -22, 4), (27, -8, 2.4)], 1), ([(24, -66, 5.4), (12, -57, 5), (3, -54, 4), (-6, -57, 3), (-14, -54, 1.6)], 2), ([(26, -50, 4.4), (35, -42, 4), (37, -28, 3.4), (42, -16, 1.8)], 3), ([(23, -36, 3.6), (16, -30, 3), (13, -24, 1.4)], 4), ([(8, -56, 3.4), (7, -48, 2.6), (10, -43, 1.2)], 5)):
        bark(c, pts, BARKY, seed=k + 20, mid=3.6, gain=2.2, shade=3, dark=1.4, edge=(0.6, 2.4), grain=0.8)
    crown = c.shape([(-40, -46), (-36, -62), (-22, -78), (-2, -84), (20, -82), (34, -70), (38, -58), (28, -62), (14, -68), (0, -66), (-14, -66), (-24, -58), (-31, -50), (-36, -38)])
    leafy(c, crown, LEAFY, r=9, seed=seed + 7, mid=3.2, jag=2.6)
    curtain(c, -36, -22, -52, 17, LEAFY, seed + 3, PINK, every=4.4, cover=0, sway=np.sin(t) * 0.6)
    curtain(c, 6, 18, -66, 9, LEAFY, seed + 5, None, every=4.6, cover=0)
    fern(c, -20, -74, 0.95, FROND, seed + 2, 6, sway=np.sin(t * 1.1))
    fern(c, 14, -78, 0.8, DEEP, seed + 3, 6, sway=np.sin(t * 1.1 + 1))
    mushroom(c, -2, -78, 6.5, 6, "teal", 0.05, seed); mushroom(c, 6, -77, 4, 3, "teal", 0.1, seed + 1); mushroom(c, 32, -62, 4.4, 3, "teal", 0.1, seed + 2)
    for (x, y, b) in ((-29, -66, PINK), (-12, -76, WHITE), (22, -76, PINK)): blossom(c, x, y, b, True)
    c.space = [(-36, 37, -30, -2, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 3  the head the tree took

def old_tree(c, x, y, t=0.0, seed=0, crown=True):
    """An old tree from its foot up, eight tiles tall: a trunk with a hollow in it, two boughs, and a crown in lumps with ivy hanging out of it."""
    P = lambda pts: moved(pts, x, y + 84)
    trunk = c.shape(P([(-15, -84), (-12, -96), (-10, -112), (-12, -130), (-22, -146), (22, -146), (12, -130), (11, -112), (13, -97), (17, -84), (8, -78), (-7, -78)]))
    c.form(trunk, BARKY, mid=3.3, gain=2.8, shade=3, least=6, edge=(0.4, 2.2))
    for k in range(6):
        u = -9 + k * 3.6
        c.line(P([(u * 1.2, -82), (u * 0.9, -98), (u * 0.8 + 0.6, -114), (u * 1.1, -132)]), by=1.0 if k % 2 == 0 and k < 4 else -1.0, only=trunk & ~rim(trunk))
    hx, hy = x + 3, y - 20
    m = c.disc(hx, hy, 3.4, 4.6); c.tone[m & trunk] = 1.0; c.tone[c.disc(hx + 0.4, hy + 0.6, 2.0, 3.0) & trunk] = 0.2; c.tone[(c.disc(hx, hy, 4.6, 5.8) & ~m) & trunk & (c.x < hx)] = 5
    for (pts, k) in (([(-9, -126, 9), (-24, -138, 7), (-42, -142, 4)], 1), ([(9, -124, 9), (25, -137, 7), (44, -140, 4)], 2)): bark(c, [(a + x, b + y + 84, w) for (a, b, w) in pts], BARKY, seed=k + 60, mid=3.0, gain=2.2, shade=2)
    lumps = [(-34, -154, 15), (33, -155, 15), (-13, -167, 16), (15, -167, 16), (-50, -140, 12), (50, -141, 12), (-24, -140, 12), (24, -140, 12), (0, -150, 15), (-60, -128, 8), (61, -129, 8)]
    if not crown: return
    lumps = [(a + x + (h(k, seed, 9) - 0.5) * 5 * (seed > 0), b + y + 84 + (h(k, seed, 8) - 0.5) * 5 * (seed > 0), r) for k, (a, b, r) in enumerate(lumps)]
    mass = np.zeros((c.H, c.W), bool)
    for (a, b, r) in lumps: mass |= c.disc(a, b, r * 1.12, r * 0.98)
    leafy(c, mass, LEAFY, r=10, seed=seed + 9, mid=3.2, heart=1.8, jag=3.0, lumps=[(a + np.sin(t * 0.9 + i) * 0.5, b, r) for i, (a, b, r) in enumerate(lumps)])
    for (a, n, k) in ((-52, 26, 1), (-43, 15, 2), (-30, 9, 5), (32, 12, 6), (44, 24, 3), (54, 14, 4)): ivy(c, x + a, y - 46, n, LEAFY, k, PINK if k % 2 else None, sway=np.sin(t + k) * 1.4)


def rooted(t=0.0, seed=0, tones=LAV):
    """A head as high as three people, and a tree that has sat down on it: its roots come down over the brow and the cheeks and go on over the ground. Five tiles."""
    c = Canvas(180, 210, 90, 184)
    back = c.shape([(-34, -4), (-38, -26), (-36, -52), (-28, -70), (-12, -80), (6, -81), (24, -74), (35, -56), (38, -30), (34, -4), (16, 1), (-16, 1)])
    c.form(back, tones, mid=3.6, gain=2.8, shade=3, flat=0.8, least=12)
    face = c.shape([(-24, -8), (-27, -28), (-25, -48), (-15, -61), (0, -64), (15, -61), (25, -48), (27, -28), (24, -8), (12, -1), (0, 0), (-12, -1)])
    c.form(face, tones, mid=4.4, gain=2.4, shade=3, flat=0.6, least=12, edge=(1.6, 6.0))
    for s in (-1, 1):
        ear = c.shape(moved([(27, -50), (33, -52), (36, -42), (34, -24), (30, -16), (27, -24)], flip=s < 0))
        c.form(ear, tones, mid=4.1 - 0.7 * (s > 0), gain=2.2, shade=2, least=4)
        c.line([(s * 31, -46), (s * 32, -34), (s * 30.6, -24)], by=-1.6, only=ear)
        b = c.shape(moved([(3, -42), (8, -47.6), (17, -47), (23, -41), (17, -42.6), (9, -43), (4, -38.6)], flip=s < 0))
        c.form(b, tones, mid=5.2 - 0.7 * (s > 0), gain=2.0, shade=3, dark=1.5, least=4)
        lid = c.shape(moved([(5, -33), (9, -38.6), (16, -38.6), (20.6, -34), (17, -29.6), (10, -29)], flip=s < 0))
        c.form(lid, tones, mid=4.8 - 0.6 * (s > 0), gain=2.4, shade=2, least=4)
        c.line([(s * 6, -31.8), (s * 10, -29.8), (s * 15, -29.6), (s * 20, -32.4)], tone=0.6, only=lid)
        c.form(c.disc(s * 15, -19, 7.6, 6) & face, tones, mid=5.0 - 1.0 * (s > 0), gain=1.6, shade=0, edge=None, least=6)
    c.lay(c.shape([(0, -40, "c"), (-3.2, -32), (-6.4, -21), (-5, -17.6), (0, -16.6, "c")]), 6.3, tones, 0, edge=None)
    c.lay(c.shape([(0, -40, "c"), (3.2, -32), (6.4, -21), (5, -17.6), (0, -16.6, "c")]), 3.0, tones, 3, 1.4, edge=None)
    lips = c.shape([(-11, -9.6), (-5, -13), (0, -11.8), (5, -13), (11, -9.6), (6, -5.6), (0, -4.6), (-6, -5.6)])
    c.form(lips, tones, mid=5.0, gain=2.0, shade=2, least=4)
    c.line([(-11.4, -10.4), (-5, -9), (0, -9.6), (5, -9), (11.4, -10.4)], tone=0.6)               # it smiles a little
    chips(c, face | back, 8, seed + 4)
    crack(c, [(-18, -58), (-14, -48), (-19, -38), (-14, -26), (-20, -14)], face)
    # the tree: its foot has flowed over the head
    top = [(0, -86), (2, -100), (-2, -116), (2, -132)]
    roots_ = [([(-10, -90, 13), (-24, -76, 10), (-33, -58, 8.5), (-34, -36, 7), (-40, -18, 6), (-48, -4, 4.6), (-62, 2, 3), (-74, 1, 1.4)], 1), ([(10, -90, 13), (25, -76, 10.5), (33, -56, 9), (31, -34, 7.5), (37, -14, 6.4), (46, 0, 5), (60, 4, 3), (74, 10, 1.4)], 2),
              ([(-6, -86, 10), (-14, -70, 7.6), (-20, -54, 6), (-25, -38, 5.4), (-23, -20, 4.6), (-28, -4, 3.8), (-26, 8, 2.2)], 3), ([(6, -86, 10), (15, -70, 7.6), (24, -54, 6), (23, -36, 5), (26, -20, 4.4), (22, -4, 3.6), (28, 8, 2.0)], 4),
              ([(0, -86, 9), (3, -72, 6), (1, -58, 4.6), (4, -48, 2.4)], 5), ([(-33, -52, 5), (-28, -44, 4), (-30, -36, 2)], 6), ([(32, -46, 5), (38, -36, 4), (44, -28, 3), (52, -22, 1.4)], 7), ([(-38, -24, 4), (-46, -20, 3), (-54, -22, 1.4)], 8)]
    for (pts, k) in roots_: bark(c, pts, BARKY, seed=k + 30 + seed, mid=3.5, gain=2.3, shade=3, dark=1.4, edge=(0.5, 2.4))
    old_tree(c, 0, -84, t, seed)
    leafy(c, c.shape([(-30, -70), (-16, -82), (0, -85), (16, -83), (28, -72), (18, -72), (8, -76), (-4, -75), (-16, -72), (-24, -64)]), LEAFY, r=6, seed=seed + 3, mid=3.4, jag=2.2)
    for (x, y, q, k) in ((-26, -72, 4.6, 1), (22, -74, 5.4, 2), (-42, -6, 4, 3)): mushroom(c, x, y, q, q * 0.8, "teal", 0.06 * np.sign(x), k + seed)
    shelf(c, 12, -100, 6, 1, "cream", 3, seed)
    fern(c, -44, 4, 0.8, FROND, seed + 1, 6); broadleaf(c, 42, 6, 0.75, LEAFY, seed + 2, 7)
    c.space = [(-34, 35, -30, -2, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 4  the hand

def hand(t=0.0, seed=0, tones=LAV, lit=1.0):
    """A hand of a statue nobody has ever dug out, three tiles across, up through the ground to its wrist: one finger gone, a vine for a ring, and the temple's sign alight in its palm."""
    c = Canvas(96, 110, 48, 96)
    arm = c.shape([(-15, 2), (-15.5, -10), (-14, -22), (14, -22), (15.5, -10), (15, 2), (0, 4)])
    c.form(arm, tones, mid=3.7, gain=2.6, shade=3, least=8)
    # fingers first, the palm over their roots
    fing = [(-15, -44, -23, -73, 11.4, 0), (-5, -48, -8, -82, 12.0, 1), (5.6, -48, 7, -72, 11.6, 2), (15.4, -43, 23, -68, 10.4, 3)]
    for (x0, y0, x1, y1, w, k) in fing:
        mx, my = (x0 + x1) / 2 + (x1 - x0) * 0.16, (y0 + y1) / 2
        m = c.solid(limb_outline(*limb_line([(x0, y0 + 6, w * 1.05), (mx, my, w), (x1, y1 + 4, w * 0.92), (x1 - (x1 - x0) * 0.08, y1, w * 0.80)])))
        if k == 2:                                                       # broken off half way
            m &= c.y > -64 + (field(c.x + 20, c.x * 0 + 3, 2.6, 4) - 0.5) * 6
        c.form(m, tones, mid=4.0 - 0.25 * k, gain=2.6, shade=3, dark=1.4, least=6)
        if k == 2:
            top = m & (c.y < -58.5)
            c.lay(top, 5.8 - (specks(c.x + 50, c.y + 90, 3, 2) > 0.55) * 1.8, tones, 0, edge=None)
        else:
            for q in (0.36, 0.68):                                        # the joints
                jx, jy = x0 + (x1 - x0) * q, y0 + (y1 - y0) * q
                c.line([(jx - w * 0.42, jy + 0.6), (jx, jy + 1.6), (jx + w * 0.42, jy + 0.6)], by=-1.5, only=m)
                c.line([(jx - w * 0.36, jy + 1.8), (jx, jy + 2.8), (jx + w * 0.30, jy + 1.8)], by=0.9, only=m)
    palm = c.shape([(-20, -48), (-10, -53), (0, -54), (11, -53), (20.5, -47), (21, -34), (17, -22), (8, -18), (-8, -18), (-17, -22), (-21, -34)])
    c.form(palm, tones, mid=4.3, gain=2.4, shade=3, flat=0.7, least=10)
    c.form(c.shape([(-20, -34), (-13, -40), (-6, -34), (-6, -25), (-12, -20), (-18, -24)]), tones, mid=5.0, gain=1.6, shade=0, edge=None, least=6)
    c.form(c.shape([(8, -26), (14, -34), (20, -34), (18, -24), (12, -19)]), tones, mid=3.9, gain=1.6, shade=0, edge=None, least=6)
    for (x) in (-9.6, 0.4, 10.4): c.line([(x, -53), (x * 0.96, -48)], by=-1.6, only=palm)
    thumb = c.solid(limb_outline(*limb_line([(-15, -26, 12), (-26, -36, 11.5), (-31, -48, 10), (-30, -55, 7.6)])))
    c.form(thumb, tones, mid=4.4, gain=2.6, shade=3, dark=1.4, least=6)
    c.line([(-31, -44), (-27, -42), (-24, -43)], by=-1.5, only=thumb)
    # the sign in its palm: a ring and four leaves, cut deep, and light in the cut
    a, b = c.x - 1, c.y + 35
    d = np.hypot(a, b * 1.06)
    lo, hi = np.minimum(np.abs(a), np.abs(b)), np.maximum(np.abs(a), np.abs(b))
    sign = (((d > 8.2) & (d < 9.8)) | ((hi < 6.6) & (lo < 2.4 - np.abs(hi - 3.6) * 0.66))) & palm
    c.lay(shifted(sign, 1, 1) & palm & ~sign, 6.4, tones, 0, edge=None)
    if lit > 0.2: c.lay(sign, 1.6 + 2.6 * lit + 0.5 * np.sin(t * 2 + d * 0.5), GLOW, 0, edge=None, shine=True)
    else: c.lay(sign, 1.0, tones, 0, edge=None)
    band = c.shape([(-15.6, -15), (0, -12), (15.6, -15), (15.4, -8), (0, -5), (-15.4, -8)])
    c.form(band, tones, mid=4.9, gain=2.2, shade=2, least=5)
    for k in range(-3, 4): c.dot(k * 4, -10 + 0.05 * k * k * -4, 1.0); c.dot(k * 4, -9 - 0.05 * k * k * 4, 1.0)
    crack(c, [(16, -46), (12, -40), (15, -32), (10, -26)], palm)
    chips(c, palm | arm, 6, seed + 1)
    # leaves on it: a vine round it, moss on its fingertips, green at its foot
    for (pts, k) in (([(-14, -86), (-9, -90), (-3, -86), (-1, -78), (-4, -71), (-6, -78), (-10, -75), (-13, -80)], 1), ([(-36, -50), (-31, -60), (-25, -54), (-25, -47), (-29, -50), (-33, -44)], 2), ([(17, -69), (23, -75), (29, -69), (29, -62), (25, -65), (21, -60)], 3)):
        leafy(c, c.shape(pts), LEAFY, r=5, seed=k + 60, mid=3.5, jag=2.0, shade=2)
    for (x, y, n, k) in ((-3, -72, 9, 1), (-34, -46, 8, 2), (27, -62, 7, 3)): ivy(c, x, y, n, LEAFY, k, None, sway=np.sin(t + k))
    vine = [(-13, 0), (-18, -12), (-6, -17), (10, -15), (19, -24), (12, -40), (20, -52), (16, -60)]
    bark(c, [(x, y, w) for (x, y), w in zip(vine, (4, 3.8, 3.4, 3.2, 3, 2.6, 2.2, 1.2))], BARKY, seed=7, mid=3.6, gain=2, shade=2, dark=1.2, edge=(0.8, 2.4), grain=0.4)
    for k, (x, y) in enumerate(((-17, -14), (-1, -17), (15, -19), (15, -34), (18, -46), (15, -58))):
        sprout(c, x, y - 1, LEAFY)
        if k in (1, 3, 5): blossom(c, x + 4, y - 3, PINK, True)
    leafy(c, c.shape([(-22, 2), (-19, -5), (-9, -4), (0, -1), (9, -4), (19, -6), (23, 2), (10, 6), (-10, 6)]), LEAFY, r=5, seed=seed + 11, mid=3.4, jag=2.0)
    fern(c, -22, 5, 0.75, FROND, seed + 1, 6, sway=np.sin(t)); shrooms(c, 23, 5, "teal", seed + 1, 3, 4.6)
    fall = c.shape([(24, -1), (28, -6), (38, -5), (41, 0), (37, 5), (27, 5)]); c.form(fall, tones, mid=4.0, gain=2.4, shade=2, least=4); c.line([(32, -5), (31, 0), (32, 4)], by=-1.4, only=fall)
    c.space = [(-15, 16, -14, 0, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 5  the sleeper

def sleeper(t=0.0, seed=0, tones=LAV):
    """A giant asleep where it sat down: its arms round its knees, its head on its arms, a blanket of moss over its back that has been growing for a thousand years. Five tiles."""
    c = Canvas(130, 116, 65, 100)
    back = c.shape([(-38, -6), (-43, -26), (-40, -50), (-28, -70), (-8, -80), (12, -80), (30, -69), (41, -48), (43, -24), (38, -6), (20, -1), (-20, -1)])
    c.form(back, tones, mid=3.2, gain=2.8, shade=3, least=14)
    for s in (-1, 1):                                                     # shins and feet before it
        leg = c.shape(moved([(8, -36), (18, -42), (29, -36), (31, -20), (28, -4), (12, -3), (8, -16)], flip=s < 0))
        c.form(leg, tones, mid=4.0 - 0.6 * (s > 0), gain=2.6, shade=3, dark=1.4, least=8)
        foot = c.shape(moved([(8, -9), (18, -11), (30, -8), (34, -1), (27, 4), (12, 4), (7, 0)], flip=s < 0))
        c.form(foot, tones, mid=4.3 - 0.6 * (s > 0), gain=2.4, shade=3, least=6)
        for k in range(3): c.line([(s * (14 + k * 6), 4), (s * (14.6 + k * 6), 0)], by=-1.6, only=foot)
    for s in (-1, 1):
        arm = c.solid(limb_outline(*limb_line([(s * 37, -52, 17), (s * 39, -34, 16.5), (s * 26, -24, 15), (s * 6, -23, 13)])))
        c.form(arm, tones, mid=4.2 - 0.6 * (s > 0), gain=2.7, shade=4, dark=1.5, least=8)
    fore = c.solid(limb_outline(*limb_line([(-24, -26, 14.5), (-4, -26, 14), (18, -23, 12.5)])))
    c.form(fore, tones, mid=4.4, gain=2.6, shade=3, dark=1.4, least=8)
    for k in range(4): c.line([(13 + k * 0, -27.6 + k * 2.6), (22, -27.0 + k * 2.6)], by=-1.5, only=fore)
    # its head, laid on its arms and turned a little
    head = c.shape([(-20, -38), (-22, -50), (-16, -62), (-3, -68), (11, -66), (20, -57), (22, -45), (17, -34), (6, -28), (-10, -29)])
    c.form(head, tones, mid=4.5, gain=2.6, shade=5, dark=1.6, least=10)
    face = c.shape([(-15, -40), (-14, -52), (-2, -55), (12, -53), (17, -44), (13, -34), (4, -29.6), (-9, -31)])
    c.form(face, tones, mid=5.0, gain=1.8, shade=0, flat=0.5, edge=(3.0, 6.6), least=8)
    for (x, w) in ((-7, 5), (9, 4.4)):
        c.form(c.disc(x, -44, w + 0.6, 3.8), tones, mid=5.2, gain=2.0, shade=1, edge=None, least=3)
        c.line([(x - w, -43.4), (x, -41), (x + w, -43.4)], tone=0.8, only=head)
        c.line([(x - w - 0.6, -48.6), (x, -50.6), (x + w + 0.6, -48.4)], by=-1.6, only=head)
    c.lay(c.shape([(1, -47, "c"), (-2, -40), (-1.4, -37.4), (1, -36.6, "c")]), 6.6, tones, 0, edge=None); c.lay(c.shape([(1, -47, "c"), (4.4, -40), (4, -37.4), (1, -36.6, "c")]), 3.6, tones, 1, edge=None)
    c.line([(-4, -33.4), (1, -32.2), (6, -33.6)], tone=0.8, only=head)
    ear = c.shape([(20, -52), (25, -50), (25, -42), (20.5, -40)]); c.form(ear, tones, mid=3.8, gain=2, shade=1, least=3)
    chips(c, back, 5, seed + 1); crack(c, [(-34, -46), (-37, -38), (-33, -30)], c.on)
    # the blanket
    leafy(c, c.shape([(-44, -34), (-43, -54), (-30, -75), (-8, -86), (14, -86), (33, -74), (44, -50), (45, -32), (38, -38), (30, -52), (22, -62), (8, -70), (-8, -70), (-22, -60), (-31, -46), (-38, -34)]), LEAFY, r=10, seed=seed + 5, mid=3.1, jag=2.8)
    leafy(c, c.shape([(-18, -58), (-9, -69), (4, -72), (16, -66), (22, -55), (12, -60), (2, -62), (-8, -60)]), LEAFY, r=6, seed=seed + 6, mid=3.5, jag=2.4)
    for (x, y, b) in ((-14, -64, PINK), (0, -69, WHITE), (12, -64, VIOLET), (-34, -60, PINK), (36, -58, WHITE), (24, -76, PINK)): blossom(c, x, y, b, True)
    fern(c, -28, -74, 0.9, FROND, 3, 6, sway=np.sin(t)); fern(c, 30, -72, 0.8, FROND, 4, 6, sway=np.sin(t + 1))
    for (x, y, q, k) in ((-10, -84, 7, 1), (2, -86, 5, 2), (18, -83, 8, 3), (40, -52, 5, 4), (-42, -48, 5, 5)): mushroom(c, x, y, q, q * 0.8, "teal", 0.05 * np.sign(x), k + seed)
    for (x, y, n, k) in ((-40, -34, 14, 1), (-34, -40, 9, 2), (40, -34, 13, 3), (34, -42, 9, 4)): ivy(c, x, y, n, LEAFY, k, PINK if k % 2 else None, sway=np.sin(t + k))
    cushion(c, -26, 6, 18, 7, LEAFY, 3, WHITE); cushion(c, 30, 7, 16, 6, LEAFY, 5, PINK); shrooms(c, -42, 2, "teal", 5, 3, 4.6); broadleaf(c, 46, 6, 0.8, LEAFY, 3, 7)
    c.space = [(-38, 39, -28, -2, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 6  the gate, and those who sit along the way to it

def toadling(near=1.0, t=0.0, seed=0, tones=LAV):
    """One tile: a small stone toad on a slab, a cap grown on its back. Its eyes come alight as somebody passes, and go out again behind them."""
    c = Canvas(44, 52, 22, 44)
    slab(c, -8, 8, 0, 9, 4, tones, 3.6, seed)
    c.tone[c.disc(1, -5, 9, 3) & c.on] -= 1.4
    body = c.shape([(-9, -5), (-10.4, -12), (-8, -19), (0, -22), (8, -19), (10.4, -12), (9, -5), (0, -4)])
    c.form(body, tones, mid=3.7, gain=2.8, shade=2, least=5)
    mushroom(c, 0.5, -20, 4.6, 5, "teal", 0.08, seed + 1)
    for s in (-1, 1):
        leg = c.shape(moved([(5, -11), (9, -11), (10.6, -6), (10, -3), (4.6, -3), (5, -7)], flip=s < 0))
        c.form(leg, tones, mid=4.2 - 0.6 * (s > 0), gain=2.2, shade=1, least=3)
        for k in range(3): c.dot(s * (5 + k * 2.2), -3, 5.6 - 0.8 * (s > 0)); c.dot(s * (6 + k * 2.2), -3, 1.6)
    belly = c.shape([(-5, -9), (5, -9), (4.4, -4), (-4.4, -4)]); c.form(belly, tones, mid=3.0, gain=1.6, shade=0, edge=None, least=3)
    head = c.shape([(-9, -10), (-9.6, -14), (-6, -17.6), (6, -17.6), (9.6, -14), (9, -10), (4, -7.4), (-4, -7.4)])
    c.form(head, tones, mid=4.7, gain=2.4, shade=2, least=4)
    c.line([(-9, -12), (-5, -9.6), (0, -9), (5, -9.6), (9, -12)], tone=0.8)
    c.dot(-1, -13, 1.4); c.dot(1, -13, 1.4)
    for s in (-1, 1):
        c.form(c.disc(s * 6, -18.4, 4.2, 4.0), tones, mid=5.0 - 0.6 * (s > 0), gain=2.4, shade=1, least=2)
        c.lay(c.disc(s * 6, -18, 2.5, 2.3), 0, DARK, 0, edge=None)
        if near > 0.05:
            for (dx, dy, q) in ((0, 0, 4), (-1, 0, 5), (0, -1, 4), (-1, -1, 5), (1, 0, 3), (0, 1, 3)): c.dot(s * 6 + dx, -18 + dy, q * near, GLOW, True)
    for (x, y, w) in ((-9, -13, 7), (6, -21, 8)): cushion(c, x, y + 1, w, 4, LEAFY, seed + int(x) + 20)
    c.space = [(-8, 9, -9, -1, 0, 14)]
    return c.done()


def gate(t=0.0, seed=0, tones=LAV, fire="teal", awake=1.0):
    """
    The way in: the great toad of the temple, cut out of the rock, eight tiles across, its mouth the door. Fires burn deep in its eyes, its teeth hang over whoever
    goes in, and its tongue is laid out to them as a path.
    """
    c = Canvas(200, 190, 100, 156)
    F = {"teal": GLOW, "fire": FLAME}[fire]
    mass = c.shape(mirrored([(0, -104), (22, -103), (42, -96), (56, -80), (64, -56), (67, -28), (65, 0), (30, 3), (0, 3)]))
    c.form(mass, tones, mid=3.6, gain=2.8, shade=4, flat=0.7, least=16)
    for s in (-1, 1):                                                     # courses of stone show at its sides, where the wall begins
        for (y, x0, x1) in ((-14, 52, 66), (-28, 54, 67), (-42, 56, 66)): c.line([(s * x0, y + 2), (s * x1, y)], by=-1.3, only=mass)
    # its lips and the dark between them
    jaw = c.shape(mirrored([(0, -50), (22, -51), (44, -44), (56, -28), (57, -8), (54, 3), (38, 4), (0, 4)]))
    c.form(jaw, tones, mid=4.6, gain=2.4, shade=4, dark=1.5, flat=0.6, least=12)
    mouth = c.shape(mirrored([(0, -39), (20, -39.6), (36, -34), (43, -22), (43, 4), (0, 4)]))
    deep = 0.0 + np.clip((c.y + 16) / 20, 0, 1) * 1.6
    c.lay(mouth, np.floor(deep + 0.4), tones, 0, edge=None)
    lipm = (cv2.dilate(mouth.astype(np.uint8), np.ones((3, 3), np.uint8), iterations=2) > 0) & ~mouth & jaw
    c.tone[lipm & (c.y < -20)] = 2.0
    c.tone[(cv2.dilate(mouth.astype(np.uint8), np.ones((3, 3), np.uint8), iterations=3) > 0) & ~mouth & ~lipm & jaw & (c.y < -10)] = 6.6
    for k in range(-4, 5):                                                # its teeth, longest at the corners
        x = k * 8.6
        top_ = -38.5 + 0.0042 * x * x * 1.0
        n = 8.5 + abs(k) * 1.9 - (4 if k in (1, -2) else 0)
        q = c.shape([(x - 3.6, top_ - 2, "c"), (x + 3.6, top_ - 2, "c"), (x + 3.0, top_ + n * 0.7), (x + 0.4, top_ + n), (x - 2.8, top_ + n * 0.7)]) & (mouth | lipm)
        c.form(q, tones, mid=5.4 - 0.5 * (k > 0), gain=2.2, shade=3, dark=1.0, least=3, edge=(1.4, 6.6))
    for s in (-1, 1):
        for (x, n) in ((37, 11), (29, 7)):
            q = c.shape(moved([(x - 3.6, 4, "c"), (x + 3.4, 4, "c"), (x + 3, 4 - n * 0.6), (x, 4 - n), (x - 3, 4 - n * 0.6)], flip=s < 0))
            c.form(q, tones, mid=5.0 - 0.6 * (s > 0), gain=2.2, shade=2, least=3, edge=(1.4, 6.6))
    # its tongue: a path of one worn stone, out of the dark into the light
    tongue = c.shape(mirrored([(0, -13), (11, -12), (15, -4), (17, 8), (18, 20), (13, 28), (0, 31)]))
    c.form(tongue, tones, mid=4.5, gain=1.5, shade=3, flat=0.5, least=10, edge=(1.0, 6.4))
    c.tone[tongue & (c.y < -2)] -= np.clip((-2 - c.y) / 4.2, 0, 3)[tongue & (c.y < -2)]
    c.line([(0, -8), (0.6, 6), (0, 26)], by=-1.6, only=tongue & ~rim(tongue)); c.line([(1, -6), (1.6, 6), (1, 26)], by=0.9, only=tongue & ~rim(tongue))
    for (y, w) in ((4, 14), (13, 15), (21, 14)): c.line([(-w, y - 1), (0, y + 1), (w, y - 1)], by=-1.1, only=tongue & ~rim(tongue))
    # its snout
    c.lay(c.shape([(0, -78, "c"), (-15, -66), (-21, -54), (0, -51.5, "c")]), 6.0, tones, 0, edge=None); c.lay(c.shape([(0, -78, "c"), (15, -66), (21, -54), (0, -51.5, "c")]), 3.8, tones, 0, edge=None)
    for s in (-1, 1):
        q = c.shape(moved([(5, -58), (9, -60.6), (12, -58), (9, -56.4)], flip=s < 0)); c.lay(q, 0.4, tones, 0, edge=None)
        c.tone[shifted(q, 0, 1) & c.on & ~q] = 6.6
    # three leaves over its brow, and the lock
    for s in (-1, 1):
        q = c.shape(moved([(6, -92), (11, -114), (26, -126), (27, -108), (20, -92)], flip=s < 0))
        c.form(q, tones, mid=4.4 - 0.8 * (s > 0), gain=2.2, flat=0.7, shade=3, least=5); c.line([(s * 24, -120), (s * 14, -94)], by=-1.6, only=q)
    q = c.shape(mirrored([(0, -136), (9, -120), (11, -103), (0, -92)])); c.form(q, tones, mid=5.0, gain=2.2, flat=0.7, shade=4, least=6); c.line([(0, -130), (0, -98)], by=-1.7, only=q)
    c.lay(c.shape(mirrored([(0, -104, "c"), (12, -89, "c"), (0, -73, "c")])), 1.4, tones, 2, edge=None)
    gem = c.shape(mirrored([(0, -99.5, "c"), (8, -89, "c"), (0, -78, "c")]))
    pulse = 0.35 * np.sin(t * 2.0)
    c.lay(gem, np.where(c.x < 0, 4.2, 2.6) + np.where(c.y < -89, 0.6, -0.6) + pulse - 3 * (1 - awake), GLOW, 0, edge=None, shine=awake > 0.4)
    # its eyes: rings within rings, and a fire in the bottom of each
    for s in (-1, 1):
        x, y = s * 37, -80
        c.form(c.disc(x, y, 22, 20.5), tones, mid=4.7 - 0.4 * (s > 0), gain=2.7, shade=5, dark=1.6, least=9)
        c.lay(c.disc(x, y, 16.4, 15.2), 1.8, tones, 0, edge=None)
        c.form(c.disc(x, y, 15.4, 14.2), tones, mid=4.1 - 0.4 * (s > 0), gain=2.0, shade=0, edge=None, least=7)
        for k in range(16):
            a = (k + 0.5) / 16 * 2 * np.pi
            for d in (0, 1): c.dot(x + np.cos(a) * (18.6 + d), y + np.sin(a) * (17.4 + d), 1.6)
        hole = c.disc(x + 0.4, y + 0.8, 12, 10.8)
        c.lay(hole, 0, DARK, 0, edge=None)
        c.tone[(c.disc(x + 0.4, y + 1.8, 12.6, 11.4) & ~hole & (c.y > y + 4))] = 6.8
        if awake > 0.1:
            fl = np.zeros_like(hole)
            for k, (dx, w, n) in enumerate(((-5, 5.4, 8), (4.6, 5.2, 9), (0, 7.4, 14))):
                w2 = np.sin(t * 7 + k * 2.1 + s) * 1.4
                q = c.shape([(x + dx - w / 2, y + 9), (x + dx - w * 0.55, y + 9 - n * 0.4), (x + dx + w2, y + 9.5 - n * awake, "c"), (x + dx + w * 0.55, y + 9 - n * 0.4), (x + dx + w / 2, y + 9)]) & hole
                d = np.clip((y + 9 - c.y) / n, 0, 1)
                c.lay(q, 5.2 - 3.4 * d - (np.abs(c.x - x - dx) / w) * 2.0, F, 0, edge=None, shine=True)
                fl |= q
        for k, n in enumerate((4, 7, 10)):                                # cuts down its cheeks that shine
            for d in range(n):
                X, Y = s * (62 - k * 5.4), -56 + k * 1.6 + d - n * 0.4
                c.dot(X, Y, 3.6 + pulse if awake > 0.4 else 1.2, GLOW if awake > 0.4 else tones, awake > 0.4); c.dot(X + 1, Y, 6.8, tones)
    for pts in ([(-18, -98), (-12, -88), (-17, -78), (-10, -68), (-14, -58)], [(48, -52), (53, -42), (48, -32), (54, -22), (50, -8)], [(-60, -40), (-54, -32), (-59, -22), (-54, -12)]): crack(c, pts, mass | jaw)
    chips(c, mass | jaw, 16, seed + 3)
    # and all that has grown over it
    for (pts, k) in (([(62, -84, 11), (58, -66, 9), (62, -48, 8), (58, -30, 7), (64, -12, 6), (62, 4, 4.4), (70, 14, 2)], 1), ([(56, -92, 8), (45, -103, 6.5), (30, -106, 5), (16, -103, 3.6), (4, -106, 1.6)], 2), ([(60, -56, 6), (50, -48, 5), (46, -36, 3.6), (50, -26, 1.6)], 3), ([(-64, -58, 8), (-60, -40, 6.6), (-65, -24, 5.6), (-61, -8, 4.6), (-68, 8, 3), (-66, 16, 1.6)], 4), ([(61, -30, 5), (70, -22, 4), (74, -8, 3), (82, 2, 1.6)], 5), ([(-62, -34, 4.6), (-72, -26, 3.6), (-76, -12, 2.6), (-84, -4, 1.4)], 6)):
        bark(c, pts, BARKY, seed=k + 70, mid=3.6, gain=2.3, shade=3, dark=1.4, edge=(0.5, 2.4))
    for (pts, k, q) in (([(-70, -44), (-66, -66), (-58, -86), (-44, -100), (-26, -108), (-18, -104), (-26, -98), (-44, -97), (-56, -84), (-61, -66), (-64, -50)], 1, 7), ([(70, -50), (67, -70), (58, -90), (42, -103), (26, -108), (22, -102), (40, -98), (56, -84), (62, -66)], 2, 7)):
        leafy(c, c.shape(pts), LEAFY, r=q, seed=seed + k + 20, mid=3.3, jag=2.6)
    curtain(c, -66, -52, -56, 30, LEAFY, seed + 1, PINK, every=4.6, cover=0, sway=np.sin(t) * 1.0)
    curtain(c, 58, 69, -62, 26, LEAFY, seed + 4, PINK, every=4.6, cover=0, sway=np.sin(t + 1) * 1.0)
    curtain(c, -24, -6, -47, 10, LEAFY, seed + 6, None, every=5.0, cover=0)
    for (x, y, q, k, tones_) in ((-46, -98, 1.0, 1, FROND), (46, -100, 1.0, 2, FROND), (-14, -104, 0.8, 3, DEEP), (18, -104, 0.8, 4, DEEP), (-66, -64, 0.8, 5, FROND)): fern(c, x, y, q, tones_, k, 6, sway=np.sin(t * 1.1 + k))
    for (x, y, q, k) in ((-32, -104, 7, 1), (-24, -103, 4.4, 2), (34, -104, 8, 3), (62, -80, 5.6, 4), (-64, -76, 5.4, 5)): mushroom(c, x, y, q, q * 0.8, "teal", 0.05 * np.sign(x), k)
    for (x, y, b) in ((-54, -90, PINK), (-38, -101, WHITE), (52, -92, PINK), (40, -100, VIOLET), (-64, -58, PINK), (66, -58, WHITE)): blossom(c, x, y, b, True)
    c.space = [(-64, 65, -40, 0, 0, 30)]
    return c.done()


# ------------------------------------------------------------------------------------------------------------ 7  the altar, and what burns and stands before it

def altar(p=None, t=0.0, seed=0, tones=LAV, moss=True):
    """
    Seven tiles by two and a half: two steps, and at the back of them the first stone face, the one her mask was copied from. Its eyes and its lock are dark until
    she wakes (`p`, a Pose of the bosses': its eyes say what these do).
    """
    p = p or Pose(eyes="off")
    c = Canvas(150, 150, 75, 132)
    back = c.shape(mirrored([(0, -112), (30, -110), (48, -98), (54, -76), (55, -44), (52, -22), (0, -20)]))
    c.form(back, tones, mid=2.9, gain=2.4, shade=3, flat=0.6, least=14)
    for (x0, y0, x1, y1) in ((-53, -46, -40, -48), (-55, -66, -44, -68), (42, -50, 54, -48), (44, -72, 54, -70)): c.line([(x0, y0), (x1, y1)], by=-1.3, only=back)
    slab(c, -56, 56, 0, 34, 7, tones, 2.5, seed + 1, joints=4)
    slab(c, -44, 44, -10, 22, 7, tones, 2.9, seed + 2, joints=3)
    toad_mask(c, 0, -14, p, tones)
    for k in range(-5, 6):                                                 # signs along the lower step
        x = k * 9.6
        for d in range(4 if k % 2 == 0 else 2): c.dot(x, -5 + d * 0.9, 1.0)
        if k % 2: c.dot(x - 1, -3, 1.0); c.dot(x + 1, -3, 1.0)
    crack(c, [(-30, -17), (-27, -12), (-31, -7), (-28, -1)], c.on); crack(c, [(36, -30), (33, -24), (37, -17)], c.on)
    chips(c, back, 8, seed + 3)
    if moss:
        for (pts, k, q) in (([(-57, -60), (-55, -84), (-44, -102), (-26, -113), (-10, -116), (-14, -108), (-30, -103), (-42, -92), (-48, -76), (-50, -60)], 1, 8), ([(57, -66), (56, -86), (46, -102), (30, -112), (12, -116), (16, -108), (32, -102), (43, -91), (49, -78), (51, -64)], 2, 8)):
            leafy(c, c.shape(pts), LEAFY, r=q, seed=seed + k + 20, mid=3.2, jag=2.6)
        curtain(c, -55, -45, -62, 26, LEAFY, seed + 1, PINK, every=4.4, cover=0, sway=np.sin(t) * 0.8)
        curtain(c, 46, 55, -68, 32, LEAFY, seed + 4, PINK, every=4.4, cover=0, sway=np.sin(t + 1) * 0.8)
        for (x, y, q, k, r_) in ((-36, -102, 0.95, 1, FROND), (35, -103, 0.95, 2, FROND), (-12, -112, 0.75, 3, DEEP), (14, -112, 0.75, 4, DEEP)): fern(c, x, y, q, r_, k, 6, sway=np.sin(t * 1.1 + k))
        for (x, y, q, k) in ((-24, -108, 6.4, 1), (-17, -107, 4.0, 2), (25, -108, 7.2, 3), (51, -88, 5, 4), (-52, -84, 4.6, 5)): mushroom(c, x, y, q, q * 0.8, "teal", 0.05 * np.sign(x), k)
        for (x, y, b) in ((-45, -96, PINK), (-30, -106, WHITE), (42, -98, PINK), (32, -106, VIOLET)): blossom(c, x, y, b, True)
        for (x, y, w, k) in ((-50, -2, 14, 1), (-24, -12, 12, 2), (44, -14, 14, 3), (30, 0, 12, 4)): cushion(c, x, y, w, 5, LEAFY, seed + k, [WHITE, PINK][k % 2])
        shrooms(c, 52, 1, "teal", seed + 2, 3, 4.4); clover(c, -40, -20, 16, 7, LEAFY, seed + 3, 10, WHITE)
    c.space = [(-56, 57, -30, -1, 0, 7), (-44, 45, -28, -16, 7, 90)]
    return c.done()


def dish(t=0.0, seed=0, tones=LAV, lit=1.0):
    """The broad dish before the altar, two tiles across: a lily floats in it on water that has a light in it. Here an offering is laid to call her again."""
    c = Canvas(60, 56, 30, 44)
    foot = c.shape([(-8, -10), (8, -10), (7, -5), (11, -1), (6, 1.6), (-6, 1.6), (-11, -1), (-7, -5)]); c.form(foot, tones, mid=3.6, gain=2.4, shade=2, least=4)
    body = c.shape([(-17, -20), (17, -20), (13.4, -12), (6, -7), (-6, -7), (-13.4, -12)]); c.form(body, tones, mid=3.7, gain=2.6, shade=3, least=6)
    for k in range(-4, 5):
        x = k * 3.2
        for d in range(3 if k % 2 == 0 else 1): c.dot(x, -14.5 + d + 0.02 * -x * x, 1.0)
    rim_ = c.disc(0, -21, 18, 9.6); c.lay(rim_, 5.4 - 1.3 * c.x / 18 - 0.8 * (c.y + 21) / 9, tones, 2, 1.0, edge=(2.4, 7))
    water = c.disc(0, -20.6, 14.4, 7.2)
    d = np.hypot(c.x / 14.4, (c.y + 20.6) / 7.2)
    n = field(c.x + t * 5, c.y * 1.8 + 20, 4.2, seed + 3)
    c.lay(water, tidy(np.clip(1.2 + 2.6 * lit * (1 - d) + 1.6 * (n - 0.45), 0, 5), water, 2), GLOW, 0, edge=(0.4, 1.0), shine=lit > 0.3)
    c.tone[water & (c.y < -26)] = 0.6
    pads(c, 2, -20, seed + 1, 2, LEAFY, PINK, 4.6)
    leafy(c, c.shape([(-19, -20), (-16, -27), (-8, -31), (-10, -27), (-14, -23), (-15, -17), (-18, -13)]), LEAFY, r=5, seed=seed + 5, mid=3.5, jag=1.8)
    ivy(c, -16, -16, 11, LEAFY, seed + 1, PINK, sway=np.sin(t)); ivy(c, 15, -16, 8, LEAFY, seed + 2, None, sway=np.sin(t + 1))
    c.space = [(-14, 15, -18, -2, 0, 18)]
    return c.done()


def flames(c, x, y, w, high, tones, t=0.0, seed=0):
    """A small fire: three tongues, the middle one highest, each brightest at its foot."""
    for k, (dx, q, n) in enumerate(((-w * 0.30, w * 0.52, high * 0.62), (w * 0.28, w * 0.50, high * 0.70), (0, w * 0.74, high))):
        sway = np.sin(t * 8 + k * 2.1 + seed) * w * 0.12
        n = n * (1 + 0.10 * np.sin(t * 11 + k * 1.7 + seed))
        m = c.shape([(x + dx - q / 2, y), (x + dx - q * 0.56, y - n * 0.36), (x + dx - q * 0.12 + sway, y - n * 0.74), (x + dx + sway * 1.6, y - n, "c"), (x + dx + q * 0.36 + sway * 0.5, y - n * 0.56), (x + dx + q * 0.54, y - n * 0.28), (x + dx + q / 2, y)])
        d = np.clip((y - c.y) / n, 0, 1)
        c.lay(m, 5.3 - 3.4 * d - np.abs(c.x - x - dx) / q * 1.8, tones, 0, edge=None, shine=True)


def torchtoad(t=0.0, seed=0, tones=LAV, fire="fire", lit=1.0):
    """One tile: a stone toad that sits up and bears a bowl of fire on its head. Two of them are where a gate would have torches."""
    c = Canvas(48, 72, 24, 62)
    F = {"teal": GLOW, "fire": FLAME}[fire]
    slab(c, -9, 9, 0, 10, 5, tones, 3.8, seed)
    c.tone[c.disc(1, -7, 9, 3) & c.on] -= 1.3
    body = c.shape([(-8, -6), (-10.6, -13), (-8.4, -22), (-4, -26), (4, -26), (8.4, -22), (10.6, -13), (8, -6), (0, -5)]); c.form(body, tones, mid=3.7, gain=2.6, shade=2, least=5)
    belly = c.shape([(-5.6, -8), (-6.4, -14), (-3, -19), (3, -19), (6.4, -14), (5.6, -8), (0, -6.4)]); c.form(belly, tones, mid=4.9, gain=1.8, shade=0, edge=None, least=4)
    for s in (-1, 1):
        leg = c.shape(moved([(4.6, -12), (9.6, -13), (11.4, -8), (10.6, -5), (4.4, -5), (5, -8)], flip=s < 0)); c.form(leg, tones, mid=4.3 - 0.6 * (s > 0), gain=2.2, shade=2, least=3)
        for k in range(3): c.dot(s * (5 + k * 2.2), -5, 5.8 - 0.8 * (s > 0)); c.dot(s * (6 + k * 2.2), -5, 1.4)
    head = c.shape([(-10, -24), (-10.4, -28), (-7, -31.4), (7, -31.4), (10.4, -28), (10, -24), (5, -20.6), (-5, -20.6)]); c.form(head, tones, mid=4.7, gain=2.4, shade=3, least=4)
    c.line([(-10, -26), (-5, -23), (0, -22.4), (5, -23), (10, -26)], tone=0.8); c.dot(-1, -26.6, 1.4); c.dot(1, -26.6, 1.4)
    for s in (-1, 1):
        c.form(c.disc(s * 6.6, -32, 4.0, 3.8), tones, mid=5.0 - 0.6 * (s > 0), gain=2.4, shade=1, least=2)
        c.lay(c.disc(s * 6.6, -31.4, 2.4, 2.1), 0, DARK, 0, edge=None)
        if lit > 0.1:
            for (dx, dy, q) in ((0, 0, 4), (-1, 0, 5), (0, -1, 3)): c.dot(s * 6.6 + dx, -31.6 + dy, q, F, True)
    neck = c.shape([(-4, -39), (4, -39), (5, -33), (-5, -33)]); c.form(neck, tones, mid=3.4, gain=2, shade=1, least=2)
    bowl_ = c.shape([(-9.6, -42), (9.6, -42), (7, -37), (0, -35.4), (-7, -37)]); c.form(bowl_, tones, mid=4.0, gain=2.4, shade=3, least=4)
    c.lay(c.disc(0, -42.4, 10, 4.2), 5.6 - 1.2 * c.x / 10, tones, 1, edge=(2.4, 7)); c.lay(c.disc(0, -42, 7.6, 2.8), 0.6, DARK, 0, edge=None)
    if lit > 0.1: flames(c, 0, -40.5, 12, 15 * lit, F, t, seed)
    mossed(c, body & (c.y > -24), share=0.4, seed=seed + 1, hang=2, r=4)
    cushion(c, -8, 0, 9, 4, LEAFY, seed + 2, WHITE); sprout(c, 9, 0, LEAFY)
    c.space = [(-9, 10, -14, -1, 0, 24)]
    return c.done()


def lone_tree(t=0.0, seed=1):
    """The old tree on ground of its own, its roots running out over it."""
    c = Canvas(170, 150, 85, 128)
    for (pts, k) in (([(-9, -2, 11), (-22, 3, 8), (-36, 4, 5.6), (-50, 9, 3), (-60, 9, 1.4)], 1), ([(10, -2, 11), (24, 2, 8), (38, 8, 5.4), (52, 8, 3), (62, 13, 1.4)], 2), ([(-4, 0, 9), (-8, 10, 6.4), (-16, 16, 4), (-22, 17, 1.6)], 3), ([(5, 0, 9), (10, 11, 6), (20, 17, 3.6), (28, 18, 1.4)], 4), ([(-30, 4, 4), (-36, 11, 2.6), (-44, 14, 1.2)], 5)):
        bark(c, pts, BARKY, seed=k + 40 + seed, mid=3.4, gain=2.3, shade=3, dark=1.4, edge=(0.5, 2.4))
    old_tree(c, 0, 0, t, seed)
    for (x, y, w, k) in ((-14, 1, 15, 1), (13, 2, 13, 2)): cushion(c, x, y, w, 6, LEAFY, seed + k, WHITE if k == 1 else None)
    shelf(c, 12, -14, 6, 1, "cream", 3, seed); shrooms(c, -26, 6, "teal", seed, 3, 4.4)
    c.space = [(-10, 11, -10, 0, 0, 40)]
    return c.done()
