# m15-growing: progress

The builder's log (`docs/work/process.md`). The plan is `docs/work/m14-living/plan.md` (§6, §9, its m15 steps and
tests 31 to 46); the brief is `brief.md`. The steps are built in order. Before step 1 the full suite was 527 green.

## Now

Steps 1 and 2 are done; step 3 (what a place gives back) is next.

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

- Step 2: the growth system. `Content/GrowthRule.cs`, `Growths.cs` (empty until steps 3 and 4 bring the tiles its
  lines name), `WorldTables.Growths` (none by default; the game's in `Game`); `Sim/GrowthLine.cs`, `GrowthRules.cs`
  (seconds to whole ticks by the half-tick rule, `Math.Floor` only; refusals with a sentence; a chain at most
  `LongestChain` 4 and ending); `Sim/Growth.cs` (`Changed` on the one door: a lot from `s.Random`, a state-only change
  keeps the timer; `Step` after the drops, chunks by place; `CatchUp`; chains from the due tick, `Luck.ChainSalt`;
  counters `Fired`, `CaughtUp`, `Set`); `GameSession.GrowthRules`, `Growth`; `Keeping.BringBack` catches up;
  `World.Chunks` is the dictionary's `ValueCollection`, so a tick's walk over it makes nothing. Decision 0065
  complete; CLAUDE.md ("Long waits are a time written down") and the structure guide's pattern ("A time written down,
  fired when due, near or as it comes back") written now rather than at step 5, so that each push is true.
  Tests: `GrowthTests` 34 (`AThingChangesOnTheTickItIsDueAndNotBefore`, with 400 draws spread over the range), 35
  (`ALongOverdueChainFiresInOrderInOneStep`: six firings in one tick in order of due, the last due counted from the
  due ticks, and the room away equal to the room near), 36 (`ATimerGoesWhenItsTileIsChangedByAnythingElse`), 37
  (`CatchingUpIsBoundedByWhatIsPlanted`), 38 (`AGrowthTableThatWillNotDoIsRefusedWithASentence`), 38a
  (`AChunkComingBackIsUpToDateBeforeAnythingActsInIt`: near, `/go start` and waking, each strikes roots on the tick
  it stands there), `GrowthCostTests` 38b (`AJumpIntoGrownLandIsBounded`: 4,967 timers in 49 chunks, 14,901 firings
  as they came back, all three lines of each chain, at most timers × 4; the tick printed, 10 to 72 ms here).
  `PlayTests.EveryNameInTheTablesIsAnswered` reads the growth table. Mutations: no `CatchUp` in `BringBack` fails 35,
  37, 38a and 38b; a chain counted from now fails 35. Nothing else moved (the game's table is empty yet). 537 green.

## Next

- Step 3: what a place gives back. Step 4: the plant. Step 5: art, film and docs.

## Decided

- **38b counts and does not time.** The plan says its tick's time is "held under a bound set at three times what it
  measures"; the lead's brief for this milestone says growth's cost is to be counted, not timed, and on this machine
  under another reviewer's load the same tick took 10 to 72 ms. The test holds the count (firings at most timers × 4,
  and exactly timers × 3 for its chains of three) and prints the time.
- **A test of the longest chain's refusal** (more than four lines) needs six objects that block nothing; until step 3
  there are four, so step 2 refuses a chain that does not end, and step 3 adds the refusal of one too long.
- **Tiles written without the door are not timed** (generation, text maps, loading): only a change through the one
  door sets a timer, and generation lays nothing that has a line. Decision 0065 says so.

## Open questions for the lead

None yet.
