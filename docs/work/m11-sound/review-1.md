# m11-sound: review 1

Reviewer: a fresh agent (Opus), independent of the builder. Reviewed `m11-sound` at `ef27fe1` (seven commits on
`work-process`; the pull request's own diff is `work-process...m11-sound`, three dots: the two-dot diff also shows
`work-process`'s later board and plan commits as removals, which the branch does not make).

Read: CLAUDE.md, `docs/work/process.md`, the brief, `progress.md`, `renders.md`, `docs/structure.md`, guide §2,
§4, §7, §8.1–8.2, §10 and §11, decisions 0040–0044, and every file of the diff.
Ran: `tools/check.sh` in full three times (421 passed, about 75 s each time), throwaway probes (since deleted)
and 25 mutations, each restored at once; `git status` is clean. Measured every WAV in `build/sounds/` with
Python and numpy. CI: one run on `ef27fe1`, green (below).

**Counts: 4 must fix, 5 should fix, 13 nits.**

Gravest: a song asked for while another is still fading cuts the fading one dead. Leave a world for the title,
then press Continue within 2 s, and the cave's notes stop on a block boundary (M1).

---

## Must fix

### M1. A song asked for while another fades cuts the fading one dead
`src/Engine.Core/Audio/Mixer.Music.cs:39-55` (`StartSong`, `StopMusic`) and `:67` (notes of neither song are
dropped).

**What is wrong.** There is one `fading` slot. `StartSong` calls `StopMusic`, which puts `playing` into
`fading`. Whatever was fading before is thrown away, and at the next block `MixMusic` sets every one of its notes
`On = false` (line 67). That breaks guide §10 and CLAUDE.md: "Nothing starts or stops dead … a song fades over
2 s".

**Scenario.** You play a world (the cave's song) and choose "Save, go to title", so the title's song starts and
the cave's fades. Within 2 s you click Continue, or New world and Begin, and `Playing`'s constructor asks for the
cave again. The cave's song that was fading is cut dead at a block boundary. Title, world, title within 2 s does
the same. Both are easy to do by accident.

**Measured** (offline, the game's own songs): 0.3 s into the fade, the cut notes peak at 0.078 in the 10 ms
after the switch. The step at the switch is 0.041, against 0.023 for the same moment without the second
switch. That is near the music's own largest transient (0.044 over 6 s), but it falls on held pad and bell notes,
so it is heard as a tick.

**Fix.** Never drop a fading song's notes. Either keep a few fading slots (two or three `SongPlay`s, each with
its own gain), or give each note a gain of its own that ramps to 0 over `Mixer.Stop` samples when its song is
dropped. Add a test that switches songs twice within 2 s and measures the largest step at the second switch
against the same moment without it.

### M2. The seam test cannot fail on a cut at the seam
`tests/Game/MusicTests.cs:57-59` (and `SongTests.AMixerPlaysASongAsItGoesAndLoopsIt`).

**What is wrong.** The check is `atSeam <= before * 1.1`: the largest step within ±50 ms of the seam, against the
largest step anywhere in the 8 s before it. Bell attacks set that bound high (0.054 in the cave's song), so a dead
stop of everything ringing over the loop stays under it.

**Mutation.** At the wrap (`Mixer.Music.cs:97`) every note was cut:
`for (q…) notes[q].On = false`. Both `MusicTests.BothPiecesLoadAndLoopWithoutASeam` and
`SongTests.AMixerPlaysASongAsItGoesAndLoopsIt` still passed. (A gap of one step at the seam is caught.)

**Fix, verified by a probe.** Make the seam test exact: render the song looped, and render the same text with
the bars of its chords and melodies written out twice, then compare them over the first pass and 8 s more. On
the current code the two differ by at most 1.2e-7 before and across the seam. The difference is float summation
order, because `notes.Sort` at `Song.cs:156` is not stable (nit N12). With the mutation they differ by 0.4. Use a
tolerance of about 1e-5, or make the sort stable and compare to the bit.

### M3. "Fainter with distance" is not tested: a sound as loud at 21 tiles as at 1 passes
`tests/Game/SoundTests.cs:124-130`.

**What is wrong.** The loop checks `gain <= last && gain > 0` going outwards. A gain that stays at 1 out to the
edge of hearing satisfies it.

**Mutation.** `Soundscape.Placed` (`Soundscape.cs:125`) was changed to `double near = 1;` (no fall at all).
`ASoundIsHeardFromItsSideAndFainterWithDistance` passed, and so did every other test.

**Fix.** Check that the gain falls strictly: 3 tiles quieter than 2.5, 10 quieter than 3, 20 quieter than 10,
and about `((22 - d) / 19.5)^2` at a few distances. Also check through the mixer that a stone breaking 4 tiles
away is louder than one 15 tiles away.

### M4. A failure on SDL's thread does not stop the sound, as decision 0041 says, and the player is never told
`src/Engine.Fna/Audio/AudioOut.cs:109-134`, `docs/decisions/0041-sound-out.md:19`,
`src/Game.Client/Program/App.cs:82`.

**What is wrong.** Decision 0041 and the code's comment both say: "catches anything thrown … and then stops the
sound". The code sets `failed = 1`, then on every later pull calls `mixer.Render` again. The guide's "silent and
says why" is also not kept for a failure after start: `App` reads `sound.Playing` once, at start-up, and never
again.

**Probe.** A song whose first note is on a broken instrument (no partials) was played through the dummy driver.
After the throw, `Playing` became false, but pulls went on (15 → 43 in 0.6 s), each one throwing again. The
mixer's blocks stayed at 4, so it was wedged, and nothing was said. The probe also showed two more problems:

- Each throw allocates on SDL's thread, against "makes nothing".
- After a passing failure, sound plays on while `Playing` says false.

**Fix.**
- Once `failed` is set, return from `Pull` at once, so that SDL plays silence.
- Give `AudioOut` a reason, such as "No sound: the sound stopped (…)" taken from the exception. `App` checks it
  each frame and says it once, as a notice and on the console.
- Test it with the broken-instrument song through the dummy driver.
- Or, if retrying is what is wanted, correct the decision and the comment, and still tell the player.

---

## Should fix

### S1. Saving the interface size moved from `App` to `Running` with no test
`src/Game.Client/Program/Running.cs:125`.

**Mutation.** `playing.Interface.SizeChanged ||` was dropped from the condition, so the size is never kept. All
95 tests matching Title, Volume, Interface, Layout, Cover and Saved passed. The old `App` code was untested too,
but decision 0043 says the move was made "so a test can drive it", and none does.

**Fix.** In `VolumeTests.ThePauseMenuChangesTheVolumesAndKeepsThem`, or a sibling test, click "Interface larger"
through `Running` and read `settings.json` back. Check also that a `--seed` world writes nothing.

### S2. The volume buttons' keys and gamepad buttons are untested
`src/Game.Client/Ui/Interface.Input.cs:259-264`.

**Mutations.** Two were tried, and all 40 tests matching Volume, Interface, Pause and Press passed for each:

- the arrow keys going the wrong way and wrapping past the ends;
- X turning the volume up instead of down.

Decision 0043 describes both behaviours.

**Fix.** Drive `Running` with Down to the Music button, then Right and Left, held past the ends, and with X. Check
the levels, and that they stop at 0 and 10.

### S3. A full order queue loses state for good
`src/Engine.Core/Audio/Mixer.cs:88`, `src/Game.Client/Audio/Soundscape.cs:75-80`.

**What is wrong.** A dropped `Volume` order or `Song` order is never sent again. `Soundscape.PlaySong` returns
early when the name equals `Song`, so after a drop the music stays wrong until the place changes. The pause menu
also shows a level that the mixer does not have.

**Scenario.** It needs the device to stop pulling while more than 1,024 orders arrive. SDL3 keeps a lost default
device pulling through its zombie device, so this is rare. It is a hole in the very design point the brief asks
about ("can the ring overflow, and what then?"): dropping a sound is fine, dropping a setting is not.

**Fix.** Make the buses' volumes and the song wanted latest-wins state, not orders: fields the game writes
volatile and the mixer reads at each block's start, logged like orders so that offline equals live. Or have the
soundscape post them again whenever `Counters.Dropped` has grown.

### S4. The song parser lets through numbers that hang the mixer's thread
`src/Engine.Core/Audio/Song.cs:52-62`, `:203-206`.

**What is wrong.** Probes found these:

| Text in the song | What happens |
| --- | --- |
| `tempo: Infinity` or `tempo: 1e300` | It loads, and then `Mixer.Render` never returns: `NextStep += 0` loops for ever. The game's sound stops, and closing the game hangs in `SDL_DestroyAudioStream`, which waits for the pull. |
| `tempo: NaN` | It loads, and the song never moves past its first step. |
| A gain of `Infinity` | It loads. |
| `beat: 2.7` | It loads as 2, saying nothing. |
| A second `chords:` part | It is ignored, saying nothing. |
| A bar line at a line's end and again at the start of the next line, a natural way to write | "bar 2 of the chords has 0 steps", which confuses. |

The songs are ours, so none of this can happen today. But "a song is checked as it loads" is the promise, and a
typo should fail at start-up, not hang the audio thread.

**Fix.**
- Require a finite tempo within a range (say 20–400).
- Require whole numbers for `beat` and `bar`.
- Require finite gains within a range (say 0–4).
- Refuse a second `chords` part.
- Take `| |` across a line break as one bar line.
- Add one test line for each.

### S5. The volumes of a `--seed` world later leak into the settings
`src/Game.Client/Program/Running.cs:118-125` and `:258-260`.

**Scenario.**
1. Start with `--seed 5` and set Music to 0%. It is not saved, as it should not be.
2. Choose "Save, go to title", then Continue a saved world.
3. Change the interface size. `KeepSettings` now writes `musicVolume: 0`, which was chosen in the seed world.

On leaving a seeded world the size is read again (`if (seeded) SizeSetting = …`), but the volumes are not.
Decision 0043 says a world of `--seed` "writes nothing".

**Fix.** On leaving a seeded world, read the volumes back with `Settings.Peek`, call `SetVolumes`, and set the
levels. Or decide that the volumes deliberately follow the player, and say so in 0043. Add a test either way.

---

## Nits

- **N1 The renders end mid-note.** `music/cave.wav`'s last sample is 0.082, `title.wav`'s is 0.112 and
  `play.wav`'s is 0.053, so each file ends with a click for the listener (`SoundRenderTests.cs:57`, `:62`). Fade
  the last 20 ms of each file written, which changes no test.
- **N2 The music is mono.** In both song renders, left and right are identical. Every instrument sits in the
  middle. That is the owner's to judge; a small fixed pan for each part would widen it.
- **N3 `progress.md:32` says "SoundLibrary (32 recipes …)".** The library has 29, as the CHANGELOG and 0042 say.
- **N4 The default volumes are in two places:** `Interface.MusicLevel = 6` and `SoundLevel = 8`
  (`Interface.cs:31-32`), and `Settings.DefaultMusic` and `DefaultSounds`. Put the default levels in `PauseMenu`
  (in Ui), and let `Settings` derive its defaults from them.
- **N5 The mixer reads arrays that anyone can change.** `Music.Instruments` is a public static list of records
  whose `Partials` arrays are public and can be changed (`Instrument.cs:17`). The mixer reads them on its own
  thread. Copy them in `SongBook`, or expose them read-only.
- **N6 A device plugged in later is never looked for.** With no device at start, the game is silent until it is
  started again. A default device that is lost and replaced is fine: SDL 3.4 keeps it on a zombie device and moves
  it to the new one (`SDL_audio.c:784`). Say both in 0041.
- **N7 Decision 0040 says every counter is written by the mixer's thread after a block.** In fact `dropped` is
  written by both threads (with `Interlocked`), and `clamped` is written during the block.
- **N8 Guide §4 lists reverb and echo in `Engine.Audio`.** Neither is built, and no decision says they are left
  for later. Everything is dry in a cave; that is the owner's to judge.
- **N9 Garbage-collection pauses.** The pull is managed code on SDL's thread, so a blocking collection anywhere
  stops it, and SDL's buffer is a few tens of milliseconds at most. Worth measuring the worst pause
  (`GC.GetTotalPauseDuration` across the walking-far test) before content grows.
- **N10 Closing the window cuts the sound dead.** `SDL_DestroyAudioStream` is called with music playing
  (`App.cs:268`). Posting `StopAll` for both buses and letting a few blocks pass first would fade it.
- **N11 The music starts loud.** The buses start at volume 1 (`Mixer.cs:39`) and glide to the player's level
  (0.36 for music) over about 20 ms, while the title's first notes begin. Let the mixer start at the given volumes.
- **N12 The sort of notes is not stable.** `Song.cs:156` uses `List.Sort`, which is not stable, so notes with
  the same start and pitch on different instruments may come out in either order. It is deterministic for a given
  text. Add the instrument and the gain to the comparer, so that a looped render and a written-out one match to
  the bit (M2).
- **N13 The quotes check is narrow.** `NoSoundIsNamedOutsideTheTables` (`SoundTests.cs:63`) only catches a quote
  straight after `Sounds.At(`, so `At(x ? "a" : "b", …)` passes it. `Unknown == 0` in the test of play covers this
  in practice.
- **Two more untested claims:**
  - A new song's 2 s fade. With `SongFade` cut to one block (5 ms), every test passed. A true cut is caught.
  - Note starts exact to the sample. Notes started 48 samples late passed all 12 tests matching Song, Music and
    TheMixersThread.

  Both are claims of 0044 and the progress log, not of the guide.

---

## Mutations (each restored at once; the tree is clean)

| Mutation | Caught? |
| --- | --- |
| No fade in (`fade = 1`) | yes: `NothingClicks…` |
| Giving way is a cut (`GiveWay = 1`) | yes |
| No fade at a tape's end | yes |
| Limiter without its straight line (`gain = let`) | yes |
| Limiter without look-ahead | yes |
| A bus volume jumps | yes |
| A block allocates | yes: mixer test and device test |
| Pan reversed | yes |
| Volume not squared | yes |
| Settings forget `musicVolume` | yes |
| A bar not counted | yes |
| The soundscape draws from the session's random | yes: hash test |
| The loop leaves a step's gap | yes |
| A new song cut dead (`SongFade = 1`) | yes |
| **The loop cuts every ringing note** | **no** (M2) |
| **No fall with distance** | **no** (M3) |
| **Size not kept in the settings** | **no** (S1) |
| **Arrows wrap the wrong way; X turns up** | **no** (S2) |
| New song fades over 5 ms instead of 2 s | no (nit) |
| Notes start 1 ms late | no (nit) |

## What holds up

- **Live equals offline** is proven sample for sample (`SequenceEqual` on floats), not by a weaker check. One
  test runs the mixer on a second thread; another runs it through SDL's dummy driver with a tap. Music is not
  in either live test, but it runs the same `Render`.
- **The audio thread:**
  - No lock, wait or sleep (the source is read).
  - No allocation per block, in a test and also on SDL's own thread after warm-up.
  - The ring is a correct single-producer, single-consumer queue: 200,000 orders across two threads, in order and
    none lost.
  - Only the game's thread posts.
  - Disposal happens before FNA's exit, and the restart path disposes the device before starting the child process.
- **Clicks**, by probe:
  - The oldest of all 48 giving way: largest step 0.0222, exactly a 300 Hz tone's own slope.
  - The music volume going from 1 to 0 and back: 0.008 and 0.034, against the music's own 0.039.
  - Pausing changes nothing in sound.
  - The real seam is clean. Cave: 0.0166 at the seam against 0.054 in the 8 s before; the exact comparison
    agrees to 1e-7.
- **The limiter:**
  - 400 of the library's own sounds at +6 dB over the cave's song: peak 0.98000, nothing clamped, 48 voices.
  - 48 voices of full-scale noise at gain 2: peak 0.98000, 35 dB of reduction.
  - Look-ahead 96 samples (2 ms), plus a block of 256.
- **Determinism:**
  - `Sounds.At` draws nothing.
  - The hash is the same with and without a listener, and the random state is in the hash, so the soundscape-draws
    mutation is caught.
  - The soundscape's `Mulberry32` is its own, seeded from the clock in the window.
- **Layers:**
  - `Engine.Audio` names nothing of the game.
  - `Game.Sim` has only string names in its tables.
  - Ui does not reference Audio; the layer test includes Audio.
  - No changing statics, apart from N5.
- **Renaming:** no old names are left in code, tests or docs. "too-hard-stone" became the family-wide "clank",
  but only stone is struck where it is counted, so no check was weakened. "death" became "die.player", which is
  stricter.
- **Settings:** defaults, out-of-range values, values between steps, and an old file with no volume fields are
  all tested and right. The storage is the same folder as `App` used.
- **The renders:**
  - All 86 effect takes start and end on exactly 0.
  - None clips; DC offset is under 0.004.
  - Levels are as `list.md` says; `list.md` and `renders.md` match a fresh run.
  - The play stretch peaks at -6.6 dB with 3 voices at most.
  - The two songs are steady at -15 to -19 dB RMS for each 0.5 s.
- **The pause menu screenshot** (`docs/shots/sound/pause-volumes.png`) is right, and the 7-button panel fits
  (123 of 180 art pixels high).

## CI

PR 14 has one run, on `ef27fe1`, and it is **green**:

- Linux: 421 passed in 45 s.
- Windows: the 363 plain tests passed.
- Artifacts: both packages, the screenshots, the art lab and `sounds` (22 MB).

The Windows package start prints "No sound: no sound device could be opened (No default audio device
available)." That is the intended notice on a runner with no sound card, not a failure.

The pull request's body is still the short draft. Done-when item 10 asks for the list of renders in it;
`docs/work/m11-sound/renders.md` is ready to paste.
