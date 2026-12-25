# 0143: Talk among them, songs, and voices without words

Status: accepted; the music and voices are for the owner to judge. Date: 24 December 2026.

## Decision

**Whoever sits together talks** (`Scene.Tavern.Talk.cs`): a line over one's head, an answer over the other's. What they say is in `TavernTalk.cs`, by who they are, whom they are with and the hour. A `!` before a line cries it out, a `~` whispers it. It is the client's alone: nothing in the simulation reads it.

**A voice is syllables**, a soft hum shaped by a vowel, higher or lower for each person (`SoundLibrary.Tavern.cs`). Under them the hall murmurs, more or less as it is fuller.

**Two songs**, both ours: the house's own in G and in six, slow and half asleep, and the reel Ebbe plays on his lute of an evening, the same tune awake (`Music.Tavern.cs`). While he plays it is the reel.

## Consequences

`SoundTests` holds that every cue has a sound; `MusicTests` that every song loads and loops without a seam.
