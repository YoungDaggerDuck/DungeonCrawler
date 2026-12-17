# m15-growing: review 1

Reviewer: a fresh agent, read-only. I reviewed `git diff 00a8e4f..0668fd2` (branch `m15-growing`; the last code commit
is `c3e0154`) against the brief, plan §6, §9, its m15 steps and tests 31–46, decisions 0065–0067, CLAUDE.md and
`docs/work/process.md`. Every probe and mutation was reverted, and `git status` is clean. The probes' source is kept
at `/tmp/work/m15-growing/probes/ZzReviewProbes.cs.txt` so that the builder can reuse it.

## Counts

- **Must fix: 1.** M1: a hold that sweeps back clears the stump it cut.
- **Should fix: 3.**
  - S1: the catch-up boundary is not tested.
  - S2: the owner's pictures never show a bare stump or chips.
  - S3: at game size the stump reads as a beetle.
- **Nits: 6.**

**Verdict.** The core is sound. Timers, firing, catching up, format 2 and 3, and the refusal of m14's worlds are
correct. Time away and time near give the same growth, by construction and under every probe I wrote. Nothing spreads.
The cost is bounded by what is planted, and it is counted. M1 is a small, local fix. S2 matters most for the owner,
because the pictures they will judge hide two of the four new things.

## What was run

- **The full `tools/check.sh` on the branch as it is:** 549 passed and 0 failed in 193.6 s
  (`/tmp/work/m15-growing/r1-full.log`).
  - The jump test (38b) printed 49 chunks, 4,983 timers, 14,949 firings, and a tick of 7.2 ms.
  - The film printed 7 and 13 light stamps on its two returns.
- **Probes,** in a throwaway file and then deleted. Logs are `r1-probe*.log`.
  - **P1, a hold swept back:** it fails. This is M1.
  - **P2, the catch-up boundary.** Stones become roots exactly 60 s after they are laid. The player comes back by
    `/go` on the tick due−2, due−1, due, due+1 and due+2, and strikes on that same tick. Near play strikes on the same
    ticks.
    - Away matches near on every tick: stones up to and including the due tick, and roots after it.
    - It passes.
  - **P3, the order chunks come back in.** Each of 49 chunks round the start is filled with three-line chains and put
    away. All are brought back between ticks, once in place order and once reversed.
    - The world's hash and the random state are the same.
    - Only the session hash differs, and only through the order of the creature and drop lists, which follows the order
      chunks come back in. In the game that order is fixed by `Generation`, so this is not an m15 issue.
    - It passes.
  - **P4: saved while chunks come back one by one, and across the edge of what is kept.**
    - The setup:
      - 4,983 timers;
      - the player 12 chunks east;
      - a walk home at a quarter tile a tick;
      - then trips out to 9 chunks and back, so that the field's chunks are put away and brought back again and again.
    - Saved at 12 moments:
      - one at tick 1610, inside a run of catch-up ticks (1608–1611), with half a column back;
      - others between columns;
      - others at the far edge of what is kept.
    - Each was opened and played to tick 3400, and each ended with the hash of the run played straight through.
    - It passes.
  - **A held pick across a row** (4 earth walls, 2 roots, 2 loose stones in one hold): it digs all the walls, then cuts
    and takes as before. The hold does not get in the way of digging a row of walls.
  - **What a jump costs** (`ProbeJumpCostWithAndWithoutAField`, three rounds): `/go start` takes 0.7 ms with no field,
    and 24.8 to 31.0 ms with the 14,949 firings.
  - **Light stamps on a jump's first frame** (GPU):
    - `/go mossdeep`: 23;
    - `/go start` (torches): 7;
    - `/go cinderways`: 1;
    - `/go start` into a garden of 60 glowcaps: 67.
  - **The start room with bare stumps and chips** (GPU): the drops were walked over and taken first. The picture is
    `/tmp/work/m15-growing/pics/bare-stumps-and-chips.png`, enlarged in `pics/bare-zoom.png`.
- **Mutations,** each reverted. The milestone's tests were run with `--plain` (Growth, Timer, GivenBack, Plant, Saving,
  Version, SaveFormat, SaveRecovery, FirstLoop, Play). Logs are `r1-mut-*.log`.

| Mutation | Result |
| --- | --- |
| `CatchUp` fires through `TickNo` (this tick's timers too) | **survives** every test of the branch; only P2 fails (S1) |
| `CatchUp` fires through `TickNo - 2` (one tick short) | **survives** every test of the branch; only P2 fails (S1) |
| A chain's next lot drawn from `s.Random` | caught by `GrowthTests.AFieldFarAwayHasGrownAsIfItHadBeenNear` (and P3) |
| The lot left out of `Chunk.Hash` | **survives** (N1) |
| Dying keeps `keptOff` | **survives** (N1) |
| No sort of the chunks that are due in `Growth.Step` | survives, which is harmless: the outcome cannot depend on it |
| `Pack` writes the timer's layer raw instead of the file's | caught by `TimerTests.ARegionRewrittenKeepsEveryOtherChunkWithItsTimers` |

I did not repeat the builder's own mutations (no `CatchUp`, a chain timed from now, no `Swept.Earlier`, timers left out
of the save copy).

## How I judge what the builder did differently from the plan

- **38b counts and does not time.** Accepted.
  - The firings are held to exactly timers × 3, and to at most timers × 4. The bound by what is planted holds, and the
    count cannot flake.
  - On the cost: a jump with no field takes 0.7 ms, and the extreme field (every open tile of 49 chunks) adds about
    25–30 ms once, roughly 2 µs a firing.
  - A real garden of a few hundred timers costs well under a millisecond. For a `/go` this is acceptable.
  - Walking brings back at most 3 × 3 + 2 chunks a tick, so a densely farmed area can cost a walking tick a few ms per
    chunk. That cost is the player's own making and is bounded.
  - N4 is a cheap way to halve it, if wanted.
- **A held button leaves the stump alone.** The idea is right, and without it a held pick clears a stump 0.35 s after
  cutting the roots. Two things are wrong with the build:
  - It remembers one tile only, so a hold swept back over an earlier cut clears that stump. That contradicts 0066 and
    CLAUDE.md (M1).
  - It does not bite other uses of a held button: probed above with walls, roots and stones in one hold. Walls leave
    nothing, so `keptOff` is never set for them.
  - One thing for the owner to feel: while the button is held on a stump, the pick keeps swinging at it and nothing
    happens. A swing still begins, because the stump is a target.
- **Light stamps (risk 11).** The builder's reading holds, and no change to the renderer is needed.
  - A plain `/go mossdeep` already makes 23 stamps on its first frame, so decision 0051's 12 never covered jumps.
  - A garden adds a stamp for each glowcap in view on a jump: 67 for 60 glowcaps, the same kind of cost as arriving in
    mossdeep.
  - Near play brings glowcaps one plant at a time. Walking brings a grown chunk back off the window.
  - The PR and the progress log could cite the 23 of a plain jump as the comparison.
- **`gate.png` replaced by `garden.png`.** This is right by `structure.md` (the newest thing to see), and no doc still
  points to `gate.png`. But the garden shows the cut wood and the stone taken still lying there, on the roots and stones
  that grew back (S2).

## Findings

### M1 (must). A hold keeps off only the last tile it cut: swept back, it clears an earlier stump

**Where:**
- `src/Game.Sim/Sim/Player.cs:48` (one tile), `:290` and `:293`;
- `docs/decisions/0066-what-a-place-gives-back.md:28-31`;
- `CLAUDE.md:312`;
- `docs/work/m15-growing/owner.md` §5;
- PR 18 "What was built".

**What the code does.** `keptOff` holds one tile. Each break that leaves something replaces it. Decision 0066 says "a
hold that breaks a thing and leaves something on its tile strikes that tile no more until use is let go". CLAUDE.md says
"A hold of use that breaks a thing and leaves something keeps off that tile until let go".

**The scenario** (probe P1, the `Patch` map of `GivenBackTests`):
1. A wooden pick is held on roots at (3,2) for 1 s: they are cut, and a stump is left.
2. Still held, the pick moves to the roots at (4,2) for 1 s: they are cut too. `keptOff` is now (4,2).
3. Still held, it sweeps back to (3,2) for 1 s: the stump there is cleared (`none`), and nothing will ever grow back.

This is the very failure the mechanism exists to prevent, for the player decision 0066 describes, one "who digs with the
button held, as most do". Sweeping back and forth over a patch of roots while holding is an ordinary way to harvest.
`GivenBackTests.AHoldThatCutsRootsLeavesTheirStumpUntilANewPress` only ever moves forward.

**Fix.** Keep every tile this hold left something on, not only the last:
- a small list (say up to 16, the oldest dropped), cleared on release and on dying;
- saved as a JSON array (`keptOff: [{x, y}, …]`), and hashed in order.

Or, statelessly: keep the tick the hold began (saved and hashed). A hold then never strikes an object whose timer was
set at or after that tick: set tick = `Due − line.Ticks(Lot)`, and only timed leftovers exist today.

Add P1 to `GivenBackTests`, and make 0066, CLAUDE.md and the PR say what is then true.

### S1 (should). The catch-up's boundary is not pinned by any test: two off-by-one mutations survive

**Where:**
- `src/Game.Sim/Sim/Growth.cs:76` (`FireDue(chunk, s.TickNo - 1)`);
- `tests/Game/GrowthTests.cs:302` (38a).

The plan (§6.5) and decision 0065 make the boundary a rule. A chunk coming back at tick T fires what is due *before* T,
and leaves a timer due on T to that tick's `Growth.Step`, as near play would. So a strike on the tick of return strikes
what near play strikes.

Test 38a returns four minutes after the due tick, so the boundary is never tried. Two mutations pass the whole suite:
- firing through `TickNo`, which takes this tick's timers early;
- firing through `TickNo − 2`, which stops one tick short.

The scenario for the first mutation: a stump due on the tick the player comes back by `/go`, with a pick held towards it.
- Near play strikes the stump on that tick, and it is gone for good.
- With the mutation, the stump grows into roots during the catch-up, and the strike cuts the roots instead.

**Fix.** Add P2's loop to 38a: come back on due−1, due and due+1 and strike that tick, each against near play. It fails
on both mutations, and it is a few lines.

### S2 (should). The owner's pictures never show a bare stump or chips, and the "back" frames are titled "Mossdeep"

**Where:**
- `tests/Game/GrowthFilmTests.cs:40-45` (`CutAndPlant`), `:105` (the garden) and `:137`;
- `docs/shots/m15/near-film.png`, `away-film.png`, `near-5-min.png`, `away-back-12-min.png`, `garden.png`;
- `docs/shots/now/garden.png`.

`CutAndPlant` strikes through `Digging.Strike`, and the player never walks over what falls. So the wood and stone drops
lie on and beside every stump and chip in every frame, for the whole 12½ minutes.
- In `near-5-min.png` each stump is hidden under two stacked logs of wood, and each set of chips sits beside a large
  stone drop. Enlarged: `/tmp/work/m15-growing/pics/before-after-cut.png` and `near5-right.png`.
- In `garden.png`, the newest thing to see and the README's picture, the cut wood lies on the roots that grew back, and
  the stone drops beside the stones that came back. So "the roots and stones back" cannot be seen as such.
- The only bare stump the owner gets is the art lab's sheet (`objects.png`). Yet owner.md §3 asks "do they read as what
  they are?" of the game.

Separately, `away-back-12-min.png` and the "Back after 5 min" frame show **"Mossdeep"** in large letters over the start
room.
- This is the place name still in its hold from the visit: `PlaceName.Hold` is 1 s of real time, and `/time pass` lets
  little real time go by.
- It reads as if the start room were named Mossdeep.

**Fix.**
- Before filming, take up the drops as a player would: walk the player over each drop, as my probe did. Then the films
  and the garden show the bare stump, the chips and their return. Copy a full-size frame of bare stumps and chips into
  `docs/shots/m15/` for owner.md §3.
- Save each "back" frame after `hands.For(PlaceName.Hold + 0.2)` or so, so that the name has settled on the hollows.
- Re-copy `docs/shots/now/garden.png`.

### S3 (should, the look). At game size, the bare root stump reads as a beetle

**Where:**
- `src/Game.Client/Art/ObjectArt.cs:139-158` (`RootStump`);
- `/tmp/work/m15-growing/pics/bare-zoom.png`.

In the game, without the drops (my render), each stump reads as a golden beetle. The oval cut face is the body. The two
dark root-ends running down-left and down-right from it are legs. The small second stub beside it is a head.
- It is also much brighter than the roots it replaces: `l`, `h` and `H` are the wood ramp's top three tones.
- On the art lab's sheet, enlarged, it reads as wood cut flat. At the game's size, on clay and in torchlight, it does
  not.
- The builder redrew it once already, because the first version read as a flower.

**Suggestion,** for the next art round:
- a single, lower and darker cut face (the ramp's middle tones, a ring one step lighter);
- root-ends that run along the floor and do not hang below like legs, or none;
- no second stub.

Show it bare in the film (S2), and let the owner judge it there. The chips, the sprout and the clump read well beside
the loose stones, the roots and the glowcaps. The clump's bright green is the moss's own, and the question already put
to the owner covers it.

### N1 (nit). Two parts of the state are saved and hashed, but nothing tests that

- The lot is in `Chunk.Hash` (`Chunk.cs`). Removing it survives every test: `TimerTests:76` checks only that timers
  change the hash.
- Dying clears `keptOff` (`Player.cs:184`). Removing that survives too.

**Fix.** Add one check each:
- two chunks that differ only in a timer's lot hash differently;
- a player who dies with a hold kept has none on waking.

### N2 (nit). "At most 121 looked at" is untrue for one tick after a jump

`docs/decisions/0065-a-time-written-down.md:69`. After a `/go`, the old 11 × 11 and the new 7 × 7 are both in the world
until the next tick's `Keeping.Step`, so up to 170 chunks are looked at. Say "the chunks in the world: 121, or up to 170
on the tick of a jump".

### N3 (nit). The glowcap's teal is written out twice

`ObjectArt.cs:218` (the clump) and `:269` (the glowcap) both spell `#2f6f62`, `#3f8a78` and `#62cfae`. A named ramp
(for example `Palette.Glow`) would keep the buds and the caps one colour, if either is retuned.

### N4 (nit). Firing costs O(timers in the chunk)

`Chunk.cs:79`, `:89` and `:97`. `FireDue` removes `Timers[0]` (`RemoveAt(0)` shifts the whole list), and a chain's next
timer costs a linear `Find` and an `Insert`. So firing a chunk of n timers is O(n²), with n up to 256.

It is fine at today's sizes. If 38b's 25–30 ms ever matters:
- keep the list in reverse order, so that the next due is the last and is popped in O(1);
- skip `Find` in `SetTimer` when the caller has just dropped that place.

### N5 (nit). A chunk brought back between ticks waits one tick for a timer due on the save's own tick

`SavedGame.cs:266-277`. `EnsureAround`, when the saved chunks round the player are not whole, runs after
`Resume(clock, T)`. So `CatchUp` fires what is due before T, and a timer due on T waits for the next tick's
`Growth.Step`. Straight play brings that chunk back at the start of the next tick (T+1) and fires the timer before
anything acts.

This happens only for a save made on the tick a player woke far from the start, with a timer due on exactly that tick.
And the only thing that could see the difference is a press scripted on the next tick. So it is unobservable in play.
`CatchUp` could fire through `TickNo` when called between ticks.

### N6 (nit). A loop is refused with the wrong sentence when the first line is not in it

`GrowthRules.cs`. When the loop does not pass through the first line in the table (A → B → C → B), it is refused as
"longer than 4 lines" rather than "does not end". It is still refused. Only the sentence differs.

## Coherence and docs

- **True and complete:**
  - CLAUDE.md, with the timers, `CatchUp`, region format 2, `world.json` 3, generation still 41, and what a place gives
    back;
  - `structure.md`'s new pattern, with its "Shown by" files;
  - the roadmap row;
  - the CHANGELOG and the README;
  - decisions 0065 and 0067;
  - the art log (round I);
  - the commit names.
- **Exceptions:** the hold's sentence (M1), and 0065's "121" (N2).
- **owner.md** asks what it should: how long things take to come back, by feel; the plant's times and yield; the four
  looks; the names; the hold. Its pictures are the problem (S2).
- **The PR body** is accurate but for M1's claim and the pictures. "549 pass" matches my run. "How to try it" says to
  begin a new world.
- **The patterns are reused:**
  - the growth table and its resolution follow `SpawnRules`;
  - every change goes through the one door;
  - the counters are for tests;
  - tests play tables of their own (`WorldTables.Game with { Growths = … }`).
  - No second way of doing something was found.

## The checks, in short

- **Exact.** The rule is in the code: a chain is timed from the last due tick, a firing draws no chance, and
  `CatchUp(< T)` runs inside `BringBack`, after the census has counted the chunk and before anything acts in it. Tests
  42 and 44, and probes P2 to P4, all hold.
  - The timers are saved (`ChunkRecord`, through `Regions.Snapshot` as `ChunkCopy.Timers`) and hashed (`Chunk.Hash`,
    so also `Hashing.Kept` and `Regions.Hash`). `keptOff` is saved and hashed.
  - Region format 2 and `world.json` format 3 are in. An m14 world is refused on the title with "made by an earlier
    version of the game … Begin a new world", and left byte for byte (test 32).
- **Nothing spreads.** Only `Building`, `Digging` and `Growth` write tiles.
  - Each writes the one tile it was given, and a timer is set only on the tile that changed or the tile that fired.
  - No listener of `TileChanged` writes a tile.
  - The only way a garden "grows" is through the player: one glowcap gives 1–2 moss, which they can plant again.
- **Fresh luck.**
  - The lots and the yields come from `s.Random`, which is the session's stirred source.
  - A chain's lots come from `Hash.Bits`.
  - A reload stirs new lots for what is set after it, while what was written down stays written: a plant's time is not
    re-rolled.
  - The exact mode is exact (`SavingTests`).
- **Cost.**
  - The check for what is due is `NextDue`, an O(1) read for each chunk in the world.
  - Catching up is at most timers × 4, and is counted (37, 38b).
  - A chunk that is away costs nothing (37).
- **The art.**
  - The four objects keep every rule of the lab: no ink outline (0%), hard edges, and no pure black.
  - All four are painted in code, original, and anchored as the existing objects are.
  - The sprout steps down its own ramp in shadow, now that `Palette.Leaf` is among the ramps for what lies flat.
  - What is wrong is in S2 and S3.

## For the owner, once S2 is fixed

1. Whether 6–12 minutes for roots and 4–8 for stones feel right.
2. The plant: 2–3 minutes to a clump, then 3–5 more to a glowcap, which gives 1–2 moss.
3. The four looks, judged from a frame of the game with the stumps and chips bare.
   - My eye: the stump reads as a beetle at game size (S3).
   - The clump's green against the clay.
4. The names.
5. The hold, once M1 is fixed. And whether a pick that keeps swinging at a stump while held is how it should feel.
6. That worlds of milestone 14 do not open in this build. The owner has already accepted this.
