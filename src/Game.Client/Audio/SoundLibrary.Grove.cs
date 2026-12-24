// The sounds of the Blushgrove (SoundLibrary.cs is the hub; decision 0137), and of what is given to the player (decision 0138). The bells ring in the tones of its song (Music.Blushgrove.cs), and so do the lanterns as they are lit, the gifts and the fox: whatever happens there is in tune. Under
// it lies what the place is never without: the fall of the brook, the bamboo that knocks, the fire, and crickets of an evening.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    // The tones of its song, as numbers of a keyboard: D, E, F sharp, A and B.
    static double Hz(int key) => 440 * Math.Pow(2, (key - 69) / 12.0);

    // The bells' five, by their place in the ring; the lanterns' six, up the same scale an octave higher.
    static readonly int[] BellKeys = [74, 76, 78, 81, 83], ChimeKeys = [86, 90, 88, 93, 95, 98];

    static IEnumerable<SoundDef> Grove() =>
    [
        new(Cues.GroveThinks, 2, GroveThinks, Stray: 0.2, Most: 1, What: "somebody has a thought: two small high bells"),
        new(Cues.LeavesRustle, 3, LeavesRustle, Stray: 1.2, Most: 2, What: "young leaves picked, or handed over: three soft tears"),
        new(Cues.TeaPours, 1, TeaPours, Most: 1, What: "tea poured into a cup: a thin stream whose tone rises as it fills"),
        new(Cues.CupSet, 2, CupSet, Stray: 0.5, Most: 1, What: "a cup set down on wood"),
        new(Cues.Drinks, 1, Drinks, Most: 1, What: "something warm drunk: two swallows, and three notes up"),
        new(Cues.CrumbsFall, 2, CrumbsFall, Most: 1, What: "crumbs on still water: a dozen tiny drops"),
        new(Cues.KoiLeaps, 1, KoiLeaps, Most: 1, What: "a great fish out of the water, and in again"),
        new(Cues.LightsSet, 1, LightsSet, Most: 1, What: "lights set on the water: soft dips and a falling chime"),
        new(Cues.StepsInWater, 2, StepsInWater, Stray: 0.6, Most: 2, What: "somebody stepping into warm water"),
        new(Cues.HeartFills, 3, HeartFills, Stray: 0.1, Most: 3, What: "a heart that fills: one clear small bell"),
        new(Cues.ChestComes, 1, ChestComes, Most: 1, What: "something heavy coming up out of the ground, with bells"),
        new(Cues.FlameTaken, 2, FlameTaken, Stray: 0.4, Most: 2, What: "a flame taken: a breath of fire"),
        new(Cues.FlameOut, 1, FlameOut, Most: 1, What: "a flame going out: a short breath, falling"),
        new(Cues.CordLights, 1, CordLights, Most: 1, What: "paper lanterns lighting one after the other: six chimes up"),
        new(Cues.AltarLights, 1, AltarLights, Most: 1, What: "a flame in a bronze bowl: fire, and a deep bell"),
        new(Cues.FoxComes, 1, FoxComes, Most: 1, What: "a fox of light coming out of nothing: a breath of high notes"),
        new(Cues.OldCherryWakes, 1, OldCherryWakes, Most: 1, What: "an old tree waking: fourteen bells going up over a long low chord"),
        new(Cues.Cushion, 2, Cushion, Stray: 0.8, Most: 1, What: "somebody sitting down on a cushion"),
        new(Cues.BambooKnocks, 2, BambooKnocks, Stray: 0.1, Most: 1, What: "hollow bamboo knocking on a stone"),
        new(Cues.TuneBreaks, 1, TuneBreaks, Most: 1, What: "the bells falling silent: two notes down, soft"),
        new(Cues.FallRushes, 2, FallRushes, Most: 3, What: "water falling into a pool: a broad soft rush (heard of itself)"),
        new(Cues.FireCrackles, 3, FireCrackles, Stray: 1, Most: 2, What: "a small fire indoors: a low breath and crackles (heard of itself)"),
        new(Cues.CricketsSing, 3, CricketsSing, Stray: 0.7, Most: 3, What: "a cricket in the grass of an evening (heard of itself)"),
        new(Cues.GiftGiven, 1, GiftGiven, Most: 1, What: "something given: five notes up, plucked and rung"),
        new(Cues.PutOn, 2, PutOn, Stray: 0.4, Most: 1, What: "something put on: cloth, and a small bell"),
        new(Cues.HeartGiven, 1, HeartGiven, Most: 1, What: "a heart given for good: it beats twice, and a chord opens"),
        new(Cues.SetWhole, 1, SetWhole, Most: 1, What: "a set made whole: nine bells running up"),
        .. BellKeys.Select((key, k) => new SoundDef(Cues.BellFlowers[k], 1, h => BellFlower(h, key, 1), Most: 1, What: $"the bellflower {k}, rung")),
        .. BellKeys.Select((key, k) => new SoundDef(Cues.WindBells[k], 1, h => BellFlower(h, key, 0.3), Most: 1, What: $"the bellflower {k}, moved by the wind")),
        .. ChimeKeys.Select((key, k) => new SoundDef(Cues.LanternChimes[k], 1, h => LanternChime(h, key), Most: 2, What: "a stone lantern lit: a breath of fire and a chime")),
    ];

    // A bell of glass and bronze: long, with few partials.
    static void Rung(Tape t, double at, int key, double rings, double gain) => Knock(t, at, Hz(key), rings, gain, (1, 1, 1), (2, 0.16, 0.6), (2.76, 0.20, 0.36), (5.4, 0.06, 0.16));

    // A plucked string.
    static void Plucked(Tape t, double at, int key, double gain) => Knock(t, at, Hz(key), 0.5, gain, (1, 1, 1), (2, 0.5, 0.5), (3, 0.26, 0.3), (4, 0.12, 0.2));

    // A drop into water: it glides up as it closes.
    static void Drop(Tape t, double at, double hz, double gain)
    {
        for (int i = 0; i < 9; i++) Knock(t, at + i * 0.007, hz * (1 + 0.13 * i), 0.012, gain * (1 - i / 11.0));
    }

    static Tape GroveThinks(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Rung(t, 0, 79, 0.22, 0.7);
        Rung(t, 0.10, 83, 0.28, 0.8);
        return t.Peak(-22);
    }

    static Tape LeavesRustle(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 3; k++)
        {
            Burst(t, 0.11 * k, 0.05, 1500, 8000, 0.7 - 0.1 * k, h);
            Grains(t, 0.11 * k + 0.01, 0.1, 14, 2500, 8000, 0.25, h);
        }
        return t.Peak(-16);
    }

    static Tape TeaPours(Mulberry32 h)
    {
        var t = new Tape(2.2);
        Swish(t, 0, 1.9, 620, 1250, 0.35, h);
        for (int i = 0; i < 62; i++)
        {
            double u = i / 61.0;
            Knock(t, 0.12 + 1.6 * u + h.Between(0.0, 0.02), (430 + 560 * u) * h.Between(0.86, 1.2), 0.03, 0.34 * Math.Sin(Math.PI * Math.Min(1, 0.08 + u)));
        }
        return t.Peak(-19);
    }

    static Tape CupSet(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0, 210, 0.02, 0.7, Wooden);
        Knock(t, 0.004, 1480 * h.Between(0.98, 1.02), 0.07, 0.5, (1, 1, 1), (2.3, 0.4, 0.5));
        return t.Peak(-18);
    }

    static Tape Drinks(Mulberry32 h)
    {
        var t = new Tape(1.9);
        foreach (double at in (double[])[0, 0.22]) for (int i = 0; i < 6; i++) Knock(t, at + i * 0.012, 190 + 26 * i, 0.02, 0.5);
        for (int k = 0; k < 3; k++) Rung(t, 0.42 + 0.14 * k, ((ReadOnlySpan<int>)[74, 78, 81])[k], 0.4, 0.42);
        return t.Peak(-16);
    }

    static Tape CrumbsFall(Mulberry32 h)
    {
        var t = new Tape(1.0);
        for (int k = 0; k < 12; k++) Drop(t, 0.42 + 0.028 * k + h.Between(0.0, 0.06), 900 + 420 * (k % 3) + h.Between(0.0, 200.0), h.Between(0.25, 0.5));
        return t.Peak(-20);
    }

    static Tape KoiLeaps(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Burst(t, 0, 0.2, 300, 2400, 0.6, h);
        Swish(t, 0, 0.4, 500, 1700, 0.35, h);
        Burst(t, 0.82, 0.35, 220, 2600, 0.9, h);
        Knock(t, 0.82, 120, 0.05, 0.7);
        for (int k = 0; k < 8; k++) Drop(t, 0.95 + 0.06 * k, h.Between(700.0, 1700.0), 0.22);
        return t.Peak(-14);
    }

    static Tape LightsSet(Mulberry32 h)
    {
        var t = new Tape(3.2);
        for (int k = 0; k < 5; k++)
        {
            Drop(t, 0.05 + 0.26 * k, 420 + 60 * k, 0.4);
            Rung(t, 0.12 + 0.26 * k, ((ReadOnlySpan<int>)[93, 90, 86, 83, 81])[k], 0.6, 0.35);
        }
        return t.Peak(-17);
    }

    static Tape StepsInWater(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Burst(t, 0, 0.3, 240, 1900, 0.7, h);
        Swish(t, 0.04, 0.7, 700, 380, 0.4, h);
        Swish(t, 0.15, 1.3, 1800, 3200, 0.08, h);
        for (int k = 0; k < 6; k++) Drop(t, 0.2 + 0.13 * k, h.Between(500.0, 1100.0), 0.2);
        return t.Peak(-15);
    }

    static Tape HeartFills(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Rung(t, 0, 86, 0.35, 0.8);
        Rung(t, 0.05, 90, 0.3, 0.4);
        return t.Peak(-21);
    }

    static Tape ChestComes(Mulberry32 h)
    {
        var t = new Tape(3.4);
        Drag(t, 0, 0.9, 95, 0.7, h);
        Knock(t, 0.9, 70, 0.09, 0.9, (1, 1, 1), (2.4, 0.4, 0.4));
        for (int k = 0; k < 6; k++) Rung(t, 0.25 + 0.12 * k, ((ReadOnlySpan<int>)[69, 74, 78, 81, 86, 90])[k], 0.9, 0.34);
        return t.Peak(-13);
    }

    static Tape FlameTaken(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0, 0.5, 300, 1500, 0.6, h);
        Burst(t, 0.02, 0.16, 500, 5000, 0.35, h);
        Grains(t, 0.06, 0.6, 16, 1500, 6000, 0.3, h);
        return t.Peak(-16);
    }

    static Tape FlameOut(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0, 0.42, 1600, 320, 0.5, h);
        return t.Peak(-20);
    }

    static Tape LanternChime(Mulberry32 h, int key)
    {
        var t = new Tape(2.0);
        Swish(t, 0, 0.35, 400, 1700, 0.22, h);
        Grains(t, 0.02, 0.3, 8, 1800, 6000, 0.14, h);
        Rung(t, 0.03, key, 0.55, 0.8);
        return t.Peak(-19);
    }

    static Tape CordLights(Mulberry32 h)
    {
        var t = new Tape(2.8);
        Swish(t, 0, 0.35, 400, 1700, 0.3, h);
        for (int k = 0; k < 6; k++) Rung(t, 0.06 + 0.2 * k, ((ReadOnlySpan<int>)[81, 83, 86, 88, 90, 93])[k], 0.5, 0.5);
        return t.Peak(-18);
    }

    static Tape AltarLights(Mulberry32 h)
    {
        var t = new Tape(4.4);
        Swish(t, 0, 0.8, 200, 1300, 0.7, h);
        Burst(t, 0.02, 0.3, 300, 3500, 0.35, h);
        Rung(t, 0.05, 50, 1.5, 0.6);
        Rung(t, 0.05, 62, 1.4, 0.7);
        Rung(t, 0.08, 69, 1.2, 0.36);
        return t.Peak(-13);
    }

    static Tape FoxComes(Mulberry32 h)
    {
        var t = new Tape(3.2);
        foreach ((int key, double at) in ((int, double)[])[(86, 0.0), (90, 0.17), (95, 0.35), (98, 0.6), (93, 0.95)])
            for (int i = 0; i < 9; i++) Knock(t, at + i * 0.045, Hz(key) * (1 + 0.004 * Math.Sin(i * 1.9)), 0.34, 0.2 * (1 - i / 11.0));
        Swish(t, 0, 1.6, 2200, 5200, 0.10, h);
        return t.Peak(-19);
    }

    static Tape OldCherryWakes(Mulberry32 h)
    {
        var t = new Tape(4.5);
        int[] up = [74, 78, 81, 83, 86, 90, 93, 95, 98, 98, 95, 98, 102, 98];
        for (int k = 0; k < up.Length; k++) Rung(t, 0.06 + 0.15 * k, up[k], 0.75, 0.42);
        foreach (int low in (int[])[38, 50, 57, 62, 66]) Rung(t, 0.02, low, 1.3, 0.34);
        Swish(t, 0, 3.0, 300, 2600, 0.24, h);
        return t.Peak(-11);
    }

    static Tape Cushion(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0, 92, 0.03, 0.8, (1, 1, 1), (1.7, 0.3, 0.6));
        Burst(t, 0, 0.12, 300, 1800, 0.45, h);
        return t.Peak(-20);
    }

    static Tape BambooKnocks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 540, 0.045, 0.9, (1, 1, 1), (1.68, 0.6, 0.62), (2.76, 0.3, 0.36));
        Burst(t, 0, 0.004, 1200, 6000, 0.2, h);
        return t.Peak(-13);
    }

    static Tape BellFlower(Mulberry32 h, int key, double how)
    {
        var t = new Tape(4.0);
        Rung(t, 0, key, 1.15, 0.9);
        Rung(t, 0.004, key - 12, 1.0, 0.28);
        if (how > 0.9) Burst(t, 0, 0.006, 2000, 7000, 0.12, h);
        return t.Peak(how > 0.9 ? -12 : -23);
    }

    static Tape TuneBreaks(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Rung(t, 0.12, 71, 0.4, 0.5);
        Rung(t, 0.30, 66, 0.5, 0.5);
        return t.Peak(-23);
    }

    static Tape FallRushes(Mulberry32 h)
    {
        // A swell a little over three seconds long, so that one every two seconds or so is a fall that never stops.
        var t = new Tape(3.6);
        for (int k = 0; k < 4; k++) Swish(t, 0.28 * k, 2.6, h.Between(420.0, 620.0), h.Between(760.0, 1050.0), 0.32, h);
        Swish(t, 0.1, 3.3, 2300, 3400, 0.13, h);
        for (int k = 0; k < 26; k++) Drop(t, h.Between(0.4, 3.0), h.Between(600.0, 1700.0), h.Between(0.03, 0.09));
        return t.Peak(-19);
    }

    static Tape FireCrackles(Mulberry32 h)
    {
        var t = new Tape(3.0);
        Swish(t, 0, 2.9, 170, 240, 0.35, h);
        for (int k = 0; k < 24; k++) Burst(t, h.Between(0.05, 2.7), h.Between(0.004, 0.014), 900, 5600, h.Between(0.1, 0.8), h);
        return t.Peak(-22);
    }

    static Tape CricketsSing(Mulberry32 h)
    {
        var t = new Tape(1.4);
        double hz = h.Between(4050.0, 4500.0);
        int chirps = 2 + h.Below(2);
        for (int c = 0; c < chirps; c++)
            for (int k = 0; k < 4; k++) Knock(t, 0.42 * c + 0.034 * k, hz * (1 - 0.004 * k), 0.007, 0.5 + 0.15 * k);
        return t.Peak(-24);
    }

    static Tape GiftGiven(Mulberry32 h)
    {
        var t = new Tape(3.6);
        Swish(t, 0, 0.5, 900, 3200, 0.14, h);
        for (int k = 0; k < 5; k++)
        {
            int key = ((ReadOnlySpan<int>)[74, 78, 81, 86, 90])[k];
            Rung(t, 0.40 + 0.085 * k, key, 0.9, 0.55);
            Plucked(t, 0.40 + 0.085 * k, key - 12, 0.42);
        }
        return t.Peak(-13);
    }

    static Tape PutOn(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Swish(t, 0, 0.32, 700, 2400, 0.5, h);
        Burst(t, 0.03, 0.12, 600, 3600, 0.2, h);
        Rung(t, 0.10, 93, 0.6, 0.34);
        return t.Peak(-18);
    }

    static Tape HeartGiven(Mulberry32 h)
    {
        var t = new Tape(3.8);
        foreach (double at in (double[])[0, 0.34])
            for (int i = 0; i < 5; i++) Knock(t, at + 0.012 * i, 92 - 9 * i, 0.07, 0.9 - 0.12 * i);
        foreach ((int key, double at) in ((int, double)[])[(62, 0.5), (69, 0.56), (74, 0.62), (78, 0.70), (81, 0.78), (86, 0.90)]) Rung(t, at, key, 1.1, 0.4);
        return t.Peak(-11);
    }

    static Tape SetWhole(Mulberry32 h)
    {
        var t = new Tape(3.6);
        int[] up = [74, 78, 81, 83, 86, 90, 93, 95, 98];
        for (int k = 0; k < up.Length; k++) Rung(t, 0.07 * k, up[k], 0.9, 0.46);
        Rung(t, 0, 69, 1.4, 0.4);
        Swish(t, 0, 1.4, 600, 3600, 0.2, h);
        return t.Peak(-13);
    }
}
