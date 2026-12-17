# 0075: Ambient sound is the client's, and the song of daylight

- **Status:** accepted (milestone 16); extends decision 0042 with a fourth source of sound, the places themselves. The
  song, the recipes and the numbers of the ambience are a first try, the owner's to judge by ear
- **Date:** 2026-12-17

## Context

Decision 0060 gave each biome a song, followed as the felt biome is (`Playing.FollowSong`, settled with the place's
name by `PlaceName`). A place under the sky (decisions 0070, 0072, 0073) must sound as if out of doors, and leaving it
must sound like going under again: "Light, sound and music carry the change."

## Decision

- **What a place gives of itself is the client's.** Decision 0042 has the simulation say what happened and where, and
  the soundscape hear it. Wind over grass, birds and lapping water are not things that happen: nothing in the world
  changes for them, and a world must play out the same heard or not. So the simulation says nothing of them and draws
  nothing for them; the soundscape works them out from the tiles it can read, with its own random source, on real
  time. A sound the world itself makes (a step on grass, a bough struck) stays the simulation's, by family.
- **The table** (`Content/Ambience.cs`, a line each, `AmbientRule`): a sound by name, the family of tiles that give it
  (the ground's, or what stands on it), whether only ground open to the sky does, a wait drawn between two numbers of
  seconds, and how many tiles within hearing give it every time at full strength. `SoundNames.All` names its sounds,
  so `SoundTests` reads them both ways as every other.

  | Sound | Given by | Sky only | Wait, s | Full at | Most | Its tape |
  | --- | --- | --- | --- | --- | --- | --- |
  | `wind.grass` | grass | yes | 1.6 to 3.0 | 120 tiles | 2 | a swell, 2.3 to 2.95 s |
  | `bird.far` | grass | yes | 3 to 8 | 120 | 1 | two or three thin calls |
  | `rustle.bough` | bough | no | 2 to 5 | 6 | 1 | about a second of leaves |
  | `bird.song` | bough | no | 4 to 9 | 6 | 1 | a phrase of five to eight notes |
  | `lap.water` | water | no | 0.8 to 1.6 | 30 | 2 | a wash and a plop |

- **How it plays** (`Soundscape.Ambient.cs`, `Soundscape.Frame`, called by `Playing` each frame the world is not
  paused): every half second it scans the disc within hearing (22 tiles, in the square of 45 read chunk by chunk) for
  each line's tiles: how many, the nearest, and one drawn among them (a reservoir draw). Each line waits a time drawn
  from its range; when it is over, if any tile gives it, it plays once with the chance min(1, count / Full), from the
  side of the drawn tile, at the nearest tile's strength (`Placed`) times that share, at `AmbientLevel` (0.6). A
  chance whose strength would be under `AmbientFloor` (0.02, some 46 dB under full scale once played) passes and plays
  nothing: it would not be heard under anything, and it would take a voice. So a sound starts at most once a wait, and
  a place far off or small is seldomer as well as fainter, and silent before it is out of hearing: a lone tile of grass
  is next to silent, a field 16 tiles off is heard at a twelfth of the strength, one 20 tiles off not at all, and the
  grass fringe in the dark has no wind. (The plan had a sound played however faint; the walk out of a meadow, which
  must end with the wind gone, showed it posting sounds no one could hear 18 tiles out.)
- **No voice gives way.** A line's longest take, at the slowest its pitch strays to, is no longer than its most voices
  times its shortest wait, so a new swell never cuts the last (`SoundTests.AnAmbientSoundNeverOutrunsItsVoices`). The
  ambience holds at most 7 of the mixer's 48 voices. `MixCounters.GaveWay` counts the voices that gave way to another,
  so a test can say none did. A sound a place gives may be 3 s long; every other is under 2.5.
- **The families' own sounds** (`TileSounds.ByFamily`): a step on grass is `step.grass`; what is leafy breaks with
  `pick.leaf`; a bough struck, felled or too hard to fell sounds `shake.bough` (the plan named only its dig and break;
  a tree that will not fall shakes too, rather than clanking like stone). Still water has none: no feet stand on it
  and nothing is placed on it. The recipes are in `SoundLibrary.Places.cs`, laid from the gestures there are; a call
  is tings a few milliseconds apart stepping down, which the ear hears as one glide.
- **The song of daylight** (`Music.Daylight.cs`): heard where the meadow, the grove or the skywell is felt (their
  lines name `Song = "daylight"`); the pond, in the dark, keeps the cave's. It is in F major, the relative major of the
  cave's D minor, at the cave's 70 beats a minute: going out and in again changes the light of the music and not its
  key or its pulse, so the crossfade between them has no jolt. A flute over a plucked string's broken chords, a held pad
  and a bass, sixteen bars of eighths, about 55 seconds a loop. Written in the song text of decision 0042, our own.
- `Music.Songs` names every song; `MusicTests` holds that each reads, counts its bars and loops without a seam, and
  that every song a biome names is among them.

## Consequences

- The song follows the felt biome, so it changes where the name does: within about 9 tiles of the rim of the sky
  either way (`PlaceNameTests.TheNameAndTheSongChangeNearTheThresholdOfDaylight`); leaving by a door, whose sill is
  grass, the gate holds a tile longer, so 9.5 (review 1, N1).
- The world plays out the same heard or not, to the hash and the session's chance; 240 frames of the ambience make
  nothing (`AmbienceTests`). A scan reads 2,025 tiles twice a second.
- Standing in seed 1's places for ten seconds, nothing gave way and at most 5 voices sounded; the renders are
  `build/sounds/places/*.wav`, named in `list.md`. Walking through seed 1's meadow
  (`PlaceFilmTests.TheWalkIntoAMeadowAndOutIsASlopeNotACut`), the wind is first heard 3 tiles into the walk with the
  meadow off the screen, and last 8 tiles past its door; stood 15 tiles out, none.
- A creature's call (decision 0074) is heard beside these, not as a line of the table but from each creature within
  hearing once a wait of its own, by its id (`Soundscape.Calls.cs`); the renders of a pond and a skywell have mudhops
  calling on their banks.
- A new sound a place gives is a line in `Ambience.cs` and a recipe in `SoundLibrary.Places.cs`; the tests read the
  rest.
