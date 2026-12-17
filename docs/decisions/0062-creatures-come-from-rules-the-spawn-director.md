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
  across or down (it comes only where fewer than its crowd stand).
- **No home.** Once a line has won at a place, the tiles feet can reach from it are flooded, 4-connected as bodies
  move, so two walls that meet only at their corners keep it in (`Spawning.Home.cs`). It has not closed if it passes
  `HomeMost` (2,048) tiles, goes more than `HomeReach` (48) tiles across or down from the place, or comes to a tile in
  no chunk (the world goes on there). If it closes and any tile in it holds something that gives light, the place is
  a lit, closed home and nothing comes; a fence stops feet, so it is a door that holds. The beat ends at its first
  flood, whatever it found, so a beat floods at most once. The bound is the review's S6 answered larger than it asked:
  2,048 holds a hall of 45 × 45, and a sealed natural pocket with a glowcap is taken for a home too, which harms
  nothing since no one reaches it without opening it. Flooding from each placed light instead was not chosen: it
  needs a cache kept up to date, where this needs none. Its buffers are kept.
- **A group** (`Spawning.Group.cs`): how many come is drawn from the line's range (`Luck.Count`, no draw for a line of
  one) and cut to the room its cap, `Most` and its crowd leave; the first passed all three, so it comes. It stands on
  the place; the rest stand on members' tiles: those reached from the place by a 4-connected flood over tiles feet
  can enter within `GroupReach` (2) across and down, so in the place's own room and sharing its answer to the home,
  each in the band, in the world, open, with no body on it, and holding all the line asks of a tile (felt biome at its
  own chunk, ground, wall beside, light, distance from the centre, structure). Each is drawn from those left in
  reading order, with no draw where one is left; if fewer fit than were drawn for, fewer come. This is the review's
  M1: no member stands through a wall, in a lit home, on a lit tile, on the wrong ground, or nearer than the band.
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
  whose conditions hold, the group's count where it has a range, and one for each member where more than one tile is
  left. How many is a function of the saved state alone, so a world saved, loaded and played on goes
  as one played straight through. It keeps no state of its own; its counters (`Tried`, `Came`) are a session's, for
  tests. A generator of the director's own (the review's S8, optional) was not taken: the guide says one source, and a
  creature brought moves the other systems' chance anyway once it wanders.
- **What a window shows** (the owner's steer of 17 December; plan §4.7; the review's S4 answered by it). No window
  shows the world as far as the band, so no creature is ever seen to appear, whatever the window's size or shape:
  - **A wider or taller window is drawn a step larger rather than showing more.** `Camera.ScaleFor` is never under
    `Camera.Floor`, `ceil(w / (2 · 16 · Shown))` and `ceil(h / (2 · 16 · Shown))`, with `Spawning.Shown` 28: with nothing
    open, no window shows more than 28 tiles from its middle across or down. Zoom steps never take it lower. The
    interface's scale follows the world's, as it did (`Layout.ScaleFor`). 4:3 and 16:9 windows are drawn as before; a
    window of 32:9 (3840 × 1080) at 5 where it was 4, and a short wide one (1920 × 620) at 3 where it was 2.
  - **Past 28 tiles from where the player is drawn, the world is dark** (`WorldRenderer.ShownAround`, given the
    player's drawn place by `Playing.DrawWorld`, which the window and the tests' window shots draw through; `ShownOn`,
    the last pass): an art pixel of each of `Palette.Gloom`'s greys,
    then `Palette.Void`, what is not seen, as a top's black fades in. With the bag or the crafting window open the
    player is drawn in the strip left of the inventory (decision 0027), and the far side of a window wider than
    about 2:1 shows more than the middle does: that part is dark. With nothing open the dark paints nothing. The
    title and the films, which pass no place, are drawn whole.
  - The two tiles between `Shown` and `Near` cover a figure's height above its feet and the frame's easing.
  - Measured (`ViewTests`): dark with the bag open at 2560 × 1080 (the window would reach 33 tiles), 3440 × 1440
    (30), 3840 × 1080 (39), 5120 × 1440 (43) and 1920 × 620 (33); nowhere at 4:3 or 16:9, nor with nothing open.
  - This changes decision 0027's scale on windows wider or taller than the band allows, and nothing else of it.
- **Generation keeps only what a place is built to hold** (closing decision 0049's interim). The biomes' life rules
  go (`BiomeKind.Life`, `LifeRule`, `Living`, `BiomeRule.Life`, their `*.life.*` salts and the rolls in `Life.In`).
  `Life.In` puts in a chunk, when it is first made, the plan's creatures in its chambers, in the plan's order, then
  the creature at every `C` of every structure placed in it: its biome's native creature, a guardian that never roams.
  **A biome's native creature is a line of its table** (`BiomeKind.Native`, by name, resolved and refused in
  `BiomeRules`, the one place a `C` becomes a creature): the hollows and mossdeep the mossback, cinderways the
  cinderback, the bands none.
- **Generation version 40.** The tiles do not move (the golden text files stay), but what `Life.In` puts in the
  golden chunks does, and the golden hashes hold it (`GenTests.LifeHash`), so they are pinned again. This amends
  decision 0050's ranges: milestone 12 takes 4 to 19, milestone 13 20 to 39, milestone 14 40 to 59; each time
  milestone 14 takes in a change of milestone 13's generation, the combination takes milestone 14's next number. A
  world begun before is refused (decision 0050). **Version 41** is the first such: milestone 13's review fixes (its
  versions 28 and 29: passages only where they can be walked, clearings and bays round structures, a gate's way out)
  merged in under 40, the golden worlds pinned again.
- **A seam for tests:** `NewGame.Start`, `SavedGame.Begin`, `Open` and `Continue`, and `WorldJson.Read` take the
  world's tables, so that a test plays, saves and opens a world with lines of its own (a line that comes at once). A
  world played by other tables is another game; nothing but a test does it.
- **Quiet** (`Spawning.Quiet`) is a setting of a run, not saved: nothing is tried and nothing drawn. A world made by
  hand (`Play`) starts quiet and `Play.Spawning()` turns the director on (guide §11: "quiet the world (no spawns)");
  `NewGame`, `SavedGame` and `Hands` run with it on.

## Consequences

- The simulation decides where creatures come from tiles and distances alone; the window is the client's to keep
  within the band.
- Nothing comes in a lit place. A torch is the player's shelter, and the dark is where things come from.
- Scripts that play the first area for under two minutes are not moved by the director at all.
- `LifeTests.GenerationPutsOnlyWhatAPlaceIsBuiltToHold`: round each ring biome's middle, nothing but a structure's
  guardian. `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` plays with a line that comes at once, and sees
  creatures come and be let go on the way. `SpawningTests.TheGamesLinesBringTheirCreaturesWhereTheySay` (the game's
  lines, rolls of 1) and `AStructuresLineHoldsAcrossASaveAndAnOpening` (dens of a test structure, plots forgotten
  every tick).
- Tests: `SpawnTableTests`, `SpawningTests` (only where a rule says, groups of one to five; every member passes what its
  leader passes, beside a lit room's wall at the band's inner edge; only in the band, groups of five; nothing on a lit
  tile or in a home, a door dug and a fence across it; a hall of 400 tiles with a corner open is a home, a room open to
  the world's edge is not; caps and crowds, a group cut to the room left; groups together, waits and distances kept; a
  quiet world; a beat no line can pass, in the first area and with caps full; nothing while time passes; and from fix
  round 1, guardians counting to a crowd, a wall beside, lit and either light, a biome only the map says, no creature
  of a group over a body, and how often they come to a player standing still, printed for the owner).
