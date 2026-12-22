// The song of the waking stone (Music.cs is the hub; decision 0122): heard while it is awake and bound, and never else. In C minor, on the notes the signs of its lock ring (SoundLibrary.Temple.cs), so
// that the fight grows out of the waking; freed, it falls silent under the bells of the freeing, which are the same notes turned to E flat. A drum and a bass go by three, three and two; a plucked
// string runs over them; a bell calls, and calls higher. Sixteen bars of eighths at 108 beats a minute, about 36 seconds before it loops. Our own; a first try for the owner to judge.

namespace Game.Audio;

public static partial class Music
{
    const string WakingSong = """
        tempo: 108
        beat: 2
        bar: 8

        chords: Cm - - - - - - - | Cm - - - - - - - | Ab - - - - - - - | Bb - - - - - - -
        | Cm - - - - - - - | Cm - - - - - - - | Fm - - - - - - - | G - - - - - - -
        | Cm - - - - - - - | Eb - - - - - - - | Ab - - - - - - - | Bb - - - - - - -
        | Fm - - - - - - - | Cm - - - - - - - | Ab - - - - - - - | Gsus4 - - - G - - -

        notes bell 0.85: . . . . . . . . | . . . . . . G4 Bb4 | C5 - - - Bb4 - G4 - | F4 - - - - - D4 F4
        | G4 - - - Eb4 - C4 - | G4 - - - - - G4 Bb4 | C5 - - - Ab4 - F4 - | D4 - - - B3 - D4 -
        | Eb5 - - - D5 - C5 - | Bb4 - - - G4 - Bb4 - | C5 - - - Eb5 - C5 - | D5 - - - Bb4 - F4 -
        | Ab4 - - - C5 - F5 - | G5 - - - Eb5 - C5 - | Ab4 - C5 - Eb5 - D5 - | C5 - - - B4 - D5 -

        arp pluck 3 0.65: 1 3 4 3 5 3 4 3
        bass bass 2 0.8: 1 - . 1 - . 3 -
        bass drum 2 1: 1 . . 1 . . 1 .
        pad pad 3 0.7:
        """;
}
