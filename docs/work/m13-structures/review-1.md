# m13-structures: review 1

Reviewer: a fresh Opus agent (effort xhigh). Reviewed `m13-structures` at `daf206c` against `m12-world`
(`git diff m12-world..m13-structures`), the brief, the m12 plan (§3, §6, §11 m13 steps, tests 30–46, §16),
decisions 0045–0054, CLAUDE.md, `docs/structure.md`, and guide §2, §8 and §11.

**Counts: 2 must fix, 6 should fix, 11 nits.**

What I ran:
- `tools/check.sh` in the worktree: **434 passed, 0 failed** (2 min 9 s). CI run 49999455557 on `daf206c`: **green**,
  Linux and Windows. It published `sandbox-win-x64`, `sandbox-linux-x64`, screenshots and the art lab.
- Probes under `/tmp/work/m13-structures/probe/`. Each is a console program against the built `Game.Sim.dll`:
  - `walk`: the whole world inside the great wall, for seeds 4–400;
  - `gates`: the plan alone, for seeds 1–20,000;
  - `order`: whole worlds made in two orders, for 12 seeds;
  - `plots`, `why` and `dump`: the causes of the failures below;
  - `findcost` and `goldenc`.
- Mutations in a copy of the worktree detached from git (since deleted), with the runner script
  `probe/mutate/run.sh`.

What holds, checked beyond the tests:
- **Any order.** I made whole worlds for seeds 1–12 (1,936 chunks each) in reading order with one plan. A second
  fresh plan made them again: its plots were first asked for in a shuffled order, the chunks were made in a
  shuffled order, and the plot cache was forgotten every 97 chunks. Tiles and `Life.In` were compared chunk for
  chunk: **0 of 23,232 chunks differ**.
- **The cache never decides.** A mutation that makes a chunk wait for its plots fails
  `PlanningAheadNeverChangesWhatHappens`. Nothing iterates the cache. Nothing outside tests reads `Planned`.
- **Whole and placed right.** Over 397 seeds, every structure is laid in its chunks exactly as its letters say. No
  plot reaches past `Plots.Reach`. With the seals intact, no ring tile is reached from the start.
- **Gates' ways.** Over 20,000 seeds, no gate's way comes near the start room or the great wall, and every way ends
  on ring ground. Every outer door is in the band, every hall lies within 100 tiles, and there are always two
  shrines.
- **`C` places.** A `C` resolves only in `BiomeRules` (`Native`). `Life.In` puts its creature there once, when its
  chunk is first made. The golden hash covers `Life.In`, and 9 of the 12 golden seeds have `C` places in their area
  or window.
- **Versions.** 20 to 27 were raised at every step that changed generation. `7a3d0b3` only added the unused `Native`,
  so it needed no raise.
- **Costs.** The median chunk takes 0.15–0.25 ms in every biome. Painting stays within one strip and 12 light stamps
  a frame in both films.

---

## Must fix

### M1. Some structures have no way in that can be walked: about 5 % of worlds in the ring, 1.3 % for a gate (done-when 1; guide §8.8)

I made the whole world inside the wall, as `EveryStructureHasAWayInThatCanBeWalked` does, for seeds 4–400
(`probe/walk`, log `probe/walk-4-400.log`):

**A gate's hall cannot be walked to from the start: seeds 27, 87, 205, 286, 330.**
- In seeds 87 and 205, breaking the seal leads nowhere either.
- In seed 27 the hall at (49, −83) has its inner door's stub at (54, −68), in an open pocket that runs to (63, −69).
  The start's network comes up to (67, −63). Between them the passage bends through tiles at radius 93–95.5, which
  is the first area's closing edge.
- Seed 87 is the same case at (57–59, 71–73).
- **Cause:** `src/Game.Sim/Gen/Plan.Sites.cs:94` (`JoinSites`, `Crosses`) keeps passages off the start room and off
  structures, but not out of the closing edge or the band.
  - `Ways.cs:21` opens nothing in a closing edge.
  - `Ways.cs:24` consults the plan's passages only for zone 0.
  - So a bend past radius 93 is never opened. In seeds 1–100, 6 first-area passages have their centre line in the
    closing edge.

**A ring structure cannot be walked to from a gate's end: 46 structures in 18 seeds** (20 warrens, 14 barrows, 12
shrines).
- In 20 seeds a ring structure cannot be reached from the start even with a seal broken: seed 13 has 22 of 23,
  seed 18 has 25 of 26.
- Also unreachable: 159 hollows, and 432 plot doors.

**Seed 245: one gate leads into a sealed pocket.**
- Its way out ends at (112, −66), in a pocket of the ring.
- With its seal broken, the start reaches **0 of 28** ring structures.
- The two gates' ends do not join.

Causes in the ring:
- **(b) Passages through rock that plots never open.** `Plot.cs:121` (`Leaves`) keeps bends inside the plot and off
  its structures, but not on ground plots plan. `Ways.cs:38` never opens a plot's passage in the band or the great
  wall.
  - In seeds 1–100, **1,324 of 39,456** plot passages have a centre-line tile in rimstone or deeprock, outside a key
    way (`probe/plots`).
  - Seed 245, plot (1, −2): the passage (88, −77) → (87, −66) → (99, −65) is shut at (87–88, −70…−74), which is
    rimstone. That cuts off the door (99, −65) and the gate's end that is joined to it.
  - Seed 18, plot (0, −5): the passage (8, −320) → (49, −318) → (46, −302) is shut at (23…28, −319), which is great
    wall.
- **(c) The fallback passage ignores what it must keep off.** `Joining.cs:55`
  (`made ?? new Passage(...)`): when no way goes clear, the passage goes straight through the structure. The `Lay`
  pass then puts its walls back, so the passage is cut.
  - Seed 13, plot (0, −5): the warren's only stub, (11, −309), is joined by (63, −295) → (8, −292) → (11, −309). That
    passage is shut by the warren's own walls at (31…40, −293/−294).
  - **378 of 39,456** plot passages cross a structure's written wall.

**Why no test sees it:**
- `GenTests.EveryStructureHasAWayInThatCanBeWalked` runs seeds 1 and 42 only.
- The golden rules run only on golden seeds.
- The 600 seeds of `KeyPlaceTests.TheGatesStandAtTheirBearings` test "sealed" on the gate's letters, not on the
  world.

**False docs as a result:**
- `CHANGELOG.md`: "From a gate's end in the ring every structure and hollow of the ring can be walked to".
- Decision 0053: "So every structure of the first area has a way in that can be walked from the start".
- CLAUDE.md's matching sentence is true only for seeds 1 and 42.

**Fix:**
1. In `JoinSites`' `Crosses`, also refuse any tile that is past the first area or in its closing edge
   (`Map.At(x, y)` with `Zone != 0 || Closing`). Allow a tile of margin, since the passage's half width and wander
   reach about 2 tiles from its line.
2. In `Plot`'s `Leaves`, also refuse any tile that is `!Plot.Ground(plan, x, y)` (key ways aside), with the same
   margin.
3. Never accept the fallback for a structure's door. Either:
   - choose a structure's place only once its stubs can be joined clear (try the next of `PlaceTries`, or drop it);
     or
   - make `Joining.Join` report places it could not join, and leave out such a hollow or edge door.

   All of this must be decided from the seed alone, in a fixed order, as now.
4. Raise `GenVersion` to 28.
5. Add tests:
   - **From the plan alone, over 600 seeds.** No passage's centre line, plot's or plan's, crosses a written wall of a
     structure or a tile the `Ways` pass will not open for it. This is cheap: 100 seeds take about 2 s.
   - **The whole-world walk, over 10–20 seeds** (about 0.35 s a seed). It asserts that:
     - every first-area structure and gate hall is reached from the start;
     - nothing of the ring is reached from the start with the seals intact;
     - every ring structure (`@` and `C`) and the other gate's end are reached from a gate's end.

### M2. The world walk measures a warm plot cache, so its plot counts and timings cannot fail for what they claim (`tests/Game/WorldWalkTests.cs:98`)

**What happens:**
- `Route(plan)` is given the session's own plan, `s.Generation.Plan`.
- It makes every chunk inside the great wall with that plan (line 38) and calls `plan.PlacedIn` over the whole
  world (line 60).
- So every plot is in the session's cache before the first tick. On the way out, no tick ever plans a plot.
- On the way home, chunks are brought back from the region files. The "2 plots planned" it prints come from
  `ListPlotsAhead` planning plots for chunks that will be brought back, not made (see N7).

**Mutations:**
- `Generation.PlotsPerTick = 0` (no planning ahead): the walk still passes, "0 plots planned".
- `Generation.PlotsPerTick = 16`: the walk still passes.

So the check "No tick planned more than four plots …: they are planned ahead of the chunks that need them" guards
nothing. The walk's time bounds never pay for a cold plot either. Decision 0053's "two, measured" comes from the way
home.

With `Route(new Plan(1))` the walk plans cold. It prints 2 plots a tick at most and passes. It also passes with
`PlotsPerTick = 0`. Planning ahead therefore makes no measurable difference to the bound of four: the at-once 3 × 3
and two more chunks never touch more than two new plots.

**Fix:**
1. Find the route with a fresh plan (`Route(new Plan(plan.Seed))`), as `Unchanged` already does.
2. Then either:
   - make planning ahead testable: count the plots a chunk had to plan in its own turn (a `Generation` counter for
     tests) and require 0 while walking; or
   - drop planning ahead as unneeded and say so in 0053.

## Should fix

### S1. `PlotTests.NoPlotTakesLong` flakes on a busy two-core machine (`tests/Game/PlotTests.cs:202`)

The test holds the slowest of 2,000 single wall-clock samples to 5 ms. I ran it alone while another agent was
building (load about 4.5):
- `Tests NoPlotTakesLong`: **6 of 6 runs failed**, slowest 8.3–13.1 ms, mean 0.16–0.25 ms.
- `Tests PlotTests`: 2 of 2 runs failed, 12.7–13.4 ms.

The full suite passed only because the JIT was warm and the machine was quieter (mean 0.028 ms, slowest 1.64 ms).
`tools/check.sh Plot` therefore fails depending on what else runs, which process.md forbids ("nothing should flake
on a slow two-core machine").

**Fix:** bound counted work rather than one sample's wall time (for example the biome-map lookups a plot makes). Or
time each plot as the best of three fresh plans, and hold a high percentile with a generous bound. Keep the slowest
as a printed figure.

### S2. Two gates can stand 119.86° apart (`src/Game.Sim/Gen/StructureRules.cs:68`)

`ApartUnits` adds 1,500 units (8.24°) for the bearing's error of 2 × 4.1°. Nothing is left for rounding
`Bearing.Point` to a tile.

Over seeds 1–20,000, five pairs of gates are **119.86°** apart by the test's own measure (`atan2` of the outer
doors): seeds 1222, 8014, 8632, 12825 and 13628. `TheGatesStandAtTheirBearings` would fail on seed 1222. Decision
0054 and the CHANGELOG say "at least 120 degrees apart".

**Fix:** a margin of about 1,700 units, or check the placed doors' true angle in whole numbers. Raise the version,
and run the plan-only check over more seeds (20,000 take about 5 s).

### S3. A world can have one gate (`src/Game.Sim/Gen/Plan.Keys.cs:38`)

After 32 bearings with none that fits, the gate is quietly not placed. **Seed 19975 has one gate** (1 in 20,000).
The brief and decision 0054 promise two.

**Fix:** a deterministic fallback (more tries, or step the bearing round the turn until one fits), or refuse with a
sentence. Add a plan-only test over a few thousand seeds.

### S4. The gate's `@` lays a square of clay in the middle of its stone hall

`src/Game.Sim/Content/Structures.cs:76` (`"?S,i,@,i,S?"`) and `Letters.cs:223` resolve `@` to the biome's ground.
In the first area that is clay, on the hall's stone floor.

It is plain in `docs/shots/now/gate.png` (under the player), in `docs/shots/structures/gate-2-seal.png` and in the
gate of `artlab-structures.png`. It reads as a rug or a mistake.

The builder gave the gate's lights a letter of their own (`i`) for this very reason ("torches on squares of clay
looked wrong", decision 0054), but not its place to stand. The barrow's `@` is a loam square on stone too.
`owner.md` asks about the outer door's threshold and the barrow's `C`, but not this.

**Fix:** let a structure say what its `@` (and a door) stands on, for example a legend letter that marks the place
to stand. Or lay `@` on the floor of the letters beside it. Or at least put it in `owner.md`.

### S5. Nothing tests that plot structures keep off a gate's way (`src/Game.Sim/Gen/Plot.cs:261`)

I removed the check (`plan.Keys.Take(0)`). `KeyPlace`, `EveryStructureHasAWayIn`, `PlotTests` and `StructureTests`
all passed; only the flaky S1 failed. Decision 0054 states this rule.

**Fix:** in the 600-seed `TheGatesStandAtTheirBearings`, assert that no tile a plot's structure writes is within the
way's reach.

### S6. A structure too large for a plot is silently never placed (`src/Game.Sim/Gen/Plot.cs:231`)

`if (width > room || height > room) continue;` — a kind that stands by plots and is larger than
`Plots.Size − 2·Reach` (56) simply never appears. This covers:
- a stamp's rows;
- a grown structure's `Slots·SlotSize`;
- a joined structure's `Spread`.

Decisions 0052 and 0053 say a structure that will not do fails with a sentence when the plan is made. A table author
adding a 60-wide stamp would get nothing and no word.

**Fix:** refuse it in `StructureRules`, which knows the size bound of every form. Add the case to
`StructuresThatWillNotDoAreRefusedWithASentence`.

## Nits

**N1. A gate's seal often stands in the first area, not in the band** (`Plan.Keys.cs:66`).
- The outer door is `Bearing.Point(bearing, 99)`, rounded to a tile. The seal is three tiles in along an axis.
- So 5,912 of 40,000 seals (15 %) lie at radius 95.5–96: the first area's last ring, in its closing edge.
- No bypass was found (seals intact, no ring reached, 397 seeds), so nothing breaks.
- If the seal is to be "in the rimstone", use `KeyDoorPast = 4`, or place the gate by its seal.

**N2. The region-read bound.**
- Decision 0053 says the walk "came home diagonally … reads both", and the test was loosened to `PerTick`.
- The current walk reads **one** at most (measured in the full run), so the loosening is not exercised and the
  sentence is stale.
- The reasoning is sound: holding to one would make when a chunk enters depend on what was read. But `PerTick` is not
  the true worst either: the at-once 3 × 3 can touch up to four regions not yet read.
- Either assert reads ≤ the regions not yet read among the chunks brought back that tick, or keep 1 for this walk.
  Add a pointer from 0051, which still says one.

**N3. Stale numbers in decision 0053.**
- A plot: "0.007 ms on the mean … (0.05, measured)"; the full run printed 0.028 ms and 1.64 ms.
- `/go` and `/find`: "at most 121 plots …, a few milliseconds"; cold here, 20–32 ms (`probe/findcost`), once. That is
  fine for the console, but say it.

**N4. `StructureRule.Generator`, `Roll` and `Cost` are worked out at every use** (`StructureRule.cs:24–28`).
- Each is `Hash.Text($"…")` over a new string, every time a plot is planned.
- The file's comment says "worked out once". Work them out in `StructureRules`.

**N5. One number in four places.** The wander constants are written out in:
- `Plan.Sites.cs:40` (`ChamberWanders`, `PassageWanders`);
- `Plot.cs:103` (`HollowWanders`, `PassageWanders`);
- `Plot.cs` (the key-way clearance);
- the formula in `Ways.cs:93` (`0.35 + wander * 0.3`, wander ≤ 1.1).

Lift them into `Ways` once.

**N6. Each nearby plan structure is listed twice** (`Commands.Structures.cs:29`).
- `plan.Placed.Concat(plan.PlacedIn(...))`: `PlacedIn` already includes the plan's own structures in its rectangle.
- This is harmless for the nearest, but the list is not what it says.

**N7. Plots are planned ahead for chunks that will be brought back** (`Generation.cs:97`).
- `ListPlotsAhead` lists plots for every waiting chunk, including chunks the keeper will bring back from disk.
- After reopening, walking through ground already made plans plots that nothing uses.

**N8. Docs and names.**
- `progress.md` "## Next" still says steps 7 and 8 come after review.
- The roadmap row says `/go shrine` goes "to the nearest in the ring". It goes to the nearest anywhere, which from the
  start is one in the first area.
- `warren-1-door.png` shows the player at the warren's `@`, not at its door.
- In `gate-2-seal.png` the seal can hardly be seen: it is the dark teal below the player.

**N9. The tests copy the same flood fill in five places.**
- `KeyPlaceTests.Walked`, `StructureTests.Walked`, `PlotTests` (inline), `GenTests` (inline) and the warren test.
- Move it into a helper in `tests/Support`.

**N10. Doors are found three ways.**
- `Forms.Joined.DoorsOf` serves stamps and key rules (`StructureRules.cs:62`, `Plan.Keys.cs:222`).
- `Laid` works them out again letter by letter (`Laid.cs:78–81`).
- `StructureRules.Stamp` does it a third way.
- One helper (in `Letters` or `Door`) would do for all three.

**N11. Nothing tests that the life rules pass a structure's `C` tiles** (`Life.cs:47`).
- Removing `|| held.Contains(i)` passes every test. A roll lands on a `C` tile only rarely.
- A test biome whose life rule is one in 1 would show it.

## Mutations (each in the copy, built and run with a filter, then put back)

| Mutation | Result |
| --- | --- |
| A chunk waits for its plots | `PlanningAheadNeverChangesWhatHappens` fails ✔ |
| `ApartUnits / 2` | `TheGatesStandAtTheirBearings` fails ✔ |
| Key ways not cut through the band | `AGateIsSealedUntil…LeadsIntoTheRing` fails ✔; `EveryStructureHasAWayIn` still passes |
| Plot structures not kept off key ways | **no real test fails** (S5) |
| Gates' inner doors not joined | `EveryGoldenWorldKeepsTheRules…`, `EveryStructureHasAWayIn` fail ✔ |
| Life rules not passing `C` tiles | **passes** (N11) |
| `PlotsPerTick` 0 or 16 | **walk passes** (M2) |
| `FindsPlotsWithin = 1` | `GoAndFindKnowStructures` fails ✔ |
| East door from the wrong edge | `PlotsAreTheSeedAlone`, `WhatAPlotPlansKeepsToIt` fail ✔ |
| Bends not clamped into the plot | `WhatAPlotPlansKeepsToIt` fails ✔ |

## The art (`docs/shots/structures/*`, `docs/shots/now/gate.png`)

- **Gate:** a clean stone hall with two torches. The `@` clay square is S4. The outer door's clay threshold in the
  rimstone is visible in the sheet, and it is in `owner.md`. The seal reads only as dark teal (N8). No outlines,
  edges are hard, and black appears only for what is not seen.
- **Warren:** ash rooms cut in basalt read as a den. Its torches light a biome that is meant to be dark; that is the
  owner's to judge.
- **Barrow:** stone halls and corridors. Its glowcaps, its `C` and its `@` each sit on a square of loam (S4 and the
  owner's question about graves). Thick walls show black tops, as rock does.
- **Mossdeep shrine:** a mossrock ring like a ruin, as the progress log says.
- **Map:** every structure outlined; the gates' ways can be seen across the band.
