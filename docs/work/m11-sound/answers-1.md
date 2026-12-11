# m11-sound: answers to review 1

Each finding of `review-1.md`, and what was done. The fixes are in one commit, "Review 1 of m11-sound: …" (its
id is in `progress.md`). Every fix has a test that fails without it: each was checked by putting the fault back.

## Must fix

- **M1 A song asked for while another fades cuts it dead. Fixed.** There is no fading song any more: when a song
  gives way, every one of its notes gets a fade of its own (`NoteVoice.Fade`, `FadeStep`), over 2 s, and keeps
  it whatever comes after; a stop of the bus fades them over 20 ms. Test:
  `SongTests.ASongAskedForWhileAnotherFadesLetsEveryNoteFadeOut` (two changes 0.3 s apart: the first song's
  note is at 0.575 of its strength 0.85 s into its fade, no step above the notes' own slopes). Cutting the notes
  at a change fails it; so does a fade of one block (the review's untested 2 s claim).
- **M2 The seam test cannot fail on a cut. Fixed.** `MusicTests.BothPiecesLoadAndLoopWithoutASeam` now renders
  each piece looped and the same score written out twice (`SongBook` takes scores too), and finds them within
  1e-6 over the first pass and 8 s more. Cutting every note at the wrap fails it. The sort of notes is stable
  now (N12).
- **M3 "Fainter with distance" is not tested. Fixed.** `SoundTests.ASoundIsHeardFromItsSideAndFainterWithDistance`
  checks full strength within 2.5 tiles, strictly fainter every half tile beyond, the gain against the square
  law at six distances, and through the mixer a stone breaking 15 tiles away under 0.4 of one at 4. A gain of 1
  everywhere fails it.
- **M4 A failure on SDL's thread does not stop the sound, and is not told. Fixed.** After a throw `Pull` returns
  at once (SDL plays silence) and `AudioOut.Stopped` holds "No sound: the sound stopped (…)", made once; the
  window tells it once, as a notice and on the console. `AudioOut.Open` also takes any source of blocks.
  Test: `AudioOutTests.APullThatFailsStopsTheSoundForGoodAndSaysWhy` (a source that throws on its tenth block,
  through the dummy driver: the sentence, `Playing` false, no block or pull after). Pulling on fails it.
  Decision 0041 says so.

## Should fix

- **S1 Saving the size moved to `Running` untested. Fixed.** `VolumeTests.ThePauseMenuChangesTheVolumesAndKeepsThem`
  clicks "Interface smaller" and reads `settings.json`; `AWorldOfSeedKeepsNoVolumeNowOrLater` checks a world of
  `--seed` writes nothing. Dropping `SizeChanged` from the condition fails it.
- **S2 The volume buttons' keys and gamepad untested. Fixed.** The same test moves the focus with the arrows,
  turns the music up and down with right and left past both ends (they stop), and with X (down, round from
  silence to the loudest) and A. Arrows that wrap, and X going up, each fail it.
- **S3 A full queue loses settings for good. Fixed.** Volumes and the song wanted are no longer orders in the
  queue: `Mixer.Post` writes them where the mixer reads them at each block, the latest winning, and the mixer
  logs an order when it carries one out, so offline still equals live. Test:
  `MixerTests.AFullQueueRefusesAnOrderRatherThanWait` (a song and two volumes asked for into a full queue: the
  song plays, the latest volume is the one carried out and logged). Queuing them again fails it. Decision 0040.
- **S4 The parser lets through numbers that hang the mixer. Fixed.** Tempo 20 to 400, beat 1 to 16 and bar 1 to
  64 as whole numbers, gains 0 to 4, finite; a second chords part refused; `|` ending one line and beginning the
  next is one bar line. A line of `SongTests.ABarTooLongOrTooShortFailsToLoadNamingTheBar` for each.
- **S5 A `--seed` world's volumes leak into the settings later. Fixed.** Leaving a world of `--seed` reads the
  volumes back from the settings, as the size is. Test: `VolumeTests.AWorldOfSeedKeepsNoVolumeNowOrLater`.
  Leaving them as they were fails it. Decision 0043.

## Nits

- **N1 The renders end mid-note. Fixed.** Every file written fades over its last 20 ms; `SoundRenderTests` checks
  every file ends on 0.
- **N2 The music is mono. Left for the owner** (`owner.md`: "Should the parts be spread left and right?").
- **N3 "32 recipes" in progress.md. Fixed** (29).
- **N4 The default volumes in two places. Fixed.** `PauseMenu.DefaultMusic`, `DefaultSounds`; `Settings` works its
  defaults out from them, and the interface starts at them.
- **N5 The mixer reads arrays anyone can change. Fixed.** `SongBook` copies every instrument and its partials,
  and refuses one that is not whole (no partials, more than six, a number not finite or below 0).
- **N6 A device plugged in later. Said** in decision 0041: a lost default device is followed by SDL; one plugged in
  after a start with none is not looked for.
- **N7 Decision 0040 on the counters. Fixed**: who writes `Dropped` and `Clamped`, and when, is said.
- **N8 Reverb and echo not built. Said** in decision 0040, and put to the owner (`owner.md`).
- **N9 Garbage-collection pauses. Not done now.** Nothing in play allocates per frame or per block (both are
  tested), so a collection is rare; measuring the worst pause belongs with the content milestones, when there is
  more to collect. Noted here for then.
- **N10 Closing cuts the sound. Fixed.** `App.Dispose` stops both buses (music over 20 ms now) and waits 60 ms
  before the stream is destroyed. Not tested: it is the window's last act; the fades it uses are tested.
- **N11 The music starts loud. Fixed.** A mixer begins at the volumes given; the window gives the player's.
  Test: `MixerTests.ABusVolumeIsHeardAndMovesWithoutAClick` (half volume from the first block).
- **N12 The sort of notes is not stable. Fixed**: notes are ordered by start, pitch, instrument, gain and length.
- **N13 The quotes check is narrow. Fixed.** It now finds a quote anywhere in the call up to its `;` (and checks
  `PlaySong` too). It found one: the player's swing said `""` for no blow; it now says nothing instead.
- **A new song's 2 s fade untested. Fixed** by M1's test. **Note starts exact to the sample untested. Fixed:**
  `SongTests.ANoteStartsOnItsOwnSample` (a note on step 2 first sounds on sample 12,001 after the look ahead);
  48 samples late fails it.

## The owner's word in this round

"Footsteps should be tied to move speed - ensure that!" Done (done-when 11 in the brief). A step falls at each
stride, a tile walked (`Player.Stride`, from the count the walking skill already keeps), and the figure's bob,
which went by the clock, now goes by the stride, coming down on the frame its step is heard. Tests
(`StepTests`): a slow walk, a walk, and walks at levels 10 and 20 of walking each step once a tile, each faster
than the last, in step with the speed; standing still and walking into a wall step not at all; through the
window's code the figure comes down on exactly the frames a step is heard. A bob by the clock fails the last.
