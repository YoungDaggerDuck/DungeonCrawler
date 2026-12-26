# m14-living: review 1

Reviewer: a fresh agent (Opus), not the builder. Branch `m14-living` at `b7c96ad`, base `daf206c`. Nothing in the
worktree was changed: mutations and a throwaway probe file were made, run and reverted, and `git status` is clean. The
probe's source is kept at `/tmp/work/m14-living/probe/ZzReviewProbes.cs.txt`.

## Counts

- **Must fix:** 1
- **Should fix:** 5
- **Nits:** 7

**The gravest:** `SpawningTests.CapsAndCrowdsHold` says that guardians count to a crowd, but it cannot fail on that.
A director whose crowd counts only roaming creatures passes every spawning test.

## What was run

- **The full suite** (`tools/check.sh`): 468 passed and 1 failed. The failure was `PlotTests.NoPlotTakesLong`, at
  5.46 ms against a bound of 5 ms. It is m13's timing test, and it failed with another agent's build loading the
  machine (nit N5). The builder's own run of the same commit was 469 green.
- **CI for PR 17** (run 50012575565, `b7c96ad`): Linux and Windows both succeeded. It published `sandbox-linux-x64`,
  `sandbox-win-x64`, the screenshots and the art lab.
- **Probe A: save, load and play on, with the felt lines.** This is the gap `SavingTests` leaves, since its line is
  `Biome = ""` and never reaches `FeltNear`, `Felt.At` or `Census.Lit`.
  - Set-up: seed 1, the game's own lines with rolls of 1 in 2 and no wait, `/go mossdeep`, and walking in squares.
  - It was saved and opened at 11 moments, including one with 5 chunks waiting to be made and ten with a roaming
    creature whose `FarFor` was above 0.
  - At every moment, the set of chunks after opening was the same as straight through.
  - The census after opening was equal to one counted afresh.
  - The hash at opening and on every following tick to 3,600 was equal to straight through.
  - Determinism and saving therefore hold for the director's state, the census, roaming creatures and `FarFor`.
- **Probe B: layout and covering at the windows whose scale the floor changed.** The windows were 3840 × 1080
  (world and interface now 5), 1920 × 620 (now 3), 5120 × 1440, 2560 × 1080, 640 × 360 and 1080 × 1920.
  - It checked every interface size with nothing, the bag, the chat and crafting open, and counted the name's band
    as a part.
  - No part fell outside the window, the name's band overlapped nothing, and nothing covered the player on any
    frame. The behaviour holds; only its guard is missing (S3).
- **Probe C: how often creatures come to a player standing still** (S5).
- **Mutations.** Each was built and run against the tests that guard it.

| Mutation | Result |
| --- | --- |
| Census: a light taken away is not taken off the list | caught (`CensusTests` ×2) |
| Felt: ties in strength go to the later biome | caught (`RankThenStrength…`) |
| Felt: a band's own chunk read as the window's first chunk | caught (`ABandIsFelt…`, `RankThenStrength…`) |
| Felt: with a plan, always the map | caught (`ABandIsFeltFromItsOwnChunk`) |
| `Camera.Floor` returns 1 | caught (`ViewTests`) |
| `PlaceName` hold a quarter of a second | caught (`PlaceNameTests`) |
| Group members not held to the band | caught (9a, 10) |
| Group members not held to the line's conditions | caught (9, 11, 11a, 13, 18a) |
| Home flood: a tile in no chunk closes nothing | caught (11a) |
| Group not cut to its cap | caught (12) |
| Spawns while time passes | caught (16) |
| `Plan.StructureAt` without the plot's structures | caught (13a, `SpawnCostTests`) |
| `farFor` not read back | caught (14, `SavingTests`) |
| `Keeping.Away` keeps roaming creatures | caught (14, `SavingTests`) |
| `Luck.Stirred` ignores the stir | caught (`LuckTests` ×3) |
| `--stir` not cleared after the first world | caught (27a) |
| **Crowd counts roaming creatures only** | **survives** (M1) |
| **`Beside` inverted** | **survives** (S1) |
| **Every line treated as Dark (`Lit`, `Any` lost)** | **survives** (S1) |
| **The skip's "unfelt chunk with a plan" branch dropped** | **survives** (S1) |
| **Members not held clear of other bodies** | **survives** (S1) |
| **`App.Draw` no longer sets `ShownAround`** | **survives** (S2) |
| **`PlaceName` taken out of `Layout.Covers`** | **survives** (S3) |
| **A dying roaming creature let go** | **survives** (N1) |

## Must fix

### M1. `CapsAndCrowdsHold` cannot fail on its claim that guardians count to a crowd

**Where:** `tests/Game/SpawningTests.cs:157-197`; the guarded code is `src/Game.Sim/Sim/Spawning.Places.cs:81-91`
(`Crowded`).

**What is wrong.** The test says (line 167) "Guardians: they count to a crowd and not to a cap", and stands six
guardians at (10.5…20.5, 20.5). Only the "not to a cap" half is asserted: 12 mossbacks, 6 of them roaming.

**The scenario.** Add `if (!all[i].Roaming) continue;` to `Crowded`, so that guardians no longer count to a crowd.
All 13 `SpawningTests` stay green.

**Why it cannot fail.**
- With the player at (40, 48), the band places within `CrowdReach` of the guardians are about a tenth of the band.
- Under the cap, only four mossbacks come in the 1,150 ticks.
- With seed 1's draws, none lands there. With the real code none could, so the test passes either way.

This is decision 0062's "the crowd counts every creature, guardians too, so the director never piles creatures onto
a structure's own". It is the rule that keeps the director from crowding barrows and warrens, and it is unguarded.

**Fix.** Add a test case that can only pass if guardians count:
- A small dark cave whose only open tiles in the band all lie within 12 tiles of two guardians (not roaming).
- A line with `Crowd = 2`, a roll of 1 and no wait.
- Over a few hundred beats nothing comes, and places are tried (`Tried > 0`).
- Then let the guardians go, and one comes within a few beats.

## Should fix

### S1. Four conditions the director checks are guarded by no test

**Where:**
- `Spawning.Places.cs:63` (`Beside`) and 72-78.
- `Spawning.Places.cs:64` (`SpawnLight.Lit`, `Any`).
- `Spawning.cs:147-151` (`FeltNear`: a chunk with nothing felt, in a world with a plan, leaves every biome possible).
- `Spawning.Group.cs:80` (members "with no body on it", the `Standable` part).

**What is wrong.** Each of these was mutated, and every test still passed (`Spawning Luck Saving Felt Life Walk
SpawnTable`):
- inverting `Beside`;
- making every line Dark;
- dropping the `Array.Fill(near, true)` branch;
- replacing the members' `Standable` with `!Body.Blocked`.

No line in any test table sets `Beside` or `Light`. No test plays a beat where a chunk in the band has nothing felt.
No test brings a group beside creatures already there.

**The scenario.** m15 or a content change adds a line such as "a glowworm, `Light = Lit`, `Beside = "mossrock-wall"`".
It ships with both conditions upside down, and nothing says so. Or a test table (or, later, a player's digging) leaves
the chunks round the player unfelt, so the map decides. The skip then never lets the map's biome line be tried, and
nothing ever comes there. Decision 0062 lists all four as rules of the director.

**Fix.** Add to `SpawningTests`:
- a `Beside = "stone-wall"` line in a cave where some floor tiles border stone and some do not;
- a `Lit` line beside a torch (comes only on `Census.Lit` tiles), and an `Any` line (both);
- a world from a plan with test tables whose felt lines are never reached, so the map decides: a line of the map's
  biome still brings creatures, and its beats draw;
- a group of five brought next to standing guardians, where no member overlaps a body.

### S2. The dark past 28 tiles is untested on the window's own path

**Where:** `src/Game.Client/Program/App.cs:199` (`world.ShownAround = (scene.PlayerX, scene.PlayerY);`).

**What is wrong.** This one line is what makes the world dark past 28 tiles in the real game. The tests set
`ShownAround` themselves: `WindowShots.cs:29` by copying it, and `ViewFilmTests.cs:41` by hand. `ViewTests` checks
`ShownOn`'s rectangle arithmetic, not the window. With the line deleted, Luck, Options, Cover, InterfaceCost,
`ViewTests`, Title and `SavedWindow` all stay green.

**The scenario.** A later change to `App.Draw` (m11's sound merge, say) loses the line. At 3840 × 1080, or 5120 ×
1440, with the bag open, the window again shows the world 39 to 43 tiles from the player, past the band's inner edge
of 30. Creatures are then seen to appear, which is the owner's "so gameplay is similar in different screens" broken.
No test fails.

**Fix.** Set it in one place that both the window and the films go through: `Playing` (for example in `Compose`, or
a `Playing.DrawWorld(WorldRenderer, …)` used by `App` and `WindowShots`). Or have `WorldRenderer` take the place as a
parameter of `Draw`, so a caller cannot forget it. `ViewFilmTests` and `SpawnFilmTests` then test the real path.

### S3. The name's band is in `Layout.Covers` but not in `Layout.Parts`, so neither `CoverTests` nor `LayoutTests` see it

**Where:**
- `src/Game.Client/Ui/Layout.Spots.cs:87-130` (`Parts`).
- `src/Game.Client/Ui/Layout.World.cs:22`.
- `docs/work/m14-living/progress.md:90` says "`CoverTests` with the name's band".
- Plan test 22: "`CoverTests`: it covers no player".

**What is wrong.**
- `CoverTests` and `LayoutTests` iterate `Layout.Parts`, and `Parts` never yields `PlaceName`.
- Removing `PlaceName.Intersects(r)` from `Covers` leaves `CoverTests` green.
- No test checks that the band lies inside the window or overlaps neither the hearts nor the notes. Probe B found
  that it does not today.
- Neither test's list of windows holds 3840 × 1080 or 1920 × 620. The camera's floor changed both: the interface goes
  from 4 to 5 and from 2 to 3.

**Fix.**
- Yield `("place name", PlaceName, null)` from `Parts`. CLAUDE.md says a new window is named in `Layout.Covers`; it
  should be named among the parts too.
- Add 3840 × 1080 and 1920 × 620 to `CoverTests.Windows` and `LayoutTests.Windows`.
- Correct the progress line.

### S4. About twenty window tests now draw luck from the operating system, so they no longer play the same every run

**Where:**
- The defaults: `App.cs:123` (`entropy ?? Entropy.Fresh`) and `Running.cs:76`.
- The callers that give no `--exact` and no entropy:
  - `SavedWindowTests` (lines 61, 122, 138, 146, 200, 218, 296, 335, 361);
  - `SavingPicturesTests` (190, 197);
  - `SaveRecoveryTests:257`;
  - `TitleDriver.Start` (default `exact: false`, used by most `TitleTests` and by `VersionTests:70, 78`);
  - `TitleTests:299` and `InterfaceCostTests:102`.

**What is wrong.** Each of these opens or begins a world with 32 fresh bits from `RandomNumberGenerator`. For
example, `SavedWindowTests.TheWorldIsSavedEveryFortyFiveSecondsOfPlay` plays 46 s in a world whose chance differs
every run: the chamber's mossback wanders differently, and the stir is said only to the console.

No assertion depends on chance today. But CLAUDE.md's "`App.Open` takes the seed a new world gets, so a test plays
the same world every time", and the guide's §8.2 "Tests pass a seeded one, so a test plays out the same every time",
no longer hold for them.

**The scenario.** The next test of this kind that fights, or that runs past two minutes, fails one CI run in N. The
failure cannot be replayed, because the stir it had is not kept by the test.

**Fix.** Give the test helpers a fixed entropy function by default:
- `TitleDriver.Start(…, entropy: () => 0)` and `SavedWindowTests.With`;
- or pass `--exact`, which is what those tests mean.

Only `LuckTests` should use stirs, and always explicit ones.

### S5. `owner.md` gives the first area's rate from an earlier build, and no rate for a player standing still

**Where:** `docs/work/m14-living/owner.md:16-21`.

**What is wrong.** The first area's "about one every 1–2 minutes" after the calm comes "on an earlier measure", from
the plan review's box, which this build no longer has. The walk's rates (mossdeep 1.5 a minute, cinderways 3.5) were
measured while teleport-walking, where creatures fall behind and are let go. They say nothing of the cap that a player
standing still runs into, which is how the owner will first meet it.

**Measured on this build** (probe C, standing still, the game's tables):

| Where | Seed 1 | Seed 42 |
| --- | --- | --- |
| The start, 10 min | arrivals at 265, 273, 286 and 591 s | arrivals at 175, 306 and 562 s |
| Mossdeep, 5 min | 61, 135, 151, 151, 205, 206 s, then at its cap of 6 | 43, 43, 54, 70, 70, 117 s |
| Cinderways, 5 min | 17, 39, 52, 67, 91 s | 10, 16, 219 s |

So after the calm, the first area's first creature comes 1 to 2.5 minutes later, then about one every 2 to 4
minutes. It fills to its cap of 3, and a player who stays still meets nothing more until they kill or leave those
three.

**Fix.** Print a standing-still measure beside the walk's (a test that asserts nothing, as the walk does), and give
the owner both in `owner.md`, with what the caps do to a player who stays put.

## Nits

### N1. A dying roaming creature in the unstepped ring is never let go

**Where:** `Spawning.LetGo.cs:121` (`|| !mob.Alive`).

The guard is untested: the mutation survives. It can also strand a creature:
- `Mobs.Step` skips creatures outside `Keeping.Active`, so one killed and then left in the ring at five chunks never
  finishes dying.
- `LetGoFar` never lets a dying creature go, so it counts to `Most` and to its cap until its chunk is put away.
- Scenario: kill a roaming creature and `/go` about 80 tiles away within 0.35 s.

Since its drop came at its first dying step, letting a dying creature go too is harmless and simpler. Or test the
guard.

### N2. A garbled sentence in the structure guide

**Where:** `docs/structure.md:427`.

The sentence reads "…counted from the tiles round it, is what happens at run time reads (below)". It wants something
like "is what is read at run time (below)".

### N3. The dark's edge in `views.png`

In the 21:9 and 32:9 rows with the bag open, it is a straight vertical cut, and it runs through lit floor. With three
art pixels of gloom it reads as a curtain more than as darkness. It is the owner's to judge, and `owner.md` asks. Make
sure the pull request shows this frame large, not only the scaled sheet.

### N4. `arrive-film.png` tells its story weakly, and its test claims more than it checks

- The first two frames are nearly the same.
- The mossback is clearly seen only in the last frame.
- Nothing shows where it came from. A small caption on each frame (the creature's distance, "out of sight") would let
  the owner read "it came 32 tiles off, unseen".
- The header of `SpawnFilmTests` says "the frame it came in shows nothing new". The test checks only that the
  creature's middle is off the window.

### N5. `PlotTests.NoPlotTakesLong` (m13's) is a wall-clock bound

It failed once here under load (5.46 ms against 5 ms). It is not this milestone's code; pass it to whoever fixes
m13. "Nothing should flake on a slow two-core machine."

### N6. Two floods with kept buffers in one system

`Spawning.Home.cs:121-152` and `Spawning.Group.cs:52-74` have the same shape: stamps, a queue, and four neighbours
by the same nested conditional expressions. One small helper could serve both. This is minor.

### N7. The renderer still lights and draws the world it then paints over

**Where:** `WorldRenderer.Darken`.

At 5120 × 1440 with the bag open, about 35 % of the window is dark. Its tiles, light and figures are still worked out
and drawn under the dark. Clipping the drawn tile range to `ShownOn` would save it. This is a cost, not a bug.

## What was checked and holds

**The owner's words.**
- Creatures come at random by felt biome and rules, from a table. Generation keeps only chambers' creatures and
  guardians.
- The stir comes from the operating system through the window and is recorded three ways. It is skipped with
  `--exact` and by every opening through `SavedGame` or `NewGame` without one.
- It never reaches generation: `LuckTests` checks chunks made after a stirred opening against `ChunkGen.Make`, and
  generation draws only from the plan's generators.
- Spawns come in a band of tiles from the player, the same on every window.
- Nothing spreads.

**Determinism and saving.**
- `Roaming` and `FarFor` are saved with defaults and hashed.
- The director keeps no state but counters and buffers.
- Probe A holds with the felt lines, chunks waiting to be made, and roaming creatures counting toward being let go.
- The census after opening equals a fresh count.

**The director.**
- It never spawns inside the band's inner edge, in walls, or in a lit closed home (tests and mutations).
- A beat tries at most 3 places and floods at most once (counted). A beat no line can pass draws nothing. The first
  area's two minutes draw nothing at the start.
- Group members pass the band, `Standable` and the line's tile conditions, apart from the gap in S1.

**Letting go.**
- Guardians and `/spawn`'s creatures are never roaming.
- Roaming creatures go with their chunk in `Keeping.Away`, so a chunk brought back holds no duplicate.
- A creature in a fight is within 8 tiles, so it cannot be past 48 or in a chunk put away.

**Version 40.**
- The golden hashes are pinned again, and the golden text files are unchanged.
- Older worlds are refused (decision 0050).
- Kept chunks of version 40 hold only guardians.

**The view.**
- The floor gives 4:3 and 16:9 their old scales.
- 21:9 and 32:9 are dark only with the bag open. The dark is relative to where the player is drawn, so camera lag and
  leads are covered.
- A creature's figure 30 tiles off stays at least half a tile beyond the edge.
- `CoverTests` and `InterfaceCostTests` pass.

**The rules.**
- Layers are kept (`Game.Sim` names no client).
- There are no changing statics.
- Content names everything by string and is resolved once, with refusals.
- Every new file opens with prose, and the partial files are by subject.
- There is no `Sin`, `Cos` or `Pow` in the new simulation code.
