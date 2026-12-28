// How the finds of the shore sound (decision 0168; SoundLibrary.cs is the hub): a chest that has lain in salt water for a hundred years, and what comes out of it; a cask, a net, an old trunk and a boat taken to pieces; sand, paper, a shell and a pearl; the horn, the whistle and the gulls it calls; the harpoon and its line; and a pirate's gun.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Shores() =>
    [
        new(Cues.LidUp, 3, LidUp, Stray: 0.6, Most: 2, What: "the lid of a chest that is opened every day: its latch, and a short hinge"),
        new(Cues.LidDown, 3, LidDown, Stray: 0.6, Most: 2, What: "and shut again: wood on wood, with the air of the chest behind it, and the latch"),
        new(Cues.ChestCreaks, 3, ChestCreaks, Stray: 0.5, Most: 2, What: "a chest's lid on its way up: a lock that gives, and a long old hinge"),
        new(Cues.ChestOpens, 2, ChestOpens, Stray: 0.2, Most: 2, What: "and up: the lid against its stop, and what is in it seen, bright bells going up over a warm one"),
        new(Cues.ChestFound, 2, ChestFound, Stray: 0.2, Most: 1, What: "a spade on wood, and a chest free of the sand"),
        new(Cues.CaskBursts, 3, CaskBursts, Stray: 0.8, Most: 2, What: "a cask broken open: hoops that spring, staves that fall"),
        new(Cues.NetTaken, 3, NetTaken, Stray: 0.8, Most: 2, What: "a heap of old net pulled up, and glass that knocks on glass"),
        new(Cues.TakenApart, 3, TakenApart, Stray: 0.9, Most: 2, What: "old wood pulled to pieces: a crack, a creak, and it all gives"),
        new(Cues.SandDug, 4, SandDug, Stray: 1.0, Most: 3, What: "a spade into sand, and the sand thrown aside"),
        new(Cues.LetterTaken, 2, LetterTaken, Stray: 0.4, Most: 1, What: "a cork drawn out of a bottle, and paper unrolled"),
        new(Cues.ShellTaken, 2, ShellTaken, Stray: 0.5, Most: 1, What: "a great shell taken up: sand running out of it, and the sea in it for a moment"),
        new(Cues.PearlTaken, 2, PearlTaken, Stray: 0.3, Most: 2, What: "a pearl taken out of its clam: a drop of water, and a chord as pale as it is"),
        new(Cues.HornBlown, 2, HornBlown, Stray: 0.15, Most: 1, What: "a great shell blown: one long deep call that opens as it goes on"),
        new(Cues.WhistleBlown, 2, WhistleBlown, Stray: 0.3, Most: 1, What: "a clay whistle: two notes, the second higher, with a warble in it"),
        new(Cues.GullCries, 6, GullCries, Stray: 1.4, Most: 4, What: "a gull: three or four cries, each falling, the first the longest"),
        new(Cues.GullStrikes, 3, GullStrikes, Stray: 1.0, Most: 3, What: "a gull that comes down on somebody: air, a blow, and half a cry"),
        new(Cues.ChartUnrolled, 2, ChartUnrolled, Stray: 0.4, Most: 1, What: "a stiff old chart unrolled and smoothed out"),
        new("harpoon.thrown", 3, HarpoonThrown, Stray: 0.7, Most: 2, What: "a harpoon thrown: iron through the air, and its line running out"),
        new(Cues.HarpoonHome, 3, HarpoonHome, Stray: 0.5, Most: 2, What: "and back in the hand: a slap of wood"),
        new("gun.fires", 4, GunFires, Stray: 0.6, Most: 3, What: "a pirate's gun: the flint, the crack, a round deep boom behind it, and the smoke going off over the water"),
        new(Cues.GunEmpty, 3, GunEmpty, Stray: 0.4, Most: 2, What: "a gun with nothing in it: the flint, and that is all"),
    ];

    static Tape LidUp(Mulberry32 h)
    {
        var t = new Tape(0.34);
        Knock(t, 0, 1180 * h.Between(0.95, 1.05), 0.010, 0.55, (1, 1, 1), (2.7, 0.5, 0.6));
        Creak(t, 0.02, 0.13, 330 * h.Between(0.94, 1.06), 520, 0.34, h);
        Knock(t, 0.15, 210 * h.Between(0.95, 1.05), 0.045, 0.5, Wooden);
        return t.Peak(-17);
    }

    static Tape LidDown(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Creak(t, 0, 0.08, 470 * h.Between(0.94, 1.06), 340, 0.2, h);
        Knock(t, 0.09, 142 * h.Between(0.96, 1.04), 0.075, 0.85, Wooden);
        Burst(t, 0.09, 0.03, 180, 1500, 0.35, h);
        Knock(t, 0.125, 1050 * h.Between(0.95, 1.05), 0.010, 0.4, (1, 1, 1), (2.7, 0.5, 0.6));
        return t.Peak(-15);
    }

    static Tape ChestCreaks(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Knock(t, 0, 940 * h.Between(0.95, 1.05), 0.012, 0.8, (1, 1, 1), (2.7, 0.5, 0.6), (5.1, 0.3, 0.4));
        Burst(t, 0, 0.02, 1500, 7000, 0.35, h);
        Creak(t, 0.05, 0.42, 250 * h.Between(0.92, 1.08), 470, 0.62, h);
        Grains(t, 0.1, 0.4, 12, 1800, 6000, 0.07, h);
        return t.Peak(-15);
    }

    static Tape ChestOpens(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Knock(t, 0, 128, 0.07, 0.8, Wooden);
        Burst(t, 0, 0.03, 250, 2400, 0.4, h);
        Rung(t, 0.03, 50, 1.3, 0.42);
        int[] keys = [69, 74, 78, 81, 86, 90];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.05 + 0.062 * k, keys[k], 0.9 + 0.08 * k, 0.40);
        Ting(t, 0.46, Hz(98), 0.7, 0.22);
        Ting(t, 0.60, Hz(93), 0.6, 0.14);
        // Coin on coin.
        for (int k = 0; k < 9; k++) Ting(t, 0.12 + h.Between(0.0, 0.55), 3300 * h.Between(0.86, 1.3), 0.05, 0.13);
        return t.Peak(-12);
    }

    static Tape ChestFound(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Burst(t, 0, 0.05, 700, 4200, 0.4, h);
        Knock(t, 0.012, 176, 0.085, 1, Wooden);
        Knock(t, 0.20, 168, 0.07, 0.5, Wooden);
        Grains(t, 0.05, 0.5, 30, 1200, 5200, 0.12, h);
        Rung(t, 0.26, 57, 1.1, 0.35);
        Rung(t, 0.34, 66, 1.0, 0.33);
        Rung(t, 0.42, 73, 1.1, 0.33);
        return t.Peak(-12);
    }

    static Tape CaskBursts(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Knock(t, 0, 150 * h.Between(0.92, 1.08), 0.06, 1, Wooden);
        Burst(t, 0, 0.05, 300, 5200, 0.6, h);
        // The hoops spring off it.
        Knock(t, 0.03, 1480 * h.Between(0.95, 1.05), 0.09, 0.22, (1, 1, 1), (2.7, 0.6, 0.7), (4.9, 0.3, 0.5));
        for (int k = 0; k < 6; k++) Knock(t, 0.10 + 0.075 * k * h.Between(0.8, 1.2), h.Between(260.0, 520.0), 0.03, 0.5 - 0.06 * k, Wooden);
        return t.Peak(-12);
    }

    static Tape NetTaken(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Swish(t, 0, 0.35, 500, 2600, 0.35, h);
        Grains(t, 0.02, 0.4, 26, 900, 4200, 0.15, h);
        for (int k = 0; k < 5; k++) Glass(t, 0.10 + 0.09 * k * h.Between(0.8, 1.2), 980 * h.Between(0.85, 1.5), 0.22, 0.34, h);
        return t.Peak(-15);
    }

    static Tape TakenApart(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Burst(t, 0, 0.012, 1400, 7600, 0.7, h);
        Knock(t, 0, 620 * h.Between(0.9, 1.1), 0.016, 0.8, Wooden);
        Creak(t, 0.03, 0.22, 330 * h.Between(0.9, 1.1), 210, 0.5, h);
        Knock(t, 0.27, 132, 0.07, 0.9, Wooden);
        Burst(t, 0.26, 0.05, 260, 3400, 0.5, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.34 + 0.09 * k * h.Between(0.8, 1.2), h.Between(240.0, 460.0), 0.026, 0.42 - 0.07 * k, Wooden);
        return t.Peak(-13);
    }

    static Tape SandDug(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0, 0.11, 900, 3400 * h.Between(0.9, 1.1), 0.7, h);
        Burst(t, 0.01, 0.07, 500, 2600, 0.4, h);
        Swish(t, 0.16, 0.24, 2800, 900, 0.36, h);
        Grains(t, 0.18, 0.32, 34, 1600, 6200, 0.13, h);
        return t.Peak(-17);
    }

    static Tape LetterTaken(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Creak(t, 0, 0.08, 900, 1300, 0.25, h);
        Knock(t, 0.10, 430, 0.030, 1, (1, 1, 1), (1.5, 0.5, 0.6));
        Swish(t, 0.10, 0.05, 700, 300, 0.4, h);
        Grains(t, 0.26, 0.42, 40, 2600, 8600, 0.24, h);
        Swish(t, 0.26, 0.34, 1800, 4600, 0.16, h);
        return t.Peak(-16);
    }

    static Tape ShellTaken(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Grains(t, 0, 0.3, 26, 1500, 6000, 0.2, h);
        Knock(t, 0.02, 820, 0.03, 0.4, (1, 1, 1), (2.3, 0.4, 0.5));
        Swish(t, 0.18, 0.7, 260, 1100, 0.42, h);
        Swish(t, 0.75, 0.85, 1000, 240, 0.34, h);
        return t.Peak(-17);
    }

    static Tape PearlTaken(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Drop(t, 0, 760, 0.8);
        int[] keys = [74, 81, 85, 88, 93];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.07 + 0.085 * k, keys[k], 1.3, 0.34);
        Ting(t, 0.62, Hz(100), 0.9, 0.16);
        return t.Peak(-14);
    }

    // A great shell, blown: a buzz of the lips that the shell makes round, dark at first, opening as the breath grows, and never quite steady.
    static Tape HornBlown(Mulberry32 h)
    {
        var t = new Tape(2.4);
        const double lasts = 1.75;
        int n = Tape.At(lasts);
        double phase = 0, hz = Hz(50) * h.Between(0.99, 1.01);
        var breath = Biquad.BandPass(720, 0.8);
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)n, sec = i / (double)Tape.Rate, comes = Math.Min(1, sec / 0.16) * Math.Pow(Math.Min(1, (1 - u) / 0.28), 1.3), opens = Math.Clamp(sec / 0.7, 0, 1) * Math.Min(1, (1 - u) / 0.35);
            phase += hz * (0.965 + 0.035 * Math.Min(1, sec / 0.12) + 0.0045 * Math.Sin(2 * Math.PI * 5.1 * sec) * Math.Min(1, sec / 0.5)) / Tape.Rate;
            double v = 0;
            for (int k = 1; k <= 9; k++) v += Math.Sin(2 * Math.PI * k * phase) * Math.Pow(0.42 + 0.34 * opens, k - 1) / (k > 6 ? 1.4 : 1);
            t.Add(i, comes * (0.42 * v + 0.10 * breath.Next(h.Next() * 2 - 1)));
        }
        return t.Peak(-11);
    }

    static Tape WhistleBlown(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Blown(0, 0.22, 1560, 1640, 0);
        Blown(0.27, 0.5, 2080, 2240, 90);
        return t.Peak(-15);

        // Air over the edge of a hole in clay: nearly a pure tone, a little breath in it.
        void Blown(double at, double length, double from, double to, double warbles)
        {
            var air = Biquad.BandPass((from + to) / 2, 1.6);
            int first = Tape.At(at), n = Tape.At(length);
            double phase = 0;
            for (int i = 0; i < n; i++)
            {
                double u = i / (double)n, sec = i / (double)Tape.Rate, swells = Math.Min(1, sec / 0.018) * Math.Min(1, (1 - u) / 0.22);
                phase += (from + (to - from) * Math.Sin(Math.PI * Math.Min(1, u * 1.2) / 2) + warbles * Math.Sin(2 * Math.PI * 17 * sec)) / Tape.Rate;
                t.Add(first + i, swells * (0.7 * Math.Sin(2 * Math.PI * phase) + 0.12 * Math.Sin(4 * Math.PI * phase) + 0.10 * air.Next(h.Next() * 2 - 1)));
            }
        }
    }

    // A gull's voice: it breaks upward and falls, thin and hard, two sets of overtones ringing in its throat.
    static void Mew(Tape t, double at, double length, double hz, double gain, Mulberry32 h)
    {
        var low = Biquad.BandPass(1750 * h.Between(0.94, 1.06), 2.2);
        var high = Biquad.BandPass(3300 * h.Between(0.94, 1.06), 3.0);
        int from = Tape.At(at), n = Tape.At(length);
        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)n, up = Math.Min(1, u / 0.16), f = hz * (0.72 + 0.46 * up - 0.40 * Math.Pow(Math.Max(0, (u - 0.22) / 0.78), 0.8));
            phase += f / Tape.Rate;
            phase -= Math.Floor(phase);
            double saw = 1 - 2 * phase, swells = Math.Min(1, u / 0.07) * Math.Pow(Math.Min(1, (1 - u) / 0.45), 1.1), rough = 0.86 + 0.14 * Math.Sin(2 * Math.PI * 41 * i / Tape.Rate);
            t.Add(from + i, gain * swells * rough * (low.Next(saw) + 0.62 * high.Next(saw) + 0.16 * Math.Sin(2 * Math.PI * phase)));
        }
    }

    static Tape GullCries(Mulberry32 h)
    {
        var t = new Tape(2.1);
        int many = 3 + h.Below(3);
        double at = 0, hz = 900 * h.Between(0.92, 1.1), length = 0.46;
        for (int k = 0; k < many && at + length < 2.0; k++)
        {
            Mew(t, at, length, hz * (k == 0 ? 1 : 1.06 - 0.03 * k), k == 0 ? 0.9 : 0.8 - 0.09 * k, h);
            at += length * h.Between(0.86, 1.0);
            length = Math.Max(0.2, length * h.Between(0.66, 0.84));
        }
        return t.Peak(-18);
    }

    static Tape GullStrikes(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Swish(t, 0, 0.12, 500, 2600, 0.6, h);
        Knock(t, 0.07, 170 * h.Between(0.9, 1.1), 0.04, 0.8, (1, 1, 1), (2.2, 0.4, 0.5));
        Burst(t, 0.07, 0.03, 600, 4200, 0.5, h);
        Mew(t, 0.10, 0.22, 1050 * h.Between(0.95, 1.1), 0.5, h);
        Flaps(t, 0.22, 4, 0.09, 420, 2000, 0.4, h);
        return t.Peak(-15);
    }

    static Tape ChartUnrolled(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Swish(t, 0, 0.42, 900, 3600, 0.4, h);
        Grains(t, 0, 0.5, 70, 1800, 7600, 0.26, h);
        Knock(t, 0.44, 250, 0.03, 0.4, (1, 1, 1), (1.9, 0.4, 0.5));
        Swish(t, 0.52, 0.22, 3200, 1500, 0.22, h);
        return t.Peak(-16);
    }

    static Tape HarpoonThrown(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0, 0.16, 500, 3000 * h.Between(0.9, 1.1), 0.9, h);
        Knock(t, 0.02, 1250, 0.05, 0.12, (1, 1, 1), (2.76, 0.6, 0.6));
        // The line, coil after coil.
        for (int k = 0; k < 16; k++) Burst(t, 0.09 + 0.032 * k * h.Between(0.9, 1.1), 0.014, 900, 3600, 0.24 - 0.011 * k, h);
        return t.Peak(-16);
    }

    static Tape HarpoonHome(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 330 * h.Between(0.94, 1.06), 0.03, 1, Wooden);
        Burst(t, 0, 0.02, 700, 4600, 0.4, h);
        Knock(t, 0.03, 1450, 0.05, 0.12, (1, 1, 1), (2.7, 0.5, 0.6));
        return t.Peak(-17);
    }

    // Black powder and a wide mouth: the crack is over at once, the boom rolls.
    static Tape GunFires(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Knock(t, 0, 2300, 0.005, 0.35, (1, 1, 1), (1.7, 0.6, 0.7));
        Burst(t, 0.012, 0.035, 500, 11000, 1.0, h);
        Burst(t, 0.014, 0.16, 120, 1500, 0.95, h);
        Slide(t, 0.012, 0.34, 150 * h.Between(0.94, 1.06), 44, 1.0);
        // It comes back off the rocks, and off again, and out over the water.
        Swish(t, 0.13, 0.5, 900, 260, 0.34, h);
        Swish(t, 0.36, 0.8, 620, 170, 0.20, h);
        Grains(t, 0.05, 0.4, 20, 700, 3600, 0.10, h);
        return t.Peak(-9);
    }

    static Tape GunEmpty(Mulberry32 h)
    {
        var t = new Tape(0.16);
        Knock(t, 0, 1900 * h.Between(0.96, 1.04), 0.008, 0.9, (1, 1, 1), (2.6, 0.5, 0.6));
        Burst(t, 0, 0.004, 3000, 9500, 0.4, h);
        Knock(t, 0.028, 880, 0.010, 0.5, Wooden);
        return t.Peak(-20);
    }
}
