# What flies from the swords there is only one of, and what they call up (decision 0238; relics.py has the swords): teeth of rock that break out of the ground, a feather, a lump of jelly as it hops, a splinter of a geode, a star. Flat tones, light from the upper left, each to be known at a glance while it moves.
#
#   python3 -W ignore tools/mockups/relicbits.py out.png

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import Sheet, hexc  # noqa: E402

STONE = [hexc(c) for c in "#3f3a51 #57506b #75708a #9a95ab #c4bfcf #efebf4".split()]
MOSS = [hexc(c) for c in "#375e36 #528a36 #82be46 #c4ec66".split()]
SIGN = [hexc(c) for c in "#4fc8a8 #9cf9d2 #f6fff9".split()]


def h2(x, y=0, s=0):
    n = (int(x) * 374761393 + int(y) * 668265263 + s * 974634777) & 0xffffffff; n = ((n ^ (n >> 13)) * 1274126177) & 0xffffffff; return ((n ^ (n >> 16)) & 0xffff) / 65536


def fang(k):
    """A tooth of rock, out of the ground: two sides that meet in a ridge, chipped, a smaller one or two at its foot, moss in the lee of it and a crack that shines."""
    wide, tall, lean = ((15, 27, 1.5), (13, 22, -2.0), (17, 31, -1.0), (12, 18, 1.0))[k]; n = 26; m = tall + 5; s = Sheet(n, m, n // 2, m); s.rgb = np.zeros((m, n, 3)); glow = Sheet(n, m, n // 2, m); glow.rgb = np.zeros((m, n, 3))
    def tooth(cx, w, h, lean, dark=0):
        for j in range(h):
            u = (h - 1 - j) / (h - 1); y = m - 1 - (h - 1 - j); half = w / 2 * (1 - u) ** 0.62 + 0.4; mid = cx + lean * u ** 1.6 * 2.2; ridge = mid - half * (0.10 + 0.35 * np.sin(u * 5 + k)); half -= 0.8 * (h2(j // 3, k, 5) > 0.7)
            for x in range(n):
                d = x + 0.5 - mid
                if abs(d) > half: continue
                left = x + 0.5 < ridge; t = (4 if left else 2); t += 1 if left and x + 0.5 - (mid - half) < 1.2 else 0; t -= 1 if not left and (mid + half) - x - 0.5 < 1.6 else 0; t -= 1 if not left and h2((j + x) // 4, k, 7) > 0.66 else 0
                if u > 0.90: t = 5 if left else 3
                s.on[y, x] = True; s.rgb[y, x] = STONE[int(np.clip(t - dark, 0, 5))]
    tooth(n / 2 - wide * 0.34, wide * 0.5, int(tall * 0.42), -1.2, 0); tooth(n / 2 + wide * 0.36, wide * 0.46, int(tall * 0.5), 1.4, 1); tooth(n / 2, wide, tall, lean)
    # moss about its foot and on one of its ledges
    for x in range(n):
        for j in range(5):
            y = m - 1 - j
            if s.on[y, x] and h2(x, k, 11) * 4.6 > j: s.rgb[y, x] = MOSS[int(np.clip(3 - j * 0 - (x > n / 2) - (h2(x, j, 3) > 0.6), 0, 3))]
    # the crack
    x, y = n / 2 + 0.5, m - 6
    for q in range(int(tall * 0.5)):
        xi = int(x + 1.3 * np.sin(q * 1.1 + k)); yi = int(y - q)
        if 0 <= yi < m and s.on[yi, xi] and q % 7 != 5: c = SIGN[2 if q < 3 else 1 if q < 8 else 0]; s.rgb[yi, xi] = c; glow.on[yi, xi] = True; glow.rgb[yi, xi] = c
    return s, glow


def by_rows(rows, tones, lit=""):
    h, w = len(rows), max(len(r) for r in rows); s = Sheet(w, h, w // 2, h // 2); s.rgb = np.zeros((h, w, 3)); g = Sheet(w, h, w // 2, h // 2); g.rgb = np.zeros((h, w, 3))
    for j, r in enumerate(rows):
        for i, c in enumerate(r):
            if c == ".": continue
            s.on[j, i] = True; s.rgb[j, i] = hexc(tones[c])
            if c in lit: g.on[j, i] = True; g.rgb[j, i] = hexc(tones[c])
    return (s, g) if lit else s


# One of his feathers, its point to the right.
FEATHER = by_rows([
    "....vVVVVv....",
    "..vVVvvvvVVv..",
    "swVvvvvvvvvVVb",
    "sWWWWWWWWWWWwb",
    ".dlmmlmmlmmlB.",
    "..kmmkmmkmmk..",
    "...kkkkkkk....",
], dict(s="#f4ecfa", W="#fbf6ff", w="#cdc2e6", V="#a59ae2", v="#7469bd", l="#544c94", m="#403973", k="#312a58", d="#827a9e", b="#9aaaff", B="#5c70f0"), "bB")
JELLY_ = dict(W="#fdfff2", w="#daf996", l="#a6e462", m="#79c84e", k="#4fa44c", K="#387c46", y="#fcd44c", o="#d0962e")
JELLIES = [by_rows(r, JELLY_) for r in (
    ["....lww....", "..lwWWwwl..", ".lwWWwwlml.", ".lwwwllmmk.", "lwwllmmmmkk", "llllmmmmkkK", "lmmmmmmkkkK", ".mmmmmkkkK.", ".kmmmkkkKK.", "..KkkkKKK.."],
    ["...lww...", "..lwWwl..", "..wWWwl..", ".lwWwwlm.", ".lwwllmk.", ".lwllmmk.", "llllmmmkk", "lmlmmmkkK", "lmmmmmkkK", ".mmmmkkK.", ".kmmkkkK.", "..KkkKK.."],
    ["....llwwww....", "..llwWWWwwll..", ".lwwWWwwwllmm.", "lwwwwwllllmmkk", "lllllmmmmmmkkK", "mmmmmmmmmkkkkK", ".kkmmmkkkkkKK.", "...KKKKKKKK..."])]
SPLINTERS = [by_rows([".wWWWw..", "wllllWWw", "mdmmmllW", ".kdddm.."], dict(W="#ffffff", w="#f8e0ff", l="#dea8fa", m="#b276e8", d="#8450c4", k="#5c3694"), "Wwl"), by_rows([".wWWw..", "wccccWw", "tTtttc.", "..TTt.."], dict(W="#ffffff", w="#e2fdff", c="#9ae8f8", t="#56b2e2", T="#3c74b8"), "Wwc")]
STAR_ = dict(W="#ffffff", Y="#fff8cc", y="#ffe08a", o="#f2b45a", O="#c87a3a")
STARS = [by_rows(["......Y......", "......Y......", ".....YYy.....", ".....YWy.....", "YYYYYWWWyyyyo", ".YyWWWWWWWyo.", "..yWWWWWWyo..", "...WWWWWWo...", "..YWWWWWWyo..", "..YWWyyWWyo..", ".Yyyo..oyyyo.", ".yo......ooO.", "............."], STAR_, "WYyoO"),
         by_rows(["......Y......", "......W......", ".....YWy.....", ".....WWW.....", ".YYYWWWWWyyo.", "YWWWWWWWWWWWo", "..yWWWWWWyo..", "...WWWWWWo...", "..YWWWWWWyo..", ".YWWWyyWWWyo.", ".Wyo....oyWo.", "Yo........oo.", "............."], STAR_, "WYyoO")]

if __name__ == "__main__":
    from PIL import Image
    o = np.zeros((60, 190, 3)); o[:] = (74, 70, 88); x = 2
    for q in [fang(k)[0] for k in range(4)] + [FEATHER[0]] + JELLIES + [a for a, _ in SPLINTERS] + [a for a, _ in STARS]:
        h, w = q.on.shape
        if x + w > 188: break
        o[40 - h:40, x:x + w][q.on] = np.asarray(q.rgb)[q.on]; x += w + 1
    Image.fromarray(np.clip(o, 0, 255).astype(np.uint8)).resize((190 * 7, 420), 0).save(sys.argv[1])
