// How the sites sound (decision 0213; SoundLibrary.cs is the hub). Crystal is glass and bell in one, in the scale of the caves' song, and never one note alone: what stands round it answers, softer and later.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfSites() =>
    [
        new(Cues.DustFalls, 1, DustFalls, Stray: 0.2, Most: 1, What: "a great glowcap is shaken: a soft thud, and its dust comes down like very small bells"),
        new(Cues.PoppySwells, 3, PoppySwells, Stray: 0.8, Most: 3, What: "a fire poppy swells: a hiss that rises"),
        new(Cues.PoppySpits, 4, PoppySpits, Stray: 0.8, Most: 4, What: "and spits: a small bright burst and sparks"),
        new(Cues.HoneyTaken, 2, HoneyTaken, Stray: 0.4, Most: 1, What: "honey out of a hive: straw, and something that comes away slowly"),
        new(Cues.BeesRise, 1, BeesRise, Stray: 0.2, Most: 1, What: "all the bees of a hive: a hum that comes up from nothing"),
        new(Cues.BeesSting, 3, BeesSting, Stray: 0.8, Most: 2, What: "they sting: a short angry buzz"),
        new(Cues.BeesHit, 2, BeesHit, Stray: 0.6, Most: 2, What: "struck at: the hum breaks"),
        new(Cues.ChestHit, 3, ChestHit, Stray: 0.5, Most: 2, What: "a chest with legs is hit: wood, and coins jumping in it"),
        new("breath.oreback", 3, BreathOreback, Stray: 0.6, Most: 1, What: "one lump of the mother lode, breathing: stone that gives, and settles (heard of itself)"),
        new("hum.hive", 4, HumHive, Stray: 0.3, Most: 2, What: "bees about their hive: a soft hum, swelling and falling away (heard of itself)"),
        new("ring.crystal", 6, RingCrystal, Stray: 0, Most: 1, What: "crystal, by itself in the dark: one glass note a long way off, and its answer (heard of itself)"),
        new("glug.spring", 5, GlugSpring, Stray: 1.2, Most: 2, What: "warm water: bubbles that come up and break (heard of itself)"),
        new("drip.lake", 4, DripLake, Stray: 1.0, Most: 2, What: "a drop falls from the roof into black water, and the whole room says it again (heard of itself)"),
        new("smoulder.poppy", 4, SmoulderPoppy, Stray: 1.0, Most: 1, What: "flowers that burn inside: a crackle now and then (heard of itself)"),
        new(Cues.CrystalLow, 5, h => Crystal(h, 0), Stray: 0, Most: 3, What: "a large crystal rings, and others answer"),
        new(Cues.CrystalMid, 5, h => Crystal(h, 1), Stray: 0, Most: 3, What: "a small one rings"),
        new(Cues.CrystalHigh, 5, h => Crystal(h, 2), Stray: 0, Most: 3, What: "one that has just come up rings"),
    ];

    static readonly int[] crystalKeys = [62, 65, 67, 69, 72, 74, 77, 79, 81, 84, 86, 89, 91, 93, 96, 98];

    static Tape Crystal(Mulberry32 h, int size)
    {
        var t = new Tape(2.2);
        int key = 1 + 4 * size + h.Below(4);
        void Glass(double at, int k, double lasts, double gain)
        {
            double hz = Levels.NoteHz(crystalKeys[Math.Min(k, crystalKeys.Length - 1)]);
            Knock(t, at, hz, lasts, gain, (1, 1, 1), (2.01, 0.28, 0.7), (3.93, 0.22, 0.4), (6.7, 0.10, 0.2));
        }
        Burst(t, 0, 0.012, 3000, 9000, 0.35, h);
        Glass(0.0, key, 0.62 - 0.12 * size, 0.8);
        // The others: one after another, each a step or two on, softer.
        double at = h.Between(0.13, 0.17);
        for (int k = 0; k < 4; k++, at += h.Between(0.11, 0.17)) Glass(at, key + 1 + h.Below(5), 0.42, 0.30 - 0.055 * k);
        return t.Peak(-18);
    }

    static Tape BreathOreback(Mulberry32 h)
    {
        var t = new Tape(2.3);
        Swish(t, 0.0, 1.0, 95, 210, 0.7, h);
        Groan(t, 0.10, 0.8, 58, 74, 0.35, h);
        Swish(t, 1.05, 1.15, 190, 80, 0.55, h);
        Grains(t, 0.95, 0.5, 14, 500, 1700, 0.10, h);
        return t.Peak(-22);
    }

    static Tape HumHive(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Hum(t, 0.0, 1.8, 176 * h.Between(0.95, 1.06), 0.5, h);
        return t.Peak(-24.5);
    }

    static Tape RingCrystal(Mulberry32 h)
    {
        var t = new Tape(2.4);
        int key = 4 + h.Below(8);
        for (int k = 0; k < 3; k++)
        {
            double hz = Levels.NoteHz(crystalKeys[Math.Min(key + k * 2, crystalKeys.Length - 1)]);
            Knock(t, 0.02 + 0.34 * k + h.Between(0.0, 0.08), hz, 0.72 - 0.14 * k, 0.7 - 0.2 * k, (1, 1, 1), (2.01, 0.16, 0.6), (3.93, 0.08, 0.35));
        }
        return t.Peak(-24.5);
    }

    static Tape GlugSpring(Mulberry32 h)
    {
        var t = new Tape(1.3);
        double at = 0.02;
        for (int k = 0; k < 2 + h.Below(4); k++, at += h.Between(0.07, 0.26))
            for (int n = 0; n < 5; n++) Knock(t, at + 0.011 * n, (230 + 60 * k % 3) * h.Between(0.95, 1.05) * (1 + 0.16 * n), 0.020, 0.5 - 0.05 * n);
        Swish(t, 0.0, 0.9, 420, 760, 0.05, h);
        return t.Peak(-24.5);
    }

    // The drop, and then the room: the same thing again, fainter and duller each time.
    static Tape DripLake(Mulberry32 h)
    {
        var t = new Tape(2.4);
        double hz = h.Between(620.0, 980.0);
        for (int k = 0; k < 7; k++)
        {
            double at = 0.02 + 0.235 * k + 0.02 * k * k, soft = Math.Pow(0.56, k), low = Math.Pow(0.93, k);
            for (int n = 0; n < 4; n++) Knock(t, at + 0.009 * n, hz * low * (1 + 0.20 * n), 0.030 + 0.012 * k, soft * (0.7 - 0.1 * n));
            if (k < 3) Ting(t, at + 0.04, hz * 2.1 * low, 0.05, 0.10 * soft);
        }
        return t.Peak(-24);
    }

    static Tape SmoulderPoppy(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Grains(t, 0.0, 0.75, 16, 1500, 6200, 0.4, h);
        return t.Peak(-24.5);
    }

    static Tape DustFalls(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Knock(t, 0.0, 128, 0.09, 0.7);
        Swish(t, 0.03, 1.5, 2600, 900, 0.16, h);
        for (int k = 0; k < 22; k++)
        {
            double u = k / 22.0;
            Knock(t, 0.08 + 1.7 * u * u + h.Between(0.0, 0.05), Levels.NoteHz(crystalKeys[15 - (int)(9 * u) - h.Below(2)]), 0.18, 0.20 * (1 - 0.6 * u), (1, 1, 1), (2.76, 0.2, 0.4));
        }
        return t.Peak(-17);
    }

    static Tape PoppySwells(Mulberry32 h)
    {
        var t = new Tape(0.46);
        Swish(t, 0.0, 0.42, 900 * h.Between(0.95, 1.05), 4200, 0.6, h);
        Grains(t, 0.05, 0.34, 40, 1800, 5200, 0.12, h);
        return t.Peak(-23);
    }

    static Tape PoppySpits(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 210 * h.Between(0.92, 1.08), 0.05, 0.9);
        Burst(t, 0.0, 0.05, 700, 4600, 0.8, h);
        Grains(t, 0.02, 0.4, 70, 1800, 7600, 0.24, h);
        return t.Peak(-15);
    }

    static Tape HoneyTaken(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Grains(t, 0.0, 0.26, 60, 900, 3800, 0.22, h);
        Groan(t, 0.12, 0.34, 150, 92, 0.34, h);
        Knock(t, 0.48, 250, 0.03, 0.4, (1, 1, 1), (1.6, 0.5, 0.6));
        return t.Peak(-19);
    }

    // Many wings: notes close by each other that beat, each wandering a little.
    static void Hum(Tape t, double at, double lasts, double hz, double gain, Mulberry32 h)
    {
        for (int k = 0; k < 7; k++)
        {
            double own = hz * h.Between(0.93, 1.08);
            for (double u = 0; u < lasts; u += 0.055) Knock(t, at + u + h.Between(0.0, 0.02), own * h.Between(0.985, 1.015), 0.045, gain * Math.Sin(Math.PI * Math.Clamp(u / lasts, 0.02, 0.98)) * 0.34, (1, 1, 1), (2, 0.6, 0.9), (3, 0.42, 0.8), (4, 0.22, 0.7));
        }
    }

    static Tape BeesRise(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Hum(t, 0.0, 1.55, 205, 0.7, h);
        return t.Peak(-17);
    }

    static Tape BeesSting(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Hum(t, 0.0, 0.24, 330 * h.Between(0.95, 1.08), 0.8, h);
        return t.Peak(-20);
    }

    static Tape BeesHit(Mulberry32 h)
    {
        var t = new Tape(0.34);
        Burst(t, 0.0, 0.03, 900, 3200, 0.5, h);
        Hum(t, 0.02, 0.26, 260 * h.Between(0.9, 1.05), 0.5, h);
        return t.Peak(-19);
    }

    static Tape ChestHit(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0.0, 175 * h.Between(0.94, 1.06), 0.05, 0.9, Wooden);
        for (int k = 0; k < 5; k++) Knock(t, 0.03 + 0.045 * k + h.Between(0.0, 0.02), h.Between(3000.0, 4600.0), 0.03, 0.26 - 0.04 * k, (1, 1, 1), (1.42, 0.6, 0.7));
        return t.Peak(-16);
    }
}
