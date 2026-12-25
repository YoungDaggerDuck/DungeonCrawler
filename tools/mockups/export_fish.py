# Writes the fish and what belongs to fishing into the game (fish_forty.py draws the fish, fishes.py all the rest; decisions 0157 and 0159):
#
#   src/Game.Client/Art/FishDrawings.g.cs     each fish small and large, raw and grilled, and small at five tilts, for a leap; Grandfather large at them; each tiny, for a bowl; bowl and glass box; the rods, the tackle and all that Birger has to do with small and large
#
#   python3 -W ignore tools/mockups/export_fish.py

import base64
import os
import sys
import zlib

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import functools  # noqa: E402
import fishes as F  # noqa: E402

F.fish = functools.lru_cache(None)(F.fish)                                                                      # each is asked for more than once

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); TILTS = (-64, -34, 0, 34, 64)


def packed(im, n, high=0):
    """A picture as PackedPicture reads it: so broad, and as high, if nothing else is said."""
    high = high or n; tones = {}; a = np.zeros((high, n), np.uint8)
    for (r, c), t in im.items():
        if 0 <= r < high and 0 <= c < n: a[r, c] = tones.setdefault(tuple(int(v) for v in t), len(tones) + 1)
    assert len(tones) < 255; raw = bytes([len(tones)]) + b"".join(bytes(t) for t in tones) + bytes([n & 255, n >> 8, high & 255, high >> 8]) + a.tobytes(); z = zlib.compressobj(9, zlib.DEFLATED, -15); return base64.b64encode(z.compress(raw) + z.flush()).decode()


def table(name, says, pictures):
    return ["    /// <summary>%s</summary>" % says, "    internal static ReadOnlySpan<byte> %s(int k) => k switch" % name, "    {"] + ['        %s => "%s"u8,' % ("_" if k == len(pictures) - 1 else k, p) for k, p in enumerate(pictures)] + ["    };", ""]


if __name__ == "__main__":
    fish = F.NAMES[:-1]
    out = ["// The fish, by their order in Content's Fishes, and what belongs to fishing (decisions 0157 and 0159): written by tools/mockups/export_fish.py from fish_forty.py and fishes.py. Never edited by hand. FishArt.cs unpacks them.", "", "#nullable enable", "", "namespace Game.Art;", "", "static class FishDrawings", "{",
           "    /// <summary>How many pixels each way a small picture and a large one have; and how many degrees down a head points at each tilt.</summary>", "    public const int Small = %d, Large = %d;" % (F.SMALL, F.LARGE), "    public static readonly IReadOnlyList<int> Tilts = [%s];" % ", ".join(map(str, TILTS)), ""]
    out += table("Raw", "Each as it lies in a slot.", [packed(F.fish(n), F.SMALL) for n in fish])
    out += table("RawLarge", "Each large; the last is Grandfather.", [packed(F.fish(n, F.LARGE), F.LARGE) for n in F.NAMES])
    out += table("Grilled", "Each off a fire.", [packed(F.grilled(n), F.SMALL) for n in fish])
    out += table("GrilledLarge", "Each off a fire, large.", [packed(F.grilled(n, F.LARGE), F.LARGE) for n in fish])
    out += table("Tilted", "Each small at every tilt, one after the other.", [packed(F.fish(n, F.SMALL, q), F.SMALL) for n in fish for q in TILTS])
    out += table("Great", "Grandfather at every tilt.", [packed(F.fish("grandfather", F.LARGE, q), F.LARGE) for q in TILTS])
    out += table("Gear", "The old rod, the good one, the bell, the whisker, the campfire, the knot; then the seven of the tackle, the hat, the waders, the coin, the soup, the bowl and Birger's rod.", [packed(F.gear(n), F.SMALL) for n in F.GEAR])
    out += table("GearLarge", "The same large.", [packed(F.gear(n, F.LARGE), F.LARGE) for n in F.GEAR])
    out += table("Hung", "What hangs in the tavern once it is earned: Grandfather in oils; and the ship's bell, swung to the left, still, and to the right.", [packed(*F.painting())] + [packed(*F.hung_bell(q)) for q in (22, 0, -22)])
    out += table("Tiny", "Each as it swims in a bowl or in the glass box on the bar: eleven pixels each way; and last Grandfather, who swims in neither, as large as a slot of the bag, for the book.", [packed(F.fish(n, 11), 11) for n in fish] + [packed(F.fish("grandfather", F.SMALL), F.SMALL)])
    out += table("Glass", "What fish swim in, whole and then what of it lies before them: a bowl; the glass box on the bar with water in it; and with bread.", [packed(q, w, h) for whole, front, w, h in (F.bowl(), F.tank(), F.tank(True)) for q in (whole, front)])
    out[-1] = "}"; path = os.path.join(ROOT, "src/Game.Client/Art/FishDrawings.g.cs"); open(path, "w", newline="\n").write("\n".join(out) + "\n"); print(os.path.getsize(path), "bytes")
