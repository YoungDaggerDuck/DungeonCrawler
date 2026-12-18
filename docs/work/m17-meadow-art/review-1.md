# m17-meadow-art: review 1 (steps 0 to 3 at 1b89167, and the look at art round 11, ec6c92a)

Reviewer: a fresh agent. I changed no file in the branch. Every probe and mutation was reverted, and `git status` is
clean. The worktree is now detached at ec6c92a, as asked.

## Counts

| | Count |
| --- | --- |
| **Must** | 1 |
| **Should** | 10 |
| **Nit** | 9 |

The gravest finding is **S1**. The lab's `owner` score cannot see form. A crown lit from the lower right scores
**better** than the pinned crown: owner 0.85 against the pinned 0.84. A crown of random tones scores nearly the same.
Per-pixel noise as grass scores 1.00 on `texture-scale`.

## What was run

All of this was at 1b89167 unless the line says otherwise.

- **The full check**, `tools/check.sh`: 624 passed, 0 failed, in 219 s
  (`/tmp/work/m17-meadow-art/r1/check-full.log`).
- **The art lab**, `tools/artlab.sh`:
  - terrain 0.98, creatures 0.98, cohesive 1.00, owner 0.84, all equal to their pins;
  - every rule kept: no-ink-outline 0 % for tree-leaf-1 to 6, hard-edges, no-pure-black, no-mirrored-halves, and
    no-repeat (floor-grass 0 %, grass-a/b/c 1.2/1.4/0.6 %).
- **The reference files:**
  - `python3 -I tools/artlab/prepare_references.py --check` exits 0, so every part and mask matches `parts.json`;
  - `cut.json` equals the SHA-256 of `parts.json` (CR stripped);
  - the SHA-256 of 26 and 27 equal `references.json` and the copies in `owner-art/`;
  - `study/light-and-foliage.webp` equals `cohesive/04` byte for byte (216b7a0c…).
- **The base commit, 182e0b2,** exported with `git archive` (the repository's metadata was not touched), built, and the
  test `OtherGroundsAreAsTheyWere` run against its painter:
  - it gives `0x18ed10198a0b0fb4`, which is the pinned value, so the hash really is from before the step;
  - the base's grass cost and seams were measured there too.
- **Probes, in a throwaway file, now deleted:**
  - depth: a figure behind, beside and in front of a broad tree;
  - a crown in front of a wall row, and a wall just south of a trunk;
  - painting cost for a chunk of each ground, and for the tree;
  - a petalfall seam;
  - grass round a pit and a pond.
- **Mutations**, each reverted; the results are in the table below.
- **At ec6c92a:**
  - the art lab: owner 0.87, equal to its pin; rules kept;
  - `tools/check.sh MeadowArtTests ArtLabTests ArtTests TerrainTests ACrownSways ATreeAtTheScreensEdge ATreeHides DaylightTests`:
    60 passed;
  - the full suite was **not** rerun at ec6c92a.

### Mutations

| Mutation | What should fail | Result |
| --- | --- | --- |
| T1: the crown's up/left edge set to tone 1 (a dark ring) | `ACrownIsLitAlongItsTop` | fails (also `ACrownIsMostlyShade`) |
| T3: every design returns a seed's lumps exactly (only the salt differs) | `NoTwoDesignsAreAlike` | **passes**: S2 |
| T4: `Fringe = false` | `GrassEndsInBlades` | fails |
| T5: clover `Thick = 0` (an even carpet) | `CloverGrowsInDrifts` | fails |
| T6: loam gains `Blotches = 40` | `OtherGroundsAreAsTheyWere` | fails |
| T7: a patch of earth reaching about 3 tiles (`EarthCell` 96, `EarthReach` 44, radius +20 px) | `TerrainTests` reads and pieces | **passes**: S5 |
| T8: a patch decided by the pixel's own tile, not its middle's | `GrassAndGrassUnderTheSkyRunIntoEachOther` | fails (330 of 368 cut) |
| `SideMargin = 1` | `ATreeAtTheScreensEdgeDoesNotPop` | fails |
| `SkyGrassBare = GrassBare` | `EarthShowsThroughAtTheEdge` | fails (sky 3.40 %) |
| The crown lit from the lower right (both `lit` and `stands` negated) | `ACrownIsLitAlongItsTop` | fails (14 %). **The lab passes and scores higher**: S1 |
| The lab's refusal removed (`Lab.cs`) | `NoMatchAgainstAStudyReference` | fails |
| A line taken out of `Subjects.Beside` | `EveryOwnerPartHasOursBesideIt` | fails |
| A crown of random tones; grass of per-pixel noise (lab only) | the owner score | 0.78, almost all of the drop from grass `tone-spread`. The tree's four scored matches barely move, and `texture-scale` stays 1.00: S1 |

## Fidelity, by eye

The lead's notes on 1b89167 are confirmed, with numbers. The rest of this section is what else I see, and my view of
round 11.

### At 1b89167

Pictures are in `pictures/at-1b89167/`: `tree-a-side.png`, `tree-c-side.png`, `trunks.png`, `grass-side.png`,
`glade-fringe.png` and `earth-zoom.png`.

**Muted, olive and dull lights: confirmed and refined.** Measured on the crown pixels under the mean day:

| | Ours | The owner's tree c (picture B) | The owner's trees a and b (picture A) |
| --- | --- | --- | --- |
| Median saturation | 0.57 | 0.60 | 0.77 |
| Median hue | 112° (bluer) | 86° | 103° |
| 90th-centile brightness | 0.63 | 0.76 | 0.73 to 0.75 |
| `light-side` | 1.22 to 1.26 | 1.51 | 1.34 to 1.39 |

- The crown is not too yellow. It is too blue and grey in its bulk, and its lights are too few.
- Tones 5 and 6 are 9.5 % of the crown. The plan measured the owner's two lightest at about 20 %.
- The 3 × 3 square glint cells (`ObjectArt.Crowns.cs:133`) read as square noise, not lit leaves.

**The crown is jagged and spiky: confirmed.**
- The eight-leaf rosette points stick out all round the silhouette.
- The owner's silhouette is a smooth dome with fine scallops.

**The trunk is too thin: refined.**
- It is not narrower: 10 px against the owner's 9 to 10 at mid-height.
- It reads thin and post-like for these reasons:
  - it is parallel-sided, with no taper;
  - its flare is short;
  - its fork is hidden: a V notch, where the owner shows two thick boughs under the crown;
  - its lit strip, `Bark[4]` `#cea46c`, is pale and pinkish;
  - its roots are 1-px lines splayed sideways, like spider legs, where the owner's are tapering wedges;
  - the blades across the foot (`PaintFootGrass`, `Meadow[4]` and `[5]`) make a bright stripe where the owner's foot
    is in shade.

**The grass is yellow-flecked and noisy: confirmed.**
- 5.4 % of our grass pixels are lit yellow-green (hue under 80°, value over 0.55). The owner's parts have 1.0 to 1.9 %.
- The cause: the clover's leaflets are `Over = 2`, and the sunny leaflet is 3 tones over the body, which is
  `Meadow[6]` and `[7]`, hue 64° to 76° under the day.
- Leaves of 5 × 4 read as yellow squares, not trefoils. There is no dark between the leaves, as A's clover has.
- `texture-scale` is 0.9 to 1.1 px against B's 3.5 and C's 2.4: our grass is about three times finer.
- The single pale-blue flecks (`Spire[3]`) read as noise.

**What else is off:**
- **The shadow** is a two-tone grey oval centred on the trunk, which reads as a mat.
- **The patches of bare earth** read as mud mounds or droppings on lit grass (`earth-zoom.png`). On a place's dim
  fringe they read as dark holes, almost pits (`glade-fringe.png`; the same in the meadow, the grove and the skywell
  in `places.png`). See S3.

### At ec6c92a, art round 11

Pictures are in `pictures/at-ec6c92a/`: `ec6-tree-a-side.png`, `ec6-tree-c-side.png`, `ec6-grass-side.png`,
`ec6-meadow-top.png`, `ec6-glade-fringe.png` and `trees.png`.

Round 11 is a big step toward picture A.

**Colour.**
- It now matches A: against A's trees `palette-away` is 9.7 and 12.3, inside the target or at its edge.
- It is further from B: tree-broad-c `palette-away` 21.4, `tone-spread` 0.30; grass-b `palette-away` 18.
- The screen's `lit-brightness` is now 100, which scores 1.00.
- Which picture's colour to follow is rightly put to the owner.

**The crown.**
- Better:
  - the lumps are rounder, with a cap of light each;
  - the silhouette is smoother;
  - `light-side` is 1.32 to 1.36, against the owner's 1.34 to 1.39;
  - the shade is a deep green.
- **It overshot into smooth puffs.** Each lump is three flat bands (cap, body, shade), so the crown reads as broccoli
  or a cloud.
- The owner's lumps are leafy:
  - the cap is broken into several pale leaf shapes with serrated tips;
  - there are dark creases inside each lump;
  - there is a darker contour round each lump.
- Every lump is lit alike, which makes an egg-carton repetition. There is no crown-wide light: the owner's tree c
  glows yellow at its top and sinks to blue-green in its lower tiers.
- How to fix it:
  - break each cap into 2 or 3 leaf-shaped highlights, with a 1 to 2 px serrated cap edge and one crease;
  - make the top lumps a tone brighter and the lowest a tone darker;
  - keep the round outline.

**The trunk.**
- Much better: stout (12), flaring to twice that, with three boughs.
- The crown sits low, so only about 6 px of the boughs show. Raise the crown's underside over the fork by 4 to 6 px, as
  in B's tree c.
- The roots are still thin dark lines splayed sideways. Make them thick tapering wedges, 2 to 3 px high.
- The bark is vertical stripes on a straight trapezoid.

**The shade** is a deep green oval, 62 × 22: better. It is still centred on the foot. Under light from the upper left
it should sit under the crown's lower right. Step 13 replaces it anyway.

**Variety.** All six designs are one silhouette: the overlap of any two (IoU, aligned at the foot) is 0.83 to 0.90.
See S2.

**The grass.**
- Better:
  - a rich green, at last near A;
  - the clover reads as clover (S10 gives the faults);
  - flecks are fewer;
  - `lit-colour` and `lit-brightness` are in target.

## Findings

### Must

**M1. False numbers in the art log for round 10.**
- Where: `docs/art/log.md:20-23` at 1b89167; lines 82 to 84 at ec6c92a. Round 11's table at line 29 repeats one of
  them.
- What the log says against what round 10 pinned:

  | Reading | The log | The pinned run |
  | --- | --- | --- |
  | `light-side`, tree a | 1.33, "against theirs 1.34" | 1.23 |
  | `shape-overlap`, trees a, b, c | 0.83, 0.80, 0.82 | 0.79, 0.79, 0.75 |
  | `tone-spread` against B's tree | 0.03 | 0.13 (`scores.json` 0.941 means a value of 0.13) |

- They look like readings from an earlier pass, before passes 4 and 5. Round 11's table repeats 1.33 as round 10's
  value.
- The log is what the lead and the owner read to judge closeness, and these numbers overstate it.
- **Fix:** take round 10's numbers again from a run of 1b89167; `pictures/at-1b89167/report.md` holds them.
- Closed already at ec6c92a: the stale header of `ObjectArt.Crowns.cs` at 1b89167 (lines 1 to 8: "laid in rows",
  "underside cut in leaf points").

### Should

**S1. The lab's scores do not see form, and a worse painting can score better.**
- Where:
  - `tools/ArtLab/Matches.cs:59`: `light-side` is shown only;
  - `tools/ArtLab/Measures.cs:60` with `Lab.TargetFrom` (`Lab.cs:106`);
  - decision 0077 line 58, and `docs/art/process.md:107`.
- Three probes:
  - **The crown lit from the lower right**, against the house rule. Owner 0.85 against the pinned 0.84
    (tree-broad-c `palette-away` 0.96 to 0.99). The lab passes and would invite a pin. Only `MeadowArtTests` catches
    it. `light-side` sees it at once (1.26 down to 0.95) but is not scored.
  - **A crown of random tones.** The four scored matches for tree c average 0.94, against 0.955 for the painted crown.
    They cannot tell lumps of leaf from noise.
  - **`texture-scale`'s target is 0.41 to 4.05.** That is the span of A, B and C (0.92, 3.54, 2.36) with margins.
    Per-pixel noise (0.50) scores 1.00. So does ours (0.9 to 1.1 at 1b89167, 0.95 to 1.33 at ec6c92a), though it is
    about three times finer than B's.
- Decision 0077 and `process.md` say that `texture-scale` "tells clover from noise". The measure does; the score
  does not.
- **Fix:**
  - score `light-side` as a match: 1 within 10 % of theirs, 0 at 40 %;
  - make `texture-scale` a match against its own part, |ours − theirs| / theirs, or take its target from B and C only;
  - add a crown match: `texture-scale` inside the mask, ours against theirs;
  - correct the two sentences.

**S2. The six broad-tree designs are one silhouette, and the test cannot see it.**
- Where: `ObjectArt.BroadLumps` (`Crowns.cs:52-73`) and `MeadowArtTests.NoTwoDesignsAreAlike` (`:335`).
- Pairwise IoU is 0.81 to 0.89 at 1b89167 and 0.83 to 0.90 at ec6c92a. Every width is 66 to 72 and every height 70 to
  76.
- Designs 4 and 5 are seeds 0 and 1 jittered by 2 px. Designs 2 and 3 are those seeds laid the other way round.
- The owner asked for "this tree variation", and their three broad trees are a dome (a), a wide crown (b) and a
  tiered crown (c).
- Mutation T3 gives all designs identical lumps and still passes the test, because only the leaf hashes differ.
- **Fix:**
  - give each design its own proportions: crown width 60 to 74, crown depth, trunk showing 14 to 24 px, lean;
  - grow one design tiered like c and one domed like a;
  - test that any two designs, aligned at the foot, overlap under 0.8 IoU, or that their widths and heights spread at
    least 6 px.

**S3. Bare earth reads as mounds on lit grass and as holes on the fringe.**
- Where: `TerrainLooks.GrassBare` 640 (`TerrainLooks.cs:103`) and `Palette.Earth`.
- Pictures: `earth-zoom.png`, `glade-fringe.png` and `ec6-glade-fringe.png`.
- Earth's tones are darker than the grass. Under the fringe's falling light they become dark grey blobs that read as
  pits.
- The owner's pictures have no bare earth on open grass. Picture B shows it only at the birches' feet and round the
  stump.
- **Fix:**
  - make the earth a lighter, warmer, pinkish brown (the study's), lighter than the grass body;
  - put far fewer patches on the fringe, or none but near trees and stumps, once step 4's rules exist;
  - break each patch with a tuft or two.

**S4. Grass costs twice the plan's bound already.**
- Where: `TerrainPainter.Grass.cs:106-147` and `:196-246`.
- The least of 30 paintings of a 16 × 16 chunk:

  | Ground | Time |
  | --- | --- |
  | Grass at 1b89167 | 13.3 ms |
  | Grass at ec6c92a | 14.5 ms |
  | Loam or clay | 2.1 to 2.4 ms |
  | Grass at base | 3.1 to 4.1 ms |

- That is about 6 times loam and about 4 times the old grass. Plan §8 bounds it at 3 times clay.
- Earth alone is about half of the excess. For every candidate cell, `Earth` takes a `Math.Sqrt` and a lattice before
  it asks whether a patch is there at all (`if ((h & 1023) >= bare) continue;` comes after them).
- **Fix:**
  - in `Earth`, test the patch's presence first: the hash bits, then the tile under the middle;
  - read the clover's drift once a cell, not once a pixel;
  - bring step 17's `PlaceCostTests.AMeadowsChunkIsPaintedInBounds` forward, so that later rounds hold it.

**S5. The rule that a terrain pixel reads at most two tiles is unguarded for bare earth.**
- Mutation T7 lets a patch reach about 3 tiles from its middle. `TerrainTests` and `MeadowArtTests` all pass.
- The cause: the scattered map seldom puts a patch's middle where a random change lands, and `Around` does not bound
  its reads.
- Today the code keeps the rule: a patch reaches at most 23 px, which is under 32, so the middle lies within 2 tiles.
  Nothing would say so if a round of art widened it.
- **Fix:** a direct test. For every earth pixel of a 64 × 64-tile field of grass and grass under the sky, its patch's
  middle tile is within `Reads` of the pixel's tile (`CloverOverEarthAt` already finds the middle). Also check that the
  radius formula's most is at most `EarthReach` and that `EarthReach` is at most `Reads · TS`.

**S6. A petalfall patch inside grass gets an edge of blades.**
- Where: `TerrainPainter.Ground.cs:212`.
- Picture: `seams-before-after.png`, base left, now right.
- `sky-petalfall` (rank 8) and `sky-grass` (rank 7) both have `Fringe`. So petalfall's edge inside the grove is now
  toothed, with a dotted dark line of blade shade along its right and bottom.
- Petalfall's material is its own, so its clover and blotch salts differ and a drift jumps at the tile line.
- The seam was there before as a faint rim all round. It is now darker on two sides.
- **Fix:**
  - no teeth, tip or blade shade where both grounds have `Fringe`;
  - make petalfall's material grass's, like `SkyOf`, so the textures run on across the line.

**S7. A broad tree wholly hides the player for three tiles north of its trunk, and step 7 is "cuttable".**
- Depth itself is correct: behind is hidden, in front is drawn over, a crown stands over a wall behind it, and a wall
  in front hides the roots. Pictures: `leaf-tree-depth.png`, `leaf-tree-walls.png`, `depth-panels.png`.
- But a figure 1.5 tiles north is 222 of 222 pixels hidden, and one 2.5 tiles north is 213 of 222.
- With 12 to 30 broad trees to a meadow (plan, step 6), step 7, the crown that thins when you are behind it, should not
  be cut (`plan.md:1358`).
- **Fix:** mark step 7 as not cuttable. This is the lead's call.

**S8. A kind's target can be pulled by a part that is not the owner's.**
- Where: `ArtLabTests.NoMatchAgainstAStudyReference` (`:179`).
- Only `Against` is guarded. `texture-scale` and the `owner-scene` measures take their targets from every part of
  their kind.
- A study part given the kind `owner-grass` or `owner-scene` would silently become a target for ours. Step 13 is to
  add study parts.
- **Fix:** test, and have `Lab.Run` refuse, any part whose kind begins with `owner-` unless its picture may be
  followed closely.

**S9. Round 11's crown lost its leaves.** See the round 11 notes above:
- break each cap into 2 or 3 leaf-shaped highlights;
- serrate the cap edges and add one crease each;
- light the crown as a whole: top lumps brighter, lower lumps darker;
- raise the crown over the fork;
- make the roots wedges.

**S10. Round 11's clover is stamped, and the grass between the drifts is flat.**
- Where: `TerrainPainter.Grass.cs`, and the `Grass(…)` look at `TerrainLooks.cs:105-116`.
- Picture: `ec6-grass-side.png`.
- Each clump is one flat light tone, the same few shapes in visible rows. There is no shading inside a leaf and little
  dark between the clumps.
- Between drifts, grain 28 and blades 22 leave an almost flat green that reads as felt.
- A's clover has, for comparison:
  - a lit upper-left leaflet and darker lower leaflets;
  - dark gaps, in a dense carpet;
  - grass between the drifts that is still textured.
- **Fix:**
  - give each leaf two tones: lit upper left, a tone down lower right;
  - make the gap shade stronger;
  - jitter clumps up to half a cell both ways and vary their size and shape (4 to 7 px);
  - give back some blades and grain between the drifts.

### Nits

- **N1.** `SideMargin` is 3 where 2 is enough.
  - With a 76-px picture anchored at the tile's middle, a trunk 3 tiles off can never reach the view: (k+1)·16 − 8 > 38
    needs only k = 2.
  - The third tile costs two columns of gathering and of the light field (45 against 43).
  - Keep 3 if you like, but say why in 0078. The test's bound, `SideMargin·TS ≥ BroadWidth/2`, is not the real
    condition.
- **N2.** `docs/structure.md:232` says "Everything is whole numbers, square roots and slopes". But `PaintCrown` and
  `PaintTrunk` are double arithmetic. That is deterministic enough, but the sentence is false.
- **N3.** Decision 0078 line 43 quotes "(the owner's: 45 % and 20 %)" for the three lightest tones. The plan's 20 % was
  the two lightest.
- **N4.** `CLAUDE.md` says a design is "grown from a design number (`BroadLumps`), never written out". Two seeds are
  written out, as the header now says.
- **N5.** `Thickness` reads a 16-px lattice aligned to tiles (`TerrainPainter.Grass.cs:190`, `Lattice(…, 4)`), and the
  flecks are gated on a 32-px lattice (`:240`). That goes against `CLAUDE.md`'s "a lattice for a texture must not
  divide a tile". `no-repeat` passes. Read them at 13/16, or word the rule for texture only.
- **N6.** Grass decals (tufts) are drawn over earth pixels, because earth sets `what` to grass's material
  (`TerrainPainter.Ground.cs:238` and `:317`, details at `:453`). That may be intended; if so, say so.
- **N7.** `BroadLumps`' jitter `(h & 7) % 5 - 2` is biased towards −2 to 0 (`Crowns.cs:67`).
- **N8.** Two tests are weaker than they look:
  - the "away" half of `ACrownIsLitAlongItsTop` is true by construction: the painter sets tone 0 or 1 exactly where
    the test looks, so it is always 100 %;
  - `ArtTests.AGroundAndItsSkyKindAreOneMaterial` excuses any differing pixel of `Tones[^1]` or `Edge`, which are
    common grass tones, not only earth.
- **N9.** `CloverOverEarthAt` takes the nearest patch, while `Earth` takes the first in its loop. Where two patches
  overlap, the test may check the wrong patch's clover.

## What holds

- **Decision 0077 is enforced.**
  - `Lab.Run` refuses an `Against` naming a part of a picture without `mayBeFollowedClosely`, and the test proves the
    refusal.
  - Only `owner/26` and `owner/27` carry the flag, with their SHA-256 in `references.json`.
  - The parts and masks are reproducible, and `cut.json` matches.
  - The study is 04, measured only.
- **No other ground moved.**
  - `OtherGroundsAreAsTheyWere` is pinned from the base, as verified.
  - The grass's new fields are off for every other look.
  - The turfrock's glint change is the one deliberate exception, and it is recorded.
- **Grass:**
  - drifts (0 to 41 % by block);
  - whole patches of earth, uncut at the grass and sky-grass line;
  - a blade edge with no holes (98 steps in 200 px, longest level run 4);
  - no repeat;
  - each test was mutated and seen to fail, apart from S5.
- **The tree:**
  - 76 × 80, a crown 66 to 72 across;
  - never mirrored; hard edges; no near-black (the darkest `Canopy` is luminance 55, `Bark` 53, `Earth` 58);
  - lit along its top;
  - correct depth;
  - no pop-in at either side.
- **The rules:**
  - no shaders;
  - `Game.Sim`, the engines and the goldens untouched; generation still version 63;
  - `InterfaceCostTests` green.
- **Painting a tree once** takes 20 to 30 ms and 1.7 MB for all 18 pictures.
- **Coherence:**
  - the three step commits are named truly;
  - `CLAUDE.md`, the roadmap, `CHANGELOG.md`, `structure.md`, the README and `process.md` match the code, but for
    N2, N4 and S1's two sentences.

## Pictures

Everything is under `/tmp/work/m17-meadow-art/r1/pictures/`.

- `owner-trees-x4.png`: the owner's three broad trees at 4×.
- **`at-1b89167/`:**
  - the lab's `owner.png`, `meadow.png`, `places.png` and `report.md`;
  - `grass.png` and `trees.png`;
  - `tree-a-side.png`, `tree-c-side.png`, `trunks.png` and `grass-side.png`: the owner's beside ours;
  - `earth-zoom.png` and `glade-fringe.png`: S3;
  - `seams-before-after.png` and `seams.png`: S6;
  - `leaf-tree-depth.png`, `depth-panels.png` and `leaf-tree-walls.png`: S7 and depth;
  - `pit-pond.png`.
- **`at-ec6c92a/`:**
  - the lab's `owner.png`, `meadow.png`, `places.png` and `report.md`;
  - `grass.png` and `trees.png`;
  - `ec6-tree-a-side.png`, `ec6-tree-c-side.png`, `ec6-grass-side.png`, `ec6-meadow-top.png` and
    `ec6-glade-fringe.png`.
