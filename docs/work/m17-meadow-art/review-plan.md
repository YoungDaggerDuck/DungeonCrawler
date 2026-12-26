# m17-meadow-art: review of the plan

Plan `docs/work/m17-meadow-art/plan.md` at 880d5f2. The brief is read at 6c1daf9, which adds the owner's third picture
(`study/light-and-foliage.webp`). The plan was written before that picture, so findings M3, M4, S2 to S7, N11 and N12
are about it.

The pictures were read at full size. My crops and scripts are in `/tmp/work/m17-meadow-art/review/` (`crops/`,
`seg.py`, `bias.py`, `golden.py`, `study*.py`). I made no change to the repository.

## Counts

| | |
| --- | --- |
| **Must** | 4 |
| **Should** | 19 |
| **Nit** | 12 |

The plan can be revised in place. Every finding is a change of numbers, a field, a section, a step or a test. None
changes how the plan is built.

## The planner's proposed changes to the brief

| Proposal | Verdict |
| --- | --- |
| Animals at three quarters | **Accept as the default for the owner to judge**, with S15. |
| The lab matches colour, size and outline only | **Accept for colour and size.** "Outline" as specified does not work (S16). |
| Grass and the leaf tree leave references 02, 05 and 09 | **Accept.** The owner's own pictures rule, and decision 0077 says so plainly. |
| Crowns that thin when the player is behind | **Accept, cuttable**, as planned. It is the only answer inside the rules: pictures made beforehand, no shader, hard pixels. |
| Versions 80 to 99 | **Accept.** It does not overlap m16's 60 to 79 while PR 19 is open. |
| Purse from 12 to 16 | **Accept.** 11 for a meadow and 5 for a grove fit exactly. A pond as well is starved by 3, which is what a purse is for. |
| Every ringed place moves once, at version 80 | **Accept.** I checked `Plan.Sites.cs` and `Plot.cs`: a place's position is drawn from the same generator straight after its letters. From 80, with a single `nature` draw, a place never moves again for a strewing change. `PlaceTests.EveryPlaceStandsWhereItsRulesSay` re-measures the glade's share (60 % or more) at step 4. |

---

## Must

### M1. §4 and §1.2: the pool is a round lake, not the second picture's pond

**What is wrong.**
- §4 builds the pool from one or two lobes of radius 2 to 3 with the place's own disc rule. A radius 2 is 5 by 5, a
  radius 3 is 7 by 7, and two lobes 2 apart are 7 to 9 by 5 to 7.
- §4 itself says "5 to 8 across and 4 to 6 down", which that rule cannot give: it gives 5 or 7 down.
- §1.2 reads the owner's pond as "about 7 tiles by 3".
- Measured from the water pixels of `meadow-colour.png`, the dense water is x 748 to 1027 and y 143 to 218. That is
  279 by 75 picture pixels, or about 9 by 2.5 tiles, 3 by 3.5 with its bank. It is a wide, shallow oval, three times
  as wide as it is deep.

**Why it matters.**
- The pond is the one element the owner singled out ("I like the pond from the second more … the simple not long
  pond").
- A disc 7 tiles deep fills two fifths of a screen's height. The owner's pond takes about a sixth.

**Change.**
- Give `RingPool` a whole-number squash: a tile is in a lobe if (2dx)² + (2·Squash·dy)² < (2r + 1)², with `Squash`
  2 and `Lies` across.
- Lobes 1 to 2, radius 3 to 4, step 2 to 3, `Strays` 0 across. That gives about 7 to 11 across and 3 to 5 down.
- After the spur trim, check that the ends of a 3-deep pool are not cut square. The ends of a radius-3 middle row are
  spurs: widen the lobes a step if they are.
- Fix §4's numbers.
- `PoolTests`: a pool is 6 to 11 across and 3 to 5 down, and at least twice as wide as it is deep.
- Pads (`OffShore`) then fit only in the middle row of a 3-deep pool, as in the second picture's single group. Say so.
- The glade's pool becomes one lobe of radius 3 with squash 2, which is 5 to 7 by 3.

### M2. §3.3 and §3.4: lines with `OneIn` and a `Most` all land in the north of the place, and narrow count lines fall short

**What is wrong (1): `OneIn` with a `Most`.**
- `Ringed.Lay` rolls a `OneIn` line tile by tile in reading order, and stops taking at `Most`
  (`put.Count >= strewn.Most`).
- In §3.4 the expected count is far over the `Most` on line 11 (bushes: about 35 expected, 12 kept), line 12
  (fringe bushes: about 40, 10), line 13 (ferns: about 50, 14), line 15 (mushrooms: about 39, 12) and line 17 (tufts:
  about 22, 8).
- So every one is taken from the first rows.
- I simulated lines 11 and 12 on the meadow's shape (`bias.py`, 200 lays):

  | Line | In the northern half | Where the last one lands |
  | --- | --- | --- |
  | 11 | 99 % | 26 % of the way down |
  | 12 | 100 % | 16 % of the way down |

- So the south rim of every meadow has no bushes, and mushrooms and ferns grow only by its northern trees.

**What is wrong (2): count lines with narrow conditions.**
- A count line gives each thing 8 tries over the whole band, and only a fraction of the band passes the new conditions:
  - line 2: exactly 3 from a spruce, about 15 % of the band;
  - line 5: depth 8 or more, about 20 %;
  - line 7: a free stamp of three tiles.
- So wishes fail silently, and step 11's "counts within the spans of §3.4" will not hold.

**Why it matters.** This is the owner's "rules for what makes sense next to each other". It would read as a
generation fault, not as nature. No planned test sees it.

**Change.** In §3.3, a line is strewn over its **eligible tiles**:
- **The eligible list.** Its band's tiles that pass the conditions that do not change while the line is laid: band,
  `From` and `To`, the `Near` and `Off` maps (made once a line, as planned), and `Where`. Build it once a line.
- **With `OneIn`.** Roll over that list in an order shuffled by the line's own generator, every tile rolled, used or
  not. The draws then stay one a tile.
- **With a count.** Draw the `Tries` among the eligible list, not the band. `Free` still checks `Apart`, what is taken
  and the guard.
- **Test.** For every `OneIn` line with a `Most`, over 200 lays, the mean row of what it laid is within a tenth of the
  place's height of the mean row of its eligible tiles. It fails in reading order.
- **Test.** Every count line reaches its `Least` in 95 % of lays where it has at least `Least × 4` eligible tiles.
- The cost is one list a line, inside §8's bound.

### M3. The plan has no strategy for the owner's third picture, light and foliage (brief, "Added")

**What is wrong.** The owner asked: "Also for lighting and foliage design really learn from and lean into this look!
I want you to include that in the strategy." The plan has no section, step, decision or lab part for it. Its light
work is the fringe kept and a neutral-shade row on a sheet (§6).

**What the picture shows, measured** (`study*.py`):
- **Dark.** 71 % of the screen is near black (luminance under 38), and 86 % is under 64. The lit ground has a median
  of 63, its 90th centile is 113 and its 99th 139.
- **Lit pools.** A lit pool is about 3 to 6 tiles across, at the picture's own scale of 1.67 screen pixels to an art
  pixel.
- **Hue by brightness.** The ground's hue stays at 90 to 97 at every brightness band. Teal or blue pixels are only 3 to
  5 % of every band.
- **Darker foliage.** It turns only 10 to 20° cooler, to a hue of 102 to 112, and gets *more* saturated (65 to 90 %).
  The lights are less saturated (about 50 %).
- So its shadow is deep, saturated green. It is not blue.
- **Earth.** Warm earth and orange are 3.3 % of the lit pixels.
- **What can be seen.**
  - Shafts are soft columns of light at the top.
  - Single-pixel motes float in the light.
  - Glowing orange mushrooms pool warm light on the ground.
  - The ground cover is big four-leaf clumps about 12 to 15 art pixels across, with ferns, short round conifers,
    pebbles and pinkish earth showing through.

**Change.**
- Add **§2.10 "Light and foliage, from the study"**, with S1 to S7 below as its content. Its foliage parts belong in
  the steps that already exist:
  - the crown edge goes in step 3;
  - the ground cover and bare earth go in steps 2 and 8;
  - the short round conifer goes in step 5.
- Add **step 11b, "The meadow's light"** (after the trees are strewn, since dappled shade needs them; cuttable as a
  whole). It holds:
  - pools and dappled shade (S2);
  - the shade's hue (S3);
  - warm glow at the edge (S4);
  - motes (S5);
  - the lab's study parts (S7).
- Add **decision 0085**: light from the study (pools, shafts, motes, the shade's hue, warm glow), within the rules.
- Add the study to §10: a sheet of ours beside it, and one question.
- The brief also says the meadow screen is judged beside the study as well as beside the owner's drafts. Do that in
  `meadow.png` (S7).

### M4. §7: the study picture must never be matched, only measured

**What is wrong.**
- §7.3 adds *matches* (`palette-away`, `palette-missed`, `shape-overlap`), which pull our art towards a given part.
- The study picture joins the references, and the plan has nothing to stop a builder from setting a subject `Against`
  one of its parts (its clover, its conifer, its mushroom) in order to "lean into" it.
- The study is a screenshot of another game. The rule not to be bent says nothing is copied or traced from other
  people's work.

**Why it matters.** A match against another game's sprite is a machine for tracing it.

**Change.**
- In `references.json`, only pictures with `"mayBeFollowedClosely": true` (the owner's two) may be named by
  `Subject.Against`. The study and every other reference keep the per-picture measures only.
- Test `ArtLabTests.NoMatchAgainstAStudyReference`: it fails if any subject's `Against` names a part of a picture
  without that flag.
- Decision 0077 says so in one sentence, and so does the `README.md` paragraph.

---

## Should

### S1. §2.4: the crown painter puts a dark ring all round the crown; the owner's colour picture and the study light its top edges

**What is wrong.**
- The plan's rule says: "the edge of the whole crown: tone 0 where its lower or right neighbour is empty, else tone
  1". So the upper-left edge, the lit side, is dark too.
- The planner's own mock-up (`mock/tree_side.png`) shows the result: a dark ring like an outline.
- The second picture's crowns have bright yellow-green top edges with no dark rim (`crops/b_tree_right.png`).
- The study's brief: "where light reaches it, its top edges catch the light".

**Why it matters.**
- It is the most visible thing in the milestone.
- It works against light from the upper left (guide §6).
- It looks like the first picture's ink outline, which the plan rightly does not copy.

**Change.**
- Crown edge pixels facing up or left keep their lump's lit tone, or one step up where that is 3 or more (a rim
  light). Only those facing down or right take tones 0 and 1.
- The same rule goes for the bush, the fern's tips and the top edge of each spruce tier (`Needle[5]` along it).
- Test `ACrownIsLitAlongItsTop`: of the edge pixels facing the upper left, 60 % or more are tone 3 and up; of those
  facing the lower right, 80 % or more are tone 0 or 1.

### S2. Study, light: no pools of light and no dappled shade

**What is wrong.**
- The meadow's light is the day by depth, times a cloud shadow that is 9 tiles across and takes 14 % at most
  (`Daylight.Drift`).
- The only shafts are `ArtLibrary.Ray`s at the north rim: one rim tile in three, 2.5 to 3.5 tiles long, at a peak
  alpha of 36.
- A tree's shadow is a plain oval (§2.9).
- The study's pools and soft shafts are missing.

**Change. All of it is painted, with no shader.**
- **Dappled shade under every tree.** Pass 2 draws the tree's shade as a picture the size of the crown's footprint:
  60 × 26 for a broad tree, to its lower right.
  - Its holes are sun flecks, placed by a hash of the design, that move with the sway frame.
  - It is a soft thing on the ground, which is allowed there.
  - Sun flecks inside the shade are added warm in pass 7 at a low alpha.
- **Rays at the meadow's rim.**
  - Longer and wider: 3 to 5 tiles.
  - One rim tile in two.
  - Each lands in a warm pool, a soft oval of 2 to 3 tiles added in pass 7.
- **Cloud shade** that reads as pools passing: `Drift` from 0.14 to about 0.22, `DriftTiles` from 9 to about 6.
  Say that the grove and the skywell change with it.
- **Test.** On a meadow's middle screen, lit, the ground's 90th over 10th centile of brightness lies within the span
  the first picture's middle and the study's lit ground show (measure both at step 1). Count the new quads in
  `AMeadowsScreenDrawsABoundedNumberOfThings`.

### S3. Study and §6: the shadow at the edge is deep green, not blue, in two of the three pictures

**What is wrong.**
- §6 keeps `Daylight.Shade` (78, 98, 140), a strong blue: against `Sun` it multiplies by (0.31, 0.40, 0.62). It offers
  only a *neutral* row for the owner.
- The first picture stays green to the last, as §1.2 itself measured.
- The study's shade, measured, keeps its hue (90 to 112) and grows more saturated. Its dark over lit is about (0.44,
  0.42, 0.36): slightly warm, never blue.

**Why it matters.** The owner's words "lean into this look" now apply to the fall-off into the dark, which is in the
brief's scope ("daylight, rays, the fringe into the dark").

**Change.**
- Build a **deep green shade** as the new default for the rim and the fringe, about (84, 104, 75), which is `Sun` ×
  (0.33, 0.42, 0.33). Put it in decision 0085, with one line to go back.
- `place-edges.png` gains three rows: m16's blue, the neutral and the green, beside the first picture's edge and the
  study.
- A lab measure, `shade-hue`: the hue of the lit ground's darkest quarter less that of its brightest. It is scored on
  our edge screen against the first picture's edge and the study.

### S4. Study and §1.2: warm halos from glowing things are left out at the edge

**What is wrong.**
- The study's orange mushrooms pool warm light on the ground.
- The second picture has a warm glint at its left edge, which the plan notes and does not build (§10, question 10).
- No meadow has a glowing thing, so its dark edge has no warm light against the cool.

**Change.**
- Build one candidate, cuttable behind one line: a small warm-glowing mushroom cluster. It is flat.
  - It lies in the chunk's `Lights` with a warm `LightKind` (reach 3), as the pale lily does.
  - Its `ObjectArt.Halo` is warm, (255, 170, 80), radius about 10.
- Strew it on the fringe band, near logs, stumps and trees, never in a door's way in. Its name is the owner's.
- Question 10 then shows it beside the second picture's glint.
- Check the census: the light makes those fringe tiles `Census.Lit`. Say what that changes for the spawning lines
  there (none of the cave's lines should be affected, since the fringe is the meadow's own).

### S5. Study: no motes in the light

**What is wrong.** The study's single-pixel motes are not in the plan.

**Change.**
- Motes are drawn in pass 7, added with Lighter, as single art pixels of a warm white.
- They float in the rays and over sky ground within 3 tiles of the rim.
- Their places come from the clock and a hash alone, as `ObjectArt.PetalAt` places petals. Nothing is kept, and a
  frame makes nothing new.
- At most about 20 to a screen, counted (`MotesDrawn`), behind `Look.Motes`.
- Test: their number on a meadow screen is within bounds, and 240 frames allocate nothing.

### S6. §2.3: ground cover — the plan removes the large leaf clumps and has no bare earth

**What is wrong.**
- §2.3 drops the leaf and clover decals, keeping clover only as 2 to 3 pixel leaflets in the texture.
- The study's ground cover is big, separate four-leaf clumps, 12 to 15 art pixels across, "scattered and overlapping",
  in dark and light green set against each other.
- Its pinkish earth shows through the green, on 3.3 % of the lit pixels.
- The second picture shows earth at the foot of its birches and round the stump.
- The owner asked for "grass edges". Earth patches give grass edges inside the meadow, not only at the pool.

**Change.**
- **(a) A flat leaf clump.** About 12 × 12, three or four round leaves in `Canopy` 2 to 5, lit on the top edge. Strew
  it on the fringe and near trees, by a line of its own.
- **(b) Bare earth, `GroundLook.Bare`.**
  - A lattice field of blobs 2 tiles and more, where grass gives way to a warm earth ramp, pinkish brown, from the
    study's tones measured at step 1.
  - It is shown chiefly on the fringe's `grass` (more `Bare` than `sky-grass`), and never under clover drifts.
  - Its edge with the grass takes the grass's `Fringe` of blades.
  - It reads no further than two tiles.
- **Test.** Earth is 2 to 8 % of the fringe's pixels and under 2 % of the sky band's.

### S7. §7: the lab has no parts from the study, and its lit screens leave out rays and halos

**What is wrong.**
- `Subjects.LitScreen` lights the lab's screens with the day and the light stamps, and "rays and halos are left to the
  film" (`process.md`). So the lab cannot compare pools, shafts or warm halos with the study at all.
- The brief asks for "a part or two cut from this picture for light and ground cover".

**Change.**
- **The picture.** `cohesive/28-light-and-foliage.webp`, "source not recorded", with its SHA-256. It is never
  `mayBeFollowedClosely` (M4).
- **Its parts.** The scale is 800 / 480 = 1.667; all are averaged.

  | Part | Box | Kind | Measured or shown |
  | --- | --- | --- | --- |
  | `study-scene` | whole, width 480 | `scene` | Its `dark` (71 %) already lies inside the scene targets, 39 to 73 % |
  | `study-ground-lit` | [330, 175, 150, 100] | `grass` | `lit-colour`, `tone-spread`, and a new `earth-share` |
  | `study-halo` | [230, 215, 200, 90] | `halo` | Shown: how far warm light reaches round a glowing thing |
  | `study-shafts` | [280, 0, 120, 160] | | Shown |
  | `study-edge` | [560, 150, 240, 200] | `edge` | `shade-hue` (S3) and fall-off |

- **Ours to set beside them.** Add an edge screen of ours (`meadow-north-rim`) as a scored subject. The middle screen
  is not scored against the study, whose 71 % dark would push the meadow's middle into the night.
- **The lit screen.** Make `Subjects.LitScreen` add rays, halos, motes and the dappled shade, by the renderer's own
  painters, so that what is measured is what is shown.
- **The sheet.** `light.png`: ours beside the study (rim, pools, a halo, ground cover).
- `meadow.png` gains the study beside our middle and our edge, as the brief asks.

### S8. §3.4 and §4: strewing on the pool letter is refused today

**What is wrong.**
- Line 21 strews `l` on `w`. The pool is not a band.
- `StructureRules` refuses a strewn line whose `On` is no band ("strews 'l' on 'w', which is no band of it",
  `StructureRules.cs:274`).
- `Ringed.Lay` takes a line's tiles from `band[at] == on`, so the line would find no tile.

**Change.**
- §3.3 says that `On` may name the pool's letter.
- That line's tiles are the pool's tiles, and its `Free` checks for the pool's letter.
- `StructureRules` accepts it where a pool is defined, and refuses it otherwise, with a sentence.
- Test: pads are laid in a meadow with a pool.

### S9. §2.4 and step 5: golden birches by a jittered grid split stands, and the planned test fails

**What is wrong.**
- `ObjectArt.Golden(x, y)` takes the nearest point of a jittered grid of 12 tiles.
- I simulated it (`golden.py`). Two birches 2 apart agree only 90 % of the time, 3 apart 87 %, 5 apart 79 %.
- Step 5's test asks for over 95 % within 5. It cannot pass.
- The owner's three golden birches would sometimes show one green among them.

**Change.**
- Let generation decide the gold, by stand: a kind `golden-birch` (the same pictures in `Gold`), strewn as its own
  stand line beside line 3, 0 to 1 stands.
- Drop `ObjectArt.Golden`.
- Test: every birch within 5 of a golden birch is golden.

### S10. §2.6 and §4: mushrooms, pebbles and lily pads are lit from the upper left and then mirrored

**What is wrong.**
- The plan mirrors these three kinds, each "lit upper left".
- Decision 0076 refused mirroring trees for exactly this: a mirrored thing is lit from the upper right against
  everything else.

**Change.**
- Do not mirror any kind lit from one side. Give each more designs instead: mushrooms 6, pebbles 6, pads 6.
- Keep mirroring only for flowers and stems, as now.
- Add the new standing kinds (`fern-`, `blue-spikes-`, `tree-stump-`, `log-`) to the lab's `Growing` list, so that
  `no-mirrored-halves` holds them, as the plan says it does.

### S11. §5.1: a flee cannot last `FleeFor` without a saved field, and the side-step changes the critters there are

**What is wrong (1): the flee.**
- `Idle.Step` pushes at `Wander × Speed × 0.4` every tick (`Idle.cs`).
- The plan sets a flee's wander for `FleeFor` at `FleeSpeed` and says it "needs no new saved field".
- Once the player is past `Shy`, the next tick cannot know the wander is a flight. Either the flee ends at once, or the
  builder adds a flag, which must then be saved and hashed.

**What is wrong (2): the side-step.**
- "Takes the way to one side instead … stands if neither will do" replaces today's turn back.
- If it applies to every critter, the motewing's and the mudhop's walks change.
- Step 13's test ("a session with mossbacks and a motewing has the hash it had") then fails for a reason other than
  the one it means to catch.

**Change.**
- Hold the flight in the wander itself: the length of a fleeing wander is `FleeSpeed / (0.4 · Speed)`, and the push
  is unchanged. A flight is told by the vector's length, which is saved and hashed already.
- The side-step applies only while fleeing. A plain wander still turns back as now.
- Say both in decision 0083.

### S12. §5.2: a perched bird floats or sinks into its stone, and may be hidden by it

**What is wrong.**
- The lift is a fixed `PerchHeight` (a boulder 14) wherever in the tile the bird stopped.
- A body near the tile's north edge floats a few pixels over the stone. One near its south edge overlaps the stone.
- A thing's depth comes from its base line, and the bird's body is north of the boulder's base line, so the boulder is
  "nearer" and hides the bird's pixels where they overlap.

**Change.**
- The lift is the perch's top less the body's own height in the tile: (tile bottom − perch height) − body Y.
- A perched bird is drawn with the perch's base line plus one for its depth.
- Test: a bluebird stopped on a boulder's tile, at three places in the tile, shows all of its pixels and stands within
  1 pixel of the stone's top.

### S13. §2.6: `ObjectArt.LogAt` needs the world, which `PictureAt` does not have; and whether a log can be broken is unsaid

**What is wrong (1): the world.**
- "An east end's is one or two, by what the tile west of it holds": that reads the world.
- `PictureAt(kind, x, y, frame)` is a function of the place alone, and the renderer and the flat painter call it with
  no world.

**What is wrong (2): breaking a log.**
- Logs are `Blocks`, `Low` and family `wood`. The plan does not say whether they can be broken.
- If a piece can be taken, the other pieces show a cut and `LogAt` has nothing to read.

**Change.**
- Make the west end a fixed offset per kind: `log-west`, `log-middle`, `log-east`, and `log-short-east` for a short log.
  The design is then `Hash.Below(x − offset(kind), y)`, and `PictureAt` keeps its signature.
- Say that logs and stumps stand for ever, as trees do (no `Health`), and that `Reach.Breaks` refuses them.

### S14. §2.7 and §3.4: flower patches are larger and more uniform than either picture's

**What is wrong.**
- The plan makes 16 to 22 patches of 3 to 6 tiles side by side, of one colour by a 6-tile grid, with the test "over 80
  % of pairs within 2 share a colour".
- In both pictures a cluster is one tile, rarely two, and clusters stand 2 to 4 tiles apart:
  - the first: about 45 clusters, yellow and white interleaved;
  - the second: orange, white, blue spikes and pink within 4 tiles of one another (`crops/b_flowers_mid.png`).
- Same-colour clusters lean together over a screen, but neighbours often differ.

**Change.**
- Line 22 becomes 30 to 45 groups of 1 to 2, `Spread` 1, `GroupsApart` 2.
- `BloomOf` uses a grid of 4 tiles, and one tile in four takes the colour of the second-nearest point.
- Test: pairs within 2 share a colour 45 to 75 % of the time; within 8, over 25 %.
- Tune it on `meadow.png`.

### S15. §2.1, §5.2 and §10: animals at three quarters, shown only against the delver

**What is wrong.**
- Only the animals are scaled. Everything round them stays at 2 to 1:
  - the fawn (17 × 21) is as tall as a boulder (26 × 21) and a bush (26 × 22);
  - a rabbit (11 × 10) is the size of a mushroom (10 × 11).
- In the owner's pictures the fawn stands over the boulder.
- Question 4 shows the owner the animals beside the delver only.

**Change.**
- Keep three quarters as the default.
- `critters.png` and the lab show each animal at both sizes beside the delver, a boulder, a bush, a mushroom and a
  flower.
- Question 4 becomes: "In your meadow the delver is small. Should the animals keep your proportions to the plants, or
  be smaller?"

### S16. §7.3: `shape-overlap` cannot find the owner's green things on green grass

**What is wrong.**
- The plan cuts "their thing" as the pixels more than 60 from the part's border colour.
- Measured on the parts' own boxes (`seg.py`), that keeps:

  | Part | Of the thing | Clover and flowers picked up outside it |
  | --- | --- | --- |
  | The first picture's middle tree | 31 % | 0.16 of its area |
  | The second picture's tree | 36 % | |
  | A bush | 32 % | |
  | A fern | 17 % | |

- So the score moves with our art for reasons that have nothing to do with shape. Once pinned, it can fail a real
  improvement by 0.03.

**Change.**
- Score `shape-overlap` only for parts whose mask is checked: a polygon in `parts.json`, cut by the prepare script.
  That is allowed, since these pictures may be followed closely. Until then it is shown only.
- Keep `size` from that mask.
- For grass, add `texture-scale` (the distance at which the brightness autocorrelation halves), which survives the
  2-to-1 averaging and tells clover from noise.
- Say which quantisation gives "the 24 commonest colours" (N9).

### S17. Step 4: `TuningOneLineMovesNoOther` is not well defined

**What is wrong.**
- Lines interact: tiles taken, `Near` and `Off`, and a `Most` cap reached sooner or later.
- So "every other line's tiles where they were, but those it now forbids" cascades. No test can both pass and fail on
  it.

**Change.**
- "Changing line k's count leaves every line before k exactly as it was, and every line after k whose letters and band
  share nothing with k's (no `Near` or `Off` on k's letter, another band) as well". It fails if lines share a
  generator.

### S18. §10: twelve questions, where the owner asked for something easier to relate to

**What is wrong.**
- The owner: "make it a bit easier for me to relate to, if we make some graphical art changes first … Then answer more
  questions … keep and refine the summary."
- §10 adds twelve meadow questions to what is left of m16's pack.

**Change.**
- Lead with the two side-by-side sheets and the film.
- Ask at most six questions, each answered by looking at one picture: the same place?; which element is furthest off;
  scale (S15); the pond; the edge and the shade (S3); the warm glow (S4).
- The rest (names, butterflies, sound, thinning, density) become "we chose this; say if not", a line each.

### S19. §5.3: the glade's animals are not said

**What is wrong.**
- The glade is felt as a meadow, so it takes the meadow's lines.
- Its 230 sky tiles near the start would take the same share of 11 animals, measured over a breadth (`PlaceReach`)
  sized for a meadow.
- The brief puts the glade in scope.

**Change.**
- Say what a glade holds: for example, butterflies, bluebirds and rabbits, with the fawn and the fox only in meadows,
  through a line gated by the place's breadth or its own structure.
- `CritterSpawnTests` measures the walk into a glade too.

---

## Nits

**N1. §2.3: the clover drift is too small.** The drift's lattice of 32 pixels gives blobs about 2 tiles across, and
the plan wants drifts of 3 to 6 tiles. Use `Lattice(…, 6)`.

**N2. §3.4, line 3: single birches.** The first picture's birches stand alone. Let line 3 have `GroupLeast` 1.

**N3. §5.3: a test that changes is not named.** `PlaceFilmTests` counts and asserts motewings at the meadow (lines
259, 302 to 308). Name it among the tests that change.

**N4. §2.7: the glade and the grove change too.** The redrawn flowers (their arrangements and `BloomOf`) change the
glade's and the grove's. The brief asks the plan to say so.

**N5. §7.1: numbering.** With the study, the owner's pictures are 26 and 27 and the study is 28. `README.md`'s
"twenty-five pictures" becomes twenty-eight, and its "They are other people's work" is said of all but the group
`owner`.

**N6. §5.1: a gameplay change.** `boulder` made `Low` lets shots fly over boulders. Say so in decision 0083.

**N7. §8: two costs not counted.**
- `SideMargin` widens `tx0` and `tx1`, so the light field and ray gathering grow each frame. Count it.
- Hold `GpuImages.Restarts` at 0 through the film with the new pictures.

**N8. §9: the cut after step 11.** It leaves out the pond and the animals, both of which the owner named. Make it a
point for review, not an end, or move the pool before step 11.

**N9. §7.3: quantisation.** "The owner's 24 commonest colours" of an averaged picture needs a stated quantisation,
for example 4 bits a channel, the mean of each bin.

**N10. §3.4: flowers in the dim part.** The first picture has flowers in the dim part, and §6 says so. Add a sparse
flower line on the fringe band.

**N11. Study: a short round conifer.** The study's conifers are short and round. Make one of `young-spruce`'s three
designs squat (about 28 × 32, three round tiers).

**N12. Study: the edge.** The study frames its lit ground with near-black rock close round. Put its edge on
`place-edges.png` beside the three endings, as evidence for the owner's question 3. No default changes.

---

## What holds

- **Determinism.** One `nature` draw, a generator per line salted with `Hash.Text`, Chebyshev nearness by two sweeps
  and whole tiles only. There is no sine, cosine or power in generation.
- **The guard.** The cheap guard is sound: the eight tiles round a tile are joined four ways, so a tile whose eight
  neighbours all stand cannot cut the walk.
- **Painting by place.** It reads within two tiles: the grass fringe reads the eight neighbours `OpenTile` already
  reads.
- **The rules.**
  - Hard edges, with the thinned crown dropping whole pixels.
  - No pure black.
  - Ramps clear of near black: the darkest steps have a luminance of 49 (`Needle[0]`) and up, against the lab's 38.
  - Trees never mirrored.
  - Flat things painted with the ground.
  - The client is unknown to the simulation.
- **The ramps.** They are the pictures' colours. My k-means on the second picture's crown, trunk, grass, spruce and
  golden birch agree with §1.2 within a step. The conversion by the day (÷ 0.93, 0.905, 0.824) checks out: for
  example, `#568e35` becomes `Meadow[3]` `#5c9d40`.
- **The scale.** Two picture pixels to an art pixel holds:
  - the fawn's blocks are 2 pixels;
  - the cave room in the first picture has a face one tile high at 32 pixels;
  - the trees measure 70 × 68 and 66 × 72 as the plan says.
- **The bird.** A bird that flies up is simple and deterministic: a distance each tick and no draws. Only S11 needs
  fixing.
- **The butterfly.** It should replace the motewing in meadows, and the motewing should stay in the grove. Agreed.
- **The steps.** Steps are small apart from step 4 and step 14, the most visible come first, and each named test can
  fail, apart from S9's and S17's.
