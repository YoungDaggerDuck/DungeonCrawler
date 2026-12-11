# m11-sound: progress

## Now
Step 2: the mixer and its order queue, offline.

## Done
- Step 1: the offline core in `Engine.Core/Audio`: `Tape` (48 kHz mono, `Peak` sets the level and makes clean
  ends), `Gestures` (knock, ting, burst, swish, grains), `Biquad`, `Levels`, `Fades`, `SoundDef`/`Sound`/
  `SoundBank` (takes seeded by the name's FNV hash and the take's number), `Measure` (pitch by self-likeness
  refined over many periods, peak, RMS, largest step), `Wav`. Tests: `tests/Engine/TapeTests.cs` (9).

## Next
Steps 3 to 7 of the brief.

## Open questions for the lead
