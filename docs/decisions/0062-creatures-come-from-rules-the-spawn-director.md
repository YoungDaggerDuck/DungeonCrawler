# 0062: Creatures come from rules: the spawn director, in a band of tiles round the player

- **Status:** accepted; which creatures come where, how often, how many at most and in what groups, the two minutes
  of calm and the 24 tiles round the start, and the band itself are the owner's to judge by feel
  (`docs/work/m14-living/owner.md`)
- **Date:** 2026-12-17

## Context

The owner (11 December 2026): "I do, however want to allow for some randomness in how creatures etc. spawn! Not set
spawn points etc. they just spawn based on biomes, criteria, etc." Until now every creature was put by generation
when its chunk was first made (decisions 0019 and 0049), the ring's by interim life rules that were not to be
extended. The guide (§8.6 [model]) has each kind spawn from its own ground near a player, and (§8.2's lesson) says the
simulation never asks about the window: the reference spawns "just outside the view", and the view is the client's.
On 17 December the owner asked: "Maybe instead of not spawning enemies visible on screen should be within x tiles of
the player? So gameplay is similar in different screens?" The plan for milestone 14
(`docs/work/m14-living/plan.md`, §4) and its review (`review-plan.md`) shaped what follows.

## Decision

- **What comes is a line in a table** (`Content/Spawns.cs`, `SpawnRule`, `WorldTables.Spawns`): the creature, the felt
  biome (decision 0060), the grounds it stands on, a wall that must be among the eight round, how lit the place must
  be (`SpawnLight`: dark by default), how far from the world's centre, seconds of play before it may come, a group's
  least and most, a roll (one place in so many that pass), a cap of roaming creatures of its kind in the world, a
  crowd of creatures of any kind round the place, and a structure kind it comes inside. All by string, resolved once
  as the session is made (`SpawnRules`, into `SpawnLine`s), and refused with a sentence: a name not answered; a group
  whose least is above its most or whose most is above `Spawning.GroupMostOf` (8); a roll, cap or crowd under 1;
  distances from the centre that leave no room; a negative wait; a creature wider than a tile; and any light whose lit
  reach is a chunk or more (decision 0061).
- **The game's lines** (starting numbers):

  | Creature | Felt biome | On | From the centre | After | Group | One in | Cap | Crowd |
  | --- | --- | --- | --- | --- | --- | --- | --- | --- |
  | mossback | hollows | earth, stone | beyond 24 | 120 s | 1 | 120 | 3 | 2 |
  | mossback | mossdeep | loam, earth | — | — | 1–2 | 60 | 6 | 3 |
  | cinderback | cinderways | ash, stone | — | — | 1 | 40 | 5 | 2 |

- **A beat** (`Sim/Spawning.cs`, stepped last in the tick, after drops): every `Every` (20) ticks, at `Offset` (7). It
  tries nothing, and draws nothing, when the director is quiet, the player is dead, time passes at once (`/time
  pass`: no ambush while a field grows), `Most` (10) roaming creatures are in the world, or no line could pass this
  beat on the state alone. Otherwise it tries up to `Tries` (3) places, each two draws from the session's random
  source, `dx` and `dy` from −`Far` to `Far` round the player's tile.
- **The band.** A place must lie **30 to 44 tiles from the player's tile** (`Near`, `Far`), counted as the most of
  across and down, the same on every window; one nearer fails its try with no second draw. 44 is inside the chunks
  generation makes round the player (decision 0051). The simulation never reads the window, the camera or the zoom;
  the client keeps every window from showing the world as far as the band (step 9 of the plan, below).
- **The place** must be in a chunk in the world, open to feet (`Body.Blocked` false), and clear of every body.
- **The rules** are taken in table order; a line applies when its conditions hold and its roll passes
  (`Random.Below(OneIn) == 0`), and the first that does wins: the codebase's own pattern for loose rules. A line whose
  conditions fail draws nothing. The conditions: its felt biome (`Felt.At`), its ground, its wall beside, its light
  (`Census.Lit`), its distance from the centre (in whole numbers), the clock against its wait, its structure
  (`Plan.StructureAt`: the kind of the first placement whose rectangle holds the tile, the plan's then the tile's
  plot's, planning the plot if need be, allocating nothing), its cap, and its crowd within `CrowdReach` (12) tiles,
  across or down.
- **Caps count roaming creatures only, every one in the world**, stepped or not (the review's S5): those in the ring of
  chunks loaded and not stepped too. `Most` counts the same. **The crowd counts every creature**, guardians too, so the
  director never piles creatures onto a structure's own.
- **A beat no line could pass draws nothing.** The plan had it skip when every line's wait was not over or its cap was
  full, and claimed that so the first area's two minutes of calm would draw nothing. They would not: the ring's lines
  have no wait. So the check also asks the biome: a line could pass only if its felt biome is felt in some chunk a
  place of the band could be in (the chunks within `Far` of the player, each asked `Felt.Strongest`), or where a chunk
  there has nothing felt and the world has a plan, so that the map may say it. Only a beat in which no line could
  possibly pass is skipped, so skipping changes nothing but what is drawn; at the start of a new world the director
  draws nothing for two minutes, and the chance that decides the first fights is the same as before this milestone.
  It costs the strongest felt biome of at most 49 chunks, a beat, and only once some line's wait and cap allow it.
- **Creatures the director brings roam** (`Mob.Roaming`, saved in `ThingsJson` as `roaming` with a default of false and
  mixed into `Hashing.Mob`), and come through `Mobs.Spawn(…, roaming: true)`, which draws no chance.
- **All its chance comes from `GameSession.Random`**, the guide's one source (§8.2): two draws a try, one for each line
  whose conditions hold. How many is a function of the saved state alone, so a world saved, loaded and played on goes
  as one played straight through. It keeps no state of its own; its counters (`Tried`, `Came`) are a session's, for
  tests. A generator of the director's own (the review's S8, optional) was not taken: the guide says one source, and a
  creature brought moves the other systems' chance anyway once it wanders.
- **Quiet** (`Spawning.Quiet`) is a setting of a run, not saved: nothing is tried and nothing drawn. A world made by
  hand (`Play`) starts quiet and `Play.Spawning()` turns the director on (guide §11: "quiet the world (no spawns)");
  `NewGame`, `SavedGame` and `Hands` run with it on.

## Consequences

- The simulation decides where creatures come from tiles and distances alone; the window is the client's to keep
  within the band.
- Nothing comes in a lit place. A torch is the player's shelter, and the dark is where things come from.
- Scripts that play the first area for under two minutes are not moved by the director at all.
- Tests: `SpawnTableTests`, `SpawningTests` (only where a rule says; only in the band; caps and crowds; a quiet world;
  a beat no line can pass, in the first area and with caps full; nothing while time passes).
