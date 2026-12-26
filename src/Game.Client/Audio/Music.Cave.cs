// The cave's song (Music.cs is the hub): slow and low, in D minor, a bell over a rolling pluck, a held pad and
// a bass. Sixteen bars of eighths at 70 beats a minute, about 55 seconds before it loops. Our own.

namespace Game.Audio;

public static partial class Music
{
    const string CaveSong = """
        tempo: 70
        beat: 2
        bar: 8

        chords: Dm - - - - - - - | Dm - - - - - - - | Bbmaj7 - - - - - - - | C - - - - - - -
        | Dm - - - - - - - | Am - - - - - - - | Bbmaj7 - - - - - - - | Asus4 - - - A - - -
        | Gm7 - - - - - - - | Dm - - - - - - - | Bbmaj7 - - - - - - - | F - - - - - - -
        | Gm7 - - - - - - - | Am - - - - - - - | Bbmaj7 - - - - - - - | Asus4 - - - A - - -

        notes bell 0.9: . . . . A4 - - - | D5 - - - C5 - A4 - | F5 - - - - - E5 - | D5 - - - E5 - - -
        | . . . . A4 - - - | E5 - - - D5 - C5 - | D5 - - - - - - - | . . . . . . . .
        | . . . . Bb4 - - - | A4 - - - F4 - A4 - | D5 - - - F5 - E5 - | C5 - - - - - - -
        | Bb4 - D5 - G5 - - - | E5 - - - C5 - A4 - | D5 - - - F5 - E5 D5 | E5 - - - C#5 - - -

        arp pluck 3 0.8: 1 3 4 3 5 3 4 3
        bass bass 2: 1 - - - - - 3 -
        pad pad 4 0.9:
        """;
}
