# 0120. The temple: a place drawn whole, three to a world

Status: accepted (the owner's word on its look, 22 December 2026: "This is fucking amazing! ... Then implement!"). How many there are, and the name, are proposed. Adds
to decision 0052 (structures) and 0053 (plots).

## Context

The temple went through five rounds of pictures (`tools/mockups/sanctuary.py`, `docs/work/m18-tiles/progress.md`). What the owner settled: staged
among the game's own trees and grass, flat on the ground ("Don't use stairs please - don't work with height like that"), a floor that grows old by broken
slabs and moss and not by grass ("instead of reusing grass tiles have some broken tiles/moss etc."), a plan with wings, an apse and a forecourt ("And then not
just a square!"), the square stone in its middle.

It is 41 tiles by 56 with the way up to it: larger than anything the tables laid before, too large to read as one map, and made of things over several tiles.

## Decision

- **One stamp, written in three maps laid over each other** (`TemplePlan`: `Rows` its ground and walls, `Things` what stands, `Moss` a digit a tile). They were
  written by a script from the approved mock-up, so the place in the game is the one in the picture. It is neither turned nor mirrored: everything in it is
  seen from the south.
- **A letter may carry a state** (`StructureLetter.State`): which of a kind's pictures a tile is, or which way light flows in a channel.
- **A picture over several tiles of ground** (`TileKind.Across`, `Down`): the star seven by seven, the basin three by three. Generation gives each tile its part as
  its state. A thing that stands over several tiles has its picture and its light on one, and `Unseen` tiles beside it that only stop feet.
- **The floor is its own ground** (`temple-floor`, broken, ruined), open to the sky. Which slab lies over one, two or four tiles is worked out from the tile's place alone, as
  the mock-up did (`TerrainPainter.Slabs`). A broken slab shows gravel and earth, never grass.
- **Its walls are built** (`temple-wall`), by the rules castle stone has (0111), and come away whole. A wall that has come down in part is an object, low, with a state for each piece.
- **Three in every world** (`StructureSite.InWorld`, `Apart`; `Landmarks`). By plots, one in so many, a place this large finds room in few and some worlds had none. So its plots
  are chosen once for the whole world: each plot of its biome gets a cost by its place, and the cheapest with room take it, two plots apart at the least. A plot
  that has one lays it before anything else. It is a function of the seed, worked out when the first plot is planned and kept, never saved. Over 60 seeds
  every world has three, the nearest 155 to 272 tiles from the start.
- **It is felt as a place**: "Stonewake", with daylight's song until it has one of its own.
- **Its pictures are drawings kept as code** (`TempleDrawings.g.cs`, `SlabDesigns.g.cs`, written by `tools/mockups/export_temple.py` from the mock-up's own pieces), as
  0090's trees are.

## Consequences

Generation version 120; milestone 19 takes 120 to 139. Of the twelve golden worlds the five whose windows hold no temple's plot are as they were, bit for bit.
A set piece larger than a plot (56 tiles) would need plots joined. Another place there is to be a set number of (the ruins with the torn map) is a line with `InWorld`.
