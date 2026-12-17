# 0043: The volumes: two settings in tenths, changed from the pause menu, heard as their squares

- **Status:** proposed (the defaults are the owner's to judge)
- **Date:** 2026-12-11

## Context

The brief asks for a music volume and a sounds volume in the settings file, with defaults, changed from the
pause menu, and a test that they change what is heard.

## Decision

- `Settings.MusicVolume` and `SoundVolume` (`musicVolume`, `soundVolume` in `settings.json`), from 0 to 1 in
  tenths; a value out of range is held to it and one between steps put on the nearest. Defaults: music 0.6,
  sounds 0.8, so that the music sits under the sounds.
- The pause menu has two buttons that say their level ("Music 60%"). A click turns it up a step, round from
  the loudest to silence; the right button or X turns it down, round the other way; left and right (keys or
  d-pad) on the focused button move it to its ends and no further. `Interface.VolumeChanged` says so;
  `Running` gives the soundscape the new volumes and keeps them in the settings, as it now does the interface's
  size (this moved from `App`, so a test can drive it). A world of `--seed` uses the player's volumes and writes
  nothing, then or later: on leaving it the levels are read back from the settings, so a saved world played
  after cannot keep what was chosen in it.
- The default levels are the pause menu's (`PauseMenu.DefaultMusic`, `DefaultSounds`), and the settings' defaults
  are worked out from them, so they are written once.
- A volume is heard as its square (half is -12 dB), so a step sounds like a step at both ends. The soundscape
  posts each as an order for its bus; the bus glides there.

## Consequences

- The levels are the menu's own words, made once, so drawing the menu makes nothing.
- If the owner wants other defaults, they are two numbers in `Settings` and the interface's first levels.
