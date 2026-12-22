# Writes the doors of look_doors.py into the game (decision 0117), as rows of letters in src/Game.Client/Art/ObjectArt.Doors.g.cs:
# each door's leaf shut and swung away, alone and as each half of a double door, seen from the front and end on; its sill; and
# its icon. Run from the repository's root: python3 -I tools/mockups/export_doors.py

import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from look_doors import DOORS, GLASS, PAPER, HIGH, WIDE, front, side, sill

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
NAMES = ["Oak", "Palm", "Cherry", "Pine", "Castle"]


def hexof(c): return "#%02x%02x%02x" % tuple(int(round(v)) for v in c)


def rows(s, x0, x1, y0, y1, seen):
    out = []
    for y in range(y0, y1):
        row = ""
        for x in range(x0, x1):
            c = s.get(x, y)
            if c is None: row += "."; continue
            c = hexof(c)
            if c not in seen: seen[c] = LETTERS[len(seen)]
            row += seen[c]
        out.append(row)
    return out


out = ["// Written by tools/mockups/export_doors.py from the doors drawn in tools/mockups/look_doors.py. Never edited by hand.",
       "// ObjectArt.Doors.cs is the hub: it says what each picture is.", "", "namespace Game.Art;", "", "public static partial class ObjectArt", "{"]
for name, door in zip(NAMES, DOORS):
    seen = {}
    pictures = [("shut", rows(front(door, False, p), -2, 18, -9, 16, seen)) for p in range(3)] + [("open", rows(front(door, True, p), -2, 18, -9, 16, seen)) for p in range(3)]
    pictures += [("end on", rows(side(door), -8, 24, -17, 16, seen)), ("end on, open east", rows(side(door, True), -8, 24, -17, 16, seen)), ("end on, open west", rows(side(door, True, True), -8, 24, -17, 16, seen))]
    pictures += [("sill", rows(sill(door, p), -2, 18, -9, 16, seen)) for p in range(3)]
    icon = Sheet(WIDE + 2, HIGH + 1)
    for y in range(HIGH):
        for x in range(WIDE): icon.put(x + 1, y + 1, door.leaf[y][x])
    edge = door.wood
    for x in range(WIDE + 2): icon.put(x, 0, edge[6 if x < WIDE + 1 else 4])
    for y in range(1, HIGH + 1): icon.put(0, y, edge[5 if y < HIGH else 1]), icon.put(WIDE + 1, y, edge[2 if y < HIGH else 1])
    pictures += [("icon", rows(icon, 0, WIDE + 2, 0, HIGH + 1, seen))]
    lit = {hexof(c) for c in (GLASS if name == "Pine" else PAPER if name == "Cherry" else [])}
    out += [f"    static DoorDrawing {name}Drawing() => new(", "    ["]
    for what, r in pictures: out += [f"        [ // {what}"] + [f'            "{x}",' for x in r] + ["        ],"]
    out += ["    ], new Pal { " + ", ".join("{ '%s', \"%s\" }" % (ch, c) for c, ch in seen.items()) + " }, \"" + "".join(ch for c, ch in seen.items() if c in lit) + "\");", ""]
    print(name, len(seen))
out[-1] = "}"
open("src/Game.Client/Art/ObjectArt.Doors.g.cs", "w").write("\n".join(out) + "\n")
