// The sounds of the Stranger's second form (SoundLibrary.cs is the hub; decision 0152): he goes down, the candles go out, he gets up as what he is; the whirlwind, the ink and its fire; the shadow in the floor; his ravens abreast; the sky; and the three of him. They are of the same stuff as
// those of his first (SoundLibrary.Dare.cs): wings, feathers, a bell of glass; and under them something large and low.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Kings() =>
    [
        new(Cues.StrangerFalters, 1, StrangerFalters, Most: 1, What: "he goes down on his knees: cloth, boards, a breath let go, and nothing"),
        new(Cues.CandlesOut, 1, CandlesOut, Most: 1, What: "every candle in the hall going out, one after another, and under it something that gets up"),
        new(Cues.KingRises, 1, KingRises, Most: 1, What: "four wings opening at once, a chord like a church organ out of tune, and all his ravens"),
        new(Cues.WindRises, 2, WindRises, Stray: 0.3, Most: 1, What: "four wings folded about somebody who begins to turn, each time round sooner"),
        new(Cues.KingWhirls, 3, KingWhirls, Stray: 0.4, Most: 2, What: "a whirlwind of feathers with mugs in it"),
        new(Cues.KingReels, 2, KingReels, Stray: 0.4, Most: 1, What: "it lets go of him: feathers, somebody giddy, and every mug and plate on the floor"),
        new(Cues.InkWritten, 3, InkWritten, Stray: 0.6, Most: 2, What: "the tip of a wing scratching a name across a floor of boards"),
        new(Cues.InkBurns, 2, InkBurns, Stray: 0.5, Most: 2, What: "ink taking fire from one end to the other: a cold rush, and crackling"),
        new(Cues.ShadowSinks, 2, ShadowSinks, Stray: 0.4, Most: 1, What: "somebody going into the floor as into water"),
        new(Cues.ShadowBoils, 2, ShadowBoils, Stray: 0.5, Most: 1, What: "a pool of shadow that begins to boil"),
        new(Cues.ShadowBursts, 2, ShadowBursts, Stray: 0.4, Most: 1, What: "he bursts up out of it, wings first"),
        new(Cues.RavensAbreast, 2, RavensAbreast, Stray: 0.6, Most: 2, What: "a row of ravens settling in the air and talking all at once"),
        new(Cues.RavensRush, 2, RavensRush, Stray: 0.5, Most: 2, What: "a row of ravens coming"),
        new(Cues.WingsSoar, 1, WingsSoar, Most: 1, What: "he goes up under the roof with four beats"),
        new(Cues.FeathersAbove, 2, FeathersAbove, Stray: 0.5, Most: 2, What: "a hundred feathers on their way down, heard from below"),
        new(Cues.FeathersRain, 2, FeathersRain, Stray: 0.6, Most: 2, What: "all of them standing in the floor at once"),
        new(Cues.KingFalls, 1, KingFalls, Most: 1, What: "something large falling, and coming nearer"),
        new(Cues.KingCrashes, 2, KingCrashes, Stray: 0.3, Most: 1, What: "it is there: boards, plates, glasses, and the house itself"),
        new(Cues.HeIsThree, 2, HeIsThree, Stray: 0.4, Most: 1, What: "he is gone in a gust, and laughs from three sides"),
    ];

    // A low tone that is felt more than heard: two of them a little apart, so that it beats.
    static void Deep(Tape t, double at, double length, double hz, double toHz, double gain)
    {
        int from = Tape.At(at), n = Tape.At(length);
        double a = 0, b = 0;
        for (int i = 0; i < n; i++)
        {
            double u = (double)i / n, f = hz + (toHz - hz) * u, swells = Math.Sin(Math.PI * Math.Pow(u, 0.7));
            a += f / Tape.Rate;
            b += f * 1.021 / Tape.Rate;
            double x = Math.Sin(2 * Math.PI * a) + 0.7 * Math.Sin(2 * Math.PI * b) + 0.35 * Math.Sin(4 * Math.PI * a) + 0.18 * Math.Sin(6 * Math.PI * b);
            t.Add(from + i, gain * swells * x);
        }
    }

    static Tape StrangerFalters(Mulberry32 h)
    {
        var t = new Tape(2.6);
        Flaps(t, 0, 3, 0.17, 1500, 400, 0.6, h);
        Knock(t, 0.18, 70, 0.12, 0.9, Wooden);
        Burst(t, 0.18, 0.1, 110, 1300, 0.5, h);
        Knock(t, 0.52, 96, 0.08, 0.6, Wooden);
        Voiced(t, 0.8, 0.7, 88, -0.35, vowels[0], 0.6);
        Swish(t, 0.8, 0.9, 1500, 500, 0.16, h);
        // One bell, that has nobody to answer it.
        Rung(t, 1.5, 64, 1.0, 0.24);
        return t.Peak(-13);
    }

    static Tape CandlesOut(Mulberry32 h)
    {
        var t = new Tape(3.0);
        for (int k = 0; k < 13; k++)
        {
            double at = 0.05 + 0.12 * k * h.Between(0.85, 1.15);
            Swish(t, at, 0.09, 1900 * h.Between(0.8, 1.2), 500, 0.32, h);
            Burst(t, at, 0.012, 700, 3000, 0.2, h);
        }
        int[] keys = [71, 70, 67, 66, 64, 63, 59, 58];
        for (int k = 0; k < keys.Length; k++) Rung(t, 0.1 + 0.17 * k, keys[k], 0.9, 0.24);
        Deep(t, 0.5, 2.5, 38, 58, 0.55);
        Creak(t, 1.4, 1.2, 120, 260, 0.3, h);
        for (int k = 0; k < 16; k++) Whirr(t, 1.1 + 0.07 * k * h.Between(0.8, 1.2), 0.3, 900 * h.Between(0.8, 1.3), 2600, 0.14 + 0.008 * k, h);
        return t.Peak(-9);
    }

    static Tape KingRises(Mulberry32 h)
    {
        var t = new Tape(3.4);
        Knock(t, 0, 42, 0.34, 1);
        Burst(t, 0, 0.3, 70, 1400, 0.9, h);
        Swish(t, 0, 0.5, 140, 2800, 1, h);
        Swish(t, 0.16, 0.6, 180, 2200, 0.8, h);
        Flaps(t, 0.3, 5, 0.2, 240, 1500, 0.5, h);
        Deep(t, 0, 2.6, 41, 36, 0.5);
        // E, B, F, C sharp: nothing that wants to be together.
        foreach ((int key, double gain) in ((int, double)[])[(40, 0.34), (47, 0.30), (53, 0.26), (61, 0.22), (64, 0.18), (70, 0.16)])
        {
            Rung(t, 0.02, key, 2.4, gain);
            Rung(t, 0.05, key, 1.8, gain * 0.6);
        }
        Caw(t, 0.12, 0.8, 210, 0.9, h);
        for (int k = 0; k < 7; k++) Caw(t, 0.4 + 0.17 * k * h.Between(0.7, 1.3), h.Between(0.14, 0.26), 400 * h.Between(0.85, 1.2), 0.3 - 0.03 * k, h);
        return t.Peak(-6);
    }

    static Tape WindRises(Mulberry32 h)
    {
        var t = new Tape(1.2);
        // Round, and round again, each time sooner.
        double at = 0;
        for (int k = 0; k < 9; k++)
        {
            Swish(t, at, 0.17, 240 + 40 * k, 800 + 170 * k, 0.3 + 0.07 * k, h);
            at += 0.20 * Math.Pow(0.84, k);
        }
        Swish(t, 0, 1.1, 170, 1500, 0.5, h);
        Deep(t, 0, 1.1, 44, 78, 0.35);
        return t.Peak(-12);
    }

    static Tape KingWhirls(Mulberry32 h)
    {
        var t = new Tape(1.2);
        // His wings go by, one pair and the other; and somewhere in it two mugs meet.
        for (int k = 0; k < 6; k++)
        {
            double at = 0.155 * k * h.Between(0.96, 1.04), near = k % 2 == 0 ? 1 : 0.7;
            Swish(t, at, 0.13, 380, 2200, 0.75 * near, h);
            Swish(t, at + 0.09, 0.16, 2200, 380, 0.55 * near, h);
            Whirr(t, at, 0.22, 1200, 2300 * h.Between(0.9, 1.1), 0.25 * near, h);
        }
        for (int k = 0; k < 2; k++) Knock(t, h.Between(0.1, 0.9), 1900 * h.Between(0.8, 1.3), 0.05, 0.16, (1, 1, 1), (2.7, 0.5, 0.6), (4.9, 0.25, 0.4));
        Deep(t, 0, 1.15, 72, 66, 0.35);
        return t.Peak(-10);
    }

    static Tape KingReels(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Swish(t, 0, 0.55, 2000, 220, 0.8, h);
        for (int k = 0; k < 4; k++) Whirr(t, 0.05 * k, 0.4, 2300, 900 * h.Between(0.8, 1.2), 0.25, h);
        // The hall goes on going round for him; and everything comes down.
        Slide(t, 0.06, 0.42, 400, 180, 0.34);
        Slide(t, 0.50, 0.30, 300, 210, 0.24);
        Slide(t, 0.84, 0.30, 260, 170, 0.18);
        Knock(t, 0.50, 96, 0.07, 0.6, Wooden);
        for (int k = 0; k < 12; k++) Knock(t, 0.50 + 0.045 * k * h.Between(0.6, 1.4), 1700 * h.Between(0.6, 1.7), 0.035, 0.30 - 0.02 * k, (1, 1, 1), (2.7, 0.5, 0.6), (4.9, 0.25, 0.4));
        Burst(t, 0.51, 0.05, 900, 7000, 0.4, h);
        return t.Peak(-9);
    }

    static Tape InkWritten(Mulberry32 h)
    {
        var t = new Tape(0.9);
        // It catches and goes, catches and goes, over one board after another.
        for (int k = 0; k < 34; k++)
        {
            double u = k / 34.0;
            Burst(t, 0.016 * k, 0.010, 900 + 1500 * u, 3600 + 3200 * u, (k % 4 == 0 ? 0.9 : 0.5) * h.Between(0.7, 1.1), h);
        }
        for (int k = 0; k < 6; k++) Knock(t, 0.09 * k, 300 * h.Between(0.9, 1.2), 0.014, 0.4, Wooden);
        Swish(t, 0, 0.55, 500, 2600, 0.5, h);
        return t.Peak(-12);
    }

    static Tape InkBurns(Mulberry32 h)
    {
        var t = new Tape(2.0);
        Swish(t, 0, 0.42, 300, 3400, 0.8, h);
        Burst(t, 0, 0.1, 150, 1200, 0.5, h);
        Grains(t, 0.1, 1.5, 70, 900, 6400, 0.24, h);
        Swish(t, 0.35, 1.5, 1500, 500, 0.24, h);
        Rung(t, 0.02, 71, 1.0, 0.24);
        Rung(t, 0.10, 78, 1.0, 0.18);
        return t.Peak(-13);
    }

    static Tape ShadowSinks(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Swish(t, 0, 0.5, 1700, 160, 0.7, h);
        for (int k = 0; k < 5; k++) Slide(t, 0.12 + 0.09 * k, 0.12, 240 - 24 * k, 90 - 6 * k, 0.4 - 0.05 * k);
        Deep(t, 0.1, 1.0, 70, 40, 0.5);
        return t.Peak(-12);
    }

    static Tape ShadowBoils(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 11; k++) Slide(t, 0.045 * k * h.Between(0.8, 1.2), 0.07, 110 * h.Between(0.8, 1.3), 300 * h.Between(0.9, 1.4), 0.24 + 0.035 * k);
        Deep(t, 0, 0.7, 46, 96, 0.6);
        Swish(t, 0, 0.6, 200, 1500, 0.3, h);
        return t.Peak(-9);
    }

    static Tape ShadowBursts(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Knock(t, 0, 52, 0.18, 1);
        Burst(t, 0, 0.16, 90, 1700, 0.9, h);
        Swish(t, 0, 0.24, 200, 3200, 1, h);
        Flaps(t, 0.12, 3, 0.15, 260, 1700, 0.5, h);
        for (int k = 0; k < 6; k++) Slide(t, 0.03 * k, 0.1, 160 + 40 * k, 420 + 60 * k, 0.24);
        return t.Peak(-7);
    }

    static Tape RavensAbreast(Mulberry32 h)
    {
        var t = new Tape(1.5);
        for (int k = 0; k < 10; k++) Flaps(t, 0.05 * k, 4, 0.10 * h.Between(0.85, 1.2), 600, 2500 * h.Between(0.8, 1.2), 0.22, h);
        for (int k = 0; k < 9; k++) Caw(t, 0.06 + 0.11 * k * h.Between(0.7, 1.3), h.Between(0.12, 0.24), 410 * h.Between(0.8, 1.25), 0.42 * h.Between(0.5, 1), h);
        return t.Peak(-11);
    }

    static Tape RavensRush(Mulberry32 h)
    {
        var t = new Tape(2.2);
        Swish(t, 0, 1.0, 260, 1900, 0.7, h);
        Swish(t, 0.8, 1.2, 1900, 260, 0.5, h);
        for (int k = 0; k < 8; k++) Flaps(t, 0.04 * k, 12, 0.13 * h.Between(0.9, 1.1), 500, 2000 * h.Between(0.8, 1.2), 0.24, h);
        Caw(t, 0.02, 0.3, 360, 0.6, h);
        return t.Peak(-11);
    }

    static Tape WingsSoar(Mulberry32 h)
    {
        var t = new Tape(1.8);
        for (int k = 0; k < 4; k++)
        {
            double at = 0.24 * k, near = 1 - 0.2 * k;
            Knock(t, at, 58 + 6 * k, 0.1, 0.7 * near);
            Swish(t, at, 0.2, 240, 1700 + 300 * k, 0.8 * near, h);
        }
        Whirr(t, 0.7, 0.8, 900, 3000, 0.3, h);
        return t.Peak(-9);
    }

    static Tape FeathersAbove(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Swish(t, 0, 1.0, 3800, 1100, 0.4, h);
        for (int k = 0; k < 18; k++) Whirr(t, 0.03 * k * h.Between(0.6, 1.4), 0.5, 3400 * h.Between(0.8, 1.2), 1500, 0.20, h);
        for (int k = 0; k < 4; k++) Rung(t, 0.08 + 0.2 * k, 83 - 3 * k, 0.6, 0.12);
        return t.Peak(-13);
    }

    static Tape FeathersRain(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 22; k++)
        {
            double at = 0.11 * h.Between(0, 1) * h.Between(0.3, 1);
            Knock(t, at, 400 * h.Between(0.75, 1.35), 0.02, 0.5 * h.Between(0.5, 1), Wooden);
            Burst(t, at, 0.006, 1800, 8000, 0.36, h);
        }
        Knock(t, 0, 88, 0.06, 0.8, Wooden);
        for (int k = 0; k < 10; k++) Knock(t, 0.1 + 0.03 * k, 900 * h.Between(0.8, 1.2), 0.008, 0.16 * (1 - k / 11.0), (1, 1, 1), (2.4, 0.4, 0.5));
        return t.Peak(-9);
    }

    static Tape KingFalls(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Swish(t, 0, 1.05, 500, 2700, 0.7, h);
        Slide(t, 0.1, 0.95, 620, 190, 0.3);
        Deep(t, 0, 1.1, 40, 84, 0.4);
        return t.Peak(-12);
    }

    static Tape KingCrashes(Mulberry32 h)
    {
        var t = new Tape(2.0);
        Knock(t, 0, 44, 0.3, 1);
        Knock(t, 0, 66, 0.18, 0.9, Wooden);
        Burst(t, 0, 0.2, 80, 1900, 1, h);
        Knock(t, 0.11, 90, 0.1, 0.6, Wooden);
        for (int k = 0; k < 14; k++) Knock(t, 0.04 + 0.05 * k * h.Between(0.7, 1.3), 1800 * h.Between(0.6, 1.6), 0.03, 0.24 - 0.014 * k, (1, 1, 1), (2.7, 0.5, 0.6), (4.9, 0.25, 0.4));
        Flaps(t, 0.16, 4, 0.16, 260, 1400, 0.4, h);
        Creak(t, 0.3, 0.8, 200, 90, 0.4, h);
        return t.Peak(-6);
    }

    static Tape HeIsThree(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Swish(t, 0, 0.18, 400, 3200, 0.8, h);
        for (int k = 0; k < 6; k++) Flaps(t, 0.02 * k, 3, 0.1, 600, 2600 * h.Between(0.8, 1.2), 0.3, h);
        // The same low laugh from three throats, one after the other.
        for (int n = 0; n < 3; n++)
            for (int k = 0; k < 3; k++) Voiced(t, 0.26 + 0.28 * n + 0.12 * k, 0.1, (92 + 13 * n) * (1.04 - 0.05 * k), -0.12, vowels[4], 0.8 - 0.1 * k);
        for (int n = 0; n < 3; n++) Rung(t, 0.26 + 0.28 * n, 64 + 3 * n, 0.8, 0.26);
        return t.Peak(-10);
    }
}
