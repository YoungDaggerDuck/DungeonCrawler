# 0079: Grass: clover in drifts, blotches, flecks, bare earth, and an edge of blades

- **Status:** accepted (milestone 17, step 2). How grass looks is the owner's to judge, on the lab's sheets
- **Date:** 2026-12-18

## Context

The owner's pictures of a meadow (decision 0077) show grass with far more in it than milestone 16's: in the first,
clover in bold drifts three to six tiles across with plain grass between; in the second, the better colouring, a
mottled warm green, dark blue-green blotches, light flecks and single pixels of tiny bloom; and at the pond, blades
hanging raggedly over the bank. The owner: "nice looking grass … I still want some natural variation, grass edges". The
study of light and foliage shows pinkish-brown earth through the green in patches.

Terrain is painted from the world, a pixel at a time, each pixel from its place and the tiles within two (decision
0013); a ground's look is data (`GroundLook`); and an edge of rock is never roughened by a hash (decision 0022).

## Decision

Grass is one ground in the world (`grass`, `sky-grass` its open-air kind, `sky-petalfall` the same with petals), so the
glade's, the grove's and the skywell's change with the meadow's. Its look gains fields that are **off for every other
ground**, so no other ground moves (`MeadowArtTests.OtherGroundsAreAsTheyWere` holds a hash of them from before):

- **Tones**: `Palette.Meadow`, eight steps from the second picture (round 12: its deep shade, its middle tones for the body
  and its warm yellow-greens for clover and the sun, so that it is rich and never a flat light olive), taken back from how they show under the day to
  full white light; the body is steps 1 to 4. Patches are off (the blotches take their place), the grain and the
  blades fewer.
- **Blotches** (`Blotches`): small dark patches a tone under the body and two in their heart, from two lattices read at
  thirteen sixteenths of the place, so their squares are about ten and five pixels. A lattice of eight would divide a
  tile and show as a grid.
- **The lie of the land** (`Lie`, round 16): one lattice some five tiles across, hollows a tone down and rarer
  drifts a tone up, under the swaths, so that a meadow has broad light and dark and is not one even carpet. It costs a
  lattice a pixel: a chunk of grass takes about three and a half times a chunk of clay, and the bound is five.
- **Light patches**: as many small patches a tone over the body, from a lattice of their own, so that grass between
  drifts is light and shade and never felt (round 13).
- **Clover** (`CloverLook`): rounded clumps of three leaflets, six designs from three pixels to seven across, the
  upper-left leaflet in the sun, the lower-right one a tone down, the shade under and between leaflets a tone under
  the body. A clump is always two tones over the
  body it lies on, so it keeps its contrast in a dark swath. Clumps lie in cells of six pixels, each row moved across
  by a shift of its own and each clump up to half a cell across and down in its cell; how many cells hold one follows a
  drift over 64 pixels, none under `Thick`, thickening fast to at most 220 in 256, so that a drift is clumps side by
  side with plain grass between drifts; and where a cell is likelier than not to hold one (`Gaps`), the grass between
  the clumps is a tone down, in their shade: the dark gaps of the owner's first picture. A pixel looks at four cells.
- **No flecks.** Single pixels of tiny bloom were here until the owner's word of 18 December: what flowers is an
  object in the grass, never part of it (decision 0086).
- **Bare earth** (`Bare`, `Palette.Earth`): patches a tile or two across, broader than deep, lumpy, each **whole**. One
  to a cell of 56 pixels at most, its middle anywhere in the cell. Whether a patch is there is its middle's to say: the
  ground of the tile the middle lies in must be of this material, and that ground's `Bare` in 1,024 of the places hold
  a patch; none where clover has grown thick over the middle. A patch reaches at most 23 pixels from its middle, so
  that tile is within the two the painter reads. `Bare` is the one thing in which grass (230: the fringe of a place,
  1.3 % earth; it was 640 until review 1, when patches under the fringe's falling light read as pits) and grass under
  the sky (40: 0.2 %, a patch to a screen or so) differ. Earth is about as bright as the grass round it and warmer, a
  worn place and never a hole, and because a patch is its middle's, one lying across the
  line between the two is not cut along it.
  - Three ways were tried first and dropped: a threshold on a smooth field gave specks ("droppings") beside its blobs; a
    slow gate over a quicker field gave slivers along the gate's contour; a patch decided by each pixel's own tile was
    cut straight along the line between the two grasses.
- **An edge of blades** (`Fringe`): where grass lies over a lower-ranking ground (loam, earth, silt, water, a pit),
  the bulge of its edge gains teeth: blades two pixels wide that reach out none to three pixels (`Tooth`). A blade is
  one length all the way out, by its place along the line between the two tiles, so the edge has no holes; both
  tiles ask of the same line and agree; blades go in pairs that never reach alike, so an edge never runs level for
  long (98 steps in 200 pixels, the longest level run 4). A tile across a corner has no teeth. The outermost pixel of
  grass is a lit tip where the lower ground lies north or west of it and the blade's shaded underside where it hangs
  over ground south or east, and that ground lies in the blades' shade for a pixel (water has its own line there).
  The edge of a patch of earth is toothed and lit the same way.
- **This is grass's edge alone.** Rock's edge is still never roughened by a hash (decision 0022); the fringe touches
  no wall and reads the same eight tiles round a tile every meeting of grounds reads, so `Reads` stays 2.
- The decals of grass are tufts and a sprig; its clover decals go (clover is the grass's own now), and its large
  leaves are to be a thing that lies on it (the leaf clump, step 8).
- The turfed rock's lightest tone moves a little darker, to stand off the new grass (it is one of the three ways a
  place may end, the owner's question).

## Consequences

- A pixel of grass costs more: two lattices for the swaths, two for the clover's drift, one or two for a blotch, one
  lattice for the light patches, up to four hashes for clover, and for earth a hash a cell near, asked before
  anything else of a patch. `PlaceCostTests.AMeadowsChunkIsPaintedInBounds` holds a chunk under three times clay's.
- `TerrainPainter.GrassAt` says what a pixel of grass is (earth, clover, plain) for tests, which cannot tell
  a leaf from a blade by its tone.
- `ArtTests.AGroundAndItsSkyKindAreOneMaterial` holds that grass and grass under the sky are the same pixels but for
  patches of earth.
