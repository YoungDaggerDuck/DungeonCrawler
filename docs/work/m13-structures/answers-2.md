# m13-structures: answers to review 2

This is the builder's answer to every finding of `review-2.md`, with what changed and the test that fails without it.

- The lead added one item to the list: the warren's moat (N12), to be shaped into irregular hollows that touch the
  warren in a few places.
- Generation is now **version 29**, and the golden worlds are pinned again.
- The mutations were run with `/tmp/work/m13-structures/mut/run.sh`. Each one changes a file, runs the filtered tests
  and puts the file back. Their logs are in `/tmp/work/m13-structures/mut/`.

## Should fix

### S7. Decision 0053 misstated the open-ground rule: fixed

The paragraph is rewritten for the bays below and gives the figures the tests hold:
- `ReachTests` opens every door's clearing and every bay whose middle is ground there (17,611 in 200 worlds);
- `StructureTests` holds the share of the tiles beside structures' walls that bays open between 0.05 and 0.35 (0.17
  measured), and holds no run of it along a side to more than 16 tiles (13 measured).

The share of open ground within two tiles is still printed. It is no longer held: with bays it sits too near the caves
alone (0.54 against 0.50) to be a sound bound.

### S8. Plot timing: now counted, not timed

`PlotTests.NoPlotDoesMuchWork` replaces `NoPlotTakesLong`. Over 2,000 plots of the ring it counts two things:
- the tiles each plot asks of the biome map (`BiomeMap.Asked`, a test counter);
- the tiles its joining tests for passages (`Plot.TilesTested`).

What it holds:
- Measured: 175 asked on the mean and 919 at most; 195 tested on the mean and 1,081 at most.
- Held to about twice that: 350 and 2,000; 400 and 2,500.
- So a change that doubles a plot's work fails. The bounds are raised on purpose with generation when they must be.
- The time is printed for the eye and never held, so a slow, cold or busy machine changes nothing.

Mutation: the joining goes on trying every joined place after it has found a passage. The test fails ("at most 350
tiles on the mean … (374, 1477)").

## The warren's moat (N12, as the lead asked): fixed

The open ground all round (`Hugs` at 1.5 tiles ± bays ± wander) is gone. A structure now has a few **bays**
(`Clearing.BaysOf`, `Laid.Bays`):
- each is a hollow of radius 2 or 3;
- there is one to every 24 tiles of its edge, and at least one;
- each stands at a place along the edge hashed from the structure and the seed (salt `clearings.bays`), its middle one
  or two tiles out.

So the bays touch the structure in a few places, and the rock comes up to it between them. A first try with a sparser
noise (0.25 ± 3) still left a warren open along 87% of its rim, so the bays are now separate hollows. The Ways pass
opens them as chambers, wandered as the rest, and the structure is laid over them.

The clearings before doors, and the rule that every door has a way in that can be walked or dug, are unchanged.

What `StructureTests.TheGroundRoundAStructureComesInBaysAndNeverInAPocketItWallsIn` holds:
- bays open 0.05 to 0.35 of the tiles beside structures' walls (0.17 measured);
- no run of open ground along a side is longer than 16 tiles (13 measured).

`ReachTests` holds that every bay is open in the world.

Mutations:
- **Bays off:** the test fails ("0.00 of 7691 tiles").
- **A bay every 4 tiles:** it fails ("0.87").
- **Bays not opened by a plot:** `ReachTests` fails ("the warren at (-106, -298): its bay at (-84, -300) is open").

In the sheet the warren has no ditch: a bay or two touches it. The first area's shrine has bays on one side and rock
on the other. The barrow's courtyards are rock again.

## Nits

- **N12** is above.
- **N13, pockets opened inside a structure: fixed.**
  - `Laid` works out once which of its `?` tiles reach its edge. `Laid.Shuts` is true for what it writes and for a
    pocket it walls in, and a bay never opens either.
  - A unit test builds a stamp with a walled-in `?`, and a bay wide enough to cover it all opens none of what the
    stamp shuts.
  - Mutation: `Shuts` taken out of `Hugs` fails ("Its bays open nothing it shuts (41, 40)").
- **N14, the gate's outer door as a stone square: fixed.**
  - A door lies on the floor of the tile inside it, where that is a floor the structure lays (`Laid`). The gate's way
    out is on the rimstone of its way, and its way in is on its stone.
  - Other structures do not change: their doors' insides were already their floor.
  - `TheGatesStandAtTheirBearings` (600 seeds) checks the way out is rimstone ground.
  - Mutation: it fails ("its way out lies on the rimstone of its way. Expected 10, but it was 2").
  - Decisions 0052 and 0054, and `owner.md`, say so.
- **N15, a plan refused for a seed of the game's tables: answered in 0054.**
  - No seed of 140,000 reaches it.
  - A table that could reach it is one to refuse, as `StructureRules` already refuses key places that cannot keep apart
    round a turn.
  - New world does not catch it.
- **N16, `structure.md`: fixed.** It now says the clearings are chambers in the plan's or the plot's list, and the bays
  are the structure's own (`Laid.Bays`, asked by `Laid.Hugs`, never in a pocket it walls in).

## Also

- `ReachTests` keeps 200 seeds, and takes more when `REACH_SEEDS` asks (never fewer), for a run before a merge. One
  structure in 5,242 now needs a tile dug, which the owner's rule allows.
- The pictures are new for generation 29:
  - `docs/shots/structures/*`;
  - `docs/shots/now/gate.png`;
  - the art lab's sheet;
  - the map.

  I looked at each of them; the art log has the round.
