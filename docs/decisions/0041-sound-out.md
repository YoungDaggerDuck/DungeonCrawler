# 0041: Sound out is SDL3's audio stream pulling blocks; with no device the game is silent and says why once

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide's §10: SDL3's audio stream (48 kHz, stereo, float) pulls blocks on its own thread; the game only
posts orders; neither thread waits; with no device, the game is silent and says why. FNA carries SDL3 and its
C# bindings (`SDL3.Legacy.cs`), so nothing new is needed. CI has no sound card: it runs with
`SDL_AUDIO_DRIVER=dummy`.

## Decision

- `Engine.Fna/Audio/AudioOut.Open(mixer, driver, tap)` starts SDL's audio subsystem and opens the default
  playback device as a stream of 48 kHz stereo floats with a pull callback. The callback, on SDL's thread,
  renders whole blocks from the mixer (`Mixer.Render`, the function tests run offline) until it has given what
  was asked, handing each to `SDL_PutAudioStreamData` from a buffer made once. It catches anything thrown (none
  may go back into SDL), and from then on pulls nothing, so SDL plays silence; `Stopped` says why in a sentence
  ("No sound: the sound stopped (…)"), which the window hands every frame to `Running.TellSoundStopped`, which
  tells it once, as a notice of the title or the world and on the console. The game
  plays on. (Review 1 found the first version pulling on after a fault, throwing again each time.)
- A driver named by the caller (tests name `dummy` or one that does not exist) is set as an override hint, so
  it wins over `SDL_AUDIO_DRIVER` in the environment, and the hint is reset after.
- With no SDL, no driver, or no device, nothing plays and `WhyNot` is a sentence, "No sound: …", with SDL's
  own words in brackets. The window says it once, as a notice and on the console, and the soundscape is given
  no mixer, so it posts nothing. The game runs on in silence.
- A test plays through the dummy driver with a tap and finds that what the device was given is, to the bit,
  what an offline mixer makes of the orders the live one logged, before the same blocks; and that SDL's thread
  made nothing as it pulled once warmed up. The game itself is run with the dummy driver and with none.
- The window makes the library and the song book as it starts (a fraction of a second), before the title, and
  begins the mixer at the player's volumes from the settings.
- Closing the window stops both buses and waits 60 ms before the stream is destroyed, so the sound fades
  (over `Mixer.Stop`, 20 ms) rather than stop dead.
- A default device lost while playing is followed by SDL 3 on its own (it keeps the stream on a stand-in and
  moves it to the new default). A device plugged in after a start with none is not looked for: the game is
  silent until it is started again.

## Consequences

- No thread of our own, and no clock: blocks are pulled when the device wants them.
- Orders arrive within a block of being posted (about 5 ms) plus SDL's own buffering.
- Closing destroys the stream, which waits for a pull under way: the one wait there is, at the end.
