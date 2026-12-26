# 0045: Generation is passes over a tile, in an order written out in one place

- **Status:** accepted
- **Date:** 2026-12-11

## Context

Until milestone 12 a tile was made by two functions (`ChunkGen.Rock` and `Litter`, decisions 0019 and 0037), in
which the order of everything was the order of `if`s: rimstone, the start room, the cave's noise, chambers and
passages, a torch, a pit. The owner asked for world generation to scale (11 December 2026): a new biome a line
in a table, a new pass a part with a generator of its own, neither a change to the code round it. That needs
the order made explicit, so that a pass can be added without reading every other.

The plan's review (`docs/work/m12-world/review-plan.md`, M1) found that the order carries rules the golden
worlds never meet: in version 3 a planned torch is put before a pit is dug, so a torch stands where the pit
noise is high (seed 92 at (0, 52), and 25 more in 4,001 seeds, none of them golden). A split that dug the pit
after the torch would keep every golden hash and still lose those torches.

## Decision

- **A tile is built by passes**, each a file with one function, `Pass.Apply(plan, x, y, ref cell)`, run in an
  order written out once, in `ChunkGen.Cell`, top to bottom:
  1. **Biome** (`Gen/BiomeMap.cs`, the plan's): the tile's zone and biome, whether it is in its zone's closing
     edge, and near a border the other biome and a weight toward it (decision 0047).
  2. **Cave** (`Gen/Cave.cs`): the biome's rock (a wall and the ground under it) and floor, and whether its
     noise leaves the tile open.
  3. **Ways** (`Gen/Ways.cs`): the plan's chambers and passages open what they cover; a slate chamber lays its
     floor. Only tiles of the first area consult them: a tile beyond skips them by its zone.
  4. **Pits** (`Gen/Pits.cs`): a few pits.
  5. **Lay** (`Gen/Lay.cs`): the plan's torches, then the start room as it is written.
  6. **Loose** (`Gen/Loose.cs`): what lies loose.
  A pass writes into a `Cell` (`Gen/Cell.cs`): the tile's three layers, its floor, and the few facts a later
  pass reads (open, opened by a planned way, in the closing edge, laid as written).
- **A pass never reads the world.** One that reads past its tile reads its neighbours' earlier passes, worked
  out again by the same pure functions. `ChunkGen.Apron` is the farthest any pass reads (1: `Loose` reads the
  four tiles beside it), and `Make` works out the passes before it over the chunk and an apron that wide, as it
  worked out the rock over 18 × 18 before; `Tile` does the same for one tile, and a test holds the two to each
  other. This apron is generation's own, apart from the painter's reach of two tiles (`TerrainPainter.Reads`).
- **The rules of precedence are written down, and held by tests over many seeds**, not only by the golden ones:
  - a planned torch stands on any tile that is open once the ways are done, on that tile's floor: **a torch
    beats a pit**. That is why torches are laid after pits. Where the ways leave its tile closed, the rock
    stands (`GenTests.EveryPlannedTorchStands`, seeds 1 to 2,000, seed 92 among them);
  - a pit is dug only where the cave is open by its own noise (near a border between biomes, the blended
    openness of decision 0047): never on a planned way, never within three tiles of the start room;
  - in the closing edge nothing opens and no planned way applies;
  - the start room overrules everything in its rectangle but its `?` letters, and **nothing lies loose anywhere
    in its rectangle, `?` included** (`GenTests.TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt`, 600 seeds);
  - a loose rule applies when **its condition and its roll both pass**; the first rule that does wins.
- **What lives in a chunk** when it is first made is `Life.In(plan, chunk)` (as decision 0049 has it, which adds
  the biomes' life rules after these): the plan's creatures in that chunk, in the plan's order. `Generation` asks it as it makes a chunk, instead of keeping a dictionary of spawns and
  taking from it. A chunk brought back is never made, so nothing is put in it twice; a chunk made again after
  its region file was lost gets its creatures again, as before.
- **Nothing changed in what is made**: this is version 3, bit for bit. The golden worlds and every save hash
  are as they were.

## Consequences

- A new pass is a file and a line in `ChunkGen.Cell`; one that reads farther than its neighbours raises
  `Apron`.
- The order of the passes is read in one place. A rule of precedence a pass depends on is a test of its own.
- Biomes (decisions 0046 and 0047) came in as the first pass, and the cave's numbers moved into their table;
  structures (milestone 13) are laid in the `Lay` pass.
