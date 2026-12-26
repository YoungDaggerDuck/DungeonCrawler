# Writes the tavern into the game, from the mock-up shown to the owner on 24 December 2026 (tavern.py and the files it is made of):
#
#   src/Game.Sim/Content/AmberhollowPlan.cs      the place as a map: its ground and rock, how many leaves lie where, what lies on the ground and stands there tile by tile, and every place where somebody can sit, stand, work or sleep
#   src/Game.Client/Art/TavernPatches.g.cs       what lies on the ground, a picture to a tile: the stones of the court, the floors of the house with their rugs and the shade of what stands there, its walls
#   src/Game.Client/Art/TavernDrawings.g.cs      what stands there and what moves
#   src/Game.Client/Art/TavernPlaces.g.cs        what hangs and what shines, for the client alone
#
# The people are export_folk.py's. Run from the repository's root, after `tavern.py stage` and the stage's own test if the hollow's outline changed:
#   python3 -W ignore tools/mockups/export_tavern.py [plan | patches | drawings]

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np  # noqa: E402
import export_grove as XG  # noqa: E402
import garden as G  # noqa: E402
import greenery as N  # noqa: E402
import stable as DS  # noqa: E402
import taproom as P  # noqa: E402
import tavern as V  # noqa: E402
import tavern_looks as L  # noqa: E402
import tavern_rooms as M  # noqa: E402
import tavern_wares as W  # noqa: E402
import tavern_yard as Y  # noqa: E402
import tearoom as R  # noqa: E402
from kit import Sheet  # noqa: E402

F = np.float32
XG.HEAD = "// Written by tools/mockups/export_tavern.py from the mock-up shown to the owner (24 December 2026). Never edited by hand: change the\n// mock-ups and run the script again. "
TS = 16; OX, OY = V.HX * TS, V.HY * TS                                             # the house's corner, in pixels of the place
MAP = V.hollow(); LAST = V.HIGH - 1; DOOR = (34, LAST)                             # the way in, at the foot of the road
SOFT = {"Stand", "LongTable", "DiceTable", "RoundTable", "CardTable", "BoardTable", "WritingTable", "Desk", "Piano", "Bar", "BarrelTable", "ArmTable", "Trestle"}   # a candle stands on it


class Whole:
    """The hollow as pictures: the ground before anything stands on it, and the house's floors with all that lies and falls on them."""
    def __init__(self):
        self.W, self.H = V.WIDE * TS, V.HIGH * TS; self.home = H = V.Tavern(V.HX, V.HY); self.img = np.zeros((self.H, self.W, 3), F); self.within = np.zeros((self.H, self.W), bool); H.lay(self.img, self.within); V.rugs(self.img, H); H.build(); sh = H.shade((self.H, self.W))
        for q in V.standing() + V.living(0.0):
            c = getattr(q[0], "cast", None)
            if c is None: continue
            p = np.argwhere(c) + [OY + int(q[2]) - q[0].oy, OX + int(q[1]) - q[0].ox]; p = p[(p[:, 0] >= 0) & (p[:, 0] < self.H) & (p[:, 1] >= 0) & (p[:, 1] < self.W)]; sh[p[:, 0], p[:, 1]] = True
        self.img[sh & self.within] *= np.array([0.62, 0.55, 0.66]); self.walls = {(V.HX + i, V.HY + j) for (i, j) in H.walls}; self.floors = {(V.HX + i, V.HY + j) for (i, j) in H.floors}

    def kind(self, x, y):
        if (x, y) in self.walls: return "H"
        if (x, y) in self.floors: return "x"
        if not (0 <= x < V.WIDE and 0 <= y < LAST): return "k"
        return {"k": "k", "Z": "e"}.get(MAP[y][x], "a")


def pieces(p):
    """Tile by tile: what lies on the grass and the earth, and the floors."""
    out = XG.Laid(p); a, own, dark = XG.twice(p, V.square); out.shade(dark); out.put(own, a); a, own, dark = XG.twice(p, V.paved); out.shade(dark); out.put(own, a); a, own, dark = XG.twice(p, V.strewn); out.shade(dark); out.put(own, a); path, room = [], []
    for y in range(LAST):
        for x in range(V.WIDE):
            k = p.kind(x, y); mark, rgb = out.tile(x, y); q = (slice(y * TS, y * TS + TS), slice(x * TS, x * TS + TS))
            if k == "x": room.append((x, y, np.full((TS, TS), "#"), p.img[q]))
            elif k in "ae" and (mark != ".").any(): path.append((x, y, mark, rgb))
    return path, room


def walls(p):
    """The walls of the house, a piece of 16 by 24 to a tile, as every wall of the game is drawn: eight rows of its top over its face, or its top alone where a wall stands south of it."""
    out = []; full = np.zeros((p.H, p.W, 3), F); on = np.zeros((p.H, p.W), bool)
    for (s, mid, foot, g, gi) in p.home.rows: a, b = np.nonzero(s.on); v, u = a - s.oy, b - s.ox + mid; full[v, u], on[v, u] = s.rgb[a, b], True
    for (x, y) in sorted(p.walls, key=lambda q: (q[1], q[0])):
        q = (slice(y * TS - 8, y * TS + TS), slice(x * TS, x * TS + TS)); m = np.where(on[q], "#", ".")
        if (x, y + 1) in p.walls: m[16:] = "."
        out.append((x, y, m, full[q]))
    return out


# ------------------------------------------------------------------------------------------------------------ what stands there

PLANTS = {"Fern": "fern", "DryGrass": "dry-grass"}


class Stood(XG.Stands):
    def own(self, name, x, y, rect, state=0, at=None):
        """A thing the client draws itself: its tile, and what of the ground it stops feet on."""
        cover = XG.covered(x, y, rect) if rect else []; t = at or self.free(int(x // TS), int((y - 1) // TS), sorted(cover, key=lambda q: abs(q[0] * TS + 8 - x) + 2 * abs(q[1] * TS + 8 - y)) or [(int(x // TS), int((y - 1) // TS))]); self.taken[t] = name; self.sets.setdefault(name, []).append((*t, state)); self.stop |= set(cover); return t


def standing(p):
    S = Stood(); S.pictures = {"Things": []}; S.lamps = []
    for (name, s, x, y, line, rect), (dx, dy, cast) in [(q, (OX, OY, False)) for q in V.inside()] + [(q, (0, 0, True)) for q in V.outside()]:
        kind = "tavern-bright" if name in ("Candles", "GreatTable") else "tavern-cold" if name == "LonelyTable" else "tavern-candle" if name in SOFT else "tavern-thing"
        S.add(kind if rect else "tavern-bit", "Things", name, s, x + dx, y + dy, line + dy, rect, cast=cast and name != "TreeBench" and not name.startswith("Shed"))
    room = lambda n, x, y: (V.room(n)[0] + x + OX, V.room(n)[1] + y + OY); far = {}
    far["Hearth"] = S.own("tavern-hearth", *room("hall", 184, 26), (-33, 33, -18, 8)); far["Mole"] = S.own("tavern-mole", *room("hall", 242, 50), (-30, 30, -30, 2))
    for k, (n, x, y, rect) in enumerate((("kitchen", 17, 22, (-16, 16, -14, 0)), ("kitchen", 97, 28, (-20, 20, -26, 0)), ("brew", 34, 56, (-22, 22, -27, 0)), ("bath", 26, 30, (-17, 17, -18, 0)), ("snug", 129, 15, (-7, 7, -12, 0)), ("long", 134, 102, (-7, 7, -12, 0)))): far["Stove%d" % k] = S.own("tavern-stove", *room(n, x, y), rect, k)
    for k, x in enumerate((32, 82)): far["Tub%d" % k] = S.own("tavern-tub", *room("bath", x, 84), (-21, 21, -34, 0), k)
    far["Lute"] = S.own("tavern-lute", *room("hall", 216, 180), (-5, 5, -8, 0)); S.beds = [S.own("tavern-bed", OX + x, OY + y, (-22 if n in ("good", "pair") else -13, 22 if n in ("good", "pair") else 13, -46 if n == "good" else -40, 0), k) for k, (n, _, x, y) in enumerate(V.beds())]
    px = lambda q: (int(round(q[0] * 16)), int(round(q[1] * 16))); far["Fire"] = S.own("tavern-fire", *px(V.CAMP), (-14, 14, -22, -2)); far["Donkey"] = S.own("tavern-donkey", *px(V.DONKEY), (-13, 13, -12, 0)); far["Sign"] = S.own("tavern-sign", *px(V.SIGN), (-23, -16, -6, 0)); far["Tree"] = S.own("tavern-maple", *px(V.TREE), (-9, 9, -12, 0))
    S.stalls = [S.own("tavern-stall", *px(q), (-27, 27, -20, 0), k) for k, q in enumerate(V.STALLS)]; S.lamps = [S.own("tavern-lamp", *px(q), (-4, 4, -7, 0)) for q in V.POSTS]; S.far = far; return S


def plan(p, S, path, room, wall):
    inside = {(x, y) for y in range(LAST) for x in range(V.WIDE) if p.kind(x, y) != "k"}; g = [["?"] * V.WIDE for _ in range(V.HIGH)]; leaves = [["."] * V.WIDE for _ in range(V.HIGH)]
    for y in range(V.HIGH):
        for x in range(V.WIDE):
            if (x, y) in inside: g[y][x] = p.kind(x, y)
            elif any((x + a, y + b) in inside for a in (-1, 0, 1) for b in (-1, 0, 1)): g[y][x] = "W"
    g[DOOR[1]][DOOR[0]] = "+"; g[LAST - 1][DOOR[0]] = "@"
    # leaves: thick under the trees, a few everywhere, as the mock-up strews them
    near = lambda x, y: max([0.0] + [max(0.0, 1.25 - np.hypot((x + 0.5 - tx) * 16 / 40.0, (y + 0.5 - ty) * 16 / 25.0)) for tx, ty, _, _ in V.TREES] + [max(0.0, 1.3 - np.hypot((x + 0.5 - V.TREE[0]) * 16 / 62.0, (y + 0.5 - V.TREE[1]) * 16 / 36.0))]); drift = lambda x, y: float(np.clip((V.field(np.array([[x * 16.0 + 8]]), np.array([[y * 16.0 + 8]]), 34, 7)[0, 0] - 0.46) * 3.2, 0, 1))
    for (x, y) in inside:
        k = p.kind(x, y); many = 28 * (0.045 + 0.62 * min(1, near(x, y)) ** 1.4 + 0.20 * drift(x, y)) * (0.35 if k == "e" else 1) * (0.7 + 0.6 * V.h(x, y, 9))
        if k in "ae": leaves[y][x] = "0123456789abcdefghijklmnopqrstuvwxyz"[int(np.clip(round(many), 0, 35))]
    clear = lambda q: q in inside and p.kind(*q) == "a" and q not in S.taken and q not in S.stop; designs = []; dropped = 0
    def close(x, y): return sorted(((int(round((x - 8) / 16.0)) + a, int(round((y + 3) / 16.0)) - 1 + b) for a in (-1, 0, 1) for b in (-1, 0, 1)), key=lambda t: np.hypot(t[0] * 16 + 8 - x, t[1] * 16 + 13 - y))
    for x, y, k, sd in V.TREES:
        q = next((t for t in close(x * 16, y * 16) if clear(t)), None)
        if q is None: dropped += 1; continue
        if (k, sd) not in designs: designs.append((k, sd))
        S.taken[q] = "amber-tree"; S.stop.add(q); S.sets.setdefault("amber-tree", []).append((*q, designs.index((k, sd))))
    bushes = []
    for name, v, x, y in V.BUSHES:
        q = next((t for t in close(x * 16, y * 16) if clear(t)), None)
        if q is None: dropped += 1; continue
        S.taken[q] = name
        if name == "Bush":
            if v not in bushes: bushes.append(v)
            S.stop.add(q); S.sets.setdefault("tavern-bush", []).append((*q, bushes.index(v)))
        else: S.sets.setdefault(PLANTS[name], []).append((*q, 0))
    S.designs, S.bushes = designs, bushes
    for q in sorted(S.stop):
        if q in inside and q not in S.taken: S.sets.setdefault("tavern-side", []).append((*q, 0))
    # everything somebody can do there can be walked to
    walks = lambda q: q in inside and p.kind(*q) in "axe" and q not in S.stop; start = (DOOR[0], LAST - 1); seen, edge = {start}, [start]
    while edge:
        x, y = edge.pop()
        for q in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if q not in seen and walks(q): seen.add(q); edge.append(q)
    open_ = {q for q in inside if walks(q)}; print("walked", len(seen), "of", len(open_), "shut in:", sorted(open_ - seen)[:60], "dropped", dropped); spots = []
    for q in sorted(open_ - seen): S.sets.setdefault("tavern-side", []).append((*q, 0))                                                               # nobody can get there: it is as good as blocked
    for (kind, x, y, way, seat, line, group, mug) in V.spots():
        t = (int(x // TS), int((y - 1) // TS)); best = min(seen, key=lambda q: np.hypot(q[0] * 16 + 8 - x, (q[1] * 16 + 12 - y) * (1.0 if kind != "Bed" else 0.8)) + (0 if q == t else 3)); far = np.hypot(best[0] * 16 + 8 - x, best[1] * 16 + 12 - y); spots.append((kind, x, y, way, seat, line, group, mug, best))
        if far > 30 or (seat == 0 and kind not in ("Bed", "Tub") and best != t): print("  far:", kind, group, (round(x / 16, 1), round(y / 16, 1)), "from", best, "%.0f" % far, "blocked by", S.taken.get(t), t in S.stop)
    many = lambda L, first, step=255: [(first, [(x, y, k % step) for k, (x, y, *_) in enumerate(L)])]
    sets = [("tavern-path", [(x, y, k) for k, (x, y, *_) in enumerate(path[:255])]), ("tavern-path-2", [(x, y, k) for k, (x, y, *_) in enumerate(path[255:])])] + [("tavern-boards", [(x, y, k % 255) for k, (x, y, *_) in enumerate(room)])] + [("tavern-wall-%d" % (1 + n), [(x, y, k) for k, (x, y, *_) in enumerate(wall[n * 255:n * 255 + 255])]) for n in range((len(wall) + 254) // 255)] + sorted(S.sets.items()); print({k: len(v) for k, v in sets}); assert all(0 <= st < 256 for _, L in sets for *_, st in L), [k for k, L in sets if any(st > 255 for *_, st in L)]
    pages = {(x, y): k // 255 for k, (x, y, *_) in enumerate(room)}; text = lambda a: [f'        "{"".join(r)}",' for r in a]; C = lambda q: f"({q[0]}, {q[1]})"
    def said(name, L): L = sorted(L, key=lambda q: (q[1], q[0])); body = [f"({x}, {y}, {st})" for x, y, st in L]; return [f'        ("{name}",', "        ["] + ["            " + ", ".join(body[k:k + 14]) + "," for k in range(0, len(body), 14)] + ["        ]),"]
    for (x, y), n in pages.items(): leaves[y][x] = "0123456789"[n]
    out = ["// Amberhollow, with the tavern of the Sleepy Mole in it, as a map (milestone 21): its ground and its rock; how many leaves lie on each tile, or which sheet of the house's floors it is on; tile by tile what lies on the ground and what stands there; and every place where", "// somebody can sit, stand, work or sleep. Written by tools/mockups/export_tavern.py from the mock-up shown to the owner (tools/mockups/tavern.py). Never edited by hand. What the letters mean is in Structures.Amberhollow.cs. Every place is counted from its north-west corner.", "", "namespace Game.Content;", "", "public static class AmberhollowPlan", "{", "    /// <summary>How many tiles it is across and down.</summary>", f"    public const int Wide = {V.WIDE}, High = {V.HIGH};", "", "    internal static readonly string[] Rows =", "    ["] + [r.replace("e", "A") for r in text(g)] + ["    ];", "", "    /// <summary>How many leaves lie on a tile when the place is made: a digit, and past nine a letter. In the house, which sheet of its floors the tile is on.</summary>", "    internal static readonly string[] Leaves =", "    ["] + text(leaves) + ["    ];", "", "    /// <summary>What is laid tile by tile: a kind, and where, and which of its pictures.</summary>", "    public static readonly (string Tile, (int X, int Y, int State)[] At)[] Sets =", "    ["]
    for name, L in sets: out += said(name, L)
    out += ["    ];", ""]
    WAY = dict(front="South", back="North", east="East", west="West"); num = lambda v: ("%.1f" % v).rstrip("0").rstrip(".")
    out += ["    /// <summary>Every place for somebody: what for, where in pixels, which way they look, how high they sit, the line they are drawn on, the company it belongs to, the tile one comes to it from, and where a mug of theirs stands.</summary>", "    public static readonly TavernSpot[] Spots =", "    ["] + [f'        new(TavernSpotKind.{k}, {num(x)}, {num(y)}, SpotWay.{WAY[w]}, {num(s)}, {num(l)}, "{gr}", {fr[0]}, {fr[1]}{"" if m is None else ", %s, %s, %s" % tuple(num(v) for v in m)}),' for k, x, y, w, s, l, gr, m, fr in spots] + ["    ];", ""]
    for name, note in (("Hearth", "The great hearth"), ("Mole", "The mole"), ("Fire", "The fire in the yard"), ("Tree", "The maple in the court, which the rest is found from"), ("Donkey", "The donkey"), ("Sign", "The sign's post")): out += [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y) {name} = {C(S.far[name])};", ""]
    out += ["    /// <summary>The lamps on posts, the stalls, the tubs.</summary>", f"    public static readonly (int X, int Y)[] Lamps = [{', '.join(map(C, S.lamps))}], Stalls = [{', '.join(map(C, S.stalls))}], Tubs = [{C(S.far['Tub0'])}, {C(S.far['Tub1'])}], Beds = [{', '.join(map(C, S.beds))}];", "", "    /// <summary>The hall, for whoever asks who is in it; and the whole house.</summary>", f"    public static readonly (int X0, int Y0, int X1, int Y1) Hall = ({V.HX + 12}, {V.HY + 1}, {V.HX + 31}, {V.HY + 14}), House = ({V.HX}, {V.HY}, {V.HX + 56}, {V.HY + 29});", "}", ""]
    open("src/Game.Sim/Content/AmberhollowPlan.cs", "w", newline="\n").write("\n".join(out))


# ------------------------------------------------------------------------------------------------------------ pictures

def patches(path, room, wall):
    out = [XG.HEAD + "TerrainPainter.Patches.cs says what each is.", "", "namespace Game.Art;", "", "static class TavernPatches", "{"] + XG.written("Path", path, note="What lies on the grass and the earth of the yard, a tile each: '.' what is under it, '%' its shade.") + XG.written("Room", room, note="The floors of the house with their rugs, and the shade of all that stands in it.") + XG.written("Walls", wall, note="Its walls, 16 by 24 to a tile.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/TavernPatches.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


def drawings(p, S):
    out = [XG.HEAD + "ObjectArt.Tavern.cs and Rendering/Scene.Tavern.cs say what each is.", "", "namespace Game.Art;", "", "static class TavernDrawings", "{"]; names = []; bare = XG.without
    for k, (_, name, s, g, back, cast) in enumerate(S.pictures["Things"]): n = f"{name}{k}"; out += XG.picture(n, s, g); names.append(f"new({n}, {back}, {str(cast).lower()})")
    out += ["    /// <summary>What stands in the house and out of doors, each told from the tile it is drawn from: its picture, how far north of that tile's south edge its base line is, and whether it throws a shadow of its own.</summary>", "    public static GroveThing[] Things => [" + ", ".join(names) + "];", ""]
    out += XG.several("Trees", [bare(Y.autumn(k, sd)) for k, sd in S.designs], "The owner's trees in amber, gold and russet, by the tile's state.") + XG.several("Bushes", [bare(N.of("Bush", v)) for v in S.bushes], "Bushes turned gold, and some in berry.")
    tree = Y.court_tree(); out += XG.picture("Maple", bare(tree), note="The old maple of the court.")
    out += XG.several("Lamps", [bare(Y.lamp_post(0.0)), Y.lamp_post(1.0)], "A lamp on a post: dark, and lit.") + XG.several("Jars", [bare(Y.glass_light(k, 0.0)) for k in range(3)] + [Y.glass_light(k, 1.0) for k in range(3)], "Lights in jars, three kinds; then the same lit.")
    out += XG.picture("Pole", bare(V.pole()), note="What the strings of lights hang from.") + XG.reel("Sign", [bare(Y.sign(k)) for k in (0.0, -1.6, -0.8, 0.8, 1.6)], "The sign with the sleeping mole, hanging still and swung to either side.")
    out += XG.reel("Hearth", [L.hearth(k / 12.0) for k in range(12)], "The great hearth, twelve frames, eight a second.") + XG.reel("Fire", [L.campfire(k / 12.0) for k in range(12)], "The fire in the yard, the same.") + XG.reel("Mole", [bare(L.mole(k / 12.0)) for k in range(12)], "The mole breathes: twelve frames, three seconds and a half.")
    for name, make, n, note in (("Stove", R.stove, 8, "The stove in the kitchen"), ("Oven", M.oven, 8, "The bread oven"), ("Kettle", lambda t: L.kettle(t / 3), 12, "The brewing kettle"), ("Boiler", M.bath_stove, 8, "The boiler of the bathhouse"), ("IronStove", M.iron_stove, 6, "A round-bellied stove"), ("LowStove", lambda t: M.iron_stove(t, 24), 6, "The one in the long room")): out += XG.reel(name, [make(k / 4.0) for k in range(n)], f"{note}, eight frames a second.")
    out += XG.reel("Tub", [lit(L.tub(k / 12.0)) for k in range(12)], "A tub of hot water that bubbles, twelve frames, six a second.") + XG.reel("Brew", brewing(), "What is in the open vat, and works: twelve frames, six a second, each laid over the vat itself.") + XG.picture("LuteStands", bare(P.lute_stand()), note="The lute on its stand.")
    for k, (n, make, x, y) in enumerate(V.beds()):
        full = (0, 1, 2, 3) if n in ("good", "pair") else (0, 1); out += XG.reel("Bed" + "ABCDEFGHIJKLMNOP"[k], [bare(make(w)) for w in full], f"The bed {k}, in the room called {n}: empty, and with somebody in it.")
    out += [f"    public static Drawing[][] Beds => [{', '.join('Bed' + 'ABCDEFGHIJKLMNOP'[k] for k in range(len(V.beds())))}];", "    /// <summary>Where each has its foot.</summary>", f"    public static readonly (int X, int Y)[] BedsAt = [{', '.join('(%d, %d)' % (OX + x, OY + y) for _, _, x, y in V.beds())}];", ""]
    out += XG.several("Stalls", [lit(L.stall(k)) for k in (0, 1)], "The two stalls, bare but for a folded cloth, and the lamps at their corners.")
    out += XG.several("Wares", [q for who in W.WARES for q in laid_out(who)], f"What those who trade lay out on them, each in three parts from the west: {', '.join(who.capitalize() for who in W.WARES)}.")
    out += XG.reel("DonkeyStands", [bare(DS.donkey(k / 16)) for k in range(16)], "The donkey, its head up: sixteen frames, six a second.") + XG.reel("DonkeyEats", [bare(DS.donkey(k / 16, "down")) for k in range(16)], "And down at the hay, the same.") + XG.reel("DonkeyBows", [bare(DS.bows(k / 4)) for k in (1, 2, 3)], "On the way from the one to the other.")
    out += XG.several("Hens", [bare(Y.hen(look, k, w)) for k in range(3) for look in ("stand", "peck") for w in (1, -1)], "Hens, white, brown and speckled: standing to the east and to the west, pecking to the east and to the west.")
    for name, i, note in (("Windows", 3, "The windows of the house, lit from within: what of its walls shines out of an evening"), ("Sunny", 4, "What of its walls the day falls on within, through those windows")):
        rows = [q for r in p.home.rows if r[i] is not None and r[i].on.any() for q in parted(XG.lower(r[i], r[2]), r[1], r[2])]; out += XG.several(name, [q for q, _, _ in rows], f"{note}.") + ["    /// <summary>Where each is, and its base line.</summary>", f"    public static readonly (int X, int Y)[] {name}At = [{', '.join('(%d, %d)' % (round(m), round(f)) for _, m, f in rows)}];", ""]
    small = tabled(); out += XG.several("Tabled", [s for s in small], "What a guest has before them: a mug full, half, empty; a plate of stew, of bread and cheese, of pie, an empty one; a cup of tea.")
    while out[-1] == "": out.pop()
    open("src/Game.Client/Art/TavernDrawings.g.cs", "w", newline="\n").write("\n".join(out + ["}", ""]))


def lit(s):
    """A sheet without its shadow, but with what shines in it."""
    q = XG.without(s); q.glow = s.glow; return q


def brewing(n=12):
    """What moves in the vat, frame by frame: every pixel that is ever another than in the vat as it stands."""
    still = L.vat_stone(); frames = [L.vat(k / n) for k in range(n)]; m = np.zeros(still.on.shape, bool)
    for f in frames: m |= f.on & (~still.on | (np.abs(f.rgb.astype(F) - still.rgb.astype(F)).max(2) > 0))
    out = []
    for f in frames: q = Sheet(m.shape[1], m.shape[0], f.ox, f.oy); q.on[:] = m & f.on; q.rgb[q.on] = f.rgb[q.on]; q.cast = q.glow = None; out.append(q)
    return out


def laid_out(who):
    """What of a stall is another when somebody's things lie on it, in three parts, cut where there is least to cut."""
    full, empty = Y.stall(who), Y.stall(); on = full.on & (~empty.on | (np.abs(full.rgb - empty.rgb).max(2) > 1e-6)); cols = on.sum(0); near = lambda x: min(range(full.ox + x - 4, full.ox + x + 5), key=lambda c: (cols[c - 1:c + 1].sum(), abs(c - full.ox - x))); cuts = (0, near(-9), near(9), on.shape[1]); out = []
    for a, b in zip(cuts, cuts[1:]): q = Sheet(on.shape[1], on.shape[0], full.ox, full.oy); q.on[:, a:b] = on[:, a:b]; q.rgb[q.on] = full.rgb[q.on]; q.cast = q.glow = None; out.append(q)
    return out


def parted(s, x, y, wide=96):
    """A long sheet in pieces, each what shines within so many pixels of it: (piece, where its foot is, its line). Those with nothing in them are left out."""
    out = []; n = s.on.shape[1]
    for a in range(0, n, wide):
        on = s.on[:, a:a + wide]
        if not on.any(): continue
        cols = np.nonzero(on.any(0))[0]; c0, c1 = a + int(cols[0]), a + int(cols[-1]) + 1; q = Sheet(c1 - c0, s.on.shape[0], 0, s.oy); q.on[:], q.rgb[:] = s.on[:, c0:c1], s.rgb[:, c0:c1]; q.cast = q.glow = None; out.append((q, x - s.ox + c0, y))
    return out


def tabled():
    """What stands before a guest, each told from its own foot on the table."""
    out = []
    def on(paint, high=14):
        v = P.Vox(18, 12, high); paint(v); s = v.sheet(cast=False); s.cast = s.glow = None; out.append(s)
    on(lambda v: P.mug(v, 0, -3, 0, True)); on(lambda v: P.mug(v, 0, -3, 0, False)); on(lambda v: P.mug(v, 0, -3, 0, False, -1)); [on(lambda v, k=k: P.plate(v, 0, -4, 0, k)) for k in range(4)]; on(lambda v: R.cup(v, 0, -3, 0)); return out


def places():
    """What hangs and what shines there, for the client alone: in pixels from the place's north-west corner."""
    out = [XG.HEAD + "Rendering/Scene.Tavern.cs uses it.", "", "namespace Game.Art;", "", "static class TavernPlaces", "{", "    /// <summary>The strings of lights: from where to where, how far one sags, the line it hangs over; and where on it which jars hang.</summary>", "    public static readonly (int X0, int Y0, int X1, int Y1, int Sag, int Line, (int X, int Y, int Kind)[] Hangs)[] Cords =", "    ["]
    for A, B_, sag, sd, s, line, hang in V.cords(): out.append("        (%d, %d, %d, %d, %d, %d, [%s])," % (*map(round, A), *map(round, B_), sag, line, ", ".join("(%d, %d, %d)" % q for q in hang)))
    tx, ty = int(V.TREE[0] * 16), int(V.TREE[1] * 16); out += ["    ];", "", "    /// <summary>The jars that hang in the maple.</summary>", f"    public static readonly (int X, int Y, int Kind)[] Hung = [{', '.join('(%d, %d, %d)' % (tx + a, ty - up, k) for a, up, k in Y.HUNG)}];", ""]
    q = lambda name, x, y, note: [f"    /// <summary>{note}.</summary>", f"    public static readonly (int X, int Y) {name} = ({int(round(x))}, {int(round(y))});", ""]; room = lambda n, x, y: (V.room(n)[0] + x + OX, V.room(n)[1] + y + OY); px = lambda c: (c[0] * 16, c[1] * 16)
    for name, c, note in (("Hearth", room("hall", 184, 26), "The great hearth's foot"), ("Mole", room("hall", 242, 50), "The mole's"), ("Stove", room("kitchen", 17, 22), "The stove's in the kitchen"), ("Oven", room("kitchen", 97, 28), "The oven's"), ("Kettle", room("brew", 34, 56), "The kettle's"), ("Vat", room("brew", 92, 40), "The open vat's"), ("Boiler", room("bath", 26, 30), "The boiler's"), ("SnugStove", room("snug", 129, 15), "The stove's in the snug"), ("LongStove", room("long", 134, 102), "And in the long room"), ("Lute", room("hall", 216, 180), "The lute's stand"), ("Fire", px(V.CAMP), "The fire in the yard"), ("Sign", px(V.SIGN), "The sign"), ("Donkey", px(V.DONKEY), "The donkey"), ("ShedLight", (V.SHED[0] * 16 + 15, V.SHED[1] * 16 - 53), "The jar that hangs in its stall"), ("Tree", px(V.TREE), "The old maple"), ("Door", (OX + 23.5 * 16, OY + 16 * 16), "The house's door"), ("House", (OX, OY), "Its north-west corner")): out += q(name, *c, note)
    out += ["    /// <summary>The two tubs, the stalls, and the lamps on posts.</summary>", "    public static readonly (int X, int Y)[] Tubs = [(%d, %d), (%d, %d)], Stalls = [%s], Lamps = [%s];" % (*room("bath", 32, 84), *room("bath", 82, 84), ", ".join("(%d, %d)" % (round(x * 16), round(y * 16)) for x, y in V.STALLS), ", ".join("(%d, %d)" % (round(x * 16), round(y * 16)) for x, y in V.POSTS)), ""]
    hens = ", ".join("(%d, %d)" % (round(x * 16), round(y * 16)) for _, _, _, x, y in V.HENS); out += ["    /// <summary>Where the hens go about.</summary>", f"    public static readonly (int X, int Y)[] Hens = [{hens}];", "}", ""]; open("src/Game.Client/Art/TavernPlaces.g.cs", "w", newline="\n").write("\n".join(out))


if __name__ == "__main__":
    p = Whole(); what = sys.argv[1:] or ["plan", "patches", "drawings"]; path, room = pieces(p); wall = walls(p); S = standing(p); print("path", len(path), "room", len(room), "wall", len(wall), "things", len(S.pictures["Things"]))
    plan(p, S, path, room, wall) if "plan" in what or "drawings" in what else None
    if "patches" in what: patches(path, room, wall)
    if "drawings" in what: drawings(p, S); places()
