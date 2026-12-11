# m12-world: progress

## Now

Step 4: the biome map.

## Done

- Step 1: worlds of another version are refused on the title, untouched. `WorldJson.Format` 2 with `format` and
  `begunWith` required; `AnotherVersionException` (earlier or later) from `WorldJson.Read` and `RegionFile.Read`;
  `SavedGame` throws `WorldUnavailableException` with `SavedGame.AnotherVersion`'s sentence for both, and for a
  later region file found by `Sweep` (no new world begun beside, which changes decision 0024). Decision 0050,
  with what a policy after the first release would need. `TitleDriver` lifted out of `TitleTests` into
  `tests/Support` so `VersionTests` drives the title the same way. Commits 9615a7b, and the tests that wrote
  `begunWith` 1. Tests added: `VersionTests` (3), `SaveFormatTests.ASaveOfAnotherVersionOrOfNoWorldIsNotRead`;
  changed: `SavingTests.AWorldOfALaterGameIsRefusedAndLeftAsItIs`, `ASaveWithOnlySomeFieldsOpensWithWhatItHas`,
  `SaveRecoveryTests.ARegionFileOfALaterGameLeavesTheWorldAlone`. 383 tests green.

- Step 2: generation is passes over a tile. `Cell`, `Cave`, `Ways`, `Pits`, `Lay`, `Loose` (each a file,
  `Apply(plan, x, y, ref cell)`), `ChunkGen.Cell` writes the order out, `ChunkGen.Apron` = 1; `Life.In` replaces
  `Generation`'s dictionary of spawns. Version 3 bit for bit (goldens unchanged). Tests added:
  `GenTests.EveryPlannedTorchStands` (2,000 seeds; a mutation that let the pit win fails it on seed 92),
  `TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt` (600), `WhatLivesInAChunkIsThePlansInItsOrder`. Decision
  0045. Commit ec8b888. 386 tests green.
  - Note: a planned torch on a tile its chamber leaves closed (about 6% of torches) is not there, as in version
    3; the torch test says "stands wherever the ways leave it open", not "every torch stands".

- Step 3: the world's tables. `BiomeKind`, `NoiseRule`, `LooseRule`, `LooseWhere`, `LifeRule`, `Zone`,
  `WorldShape`, `Biomes`, `WorldTables` in Content; `BiomeRules` (with `Field`, `Litter`, `Living`, `ZoneRule`,
  `BiomeRule`), `BiomeMap` (zone by radius only, for now), `BiomeAt`, `Parts` in Gen; `Plan(seed, tables)`;
  `Hash.Text`. A wall's own ground is `TileKind.Under` (one source, so a biome names walls only). hollows holds
  v3's numbers and salts; rimstone without end; version 3, goldens unchanged. Tests:
  `GenTests.NothingInGenerationUsesMathsThatDiffersByMachine`, `EveryPartOfGenerationDrawsFromAGeneratorOfItsOwn`,
  `TablesThatNameWhatIsNotThereAreRefusedWithASentence`, `RandomTests.TextHashesAreWhatTheyWerePinnedAt`,
  `PlayTests.EveryNameInTheTablesIsAnswered` (walls' grounds, biomes). Decision 0046. 390 tests green.

## Next

Steps 3 to 12 of the plan's m12 list.

## Open questions for the lead

None yet.
