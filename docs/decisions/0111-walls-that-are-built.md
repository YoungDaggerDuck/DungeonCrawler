# 0111. Walls that are built: castle stone and timbered stone, the same block, seen whole

Status: accepted (the owner's choice, 22 December 2026). Adds to 0014, 0021 and 0023.

## Context

The owner: "stone walls that player can build to build a house", and of the four drawn: "I love the castle stone and stone
and timer. Again check view angle." Every wall of the game is rock: rounded, its stones by the noise of the place, its top
fading into black two tiles from the room (0022, 0023). A house's wall in that shape would be a boulder, its outer corners
black.

## Decision

- **A built wall is the same block as every wall** (0021): eight rows of top over a face a tile high. Its height and its
  view are the game's own, checked against it by `tools/mockups/look_fences2.py` (`angle.png`) and in the game.
- **It is made by hand** (`TileKind.Built`, `BuiltLook`, `TerrainPainter.Built.cs`): straight edges and square corners, a laid face
  of 64 pixels before it repeats, and on top a coping of cut stones round a fill a little sunk, or planks inside a beam.
  Rock's stones never come from a built wall (`TerrainPainter.RockLook`), nor its rubble. It has no ground of its own
  (`Under`): what it stood on is what is left.
- **Its top is never black** (`LightField.LightBuilt`): the whole of it takes 0.72 of the brightest open tile beside it, and one
  with none beside it 0.6 of the brightest two tiles off. A house lit from within keeps its corners. So a wall's light
  reads two tiles out where rock's reads one, and `WorldRenderer.LightMargin` is 5.
- **Castle stone is the stronger** (health 300, no blow under 20 does anything), timbered stone 240 with the same threshold.
- Its picture in the hand is a small block of itself (`BuiltIcons`).

## Consequences

No light passes a built wall (0014 as it was), so a house without a lamp is dark within but where the sky is over it: no
wall has a roof. Doors and windows are not made yet; the owner is asked. Another built wall is a tile, an item, a recipe,
a `BuiltLook` and its face in `export_build.py`.
