# The swords anybody can make, as they are in the hand (decision 0244): drawn as those there is only one of are (lattice.py), a third shorter, each in the colours of its picture in the bag, which the owner chose (tools/mockups/swords.py, E).
import math
from lattice import *

# Six tones each, dark to light: the blade; the guard, the grip and the knob's setting; the stone.
STUFFS = dict(
    wood=("5a3226 86502f a86c3a c8944e e2b870 fbe6ac", "43262c 5a3430 744434 9a6240 c4935a e0b880", "3f6a30 568a3c 7fae4a a8d060 cfe88c f0fcc0"),
    stone=("413c5c 5c587c 7a78a0 9ea0c0 c4c8dc f2f2fa", "40263a 60303a 84463a b87a48 dcb274 f0dcac", "8a6434 b0843c cfa85a e4cb92 f4e4bc fffaea"),
    copper=("7a2f38 963e34 bc5830 e27e40 f8b070 ffe8b8", "1d3550 24526a 2b7180 4fb4a4 88dcbc c8f6dc", "a84a2c cc6a38 ec8d4c f8b478 ffd8a8 fff4dc"),
    bronze=("4d3024 6f4a28 946630 c4983e e6c464 fcf0b4", "5c1c38 741e38 942838 b83040 e8584a ff9c80", "b08830 d0a848 ecc868 f7e39c fff4c8 fffcec"),
    iron=("343a52 565e7c 8088a6 b4bcd0 e2e8f2 ffffff", "4c2c28 5e3630 744432 a86c44 d8a068 f0c890", "565e7c 6e7694 8088a6 b4bcd0 e2e8f2 ffffff"),
    steel=("243a64 35588a 5482b4 8cb4da c4def4 ffffff", "26346e 2e4490 3a58b4 5480d8 8cb0f4 cce2ff", "2c7cb8 4c9cd8 68bcf0 8fe0ff c8f0ff ffffff"),
)


def common(stuff):
    s = Art(26); S, G, J = (hexs(t) for t in STUFFS[stuff]); chips = (24, 25, 35, 36, 37, 45) if stuff == "stone" else (); under = (29, 30, 40, 41) if stuff == "stone" else ()
    up = lambda a: (-3 if a < 42 else round(-3 * (1 - (a - 42) / 8))) + (1 if a in chips else 0); lo = lambda a: (3 if a < 41 else round(3 * (1 - (a - 41) / 8))) - (1 if a in under else 0)
    def f(a, k, m, c):
        if stuff == "wood": return S[5] if k == 0 else S[1] if m == 0 else S[4] if c < 0 and a % 11 > 2 else S[2] if c > 0 and a % 9 > 1 else S[3]
        return S[5] if k == 0 else S[1] if m == 0 else S[4] if c < 0 else S[2] if c > 0 else S[3]
    s.blade(18, 50, up, lo, f, "blade"); grip(s, 4, 14, [G[4], G[3], G[2]], [G[2], G[1], G[1]], 3, 1); x, y = s.xy(16, 0)
    s.arms(x, y, "...33\n..332\n..32.\n.332.\n332..\n32...", {"3": G[4], "2": G[3]}, {"3": G[3], "2": G[2]}, "guard")
    gem(s, x - 1, y - 1, 3, [J[1], J[2], J[4], J[5]], "stone"); s.stamp(*[v - 1 for v in s.xy(3, 0)], "54.\n432\n.21", {str(i): J[i] for i in range(6)}, "stone")
    dark = mix(S[0], S[1], .25); s.rim({"blade": (mix(S[1], S[2], .15), dark), "stone": (mix(J[0], J[1], .4), mix(J[0], "#2c2840", .25)), "guard": (mix(G[0], G[1], .7), G[0], "first"), "grip": (mix(G[0], G[1], .4), mix(G[0], "#2c2840", .2))}); return s


ALL = [(k, lambda k=k: common(k)) for k in STUFFS]


if __name__ == "__main__":
    import os, sys; sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
    from PIL import ImageDraw, ImageFont
    import swords as E_
    Z = 9; F_ = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 22); out = Image.new("RGB", (6 * 28 * Z + 20, (20 + 30) * Z + 60), (98, 90, 92)); d = ImageDraw.Draw(out); d.text((10, 12), sys.argv[2], font=F_, fill=(246, 224, 160))
    for i, (k, g) in enumerate(ALL):
        im = g().image(); im = im.resize((im.width * Z, im.height * Z), Image.NEAREST); out.paste(im, (10 + i * 28 * Z, 60 + 20 * Z), im)
        try: q = E_.five(k).rgba(k); q = q if isinstance(q, Image.Image) else Image.fromarray(q); q = q.resize((q.width * Z, q.height * Z), Image.NEAREST); out.paste(q, (10 + i * 28 * Z + 4 * Z, 50), q)
        except Exception as e: print(k, e)
    out.save(sys.argv[1]); print(out.size)
