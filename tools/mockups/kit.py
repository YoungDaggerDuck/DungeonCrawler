# A drawing kit for mock-ups of what the player builds: fences, walls and floors (22 December 2026). It holds no look of its
# own; look_fences.py and look_house.py do.
#
# A thing is drawn in the game's own view: a tile is sixteen pixels, the ground is seen from above and what stands is seen
# from the front, a pixel up the screen for each pixel of height. So a box shows its top (as deep as the box is) and under
# it its front (as high as the box is). Each piece says two things of itself: its pixels, and the space it fills (`fill`),
# from which the scene works out the shadow it casts, down and to the right, on the ground and on whatever is lower.
#
# Pixels are painted in tones of a ramp, never in shades worked out by blending, so what comes out is pixel art: few
# colours, in clean clusters. A ramp's dark end leans to violet and its light end to yellow.

import numpy as np
from PIL import Image, ImageDraw, ImageFont

TILE = 16


def hexc(s):
    s = s.lstrip("#")
    return np.array([int(s[i:i + 2], 16) for i in (0, 2, 4)], dtype=float)


def ramp(*hexes):
    return [hexc(c) for c in hexes]


def h(x, y, seed=0, salt=0):
    """A number from 0 to 1 that belongs to a place."""
    n = (int(x) * 374761393 + int(y) * 668265263 + int(seed) * 982451653 + int(salt) * 2147483647) & 0xFFFFFFFF
    n = ((n ^ (n >> 13)) * 1274126177) & 0xFFFFFFFF
    n = ((n ^ (n >> 16)) * 2246822519) & 0xFFFFFFFF
    return ((n ^ (n >> 15)) & 0xFFFFFF) / 0x1000000


class Sheet:
    """Pixels, some there and some not, about an origin: a pixel may lie at a negative place."""

    def __init__(self, w, high, ox=0, oy=0):
        self.rgb = np.zeros((high, w, 3))
        self.on = np.zeros((high, w), dtype=bool)
        self.ox, self.oy = ox, oy
        self.space = []  # x0, x1, y0, y1, z0, z1: what it fills, for its shadow

    def put(self, x, y, colour):
        X, Y = int(x) + self.ox, int(y) + self.oy
        if 0 <= X < self.on.shape[1] and 0 <= Y < self.on.shape[0]:
            self.rgb[Y, X] = colour
            self.on[Y, X] = True

    def get(self, x, y):
        X, Y = int(x) + self.ox, int(y) + self.oy
        if 0 <= X < self.on.shape[1] and 0 <= Y < self.on.shape[0] and self.on[Y, X]:
            return self.rgb[Y, X]
        return None

    def rows(self, x, y, rows, colours):
        """A picture written out: a letter to a pixel, '.' for none."""
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch != ".":
                    self.put(x + i, y + j, colours[ch])

    def tones(self, x, y, rows, tone):
        """The same in the tones of a ramp: '0' its darkest."""
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch != ".":
                    self.put(x + i, y + j, tone[int(ch)])

    def fill(self, x0, x1, y0, y1, z0, z1):
        """It fills the space from x0 to x1 (not in it), y0 to y1 on the ground, z0 to z1 up."""
        self.space.append((x0, x1, y0, y1, z0, z1))

    def lay(self, other, x, y):
        """Another sheet's pixels over this one's, its origin at (x, y) of this one's."""
        for Y, X in zip(*np.nonzero(other.on)):
            self.put(X - other.ox + x, Y - other.oy + y, other.rgb[Y, X])
        for (x0, x1, y0, y1, z0, z1) in other.space:
            self.space.append((x0 + x, x1 + x, y0 + y, y1 + y, z0, z1))


def box(sheet, x0, x1, y0, y1, z0, z1, front, top, solid=True):
    """
    A box standing on the ground from x0 to x1 and y0 to y1, from z0 up to z1. `front(u, v)` is the colour of its front,
    u from its left and v from its top; `top(u, v)` of its top, v from its far side. None leaves a pixel out.
    """
    for y in range(y0, y1):
        for x in range(x0, x1):
            c = top(x - x0, y - y0)
            if c is not None:
                sheet.put(x, y - z1, c)
    for z in range(z0, z1):
        for x in range(x0, x1):
            c = front(x - x0, z1 - 1 - z)
            if c is not None:
                sheet.put(x, y1 - 1 - z, c)
    if solid:
        sheet.fill(x0, x1, y0, y1, z0, z1)


class Scene:
    """A stretch of ground with things standing on it, drawn from the far side to the near, each casting its shadow."""

    HIGH = 30          # the tallest a shadow is cast from
    LEAN = (0.55, 0.32)  # how far a shadow runs right and down for each pixel of height

    def __init__(self, tw, th):
        self.w, self.h = tw * TILE, th * TILE
        self.tw, self.th = tw, th
        self.img = np.zeros((self.h, self.w, 3))
        self.things = []
        self.vox = np.zeros((self.HIGH, self.h, self.w), dtype=bool)

    def add(self, sheet, x, y, line, order=0, shadow=True):
        """A thing with its origin at (x, y), whose foot meets the ground at `line` down the screen."""
        self.things.append((line, order, len(self.things), sheet, x, y))
        if shadow:
            for (x0, x1, y0, y1, z0, z1) in sheet.space:
                X0, X1, Y0, Y1 = (max(0, int(v)) for v in (x0 + x, x1 + x, y0 + y, y1 + y))
                self.vox[int(z0):min(self.HIGH, int(z1)), Y0:Y1, X0:X1] = True

    def shadow(self):
        """Where on the ground a shadow falls."""
        s = np.zeros((self.h, self.w), dtype=bool)
        for z in range(self.HIGH):
            dx, dy = int(round((z + 1) * self.LEAN[0])), int(round((z + 1) * self.LEAN[1]))
            s[dy:, dx:] |= self.vox[z][:self.h - dy, :self.w - dx]
        return s

    def draw(self, shade):
        """The ground as it is, its shadows laid by `shade(rgb)`, then every thing in its order."""
        s = self.shadow()
        self.img[s] = shade(self.img[s])
        for (_, _, _, sheet, x, y) in sorted(self.things, key=lambda t: t[:3]):
            for Y, X in zip(*np.nonzero(sheet.on)):
                sx, sy = X - sheet.ox + x, Y - sheet.oy + y
                if 0 <= sx < self.w and 0 <= sy < self.h:
                    self.img[sy, sx] = sheet.rgb[Y, X]
        return self.img


def image(rgb, scale=1, on=None, back=None):
    a = np.clip(rgb, 0, 255).astype(np.uint8)
    if on is not None and back is None:
        a = np.dstack([a, on.astype(np.uint8) * 255])
    elif on is not None:
        a = np.where(on[..., None], a, np.asarray(back, dtype=np.uint8))
    im = Image.fromarray(a)
    return im.resize((im.width * scale, im.height * scale), 0) if scale > 1 else im


def words(im, x, y, text, size=15, fill="#f2e8d0", bold=True, anchor=None):
    name = "DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf"
    ImageDraw.Draw(im).text((x, y), text, font=ImageFont.truetype("/usr/share/fonts/truetype/dejavu/" + name, size), fill=fill, anchor=anchor)


# ---- The player as the game draws them now, for scale (FigureArt.cs, read from its own rows) ----

def player(path, facing="Front"):
    import re
    text = open(path).read()
    parts = {}
    for m in re.finditer(r"static readonly Part (\w+) = new\((\d+), (\d+),\s*\[(.*?)\]\);", text, re.S):
        parts[m.group(1)] = (int(m.group(2)), int(m.group(3)), re.findall(r'"([^"]*)"', m.group(4)))
    cloth = ramp("#1b2350", "#25448a", "#2f72b8", "#4aa6d8", "#8ed8ec")
    skin = ramp("#6a2f3e", "#a5544a", "#d5885f", "#f0b684", "#fbdcb0")
    leather = ramp("#2c1626", "#532a2c", "#82482e", "#ac6c3a", "#d39a54")
    flame = ramp("#7a1f2b", "#c8381f", "#f26a1c", "#fca62a", "#ffd95a", "#fff6c8")
    pal = dict(h=cloth[1], H=cloth[2], L=cloth[3], W=cloth[4], s=skin[3], S=skin[2], k=skin[1], e=leather[0], y=flame[3], Y=flame[4],
               o=flame[2], c=cloth[1], C=cloth[2], d=hexc("#1f2a5e"), b=leather[2], B=leather[3], p=leather[2], P=leather[3], q=leather[1],
               K=leather[1], j=hexc("#3e2028"))
    order = {"Front": ["LegsFront", "BodyFront", "ArmFrontLeft", "ArmFrontRight", "HeadFront"],
             "Side": ["LegsSide", "BodySide", "HeadSide", "ArmSide"],
             "Back": ["LegsFront", "BodyBack", "ArmFrontLeft", "ArmFrontRight", "HeadBack"]}[facing]
    s = Sheet(16, 24, 8, 22)
    for name in order:
        x, y, rows = parts[name]
        s.rows(x - 8, y - 22, rows, pal)
    s.fill(-4, 4, -3, 1, 0, 14)
    return s


# ---- What the game already has, read from its own generated tables, to stage a mock-up with ----

def drawn(path, table):
    """Every design of a table of ObjectArt.Trees.g.cs or ObjectArt.Foliage.g.cs, as a sheet whose origin is its foot."""
    import re
    text = open(path).read()
    body = text[text.index(" " + table + " ="):]
    body = body[:body.index("\n    ];")]
    out = []
    for m in re.finditer(r"new\(\[(.*?)\],\s*\[\n(.*?)\n\s*\],\s*\[(.*?)\]([^\n]*)", body, re.S):
        colours = {a: hexc(b) for a, b in re.findall(r"\('(.)', \"(#[0-9a-fA-F]{6})\"\)", m.group(1))}
        rows, ground = (re.findall(r'"([^"]*)"', m.group(k)) for k in (2, 3))
        nums = [int(v) for v in re.findall(r"-?\d+", m.group(4))]
        if len(nums) >= 2:
            ox, oy = nums[0], nums[1]
        else:                                       # a tree: its foot is the middle of the lowest row of bark
            low = max(j for j, r in enumerate(rows) if any(c.isupper() for c in r))
            bark = [i for i, c in enumerate(rows[low]) if c.isupper()]
            ox, oy = (bark[0] + bark[-1]) // 2, low
        s = Sheet(len(rows[0]) + 2, len(rows) + 2, ox, oy)
        for part in (ground, rows):
            s.rows(-ox, -oy, part, colours)
        out.append(s)
    return out


def torch(frame=0):
    f = ramp("#7a1f2b", "#c8381f", "#f26a1c", "#fca62a", "#ffd95a", "#fff6c8")
    w = ramp("#2e1a26", "#54302a", "#80492c", "#aa6a34")
    m = ramp("#222038", "#3e4263", "#68758f", "#9db0c0", "#d6e4ea")
    pal = dict(W=f[5], Y=f[4], y=f[3], o=f[2], r=f[1], b=w[1], B=w[2], l=w[3], n=m[1], m=m[2], M=m[3], G=m[4])
    s = Sheet(9, 20, 4, 17)
    s.rows(-3, -16, ["...y...", "..yYy..", "..yWy..", ".oyWyo.", ".oYWYo.", ".royor."], pal)
    s.rows(-3, -10, ["mGMMMmn", ".mMMmn.", "..mMn..", "..bBl..", "..bBl..", "..bBl..", "..bBl..", "..bBl..", "..bBl..", ".bbBll."], pal)
    s.fill(-1, 2, -2, 1, 0, 10)
    return s


def by_torchlight(img, torches, ambient=(0.13, 0.15, 0.27), warm=(1.12, 0.80, 0.50), reach=88):
    """The same scene at night: the dark of the cave, and a warm pool round each torch."""
    H, W = img.shape[:2]
    yy, xx = np.mgrid[0:H, 0:W]
    light = np.zeros((H, W))
    for (x, y) in torches:
        d = np.hypot(xx - x, (yy - y) * 1.15) / reach
        light = np.maximum(light, np.clip(1 - d, 0, 1) ** 1.35) + 0.25 * np.minimum(light, np.clip(1 - d, 0, 1) ** 1.35)
    light = np.clip(light * 1.15, 0, 1)[..., None]
    return img * (np.array(ambient) * (1 - light) + np.array(warm) * light)
