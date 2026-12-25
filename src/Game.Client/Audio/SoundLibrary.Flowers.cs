// The sounds of the green book's flowers (SoundLibrary.cs is the hub; decision 0158): bells that look up when nobody walks, a flower that opens in the dark, a coal that catches, a queen who gives nothing away, a crab on sand, four lilies with a voice each, and a heart in the rock. Quiet ones all but the queen's:
// each is what the player waits for, and tells them that they have done right.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Flowery() =>
    [
        new(Cues.ShybellShuts, 3, ShybellShuts, Stray: 0.6, Most: 1, What: "a small flower shuts: a rustle, and two soft ticks"),
        new(Cues.ShybellRings, 2, ShybellRings, Stray: 0.2, Most: 1, What: "its bells look up again: three of them ring, hardly to be heard"),
        new(Cues.NightlampShuts, 3, NightlampShuts, Stray: 0.4, Most: 1, What: "a flower that shuts for a flame: a breath drawn in"),
        new(Cues.NightlampOpens, 1, NightlampOpens, Stray: 0, Most: 1, What: "it opens in the dark: two notes that swell"),
        new(Cues.EmberCatches, 2, EmberCatches, Stray: 0.3, Most: 1, What: "a coal with a root catches fire"),
        new(Cues.EmberComes, 3, EmberComes, Stray: 0.6, Most: 2, What: "something that likes it warm bursts out of the ground"),
        new(Cues.EmberFlowers, 1, EmberFlowers, Stray: 0, Most: 1, What: "it is in full flower: a warm chord in the crackling"),
        new(Cues.PetalFalls, 1, PetalFalls, Stray: 0, Most: 1, What: "a petal older than the tavern comes down"),
        new(Cues.QueenSheds, 3, QueenSheds, Stray: 0.5, Most: 2, What: "a queen of slimes sheds a small one"),
        new(Cues.CrabRuns, 3, CrabRuns, Stray: 0.6, Most: 2, What: "six legs on sand, in a hurry"),
        new(Cues.CrabDigs, 3, CrabDigs, Stray: 0.6, Most: 2, What: "somebody goes under the sand, or comes up out of it"),
        .. Cues.Lilies.Select(static (cue, k) => new SoundDef(cue, 1, h => Lily(k, h), Stray: 0, Most: 3, What: "an echo lily sings: " + ((string[])["low", "in the middle", "higher", "high"])[k])),
        new(Cues.LiliesRight, 1, LiliesRight, Stray: 0, Most: 1, What: "the song was sung back right"),
        new(Cues.LiliesWrong, 1, LiliesWrong, Stray: 0, Most: 1, What: "it was not: they hang their heads"),
        new(Cues.LiliesChorus, 1, LiliesChorus, Stray: 0, Most: 1, What: "all four of them at once"),
        new(Cues.HeartBeats, 2, HeartBeats, Stray: 0.1, Most: 2, What: "a heart in the rock: twice, low"),
        new(Cues.HeartBare, 1, HeartBare, Stray: 0, Most: 1, What: "it is laid open: stones that fall away, and a low bright chord"),
        new(Cues.PagePressed, 2, PagePressed, Stray: 0.3, Most: 1, What: "a heavy book is shut on a flower"),
    ];

    static Tape ShybellShuts(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Grains(t, 0, 0.12, 14, 2400, 7000, 0.4, h);
        Knock(t, 0.02, 1500, 0.008, 0.6, (1, 1, 1), (1.8, 0.4, 0.6));
        Knock(t, 0.09, 1180, 0.010, 0.5, (1, 1, 1), (1.8, 0.4, 0.6));
        return t.Peak(-24);
    }

    static Tape ShybellRings(Mulberry32 h)
    {
        var t = new Tape(1.8);
        for (int k = 0; k < 3; k++) Ting(t, 0.16 * k + h.Between(0.0, 0.02), Hz(((ReadOnlySpan<int>)[93, 97, 100])[k]), 0.5, 0.5 - 0.1 * k);
        return t.Peak(-20);
    }

    static Tape NightlampShuts(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0, 0.36, 2600, 500, 0.7, h);
        Rung(t, 0.02, 69, 0.18, 0.3);
        Rung(t, 0.10, 64, 0.20, 0.3);
        return t.Peak(-22);
    }

    // Two notes that come up out of nothing, one after the other, and a glint over them.
    static Tape NightlampOpens(Mulberry32 h)
    {
        var t = new Tape(3.4);
        Swells(t, 0, 2.6, Hz(62), 0.6);
        Swells(t, 0.5, 2.6, Hz(69), 0.5);
        Swells(t, 1.0, 2.2, Hz(74), 0.35);
        for (int k = 0; k < 4; k++) Ting(t, 1.1 + 0.19 * k, Hz(((ReadOnlySpan<int>)[86, 90, 93, 98])[k]), 0.7, 0.13);
        return t.Peak(-17);
    }

    // A note that grows and goes, with a little of the octave in it.
    static void Swells(Tape t, double at, double length, double hz, double gain)
    {
        int from = Tape.At(at), many = Tape.At(length);
        for (int i = 0; i < many; i++)
        {
            double u = i / (double)many, s = i / (double)Tape.Rate, loud = Math.Pow(Math.Sin(Math.PI * Math.Pow(u, 0.7)), 2), wave = 1 + 0.004 * Math.Sin(2 * Math.PI * 4.6 * s);
            t.Add(from + i, gain * loud * (Math.Sin(2 * Math.PI * hz * wave * s) + 0.24 * Math.Sin(4 * Math.PI * hz * wave * s) + 0.07 * Math.Sin(6 * Math.PI * hz * s)));
        }
    }

    static Tape EmberCatches(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Swish(t, 0, 0.55, 200, 1500, 1, h);
        Burst(t, 0.02, 0.3, 80, 420, 0.8, h);
        Grains(t, 0.1, 1.1, 34, 1200, 5200, 0.45, h);
        return t.Peak(-13);
    }

    static Tape EmberComes(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Burst(t, 0, 0.16, 90, 700, 1, h);
        Bloop(t, 0.03, 330, 0.7, 1.8);
        Grains(t, 0.04, 0.5, 22, 900, 4200, 0.35, h);
        return t.Peak(-14);
    }

    static Tape EmberFlowers(Mulberry32 h)
    {
        var t = new Tape(2.8);
        foreach ((double at, int key) in (ReadOnlySpan<(double, int)>)[(0, 50), (0.05, 57), (0.12, 62), (0.19, 66), (0.26, 69)]) Rung(t, at, key, 1.2, 0.5);
        Grains(t, 0, 2.2, 52, 1400, 6000, 0.22, h);
        Swish(t, 0, 0.5, 300, 2200, 0.35, h);
        return t.Peak(-14);
    }

    static Tape PetalFalls(Mulberry32 h)
    {
        var t = new Tape(3.0);
        for (int k = 0; k < 7; k++) Rung(t, 0.17 * k, ((ReadOnlySpan<int>)[86, 83, 81, 78, 76, 74, 69])[k], 0.9, 0.42);
        Rung(t, 1.24, 62, 1.5, 0.5);
        for (int k = 0; k < 3; k++) Swish(t, 0.2 + 0.4 * k, 0.4, 900, 2400, 0.10, h);
        return t.Peak(-13);
    }

    static Tape QueenSheds(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Bloop(t, 0, 260, 1, 0.45);
        Burst(t, 0.03, 0.14, 180, 1100, 0.5, h);
        Bloop(t, 0.2, 520, 0.5, 1.7);
        return t.Peak(-13);
    }

    static Tape CrabRuns(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 17; k++) Knock(t, 0.046 * k + h.Between(0.0, 0.010), 1900 * h.Between(0.8, 1.25), 0.004, 0.5 - 0.02 * k, (1, 1, 1), (1.7, 0.4, 0.6));
        Grains(t, 0, 0.8, 40, 1800, 6000, 0.16, h);
        return t.Peak(-19);
    }

    static Tape CrabDigs(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 4; k++) Swish(t, 0.12 * k, 0.16, 900, 3000, 0.7 - 0.1 * k, h);
        Grains(t, 0, 0.6, 70, 2000, 7000, 0.3, h);
        return t.Peak(-19);
    }

    // A voice more than a bell: it swells, holds and falls off, an octave shining over it. The four are of one chord, so that no order of them sounds wrong.
    static readonly int[] lilyKeys = [67, 72, 76, 79];

    static Tape Lily(int which, Mulberry32 h)
    {
        var t = new Tape(1.5);
        Sung(t, 0, 0.95, Hz(lilyKeys[which]), 0.9);
        Ting(t, 0.01, Hz(lilyKeys[which] + 24), 0.35, 0.10 + 0.0 * h.Next());
        return t.Peak(-13);
    }

    static void Sung(Tape t, double at, double length, double hz, double gain)
    {
        int from = Tape.At(at), many = Tape.At(length);
        for (int i = 0; i < many; i++)
        {
            double u = i / (double)many, s = i / (double)Tape.Rate, loud = Math.Min(1, u / 0.07) * Math.Pow(1 - u, 1.1), deep = Math.Min(1, u / 0.3), wave = 2 * Math.PI * hz * s + 0.09 * deep * Math.Sin(2 * Math.PI * 5.4 * s);
            t.Add(from + i, gain * loud * (Math.Sin(wave) + 0.34 * Math.Sin(2 * wave) + 0.15 * Math.Sin(3 * wave) + 0.05 * Math.Sin(4 * wave)));
        }
    }

    static Tape LiliesRight(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Ting(t, 0, Hz(91), 0.5, 0.4);
        Ting(t, 0.11, Hz(96), 0.7, 0.4 + 0.0 * h.Next());
        return t.Peak(-19);
    }

    static Tape LiliesWrong(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Sung(t, 0, 0.5, Hz(63), 0.7);
        Sung(t, 0.16, 0.8, Hz(62) * 0.985, 0.8 + 0.0 * h.Next());
        return t.Peak(-18);
    }

    static Tape LiliesChorus(Mulberry32 h)
    {
        var t = new Tape(4.2);
        for (int k = 0; k < 4; k++) Sung(t, 0.16 * k, 3.4 - 0.16 * k, Hz(lilyKeys[k]), 0.5);
        Sung(t, 0.75, 3.0, Hz(84), 0.3);
        Sung(t, 0, 3.6, Hz(48), 0.4);
        for (int k = 0; k < 6; k++) Ting(t, 0.9 + 0.17 * k, Hz(((ReadOnlySpan<int>)[91, 96, 100, 96, 103, 108])[k]), 0.8, 0.12);
        Grains(t, 0.6, 2.4, 22, 4000, 9000, 0.03, h);
        return t.Peak(-11);
    }

    static Tape HeartBeats(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0, 62, 0.07, 1, (1, 1, 1), (2, 0.5, 0.7), (3.1, 0.24, 0.5));
        Knock(t, 0.21, 54, 0.09, 0.72, (1, 1, 1), (2, 0.5, 0.7), (3.1, 0.2, 0.5));
        Burst(t, 0, 0.05, 60, 200, 0.2, h);
        return t.Peak(-11);
    }

    static Tape HeartBare(Mulberry32 h)
    {
        var t = new Tape(3.4);
        for (int k = 0; k < 6; k++) Knock(t, 0.05 * k + h.Between(0.0, 0.03), h.Between(260.0, 620.0), 0.02, 0.5, (1, 1, 1), (1.6, 0.6, 0.7), (2.7, 0.3, 0.5));
        foreach ((double at, int key) in (ReadOnlySpan<(double, int)>)[(0.25, 45), (0.33, 52), (0.41, 57), (0.49, 61), (0.57, 64), (0.65, 69)]) Rung(t, at, key, 1.5, 0.5);
        Knock(t, 0.25, 58, 0.12, 0.8);
        return t.Peak(-12);
    }

    static Tape PagePressed(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0, 0.16, 900, 3200, 0.5, h);
        Knock(t, 0.17, 150, 0.05, 1, (1, 1, 1), (1.9, 0.5, 0.6), (3.2, 0.3, 0.4));
        Burst(t, 0.17, 0.08, 200, 1600, 0.5, h);
        return t.Peak(-15);
    }
}
