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
}
