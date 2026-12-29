// The sounds of ore and of the first smithy (decision 0189; SoundLibrary.cs is the hub): a pick into rock that has metal in it, a thing of metal struck, taken up and set down, something melted, and something beaten on the anvil.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    /// <summary>When the hammer comes down on the anvil as something is made there, in seconds from its making: the picture's hammer goes by the same (Scene.Smithy.cs).</summary>
    public static readonly double[] Beats = [0.20, 0.62, 1.04];

    // The modes of a heavy lump of bronze struck: not in tune with each other, the high ones soon gone.
    static readonly (double, double, double)[] Bronze = [(1, 1, 1), (2.09, 0.55, 0.8), (3.43, 0.5, 0.55), (5.12, 0.3, 0.35), (7.4, 0.16, 0.22)];

    static IEnumerable<SoundDef> Metal() =>
    [
        new("dig.ore", 4, DigOre, Stray: 1, Most: 4, What: "a pick into rock with metal in it: the stone's tink, and under it something that rings"),
        new("break.ore", 3, BreakOre, Stray: 1, Most: 3, What: "ore breaking out: a crack, rubble, and nuggets falling on the floor"),
        new("dig.metal", 3, DigMetal, Stray: 0.6, Most: 3, What: "a pick on an anvil: it rings"),
        new("break.metal", 2, BreakMetal, Stray: 0.6, Most: 2, What: "an anvil knocked loose: a deep ring and a thud"),
        new("place.metal", 2, PlaceMetal, Stray: 0.6, Most: 2, What: "an anvil set down: a heavy thud, and a short ring"),
        new("metal.melts", 2, Melts, Stray: 0.4, Most: 2, What: "ore melting: the fire draws breath, the metal bubbles, and runs hissing into its mould"),
        new("bellows.blown", 2, Blown, Stray: 0.4, Most: 2, What: "iron or steel at the bellows: two long breaths, the fire roaring up at each, and the metal running white"),
        new("stone.set", 2, StoneSet, Stray: 0.4, Most: 2, What: "something made at the jeweller's bench: a file, three small taps, and a stone that rings as it is held"),
        new("compass.set", 2, CompassSet, Stray: 0.3, Most: 1, What: "a needle told where home is: a lid's click, and a small shiver of steel"),
        new("anvil.beaten", 2, Beaten, Stray: 0.3, Most: 2, What: "something beaten on the anvil: three blows, each with a ring, the last the longest"),
    ];

    static Tape DigOre(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 1700 * h.Between(0.95, 1.05), 0.022, 0.8, (1, 1, 1), (2.31, 0.6, 0.6), (3.93, 0.35, 0.4));
        Knock(t, 0.004, 980 * h.Between(0.96, 1.04), 0.10, 0.5, Bronze);
        Knock(t, 0, 140, 0.02, 0.6);
        Burst(t, 0, 0.015, 2000, 9000, 0.5, h);
        Grains(t, 0.01, 0.1, 12, 2000, 7000, 0.2, h);
        return t.Peak(-9);
    }

    static Tape BreakOre(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Burst(t, 0, 0.05, 400, 7000, 0.9, h);
        Knock(t, 0, 110, 0.05, 0.9, (1, 1, 1), (1.7, 0.5, 0.6));
        Knock(t, 0.005, 820 * h.Between(0.96, 1.04), 0.14, 0.45, Bronze);
        Grains(t, 0.02, 0.34, 34, 900, 6000, 0.35, h);
        // The nuggets, each a little smaller than the last, coming down one after the other.
        double at = 0.16, hz = 1350;
        for (int k = 0; k < 4; k++)
        {
            Knock(t, at, hz * h.Between(0.94, 1.06), 0.05, 0.36 - 0.06 * k, Bronze);
            at += h.Between(0.07, 0.14);
            hz *= 1.12;
        }
        return t.Peak(-8);
    }

    static Tape DigMetal(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0, 760 * h.Between(0.98, 1.02), 0.20, 1, Bronze);
        Burst(t, 0, 0.004, 2500, 11000, 0.4, h);
        return t.Peak(-11);
    }

    static Tape BreakMetal(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Knock(t, 0, 620 * h.Between(0.98, 1.02), 0.26, 0.8, Bronze);
        Knock(t, 0.03, 82, 0.09, 1, (1, 1, 1), (1.6, 0.5, 0.5));
        Burst(t, 0.03, 0.05, 150, 1800, 0.5, h);
        return t.Peak(-9);
    }

    static Tape PlaceMetal(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 76, 0.10, 1, (1, 1, 1), (1.6, 0.5, 0.5));
        Burst(t, 0, 0.04, 150, 1600, 0.5, h);
        Knock(t, 0.012, 700 * h.Between(0.98, 1.02), 0.11, 0.35, Bronze);
        return t.Peak(-10);
    }

    static Tape Melts(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Swish(t, 0, 0.7, 180, 900, 0.5, h);
        Swish(t, 0.5, 1.3, 700, 240, 0.34, h);
        // Bubbles, thick and slow, each a drop that goes up.
        for (int k = 0; k < 9; k++) Knock(t, 0.35 + 0.17 * k + h.Between(0, 0.09), h.Between(120, 230) * (1 + 0.03 * k), 0.045, h.Between(0.25, 0.5), (1, 1, 1), (1.5, 0.4, 0.6));
        // It runs, and hisses where it is caught.
        Swish(t, 1.15, 0.85, 2600, 5200, 0.20, h);
        Grains(t, 1.1, 0.95, 46, 2500, 8000, 0.12, h);
        Knock(t, 1.85, 900, 0.14, 0.16, Bronze);
        return t.Peak(-12);
    }

    static Tape Blown(Mulberry32 h)
    {
        var t = new Tape(2.4);
        for (int k = 0; k < 2; k++)
        {
            // The board comes down: leather and air; the fire answers, deep and loud; the board goes up again.
            double at = 0.05 + 0.78 * k;
            Knock(t, at, 95, 0.05, 0.4, (1, 1, 1), (1.7, 0.4, 0.5));
            Swish(t, at, 0.46, 320, 1500, 0.55, h);
            Swish(t, at + 0.10, 0.60, 110, 420, 0.70, h);
            Swish(t, at + 0.46, 0.26, 1300, 500, 0.14, h);
        }
        for (int k = 0; k < 6; k++) Knock(t, 0.5 + 0.2 * k + h.Between(0, 0.09), h.Between(140, 260), 0.04, h.Between(0.2, 0.36), (1, 1, 1), (1.5, 0.4, 0.6));
        Swish(t, 1.5, 0.7, 3000, 6400, 0.18, h);
        Grains(t, 1.45, 0.75, 44, 3000, 9000, 0.11, h);
        return t.Peak(-11);
    }

    static Tape StoneSet(Mulberry32 h)
    {
        var t = new Tape(1.9);
        for (int k = 0; k < 3; k++) Swish(t, 0.02 + 0.17 * k, 0.12, 2600, 4800, 0.16, h);
        double[] at = [0.62, 0.80, 0.95];
        for (int k = 0; k < at.Length; k++)
        {
            Knock(t, at[k], 2300 * h.Between(0.98, 1.02), 0.03, 0.4, Bronze);
            Burst(t, at[k], 0.003, 3000, 12000, 0.25, h);
        }
        // The stone, held: glass, high and clear.
        foreach ((double hz, double gain) in new[] { (1568.0, 0.5), (2349.0, 0.34), (3136.0, 0.22) }) Knock(t, 1.15, hz * h.Between(0.998, 1.002), 0.34, gain);
        return t.Peak(-12);
    }

    static Tape CompassSet(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Burst(t, 0, 0.004, 1800, 9000, 0.6, h);
        Knock(t, 0, 420, 0.018, 0.5, Bronze);
        for (int k = 0; k < 5; k++) Knock(t, 0.10 + 0.07 * k, 2637 * (k % 2 == 0 ? 1 : 0.985), 0.09, 0.30 / (1 + 0.5 * k));
        return t.Peak(-14);
    }

    static Tape Beaten(Mulberry32 h)
    {
        var t = new Tape(2.4);
        for (int k = 0; k < Beats.Length; k++)
        {
            double at = Beats[k], gain = k == 2 ? 1 : 0.8;
            Knock(t, at, 1180 * h.Between(0.985, 1.015) * (k == 1 ? 1.03 : 1), k == 2 ? 0.34 : 0.17, gain, Bronze);
            Knock(t, at, 150, 0.03, 0.5 * gain);
            Burst(t, at, 0.005, 2500, 12000, 0.45 * gain, h);
            // The hammer bounces, once, lightly.
            if (k < 2) Knock(t, at + 0.13, 1260 * h.Between(0.98, 1.02), 0.07, 0.16, Bronze);
        }
        return t.Peak(-10);
    }
}
