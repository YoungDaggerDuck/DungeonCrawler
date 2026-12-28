# 0179: Roots that keep to their own tile

Status: accepted as built (the owner chose version B, 27 December 2026: "B IS CLOSEST but can be improved a tad", then "Better - but they can't overlap the rocks/walls. Maybe a tad smaller within their tiles?"); the last of it he has yet to judge. Amends 0134 for roots.

## Context

The owner, of the arches round the first room's earth: "let's rebuild these roots from the ground up new design!" and "I like small, tile-based surfaced roots."

## Decision

- A root is one that has come up out of the ground: thick where it comes from, thin where it goes back in, and it parts. It is drawn as strands with a height of their own at every place, round, lit from the upper left, each throwing a shade as far off as it is high (`tools/mockups/newroots.py`).
- **It lies wholly inside its own tile**, with a clear pixel at least on every side, so it never lies over a rock or a wall beside it. No root runs over several tiles.
- There are several, no two alike side by side. They lie on the ground and one walks over them, as before (decision 0066 for what they give).

## Consequences

- `ObjectArt.Plants.g.cs` holds them, written by `export_plants.py`. `MeadowArtTests.ARootLiesWhollyInsideItsTile` holds the clear pixel, of a root and of what is left of one that was cut.
