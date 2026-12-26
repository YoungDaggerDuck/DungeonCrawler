# m16-natural-places: review 1 (steps 1 to 14, the plan's cut)

The review covers `git diff 74b0b04..a256334`, read at a256334 in `/home/claude/dc-m16-review`. The two merges
(52a6d18 work-process, c3fb176 m15) were read only for how CLAUDE.md, the roadmap and the changelog were resolved. All
three keep m15's text whole and add m16's.

**Counts: 2 must, 5 should, 8 nit.**

The gravest finding is M1. The test that holds "a tile's daylight is the same in any view" cannot fail: with the
light's margin cut from 4 to 1 it still passes. The code itself is right at 4, and a probe proves it. The second
must, M2, is the greatfern, which breaks guide §6.

## What was run

All logs are in `/tmp/work/m16-natural-places/`.

- **`tools/check.sh`, the full run** (`r1-full.log`): **595 passed, 0 failed** in 298 s. I opened the art lab's report
  and sheets and the shots.
- **Probes**, a throwaway file. A copy is kept as `r1-ReviewProbes.cs.txt`, and it was removed from the worktree.
  - **Any chunk order** (`r1-probes1.log`). Four places of each kind from seeds 1, 2, 3, 42, 7 and 99: 20 places,
    26,743 tiles, the place and 4 tiles round it.
    - Each was made in three shuffled orders with one shared `Plan` whose plot cache was filled differently. One of the
      orders forgot its plots between chunks.
    - All three orders are equal tile for tile, equal `ChunkGen.Tile` from a fresh plan, and equal the `Laid` letters.
      **Holds.**
  - **Never in rock, the start room or a gate.** Every lettered tile of 1,008 ringed places in 40 seeds' worlds out to
    ±400 (437,071 tiles) was checked. None is in a biome of solid rock (band or great wall), within 2 tiles of the
    start room, or inside a gate's rectangle. **Holds.**
  - **Daylight in two views, with the sky 26, 27 and 28 tiles east** (`r1-mut3.log`, `r1-mut4.log`). The same at
    margin 4. At margin 1 it fails at 27: tile 24 is 0.000 in the west view and 0.065 in the east. This is M1.
  - **Tree designs** (`r1-probes1.log`). Over 160,000 tiles they come out 40,334, 80,000 and 39,666. Seed 1's planted
    blossom trees are 27, 55 and 19. This is S5.
  - **Letters of a skywell, a pond and a glade** (`r1-probes2.log`), and **1,000 skywell lays** (`r1-probes3.log`).
    The pool holds 2 to 32 tiles, 14 on the median. Its narrower extent is 1 to 6 tiles, 4 on the median. This is S1.
  - **When the name changes** (`r1-probes4.log`). The places were seed 1's nearest natural places (2 meadows, 3 skywells, the glade and 3
    groves), each walked across and down through the middle. Named from 0.6 tiles before the first sky tile to 2.4 tiles into the sky. Let go 6.5 to 9.5 past
    the last sky tile; 9.4 and 9.5 where the line leaves by a door (N1).
    - One skywell "fell back" crossing its pool. That is the probe's own doing: it stands the player on water, which
      feet never reach. It is not a fault.
- **`REACH_SEEDS=500 ReachTests`** (`r1-reach500.log`): passed in 165 s. 23,756 structures were reached and
  5,070,867 tiles of natural places were walked to from their doors. Every glade, pond, skywell, grove and meadow was
  walked to; none had to be dug to.
- **Mutations.** Each was put in, built, run and reverted. The source is back as it was, and `git status` is clean.

  | Mutation | Caught by |
  | --- | --- |
  | `Collision.At` asks `== None`, not `NoFooting` | `PlaceTests.FeetStop…`, `AReachNeverSteps…` |
  | `Building.CanPlace` asks `== None` | `PlaceTests.NothingIsPlacedOnWater…` |
  | `Census.Lit` sky line removed | `DaylightTests.SkyGroundIsLit…`, `AWallBuiltOnSkyGround…` |
  | `Felt` gate ignored | `FeltTests` ×2, `PlaceNameTests.TheNameAndTheSong…` |
  | `Spawning.FeltNear` asks `gated: true` | **nothing** (S4) |
  | `BiomeRules.OfPlaces` stops refusing `Open` | **nothing** (N4) |
  | the ringed guard off | `PlaceTests.WhatBlocksNeverCutsTheWalk` |
  | depth by four neighbours | `ARingedPlaceIsWhole…`, `ATestPlaceFromTheTableAlone…` |
  | a second door on the first's side | `ADoorIsOnTheEdge…` |
  | the bays' old draws | `TheFirstBayDraws…`, goldens |
  | the moat refusal off | `TheSkyOfAPlaceIsWhole`, `ARingedRuleThatWillNotDo…` |
  | `LightMargin` = 1 | **nothing** (M1) |
  | rays off the north-rim condition | `RaysStandOnlyAtAnOpeningsNorthRim` |
  | `ObjectFrame` ignores `sway` | `ACrownSwaysByTheClock…` |
  | `PictureAt` with no chessboard | `NoTwoFlowerTilesSideBySide…` |
  | sky grass its own material | `AGroundAndItsSkyKindAreOneMaterial` |
  | a flat light not listed | `AFlatLightLightsAndStandsInNoList` |
  | `AmbientFloor` = 0 | `AmbienceTests.StandingInAMeadow…` (20 tiles off) |
  | the ambience draws from the session's `Random` | `TheWorldPlaysOutTheSame…` |
  | an allocation in `Soundscape.Frame` | `AmbienceTests` 240 frames |
  | an allocation in `AddDaylight` | `AStillViewUnderTheSky…` |
  | an allocation in `Felt.CountNear` | `InterfaceCostTests.AFrameStoodOnGrass…` |
  | an allocation in the petal loop | `PetalsFallInTheStandingPass…` |

## Must fix

### M1. The test of "the same light in any view" cannot fail on what it claims

**Where:** `tests/Game/DaylightTests.cs:153-178`. It backs `WorldRenderer.LightMargin` (`WorldRenderer.cs:82`),
decision 0072 ("a test compares two") and CLAUDE.md's "a tile's light is the same in any view".

**What is wrong.** The comment says the sky "begins three past its east edge" and that with a margin of one tile the
west view "would see them darker".

- The west view's tiles that can show run to `tx1 = Floor(Right / TS) + 1 = 25` (`WorldRenderer.cs:256`), not 23.
- So the sky at x = 26 is one tile past what can show. A margin of 1 already holds it.
- With `LightMargin = 1` the test passes (mutation runs `r1-mut2`, `r1-mut4`).
- The probe moved the sky to 27. At margin 1 that fails: tile 24 is 0.000 west and 0.065 east. At margin 4 it passes.

So the margin of 4, the reason the field grew, is held by nothing. A later "saving" back to 1 would go green and
reintroduce the seam.

**Fix.** Work the sky's place out from `tx1`, and put its first column four past it (x = 29 here).
- Then compare `ShownAt` at the east edge of tile 25, which blends tile 26. Tile 26 is lit only by the bounce from 29.
  So every margin under 4 fails: 1 to 3 for the bounce, 4 for the blend.
- At the least, put the sky at 27 and compare `FloorOf` at tile 24, so that a margin of 1 fails (the probe shows it
  does).
- Then make the comment say what it holds.

### M2. The greatfern is mirrored halves, lit the same from both sides, and smaller than a figure

**Where:** `src/Game.Client/Art/ObjectArt.Trees.cs:175-210`.

**What is wrong.** It breaks a guide rule, which the rubric makes a must, though the redraw is small.

- Every row of its fronds is a palindrome, and the light tips (`a`, `A`) are at both outer ends.
- Guide §6: "build nothing from … mirrored halves", "Light comes from the upper left". Style.md keeps both.
- The lab cannot see it. Its light-from-upper-left reading of 1.30 comes from the top-to-bottom difference.
- The fern is 21 × 15 pixels. The plan's measure was about 22 × 26, a figure is 20 high, and reeds are 17. So the
  skywell's "tree" stands lower than the reeds beside it (`skywell-full.png`).

**Fix.** Redraw it from a line of action:
- the fronds unequal and the trunk leaning;
- lit on the upper left and shaded on the right;
- at least a figure and a half high, so the oasis has a tree.

Add `greatfern` to the scored tree subjects, or at least to a rule that checks the left and right halves differ.

## Should fix

### S1. Round places come out square: the skywell's pool is a small square tank, and small places are lit as diamonds

**Where:** `src/Game.Sim/Gen/Forms/Ringed.cs:76-101` (depth by steps to any of eight neighbours),
`src/Game.Client/Rendering/LightField.cs:119-170` and `:206-227` (the day's depth, eight neighbours; the fall-off
outside it is the four-way bounce), and the skywell's line at `Content/Structures.cs:159`.

**What is wrong.**

- **Depth by eight-neighbour steps is a square distance.** A band k tiles in from a disc is the disc worn away by a
  square. It reaches about r − k along the axes but r − 1.4·k on the diagonals. A deep inner band is therefore a
  square or a plus.
- **The skywell shows it worst.** It is five bands deep before its water.
  - Its pool is a rectangle or a "bottle" one to six tiles across: over 1,000 lays, 2 to 32 tiles, 14 on the median.
  - Its sky silt is a cross with one-tile arms (`r1-probes2.log` prints one).
  - Every lobe tip has a one-tile spike of sky into the fringe.
- **The day outside a sky region is only the bounce, which is four-way (Manhattan).** Its rim depth is square.
  - Seed 1's glade on `places.png` is a lit rhombus.
  - The skywell is a green diamond with a square tank in it (`docs/shots/places/artlab-places.png`; crops in
    `/tmp/work/m16-natural-places/glade-full.png` and `skywell-full.png`).
- The meadow is large enough to stay oval. The pond's one-tile bank hides it.
- **The brief's question "does the skywell read as an oasis?":** not now. It reads as a square fountain in a dark
  diamond.

**Scenario.** `/go skywell` in seed 1 (30, −177): a pool 3 tiles wide and 6 down, with a neck, inside a plus of silt.

**Fix.** The choice is the lead's and the owner's. Each option stays in whole numbers.

- Depth by a rounder integer chamfer (3 across, 4 diagonal; or 5/7). Then join any band tile that meets its band only
  at a corner by turning one side tile into that band, so M4's "each band one piece" still holds by construction.
- For the skywell alone: fewer bands before the water (grass 2, sky grass 1, silt 1), or larger lobes, so the pool is
  a real pool.
- For the light: give `AddDaylight` the fall-off outside the sky itself, by a rounder distance to sky ground (the same
  1/6, 1/12, 1/24), rather than relying on the four-way bounce. Count the inner depth by the same chamfer.

### S2. In this cut a blossom tree is felled for good, and flowers picked are gone for good; comments say otherwise

**Where:** `src/Game.Sim/Content/Tiles.cs:127-131`. A blossom tree has `Health = 60`, threshold 0 and no `Leaves`.
Flowers have `Health = 1` and no `Leaves`.

**What is wrong.**

- Two swings of the wooden pick (harm 50) take a blossom tree away, leaving bare sky grass and one blossom.
- A new player can clear seed 1's glade of its one or two trees in the first minutes, and they never come back.
- The comments say "A tree gathered is bare, and cannot be felled" and "the stems picking leaves". Neither is true
  until step 18.
- Decision 0076 and plan §8 say a grove "stands for ever".

**Fix.** Either merge this pull request only together with step 18, or in this cut:
- give the blossom tree `Health = 0` (as the bare tree, greatfern, reeds and lily have);
- make the comments say what is true now;
- say it in the pull request's body.

(`Reach.LeavesWhatBlocks` is ready for step 18.)

### S3. The docs for the cut are not true and complete

- **`docs/roadmap.md:27`.** Row 16's "how to try" is "`/go pond`. More with each step". For the first pull request
  it should name `/go glade`, `/go meadow`, `/go grove`, `/go skywell` and `/go pond`, the walk, and
  `docs/shots/places/`. It should also say that the critters and what comes back are the second pull request.
- **`docs/work/m16-natural-places/owner.md`** has no lines for several things plan §18 gives the owner:
  - the names (Dayglade, Brightlea, Blushgrove, Skywell, Hushpool, the greatfern, the pale lily);
  - how big and how often: a glade in 199 first areas of 200, and about 3 meadows, 4 groves, 9 ponds and 7 skywells a
    world;
  - the skywell as the owner's "oasis", which is the one place not asked about (see S1 and M2);
  - the glade, the first taste of outside;
  - how bright the day is, the blue at the rim, and the cloud shadow.
- **`docs/work/m16-natural-places/progress.md:3-5`.** "## Now" still says "Step 8: felt from the tiles".

### S4. Nothing holds that the spawn director leaves the gated lines out

**Where:** `src/Game.Sim/Sim/Spawning.cs:146` (`Felt.Strongest(…, gated: false)`). CLAUDE.md and decision 0073 state
it.

**What is wrong.** Flipped to `gated: true`, every test still passed: PlaceTests, DaylightTests, FeltTests, BiomeTests,
Spawn*, PlaceNameTests, Living*, PlayTests (`r1-mut1.log`).

**Scenario.** With the gated lines in, a chunk whose corner tile is a meadow's grass is felt as the meadow. If every
corner within the band near the player lies on places, `near[mossdeep]` stays false. `AnyCouldPass` then skips beats
it should draw, and the director's draws change. Each such corner also costs a 17 × 17 count.

**Fix.** A plain test with a hand-made world.
- Chunks of loam felt as mossdeep (test tables), with a field of sky grass covering each chunk's corner tile within
  the band.
- With `gated: false` a beat tries; with it flipped none is drawn.
- Or compare `Spawning.Tried` over N beats with an equal world whose corners are loam.

### S5. Half the trees are one design

**Where:** `src/Game.Client/Art/ObjectArt.cs:493` (`PictureAt`).

**What is wrong.** With three designs, the chessboard split gives an even square a choice of designs 0 and 2, and an
odd square design 1 always. So design 1 is half of every grove: seed 1's planted trees are 27, 55 and 19, and over a
plane 25 %, 50 % and 25 %. Trees are never side by side (`Apart = 2`), so the split buys nothing. Decision 0076's "a
grove is no row of copies" is weaker than it needs to be.

**Fix.** For a kind that is never strewn side by side (trees), or for any kind with an odd number of designs, draw
over all designs: `Hash.Below(x, y, 0xD351, designs)`. The bare tree follows, since it asks the same.

## Nits

- **N1. The name lingers past 9 tiles through a door.**
  - Leaving a grove by the door on the line walked, the cave's name came back 9.5 tiles (seed 1's grove at (268, 24),
    walked down) and 9.4 tiles (the grove at (−252, 87), walked across) past the last sky tile. The door's `+` is
    grass, so the gate stays open a tile longer.
  - CLAUDE.md and decision 0075 say "within 9 tiles". The test walks one row per place and misses the doors.
  - Say "about 9" and "9.5 through a door", or walk a line through a door in `PlaceNameTests`.
- **N2. The any-order test cannot see the cache.** `PlaceTests.APlaceIsTheSameWhicheverChunkIsMadeFirst` makes a fresh
  `Plan` for every chunk, so the order cannot touch the plot cache, and it looks only at ponds. The probe with shared
  plans and every kind holds. Make each order's chunks with one plan, and take a meadow and a grove too.
- **N3. An unread constant.** `TerrainPainter.WaterMeasures` (24, `TerrainPainter.Water.cs:21`) is read and checked by
  nothing. Decision 0071 cites it as what water reads. The real bound is held by `TerrainTests`' "no further than
  `Reads`". Drop it, or say in 0071 that it is a figure and not a counter.
- **N4. Untested refusals.** `BiomeTests.ABiomeOfPlacesIsNeverOnTheMap` refuses rock, ground, hollows, a share and
  loose things. It does not try `Open`, `Pits`, `Seam`, `Patch` or `Native`: dropping the `Open` check
  (`BiomeRules.cs:173`) passed.
- **N5. Stale comments.**
  - `Content/Biomes.cs:94` "within six": it is 8.
  - `Gen/Forms/Ringed.cs:64` "trimmed to the place's own box below": nothing trims.
  - `Art/ArtLibrary.cs:170`: `Shadow`'s summary now sits above `Petal`, which has two, and `Shadow` has none.
  - `CHANGELOG.md:32` "a field of sky grass dug by hand": it is made by hand.
- **N6. A hole in the crown.** The third tree design's gap "the boughs show through" reads on the grove sheet as a
  hole through the crown, a pink ring. Close it, or put boughs in it.
- **N7. No way to a place in "To play".** CLAUDE.md's "To play" lists `/go mossdeep` and `/go barrow` but no way to a
  natural place (`/go meadow` and the rest).
- **N8. An island is not refused.** A ringed rule may lay a band feet stand on inside a band of water (an island).
  `StructureRules.Ringed` does not refuse it; the guard then strews nothing that blocks, and `ReachTests` would fail
  on it. Refuse "a band feet stand on inside one they do not", so that a new place stays a definition that cannot cut
  the walk.

## Checked and found sound

**Generation**
- No `sin`, `cos` or `pow` in `Game.Gen`. `Ringed.cs` uses integers and `Abs`, `Min` and `Max` only.
- The bays' fix reads one hash with an index and a role, and has a test that fails without it.
- Versions 60 and 61 are in m16's range in CLAUDE.md and decisions 0050 and 0070. The goldens and `PinnedAt` were
  re-pinned, and `tests/Golden` matches.
- `PlotTests.MostAsked` was raised on purpose (2,046 measured). The laying bound is counted (a grove visits 28,014 at
  most, 24 floods).

**Still water is an edge everywhere "pit" was asked**
- `Collision`, `Building`, `World.IsOpen` (and through it `/spawn` and `/go`'s landing), `ChunkGen.OpenNear` and
  `Reach.Step`.
- What is left reads ground for painting or step sounds only.
- Drops and creatures go through `Body` and `Collision`.

**Daylight**
- No shader; the day multiplies in the one light picture.
- The two-sweep chessboard depth is exact with the sky read 3 past the field.
- The rays are baked on north rims only, and chunks next to one added are re-baked.
- `Census.Lit` is O(1) on sky, and the carried light does not count.
- No frame allocates (mutations caught).

**Felt**
- The gates, `FeltOver.Near` and ranks are sound. 30 seeds and 314,381 tiles were felt with none wrong.
- Name and song came between 0.6 tiles before and 2.4 tiles into the sky going in, and 6.5 to 9.5 going out, over eighteen crossings.
- A place built over is still felt, as decision 0073 says: ground cannot be changed in play, and a wall leaves its
  ground. A place whose ground is changed stops being felt, as the test shows.
- The spawn director is unchanged in behaviour: every spawn line's `On` names no place ground, so `Fits` fails before
  `Felt.At`. Only the `gated:false` seam is untested (S4).

**Ambient**
- The world's hash and chance are the same heard or not, and 240 frames make nothing.
- `GaveWay` was 0 in every render and in the walk, with 5 voices at most.
- The ambience never runs while paused.

**Coherence**
- The commit names are true.
- `structure.md` covers the new patterns: designs, frames, daylight, places felt, ambience.
- The decisions match the code (but N3 and the 0072 test claim, M1).

## The pictures

I opened every picture in `docs/shots/places/`, the lab's `places.png` and `place-edges.png` (full size and cropped),
the walk sheet, and frames `015` and `038` of `build/shots/places/walk/` at full size.

- **Hard edges, outlines and black are kept.** What stands is hard-edged, no edge is near-black (the lab's
  no-ink-outline passes, including trees), and pure black is only the unseen. The rays and halos are soft, but they
  are in the halo pass.
- **Grass.** It has life and stays calm: swaths, tall tufts, clover and three colours of flowers. It is a little
  regular at one flower in five tiles, but not busy.
- **Blossom trees.** They read clearly as blossom trees.
  - The crown's plum edge all round reads close to an outline at game size; it is within the rule, so it is the
    owner's to judge.
  - In the grove sheet, rows of four evenly spaced trees read as an orchard.
- **Water.**
  - Still water reads as water: a dark teal body with a wet line and pale shallows. The pond reads as dark and lit by
    its lilies on the lab sheet. In the game screenshot the player's own light dominates and the lily is a small
    glow. Its outline is stair-stepped at the tile.
  - Spring water reads as clear water.
  - The skywell does not read as an oasis (S1, M2).
- **Place edges.** `place-edges.png` shows all three edges (fringe, black tops, turfed rock), each as a north edge and
  a middle, beside references 02 and 05. It is the owner's question, and the sheet is fit to ask it.
- **The walk.** Lit cave, then dark, then the meadow's light sliding in from the side with diagonal sun-shafts at its
  rim (frames 15 and 38). "Brightlea" shows, the screen is full warm green, and going out the dark closes in, then
  Mossdeep and its glowcaps.

## For the owner

- **How a place under the sky ends:** fringe, black tops or turf (`place-edges.png`).
- **Is the meadow outdoors enough?** At game size it is bright, warm and open, with sun-shafts at its rims and wind
  and birds. But nothing stands in it. References 02 and 05 read as outdoors largely through trees, bushes, tall
  plants and their shadows, and the meadow reads as a sunlit lawn. A few standing things strewn on its sky grass
  (bushes, a lone tree, tall grass) would be one line of the definition.
- **The skywell (the owner's "oasis"):** a small square pool and ferns smaller than the reeds (S1, M2). Ask once
  fixed.
- **Trees:** whether the crowns should sway; whether the plum edge reads as an outline; the one-in-two of one design.
- **Felling:** whether trees can be felled for wood (S2: in this cut they can, for good).
- **Names:** Dayglade, Brightlea, Blushgrove, Skywell, Hushpool, greatfern, pale lily, bloom and blossom.
- **Sounds:** `build/sounds/places/*.wav`, `walk.wav` and `music/daylight.wav`. I measured them (no clicks, levels
  within bounds, 0 gave way) but could not listen; that is the owner's ear.

## Verdict on "almost outside"

Light, sound and music carry it, both ways.

- **Going in:** the walk rises from dark to full warm day over 5 to 6 tiles, with sun-shafts. The wind is heard
  before the meadow shows, and the name and the major-key song come about 1.5 tiles into the day.
- **Going out:** the dark closes in, and Mossdeep's name, song and glowcaps return 7 to 9 tiles past the light. That
  is a convincing "back under ground".
- **Where it falls short:**
  - the meadow's middle is a flat lawn with nothing standing;
  - the glade and skywell are lit as diamonds;
  - the skywell does not yet read as an oasis.
