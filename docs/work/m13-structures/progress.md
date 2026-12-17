# m13-structures: progress

## Now

Step 4: grown, the warren in cinderways.

## Done

- Step 1: structures laid into letters; two shrines in the first area, **generation version 20** (commits d84cbc6,
  and the native creature below). `StructureKind`, `StructureForm`, `StructureSite`, `StructureLetter`, `Structures`
  (the shrine), `WorldTables.Structures`; `Letters` (one table; `TextMap` reads its fixed letters from it),
  `StructureRules`/`StructureRule` (refusing with a sentence), `Laid`, `Door`, `Forms/Stamp` (eight turnings),
  `Joining` (the v3 loop moved unchanged: the golden worlds moved only at the shrines and their passages),
  `Plan.Sites.cs` (sites by cost: grid of 12 inside 88, cost round 64, 12 from the start room, 3 from every way's
  wandering edge, 32 apart; door stubs and passages from `centre-ways`), the `Lay` pass's laying half (structures
  before the start room). `BiomeRule.Light` and `BiomeRule.Native` (the lead's note: a `C` resolves to the biome's
  native creature in `BiomeRules` alone). The art lab's `structures.png` (looked at: the shrine reads as a lit room
  with a slate cross round a pillar). Tests: `StructureTests` (5: turnings, letters, any order across chunks, where
  structures stand over 600 seeds, refusals), the golden rules (structures as laid and walkable from the start, for
  every golden seed; laid tiles skipped by the biome rules), `ArtLabTests.TheStructureSheetShows…`,
  `PlayTests.EveryNameInTheTablesIsAnswered` (structures). Decisions 0052 and 0053 (first area). 412 tests green.

- Step 2: plots, **generation version 21** (commit b911792). `Plots` (the plan's cache: `At`, `Has`,
  `Forget`, `For`, `Planned`), `Plot` (doors placed by the edge alone, the first ground both sides along it; the
  biome's hollows, `HollowRule`/`BiomeKind.Hollows`, mossdeep 3 × r4–7 on loam, cinderways 2 × r3–5, one in three on
  slate; passages by `Joining` with bends kept inside, a stray bend clamped in), `Ways` reads plots within reach
  (never in a band), `Plan.ForgetPlots`, `Plan.CentreConsulted`; `Generation` plans plots ahead, two a tick. Each way
  is box-tested before its square roots (no change in what is made; first-tier code had made the first area's chunk
  about 1 ms in a filtered run). Looked at the map and the biome sheet: a disc of earth patch in mossdeep read as made,
  so mossdeep's hollows are loam. Tests: `PlotTests` (5), the walk counts plots a tick (2 at most). 417 green.

- Step 3: structures in plots, **generation version 22** (commit 43ca42d). `Plot` places, before its hollows, the
  structures of its biome by plots: a candidate one plot in N by the kind's own salt (`StructureRule.Roll`), sorted
  by a hashed cost, laid by its own generator (`StructureRule.Generator`), four places inside the plot by `Reach`,
  the first that fits (edge in its biomes, the passage to each door ending on plotted ground, 4 clear of others).
  Hollows keep off structures; door stubs and passages keep a tile off them. `Plot.Biome`, `Plot.Placed`,
  `Plan.PlacedIn`; the `Lay` pass lays a tile's own plot's structures (never asking for a band's tile). The shrine
  stands in one plot of mossdeep in six (measured about one in seven over 30 seeds). The art lab's sheet shows the
  first shrine of mossdeep: a ring of mossrock in an open cavern, like a ruin. Tests:
  `GenTests.ATestStructureFromTheTableAloneIsPlacedAndLaid` (a rimstone hut in every plot of a test biome),
  `StructureTests.EveryStructureOfAPlotStandsWhereItsRulesSay`, plot structures in the any-order test and in
  `PlotTests`, structures' salts in the salt test. 419 tests green (one full run was killed for memory and run again).

## Next

Step 4 (warren), version 23. Then 5 (barrow), 6 (gates),
7 (definitions alone, what lives in them, `/go` and `/find`, map marks), 8 (art, the walk, docs).

## Open questions for the lead

- Decision 0051's "a tick reads at most one region file": with plots the ring's caves changed and the walk's way home
  now comes diagonally into the centre, where the four region files meet; one tick brings back, in their turn, two
  chunks of two regions not yet read, and reads both. Holding it to one would make when a chunk enters depend on what
  was read (breaking saved-equals-straight-through), so the walk now holds reads to `Generation.PerTick` (2), with the
  reason in the test and in decision 0053. Say if you want it otherwise.

- The creature letter is `C` (the plan's: upper case, relative to the biome), as `m` is in the start room's text map.
  A `C` holds the biome's native creature (`BiomeRule.Native`, today its first life rule's), resolved in
  `BiomeRules` alone; whether a structure's `C` places get their creature at the chunk's making comes in step 7.
