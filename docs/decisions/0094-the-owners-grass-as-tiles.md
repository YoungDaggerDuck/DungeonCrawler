# 0094: The owner's grass, as tiles, with darker grass and bare earth in whole areas

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0088 (a ground is a tile repeated: grass's tile and how it varies)

## Context

The owner found the meadow's grass "too flat" and showed a picture of the grass they want. Three rounds painted grass by
rule (`tools/mockups/look_grass.py`, `look_grass2.py`, `look_grass3.py`) and each read as "static noise". Then: "We need it
more "tile-based"!! ... Really analyze! Maybe even start 1:1!! Our dark patches are fluid and weird", with a third picture,
which they state is licensed to them ("this I licensed to me! So don't stress - copy as needed!"); it is kept as
`docs/art/licensed/02-grass.jpg` with their word (its licence's terms are still to be recorded there).

Measured, that picture's light grass is one tile of sixteen pixels repeated: its pattern repeats every 47 screen pixels
across and down. The texture reads as grass because it is the same small weave everywhere, a rhythm the eye settles into.
Its darker grass is a second tile, laid in whole areas whose edges run straight or at forty-five degrees through the middles
of tiles' sides. Round 4 (`tools/mockups/look_grass4.py`) rebuilt both tiles from the picture and laid them so. The owner:
"Love it! Make this the standard! And have some dirt patches around the meadow too!"

## Decision

- **Grass is the owner's tile** (`TileStyle.Drawn`, `Look.GrassStyle`): sixteen rows of tone numbers in five tones
  (`TileLook.Rows`, `Ramp`, in `TerrainLooks`), rebuilt from the picture by laying every repeat of its pattern over the
  others, taking the middle value of each pixel (which drops the JPEG's noise and what lies on the grass), sampling it at
  sixteen pixels a tile and fitting five tones (`look_grass4.py --derive` prints them again). Four designs: the tile, and the
  tile with a few inner light marks moved a pixel aside, all meeting along the same edge. No lie of its own (`Lies` 0).
- **Darker grass lies in areas decided at tiles' corners** (`TileLook.Drawn.cs`): each corner is in the area or not by a
  slow field of its own place; a tile is cut between its corners along straight lines through the middles of its sides, or
  across a corner at forty-five degrees. A dark corner alone (a diamond, a mark and not an area) is not dark. The dark tile
  is the picture's own, in its five tones (`DarkRows`, `DarkRamp`).
- **Bare earth lies in patches the same way, rarer and smaller** (`EarthRamp`): its field is finer than the dark grass's; a
  corner with three of its four neighbours earth is earth, so a patch holds no wedge of grass; and a corner of earth must
  be one of a square of four, so no patch is thinner than a tile. Its tile is made from the grass's own marks (a clod of
  light where the grass has its brightest, a speck of shade at some of its darkest), in the meadow's earth.
- **Edges are grass, not lines.** Within two pixels of an edge the grass's bright blades stand into the darker grass and
  hang over the earth, the darker grass's gaps show into the light, and on the earth a line of shade lies under the grass.
- **Rules, not counts** (the owner: "Randomly generated each time - just different tiles! We just set rules!"). The areas
  are worked out from the pixel's place and the world's seed alone (`Around.Seed`, passed down to `TileLook.At`): every
  world lays them afresh, and the grass reads nothing of the world, so `TerrainPainter.Reads` holds and nothing is saved.
  How much of either a stretch holds leans up and down over some thirty tiles (`TileLook.Leans`), so one meadow is shaggy
  and another nearly clean. Measured, not set: over 200 by 200 tiles about 12 % darker grass and 5 % earth, and stretches
  of forty tiles from 6 % to 38 % of the two (`TileGroundTests`).
- **Painted cheaply**: corners are settled a window at a time; a tile whose sixteen nearest corners are alike has no edge
  within two pixels and is painted straight from its tiles (most are), so a meadow's chunk is painted within its bound.
- The lab's `pool-contrast` and `MeadowLightTests` measure light over blocks of eight pixels, not pixel by pixel: a pool of
  light is broader than a blade, and woven grass would read as uneven light. The lab is pinned again (round 28): the
  owner's grass, not the earlier drafts of a meadow, is now what grass is to look like.

## Consequences

- The meadow is the bright yellow green of the owner's picture; its trees, flowers and grasses stand on it as before.
- Bare earth is a look of the grass, not a ground of its own: nothing grows or is built differently there.
- The earlier styles (`Tufts`, `Motifs`, `Weave`) stay, one line back in `Look.GrassStyle`.
- Generation does not change: the grass's areas are its picture's, not the world's.
