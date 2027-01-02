// How the arms for every way of fighting sound where nothing in the game sounded so yet (decision 0285; SoundLibrary.cs is the hub): two stones knocked together, a bubble that leaves its ring and one that bursts, glass that splinters, sand that whirls, and a gong. And of the useful things of decision 0286 a small bell of silver, and a flask that runs full.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheArsenal() =>
    [
        new("stones.spark", 4, StonesSpark, Stray: 0.9, Most: 2, What: "two stones knocked together: a hard click, and a hiss of sparks"),
        new("bubble.leaves", 4, BubbleLeaves, Stray: 1.2, Most: 2, What: "a bubble leaves its ring: a small round note that bends upward"),
        new("bubble.bursts", 4, BubbleBursts, Stray: 1.2, Most: 3, What: "and bursts: a soft wet pop"),
        new("glass.splinters", 4, GlassSplinters, Stray: 0.9, Most: 2, What: "a knife of glass goes to pieces: a clear crack, and a few that tinkle after it"),
        new("dust.whirls", 3, DustWhirls, Stray: 0.5, Most: 2, What: "sand begins to go round: a breath that turns in on itself, full of grains"),
        new("gong.rings", 3, GongRings, Stray: 0.3, Most: 2, What: "a gong is struck: low and broad, its voices beating against each other as it dies away"),
        new(Cues.ChestTolls, 3, ChestTolls_, Stray: 0.2, Most: 1, What: "a small bell of silver, twice, as if somebody had only just touched it"),
        new(Cues.FlaskFills, 3, FlaskFills_, Stray: 0.5, Most: 1, What: "water runs into a flask: gulps that grow higher as it fills"),
    ];

    static Tape StonesSpark(Mulberry32 h)
    {
        var t = new Tape(0.30);
        Knock(t, 0, 1240 * h.Between(0.92, 1.08), 0.022, 0.9, (1, 1, 1), (1.83, 0.6, 0.7), (2.71, 0.3, 0.5));
        Burst(t, 0, 0.012, 1800, 9000, 0.8, h);
        Grains(t, 0.012, 0.20, 26, 2600, 9500, 0.30, h);
        return t.Peak(-15);
    }

    static Tape BubbleLeaves(Mulberry32 h)
    {
        var t = new Tape(0.26);
        double low = 430 * h.Between(0.92, 1.10);
        // (A round note that bends up is three short ones, each a little higher, laid into each other.)
        for (int k = 0; k < 5; k++) Knock(t, 0.018 * k, low * (1 + 0.16 * k), 0.040, 0.42 + 0.05 * k);
        Air(t, 0, 0.16, 500, 2600, 0.10, h);
        return t.Peak(-19);
    }

    static Tape BubbleBursts(Mulberry32 h)
    {
        var t = new Tape(0.18);
        Knock(t, 0, 760 * h.Between(0.9, 1.12), 0.018, 0.8);
        Knock(t, 0.006, 1180 * h.Between(0.9, 1.12), 0.012, 0.45);
        Burst(t, 0, 0.022, 900, 5200, 0.45, h);
        Grains(t, 0.02, 0.10, 7, 1400, 4800, 0.16, h);
        return t.Peak(-18);
    }

    static Tape GlassSplinters(Mulberry32 h)
    {
        var t = new Tape(0.52);
        Burst(t, 0, 0.014, 2600, 11000, 0.9, h);
        Knock(t, 0, 2350 * h.Between(0.94, 1.06), 0.05, 0.5, (1, 1, 1), (1.47, 0.7, 0.8), (2.09, 0.4, 0.6));
        for (int k = 0; k < 6; k++) Ting(t, 0.03 + h.Between(0.0, 0.24), 2100 * h.Between(0.9, 2.1), 0.045, 0.20 * h.Between(0.5, 1.0));
        return t.Peak(-16);
    }

    static Tape DustWhirls(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Swish(t, 0, 0.40, 260, 1500, 0.55, h);
        Swish(t, 0.24, 0.42, 1300, 480, 0.40, h);
        Swish(t, 0.46, 0.44, 420, 1100, 0.22, h);
        Grains(t, 0.05, 0.75, 60, 1900, 7200, 0.14, h);
        return t.Peak(-17);
    }

    static Tape GongRings(Mulberry32 h)
    {
        var t = new Tape(2.4);
        double low = 110 * h.Between(0.985, 1.015);
        // (Two of each voice, a hair apart, so that they beat; and the high ones come up a moment after the stroke, as a gong's do.)
        Knock(t, 0, low, 1.15, 0.85, (1, 1, 1), (1.008, 0.7, 1), (2.02, 0.5, 0.8), (2.045, 0.4, 0.8), (2.93, 0.34, 0.6), (4.14, 0.22, 0.45));
        Knock(t, 0.035, low * 5.37, 0.42, 0.20, (1, 1, 1), (1.013, 0.8, 1), (1.31, 0.6, 0.8), (1.72, 0.4, 0.6));
        Burst(t, 0, 0.03, 120, 1400, 0.5, h);
        Air(t, 0.02, 0.7, 1800, 5200, 0.07, h);
        return t.Peak(-11);
    }

    static Tape ChestTolls_(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double at = 0, high = 1318.5 * h.Between(0.997, 1.003);
        foreach (double much in (ReadOnlySpan<double>)[0.8, 0.5])
        {
            Knock(t, at, high, 0.46, much, (1, 1, 1), (2.41, 0.34, 0.6), (3.9, 0.16, 0.4));
            Ting(t, at, high * 2.003, 0.30, 0.22 * much);
            (at, high) = (at + 0.23, high * 1.122);
        }
        return t.Peak(-20);
    }

    static Tape FlaskFills_(Mulberry32 h)
    {
        var t = new Tape(0.95);
        for (int k = 0; k < 7; k++)
        {
            double at = 0.02 + 0.115 * k, hz = (330 + 62 * k) * h.Between(0.96, 1.05);
            Knock(t, at, hz, 0.045, 0.55);
            Knock(t, at + 0.030, hz * 1.24, 0.030, 0.30);
        }
        Air(t, 0, 0.85, 600, 3200, 0.10, h);
        return t.Peak(-18);
    }
}
