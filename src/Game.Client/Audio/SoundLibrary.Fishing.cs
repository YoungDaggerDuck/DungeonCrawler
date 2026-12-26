// The sounds of fishing (SoundLibrary.cs is the hub; decision 0157): a rod through the air, a float on the water, what nibbles at it and what takes it under, a reel that ticks, a line that breaks, a fish that fights, leaps and is out of the water; and what is held over a fire.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Fishing() =>
    [
        new(Cues.LineThrown, 3, LineThrown, Stray: 0.5, Most: 1, What: "a rod swung over, and the line running out after it"),
        new(Cues.FloatFalls, 3, FloatFalls, Stray: 0.8, Most: 2, What: "a float that comes down on water"),
        new(Cues.FishNibbles, 4, FishNibbles, Stray: 1.0, Most: 2, What: "something small touches the float: two soft plips"),
        new(Cues.FishBites, 3, FishBites, Stray: 0.4, Most: 1, What: "the float is pulled under: a bloop that goes down"),
        new(Cues.FishStruck, 3, FishStruck, Stray: 0.5, Most: 1, What: "the line goes tight, and the water with it"),
        new(Cues.LineTurns, 5, LineTurns, Stray: 0.7, Most: 3, What: "a reel: two small ticks"),
        new(Cues.FishFights, 4, FishFights, Stray: 0.9, Most: 2, What: "a fish that thrashes at the surface"),
        new(Cues.FishLeaps, 3, FishLeaps, Stray: 0.7, Most: 1, What: "a fish that leaps out of the water"),
        new(Cues.FishFalls, 3, FishFalls, Stray: 0.7, Most: 1, What: "and falls back into it"),
        new(Cues.FishDives, 2, FishDives, Stray: 0.4, Most: 1, What: "something heavy goes down to the bottom"),
        new(Cues.FishGone, 3, FishGone, Stray: 0.8, Most: 1, What: "a swirl, and it is gone"),
        new(Cues.FishOut, 3, FishOut, Stray: 0.6, Most: 1, What: "out of the water, dripping and beating its tail"),
        new(Cues.LineBreaks, 2, LineBreaks, Stray: 0.4, Most: 1, What: "a line that breaks"),
        new(Cues.LineIn, 3, LineIn, Stray: 0.6, Most: 1, What: "a line drawn in quickly, with nothing on it"),
        new(Cues.RodRings, 3, RodRings, Stray: 0.2, Most: 1, What: "a little bell on the end of a rod, that something rare has set going"),
        new(Cues.RareCaught, 1, RareCaught, Stray: 0, Most: 1, What: "something that hardly anybody has seen is out of the water: a chord that opens"),
        new(Cues.BellRung, 1, ShipsBell, Stray: 0, Most: 1, What: "the bell of a ship, struck once"),
        new(Cues.Sizzles, 3, Sizzles, Stray: 0.5, Most: 2, What: "a fish held over a fire"),
    ];

    // A bubble or a hollow in water that opens: it goes down.
    static void Bloop(Tape t, double at, double hz, double gain, double lower = 0.5)
    {
        for (int i = 0; i < 12; i++) Knock(t, at + i * 0.009, hz * (1 - (1 - lower) * i / 11.0), 0.018, gain * (1 - i / 16.0), (1, 1, 1), (2, 0.2, 0.6));
    }

    static Tape LineThrown(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.06, 0.24, 420, 2600, 0.8, h);
        // The reel runs, and slows.
        for (int k = 0; k < 13; k++) Knock(t, 0.24 + 0.022 * k + 0.0013 * k * k, 2300 * h.Between(0.95, 1.06), 0.0035, 0.22 - 0.012 * k, (1, 1, 1), (1.7, 0.4, 0.6));
        return t.Peak(-20);
    }

    static Tape FloatFalls(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Burst(t, 0, 0.05, 700, 3600, 0.35, h);
        Drop(t, 0.01, h.Between(520.0, 640.0), 0.8);
        Drop(t, 0.13, h.Between(900.0, 1150.0), 0.22);
        return t.Peak(-20);
    }

    static Tape FishNibbles(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Drop(t, 0, h.Between(950.0, 1200.0), 0.5);
        Drop(t, h.Between(0.07, 0.11), h.Between(1150.0, 1450.0), 0.3);
        return t.Peak(-24);
    }

    static Tape FishBites(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Bloop(t, 0, h.Between(560.0, 620.0), 1, 0.36);
        Burst(t, 0.02, 0.12, 300, 2200, 0.4, h);
        Drop(t, 0.24, 700, 0.3);
        // A small bell with it, for whoever looks elsewhere.
        Ting(t, 0.0, Hz(88), 0.16, 0.34);
        Ting(t, 0.09, Hz(93), 0.22, 0.30);
        return t.Peak(-15);
    }

    static Tape FishStruck(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0, 0.12, 700, 3000, 0.6, h);
        Ring_(t, 0.05, 310 * h.Between(0.97, 1.03), 0.16, 0.5);
        Burst(t, 0.05, 0.25, 260, 2600, 0.7, h);
        for (int k = 0; k < 5; k++) Drop(t, 0.16 + 0.07 * k, h.Between(600.0, 1300.0), 0.2);
        return t.Peak(-16);
    }

    // A taut string, struck.
    static void Ring_(Tape t, double at, double hz, double decay, double gain) => Knock(t, at, hz, decay, gain, (1, 1, 1), (2, 0.7, 0.7), (3, 0.5, 0.5), (4, 0.3, 0.4), (5.1, 0.2, 0.3));

    static Tape LineTurns(Mulberry32 h)
    {
        var t = new Tape(0.12);
        double hz = 1750 * h.Between(0.95, 1.06);
        Knock(t, 0, hz, 0.004, 0.7, (1, 1, 1), (1.62, 0.5, 0.7));
        Knock(t, 0.05, hz * 1.12, 0.004, 0.5, (1, 1, 1), (1.62, 0.5, 0.7));
        return t.Peak(-24.5);
    }

    static Tape FishFights(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 4; k++) Burst(t, 0.11 * k + h.Between(0.0, 0.03), 0.10, 320, 3200, 0.6 - 0.1 * k, h);
        for (int k = 0; k < 7; k++) Drop(t, 0.1 + 0.08 * k, h.Between(560.0, 1500.0), h.Between(0.12, 0.28));
        return t.Peak(-18);
    }

    static Tape FishLeaps(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0, 0.34, 380, 2600, 0.8, h);
        Burst(t, 0, 0.14, 300, 2400, 0.5, h);
        Grains(t, 0.12, 0.7, 34, 1200, 5200, 0.2, h);
        return t.Peak(-16);
    }

    static Tape FishFalls(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 105, 0.09, 0.8);
        Burst(t, 0, 0.30, 220, 2800, 0.9, h);
        Bloop(t, 0.06, 420, 0.5);
        for (int k = 0; k < 9; k++) Drop(t, 0.22 + 0.075 * k, h.Between(560.0, 1500.0), h.Between(0.08, 0.2));
        return t.Peak(-14);
    }

    static Tape FishDives(Mulberry32 h)
    {
        var t = new Tape(2.0);
        Knock(t, 0, 58, 0.34, 1);
        Burst(t, 0, 0.45, 140, 1900, 0.8, h);
        for (int k = 0; k < 7; k++) Bloop(t, 0.18 + 0.15 * k + h.Between(0.0, 0.05), 340 - 24 * k, 0.34, 0.6);
        Grains(t, 0.2, 1.2, 40, 700, 3600, 0.12, h);
        return t.Peak(-12);
    }

    static Tape FishGone(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0, 0.42, 900, 320, 0.5, h);
        Bloop(t, 0.04, 480, 0.4);
        Drop(t, 0.34, 820, 0.16);
        return t.Peak(-21);
    }

    static Tape FishOut(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Burst(t, 0, 0.22, 280, 3000, 0.8, h);
        Swish(t, 0.02, 0.3, 500, 2200, 0.4, h);
        // Its tail beats the air.
        for (int k = 0; k < 6; k++) Burst(t, 0.26 + 0.07 * k, 0.03, 500, 2600, 0.34 - 0.03 * k, h);
        for (int k = 0; k < 8; k++) Drop(t, 0.3 + 0.09 * k, h.Between(700.0, 1700.0), h.Between(0.06, 0.16));
        return t.Peak(-15);
    }

    static Tape LineBreaks(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 2600, 0.004, 1, (1, 1, 1), (1.9, 0.6, 0.7));
        Ring_(t, 0.002, 470, 0.07, 0.6);
        Swish(t, 0.01, 0.3, 2800, 500, 0.6, h);
        Burst(t, 0.1, 0.2, 300, 2200, 0.35, h);
        return t.Peak(-14);
    }

    static Tape LineIn(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 15; k++) Knock(t, 0.021 * k, (1650 + 55 * k) * h.Between(0.97, 1.03), 0.0035, 0.22, (1, 1, 1), (1.62, 0.4, 0.6));
        Drop(t, 0.02, 800, 0.24);
        return t.Peak(-24);
    }

    // Small and high, and nobody's hand steady: five strokes that thin out.
    static Tape RodRings(Mulberry32 h)
    {
        var t = new Tape(1.5);
        for (int k = 0; k < 5; k++) Ting(t, 0.085 * k + h.Between(0.0, 0.02), Hz(101 + (k & 1)), 0.34, 0.5 - 0.07 * k);
        Ting(t, 0.52, Hz(101), 0.6, 0.16);
        return t.Peak(-15);
    }

    // It opens upward, note by note, over a low warm one, and hangs there.
    static Tape RareCaught(Mulberry32 h)
    {
        var t = new Tape(4.3);
        Rung(t, 0, 50, 1.6, 0.55);
        Rung(t, 0.02, 57, 1.5, 0.45);
        for (int k = 0; k < 7; k++) Rung(t, 0.10 + 0.085 * k, ((ReadOnlySpan<int>)[62, 66, 69, 74, 78, 81, 86])[k], 1.5, 0.42);
        for (int k = 0; k < 5; k++) Ting(t, 0.78 + 0.13 * k, Hz(((ReadOnlySpan<int>)[90, 93, 98, 93, 102])[k]), 0.8, 0.20);
        Grains(t, 0.6, 2.2, 26, 3600, 9000, 0.05, h);
        return t.Peak(-12);
    }

    // Old bronze: a strike, and a hum that beats slowly, long after.
    static Tape ShipsBell(Mulberry32 h)
    {
        var t = new Tape(4.4);
        Knock(t, 0, 1900, 0.006, 0.4);
        Knock(t, 0, 523, 0.75, 1, (0.5, 0.5, 1.5), (1, 1, 1), (1.006, 0.7, 1), (1.19, 0.5, 0.8), (2.0, 0.55, 0.5), (2.74, 0.35, 0.35), (3.76, 0.2, 0.2));
        return t.Peak(-13);
    }

    static Tape Sizzles(Mulberry32 h)
    {
        var t = new Tape(1.5);
        // Fat in a flame: a hiss that swells and falls, and what spits out of it.
        var high = Biquad.HighPass(3200);
        for (int i = 0, n = Tape.At(1.3); i < n; i++)
        {
            double u = i / (double)n, swells = Math.Min(1, u / 0.12) * Math.Pow(1 - u, 0.8);
            t.Add(i, high.Next(h.Next() * 2 - 1) * 0.30 * swells * (0.75 + 0.25 * Math.Sin(u * 61) * Math.Sin(u * 23)));
        }
        Grains(t, 0.02, 1.2, 60, 1800, 7200, 0.35, h);
        Knock(t, 0.3, 240, 0.02, 0.2);
        return t.Peak(-22);
    }
}
