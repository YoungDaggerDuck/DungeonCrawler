# m15-growing: progress

The builder's log (`docs/work/process.md`). The plan is `docs/work/m14-living/plan.md` (§6, §9, its m15 steps and
tests 31 to 46); the brief is `brief.md`. The steps are built in order. Before step 1 the full suite was 527 green.

## Now

All five steps are done, `m14-living` is merged in at its final state (00a8e4f), and both review rounds are answered.
Draft pull request 18 (into `m14-living`) is the lead's to mark ready.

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

- Step 3: what a place gives back. `TileKind.Leaves` and `DropsUpTo`; tiles `root-stump` (18) and `stone-chips` (19),
  flat, health 1, giving nothing; roots leave a stump and give 2 to 3 wood, loose stones leave chips; the growth table's
  first two lines (stump to roots in 6 to 12 min, chips to stones in 4 to 8); `Digging.Strike` writes what is left and
  draws the yield through `Luck.Count`; `Die` draws through `Luck.Count` too (the same draws as before for both
  creatures, whose most is 2). **Added beyond the plan: a hold keeps off what its own break left** (`Player.keptOff`,
  `PlayerState.KeptOff`, saved as `keptOff`, hashed): with use held, a pick cut roots and cleared their stump 0.35 s
  later, so nothing would come back for a player who holds the button; now the stump waits for a new press. Decision
  0066. First looks for the stump and chips (`ObjectArt`), shown in the art lab unscored; the lab's rules all kept, its
  groups as pinned (no pin). Tests: `GivenBackTests` 39 (`CutRootsLeaveAStumpThatGrowsBackInItsTime`: 32 roots, each
  back within 6 to 12 min at a time of its own, 2 and 3 wood both seen; a stump cleared gives nothing and nothing comes
  back), 40 (`LooseStonesComeBackWhereTheyWereTaken`), `AHoldThatCutsRootsLeavesTheirStumpUntilANewPress` (and its
  save and hash); `GrowthTests` 38 refuses a chain of five lines; `PlayTests.EveryNameInTheTablesIsAnswered` holds
  `Leaves` and `DropsUpTo`. **Moved:** `FirstLoopTests.AWoodenPickCutsRootsForTwoWood` is now `…ForWood` (a stump left,
  2 or 3 wood), `BareHandsTakeLooseStones` (chips left), `CommandTests.ALineIsCompletedWithWhatItsCommandTakes`
  (`/find stone-chips`), two `GrowthTests` that looked at a cut tile. No scripted number moved: every other test of the
  suite passed unchanged with the new draws. Test 45 (600 seeds' start rooms) unchanged and green. 540 green.

- Merge of `m14-living` at 8520654 (m14's fix rounds 1 and 2, and m13's final state: generation 41, the goldens
  re-pinned there), at the lead's word: a3c07d4, a merge commit, no conflicts. This milestone changes nothing generation
  makes (what it adds is never laid by generation), so the version stays 41 and the goldens hold. 545 green.

- Step 4: the plant. Tiles `moss-sprout` (20, flat) and `moss-clump` (21, standing, blocking nothing), each giving
  back its moss; `Items.Moss.Places = "moss-sprout"`; the growth table's two plant lines (sprout to clump 2 to 3 min on
  earth and loam, clump to glowcap 3 to 5 min); `Building.CanPlace` asks a line's grounds; the glowcap gives 1 to 2 moss.
  First looks for the sprout (moss's own greens, `Palette.Leaf`, now among the flat ramps) and the clump (two closed
  buds of glowcap over a mound), shown in the art lab, its rules kept. Decision 0067. Tests: `PlantTests` 41
  (`MossPlantedOnSoftGroundGrowsIntoAGlowcap`: by hand and by `Building`, refused on stone, rimstone and ash; 34 grown,
  clumps in 2 to 3 min, glowcaps 5 to 8 min after planting, each lit; one and two moss both seen; a sprout gives back its
  moss), 43 (`AGardenOfGlowcapsIsFeltAsMossdeep`: sixty round seed 1's start felt as mossdeep, fifty-nine as the hollows
  again); `GrowthTests` 42 (`AFieldFarAwayHasGrownAsIfItHadBeenNear`: seed 1, six moss and two roots, three sessions,
  near, away and back at 150, 400 and 800 s, and the same saved and opened while away; every chunk of the field the
  same hash at each moment; a chain counted from now fails it); `SavingTests` 44 (the script carries moss in its fifth
  slot, which it now chooses among the first five, and plays growths of seconds on both sides: moss is planted, roots or
  stones taken, timers fire and catch up, timers kept by a save come due after an opening, and straight through equals
  saved and played on; with timers left out of the save's copy, it and test 31 fail). **Moved:** the console's
  completion of `/find moss` (sprout and clump). 548 green.

- Merge of `m14-living` at 00a8e4f, its final state (the arrival film's captions, review 3), at the lead's word: a
  merge commit, no conflicts; generation stays 41. 548 green.

- Step 5: art, film and docs. Art lab round I (`docs/art/log.md`): the four objects shown, every rule kept, no group's
  score moved, so nothing pinned; the stump redrawn once (its first look read as a flower). `GrowthFilmTests` (GPU):
  seed 1's start room, two roots cut, two stones taken, six moss planted by the game's own table; once standing by
  through `/time pass` (frames at 0, 2.5, 5.5, 8.5 and 12.5 min), once gone to mossdeep and back twice (5 and 12 min);
  captions count what is there; both end with six glowcaps and the roots and stones back. Looked at, frame by frame.
  **Risk 11 measured:** the first frame back made 7 and 13 light stamps, but a return is a `/go`, a jump, whose first
  frame lights the whole view afresh as any jump's does; decision 0051 holds walking frames to 12, and walking brings a
  grown chunk back at ring 3, off the window, its glowcaps coming into view a few a frame as mossdeep's do. Near, each
  plant comes due at a tick of its own. So nothing was changed in the renderer. `docs/shots/m15/` (both films, two
  frames at full size, the garden, the lab's row of the four objects); `docs/shots/now/garden.png` replaces `gate.png`
  as the newest thing to see (title and window compared byte for byte: unchanged). Roadmap row 15, CHANGELOG, README,
  `owner.md`. CLAUDE.md, the structure guide and decisions 0065 to 0067 were written step by step.

## Fix round 1

Review 1 (of 0668fd2: 1 must, 3 shoulds, 6 nits; the core found exact) is in `review-1.md`, answered finding by finding
in `answers-1.md`.
- M1: the hold keeps the tick it began (`Player.heldSince`, saved and hashed) and keeps off every tile whose time
  began since (`Growth.Began` from the tile's timer), in place of one tile; `GivenBackTests.AHoldSweptBackLeavesEveryStumpItCut`.
- S1 and N5: `Growth` catches a chunk up through the last tick whose growth step ran (set by `Growth.Step` and by
  `GameSession.Resume`); `GrowthTests.ACatchUpStopsWhereNearPlayWouldHaveStopped` (on the due tick, the one before and
  after, and between ticks) fails under either off-by-one and under the old between-ticks rule.
- S2: the film takes up what fell before it films; the frames back wait for the place's name to settle; captions say
  where; `docs/shots/m15/` and `docs/shots/now/garden.png` taken again, with `cut-and-taken.png` new. Looked at.
- S3: art round J, the stump one stub cut low with roots along the floor; no pin (shown, unscored).
- Nits: N1 (two checks), N2 (0065's count), N3 (`Palette.Glowcap`), N6 (any loop refused as one); N4 left, with why.
- Full `tools/check.sh`: 551 passed, 0 failed.

## Review 2

Review 2 (of 2bcda73) found no must and no should; three nits, all fixed (`answers-2.md`): the hold's hash told apart
from no hold on every tick (A), the opening half of catching up between ticks tested (B,
`AWorldOpenedCatchesUpTheChunksItBringsRoundThePlayer`), the film's notes let fade before its frames (C), and the
frames taken again and looked at. Full `tools/check.sh`: 552 passed, 0 failed.

## Next

- The lead marks pull request 18 ready.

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
