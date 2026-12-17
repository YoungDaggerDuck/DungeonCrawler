# m14-living: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`; its m14 steps are built in order.

## Now

All m14 steps are done and pushed; waiting for review.

## Done

- Step 1: the census and the simulation's light. `Census` (counts of every tile in every layer of each chunk, kept
  through `ChunkAdded`, `ChunkRemoved` and `TileChanged`; a leaving chunk's arrays kept for the next), its lights
  (`Census.Lights.cs`, `Lit`: within `LightKind.LitShare` 0.6 of a light's reach with a clear line, the 3 × 3 chunks
  read); `GameSession.Census`, made first. Decision 0061. Tests: `CensusTests` (2). Commit 475e0f0. 436 green.
- Step 2: felt biomes. `FeltRule`, `FeltOver`, `BiomeKind.Felt`, `Gen/Feeling.cs` resolved and refused by
  `BiomeRules`; `Felt` (`At`, `Strongest`, `Score`, `Counted`; no cache, no allocation); the five lines of §3.2 as
  planned; `GameSession.Tables`, `Rules`, `Felt`; `Play(…, tables)`; `/felt`. `BiomeKind.Native` and `Song` are left
  to steps 7 and 9, where they are first read. Decision 0060. Tests: `FeltTests` (6),
  `CommandTests.FeltSaysWhatIsFeltHereAndDrawsNoChance`. The felt map of seeds 1, 42 and 7 (printed by
  `TheFeltMapOfThreeSeeds`): every hollows chunk felt as hollows; mossdeep and cinderways about 98 % themselves; band
  and wall nearly all themselves; 117–119 of 120 places round the band's middle felt as rimstone. The plan's numbers
  hold, unchanged. Commit 813c455. 443 green.
- Step 3: the spawn table. `SpawnRule`, `SpawnLight`, `Spawns` (the plan's three lines), `WorldTables.Spawns`
  (none by default: test tables bring nothing), `SpawnRules` resolving to `SpawnLine` and refusing with a sentence
  (names, groups past `Spawning.GroupMostOf`, rolls, caps and crowds under 1, distances that leave no room, a
  negative wait; a creature wider than a tile and a light that lights a chunk or more through two public checks a
  test can hand made-up kinds); `GameSession.SpawnRules`; `/felt` says what could come. The structure a line names is
  resolved by its place in the world's tables, as `Laid.Kind` counts, so a hand-made session needs no
  `StructureRules`. Tests: `SpawnTableTests` (2), `PlayTests.EveryNameInTheTablesIsAnswered` reads the table.
  Commit 62922a3. 445 green.
- Step 4: the director, the beat and the place. `Spawning` (constants, the beat, quiet, the skip, tries in the band,
  `Spawning.Places.cs`: standable, the lines' conditions and roll, caps over every roaming creature, the crowd over
  all), `Mob.Roaming` (saved as `roaming`, hashed), `Mobs.Spawn(…, roaming)`, `Mobs.LetGo`, `Luck.Count`,
  `Plan.StructureAt` (by index: no enumerator), last in `GameSession.Step`; `Play` quiet by default, `Play.Spawning()`.
  **A change to the plan:** its skip ("no line can pass on the state alone": wait or cap) does not make the first
  area's two minutes draw nothing, as §4.2 and test 15a claim, because the ring's lines have no wait. So the skip
  also asks whether a line's felt biome is felt in any chunk a place of the band could be in (or, with a plan, any
  chunk there is unfelt and the map may say it). It skips only beats that could not bring anything, so it changes
  draws only. Decision 0062 says so. Tests: `SpawningTests` 9, 10, 12, 15, 15a (also: a new world tries nothing for
  119 s at its start), 16; groups come with step 5. Mutations: dropping the light check or moving the band's inner
  edge fails 9 and 10. The whole suite is green with the director on in `NewGame` (nothing moved: no test plays the
  first area past two minutes, and the walk's spawns in the ring disturbed nothing it asserts). Decision 0062 begun.
  Commit 40040e5. 451 green.
- Step 5: homes and groups. `Spawning.Home.cs` (the flood: 4-connected, `HomeMost` 2,048, `HomeReach` 48, a tile in no
  chunk leaves it open, kept buffers, `Flooded`; the beat ends at its first flood), `Spawning.Group.cs` (the count cut
  to the cap's, `Most`'s and the crowd's room; members' tiles by a 4-connected flood within `GroupReach` 2, each held
  to the band, the place's checks and the line's tile conditions; drawn in reading order, no draw for the last).
  Tests: `SpawningTests` 9 and 10 with groups (1–5, and five), 9a (a lit room 57 tall, its far wall at `Near`:
  48 creatures stood just past it, none inside), 11 (closed, a door dug, a fence), 11a (a hall of 400 with a corner
  open; a lit room open to the world's edge), 12 (a group cut to its cap's room), 13. Test 13a (a structure's line
  across a save) needs `SavedGame` with tables, which is step 7's: it comes there. Mutations: members held only to
  "not a wall" fails 9, 9a, 10, 11 and 13; `HomeMost` 300 fails 11a. Commit c0c4abb. 455 green.
- Step 6: roaming creatures let go. `Spawning.LetGo.cs` (every roaming creature in the world each tick, stepped or
  not, last to first; `FarFor` in whole ticks; let go at 1,200 past 48; a dying one not; runs when quiet too, since
  quiet means nothing comes), `Mob.FarFor` (saved as `farFor`, hashed), `Keeping.Away` lets roaming creatures go,
  `Spawning.LetGo` counts both. Decision 0063. Test 14 (`ARoamingCreatureFarAwayIsLetGo`, with both fields through
  `ThingsJson`); `CapsAndCrowdsHold` now watches 1,150 ticks so that its two far roaming creatures are still there.
  Commit be95860. 456 green.
- Step 7: m12's life rules retired; version 40. `LifeRule.cs`, `Living.cs`, `BiomeKind.Life`, `BiomeRule.Life`, the
  life salts and rolls gone; `BiomeKind.Native` (hollows and mossdeep mossback, cinderways cinderback, bands none),
  resolved and refused in `BiomeRules`; `Life.In` keeps the chambers' creatures and the structures' guardians.
  `Plan.GenVersion` 40, `GenTests.PinnedAt` 40, `HowToPin` names the ranges; the golden hashes pinned again; the golden
  text files compared byte for byte and unchanged (tiles did not move). `NewGame.Start`, `SavedGame.Begin`/`Open`/
  `Continue` and `WorldJson.Read` take `tables`. The table-files list of the maths test gains `FeltRule.cs` and
  `FeltOver.cs` and loses `LifeRule.cs`; the tables test refuses a native creature that is not, and five bad felt
  lines. Tests: `LifeTests.GenerationPutsOnlyWhatAPlaceIsBuiltToHold` (17, replacing m12's two life tests),
  `SavingTests` (18, with a line that comes at once: creatures came and were let go), `SpawningTests` 18a (the game's
  lines with rolls of 1: 43 mossbacks in the hollows, 47 in mossdeep, 34 cinderbacks in cinderways, each where its
  line says) and 13a (dens in every plot of a test biome, the plots forgotten every tick, saved and opened).
  **The suite with the director on:** made quiet: `LifeTests.WhatAStructureHoldsIsPutThereOnce` (it counts mossbacks
  near a barrow; it also counts only those that do not roam). Moved: none. No other test failed or changed its
  numbers; the films of the ring (`BiomeFilmTests`, `StructureFilmTests`) were looked at: the ring has no wandering
  creatures in view now, as the band keeps them out of it. Commit cf7b892. 457 green.
- Step 8: the bounds and the walk. `WorldWalkTests` runs with the game's lines: every creature brought is checked in
  the band on the tick it came, and the spawns a minute by the player's felt biome are printed (seed 1's walk: 18
  came; hollows 2.8 min and none, its two minutes of calm being most of it; mossdeep 4.6 min, 7 came, 1.5 a minute;
  cinderways 3.1 min, 11 came, 3.5 a minute). Decision 0051's bounds hold (mean 0.020 ms, 99 % 0.25 ms). `SpawnCostTests`
  (20): beside a barrow with a structure line first and every roll 1, each beat tries at most 3 and floods at most
  once, nothing between beats (slowest beat's tick 2.7–3.7 ms here); just after an opening the beats plan the plots the
  structure line asks (0 then 4); `Plan.StructureAt` allocates nothing over 1,000 asks. Commit 005f338. 458 green.
- Step 9: what a window shows, and how a felt biome shows. `Camera.Floor` (never under it, zoom or not);
  `WorldRenderer.ShownAround`/`ShownOn` and pass 9 (`Darken`: three greys of `Palette.Gloom`, an art pixel each, then
  `Void`; nothing when the window is inside), set by `App` and `WindowShots` from the scene's drawn player; `PlaceName`
  (hold 1 s, shows 3 s, fades 0.5 s; a world begun not named; asked each frame in `Interface.Update`), `PlaceNameView`
  (twice the interface's size where it fits, only above any open window; notices move under it), `Layout.PlaceName`,
  in `Layout.Covers`; `BiomeKind.Song` ("" everywhere). Tests: `ViewTests` (23a: twelve windows × five states;
  scales as before at 4:3 and 16:9, 5 at 3840 × 1080, 3 at 1920 × 620; dark only with the bag at 21:9, 32:9 and the
  short wide window, as the plan's table says), `ViewFilmTests` (23b, GPU: the sheet `build/shots/living/views/`,
  looked at; and the dark read back as grey, darker grey, black past the square), `PlaceNameTests` (21),
  `InterfaceCostTests.AFrameNamingAPlaceMakesNothingNew` (22). (Not `CoverTests` with the name's band, as this
  line first said: the band was in `Layout.Covers` but not among `Layout.Parts`, so neither `CoverTests` nor `LayoutTests`
  saw it until fix round 1, S3.) Test 23 (the song)
  waits for milestone 11's sound, which is not in this line of work (risk 9). Looked at the border film: walking from
  mossdeep over the map's border, the name stays "Mossdeep" while the chunks round are mostly mossdeep's: the felt
  biome, as decided. Commit e21c6e5. 462 green.
- Step 10: fresh luck. `Engine.Platform.Entropy`, `Storage.Append`; `Luck.Stirred` (`StirSalt`); `Stir`,
  `SavedWorld.Stirs`, `world.json`'s `stirs` (newest 64), `Saving` carrying them; `SavedGame.Open`/`Begin`/`Continue`
  and `NewGame.Start` with a stir; `SavedGame.LuckFile` and `Record` (a line before the first tick, `Details` says it;
  a failure to write said and passed by); `Options` `--exact`, `--stir n` with their refusals; `App.StirFor`,
  `App.Open` and `Running` with an entropy function, `Running.Begin` stirring the title's new world, `LeaveToTitle`
  done with `--stir`. The suite found exactly the five window tests the plan named, each given `--exact`; no other.
  Only stirred openings write to `luck.txt` (an exact one is the saved state itself). Decision 0064. Tests: `LuckTests`
  (24, 25 with a refused world writing nothing and a world begun with a stir, 26, 27, 27a), `OptionsTests` (28).
  Commit 4e81a49. 468 green.
- Step 11: the film and the docs. `SpawnFilmTests` (30, GPU): in mossdeep with the game's lines, standing still until a
  mossback comes 32 tiles off at 62 s, out of sight, then walking to it until it stands in the carried light (looked
  at: in the dark a creature is seen only in a light, so the film walks until it is). `docs/shots/living/`
  (`arrive-film.png`, `views.png`). Decisions 0060 to 0064 complete; CLAUDE.md, `structure.md` (four patterns), the
  roadmap, CHANGELOG and README; `owner.md`. `docs/shots/now/` is unchanged: the title and the start of a world look
  as they did (compared byte for byte), and the newest thing to see is still the gate. Commit 5795845. 469 green.

## Fix round 1

Review 1 (of b7c96ad: 1 must, 5 shoulds, 7 nits) is in `review-1.md`, answered finding by finding in `answers-1.md`.
- Merged `m11-sound` (0337e4e) into this line: 7d65e11, a merge, conflicts resolved keeping both sides; 519 green.
- M1, S1, S2, S3, N1 (22fa368): `AGuardianCountsToACrowd`, `AWallBesideAndTheLightAreKept`,
  `WhereNothingIsFeltTheMapDecides`, `NoCreatureOfAGroupComesOverABody`; `Playing.DrawWorld`; the place's band among
  `Layout.Parts`, two more windows; a dying roaming creature let go. Each test failed under its mutation.
- S4 (d2ac0b9): the entropy has no default; `TestLuck.Never` and `TestLuck.Exactly`; only `App` names
  `Entropy.Fresh` (`LuckTests.NoTestDrawsTheOperatingSystemsLuck`).
- The song follows the felt biome (756c066): `PlaceName.Biome`, `Music.For`, `Playing`; `MusicTests` (test 23 and
  every biome's song in the book). Every tile's sound family was already answered; generation stays version 40.
- S5 (3f19050): `HowOftenTheyComeToAPlayerStandingStill`, and `owner.md` §1 with both measures.
- N2 to N4 (b7ed9a9): the sentence; the 32:9 frame at full size; the film captioned and its header put right.
- The changelog newest first, with the round; the roadmap (f57b008). Full `tools/check.sh`: 527 passed, 0 failed.

## Fix round 2

Review 2 (of 0ef706a: 1 must, 0 shoulds, 3 nits) is in `review-2.md`, answered in `answers-2.md`.
- M1 and the nits (a8ef84d): decision 0063 lets a dying creature go, as the code does; 0060 and 0062 brought up to
  round 1; 0044 marked changed by 0060; `Playing.FollowSong` counted by `InterfaceCostTests` (and a change of song,
  with `SongBook.Named` a plain loop), each test failing under its mutation; `owner.md` §1 as its table shows.
- Merged `m13-structures` at 48fde40 (b1b165c): generation 41, the golden worlds pinned again; m13's teeming-life check
  put as it now holds; the structure films and stills, `now/gate.png` and the arrival film taken again and looked at;
  `owner.md`'s rates measured again at 41.
- Full `tools/check.sh`: 532 passed, 0 failed.

## Review 3

Review 3 (`review-3.md`): no must, no should, one nit, R3-N1: the arrival film's last two captions ran off the frame.
Fixed: the phrase is "in the carried light", and `WindowShots` draws a caption at twice the interface's scale or the
largest under it that fits, failing the test if none does. The film was taken again, every frame looked at, and
committed. Full `tools/check.sh`: 532 passed, 0 failed.

## Next

The pull request (17), marked ready by the lead. Then m15-growing (`docs/work/m15-growing/brief.md`), which branches from this.

## Open questions for the lead

- ~~The song by felt biome waits for milestone 11~~: done in fix round 1, with m11 merged.
- ~~N5 is m13's~~: m13's fix counts a plot's work (`PlotTests.NoPlotDoesMuchWork`), merged in fix round 2. **N7** (drawing under the dark) is a possible later step with a cost test of its own.
- **The plan's skip** (§4.2 step 1) did not hold as written (the ring's lines have no wait, so the first area's calm
  would have drawn chance); the skip now also asks the felt biomes of the chunks within `Far`. Decision 0062 records
  it. It changes draws only, never what comes.
- **Only stirred openings write `luck.txt`**: an exact opening (`--exact`, every test's) writes nothing, since its
  state is the saved one. Say if a line for exact openings is wanted too.
- ~~m13 is not merged in yet~~: merged in fix round 2 at 48fde40, generation 41.
