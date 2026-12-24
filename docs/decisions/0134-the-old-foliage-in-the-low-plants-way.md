# 0134: The old foliage, in the low plants' way

Status: accepted. Date: 23 December 2026. Amends 0071, 0076, 0085, 0086 and 0093 (how these things look, and that they stand); 0133 is how they are drawn.

## Context

The owner, having chosen the soft edge of 0133: "Next let's improve looks of mushrooms and other old foliage! Show me similar graphics style and something to choose from". They were small, flat and seen from the side, or hardly to be seen at all (the stubs).

Three looks of mushrooms and two of the rest were shown (`tools/mockups/fungi.py`, `oldleaf.py`; `docs/shots/m20/mushroom-choices.png`, `old-foliage-choices.png`). The owner: mushrooms a "Mix of B and C. B maybe a tad more top-down 3d effect"; "Everything else (a vs b) b wins - except lily that is a".

## Decision

- **Mushrooms are slender or broad, half and half**: pointed caps whose lip bows down in front, and wide flat ones with their gills under them. **Most are small, a dozen pixels across, and one in five is large** (the owner, on seeing them in the game: "for the most part a little smaller? The some still a bit larger?"); two side by side always differ. The meadow's are brown, and red where a slow field says so (`FungusDesignAt`); amber caps and glowcaps have the same shapes in their own light.
- Leaf clumps are a low ring of round leaves; pampas, foxtails, seed grass and sedge a loose clump with heads that lean out; the pale lily an open star; moss small fronds with lights at their tips; roots two arches.
- What is left of a plant that is cut shows as short stalks with pale ends. Flower stems, the root stump and the moss sprout are drawn to match.
- **They stand.** All of these are designs of `ObjectArt.Plants.cs`, drawn over the ground with a shade of their own. Those whose kind lies flat (`TileKind.Flat`: walked over, blocking nothing) still do as far as the game's rules go; `ObjectArt.Stands` says that their picture stands. So nothing of the simulation changed.
- A design may say which of its colours shine (`Plant.Shines`): its glow.
- In the forest path no mushroom stands right behind another (`export_forest.py`), as with reeds: two would read as one. Generation is version 142.

## Consequences

The painters of the old ones are gone, with their tables. What still lies flat in the ground's picture: loose stones and chips, lily pads, sherds, the whale's bones. `ALowPlantKeepsToItsOwnTile` holds all of them.
