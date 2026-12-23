// The Starwell's sounds (SoundLibrary.cs is the hub; decision 0125): steps in water a hand deep, the whale's voice, long and low and sliding, the two of them leaping, and the stars, which are bells with much air round them.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Starwell() =>
    [
        new("step.water", 4, StepWater, Stray: 1.2, Most: 3, What: "a step in water a hand deep: a soft plip"),
        new("whale.sings", 2, WhaleSings, Stray: 0.3, Most: 1, What: "the whale far down: two long calls, one sliding up, one down"),
        new("whale.leaps", 1, WhaleLeaps, Most: 1, What: "a whale coming up out of the water: a rush, and drops"),
        new("whale.falls", 1, WhaleFalls, Most: 1, What: "a whale falling back: a deep blow, and water coming down for a long time"),
        new("star.wakes", 3, StarWakes, Stray: 0.2, Most: 3, What: "a star waking: three high bells, slowly"),
        new("stars.gather", 1, StarsGather, Most: 1, What: "the five drawing together: bells climbing"),
        new("stars.knit", 1, StarsKnit, Most: 1, What: "the five are one: a wide soft chord, and a small call"),
        new("gift.comes", 1, GiftComes, Most: 1, What: "a light coming down: bells going down, far apart"),
        new("gift.lands", 1, GiftLands, Most: 1, What: "a light lying down on the water: a chord and a plip"),
    ];

    // A bell with nothing hard in it.
    static void Glass(Tape t, double at, double hz, double rings, double gain, Mulberry32 h) =>
        Knock(t, at, hz * h.Between(0.998, 1.002), rings, gain, (1, 1, 1), (2.01, 0.22, 0.6), (3.02, 0.06, 0.4));

    // A long tone that slides, as many short ones laid over each other: a voice under water.
    static void Call(Tape t, double at, double length, double from, double to, double gain, Mulberry32 h)
    {
        int n = (int)(length / 0.028);
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)(n - 1), hz = from + (to - from) * u * u * (3 - 2 * u);
            hz *= 1 + 0.012 * Math.Sin(i * 0.55);
            Knock(t, at + u * length, hz * h.Between(0.997, 1.003), 0.09, gain * Math.Pow(Math.Sin(Math.PI * (0.03 + 0.94 * u)), 0.8), (1, 1, 1), (2, 0.35, 0.7), (3, 0.10, 0.5));
        }
    }

    static Tape StepWater(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Burst(t, 0, 0.05, 500, 2600, 0.35, h);
        for (int i = 0; i < 5; i++) Knock(t, 0.008 * i, (420 + 60 * i) * h.Between(0.9, 1.15), 0.02, 0.5 - 0.06 * i, (1, 1, 1));
        return t.Peak(-22);
    }

    static Tape WhaleSings(Mulberry32 h)
    {
        var t = new Tape(5.2);
        Call(t, 0, 2.1, 118, 236, 0.7, h);
        Call(t, 2.3, 2.3, 262, 104, 0.6, h);
        return t.Peak(-13);
    }

    static Tape WhaleLeaps(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Swish(t, 0, 0.9, 260, 2200, 0.8, h);
        Knock(t, 0, 62, 0.25, 0.7);
        Grains(t, 0.2, 1.8, 90, 900, 5200, 0.22, h);
        Call(t, 0.3, 1.5, 180, 330, 0.35, h);
        return t.Peak(-12);
    }

    static Tape WhaleFalls(Mulberry32 h)
    {
        var t = new Tape(3.6);
        Knock(t, 0, 44, 0.5, 1);
        Knock(t, 0.01, 71, 0.3, 0.7);
        Burst(t, 0, 0.5, 140, 2400, 0.9, h);
        Burst(t, 0.25, 1.4, 300, 3400, 0.35, h);
        Grains(t, 0.4, 2.8, 170, 800, 5200, 0.20, h);
        return t.Peak(-9);
    }

    static Tape StarWakes(Mulberry32 h)
    {
        var t = new Tape(2.6);
        Glass(t, 0, 987.8, 0.9, 0.6, h);
        Glass(t, 0.22, 1318.5, 1.0, 0.5, h);
        Glass(t, 0.50, 1975.5, 1.2, 0.35, h);
        return t.Peak(-15);
    }

    static Tape StarsGather(Mulberry32 h)
    {
        var t = new Tape(4);
        double[] up = [659.3, 740, 987.8, 1318.5, 1480, 1975.5];
        for (int i = 0; i < up.Length; i++) Glass(t, i * 0.34, up[i], 1.0, 0.5 - 0.04 * i, h);
        return t.Peak(-15);
    }

    static Tape StarsKnit(Mulberry32 h)
    {
        var t = new Tape(4.5);
        foreach (double hz in new[] { 164.8, 246.9, 329.6, 493.9, 740.0, 987.8 }) Glass(t, 0.02 * h.Between(0.0, 1.0), hz, 1.8, 0.4, h);
        Call(t, 0.9, 0.9, 420, 640, 0.25, h);
        Call(t, 2.0, 0.8, 640, 470, 0.20, h);
        return t.Peak(-13);
    }

    static Tape GiftComes(Mulberry32 h)
    {
        var t = new Tape(3.4);
        double[] down = [1975.5, 1480, 1318.5, 987.8, 740];
        for (int i = 0; i < down.Length; i++) Glass(t, i * 0.42, down[i], 1.0, 0.45, h);
        return t.Peak(-16);
    }

    static Tape GiftLands(Mulberry32 h)
    {
        var t = new Tape(3.4);
        foreach (double hz in new[] { 329.6, 493.9, 659.3, 987.8 }) Glass(t, 0.03 * h.Between(0.0, 1.0), hz, 1.6, 0.4, h);
        for (int i = 0; i < 5; i++) Knock(t, 0.01 * i, 380 + 70 * i, 0.03, 0.4 - 0.06 * i, (1, 1, 1));
        return t.Peak(-13);
    }
}
