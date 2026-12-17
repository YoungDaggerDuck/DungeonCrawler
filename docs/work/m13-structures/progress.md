# m13-structures: progress

## Now

Fix round 2 done and pushed; the pull request's description written (draft).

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

- Step 4: grown rooms, **generation version 23** (commit 405bf42). `GrownRule`, `StructureKind.Grown`,
  `Forms/Grown.cs` (a walk from an edge slot, at most 2·slots² steps, a room in each slot entered joined to the one
  before by a way one wide; the first room's way out to the door and its `@`; slots entered filled with the biome's
  rock, others the cave; lights and `C` by one room in N), validated in `StructureRules`. The warren (4 × 8, 4–7 rooms,
  light 1 in 3, `C` 1 in 2) in one plot of cinderways in three. Passages keep a tile off what a structure writes
  (`Laid.WritesNear`), not its rectangle. Looked at the sheet: with only walls between rooms and the cave the den
  blurred into the cave; cut into a mass of rock it reads as a den. The sheet draws a structure larger than a screen
  whole, at twice. Golden text letter `X`, a torch on ash. Tests: `StructureTests.AGrownWarrenIsWholeAndHasADoor`
  (2,000 warrens: whole, walled but at its door, one door on its edge, one `@`, steps in bound, lights and places by
  their rule; placed warrens walked into from their doors), refusals of grown forms. 420 tests green.

- Step 5: pieces joined at their doors, **generation version 24** (commit 497b14a). `StructurePiece`,
  `StructureKind.Pieces`/`Spread`, `Forms/Joined.cs` (entry piece and its way in kept clear by a strip; each open
  door met by a weighted, turned piece with a facing door beside it; no overlap, within the spread; 8 tries a door,
  24 pieces; unmet doors walled, met doors floored, the way in run out to the edge), validated in `StructureRules`
  (a wall inside a door, a corner door, `@` outside an entry piece refused). The barrow (stone, five pieces, spread
  36) in one plot of mossdeep in four. Looked at the sheet: halls, corridors, crossings and tombs of stone, the
  tombs' `C` places as small plots of loam, glowcaps. Tests: `StructureTests.JoinedPiecesMeetAtTheirDoorsAndNever…`
  (2,000 barrows: no overlap, met doors side by side, one join a piece, tries in bound, one door on its edge, whole
  and walled; placed barrows walked into), refusals. 421 tests green.

- Step 6: key places, the gates, **generation version 25** (commit f4fb366). `KeyPlace`, `WorldTables.Keys`,
  `Structures.Keys`, `KeyRule` (refusals: no such structure, no band and opening zone beyond, not a two-door stamp
  facing north, more than fit round a turn), `Key`, `Plan.Keys.cs` (placed first, 32 bearings drawn by their own
  generator, apart by `Apart` degrees plus 1,500 units for the bearing's 4.1°, turned to the nearest axis, outer door
  3 past the zone's edge; fits as sites do, and its inner door's passage begins on open first-area ground); the way
  out cut through the band (Ways opens `Key.Way` past the first area, band or not), its end joined by its plot, plots'
  structures keeping off it. Sites' door joining skips a door onto the band. The gate stamp (stone hall, rimstone
  vestibule, the seal). Looked at the sheet: torches on squares of clay looked wrong, so the gate has a letter of
  its own for a light on stone; the outer door's clay threshold is left for the owner (`owner.md`). Decision 0054.
  Tests: `KeyPlaceTests` (600 seeds: two gates ≥ 120°, halls within 100, outer doors in the band, facing out, sealed,
  ways off the start room and the great wall, ending on ring ground; seeds 1 and 42: sealed, and broken they lead to
  the ring), `GenTests.EveryStructureHasAWayInThatCanBeWalked` (the whole world of seeds 1 and 42: from the start every
  first-area structure and gate hall; from a gate's end every ring structure, hollow and the other gate's end), key
  refusals. 424 tests green.

- Step 7: definitions alone, and what lives in them (commits 9ebbfce, the merge 94d7c33, 6d421c6). The done-when 3 test
  for a structure was step 3's (`GenTests.ATestStructureFromTheTableAloneIsPlacedAndLaid`). `Life.In` puts the
  biome's native creature at each `C` of the structures in a chunk (barrow: mossbacks; warren: cinderbacks), before
  the life rules, which pass those tiles: **generation version 26**. `/go` and `/find` know structures
  (`Commands.Structures.cs`: the plan's own and the plots within five plots; `/find` counts tiles not as laid where
  the chunks are loaded); completions too. **Merged `m12-world` at df57798** at the lead's word: conflicts in
  `Commands.Find`/`Names` (m12's `Nearest`, completions from the plan's tables), `Lab.Report`, the golden hashes
  (which now cover what lives in chunks): **version 27**, tiles unchanged. The map outlines every structure
  (looked at: warrens, barrows, shrines, gates and their ways through the band all show). The golden rules hold
  every seed's golden area to its gates' halls and a shrine. Tests: `CommandTests.GoAndFindKnowStructures`,
  `LifeTests.WhatAStructureHoldsIsPutThereOnce`, the map's outlines in `OverviewTests`. 433 tests green.

- Step 8: art, the walk, docs (commit 3a361f6). `StructureFilmTests.AWarrenAndAGateArePaintedAStripAFrameAtMost`
  (GPU: `/go warren`, walked to its furthest room; `/go gate`, its hall to the seal, the seal broken, out along its way
  into the ring; at most a strip and 12 light stamps a frame). The world walk now goes by a first-area shrine, through
  a gate (seal broken), by the ring's nearest shrine, barrow and warren, to the great wall and home (38,921 ticks,
  every bound kept). Art round H logged (nothing scored); pictures in `docs/shots/structures/`, `docs/shots/now/gate.png`
  the newest thing to see; README, roadmap (row 13), changelog, owner's list. Looked at every frame sheet. 434 tests
  green.

- Fix round 1 (`review-1.md`, answered in `answers-1.md`; commits 0f4f2f9, 6f3e81a, 3872b37, ecc068f, 2f5be5f):
  **generation version 28**. The owner's rule came during it (17 December 2026, through the lead): a structure may
  stand behind rock the player digs, never behind rimstone (but a gate's seal) or deeprock, with open ground round it.
  - M1: `Joining.Join` lays only passages that can be walked (an `opens` the caller gives: the first area but its
    closing edge, ground plots plan; off the start room and structures; bends in bounds), else seeks tile by tile
    (first-area chambers) or leaves the place to the pick (a root, in plots). `Clearing`: a blob and a lobe before
    every door, open ground round every structure in bays (`Laid.Hugs`); a structure fits only where its clearings
    open. `ReachTests` (200 whole worlds, side by side): every passage walked end to end, everything reached digging
    what a stone pick breaks, nothing past the band with the seals whole, every clearing open, open ground round.
    `JoiningTests`. `tests/Support/Reach.cs`, the one search (N9).
  - M2: the walk's route from a plan of its own; `Generation.PlannedInTurn` held to 0.
  - S1 best of three, 99th percentile. S2 `KeyMargin` 1,700 with a test of the worst bearing. S3 the bearings round
    the turn, else refused. S4 `StructureKind.Floor` (gate and barrow stone; `i` gone). S5 tested over 600 seeds. S6
    refused. N1 `KeyDoorPast` 4, the seal in the band. N2, N3, N5 to N8, N10, N11 as `answers-1.md` says; N7 left.
  - Pictures: `docs/shots/structures/*` and `docs/shots/now/gate.png` again (the warren from its door's clearing, the
    seal two steps off, stone floors); looked at each, and at the art lab's sheet (the warren's open ground runs as a
    strip along its straight sides: asked in `owner.md`).
  - Mutations, each failing its test: 16, in `answers-1.md`. 437 tests green (`ReachTests` 39 s of 133).

- Fix round 2 (`review-2.md`: no must, 2 shoulds, 5 nits; answered in `answers-2.md`): **generation version 29**.
  S7 0053's figures. S8 a plot's work counted (`BiomeMap.Asked`, `Plot.TilesTested`), not timed. The warren's ditch
  (N12, the lead's ask): the ground all round gave way to a few bays, hollows against a structure's edge at hashed
  places (`Laid.Bays`); never in a pocket it walls in (N13, `Laid.Shuts`); a door on the floor inside it (N14: the gate's
  way out on rimstone); N15 answered in 0054; N16 `structure.md`. `REACH_SEEDS` raises the whole-world seeds. Six new
  mutations each fail their test. Pictures again; looked at.

## Next

The owner's look, and the merge.

## Open questions for the lead

- Decision 0051's "a tick reads at most one region file": the walk holds reads to the chunks a tick brings back in
  their turn (`Generation.PerTick`), with the reason in decision 0053; at generation 28 it reads one. Say if you want
  it otherwise.
- The whole-world search takes 45 s on this machine when quiet, 85 s under another agent's load (two cores, worlds
  made side by side). If the suite is too slow, `ReachTests.Seeds` is one number.

- The creature letter is `C` (the plan's: upper case, relative to the biome), as `m` is in the start room's text map.
  A `C` holds the biome's native creature (`BiomeRule.Native`, today its first life rule's), resolved in
  `BiomeRules` alone, and gets it when its chunk is first made (step 7).
- `/go` and `/find` look for structures within five plots of the player (the plan said two): from the centre that
  reaches the whole ring, at most 121 plots planned once. Recorded in decision 0053.
