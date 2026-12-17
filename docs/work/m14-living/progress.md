# m14-living: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`; its m14 steps are built in order.

## Now

Step 2: felt biomes.

## Done

- Step 1: the census and the simulation's light. `Census` (counts of every tile in every layer of each chunk, kept
  through `ChunkAdded`, `ChunkRemoved` and `TileChanged`; a leaving chunk's arrays kept for the next), its lights
  (`Census.Lights.cs`, `Lit`: within `LightKind.LitShare` 0.6 of a light's reach with a clear line, the 3 × 3 chunks
  read); `GameSession.Census`, made first. Decision 0061. Tests: `CensusTests` (2).

## Next

Steps 3 to 11 of the plan.

## Open questions for the lead

None yet.
