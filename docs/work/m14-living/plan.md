# m14-living: the plan

Paths are relative to the repository root, as the repository's docs write them. The plan builds on m12-world as
it stands at `99704b4` (all twelve steps done) and on m13-structures' plan (m12's plan §3, §11, §12). m13 is
being built now. Nothing was changed, built or run to make this plan.

This plan takes in the owner's words of 11 December 2026, as the lead passed them on:

- "let's be careful with 3 - growth and spread! It was mostly like for plants, potentially creatures, etc. just
  that things outside of vision can still be affected by time! Just think core keeper and stardew valley! ...
  Don't create spreading moss for now!"
- "I want a good degree of randomness in the game (like terraria)."
- Fresh luck after a reload is confirmed. The stir comes from the operating system and is recorded in the save
  and in the log. An exact mode skips it. The seed's world is never touched.

## In short

- **Two milestones.**
  - **m14-living** is the biome felt from the tiles, the spawn director, and fresh luck on opening: 9 steps,
    decisions 0060–0064, generation version 40, from a range of 40–59.
  - **m15-growing** is time written down: what a place gives back, and one plant. It has 5 steps and decisions
    0065–0067, and it does not change generation.
  - The cut falls where the save format of chunks changes. Only m15 touches region files. m14 adds two fields to
    a creature and a list to `world.json`, each with a default.
- **Felt biomes.** A census counts every kind of tile in every chunk. It is kept up to date through the world's
  one door. A biome is felt at a place when the 3 × 3 chunks round it hold enough of its tiles, weighed by a rule
  in its line of `Biomes.cs`. Where none is felt, the generated map decides. Without spread, the felt biome
  changes only when the player builds, digs, or (in m15) grows things. That is the owner's word.
- **The spawn director.** It acts every 20 ticks and tries 3 places at random in a band just beyond the view. It
  draws everything from the session's own random source. Each place is held to rules, one line each, in
  `Content/Spawns.cs`:
  - a creature, the felt biome, the ground or wall it needs, how dark it must be, how far from the centre, the
    time;
  - a group, a rate (one in N), a cap for its kind, and a crowd for its area.
  - Nothing comes on a lit tile, in a lit and closed home, within the view, or while time passes at once.
  - Creatures the director brings **roam**: far away and unseen for 20 s, or in a chunk put away, they are let go.
    Generation's creatures (the chambers' guardians, and m13's `C` letters) are kept as before.
  - m12's interim life rules go.
- **Fresh luck.** Opening a saved world from the window stirs 32 bits from the operating system into the
  session's random source, and only into that.
  - The stir is written into `world.json` (`stirs`) and into the log, and `--stir n` plays an opening again
    exactly.
  - `--exact`, and every test (the API's default), opens with no stir.
  - Recommended too: a new world begun from the title is stirred, so two worlds of one seed are one place with two
    lucks.
- **Growth is time written down, not stepped** (m15; guide §7, "Long waits are a time written down").
  - A timed tile keeps, in its chunk, the tick it is due and a lot drawn from the session's chance when it
    appeared. Near the player it changes on that tick.
  - A chunk put away changes on the tick it comes back, in due order and in one step. It ends tile for tile as it
    would have ended near the player, and costs nothing while away.
  - **No chunk stamp is needed.** A chunk that kept "when it was last stepped" would be written again every time
    it left the player, and would need a catch-up that could only be bounded by a cap. A due tick is exact by
    construction and bounded by what is planted. §6.5 says why, and how creatures use the same idea later.
- **What a place gives back:** roots cut leave a root stump, and loose stones taken leave stone chips. Each comes
  back after a random time within its line's range.
- **The plant:** moss, which every mossback of the first area leaves, is planted on earth or loam. It grows from
  a moss sprout to a moss clump to a **glowcap**, which gives light, and 1 to 2 moss when cut. A garden of them is
  felt as mossdeep, so a player can make a biome.
- **Not built:** spread of any kind, random tile updates that change terrain, day and night, and creatures that
  grow, breed or wait (§6.5 leaves their seam).

---

## 1. One milestone or two, and where to cut

**Two.**

| | m14-living | m15-growing |
| --- | --- | --- |
| What | census, felt biomes, the simulation's light, the spawn director, roaming creatures, m12's life rules retired, how a felt biome shows, fresh luck | timers in chunks, the growth table, what a place gives back, the plant, luck in yields |
| Changes what is saved | `Mob.Roaming`, `Mob.FarFor`; `world.json`'s `stirs` (each with a default) | region format 2: each chunk's timers |
| Changes generation | yes: creatures put at making (version 40) | no |
| Steps | 9 | 5 |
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
| `Engine.Core/Platform` | `Entropy.cs`: `uint Fresh()`, 4 bytes from `RandomNumberGenerator` (in .NET's own library: no package) | — |
| `Game.Sim/Content` | `FeltRule.cs`; `BiomeKind.Felt`, `.Native`, `.Song` (`.Life` goes); `SpawnRule.cs`, `SpawnLight.cs`, `Spawns.cs`; `WorldTables.Spawns`; `LightKind.LitShare` | `GrowthRule.cs`, `Growths.cs`; `TileKind.Leaves`, `.DropsUpTo`; tiles `root-stump`, `stone-chips`, `moss-sprout`, `moss-clump`; `Items.Moss.Places` |
| `Game.Sim/Worlds` | — | `Timer.cs`; `Chunk` keeps its timers; `Chunk.Hash` mixes them |
| `Game.Sim/Gen` | `BiomeRules` resolves felt rules (`Gen/Feeling.cs`) and `Native`; `Living`, `Life` rules and their salts go; `Life.In` keeps what a place is built to hold; `Plan.GenVersion` 40 | — |
| `Game.Sim/Sim` | `Census.cs` (+ `Census.Lights.cs`), `Felt.cs`, `SpawnRules.cs`, `Spawning.cs` (+ `Spawning.Places.cs`, `Spawning.LetGo.cs`), `Luck.cs`, `Commands.Felt.cs`; `Mob.Roaming`, `Mob.FarFor`; `Keeping.Away` lets roaming creatures go; `GameSession` gains `Tables`, `Rules`, `Census`, `Felt`, `Spawning` | `Growth.cs`; `Digging` leaves and yields; `Building` plants |
| `Game.Sim/Saves` | `ThingsJson` (`roaming`, `farFor`); `WorldJson` (`stirs`); `SavedWorld.Stirs`; `SavedGame.Open`/`Begin(…, uint? stir)`; `Saving` carries the stirs | `ChunkRecord` (timers), `RegionFile.Format` 2 (reads 1 as no timers), `SaveJob.ChunkCopy` |
| `Game.Client` | `Ui/PlaceName.cs` + a rectangle in `Layout`; `Audio/Soundscape` takes the felt biome's song; `Program/Options` (`--exact`, `--stir n`); `App` passes `Entropy.Fresh()` | `Art/ObjectArt` (four objects), `TerrainPainter.FlatObjects` (stump, chips, sprout) |

Each new thing answers the four questions (structure.md):
- **What is it:** a line in a table: `Spawns`, a biome's `Felt`, `Growths`, `Tiles`.
- **What does it do:** one system that all of its kind go through: `Spawning`, `Felt` over `Census`, `Growth`.
- **What does it look like:** the client's art (m15's four objects).
- **How is it shown:** `PlaceName`, the song, the world's renderer.

The tick, written out in `GameSession.Step` as the guide orders it ("drops, growth, effects, spawners"):

```
Generation.Step();  Keeping.Step();  Orders.Step();  Fighting.Gather();
Player.Step(…);  Mobs.Step(dt);  Flight.Step(dt);  Digging.Step(dt);  Drops.Step(dt);
Growth.Step();      // m15: what came due
Spawning.Step(dt);  // m14: what comes, and what roaming is let go
```

`Census` has no step: it follows the world's events (`ChunkAdded`, `ChunkRemoved`, `TileChanged`) from the
session's making. It counts the chunks a hand-made world already holds as it is made.

## 3. The biome felt at a place (m14)

### 3.1 The census

`Sim/Census.cs`. For each chunk in the world it keeps:
- an `int[Tiles.Count]` count of every kind of tile, in every layer. The ground under a wall counts too.
- a list of the object layer's tiles that give light (`TileKind.Light`), by index in the chunk (`Census.Lights.cs`).

How it is kept:
- `ChunkAdded` counts the chunk (768 reads).
- `ChunkRemoved` drops it.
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
    public required int AtLeast { get; init; }                          // the score over the 3 × 3 chunks that makes it felt
    public int Rank { get; init; }                                      // among biomes felt at once, the higher rank wins
}
```

`BiomeKind` gains:
- `Felt`: a `FeltRule?`. None means the biome is never felt, only fallen back to (the bands).
- `Native`: its own creature by name, the one m13's `C` letter puts.
- `Song`: a song by name; "" means the cave's.

`BiomeRules` resolves `Felt` once into `Gen/Feeling.cs`: `ushort[] Tiles`, `int[] Weights`, `AtLeast`, `Rank`. It
refuses a name it cannot answer, a weight under 1, or `AtLeast` under 1, with a sentence, as it refuses the rest.

| Biome | Counts (weight) | AtLeast | Rank |
| --- | --- | --- | --- |
| hollows | earth-wall 1, earth-ground 1, stone-wall 1, stone-ground 1, roots 2 | 900 | 1 |
| mossdeep | mossrock-wall 1, loam 1, glowcap 8 | 480 | 2 |
| cinderways | basalt-wall 1, ash 1 | 600 | 2 |
| rimstone, great-wall | none (never felt) | — | — |

These are starting numbers. The 3 × 3 window holds 2,304 cells, about 3,500 points of its own kinds in a biome's
middle. Sixty grown glowcaps (m15) make mossdeep felt in the first area, because rank 2 beats rank 1.

### 3.3 Which biome is felt

`Sim/Felt.cs`, `int At(int x, int y)`. It gives a biome's place in the tables, or −1.
1. Take the chunk of the tile, and sum each felt rule's weighted counts over the 3 × 3 chunks round it. A chunk
   not in the world counts nothing. That is about 300 reads, with no cache: cheap enough for the director's three
   tries a beat and the client's one read a frame, and nothing to keep equal.
2. Each biome whose score reaches `AtLeast` is felt. The felt biome is:
   - the highest `Rank`;
   - then the strongest, compared as `score_a · AtLeast_b` against `score_b · AtLeast_a` in `long`;
   - then the first in table order.
3. If none is felt, the fallback is the generated map, `plan.Map.At(x, y).Biome`. With no plan (a hand-made test
   world), the answer is −1.

The felt biome is the same for every tile of a chunk. It is a function of the tiles in the world now, so a world
saved and loaded feels the same. `GameSession` gains `Tables` (`WorldTables`) and `Rules` (`BiomeRules`): the
plan's, or for a world made by hand, from tables the test gives, else the game's.

### 3.4 The simulation's light, a yes or no

`Census.Lit(int x, int y)`. A tile is lit when a light-giving object lies within `LightKind.LitShare` (0.6) of
its reach, with no wall on the line between the two middles. The line is `Collision.Clear` in art pixels, with
`Layers.Terrain`.
- That is 4.5 tiles for a torch and 2.7 for a glowcap.
- Only the light lists of the 3 × 3 chunks are read, since no light reaches 16 tiles.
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
    public required int Cap { get; init; }                     // most of its kind in the active area
    public int Crowd { get; init; } = 3;                       // most creatures of any kind within Spawning.CrowdReach
    public string Structure { get; init; } = "";               // inside a placement of this kind only (m13); "" for anywhere
}
```

`Content/Spawns.cs` is the game's table. `WorldTables` gains `Spawns`. `Sim/SpawnRules.cs` resolves them once, as
the session is made: biome, creature, tiles and structure kind each to an id. A name not answered, a group whose
least is above its most, or a cap or roll under 1 is refused with a sentence. `PlayTests.EveryNameInTheTablesIsAnswered`
reads it.

| Creature | Felt biome | On | Light | From the centre | After | Group | One in | Cap | Crowd |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| mossback | hollows | earth-ground, stone-ground | dark | beyond 24 | 120 s | 1 | 120 | 3 | 2 |
| mossback | mossdeep | loam, earth-ground | dark | — | — | 1–2 | 60 | 6 | 3 |
| cinderback | cinderways | ash, stone-ground | dark | — | — | 1 | 40 | 5 | 2 |

These are starting numbers. Two minutes of calm in the first area and none near the start room are meant for a
new player.

### 4.2 A beat

The numbers below are public constants on `Spawning`, where the system, the tests and the console read them:
`Every` 20, `Offset` 7, `Tries` 3, `Most` 10, `ViewHalfWidth` 28, `ViewHalfHeight` 18, `Band` 14, `CrowdReach`
12, `GroupReach` 2, `HomeMost` 300, `LetGoBeyond` 48, `LetGoAfter` 20 s.

Each tick, `Spawning.Step` first lets roaming creatures go (§4.4). Then, on ticks where `TickNo % Every == Offset`:

1. **Nothing is tried, and nothing is drawn,** when:
   - the session is quiet (§4.5);
   - the player is dead;
   - time passes at once (`Passing > 0`, so that `/time pass` to watch a field grow is no ambush);
   - or `Most` roaming creatures are already in the active area.
2. **Up to `Tries` tries.** Each draws a place: `dx = Random.Between(−(28+14), 28+14)` and
   `dy = Random.Between(−(18+14), 18+14)` from the player's tile.
   - A place inside the view box (|dx| ≤ 28 and |dy| ≤ 18) fails the try, with no second draw.
   - The band's outer edge, 42 tiles, is inside the chunks generation always makes (`Around` 3 makes at least 48
     tiles round the player), so the place is in the active area.
3. **The place must hold:**
   - a chunk in the world;
   - open ground, with no wall and no object that blocks;
   - no body covering it.
4. **The rules.** The felt biome is taken (`Felt.At`). The rules are taken in table order. A rule applies when its
   conditions hold and its roll passes (`Random.Below(OneIn) == 0`); the first that does wins. That is the
   codebase's own pattern for loose rules. The conditions are:
   - its felt biome;
   - its ground;
   - its wall within the 8 round;
   - its light: `Census.Lit` must be false for Dark and true for Lit;
   - its distance from the centre, worked out in `long`;
   - `Clock ≥ After`;
   - its structure: the tile is inside a placement of that kind (`Plan.PlacedIn`, m13);
   - fewer than `Cap` of its creature in the active area;
   - fewer than `Crowd` creatures within `CrowdReach` tiles.
5. **No home.** A flood from the place over tiles feet can enter (`Body.Blocked` false) is run, to at most
   `HomeMost` tiles. If it closes before that, and any tile in it holds a light-giving object, the place is a lit,
   closed home, and the try fails. A fence is a door that holds. The flood is run at most once a beat, and only
   after a rule has won.
6. **The group.** `n = Random.Between(GroupLeast, GroupMost)`. The first creature stands on the place. Each other
   is put on a tile within `GroupReach` that passes step 3, chosen by `Random.Below` from those, read in reading
   order.
   - Each comes through `Mobs.Spawn` with `Roaming = true`.
   - The beat ends at the first group placed.

The director reads only tiles, bodies, the clock and the player's place. It never reads the window, the camera or
the zoom (guide §8.2's lesson). So "out of view" is a box sized for the view at the window's own scale: 28 × 18
tiles each side covers 16:9 and 21:9. A player who zooms out may see one arrive, and the owner judges that.

### 4.3 What the director draws

All its chance comes from `GameSession.Random`: 2 draws a try, 1 a rule tried, and the group's. The count depends
only on the state, which is saved, so save, load and play on equals playing straight through. It keeps no state
of its own. The beat comes from `TickNo`, and counts are worked out afresh. Counters for tests (`Tried`, `Flooded`,
`Came`, `LetGo`) are a session's own, and are not saved.

### 4.4 Roaming creatures, and letting them go

`Mob` gains two fields. Both are written by `ThingsJson` with defaults (`false`, `0`) and mixed by `Hashing.Mob`:
- `Roaming`: the director brought it.
- `FarFor`: seconds it has been far away and unseen.

How a roaming creature is let go:
- **In the active area,** each tick, a roaming creature more than `LetGoBeyond` tiles from the player that does
  not see the player (`Mobs.Sees`) adds the tick to `FarFor`. Any other has `FarFor` set to 0. At `LetGoAfter` it
  is let go (`Mobs.LetGo`): taken out, leaving nothing.
  - The list is walked in its order, so the same every time.
  - A dying creature is not let go.
- **A chunk put away** (`Keeping.Away`) takes its creatures (`TakeIn`). The roaming ones are let go instead of
  kept, so region files never fill with passing creatures.
- **Generation's creatures** (the chambers' guardians, m13's `C`) and those of `/spawn` are never roaming. They
  are kept with their chunk as decision 0026 says.

Decision 0063 records the change to 0026's "Creatures far away are kept, not let go". That decision itself
foresaw it: "When creatures come from their own ground near the player, those that came so can be let go far
away, as the guide says."

### 4.5 Quiet, for tests

`Spawning.Quiet` is a setting of a run, like `--calm`, and is not saved. When it is set, nothing is tried and
nothing drawn. `Play` sessions (hand-made worlds) are quiet by default, and `Play.Spawning()` turns the director
on (guide §11: "quiet the world (no spawns)").

`NewGame.Start`, `SavedGame` and `Hands` run with the director on. A scripted test that a creature coming would
disturb (a fight film or a frame-by-frame script) calls `Quiet()`. That test's assertions are never loosened to
let a spawn pass.

`SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` runs with the director on, both sides. It now also
asserts that its run saw at least one spawn and one creature let go.

### 4.6 What changes in m12's Life pass

- The biome life rules go: `BiomeKind.Life`, `LifeRule`, `Living`, `BiomeRule.Life`, their `*.life.*` salts, and
  the rolls in `Life.In`. Ordinary creatures are the director's now. Decision 0049's interim is closed by 0062.
- `Life.In(plan, chunk)` keeps what a place is built to hold: the plan's creatures in its chambers, in its order,
  and m13's creatures from `C` letters. Those are guardians, never roaming.
- `Parts.Life` (generator 4) stays: the plan's chamber creatures draw from it.
- **Generation version 40**, the first of m14's range of 40–59 (m12 4–19, m13 20–39). The tiles do not move, so
  the golden hashes stay. The version rises because what a chunk holds when made has changed, and a world begun
  before is refused (decision 0050).
- `LifeTests` change: a ring chunk is made with no creatures, and the chambers keep theirs.

## 5. Fresh luck on opening (m14)

The owner's word: luck is not replayed by loading. The stir comes from the operating system, is recorded in the
save and in the log, and an exact mode skips it. The world's layout from the seed is never touched.

- **What is stirred.** Only `GameSession.Random`, the session's chance. Generation draws from the plan's own
  generators and salts (`Parts`), never from it, so no chunk, plot or placement can move.
  - `Sim/Luck.cs`: `uint Stirred(uint state, uint stir) => Hash.Bits((int)state, (int)stir, Luck.StirSalt)`.
  - `SavedGame.Open(…, uint? stir = null)` makes the session with
    `new Mulberry32(stir is { } s ? Luck.Stirred(saved.Random, s) : saved.Random)`.
- **Who stirs.** The window: `App` passes `Entropy.Fresh()` (`Engine.Core/Platform/Entropy.cs`, 4 bytes from
  `RandomNumberGenerator.Fill`).
  - The simulation never reads the operating system, as it never reads the clock.
  - `--exact` opens with no stir. `--stir n` opens with the stir given.
  - The API's default is exact: every test opens as before, and `SavedLoadedAndPlayedOnIsPlayedStraightThrough`
    holds unchanged.
- **Recorded.** `world.json` gains `"stirs"`: a list of `{"save": the save opened, "tick": the tick it opened at,
  "stir": n}`, the newest 64 kept, read field by field with an empty default. `SavedWorld.Stirs`, carried by
  `Saving` as it carries `begunWith`, and not hashed: the random state it made is.
  - `OpenedWorld.Details`, which goes to the console, says: "Luck was stirred with n at tick T (opening save S);
    `--stir n` opens it so again."
  - To play a session again exactly: put the world's folder back as it was saved before that opening, and open it
    with `--continue --stir n`. To play on exactly from the last save: `--exact`.
- **New worlds (recommended; the owner judges).** `SavedGame.Begin(…, stir)` stirs a new world begun from the
  title too, recorded as save 0's opening. Two worlds of one seed are then one place with two lucks.
  - `NewGame.Start(seed)` and `--seed n` stay exact. Tests, screenshots and the art lab need them so.
- **Pausing and saving** within a session stir nothing. Only an opening does.

## 6. Time written down (m15)

### 6.1 Timers in chunks

`Worlds/Timer.cs`:

```csharp
public readonly record struct Timer(byte Index, TileLayer Layer, long Due, uint Lot);
```

A chunk keeps its timers: none by default, and at most one for each place and layer. It lists them by `(Due,
Layer, Index)` and knows `NextDue`. A timer is what belongs to a tile, kept with the chunk, as guide §8.3 keeps a
chest's contents by its tile. Only `Growth` changes them, and loading restores them.

What else holds them:
- **`Chunk.Hash`** mixes them after the tiles. A chunk with none hashes as before, so the golden worlds do not
  move. `World.Hash`, `Hashing.Kept` and `Regions.Hash` all cover them through it.
- **`ChunkRecord`** writes them after the layers and before what stands in the chunk: a 7-bit count, then for each
  a u8 index, a u8 layer (mapped by the region's layer names), an i64 due and a u32 lot.
  - `RegionFile.Format` rises to 2. A format-1 file is read as format 2 with no timers. It is the same generation
    with nothing lost, so the world is not refused. A later format is refused as now.
  - `SaveJob.ChunkCopy` copies the timers on the main thread with the tiles.
- Every change to a timer comes with a change to its tile through `SetTile`, so `Regions` already marks the chunk
  changed. A chunk put away writes nothing more than today.

### 6.2 The growth table

`Content/GrowthRule.cs`:

```csharp
public sealed record GrowthRule
{
    public required string Tile { get; init; }      // the timed tile (an object)
    public required string Becomes { get; init; }   // what it becomes when due (an object; never one that blocks)
    public required double After { get; init; }     // seconds, least
    public required double Within { get; init; }    // seconds, most (≥ After)
    public string[] On { get; init; } = [];         // for what is planted: the grounds it may be planted on
}
```

`Content/Growths.cs` (the owner's numbers):

| Tile | Becomes | After – Within | On (planting) | What it is |
| --- | --- | --- | --- | --- |
| root-stump | roots | 6–12 min | — | roots cut come back |
| stone-chips | loose-stones | 4–8 min | — | loose stones taken come back |
| moss-sprout | moss-clump | 2–3 min | earth-ground, loam | the plant, first stage |
| moss-clump | glowcap | 3–5 min | — | the plant, second stage; a glowcap is ripe |

The table is checked once (`Growths` start-up, with a sentence):
- every name is an object tile;
- `Becomes` never blocks;
- `Within ≥ After > 0` and at most a day of play;
- a tile has at most one line;
- a chain ends, with no cycle and at most 4 lines.

`TileKind` gains two fields:
- `Leaves`: what an object leaves when taken. Roots leave root-stump, and loose stones leave stone-chips.
- `DropsUpTo`: luck in a yield, at least `DropCount`. Roots give 2–3 wood, and glowcaps 1–2 moss.

### 6.3 The system

`Sim/Growth.cs` listens to `TileChanged`:
- **A change the timer did not make itself.** The place's timer for that layer is dropped. If the new tile has a
  line, a timer is set:
  - `lot = s.Random.NextUInt()`;
  - `due = TickNo + Ticks(rule, lot)`.
  - This covers planting, cutting roots, `/give` and placing, and a test's `SetTile`, through the one door.
- **`Ticks(rule, lot)`** is `AfterTicks + ((ulong)lot · (span + 1) >> 32)`, in whole ticks and integers only.

`Growth.Step()` each tick:
1. Gather the chunks in the world whose `NextDue ≤ TickNo`, usually none, in order of place `(Cy, Cx)`.
2. In each, fire its due timers in `(Due, Layer, Index)` order. Firing:
   - checks that the tile is the line's `Tile`;
   - writes `Becomes` through `SetTile`, marked as its own;
   - if `Becomes` has a line, sets the next timer **from the due tick, not from now**:
     `due' = Due + Ticks(rule', lot')`, with `lot' = Hash.Bits((int)lot, 1, Luck.ChainSalt)`. A timer still due
     fires in the same step.
3. A firing draws nothing from the session's chance.

A timer fires on any chunk in the world, near or in the outer ring, and on a chunk brought back in the first
`Growth.Step` after it comes. Planting and leaving draw their lot when they happen, near the player, from the
stirred source (§5), so the luck is fresh. The chain after that follows from the lot, so the field grows the same
whenever it is looked at.

### 6.4 Planting, leaving and harvest

- **`Building.CanPlace`.** A tile with a growth line and an `On` list may be put only on one of those grounds.
  `Items.Moss` gains `Places = "moss-sprout"`: moss held is planted with the left button.
- **`Digging.Strike`.** On breaking, it writes the kind's `Leaves` instead of nothing, and bursts
  `DropCount + Random.Below(DropsUpTo − DropCount + 1)`. It draws only when there is a range, so tiles with fixed
  yields draw as before.
  - A root stump or stone chips (health 1, nothing dropped) is cleared at a stroke, and nothing comes back there.
    That is how a player keeps a floor clear.
- **Every timed tile blocks nothing.** So a timer never traps a body, never depends on one, and never closes m13's
  ways.

### 6.5 Why due ticks and no chunk stamp, and how creatures use it later

The lead's wording was "a chunk keeps when it was last stepped and catches up when it returns". For everything in
scope a due tick per thing does the same, better:
- **Exact.** A tile's kind at any tick is a function of its timer alone. Near or away it is the same tile for
  tile, saved and loaded or not. A stamp's catch-up would replay or estimate, and must be capped.
- **Bounded by what is planted, not by time away.** A chunk catches up at most its timers × 4 firings (≤ 1,024)
  however long it was gone.
- **Nothing written for leaving.** A stamp would mark every chunk changed as it left the player, and hold it in
  memory until the next save. Decision 0026 lets an unchanged chunk go at once, and `WalkingFarMakesAndSavesWithoutAHitch`
  holds that.
- **Nothing to put right on opening.** The growing set, stale stamps and the double catch-up a stamp invites all
  go away.

Creatures, later, use the same idea, a time written down:
- A creature that waits or grows keeps the tick it is due on itself, saved with it as creatures are. A creature
  put away with its chunk comes back and acts on it.
- A nest or an egg is a timed tile whose line `Hatches` a creature, a field `GrowthRule` can gain.
- If a process with no due tick ever needs elapsed time (a herd's numbers), the chunk record has room for a
  stamp then.

None of this is built now.

## 7. Determinism, saving and hashing

| Thing | Deterministic by | Saved | Hashed |
| --- | --- | --- | --- |
| Census, light lists, felt biome | derived from tiles; sums in `int`/`long` | no (derived) | no; kept equals counted afresh |
| `Census.Lit` | the census and `Collision.Clear` over walls | no | no |
| Director's draws | `GameSession.Random` only, a count fixed by the state | the random state | yes (`Random.State`) |
| `Mob.Roaming`, `Mob.FarFor` | set by the director and its step | `ThingsJson` (`roaming`, `farFor`, defaults false, 0) | `Hashing.Mob` |
| Roaming creatures let go | in list order; at `Keeping.Away` by chunk order | — | through the mob list |
| `Spawning.Quiet` | a run's setting | no: set on both sides by tests | no |
| The stir | the operating system, given in by `App` | `world.json` `stirs` | the state it made is |
| Timers (m15) | lots from the session's chance, then `Hash.Bits` | chunk records (format 2) | `Chunk.Hash` |
| Durations | integer arithmetic on the lot | through the due tick | through the due tick |
| Yields | `GameSession.Random` | — | the random state |

## 8. Costs and their bounds

| Work | When | Bound | Measured by |
| --- | --- | --- | --- |
| Census: a tile changed | each `SetTile` | O(1) | — |
| Census: a chunk comes | each chunk added | 768 reads; at most the 3 × 3 and 2 more a tick while walking (decision 0051) | the walk |
| `Felt.At` | 3 a beat, 1 a frame | 9 chunks × the felt rules' tiles, about 300 reads, no allocation | `InterfaceCostTests` |
| `Census.Lit` | per rule tried | lights in 9 chunks × a line of at most 5 tiles | — |
| A beat | every 20 ticks | 3 tries, at most 1 flood of at most 300 tiles, 1 group of at most `GroupMost` | `SpawnCostTests`, counted |
| Letting go | each tick | roaming creatures in the active area, at most `Most` | — |
| Growth: due check (m15) | each tick | chunks in the world, at most 121 comparisons | — |
| Growth: catching up (m15) | a chunk comes back | its timers × chain, at most 1,024 firings | `GrowthTests`, counted |

The walk (`WorldWalkTests`) runs with the director on and holds the bounds of decision 0051: a tick's mean under
3 ms, and 99 in 100 under 25 ms.

## 9. Near and away (m15)

- **Equal, by construction.** A field planted at tick T is, at any later tick, tile for tile and timer for timer
  the same whether its chunk stayed near or was put away. That holds through `KeptAside` and `Regions`, and saved
  and loaded or not.
- **What is not the same: when it is seen.** Away, the change happens on the tick the chunk comes back, so the
  renderer repaints it then. A field of glowcaps coming back at once can ask for many light stamps in one frame,
  and risk 9 covers it.
- **Growth reads no neighbour, no light and no body.** A timer is time alone, so there is nothing at a border to
  differ. This is why nothing in m15 depends on the order chunks come back in.

## 10. How this fits m12's zones and m13's structures

**m12's zones and map.**
- The map stays where things begin. Generation and the tools that find a biome's ground (`/go`, `/find`, the
  overview, the art lab) read it, and the felt biome falls back to it.
- Everything at run time (spawning, the place's name, the song) reads the felt biome. Decision 0047's last
  paragraph already says so.

**m13's structures.**
- **Guardians.** `C` letters put the biome's own creature (`BiomeRule.Native`) through `Life.In` when the chunk is
  made. They are never roaming and never let go.
  - If m13 resolves `C` through `BiomeKind.Life[0]`, m14 changes that one line. m13 should resolve `C` in one place
    (in `BiomeRules`) so that it is one line.
  - The lead may pass that to m13's builder now.
- **Spawners.** A spawn rule may name a structure kind (`Structure`). The director then spawns it only inside a
  placement of that kind (`Plan.PlacedIn` of the tile's plot). A warren in cinderways can teem; a test structure
  from `TestTables` proves it.
- **Lit structures.** A shrine lit by its torches gets nothing on its lit tiles. It has doors, so it is no home.
  A dark warren gets its biome's creatures.
- **Felt.** A structure's tiles count to the felt biome like any others.
- **Growth.** Nothing spreads, so no structure is overgrown. Roots and stones taken in a structure leave stumps
  and chips and come back like anywhere (m15). Timed tiles block nothing, so "a way in that can be walked" holds in
  play too.

## 11. Steps

Each is about an hour, and ends green, committed, pushed and logged.

### m14-living

1. **The census and the simulation's light.**
   - `Census`, `Census.Lights`, `LightKind.LitShare`; `GameSession` makes the census first.
   - Tests 1 and 2.
2. **Felt biomes.**
   - `FeltRule`, `BiomeKind.Felt`/`Native`/`Song`, and `Gen/Feeling.cs` resolved by `BiomeRules`;
     `GameSession.Tables` and `Rules`.
   - `Felt`; the table's three lines; `/felt`.
   - Tests 3–6 and 29. Generation unchanged.
3. **The spawn table.**
   - `SpawnRule`, `SpawnLight`, `Spawns` (three lines), `WorldTables.Spawns`, `SpawnRules` with its refusals.
   - Names answered. Tests 7 and 8.
4. **The director.**
   - `Spawning` (beat, tries, view box and band, conditions, roll, home flood, group), `Mob.Roaming`, `Quiet`, its
     place in `Step`.
   - On hand-made worlds with test tables: tests 9–13 and 15–16.
5. **Roaming, and m12's life rules retired.**
   - `Mob.FarFor`, `Mobs.LetGo`; `Keeping.Away` lets roaming creatures go; `ThingsJson`, `Hashing`.
   - `BiomeKind.Life` and its kin go; `Life.In` narrowed. **Version 40.**
   - `Quiet()` where a script needs it. `SavingTests` with the director on.
   - Tests 14, 17 and 18.
6. **The bounds and the walk.**
   - Counters; `WorldWalkTests` with the director (every spawn outside the view box and in the band, at least one
     in each standable biome of the ring, the decision 0051 bounds); `SpawnCostTests`.
   - Tests 19 and 20.
7. **How a felt biome shows.**
   - `PlaceName` with its hold and fade, and `Layout`'s rectangle; `CoverTests` and `InterfaceCostTests` include it.
   - `Soundscape` plays the felt biome's song.
   - Tests 21–23.
8. **Fresh luck.**
   - `Entropy`, `Luck`; `SavedGame.Open`/`Begin` with a stir; `world.json`'s `stirs`; the log line;
     `Options` (`--exact`, `--stir n`); `App`.
   - Tests 24–28.
9. **The film and the docs.**
   - A GPU film of creatures arriving from past the edge of the screen in mossdeep (`/go mossdeep`, director on,
     frames to `build/shots/living/` and `docs/shots/living/`).
   - Decisions 0060–0064.
   - CLAUDE.md lines: the census and the felt biome; the director and `Quiet`; roaming creatures let go; luck
     stirred on opening, and `--exact`; version 40 and m14's range.
   - `structure.md` patterns: "A place is felt from its counted tiles"; "Creatures come from rules, by a director
     that draws from the session's chance"; "Luck is stirred on opening, never in a tick".
   - Roadmap, CHANGELOG, README, `owner.md`.

### m15-growing

1. **Timers in chunks.**
   - `Timer`, chunk timers, `Chunk.Hash`; `ChunkRecord` and `RegionFile` format 2 (reads 1); `SaveJob`.
   - Tests 31–33. The goldens do not move.
2. **The growth system.**
   - `GrowthRule`, `Growths` and its checks; `Growth` (listening, lots, firing in order, chains from the due tick);
     its place in `Step`.
   - On hand-made worlds with a test table: tests 34–38.
3. **What a place gives back.**
   - `TileKind.Leaves` and `DropsUpTo`; root-stump and stone-chips with first looks; `Digging`; their lines.
   - Tests 39 and 40; the first loop's 600 seeds still hold (test 45).
4. **The plant.**
   - moss-sprout and moss-clump; `Items.Moss.Places`; `Building`'s grounds; glowcap yields 1–2 moss.
   - Tests 41–44 (a garden felt as mossdeep, near equals away in a real world, saved and played on).
5. **Art, film and docs.**
   - Art lab round (the four objects, shown and not scored); a GPU film of a field over `/time pass 10m`.
   - Decisions 0065–0067.
   - CLAUDE.md: timers and the due tick; what is left behind; planting. `structure.md`: "A time written down,
     fired when due, near or on return".
   - Roadmap, CHANGELOG, README, `owner.md`.

## 12. Tests

Each is named for what is true.

**m14**

1. `CensusTests.WhatIsCountedAsTilesChangeIsWhatACountAfreshFinds`:
   - 2,000 random `SetTile`s across nine chunks, and chunks put away and brought back;
   - after each hundred, every count and light list equals a census made fresh from the world.
2. `CensusTests.APlaceIsLitOnlyByALightItCanSee`:
   - a torch at 4 tiles lights, and at 5 does not;
   - a wall between leaves the place dark;
   - a glowcap lights within 2.7 tiles;
   - the player's carried light lights nothing.
3. `FeltTests.EachBiomeIsFeltAtItsMiddle`: for seeds 1 and 42, the felt biome at each standable biome's
   `MiddleOf` is that biome.
4. `FeltTests.WhereNothingIsFeltTheMapDecides`: the rimstone band is felt as rimstone; a hand-made world with no
   plan and no felt tiles gives −1.
5. `FeltTests.APlaceBuiltOverIsFeltAsWhatItHoldsNow`:
   - in the first area, mossrock and loam set by `SetTile` until the score passes 480 make mossdeep felt (rank 2
     over hollows);
   - dug away, it is hollows again.
6. `FeltTests.RankThenStrengthThenTableOrderDecide`: test tables with ties.
7. `SpawnTableTests.EveryNameInTheSpawnTableIsAnswered` (also in `PlayTests.EveryNameInTheTablesIsAnswered`).
8. `SpawnTableTests.ASpawnTableThatWillNotDoIsRefusedWithASentence`.
9. `SpawningTests.CreaturesComeOnlyWhereARuleSays`: test tables with two felt biomes. Over 20,000 ticks every
   spawn stands on its rule's ground, in its felt biome, on a dark tile.
10. `SpawningTests.NothingComesInsideTheViewBox`: every spawn lies outside 28 × 18 and inside 42 × 32 of the
    player's tile.
11. `SpawningTests.NothingComesOnALitTileOrInAHome`:
    - a closed room lit by a torch in a dark cave gets none;
    - the same room with a door dug gets them only on its dark tiles;
    - a room closed by a fence is still a home.
12. `SpawningTests.CapsAndCrowdsHold`: never more than `Cap` of a kind or `Most` roaming in the active area, nor
    `Crowd` within `CrowdReach` of a new one.
13. `SpawningTests.GroupsComeTogetherAndTimeAndDistanceAreKept`:
    - groups within `GroupReach`;
    - none before `After`;
    - none nearer the centre than `Beyond`.
14. `SpawningTests.ARoamingCreatureFarAndUnseenIsLetGo`:
    - let go after 20 s past 48 tiles;
    - kept while it sees the player;
    - let go when its chunk is put away;
    - a guardian and a `/spawn`ed creature never are.
15. `SpawningTests.AQuietWorldSpawnsNothingAndDrawsNoChance`: the random state does not move over 1,000 ticks.
16. `SpawningTests.WhileTimePassesNothingComes`.
17. `LifeTests.GenerationPutsOnlyWhatAPlaceIsBuiltToHold`:
    - ring chunks are made with no creatures;
    - the chambers' creatures stay, in the plan's order;
    - a chunk brought back gets none.
18. `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough`, with the director on: the same five moments,
    plus at least one spawn and one creature let go on the way.
19. `WorldWalkTests.WalkingThroughEveryBiomeAndBackSavesAndComesBackAsItWas`, with the director on:
    - every spawn outside the view box;
    - at least one spawn in mossdeep and one in cinderways;
    - decision 0051's bounds.
20. `SpawnCostTests.ABeatTriesAtMostThreePlacesAndFloodsAtMostOnce`: counted; the slowest beat is printed.
21. `PlaceNameTests.TheNameOfAFeltBiomeShowsWhenThePlayerComesIntoIt`:
    - after `/go mossdeep`, "Mossdeep" shows after 1 s and is gone by 4.5 s;
    - walking along a chunk's edge it does not flicker.
22. `InterfaceCostTests`: the name, and `Felt.At` a frame, allocate nothing. `CoverTests`: it covers no player.
23. `SoundscapeTests.TheSongIsTheFeltBiomes`: test tables give a biome the title's song; standing in it asks for
    it.
24. `LuckTests.OpeningASaveStirsFreshLuckAndNotTheWorld`:
    - one save opened with stirs 1 and 2 has two random states;
    - its world hash, plan and every chunk made afterwards (against `ChunkGen.Make`) are the same.
25. `LuckTests.TheStirIsKeptInTheSaveAndSaidInTheLog`: the next save's `stirs` holds `{save, tick, stir}`, and
    `Details` says it.
26. `LuckTests.AGivenStirPlaysTheSameTwice`: two openings with `--stir 7` and one script end with one hash.
27. `LuckTests.AnExactOpeningStirsNothing`: the random state is as saved.
28. `OptionsTests`: `--exact` and `--stir n` are read, and refused with a sentence beside `--seed`.
29. `CommandTests.FeltSaysWhatIsFeltHereAndDrawsNoChance`.
30. `SpawnFilmTests.CreaturesArriveFromBeyondTheScreen` (GPU): the frames are saved and looked at.

**m15**

31. `TimerTests.ATimerComesBackFromItsRegionFile`: timers round-trip through `ChunkRecord`, `Regions` and
    `KeptAside`.
32. `TimerTests.ARegionFileOfFormatOneOpensWithNoTimers`.
33. `GenTests.TheGoldenWorldsHaveTheHashesTheyWerePinnedAt`, unchanged: a chunk with no timers hashes as before.
34. `GrowthTests.AThingChangesOnTheTickItIsDueAndNotBefore`.
35. `GrowthTests.ALongOverdueChainFiresInOrderInOneStep`: the chain's dues come from the due ticks, not from now.
36. `GrowthTests.ATimerGoesWhenItsTileIsChangedByAnythingElse`: dug, built over, or `SetTile`; a replant gets a
    new lot.
37. `GrowthTests.CatchingUpIsBoundedByWhatIsPlanted`: firings on return ≤ timers × chain, counted.
38. `GrowthTests.TheTableWillNotHaveABlockingOrEndlessChain`: test tables refused with sentences.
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
44. `SavingTests`' script plants moss and cuts roots; straight through equals saved, loaded and played on.
45. `GenTests.EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick`, unchanged (600 seeds).
46. `ArtTests.EveryKindOfTileHasItsLook`, the art lab's rules for the four objects, and `GrowthFilmTests` (GPU,
    looked at).

## 13. Decision records

| No. | Title | What it decides | Milestone |
| --- | --- | --- | --- |
| 0060 | The biome felt at a place | the census, kept through the one door and equal to counted afresh; felt rules in the biome table; the 3 × 3 chunk window; rank, strength, table order; the map as fallback; the name with a hold, and the song by felt biome; `/felt` | m14 |
| 0061 | The simulation's light is a yes or no | `Census.Lit`: a light within 0.6 of its reach with a clear line; the carried light does not count; the client's light field never read; `LightKind`'s sentence changed | m14 |
| 0062 | Creatures come from rules: the spawn director | the table; the beat, tries, view box and band (the simulation never asks the camera); conditions and the first rule whose roll passes; cap, crowd and `Most`; lit closed homes; groups; nothing while time passes; `Quiet`; m12's life rules retired (closes 0049's interim); `Life.In` keeps what a place is built to hold; version 40 and m14's range of 40–59 | m14 |
| 0063 | Roaming creatures are let go | `Roaming` and `FarFor`, saved and hashed; let go far and unseen, and when their chunk is put away; guardians kept (changes 0026 for roaming creatures, as 0026 foresaw) | m14 |
| 0064 | Fresh luck on opening | a stir from the operating system into the session's chance only; recorded in `world.json` and the log; `--exact`, `--stir n`; the API exact by default; new worlds stirred too (the owner judges) | m14 |
| 0065 | A time written down | timers in chunks with due ticks and lots; chains from the due tick; fired near on the tick, away on return; exact near or away; no chunk stamp, and why; region format 2 reading 1; the seam for creatures | m15 |
| 0066 | What a place gives back | `TileKind.Leaves`; root stumps and stone chips; random times within a line's range; cleared at a stroke | m15 |
| 0067 | The plant, and luck in yields | moss planted on earth or loam, through a sprout and a clump to a glowcap; `On` grounds; `DropsUpTo` | m15 |

## 14. Risks

1. **Scripted tests disturbed by spawns.**
   - `Play` is quiet by default; `Hands` scripts that need it call `Quiet()`.
   - The builder runs the whole suite at step 5 and lists each test made quiet in `progress.md`. Assertions are
     never loosened.
2. **The view box is a guess at the screen.** Zoomed out, or on a window wider than 21:9, a creature may be seen
   arriving. The simulation must not ask the camera (guide §8.2), so the box's numbers are the owner's to judge.
3. **A felt border is a chunk's edge.** The name's 1 s hold keeps it from flickering. Spawns along such an edge
   follow the chunk they land in. Accepted.
4. **Decision 0026 changes for roaming creatures.** Only those the director brought; guardians and `/spawn`
   keep 0026's rule. Test 14 holds each kind.
5. **A bug report needs the stir.** Each opening's stir is in `world.json` (newest 64) and the log. A replay of an
   older session needs the folder as it was before that opening; a replay from the last save needs `--exact`.
   Neither is automatic.
6. **m13 dependency.** `C` reads `BiomeRule.Native`, and `Structure` reads `Plan.PlacedIn`. If m13's shapes
   differ, step 2 or 4 adapts the one line. If m13 has not merged, m14 still branches from it (CLAUDE.md).
7. **The rates are guesses.**
   - Too few: a dark cave feels empty.
   - Too many: the first area is unkind to a new player (two minutes of calm, none within 24 tiles of the centre).
   - `/felt` and `owner.md` give the owner what is needed to judge.
8. **Generation version 40** refuses every world begun before m14 (decision 0050). The pull request's "how to try
   it" says to begin a new world.
9. **m15: light stamps in a burst.** A field of glowcaps coming back at once asks for many light stamps in one
   frame. If the film shows more than decision 0051's 12, the renderer takes still stamps a few a frame, nearest
   first. That is a client change, and nothing in the simulation.
10. **m15: lots drawn in a `TileChanged` handler.** Cutting roots now draws from the session's chance, so scripted
    hashes move (both sides alike). Tests that pinned a random-dependent number say so and are re-pinned with a
    note.
11. **m15: region format 2.** Every save writes format 2; format 1 is read. A test writes a format-1 file by
    hand.

## 15. What the owner judges

- **Creatures:**
  - which creature in which felt biome, and how often (one in N), how many at most (cap), in what groups;
  - the two minutes of calm and the 24 tiles round the start;
  - how soon one far away is let go (48 tiles, 20 s);
  - whether a creature may be seen arriving when zoomed out.
- **How a felt biome shows:**
  - its name at the top for 3 s after 1 s in it, or not at all;
  - a song for each biome (only the cave's exists, so nothing changes yet);
  - whether a felt biome should tint the light or bring an ambience. Neither is built.
- **How much makes a place feel like a biome:** the weights and thresholds, for example "sixty glowcaps make
  mossdeep", in `Biomes.cs`. `/felt` shows the scores.
- **Fresh luck.**
  - Recommended: a reload stirs fresh luck from the operating system (the owner's word, done).
  - Recommended too: a new world begun from the title is stirred, so one seed is one place with many lucks.
  - `--seed` stays exact.
- **m15, the plant:** moss planted on earth or loam, a sprout for 2–3 min, a clump for 3–5, then a glowcap that
  lights and gives 1–2 moss. Its names (moss sprout, moss clump) and looks, and whether a "root cutting" would
  suit better.
- **m15, what a place gives back:**
  - roots in 6–12 min, loose stones in 4–8;
  - stumps and chips shown on the floor, and cleared at a stroke;
  - roots giving 2–3 wood.
- **Later, the owner's to ask for:** creatures that grow, breed or wait, by the same time written down (§6.5); and
  spread, if it is wanted one day.

### Critical files for implementation
- src/Game.Sim/Sim/GameSession.cs
- src/Game.Sim/Sim/Mobs.cs (and Mob.cs, Keeping.cs)
- src/Game.Sim/Gen/BiomeRules.cs (and Life.cs, Content/BiomeKind.cs, Content/Biomes.cs)
- src/Game.Sim/Saves/SavedGame.cs (and WorldJson.cs, ThingsJson.cs; for m15 ChunkRecord.cs, RegionFile.cs)
- src/Game.Sim/Worlds/Chunk.cs and World.cs (the one door the census and growth follow)
