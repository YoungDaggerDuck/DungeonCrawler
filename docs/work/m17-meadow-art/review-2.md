# m17-meadow-art: review 2 (ec6c92a..cf0d64a: art round 12, the fixes for review 1, steps 4 to 6)

Reviewer: the same as review 1. I changed no file in the branch. Every probe and mutation was reverted, and
`git status` is clean at cf0d64a.

## Counts

| | Count |
| --- | --- |
| **Must** | 1 |
| **Should** | 9 |
| **Nit** | 6 |

The gravest finding is **M1**. The strewing guard miscounts the tiles feet stand on after any stamp that mixes a
thing that blocks with one that does not. Every later guard flood is then refused. Or, in the worst case, a blocker
that cuts off a pocket of exactly that many tiles is accepted, which breaks the reach guarantee. It is latent: no
table of the game has such a stamp yet. But `StructureRules` allows one, and stamps arrive with steps 8 to 10.

## What was run

- **The full check**, `tools/check.sh` at cf0d64a: **648 passed, 0 failed**, in 300 s, with the builder's runs
  sharing the machine (`/tmp/work/m17-meadow-art/r2/check-full.log`).
- **The two timing tests rerun alone**, three times while the builder's test run held about 110 % of the two cores,
  and once when quieter:
  - under load both failed every time:
    - laying a meadow, 25.8 ms and 29.6 ms at the slowest, against a bound of 20;
    - painting a chunk of grass, 13.0 to 18.8 ms against clay's 3.0;
  - quieter, both passed (meadow 12.75 ms; grass 10.7 against clay 6.1). See S2.
- **The art lab** (`tools/artlab.sh`): owner 0.85 (pinned 0.85), terrain 0.98. Then three mutations, each reverted;
  see the next section.
- **Probes**, in a throwaway file, now deleted:
  - **chunk order:** a meadow's chunks (30 chunks; seeds 1 to 4; 19 to 22 trees each) made in reading order by one
    plan, and shuffled by another plan of the seed, are the same world. This passes;
  - **a mixed stamp:** M1;
  - **no colour in the grass:** fields of grass, sky grass and petalfall, 48 × 48 tiles each, checked pixel by pixel
    for any colour that is neither green nor earth;
  - **the meadow's flowers:** how many, and how clumped, over 100 lays.
- **Mutations**, each reverted:

  | Mutation | Result |
  | --- | --- |
  | No take-back of a group short of its least | `AMeadowsTreesStandAsTheOwnersDo` (golden alone) and `AGladesTreesAreAMeadowsInSmall` fail |
  | No shuffle | `ACappedLineIsSpreadOverThePlace` fails (mean row 6.5 against 14.1) |
  | Earth reaching about 3 tiles | `APatchOfEarthReachesNoFurtherThanAPixelMayRead` fails, and now both `TerrainTests` guards too |
  | A stump that does not block; a spruce with no stump | `TakingTests` (3 of them) and `PlayTests.EveryNameInTheTablesIsAnswered` fail |

## Review 1's findings, checked

| Finding | Now | How it was checked |
| --- | --- | --- |
| M1, false numbers in the log | **Fixed** | Round 10's table holds the pinned run's numbers, with a note |
| S1, the lab is blind to form | **Fixed for the crown, not for the grass**; see new S1 | Lab run with the crown lit from the lower right: owner 0.76 against the pinned 0.85, `light-side-off` 0.30 to 0.38. A crown of noise: `lump-scale-off` 0.85 (score 0.20). Grass of noise: see S1 |
| S2, six designs of one silhouette | Fixed | The sheet shows a dome, a wide crown and a tiered one; the test holds pairs under 0.88 |
| S3, earth as mounds and holes | Fixed, mostly | Lighter and rarer (1.3 % of a fringe's grass). A patch still reads as a little sand mound (`grass.png`, lower left); the owner may judge |
| S4, the cost of grass | **Partly** | On a quiet run grass costs 9.8 ms against clay's 2.9: **3.4 times clay**, over the plan's 3. The test passes only by its added 2 ms (`PlaceCostTests.cs:49`, `3 * clay + 2`). See S2 |
| S5, the two-tile rule unguarded | Fixed | The mutation fails the new test and both `TerrainTests` guards |
| S6, petalfall's edge of blades | Fixed | `FallenPetalsLieOnTheGrassItself`: 0 edge or shade pixels on the line |
| S7, step 7 cuttable | Fixed in the plan | |
| S8, a study part as a target | Fixed | `Lab.Run` refuses; tested |
| S9, the crown lost its leaves | Fixed | Leaves as scales; boughs visible below the crown |
| S10, stamped clover | Fixed as asked | Six sizes, jitter. Now a carpet: see S7 |
| N1 to N9 | Fixed or answered | |

## The owner's word of 18 December (decision 0086), checked

**The grass holds no flower and no coloured speck.** True of grass and grass under the sky: 0 pixels that are
neither green nor earth in 48 × 48 tiles of each, by probe. The flecks are removed from the code. Petalfall holds pink
fallen petals (0.4 % of its pixels); decision 0086 calls them litter. See N2. No test holds the rule: S4.

**Every plant is an object the player can take away, with a sensible drop.**

| What | Status at cf0d64a |
| --- | --- |
| Trees of every kind, the bare tree and the greatfern | Felled with a pick; 650 health with a threshold of 10, so about 5 stone-pick or 14 wood-pick strokes; a bare hand rings off. They give wood and leave a stump |
| The young trees | Give 1 to 2 wood and leave nothing |
| A stump | Blocks, is low, gives 1 to 2 wood when dug, and is gone |
| Flowers and stems | Taken as in milestone 16 |
| The bush, boulder, tall grass, fanleaf and reeds | **Still have health 0 and cannot be taken.** Decision 0086 schedules them for steps 8 and 12; until then the meadow, which strews bushes, boulders and tall grass, has plants the player cannot remove. Not a finding while the steps are pending, but S4 asks for a test that keeps the list honest |
| The pale lily and pads | Not taken, by decision |

**A felled tree leaves a stump that stops feet, then is dug and gone.** True; `TakingTests` holds it.

**Removal never breaks reach.**
- What a thing leaves blocks as it did: `PlayTests` and `TakingTests`.
- `Reach` treats trees as leaving what blocks, so no reach test counts on a way through a tree.
- Digging a stump only opens a tile.
- `ReachTests` passes.

**Saved and hashed.**
- Objects are tiles, and a stump is a tile, so both are saved.
- A struck tile's hurt is not saved (decision 0024), so a half-felled tree is whole after a reload. That is accepted
  design, but the test named for it saves nothing: S3.

## Look, by eye

Pictures are in `/tmp/work/m17-meadow-art/r2/pictures/`: `meadow-top.png`, `meadow-ours.png`, `places-meadow.png`,
`owner-0.png` to `owner-2.png`, `grass.png` and `trees.png`.

**The whole meadow (`places-meadow.png`, seed 1) now reads as the owner's picture A in its composition:**
- trees ring the meadow, spruces stand with their young, a pair of birches, broad trees spaced well, an open middle;
- at this step the step-6 lines are doing what the owner asked.

### Flowers (S5 and S6): the lead is right, and here is why

| | Ours | The owner's |
| --- | --- | --- |
| Flower tiles | **157 a meadow, 20 % of its open sky grass** | Picture A: about 45 clusters on about 860 tiles, about 5 % |
| Clumping | **78 % have another flower beside them; at random it would be 83 %**: no clumping at all | Clumps of one colour, with open grass between |
| Colour | Mixed | One colour to a patch |
| Bloom on a screen (`bloom-share`) | 0.92 % | 1.11 to 2.57 % |

Three causes:
1. **The meadow's line is `new() { Letter = 'v', On = 'a', OneIn = 5 }`** (`Structures.cs:163`): one open tile in
   five, all over, with no groups.
2. **Colour is per tile and forced to differ.** `ObjectArt.PictureAt` gives a flower its design by the chessboard, so
   two side by side never match. A design's index also fixes its colour: violet, gold or white
   (`ObjectArt.Flowers`). So neighbours always differ in design, and colours mix tile by tile. A one-colour patch
   cannot happen.
3. **Each picture is small**: 12 × 10, with 2 or 3 blooms of 2 to 3 px. That is why there are many tiles but little
   bloom.

For steps 9 and 11:
- strew flowers as groups: about 25 to 40 groups of 3 to 6 tiles, `Spread` 1 to 2, `GroupsApart` 4 or so;
- decide colour per patch: either a kind (or letter) per colour strewn as its own group, or `BloomOf` on a grid of 5
  or 6 tiles **without** the plan's "one tile in four takes the second-nearest", which mixes;
- keep the chessboard for the arrangement only;
- draw blooms of 4 to 5 px, five or six to a tile.

### Grass (S7): the lead is right

I measured each 2 × 2-tile block of grass pixels, with trees, flowers and dark excluded.

| | Broad: spread of the block means | Fine: spread within a block | Broad over fine |
| --- | --- | --- | --- |
| The owner's B, lit middle | 12.3 | 20.6 | 0.60 |
| The owner's A, middle screen | 8.3 | | 0.37 |
| Ours, the meadow screen | 6.8 | 18.6 | 0.37 (mostly the cloud shadow and tree shade) |
| Ours, the grass alone (`grass.png` sky grass) | **3.4** | | **0.20** |

- So the texture itself carries about a third of B's broad variation. What variation it has is fine-grained: clover
  clumps, about 1.5 px in `texture-scale`.
- The drifts are two-state: clover or none. The edge is nearly crisp, because `Thickens = 8` ramps a cell's chance
  from none to most over about 27 steps of the drift (`TerrainLooks.cs:110`). Inside a drift the carpet is even.
- How to fix it:
  - swaths of ±2 tones over 4 to 8 tiles, dithered softly at their edges, for B's pools of light;
  - softer drift edges (`Thickens` 2 to 3);
  - let the clover's tone follow the broad light: lighter clumps in the light swaths, a tone down in the shade;
  - add a broad-variation measure to the lab, like the table above, so that the score sees it. It does not now: S1.

### Spruce (S8)

- **Ours:**
  - a straight-sided cone of 6 or 7 near-identical tiers;
  - each hem a row of large regular triangular teeth;
  - flat blue-green, with little left and right light (`light-side` 1.09 to 1.11);
  - it reads as a clip-art Christmas tree.
- **The owner's** (A's spruce-a, B's spruce-b):
  - 8 to 10 smaller tiers that droop;
  - bushy, irregular hems of many small points;
  - a rounder outline;
  - a bright green lit left side and a deep right;
  - needle texture inside each tier.
- **The owner's young spruce** is bright green and bushy. Ours is a small dark cone.
- How to fix it:
  - more, shorter tiers with uneven hems, the teeth 1 to 3 px and irregular;
  - bulge each tier's sides;
  - light each tier across from left to right, not only along its top;
  - lighten the young ones by a step or two;
  - draw masks for `owner-spruce-a`, `owner-spruce-b` and `owner-spruce-young`, so that shape, `light-side-off` and
    `lump-scale-off` are scored for them. Only the broad trees have masks today.

### Birch and golden birch (S9)

- **Our birch:**
  - a broad-tree crown (dense, wide, dark `Canopy`) on a long straight white stick, like a lollipop;
  - no boughs show;
  - `palette-away` 24.1, `light-side` 1.14.
- **The owner's birch** (A):
  - a lighter lime crown, narrow and upright, of separate rising lumps;
  - its white trunk forks into white boughs, seen between the lumps up into the crown.
- **Our golden birch:**
  - flat yellow balls with little shade, gathered at the top;
  - `tone-spread` 0.25, `palette-missed` 31.3 (score 0.60).
- **The owner's golden birch** has olive-gold shade under each cluster and white boughs between the clusters.
- How to fix them:
  - space the birch's lumps so the trunk and white boughs show between them;
  - narrow the crown and make it a step lighter, as the plan had it. The progress note says it "read pale"; the
    owner's is pale;
  - give the gold its deep olive steps in each lump's underside;
  - draw masks for both birch parts.

## Findings

### Must

**M1. The guard's count breaks for a stamp that mixes what blocks and what does not.**
- Where:
  - `src/Game.Sim/Gen/Forms/Strewing.cs:66-69` (`blocks` is true if any letter of the stamp blocks);
  - `:159` (`standable -= stampWide * stampHigh`);
  - `:130-131` and `:148` (the whole stamp is taken out, then compared with `standable - stampWide * stampHigh`);
  - `StructureRules.cs`, the stamp checks, which accept any objects on the band's ground.
- After a stamp such as `["1v"]` (a bush, then flowers walked through), `standable` is one short for each such tile.
  Every later flood then reaches more than `standable − size`, so every blocking thing that needs a flood is refused.
- Probe: six stamps, then boulders one tile in two (most 150), over 200 lays:

  | Stamp | Boulders a lay |
  | --- | --- |
  | `["1"]` | 149.7 |
  | `["1v"]` | **62.9** |

- Worse, when a candidate cuts off exactly as many tiles as the miscount, `reached == standable − size` holds and the
  candidate is **kept**, closing off a pocket. That breaks "every tile feet stand on is walked to from the door".
- `NatureTests.AStampIsLaidWholeOrNotAtAll` uses only blocking letters (`'1','2','3'` are bush, boulder, bush), so
  nothing sees it.
- **Fix:**
  - count, take out and subtract only the stamp's tiles that do not stand; or refuse mixed stamps in `StructureRules`
    with a sentence;
  - add a test of a mixed stamp followed by a blocking line: lays as many, and the walk reaches every tile.

### Should

**S1. Noise grass still beats ours on the grass's scored form match. Review 1's S1 is fixed for the crown only.**
- Where: `tools/ArtLab/Matches.cs:71` (`texture-off`, scored against A's part only).
- A's part has a `texture-scale` of 0.92 px, finer than ours (1.48). So the score pulls ours finer, towards noise,
  which is the opposite of the lead's note (S7).
- Lab run with the grass painted as per-pixel noise of `Meadow[2..5]`:

  | Reading | Ours | Noise |
  | --- | --- | --- |
  | grass-a `texture-off` | 0.61 (score 0.51) | **0.45 (0.73)** |
  | grass-b `tone-spread` | 0.43 (0.33) | **0.17 (0.85)** |
  | grass-c `tone-spread` | 1.00 | 0.62 |
  | The grass's seven scored readings, summed | 5.84 | **6.20** |

- The owner group fell (0.80) only because the meadow screen changed with the grass (`bright` 0.00).
- `ArtLabTests.TheMatchesSeeWhatTheyAreMeantToSee` passes on its synthetic pictures, but not on these.
- **Fix:**
  - score texture against the mean of A, B and C, or two scales: fine against A's clover, broad against B;
  - add the broad measure from S7;
  - add a test that runs the real lab's grass subjects painted as noise and expects their grass readings to fall.

**S2. The timing bounds flake on a shared machine, and the plan's grass bound is not met.**
- `PlaceTests.LayingAPlaceVisitsABoundedNumberOfTiles` (`:781`) asserts the slowest of 500 lays under 20 ms:
  - quiet runs gave 6.6 to 13 ms;
  - runs under the builder's load gave 22 to 30 ms, and **failed** twice running alone.
  - A slowest-of-500 time measures GC pauses. `Strewing` allocates five arrays the size of the rectangle a lay, and
    `Parts.Strewn` hashes an interpolated string a line.
- `PlaceCostTests.AMeadowsChunkIsPaintedInBounds` (`:49`) allows 3 × clay + 2 ms:
  - quiet, it is 9.8 against 2.9, which is 3.4 times;
  - under load it **failed**, 13 to 19 against 3.0;
  - the plan's bound is 3 times clay.
- Decision 0080 (lines 94 to 96) says "the meadow floods 0.1 times a lay" (now 0.9) and "the slowest of 500 lays …
  under a quarter of a millisecond". That is false now.
- **Fix:**
  - bound the median or the 90th centile, or allocations, not the slowest;
  - cut the grass to under 3 × clay and drop the +2 ms: clover's drift once a cell; cache the blotch lattices across
    a row;
  - correct the decision's figures.

**S3. `TakingTests.AFellingHalfDoneIsSavedAndPlaysOnTheSame` (`:101`) saves nothing.**
- It plays the same felling twice and compares the hashes. That tests determinism, not saving.
- Plan step 5 asked that a world saved and loaded mid-felling plays on the same. By decision 0024 it cannot: a struck
  tile's hurt is not saved.
- **Fix:** rename it ("…IsTheSamePlayTwice"), and add the true statement as a test: a tree struck and saved is whole
  after a reload, as a wall is. Or decide to save hurt for trees (650 health is a long felling) and record it.

**S4. No test holds the owner's new rule.**
- Two tests are missing:
  - **(a)** that the grass, in every ground look of grass, never paints a colour that is not green or earth; my probe
    shows it holds today, but nothing keeps it;
  - **(b)** that every object a natural place strews can be taken (health over 0), with a shrinking list of those not
    yet (`bush`, `boulder`, `tall-grass`, `fanleaf`, `reeds`) and an explicit list of the never-taken (`pale-lily`,
    pads), like `NotYetPainted`.
- Without (b), step 8 or 12 can miss a kind silently.
- **Fix:** both tests, under the names of decision 0086.

**S5 to S9 are the look. Each is set out, with its numbers and its fix, in "Look, by eye" above.**

| Finding | What | When it is fixed |
| --- | --- | --- |
| S5 | The flowers' strewing | Steps 9 and 11; the causes are recorded here |
| S6 | The flowers' colour, per patch | Steps 9 and 11 |
| S7 | The grass | Current art |
| S8 | The spruce | Current art |
| S9 | The birch and the golden birch | Current art |

### Nits

- **N1.** Decision 0086's table gives birch and golden birch 4 to 6 wood. `Tiles.cs:172-173` gives 3 to 5.
- **N2.** The pink petals of `sky-petalfall` are the one coloured speck left in a ground's texture. Decision 0086
  calls them litter. Put it to the owner in `owner.md`, as they asked for no flowers "as part of the grass".
- **N3.** `CLAUDE.md`, "What this is": "…adds to 0013) 0080 (…" is missing a comma or an "and".
- **N4.** `CLAUDE.md` says "so tuning a line moves no other line and no place". A later line on the same band, or one
  near or clear of the tuned line's letters, does move: tiles are taken. `NatureTests` and decision 0080 say this
  precisely; `CLAUDE.md` overstates it.
- **N5.** `MostBare = TerrainLooks.GrassBare` (`TerrainPainter.Grass.cs`) silently caps any future look's `Bare`
  above 230. Take the most over all looks, or check it in a test.
- **N6.** `Parts.Strewn(line, letter)` hashes an interpolated string for every line of every lay. Resolve it once per
  rule (`StructureRules`).

## What holds

- **Strewing:**
  - each line from its own generator; the place draws one number;
  - shapes and doors pinned from before;
  - the shuffle and the count over eligible tiles;
  - groups taken back whole;
  - nearness by two sweeps, a correct chessboard distance transform;
  - the ring shortcut is sound for blocking-only stamps, being a 4-connected cycle round the thing;
  - the refusals.
- **Determinism:** goldens re-pinned at version 81, and chunk order does not matter, around meadows too (probe).
  `GenCostTests` medians are 0.06 to 0.22 ms a chunk; `PlotTests` pass.
- **Reach:** `ReachTests` pass; trees count as leaving what blocks.
- **The rules:**
  - `Game.Sim` untouched by the client;
  - no shaders;
  - hard edges and no near-black (the lab's rules all kept);
  - `InterfaceCostTests` green.
- **Coherence:**
  - the commit names are true;
  - `CLAUDE.md` says version 81 and the m17 range;
  - `structure.md`, decisions 0078, 0080 and 0086, and the `CHANGELOG` match the code, but for N1, N3, N4 and S2's
    figures.
- **The look:** the meadow's composition, and the broad trees (three silhouettes, leaves, boughs), are a clear step
  toward the owner's.
