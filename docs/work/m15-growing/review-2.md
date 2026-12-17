# m15-growing: review 2 (the second look)

This review looks at fix round 1, `git diff 0668fd2..2bcda73` (one commit, `2bcda73`), against `review-1.md` and
`answers-1.md`. Every probe and mutation was reverted, and `git status` is clean. The probes are kept at
`/tmp/work/m15-growing/probes/ZzReviewProbes2.cs.txt`.

## Counts

- **Must fix: 0.**
- **Should fix: 0.**
- **Nits: 3** (new).

**Findings from review 1:**

| Finding | Now |
| --- | --- |
| M1 | closed |
| S1 | closed |
| S2 | closed |
| S3 | closed, the look left to the owner |
| N1, N2, N3, N6 | closed |
| N4 | left, and the reason is accepted |
| N5 | fixed, but half of the fix is untested (nit B) |

**Verdict: m15 is ready for the owner.**

## What was run

### The full suite

The full `tools/check.sh` at `2bcda73` gave **551 passed, 0 failed** (226.6 s, under load from the m16 builder;
`r2-full.log`). Nothing failed, so nothing needed a rerun on its own.

### Probes

These ran in a throwaway file, now deleted. The log is `r2-probes.log`. Five of the six pass; the hash probe fails, and
that is nit A.

**One hold over a row:**
- The row is 4 earth walls, 2 roots and 2 loose stones.
- The hold digs every wall, cuts the roots and takes the stones.
- Swept back over all of it while still held, it leaves the stumps and chips (`root-stump root-stump stone-chips
  stone-chips`).
- The hold does not get in the way of digging a row of walls.

**Placing while held:**
- A held torch placed a row of 5.
- Held earth placed a row of 5 walls.
- Placing never asks `KeptOff`.

**Held through a stump's return** (the stump grows back to roots after 5 s):
- One 12 s hold cut the roots at tick 1.
- The stump grew back at 301, and the hold cut the roots again at 316.
- The same happened at 616 and 631.
- Each new stump stood. A hold begun before something came back works on what came back, and keeps off what it leaves
  in its turn.

**Saved and opened mid-hold:**
- One hold of 1,600 ticks ran over the start room's 15 roots and stones, forward and back, with growths of seconds.
- It cut or took 30 times and **cleared nothing it left**.
- It was saved at ticks 200, 401, 777 and 1100 (`HeldSince` set each time), opened, and played on.
- Each ended with the hash of the run played straight through.

**Review 1's P4, on the new catch-up:**
- 4,983 timers.
- Saved 12 times, while chunks came back one by one and across the edge of what is kept.
- Each save was opened and played on to the same end.
- So N5 did not shift exactness.

**The hash of a player held since tick 1769 (0x6E9):** it equals the hash of a player with no hold. This is nit A.

### Mutations

Each was reverted. The milestone's tests were run with `--plain`; the logs are `r2-mut-*.log`.

| Mutation | Result |
| --- | --- |
| `CatchUp` through `through + 1` | caught: `GrowthTests.ACatchUpStopsWhereNearPlayWouldHaveStopped` |
| `CatchUp` through `through − 1` | caught: the same test |
| `Growth.Resume` does nothing (`through` not set at opening) | **survives** (nit B) |
| `began >= since` made `>` (a stump cut on the hold's first tick) | caught: both of `GivenBackTests`' hold tests |
| The hold not ended while dead (the `!Alive` branch) | caught: `AHoldSweptBackLeavesEveryStumpItCut` |
| The hold not ended in `Die` | survives, which is harmless: the `!Alive` branch ends it on the same tick |
| The hold not ended on release | caught: both hold tests |
| `HeldSince` left out of the hash | caught: `AHoldSweptBackLeavesEveryStumpItCut` |
| `heldSince` not written to the save | caught: the hold test, `SavingTests` and `CraftingTests`' save test |
| Loop check back to `next == first` | caught: `AGrowthTableThatWillNotDoIsRefusedWithASentence` (A → B → C → B) |

## Review 1's findings

### M1 (the hold swept back): closed

`Player.heldSince` together with `Growth.Began` (the due tick less what the lot gives) is a good answer. It keeps one
number, it needs no list, and it is exact near or away, because `Began` comes from the timer itself.

**Does the A–B–A sweep keep both stumps?** Yes. `AHoldSweptBackLeavesEveryStumpItCut` sweeps A, B, A, B, and my
mid-hold probe swept 15 targets forward and back. Nothing the hold left was cleared.

**Does it bite anything else held?** No:
- **Walls:** they have no timer, so they are never kept off. A held row is dug.
- **The sword:** its item has no `Harm`, so a sword never strikes a tile.
- **Placing earth and torches:** it goes through `Building` and never asks `KeptOff`.
- **A hold begun before a stump that came back during it:** it cuts what came back, and keeps off the new stump.
- **Saved and loaded mid-hold:** it plays on to the same end.
- **One trade-off, stated in 0066:** a clump that grows from a sprout during a hold is kept off. Glowcaps, roots and
  stones are the ends of their lines and are never kept off.

**Is it saved and hashed?** Yes, as `heldSince` in `ThingsJson` and in `Hashing.Player`. But the hash has one
collision (nit A).

**Does the new test fail on the old rule?** Yes. It is P1 plus a second hold, and it fails on four of the mutations
above.

### S1 (the catch-up's boundary): closed

`ACatchUpStopsWhereNearPlayWouldHaveStopped` returns on the due tick and on either side of it, and compares each with
near play. It fails under both of review 1's off-by-one mutations, now written as `through ± 1`. The builder was right
that the code was right: my P2 passed on the old code.

### N5 (catching up between ticks): fixed

`through` is the last tick whose growth step ran. A chunk brought back between ticks is now caught up through the tick
just played.
- It is **exact**: `through` equals `TickNo − 1` within a tick, before the growth step, and `TickNo` between ticks. It
  can be worked out again at any moment, so it is rightly not saved.
- P4 and `SavingTests` hold.
- The `Resume` half is not tested (nit B).

### S2 (the owner's pictures): closed

I looked at every frame of both sheets, and at full size at `cut-and-taken.png`, `near-5-min.png`,
`away-back-12-min.png` and `garden.png`.
- The wood and the stone are in the hotbar (2 stone, 6 wood). Every stump, chip and sprout lies bare.
- The new `cut-and-taken.png` shows the moment of cutting.
- The two frames back in the start room read **"Clay Hollows"**.
- Each caption says where the frame is.
- In the garden, the roots and stones that came back are seen bare.

One cosmetic point, which is not a finding: the notes "Walking is now level 2" and "+6 wood" stay at the top right for
up to 8.5 minutes of game time in the films. The notes fade in real time, and `/time pass` lets little of it go by. It
does no harm.

### S3 (the stump's look): closed; the look is the owner's

Round J draws one low stub, in the wood's middle tones, with a dark heart, darker than the roots. The roots' ends run
sideways along the floor.
- **Beside the roots, the chips, the loose stones and the glowcaps** (`pics/r2-cut-zoom.png`), it no longer reads as a
  creature. It reads as a low cut stump or log end with roots running out from it.
- **One thing for the owner:** the heart is a short dark dash across the face, which can read as a slot or a closed eye.
  A rounder heart would read more as a cut ring. owner.md §3 already asks the question, and says this is the third look.
- **The art rules hold:**
  - no ink outline (`root-stump 0%`);
  - hard edges and no pure black (32 things kept);
  - no group's score moved, and nothing was pinned;
  - it stays inside its tile (`TerrainTests` green).
- **N3:** `Palette.Glowcap` is used by both the glowcap and the clump, with the same values, so the glowcap's pixels
  have not changed.

### The nits

- **N1, N2, N6:** fixed and tested (two lots hashed apart; 0065's count; a loop that does not pass through the first
  line).
- **N4:** left. The reason holds: at most 256 timers a layer, and the worst measured case is one jump tick of tens of
  milliseconds. Agreed.

## New nits

### A. A hold begun on tick 1769 hashes the same as no hold

`src/Game.Sim/Sim/Hashing.cs:70`: `Mix(h, p.HeldSince is { } since ? (ulong)since : 0x6E9UL)`. The stand-in for
"no hold" is 0x6E9, which is tick 1769: about 29 s into any session.

The probe shows `Hashing.Player` giving the same value for `HeldSince = 1769` and `HeldSince = null`. So a compare by
hash cannot tell those two states apart at that one tick.

**Fix:** mix `since + 1` against `0`, since a tick is never negative. Or mix a flag first, then the tick.

### B. The opening half of the N5 fix has no test

`Growth.Resume`, called from `GameSession.Resume`, sets `through` as a world opens. Replaced with nothing, the whole
suite passes.
- The between-ticks test brings a chunk back in a running session, where `Growth.Step` set `through`. That never
  reaches `Resume`.
- Only `SavedGame.Open`'s `EnsureAround`, run when the chunks round the player are not all in the save, needs `Resume`.

**Fix:** one check. Write a save whose `world.json` lists only the player's chunk as loaded, with an overdue timer in a
neighbour. Open it, and before any step, find the neighbour grown.

### C. The film's notes outlast their moment

Cosmetic, and only if a frame is taken again: the "+6 wood" and "Walking is now level 2" notes stay through
`/time pass` in the films (see S2). Taking the first frame after `hands.For` until the notes fade would clear them.

## Docs

- **Decision 0066** says what the code does: `heldSince` and `Growth.Began`; every stump and chip a hold leaves is kept
  off; an earlier hold's stump is cleared by holding; a clump that grows during a hold is spared; the pick swings at
  nothing; the hold ends on release and on death.
- **CLAUDE.md** ("What a place gives back" and "Long waits are a time written down"), **decision 0065** (the catch-up's
  rule, and "121, or up to 170 on the tick of a jump") and **the art log** (round J) are true.
- **owner.md** points the owner to the bare frame in §3, and §5 asks the right question: does a pick swinging at nothing
  feel right?
- **PR 18's body** is up to date at `2bcda73`, and every line in it is true:
  - the hold;
  - the catch-up, on the due tick and either side of it;
  - the new picture, `cut-and-taken.png`;
  - the light stamps, citing the 23 a plain `/go mossdeep` makes;
  - "551 pass".
- The CHANGELOG, the README and the roadmap still say "a new press clears it", which stays true.

## For the owner

Unchanged from review 1, now with pictures that show the things themselves:
1. Whether the times feel right: roots back in 6–12 minutes, stones in 4–8, and the plant 2–3 plus 3–5 minutes.
2. How the four new things look, judged from `cut-and-taken.png`. The stump is in its third look.
3. Whether the clump's green is too bright on the clay.
4. The names.
5. The hold, and the pick swinging at nothing.
6. That worlds of milestone 14 do not open in this build, which the owner has already accepted.
