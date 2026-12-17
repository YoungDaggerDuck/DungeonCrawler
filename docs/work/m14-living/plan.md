# m14-living: the plan

Paths are relative to the repository root, as the repository's docs write them. The plan builds on:
- **m12-world** as its branch stands after its fix round (`2ce106f`, generation version 6). That round put what
  `Life.In` puts in a chunk into the golden hash (`GenTests.LifeHash`), which §4.8 has to answer.
- **m13-structures** at step 3 (`43ca42d`, version 22). Step 4 (the warren, version 23) is being built now, and
  five steps are left, among them the gates through the rimstone band (step 6) and what a structure's `C` holds
  (step 7).

Nothing was changed, built or run to make this plan. A first planner wrote it and a reviewer read it
(`review-plan.md`, beside it). A second planner revised it to answer every finding and the owner's steer of
17 December. "Changes after review", at the end, answers each finding by its id.

The owner's words this plan takes in, as the lead passed them on:
- 11 December 2026: "let's be careful with 3 - growth and spread! It was mostly like for plants, potentially
  creatures, etc. just that things outside of vision can still be affected by time! Just think core keeper and
  stardew valley! ... Don't create spreading moss for now!" And: "I want a good degree of randomness in the game
  (like terraria)."
- Fresh luck after a reload is confirmed. The stir comes from the operating system and is recorded in the save
  and in the log, so that a session can be played again. An exact mode, for tests, skips it. The seed's world is
  never touched.
- "I'm fine with older worlds no longer working! I will create new world!" (decision 0050).
- 17 December 2026: "Maybe instead of not spawning enemies visible on screen should be within x tiles of the
  player? So gameplay is similar in different screens?" The lead's steer: creatures come in a band of distance
  in tiles from the player, the same for every window, and none appears in plain sight on a very wide or very
  tall window.

## In short

- **Two milestones.**
  - **m14-living** is the biome felt from the tiles, the spawn director, and fresh luck on opening: 11 steps,
    decisions 0060–0064, generation version 40, from a range of 40–59.
  - **m15-growing** is time written down: what a place gives back, and one plant. It has 5 steps and decisions
    0065–0067, and does not change generation.
  - The cut falls where the save format of chunks changes. Only m15 touches region files, and an m14 world is
    refused by an m15 build, as decision 0050 refuses any world of another version.
- **Felt biomes.** A census counts every kind of tile in every chunk, kept up to date through the world's one
  door. A biome is felt at a place when the tiles round it score enough by a rule in its line of `Biomes.cs`.
  The ring's and the first area's biomes read the 3 × 3 chunks round the place. The two bands, which no one can
  stand in but where a gate or a pick cuts them, read the place's own chunk and come first. Where none is felt,
  the generated map decides. Nothing spreads, so a felt biome changes only when the player digs, builds or (in
  m15) grows things.
- **The spawn director.** Every 20 ticks it tries 3 places at random in a band **30 to 44 tiles from the player**,
  counted as the most of across and down, the same for every window. It draws from the session's own random
  source. Each place is held to rules, one line each, in `Content/Spawns.cs`:
  - a creature, the felt biome, the ground or wall it needs, how dark it must be, how far from the centre, the
    time;
  - a group, a rate (one in N), a cap for its kind, and a crowd for its area.
  - Nothing comes on a lit tile, in a lit and closed home, nearer than the band, or while time passes at once.
    Every creature of a group passes every check its leader passes.
  - Creatures the director brings **roam**: farther than 48 tiles for 20 s, or in a chunk put away, they are let
    go. Generation's creatures (the chambers' guardians, and m13's `C` letters) are kept as before.
  - m12's interim life rules go.
- **No window shows the world past 28 tiles from the player.** A wider or taller window is drawn a step larger
  rather than showing more, and past 28 tiles the world is dark. The dark shows only with the bag open on windows
  wider than about 2:1. So a creature never appears in plain sight, whatever the window.
- **Fresh luck.** Opening a saved world from the window stirs 32 bits from the operating system into the
  session's random source, and only into that.
  - The stir is written into `luck.txt` in the world's folder before the first tick, into `world.json`
    (`stirs`) at the next save, and into the console. `--stir n` plays an opening again exactly.
  - `--exact`, and every test that opens through `SavedGame` or `NewGame` (their default), opens with no stir.
  - Recommended too: a new world begun from the title is stirred, so two worlds of one seed are one place with
    two lucks.
- **Growth is time written down, not stepped** (m15; guide §7, "Long waits are a time written down").
  - A timed tile keeps, in its chunk, the tick it is due and a lot drawn from the session's chance when it
    appeared. Near the player it changes on that tick.
  - A chunk put away is caught up as it comes back, before anything else in that tick acts in it. It ends tile
    for tile as it would have ended near the player, and costs nothing while away.
  - **No chunk stamp is needed.** §6.7 says why, and how creatures use the same idea later.
- **What a place gives back:** roots cut leave a root stump, and loose stones taken leave stone chips. Each comes
  back after a random time within its line's range.
- **The plant:** moss, which every mossback of the first area leaves, is planted on earth or loam. It grows from
  a moss sprout to a moss clump to a **glowcap**, which gives light, and 1 to 2 moss when cut. A garden of them is
  felt as mossdeep, so a player can make a biome.
- **Not built:** spread of any kind, random tile updates that change terrain, day and night, and creatures that
  grow, breed or wait (§6.7 leaves their seam).

---

## 1. One milestone or two, and where to cut

**Two.**

| | m14-living | m15-growing |
| --- | --- | --- |
| What | census, felt biomes, the simulation's light, the spawn director, roaming creatures, m12's life rules retired, what a window shows, how a felt biome shows, fresh luck | timers in chunks, the growth table, what a place gives back, the plant, luck in yields |
| Changes what is saved | `Mob.Roaming`, `Mob.FarFor`; `world.json`'s `stirs` (each with a default); `luck.txt` (not part of a save) | region format 2 (each chunk's timers) and `world.json` format 3; worlds of m14 refused |
| Changes generation | yes: creatures put at making (version 40) | no |
| Steps | 11 | 5 |
| Decisions | 0060–0064 | 0065–0067 |
| Branch | `m14-living` from `m13-structures` (CLAUDE.md: "If the last pull request is still open, branch from it") | `m15-growing` from `m14-living` |

Why cut there:
- The owner asked for care with growth. A milestone of its own lets them see spawning and felt biomes first, and
  say what growth should be before it is built.
- m15 alone changes the region format, and that gets a review of its own.
- m15 reads m14's census (a garden is felt) and its luck (lots drawn from the stirred source), so it comes second.
- One review of this plan covers both. The lead may still run them as one milestone: the steps chain unchanged.

The lead names the second milestone (`m15-growing` here). The roadmap's content milestones move down one.

## 2. The layers and the files

| Layer | m14 | m15 |
| --- | --- | --- |
| `Engine.Core/Platform` | `Entropy.cs`: `uint Fresh()`, 4 bytes from `RandomNumberGenerator.Fill` (in .NET's own library: no package); `Storage.Append`: a line added to a file and flushed | — |
| `Game.Sim/Content` | `FeltRule.cs`, `FeltOver.cs`; `BiomeKind.Felt`, `.Native`, `.Song` (`.Life` and `LifeRule.cs` go); `SpawnRule.cs`, `SpawnLight.cs`, `Spawns.cs`; `WorldTables.Spawns` | `GrowthRule.cs`, `Growths.cs`, `WorldTables.Growths`; `TileKind.Leaves`, `.DropsUpTo`; tiles `root-stump`, `stone-chips`, `moss-sprout`, `moss-clump`; `Items.Moss.Places` |
| `Game.Sim/Worlds` | — | `TileTimer.cs`; `Chunk` keeps its timers; `Chunk.Hash` mixes them |
| `Game.Sim/Gen` | `Gen/Feeling.cs` (a felt rule resolved); `BiomeRules` resolves felt rules and `Native` from the table; `Living` and the life salts go; `Life.In` keeps what a place is built to hold; `Plan.StructureAt` (allocates nothing); `Plan.GenVersion` 40 | — |
| `Game.Sim/Sim` | `Census.cs` (+ `Census.Lights.cs`), `Felt.cs`, `SpawnRules.cs`, `Spawning.cs` (+ `Spawning.Places.cs`, `.Home.cs`, `.Group.cs`, `.LetGo.cs`), `Luck.cs`, `Commands.Felt.cs`; `Mob.Roaming`, `Mob.FarFor`, `Mobs.LetGo`; `Keeping.Away` lets roaming creatures go; `NewGame.Start(…, stir, tables)`; `GameSession` gains `Tables`, `Rules`, `Census`, `Felt`, `Spawning` | `GrowthRules.cs`, `Growth.cs`; `Keeping.BringBack` catches a chunk up; `Digging` leaves and yields; `Building` plants; `Die` counts its drops through `Luck.Count` |
| `Game.Sim/Saves` | `ThingsJson` (`roaming`, `farFor`); `WorldJson` (`stirs`; `Read` takes tables); `SavedWorld.Stirs`; `SavedGame.Open`/`Begin`/`Continue(…, uint? stir, WorldTables? tables)`; `Saving` carries the stirs; `luck.txt` written on opening | `ChunkRecord` (timers through `Pack`, `Unpack` and so `Recode`); `RegionFile.Format` 2, reading 2 only; `WorldJson.Format` 3; `SavedGame.Sweep` refuses a region file of another format either way; `SaveJob.ChunkCopy` |
| `Game.Client` | `Ui/PlaceName.cs` + a rectangle in `Layout`; `Audio/Soundscape` takes the felt biome's song (once m11 is in the base, risk 9); `Program/Options` (`--exact`, `--stir n`); `App` and `Running` pass the stir (an entropy function a test can give, as it gives `newSeed`); `Rendering/Camera.ScaleFor` gains a floor; the world past `Spawning.Shown` is dark (`WorldRenderer`, given the player's place by `Playing`) | `Art/ObjectArt` (four objects), `TerrainPainter.FlatObjects` (stump, chips, sprout) |

Each new thing answers the four questions (structure.md):
- **What is it:** a line in a table: `Spawns`, a biome's `Felt`, `Growths`, `Tiles`.
- **What does it do:** one system that all of its kind go through: `Spawning`, `Felt` over `Census`, `Growth`.
- **What does it look like:** the client's art (m15's four objects).
- **How is it shown:** `PlaceName`, the song, the world's renderer.

The tick, written out in `GameSession.Step` in the guide's order ("drops, growth, effects, spawners"):

```
Generation.Step();  Keeping.Step();  Orders.Step();  Fighting.Gather();
Player.Step(…);  Mobs.Step(dt);  Flight.Step(dt);  Digging.Step(dt);  Drops.Step(dt);
Growth.Step();      // m15: what came due this tick
Spawning.Step();    // m14: roaming creatures let go, then on a beat what comes
```

`Census` has no step. It is made first in the session, before `Keeping` and `Generation`, so it hears every chunk
come, and it counts the chunks a hand-made world already holds as it is made. m15's `Growth` is made after it, so
that the census has counted a chunk before `Growth` changes a tile of it.

## 3. The biome felt at a place (m14)

### 3.1 The census

`Sim/Census.cs`. For each chunk in the world it keeps:
- an `int[Tiles.Count]` count of every kind of tile in every layer. A chunk has four layers, so the ground under a
  wall counts too.
- a list of the object layer's tiles that give light (`TileKind.Light`), by index in the chunk
  (`Census.Lights.cs`).

How it is kept:
- `ChunkAdded` counts the chunk: 1,024 reads.
- `ChunkRemoved` drops it. Its arrays are kept for the next chunk that comes, so walking makes none once the
  world round the player is full.
- `TileChanged` takes one from the count of the tile before and adds one to the count of the tile after, and
  mends the light list.

It is derived, never saved and never hashed. Its test is the codebase's test of every cache: kept equals counted
afresh (§12, test 1).

### 3.2 The felt rule, a line of the biome table

`Content/FeltRule.cs`:

```csharp
public sealed record FeltRule
{
    public required (string Tile, int Weight)[] Counts { get; init; }   // tiles by name, each count times its weight
    public required int AtLeast { get; init; }                          // the score that makes it felt
    public int Rank { get; init; }                                      // among biomes felt at once, the higher rank wins
    public FeltOver Over { get; init; } = FeltOver.Round;              // Round: the 3 × 3 chunks round the place; Own: its own chunk
}
```

`Content/FeltOver.cs` is the enum: `Round`, `Own`.

`BiomeKind` gains:
- `Felt`: a `FeltRule?`. None means the biome is never felt, only fallen back to.
- `Native`: its own creature by name, "" for none: what a structure's `C` holds when laid in it.
- `Song`: a song by name; "" means the cave's.

`BiomeRules` resolves `Felt` once into `Gen/Feeling.cs`: `ushort[] Tiles`, `int[] Weights`, `AtLeast`, `Rank`,
`Over`. It refuses a name it cannot answer, a weight under 1, or `AtLeast` under 1, with a sentence, as it refuses
the rest.

| Biome | Counts (weight) | Over | AtLeast | Rank |
| --- | --- | --- | --- | --- |
| hollows | earth-wall 1, earth-ground 1, stone-wall 1, stone-ground 1, roots 2 | Round | 900 | 1 |
| mossdeep | mossrock-wall 1, loam 1, glowcap 8 | Round | 480 | 2 |
| cinderways | basalt-wall 1, ash 1 | Round | 600 | 2 |
| rimstone | rimstone-wall 2 | Own | 256 | 3 |
| great-wall | deeprock-wall 2 | Own | 256 | 3 |

What the numbers mean:
- **The ring and the first area.** The 3 × 3 window holds 2,304 cells, about 3,500 points of its own kinds in a
  biome's middle. Sixty grown glowcaps (m15) score 480, so they make mossdeep felt in the first area: rank 2
  beats rank 1.
- **The bands.** The rimstone band is 12 to 28 tiles wide (its inner edge is the first area's exact disc, its
  outer edge moved by the warp), and a window of 48 tiles always holds enough of the biomes on either side to be
  felt as one of them (the review's probe: at none of 120 bearings in the band). So a band reads its own chunk
  only: with a weight of 2 on its rock, 256 is "at least half the chunk's cells are this band's rock". It ranks
  above every other biome, so a chunk mostly of band rock is felt as the band whatever lies round it. Neither band
  counts `rimstone-ground`, which the great wall stands on too.
- **What the owner sees.** Walking through a gate's passage in the rimstone band (m13 step 6), the name says
  "Rimstone". At the great wall's face, a chunk mostly of deeprock says "The Great Wall", and one mostly open
  says the ring biome beside it. At the first area's very edge, a chunk that is mostly band rock says
  "Rimstone"; its few open tiles then take no spawns of the hollows line.

These are starting numbers. Step 2 keeps the review's probe as a test (`FeltTests.TheFeltMapOfThreeSeeds`, test
4b), which prints for seeds 1, 42 and 7 how the chunks of each map biome are felt, and pins them with it.

### 3.3 Which biome is felt

`Sim/Felt.cs`, `int At(int x, int y)`. It gives a biome's place in the tables, or −1.
1. Take the chunk of the tile. Sum each felt rule's weighted counts over its window: the chunk alone for `Own`,
   the 3 × 3 chunks round it for `Round`. A chunk not in the world counts nothing. That is about 100 reads, with
   no cache: cheap enough for the director's tries and the client's one read a frame, and nothing to keep equal.
2. Each biome whose score reaches `AtLeast` is felt. The felt biome is:
   - the highest `Rank`;
   - then the strongest, compared as `score_a · AtLeast_b` against `score_b · AtLeast_a` in `long`;
   - then the first in table order.
3. If none is felt, the fallback is the generated map, `plan.Map.At(x, y).Biome`. With no plan (a hand-made test
   world), the answer is −1.

The felt biome is the same for every tile of a chunk. It is a function of the tiles in the world now, and of
which chunks are in the world: at a place 44 tiles from the player, the 3 × 3 window reaches chunks that are
loaded only if the player's walk made them before. That is saved (`world.json`'s `loaded`), so a world saved and
loaded feels the same; decision 0060 says so. `GameSession` gains `Tables` (`WorldTables`) and `Rules`
(`BiomeRules`): the plan's, or for a world made by hand, from tables the test gives, else the game's.

### 3.4 The simulation's light, a yes or no

`Census.Lit(int x, int y)`. A tile is lit when a light-giving object lies within `LightKind.LitShare` (0.6) of
its reach, with no wall on the line between the two middles. The line is `Collision.Clear` in art pixels, with
`Layers.Terrain`.
- That is 4.5 tiles for a torch and 2.7 for a glowcap.
- Only the light lists of the 3 × 3 chunks are read. That holds while no light's lit reach (`LitShare × Reach`)
  is a chunk (16 tiles) or more, which `SpawnRules` checks as it resolves, with a sentence.
- The player's carried light does not count.
- The client's `LightField` is never read.

This changes `LightKind`'s sentence "the simulation never asks how bright a place is", and decision 0061 says so.
Spawning is the only reader in m14.

### 3.5 How a felt biome shows (the owner judges)

- **Its name.** `Ui/PlaceName.cs` reads `session.Felt.At` at the player's tile each frame.
  - When the felt biome has been another for 1 s of real time, the biome's `Title` shows at the top of the window
    for 3 s, then fades. The hold keeps a border along a chunk's edge from flickering.
  - Its rectangle comes from `Layout`. It allocates nothing in a frame (`InterfaceCostTests`), and covers no
    player (`CoverTests`).
- **Its song.** `Soundscape` plays the felt biome's `Song` (m11's `Music`), and the cave's where it is "". Every
  biome says "" now, so nothing is heard to change until the owner wants songs by biome.
- **`/felt`** (`Commands.Felt.cs`) says what is felt here and by how much, for tuning by feel. For example: "Felt
  here: Mossdeep, 1,656 of 480 (mossrock 812, loam 760, glowcaps 11). Could come: mossback." It draws no chance.

## 4. The spawn director (m14)

### 4.1 The table

`Content/SpawnRule.cs` holds data only and names everything by string:

```csharp
public sealed record SpawnRule
{
    public required string Creature { get; init; }
    public required string Biome { get; init; }                // the felt biome; "" for any
    public string[] On { get; init; } = [];                    // the ground it stands on; empty for any
    public string Beside { get; init; } = "";                  // a wall within the 8 tiles round; "" for none needed
    public SpawnLight Light { get; init; } = SpawnLight.Dark;  // Dark, Any or Lit (Census.Lit)
    public int Beyond { get; init; }                           // at least this many tiles from the centre
    public int Inside { get; init; }                           // at most this many tiles from it; 0 for no bound
    public double After { get; init; }                         // seconds of play first (the world has no hour yet)
    public int GroupLeast { get; init; } = 1, GroupMost { get; init; } = 1;
    public required int OneIn { get; init; }                   // its roll, once a place passes its conditions
    public required int Cap { get; init; }                     // most roaming creatures of its kind in the world
    public int Crowd { get; init; } = 3;                       // most creatures of any kind within Spawning.CrowdReach
    public string Structure { get; init; } = "";               // inside a placement of this kind only (m13); "" for anywhere
}
```

`Cap` and `Spawning.Most` count roaming creatures only, so the guardians of m13's barrows never starve the
director near a structure. `Crowd` counts every creature, guardians too, so the director never piles creatures
onto a barrow's.

`Content/Spawns.cs` is the game's table. `WorldTables` gains `Spawns`. `Sim/SpawnRules.cs` resolves them once, as
the session is made: biome, creature, tiles and structure kind each to an id. It refuses, with a sentence:
- a name not answered;
- a group whose least is above its most, or whose most is above `Spawning.GroupMostOf` (8, the kept buffer);
- a cap or a roll under 1;
- a creature whose body is wider than a tile (the director checks a place as one tile; a wider creature will
  need `Body.Overlaps` there first);
- a light-giving tile whose lit reach is 16 tiles or more (§3.4).

`PlayTests.EveryNameInTheTablesIsAnswered` reads it.

| Creature | Felt biome | On | Light | From the centre | After | Group | One in | Cap | Crowd |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| mossback | hollows | earth-ground, stone-ground | dark | beyond 24 | 120 s | 1 | 120 | 3 | 2 |
| mossback | mossdeep | loam, earth-ground | dark | — | — | 1–2 | 60 | 6 | 3 |
| cinderback | cinderways | ash, stone-ground | dark | — | — | 1 | 40 | 5 | 2 |

These are starting numbers. Two minutes of calm in the first area and none near the start room are meant for a
new player.

### 4.2 A beat

The numbers below are public constants on `Spawning`, where the system, the tests, the console and the client
read them: `Every` 20, `Offset` 7, `Tries` 3, `Most` 10, `Near` 30, `Far` 44, `Shown` 28 (`Near − 2`),
`CrowdReach` 12, `GroupReach` 2, `GroupMostOf` 8, `HomeMost` 2,048, `HomeReach` 48, `LetGoBeyond` 48,
`LetGoAfter` 1,200 ticks (20 s).

**Distances from the player are counted as the most of across and down**, in tiles, from the player's tile: the
measure `Keeping` uses for chunks, and the one a window's rectangle is held to (§4.7). Distances from the world's
centre stay round (`x² + y²` in `long`), as the zones are.

Each tick, `Spawning.Step` first lets roaming creatures go (§4.5). Then, on ticks where
`TickNo % Every == Offset`:

1. **Nothing is tried, and nothing is drawn,** when:
   - the session is quiet (§4.6);
   - the player is dead;
   - time passes at once (`Passing > 0`, so that `/time pass` to watch a field grow is no ambush);
   - `Most` roaming creatures are in the world;
   - or no line can pass on the state alone: for every line, the clock is under its `After`, or its creature's
     roaming count has reached its `Cap`. So in the first area's two minutes of calm the director draws nothing,
     and moves no other system's chance.
2. **Up to `Tries` tries.** Each draws a place: `dx = Random.Between(−Far, Far)` and
   `dy = Random.Between(−Far, Far)` from the player's tile.
   - A place nearer than `Near` (the most of `|dx|` and `|dy|` under 30) fails the try, with no second draw.
   - `Far` (44) is inside the chunks generation makes round the player: `Around` 3 makes at least 48 tiles each way
     from the player's tile, and so inside the active area. A chunk of the band not made yet (the outer rings are
     made two a tick after the player crosses into another chunk) fails the try at step 3.
3. **The place must hold:**
   - a chunk in the world;
   - ground feet can stand on (`Body.Blocked` false: ground, no wall, no object that blocks);
   - no body covering it.
4. **The rules.** The rules are taken in table order. A rule applies when its conditions hold and its roll passes
   (`Random.Below(OneIn) == 0`); the first that does wins. That is the codebase's own pattern for loose rules. A
   rule whose conditions fail draws nothing. The conditions are:
   - its felt biome (`Felt.At`, worked out once a chunk in a beat);
   - its ground;
   - its wall within the 8 round;
   - its light: `Census.Lit` must be false for Dark and true for Lit;
   - its distance from the centre, worked out in `long`;
   - `Clock ≥ After`;
   - its structure: the tile is inside the rectangle of a placement of that kind (`Plan.StructureAt`, §10);
   - fewer than `Cap` roaming creatures of its kind in the world;
   - fewer than `Crowd` creatures of any kind within `CrowdReach` tiles.
5. **No home.** Once a rule has won, a flood is run from the place over tiles feet can enter (`Body.Blocked`
   false), 4-connected, as bodies move: two walls that meet only at their corners do not let it through.
   - It has **not closed** if it passes `HomeMost` tiles, goes more than `HomeReach` tiles across or down from the
     place, or comes to a tile in no chunk (which `Body.Blocked` takes for rock).
   - If it closes, and any tile in it holds a light-giving object, the place is a lit, closed home, and nothing
     comes. A fence is a door that holds.
   - Its buffers are kept (a queue of 2,048 and a grid of stamps 97 tiles square), so it allocates nothing.
   - **The beat ends at its first flood**, whatever it found.
6. **The group.** `n = Luck.Count(Random, GroupLeast, GroupMost)`, which draws only when there is a range. `n` is
   cut to the room left by the rule's `Cap`, by `Most` and by its `Crowd`; the leader passed all three, so at
   least one comes.
   - The leader stands on the place.
   - The others are drawn from the **members' tiles**: those reached from the place by a 4-connected flood over
     tiles feet can enter, within `GroupReach` across and down (the 5 × 5 round it, at most 24 tiles), that each
     pass everything the place passed:
     - steps 2 and 3: in the band, not nearer than `Near` and not farther than `Far`, a chunk in the world,
       ground feet can stand on, no body on it;
     - the rule's conditions of step 4 that belong to a tile: the felt biome at its own chunk, its ground, its
       wall beside, its light, its distance from the centre and its structure.
   - A member's tile is in the place's own room, joined to it by tiles feet can enter, so the place's answer to
     step 5 is its answer too. No member stands through a wall, in a lit home, on a lit tile, on the wrong
     ground, or nearer than the band.
   - Each member's tile is drawn among those left, read in reading order (`Random.Below`, with no draw where one
     is left). If fewer tiles fit than were drawn for, fewer come.
   - Each comes through `Mobs.Spawn` with `Roaming = true`.

The director reads only tiles, bodies, the clock and the player's place. It never reads the window, the camera
or the zoom (guide §8.2's lesson). §4.7 says how the window is held to the band instead.

### 4.3 What the director draws

All its chance comes from `GameSession.Random`: 2 draws a try, 1 a rule whose conditions hold, the group's count
where it has a range, and one for each member where more than one tile is left. How many is a function of the
state alone, which is saved, so save, load and play on equals playing straight through. It keeps no state of its
own: the beat comes from `TickNo`, and every count is worked out afresh. Counters for tests (`Tried`, `Flooded`,
`Came`, `LetGo`) are a session's own, and are not saved.

### 4.4 Roaming creatures

`Mob` gains two fields. Both are written by `ThingsJson` with defaults (`false`, `0`) and mixed by `Hashing.Mob`:
- `Roaming`: the director brought it.
- `FarFor`: ticks it has been far from the player, a whole number, as the codebase counts waits.

### 4.5 Letting roaming creatures go

- **In the world.** Each tick, before the beat, every roaming creature in the world is looked at, stepped or not:
  those in the outer ring (chunks 5 away), which are loaded but not stepped, too. The list is walked from last to
  first, as `Mobs.Step` walks it, so a creature taken out never skips another.
  - One more than `LetGoBeyond` tiles from the player's tile (across or down) adds a tick to `FarFor`. Any other
    has `FarFor` set to 0.
  - At `LetGoAfter` it is let go (`Mobs.LetGo`): taken out, leaving nothing. A dying creature is not let go.
  - Nothing asks whether it is seen. At 48 tiles a creature cannot notice the player (`Notices` is 8), and no
    window shows the world past 28 (§4.7).
- **A chunk put away** (`Keeping.Away`) takes its creatures (`TakeIn`). The roaming ones are let go instead of
  kept, so region files never fill with passing creatures.
- **Generation's creatures** (the chambers' guardians, m13's `C`) and those of `/spawn` are never roaming. They
  are kept with their chunk as decision 0026 says.

Decision 0063 records the change to 0026's "Creatures far away are kept, not let go". That decision itself
foresaw it: "When creatures come from their own ground near the player, those that came so can be let go far
away, as the guide says."

### 4.6 Quiet, for tests

`Spawning.Quiet` is a setting of a run, like `--calm`, and is not saved. When it is set, nothing is tried and
nothing drawn. `Play` sessions (hand-made worlds) are quiet by default, and `Play.Spawning()` turns the director
on (guide §11: "quiet the world (no spawns)").

`NewGame.Start`, `SavedGame` and `Hands` run with the director on. A scripted test that a creature coming would
disturb (a fight film or a frame-by-frame script) calls `Quiet()`. That test's assertions are never loosened to
let a spawn pass. The first area's two minutes of calm draw nothing (§4.2 step 1), so the scripts that play under
two minutes there (the first playable takes about 65 s) are not moved. The builder runs the whole suite at step 7
and lists in `progress.md` every test that was made quiet and every test whose numbers moved, with why.

### 4.7 The band, and what a window shows (the owner's steer of 17 December)

Creatures come **30 to 44 tiles from the player**, across or down, on every window, size and shape. That keeps
play the same on every screen. A window must then never show the world as far as 30 tiles, or a creature could
be seen to appear. Two things hold it, both in the client, which may read the simulation's constants:

1. **A wider or taller window is drawn a step larger rather than showing more.** `Camera.ScaleFor` keeps the
   scale at least `ceil(width / (2 · 16 · Shown))` and `ceil(height / (2 · 16 · Shown))`: with nothing open, no
   window shows more than `Shown` (28) tiles from its middle, across or down. Zoom steps, when they come, never
   take it below that. The interface's scale follows the world's as it does now (`Layout.ScaleFor`).
2. **Past 28 tiles from the player, the world is dark.** With the bag or the crafting window open, the player is
   drawn in the strip left of the inventory (decision 0027), and the far side of the window shows more than the
   middle does. The world is drawn only within `Shown` tiles of where the player is drawn, across and down
   (`WorldRenderer`, given that place by `Playing.Compose`); beyond, `Palette.Void` (what is not seen), fading in
   through `Palette.Gloom` a pixel a step as a top's black does. The two tiles between `Shown` and `Near` cover the
   camera's lag while walking and a figure's height above its feet.

With nothing open, the floor alone holds, and the dark paints nothing.

What that gives (the scale, and the half of the world shown across × down in tiles; "with the bag" is the far
side, worked out from the layout's numbers, about):

| Window | Shape | Scale now → then | Nothing open | With the bag open |
| --- | --- | --- | --- | --- |
| 1024 × 768 | 4:3 | 3 → 3 | 10.7 × 8 | about 19.5: all shown |
| 1280 × 720 | 16:9 | 3 → 3 | 13.3 × 7.5 | about 23.4: all shown |
| 1920 × 1080 | 16:9 | 4 → 4 | 15 × 8.4 | about 26: all shown |
| 2560 × 1080 | 21:9 | 4 → 4 | 20 × 8.4 | about 33: dark past 28 |
| 3440 × 1440 | 21:9 | 6 → 6 | 17.9 × 7.5 | about 30: dark past 28 |
| 3840 × 1080 | 32:9 | 4 → **5** | 30 → 24 × 6.8 | about 39: dark past 28 |
| 5120 × 1440 | 32:9 | 6 → 6 | 26.7 × 7.5 | about 43: dark past 28 |
| 1920 × 620 | a short window, about 3:1 | 2 → **3** | 30 → 20 × 6.5 | about 33: dark past 28 |
| 1080 × 1920 | 9:16 | 3 → 3 | 11.3 × 20 | about 20: all shown |

So 4:3 and 16:9 look exactly as they do today, with windows open or shut. A 32:9 window and a short, wide one are
drawn a step larger. Only with the bag open on a window wider than about 2:1 is any of it dark.

**Recommended: both, with these numbers** (the owner judges). The other ways, and why not:
- *A band beyond the largest view alone* would need the band past 43 tiles on 32:9 with the bag open, and past
  what generation makes (48).
- *A cap alone, with a band nearer the player* (say 24 to 38) would darken part of every 16:9 window whenever the
  bag is open, since that view reaches about 26 tiles. 30 is the nearest band that leaves 16:9 whole.

### 4.8 What changes in m12's Life pass

- The biome life rules go: `BiomeKind.Life`, `LifeRule`, `Living`, `BiomeRule.Life`, their `*.life.*` salts, and
  the rolls in `Life.In`. Ordinary creatures are the director's now. Decision 0049's interim is closed by 0062.
- **`BiomeKind.Native` is in the table**: hollows and mossdeep the mossback (the first area's chambers already
  hold mossbacks), cinderways the cinderback, the bands none. `BiomeRules` resolves `BiomeRule.Native` from it,
  refusing a name not answered, in place of m13's `life[0]`: that one line.
- `Life.In(plan, chunk)` keeps what a place is built to hold: the plan's creatures in its chambers, in its order,
  then the creature of every `C` of every structure placed in the chunk (`Laid.Creatures`), its biome's native.
  Those are guardians, never roaming. If m13's step 7 already puts them at the chunk's making, m14 keeps that; if
  not, m14 adds it here.
- `Parts.Life` (generator 4) stays: the plan's chamber creatures draw from it.
- **Generation version 40**, the first of m14's range of 40–59. Decision 0062 amends 0050's ranges: m12 4–19, m13
  20–39, m14 40–59. Each time m14 takes in a change of m13's generation, the combination is new and m14 takes its
  next number (41, 42, …). `GenTests.PinnedAt` and the `HowToPin` sentence name m14's range.
- **The golden hashes move**, because m12's fix round put what `Life.In` puts into them (`GenTests.LifeHash`). The
  tiles do not move, so the golden text files (`tests/Golden/`) stay. The hashes are pasted again with 40. A world
  begun before is refused (decision 0050).
- `LifeTests` change: a ring chunk is made with no creature but a structure's, and the chambers keep theirs.

## 5. Fresh luck on opening (m14)

The owner's word: luck is not replayed by loading. The stir comes from the operating system, is recorded in the
save and in the log, and an exact mode skips it. The world's layout from the seed is never touched.

- **What is stirred.** Only `GameSession.Random`, the session's chance. Generation draws from the plan's own
  generators and salts (`Parts`), never from it, so no chunk, plot or placement can move.
  - `Sim/Luck.cs`: `uint Stirred(uint state, uint stir) => Hash.Bits((int)state, (int)stir, Luck.StirSalt)`. For a
    given stir it is one to one in the state. `Luck.Count` (§4.2) is here too.
  - `SavedGame.Open(…, uint? stir = null, WorldTables? tables = null)` makes the session with
    `new Mulberry32(stir is { } s ? Luck.Stirred(saved.Random, s) : saved.Random)`. `SavedGame.Begin` and
    `Continue` take the same two, and `Continue` hands them to the `Open` or the `Begin` it calls, the new world
    begun in place of one that could not be read included. `NewGame.Start(seed, keeper, stir, tables)` stirs its
    session's first state the same way, for `Begin`.
  - `tables` is a seam for tests (§12, test 18): a world opened with tables other than the game's is another
    game, and nothing but a test does it. `WorldJson.Read` takes them for the plan it makes.
- **Who stirs: the window.** `App.Open` and `Running` take an entropy function, `Entropy.Fresh` unless a test gives
  its own, as they take `newSeed`. Each opening of a saved world (Continue: `App.Open` → `SavedGame.Continue`) and
  each new world begun from the title (`Running.Begin` → `SavedGame.Begin`) is stirred with:
  - nothing, with `--exact`, for the whole run;
  - `n`, with `--stir n`, for the first opening of the run only: like `--continue`, it is done with once the
    first world is left;
  - else what the entropy function gives.
  - The simulation never reads the operating system, as it never reads the clock.
- **Everything else is exact.** `SavedGame` and `NewGame` take no stir unless given one, so every test that opens
  through them opens as before, and `SavedLoadedAndPlayedOnIsPlayedStraightThrough` holds. `NewGame.Start(seed)` and
  `--seed n` stay exact: tests, screenshots and the art lab need them so.
- **Tests that go through the window and compare a world across an opening** are given `--exact` (their
  `Options`), since the point of each is the world, and fresh luck would rightly make their hashes differ:
  - `SavedWindowTests.TheGameGoesOnWithTheWorldPlayedLast`, `WithoutItsSettingsTheGameGoesOnWithTheWorldSavedLast`
    and `AWorldFileThatCannotBeReadJustNowBeginsNoOtherWorld`;
  - `SavingPicturesTests.TheSamePlaceBeforeClosingAndAfterOpeningAgainIsTheSamePicture` (a hash, then a step and a
    picture, where a mob's wander draws chance);
  - `TitleTests.LeavingForTheTitleSavesTheWorldAndContinueOpensItAsItWasLeft` (its driver's `Options`).
  - Step 10 runs the suite and adds any other it finds, by name, to `progress.md`. A new test proves the window's
    own path stirs, records and says so (test 27a).
- **Recorded, three ways.**
  - **`luck.txt`**, in the world's folder: at every opening and every new world, before the first tick, a line is
    added and flushed (`Storage.Append`): "save S, tick T, stir N, 2026-12-17T07:32:00Z". So a crash in the first
    45 s, the case a replay is most wanted for, still leaves the stir. It is not part of a save: no save reads it,
    and it cannot tear one. If it cannot be written, the console says so and the world opens anyway. A world that
    is not opened (another version's, decision 0050; one held elsewhere) gets nothing written.
  - **`world.json`** gains `"stirs"`: a list of `{"save": the save opened, "tick": the tick it opened at, "stir": n}`,
    the newest 64 kept, read field by field with an empty default. `SavedWorld.Stirs`, carried by `Saving` as it
    carries `begunWith`, and not hashed: the random state it made is.
  - **The console:** `OpenedWorld.Details` says "Luck was stirred with n at tick T (opening save S); `--stir n`
    opens it so again."
  - To play a session again exactly: put the world's folder back as it was saved before that opening, and open it
    with `--continue --stir n`. To play on exactly from the last save: `--exact`.
- **New worlds (recommended; the owner judges).** A new world begun from the title is stirred too, recorded as
  save 0's opening. Two worlds of one seed are then one place with two lucks.
- **Pausing and saving** within a session stir nothing. Only an opening does.

## 6. Time written down (m15)

### 6.1 Timers in chunks

`Worlds/TileTimer.cs`:

```csharp
public readonly record struct TileTimer(byte Index, TileLayer Layer, long Due, uint Lot);
```

It is not called `Timer`: the implicit usings put `System.Threading.Timer` in every file, and any file with
`using Game.Worlds;` would find the name ambiguous.

A chunk keeps its timers: none by default, and at most one for each place and layer. It lists them by `(Due,
Layer, Index)` and knows `NextDue`. A timer is what belongs to a tile, kept with the chunk, as guide §8.3 keeps a
chest's contents by its tile. Only `Growth` changes them, and loading restores them.

What else holds them:
- **`Chunk.Hash`** mixes them after the tiles. A chunk with none hashes as before, so the golden worlds do not
  move. `World.Hash`, `Hashing.Kept` and `Regions.Hash` all cover them through it.
- **`ChunkRecord`** (format 2) writes them after the layers and before what stands in the chunk: a 7-bit count,
  then for each a u8 index, a u8 layer (an index into the region's layer names), an i64 due and a u32 lot.
  - `Pack(Chunk, things)` writes the chunk's timers. `Unpack` restores them, mapping each layer by its name, and
    drops a timer of a layer not known any more. So `Recode` (unpack, then pack with today's names) carries them.
  - `SaveJob.ChunkCopy` copies the timers on the main thread with the tiles.
- Every change to a timer comes with a change to its tile through `SetTile`, so `Regions` already marks the chunk
  changed. A chunk put away writes nothing more than today.

### 6.2 A world of m14 is refused

A record is bytes in `RegionData`, which carries no format, and reaches a new file by two paths in
`Saving.Write`: copied as it is when the region's names are today's, and through `ChunkRecord.Recode` when they
are not. Neither knows a record's format, so a format-1 record would be misread or lost on the first rewrite of
its region (the review's M2).

So **an m15 build refuses an m14 world**, as decision 0050 refuses any world of another version, and the owner
begins a new one (their word: "I'm fine with older worlds no longer working!"):
- `RegionFile.Format` rises to 2, and only 2 is read: format 1 is an earlier version's
  (`AnotherVersionException`, earlier), a later one a later version's, as now.
- `WorldJson.Format` rises to 3: "chunks keep their timers, in region files of format 2". A `world.json` of format
  2 is an earlier version's. It is the first file opening reads, so an m14 world is refused before anything of it
  is read, and left exactly as it is (0050).
- `SavedGame.Sweep` refuses a world with a region file of any format but today's, either way, where today it
  looks only for a later one.
- Generation does not change: `Plan.GenVersion` stays 40.

Then every record a world holds is of format 2, and both paths of `Saving.Write` see only format 2. Both are
tested (test 32a). Decision 0065 says so, and says what a keeping policy after the first release would add: a
format-1 record is a format-2 record with no timers, so reading it as such is a few lines, when worlds must be
kept.

### 6.3 The growth table

`Content/GrowthRule.cs`:

```csharp
public sealed record GrowthRule
{
    public required string Tile { get; init; }      // the timed tile (an object that blocks nothing)
    public required string Becomes { get; init; }   // what it becomes when due (an object that blocks nothing)
    public required double After { get; init; }     // seconds, least
    public required double Within { get; init; }    // seconds, most (≥ After)
    public string[] On { get; init; } = [];         // for what is planted: the grounds it may be planted on
}
```

`Content/Growths.cs` is the game's table, and `WorldTables` gains `Growths`, as it has `Spawns`, so that a test
plays with lines of its own (the owner's numbers):

| Tile | Becomes | After – Within | On (planting) | What it is |
| --- | --- | --- | --- | --- |
| root-stump | roots | 6–12 min | — | roots cut come back |
| stone-chips | loose-stones | 4–8 min | — | loose stones taken come back |
| moss-sprout | moss-clump | 2–3 min | earth-ground, loam | the plant, first stage |
| moss-clump | glowcap | 3–5 min | — | the plant, second stage; a glowcap is ripe |

`Sim/GrowthRules.cs` resolves them once, as the session is made, and refuses, with a sentence:
- a name that is no object tile;
- a `Tile` or a `Becomes` that blocks;
- `Within < After`, `After ≤ 0`, or more than a day of play;
- a tile with two lines;
- a chain that does not end, or is longer than 4 lines.

`PlayTests.EveryNameInTheTablesIsAnswered` reads it.

`TileKind` gains two fields:
- `Leaves`: what an object leaves when taken. Roots leave root-stump, and loose stones leave stone-chips.
- `DropsUpTo`: luck in a yield, at least `DropCount`. Roots give 2–3 wood, and glowcaps 1–2 moss.

### 6.4 The system

`Sim/Growth.cs` listens to `TileChanged`:
- **A change the timer did not make itself.** The place's timer for that layer is dropped. If the new tile has a
  line, a timer is set:
  - `lot = s.Random.NextUInt()`;
  - `due = TickNo + Ticks(rule, lot)`.
  - This covers planting, cutting roots, `/give` and placing, and a test's `SetTile`, through the one door.
- **`Ticks(rule, lot)`** is `AfterTicks + ((ulong)lot · (span + 1) >> 32)`, in whole ticks and integers only.

`Growth.Step()`, in the guide's place after drops:
1. Gather the chunks in the world whose `NextDue ≤ TickNo`, usually none, in order of place `(Cy, Cx)`.
2. In each, fire its due timers in `(Due, Layer, Index)` order. Firing:
   - checks that the tile is still the line's `Tile`, and drops the timer if not;
   - writes `Becomes` through `SetTile`, marked as its own;
   - if `Becomes` has a line, sets the next timer **from the due tick, not from now**:
     `due' = Due + Ticks(rule', lot')`, with `lot' = Hash.Bits((int)lot, 1, Luck.ChainSalt)`. A timer still due
     fires in the same step.
3. A firing draws nothing from the session's chance.

### 6.5 Catching up as a chunk comes back

A chunk comes back through `Keeping.BringBack` alone: walking (`Generation.Step`, at the start of a tick), `/go`
(in `Orders.Step`), waking at the start after dying (the next tick's `Generation.Step`), and opening.

`Keeping.BringBack`, once the chunk and what stood in it are back, asks `Growth.CatchUp(chunk)`, which fires every
timer of it **due before this tick** (`Due < TickNo`), in order, as above. Those are exactly the timers `Growth.Step`
would have fired near the player in earlier ticks. A timer due this very tick is left to this tick's
`Growth.Step`, as it would be near. So a chunk is up to date before anything else in its tick acts in it, and a
swing on the tick of a `/go` or a waking strikes what near play would have struck.

At opening, `BringBack` runs before `GameSession.Resume` sets the tick, so `CatchUp` fires nothing; and a chunk
that was in the world when it was saved had every timer due by then fired already.

The census has counted the chunk (it heard `ChunkAdded`) before `CatchUp` writes a tile, so it follows every
change through `TileChanged` as usual.

### 6.6 Planting, leaving and harvest

- **`Building.CanPlace`.** A tile with a growth line and an `On` list may be put only on one of those grounds.
  `Items.Moss` gains `Places = "moss-sprout"`: moss held is planted with the left button.
- **`Digging.Strike`.** On breaking, it writes the kind's `Leaves` instead of nothing, and bursts
  `Luck.Count(Random, DropCount, DropsUpTo)`.
  - **One helper for luck in a count.** `Luck.Count` draws only when there is a range. A creature's drops
    (`Die.cs`, which today draws even when a kind drops one at most) go through it too, so the idea is written
    once. Tests whose numbers that moves are listed in `progress.md`.
  - A root stump or stone chips (health 1, nothing dropped) is cleared at a stroke, and nothing comes back there.
    That is how a player keeps a floor clear.
- **Every timed tile blocks nothing** (the table refuses one that does). So a timer never traps a body, never
  depends on one, and never closes m13's ways.

### 6.7 Why due ticks and no chunk stamp, and how creatures use it later

The lead's wording was "a chunk keeps when it was last stepped and catches up when it returns". For everything in
scope a due tick per thing does the same, better:
- **Exact.** A tile's kind at any tick is a function of its timer alone. Near or away it is the same tile for
  tile, saved and loaded or not. A stamp's catch-up would replay or estimate, and must be capped.
- **Bounded by what is planted, not by time away.** A chunk catches up at most its timers × 4 firings however long
  it was gone.
- **Nothing written for leaving.** A stamp would mark every chunk changed as it left the player, and hold it in
  memory until the next save. Decision 0026 lets an unchanged chunk go at once, and
  `WalkingFarMakesAndSavesWithoutAHitch` holds that.
- **Nothing to put right on opening.** The growing set, stale stamps and the double catch-up a stamp invites all
  go away.

Creatures, later, use the same idea, a time written down:
- A creature that waits or grows keeps the tick it is due on itself, saved with it as creatures are. A creature
  put away with its chunk comes back and acts on it.
- A nest or an egg is a timed tile whose line `Hatches` a creature, a field `GrowthRule` can gain.
- If a process with no due tick ever needs elapsed time (a herd's numbers), the chunk record has room for a stamp
  then.

None of this is built now.

## 7. Determinism, saving and hashing

| Thing | Deterministic by | Saved | Hashed |
| --- | --- | --- | --- |
| Census, light lists, felt biome | derived from tiles and the chunks loaded; sums in `int`/`long` | no (derived; the loaded list is) | no; kept equals counted afresh |
| `Census.Lit` | the census and `Collision.Clear` over walls | no | no |
| Director's draws | `GameSession.Random` only, a count fixed by the state; none on a beat no line can pass | the random state | yes (`Random.State`) |
| `Mob.Roaming`, `Mob.FarFor` | set by the director and its step | `ThingsJson` (`roaming`, `farFor`, defaults false, 0) | `Hashing.Mob` |
| Roaming creatures let go | in list order, last to first; at `Keeping.Away` by chunk order | — | through the mob list |
| `Spawning.Quiet` | a run's setting | no: set on both sides by tests | no |
| The stir | the operating system, given in by the window | `world.json` `stirs`; `luck.txt` | the state it made is |
| What a window shows | the client alone | no | no |
| Timers (m15) | lots from the session's chance, then `Hash.Bits` | chunk records (format 2) | `Chunk.Hash` |
| Durations | integer arithmetic on the lot | through the due tick | through the due tick |
| Yields | `GameSession.Random`, through `Luck.Count` | — | the random state |

## 8. Costs and their bounds

| Work | When | Bound | Measured by |
| --- | --- | --- | --- |
| Census: a tile changed | each `SetTile` | O(1) | — |
| Census: a chunk comes | each chunk added | 1,024 reads, into kept arrays; at most the 3 × 3 and 2 more a tick while walking (decision 0051) | the walk |
| `Felt.At` | a few a beat, 1 a frame | about 100 reads, no allocation | `InterfaceCostTests` |
| `Census.Lit` | per rule tried, per member's tile | lights in 9 chunks × a line of at most 5 tiles | — |
| A beat | every 20 ticks | 3 tries; at most 1 flood of at most 2,048 tiles; 1 group of at most 8, its members' tiles at most 24; `Plan.StructureAt` allocating nothing | `SpawnCostTests`, counted; the slowest beat printed |
| Letting go | each tick | the roaming creatures in the world, at most `Most` | — |
| Growth: due check (m15) | each tick | chunks in the world, at most 121 comparisons | — |
| Growth: catching up (m15) | a chunk comes back | its timers × 4 firings. A tick's catch-up is the sum over the chunks it brings back: walking, the 3 × 3 and 2 more; a jump or an opening, the 7 × 7 | `GrowthCostTests`, counted, the worst jump timed |

The walk (`WorldWalkTests`) runs with the director on and holds the bounds of decision 0051: a tick's mean under
3 ms, and 99 in 100 under 25 ms. A plot `StructureAt` must plan is counted in `SpawnCostTests` after an opening,
since chunks brought back from region files were never made and their plots may not be planned yet.

## 9. Near and away (m15)

- **Equal, by construction.** A field planted at tick T is, at any later tick, tile for tile and timer for timer
  the same whether its chunk stayed near or was put away. That holds through `KeptAside` and `Regions`, saved and
  loaded or not, and from the first moment of the tick it comes back (§6.5).
- **What is not the same: when it is seen.** Away, the change happens on the tick the chunk comes back, so the
  renderer repaints it then. A field of glowcaps coming back at once can ask for many light stamps in one frame,
  and risk 11 covers it.
- **Growth reads no neighbour, no light and no body.** A timer is time alone, so there is nothing at a border to
  differ. This is why nothing in m15 depends on the order chunks come back in.

## 10. How this fits m12's zones and m13's structures

**m12's zones and map.**
- The map stays where things begin. Generation and the tools that find a biome's ground (`/go`, `/find`, the
  overview, the art lab) read it, and the felt biome falls back to it.
- Everything at run time (spawning, the place's name, the song) reads the felt biome. Decision 0047's last
  paragraph already says so.
- The bands are felt from their own chunk (§3.2), so a gate's passage through the rimstone reads as the rim.

**m13's structures.**
- **Guardians.** A `C` holds its biome's native creature (`BiomeRule.Native`, now from the table) through
  `Life.In`, when the chunk is made. They are never roaming and never let go. They count toward a line's `Crowd`
  and never toward its `Cap` or `Most`.
- **Spawners.** A spawn rule may name a structure kind (`Structure`). The director then spawns it only inside the
  rectangle of a placement of that kind. m14 adds `Plan.StructureAt(x, y)`: the kind of the first placement whose
  rectangle holds the tile, or −1, the plan's own first and then the tile's plot's. It asks what `PlacedIn` asks,
  allocates nothing, and is a pure function of the seed and the place: it plans the plot if it is not planned. A
  warren in cinderways can teem; a test structure from `TestTables` proves it, across a save and an opening with
  the plots forgotten every tick (`Plan.ForgetPlots`).
- **Lit structures.** A shrine lit by its torches gets nothing on its lit tiles. It has doors, so it is no home.
  A dark warren gets its biome's creatures.
- **Felt.** A structure's tiles count to the felt biome like any others.
- **Growth.** Nothing spreads, so no structure is overgrown. Roots and stones taken in a structure leave stumps and
  chips and come back like anywhere (m15). Timed tiles block nothing, so "a way in that can be walked" holds in
  play too.

## 11. Steps

Each is about an hour, and ends green, committed, pushed and logged.

### m14-living

1. **The census and the simulation's light.**
   - `Census` (kept arrays, 1,024 reads a chunk), `Census.Lights`, `LightKind.LitShare`; `GameSession` makes the
     census first.
   - Tests 1 and 2.
2. **Felt biomes.**
   - `FeltRule`, `FeltOver`, `BiomeKind.Felt`/`Native`/`Song`, and `Gen/Feeling.cs` resolved by `BiomeRules`;
     `GameSession.Tables` and `Rules`.
   - `Felt`; the table's five lines; `/felt`.
   - Tests 3–6, 4a, 4b and 29. The felt numbers pinned by 4b's print. Generation unchanged.
3. **The spawn table.**
   - `SpawnRule`, `SpawnLight`, `Spawns` (three lines), `WorldTables.Spawns`, `SpawnRules` with its refusals.
   - Names answered. Tests 7 and 8.
4. **The director: the beat and the place.**
   - `Spawning`: the beat, the skip when nothing can pass, the tries in the band, the place's checks, the rules'
     conditions and the roll (`Plan.StructureAt`), caps over roaming creatures in the world, the crowd, a single
     creature placed; `Mob.Roaming`, `Quiet`, `Luck.Count`, its place in `Step`.
   - On hand-made worlds with test tables: tests 9, 10, 12, 15, 15a and 16.
5. **The director: homes and groups.**
   - The home flood (4-connected, `HomeMost` 2,048, `HomeReach` 48, a tile in no chunk does not close it, kept
     buffers, the beat ends at it); groups whose members pass every check the leader passes.
   - Tests 9a, 11, 11a, 13 and 13a, with groups of five where the test says so.
6. **Roaming creatures let go.**
   - `Mob.FarFor` in ticks, `Mobs.LetGo`, the walk over every roaming creature in the world; `Keeping.Away` lets
     roaming creatures go; `ThingsJson`, `Hashing`.
   - Test 14.
7. **m12's life rules retired, and the suite with the director on.**
   - `BiomeKind.Life` and its kin go; `Native` from the table; `Life.In` narrowed (and `C`'s guardians, if m13 has
     not put them). **Version 40**, the golden hashes pasted again, `GenTests.PinnedAt` and `HowToPin`.
   - `NewGame.Start` and `SavedGame.Begin`/`Open`/`Continue` take `tables`; `WorldJson.Read` takes them.
   - `Quiet()` where a script needs it; the whole suite run; moved and quieted tests listed in `progress.md`.
   - Tests 17, 18 and 18a.
8. **The bounds and the walk.**
   - Counters; `WorldWalkTests` with the director and the game's tables (every creature brought within the band;
     the decision 0051 bounds; spawns by felt biome a minute printed for the owner); `SpawnCostTests`.
   - Tests 19 and 20.
9. **What a window shows, and how a felt biome shows.**
   - `Camera.ScaleFor`'s floor; the dark past `Shown`; `ViewTests` and the views sheet.
   - `PlaceName` with its hold and fade, and `Layout`'s rectangle; `CoverTests` and `InterfaceCostTests` include
     it. `Soundscape` plays the felt biome's song, if m11 is in the base (risk 9).
   - Tests 21–23, 23a and 23b.
10. **Fresh luck.**
    - `Entropy`, `Luck.Stirred`; `SavedGame.Open`/`Begin`/`Continue` and `NewGame.Start` with a stir;
      `world.json`'s `stirs`; `Storage.Append` and `luck.txt`; the console line; `Options` (`--exact`,
      `--stir n`); `App` and `Running` with an entropy function, `Running.Begin` passing the stir.
    - The window's tests given `--exact` (§5), and any other the suite finds.
    - Tests 24–28 and 27a.
11. **The film and the docs.**
    - A GPU film of creatures arriving from past what the window shows in mossdeep (`/go mossdeep`, director on,
      frames to `build/shots/living/` and `docs/shots/living/`), and the views sheet.
    - Decisions 0060–0064.
    - CLAUDE.md lines: the census and the felt biome; the director, its band and `Quiet`; what a window shows;
      roaming creatures let go; luck stirred on opening, `luck.txt` and `--exact`; version 40 and m14's range.
    - `structure.md` patterns: "A place is felt from its counted tiles"; "Creatures come from rules, by a director
      that draws from the session's chance, in a band of distance"; "No window shows as far as the band"; "Luck is
      stirred on opening, never in a tick".
    - Roadmap, CHANGELOG, README, `owner.md` (with the walk's printed rates).

### m15-growing

1. **Timers in chunks, and m14's worlds refused.**
   - `TileTimer`, chunk timers, `Chunk.Hash`; `ChunkRecord` (`Pack`, `Unpack` and so `Recode` carry timers);
     `RegionFile` format 2 reading 2 only; `WorldJson` format 3; `SavedGame.Sweep` either way; `SaveJob`.
     `RegionData` and `Saving.Write` keep their shape and are tested through both paths.
   - Tests 31, 32, 32a and 33. The goldens do not move.
2. **The growth system.**
   - `GrowthRule`, `Growths`, `WorldTables.Growths`, `GrowthRules` with its refusals; `Growth` (listening, lots,
     firing in order, chains from the due tick); its place in `Step`; `Keeping.BringBack` catching a chunk up.
   - On hand-made worlds with a test table: tests 34–38, 38a and 38b.
3. **What a place gives back.**
   - `TileKind.Leaves` and `DropsUpTo`; root-stump and stone-chips with first looks; `Digging`; `Luck.Count` for
     tiles and creatures' drops; their lines. Moved tests listed.
   - Tests 39 and 40; the first loop's 600 seeds still hold (test 45).
4. **The plant.**
   - moss-sprout and moss-clump; `Items.Moss.Places`; `Building`'s grounds; glowcap yields 1–2 moss.
   - Tests 41–44.
5. **Art, film and docs.**
   - Art lab round (the four objects, shown and not scored); a GPU film of a field over `/time pass 10m`.
   - Decisions 0065–0067.
   - CLAUDE.md: timers and the due tick; catching up as a chunk comes back; what is left behind; planting;
     `world.json` format 3 and m14's worlds refused. `structure.md`: "A time written down, fired when due, near or
     as it comes back".
   - Roadmap, CHANGELOG, README, `owner.md`. The pull request's "how to try it" says to begin a new world.

## 12. Tests

Each is named for what is true. Numbers are the first plan's, so that the review's references still hold; a test
added since has a letter.

**m14**

1. `CensusTests.WhatIsCountedAsTilesChangeIsWhatACountAfreshFinds`:
   - 2,000 random `SetTile`s across nine chunks, and chunks put away and brought back;
   - after each hundred, every count and light list equals a census made fresh from the world.
2. `CensusTests.APlaceIsLitOnlyByALightItCanSee`:
   - a torch at 4 tiles lights, and at 5 does not;
   - a wall between leaves the place dark;
   - a glowcap lights within 2.7 tiles;
   - the player's carried light lights nothing.
3. `FeltTests.EachBiomeIsFeltAtItsMiddle`: for seeds 1, 42 and 7, the felt biome at each standable biome's
   `MiddleOf` is that biome. (This would still pass if `Felt.At` always fell back to the map: tests 4 and 5 are
   what fail then.)
4. `FeltTests.ABandIsFeltFromItsOwnChunk`: for seeds 1, 42 and 7:
   - every chunk at least half of whose cells are rimstone wall, counted afresh, is felt as rimstone, and of
     deeprock as the great wall, whatever lies round it;
   - at 120 bearings round r = 106, every place whose chunk is so is felt as rimstone; how many are is printed.
4a. `FeltTests.WhereNothingIsFeltTheMapDecides`: with test tables, a biome with no felt line is answered by the
    map wherever nothing else is felt; a hand-made world with no plan and no felt tiles gives −1.
4b. `FeltTests.TheFeltMapOfThreeSeeds`: the review's probe kept as a test. It prints, for seeds 1, 42 and 7 and
    every chunk within 23 of the centre, how the chunks of each map biome are felt, and holds that more than half
    of each standable biome's chunks are felt as itself.
5. `FeltTests.APlaceBuiltOverIsFeltAsWhatItHoldsNow`:
   - in the first area, mossrock and loam set by `SetTile` until the score passes 480 make mossdeep felt (rank 2
     over hollows);
   - dug away, it is hollows again.
6. `FeltTests.RankThenStrengthThenTableOrderDecide`: test tables with ties, and an `Own` rule beside `Round` ones.
7. `SpawnTableTests.EveryNameInTheSpawnTableIsAnswered` (also in `PlayTests.EveryNameInTheTablesIsAnswered`).
8. `SpawnTableTests.ASpawnTableThatWillNotDoIsRefusedWithASentence`: each refusal of §4.1.
9. `SpawningTests.CreaturesComeOnlyWhereARuleSays`: test tables with two felt biomes and groups of 1 to 5. Over
   20,000 ticks every creature brought, leaders and members, stands on its rule's ground, in its felt biome, on a
   dark tile.
9a. `SpawningTests.EveryCreatureOfAGroupPassesWhatItsLeaderPasses`: a lit room with walls one tile thick in a dark
    cave, a line with groups of exactly five, a roll of 1 and no wait; the player stood so that the room's outer
    wall lies at `Near`. Over 20,000 ticks: no creature in the room, none on a lit tile, none nearer than `Near`,
    and each member joined to its leader by open tiles within 2.
10. `SpawningTests.CreaturesComeOnlyInTheBand`: with groups of five, every creature brought lies at least `Near`
    and at most `Far` tiles from the player's tile, across or down, on the tick it came.
11. `SpawningTests.NothingComesOnALitTileOrInAHome`, with groups of five:
    - a closed room lit by a torch in a dark cave gets none;
    - the same room with a door dug gets them only on its dark tiles;
    - a room closed by a fence is still a home.
11a. `SpawningTests.AGreatHallIsAHomeAndAGapAtACornerIsNot`: a lit room of 20 × 20 inside (400 tiles) gets none;
     walls that meet only at a corner keep a flood in; a flood that reaches a tile in no chunk has not closed.
12. `SpawningTests.CapsAndCrowdsHold`: never more than `Cap` roaming of a kind or `Most` roaming in the world,
    stepped or not, nor `Crowd` within `CrowdReach` of a new one; guardians count to the crowd and not to the cap; a
    group is cut to the room left.
13. `SpawningTests.GroupsComeTogetherAndTimeAndDistanceAreKept`:
    - groups within `GroupReach`;
    - none before `After`;
    - none nearer the centre than `Beyond`.
13a. `SpawningTests.AStructuresLineHoldsAcrossASaveAndAnOpening`: a test structure in every plot of a test biome
     and a line that names it; creatures come only inside its rectangles; saved, opened and played on equals
     straight through, with the plots forgotten every tick.
14. `SpawningTests.ARoamingCreatureFarAwayIsLetGo`:
    - let go after 1,200 ticks past 48 tiles;
    - kept while within 48;
    - one in the outer ring, loaded and not stepped, is let go after 1,200 ticks too;
    - let go when its chunk is put away;
    - a guardian and a `/spawn`ed creature never are.
15. `SpawningTests.AQuietWorldSpawnsNothingAndDrawsNoChance`: the random state does not move over 1,000 ticks.
15a. `SpawningTests.ABeatNoLineCanPassDrawsNothing`: in the first area before 120 s, and with every line's cap
     full, the random state does not move over the beats, with the director on.
16. `SpawningTests.WhileTimePassesNothingComes`: a line with a roll of 1 and no wait, which brings a creature within
    a beat when time is not passing, brings none while it is.
17. `LifeTests.GenerationPutsOnlyWhatAPlaceIsBuiltToHold`:
    - ring chunks are made with no creature but a structure's;
    - the chambers' creatures stay, in the plan's order;
    - a `C` holds its biome's native creature;
    - a chunk brought back gets none.
18. `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough`, with the director on and a test table
    (`WorldTables.Game with { Spawns = [a mossback anywhere, a roll of 1, no wait, a cap of 2, groups of 1 to 2] }`)
    on both sides, through `NewGame.Start` and `SavedGame.Begin`/`Open` with `tables`: the same five moments, plus
    at least one creature brought and one let go on the way (at `GoFar`, by its chunk put away).
18a. `SpawningTests.TheGamesLinesBringTheirCreaturesWhereTheySay`: the game's lines with their rolls set to 1 and no
     wait, on seed 1: after `/go mossdeep`, a mossback on loam or earth where mossdeep is felt; after
     `/go cinderways`, a cinderback on ash or stone; in the first area, a mossback beyond 24 tiles of the centre and
     none in the start room. What the lines say is tested, not how often.
19. `WorldWalkTests.WalkingThroughEveryBiomeAndBackSavesAndComesBackAsItWas`, with the director on and the game's
    tables:
    - every creature brought lies within the band;
    - decision 0051's bounds;
    - spawns a minute by felt biome are printed for the owner, and nothing is asserted of them.
20. `SpawnCostTests.ABeatTriesAtMostThreePlacesAndFloodsAtMostOnce`: counted; the slowest beat printed; beats just
    after an opening, with plots not yet planned, counted too; `Plan.StructureAt` allocates nothing.
21. `PlaceNameTests.TheNameOfAFeltBiomeShowsWhenThePlayerComesIntoIt`:
    - after `/go mossdeep`, "Mossdeep" shows after 1 s and is gone by 4.5 s;
    - walking along a chunk's edge it does not flicker.
22. `InterfaceCostTests`: the name, and `Felt.At` a frame, allocate nothing. `CoverTests`: it covers no player.
23. `SoundscapeTests.TheSongIsTheFeltBiomes`: test tables give a biome the title's song; standing in it asks for
    it.
23a. `ViewTests.NoWindowShowsTheWorldAsFarAsTheBand`: windows of 1024 × 768 and 1600 × 1200 (4:3), 1280 × 720,
     1920 × 1080 and 3840 × 2160 (16:9), 2560 × 1080 and 3440 × 1440 (21:9), 3840 × 1080 and 5120 × 1440 (32:9),
     640 × 360 (the least), 1920 × 620 and 1080 × 1920; each with nothing open, the bag, the bag and the crafting
     window, the chat, and paused:
     - no pixel of the world is drawn more than `Shown` tiles from the player, across or down;
     - with nothing open, the dark paints nothing;
     - at 4:3 and 16:9 the scale is what it is today;
     - at 3840 × 1080 the scale is 5.
23b. `ViewFilmTests.TheViewAtEveryShape` (GPU): the window at 4:3, 16:9, 21:9 and 32:9, with nothing open and with
     the bag open, standing in mossdeep, saved as a sheet to `build/shots/living/views/` and looked at.
24. `LuckTests.OpeningASaveStirsFreshLuckAndNotTheWorld`:
    - one save opened with stirs 1 and 2 has two random states;
    - its world hash, plan and every chunk made afterwards (against `ChunkGen.Make`) are the same.
25. `LuckTests.TheStirIsKeptInTheSaveAndTheLog`: `luck.txt` holds the line before the first tick; the next save's
    `stirs` holds `{save, tick, stir}`; `Details` says it; a world refused as another version's gets no `luck.txt`.
26. `LuckTests.AGivenStirPlaysTheSameTwice`: two openings with `--stir 7` and one script end with one hash.
27. `LuckTests.AnExactOpeningStirsNothing`: the random state is as saved.
27a. `LuckTests.TheWindowStirsEachOpeningAndSaysSo`: `App.Open` twice on one save, through the window's own path
     with no `--exact` and an entropy function that gives 11 and then 12, gives two random states, each other than
     the saved one, each in `luck.txt`, the next save's `stirs` and `Details`; a new world from the title through
     `Running` is stirred with 13; `--exact` stirs none; `--stir 7` stirs the first opening of a run only.
28. `OptionsTests`: `--exact` and `--stir n` are read, and refused with a sentence beside `--seed`, together, or
    with a stir that is not a whole number from 0 to 4,294,967,295.
29. `CommandTests.FeltSaysWhatIsFeltHereAndDrawsNoChance`.
30. `SpawnFilmTests.CreaturesArriveFromPastWhatTheWindowShows` (GPU): the frames are saved and looked at.

**m15**

31. `TimerTests.ATimerComesBackFromItsRegionFile`: timers round-trip through `ChunkRecord`, `Regions` and
    `KeptAside`.
32. `VersionTests.AWorldOfMilestone14IsRefusedAndLeftAsItIs`: a world of `world.json` format 2 with region files
    of format 1, opened through the title, is said to be an earlier version's; its files are byte for byte as they
    were and its lock is let go of. A format-3 world with a format-1 region file is refused the same way.
32a. `TimerTests.ARegionRewrittenKeepsEveryOtherChunkWithItsTimers`: a region of five chunks, three with timers;
     one is changed, the world saved and opened again, and the other four come back tile for tile and timer for
     timer. Once with today's names (the records copied) and once from a file written with older names (the
     records recoded).
33. `GenTests.TheGoldenWorldsHaveTheHashesTheyWerePinnedAt`, unchanged: a chunk with no timers hashes as before.
34. `GrowthTests.AThingChangesOnTheTickItIsDueAndNotBefore`.
35. `GrowthTests.ALongOverdueChainFiresInOrderInOneStep`: the chain's dues come from the due ticks, not from now.
36. `GrowthTests.ATimerGoesWhenItsTileIsChangedByAnythingElse`: dug, built over, or `SetTile`; a replant gets a
    new lot.
37. `GrowthTests.CatchingUpIsBoundedByWhatIsPlanted`: firings on return ≤ timers × chain, counted.
38. `GrowthTests.AGrowthTableThatWillNotDoIsRefusedWithASentence`: test tables, each refusal of §6.3.
38a. `GrowthTests.AChunkComingBackIsUpToDateBeforeAnythingActsInIt`: a stump due three minutes ago in a chunk put
     away; a `/go` there and a strike on that very tick strikes roots, as near play does; and so does a waking in
     the start room after dying, with a swing held.
38b. `GrowthCostTests.AJumpIntoGrownLandIsBounded`: a `/go` into 49 chunks each holding a field of timers; the
     firings are counted against timers × 4, and the tick's time is printed and held under a bound set at three
     times what it measures.
39. `GivenBackTests.CutRootsLeaveAStumpThatGrowsBackInItsTime`:
    - roots come back between 6 and 12 min;
    - a stump struck is gone for good;
    - roots give 2 or 3 wood.
40. `GivenBackTests.LooseStonesComeBackWhereTheyWereTaken`.
41. `PlantTests.MossPlantedOnSoftGroundGrowsIntoAGlowcap`:
    - a glowcap between 5 and 8 min;
    - moss is refused on stone and rimstone;
    - a glowcap gives 1 or 2 moss.
42. `GrowthTests.AFieldFarAwayHasGrownAsIfItHadBeenNear`:
    - seed 1: six moss planted and two roots cut at the same ticks in two sessions;
    - one stands near through `/time pass`, and one goes 8 chunks east, waits as long and comes back, once with a
      save and an opening in between;
    - the field's chunk is the same, tiles and timers, at three moments.
43. `PlantTests.AGardenOfGlowcapsIsFeltAsMossdeep`: 60 grown in the first area.
44. `SavingTests`' script plants moss and cuts roots, with a test growth table whose lines take a few seconds
    (`WorldTables.Game with { Growths = … }`), on both sides: straight through equals saved, loaded and played on,
    with at least one timer fired after a load and one chunk caught up as it comes back.
45. `GenTests.EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick`, unchanged (600 seeds).
46. `ArtTests.EveryKindOfTileHasItsLook`, the art lab's rules for the four objects, and `GrowthFilmTests` (GPU,
    looked at).

## 13. Decision records

| No. | Title | What it decides | Milestone |
| --- | --- | --- | --- |
| 0060 | The biome felt at a place | the census, kept through the one door and equal to counted afresh; felt rules in the biome table; the 3 × 3 window, and a band's own chunk ranked first; rank, strength, table order; the map as fallback; a function of the tiles and of the chunks loaded; the name with a hold, and the song by felt biome; `/felt` | m14 |
| 0061 | The simulation's light is a yes or no | `Census.Lit`: a light within 0.6 of its reach with a clear line; the carried light does not count; the client's light field never read; no lit reach of a chunk; `LightKind`'s sentence changed | m14 |
| 0062 | Creatures come from rules: the spawn director | the table; the beat, tries and the band of 30 to 44 tiles across or down (the simulation never asks the window); conditions and the first rule whose roll passes; cap and `Most` over roaming creatures, the crowd over all; no draw on a beat no line can pass; lit closed homes (4-connected, 2,048 tiles); groups whose every member passes what its leader passes; nothing while time passes; `Quiet`; what a window shows (a scale floor, and dark past 28 tiles; changes 0027's scale on windows wider or taller than the band allows); m12's life rules retired (closes 0049's interim); `Native` in the table; `Life.In` keeps what a place is built to hold; version 40, m14's range of 40–59 (amends 0050's) | m14 |
| 0063 | Roaming creatures are let go | `Roaming` and `FarFor` (ticks), saved and hashed; every roaming creature in the world let go after 20 s past 48 tiles, and when its chunk is put away; guardians kept (changes 0026 for roaming creatures, as 0026 foresaw) | m14 |
| 0064 | Fresh luck on opening | a stir from the operating system into the session's chance only; recorded in `luck.txt` before the first tick, in `world.json` and in the console; `--exact`, `--stir n`; `SavedGame` and `NewGame` exact unless given a stir; the window's entropy function; new worlds stirred too (the owner judges) | m14 |
| 0065 | A time written down | timers in chunks with due ticks and lots; chains from the due tick; fired near on the tick, and caught up as a chunk comes back, before anything acts in it; exact near or away; no chunk stamp, and why; region format 2 and `world.json` format 3, worlds of m14 refused (under 0050), and what keeping them would take; the seam for creatures | m15 |
| 0066 | What a place gives back | `TileKind.Leaves`; root stumps and stone chips; random times within a line's range; cleared at a stroke | m15 |
| 0067 | The plant, and luck in yields | moss planted on earth or loam, through a sprout and a clump to a glowcap; `On` grounds; `DropsUpTo`; one helper for luck in a count (`Luck.Count`), creatures' drops too | m15 |

## 14. Risks

1. **Scripted tests disturbed by spawns.**
   - `Play` is quiet by default; `Hands` scripts that need it call `Quiet()`. A beat no line can pass draws
     nothing, so scripts in the first area's first two minutes are untouched.
   - The builder runs the whole suite at step 7 and lists each test made quiet, and each whose numbers moved, in
     `progress.md`. Assertions are never loosened.
2. **The band may feel far.** Creatures come 30 tiles off at the nearest, about twice the half of a 16:9 window,
   and meet the player by wandering into them. The band is the nearest that leaves 16:9 whole with the bag open
   (§4.7). The owner judges it from the film and the walk's rates.
3. **The dark at the side.** With the bag open on a window wider than about 2:1, part of the window past 28 tiles
   is dark. On 32:9, and on a short, wide window, the picture is a step larger. Both are the owner's to judge from
   the views sheet.
4. **A felt border is a chunk's edge.** The name's 1 s hold keeps it from flickering. Along the first area's edge,
   a chunk mostly of band rock is felt as rimstone, so the name may change now and then there, and its few open
   tiles get no hollows spawns. Accepted.
5. **Decision 0026 changes for roaming creatures.** Only those the director brought; guardians and `/spawn` keep
   0026's rule. Test 14 holds each kind.
6. **A bug report needs the stir.** Every opening's stir is in `luck.txt` before the first tick, in `world.json`
   (newest 64) and in the console. A replay of an older session needs the folder as it was before that opening;
   a replay from the last save needs `--exact`. Neither is automatic.
7. **m13 is still being built** (step 4 at version 23; the gates and what a `C` holds to come).
   - `C` reads `BiomeRule.Native`, and a structure line reads the placements. m14 changes `Native`'s one line and
     adds `Plan.StructureAt` beside `PlacedIn`. If m13's shapes differ, step 2, 4 or 7 adapts.
   - Each m13 change to generation taken into m14 takes m14's next version number.
   - If m13 has not merged, m14 still branches from it (CLAUDE.md).
8. **The rates are guesses.** The review measured one spawn every 76–127 s in the first area, about 30 s in
   mossdeep and 21–24 s in cinderways, with the first plan's box. The band changes them; the walk prints them
   again for `owner.md`.
   - Too few: a dark cave feels empty. Too many: the first area is unkind to a new player.
   - `/felt` and `owner.md` give the owner what is needed to judge.
9. **m11's sound is not in m13's line.** m11 waits as pull request 14; m12 and m13 do not hold `Game.Client/Audio`.
   If it is not in m14's base by step 9, `BiomeKind.Song` is still added, and `Soundscape` takes it when m11 comes
   in; test 23 comes with it.
10. **Generation version 40** refuses every world begun before m14 (decision 0050), and m15 refuses m14's. The pull
    requests' "how to try it" say to begin a new world.
11. **m15: light stamps in a burst.** A field of glowcaps coming back at once asks for many light stamps in one
    frame. If the film shows more than decision 0051's 12, the renderer takes still stamps a few a frame, nearest
    first. That is a client change, and nothing in the simulation.
12. **m15: lots drawn in a `TileChanged` handler, and `Luck.Count`.** Cutting roots now draws from the session's
    chance, and a creature that drops one at most no longer does, so scripted numbers move (both sides alike).
    Tests that pinned a random-dependent number say so and are pinned again with a note.

## 15. What the owner judges

- **Creatures:**
  - which creature in which felt biome, and how often (one in N), how many at most (cap), in what groups;
  - the two minutes of calm and the 24 tiles round the start;
  - **the band: creatures come 30 to 44 tiles from the player**, across or down, on every window;
  - how soon one far away is let go (48 tiles, 20 s).
- **What a window shows** (`docs/shots/living/views/`):
  - no window shows the world past 28 tiles from the player;
  - a 32:9 window is drawn a step larger (3840 × 1080: about 48 × 13½ tiles, where today it shows 60 × 17), and so
    is a short, wide one; 4:3, 16:9 and 21:9 are as today;
  - with the bag open on a window wider than about 2:1, the world past 28 tiles is dark;
  - the other ways (§4.7): a band farther out, or a nearer band with part of 16:9 dark whenever the bag is open.
- **How a felt biome shows:**
  - its name at the top for 3 s after 1 s in it, or not at all;
  - "Rimstone" in a gate's passage, and "The Great Wall" at its face where the chunk is mostly deeprock;
  - a song for each biome (only the cave's exists, so nothing changes yet);
  - whether a felt biome should tint the light or bring an ambience. Neither is built.
- **How much makes a place feel like a biome:** the weights and thresholds, for example "sixty glowcaps make
  mossdeep", in `Biomes.cs`. `/felt` shows the scores.
- **Fresh luck.**
  - Done, at the owner's word: a reload stirs fresh luck from the operating system.
  - Recommended too: a new world begun from the title is stirred, so one seed is one place with many lucks.
  - `--seed` stays exact.
- **m15, the plant:** moss planted on earth or loam, a sprout for 2–3 min, a clump for 3–5, then a glowcap that
  lights and gives 1–2 moss. Its names (moss sprout, moss clump) and looks, and whether a "root cutting" would
  suit better.
- **m15, what a place gives back:**
  - roots in 6–12 min, loose stones in 4–8;
  - stumps and chips shown on the floor, and cleared at a stroke;
  - roots giving 2–3 wood.
- **m15, a new world again:** an m14 world does not open in m15's build.
- **Later, the owner's to ask for:** creatures that grow, breed or wait, by the same time written down (§6.7); and
  spread, if it is wanted one day.

## Changes after review

Each finding of `review-plan.md` by its id, then the owner's steer, then what the revision found besides.

**M1, a group's other members skip every rule but "open".** Fixed (§4.2 step 6). A member's tile must be reached
from the place over 4-connected tiles feet can enter within `GroupReach`, so it is in the place's room and shares
its home answer. It must pass the band and the place's checks, and each of the rule's conditions that belong to a
tile: felt biome at its own chunk, ground, wall beside, light, distance from the centre, structure. The group is
cut to the room the cap, `Most` and the crowd leave. Tests 9, 10 and 11 run groups of five, and 9a puts a lit room
with walls one tile thick at the band's inner edge.

**M2, region format 2 meets format-1 records.** Decided: m15 refuses m14 worlds (§6.2). `RegionFile.Format` 2
reads only 2; `WorldJson.Format` rises to 3, so an m14 world is refused at the first file read and left exactly as
it is, as 0050 refuses any world of another version and as the owner accepted. `SavedGame.Sweep` refuses a region
file of another format either way. Generation is not touched: the version stays 40 rather than being raised for a
change that is not generation's. So both rewrite paths see only format 2. `ChunkRecord.Pack`/`Unpack` carry the
timers, so `Recode` does. Test 32 refuses an m14 world untouched; test 32a rewrites a region of five chunks
through the copy path and the recode path and finds every other chunk tile for tile and timer for timer.
`RegionData`, `Saving.Write` and `Recode` are named in m15 step 1.

**S1, the bands are never felt; test 4 cannot pass.** Fixed (§3.2, §3.3). Every biome has a felt line. The bands
read their own chunk (`FeltOver.Own`: at least half its cells of the band's rock) at rank 3, above every other,
so a band's own chunks are felt as the band by a rule, not by accident; neither counts `rimstone-ground`, which
both stand on. Test 4 now tests that rule against chunks counted afresh, 4a tests the fallback with a biome that
has no felt line, and 4b keeps the review's probe as a test that prints the felt map of three seeds and pins the
numbers. §3.2 says what the owner sees in the band and at the great wall's face.

**S2, the window's default stir breaks three tests; nothing tests that the window stirs.** Fixed (§5). The tests
that compare a world across an opening through the window are named and given `--exact`:
`SavedWindowTests.TheGameGoesOnWithTheWorldPlayedLast`, `WithoutItsSettingsTheGameGoesOnWithTheWorldSavedLast`
and `AWorldFileThatCannotBeReadJustNowBeginsNoOtherWorld` (each compares a hash across a reopening; the review
named the first), `SavingPicturesTests.TheSamePlaceBeforeClosingAndAfterOpeningAgainIsTheSamePicture` and
`TitleTests.LeavingForTheTitleSavesTheWorldAndContinueOpensItAsItWasLeft`; step 10 lists any other. `App.Open` and
`Running` take an entropy function as they take `newSeed`, and test 27a proves the window's own path stirs each
opening, records it in all three places and says so. `Running.Begin` is named beside `App` as a place the stir is
passed.

**S3, the saving test cannot see a spawn or a let-go with the game's table.** Fixed (§5, §12). `NewGame.Start`,
`SavedGame.Begin`/`Open`/`Continue` and `WorldJson.Read` take `tables`, a seam for tests. Test 18 runs on a test
table (a roll of 1, no wait, a cap of 2) and sees a creature brought and one let go when `GoFar` puts its chunk
away. Test 44 (m15) runs a growth table of seconds. The walk keeps the game's tables and asserts only the band and
the cost bounds, printing rates for the owner. Test 18a holds the game's own lines' conditions with their rolls set
to 1, so that what the lines say is tested without hanging on how often.

**S4, the view box is not the view on wide windows or with the bag open.** Answered by the owner's steer (§4.7):
there is no view box. Creatures come in a band of tiles from the player, the same for every window. The client
holds every window to it: a scale floor for the window's middle, and the dark past 28 tiles for the far side when
the bag pushes the player left. A floor alone, as the review suggested, could not cover the bag without making the
scale change as the bag opens. The review was right that the bag widens the view: at 1920 × 1080 with the bag open
it already reaches about 26 tiles, which is what sets the band at 30. Test 23a holds it over 4:3, 16:9, 21:9 and
32:9, the least window, a short one and a tall one, with each window open; 23b is the owner's sheet.

**S5, roaming creatures in the outer ring are neither counted nor let go.** Fixed (§4.2, §4.5). `Most` and `Cap`
count every roaming creature in the world; `FarFor` and the let-go walk cover every roaming creature in the world,
stepped or not. Test 14 lets one go from the outer ring.

**S6, a home of more than 300 tiles is not a home.** Fixed, with a larger bound than suggested (§4.2 step 5):
`HomeMost` 2,048, within `HomeReach` 48, 4-connected, a tile in no chunk counted as open, the buffers kept. The
flood runs at most once a beat and only after a rule has won, so its cost is small; 2,048 holds a hall of 45 × 45.
A larger bound also takes a sealed natural pocket with a glowcap or a chamber's torch for a home. That is harmless,
since no one can reach such a pocket without digging into it, which opens it. Test 11a has a lit room of 400 tiles
and walls that meet at a corner. Flooding from each placed light instead was not chosen: it needs a cache kept up
to date, where this needs none.

**S7 (now a nit), `Plan.PlacedIn`.** Taken (§4.2, §10). "Inside a placement" is its rectangle. m14 adds
`Plan.StructureAt`, which asks what `PlacedIn` asks, allocates nothing, and plans a plot if needed. Beats after an
opening, when plots may not be planned, are counted in test 20. Test 13a keeps a structure line across a save and
an opening, with `ForgetPlots` every tick.

**S8, the director draws chance every beat even when no rule could pass.** Fixed (§4.2 step 1, §4.6). A beat draws
nothing when no line can pass on the state alone: every line's `After` not yet come, or its cap full, as well as
`Most` reached. Test 15a holds it. The builder lists every test whose numbers moved. **Not taken:** a generator of
the director's own. The guide's §8.2 says chance comes from the one `Random` the session is given, and it is
unmarked, so it is built as written while it can work, and it can. A creature brought moves other systems' chance
anyway once it wanders, so a generator of its own would save little.

**S9 (m15), a chunk brought back is stale during its return tick.** Fixed (§6.5). `Keeping.BringBack`, the one way
a chunk comes back, catches it up at once: it fires every timer due before this tick, which near play would have
fired already. A timer due this tick fires in this tick's `Growth.Step`, as it would near. `Growth.Step` stays where
the guide orders growth. Test 38a strikes on the tick of a `/go`, and on waking with a swing held.

**S10 (m15), the growth table is checked as a static.** Fixed (§6.3). `Growths` is in `WorldTables`, and a
per-session `GrowthRules` resolves and refuses it with a sentence. `PlayTests.EveryNameInTheTablesIsAnswered`
reads it. Test 38 refuses test tables.

**S11, the stir is kept only by the next save.** Fixed (§5). `luck.txt` in the world's folder gets a line, flushed,
at every opening and new world before the first tick. It is not part of a save, and a refused world gets none.
Beginning a save at once was not chosen: it would write a whole save at every opening and still keep only the
newest 64.

**N1.** Taken (§4.1): `Cap` and `Most` count roaming creatures only; `Crowd` counts all. Test 12.

**N2.** Taken (§3.1): 1,024 reads a chunk, and a leaving chunk's arrays kept for the next.

**N3.** Taken (§3.3): the felt biome is a function of the tiles and of which chunks are loaded; 0060 says so.

**N4.** Taken (§8, test 38b): a tick's catch-up is the sum over the chunks it brings back, and the worst jump is
counted and timed.

**N5.** Taken: the growth table refuses a `Tile` that blocks (§6.3), and `SpawnRules` refuses a lit reach of a chunk
or more (§3.4, §4.1).

**N6.** Taken (§4.8): m14's range in 0062, amending 0050's and capping m13 at 39; each m13 change taken in takes
m14's next number; `GenTests.PinnedAt` and `HowToPin` change with 40.

**N7.** Taken (§4.8): `BiomeKind.Native` is in the table: hollows and mossdeep the mossback, cinderways the
cinderback, the bands none. Hollows gets one, since its chambers already hold mossbacks and m13 lays shrines there.

**N8.** Taken (§6.6): `Luck.Count` draws only where there is a range, for tiles, creatures' drops and the director's
groups alike.

**N9.** Taken (test 17): "no creature but a structure's".

**N10.** Taken (§4.2): the beat ends at its first flood; the flood is 4-connected; a creature wider than a tile is
refused by the table until the director checks bodies (§4.1).

**N11.** Taken (§5): `Running.Begin` passes the stir to `SavedGame.Begin`, and `NewGame.Start` takes one.

**N12.** Taken (§11): the director is split into the beat and the place (step 4) and homes and groups (step 5);
roaming (step 6) is apart from retiring the life rules and quieting the suite (step 7). m14 has 11 steps.

**N13.** Taken (§4.4, §4.5): no sight test, since at 48 tiles a creature cannot notice the player and no window
shows that far; `FarFor` counts ticks.

**N14.** Taken: test 16 uses a line with a roll of 1 and no wait, and test 3 says that tests 4 and 5 are what fail
if the felt biome always fell back to the map.

**The owner's steer of 17 December.** The view box is gone. Creatures come 30 to 44 tiles from the player, across
or down, on every window. No window shows the world past 28 tiles: a wider or taller window is a step larger, and
past 28 tiles the world is dark. That is recommended with its numbers in §4.7, put to the owner in §15, and tested
at 4:3, 16:9, 21:9 and 32:9 (tests 23a, 23b).

**Found while revising.**
- m12's fix round (`2ce106f`) put what `Life.In` puts into the golden hash, so version 40 moves the golden hashes,
  where the first plan and the review said they would stay. The text files stay (§4.8).
- `Timer` would clash with `System.Threading.Timer` through the implicit usings: it is `TileTimer` (§6.1).
- m11's sound is not in m12's or m13's line, so the song by felt biome waits for it (risk 9).
- m13 is building step 4 at version 23 and has the gates and what a `C` holds still to come (risk 7).

### Critical files for implementation
- src/Game.Sim/Sim/GameSession.cs (and the new Spawning.cs, Census.cs, Felt.cs)
- src/Game.Sim/Sim/Mobs.cs, Mob.cs and Keeping.cs
- src/Game.Sim/Gen/BiomeRules.cs, Life.cs and Plan.cs (with Content/BiomeKind.cs and Biomes.cs)
- src/Game.Sim/Saves/SavedGame.cs, WorldJson.cs and Saving.cs; for m15 ChunkRecord.cs and RegionFile.cs
- src/Game.Client/Rendering/Camera.cs, src/Game.Client/Program/App.cs and Running.cs
