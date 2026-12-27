# What each of the three borders of moss and ash is made of, laid out side by side (27 December 2026; the owner: "New biomes will require lots of new blocks, foliage, etc. which you are also free to suggest"): its block, green toward the damp and glowing toward the fire, its ground, what grows there, small things on a tile of their own, and one great thing.
#
#   python3 -W ignore tools/mockups/borderkit.py out.png

import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import basalt as C  # noqa: E402
import burnt as W  # noqa: E402
import grounds as N  # noqa: E402
import sinter as S  # noqa: E402
from borderland import CRUST, GOLD_LEAF, RUST_LEAF, SCORCH, recoloured  # noqa: E402
from brush import field, shifted  # noqa: E402
from glade import REPO, cast  # noqa: E402
from wonderkit import sprite, tones  # noqa: E402

F = np.float32
TW, TH = 28, 12
font = lambda size: ImageFont.truetype(os.path.join(REPO, "assets", "fonts", "Tiny5.ttf"), size)


class Row:
    def __init__(self, which):
        self.which = which; H, W_ = TH * 16, TW * 16; self.yy, self.xx = np.mgrid[0:H, 0:W_].astype(F); g = np.zeros((TH, TW), bool); g[:4] = True; g[4, :2] = True; g[4, 8:11] = True; g[4, 19:22] = True; g[4, 27:] = True; self.g = g; damp = lambda x, y: float(np.clip(1.05 - x / 11.0, 0, 0.85)); heat = lambda x, y: float(np.clip((x - 14) / 9.0, 0, 1))
        T = np.zeros((TH, TW), bool); T[5:, :] = True; T[4] = ~g[4]
        if which == 1:
            self.img = np.where((self.xx < 224)[..., None], N.loam(self.xx, self.yy), N.ash(self.xx, self.yy)); pave = T.copy(); pave[9:, :3] = False; pave[10:, 24:] = False; rgb, on, _ = C.floor(pave, damp=lambda x, y: 0.9 * damp(x, y), heat=heat, dust=lambda x, y: float(np.clip((x - 17) / 14.0, 0, 0.7)), seed=1); self.img[on] = rgb[on]; block = C.wall(g, ~g, damp=damp, heat=heat, seed=1)
        elif which == 2: self.img = N.clods(self.xx, self.yy, SCORCH, 335, 10.0, 2.4, 0.9, 1.1, 0.9, 0.44, 0.7, 3.0); block = S.wall(g, ~g, seed=4, green=lambda x, y: damp(x, y))
        else:
            self.img = N.clods(self.xx, self.yy, SCORCH, 335, 10.0, 2.4, 0.9, 1.1, 0.9, 0.44, 0.7, 3.0) * 0.92; M = np.zeros_like(g); M[5:11, 0:7] = True; M[5:7, 7:9] = True; self.img = N.laid(self.img, M, N.moss, self.xx, self.yy, 449); block = W.wall(g, ~g, seed=3, heat=lambda x, y: float(np.clip((x - 12) / 34.0, 0, 0.4)), green=damp)
        rgb, on, _ = block; foot = shifted(on, 0, 2) & ~on; self.img[foot] *= 0.72; self.img[on] = rgb[on]; self.items = []

    def put(self, s, x, y): self.items.append((y, s, int(x), int(y)))

    def done(self):
        H, W_ = self.img.shape[:2]; shade = np.zeros((H, W_), F)
        for (_, s, x, y) in self.items:
            al = cast(s); y0, x0 = y - s.oy, x - s.ox; v0, u0, v1, u1 = max(0, -y0), max(0, -x0), min(al.shape[0], H - y0), min(al.shape[1], W_ - x0)
            if v1 > v0 and u1 > u0: q = (slice(y0 + v0, y0 + v1), slice(x0 + u0, x0 + u1)); shade[q] = np.maximum(shade[q], al[v0:v1, u0:u1])
        self.img *= (1 - 0.8 * shade[..., None])
        for (_, s, x, y) in sorted(self.items, key=lambda i: i[0]):
            ys, xs = np.nonzero(s.on); V, U = ys - s.oy + y, xs - s.ox + x; ok = (V >= 0) & (V < H) & (U >= 0) & (U < W_); self.img[V[ok], U[ok]] = s.rgb[ys[ok], xs[ok]]
        return self.img


def rows():
    ferns = [sprite("sprites/fern-%d.*.png" % k) for k in range(3)]; gold = [recoloured(s, p) for s in ferns for p in (GOLD_LEAF, RUST_LEAF)]; amber = [sprite("sprites/amber-%d.[0-9]*.png" % k) for k in range(4)]; glow = sprite("sprites/glowcap-0.[0-9]*.png"); me = sprite("sprites/explorer-South-0.*.png"); out = []
    a = Row(1); a.put(ferns[0], 40, 130); a.put(ferns[1], 58, 136); a.put(glow, 24, 142); a.put(gold[2], 372, 128); a.put(gold[3], 390, 136); a.put(amber[1], 356, 140); a.put(C.stand(7, 3, 1.4, tall=12, moss=1.0), 104, 138); a.put(C.stand(2, 4, 1.7, tall=18, moss=0.75), 146, 138); a.put(me, 190, 140); a.put(C.stand(4, 17, 3.2, tall=42, hot=0.9, moss=0.40), 246, 146); a.put(C.stand(1, 7, 2.0, tall=26, hot=0.9, moss=0.0), 318, 140); a.put(C.stand(3, 3, 1.4, tall=14, moss=0.0), 422, 140); out.append((a.done(), "1  BASALT", (("columns are the rock", 8, 0), ("and the ground", 300, 0), ("stands of columns, small to large", 62, 1), ("ferns turn gold", 344, 1))))
    b = Row(2); [b.put(gold[k], 26 + 18 * k, 132 + 6 * (k % 2)) for k in range(4)]; b.put(S.bowl(0), 118, 140); b.put(S.bowl(2), 150, 142); b.put(S.bowl(4, False), 180, 140); b.put(me, 214, 142); b.put(S.terrace(), 280, 150); b.put(S.vent(0), 350, 140); b.put(S.vent(1), 376, 142); b.put(amber[0], 412, 140); out.append((b.done(), "2  WARM SPRINGS", (("basins are the rock", 8, 0), ("gold and rust ferns", 8, 1), ("bowls", 140, 1), ("the terrace", 244, 1), ("steam vents", 340, 1))))
    c = Row(3); [c.put(W.fireweed(k), 22 + 20 * k, 134 + 8 * (k % 2)) for k in range(4)]; c.put(W.shoot(1), 98, 146); c.put(W.stump(1, 0.0), 126, 142); c.put(W.stump(0), 158, 142); c.put(me, 192, 142); c.put(W.hearth(), 262, 146); c.put(W.snag(1, 0.0), 330, 142); c.put(W.snag(0), 368, 142); c.put(W.snag(2), 408, 142); out.append((c.done(), "3  BURNT WOOD", (("trunks are the rock", 8, 0), ("fireweed", 24, 1), ("stumps", 122, 1), ("it never went out", 212, 1), ("trunks", 350, 1))))
    return out


if __name__ == "__main__":
    k = 3; parts = []
    for (img, title, notes) in rows():
        im = Image.fromarray(np.clip(img * 0.94, 0, 255).astype(np.uint8)).resize((TW * 16 * k, TH * 16 * k), 0); d = ImageDraw.Draw(im); f, big = font(40), font(72)
        def say(x, y, t, ft, c=(255, 244, 222)): [d.text((x + a, y + b), t, font=ft, fill=(24, 18, 26)) for a in (-4, 0, 4) for b in (-4, 0, 4)]; d.text((x, y), t, font=ft, fill=c)
        say(24, 4, title, big, (255, 226, 150)); [say(x * k, (TH * 16 - 32) * k if row else 118, t, f) for (t, x, row) in notes if row or True]; parts.append(np.asarray(im))
    gap = np.zeros((18, parts[0].shape[1], 3), np.uint8); Image.fromarray(np.concatenate([parts[0], gap, parts[1], gap, parts[2]], 0)).save(sys.argv[1]); print(parts[0].shape)
