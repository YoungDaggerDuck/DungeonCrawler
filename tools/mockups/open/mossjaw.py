# Mossjaw, the boss of Reedmere (milestone 31), built anew and larger: an isle in the pool with a willow, reeds and somebody's chest on it, until the chest is opened and the isle opens its eyes. He is as long as thirteen tiles, and most of that is under water. What grows on him is the marsh's own
# (far/reedmere.py, mere.py, landchests.py). Built as the far lands' things are (far/space.py, swift.py).
#
#   python3 -W ignore tools/mockups/open/mossjaw.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from oldtoad import turned  # noqa: E402
from space import Hull, Limb, Round, Stuff, stone  # noqa: E402

STUFF = dict(
    hide=Stuff("#1b2620 #2a3a29 #3e5336 #587042 #789055 #9fb275 #cdd6a0", base=.5, gain=4.7, dark=1.2, shut=1.5, vary=.6), blot=Stuff("#16211d #223124 #324630 #486039 #647e48 #889d64 #b4c088", base=.45, gain=4.5, dark=1.2, shut=1.5, vary=.6),
    plate=Stuff("#1d291f #2d3f2a #435a36 #5e7546 #7c935a #9db078 #c4cf9c", base=.55, gain=4.0, dark=1.1, shut=1.2, vary=.8), belly=Stuff("#3f3f2e #615c40 #8a8158 #b3a87a #d8cea0 #f0e8c4", base=.5, gain=4.0, dark=1.1, shut=1.3, vary=.3),
    bone=Stuff("#6e6250 #a89a7a #ddd2ae #fbf6de", base=1.0, gain=2.6, dark=.6, shut=.5), maw=Stuff("#3a1620 #6a2432 #a03e48 #d06a68", base=.6, gain=2.8, dark=.8, shut=.8), line=Stuff("#1a1c18 #262a20", base=.3, gain=.6, dark=.2, shut=.2),
    eye=Stuff("#a8661c #e09a2c #ffce54 #fff0a8", base=1.4, gain=2.0, dark=.1, shut=.1, shines=True), slit=Stuff("#1c1612 #2e241a", base=.2, gain=.5, dark=0, shut=0),
    turf=Stuff("#22401f #335a2a #4a7636 #639044 #80aa52 #9fc264 #c0da82", base=.9, gain=4.2, dark=1.0, shut=1.2, vary=.9), mud=Stuff("#2c241f #43372c #5f4e3a #7d6a4e #9c886a", base=.5, gain=3.4, dark=1.0, shut=1.2, vary=.6),
)
BOX = (-142, 142, -112, 62)
TURN = math.radians(9)                                  # he lies a little toward us


def parts(gape=0.0, look=1.0, seed=6):
    rng = random.Random(seed); S = []; spots = lambda a, b, e, lim: lambda q, n: (np.sin(q[:, 0] * 7.3 * a + b) * np.sin(q[:, 1] * 4.1 * a + 2.1 * b) + .8 * np.sin(q[:, 2] * 5.1 * a + 2.0 * q[:, 0] + e)) > lim
    # the body and the tail
    S += [Round((-16, 0, 11), 54, 29, 19, of="hide", own=.5, marks=[("blot", spots(1.0, .6, .4, .55))]), Round((-14, 8, 5), 48, 24, 10, of="belly", own=.5)]
    tail = [(-58, 1, 12, 17), (-82, 6, 10, 12.5), (-104, 7, 8, 8.6), (-122, 2, 6, 5.2), (-136, -6, 4.5, 2.0)]
    for (x, y, z, r), (x1, y1, z1, r1) in zip(tail, tail[1:]): S.append(Limb((x, y, z), (x1, y1, z1), r, r1, of="hide", own=.5))
    for i in range(15):
        f = i / 14 * (len(tail) - 1.02); k = int(f); f -= k; a, b = np.array(tail[k]), np.array(tail[k + 1]); x, y, z, r = a * (1 - f) + b * f
        for d in (-1, 1): h = r * .55 + 1.2; S.append(Limb((x, y + d * r * .42, z + r * .78), (x - 2.0, y + d * r * .52, z + r * .86 + h), max(1.3, r * .30), .5, of="plate", own=rng.random()))
    # the neck and the head: a broad skull, a long snout a little thicker at its end
    up = math.radians(23 * gape); hx, hz = 50, 15; lift = lambda x, z: (hx + (x - hx) * math.cos(up) - (z - 9) * math.sin(up) * .3, 9 + (z - 9) * math.cos(up) + (x - hx) * math.sin(up))
    S += [Round((34, 0, 13), 24, 24, 15, of="hide", own=.55, marks=[("blot", spots(.8, 1.6, 2.4, .6))]), Round((54, 1, 15), 21, 19, 12.5, of="hide", own=.65)]
    def snout(x, y, z, a, b, h, **q): X, Z = lift(x, z); return Round((X, y, Z), a, b, h, pitch=-up, **q)
    S += [snout(84, 2, 13, 36, 12.5, 7.2, of="hide", own=.6, marks=[("blot", spots(.9, .2, .9, .75))]), snout(113, 2, 14.5, 9.5, 11.5, 8.0, of="hide", own=.75), snout(112, 7, 21.4, 4.4, 3.4, 3.2, of="hide", own=.95), snout(112, -4, 21.4, 4.4, 3.4, 3.2, of="hide", own=.9), snout(114.5, 9.4, 22.2, 1.6, 1.2, 1.2, of="line")]
    S += [Round((82, 2, 3.0), 38, 11.6, 5.0, of="belly", own=.6), Round((114, 2, 3.2), 7.0, 9.6, 4.8, of="belly", own=.7), Round((50, 2, 5), 16, 17.5, 8.0, of="belly", own=.5)]
    if gape > .1: S.append(Round((82, 2, 6.0), 34, 9.5, 4.0, of="maw", own=.5))
    n = 12
    for i in range(n):                                    # his teeth, the upper over the lower
        x = 60 + i * 5.2; y = 13.2 - .0016 * (x - 84) ** 2 + (1.2 if x > 106 else 0); X, Z = lift(x, 8.6); l = (5.6, 3.8)[i % 2] * (1.25 if i in (2, 9) else 1); S.append(Limb((X, y, Z), (X + l * math.sin(up) * .5, y + 1.0, Z - l), 1.9, .55, of="bone", own=.4 + .4 * (i % 2)))
        if i < n - 1: S.append(Limb((x + 2.6, y - 1.6, 5.4), (x + 2.8, y - .6, 5.4 + (4.6, 3.2)[i % 2]), 1.5, .5, of="bone", own=.3))
    for k in (-1, 1):
        # his eyes, high on his head: shut, two knobs of moss
        S += [Round((51, 2 + k * 11.0, 26.5), 9.0, 7.0, 7.4, of="hide", own=.8), Limb((42, 2 + k * 12, 32.5), (61, 2 + k * 15.0, 30.0), 3.8, 2.6, of="plate", own=.7)]
        if look > .05: S += [Round((53.5, 2 + k * 11 + 5.4, 26.6), 4.7, 2.6, 3.3 * look, of="eye", own=.5), Round((55.0, 2 + k * 11 + 7.8, 26.4), 1.0, .8, 2.9 * look, of="slit")]
    # plates along his neck and down his sides, in rows
    for j, (y, z, big) in enumerate(((-7, 27, 3.8), (3, 28, 4.2), (13, 25.5, 3.8))):
        for i in range(4): x = 22 + 6.6 * i; S.append(stone((x, y, z - .05 * (x - 30) ** 2 * .3), big, big * .8, big * .95, 500 + 10 * j + i, 11, of="plate", own=rng.random(), rough=.08))
    for j, (v, z) in enumerate(((.60, .80), (.80, .60), (.94, .34))):
        for i in range(12): u = -.84 + 1.68 * (i + .5 * (j % 2)) / 12; k = math.sqrt(max(0, 1 - u * u)); w = (5.2, 4.7, 4.0)[j] * rng.uniform(.88, 1.1); S.append(stone((-16 + 54 * u, 29 * v * k, 11 + 19 * z * k + .6), w, 2.4, w * .78, 600 + 20 * j + i, 12, of="plate", own=rng.random(), rough=.10))
    for i in range(9): x = 62 + 5.6 * i; X, Z = lift(x, 19.8 - .004 * (x - 84) ** 2); S.append(stone((X, 2 + (3.4 if i % 2 else -2.6), Z), 3.0, 2.3, 1.9, 700 + i, 10, of="plate", own=rng.random(), rough=.08))
    # his legs: in the water nobody sees them
    for x, y, r in ((24, 24, 9.5), (-46, 24, 11.5)):
        S += [Limb((x, y - 6, 9), (x + 7, y + 9, 4.5), r, r * .62, of="hide", own=.5)]
        for j in (-1, 0, 1): S.append(Limb((x + 8, y + 9, 3.4), (x + 14 + 1.5 * j, y + 14 + 3.4 * j, 1.6), 3.4, 2.2, of="hide", own=.7))
    # the isle: clods round it, turf on them
    ix, iy, iz, ia, ib = -19, -3, 28.5, 37, 21; S += [Round((ix, iy, iz - 2.6), ia + 2, ib + 2, 7.6, of="mud", own=.4), Round((ix, iy, iz), ia - 1, ib - 1, 5.4, of="turf", own=.55)]
    for i in range(30): t = i / 30 * 2 * math.pi + rng.uniform(-.07, .07); w = rng.uniform(4.8, 7.2); S.append(stone((ix + math.cos(t) * ia, iy + math.sin(t) * ib, iz - .6 + rng.uniform(-1.0, .8)), w, w * .9, w * .72, 40 + i, 13, of="mud", over="turf", share=.60 if i % 4 else .12, own=rng.random(), rough=.13))
    for i in range(34): t = rng.uniform(-.15, math.pi + .15); x, y = ix + math.cos(t) * (ia + 2), iy + math.sin(t) * (ib + 2); l = rng.uniform(5, 13); S.append(Limb((x, y, iz - 2), (x + math.cos(t) * 3, y + math.sin(t) * 3.2, iz - 2 - l), 2.5, 1.2, of="turf", own=rng.random()))
    return S, (ix, iy, iz + 5.0)


GREEN = None


def green():
    """The marsh's own: its willow, its reeds, and the chest one finds in it."""
    global GREEN
    if GREEN is None:
        import landchests as C_
        import mere as M_
        import reedmere as R_
        flat = lambda q: {(y - q.oy, x - q.ox): tuple(int(v) for v in q.rgb[y, x]) for y in range(q.on.shape[0]) for x in range(q.on.shape[1]) if q.on[y, x]}
        GREEN = dict(willow=R_.colours(R_.willow(8, 38, 21, strands=46, low=5), R_.STUFF), cattails=flat(R_.cattails(1)), rush=flat(R_.cattails(3)), iris=flat(M_.iris(1)), grass=flat(R_.grass(1)), tuft=flat(R_.grass(0)), chest=flat(C_.chest("reed", 0.0, True)), open=flat(C_.chest("reed", 1.0, True)))
        for k, v in GREEN.items():
            if k == "willow": GREEN[k] = {a: tuple(int(c) for c in b) for a, b in v.items()}
    return GREEN


KEPT = {}


def picture(gape=0.0, look=1.0, down=0, opened=False, west=False):
    """Its pixels: {(row, column): colour}, and which of them shine. down: so many rows of him are under the water, which begins with a pale line."""
    key = (round(gape, 2), round(look, 2), west)
    if key not in KEPT: S, isle = parts(gape, look); KEPT[key] = swift.see(turned(S, TURN if not west else math.pi - TURN), STUFF, BOX), isle
    P, (ix, iy, iz) = KEPT[key]; out, shine, high = {}, set(), {}; a = TURN if not west else math.pi - TURN; c_, s_ = math.cos(a), math.sin(a)
    for (r, c), (s, t, i, g) in P.items():
        z = g - r - down
        if z <= 0: continue
        q = STUFF[s].tones[t]; out[(r + down, c)] = q; high[(r + down, c)] = z
        if STUFF[s].shines: shine.add((r + down, c))
    things = [("willow", -19, -8), ("rush", -44, -6), ("cattails", 8, -10), ("iris", -34, 9), ("grass", -12, 14), ("tuft", -50, 3), ("grass", 15, -2), ("open" if opened else "chest", 3, 7), ("iris", -24, 13), ("tuft", -12, -18)]
    at = lambda x, y: (x * c_ - y * s_, x * s_ + y * c_)
    for name, x, y in sorted(things, key=lambda q: at(q[1], q[2])[1]):
        X, Y = at(x, y); r0, c0 = round(.64 * Y - iz + .012 * (y - iy) ** 2 + .003 * (x - ix) ** 2) + down, round(X)
        if name == "willow":                              # its shade on the turf
            for r in range(-7, 9):
                for c in range(-20, 24):
                    k = (r0 + r + 2, c0 + c + 3)
                    if ((c / 21) ** 2 + (r / 7.5) ** 2) < 1 and k in out and k not in shine: out[k] = tuple(int(v * .74) for v in out[k])
        for (r, c), q in green()[name].items(): out[(r0 + r, c0 + c)] = tuple(q); high.pop((r0 + r, c0 + c), None)
    if down:
        for (r, c), z in high.items():
            if z < 8 and (r + 1, c) not in out:
                for k, q in enumerate(((168, 196, 166), (92, 120, 102))):
                    if (r + 1 + k, c) not in high: out[(r + 1 + k, c)] = q
    return out, shine


if __name__ == "__main__":
    import time
    from PIL import Image
    t = time.time(); W, H = BOX[1] - BOX[0], BOX[3] - BOX[2]; im = Image.new("RGB", (2 * W, 2 * H), (58, 78, 66))
    for k, q in enumerate((picture(), picture(1.0, opened=True), picture(0.0, 0.0, down=16), picture(.5, 1.0, down=10))):
        for (r, c), v in q[0].items():
            if 0 <= r - BOX[2] < H and 0 <= c - BOX[0] < W: im.putpixel((c - BOX[0] + k % 2 * W, r - BOX[2] + k // 2 * H), tuple(v))
    im.resize((im.width * 3, im.height * 3), 0).save(sys.argv[1]); print(im.size, round(time.time() - t, 1), "s")
