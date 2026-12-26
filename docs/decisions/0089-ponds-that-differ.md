# 0089: Ponds that differ, the pond the owner chose

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0081 (the meadow's pool: its shape), 0088 (the pond sunk as a hole: its look)

## Context

On 19 December 2026 the owner chose the pond's look from rounds of mock-ups (`tools/mockups/look_pond.py`: `boxy`,
`clear`, `dark`, `pads`, `floor`; they picked `clear` 1, then `dark` with a lighter edge, `pads` 1, and `floor` 1, "PERFECT").
Then: "we need to code this in a smart way so we don't get same pond and grass every time! Randomness in shape, how
walls curve/are rugged, where plants are, etc. I need you to CAREFULLY examine especially how terraria does something
like this", and to show ten random worlds.

What a cave sandbox of that kind does, as far as its wiki and its modders' guides say:

- **Shapes from a runner.** Its world generation lays irregular masses with a "tile runner": a splotch of tiles at a
  place, then another a step on, the step's heading nudged at random each time, the splotch's strength changing as it
  goes. A small strength over many steps is a long thin path, a large strength over few steps a broad blob. Other
  helpers give an edge an organic look by blotching it, or end a shape's edge raggedly at random.
- **A tile's picture from its neighbours, and a few of each.** Every tile is "framed": which of its neighbours are of
  its kind chooses the piece of its sheet it shows, so edges and corners join. Each such piece comes in a few variants,
  chosen at random when the tile is framed, so a run of the same tile is never one picture repeated.
- **Plants by rule.** Water plants grow where their rule allows: cattails on a block under one to seven tiles of
  water, lily pads on the surface over three to twelve tiles of it, each on the kinds of ground its rule names; the
  world tries tiles at random every tick, so they come and go in no fixed pattern.

## Decision

The same three, in our own way:

- **A pool is a run of blobs** (`RingPool`, `Ringed.PoolShape`): from where it begins, a path steps east by one to two
  tiles a blob, its heading up or down nudged by a tile at most each time and never further than `Strays` from where it
  began; at each step a squashed disc of its own breadth and depth (`AcrossLeast` to `AcrossMost`, `DownLeast` to
  `DownMost`). Every number is drawn first, from the pool's own generator, as before. Then the shape is made one that
  reads as water (`Ringed.Smoothed`): a bay a tile wide filled, a tile that makes no square of four with three others
  given back to the land, in turn four times; land the water closes round filled; the largest piece kept. A pool of
  fewer than `Least` (10) tiles is none. The meadow's is three to five blobs, the glade's two or three. Of 300 meadows,
  191 of 209 pools have a shape no other has, 6 to 14 tiles across and 3 to 7 down (`PoolTests.NoTwoPoolsAreAlike`).
  Generation is version 101.
- **The shore is not the tiles' edge.** The bank reaches in over the water by three quarters of a pixel to three and a
  half (`TerrainPainter.ShoreReach`), by two slow fields of the world's place, so the outline wanders in long curves with
  small bumps and is rounder at a corner, as rock's is (0022); never a hash on the outline. The far bank's cobbles and
  the stones under the water, the pebbles on the floor, a rock sunk on it (one deep tile in five), the ripples and the
  glints are all by place. So the same shape anywhere else is drawn otherwise (`TileGroundTests.APoolIsAHoleInTheGround`).
- **The look is the owner's pick** (`TerrainPainter.Sunken.cs`, `SunkenLook`): a short face of cobbles above a pale
  broken line on the far bank, the cobbles going on down under the water and fading; the sides' cobbles likewise; a
  deep green line at the near bank (the owner: dark, then "a tad less dark"); shallow blue to deep blue, the floor of
  our own earth and pebbles seen faintly; the grass darkening toward the water in dithered steps, a pale lip over the
  face. A pixel still reads tiles two away and no further: the wander is worked out for the tile and the eight round it,
  and the ring two away is taken by its tiles, which only the depth's colour and the last of the far bank's fading read.
- **The pads are the owner's pick** (`ObjectArt.LilyPads`): five designs of two or three small bright pads, one budding
  yellow, and one of a broad pad with the pink water lily, larger, drawn pixel by pixel. They are strewn as before, by
  rule: groups of two to four off the shore, where water is on every side, a design each by place.
- **Ten worlds** (`TenWorldsTests`): the first ten seeds with a meadow holding a pool, each meadow and its pond painted
  and lit as the game shows them, in `build/shots/worlds/`.

## Consequences

- Worlds of version 100 are refused (0050). The golden worlds are pinned again.
- The capsule's tests (four tiles deep, one run a row, rounded ends) are gone; what holds now is that a pool is one
  piece, every tile of it in a square of four, no hole, inset in the sky, and that pools differ.
- The water's colours are the mock-up's, before the light step: under the day they come out darker than the owner's
  picture. The light step (later in milestone 18) is where that is judged.
- Trees, foliage and the rest of the meadow go through the same process next: mock-ups, the owner's pick, then built
  with variation by place and by rule.
