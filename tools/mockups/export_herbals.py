# Writes the flowers of the green book and what belongs to them into the game (greenbook.py draws the flowers, herbals.py the rest; decision 0158):
#
#   src/Game.Client/Art/FlowerDrawings.g.cs     each flower out in the world in all it does, the crab, the queen's crown, the vase, each flower in a pot, with where their feet are and what of them shines; each pressed, for the book; and each as an item, small and large
#
#   python3 -W ignore tools/mockups/export_herbals.py [sheet.png]

import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import greenbook as B  # noqa: E402
import herbals as H  # noqa: E402
from export_fish import packed  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SHINES = dict(nightlamp=("glow", "sun"), emberwort=("flame",), rockheart=("ruby",), echo=())


def of_sheet(s): return {(r, c): tuple(int(np.clip(v, 0, 255)) for v in s.rgb[r, c]) for r, c in zip(*np.nonzero(s.on))}, s.ox, s.oy


def lit_of(im, pals, least=3):
    """What of a picture is of a palette's upper tones: it shines of itself."""
    tones = {tuple(int(np.clip(v, 0, 255)) for v in t) for p in pals for t in np.asarray(B.PAL[p])[least:]}; return {k: v for k, v in im.items() if v in tones}


def cut(im, ox, oy, lit=None):
    r, c = zip(*im); top, left, high, wide = min(r), min(c), max(r) - min(r) + 1, max(c) - min(c) + 1; move = lambda d: {(a - top, b - left): v for (a, b), v in d.items()}
    return packed(move(im), wide, high), ox - left, oy - top, packed(move(lit), wide, high) if lit else ""


def fitted(im, n):
    """A picture in the middle of a square, its foot at the bottom."""
    r, c = zip(*im); top, left, high, wide = min(r), min(c), max(r) - min(r) + 1, max(c) - min(c) + 1; dy, dx = (n - high + 1) // 2 - top, (n - wide) // 2 - left
    return {(a + dy, b + dx): v for (a, b), v in im.items() if 0 <= a + dy < n and 0 <= b + dx < n}


def standing():
    out = []; sheets = lambda name, some, shines=None: out.append((name, [cut(im, ox, oy, lit_of(im, shines) if shines else None) for im, ox, oy in map(of_sheet, some)]))
    raw = lambda name, some, shines=None: out.append((name, [cut(im, w // 2, foot, lit_of(im, shines) if shines else None) for im, w, _, foot in some]))
    sheets("Shybell", [B.shybell(q) for q in (0, 0.25, 0.5, 0.75, 1)] + [B.shybell(1, 1), B.shybell(1, -1)]); sheets("Nightlamp", [B.nightlamp(q) for q in (0, 0.25, 0.5, 0.75, 1)] + [B.nightlamp(1, 1)], ("glow", "sun"))
    sheets("Emberwort", [B.emberwort(0, 0), B.emberwort(0, 0.4), B.emberwort(0.2, 0.9), B.emberwort(0.5, 1), B.emberwort(1, 1, 0), B.emberwort(1, 1, 1), B.emberwort(1, 1, 2)], ("flame",)); sheets("Skypad", [B.skypad(0), B.skypad(1), B.skypad(-1)])
    sheets("Petal", [B.queens_petal(0), B.queens_petal(0.5), B.queens_petal(-0.5), B.queens_petal(0, 1, 0.3)])
    raw("Crab", [H.crab(k, 0, True, s) for k, s in ((0, 0), (1, 0.4), (2, 0), (3, -0.4))] + [H.crab(0, 1, True, 0.3), H.crab(1, 1, True, -0.3)] + [H.crab(k, 0, False) for k in range(4)])
    sheets("Echo", [B.echo(k, q) for k in range(4) for q in (0.0, 0.2, 0.55, 1.0)]); sheets("Rockheart", [B.rockheart(q, 1.0, False) for q in (0, 0.5, 1)], ("ruby",)); raw("Crown", [H.crown(0), H.crown(1), H.crown(-1)]); raw("Vase", [H.vase(0), H.vase(1)]); raw("Potted", [H.potted(k) for k in H.KINDS], ("glow", "sun", "flame")); return out


PRESSED = {"shybell": lambda b: B.shybell(1, 0.3, b), "nightlamp": lambda b: B.nightlamp(1, 1, b), "emberwort": lambda b: B.emberwort(1, 1, 1, b), "skypad": lambda b: B.skypad(0, b), "queens-petal": lambda b: B.queens_petal(0, b), "crab-thrift": lambda b: B.crab_thrift(b, 0), "echo-lily": lambda b: B.echo(3, 0.9, 0, b), "rockheart": lambda b: B.rockheart(0.5, b, False)}
BIG = {"shybell": 1.5, "nightlamp": 1.5, "emberwort": 1.6, "skypad": 1.5, "queens-petal": 1.75, "crab-thrift": 1.55, "echo-lily": 1.35, "rockheart": 1.6}


def potted_at(kind, n):
    """In a pot, as an item: the picture itself, made so large."""
    k = 0.60 if n == 16 else 1.2; keep, H.SIZES = H.SIZES, {q: v * k for q, v in H.SIZES.items()}; was = H.pot
    H.pot = lambda s, f, of="clay", bowl=False: was(s, H.S.Frame(big=1.12 * k), of=of, bowl=bowl); im, *_ = H.potted(kind, lift=k); H.SIZES, H.pot = keep, was; return fitted(im, n)


def things(n):
    return [fitted(of_sheet(PRESSED[k]((0.52 if n == 16 else 1.35) * BIG[k] / 1.5))[0], n) for k in H.KINDS] + [H.thing(t, n) for t in H.THINGS] + [potted_at(k, n) for k in H.KINDS] + [H.thing(t, n) for t in H.ERRANDS]


if __name__ == "__main__":
    groups = standing(); small, large = things(16), things(42); pressed = [cut(*of_sheet(PRESSED[k](BIG[k]))) for k in H.KINDS]; pictures = [p for _, some in groups for p in some]; first, at = [], 0
    for name, some in groups: first.append("%s = %d" % (name, at)); at += len(some)
    table = lambda name, says, of: ["    /// <summary>%s</summary>" % says, "    internal static ReadOnlySpan<byte> %s(int k) => k switch" % name, "    {"] + ['        %s => "%s"u8,' % ("_" if k == len(of) - 1 else k, p) for k, p in enumerate(of)] + ["    };", ""]
    out = ["// The flowers of Agnete's green book, the crab that carries one, the queen's crown, the vase and the pots (decision 0158): written by tools/mockups/export_herbals.py from greenbook.py and herbals.py. Never edited by hand.", "", "namespace Game.Art;", "", "static class FlowerDrawings", "{",
           "    /// <summary>At which picture each begins: the shybell from shut to open, then swaying; the nightlamp from shut to open, then as it beats; the emberwort cold, warm, as it opens, then its flames; the skypad; the petal upright, leaning, lying; the crab on its walk, with its claws up, and bare; the echo lilies, four of each, from shut to singing; the rockheart as it beats; the crown; the vase; the pots.</summary>",
           "    public const int %s, Many = %d;" % (", ".join(first), at), "", "    /// <summary>Of the items: at which of them the pots begin, and the letter and the horn.</summary>", "    public const int Pots = %d, Letter = %d;" % (len(H.KINDS) + len(H.THINGS), 2 * len(H.KINDS) + len(H.THINGS)), "", "    /// <summary>Where the foot of each is on its picture.</summary>", "    internal static ReadOnlySpan<short> Feet =>", "    ["] + ["        " + " ".join("%d, %d," % (p[1], p[2]) for p in pictures[k:k + 12]) for k in range(0, len(pictures), 12)] + ["    ];", ""]
    out += table("Stands", "Each as it stands out in the world.", [p[0] for p in pictures]); out += table("Shines", "What of each shines of itself; empty for one that does not.", [p[3] for p in pictures]); out += table("Pressed", "Each large and flat, as it lies in the book.", [p[0] for p in pressed])
    out += table("Small", "Each as it lies in a slot: the eight, then the book, the salve, the tonic, the drops and the wreath, then the eight in their pots, the letter and the horn.", [packed(p, 16) for p in small]); out += table("Large", "The same large.", [packed(p, 42) for p in large]); out[-1] = "}"
    path = os.path.join(ROOT, "src/Game.Client/Art/FlowerDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(out) + "\n"); print(len(pictures), "pictures,", os.path.getsize(path), "bytes")
    if len(sys.argv) > 1:
        from PIL import Image
        im = np.zeros((2 * 44 + 24, 23 * 44, 3), np.uint8); im[:] = (44, 40, 58)
        for k, (a, b) in enumerate(zip(small, large)):
            for (r, c), t in b.items(): im[r + 1, k * 44 + 1 + c] = t
            for (r, c), t in a.items(): im[r + 50, k * 44 + 14 + c] = t
        for k, key in enumerate(H.KINDS):
            q = of_sheet(PRESSED[key](1.0))[0]
            for (r, c), t in fitted(q, 40).items(): im[r + 70, k * 44 + c] = t
        Image.fromarray(im).resize((23 * 44 * 2, im.shape[0] * 2), 0).save(sys.argv[1])
