# m17-meadow-art: progress

The builder's log (`docs/work/process.md`). The plan is `plan.md`, with its review folded in; the points for review
are after steps 3, 6, 12 and 15, and the end.

## Now

All 18 steps are built, and art round 25. The builders and the reviewer stopped on their weekly limit (until 24
December, 03:00) half way through round 25; the owner chose that the lead finish it (18 December, 22:30), and the
independent review of everything after `6e6577b` (review 5) waits for the 24th. Next: review 5, its fixes, the gate,
and the owner's answers (`owner.md`).

## Done

- **Step 0.** This log begun. The base, `m16-natural-places` at 182e0b2 with the brief and the plan (39ff6c7), is
  green: 610 tests, generation version 63.

- **Step 1.** The owner's pictures in the lab (decision 0077). `references/owner/` 26 and 27, 48 parts cut (masks
  drawn for the three broad trees; three grass boxes moved off flowers, a bush and water; a `foot` mark for each
  thing), `Subject.Against`, `Matches.cs`, the group `owner`, `owner.png` and `meadow.png`, `parts/cut.json` in place
  of a Python check in the tests. Grass and the leaf tree shown only in `terrain`. Round 8 pinned: owner 0.65, the
  "before". Tests added: `EveryOwnerPartHasOursBesideIt`, `NoMatchAgainstAStudyReference`,
  `TheMatchesSeeWhatTheyAreMeantToSee`; the SHA test holds 27 pictures and the cut record. 613 tests.
  - Not as the plan wrote it: the study's parts and `NoMatchAgainstAStudyReference` were for step 13; the test is in
    now, since the lab's refusal is. The study's parts still come at step 13. `owner-edge-*` are of the kind
    `owner-edge` until step 13 makes them `edge`.
- **Step 2.** Grass (decision 0079). `Palette.Meadow`, `Earth` and four petal ramps; `GroundLook`'s fields and
  `CloverLook`; `TerrainPainter.Grass.cs` (clover, blotches, flecks, earth in whole patches, `Tooth`); the fringe in
  `OpenTile`. Round 9 pinned: owner 0.70. Tests: `MeadowArtTests` (`OtherGroundsAreAsTheyWere`,
  `CloverGrowsInDrifts`, `EarthShowsThroughAtTheEdge`, `GrassEndsInBlades`,
  `GrassAndGrassUnderTheSkyRunIntoEachOther`, `TheGrassSheet`), each mutated and seen to fail. 619 tests.
  - Not as the plan wrote it: bare earth is whole patches by a cell, decided by the tile under each patch's middle
    (within the two tiles read), not a lattice field blended by `Bare`: a field gave specks and slivers, and a
    per-pixel `Bare` cut patches along the line between the two grasses. `Bare` is of 1,024 (640 and 50), not 26 and
    6. Teeth are by the place along an edge, not by cells of two by two, which left holes. Patches are off for
    grass (the blotches take their place). The turfed rock's lightest tone is a little darker, to stand off the new
    grass. Look at: `build/shots/meadow/grass.png`, `build/artlab/meadow.png`, `owner.png`.
- **Step 3.** The broad tree (decision 0078). `Palette.Canopy`, `Bark`; `ObjectArt.Crowns.cs` (`PaintCrown`,
  `BroadLumps`, `PaintTrunk`, `PaintBough`, `PaintFootGrass`); `leaf-tree` 76 by 80, six designs, three frames;
  `WorldRenderer.SideMargin` 3 (the overview too); `Picture.ShadowHeight`. Round 10 pinned: owner 0.84. Tests:
  `MeadowArtTests.ATreeIsFourTilesAcross`, `ACrownIsMostlyShade`, `ACrownIsLitAlongItsTop`, `NoTwoDesignsAreAlike`;
  `WorldRendererTests.ATreeAtTheScreensEdgeDoesNotPop` (seen to fail at a margin of 1). 624 tests. Generation is
  still version 63.
  - Not as the plan wrote it: a lump is a rosette of eight leaves, not a round with points along its underside; a
    lump shades the one behind for three rows, not two; the crown's holes are filled with its dark inside; designs 3
    to 6 are grown from the two seeds (turned, stretched, jittered), not by rows; the trunk is 10 wide and flares over
    9 rows with a square, not a power of 2.2 (no power is taken). `DaylightTests` holds the light field at 45 by 33.
  - Look at: `build/artlab/owner.png` (the tree rows on top), `build/artlab/meadow.png`,
    `build/shots/places/trees.png`, `build/shots/meadow/grass.png`, `build/shots/meadow/tree-at-the-edge.png`,
    `build/shots/places/meadow-alive.png`.

- **Art round 11** (the lead's eye, after review point 1; `docs/art/log.md`): the ramps nearer the owner's first
  picture (vivid, where the second's read grey-olive on ours), a crown of eleven rounder lumps each with a cap of
  light, a stouter warmer trunk with three boughs, a deep green shade (`Picture.ShadowTone`), grass a rich green
  with clover in clumps and darker gaps, fewer flecks. Owner 0.84 to 0.87; pinned. Generation still 63.
- **Art round 12** (the lead's correction): colour from the owner's second picture, as they said, kept vivid: a body
  in its middle tones, the light its yellow-greens, the shade its deep blue-green. Why it had read grey is in the
  log. Round 11's form kept. Owner 0.87; the colour matches against B back to 1.00. Pinned.
- **Review 1** (`review-1.md`, answered in `answers-1.md`) and **the owner's word of 18 December** (`brief.md`,
  decision 0086, the plan's "Revised for the owner's word"): art round 13. The lab sees form (three new matches);
  crowns of leaves, six designs from three crowns; grass with no flecks, clumps of several sizes, light and shade,
  earth as bright as grass; petalfall is grass under petals; the painting cost test brought forward. 627 tests.
  - What can be taken, with what, and what it leaves is decided in 0086 and built with each kind: trees at step 5.
  - The leafy creature (`owner-art/creature.jpg`) joins steps 14 and 15 as `leaf-creature`, a placeholder name.
  - For `owner.md`, added: the creature's name; whether trees should be planted; which things should come back.
  - The rounds the plan numbers 11 and on are three later now.
- **Step 4, strewing by rules** (decision 0080): `RingStrewn`'s fields, `Gen/Forms/Strewing.cs`, a place's nature and a
  generator a line (`Parts.Strewn`, `Parts.Pool`), the cheaper guard, the refusals, `NatureTests` (12, five mutations
  seen to fail). **Generation version 80**; goldens pinned again. 639 tests.
  - Not as the plan wrote it: a line on the pool's letter waits for the pool (step 12); `AtWater` and `OffShore` are
    said of water in general and tested on a band of it. Two film tests bound to seed 1's old layout restated.
  - Printed: a meadow's lay floods 0.1 times on the mean and visits 14,149 tiles at most; 0.2 ms at the slowest.
- **Step 5, birches and spruces; trees that can be felled** (decisions 0078, 0086): `Palette.Needle`, `Gold`,
  `Birchbark`; `birch`, `golden-birch`, `spruce`, `young-tree`, `young-spruce`, `tree-stump` (a first picture; its
  own at step 10); `ObjectArt.Spruces.cs`; every tree fellable with a pick, a bare one and the greatfern too;
  `TakingTests`. Not strewn yet. Generation still 80. Art round 14.
  - Not as the plan wrote it: the birch's crown is `Canopy`, not a step lighter (it read pale beside the owner's); a
    spruce's tier starts at half its hem's width and droops at its ends; `PlayTests` now lets what a thing leaves be
    lower than it (a stump under a tree), never the other way.
  - `MeadowArtTests.ACrownIsMostlyShade` holds 35 to 55 % shade and 22 to 40 % light (it was 15 to 30 % light).

- **Step 6, trees by rule** (decision 0080): the meadow's lines 1 to 6 and 3b and the glade's trees;
  `NatureTests.AMeadowsTreesStandAsTheOwnersDo`, `AGladesTreesAreAMeadowsInSmall`. **Generation version 81**; goldens
  pinned again (their text has letters for the new trees). 648 tests.
  - Not as the plan wrote it: a group short of its least is taken back whole (so no golden birch stands alone);
    young spruces are held to depth 8 so they stay out of the middle; the glade's young tree is the letter `Y`
    (`t` is the table's torch); counts tuned so a meadow has 13 to 27 trees (young spruces 2 to 4, young trees 4 to 5).
  - Printed: 19.8 trees a meadow on the mean; a golden stand in 107 of 200; a lone tree in the middle in 51.
  - Look at: `build/artlab/meadow.png` (a screen of ours beside the owner's), `build/artlab/owner.png`.
  - **Review point 2.**

- **Art round 16** (the lead, after review point 2): the lie of the land in the grass (`GroundLook.Lie`), clover in
  clearer patches, the spruce's tiers lit along their tops; `texture-off` measured over the owner's own reach.
- **Step 7, a crown thins when you are behind it** (decision 0082): `Picture.Thins`, `ArtLibrary.Thinned`,
  `WorldRenderer.CrownsThin`, `Look.CrownsThin`; `AFigureBehindACrownIsSeenThroughIt`. Look at
  `build/shots/places/tree-thinned.png`.
- **Review 2** (`review-2.md`, answered in `answers-2.md`): the guard's count (M1), the lab's grass measures, the
  timing bounds, the two tests of the owner's rule; the spruce and the birch painted again.
- **Step 8, undergrowth and stones** (round 17): bush, boulder (low now), tall grass painted again; `fern`, `pebbles`,
  `mushrooms`, `leaf-clump`, and what is left behind (`cut-grass`, `cut-fern`, `cut-bush`, `mushroom-spawn`); the item
  `mushroom`; all taken as decision 0086 says (`TakingTests`). None strewn yet (step 11).
- **Step 9, flowers** (decision 0087): a colour is a kind (`Tiles.FlowerKinds`, with `StemKinds`), a clump five to
  seven blooms laid by rule, `blue-spikes`; nothing mirrored. Not `BloomOf`: a group strewn of one kind is a patch of
  one colour. Strewn at step 11.
- **Step 10, logs and stumps** (decision 0084): five kinds of piece, `TileKind.Piece`, `Digging.TakeTheRest`;
  `ObjectArt.Logs.cs`; the stump's second design. Strewn at step 11.
- **Step 11, by rule** (version 82): the meadow's, the glade's and the grove's lines; `Parts.Strewn` with no string;
  `NatureTests.WhatGrowsInAMeadowKeepsToWhatItGrowsBy`, `FlowersStandInPatchesOfOneColour`,
  `PlaceCostTests.AMeadowsScreenDrawsABoundedNumberOfThings`. Not yet: amber caps (with the light, step 13).
- **Step 12, the pool** (decision 0081, version 83): `RingPool`, `Ringed.Pool`, `pool-water` (`&`), `lily-pads`,
  `WaterLook.Cut`, `Palette.Pool`, `Bank`, `Pad`; reeds and the fanleaf taken (`cut-reeds`, `cut-fanleaf`); `PoolTests`.
  **Review point 3.** Unsure: the pool's shore is squarer than the owner's.
- **Art rounds 21 and 22** (the lead and review 3): the pool's shore round, pads in groups, lime clover.
- **Review 3** (`review-3.md`, answered in `answers-3.md`).
- **Step 13, the meadow's light** (decision 0085, version 84): green shade, the day in pools, dappled shade, shafts
  with pools and motes, `amber-caps`; `MeadowLightTests`; the lab's `light.png`. Not built: `shade-hue`, the study's
  five parts.
- **Steps 14 and 15, the animals** (decision 0083): `Shy`, `FleeFor`, `FleeSpeed`, `Restless`; seven kinds with the
  leaf creature; `CreatureArt.Meadow.cs`; the spawn lines, the purse at 16, butterflies for motewings in meadows.
  Not as planned: no perch, no call, the glade has every animal (decision 0083 says why). **Review point 4.**
- **Review 4** (`review-4.md`, answered in `answers-4.md`) and the lead's notes, art round 23: the big animals keep to
  broad meadows (`SpawnRule.AtLeast`), the tests asked for, the animals beside the owner's parts, the bird perches
  and eases into flight; the light warmer and deeper (standing shade, gold rays, a wider margin); trees doubled and the
  pool a capsule (**generation version 85**); the leaf creature's mask. Committed by the new builder in four commits
  (6d18f2d, 90aab9e, 45adb39, acd697f), the check green at 686 tests.
- **Step 16, the edge sheet**: `place-edges.png` opens with the owner's two pictures where they end and the study, each
  a screen of the game's size (windows of the whole pictures, shown and never matched), then ours three ways, then the
  edges as the lab measures them and references 02 and 05. `TheEdgeSheetShowsThreeEdgesBesideTheReferences` holds the
  order and sizes. How a place ends does not change.
- **Step 17, cost gathered**: `PlaceCostTests.AFrameInAMeadowIsBoundedAndKeepsWhatItPaints` walks a screen through a
  whole meadow, down and across, and holds what a frame draws, the light's quads, the pictures kept, the atlas and what
  a walk makes. It found that walking made 48 KB a tile crossed: the light picture was made again whenever the field
  grew or shrank by a row as the view moved; `WorldRenderer` now keeps one of each size (seen to fail without it). The
  plan's 60 quads of light was a guess before rays stood on one rim tile in two and counting none of the cave's glowcaps;
  the bound is 100, rays 20 and motes 20. Figures, from the full check (two cores, no GPU):

  | What | Figure | Bound |
  | --- | --- | --- |
  | Painting a chunk of 16 by 16 (least of 30) | clay 2.5 ms, grass 9.5, sky grass 9.4 (medians 2.9, 11.4, 11.7) | grass under 5 × clay and 40 ms |
  | Laying a meadow (500 lays) | 1.10 ms the median, 1.67 the slowest; 188,643 tiles visited at most; 10.2 floods of the guard | 20 ms; floods under 20 |
  | Laying a glade, a grove, a skywell, a pond | 0.30, 0.09, 0.03, 0.01 ms the median | as above |
  | What stands on a screen with its margins (41 meadows, every window) | 130 at most, 128 at a middle; 158 lying flat, baked | 220 |
  | A frame walking a meadow (419 frames) | 116 standing things, 41 shades, 20 rays, 78 quads of light (20 motes) | 220; rays 20, motes 20, light 100 |
  | Pictures a meadow keeps | 124 painted once, none again; the largest a broad tree's, 76 by 80 | under 400; a page is 256 |
  | Walking down a meadow seen | 0 bytes made; the atlas never started over | 0 |
  | A chunk made, by biome (median) | hollows 0.13 ms, rimstone 0.18, mossdeep 0.21, cinderways 0.20 | 2 ms |

- **Art round 24** (`docs/art/log.md`), on the lead's five checks: gold shafts into warm pools; most of the open ground
  in full sun and the standing shade deeper where it lies (`CloudFrom`, `DappleFrom`, `Dapple` 0.38), so a screen is as
  bright as the owner's (`lit-brightness` 90, `bright` 5.4 %); flowers half as many again, the rarer colours strewn
  first (**generation version 86**, goldens pinned); the pool weighed over five tiles, an oval, a step darker at its
  bank; the leaf creature's face a skull of bone. Owner 0.78, pinned. Commit 517f303, 687 tests.
- **Step 18, the meadow whole**: the film retaken (`walk-film.png`, 70 frames, `places/walk.wav`); every picture under
  `docs/shots/places/` retaken, with `amber-caps.png`, `light-rim.png` and `tree-thinned.png` added; the lab's sheets for
  the owner, `beside.png` (each thing, theirs and ours) and `colourings.png` (grass and a tree in each picture's
  colours: `Subjects.Colourings.cs`, `ArtLabTests.TheColouringsSheetShowsOursInEachPicturesColours`); the owner page's
  side-by-sides set together by `tools/mockups/owner_pack.py` into `docs/shots/meadow/`; `owner.md`; style, structure,
  roadmap, changelog and `CLAUDE.md` brought up to date.
  - Not as the plan wrote it: `meadow-trees.png` is `beside.png`, which has every tree and everything else beside the
    owner's; the lab's sheets are in `docs/shots/meadow/`, not copied again into `docs/shots/places/`.
  - Looked at: `beside-first.png`, `beside-second.png`, `light-beside-study.png`, `creature-beside.png`,
    `meadow-pool.png`, the film's frames, `meadow-alive.png`.
  - Still short of the owner's pictures: `canopy-share` 43 % against their 18 to 25 (twice the trees on a screen closer
    in than theirs, the lead's choice); the grass a step less saturated than A's; the edge's shade turns less blue than
    theirs (`shade-hue` 9° against 27° to 45°); no call for the bluebird.
- **Art round 25, lighter and more open** (begun by the builder, finished by the lead; `docs/art/log.md`, decision
  0085's fourth round): fewer trees and bushes (**generation version 87**, goldens pinned: seeds 2, 2026 and 31337
  moved; the golden text files did not); shade over bare grass faint and the trees' a little deeper; a brighter, yellower
  grass ramp whose darkest body tone is its second; the pool with no glints or stones, a soft bank of earth. Owner 0.79,
  pinned as round 25. 688 tests.
  - Tests changed, each for a reason written beside it: `AMeadowsLightLiesInPools` holds bare grass under the owner's
    most (the owner's span is now asked of a whole screen, in `TheArtKeepsItsRulesAndItsPinnedScores`);
    `ATreesShadeIsDappled` splits strong from weak shade between the two named alphas; `DaylightIsFullInTheOpen...` asks
    a tile three deep for two thirds of the way to the sun (it had read it as full day, hidden by the looser least);
    `AMeadowsTreesStandAsTheOwnersDo` 20 to 40 trees (27 on the mean, the dark share being the measure); the lone tree
    in a meadow's middle keeps clear of the broad trees by their own spacing, 6; the colourings' map and its test take
    the grass's tones as they now are. `GrassOfNoiseScoresWorseThanOurs` prints each reading, ours beside the noise's.
  - Looked at: `meadow.png`, `beside.png`, `places/meadow-screen.png`, `places/meadow-alive.png`.
  - Still short: `bright` 6.0 % against their 4.9 to 5.7 (the clover's lights; lowering them more made the grass flat).

## Next

Review 5 (from 24 December), then its fixes and the gate.

## Figures written down

Measured from the pictures before anything was painted (`plan.md` §7.5, round 8), for the tests of the light (step 13):

| Picture | Part | Lit ground: 10th centile | 90th centile | 90th over 10th |
| --- | --- | --- | --- | --- |
| A (`meadow-overall.png`) | its middle screen, [300, 320, 960, 540] | 66 | 135 | 2.04 |
| A | its middle, wide, [380, 380, 640, 400] | 70 | 133 | 1.91 |
| B (`meadow-colour.png`) | its screen, [240, 8, 960, 540] (27 % of it dark) | 57 | 142 | 2.50 |
| The study | its lit ground, [330, 175, 150, 100] | 54 | 123 | 2.29 |

Brightness is 0.299 R + 0.587 G + 0.114 B of 255, at one art pixel to a pixel; "lit" is 38 and over, the lab's bound
for near black.

## Open questions for the lead

None. (Whose colour: answered by the lead from the owner's words, the second picture's. Round 12 took it. For
`owner.md`: a strip of grass and a tree in each picture's colouring, so the owner can confirm. The first picture's
ramps are round 11's, in `git show ec6c92a:src/Game.Client/Art/Palette.cs`.)
