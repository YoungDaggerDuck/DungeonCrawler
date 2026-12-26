# 0127: The low plants, drawn again

Status: accepted. Date: 23 December 2026. Amends 0086, 0093 and 0095.

## Context

The owner: "for foliage, bushes, shrubs, etc. in general, redraw entirely and get more 2.5d/3d look. MUCH BETTER. Then show me again, then implement", and before it: "Make my forest, oasis, etc. AS LIVELY, INTERESTING, and less bare! Not overcrowded".

## Decision

- Ferns, bushes, tall grass, dry grass, broad leaves, reeds, agaves and dwarf palms are drawn leaf by leaf, each leaf going out and up from one root in three directions of space and lit from the upper left (`tools/mockups/plants.py`), and written into the game by `export_plants.py` (`ObjectArt.Plants.g.cs`). Each design has the shade its own leaves throw, as its `Cast`.
- A bush is plain, in berry, in rose, in may or gold, by a slow field (`BushDesignAt`).
- No tone of a leaf is under the lab's near black (41): its edge would read as an outline.
- They are strewn again: in the meadow, the grove and the oasis, in groups of two or three kinds with open ground between. Reeds never stand one right behind another (`Apart = 2`): their heads piled up read as a pole.

## Consequences

The old painters of those plants are gone. Agave, dwarf palm and dry grass are new tiles (172 to 174). `NatureTests` holds that a meadow has them and is not overcrowded.
