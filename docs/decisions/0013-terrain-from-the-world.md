# 0013: Terrain is painted from the world, pixel by pixel

- **Status:** accepted; it changes how the guide's §6 is met for ground and walls. Changed in part by 0021 (a
  wall's top is its own picture, not the ground's) and 0022 (the edge field has no grit, and the edge of rock
  is made of its own shape and stones, not of the ground's field). That terrain is painted from the world,
  pixel by pixel, stands.
- **Date:** 2026-12-10

## Context

Ground and walls were painted as tile pictures: sixteen designs of each ground, and a wall picture for each
set of open neighbours, chosen by a hash of the tile's place, with edges painted over the joins.

The owner asked for "infrastructure that can manage variation in looks of blocks next to each other" so that
neighbours match better, and gave references in which the floor has no visible grid, rock runs on across tile
borders, and every join is ragged.

Tile pictures cannot give that. A design repeats; two neighbours can draw the same one; and what runs across a
border has to be cut at it, or drawn twice and made to agree.

## Decision

**Nothing in the terrain is a tile picture.** `TerrainPainter` (`Game.Client/Art/Terrain`) paints the ground of
a rectangle of tiles, and the faces of its walls, one pixel at a time. Each pixel's colour comes from its place
in the world and from the tiles up to two tiles from it.

- **Texture comes from the place.** Grain, patches and the lumps of rock are whole-number noise of the pixel's
  world position (`Noise.Lattice`, `Hash`), so they run across tile borders with no seam and never repeat.
- **One field moves every edge.** `Wobble.Bulge` says how far an edge bulges at a place, up to 3 pixels. The
  ground's rims, a wall top's rim and a pit's lip all ask it, so they agree at every corner with no special cases.
- **The higher rank reaches into the lower, never the other way.** A ground outranks a pit, a higher-ranking
  ground outranks a lower, and a wall's top outranks all ground. So a tile is always whole in its own material,
  and only its neighbours' edges reach in. Distances are from the pixel's middle to the neighbouring tile,
  which makes corners round.
- **What a kind looks like is data.** `GroundLook` and `WallLook` hold tones and sizes; `TerrainLooks` is the
  table, a look for each kind of ground and wall. A new kind of terrain is a line in `Tiles` and a look.
- **Small details never match side by side.** A tile's crack or stone is chosen by `TerrainPainter.DetailOf`
  from the half of the list that goes with its place, as the squares of a chessboard go, so two tiles side by
  side never carry the same one. How many tiles carry one drifts over a few tiles.
- **A change repaints only what it can reach.** A pixel depends on tiles at most `TerrainPainter.Reads = 2`
  away, so `BakedChunk` keeps a rectangle of out-of-date tiles, and `ChunkBaker` repaints that and no more.
- A chunk has two pictures: its ground, 256 by 256, and the faces of its walls, a cell of 16 by 22 for each tile.

## What of the guide is kept

§6's rules for art: shared ramps, light from the upper left, dark tones that lean to plum, pictures at true
size. §5.7: the still world is baked, and a baked world kept up to date draws the same pixels as one made
fresh. §4: everything a place decides comes from `Hash` and `Noise`, in whole numbers, the same on every machine.

`ArtLibrary` stays the one door for the pictures of things (decision 0009). Terrain does not go through it,
because it is not a set of pictures; `TerrainPainter` is in the same layer and is the only code that decides
what terrain looks like.

## Consequences

- Three tests hold the design: a place is painted the same whatever is painted with it; a change reaches no
  further than `Reads`; and a renderer kept up to date draws what one made fresh draws.
- Painting a chunk takes about 6 milliseconds on this machine, where copying tile pictures took well under
  one. A chunk coming into view is painted once, one a frame ahead of the camera; a dug tile repaints a
  five-by-five patch. If that ever shows, the plain-ground path is the place to make faster.
- If the owner ever allows drawn files (decision 0009), terrain would take them as textures to sample by world
  position, not as tile pictures.
