# 0065: A time written down: each timed tile keeps the tick it is due, near the player or away; region format 2

- **Status:** accepted, at the owner's word ("things outside of vision can still be affected by time! … Don't create
  spreading moss for now!", 11 December 2026, and "I'm fine with older worlds no longer working!"); its numbers (how
  long things take) are the owner's to judge by feel (decisions 0066 and 0067)
- **Date:** 2026-12-17

## Context

The owner asked for time that reaches what is out of sight, as in a farming sandbox, and for nothing that spreads.
The guide says how (§7, "Long waits are a time written down"): what grows keeps the time it happened, and its stage
comes from that; nothing is stepped, it costs nothing while the player is away, and it is right the moment they come
back. The plan for milestones 14 and 15 (`docs/work/m14-living/plan.md`, §6 and §9) and its review (`review-plan.md`,
M2, S9, S10, N4, N5) shaped the rest. The lead first worded it as "a chunk keeps when it was last stepped and catches
up when it returns"; a due tick for each timed thing does the same, more exactly, and is what is built (below).

## Decision

- **A timer is a tile's time written down** (`Worlds/TileTimer.cs`): its place in its chunk, its layer, the tick it is
  due, and its lot, the number drawn for it when it appeared. It is not called `Timer`, which the implicit usings take
  for `System.Threading.Timer`.
- **A chunk keeps its timers** (`Chunk.Timers`, `NextDue`, `SetTimer`, `DropTimer`): none by default, at most one for
  each place and layer, listed by when they are due, then by layer, then by place. What belongs to a tile is kept
  with its chunk, as the guide keeps a chest's contents by its tile (§8.3). Only the session's `Growth` changes them,
  and every change comes with a change to its tile through the world's one door, so the keeper of a saved world
  already marks the chunk changed and nothing new is written for leaving. Loading puts them back before the chunk
  comes into the world.
- **Kept everywhere a chunk is kept.** `Chunk.Hash` mixes them after the tiles, and a chunk with none hashes as before,
  so the golden worlds keep their hashes; `World.Hash`, `Hashing.Kept` and `Regions.Hash` cover them through it.
  `KeptAside` keeps the chunk itself. A save copies them on the main thread with the tiles (`SaveJob.ChunkCopy`).
- **A record holds them** (`ChunkRecord`, region format 2): after the layers and before what stands in the chunk, a
  7-bit count, then for each its place (u8), its layer (u8, an index into the region's layer names), the tick it is due
  (i64) and its lot (u32). `Unpack` maps each layer by its name and lets a timer of a layer not known any more go
  with what was in it; a record with two timers for one tile, or a layer past the file's names, does not add up.
  `Pack` writes today's names, or, for a test, another game's (as `RegionFile.Write` can), so `Recode` carries them.
- **Milestone 14's worlds are refused** (the plan's review, M2). A record is bytes in `RegionData`, which carries no
  format, and reaches a new file either copied as it is or through `Recode`; neither knows a record's format, so a
  record of format 1 would be misread, or lost when its region was first written again. So:
  - `RegionFile.Format` is 2, and only 2 is read: 1 is an earlier version's (`AnotherVersionException`, earlier), a
    later one a later version's, as before. A format no game wrote (0) is still a damaged file.
  - `WorldJson.Format` is 3: "chunks keep their timers, in region files of format 2". A `world.json` of format 2 is an
    earlier version's, and it is the first file opening reads, so a world of milestone 14 is refused before anything
    of it is read, and left exactly as it is (decision 0050).
  - `SavedGame.Sweep` refuses a world with a region file of any format but today's, either way, where it looked only
    for a later one. A later one wins the sentence when both are there.
  - Generation does not change: `Plan.GenVersion` stays what it was, since this is not generation's change.

  Then every record a world holds is of format 2, and both ways `Saving.Write` carries a record see only format 2.
- **Keeping worlds, after the first release.** A record of format 1 is a record of format 2 with no timers, so reading
  one as such is a few lines in `Unpack` (no count to read) and `RegionFile.Read` (format 1 accepted, its records
  marked), when worlds must be kept (decision 0050, "After the first release").

## Consequences

- An m14 world does not open in this build; the title says an earlier version made it, and the owner begins a new
  world. The pull request's "how to try it" says so.
- A chunk record grows by a byte when it has no timers, and by 14 bytes a timer.
- The rest of the decision (what a timer does, catching up, and why no chunk stamp) is written with the growth system
  that fires them.
