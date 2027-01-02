// How the five things that shoot sound which there is only one of (decision 0247; SoundLibrary.cs is the hub): the captain's crossbow, whose bolt brings somebody to the rock with a crash; a bow that hums higher and higher as it is drawn, and lets a moth go; a plate that whirs and knocks; paper,
// that flutters, dives and unfolds; and silk.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheShooters() =>
    [
        new("crossbow.looses", 4, CrossbowLooses, Stray: 0.5, Most: 2, What: "a crossbow of black iron: the catch, the cord, and the air behind a heavy bolt"),
        new("bolt.strikes", 4, BoltStrikes, Stray: 1.0, Most: 2, What: "its bolt goes into rock, and stands there shaking"),
        new(Cues.BoltNails, 3, BoltNails, Stray: 0.5, Most: 2, What: "somebody is brought against the rock and nailed to it: a crash, iron, and chips that fall"),
        new(Cues.BowDrawn, 3, MoonDraws, Stray: 0.3, Most: 1, What: "the moth's bow is drawn: something hums, and goes up, for as long as it takes"),
        new(Cues.MoonFull, 1, MoonFull, Most: 1, What: "and it is drawn full: one clear bell, soft"),
        new("moon.looses", 3, MoonLooses, Stray: 0.6, Most: 2, What: "let go early: a string, and a little light"),
        new("moon.fades", 3, MoonFades, Stray: 1.0, Most: 2, What: "an arrow of light on rock"),
        new("moth.flies", 2, MothFlies, Stray: 0.3, Most: 2, What: "a moth of light lets go: a chord that opens, and broad wings"),
        new("moth.breaks", 2, MothBreaks, Stray: 0.6, Most: 2, What: "and comes against rock: powder"),
        new("skimmer.thrown", 3, SkimmerThrown, Stray: 0.6, Most: 2, What: "a plate of shell thrown flat: it whirs as it turns"),
        new("skimmer.knocks", 5, SkimmerKnocks, Stray: 1.4, Most: 3, What: "it comes off something hard: a hollow knock"),
        new(Cues.SkimmerHome, 3, SkimmerHomes, Stray: 0.6, Most: 1, What: "it is back in the hand: a slap of shell on a palm"),
        new(Cues.CranesUp, 2, CranesUp, Stray: 0.5, Most: 1, What: "three cranes of paper are thrown up: folds snap open one after another, and flutter"),
        new(Cues.CraneDives, 4, CraneDives, Stray: 1.2, Most: 3, What: "one dives: paper through air"),
        new(Cues.CraneUnfolds, 4, CraneUnfolds, Stray: 1.0, Most: 3, What: "and unfolds where it strikes: a crack of paper, and a warm bell in it"),
        new(Cues.CraneFolds, 3, CraneFolds, Stray: 1.0, Most: 3, What: "one that found nobody folds itself away"),
        new("silk.looses", 3, SilkLooses, Stray: 0.6, Most: 2, What: "a string of silk: duller than another bow's, and a thread that runs out after the arrow"),
        new(Cues.SilkBinds, 3, SilkBinds, Stray: 0.8, Most: 2, What: "silk draws itself tight round somebody's legs: many small threads, one after another"),
    ];

    static Tape CrossbowLooses(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0, 1320 * h.Between(0.96, 1.05), 0.010, 0.55, Wooden);
        Knock(t, 0.012, 128 * h.Between(0.96, 1.05), 0.085, 1, (1, 1, 1), (2.02, 0.5, 0.6), (3.1, 0.25, 0.4));
        Burst(t, 0.012, 0.03, 300, 3400, 0.6, h);
        Swish(t, 0.02, 0.26, 2800, 700, 0.6, h);
        return t.Peak(-11);
    }

    static Tape BoltStrikes(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Knock(t, 0, 210 * h.Between(0.92, 1.1), 0.045, 1, Wooden);
        Burst(t, 0, 0.022, 700, 6200, 0.7, h);
        // (It shakes, faster than one can count.)
        for (int k = 0; k < 7; k++) Knock(t, 0.02 + 0.021 * k, 940 * h.Between(0.98, 1.02), 0.014, 0.26 / (1 + 0.45 * k), (1, 1, 1), (2.7, 0.4, 0.5));
        return t.Peak(-13);
    }

    static Tape BoltNails(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Knock(t, 0, 66 * h.Between(0.94, 1.06), 0.11, 1);
        Burst(t, 0, 0.06, 180, 2600, 0.9, h);
        Knock(t, 0.006, 1180 * h.Between(0.97, 1.04), 0.13, 0.42, (1, 1, 1), (2.76, 0.5, 0.6), (5.4, 0.2, 0.4));
        for (int k = 0; k < 5; k++) Knock(t, 0.03 + 0.024 * k, 820 * h.Between(0.98, 1.02), 0.016, 0.24 / (1 + 0.4 * k), (1, 1, 1), (2.7, 0.4, 0.5));
        Grains(t, 0.10, 0.6, 20, 500, 3400, 0.30, h);
        return t.Peak(-11);
    }

    static Tape MoonDraws(Mulberry32 h)
    {
        // As long as it takes to draw it full, and quiet: it goes up by a fifth, and the last of it gives way to the bell.
        var t = new Tape(1.15);
        double key = 329.6 * h.Between(0.995, 1.005);
        Knock(t, 0, 240 * h.Between(0.95, 1.05), 0.03, 0.22, Wooden);
        Call(t, 0.02, 1.0, key, key * 1.5, 0.42, h);
        Call(t, 0.12, 0.9, key * 2, key * 3, 0.17, h);
        Grains(t, 0.2, 0.8, 16, 3200, 9000, 0.10, h);
        return t.Peak(-24);
    }

    static Tape MoonFull(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Knock(t, 0, 1975.5, 0.34, 0.7, (1, 1, 1), (2.0, 0.4, 0.7), (3.01, 0.2, 0.5));
        Knock(t, 0.05, 2637.0, 0.28, 0.4, (1, 1, 1), (2.0, 0.3, 0.6));
        return t.Peak(-19);
    }

    static Tape MoonLooses(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 262 * h.Between(0.97, 1.04), 0.05, 0.8, (1, 1, 1), (2, 0.4, 0.6));
        Swish(t, 0.005, 0.18, 1200, 4600, 0.5, h);
        Knock(t, 0.01, 1318 * h.Between(0.98, 1.02), 0.12, 0.22, (1, 1, 1), (2.0, 0.3, 0.6));
        return t.Peak(-15);
    }

    static Tape MoonFades(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Knock(t, 0, 1480 * h.Between(0.92, 1.1), 0.07, 0.6, (1, 1, 1), (2.7, 0.3, 0.5));
        Grains(t, 0, 0.2, 12, 3000, 9000, 0.25, h);
        return t.Peak(-20);
    }

    static Tape MothFlies(Mulberry32 h)
    {
        var t = new Tape(0.95);
        double key = 659.3 * h.Between(0.995, 1.005);
        Knock(t, 0, 98, 0.10, 0.62);
        Swish(t, 0, 0.42, 500, 5200, 0.62, h);
        Knock(t, 0.005, key, 0.36, 0.55, (1, 1, 1), (2.0, 0.4, 0.7), (3.01, 0.2, 0.5));
        Knock(t, 0.035, key * 1.5, 0.34, 0.42, (1, 1, 1), (2.0, 0.3, 0.6));
        Knock(t, 0.070, key * 2.0, 0.30, 0.30, (1, 1, 1), (2.0, 0.3, 0.6));
        // Four beats of its wings.
        for (int k = 0; k < 4; k++) Burst(t, 0.06 + 0.075 * k, 0.045, 260, 1500, 0.26 / (1 + 0.4 * k), h);
        return t.Peak(-12);
    }

    static Tape MothBreaks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        for (int k = 0; k < 6; k++) Knock(t, 0.02 * k, 1318 * h.Between(0.9, 2.0), 0.12, 0.45 / (1 + 0.4 * k), (1, 1, 1), (2.0, 0.3, 0.5));
        Grains(t, 0, 0.45, 32, 2600, 9000, 0.26, h);
        return t.Peak(-18);
    }

    static Tape SkimmerThrown(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Swish(t, 0, 0.12, 500, 2600, 0.7, h);
        // It turns: a breath for each time round, closer and closer to none.
        for (int k = 0; k < 7; k++) Burst(t, 0.03 + 0.052 * k, 0.034, 420, 1900, 0.52 / (1 + 0.32 * k), h);
        return t.Peak(-17);
    }

    static Tape SkimmerKnocks(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 430 * h.Between(0.92, 1.12), 0.045, 1, (1, 1, 1), (1.58, 0.6, 0.7), (2.9, 0.3, 0.5));
        Burst(t, 0, 0.012, 900, 6000, 0.45, h);
        return t.Peak(-14);
    }

    static Tape SkimmerHomes(Mulberry32 h)
    {
        var t = new Tape(0.24);
        Burst(t, 0, 0.03, 400, 3200, 0.8, h);
        Knock(t, 0.002, 350 * h.Between(0.94, 1.08), 0.03, 0.8, (1, 1, 1), (1.58, 0.5, 0.6));
        return t.Peak(-17);
    }

    static Tape CranesUp(Mulberry32 h)
    {
        var t = new Tape(0.85);
        for (int k = 0; k < 3; k++)
        {
            double at = 0.075 * k;
            Burst(t, at, 0.012, 2200, 9000, 0.75, h);
            Burst(t, at + 0.018, 0.02, 1100, 5200, 0.45, h);
            Knock(t, at + 0.01, 784 * Math.Pow(1.26, k), 0.18, 0.20, (1, 1, 1), (2.0, 0.3, 0.6));
        }
        // And flutter.
        for (int k = 0; k < 10; k++) Burst(t, 0.24 + 0.055 * k * h.Between(0.94, 1.06), 0.026, 700, 3600, 0.30 / (1 + 0.16 * k), h);
        return t.Peak(-17);
    }

    static Tape CraneDives(Mulberry32 h)
    {
        var t = new Tape(0.34);
        Swish(t, 0, 0.26, 700, 5200, 0.8, h);
        for (int k = 0; k < 5; k++) Burst(t, 0.02 + 0.03 * k, 0.018, 1400, 6000, 0.34, h);
        return t.Peak(-20);
    }

    static Tape CraneUnfolds(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Burst(t, 0, 0.018, 1200, 8800, 1, h);
        Knock(t, 0, 176 * h.Between(0.94, 1.08), 0.05, 0.8);
        Burst(t, 0.022, 0.05, 700, 4200, 0.5, h);
        double key = 880 * h.Between(0.985, 1.015);
        Knock(t, 0.004, key, 0.22, 0.40, (1, 1, 1), (1.5, 0.5, 0.8), (2.0, 0.3, 0.7));
        Grains(t, 0.06, 0.42, 12, 1600, 6000, 0.22, h);
        return t.Peak(-14);
    }

    static Tape CraneFolds(Mulberry32 h)
    {
        var t = new Tape(0.36);
        for (int k = 0; k < 4; k++) Burst(t, 0.05 * k, 0.016, 1500 - 200 * k, 6800 - 900 * k, 0.6 / (1 + 0.3 * k), h);
        return t.Peak(-23);
    }

    static Tape SilkLooses(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Knock(t, 0, 148 * h.Between(0.95, 1.05), 0.05, 1, (1, 1, 1), (2, 0.25, 0.5));
        Swish(t, 0.01, 0.15, 900, 2800, 0.5, h);
        // The thread runs out behind it.
        Swish(t, 0.03, 0.32, 3600, 5600, 0.20, h);
        return t.Peak(-13);
    }

    static Tape SilkBinds(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 11; k++) Knock(t, 0.018 * k * h.Between(0.9, 1.1), (1500 + 160 * k) * h.Between(0.94, 1.06), 0.022, 0.42 / (1 + 0.12 * k), (1, 1, 1), (2.1, 0.3, 0.5));
        Swish(t, 0, 0.2, 1800, 5200, 0.34, h);
        return t.Peak(-19);
    }
}
