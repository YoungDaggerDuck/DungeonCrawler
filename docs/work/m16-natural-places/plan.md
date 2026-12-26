# m16-natural-places: the plan

Paths are relative to the repository root. The plan was written against the code as it stands on 17 December 2026:
- **m13-structures**, final (`48fde40`): clearings are a blob before each door and a few bays per structure (`Gen/Clearing.cs`, `Laid.Hugs`), not open ground all round.
- **m14-living**, done at `00a8e4f`: m13 and m11 (sound) merged in, generation version 41, decisions 0060–0064. Built: the spawn director, felt biomes, `PlaceName`, `BiomeKind.Song` followed by `Playing.FollowSong`, roaming creatures let go, fresh luck, the view capped at 28 tiles.
- **m15-growing**, built at `0668fd2` and in review (decisions 0065–0067): timers with due ticks, `TileKind.Leaves` and `DropsUpTo`, `Growths.cs`, region format 2. It changes no generation.

**m16 branches from m15's last commit.** Where a shape differs then, the step that meets it adapts and says so in `progress.md`.

The owner's words this plan takes in (17 December 2026), which rule over everything in it:
- "In addition to structures let's have some natural phenomenon occurring in their respective (or new) biomes! Eg an oasis, a cherry blossom forest, a meadow, a pond, etc."
- "While the game is 'underground' per se, some places like groves, meadows, etc. should almost feel like you got outside! And the above then maybe back 'under ground' feel! It's like a cohesive world containing it all!"
- Structures "can definitely be behind 'minable' walls from start … ideally they have some openness near opening and/or around them to look more 'alive' and natural".
- Later, some places may need a pick of tier N: room is left (§11), nothing of it is built.
- "Don't create spreading moss for now!" Nothing in this plan spreads: every line changes the one tile it is on.
- Randomness as the owner likes it comes through fresh luck (decision 0064): critters and what comes back draw from the session's chance, and exact mode stays exact. Where places stand is the seed's alone.

## Revised after review

`review-plan.md` (7 must, 8 should, 9 nits) was taken in as follows. The figures were measured again with `/tmp/work/m16-natural-places/sim/places2.py` (the shape rule, 3,000 lays of each place) and with a throwaway probe of m14's real `Plan` and `Plot` (how often a rectangle of each size fits).

| Finding | What changed |
| --- | --- |
| **M1** sizes | New shape rule: lobes in a row at a set step, so the size is the rule's (§2.1). A meadow's ground under the sky is 39 to 45 tiles across and 23 to 27 down: a 30 × 17 screen at its middle is 98 % sky ground at the least. True ranges and how often each fits are in §2.4 and §9; `Across` is the true bound |
| **M2** open ground | §2.2 is m13 final: the door's clearing and the structure's bays, rock between. The first plan's test 12 is dropped. The edge of a place is decided in §1 with S4 |
| **M3** reach | The form writes `@` just inside its door, on ground feet stand on. `Reach.Step` never steps on an edge nor through a thing that leaves a thing that blocks. The first plan's test 14 is dropped: `ReachTests` takes ringed places in (§15, now test 12) |
| **M4** banks | Depth is steps to a tile outside, counted over all eight neighbours, so every band is four-connected (0 of 3,000 ponds split). What blocks is given up where it would cut the walk, by construction (§2.1) |
| **M5** the moat | Sky is the band's: a band names its ground, and a ground has an open-air kind of its own (`sky-grass`, `sky-silt`, `sky-petalfall`, `spring-water`) that looks the same. A rule with ground that is not sky inside its sky is refused (§3, §2.1) |
| **M6** ambient stutter | Each ambient sound has a wait of its own, starts once per wait from tiles a slow scan found, and is as loud as its tiles are many. At most 8 voices, none ever gives way (§7.2) |
| **M7** step 1 red | Step 1 adds the four families to `TileSounds.ByFamily` with names that exist. The m11 wording is gone (§7, §14) |
| **S1** felt by chunk | Not from a chunk's count alone. Name and song change within 9 tiles (two seconds of walking) of the first sky tile, both ways, and a test holds it (§5). (First answered by where the plan laid a place; after the second look, M1, by its tiles) |
| **S2** the director | Two purses everywhere the code knows one (the early return, `Holds`, `Bring`, the crowd); the try at a place draws from `Plan.PlacedIn`, not `FeltNear`; a critter's cap is the purse and the crowd does the rest; critters keep the calm (`After = 120`); the three m14 tests that change are named (§6.3) |
| **S3** cost | Every bound in §10 is a count. `PlotTests`' two bounds are raised on purpose with the version |
| **S4** the edge | The owner's question, not decided here. Default built: a fringe of grass that falls off into the dark. Black tops and turfed rock are the same rule with another outer band. The lab mocks up all three beside references 02 and 05 (§1, §18). Tree crowns sway, as offered |
| **S5** the lab | Trees are measured against references 09, 10 and 11 before they are painted. The scenes of 02, 03 and 05 are parts already; the lab round adds what is missing, parts for trees and for floors of grass and water (§14 steps 12 and 14a) |
| **S6** tests | By the first plan's numbers: test 45 (now 33) reads the light at the player's own tile; test 26 (now 27) lost its million tiles; test 44 (now 34) names its meadow and has a count beside it for every meadow (15); the film has sound; the five missing tests are in (9, 5, 20, 25, 30) |
| **S7** order and cut | 19 steps, the heart first: by step 10 a walk into a meadow and out is filmed with its sound and song. The cut is after step 14 (§14) |
| **S8** drops and lilies | What a blocking leaving drops falls at the striker's feet. Lilies and reeds cannot be taken, so a pond keeps its light (§3, §8) |
| **N1** | Corrected: a sealed pond is closed but not lit to the director (§6.3) |
| **N2** | Neither 7 nor "4 probably holds": the field's margin is 4 and the sky is read 3 tiles further, which is exact by construction (§4.2) |
| **N3** | `Ways` is `Doors` |
| **N4** | Twelve fixed letters became seven, for grounds only (test maps need them). A place's things are letters of its own `Legend`, as m13's shrine has (§2.3) |
| **N5** | Said: a wall on sky ground leaves the sky open (§4.2) |
| **N6** | The lily's halo is the halo pass's, placed by `FlatSpot`; "its bloom is its glow picture" is gone (§3.6) |
| **N7** | No version number is fixed: the next above m15's, raised for each push that changes generation, and m16's range named in CLAUDE.md's list (§13) |
| **N8** | The heading is the code as it stands; the song step extends `MusicTests` and `PlaceNameTests` |
| **N9** | The test of where places stand (now 14) plans 12 seeds' rings and 200 seeds' first areas; the walk-in test (now 46) uses a `TestTables` world |
| **m13's nit** | The first bay's three draws read one hash (`Clearing.BaysOf`): fixed in step 3, with a test (§2.2) |

Where the plan does not follow the review:
- **S4's second option** is built as turf on rock seen as deep as every top is (half a tile, decision 0023, the owner's own choice). "Seen further in" would change that decision and need painter and light code, so it is offered only if the owner picks turf.
- **M2's bays along the outline** are not built. The fringe is the open ground round a place, and m13's bays fall where they fall.
- **M4 and S2** each offered two ways. Taken: depth by steps (and a guard besides, so the walk holds by construction and not by the odds), and a cap that is the purse.

### Revised after the second look

`review-plan-2.md` (1 must, 3 should, 7 nits) was taken in by the builder at step 0, in place:

| Finding | What changed |
| --- | --- |
| **M1** felt from the tiles | A place is felt from what is there, as decision 0060 and the owner ask, not from where it was laid. The review's way (b): `FeltRule.Underfoot` gates a rule on the tile's own ground, and `FeltOver.Near` counts within `Reach` (6) of the tile, read from the world, only where a gate has passed. Places rank 4 (meadow, pond) and 5 (grove, skywell). `Plan.FeltPlaceAt`, `StructureKind.Feels` and `Laid.Wrote` are gone; a biome of places must have a gated felt line. §5, §6.3, decision 0073, tests 25, 26 and 46, §17 risk 10 |
| **S1** two tests | Test 33 rises from under a twentieth to over four fifths over at least 5 tiles. An ambient line plays on its turn with the chance `min(1, count / Full)`, drawn from the soundscape's own source, so a far place is seldomer as well as fainter, as §4.4 says (§7.2, test 30) |
| **S2** test 46, the film | The aimed try is drawn from the census, not the plan: a chunk that counts a waiting place line's grounds, then one such tile of it. So it works in `Play` worlds, and plans no plot in the director's turn (N4 goes). Test 46 plays a world made by hand. The film's world and path are named (test 33) |
| **S3** step 14 | Split into 14a (parts and measures), 14b (the sheets, lit by `LightField`) and 14c (the round, pinned, the film again). The cut stays after step 14, now 14c. Steps 4 and 9 log their halves in `progress.md` |
| **N1** | The skywell's rays stand at its north rim, not over its pool (§4.3) |
| **N2** | The bound on laying is rectangle × (3 + 8 × the blocking things strewn), and floods are counted (§10, test 16) |
| **N3** | The bound on a take takes the slowest rate its pitch stray allows (§7.2, test 29) |
| **N4** | Gone with S2 |
| **N5** | Crowns sway by a setting of the renderer (`WorldRenderer.CrownsSway`, from `Look.CrownsSway`), passed to `ObjectFrame`, so a test makes a renderer with it off (§3.4, test 38) |
| **N6** | Black tops are one line with two numbers in it. Choosing black tops or turf reopens bays along the outline (§1, §9, `owner.md`) |
| **N7** | `AWallStandsOffTheGroundOfItsOwnRock` checks turfrock against grass and sky grass too (§3.2); the heading is the code as it stands |

## In short

- **A natural place is a line of `Structures.cs`** in a fourth form, `StructureForm.Ringed`.
  - Its shape is a few round lobes in a row. Its bands run from the outline inwards. Things are strewn on a band by rule.
  - It is laid into letters like every form, so `Laid`, the `Lay` pass, plots, sites, clearings and joining place it with no new placing code.
- **Five places**, two kinds of feeling:
  - **Under the sky:** a broad meadow and a grove of blossom trees in mossdeep; a small "skywell" (the oasis) in cinderways' ash; a glade in the first area, as large as the first area lets one be.
  - **Underground:** a dark pond lit by its own lilies, in mossdeep and in the first area.
- **"Almost outside" is one fact about ground**: `TileKind.Sky`, ground the roof has fallen away from. Everything else follows from the tiles:
  - the client's light field lays daylight on it, with no source and no shadow, dimmer and bluer near the opening's edge;
  - the existing bounce spills it three tiles further, over a fringe of grass that falls off into the dark;
  - soft rays are drawn at an opening's north rim, and tree crowns sway;
  - the simulation takes sky ground for lit, so nothing of the dark comes there;
  - the tiles there sound of wind and birds;
  - the place is felt as a biome of its own, whose brighter song is in the cave song's relative major.
  - There is no second map and no loading. Walking out is the same systems running backwards.
- **Still water is ground that is an edge** (`TileKind.Edge`): feet stop at it as at a pit. The liquid layer stays empty for liquids that flow.
- **A place is felt from its tiles**, as a biome with no zone ("a biome of places"): never on the map, felt where its ground is underfoot and its own tiles are near. Its name shows, its song plays, and spawn lines name it.
- **Critters** are lines of `Spawns.cs` for two harmless kinds. The director changes in two ways: critters have a purse of their own, and a beat makes one try aimed, through the census, at a place's ground near.
- **Growth** uses m15's timers: flowers picked and blossoms gathered come back. One m15 rule is relaxed: a timed tile may block if what it becomes blocks alike.
- **19 steps**, decisions 0070–0076, the next generation version above m15's. The heart comes first; a cut after step 14 gives two pull requests.

## 1. Under the sky: the heart of it

The fiction that keeps it one world: here and there the cave's roof has fallen in. Daylight comes down, grass and trees grow where it reaches, and the cave goes on all round. So an outdoor place is a pocket of day inside the same caves, drawn by the same painters, lit by the same light field and heard by the same soundscape.

| The lead's list | What does it | Where |
| --- | --- | --- |
| Broad and open | A meadow whose ground under the sky is 39 to 45 tiles across and 23 to 27 down, and a grove of 29 to 37 by 17 to 23, with no rock inside. A 16:9 window shows 30 × 17 tiles: at a meadow's middle 98 % of the screen or more is sky ground, at a grove's 73 % or more (median 88 %) | §2.1, §2.4, §9 |
| Bright, daylight from above | `TileKind.Sky` and `LightField.AddDaylight` | §4 |
| Openings to a sky | Rays at the north rim of every opening (`Lighter`), the sky lying in spring water, crowns that sway | §4.3, §3.1, §3.4 |
| Grass, trees, flowers | New grounds and objects | §3 |
| Open-air sound | Wind and birds from the sky ground near the listener, heard from its side before the place is seen | §7 |
| A sky-like tint | The daylight itself: warm in the open, cool blue under the rim, and the blue is what spills outward | §4.2 |
| Back underground | The reverse of each of the above (§4.4), and the pond, which is never under the sky | §4.4, §9 |

### How a place under the sky ends (the owner's question)

How the game looks is the owner's, and the two references they gave for being out of doors do not agree with the cave's black frame: `02-forest-ruins` shows no black at all, and `05-lit-meadow` is "a bright yellow-lit clearing … falling off into dark grass". So the plan does not decide it. It builds one answer as the default and makes the others a change of one line of a definition.

**The edge of a place is its outermost band** (§2.1). Three edges, all three laid by the same rule:

| | The outer band | What is seen at the edge | In the tables |
| --- | --- | --- | --- |
| **Fringe** (the default) | 3 tiles of `grass`, which is not under the sky | Day falls off over grass: a third at the rim, then a sixth, a twelfth, a twenty-fourth, then nothing. The rock stands beyond, where no light reaches, so no black top stands beside full day | the meadow's `Bands` as written in §9 |
| **Black tops** | none: sky ground runs to the rock | Rock faces in the sun north of the place, tops seen half a tile in and then black, as everywhere in the cave | one line of the definition with two numbers in it: the same rule without its first band, radii 3 less |
| **Turfed rock** | 1 tile of `turfrock`, a wall whose top is turf | As black tops, but the half tile of top that is seen is green. The way in is cut through it | the same rule with its first band a wall |

Why the fringe is the default:
- It is what the owner's own meadow reference shows.
- It keeps the brightest thing in the game from standing beside the blackest.
- It doubles the twilight to six tiles (three of rim, three of fringe), which is what "back under ground" is felt in.
- It is the open ground round a place that the owner asks for, with no code: a band is a line.

The art lab renders all three beside the two references (`place-edges.png`, §14 step 14b) and the sheet goes into the owner's review pack (§18).

**Choosing black tops or turf reopens bays along the outline.** The fringe is a place's open ground all round. Without it, a round place meets the cave only where m13's rectangle bays reach it, which is never at its diagonals, so the first review's M2 (openness round a place) comes back. That is a line in `owner.md` beside the question, and work only if the owner chooses so. Turf seen deeper than half a tile is not among them: that would change decision 0023 (the owner's choice) and need painter and light code, so it is asked only if the owner picks turf.

The art rules hold throughout:
- Daylight is part of the one light picture, multiplied over the ground in whole art pixels (guide §5.9).
- Nothing soft stands: rays and halos are painted pictures added with `Lighter`, as halos already are.
- No shader, no outline, no pure black in a thing. Unlit ground is black because it is not seen.

## 2. How a natural place is defined and grown

### 2.1 The form

`Content/StructureForm.cs` gains `Ringed`. `StructureKind` gains `Ringed` (a `RingedRule?`), as it has `Grown`. What a place is felt as comes from its tiles (§5), so the kind names no biome.

`Content/RingedRule.cs`, `RingBand.cs`, `RingStrewn.cs`, `RingLies.cs` (data only, one type to a file):

```csharp
public sealed record RingedRule
{
    public int Lobes { get; init; } = 3;          // round lobes in a row; 1 is nearly a disc
    public int Smallest { get; init; } = 4;       // a lobe's radius, in tiles, drawn from Smallest to Largest
    public int Largest { get; init; } = 5;
    public int Step { get; init; } = 3;           // how far apart the lobes' middles stand along the row
    public int Strays { get; init; } = 1;         // how far a middle is moved from its station, along and across, at most
    public RingLies Lies { get; init; } = RingLies.Either;   // the row runs Across, Down, or Either (drawn)
    public required RingBand[] Bands { get; init; }   // from the outline inwards; the last fills the middle
    public RingStrewn[] Strewn { get; init; } = [];   // what is strewn, in this order
    public int Doors { get; init; } = 1;          // doors on its edge: 1 or 2
}
public sealed record RingBand(char Letter, int Deep);   // a letter of the kind's legend or the table; Deep 0 for the last
public sealed record RingStrewn
{
    public required char Letter { get; init; }   // what is strewn: a letter that lays its band's ground, with an object
    public required char On { get; init; }       // on tiles of the band of this letter
    public int OneIn { get; init; }              // one such tile in so many; 0 for a count instead
    public int Least { get; init; }              // a count drawn from Least to Most
    public int Most { get; init; }               // with OneIn, the most of them; 0 for no bound
    public int Apart { get; init; }              // no two nearer than this, across or down
}
```

A place's letters are its own (`StructureKind.Legend`, as the shrine's `s`): each names a ground, a wall or a ground with an object, by tile name. So a new place is a definition from its first tile to its last.

`Gen/Forms/Ringed.cs`, `string[] Lay(StructureRule rule, Mulberry32 random, out int visited)`, from the structure's own generator, in whole numbers only (`+ − × ÷`, comparisons; nothing of `Math` but `Abs`, `Min`, `Max`):

1. **Lobes.** The row's way is drawn (one draw of two, drawn even when `Lies` says which). Lobe `i` of `n` stands at `i · Step − ((n − 1) · Step) / 2` along the row, moved by `Between(−Strays, Strays)` along it and by another across it, with a radius `Between(Smallest, Largest)`. Every number is drawn before anything is decided. A tile is in a lobe if `(2dx)² + (2dy)² < (2r + 1)²`; the place is the tiles in any lobe.
2. **Depth.** A tile's depth is one more than the fewest steps, each to any of its eight neighbours, to a tile outside the place: a breadth-first search over the box. Band `k` takes the tiles whose depth lies in its span; the last band takes the rest. So a band one tile deep joins along its sides, never only at corners.
3. **The rectangle** is the place's bounding box and one tile of `?` all round.
4. **Doors** (`Doors` of them). For each, a side of the box is drawn (a second door takes another side). Of the place's tiles in the outermost row or column on that side, the one nearest the side's middle is taken (the first in reading order if two are as near), and the `?` beyond it, on the rectangle's edge, becomes `+`.
   - The door is on the edge and never at a corner: a lobe's outermost row never reaches its box's corner.
   - From the door inwards, any tiles of a band that is a wall become `G`: the way in is cut through. The first tile of a band feet stand on is `@` (for the first door) or `G`.
   - So `Laid.Go` is a tile the player can stand on, at the place's own threshold. `/go meadow` stands the player in its doorway, looking in.
5. **Strewn**, in table order, over its band's tiles in reading order.
   - With `OneIn`, a roll for every tile of the band, used or not, held to `Apart` and `Most`.
   - With `Least`/`Most`, a count is drawn and each is given up to 8 tries at a tile drawn among the band's.
   - Nothing is strewn on `@`, on a `G` of a way in, or on the tile inside a door.
   - **What blocks never cuts the walk.** Before a letter whose object blocks is written, the tiles feet can stand on (not a wall, not an edge, nothing blocking on them) are flooded from `@`, four ways, with that tile taken out. If any is no longer reached, the tile is given up (a try used, or the roll lost). So every bank and every glade between trees is walked to from the door, by construction.
6. `visited` counts the tiles the searches of steps 2 and 5 looked at, for the cost test.

`StructureRules` gains `Ringed(kind)`, refusing with a sentence:
- no rule; `Lobes` under 1; `Smallest` under 2; `Largest` under `Smallest`; `Step` or `Strays` under 0; `Doors` not 1 or 2;
- lobes that might part or pinch: with `D` the depths of all bands but the last, added, and `d² = (Step + 2·Strays)² + (2·Strays)²`, a rule of more than one lobe needs `4·Smallest² − d² ≥ 4·(D + 1)²` (the neck between two neighbours is wider than its bands are deep);
- no bands; a band's `Deep` under 1 (the last is 0); a band's letter that means nothing, or lays an object;
- a band that is a wall inside a band that is not (a wall band is an outer shell only);
- no band feet can stand on;
- **a ground that is not under the sky inside one that is** (the sky of a place is whole: no moat);
- a strewn letter that means nothing, lays no object, lays another ground than its `On` band's, or whose `On` is no band or a wall;
- a `Floor` named: a ringed kind's floor is its outermost band feet stand on, which `StructureRules` sets, so its `+`, `@` and `G` lie on that ground.

`StructureRules.Across` answers the true bound for it: `(Lobes − 1) · Step + 2 · Strays + 2 · Largest + 1`, and 2 for the ring of `?`. A kind that stands in plots must fit a plot's room (56), as now.

### 2.2 Placed by m13's machinery, as it is

- **Where:** `StructureSite`, as now. `Count` in the first area (`Plan.Sites.cs`, by cost, in table order). `OneIn` plots in the ring (`Plot.PlaceStructures`, by its own roll, cost and generator: `structures.<name>…`, so a kind added moves no other kind's draws).
- **The same whichever chunk is made first:** a `Laid` is resolved once from the seed and the plot. The `Lay` pass stamps every chunk's own part. `ChunkGen.Make` and `Tile` agree. Nothing is carried between chunks.
- **Open ground near it, as m13 final has it:** before each door whose way out is ground that opens, a clearing (`Clearing.Before`, `Clearing.Fit`: a blob of radius 3 three tiles out, and a lobe). Round the rectangle, bays (`Clearing.BaysOf`, one to 24 tiles of its edge, `Laid.Hugs`), which open only the cave and the `?` that reach the edge. A round place leaves `?` in its rectangle's corners, so a bay near a corner opens a hollow beside the place that may not touch it. That is left so: it is cave near a place, and decision 0053 says why an open ring all round was dropped.
- **The edge of the place itself** is its outer band (§1): a fringe of grass by default. Between the bays the rock comes up to the fringe.
- **Reached by walking, or by digging what the player can break:** each door's stub is joined to the plot's ways by `Joining.Join(…, roots: true)`. Where no bend goes clear it stands behind the biome's rock: mossrock (threshold 60) or basalt, both broken by the stone pick. A broad place has two doors on two sides, so the plot's ways can pass through it and not only round it.
- **Nothing lies loose in it** (`Cell.Laid`). Pits under it are written over by its letters.
- **`Laid.cs` changes by nothing** but `LettersOf`'s case.

**m13's nit, taken in step 3 with the version.** `Clearing.BaysOf` draws a bay's place along the edge, its distance out and its radius with `Hash.Below(x + i, y, salt, …)`, `Hash.Below(x, y + i, salt, …)` and `Hash.Below(x − i, y − i, salt, …)`. For the first bay (`i` = 0) all three read the same bits, so its distance and radius always go together. The fix: one number for the structure, `int own = unchecked((int)Hash.Bits(x, y, salt))`, then `Hash.Below(i, 0, own, stretch)`, `Hash.Below(i, 1, own, …)` and `Hash.Below(i, 2, own, …)`: the index and a role in each call. It moves every bay, so it goes in with the first push that raises the version.

### 2.3 Letters

**Seven new fixed letters, for grounds only**, go into `Gen/Letters.cs` after the grep CLAUDE.md asks for:

| Letter | Means | Letter | Means |
| --- | --- | --- | --- |
| `~` | still water | `=` | spring water |
| `_` | silt | `-` | sky silt |
| `"` | grass | `^` | sky grass |
| `'` | sky petalfall | | |

Why fixed letters at all: test maps (`TextMap`) know only fixed letters, and the tests of feet, light and paint need maps with water and sky in them. Why no more: a fixed letter widens the table every text map is read by, and m13 already gives a structure letters of its own. A test that wants a tree or a lily sets the object on its map's tile.

`GenTests.Letter`, which writes the golden text, gains a line for each new pair of ground and object the golden areas meet (it has `:` for stone ground, which is why silt is `_`).

### 2.4 The sizes, measured

The rule of §2.1 with the numbers of §9, 3,000 lays of each (`sim/places2.py`). Least, median, most:

| Place | Across | Down | Tiles | Its sky, across | Its sky, down | Of a 30 × 17 screen at its middle: its ground, sky |
| --- | --- | --- | --- | --- | --- | --- |
| Meadow | 45, 48, 51 | 29, 32, 33 | 1,125, 1,240, 1,369 | 39, 42, 45 | 23, 26, 27 | 100 %; 98 % at least, median 100 % |
| Grove | 35, 39, 43 | 23, 27, 29 | 697, 850, 1,013 | 29, 33, 37 | 17, 21, 23 | 98 % at least; 73 % at least, median 88 % |
| Glade | 23, 26, 29 | 19, 21, 23 | 369, 444, 519 | 17, 20, 23 | 13, 15, 17 | median 78 %; median 38 % |
| Skywell | 15, 18, 22 | 15, 18, 22 | 192, 252, 314 | 11, 14, 18 | 11, 14, 18 | a pocket |
| Pond | 9, 13, 19 | 9, 13, 19 | 105, 149, 193 | none | none | a pocket |

In the same 3,000 lays no band was in pieces, no sky had a moat, and no walk was cut.

How often a rectangle of that size fits, measured on m14's real plans (30 seeds, 1,254 plots of mossdeep; 300 seeds for the first area):

| Place | Its rectangle | Fits, of the plots that roll it |
| --- | --- | --- |
| Meadow | 47 × 31 to 53 × 35 | 35 to 38 % with the plot's other structures placed first, 55 to 58 % placed first itself (the plot's order is by cost, so the truth lies between) |
| Grove | 37 × 25 to 45 × 31 | about 40 % and 60 % |
| Skywell | 17 × 17 to 24 × 24 | about 55 % and 75 % |
| Pond | 11 × 11 to 21 × 21 | about 67 % and 80 % |
| Glade (first area) | 25 × 21 to 31 × 25 | 94 to 98 % of seeds, laid first (79 % laid after the shrines) |
| Pond (first area) | as above | about 97 % of seeds, laid second; both shrines still fit after them in every seed |

What follows from the measures:
- **A ringed kind gets no more tries.** Eight tries in place of `PlaceTries` (4) add one point: a plot that will not hold a meadow is at a biome's border or holds a barrow. Where it does not fit, nothing is placed. `OneIn` is set with that in mind (§9).
- **No broad meadow stands in the first area.** A rectangle of 49 × 33 fits there in 5 % of seeds. A stone pick cannot yet break a gate's seal, so the first area is all a player meets without the console. That is why the glade is in the plan: a pocket of sky about 20 by 15, the first taste of outside.
- **The glade and the pond are the first lines of `Structures.cs`**, the largest first, because the first area is placed in table order and a shrine (9 × 9) fits anywhere. That moves the shrines of every seed, with the version.
- Test 14 prints these shares again from the built game and holds a floor under each.

## 3. The new tiles, and how each is drawn

`Content/TileKind.cs` gains two fields for ground, with flat arrays in `Tiles` built once (`Tiles.IsEdge`, `Tiles.IsSky`, guide §8.3):
- `Edge`: ground no feet stand on. It stops feet and nothing else, as a pit does (guide §8.5).
- `Sky`: ground open to the sky (§4).

**A ground under the sky is a tile of its own** that looks, ranks and sounds as the ground it is the open-air kind of. So "is this under the sky" stays one fact of one tile, which the simulation, the light, the rays and the sound all read, and a band chooses it by naming its ground. Grass can then run on into the dark, and a bank can lie in the sun at an oasis and in the dark at a pond.

New lines of `Tiles.All`, appended after the last id of the base (m15's come first). Names never change; titles are the owner's.

| Name | Layer | Family | Rules | What it is |
| --- | --- | --- | --- | --- |
| `still-water` | ground | water | `Edge`, rank 0 | the pond's water: dark, mossy, still |
| `spring-water` | ground | water | `Edge`, `Sky`, rank 0 | the skywell's pool: clear, the sky in it |
| `silt` | ground | earth | rank 6 | a pale wet bank |
| `sky-silt` | ground | earth | `Sky`, rank 6 | the same bank in the sun |
| `grass` | ground | grass | rank 7 | grass at the light's edge |
| `sky-grass` | ground | grass | `Sky`, rank 7 | the same grass under the sky |
| `sky-petalfall` | ground | grass | `Sky`, rank 8 | grass strewn with fallen petals |
| `turfrock` | wall | stone | under loam; health and threshold as mossrock's (300, 60), drops stone | rock with turf on its top: laid only by the turfed edge of §1. Taken out again if the owner does not choose it |
| `flowers` | object | leaf | flat, health 1, drops `bloom` 1–2, leaves `flower-stems` | a cluster of blooms |
| `flower-stems` | object | leaf | flat, health 1, drops nothing | what picking leaves; timed (§8) |
| `blossom-tree` | object | bough | blocks (not low), health 60, drops `blossom` 1–3, leaves `bare-tree` | a tree in bloom |
| `bare-tree` | object | bough | blocks (not low), health 0 | the same tree, gathered; timed (§8) |
| `reeds` | object | leaf | stands, blocks nothing, health 0 | tall reeds a figure walks through |
| `pale-lily` | object | leaf | flat, health 0, `Light` (reach 4, a pale blue-green) | the pond's light, on the water |
| `greatfern` | object | bough | blocks (not low), health 0 | the skywell's tree |

Lilies and reeds have health 0: a stray swing must not put out a pond's light for good, and nothing brings a lily back. Whether they may be gathered is the owner's (§18).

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

**Two grounds, one material.** `TerrainLooks` gives `sky-grass` the look of `grass` and `sky-silt` that of `silt`, and says which tile a look is first of (`TerrainLooks.Material(id)`). `GroundColour` and `DetailOf` take that tile for their salt. The two rank alike, so `OpenTile` draws no rim between them, and grain, patches and decals run across the line. A test paints a field of one beside a field of both and finds the same pixels.

### 3.1 Still water (ground, flat)

Water is a `GroundLook` like any ground. So everything generic already works: a wall's shadow on it (`Shadow`, `DeepShadow`), the floor run under a wall's edge (`UnderWall`), and the bank's curve. Water ranks lowest, so every ground beside it bulges over it by `Wobble.Bulge` with its own darker rim. The shoreline is a curve with no code of its own.

`GroundLook` gains `Water` (a `WaterLook?`: its tones by depth, its glint, its lip). Where it is set, `TerrainPainter.OpenTile` takes the pixel from a new `WaterColour`, in a new part `TerrainPainter.Water.cs`:
- **Depth** is the distance from the pixel to the nearest tile that is not water, within two tiles, measured through the same bulge as the bank. So no tile grid shows. It gives three tones: a wet dark line a pixel wide under the bank, pale shallows for two or three pixels, then the body.
- **The north bank shows its cut edge**, as a pit's north side does (`PitColour`'s idea, in the bank's `Edge` and `Shadow` tones, never `Void`). The bank stands above the water.
- **Glints** are its decals: short level strokes of its lightest tone, placed by the place's hash, on the body only. They are still: nothing moves, as the brief asks.
- **Still water** is dark and green, with few glints.
- **Spring water** is bright, with broad pale patches (the look's `Patches`) and more glints: the sky lying in it.

The `Root` table and `Distance` are widened to reach two tiles. `TerrainTests`' two tests of the painter (a place comes out the same whatever is painted with it; a change reaches no further than `Reads`) hold it. `TerrainPainter.WaterMeasured` counts the tiles a water pixel measures to, for the cost test: at most 24.

### 3.2 Grass, petalfall and silt (ground, flat)

Each is a `GroundLook` in `TerrainLooks.cs`: tones, edge, shadows, grain, patches and decals.
- **Grass:** `Leaf` tones, a little more grain than loam. Its decals are tufts of two to four blades with light tips, a sprig, clover dots and a pebble, in most tiles (`DecalTiles` high, thick here and bare there by the density drift that is already there).
- **Petalfall:** grass's tones, with decals of petals in two `Blossom` tones, single and in small drifts.
- **Silt:** pale and fine, with ripple marks and a few pebbles.

No painter code is needed for these but the material's salt above.

**Turfrock** is a `WallLook`, tones only, as every wall's is: mossrock's face, and `Leaf` tones for the stones of its top, darker than grass so that it stands off it. `TerrainTests.AWallStandsOffTheGroundOfItsOwnRock` holds it against loam (its `Under`), and against grass and sky grass, the grounds its band is laid beside.

### 3.3 Flowers and stems (flat objects)

They are painted with the ground inside their own tile (`TerrainPainter.FlatObjects`), in no list of what stands.

**What is new: designs.** Today a flat kind has one picture, which would put the same cluster on every tile of a field and break style rule 4. `ObjectArt.Designs(kind)` says how many pictures a kind has:
- 1 for the kinds there are;
- 6 for flowers: three arrangements in white (`Bone`), gold and violet (`Bloom`), each with `Leaf` stems;
- 2 for stems.

A tile takes one by a hash of its place, from the half of the list that goes with its square of the chessboard, mirrored by another bit. This is `DetailOf`'s rule, so two tiles side by side never match.

`FlatRamps` gains `Leaf`, `Bloom`, `Blossom` and `Bone`, so a flower at a wall's foot steps down its own ramp in the shadow.

### 3.4 Trees, reeds and the greatfern (what stands)

Each is a picture with hard edges, every pixel wholly there or not (`ArtTests.WhatStandsHasHardEdges`), anchored at the middle of its trunk's foot, with a ground shadow (`ShadowWidth`).

**Measured first.** Before a tree is painted, the builder measures the trees of references `09-trees-sheet`, `10-blossom-trees` and `11-blossom-tree` at the references' own scale: how wide and high a crown is against a tile and against the figure, and how much of the height is trunk. The sizes below are guesses until then, and the measures go into `docs/art/log.md`.

- **Blossom tree:** about 26 wide and 34 high.
  - A leaning `Wood` trunk, and a crown of three or four uneven masses in `Blossom` tones.
  - Lit from the upper left; its edge a darker rose, never ink.
  - Three designs, chosen by the place and mirrored, so a grove is no row of copies.
  - Drawn at true size from a line of action, with no circles and no mirrored halves (guide §6).
- **Bare tree:** the same three trunks and boughs, with a few buds.
- **Greatfern:** about 22 by 26; a short scaled trunk and arching fronds in `Leaf`.
- **Reeds:** 12 by 18; blades and two seed heads. They block nothing, so a figure south of them is drawn over them and one north of them behind, by the base line alone.

**Crowns sway** (taken from the review; guide §5.8 notes the model's trees sway). A blossom tree and a greatfern have three frames: the crown's masses a pixel to the left, in the middle, a pixel to the right, over the same trunk, each frame a hard-edged picture.
- `ObjectArt.Paint(kind, frame)` already takes a number: it is now `design × Frames(kind) + frame`.
- `WorldRenderer.ObjectFrame` gives the design by the place and the frame by the clock, at the kind's own rate (`ObjectArt.FrameRate`: a flame's as now, a crown's a step every 0.9 s through left, middle, right, middle), each tree out of step with the next by a hash.
- What stands is drawn each frame from the chunk's list, so a frame is another picture of the atlas and nothing is baked again.
- `Look.CrownsSway` turns it off in one line, if the owner would rather they stood still. It is a constant that sets the renderer's own setting (`WorldRenderer.CrownsSway`), passed to `ObjectFrame`, so a test makes a renderer with it off and no static is written (guide §2).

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
  - Its halo is drawn in the halo pass like any light's, where its picture's `GlowCentre` falls when the picture is laid at `ObjectArt.FlatSpot`. Its colour and radius are `ObjectArt.Halo(kind)`'s; the default is today's, so torches and glowcaps do not change.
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

1. **Which tiles.** `LightField.Begin` notes sky ground as it notes walls (the chunk is in hand), over the field and `Daylight.Deep` (3) tiles further each way, in an array of its own.
2. **Depth under the opening.** A two-pass sweep over that array gives each sky tile its distance, in steps to any of eight neighbours, from the nearest tile that is not sky ground, capped at `Deep`. Under the rim the sky is narrower.
3. **The light.** An open sky tile of the field takes `Lerp(Daylight.Shade, Daylight.Sun, (depth − 1) / (Deep − 1)) × strength × drift`: `Shade` at the rim, `Sun` from the third tile in.
   - `Sun` is a warm white (about 255, 248, 226).
   - `Shade` is a cool sky blue at about a third of the strength.
   - `drift` is a slow field of noise over the place, moved by the clock (`1 − 0.14 × noise`, a wavelength of about 9 tiles, a third of a tile a second): cloud shadow passing over grass. It comes from the clock and the place, and nothing is stored.
   - A wall takes none, as with stamps. Its top and face are lit from the floor beside it, so rock that stands at a place's edge stands in sun.
4. **`Finish` is unchanged.** The cap at 1, then the bounce: three steps at a half into darker open neighbours. That bounce is the spill of day over the fringe and into the cave mouth, and what spills is the rim's blue.

So the sky tint asked for is the light itself: warm where the sky is wide, blue where it is narrow, and blue on the ground outside. It lies in the one light picture, multiplied over the ground in whole art pixels. No overlay, no shader.

**A wall on sky ground leaves the sky open.** Sky is read from the ground alone, so a wall the player builds in a meadow changes neither the depth of the tiles round it nor the rays: the roof is still open above it. The wall itself takes no light, as no wall does, and is lit from the ground beside it.

Two things keep it exact:
- **The margin.** `WorkOutLight` begins the field 4 tiles past the tiles that can show (it is 1 today): 1 for the blend between tiles and 3 for the bounces. Depth is exact at every tile of the field, because the sky is read 3 further. So a tile's light is the same whichever view it is seen in, by construction, and a test compares two views (it fails with the margin at 1).
- Daylight is no stamp, so `StampsMade` and the "still view makes none" test stand.

Cost: the field grows from 34 × 27 to 40 × 33 tiles on a 16:9 window (918 to 1,320); one more read a tile in `Begin` over 46 × 39; two sweeps, and one noise a sky tile. No allocation.

### 4.3 The sky that is seen

The ceiling is never in the picture, so the sky shows by what it does:
- **Rays.** A sky tile whose north neighbour is not sky ground is on an opening's north rim.
  - `ChunkBaker` lists such tiles (`BakedChunk.Rays`, made from the tiles as `Lights` is).
  - One in three, by a hash, carries a ray: a soft slanted streak from the upper left, 5 to 7 pixels wide and 20 to 30 long, in `Daylight.Sun`.
  - It is painted in steps with a checked edge as `ArtLibrary.Halo` is (`ArtLibrary.Ray`), and added with `Lighter` in the halo pass.
  - Its strength breathes slowly by the clock.
  - It crosses the ground north of the opening (the fringe, by default), which is where light through a hole in the roof would show.
  - At the skywell, two or three rays at its north rim are the shaft of light, falling over its fringe. At a meadow, a curtain of them marks where the roof ends.
- **The sky in water:** spring water's pale patches and glints (§3.1).
- **Cloud shadow:** the drift (§4.2).
- **Crowns that sway, petals and wings in the air** (§3.4, §3.5, §6).

### 4.4 The way in and the way back

Walking from the cave toward a meadow, with the measured numbers (a player walks 4.5 tiles a second):
1. **Heard first.** Wind and birds reach 22 tiles (`Soundscape.Hearing`), and a 16:9 window shows 15. They come from the side the place is on, faint and seldom, then nearer and oftener (§7.2).
2. **Then seen.** Rays across the dark ahead, and the faint blue of the fringe.
3. **The threshold.** Three tiles of fringe (a twenty-fourth, a twelfth, a sixth of full day), then three tiles of rim (a third, two thirds, full). Six tiles: a second and a third of walking. The carried light (3.6 tiles, dim) is drowned.
4. **Inside.** The place is felt from the first tile of its fringe (§5). After the name's one-second hold, its title shows and the song crosses over two seconds to the open-air piece (§7.3): about a tile and a half into the daylight.

Walking out is each of those backwards:
- the light narrows to what the player carries;
- the wind falls behind, on the side left;
- about seven tiles past the last sky tile, the cave's name shows and its song returns in its minor.

The pond never has any of it, and the skywell and the glade have it for a few tiles. That is the "back under ground" the owner asks for, in one continuous world.

## 5. A place is felt from its tiles: biomes of places

A place is felt as a biome of its own, as the brief says. Everything that reads the felt biome then works unchanged: `PlaceName`, the song (`Playing.FollowSong`), `/felt`, and a spawn line's `Biome`.

**From what is there, never from where it was laid.** Decision 0060 and the owner's "Terraria-like" both say a biome is felt from the tiles, never from the map, and a place is no exception. Today no play changes ground, but the day it can (the guide lists dug and watered ground), a place must be felt as it then is. So a place is felt by a felt rule like any biome's.

**Not by counting a chunk alone.** m14 feels a biome from the tiles counted in a chunk or the nine round it. A place laid across the chunk grid would then be named a chunk late or early, and a grove would lose its song in the sun (the first review measured one grove in ten with two fifths of its ground in a chunk not felt as it). So a place's rule has two additions, which make its border its own outline:

- **A gate underfoot.** `FeltRule.Underfoot` names grounds. A rule that has one is felt at a tile only if the tile's own ground is one of them: one read of the world, O(1), resolved into a flat array of yes or no by tile id (`Feeling.Underfoot`).
- **Counted near.** `FeltOver.Near` counts the rule's tiles in the square of `Reach` (6) round the tile, 13 × 13, read from the world chunk by chunk (the census holds the world). It is done only once a gate has passed, so it costs nothing off a place, and it is one pass for every gated rule that passed: the counts of each tile the gated rules name, in a kept array by tile id, cleared after. About 170 reads a layer a rule names; nothing allocated.
- `Felt.Strongest` takes the gated rules with the others: the highest rank, then the strongest, then the first in the table. `Felt.Counted` and `/felt` answer for a gated rule by its own square.
- **`Spawning.FeltNear` leaves gated rules out** (`Felt.Strongest(x, y, gated: false)`): it reads chunks' corners, which say nothing of a place. A line of a biome of places is judged by its ground in the census instead (§6.3).

The lines (`Biomes.cs`), with titles from §9. Counts and `AtLeast` are first numbers; step 8's probe (test 26) sets them:

| Biome of places | Felt in | Underfoot | Counts, within 6 | At least | Rank | Song |
| --- | --- | --- | --- | --- | --- | --- |
| meadow | the meadow and the glade | grass, sky-grass | sky-grass 1 | 12 | 4 | daylight |
| grove | the grove | grass, sky-grass, sky-petalfall | sky-petalfall 1 | 4 | 5 | daylight |
| skywell | the skywell | grass, sky-grass, sky-silt | sky-silt 1, spring-water 1 | 4 | 5 | daylight |
| pond | the pond | silt | still-water 1 | 6 | 4 | "" (the cave's) |

- The grove and the skywell outrank the meadow, because their rims are grass and sky grass too. A meadow holds no petalfall, spring water or sky silt within 6 tiles of its own ground unless another place lies that close.
- **The timing, as §4.4 wants.** The gate opens on the fringe's first tile, where the place's own ground is 3 to 6 tiles in. After the one-second hold (4.5 tiles) the name shows about a tile and a half into the sky. Going out, it shuts 3 tiles past the last sky tile, and the name changes about 7.5 tiles past it. Both are within test 25's 9 tiles.
- A wall built on a place's ground leaves the ground under it, which still counts; a place stays what its ground makes it.
- Ranks 4 and 5 are above every biome of the map (1 to 3), so a place is felt over the cave it lies in.

**A biome may have no zone.** `BiomeKind.Zone = ""` is a biome of places: never on the map, only felt.
- `Wall` and `Ground` lose `required`. `BiomeRules` still refuses a biome of a zone without them.
- For a biome of places, `BiomeRules` gives `Zone = −1` and refuses, with a sentence: one with no felt line, or whose felt line has no `Underfoot` (it would be felt off its own ground); and one with any rule of generation (seam, patch, open, pits, loose, hollows, a share). A felt line's `Underfoot` names grounds, and `Near` needs a `Reach` of 1 to 15 (a square that reads at most the 3 × 3 chunks round the tile).
- `StructureRules` refuses a site in a biome of places.
- No zone lists it, so `BiomeMap.At` never gives it, and generation never reads it.
- Guards where biomes are gone through by index:
  - `BiomeMap.MiddlesOf` and `NearestOf`;
  - `Commands.Go`, `Commands.Find` and `Commands.Names` (`/go meadow` answers by the structure of that name, through `Commands.Structures`);
  - `WorldMapView`;
  - `tools/ArtLab/Subjects.Biomes.cs`;
  - `Spawning.FeltNear`, which leaves gated rules out (above).

What follows:
- A tile felt as a place is not felt as mossdeep, so mossdeep's lines bring nothing onto it. With §4.1, a place under the sky is calm. Creatures may still wander in.
- A world made by hand feels its places as a planned one does: its tiles are all that is read. So a test of what is felt at a place may use a text map.

## 6. Critters, as lines in m14's spawn table

### 6.1 The kinds

`CreatureKind` gains:
- `Critter`: harmless. It never notices, chases or strikes.
- `Flies`: its body crosses edges and low things (`Body.Crosses`).
- `Keeps`: grounds by name it keeps to, resolved once into ids in `Creatures` (content naming content).
- `Call`: a sound it makes now and then, "" for none (§7.2).

Two lines of `Creatures.cs` (names are the owner's, §18), each of a family that `BodySounds.ByFamily` has from the step that adds them:
- **motewing:** flies; keeps to sky grass and sky petalfall; no call.
- **mudhop:** keeps to silt, sky silt, grass and sky grass; calls.

`Side` gains `Critter`, and `Sides.Hostile` answers no for it either way. So no blow or shot lands on one, nothing is dropped, and no skill is trained on them. `Mobs.Make` sets the side and what the body crosses from the kind.

`Idle.Step` is the only state a critter is ever in:
- It does not ask `Mobs.Sees`.
- It wanders as any creature does, with the same draws.
- Where the tile half a tile ahead is not one it keeps to, and the tile it stands on is, it turns its wander back.

No new state, no new saved field. A critter is saved and hashed as any `Mob` is, by its kind's name.

### 6.2 The lines (`Spawns.cs`)

| Creature | Felt biome | On | Light | After | Group | One in | Cap | Crowd |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| motewing | meadow | sky-grass | any | 120 | 2–3 | 2 | 12 | 5 |
| motewing | grove | sky-petalfall, sky-grass | any | 120 | 1–2 | 2 | 12 | 5 |
| mudhop | pond | silt | any | 120 | 1 | 2 | 12 | 2 |
| mudhop | skywell | sky-silt, sky-grass | any | 120 | 1 | 2 | 12 | 2 |

- **Critters keep the calm.** `After = 120`, as the hollows' line has. So m14's "at the start of a new world nothing is tried for two minutes" and `ABeatNoLineCanPassDrawsNothing` stand as they are. A pond found in a new world's first two minutes is heard and not yet lived in.
- **A cap does not starve a place.** Caps are counted by kind across lines, so a cap of 6 would let a grove's wings shut a meadow's line. `Cap` is the critters' whole purse (12), and `Crowd`, which counts within 12 tiles of the place, keeps any one spot from filling.

### 6.3 What the director needs

As built, the director cannot keep a small place alive, for two reasons.

**1. One purse.** `Spawning.Most` (10) counts every roaming creature, so a meadow's wings would starve the caves of mossbacks, and a line's `Crowd` counts every creature within 12 tiles, so wings would keep mossbacks away. Critters are counted apart: `Spawning.MostCritters` (12) beside `Most`. Four spots in the code know the one purse, and all four change:
- `CountRoaming` counts `roamingAll` (not critters) and `crittersAll`.
- `Beat` returns before any try only when both purses are spent. `Holds` asks the line's own: `Room(line) > 0`, where `Room` is `MostCritters − crittersAll` for a critter's line and `Most − roamingAll` for any other.
- `Bring` cuts a group by `Room(line)` where it cuts by `Most − roamingAll` today.
- `Crowded(x, y, critters)` counts critters for a critter's line and the rest for any other.

**2. The band.** Creatures come 30 to 44 tiles from the player, and a try is a tile drawn anywhere in a square of 89. A pond's bank is hit by about one try in two hundred. And nothing comes nearer than 30 tiles, so a place the player has walked into empty stays empty. So a beat gets **one try aimed at a place**:
- **A line of a place** is a line whose biome is a biome of places. `SpawnRules` refuses one with no `On`: its grounds are what it is aimed at.
- **The grounds near**, from the census, once a beat, before `AnyCouldPass`: for the lines of places whose wait is over and whose purse has room, the chunks in the band's square (7 × 7 or so) that count any of their `On` grounds, each with that count, into a kept list. It reads about 49 chunks' counts, is a function of the world and the player's tile, and draws nothing. It works in a world made by hand as in a planned one, and it plans no plot in the director's turn.
- **`AnyCouldPass`** takes a line of a place as able to pass only if some chunk in that list counts its grounds. `FeltNear` cannot say: it reads chunks' corners, and it stops at the first chunk where nothing is felt.
- **The try**, after the band's tries have brought nothing and flooded nothing, and only if the list is not empty: one chunk of it is drawn (no draw where there is one), then `n` below its count (no draw for one), and the try is the `n`-th tile of that chunk, in reading order, whose ground is one of those grounds (at most 256 reads). It is held to everything any place is held to: in the band, standable, the lines in table order, no lit closed home, the group.
- The draws are a function of the saved state alone (the world's tiles and the player's place), so save, load and play on still equals playing straight through. A beat still floods at most once. `Spawning.Aimed` counts them for tests.
- By the arithmetic: a meadow is in the band for all of a walk in (from 44 tiles off its near edge until the player is inside), about 29 beats, and an aimed try always lands on its ground, in the band about half the time. A walk in should find a group nearly always; a pond, which is in the band for about 9 beats of a walk in, most walks.

Step 16 measures it (test 46) and sets `OneIn` from what it finds.

**m14's tests that change, named:**
- `SpawningTests.HowOftenTheyComeToAPlayerStandingStill` asserts "never more than `Spawning.Most` roaming": it becomes never more than `Most` that are not critters and `MostCritters` that are. Its "nothing comes in the calm" stands.
- `SpawnCostTests.ABeatTriesAtMostThreePlacesAndFloodsAtMostOnce` becomes three places and one aimed, and one flood.
- `SpawningTests.TheGamesLinesBringTheirCreaturesWhereTheySay` plays the game's own lines with no wait. It gains a branch for each place: a motewing on sky ground felt as the meadow or the grove, a mudhop on a bank felt as the pond or the skywell, and a critter may come on a lit tile.
- `ABeatNoLineCanPassDrawsNothing` stands as it is: its cave is made by hand, so no place is near, and at the start of a new world every line waits.
- `CapsAndCrowdsHold` and the others that give their own tables stand. Step 16 greps for every test that plays `Spawns.All` and reads each against this list.

Notes:
- Critters roam and are let go like any creature the director brought (decision 0063).
- A pond sealed in rock is closed but not lit to the director: `InLitHome` floods only tiles feet can enter, so it never visits the water and never meets a lily. Mudhops come to a sealed pond's bank all the same, and it is alive when the player digs in.

### 6.4 Their pictures

`CreatureArt` gains two figures in three facings each, as every creature has.
- **Motewing:** about 7 by 6, with two wing frames.
- **Mudhop:** about 8 by 6.
- `ArtLibrary.Creature` takes a frame; `CreatureArt.Frames(kind)` says how many.
- `Scene` gives a motewing a few pixels of height that bob by the clock and its id, and a mudhop a small arc while it moves.
- The art lab shows them and does not score them: the references' creatures are figures, and these are specks.

## 7. Sound

Sound is in the line (m11, merged into m14 at `7d65e11`).

### 7.1 By family (the second layer)

`SoundTests` asks that every tile's family be in `TileSounds.ByFamily`. So **step 1 adds the four new families with names that exist**, and step 9 gives them their own:

| Family | Step 1 (names that exist) | Step 9 |
| --- | --- | --- |
| grass | step `step.earth`, the rest "" | step `step.grass` |
| water | all "" | all "" |
| leaf | all "" | break `pick.leaf` |
| bough | dig `dig.wood`, break `break.wood`, too hard `clank` | dig and break `shake.bough` |

`SoundNames.All` takes the new names in at step 9. The two tests that read both ways (every name is in the library; every sound in it is named) hold at every step.

### 7.2 Ambient sound is the client's (the third layer)

**The table.** `Content/AmbientRule.cs` and `Content/Ambience.cs`: what a kind of tile gives of itself, a line each. Names come from a table, never from quotes in code.

| Sound | From tiles of family | Under the sky only | Wait, seconds | Full at | Its tape, at most | `Most` |
| --- | --- | --- | --- | --- | --- | --- |
| `wind.grass` | grass | yes | 1.6 to 3.0 | 120 tiles | 3.0 s | 2 |
| `bird.far` | grass | yes | 3 to 8 | 120 | 1.2 s | 1 |
| `rustle.bough` | bough | no | 2 to 5 | 6 | 1.5 s | 1 |
| `bird.song` | bough | no | 4 to 9 | 6 | 1.5 s | 1 |
| `lap.water` | water | no | 0.8 to 1.6 | 30 | 1.2 s | 2 |

**How it plays.** `Audio/Soundscape.Ambient.cs`, `Frame(double dt)`, called by `Playing` each frame, on real time and with the soundscape's own `Mulberry32`:
- **A scan, every half second:** the tiles within `Hearing` of the listener (a square of 45, chunk by chunk as `LightField.Begin` reads), their ground's and object's family and whether the ground is sky. For each line it keeps how many tiles give it, the nearest, and one drawn among them (a reservoir draw).
- **Each line has a wait of its own.** When it is over, the next is drawn from the line's range. If any tile gives the sound, it plays once with the chance `min(1, count / Full)`, drawn from the soundscape's own source: from the side of the drawn tile, at the nearest tile's gain (`Placed`), times `min(1, count / Full)`, at `AmbientLevel`.
- So a sound starts at most once per wait, whatever the place, and a place far off or small is seldomer as well as fainter, as §4.4 says. A pond's lapping is as loud as its water is wide and near; a meadow's wind comes from where the meadow is; a lone tile of grass is next to silent and seldom; the fringe, which is not under the sky, has no wind.
- **No voice ever gives way.** A line's tape, played at the slowest rate its pitch stray allows, is no longer than `Most` times its shortest wait (a test reads the table and the library), so a new swell never cuts the last. Ambience holds at most 7 voices of the mixer's 48, and 8 with a call.
- **For each creature within hearing** whose kind has a `Call`: a wait of its own, 6 to 14 seconds, by its id. This and the call's recipe come with step 17, when a kind first has a call, so that the library never holds a sound nothing names.
- It reads tiles and bodies and changes nothing. The simulation says nothing and draws nothing, so the world plays out the same with or without it (a test compares hashes).
- It allocates nothing.

`MixCounters` gains `GaveWay` (voices that gave way to another), written as its other counters are, so a test can say none did.

The library gains `SoundLibrary.Places.cs`: `step.grass`, `wind.grass` (a swell of two or three seconds), `bird.far`, `bird.song`, `rustle.bough`, `lap.water`, `pick.leaf`, `shake.bough`, and at step 17 `call.mudhop`. Each is a recipe of the gestures there are (`Swish`, `Ting`, `Burst`, `Grains`).

The mixer has no loop. Overlapping swells are the bed, and nothing else in the engine changes.

### 7.3 Music by the felt place

The song already follows the biome the name settled on (`PlaceName.Biome`, `Playing.FollowSong`, `Music.For`). What is added:
- `Music.Daylight.cs`: a song as text, our own, in F major (the cave's piece is in D minor, its relative), at the cave's 70 beats a minute. Flute and pluck over the pad and bass. It goes into `Music.Songs`.
- The move between the two is a change of light, not of key signature or pulse.
- `BiomeKind.Song` is `daylight` for meadow, grove and skywell, and "" for the pond.
- With §5, the name and the song change where the light does: within 9 tiles of the first sky tile going in and of the last going out, which is two seconds of walking (test 25). The hold is a second, so it cannot be nearer.

## 8. Growth that comes back (m15's time written down)

Lines of m15's `Growths.cs`:

| Tile | Becomes | After – Within | What it is |
| --- | --- | --- | --- |
| flower-stems | flowers | 5–9 min | flowers picked come back |
| bare-tree | blossom-tree | 8–14 min | blossoms gathered come back |

- Picking is m15's `TileKind.Leaves` and `DropsUpTo`, through `Digging.Strike` and `Luck.Count`.
- A timer is set by `Growth` as it hears the tile change. It is exact near or away, and bounded by what was picked. Generation lays flowers and trees in bloom, never stems or bare trees, so nothing generated is timed.
- **Nothing spreads.** Each line changes the tile it is on.
- **One rule of m15 is relaxed.** `GrowthRules` refuses a timed tile or a result that blocks, so that a timer never traps a body or closes a way. A bare tree and a tree in bloom block alike, so nothing changes for a body when one becomes the other.
  - The refusal becomes: a line whose tile and result differ in what they stop (`Blocks`, `Low`).
  - Decision 0076 says so.
- **Blossoms fall at the gatherer's feet.** `Digging.Strike` bursts a drop at the middle of the tile, and a blossom tree leaves a bare tree there, which blocks: the drop would lie inside it, where no player reaches. Where what a tile leaves blocks, the drop is burst at the striker's body instead. A test gathers a tree and takes the blossoms up.
- A bare tree cannot be felled (health 0), so a grove stands for ever. The owner may want wood from trees (§18).
- Stems are cleared at a stroke and come back as flowers. Reeds and lilies are not taken at all (§3).

## 9. The places

All five in `Structures.cs`, the glade and the pond first (§2.4). The fringe is the default edge of §1.

| Place | Feeling | Stands in | Shape | Bands (outside in) | Strewn | Doors |
| --- | --- | --- | --- | --- | --- | --- |
| **Glade** | a first taste of outside | hollows, 1 | 2 lobes of 9–10, step 6, strays 1, across | grass 3, sky-grass | flowers one tile in 6; 1–2 blossom trees | 1 |
| **Pond** | underground | hollows, 1; mossdeep, one plot in 3 | 3 lobes of 4–5, step 3, strays 1, either way | silt 1, still water | reeds one in 3; pale lilies 2–4, 2 apart | 1 |
| **Meadow** | under the sky | mossdeep, one plot in 4 | 3 lobes of 14–15, step 9, strays 1, across | grass 3, sky-grass | flowers one tile in 5 | 2 |
| **Blossom grove** | under the sky | mossdeep, one plot in 5 | 3 lobes of 11–13, step 7, strays 1, across | grass 3, sky-grass 2, sky-petalfall | 20–28 blossom trees on the petalfall, 2 apart; flowers on the sky grass, one in 6 | 2 |
| **Skywell** (the oasis) | a shaft of day in the dark | cinderways, one plot in 4 | 2 lobes of 7–8, step 3, strays 1, either way | grass 2, sky-grass 2, sky-silt 1, spring water | 3–5 greatferns on the sky grass, 2 apart; reeds on the sky silt, one in 3 | 1 |

- The broad places lie across because the screen is wider than it is high: a meadow of 42 by 26 fills it, and one of 26 by 42 would not.
- Sizes and how often each fits are in §2.4. By those shares, a world's ring (about 42 plots of each biome, counted over 30 seeds) should hold about five meadows, four groves, ten ponds and seven skywells. Test 14 prints the true counts for `owner.md`.
- The glade is felt as the meadow is, from the same grounds, and has its wings.

The meadow's line, as a model of a definition:

```csharp
new()
{
    Name = "meadow", Title = "Brightlea", Form = StructureForm.Ringed,
    Sites = [new() { Biome = "mossdeep", OneIn = 4 }],
    Legend =
    [
        new() { Letter = 'm', Ground = "grass" },                          // the fringe: grass the day does not reach
        new() { Letter = 'a', Ground = "sky-grass" },
        new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
    ],
    Ringed = new()
    {
        Lobes = 3, Smallest = 14, Largest = 15, Step = 9, Strays = 1, Lies = RingLies.Across, Doors = 2,
        Bands = [new('m', 3), new('a', 0)],
        Strewn = [new() { Letter = 'v', On = 'a', OneIn = 5 }],
    },
},
```

The other two edges are this line with `Bands = [new('a', 0)]` and radii of 11–12 (black tops), or with a first band `new('T', 1)` of a letter that lays `turfrock` (turfed rock).

Names to choose from, all ours (the lead checks a name against other games before it ships):

| Thing | Suggestions |
| --- | --- |
| Meadow | Brightlea, Daymeadow, Skylit Lea |
| Glade | a small Brightlea, or a name of its own: Dayglade, Skyhollow |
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

Every bound is a count, as m13's are (`PlotTests.NoPlotDoesMuchWork` says why: a time flakes on the two-core machine). Times are printed for the eye and never held.

| Work | When | Counted by | Bound |
| --- | --- | --- | --- |
| Laying a ringed place | once a plot or site that holds one | `visited` and `floods`, from `Ringed.Lay` | at most the rectangle's tiles × (3 + 8 × the things strewn that block), since the guard floods once a try and a thing has up to 8 tries: 53 × 35 × 3 for a meadow, 45 × 31 × (3 + 8 × 28) for a grove. In practice about one flood a tree, which the test prints |
| A plot's lookups of the biome map | once a plot | `Map.Asked`, in `PlotTests` | `Fits` asks every tile of the rectangle's edge on each try: up to 176 for a meadow, four tries. Measured at version 29: 175 on the mean and 919 at most, held at 350 and 2,000. With places the mean should stay under 350 (about 60 more); the most will not (a plot that rolls a meadow, a grove and a pond asks about 1,400 more). **`MostAsked` is raised on purpose with the version**, to about twice what the test then prints, as its comment asks |
| A plot's passages | once a plot | `Plot.TilesTested`, in `PlotTests` | a broad place makes the plot's ways go round it or end at its doors. Printed, and `MeanTested`/`MostTested` raised on purpose with the version if they must be, to twice the measure |
| A chunk | made | `GenCostTests`' and `WorldWalkTests`' counts (plots planned in turn, tiles made) | as decision 0051 holds them; `Lay` and `Hugs` ask a few more `Laid`, each by its box first |
| Water's depth | a water pixel painted | `TerrainPainter.WaterMeasured` | at most 24 tiles a pixel |
| Flat designs, decals | painted | — | table lookups |
| Daylight | a frame | the field's tiles (`LightField.Width × Height`) and allocation | 40 × 33 on a 16:9 window, up from 34 × 27; nothing allocated |
| Rays, petals | a frame | quads, in a test | one a ray in view, three a tree |
| Crowns | a frame | `ChunksPainted` | 0: a frame is another picture, nothing baked |
| Light stamps | a place first seen | `StampsMade` | four (a pond's lilies); none for daylight |
| Critters | a tick | `SpawnCostTests` | at most 12 more idle creatures |
| The try at a place | a beat | `Tried`, `Aimed`, `Flooded` | three tries and one aimed; one flood; the grounds near read from about 49 chunks' counts into a kept list; no plot planned |
| Felt | a frame, a try | `InterfaceCostTests` | one read of the ground underfoot; where a gate passes, a 13 × 13 square read once for all gated rules; nothing allocated, stood on grass or off it |
| Ambient sound | a frame | tile reads, allocation, `MostVoices`, `GaveWay` | a scan of 45 × 45 tiles twice a second; nothing allocated; at most 8 voices; none gives way |
| Saving | — | `SavingTests` | nothing new in any format; tiles and creatures go by name |

A world of m15 does not open (decision 0050: generation changed).

## 11. Room for later: behind rock only a better pick breaks

Not built. The plan leaves three seams, so that "a place, a structure or a biome behind rock of tier N" is lines and no new machinery:
1. **The measure of reach is already a number.** `Reach.Breaks` asks whether the stone pick's harm beats a wall's threshold. Given the pick as a parameter, `ReachTests` says what is reachable now and what opens with the next.
2. **A shell is a band.** The Ringed form already lays a band that is a wall (the turfed edge of §1 is one, cut through at the door). A shell is the same band of a harder wall with its way in left uncut: one flag on the rule when it is wanted. `Joining`'s `roots` already lets a place stand unjoined, and `Clearing` already opens the ground outside.
3. **A harder biome.** A site names a biome. A biome whose rock has a higher threshold holds everything in it behind that tier with no rule at all, as rimstone holds the ring now.

Decision 0070 records these as intended and unbuilt.

## 12. The layers and the files

| Layer | Files |
| --- | --- |
| `Game.Sim/Content` | new `RingedRule.cs`, `RingBand.cs`, `RingStrewn.cs`, `RingLies.cs`, `AmbientRule.cs`, `Ambience.cs`; `StructureForm` (`Ringed`), `StructureKind` (`Ringed`), `Structures.cs` (five lines, two of them first); `TileKind` (`Edge`, `Sky`), `Tiles.cs` (fifteen lines, `IsEdge`, `IsSky`); `Items.cs` (two); `BiomeKind` (zone-less), `Biomes.cs` (four), `FeltRule` (`Underfoot`, `Reach`), `FeltOver` (`Near`); `CreatureKind` (`Critter`, `Flies`, `Keeps`, `Call`), `Creatures.cs` (two); `Spawns.cs` (four); m15's `Growths.cs` (two); `TileSounds.cs` (four families), `BodySounds.cs`, `SoundNames.cs` |
| `Game.Sim/Gen` | new `Forms/Ringed.cs`; `Laid.cs` (`LettersOf`), `Letters.cs` (seven letters), `Clearing.cs` (the bays' draws), `StructureRules.cs` (`Ringed`, `Across`, the floor, no site in a biome of places), `BiomeRules.cs` and `BiomeRule.cs` (zone −1, the gated felt line), `Feeling.cs` (`Underfoot`, `Reach`), `BiomeMap.cs` (guards), `ChunkGen.cs` (`OpenNear`), `Plan.cs` (`GenVersion`) |
| `Game.Sim/Worlds` | `World.IsOpen` |
| `Game.Sim/Sim` | `Collision.cs`, `Building.cs`, `Census.Lights.cs` (sky ground is lit), `Felt.cs` (gated rules counted near), `Being.cs` (`Side.Critter`), `Mobs.cs` (`Make`), `States/Idle.cs`, `Spawning.cs`, `Spawning.Places.cs` and `Spawning.Group.cs` (two purses; the grounds near; the aimed try), `SpawnRules.cs` (a line of a place has an `On`), `Digging.cs` (a drop at the striker), m15's `GrowthRules.cs` (blocks alike), `Commands.Go.cs`, `Commands.Find.cs`, `Commands.Names.cs`, `Commands.Felt.cs` |
| `Engine.Core/Audio` | `MixCounters.cs` and `Mixer.Voices.cs` (`GaveWay`) |
| `Game.Client/Art` | `Palette.cs` (five ramps); `Look.cs` (`CrownsSway`); `Terrain/GroundLook.cs` (`WaterLook`), `Terrain/TerrainLooks.cs` (five ground looks, `Material`, turfrock's look); new `Terrain/TerrainPainter.Water.cs`; `Terrain/TerrainPainter.Ground.cs` (designs, ramps, the material's salt) and `.cs` (distances to two tiles); `ObjectArt.cs` (pictures, `Designs`, `Frames`, `FrameRate`, `Sheds`, `Halo`); `CreatureArt.cs`; `ItemArt.cs`; `ArtLibrary.cs` (`Ray`, creature frames) |
| `Game.Client/Rendering` | new `Daylight.cs`; `LightField.cs` (`AddDaylight`, the sky array); `ChunkBaker.cs` and `BakedChunk.cs` (flat lights, `Rays`); `WorldRenderer.cs` (daylight, the margin, rays, petals, designs and frames, halos by kind); `Scene.cs` (critters' frames and height) |
| `Game.Client/Audio` | new `Soundscape.Ambient.cs`, `SoundLibrary.Places.cs`, `Music.Daylight.cs`; `Music.cs` (`Songs`) |
| `Game.Client/Program`, `Ui` | `Playing.cs` (the ambient frame); `WorldMapView.cs` (guard) |
| `tools/ArtLab`, `tools/artlab` | new `Subjects.Places.cs` (the places, the three edges, a screen under the game's own light field); `Lab.Report.cs` (`places.png`, `place-edges.png`); `Subjects.cs` (grounds, objects and critters, shown); `docs/art/references/parts.json` and its parts (trees, grass, water) |
| `tests` | new `PlaceTests.cs`, `DaylightTests.cs`, `CritterTests.cs`, `AmbientTests.cs`, `PlaceFilmTests.cs`; `Support/Reach.cs`; additions to `GenTests`, `StructureTests`, `ReachTests`, `PlotTests`, `TerrainTests`, `ArtTests`, `FeltTests`, `PlaceNameTests`, `SpawningTests`, `SpawnCostTests`, `LightTests`, `PlayTests`, `ArtLabTests`, `SoundTests`, `SoundRenderTests`, `MusicTests`, `GenCostTests`, `GrowthTests`; `tests/Golden/` |

Each new thing answers the four questions:
- a line in a table says what it is;
- the system all of its kind go through says what it does (`Lay`, `Spawning`, `Growth`, `Mobs`);
- a file for its subject in `Art` says what it looks like;
- `Rendering` or `Audio` says how it is shown and heard.

## 13. Determinism, saving and hashing

| Thing | Deterministic by | Saved | Hashed |
| --- | --- | --- | --- |
| A place's shape and what is strewn | its structure's own generator; integers only; no sine, cosine, power or root | no (generation) | the golden hashes |
| Where it stands | m13's rolls, costs and generators by name | no | the golden hashes |
| The bays | `Hash.Bits` of the structure, then the index and a role | no | the golden hashes |
| `Edge`, `Sky` | the tile table | no | — |
| The simulation's light on sky ground | the tile | no | — |
| Felt places | the tiles, as every felt biome | no | — |
| Critters | the session's one random source; kinds by name | as any creature | as any creature |
| The try at a place | the session's random source, in a count the saved state decides (the world's tiles and the player's place) | the random state | yes |
| Flowers and blossoms coming back | m15's timers | chunk records | `Chunk.Hash` |
| Daylight, rays, crowns, petals, ambient sound, calls, the song | the client alone, from tiles and the clock; the soundscape's own random source | no | no |

**The version.** `Plan.GenVersion` becomes the next number above m15's at the first push that changes what generation makes (step 3), and is raised again at each later push that does (step 4, and any fix that moves a tile), as m13 did. No number is fixed here. CLAUDE.md's list of ranges (set by decision 0062) gains m16's, in the step that first raises it. Fresh luck changes none of it: a place stands where the seed says, in exact mode and out of it.

## 14. Steps

Each is about an hour, and ends green, committed, pushed and logged. **The heart comes first**: by step 10 the lead can watch and hear a walk into a meadow and out, with first-look art, and send it to the owner early. Each step updates CLAUDE.md, `structure.md` and the changelog for what it makes true, and writes the decision record it rests on; nothing is left for the end but the last look.

1. **The tiles and their rules.** `TileKind.Edge` and `Sky`, `Tiles.IsEdge` and `IsSky`; the fifteen tiles and two items with first looks (plain tones, small pictures, one material for a ground and its sky kind); the four families in `TileSounds.ByFamily` with names that exist; `Collision`, `Building`, `World.IsOpen`, `ChunkGen.OpenNear`; the seven letters. Decision 0071. CLAUDE.md: water is an edge. Tests 1–4.
2. **The ringed form.** `RingedRule`, `RingBand`, `RingStrewn`, `RingLies`, `Forms/Ringed.cs`, `StructureRules.Ringed`, `Across` and the floor, `Laid.LettersOf`. Nothing is placed yet. Tests 5–9.
3. **The bays' draws, the first place, and reach.** `Clearing.BaysOf` (m13's nit); the pond's line, first in the table for now, in the hollows and mossdeep; a ringed kind in `TestTables`; `Reach.Step`; `ReachTests` with ringed places; the version raised, m16's range named, the goldens pinned. Decision 0070 begun. Tests 10–13.
4. **The other places placed.** The glade (first in the table), the meadow, the grove and the skywell; the version raised again, the goldens pinned; the shares printed; `PlotTests`' bounds raised on purpose. Where `StructureTests` holds a floor under how many shrines, warrens or barrows stand, its print is read first: a plot that holds a meadow may not hold a barrow, and a floor that moves for that reason is set again on purpose, with the measure in its comment. Decision 0070 complete. Tests 14–16. A long step: `progress.md` logs its halves (the places laid; then the counts, floors and bounds).
5. **Grass, petalfall and flowers.** Looks and decals; flat designs by place; `FlatRamps`. Tests 17, 18.
6. **Daylight.** `Census.Lit` on sky ground; `Daylight.cs`, `LightField.AddDaylight`, the sky array, depth, drift, the margin of 4. Decision 0072. CLAUDE.md: daylight is no stamp, and sky is read from the ground. Tests 19–23.
7. **Rays.** `BakedChunk.Rays`, `ArtLibrary.Ray`, the halo pass. Test 24.
8. **Felt from the tiles, and the song of daylight.** Zone-less biomes and the guards; `FeltRule.Underfoot`, `FeltOver.Near` and `Reach`, `Felt.Strongest` with gated rules, `FeltNear` without; the four lines, their numbers set by the probe; `Music.Daylight.cs`. Decision 0073, and 0075 begun (the song). Tests 25–28.
9. **Ambient sound.** `Ambience.cs`, `Soundscape.Ambient.cs`, `SoundLibrary.Places.cs`, the families' own names, `MixCounters.GaveWay`; renders for the owner. Decision 0075 complete. Tests 29–32. A long step: `progress.md` logs its halves (the table and the scan; then the recipes and renders).
10. **The walk, filmed and heard.** A walk from the cave into a meadow and out through `Playing`, drawn by `Playing.DrawWorld`, with a soundscape over an offline mixer: frames and `walk.wav`. `owner.md` begun. The lead looks and listens here. Tests 33, 34.
11. **Water and silt painted.** `Water`, `Spring` and `Silt` ramps, `WaterLook`, `TerrainPainter.Water.cs`, distances to two tiles. Decision 0071 complete. Tests 35, 36; the sheet looked at.
12. **What stands.** The trees measured against references 09, 10 and 11; the blossom tree in three designs and three frames of sway; the bare tree, the greatfern, reeds; designs and frames in the standing pass. Tests 37, 38.
13. **The lily's light, and petals.** Flat lights listed and haloed; petals in the air. Decision 0076 begun. Tests 39, 40.
14. **The art lab round**, in three parts, each green, committed and logged on its own (the second look's S3):
    - **14a. Parts and measures.** Parts for trees, grass and water (`parts.json`, `tools/artlab/prepare_references.py`: Python and Pillow are on this machine; if a builder's lacks them, the lead runs it); the trees of references 09, 10 and 11 measured, if step 12 has not already, and the measures in `docs/art/log.md`.
    - **14b. The sheets, lit.** `Subjects.Places.cs`: `places.png`, and `place-edges.png`, the three edges of §1 beside references 02 and 05 (the same seed planned three times, with the game's tables and the meadow's line changed as §9 says). The lab has no window, so it lights these screens itself with the game's own `LightField` (daylight and the lilies' stamps, `ShownAt` for each pixel of `Overview.Paint`'s picture); rays and halos are left to the film. Tests 41, 42.
    - **14c. The round.** What the sheets show put right; pinned and logged; the film of step 10 made again with the finished art; `docs/shots/places/`.

**The cut.** Steps 1 to 14 (14c the last) are one pull request: the places stand, the day falls in, they are heard, named and sung, filmed, and measured against the references. It holds everything the owner judges the heart by. Steps 15 to 19 are a second: what lives and grows there.

15. **Critters in the simulation.** `CreatureKind`'s four fields, `Side.Critter`, `Mobs.Make`, `Idle`, their family in `BodySounds`. Tests 43–45.
16. **Critters come.** Two purses; the grounds near, from the census; the aimed try; the four lines; the rates measured and `OneIn` set; m14's three tests changed as §6.3 names. Decision 0074. Tests 46–48.
17. **Critters' pictures and call.** Two figures in three facings, frames, their height and hop in `Scene`; `call.mudhop` heard. Test 49.
18. **What comes back.** `Leaves`, `DropsUpTo` and the two growth lines; `GrowthRules` blocks alike; a drop at the striker's feet; the two icons. Decision 0076 complete. Tests 50–52.
19. **The last look.** The film made again with critters; `docs/shots/places/` and `docs/shots/now/`; the roadmap, the README, `owner.md` complete; every decision record read against the code.

## 15. Tests

Each is named for what is true, and each can fail: where it is not plain how, the line says what breaks it.

**The tiles (step 1)**
1. `FeetStopAtStillWaterAndAShotFliesOverIt`: on a text map with `~`, a body is stopped at the water's edge and an arrow lands beyond it.
2. `NothingIsPlacedOnWaterAndGoNeverLandsInIt`: `Building.CanPlace` is false on both waters; `/go` to a pond's middle stands the player on its bank.
3. `EveryNewLetterLaysWhatTheTableSays`, and `PlayTests.EveryNameInTheTablesIsAnswered` reads the new lines. `SoundTests`' check of families passes (it fails without step 1's four lines).
4. `ArtTests.EveryKindOfTileHasItsLook` and `WhatStandsHasHardEdges` take in the new kinds; `AGroundAndItsSkyKindAreOneMaterial`: a field of grass and one half grass, half sky grass paint the same pixels (it fails if the salt is the tile's own).

**The form (step 2)**
5. `ARingedPlaceIsWholeAndItsBandsLieInOrder`, over 2,000 lays of each of the game's rules and of the test rules:
   - every tile of the place is joined to every other;
   - going in from the outline no band comes before one outside it, and the last holds the middle;
   - **each band feet can stand on is one piece, joined four ways** (with depth by discs, nine ponds in ten fail);
   - the rectangle is the box and one tile, and never wider than `Across` says. It prints each kind's least, median and most, across and down, which must be §2.4's.
6. `WhatBlocksNeverCutsTheWalk`: in every lay, every tile feet can stand on is walked to from `@`, four ways, water and what blocks never stepped on. A test rule that strews something blocking on every tile of a bank one deep still has its walk whole, and has some strewn (without the guard it is cut at once).
7. `WhatIsStrewnKeepsItsRule`: counts within least and most; no two nearer than `Apart`; nothing off its band; nothing on `@`, a way in or the tile inside a door.
8. `ADoorIsOnTheEdgeAndThePlaceToStandIsJustInside`: `+` on the rectangle's edge, never at a corner; `@` on ground feet stand on, joined to the door; with a band of wall, the way is cut through it; two doors are on two sides.
9. `ARingedRuleThatWillNotDoIsRefusedWithASentence`: each refusal of §2.1. Among them `TheSkyOfAPlaceIsWhole`: the skywell with `silt` for its bank is refused (the moat), and in every lay of the game's rules no ground that is not sky lies as deep as a sky tile or deeper.

**Placing (steps 3, 4)**
10. `TheFirstBayDrawsItsPlaceItsDistanceAndItsRadiusApart`: over 1,000 rectangles, the first bay's distance out and its radius are each seen with each value of the other (today they always go together).
11. `ATestPlaceFromTheTableAloneIsPlacedAndLaid`: a ringed kind in `TestTables`, with no code round it; and `APlaceIsTheSameWhicheverChunkIsMadeFirst`: the chunks a placed pond touches, made in two orders, and `ChunkGen.Tile` against `Make`.
12. `ReachTests.EveryStructureIsReachedDiggingOnlyWhatAPickBreaks`, extended, 200 whole worlds as now:
    - ringed places are counted with the other structures, each reached at its `Go`, those of the first area with the seals whole;
    - every tile a place laid that feet can stand on is walked to from its `Go` with no digging;
    - it prints, by kind, how many were walked to and how many dug to.
    - `AReachNeverStepsOnWaterNorThroughATreeThatLeavesATree`: on a text map, a bank beyond water with a lily on it is not reached even digging, and a corridor closed by a blossom tree is not passed.
13. The golden worlds at the new version; the any-order test and `PlotTests` (plots forgotten every tick) with places in the tables.
14. `EveryPlaceStandsWhereItsRulesSay`, over the rings of the 12 seeds `StructureTests` uses and the first areas of 200:
    - its edge in its biome; apart from other structures; off the gates' ways; the first area's keep their distances;
    - it prints, by kind, how many stand, and the share of plots that rolled it and hold it, for `owner.md`;
    - floors, each two thirds of §2.4's measure: a glade in 60 % of first areas, a pond in 60 %, both shrines in all; a meadow in 25 % of the plots that roll it.
15. `OfAScreenAtAMeadowsMiddleNineTenthsIsSkyGround`: for every meadow of those 12 seeds, as the world was made, of the 30 × 17 tiles round its middle at least 90 % are sky ground and none is a wall (with the first plan's rule, no meadow passes).
16. `PlotTests.NoPlotDoesMuchWork` with its bounds raised on purpose and the measures in its comment; `LayingAPlaceVisitsABoundedNumberOfTiles` (`visited` against §10's bound, rectangle × (3 + 8 × the blocking things); it prints the floods, about one a tree); `GenCostTests` and `WorldWalkTests` hold decision 0051's counts with places.

**Grass and flowers (step 5)**
17. `TerrainTests`: a place comes out the same whatever is painted with it, and a change reaches no further than `Reads`, on maps with grass, sky grass, petalfall and silt beside every other ground and under walls.
18. `NoTwoFlowerTilesSideBySideAreTheSamePicture`, over a field of 40 by 40; and a flower in a wall's shadow is of its own ramp, a step down.

**Daylight (steps 6, 7)**
19. `SkyGroundIsLitAndDarkCreaturesNeverComeOnIt`: `Census.Lit` is true on sky grass with no light near and false on grass; a dark line given a meadow in the band for 5,000 beats brings nothing onto its sky.
20. `DaylightIsFullInTheOpenAndLessUnderTheRim`:
    - at depth 3 or more the light is `Sun` within the drift; at depth 1 it is dimmer and bluer;
    - one, two and three tiles outside it halves each step; four tiles outside there is none;
    - **every sky tile that feet can stand on, of every place of the first seed from 1 that holds all five, has at least `Shade`**, and so has a skywell's bank (with silt that is not sky, the bank is a sixth of it).
21. `ATilesDaylightIsTheSameWhicheverViewShowsIt`: two views that share a tile at their edges, the sky just outside one of them (it fails with the margin at 1).
22. `AWallBuiltOnSkyGroundLeavesTheSkyOpen`: the depth of the tiles round it, the rays and `Census.Lit` are as they were.
23. A still view under daylight makes no stamp; 240 frames of it allocate nothing; the field is 40 × 33 tiles on a 16:9 window.
24. `RaysStandOnlyAtAnOpeningsNorthRim`, one quad each, on one rim tile in three.

**Felt and the song (step 8)**
25. `TheNameAndTheSongChangeNearTheThresholdOfDaylight` (in `PlaceNameTests`): `Hands` walks into a glade and out the far side (the first seed from 1 whose first area holds one; the test prints which), and into a grove and out.
    - The name and the song (`Soundscape.Song`) change within 9 tiles of the first sky tile going in, and within 9 of the last going out.
    - Across the whole place they never go back to the cave's (felt by chunk alone, a grove's do).
    - Walking along the outline they do not flap.
26. `APlaceIsFeltOnItsOwnGroundAndNowhereElse`, seeds 1, 42 and 7: every tile of a place's ground that feet stand on is felt as its place; no tile off its ground is; and a field of sky grass on a text map, made by hand, is felt as a meadow, so it is the tiles that say. A probe over 30 seeds prints how many tiles of a place are felt as another place: it must be 0, or a few at a fringe, each with its reason printed; the lines' `AtLeast` are set from it. `InterfaceCostTests` holds that 240 frames stood on grass allocate nothing.
27. `ABiomeOfPlacesIsNeverOnTheMap`: the refusals of §5 (a zone-less biome with no felt line, with a felt line that has no `Underfoot`, or with a rule of generation; a `Near` with no `Reach`; a site in a biome of places); and `/go`, `/find`, the map's names and the lab's biome sheet take every biome of the table.
28. `MusicTests`: the daylight song reads, every bar counts, and its loop has no seam; every song a biome names is in `Music.Songs`.

**Ambient sound (step 9)**
29. `SoundTests`: every name the tables give is in the library, the ambience's among them, and everything in the library is named. `AnAmbientSoundNeverOutrunsItsVoices`: each line's longest take, at the slowest rate its pitch stray allows, is no longer than its `Most` times its shortest wait.
30. `StandingInAMeadowIsHeardAndInABareCaveIsNot`, ten seconds of frames over an offline mixer:
    - the meadow posts wind, the grove birds and rustling, the pond lapping, a cave of earth none, and a field of grass that is not under the sky no wind;
    - **each name starts no oftener than its wait allows** (ten seconds over its shortest wait, and one);
    - **no voice gave way** (`GaveWay` is 0) and never more than 8 sounded;
    - a place to the east leans east, and one 20 tiles off is fainter and seldomer than one underfoot (it plays with the chance `min(1, count / Full)`).
31. `TheWorldPlaysOutTheSameWithOrWithoutAmbience`: the session's hash and random state; 240 frames allocate nothing; a scan reads 45 × 45 tiles and there are two a second.
32. `SoundRenderTests` writes `build/sounds/places/meadow.wav`, `grove.wav`, `skywell.wav` and `pond.wav`, each ten seconds stood in the place, with no click and within the levels, and names them in `list.md`.

**The walk (step 10)**
33. `PlaceFilmTests.TheWalkIntoAMeadowAndOutIsASlopeNotACut` (GPU): the walk through `Playing`, a frame every third of a second drawn by `Playing.DrawWorld`, and `build/sounds/places/walk.wav` from the same run.
    - **The world and the path.** The first game seed from 1 whose plan places a meadow, within five plots of the start, with both doors walked to with no digging (`Reach`); the test prints which. The player is stood 15 tiles out along the first door's way (the tile 15 steps from the door on the shortest walk out of the rectangle), walks the shortest walk (`Reach`'s flood) to the meadow's middle, and out through the second door 15 tiles further, `Hands` steering tile by tile, so it turns where the doors are not across from each other.
    - **The light at the player's own tile** (`ShownAt`) is read at every tile walked, not from the whole frame, whose mean moves slowly whatever the light does.
    - Going in it rises from under a twentieth of full to over four fifths over at least 5 tiles (the fringe's outer tile to depth 3), holds while the player crosses, and going out falls over at least 5.
    - From one tile to the next it never changes by more than two fifths of full.
    - A hard edge to the light (the rim's ramp and the bounce taken out) fails all three.
    - In the sound, wind is first posted while the place is still off the screen, and none is posted in the last seconds of the walk out.
34. `AMeadowScreenIsDayAndAPondScreenIsCave`: the first meadow `Plan.PlacedIn` lists for the first seed from 1 that has one (the test prints which and where), a 480 × 270 screen at its middle under the game's light: under a tenth of its pixels are dark. Of the first pond's screen, more than a third are. Test 15 says the same of every meadow by its tiles.

**Water, trees, lilies (steps 11–13)**
35. `TerrainTests`' two tests on maps with both waters beside every ground and under walls; a water pixel measures to 24 tiles at most.
36. `WaterIsNeverBlackAndShowsNoGrid`: no pixel of either water is `Void` or `Gloom`; the lab's `repeat` on a stretch of water is under the rule's bound.
37. `ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront` (GPU); and `ARendererKeptUpToDateDrawsWhatOneMadeFreshDraws` with every new kind changed in turn.
38. `ACrownSwaysByTheClockAndNothingIsBakedAgain`: a tree's frame changes with the clock; two trees side by side are out of step; every frame of every design has hard edges and the same trunk; `ChunksPainted` stays 0; a renderer made with `CrownsSway` off never changes the frame.
39. `AFlatLightLightsAndStandsInNoList`: a lily on a text map is in `BakedChunk.Lights`, not in `Objects`; the ground beside it is lit (`ShownAt`); its halo is over it.
40. Petals: at most three quads a tree in view, in front of what is north of them and behind what is south; nothing allocated.

**The lab (step 14b)**
41. `ArtLabTests.ThePlacesSheetShowsEveryPlace`: each of the five as the first seed from 1 that holds all five places it; the rules kept (no ink edge, no void in a thing, nothing repeats); no group under its pin; the new parts are read.
42. `TheEdgeSheetShowsThreeEdgesBesideTheReferences`: `place-edges.png` holds the meadow's edge and its middle three ways and the two reference scenes; in the fringe's the rock beside the place is unlit, in the black tops' it is lit, in the turfed one its top is of `Leaf` tones and stands off the sky grass beside it (so the three are three, not one picture thrice).

**Critters (steps 15–17)**
43. `ACritterIsNeverHitNeverChasesAndKeepsToItsGround`: a sword swung through one lands nothing; it stands beside the player for a minute and stays idle; after ten minutes on a meadow, none has left the sky grass.
44. `AMotewingCrossesWaterAndAMudhopDoesNot`.
45. `SavedLoadedAndPlayedOnIsPlayedStraightThrough` with critters in the world and the director on.
46. `AWalkInFindsAPlaceAlive`: in a world made by hand (a text map holding a meadow and a pond in the letters of §2.3, felt and aimed at by their tiles), `Play.Spawning()`, over 200 lucks: a player walking in from 60 tiles off finds critters on arriving in at least three walks in four at the meadow and one in two at the pond. It prints the shares and the means.
47. `CrittersAndCreaturesHaveAPurseEach`: with `MostCritters` reached, mossbacks still come, in groups cut by their own room; with `Most` reached, wings still come; with wings all round a place, a mossback's crowd is not full; wings in a grove do not shut a meadow's line.
48. `TheTryAtAPlaceDrawsByTheStateAlone`: the same world played twice draws the same, and so does one saved and opened between; a beat with no place near draws nothing for it; a beat in the first two minutes draws nothing at all; `SpawnCostTests` counts three tries, one aimed and one flood at most.
49. `EveryCreatureHasItsThreeFacings`, the critters' frames among them; a mudhop within hearing is heard to call no oftener than its wait.

**Growth (step 18)**
50. `FlowersPickedComeBackNearOrAway`: a field picked at tick T is, at T plus ten minutes, tile for tile the same whether its chunk stayed or was put away; and no flower stands on a tile that had none.
51. `ATreeGatheredIsBareAndBloomsAgainAndNeverStopsBlocking`: feet are stopped at it on every tick from the strike to the bloom; **the blossoms it gave are taken up by the player who gathered them** (burst at the tile's middle, they never are).
52. `AGrowthLineThatChangesWhatBlocksIsRefused`, and one that blocks alike is taken; a swing at a lily or at reeds takes nothing.

## 16. Decision records

m15 uses 0065 to 0067, so these stand as the brief gave them.

| No. | Title | What it decides |
| --- | --- | --- |
| 0070 | Natural places are structures, grown in rings | the Ringed form (lobes in a row, depth by steps, bands, strewn, the guard on what blocks, a door outside and `@` just inside); a place's letters are its legend's; placed by sites and plots as any structure, the largest first in the first area; the edge of a place is its outer band, the fringe built and the two others a line (the owner's to choose); the five places and their measured sizes; the bays' draws; the version and m16's range; the seams for rock of a higher tier |
| 0071 | Still water is ground that is an edge | `TileKind.Edge`; two waters; what asks for a pit asks for an edge; why not the liquid layer now (a fourth layer through `Cell`, `Letters`, `Laid`, `TextMap` and the goldens), and what liquids that flow will do with a pond |
| 0072 | Daylight: ground open to the sky | `TileKind.Sky`, and a sky ground as a tile of its own that looks as its ground does; the simulation takes it for lit (amends 0061); the light field's daylight term, its depth, drift and tint; the margin of 4 and the sky read 3 further; a wall on sky ground; rays; no hour yet |
| 0073 | A place is felt from its tiles | a biome with no zone (amends 0046); a felt rule gated by the ground underfoot and counted near (`Underfoot`, `FeltOver.Near`, `Reach`; amends 0060), and why neither a chunk's count alone nor where the plan laid it; ranks above the map's; the guards; the four lines |
| 0074 | Critters | `Critter`, `Flies`, `Keeps`, `Call`; `Side.Critter`, hostile to none; a purse of their own in `Most`, the group and the crowd; the grounds near from the census and a beat's aimed try, and its draws (amends 0062); critters keep the calm; a cap that is the purse |
| 0075 | Ambient sound is the client's | `Ambience.cs` by family and sky; the scan, a wait to each sound, loudness and chance by how many tiles; no voice gives way, eight at most; calls; nothing said by the simulation (extends 0042); the daylight song in the relative major |
| 0076 | Pictures by place and by the clock, and what comes back | designs for flat and standing objects; crowns that sway; a flat light is a light; flowers and blossoms by m15's timers; a timed tile may block if its result blocks alike (amends m15's rule in 0065–0067); a drop at the striker where what is left blocks; trees stand for ever; lilies and reeds are not taken |

## 17. Risks

1. **Milestones in flux under it.** m14's last review is running and m15 is being built. Each step names what it leans on. Where a shape differs, the step adapts and logs it.
2. **A broad place does not always fit.** Measured: a meadow in 35 to 55 % of the plots that roll it, a glade in 94 % or more of first areas. Test 14 prints the built game's shares and holds floors. The answer to too few is `OneIn`, never a loosened rule.
3. **A big place crowds a plot.** Hollows near it are left out, and passages go round, end at its two doors, or leave a door behind rock. `ReachTests` holds reach and prints how many are walked to. The map of seed 1 is looked at.
4. **The first area of every seed changes**: the glade and the pond are laid before the shrines, which move, and each place's door is joined by a new passage. It is a change of version like any other, and the goldens are pinned again. A film or script of an earlier milestone that walks a seed's first area by fixed tiles may meet a place: steps 3 and 4 run them all and mend the script, never the world.
5. **Daylight is the brightest thing in the game.** Full light on saturated grass may glare. The film (step 10) and the lab's screens are looked at early. `Daylight.Sun`'s strength and the drift are two numbers.
6. **The fringe may read as an unlit floor, not as dusk.** It is the owner's question with two other answers ready (§1), and `Daylight.Shade` and the fringe's depth are numbers.
7. **Rays over the dark.** Light added over the unseen may read as a fault and not as sky. They are one list and one pass, and can be turned off in a line.
8. **Trees hide the player and creatures; crowns that sway may look restless.** The owner judges. A smaller crown is a redraw; `Look.CrownsSway` is a line.
9. **The director changes again**, while m14's last review may still move it. Step 16 reads the code as it then stands; tests 47 and 48 hold the purses and the draws. If the lead would rather not touch the director, critters stay as lines and a place is alive only sometimes.
10. **A place is felt by its ground.** A wall built on it leaves the ground under it, which still counts, so a meadow walled over is still a meadow, and the daylight stays too. The day ground can change, a place changes with it, as every felt biome does.
11. **Still water is ground.** When liquids come to flow, a pond is not one of them. Decision 0071 says what would turn it into one (a generation version) and why that can wait.
12. **The song is content.** A piece in F major written as text by a builder is a first try, and the owner judges it, as they judge the cave's.
13. **The art is most of the work.** Seven grounds, a wall, seven objects, two critters and two icons. Steps 1, 5 and 11 to 13 make looks that keep the rules; step 14 (14a to 14c) is the round that makes them good. A second round may be asked for.
14. **`turfrock` is in the tables for a mock-up.** If the owner does not choose the turfed edge, its line and its look are taken out with the next version.
15. **The new version** refuses every world begun before it. The pull request says to begin a new one.

## 18. What the owner judges

`docs/work/m16-natural-places/owner.md` lists each with its file and one question, and goes into the owner's review pack.

- **How a place under the sky ends** (`docs/shots/places/edges.png`, the lab's `place-edges.png`: a meadow's edge and its middle three ways, beside references 02-forest-ruins and 05-lit-meadow):
  - a fringe of grass falling off into the dark (built);
  - rock with black tops, as the cave has everywhere;
  - rock with turf on its top.
  - Each is one line of the place's definition. If turf, whether it should be seen deeper than the half tile every top is seen (that changes decision 0023).
  - Choosing black tops or turf reopens bays along the outline: with no fringe, a round place meets the cave only where m13's rectangle bays reach it (§1). `owner.md` says so beside the question.
- **Under the sky** (the film `docs/shots/places/walk/` with `walk.wav`, and the lab's screens):
  - does a meadow feel like stepping outside, and the walk out like going underground again?
  - how bright the day is; the cloud shadow; the blue at the rim; the rays; how long the twilight is (six tiles).
- **Each place's look** (`places.png`): the pond's water and lilies, the meadow's grass and flowers, the trees, the skywell's pool and ferns.
- **Trees:** whether a crown may hide the player; whether crowns should sway; whether trees may be felled for wood (gone for good) or stand for ever.
- **Sound** (`build/sounds/places/`): wind, birds, lapping, the call; how loud ambience is under everything else.
- **The song:** Daylight, and whether the pond should have one.
- **Names:** the five places, the two critters, the tree, the fern, the lily and the flowers (§9).
- **How big and how often** (§2.4, §9, with the counts test 14 prints): a meadow about 42 by 26 under the sky, in about one plot of mossdeep in nine; a glade and a pond in the first area, or none so early; whether the first area should be given room for a broader meadow.
- **Critters:** how many; whether they should be catchable; whether a place under the sky should be as calm as it is; whether they should wait out a new world's first two minutes.
- **What comes back:** flowers in 5 to 9 minutes, blossoms in 8 to 14; what blooms and blossoms are for; whether reeds and lilies may be gathered.
- **Later, theirs to ask for:** day and night (the daylight has its one place to change); a tail of reverb in caves and none under the sky; places behind rock of the next pick (§11); planting flowers.

### Critical Files for Implementation

- `/home/claude/dc-m14-living/src/Game.Sim/Gen/Plot.cs`: where a plot places, clears round and joins a structure. With `Laid.cs`, `Clearing.cs`, `Plan.Sites.cs` and `Joining.cs` beside it, this is the machinery a ringed place rides on.
- `/home/claude/dc-m14-living/src/Game.Sim/Gen/StructureRules.cs`: where the Ringed form is validated and sized. `Forms/Grown.cs` beside it is the model for the new `Forms/Ringed.cs`, and `Letters.cs` for a legend's letters.
- `/home/claude/dc-m14-living/tests/Support/Reach.cs` and `tests/Game/ReachTests.cs`: the one flood the tests share, and the test ringed places join.
- `/home/claude/dc-m14-living/src/Game.Client/Art/Terrain/TerrainPainter.Ground.cs`: the ground, flat objects and decals. Water, designs by place and the new looks all land here and in `TerrainLooks.cs`.
- `/home/claude/dc-m14-living/src/Game.Client/Rendering/LightField.cs`: the daylight term. `WorldRenderer.cs` and `ChunkBaker.cs` take the margin, the rays, flat lights, petals, designs and frames.
- `/home/claude/dc-m14-living/src/Game.Sim/Sim/Felt.cs` and `Gen/Plan.cs` (`StructureAt`, `PlacedIn`): a place felt where it was laid.
- `/home/claude/dc-m14-living/src/Game.Sim/Sim/Spawning.cs`, `Spawning.Places.cs` and `Spawning.Group.cs`: the two purses and the aimed try.
- `/home/claude/dc-m14-living/src/Game.Client/Audio/Soundscape.cs` and `src/Engine.Core/Audio/Mixer.Voices.cs`: the ambient frame and the voices it must never crowd. `Content/TileSounds.cs` and `Audio/Music.cs` are beside them.
- `/home/claude/dc-m15-growing/src/Game.Sim/Sim/Digging.cs`, `GrowthRules.cs` and `Content/Growths.cs`: what a tile leaves, where its drop falls, and what comes back.
- `/tmp/work/m16-natural-places/sim/places2.py`: the shape rule in whole numbers, with the measures of §2.4.
