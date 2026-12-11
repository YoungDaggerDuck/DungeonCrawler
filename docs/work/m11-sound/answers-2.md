# m11-sound: answers to review 2

Each finding of `review-2.md`, and what was done. The merge is `eda1d21`; the fixes are in one commit after it
(its id is in `progress.md`). For each fix below the fault was put back and the named test failed.

## Must fix

- **M-R1 CI has not run: the pull request was in conflict. Fixed.** `work-process` was merged into `m11-sound`
  (a merge, `eda1d21`), keeping one done-when 11 (the builder's, with a clause saying how it is built) and the
  brief's new "Read" line. Pushed; CI's run on the merge and on the fixes is in `progress.md`.

## Should fix

- **S-R2 The figure hangs a pixel up walking into a wall. Fixed.** `Player.Striding`, true on a tick the player
  walked and the body moved (for the picture alone: it decides nothing, so it is not saved), and the bob is
  `Striding && Stride >= 0.5`. Test: `StepTests.StandingStillOrWalkingIntoAWallMakesNoStep` presses into the
  west wall from x = 3.0, 3.3, 3.6 and 3.9 through the window's code and finds the figure on the ground each
  time. The bob by `Walking` fails it.
- **S-R3 The telling of a stopped sound is untested. Fixed.** The once-only telling moved from `App` into
  `Running.TellSoundStopped`, which the window calls every frame with `AudioOut.Stopped`. Test:
  `VolumeTests.TheSoundStoppingIsToldOnce` (asked five times: once on the title's notices and the console's
  details, once in a world's notices). Not adding the notice fails it, and so does telling it again.

## Nits

- **N-R4 A queued stop and a song asked as a setting in the wrong order. Fixed.** A stop of the music is a
  setting now too (the song wanted, as a quick silence over 20 ms), so the last asked wins. Test:
  `MixerTests.AFullQueueRefusesAnOrderRatherThanWait` (song then stop: silence; stop then song: the song).
  Queuing the stop again fails it. Decision 0040.
- **N-R5 `SongBook` takes unchecked scores. Fixed.** A score is held to what a text would make: tempo 20 to 400,
  notes in order, inside the song, on its instruments. Test:
  `SongTests.TheBookKeepsItsOwnInstrumentsAndRefusesWhatCannotBePlayed` (a tempo of 1e300, notes out of order,
  a note past the end: each refused). Removing the check fails it.
- **N-R6 N5 untested. Fixed** by the same test: an instrument changed after the book is made changes nothing it
  plays, and an instrument with no partials, or a level not finite, is refused. `Copy` returning its argument
  fails it.
- **N-R7 A shove counts as walking. Left as it is**, as the review says it may be: a step is ground gone while
  walking, and real pushes give a step or so. For the owner to feel.
- **N-R8 The answers overstated. Granted.** In round 1, M4's window half and N5 had no test that failed without
  them, and N10 has none. Both of the first two have one now (S-R3, N-R6). N10 (closing fades the sound) is
  still tested only through the fades it uses.
