// The song of the Stranger's fight (Music.cs is the hub; decision 0149): the house's own tune gone over into E minor and run mad, and nobody plays it. The piano in the hall does, by itself, from the moment his wings open until he yields; while he only looks up there is no music at all (Playing.FollowSong). In six, at 126 beats of three a minute: two rounds of a dance, a third that climbs, and eight bars in which only
// the left hand runs on under a bell, about 30 seconds before it loops. Ours; a first try for the owner to judge.

namespace Game.Audio;

public static partial class Music
{
    const string DareSong = """
        tempo: 126
        beat: 3
        bar: 6

        chords: Em - - - - - | Em - - - - - | C - - - - - | B - - - - - | Em - - - - - | Am - - - - - | B - - - - - | Em - - - - -
        | Em - - - - - | G - - - - - | C - - - - - | B - - - - - | Am - - - - - | Em - - - - - | B - - - - - | Em - - - - -
        | G - - - - - | D - - - - - | Em - - - - - | B - - - - - | C - - - - - | G - - - - - | Am - - - - - | B - - - - -
        | Em - - - - - | C - - - - - | Am - - - - - | B - - - - - | Em - - - - - | C - - - - - | B - - - - - | B7 - - - - -

        notes keys 1.1: E5 F#5 G5 B5 - G5 | F#5 G5 F#5 E5 - B4 | C5 D5 E5 G5 - E5 | D#5 - F#5 B4 - . | E5 F#5 G5 B5 - G5 | A5 - C6 B5 - A5 | G5 F#5 E5 D#5 - F#5 | E5 - - - - .
        | E5 F#5 G5 B5 - E6 | D6 - B5 G5 - D5 | C5 E5 G5 C6 - G5 | F#5 - D#5 B4 - . | A5 - C6 E6 - C6 | B5 - G5 E5 - B4 | C5 B4 A4 F#4 - B4 | E5 - - - - .
        | B5 - D6 B5 - G5 | A5 - D6 A5 - F#5 | G5 A5 B5 E5 - G5 | F#5 - D#5 B4 - . | E5 - G5 C6 - B5 | D6 - B5 G5 - B5 | C6 B5 A5 G5 - E5 | F#5 G5 A5 B5 - .
        | E4 G4 B4 E5 B4 G4 | E4 G4 C5 E5 C5 G4 | E4 A4 C5 E5 C5 A4 | D#4 F#4 B4 D#5 B4 F#4 | E4 G4 B4 E5 B4 G4 | C4 E4 G4 C5 G4 E4 | B3 D#4 F#4 B4 F#4 D#4 | B3 D#4 F#4 A4 B4 D#5

        notes bell 0.62: . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | E6 - - - - - | C6 - - - - B5 | A5 - - - - C6 | B5 - - - - - | G6 - - - - F#6 | E6 - - - - - | D#6 - - F#6 - - | B5 - - - . .

        notes flute 0.6: . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | B4 - - - - - | B4 - - D5 - - | C5 - - - - - | D#5 - - - - - | E5 - - - - - | E5 - - - - - | D#5 - - F#5 - - | E5 - - - . .
        | D5 - - - - - | A4 - - D5 - - | B4 - - - - - | B4 - - D#5 - - | E5 - - - - - | D5 - - - - - | C5 - - E5 - - | D#5 - - F#5 - -
        | E5 - - - - - | E5 - - - - - | E5 - - - - - | D#5 - - - - - | E5 - - - - - | G5 - - - - - | F#5 - - - - - | F#5 - - D#5 - -

        arp keys 3 0.4: . 2 3 . 2 3
        bass bass 2 0.9: 1 - . 3 - .
        bass drum 2 0.85: 1 . . 1 . 1
        pad pad 3 0.3:
        """;
}
