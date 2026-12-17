# m16-natural-places: progress

## Now

All 19 steps done; draft pull request 19 open; fix rounds 1 and 2 done.

## Done

- **Step 0.** `work-process` (820764d) merged in (52a6d18): the plan, its first review, the board, and CLAUDE.md's
  bullet "One cohesive world, mostly underground" under "What this is". Full check green (549 tests). The plan's
  second look (`review-plan-2.md`, 1 must, 3 should, 7 nits) copied in and taken into `plan.md` in place, with a
  table "Revised after the second look": a place is felt from its tiles (`FeltRule.Underfoot`, `FeltOver.Near`,
  `Reach` 6), the aimed try drawn from the census, step 14 split into 14a to 14c, and the nits.

- **Step 1.** The tiles and their rules: `TileKind.Edge` and `Sky`, `Tiles.IsEdge`, `IsSky` and `NoFooting`; the
  fifteen tiles (ids 22 to 36) and the items bloom and blossom with first looks; five ramps; `TerrainLooks.Material`, so
  a ground and its sky kind are one material (salt and details); the families grass, water, leaf and bough in
  `TileSounds` with names that exist; `Collision`, `Building`, `World.IsOpen` and `ChunkGen.OpenNear` ask for an edge;
  the seven letters. Decision 0071. Tests: `PlaceTests` (feet and shots at water, nothing placed on it, `/go` lands on
  the bank, the letters), `ArtTests.AGroundAndItsSkyKindAreOneMaterial`, every object in `WhatStandsHasHardEdges`. Two
  tests counted the old tables (`ALetterMeansOneThingWhereverItIsRead`: 25 fixed letters; `/find st` completes
  `still-water`). 553 tests.
- **Step 2.** The ringed form: `RingedRule`, `RingBand`, `RingStrewn`, `RingLies`; `Gen/Forms/Ringed.cs` (lobes in a
  row, depth by steps to eight neighbours, bands, doors with `@` just inside, strewn with the guard); `StructureRules`
  refuses what will not do and sets a ringed place's floor; `Across` is the true bound. The five places are lines of
  `Structures.cs` with no sites yet (glade and pond first). Tests 5 to 9 in `PlaceTests`: 2,000 lays of each of the
  game's five and two test places. The sizes printed match plan §2.4 (meadow 47–53 by 31–35 with its ring of `?`,
  grove 37–45 by 25–31, glade 25–31 by 21–25, skywell 17–24, pond 11–21). A count may fall one short in a crowded
  band: a grove has 19 trees, not 20, in 5 lays of 2,000 (8 tries a tree); the test holds it to one in a hundred and
  never two short. 559 tests.
- **Step 3.** `Clearing.BaysOf` draws each bay's place, distance and radius apart (one hash for the rectangle, then
  index and role); the pond sited (first area, one; mossdeep, one plot in three); `TestTables.Pool`, a ringed place
  from the table alone; `Reach.Step` never steps on water nor digs through a thing that leaves a thing that blocks;
  `ReachTests` walks every tile of every natural place from its door and prints by kind (200 worlds: 2,303 ponds, all
  walked to). Generation version 60 (m16's range 60 to 79, named in CLAUDE.md and decision 0050), goldens pinned.
  Decision 0070 begun. Tests 10 to 13, and `/go` to a planned pond's middle lands on its bank. 563 tests.
- **Step 4.** The glade (hollows, one), meadow (mossdeep, one plot in four), grove (one in five) and skywell
  (cinderways, one in four) sited. Version 61, goldens pinned. Halves: (a) placed; `StructureTests` lets a ringed place
  be missing from a first area (shrines still exact); (b) counted: a glade in 199 first areas of 200, a pond in all;
  of plots that roll it, meadow 0.35, grove 0.44, pond 0.63, skywell 0.73 (3.3, 3.7, 9.0, 7.5 a world over 12 seeds);
  every one of 40 meadows' middle screens is 1.00 sky ground. `PlotTests.MostAsked` raised on purpose to 4,000 (2,046
  measured). Laying a grove visits 28,014 tiles at most, 23.9 floods a lay. Decision 0070 complete. Tests 14 to 16.
  566 tests.
- **Step 5.** Grass, petalfall and flowers: their first looks and decals (step 1) checked on screen; designs by place
  (`ObjectArt.Designs`, `Mirrors`, `Pictures`, `PictureAt`; six designs of flowers, two of stems, mirrored), used by
  `FlatObjects` and `WorldRenderer.ObjectFrame`; `FlatRamps` gains Bloom, Blossom, Bone and Flame. `TerrainTests`'
  scattered world holds the natural grounds, both waters, turfrock and flowers (test 17); `ArtTests.
  NoTwoFlowerTilesSideBySideAreTheSamePicture` and a flower in a wall's shadow steps down its own ramp (test 18).
  567 tests.
- **m15 merged.** `m15-growing` at its final 74b0b04 (PR 18 ready) merged in with a merge commit: `Player.heldSince`,
  the catch-up as a world opens, the redrawn stump. One conflict, `Palette.cs`, kept both sides (m15's `Glowcap` ramp
  and m16's five). Full check green, 570 tests.
- **Step 6.** Daylight: `Census.Lit` yes on sky ground; `Rendering/Daylight.cs`; `LightField.AddDaylight` (the sky read
  `Deep` past the field, depth by two sweeps, Shade to Sun, the clouds' drift), `SkyDepth`; `WorldRenderer.LightMargin`
  4 (a 16:9 field is 41 by 33 tiles). Decision 0072. `DaylightTests` (tests 19 to 23): no dark creature on sky ground in
  5,000 beats, full day in the open and blue under the rim, halved each step outside, every standable sky tile of seed
  1's five places has the rim's light, a wall leaves the sky open, the same in two views, no stamp and nothing made in
  240 frames. 576 tests.
- **Step 7.** Rays: `BakedChunk.Rays` (a sky tile under one that is not, one in three by `ChunkBaker.HasRay`),
  `ArtLibrary.Ray` (a broad soft shaft from the upper left, stepped with a checked edge), drawn in the halo pass by
  `WorldRenderer.GatherRays`, breathing by the clock; `RaysDrawn`. The plan's 5–7 by 20–30 read as rain in the shot;
  made 12–15 by 40–56 with a lower peak, in decision 0072. Test 24 (`RaysStandOnlyAtAnOpeningsNorthRim`), shot
  `build/shots/places/rays.png`. 577 tests.
- **Step 8.** Felt from the tiles: biomes of places (`Zone = ""`, `BiomeRule.OfPlaces`, refused with no gated line or
  any rule of generation; a site in one refused); `FeltRule.Underfoot`, `FeltOver.Near`, `Reach`; `Felt.Strongest`
  with gated lines, `Spawning.FeltNear` without; guards in `BiomeMap`, `/go`, `/find`, the names, the world map and the
  lab. The probe (30 seeds, 314,381 tiles of places) found the grove's doors felt as a meadow at reach 6: petalfall
  begins six tiles in from the outer grass, further at a lobe's tip. Reach 8 for every line, grove `AtLeast` 3: no
  tile felt wrong; least scores meadow 33 (12), grove 6 (3), skywell 9 (4), pond 41 (6). The daylight song
  (`Music.Daylight.cs`, F major, 70 bpm). Decision 0073, 0075 begun. Tests 25 to 28: the glade named 0.4 tiles past
  its first sky tile and let go 8.5 past its last, a grove 1.4 and 7.5. 582 tests.
- **Step 9, first half: the table and the scan.** `Content/AmbientRule.cs`, `Ambience.cs` (five lines as the plan's
  table), in `SoundNames.All`; `Soundscape` partial, `Soundscape.Ambient.cs`: a scan of the disc within hearing every
  half second (2,025 tiles read), counts, the nearest and a reservoir draw per line, a wait per line, the chance and
  strength min(1, count / Full); `Playing` calls `Sound.Frame` each frame the world is not paused.
  `MixCounters.GaveWay`.
- **Step 9, second half: the recipes and renders.** `SoundLibrary.Places.cs`: `step.grass`, `pick.leaf`,
  `shake.bough` (the families' own, bough's too-hard too), `wind.grass`, `bird.far`, `bird.song`, `rustle.bough`,
  `lap.water`. A sound a place gives may be 3 s long (`SoundTests`). Decision 0075 complete. Tests 29 to 32: seed 1's
  meadow posts wind (4 in 10 s), its grove rustling and a song, its pond lapping (8); a cave of earth and grass in
  the dark nothing; a field east is heard from 0.80 east; 20 tiles off, 4 starts to 26 and a three-hundredth the
  strength; nothing gave way, 5 voices at most; the world's hash the same heard or not; 240 frames make nothing.
  Renders `build/sounds/places/{meadow,grove,skywell,pond}.wav` and the daylight song in `music/`. 585 tests.
- **Step 10.** The walk, filmed and heard: `PlaceFilmTests` (tests 33, 34). Seed 1's meadow at (138, 13), 49 by 34:
  in from (128, 34) by its door at (138, 29), to its middle, out by (186, 29) to (201, 29), through `Playing`, a frame
  every third of a second (`build/shots/places/walk/`, sheet `walk-film.png`), `build/sounds/places/walk.wav`. The light
  is read at the player's tile without the light they carry (which is 0.6 of full day and would hide the cave's dark),
  and measured from the dark next to the place, since the cave before it is lit by glowcaps: it rises over 6 tiles and
  falls over 6, never more than 0.25 a tile. The wind is first heard 3 tiles into the walk, the meadow off the screen,
  and last 8 tiles past the door. To end silent, the ambience plays nothing under `Soundscape.AmbientFloor` (0.02):
  decision 0075. `ACutInTheLightIsCaught` shows the three checks fail a hard edge. A meadow's screen is 0 % dark, a
  pond's 97 %. `owner.md` begun. 588 tests.

- **Reported after step 10.** The lead's look: good. Notes for what follows: the meadow is a flat green carpet at game
  size (give grass long soft patches, taller tufts, clover, a stone, against references 02 and 05, calm); no rays show
  in the walk (let a still or the path pass a north rim); the film's frames show "Walking is now level n" throughout
  (clear or avoid it). Steps 11 to 14, then report with what a reviewer should know about the cut.
- **Step 11.** Water painted: `WaterLook` (line, shallows, deep, `DeepFrom`), `TerrainPainter.Water.cs` (how far a pixel
  lies from the nearest tile within two that is not water, through the bank's bulge; the north bank's cut edge; the
  deep with the body's patches a tone down), the plain fast path skipped for water. The shape's `FarRoot` already
  reached two tiles. The spring's glints thinned to 120 a thousand: at 260 the lab's repeat read 11.9 (glints at the
  tile's pitch). Decision 0071 complete. Tests 35 (the terrain tests' changes and scattered world hold both waters),
  36 (`WaterIsNeverBlackAndShowsNoGrid`: repeat 0.0 for both). Silt's look stands from step 1. 589 tests.

- **Step 12.** What stands: the trees of references 09, 10 and 11 measured (`docs/art/log.md`, round K): a tree two
  to three figures across, twice one high, crown 70 %; ours 34 by 42 in a picture of 36 by 44 (the plan's 26 by 34
  was small). `ObjectArt.Trees.cs`: the blossom tree in three designs drawn from a line of action, three frames of
  sway; the bare tree on the same trunks; the greatfern's fronds sway. Trees are not mirrored (it would light them
  from the upper right): decision 0076 begun. `WorldRenderer.ObjectFrame` by the clock (0.9 s a step, left, middle,
  right, middle, out of step by a hash), `WorldRenderer.CrownsSway` from `Look.CrownsSway`. Tests 37 (a figure behind
  the crown hidden, one in front over the trunk; the renderer kept up to date changes every new kind), 38 (three
  frames, two trees out of step, the same trunk foot, no chunk painted again, held still never moves). Reeds stand as
  in step 1. 591 tests.

- **Step 13.** The lily's light: `ChunkBaker` lists a flat light in `Lights` and not in `Objects`; its halo at its glow
  in its tile (`FlatSpot`); `ObjectArt.Halo(kind)` (a flame's 15 and warm as before, a lily's 9, pale blue-green;
  the constants moved to `ObjectArt`, `WorldRenderer.HaloRadius` reads them). Petals: `ObjectArt.Sheds`, `Petal`,
  `PetalAt` (a function of the clock and the place), `ArtLibrary.Petal`, added in the standing pass on the base line
  where they land, `PetalsDrawn`; a tree held still sheds none. Decision 0076 continued. Tests 39
  (`AFlatLightLightsAndStandsInNoList`: listed, not standing, the water beside it lit #6e9d92, far off black, one halo
  brightest over the flower), 40 (`PetalsFallInTheStandingPassAndMakeNothing`: at most three a tree, falling, never
  rising, 240 frames make nothing). 593 tests.

- **Step 14a.** Parts and measures: `tree-pink`, `tree-green` (09, exact at 4, keyed), `grass-forest-a`/`-b` (02,
  averaged at 6.3), `grass-lit-meadow` (05, at 2.5), `water-forest` (02), kinds `tree`, `grass`, `water` of their own
  (`Measures`: surfaces and floors take grass and water, sprites take trees; the rules hold trees as things). Ours
  measured and shown under the day (`Subjects.Outdoors`), not yet scored: the trees' edges are lighter than the
  references' (0.58 against 0.37 to 0.44), their contrast higher (161 against 108 to 122); grass sits inside its
  targets. The JPEG's colour count and orphans mean nothing. Readings in `docs/art/log.md` round K; reference 09's
  pixel is 4 by the least variance in blocks, not the 6 guessed in step 12. 593 tests.

- **Step 14b.** The sheets, lit: `Subjects.Places.cs` (`SeedWithEveryPlace`: seed 1; `Places`; `Edges`, the three
  tables; `PlaceEdges`; `LitScreen` and `Lit`, the game's `LightField` over the overview's picture); `places.png` and
  `place-edges.png` in `Lab.Report`. The turfed edge's band is a wall letter alone ('u', turfrock; a legend letter may
  not hold a wall and a ground). Tests 41 (`ThePlacesSheetShowsEveryPlace`: the five of seed 1, each lit, the pond by its
  lilies; the new parts read, our new subjects measured, the rules kept), 42 (`TheEdgeSheetShowsThreeEdgesBesideTheReferences`:
  the floor at the foot of the rock beside the place 0.01 of full by the fringe, 0.32 with black tops, 0.23 turfed; the
  turf's top of the leaf's greens and off the sky grass). 595 tests.

- **Step 14c.** The round (log round 6, pinned: terrain 0.98, creatures 0.98, cohesive 1.00). Grass: `GroundLook.Swaths`
  and `Blades` (long soft swaths a tone either way, dithered edges; blades two pixels high), wider tones, tall tufts,
  clover, low leaves and a stone among the details; petalfall the same under its petals. Trees: plum edge all round,
  body a tone deeper, the palest tone rare, the trunk lit a pixel in; edge-to-inside 0.44, contrast 124, colour 45 %;
  grass and blossom trees now scored (colours and orphans not: the reference is a JPEG). The film: the walking skill
  raised before the window (no note over the frames, no cue), a still at the meadow's north rim with rays
  (`meadow-north-rim.png`, `RaysDrawn` checked). `docs/shots/places/` (12 pictures, 6.3 MB). `owner.md` carries the
  edge question, the trees, the pond. 595 tests.

- **Reported after step 14** (a256334). A reviewer takes steps 1 to 14 in another worktree; the fix round comes after
  step 19. Steps 15 to 19 go on here.
- **Step 15.** Critters in the simulation: `CreatureKind.Critter`, `Flies`, `Keeps`, `Call`; the motewing and the
  mudhop (`Creatures.KeepsTo`, refused with a sentence for a ground that is none); `Side.Critter`, hostile to none;
  `Mobs.Make` sets side and crossing; `Idle` never looks for a critter and turns back off its grounds; the family
  `critter` in `BodySounds`; first figures in `CreatureArt` (shown, unscored, in the lab); a critter names no blow
  (`FightTests`); `/spawn mo` completes to both. Decision 0074 begun. Tests 43, 44 (`CritterTests`), 45 (the save
  test plays with a motewing and a mudhop). 597 tests.
- **Step 16.** Critters come. Two purses (`Spawning.MostCritters` 12 beside `Most`; `Room`, `Ready`; the crowd by sort);
  a line knows if it is a critter's and a place's (`SpawnLine.Critter`, `OfPlace`), and `SpawnRules` refuses a place's
  line with no ground; `Spawning.Aimed.cs` lists the chunks of the band's square that count the waiting place lines'
  grounds (census, no draw) and aims one try a beat when the band's tries brought nothing (`Spawning.Aimed`). The four
  lines; rolls measured (test 46, 200 lucks walking in from 60 tiles): one in 2 put 10 wings in sight, one in 8 left
  the meadow empty one walk in five; set one in 6 (wings, 184/200 found alive, 5.4 in sight) and one in 4 (mudhops,
  187/200, 1.9). Without the aim: 72 and 17 of 200. m14's three tests changed as §6.3 names (the cost test renamed
  `ABeatTriesAtMostThreePlacesAndOneAimedAndFloodsAtMostOnce`); `SpawnTableTests` checks the place lines. Tests 46–48
  (`CritterSpawnTests`), mutations of the crowd, the purse and the aim each caught. Decision 0074 continued.

- **Step 17.** Critters' pictures and call: the motewing's second frame (wings up) in three facings; `CreatureArt.Frames`,
  `FrameAt` (6 beats a second, by id), `Lift` (a motewing hovers 5 px and bobs 1.5; a mudhop moving hops 3 px every
  0.4 s); `ArtLibrary.Creature` takes a frame; `Scene` asks both; the lab shows every frame. `call.mudhop` (two pulsed
  croaks, 0.52 s, −17 dB peak; its waveform looked at); `CreatureKind.Call` set for the mudhop; `SoundNames` takes calls;
  `Soundscape.Calls.cs` hears each one within hearing once a wait of 6 to 14 s by its id. Test 49 as two
  (`CritterArtTests`). Decision 0074 accepted.

- **Step 18.** What comes back: flowers leave stems (`DropsUpTo` 2), a blossom tree a bare tree (`DropsUpTo` 3); the two
  growth lines (5–9 and 8–14 minutes); `GrowthRules` refuses only a line that changes what stops feet (`Blocks`,
  `Low`), with a sentence naming both; `Digging.Strike` takes the striker's place, and a drop bursts there where what
  is left blocks (the player passes its body). The icons were in since step 1. Tests 50–52 (`PlaceGrowthTests`);
  mutation (drop at the middle) caught. Decision 0076 accepted.

- **Step 19.** The last look. The walk film made again with the critter lines (no wait, no creature of the cave): the
  window shows up to five motewings crossing seed 1's meadow; its moment kept as `meadow-alive.png`. That showed that
  test 46's "in sight" (28 tiles) was more than a window shows, so it now counts what a 1920 by 1080 window shows (30
  by 17 tiles): 179 and 184 walks of 200; the rolls stand. The still of a pond showed mudhops lost in the dark, so their
  eyes are their glow, as the mossback's are (`APondWalkedToIsAlive`, `pond-alive.png`). `AGroveGatheredBloomsAgain`
  (`grove-gathered.png`, `grove-again.png`), `critters.png`; the pond and skywell renders have mudhops calling.
  `docs/shots/places/` (19 pictures, 7 MB with `now/`), `docs/shots/now/` (title, window, `meadow.png` in place of
  `garden.png`); the roadmap, the README, `owner.md` with all twelve questions at once; decisions 0070 to 0076 read
  against the code (0075's note on calls brought up to date). 607 tests.

- **Draft pull request 19** into `m15-growing` (93b4c32), the owner's questions in its body.
- **Fix round 1** (review 1 of steps 1 to 14, `review-1.md`; answers in `answers-1.md`). M1: the light test now places
  the sky four past what the west view shows and compares the blended edge; margins 1, 2 and 3 each fail it. M2: the
  greatfern redrawn from a line of action, 34 by 42, and a lab rule against mirrored halves. S1: a ringed place's depth
  and the day's depth and fall-off are chamfers (3 across, 4 corner to corner), bands joined at corners; the skywell an
  oasis (broader pool, fanleaves, reeds, greatferns). The meadow's middle: lone trees in leaf, boulders, bushes, tall
  grass, strewn far apart. S4: a test that the director asks without the places' lines (mutation caught). S5: trees'
  designs from all alike. N1 to N8 each fixed. The lead's two points: motewings sky blue; `PlaceMost` per place (six
  wings at a meadow). Generation version 62, goldens pinned. The film walks seed 2's meadow now (seed 1's moved), stood
  a moment first, and measures the day alone. 609 tests.
- **Round 7 of the art**, pinned: a tree's leaf muted a fifth of the way to grey (`Foliage`) and its crown lit a little
  more inside; every leaf tree's reading 1.00; terrain 0.981, creatures 0.978, cohesive 1.00.
- **Fix round 2** (review 2 of the whole milestone, `review-2.md`; answers in `answers-2.md`).
  - M1: the margin is held by what needs it, the bounce of a torch's light round a corner
    (`LightTests.ATilesLightIsTheSameWhicheverViewShowsIt`). Margins 1, 2 and 3 each fail it; 4 passes. The day needs
    none, and the docs say so.
  - S1: a place's share is counted on the line's grounds over the breadth of its structure (`SpawnLine.PlaceReach`).
    A meadow 51 across keeps six wings.
  - S2: PR 19's body rewritten, final.
  - N1: a ringed place's spurs given up to the band outside (generation version 63, goldens pinned).
  - N2: the CHANGELOG line fixed.
  - N3: the film saves frames once the held name has faded.
  - N4: noted.
  - 610 tests.

## Next

The second look of the review, if the lead asks for one.

## Open questions for the lead

None.
