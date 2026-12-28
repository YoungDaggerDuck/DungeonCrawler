# Where masses of rock in layers would lie on a real island (28 December 2026, milestone 25): over the game's own map of a seed (`sandbox --seed n --overview map.png`), a pixel to a tile. They keep off the coast, the valleys, home and the natural places; everything else on the map is as the game makes it.
#
#   python3 -I tools/mockups/shellmap.py map.png out-folder          the same island three ways

import os
import sys

import cv2
import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402

F = np.float32
TONE = dict(rim=((58, 116, 116), (112, 176, 164)), slate=((62, 88, 142), (116, 146, 194)), deep=((124, 40, 78), (222, 104, 138)))       # each layer's rock, and its hollows


def dist(m): return cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5)


class Island:
    def __init__(self, path):
        self.img = np.asarray(Image.open(path).convert("RGB")).astype(F); r, g, b = self.img[..., 0], self.img[..., 1], self.img[..., 2]; self.H, self.W = r.shape; self.yy, self.xx = np.mgrid[0:self.H, 0:self.W].astype(F)
        sea = (b > r + 18) & (b > g - 4) & (r < 130) & ~((r > 60) & (b < 140) & (np.abs(r - g) < 14)); sea |= (g > 180) & (b > 170) & (r < 150); n, lab, st, _ = cv2.connectedComponentsWithStats(sea.astype(np.uint8), connectivity=4); self.sea = lab == (1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA])))
        sand = (r > 185) & (g > 135) & (b < 135) & (r > b + 60); green = (g > 130) & (r < 120) & (b < 90); big = lambda m, k: cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_OPEN, np.ones((k, k), np.uint8)) > 0; self.open = big(sand | green, 5); c = (self.H - 1) / 2; self.home = np.hypot(self.xx - c, self.yy - c)
        self.off = np.minimum(np.minimum(dist(~self.sea) - 46, dist(~self.open) - 9), self.home - 150)                          # how far from all that is to stay as it is

    def masses(self, sizes, seed):
        """How deep in a mass of rock each tile lies, nought where there is none. `sizes`: for each kind (how broad, how much of the land, how deep it may be at the most)."""
        S = np.zeros((self.H, self.W), F); X, Y = self.xx, self.yy
        for k, (broad, much, most) in enumerate(sizes):
            x, y = X + 0.42 * broad * (field(X, Y, broad * 0.62, seed + 7 * k + 1) - 0.5) * 2, Y + 0.42 * broad * (field(X, Y, broad * 0.62, seed + 7 * k + 2) - 0.5) * 2; n = 0.74 * field(x + 0.4 * y, y - 0.4 * x, broad, seed + 7 * k) + 0.26 * field(x, y, broad * 0.36, seed + 7 * k + 3); land = self.off > 0; t = np.percentile(n[land], 100 - 100 * much); m = (n > t) & land & (S <= 0) & (dist(S <= 0) > 14); m = cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_OPEN, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (15, 15))) > 0
            c, lab, st, _ = cv2.connectedComponentsWithStats(m.astype(np.uint8), connectivity=4); keep = np.isin(lab, [i for i in range(1, c) if st[i, cv2.CC_STAT_AREA] > (broad * 0.30) ** 2]); d = dist(keep); S = np.where(keep, np.minimum(d, most) + 1e-3, S)
        return S

    def painted(self, S, seed):
        """Each layer in its own colour, thicker here and thinner there, hollows in it a little lighter. How thick they are goes by how deep the whole mass is: a small one is rimstone through and through, a middling one has a heart of slate, a great one of deeprock."""
        X, Y = self.xx, self.yy; c, lab, st, _ = cv2.connectedComponentsWithStats((S > 0).astype(np.uint8), connectivity=8); most = np.zeros(c, F); np.maximum.at(most, lab.ravel(), S.ravel()); D = most[lab]; rim, slate = np.clip(0.26 * D, 13, 26), np.clip(0.34 * D, 15, 40); w = 1 + 0.42 * (field(X, Y, 46, seed + 91) - 0.5) * 2; d = S / w + 5.0 * (field(X, Y, 15, seed + 92) - 0.5)
        dim = self.img.mean(2, keepdims=True); out = np.where(self.sea[..., None], self.img, 0.62 * self.img + 0.16 * dim); hollow = field(X, Y, 15, seed + 93) * 0.7 + field(X, Y, 6.5, seed + 94) * 0.3; deep = np.where(S <= 0, 0, np.where(d < rim, 1, np.where(d < rim + slate, 2, 3)))
        for k, (a, b) in enumerate(TONE.values()): m = deep == k + 1; lit = (0.90 + 0.22 * (field(X, Y, 5, seed + 95) - 0.5))[..., None]; out[m] = (np.array(a, F) * lit)[m]; h_ = m & (hollow > 0.665); out[h_] = np.array(b, F)
        e = (deep == 0) & (dist(deep == 0) < 2.2) & ~self.sea; out[e] = np.array((10, 20, 26), F); return out, deep


WAYS = {
    "1": ("FEW AND GREAT", ((250, 0.26, 99),)),
    "2": ("MANY AND SMALL", ((112, 0.26, 40),)),
    "3": ("OF ALL SIZES", ((250, 0.13, 99), (140, 0.11, 46), (78, 0.08, 18))),
}


if __name__ == "__main__":
    src, out = sys.argv[1:3]; os.makedirs(out, exist_ok=True); I = Island(src)
    for name, (what, sizes) in WAYS.items():
        S = I.masses(sizes, 300 + int(name)); im, deep = I.painted(S, 40); land = I.off > -40; n, _, st, _ = cv2.connectedComponentsWithStats((deep > 0).astype(np.uint8), connectivity=4); A = st[1:, cv2.CC_STAT_AREA]; hearts = cv2.connectedComponents((deep == 3).astype(np.uint8))[0] - 1
        print(name, what, "masses", n - 1, "with a heart of deeprock", hearts, "share of the land %.0f%%" % (100 * (deep > 0).sum() / land.sum()), "broad", np.sort(np.sqrt(A).astype(int))[::-1][:8]); Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).save(os.path.join(out, "map%s.png" % name))
