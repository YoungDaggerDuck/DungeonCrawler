# m11-sound: review 3 (the final look)

Reviewer: the same agent as reviews 1 and 2, under the same rules.

**What was reviewed:** `218816d..bdeca8e`. That is the merge `eda1d21`, the fixes (the code is in `8f2f30c`, a
commit named "wip", and the docs in `01eb951`), and `099ff74` and `bdeca8e` (log and answers).

**What was run:**
- `tools/check.sh` in full: 430 passed.
- 10 mutations undoing round 2's fixes.
- Throwaway probes, since deleted. The binaries were then rebuilt from the clean tree.

`git status` is clean.

**Counts: 0 must fix, 0 should fix, 2 nits.** Every finding of review 2 is closed.

**Sound is ready for the owner.**

---

## 1. The merge lost nothing

`eda1d21` has two parents: `218816d` (m11) and `1fef948` (`work-process`).

| Checked | Result |
| --- | --- |
| Merge against `work-process`, its own files | `board.md`, `process.md`, `m12-world/*` and `m13-structures/brief.md` are identical: nothing of `work-process` was dropped. |
| Merge against m11, outside `docs/work` | No difference: no code or doc of the milestone was lost. |
| `docs/work/m11-sound/brief.md`, the one conflict | Resolved by keeping `work-process`'s new "Read" line and a single done-when 11. That is the builder's wording, which quotes the owner word for word and adds a clause saying how it is built. Nothing else in the brief moved. |

## 2. Review 2's findings

| Finding | Now | How it was checked |
| --- | --- | --- |
| M-R1 No CI, PR in conflict | **Closed** | See CI below. |
| S-R2 Figure hangs a pixel up at a wall | **Closed** | Probe: pressed into walls and corners (west, north, north-west and south-east) from 10 starting points each, through `Hands`; 0 of 40 left the figure raised. Sliding along a wall, the bob goes on in time with the steps: 6 steps, 7 rises, 6 falls in 2 s. `Striding` decides nothing, so it is rightly not saved or hashed; only `Scene` reads it. Two undoings fail `StepTests`: the bob by `Walking`, and `Striding` always true. |
| S-R3 The stop's notice is untested | **Closed** | `Running.TellSoundStopped` is called every frame by `App`. Three undoings fail `VolumeTests.TheSoundStoppingIsToldOnce`: not adding the notice, telling it every time, and not adding it to the details. |
| N-R4 A stop and a song carried in the wrong order | **Closed** | The music's stop is a setting now. Probe: songs, stops and volumes posted at random over 600 blocks and replayed from the log came out offline equal to live, to the bit. The largest step was 0.029, against the music's own 0.044. Queuing the stop again fails `AFullQueue…`. |
| N-R5 The book takes unchecked scores | **Closed** | Removing `Check(score)` fails `TheBookKeeps…`. |
| N-R6 N5 untested | **Closed** | Two undoings fail the same test: `Copy` returning its argument, and a broken instrument taken. |
| N-R7 A shove counts as walking | **Left**, as allowed | For the owner to feel. |
| N-R8 The answers overstated | **Closed** | Granted in `answers-2.md`. |

## 3. CI

`bdeca8e` is **green**, as are `099ff74` and `eda1d21`:

- Linux: 430 passed.
- Windows: the 372 plain tests passed. Its package start prints the expected "No sound: no sound device could be
  opened (No default audio device available).", since the runner has no sound card.
- Artifacts: both packages, both sets of screenshots, the art lab and `sounds`.

PR 14 is now `mergeable: true`, `mergeable_state: clean`.

## 4. Anything new

**Nits:**

- **A song number of -2 now means a quick stop.** `MixOrder.Song(-2)` is carried as a 20 ms stop (`Mixer.cs:123`,
  `QuickSilence`). `MixOrder.Song` documents that "a song number below 0 is silence", which fades over 2 s. A
  probe confirmed it. Nothing in the game posts -2, since `Soundscape` gives -1 for an unknown name, so it cannot
  be reached. Use a value no caller can give (`int.MinValue`), or refuse below -1 in `MixOrder.Song`.
- **A commit called "wip".** `8f2f30c` holds all of round 2's code under the message "wip"; `01eb951`, which
  follows it, holds only the docs. A squash merge, or a reworded message, would keep the history readable. That
  is the lead's to choose.

**Nothing else was found.** The new code reads right in each place:

- The stride and the bob agree everywhere probed:
  - diagonals;
  - along walls;
  - stop and start;
  - across a save and load;
  - at walls and corners.
- Settings are read per block, and the replay from the log is still exact.
- The book now refuses scores a text could not make.
- 430 tests pass, here and on CI.

**What remains for the owner** is in `docs/work/m11-sound/owner.md`:

- how each sound and the two pieces sound;
- the default volumes and the +6 dB lift on sounds;
- the step cadence;
- whether the music should be spread from left to right, and whether the cave wants reverb;
- whether to hush the music while paused.
