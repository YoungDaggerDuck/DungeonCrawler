# Grandfather Toad, the mini boss of Reedmere (milestone 31), built anew: he has sat so long that a whole pool has come to lie on him, with a rim of clods and the marsh's own cattails, irises and lily pads round it. Built as the far lands' things are (far/space.py, swift.py); what grows on him is the
# marsh's own (far/reedmere.py, mere.py).
#
#   python3 -W ignore tools/mockups/open/oldtoad.py out.png

import copy
import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import swift  # noqa: E402
from space import Hull, Limb, Round, Stuff, stone  # noqa: E402

STUFF = dict(
    skin=Stuff("#23281f #343b2b #4c543a #69714c #8b9163 #aeb07e #d2cf9f", base=.55, gain=4.7, dark=1.2, shut=1.5, vary=.7), wart=Stuff("#3c3f2a #59593a #7c7a4e #a19c68 #c6be87 #e6dcaa", base=.8, gain=4.0, dark=1.0, shut=1.0, vary=.8),
    blot=Stuff("#1c2820 #293829 #3d5035 #566a43 #738a56 #97a972 #c2cb94", base=.45, gain=4.5, dark=1.2, shut=1.5, vary=.7),
    belly=Stuff("#4a4634 #6c6549 #938962 #baad80 #dccf9f #f2e8c2", base=.5, gain=4.1, dark=1.1, shut=1.4, vary=.2), line=Stuff("#23201a #332c22 #463c2c", base=.3, gain=1.0, dark=.3, shut=.3),
    turf=Stuff("#22401f #335a2a #4a7636 #639044 #80aa52 #9fc264 #c0da82", base=.8, gain=4.4, dark=1.0, shut=1.2, vary=.9), mud=Stuff("#2c241f #43372c #5f4e3a #7d6a4e #9c886a", base=.5, gain=3.4, dark=1.0, shut=1.2, vary=.6),
    water=Stuff("#1d3a3a #28504e #356860 #4a8276", base=1.6, gain=.9, dark=.8, shut=.5), eye=Stuff("#8a5a1c #c88a2c #f0bc4a #ffe494", base=1.3, gain=2.0, dark=.2, shut=.2), slit=Stuff("#1c1612 #2e241a", base=.2, gain=.5, dark=0, shut=0),
    tongue=Stuff("#7e2c40 #b04a5a #dc7480 #f6a4a4", base=.7, gain=2.8, dark=.6, shut=.6),
)
BOX = (-64, 65, -112, 62)


def turned(S, yaw):
    """All of it turned about where it stands."""
    c, s = math.cos(yaw), math.sin(yaw); M = np.array([[c, -s, 0], [s, c, 0], [0, 0, 1.]]); out = []
    for p in S:
        q = copy.copy(p)
        if isinstance(p, Round): q.c = M @ p.c; q.axes = p.axes @ M.T; q.M = q.axes / q.size[:, None]
        elif isinstance(p, Limb): q.p, q.q = M @ p.p, M @ p.q; q.balls = [(M @ b, r) for b, r in p.balls]
        else: q.c = M @ p.c; q.n = p.n @ M.T
        out.append(q)
    return out


def parts(tongue=0.0, hop=0.0, seed=4):
    rng = random.Random(seed); S = []; up = 20 * hop; st = 1 + .10 * hop; Z = lambda z: z * st + up
    # the body, broad and squat, and his throat
    body = np.array((0, -12, Z(17))), np.array((36., 29., 21.)); head = np.array((0, 15, Z(17))), np.array((29., 19., 13.5))
    spots = lambda a, b, e, lim: lambda q, n: (np.sin(q[:, 0] * 5.3 * a + b) * np.sin(q[:, 1] * 4.7 * a + 2.1 * b) + .8 * np.sin(q[:, 2] * 6.1 * a + 3.0 * q[:, 0] + e)) > lim
    mouth = lambda q, n: (n[:, 1] > .1) & (np.abs(q[:, 2] + .12 - .30 * q[:, 0] ** 2) < .055) & (np.abs(q[:, 0]) < .93)
    S += [Round(*[tuple(body[0])], *body[1], of="skin", own=.5, marks=[("blot", spots(1.25, .8, .4, .62))]), Round(tuple(head[0]), *head[1], of="skin", own=.6, marks=[("blot", spots(1.1, 2.2, 1.9, .78)), ("line", mouth)]), Round((0, 17, Z(8.5)), 27, 17.5, 8.5, of="belly", own=.5), Round((0, 1, Z(7)), 31, 22, 7.5, of="belly", own=.4)]
    for k in (-1, 1):
        # eyes that look out over everything, half shut
        S += [Round((k * 17.5, 15, Z(30)), 8.4, 8.0, 7.6, of="skin", own=.8), Round((k * 18.2, 20.6, Z(29.6)), 5.4, 3.0, 4.0, of="eye", own=.5), Round((k * 18.2, 23.2, Z(29.2)), 3.4, .9, 1.2, of="slit"), Round((k * 18.0, 19.2, Z(33.4)), 7.6, 5.4, 3.6, of="skin", own=.35)]
        S.append(Limb((k * 8.5, 24.5, Z(26.5)), (k * 26, 15, Z(25.0)), 2.6, 2.0, of="skin", own=.9))                                          # the fold under each eye
        S += [Round((k * 4.2, 33.0, Z(20.5)), 1.3, .8, .9, of="line")]
        # his arms, and hands turned in
        S += [Limb((k * 29, 6, Z(15)), (k * 38, 15, max(9, Z(9))), 8.2, 6.4, of="skin", own=.4), Limb((k * 38, 15, max(9, Z(9))), (k * 32, 25, 4 + up * .9), 6.4, 4.6, of="skin", own=.6)]
        for j in (-1, 0, 1): S.append(Limb((k * 32, 25, 3.4 + up * .9), (k * 31 + 6.4 * j, 33 - 1.2 * abs(j), 1.6 + up * .8), 2.9, 2.2, of="skin", own=.75))
        # his haunches
        S += [Round((k * 33, -14, Z(14)), 14, 19, 14.5, of="skin", own=.65, yaw=-k * .25, marks=[("blot", spots(.8, .5 + k, 1.2, .55))]), Limb((k * 40, -4, 5 + up), (k * 46, 10, 3 + up * .8), 5.6, 3.8, of="skin", own=.5)]
        for j in (-1, 0, 1): S.append(Limb((k * 46, 10, 2.8 + up * .8), (k * 48 + 5 * j, 18 - abs(j), 1.4 + up * .7), 2.7, 2.0, of="skin", own=.7))
    for i in range(150):
        t = rng.uniform(0, 2 * math.pi); z = rng.uniform(.05, .8); r = math.sqrt(1 - z * z); c, a = (body, head)[i % 3 == 0]; p = c + a * np.array((r * math.cos(t), r * math.sin(t), z)) * .985
        if i % 3 == 0 and z < .25 or abs(p[0]) < 24 and p[1] > 26: continue
        w = rng.choice((1.1, 1.3, 1.6, 2.0, 2.7)); S.append(Round(tuple(p), w, w, w * .8, of="wart", own=rng.random()))
    for i in range(40):
        k = rng.choice((-1, 1)); t = rng.uniform(0, 2 * math.pi); z = rng.uniform(-.1, .85); r = math.sqrt(1 - z * z); w = rng.choice((1.1, 1.4, 1.9, 2.4)); S.append(Round((k * 33 + 14 * r * math.cos(t) * .98, -14 + 19 * r * math.sin(t) * .98, Z(14) + 14.5 * z * .98), w, w, w * .8, of="wart", own=rng.random()))
    for i in range(6): a_ = math.radians(118 + 13 * i); S.append(Round((rng.uniform(-.8, .8), -12 + 29 * math.cos(a_), Z(17) + 21 * math.sin(a_)), 2.8 - .2 * i, 2.6, 2.4 - .2 * i, of="wart", own=.9))
    # the pool on his back: a rim of clods, and turf on most of them; in it the marsh's own brown water
    px, py, pz, pa, pb = 0, -15, Z(37.5), 24., 17.5; S.append(Round((px, py, pz - 2.4), pa + 3, pb + 3, 7.0, of="mud", own=.4)); S.append(Round((px, py, pz + 2.9), pa - 1, pb - 1, 1.7, of="water", own=.5))
    for i in range(22): t = i / 22 * 2 * math.pi + rng.uniform(-.08, .08); w = rng.uniform(4.6, 6.6); S.append(stone((px + math.cos(t) * (pa + 1.2), py + math.sin(t) * (pb + 1.0), pz + 2.2 + rng.uniform(-.8, 1.2)), w, w * .9, w * .78, 40 + i, 13, of="mud", over="turf", share=.62 if i % 5 else .1, own=rng.random(), rough=.12))
    # moss that hangs from it down over his shoulders, and from his chin
    for i in range(26):
        t = rng.uniform(.15, math.pi - .15) if i % 2 else rng.uniform(0, 2 * math.pi); x, y = px + math.cos(t) * (pa + 4), py + math.sin(t) * (pb + 3); l = rng.uniform(5, 11); S.append(Limb((x, y, pz + .5), (x + math.cos(t) * 3.4, y + math.sin(t) * 3.0, pz - l), 2.5, 1.3, of="turf", own=rng.random()))
    for i in range(11): x = (i - 5) * 4.5 + rng.uniform(-.8, .8); y = 33.6 - .018 * x * x; l = 9.5 - .22 * abs(x) + rng.uniform(-1.4, 1.4); S.append(Limb((x, y - 1.2, Z(11.0) - .004 * x * x), (x * 1.03, y + .6, max(1.2, Z(11.0) - l)), 2.2, 1.1, of="turf", own=rng.random()))
    if tongue > .02: y1 = 34 + 26 * tongue; S += [Limb((0, 30, Z(14.5)), (0, 40, Z(13)), 3.4, 2.6, of="tongue", own=.6), Limb((0, 40, Z(13)), (0, y1 + 6, 4.5), 2.6, 2.3, of="tongue", own=.5), Round((0, y1 + 8, 4.6), 4.4, 3.8, 3.6, of="tongue", own=.9)]
    return S, (px, py, pz + 4.4, pa, pb), up


GREEN = None


def green():
    """The marsh's own small things."""
    global GREEN
    if GREEN is None:
        import mere as M_
        import reedmere as R_
        flat = lambda q: {(y - q.oy, x - q.ox): tuple(int(v) for v in q.rgb[y, x]) for y in range(q.on.shape[0]) for x in range(q.on.shape[1]) if q.on[y, x]}
        GREEN = dict(cattails=flat(R_.cattails(1)), rush=flat(R_.cattails(3)), iris=flat(M_.iris(1)), grass=flat(R_.grass(1)))
    return GREEN


PADS = (("..ggg..", ".gGGGg.", "gGG.GGd", ".dGGGd.", "..ddd.."), (".ggg.", "gGG.d", ".ddd."))


def picture(way=0, tongue=0.0, hop=0.0):
    """Its pixels as the game sees him when he looks a way (0 toward us, 90 to the right, 180 away, 270 to the left): {(row, column): colour}, and none of it shines."""
    S, (px, py, pz, pa, pb), up = parts(tongue, hop); a = -math.radians(way); P = swift.see(turned(S, a), STUFF, BOX); out = {k: STUFF[v[0]].tones[v[1]] for k, v in P.items()}; c, s = math.cos(a), math.sin(a)
    at = lambda u, v: (px + u * pa, py + v * pb)
    def on(u, v): x, y = at(u, v); X, Y = x * c - y * s, x * s + y * c; return round(.64 * Y - pz), round(X), Y
    wet = {k for k, v in P.items() if v[0] == "water"}; rng = random.Random(3)
    # what floats on it: two pads and a bloom, a glint or two
    for j, (u, v) in enumerate(((-.30, .18), (.34, -.30))):
        r0, c0, _ = on(u, v)
        for y, line in enumerate(PADS[j]):
            for x, ch in enumerate(line):
                k = (r0 + y - 2, c0 + x - 3)
                if ch != "." and k in wet: out[k] = {"g": (150, 196, 98), "G": (104, 156, 78), "d": (62, 104, 62)}[ch]
    r0, c0, _ = on(.10, .34)
    for y, line in enumerate((".w.", "www", "pwp")):
        for x, ch in enumerate(line):
            if ch != "." and (r0 + y - 1, c0 + x - 1) in wet: out[(r0 + y - 1, c0 + x - 1)] = (250, 246, 236) if ch == "w" else (236, 190, 200)
    for (r, q) in wet:
        if (r * 7 + q * 3) % 23 == 0 and (r, q + 1) in wet: out[(r, q)] = out[(r, q + 1)] = (126, 176, 158)
    # what stands on its rim
    things = [("cattails", -1.02, -.30), ("rush", .96, -.45), ("iris", -.80, .72), ("grass", .98, .42), ("grass", -.1, -1.06), ("grass", .5, 1.0)]
    for name, u, v in sorted(things, key=lambda q: on(q[1], q[2])[2]):
        r0, c0, _ = on(u, v)
        for (r, q), t in green()[name].items(): out[(r0 + r + 1, c0 + q)] = t
    return out, {}


if __name__ == "__main__":
    import time
    from PIL import Image
    t = time.time(); W, H = BOX[1] - BOX[0], BOX[3] - BOX[2]; im = Image.new("RGB", (4 * W, H), (112, 122, 84))
    for k, q in enumerate((picture(0), picture(90), picture(180), picture(0, tongue=1.0))):
        for (r, c), v in q[0].items():
            if 0 <= r - BOX[2] < H and 0 <= c - BOX[0] < W: im.putpixel((c - BOX[0] + k * W, r - BOX[2]), tuple(v))
    im.resize((im.width * 3, im.height * 3), 0).save(sys.argv[1]); print(im.size, round(time.time() - t, 1), "s")
