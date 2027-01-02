# The aurora lotus (the owner, 1 January 2027, of the one there was: "And this flower we can improev", and of five drawn for it: "Flower use 1"): a lotus one looks into, its petals bodies of their own, built in space (far/space.py), rose at their ends and pale at their hearts, gold round a little light; on a green stalk between leaves of the low plants' make (greenery.py).
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/auroralotus.py out.png        its three on a board

import math
import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HERE, os.path.join(HERE, "far")]
import numpy as np  # noqa: E402
from greenery import G, Plant, blade, rooted  # noqa: E402
from kit import h  # noqa: E402
from space import Round, Stuff, see  # noqa: E402

F = np.float64
STUFF = dict(petal=Stuff("#9a3f80 #c25a94 #e07fab #f2a6c0 #fbcdd8 #fff0f2", base=1.1, gain=4.1, dark=.6, shut=.7, vary=.3), tip=Stuff("#842f7c #ac4290 #d25ca2 #e985b6 #f7b2cd #ffdee9", base=.8, gain=4.1, dark=.7, shut=.9, vary=.3), pale=Stuff("#b0709a #d49ab6 #eec0d0 #fadee4 #fff3f2 #ffffff", base=.9, gain=4.3, dark=.8, shut=1.0, vary=.3),
             heart=Stuff("#2f8f96 #4fb6b0 #86d8c6 #c2f2dc #f0fff4", base=.9, gain=3.4, dark=.6, shut=.9), gold=Stuff("#b86a24 #e29a34 #f8c850 #fff0a0", base=1.0, gain=2.6, dark=.5, shut=.6))
LEAVES = [[(-5.0, 4.6, 172, 7.6, 5.8, .35), (5.2, 4.2, 6, 7.6, 5.8, -.05), (.4, 2.6, -76, 5.6, 5.0, .4)], [(-4.8, 3.6, 188, 7.4, 5.6, .45), (5.2, 5.2, 20, 7.6, 5.8, -.2), (1.6, 2.6, -50, 5.8, 5.0, .2)], [(-5.0, 5.2, 160, 7.6, 5.8, .2), (5.0, 3.4, -6, 7.4, 5.6, .05), (-1.4, 2.6, -110, 5.6, 5.0, .5)]]
HIGH, LEAN = (13, 14, 13), (0, .6, -.6)


def petal(c, phi, up, long, wide, own, tip, point):
    """A petal from its heart `c` out to `phi`, rising `up` from the level, and a narrower one in it for its point: two shapes to a petal, always."""
    d = np.array([math.cos(phi) * math.cos(up), math.sin(phi) * math.cos(up), math.sin(up)]); m = [("tip", lambda q, n: q[:, 0] > tip), ("pale", lambda q, n: q[:, 0] < -.55)]
    return [Round(c + d * long * .5, long * .5, wide * .5, .75, yaw=phi, pitch=-up, of="petal", own=own, marks=m), Round(c + d * (long * .84), long * .30, wide * .24, .6, yaw=phi, pitch=-up, of="tip", own=own)]


def ring(c, n, up, long, wide, turn, k, tip=.25): return [s for i in range(n) for s in petal(np.asarray(c, F), turn + 6.2832 * i / n, up + .10 * (h(i, k, 3) - .5), long * (.94 + .12 * h(i, k, 4)), wide, h(i, k, 5), tip, True)]


def bloom(k, x, z):
    """Seven petals that lie out, five that stand in them, and the heart."""
    c = np.array([x, 0, z + 2.3], F)
    return ring((x, 0, z), 7, .22, 8.8, 5.2, .45 + .35 * k, k) + ring((x, 0, z + 1.0), 5, .74, 6.6, 4.9, .95 + .35 * k, k + 5, .35) + [Round(c + np.array([0, 0, 1.0]), 1.9, 1.71, .9, of="heart")] + [Round(c + np.array([math.cos(a) * 2.185, math.sin(a) * 1.9, 1.5]), .55, .55, .55, of="gold", own=.9) for a in np.arange(7) * 6.2832 / 7 + .3]


def lotus(k):
    p = Plant(); x0, high = LEAN[k], HIGH[k]
    for x, y, a, l, w, back in LEAVES[k]:
        a = math.radians(a); dx, dy = math.cos(a), math.sin(a); A, Z = (x - dx * l * .46, y - dy * l * .41), (x + dx * l * .54, y + dy * l * .48 - .7); blade(p, (A, ((A[0] + Z[0]) / 2, (A[1] + Z[1]) / 2 + 1.0), Z), w, back, fat=.38, root=.42, tip=.72, dark=.08, light=.8, edge=.8)
    p.leaf([(0, .6), (x0 * .3, high * .55), (x0, high)], 2, .0, .3, dark=.10); s = rooted(p.bare().sheet(G["rush"]), k)
    P = see(bloom(k, x0, high), STUFF, (-13, 14, -30, 6), sub=3, far=.5, sunk=False); on = np.zeros_like(s.on); rgb = np.zeros(s.rgb.shape); other = lambda q, i: q in P and P[q][2] // 2 != i // 2 and i < P[q][2]
    for (r, c), (w, t, i) in P.items():
        # A petal is told from the next by a line of shade where it goes under it, and from the meadow by its own deeper edge below.
        if w not in ("heart", "gold"): t -= (other((r - 1, c), i) or other((r, c - 1), i)) + ((r + 1, c) not in P)
        a, b = s.oy + r, s.ox + c; on[a, b] = True; rgb[a, b] = STUFF[w].tones[max(0, min(len(STUFF[w].tones) - 1, t))]
    under = np.zeros_like(on); under[2:] |= on[:-2]; under[1:] |= on[:-1]; m = under & s.on & ~on; s.rgb[m] = np.round(np.asarray(s.rgb[m], F) * (.70, .74, .82)); s.on |= on; s.rgb[on] = rgb[on]; return s


if __name__ == "__main__":
    from crowns import board
    print(board([(lotus(k), .1) for k in range(3)], sys.argv[1], zoom=10, apart=28, high=32))
