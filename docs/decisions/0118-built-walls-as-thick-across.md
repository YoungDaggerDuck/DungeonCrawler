# 0118. A built wall is as thick on top across the screen as down it

Status: taken back the same day by decision 0119, on seeing it and two other ways. It had been accepted (the owner's word, 22 December 2026). Amended decisions 0021 and 0111 for walls that are built; rock is as it was.

## Context

The owner, with two lines drawn on a frame of a house: "For the walls 'top' - the 'vertical' pieces are thicker than the horizontal ones
... I would ideally like it to be the same (so thicker top on the horizontal ones)." A wall's top is its tile's square, drawn up the screen
by eight pixels, and its face, sixteen high, covered the near half of it: a run down the screen showed sixteen pixels of top and a run
across it eight. In rock this is not seen, since rock's top is only ever lit half a tile in from its edge, either way.

The two are alike only if a wall is drawn up by as much as its face is high. `tools/mockups/look_walls2.py` sets three such walls
beside the old: a face of 16, of 14 and of 12.

## Decision

- **A built wall's top is drawn a whole tile up** (`Look.BuiltRise`), over the face it had: sixteen of top, sixteen of face. The shorter faces
  hid less and lost the courses of stone the owner chose.
- **It is painted into a picture of its own** (`TerrainPainter.PaintBuilt`, `BakedChunk.Built`, made only where something is built), and joins only other
  built walls: beside rock, half a tile lower, it ends square, and over rock to the south it shows its face.
- **What stands right behind it shows through.** Its top now hides the whole of the tile to the north, where a torch, a bench or a
  creature may be. Each such thing is drawn once more just in front of the wall, every other pixel of it, as a crown is
  thinned for the player (0082).
- **The far half of its top still finds the tile behind it** under the pointer (`View.TileAt` is unchanged), so that something can be put there.
- The light falls as it is shown: two rows of the light's fine grid for its top (`LightField.Compose`).

## Consequences

Whatever draws something on a wall asks `Look.RiseAt` how high it is. A house needs a room one tile deeper to look as roomy as it did.
