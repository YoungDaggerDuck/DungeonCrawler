# 0051: What generation may cost: on the main thread, counted and timed, and how a worker would hand over

- **Status:** accepted
- **Date:** 2026-12-11

## Context

Generation now asks a biome map, a warp, sectors and a blend of every tile past the first area (decisions 0045
to 0049). The guide (§8.8 [new]) has a chunk made on a worker thread and handed over at the start of a tick,
and §2 rule 11 asks that we pay only for what is near and when there is time. Decision 0019 made a chunk on the
main thread, in about a third of a millisecond, and painting it (about 9 ms) a strip a frame.

## Decision

- **Chunks are made on the main thread**, as before: the 3 × 3 round the player at once when they come into
  another chunk, the rest of the 7 × 7 two a tick (`Generation.PerTick`), nearest first; a new game, an opening
  whose 3 × 3 is not whole, and `/go` make the 7 × 7 at once, once. The machine has two cores, and the sound of
  milestone 11 takes a thread of its own; the cost is small enough not to need another.
- **What a chunk costs**, measured (`GenCostTests`, the median of 100 chunks in each biome, printed): about 0.1 to
  0.2 ms in every biome (0.16 to 0.18 ms here, 0.08 to 0.10 ms on CI), less in the great wall, which opens nothing.
  The biomes' chunks are made in turn, a chunk of each at a time, and timed on a second pass, so that none pays
  for the JIT: the first figures, 0.7 ms in the first area against 0.2 ms in the ring, were the JIT's, measured
  on the biome timed first (the review of milestone 12, S4). The bound is 2 ms for the median chunk of every
  biome. The first area's chunks, whose tiles ask the plan's 23 chambers and passages, come out at 0.15 ms or
  0.7 to 0.8 ms from run to run of one build, as the JIT's profile-guided code for that loop turns out, so no
  biome is held against another (the second review: a check of three times flaked).
- **What a tick may do while walking**, counted, which does not flake: make or bring back the 3 × 3 and
  `PerTick` more chunks; read at most one region file from the disk (at most as many as the chunks it brings back in
  their turn since decision 0053, which says why). And timed, with bounds far above what it
  takes: a tick's mean under 3 ms, 99 ticks in 100 under 25 ms. `WorldWalkTests` walks from the start through
  every biome to the great wall's face and home, saving as it goes and closing and opening the world at the far
  end, and holds all of it; `SavingTests.WalkingFarMakesAndSavesWithoutAHitch` holds the same far to the east.
- **How far generation reaches** is counted too (`Generation.Farthest`, the farthest tile of any chunk made, a
  counter for tests, not saved) and held to the arithmetic of decision 0048: 328 + 63·√2, about 417 tiles.
- **A frame** adds at most one strip of painting (decision 0019) and at most 12 light stamps made; the film at a
  border between biomes counts both (decision 0049's glowcaps make still light stamps as their chunks arrive),
  every frame of a walk from mossdeep over its border into cinderways (`BiomeFilmTests`). The film found the
  camera easing after a `/go` over all the world between, painting 960 tiles in a frame; the camera now goes
  with a jump at once (decision 0048).
- **How a worker would hand over, later**: a chunk asked for at tick T always enters at tick T + k, for a k fixed
  in the code; if the worker is late, the main thread makes the chunk itself, with the same bits, at T + k. So a
  worker changes how long the work takes, never when a chunk enters, and saved, loaded and played on stays the
  same as played straight through. Anything a worker reads (the plan, its resolved rules, milestone 13's plots)
  must then be read-only or locked, and the test counters written while generating (`BiomeMap.Asked`,
  `CentreConsulted`) made thread-safe or left out of generation. Not built now.

## Consequences

- A biome whose rules cost more (more octaves, more fields) shows in `GenCostTests` before it shows in play.
- Milestone 13's plots are planned a few a tick ahead of the chunks that need them, never waited for, and
  counted in the same tests.
