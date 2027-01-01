// What the far lands and the isles sound like (milestone 30; SoundLibrary.cs is the hub): steps in snow, on ice, in mud, in cinder and on what is soft with threads; and what each gives of itself, heard as Ambience.cs says: wind over snow and a pond that sings, frogs, the hum under the mushrooms, lava, the insects
// and the birds of the palm isle, and wind through a city with nobody in it. All of it a first try, for the owner to judge by ear.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheFarLands() =>
    [
        new("step.snow", 5, StepSnow, Stray: 1, Most: 3, What: "a step in snow: it gives, and crunches as it gives"),
        new("step.ice", 4, StepIce, Stray: 1, Most: 3, What: "a step on ice: hard, and a little of it rings"),
        new("step.mud", 4, StepMud, Stray: 1.2, Most: 3, What: "a step in wet peat: in, and out again against its will"),
        new("step.cinder", 4, StepCinder, Stray: 1, Most: 3, What: "a step in cinder: light and sharp, like broken glass a long way down"),
        new("step.soft", 4, StepSoft, Stray: 1, Most: 3, What: "a step on ground that is all threads: hardly one at all"),
        new("dig.snow", 4, DigSnow, Stray: 1, Most: 3, What: "a pick in snow and frozen rock"),
        new("wind.snow", 4, WindSnow, Stray: 0.6, Most: 2, What: "wind over a wide white land: higher than over grass, and something in it that is nearly a note (heard of itself)"),
        new("ice.sings", 4, IceSings, Stray: 1.5, Most: 1, What: "a frozen pond moves in its sleep: one falling note, and a knock from the other shore (heard of itself)"),
        new("frogs.marsh", 5, FrogsMarsh, Stray: 1.5, Most: 2, What: "frogs, somewhere: one asks, one answers (heard of itself)"),
        new("reeds.hush", 4, ReedsHush, Stray: 1, Most: 1, What: "wind goes along the reeds (heard of itself)"),
        new("threads.hum", 4, ThreadsHum, Stray: 0.3, Most: 2, What: "what grows under the mushrooms hums, and it is always the same chord (heard of itself)"),
        new("lava.blobs", 5, LavaBlobs, Stray: 1.5, Most: 1, What: "lava: a slow bubble comes up, and is gone (heard of itself)"),
        new("fire.far", 3, FireFar, Stray: 0.5, Most: 2, What: "the whole isle, a long way down (heard of itself)"),
        new("insects.sing", 4, InsectsSing, Stray: 0.7, Most: 2, What: "ten thousand small things in the leaves (heard of itself)"),
        new("bird.palms", 5, BirdPalms, Stray: 1.5, Most: 1, What: "a bird one does not see: it has an opinion (heard of itself)"),
        new("wind.ruins", 3, WindRuins, Stray: 0.5, Most: 2, What: "wind in streets nobody lives in, and over the mouth of something hollow (heard of itself)"),
    ];

    static Tape StepSnow(Mulberry32 h)
    {
        var t = new Tape(0.26);
        Knock(t, 0, 78 * h.Between(0.9, 1.1), 0.014, 0.5, (1, 1, 1), (1.8, 0.3, 0.5));
        for (int k = 0; k < 9; k++) Burst(t, 0.004 + 0.011 * k + h.Between(0.0, 0.006), 0.014, 480 + 60 * k, 3600, 0.55 * (1 - 0.07 * k), h);
        Grains(t, 0.0, 0.14, 20, 1400, 5200, 0.16, h);
        return t.Peak(-16.5);
    }

    static Tape StepIce(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Knock(t, 0, 330 * h.Between(0.92, 1.08), 0.010, 1, (1, 1, 1), (2.6, 0.45, 0.6));
        Burst(t, 0, 0.008, 2200, 9000, 0.5, h);
        Ting(t, 0.004, 2300 * h.Between(0.9, 1.2), 0.05, 0.14);
        Grains(t, 0.01, 0.05, 4, 3200, 9000, 0.10, h);
        return t.Peak(-17);
    }

    static Tape StepMud(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Knock(t, 0, 98 * h.Between(0.9, 1.1), 0.02, 0.8, (1, 1, 1), (1.6, 0.4, 0.6));
        Swish(t, 0.005, 0.12, 1100, 320, 0.45, h);
        for (int k = 0; k < 3; k++) Knock(t, 0.10 + 0.022 * k, (210 + 80 * k) * h.Between(0.9, 1.15), 0.014, 0.34 - 0.07 * k);
        Burst(t, 0.11, 0.035, 500, 2400, 0.25, h);
        return t.Peak(-17);
    }

    static Tape StepCinder(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 120 * h.Between(0.9, 1.1), 0.010, 0.6, (1, 1, 1), (2.3, 0.35, 0.5));
        Burst(t, 0, 0.03, 1400, 8000, 0.45, h);
        Grains(t, 0.003, 0.11, 16, 2400, 8800, 0.26, h);
        return t.Peak(-16.5);
    }

    static Tape StepSoft(Mulberry32 h)
    {
        var t = new Tape(0.2);
        Knock(t, 0, 72 * h.Between(0.9, 1.1), 0.018, 1, (1, 1, 1), (1.5, 0.35, 0.6));
        Burst(t, 0.004, 0.07, 220, 1300, 0.35, h);
        return t.Peak(-17);
    }

    static Tape DigSnow(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 210 * h.Between(0.93, 1.07), 0.016, 0.9, (1, 1, 1), (2.7, 0.4, 0.5));
        Burst(t, 0, 0.05, 700, 5200, 0.7, h);
        Grains(t, 0.02, 0.2, 18, 1500, 6000, 0.22, h);
        return t.Peak(-13.5);
    }

    static Tape WindSnow(Mulberry32 h)
    {
        var t = new Tape(6.0);
        Air(t, 0, 6.0, 420 * h.Between(0.9, 1.1), 1150 * h.Between(0.9, 1.1), 1, h);
        Air(t, 0.6, 4.7, 1500, 2600, 0.20, h);
        // What is nearly a note: it comes up with the gust, and goes with it.
        double hz = h.Between(560.0, 700.0), phase = 0, slow = h.Between(0.11, 0.17);
        int many = Tape.At(5.3);
        for (int i = 0; i < many; i++)
        {
            double u = (double)i / many, s = (double)i / Tape.Rate, loud = Math.Sin(Math.PI * u);
            phase += hz * (1 + 0.06 * Math.Sin(2 * Math.PI * slow * s) + 0.004 * Math.Sin(2 * Math.PI * 5.1 * s)) / Tape.Rate;
            t.Add(Tape.At(0.4) + i, 0.035 * loud * loud * loud * Math.Sin(2 * Math.PI * phase));
        }
        return t.Peak(-24.4);
    }

    static Tape IceSings(Mulberry32 h)
    {
        var t = new Tape(2.2);
        // (High sound runs ahead of low in a sheet of ice: so a crack far off is heard as a note that falls.)
        double from = h.Between(1500.0, 2300.0), phase = 0;
        int many = Tape.At(0.9);
        for (int i = 0; i < many; i++)
        {
            double s = (double)i / Tape.Rate, hz = 130 + from / (1 + 22 * s);
            phase += hz / Tape.Rate;
            t.Add(Tape.At(0.03) + i, 0.6 * Math.Exp(-3.4 * s) * Math.Min(1, s * 90) * Math.Min(1, (0.9 - s) * 20) * (Math.Sin(2 * Math.PI * phase) + 0.25 * Math.Sin(4 * Math.PI * phase)));
        }
        Knock(t, 0.62, 62 * h.Between(0.9, 1.1), 0.24, 0.35, (1, 1, 1), (1.9, 0.3, 0.6));
        return t.Peak(-24.5);
    }

    static Tape FrogsMarsh(Mulberry32 h)
    {
        var t = new Tape(1.9);
        // One asks; and one that is larger answers.
        int asks = 2 + h.Below(2);
        double high = h.Between(480.0, 620.0), low = h.Between(150.0, 200.0);
        for (int k = 0; k < asks; k++)
            for (int n = 0; n < 5; n++) Knock(t, 0.02 + 0.24 * k + 0.016 * n, high * (1 + 0.03 * n), 0.013, 0.5 * (0.6 + 0.1 * n), (1, 1, 1), (2.0, 0.4, 0.7));
        for (int n = 0; n < 13; n++) Knock(t, 1.05 + 0.030 * n, low * (1 + 0.012 * n), 0.020, 0.9 * Math.Sin(Math.PI * (n + 1) / 14.0), (1, 1, 1), (2.4, 0.5, 0.7), (4.1, 0.2, 0.5));
        return t.Peak(-24.4);
    }

    static Tape ReedsHush(Mulberry32 h)
    {
        var t = new Tape(3.0);
        Air(t, 0, 2.85, 900, 2600, 0.5, h);
        Blades(t, 0.15, 2.5, 4200 * h.Between(0.9, 1.1), 0.34, h);
        return t.Peak(-24.6);
    }

    static Tape ThreadsHum(Mulberry32 h)
    {
        var t = new Tape(6.0);
        double root = 110;
        int which = h.Below(3);
        foreach ((double ratio, double gain, double late) in new[] { (1.0, 0.5, 0.0), (1.5, 0.34, 0.5), (which == 0 ? 2.25 : which == 1 ? 2.5 : 2.0, 0.26, 1.0), (3.0, 0.14, 1.5) })
        {
            int many = Tape.At(5.9 - late);
            double beat = h.Between(0.25, 0.6), phase = 0;
            for (int i = 0; i < many; i++)
            {
                double u = (double)i / many, s = (double)i / Tape.Rate, loud = Math.Sin(Math.PI * u);
                phase += root * ratio * (1 + 0.0016 * Math.Sin(2 * Math.PI * beat * s)) / Tape.Rate;
                t.Add(Tape.At(late) + i, gain * loud * loud * (0.8 + 0.2 * Math.Sin(2 * Math.PI * beat * 1.7 * s)) * (Math.Sin(2 * Math.PI * phase) + 0.12 * Math.Sin(4 * Math.PI * phase)));
            }
        }
        for (int k = 0; k < 3; k++) Ting(t, h.Between(0.8, 4.6), root * 8 * (k == 1 ? 1.5 : k == 2 ? 2 : 1), 0.5, 0.05);
        return t.Peak(-24.6);
    }

    static Tape LavaBlobs(Mulberry32 h)
    {
        var t = new Tape(1.5);
        int blobs = 1 + h.Below(3);
        for (int b = 0; b < blobs; b++)
        {
            double at = 0.05 + 0.42 * b + h.Between(0.0, 0.1), hz = h.Between(62.0, 105.0);
            for (int n = 0; n < 7; n++) Knock(t, at + 0.017 * n, hz * (1 + 0.14 * n), 0.03, 0.8 * (0.5 + 0.08 * n), (1, 1, 1));
            Burst(t, at + 0.12, 0.05, 180, 1400, 0.3, h);
            Air(t, at + 0.12, 0.5, 1800, 4200, 0.10, h);
        }
        return t.Peak(-22.5);
    }

    static Tape FireFar(Mulberry32 h)
    {
        var t = new Tape(6.0);
        Air(t, 0, 5.9, 48, 120, 1, h);
        for (int k = 0; k < 3; k++) Knock(t, h.Between(0.8, 4.8), h.Between(34.0, 46.0), 0.5, 0.25, (1, 1, 1), (1.5, 0.3, 0.7));
        return t.Peak(-24);
    }

    static Tape InsectsSing(Mulberry32 h)
    {
        var t = new Tape(5.0);
        for (int voice = 0; voice < 3; voice++)
        {
            double hz = h.Between(4300.0, 6200.0), beats = h.Between(21.0, 33.0), late = 0.5 * voice, gain = 0.20 - 0.05 * voice;
            int many = Tape.At(4.4 - late);
            double phase = 0, swells = h.Between(0.5, 1.1);
            for (int i = 0; i < many; i++)
            {
                double u = (double)i / many, s = (double)i / Tape.Rate, pulse = 0.5 + 0.5 * Math.Sin(2 * Math.PI * beats * s), loud = Math.Sin(Math.PI * u) * (0.6 + 0.4 * Math.Sin(2 * Math.PI * swells * s));
                phase += hz / Tape.Rate;
                t.Add(Tape.At(late) + i, gain * loud * pulse * pulse * Math.Sin(2 * Math.PI * phase));
            }
        }
        return t.Peak(-24.6);
    }

    static Tape BirdPalms(Mulberry32 h)
    {
        var t = new Tape(1.6);
        switch (h.Below(3))
        {
            case 0:
                // Up, up, and a question.
                for (int k = 0; k < 3; k++) Call(t, 0.03 + 0.34 * k, 620 + 90 * k, 1100 + 140 * k, k == 2 ? 0.26 : 0.16, 0.5);
                break;
            case 1:
                // It laughs.
                for (int k = 0; k < 7; k++) Call(t, 0.03 + 0.12 * k, 1500 - 70 * k, 1080 - 60 * k, 0.07, 0.5 - 0.04 * k);
                break;
            default:
                // A scrape, twice.
                for (int k = 0; k < 2; k++)
                    for (int n = 0; n < 12; n++) Knock(t, 0.04 + 0.42 * k + 0.014 * n, (880 + 26 * n) * h.Between(0.98, 1.02), 0.010, 0.5, (1, 1, 1), (2.1, 0.6, 0.8), (3.2, 0.4, 0.6));
                break;
        }
        return t.Peak(-23.5);
    }

    static Tape WindRuins(Mulberry32 h)
    {
        var t = new Tape(6.5);
        Air(t, 0, 6.4, 150, 420, 1, h);
        double hz = h.Between(174.0, 196.0), phase = 0;
        int many = Tape.At(4.4);
        for (int i = 0; i < many; i++)
        {
            double u = (double)i / many, s = (double)i / Tape.Rate, loud = Math.Sin(Math.PI * u);
            phase += hz * (1 + 0.010 * Math.Sin(2 * Math.PI * 0.7 * s)) / Tape.Rate;
            t.Add(Tape.At(1.0) + i, 0.10 * loud * loud * (Math.Sin(2 * Math.PI * phase) + 0.3 * Math.Sin(6 * Math.PI * phase)));
        }
        return t.Peak(-24.4);
    }
}
