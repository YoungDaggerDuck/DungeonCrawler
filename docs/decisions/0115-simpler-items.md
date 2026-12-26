# 0115. What is gathered and worn, drawn with less in it

Status: accepted (the owner's word, 22 December 2026). Changes the items of 0034, 0037, 0067, 0076, 0086 and 0109.

## Context

The owner: "for eaxmple your cherry blossom branch - it looks fucking amazing! But some stuff like the logs, you are adding too much
detail/pixels that can read as noise (particularly for items in inventory). Let's simplify some a tad".

## Decision

- Everything gathered and worn is drawn again on a square of sixteen, as the owner's tools are, in **three or four flat tones laid in
  large clusters, with one thing to look at** (`tools/mockups/look_items.py`, written out by `export_items.py` into `ItemArt.g.cs`).
- **A log is one log, and what still grows on it says whose it is**: an oak leaf, a palm's frond, a blossom, a pine's needles.
- The mushroom keeps the tones the meadow's own mushrooms have, not the mock-up's red: what is picked looks like what stood there.
- The workbench is seen as a wall is, top over front, in the world and in the slot alike.

## Consequences

An item is as wide as a tile where it lies, up to four pixels more than before. A new item is drawn in `look_items.py` first.
