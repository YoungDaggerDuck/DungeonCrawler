# Writes the player into the game from their sculpture (explorer.py), as the owner approved it on 24 December 2026, in layers (decision 0177):
#
#   src/Game.Client/Art/FigureDrawings.g.cs     nine layers (feet, legs, body, what is round the neck, the pack, face, hair, what is on the head, a cloak), each in everything there is of it, from four sides in everything they do (FigurePose); packed, and FigureParts.cs unpacks it
#
# Every pixel keeps how near us it lies: the game lays the layers together, the nearest seen, so any piece goes with any other and an arm may pass before the face or behind the hair, and no list says what lies over what.
#
# A layer is looked at twice. As it was sculpted, with the rest of its family there: what is seen of it then is what is seen in the game. And alone, for what of it lies behind the others: that is seen when somebody wears it with something else. What the explorer was sculpted in as one (E.SETS) is kept to the pixel: where the layers
# laid together would differ from the sculpture, by the shade one throws on another, the few pixels are kept beside them (a touch).
#
#   python3 -W ignore tools/mockups/export_figure.py        (some four minutes at the first, some seconds after)

import base64
import collections
import hashlib
import multiprocessing
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import explorer as E  # noqa: E402
import plate  # noqa: E402      (armour of plain metal)
import little_folk as L  # noqa: E402
import sculpt as S  # noqa: E402

L.S.SHELF = S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")      # a sculpture that has been looked at is kept there (sculpt.py)

plate.into_the_game({m: plate.CHOSEN[m] for m in plate.METALS})
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
STUFF = [*E.DRESS, "_mug", "_foam"]; RAMPS = {**E.DRESS, "_mug": S.WOOD, "_foam": S.WHITE}; CODED = {n: np.array([[i, t, 0] for t in range(7)], float) for i, n in enumerate(STUFF)}
HANDS = ("mitts", "skin", "gloves", *(m + "hand" for m in plate.METALS)); BARE = ("face", "skin", "mitts", "gloves", "glass", "caps", "slit", "_mug", "_foam")                    # BARE: what nothing settles on (SettleMap.cs): a face, hands, and what shines
SHOD = ("boot", "straw", "ribbon", "hide", "fur")                                                                                    # legs and feet are sculpted as one: what of them is on the feet
FAMILIES = ("legs", "body", "head", "back", "under"); GONE = 65535; BLUSH = "#f59a82"; LEVEL = 20                                                        # what is told of how near a pixel is: twice it, from so far behind
STROKES = ("Cut", "Back", "Raised", "Lunge", "Smash", "Stepped")
STEPPED = ("Stepped", "SteppedBack")


def LEGS_OF(n, way="front"):
    """Whose legs a pose has: with a stroke that has gone through they have stepped into it, one way or the other (decision 0244)."""
    if n.startswith(STROKES):
        if n in STEPPED: return n
        side = -1 if n.startswith("Back") or n == "Raised" and way != "west" else 1; d = int("".join(c for c in n if c.isdigit()) or 0); on = side * ((d * 22.5 - E.HEADS[way] + 180) % 360 - 180); gone = n == "Raised" or n.startswith("Lunge") and d >= 10 or n.startswith("Smash") and d % 4 >= 2 or n.startswith(("Cut", "Back")) and 0 <= on <= 150
        return STEPPED[side < 0] if gone else "Stance"
    return "Stance" if n.startswith(("Blow", "Chop", "Dig", "Peck", "Nock", "Aim")) or n == "Draw" else "Sit" if n.startswith("Sit") else n if n.startswith("Walk") else "Stand"


HOME = {}                                                                                                                            # the set each piece was sculpted in: the first that has it
for family in FAMILIES:
    for name_, wears in E.SETS[family].items():
        for layer_, kind_ in wears.items(): HOME.setdefault((layer_, kind_), (family, name_))
assert all((q, k) in HOME for q, kinds in E.LAYERS.items() for k in kinds), "a piece that no set has: %s" % [(q, k) for q, kinds in E.LAYERS.items() for k in kinds if (q, k) not in HOME]


def somebody(way, pose, **worn): o, _ = E.explorer(way, L.Pose(**pose), **worn); o.hold(); o.pose.holds = {}; o.real = lambda v: RAMPS[STUFF[int(v[0])]][int(v[1])] if v[2] == 0 and v[0] < len(STUFF) else v; return o      # real: what a pixel told as a stuff and a tone looks like, for what is mixed into it
def wearing(way, pose, family, name): return somebody(way, pose, **({"back": "ravens", "body": name} if family == "under" else {family: name}))      # under: the body as it is under a cloak, with neither pack nor scarf
def level(far, r, c): return int(np.clip(round((far[r + S.FOOT, c + S.W // 2] + LEVEL) * 2), 0, 255))


def layers_of(o):
    """Which layer each round of a sculpture is of."""
    return [("feet" if w[0] in SHOD or w[0].endswith("/shoe") else "legs") if o.s.parts[int(r[1])] == "legs" else o.s.parts[int(r[1])] for r, w in zip(o.s.rounds, o.s.what)]


def rounds_seen(o, unseen, fine=4):
    """For every pixel, which rounds are seen in it, as many as it was looked at."""
    s = o.s; R = np.array(s.rounds, np.float32).reshape(-1); sign = hashlib.sha1(b"who" + R.tobytes() + repr((list(unseen), fine, S.W, S.H, S.FOOT)).encode()).hexdigest(); path = os.path.join(S.SHELF, sign[:2], sign[2:] + ".who.npz")
    if os.path.exists(path):
        try: return np.load(path)["who"].astype(int)
        except Exception: pass
    out = np.zeros(S.W * S.H * fine * fine * 11, np.float32); S.C.hide(np.array(list(unseen) or [0], np.int32), len(unseen)); S.C.look(R, len(s.rounds), S.W, S.H, fine, S.W // 2, S.FOOT, S.DEEP, S.SUN.astype(np.float32), out)
    q = out.reshape(S.H * fine, S.W * fine, 11); who = np.where(q[..., 0] > 0, q[..., 1].astype(int), -1).reshape(S.H, fine, S.W, fine).transpose(0, 2, 1, 3).reshape(S.H, S.W, fine * fine)
    os.makedirs(os.path.dirname(path), exist_ok=True); part = "%s.%d.npz" % (path[:-4], os.getpid()); np.savez_compressed(part, who=who.astype(np.int16)); os.replace(part, path); return who


def look(job):
    """One pose from one side: what each set looks like, a pixel with its layer; each piece's own pixels; and the hand that uses."""
    way, name, pose = job; o = somebody(way, pose); plain = o.draw(E.DRESS); whole = np.zeros((S.H, S.W), bool); sets, alone = {}, {}
    for r, c in plain: whole[r + S.FOOT, c + S.W // 2] = True
    for family in FAMILIES:
        if family == "legs" and name not in ("Stand", "Blow4", "Sit", *STEPPED) and not name.startswith("Walk") or family in ("body", "back", "under") and name in ("Shut", "SitShut"): continue
        for which, wears in E.SETS[family].items():
            if which in ("towel", "skin") and (way, name) != ("front", "Shut" if which == "towel" else "Stand"): continue
            wears = {q: k for q, k in wears.items() if family != "under" or q != "cloak"}; p = wearing(way, pose, family, which); others = p.s.apart("body" if family == "under" else family, E.FAMILY); im = p.draw(CODED, unseen=others, whole=whole); far = p.far; of = layers_of(p); hits = rounds_seen(p, others); piece = {}
            for (r, c), v in im.items():
                v = tuple(int(q) for q in v); here = [int(k) for k in hits[r + S.FOOT, c + S.W // 2] if k >= 0]; stuff = STUFF[v[0]] if v[2] == 0 and v[0] < len(STUFF) else None
                votes = collections.Counter(of[k] for k in here if stuff is None or p.s.what[k][0].split("#")[0] == stuff) or collections.Counter(of[k] for k in here); layer = votes.most_common(1)[0][0] if votes else "face"
                piece[r, c] = (v, level(far, r, c), layer if layer in wears else next(iter(wears)))
            if piece: sets[family, which] = piece
            for layer, kind in wears.items():                                                                                        # what of a piece lies behind the others of the set it was sculpted in
                if HOME[layer, kind] != (family, which): continue
                q = wearing(way, pose, family, which); keep = [k for k, w in enumerate(of) if w == layer]; q.s.rounds, q.s.what = [q.s.rounds[k] for k in keep], [q.s.what[k] for k in keep]
                back, far_ = S.seen(q.s, CODED) if keep else ({}, None); mine = {k: (v, n) for k, (v, n, w) in piece.items() if w == layer}
                for k, v in back.items():
                    if k in piece and k not in mine: mine[k] = (tuple(int(t) for t in v), max(0, min(level(far_, *k), piece[k][1] - 1)))
                if mine: alone[layer, kind] = mine
    touches = {}
    for (family, which), piece in sets.items():
        put = {}; wears = {q: k for q, k in E.SETS[family][which].items() if family != "under" or q != "cloak"}; over = alone.get(("cloak", "ravens"), {}) if family == "under" else {}
        for layer in E.LAYERS:                                                                                                       # as the game lays them (FigureParts.Lay)
            for k, (v, n) in (alone.get((layer, wears[layer]), {}) if layer in wears else {}).items():
                if k not in put or n >= put[k][1]: put[k] = (v, n)
        touch = {k: piece[k][:2] if k in piece else (GONE, 0) for k in set(put) | set(piece) if put.get(k) != (piece[k][:2] if k in piece else None)}
        touch = {k: v for k, v in touch.items() if k not in over or max(put.get(k, (0, -1))[1], piece[k][1] if k in piece else -1) > over[k][1]}      # what a cloak hides needs none
        if touch: touches[family, which] = touch
    k = E.bow_hand(way) if name.startswith(("Nock", "Aim")) else E.hand(way); at = o.body(o.palms[k])
    if name.startswith(STROKES): at = o.wrist(k)((k * 7.5, 4.9, 5.0))                                                                 # the fist itself, which is a little further on than its joint: a sword's haft goes through it
    r, c = S.place(at); return way, name, alone, touches, (int(c), int(r), int(at[1] < -2.5)), sum(len(p) for p in sets.values())


def pack(seen, names):
    """Everything as bytes, in the order FigureParts.cs reads it."""
    flats, pictures, same, which = {}, [], {}, {}
    def keep(im):
        r, c = zip(*im); top, left = min(r), min(c); h, w = max(r) - top + 1, max(c) - left + 1; a, d = np.zeros((h, w), np.uint16), np.zeros((h, w), np.uint8)
        for (y, x), (v, n) in im.items(): a[y - top, x - left] = GONE if v == GONE else 1 + v[0] * 7 + v[1] if v[2] == 0 else 1 + len(STUFF) * 7 + flats.setdefault(v, len(flats)); d[y - top, x - left] = n
        key = (left, top, w, h, a.tobytes(), d.tobytes())
        if key not in same: same[key] = len(pictures); pictures.append((left, top, w, h, a, d))
        return same[key]
    for way, name, alone, touches, _, _ in seen:
        for key, im in alone.items(): which[way, name, "layer", *key] = keep(im)
        for key, im in touches.items(): which[way, name, "touch", *key] = keep(im)
    assert len(STUFF) < 256 and len(flats) < 256 and len(pictures) < 65535; two = lambda n: bytes([n & 255, n >> 8]); b = bytearray([len(STUFF)])
    for n in STUFF: b += bytes(int(q) for t in RAMPS[n] for q in t)
    b.append(len(flats)); b += b"".join(bytes(v) for v in flats)
    for some in (HANDS, BARE): b.append(len(some)); b += bytes(STUFF.index(n) for n in some)
    # What is only a colour: the seven tones of face and skin, and what the blush on them is mixed to; the seven of hair; the two of an eye.
    hexed = lambda c: tuple(int(c[k:k + 2], 16) for k in (1, 3, 5)); own = next(iter(E.SKINS)); red = np.array(hexed(BLUSH)); mixed = {}
    for c in flats:
        fits = [(np.abs(np.array(c) - (E.SKINS[own][t] * (1 - w) + red * w)).max(), t, w) for t in range(7) for w in np.arange(0.2, 0.91, 0.05)]; miss, t, w = min(fits, key=lambda q: q[0])
        if miss < 4: mixed[c] = (t, w)
    eye = [hexed(c) for c in E.EYES[next(iter(E.EYES))]]; print("blush:", ["#%02x%02x%02x of tone %d, %.2f" % (*c, t, w) for c, (t, w) in mixed.items()], "eyes:", [c in flats for c in eye]); b += bytes([STUFF.index("face"), STUFF.index("skin"), STUFF.index("hair"), len(mixed), *(flats[c] for c in mixed), *(flats[c] for c in eye)])
    for ramp in E.SKINS.values(): b += bytes(int(q) for t in ramp for q in t) + b"".join(bytes(int(round(q)) for q in np.clip(ramp[t] * (1 - w) + (0.45 * red + 0.55 * ramp[t] * [1.05, 0.72, 0.70]) * w if ramp is not E.SKINS[own] else np.array(c), 0, 255)) for c, (t, w) in mixed.items())
    for ramp in E.HAIRS.values(): b += bytes(int(q) for t in ramp for q in t)
    for pair in E.EYES.values(): b += bytes(q for c in pair for q in hexed(c))
    b.append(len(E.FORMS)); b += b"".join(bytes([E.LAYERS["face"].index(f), E.FORMS.index(h)]) for f, h in (E.UNDER[t] for t in E.LAYERS["hat"]))
    b.append(sum(len(E.SETS[f]) for f in FAMILIES))
    for family in FAMILIES:
        for wears in E.SETS[family].values(): b.append(("legs", "body", "head", "back").index("body" if family == "under" else family)); b += bytes(E.LAYERS[q].index(wears[q]) if q in wears else 255 for q in E.LAYERS)
    b += two(len(pictures)); b += b"".join(bytes([l & 255, t & 255, w, h]) for l, t, w, h, _, _ in pictures); hands = {(way, name): at for way, name, _, _, at, _ in seen}; b.append(len(names))
    for way in E.WAYS:
        for n in names:
            legs = {"Stance": "Blow4"}.get(LEGS_OF(n, way), LEGS_OF(n, way)); body = {"Shut": "Stand", "SitShut": "Sit"}.get(n, n); as_ = dict(legs=legs, body=body, head=n, back=body, under=body); find = lambda family, *key: which.get((way, as_[family], *key), which.get(("front", as_[family], *key), GONE))
            for layer, kinds in E.LAYERS.items():
                for kind in kinds: b += two(find(E.FAMILY[layer], "layer", layer, kind))
            for family in FAMILIES:
                for name in E.SETS[family]: b += two(which.get((way, as_[family], "touch", family, name), GONE))
            x, y, beyond = hands[way, n]; b += bytes([x & 255, y & 255, beyond])
    touched = sum(1 for k in which if k[2] == "touch"); return bytes(b) + b"".join((a & 255).astype(np.uint8).tobytes() + d.tobytes() + (a >> 8).astype(np.uint8).tobytes() for *_, a, d in pictures), len(pictures), len(flats), touched


def write(raw):
    z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(raw) + z.flush()).decode()
    names = ["        [%s]," % ", ".join('"%s"' % n for n in kinds) for kinds in E.LAYERS.values()]
    lines = ["// The player (decisions 0144 and 0177), packed: nine layers, each in everything there is of it, from four sides in everything they do, each pixel with how near it lies (FigureParts.cs unpacks them and lays them together). Written by tools/mockups/export_figure.py",
             "// from their sculpture (tools/mockups/explorer.py), as the owner approved it on 24 December 2026. Never edited by hand: change the sculpture and run the script again.", "", "namespace Game.Art;", "", "public static class FigureDrawings", "{", "    /// <summary>What there is of each layer, by its name, in the order of FigureLayer; of hair every style in each of its forms.</summary>", "    public static readonly string[][] Names =", "    [", *names, "    ];", "",
             "    /// <summary>What of them is only a colour, by name: the first of each is their own.</summary>", *("    public static readonly string[] %s = [%s];" % (n, ", ".join('"%s"' % q for q in some)) for n, some in (("Skins", E.SKINS), ("Hairs", E.HAIRS), ("Eyes", E.EYES))), "",
             "    /// <summary>All of it, deflated and written in letters.</summary>", '    public static ReadOnlySpan<byte> Packed => "%s"u8;' % text, "}", ""]
    open(os.environ.get("INTO", os.path.join(ROOT, "src/Game.Client/Art/FigureDrawings.g.cs")), "w", newline="\n").write("\n".join(lines)); return len(text)


if __name__ == "__main__":
    names = [n for n, _ in E.poses("front")]; every = [(way, n, p) for way in E.WAYS for n, p in E.poses(way)]; first = {}
    for way, n, p in every: first.setdefault((way, repr(p), n if LEGS_OF(n, way) == n or n in ("Blow4", "Shut", "SitShut") else ""), (way, n, p))                # what is the same twice (an arm that goes no further) is looked at once
    jobs = list(first.values())
    with multiprocessing.Pool() as pool: looked = {(q[0], q[1]): q for q in pool.map(look, jobs, 2)}
    seen = [(way, n, *looked[first[way, repr(p), n if LEGS_OF(n, way) == n or n in ("Blow4", "Shut", "SitShut") else ""][:2]][2:]) for way, n, p in every]
    many = collections.Counter()
    for _, _, _, touches, _, _ in seen:
        for key, im in touches.items(): many[" ".join(key)] += len(im)
    print("pixels touched, on the mean:", ", ".join("%s %.0f" % (k, n / len(seen)) for k, n in many.most_common()))
    raw, pictures, flats, touched = pack(seen, names); print(pictures, "pictures,", touched, "of them touches of", sum(len(im) for _, _, _, touches, _, _ in seen for im in touches.values()), "pixels in", sum(s[-1] for s in seen), "of what is worn;", flats, "colours of their own,", len(raw), "bytes ->", write(raw), "letters")
