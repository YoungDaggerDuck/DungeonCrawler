# 0206: A spring takes the rock it is set in; the forest's brook made anew

Date: 29 December 2026. Status: built and sent (`97-the-brook-before-and-now.png`, `98-the-brook.mp4`), the owner's word to come. Amends 0131 and 0176; adds to 0202.

## Context

"For forest path use one of our newly established waterfall things here and make the water better ad more tile-based matching other waters we have created recently". The brook of the forest path began under a wall with no fall, dark between two brown banks. The lagoon's falls come out of a block (0176) that looked like mossy rock wherever it stood.

## Decision

**A spring's state says which rock it is** (`Tiles.SpringIn`, `RockOf(wall, state)`): its front, its top and the grass on it are that rock's, wet round the opening. Set down by a player it takes the rock beside it. So a waterfall can be built into any wall. The states are saved; a new rock goes at the end.

**The brook is water as the lagoon and the oasis are**: by the tile, clear over its bed, light at its edge in a thin broken line, no brown bank. It comes out of the grass-covered rock in falls and goes under the rock at the other end. Stones stand in it with a wet foot. By day a fall is bluer than in a cave.

## Consequences

- A structure's letter may give a wall a state, as it could a ground.
- The brook's course, its springs and its stones are lines at the head of `tools/mockups/export_forest.py`.
