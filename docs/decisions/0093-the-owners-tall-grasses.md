# 0093: The owner's tall grasses, grown out of the meadow's own green

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0078 (the meadow's tall grass) and 0086 (what grows in the grass and is taken away)

## Context

The owner asked for twenty tall grasses (`tools/mockups/look_tallgrass.py`), chose five by circling them on the patch sheet
(short-dense, seed heads, pampas, foxtails and sedge: their first numbers had been read off the wrong cells, so each cell is
now framed with its label inside it), asked that they "blend better into the grass … even better and cleaner with the grass
below", and then: "This is great go with that! Show me 10 random meadows". Where each grows is theirs too: sedge "around
ponds/water", two kinds across the meadow, and the others "where it makes sense".

## Decision

- **A tuft grows out of the meadow's own green.** Every blade and stalk is the ground's own tones at its root, its colour (a
  teal, a seed head's straw, a plume's cream, a foxtail's gold, a sedge spike's rust) only higher up; each blade a pixel a
  row, stepping at most one aside; the blades behind dip into a core a step darker than the ground, those in front are lit,
  and only they touch the lightest tone, at their very tips. Nothing is laid at its foot.
- **Its shadow is cast from its foot alone** (`Foliage.Reach`, `ObjectArt.Cast(picture, reach)`): grass is seen through, so
  only the three lowest pixels of each column cast, a soft shade at the foot rather than streaks.
- **Five kinds, each four ways** (exported by `export_foliage.py` into `ObjectArt.Foliage.g.cs`): `tall-grass` is the short
  dense tuft; `seed-grass`, `pampas`, `foxtails` and `sedge` are new. Each is walked through and cleared by hand, leaving a
  stubble of its own (`cut-seed-grass`, `cut-pampas`, `cut-foxtails`, `cut-sedge`, drawn as cut grass is) from which it grows
  back as itself in three to six minutes.
- **Where they grow** (generation 105): in the meadow, tall grass and seed grass in patches across it, pampas against its
  stones, logs and stumps and in its outer band, foxtails in a patch or two inside it, sedge at the water beside the reeds;
  the glade the same in small, but for pampas and foxtails.

## Consequences

- A new tall grass is a function in `look_tallgrass.py`'s round two and a line of `export_foliage.py`.
- The meadow's letters `6`, `7`, `8` and `0` are sedge, pampas, foxtails and seed grass (`9` is the art lab's).
