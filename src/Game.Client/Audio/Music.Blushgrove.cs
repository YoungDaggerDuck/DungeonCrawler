// The song of the Blushgrove (Music.cs is the hub; decision 0137): ours, first played under the mock-up's film (tools/mockups/blushgrove_sound.py), which the owner approved. In D major and mostly on five notes of it, at a walking pace, a plucked string over long soft chords, with a small bell
// an octave above it where it opens out. Its first five notes are the bellflowers' own tune (Game.Sim's Blushgrove.TheTune): whoever hums it can ring them. Thirty-two bars, about two minutes before it comes round.

namespace Game.Audio;

public static partial class Music
{
    const string BlushgroveSong = """
        tempo: 66
        beat: 2
        bar: 8

        chords: D - - - - - - - | Bm7 - - - - - - - | Gmaj7 - - - - - - - | A - - - - - - -
        | D - - - - - - - | Bm7 - - - - - - - | Gmaj7 - - - - - - - | A - - - - - - -
        | Em7 - - - - - - - | A - - - - - - - | Gmaj7 - - - - - - - | D - - - - - - -
        | Gmaj7 - - - - - - - | D - - - - - - - | Em7 - - - - - - - | A - - - - - - -
        | D - - - - - - - | Gmaj7 - - - - - - - | D - - - - - - - | Gmaj7 - - - - - - -
        | Em7 - - - - - - - | A - - - - - - - | Bm7 - - - - - - - | Gmaj7 - - - - - - -
        | A - - - - - - - | D - - - - - - - | Bm7 - - - - - - - | Gmaj7 - - - - - - -
        | Em7 - - - - - - - | A - - - - - - - | D - - - - - - - | D - - - - - - -

        notes pluck 1.25: D5 - F#5 - B5 - E5 - | A5 - - - F#5 - E5 - | D5 - B4 - A4 - B4 - | E5 - - - C#5 - - -
        | D5 - F#5 - B5 - E5 - | A5 - B5 A5 F#5 - D5 - | B4 - D5 - E5 - D5 B4 | A4 - - - - - . .
        | G4 - B4 - D5 - B4 - | C#5 - E5 - A5 - E5 - | B4 - D5 E5 - F#5 - - | A5 - F#5 E5 - D5 - -
        | B4 - - - - - D5 - | A4 - - - - - F#4 - | G4 - - - B4 - - - | A4 - - - - - . .
        | D4 - F#4 - A4 - - - | B4 - - A4 F#4 - E4 - | D4 - F#4 - B4 - A4 - | G4 - F#4 - E4 - D4 -
        | G4 - B4 - D5 - B4 - | C#5 - E5 - - - A4 - | D5 - F#5 - A5 - F#5 - | F#5 - E5 - D5 - B4 -
        | E5 - F#5 - A5 - C#6 - | D5 - F#5 - B5 - D6 - | A5 - F#5 - B5 - D6 - | B5 - A5 - F#5 - D5 -
        | E5 - B5 - E6 - B5 - | E5 - F#5 - A5 - C#6 - | D6 - - - A5 - F#5 - | D5 - - - - - . .

        notes bell 0.34: . . . . . . . . | . . . . . . . . | . . . . . . . . | . . . . . . . .
        | D6 - . . . . E6 - | . . . . . . . . | . . . . . . . . | A5 - - - - - . .
        | . . . . . . . . | . . . . . . . . | . . . . . . . . | . . . . . . . .
        | D5 - - F#5 - - B5 - | - E5 - - A5 - - - | - - . . B5 - - - | A5 - - - - - . .
        | . . . . . . . . | . . . . . . . . | . . . . . . . . | . . . . . . . .
        | . . . . . . . . | . . . . . . . . | D6 - - - - - . . | . . . . B5 - - -
        | E6 - F#6 - A6 - - - | D6 - F#6 - B6 - - - | A6 - F#6 - B6 - - - | B6 - A6 - F#6 - D6 -
        | E6 - B6 - - - - - | E6 - F#6 - A6 - - - | D7 - - - A6 - F#6 - | D6 - - - - - . .

        arp pluck 3 0.5: . 1 . 2 . 3 . 2
        bass bass 2 0.7: 1 - - - 1 - - -
        pad pad 3 0.95:
        """;
}
