# Review 3 of m17-meadow-art: cf0d64a..4afb934

The range is art round 16, steps 7 to 12 (thinning crowns, undergrowth, flowers in clumps, logs, the meadow filled by
rule, the pool), with art rounds 17 to 20 folded into the step commits, and the answers to review 2.

Reviewed at 4afb934, in the worktree `/home/claude/dc-m17-review`. Every probe and mutation was reverted, and
`git status` is clean.

## Counts

**0 must, 5 should, 8 nits.**

- There is nothing wrong in how things are taken, laid, saved, ordered or costed.
- The gravest findings are the look of the pool (S1) and of the grass (S2). The lead was right about both.
- The one failure in the full run is a timing test that is upset by load (S3). It passes alone.

## What was run

- **The full check** (`tools/check.sh`): 671 passed and 1 failed (672 tests), in 379 s. The load average was about 4.5,
  because the builder's MSBuild and tests were running too.
  - The failure: `PlaceCostTests.AMeadowsChunkIsPaintedInBounds`, "And in under five times a chunk of clay's ...
    (11.9 and 16.2 against 3.0)".
- **That failure, rerun:**

  | Run | Clay | Grass | Grass under the sky | Grass ÷ clay | Result |
  | --- | --- | --- | --- | --- | --- |
  | Alone 1 | 3.0 | 11.3 | 11.0 | 3.7 | passed |
  | Alone 2 | 3.0 | 11.1 | 11.1 | 3.7 | passed |
  | Alone 3 | 4.6 | 16.2 | 16.2 | 3.5 | passed |
  | Beside the builder's build | 5.7 | 32.6 | 21.7 | 5.7 | failed |

  (Milliseconds, the least of thirty.)
  - So the cost has not grown. The test flakes under load: S3.
- **`LayingAPlaceVisitsABoundedNumberOfTiles`, alone:** passed.
  - The meadow: a median of 1.12 ms, the slowest 9.3 ms, 5.8 floods of the guard a lay, 175,783 tiles visited at most.
- **Probes, each in a temporary test, then deleted:**

  | Probe | Result |
  | --- | --- |
  | M1 again: boulders laid after a stamp `["1"]` and after a mixed one `["1v"]` | 149.8 and 149.7 a lay. **Fixed** |
  | The take-back with a mixed stamp (every group of 3 taken back) | 149.9 and 149.9. The take-back's arithmetic is right |
  | A stamp that closes in its own walk-through tile, `["111","1v1","111"]` | **62.5 boulders, and 200 of 200 lays not walked whole**. With `["111","111","111"]`: 149.4 and 0. See N1 |
  | Thinning: 240 frames with the player behind a broad tree, Lit and CrownsSway each on and off | The first pass makes 0.77 to 1.1 MB (pictures made once). **The second pass makes 0 bytes**, thinned in every frame |
  | Chunk order: 4 meadows with pools (seeds 1 and 2), their chunks made in a shuffled order by a second plan | The same hash in every case |
  | Spread of the meadow's lines over 300 lays: west against east, north against south, as a share of open grass | Flowers 12.26/12.06/12.19/12.13 %; boulders, ferns, mushrooms, bushes and tufts all within about 3 % of their own share. **No lean** |
  | Where the pool lies (600 lays) | A meadow's pool leans 54:46 to the north (1.7σ) and 52:48 to the west. A glade's sits at the middle (mean \|dx\| 1.4). Not a finding |

- **Mutations, each caught by its test:**

  | Mutation | Test that failed |
  | --- | --- |
  | `Digging` never calls `TakeTheRest` | `TakingTests.TheStrokeThatBreaksAPieceTakesTheWholeLog` ("piece 2 of the log is gone. Expected 0, but it was 69") |
  | The pads' `OffShore` removed (meadow and glade) | `PoolTests.TwoMeadowsInThreeHaveAPoolWideAndShallow` ("A pad has water on all eight sides") |
  | The guard's old count put back (`standable -= stampWide * stampHigh`) | `NatureTests.AStampThatMixes…` (62.7 against 149.8) |

- **By eye:**
  - `docs/shots/meadow/meadow.png`, `owner.png` (every band) and `meadow-pool.png`;
  - `build/shots/places/tree-thinned.png`;
  - the owner's B pond, enlarged beside ours (`pictures/pond-side.png`).
- **Measured on `meadow.png`:** the screen of ours, and the owner's A and B screens.
  - Hue, saturation and value of the green pixels; the dark and light fifths of 16 × 16 blocks.
  - The broad and fine variation (`r2/scripts/broad.py`); the share of brown and of lime pixels; the hue of the yellow blooms.

## Review 2's findings, checked

| Finding | Now | Seen |
| --- | --- | --- |
| M1, the guard's count with a mixed stamp | **Fixed** | Probe: 149.7 against 149.8. Mutation caught by the new test. One corner remains: N1 |
| S1, noise grass beats ours | **Fixed** as asked | `GrassOfNoiseScoresWorseThanOurs` passes (ours 11.72, noise 9.50). `broad-light` is in the lab. The eye still finds the grass off, for other reasons: S2 |
| S2, the timing bounds | **Partly** | Laying is bounded by its median: sound. Painting still fails when the load changes between the clay runs and the grass runs: S3 |
| S3, the felling test saved nothing | **Fixed** | Renamed, and `ATreeHalfFelledIsWholeWhenTheWorldIsOpenedAgain` saves and opens again |
| S4, no test of the owner's rule | **Fixed** | `TheGrassHoldsNoFlowerAndNoColouredSpeck`, `EverythingANaturalPlaceStrewsCanBeTakenAway`. `NotYetTaken` is now empty; `NeverTaken` is the pale lily and lily pads |
| S5, S6, the flowers | **Fixed** | One colour a kind and a patch a group. `FlowersStandInPatchesOfOneColour` holds it; my spread probe shows no lean |
| S7, the grass | **Not yet** | Round 16's lie of the land gives the broad light and dark (ours 8.9, the owner's A 8.3). The texture under it is weaker and duller than the owner's: S2 |
| S8, the spruce | **Better, not there** | The tiers are lit and there are more of them. It still reads as flat bands: S5 |
| S9, the birch | **Fixed, mostly** | Separate lumps up a white trunk, which follows the owner's B |
| N1 to N6 | **Fixed**, or answered soundly | N2 (petals as litter) is a question for the owner, which is right. N6 (`Parts.Strewn`) is now `Hash.Bits` with no string |

## Taking things away (decision 0086), checked for every new kind

- **How each is taken, and what it gives:**
  - Every kind strewn now has health. The only exceptions are the pale lily and lily pads, which no feet reach.
  - What each gives matches decision 0086's table, which was corrected in this range:
    - a bush gives 1 wood and takes three strokes of a wooden pick or one of a stone pick;
    - a boulder takes a stone pick, five strokes, for 2 to 4 stone;
    - a log gives 2 wood a piece;
    - pebbles give 1 stone;
    - mushrooms give 1 to 2 `mushroom`;
    - flowers give 1 to 2 `bloom`.
- **What comes back by a growth timer:**

  | Left behind | Grows back as | After | Same `Blocks` and `Low`? |
  | --- | --- | --- | --- |
  | Stems | Flowers of their own colour | 5 to 9 min | yes |
  | Cut grass, cut fern, cut reeds, cut fanleaf | The plant that was cut | 3 to 6 min | yes |
  | Cut bush | A bush | 8 to 14 min | yes |
  | Mushroom spawn | Mushrooms | 6 to 10 min | yes |

  - Each pair keeps `Blocks` and `Low` the same, so `GrowthRules` lets it through.
  - Pebbles, leaf clumps, logs and stumps never come back. `LitterIsPickedUpForGood` and the log test say so.
- **A log is taken whole from any piece.**
  - Tested by striking piece 0, 1 and 2 of a three-piece log and either piece of a short one.
  - A log lying end to end with it stays.
  - `TakeTheRest` stops at the next log's west piece, which counts 0 and not i.
  - The other pieces' wood falls at their own tile centres. These are open once the log is gone, so that is right.
- **Nothing traps a body or closes a way.**
  - What blocks leaves only what blocks (bush to cut bush, tree to stump), or nothing.
  - Growth never turns an open tile into one that blocks.
  - The reach tests pass over 200 worlds.
  - A pool is given up whole if the walk from the door would not reach every tile.
- **Saved and hashed.**
  - The new kinds are tiles, and their timers are the chunk's (decision 0065).
  - Struck pieces are not saved (decision 0024). `ATreeHalfFelledIsWholeWhenTheWorldIsOpenedAgain` holds that for trees.
  - `SavingTests` passes.
- **Drops land at the striker's feet** where what is left blocks: the cut bush and the stump. `ABushIsCutWithAPick…`
  checks that the wood is picked up.

## The pool (decision 0081), the rules

- **No island:**
  - A lobe's rows are each one run, and two lobes 2 to 3 apart overlap row by row, so the water has no hole.
  - Any land shut in would fail the walk from the door, and the pool would be given up.
- **Reach holds:**
  - The pool lies deeper than `Inset` (5) in its band, and is flooded after it is laid.
  - `InWorldsMadeAPoolLiesWhereItsMeadowWasLaid` and `ReachTests` pass.
- **Pads lie only away from the bank:** `Where = OffShore`. The mutation is caught.
- **Reeds stand at the bank:** `AtWater`, tested in both `NatureTests` and `PoolTests`.
- **Determinism:**
  - Every number is drawn before anything is decided: the lobes array is `LobesMost` long and the picks are drawn first.
  - Only integers are used.
  - The chunk-order probe agrees.

## Crowns thinning (decision 0082)

- **Cost of a frame:** one pass over the movers (a span) and four comparisons for each tree that may thin. The thinned
  picture is cached by `(kind, frame)`.
- **No allocation:** my probe found 0 bytes over 240 frames once each picture had been made. The first use makes the
  picture and uploads it, as any new picture does. No test holds this: N8.
- **Critters stay hidden:** the check is on `Order == PlayerOrder`, and the test covers a critter, a figure beside the
  tree and one in front of it.
- **By eye** (`tree-thinned.png`): an even chessboard over the crown, with the figure seen clearly through it. The crown
  still reads as a crown. The hard switch at the line is the owner's to judge on the film, as the decision says.

## By eye, against the owner's pictures

**The pool: the lead is right on every point.** See `pictures/ours-zoom-pool.png` and `pictures/pond-side.png`.

| Ours | The owner's B pond |
| --- | --- |
| A plus or cross of square-cornered steps | A smooth, wide oval |
| A pale teal line 1 to 2 px wide on the west, south and east banks, which reads as an outline | Grass and flowers run to the water, with no pale line |
| 4 to 5 tiles deep, against 7 to 12 across | About 9 tiles by 2.5: much shallower for its width |
| Pads as flat rounded rectangles, one a tile, in rows on the tile grid (`OneIn = 2` over the tiles off shore, with no groups) | Round notched pads of mixed sizes, in loose clusters, with pink lilies on them |
| Lilies seldom seen: two pad designs in six carry one, and on the shot only a peach bud shows | Pink lilies stand out |
| Reeds stand beside the water as blocky cattail clumps | |
| The north bank's earth cut is good | |

**The grass: the lead is right that it is dull and blotchy. The dark patches are not earth, though.**

| Measure | Ours | Owner A | Owner B |
| --- | --- | --- | --- |
| Saturation of green pixels | 0.63 | 0.76 | 0.56 (dimmer, lit at its middle) |
| Value, 10th to 90th percentile | 0.40 to 0.61 | 0.35 to 0.65 | |
| Fine variation (mean spread within a block) | 17.7 | 22.2 | 20.6 |
| Broad variation (spread of block means) | 8.9 | 8.3 | 12.3 |
| Lime and yellow-green pixels | 3.9 % | 11.2 % | 11.2 % |
| Brown pixels | 1.4 % | 2.6 % | 2.0 % |

- The fine texture is about a fifth weaker than the owner's.
- The broad light and dark is at the owner's level. With the texture under it weak, the broad patches show as blotches.
- Our dark fifth is a dark, greyed green: value 0.44, hue 109, saturation 0.60. The owner's dark is just as dark but
  rich (saturation 0.72).
- Our pixels are less brown than the owner's, so "dirt" is the greyness, not earth.
- What the owner's grass has and ours lacks is lime highlights on the clover leaves: 11 % of their pixels against 4 % of
  ours. That is what makes theirs look clean and bright.

**The smaller things:**

- **Flowers.**
  - The colours are right: our yellow's hue is a median of 47°, as A's is.
  - The clumps are right in size and come in patches.
  - They have almost no green leaf under them, where the owner's yellow and white clumps sit on a visible tuft of leaves.
    They read as dots of colour on the grass.
- **Blue spikes** are pale periwinkle capsules. The owner's are deeper blue-violet spikes of separate florets.
- **Ferns:** good.
- **Mushrooms:** good. They are smaller and paler than A's.
- **Boulders:** good. A's are mossier.
- **Logs:** good. Hollow ends, mushrooms and moss. A's carry more green on top.
- **Stump:** good.
- **Pebbles** read as pale grey dashes of 2 px, more like litter than stones. The owner's bank stones are rounded,
  shaded and in small groups.
- **Spruce:** better than at review 2, with lit tops and more tiers. It is still the weakest tree: broad flat bands with
  ragged hems, and a duller green than B's. B's has a pointed, star-like outline and drooping bough tips with deep shade
  under each one.
- **Birch:** follows B's lumps up a white trunk. Acceptable.

## Findings

### Must

None.

### Should

**S1. The pool does not look like the owner's pond.** Details are in the table above.

- Where:
  - `Content/Structures.cs:251` (pads), and the meadow's `Pool` (`Squash = 5`, with `Deepened` 1 by default);
  - `Gen/Forms/Ringed.cs:252-264` (lobes laid tile by tile);
  - `WaterLook` and `TerrainPainter.Water.cs` (the pale bank line).
- Decision 0081 admits the pool is "squarer than the owner's", but the owner named this pond as the one they like.
- Fixes:
  - Round the shore in the painter: a smooth distance to an ellipse or two (or a blur of the water mask over the
    tiles), so that the bank is a curve across tiles and not tile corners. It reads within two tiles, so
    `TerrainPainter.Reads` still holds.
  - Or shape the pool from fewer, flatter lobes: 2 to 3 rows, 8 to 12 across.
  - Drop the pale line where grass meets water, or keep only a dark wet edge. Let grass blades and the odd flower lie
    over the bank.
  - Strew pads in groups (`GroupLeast` 2, `GroupMost` 4, `Spread` 1 or 2, `GroupsApart`) and paint them round and
    notched in 2 to 3 sizes, offset inside the tile, so they do not sit on the grid.
  - Give one group in two a pink lily.
  - Put a few round bank stones in groups of 2 or 3 at the water, in place of the pebble dashes.
  - The builder's round 21 ("a round pool") is under way. Check it against this list.

**S2. The grass is duller and weaker in fine texture than the owner's, so its broad patches read as blotches.**

- Where: the numbers above; `GroundLook`, `CloverLook` and `TerrainPainter.Grass.cs`.
- Fixes:
  - raise the clover's leaf highlights to lime (the owner's 11 % share against our 4 %), and the fine contrast
    (target about 21 from 17.7);
  - raise the green's saturation (about 0.72 from 0.63), the dark tones above all;
  - keep the lie of the land: it is right as measured.
- Add to the lab what it does not see now:
  - a measure of the bright-leaf share, or of saturation;
  - and fine against broad, so that a round cannot gain on `broad-light` with blotches.

**S3. `PlaceCostTests.AMeadowsChunkIsPaintedInBounds` fails when the load changes between its runs.**

- Where: `tests/Game/PlaceCostTests.cs:43-54`.
- It failed in the full run (16.2 against 3.0) and passes alone at 3.5 to 3.7 times clay.
- It times thirty clays, then thirty grass chunks, then thirty under the sky, so each least is taken over a different
  stretch of time. A clay block in a quiet moment against a grass block in a busy one gives a false failure.
- Fix: interleave the runs (clay, grass, sky, clay, grass, sky, and so on) and take each least over the same stretch;
  or compare the least of the ratios of runs made side by side.
- The comment at line 41 still says "three times": N4.

**S4. The pool's art is not set beside the owner's pond in the lab.**

- `owner-pond-bank` and `owner-pond-pads` (`plan.md:1132-1133`, kind `owner-water`) are still under "the owner's pond and edges, shown for
  the work to come" (`Lab.Report.Owner.cs:59`).
- `EveryOwnerPartHasOursBesideIt` counts only `owner-thing` and `owner-grass` parts, so nothing asks for them.
- The pool exists now and follows that part, which is decision 0077's case for `Subjects.Beside`.
- Fix:
  - set the pool water, a pad and a reed beside those parts, scored for palette and tone at least;
  - and put the water kinds into the list that may only shrink.

**S5. The smaller art, for the next round.** These are not faults in what was built.

- Give flowers a green tuft of 2 or 3 leaf pixels under the blooms, as the owner's yellow and white clumps have.
- Make blue spikes deeper blue-violet, as florets on a spike rather than a smooth capsule.
- Paint pebbles as rounded stones, 3 or 4 px across with a lit top, in groups.
- The spruce needs drooping bough tips, a pointed top, deeper shade under each tier, and a brighter green.
  - Its parts are unmasked, so the lab does not score its form. Review 2 asked for masks; they are still missing.

### Nits

- **N1. The ring shortcut keeps a stamp that closes in its own walk-through tile.**
  - Where: `Gen/Forms/Strewing.cs:122-130`.
  - If every tile of the ring round a stamp stands, it is kept with no flood. A stamp such as
    `["111","1v1","111"]` leaves its `v` unreachable.
  - After that, every flood's `reached == standable - blocking` fails, so later blockers are refused.
    The probe: 62.5 boulders against 149.4, and 200 of 200 lays not walked whole.
  - No stamp in the game does this; `StructureRules` accepts one that does.
  - Fix: refuse in `StructureRules` a stamp in which a tile that stands is not joined to the stamp's border through
    tiles of the stamp that stand; or skip the shortcut for such a stamp.
- **N2. A "Shown by" line is in the wrong section of `docs/structure.md`.**
  - Line 248, "Shown by: `src/Game.Client/Art/ObjectArt.Crowns.cs`, `tests/Game/MeadowArtTests.cs`, decision 0078", now
    sits under the new "A part of a place with a generator of its own", after that section's own line.
  - It belongs to the tree painters' paragraph above, after line 240.
- **N3. `CLAUDE.md` misses two things.**
  - The list of objects that lie flat lacks lily pads, cut reeds and cut fanleaf.
  - The list of text-map letters lacks `&`, pool water (`Gen/Letters.cs:70`), which decision 0081 calls a fixed letter.
- **N4. Stale figures.**
  - Decision 0080's consequences say the meadow floods 0.9 times a lay and takes 0.4 to 0.7 ms at the median. After steps
    11 and 12 it is 5.8 floods and 1.1 ms alone.
  - `PlaceCostTests.cs:41` says grass "is held to three times a chunk of clay"; the bound is five (line 54).
- **N5. A comment is above the wrong field.**
  - `ArtLibrary.cs:35`: "How many pictures have been painted so far" now sits above the `thinned` dictionary, not
    `Painted`.
- **N6. A comment contradicts its test.**
  - `TakingTests.cs:362`: "a stone pick held on the east piece".
  - The test holds it on the west piece (`Before(Tiles.LogWest, …)`) and says so at line 367.
- **N7. The number 4 is written in two places.**
  - `WorldRenderer.PlayerOrder = 4` and `Scene.cs:66` (`Order = 4`).
  - Have the scene use `WorldRenderer.PlayerOrder`, or name the orders in one place, so that a change to one cannot
    stop thinning without a word.
- **N8. No test holds frames with a thinned crown at zero allocation.** My probe found 0 bytes, so this is about cover
  alone. Add a figure behind a tree to `DaylightTests`' 240-frame count, or to a test of its own.

## Coherence

- **The commits** name their step and decision.
- **`CLAUDE.md`** says version 83 and names decisions 0081, 0082, 0084 and 0087. Apart from N3, its lines on taking
  things and on flat objects are true.
- **The decisions** agree with the code:
  - 0084's "each giving two wood at its own tile";
  - 0081's shape arithmetic: a lobe of radius 3 has rows 5, 7, 7, 5; one of radius 4, 7, 9, 9, 7;
  - 0087's kinds 56 to 67.
- **0083 and 0085** are numbers the plan has kept for steps 13 and 14; the gap is intended.

## Pictures

In `/tmp/work/m17-meadow-art/r3/pictures/`:

- `meadow-half.png`: the whole sheet, at half size;
- `meadow-q1.png`: ours above the owner's A, at 1:1;
- `ours-zoom-a.png` beside `owner-zoom-a.png`: the grass, flowers, birch and broad tree;
- `ours-zoom-pool.png` and `pond-side.png`: the pool;
- `owner-band0.png` to `owner-band4.png`: `owner.png`, part by part;
- `tree-thinned.png`.

The logs of the runs are beside this file: `check-full.log`, `cost-alone-1.log`, `probes-*.log` and `mut-1.log`.
