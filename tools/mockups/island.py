# The island, seen whole (the plan's first step, 26 December 2026): what a world's generation would lay out, sketched for the owner to choose its feel from before any of it is built. One picture pixel is four tiles.
#
# An island of about 2,000 tiles across with everything the game has today on it: the Hollows in a calm valley inland, their ring of rimstone and its two gates; Mossdeep on its wet side and the Cinderways on
# its dry side, running into one another; natural places under the sky; and all round it a beach, shallows one wades, a shelf of deep water and the deep where the world ends. It is mostly rock and never solid:
# ways lead from home to the coast that nobody built, valleys open to the sky, a river's banks, long caves under the high rock, and the beach itself.
#
# A sketch to look at, not the game's code. The game's own would take no sine, cosine or power (Gen's rule); nothing here needs one that a field and a whole-number bearing cannot give.
#
#   python3 -I tools/mockups/island.py out-folder

import os
import random
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from brush import field  # noqa: E402
from kit import hexc, words  # noqa: E402

F = np.float32
T = 4                                                                            # tiles to a pixel
C = {k: np.array(hexc(v), F) for k, v in dict(
    deep="#0d2844", deeper="#081a30", shelf="#1b6486", shelf2="#217997", shallows="#73d5ca", surf="#c2ecdc", beach="#e8c88f", cliff="#4a382c",
    hollows="#5a4030", hollows_open="#8a6a4a", rim="#8b8ea0", moss="#22382f", moss_open="#49705a", cinder="#30222a", cinder_open="#7d6558", border="#2a2d2c",
    meadow="#9ccc3f", grove="#e8a2bf", skywell="#dcb872", pond="#4fb0d6", valley="#86bb3c", river="#58b8f0", cave="#b89a6a", glow="#5fd6c0").items()}
INK, DIM, GOLD = "#f2e8d0", "#a9a08c", "#e8c66a"


def island(seed, S=640, across=2000, ragged=1.0):
    """One island: a picture, and what is on it. `ragged` 0.5 a round shore, 1 bays and capes, 1.6 a shore cut deep."""
    R = random.Random(seed * 7919 + 17); yy, xx = np.mgrid[0:S, 0:S].astype(F); x, y = (xx - S / 2) * T, (yy - S / 2) * T
    ox = oy = 0.0; n = lambda size, k: field(x + ox + 9000 + 131 * seed, y + oy + 9000 + 57 * seed, size, (seed * 13 + k) % 991) - 0.5
    R0 = across / 2
    def shape():
        Q = random.Random(seed * 7919 + 17); f = 1 - np.hypot(x + ox, y + oy) / (0.60 * R0)
        for i in range(Q.choice([3, 4, 4, 5])):
            a, d, r = Q.uniform(0, 6.2832), Q.uniform(0.22, 0.52) * R0 * min(1.25, ragged ** 0.5), Q.uniform(0.36, 0.56) * R0; f = np.maximum(f, 1 - np.hypot(x + ox - d * np.cos(a), y + oy - d * np.sin(a)) / r)
        f = f + ragged * (0.46 * n(540, 1) + 0.24 * n(220, 2) + 0.10 * n(80, 3) + 0.05 * n(34, 4)); land = f > 0.10
        k, lab, stats, _ = cv2.connectedComponentsWithStats(land.astype(np.uint8), connectivity=4); land = lab == (1 + np.argmax(stats[1:, cv2.CC_STAT_AREA]))
        k, lab = cv2.connectedComponents((~land).astype(np.uint8), connectivity=4); land = lab != lab[0, 0]                               # no sea shut inside it
        ys, xs = np.nonzero(land); return land, max(xs.max() - xs.min(), ys.max() - ys.min()) * T, (((xs.max() + xs.min()) / 2 - S / 2) * T, ((ys.max() + ys.min()) / 2 - S / 2) * T)
    for _ in range(7):                                                           # its lobes run together: bays, capes, a waist; it is made as broad as was asked, and then put in the middle
        land, broad, off = shape()
        if abs(broad - across) < 0.04 * across: break
        R0 *= (across / broad) ** 0.9
    ox, oy = off; land, broad, off = shape()
    d_in = cv2.distanceTransform(land.astype(np.uint8), cv2.DIST_L2, 5) * T; d_out = cv2.distanceTransform((~land).astype(np.uint8), cv2.DIST_L2, 5) * T
    # home: inland, in the island's own middle; warmth has a way, and the wet side is across it
    cy, cx = [float(v.mean()) for v in np.nonzero(land)]; cand = np.argwhere((d_in > 0.72 * d_in.max()) & (np.hypot(xx - cx, yy - cy) < 60)); cand = cand if len(cand) else np.argwhere(d_in > 0.8 * d_in.max()); hy, hx = [int(v) for v in cand[R.randrange(len(cand))]]
    hd = np.hypot(xx - hx, yy - hy) * T; ang = R.uniform(0, 6.2832); ux, uy = np.cos(ang), np.sin(ang); side = (xx - hx) * T * ux + (yy - hy) * T * uy
    wet = 0.5 + 0.55 * side / R0 + 0.9 * n(760, 5) + 0.22 * n(240, 6); moss = wet > 0.5
    for i in range(R.randrange(7, 11)):                                           # a little of one land far inside the other
        py, px = [int(v) for v in np.argwhere(land & (hd > 220))[R.randrange(int((land & (hd > 220)).sum()))]]; m = np.hypot(xx - px, yy - py) * T < R.uniform(36, 84) * (1 + 0.8 * n(60, 20 + i)); moss[m] = not moss[py, px]
    edge = np.abs(wet - 0.5) < 0.022
    hollows = hd < 96 + 14 * n(60, 7); rim = (hd < 119 + 14 * n(60, 7)) & ~hollows
    img = np.zeros((S, S, 3), F)
    # the sea: shallows broad in a bay and narrow off a cape, the shelf, the deep; long light bands on the deep
    bay = cv2.blur(land.astype(F), (41, 41)); shal = 9 + 34 * np.clip(bay - 0.30, 0, 0.4) + 10 * n(120, 8); shelf = 120 + 60 * n(300, 9) + 110 * np.clip(bay - 0.2, 0, 0.5)
    band = np.floor((d_out - shelf) / 46 + 2 * n(200, 10)); img[:] = np.where((band % 2 == 0)[..., None], C["deep"], C["deep"] * 0.93); far = np.clip((d_out - shelf - 160) / 260, 0, 1)[..., None]; img[:] = img * (1 - far) + C["deeper"] * far
    s2 = (d_out < shelf); img[s2] = np.where(((d_out - shal) / shelf > 0.45 + 0.3 * n(90, 11))[..., None], C["shelf"], C["shelf2"])[s2]
    img[d_out < shal] = C["shallows"]; img[(d_out < shal) & (d_out > shal - T * 1.2)] = C["shallows"] * 0.86; img[(d_out > 0) & (d_out <= T * 1.01)] = C["surf"]
    sea_img = img.copy()
    # the land: rock by its kind, and what is open in it
    rock = np.where(moss[..., None], C["moss"], C["cinder"]); opened = np.where(moss, n(40, 12) + 0.35 * n(15, 13) > 0.13, np.abs(n(46, 14)) + 0.5 * np.abs(n(19, 15)) < 0.05)
    rock = np.where((opened & moss)[..., None], C["moss_open"], rock); rock = np.where((opened & ~moss)[..., None], C["cinder_open"], rock)
    rock = np.where((edge & ((xx + yy) % 2 == 0))[..., None], C["border"], rock); rock *= (0.92 + 0.16 * (n(26, 16) + 0.5))[..., None]
    rock[hollows] = np.where((n(30, 17) + 0.4 * n(12, 18) > 0.06)[..., None], C["hollows_open"], C["hollows"])[hollows]; rock[rim] = C["rim"] * (0.9 + 0.2 * (n(14, 19)[rim] + 0.5))[..., None]
    img[land] = rock[land]
    # natural places under the sky: by plots, each a round place of its kind
    places, tries = [], 0
    while len(places) < 58 and tries < 4000:
        tries += 1; py, px = R.randrange(S), R.randrange(S)
        if not land[py, px] or d_in[py, px] < 30 or hd[py, px] < 150 or any(np.hypot(px - a, py - b) * T < 105 for a, b, *_ in places): continue
        kind = (R.choice(["meadow", "meadow", "grove", "pond", "meadow"]) if moss[py, px] else R.choice(["skywell", "skywell", "meadow"])); places.append((px, py, kind, R.uniform(16, 40)))
    sky = np.zeros((S, S), bool)
    for i, (px, py, kind, r) in enumerate(places):
        m = np.hypot((xx - px) * T / 1.25, (yy - py) * T) < r * (1 + 1.1 * n(50, 30 + i % 9)); m &= land & (d_in > 14); sky |= m; img[m] = C[kind] * (0.92 + 0.16 * (n(18, 40)[m] + 0.5))[..., None]
        if kind == "pond": img[np.hypot(xx - px, yy - py) * T < r * 0.5] = C["pond"]; img[m & ~(np.hypot(xx - px, yy - py) * T < r * 0.5)] = C["meadow"]
    glade = hd < 26; img[glade] = C["meadow"]
    # ways nobody built. Not a net of roads: stretches of valley open to the sky, each its own length and bent its own way, now a gorge and now a dell; one from each gate, so that leaving home there is
    # somewhere to go; long caves under the rock; rivers from a pond to the sea, whose banks are a way too. Between them the player digs.
    base = R.uniform(0, 6.2832); gates = [(hx + np.cos(a) * 29, hy + np.sin(a) * 29, a) for a in (base + 0.4, base + 0.4 + np.pi * R.uniform(0.8, 1.2))]
    def walk(px, py, a, long, turn=0.34, seaward=0.0, k0=0):
        pts = [(px, py)]
        for k in range(int(long / (1.5 * T))):
            iy, ix = int(np.clip(py, 1, S - 2)), int(np.clip(px, 1, S - 2))
            if not land[iy, ix] or d_in[iy, ix] < 4: break
            a += turn * 2 * float(field(np.array(px * 7.0 + 53.0 * k0), np.array(py * 7.0 + 11.0 * k0), 30, (seed + k0) % 50) - 0.5)
            if seaward or d_in[iy, ix] < 120: gx, gy = d_in[iy, ix + 1] - d_in[iy, ix - 1], d_in[iy + 1, ix] - d_in[iy - 1, ix]; d = (np.arctan2(-gy, -gx) - a + np.pi) % (2 * np.pi) - np.pi; a += max(seaward, 0.10) * d
            px, py = px + np.cos(a) * 1.5, py + np.sin(a) * 1.5; pts.append((px, py))
        return pts
    valleys = [walk(gx_, gy_, a, R.uniform(320, 560), k0=i) for i, (gx_, gy_, a) in enumerate(gates)]; inland = np.argwhere(land & (d_in > 40) & (hd > 170)); to_sea = 0
    for i in range(R.randrange(11, 15)):
        py, px = [int(v) for v in inland[R.randrange(len(inland))]]
        if i % 3 == 0 and places: px, py = places[R.randrange(len(places))][:2]
        pts = walk(px, py, R.uniform(0, 6.2832), R.uniform(160, 620), k0=10 + i); valleys.append(pts)
    for i in range(R.randrange(4, 7)):                                               # and some that come down to the beach
        py, px = [int(v) for v in np.argwhere(land & (d_in > 150) & (d_in < 420))[R.randrange(int((land & (d_in > 150) & (d_in < 420)).sum()))]]; valleys.append(walk(px, py, R.uniform(0, 6.2832), 900, 0.30, 0.16, k0=40 + i))
    way_m = np.zeros((S, S), np.uint8)
    for j, pts in enumerate(valleys):
        for k, (a, b) in enumerate(pts):
            wide = float(field(np.array(k * 0.9 + 31.0 * j), np.array(7.0 * j), 9, 5 + j % 20)); r = 0 if wide < 0.34 else 1 if wide < 0.62 else 2 if wide < 0.80 else 3; cv2.circle(way_m, (int(round(a)), int(round(b))), r, 1, -1)
        e = pts[-1]; to_sea += bool(d_in[int(np.clip(e[1], 0, S - 1)), int(np.clip(e[0], 0, S - 1))] < 30)
    caves = []
    for i in range(R.randrange(4, 7)):                                               # long caves: a way through under the rock, from one place to another
        py, px = [int(v) for v in inland[R.randrange(len(inland))]]; caves.append(walk(px, py, R.uniform(0, 6.2832), R.uniform(240, 520), 0.22, k0=70 + i))
    cave_m = np.zeros((S, S), np.uint8)
    for pts in caves:
        for (a, b) in zip(pts, pts[1:]): cv2.line(cave_m, (int(round(a[0])), int(round(a[1]))), (int(round(b[0])), int(round(b[1]))), 1, 1)
    rivers = []
    for i in range(R.choice([2, 3, 3])):
        src = [q for q in places if q[2] in ("pond", "meadow") and d_in[q[1], q[0]] > 240]
        if not src: break
        px, py, *_ = src[R.randrange(len(src))]; pts = walk(px, py, R.uniform(0, 6.2832), 2600, 0.5, 0.20, k0=90 + i); rivers.append(pts)
        for (a, b) in pts: cv2.circle(way_m, (int(round(a)), int(round(b))), 1, 1, -1)
    way_m = (way_m > 0) & land & ~rim & ~hollows & ~sky; cave_m = (cave_m > 0) & land & ~rim & ~hollows & ~way_m & ~sky
    img[way_m] = C["valley"] * (0.90 + 0.20 * (n(12, 23)[way_m] + 0.5))[..., None]; img[cave_m & ((xx + yy) % 3 != 0)] = C["cave"]
    for pts in rivers:
        for (a, b) in zip(pts, pts[1:]): cv2.line(img, (int(round(a[0])), int(round(a[1]))), (int(round(b[0])), int(round(b[1]))), [float(v) for v in C["river"]], 1)
    img[~land] = sea_img[~land]; count = to_sea + len(rivers)
    # the coast: a beach all round, but for where rock stands in the sea
    cape = cv2.blur(land.astype(F), (25, 25)); cliff = (n(230, 24) + 0.5 * n(90, 25) > 0.17) | (cape < 0.40); bw = np.where(cliff, 0, 9 + 16 * np.clip(bay - 0.35, 0, 0.4) * 2.5 + 6 * n(70, 26)); beach = land & (d_in <= np.maximum(bw, 0)); img[beach] = C["beach"] * (0.94 + 0.12 * (n(16, 27)[beach] + 0.5))[..., None]
    shore = land & (d_in <= T * 1.01) & cliff; img[shore] = C["cliff"]
    # what stands on it that the game has today
    marks = [("home", hx, hy)] + [("gate", gx_, gy_) for gx_, gy_, _ in gates]
    def far_from(least, where):
        for _ in range(4000):
            py, px = R.randrange(S), R.randrange(S)
            if where[py, px] and all(np.hypot(px - a, py - b) * T > least for _, a, b in marks): return px, py
        return None
    for name, least, where in (("temple", 420, land & (d_in > 60) & (hd > 300)), ("temple", 420, land & (d_in > 60) & (hd > 300)), ("temple", 420, land & (d_in > 60) & (hd > 300)), ("blushgrove", 300, land & moss & (d_in > 80) & (hd > 260)), ("amberhollow", 300, land & (d_in > 80) & (hd > 220) & (hd < 520))):
        at = far_from(least, where)
        if at: marks.append((name, *at))
    def mid(pts): return pts[len(pts) // 2]
    def one(mask, near=None):
        q = np.argwhere(mask)
        if not len(q): return None
        if near is not None: q = q[np.argsort(np.hypot(q[:, 1] - near[0], q[:, 0] - near[1]))[:max(1, len(q) // 12)]]
        y_, x_ = q[R.randrange(len(q))]; return (int(x_), int(y_))
    coast = land & (d_in <= T * 1.01); where = dict(valley=mid(max(valleys[2:], key=len)), gateway=mid(valleys[0]), cave=mid(max(caves, key=len)), river=mid(rivers[0]) if rivers else None, beach=one(beach & (d_in < 6)), cliff=one(shore),
                                                    shallows=one(~land & (d_out > 8) & (d_out < shal - 6)), shelf=one(~land & (d_out > shal + 30) & (d_out < shelf - 30)), deep=one(~land & (d_out > shelf + 90) & (d_out < shelf + 200)),
                                                    moss=one(land & moss & ~sky & ~way_m & (d_in > 120) & (hd > 260)), cinder=one(land & ~moss & ~sky & ~way_m & (d_in > 80) & (hd > 200)), border=one(edge & land & (hd > 200)), rim=(hx + 27, hy - 2),
                                                    **{k_: next(((q[0], q[1]) for q in places if q[2] == k_), None) for k_ in ("meadow", "grove", "skywell", "pond")}); told = dict(where=where, seed=seed, across=int(round(broad / 10.0)) * 10, beach=int(round(100 * (coast & ~cliff).sum() / max(1, coast.sum()))), ways=count, valleys=len(valleys), caves=len(caves), rivers=len(rivers), places=len(places), open=int(round(100 * (sky | way_m | beach | glade)[land].mean())), moss=int(round(100 * moss[land & ~hollows & ~rim].mean())))
    return np.clip(img, 0, 255).astype(np.uint8), marks, told


MARK = dict(home=("#ffd95e", 4), gate=("#f2e8d0", 2), temple=("#ffffff", 3), blushgrove=("#ff5fa8", 3), amberhollow=("#ff9a2e", 3))


def picture(seed, k=1, **how):
    """An island as a picture `k` times as large, its marks on it."""
    img, marks, told = island(seed, **how); im = Image.fromarray(img).resize((img.shape[1] * k, img.shape[0] * k), 0); d = ImageDraw.Draw(im)
    for name, x, y in marks:
        colour, r = MARK[name]; r = r * k; x, y = x * k, y * k
        if name == "home": d.polygon([(x, y - r - 1), (x + r + 1, y), (x, y + r + 1), (x - r - 1, y)], fill=colour, outline="#3a2a14")
        elif name == "gate": d.rectangle([x - r, y - r, x + r, y + r], fill=colour, outline="#3a2a14")
        elif name == "temple": d.polygon([(x, y - r - 2), (x + r + 2, y + r + 1), (x - r - 2, y + r + 1)], fill=colour, outline="#22182a")
        else: d.ellipse([x - r - 2, y - r - 2, x + r + 2, y + r + 2], fill="#ffffff", outline="#22182a"); d.ellipse([x - r + 1, y - r + 1, x + r - 1, y + r - 1], fill=colour)
    return im, marks, told


def legend(w):
    im = Image.new("RGB", (w, 118), "#14131a"); d = ImageDraw.Draw(im); x, y = 18, 12
    for key, name in (("hollows", "the Hollows (home)"), ("rim", "rimstone ring"), ("moss", "Mossdeep"), ("cinder", "the Cinderways"), ("meadow", "meadow, glade"), ("grove", "grove"), ("skywell", "skywell"), ("valley", "a way: open valley"), ("cave", "a way: long cave"), ("river", "river"), ("beach", "beach"), ("cliff", "rock in the sea"), ("shallows", "shallows: wade"), ("shelf", "shelf: planks, boat"), ("deep", "the deep")):
        d.rectangle([x, y, x + 22, y + 22], fill=tuple(int(v) for v in C[key]), outline="#3b3a44"); words(im, x + 30, y + 2, name, 17, INK, bold=False); x += 46 + int(d.textlength(name, font=None) * 1.75) + 26
        if x > w - 230: x, y = 18, y + 34
    x += 10
    for name, (colour, r) in MARK.items():
        d.ellipse([x, y + 4, x + 14, y + 18], fill=colour); words(im, x + 22, y + 2, dict(home="home", gate="gate", temple="temple", blushgrove="Blushgrove", amberhollow="Amberhollow")[name], 17, INK, bold=False); x += 40 + len(name) * 11
        if x > w - 160: x, y = 18, y + 34
    return im


def feel(out, seed=8):
    """One seed three ways: how deeply the shore is cut."""
    parts = []
    for k, (ragged, name, says) in enumerate(((0.55, "A round shore", "broad beaches, few capes: calm, easy to walk round"), (1.0, "Bays and capes", "the ten islands are made so: beaches in the bays, rock at the capes"), (2.1, "A shore cut deep", "long inlets and necks of land: more coast, more hidden corners"))):
        im, marks, t = picture(seed, ragged=ragged); cell = Image.new("RGB", (640, 640 + 62), "#14131a"); cell.paste(im, (0, 62)); words(cell, 14, 8, "ABC"[k], 36, GOLD); words(cell, 58, 8, name, 22, INK); words(cell, 58, 36, says, 15, DIM, bold=False); parts.append(cell)
    sheet = Image.new("RGB", (640 * 3 + 24, 702), "#0a0a0e")
    for k, c in enumerate(parts): sheet.paste(c, (k * 652, 0))
    sheet.save(os.path.join(out, "island-shores.png"))


def read(out, seed=3):
    """One island twice as large, with what is on it named."""
    k = 2; im, marks, t = picture(seed, k); W = 640 * k; side = 390; sheet = Image.new("RGB", (W + 2 * side, W + 76), "#0a0a0e"); sheet.paste(im, (side, 76)); d = ImageDraw.Draw(sheet)
    words(sheet, 18, 10, "An island, read", 30, INK); words(sheet, 18, 46, "seed %d · %d tiles across · mostly rock, never solid: ways nobody built lead through it and down to the sea" % (seed, t["across"]), 17, DIM, bold=False)
    w = t["where"]; at = {name: (x, y) for name, x, y in marks}; temple = next((x, y) for name, x, y in marks if name == "temple")
    said = [("Home: the Hollows", "today's first area, in a calm place inland", at["home"]), ("The rimstone ring and a gate", "a copper pick, or the gate's seal", at["gate"]), ("A valley from the gate", "leaving home there is somewhere to go", w["gateway"]),
            ("Mossdeep", "mossrock caverns over loam: the wet side", w["moss"]), ("The Cinderways", "narrow ways in basalt: the dry side", w["cinder"]), ("Where two lands meet", "they run together over 20 to 60 tiles", w["border"]),
            ("A valley", "open to the sky: a gorge here, a dell there", w["valley"]), ("A long cave", "a way through under the high rock", w["cave"]), ("A river", "from a pond to the sea; its banks are a way", w["river"]),
            ("A meadow", "open, bright and green", w["meadow"]), ("A grove", "cherry in bloom", w["grove"]), ("A skywell", "sand and a spring, in the Cinderways", w["skywell"]), ("A pond", "", w["pond"]),
            ("A temple", "three to a world, as now", temple), ("The Blushgrove", "one to a world", at.get("blushgrove")), ("Amberhollow", "the tavern's hollow", at.get("amberhollow")),
            ("Beach", "all round, but for the capes", w["beach"]), ("Rock in the sea", "no beach here: one wades round", w["cliff"]), ("The shallows", "clear over sand: you wade", w["shallows"]), ("The shelf", "deep water: planks, or a boat", w["shelf"]), ("The deep", "where the world ends", w["deep"])]
    said = [q for q in said if q[2] is not None]; left = sorted([q for q in said if q[2][0] < 320], key=lambda q: q[2][1]); right = sorted([q for q in said if q[2][0] >= 320], key=lambda q: q[2][1])
    while len(left) > len(right) + 2: right.append(left.pop(max(range(len(left)), key=lambda i: left[i][2][0])))
    while len(right) > len(left) + 2: left.append(right.pop(min(range(len(right)), key=lambda i: right[i][2][0])))
    for col, lot in ((0, sorted(left, key=lambda q: q[2][1])), (1, sorted(right, key=lambda q: q[2][1]))):
        step = (W - 40) / max(1, len(lot))
        for i, (title, says, (x, y)) in enumerate(lot):
            ty = 76 + 30 + int(i * step); tx = 16 if col == 0 else W + side + 26; ex = side - 10 if col == 0 else W + side + 10; px, py = side + x * k, 76 + y * k
            d.line([(ex, ty + 12), (px, py)], fill="#d9c98f", width=1); d.ellipse([px - 4, py - 4, px + 4, py + 4], outline="#fff4c8", width=2); words(sheet, tx, ty, title, 19, INK)
            if says: words(sheet, tx, ty + 24, says, 14, DIM, bold=False)
    sheet.save(os.path.join(out, "island-read.png"))


def ten(out):
    cells = []
    for seed in range(1, 11):
        im, marks, t = picture(seed); cell = Image.new("RGB", (640, 640 + 58), "#14131a"); cell.paste(im, (0, 58)); words(cell, 14, 8, str(seed), 34, GOLD)
        words(cell, 62 + 18 * (seed > 9), 8, "%d tiles across · %d%% of its shore is beach" % (t["across"], t["beach"]), 18, INK); words(cell, 62 + 18 * (seed > 9), 32, "%d valleys, %d long caves, %d rivers · %d of them come down to the sea" % (t["valleys"], t["caves"], t["rivers"], t["ways"]), 15, DIM, bold=False); cells.append(cell)
    W = 640 * 2 + 12; head = Image.new("RGB", (W, 70), "#0a0a0e"); words(head, 16, 8, "Ten islands from ten seeds", 30, INK); words(head, 16, 44, "one picture pixel is four tiles: an island is about 2,000 tiles across, three times today's world", 17, DIM, bold=False)
    sheet = Image.new("RGB", (W, 70 + 118 + 5 * (698 + 12)), "#0a0a0e"); sheet.paste(head, (0, 0)); sheet.paste(legend(W), (0, 70))
    for k, cell in enumerate(cells): sheet.paste(cell, ((k % 2) * 652, 70 + 118 + 12 + (k // 2) * 710))
    sheet.save(os.path.join(out, "ten-islands.png"))


if __name__ == "__main__":
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    if sys.argv[2:3] == ["read"]: read(out); feel(out); sys.exit()
    if sys.argv[2:3] == ["one"]: im, marks, t = picture(int(sys.argv[3]) if len(sys.argv) > 3 else 3, 2); print(t); im.save(os.path.join(out, "island-one.png")); sys.exit()
    ten(out); read(out); feel(out)
