# 0040: Sound is made offline as tapes, and mixed in blocks by 48 voices, two buses and a limiter

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The engine guide's §10 describes sound: recipes of gestures laid on a tape, a few takes each, a mixer of 48
voices with a most per sound, a bus for music and one for sounds, a look-ahead limiter, nothing starting or
stopping dead, and the same orders giving the same samples live or offline, so that tests render offline and
measure. It leaves the numbers and the shapes to us. Milestone 11 builds it (`docs/work/m11-sound/brief.md`).

## Decision

- **`Engine.Audio`, in `Engine.Core`**: nothing of it touches the hardware or knows the game. A `Tape` is mono
  floats at 48 kHz. Gestures (`Knock`, `Ting`, `Burst`, `Swish`, `Grains`) add to a tape; each rises from
  silence over 0.3 ms. `Tape.Peak(dB)` finishes a take: it cuts the silence off its end (80 dB under its
  loudest), fades its start over 24 samples (short, to keep a knock sharp) and its end over 96, then sets its
  loudest sample to the level asked. A `SoundDef` is a name, a count of takes, a recipe, a stray of pitch in
  semitones either way, a most, whether it is the interface's, and words for the list of renders. A
  `SoundBank` makes every take once: take *n* of a sound is made from `Mulberry32` seeded by an FNV-1a hash of
  the name (never `string.GetHashCode`, which changes each run) and *n*, so a sound added changes no other's.
- **The mixer** mixes in blocks of 256 samples. Orders (`MixOrder`: plain numbers, no names) cross from the
  game's thread through an `OrderQueue`, a ring of 1,024 made once with one writer and one reader, each moving
  only its own end and reading the other's with a volatile read; a full queue refuses an order and counts it.
  All waiting orders are carried out at the start of a block, so the same orders before the same blocks give
  the same samples, to the bit (`Mixer.Logged` lets a test give a live mixer's orders to another offline).
- **A setting is not an order** (review 1). A bus's volume and the song wanted (a stop of the music too, review
  2, so that a song and a stop come in the order asked) are never queued, since a full
  queue would lose them for good: `Post` writes them where the mixer reads them at the start of each block (a
  volatile field each; the song with a count of asks beside it, in one 64-bit word), the latest winning, and
  the mixer carries out and logs an order when one differs from what it has. Only events (a sound played, a
  stop) go through the queue, and only they can be dropped. A mixer begins at the volumes it is given, so the
  music never starts loud and glides down.
- **Voices.** 48 for sound effects. A voice fades in over 96 samples and over the last 96 of its tape as played,
  however the tape was made. A sound at its most makes its oldest voice give way; with every voice taken the
  oldest of all gives way. Giving way is a fade of 240 samples (5 ms) **in the same voice**, and the new sound
  starts in it as the fade ends, so there are never more than 48; the new sound is up to 5 ms late, which is
  not heard. A sound waiting for a voice that is asked for again takes the waiting one's place. A stop of a bus
  fades over 960 samples; a bus's volume glides over 1,440. Pitch is the speed a take is read at, between two
  samples by a straight line.
- **The limiter** holds the sound back 96 samples (2 ms). For each sample it takes the smallest gain any of the
  next 96 asks for (ceiling 0.98 over the louder channel), lets go towards 1 with a time of 0.12 s but never
  above what is asked, and then averages that over 96 samples: the gain given a sample is then never more than
  it asks for, so nothing leaves above the ceiling, and it turns down in a straight line, never a click. What
  is still beyond ±1 after it is held there and counted (`Clamped`), which a test expects never to happen.
- **Counters** (`MixCounters`): voices now and at the most, notes of music, the limiter's work now and at the
  most in decibels, samples clamped, orders dropped, blocks. Each is a field read on its own with a volatile
  read. The mixer's thread writes them with volatile writes, after a block, but for `Clamped`, written as it
  happens; `Dropped` is counted by whichever thread drops (the game's when the queue is full, the mixer's when a
  sound finds no place), with `Interlocked`, which waits for nothing. Nothing waits for them.
- **Nothing on the mixer's thread is made per block, and no code of sound waits**: no lock, no sleep, no wait
  (a test reads the source of `Engine.Audio` in both projects for them; another counts the bytes a thousand
  busy blocks make: none).
- **Measures** for tests (`Measure`): pitch by how alike a stretch is to itself a lag on, past the first fall,
  at the first lag nearly as good as the best (so an octave down is not taken), refined over as many periods as
  fit in half the stretch and between samples: within a cent on a tone. Peak, RMS, and the largest step
  between samples of a channel, which is what a click is.

- **Not built**: the guide's §4 names reverb and echo among the engine's audio parts. Nothing is built for them
  yet: every sound is dry. Whether the cave wants a room's tail is the owner's to judge (`owner.md`); it would be
  a bus effect after the voices, before the limiter.

## Consequences

- Every sound is a recipe of a few lines; a new one is a line in the library and its recipe.
- Tests measure pitch, loudness, clicks and the limiter offline, exactly; the live path is the same function.
- A sound past the 48 waits at most 5 ms. If a crowd of loud sounds ever sounds squashed, the limiter's
  release (0.12 s) is the number to move.
