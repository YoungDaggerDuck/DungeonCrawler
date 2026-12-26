// The two wands' sounds (SoundLibrary.cs is the hub; decision 0124): thrown, come down, and dry. Soft ones: a wand is used often, and none of these may tire.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Wands() =>
    [
        new("wand.bloom", 3, WandBloom, Stray: 0.6, Most: 3, What: "a seed thrown: a light flick and one small bell"),
        new("bloom.opens", 3, BloomOpens, Stray: 0.4, Most: 3, What: "a flower opening: three soft bells going up, and leaves"),
        new("wand.breach", 3, WandBreach, Stray: 0.5, Most: 3, What: "a small whale called: a short call sliding up, under water"),
        new("calf.splashes", 4, CalfSplashes, Stray: 0.8, Most: 4, What: "a small splash: a slap, and drops falling"),
        new("wand.dry", 2, WandDry, Stray: 0.5, Most: 1, What: "a wand with too little Glow: a dry tick"),
    ];

    static Tape WandBloom(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Swish(t, 0, 0.12, 900 * h.Between(0.95, 1.05), 2600, 0.5, h);
        Knock(t, 0.02, 1318 * h.Between(0.995, 1.005), 0.12, 0.5, (1, 1, 1), (2.76, 0.2, 0.4));
        return t.Peak(-17);
    }

    static Tape BloomOpens(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double root = 659 * h.Between(0.997, 1.003);
        Knock(t, 0, root, 0.20, 0.7, (1, 1, 1), (2, 0.25, 0.5));
        Knock(t, 0.06, root * 1.25, 0.22, 0.6, (1, 1, 1), (2, 0.2, 0.5));
        Knock(t, 0.12, root * 1.5, 0.28, 0.6, (1, 1, 1), (2, 0.2, 0.5));
        Grains(t, 0, 0.3, 14, 1400, 5000, 0.16, h);
        return t.Peak(-14);
    }

    static Tape WandBreach(Mulberry32 h)
    {
        var t = new Tape(0.6);
        // A call that slides up: many short tones close together, each a little higher than the last.
        for (int i = 0; i < 26; i++)
        {
            double u = i / 25.0;
            Knock(t, 0.012 * i, (300 + 230 * u * u) * h.Between(0.995, 1.005), 0.05, 0.40 * Math.Sin(Math.PI * (0.08 + 0.86 * u)), (1, 1, 1), (2, 0.3, 0.6));
        }
        Swish(t, 0, 0.3, 300, 900, 0.25, h);
        return t.Peak(-15);
    }

    static Tape CalfSplashes(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Burst(t, 0, 0.09, 300, 3200, 0.9, h);
        Knock(t, 0, 130 * h.Between(0.9, 1.1), 0.05, 0.7);
        for (int i = 0; i < 9; i++) Knock(t, 0.10 + i * 0.045 * h.Between(0.7, 1.3), 900 * h.Between(0.8, 2.0), 0.014, 0.28 - i * 0.022, (1, 1, 1));
        return t.Peak(-14);
    }

    static Tape WandDry(Mulberry32 h)
    {
        var t = new Tape(0.12);
        Knock(t, 0, 620 * h.Between(0.95, 1.05), 0.012, 1, Wooden);
        return t.Peak(-20);
    }
}
