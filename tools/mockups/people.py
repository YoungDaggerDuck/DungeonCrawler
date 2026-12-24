# People in the manner of the old man of the Blushgrove (24 December 2026; the owner: "I generally want the people to be much closer to the old man style from before!"). What makes him is this: he is small and round, a great head set low before his shoulders, so that one looks down on his crown and his beard lies on
# his chest; one soft shape for all he wears, in a few tones that go from a warm light on the upper left to a cool shade on the lower right; one thing about his middle; hands folded, feet hardly seen; and a face of next to nothing, eyes two dots under great brows, a broad nose, a blush. No straps, no buckles, nothing that
# is a pixel wide for its own sake. So everybody here is one skin (solid.py), told by a handful of rounds, from whichever side one sees them, and only the face is drawn by hand. everybody.py says who they are.
#
# Places are a person's own: r to our right as they face us, u the way they face, z up, in pixels; what is round there is round. The game's look from above is in `world`.

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from block import F  # noqa: E402
from kit import Sheet, h, hexc, ramp  # noqa: E402
from solid import egg, join, limb, seen  # noqa: E402

DEEP = 0.80                                                                      # how deep what is round lies on the screen
MID = -4.6                                                                       # how far behind their feet's line their middle is
HR, HU, HZ = 6.4, 6.0, 4.9                                                       # a head: how broad, deep and high from its middle
W, BACK, FRONT, HIGH = 48, 22, 12, 40


def world(way, x, y, mid, head=False):
    """A place on the screen's ground as a person's own (r, u). From the side a body is a little narrower than from the front, and a head as broad and as high as it is from there."""
    v = (y - mid) / DEEP
    if way == "front": return x, v
    if way == "back": return -x, -v
    a, b = (1.16, 1.05) if head else (1.0, 0.93)
    return (-v * a, x / b) if way == "east" else (v * a, -x / b)


# ------------------------------------------------------------------------------------------------------------ rounds: how far a place lies from them

def lathe(p, profile, c=(0.0, 0.0), squash=1.0):
    """Turned about a line that stands at `c`: (height, how wide from it) from the foot up. `squash` how deep it is to its width."""
    zs, rs = [q[0] for q in profile], [q[1] for q in profile]; rad = np.sqrt((p[0] - c[0]) ** 2 + ((p[1] - c[1]) / squash) ** 2); z = p[2]; return np.maximum((rad - np.interp(z, zs, rs)) * 0.86, np.maximum(z - zs[-1], zs[0] - z))


def limbs(p, pts, k=1.5):
    d = limb(p, pts[0], pts[1])
    for a, b in zip(pts[1:], pts[2:]): d = join(d, limb(p, a, b), k)
    return d


class Look:
    """What of somebody is a head: where its middle is, and rounds told from it."""
    def __init__(self, u=2.2, z=12.4, big=1.0): self.u, self.z, self.big = u, z, big
    def at(self, p): return p[0] / self.big, (p[1] - self.u) / self.big, (p[2] - self.z) / self.big
    def egg(self, p, c, r): q = self.at(p); return egg(q, c, r) * self.big
    def limbs(self, p, pts, k=1.5): return limbs(self.at(p), pts, k) * self.big
    def skull(self, p, grow=0.0): q = self.at(p); return egg(q, (0, 0, 0), (HR + grow, HU + grow, HZ + grow)) * self.big
    def row(self, p): q = self.at(p); return q[2] - DEEP * q[1]                   # how far up the picture from the head's middle a place of it is seen, from the front


# ------------------------------------------------------------------------------------------------------------ somebody

class Person:
    """
    Somebody, part by part. Each part: (how far a place lies from it, its ramp, how light it is, a pattern or None). `body` what moves with the trunk, `head` what moves with the head, `over` what is held before the face.
    """
    def __init__(self, look): self.look, self.body, self.head, self.over = look, [], [], []


def picture(parts, way, around=(), mid=MID, cast=True, fine=3, heads=False, **k):
    """The parts from the side they turn to us, each in its own colours; `around` what else is there and only shades them."""
    def dist(ps, w):
        d = None
        for q in ps: e = q[0](w); d = e if d is None else np.minimum(d, e)
        return d
    own = lambda x, y, z: dist(parts, (*world(way, x, y, mid, heads), z)) * DEEP
    def all_(x, y, z):
        d = own(x, y, z)
        return np.minimum(d, dist(around, (*world(way, x, y, mid, not heads), z)) * DEEP) if around else d
    def dress(x, y, z, n):
        q = (*world(way, x, y, mid, heads), z); D = np.stack([o[0](q) for o in parts]); i = D.argmin(0); t = np.zeros(len(x), F)
        for j, o in enumerate(parts):
            m = i == j
            if m.any(): t[m] = o[2] + (o[3](*(v[m] for v in q), n[m]) if len(o) > 3 and o[3] else 0)
        return t, i
    kw = dict(base=1.30, sun=2.75, fill=1.45, close=1.5, shade=0.40); kw.update(k); return seen(own, W, BACK, FRONT, HIGH, [o[1] for o in parts], dress, fine=fine, cast=cast, around=all_ if around else None, stride=0.8, steps=80, **kw)


def laid(under, s, x=0, y=0):
    """A sheet over another of the same size, moved by (x, y)."""
    o = Sheet(under.on.shape[1], under.on.shape[0], under.ox, under.oy); o.on[:], o.rgb[:] = under.on, under.rgb; o.cast, o.glow = under.cast, None; a, b = np.nonzero(s.on); v, u = a + y, b + x; ok = (v >= 0) & (v < o.on.shape[0]) & (u >= 0) & (u < o.on.shape[1]); o.on[v[ok], u[ok]] = True; o.rgb[v[ok], u[ok]] = s.rgb[a[ok], b[ok]]; return o
