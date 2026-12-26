# 0026: The world is put away: an active area, and a keeper of chunks

- **Status:** accepted; changed in part by 0151 (how far out: the rings) and 0063 (a roaming creature, one the spawn director brought, is let go far
  away and with its chunk, as this record foresaw)
- **Date:** 2026-12-11

## Context

Until now the world was never put away: every chunk made stayed in memory and every creature was stepped,
which is right for one small area and wrong for a world with no edge. The guide (§8.6) says: keep creatures
and drops in lists by chunk, step the chunks within a set distance of the player (start with 4 chunks), keep
a ring more loaded, save and drop the rest. Saving (decision 0024) needs to know where the chunks go when
they leave, and must bring them back as they were. The simulation cannot name the saving layer, which is
above it.

## Decision

- **`Keeping`** is a system of the session, stepped right after `Generation`. When the player comes into
  another chunk, every chunk more than `Keeping.Loaded` (5) chunks away, counted as `Generation` counts
  (the most of across and down), is put away, in order of place, with the creatures and drops that stand in
  it. Creatures and drops are stepped only within `Keeping.Active` (4) chunks of the player
  (`Keeping.IsActive`); those beyond stand as they were. Chunks are made within `Generation.Around` (3), so
  walking to and fro over an edge puts nothing away.
- **`IChunkKeeper`** is the seam, in `Game.Sim`: `PutAway`, `BringBack`, `Hash` (for tests: it changes
  nothing), and `Attach` to the session as it is made. `KeptAside` keeps chunks in memory, for a world never
  saved; `Game.Saves.Regions` keeps them in memory until a save has written them, then lets them go and reads
  them back from their region file. A chunk put away as its file already holds it (unchanged since it was
  written, and nothing standing in it) is let go at once, and only a chunk with something standing in it is
  written again for being put away. A `KeptChunk` is a chunk with its creatures and drops in the order they
  were stepped.
- **`Generation` brings back before it makes**: a chunk kept for a place comes back as it was left, and what
  the plan put in it is not put there again; only a chunk never made is made. `Keeping.BringBack` says which
  (`Brought`): back, never kept, or kept but not to be read just now (a region file another program holds,
  decision 0024). That last is never made in its place: it goes back in the queue and is asked for again in
  its turn. A session in a world made by hand brings back and never makes.
- The creatures and drops in the world are kept in one list each, as before; they are taken out by chunk
  (`TakeIn`) when it goes and added again (`Resume`) when it comes back. Their order is kept, so a world
  saved and loaded steps them in the same order.
- **Creatures far away are kept, not let go.** §8.6 lets wild creatures far away simply go, as the reference
  does. Here every creature so far is put in its chunk by the plan when the chunk is first made, and the plan
  never puts one there again: one let go would be gone for good, and the world would empty as it is walked.
  So creatures go and come back with their chunk, and stand as they were while it is away. When creatures
  come from their own ground near the player (§8.6, "where they come from"), those that came so can be let go
  far away, as the guide says.

## Consequences

- A creature farther than four chunks from the player does nothing until the player comes near again, and
  none is ever let go.
- The world holds at most 11 × 11 chunks; what was put away and not yet written stays bounded by the saves
  (`SavingTests.WalkingFarMakesAndSavesWithoutAHitch`).
- A test that counts chunks counts what was made (`Generation.Made`), not what is in the world.
- The renderer and the light already let go of a chunk that goes and repaint its neighbours when it comes
  back; a test checks that a renderer that followed the start room being put away and brought back draws
  what one made fresh draws.
