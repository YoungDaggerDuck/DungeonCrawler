# m16-natural-places: answers to review 1

Each finding of `review-1.md` and what was done, with the lead's added points. Generation is version 62, the goldens
pinned again. Full check: see the commit's message.

## Must fix

- **M1. The test of "the same light in any view" could not fail.** It now places the sky by number, four tiles past the
  last tile the west view can show (25 + 4 = 29). It compares `ShownAt` at that tile's east edge, which blends tile 26,
  lit only by the bounce from 29. `LightMargin` set to 1, 2 and 3 each fails it ("Expected #010101, but it was
  #000000"); 4 passes. Decision 0072 says so. (`DaylightTests.ATilesDaylightIsTheSameWhicheverViewShowsIt`)
- **M2. The greatfern was mirrored halves, lit alike, and smaller than the reeds.** It is redrawn from a line of action:
  - a scaled trunk that bends east, lit on the west;
  - nine unequal fronds arching from its top, each a stalk with leaflets that hang a little, lit by their facing and
    their side (upper left lit, right shaded);
  - 34 by 42, a figure and three quarters high, over the reeds; its fronds' tips sway.

  The lab has a new rule, `no-mirrored-halves`: a tree or standing plant's left half matches its right across the
  middle at most 60 %. Every tree and plant keeps it. A test holds the fern's height against a figure and the reeds.
  (`ObjectArt.Trees.cs`, `tools/ArtLab/Lab.cs`, `WorldRendererTests`)

## Should fix

- **S1. Round places came out square; small places were lit as diamonds.** Both distances are now a chamfer: 3 a step
  across or down, 4 corner to corner, in whole numbers.
  - **The shape** (`Gen/Forms/Ringed.cs`): the outline is 1 deep; any other tile is its distance from the outline,
    made whole tiles to the nearest. Where two tiles of a band meet only at their corners, the deeper tile beside both
    joins that band, band by band from the outside in, so every band stays one piece by construction. The tests'
    depth is the same rule, worked out by a search over the steps; joined tiles are allowed and counted (only the
    skywell's one-deep rim has any, 3 %).
  - **The light** (`LightField.AddDaylight`): a sky tile's depth is its chamfer distance to ground not under the sky,
    taken as a fraction. The ground round an opening takes the rim's day halved a tile out, for three tiles, round
    walls and never between two that meet at a corner. That day is laid after the bounce, so it goes no further. Walls
    are read past the field with the sky, so both stay exact in any view. New checks: a tile out from an opening's
    corner takes the day as from a round edge, and none passes between two walls meeting at a corner.
  - **The oasis**: the skywell's lobes are a tile broader (8 to 9), so its pool is a round pool. Its rim of pale sky
    silt is grown with a plant of its own, the fanleaf (one tile in three), and reeds (one in four). Greatferns stand
    round it, 3 apart. It is 19 to 26 across. `places.png` shows it lit round.
- **The meadow's middle** (the lead's note: "a flat lawn with nothing standing"). On its sky grass, by count, far apart
  and under the guard as trees are:
  - a lone tree in leaf, or two, 12 apart (`leaf-tree`: the blossom tree's trunks under a crown of leaf, measured
    against reference 09's green trees);
  - one to three boulders;
  - two to four low bushes, which shots fly over;
  - clumps of tall grass, one tile in 28, which a figure walks through.

  The screen at a meadow's middle is still all sky ground (`PlaceTests`, 40 meadows: 1.00). A lone tree rustles and a
  bird sings in it (the ambience test now asks only that a meadow has no water).
- **S2. A tree felled, flowers picked for good.** Already closed by step 18. A blossom tree leaves a bare tree, which
  blooms again in 8 to 14 minutes and cannot be felled; flowers leave stems, which flower again in 5 to 9. The comments
  in `Tiles.cs` say so (`PlaceGrowthTests`).
- **S3. The docs.**
  - The roadmap's row 16 names `/go glade`, `/go meadow`, `/go grove`, `/go skywell` and `/go pond`, the walk, the
    critters, what comes back, and `docs/shots/places/`.
  - `owner.md` is written anew with every question at once. It now covers the names (Dayglade and Brightlea, the rest),
    how big and how often (version 62's counts), the skywell as an oasis, the glade, and the day's brightness, its blue
    under the rim and its cloud shadow.
  - `progress.md`'s "Now" is true.
- **S4. Nothing held that the director leaves the gated lines out.** New test,
  `SpawningTests.TheDirectorAsksWhatIsFeltWithoutThePlaces`:
  - a world of loam, felt as mossdeep, with sky grass on every chunk's corner tile, each felt as the meadow;
  - the director still finds mossdeep near and tries its line.

  With `gated: true` it fails ("0 tried, 0 came"). Its first form missed one corner (at (0, 0) the patch was too small
  to be felt), which the mutation showed; the patches are now wide enough, and every corner is checked.
- **S5. Half the trees were one design.** A kind never strewn side by side takes its design from all its designs alike
  (`ObjectArt.SideBySide` is flowers and stems only). A field of 40,000 tiles is a third of each design; a bare tree
  shows its blossom tree's design (`ArtTests.NoTwoFlowerTilesSideBySideAreTheSamePicture`).

## Nits

- **N1.** CLAUDE.md and decision 0075 say "about 9 tiles", and 9.5 leaving by a door, whose sill is grass.
- **N2.** The any-order test makes each order's chunks with one plan of its own, the backward one forgetting its plots
  between chunks. It takes ponds, meadows and groves of three seeds: 6, 3 and 2 places.
- **N3.** `TerrainPainter.WaterMeasures` is gone. Decision 0071 says water reads the 24 tiles within two, held by
  `TerrainTests`' "no further than `Reads`".
- **N4.** `BiomeTests.ABiomeOfPlacesIsNeverOnTheMap` tries open ground, pits, a seam, a seam's wall, a patch, a patch's
  ground and a native. Dropping the `Open` check now fails it.
- **N5.** Each stale comment is fixed:
  - `Biomes.cs`: "within eight (Reach)";
  - `Ringed.cs`: nothing trims;
  - `ArtLibrary.cs`: `Shadow`'s summary is back above it;
  - `CHANGELOG.md`: "made by hand".
- **N6.** The third tree design has a mass behind the others where the boughs showed through; the ring is gone
  (`trees.png`).
- **N7.** CLAUDE.md's "To play" names `/go meadow`, `/go grove`, `/go skywell`, `/go pond` and `/go glade`.
- **N8.** `StructureRules` refuses a band feet stand on inside one they do not: "an island no door reaches", with a test.

## The lead's two points

- **Motewings read as white flowers.** They already hovered, bobbed and beat their wings in frames. Their wings are now
  sky blue deepening to the edge, over a dark body: a colour no flower of a meadow has (`meadow-alive.png`,
  `critters.png`).
- **All twelve critters could gather at one place.** A line of a place may say `PlaceMost`: the most of its kind
  roaming within `Spawning.PlaceReach` (24 tiles) of the place.
  - `Holds` asks it, `Bring` cuts a group to it, and `SpawnRules` refuses one under 0 or over the cap.
  - The shares are six wings at a meadow, five in a grove, and three mudhops at a pond or a skywell. The purse stays
    12.
  - Seed 1 by mossdeep now holds 5, 5 and 2 at three places.
  - `CritterSpawnTests.APlaceTakesNoMoreThanItsShareOfThePurse`: six at a meadow in five minutes, never seven.

## What else moved

- **The walk film.** Generation 62 moved seed 1's meadow; from it, the walk began and ended in sight of the sky. Two
  changes followed:
  - The film now takes the first seed whose meadow can be walked in by one door and out by the other with no sky in
    sight at either end: seed 2. It stands a moment where the walk begins, as a player stops at a sound.
  - It measures the day alone, from a light field round the player's tile. A glowcap by the way out is the cave's
    light, not the place's.

  The wind's falling behind is now held to the meadow's side, whichever way the walk leaves. The meadow's still is
  taken by the nearest motewing after the walk.
- **The save test** sends its player eight chunks east, not seven. In version 62 the two creatures that came stood five
  chunks from there, and so were neither put away nor let go.
- **The lab.** Its edge sheet's turfed band takes the letter `T`; `u` is now the meadow's tree.
- **The art** (`docs/art/log.md`): round M left terrain at 0.97 against its pin, the leaf trees too saturated. Round 7
  mutes a tree's leaf a fifth of the way to grey and lights its crown a little more inside: every leaf tree's reading
  scores 1.00, terrain 0.981. Pinned as round 7.
