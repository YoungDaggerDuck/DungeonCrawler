// The two songs of the Sleepy Mole (Music.cs is the hub; decision 0143), ours, in G major and in six: the house's own, slow and half asleep, as a tune is hummed by somebody who is thinking of something else; and the reel Ebbe plays on his lute of an evening, the
// same tune awake, first played under the mock-up's film (tools/mockups/little_sound.py), which the owner approved. While he plays it is the reel, and when he puts the lute down the other is under it again (Playing.FollowSong).

namespace Game.Audio;

public static partial class Music
{
    const string TavernSong = """
        tempo: 54
        beat: 3
        bar: 6

        chords: G - - - - - | C - - - - - | Am - - - - - | D - - - - - | G - - - - - | C - - - - - | D - - - - - | G - - - - -
        | Em - - - - - | C - - - - - | G - - - - - | D - - - - - | Em - - - - - | C - - - - - | D - - - - - | G - - - - -
        | Em7 - - - - - | Cmaj7 - - - - - | G - - - - - | D - - - - - | Em7 - - - - - | Am7 - - - - - | Cmaj7 - - - - - | D - - - - -
        | G - - - - - | C - - - - - | Am - - - - - | D - - - - - | G - - - - - | C - - - - - | D - - - - - | G - - - - -

        notes pluck 1.05: D5 - - - - B4 | C5 - - E5 - - | C5 - - - - A4 | A4 - - - . . | D5 - - - - B4 | E5 - - G5 - - | F#5 - - - - D5 | D5 - - - . .
        | E5 - - G5 - - | E5 - - D5 - C5 | B4 - - D5 - - | A4 - - - . . | G4 - - B4 - - | C5 - - B4 - A4 | A4 - - - - F#4 | G4 - - - . .
        | . . . . . . | . . . B4 - D5 | D5 - - - . . | . . . . . . | . . . G4 - B4 | C5 - - - - - | B4 - - G4 - - | A4 - - - . .
        | D5 - - B4 - G4 | C5 - - E5 - - | C5 - A4 B4 - C5 | A4 - - - . . | D5 - - B4 - G4 | E5 - - G5 - - | A4 - B4 C5 - A4 | G4 - - - . .

        notes flute 0.42: . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | G4 - - B4 - - | E5 - - - . . | D5 - - B4 - - | A4 - - - . . | G4 - - B4 - - | E5 - - C5 - - | G4 - - B4 - - | A4 - - F#4 - -
        | B4 - - - . . | G4 - - - . . | E4 - - - . . | F#4 - - - . . | B4 - - - . . | C5 - - - . . | F#4 - - - . . | G4 - - - . .

        notes bell 0.22: . . . . . . | . . . . . . | . . . . . . | . . . D6 - - | . . . . . . | . . . . . . | . . . . . . | . . . G6 - -
        | . . . . . . | . . . . . . | . . . . . . | . . . F#6 - - | . . . . . . | . . . . . . | . . . . . . | . . . D6 - -
        | E6 - - . . . | . . . . . . | D6 - - . . . | . . . A5 - - | E6 - - . . . | . . . . . . | B5 - - . . . | . . . D6 - -
        | . . . . . . | . . . . . . | . . . . . . | . . . A5 - - | . . . . . . | . . . . . . | . . . . . . | . . . G6 - -

        arp pluck 3 0.38: 1 . 2 3 . 2
        bass bass 2 0.6: 1 - - - - -
        pad pad 3 0.9:
        """;

    const string ReelSong = """
        tempo: 100
        beat: 3
        bar: 6

        chords: G - - - - - | C - - - - - | Am - - - - - | D - - - - - | G - - - - - | C - - - - - | D - - - - - | G - - - - -
        | Em - - - - - | C - - - - - | G - - - - - | D - - - - - | Em - - - - - | C - - - - - | D - - - - - | G - - - - -
        | G - - - - - | C - - - - - | Am - - - - - | D - - - - - | G - - - - - | C - - - - - | D - - - - - | G - - - - -
        | Em - - - - - | C - - - - - | G - - - - - | D - - - - - | Em - - - - - | C - - - - - | D - - - - - | G - - - - -
        | Em - - - - - | D - - - - - | C - - - - - | G - - - - - | Em - - - - - | D - - - - - | C - - D - - | G - - - - -
        | Am - - - - - | Em - - - - - | Am - - - - - | D - - - - - | G - - - - - | C - - - - - | D - - - - - | G - - - - -

        notes pluck 1.35: D5 - B4 G4 - B4 | C5 - E5 D5 - B4 | C5 - A4 A4 B4 C5 | B4 - A4 D4 - . | D5 - B4 G4 - B4 | C5 - E5 G5 - E5 | D5 - C5 B4 - A4 | G4 - . G4 A4 B4
        | E5 - G5 G5 - F#5 | E5 - D5 E5 - . | D5 - G5 G5 - A5 | B5 - A5 A5 - . | G5 - F#5 E5 - D5 | E5 - C5 D5 - B4 | C5 B4 A4 B4 - A4 | G4 - - - - .
        | D5 - B4 G4 - B4 | C5 - E5 D5 - B4 | C5 - A4 A4 B4 C5 | B4 - A4 D4 - . | D5 - B4 G4 - B4 | C5 - E5 G5 - E5 | D5 - C5 B4 - A4 | G4 - . G4 A4 B4
        | E5 - G5 G5 - F#5 | E5 - D5 E5 - . | D5 - G5 G5 - A5 | B5 - A5 A5 - . | G5 - F#5 E5 - D5 | E5 - C5 D5 - B4 | C5 B4 A4 B4 - A4 | G4 - - - - .
        | E5 F#5 G5 E5 - B4 | D5 - F#5 A5 - F#5 | E5 - G5 C5 - E5 | D5 - - B4 C5 D5 | E5 F#5 G5 B5 - G5 | A5 - F#5 D5 - F#5 | G5 E5 C5 D5 - F#5 | G5 - - - - .
        | A5 - G5 E5 - C5 | B4 - E5 G5 - E5 | C5 D5 E5 A5 - G5 | F#5 - . D5 E5 F#5 | G5 - D5 B4 - D5 | E5 - G5 E5 - C5 | B4 C5 B4 A4 - F#4 | G4 - - - - .

        notes flute 0.62: . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . . | . . . . . .
        | D5 - B4 G4 - B4 | C5 - E5 D5 - B4 | C5 - A4 A4 B4 C5 | B4 - A4 D4 - . | D5 - B4 G4 - B4 | C5 - E5 G5 - E5 | D5 - C5 B4 - A4 | G4 - . G4 A4 B4
        | E5 - G5 G5 - F#5 | E5 - D5 E5 - . | D5 - G5 G5 - A5 | B5 - A5 A5 - . | G5 - F#5 E5 - D5 | E5 - C5 D5 - B4 | C5 B4 A4 B4 - A4 | G4 - - - - .
        | G4 - - B4 - - | A4 - - D5 - - | G4 - - E4 - - | G4 - - D5 - - | G4 - - B4 - - | A4 - - D5 - - | E5 - - A4 - - | B4 - - - - .
        | E5 - - C5 - - | B4 - - G4 - - | A4 - - C5 - - | A4 - - - . . | D5 - B4 G4 - B4 | C5 - E5 C5 - G4 | D5 - - C5 - A4 | G4 - - - - .

        arp pluck 3 0.62: 1 . 2 3 . 2
        bass bass 2 0.85: 1 - - 3 - -
        bass drum 2 0.5: 1 . . 1 . 1
        pad pad 3 0.35:
        """;
}
