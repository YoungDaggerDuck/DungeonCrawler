# m15-growing: progress

The builder's log (`docs/work/process.md`). The plan is `docs/work/m14-living/plan.md` (§6, §9, its m15 steps and
tests 31 to 46); the brief is `brief.md`. The steps are built in order. Before step 1 the full suite was 527 green.

## Now

Step 1 is done; step 2 (the growth system) is next.

## Done

- Step 1: timers in chunks, and m14's worlds refused. `Worlds/TileTimer.cs`; `Chunk` keeps its timers (`Timers`,
  `NextDue`, `TimerAt`, `SetTimer`, `DropTimer`) in the order (due, layer, place), and `Chunk.Hash` mixes them only
  when there are any, so the golden worlds keep their hashes. `ChunkRecord` writes and reads them (format 2: a 7-bit
  count, then place, layer by the file's names, due, lot); `Pack` can write under another game's names for a test, as
  `RegionFile.Write` can (`RegionNames.IdOf`, `FileLayerOf`), so `Recode` carries them. `SaveJob.ChunkCopy.Timers`,
  copied by `Regions.Snapshot` on the main thread. `RegionFile.Format` 2, reading 2 only (1 is an earlier version's;
  0 is still damaged); `WorldJson.Format` 3; `SavedGame.Sweep` refuses a region file of another format either way
  (`Swept.Earlier`). Decision 0065 begun (timers and the files; the growth part comes with step 2). CLAUDE.md and the
  structure guide say format 3 and 2. Tests: `TimerTests.ATimerComesBackFromItsRegionFile` (31: a record, `KeptAside`
  while far, a region file read back as the player returns and as the world opens),
  `TimerTests.ARegionRewrittenKeepsEveryOtherChunkWithItsTimers` (32a: five chunks of one region, more than five chunks
  apart so that four stay in their file; the fifth changed and saved; once copied, once from a file written with an
  older game's names, layers in another order and ids reversed, so recoded),
  `VersionTests.AWorldOfMilestone14IsRefusedAndLeftAsItIs` (32: an m14 world on the title, and a format-3 world with one
  format-1 region file, both refused as earlier and left byte for byte). Changed: `SaveFormatTests` (a chunk's timers
  in the round trip and the hand-written older record; a chunk of rock is a byte longer; `format: 2` is now an earlier
  version's), `SaveRecoveryTests` (the later format is `Format + 1`; `ChunkCopy`'s timers), `VersionTests`
  (`WorldJson.Format` is 3). Mutations: without `Swept.Earlier`, test 32 fails; with records copied even under older
  names, 32a fails. The goldens did not move (test 33).

## Next

- Step 2: the growth system (`GrowthRule`, `Growths`, `WorldTables.Growths`, `GrowthRules`, `Growth`, catching up in
  `Keeping.BringBack`), tests 34 to 38, 38a, 38b.
- Step 3: what a place gives back. Step 4: the plant. Step 5: art, film and docs.

## Decided

- `World.Chunks` is iterated by `Growth.Step` each tick (planned in step 2): it will be given a struct enumerator so
  that a tick allocates nothing for it.

## Open questions for the lead

None yet.
