# m12-world: the plan (revised after review)

Paths are relative to the repository root, `/home/claude/dungeoncrawler`, as the repository's docs write them. Nothing was changed, built or run to make this plan. This revision answers every finding of `review-plan.md`, and folds in the owner's word of 11 December 2026: "I'm fine with older worlds no longer working! I will create new world!" Section 16 lists what changed.

## In short

- **Worlds of another version are refused on the title.** A world begun by an earlier build (or a later one) is never opened, written to, set aside or crashed on. The title says, in a sentence, that it was made by another version of the game, and that a new world can be begun. `WorldJson.Format` rises to 2, and from then on a world opens only with the generation it was begun with. This replaces the brief's done-when 5, at the owner's word. It removes all work on old worlds and their seams.
- **Generation becomes passes over a tile.** The order is written out in one place, as `GameSession.Step` writes out a tick. Every pass is a pure function of the seed, the plan and the place. A pass that reads past its tile says how far (its reach). A chunk works out the earlier passes over itself plus an apron of that reach, never reading the world. Structures look past a chunk only through the plan, whose placements come from the seed alone. Version 3's precedence is written into the pass table as rules every world keeps: a planned torch stands, a torch beats a pit, and nothing lies loose in the start room's rectangle.
- **A biome is a line in a table** (`Content/Biomes.cs`), and the world's shape is a table of zones (`Content/WorldShape.cs`): the centre disc, the rimstone band, a ring cut into sectors that the seed turns, and the great wall. The first biome keeps version 3's numbers, since nothing needs them changed. It is free to change later, as long as the first loop holds.
- **Structures are laid into letters when placed, and every chunk stamps its own part.** They come in three forms: a stamp written as text, rooms grown by rules, and pieces joined at doors. Key places (gates) and the first biome's structures are planned once, by the plan. Ring structures are planned by plot, 64 tiles square. A plot's result is a pure function of the seed and the plot, and it is kept only as a cache. Nothing about when a chunk enters the world depends on that cache.
- **The edge: recommended is a world without edge in its machinery but bounded in its content by the great wall**, endless in this version and undiggable.
- **Two milestones.** m12-world is the pipeline and the biomes: 12 steps, decisions 0045–0051. m13-structures follows: 8 steps, decisions 0052–0054. Generation versions are taken from ranges: m12 uses 4–19, and m13 starts at 20.

---

## 1. The pipeline

### Two levels, and a third for planning

| Level | What it is | Made | File |
| --- | --- | --- | --- |
| **The plan** | Made once from the seed and the tables. It holds the version-3 parts (chambers, passages, torches, creatures), the turn of each ring's sectors, and in m13 the key places and the first biome's structures. | `new Plan(seed, tables)` at a new game and on opening (`WorldJson.Read`). It stays cheap: the 600-seed first-loop test makes 600 of them. | `Gen/Plan.cs` and partial files |
| **A plot** (m13) | The model's piece of 64 × 64 tiles, 4 × 4 chunks: the unit of **planning** in the ring. Its hollows, structures, passages and the doors on its edges. | When first asked for. Kept in the plan as a cache. | `Gen/Plots.cs`, `Gen/Plot.cs` |
| **A chunk** | 16 × 16 tiles: the unit of **making**, storing, baking and saving (decision 0019 keeps one size for all four). | `ChunkGen.Make(plan, cx, cy)`, pure. | `Gen/ChunkGen.cs` |

### The passes

`ChunkGen.Cell(plan, x, y)` runs passes 1–5 for one tile, one line a pass, top to bottom. `ChunkGen.Make` runs them over the chunk and its apron, then runs pass 6. `ChunkGen.Tile` does the same for one tile, working its neighbours out again. A test already checks that the two agree (`AChunkMadeWholeIsItsTilesMadeOneByOne`). The stack of a tile as the passes build it is a small struct, `Gen/Cell.cs` (Ground, Wall, Object).

| # | Pass (file) | Reads | Writes | Reach | Draws from |
| --- | --- | --- | --- | --- | --- |
| 1 | **Biome** (`Gen/BiomeMap.cs`) | the seed (each ring's turn, the warp), the shape table | the tile's zone and biome; near a sector border, the other biome and the weight toward it (`Gen/BiomeAt.cs`) | 0 | the seed and each zone's name (`Hash.Text`) |
| 2 | **Cave** (`Gen/Cave.cs`) | 1 at the tile; the biome's rules | the rock (wall and the ground under it, or the seam rock); the floor (ground or patch); whether the cave is open; whether the tile is in a zone's closing edge | 0 | each biome's noise salts |
| 3 | **Ways** (`Gen/Ways.cs`) | 1–2 at the tile; the plan's chambers and passages (centre tiles only); in m13, the plots' hollows and passages and the gates' passages | opened; "planned"; a slate chamber's floor | 0 | plan parts 1 and 3; one wander field for the whole world |
| 4 | **Pits** (`Gen/Pits.cs`) | 1–3 | a pit, only in the cave's own pockets | 0 | the biome's pit salt |
| 5 | **Lights and laying** (`Gen/Lay.cs`) | 1–4; the plan's torches; in m13, the laid structures that cover the tile; the start room last | a planned torch; every layer inside a laid footprint except where its letter is `?` | 0 | none at stamping: each structure's own generator ran when it was placed |
| 6 | **Loose** (`Gen/Loose.cs`) | 1–5 at the tile and its four neighbours | the object: litter, and lights that lie loose | **1** | each loose rule's salt |
| — | **Life** (`Gen/Life.cs`) | the chunk's finished tiles; the plan's spawns; in m13, the marks of laid structures | the creatures put in a chunk when it is first made | within the chunk | each life rule's salt |

**Rules the passes keep.** These are version 3's precedence, written down so that a builder cannot lose them. They are what the review's M1 found missing.

- A planned torch stands only on a tile that is open once Ways is done, and **a torch beats a pit**: Pits never digs a tile the plan gives a torch. That is why torches are laid in pass 5, after Pits.
- A pit is dug only where the cave is open by its own noise. It is never on a planned way, and never within 3 tiles of the start room.
- In the centre's closing edge (3 tiles before 96), nothing opens and no planned way applies.
- The start room overrules everything in its rectangle except its `?` letters. **Nothing lies loose anywhere in its rectangle, `?` included** (version 3's `MayLieLoose`). A laid structure in m13 gets nothing loose inside its footprint, except on `?` letters.
- A loose rule applies when **its condition and its roll both pass**. The first rule for which both pass wins, as version 3's `Litter` does.

Two rule tests hold the first two rules over 2,000 seeds and the start room over 600 (§12). They catch what the twelve golden seeds never meet: seed 92 has a torch at (0, 52) on a tile where the pit noise is over 0.74.

**How a pass looks past its chunk without breaking "the same in any order".** A pass never reads the world. Where it reads a neighbour, it reads the neighbour's earlier passes, worked out again by the same pure functions. `ChunkGen.Apron` is the greatest reach of any pass (1 today; Loose reads four neighbours). `Make` works out passes 1–5 over (16 + 2·Apron)², as it now works out `Rock` over 18 × 18. A later pass that needs two tiles raises `Apron` to 2. This is separate from the painter's two-tile reach (`TerrainPainter.Reads`).

A structure reaches as far as its footprint, through data and not by reading tiles. Every placement is decided from the seed alone (the plan's parts, or a plot's own generator) before any chunk asks. It is laid into letters once, and every chunk it touches stamps its own part. A placement never looks at tiles to choose its site. Where it must fit a biome, it asks pass 1, which is pure and cheap.

**What a tile consults.** The centre's chambers and passages (23 in every version-3 plan) are consulted by centre tiles only, as now: a tile outside the centre skips them by its zone. m12 adds no index. In m13 the plots are the index for the ring: a chunk consults the plots its rectangle touches, grown by `Plots.Reach`, which is at most four.

**Life by chunk.** `Generation` builds a dictionary of `plan.Spawns` and takes from it. Instead it asks `ChunkGen.Life(plan, chunk)`: the plan's spawns in that chunk in list order, then the biome's life in reading order. A chunk brought back is never made, so nothing is put in it twice. Chunks brought back by opening, and chunks made again after a lost region, behave as they do now. The dictionary and its `Remove` go away.

**Every part draws from a generator of its own.**
- The version-3 parts keep their numbers: 1 chambers, 2 the session's chance, 3 passages, 4 life.
- New parts are **named, not numbered**. A ring's turn comes from `Hash.Mix(seed, Hash.Text(zone.Name))`, so a zone added before it later moves nothing. The warp comes from `Hash.Text("warp")`, the first biome's structures from `"centre-sites"`, key places from `"keys"` and plots from `"plots"`.
- A rule in a table takes its salt from the table. Where none is given, the salt is `Hash.Text` of its **role name**, `biome.role` (for example `mossdeep.open`, `mossdeep.seam`, `cinderways.life.cinderback`), so a biome's rules never share a salt.
- `Hash.Text` is a new function in `Engine.Core/Core/Hash.cs`: FNV-1a, 32 bits, over a string's UTF-16 code units. It is never `string.GetHashCode`, which .NET changes from run to run. A test pins three of its values.
- A test collects every part number and salt and checks that none repeats.
- Noise salts are taken as `seed ^ salt` and generators as `Hash.Mix(seed, part)`, as they are now.

## 2. The biome map

### The shape: zones from the centre out

`Content/WorldShape.cs` holds the zones, one line each. A `Zone` (`Content/Zone.cs`) has a name, an inner and an outer radius in tiles, how many rounds a ring's sectors go round, and how many tiles before its outer edge it closes. `Zone` is used rather than "layer", which `TileLayer` and the collision `Layers` already use.

| Zone | Tiles from the centre | Chunks | Filled by | Edge |
| --- | --- | --- | --- | --- |
| centre | 0 – 96 | 6 | `hollows`, the first biome | exact (`Plan.Radius`); closes 3 tiles before it, as now |
| rimstone | 96 – 116 | to ~7¼ | `rimstone`: never open | inner edge exact; outer moved by the warp, at most 8 tiles, so the band is never thinner than 12 |
| ring | 116 – 320 | to 20 | `mossdeep` and `cinderways`, share 1 each, 2 rounds: four sectors A B A B, turned by the seed | both edges moved by at most 8 tiles; sector borders moved by at most 16 more |
| great wall | 320 – without end | — | `great-wall`: deeprock, never open, never dug | inner edge moved by at most 8 |

**Mapped onto the model** (§8.8 [model]: first biome 140, ring to 450, wall 450–520, pieces of 64). The first area's 96 is kept, so the rest scales by about 0.7. The model's 64-tile piece survives as the plot, the unit of planning. The 16-tile chunk stays the unit of making (decision 0019). Zones and sectors are in tiles, not tied to chunks or plots. Inside the wall the world is about 40 × 40 chunks, four region files. The radii, rounds and shares are numbers for the owner to judge by feel.

### A tile's biome, from the seed alone

`BiomeMap` belongs to the plan. `At(x, y)` works like this:

1. If x² + y² < 96² (in `long`), the tile is in the centre: no warp, no noise.
2. Otherwise the point is moved by a warp. The warp is two `Noise.Fbm` of 2 octaves at a wavelength of 64 tiles. Its vector is then **clamped to a length of `WorldShape.Warp` (8 tiles)** with `Math.Sqrt`, so "at most 8" is true in every direction, not 8 on each axis. The tile's zone is the first whose outer radius is beyond the moved point, and a tile at or past 96 is never in the centre. So the rimstone band is at least 12 tiles thick, and no ring tile lies past 328.
3. In a ring, the sector comes from the **bearing** of the moved point, rounded with `Math.Floor(v + 0.5)`. No `atan` may be used: `Math.Atan2` comes from each system's C library.
   - `Gen/Bearing.cs` gives a bearing in whole numbers from 0 to 65535, in long arithmetic: the quadrant by the signs, then `min·8192/max` within the octant.
   - The bearing never goes back as the true angle increases; the review checked 2,000,000 points. It is within 4.1° of the true angle.
   - A quarter turn adds exactly 16,384, so the game's four sectors are exact quarters, whatever the turn.
   - Each ring's turn is a whole number from 0 to 65535.
   - The slot is `((bearing − turn) & 0xFFFF) · rounds · Σshares >> 16`. Its biome follows the shares in table order.
   - **A border is where the biome changes, not where a slot ends**: with uneven shares, two slots of one biome side by side have no border between them.
   - Sector borders get a wobble of their own: a third noise field, added to the bearing.
4. **Bearings to tiles use the local slope.** A bearing unit is not the same angle everywhere: within an octant, the bearing runs 8192·(1 + t²) units a radian, where t = min/max. That is twice as many at a diagonal as at an axis. So the wobble and the blend are turned into bearing units by that exact factor and the radius, and they are their stated tiles (16 and 10) all round the ring.
5. `Bearing.Point(bearing, radius)` goes the other way: a direction vector from the octant, scaled with `Math.Sqrt`. It places key places, and finds a biome's middle and a band's border for `/go` and the art lab.

Only `+ − × ÷`, square root and floor are used, which IEEE makes exact (decision 0019). A test enforces it with an allow-list (§12).

### Edges and blends

- **Kinds switch at the moved line.** A tile's wall, ground, seam and patch are its own biome's. The painter already lays the stones of two kinds of wall among each other (decision 0022). Where grounds meet, the higher rank reaches into the lower (decision 0013). The eye sees a blend with no grit in generation.
- **Caves run on across a border.** Within 10 tiles of a sector border, `BiomeAt` gives the other biome and a weight toward it. Openness is a margin, threshold − field. The Cave pass opens where `(1 − w)·marginA + w·marginB > 0`. With w = 0 this is `marginA` exactly, and its sign is that of `field < threshold`. A cavern narrows into the other biome's tunnels instead of meeting a wall along the border.
- **Bands are solid.** The rimstone band and the great wall have no open rule, and Ways never opens them. The one exception is a gate's passage, which is marked as one that cuts a band (m13). Ring caves may meet a band's wall.

### The biome table

`Content/BiomeKind.cs` is a record, data only, naming other content by string. Its fields:

- **Name; Title** (what the player is shown; the owner names it); **Zone** (by name); **Share**.
- **Wall** and its ground. **Seam**: a second rock and its ground, with a `NoiseRule` (`Content/NoiseRule.cs`: scale, octaves, threshold, salt). The ground under a wall is that wall's own ground.
- **Ground**; **Patch**: a second ground with its own rule.
- **Open**: a `NoiseRule`; under the threshold is open. None means never open.
- **Pits**: a `NoiseRule`.
- **Loose**: `LooseRule[]` (`Content/LooseRule.cs`). Each rule names an object, the ground it lies on (or any), where it lies (beside a named wall, away from every wall, or anywhere), one in N, and a salt. A biome's **light** is what it lays loose that glows, together with its structures' torches; a biome with none is dark.
- **Life**: `LifeRule[]` (`Content/LifeRule.cs`): a creature by name, one in N open tiles, a salt.
- **Hollows** (m13): how many to a plot and how large. A hollow's "slate" means the biome's patch ground.

`Content/WorldTables.cs` bundles the zones, the biomes and the structures. `WorldTables.Game` is the game's own. `Plan(seed, tables = null)` takes it when none is given, so a test can make a world from tables of its own. The plan resolves every name to an id once (`Gen/BiomeRules.cs`) and throws with a sentence for a name that is not answered.

**The first biome.** `hollows` holds version 3's numbers. The formulas are copied as written: divide by the scale (`x / 17.0`), never multiply by its inverse; keep `Width / 2.0 + 0.35 + wander * 0.3` and `(VNoise − 0.5) * 2.2` exactly. Its numbers:
- earth walls on earth;
- stone seams at `Fbm(x / 17.0, y / 17.0, seed ^ 0x570E, 2) > 0.61`;
- slate patches at 13, above 0.64, salt 0x51A7;
- open below 0.36 at 11, 3 octaves, salt 0xCA7E;
- pits above 0.74 at 6, salt 0x9175;
- loose: roots on earth beside earth walls, 1 in 9, salt 0x2007; loose stones beside stone walls, 1 in 4, salt 0x570B; loose stones away from walls, 1 in 30, salt 0x51A8;
- the chambers' creatures stay the plan's.

Old worlds no longer open, so the first biome *may* change. Nothing in the pipeline needs it to, and keeping it lets the golden worlds guard steps 2–5. When it is changed on purpose, the version rises, and the first loop of decision 0037 must still hold over 600 seeds.

## 3. Structures (m13)

### The forms, all laid into letters

A `StructureKind` (`Content/StructureKind.cs`, form in `Content/StructureForm.cs`) is data. When placed, its form produces a **laid** rectangle of letters (`Gen/Laid.cs`). It is resolved once into cells, with a mask for `?`. Stamping is then one path for every form.

| Form | Defined by | Laid by, and its bound | First example |
| --- | --- | --- | --- |
| **Stamp** | rows of text; whether it may be turned and mirrored | `Gen/Forms/Stamp.cs`: one of eight turnings, chosen by its generator | **shrine**: a small torch-lit room with a slate pillar and loose stones |
| **Grown** | `GrownRule` (`Content/GrownRule.cs`): a grid of slots, the slot size, how many rooms and how large, light and life one in N rooms | `Gen/Forms/Grown.cs`: a walk over the slots from an entry slot, a room in each slot entered, a doorway to the room before, walls of the biome's rock. At most slots² steps. | **warren**, in `cinderways` |
| **Joined** | pieces (`Content/StructurePiece.cs`) with `+` doors on their edges, a weight, an entry flag | `Gen/Forms/Joined.cs`: from an entry piece, each open door is met by a piece with a facing door that overlaps nothing; unused doors become wall. At most 8 tries a door and 24 pieces. | **barrow**, in `mossdeep` |

**One table of letters** (`Gen/Letters.cs`; `TextMap` reads its fixed letters from it):

- **Fixed letters mean the same everywhere**: `#` stone wall, `e` earth wall, `.` earth ground, `,` stone ground, `%` rimstone wall, `;` rimstone ground, `t` torch, `f` fence, `r` roots, `o` and `O` loose stones, a space for a pit.
- The new kinds take lowercase letters: `k` mossrock (on loam), `j` loam, `b` basalt (on ash), `h` ash, `d` deeprock (on rimstone ground), `g` glowcap. Each is chosen only after a grep shows no test map uses it as a mark.
- **Letters relative to a biome** are uppercase and exist only when laying in a biome: `W` its wall, `S` its seam, `G` its ground, `P` its patch, `L` its light (its glowing loose object, else a torch), `C` its first creature.
- `+` is a door on the biome's ground, which passages join. `@` is where `/go` stands the player. `?` keeps what is there.
- A kind may add letters in its **Legend**, mapping a letter to tile names.

### Where they stand

- **The first biome's structures** (`Plan.cs`, part `"centre-sites"`). Two shrines, chosen by cost as §8.8 says: candidates on a jittered grid inside 88 tiles, a cost with a little `Hash2` noise, a stable sort. They keep 12 tiles from the start room, 3 from every chamber and passage, and clear of each other. Each door is joined to the network by version 3's joining. That loop moves into `Gen/Joining.cs` unchanged, with what to avoid passed in (`Plan.CrossesStart` for the plan's own passages). This is what a player sees of structures in play now.
- **Key places** (`Plan.Keys.cs`) are fixed when the world is made, at random bearings along set distances (§8.8 [model]).
  - The **gate** is a stamped mouth at the centre's edge, turned to face out, with a seal of rimstone across its way out.
  - A passage inward from its inner door is joined to the nearest chamber.
  - A passage outward runs on the bearing through the rimstone band to 12 tiles into the ring. It is the one kind of way that cuts a band, and it never enters the great wall.
  - There are two gates, at least 120° apart. The hall of each lies within 100 tiles of the centre, so it falls inside the golden area.
- **Plots** (`Gen/Plots.cs`) plan the ring. A plot's generator is `Mulberry32(Hash.Bits(px, py, Hash.Mix(seed, Hash.Text("plots"))))`.
  - Each kind allowed in the biome at the plot's centre is a candidate one plot in N, by a hash of its own. It is laid by its own generator (the seed, its name's hash, the plot), which gives its size, and then it is given a place.
  - Candidates are sorted by cost, stably, and taken while they fit. A candidate fits if every tile of its edge is in an allowed biome (pass 1), it lies inside the plot by 4 tiles, and it overlaps nothing taken and no key place.
  - The biome's hollows are added.
  - Each shared edge between two ring plots has a **door** at a place hashed from the edge, so both plots agree on it. It is used if both sides are ring ground.
  - The plot joins its hollows, its structures' doors, its edge doors and any gate end in it, nearest first (`Joining`), with bends kept inside it.
  - So **a plot's things never leave it by more than `Plots.Reach`** (4 tiles), and plots agree on nothing but their shared doors. A structure larger than a plot can hold (56 tiles) must be a key place.

**The same whichever chunk is made first.**
- Placements come from the seed and the plot alone, and the letters from the structure's own generator. A chunk only reads them.
- The plot cache is an instance's, never static (`LayersTests.NothingStaticChangesAfterStartUp`), and is never iterated to decide anything. A test compares plots asked in two orders, of two plans.
- **Nothing about when a chunk enters depends on the cache.** The cache is not saved. If a chunk waited for its plot to be planned, a world saved and loaded (empty cache) would make chunks on other ticks than one played straight through (full cache). Its creatures would then step differently, and `SavingTests.SavedLoadedAndPlayedOnIsPlayedStraightThrough` would fail. So plots are planned ahead, a few a tick, and never waited for (§6).

**The lists in the world.** Decision 0019 put generation's lists in the plan, and that is kept.
- `Plan.Placed` holds key places and the first biome's structures.
- `Plan.PlacedIn(x0, y0, x1, y1)` adds those of the plots the rectangle touches, in a stable order.
- A list says what generation placed. **What is there now is read from the tiles** (§5, `/go` and `/find`). The player may have built or dug there, and a region that was lost may have been made again.

## 4. What is saved; versions; worlds of other versions

**Worlds of another version are refused on the title** (the owner's word):

- **Format.** `WorldJson.Format` rises to 2 at m12's first step. In format 2, `begunWith` (already written) is required.
- **When a world is refused.** It opens only if its format is 2 and its `begunWith` is this build's `Plan.GenVersion`. Otherwise `WorldJson.Read` throws `NotSupportedException`, saying "earlier" or "later". The world is refused:
  - an earlier one (format 1, or a lower generation): "The world 'name' was made by an earlier version of the game, and cannot be opened. Begin a new world.";
  - a later one: "… by a later version …".
- **What happens to it.** `SavedGame.Opening` turns that exception into `WorldUnavailableException`, so the title stays and says why, as decision 0038 does for a world held elsewhere. The lock is let go of. Nothing is written, nothing is set aside, no `.bak` is read in its place (`Storage.Read` passes `NotSupportedException` through), no new world is begun in or beside its folder, and the settings are left alone.
- **Later worlds too.** Today a world of a later format begins a new world beside it (decision 0024). It goes the same way as an earlier one, so there is one rule for both. The same goes for a region file of a later format (`Sweep`). This is recorded in decision 0050.
- **Older builds.** They see format 2 as later and leave the world as it is, by their own rule. So an m12 world is never damaged by opening it in an older build.

**Nothing else new is saved.** "Derive, don't store" (§8.9):
- the plan is made again from the seed, and plots when asked;
- a biome is worked out from the place;
- creatures put in a chunk at its making are saved with it, as now;
- the region format does not change, and new tiles are mapped by name;
- `Chunk.MadeBy` stays in every record. Today it always equals the world's `begunWith`. It keeps open the guide's §8.9 design, keeping worlds across versions, for when the owner wants worlds to outlive updates. That would be a decision of its own, relaxing the rule above.

**Version numbers come from ranges, so that two generators never share one.**
- Decision 0037's lesson stands: CI publishes a build at every push, and the owner plays them.
- m12 uses 4–19 and m13 starts at 20.
- Each push that changes what generation makes takes the next number in its range, review fixes included.
- `GenTests`' failure message says so, along with how to pin the golden worlds again.
- When m12 merges, its last number is final. m13's numbers never fall in m12's range, so a world begun by a preview of either build is refused by the other.

## 5. The edge of the world, and reaching places

**Recommended: no edge in the machinery, an edge in the content, the great wall, endless in this version.**

- **The machinery has none.** Chunks are a dictionary by place and region files are by place. Sums are in `long` or `double`. The biome map is a function of any tile, and plots are planned when asked.
- **The content stops at the great wall**, 320 tiles out, in a rock nothing can dig. Why:
  - Only two ring biomes are in scope, and outer sectors of them again would be filler that every world walked into would keep.
  - The world stays closed by the game's own rules (decision 0019), not by an invisible edge.
  - The region files a session holds stay a handful; decision 0024 noted an endless world wants them trimmed.
  - Tests can walk the whole world.
- **Reach.** From the farthest open ground of the ring (328, with the warp clamped), generation reaches 63 tiles on each axis (`(Generation.Around + 1) · 16 − 1`), about 89 diagonally, so to about 418. Outer biomes that one day begin past 440 would never have been made from the ring. A test keeps that arithmetic from the code's own constants. The walk asserts that no chunk is made past it.
- **Rejected:** endless outer sectors now; a hard edge where chunks stop (a black cut, not the model's world); a great wall of rimstone, which the next pick, rimstone's key, would dig.

**`/go` and `/find` read the tiles.**

`/go` (`Commands.Go.cs`) takes a biome, a structure kind, `gate` or `start`:
1. **Bands are refused.** A biome with no open rule gets "The great wall is solid rock: there is nowhere to stand."
2. **The target.** It is the plan's place (a biome's middle by `Bearing.Point`, a placement's `@`, the gate's hall, the player's waking place). For a biome, the target is first moved to the nearest tile that generation would make open, searching at most 32 tiles with `ChunkGen.Tile`.
3. **A held region file is refused.** Before anything is made, it asks the keeper whether any of the 3 × 3 chunks round the target waits on a file that cannot be read just now: `IChunkKeeper.WaitsFor(cx, cy)`, a question that changes nothing (`KeptAside` always says no). If one does, it is refused ("That part of the world cannot be read just now"), and nothing changes.
4. **The move.** It stands the player there, and the world round them is made whole by `Generation.EnsureAround`, the one way a jump is made today.
5. **Where the player lands.** It reads the world (`Collision`, feet) for the nearest open tile within 24, ties by row then column, as `/find` breaks them. If there is none (the player has walled it in), it says so; the chunks made stay as any made chunk does. It draws no chance.

`/find` names the nearest place of a biome or a structure. Of a listed place in the loaded world, it says when the tiles there are not what the list says. Commands plan at most the plots within 2 plots of the player (25).

## 6. Costs, and the bound on a frame

**Today.** A chunk takes about a third of a millisecond (decision 0019).
- `Generation` makes the 3 × 3 next to the player at once, and 2 more a tick (`PerTick`).
- A new game makes 7 × 7 at once. So does opening, when the saved 3 × 3 is not whole (`SavedGame.cs`).
- Painting is the dear part: about 9 ms a chunk, spread as one strip a frame (`WorldRenderer.PaintAhead`).

**After:**
- The biome map adds 4 value-noise lookups and a bearing per tile outside the centre.
- The blend zone doubles one field.
- Laying copies cells.
- Expected: 0.3 to 0.6 ms a chunk.
- A plot is planned once for 16 chunks, in 0.2 to 0.5 ms; the forms' work is bounded (§3).
- `/go` makes 7 × 7 once (about 25 ms).
- `--overview` makes about 1,800 chunks offline, about a second.
- Glowcaps add still light stamps; a stamp is made when its chunk arrives and is kept.

**Main thread, not a worker.**
- The cost is small. The machine has two cores, and m11 adds an audio thread.
- Decision 0051 writes down how a worker would come later: a chunk asked for at tick T always enters at tick T + k. If the worker is late, the main thread makes it itself, with the same bits. So a worker changes how long the work takes, never when a chunk enters.
- The plot cache would then need a lock, or to be filled on the main thread.

**Planning plots ahead** (m13).
- When the player enters another chunk, `Generation` lists the chunks to make, as now. It then plans, at most 2 a tick, the plots those queued chunks will need, nearest first.
- A chunk whose turn comes is made in its turn whatever the cache holds. A plot not yet planned is planned then.
- The plots of the 3 × 3 were planned ahead while those chunks were queued, so while walking a tick plans at most 4 plots, counted.
- After a jump or an opening, the 3 × 3 may plan more, once.

**The bound.** Its shape is taken from `SavingTests.WalkingFarMakesAndSavesWithoutAHitch`: work is counted, which does not flake, and time has generous bounds.

While walking, a tick may:
- make or bring back the 3 × 3 and `PerTick` (2) more chunks;
- plan at most 4 plots;
- read at most one region file.

Each of these is counted. Generation never makes a chunk past 418 tiles from the centre, counted by a new `Generation.Farthest`.

The time bounds are:
- the median chunk in every biome, at most 2 ms;
- the slowest of 2,000 plots, at most 5 ms;
- a walking tick's mean, under 3 ms;
- 99 ticks in 100, under 25 ms.

A frame adds at most one strip of painting, and at most 12 light stamps made, both counted in the border film. A jump may make 7 × 7 at once, once.

## 7. The content that proves it (placeholder names, the owner's to choose)

| Biome | Zone | Rock and ground | Character | Light | Life |
| --- | --- | --- | --- | --- | --- |
| **hollows** (Clay Hollows) | centre | earth / clay, stone seams, slate patches | version 3's numbers | torches in every other chamber (the plan) | the plan's mossbacks |
| **rimstone** | band | rimstone | solid | — | — |
| **mossdeep** | ring | new **mossrock** wall on new **loam**; stone seams; earth patches | wide caverns (open below 0.42 at 16) | new **glowcap**, beside mossrock 1 in 14 | mossback, 1 in 500 open tiles |
| **cinderways** | ring | new **basalt** wall on new **ash**; stone seams; slate patches | narrow winding ways (below 0.33 at 7), more pits | none: the dark biome | new **cinderback** (a mossback with its own tints and numbers), 1 in 350 |
| **great-wall** | band | new **deeprock** wall (health 0: never dug) on rimstone ground | solid | — | — |

**New tiles** (ids 12–17):
- `loam` and `ash`: grounds, ranks 4 and 5, family earth.
- `mossrock-wall` (health 300, threshold 60) and `basalt-wall` (600, 110): family stone, dropping stone.
- `deeprock-wall`: family stone. It takes **a hue of its own**, a warm umber where rimstone is teal, at the rimstone wall's brightness, which already passes the art lab's rules. It is not pushed toward black.
- `glowcap`: an object that gives light, family **wood**, health 1, drops moss.

The families are ones m11's `TileSounds.ByFamily` answers (earth, stone, wood).

**New creature:** `cinderback`, a line in `Creatures`. `CreatureKind` gains `Figure` ("mossback"), the creature whose picture it wears. It is not called `Body`, beside every mob's `Body`. `CreatureArt` gains a palette by name. No new item.

**Structures (m13):** shrine (stamp; two in `hollows`, one plot in 6 of `mossdeep`), warren (grown; one plot in 3 of `cinderways`), barrow (joined; one plot in 4 of `mossdeep`), gate (key place; two).

Every number here is a starting value, the owner's to turn by feel.

## 8. What the art lab must paint

- **Each new kind, under every rule.** `Subjects.Ours` adds floor-loam, floor-ash, face-mossrock, face-basalt, face-deeprock, block-mossrock, block-basalt and block-deeprock, as `Shown`: held to the rules, with no pinned score moved. It adds the glowcap among the objects; the cinderback comes with the creature loop.
- **A border scene** in `Subjects.Stress`: every new wall and ground meeting each other and clay, slate and rimstone, written with the new fixed letters. This is where the owner sees a wall of one biome against another biome's ground.
- **A biome sheet**, new as `build/artlab/biomes.png` (`tools/ArtLab/Sheet.cs`):
  - each biome that can be stood in: a screen of real cave (30 × 17 tiles) at its middle for seed 1, painted by `Overview.Paint`, under a torch;
  - each band: a screen at its inner border;
  - a screen across each border: centre to rimstone, rimstone to ring, mossdeep to cinderways, ring to wall.
- **The rule from the table.** `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock` reads its pairs from `Biomes`. Each pair is **a wall over its own ground, the ground under it**, and each seam over its own ground, as CLAUDE.md words the rule. It does not pair a wall with every ground of its biome: an earth wall over slate ground fails all three of the rule's checks today, and that is approved art. `ArtTests.EveryKindOfTileHasItsLook` covers the new kinds by itself.
- **In play:** a GPU film at the mossdeep–cinderways border, to `build/shots/world/` and `docs/shots/world/`. The newest picture goes to `docs/shots/now/`.
- **m13:** each structure as placed for seed 1, in its biome; a shrine of the first biome; a gate's mouth.

## 9. Where the guide is improved, and why

- **§8.8 [new], "the plan, once ... the key sites and where their structures go."** Key places and the centre's few structures stay in the plan. Set pieces in the ring are planned by plot when first asked. A plan listing every structure grows with the world and must be whole before the first chunk.
- **§8.8 [model], pieces of 64 made within about 30 tiles.** Kept as the unit of planning. Making stays in chunks of 16 within 3 chunks (decision 0019).
- **§8.8 [model], a world with no edge.** In the machinery, yes. In the content, the great wall is endless for now (§5).
- **§8.8 [model] radii.** Scaled by about 0.7 from the first area's 96.
- **§8.8 [new], a chunk made on a worker and handed over.** Made exact: it is handed over at a fixed tick after asking, and made on the main thread if the worker is late. Not built now.
- **§8.9 [new], keep each chunk with its version so a change shapes only unseen ground.** The format keeps that (`MadeBy`), but for now a world opens only with the generation that began it, at the owner's word. Versions come from ranges so that one number never names two generators.
- **Not in the guide: blends between biomes.** New: kinds switch at a warped line, and openness blends across it.
- **Unmarked and kept:** sites by cost with a stable sort; a generator per part; golden worlds made again only with a raise.

## 10. One milestone or two, and where to branch from

**Two.** m12-world is the pipeline and the biomes; m13-structures is the structures.
- m12 changes the passes of generation and what a save's version means, and should be reviewed on its own.
- Structures sit on its passes, its letters and its biome map.
- The owner gets biomes to judge sooner.
- One review of this plan covers both.

The brief's "done when" divides as follows. Item 5 is replaced, at the owner's word, by "a world of another version is refused on the title, untouched".
- **m12** takes 1, 2 (with a border between biomes), 3 (a biome), 4, 5 as replaced, 6, 7 and 8 (biomes).
- **m13** takes 2 (a structure), 3 (a structure), and 6 and 8 again with structures.
- **m13** also adds its own: every structure whole with a way in, and gates at their bearings.

**Branch m12 from m11-sound, for the lead to decide.** CLAUDE.md says: "If the last pull request is still open, branch from it." m11-sound's is open. Both milestones touch `CreatureKind.cs` (m11's `Family`, m12's `Figure`), `GameSession.cs`, `tests/Support/Hands.cs` and `Play.cs`. And m11's `TileSounds.ByFamily` is what the new tiles' families must answer. Branching from m11-sound once its `Content` changes are pushed tests that at once. If the lead keeps `work-process` as the brief says, the reason goes in the board, and m12 is rebased when m11 merges.

## 11. Steps

Each step is about an hour and ends green, committed, pushed and logged.

### m12-world: the pipeline and the biomes

1. **Worlds of another version are refused.**
   - `WorldJson.Format` 2, with `begunWith` required.
   - The refusal through `NotSupportedException` and then `WorldUnavailableException`, for earlier and later worlds, and for later region files.
   - The title's sentence.
   - Tests: the files are unchanged byte for byte, nothing is set aside, no new world is begun, the settings are untouched, and nothing crashes.
   - `GenVersion` stays 3.
2. **Passes.**
   - Split `ChunkGen.Rock` and `Litter` into `Cell`, `Cave`, `Ways`, `Pits`, `Lay` and `Loose`, with the precedence of §1 as written.
   - Add `ChunkGen.Apron`, and `ChunkGen.Life` used by `Generation`.
   - The rule tests for torches (2,000 seeds) and the start room's rectangle (600).
   - Golden worlds and save hashes unchanged; version 3.
3. **The tables.**
   - Add `BiomeKind`, `NoiseRule`, `LooseRule`, `LifeRule`, `Zone`, `WorldShape`, `Biomes` and `WorldTables`; `Plan(seed, tables)`; `BiomeRules`; `Hash.Text` with its pinned values.
   - `hollows` and `rimstone` are lines in the table, rimstone without end. This is version 3.
   - The allow-list scan; the test that every part and salt is distinct.
   - Golden unchanged.
4. **The biome map.**
   - Add `Bearing`, the clamped warp, sectors, slope-scaled wobble and blend, and `BiomeAt`.
   - Test it with **test tables** made of existing kinds, including done-when 3 for a biome and uneven shares.
   - Version 3.
5. **Five new kinds.**
   - The tiles, their first looks held to the rules, their letters in `TextMap` and in the golden text, and the art rule's pairs.
   - No change to what is made; version 3.
6. **The ring and the great wall.**
   - `mossdeep`, `cinderways` and `great-wall` in the table. **Version 4.**
   - The golden area grows to 16 × 16 chunks (±128 tiles: the whole rimstone band and the ring's inner edge). Each seed adds a 6 × 6-chunk **border window**, where the ring's first sector border crosses its middle radius. Seeds 1 and 42 are kept in full as `border-*.txt`.
   - The rules test grows; the any-order test crosses borders.
7. **Life and light.**
   - The glowcap (tile, light, object art with its glow); the cinderback (`Figure`, palette).
   - The loose and life rules of the ring biomes. **Version 5.** Pin again.
8. **`/go` and `/find`.**
   - As in §5: bands refused; `IChunkKeeper.WaitsFor`; `EnsureAround`; the nearest open tile read from the world.
   - Tests of each refusal.
9. **The walk and the cost.**
   - `Generation.Farthest`; the walk through every biome and back; the cost test; the reach arithmetic.
   - Decision 0051.
10. **The overview is a map.**
    - `Game.Client/Rendering/WorldMap.cs`: a pixel to a tile out to 336 tiles, each tile in its kind's look.
    - `Game.Client/Ui/WorldMapView.cs` joins it with `Lettering` to write the biomes' titles. Rendering may not name Ui, and a map in play can use the view later.
    - `--overview` writes it. It needs the fonts beside the executable, which `UsesAssets` already copies.
    - Test and picture.
11. **The art round.**
    - Subjects, the border scene, the biome sheet.
    - Tune the five looks.
    - Pin and log (`docs/art/scores.json`, `log.md`).
12. **The film, and the docs.**
    - The GPU film at a border, bounding strips and light stamps a frame.
    - Decisions 0045–0051.
    - CLAUDE.md: version ranges; worlds of other versions refused; passes and apron; the rules of §1; biomes as table lines; `Bearing` and not `atan`; `Hash.Text` and not `GetHashCode`; the letters; `/go`.
    - `structure.md`: "Generation is passes over a tile"; "A biome is a line in a table; the world's shape is zones".
    - Roadmap, CHANGELOG, README.

### m13-structures (versions from 20)

1. **Laid letters and stamps.**
   - Add `StructureKind`, `StructureForm`, `Structures`, `Letters` (one table, `TextMap` reading it), `Laid`, `Forms/Stamp`, the laying half of pass 5, and `Joining`, extracted unchanged.
   - Two shrines in the first biome. **20.**
2. **Plots, without structures.**
   - Plots with their cache, hollows, edge doors and joining. Ways reads plots.
   - Planning ahead in `Generation`. **21.**
3. **Structures in plots.** Shrines in mossdeep; `PlacedIn`. **22.**
4. **Grown:** the warren in cinderways. **23.**
5. **Joined:** the barrow in mossdeep. **24.**
6. **Key places:** the gates: mouth, seal, the passages, the ring end joined by its plot. **25.**
7. **Definitions alone, and what lives in them.**
   - The done-when 3 test for a structure.
   - Creatures from `C` marks.
   - `/go` and `/find` for structures.
   - The map marks laid rectangles.
   - The golden area must hold a gate's hall and a shrine for every seed (asserted).
8. **Art, the walk, docs.**
   - Structure sheets; the film through a warren and a gate's mouth.
   - The walk visits each kind.
   - Decisions 0052–0054; docs.

(The numbers 20–25 assume no review fix changes generation in between. Each push that does takes the next number.)

## 12. Tests

Each is named for what is true.

**m12** (in `tests/Game/GenTests.cs` unless named otherwise):

1. `TheGoldenWorldsHaveTheHashesTheyWerePinnedAt`: the 16 × 16 area and the border window, 12 seeds. Its message names the version ranges and how to pin again.
2. `TwoGoldenWorldsAreTheSameTileForTile`: the area and the border window of seeds 1 and 42.
3. `ChunksComeOutTheSameInAnyOrder`: also a 10 × 10-chunk window across a sector border to the wall's face, shuffled. A chunk made by a second plan is the same chunk.
4. `AChunkMadeWholeIsItsTilesMadeOneByOne`: a chunk in every biome and on every kind of border.
5. `EveryPlannedTorchStands`: for seeds 1 to 2,000, `ChunkGen.Tile` at every torch of the plan gives a torch on open ground. This includes seed 92 at (0, 52) and seed 145 at (−36, −36).
6. `TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt`: 600 seeds. Every tile of the room's rectangle is its text, or, where the text says `?`, holds nothing loose.
7. `NothingInGenerationUsesMathsThatDiffersByMachine`: an allow-list. In `src/Game.Sim/Gen/**`, and in `Content`'s biome, zone and structure files, any member of `Math`, `MathF`, `double` or `float` fails, other than `Sqrt`, `Abs`, `Min`, `Max`, `Floor`, `Clamp`, `Sign` and constants such as `MaxValue`. So does `StableMath`.
8. `EveryPartOfGenerationDrawsFromAGeneratorOfItsOwn`: every part number and salt is distinct. `HashTests.TextHashesAreWhatTheyWerePinnedAt`: three values.
9. `BiomeTests.TheBearingIsWholeNumbersAndGoesRoundInOrder`:
    - 100,000 points sorted by `Math.Atan2` (a test may use it) never go back;
    - axes and diagonals are exact;
    - a quarter turn adds exactly 16,384.
10. `BiomeTests.TheBiomeMapIsTheSeedAlone`: two plans of a seed agree on 20,000 tiles; seed 2 turns the borders elsewhere.
11. `BiomeTests.EachBiomeHoldsItsShareOfItsRing`: the game's four sectors hold a quarter each, within sampling; a test table of shares 2:1 within 12 %.
12. `BiomeTests.TheZonesAreWhole`:
    - every tile under 96 is `hollows`;
    - every tile from 96 to 108 is `rimstone`;
    - ring tiles lie only between 108 and 328;
    - every tile past 328 is the great wall.

    The bounds come from the code's constants.
13. `BiomeTests.BordersWanderButNeverJump`:
    - round the middle of the ring, the biome changes only within warp + wobble + 1 (25 tiles) of an unmoved border;
    - between two neighbouring tiles it changes at most once;
    - with shares 2:1, no border lies where one biome's two slots meet.
14. `EveryGoldenWorldKeepsTheRulesAWorldMustKeep`:
    - the start room as written;
    - every chamber and creature of the centre reachable, as now;
    - the rimstone band is all rimstone wall;
    - every tile's wall and ground are its biome's;
    - each ring biome has open ground in the border window;
    - the great wall has none;
    - what lies loose follows its biome's rules.
15. `EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick`: 600 seeds, unchanged.
16. `ATestBiomeFromTheTableAloneAppearsWhereItsShareSays`: test tables add a biome of slate walls on rimstone ground to the ring. It holds its sector; with the game's tables it is nowhere.
17. `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock`: every wall and seam of the table over its own ground.
18. `PlayTests.EveryNameInTheTablesIsAnswered`: biome names too.
19. `LifeTests.WhatLivesInABiomeIsPutThereWhenItsChunkIsFirstMade`:
    - spawns stand on open ground of their biome;
    - the same chunk made twice gives the same spawns;
    - a chunk brought back gets none;
    - the plan's spawns come first, in list order.
20. `VersionTests.AWorldOfAnEarlierVersionIsRefusedOnTheTitle`: a world folder whose `world.json` is format 1 (written as text by the test), and one of format 2 whose `begunWith` is below `GenVersion`. Each, through `Running`:
    - the title stays and says the sentence;
    - every file is the same, byte for byte, with no `.unreadable` file, no `.bak` written, no new world folder;
    - the settings are unchanged;
    - nothing is thrown.
21. `VersionTests.AWorldOfALaterVersionIsRefusedTheSameWay`: format 3, `begunWith` above, and a later region file.
22. `VersionTests.AWorldSavedNowSaysItsVersion`: format 2, `begunWith` equal to `GenVersion`, and it opens again.
23. `BiomeTests.GenerationFromTheRingNeverReachesPast418`: the arithmetic of §5 from the code's constants.
24. `CommandTests.GoTakesThePlayerToABiomeAndBack`:
    - `/go mossdeep` lands on open mossdeep ground, the 3 × 3 there;
    - `/go start` comes back;
    - `/go great-wall` and `/go rimstone` are refused;
    - with a held region file, `/go` is refused and the session's hash is unchanged;
    - after the target is walled in by `SetTile`, `/go` lands on the nearest open tile or says there is none;
    - the random state is unchanged.
25. `CommandTests.FindNamesTheNearestPlaceOfABiome`.
26. `WorldWalkTests.WalkingThroughEveryBiomeAndBackSavesAndComesBackAsItWas`:
    - the route, by `StandAt` at walking speed: through the rimstone band as a gate's passage would go, then on open ring ground only, through mossdeep into cinderways, to a tile beside the great wall's face, and home;
    - a save every 240 ticks; closed and reopened at the far end;
    - every unchanged chunk equals `ChunkGen.Make` of a fresh plan;
    - the counted and timed bounds of §6;
    - `Generation.Farthest` at most 418.
27. `GenCostTests.AChunkCostsAboutTheSameInEveryBiome`: the median of 100 chunks a biome is at most 2 ms, printed.
28. `OverviewTests.TheMapShowsEveryBiome`: at each biome's middle, that biome's colours; the picture saved.
29. `BiomeFilmTests.ABorderIsPaintedAStripAFrameAtMost` (GPU):
    - `Hands`, `/go` to the border, a walk over it through open ground found by searching the tiles;
    - no frame paints more than one strip or makes more than 12 light stamps (`WorldRenderer.StampsMade`);
    - frames saved.
30. `ArtLabTests`: the rules hold for the new subjects; the sheets are written.

**m13** (in `tests/Game/StructureTests.cs` unless named otherwise):

31. `AStampIsLaidAsItIsWritten`: each of the eight turnings is the text turned or mirrored, with its doors.
32. `ALetterMeansOneThingWhereverItIsRead`:
    - fixed letters mean the same in `TextMap` and in laying;
    - a relative letter laid without a biome is refused with a sentence.
33. `AStructureAcrossChunksIsTheSameWhicheverChunkIsMadeFirst`: every placement in the golden area and window. Its chunks are made in five shuffled orders, and each equals its laid letters outside `?`.
34. `PlotsAreTheSeedAlone`: a plan asked plots in one order and a fresh plan in another give the same plots.
35. `AStructureKeepsToItsPlot`:
    - every placement plus `Plots.Reach` is inside its plot;
    - a chunk consults at most 4 plots;
    - a tile outside the centre consults no centre feature.
36. `PlanningAheadNeverChangesWhatHappens`: a session whose plot cache is emptied every tick (`Plan.ForgetPlots`, a seam for tests) has the same hash, tick for tick, as one played normally.
37. `WhileWalkingNoTickPlansMoreThanFourPlots`, and `NoPlotTakesLong`: the slowest of 2,000 plots at most 5 ms. The forms' tries and steps are within their bounds.
38. `AGrownWarrenIsWholeAndHasADoor`.
39. `JoinedPiecesMeetAtTheirDoorsAndNeverOverlap`.
40. `EveryStructureStandsWhereItsRulesSay`:
    - edge tiles in allowed biomes;
    - spacing kept;
    - clear of the start room, chambers and passages;
    - the first loop still holds over 600 seeds.
41. `GenTests.ATestStructureFromTheTableAloneIsPlacedAndLaid`: placed only in the test biome, and its chunks hold it.
42. `GenTests.EveryStructureHasAWayInThatCanBeWalked`, for seeds 1 and 42 over the whole world inside the wall:
    - every shrine of the first biome, from the start;
    - every ring structure, hollow and gate end, from a gate's ring end;
    - each gate's mouth, from the start.
43. `KeyPlaceTests.TheGatesStandAtTheirBearings`:
    - two gates, at least 120° apart;
    - each hall within 100 tiles of the centre;
    - each seal across its way out;
    - no gate passage through the start room or into the great wall.
44. `LifeTests.WhatAStructureHoldsIsPutThereOnce`.
45. `CommandTests.GoAndFindKnowStructures`: they read the tiles, and `/find` says when a listed shrine has been dug away.
46. Tests 1–6, 14, 26, 28 and 29 run again with structures.

## 13. Decision records

| No. | Title | What it decides | Milestone |
| --- | --- | --- | --- |
| 0045 | Generation in passes | passes 1–6 and Life; the order written out; reach and apron; never reading the world; the rules of §1 (torch, pit, start room, loose rules); what a tile consults | m12 |
| 0046 | Biomes are lines in a table | `BiomeKind`, `WorldTables`, names by string, salts by role name, `Hash.Text`; the first biome as version 3's numbers, free to change with a raise as long as the first loop holds | m12 |
| 0047 | The biome map | zones and radii; `Bearing` in whole numbers; sectors turned by the seed; the clamped warp; slope-scaled wobble and blend; kinds switch, caves blend; `--overview` as a map | m12 |
| 0048 | The edge of the world, and reaching places | no edge in the machinery, an endless great wall; the 418 reach; `/go` and `/find` read the tiles; `IChunkKeeper.WaitsFor` | m12 |
| 0049 | Life and light by biome | creatures from a chunk's tiles at its making; light as what a biome lays that glows; the dark biome; `Figure` | m12 |
| 0050 | Versions, and worlds of other versions | format 2 and `begunWith`; earlier and later worlds refused on the title, untouched (the owner's word; a change to 0024's "begin a new world beside a newer one"); `MadeBy` kept for later; version ranges | m12 |
| 0051 | What generation may cost | the main thread; the counted and timed bounds; `Generation.Farthest`; how a worker would hand over | m12 |
| 0052 | Structures are laid into letters | the three forms and their bounds; one table of letters; stamped by every chunk; the start room laid last | m13 |
| 0053 | Where structures stand: the plan and plots | centre sites by the plan; plots in the ring; doors on plot edges; a plot's things keep to it; planning ahead, never waiting, and why | m13 |
| 0054 | Gates | key places at bearings; the mouth, the seal and the passage that cuts a band; the seal and the next pick | m13 |

## 14. Risks

1. **Refactoring with an incomplete net.** In steps 2–5 the golden worlds hold twelve seeds, and the rule tests of §12 (5, 6) hold the precedence the goldens never meet. A step that cannot keep the goldens takes a version number instead of pinning under 3.
2. **The cost of plots.** It is bounded by planning ahead; the forms' work is bounded. After a jump, a tick may plan more, once.
3. **Uneven shares.** The game's quarters are exact. Shares that are not quarters are within about 12 %. If that matters, a table of integer arctangents written as numbers fixes it.
4. **Determinism across machines.** The allow-list; `Floor(v + 0.5)`, never `Math.Round`; `Hash.Text`, never `GetHashCode`. CI runs the golden worlds on Windows and Linux.
5. **Version churn.** Every step that changes generation refuses every world begun before it. The owner accepts that now. It goes in the pull request's "how to try it": begin a new world.
6. **Refusal paths.** `Storage.Read` must not take `NotSupportedException` for an unreadable file, or it would read the `.bak` and set the world aside. Tests 20–21 check the files byte for byte.
7. **m11-sound overlap.** m11 does not touch `Tiles.cs`. It adds `TileSounds`, `SoundNames`, `BodySounds`, `Cues` and `CreatureKind.Family`, and edits `GameSession.cs`, `Hands.cs` and `Play.cs`. The new tiles name families m11 answers, and §10 recommends branching from it.
8. **Letters.** New lowercase fixed letters must not be marks in any test map: grep first. The golden `Letter` table needs a letter per new combination; its test names any it lacks.
9. **Test time.** Whole-world tests (the walk, the map, walkability) take seconds. Keep them to seeds 1 and 42, and the twelve golden seeds to windows. The 2,000-seed torch test uses `ChunkGen.Tile` at single tiles, well under a second.
10. **Static state.** The plot cache and resolved rules are an instance's.
11. **The art round.** Five new looks under every rule. The dark biome may read as empty black, which is the owner's to judge. Deeprock must keep its hue, not drift toward black.
12. **The film.** Noise caves in m12 may give no open way over a border at seed 1. The film searches the tiles along the border, or takes another place on it.

## 15. What the owner judges

- **Each biome's look:** the terrain and biome sheets, the frames at a border in play, and in m13 each structure.
- **Names:** Clay Hollows, rimstone, mossdeep, cinderways, the great wall; mossrock, loam, basalt, ash, deeprock, glowcap, cinderback; shrine, warren, barrow, gate.
- **How big and how often, by feel:**
  - the ring's width and its four sectors;
  - the rimstone band;
  - how open each biome is;
  - glowcaps and creatures per tile;
  - structures per plot;
  - two gates, two shrines in the first biome.
- **Whether the world has an edge yet.** Recommended: the great wall, endless for now.
- **Whether the gates' seals open now** (a stone pick), or with the next pick as the roadmap has it. It is a one-letter change.
- **Worlds and versions.** Every change to generation now asks for a new world. If worlds should one day outlive updates, that is a decision the format already allows.
- **The overview map**, as a picture of a seed's world.

## 16. Changes after review

**The owner's word.** "I'm fine with older worlds no longer working! I will create new world!" Worlds of another version are refused on the title, untouched (§4, step 1, tests 20–22, decision 0050). Dropped:
- the old-world fixture and its tests;
- the seams analysis;
- the frozen version-3 identity of the first area;
- the pinned centre hash.

The first biome keeps version 3's numbers because nothing needs them changed; it is free to change with a raise. Since the centre no longer has to stay as it was, the first biome's shrines and the gates' mouths come back into it, so that structures are seen in play.

- **M1 (must).** It stands differently now. No world begun before m12 opens, so there is no seam to guard, and the frozen copy and the centre hash are dropped. The finding is still a fault of the pass table: a planned torch must stand. So the precedence is written into §1 as rules every world keeps:
  - a torch only where open after Ways;
  - a torch beats a pit, so torches are laid in pass 5, after Pits;
  - nothing loose anywhere in the start room's rectangle;
  - a loose rule wins when its condition and roll both pass.

  Tests 5 (2,000 seeds, through seeds 92 and 145) and 6 (600 seeds) hold them in every version.
- **S1.** Adopted. `WorldJson.Format` 2 at step 1. Older builds leave format-2 worlds alone by their own rule, and this build refuses other versions (§4).
- **S2.** Moot at the owner's word: worlds of other versions are refused, so there are no seams. The 181-tile figure is no longer used.
- **S3.** Adopted (§5):
  - `/go` refuses bands and refuses before anything is made when a region file is held (`IChunkKeeper.WaitsFor`);
  - it uses `EnsureAround` and lands on the nearest open tile read from the world;
  - `/find` says when tiles differ from the list;
  - the art lab paints bands at their borders, not their middles;
  - tests 24, 45.
- **S4.** Adopted: m12 uses 4–19 and m13 starts at 20, a number for each push that changes generation, review fixes included. `GenTests`' message says so. With worlds refused by generation, this also keeps a preview world from opening in the other milestone's build.
- **S5.** Moot at the owner's word: there is no old-world fixture. It is replaced by tests 20–22 of the refusal.
- **S6.** Adopted: the warp vector is clamped to 8 tiles with `Sqrt`. Test 12's bounds become 108 and 328, test 13's is warp + wobble + 1, and test 23 reads the code's constants (§2, §5).
- **S7.** Adopted: test 17 pairs each wall and seam with its own ground only, as CLAUDE.md words it. Walls against other grounds of their biome are shown in the border scene (§8).
- **S8.** Adopted in part. Step 2 is a pure split, and m12 has no index: a tile outside the centre skips the centre's 23 features by its zone, which costs nothing. In m13 there is no separate `FeatureIndex` either, against the review's "bring it in with plots": the plots are the ring's index, found by coordinates. A second index would be one more cache to keep equal to made fresh. Test 35 checks that no centre feature is consulted outside the centre, and at most 4 plots by a chunk.
- **S9.** Adopted in part:
  - the budget is enforced by planning ahead, at most 2 plots a tick, and is counted (test 37);
  - the forms' work is bounded (8 tries a door, 24 pieces, slots² steps);
  - the slowest plot is tested;
  - commands plan at most 25 plots.

  **Disagreed:** a chunk must not wait for its plots. The cache is not saved, so a waiting chunk would enter on another tick after loading, and saved, loaded and played on would differ from straight through. Test 36 holds it (§3, §6).
- **S10.** Adopted: an allow-list (test 7).
- **S11.** Adopted:
  - m12's step 4 is now steps 5 (kinds and looks) and 6 (ring and wall);
  - `/go` and `/find` (8) are apart from the walk and cost (9);
  - the art round (11) is apart from the film (12);
  - m13's plots are steps 2 (plots alone) and 3 (structures in plots).

  m12 has 12 steps and m13 has 8.
- **S12.** Adopted: the walk keeps to open ground in the ring, reaches the wall's face and not its rock, and `Generation.Farthest` is at most 418 (test 26).
- **S13.** Adopted as a recommendation to the lead: branch from m11-sound (§10). The glowcap's family is "wood".
- **N1.** Adopted: "condition and roll both pass" (§1, §2).
- **N2.** Adopted: the formulas are copied as written (§2).
- **N3.** Adopted:
  - salts by role name;
  - `Hash.Text` as FNV-1a over UTF-16 code units, three values pinned;
  - rings' turns from `Hash.Mix(seed, Hash.Text(zone))`;
  - new parts named, not numbered.
- **N4.** Adopted: bearings to tiles use the local slope, 8192·(1 + t²) a radian. The four sectors are exact quarters; risk 3 is narrowed to uneven shares.
- **N5.** Adopted: `/go` uses `EnsureAround`, with no second way. §6 is corrected: a new game and an opening without a whole 3 × 3 make 7 × 7.
- **N6.** Adopted: one table of letters. Fixed letters mean the same everywhere; relative letters are uppercase and only for laying. The loam/light clash is gone.
- **N7.** Adopted: `Figure` (not `Body`); `Zone` (not `WorldLayer`); the band is `rimstone`; the centre's edge is its "closing".
- **N8.** Adopted: deeprock takes a hue of its own at rimstone's brightness.
- **N9.** Adopted: risk 7 corrected.
- **N10.** Adopted: `Ui/WorldMapView` with `Lettering`; the fonts beside the executable (step 10).
- **N11.** Adopted: light stamps a frame bounded in the film (test 29).
- **N12.** Adopted: a border is where the biome changes; a hollow's "slate" is the biome's patch.

### Critical Files for Implementation
- /home/claude/dungeoncrawler/src/Game.Sim/Gen/ChunkGen.cs
- /home/claude/dungeoncrawler/src/Game.Sim/Gen/Plan.cs
- /home/claude/dungeoncrawler/src/Game.Sim/Sim/Generation.cs
- /home/claude/dungeoncrawler/src/Game.Sim/Saves/SavedGame.cs
- /home/claude/dungeoncrawler/tests/Game/GenTests.cs
