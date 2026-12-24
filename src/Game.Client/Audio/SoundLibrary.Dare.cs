// The sounds of the Stranger's evening (SoundLibrary.cs is the hub; decision 0149): the candles that turn blue, his wings, his feathers, the ravens he is, how he yields and sits again, and how the house takes it. He is dark cloth, leather and feathers, so all of him is air and dry wood; what is cold in it is a few bells of glass, in the minor of the house's own key. The voices are the tavern's
// (SoundLibrary.Tavern.cs).

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Dares() =>
    [
        new(Cues.CandlesTurn, 1, CandlesTurn, Most: 1, What: "the candles turn blue one after another: a cold breath, and bells of glass going down"),
        new(Cues.CandlesTurnBack, 1, CandlesTurnBack, Most: 1, What: "the candles are themselves again: a warm breath, and the same bells going up"),
        new(Cues.ChairScrapes, 2, ChairScrapes, Stray: 0.5, Most: 1, What: "a chair pushed back from a table, slowly"),
        new(Cues.WingsOpen, 1, WingsOpen, Most: 1, What: "two wings as wide as a room opening at once"),
        new(Cues.WingsSweep, 3, WingsSweep, Stray: 0.8, Most: 2, What: "a wing going through the room at the height of the tables"),
        new(Cues.WingsBeat, 2, WingsBeat, Stray: 0.4, Most: 2, What: "one beat of both wings: a great dull gust"),
        new(Cues.WingsShake, 2, WingsShake, Stray: 0.6, Most: 1, What: "wings shaken out"),
        new(Cues.FeathersFly, 3, FeathersFly, Stray: 0.8, Most: 3, What: "a fan of feathers let go: short hard whirrs"),
        new(Cues.FeatherStands, 4, FeatherStands, Stray: 1.4, Most: 5, What: "a feather standing in a board: a small dry stab"),
        new(Cues.FeathersCalled, 2, FeathersCalled, Stray: 0.5, Most: 2, What: "feathers called home: whirrs that come nearer"),
        new(Cues.RavensBurst, 3, RavensBurst, Stray: 0.7, Most: 2, What: "somebody coming apart into ravens"),
        new(Cues.RavenCaws, 4, RavenCaws, Stray: 1.2, Most: 3, What: "a raven"),
        new(Cues.RavenScatters, 3, RavenScatters, Stray: 1, Most: 3, What: "a raven struck to feathers"),
        new(Cues.RavenFound, 2, RavenFound, Stray: 0.3, Most: 1, What: "the one raven that is him, struck: a cry cut short, and a bell"),
        new(Cues.StrangerDrops, 1, StrangerDrops, Most: 1, What: "he falls to the floor: boards, and the plates on the tables"),
        new(Cues.StrangerYields, 1, StrangerYields, Most: 1, What: "he yields: wings folding, and a low laugh"),
        new(Cues.StrangerSits, 1, StrangerSits, Most: 1, What: "he sits down again: leather, wood, and a breath"),
        new(Cues.MugThrown, 2, MugThrown, Stray: 0.5, Most: 1, What: "a mug flying over the heads of the house"),
        new(Cues.GlassBreaks, 3, GlassBreaks, Stray: 0.8, Most: 2, What: "a glass breaking on boards"),
        new(Cues.TavernScream, 1, TavernScream, Most: 1, What: "the whole house crying out at once: voices, chairs and running feet"),
        new("hurt.stranger", 3, HurtStranger, Stray: 0.8, Most: 2, What: "a blow on the Stranger: leather, and a short rough breath"),
        new("hurt.raven", 3, HurtRaven, Stray: 1, Most: 3, What: "a blow on a raven: feathers, and half a cry"),
    ];

    // A raven's voice: a rough saw that is let through and stopped some seventy times a second, ringing where a beak rings.
    static void Caw(Tape t, double at, double length, double hz, double gain, Mulberry32 h)
    {
        var low = Biquad.BandPass(1050 * h.Between(0.92, 1.08), 2.6);
        var high = Biquad.BandPass(2150 * h.Between(0.92, 1.08), 3.4);
        int from = Tape.At(at), n = Tape.At(length);
        double phase = 0, rolls = h.Between(62, 84), flaw = 0;
        for (int i = 0; i < n; i++)
        {
            double u = (double)i / n, f = hz * (1.12 - 0.34 * u + 0.10 * Math.Sin(Math.PI * u));
            if (i % 60 == 0) flaw = h.Between(-0.05, 0.05);
            phase += f * (1 + flaw) / Tape.Rate;
            phase -= Math.Floor(phase);
            double saw = 1 - 2 * phase, rough = 0.62 + 0.38 * Math.Sin(2 * Math.PI * rolls * i / Tape.Rate), swells = Math.Min(1, u / 0.08) * Math.Min(1, (1 - u) / 0.3);
            t.Add(from + i, gain * swells * rough * (low.Next(saw) + 0.8 * high.Next(saw) + 0.05 * saw));
        }
    }

    // Wings: gusts one after another, each a little shorter.
    static void Flaps(Tape t, double at, int many, double apart, double lowHz, double highHz, double gain, Mulberry32 h)
    {
        for (int k = 0; k < many; k++)
        {
            double when = at + k * apart * h.Between(0.86, 1.14), near = gain * (1 - 0.6 * k / many);
            Swish(t, when, apart * 0.9, lowHz, highHz * h.Between(0.8, 1.2), near, h);
            Burst(t, when + apart * 0.3, 0.03, 300, 1500, 0.3 * near, h);
        }
    }

    static Tape CandlesTurn(Mulberry32 h)
    {
        var t = new Tape(3.0);
        Swish(t, 0, 2.2, 2600, 300, 0.5, h);
        int[] keys = [83, 79, 76, 71, 66];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.08 + 0.34 * k, keys[k], 1.1, 0.42);
        for (int k = 0; k < 9; k++) Burst(t, 0.1 + 0.22 * k * h.Between(0.9, 1.1), 0.05, 1200, 5200, 0.12, h);
        return t.Peak(-15);
    }

    static Tape CandlesTurnBack(Mulberry32 h)
    {
        var t = new Tape(2.0);
        Swish(t, 0, 1.0, 300, 2400, 0.4, h);
        int[] keys = [67, 71, 74, 79];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.05 + 0.11 * k, keys[k], 0.8, 0.4);
        return t.Peak(-17);
    }

    static Tape ChairScrapes(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Groan(t, 0, 0.62, 74 * h.Between(0.92, 1.08), 128, 0.55, h);
        Creak(t, 0.05, 0.5, 260, 420 * h.Between(0.9, 1.1), 0.5, h);
        Burst(t, 0, 0.55, 250, 1700, 0.25, h);
        Knock(t, 0.66, 150, 0.04, 0.8, Wooden);
        return t.Peak(-13);
    }

    static Tape WingsOpen(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Knock(t, 0, 48, 0.24, 1);
        Swish(t, 0, 0.42, 160, 2400, 1, h);
        Burst(t, 0, 0.22, 90, 1500, 0.9, h);
        Flaps(t, 0.24, 5, 0.17, 260, 1700, 0.5, h);
        Rung(t, 0.02, 52, 1.6, 0.36);
        Rung(t, 0.02, 59, 1.4, 0.28);
        Rung(t, 0.02, 63, 1.2, 0.2);
        Caw(t, 0.16, 0.5, 300, 0.7, h);
        return t.Peak(-6);
    }

    static Tape WingsSweep(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0, 0.16, 300, 3000 * h.Between(0.9, 1.1), 0.9, h);
        Swish(t, 0.12, 0.34, 2600, 240, 0.7, h);
        Burst(t, 0.06, 0.1, 140, 900, 0.5, h);
        return t.Peak(-10);
    }

    static Tape WingsBeat(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 54 * h.Between(0.96, 1.04), 0.16, 0.9);
        Swish(t, 0, 0.12, 200, 1500, 0.9, h);
        Swish(t, 0.08, 0.7, 1600, 130, 0.8, h);
        Burst(t, 0, 0.16, 80, 900, 0.8, h);
        return t.Peak(-8);
    }

    static Tape WingsShake(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Flaps(t, 0, 5, 0.12, 400, 2300, 0.8, h);
        Grains(t, 0, 0.7, 26, 1200, 5200, 0.14, h);
        return t.Peak(-14);
    }

    // A feather in flight: a whirr.
    static void Whirr(Tape t, double at, double length, double fromHz, double toHz, double gain, Mulberry32 h)
    {
        int beats = Math.Max(2, (int)(length / 0.019));
        for (int k = 0; k < beats; k++)
        {
            double u = (double)k / beats;
            Burst(t, at + k * 0.019, 0.011, 0.7 * (fromHz + (toHz - fromHz) * u), 1.4 * (fromHz + (toHz - fromHz) * u), gain * Math.Sin(Math.PI * (0.12 + 0.8 * u)), h);
        }
    }

    static Tape FeathersFly(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0, 0.12, 500, 3600, 0.7, h);
        for (int k = 0; k < 5; k++) Whirr(t, 0.03 + 0.022 * k, 0.26 * h.Between(0.8, 1.2), 2600 * h.Between(0.85, 1.2), 1500, 0.5, h);
        return t.Peak(-12);
    }

    static Tape FeatherStands(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Knock(t, 0, 410 * h.Between(0.92, 1.08), 0.02, 1, Wooden);
        Burst(t, 0, 0.006, 1800, 8000, 0.7, h);
        // It trembles where it stands.
        for (int k = 0; k < 6; k++) Knock(t, 0.03 + 0.021 * k, 900, 0.008, 0.22 * (1 - k / 6.5), (1, 1, 1), (2.4, 0.4, 0.5));
        return t.Peak(-15);
    }

    static Tape FeathersCalled(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Swish(t, 0, 0.7, 420, 3400, 0.5, h);
        for (int k = 0; k < 6; k++) Whirr(t, 0.06 * k, 0.46, 1300, 2900 * h.Between(0.85, 1.15), 0.4, h);
        Rung(t, 0, 76, 0.7, 0.22);
        return t.Peak(-13);
    }

    static Tape RavensBurst(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Swish(t, 0, 0.16, 260, 2800, 0.9, h);
        Burst(t, 0, 0.08, 180, 2000, 0.6, h);
        for (int k = 0; k < 9; k++) Flaps(t, 0.05 + 0.03 * k, 3, 0.09 * h.Between(0.8, 1.2), 500, 2600 * h.Between(0.8, 1.2), 0.34, h);
        Caw(t, 0.08, 0.24, 380 * h.Between(0.9, 1.1), 0.5, h);
        Caw(t, 0.24, 0.2, 440 * h.Between(0.9, 1.1), 0.34, h);
        return t.Peak(-10);
    }

    static Tape RavenCaws(Mulberry32 h)
    {
        var t = new Tape(0.8);
        double hz = 390 * h.Between(0.88, 1.12);
        Caw(t, 0, h.Between(0.2, 0.3), hz, 1, h);
        if (h.Below(2) == 0) Caw(t, 0.34, h.Between(0.16, 0.24), hz * 0.96, 0.8, h);
        return t.Peak(-16);
    }

    static Tape RavenScatters(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Burst(t, 0, 0.03, 400, 3200, 0.8, h);
        Knock(t, 0, 260 * h.Between(0.9, 1.1), 0.02, 0.6);
        Flaps(t, 0.02, 4, 0.08, 700, 3000, 0.5, h);
        Grains(t, 0.04, 0.5, 22, 1600, 6000, 0.14, h);
        return t.Peak(-13);
    }

    static Tape RavenFound(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Caw(t, 0, 0.13, 520, 1, h);
        Knock(t, 0.02, 120, 0.05, 0.9, Wooden);
        Burst(t, 0.02, 0.05, 300, 3600, 0.7, h);
        Rung(t, 0.05, 76, 1.2, 0.6);
        Rung(t, 0.12, 83, 1.2, 0.5);
        Flaps(t, 0.1, 4, 0.1, 600, 2600, 0.4, h);
        return t.Peak(-8);
    }

    static Tape StrangerDrops(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Knock(t, 0, 62, 0.16, 1, Wooden);
        Burst(t, 0, 0.12, 100, 1600, 0.8, h);
        Knock(t, 0.13, 92, 0.08, 0.6, Wooden);
        // Plates and mugs jump on the tables.
        for (int k = 0; k < 9; k++) Knock(t, 0.05 + 0.05 * k * h.Between(0.7, 1.3), 1900 * h.Between(0.7, 1.5), 0.03, 0.2 - 0.016 * k, (1, 1, 1), (2.7, 0.5, 0.6), (4.9, 0.25, 0.4));
        Flaps(t, 0.2, 3, 0.16, 300, 1500, 0.4, h);
        return t.Peak(-7);
    }

    static Tape StrangerYields(Mulberry32 h)
    {
        var t = new Tape(3.2);
        Flaps(t, 0, 4, 0.2, 1800, 300, 0.6, h);
        // A low laugh, nearly without voice.
        for (int k = 0; k < 5; k++) Voiced(t, 0.95 + 0.21 * k, 0.15, 96 * (1.04 - 0.03 * k), -0.1, vowels[4], 0.8 - 0.1 * k);
        int[] keys = [52, 59, 64, 67, 71, 76];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.5 + 0.12 * k, keys[k], 1.4, 0.34);
        return t.Peak(-10);
    }

    static Tape StrangerSits(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Swish(t, 0, 0.3, 900, 300, 0.35, h);
        Creak(t, 0.16, 0.3, 380, 260, 0.4, h);
        Knock(t, 0.3, 118, 0.05, 0.8, Wooden);
        Voiced(t, 0.5, 0.42, 92, -0.3, vowels[0], 0.36);
        Swish(t, 0.5, 0.5, 1600, 700, 0.12, h);
        return t.Peak(-17);
    }

    static Tape MugThrown(Mulberry32 h)
    {
        var t = new Tape(1.5);
        Voiced(t, 0, 0.13, 142, 0.24, vowels[0], 0.9);
        for (int k = 0; k < 6; k++) Swish(t, 0.14 + 0.085 * k, 0.08, 500, 1500, 0.24 - 0.02 * k, h);
        // It comes down standing, and goes round once on its foot.
        Knock(t, 0.72, 240, 0.04, 1, Wooden);
        Burst(t, 0.72, 0.05, 900, 4200, 0.3, h);
        for (int k = 0; k < 8; k++) Knock(t, 0.8 + 0.055 * k * (1 - 0.03 * k), 320, 0.012, 0.32 * (1 - k / 9.0), Wooden);
        return t.Peak(-12);
    }

    static Tape GlassBreaks(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Burst(t, 0, 0.012, 3000, 12000, 1, h);
        Knock(t, 0, 2300 * h.Between(0.92, 1.08), 0.04, 0.8, (1, 1, 1), (1.53, 0.7, 0.8), (2.41, 0.5, 0.6), (3.7, 0.3, 0.4));
        for (int k = 0; k < 10; k++) Knock(t, 0.04 + 0.045 * k * h.Between(0.6, 1.4), 3100 * h.Between(0.7, 1.6), 0.03, 0.42 - 0.036 * k, (1, 1, 1), (1.7, 0.6, 0.7), (2.9, 0.3, 0.5));
        return t.Peak(-13);
    }

    static Tape TavernScream(Mulberry32 h)
    {
        var t = new Tape(2.8);
        // Fourteen throats, high and low, none at the same moment; and the feet and chairs of all who run.
        for (int k = 0; k < 14; k++)
        {
            double at = h.Between(0, 0.36), hz = (k % 3 == 0 ? 150 : k % 3 == 1 ? 300 : 430) * h.Between(0.85, 1.2);
            Voiced(t, at, h.Between(0.3, 0.8), hz, h.Between(-0.3, 0.12), vowels[k % 2 == 0 ? 0 : 5], h.Between(0.3, 0.6));
        }
        for (int k = 0; k < 26; k++) Knock(t, 0.3 + 0.085 * k * h.Between(0.8, 1.2), 110 * h.Between(0.8, 1.4), 0.03, h.Between(0.12, 0.34) * (1 - k / 34.0), Wooden);
        Groan(t, 0.2, 0.3, 90, 150, 0.2, h);
        Groan(t, 0.5, 0.26, 80, 130, 0.2, h);
        Burst(t, 0.62, 0.01, 2600, 9000, 0.3, h);
        Knock(t, 0.62, 1500, 0.05, 0.3, (1, 1, 1), (2.7, 0.5, 0.6));
        return t.Peak(-9);
    }

    static Tape HurtStranger(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 128 * h.Between(0.94, 1.06), 0.04, 1);
        Burst(t, 0, 0.04, 250, 2100, 0.7, h);
        Swish(t, 0.01, 0.12, 1800, 500, 0.35, h);
        Voiced(t, 0.03, 0.11, 104 * h.Between(0.94, 1.08), -0.3, vowels[1], 0.7);
        return t.Peak(-11);
    }

    static Tape HurtRaven(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Burst(t, 0, 0.03, 500, 3400, 0.7, h);
        Caw(t, 0.01, 0.1, 470 * h.Between(0.92, 1.1), 0.8, h);
        return t.Peak(-14);
    }
}
