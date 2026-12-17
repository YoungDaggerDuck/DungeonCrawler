# m15-growing: answers to review 1

The review is `review-1.md` (of 0668fd2; the last code was c3e0154): 1 must, 3 shoulds, 6 nits. Each fix below has a
test that fails without it: the fault or the review's mutation was put back, and the test was seen to fail. The full
`tools/check.sh` passes: **551 passed, 0 failed** (549 before this round).

## Must fix

### M1. A hold kept off only the last tile it cut: fixed

The player kept one tile. Now it keeps when the hold began.

- `Player.heldSince` is the tick the hold of use began, or nothing while use is let go. It is saved (`heldSince`) and
  hashed, one number however long the hold, and it ends when use is let go and when the player dies.
- A held use strikes no tile whose time began at or after that tick (`Player.KeptOff`). When a timed tile's time began
  is worked out from its own timer: its due tick less what its lot gives (`Growth.Began`). So nothing more is kept for
  the tile.
- So every stump and chip a hold leaves is kept off, however many and in whatever order it goes over them. A stump an
  earlier hold left is cleared by a held sweep, so a floor can be cleared by holding.
- A leftover with no line in the growth table has nothing to come back, and is not kept off.

`GivenBackTests.AHoldSweptBackLeavesEveryStumpItCut` is the review's P1 and more:
- cut A, cut B, sweep back to A and to B, all held: both stumps stand;
- a new hold clears A, and the stumps it cuts itself stand, swept back over or not;
- the tick is saved, read back and in the hash;
- dying ends the hold, though the button is still held.

It fails with the old single tile (P1), and on dying when the death does not end the hold. Decision 0066, CLAUDE.md,
`owner.md` §5 and the pull request say what the code does now.

## Should fix

### S1. The catch-up's boundary is pinned: two tests, and the one real off-by-one fixed

`GrowthTests.ACatchUpStopsWhereNearPlayWouldHaveStopped`:

- **On the tick a `/go` brings the chunk back.** Stones become roots exactly a minute after they are laid. A pick
  strikes on the tick before the due tick, on it, and on the tick after, near and on coming back by `/go`, and must
  strike the same. Near, the strike comes before the tick's growth: stones on the due tick, roots after.
  - It fails with `CatchUp` firing through `TickNo` (it strikes roots on the due tick).
  - It fails with `CatchUp` firing through `TickNo − 2` (it strikes stones on the tick after).
- **Between ticks (N5, fixed).** `CatchUp` now fires through the last tick whose growth step has run
  (`Growth.through`). That is the tick before, within a tick; and the tick just played, between ticks. It is set by
  `Growth.Step` and on opening by `GameSession.Resume`, so nothing more is saved.
  - Within a tick, nothing changes.
  - As a world opens, a chunk `EnsureAround` brings back is now caught up through the saved tick, as a chunk that
    stayed would be.
  - The test brings a chunk back between ticks after its due tick has been played, and finds roots. It fails with the
    old `TickNo − 1`.

### S2. The films and the garden show the stumps and chips bare: fixed

- `GrowthFilmTests` now has the player walk over what fell, after the cuts and before any frame. The wood and the stone
  are in the bag, and every stump, chip and sprout lies bare.
- `docs/shots/m15/cut-and-taken.png` is that moment at full size, for `owner.md` §3.
- Each frame back in the start room waits `PlaceName.Hold` + 0.2 s, so the name at the top is "Clay Hollows", not
  "Mossdeep".
- Every caption says where the frame is: "In the start room, …", "In mossdeep, far from the start, …", "Back in the
  start room, …".
- `docs/shots/m15/` (both films, the two full frames, the garden) and `docs/shots/now/garden.png` are taken again. The
  garden now shows the roots and stones back, bare, and the wood and stone in the hotbar. I looked at every frame.

### S3. The stump reads as a beetle: an art round, redrawn

Round J, in `docs/art/log.md`:

- **What changed:** one stub, cut off low. Its face is the wood's middle tone, with a ring a step lighter round a dark
  heart, in a rim of bark; under it a band of bark, lit on its left. The roots it fed run out sideways along the floor
  at its foot, lit on their tops as the roots are, not hanging below. No second stub.
- **What was seen:** at the game's size, beside the roots, loose stones and chips, in the film with the drops taken
  up (`cut-and-taken.png`), it reads as a small cut stump with roots spreading from it, darker than the roots.
- **No pin:** it is shown, not scored, and no group's score moved.

## Nits

- **N1** (the lot and dying, untested): fixed.
  - `TimerTests` holds that two chunks differing only in a timer's lot hash differently.
  - `GivenBackTests` holds that dying ends the hold.
- **N2** ("121"): fixed. Decision 0065 now says "121, or up to 170 on the tick of a jump".
- **N3** (the glowcap's teal written twice): fixed. `Palette.Glowcap` is one ramp, which the glowcap's caps and the
  clump's buds both take, and it is among `Palette.Ramps`.
- **N4** (firing is O(timers in the chunk)): left as it is. A chunk holds at most 256 timers a layer, and the worst
  case measured (49 full chunks, 15,000 firings) is a single tick of some tens of milliseconds. The reverse order is a
  small change if it ever matters.
- **N5** (a chunk brought back between ticks waits a tick): fixed, under S1.
- **N6** (a loop not through the first line is refused as too long): fixed. The chain is walked with the lines it has
  met, and any line met twice is refused as "it does not end". The table test refuses A → B → C → B so.
