# m13-structures: answers to review 1

The builder's answer to every finding of `review-1.md`, with what changed and the test that fails without it. All in
generation version 28 (re-pinned). Mutations were run with `/tmp/work/m13-structures/mut/run.sh` (a change, a
filtered run, the file put back); their logs are in `/tmp/work/m13-structures/mut/`.

While this round was being made the owner gave a rule (17 December 2026, through the lead): *"structures can
definitely be behind 'minable' walls from start, so player has to develop to get there so to speak! But ideally they
have some openness near opening and/or around them to look more 'alive' and natural with people being there etc."*
The lead turned M1 into: every structure and gate is reached from the start by walking and digging only what the
player's tools of the time break; a clearing before every door and open ground round every structure, shaped
naturally; tests over hundreds of seeds in whole worlds; and M1's real bugs still fixed. That is what M1's answer is.

## Must fix

### M1. Ways in that cannot be walked: fixed, and the owner's rule kept

The causes were all one: a passage was laid where something would cut it. Now none is.

- **`Joining.Join` takes only passages that can be walked** (`src/Game.Sim/Gen/Joining.cs`). The caller says which
  tiles a passage may run through (`opens`) and the bounds of its bends. A passage is taken only if every tile of its
  centre line, and both tiles beside each diagonal step, open, and its bend is in bounds. For each place, from the
  joined places nearest first, it tries the bend chance chose, the other, then both unmoved. The unchecked fallback
  (`made ?? new Passage(...)`, the review's (c)) is gone.
  - In the first area, `opens` is `Plan.PassageOpens`: the first area and not its closing edge (the review's
    (a)), a tile off the start room, a tile off what any structure writes. Bends lie in the first area's square.
  - In a plot, it is ground plots plan (never a band nor the great wall: the review's (b)), inside the plot, a tile
    off its structures. Bends lie in the plot, so the clamp went too.
  - A first-area chamber that no bend joins is joined by a way sought tile by tile (`seek`), so no chamber is ever
    left out of the start's cave.
  - A door, an edge door or a hollow that no bend joins is left to the pick (the owner's rule). In a plot it becomes a
    place of its own for the places after it to join (`roots`).
- **Reached by digging** (decision 0053). Every structure may stand behind earth, stone, mossrock or basalt, which a
  stone pick breaks. None stands behind rimstone (but a gate's seal) or deeprock.
- **Clearings** (`src/Game.Sim/Gen/Clearing.cs`), the owner's openness.
  - Before every door whose way out is ground that opens (all but a gate's way out) there is a blob of radius 3 three
    tiles out and a lobe of radius 2 beside it.
  - Round everything a structure writes there is open ground, 1.5 tiles on the mean, in bays of 8 tiles that make it
    1.5 more or less (`Laid.Hugs`, `Clearing.AroundAt`).
  - Both are wandered by the Ways pass like any chamber, so neither is a disc nor a frame.
  - A structure fits only where its doors' clearings are ground that opens (`Clearing.Fit`: sites, gates, plots).
  - The numbers are by feel, in `owner.md`.
- **Tests.**
  - `ReachTests.EveryStructureIsReachedDiggingOnlyWhatAPickBreaks` makes **200 whole worlds** inside the great wall,
    two at a time side by side, each from its own plan, and checks each in order:
    - **every passage** of the plan, the plots and the gates' ways is walked from one end to its bend and its other
      end (83,264 passages);
    - **with the seals whole**, a search that digs what a stone pick breaks at a cost (`tests/Support/Reach.cs`)
      reaches from the start every first-area structure, every gate's hall and each `C`, and no gate's end nor any
      ring structure;
    - **with the seals broken**, it reaches every ring structure, each `C`, and every gate's end;
    - **every door's clearing** is open, three tiles out and the nine tiles round its middle;
    - **open ground round structures** (gates aside): at least 0.65 of the ground within two tiles of what a
      structure writes is open on the mean, and 0.15 for every one. Measured: 0.76 and 0.20. With no open ground
      round them it is 0.50 and 0.05.
  - It prints that **all 5,242 structures can in fact be walked to** (none needs digging), that 0 tiles at most are
    dug, and the shares.
  - It takes 45 s on this machine when it is quiet and 85 s under load (four cores on CI: about 25 s).
  - `JoiningTests.APassageIsLaidOnlyWhereItCanBeWalked` tests the joining itself:
    - a diagonal step past a closed tile is not walked;
    - seeking finds the gap in a wall, and every passage it lays can be walked;
    - not seeking leaves the place and gives it back;
    - a place left becomes a root for the next;
    - no bend is laid outside the bounds.
  - The two-seed `GenTests.EveryStructureHasAWayInThatCanBeWalked` is replaced by `ReachTests`.
- **Mutations** (each logged in `mut/`), and how `ReachTests` fails:
  - the first area's closing edge allowed: "Seed 19: the passage (-48, 50) to (-48, 82) to (-26, 81) is walked end
    to end";
  - a plot's ground not asked: "Seed 1: the passage (-129, -291) to (-148, -291) to (-150, -257) is walked end to
    end";
  - a plot's structures not kept off: "Seed 1: the passage (-72, -280) to (-114, -280) to (-112, -257) is walked end
    to end";
  - no clearings in plots: "Seed 1: the shrine at (200, -94): before its door (200, -90) is its clearing";
  - no open ground round structures: the mean share falls to 0.50 (0.65 wanted) and the least to 0.05.
- **Mutations of the joining**, and how `JoiningTests` fails:
  - no seeking: "seeking, the place behind the wall is joined (0 passages)";
  - no check of the tiles beside a diagonal step: "A diagonal step past a closed tile beside it cannot".
- **Docs.** The false sentences are gone:
  - CHANGELOG's "From a gate's end in the ring every structure and hollow of the ring can be walked to";
  - 0053's "So every structure of the first area has a way in that can be walked";
  - CLAUDE.md's sentence;
  - 0054's consequence.

  Decision 0053 now says the owner's rule, how passages are laid and the clearings. CLAUDE.md and `structure.md`
  have new entries.

### M2. The walk measured a warm plot cache: fixed

- `WorldWalkTests` finds its route with a plan of its own (`Route(new Plan(plan.Seed))`), so the session's plots are
  planned as the walk comes to them: 87 in all.
- `Generation.PlannedInTurn` counts the plots a chunk had to plan in its own turn, none having planned them ahead.
  The walk requires 0 of them, and no more than `PlotsPerTick` plots planned in a tick.
- Mutation: `PlotsPerTick = 0` fails ("Every plot a chunk made on the walk needed was planned ahead of it, none by the
  chunk in its turn. Expected 0, but it was 42").

## Should fix

### S1. `NoPlotTakesLong` flaked: fixed

- Each plot is timed as the best of three fresh plans, and the test holds the 99th percentile to 2 ms. It prints the
  mean, the 99th percentile and the slowest.
- Measured under the load of another agent's build: 0.048 ms mean, 0.22 ms at the 99th percentile, 0.31 ms slowest.
- A single sample is no longer held: a busy machine takes the core away mid-plot.

### S2. Gates 119.86° apart: fixed

- `StructureRules.KeyMargin` is 1,700 units (9.34°), from two bearings' error and two tiles' rounding.
- A table whose key places cannot all keep that far apart round a turn is refused.
- `KeyPlaceTests.KeyPlacesKeepTheirDegreesApartWhateverTheBearingsRoundTo` measures, over all 65,536 bearings at the
  outer door's radius, how far a door's tile is from its bearing (4.431° at most). It requires twice that to fit the
  margin. Mutation: with 1,500 (8.24°) it fails ("8.861 of 8.240 degrees").
- `EveryWorldHasItsTwoGatesAtLeast120DegreesApart` checks 20,000 plans: the nearest pair is 121.2°. It takes 3.5 s,
  run side by side.
- The refusals gained "more than fit round a turn with the room a bearing's error needs".

### S3. A world with one gate: fixed

- After the 32 drawn bearings, the bearings round the turn from the last drawn are tried, 0.7° apart.
- If none round the whole turn fits, the plan is refused with a sentence. For the game's tables that never happens:
  20,000 seeds all have two gates.
- `KeyPlacesKeep…` also places two gates 160° apart in 40 worlds; that leaves the second only a narrow arc of bearings
  to stand in. Mutation: without the turn, the plan is refused ("no bearing round it fits number 2"), and the test
  fails.

### S4. Squares of clay and loam under `@`: fixed

- `StructureKind.Floor` names a ground tile that a structure's `G L C + @` stand on in place of the biome's ground. It
  is resolved and refused in `StructureRules`.
- The gate and the barrow name stone. The gate's own letter `i` went with it.
- The outer door's clay threshold is gone too. `owner.md` now asks whether a guardian's place should be marked.
- Tests:
  - `TheGatesStandAtTheirBearings` (600 seeds): the gate's `@` and both doors are stone;
  - `JoinedPiecesMeet…`: every floor tile of a placed barrow is stone;
  - two refusals: a floor that is no ground, and a floor that is no tile.

  Mutations: the gate's `Floor` taken away fails "(-55, -76) is its stone floor"; the barrow's fails "the barrow's
  floor at (229, -162) is stone".
- The pictures are new: `gate-1-hall.png` and `docs/shots/now/gate.png`.

### S5. Nothing tested that plot structures keep off a gate's way: fixed

- `TheGatesStandAtTheirBearings` (600 seeds) now checks that no structure of a plot writes a tile within the way's
  half width, wander and a tile.
- Mutation: `plan.Keys.Take(0)` in `Plot.Fits` fails ("Seed 6: … the barrow at (-104, -122) lays nothing within 3.2
  tiles of its way").

### S6. A structure too large for a plot was silently never placed: fixed

- `StructureRules` refuses one that stands in plots and may be more than 56 tiles across (`Plots.Size − 2·Reach`). The
  bound is a stamp's rows either way, a grown structure's slots × slot size, or a joined one's spread.
- `Plot` no longer skips such a structure.
- Four refusal cases: a stamp too wide, a stamp too tall, a warren of 8 slots and a barrow of spread 57. Mutation:
  without the check, nothing refuses the stamp too wide and the test fails.

## Nits

- **N1, the seal in the first area: fixed.** `KeyDoorPast` is 4, so the seal is in the band.
  `TheGatesStandAtTheirBearings` checks the seal's tile is in the band, over 600 seeds. Mutation: with 3 it fails
  ("Seed 4: … its seal (93, -23) is in the band too").
- **N2, the region-read bound: answered.** The bound stays the chunks a tick brings back in their turn
  (`Generation.PerTick`). Decision 0053 now says why:
  - when walking, the 3 × 3 round the player is already there;
  - at generation 28 the walk reads one file at most;
  - at step 2 it read two, coming home where four region files meet.

  Decision 0051 now points to it.
- **N3, stale numbers: fixed** in 0053:
  - a plot: 0.05 ms on the mean, 99 in 100 under 2 ms;
  - `/go` and `/find` cold: 20 to 30 ms, once, which a typed command may take.
- **N4, salts worked out at every use: fixed.** `StructureRule.Generator`, `Roll` and `Cost` are worked out once, in
  its constructor. There is no behaviour to test: `GenTests` checks that the salts are the same numbers.
- **N5, wander constants in four places: fixed.** `Ways.MostWander`, `PassagePad`, `PassageShare`, `ChamberWanders`
  and `PassageWanders` are the only copies. `Plan.Sites`, `Plot` and `KeyPlaceTests` use them. Nothing changes, so no
  test can fail.
- **N6, the double list in `NearestStructure`: fixed.** It uses `Union`. The nearest it finds is the same, so no test
  can tell.
- **N7, plots planned ahead for chunks that will be brought back: not changed, answered.**
  - Which waiting chunks the keeper holds is known only by reading their region files. A tick must not wait to read
    them, and `IChunkKeeper` answers no such question without reading.
  - A plot planned that nothing uses costs about 0.05 ms, at most two a tick, and decides nothing. It is a cache.
  - Decision 0053 says so.
- **N8, docs and names: fixed.**
  - `progress.md` "Next".
  - The roadmap's `/go shrine`: "to the nearest anywhere (from the start, one of the first area's)".
  - `warren-1-door.png` is now taken from the clearing before the warren's door.
  - `gate-2-seal.png` is taken two steps short of the seal, so the seal shows in the player's light. It is dark by
    design: the hall's torches do not reach it.
- **N9, five copies of the flood fill: fixed.** `tests/Support/Reach.cs` is one search, over a world or over letters,
  on foot or digging at a cost. It replaces the copies in `KeyPlaceTests`, `StructureTests` (three), `PlotTests` and
  the removed `GenTests` walk.
  - `GenTests.Walkable` remains: it lets low things through, for the first loop's rules.
  - `CommandTests.RoomFrom` remains: it counts to a limit.
- **N10, doors found three ways: fixed.** `Door.In(rows)` is the one finder, for a stamp's checks, a piece, a key
  place and `Laid`. `Joined.DoorsOf` is gone. The structures are the same, so no test can fail; the golden worlds and
  every structure test pass.
- **N11, nothing tested that the life rules pass a `C`: fixed.**
  - `LifeTests.WhatAStructureHoldsIsPutThereOnce` now makes seed 1 with tables whose life rules put a creature on every
    open tile. At each `C` of four structures there must still be exactly one.
  - Mutation: removing `|| held.Contains(i)` fails ("Still one creature is put at the place for one (-85, -295).
    Expected 1, but it was 2").
