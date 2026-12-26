// The song of the Stranger's second form (Music.cs is the hub; decision 0152): his first (Music.Dare.cs) gone over by an organ, and quicker. Not a note while he lies on the floor and the candles go out; it begins as his four wings open. The house's own tune is still in it, in the piano's right hand, but
// the organ has it in long notes under and over, the drum gallops, and twice it leans on an F that has no business in E minor. Forty bars of six eighths at 146 beats a minute, about 33 seconds before it loops. Ours; a first try for the owner to judge.

namespace Game.Audio;

public static partial class Music
{
    const string KingSong = """
        tempo: 146
        beat: 3
        bar: 6

        chords: Em - - - - - | Em - - - - - | C - - - - - | B - - - - - | Em - - - - - | Em - - - - - | F - - - - - | B - - - - -
        | Em - - - - - | D - - - - - | C - - - - - | B - - - - - | Em - - - - - | Am - - - - - | B - - - - - | Em - - - - -
        | C - - - - - | B - - - - - | C - - - - - | B - - - - - | Am - - - - - | G - - - - - | F - - - - - | B7 - - - - -
        | Am - - - - - | Em - - - - - | F - - - - - | C - - - - - | Am - - - - - | Em - - - - - | F - - - - - | B7 - - - - -
        | Em - - - - - | C - - - - - | G - - - - - | D - - - - - | Am - - - - - | Em - - - - - | B - - - - - | B7 - - - - -

        notes organ 0.72: B4 - - - - - | E5 - - G5 - - | E5 - - - - - | D#5 - - F#5 - - | G5 - - - - - | B5 - - A5 - G5 | A5 - - C6 - - | B5 - - F#5 - -
        | G4 - - B4 - - | F#4 - - A4 - - | E4 - - G4 - - | F#4 - - D#4 - - | B4 - - - - - | C5 - - E5 - - | D#5 - - F#5 - - | E5 - - - - .
        | E5 - - - - - | D#5 - - - - - | E5 - - G5 - - | F#5 - - D#5 - - | C6 - - B5 - A5 | B5 - - - - - | A5 - - C6 - - | B5 - - D#6 - -
        | A4 - - C5 - - | B4 - - E5 - - | C5 - - F5 - - | E5 - - G5 - - | A5 - - C6 - - | G5 - - B5 - - | A5 - - F5 - - | D#5 - - F#5 - -
        | E5 - - B5 - - | C6 - - G5 - - | B5 - - D6 - - | A5 - - F#5 - - | C6 - - E6 - - | B5 - - G5 - - | F#5 - - - - - | A5 - - D#5 - -

        notes keys 0.78: E4 G4 B4 E5 B4 G4 | E4 G4 B4 E5 B4 G4 | E4 G4 C5 E5 C5 G4 | D#4 F#4 B4 D#5 B4 F#4 | E4 G4 B4 E5 B4 G4 | E4 G4 B4 E5 B4 G4 | F4 A4 C5 F5 C5 A4 | D#4 F#4 B4 D#5 B4 F#4
        | E5 F#5 G5 B5 A5 G5 | F#5 G5 A5 D6 A5 F#5 | E5 F#5 G5 C6 G5 E5 | D#5 E5 F#5 B5 F#5 D#5 | E5 G5 B5 E6 B5 G5 | A5 B5 C6 E6 C6 A5 | B5 A5 F#5 D#5 F#5 A5 | G5 E5 B4 E5 - .
        | E4 G4 C5 E5 C5 G4 | D#4 F#4 B4 D#5 B4 F#4 | E4 G4 C5 E5 C5 G4 | D#4 F#4 B4 F#5 D#5 B4 | E4 A4 C5 E5 C5 A4 | D4 G4 B4 D5 B4 G4 | F4 A4 C5 F5 C5 A4 | F#4 A4 B4 D#5 F#5 A5
        | E4 A4 C5 E5 C5 A4 | E4 G4 B4 E5 B4 G4 | F4 A4 C5 F5 C5 A4 | E4 G4 C5 E5 C5 G4 | E5 A5 C6 E6 C6 A5 | E5 G5 B5 E6 B5 G5 | F5 A5 C6 A5 F5 C5 | D#5 F#5 A5 B5 A5 F#5
        | E5 G5 B5 E6 B5 G5 | E5 G5 C6 E6 C6 G5 | D5 G5 B5 D6 B5 G5 | D5 F#5 A5 D6 A5 F#5 | E5 A5 C6 E6 C6 A5 | E5 G5 B5 E6 B5 G5 | D#5 F#5 B5 D#6 B5 F#5 | D#5 F#5 A5 B5 C6 D#6

        notes bell 0.5: E6 - - - - - | . . . . . . | . . . . . . | B5 - - - - - | E6 - - - - - | . . . . . . | C6 - - - - - | B5 - - - - -
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | G6 - - - - - | F#6 - - - - - | G6 - - - - - | F#6 - - - - - | E6 - - - - - | D6 - - - - - | C6 - - - - - | B5 - - D#6 - -
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | E6 - - - - - | D6 - - - - - | C6 - - - - - | B5 - - D#6 - -
        | E6 - - - - - | . . . . . . | D6 - - - - - | . . . . . . | C6 - - - - - | . . . . . . | B5 - - - - - | D#6 - - F#6 - -

        bass bass 2 0.82: 1 . 1 1 . 3
        bass drum 2 0.8: 1 1 . 1 . 1
        pad pad 3 0.3:
        """;
}
