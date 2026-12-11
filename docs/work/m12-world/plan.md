# m12-world: the plan

Paths are relative to the repository root, `/home/claude/dungeoncrawler`, as the repository's docs write them. Nothing was changed, built or run to make this plan.

## In short

- **Generation becomes passes over a tile.** The order is written out in one place, as `GameSession.Step` writes out a tick. Every pass is a pure function of the seed, the plan and the place. A pass that reads past its tile says how far (its reach). A chunk works out the earlier passes over itself plus an apron of that reach, never reading the world. Structures look past a chunk only through the plan, whose placements come from the seed alone.
- **A biome is a line in a table** (`Content/Biomes.cs`), and the world's shape is a table of layers (`Content/WorldShape.cs`): the centre disc, the rim band, a ring cut into sectors that the seed turns, and the great wall. The first biome is the first area exactly as version 3 makes it. A test holds every tile inside 96 to the version-3 golden text, so worlds already begun have no seam in their first area.
- **Structures are laid into letters when placed, and every chunk stamps its own part.** They come in three forms: a stamp written as text, rooms grown by rules, and pieces joined at doors. Key places (gates through the rim) and the first biome's structures are planned once, by the plan. Ring structures are planned by plot, 64 tiles square, on demand. A plot's result is a pure function of the seed and the plot, and it is kept only as a cache.
- **The edge: recommended is a world without edge in its machinery but bounded in its content by the great wall**, endless in this version and undiggable. Nothing past it is made, so the outer sectors can come later without a seam in any world.
- **Two milestones, not one.** Cut after the pipeline and the biomes (m12-world: 10 steps, decisions 0045–0051), then structures (m13-structures: 7 steps, decisions 0052–0054). §10 says why.

---

## 1. The pipeline

### Two levels, and a third for planning

| Level | What it is | Made | File |
| --- | --- | --- | --- |
| **The plan** | Made once from the seed and the tables. It holds the version-3 parts (chambers, passages, torches, creatures), the turn of each ring's sectors, the key places, the first biome's structures and an index of features by chunk. | `new Plan(seed, tables)` at a new game and on opening (`WorldJson.Read`). It stays cheap: the 600-seed first-loop test makes 600 of them. | `Gen/Plan.cs` and partial files |
| **A plot** (m13) | The model's piece of 64 × 64 tiles, 4 × 4 chunks: the unit of **planning** in the ring. Its hollows, structures, passages and the doors on its edges. | When a chunk first asks for it. Kept in the plan as a cache. | `Gen/Plots.cs`, `Gen/Plot.cs` |
| **A chunk** | 16 × 16 tiles: the unit of **making**, storing, baking and saving (decision 0019 keeps one size for all four). | `ChunkGen.Make(plan, cx, cy)`, pure. | `Gen/ChunkGen.cs` |

### The passes

`ChunkGen.Cell(plan, x, y)` runs passes 1–5 for one tile, one line a pass, top to bottom. `ChunkGen.Make` runs them over the chunk and its apron, then runs pass 6. `ChunkGen.Tile` does the same for one tile, working its neighbours out again. A test already checks that the two agree (`AChunkMadeWholeIsItsTilesMadeOneByOne`). The stack of a tile as the passes build it is a small struct, `Gen/Cell.cs` (Ground, Wall, Object). That is the guide's "a cell holds a small stack of tiles".

| # | Pass (file) | Reads | Writes | Reach | Draws from |
| --- | --- | --- | --- | --- | --- |
| 1 | **Biome** (`Gen/BiomeMap.cs`) | the seed (each ring's turn, the warp), the shape table | the tile's layer and biome; near a sector border, the other biome and how far toward it (`Gen/BiomeAt.cs`) | 0 | plan part 5 (turns), part 6 (warp salt) |
| 2 | **Cave** (`Gen/Cave.cs`) | 1 at the tile; the biome's rules | the rock (wall and the ground under it, or the seam rock), the floor (ground or patch), whether the cave is open, and whether the tile is in a layer's closing edge | 0 | each biome's noise salts |
| 3 | **Ways** (`Gen/Ways.cs`) | 1–2 at the tile; the plan's chambers, passages and torches through the index; in m13 the plots' hollows and passages and the gates' passages | opened; "planned"; a slate chamber's floor; a planned torch | 0 | plan parts 1, 3, 4; one wander field for the whole world (version 3's) |
| 4 | **Pits** (`Gen/Pits.cs`) | 1–3 | a pit in the cave's own pockets, never across a planned way, never near the start | 0 | the biome's pit salt |
| 5 | **Lay** (`Gen/Lay.cs`, m13; in m12 only the start room) | the laid structures that cover the tile, from the plan and its plots; the start room last | every layer inside a laid footprint except where its letter is `?` | 0 | none at stamping: each structure's own generator ran when it was placed |
| 6 | **Loose** (`Gen/Loose.cs`) | 1–5 at the tile and its four neighbours | the object: litter, and lights that lie loose | **1** | each loose rule's salt |
| — | **Life** (`Gen/Life.cs`) | the chunk's finished tiles; the plan's spawns; m13 adds the marks of laid structures | the creatures put in a chunk when it is first made | within the chunk | each life rule's salt |

**How a pass looks past its chunk without breaking "the same in any order".** A pass never reads the world. Where it reads a neighbour, it reads the neighbour's earlier passes, worked out again by the same pure functions. `ChunkGen.Apron` is the greatest reach of any pass (1 today; Loose reads four neighbours). `Make` works out passes 1–5 over (16 + 2·Apron)², as it now works out `Rock` over 18 × 18. A later pass that needs two tiles raises `Apron` to 2, and nothing else changes. This is separate from the painter's two-tile reach (`TerrainPainter.Reads`), which reads the world that results.

A structure reaches as far as its footprint, and it does so through data, not by reading tiles. Every placement is decided from the seed alone (the plan's parts, or a plot's own generator) before any chunk asks. It is laid into letters once, and every chunk it touches asks the plan "what is laid over me?" and stamps its own part. So the first chunk made and the last get the same answer. A placement never looks at tiles to choose its site. Where it must fit a biome, it asks pass 1, which is pure and cheap. This rules out a circle in which the plan depends on chunks.

**The index** (`Gen/FeatureIndex.cs`, built in the plan's constructor). Today `ChunkGen.Rock` tests every tile against every chamber and passage, which grows with the plan. The index lists, for each chunk, the features whose reach touches that chunk or its apron, in the plan's list order. The bounds use each feature's radius or half-width plus the wander's largest value, 1.1. Opening is "any feature opens it", and a slate chamber's floor is "any slate chamber", so a list in the same order gives the same bits. A test compares the indexed results with a search of every feature. Plot features are found by plot (m13), so a chunk consults at most the four plots that its rectangle touches, grown by `Plots.Reach`.

**Life by chunk.** `Generation` builds a dictionary of `plan.Spawns` and takes from it when it makes a chunk. Instead it asks `ChunkGen.Life(plan, chunk)`: the plan's spawns in that chunk in list order (exactly today's order), then the biome's life in reading order. A chunk brought back is never made, so nothing is put in it twice. The dictionary and its `Remove` on bringing back go away.

**Every part draws from a generator of its own.** The version-3 parts keep their numbers: 1 chambers, 2 the session's chance, 3 passages, 4 life. New parts take 5 (turns of sectors), 6 (the warp's salt), 7 (the first biome's structures, m13), 8 (key places, m13) and 9 (plots, m13). A rule in a table (a biome's noise, a loose rule, a life rule, a structure kind) takes its salt from the table. Where none is given, the salt is `Hash.Text(name)`: a new FNV-1a hash of a name in `Engine.Core/Core/Hash.cs`, never `string.GetHashCode`, which .NET changes from run to run. So adding a line to a table moves no other line's numbers. A test collects every part number and salt and checks that none repeats. Noise salts are taken as `seed ^ salt`, and generators as `Hash.Mix(seed, part)`, as they are now.

## 2. The biome map

### The shape: layers from the centre out

`Content/WorldShape.cs` holds the layers, one line each. A `WorldLayer` (`Content/WorldLayer.cs`) has a name, an inner and an outer radius in tiles, how many rounds a ring's sectors go round, and how many tiles before its outer edge it closes in.

| Layer | Tiles from the centre | Chunks | Filled by | Edge |
| --- | --- | --- | --- | --- |
| centre | 0 – 96 | 6 | `hollows`, the first biome | exact: version 3's `Plan.Radius`; closes in 3 tiles before it, as now |
| rim | 96 – 116 | to ~7¼ | `rim`: rimstone, never open | inner edge exact; outer moved by the warp, up to 8 tiles |
| ring | 116 – 320 | to 20 | `mossdeep` and `cinderways`, share 1 each, 2 rounds: four sectors A B A B, turned by the seed | both edges moved by up to 8; sector borders moved by up to 16 |
| great wall | 320 – without end | — | `great-wall`: deeprock, never open, never dug | inner edge moved by up to 8 |

**Mapped onto the model** (§8.8 [model]: first biome 140, ring to 450, wall 450–520, pieces of 64). The first area's 96 is fixed by every world already begun, so the rest scales by about 0.7. The model's 64-tile piece survives as the plot, the unit of planning. The 16-tile chunk stays the unit of making (decision 0019). Rings and sectors are in tiles, and are not tied to chunks or plots: a chunk can hold three biomes. Inside the wall the world is about 40 × 40 chunks, four region files (the first area is four now). The radii, rounds and shares are numbers for the owner to judge by feel.

### A tile's biome, from the seed alone

`BiomeMap` belongs to the plan and is made from the seed and the tables. `At(x, y)` works like this:

1. If x² + y² < 96² (in `long`, as now), the tile is in the centre: no warp, no noise, version 3's edge to the bit.
2. Otherwise the point is moved by a warp field: two `Noise.Fbm` of 2 octaves at a wavelength of 64 tiles, salt from part 6, scaled to `WorldShape.Warp` (8 tiles). Its layer is the first whose outer radius is beyond the moved point. A tile at or past 96 is never in the centre, whatever the warp. With 8 tiles of warp the rim is never thinner than about 9 tiles (a test checks).
3. In a ring, the sector comes from the **bearing** of the moved point (rounded with `Math.Floor(v + 0.5)`). Version 3 uses no `atan`, and neither may this, since `Math.Atan2` comes from each system's C library. `Gen/Bearing.cs` gives a bearing in whole numbers from 0 to 65535, in long arithmetic: the quadrant by the signs, then `min·8192/max` within the octant. It increases with the true angle, is exact on every machine, and is within about 4° of it. Each ring's turn is a draw from 0 to 65535 from part 5. The slot is `((bearing − turn) & 0xFFFF) · rounds · Σshares >> 16`, and its biome follows the shares in table order. Sector borders get their own wobble: a third noise field added to the bearing, scaled by the radius so that it is up to 16 tiles across.
4. `Bearing.Point(bearing, radius)` goes the other way: a direction vector from the octant, scaled with `Math.Sqrt`. It is for placing key places and finding a biome's middle.

Square root, `+ − × ÷` and floor are exact by IEEE, which is why decision 0019 allows them. No sine, cosine, power, `atan`, `exp` or `log` appears anywhere in `Gen`. 2π/65536 is written as a number.

### Edges and blends

- **Kinds switch at the moved line.** A tile's wall, ground, seam and patch are its own biome's. Where two kinds of wall meet, the painter already lays their stones among each other (decision 0022). Where two grounds meet, the higher rank reaches into the lower along the shared wobble (decision 0013). So the eye already sees a blend, with no gen-level grit (no `Hash` dither on an edge).
- **Caves run on across a border.** Within `Blend` tiles (10) of a sector border, `BiomeAt` gives the other biome and a weight toward it. Openness is decided by a margin, threshold − field, so the Cave pass opens where `(1 − w)·marginA + w·marginB > 0`. A cavern of one biome narrows into the tunnels of the other and is not cut by a wall along the border. Only the blend zone pays for both fields.
- **Bands are solid.** The rim and the great wall never open: their biomes have no open rule, and Ways refuses to open them. The one exception is a key place's passage that is marked as one that cuts (the gates, m13). Ring caves may meet a band's wall, and nothing needs to close in before it. The centre keeps version 3's three tiles of closing.

### The biome table

`Content/BiomeKind.cs` is a record, data only, naming other content by string as the tables do. Its fields:

- **Name, Title** (what the player is shown; the owner names it), **Layer** (by name) and **Share**.
- **Wall** and its ground, **Seam**: a second rock and its ground, with a `NoiseRule` (`Content/NoiseRule.cs`: scale, octaves, threshold, salt). The ground under a wall is the wall's own ground, as now.
- **Ground**, and **Patch**: a second ground with its own rule.
- **Open**: a `NoiseRule`; under the threshold is open. None means never open.
- **Pits**: a `NoiseRule`.
- **Loose**: `LooseRule[]` (`Content/LooseRule.cs`), the first match winning: an object; the ground it lies on (or any); where (beside a named wall, away from every wall, or anywhere); one in N; a salt. A biome's **light** is what it lays loose that glows (for instance glowcaps), together with its structures' torches. A biome with no light rule is dark, and the player's own small light is all there is.
- **Life**: `LifeRule[]` (`Content/LifeRule.cs`): a creature by name, one in N open tiles, a salt.
- **Hollows** (m13): how many to a plot and how large.
- **Salt**: 0 means it comes from the name.

`Content/WorldTables.cs` bundles the layers, biomes and structures. `WorldTables.Game` is the game's own set. `Plan(seed, tables = null)` takes the game's set when none is given, so a test can make a world from its own tables. The plan resolves every name to an id once (`Gen/BiomeRules.cs`) and throws with a sentence for a name not answered. `PlayTests.EveryNameInTheTablesIsAnswered` also covers the biome table.

**The first biome is version 3 in the table.** `hollows` holds exactly today's numbers:

- earth walls on earth;
- stone seams at `Fbm(x/17, y/17, seed ^ 0x570E, 2) > 0.61`;
- slate patches at 13, > 0.64, salt 0x51A7;
- open below 0.36 at 11, 3 octaves, salt 0xCA7E;
- pits above 0.74 at 6, salt 0x9175;
- loose rules: roots on earth beside earth walls, 1 in 9, salt 0x2007; loose stones beside stone walls, 1 in 4, salt 0x570B; loose stones away from walls, 1 in 30, salt 0x51A8;
- no life of its own: the chambers' creatures are the plan's.

Its layout (chambers, passages, torches) stays the plan's version-3 parts. Steps 1–3 keep `GenVersion` at 3, and the golden hashes must not move. That is the proof that the tables reproduce the code they replace.

## 3. Structures (m13)

### The forms, all laid into letters

A `StructureKind` (`Content/StructureKind.cs`, form in `Content/StructureForm.cs`) is data. When it is placed, its form produces a **laid** rectangle of letters (`Gen/Laid.cs`), resolved once into cells, with a mask for the letters that keep what is there (`?`). Stamping is then one path for every form.

| Form | Defined by | Laid by | First example |
| --- | --- | --- | --- |
| **Stamp** | rows of text, as `StartRoom.Map` is; whether it may be turned and mirrored | `Gen/Forms/Stamp.cs`: quarter turns and a mirror, chosen by its generator | **shrine**: a small torch-lit room with a slate pillar and loose stones, in `hollows` and `mossdeep` |
| **Grown** | `GrownRule` (`Content/GrownRule.cs`): a grid of slots, the slot size, how many rooms and how large, light and life one in N rooms | `Gen/Forms/Grown.cs`: a walk over the slots from an entry slot, carving a room in each slot it enters and a doorway between each room and the one before, walls of the biome's rock | **warren**, in `cinderways` |
| **Joined** | pieces (`Content/StructurePiece.cs`), each rows with `+` doors on its edges, a weight, and whether it is an entry | `Gen/Forms/Joined.cs`: from an entry piece, each open door is met by a piece with a door on the facing side that overlaps nothing and keeps within the most size; unused doors become wall | **barrow**, in `mossdeep` |

**The letters of a structure are the biome's own** (`Gen/Letters.cs`), so one stamp suits any biome:

- `#` the biome's wall, `s` its seam rock, `.` its ground, `,` its patch;
- `t` a torch, `l` the biome's light (its glowing loose object, else a torch), `f` a fence, `o` loose stones, `r` roots;
- `%` rimstone (the gates' seal), a space for a pit, `?` keep;
- `+` a door, on the biome's ground, which passages join;
- `@` where `/go` stands the player;
- `m` the biome's first creature.

Each kind may add letters in its **Legend**, mapping a letter to tile names. `TextMap`'s fixed letters stay for tests and the start room, which stays `StartRoom.cs`, laid last.

### Where they stand

- **Key places** (`Plan.Keys.cs`, part 8) are fixed when the world is made, at random bearings along set distances (§8.8 [model]). The **gate** is a stamped mouth at the rim's inner edge, turned to face out, with a seal of rimstone across it. A passage inward from its inner door is joined to the nearest chamber. A passage outward from its outer door runs on the bearing through the rim to 12 tiles into the ring. That passage is the one kind of way that cuts a band. Two gates stand at least 120° apart.
- **The first biome's structures** (`Plan.cs`, part 7) are chosen by cost, as §8.8 says: candidates on a jittered grid inside 88 tiles, a cost with a little `Hash2` noise, and a stable sort. They keep 12 tiles from the start room, 3 from every chamber and passage, and clear of each other. Each door is joined to the network by the version-3 joining. That loop moves to `Gen/Joining.cs` unchanged to the bit, with what to avoid passed in, `Plan.CrossesStart` for the plan's own passages.
- **Plots** (`Gen/Plots.cs`, part 9; each `Plot` is a record) plan the ring. A plot's generator is `Mulberry32(Hash.Bits(px, py, Hash.Mix(seed, PlotPart)))`.
  - Each kind of structure allowed in the biome at the plot's centre is a candidate one plot in N, by a hash of its own. It is laid by its own generator (seeded from the seed, its name's hash and the plot), so its size is known, and then given a place.
  - The candidates are sorted by cost, stably, and taken while they fit. A candidate fits if every tile of its edge is in an allowed biome (pass 1 alone), it is inside the plot by a margin of 4 tiles, and it overlaps nothing taken and no key place.
  - The biome's hollows are added (version 3's `Chamber` record).
  - Each shared edge between two plots of the ring has a **door** at a place hashed from the edge, so both plots agree on it. It is used if both sides are ring ground.
  - The plot joins its hollows, its structures' doors, its edge doors, and any gate end that falls in it, nearest first (`Joining`), with bends kept inside the plot.

  So **a plot's things never leave it by more than `Plots.Reach`** (4 tiles), and no two plots ever need to agree on anything but their shared door. A structure larger than a plot (56 tiles) must be a key place.

**The same whichever chunk is made first.** Placements come from the seed and the plot alone. The laid letters come from the structure's own generator. A chunk only reads them. The plan's cache of plots is a cache: an instance's, never static (`LayersTests.NothingStaticChangesAfterStartUp`), and never iterated to decide anything. A test asks plots in two orders, of two plans, and compares; this is "kept up to date equals made fresh". The Loose pass leaves laid tiles alone unless they are `?`, as it leaves the start room. Life adds the creatures of laid `m` marks after the plan's spawns.

**The lists in the world.** Decision 0019 put generation's lists in the plan, because the world is made in pieces and `Worlds` cannot name a chamber. That is kept. `Plan.Placed` holds the key places and the first biome's structures; `Plan.PlacedIn(x0, y0, x1, y1)` adds those of the plots the rectangle touches, in a stable order. `/find` and `/go` ask these and never search tiles.

## 4. What is saved, and what a raise of `GenVersion` does

**Nothing new is saved.** "Derive, don't store" (§8.9):

- The plan is made again from the seed on opening, as `WorldJson.Read` does now.
- Plots are planned again when asked.
- A biome is worked out from a tile's place.
- Creatures put in a chunk at its making are saved with the chunk, as now.
- `world.json` keeps `begunWith`.
- The region format does not change, and new tile kinds are mapped by name.
- When a structure has state of its own (a chest), it will be kept by its top-left tile (§8.3). None has any yet.

**Kept chunks keep their makers.** `Chunk.MadeBy` (a `u16` in `ChunkRecord`) is untouched.

**What a raise does to a world begun before it:**

- A chunk kept is brought back as it was, with its `MadeBy`, and is never made again.
- A chunk never made is made by the new version.
- The plan and its lists are the new version's. A list therefore says what this version places. A chunk made by an older version may not hold what the list says. A question whose answer must be true of the tiles reads the tiles.

**Seams:**

- **None in the centre.** The first biome is version 3 to the bit, held by a test against the version-3 text. In m13 only the footprints of new structures and their passages differ, and a structure whose chunks are partly old may be cut off at the chunk edge. That is accepted, as decision 0037 accepted it for its loose stones.
- **At the rim.** An old world keeps version 3's rimstone in every chunk it made out there, up to about 160 tiles from the centre. Its rim is thicker where it was walked. Rimstone cannot be dug, so nobody reaches that seam until the next pick.

**A version names one generator** (decision 0037's lesson: CI publishes a build at every push). So every step that changes what generation makes raises `GenVersion` and pins the golden worlds again. m12 ends at 5, m13 at 10. Version numbers are free; two generators under one number are not.

## 5. The edge of the world

**Recommended: no edge in the machinery, an edge in the content, the great wall, endless in this version.**

- **The machinery has none, and nothing new adds one.** Chunks are a dictionary by place, region files are by place, sums are in `long` or `double`, and the biome map is a function of any tile. Plots are planned when asked, so the plan does not grow with the world.
- **The content stops at the great wall**, 320 tiles out, in a rock nothing can dig. Why:
  - Only two ring biomes are in scope. Outer sectors filled with them again would be filler, and every world that walked into it would keep it forever, because a made chunk is never made again.
  - It keeps decision 0019's rule that the world is closed by the game's own rules, not by an invisible edge.
  - It keeps the region files that the session holds to a handful. Decision 0024 noted that an endless world wants them trimmed; that can wait.
  - Tests can walk the whole world.
  - It costs the later outer biomes nothing. From the farthest open ground of the ring (320 + 8), generation reaches at most `(Generation.Around + 1) · 16 − 1 = 63` tiles on each axis, about 89 tiles diagonally, so to about 418. A later version that begins the outer sectors past 440 joins every world, old or new, with no seam. A test holds that arithmetic, so a change to `Around` or to the radii says what it breaks.
- **Rejected:** endless outer sectors now (above); a hard edge where chunks stop (a body is stopped where no chunk is, but the player would see a black cut, and that is not the model's world); and making the great wall of rimstone (the next pick, rimstone's key, would then dig into the wall and make what lies beyond in today's version).
- **How the owner gets past the rimstone now:** `/go`, a console command (m12 step 7). Gates come in m13. Their seals open with the next pick, unless the owner wants them open now (§15).

## 6. Costs, and the bound on a frame

**Today.** A chunk takes about a third of a millisecond (decision 0019). `Generation` makes the 3 × 3 chunks next to the player at once and 2 more a tick (`PerTick`). Painting is the dear part: about 9 ms a chunk, spread as one strip of four rows a frame (`WorldRenderer.PaintAhead`).

**After:**
- The index takes the chamber and passage loops from every tile down to the few features near the chunk.
- The biome map adds 4 value-noise lookups and a bearing per tile outside the centre.
- The blend zone doubles one field.
- Laying copies cells.
- Expected: 0.3 to 0.6 ms a chunk.
- A plot is planned once for its 16 chunks, about 0.2 to 0.5 ms, and a chunk may be the first to ask up to four.
- Opening or `/go` makes the 3 × 3 at once (about 5 ms).
- `--overview` makes about 1,800 chunks offline, about a second.

**Main thread, not a worker.** The cost is small. The machine has two cores, and m11 adds an audio thread. A worker needs a handover rule to keep determinism, which is written into decision 0051 for later: a chunk asked for at tick T always enters at tick T + k. If the worker is not done by then, the main thread makes it itself, which gives the same bits. A worker then changes only how long the work takes, never when a chunk enters. The plot cache would need a lock or to be filled on the main thread.

**The bound.** Its shape is taken from `SavingTests.WalkingFarMakesAndSavesWithoutAHitch`: work is counted, which does not flake, and time has generous bounds. While walking, a tick may:
- make or bring back at most the 3 × 3 ring next to the player and `PerTick` (2) more chunks, counted;
- plan at most 4 plots, counted;
- read at most one region file, counted;
- consult at most 32 indexed features for any chunk, counted.

The time bounds are: the median chunk in every biome at most 2 ms; a walking tick's mean under 3 ms; 99 ticks in 100 under 25 ms. A frame adds painting of at most one strip, already counted by the film test. A jump (`/go`, opening) may make the 3 × 3 at once, once.

## 7. The content that proves it (placeholder names, the owner's to choose)

| Biome | Layer | Rock and ground | Character | Light | Life |
| --- | --- | --- | --- | --- | --- |
| **hollows** (Clay Hollows) | centre | earth / clay, stone seams, slate patches | version 3, unchanged | torches in every other chamber (the plan) | the plan's mossbacks |
| **rim** | band | rimstone | solid | — | — |
| **mossdeep** | ring | new **mossrock** wall on new **loam**; stone seams; earth patches | wide caverns (open below 0.42 at scale 16) | new **glowcap**, beside mossrock 1 in 14 | mossback, 1 in 500 open tiles |
| **cinderways** | ring | new **basalt** wall on new **ash**; stone seams; slate patches | narrow winding ways (below 0.33 at 7), more pits | none: the dark biome | new **cinderback** (a mossback with its own tints and numbers), 1 in 350 |
| **great-wall** | band | new **deeprock** wall (health 0: never dug) on rimstone ground | solid | — | — |

**New tiles** (ids 12–17):
- `loam` and `ash` (grounds, ranks 4 and 5, family earth);
- `mossrock-wall` (health 300, threshold 60) and `basalt-wall` (600, 110), both dropping stone, family stone;
- `deeprock-wall`;
- `glowcap` (an object that gives light, health 1, drops moss).

The families are ones m11's sound library answers. **New creature:** `cinderback`, a line in `Creatures`. `CreatureKind` gains `Body` ("mossback"), the figure it wears, and `CreatureArt` gains a palette by name. No new item.

**Structures (m13):** shrine (stamp, two in `hollows` and one plot in 6 of `mossdeep`), warren (grown, one plot in 3 of `cinderways`), barrow (joined, one plot in 4 of `mossdeep`), gate (key place, two). Every number here is a starting value, the owner's to turn by feel.

## 8. What the art lab must paint

- **Each new kind, under every rule.** `Subjects.Ours` adds floor-loam, floor-ash, face-mossrock, face-basalt, face-deeprock, block-mossrock, block-basalt and block-deeprock, as `Shown`: no reference is like them, so they are held to the rules and do not move pinned scores, as rimstone is now. It also adds the glowcap among the objects; the cinderback's three facings come with the creature loop.
- **A border scene** in `Subjects.Stress`: every new wall and ground meeting each other and clay, slate and rimstone. This needs `TextMap` letters for the new kinds. The proposed letters are `M` mossrock, `l` loam, `B` basalt, `a` ash, `D` deeprock and `g` glowcap. Check first that no test map uses them as marks.
- **A biome sheet**, new as `build/artlab/biomes.png` (`tools/ArtLab/Sheet.cs`):
  - for each biome of the table, a screen of real cave (30 × 17 tiles) at its middle for seed 1 (`BiomeMap.Middle`, then the nearest open tile by `ChunkGen.Tile`), painted by `Overview.Paint` and shown under a torch;
  - a screen across each border: centre to rim, rim to ring, mossdeep to cinderways, ring to wall.
- **The rules from the table:** `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock` reads its pairs from `Biomes` (each wall over every ground it stands on in its biome) and no longer from a list of three. `ArtTests.EveryKindOfTileHasItsLook` covers the new kinds by itself.
- **In play:** a GPU film at the mossdeep–cinderways border, to `build/shots/world/` and the pull request's `docs/shots/world/`. The newest picture is copied to `docs/shots/now/`.
- **m13:** each structure as placed for seed 1, painted in its biome, and the gate's mouth.

## 9. Where the guide is improved, and why

- **§8.8 [new], "the plan, once ... the key sites and where their structures go."** Key places stay in the plan. Set pieces are planned by plot when first asked. A plan listing every structure grows with the world and must be whole before the first chunk; plots keep the plan small and the world edgeless.
- **§8.8 [model], pieces of 64 made within about 30 tiles.** Kept as the unit of planning (the plot). Making stays in chunks of 16 within 3 chunks (decision 0019).
- **§8.8 [model], a world with no edge.** In the machinery, yes. In the content, the great wall is endless for now (§5).
- **§8.8 [model] radii.** Scaled by about 0.7, from the first area's 96, which worlds already begun fix.
- **§8.8 [new], "a chunk can be made on a worker and handed over at the start of a tick."** Made exact: handed over at a fixed tick after asking, made on the main thread if the worker is late. Otherwise play would depend on thread timing. It is not built now.
- **§8.9 [new], kept chunks with their version.** Added: a version names one generator, raised at every change that publishes.
- **Not in the guide: blends between biomes.** New: kinds switch at a warped line; openness blends across it (§2).
- **Unmarked and kept:** choosing sites by cost with a stable sort; a generator per part; golden worlds made again only with a raise.

## 10. One milestone or two

**Two.** m12-world carries the pipeline and the biomes; m13-structures carries the structures.

- m12 changes the layers of generation and what a save's version means. It should be reviewed on its own, with a diff a reviewer can hold.
- Structures sit on its Lay pass, its biome letters and its index, and are content machinery of their own.
- Each pull request stays under ten steps of review.
- The owner gets biomes to judge sooner, while structures are built.
- One review of this plan covers both.

The brief's "done when" divides as follows:

- **m12** takes 1, 2 (with a border between biomes), 3 (a biome), 4, 5, 6, 7 and 8 (biomes).
- **m13** takes 2 (a structure), 3 (a structure), and 6 and 8 again with structures.
- **m13** also adds its own: every structure whole with a way in, and gates on the rim.

## 11. Steps

Each step is about an hour and ends green, committed, pushed and logged.

### m12-world: the pipeline and the biomes

1. **Passes and the index.**
   - Split `ChunkGen.Rock` and `Litter` into `Cell`, `Cave`, `Ways`, `Pits` and `Loose`, with the start room last.
   - Add `ChunkGen.Apron` and `FeatureIndex`.
   - Add `ChunkGen.Life`, and have `Generation` use it, dropping its spawn dictionary.
   - Nothing that is made changes: `GenVersion` stays 3, and the golden worlds and save hashes must not move.
2. **The tables.**
   - Add `BiomeKind`, `NoiseRule`, `LooseRule`, `LifeRule`, `WorldLayer`, `WorldShape`, `Biomes` and `WorldTables`; `Plan(seed, tables)`; `BiomeRules`; `Hash.Text`.
   - `hollows` and `rim` are lines in the table. The layers are centre and rim, the rim without end, which is version 3.
   - Freeze `tests/Golden/world-{1,42}.txt` into `tests/Golden/v3/`.
   - Add the source scan for trigonometry and the test that every part and salt is distinct. Golden unchanged.
3. **The biome map.**
   - Add `Bearing`, the warp, sectors turned by the seed, the blend, and `BiomeAt`.
   - Test it with **test tables** made of existing kinds, including the brief's done-when 3 for a biome.
   - The game's own tables still have no ring, so nothing it makes changes.
4. **The ring and the great wall.**
   - Add the five new terrain kinds with first looks held to the rules; `TextMap` and golden letters.
   - `mossdeep`, `cinderways` and `great-wall` join the table.
   - **`GenVersion` 4.** The golden area grows to 16 × 16 chunks (±128 tiles: the whole rim and the ring's inner edge), and each seed adds a 6 × 6-chunk **border window** where the ring's first sector border crosses its middle radius. Seeds 1 and 42 are kept in full as `border-*.txt`.
   - The rules test grows by the biome rules. The any-order test crosses borders. The first-biome identity test is added.
5. **Life and light.**
   - Add the glowcap (tile, light, object art with its glow) and the cinderback (line, `Body`, palette).
   - Add the loose and life rules of the ring biomes. **`GenVersion` 5.** Pin again.
6. **Worlds already begun.**
   - Add `tests/Support/OldWorld.cs`: a world begun and walked to near the rim, its chunks rewritten through `SetTile` to the frozen version-3 text (rimstone past 96), `MadeBy` set to 3, then saved.
   - Add the tests of done-when 5, the deep-beyond-reach arithmetic, and decision 0050.
7. **Going there, and the walk.**
   - `/go` (`Commands.Go.cs`): a biome's middle place, or `start`. It stands the player and has `Generation` make the chunks next to them at once, through a new `Generation.Jumped()`. It draws no chance.
   - `/find` names biomes.
   - The walk through every biome and back, with saves; the cost test; decision 0051.
8. **The overview is a map.**
   - Add `Game.Client/Rendering/WorldMap.cs`: a pixel to a tile out to 336 tiles, each tile in its kind's look (`GroundLook.Tones[2]`, `WallLook.Mid`, an object's mark).
   - Biome titles are written on it by `Program` through `Lettering`, since Rendering may not name Ui. `--overview` writes it; `tools/check.sh`'s shot stays.
   - Test and picture.
9. **The art round.**
   - Subjects, the border scene, the biome sheet; tune the five looks.
   - Pin and log (`docs/art/scores.json`, `log.md`).
   - The GPU film at a border, with its frames.
10. **Docs.**
    - Decisions 0045–0051.
    - CLAUDE.md: the version, the passes and apron, biomes as table lines, `Bearing` and not `atan`, `Hash.Text` and not `GetHashCode`, the new letters, `/go`.
    - `structure.md`: "Generation is passes over a tile", "A biome is a line in a table; the world's shape is layers".
    - Roadmap, CHANGELOG, README.

### m13-structures

1. **Laid structures and stamps.**
   - Add `StructureKind`, `StructureForm`, `Structures`, `Letters`, `Laid`, `Forms/Stamp`, the Lay pass and `Joining`, the latter extracted unchanged to the bit.
   - The shrine in the first biome (part 7). **`GenVersion` 6.**
2. **Plots.**
   - Add `Plots` with their cache, hollows, edge doors, passages and `PlacedIn`.
   - The shrine in mossdeep plots. Ways reads plots. **7.**
3. **Grown:** the warren in cinderways. **8.**
4. **Joined:** the barrow in mossdeep. **9.**
5. **Key places:** the gates, with their passage that cuts the rim, the seal, and the ring end joined by its plot. **10.**
6. **Definitions alone, and what lives in them.**
   - The done-when 3 test for a structure.
   - Creatures from `m` marks.
   - `/go` and `/find` for structures.
   - The map marks laid rectangles.
   - The golden area must hold a gate and a shrine for every seed (asserted).
7. **Art, the walk, docs.**
   - Structure sheets, the film through a warren and a gate's mouth.
   - The walk visits a structure of each kind.
   - Decisions 0052–0054; docs.

## 12. Tests

Each is named for what is true.

**m12** (in `tests/Game/GenTests.cs` unless named otherwise):

1. `TheGoldenWorldsHaveTheHashesTheyWerePinnedAt`: the 16 × 16 area plus the border window, 12 seeds, version 5.
2. `TwoGoldenWorldsAreTheSameTileForTile`: the area and the border window of seeds 1 and 42.
3. `ChunksComeOutTheSameInAnyOrder`: also a 10 × 10-chunk window across a sector border and into the wall, shuffled. A chunk made by a second plan is the same chunk.
4. `AChunkMadeWholeIsItsTilesMadeOneByOne`: a chunk in every biome and on every kind of border.
5. `TheIndexGivesEveryFeatureThatReachesAChunk`: 50 seeds, 2,000 tiles each, the indexed Ways equal to a search of every feature.
6. `NothingInGenerationTakesASineACosineOrAPower`: reads `src/Game.Sim/Gen/**` for `Math.Sin|Cos|Tan|Atan|Pow|Exp|Log` and `StableMath`.
7. `EveryPartOfGenerationDrawsFromAGeneratorOfItsOwn`: every part number and every table salt is distinct.
8. `BiomeTests.TheBearingIsWholeNumbersAndGoesRoundInOrder`: 10,000 points sorted by `Math.Atan2` (a test may use it) have bearings that never go back; axes and diagonals are exact; the four quadrants are symmetric.
9. `BiomeTests.TheBiomeMapIsTheSeedAlone`: two plans of a seed agree on 20,000 tiles; seed 2 turns the borders elsewhere.
10. `BiomeTests.EachBiomeHoldsItsShareOfItsRing`: on a grid over the ring, each biome within 15 % of its share.
11. `BiomeTests.TheFirstBiomeIsTheDiscAndTheRimIsWhole`:
    - every tile under 96 is `hollows`;
    - every tile from 96 to 105 is `rim`;
    - no ring tile lies under 105 or past 328;
    - no tile past 336 is anything but the great wall.
12. `BiomeTests.BordersWanderButNeverJump`: round the middle of the ring, the biome changes only within 16 tiles of an unmoved border; between two neighbouring tiles it changes at most once.
13. `TheFirstBiomeIsTheFirstAreaAsVersionThreeMadeIt`: every tile under 96 matches `tests/Golden/v3/`. In m13 a tile under a laid footprint or one of its passages, with a margin of 1, is passed over.
14. `EveryGoldenWorldKeepsTheRulesAWorldMustKeep`:
    - the rim band is all rimstone wall, never open;
    - every tile's wall and ground are its biome's;
    - each ring biome has open ground in the border window;
    - the great wall has none;
    - what lies loose follows its biome's rules.
15. `EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick`: 600 seeds, unchanged.
16. `ATestBiomeFromTheTableAloneAppearsWhereItsShareSays`: test tables add a biome of slate walls on rimstone ground to the ring. Its sector holds its rock. With the game's tables it is nowhere.
17. `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock`: pairs from the table.
18. `PlayTests.EveryNameInTheTablesIsAnswered`: biome names too.
19. `LifeTests.WhatLivesInABiomeIsPutThereWhenItsChunkIsFirstMade`:
    - spawns stand on open ground of their own biome;
    - the same chunk made twice gives the same spawns;
    - a chunk brought back gets none;
    - the plan's spawns come first, in list order.
20. `OldWorldTests.AWorldBegunWithVersionThreeOpensAndPlaysOn`: saved, loaded and played on equals played straight through, by hash.
21. `OldWorldTests.WhatAnOldWorldKeepsStaysAsItWas`: after walking out to the ring and saving:
    - chunks with `MadeBy` 3 are as the version-3 text has them;
    - new chunks carry the current version;
    - reopened, both come back.
22. `BiomeTests.NothingBeyondTheDeepsEdgeIsMadeFromTheRing`: the arithmetic of §5 from `Generation.Around`, `Chunk.Size`, the ring's radius and the warp.
23. `WorldWalkTests.WalkingThroughEveryBiomeAndBackSavesAndComesBackAsItWas`:
    - the walk, by `StandAt` at walking speed: out through the rim into mossdeep, round into cinderways, out into the wall, home;
    - a save every 240 ticks; the world closed and reopened at the far end;
    - every unchanged chunk equals `ChunkGen.Make` of a fresh plan;
    - the counted and timed bounds of §6.
24. `GenCostTests.AChunkCostsAboutTheSameInEveryBiome`: the median of 100 chunks a biome at most 2 ms, printed; at most 32 features consulted for any chunk.
25. `CommandTests.GoTakesThePlayerToABiomeAndBack`:
    - `/go mossdeep` stands the player on open mossdeep ground, with the chunks next to them there that tick;
    - `/go start` brings them back;
    - `/go nowhere` is refused;
    - the random state is unchanged.
26. `CommandTests.FindNamesTheNearestPlaceOfABiome`.
27. `OverviewTests.TheMapShowsEveryBiome`: at each biome's middle the map has that biome's colours. The picture is saved.
28. `BiomeFilmTests.ABorderIsPaintedAStripAFrameAtMost` (GPU): `Hands`, `/go` to the border, a walk over it through open ground found by searching the tiles; frames saved.
29. `ArtLabTests`: the rules hold for the new subjects; the sheets are written.

**m13** (in `tests/Game/StructureTests.cs` unless named otherwise):

30. `AStampIsLaidAsItIsWritten`: each of the eight turnings is the text turned or mirrored, doors moved with it.
31. `AStructureAcrossChunksIsTheSameWhicheverChunkIsMadeFirst`: every placement in the golden window, its chunks in five shuffled orders, equal to its laid letters outside `?`.
32. `PlotsAreTheSeedAlone`: a plan asked plots in one order, and a fresh plan in another, give the same plots.
33. `AStructureKeepsToItsPlot`: every placement plus `Plots.Reach` is inside its plot; a chunk asks at most four plots.
34. `AGrownWarrenIsWholeAndHasADoor`: every room is reachable inside the laid letters; its door is on an edge.
35. `JoinedPiecesMeetAtTheirDoorsAndNeverOverlap`.
36. `EveryStructureStandsWhereItsRulesSay`:
    - every edge tile is in an allowed biome;
    - the spacing holds;
    - clear of the start room, the chambers and the passages.
37. `GenTests.ATestStructureFromTheTableAloneIsPlacedAndLaid`: test tables add a stamp to the test biome. It is placed only there, and its chunks hold it.
38. `GenTests.EveryStructureHasAWayInThatCanBeWalked`: seeds 1 and 42 over the whole world inside the wall, with the seals taken away (as the den's fence is now); every door, hollow and gate end is reachable from the start.
39. `KeyPlaceTests.TheGatesStandOnTheRimAtTheirBearings`:
    - two gates, at least 120° apart;
    - each seal inside the rim band;
    - no gate passage through the start room or the great wall.
40. `LifeTests.WhatAStructureHoldsIsPutThereOnce`.
41. `CommandTests.GoAndFindKnowStructures`.
42. Tests 1–4, 14, 23, 27 and 28 run again with structures.

## 13. Decision records

| No. | Title | What it decides | Milestone |
| --- | --- | --- | --- |
| 0045 | Generation in passes | passes 1–6 and Life; the order written out; reach and apron; never reading the world; the index by chunk; life by chunk | m12 |
| 0046 | Biomes are lines in a table, and the first area is the first biome | `BiomeKind`, `WorldTables`, names by string, salts by name; version 3 in the table, held by the frozen text | m12 |
| 0047 | The biome map | the layers and radii; `Bearing` in whole numbers; sectors turned by the seed; the warp; switching kinds and blending caves; `--overview` as a map | m12 |
| 0048 | The edge of the world | no edge in the machinery, an endless great wall in the content; the outer sectors past 440 later; `/go` and `/find` to reach places | m12 |
| 0049 | Life and light by biome | creatures from a chunk's tiles at its making; light is what a biome lays loose that glows; a dark biome; creatures that wear another's figure (`Body`) | m12 |
| 0050 | Generation versions and worlds already begun | a raise for every step that changes what is made; what a raise does; nothing new saved; the seams accepted | m12 |
| 0051 | What generation may cost | on the main thread; the counted and timed bounds; how a worker would hand over later | m12 |
| 0052 | Structures are laid into letters | the three forms; the biome's letters and the legend; stamped by every chunk; the start room laid last | m13 |
| 0053 | Where structures stand: the plan and plots | planned once in the centre, by plot in the ring; doors on plot edges; a plot's things keep to it; the cache equals made fresh | m13 |
| 0054 | Gates through the rim | key places at bearings; the passage that cuts a band; the seal and the next pick | m13 |

## 14. Risks

1. **Bit-for-bit refactoring.** Moving a sum, merging two `double` steps, or iterating features in another order moves bits. The golden worlds catch it, so steps 1–3 move in small changes with `tools/check.sh Gen` after each.
2. **The cost of plots.** A chunk can be first to ask four plots, about 2 ms at worst. It is counted (at most 4 plans a tick). If it is too much, `Generation` plans the plots of the next tick's chunks one a tick ahead.
3. **Pseudo-bearings are not uniform.** Shares are within about ±10 %. If the owner minds, a table of 1,025 integer arctangents written as numbers fixes it.
4. **Warp and the rim.** Too much warp would thin the rim to nothing; test 11 holds it at 9 tiles or more.
5. **Determinism across machines.** Only `+ − × ÷`, square root and floor; `Math.Round` is never used (use `Floor(v + 0.5)`); `string.GetHashCode` is never used. The JIT does not fuse multiply and add unless asked. CI runs the golden worlds on Windows and Linux.
6. **Many raises of the version** (4 to 10). Each re-pins the golden worlds; the builder follows CLAUDE.md's recipe every time.
7. **Clashes with m11-sound.** Both touch `Content` (`Tiles.cs`). New tiles must use the families m11's library answers, or its test that every named sound exists fails. m11's music by place may want a biome's song later, as a string field. Rebase m12 onto m11 when m11 merges.
8. **Letters.** New `TextMap` letters may already stand as marks in test maps (any letter not known is earth ground with a mark). Grep the tests before taking one. The golden `Letter` table needs a letter for each new combination; its test names any it lacks.
9. **Test time.** Whole-world tests (the walk, the map, walkability over the ring) take seconds each. Keep them to seeds 1 and 42, and the twelve seeds to windows.
10. **Static state.** The plot cache and resolved rules are an instance's. Tables of records with arrays must not be written after start-up (`LayersTests`).
11. **Old worlds' seams in m13.** Half a shrine or gate can stand where an old world's made chunks meet new ones. That is accepted and documented, as decision 0037 accepted it.
12. **The art round.** Five new looks must stand off their grounds, have hard edges and no outline. The dark biome may read as empty black, which is the owner's to judge; the glowcap's glow must not be pure white.
13. **The film.** Noise caves in m12 may give no open way across a border at seed 1. The film finds one by searching the tiles along the border, or takes another place on it.

## 15. What the owner judges

- **Each biome's look:** the art lab's terrain and biome sheets (floors, faces, blocks, a screen of each biome, each border) and the frames at a border in play. In m13, each structure.
- **Names:** Clay Hollows, the rim, mossdeep, cinderways, the great wall; mossrock, loam, basalt, ash, deeprock, glowcap, cinderback; shrine, warren, barrow, gate.
- **How big and how often, by feel:**
  - the ring's width (to 320) and its four sectors;
  - the rim's thickness;
  - how open each biome is;
  - glowcaps and creatures per tile;
  - structures per plot;
  - two gates.
- **Whether the world has an edge yet.** Recommended: the great wall, endless for now (§5).
- **Whether the gates' seals open now** (a stone pick), or with the next pick as the roadmap has it. It is a one-letter change.
- **The overview map**, as a picture of a seed's world.

### Critical Files for Implementation
- /home/claude/dungeoncrawler/src/Game.Sim/Gen/ChunkGen.cs
- /home/claude/dungeoncrawler/src/Game.Sim/Gen/Plan.cs
- /home/claude/dungeoncrawler/src/Game.Sim/Sim/Generation.cs
- /home/claude/dungeoncrawler/tests/Game/GenTests.cs
- /home/claude/dungeoncrawler/src/Game.Client/Art/Terrain/TerrainLooks.cs
