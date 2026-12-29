# The gear of the first two metals as it is shown to the owner: on the explorer, from every side and in use, on the game's own floor in its own light.
#
#   python3 -W ignore tools/mockups/gearsheet.py out.png copper|bronze|steel|arms [floor=room.png] [times=6]
#
# `floor` is a picture of an empty room from the game (one art pixel to a pixel). A figure takes the light of the place it stands on, as the game's does.

import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from PIL import Image, ImageDraw, ImageFont
import explorer as E  # noqa: E402
import little_folk as L  # noqa: E402
import metalarms as A  # noqa: E402
import metalgear as G  # noqa: E402
import sculpt as S  # noqa: E402

L.S.SHELF = S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")
FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"


def doubled(p):
    """Twice the size, its corners rounded (Scale2x), as ToolArt.Doubled does."""
    h, w = p.shape[:2]; q = np.pad(p, ((1, 1), (1, 1), (0, 0))); o = np.zeros((2 * h, 2 * w, p.shape[2]), p.dtype); same = lambda a, b: (a == b).all(2)
    e, b, d, f, g = q[1:-1, 1:-1], q[:-2, 1:-1], q[1:-1, :-2], q[1:-1, 2:], q[2:, 1:-1]; free = ~same(b, g) & ~same(d, f)
    for (y, x, one, two) in ((0, 0, d, b), (0, 1, b, f), (1, 0, d, g), (1, 1, g, f)): o[y::2, x::2] = np.where((free & same(one, two))[..., None], one, e)
    return o


def turned(sheet, way, hand=(11.5, 11.5), points=10):
    """A weapon turned round the hand, sixteen ways: {(down, across): colour} from the hand."""
    p = np.zeros((16, 16, 4), np.uint8); p[..., :3] = np.clip(sheet.rgb[:16, :16], 0, 255); p[..., 3] = sheet.on[:16, :16] * 255; p[~sheet.on[:16, :16]] = 0; fine = doubled(doubled(p)); a = (way - points) * 2 * math.pi / 16; c, s = math.cos(a), math.sin(a); out = {}
    for v in range(-20, 21):
        for u in range(-20, 21):
            x, y = int(math.floor((hand[0] + u * c + v * s) * 4)), int(math.floor((hand[1] - u * s + v * c) * 4))
            if 0 <= x < 64 and 0 <= y < 64 and fine[y, x, 3]: out[(v, u)] = tuple(fine[y, x, :3])
    return out


def figure(way, pose, wears, held=None, place=None):
    """Somebody in what they wear, with what is held at a place of a swing: {(down, across): colour} from their feet, and what shines."""
    head, body, legs = wears; named = dict(E.poses(way)); kw = dict(pose if isinstance(pose, dict) else named[pose]); o, dress = E.explorer(way, L.Pose(**kw), head=head, body=body, legs=legs); im = dict(o.draw(dress))
    if held is None: return im
    n = place; x, y, near = E.reach(way, E.pointing(way, n)); q = E.SCALE; hx, hy = int(round(x * q)), int(round(y * q)); t = {(hy + a, hx + b): c for (a, b), c in turned(held, E.pointing(way, n)).items()}
    fist = {k: c for k, c in im.items() if abs(k[0] - hy) <= 1 and abs(k[1] - hx) <= 1}; out = {**t, **im} if near < -2.5 else {**im, **t}; out.update(fist); return out


def light_of(room):
    """How much light there is at each place: the floor of the room beside the floor as it is drawn, smoothed."""
    v = room.astype(np.float32).max(2); k = np.ones(9) / 9
    for _ in range(3): v = np.apply_along_axis(lambda r: np.convolve(np.pad(r, 4, mode="edge"), k, "valid"), 1, v); v = np.apply_along_axis(lambda r: np.convolve(np.pad(r, 4, mode="edge"), k, "valid"), 0, v)
    return np.clip(v / 150.0, 0.55, 1.12)


SHINES = {tuple(int(v) for v in c) for n in ("lamp", "flame") for c in np.asarray(E.DRESS[n])[1:]} | {tuple(int(E.TONES[c][i:i + 2], 16) for i in (1, 3, 5)) for c in "wye"}


def put(im, light, fig, x, y, warm=(1.0, 0.95, 0.88), glow=None):
    k = light[min(y, light.shape[0] - 1), min(x, light.shape[1] - 1)]
    for dy in range(-2, 3):                                                                                  # what is under them
        for dx in range(-6, 7):
            if (dx / 6.4) ** 2 + (dy / 2.4) ** 2 <= 1 and 0 <= y - 1 + dy < im.shape[0] and 0 <= x + dx < im.shape[1]: im[y - 1 + dy, x + dx] = im[y - 1 + dy, x + dx] * 0.70
    for (a, b), c in fig.items():
        if 0 <= y + a < im.shape[0] and 0 <= x + b < im.shape[1]: im[y + a, x + b] = c if glow and tuple(int(v) for v in c) in SHINES and a < -17 else np.clip(np.array(c, np.float32) * k * np.array(warm), 0, 255)


def titled(parts, k, gap=14, wide=None):
    """Rows of pictures, each with its words over it."""
    big = [Image.fromarray(np.clip(p, 0, 255).astype(np.uint8)).resize((p.shape[1] * k, p.shape[0] * k), 0) for (_, _, p) in parts]; w = max(b.width for b in big) + 2 * gap; f, g = ImageFont.truetype(FONT, 38), ImageFont.truetype(FONT.replace("-Bold", ""), 25)
    h = gap + sum(b.height + 96 + gap for b in big); im = Image.new("RGB", (w, h), (242, 236, 222)); d = ImageDraw.Draw(im); y = gap
    for (title, says, _), b in zip(parts, big): d.text((gap + 2, y), title, font=f, fill=(52, 40, 52)); d.text((gap + 2, y + 49), says, font=g, fill=(96, 80, 88)); im.paste(b, (gap, y + 90)); y += b.height + 96 + gap
    return im


SAID = dict(
    copper=(("A   The lamp", "A cap with a lamp that shines; leather, copper on the shoulders, a rope."), ("B   The candle", "Knud's kind of hat, a candle burning on it; a quilted jacket, a plate on the chest."), ("C   The mole", "A cap like a mole's head; a smith's apron, claws on the shoulders.")),
    steel=(("A   The visor", "A knight's helmet, its visor thrown up, a blue plume; plate over cream and blue."), ("B   The bear", "A helmet like a bear's head; mail, and a bear's skin over the shoulders."), ("C   The tower", "A helmet like a castle's tower with a flag on it; a red shield on the breast.")),
    bronze=(("A   The crest", "A helmet with a brush of red; a breastplate over blue, a short red cape."), ("B   The owl", "A helmet like an owl's head; a coat of scales like feathers, a blue sash."), ("C   The night watch", "A watchman's broad hat with a feather; a long green coat, bronze buttons.")))


GLOWS = dict(lampcap=dict(front=(0, -20, 26), side=(5, -20, 26), west=(-5, -20, 26)), candlehat={w: (0, -33, 24) for w in ("front", "side", "west", "back")})


def lit(im, spots):
    """What shines on them lights the floor round it, in flat steps; where two are near each other the stronger holds."""
    Y, X = np.mgrid[0:im.shape[0], 0:im.shape[1]]; most = np.zeros(im.shape[:2], np.float32)
    for (x, y, r) in spots: most = np.maximum(most, np.clip(1 - np.sqrt((X - x) ** 2 + ((Y - y) * 1.15) ** 2) / r, 0, 1))
    im *= 1 + (np.floor(most * 5) / 5 * 0.30)[..., None] * np.array((1.0, 0.86, 0.58), np.float32)


def sets(metal, room, out, k):
    """Each set: from before, from the side, from behind, walking, and using what the metal gives."""
    parts = []; use = {"copper": ("leaf", "spear", "hammer"), "bronze": ("leaf", "sickle", "hammer"), "steel": ("broad", "hammer", "spear")}[metal]; light = light_of(room); wide, high = 206, 53
    for r, (wears, (title, says)) in enumerate(zip(G.SETS[metal], SAID[metal])):
        x0, y0 = (20, 26, 23)[r], (52, 60, 56)[r]; im = room[y0:y0 + high, x0:x0 + wide].astype(np.float32).copy(); l = light[y0:y0 + high, x0:x0 + wide]; weapon = A.arm(use[r], metal)
        them = ((18, "front", "Stand", None, None), (46, "side", dict(step=0.12, beat=0.12), None, None), (74, "west", dict(step=0.6, beat=0.6), None, None), (102, "back", "Stand", None, None), (146, "front", "Blow2", weapon, 2), (180, "side", "Blow4", weapon, 4)); shine = GLOWS.get(wears[0], {})
        lit(im, [(x + shine[way][0], high - 9 + shine[way][1], shine[way][2]) for (x, way, *_) in them if way in shine])
        for (x, way, pose, held, at) in them: put(im, l, figure(way, pose, wears, held, at), x, high - 9, glow=shine.get(way))
        parts.append((title, says, im))
    titled(parts, k).save(out)


KINDS = (("Sword A", "leaf", "A leaf of a blade.", "Sweeps all before you."), ("Sword B", "broad", "Broad: your own drawing.", ""), ("Sword C", "sickle", "Bent like a sickle.", ""), ("Dagger", "dagger", "Quick and close.", "Twice as deep from behind."), ("Spear", "spear", "Far reach,", "through all in its line."),
         ("Hammer", "hammer", "Slow and heavy. Puts a", "creature off its attack."), ("Axe", "axe", "Your drawing. Fells", "a tree in two strokes."), ("Bow", "bow", "Shoots harder and farther", "than the wooden one."))


def arms(out, k=11):
    """Every weapon in both metals, in slots as the bag has them, and what each kind does."""
    cell, gap, left, top = 18 * k, 14, 430, 84; W, H_ = left + 2 * (cell + gap) + 6, top + len(KINDS) * (cell + gap) + 4; im = Image.new("RGB", (W, H_), (40, 37, 56)); d = ImageDraw.Draw(im); f, g = ImageFont.truetype(FONT, 34), ImageFont.truetype(FONT.replace("-Bold", ""), 26)
    for i, m in enumerate(("Copper", "Bronze")): d.text((left + i * (cell + gap) + cell // 2, top // 2), m, font=f, fill=((240, 160, 100), (236, 200, 116))[i], anchor="mm")
    for j, (name, shape, says, more) in enumerate(KINDS):
        y = top + j * (cell + gap); d.text((24, y + cell // 2 - 62), name, font=f, fill=(244, 236, 220)); d.text((24, y + cell // 2 - 14), says, font=g, fill=(184, 176, 190)); d.text((24, y + cell // 2 + 20), more, font=g, fill=(184, 176, 190))
        for i, m in enumerate(("copper", "bronze")):
            x = left + i * (cell + gap); d.rounded_rectangle((x, y, x + cell - 1, y + cell - 1), 10, fill=(62, 58, 84)); s = A.arm(shape, m); p = np.zeros((16, 16, 4), np.uint8); p[..., :3] = np.clip(s.rgb[:16, :16], 0, 255); p[..., 3] = s.on[:16, :16] * 255; q = Image.fromarray(p).resize((16 * k, 16 * k), 0); im.paste(q, (x + k, y + k), q)
    im.save(out)


if __name__ == "__main__":
    out, what = sys.argv[1], sys.argv[2]; more = dict(q.split("=") for q in sys.argv[3:]); k = int(more.get("times", 6))
    room = np.asarray(Image.open(more["floor"]).convert("RGB")) if "floor" in more else np.full((80, 210, 3), (128, 118, 140), np.uint8)
    arms(out) if what == "arms" else sets(what, room, out, k)
