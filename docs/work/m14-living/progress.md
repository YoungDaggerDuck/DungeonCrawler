# m14-living: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`; its m14 steps are built in order.

## Now

Step 3: the spawn table.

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
  hold, unchanged.

## Next

Steps 3 to 11 of the plan.

## Open questions for the lead

None yet.
