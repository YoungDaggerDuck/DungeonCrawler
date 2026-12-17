# m16-natural-places: review of the plan

The plan (`docs/work/m16-natural-places/plan.md`, branch `work-process`) is read against its brief, CLAUDE.md, the
guide and the code as it stands: m13 final (`/home/claude/dc-m13-structures`, 48fde40), m14 with the m13 merge under
way (`/home/claude/dc-m14-living`, 0ef706a plus the merge; its CLAUDE.md now says version 41), m15 at step 1
(`/home/claude/dc-m15-growing`, 6296b90 plus uncommitted `GrowthRule.cs`, `Growths.cs`). Nothing was changed in any
worktree. Two small Python scripts reproduce the plan's shape rule (integers, as §2.1 gives it; the generator is
Python's, so only the distributions matter): `/tmp/work/m16-natural-places/sim/places.py` and `banks.py`.

**Counts: 7 must, 8 should, 9 nit.**

**Verdict: revise in place.** The architecture fits the code: a natural place as a fourth structure form laid into
letters, still water as ground that stops feet, sky as a fact of the tiles with a daylight term in the one light
field, biomes of places that are felt and never mapped, critters as spawn lines, and m15's timers for what comes
back. What has to change is local: the shape rule and its numbers (the places are about two thirds of the size the
plan says), how bands connect, sky as a property of a band and not of one ground, the cadence of ambient sound, the
parts that lean on m13's first clearing design and on a second reach test, and the order of the steps.

**The lead's questions, in short.**
1. **Fit with the code.** It is out of date on m13's open ground (bays now: M2), on reach (M3), on m11 (it is already
   in the line: M7) and on m14's song (it is built: N8). m14's director needs more changes than the plan names (S2).
   m15's rule may be relaxed as the plan says, and that is sound: a bare tree and a tree in bloom block alike. Version
   60 is right: m14 holds 40 to 59 and is at 41, and m15 does not change generation (N7).
2. **The rules.** They hold: there is no shader, no outline, nothing near black in a thing, no sine in `Game.Gen`, the
   simulation does not reach into the client, everything is saved and hashed, and a frame allocates nothing. Water
   depth reads at most two tiles, because `Wobble.Bulge` depends only on the pixel's place. Daylight fits the
   pipeline. It is added to `floor` before `Finish`. Walls take none of it, and their tops and faces are lit by
   `Quarter`/`Compose` from the floor beside them. It is multiplied in whole art pixels, things are tinted by
   `FloorAt`, and rays are added with `Lighter` in the halo pass, as halos are. The faults are the skywell's dark moat
   (M5) and a margin that is exact only by argument (N2).
3. **Reach and placement.** No place is put through the start room, the band or the great wall (`Plot.Ground`,
   `SitesWithin`, `SitesFromStart`). But ReachTests fails for every pond and skywell (M3), and a pond's bank cannot be
   walked round in about 90 % of ponds (M4).
4. **The director.** Counting critters apart and giving each beat one try at a place is sound in principle. As written
   it misses two places in the code, cannot reuse `FeltNear`, starves one place of critters when another has them, and
   breaks two of m14's tests (S2).
5. **Cost.** A meadow is 15 to 32 tiles across, not 30 to 47 (M1). Its rectangle, at most 34 with its ring, fits a
   room of 56. But the plot work that the code counts (`Map.Asked`, `TilesTested`) is not checked, and two of the
   plan's bounds are timed (S3).
6. **Tests.** Test 12 contradicts m13 final. Test 14 repeats ReachTests. Test 45 cannot fail. There is no film with
   sound, and no test that the name and the song change where the light does (S6).
7. **Steps.** Step 1 is red as written (M7). The cut after step 8 splits the heart of the milestone: no sound, song,
   film or art round comes before it (S7).
8. **What the owner judges.** The list is complete for looks, sounds and names. Two things are missing: the black
   frame round a place under the sky (S4), and sizes that are true (M1).

---

## Must fix

### M1. The places are about two thirds of the size the plan says, so a meadow does not fill the screen (§1, §2.1, §9, §10, §17.2, test 44)

**What is wrong.** §2.1 places each lobe's middle `Between(−Strays, Strays)` from the one before. So the middles of
all the lobes span at most `(Lobes − 1)·Strays` on each axis, and a place is at most `2·Largest + 1 + (Lobes −
1)·Strays` across. The plan's figures, 30 to 47 for a meadow, and its `Across = 2·(Largest + (Lobes − 1)·Strays) + 3`
treat that walk as if it could spread its whole length both ways from the first lobe. Measured over 3,000 lays of
each place with the plan's own rule (`sim/places.py`):

| Place | The plan says | Across: least, median, nine in ten under, most | Tiles, median |
| --- | --- | --- | --- |
| Meadow | 30 to 47 | 15, 21, 25, 32 | 330 |
| Grove | 20 to 31 | 12, 17, 19, 23 | 220 |
| Skywell | 11 to 15 | 9, 11, 12, 13 | 106 |
| Pond | 9 to 19 | 7, 11, 13, 15 | 107 |

**Why it matters.** This is the heart of the milestone. §1 gives "Broad and open" as "a 16:9 window shows 30 × 17
tiles, so at the middle the screen is ground, not black". A screen is 480 × 270 art pixels (`docs/art/style.md`),
which is 30 tiles across. A median meadow is 21 tiles across. So at its middle at least 9 columns of the screen are
rock tops, which are black past half a tile, or cave lit only by three tiles of bounce. Test 44 ("under a tenth is
dark") then either fails or passes only on a meadow chosen to make it pass. A "cherry blossom forest" of 17 tiles with
about 11 trees is a copse.

**Change.**
- Restate the shape rule so that its sizes are the ones wanted. For example, draw each lobe's middle from the place's
  middle at a drawn distance and bearing (whole numbers: a small table of directions, as `Bearing` has), or draw more
  lobes and larger radii. Then say the real least, median and most for each place in §9.
- Make `Across` the true bound (the extent of the lobes' middles plus `2·Largest + 1`, plus 2 for the ring of `?`), so
  that a rule that would fit is not refused.
- Test 10 prints each kind's sizes (least, median, most across) and how often a plot that rolled the kind places it.
  `owner.md` gets the true numbers.
- If the target is 30 or more across at the median, say what that costs in a room of 56 (`Plot.PlaceStructures`):
  `PlaceTries` is 4, `Fits` asks that every tile of the rectangle's edge be in mossdeep, and hollows next to the place
  are left out. Decide whether a ringed kind gets more tries.
- In the first area (hollows), a 21- to 34-tile rectangle has to keep `SitesFromWays` (3) from every chamber and
  passage, `SitesApart` (32) from the shrines, and stay within `SitesWithin` (88). Say what happens when it does not
  fit (nothing is placed), and print how often it fits.

### M2. Open ground round a place leans on m13's first design, which m13 dropped (§1 table, §2.2, test 12)

**What is wrong.** §2.2 says "`Laid.Hugs` opens `Clearing.Around` (1.5 tiles, wandered) round everything it writes."
There is no `Clearing.Around` in m13 final. `Laid.Hugs` opens only the structure's bays (`Clearing.BaysOf`: one to
each 24 tiles of the rectangle's edge, radius 2 to 3, one or two tiles out), beside the door's clearing, "so they touch
it in a few places and the rock comes up to it between them". Decision 0053 says why the open ring was dropped: it
"ran as a ditch along a warren's straight sides". Test 12, `TheGroundRoundAPlaceIsOpen` ("every tile within a tile of
what it writes is open or its own"), therefore fails by design. There is also a problem particular to round places:
bays are placed along the *rectangle*. A ringed rectangle has `?` corners, so the bays near the corners open cave that
does not touch the place.

**Why it matters.** The §1 table, "m13's `Laid.Hugs` opens the cave round it", is one of the plan's means to "broad and
open". The owner's words ask for openness near a place's way in and round it.

**Change.**
- Rewrite §2.2 to match m13 final: the door's clearing (`Clearing.Before`, `Clearing.Fit`), bays from `Laid.Bays`, and
  rock between them.
- Drop test 12. Its place is taken by ReachTests' checks of clearings and bays, which a ringed place already passes
  through.
- Decide in decision 0070 what the edge of a natural place is: the cave as it lies plus m13's bays, or bays laid along
  the blob's outline for the Ringed form (`BaysOf` given the outline tiles). For a place under the sky, say on purpose
  whether its edge is rock (the roof fell in, and rock stands round) or cave floor that runs on into the dark. This
  goes with S4.

### M3. ReachTests fails for every pond and skywell, and Reach can dig through what it should not (§2.1 step 6, test 14)

**What is wrong.**
- **`Go` falls on water.** A Ringed kind has no `@`, so `laid.Go` is the middle of its rectangle (`Laid.cs`,
  `go ?? (x + Width / 2, y + Height / 2)`). For a pond or a skywell that tile is water. m13's
  `ReachTests.EveryStructureIsReachedDiggingOnlyWhatAPickBreaks` asks `dug.Reached(laid.Go)` (and `sealedIn` for the
  first area) of every placed structure. With water as an edge, `Reach.Step` gives `Never` for it, so the test fails
  for every pond and skywell in 200 worlds.
- **Reach digs through a lily.** `Reach.Step` (`tests/Support/Reach.cs`) checks for a pit only by `ground ==
  Tiles.None`, then digs "a thing a stone pick breaks". A lily on still water has health 1, so the flood digs it and
  steps onto the water.
- **Reach digs through a blossom tree.** It counts the tree as dug through, but what the tree leaves is a bare tree,
  which blocks for ever (health 0).
- **A second reach test.** The plan's own test 14 is a second flood (seeds 1 and 42) beside m13's ReachTests, which
  already floods 200 whole worlds over every structure of the first area and the ring. That is a second way of doing
  what the code already does.

**Change.**
- The Ringed form writes `@` on a tile feet can stand on: the tile inside its door, or the tile of the outer band
  nearest the middle.
- `Reach.Step` gives `Never` for any ground that is an edge (`Tiles.IsEdge`), whatever stands on it. An object whose
  `Leaves` blocks counts as `Never`, or as `Dug` only when what it leaves does not block.
- Drop test 14, and extend ReachTests instead: ringed places are counted with the other structures, and each is
  reached, those of the first area with the seals whole. Keep the line it prints (walked to, dug to).

### M4. A pond's bank cannot be walked round: a band one tile deep only joins at diagonals (§2.1 step 2, §9, test 6)

**What is wrong.** Depth comes from Euclidean discs, `(2dx)² + (2dy)² < (2(r − t) + 1)²`. So the band at depth 1 is a
digital ring one tile wide, which joins only at a corner wherever the outline runs on a diagonal. A body cannot step
diagonally between a water tile and a rock tile. In `sim/banks.py`, the pond's one-tile bank of silt splits into
separate pieces (taken four ways) in **90 %** of 2,000 ponds. The skywell's grass and silt together, two tiles deep,
never split. A pond printed from the rule (`sim/show.py`):

```
??????:::::???
????:::~~~::??
???:~~~~~~~::?      the bank steps from (3,3) to (2,4) only at a corner;
??:~~~~~~~~~:?      if '?' there is rock, the bank is cut
```

**Why it matters.** Walking round the bank is how a pond is enjoyed and how its reeds and lilies are reached. Test 6,
"whatever blocks never closes the walk from the door to every tile feet can stand on", would fail in nine ponds of ten
if it counted water as blocking, and it must.

**Change.** Take depth as one more than the distance, counted in steps to any of the eight neighbours, to a tile outside
the place. That is a breadth-first search, in integers and cheap, and it makes every band one tile thick
four-connected. (Another way: refuse an outer band of `Deep` 1 that lies round a band feet cannot stand on.) Test 5
then asks that each band feet can stand on be one four-connected piece. Test 6 says that edges block.

### M5. The skywell's ring of silt is not under the sky, so its daylight has a dark moat; sky is tied to one ground (§3 table, §4.2, §4.3, §9)

**What is wrong.** In §3's table only grass, petalfall and spring water are `Sky`. Silt is not. The skywell's bands are
"grass 1, silt 1, spring water". So the daylight sweep (§4.2) sees a ring of ground that is not sky between the grass
and the pool:
- the silt gets only bounce, about half of its neighbours' light;
- the grass ring is at depth 1, which is the dim blue;
- the pool's depth is counted from the silt, so only its middle is in full sun;
- §4.3 puts rays on the pool's north rim, because the silt north of the pool is not sky.

More generally, making sky a fact of a ground *kind* means grass can never run on into the dark. The owner's lit
meadow reference (`docs/art/references/cohesive/05-lit-meadow.jpg`: "a bright yellow-lit clearing … falling off into
dark grass") shows exactly that. And the pond's silt and an oasis's bank can never be the same tile.

**Why it matters.** The oasis is one of the four places the brief names. As planned it would read as a lit pool in a
dark ring inside a dim ring, not as "a shaft of day in the dark".

**Change.** Make sky a property of the band, not of one ground. Either:
- give `RingBand` a `Sky` flag and lay sky variants of the grounds a sky place uses (a sunlit bank or sand for the
  skywell; a grass with no sky for a fringe, if the owner wants one); or
- keep sky tied to the ground, but give the skywell a bank of its own that is sky, and say so.

Add to test 23: every tile of a sky place that feet can stand on has daylight (depth 1 or more), and no tile inside a
sky place is ground that is not sky.

### M6. Ambient sound as specified stutters: the cap on voices cuts every swell short (§7.2, tests 38, 40)

**What is wrong.** Every quarter of a second, eight tiles are drawn within `Hearing` (22 tiles: a disc of about 1,520
tiles), and each plays a name from its ground's family and one from its object's.
- In the middle of a median meadow (330 tiles), about 22 % of draws are grass. That is about 7 grass sounds a second
  (`wind.grass`, `wind.grass`, `bird.far`): about 4.7 swells of wind a second, each 2 to 3 s long, and 2.3 calls of
  birds a second.
- Each sound has a `Most` of 2 or 3. The mixer then makes "its oldest voice give way" (`Mixer.Voices.cs`, a 5 ms fade),
  so each swell is cut after well under a second: a stutter, not a bed.
- "As thick as its water is wide" cannot hold, because `Most` caps how thick it is whatever the place.
- Ambient sounds also take voices from the game's sounds when all 48 are in use.
- Tests 38 ("posts wind") and 40 ("no click") pass all the same.

**Why it matters.** "Open-air sound" is half of how the owner will feel outside, and how they will feel going under
again on the way out.

**Change.** Give each ambient name a cadence of its own: wind every 1.5 to 3 s, distant birds a few times in 10 s,
lapping about once a second. On its turn the soundscape draws among the nearby tiles of that family (or takes the
nearest of a few draws), and plays it from there at that tile's gain and side. Then add two checks to test 38: over 10
s standing still, each name starts no more often than its cadence allows, and no ambient voice gives way before its
tape ends. Say in §10 how many voices ambience may hold at most.

### M7. Step 1 is not green: a new family needs its sounds at once, and m11 is already in the line (§7, §14 step 1, §17.1)

**What is wrong.** `SoundTests` checks every tile against `TileSounds.ByFamily` (`tests/Game/SoundTests.cs:46`, "The
tile '…' is of a family with sounds"). Step 1 adds tiles of the families water, grass, leaf and bough, but `TileSounds`
gets those lines only in step 13. The plan's "if m11 is not merged when m16 starts, the lead merges it before step
13" is out of date. m11 was merged into m14 at 7d65e11, m15 branches from m14, and so does m16.

**Change.** Step 1 adds the four families to `TileSounds.ByFamily`, with steps and strikes from names that already
exist, or "" for silence. Step 9 checks the critters' `Family` against `BodySounds`. Step 13 adds `Ambient` and the
recipes. Strike the m11 wording from §7 and risk 1.

---

## Should fix

### S1. The felt place goes by chunk, so the name and the song do not change where the light does (§4.4, §5, §7.3, tests 21, 42)

`FeltOver.Own` reads the player's 16 × 16 chunk. `sim/places.py` laid each place with its strewn things at a random
offset from the chunk grid and scored the plan's felt lines:
- The share of a place's standable tiles that lie in a chunk felt as the place is 0.88 for a meadow, 0.79 for a grove
  (one grove in ten: 0.61 or less), 0.84 for a skywell and 0.87 for a pond.
- The other way, a chunk that is felt as the place is often half dark cave.

So on a walk out, the song of daylight plays on for up to a chunk into the dark. On a walk in, the song may come
several tiles early or late. Across a grove, the song and name go back to the cave's for a stretch while the player
stands in sun. The one-second hold only delays the change, and test 21 looks only at the middle's chunk. This is the
"back under ground" the owner asked for.

**Change.** Choose one way and test it:
- **(a)** Feel a ringed place by the place itself. `Felt.At` first asks whether the tile is one a ringed place wrote
  (`Plan.StructureAt` exists, is pure and allocates nothing; add a check of the laid letters). If so it answers the
  place's biome, and the census rules answer everywhere else. Spawn lines may then name the place by `Structure` with
  `On`, as m14 already allows (`SpawnLine.Structure`).
- **(b)** Keep chunks, and add a test that on a walk in and out the song and the name change within N tiles of the
  threshold of daylight.

Decision 0073 says which, and why.

### S2. The director's two changes miss two places in the code, cannot reuse `FeltNear`, starve one place, and break two of m14's tests (§6.3, tests 31, 32)

- **Two places to change.** `Spawning.Beat` returns at `roamingAll >= Most` before any try, and `Bring` cuts a group
  by `Most - roamingAll` (`Spawning.Group.cs`). Both must use the purse of the line's kind, not only `Holds` and the
  crowd.
- **`FeltNear`.** It returns early (`Array.Fill(near, true); return;`) at the first chunk where nothing is felt. So
  "the chunks `FeltNear` already goes through" is not a full list. The try at a place needs a pass of its own over the
  7 × 7 chunks. A simpler choice: draw from `Plan.PlacedIn` over the band's rectangle, which is a pure function of the
  seed, and aim at a tile the ringed place wrote. That needs no felt chunk at all.
- **One place starves another.** Caps are counted by kind across lines (`roaming[line.Creature] >= line.Cap`).
  Motewings brought to a grove (cap 6) keep a nearby meadow's line shut until they are let go: 1,200 ticks past 48
  tiles, or with their chunk put away. Count a critter's cap by line, or raise the kind's cap and lean on the crowd.
- **m14's tests.**
  - `SpawningTests` asserts "At the start of a new world nothing is tried for two minutes".
  - `HowOftenTheyComeToAPlayerStandingStill` asserts that nothing comes in the calm and that no more than
    `Spawning.Most` creatures roam.

  A place in the first area within the start's `FeltNear` window (44 tiles, rounded out to chunks), together with
  critter lines that have no wait, breaks the first. Critters counted apart break "no more than `Most`".

  Decide in decision 0074 whether critters keep the calm (`After = 120` on their lines) or the calm is for creatures
  only, and name the tests that change.

### S3. Cost: count it, as m13 does, rather than time it (§10)

`PlotTests.NoPlotDoesMuchWork` holds counted bounds on each plot: map lookups at most 350 on the mean and 2,000 at
most; tiles tested for passages at most 400 and 2,500. Its comment says time is "not held".
- The plan's bounds "a plot still under 5 ms" and "baking a chunk of water timed against one of loam" are timed, and
  will flake on the two-core machine.
- `Fits` looks up every tile of the rectangle's edge on each try: about 130 for a 34 × 34 meadow, times four tries.
  Several ringed kinds in one mossdeep plot will push `Map.Asked` up.
- A large place also makes passages go round, which pushes `TilesTested` up.

Name these counters in §10. Either show that they hold, or raise them on purpose with the version (as the comment in
`PlotTests` asks). Count the water painter's reads of a pixel instead of timing it.

### S4. The black frame round a place under the sky is the owner's question, and the plan answers it alone (§1, §18)

§1 keeps "the black of wall tops … round the opening". With M1's true sizes the black is a large share of a meadow
screen. The references the owner gave for being out of doors show none:
- `02-forest-ruins` has no black at all;
- `05-lit-meadow` falls off "into dark grass".

That is a matter of how the game looks, which is the owner's. Add to §18 the question of how a place under the sky
ends, with two or three of the lab's mock-ups beside 02 and 05:
- rock tops black, as now;
- rock near the sky seen further in, with turf on its top;
- a fringe of grass without sky that falls off into the dark (needs M5).

A slow sway of the trees' crowns, as clock frames (`ObjectFrame`; guide §5.8 notes that the model's trees sway), is
cheap and says "outdoors". Offer it too.

### S5. The art lab round names the wrong references and adds no parts (§1, §3.4, §15 step 15)

The owner's references for these places are already in `docs/art/references/`: `05-lit-meadow` (a scene),
`10-blossom-trees` and `11-blossom-tree` (blossom trees, stumps, petals), and `09-trees-sheet`. Water and grass are in
`02` and `03`. Only the scene of 05 has a part in `parts.json`. The art log has waited for "trees and plants against
the terrain sheets" since its first rounds.

The plan cites "a forest by day and a shore" and "a meadow screen read against" them. The lab scores a subject against
the range of every reference of its kind, not against two chosen ones.

**Change.**
- Step 6 measures the blossom tree's size against 10 and 11 before painting it. The plan's 26 × 34 is a guess.
- Step 15 adds parts for trees (09, 10, 11) and for water and grass floors (02, 03), and runs
  `tools/artlab/prepare_references.py`, which needs Python and Pillow. Check that the builder has them, or the lead
  runs it.

### S6. Tests that cannot fail, and tests of the heart that are missing (§15)

- **Test 45** ("the middle brightness of the frames rises … no frame jumps by more than a set share"): a camera that
  moves about a tile a frame changes the whole frame's mean slowly whatever the threshold is, so it passes with a hard
  cut. Read the light at the player's own tile (`ShownAt`) frame by frame, and assert that the rise spans at least N
  tiles of walking.
- **Test 26** (`BiomeMap.At` never gives a biome of places) cannot fail while `BiomeRules` builds zones by name. Keep
  its refusals and its walk through the console's doors, and drop the million tiles.
- **Test 44** depends on which meadow is chosen (M1, S4). Say which one, and why.
- **Missing:**
  - **The film with its sound.** The same walk in and out, played through `Playing` with a soundscape over an offline
    mixer, as m14 renders a stretch of play, written to `build/sounds/places/walk.wav` beside the frames. Draw it
    through `Playing.DrawWorld` so the place's name and the dark past 28 tiles show as a player sees them. This is
    what the owner judges "outside, then under again" by.
  - The name and the song change near the threshold, both ways (S1).
  - Every standable tile of a sky place has daylight (M5).
  - Each band is four-connected (M4).
  - No ambient voice is cut short (M6).

### S7. The order of the steps and the cut split the heart of the milestone; four steps are too big (§14)

Steps 1 to 8 give first-look art, daylight and names, with no sound, no song, no film and no lab round. So the first
pull request cannot show the owner the one thing the milestone is for. The film, step 16, comes last of all.

Steps 3 (placing, goldens, 600 seeds, reach), 6 (four objects in designs, flat lights, halos, petals), 7 (daylight,
its depth, drift and margin, rays, `Census.Lit`) and 13 (nine recipes, the system and calls) are each well over an
hour.

**Suggested order:**

1. tiles, with their sound families (M7)
2. the form
3. placed, with ReachTests and m13's nit on bays
4. water
5. grass and flowers
6. a: trees, fern and reeds; b: the lily's light and petals
7. a: daylight; b: rays
8. felt, with the song of daylight
9. ambient sound
10. the walk film with sound, and the art lab round for the places

**The cut** comes here. Then critters (simulation, director, pictures), what comes back, and the docs.

Update CLAUDE.md's things that bite in the step that makes each one true (Edge in step 1, daylight in step 7), not all
at the end.

### S8. A gathered tree drops its blossoms inside itself; lilies and reeds go for good (§3, §8)

`Digging.Strike` (m15) writes `Leaves` and bursts the drop at the middle of the tile. For a blossom tree the tile then
holds a bare tree that blocks, and a drop's body "comes to rest outside walls" (`Drop.cs`), so it may lie stuck in
the tree.
- Burst toward the striker, or before the tree is written.
- Test that blossoms gathered can be taken up.

A stray swing also clears a lily (health 1, with no line of growth) for good, and the pond loses its light. Give
lilies health 0, or a line of growth, or ask the owner.

---

## Nits

- **N1 (§6.3).** "A place sealed in rock and lit by its lilies is … a lit closed home" is not so. `InLitHome` floods
  only tiles feet can enter (`Body.Blocked`), so it never visits water and never sees a lily. A sealed pond is closed
  but not lit. Correct the note.
- **N2 (§4.2, test 24).** A field that is exact by construction needs a margin of 1 (the blend) + 3 (bounces) + 3
  (`Deep`) = 7 tiles. Four probably holds, because the bounce takes the brightest neighbour and the nearest rim tile
  wins. Either use 7, or say why 4 is enough.
- **N3 (§2.1).** `RingedRule.Ways` clashes with the Ways pass and `Zone.Ways`. Call it `Doors`.
- **N4 (§2.3).** m13 has `StructureKind.Legend` for a structure's own letters. Twelve new fixed letters widen the
  table every text map is read by. Say why fixed letters are needed, for test maps and the golden text.
- **N5 (§4.2, §4.3).** Say that a wall the player places on sky ground still counts as sky for depth and rays: the roof
  is still open.
- **N6 (§3.6).** "The lily's bloom is its glow picture": a flat object has no path into the glow pass today. Say where
  it is drawn, or drop it. The lily's own stamp already lights its tile in full.
- **N7 (§13, §14 step 3, §16).** Version 60 is right: m14 holds 40 to 59 and is at 41, and m15 stays there. Each later
  m16 push that changes generation takes 61, 62 and so on, so name the range in CLAUDE.md's list (set by 0062), not
  as an amendment to 0050. Take m13's review-3 nit into step 3 with the version, as the board asks: the first bay draws
  its place, distance and radius from one hash in `Clearing.BaysOf`.
- **N8 (heading, §7.3).** The heading's picture of the code is out of date: m14 has `PlaceName`, `BiomeKind.Song`,
  letting go and fresh luck, and the song already follows `PlaceName.Biome` (`Playing.FollowSong`, `Music.For`). Step
  14 adds the song and the lines, and extends the tests that exist (`MusicTests`, `PlaceNameTests`).
- **N9 (tests 10, 27).**
  - Test 10 plans whole rings for 600 seeds.
  - Test 27 walks 200 whole worlds.

  On the two-core machine, either may take minutes. Test 27 can use a world from `TestTables` with a meadow and
  `Play.Spawning()`; test 10 can use the 12 seeds `StructureTests` uses for its shares.
