# m11-sound: progress

## Now
Step 3: the device in `Engine.Fna`.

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

## Next
Steps 3 to 7 of the brief.

## Open questions for the lead
