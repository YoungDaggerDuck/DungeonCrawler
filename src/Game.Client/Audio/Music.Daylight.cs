// The song of daylight (Music.cs is the hub; decision 0075): heard where a place under the sky is felt, a meadow, a
// grove, a skywell. In F major, the cave's D minor's relative, at the cave's 70 beats a minute, so the move between
// them is a change of light and not of key or pulse: a flute over a plucked string's broken chords, a held pad and a
// bass. Sixteen bars of eighths, about 55 seconds before it loops. Our own; a first try for the owner to judge.

namespace Game.Audio;

public static partial class Music
{
    const string DaylightSong = """
        tempo: 70
        beat: 2
        bar: 8

        chords: Fmaj7 - - - - - - - | C - - - - - - - | Dm - - - - - - - | Bbmaj7 - - - - - - -
        | F - - - - - - - | Am - - - - - - - | Bbmaj7 - - - - - - - | Csus4 - - - C - - -
        | Dm - - - - - - - | Am - - - - - - - | Bbmaj7 - - - - - - - | F - - - - - - -
        | Gm7 - - - - - - - | C - - - - - - - | Bbmaj7 - - - - - - - | Csus4 - - - C - - -

        notes flute: C5 - - - A4 - C5 - | E5 - - - D5 - C5 - | D5 - - - F5 - E5 - | D5 - - - - - . .
        | A4 - - - C5 - F5 - | E5 - - - C5 - A4 - | D5 - - - C5 - Bb4 - | C5 - - - - - . .
        | F5 - - - E5 - D5 - | C5 - - - E5 - A4 - | Bb4 - D5 - F5 - - - | F5 - - - C5 - A4 -
        | G4 - Bb4 - D5 - - - | E5 - - - G5 - E5 - | D5 - - - C5 - Bb4 A4 | G4 - - - - - . .

        arp pluck 3 0.7: 1 2 3 2 4 3 2 3
        bass bass 2: 1 - - - 3 - - -
        pad pad 4 0.8:
        """;
}
