# 0044: Songs are text, played as they go on the game's own instruments, chosen by place

- **Status:** accepted (the two pieces are placeholders for the owner to judge)
- **Date:** 2026-12-11

## Context

The guide's §10: a song is text, `-` holds a note, `.` rests, `|` ends a bar, every bar is counted so a slip
is caught at once; chords are written by name and the arpeggio, the bass and the pad are drawn from them; the
game's own synthesized instruments play it as it goes; the soundscape picks the music by place (and hour, which
the brief leaves out). The brief asks for one original piece for the cave and one for the title.

## Decision

- **The text** (`Song.Parse`): `tempo`, `beat` (steps a beat) and `bar` (steps a bar); `chords:` a chord a step
  or a hold; `notes <instrument> [gain]:` a melody, as many bars as the chords; `arp`, `bass <instrument>
  <octave> [gain]:` one bar of a pattern played over every bar; `pad <instrument> <octave> [gain]:` the chords
  held as long as each lasts. A line that begins with `|` goes on with the part above. `#` begins a comment
  only at the start of a word, since `F#5` is a note. A hold runs over a bar line. A slip throws a
  `SongException` naming the song, the part (with its line) and the bar: "bar 3 of the notes on line 5 has 5
  steps; a bar has 4". The song book reads every song as it is made, so the game cannot start with a broken
  song, and the tests make it too.
- **Names**: notes as a letter, a sharp or flat, an octave (A4 is 440 Hz); chords as a root and a kind of
  ten (major, m, 7, m7, maj7, m7b5, dim, sus2, sus4, add9). In a pattern, a number is a tone of the chord under
  that step, counted up from its root and on into the octave above (for a triad, 4 is the root an octave up;
  for a seventh, the seventh).
- **Instruments** are numbers (`Instrument`): up to six partials, each a ratio, a size and a time to die away
  (or held); an envelope; two copies parted by some cents; a vibrato that comes in late; a breath of filtered
  noise; a one-pole low-pass; a level. The mixer plays any of them with one function from a sine table, its
  notes structs in an array of 64 made once, starting each at its own sample. The game has five: bell, pluck,
  pad, bass, flute (`Music.cs`).
- **Looping and changing**: the step after a song's last is its first, and notes ringing over the end ring on
  into the start, so the seam is like any bar line (a test renders across it and finds no larger step than the
  music makes anyway, no gap, and the second time through like the first). A new song starts at once; the one
  before fades over 2 s and takes its notes with it. A song number below 0 is silence.
- **By place**: the title plays `title`, a world plays `cave` (`Soundscape.PlaySong`). Both pieces are our own:
  the cave's in D minor at 70 beats a minute, a bell over a rolling pluck, a pad and a bass, 16 bars (55 s);
  the title's in G at 84, a flute over a bell's broken chords, 16 bars (46 s).

## Consequences

- A new song is a block of text and a line naming it; a new instrument is a record.
- Music by hour of day, and songs for other places, are a place name and a text each when they come.
- The music's cost is its notes: about a dozen sound at once in these pieces.
