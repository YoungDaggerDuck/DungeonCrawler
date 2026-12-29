# What stands, grows and lies in the hollows of the harder rock (milestone 25, decision 0182), written out of the mock-ups the owner approved on 28 December 2026 (shells.py, caveforms.py: "This is so fucking good! Now proceed!"):
#
#   src/Game.Client/Art/RimDrawings.g.cs      rimstone: dripstone, nests of cave pearls and empty ones, the round-leaved dewleaf on land and on the water, the low cupleaf in mint and in coral, and what is left of each once it is picked
#   src/Game.Client/Art/SlateDrawings.g.cs    slate: shells and prints in the stone of the floor, shells in the front of a wall, leaves of slate, curlfern; the stone forest's trees, trunks and lengths; the lamp snail
#   src/Game.Client/Art/GemDrawings.g.cs      deeprock: crystals large, small and just come up, in four colours; what grows out of a wall; round stones, open and shut; flowers of stone; the gem beetle
#
# What lies in stone (a shell, a print) is two pictures: its own pixels, and round them what the stone's edge does to the light, as letters for so much dark or light over whatever ground it lies on (ObjectArt.Hollows.cs, Relief).
#
#   python3 -W ignore tools/mockups/export_hollows.py [rim] [slate] [gem] [sheet=out.png]      (some three minutes for all)

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wonderkit import *  # noqa: E402,F403
import caveforms as C  # noqa: E402
import shells as S  # noqa: E402
from export_temple import many  # noqa: E402
from kit import Sheet, h  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
HEAD = "// Written by tools/mockups/export_hollows.py from the mock-ups the owner approved (28 December 2026). Never edited by hand: change the\n// script and run it again. ObjectArt.Hollows.cs says what each is."
F = np.float32
SHOWN = []


def fewer(s, steps=3):
    """The same with its colours drawn together to the nearest of so many levels, so that there is a letter for each."""
    if s is None: return None
    o = Sheet(s.on.shape[1], s.on.shape[0], s.ox, s.oy); o.on[:] = s.on; o.rgb[:] = np.clip(np.round(s.rgb / steps) * steps, 0, 255); return o


def pair(s):
    """A thing and what of it shines."""
    g = getattr(s, "glow", None); return (fewer(s), fewer(g)) if g is not None and g.on.any() else fewer(s)


# ---- what lies in the stone

class Stone:
    """A piece of plain floor, or of a wall's front, for a shell or a print to be pressed into (shells.py's own hand does it)."""
    BASE = np.array([74, 89, 113], F)

    def __init__(self, w, tall, wall=False):
        self.W, self.H = w, tall; self.Y, self.X = np.mgrid[0:tall, 0:w].astype(F); self.img = np.ones((tall, w, 3), F) * self.BASE; self.floor = np.ones((tall, w), bool); self.face = self.floor.copy()
        if wall: self.face[:] = False; self.face[4:20, 4:20] = True

    def keep_free(self, *a): pass

    def taken_out(self, ox, oy):
        """Its own pixels as one picture, and as another what it does to the stone round it: a tone of black or white for so much darker or lighter."""
        r = self.img / self.BASE; same = (np.abs(r - r.mean(2, keepdims=True)).max(2) < 0.012); k = r.mean(2); own, rim = Sheet(self.W, self.H, ox, oy), Sheet(self.W, self.H, ox, oy); m = ~same; own.on[:] = m; own.rgb[m] = np.round(self.img[m] / 3) * 3
        d = same & (np.abs(k - 1) > 0.02); step = np.round(np.where(k < 1, (1 - k) * 20, (k - 1) * 20)).astype(int); rim.on[:] = d; rim.rgb[:] = np.where((k < 1)[..., None], np.stack([np.zeros_like(step), np.zeros_like(step), step], -1), np.stack([np.full_like(step, 255), np.full_like(step, 255), step], -1)); return own, rim


def shell(r, kind, seed, cover, opal=0.0, wall=False, **q):
    """A shell in the stone; in a wall's front its foot is the middle of the front's lower edge."""
    m = 24 if wall else int(2 * r + 22); st = Stone(m, m, wall); x, y = (12 + 2 * (h(seed, 1, 71) - 0.5), 12 + 2 * (h(seed, 2, 71) - 0.5)) if wall else (m / 2, m / 2); S.Shells.fossil(st, x, y, r, kind, seed, cover, opal, wall, **q)
    own, rim = st.taken_out(12, 20) if wall else st.taken_out(m // 2, m // 2 + 7); g = Sheet(own.on.shape[1], own.on.shape[0], own.ox, own.oy); sh = getattr(st, "shine", np.zeros((m, m), F)); g.on[:] = own.on & (sh > 0.05); g.rgb[:] = own.rgb; return own, (g if g.on.any() else None), rim


def pressed(name, flip=False):
    """A print: what is raised a little is lighter, what lies deeper darker."""
    rows = S.PRINTS[name]; rows = [r[::-1] for r in rows] if flip else rows; w, tall = max(len(r) for r in rows) + 4, len(rows) + 4; rim = Sheet(w, tall, w // 2, tall // 2 + 7); on = np.zeros((tall, w), int)
    for j, r in enumerate(rows):
        for i, c in enumerate(r): on[j + 2, i + 2] = {"a": 1, "c": 2}.get(c, 0)
    under = np.zeros_like(on, bool); under[1:, 1:] = on[:-1, :-1] > 0; under &= on == 0; rim.on[:] = (on > 0) | under
    rim.rgb[on == 1] = (150, 168, 178); rim.rgb[on == 2] = (178, 191, 193); rim.rgb[under] = (0, 0, 4); return rim


# ---- the lists

def rim():
    drips = ((0, 5.0, 20), (1, 4.4, 13), (8, 5.0, 18), (5, 4.2, 12), (3, 5.0, 21), (6, 4.4, 13), (7, 3.4, 8), (2, 3.6, 9), (9, 3.6, 9))
    q = dict(Drips=([pair(C.drip(*d)) for d in drips], "Dripstone: tall, middling, and the last three small."),
             Nests=([pair(C.nest(k, (6.0, 6.4, 5.0, 5.6)[k], (4, 5, 3, 1)[k])) for k in range(4)], "Cups with cave pearls in them."), Empty=([bare(k) for k in range(4)], "The same with none."),
             Dewleaf=([pair(C.dropleaf(k, 0.82, 4 if k % 3 else 3)) for k in range(7)], "The round-leaved dewleaf, a drop on each leaf."), DewStub=([pair(C.dropleaf(k, 0.50, 2)) for k in (1, 4, 6)], "What is left of it."),
             Cupleaf=([pair(C.cupleaf(k * 3, 0.76, 6, C.CUPLEAF)) for k in range(6)], "The low cupleaf."), Coral=([pair(C.cupleaf(k * 3 + 1, 0.80, 6, C.CORAL)) for k in range(6)], "And the one that flowers."), CupStub=([pair(C.cupleaf(k * 3 + 2, 0.46, 5, C.CUPLEAF)) for k in range(3)], "What is left of either."),
             Floating=([pair(C.floatleaf(k, 2 + int(2.2 * h(k, 1, 914)), k in (1, 2, 5))) for k in range(6)], "Dewleaf that has come down on the water."))
    return "RimDrawings", q


def bare(k):
    """A cup with no pearl in it."""
    s = C.nest(k, (6.0, 6.4, 5.0, 5.6)[k], 0); g = s.glow; b = C.nest(k + 40, (6.0, 6.4, 5.0, 5.6)[k], 1); m = g.on; s.rgb[m] = C.CUP[1]; low = m & ~shifted(m, 0, -1); s.rgb[low] = C.CUP[2]; return fewer(s)


def fallen(k):
    """The leaves that came down from a stone tree: small ones of opal, thick about its foot and thinner outward. Its foot is the tree's."""
    W, T = 88, 60; s = Sheet(W, T, W // 2, T // 2 + 4)
    for i in range(26):
        a, d = 6.2832 * h(i, k, 992), 34 * h(i, k + 9, 993) ** 0.7; x, y = int(s.ox + np.cos(a) * d), int(s.oy - 4 + np.sin(a) * d * 0.7); r_ = np.asarray(C.OPAL[int(2.6 * h(i, k, 995))])
        for j, row in enumerate(C.LEAVES[int(5 * h(i, k, 994))]):
            for u, ch in enumerate(row):
                if ch != "." and 0 <= y + j < T and 0 <= x + u < W: s.on[y + j, x + u] = True; s.rgb[y + j, x + u] = r_[{"a": 3, "b": 2, "c": 1}[ch]]
    return fewer(s)


def slate():
    slabs = ((0, 9, 3.6, 15, 0.30, 0.45), (2, 11, 3.6, 11, 0.30, 0.30), (3, 8, 4.0, 17, 0.25, 0.60), (5, 7, 3.4, 9, 0.35, 0.50), (7, 10, 3.6, 13, 0.30, 0.40), (8, 9, 3.6, 14, 0.30, 0.50))
    floor = [shell(7.8, "bronze", k, 0.14) for k in (102, 106, 114, 118)] + [shell(7.2, "bronze", k, 0.24) for k in (107, 112)] + [shell(7.6, "chalk", k, 0.16) for k in (106, 111, 120)]
    opal = [shell(7.6, "bronze", k, 0.12, 1.0) for k in (102, 106, 117)] + [shell(7.2, "chalk", k, 0.14, 1.3) for k in (100, 107, 110)]
    great = [shell(16.5, "bronze", s, c, 0.72, False, turns=2.7, grow=2.1, ribs=26) for (s, c) in ((5, 0.24), (11, 0.16))]
    wall = [shell(6.6, kind, k, 0.05, 0, True) for (kind, k) in (("bronze", 100), ("bronze", 110), ("chalk", 112), ("bronze", 118), ("chalk", 100), ("bronze", 121), ("bronze", 104))]; wopal = [shell(6.6, "bronze", k, 0.05, 1.1, True) for k in (102, 110, 113, 121)]
    trees = [C.stonetree(*q) for q in ((0, 7.4, 46, 1.0, 74), (1, 6.8, 40, 0.9, 60), (3, 7.0, 42, 0.90, 62), (5, 6.2, 36, 0.8, 44))]
    trunks = [C.stonetrunk(*q) for q in ((0, 8.0, 34), (1, 8.6, 50, (0.06, 0), 6, 3), (3, 6.4, 22, (-0.1, 0), 5, 1), (4, 8.4, 28, (-0.05, 0), 5, 2), (6, 7.0, 16, (0.08, 0), 5, 1), (7, 6.6, 26, (0.04, 0), 5, 2))]; stumps = [C.stonetrunk(*q) for q in ((2, 8.0, 9, (0, 0), 6, 0), (5, 7.4, 8, (0, 0), 6, 0))]
    drums = [C.stonedrum(*q) for q in ((0, 6.2, 12, 0.35), (1, 6.0, 12, 0.42), (3, 5.9, 11, 0.38), (2, 6.6, 12, 2.4), (7, 5.6, 10, 1.1), (8, 6.4, 13, 0.8))]
    own = lambda L: [(a, g) if g is not None else a for (a, g, _) in L]; edge = lambda L: [e for (_, _, e) in L]
    q = dict(Shells=(own(floor), "Shells in the floor: bronze and chalk."), ShellsIn=(edge(floor), "What the stone's edge does round each."), Opals=(own(opal), "Those that turned to opal."), OpalsIn=(edge(opal), ""), Great=(own(great), "The great ones, over two tiles by two."), GreatIn=(edge(great), ""),
             InWall=(own(wall), "Shells in the front of a wall."), InWallIn=(edge(wall), ""), OpalWall=(own(wopal), "And opal ones."), OpalWallIn=(edge(wopal), ""), Prints=([pressed(n, f) for (n, f) in (("fern", 0), ("fish", 0), ("three", 0), ("coil", 0), ("leaf", 0), ("fern2", 1), ("fish", 1), ("leaf", 1))], "Prints of what lived there."),
             Slabs=([pair(C.slab(*s)) for s in slabs], "Leaves of slate that lean."), Curlfern=([pair(C.curlfern(i, 0.85 + 0.3 * h(i, 1, 933), 3 + (h(i, 2, 933) > 0.6))) for i in range(6)], "The fern that is rolled up like the shells."), CurlStub=([pair(C.curlfern(i, 0.34, 2)) for i in (1, 4)], "What is left of it."),
             Trees=([pair(t) for t in trees], "Trees of stone, with leaves of opal."), Fallen=([fallen(k) for k in range(3)], "What came down from them."), Trunks=([pair(t) for t in trunks], "Those that broke off."), Stumps=([pair(t) for t in stumps], "What is left of one that was felled."), Lengths=([pair(t) for t in drums], "And those that lie, in lengths."),
             Snail=([pair(C.lampsnail(k)) for k in (0, 1)] + [tiny(SNAIL_FRONT, snail_tones(), "oefg", 5, 10), tiny(SNAIL_BACK, snail_tones(), "oefg", 5, 10)], "The lamp snail: two steps, looking east; toward us; and away."))
    return "SlateDrawings", q


def tiny(rows, tones, glows, ox, oy):
    """A small creature written out by hand, in the tones of the one the owner approved: the same animal from in front and from behind."""
    w = max(len(r) for r in rows); s, g = Sheet(w, len(rows), ox, oy), Sheet(w, len(rows), ox, oy)
    for j, r in enumerate(rows):
        for i, ch in enumerate(r):
            if ch == ".": continue
            s.on[j, i] = True; s.rgb[j, i] = tones[ch]
            if ch in glows: g.on[j, i] = True; g.rgb[j, i] = tones[ch]
    s.glow = g; return pair(s)


SNAIL_FRONT = ("..a....a..", "..b.oo.b..", "..bofgob..", "..oeffeo..", ".oefgffeo.", ".oeffgfeo.", "..oeeeeo..", "..bccccb..", ".bcddddcb.", ".abbccbba.")
SNAIL_BACK = ("...oooo...", "..oeffeo..", ".oefggffo.", ".ofgoogfo.", ".ofgogffo.", ".oefffgeo.", "..oeffeo..", "..bceecb..", "..bcddcb..", "...abba...")


def snail_tones(): return dict(a=C.SNAIL[1], b=C.SNAIL[2], c=C.SNAIL[3], d=C.SNAIL[4], o=C.HONEY[1], e=C.HONEY[2], f=C.HONEY[3], g=C.HONEY[5])


BUG_FRONT = (("..dee...", ".dfgge..", ".efhgfe.", ".defged.", "l.deed.l", ".l.cc.l.", "l.m..m.l"), ("..dee...", ".dfgge..", ".efhgfe.", "ldefgedl", "..deed..", "l..cc..l", ".lm..ml."))
BUG_BACK = (("..m..m..", "l..cc..l", ".l.ee.l.", "..dfge..", "l.efhge.", ".defgfd.", "..deed.."), (".m....m.", ".l.cc.l.", "l..ee..l", "..dfge..", ".lefhgel", ".defgfd.", "..deed.."))


def bug_tones(t): return dict(l=C.ROOT[3], m=C.ROOT[5], c=C.ROOT[2], d=t[1], e=t[2], f=t[3], g=t[4], h=t[6])


HUES = (("Rose", C.ROSE), ("Violet", C.VIOLET), ("Aqua", C.AQUA), ("Gold", C.GOLD))


def gem():
    large, small, seeds = ((0, 5, 3.4, 18, 6.4), (12, 5, 3.2, 15, 6.0), (20, 5, 3.0, 14, 6.0), (14, 6, 3.4, 17, 6.8), (1, 6, 3.6, 16, 6.8), (18, 5, 3.3, 16, 6.4)), ((11, 4, 2.8, 11, 5.0), (13, 3, 2.8, 10, 4.6), (16, 4, 3.0, 12, 5.4), (24, 3, 2.6, 9, 4.6)), ((60, 3, 1.8, 5.5, 2.8), (61, 3, 1.8, 5.5, 2.8), (63, 3, 1.8, 5.5, 2.8)); q = {}
    for (n, tones) in HUES:
        q["Large" + n] = ([pair(C.gems(*s, tones)) for s in large], f"Crystals, {n.lower()}: large,"); q["Small" + n] = ([pair(C.gems(*s, tones)) for s in small], "small,"); q["Seed" + n] = ([pair(C.gems(*s, tones)) for s in seeds], "and just come up.")
        q["OnWall" + n] = ([pair(C.wallgems(k, tones, m, t)) for (k, m, t) in ((3, 5, 13), (11, 4, 11.5), (19, 5, 14), (30, 4, 12.5))], "Out of a wall."); q["Geode" + n] = ([pair(C.geode(s, r, tones, o)) for (s, r, o) in ((0, 7.0, 0.62), (4, 7.2, 0.62), (1, 6.4, 0.62))], "A round stone broken open.")
        q["Flower" + n] = ([pair(C.stoneflower(s, b, k, tones)) for (s, b, k) in ((232, 0.66, 6), (247, 0.58, 5), (374, 0.70, 6), (61, 0.62, 5), (180, 0.56, 6))], "A flower of stone."); q["Beetle" + n] = ([pair(C.gembug(tones, k)) for k in (0, 1)] + [tiny(r, bug_tones(tones), "fgh", 4, 7) for r in BUG_FRONT + BUG_BACK], "A gem beetle: two steps looking east, toward us, and away.")
    q["Shut"] = ([pair(C.geode(s, r, C.VIOLET, 0.0)) for (s, r) in ((2, 5.4), (5, 5.0), (6, 5.6), (7, 5.2))], "Round stones nobody has broken."); return "GemDrawings", q


def main():
    asked = [a for a in sys.argv[1:] if "=" not in a]; out = dict(a.split("=") for a in sys.argv[1:] if "=" in a)
    for (name, make) in (("rim", rim), ("slate", slate), ("gem", gem)):
        if asked and name not in asked: continue
        cls, lists = make(); text = [HEAD, "", "namespace Game.Art;", "", f"static class {cls}", "{"]
        for (n, (items, note)) in lists.items(): text += many(n, items, note)
        with open(os.path.join(ROOT, "src", "Game.Client", "Art", cls + ".g.cs"), "w") as f: f.write("\n".join(text).rstrip() + "\n}\n")
        SHOWN.append((cls, lists))
    if "sheet" in out: sheet(out["sheet"])


def sheet(path):
    from PIL import Image
    ims = []
    for (cls, lists) in SHOWN:
        W = 620; im = np.zeros((2400, W, 3), F); im[:] = (74, 89, 113) if cls == "SlateDrawings" else (56, 78, 82) if cls == "RimDrawings" else (79, 49, 66); y, x, tall, right = 4, 4, 0, 0
        for (n, (items, _)) in lists.items():
            if n.endswith("In"): continue
            for k, it in enumerate(items):
                s = it[0] if isinstance(it, tuple) else it; e = lists.get(n + "In"); ys, xs = np.nonzero(s.on); a, b, c, d = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
                if x + d - c + 5 > W: x, y, tall = 4, y + tall + 6, 0
                q = im[y:y + b - a, x:x + d - c]
                if e is not None:
                    r = e[0][k]; m = r.on[a:b, c:d]; v = r.rgb[a:b, c:d]; z = v[..., 2:3] / 20.0; q[m] = np.where(v[..., :1] < 1, q * (1 - z), q + (255 - q) * z * 0.4)[m]
                m = s.on[a:b, c:d]; q[m] = s.rgb[a:b, c:d][m]; x += d - c + 5; tall = max(tall, b - a); right = max(right, x)
            x += 6
        ims.append(np.clip(im[:y + tall + 4, :right], 0, 255).astype(np.uint8))
    for k, im in enumerate(ims): Image.fromarray(im).resize((im.shape[1] * 3, im.shape[0] * 3), 0).save(path.replace(".png", f"-{k}.png"))


if __name__ == "__main__": main()
