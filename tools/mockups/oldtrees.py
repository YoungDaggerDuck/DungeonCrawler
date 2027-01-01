# The trees as the game has had them since December, read back out of ObjectArt.Trees.g.cs and ObjectArt.Blossom.g.cs: what the new ones are made from (the owner, 1 January 2027: "the before regulat ree ahs some really cool leaves! ... leverage mroe from existing leav structures").

import os
import re
import sys

import numpy as np

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.join(os.path.dirname(os.path.dirname(HERE)), "src", "Game.Client", "Art")


def tables(name="ObjectArt.Trees.g.cs", folder=None):
    """Every design of a file: {table: [(name, rgb, on, leaf)]}, `leaf` where a pixel is a leaf's (a small letter) and not wood's."""
    s = open(os.path.join(folder or ART, name)).read(); out = {}; heads = [(m.start(), m.group(1)) for m in re.finditer(r"DrawnTree\[\] (\w+) =", s)] + [(len(s), None)]
    for (a, table), (b, _) in zip(heads, heads[1:]):
        part = s[a:b]; out[table] = []
        for m in re.finditer(r"// ([^\n]*)\n\s*new\(\[((?:\('.', \"#[0-9a-fA-F]{6}\"\)(?:, )?)*)\],\s*\[((?:\s*\"[^\"]*\",?)*)\s*\]", part):
            tones = {c: tuple(int(x[i:i + 2], 16) for i in (1, 3, 5)) for c, x in re.findall(r"\('(.)', \"(#[0-9a-fA-F]{6})\"\)", m.group(2))}; rows = re.findall(r"\"([^\"]*)\"", m.group(3)); H, W = len(rows), max(map(len, rows)); rgb, on, leaf = np.zeros((H, W, 3)), np.zeros((H, W), bool), np.zeros((H, W), bool)
            for y, r in enumerate(rows):
                for x, c in enumerate(r):
                    if c != ".": rgb[y, x] = tones[c]; on[y, x] = True; leaf[y, x] = c.islower() or c.isdigit()
            out[table].append((m.group(1).strip(), rgb, on, leaf))
    return out


if __name__ == "__main__":
    for f in ("ObjectArt.Trees.g.cs", "ObjectArt.Blossom.g.cs"):
        for t, l in tables(f).items(): print(f, t, [(n, r.shape[:2], int(o.sum()), int(v.sum())) for n, r, o, v in l])
