# Review 4 of m17-meadow-art: 4afb934..6e6577b

**Range.** Art round 21 (a round shore for the pool, round pads, cleaner grass), step 13 (the meadow's light, decision
0085, version 84) with the answers to review 3, and steps 14 and 15 (the animals, decision 0083).

**Where.** Reviewed at 6e6577b in `/home/claude/dc-m17-review`. Every probe and mutation was reverted, and
`git status` is clean.

## Counts

**0 must, 6 should, 8 nit.**

- Nothing is wrong in the simulation, saving, determinism, cost or rules.
- The shoulds are about how things look, how often the animals come, and tests the plan asked for that are missing.

## What was run

### The full check

- **Result:** 684 passed, 0 failed, in 403 s, with the load at 4 to 8 from the builder. No timing test failed.
- **Painting a chunk:** clay 2.9 ms, grass 11.1 ms, sky 10.9 ms. That is 3.8 times clay; the test now interleaves its
  runs (review 3, S3).
- **Laying a meadow:** a median of 1.09 ms and 5.8 floods, which is what decision 0080 now says.

### Probes

Each was a temporary test, and each was deleted afterwards.

**The meadow's own seven animal lines** (`After = 0`), 30 lucks. The player stood 32 tiles off for 2 minutes, walked
in, then stood 4 minutes at the middle.

| | Meadow-sized: 42 × 24 sky grass | Glade-sized: 20 × 12 |
| --- | --- | --- |
| Most animals at once | 11 | 7 |
| Animals in the window, on the mean | 3.4 | 5.6 |
| Nearest a shy one came | 2.54 tiles | 2.50 tiles |
| Most of one kind at once | each within its `PlaceMost`: fox 1, leafling 1, fawn 1, white rabbit 1, rabbit 2, bluebird 3, butterfly 3 | the same |
| Visits in 30 where a window showed each kind | butterfly 30, bluebird 28, rabbit 24, white rabbit 13, fawn 5, fox 4, **leafling 2** | butterfly 30, bluebird 29, rabbit 10, white rabbit 5, fawn 3, leafling 3, fox 1 |

**The player beside each animal**, side view at art scale (`pictures/animals-beside.png`).

| Figure | Width × height (art pixels) |
| --- | --- |
| Player | 16 × 24 |
| Fawn | 17 × 21 |
| Fox | 17 × 14 |
| Rabbit | 11 × 10 |
| Bluebird | 9 × 7 |
| Butterfly | 9 × 6 |
| Leafling | 16 × 15 |

- The owner's fawn in A, measured on `meadow.png`, is about 22 × 29.
- So "three quarters of the owner's sizes" holds.

**The `Look` switches.** With `GreenShade`, `Motes` and `AmberCaps` all set false:
- the build is clean, with warnings as errors;
- the three tests of those parts fail as they should: the shade is blue, there are no motes, and there is no halo.
- One thing is left behind when they are off: N2.

**Mutations of the flight**, each reverted:

| Mutation | Result |
| --- | --- |
| A flight re-aimed every tick (`!mob.Fleeing` dropped) | **Caught**: the rabbit "does not stand shaking" (6 changes of heading, bound < 6) |
| A flight that reverses at the edge, as a wander does | **Caught**: a fawn walked towards came within 0.02 tiles |
| A flight that draws one chance | **Not caught**: 55 of 55 tests on critters, spawning and saving pass. See N1 |

### Measures

- **Grass.** Saturation, the share of lime, and broad against fine variation (`r2/scripts/broad.py`), all on `meadow.png`.
- **Whole screens.** The 90th centile of brightness over the 10th, on ours and on the owner's A and B.

### By eye

- `light.png`, `meadow.png`, `meadow-pool.png`, `meadow-alive.png`, `meadow-north-rim.png`, `critters.png`;
- `creature.jpg` beside our leafling.

## Review 3's findings, checked

| Finding | Now | Seen |
| --- | --- | --- |
| S1, the pool | **Mostly fixed** | Done: the shore is drawn round across tiles; there is no pale outline (a soft shallows band, `#3d848a` to `#458e90` against a body of `#33767e`, rings it, which reads as water); pads are round, three sizes, in groups, with a pink lily; stones lie at the bank. **Still left:** the outline is a stepped union of offset lobes. A kernel one tile wide rounds the corners but leaves the notches (`meadow-pool.png`). See S1 |
| S2, the grass | **Partly** | Lime share 3.9 % → 6.6 % (the owner's 11.2 %); fine variation 17.7 → 18.7 (theirs 22.2). Saturation 0.63 → 0.64 (theirs 0.76), so it is still a step duller. Broad variation is 11.0, since the cloud pools are now 22 %. By eye it is cleaner and better. The lab measure was not built; this is left to the art rounds |
| S3, painting cost under load | **Fixed** | Runs interleaved; passed in the full run under a load of 4 to 8 |
| S4, the pool not in the lab | **Fixed, with a catch** | The three `owner-water` parts have ours beside them, and are on the list that only shrinks. But "ours" is a hand-written oval (`Subjects.Owner.cs`, `PoolPatch`), not a pool as generated: N6 |
| S5, the smaller art | Pebbles done; the rest is put off to step 16 | Pebbles are now rounded stones in twos and threes. Agreed |
| N1 to N8 | **All fixed** | A stamp that closes in its own tile is refused (tested); the "Shown by" line moved; `CLAUDE.md` has the flat kinds and `&`; decision 0080's figures; the `ArtLibrary` comment; west for east; `Scene` uses `PlayerOrder`; `FramesWithAThinnedCrownMakeNothingNew` |

## The light (decision 0085)

| Check | Verdict | Why |
| --- | --- | --- |
| Dappled shade | Sound | It lies on the ground (pass 2), one quad a tree, under the light, so it is soft on the ground as the rules allow. It is cached by `(w, h, stir)`. The green and the flecks are tested |
| Rays, pools and motes | Sound | Added in pass 7, two quads a ray. Motes are capped at 20 in a list sized beforehand, placed by the clock and a hash alone |
| No shader | Holds | |
| No frame allocates | Holds | `MotesAreFewAndMakeNothing` and `FramesWithAThinnedCrownMakeNothingNew`: 240 frames, 0 bytes |
| A tile's light is the same in any view | Holds | The pools and motes are not in the `LightField`, and `LightTests` pass. A ray is now up to 80 long and centred on its foot, so it reaches 40 pixels south. That meets the north margin of 2 tiles exactly, at its faded tail: no pop |
| Cost per frame | Bounded | By the rim tiles in view (one in two), plus a quad a tree |
| `Look` switches | Work | They build clean when off. N2 and N3 are the gaps |

**The builder's two light items not done as planned:**

- **`shade-hue` and the study's parts.** Acceptable. Matching the study would break decision 0077, which matches only the
  owner's pictures. `TheShadeAtTheRimIsGreen` holds our own shade's hue.
- **Bare-grass light of 1.36 to 1.47 against the owner's 1.91 to 2.50.** It compares unlike things: our bare grass
  against their whole screens. On whole screens:

  | Screen | 90th ÷ 10th centile | 10th centile |
  | --- | --- | --- |
  | Ours (meadow middle, lit) | **1.71** | 75 |
  | Owner's A | **2.09** | 64 |
  | Owner's B | 10.9 | (its void edge counts) |

  The gap is real but smaller than claimed. It sits in the shade: our darkest tenth is 75 where A's is 64. See S2.

**By eye:**

- **The edge falls off into the dark well.** At the north rim the green deepens to black over a few tiles, and the left
  edge does the same (`light.png`, `meadow-north-rim.png`). The amber caps put a warm point at the cool edge, as the
  study does.
- **Warmth is short.** The shafts are long grey capsules over the dark (`pictures/light-rim-zoom.png`): the sun's
  near-white, added at an alpha of 36, reads grey. Their pools are barely seen. The study's shafts and pools read as warm
  light.
- **The middle of the meadow is flat.** It is evenly bright, and the trees' dappled shade is faint beside A's deep
  shade under its crowns.

## The animals (decision 0083)

**Critters, saved and hashed:**
- Every one is `Critter` on `Side.Critter`, keeps to sky grass, and is struck by nothing (tested with a sword).
- The flight is the wander, which `ThingsJson` writes and reads with its `For`, and `Hashing` mixes.
- `WriteNumber` round-trips a double.

**Shy flight:**
- The flight is held, turns aside at the edge, and keeps the player 2.0 tiles off; the mutations above confirm it.
- It does not draw chance, but no test says so: N1.
- `Restless` keeps the number of draws, and is 0.5 for every creature there was.
- Every shy kind's `FleeSpeed / (0.4 × Speed)` is 5 to 10, well over the 1.0002 that `Fleeing` needs. The test's
  `FleeSpeed > Speed` guarantees it.

**Caps:**
- The `PlaceMost` of the seven lines sum to 12 under a purse of 16.
- `SpawnRules` refuses a `PlaceMost` over the purse.
- The probe never saw more than 11 animals, nor any kind over its `PlaceMost`.
- No test plays these lines: S4.

**Frames:**
- Each animal has two or three walking frames, a hop, a peck or wings, in three facings.
- Every pixel is wholly there or not, and the lab's `no-ink-outline` keeps every frame of every animal.
- The sizes are the owner's at three quarters. The fawn is nearly the player's height, and the rabbit half of it.
- The fawn, fox and rabbits read well. The bluebird and butterfly are small but clear.

**The owner's creature** (`creature.jpg` beside `pictures/leafling-frames.png` and `animals-beside.png`). It reads as
theirs: a leafy green body, twig antlers with leaf tips, a pale mask with one dark eye hole, short brown legs, and no
black outline. Three things fall short; see S6:

- The mask is a perfect disc with the hole dead centre, so at a glance it reads as a big eyeball. Theirs is a wider
  bone face with the hole upper-centre and a shaded lower edge.
- The antlers are 1 pixel thin. Theirs are 2 pixels, with leaf tufts at their ends.
- The body is small and smooth beside the mask. Theirs is a lumpy bush with lime highlights and a tuft at the back.

**The builder's two animal items not done as planned:**

- **No perch, no call.** Acceptable: the plan marked both cuttable. The bluebird's 14-pixel jump on taking flight is
  the visible cost: N4.
- **The glade gets every animal.** Not acceptable as it stands: S3.

## The pool after round 21

- **Round:**
  - At its corners, yes.
  - As a whole, no. It is still the union of one or two lobes set a row apart (`Strays`) and laid twice down
    (`Deepened`), so two stepped notches stay on its long sides (`meadow-pool.png`; 300 meadows still 7 to 12 by 5).
  - The owner's pond is a smooth oval.
- **No pale rim like an outline:** yes. The ring of shallows is soft and reads as water.

## Findings

### Must

None.

### Should

**S1. The pool's outline is still stepped.**

- Where: `Content/Structures.cs:228` (`Strays = 1`, `Deepened` by default 1); `Gen/Forms/Ringed.cs` `Pool`.
- Cause: lobes offset by a row, each laid twice down, give the notches. `RoundShore` (`TerrainPainter.Water.cs:83`)
  smooths over one tile and cannot remove them.
- Fix: give the pool's lobes no stray in height (`Strays = 0`, or one row for all lobes), so that two lobes make a
  capsule. A version bump; `PoolTests`' shape checks still hold. Then paint the lab's patch from a generated pool (N6).

**S2. The light is short of warmth, and the meadow's middle is short of contrast.**

- Where: `WorldRenderer.cs` (rays drawn in `Daylight.Sun`; `PoolColour` at peak alpha 44); `ArtLibrary.Shade`
  (alphas 120 and 70).
- The shafts read as grey columns and the pools are faint. A whole screen of ours is 1.71 (90th ÷ 10th centile) against
  A's 2.09, with our darkest tenth at 75 against 64.
- Fixes:
  - draw the rays in a warm gold (near `PoolColour`), not the sun's white;
  - raise the pools' peak to about 70;
  - deepen the middle of the dappled shade a step;
  - measure a whole lit screen's 90/10 in the lab against the owner's A, which may be matched, in place of bare grass
    against whole screens.

**S3. The glade gets every animal, more crowded than a meadow.**

- Where: `Content/Spawns.cs` (the meadow's lines); decision 0083, "Not as planned".
- The glade-sized probe: 7 animals at once on 240 tiles of sky grass, 5.6 in the window on the mean. A meadow: 11 on
  1,008 tiles, 3.4 in the window. That is 2.7 times the density, in the first area, where the plan kept the fawn, the
  fox and the white rabbit for meadows further out.
- `Feeling` need not change: the census already counts ground by chunk. Fixes, either or both:
  - a line condition on how much of its ground lies within its `PlaceReach` (for example `AtLeast = 400` tiles of sky
    grass for the fox, fawn, white rabbit and leafling);
  - `PlaceMost` given per so many tiles of the ground.
- For the owner (`owner.md`): their creature was seen in 2 visits of 30, the fox in 4 and the fawn in 5. Rare by
  design, but they may want to meet the leafling more often.

**S4. No test plays the meadow's own animal lines.**

- Where: `tests/Game/CritterSpawnTests.cs:27`. `CrittersOnly` keeps the butterfly alone of the seven lines, and its
  messages still say "motewings" for butterflies.
- Step 15's plan asked for these tests, and none is built:
  - with every line: never more than a kind's `PlaceMost` at a meadow, nor more than 11 animals;
  - a walk into the meadow that finds it alive;
  - a test of the glade.
- Step 14's plan asked for "a fawn put to flight and saved a tick later is still in flight when the world is opened".
  It is not built either. The code is right (the wander is saved), but no test says so.
- Fix: make my probe a test (numbers above), and add the save and open.

**S5. The animals are not set beside the owner's parts in the lab.**

- Where: `tests/Game/ArtLabTests.cs:148-152`. All nine animal parts (`owner-fawn-a` … `owner-butterfly-b`) are still on
  `NotYetPainted`, though step 15 painted them; the test prints "9 are not yet painted".
- Decision 0077's rule is that a thing of ours that follows a part is a line of `Subjects.Beside` and leaves the list.
  The owner's creature (`creature.jpg`) is not a reference part at all.
- Fix: put the animals beside their parts, scored for palette, tone and light side. Add `creature.jpg` to `owner/`
  with a part for it.

**S6. The leafling, for the next art round.** It reads as the owner's creature; these would bring it closer.

- Make the mask wider than tall, with the eye hole upper-centre and 2 × 2, and a shaded lower edge, so it reads as bone
  and not an eyeball.
- Make the antlers 2 pixels wide, with leaf tufts.
- Make the body larger and lumpier, with the owner's lime highlights and a tuft at the back.

### Nits

- **N1. "A flight draws no chance" is untested.**
  - A mutation that draws one chance in every flight passes all 55 related tests.
  - Fix: check `Session.Random.State` across a tick in which a flight begins and no wander is due
    (`CritterArtTests` does the like).
- **N2. `Look.AmberCaps` off leaves warm ground round plain mushrooms.**
  - The tile still lights the client's `LightField`. With the switch off, `AmberCapsPoolWarmLight` still found the
    ground beside them warm, with no halo.
  - Fix: skip the light stamp in the client when the switch is off.
- **N3. The dappled shade has no switch.**
  - It is `Dappled = true` in five painters (`ObjectArt.Crowns.cs:351, 404, 428`, `Spruces.cs:110, 128`).
  - The decision says each part of the light is one line that turns it back. Add `Look.DappledShade`.
- **N4. The bluebird jumps 14 pixels up in one frame on taking flight, and drops at its end.**
  - Fix: ease the lift by the flight's time left; expose `Wander.For` read-only, as `Wandering` exposes the rest.
- **N5. A young spruce's shade is 40 % flecks of sun.**
  - A spruce's is 6 %, and a broad tree's 14 %. The densest young crown lets through the most sun.
  - The test bounds only the sum over all kinds (8 to 25 %); bound each kind.
- **N6. The lab's pool is not the game's.**
  - `Subjects.Owner.cs` `PoolPatch` paints a hand-written oval, so the sheet shows the owner a rounder pool than any
    meadow has.
  - Paint it from `Ringed` with a fixed seed.
- **N7. The documents have stale lines.**
  - `CLAUDE.md:496` still says `MostCritters` (12); it is 16.
  - The critter line says "the motewing and the mudhop".
  - The list of milestone 17's decisions at the top lacks 0083 and 0085.
  - `docs/roadmap.md`'s m17 row says "Steps 1 to 3 of 18 are done".
- **N8. `meadow-alive.png` shows no animal.**
  - The one screenshot of the meadow being lived in should show some. `critters.png` shows them on flat grass only.
  - A shot with the player and a few animals in view would let the owner judge their sizes in place.

## Coherence

- The commits name their rounds, steps and decisions.
- Decisions 0083 and 0085 say plainly what was not done.
- `CLAUDE.md` has new lines on shy flight, the meadow's light and the round shore, and they agree with the code; the
  stale lines are in N7.
- `structure.md` is updated.
- `review-3.md` and `answers-3.md` are committed under `docs/work/`.
- Generation is version 84. The goldens were moved by the amber caps' lines, and `GenTests` passes.

## Pictures

In `/tmp/work/m17-meadow-art/r4/pictures/`:

- `light-top.png`, `light-bottom.png`: `light.png` at half size;
- `light-rim.png` and `light-rim-zoom.png`: the shafts;
- `light-middle.png`: the flat middle;
- `light-study.png`;
- `meadow-half.png`, `meadow-ours.png`, `ours-zoom-a.png`: the grass;
- `meadow-pool.png`;
- `critters.png`, `leafling-frames.png`, `fawn-fox.png`, `animals-beside.png` (the probe), `owner-fawn.png`;
- `meadow-alive.png`, `meadow-north-rim.png`.

The logs are beside this file: `check-full.log`, `probes-1.log`, `mut-look.log`, `mut-a.log`, `mut-b.log` and
`mut-c.log`.
