# m15-growing: answers to review 2

The review is `review-2.md` (of 2bcda73). It found no must and no should, and three new nits, all fixed here. Each fix
has a test that fails when the fix is put back. The full `tools/check.sh` passes: **552 passed, 0 failed**.

## A. A hold begun on tick 1769 hashed as no hold: fixed

- `Hashing.Player` now mixes 0 for no hold, and a hold's tick plus one. A tick is never negative, so the two never meet.
- `GivenBackTests.AHoldSweptBackLeavesEveryStumpItCut` holds that a hold begun on ticks 0, 1, 1769 (0x6E9) and the
  largest hashes apart from no hold. With the old stand-in put back, it fails on 1769.

## B. The opening half of the N5 fix had no test: fixed

`GrowthTests.AWorldOpenedCatchesUpTheChunksItBringsRoundThePlayer` does as the review suggested:

- **The setup.** A world is saved with stones timed in the chunk beside the player's. Its `world.json` is then made to
  say a tick after their due tick, with only the player's own chunk in the world.
- **The check.** Opened, before any tick is played, the chunk beside the player's has been brought back as the world
  opened (`EnsureAround`, after `GameSession.Resume`), and the stones are roots, caught up once.
- **Without the fix.** With `Growth.Resume` doing nothing, they are still stones, and the test fails.

## C. The film's notes outlasted their moment: fixed

- After taking up what fell, the film lets the notes fade, as a player who stood a moment would see
  (`Notes.Shown` + `Notes.Fades`). It holds that none is left before the first frame after the cuts.
- The films, the two full frames, `cut-and-taken.png`, the garden and `docs/shots/now/garden.png` are taken again.
- I looked at every frame. "+6 wood" and "Walking is now level 2" show in none.
- The console's lines for `/time pass` and `/go` stay, as the commands typed. The glowcap behind the hearts in the
  mossdeep frames is in the world.
