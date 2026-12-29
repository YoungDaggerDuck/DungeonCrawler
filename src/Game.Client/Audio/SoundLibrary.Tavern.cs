// The sounds of the tavern (SoundLibrary.cs is the hub; decision 0143): what somebody's voice is like when one does not make out the words, a syllable to a tape, played higher or lower for whoever speaks; laughter; and the room as a whole, full of people. Nobody says a
// word: a voice is a hum through two openings of a mouth, as each vowel has its own.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    // The vowels: where each rings, low and high.
    static readonly (double Low, double High)[] vowels = [(700, 1150), (520, 880), (480, 1750), (310, 2050), (340, 760), (610, 1500)];

    static IEnumerable<SoundDef> Tavern() =>
    [
        new(Cues.TavernVoice, 8, Syllable, Stray: 0.7, Most: 6, What: "a syllable of somebody's voice, the words not made out"),
        new(Cues.TavernLaugh, 3, Laughs, Stray: 1.2, Most: 2, What: "somebody laughs"),
        new(Cues.TavernMurmur, 4, Murmurs, Stray: 0.3, Most: 3, What: "a room full of people talking"),
        new(Cues.SitsDown, 3, SitsOnWood, Stray: 0.8, Most: 1, What: "somebody sits down on a wooden bench"),
        new(Cues.GetsUp, 2, GetsUpFromWood, Stray: 0.8, Most: 1, What: "and gets up again: the bench creaks"),
        new(Cues.Eats, 3, Bites, Stray: 0.8, Most: 1, What: "a spoon against a bowl, and a bite"),
        new(Cues.CoinsPaid, 3, CoinsOnWood, Stray: 0.6, Most: 2, What: "coins put down on wood"),
        new(Cues.NoteTaken, 3, Paper, Stray: 0.8, Most: 1, What: "a note taken off its pin, and the paper with it"),
        new(Cues.PanRings, 3, PanRing, Stray: 0.5, Most: 2, What: "a frying pan that has met somebody"),
        new(Cues.Glances, 3, Glance, Stray: 0.6, Most: 1, What: "a blow that slides off a plate of bronze"),
        new(Cues.PlaysBox, 1, MusicBox, Stray: 0, Most: 1, What: "a music box, the whole of its one song"),
        new(Cues.DieRolls, 4, DieInABox, Stray: 0.6, Most: 1, What: "a die of bone thrown into a box lined with felt"),
        new(Cues.PegsSet, 4, Pegs, Stray: 1.0, Most: 2, What: "a peg or two set into their holes"),
        new(Cues.MoleEats, 3, Munches, Stray: 0.6, Most: 1, What: "somebody small eats something fast, and swallows it"),
        new(Cues.MoleHums, 2, MoleHum, Stray: 0.4, Most: 1, What: "something as big as an ox hums in its sleep"),
    ];

    // A hum through a mouth: a voice's tones, each the weaker the higher, let through where the vowel rings.
    static void Voiced(Tape t, double at, double length, double hz, double bend, (double Low, double High) vowel, double gain)
    {
        var low = Biquad.BandPass(vowel.Low, 3.2);
        var high = Biquad.BandPass(vowel.High, 4.6);
        int from = Tape.At(at), n = Tape.At(length);
        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            double u = (double)i / n, f = hz * (1 + bend * (u - 0.4));
            phase += f / Tape.Rate;
            phase -= Math.Floor(phase);
            // A soft saw: strong in its first tones.
            double saw = 1 - 2 * phase, soft = saw * (1 - 0.35 * Math.Abs(saw)), swells = Math.Min(1, u / 0.18) * Math.Min(1, (1 - u) / 0.45);
            t.Add(from + i, gain * swells * (low.Next(soft) * 1.0 + high.Next(soft) * 0.55 + soft * 0.10));
        }
    }

    static Tape Syllable(Mulberry32 h)
    {
        var t = new Tape(0.24);
        (double, double) vowel = vowels[h.Below(vowels.Length)];
        double hz = 168 * h.Between(0.92, 1.1), begins = 0;
        switch (h.Below(4))
        {
            case 0: Knock(t, 0, 240, 0.012, 0.25); break; // a lip that opens
            case 1: Burst(t, 0, 0.035, 2600, 6200, 0.10, h); begins = 0.02; break; // a tongue
            case 2: Voiced(t, 0, 0.06, hz * 0.96, 0, (260, 900), 0.6); begins = 0.045; break; // a hum before it
        }
        Voiced(t, begins, h.Between(0.12, 0.18), hz, h.Between(-0.16, 0.2), vowel, 1);
        return t.Peak(-20);
    }

    static Tape Laughs(Mulberry32 h)
    {
        int many = h.Between(3, 5);
        var t = new Tape(0.16 * many + 0.25);
        double hz = 200 * h.Between(0.9, 1.15);
        for (int k = 0; k < many; k++)
        {
            double at = 0.155 * k + h.Between(0.0, 0.015);
            Burst(t, at, 0.04, 1400, 4200, 0.07, h);
            Voiced(t, at + 0.02, 0.115, hz * (1.12 - 0.07 * k), -0.12, vowels[k == 0 ? 5 : 0], 1 - 0.12 * k);
        }
        return t.Peak(-19);
    }

    // Many at once, each a few syllables, some nearer than others; it swells and goes, so that one runs into the next.
    static Tape Murmurs(Mulberry32 h)
    {
        const double whole = 2.4;
        var t = new Tape(whole);
        for (int who = 0; who < 11; who++)
        {
            double hz = h.Between(96.0, 232.0), at = h.Between(0.0, 0.5), near = h.Between(0.35, 1.0);
            while (at < whole - 0.3)
            {
                double length = h.Between(0.09, 0.19), swells = Math.Sin(Math.PI * Math.Clamp((at + length / 2) / whole, 0, 1));
                Voiced(t, at, length, hz * h.Between(0.9, 1.16), h.Between(-0.2, 0.2), vowels[h.Below(vowels.Length)], near * swells);
                at += length + (h.Chance(0.16) ? h.Between(0.25, 0.7) : h.Between(0.01, 0.06));
            }
        }
        return t.Peak(-24);
    }

    static Tape SitsOnWood(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 118 * h.Between(0.94, 1.06), 0.05, 0.9, Wooden);
        Swish(t, 0.02, 0.16, 500, 1300, 0.16, h);
        Groan(t, 0.10, 0.22, 150, 190, 0.18, h);
        return t.Peak(-20);
    }

    static Tape GetsUpFromWood(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Groan(t, 0, 0.24, 180, 140, 0.3, h);
        Swish(t, 0.06, 0.2, 700, 1500, 0.2, h);
        Knock(t, 0.24, 150, 0.03, 0.4, Wooden);
        return t.Peak(-21);
    }

    static Tape Bites(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 1240 * h.Between(0.96, 1.05), 0.05, 0.35, (1, 1, 1), (2.6, 0.35, 0.5));
        for (int k = 0; k < 3; k++) Burst(t, 0.26 + 0.13 * k, 0.07, 500, 1900, 0.30 - 0.06 * k, h);
        return t.Peak(-20);
    }

    static Tape CoinsOnWood(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double at = 0;
        for (int k = 0; k < 4; k++, at += h.Between(0.05, 0.10))
        {
            double hz = h.Between(2300.0, 3300.0);
            Knock(t, at, hz, 0.09, 0.42, (1, 1, 1), (1.52, 0.6, 0.8), (2.31, 0.35, 0.5));
            Knock(t, at, 260, 0.015, 0.35, Wooden);
        }
        return t.Peak(-19);
    }

    // Bone on wood, over and over, each time a little nearer to the last and a little less; under it the felt.
    static Tape DieInABox(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double at = 0.02, gap = h.Between(0.13, 0.16), loud = 0.6;
        for (int k = 0; k < 9 && at < 0.86; k++)
        {
            double hz = h.Between(1250.0, 2100.0);
            Knock(t, at, hz, 0.016, loud, (1, 1, 1), (1.83, 0.55, 0.7), (2.9, 0.3, 0.5));
            Knock(t, at, h.Between(180.0, 240.0), 0.03, loud * 0.7, Wooden);
            Burst(t, at, 0.03, 500, 1500, 0.10 * loud, h);
            at += gap;
            gap *= h.Between(0.72, 0.92);
            loud *= 0.84;
        }
        return t.Peak(-19);
    }

    static Tape Pegs(Mulberry32 h)
    {
        var t = new Tape(0.3);
        double at = 0;
        for (int k = 0; k < 2; k++, at += h.Between(0.05, 0.08)) Knock(t, at, h.Between(1050.0, 1300.0), 0.014, 0.5 - 0.15 * k, Wooden);
        return t.Peak(-24);
    }

    // Three quick bites, a pause in which one can hope, and a swallow that goes down.
    static Tape Munches(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double at = 0.02;
        for (int k = 0; k < 4; k++, at += h.Between(0.105, 0.125))
        {
            Grains(t, at, 0.07, 16, 900, 3600, 0.34, h);
            Knock(t, at, h.Between(300.0, 380.0), 0.03, 0.35, Wooden);
        }
        Voiced(t, at + 0.10, 0.20, h.Between(210.0, 236.0), -0.55, (330, 760), 0.9);
        Knock(t, at + 0.30, 130, 0.05, 0.5, Wooden);
        return t.Peak(-18);
    }

    // A pin that lets go, and a sheet of paper: a few short rustles, each brighter as the sheet bends.
    static Tape Paper(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Knock(t, 0.004, 900, 0.018, 0.35, Wooden);
        double at = 0.03;
        for (int k = 0; k < 5; k++)
        {
            double long_ = h.Between(0.03, 0.06), low = h.Between(2200.0, 3200.0);
            Burst(t, at, long_, low, low + h.Between(2600.0, 4200.0), 0.20 * (1 - 0.12 * k), h);
            at += long_ * h.Between(0.7, 1.1);
        }
        return t.Peak(-20);
    }

    static Tape PanRing(Mulberry32 h)
    {
        var t = new Tape(1.5);
        double hz = 410 * h.Between(0.95, 1.05);
        Knock(t, 0, hz, 0.34, 0.7, (1, 1, 1), (2.74, 0.62, 0.7), (5.38, 0.4, 0.45), (8.9, 0.22, 0.25));
        Knock(t, 0, 130, 0.05, 0.8);
        return t.Peak(-13);
    }

    // Higher and shorter than a pan, and the edge sliding off after it.
    static Tape Glance(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double hz = 880 * h.Between(0.94, 1.06);
        Knock(t, 0, hz, 0.22, 0.5, (1, 1, 1), (2.41, 0.6, 0.6), (4.63, 0.34, 0.4));
        Knock(t, 0, 190, 0.04, 0.6);
        Burst(t, 0.015, 0.11, 2600, 6800, 0.16, h);
        return t.Peak(-14);
    }

    // Three to a bar: combs of steel plucked one after the other, a little uneven, slower towards the end as its spring runs down.
    static Tape MusicBox(Mulberry32 h)
    {
        (int Note, int Long)[] song = [(77, 1), (81, 1), (84, 1), (86, 1), (84, 1), (81, 1), (82, 1), (81, 1), (79, 1), (77, 3), (79, 1), (82, 1), (86, 1), (84, 1), (81, 1), (77, 1), (79, 1), (76, 1), (79, 1), (77, 3)];
        var t = new Tape(9.5);
        double at = 0.12, beat = 0.27;
        for (int k = 0; k < 4; k++) Burst(t, 0.02 * k, 0.012, 2500, 5200, 0.12, h); // the crank
        foreach ((int note, int length) in song)
        {
            double hz = 440 * Math.Pow(2, (note - 69) / 12.0);
            Knock(t, at, hz, 0.42, 0.5, (1, 1, 1), (2.0, 0.28, 0.6), (5.4, 0.12, 0.2));
            if (length == 3 || at < 0.2) Knock(t, at, hz / 2, 0.5, 0.24);
            at += beat * length + h.Between(0.0, 0.012);
            beat *= 1.012;
        }
        return t.Peak(-17);
    }

    // Two low tones that lean on each other, breath behind them: a hum that rises and settles.
    static Tape MoleHum(Mulberry32 h)
    {
        const double whole = 2.1;
        var t = new Tape(whole);
        double hz = 66 * h.Between(0.97, 1.04), phase = 0, other = 0;
        var warm = Biquad.BandPass(230, 1.2);
        for (int i = 0; i < Tape.At(whole); i++)
        {
            double u = (double)i / Tape.At(whole), f = hz * (1 + 0.16 * Math.Sin(Math.PI * u) + 0.012 * Math.Sin(u * 40));
            phase += f / Tape.Rate;
            other += f * 1.5 / Tape.Rate;
            double tone = Math.Sin(2 * Math.PI * phase) + 0.42 * Math.Sin(4 * Math.PI * phase) + 0.24 * Math.Sin(2 * Math.PI * other), swells = Math.Pow(Math.Sin(Math.PI * Math.Min(1, u * 1.02)), 0.8);
            t.Add(i, swells * (tone * 0.5 + warm.Next(tone) * 0.4));
        }
        Swish(t, 0.1, 1.7, 240, 520, 0.10, h);
        return t.Peak(-17);
    }

    // Old wood that gives: a rough low tone that slides.
    static void Groan(Tape t, double at, double length, double from, double to, double gain, Mulberry32 h)
    {
        int n = Tape.At(length);
        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            double u = (double)i / n;
            phase += (from + (to - from) * u) * (1 + 0.05 * Math.Sin(u * 60)) / Tape.Rate;
            double stick = phase - Math.Floor(phase) < 0.16 ? 1 : 0;
            t.Add(Tape.At(at) + i, gain * stick * Math.Sin(Math.PI * u) * h.Between(0.6, 1.0));
        }
    }
}
