# Mock-ups of the meadow's grass, round 4: tiles (19 December 2026, 19:10 and 19:12, the owner: "we are not there! We need
# it more "tile-based"!! ... Really analyze! Maybe even start 1:1!! Our dark patches are fluid and weird - and grass still
# looks like static noise"; then "this I licensed to me! So don't stress - copy as needed!"; the picture is
# docs/art/licensed/02-grass.jpg).
#
# What the picture is made of, measured:
#   - Its light grass is ONE tile of sixteen pixels, repeated: the picture's own pattern repeats every 47 screen pixels
#     across and down (it is shown about three times its size). The texture reads as grass, not static, because it is the
#     same small weave everywhere, a rhythm the eye settles into.
#   - Its darker grass is a second tile, the same kind of weave in olive tones, laid in whole areas.
#   - Where the two meet the edge runs straight or at forty-five degrees, through the middles of tiles' sides: an area
#     is decided at the corners of tiles, not by a smooth field. A thin darker line runs along the light side of it.
#
# So: `derive()` rebuilds both tiles from the picture: it lays every repeat over the others and takes the middle value of
# each pixel (which drops the JPEG's noise and what lies on the grass), samples that at the picture's sixteen pixels a
# tile, and fits five tones. The tiles are written below as text. The meadow is laid from them: the light tile
# everywhere, the dark tile in areas decided at tile corners and cut along straight and diagonal lines, a line along
# their edge, a pebble in one tile of twenty. Six versions from that start.
#
#   python3 -I tools/mockups/look_grass4.py [out folder]          writes grass4-01-....png to grass4-06-....png and more
#   python3 -I tools/mockups/look_grass4.py --derive              prints the tiles again from the picture

import importlib.util
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))
PICTURE = os.path.join(ROOT, "docs", "art", "licensed", "02-grass.jpg")


def load_module(name):
    spec = importlib.util.spec_from_file_location(name, os.path.join(HERE, name + ".py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


g1 = load_module("look_grass")
h, field, hexc = g1.h, g1.field, g1.hexc
TILE, TW, TH, W, H, SCALE = g1.TILE, g1.TW, g1.TH, g1.W, g1.H, g1.SCALE

# ------------------------------------------------------------------------------------------------- from the picture

PERIOD = 47  # the picture's tile, in its own screen pixels


def derive():
    im = np.asarray(Image.open(PICTURE).convert("RGB")).astype(float)

    def median_tile(x0, y0, nx, ny):
        stack = [im[y0 + j * PERIOD:y0 + (j + 1) * PERIOD, x0 + i * PERIOD:x0 + (i + 1) * PERIOD]
                 for j in range(ny) for i in range(nx)]
        return np.median(np.stack(stack), axis=0)

    def sample(t, ox, oy):
        xs = [int(ox + (k + 0.5) * PERIOD / 16) % PERIOD for k in range(16)]
        ys = [int(oy + (k + 0.5) * PERIOD / 16) % PERIOD for k in range(16)]
        out = np.zeros((16, 16, 3))
        for j, y in enumerate(ys):
            for i, x in enumerate(xs):
                near = t[np.ix_([(y - 1) % PERIOD, y, (y + 1) % PERIOD], [(x - 1) % PERIOD, x, (x + 1) % PERIOD])]
                out[j, i] = near.reshape(-1, 3).mean(0) * 0.5 + t[y, x] * 0.5
        return out

    def tones(px, k=5, rounds=40):
        order = np.argsort(px.sum(1))
        c = np.array([px[order[int((i + 0.5) * len(px) / k)]] for i in range(k)])
        for _ in range(rounds):
            a = ((px[:, None] - c[None]) ** 2).sum(2).argmin(1)
            c = np.array([px[a == i].mean(0) if (a == i).any() else c[i] for i in range(k)])
        c = c[np.argsort(c.sum(1))]
        return c, ((px[:, None] - c[None]) ** 2).sum(2).argmin(1)

    out = {}
    for name, box in (("light", (230, 125, 4, 3)), ("dark", (440, 430, 4, 2))):
        s = sample(median_tile(*box), 2, 0)  # the art pixels' grid sits two screen pixels in (sharpest there)
        c, a = tones(s.reshape(-1, 3))
        out[name] = (["#%02x%02x%02x" % tuple(int(v) for v in cc) for cc in c],
                     ["".join(str(v) for v in row) for row in a.reshape(16, 16)])
    return out


# The tiles as derived (python3 -I tools/mockups/look_grass4.py --derive prints them again).
LIGHT_TONES = ["#88a82c", "#98b937", "#a9c93f", "#bdda49", "#d4f05b"]
LIGHT = [
    "1122022042020242", "4324042024022203", "2222422224222024", "2201422102243024",
    "2430224020224122", "2240222042214122", "2142222242432102", "4222242402242023",
    "3224234230141024", "2013420142111114", "2201201221014322", "2102222422202342",
    "2432434222202422", "1242242222422420", "0142141102241034", "0120112020130241",
]
DARK_TONES = ["#5f842a", "#6b9132", "#739b30", "#83ad3a", "#92bd46"]
DARK = [
    "4024202432243222", "4222102430124301", "2011222211114322", "2201424212012224",
    "3202242223204322", "2242241012332432", "0124201432332431", "1014014322321430",
    "3202014322231220", "2401110233131321", "1424201432220100", "1222201223311110",
    "1420242432321120", "3221024221330140", "3242114212430331", "0124012233221434",
]
# The same tiles in our meadow's own greens (the trees', a little deeper and cooler than the picture's yellow green).
OUR_LIGHT = ["#4f8a2c", "#5d9a32", "#6eac38", "#84c044", "#a2d656"]
OUR_DARK = ["#356a26", "#3f772a", "#48822c", "#559034", "#64a03c"]


# Earth for the bare patches, the meadow's own (EARTH in look_foliage): a body, clods of light where the grass tile has its
# brightest marks, specks of shade where it has its darkest, so it is of the same hand.
EARTH_TONES = ["#4a3628", "#5d4433", "#6e523c", "#7c5e45", "#946f50"]


def earth_tile():
    t = grid(LIGHT)
    e = np.full((16, 16), 2)
    e[t == 4] = 3
    e[t == 0] = 1
    for y in range(16):
        for x in range(16):
            if t[y, x] == 4 and y > 0 and t[y - 1, x] == 4:
                e[y - 1, x] = 4  # a clod catching the light on its top
            if t[y, x] == 0 and h(x, y, 5) < 0.4:
                e[y, x] = 0
    return e


def grid(rows):
    return np.array([[int(c) for c in r] for r in rows])


def variants(tile, n, seed):
    """`n` designs of a tile that meet any other along every side as the tile does: each moves a few of its inner light
    marks a pixel aside, so the eye finds a rhythm, not a print."""
    out = [tile]
    for d in range(1, n):
        t = tile.copy()
        for k in range(5):
            y = 3 + int(h(d, k, seed, 1) * 10)
            x = 3 + int(h(d, k, seed, 2) * 10)
            if t[y, x] >= 3:
                step = 1 if h(d, k, seed, 3) < 0.5 else -1
                t[y, x], t[y, x + step] = t[y, x + step], t[y, x]
        out.append(t)
    return out


# ---------------------------------------------------------------------------------------------------- the meadow

def dark_corners(v, seed):
    """Whether each corner of a tile is in the darker grass: a slow field, read at the corners alone."""
    c = np.zeros((TH + 1, TW + 1), dtype=bool)
    for j in range(TH + 1):
        for i in range(TW + 1):
            p = field(i, j, v["scale"], seed + 1) + 0.4 * field(i, j, v["scale"] / 2.5, seed + 2)
            c[j, i] = p > v["cut"]
    # a corner alone makes a small diamond, which reads as a mark, not a patch: none alone
    lone = c.copy()
    for j in range(TH + 1):
        for i in range(TW + 1):
            if c[j, i] and not any(0 <= j + dj <= TH and 0 <= i + di <= TW and c[j + dj, i + di]
                                   for dj, di in ((0, 1), (0, -1), (1, 0), (-1, 0))):
                lone[j, i] = False
    return lone


def dark_at(c, tx, ty, u, w, rounded=False):
    """Whether the pixel at (u, w) in a tile (0 to 1 across and down) lies in the darker grass, its tile's corners as
    they are: cut along straight lines through the middles of the sides, or at forty-five degrees across a corner."""
    tl, tr, bl, br = (bool(c[ty, tx]), bool(c[ty, tx + 1]), bool(c[ty + 1, tx]), bool(c[ty + 1, tx + 1]))
    n = int(tl) + int(tr) + int(bl) + int(br)
    if n == 0:
        return False
    if n == 4:
        return True

    def corner(du, dw):  # within the triangle (or quarter circle) of a corner
        if rounded:
            return du * du + dw * dw < 0.25
        return du + dw < 0.5
    near = {"tl": corner(u, w), "tr": corner(1 - u, w), "bl": corner(u, 1 - w), "br": corner(1 - u, 1 - w)}
    if n == 1:
        k = "tl" if tl else "tr" if tr else "bl" if bl else "br"
        return near[k]
    if n == 3:
        k = "tl" if not tl else "tr" if not tr else "bl" if not bl else "br"
        return not near[k]
    if tl and tr:
        return w < 0.5
    if bl and br:
        return w >= 0.5
    if tl and bl:
        return u < 0.5
    if tr and br:
        return u >= 0.5
    # two corners across from each other: each its own triangle
    return (tl and near["tl"]) or (br and near["br"]) or (tr and near["tr"]) or (bl and near["bl"])


def ground(v, seed=12):
    light_tones = [hexc(c) for c in v["light"]]
    dark_tones = [hexc(c) for c in v["dark"]]
    lights = variants(grid(LIGHT), v.get("designs", 1), seed)
    darks = variants(grid(DARK), v.get("designs", 1), seed + 9)
    c = dark_corners(v, seed)
    dark = np.zeros((H, W), dtype=bool)
    img = np.zeros((H, W, 3))
    for ty in range(TH):
        for tx in range(TW):
            d = int(h(tx, ty, seed, 5) * len(lights))
            lt, dt = lights[d], darks[d]
            for y in range(TILE):
                for x in range(TILE):
                    is_dark = dark_at(c, tx, ty, (x + 0.5) / TILE, (y + 0.5) / TILE, v.get("rounded", False))
                    dark[ty * TILE + y, tx * TILE + x] = is_dark
                    img[ty * TILE + y, tx * TILE + x] = dark_tones[dt[y, x]] if is_dark else light_tones[lt[y, x]]
    # bare earth: areas of their own, rarer, decided at tile corners as the dark grass is; the grass hangs over their edge
    if v.get("earth"):
        ev = dict(scale=v["earth"][0], cut=v["earth"][1])
        ec = dark_corners(ev, seed + 70)
        et = earth_tile()
        earth_tones = [hexc(c) for c in EARTH_TONES]
        bare = np.zeros((H, W), dtype=bool)
        for ty in range(TH):
            for tx in range(TW):
                for y in range(TILE):
                    for x in range(TILE):
                        if dark_at(ec, tx, ty, (x + 0.5) / TILE, (y + 0.5) / TILE):
                            bare[ty * TILE + y, tx * TILE + x] = True
        for y in range(H):
            for x in range(W):
                if not bare[y, x]:
                    continue
                img[y, x] = earth_tones[et[y % TILE, x % TILE]]
                dark[y, x] = False
        # the grass's bright blades over the edge, and a line of shade on the earth under it
        for y in range(H):
            for x in range(W):
                if not bare[y, x]:
                    continue
                near_grass = [(nx, ny) for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1), (x - 2, y), (x + 2, y), (x, y - 2), (x, y + 2))
                              if 0 <= nx < W and 0 <= ny < H and not bare[ny, nx]]
                if not near_grass:
                    continue
                lt = lights[0][y % TILE, x % TILE]
                touching = any(abs(nx - x) + abs(ny - y) == 1 for nx, ny in near_grass)
                if lt >= 3 and h(x, y, seed, 34) < 0.75:
                    img[y, x] = light_tones[lt]
                elif touching:
                    img[y, x] = earth_tones[0]
        dark &= ~bare
    # the fringe: within two pixels of an edge the light grass's bright blades stand into the dark, and the dark grass's
    # gaps show into the light, so the edge keeps its straight or diagonal way but is made of grass, not ruled
    if v.get("fringe", True):
        near = np.zeros((H, W), dtype=bool)
        for dy in range(-2, 3):
            for dx in range(-2, 3):
                if abs(dx) + abs(dy) <= 2:
                    near |= np.roll(np.roll(dark, dy, 0), dx, 1) != dark
        for y in range(H):
            for x in range(W):
                if not near[y, x]:
                    continue
                lt = lights[0][y % TILE, x % TILE]
                dt = darks[0][y % TILE, x % TILE]
                if dark[y, x] and lt >= 3:
                    img[y, x] = light_tones[lt]
                elif not dark[y, x] and dt <= 1 and h(x, y, seed, 33) < 0.6:
                    img[y, x] = dark_tones[dt]
    # the line along the light side of every edge
    if v.get("line", False):
        line = hexc(v["light"][0]) * 0.86
        for y in range(H):
            for x in range(W):
                if not dark[y, x]:
                    for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                        if 0 <= nx < W and 0 <= ny < H and dark[ny, nx]:
                            img[y, x] = line
                            break
    # pebbles: one tile in twenty (not in the game: round 5 sets them aside)
    for ty in range(TH if v.get("pebbles", True) else 0):
        for tx in range(TW):
            if h(tx, ty, seed, 90) < 0.05:
                pb = g1.PEBBLES[int(h(tx, ty, seed, 91) * len(g1.PEBBLES))]
                ox = tx * TILE + 3 + int(h(tx, ty, seed, 92) * 8)
                oy = ty * TILE + 4 + int(h(tx, ty, seed, 93) * 8)
                for y, row in enumerate(pb):
                    for x, ch in enumerate(row):
                        if ch != ".":
                            img[oy + y, ox + x] = g1.STONE[ch]
                tones = dark_tones if dark[oy, ox] else light_tones
                for x in range(-1, len(pb[0]) + 1):
                    Y, X = oy + len(pb), ox + x
                    if 0 <= X < W and Y < H:
                        img[Y, X] = tones[0] * 0.92
    return img


VERSIONS = [
    dict(name="one-to-one", light=LIGHT_TONES, dark=DARK_TONES, scale=5, cut=1.05),
    dict(name="our-greens", light=OUR_LIGHT, dark=OUR_DARK, scale=5, cut=1.05),
    dict(name="four-designs", light=LIGHT_TONES, dark=DARK_TONES, scale=5, cut=1.05, designs=4),
    dict(name="ruled-edges", light=LIGHT_TONES, dark=DARK_TONES, scale=5, cut=1.05, fringe=False, line=True),
    dict(name="more-dark", light=LIGHT_TONES, dark=DARK_TONES, scale=6, cut=0.92),
    dict(name="rounded-edges", light=LIGHT_TONES, dark=DARK_TONES, scale=5, cut=1.05, rounded=True),
    dict(name="standard-with-earth", light=LIGHT_TONES, dark=DARK_TONES, scale=5, cut=1.05, designs=4, earth=(3.5, 1.22)),
]


def tiles_sheet(folder):
    """The two tiles on their own, large, and each repeated three by three."""
    S = 12
    out = Image.new("RGB", (16 * S * 2 + 48 * 6 * 2 + 60, 48 * 6 + 20), (24, 36, 30))
    for k, (rows, tones) in enumerate(((LIGHT, LIGHT_TONES), (DARK, DARK_TONES))):
        tile = np.array([hexc(c) for c in tones])[grid(rows)]
        one = Image.fromarray(tile.astype(np.uint8)).resize((16 * S, 16 * S), Image.NEAREST)
        rep = Image.fromarray(np.tile(tile, (3, 3, 1)).astype(np.uint8)).resize((48 * 6, 48 * 6), Image.NEAREST)
        out.paste(one, (10 + k * (16 * S + 48 * 6 + 20), 10))
        out.paste(rep, (10 + k * (16 * S + 48 * 6 + 20) + 16 * S + 10, 10))
    out.save(os.path.join(folder, "grass4-tiles.png"))


def main(folder):
    os.makedirs(folder, exist_ok=True)
    try:
        font = ImageFont.load_default(size=26)
    except TypeError:
        font = ImageFont.load_default()
    tiles_sheet(folder)
    crops = []
    for i, v in enumerate(VERSIONS):
        g1.ground = lambda _v, v=v: ground(v)
        img = np.clip(g1.scene(v), 0, 255).astype(np.uint8)
        big = Image.fromarray(img).resize((W * SCALE, H * SCALE), Image.NEAREST)
        draw = ImageDraw.Draw(big)
        draw.rectangle((0, 0, 340, 44), fill=(24, 36, 30))
        draw.text((12, 8), f"{i + 1}  {v['name']}", fill=(240, 244, 232), font=font)
        big.save(os.path.join(folder, f"grass4-{i + 1:02d}-{v['name']}.png"))
        if i == 0:
            big.crop((480, 160, 1040, 720)).save(os.path.join(folder, "grass4-close-up.png"))
        crops.append(big.crop((W * SCALE // 4, H * SCALE // 4, W * SCALE * 3 // 4, H * SCALE * 3 // 4)))
    sheet = Image.new("RGB", (crops[0].width * 2, crops[0].height * 3))
    for i, c in enumerate(crops):
        sheet.paste(c, ((i % 2) * c.width, (i // 2) * c.height))
        ImageDraw.Draw(sheet).text(((i % 2) * c.width + 10, (i // 2) * c.height + 8), f"{i + 1} {VERSIONS[i]['name']}",
                                   fill=(240, 244, 232), font=font, stroke_width=3, stroke_fill=(24, 36, 30))
    sheet.save(os.path.join(folder, "grass4-all.png"))
    print(f"look_grass4: {len(VERSIONS)} versions")


if __name__ == "__main__":
    if "--derive" in sys.argv:
        for name, (tones, rows) in derive().items():
            print(name, tones)
            print("\n".join(rows))
    else:
        args = [a for a in sys.argv[1:] if not a.startswith("--")]
        main(args[0] if args else os.path.join("build", "mockups", "grass"))
