# The lighthouse and the bench of the quiet isle, gone over on 1 January 2027: a door to go in by, with a step and a lamp over it, stones in its foot, plaster that has come off here and there, ivy up one side; and a bench somebody made, of two planks and a back that leans. The tower itself is isles.py's and was good.
#
#   PYTHONDONTWRITEBYTECODE=1 python3 -W ignore tools/mockups/far/quietly.py <out.png> [lighthouse|bench]

import os
import sys

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__)); MOCK = os.path.dirname(HERE); sys.path[:0] = [HERE, MOCK]
import numpy as np  # noqa: E402
from brush import field  # noqa: E402
from kit import Sheet, h, ramp  # noqa: E402
from ruins import ivy  # noqa: E402
from solid import seen  # noqa: E402

F = np.float64
DOOR = ["..ssSSSSss..", ".sSkkkkkkSs.", "sSkBbBbBbkSs", "sSkBbBbBbkSs", "sSkBwwBbBkSs", "sSkBwwBbBkSs", "sSkBbBbBbkSs", "sSkiiiiiikSs", "sSkBbBbBbkSs", "sSkBbBbygkSs", "sSkBbBbBbkSs", "sSkBbBbBbkSs", "sSkiiiiiikSs", "sSkBbBbBbkSs", "tTTTTTTTTTTt", "tttttttttttt"]
DOORS = {c: np.array([int(q[i:i + 2], 16) for i in (1, 3, 5)], F) for c, q in dict(s="#7f8899", S="#aab4c2", k="#2c3a4c", b="#2f6f86", B="#3f8aa0", w="#ffd884", i="#4a4a55", y="#f0c860", g="#a87c30", t="#8b93a2", T="#c6ced8").items()}


def lighthouse():
    from isles import STUFF, lighthouse as tower, sheet
    was = sheet(tower(), STUFF); H, W = was.on.shape; s = Sheet(W + 8, H + 6, was.ox + 4, was.oy); s.on[:H, 4:4 + W] = was.on; s.rgb[:H, 4:4 + W] = was.rgb; s.lit = np.zeros_like(s.on); s.lit[:H, 4:4 + W] = was.lit if getattr(was, "lit", None) is not None else False; rgb = np.asarray(s.rgb, F); ys, xs = np.nonzero(s.on); low = ys.max()
    # plaster that has come off the white of it: the stone shows, a shade along its upper edge
    white = s.on & (rgb.min(-1) > 178) & ~s.lit
    for a, b in np.argwhere(white):
        y = low - a
        if y < 16 or y > 92: continue
        q = field(b * 1.0 + 30, a * 1.25 + 30, 4.2, 91)
        if q > .74: joint = (a % 4 == 0) or ((b + (a // 4) * 3) % 7 == 0); rgb[a, b] = (150, 146, 152) if joint else (182, 178, 180)
        elif field(b * 1.0 + 30, (a + 1) * 1.25 + 30, 4.2, 91) > .74: rgb[a, b] *= .84
    # stones in its foot
    grey = s.on & (np.abs(rgb[..., 0] - rgb[..., 2]) < 46) & (rgb.mean(-1) < 185) & (np.arange(s.on.shape[0])[:, None] > low - 15)
    for a, b in np.argwhere(grey):
        y, x = low - a, b - s.ox; bend = (x * x) / 92.0; r = (y - 1 - bend) / 4.2; row = int(np.floor(r)); f = r - row
        if y > 1 and (f < .22 or abs((x + 40 + 3.5 * (row % 2)) % 7.0 - 3.5) < .5): rgb[a, b] *= .80
        elif h((int((x + 40 + 3.5 * (row % 2)) // 7)), row, 7) < .3: rgb[a, b] *= 1.07
    # the door, a little east of its middle, its step in the grass
    y0, x0 = low - 15, s.ox - 6 + 1
    for j, r in enumerate(DOOR):
        for i, c in enumerate(r):
            if c != ".": a, b = y0 + j, x0 + i; s.on[a, b] = True; rgb[a, b] = DOORS[c] * (1 if i < 8 else .93); s.lit[a, b] = c == "w"
    s.rgb[:] = np.clip(np.round(rgb), 0, 255); q = Sheet(s.on.shape[1], s.on.shape[0], s.ox, low + 1); q.on[:] = s.on; q.rgb[:] = s.rgb; ivy(q, [(-18, 2), (-15, 10), (-14, 22), (-10, 30), (-11, 42)], 46, 92, 2.6); ivy(q, [(16, 2), (17, 9)], 10, 93, 2.0); s.on[:] = q.on; s.rgb[:] = q.rgb; s.lit &= True; return s


WOOD = ramp("#4a3428", "#664831", "#85603e", "#a67c4f", "#c69a66", "#e0bc86", "#f4dcae")


def bench():
    """A bench of planks on two trestles: a seat of two boards, a back of two that leans, all a little grey from the salt; over two tiles."""
    Y0 = -6.0; box = lambda x, y, z, a, b, lo, hi: np.maximum(np.maximum(np.abs(x) - a, np.abs(y) - b), np.maximum(lo - z, z - hi))
    def f(x, y, z):
        v = y - Y0; d = np.minimum(box(x, v - 1.5, z, 13.6, 1.35, 5.4, 6.8), box(x, v + 1.5, z, 13.6, 1.35, 5.4, 6.8)); lean = v + 4.0 + .22 * (z - 6)
        d = np.minimum(d, np.minimum(box(x, lean, z, 13.6, .75, 8.2, 11.0), box(x + .3, lean, z, 13.6, .75, 12.2, 15.0)))
        for c in (-9.6, 9.6): d = np.minimum(d, np.minimum(box(x - c, v, z, 1.2, 3.4, 4.0, 5.5), np.minimum(box(x - c, v - 2.4, z, 1.1, .9, -1, 5), box(x - c, lean + .9, z, 1.1, .8, -1, 15.4))))
        return d
    def dress(x, y, z, n): return 1.0 * (n[:, 1] > .5) - .8 * (np.abs(np.mod(x * .7 + 1.7 * np.floor(z / 4) + 40, 5.6) - 2.8) < .18) - 1.3 * ((np.abs(np.abs(x) - 9.6) < .5) & (z > 5) & (np.abs(np.mod(z + 1.2, 4.0) - 2) < .5)) + .9 * (field(x * .6 + 50, z * 1.0 + y * .8, 2.6, 95) - .5)
    return seen(f, 36, 14, 4, 18, WOOD, dress, fine=4, base=1.15, sun=3.6, fill=1.3, close=1.3, shade=.45, cast=False, stride=.72, steps=90)


if __name__ == "__main__":
    from crowns import board
    what = sys.argv[2] if len(sys.argv) > 2 else "lighthouse"; big = what == "lighthouse"; print(board([(globals()[what](), .1)], sys.argv[1], apart=70 if big else 50, zoom=8 if big else 9, high=136 if big else 34))
