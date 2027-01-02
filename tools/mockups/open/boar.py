# The boar of the ring of stones (milestone 31; the owner, 31 December 2026: "the ring is ONE place to summon a boss ... think of a boss there!"). He has slept under the meadow so long that it grows on him, and one of the stones has stayed in his back. His bristles are of gold, as those of the boar in the old tales.
#
#   python3 -W ignore tools/mockups/open/boar.py out.png

import math
import os
import random
import sys

HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(os.path.dirname(HERE), "far"), os.path.dirname(HERE)]
import numpy as np  # noqa: E402
import ring  # noqa: E402
import swift  # noqa: E402
from space import K, Hull, Limb, Round, Stuff  # noqa: E402

STUFF = {
    **{k: ring.STUFF[k] for k in ("stone", "low", "sign", "crack")},
    "fur": Stuff("#33222a #4a3136 #654542 #835c50 #a27a62 #c09a7c", .9, 3.9, 1.1, 1.3, 1.1), "dark": Stuff("#291c26 #3b2830 #50383a #684a46", .8, 2.8, 1.0, 1.1, .9), "gold": Stuff("#7e4c20 #b87c28 #e6b03c #fcd868 #fff4b4", 1.1, 3.1, .7, .8, 1.0), "moss": Stuff("#2f5230 #46703a #649244 #8ab452 #b2d468", 1.0, 3.7, 1.0, 1.2, 1.0),
    "snout": Stuff("#5c3440 #84505a #ac7474 #cc9a90", 1.0, 2.8, .8, .9, .3), "tusk": Stuff("#8c7c6c #c0b094 #ece0c0 #fffae6", 1.0, 2.7, .7, .9, .3), "hoof": Stuff("#221a22 #342a30 #4a3e42", .8, 1.8, .7, .8, .3), "eye": Stuff("#ffb63c #fff0a8", .5, .6, .1, .1, .1, shines=True), "ink": Stuff("#1c1420 #2a1e2a", .4, .6, .2, .2, .1),
    "poppy": Stuff("#a83038 #dc4e40 #f48460", 1.0, 1.8, .5, .6, .3), "white": Stuff("#c8c0c4 #f0ece6 #ffffff", 1.0, 1.6, .5, .6, .3), "yellow": Stuff("#c88c2c #f4c444 #fff08c", 1.0, 1.6, .5, .6, .3),
}


def round_(f):
    """How thick he is, so far forward of his middle."""
    return 9.6 if f > 16 else 13.4 - .9 * abs(f - 7) ** 1.2 * .12 if f > -12 else 11.6 * math.sqrt(max(.06, 1 - ((f + 14) / 15.5) ** 2))


def boar(way="side", step=0., low=0.):
    """He, from a side, from before and from behind. low: how far his head is down, as he makes ready."""
    rng = random.Random(8); c, s = dict(side=(1, 0), front=(0, 1), back=(0, -1))[way]
    # A place on him: so far forward, so far to his left, so high.
    g = lambda f, l, z: np.array([f * c - l * s * 1.0 if way != "side" else f, f * s + l * c if way != "side" else l, z], float)
    yaw = math.atan2(s, c); S = []; R = lambda f, l, z, a, b, h, of="fur", own=.5, **k: S.append(Round(g(f, l, z), a, b, h, yaw=yaw, of=of, own=own, **k)); L = lambda p, q, r0, r1, of="fur", own=.5: S.append(Limb(g(*p), g(*q), r0, r1, of=of, own=own))
    R(-9, 0, 20, 18, 14.0, 12.5, own=.4); R(7, 0, 23, 14, 16.0, 15, own=.55); R(-20, 0, 18.5, 9, 12.4, 10.5, own=.5); R(0, 0, 12, 20, 11, 6, "dark", .5)
    dz = -6.0 * low; R(21, 0, 19 + dz, 10.5, 11.6, 10.0, own=.6); R(29, 0, 14.5 + 1.4 * dz, 8.0, 7.8, 6.8, own=.65); L((32, 0, 13 + 1.5 * dz), (37, 0, 11 + 1.6 * dz), 5.4, 4.8, "snout", .5); R(39.6, 0, 10.6 + 1.6 * dz, 1.7, 5.0, 4.3, "snout", .9)
    for d in (-1, 1):
        R(40.8, d * 1.7, 10.8 + 1.6 * dz, .7, .9, 1.2, "ink"); L((32, d * 5.4, 9.0 + 1.5 * dz), (36.0, d * 9.6, 9.6 + 1.5 * dz), 2.0, 2.0, "tusk"); L((36.0, d * 9.6, 9.6 + 1.5 * dz), (38.0, d * 11.4, 14.6 + 1.5 * dz), 2.0, 1.5, "tusk", .7); L((38.0, d * 11.4, 14.6 + 1.5 * dz), (36.6, d * 11.0, 19.6 + 1.5 * dz), 1.5, .5, "tusk", .9)
        L((17.5, d * 8.8, 26 + dz), (13.6, d * 14.4, 32.0 + dz), 3.2, 1.1, "fur", .8); R(25.4, d * 7.6, 20.8 + 1.2 * dz, 2.8, 1.8, 1.6, "fur", 1.0)
        for f, ph, o in ((11, 0, .6), (-18, math.pi, .4)): w = 2.6 * math.sin(step * 6.283 + ph + (0 if d > 0 else math.pi)); L((f, d * 9.0, 13), (f + w * .5, d * 9.8, 7), 4.8, 3.6, "fur", o); L((f + w * .5, d * 9.8, 7), (f + w, d * 9.8, 1.8), 3.1, 2.8, "dark", .5); L((f + w, d * 9.8, 1.6), (f + w + 1.2, d * 9.8, .8), 2.9, 2.7, "hoof")
    L((-28, 0, 22), (-32, 1, 25), 1.4, 1.1, "dark"); L((-32, 1, 25), (-33.5, -1, 20.6), 1.1, 1.7, "dark", .9)
    # His coat: tufts all over him, lying back and down.
    for i in range(430):
        f, a = rng.uniform(-28, 25), rng.uniform(-2.2, 2.2); big = round_(f); zc = 20 + .14 * f if f < 16 else 19 + dz; l, z = math.sin(a) * big * 1.22, zc + math.cos(a) * big * 1.06
        if z < 7: continue
        q = (f - 3.6, l * 1.06, z - 2.2); L((f, l, z), q, 1.2, .55, "fur", rng.random())
    # The gold along his back, longest over his shoulders; and the meadow to both sides of it.
    for i in range(70): f = -26 + 47 * i / 69; top = 31.5 + 7.0 * math.exp(-((f - 7) / 13) ** 2) - (0 if f > -16 else .35 * (-16 - f)); long = 5.5 + 6.0 * math.exp(-((f - 8) / 12) ** 2); w = rng.uniform(-2.4, 2.4); L((f, w, top - 3), (f - long * .55, w * 1.7, top + long * rng.uniform(.75, 1.1)), 1.15, .4, "gold", rng.random())
    for i in range(54):
        f, a = rng.uniform(-22, 15), rng.choice((-1, 1)) * rng.uniform(.32, 1.05); zc = 20 + .14 * f; big = round_(f) + .5; R(f, math.sin(a) * big * 1.22, zc + math.cos(a) * big * 1.08, rng.uniform(2.0, 3.8), rng.uniform(1.8, 3.0), 1.2, "moss", rng.random())
    for i in range(15):
        f, a = rng.uniform(-20, 13), rng.choice((-1, 1)) * rng.uniform(.4, 1.0); zc = 20 + .14 * f; big = round_(f) + 1.4; p = (f, math.sin(a) * big * 1.22, zc + math.cos(a) * big * 1.08); L(p, (p[0] - .6, p[1] * 1.06, p[2] + 3.2), .55, .45, "moss", .9); S.append(Round(g(p[0] - .7, p[1] * 1.07, p[2] + 3.9), 1.5, 1.4, 1.2, of=("poppy", "white", "yellow")[i % 3], own=rng.random()))
    # The stone that has stayed in his back.
    m = ring.menhir(0, 0, 6.2, 4.4, 13.5, 8, (.0, 0), sign=2, moss=.30); p = g(-11, 2.0, 38); lean = (-.34, .10) if way == "side" else (.18, 0); m.c = p; m.marks = [m.marks[-1]]
    m.n = np.array([(lambda v: v / np.linalg.norm(v))(np.array([n[0] + lean[0] * n[2], n[1] + lean[1] * n[2], n[2] - lean[0] * n[0] - lean[1] * n[1]])) for n in m.n]); S.append(m)
    P = {k: v[:3] for k, v in swift.see(S, STUFF, (-46, 50, -58, 30)).items()}
    if way != "back":
        for d in (-1, 1):
            p = g(26.6, d * 8.6, 19.2 + 1.2 * dz)
            if way == "side" and d < 0: continue
            r, cc = int(math.floor(K * p[1] - p[2])), int(math.floor(p[0]))
            for dr, dc, st, t in ((0, 0, "eye", 1), (0, 1 if way == "side" else -d, "eye", 0), (1, 0, "eye", 0), (-1, 0, "ink", 0), (-1, 1 if way == "side" else -d, "ink", 0), (-1, -1 if way == "side" else d, "ink", 0), (0, -1 if way == "side" else d, "ink", 0)): P[r + dr, cc + dc] = (st, t, 0)
    return P


if __name__ == "__main__":
    from PIL import Image
    Z = 5; ims = []
    for w, low in (("side", 0), ("side", 1), ("front", 0), ("back", 0)):
        pic = boar(w, .15, low); im = Image.new("RGB", (98, 92), (122, 158, 74)); px = im.load()
        for (r, c), (s, t, _) in pic.items():
            if 0 <= c + 48 < 98 and 0 <= r + 62 < 92: px[c + 48, r + 62] = STUFF[s].tones[t]
        ims.append(im)
    out = Image.new("RGB", (196, 184)); [out.paste(i, ((k % 2) * 98, (k // 2) * 92)) for k, i in enumerate(ims)]; out.resize((out.width * Z, out.height * Z), 0).save(sys.argv[1]); print(out.size)
