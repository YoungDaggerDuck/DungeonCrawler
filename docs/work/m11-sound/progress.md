# m11-sound: progress

## Now
The milestone is done: review 3 found no must or should. The pull request is the lead's to finish.

## Done
- Step 1: the offline core in `Engine.Core/Audio`: `Tape` (48 kHz mono, `Peak` sets the level and makes clean
  ends), `Gestures` (knock, ting, burst, swish, grains), `Biquad`, `Levels`, `Fades`, `SoundDef`/`Sound`/
  `SoundBank` (takes seeded by the name's FNV hash and the take's number), `Measure` (pitch by self-likeness
  refined over many periods, peak, RMS, largest step), `Wav`. Tests: `tests/Engine/TapeTests.cs` (9).

- Step 2: the mixer, offline: `Mixer` (hub, `.Voices`, `.Music` stub), `Voice`, `OrderQueue` (one writer, one
  reader, a fixed ring, volatile ends; full refuses and counts), `MixOrder`/`MixKind`/`Bus`, `Limiter` (look
  ahead 96 samples, ceiling 0.98: gain the smallest need of the window, let go slowly, then a box of 96 so it
  turns down in a straight line), `MixCounters` (each a volatile field). Fades: in 96, giving way 240, stop 960,
  volume glide 1440; a tape that ends short is faded over its end. Tests: `tests/Engine/MixerTests.cs` (9).

- Step 3: the device: `Engine.Fna/Audio/AudioOut` opens SDL3's default playback stream (48 kHz, stereo, float)
  with a pull on SDL's thread that renders whole blocks and puts them; a driver named by the caller wins over
  the environment (override hint, reset after). No driver, no device or no SDL: silent, `WhyNot` a sentence.
  `App` owns a `Mixer` (empty bank until step 4) and an `AudioOut`, and tells the player why once (notice and
  console). Tests: `tests/Engine/AudioOutTests.cs` (2: through the dummy driver the device is given, to the bit,
  what an offline mixer makes of the same orders; nothing made by SDL's thread; no driver says why),
  `tests/Game/SoundDeviceTests.cs` (1: the game itself with the dummy driver and with none). `SavedWindowTests`'
  `RunGame` is shared (`RunGameWithSound`).

- Step 4: the three layers. Sim: `Sounds.At(name, x, y, loudness)` (raises `Heard`, draws nothing) replaces
  `GameSession.Sound`; names come only from tables: `TileSounds` (step, dig, break, place, too hard by family),
  `BodySounds` (hurt, dies by family; `Being.Voice`), `BlowKind.Sound`, `ShotKind.Sound`/`Lands`, `Cues`
  (pickup, craft, wake, level.up), all listed by `SoundNames.All`. New: a step each tile walked (no new state),
  the swing of a blow, a level gained. Names are dotted (`dig.earth`); old tests renamed. Client: `Game.Audio`
  (a layer between Ui and Input): `SoundLibrary` (29 recipes in three parts), `Soundscape` (side, distance,
  edge of hearing at 22 tiles, own `Mulberry32`, counts played/too far/unknown); `UiSounds` and
  `Interface.Cue` (click, open, shut); `Running`/`Playing`/`Hands` take a soundscape; `App` makes the library.
  Tests: `tests/Game/SoundTests.cs` (7).

- Step 5: songs as text. Engine: `Song.Parse` (settings, `chords`, `notes`, `arp`, `bass`, `pad`, `|` lines
  going on, `#` comments at the start of a word; every bar counted, a slip named with its part and bar),
  `Song.Names` (notes, ten kinds of chord), `Score`, `SongNote`, `SongBook` (instruments by name), `Instrument`
  (partials, envelope, detune, vibrato, breath, low-pass), `SineTable`, `NoteVoice`, `Mixer.Music` (a song
  played as it goes, sample-exact note starts, loops; a new song fades the old over 2 s; 64 notes).
  Game: `Music` (five instruments; `Music.Cave.cs`, `Music.Title.cs`: 16 bars each, our own), the soundscape's
  `PlaySong` (title on the title, cave in a world). Tests: `tests/Engine/SongTests.cs` (5),
  `tests/Game/MusicTests.cs` (3), the mixer's no-allocation test now changes songs.

- Step 6: volumes: `Settings.MusicVolume`/`SoundVolume` (0 to 1 in tenths; defaults 0.6 and 0.8),
  `Interface.MusicLevel`/`SoundLevel` and two pause buttons ("Music 60%", left up round to silence, right down,
  arrows to the ends), `Running` sets the soundscape's volumes, and now keeps the size and the volumes in the
  settings (was `App`); heard as the square of the volume; sound effects lifted +6 dB (`Soundscape.Lift`).
  `SoundDef.What` says what each sound is. Renders: `SoundRenderTests` writes `build/sounds/` (every take,
  both songs past the seam, a stretch of play at the default volumes, `list.md` with lengths, peaks, RMS and
  the counters); CI uploads it as the artifact `sounds`. Tests: `VolumeTests` (3), `SoundRenderTests` (1),
  `SoundTests.HearingMakesNothingNew`.

- Step 7: docs. Decisions 0040 (made and mixed), 0041 (sound out), 0042 (three layers, the soundscape),
  0043 (volumes, proposed), 0044 (songs as text). CHANGELOG, CLAUDE.md (decisions, layout of the tree, playing,
  renders, five things that bite), roadmap (milestone 11 in review), structure.md (four patterns, the Audio
  layer), README. `docs/shots/sound/pause-volumes.png`; `renders.md` (the list of renders). 421 tests pass.

- Review 1 (4 must, 5 should, 13 nits), commit `073f801`: every must and should fixed, and every nit fixed or answered, each fix
  with a test that fails without it (checked by putting each fault back). Answers in `answers-1.md`, the review
  beside it. With it the owner's word on footsteps (done-when 11): a step at each stride walked, the figure's
  bob by the same stride (`StepTests`, 3). `owner.md` lists what the owner judges. 428 tests pass.

- Review 2 (1 must, 2 should, 5 nits), commit `01eb951`, 430 tests: `work-process` merged in (`eda1d21`) so the pull request has no
  conflict and CI runs; the figure stands on the ground pressed into a wall (`Player.Striding`); the stopped
  sound is told once by `Running` (tested); the music's stop is a setting; a book's scores are checked and its
  instruments' copying tested. Answers in `answers-2.md`.

- Review 3: no must, no should, two nits, answered in `answers-3.md` (`Song(-2)` fixed).

## Next
The owner's judgement (`owner.md`). For the owner: how each sound and the two pieces sound, and the default volumes (music 60%, sounds 80%).

## Open questions for the lead
- The renders are not committed (about 30 MB of WAV); CI uploads them as the artifact `sounds`, which the
  owner can download from the run. If the owner would rather have them in the pull request, a few could be
  committed under `docs/sounds/`.
- Music plays on while paused (only the world stops). Say if the owner wants it hushed on pausing.
