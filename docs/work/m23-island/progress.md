# Milestone 23: progress

- Branch `m23-island` from `main` at 8382fe3 (generation 162).
- [x] the approved sand, sea, beach and rock studied (decisions 0128 and 0130, cove.py, docs/art/view.md); the explorer's own
      pictures handed to mock-ups (`StageShots.ThingsMockUpsStandAmong`: `sprites/explorer-<way>-<step>`)
- [x] the coast staged on the game's own ground (`stages/coast.layers`) and drawn in rounds (coast.py): three waters, two ends
      of the world, a walk along it; set beside the hidden beach each round
- [x] the island seen whole (island.py): ten seeds, one read, one shore cut three ways
- [x] sent to the owner, 27 December 2026. His picks, the same night: the home water a "mix between clear lagoon and rolling
      surf"; where the world ends, "Dark deep (but of course more tile-focused than mock-up)"; the shore "Some B some C maybe?";
      rock in the sea and pockets of sand stay ("love the rocks and pickets of sand etc. Maybe some chests and other cool
      finds too!"); the size "Fine for now!"; "No higher cliffs needed. Would mess up mining etc."
- [x] round two of the mock-ups after his picks (coast.py `chosen`): the home water, the dark deep by the tile, a chest, a
      cask, a bottle
- [x] **sub-step 1, the island in generation and its rules** (decisions 0160 and 0161, generation 200):
  - the zone that is an island and its sea; `Gen/Island.cs`; flat biomes; the strand and six kinds of sea as tiles and biomes
  - the lands to either side of a border that goes by home, wandering, with pockets; told in tiles
  - home's sure land (380 tiles); the coast's field worked out only when the shore is asked after
  - rocky stretches with pockets of sand; the island made as broad as was asked; every field turned out of line with the tiles
  - landmarks near home and 24 tiles from everything; `/go strand`, `/go shallows`; the map of a seed with its sea
  - the shallows waded; only boards laid on them, and what is built stands on the boards; no fire there
  - tests moved from the ring and the great wall to the island: `IslandTests` (new), `RoundHome`, the golden worlds pinned
    again with a window at the shore, the walk through every biome down into the sea, four whole islands in `ReachTests`
  - measured: 24 seeds 1,970 to 2,240 tiles across; beach along 71% to 84% of a shore; each land at least 22% of what lies
    within 320 tiles of home; an island's field made in about 50 ms, once; the sea walked to from home on four islands of four
    with nothing dug
  - found on the way, and mended: the Blushgrove's petals in the air were over any ground under the sky near it, so a grove
    beside it had them, and lost them at a stroke 48 tiles off (`InSightTests` showed it once seed 1 had such a grove):
    they keep to the place's own bounds now. Motes of a ray were counted to a cap a screen, so which rays had theirs went
    by the window: every ray has its two now. The full suite: 943 passed.
- [x] **sub-step 2, the sea as the owner chose it, in the game** (decision 0162):
  - `Rendering/Sea/`: `OpenSea` (chunks near the player, a frame of it, its surf) and `SeaChunk` (its shore by the painter's own rounding, its bed, the still water); `SeaLook`, `TerrainLooks.HomeWater`
  - waves by the clock and the place alone, toward the shore wherever the open sea lies; the mock-up's measures; a long swell, its shade, glints and white caps past the shallows; the three kinds of dark
  - the surf for a shore that runs any way: run-up, wet sand that dries, lip, lace, two lines of foam; foam, shade and a dark picture at rock; nothing painted under boards
  - wading (`Mover.Sunk`): to the shins, rings, no shadow; creatures too; `step.wade`, `wash.surf` (the ambience at nine voices)
  - made before it can be seen (22 chunks on a walk of 53 tiles, none in sight); a painting 5 to 8 ms on the tests' machine, 20 a second, over two frames; nothing new made
  - `Overview.Paint` draws it, so the lab's sheets have it; the strand is in `InSightTests`
  - `SeaTests` (seven, no window), `CoastShotsTests` (pictures of the game: `build/shots/coast/`)
  - `CoastFilmTests`: a walk down the strand, a wave watched, out into the shallows, along, to where the shelf begins and back, with the game's own sound when made to be watched
  - the full suite: 954 passed
  - **the look, set beside the mock-up pixel by pixel before it went to the owner**: the game's sea was duller and greener than what he chose (the shelf (28, 89, 117) on the screen against the mock-up's (30, 99, 141)), its shelf flat, its
    glints a lattice. Found: the mock-up's light was brighter and whiter than the game's day; the mock-up picks the water's tone by the wave's slope, and the build had left that out; glints were found along the screen's rows and columns.
    Mended: the coast's own day (`Daylight.OnCoast`), the sea painted lighter (`SeaLook.Lift`), the tone by the slope (`SeaChunk.Tone`), glints along a crest (`OpenSea.Tops`), white caps on the swell's seaward edge, the bed's things by
    handfuls. A painting is 6.1 and 9.4 ms now (it was 5.3 and 8).
  - not there, and said so in the record: the dark is 26 tiles from the shore and seen only on the map and in the broadest windows; a rocky shore is a dark cave meeting the water; nothing is mirrored but rock; the wash heard is not in time
    with the wave seen
- [x] **sub-step 3a, the coast's own rock** (decision 0163, generation 201): saltstone near the water and behind a beach, on the beach's sand under the sky and under the roof; the caves closed toward a shore with no
      beach, and no more opened behind one; rock and rocks (`sea-rock`, composed from the hidden beach's rocks and bare pebbles) in the shallows, the sea breaking at their foot; loose things by handfuls;
      `IslandTests.TheCoastsOwnRockStandsAtTheWater`
- [x] **sub-step 3b, the rocks as chosen** (decision 0164, generation 202): set beside the mock-up, 3a's rocks were small dark lumps (the hidden beach's, which are the meadow's). Now the mock-up's own stones, written out by
      `tools/mockups/export_coast.py`: twelve rocks, eight crags over two tiles (`LooseRule.East`: a loose rule for a thing two tiles long, its pieces agreeing across chunks), ten boulders and six handfuls of pebbles for the strand;
      the sea breaks at each one's own foot, ragged; saltstone warmed to the brown of the chosen coast. `IslandTests.ACragStandsWholeOverItsTwoTiles`, `TakingTests.TheCoastsRocksAreBrokenWithAStonePickAndACragGoesWhole`,
      `CoastShotsTests` frames 09 and 10.
  - not there: gulls on the rocks (the mock-up has them)
- [x] **sub-step 3c, valleys** (decision 0165, generation 203): lines walked out of the seed (`Gen/Vales.cs`), one from each gate, others by chance, some down to the sea; a pass between the ways and the pits; strewn by each
      plot with the meadow's own engine (`ValeStrewing`); no structure within six tiles of one; `/go valley`. `ValeTests`, `ValeShotsTests`; `GenTests`, `FeltTests`, `IslandTests`, `ReachTests` taught them.
  - found by looking at the game's frames: a valley three tiles broad was a dim cleft (the day is four tiles deep), so the narrowest is 4.2 from middle to edge now; the worn way two or three tiles broad read as a road, so it is a
    trail of one or two for stretches; where two valleys ran into one another, things stood on the narrower one's middle (a tile was measured from the deepest valley's line, not the nearest); a log lay across a plot's passage.
  - not there: rivers (a later step); a name of their own (they are Brightlea and Skywell, as the ground is); gulls
- [x] **sub-step 3d, waves and rocks** (decision 0167; the owner, 27 December: "it also breaks on rocks etc. and not right through"): researched first (wave maps, height grids, particles, what other games do; the full wave equation run beside it
      for how late and how weak a wave is behind a rock); then the waterline of a thing from its own picture (`Art/Waterline.cs`), the wave map a chunk (`SeaChunk.Waves.cs`), strikes by the clock and the place (`OpenSea.Strikes.cs`), the water in the
      air worked out (`WaterSheet.cs`, `Scene.Spray.cs`), waders struck too, some strikes heard (`wave.strikes`). `WaveTests` (eleven, no window), `SeaTests`, `CoastShotsTests` frame 11.
  - found by looking: predrawn splashes sat before the rock and not on it (the owner said so too); ovals written beside the pictures were up to ten pixels off; splashes made of columns looked like icicles; one flat patch of white where a wave
    struck, so the white water now grows out, opens into lace and has green between its threads; the same lace at every strike, so each wave has its own now
  - found by drawing the map itself: right behind a rock the way round was told three times too long
  - the owner, of the first film: "The water is fucking amazing!", and that some waves broke on rocks with none to be seen before: a wave is now seen to rise before the rock it strikes (`SeaChunk.Ahead`, `Farther`), and nobody is splashed by a wave
    that is not seen
  - the making of the sea's chunks shares out its work by what is in a step, not by the step: rocky chunks have more to be done
  - not there: a boat's lee and wake (with the boat); the hidden beach's own older sea, with two rocks in it
- [x] **sub-step 3e, finds on the shore** (decision 0168, generation 204; the owner, 27 December: "Let's proceed with all"): mocked up first (`tools/mockups/finds.py`), the bottle, the anchor and the clams drawn again until they were right for the owner; then the table (`Finds`), the hoards
      (`Hoards`), a pass that lays them (`Gen/Washed.cs`), the system (`Sim/Shore/`), nine treasures and what is made of the rest (`tools/mockups/treasure.py`), their pictures (`export_finds.py`), what is seen of it (`Scene.Finds*.cs`), nineteen sounds (`SoundLibrary.Shore.cs`), the
      captain's hat on the explorer, letters' crosses on the map; gulls and crabs (`Game.Client/Life`). `ShoreTests`, `ShoreLooksTests`, `ShoreLifeTests`, `ShoreFilmTests` (`build/shots/shore/`).
  - the owner on the way: more in the chests than coins (ores, food, coins; done), no bubble pipe and no cannonball, a pirate's gun with bullets (the first drawing of it, after five others), claw B
  - found by looking: what jumped out of a chest fell at the player's own feet and was gone at once, so it flies out in a fan toward them and lies there for a second; three lamps side by side made plain white light, so the film sets them eight tiles apart
  - found by the export: the explorer's file could not hold more than 255 colours; two bytes to a colour now
  - not there: a use for ore; a trunk to store things in; the boat
- [x] **sub-step 3f, chests that open, finds that are struck, grottos** (decision 0169, generation 205; the owner, 27 December: "chests should open like chests - like in terraria etc."): `Sim/Chests`, the bag's slots numbered on, the chest's window, `Shore.Breaks.cs`, `Gen/Grottos.cs`; clams under water, the cross flat, crabs that run. `ChestTests`, `ChestWindowTests`,
      `GrottoTests`, `ShoreFilmTests` anew.
  - found on the way: a grotto told as shut could be walked out of (the plug is as thick now as it takes to bar the way); looking for one took up to 40 ms in a tick (it is spread over ticks, ahead of the player)
- [x] **sub-step 3g, the backs** (decision 0170; the owner, 27 December: "The mossback needs to look better too btw!", "Love them all! So let's keep all!"): four beasts and their four cousins of the Cinderways, sculpted (`tools/mockups/mossback.py`), with a habit each; `BackArt`, `BackPictures`, `Scene.Backs.cs`, `States/Charge.cs`; four sounds. `BackTests`, `WalkTests`, `BackFilmTests`.
  - the owner on the way: thin legs and long jaws were worse than the chunky ones; four sides, no diagonals; the walk "twitched" (eight steps to eleven pixels, shaded afresh in each); a still body with sliding legs was "plastered on"; the whole body in six held steps with its colours still on it is right. Written down as a rule for everything that walks (`docs/art/process.md`)
  - found by looking at the game's frames: they stood on top of the player, so each stops farther off (`KeepsOff`), the horned ones far enough to run
- [x] **sub-step 3h, how they fight** (decision 0171; the owner, 27 December: "Much more engaging fights with personalities by enemy!"), with three small things he asked for beside it: slimes with no dark ring, backs that roll less as they walk, a chest that opens with the camera where it is.
      `Manners`, `Ploys`, `Crowd`, `Shell`, bites as runs; `MannerTests` (twelve), `BeastFighter`, `FightStage`, the films anew.
  - found by measuring how they stand: they went round at random and four mossbacks stayed on one side of the player, so each now goes to where there is most room; hoppers came down on each other, so they look where they will land
  - the owner, of the first film: "a little bit of a long window where none of them try to attack ... should be easier for them to trigger"; measured (`HowLongItIsQuiet`): five platebacks round somebody who walks about, up to 7.7 s; the one whose turn it was ran after them while nearer ones waited, a hit put any of them off, and they gave
    ground to whoever walked at them. Now 0.9 s nine times in ten. And "some weapons can cancel attack buffers": the frying pan does, with stars; it had never been seen in the hand, and is now
  - found by the older tests: a dozen counted on a creature walking straight up to the player; the friends' arrows went where their mark had been
- [x] sub-step 3 (the rest): ten worlds from the game (`docs/shots/m23/ten-islands.png`: ten seeds, each as `--overview` paints it), the walk from home to the sea filmed (`IslandFilmTests`), the pull request
