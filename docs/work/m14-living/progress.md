# m14-living: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`; its m14 steps are built in order.

## Now

Step 5: the director, homes and groups.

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

## Next

Steps 3 to 11 of the plan.

## Open questions for the lead

None yet.
