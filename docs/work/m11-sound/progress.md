# m11-sound: progress

## Now
Step 4: the library, the content families, `Soundscape`.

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

## Next
Steps 3 to 7 of the brief.

## Open questions for the lead
