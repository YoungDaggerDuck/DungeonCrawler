# m11-sound: review 2 (the second look)

Reviewer: the same agent as review 1, under the same rules.

**What was reviewed:** the round's diff, `ef27fe1..218816d` (`073f801` fixes, `218816d` docs).
**What was read:** `answers-1.md`, `owner.md`, the brief's new done-when 11, and every changed file.

**What was run:**
- `tools/check.sh` in full, twice: 428 passed each time, about 80 s.
- Round 1's probes again, rewritten for the new code.
- New probes of the stride.
- 22 mutations, each undoing a fix. Each file was restored at once, and the binaries were rebuilt from the clean
  tree at the end.
- The renders, measured again.

`git status` is clean.

**Counts: 1 must fix, 2 should fix, 5 nits, all new. All 9 must and should findings of review 1 are closed.**

Gravest: **CI has not run on the fixes.** PR 14 cannot be merged into `work-process`, because both branches add
done-when 11 to `docs/work/m11-sound/brief.md` in different words. GitHub makes no `pull_request` run for a PR in
conflict. The last CI run is still the green one on `ef27fe1`.

---

## Review 1's findings

| Finding | Now | How it was checked |
| --- | --- | --- |
| M1 Song switch within 2 s cuts the fading song | **Closed** | Probe: cave, then the title, then the cave again, 0.3, 0.8 and 1.5 s into the fade. The step at the switch equals the control: 0.0169 against 0.0169, 0.0246 against 0.0227, and 0.0319 against 0.0319. Before the fix it was 0.041 against 0.023. The title and the cave in turn every 0.25 s for 5 s gave a peak of 0.73 and a largest step of 0.032 (the music's own is 0.044), with no notes dropped. Two undoings each fail `ASongAskedForWhileAnotherFades…`: cutting the notes already fading at a second change, and a 5 ms fade. |
| M2 The seam test cannot fail | **Closed** | The test now compares the looped song with the same song written out twice, to within 1e-6. Cutting every ringing note at the wrap fails it. |
| M3 Fall-off not tested | **Closed** | No fall at all fails the test, and so does a fall that is linear rather than squared. The check through the mixer (4 against 15 tiles) is good. |
| M4 A fault on SDL's thread | **Closed** for the device. **Not quite** for the window: see S-R3. | Removing the early return in `Pull` fails `APullThatFails…`. |
| S1 The size kept by `Running` | **Closed** | Dropping `SizeChanged` from the condition fails `VolumeTests`. |
| S2 Keys and gamepad on the volume buttons | **Closed** | Arrows that wrap, and X going up, each fail the test. |
| S3 Settings lost to a full queue | **Closed** | Putting volumes back into the queue fails 4 tests, including the live-equals-offline one. A side effect is nit N-R4. |
| S4 Parser bounds | **Closed** | An unbounded tempo fails `ABarTooLong…`. A side door is nit N-R5. |
| S5 Volumes of a `--seed` world leak | **Closed** | Not reading the volumes back fails `AWorldOfSeedKeepsNoVolumeNowOrLater`. |
| N1 Renders end mid-note | **Closed** | Measured: all 86 files (83 takes, 2 songs, `play.wav`) now end on exactly 0. Removing the fade fails `SoundRenderTests`. |
| N2 Music is mono; N8 reverb and echo | **Left for the owner** (`owner.md`) | Agreed. |
| N3, N4, N6, N7, N12, N13 | **Closed** | Docs read; the stable sort read; the wider quotes check found and removed a real `""`. |
| N5 Instruments copied | **Fixed but untested** | Making `Copy` return the instrument itself fails none of the 12 tests matching Song, Music and TheMixersThread. See N-R6. |
| N9 Garbage-collection pauses; N10 closing fades | **Accepted as answered** | — |
| N11 The mixer starts at full volume | **Closed** | Starting at full fails `ABusVolume…`. |
| Untested 2 s fade; note start to the sample | **Closed** | A 5 ms fade fails the new test. Notes 48 samples late fail `ANoteStartsOnItsOwnSample`. |

---

## Done-when 11: footsteps keep time with movement

The design is right. A step falls each time `walked` (the distance actually moved while walking, which the
walking skill already keeps, saves and hashes) passes a tile. The bob is `Walking && Stride >= 0.5`.

`StepTests` is good. Each of these undoings fails it:
- steps timed by the clock;
- steps counted from the push asked for rather than the way gone;
- the bob by the clock;
- the bob half a stride out of phase.

The probes, using `Play` and `Hands` with the simulation's own numbers:

| Case | Result |
| --- | --- |
| Diagonal | 17 steps over 17.66 tiles in 4 s: one a tile, on the true distance. |
| Sliding along a wall (diagonally into the north wall) | 12 steps over 12.46 tiles, about 0.71 of full speed: in time with the actual movement. |
| Stop and start | Letting go at 0.745 of a stride, the player slides 0.38 tiles more. The slide is not walking, so it counts nothing: no step and no bob. Starting again, the step comes 0.295 tiles on, so the stride across a stop is about 1.4 tiles of ground. Steps and bob agree; no action. |
| Save and load | Kept at 0.609 of a stride, read back at 0.609. The next step comes after 6 ticks in both the straight run and the loaded one. `Walked` is saved, clamped and hashed. |
| `play.wav` | Step bursts at about 2.30, 2.53, 2.76 and 2.97 s: about 4.4 a second, as `owner.md` says. |

**Walking into a wall:** this one looks wrong (S-R2 below).

---

## New findings

### Must fix

**M-R1. CI has not run on the round's commits: PR 14 cannot be merged.**

PR 14's head is `218816d`. GitHub gives `mergeable: false`, `mergeable_state: dirty`. Asked by `head_sha`,
there are 0 runs for `073f801` and 0 for `218816d`; the last CI run is the green one on `ef27fe1`.

The cause is `docs/work/m11-sound/brief.md`. The lead's `work-process` added done-when 11 ("Footsteps keep time
with movement (…"footsteps should be tied to move speed")…"). The builder's `073f801` added its own done-when 11
in other words. `git merge-file` on the three versions reports the conflict. With a conflict, GitHub makes no
`pull_request` run (the workflow triggers only on `pull_request` and on pushes to `main`), so 428 tests have been
seen green only on this machine.

**Fix.** Merge `work-process` into `m11-sound`, keeping one done-when 11 and the brief's other change on
`work-process` (its "Read" line), and push. Then see CI green on that commit before the gate.

### Should fix

**S-R2. The figure hangs a pixel up while walking into a wall.**
`src/Game.Client/Rendering/Scene.cs:64`.

**What is wrong.** Pressing into a wall leaves `Walking` true and `Stride` frozen. If the stride stopped at 0.5
or more, the figure stays raised a pixel, motionless, for as long as the key is held. Before, it bobbed in place
by the clock.

**Probe.** Walking into the west wall, through `Hands`, for 2 s from four starting points:

| Starting x | Stride | Figure height |
| --- | --- | --- |
| 3.0 | 0.750 | 1 |
| 3.3 | 0.050 | 0 |
| 3.6 | 0.350 | 0 |
| 3.9 | 0.650 | 1 |

So which it does depends on where the player started from. The same happens at a corner, or anywhere a push
moves nothing.

**Fix.** Bob only while the stride moves. For example, give the player a `Striding` that is true on a tick its
body moved, and use `H = player.Striding && player.Stride >= 0.5 ? 1 : 0`. Add a line to
`StandingStillOrWalkingIntoAWallMakesNoStep`: walking into a wall, the figure stands on the ground.

**S-R3. The window telling of a stopped sound is untested.**
`src/Game.Client/Program/App.cs:180-186`.

**Mutation.** The line that adds the `Stopped` notice was deleted. `APullThatFails…` and `SoundDeviceTests` both
still pass. The device half of M4 is tested; the half the player sees ("says why, once") is not.
`answers-1.md` says every fix has a test that fails without it, which is not so here.

**Fix.** Do as was done for the volumes: move the once-only telling into `Running`. For example,
`Running.Update` takes, or is given, the device's `Stopped` sentence and adds it once to the notices of the
title or the world. Test it there: told once on the title, and once in a world, not again a frame later.

### Nits

- **N-R4. A queued stop and a song asked as a setting can be carried in the reverse order.**
  Probe: `Post(Song(title))` then `Post(StopAll(Music))` before a block, and the title plays (`SongNow` 0). The
  queue is drained first, then the settings, so a stop posted after the ask is undone by it. Nothing reaches
  this today: only `App.Dispose` posts `StopAll`. Either say so in 0040, or make the music's stop a setting too
  (an ask of song -1 with the short fade).
- **N-R5. `SongBook` takes scores it has not checked.** `new SongBook(instruments, IEnumerable<Score>)`
  (`SongBook.cs:23`) is public and takes a `Score` made by hand as it is. That bypasses the new bounds: a
  `Tempo = 1e300` would hang `Render` again, and unsorted notes would be skipped by `Advance`. Check the tempo,
  the order and the range of notes in the book, or keep this constructor for tests only.
- **N-R6. N5 has no test.** Nothing checks that the book copies its instruments, nor that it refuses one that is
  not whole. Making `Copy` return its argument fails no test. One check of each would do: change a partial after
  making the book and hear no difference; a book with an empty `Partials` throws.
- **N-R7. A shove counts as walking.** Steps count all the ground gone while a direction is held, so a shove
  while walking gives a quick run of steps, even backwards. The probe used an exaggerated shove of 600 art pixels
  a second: 3 steps in 0.5 s over a 2.99-tile path, while ending 1.17 tiles back. With real pushes (150 or less)
  it is a step or so. It is the owner's to feel, and fine to leave.
- **N-R8. The answers overstate a little.** They say "every fix has a test that fails without it", but N5 and
  M4's window half have none (N10 says so honestly). Worth a word when they are answered.

---

## Anything else the fixes broke

Nothing else found.

- **Live equals offline:** it still holds with settings read per block. Volumes and the song are logged as they
  are carried out, and a replay posts them back to the same place in the same block. The live-equals-offline
  test and the dummy-device test both pass, and putting volumes back into the queue breaks the right tests.
- **Rapid song changes:** no notes are dropped, the peak is 0.73 at full music volume, and nothing clicks.
- **Closing:** `App.Dispose`'s `Thread.Sleep(60)` is the window's last act, outside `Engine.Audio`, and 0041
  says so.
- **Settings:** the defaults are written once now: 6 and 8 in `PauseMenu`, with `Settings` worked out from them.

**Renders:** all 86 files end on 0 (review 1 said "86 effect takes"; there are 83, plus 3 other files), nothing clips, and the levels are unchanged from round 1: cave -3.4 dB peak,
title -4.3, play -6.6.

**Docs:** 0040–0044, CLAUDE.md, the CHANGELOG and structure.md are true to the code, with N-R4 the one gap.
`progress.md` gives the count of 428.
