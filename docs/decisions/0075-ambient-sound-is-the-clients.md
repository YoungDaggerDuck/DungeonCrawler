# 0075: Ambient sound is the client's, and the song of daylight

- **Status:** begun (milestone 16, step 8: the song); the ambient sound comes in step 9. The song is a first try, the
  owner's to judge by ear
- **Date:** 2026-12-17

## Context

Decision 0060 gave each biome a song, followed as the felt biome is (`Playing.FollowSong`, settled with the place's
name by `PlaceName`). A place under the sky (decisions 0070, 0072, 0073) must sound as if out of doors, and leaving it
must sound like going under again: "Light, sound and music carry the change."

## Decision

- **The song of daylight** (`Music.Daylight.cs`): heard where the meadow, the grove or the skywell is felt (their
  lines name `Song = "daylight"`); the pond, in the dark, keeps the cave's. It is in F major, the relative major of the
  cave's D minor, at the cave's 70 beats a minute: going out and in again changes the light of the music and not its
  key or its pulse, so the crossfade between them has no jolt. A flute over a plucked string's broken chords, a held pad
  and a bass, sixteen bars of eighths, about 55 seconds a loop. Written in the song text of decision 0042, our own.
- `Music.Songs` names every song; `MusicTests` holds that each reads, counts its bars and loops without a seam, and
  that every song a biome names is among them.

## Consequences

- The song follows the felt biome, so it changes where the name does: within 9 tiles of the rim of the sky either
  way (`PlaceNameTests.TheNameAndTheSongChangeNearTheThresholdOfDaylight`).
- Step 9 adds here how ambient sound is chosen (by family and sky, scanned round the player, a wait to each sound), and
  that the simulation says nothing of it.
