# m13-structures: review 2 (the fix round)

Reviewer of review 1. This round reads `git diff daf206c..d622343` against `answers-1.md`.

M1 is now judged by the owner's rule of 17 December 2026:
- every structure and gate is reached by walking and by digging only what the player's pick breaks;
- nothing undiggable stands in the way, except a gate's seal;
- every door has a clearing, and there is open ground round each structure.

**Counts: 0 must fix, 2 should fix, 5 nits.** Every finding of review 1 is closed. N2 and N7 are closed as answered.

## What I ran

**The full suite.** `tools/check.sh` at `d622343` passed: **437 passed, 0 failed**, in 3 min 26 s (2 min 9 s before).
- `ReachTests` took 54 s of that.
- CI run 50013654697 on `d622343` is green on Linux and Windows. There `ReachTests` took 15.7 s and 24.9 s, and the
  plot timing's 99th percentile was 0.10 ms and 0.16 ms.

**Probes** in `/tmp/work/m13-structures/probe2/`, built against the new `Game.Sim.dll`:

- **`walk`, seeds 4–400, whole worlds**, searched digging at a cost as `ReachTests` does. **0 failures.**
  - With the seals whole: every first-area structure and gate hall is reached, and no ring tile is, even digging.
  - With the seals broken: every ring structure, every `C` and both gates' ends are reached.
  - Every seal is in the band. No plot reaches past `Plots.Reach`. Every structure is laid as its letters say.
  - **All 10,340 structures are reached on foot**, with 0 tiles dug, and all 56,034 hollows too.
  - Of 117,376 plot doors, 12 are left to the pick, which the rule allows.
  - Before the fix, the same seeds had 46 ring structures, 5 gate halls and 159 hollows out of reach.
- **`plots`, seeds 1–300, from the plan alone.** No passage's centre line crosses:
  - a structure's wall;
  - the band;
  - the great wall;
  - the first area's closing edge.

  Before the fix, 378 and 1,324 such crossings came in every 100 seeds.
- **`gates`, 140,000 seeds**: 1–100,000, −30,000 to 0, and the last 10,000 below `int.MaxValue`.
  - Two gates in every world, and no plan refused.
  - The nearest pair is **121.21°** apart.
  - Every seal is in the band (radius ≥ 96.51), and every hall within 95.6 tiles.
  - No way out comes near the start room or the great wall.
- **`order`, seeds 1–8.** Each chunk was made in reading order, and again by a second plan:
  - that plan's plots were asked in a shuffled order;
  - the chunks were made in a shuffled order;
  - the cache was forgotten along the way.

  **0 of 15,488 chunks differ**, in tiles or in `Life.In`.

**Mutations of my own**, in a copy of the worktree detached from git (since deleted). Each new test fails without its
fix:

| Mutation | Result |
| --- | --- |
| First-area passages allowed into the closing edge | `ReachTests` fails ("Seed 19: the passage (−48, 50) … is walked end to end") |
| A plot's passages not asked for ground | `ReachTests` fails |
| No open ground round first-area structures | `ReachTests` fails: the least share falls to 0.12, against 0.15 required |
| A plot structure placed without its door's clearing fitting | `ReachTests` fails ("Seed 8: the shrine at (295, 91): before its door (303, 95) is its clearing") |

The builder's logs in `/tmp/work/m13-structures/mut/*.log` show the rest failing as `answers-1.md` says:
- planning ahead;
- the margin;
- the turn sweep;
- key ways;
- the gate's floor and the barrow's floor;
- too large;
- `KeyDoorPast`;
- `held`;
- seek;
- the diagonal step.

## Review 1, finding by finding

- **M1: closed.** The fix is at the root:
  - `Joining.Join` takes only passages that can be walked, and the fallback is gone.
  - `Plan.PassageOpens` keeps passages out of the closing edge and the band.
  - A plot's passages keep to ground plots plan.
  - The probes above, over twice the tests' seeds, find nothing.
  - The false sentences are gone.
- **M2: closed.**
  - The route uses a plan of its own.
  - `Generation.PlannedInTurn` is held to 0; the run prints "87 in all, 0 by a chunk in its turn".
  - `PlotsPerTick = 0` fails it.
- **S1: closed for the flake it was**, a single sample taken away mid-plot. What is left of it, and the lead's
  question, is S8.
- **S2: closed.** `KeyMargin` is 1,700, tested against the worst a bearing and a tile give (4.43°). The nearest pair
  over 140,000 seeds is 121.21°.
- **S3: closed.** The bearings are swept round the turn, and none of 140,000 seeds needs the refusal (see N15).
- **S4: closed.** `StructureKind.Floor`: the gate's and the barrow's floors, doors, lights and `@` are stone
  (see N14).
- **S5 and S6: closed** (the builder's mutation logs).
- **N1: closed.** `KeyDoorPast` is 4; every seal is in the band.
- **N2 and N7: answered and accepted.**
- **N3: closed**, but decision 0053 has a new stale figure (S7).
- **N4, N5, N6, N9, N10, N11: closed.**
- **N8: closed.** The seal in `gate-2-seal.png` is a dim teal strip, dark by design.

## Should fix

### S7. Decision 0053 misstates the open-ground rule (`docs/decisions/0053-where-structures-stand.md:61`)

It says of the tiles within two of what a structure writes, "at least 0.3 are open (0.77 on the mean, 0.37 at least,
measured)". The code says otherwise:
- `ReachTests` holds the mean ≥ 0.65 and each structure ≥ 0.15 (`MeanAround`, `LeastAround`);
- the test prints 0.76 and 0.20, as `owner.md` says.

**Fix:** one line.

### S8. `PlotTests.NoPlotTakesLong` still times. It is safe from preemption, but its margin is thin when the code runs cold (`tests/Game/PlotTests.cs`, the 2 ms bound)

The lead asks whether best of three makes it sound on a loaded two-core machine and on CI.

**Preemption: yes.** I ran it alone, the case that failed before:
- 6 times quiet;
- 4 times beside 3 busy processes;
- 5 times beside 6 busy processes;
- 5 times beside 10 (load average 10 on two cores).

All 20 runs passed, with the 99th percentile at 0.78–1.27 ms. Single samples still reached 9 and 42 ms, and best of
three with a percentile absorbs them. The m14 reviewer's failure was the old test: the slowest single sample held to
5 ms.

**CI: yes, with room.** In the full suite the code is warm: p99 0.10 ms on Linux and 0.16 ms on Windows, against 2 ms.

**What is left.**
- When the test runs alone or early (`tools/check.sh Plot`, `Tests NoPlotTakesLong`), its 20-plot warm-up leaves most
  of the timed plots in tier-0 JIT code. Its p99 is then 0.9–1.3 ms here, against 0.19 ms in the full suite.
- Even with tiering off it is 0.38–0.41 ms alone.
- So a filtered run has only about 1.5–2× margin: a runner half this machine's speed would fail it with nothing
  wrong.

It still measures time, so by the lead's rule it should count work instead, or keep a much wider bound. Either:
- **count work**: a test-only counter on the plan (as `CentreConsulted` is) of the biome-map lookups or tiles a plot
  tests, with the forms' tries already bounded, held to a fixed number per plot; or
- **widen the bound and warm up for real**:
  - plan the same 2,000 plots once with throwaway plans before timing;
  - hold p99 to about 10 ms, which is still 50× the warm figure and catches a gross regression;
  - keep the printed figures for the eye.

## Nits

### N12. The warren's moat (`artlab-structures.png`): what I see

The warren is a perfect rectangle of basalt, and `Laid.Hugs` opens ground at a distance from what it writes. So each
long straight side gets a strip of ash:
- about 1–1.5 tiles wide down the west side, and 2–3 down the east;
- each running nearly the whole 32 tiles;
- with stepped edges that follow the wall;
- with loose stones lined along both strips (stones lie beside stone walls one tile in four).

It reads as a dug ditch, or a path built round the block, more than ground left open by people. In play, under the
player's own light, it hardly shows (`warren-1-door.png`).

The bays do not break it up. The open width is `Around + wander + bay`: 1.5 ± 1.1 ± 1.5. The tile beside the wall
opens whenever that is ≥ 1, which is most of the time.

If the owner wants it less moat-like:
- make `Bays` larger than `Around` (say 1.0 ± 2.0), so the open ground comes in separate bays;
- or hug only near doors and corners;
- or round off the warren's block first.

The question is already in `owner.md`.

### N13. Open ground also opens sealed pockets inside structures

`Hugs` opens the `?` tiles inside a structure's own rectangle, so gaps that pieces or slots wall in become pockets no
one can walk into. `probe2/pockets` counted the open `?` tiles inside structures that cannot be reached on foot, with
the seals broken, over seeds 1–40:

| Structure | Unreachable open tiles per structure, before | After |
| --- | --- | --- |
| Barrow | 34.4 | 44.9 |
| Gate | 1.2 | 3.0 |
| Shrine | 0.4 | 1.3 |
| Warren | 13.9 | 13.3 |

They can be seen as walled-in courtyards in the barrow. Loose stones lie there, and once in a while a life rule puts a
creature there that can never leave.

The owner's rule allows it (dig to them). If it is not wanted, hug only tiles outside the rectangle, or only `?`
tiles that reach its edge.

### N14. The gate's outer door is now a stone square in the rimstone way

The outer `+` stands on the gate's floor, stone. In the sheet it is a lighter square at the head of the rimstone
vestibule: a stone threshold where there was a clay one. `owner.md` no longer asks about it. Either:
- lay that door on the ground beside it (rimstone ground), for example with a floor for each door; or
- keep the question for the owner.

### N15. A plan can be refused for a seed of the game's own tables (`src/Game.Sim/Gen/Plan.Keys.cs`)

If no bearing round the whole turn fits, `new Plan(seed)` throws. `NewGame.Start` and `SavedGame.Begin` do not catch
it, so New world would end in an unhandled exception.

It never happened in 140,000 seeds, with 32 drawn bearings and then 512 round the turn, so the case is theoretical.
Either:
- say in 0054 that no seed of the game's tables reaches it; or
- make the title treat it as it treats other refusals (`WorldUnavailableException`).

### N16. `docs/structure.md`'s new entry calls all the open ground "chambers like any other"

It says "Open ground round a structure (`Clearing`) is chambers like any other". The clearings before doors are. The
ground round a structure is not: it is a distance from what the structure writes (`Laid.Hugs`, `Clearing.AroundAt`).
Say both.

## Is `ReachTests` sound, and is `Seeds` the right knob?

**It is sound.**
- It is deterministic and holds no time.
- Each world comes from its own plan, and `Parallel.For` touches only read-only static tables.
- Its failures are gathered and checked after the loop.
- It checks what the rule says:
  - every passage, walked end to end;
  - with the seals whole, the first area is reached digging only what a stone pick breaks (basalt's threshold of
    110 is under the stone pick's harm of 140), and nothing past the band is;
  - with the seals broken, everything is reached, every `C` and both gates' ends included;
  - every door's clearing;
  - the share of open ground.
- My four mutations and the builder's each fail it.
- It cannot flake on timing.

**What it costs.**
- 54 s here in the full run, 49–104 s in my runs on a busy machine, and 16–25 s on CI.
- Most of that is making the worlds: 0.37 s for a world of 1,538 chunks, so about 37 s of wall time on two cores for
  200. The searches are the rest.
- Nothing cheaper replaces whole worlds: the bugs it guards were in how passages meet real tiles.

**`Seeds` is the right knob, and 200 is a sound default.**
- Review 1's class of bug struck about one world in twenty, and 200 seeds miss such a class with odds of about
  3·10⁻⁵.
- My probe found nothing in seeds 4–400 that the first 200 would not have.
- Keep 200, and let a run ask for more before a merge (for example an environment variable the test reads) rather than
  lowering it.
- At 100 seeds the odds of missing a one-in-twenty class are still only about 0.6 %.

## The pictures

- **Gate** (`docs/shots/now/gate.png`, `gate-1-hall.png`): a clean stone hall, with no clay square. Clay ground lies
  open round it on the first area's side, which reads well. The outer door is N14.
- **First-area shrine:** open earth round its walls, in bays. It reads as a place people used.
- **Mossdeep shrine:** unchanged, a ruin in open cavern.
- **Barrow:** stone throughout, with glowcaps on stone and no loam squares. Open loam round it, and a few walled
  courtyards (N13).
- **Warren:** the moat (N12). `warren-1-door.png` now looks from the dark clearing before its door, with lit rooms to
  the east and a cinderback inside.
- **Rules:** no outlines, hard edges, black only for rock tops unseen. The art lab passes.
