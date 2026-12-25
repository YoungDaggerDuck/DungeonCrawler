# Writes what is bought, found and given at the tavern into the game as items, sculpted as the people are (little_talk.py has most of them, as the owner saw them on 24 December 2026):
#
#   src/Game.Client/Art/ItemArt.Tavern.g.cs      sixteen pixels each way, rows of letters
#
#   python3 -W ignore tools/mockups/export_wares.py [sheet.png]

import base64
import math
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import games as G  # noqa: E402
import little_folk as L  # noqa: E402
import little_talk as T  # noqa: E402
import sculpt as S  # noqa: E402
from sculpt import CUT, seen  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789+*/=<>!?;:~@#$%&|"


def ware(name, big=1.0):
    """What little_talk.py does not have."""
    s = S.Sculpt(); f = S.Frame(big=big); s.group(f, 0.8); d = dict(wood=L.WOOD, brass=L.BRASS, cream=L.CREAM, clay=S.ramp("4a2430 74393a a0553f c87a4e e6a268 f8cc92 ffecc4"), red=L.RED, leaf=L.MOSS, dark=L.RAVENS, plum=L.PLUM, white=L.WHITE)
    if name == "coin":                                                                                              # one that leans on another, a mole's paw on it
        s.disc((1.6, -2.4, 3.6), 5.4, 0.9, "brass", tone=-1.2, pitch=64); s.group(f, 0.2); s.disc((-1.0, 1.6, 6.4), 5.6, 0.9, "brass", tone=0.4, pitch=58); s.group(f, 0.2); s.ring((-1.0, 2.3, 6.8), 4.7, 0.6, "brass", tone=1.3, pitch=58); s.group(f, 0.1); s.egg((-1.0, 3.0, 6.6), (1.9, 0.8, 1.6), "brass", tone=-1.4); [s.egg((-1.0 + x, 3.2, 8.7 - 0.35 * abs(x)), (0.7, 0.6, 0.8), "brass", tone=-1.4) for x in (-2.0, 0.0, 2.0)]
    elif name == "jug":
        s.turned((0, 0, 0), [(0.2, 3.6), (3.0, 5.2), (6.6, 4.8), (9.0, 2.8), (10.4, 2.6)], "clay", tone=0.1); s.group(f, 0.3); s.ring((4.6, 0, 6.6), 2.4, 0.8, "clay", pitch=90, tone=0.6); s.group(f, 0.2); s.egg((0, 0, 11.0), (2.0, 1.9, 1.4), "wood", tone=0.9); s.group(f, 0.2); s.egg((-0.6, 4.6, 4.8), (2.0, 0.9, 2.0), "plum", tone=0.6); s.group(f, 0.1); s.egg((0.6, 4.4, 7.0), (1.0, 0.6, 0.6), "leaf", tone=1.0)
    elif name == "pepper":
        s.bent((-1.6, 0, 11.2, 1.7), (2.6, 0.4, 7.4, 2.6), (1.6, 1.0, 1.4, 0.6), "red", tone=0.5); s.group(f, 0.5); s.egg((-1.8, 0, 11.8), (2.2, 2.0, 1.2), "leaf", tone=0.4).bent((-1.8, 0, 12.2, 0.8), (-2.2, 0, 13.6, 0.7), (-3.4, 0, 14.4, 0.6), "leaf", tone=0.7)
    elif name == "cloak":                                                                                             # as it is worn (explorer.py): violet cloth, feathers over the shoulders like tiles on a roof, and a raven's skull on one of them
        d.update(gloom=S.ramp("35304f 3a335c 433b6c 4e467e 5d5494 7c74ae a49ecb"), dark=S.ramp("33385a 3a4268 445480 546a90 6484a2 8caabe c8dade"), inside=S.ramp("3c2a48 432e50 4c3458 583c62 68486e 7e5a80 9c7492")); front = lambda wide, of: s.egg((0, 7.6, 4.0), (wide, 7.4, 11.0), of, op=S.CUT, k=0.3)
        s.turned((0, -0.6, 0), [(0.6, 5.2), (6.0, 4.6), (10.0, 2.8)], "inside", tone=-0.4); s.group(f, 0.4); s.turned((0, 0, 0), [(0.4, 7.3), (3.0, 6.9), (6.6, 6.0), (9.8, 4.2), (11.4, 2.6)], "gloom", tone=0.4, tex=lambda p, n, a: 0.8 * np.sin(np.arctan2(p[:, 0], p[:, 1]) * 9.0 + 0.6)); front(3.3, "gloom")
        for n, (r, z, l, many) in enumerate(((6.7, 7.6, 2.0, 11), (5.4, 9.6, 1.7, 9))):
            s.group(f, 0.15)
            for k in range(many): a = math.radians(24 + 312 * (k + 0.5 * (n % 2)) / (many - 1 + 0.5 * (n % 2))); s.egg((r * math.sin(a), r * math.cos(a), z - 0.4 * l), (1.35, 0.9, l), "dark", tone=(1.1 if k % 2 else 0.0) + 0.3 * n, yaw=math.degrees(a), pitch=-20)
        s.group(f, 0.2); s.ring((0, 0.0, 11.2), 2.3, 0.85, "gloom", tone=0.8); s.group(f, 0.2); s.egg((5.0, 4.4, 10.0), (1.8, 1.5, 1.45), "white", tone=0.8).limb((5.8, 5.8, 9.2, 0.9), (6.6, 7.4, 7.4, 0.35), "white", tone=0.3); s.group(f, 0.1); s.egg((5.4, 5.9, 10.1), (0.6, 0.6, 0.6), "inside", tone=-2.0)
    n = int(round(16 * big)); foot = int(round(14.6 * big)); im, _ = seen(s, d, canvas=(n, n, foot, n // 2)); return {(r + foot, c + n // 2): t for (r, c), t in im.items()}


def mole_die(_, big=1.0):
    """Gudrun's die, the mole on top: small, drawn by hand; large, the very one that is thrown (games.py)."""
    if big == 1.0:
        rows = ["................", "...bbbbbbbbbb...", "..bwwwddddwwwb..", ".bwwwdllddddwwb.", ".bwwdllddddddwb.", ".bwddkddddkddwb.", ".bwdddpnnpdddwb.", ".bwpdppppppdpwb.", ".bwwpwpddpwpwwb.", ".cbbbbbbbbbbbbc.", ".csssiisssiissg.", ".cssssssiissssg.", ".csssiisssiissg.", ".cgggggggggggge.", "..geeeeeeeeeee..", "................"]
        c = dict(b=G.BONE[5], w=G.BONE[4], c=G.BONE[3], s=G.BONE[2], g=G.BONE[1], e=G.BONE[0], i=G.INK[0], d=G.MOLETONES["d"], l=G.MOLETONES["l"], k=G.MOLETONES["k"], p=G.MOLETONES["p"], n=G.MOLETONES["w"]); return {(r, q): c[ch] for r, row in enumerate(rows) for q, ch in enumerate(row) if ch != "."}
    s = G.die(1); n = int(round(16 * big)); return {(int(j) - s.oy + n - 7, int(i) - s.ox + n // 2): s.rgb[j, i] for j, i in np.argwhere(s.on)}


ITEMS = [("Coin", ware, "coin"), ("Lantern", T.goods, "lantern"), ("FryingPan", T.goods, "pan"), ("Cheese", T.goods, "cheese"), ("RedPepper", ware, "pepper"), ("PlumJug", ware, "jug"), ("GlowRing", T.goods, "ring"), ("OldBoot", T.goods, "boot"), ("WoolBall", T.goods, "wool"), ("MusicBox", T.goods, "music"), ("RavenCloak", ware, "cloak"), ("MoleDie", mole_die, "")]

if __name__ == "__main__":
    out = ["// What is bought, found and given at the tavern (decision 0146), as it lies in a slot of the bag. Written by tools/mockups/export_wares.py. Never edited by hand.", "// ItemArt.cs is the hub.", "", "#nullable enable", "", "using Engine.Graphics;", "using Game.Content;", "", "namespace Game.Art;", "", "public static partial class ItemArt", "{"]; drawn = []
    for name, by, what in ITEMS:
        im = by(what); drawn.append(im); letters = {}; rows = []
        for r in range(16):
            row = ""
            for c in range(16):
                t = im.get((r, c)); row += "." if t is None else letters.setdefault("#%02x%02x%02x" % tuple(int(v) for v in t), LETTERS[len(letters)])
            rows.append(row)
        assert '"' not in LETTERS and "\\" not in LETTERS; out += ["    internal static PixelCanvas %s() => Sprites.Sprite(" % name, "    ["] + ['        "%s",' % q for q in rows] + ["    ], new Pal { " + ", ".join("{ '%s', \"%s\" }" % (ch, c) for c, ch in letters.items()) + " });", ""]
    # And large, for the card of the window for trading: packed, a colour's number to a pixel.
    out += ["    /// <summary>The same as large as a card shows them, or null for what has no such picture.</summary>", "    internal static PixelCanvas? Large(ushort item) => item switch", "    {"]
    for name, by, what in ITEMS:
        im = by(what, 2.6); tones = {}; n = 42; a = np.zeros((n, n), np.uint8)
        for (r, c), t in im.items():
            if 0 <= r < n and 0 <= c < n: a[r, c] = tones.setdefault(tuple(int(v) for v in t), len(tones) + 1)
        raw = bytes([len(tones)]) + b"".join(bytes(t) for t in tones) + bytes([n & 255, n >> 8, n & 255, n >> 8]) + a.tobytes(); z = zlib.compressobj(9, zlib.DEFLATED, -15); out.append('        Items.%s => PackedPicture.Of("%s"u8),' % (name, base64.b64encode(z.compress(raw) + z.flush()).decode()))
    out += ["        _ => null,", "    };", ""]
    out[-1] = "}"; open(os.path.join(ROOT, "src/Game.Client/Art/ItemArt.Tavern.g.cs"), "w", newline="\n").write("\n".join(out) + "\n"); print(len(ITEMS), "items")
    if len(sys.argv) > 1:
        from PIL import Image
        im = np.zeros((20, 20 * len(drawn), 3), np.uint8); im[:] = (24, 20, 36)
        for k, q in enumerate(drawn):
            for (r, c), t in q.items():
                if 0 <= r < 16 and 0 <= c < 16: im[r + 2, 20 * k + 2 + c] = t
        Image.fromarray(im).resize((im.shape[1] * 6, 120), 0).save(sys.argv[1])
