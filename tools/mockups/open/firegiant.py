# The Giant of the isle of fire (milestone 31), built anew: what lies beside the lava are skulls with horns, and a sword for somebody as high as a house. This is whose they are. He stands in the lava to his ribs: stones that have cooled over a fire that has not, and for a head the very skull
# that lies about there (far/isles.py), nearly three times as large, with the fire looking out of it. Built as the far lands' things are (far/space.py, swift.py).
#
#   python3 -W ignore tools/mockups/open/firegiant.py out.png [lift of his left hand, 0 to 1] [rage, 0 to 1]

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from space import Hull, Limb, Round, Stuff, crystal, stone  # noqa: E402,F401

STUFF = dict(
    rock=Stuff("#211b2a #2f2738 #433848 #5b4c5a #77656f #988590 #bcaab0", base=.45, gain=4.9, dark=1.3, shut=1.5, vary=.9),
    fire=Stuff("#b8361c #dc5420 #f67c2a #ffa63e #ffd06a #fff2b4", base=1.2, gain=2.6, dark=.3, shut=.9, vary=.6, shines=True),
    bone=Stuff("#5e4c50 #86706a #b09a86 #d6c5a6 #f0e5cc #fffaea", base=.7, gain=4.3, dark=1.0, shut=1.3, vary=.2),
    horn=Stuff("#4a3434 #74584a #a28466 #ccb088 #e8d2aa #f8ecd0", base=.7, gain=4.2, dark=1.0, shut=1.1, vary=.2), ring=Stuff("#3c2a2c #5e463e #86694f #ae9070 #ccb48c #e6d4b0", base=.5, gain=4.0, dark=1.0, shut=1.1),
    dark=Stuff("#1c1020 #2a1626 #4a2026", base=.3, gain=.9, dark=.3, shut=.3), eye=Stuff("#f67c2a #ffb848 #ffe48e #fffbe0", base=1.0, gain=2.4, dark=0, shut=0, shines=True),
    glass=Stuff("#1f1a30 #2c2542 #43395f #625588 #8d80b8 #cfc6f2", base=.4, gain=4.3, dark=.8, shut=.8, vary=1.0),
)
BOX = (-108, 109, -126, 42)


def plates(S, c, a, n, size, seed, of="rock", front=-.35, low=-.3, flat=.55, gap=1.0, rng=None):
    """Stones that lie on a round as scales do, with the fire between them."""
    rng = rng or random.Random(seed); c, a = np.array(c, float), np.array(a, float); golden = math.pi * (3 - math.sqrt(5))
    for i in range(n):
        z = 1 - 2 * (i + .5) / n; r = math.sqrt(max(0, 1 - z * z)); t = i * golden + rng.uniform(-.15, .15); q = np.array((r * math.cos(t), r * math.sin(t), z))
        if q[1] < front or z < low: continue
        p = c + a * q * gap; big = size * rng.uniform(.82, 1.18); S.append(stone(tuple(p), big, big * .9, big * flat if abs(z) > .6 else big * .8, seed * 100 + i, 14, of=of, own=rng.random(), rough=.15))


def hand(S, at, seed, side=1, up=0.0):
    """A hand of stones. Lying, its four fingers come toward us, each of three stones, and its thumb beside them; lifted it is a fist, seen from its knuckles."""
    x, y, z = at; rng = random.Random(seed); own = lambda: .35 + .5 * rng.random(); S.append(Round((x, y, z), 12.5, 10.5, 8.5, of="fire", own=.6))
    if up < .5:
        S.append(stone((x, y + .6, z + 2.4), 14.5, 12, 8.6, seed, 15, of="rock", own=.8, rough=.12)); S.append(stone((x - side * 2, y - 6, z + 3.6), 10.5, 8.5, 7.4, seed + 1, 14, of="rock", own=.4, rough=.12))
        for j in range(4):
            d = (j - 1.5) * 7.2; f = 1 - .12 * abs(j - 1.4)
            for i, (a, b, h, r) in enumerate([(x + d, y + 11, z - .5, 4.5), (x + d * 1.08, y + 19 * f, z - 3.0, 4.1), (x + d * 1.1, y + 26 * f, z - 6.2, 3.5)]): S.append(stone((a, b, max(1.2, h)), r, r * 1.25, r, seed + 10 + 5 * j + i, 13, of="rock", own=own(), rough=.08))
        for i, (a, b, h, r) in enumerate([(x - side * 15.0, y + 3.5, z - .6, 4.7), (x - side * 18.0, y + 11, z - 3.4, 3.9)]): S.append(stone((a, b, max(1.2, h)), r, r * 1.1, r, seed + 40 + i, 13, of="rock", own=.6, rough=.08))
        return
    S.append(stone((x, y, z + 6), 17.0, 13, 12.5, seed, 15, of="rock", own=.8, rough=.10))
    for j in range(4): d = (j - 1.5) * 8.4; S.append(stone((x + d, y + 11.5, z + 8 - .9 * abs(j - 1.5) ** 2), 4.6, 5.4, 5.6, seed + 10 + j, 14, of="rock", own=own() + .2, rough=.07)); S.append(stone((x + d * .96, y + 13.5, z - 2.4 - .6 * abs(j - 1.5)), 4.3, 4.6, 5.0, seed + 20 + j, 14, of="rock", own=own() - .2, rough=.07))
    S.append(stone((x - side * 8, y + 16.5, z - 6.5), 7.8, 4.6, 4.4, seed + 40, 14, of="rock", own=.6, rough=.08))


def parts(lift=0.0, rage=0.0):
    S = []; rng = random.Random(8)
    # his ribs and his back: fire, and stones over it
    S += [Round((0, -12, 6), 37, 21, 40, of="fire", own=.5), Round((0, -18, 40), 46, 20, 20, of="fire", own=.4)]
    plates(S, (0, -12, 6), (38, 22, 40), 74, 10.4, 11, low=-.12, front=-.1, rng=rng); plates(S, (0, -18, 40), (47, 21, 20), 64, 11.6, 12, low=-.35, front=-.5, rng=rng)
    # two great slabs of his breast
    for k in (-1, 1): S.append(stone((k * 15.5, 9.5, 31), 15.5, 7.5, 11.5, 30 + k, 15, of="rock", own=.75, rough=.11)); S.append(stone((k * 12, 11.5, 13), 11.0, 5.6, 7.0, 34 + k, 14, of="rock", own=.35, rough=.11))
    for k in (-1, 1):
        up = lift if k > 0 else 0.0; sh = np.array((k * 53., -14, 44)); el = np.array((k * (70. + 11 * up), 2 + 4 * up, 27 + 13 * up)); ha = np.array((k * (60. + 27 * up), 26 - 19 * up, 9 + 66 * up))
        for a, b, r0, r1 in ((sh, el, 13, 10), (el, ha, 10, 9)): S.append(Limb(tuple(a), tuple(b), r0, r1, of="fire", own=.5))
        # the shoulder: a boulder, one on top, and black glass that has grown out of it
        S.append(stone(tuple(sh + (0, 1, 3)), 22, 18, 17, 50 + k, 17, of="rock", own=.7, rough=.12)); S.append(stone(tuple(sh + (k * 8, -4, 15)), 13, 12, 10, 54 + k, 15, of="rock", own=.95, rough=.14)); S.append(stone(tuple(sh + (-k * 12, 3, 12)), 11, 10, 8, 58 + k, 14, of="rock", own=.5, rough=.14))
        for j, (dx, dy, h, w, lean) in enumerate(((3, -6, 26, 4.6, 8), (11, -3, 19, 3.9, 20), (-5, -4, 16, 3.5, -4))): S.append(crystal((sh[0] + k * dx, sh[1] + dy, sh[2] + 12), h, w, 0.0 if k * lean > 0 else math.pi, math.radians(abs(lean)), of="glass", own=.3 + .25 * j))
        for i, f in enumerate((.42, .72, 1.0)): p = sh + (el - sh) * f; S.append(stone(tuple(p + (k * 2.5, 3.0, 2.0)), 12.5 - 1.0 * i, 11, 10 - .6 * i, 62 + i * 2 + k, 15, of="rock", own=(.3, .8, .55)[i], rough=.13))
        for i, f in enumerate((.36, .70)): p = el + (ha - el) * f; S.append(stone(tuple(p + (k * 1.0, 2.6, 2.4)), 12.5 + .8 * i, 11, 10.5, 72 + i * 2 + k, 15, of="rock", own=(.9, .45)[i], rough=.12))
        hand(S, tuple(ha + (0, 4, 1)), 200 + 60 * (k > 0), side=k, up=up)
    # the head: the skull that lies about there
    m = 2.75; X, Y, Z = 0.0, 13.0, 44.0; at = lambda x, y, z: (X + m * x, Y + m * y, Z + m * z)
    eye = lambda q, n: (n[:, 1] > .05) & (((np.abs(q[:, 0]) - .47) ** 2 / .070 + (q[:, 2] - .03 - .25 * (np.abs(q[:, 0]) - .47)) ** 2 / .062) < 1); nose = lambda q, n: (n[:, 1] > .2) & (np.abs(q[:, 0]) < .30) & (q[:, 2] < .05) & (q[:, 2] > -.38) & (np.abs(q[:, 0]) > .07)
    S += [Round(at(0, 0, 5.6), 7.0 * m, 6.2 * m, 5.8 * m, of="bone", marks=[("dark", eye)], own=.5), Round(at(0, 5.3, 2.8), 3.9 * m, 3.9 * m, 3.1 * m, of="bone", marks=[("dark", nose)], own=.6)]
    for d in (-1, 1):
        rings = lambda q, n, d=d: np.zeros(len(q), bool)
        S += [Limb(at(d * 1.5, 5.7, 7.5), at(d * 6.3, 2.9, 9.3), 1.15 * m, .95 * m, of="bone", own=.9)]                                                   # the brow over each eye
        S += [Limb(at(d * 5.2, -1, 8.6), at(d * 10.6, -1, 10.0), 2.45 * m, 2.1 * m, of="horn", own=.5), Limb(at(d * 10.6, -1, 10.0), at(d * 13.6, 0, 14.4), 2.1 * m, 1.35 * m, of="horn", own=.6), Limb(at(d * 13.6, 0, 14.4), at(d * 12.2, 1.4, 19.4), 1.35 * m, .42 * m, of="horn", own=.8)]
        for j, f in enumerate((.25, .55, .85)): a = np.array(at(d * 5.2, -1, 8.6)) * (1 - f) + np.array(at(d * 10.6, -1, 10.0)) * f; S.append(Round(tuple(a), .55 * m, 2.55 * m * (1 - .1 * f), 2.55 * m * (1 - .1 * f), of="ring", own=.3))
        S.append(Round(at(d * 3.0, 5.05, 5.35), .85 * m * (1 + .3 * rage), .6 * m, .62 * m * (1 + .5 * rage), of="eye", own=.5))
        S.append(Round(at(d * 1.25, 8.1, 2.6), .55 * m, .6 * m, .75 * m, of="fire", own=.9))
    S += [Limb(at(0, 5.0, 8.0), at(0, 8.0, 4.0), 1.9 * m, 1.75 * m, of="bone", own=.75)]                                                                       # the bone of his nose, and his cheeks
    for d in (-1, 1): S.append(Limb(at(d * 5.0, 3.6, 4.6), at(d * 3.0, 7.0, 2.2), 1.15 * m, 1.0 * m, of="bone", own=.5))
    # his jaw, hung below it, and the fire that runs out of it: a beard
    for i, (x, l, r) in enumerate(((-3.5, 4.6, 1.25), (-1.9, 7.6, 1.5), (.1, 10.4, 1.7), (2.1, 7.0, 1.5), (3.6, 4.2, 1.2))): w = .10 * abs(x) ** 1.5; S += [Limb(at(x, 7.2 - w, .6), at(x * 1.06, 8.2 - w, .2 - l * .5), r * m, r * 1.02 * m, of="fire", own=.25 + .5 * (i % 2)), Limb(at(x * 1.06, 8.2 - w, .2 - l * .5), at(x * .84, 8.4 - w, .2 - l), r * 1.02 * m, .3 * m, of="fire", own=.35 + .5 * (i % 2))]
    for i in range(6): x = (i - 2.5) * 1.32; S.append(stone(at(x, 9.0 - .16 * abs(x) ** 1.3, 1.1), .70 * m, .5 * m, .95 * m, 300 + i, 10, of="bone", own=.5 + .4 * (i % 2), rough=.05))
    return S


def blade(lean=10.0, LONG=94.0, hot=True):
    """His sword as he holds it up: the very one that stands in the lava (far/giantsword.py: its tones, its bands, its guard and its stone), whole, its point up. {(row, column): colour} from where his fist is, and which of it shines."""
    import giantsword as G
    W, H, ox, oy = 150, 170, 60, 130; yy, xx = np.mgrid[0:H, 0:W]; X, Y = xx - ox + 0.0, oy - yy + 0.0; a = math.radians(lean); c, n = math.cos(a), math.sin(a); u, v = X * c - Y * n, X * n + Y * c; rgb, on, lit = np.zeros((H, W, 3)), np.zeros((H, W), bool), np.zeros((H, W), bool)
    def put(m, colour, shines=False): rgb[m] = colour[m] if np.ndim(colour) == 3 else colour; on[m] = True; lit[m] = shines
    t = np.clip((v - 14) / LONG, 0, 1.2); w = np.where(t < .80, 11.4 - 1.6 * t, np.maximum(0.01, (1 - t) / .20 * 10.1)); q = u / w; edge = np.ones_like(u)
    for side, at, long, deep in ((-1, 62.0, 3.6, 2.6), (1, 44.0, 4.4, 3.0), (1, 78.0, 2.8, 1.8)): k = np.clip(1 - np.abs(v - at) / long, 0, 1); edge = np.where(np.sign(u) == side, np.minimum(edge, 1 - deep * k / w), edge)
    b = (np.abs(q) < edge) & (v > 12) & (t < 1); k = np.where(q < -0.76, 5.0, np.where(q < -0.52, 4.0, np.where(q < -0.445, 1.0, np.where(q < 0.445, 1.6, np.where(q < 0.53, 3.9, np.where(q < 0.77, 2.7, 1.5)))))); k = np.where((t > .80) & (np.abs(q) < .445), np.where(u < 0, 4.2, 2.2), k); k = np.where(v < 18, k - 1.4, k); put(b, G.tone(G.STEEL, k))
    stem = (np.abs(u) < 1.15) & (v > 16) & (t < .80); marks = np.zeros_like(b)
    for at, rows in G.MARKS:
        cy, cx = int(round(oy - (at + 18) * c)), int(round(ox + (at + 18) * n))
        for j, cells in enumerate(rows):
            for i_, ch in enumerate(cells):
                if ch == "o": marks[cy - len(rows) // 2 + j, cx - 4 + i_] = True
    cut = (stem | marks) & b; glow = np.zeros_like(cut)
    for d in ((0, 1), (0, -1), (1, 0), (-1, 0)): glow |= np.roll(cut, d, (0, 1))
    glow &= b & ~cut & (np.abs(q) < .445)
    if hot: put(glow, G.FIRE[0] * .40 + G.STEEL[1] * .60, True); put(cut, np.where((np.abs(u) < .62)[..., None] & stem[..., None], G.FIRE[5], G.FIRE[3]), True)
    else: put(cut, G.STEEL[0])
    bend = 9.5 + .0062 * u * u; thick = 4.9 - .055 * np.abs(u); d = v - bend; bar = (np.abs(u) < 25) & (np.abs(d) < thick); k = np.where(d > thick - 3.0, 4.6, np.where(d > thick - 4.0, 5.6, np.where(d > -thick + 1.4, 3.2, 1.6))) - .9 * np.clip((u - 6) / 18, 0, 1); put(bar, G.tone(G.GOLD, k))
    for side in (-1, 1): a_, b_ = u - side * 25.4, v - (9.5 + .0062 * 25.4 ** 2); r = np.hypot(a_, b_) / 5.0; l = (-.62 * a_ + .70 * b_) / 5.0; put(r < 1, G.tone(G.GOLD, 3.0 + 2.6 * l - (.5 if side > 0 else 0)))
    a_, b_ = u, v - 10.3; plate = np.abs(a_) / 8.6 + np.abs(b_) / 10.2 < 1; inner = np.abs(a_) / 8.6 + np.abs(b_) / 10.2 < .80; put(plate, G.tone(G.GOLD, np.where(b_ - a_ > 0, 5.0, np.where(a_ + b_ > 0, 3.6, np.where(a_ < 0, 3.2, 1.8))))); put(inner, G.tone(G.GOLD, np.where(b_ - .6 * a_ > 0, 3.0, 2.0))); r = np.hypot(a_, b_) / 4.0; l = (-.62 * a_ + .70 * b_) / 4.0; put(r < 1, G.tone(G.FIRE if hot else G.GEM, (np.where(r < .45, 5, np.where(l > -.1, 4, 3))) if hot else 1.9 + 1.9 * l), hot)
    r = 4.4; grip = (np.abs(u) < r) & (v < 5) & (v > -24); q = u / r; wound = np.mod(np.floor(Y + .5 * X + 200), 4); put(grip, G.tone(G.HIDE, np.where(q < -.40, 4.0, np.where(q < .30, 3.0, np.where(q < .70, 2.0, 1.0))) - 1.6 * (wound == 0)))
    a_, b_ = u, v + 29.0; r = np.hypot(a_, b_) / 6.8; k = 3.0 + 3.0 * (-.62 * a_ + .70 * b_) / 6.8; put(r < 1, G.tone(G.GOLD, np.where(r > .80, k + .5, k - .3))); put(np.hypot(a_, b_) < 2.9, G.tone(G.GEM, 1.8 + 2.0 * (-.62 * a_ + .70 * b_) / 2.9))
    return {(y - oy, x - ox): tuple(int(min(255, e)) for e in rgb[y, x]) for y, x in zip(*np.nonzero(on))}, {(y - oy, x - ox) for y, x in zip(*np.nonzero(on & lit))}


KEPT = {}


def picture(lift=0.0, rage=0.0, down=0, sword=False, lean=10.0, rim=True):
    """Its pixels: {(row, column): colour}, and which of them shine. What is near the lava has its light on it, and where a stone of his goes into the lava it is bright along it. down: so many rows of him are still under it; sword: he has it in his left fist."""
    key = (round(lift, 3), round(rage, 3))
    if key not in KEPT: KEPT[key] = swift.see(parts(lift, rage), STUFF, BOX)
    P = KEPT[key]; out, shine, high = {}, set(), {}; fire = [np.array(q, float) for q in STUFF["fire"].tones]; seams = {}
    for (r, c), (s, t, i, g) in P.items():
        if s != "rock" or abs(c) > 52: continue
        for d in ((0, 1), (1, 0)):
            o = P.get((r + d[0], c + d[1]))
            if o and o[0] == "rock" and o[2] != i and t <= 2 and ((i * 7 + o[2] * 7) % 10) < 4 + 3 * rage: seams[(r, c)] = 1 + (g - r < 30) + rage
    for (r, c), (s, t, i, g) in P.items():
        u = STUFF[s]; q = np.array(u.tones[t], float); z = g - r - down
        if z <= 0: continue
        if not u.shines:
            k = min(3, max(0, int((34 - z) / 9 + 1))) / 3 * (.9 if s == "rock" else .5); q = q * (1 - .10 * k) + np.array((96, 34, 6)) * k * (1 - .10 * t)
        else: shine.add((r + down, c))
        if (r, c) in seams: q = fire[int(min(4, seams[(r, c)] + .5 * ((r + c) % 3)))]; shine.add((r + down, c))
        out[(r + down, c)] = tuple(int(min(255, v)) for v in q); high[(r + down, c)] = z
    for (r, c), z in high.items():                                                  # where he goes into the lava
        if rim and z < 7 and (r + 1, c) not in out:
            for k, q in enumerate(((255, 226, 156), (252, 178, 94))):
                if (r + 1 + k, c) not in high: out[(r + 1 + k, c)] = q; shine.add((r + 1 + k, c))
    if sword and lift > .9 and not down:
        S, hot = blade(lean); at = (-70, 87); fist = {k for k in P if k[0] in range(at[0] - 16, at[0] + 22) and abs(k[1] - at[1]) < 22}
        for (r, c), q in S.items():
            k = (r + at[0], c + at[1])
            if k in fist and r > -6: continue                                       # (his fingers are before it)
            out[k] = q; shine.discard(k)
            if (r, c) in hot: shine.add(k)
    return out, shine


if __name__ == "__main__":
    import time
    from PIL import Image
    t = time.time(); W, H = BOX[1] - BOX[0] + 20, 190 + BOX[3]; im = Image.new("RGB", (2 * W, H), (214, 98, 52))
    for k, P in enumerate((picture(0.0, 0.0)[0], picture(1.0, 1.0, sword=True)[0])):
        for (r, c), q in P.items(): im.putpixel((c - BOX[0] + k * W, r + 190), q)
    im.resize((im.width * 4, im.height * 4), 0).save(sys.argv[1]); print(im.size, round(time.time() - t, 1), "s")
