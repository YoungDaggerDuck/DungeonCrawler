// What wraiths, ghosts and dragons of stone sound like (decision 0274; SoundLibrary.cs is the hub). A wraith is cloth and cold breath, and never a voice: there is nobody in it. A ghost has one, from a long way off. What sat on a roof for three hundred years is stone that grinds, and comes down as stone does.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheHaunts() =>
    [
        new("wraith.breathes", 4, WraithBreathes, Stray: 0.9, Most: 2, What: "a cloak with nobody in it, near: it breathes in, and there is no breathing out (heard of itself)"),
        new("wraith.gathers", 3, WraithGathers, Stray: 0.7, Most: 2, What: "two sleeves come up that were not there"),
        new("wraith.sweeps", 3, WraithSweeps, Stray: 0.8, Most: 2, What: "and down"),
        new(Cues.CloakFalls, 3, CloakFalls, Stray: 0.6, Most: 2, What: "there is nobody in it any more: a heavy cloak comes down in folds"),
        new(Cues.CloakSlides, 3, CloakSlides, Stray: 0.6, Most: 2, What: "and goes along the floor: cloth over stone, and cold"),
        new(Cues.CloakFills, 3, CloakFills, Stray: 0.6, Most: 2, What: "and fills again, behind somebody: all the air there is goes into it"),
        new("hurt.wraith", 4, HurtWraith, Stray: 1.1, Most: 3, What: "a blade goes into cloth and meets nobody"),
        new("die.wraith", 2, DieWraith, Stray: 0.4, Most: 2, What: "it lets go: one long breath out at last, and a clasp on stone"),
        new("coldfire.burns", 3, ColdfireBurns, Stray: 0.6, Most: 2, What: "a cold flame, near: it flutters and rings like thin ice (heard of itself)"),
        new("coldfire.gathers", 3, ColdfireGathers, Stray: 0.7, Most: 2, What: "it burns higher: a glass being filled"),
        new("coldfire.flares", 3, ColdfireFlares, Stray: 0.7, Most: 2, What: "and out on all sides"),
        new("coldfire.flies", 3, ColdfireFlies, Stray: 0.8, Most: 3, What: "some of it is thrown"),
        new("coldfire.lands", 4, ColdfireLands, Stray: 0.9, Most: 3, What: "and burns on where it comes down, with a ring of frost"),
        new("moth.whirrs", 4, MothWhirrs, Stray: 1.0, Most: 2, What: "a moth as large as somebody, near (heard of itself)"),
        new("moth.opens", 3, MothOpens, Stray: 0.7, Most: 2, What: "it opens its wings: fur and paper"),
        new("moth.beats", 3, MothBeats, Stray: 0.8, Most: 2, What: "and beats them, once"),
        new("moth.rushes", 3, MothRushes, Stray: 0.8, Most: 2, What: "and is through somebody"),
        new("moth.dusts", 3, MothDusts, Stray: 0.7, Most: 2, What: "what comes off its wings: a fine dry hiss with bells in it"),
        new("hurt.moth", 4, HurtMoth, Stray: 1.2, Most: 3, What: "it is struck: soft, and a flutter"),
        new("die.moth", 2, DieMoth, Stray: 0.5, Most: 2, What: "it was a great many moths, and they all leave"),
        new("ice.flies", 3, IceFlies, Stray: 0.9, Most: 2, What: "icicles go, three at once"),
        new("ice.breaks", 4, IceBreaks, Stray: 1.1, Most: 4, What: "and break"),
        new("gleaner.hums", 3, GleanerHums, Stray: 0.5, Most: 1, What: "he hums at his work: an old tune, and very low (heard of itself)"),
        new("scythe.lifts", 3, ScytheLifts, Stray: 0.5, Most: 2, What: "a long blade goes up, and sings"),
        new("scythe.sweeps", 3, ScytheSweeps, Stray: 0.6, Most: 2, What: "and comes round"),
        new("gleaner.reaps", 2, GleanerReaps, Stray: 0.4, Most: 1, What: "he holds out a hand, and draws breath: something gathers in it"),
        new(Cues.ThreadGoes, 3, ThreadGoes, Stray: 0.7, Most: 2, What: "a thread goes out of it, and into somebody"),
        new(Cues.ThreadParts, 3, ThreadParts, Stray: 0.8, Most: 2, What: "and parts"),
        new("gleaner.takes", 4, GleanerTakes, Stray: 0.5, Most: 2, What: "a heart beats, and not for oneself"),
        new(Cues.LifeGoes, 3, LifeGoes, Stray: 0.6, Most: 2, What: "what his blade has taken of somebody goes over to him"),
        new("wraith.rushes", 3, WraithRushes, Stray: 0.7, Most: 2, What: "a cloak comes at one, and through one"),
        new("ice.bursts", 3, IceBursts, Stray: 0.7, Most: 2, What: "ice breaks out of the floor on all sides"),

        new("ghost.sighs", 4, GhostSighs, Stray: 1.0, Most: 2, What: "somebody who is not there any more, near (heard of itself)"),
        new("ghost.gasps", 3, GhostGasps, Stray: 0.8, Most: 2, What: "it takes heart"),
        new("ghost.rushes", 3, GhostRushes, Stray: 0.8, Most: 2, What: "and comes through: a door that opens somewhere, and all the cold behind it"),
        new("hurt.ghost", 4, HurtGhost, Stray: 1.2, Most: 3, What: "a blade goes through it, and it minds"),
        new("die.ghost", 3, DieGhost, Stray: 0.7, Most: 2, What: "it may go, now: a third down, and a third up"),
        new("sleeper.snores", 4, SleeperSnores, Stray: 0.9, Most: 1, What: "he is fast asleep (heard of itself)"),
        new("sleeper.starts", 3, SleeperStarts, Stray: 0.8, Most: 2, What: "what? who?"),
        new("candle.flares", 3, CandleFlares, Stray: 0.7, Most: 2, What: "a candle thrust at somebody"),
        new("lady.sobs", 4, LadySobs, Stray: 0.7, Most: 1, What: "she has been crying for a long time (heard of itself)"),
        new("lady.draws", 2, LadyDraws, Stray: 0.4, Most: 1, What: "she draws breath: that is when to go"),
        new("lady.wails", 2, LadyWails, Stray: 0.3, Most: 1, What: "and there it is"),
        new("hurt.lady", 3, HurtLady, Stray: 0.9, Most: 2, What: "she is struck, and catches her breath"),
        new("digger.hums", 3, DiggerHums, Stray: 0.6, Most: 1, What: "he talks to himself as he works (heard of itself)"),
        new("digger.grunts", 3, DiggerGrunts, Stray: 0.8, Most: 2, What: "up it goes"),
        new("spade.lifts", 3, SpadeLifts, Stray: 0.7, Most: 2, What: "a spade over a shoulder"),
        new("spade.lands", 3, SpadeLands, Stray: 0.8, Most: 2, What: "the flat of it"),
        new("spade.digs", 3, SpadeDigs, Stray: 0.8, Most: 2, What: "in, a foot on it, and up"),
        new(Cues.HandComes, 5, HandComes, Stray: 1.4, Most: 5, What: "a hand comes up through the ground"),
        new("hurt.digger", 3, HurtDigger, Stray: 0.9, Most: 2, What: "he is struck, and has an opinion about it"),
        new("little.hums", 4, LittleHums, Stray: 0.8, Most: 1, What: "somebody small sings to herself, three notes and the first again (heard of itself)"),
        new("little.hushes", 3, LittleHushes, Stray: 1.0, Most: 2, What: "she holds her breath: now"),
        new("little.runs", 3, LittleRuns, Stray: 1.0, Most: 2, What: "and runs"),
        new(Cues.LittleLaughs, 4, LittleLaughs, Stray: 1.0, Most: 2, What: "you are it!"),
        new("hurt.little", 3, HurtLittle, Stray: 1.2, Most: 2, What: "ow"),

        new("gargoyle.growls", 3, GargoyleGrowls, Stray: 0.7, Most: 2, What: "one of stone, near, and awake (heard of itself)"),
        new("gargoyle.wakes", 2, GargoyleWakes, Stray: 0.4, Most: 2, What: "what sat there for three hundred years moves: stone cracks along every joint, and dust runs off it"),
        new("gargoyle.grinds", 3, GargoyleGrinds, Stray: 0.6, Most: 2, What: "it crouches"),
        new("gargoyle.flaps", 4, GargoyleFlaps, Stray: 0.8, Most: 3, What: "wings of stone: one great beat"),
        new("gargoyle.lands", 4, GargoyleLands, Stray: 1.0, Most: 3, What: "it comes down from a hop"),
        new("gargoyle.slams", 3, GargoyleSlams, Stray: 0.5, Most: 2, What: "and with all it weighs, on purpose"),
        new("gargoyle.shuts", 2, GargoyleShuts, Stray: 0.5, Most: 2, What: "it folds its wings about it, and is stone"),
        new("gargoyle.opens", 2, GargoyleOpens, Stray: 0.5, Most: 2, What: "and throws them open again"),
        new("hurt.gargoyle", 5, HurtGargoyle, Stray: 1.1, Most: 4, What: "a blade on stone"),
        new("die.gargoyle", 2, DieGargoyle, Stray: 0.4, Most: 2, What: "it comes down in pieces, and the last of them rolls"),
    ];

    // A voice from a long way off: a note that wavers, as soft where it begins as where it ends, and air about it.
    static void Haunted(Tape t, double at, double length, double from, double to, double gain, Mulberry32 h)
    {
        int first = Tape.At(at), many = Tape.At(length);
        double phase = 0, slow = h.Between(4.2, 5.4), begun = h.Between(0.0, 6.0);
        for (int i = 0; i < many; i++)
        {
            double u = (double)i / many, s = (double)i / Tape.Rate, hz = from + (to - from) * u * u * (3 - 2 * u);
            phase += hz * (1 + 0.012 * Math.Sin(2 * Math.PI * slow * s + begun)) / Tape.Rate;
            double loud = Math.Sin(Math.PI * Math.Pow(u, 0.7)), wave = 2 * Math.PI * phase;
            t.Add(first + i, gain * loud * loud * (Math.Sin(wave) + 0.22 * Math.Sin(2 * wave) + 0.10 * Math.Sin(3.01 * wave)));
        }
        Air(t, at, length, from * 1.5, to * 3.2, gain * 0.5, h);
    }

    // Frost: many thin high bells, closer together as they end.
    static void Frost(Tape t, double at, double lasts, int many, double gain, Mulberry32 h)
    {
        for (int k = 0; k < many; k++) Ting(t, at + lasts * Math.Sqrt((k + h.Between(0.0, 0.6)) / many), h.Between(3600.0, 7200.0), h.Between(0.03, 0.10), gain * h.Between(0.4, 1.0) * (1 - 0.6 * k / many));
    }

    static Tape WraithBreathes(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Air(t, 0.0, 1.45, h.Between(260.0, 330.0), 1500, 0.9, h);
        Swish(t, 0.15, 1.1, 420, 1900, 0.35, h);
        return t.Peak(-24.5);
    }

    static Tape WraithGathers(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Swish(t, 0.0, 0.5, 300, 1800, 0.8, h);
        Burst(t, 0.05, 0.12, 180, 900, 0.5, h);
        Haunted(t, 0.0, 0.6, 196, 294, 0.16, h);
        return t.Peak(-19.5);
    }

    static Tape WraithSweeps(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0.0, 0.30, 2200, 380, 1, h);
        Burst(t, 0.04, 0.10, 140, 1100, 0.6, h);
        Frost(t, 0.10, 0.30, 6, 0.05, h);
        return t.Peak(-16.5);
    }

    static Tape CloakFalls(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Air(t, 0.0, 0.5, 1400, 260, 0.7, h);
        for (int k = 0; k < 4; k++) Burst(t, 0.22 + 0.075 * k, 0.07, 90, 1300 - 200 * k, 0.8 - 0.12 * k, h);
        Ting(t, 0.50, 2450, 0.16, 0.10);
        return t.Peak(-17.5);
    }

    static Tape CloakSlides(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Air(t, 0.0, 1.15, 900, 2600, 0.8, h);
        for (double u = 0; u < 1.0; u += 0.045) Burst(t, 0.04 + u + h.Between(0.0, 0.02), 0.03, 500, 3200, 0.22 * Math.Sin(Math.PI * (0.1 + 0.85 * u)), h);
        Haunted(t, 0.1, 1.0, 165, 147, 0.20, h);
        return t.Peak(-20.5);
    }

    static Tape CloakFills(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Swish(t, 0.0, 0.48, 180, 2400, 1, h);
        Burst(t, 0.34, 0.09, 120, 1500, 0.7, h);
        Haunted(t, 0.05, 0.6, 147, 330, 0.24, h);
        return t.Peak(-17);
    }

    static Tape HurtWraith(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Burst(t, 0.0, 0.05, 220, 2600, 1, h);
        Swish(t, 0.02, 0.22, 1700, 500, 0.5, h);
        return t.Peak(-17);
    }

    static Tape DieWraith(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Haunted(t, 0.0, 1.35, 294, 98, 0.5, h);
        Air(t, 0.0, 1.5, 2200, 200, 0.9, h);
        for (int k = 0; k < 4; k++) Burst(t, 0.62 + 0.09 * k, 0.07, 90, 1100, 0.5 - 0.1 * k, h);
        Ting(t, 1.02, 2150, 0.30, 0.16);
        Ting(t, 1.16, 2150, 0.20, 0.09);
        return t.Peak(-16.5);
    }

    static Tape ColdfireBurns(Mulberry32 h)
    {
        var t = new Tape(1.2);
        for (double u = 0; u < 1.0; u += 0.05) Burst(t, u + h.Between(0.0, 0.03), 0.04, 260, 1500, 0.4 * Math.Sin(Math.PI * (0.06 + 0.9 * u)), h);
        Frost(t, 0.1, 0.9, 8, 0.07, h);
        return t.Peak(-24.5);
    }

    static Tape ColdfireGathers(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Swish(t, 0.0, 0.55, 260, 2800, 0.7, h);
        Slide(t, 0.0, 0.55, 392, 784, 0.16);
        Frost(t, 0.1, 0.5, 9, 0.07, h);
        return t.Peak(-19.5);
    }

    static Tape ColdfireFlares(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Burst(t, 0.0, 0.10, 110, 1900, 1, h);
        Swish(t, 0.0, 0.48, 2600, 320, 0.9, h);
        Frost(t, 0.06, 0.55, 14, 0.09, h);
        return t.Peak(-15.5);
    }

    static Tape ColdfireFlies(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Swish(t, 0.0, 0.36, 700, 2000, 0.8, h);
        Frost(t, 0.02, 0.34, 6, 0.08, h);
        return t.Peak(-19);
    }

    static Tape ColdfireLands(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Burst(t, 0.0, 0.07, 160, 2200, 0.9, h);
        Swish(t, 0.02, 0.42, 1700, 420, 0.6, h);
        Frost(t, 0.03, 0.6, 12, 0.09, h);
        return t.Peak(-17);
    }

    static Tape MothWhirrs(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Flaps(t, 0.0, 15, 0.052, 160, 900, 0.5, h);
        return t.Peak(-24.5);
    }

    static Tape MothOpens(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Flaps(t, 0.0, 6, 0.045, 200, 1300, 0.4, h);
        Swish(t, 0.12, 0.42, 320, 2300, 0.7, h);
        return t.Peak(-19);
    }

    static Tape MothBeats(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Burst(t, 0.0, 0.12, 90, 1300, 1, h);
        Swish(t, 0.0, 0.30, 1800, 300, 0.8, h);
        return t.Peak(-16.5);
    }

    static Tape MothRushes(Mulberry32 h)
    {
        var t = new Tape(0.75);
        Swish(t, 0.0, 0.50, 420, 1900, 0.8, h);
        Flaps(t, 0.0, 12, 0.038, 200, 1500, 0.6, h);
        return t.Peak(-17);
    }

    static Tape MothDusts(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Air(t, 0.0, 1.0, 5200, 2600, 0.7, h);
        for (int k = 0; k < 12; k++) Ting(t, 0.04 + 0.075 * k + h.Between(0.0, 0.04), h.Between(2600.0, 5200.0), 0.10, 0.07 * (1 - k / 14.0));
        return t.Peak(-20);
    }

    static Tape HurtMoth(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Burst(t, 0.0, 0.05, 160, 1700, 0.9, h);
        Flaps(t, 0.05, 5, 0.035, 260, 1500, 0.4, h);
        return t.Peak(-17.5);
    }

    static Tape DieMoth(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Flaps(t, 0.0, 26, 0.042, 180, 1400, 0.7, h);
        Flaps(t, 0.12, 22, 0.061, 300, 2400, 0.4, h);
        Air(t, 0.0, 1.3, 4200, 1500, 0.4, h);
        return t.Peak(-17);
    }

    static Tape IceFlies(Mulberry32 h)
    {
        var t = new Tape(0.5);
        for (int k = 0; k < 3; k++) Glassy(t, 0.02 + 0.045 * k, h.Between(2300.0, 3300.0), 0.10, 0.35);
        Swish(t, 0.0, 0.30, 1900, 5200, 0.5, h);
        return t.Peak(-18.5);
    }

    static Tape IceBreaks(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Burst(t, 0.0, 0.012, 2600, 8800, 0.5, h);
        for (int k = 0; k < 5; k++) Glassy(t, 0.005 + 0.03 * k + h.Between(0.0, 0.02), h.Between(2600.0, 5600.0), 0.07, 0.4 - 0.06 * k);
        return t.Peak(-19);
    }

    static Tape GleanerHums(Mulberry32 h)
    {
        var t = new Tape(2.6);
        double hz = 87.3 * h.Between(0.99, 1.01);
        foreach ((double at, double by, double lasts) in new[] { (0.0, 1.0, 0.7), (0.62, 1.1892, 0.5), (1.02, 1.0, 0.5), (1.42, 0.8909, 1.0) }) Voiced(t, at, lasts, hz * by, 0, (330, 690), 0.8);
        return t.Peak(-24.5);
    }

    static Tape ScytheLifts(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Swish(t, 0.0, 0.5, 260, 1500, 0.5, h);
        Knock(t, 0.18, 1320 * h.Between(0.99, 1.01), 0.42, 0.34, (1, 1, 1), (2.76, 0.5, 0.7), (5.4, 0.22, 0.4));
        return t.Peak(-19);
    }

    static Tape ScytheSweeps(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.36, 700, 3600, 1, h);
        Swish(t, 0.10, 0.34, 2800, 420, 0.7, h);
        Knock(t, 0.06, 1650, 0.24, 0.22, (1, 1, 1), (2.76, 0.5, 0.7));
        return t.Peak(-15.5);
    }

    static Tape GleanerReaps(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Air(t, 0.0, 0.85, 260, 3200, 0.8, h);
        Haunted(t, 0.05, 0.9, 98, 147, 0.5, h);
        Haunted(t, 0.10, 0.85, 147, 220, 0.3, h);
        return t.Peak(-17.5);
    }

    static Tape GleanerTakes(Mulberry32 h)
    {
        // Twice, as hearts do, and something drawn after it.
        var t = new Tape(0.5);
        double hz = 58 * h.Between(0.97, 1.03);
        Knock(t, 0.0, hz, 0.10, 0.9, (1, 1, 1), (2.1, 0.3, 0.5));
        Knock(t, 0.11, hz * 1.16, 0.09, 0.6, (1, 1, 1), (2.1, 0.25, 0.5));
        Air(t, 0.03, 0.34, 700, 2600, 0.14, h);
        return t.Peak(-19);
    }

    static Tape ThreadGoes(Mulberry32 h)
    {
        var t = new Tape(0.62);
        Swish(t, 0.0, 0.18, 700, 3400, 0.7, h);
        Silk(t, 0.02, 0.30, 330, 990, 0.5);
        Knock(t, 0.15, 118 * h.Between(0.96, 1.04), 0.07, 0.8, (1, 1, 1), (2.2, 0.35, 0.5));
        Glassy(t, 0.16, 659, 0.24, 0.22);
        return t.Peak(-17);
    }

    static Tape ThreadParts(Mulberry32 h)
    {
        // A string under load, and what is left of it.
        var t = new Tape(0.6);
        double hz = 520 * h.Between(0.95, 1.05);
        Knock(t, 0.0, hz, 0.05, 1, (1, 1, 1), (2.02, 0.7, 0.7), (3.05, 0.4, 0.5), (5.1, 0.2, 0.3));
        Silk(t, 0.01, 0.34, 980, 240, 0.45);
        for (int k = 0; k < 5; k++) Glassy(t, 0.07 + 0.055 * k, 1318 * Math.Pow(2, -(k * 3 % 7) / 12.0) * h.Between(0.99, 1.01), 0.10, 0.13 - 0.015 * k);
        return t.Peak(-17.5);
    }

    static Tape LifeGoes(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Swish(t, 0.06, 0.5, 380, 2600, 0.5, h);
        for (int k = 0; k < 4; k++) Glassy(t, 0.08 + 0.13 * k * (1 - 0.12 * k), 392 * Math.Pow(2, (k * 5 % 12) / 12.0) * h.Between(0.995, 1.005), 0.20, 0.26 + 0.05 * k);
        Knock(t, 0.60, 74, 0.14, 0.7, (1, 1, 1), (2.0, 0.3, 0.5));
        return t.Peak(-17.5);
    }

    static Tape WraithRushes(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.26, 360, 2600, 1, h);
        Swish(t, 0.20, 0.42, 2600, 300, 0.8, h);
        Haunted(t, 0.0, 0.6, 294, 196, 0.20, h);
        for (int k = 0; k < 6; k++) Burst(t, 0.03 + 0.06 * k, 0.03, 260, 1600, 0.25, h);
        return t.Peak(-16);
    }

    static Tape IceBursts(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0.0, 92, 0.12, 0.8, (1, 1, 1), (2.7, 0.4, 0.5));
        Burst(t, 0.0, 0.05, 900, 7600, 0.8, h);
        for (int k = 0; k < 9; k++) Glassy(t, 0.01 + 0.03 * k + h.Between(0.0, 0.02), h.Between(1800.0, 5200.0), 0.11, 0.42 - 0.035 * k);
        Frost(t, 0.25, 0.5, 8, 0.05, h);
        return t.Peak(-15.5);
    }

    static Tape GhostSighs(Mulberry32 h)
    {
        var t = new Tape(1.7);
        double hz = h.Between(330.0, 400.0);
        Haunted(t, 0.0, 1.5, hz, hz * 0.79, 0.6, h);
        return t.Peak(-24.5);
    }

    static Tape GhostGasps(Mulberry32 h)
    {
        var t = new Tape(0.65);
        Haunted(t, 0.0, 0.5, 300, 560, 0.5, h);
        Air(t, 0.0, 0.45, 500, 3000, 0.6, h);
        return t.Peak(-20);
    }

    static Tape GhostRushes(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Haunted(t, 0.0, 0.8, 620, 262, 0.7, h);
        Swish(t, 0.0, 0.7, 380, 1700, 0.9, h);
        return t.Peak(-17.5);
    }

    static Tape HurtGhost(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Haunted(t, 0.0, 0.34, 520 * h.Between(0.94, 1.06), 330, 0.7, h);
        Swish(t, 0.0, 0.16, 2400, 900, 0.5, h);
        return t.Peak(-18);
    }

    static Tape DieGhost(Mulberry32 h)
    {
        var t = new Tape(2.1);
        Haunted(t, 0.0, 0.9, 440, 349.2, 0.6, h);
        Haunted(t, 0.55, 1.35, 349.2, 523.3, 0.5, h);
        for (int k = 0; k < 5; k++) Ting(t, 0.9 + 0.13 * k, 1046.5 * (1 + 0.25 * k), 0.4, 0.05);
        return t.Peak(-18);
    }

    static Tape SleeperSnores(Mulberry32 h)
    {
        var t = new Tape(2.3);
        for (double u = 0; u < 0.85; u += 0.036) Knock(t, u, 92 * h.Between(0.94, 1.06), 0.030, 0.5 * Math.Sin(Math.PI * (0.05 + 1.05 * u)), (1, 1, 1), (2, 0.8, 0.8), (3, 0.5, 0.7), (5, 0.25, 0.5));
        Air(t, 0.0, 0.9, 200, 900, 0.3, h);
        Haunted(t, 1.15, 0.95, 310, 230, 0.34, h);
        return t.Peak(-24.5);
    }

    static Tape SleeperStarts(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Voiced(t, 0.0, 0.16, 190, 0.5, (520, 1100), 1);
        Voiced(t, 0.18, 0.28, 235, 0.9, (600, 1500), 1);
        Air(t, 0.0, 0.5, 400, 1800, 0.2, h);
        return t.Peak(-19.5);
    }

    static Tape CandleFlares(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Swish(t, 0.0, 0.34, 420, 2100, 0.9, h);
        for (double u = 0; u < 0.3; u += 0.04) Burst(t, 0.06 + u, 0.035, 240, 1700, 0.5 * (1 - u / 0.34), h);
        return t.Peak(-18);
    }

    static Tape LadySobs(Mulberry32 h)
    {
        var t = new Tape(1.9);
        double hz = h.Between(415.0, 470.0);
        for (int k = 0; k < 3; k++) Haunted(t, 0.24 * k, 0.26, hz * (1 - 0.05 * k), hz * (0.86 - 0.05 * k), 0.5, h);
        Haunted(t, 0.86, 0.9, hz * 0.84, hz * 0.63, 0.5, h);
        return t.Peak(-24);
    }

    static Tape LadyDraws(Mulberry32 h)
    {
        var t = new Tape(1.15);
        Air(t, 0.0, 1.0, 420, 3400, 1, h);
        Haunted(t, 0.35, 0.7, 392, 740, 0.28, h);
        return t.Peak(-18);
    }

    static Tape LadyWails(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Haunted(t, 0.0, 1.5, 830.6, 392, 0.8, h);
        Haunted(t, 0.03, 1.5, 987.8, 415.3, 0.55, h);
        Haunted(t, 0.06, 1.6, 622.3, 293.7, 0.45, h);
        Swish(t, 0.0, 0.5, 900, 3600, 0.4, h);
        return t.Peak(-15);
    }

    static Tape HurtLady(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Haunted(t, 0.0, 0.36, 700 * h.Between(0.95, 1.05), 540, 0.7, h);
        Air(t, 0.0, 0.3, 900, 3200, 0.5, h);
        return t.Peak(-18.5);
    }

    static Tape DiggerHums(Mulberry32 h)
    {
        var t = new Tape(1.9);
        double hz = 118 * h.Between(0.97, 1.03);
        for (int k = 0; k < 5; k++) Voiced(t, 0.27 * k + h.Between(0.0, 0.05), 0.22, hz * h.Between(0.86, 1.14), -0.1, (h.Between(360.0, 560.0), h.Between(800.0, 1300.0)), 0.8);
        Haunted(t, 0.0, 1.6, 236, 210, 0.12, h);
        return t.Peak(-24);
    }

    static Tape DiggerGrunts(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Voiced(t, 0.0, 0.32, 126, 0.35, (430, 900), 1);
        Swish(t, 0.1, 0.36, 300, 1200, 0.35, h);
        return t.Peak(-19.5);
    }

    static Tape SpadeLifts(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Voiced(t, 0.0, 0.26, 122, 0.3, (460, 980), 0.7);
        Ting(t, 0.12, 1480, 0.18, 0.16);
        Swish(t, 0.05, 0.42, 260, 1400, 0.5, h);
        return t.Peak(-19.5);
    }

    static Tape SpadeLands(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Burst(t, 0.0, 0.05, 90, 1600, 0.9, h);
        Knock(t, 0.0, 690 * h.Between(0.97, 1.03), 0.26, 0.9, (1, 1, 1), (2.3, 0.6, 0.7), (4.1, 0.35, 0.5), (6.3, 0.16, 0.3));
        return t.Peak(-14.5);
    }

    static Tape SpadeDigs(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Burst(t, 0.0, 0.07, 300, 3600, 0.8, h);
        Ting(t, 0.01, 1750, 0.10, 0.12);
        Burst(t, 0.20, 0.10, 90, 900, 0.9, h);
        Grains(t, 0.34, 0.42, 22, 500, 3400, 0.35, h);
        return t.Peak(-17);
    }

    static Tape HandComes(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Burst(t, 0.0, 0.07, 120, 1900, 0.9, h);
        for (int k = 0; k < 4; k++) Clack(t, 0.03 + 0.035 * k + h.Between(0.0, 0.015), 760 * h.Between(0.8, 1.3), 0.6 - 0.1 * k, h);
        Grains(t, 0.06, 0.34, 12, 700, 3800, 0.25, h);
        return t.Peak(-18);
    }

    static Tape HurtDigger(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Voiced(t, 0.0, 0.24, 138 * h.Between(0.95, 1.06), -0.5, (560, 1050), 1);
        Swish(t, 0.0, 0.16, 2200, 700, 0.4, h);
        return t.Peak(-18);
    }

    static Tape LittleHums(Mulberry32 h)
    {
        var t = new Tape(1.9);
        double hz = 587.3 * h.Between(0.99, 1.01);
        foreach ((double at, double by, double lasts) in new[] { (0.0, 1.0, 0.36), (0.33, 1.2599, 0.36), (0.66, 1.1225, 0.36), (1.0, 1.0, 0.8) }) Haunted(t, at, lasts, hz * by, hz * by, 0.5, h);
        return t.Peak(-24);
    }

    static Tape LittleHushes(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Air(t, 0.0, 0.3, 900, 4200, 0.9, h);
        Haunted(t, 0.05, 0.25, 700, 880, 0.15, h);
        return t.Peak(-22);
    }

    static Tape LittleRuns(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Haunted(t, 0.0, 0.34, 740, 1108, 0.5, h);
        Swish(t, 0.0, 0.30, 700, 2600, 0.5, h);
        return t.Peak(-20);
    }

    static Tape LittleLaughs(Mulberry32 h)
    {
        var t = new Tape(1.2);
        double hz = 880 * h.Between(0.94, 1.06);
        for (int k = 0; k < 7; k++) Haunted(t, 0.115 * k, 0.15, hz * (1.12 - 0.035 * k + 0.05 * (k & 1)), hz * (0.96 - 0.035 * k), 0.6 - 0.04 * k, h);
        return t.Peak(-19);
    }

    static Tape HurtLittle(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Haunted(t, 0.0, 0.28, 1046 * h.Between(0.95, 1.05), 740, 0.8, h);
        return t.Peak(-19);
    }

    static Tape GargoyleGrowls(Mulberry32 h)
    {
        var t = new Tape(1.5);
        Drag(t, 0.0, 1.1, 150, 0.45, h);
        Deep(t, 0.0, 1.25, 62, 52, 0.7);
        return t.Peak(-22.5);
    }

    static Tape GargoyleWakes(Mulberry32 h)
    {
        var t = new Tape(1.7);
        for (int k = 0; k < 7; k++) Clack(t, 0.05 + 0.11 * k + h.Between(0.0, 0.05), h.Between(420.0, 900.0), 0.5 + 0.06 * k, h);
        Drag(t, 0.1, 1.0, 210, 0.7, h);
        Grains(t, 0.45, 1.05, 46, 900, 5200, 0.30, h);
        Deep(t, 0.55, 0.9, 58, 74, 0.5);
        return t.Peak(-15.5);
    }

    static Tape GargoyleGrinds(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Drag(t, 0.0, 0.55, 180, 0.9, h);
        Deep(t, 0.0, 0.6, 70, 56, 0.5);
        return t.Peak(-18);
    }

    static Tape GargoyleFlaps(Mulberry32 h)
    {
        var t = new Tape(0.65);
        Burst(t, 0.0, 0.16, 50, 700, 1, h);
        Swish(t, 0.0, 0.40, 1300, 190, 0.9, h);
        Drag(t, 0.0, 0.20, 320, 0.25, h);
        return t.Peak(-17);
    }

    static Tape GargoyleLands(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Knock(t, 0.0, 74 * h.Between(0.94, 1.06), 0.09, 1, (1, 1, 1), (2.1, 0.5, 0.5));
        Burst(t, 0.0, 0.05, 90, 1300, 0.7, h);
        Grains(t, 0.05, 0.34, 12, 800, 4200, 0.2, h);
        return t.Peak(-17.5);
    }

    static Tape GargoyleSlams(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Knock(t, 0.0, 52, 0.20, 1, (1, 1, 1), (1.9, 0.6, 0.6), (3.3, 0.3, 0.4));
        Burst(t, 0.0, 0.10, 60, 1900, 1, h);
        for (int k = 0; k < 6; k++) Clack(t, 0.07 + 0.06 * k + h.Between(0.0, 0.03), h.Between(380.0, 1000.0), 0.5 - 0.06 * k, h);
        Grains(t, 0.10, 0.85, 40, 600, 4800, 0.30, h);
        return t.Peak(-13);
    }

    static Tape GargoyleShuts(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Drag(t, 0.0, 0.38, 260, 0.8, h);
        Knock(t, 0.36, 128, 0.07, 1, (1, 1, 1), (2.4, 0.6, 0.6), (4.3, 0.3, 0.4));
        Burst(t, 0.36, 0.03, 200, 2600, 0.6, h);
        return t.Peak(-16);
    }

    static Tape GargoyleOpens(Mulberry32 h)
    {
        var t = new Tape(0.95);
        Burst(t, 0.0, 0.06, 150, 3200, 1, h);
        for (int k = 0; k < 5; k++) Clack(t, 0.02 + 0.04 * k, h.Between(500.0, 1100.0), 0.6 - 0.08 * k, h);
        Swish(t, 0.02, 0.42, 300, 1500, 0.8, h);
        Grains(t, 0.1, 0.6, 24, 900, 5000, 0.3, h);
        return t.Peak(-15);
    }

    static Tape HurtGargoyle(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Burst(t, 0.0, 0.008, 1800, 8000, 0.5, h);
        Knock(t, 0.0, 980 * h.Between(0.86, 1.16), 0.045, 1, (1, 1, 1), (1.72, 0.7, 0.7), (3.4, 0.4, 0.5));
        Grains(t, 0.03, 0.22, 7, 1200, 5600, 0.2, h);
        return t.Peak(-16.5);
    }

    static Tape DieGargoyle(Mulberry32 h)
    {
        var t = new Tape(2.1);
        Burst(t, 0.0, 0.12, 70, 2200, 1, h);
        Knock(t, 0.0, 58, 0.22, 1, (1, 1, 1), (2.1, 0.5, 0.5));
        for (int k = 0; k < 16; k++) Knock(t, 0.06 + 0.055 * k + h.Between(0.0, 0.04), h.Between(140.0, 420.0), 0.04, 0.7 * (1 - k / 20.0), (1, 1, 1), (1.8, 0.6, 0.6), (3.6, 0.3, 0.4));
        Grains(t, 0.1, 1.3, 60, 500, 4600, 0.35, h);
        for (int k = 0; k < 4; k++) Clack(t, 1.20 + 0.15 * k * (1 - 0.12 * k), 620, 0.3 - 0.06 * k, h);
        return t.Peak(-13.5);
    }
}
