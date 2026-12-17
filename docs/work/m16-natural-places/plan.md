# m16-natural-places: the plan

Paths are relative to the repository root. The plan builds on:
- **m13-structures** with its fix round, which is uncommitted in `/home/claude/dc-m13-structures` today: `Gen/Clearing.cs`, `Laid.Hugs`, and `Joining.Join(…, opens, bounds, passages, roots, seek)`.
- **m14-living** at step 5 of 11 (`c0c4abb`). `PlaceName`, `BiomeKind.Song`, roaming creatures let go and fresh luck are still to come.
- **m15-growing**, not begun. Its shapes are taken from `docs/work/m14-living/plan.md` §6.
- **m11-sound**, which is not yet in m13's line.

Where a shape differs when m16 starts, the step that meets it adapts and says so in `progress.md`.

The owner's words this plan takes in (17 December 2026):
- "In addition to structures let's have some natural phenomenon occurring in their respective (or new) biomes! Eg an oasis, a cherry blossom forest, a meadow, a pond, etc."
- "While the game is 'underground' per se, some places like groves, meadows, etc. should almost feel like you got outside! And the above then maybe back 'under ground' feel! It's like a cohesive world containing it all!"
- Structures "can definitely be behind 'minable' walls from start … ideally they have some openness near opening and/or around them".

## In short

- **A natural place is a line of `Structures.cs`** in a fourth form, `StructureForm.Ringed`.
  - Its shape is a few round lobes. Its bands of ground run from the outline inwards. Things are strewn on a band by rule.
  - It is laid into letters like every form, so `Laid`, the `Lay` pass, plots, sites, clearings and joining place it with no new placing code.
- **Four places**, two kinds of feeling:
  - **Under the sky:** a broad meadow and a grove of blossom trees, both in mossdeep, and a small "skywell" (the oasis) in cinderways' ash.
  - **Underground:** a dark pond lit by its own lilies, in mossdeep. One pond and one meadow also stand in the first area.
- **"Almost outside" is one fact about ground**: `TileKind.Sky`, ground the roof has fallen away from. Everything else follows from the tiles:
  - the client's light field lays daylight on it, with no source and no shadow, dimmer and bluer near the opening's edge;
  - the existing bounce spills it three tiles into the cave;
  - soft rays are drawn at an opening's north rim;
  - the simulation takes sky ground for lit, so nothing of the dark comes there;
  - the tiles there sound of wind and birds;
  - the place's felt biome plays a brighter song in the cave song's relative major.
  - There is no second map and no loading. Walking out is the same systems running backwards.
- **Still water is ground that is an edge** (`TileKind.Edge`): feet stop at it as at a pit. The liquid layer stays empty for liquids that flow.
- **A place is felt** as a biome with no zone ("a biome of places"): never on the map, only felt from its own chunk. Its name shows, its song plays, and spawn lines name it.
- **Critters** are lines of `Spawns.cs` for two harmless kinds. The director must change in two small ways or a place stays empty: critters are counted apart from creatures, and a beat makes one try aimed at a chunk felt as a place.
- **Growth** uses m15's timers: flowers picked and blossoms gathered come back. One m15 rule is relaxed: a timed tile may block if what it becomes blocks alike.
- **16 steps**, decisions 0070–0076, generation version 60 (range 60–79). A cut after step 8 gives two pull requests if the lead wants them.

## 1. Under the sky: the heart of it

The fiction that keeps it one world: here and there the cave's roof has fallen in. Daylight comes down, grass and trees grow where it reaches, and the rock still stands all round. So an outdoor place is a pocket of day inside the same caves, drawn by the same painters, lit by the same light field and heard by the same soundscape.

| The lead's list | What does it | Where |
| --- | --- | --- |
| Broad and open | A meadow 30 to 47 tiles across and a grove 20 to 31, with no rock inside. A 16:9 window shows 30 × 17 tiles, so at the middle the screen is ground, not black. m13's `Laid.Hugs` opens the cave round it | §2, §9 |
| Bright, daylight from above | `TileKind.Sky` and `LightField.AddDaylight` | §4 |
| Openings to a sky | Rays at the north rim of every opening (`Lighter`), and the sky mirrored in spring water | §4.3, §3.1 |
| Grass, trees, flowers | New grounds and objects | §3 |
| Open-air sound | Ambient sound from the tiles near the listener, heard from its side before the place is seen | §7 |
| A sky-like tint | The daylight itself: warm in the open, cool blue under the rim, and the blue is what spills into the cave | §4.2 |
| Back underground | The reverse of each of the above (§4.4), and the pond, which is never under the sky | §4.4, §9 |

The art rules hold throughout:
- Daylight is part of the one light picture, multiplied over the ground in whole art pixels (guide §5.9).
- Nothing soft stands: rays and halos are painted pictures added with `Lighter`, as halos already are.
- The black of wall tops stays the unseen rock mass round the opening (style rules 3 and 7).
- No shader, no outline, no pure black in a thing.

The owner's reference set already holds a forest by day and a shore (`docs/art/style.md`: "The forest by day has none" of the black). So the art lab can read a meadow screen against them (§15, step 15).

## 2. How a natural place is defined and grown

### 2.1 The form

`Content/StructureForm.cs` gains `Ringed`. `StructureKind` gains `Ringed` (a `RingedRule?`), as it has `Grown`.

`Content/RingedRule.cs`, `RingBand.cs`, `RingStrewn.cs` (data only, one type to a file):

```csharp
public sealed record RingedRule
{
    public int Lobes { get; init; } = 3;         // round lobes its shape is made of; 1 is nearly a disc
    public int Smallest { get; init; } = 3;      // a lobe's radius, in tiles, drawn from Smallest to Largest
    public int Largest { get; init; } = 5;
    public int Strays { get; init; } = 2;        // how far a lobe's middle lies from the one before, across and down, at most
    public required RingBand[] Bands { get; init; }   // from the outline inwards; the last fills the middle
    public RingStrewn[] Strewn { get; init; } = [];   // what is strewn, in this order
    public int Ways { get; init; } = 1;          // doors on its edge: 1 or 2
}
public sealed record RingBand(char Letter, int Deep);   // a letter, and how many tiles deep the band is
public sealed record RingStrewn
{
    public required char Letter { get; init; }   // what is strewn (a letter that lays the same ground, with an object)
    public required char On { get; init; }       // on tiles of this band's letter
    public int OneIn { get; init; }              // one such tile in so many; 0 for none by chance
    public int Least { get; init; }              // or a count drawn from Least to Most
    public int Most { get; init; }               // with OneIn, the most of them; 0 for no bound
    public int Apart { get; init; }              // no two nearer than this, across or down; 2 or more for what blocks
}
```

`Gen/Forms/Ringed.cs`, `string[] Lay(StructureRule rule, Mulberry32 random)`, from the structure's own generator, in whole numbers only:

1. **Lobes.** The first is at (0, 0). Each next has its middle `Between(−Strays, Strays)` across and down from the one before, and a radius `Between(Smallest, Largest)`. `Strays` under `Smallest` keeps them overlapping (refused otherwise). Every number is drawn before anything is decided.
2. **Depth.** A tile is at depth over `t` if, for some lobe, `(2dx)² + (2dy)² < (2(r − t) + 1)²`. That is integers only, with no square root. A tile at depth over 0 is in the place. Band `k` takes the tiles whose depth lies in its span; the last band takes the rest.
3. **The rectangle** is the blob's bounding box and one tile of `?` all round.
4. **Strewn**, in table order, over the band's tiles in reading order.
   - With `OneIn`, a roll for every candidate tile, used or not, held to `Apart` and `Most`.
   - With `Least`/`Most`, a count is drawn and each is given up to 8 tries at a tile drawn among the candidates.
   - Nothing is strewn on the tile inside a door.
5. **Ways.** For each, a side of the box drawn by the generator (two ways take different sides). The blob's tile on that side nearest the side's middle is found, and the `?` tile outside it, on the box's edge, becomes `+`.
   - A door is on the edge and never at a corner (a box's corner is never beside a disc's extreme).
   - The door lies outside the place, so a meadow's grass is whole and no tile of the host's ground breaks its daylight.
6. **No `@`.** `Laid.Go` falls back to the rectangle's middle. `/go` already lands on the nearest tile the world has open now, which for a pond is its bank once water is no longer "open" (§3.1).

`StructureRules` gains `Ringed(kind)`, refusing with a sentence:
- no rule; `Lobes` under 1; `Smallest` under 2; `Largest` under `Smallest`; `Strays` not under `Smallest`;
- no bands; a band's `Deep` under 1 (but the last); a band or strewn letter that means nothing;
- an outermost band that does not lay ground feet can stand on (a wall, an edge or nothing);
- a strewn letter that lays another ground than its `On`;
- a strewn letter that lays an object that blocks, with `Apart` under 2 (so trees can never close a ring);
- `Ways` not 1 or 2.

`StructureRules.Across` (m13's fix round) answers `2·(Largest + (Lobes − 1)·Strays) + 3` for it, which must fit a plot (56).

### 2.2 Placed by m13's machinery, unchanged

- **Where:** `StructureSite`, as now. `Count` in the first area (`Plan.Sites.cs`, by cost). `OneIn` plots in the ring (`Plot.PlaceStructures`, by its own roll, cost and generator: `structures.<name>…`, so a kind added moves no other kind's draws).
- **The same whichever chunk is made first:** a `Laid` is resolved once from the seed and the plot. The `Lay` pass stamps every chunk's own part. `ChunkGen.Make` and `Tile` agree. Nothing is carried between chunks.
- **Open ground round it:** `Laid.Hugs` opens `Clearing.Around` (1.5 tiles, wandered) round everything it writes. `Clearing.Before` opens a blob and a lobe before its door.
- **Reached by walking, or by digging what the player can break:** the door's stub is joined to the plot's ways by `Joining.Join(…, roots: true)`. Where no bend goes clear it stands as a root of its own, behind the biome's rock. That rock is mossrock (threshold 60) or basalt (110), both broken by the stone pick (harm 140).
- **Nothing lies loose in it** (`Cell.Laid`). Pits under it are written over by its letters.
- **Laid.cs changes by nothing** but that a `Ringed` kind needs no `@`. `Laid.LettersOf` gains its case.

### 2.3 Letters

New fixed letters go into `Gen/Letters.cs`, after the grep CLAUDE.md asks for (a letter a test map uses as a mark is changed here, not there):

| Letter | Means | Letter | Means |
| --- | --- | --- | --- |
| `~` | still water | `=` | spring water |
| `:` | silt | `"` | grass |
| `'` | petalfall | `v` | flowers on grass |
| `u` | flower stems on grass | `z` | a blossom tree on petalfall |
| `n` | a bare tree on petalfall | `y` | reeds on silt |
| `q` | a pale lily on still water | `p` | a greatfern on grass |

Test maps (`TextMap`) and the golden text files use them too.

## 3. The new tiles, and how each is drawn

`Content/TileKind.cs` gains two fields for ground, with flat arrays in `Tiles` built once (`Tiles.IsEdge`, `Tiles.IsSky`, guide §8.3):
- `Edge`: ground no feet stand on. It stops feet and nothing else, as a pit does (guide §8.5).
- `Sky`: ground open to the sky (§4).

New lines of `Tiles.All`, appended after the last id of the base (m15's four come first). Names never change; titles are the owner's.

| Name | Layer | Family | Rules | What it is |
| --- | --- | --- | --- | --- |
| `still-water` | ground | water | `Edge`, rank 0 | the pond's water: dark, mossy, still |
| `spring-water` | ground | water | `Edge`, `Sky`, rank 0 | the skywell's pool: clear, the sky in it |
| `silt` | ground | earth | rank 6 | a pale wet bank |
| `grass` | ground | grass | `Sky`, rank 7 | sward that grows where the day falls |
| `petalfall` | ground | grass | `Sky`, rank 8 | grass strewn with fallen petals |
| `flowers` | object | leaf | flat, health 1, drops `bloom` 1–2, leaves `flower-stems` | a cluster of blooms |
| `flower-stems` | object | leaf | flat, health 1, drops nothing | what picking leaves; timed (§8) |
| `blossom-tree` | object | bough | blocks (not low), health 60, drops `blossom` 1–3, leaves `bare-tree` | a tree in bloom |
| `bare-tree` | object | bough | blocks (not low), health 0 | the same tree, gathered; timed (§8) |
| `reeds` | object | leaf | stands, blocks nothing, health 1 | tall reeds a figure walks through |
| `pale-lily` | object | leaf | flat, health 1, `Light` (reach 4, a pale blue-green) | the pond's light, on the water |
| `greatfern` | object | bough | blocks (not low), health 0 | the skywell's tree |

Items: `bloom` and `blossom` (`Items.cs`, an icon each in `ItemArt.cs`). They have no use yet and are not planted ("farming beyond m15's one plant" is out of scope).

What asks "is this a pit" now asks `Tiles.IsEdge` too:
- `Collision.At`: ground none or an edge gives `Layers.Edge`.
- `Building.CanPlace`: nothing is placed on water.
- `World.IsOpen`, and `ChunkGen.OpenNear`'s `Open`: `/go` never lands in water.
- `Commands.Spawn`, through `IsOpen`.

Every rule below is CLAUDE.md's:
- what stands has hard edges and a base line;
- nothing has an outline, and a thing ends in a darker shade of its own colour;
- no pure black in a thing;
- terrain is painted from its place in the world, reads no further than `TerrainPainter.Reads` (2), and repeats nowhere;
- colours come from ramps in `Palette.cs`;
- art is painted as in full light, with light from the upper left.

New ramps, each a material no ramp has: `Water` (plum-teal to pale green), `Spring` (deep turquoise to near white), `Silt`, `Blossom` (plum through rose to pale pink), `Bloom` (violet). Grass and leaves use `Leaf`; trunks use `Wood`.

### 3.1 Still water (ground, flat)

Water is a `GroundLook` like any ground. So everything generic already works: a wall's shadow on it (`Shadow`, `DeepShadow`), the floor run under a wall's edge (`UnderWall`), and the bank's curve. Water ranks lowest, so every ground beside it bulges over it by `Wobble.Bulge` with its own darker rim. The shoreline is a curve with no code of its own.

`GroundLook` gains `Water` (a `WaterLook?`: its tones by depth, its glint, its lip). Where it is set, `TerrainPainter.OpenTile` takes the pixel from a new `WaterColour`, in a new part `TerrainPainter.Water.cs`:
- **Depth** is the distance from the pixel to the nearest tile that is not water, within two tiles, measured through the same bulge as the bank. So no tile grid shows. It gives three tones: a wet dark line a pixel wide under the bank, pale shallows for two or three pixels, then the body.
- **The north bank shows its cut edge**, as a pit's north side does (`PitColour`'s idea, in the bank's `Edge` and `Shadow` tones, never `Void`). The bank stands above the water.
- **Glints** are its decals: short level strokes of its lightest tone, placed by the place's hash, on the body only. They are still: nothing moves, as the brief asks.
- **Still water** is dark and green, with few glints.
- **Spring water** is bright, with broad pale patches (the look's `Patches`) and more glints: the sky lying in it.

The `Root` table and `Distance` are widened to reach two tiles. `TerrainTests`' two tests of the painter (a place comes out the same whatever is painted with it; a change reaches no further than `Reads`) hold it.

### 3.2 Grass, petalfall and silt (ground, flat)

Each is a `GroundLook` in `TerrainLooks.cs`: tones, edge, shadows, grain, patches and decals.
- **Grass:** `Leaf` tones, a little more grain than loam. Its decals are tufts of two to four blades with light tips, a sprig, clover dots and a pebble, in most tiles (`DecalTiles` high, thick here and bare there by the density drift that is already there).
- **Petalfall:** grass's tones, with decals of petals in two `Blossom` tones, single and in small drifts.
- **Silt:** pale and fine, with ripple marks and a few pebbles.

No painter code is needed for these.

### 3.3 Flowers and stems (flat objects)

They are painted with the ground inside their own tile (`TerrainPainter.FlatObjects`), in no list of what stands.

**What is new: designs.** Today a flat kind has one picture, which would put the same cluster on every tile of a field and break style rule 4. `ObjectArt.Designs(kind)` says how many pictures a kind has:
- 1 for the kinds there are;
- 6 for flowers: three arrangements in white (`Bone`), gold and violet (`Bloom`), each with `Leaf` stems;
- 2 for stems.

A tile takes one by a hash of its place, from the half of the list that goes with its square of the chessboard, mirrored by another bit. This is `DetailOf`'s rule, so two tiles side by side never match.

`FlatRamps` gains `Leaf`, `Bloom`, `Blossom` and `Bone`, so a flower at a wall's foot steps down its own ramp in the shadow.

### 3.4 Trees, reeds and the greatfern (what stands)

Each is one picture with hard edges, every pixel wholly there or not (`ArtTests.WhatStandsHasHardEdges`), anchored at the middle of its trunk's foot, with a ground shadow (`ShadowWidth`).
- **Blossom tree:** about 26 wide and 34 high.
  - A leaning `Wood` trunk, and a crown of three or four uneven masses in `Blossom` tones.
  - Lit from the upper left; its edge a darker rose, never ink.
  - Three designs, chosen by the place and mirrored, so a grove is no row of copies.
  - Drawn at true size from a line of action, with no circles and no mirrored halves (guide §6).
- **Bare tree:** the same three trunks and boughs, with a few buds.
- **Greatfern:** about 22 by 26; a short scaled trunk and arching fronds in `Leaf`.
- **Reeds:** 12 by 18; blades and two seed heads. They block nothing, so a figure south of them is drawn over them and one north of them behind, by the base line alone.

`ObjectArt.Paint(kind, frame)` already takes a number. `WorldRenderer.ObjectFrame` gives it by the clock for a flame and, now, by the place for a kind with designs.

A tree is taller than a figure and hides one standing behind its crown. The owner judges that (§18).

### 3.5 Petals

- **Fallen:** petalfall's decals (§3.2). They are ground, not objects, so they are never in the way of building and cost nothing.
- **In the air:** the client's alone, nothing stored (guide §5.10, "animate from the clock").
  - `ObjectArt.Sheds(kind)` gives a blossom tree three petals.
  - Each is a hard-edged picture of 2 × 2 or 3 × 2 pixels in two `Blossom` tones.
  - Its place is a function of the clock and the tree's place: down from the crown with a side-to-side sway, in a loop of a few seconds, out of step with the next by a hash.
  - `WorldRenderer` adds them to the standing pass as it adds objects, so they are lit as the ground is and hidden behind what is nearer.
  - At most 3 quads a tree in view.

### 3.6 Light

- **Daylight** is §4.
- **The pale lily** is the pond's own light: a flat object that gives light.
  - `ChunkBaker.Bake` skips flat objects before it lists lights, so a flat light would light nothing today, while the simulation's census counts it. The fix lists a flat light in `Lights` and not in `Objects`.
  - The lily's bloom is its glow picture.
  - Its halo is placed by `ObjectArt.FlatSpot` and takes the colour and radius `ObjectArt.Halo(kind)` gives. The default is today's, so torches and glowcaps do not change.
- A pond holds four lilies at most (`Most`), so a place never asks for more than four light stamps.
- Trees give no light: the day lights them.

## 4. Daylight, the sky, and the way back underground

### 4.1 One fact in the simulation

`TileKind.Sky`. `Census.Lit(x, y)` answers yes at once for a tile whose ground is sky ground (O(1), from `Tiles.IsSky`). That amends decision 0061. So:
- every spawn line that wants the dark (every creature there is) never comes on sky ground;
- a critter line says `Light = SpawnLight.Any`.

Nothing else in the simulation knows of daylight. There is no hour yet, so day is constant. `Rendering/Daylight.cs` gives the strength in one place, for an hour to move later.

### 4.2 The light field

`Rendering/Daylight.cs` holds the numbers (the client's: how bright a place looks is the client's business). `LightField` gains `AddDaylight(double clock)`, called by `WorldRenderer.WorkOutLight` after the stamps and before `Finish`:

1. **Which tiles.** `LightField.Begin` reads each tile's ground as it reads its wall (the chunk is in hand) and notes sky ground.
2. **Depth under the opening.** A two-pass sweep over the field gives each sky tile its distance in tiles from the nearest tile that is not sky ground, capped at `Daylight.Deep` (3). Under the rim the sky is narrower.
3. **The light.** An open sky tile takes `Lerp(Daylight.Shade, Daylight.Sun, depth / Deep) × strength × drift`.
   - `Sun` is a warm white (about 255, 248, 226).
   - `Shade` is a cool sky blue at about a third of the strength.
   - `drift` is a slow field of noise over the place, moved by the clock (`1 − 0.14 × noise`, a wavelength of about 9 tiles, a third of a tile a second): cloud shadow passing over grass. It comes from the clock and the place, and nothing is stored.
   - A wall takes none, as with stamps. Its top and face are lit from the floor beside it, so the rock faces round a meadow stand in sun.
4. **`Finish` is unchanged.** The cap at 1, then the bounce: three steps at a half into darker open neighbours. That bounce is the spill of day into the cave mouth, and what spills is the rim's blue.

So the sky tint asked for is the light itself: warm where the sky is wide, blue where it is narrow, and blue on the cave floor outside. It lies in the one light picture, multiplied over the ground in whole art pixels. No overlay, no shader.

Two things keep it exact:
- The field's margin grows from 1 tile to 4, so depth and bounce at the view's edge are those of a wider view. The test: a tile's light is the same whichever view it is seen in.
- Daylight is no stamp, so `StampsMade` and the "still view makes none" test stand.

Cost: one more read a tile in `Begin`, two sweeps and one noise a sky tile, over about 44 × 31 tiles. No allocation.

### 4.3 The sky that is seen

The ceiling is never in the picture, so the sky shows by what it does:
- **Rays.** A sky tile whose north neighbour is not sky ground is on an opening's north rim.
  - `ChunkBaker` lists such tiles (`BakedChunk.Rays`, made from the tiles as `Lights` is).
  - One in three, by a hash, carries a ray: a soft slanted streak from the upper left, 5 to 7 pixels wide and 20 to 30 long, in `Daylight.Sun`.
  - It is painted in steps with a checked edge as `ArtLibrary.Halo` is (`ArtLibrary.Ray`), and added with `Lighter` in the halo pass.
  - Its strength breathes slowly by the clock.
  - It crosses the rock north of the opening, which is where light through a hole in the roof would show.
  - At the skywell, two or three rays over the pool are the shaft of light. At a meadow, a curtain of them marks where the roof ends.
- **The sky in water:** spring water's pale patches and glints (§3.1).
- **Cloud shadow:** the drift (§4.2).
- **Petals and wings in the air** (§3.5, §6).

### 4.4 The way in and the way back

Walking from the cave toward a meadow:
1. **Heard first.** Wind and birds reach 22 tiles (`Soundscape.Hearing`), and a 16:9 window shows 15. They come from the side the place is on, faint.
2. **Then seen.** Blue light on the floor ahead (the bounce), and rays across the rock.
3. **The threshold.** Three tiles of spill outside and three tiles of rim inside. The carried light (3.6 tiles, dim) is drowned.
4. **Inside.** The chunk is felt as the place (§5). After the name's one-second hold, its title shows and the song crosses over two seconds to the open-air piece (§7.3).

Walking out is each of those backwards:
- the light narrows to what the player carries;
- the birds fall behind, on the side left;
- the name changes, and the cave's song returns in its minor.

The pond never has any of it, and the skywell has it for a few tiles. That is the "back under ground" the owner asks for, in one continuous world.

## 5. A place is felt: biomes of places

A place is felt as a biome of its own, as the brief says. Everything that reads the felt biome then works unchanged: `PlaceName`, the song, `/felt`, and a spawn line's `Biome`.

**A biome may have no zone.** `BiomeKind.Zone = ""` is a biome of places: never on the map, only felt.
- `Wall` and `Ground` lose `required`. `BiomeRules` still refuses a biome of a zone without them.
- For a biome of places, `BiomeRules` gives `Zone = −1` and refuses, with a sentence, one without a felt line, or with any rule of generation (seam, patch, open, pits, loose, hollows, a share).
- No zone lists it, so `BiomeMap.At` never gives it, and generation never reads it.
- Guards where biomes are gone through by index:
  - `BiomeMap.MiddlesOf` and `NearestOf`;
  - `Commands.Go`, `Commands.Find` and `Commands.Names` (`/go meadow` answers by the structure of that name, through `Commands.Structures`);
  - `WorldMapView`;
  - `tools/ArtLab/Subjects.Biomes.cs`.
- `StructureRules` refuses a site in one. A test goes through every biome of the table by every one of those doors.

The felt lines (`Biomes.cs`), each `FeltOver.Own` at rank 4, above the ring's biomes:

| Biome of places | Counts (weight) | AtLeast | Song |
| --- | --- | --- | --- |
| meadow | grass 1, flowers 2, flower-stems 2 | 64 | daylight |
| grove | petalfall 1, blossom-tree 8, bare-tree 8 | 48 | daylight |
| skywell | spring-water 2, greatfern 8 | 24 | daylight |
| pond | still-water 2, pale-lily 6, reeds 1 | 24 | "" (the cave's) |

What follows:
- A felt biome is one chunk's. A broad place covers whole chunks, so its name comes when the player is well inside. The name's hold covers the edges.
- The skywell has a water of its own so that it is never felt as a pond. Its thin ring of grass cannot reach a meadow's 64 without its pool, which outranks by strength.
- A chunk felt as a place is not felt as mossdeep, so mossdeep's lines bring nothing into it. With §4.1, a place under the sky is calm. Creatures may still wander in.
- These are starting numbers. A probe pins them, as m14's did (§15, test 21).

## 6. Critters, as lines in m14's spawn table

### 6.1 The kinds

`CreatureKind` gains:
- `Critter`: harmless. It never notices, chases or strikes.
- `Flies`: its body crosses edges and low things (`Body.Crosses`).
- `Keeps`: grounds by name it keeps to, resolved once into ids in `Creatures` (content naming content).
- `Call`: a sound it makes now and then, "" for none (§7.2).

Two lines of `Creatures.cs` (names are the owner's, §18):
- **motewing:** flies; keeps to grass and petalfall; no call.
- **mudhop:** keeps to silt and grass; calls.

`Side` gains `Critter`, and `Sides.Hostile` answers no for it either way. So no blow or shot lands on one, nothing is dropped, and no skill is trained on them. `Mobs.Make` sets the side and what the body crosses from the kind.

`Idle.Step` is the only state a critter is ever in:
- It does not ask `Mobs.Sees`.
- It wanders as any creature does, with the same draws.
- Where the tile half a tile ahead is not one it keeps to, and the tile it stands on is, it turns its wander back.

No new state, no new saved field. A critter is saved and hashed as any `Mob` is, by its kind's name.

### 6.2 The lines (`Spawns.cs`)

| Creature | Felt biome | On | Light | Group | One in | Cap | Crowd |
| --- | --- | --- | --- | --- | --- | --- | --- |
| motewing | meadow | grass | any | 2–3 | 2 | 6 | 6 |
| motewing | grove | petalfall, grass | any | 1–2 | 2 | 6 | 6 |
| mudhop | pond | silt | any | 1 | 2 | 3 | 3 |
| mudhop | skywell | silt, grass | any | 1 | 2 | 3 | 3 |

### 6.3 What the director needs

As built, the director cannot keep a small place alive, for two reasons.

**1. One purse.**
- `Spawning.Most` (10) counts every roaming creature, so a meadow's wings would starve the caves of mossbacks.
- A line's `Crowd` counts every creature within 12 tiles, so wings would keep mossbacks from coming near.
- So critters are counted apart: `Spawning.MostCritters` (12) beside `Most`. A line's crowd counts critters for a critter's line and the rest for any other.

**2. The band.**
- Creatures come 30 to 44 tiles from the player, and a try is a tile drawn anywhere in a square of 89.
- A place of 150 tiles is hit by about one try in fifty.
- A player walks the band's 14 tiles in about three seconds, which is nine beats.
- By my arithmetic, a place then has a group about four times in ten on a straight walk in. Nothing comes nearer than 30 tiles.
- So a beat gets **one try at a place**:
  - after the band's tries have brought nothing and flooded nothing, if a chunk a place of the band could be in is felt as a biome of places, one such chunk is drawn, then one tile of it;
  - it is held to everything any place is held to: in the band, standable, the lines in table order, no lit closed home, the group.
  - The chunks are those `FeltNear` already goes through, kept in a buffer of 49.
  - The draws are two and whatever the lines roll. The count is a function of the saved state alone, so save, load and play on still equals playing straight through.
  - A beat still floods at most once.
  - By the same arithmetic, a walk in then finds a group about eight times in ten or better.

Step 10 measures it (test 27) and sets `OneIn` from what it finds.

Notes:
- Critters roam and are let go like any creature the director brought (decision 0063).
- A place sealed in rock and lit by its lilies is, to the director, a lit closed home: nothing comes until the player digs in. That reads rightly: a sealed pond is silent.

### 6.4 Their pictures

`CreatureArt` gains two figures in three facings each, as every creature has.
- **Motewing:** about 7 by 6, with two wing frames.
- **Mudhop:** about 8 by 6.
- `ArtLibrary.Creature` takes a frame; `CreatureArt.Frames(kind)` says how many.
- `Scene` gives a motewing a few pixels of height that bob by the clock and its id, and a mudhop a small arc while it moves.
- The art lab shows them and does not score them: the references' creatures are figures, and these are specks.

## 7. Sound

This needs `Game.Client/Audio` and m11's tables in the base. If m11 is not merged when m16 starts, the lead merges it into the branch before step 13. Steps 1 to 12 do not wait.

### 7.1 By family (the second layer)

`TileSounds` gains `Ambient`, the names a tile of the family gives of itself (none by default). New families:

| Family | Step | Dig / break | Ambient |
| --- | --- | --- | --- |
| grass | `step.grass` | — | `wind.grass`, `wind.grass`, `bird.far` |
| water | — | — | `lap.water` |
| leaf | — | `pick.leaf` | — |
| bough | — | `shake.bough` | `bird.song`, `rustle.bough` |

`SoundNames.All` takes them in. The two tests that read both ways (every name is in the library; every sound in it is named) hold.

### 7.2 Ambient sound is the client's (the third layer)

`Audio/Soundscape.Ambient.cs`, `Frame(double dt)`, called by `Playing` each frame, on real time and with the soundscape's own `Mulberry32`:
- **Every quarter of a second:** eight tiles drawn within `Hearing` of the listener.
  - For each, its ground's and its object's family.
  - One of the family's ambient names is drawn and played from the tile's place, through `Placed` (fainter with distance, leaning to its side) at `AmbientLevel`.
  - So a pond's lapping is as thick as its water is wide and near, and a meadow's wind comes from where the meadow is.
- **For each creature within hearing** whose kind has a `Call`: one chance in forty a beat (about once in ten seconds each).
- It reads tiles and bodies and changes nothing. The simulation says nothing and draws nothing, so the world plays out the same with or without it (a test compares hashes).
- It allocates nothing.
- Each ambient sound has a `Most` of 2 or 3, so a crowd of tiles is a texture, not a wall.

The library gains `SoundLibrary.Places.cs`: `step.grass`, `wind.grass` (a swell of two or three seconds), `bird.far`, `bird.song`, `rustle.bough`, `lap.water`, `pick.leaf`, `shake.bough`, `call.mudhop`. Each is a recipe of the gestures there are (`Swish`, `Ting`, `Burst`, `Grains`).

The mixer has no loop. Overlapping swells are the bed, and nothing in the engine changes.

### 7.3 Music by the felt place

- `Music.Daylight.cs`: a song as text, our own, in F major (the cave's piece is in D minor, its relative), at the cave's 70 beats a minute. Flute and pluck over the pad and bass.
- The move between the two is a change of light, not of key signature or pulse.
- `BiomeKind.Song` (m14 step 9) is `daylight` for meadow, grove and skywell, and "" for the pond.
- A new song starts at once and the old notes fade over two seconds (`Mixer.SongFade`), as built.
- The song follows the same held felt biome as the name (`PlaceName`'s hold, lifted into one small helper if m14 kept it private). Name and music change together and neither flickers at a chunk's edge.

## 8. Growth that comes back (m15's time written down)

Lines of m15's `Growths.cs`:

| Tile | Becomes | After – Within | What it is |
| --- | --- | --- | --- |
| flower-stems | flowers | 5–9 min | flowers picked come back |
| bare-tree | blossom-tree | 8–14 min | blossoms gathered come back |

- Picking is m15's `TileKind.Leaves` and `DropsUpTo`, through `Digging.Strike` and `Luck.Count`.
- A timer is set by `Growth` as it hears the tile change. It is exact near or away, and bounded by what was picked.
- **One rule of m15 is relaxed.** `GrowthRules` refuses a timed tile or a result that blocks, so that a timer never traps a body or closes a way. A bare tree and a tree in bloom block alike, so nothing changes for a body when one becomes the other.
  - The refusal becomes: a line whose tile and result differ in what they stop (`Blocks`, `Low`).
  - Decision 0076 says so.
- A bare tree cannot be felled (health 0), so a grove stands for ever. The owner may want wood from trees (§18).
- Reeds and stems are cleared at a stroke and reeds do not come back, as m15's stumps.

## 9. The places

| Place | Feeling | Stands in | Shape | Bands (outside in) | Strewn |
| --- | --- | --- | --- | --- | --- |
| **Meadow** | under the sky | mossdeep, one plot in 5; hollows, 1 | 4 lobes of radius 6–8, strays 5: 30 to 47 across | grass | flowers one tile in 5 |
| **Blossom grove** | under the sky | mossdeep, one plot in 6 | 3 lobes of 5–7, strays 4: 20 to 31 | grass 2, petalfall | 8–14 blossom trees, 2 apart; flowers on the grass, one in 6 |
| **Skywell** (the oasis) | a shaft of day in the dark | cinderways, one plot in 4 | 2 lobes of 4–5, strays 2: 11 to 15 | grass 1, silt 1, spring water | 3–5 greatferns on the grass, 2 apart; reeds on the silt, one in 3 |
| **Pond** | underground | mossdeep, one plot in 3; hollows, 1 | 3 lobes of 3–5, strays 2: 9 to 19 | silt 1, still water | reeds one in 3; pale lilies one in 9, 2 apart, 4 at most |

Each has one way in. Names to choose from, all ours (the lead checks a name against other games before it ships):

| Thing | Suggestions |
| --- | --- |
| Meadow | Brightlea, Daymeadow, Skylit Lea |
| Grove | Blushgrove, Petalrise, Rosefall Grove |
| Oasis | Skywell, Daywell, Ashwell |
| Pond | Hushpool, Stillmere, Glimmerpond |
| The flying critter | motewing, dustwing, petalwing |
| The hopping critter | mudhop, reedhop, plinker |
| The tree | blushwood, rosebough |
| The fern | greatfern, ashfern |
| The lily | pale lily, lampwort |
| Flowers | daybloom |
| The song | Daylight |

No new biome of the map is needed. The four biomes of places are the "small biomes of their own".

## 10. What it costs

These are estimates. The tests named measure them.

| Work | When | Bound | Measured by |
| --- | --- | --- | --- |
| Laying a ringed place | once a plot that holds one | at most 47 × 47 letters × lobes × bands, integers | `GenCostTests`: a plot still under 5 ms |
| A plot's candidates | once a plot | four more hashed rolls | the same |
| A chunk | made | `Lay` and `Hugs` ask a few more `Laid`, each by its box first; the median stays under 2 ms in every biome (decision 0051) | `GenCostTests`, `WorldWalkTests` |
| Water's depth | a water tile painted | the tiles within two, a pixel | baking a chunk of water timed against one of loam |
| Flat designs, decals | painted | table lookups | — |
| Daylight | a frame | one read a tile, two sweeps and one noise a sky tile over about 44 × 31; no allocation | `LightTests`, the frame's cost in the film |
| Rays, petals | a frame | one quad a ray in view, three a tree | counted in a test |
| Light stamps | a place first seen | four (a pond's lilies) | `StampsMade` |
| Critters | a tick | at most 12 more idle creatures | `SpawnCostTests` |
| The try at a place | a beat | one more try; the flood still once a beat | `SpawnCostTests`, counted |
| Felt | a beat, a frame | four more rules of one chunk each | `InterfaceCostTests` |
| Ambient sound | a quarter second | eight tile reads, and the creatures in hearing | allocation counted |
| Saving | — | nothing new in any format; tiles and creatures go by name | `SavingTests` |

A world of m15 does not open (decision 0050: generation changed).

## 11. Room for later: behind rock only a better pick breaks

Not built. The plan leaves three seams, so that "a place, a structure or a biome behind rock of tier N" is lines and no new machinery:
1. **The measure of reach is already a number.** Test 14 floods from the start over open tiles and over walls whose `Threshold` is under a pick's `Harm`. Called with the stone pick's 140 it says what is reachable now. Called with the next pick's it will say what opens then.
2. **A shell.** `StructureKind` can gain `Shell`: a wall by name laid as a ring round what the kind writes, with no way through. A structure or place is then sealed until that wall's threshold is beaten.
   - `Joining`'s `roots` already lets it stand unjoined.
   - `Clearing` already opens the ground outside the shell.
   - The Ringed form writes it as one more band.
3. **A harder biome.** A site names a biome. A biome whose rock has a higher threshold holds everything in it behind that tier with no rule at all, as rimstone holds the ring now.

Decision 0070 records these as intended and unbuilt.

## 12. The layers and the files

| Layer | Files |
| --- | --- |
| `Game.Sim/Content` | new `RingedRule.cs`, `RingBand.cs`, `RingStrewn.cs`; `StructureForm` (`Ringed`), `StructureKind.Ringed`, `Structures.cs` (four lines); `TileKind` (`Edge`, `Sky`), `Tiles.cs` (twelve lines, `IsEdge`, `IsSky`); `Items.cs` (two); `BiomeKind` (zone-less), `Biomes.cs` (four); `CreatureKind` (`Critter`, `Flies`, `Keeps`, `Call`), `Creatures.cs` (two); `Spawns.cs` (four); m15's `Growths.cs` (two); m11's `TileSounds.cs` (`Ambient`, four families), `SoundNames.cs` |
| `Game.Sim/Gen` | new `Forms/Ringed.cs`; `Laid.cs` (`LettersOf`), `Letters.cs` (twelve letters), `StructureRules.cs` (`Ringed`, `Across`, no site in a biome of places), `BiomeRules.cs` and `BiomeRule.cs` (zone −1), `BiomeMap.cs` (guards), `ChunkGen.cs` (`OpenNear`), `Plan.cs` (`GenVersion` 60) |
| `Game.Sim/Worlds` | `World.IsOpen` |
| `Game.Sim/Sim` | `Collision.cs`, `Building.cs`, `Census.Lights.cs` (sky ground is lit), `Being.cs` (`Side.Critter`), `Mobs.cs` (`Make`), `States/Idle.cs`, `Spawning.cs` and `Spawning.Places.cs` (counted apart; the try at a place), `SpawnRules.cs`, m15's `GrowthRules.cs` (blocks alike), `Commands.Go.cs`, `Commands.Find.cs`, `Commands.Names.cs` |
| `Game.Client/Art` | `Palette.cs` (five ramps); `Terrain/GroundLook.cs` (`WaterLook`), `Terrain/TerrainLooks.cs` (five grounds); new `Terrain/TerrainPainter.Water.cs`; `Terrain/TerrainPainter.Ground.cs` (designs, ramps) and `.cs` (distances to two tiles); `ObjectArt.cs` (pictures, `Designs`, `Sheds`, `Halo`); `CreatureArt.cs`; `ItemArt.cs`; `ArtLibrary.cs` (`Ray`, creature frames) |
| `Game.Client/Rendering` | new `Daylight.cs`; `LightField.cs` (`AddDaylight`, sky tiles, margin); `ChunkBaker.cs` and `BakedChunk.cs` (flat lights, `Rays`); `WorldRenderer.cs` (daylight, rays, petals, designs, halos by kind); `Scene.cs` (critters' frames and height) |
| `Game.Client/Audio` | new `Soundscape.Ambient.cs`, `SoundLibrary.Places.cs`, `Music.Daylight.cs`; `Music.cs` |
| `Game.Client/Program`, `Ui` | `Playing.cs` (the ambient frame; the song by the held felt place); `WorldMapView.cs` (guard) |
| `tools/ArtLab` | new `Subjects.Places.cs`; `Lab.Report.cs` (`places.png`); `Subjects.cs` (grounds, objects and critters, shown) |
| `tests` | new `PlaceTests.cs`, `DaylightTests.cs`, `CritterTests.cs`, `AmbientTests.cs`, `PlaceFilmTests.cs`; additions to `GenTests`, `StructureTests`, `TerrainTests`, `ArtTests`, `FeltTests`, `SpawningTests`, `LightTests`, `PlayTests`, `ArtLabTests`, `SoundTests`, `MusicTests`, `GenCostTests`, `SpawnCostTests`; `tests/Golden/` |

Each new thing answers the four questions:
- a line in a table says what it is;
- the system all of its kind go through says what it does (`Lay`, `Spawning`, `Growth`, `Mobs`);
- a file for its subject in `Art` says what it looks like;
- `Rendering` or `Audio` says how it is shown and heard.

## 13. Determinism, saving and hashing

| Thing | Deterministic by | Saved | Hashed |
| --- | --- | --- | --- |
| A place's shape and what is strewn | its structure's own generator; integers only; every number drawn whether used or not | no (generation) | the golden hashes |
| Where it stands | m13's rolls, costs and generators by name | no | the golden hashes |
| `Edge`, `Sky` | the tile table | no | — |
| The simulation's light on sky ground | the tile | no | — |
| Felt places | the census | no | — |
| Critters | the session's one random source; kinds by name | as any creature | as any creature |
| The try at a place | the session's random source, a count the saved state decides | the random state | yes |
| Flowers and blossoms coming back | m15's timers | chunk records | `Chunk.Hash` |
| Daylight, rays, petals, ambient sound, calls, the song | the client alone, from tiles and the clock; the soundscape's own random source | no | no |

## 14. Steps

Each is about an hour, and ends green, committed, pushed and logged. A cut for two pull requests falls after step 8: the places stand and the day falls in; then what lives, grows and sounds there.

1. **The tiles and their rules.** `TileKind.Edge` and `Sky`, `Tiles.IsEdge` and `IsSky`, the twelve tiles and two items with first looks (plain tones and small pictures, enough for every kind to have its look); `Collision`, `Building`, `World.IsOpen`, `ChunkGen.OpenNear`; the twelve letters. Tests 1–4.
2. **The ringed form.** `RingedRule`, `RingBand`, `RingStrewn`, `Forms/Ringed.cs`, `StructureRules.Ringed` and `Across`, `Laid.LettersOf`. Tests 5–8.
3. **The places placed.** The four lines; `GenVersion` 60 and m16's range; the golden hashes and text files; the golden rules take ringed places. Tests 9–15.
4. **Water and silt painted.** `Water`, `Spring` and `Silt` ramps, `WaterLook`, `TerrainPainter.Water.cs`, distances to two tiles. Tests 16, 17; the sheet looked at.
5. **Grass, petalfall and flowers.** Looks and decals; flat designs by place; `FlatRamps`. Test 18.
6. **What stands.** Trees in three designs, the bare tree, greatfern, reeds, the lily; flat lights listed and haloed; designs by place in the standing pass; petals in the air. Tests 19, 20.
7. **Daylight.** `Census.Lit` on sky ground; `Daylight.cs`, `LightField.AddDaylight`, depth, drift, the margin of 4; rays. Tests 22–25.
8. **Biomes of places.** Zone-less biomes, the guards, the four felt lines, the name. Tests 21, 26.
9. **Critters in the simulation.** `CreatureKind`'s four fields, `Side.Critter`, `Mobs.Make`, `Idle`. Tests 28–30.
10. **Critters come.** Counted apart; the try at a place; the four lines; the rates measured and `OneIn` set. Tests 27, 31, 32.
11. **Critters' pictures.** Two figures in three facings, frames, their height and hop in `Scene`. Test 33.
12. **What comes back.** `Leaves`, `DropsUpTo` and the two growth lines; `GrowthRules` blocks alike; the two icons. Tests 34–36.
13. **Ambient sound.** The four families, `Ambient`, `SoundLibrary.Places.cs`, `Soundscape.Ambient.cs`, calls; renders for the owner. Tests 37–40.
14. **The song.** `Music.Daylight.cs`, the places' `Song`, name and song by one held felt place. Tests 41, 42.
15. **The art lab round.** `Subjects.Places.cs` and `places.png`; the new grounds, objects and critters as shown subjects; a meadow screen read against the forest and shore references; what the sheets show put right; pinned and logged. Tests 43, 44.
16. **The film and the docs.** A walk from a cave into a meadow and out, a frame every third of a second, with the light read off it; `docs/shots/places/` and `docs/shots/now/`; decisions 0070–0076; CLAUDE.md, `structure.md`, the roadmap, the changelog, the README, `owner.md`. Test 45.

## 15. Tests

Each is named for what is true.

**The tiles (step 1)**
1. `FeetStopAtStillWaterAndAShotFliesOverIt`: on a text map with `~`, a body is stopped at the water's edge and an arrow lands beyond it.
2. `NothingIsPlacedOnWaterAndGoNeverLandsInIt`: `Building.CanPlace` is false on both waters; `/go` to a pond's middle stands the player on its bank.
3. `EveryNewLetterLaysWhatTheTableSays`, and `PlayTests.EveryNameInTheTablesIsAnswered` reads the new lines.
4. `ArtTests.EveryKindOfTileHasItsLook` and `WhatStandsHasHardEdges` take in the new kinds.

**The form (step 2)**
5. `ARingedPlaceIsWholeAndItsBandsLieInOrder`, over 2,000 lays of each of the four rules:
   - every tile of the blob is joined to every other;
   - going in from the outline no band comes before one outside it;
   - the last band holds the middle;
   - the rectangle is the box and one tile.
6. `WhatIsStrewnKeepsItsRule`: counts within least and most; no two nearer than `Apart`; nothing off its band; nothing inside the door; whatever blocks never closes the walk from the door to every tile feet can stand on.
7. `ADoorIsOnTheEdgeOutsideThePlaceAndNeverAtACorner`.
8. `ARingedRuleThatWillNotDoIsRefusedWithASentence`: each refusal of §2.1.

**Placing (step 3)**
9. `APlaceIsTheSameWhicheverChunkIsMadeFirst`: the chunks a placed meadow touches, made in two orders, and `ChunkGen.Tile` against `Make`.
10. `EveryPlaceStandsWhereItsRulesSay`, over 600 seeds:
    - its edge in its biome;
    - apart from other structures;
    - off the gates' ways;
    - the first area's keep their distances.
    - It prints how often each kind was placed, for `owner.md`.
11. `ATestPlaceFromTheTableAloneIsPlacedAndLaid`: a ringed kind in `TestTables`, with no code round it.
12. `TheGroundRoundAPlaceIsOpen`: every tile within a tile of what it writes is open or its own.
13. The golden worlds at version 60; the any-order test and `PlotTests` (plots forgotten every tick) with places in the tables.
14. `EveryPlaceIsReachedByWalkingOrByDiggingWhatAStonePickBreaks`, seeds 1 and 42, the whole world: a flood over open tiles and walls whose threshold is under 140, from the start for the first area and from a gate's end for the ring. It prints how many were reached by walking alone.
15. `GenCostTests` and `WorldWalkTests` hold decision 0051's bounds with places.

**The pictures (steps 4–6)**
16. `TerrainTests`: a place comes out the same whatever is painted with it, and a change reaches no further than `Reads`, on maps with water, grass and petalfall beside every other ground and under walls.
17. `WaterIsNeverBlackAndShowsNoGrid`: no pixel of either water is `Void` or `Gloom`; the lab's `repeat` on a stretch of water is under the rule's bound.
18. `NoTwoFlowerTilesSideBySideAreTheSamePicture`, over a field of 40 by 40; and a flower in a wall's shadow is of its own ramp, a step down.
19. `AFlatLightLightsAndStandsInNoList`: a lily on a text map is in `BakedChunk.Lights`, not in `Objects`; the ground beside it is lit (`ShownAt`); its halo is over its bloom.
20. `ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront` (GPU); and `ARendererKeptUpToDateDrawsWhatOneMadeFreshDraws` with every new kind changed in turn.

**Daylight and feeling (steps 7, 8)**
21. `ThePlacesOfThreeSeedsAreFeltAsThemselves`, seeds 1, 42 and 7:
    - the chunk of every place's middle is felt as its biome;
    - no chunk that none of its tiles lie in is;
    - no skywell is felt as a pond or a meadow.
    - It prints the table and pins the numbers.
22. `SkyGroundIsLitAndDarkCreaturesNeverComeOnIt`: `Census.Lit` is true on grass with no light near; a dark line given a meadow in the band for 5,000 beats brings nothing onto it.
23. `DaylightIsFullInTheOpenAndLessUnderTheRim`:
    - at depth 3 or more the light is `Sun` within the drift;
    - at depth 1 it is dimmer and bluer;
    - one, two and three tiles outside it halves each step;
    - four tiles outside there is none.
24. `ATilesDaylightIsTheSameWhicheverViewShowsIt`: two views that share a tile at their edges.
25. `RaysStandOnlyAtAnOpeningsNorthRim`; and a still view under daylight makes no stamp.
26. `ABiomeOfPlacesIsNeverOnTheMap`:
    - `BiomeMap.At` over a million tiles never gives one;
    - `/go`, `/find`, the map's names and the lab's biome sheet take every biome of the table without it;
    - the refusals of §5.

**Critters (steps 9–11)**
27. `AWalkInFindsAPlaceAlive`: over 200 lucks, a player walking from 60 tiles off to a meadow at walking speed finds critters there on arriving in at least three walks in four. It prints the share and the mean.
28. `ACritterIsNeverHitNeverChasesAndKeepsToItsGround`: a sword swung through one lands nothing; it stands beside the player for a minute and stays idle; after ten minutes on a meadow in rock, none has left the grass.
29. `AMotewingCrossesWaterAndAMudhopDoesNot`.
30. `SavedLoadedAndPlayedOnIsPlayedStraightThrough` with critters in the world and the director on.
31. `CrittersAndCreaturesAreCountedApart`: with `MostCritters` reached, mossbacks still come; with wings all round a place, a mossback's crowd is not full.
32. `TheTryAtAPlaceDrawsByTheStateAlone`: the same world played twice draws the same; a beat with no place in the band draws none for it; `SpawnCostTests` counts one flood a beat at most.
33. `EveryCreatureHasItsThreeFacings`, the critters' frames among them.

**Growth (step 12)**
34. `FlowersPickedComeBackNearOrAway`: a field picked at tick T is, at T plus ten minutes, tile for tile the same whether its chunk stayed or was put away.
35. `ATreeGatheredIsBareAndBloomsAgainAndNeverStopsBlocking`: feet are stopped at it on every tick from the strike to the bloom.
36. `AGrowthLineThatChangesWhatBlocksIsRefused`, and one that blocks alike is taken.

**Sound and music (steps 13, 14)**
37. `SoundTests`: every name the tables give is in the library, and everything in the library is named.
38. `StandingInAMeadowIsHeardAndInABareCaveIsNot`: ten seconds of frames. The meadow posts wind; the grove, birds; the pond, lapping; a cave of earth, none. A place to the east leans east.
39. `TheWorldPlaysOutTheSameWithOrWithoutAmbience`: the session's hash and random state; and 240 frames allocate nothing.
40. `SoundRenderTests` writes `build/sounds/places/meadow.wav`, `grove.wav`, `skywell.wav` and `pond.wav`, each ten seconds stood in the place, with no click and within the levels.
41. `MusicTests`: the daylight song reads, every bar counts, and its loop has no seam.
42. `TheSongFollowsTheHeldFeltPlace`: walking into a meadow the song is daylight after the hold; out, the cave's; along a chunk's edge it does not flap.

**The lab and the film (steps 15, 16)**
43. `ArtLabTests.ThePlacesSheetShowsEveryPlace`: each of the four as seed 1 places it; the rules kept (no ink edge, no void in a thing, nothing repeats); no group under its pin.
44. `AMeadowScreenIsDayAndAPondScreenIsCave`: of a meadow's screen under daylight, under a tenth is dark. Of a pond's, more than a third is.
45. `PlaceFilmTests` (GPU): the walk in and out. The middle brightness of the frames rises step by step, holds and falls, and no frame jumps by more than a set share: the transition is a slope, not a cut.

## 16. Decision records

| No. | Title | What it decides |
| --- | --- | --- |
| 0070 | Natural places are structures, grown in rings | the Ringed form (lobes, bands, strewn, a door outside, no `@`); placed by sites and plots as any structure; version 60 and m16's range of 60–79 (amends 0050's ranges); the four places; the seams for rock of a higher tier |
| 0071 | Still water is ground that is an edge | `TileKind.Edge`; two waters; what asks for a pit asks for an edge; why not the liquid layer now (a fourth layer through `Cell`, `Letters`, `Laid`, `TextMap` and the goldens), and what liquids that flow will do with a pond |
| 0072 | Daylight: ground open to the sky | `TileKind.Sky`; the simulation takes it for lit (amends 0061); the light field's daylight term, its depth, drift and tint; the margin of 4; rays; no hour yet |
| 0073 | A biome of places: felt, never on the map | a biome with no zone (amends 0046 and 0060); the guards; the four felt lines; a place's chunk is not its host's |
| 0074 | Critters | `Critter`, `Flies`, `Keeps`, `Call`; `Side.Critter`, hostile to none; counted apart in `Most` and the crowd; a beat's try at a place, and its draws (amends 0062) |
| 0075 | Ambient sound is the client's, and the song follows the felt place | `TileSounds.Ambient` by family; drawn tiles near the listener; calls; nothing said by the simulation (extends 0042); the daylight song in the relative major; one held felt place for name and song |
| 0076 | Pictures by place, and what comes back at a place | designs for flat and standing objects; a flat light is a light; flowers and blossoms by m15's timers; a timed tile may block if its result blocks alike (amends m15's rule in 0065–0067); trees stand for ever |

## 17. Risks

1. **Four milestones in flux under it.** m13's fix round is uncommitted, m14 is at step 5, m15 is not begun, and m11 is not in the line. Each step names what it leans on. Where a shape differs, the step adapts and logs it. Steps 13 and 14 wait for m11 alone.
2. **A place this broad may not fit.** A meadow of 47 in a plot of 56, with four tries, will often find no place, and in the first area it must keep off every chamber and passage. Test 10 prints the share placed. The answer is the lobes' numbers or `OneIn`, never a loosened rule.
3. **A big place crowds a plot.** Hollows near it are left out, and passages go round or the place stands as a root. Test 14 holds reach. The map of seed 1 is looked at.
4. **Daylight is the brightest thing in the game.** Full light on saturated grass beside clay at a tenth of it may glare, and the references' forest is one picture. The film and the lab's screen are looked at. `Daylight.Sun`'s strength and the drift are two numbers.
5. **The twilight may be too short.** That is six tiles, about a second and a half of walking. `Daylight.Deep` and the bounce's three steps are numbers, and the bounce is shared with every light, so `Deep` is the one to move.
6. **Rays over the black.** Light added over the unseen may read as a fault and not as sky. They are one list and one pass, and can be turned off in a line.
7. **Trees hide the player and creatures.** The owner judges. A smaller crown is a redraw.
8. **The director changes again.** Counting apart and the try at a place both touch code m14 is still building. Test 32 holds the draws to the state. If the lead would rather not touch the director, critters stay as lines and a place is alive only sometimes: test 27 would then print about four in ten.
9. **A felt border is a chunk's edge.** A place's corner chunk may read as its host. The hold covers the name and the song, and test 21 pins the numbers.
10. **Still water is ground.** When liquids come to flow, a pond is not one of them. Decision 0071 says what would turn it into one (a generation version) and why that can wait.
11. **The song is content.** A piece in F major written as text by a builder is a first try, and the owner judges it, as they judge the cave's.
12. **The art is most of the work.** Five grounds, seven objects, two critters and two icons, in an hour or so a step. Steps 4 to 6 and 11 make first looks that keep the rules. Step 15 is the round that makes them good. A second round may be asked for.
13. **Version 60** refuses every world begun before it. The pull request says to begin a new one.

## 18. What the owner judges

`docs/work/m16-natural-places/owner.md` lists each with its file and one question.

- **Under the sky** (the film and the lab's screens):
  - does a meadow feel like stepping outside, and the walk out like going underground again?
  - how bright the day is; the cloud shadow; the blue at the rim and in the cave mouth; the rays; how long the twilight is.
- **Each place's look** (`places.png`): the pond's water and lilies, the meadow's grass and flowers, the trees, the skywell's pool and ferns.
- **Trees:** whether a crown may hide the player, and whether trees may be felled for wood (gone for good) or stand for ever.
- **Sound** (`build/sounds/places/`): wind, birds, lapping, the call; how loud ambience is under everything else.
- **The song:** Daylight, and whether the pond should have one.
- **Names:** the four places, the two critters, the tree, the fern, the lily and the flowers (§9).
- **How big and how often:** the sizes of §9; one plot in so many; one pond and one meadow in the first area, or none so early.
- **Critters:** how many; whether they should be catchable; whether a place under the sky should be as calm as it is.
- **What comes back:** flowers in 5 to 9 minutes, blossoms in 8 to 14; what blooms and blossoms are for.
- **Later, theirs to ask for:** day and night (the daylight has its one place to change); a tail of reverb in caves and none under the sky; places behind rock of the next pick (§11); planting flowers.

### Critical Files for Implementation

- `/home/claude/dc-m13-structures/src/Game.Sim/Gen/Plot.cs`: where a plot places, clears round and joins a structure. With `Laid.cs`, `Clearing.cs` and `Joining.cs` beside it, this is the machinery a ringed place rides on.
- `/home/claude/dc-m13-structures/src/Game.Sim/Gen/StructureRules.cs`: where the Ringed form is validated and sized. `Forms/Grown.cs` beside it is the model for the new `Forms/Ringed.cs`.
- `/home/claude/dc-m14-living/src/Game.Client/Art/Terrain/TerrainPainter.Ground.cs`: the ground, flat objects and decals. Water, designs by place and the new looks all land here and in `TerrainLooks.cs`.
- `/home/claude/dc-m14-living/src/Game.Client/Rendering/LightField.cs`: the daylight term. `WorldRenderer.cs` and `ChunkBaker.cs` take the rays, flat lights, petals and designs.
- `/home/claude/dc-m14-living/src/Game.Sim/Sim/Spawning.cs`: critters counted apart and the try at a place. `Spawning.Places.cs`, `Felt.cs`, `Gen/BiomeRules.cs` and `Content/Biomes.cs` take the biomes of places.
- `/home/claude/dc-m11-sound/src/Game.Client/Audio/Soundscape.cs`: the ambient frame and the song by the felt place. `Content/TileSounds.cs` and `Audio/Music.cs` are beside it.