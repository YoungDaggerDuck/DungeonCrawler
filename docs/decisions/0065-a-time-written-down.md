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

### What changes with time, and the system that fires it

- **A line of a table** (`Content/GrowthRule.cs`, `Growths.cs`, `WorldTables.Growths`): a timed tile, what it becomes,
  the least and the most it takes in seconds, and for what is planted the grounds it may go on. The game's lines come
  with what they time (decisions 0066 and 0067). A test plays tables of its own (`WorldTables.Game with { Growths = … }`).
- **Resolved once per session, refused with a sentence** (`Sim/GrowthRules.cs`, as `SpawnRules` is: the review's S10):
  a name that is no object (or no ground, for planting); a timed tile or what it becomes that blocks, so that a timer
  never traps a body nor closes a way (the review's N5); a time under a tick, a most under the least, or more than a
  day of play; a tile with two lines; a chain that does not end, or is longer than four lines. Seconds become whole
  ticks once, as every wait of the simulation does: over when less than half a tick is left.
- **Set through the one door** (`Sim/Growth.cs`): a tile changed by anything but a firing loses its timer in that
  layer, and if what it became has a line it is given one: `lot = s.Random.NextUInt()`, `due = TickNo +
  AfterTicks + (lot × (span + 1) >> 32)`, in whole numbers only. Placing, digging, the console and a test's `SetTile`
  all come through that door. A change of the tile's state alone keeps its timer. A tile written without the door
  (generation, a map written as text, loading) is not timed: generation lays nothing that has a line.
- **Fired on the tick it is due**, in `GameSession.Step` after the drops (the guide's order: drops, growth, effects,
  spawners): every chunk in the world whose next timer is due (each chunk in the world looked at, 121, or up to 170
  on the tick of a jump, before the chunks left behind are put away; `World.Chunks` walked without making anything), in
  order of place, and in each its timers in order. A firing writes what the line becomes, marked as
  its own; if that has a line too, its next due is counted **from the due tick, not from now**, with `lot' =
  Hash.Bits(lot, 1, Luck.ChainSalt)`, so a timer still due fires in the same step. A firing draws no chance.
- **Caught up as a chunk comes back** (the review's S9): `Keeping.BringBack`, the one way a chunk comes back (walking,
  `/go`, waking after dying, opening), asks `Growth.CatchUp` once the chunk and what stood in it are back: every timer
  due by the last tick whose growth step has run fires, which are exactly those near play would have fired by then.
  Within a tick that is every timer due *before* it; one due this very tick is left to this tick's step, as near. So a
  chunk is up to date before anything else in its tick acts in it: a swing on the tick of a `/go` or a waking strikes
  what near play would have struck (`GrowthTests.ACatchUpStopsWhereNearPlayWouldHaveStopped`, on the tick before the
  due tick, on it and after it). Between ticks, as a world opens, it is every timer due by the tick just played
  (`GameSession.Resume` tells `Growth`; review 1, N5). At opening, the chunks the save had in the world come back before
  the tick is set, so nothing fires then; they had fired all that was due when they were saved.
- **Exact, near or away.** A tile's kind at any tick is a function of its timer alone. Nothing reads a neighbour, a
  light or a body, so nothing depends on the order chunks come back in. A field planted at a tick is, at any later
  tick, tile for tile and timer for timer the same whether its chunk stayed near or was put away, saved and opened or
  not. What differs is only when it is seen: away, it changes on the tick its chunk comes back.
- **Nothing is saved but the timers.** `Growth` keeps nothing of its own (its counters are for tests), so saved,
  loaded and played on is played straight through with no new field.

### Why a due tick for each thing, and no chunk stamp

- **Exact.** A stamp's catch-up would replay or estimate, and must be capped.
- **Bounded by what is planted, not by time away**: a chunk catches up at most its timers × 4 firings, however long it
  was gone. The worst tick is a jump into land grown over: `GrowthCostTests` counts it.
- **Nothing written for leaving.** A stamp would mark every chunk changed as the player left it, and hold it in
  memory until the next save; decision 0026 lets an unchanged chunk go at once.
- **Nothing to put right on opening**: no growing set, no stale stamps, no double catch-up.

### The seam for creatures, later (not built)

- A creature that waits or grows keeps the tick it is due on itself, saved with it as creatures are; put away with its
  chunk, it comes back and acts on it.
- A nest or an egg is a timed tile whose line hatches a creature: a field `GrowthRule` can gain (`Hatches`), fired
  like any other.
- If a process with no due tick ever needs the time that passed (a herd's numbers), the chunk record has room for a
  stamp then.

## Consequences

- An m14 world does not open in this build; the title says an earlier version made it, and the owner begins a new
  world. The pull request's "how to try it" says so.
- A chunk record grows by a byte when it has no timers, and by 14 bytes a timer.
- Laying a timed tile draws from the session's chance, so scripts that cut roots or plant draw more than before
  (decision 0066 lists the tests whose numbers moved).
- A tick that brings back many chunks full of overdue timers does all their work at once: about 5 µs a firing here,
  so a jump into 49 chunks of 5,000 timers (15,000 firings) takes some tens of milliseconds, once. Walking brings
  back at most a few chunks a tick, and fields are far smaller in play, so this is the worst case, not the usual one.
