// The title's song (Music.cs is the hub): brighter, in G, a flute over a bell's broken chords, a pad and a
// bass. Sixteen bars of eighths at 84 beats a minute, about 46 seconds before it loops. Our own.

namespace Game.Audio;

public static partial class Music
{
    const string TitleSong = """
        tempo: 84
        beat: 2
        bar: 8

        chords: G - - - - - - - | D - - - - - - - | Em - - - - - - - | C - - - - - - -
        | G - - - - - - - | D - - - - - - - | C - - - - - - - | D - - - - - - -
        | Em - - - - - - - | C - - - - - - - | G - - - - - - - | D - - - - - - -
        | Em - - - - - - - | C - - - - - - - | Am7 - - - - - - - | Dsus4 - - - D - - -

        notes flute: G4 - - - B4 - D5 - | F#5 - - - E5 - D5 - | E5 - - - - - B4 - | C5 - - - E5 - G5 -
        | D5 - - - B4 - G4 - | A4 - - - F#4 - A4 - | G4 - E4 - G4 - C5 - | A4 - - - - - . .
        | B4 - - - E5 - G5 - | G5 - - - E5 - C5 - | D5 - - - B4 - D5 - | A4 - - - D5 - F#5 -
        | G5 - - - E5 - B4 - | C5 - - - E5 - G5 - | E5 - - - C5 - A4 - | A4 - - - F#4 - - -

        arp bell 4 0.5: 1 2 3 2 4 3 2 3
        bass bass 2: 1 - - 3 - - 1 -
        pad pad 3 0.8:
        """;
}
