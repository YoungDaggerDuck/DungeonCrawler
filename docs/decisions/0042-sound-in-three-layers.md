# 0042: The game's sound in three layers: the simulation says, the tables name, the library sounds

- **Status:** accepted
- **Date:** 2026-12-11

## Context

The guide's §10 keeps sound out of the simulation's code in three layers, and asks for a `Soundscape` that
plays each sound from its side, fainter with distance and not at all past the edge of hearing, with a random
source of its own. Before this milestone the simulation raised `GameSession.Sounded` with names put together in
code (`"dig-" + family`), and nothing listened.

## Decision

- **The simulation says** `s.Sounds.At(name, x, y, loudness)` (`Game.Sim/Sim/Sounds.cs`): it only raises
  `Heard`, draws nothing, and changes nothing; a name of "" is silence. A test plays a script with and without
  a listener and compares the world's hash, and another sees the session's random source untouched.
- **The tables name** every sound, by family, so a new tile or creature of a family that is there needs no new
  sound: `TileSounds` (step, dig, break, place, too hard, for earth, stone and wood), `BodySounds` (hurt and
  dies, for the player and beasts; `Being.Voice`), a blow's `Sound` (its swing or bite), a shot's `Sound` and
  `Lands`, and `Cues` (pickup, craft, wake, level up). `SoundNames.All` lists them; the interface's are
  `UiSounds` (click, open, shut), raised through `Interface.Cue`. No sound is named in quotes anywhere else (a
  test reads the source). Names are dotted, the family last: `dig.earth`.
- **The library** (`Game.Client/Audio/SoundLibrary`, in parts by subject) holds 29 recipes. Tests read both
  ways: every name the tables and the interface give is in it, and everything in it is named.
- **New sounds said**: a step, of the ground underfoot, at half loudness; the swing of a blow as it begins; a
  level gained.
- **Steps are tied to speed** (the owner, 11 December 2026: "footsteps should be tied to move speed - ensure
  that!"). A stride is a tile walked (`Player.Stride`, from the count of walking the skill already keeps and a
  save already holds, so no new state): a foot comes down, heard, as each stride begins. A faster walk (a
  fuller push of the stick, or the walking skill's bonus) strides faster; standing still, or walking into a
  wall, strides not at all. The figure's bob, which went by the clock, now goes by the stride: it rises through
  the second half and comes down as the step is heard (`Scene`), and only on a tick the body moved
  (`Player.Striding`, for the picture alone), so pressed into a wall the figure stands on the ground. At the starting speed that is 4.5 steps a
  second; the owner judges the cadence (`owner.md`).
- **`Soundscape`** (`Game.Client/Audio`, a layer of its own between `Ui` and `Input`): a sound of the world is
  heard at full strength within 2.5 tiles, falling as the square of the way to the edge of hearing at 22 tiles,
  and not at all past it; it leans to its side by its distance across over 12 tiles, never more than 0.8 of the
  way. One of the interface is heard in the middle. Each time a take is chosen and the pitch strays by its own
  `Mulberry32`, seeded from the clock in the window and by tests as they like. Every effect is lifted 6 dB as
  it is played (`Lift`), so recipes keep headroom on their tapes and one number sets them against the music.
  It counts what it played, what was too far and names it did not know. The window's `Running` owns it and
  gives it to each `Playing`, which has it listen to its session and its interface.

## Consequences

- A new block, creature, blow or shot usually needs no sound of its own; a new family is a line in a table and
  its recipes in the library.
- The listener is the player; a camera that wanders from them would want the listener moved to it.
- Steps come a tile apart whatever the speed; a longer or shorter stride would be a count of its own, saved.
