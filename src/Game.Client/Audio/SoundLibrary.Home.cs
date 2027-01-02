// How a bed of one's own sounds, and what is taken up again where one fell (decisions 0209 and 0210; SoundLibrary.cs is the hub): bedding that gives as somebody lies down in it, a few notes of a lullaby while the light is gone, and two buckles and a flap.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Home() =>
    [
        new(Cues.LiesDown, 3, LiesDown, Stray: 0.5, Most: 1, What: "somebody lies down in a bed: the bedding gives, and a blanket is pulled up"),
        new(Cues.Slumbers, 1, Slumbers, Stray: 0, Most: 1, What: "a night, or a day, slept away: five notes of a lullaby that go down, and one that comes up again"),
        new(Cues.PackTaken, 2, PackTaken, Stray: 0.4, Most: 1, What: "a rucksack opened and emptied: two buckles, a flap, and its things"),
    ];

    static Tape LiesDown(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Grains(t, 0, 0.30, 60, 1400, 5200, 0.22, h);
        Knock(t, 0.05, 92 * h.Between(0.95, 1.05), 0.07, 0.8, (1, 1, 1), (1.6, 0.4, 0.6));
        Groan(t, 0.12, 0.20, 150, 172, 0.10, h);
        Swish(t, 0.42, 0.34, 900, 2600, 0.20, h);
        return t.Peak(-21);
    }

    // A, G, D, E and down to the low A, slowing as it goes; then, as one wakes, the high A again. No third in it, so that it goes with any song that is playing.
    static Tape Slumbers(Mulberry32 h)
    {
        var t = new Tape(2.5);
        (int Note, double At, double Gain)[] song = [(81, 0.02, 0.5), (79, 0.28, 0.46), (74, 0.56, 0.44), (76, 0.88, 0.40), (69, 1.24, 0.42), (81, 1.78, 0.36)];
        foreach ((int note, double at, double gain) in song)
        {
            double hz = Levels.NoteHz(note);
            Knock(t, at, hz, 0.40, gain, (1, 1, 1), (2.0, 0.22, 0.6), (5.4, 0.08, 0.2));
            Knock(t, at, hz / 2, 0.5, gain * 0.4);
        }
        Swish(t, 0.1, 1.5, 260, 700, 0.05, h);
        return t.Peak(-18);
    }

    static Tape PackTaken(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 2; k++)
        {
            Knock(t, 0.11 * k, 2300 * h.Between(0.94, 1.06), 0.012, 0.5, (1, 1, 1), (2.7, 0.4, 0.5));
            Burst(t, 0.11 * k + 0.02, 0.02, 1800, 4200, 0.2, h);
        }
        Swish(t, 0.24, 0.16, 500, 1700, 0.42, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.36 + 0.07 * k, h.Between(300.0, 640.0), 0.022, 0.34 - 0.05 * k, Wooden);
        Grains(t, 0.34, 0.34, 40, 1200, 4600, 0.16, h);
        return t.Peak(-17);
    }
}
