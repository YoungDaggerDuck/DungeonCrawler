# m12-world: answers to review 1

The review is `review-1.md` beside this. Every must and should is fixed, and so are all nine nits but N7, which
is the lead's. Each fix has a test that fails without it; the mutations named here were run. They are all in
the round's commit (see `progress.md`, "Fix round 1"). The whole check is green: 412 tests.

## Must fix

- **M1. Basalt's words against its numbers.** I kept the numbers and changed the words. The plan gave basalt
  600 health and a threshold of 110, so a stone pick breaks it slowly, in twenty strikes. Stone takes eight and
  mossrock four, and a wooden pick rings off basalt. That gives the "harder" feel without walling a player into
  cinderways. `Tiles.cs`'s comment and the CHANGELOG now say so. `owner.md` asks whether basalt should wait for
  the next pick instead: that would be its threshold alone.
  - Test: `RingRockTests.AStonePickBreaksMossrockInFourAndBasaltInTwenty`. It counts strikes for mossrock (3
    hurt, 1 break) and basalt (19 and 1). It also checks that a wooden pick rings off both and that deeprock
    takes nothing. A threshold of 140 or more fails it.
- **M2. `/go` into a sealed cell.** `ChunkGen.OpenNear` takes a `room`. A tile counts only if a flood over
  generation's tiles reaches that many open tiles. The flood stops early on success, or when it meets a tile
  already known to be joined. It remembers sealed pockets and joined ground, so each component is flooded
  once. `/go` asks for `Commands.GoRoom` = 400 tiles, and so do the art lab and the film. `Landing` still
  takes the world as the player left it, so a pocket the player built is taken as it is (decision 0048 says
  so).
  - Test: `CommandTests.GoNeverLandsInAPocketOfRock` covers seeds 1–100 × both ring biomes. It runs its own
    flood over `ChunkGen.Tile` and needs at least 400 tiles. It also plays seeds 3 and 32 (`/go cinderways`)
    and 33 (`/go mossdeep`) through `NewGame.Start` and floods the live world.
  - Mutation: with the flood off, it fails on seed 3: "(42, −214) with 1 tiles to walk to".
- **M3. The reach check held nothing.** The walk test also checks the counter from below: `Farthest` must be
  at least |far end| + `Generation.Around`·16. Over the far end at 318.9 it reads 394.2. With the counter never
  updated, it fails: "0.0 tiles out … lies at least 48 tiles past the walk's far end (318.9)".

## Should fix

- **S1. The blend and the slope.**
  - `BiomeTests.ABearingTurnsByUnitsPerTileAcrossATile` steps 2 tiles square to the radius at 64 angles. It
    measures the bearing at ×1000 scale and requires `UnitsPerTile` within 3%.
  - `BiomeTests.TheBlendIsAHalfAtABorderAndReachesItsTiles` uses eight sectors of a seed whose turn puts
    borders on the axes and the diagonals. Across each border the two tiles name each other, at 0.5 ± 0.15
    (worst 0.110), and `Cave.Margin` steps by at most 0.15 (worst 0.109). Round each border, the weighted tiles
    are counted by the true angle at every other radius across the ring: 2·Blend ± 30% a radius (15.8–21.0).
  - Mutations: units without `1 + t²` in `BiomeMap` gives 10.3 at a diagonal, which fails. No blend fails the
    naming.
  - An upper bound on how far a weighted tile may lie from the other biome cannot hold: the wobble's slope
    stretches it without limit on the tiles. That is why the count is used.
  - `Cave.Margin` was split out of `Cave.Apply` with its arithmetic unchanged, and the goldens did not move.
- **S2. Back and forth.** `BiomeTests.Changes` takes runs of one or two tiles into the run before them. The test
  covers 100 seeds × radii 140, 218 and 296 of the game's tables, plus the test tables' four seeds: four changes
  every time, each within warp + wobble + 1 of a border. 0047's sentence now says this. Clearing the one-tile
  pokes is left for the next version raise.
- **S3. Life in the golden hash.** `GoldenHash` folds in `Life.In` for every chunk of the area and the window,
  in order (creature, x, y). I re-pinned under version 6, since nothing made changed. Checks:
  - a cinderback rule of 1 in 349 moves it, and so does mossback 1 in 400;
  - mossback 1 in 499 does not, because `Hash.Below` multiplies and shifts, so 1 in 499 and 1 in 500 pick
    almost the same tiles. Any change that moves a creature moves the hash.
- **S4. Cost.** Every biome's 100 chunks are made in turn, one chunk of each at a time, twice, and only the
  second pass is timed. It now reads 0.12–0.18 ms for every biome with caves and 0.04–0.13 for the wall. A new
  check: no biome with caves costs more than three times another. Timing the biomes one after another, without
  this, gave hollows 0.62 ms against the ring's 0.27–0.29 when run alone (the review saw 0.80). 0051 now has the right figures and no longer gives a cause.
- **S5. The art.**
  - Round G: ash and basalt are cool in plain light, so under the torch they are greys. Test:
    `TerrainTests.UnderATorchTheCinderwaysAreGreyAndNotClay`, which needs lit blue ≥ 0.7 of red; the old ash
    was 0.58.
  - The biome sheet shows each band where most faces of its rock stand over the cave, with at least a third
    of the screen open. Rimstone is now seen from the ring. `ArtLabTests` needs ≥ 8 faces for each band (the
    inner border gave 0).
  - Mossdeep's clay patches are put to the owner in `owner.md` with the pictures, as asked.

## Nits

- **N1.** `Bearing.Of` masks to a turn. (8193, −1), (100000, −1), (20000, −2) and (2·10⁹, −1) are tested.
- **N2.** `Engine.Nearest`: one rule (`Far`, `Before`, `Tile`), used by `OpenNear`, `Landing`, `/find` and
  `BiomeMap.Better`. `Tile` keeps looking until no further square can hold a nearer tile. Test:
  `NumTests.TheNearestTileIsTrulyTheNearestAndTiesGoNorthThenWest` checks that (4, 0) beats (3, 3), checks the
  ties, and checks that nothing is asked past the deciding square. `BiomeMap.NearestOf` keeps its coarse
  stride, which is a different search.
- **N3.** `Commands.Complete(line, plan)` reads the plan's biomes. The interface keeps one delegate, so a frame
  makes nothing. Tests check that other tables complete `earthy` and not `mossdeep`, and that no plan completes
  only `start`.
- **N4.** The great wall's name goes in the map's lower right corner. `OverviewTests` checks that its letters
  there lie over the great wall alone.
- **N5.** 0045 now says `Life.In(plan, chunk)` and points to 0047 for the blended margin.
- **N6.** The maths scan refuses an alias of `Math` (`global` or not) in any file of `Game.Sim`. It is tested on
  sample code: `using M = System.Math; M.Atan2` is caught.
- **N7.** This is the lead's. Noted: the draft PR goes up at the first push.
- **N8.** `--overview` says "needs the game's font, '…Tiny5.ttf', which could not be read". It is tested by
  running the fontless copy in `SavedWindowTests`.
- **N9.** The cinderback's darkest tone is a step up (#2c2428 → #362d32). The art lab's existing rule holds it,
  so no new test was added. Its look in the dark goes to the owner.
