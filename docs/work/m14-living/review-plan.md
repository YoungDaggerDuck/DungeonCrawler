# Review of `docs/work/m14-living/plan.md` (m14-living and m15-growing), before building

Reviewer: a fresh agent, read-only. Read: CLAUDE.md, `docs/work/process.md`, both briefs, the plan, `docs/structure.md`,
guide §2, §7, §8 and §11, decisions 0024–0026 and 0045–0051 (m12's worktree), and the code the plan names in
`/home/claude/dc-m12-world` at `99704b4`. I re-read `/home/claude/dc-m13-structures` as it stands now: `43ca42d`, step 3,
generation version 22, with `BiomeRule.Native` committed (`7a3d0b3`) and `Plan.PlacedIn` and `Plots` built. Nothing in
a repository was changed or built. Two probes were built from a copy of m12's `Engine.Core` and `Game.Sim` under
`/tmp/work/m14-living/probe/`. The felt probe was run again on a copy of m13 at version 22
(`/tmp/work/m14-living/probe13/`), with the same result:

- `Felt/Program.cs`: the plan's felt table (§3.2) and rule (§3.3) over every generated chunk within 23 chunks of the
  centre, seeds 1, 42 and 7.
- `Rate/Program.cs`: the plan's spawn table (§4.1) and beat (§4.2) over generated chunks, giving spawns per second of
  play by biome. It leaves out caps, crowds, homes and walls between a light and a place, so it overstates a little.

## Counts

- **Must fix: 2**
- **Should fix: 10**
- **Nits: 15**

S7 is kept below under its number, so that later answers can cite it. m13 now does what it asked, so it is counted as
a nit.

Gravest: §4.2 step 6 places a group's other creatures on any open tile within 2 of the place. It does not check walls, light, home, ground or the view box, so a creature can appear through a one-tile wall inside a lit home, or on the screen.

---

## Must fix

### M1. A group's other members skip every rule but "open" (§4.2 step 6; tests 10, 11, 13)

**What is wrong.** Step 6 puts each other member "on a tile within `GroupReach` that passes step 3". Step 3 checks only
that the chunk is in the world, the tile is open, and no body covers it. A member's tile is never checked for:
- reachability from the place (it may be through a wall);
- the home flood (step 5 runs once, for the place);
- darkness (`Census.Lit`);
- the rule's ground and felt biome;
- the view box.

**Scenario.** The mossdeep line has groups of 1–2. The player has a lit room with walls one tile thick. A place 1 tile
outside the east wall is dark, because the wall blocks the torch's line in `Census.Lit`. The flood from it does not
close, so it is not a home. The rule wins. The second member is drawn from the open tiles within 2, and those include
the room's floor 2 tiles west, through the wall. A mossback stands in the lit home, on a lit tile.

Again: the place is at dx = 29, which passes. A member at dx = 27 is inside the 28 × 18 box, on the screen. This breaks
the plan's own invariant (test 10) and the brief's "never on the player's screen or in a lit, walled-in home". It
would make test 10 fail on some seeds, or pass only because groups are rare.

**Fix.**
- A member's tile must be reached from the place over 4-connected open tiles within `GroupReach`: a flood of at most
  25 tiles. Then it shares the place's home result.
- It must pass steps 3 and 4's per-tile conditions: ground, `Lit`, felt biome, and outside the view box.
- Tests 10 and 11 should run a test table with `GroupLeast = GroupMost = 5`, beside walls one tile thick, so that a
  member through a wall or inside the box is certain to be tried.

### M2. Region format 2 meets format-1 records on the write path, and loses chunks (§6.1, test 32, m15 step 1)

**What is wrong.** §6.1 says "A format-1 file is read as format 2 with no timers", and names `ChunkRecord`, `RegionFile`
and `SaveJob`. But a record is opaque bytes in `RegionData`, which carries no format. Records reach a new file by two
paths in `Saving.Write`:
- copied as they are when `before.Names.AsToday`;
- `ChunkRecord.Recode` (Unpack, then Pack) when the names differ.

Neither path knows the record's format. m15 keeps generation version 40, so an m14 world opens in an m15 build
(decision 0050), and the owner plays CI builds.

**Scenario.**
1. The owner's m14 world has region files of format 1, with the names of m14's tiles.
2. In m15 they cut roots in chunk A, and the next save rewrites region R(A).
3. m15 has four more tiles, so `AsToday` is false. Every other chunk of R(A) goes through `Recode` → `Unpack`.
4. `Unpack` parses the format-1 bytes as format 2. It reads the "things" length varint as the timer count, and then
   either:
   - throws `InvalidDataException`: `Saving.Write` puts the chunk in `lost`, and it is left out of the new file; or
   - misreads it.
5. The chunks the owner built in are made again from the seed when next visited.

The same corruption follows wherever the names do match today's. A format-1 record copied byte for byte into a file
stamped format 2 cannot be read. Test 32's hand-made file is likely written with today's names, so it only exercises
opening, never rewriting.

**Fix.** Pick one:
- `RegionFile.Read` turns every format-1 record into format 2 as it reads: a zero timer count after the layers. Then
  every `RegionData`, `Unpack`, `Recode` and the copy path only ever see format 2.
- `RegionData` carries `Format`, and `Saving.Write` recodes, rather than copies, any record not of today's format.
- Or m15 raises the version to 41 and refuses m14 worlds outright. That is simplest, and 0050 allows it.

Add a test: a format-1 region of today's names, and one of older names, each with several chunks. Change one chunk,
save, and open again. Every other chunk comes back tile for tile. Name `RegionData`, `Saving.Write` and `Recode` in
m15 step 1's file list.

---

## Should fix

### S1. The bands are never felt, the fallback almost never applies, and test 4 cannot pass (§3.2–3.3, test 4, §3.5)

**What is wrong.** The rimstone band is 20 tiles wide (96–116, warped ±8), and the felt window is 48 tiles. Counting the
ground under walls doubles every solid tile. So the band's window always holds enough hollows rock (earth and stone)
or ring rock to pass 900, 480 or 600. Probe, `Felt/Program.cs`:

| Seed | Band chunks felt (hollows / mossdeep / cinderways / fallback) | Band at r = 106, 120 bearings, felt as rimstone | Band's `MiddleOf` | Great-wall chunks felt as a ring biome |
| --- | --- | --- | --- | --- |
| 1 | 18 / 25 / 15 / 0 | 0 | mossdeep (scores 1279 / 534 / 0) | 105 |
| 42 | 16 / 24 / 14 / 0 | 0 | cinderways | 105 |
| 7 | 14 / 22 / 17 / 0 | 0 | hollows | 107 |

Run again on m13 at version 22, the band is still felt as rimstone at none of the 120 bearings, for every seed. Seed
1's band middle scores 1292 / 521 / 0.

So test 4's "the rimstone band is felt as rimstone" is false for the plan's own table. Standing in the band, the place
name (§3.5) and the song say "Clay Hollows" or "Mossdeep". The great wall's face reads as the ring biome beside it
(7–8 % of its chunks). Test 3 does hold: the probe finds every standable biome's middle felt as itself, for seeds 1,
42 and 7.

**Fix.** Give every biome a felt line, bands included: rimstone-wall and rimstone-ground for the band, deeprock for the
great wall, with thresholds and ranks chosen so that a band's own middle is felt as itself. Or rule that a band is felt
from its own tiles before any rank. Then "nothing felt" means truly nothing, and test 4 tests a rule rather than an
accident. Pin these numbers with a probe such as this one, and say what the owner will see in the band.

### S2. "Every test opens as before" is false for the window's path, and nothing tests that the window stirs (§5; tests 24–28)

**What is wrong.**
- `App` passes `Entropy.Fresh()` unless `--exact` is given. The title's Continue goes through `App.Open`
  (`Running.Continue`), and its New world goes through `SavedGame.Begin` (`Running.Begin`).
- These tests compare a session's hash, which includes `Random.State`, across a reopening through that path:
  - `SavedWindowTests.TheGameGoesOnWithTheWorldPlayedLast`: "And it is the world as it was when the window closed";
  - `SavingPicturesTests.TheSamePlaceBeforeClosingAndAfterOpeningAgainIsTheSamePicture`: a hash, then one step and
    `Pixels.Same`, where a mob's wander draws chance;
  - `TitleTests` line 126: "The very world that was left".
- With the stir they fail. The picture test might pass sometimes, which is a flake.
- Tests 24–28 test `SavedGame` with a stir given, and `Options`. None proves that the window path stirs by default,
  records the stir, and logs it. So the owner's confirmed feature could be off unnoticed.

**Fix.**
- List those tests in step 8, giving each `--exact` (or making its hash leave chance out, where the point is the
  world).
- Add `LuckTests.TheWindowStirsEachOpeningAndSaysSo`: `App.Open` twice on one save with no `--exact` gives two random
  states, each recorded in the next `stirs`. Give `App` an injectable entropy function, so the test is not left to
  chance.
- Name `Running.Begin` beside `App` as a place the stir is passed.

### S3. The saving test cannot see a spawn or a let-go with the game's table; the walk test's spawns hang on tuning (§4.5; tests 18, 19, 44)

**What is wrong.** `SavedLoadedAndPlayedOnIsPlayedStraightThrough` runs `RunTicks = 3300`, which is 55 s, on
`NewGame.Start(1)`. The hollows line needs `Clock ≥ 120 s`. The probe gives one spawn per 76–127 s of play in the
first area after that, and a let-go needs 20 s past 48 tiles. So test 18's new "at least one spawn and one creature
let go" cannot hold. The builder must then do one of these:
- lengthen a test that is played six times over, to well past 10,000 ticks;
- loosen it;
- tune the owner's numbers to suit it.

Test 19's "at least one spawn in mossdeep and one in cinderways" hangs on the same rates: about one per 30 s in
mossdeep and one per 21–24 s in cinderways. It is deterministic, but it breaks the first time the owner turns a
number.

Test 44 (m15) has the same trouble: within 55 s no growth comes due (2 min at the least), so no timer fires after a
load.

There is a further snag. `WorldJson.Read` makes `new Plan(seed)` with the game's tables, so a test cannot carry test
tables across a save and an open today.

**Fix.** Add a way to open with given tables (`SavedGame.Open(…, WorldTables? tables)`, for tests), and run test 18
and test 44 on a test table:
- a spawn line with `OneIn` 1, `After` 0 and `Cap` 2;
- a growth line of a few seconds.

Keep one walk with the game's tables, but have it assert only what tuning cannot break: every spawn outside the box,
and the cost bounds.

### S4. The view box is not the view on wide windows, or with the bag open (§4.2, risk 2, §15)

**What is wrong.**
- There is no zoom in the game. `Camera.ZoomSteps` is never set, so the risk named in the plan is not the one that
  matters.
- The scale is `S = round(min(h/250, w/330))`, so on a wide window it is set by the height:
  - 3840 × 1080 (a 32:9 monitor): S = 4, which shows 60 tiles across, 30 each side;
  - a window dragged to 1920 × 620: S = 2, again 30 each side.

  Both are beyond the box's 28.
- With the bag open, the camera puts the player in the middle of the strip left of the inventory (`Layout.Free`). The
  world to the right of the panels then reaches about 5/6 of the width from the player. At 3440 × 1440 that is
  about 29 tiles, by an estimate from `Layout.Bag.cs`.

**Scenario.** A player on a 32:9 monitor sees a mossback pop into being 29 tiles to their right.

**Fix.** The simulation must not ask the window, but the client can keep within what the simulation assumes. Give the
camera a floor on its scale, so that the farthest point shown from the player, lead included, stays at least two
tiles inside `Spawning.ViewHalfWidth` and `ViewHalfHeight`. Those are public constants, which the client may read.
Add a client test over window sizes from 4:3 to 32:9 and the minimum height, with each window open, that the view
stays inside the box. Then the owner is left to judge only what is truly theirs.

### S5. Roaming creatures in the outer ring are neither counted nor let go (§4.2 step 1, §4.4)

**What is wrong.**
- `Most` and `Cap` count roaming creatures "in the active area" (chunk distance ≤ 4).
- `FarFor` grows only for creatures that are stepped (also ≤ 4).
- A roaming creature in ring 5 is loaded, but it is not counted, does not age and is not let go. It goes only when its
  chunk is put away (ring 6 and beyond).

**Scenario.** A player mines back and forth over two or three chunks. Creatures the director brought drift into ring 5
as the player leaves, and freeze there, saved in `world.json`. The director, not seeing them, brings `Most` more. On
the way back, a crowd above `Most` comes into play at once.

**Fix.** Count `Most` and `Cap` over every roaming creature in the world. Let `FarFor` and the let-go walk cover every
roaming creature in the world, which needs no stepping. Test 14 should add: one frozen in ring 5 is let go after 20 s.

### S6. A home of more than 300 tiles is not a home (§4.2 step 5)

**What is wrong.** The flood stops at `HomeMost` (300) and then calls the place "not closed". A lit room 18 × 18 inside
is 324 tiles, and players build larger. Dark corners of such a home take spawns, against the brief's "never … in a
lit, walled-in home".

**Fix.** Raise the bound: 1,024 is still one small flood a beat, with kept buffers, and allocates nothing. Or test from
the home's side: flood from each lit object the player placed, cached and dropped on `TileChanged`. Say that the
flood is 4-connected, as bodies move, so a gap between two walls that meet only at their corners does not leak. Add a
test with a lit home of about 400 tiles.

### S7. `Plan.PlacedIn` must be pure, not "what the plot cache holds" (§4.2 step 4, §10). Now counted as a nit.

**Settled by m13.** At step 3, `Plan.PlacedIn` plans every plot it touches when first asked (`Plots.At`). It is a pure
function of the seed and the plot, and an empty cache after an open cannot change a rule's condition.

**What is left.** In the m15 plan, say:
- whether "inside a placement" means its rectangle (what `PlacedIn` gives) or its laid tiles;
- that `PlacedIn` allocates a list a call, and may plan a plot that is not yet planned. A chunk brought back from a
  region file was never made, so its plots may be unplanned after an open. Count that in `SpawnCostTests`.

Keep one test of a structure line across a save and an open (`ForgetPlots` is its seam).

### S8. The director draws chance every beat even when no rule could pass (§4.2 steps 1–2, §4.3, risk 1)

**What is wrong.**
- Each beat draws 2 numbers a try, up to 6, before any rule is asked. That holds in the first area during the 120 s
  of calm, when the only line there cannot pass.
- So from tick 7, every `Hands` and `NewGame` script has its fights, wanders and drops drawn from a shifted stream.
- Risk 1 speaks only of creatures coming. The churn of numbers pinned to chance, such as a hit count, damage, or a
  wander in a picture, is not counted, and the builder is told only to make scripts quiet.

**Fix.** Before drawing a place, skip the beat (and draw nothing) when no line can pass on the state alone: the clock
under every line's `After`, or every line's cap full. Have the builder list in `progress.md` every test whose numbers
moved. Optionally, give the director a generator of its own, saved, hashed and stirred with the session's, so that it
never moves other systems' chance. That needs a decision, since the guide says one `Random`.

### S9. m15: a chunk brought back is stale during its return tick (§2 tick order, §6.3, §9)

**What is wrong.**
- `Growth.Step` comes after `Orders`, `Player.Step` and `Mobs.Step`.
- A chunk put away is brought back in `Generation.Step`. Its overdue timers fire only at the tick's end.
- Normal walking never brings back a chunk within reach: everything within 5 chunks stays loaded.
- But `/go`, waking at the start after dying, and any jump bring back the 3 × 3 round the player. That tick's
  `Orders` and `Player.Step` see the old tiles.

**Scenario.** The player is struck dead and wakes in the start room, whose chunk had been put away with a stump due 3
minutes ago. In the same tick, a held swing strikes that tile. Health 1 clears it for good, though near play would
have struck roots (health 40, 2–3 wood). "Exact, near or away" fails.

**Fix.** Step `Growth` right after `Keeping` ("the world is there, and up to date, before anything happens in it"), or
fire a returning chunk's due timers as `Keeping.BringBack` puts it in. Test this with a script that dies or `/go`es
and strikes on the first tick.

### S10. m15: the growth table is checked as a static, but its tests need test tables (§6.2, m15 step 2)

**What is wrong.** §6.2 has `Growths` "checked once (start-up)", but tests 34–38 run "on hand-made worlds with a test
table". Test 38 wants bad tables refused with sentences. A static table cannot be swapped per session, and a static
check that throws ends in a `TypeInitializationException`.

**Fix.** Do as for spawns. Put `Growths` in `WorldTables`, and let a per-session `GrowthRules` resolve and refuse it with
a sentence. `PlayTests.EveryNameInTheTablesIsAnswered` should read it.

### S11. The stir is kept only by the next save (§5, risk 5)

**What is wrong.** The stir reaches `world.json` only at the next save, which comes at most 45 s later. A crash before
then (the case a replay is most wanted for) leaves it only in a console that a desktop launch does not keep.

**Fix.** At opening, before the first tick, append `{save, tick, stir}` to a small file in the world's folder,
`luck.txt`. It is not part of a save, so it cannot tear one. Or begin the first save at once.

---

## Nits

- **N1 (§4.1, §4.2 step 4).** Say whether `Cap` and `Crowd` count guardians.
  - m13's barrows put mossback guardians in mossdeep. If they count toward `Cap` (6), roaming spawns starve near
    structures.
  - Suggest: `Cap` and `Most` count roaming creatures only, and `Crowd` counts all.
- **N2 (§3.1, §8).** A chunk has four layers, so the census reads 1,024 tiles, not 768. Reuse the per-chunk count arrays
  of chunks that leave, so that walking makes none.
- **N3 (§3.3).** At a ring-3 spawn place, the 3 × 3 window reaches ring 4, which is loaded only if history made it.
  This is deterministic, since the loaded list is saved, but it is "a function of the chunks loaded", not of the
  tiles. Say so in 0060.
- **N4 (§6.5, §8).** The catch-up bound is per chunk (1,024). On a jump or an opening up to 49 chunks return in one
  tick. Give a per-tick bound, or a number found by a test.
- **N5 (§6.2, §3.4).** Two checks are missing:
  - the growth check should say a line's own `Tile` never blocks, as §6.4 says;
  - `Census.Lit` relies on `LitShare × reach < 16`, which a table check should hold.
- **N6 (§4.6).**
  - Each merge of an m13 fix that changes generation makes m14 take 41, 42, …
  - `GenTests.PinnedAt` and its `HowToPin` text change with 40.
  - 0062 amends 0050's ranges, capping m13 at 39.
- **N7 (§3.2, §10).** `Native` is in no table.
  - m13 resolves `BiomeRule.Native` from `life[0]` in `BiomeRules` alone, which is the one line the plan expected.
  - When `Life` goes, `BiomeKind.Native` must name mossback and cinderback for the two ring biomes, or every `C` empties.
  - Hollows has none. Say so, or give it one. No structure has a `C` yet; the shrine has none.
- **N8 (§6.2).** `CreatureKind.DropsUpTo` draws even at 1 (`Die.cs`: `1 + Below(max(1, …))`), while tiles "draw only
  when there is a range". This is one idea done two ways: lift it into one helper.
- **N9 (test 17).** "Ring chunks are made with no creatures" is false where an m13 structure stands. Say "no creature
  but a structure's".
- **N10 (§4.2 steps 3–6).** Three points:
  - "Flood at most once a beat" leaves the other tries after a failed flood unsaid: end the beat.
  - The place is checked as a tile. A future creature wider than a tile needs `Body.Overlaps` there.
  - Specify that the flood is 4-connected (see S6).
- **N11 (§5).** `Running.Begin` (the title's New world) calls `SavedGame.Begin` itself, so it, as well as `App`, must
  pass the stir. It also needs a way into `NewGame.Start`, whose `Random` is fixed by its constructor.
- **N12 (§11).** m14 steps 4 and 5 are each well over an hour:
  - step 4: the director, home flood, groups and seven tests;
  - step 5: roaming, let-go, saving and hashing, retiring life rules, version 40, quieting the suite.

  Split each in two.
- **N13 (§4.4).** `LetGoBeyond` (48) is far past `Notices` (8), so `Sees` is never true there. Drop it, or say why.
  Count `FarFor` in ticks (an integer), as the codebase's waits are.
- **N14 (tests).** Two tests are too weak as written:
  - Test 16 needs a line that would otherwise come at once (`OneIn` 1), or it passes trivially.
  - Test 3 still passes if `Felt.At` always falls back to the map; only test 5 catches that, so say so beside it.

---

## Checked and found sound

- **Census plumbing.** Nothing writes a chunk's tile arrays after `AddChunk` except through `SetTile`. Generation,
  `TextMap` and loading write before the chunk is added. `SetTile` has two callers, `Building` and `Digging`.
- **What the census hears.** `ChunkAdded`, `ChunkRemoved` and `TileChanged` cover putting away, bringing back and
  opening, so "kept equals counted afresh" can hold, and test 1 can fail.
- **The stir cannot reach generation.** No file in `Gen/`, `Generation` or `Keeping` reads the session's `Random`. Its
  only readers are `Drops`, `Fighting` and the creature states.
- **The stir function.** `Hash.Bits(state, stir, salt)` is one-to-one in the state for a fixed stir, and Mulberry32 has
  no bad states.
- **The director's draws.** Their count is fixed by saved state, with "quiet" set on both sides. With `Roaming` and
  `FarFor` saved and hashed, and `PlacedIn` pure as m13 now builds it, exact mode keeps "saved, loaded and played on
  equals straight through".
- **Letting roaming creatures go at `Keeping.Away`** suits 0026's own foresight, and shrinks what region files hold.
- **Version 40** is sound under 0050:
  - creatures put at making change;
  - the tiles do not, so the golden hashes stay;
  - old worlds are refused, untouched.
- **m15's due ticks.**
  - The integer arithmetic cannot overflow: a span of at most a day, times 2³², is under 2⁶⁴.
  - A chain is at most 4 lines, so a long absence costs no more.
  - Each timer changes with its tile through `SetTile`, so `Regions` marks the chunk changed and nothing new is
    written for leaving.
  - The case against a chunk stamp is right.
- **The place cannot be in a wall.** A creature of radius 0.375 at a tile's middle fits inside that tile.
- **The fallback is sound where it applies.** A felt biome falls back to the map only where nothing is felt, and the
  probe confirms each standable biome's middle is felt as itself (test 3).
- **Spawn rates,** for the owner (probe, no caps):

  | Place | One spawn every |
  | --- | --- |
  | First area, after the 2 minutes | 76–127 s |
  | Mossdeep | ~30 s |
  | Cinderways | 21–24 s |

  So nothing starves, though the first area is very quiet.
