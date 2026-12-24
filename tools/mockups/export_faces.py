# Writes the portraits of the tavern's people into the game, for the window one talks with them in (little_faces.py draws them, from the same sculptures as the people themselves):
#
#   src/Game.Client/Art/FaceDrawings.g.cs      of everybody one picture of their face, and what of it is another in each of the other moods (FaceMood); FacePictures.cs unpacks them
#
#   python3 -W ignore tools/mockups/export_faces.py [sheet.png]        (about a minute)

import base64
import multiprocessing
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import little_faces as A  # noqa: E402
import little_folk as L  # noqa: E402

L.S.SHELF = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))), "build", "sculpt", "seen")      # a sculpture that has been looked at is kept there (sculpt.py)

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); WIDE, HIGH, BIG, UP = 88, 104, 2.75, 0.60
# As FaceMood has them: as they are; speaking; eyes shut; glad; laughing; startled.
MOODS = [(None, None), (None, "open"), ("shut", None), ("smile", "smile"), ("smile", "open"), ("big", "open")]


def look(name): return name, A.portraits(name, MOODS, "front", WIDE, HIGH, BIG, UP)


def packed(faces):
    """Somebody's portrait as bytes: how many colours, the colours; where the picture lies in its field, its breadth and height, its pixels a colour's number each and 0 for none; and of each other mood how many rows of pixels are others, and of each its place, its length and its pixels."""
    seen = {}
    for rgb, on in faces:
        for t in map(tuple, np.clip(np.round(rgb[on]), 0, 255).astype(int)): seen[t] = seen.get(t, 0) + 1
    by = sorted(seen, key=lambda t: -seen[t]); keep = np.array(by[:200], int); number = {t: (n if n < 200 else int(np.argmin(((keep - np.array(t)) ** 2).sum(1)))) + 1 for n, t in enumerate(by)}
    def numbered(rgb, on):
        a = np.zeros(on.shape, np.uint8)
        for r, c in np.argwhere(on): a[r, c] = number[tuple(np.clip(np.round(rgb[r, c]), 0, 255).astype(int))]
        return a
    first = numbered(*faces[0]); r, c = np.where(first); top, left, h, w = r.min(), c.min(), r.max() - r.min() + 1, c.max() - c.min() + 1; b = bytearray([len(keep)]); b += bytes(int(q) for t in keep for q in t); b += bytes([left, top, w, h]) + first[top:top + h, left:left + w].tobytes()
    for f in faces[1:]:
        other = numbered(*f)[top:top + h, left:left + w]; was = first[top:top + h, left:left + w]; runs = []
        for y in range(h):
            xs = np.where(other[y] != was[y])[0]
            if len(xs): runs.append((y, int(xs[0]), other[y, xs[0]:xs[-1] + 1].tobytes()))
        b.append(len(runs))
        for y, x, q in runs: b += bytes([y, x, len(q)]) + q
    return bytes(b)


if __name__ == "__main__":
    names = [n for n in L.PEOPLE if n != "explorer"]
    with multiprocessing.Pool() as pool: all_ = dict(pool.map(look, names, 1))
    lines = ["// The portraits of the tavern's people (decision 0145), packed: of each their face, and what of it is another in each other mood (FacePictures.cs unpacks them). Written by tools/mockups/export_faces.py from their sculptures (little_folk.py, little_faces.py). Never edited by hand.",
             "", "namespace Game.Art;", "", "static class FaceDrawings", "{", "    /// <summary>How large the field is a portrait lies on.</summary>", "    public const int Wide = %d, High = %d;" % (WIDE, HIGH), "",
             "    /// <summary>Somebody's portrait, deflated and written in letters.</summary>", "    public static ReadOnlySpan<byte> Of(Game.Content.Folk who) => who switch", "    {"]
    whole = 0
    for n in names: z = zlib.compressobj(9, zlib.DEFLATED, -15); text = base64.b64encode(z.compress(packed(all_[n])) + z.flush()).decode(); whole += len(text); lines.append('        Game.Content.Folk.%s => "%s"u8,' % (n.capitalize(), text))
    lines += ["        _ => default,", "    };", "}", ""]; open(os.path.join(ROOT, "src/Game.Client/Art/FaceDrawings.g.cs"), "w", newline="\n").write("\n".join(lines)); print(len(names), "portraits,", whole, "letters")
    if len(sys.argv) > 1:
        from PIL import Image
        im = np.zeros((7 * (HIGH + 4), 6 * (WIDE + 4) * 2, 3)); im[:] = (58, 40, 44)
        for k, n in enumerate(names):
            for q, m in enumerate((0, 4)):
                rgb, on = all_[n][m]; y, x = k // 6 * (HIGH + 4) + 2, (k % 6 * 2 + q) * (WIDE + 4) + 2; im[y:y + HIGH, x:x + WIDE] = np.where(on[..., None], rgb, (84, 58, 56))
        Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)).save(sys.argv[1])
