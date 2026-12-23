# The same picture twice: as it is seen, and with the game's tiles laid over it, each in the colour of what the game takes it for (the owner, 23 December 2026: "the game always can track and tell... WATER TILE, SAND TILE").
#   python3 -I tools/mockups/tileview.py out.png
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import cove  # noqa: E402
import forest  # noqa: E402
import oasis  # noqa: E402
from PIL import ImageDraw, ImageFont  # noqa: E402

C = dict(water=(60, 130, 255), sand=(255, 214, 90), path=(214, 110, 50), grass=(90, 220, 80), rock=(120, 110, 130))


def kind(p, x, y):
    if getattr(p, "tiles", getattr(p, "wet", None))[y, x]: return "water"
    if hasattr(p, "trod"): return "path" if p.trod[y, x] else "grass"
    return {"-": "sand", "^": "grass"}.get(p.map[y][x], "rock")


out = []
for (p, t, x0, y0) in ((oasis.Oasis(), 6.8, 224, 224), (forest.Forest(), 5.4, 480, 192), (cove.Cove(), 9.0, 512, 176)):
    im = p.frame(t, 480, 270); cam = {"Oasis": (int(key(t, (0, 164.0), (9.0, 190.0))), int(key(t, (0, 158.0), (9.0, 164.0))))}.get(type(p).__name__)
    if type(p).__name__ == "Cove": cam = (int(key(t, (0, 216.0), (9.0, 268.0))), int(key(t, (0, 74.0), (9.0, 70.0))))
    if cam is None: x, y, _ = walker(t, p.path); cam = (int(np.clip(x - 240 + 34, 0, p.W - 480)), int(np.clip(p.way(np.float32(x + 30)) * 0.6 + 292 * 0.4 - 135 - 6, 0, p.H - 270)))
    a = im[y0 - cam[1]:y0 - cam[1] + 112, x0 - cam[0]:x0 - cam[0] + 208].astype(np.float32); b = a.copy()
    for j in range(7):
        for i in range(13):
            c = np.array(C[kind(p, x0 // 16 + i, y0 // 16 + j)], np.float32); q = b[j * 16:j * 16 + 16, i * 16:i * 16 + 16]; q[:] = q * 0.55 + c * 0.45; q[0], q[:, 0] = q[0] * 0.55, q[:, 0] * 0.55
    out.append(np.hstack([a, np.zeros((112, 4, 3)), b]))
im = Image.fromarray(np.vstack([np.vstack([o, np.zeros((4, o.shape[1], 3))]) for o in out]).astype(np.uint8)).resize((420 * 4, 348 * 4), 0); d = ImageDraw.Draw(im); f = ImageFont.truetype(FONT, 40)
for k, (n, c) in enumerate((k for k in C.items() if k[0] != "rock")): d.rectangle((860 + 200 * k, 12, 892 + 200 * k, 44), fill=c); d.text((902 + 200 * k, 6), n, font=f, fill=(255, 255, 255), stroke_width=3, stroke_fill=(20, 12, 28))
im.save(sys.argv[1])
