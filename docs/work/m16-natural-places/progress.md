# m16-natural-places: progress

## Now

Step 2: the ringed form.

## Done

- **Step 0.** `work-process` (820764d) merged in (52a6d18): the plan, its first review, the board, and CLAUDE.md's
  bullet "One cohesive world, mostly underground" under "What this is". Full check green (549 tests). The plan's
  second look (`review-plan-2.md`, 1 must, 3 should, 7 nits) copied in and taken into `plan.md` in place, with a
  table "Revised after the second look": a place is felt from its tiles (`FeltRule.Underfoot`, `FeltOver.Near`,
  `Reach` 6), the aimed try drawn from the census, step 14 split into 14a to 14c, and the nits.

- **Step 1.** The tiles and their rules: `TileKind.Edge` and `Sky`, `Tiles.IsEdge`, `IsSky` and `NoFooting`; the
  fifteen tiles (ids 22 to 36) and the items bloom and blossom with first looks; five ramps; `TerrainLooks.Material`, so
  a ground and its sky kind are one material (salt and details); the families grass, water, leaf and bough in
  `TileSounds` with names that exist; `Collision`, `Building`, `World.IsOpen` and `ChunkGen.OpenNear` ask for an edge;
  the seven letters. Decision 0071. Tests: `PlaceTests` (feet and shots at water, nothing placed on it, `/go` lands on
  the bank, the letters), `ArtTests.AGroundAndItsSkyKindAreOneMaterial`, every object in `WhatStandsHasHardEdges`. Two
  tests counted the old tables (`ALetterMeansOneThingWhereverItIsRead`: 25 fixed letters; `/find st` completes
  `still-water`). 553 tests.

## Next

Steps 1 to 10, then stop and report to the lead (the walk filmed and heard).

## Open questions for the lead

None.
