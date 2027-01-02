# 0279: The low plants drawn again, and the lotus

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0092, 0132, 0133, 0134

## Context

The owner, 1 January 2027, of the dark tuft on the meadow: "We also have a lot of variants of this shrub. I think we can make it more "up to date" with rest of game by making if more naturally come out of the ground rather
than the harsh outline! Give me 5 options!" and, with a picture of the aurora lotus: "And this flower we can improev". Of the great dock of Reedmere: "This one is great for example!!" Of the five shrubs: "The grass use all"; of the
three lotuses: "Flower use 1".

## Decision

- **All five are in the world**, each a kind of its own, and each where it belongs: the great dock (`long-leaf`), the heartleaf (`fanleaf`, as it was named), the tuft of tall grass, the fern, and daisies (`daisies`, a flower one can
  pick, whose stems flower again). The meadow, the glade, the green valleys, the quiet isle and the isle of ruins have them; the dock stands at the water of Reedmere as before.
- **What made the old one look pasted on was three things**, and none of them is drawn any more: a rim a step darker all round, blades that overlap until none of them can be told from the next, and a foot that ends in a straight line.
  A low plant now has few leaves, each whole and clear against its neighbour, light where it turns up and deep where it goes under; no rim; and a ragged foot (`greenery.rooted`): some pixels along its lowest rows are left out, so
  that the ground it stands on is seen between its blades, whatever ground that is. (Blades of the meadow's own grass were tried there first. On any other ground they were yellow specks.)
- **They are drawn by strokes, pixel for pixel.** Sculpted in space as the crowns are, a thing of sixteen pixels comes out as mush. Petals alone may be sculpted, if they are few and large: the lotus is (`auroralotus.py`).
- The tall grasses, the sedge, the leaf clump, the stems and the stubs take the same greens and lose their rim with them, so that all that is low is one family. Cattails have heads three pixels thick, round at both ends.
- A leaf's tip may pass the edge of its tile by three pixels a side, where it was two: the dock he holds up as the one to follow does.
- The bush, the agave and the dwarf palm still have the rim. No bush is laid anywhere (decision 0194); the other two are the desert's, and are for another round.

## Consequences

- `ObjectArt.Plants.g.cs` is written by `tools/mockups/export_plants.py` from `greenery.py`, `oldleaf.py` and `auroralotus.py`; `export_foliage.py` no longer draws the lotus.
- New kinds of tile stand at the end of `Tiles.Far.cs`: `long-leaf`, `cut-long-leaf`, `daisies`, `daisy-stems`. In the letters of the meadow, the glade and the valleys `Q` is the dock, `$` the heartleaf, `!` daisies (digits are taken
  by the pieces of a log: a test of logs took a dock for the end of one).
- What is generated changes with it: part of version 320.
