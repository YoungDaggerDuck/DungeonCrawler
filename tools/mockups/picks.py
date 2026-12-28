# The picks of the metals (28 December 2026, milestone 25; for shells.py): copper, bronze, iron, in the owner's own shapes (owner_tools.py, look_tools.py), as they lie in the bag and as they are swung. A pick turns round the hand in sixteen ways, as the game turns it (ToolArt.Turned).
#
#   python3 -W ignore tools/mockups/picks.py out.png          all of them, in the bag and in the hand

import glob
import os
import re
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, ramp  # noqa: E402
from look_tools import CHIPS, SHAPES  # noqa: E402

REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
METAL = {                                                                       # the head darkest to lightest, then what is wound round the handle
    "wood": "#6b3a2c #9c6234 #d09a50 #f6dc98 #43262c #744434 #9a6240 #c4935a",
    "stone": "#413c5c #67658a #9395b4 #dcdde8 #40263a #84463a #b87a48 #e4cb92",
    "copper": "#7a2f38 #b4512f #ec8d4c #ffe0a8 #1d3550 #2b7180 #4fb4a4 #b6f0cc",
    "bronze": "#4d3024 #87592a #c6963f #f7e39c #2c2038 #5a2f52 #94506a #dd9a86",
    "iron": "#333c57 #566c86 #94b0c2 #f4f4f4 #5d275d #b13e53 #ef7d57 #ffcd75",
    "steel": "#2a3358 #4a68a0 #8db8e6 #f4fcff #1c2a4a #2f5688 #5a9ccc #c4f0f4",
}


def pick(metal, rows):
    """A pick as it lies in the bag: up and to the left, sixteen by sixteen."""
    c = dict(zip("dmlwproy", ramp(*METAL[metal].split()))); s = Sheet(16, 16); r = [list(q) for q in rows]
    if metal == "stone":
        for x, y, ch in CHIPS.get("pick", []): r[y][x] = ch
    for j, q in enumerate(r):
        for i, ch in enumerate(q):
            if ch != ".": s.rgb[j + (16 - len(r)) // 2, i] = c[ch]; s.on[j + (16 - len(r)) // 2, i] = True
    return s


def twice(rgb, on):
    """A picture twice the size with its diagonal steps smoothed, as the game does it."""
    H, W = on.shape; k = np.where(on, (rgb[..., 0] * 65536 + rgb[..., 1] * 256 + rgb[..., 2]).astype(np.int64) + 1, 0); P = np.pad(k, 1); c, up, down, left, right = P[1:-1, 1:-1], P[:-2, 1:-1], P[2:, 1:-1], P[1:-1, :-2], P[1:-1, 2:]; o = np.zeros((2 * H, 2 * W), np.int64)
    o[0::2, 0::2] = np.where((left == up) & (left != down) & (up != right), up, c); o[0::2, 1::2] = np.where((up == right) & (up != left) & (right != down), right, c); o[1::2, 0::2] = np.where((down == left) & (down != right) & (left != up), left, c); o[1::2, 1::2] = np.where((right == down) & (right != up) & (down != left), down, c)
    q = o - 1; return np.stack([q // 65536 % 256, q // 256 % 256, q % 256], -1), o > 0


def turned(s, way, hand=(11, 11), points=10):
    """The same turned round the hand, one of sixteen ways."""
    rgb, on = twice(*twice(s.rgb, s.on)); a = (way - points) * 2 * np.pi / 16; c, n = np.cos(a), np.sin(a); o = Sheet(37, 37, 18, 18); yy, xx = np.mgrid[0:37, 0:37]; u, v = xx - 18, yy - 18; fx, fy = np.floor((hand[0] + 0.5 + u * c + v * n) * 4).astype(int), np.floor((hand[1] + 0.5 - u * n + v * c) * 4).astype(int); ok = (fx >= 0) & (fy >= 0) & (fx < 64) & (fy < 64); m = np.zeros_like(ok); m[ok] = on[fy[ok], fx[ok]]; o.on[:] = m; o.rgb[m] = rgb[fy[m], fx[m]]; return o


def using(heading, part, tool, flip=False):
    """The explorer in one of the nine parts of a swing, a tool in their hand, as the game lays them together."""
    from glade import Glade
    d = os.path.join(REPO, "build", "shots", "sprites"); f = glob.glob(os.path.join(d, "blow-%s-%d_*.png" % (heading, part)))[0]; x, y, way, beyond, ox, oy = map(int, re.search(r"_(-?\d+)_(-?\d+)_(\d+)_(\d)\.(-?\d+)\.(-?\d+)\.png", f).groups()); me = Glade.sprite(f, ox, oy); t = turned(tool, way); s = Sheet(80, 80, 40, 56)
    def lay(q, u, v): a, b = np.nonzero(q.on); s.rgb[a - q.oy + v + s.oy, b - q.ox + u + s.ox] = q.rgb[a, b]; s.on[a - q.oy + v + s.oy, b - q.ox + u + s.ox] = True
    if beyond: lay(t, x, y)
    lay(me, 0, 0)
    if not beyond:
        lay(t, x, y)
        for g in glob.glob(os.path.join(d, "fist-%s-%d.*.png" % (heading, part))): u, v = map(int, re.search(r"\.(-?\d+)\.(-?\d+)\.png", g).groups()); lay(Glade.sprite(g, u, v), 0, 0)
    if flip: o = Sheet(80, 80, 39, 56); o.rgb[:], o.on[:] = s.rgb[:, ::-1], s.on[:, ::-1]; return o
    return s


# bronze is poured, not hammered: its head is broader at both ends, as what comes out of a mould can be
CAST = ("......lllwwww...", "....lllllllwww..", "...llllddm.ww...", "..lllddmmr......", ".llldmmmpo......", ".lldmmmpr.......", ".lldmmpprr......", "lllmro.prr......", "llw.....pyy.....", "lww......oyy....", "www.......orr...", ".w.........plw..", "............mlw.", ".............ml.")
PICKS = {"wood": SHAPES["pick", 1], "stone": SHAPES["pick", 2], "copper": SHAPES["pick", 2], "bronze": CAST, "iron": SHAPES["pick", 3], "steel": SHAPES["pick", 3]}


if __name__ == "__main__":
    from PIL import Image
    im = np.zeros((130, 330, 3)); im[:] = (40, 42, 60)
    def lay(q, x, y): a, b = np.nonzero(q.on); im[a - q.oy + y, b - q.ox + x] = q.rgb[a, b]
    for k, (m, rows) in enumerate(PICKS.items()):
        s = pick(m, rows); lay(s, 8 + k * 24, 6); lay(using("East", (2, 4, 6, 8, 5, 3)[k], s), 26 + k * 50, 76); lay(using("South", (2, 4, 6, 8, 5, 3)[k], s), 26 + k * 50, 118)
    Image.fromarray(im.astype(np.uint8)).resize((1320, 520), 0).save(sys.argv[1])
