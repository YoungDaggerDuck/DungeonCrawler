# Writes the Blushgrove into the game, from the mock-up the owner approved on 23 December 2026 ("This is so fucking good! ... Besides that it is perfect!!"):
#
#   src/Game.Sim/Content/BlushgrovePlan.cs       the place as a map: its ground and rock, what lies on the ground tile by tile, what stands there, and where everything is that one can use
#   src/Game.Client/Art/GrovePatches.g.cs        what lies on the ground, a picture to a tile: stones to step on, the shores with their moss and pebbles, the floors of the house and its walls, the mats, the bridge
#   src/Game.Client/Art/GroveDrawings.g.cs       what stands there and what moves
#
# blushgrove.py and the files it is made of draw them. Run from the repository's root:
#   python3 -W ignore tools/mockups/export_grove.py [plan | patches | drawings]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import blushgrove as BG  # noqa: E402
import blushgrove_film as BF  # noqa: E402
import cozy as C  # noqa: E402
import garden as G  # noqa: E402
import greenery as N  # noqa: E402
import leafy  # noqa: E402
import lively as V  # noqa: E402
import tearoom as R  # noqa: E402
import teahouse as T  # noqa: E402
import fox as FX  # noqa: E402
import waterfall as WF  # noqa: E402
from export_temple import LETTERS  # noqa: E402
from kit import Sheet  # noqa: E402

F = np.float32
HEAD = "// Written by tools/mockups/export_grove.py from the mock-up the owner approved (23 December 2026). Never edited by hand: change the\n// mock-ups and run the script again. "
TEA_FOOT = 7                                                                      # ObjectArt.GroveTeaFoot
X0, Y0, X1, Y1 = 3, 4, 77, 56                                                   # the tiles of the mock-up that are the place, its rim of rock with it
SIGNS = LETTERS.replace(",", "").replace("%", "").replace("~", "").replace("|", "").replace("{", "").replace("}", "")
MOST = 255                                                                      # how many pieces one kind of tile can tell apart by its state


def label(s, name): s.label = name; return s


class Kept(BG.Blushgrove):
    """The place, and a list of all it stood up while it was being made."""
    def __init__(self): self.stood = []; super().__init__()

    def stand(self, s, x, y, line=None, shadow=True, cushioned=False): self.stood.append((s, float(x), float(y), float(y - 7 if cushioned else y if line is None else line), shadow)); super().stand(s, x, y, line, shadow, cushioned)


def tagged():
    """Every plant says what it is."""
    of, bush = N.of, leafy.bush
    N.of = lambda kind, v: label(of(kind, v), (kind, v)); leafy.bush = lambda v: label(bush(v), ("Bush", v))


# ------------------------------------------------------------------------------------------------------------ colours

def few(colours, most):
    """So many colours that stand for all of `colours`, each many times as it is seen: the nearest pair by nearest pair made one, the lighter weight giving way."""
    c, n = np.unique(np.round(colours).astype(int), axis=0, return_counts=True); c = c.astype(float); n = n.astype(float)
    while len(c) > most:
        d = ((c[:, None] - c[None]) ** 2 @ np.array([0.30, 0.55, 0.15])) * np.minimum(n[:, None], n[None]) ** 0.35; d[np.arange(len(c)), np.arange(len(c))] = 1e18; i, j = np.unravel_index(int(np.argmin(d)), d.shape); w = n[i] + n[j]; c[i] = (c[i] * n[i] + c[j] * n[j]) / w; n[i] = w; c, n = np.delete(c, j, 0), np.delete(n, j)
    return np.clip(np.round(c), 0, 255)


def nearest(palette, rgb): d = ((np.asarray(rgb, float)[:, None] - palette[None]) ** 2 @ np.array([0.30, 0.55, 0.15])); return np.argmin(d, 1), np.sqrt(d.min(1))


def tones(palette): return " ".join(SIGNS[k] + "%02x%02x%02x" % tuple(int(v) for v in c) for k, c in enumerate(palette))


# ------------------------------------------------------------------------------------------------------------ what lies on the ground

class Laid:
    """A picture of the whole ground that says of each pixel: nothing, a colour, shade, water, or land where one would look for water."""
    def __init__(self, p): self.H, self.W = p.H, p.W; self.mark = np.full((p.H, p.W), ".", "<U1"); self.rgb = np.zeros((p.H, p.W, 3), F)
    def put(self, m, rgb): self.rgb[m] = rgb[m]; self.mark[m] = "#"
    def shade(self, m): self.mark[m & (self.mark == ".")] = "%"
    def tile(self, x, y): q = (slice(y * 16, y * 16 + 16), slice(x * 16, x * 16 + 16)); return self.mark[q], self.rgb[q]


def twice(p, paint):
    """What a painting does to the ground, told by painting it on two plain grounds: its own colours, where they are, and where it only darkens."""
    a, b = (np.full((p.H, p.W, 3), c, F) for c in (100.0, 200.0)); paint(a); paint(b); own = np.abs(a - b).max(2) < 1e-3; f = a.min(2) / 100.0; return a, own, ~own & (f < 0.90)


def ground(p):
    """All that lies on the grass and at the waters."""
    X, Y = p.xx.astype(F), p.yy.astype(F); out = Laid(p); floor = p.floor; wet = (p.S > 0) | (p.Q > 0); free = floor & ~wet & ~p.built
    # the tea garden's earth, about the feet of the rows where the game has them: so many pixels north of their tiles' south edge
    for (x, y, n) in BG.TEA: e, earth = G.tea_bed(X, Y, x, (int((y - 1) // 16) + 1) * 16 - TEA_FOOT, n); out.put(e & floor, earth)
    def slabs(img): p.stone_ = np.zeros((p.H, p.W), bool); p.slabs(img, free)
    a, own, dark = twice(p, slabs); out.shade(dark); out.put(own, a); a, own, dark = twice(p, lambda img: p.ring(img, X, Y)); out.shade(dark); out.put(own, a)
    def shores(img): p.pool, p.bath = p.S > 0, p.Q > 0; p.shores(img, floor, X, Y)
    a, own, dark = twice(p, shores); water = p.pool | p.bath; out.shade(dark & ~water); out.put(own & ~water, a); out.shore = own | dark
    # the mats under the old cherry, and what lies on them, just as they are
    x0, y0 = BG.TABLE[0] - 64, BG.TABLE[1] - 50; m = np.zeros((p.H, p.W), bool); m[y0 + 2:y0 + 66, x0 + 2:x0 + 131] = True; out.shade(m); m[:] = False; m[y0:y0 + 64, x0:x0 + 128] = True; out.put(m, p.img); out.mats = m
    out.put(p.step, p.img); out.mark[water & ~p.step] = "~"; out.put(p.deck, p.wood); return out


def pieces(p, out):
    """Tile by tile, each into the list it belongs to: (list, x, y) -> its letters' source."""
    lists = dict(path=[], bank=[], shore=[], spring=[], room=[], mats=[], bridge=[], step=[]); tile_wet = p.pond_; tile_warm = p.warm_
    for y in range(p.H // 16):
        for x in range(p.W // 16):
            if not (X0 <= x < X1 and Y0 <= y < Y1): continue
            mark, rgb = out.tile(x, y); q = (slice(y * 16, y * 16 + 16), slice(x * 16, x * 16 + 16)); k = ground_of(p, x, y)
            if k == "r": lists["room"].append((x, y, np.full((16, 16), "#"), p.img[q])); continue
            if k == "#": continue
            if k in "wsby":
                m = mark.copy(); m[(m == ".") | (m == "%")] = ","; m[m == "~"] = "."
                if (m != ".").any(): lists[{"w": "shore", "s": "spring", "b": "bridge", "y": "step"}[k]].append((x, y, m, rgb))
            elif (mark != ".").any(): lists["mats" if out.mats[q].mean() > 0.5 else "bank" if out.shore[q].any() else "path"].append((x, y, mark, rgb))
    rail = lambda q: p.deck[q[1] * 16:q[1] * 16 + 16, q[0] * 16:q[0] * 16 + 16].any(); lists["shore"].sort(key=rail); lists["rails"] = int(sum(map(rail, lists["shore"]))); return lists


def ground_of(p, x, y):
    """The letter of a tile's ground in the plan."""
    i, j = x - BG.HOME[0], y - BG.HOME[1]
    if (i, j) in p.home.walls: return "#"
    if (i, j) in p.home.floors: return "r"
    c = p.map[y][x]
    if c not in "^*": return "k"
    if p.pond_[y, x]:
        if x in (59, 60) and 27 <= y <= 37: return "b"
        if p.step[y * 16:y * 16 + 16, x * 16:x * 16 + 16].mean() > 0.3: return "y"
        return "w"
    if p.warm_[y, x]: return "s"
    return c


def written(name, items, most=len(SIGNS), high=16, note=""):
    """A list of pieces as C#: one string to a tile, all of one palette."""
    own = np.concatenate([rgb[m == "#"] for _, _, m, rgb in items]) if items else np.zeros((0, 3)); pal = few(own, most); worst = 0.0; out = [f"    /// <summary>{note}</summary>", f"    public static readonly string[] {name} =", "    ["]
    for (x, y, m, rgb) in items:
        text = m.copy(); q = m == "#"
        if q.any(): i, d = nearest(pal, rgb[q]); text[q] = np.array(list(SIGNS))[i]; worst = max(worst, float(np.percentile(d, 99)))
        out.append('        "%s",' % "".join(text.reshape(-1)))
    print("%-10s %4d pieces, %3d colours, off by %.1f at the most" % (name, len(items), len(pal), worst)); return out + ["    ];", f'    public const string {name}Tones = "{tones(pal)}";', ""]


def walls(p):
    """The walls of the house, a piece of 16 by 24 to a tile, as every wall of the game is drawn: eight rows of its top over its face, or its top alone where a wall stands south of it."""
    out = []; W = p.home; full = np.zeros((p.H, p.W, 3), F); on = np.zeros((p.H, p.W), bool)
    for (s, mid, foot, g, gi) in W.rows: a, b = np.nonzero(s.on); v, u = a - s.oy, b - s.ox + mid; full[v, u], on[v, u] = s.rgb[a, b], True
    for (i, j) in sorted(W.walls, key=lambda q: (q[1], q[0])):
        x, y = (BG.HOME[0] + i) * 16, (BG.HOME[1] + j) * 16; q = (slice(y - 8, y + 16), slice(x, x + 16)); m = np.where(on[q], "#", ".")
        if (i, j + 1) in W.walls: m[16:] = "."
        out.append((BG.HOME[0] + i, BG.HOME[1] + j, m, full[q]))
    return out


def patches(p, lists, wall):
    out = [HEAD + "ObjectArt.Grove.cs and TerrainPainter.Patches.cs say what each is.", "", "namespace Game.Art;", "", "static class GrovePatches", "{"]
    out += written("Path", lists["path"], note="What lies on the grass, a tile each: '.' the grass itself, '%' its shade.") + written("Bank", lists["bank"], note="And at the waters: '~' is water that comes into the tile.") + written("Shore", lists["spring"] + lists["shore"], note="What lies in a tile of water: '.' the water, ',' the land beside it.") + [f"    /// <summary>From this one on they are the bridge's rails, which stand in the water: it is as deep under them as beside them.</summary>", f"    public const int RailsFrom = {len(lists['spring']) + len(lists['shore']) - lists['rails']};", ""] + written("Room", lists["room"], note="The floors of the tea house, the shade of what stands there with them.") + written("Mats", lists["mats"], note="The mats under the old cherry.") + written("Bridge", lists["bridge"], 40, note="The bridge.") + written("Step", lists["step"], 40, note="Stones to step over the brook on.") + written("Walls", wall, len(SIGNS), 24, note="The walls of the tea house: sixteen by twenty-four, eight rows of the top over the face.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/GrovePatches.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


# ------------------------------------------------------------------------------------------------------------ what stands there

# In the order blushgrove.py stands them up: what each is called, and which of the ground it stops feet on, in pixels from its foot (across from and to, down from and to). None: one walks over it, or behind it.
INDOORS = [("Kitchen", (-21, 21, -14, 0)), ("Barrel", (-8, 8, -10, 0)), ("Sack", (-8, 8, -8, 0)), ("Oranges", (-8, 8, -8, 0)), ("Shelf", (-28, 28, -14, 0)), ("Fern", (-7, 7, -9, 0)), ("Drawers", (-17, 17, -14, 0)), ("Counter", (-33, 33, -14, 0)), ("Cushion1", None), ("Cushion2", None), ("Rocker", (-9, 9, -12, 0)), ("Wool", (-7, 7, -9, 0)), ("Vase", (-6, 6, -9, 0)),
           ("Slippers", None), ("Clogs", None), ("Logs", (-16, 16, -10, 0)), ("Books", (-15, 15, -12, 0)), ("Bed", (-14, 14, -40, 0)), ("BedLamp", (-6, 6, -9, 0)), ("Trunk", (-15, 15, -11, 0)), ("Flowers0", None), ("Flowers1", None), ("Flowers2", None), ("Flowers3", None)]
OUTDOORS = [("Tray", (-17, 17, -17, 0)), ("Tray", (-17, 17, -17, 0)), ("TeaBasket", (-8, 8, -8, 0)), ("Towels", (-32, 32, -8, 0)), ("Tubs", (-16, 16, -11, 0)), ("Sign", (-13, 13, -9, 0)), ("Firewood", (-16, 16, -10, 0)), ("Cabbages", (-20, 20, -28, 0)), ("Carrots", (-20, 20, -28, 0)), ("Stump", (-9, 9, -11, 0)), ("Bucket", (-8, 8, -10, 0)), ("Hydrangea", (-7, 7, -9, 0)),
            ("Bench", (-18, 18, -10, 0)), ("Boat", None), ("Parasol", (-14, 14, -12, 0)), ("SeatRose", (-7, 7, -9, 0)), ("SeatTeal", (-7, 7, -9, 0))]


def covered(x, y, rect):
    """The tiles whose ground a thing stands on, for the most part."""
    a, b, c, d = rect; x0, x1, y0, y1 = x + a, x + b, y + c, y + d; out = []
    for ty in range(int((y0) // 16), int((y1 - 0.01) // 16) + 1):
        for tx in range(int(x0 // 16), int((x1 - 0.01) // 16) + 1):
            w = min(x1, tx * 16 + 16) - max(x0, tx * 16); h_ = min(y1, ty * 16 + 16) - max(y0, ty * 16)
            if (w > 6.5 or w > 0.62 * (x1 - x0)) and (h_ > 4.5 or h_ > 0.6 * (y1 - y0)): out.append((tx, ty))
    return out


class Stands:
    """What stands, tile by tile: the tile a picture is drawn from, the tiles that only stop feet, and the pictures themselves, each but once."""
    def __init__(self): self.sets, self.taken, self.stop, self.pictures = {}, {}, set(), {}

    def free(self, x, y, near):
        for q in near:
            if q not in self.taken: return q
        for r in range(0, 4):
            for b in range(-r, r + 1):
                for a in range(-r, r + 1):
                    if (x + a, y + b) not in self.taken and (x + a, y + b) not in self.stop: return x + a, y + b
        raise SystemExit("no room for a thing at %d, %d" % (x, y))

    def picture(self, group, name, s, x, y, line, tile, glow=None, cast=True):
        """The picture of a thing, its foot told from the tile it is drawn from: its place in its group's list."""
        o = Sheet(s.on.shape[1], s.on.shape[0], s.ox + tile[0] * 16 + 8 - int(round(x)), s.oy + (tile[1] + 1) * 16 - int(round(y))); o.on[:], o.rgb[:] = s.on, np.clip(s.rgb, 0, 255); g = glow if glow is not None and glow.on.any() else None; back = (tile[1] + 1) * 16 - int(round(line)); key = (o.on.tobytes(), np.round(o.rgb).astype(int).tobytes(), o.ox, o.oy, back, g is not None, cast); L = self.pictures.setdefault(group, []); K = [q[0] for q in L]
        if key in K: return K.index(key)
        L.append((key, name, o, g, back, cast)); return len(L) - 1

    def add(self, kind, group, name, s, x, y, line=None, rect=None, glow=None, cast=True, state=None, at=None):
        """A thing onto the map. `kind` the tile it is, `group` the list its picture goes into; with `at` its own tile is said."""
        cover = covered(x, y, rect) if rect else []; line = y if line is None else line; tile = at or self.free(int(x // 16), int((y - 1) // 16), cover or [(int(x // 16), int((y - 1) // 16))]); k = self.picture(group, name, s, x, y, line, tile, glow, cast); self.taken[tile] = kind; self.sets.setdefault(kind, []).append((*tile, k if state is None else state)); self.stop |= {q for q in cover if q != tile}
        if rect: self.stop.add(tile)
        return tile


def standing(p):
    S = Stands(); st = p.stood; n = 0
    def take(k):
        nonlocal n
        q = st[n:n + k]; n += k; return q
    for (s, x, y, line, _), (name, rect) in zip(take(len(INDOORS)), INDOORS): S.add("grove-thing" if rect else "grove-bit", "Things", name, s, x, y, line, rect, cast=False)
    (s, x, y, line, _), = take(1); S.add("grove-thing", "Things", "Table", s, x, y, line, (-26, 26, -27, 0), cast=False)
    for (s, x, y, line, _) in take(len(p.boulders)): S.add("grove-boulder", "Boulders", "Boulder", s, x, y, line, (-7, 7, -12, 0))
    for (s, x, y, line, _), q in zip(take(len(WF.STONES)), WF.STONES):
        if q[7] is None: S.add("grove-boulder", "Boulders", "Boulder", s, x, y, line, (-7, 7, -12, 0))
    S.fall = [(s, x - BG.SOURCE[0], y - BG.SOURCE[1], line - BG.SOURCE[1]) for (s, x, y, line, _), q in zip(st[n - len(WF.STONES):n], WF.STONES) if q[7] is not None]
    for (s, x, y, line, _), name in zip(take(3), ("MatCushion0", "MatCushion2", "MatCushion1")): S.add("grove-bit", "Things", name, s, x, y, line, None, cast=False)
    for (s, x, y, line, _) in take(3):
        t = S.add("grove-thing", "Things", "Gate", s, x, y, line, None, at=(int((x - 24) // 16), int((y - 3) // 16))); S.stop |= {t, (int((x + 24) // 16), int((y - 3) // 16))}
    (s, x, y, line, _), = take(1); S.add("grove-thing", "Things", "Shrine", s, x, y, line, (-34, 34, -32, 0)); take(1)
    for (s, x, y, line, _) in take(2): S.add("grove-thing", "Things", "StoneFox", s, x, y, line, (-10, 10, -13, 0))
    for (s, x, y, line, _), (name, rect) in zip(take(len(OUTDOORS)), OUTDOORS): S.add("grove-thing" if rect else "grove-bit", "Things", name, s, x, y, line, rect)
    S.poles = take(len(BG.POLES)); S.fence = [(int(x // 16), int((y - 1) // 16)) for (_, x, y, _, _) in st[n:]]; S.fence[S.fence.index((9, 27))] = (8, 27)                     # the gap in it is where one can get past the beds
    return S


# ------------------------------------------------------------------------------------------------------------ pictures

LET = LETTERS                                                                   # the letters a Drawing is written in; a blank is a pixel taken away (a frame of something that moves)


def picture(name, s, glow=None, box=None, note="", most=88, less=None):
    """One picture as C#: its foot, its rows, its colours, which letters shine. `less` where a pixel of the picture it is laid over is taken away."""
    on = s.on if less is None else s.on | less; ys, xs = np.nonzero(on)
    if len(ys) == 0: ys, xs = np.array([0]), np.array([0])
    x0, y0, x1, y1 = box or (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1); lit = glow.on & s.on if glow is not None else np.zeros_like(s.on); dull = s.on & ~lit; own = s.rgb[dull]; shine = glow.rgb[lit] if glow is not None else np.zeros((0, 3)); a = few(own, most if not lit.any() else max(8, most - min(len(np.unique(np.round(shine), axis=0)), most // 2))) if len(own) else np.zeros((0, 3)); b = few(shine, most - len(a)) if len(shine) else np.zeros((0, 3)); text = np.full(s.on.shape, "."); L = np.array(list(LET))
    if less is not None: text[less] = " "
    if len(own): i, d = nearest(a, own); text[dull] = L[i]
    if len(shine): i, d = nearest(b, shine); text[lit] = L[len(a) + i]
    rows = ["".join(r[x0:x1]) for r in text[y0:y1]]; t = " ".join(LET[k] + "%02x%02x%02x" % tuple(int(v) for v in c) for k, c in enumerate(np.concatenate([a, b]))); out = [f"    /// <summary>{note}</summary>"] if note else []
    return out + [f"    public static readonly Drawing {name} = new({s.ox - x0}, {s.oy - y0},", "    ["] + [f'        "{r}",' for r in rows] + [f'    ], "{t}", "{LET[len(a):len(a) + len(b)]}");', ""]


def same(a, b): return a.on.shape == b.on.shape and (a.ox, a.oy) == (b.ox, b.oy)


def onto(s, w, h, ox, oy):
    """A sheet laid on a larger one, its foot at (ox, oy)."""
    o = Sheet(w, h, ox, oy); a, b = np.nonzero(s.on); v, u = a - s.oy + oy, b - s.ox + ox; ok = (v >= 0) & (v < h) & (u >= 0) & (u < w); o.on[v[ok], u[ok]] = True; o.rgb[v[ok], u[ok]] = s.rgb[a[ok], b[ok]]; return o


def reel(name, frames, note, glows=None):
    """Something that moves: its first frame whole, and of every other only what is not as in the first."""
    glows = glows or [getattr(f, "glow", None) for f in frames]; left = max(f.ox for f in frames); up = max(f.oy for f in frames); w = left + max(f.on.shape[1] - f.ox for f in frames); h = up + max(f.on.shape[0] - f.oy for f in frames); F_ = [onto(f, w, h, left, up) for f in frames]; G_ = [None if g is None else onto(g, w, h, left, up) for g in glows]; every = few(np.concatenate([f.rgb[f.on] for f in F_]), 62); base = F_[0]; out = [f"    // {note}"]; names = []
    for f in F_: i, _ = nearest(every, f.rgb[f.on]); f.rgb[f.on] = every[i]
    for g in G_:
        if g is not None and g.on.any(): i, _ = nearest(every, g.rgb[g.on]); g.rgb[g.on] = every[i]
    for k, (f, g) in enumerate(zip(F_, G_)):
        names.append(f"{name}{k}")
        if k == 0: out += picture(f"{name}0", f, g, box=(0, 0, w, h)); continue
        lit = lambda q, z: q.on & (z.on if z is not None else np.zeros_like(q.on)); more = f.on & (~base.on | (np.abs(f.rgb - base.rgb).sum(2) > 1) | (lit(f, g) != lit(base, G_[0]))); less = base.on & ~f.on; o = Sheet(w, h, left, up); o.on[:], o.rgb[:] = more, f.rgb; out += picture(f"{name}{k}", o, g, less=less)
    return out + [f"    public static Drawing[] {name} => [{', '.join(names)}];", ""]


def several(name, items, note):
    out = [f"    // {note}"]; names = []
    for k, s in enumerate(items): names.append(f"{name}{k}"); out += picture(f"{name}{k}", s, getattr(s, "glow", None))
    return out + [f"    public static Drawing[] {name} => [{', '.join(names)}];", ""]


def lower(s, foot): o = without(s); o.oy += foot; return o                       # a row of the house's walls is told from the top of the whole picture; here from the foot of its walls


def without(s): o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:], o.rgb[:] = s.on, s.rgb; o.cast = o.glow = None; return o


PADS = ((826, 508, 7), (838, 518, 5.6), (818, 520, 5), (1118, 530, 7), (1106, 540, 5), (1128, 518, 5.4), (900, 470, 5.6), (1060, 584, 6), (1072, 576, 4.6), (1040, 474, 5.6), (912, 590, 5))      # as blushgrove.py lays them


def pad(k, r, flower):
    """A pad on the water, a notch in it, lighter to the upper left; and on some a lily. As blushgrove.py paints them."""
    s = Sheet(23, 21, 11, 10); yy, xx = np.mgrid[0:21, 0:23]; X, Y = xx - 11.0, yy - 10.0; u, w = X / r, Y / (r * 0.76); d = np.hypot(u, w); an = np.arctan2(w, u); s.on[:] = (d < 1) & ~((np.abs(np.angle(np.exp(1j * (an - 0.7 - k)))) < 0.32) & (d > 0.15))
    s.rgb[:] = V.pick(BG.ramp("#2f6b46", "#46884e", "#66a656", "#8cc264", "#b2da7c"), 2.6 - 0.9 * (0.5 * u + w) - 1.0 * (d > 0.86) + 0.8 * (d > 0.72) * (w < -0.2) + 0.5 * (np.abs(np.sin(an * 4)) < 0.16))
    if flower:
        class On: img = s.rgb
        x, y = X - 1, Y + 3; BG.Blushgrove.lily(On, x, y); s.on |= np.hypot(x, y * 1.2) < 3.9 + 0.9 * np.cos(np.arctan2(y * 1.2, x) * 7)
    s.cast = s.glow = None; return s


def drawings(p, S):
    out = [HEAD + "ObjectArt.Grove.cs and Rendering/Scene.Grove.cs say what each is.", "", "namespace Game.Art;", "", "static class GroveDrawings", "{"]
    for group in ("Things", "Boulders"):
        names = []
        for k, (_, name, s, g, back, cast) in enumerate(S.pictures[group]): n = f"{name}{k}" if group == "Things" else f"Boulder{k}"; out += picture(n, s, g); names.append(f"new({n}, {back}, {str(cast).lower()})")
        out += [f"    /// <summary>{'What stands in the house and out of doors, each told from the tile it is drawn from' if group == 'Things' else 'The great stones at the waters'}: its picture, how far north of that tile's south edge its base line is, and whether it throws a shadow of its own.</summary>", f"    public static GroveThing[] {group} => [{', '.join(names)}];", ""]
    out += several("Bushes", [leafy.bush(v) for v in (6, 7, 8, 9)], "Bushes in rose and may, leaves on a real shape.")
    out += several("Lanterns", [without(G.lantern(k, 0.0, low)) for low in (False, True) for k in range(5)] + [G.lantern(k, 1.0, low) for low in (False, True) for k in range(5)], "Stone lanterns: five tall, five low that stand at water; then the same alight.")
    out += picture("Pole", without(BG.pole()), note="A pole of cedar, for a cord of lanterns.") + several("Papers", [without(G.paper(k, 0.0)) for k in range(3)] + [G.paper(k, 1.0) for k in range(3)], "Lanterns of paper, three kinds; then the same alight.") + several("Floats", [G.float_light(k) for k in range(2)], "Small lights that go about on the water.")
    out += picture("Altar", without(G.altar()), note="The altar before the shrine, with a bowl for a flame.") + picture("ShrineLit", G.shrine(1.0), G.shrine(1.0).glow, note="The shrine once its altar burns.") + several("Flames", [G.flame(k / 8.0, tall) for tall in (12, 9, 8) for k in range(8)], "A flame in that bowl: three heights, eight frames each.")
    old = p.old; shine = Sheet(old.on.shape[1], old.on.shape[0], old.ox, old.oy); m = old.leafy & (old.rgb.sum(2) > 560); shine.on[:], shine.rgb[:] = m, old.rgb; out += picture("Old", old, shine, note="The oldest cherry; what shines of it does so once it is awake.")
    tea = []
    for (n, seed) in ((6, 0), (6, 1), (5, 0), (5, 1)):
        for picked in (0, n):
            r = G.tea_row(n, seed, picked); x = np.arange(r.on.shape[1]) - r.ox + n * 8
            for j in range(n):
                keep = ((x >= j * 16) | (j == 0)) & ((x < j * 16 + 16) | (j == n - 1)); o = Sheet(r.on.shape[1], r.on.shape[0], r.ox + (j * 16 + 8 - n * 8), r.oy); o.on[:], o.rgb[:] = r.on & keep[None], r.rgb; tea.append(o)
    out += several("Tea", tea, "The rows of tea, a tile each from the west: two rows of six, two of five, each with its young leaves and then without.")
    for k in range(5): out += reel(f"Bell{k}", [G.bell(k, u, q) if q else without(G.bell(k, u, 0.0)) for q in (0.0, 1.0) for u in (0.0, -2.0, -1.0, 1.0, 2.0)], f"The bellflower {k}: hanging still, and swung to either side; then the same alight.")
    out += [f"    public static Drawing[][] Bells => [{', '.join('Bell%d' % k for k in range(5))}];", ""]
    out += several("Chest", [G.chest(o) for o in (0.0, 0.34, 0.67, 1.0)], "The chest the bells bring up, from shut to open.")
    out += reel("Hearth", [R.hearth(k / 4.0) for k in range(12)], "The hearth and the kettle over it, twelve frames, eight a second.") + reel("Stove", [R.stove(k / 4.0) for k in range(8)], "The stove in the kitchen, eight frames.") + picture("BedLamp", without(p.bedlamp_), p.bedlamp, note="The lamp by his bed.")
    out += reel("Cloth", [T.door_cloth(k / 4.0) for k in range(5)], "The cloth in the door, from hanging to drawn aside.")
    for look, name in (("stand", "ManStands"), ("cane", "ManWalks"), ("sit", "ManSits"), ("mat", "ManOnMat"), ("pour", "ManPours")): out += reel(name, [T.old_man(look, k / 2.0) for k in range(20)][:20:2], f"The old man: {look}. Ten frames, one a second.")
    out += reel("Hazel", [T.hazel(t) for t in (0.0, 0.2, 1.4)], "Hazel, his guest.") + several("CatSleeps", [C.cat("sleep", k) for k in range(2)], "The cat asleep.") + several("CatWalks", [C.cat("walk", k) for k in range(2)], "The cat on its way.") + picture("CatSits", C.cat("sit"), note="The cat sitting.")
    out += several("Capybaras", [G.capybara(f, s_) for f, s_ in ((True, False), (False, False), (True, True), (False, True))], "Capybaras in the spring, up to their chins: two great ones and two small.")
    out += reel("Swing", [p.swing(u) for u in (0.0, -2.5, -1.5, 1.5, 2.5)], "The swing, its ropes going up into the old cherry's crown.") + reel("Hammock", [G.hammock(84, u) for u in (0.0, -1.4, -0.7, 0.7, 1.4)], "The hammock.") + reel("Spout", [G.spout(k / 6.0) for k in range(7)], "The bamboo that fills, tips and knocks.")
    out += [f"    /// <summary>Where the bamboo's mouth is in each of those, from its foot.</summary>", f"    public static readonly (int X, int Y)[] Mouths = [{', '.join('(%d, %d)' % tuple(int(round(v)) for v in G.spout(k / 6.0).mouth) for k in range(7))}];", ""]
    out += reel("FoxWalks", [FX.fox("light", 0.06, "walk", k / 8.0) for k in range(8)], "The fox of light, walking, eight frames.") + reel("FoxSits", [FX.fox("light", 0.35, "sit", wag=w, shut=False) for w in (0.0, -2.0, -1.0, 1.0, 2.0)] + [FX.fox("light", 0.35, "sit", wag=0.0, shut=True)], "The fox of light, sitting: its tail to either side, and its eyes shut.")
    out += several("Bubbles", [G.bubble(w) for w in ("leaf", "heart", "hat", "koi", "bell", "torch", "lantern")], "What somebody thinks of, in the order of GroveThought: tea leaves, contentment, a hat, koi, the bells, a flame, a lantern.") + several("KeyCap", [G.key_cap(d) for d in (False, True)], "The key to press, up and down.") + picture("Crock", without(G.crock()), note="The crock of crumbs on the bridge.") + picture("Cup", without(BF.little("cup")), note="A cup of tea.")
    out += several("Banks", [without(s) for (s, _, _, _) in S.fall], "The stones on the rock along the channel the brook comes down, half in the dark, and the one that parts it.")
    out += [f"    /// <summary>Where they stand, from where the water lands, and their base lines.</summary>", f"    public static readonly (int X, int Y, int Line)[] BanksAt = [{', '.join('(%d, %d, %d)' % (round(x), round(y), round(l)) for (_, x, y, l) in S.fall)}];", ""]
    out += reel("FallWater", [WF.water(k) for k in range(WF.N)], "Where the brook comes down out of the rock: its channel, its edge and its fall, sixteen frames, twelve a second.") + reel("FallFoam", [WF.foam(k) for k in range(WF.N)], "Where it breaks at the foot.") + several("Mist", [s for s, _ in WF.mist(0)], "The mist over that, the broadest first.")
    pads = [pad(k, r, k in (0, 3, 6, 8)) for k, (_, _, r) in enumerate(PADS)]; out += several("Pads", pads, "Pads on the pond, some with a flower on them.") + ["    /// <summary>Where each lies.</summary>", f"    public static readonly (int X, int Y)[] PadsAt = [{', '.join('(%d, %d)' % (x - X0 * 16, y - Y0 * 16) for x, y, _ in PADS)}];", ""]
    for name, i, note in (("Windows", 3, "The windows of the house, lit from within: what of its walls shines out of an evening"), ("Sunny", 4, "What of its walls the day falls on within, through those windows")):
        rows = [(lower(r[i], r[2]), r[1], r[2]) for r in p.home.rows if r[i] is not None and r[i].on.any()]; out += several(name, [q for q, _, _ in rows], f"{note}.") + ["    /// <summary>Where each is, and its base line.</summary>", f"    public static readonly (int X, int Y)[] {name}At = [{', '.join('(%d, %d)' % (round(m) - X0 * 16, round(f) - Y0 * 16) for _, m, f in rows)}];", ""]
    r = BG.rim(p.old, p.old.trunk, True); out += picture("OldRim", r, r, note="The line of light round the old cherry's trunk, when it can be woken.") + picture("Seat", without(R.cushion(0)), note="The cushion at the table under it that is the guest's.")
    leaps = [("......OO.", ".....Oweo", "....OwwoW", "...OOwoW.", "d..OooW..", "dd.ooW...", ".ddoo....", ".dd......"), ("....OOOO....", "..OOwwwOOO..", "ddOwwwwoooeo", ".dooWWWWoow.", "dd..WW..WW.."), (".dd......", ".ddOO....", "dd.OOO...", "d..OwwO..", "...OOwwO.", "....oowwO", ".....ooeo", "......oo.")]; coat = dict(o="#e8622c", O="#ff9a50", w="#fff3e6", W="#d8c2bc", d="#a83c22", e="#2e1a2c")
    out += several("Leaps", [without(V.drawn(q, coat)) for q in leaps], "A koi out of the water: up, over, down.") + several("Leaves", [without(BF.little(q)) for q in ("leaf", "leaf2", "crumb")], "What goes from hand to hand: two leaves of tea, and a crumb.")
    out += picture("Bathes", without(BG.BATH), note="The explorer in the hot spring, up to the shoulders, a towel on their head.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/GroveDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


# ------------------------------------------------------------------------------------------------------------ the map

PLANTS = {"Fern": "fern", "TallGrass": "tall-grass", "Reeds": "reeds", "Broadleaf": "fanleaf"}
LETTER = {"^": "a", "*": "A", "w": "w", "s": "s", "b": "y", "y": "u", "r": "x", "#": "H"}                   # what blushgrove.py's grounds are written as in the plan: the fixed letters mean other things there


def plan(p, S, lists, wall):
    W, H = X1 - X0, Y1 - Y0; g = [["?"] * W for _ in range(H)]; petals = [["."] * W for _ in range(H)]; kind = {(x, y): ground_of(p, x, y) for y in range(p.H // 16) for x in range(p.W // 16)}; inside = {q for q, c in kind.items() if c != "k"}
    for y in range(Y0, Y1):
        for x in range(X0, X1):
            if (x, y) in inside: g[y - Y0][x - X0] = LETTER[kind[x, y]]
            elif any((x + a, y + b) in inside for a in (-1, 0, 1) for b in (-1, 0, 1)): g[y - Y0][x - X0] = "W"
    # the way in: at the foot of the place, where the path begins
    low = max(y for (x, y) in inside); row = [x for (x, y) in inside if y == low]; door = min(row, key=lambda x: abs(x - 39.5)); g[low + 1 - Y0][door - X0] = "+"; g[low - 1 - Y0][door - X0] = "@"; print("door", door - X0, low + 1 - Y0, "of", W, H)
    lie = np.zeros((p.H // 16, p.W // 16), int); np.add.at(lie, (p.lie["y"] // 16, p.lie["x"] // 16), 1)
    for (x, y) in inside:
        if kind[x, y] in "^*" and lie[y, x]: petals[y - Y0][x - X0] = "0123456789abcdefghijklmnopqrstuvwxyz"[min(35, lie[y, x])]
    # what one can use has a kind of its own
    foot = lambda x, y: (int(x // 16), int((y - 1) // 16))
    for (x, y, state) in list(S.sets["grove-thing"]):
        if S.pictures["Things"][state][1] == "BedLamp": S.sets["grove-thing"].remove((x, y, state)); S.sets["grove-bed-lamp"] = [(x, y, 0)]; S.lamp = (x, y)
    def own(name, x, y, rect, state=0, at=None): t = at or foot(x, y); S.taken[t] = name; S.sets.setdefault(name, []).append((*t, state)); S.stop |= set(covered(x, y, rect)) if rect else set(); return t
    lantern = [own("grove-lantern", x, y, (-7, 7, -10, 0), j % 5 + 5 * (j in BG.LOW)) for j, (x, y) in enumerate(BG.POSTS)]; poles = [own("grove-pole", x, y, (-7, 7, -10, 0), k) for k, (x, y) in enumerate(BG.POLES)]; bells = [own("grove-bell", x - 4, y, (-7, 7, -10, 0), k) for k, (x, y) in enumerate(BG.RING)]
    hearth = own("grove-hearth", BG.HX + 176, BG.HY + 138, (-19, 19, -30, 0)); stove = own("grove-stove", BG.HX + 35, BG.HY + 37, (-16, 16, -14, 0)); altar = own("grove-altar", *BG.ALTAR, (-17, 17, -12, 0)); crock = own("grove-crock", 950, 520, (-7, 7, -10, 0)); old = own("old-cherry", BG.TREE[0] + 1, BG.TREE[1], (-24, 24, -20, 0)); spout = own("grove-spout", *BG.SPOUT, (-30, 28, -14, 0))
    tea = []
    for r, (x, y, n) in enumerate(BG.TEA):
        base = (0 if n == 6 else 24) + (r % 2) * (12 if n == 6 else 10); base = {(6, 0): 0, (6, 1): 12, (5, 0): 24, (5, 1): 34}[(n, r % 2)]
        for j in range(n): tea.append(own("grove-tea", x - n * 8 + 16 * j + 8, y, (-8, 8, -12, 0), base + j))
    S.sets["wattle-fence"] = [(x, y, 0) for (x, y) in S.fence]; S.stop |= set(S.fence); S.taken.update({q: "wattle-fence" for q in S.fence})
    clear = lambda q: q in inside and kind[q] in "^*" and q not in S.taken and q not in S.stop; dropped = 0
    for (x, y, c) in p.trees:
        q = (int(round((x - 8) / 16.0)), int(round((y + 3) / 16.0)) - 1); near = sorted(((q[0] + a, q[1] + b) for a in (-1, 0, 1) for b in (-1, 0, 1)), key=lambda t: np.hypot(t[0] * 16 + 8 - x, t[1] * 16 + 13 - y)); q = next((t for t in near if clear(t)), None)
        if q is None: dropped += 1; continue
        S.taken[q] = "blossom-tree"; S.stop.add(q); S.sets.setdefault("blossom-tree", []).append((*q, 0))
    path = {(x, y) for x, y, m, _ in lists["path"] if (m == "#").mean() > 0.35}
    for (x, y, s) in p.low:
        name, v = s.label; near = sorted(((int(round((x - 8) / 16.0)) + a, int(round((y + 5) / 16.0)) - 1 + b) for a in (-1, 0, 1) for b in (-1, 0, 1)), key=lambda t: np.hypot(t[0] * 16 + 8 - x, t[1] * 16 + 11 - y)); q = next((t for t in near if clear(t) and t not in path), None)
        if q is None: dropped += 1; continue
        S.taken[q] = name
        if name == "Bush": S.sets.setdefault("grove-bush", []).append((*q, v - 6)); S.stop.add(q)
        else: S.sets.setdefault(PLANTS[name], []).append((*q, 0))
    laid_on = {(x, y) for name in ("path", "bank", "mats", "room") for x, y, *_ in lists[name]}
    # and some flowers by themselves in the grass, of the game's own kinds, never two near each other
    rng = np.random.default_rng(77); some = [(x, y) for y in range(Y0, Y1) for x in range(X0, X1) if clear((x, y)) and (x, y) not in laid_on and kind[x, y] in "^*"]; put = []
    for k in rng.permutation(len(some)):
        x, y = some[k]
        if len(put) < 34 and all(abs(x - a) + abs(y - b) > 5 for a, b in put): put.append((x, y)); name = ("flowers-white", "flowers-white", "flowers-violet", "flowers-white", "flowers-magenta")[len(put) % 5]; S.taken[x, y] = name; S.sets.setdefault(name, []).append((x, y, 0))
    for q in S.stop:
        if q in inside and q not in S.taken and kind[q] not in "ws": S.sets.setdefault("grove-side", []).append((*q, 0))
    # everything one can use can be walked to
    walks = lambda q: q in inside and kind[q] in "^*rby" and q not in S.stop; seen, edge = {(door, low)}, [(door, low)]
    while edge:
        x, y = edge.pop()
        for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if q not in seen and walks(q): seen.add(q); edge.append(q)
    open_ = {q for q in inside if walks(q)}; print("walked", len(seen), "of", len(open_), "shut in:", sorted(open_ - seen)[:40]); near = lambda t: any((t[0] + a, t[1] + b) in seen for a in (-1, 0, 1) for b in (-1, 0, 1)); print("not come to:", [n for n, L in (("lantern", lantern), ("pole", poles), ("bell", bells), ("hearth", [hearth]), ("altar", [altar]), ("crock", [crock]), ("old", [old]), ("tea", tea)) for t in L if not near(t)], "dropped", dropped)
    # what lies on the ground, by its number in its list
    many = lambda L, first, step=MOST: [(first + str(1 + k // step), [(x, y, k % step) for k, (x, y, *_) in list(enumerate(L))[k0:k0 + step]]) for k0 in range(0, len(L), step) for k in [k0]]; laid = many(lists["path"], "grove-path-") + [("grove-bank", [(x, y, k) for k, (x, y, *_) in enumerate(lists["bank"])]), ("grove-boards", [(x, y, k) for k, (x, y, *_) in enumerate(lists["room"])]), ("grove-mats", [(x, y, k) for k, (x, y, *_) in enumerate(lists["mats"])])]; shore = lists["spring"] + lists["shore"]
    wet = [("grove-water", [(x, y, 1 + k) for k, (x, y, *_) in enumerate(shore) if kind[x, y] == "w"]), ("grove-spring", [(x, y, 1 + k) for k, (x, y, *_) in enumerate(shore) if kind[x, y] == "s"]), ("grove-bridge", [(x, y, k) for k, (x, y, *_) in enumerate(lists["bridge"])]), ("grove-step", [(x, y, k) for k, (x, y, *_) in enumerate(lists["step"])]), ("grove-wall", [(x, y, k) for k, (x, y, *_) in enumerate(wall)])]
    sets = laid + wet + sorted(S.sets.items()); assert all(0 <= st < 256 for _, L in sets for *_, st in L); at = lambda q: f"({q[0] - X0}, {q[1] - Y0})"
    def said(name, L):
        L = sorted(L, key=lambda q: (q[1], q[0])); body = [f"({x - X0}, {y - Y0}, {st})" for x, y, st in L]; return [f'        ("{name}",', "        ["] + ["            " + ", ".join(body[k:k + 14]) + "," for k in range(0, len(body), 14)] + ["        ]),"]
    text = lambda a: [f'        "{"".join(r)}",' for r in a]
    out = ["// The Blushgrove as a map (milestone 20, decision 0137): its ground and its rock; how many petals lie on each tile; and tile by tile what lies on the ground and what stands there. Written by tools/mockups/export_grove.py from the mock-up the owner", "// approved (tools/mockups/blushgrove.py). Never edited by hand. What the letters mean is in Structures.Blushgrove.cs. Every place is counted from its north-west corner.", "", "namespace Game.Content;", "", "public static class BlushgrovePlan", "{", "    /// <summary>How many tiles it is across and down.</summary>", f"    public const int Wide = {W}, High = {H};", "", "    internal static readonly string[] Rows =", "    ["] + text(g) + ["    ];", "", "    /// <summary>How many petals lie on a tile when the place is made: a digit, and past nine a letter.</summary>", "    internal static readonly string[] Petals =", "    ["] + text(petals) + ["    ];", "", "    /// <summary>What is laid tile by tile: a kind, and where, and which of its pictures.</summary>", "    public static readonly (string Tile, (int X, int Y, int State)[] At)[] Sets =", "    ["]
    for name, L in sets: out += said(name, L)
    out += ["    ];", "", "    /// <summary>The old cherry, which the rest is found from.</summary>", f"    public static readonly (int X, int Y) Old = {at(old)};", ""]
    for name, L, note in (("Lanterns", lantern, "The stone lanterns, in the order the mock-up lit them"), ("Poles", poles, "The poles the cords hang from"), ("Bells", bells, "The bellflowers, in a ring from the north, the way the clock goes")): out += [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y)[] {name} = [{', '.join(at(q) for q in L)}];", ""]
    for name, q, note in (("Hearth", hearth, "The hearth in the old man's house"), ("Altar", altar, "The altar before the shrine"), ("Crock", crock, "The crock of crumbs on the bridge"), ("Chest", foot(BG.BELLS[0], BG.BELLS[1] + 7), "Where the bells' chest comes up")): out += [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y) {name} = {at(q)};", ""]
    way = BG.curve([(706, 720), (690, 724), (660, 716), (634, 660), (640, 584), (600, 590), (540, 566), (456, 520), (364, 484), (300, 462), (272, 446), (272, 418), (288, 402), (304, 380), (303, 330), (286, 300), (262, 285)], 16.0); out += ["    /// <summary>The old man's way home, from where he waits for whoever comes to his counter, in pixels.</summary>", f"    public static readonly (int X, int Y)[] Way = [{', '.join('(%d, %d)' % (round(x) - X0 * 16, round(y) - Y0 * 16) for x, y in way)}];", ""]
    spots = lambda ps: "[" + ", ".join("(%d, %d)" % (round(x) - X0 * 16, round(y) - Y0 * 16) for x, y in ps) + "]"; HX, HY = BG.HX, BG.HY; counter, rocker, mat = (HX + 160, HY + 45), (HX + 130, HY + 103), (BG.TABLE[0] - 46, BG.TABLE[1] - 13)
    out[-3:-1] = [out[-3], f"    public static readonly (int X, int Y)[] Way = {spots([*way[:-1], (counter[0] + 6, counter[1] + 10), counter])};"]
    out += ["    /// <summary>From his counter to his chair by the fire, and from his counter to his cushion under the old cherry.</summary>", f"    public static readonly (int X, int Y)[] ToChair = {spots([counter, (HX + 163, HY + 66), (HX + 150, HY + 88), rocker])};", f"    public static readonly (int X, int Y)[] ToTable = {spots([counter] + list(BG.curve([(262, 295), (286, 306), (303, 334), (304, 380), (288, 402), (272, 418), (272, 446), (300, 462), (364, 484), (456, 520), (520, 540), (566, 530), (586, 506)], 16.0)) + [mat])};", ""]
    for name, q, note in (("Cup", (HX + 176, HY + 57), "Where the cup he fills stands on the counter"), ("Feeding", (914, 524), "Where the crumbs fall on the pond"), ("InSpring", BG.SOAK, "Where one sits in the hot spring"), ("Cushion", (BG.TABLE[0], BG.TABLE[1] - 38), "Where one sits at the table under the old cherry"), ("FoxComes", (428, 232), "Where the fox of light comes out of nothing"), ("Bamboo", BG.SPOUT, "The bamboo that knocks"), ("Fall", BG.SOURCE, "Where the brook falls down out of the rock")): out += [f"    /// <summary>{note}, in pixels.</summary>", f"    public static readonly (int X, int Y) {name} = {spots([q])[1:-1]};", ""]
    out += ["    /// <summary>Where one stands under the old cherry to reach the paper lanterns that hang from it: to the west of its trunk, and to the east.</summary>", f"    public static readonly (int X, int Y)[] Papers = {spots([(BG.TREE[0] - 54, BG.TREE[1] + 12), (BG.TREE[0] + 60, BG.TREE[1] + 12)])};", ""]
    out = out[:-1] + ["}", ""]
    open("src/Game.Sim/Content/BlushgrovePlan.cs", "w", newline="\n").write("\n".join(out)); S.at = dict(lantern=lantern, poles=poles); return door - X0, low + 1 - Y0


def places(p, S):
    """What hangs, floats and moves there, for the client alone: in pixels from the place's north-west corner."""
    o = lambda x, y: "(%d, %d)" % (round(x) - X0 * 16, round(y) - Y0 * 16); out = [HEAD + "Rendering/Scene.Grove.cs uses it.", "", "namespace Game.Art;", "", "static class GrovePlaces", "{"]; ends = [((576, 767), (704, 767), 13, 838), ((742, 350), (858, 226), 18, 330), ((884, 206), (950, 190), 8, 256), ((350, 408), (424, 428), 9, 478), ((424, 428), (506, 462), 10, 512)]
    out += ["    /// <summary>The cords of paper lanterns: from where to where, how far one sags, the line it hangs over; and where on it which lanterns hang.</summary>", "    public static readonly (int X0, int Y0, int X1, int Y1, int Sag, int Line, (int X, int Y, int Kind)[] Hangs)[] Cords =", "    ["] + [f"        ({a[0] - X0 * 16}, {a[1] - Y0 * 16}, {b[0] - X0 * 16}, {b[1] - Y0 * 16}, {sag}, {line - Y0 * 16}, [{', '.join('(%d, %d, %d)' % (x - X0 * 16, y - Y0 * 16, c) for x, y, c in hang)}])," for (a, b, sag, line), (_, hang, _) in zip(ends, p.strings)] + ["    ];", ""]
    out += ["    /// <summary>The lanterns under the old cherry: where each thread comes out of its crown, how long it is, which lantern.</summary>", f"    public static readonly (int X, int Y, int Long, int Kind)[] Hung = [{', '.join('(%d, %d, %d, %d)' % (a - X0 * 16, b - Y0 * 16, l, c) for a, b, l, c in p.hung)}];", ""]
    for name, L, note in (("Eaves", p.eaves, "The two by his door"), ("Boats", p.boats, "The lights on the water, and which kind each is")): out += [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y, int Kind)[] {name} = [{', '.join('(%d, %d, %d)' % (a - X0 * 16, b - Y0 * 16, c) for a, b, c in L)}];", ""]
    for name, q, note in (("Source", BG.SOURCE, "Where the brook falls down out of the rock"), ("Tree", BG.TREE, "The old cherry's foot"), ("Table", BG.TABLE, "The table under it"), ("Spring", BG.SPRING, "The middle of the hot spring"), ("Shrine", BG.SHRINE, "The shrine's foot"), ("Altar", BG.ALTAR, "The altar's"), ("Bells", BG.BELLS, "The middle of the ring of bells"), ("House", (BG.HX, BG.HY), "The north-west corner of the tea house"), ("Door", BG.DOOR, "Its door"), ("Spout", BG.SPOUT, "The bamboo's foot"), ("Hammock", (448, 738), "The hammock's"), ("Swing", (BG.TREE[0] - 96, BG.TREE[1] + 14), "The swing's"), ("Bridge", (960, 521), "The middle of the bridge")): out += [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y) {name} = {o(*q)};", ""]
    out += ["    /// <summary>The red gates' feet, the middle of each.</summary>", f"    public static readonly (int X, int Y)[] Gates = [{', '.join(o(x, y) for (x, y) in BG.GATES)}];", ""]
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/GrovePlaces.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


if __name__ == "__main__":
    tagged(); p = Kept(); what = sys.argv[1:] or ["plan", "patches", "drawings"]; out = ground(p); lists = pieces(p, out); wall = walls(p)
    print({k: v if isinstance(v, int) else len(v) for k, v in lists.items()})
    if "patches" in what: patches(p, lists, wall)
    S = standing(p); print({k: len(v) for k, v in S.sets.items()}, {k: len(v) for k, v in S.pictures.items()}, "stops", len(S.stop)); print("fence", S.fence)
    if "drawings" in what: p.bedlamp_ = R.lamp(); drawings(p, S)
    if "plan" in what: plan(p, S, lists, wall); places(p, S)
