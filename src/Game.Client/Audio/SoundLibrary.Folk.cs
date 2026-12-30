// How it sounds where people live out in the world (milestone 29, decision 0215; SoundLibrary.cs is the hub): the hermit's kettle, round and thick, and what goes on over it.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfFolk() =>
    [
        new(Cues.KettlePlop, 4, KettlePlop, Stray: 0.8, Most: 2, What: "something falls into the hermit's kettle, and goes under"),
        new(Cues.KettleBoils, 2, KettleBoils, Stray: 0.4, Most: 1, What: "it boils up: bubbles, faster and higher"),
        new(Cues.KettleDone, 2, KettleDone, Stray: 0.3, Most: 1, What: "it is done: one large bubble, and three notes over it"),
        new(Cues.HermitMarks, 2, HermitMarks, Stray: 0.3, Most: 1, What: "a pen on a map: two strokes, and a tap"),
        new(Cues.Sprouts, 4, MushroomSprouts, Stray: 1.6, Most: 4, What: "a mushroom comes up"),
        new(Cues.RookCaws, 3, RookCaws, Stray: 1.0, Most: 2, What: "one of the raven thieves has seen somebody: a caw, out of a mask"),
        new("hurt.rook", 4, HurtRook, Stray: 1.0, Most: 3, What: "a raven thief is struck: a grunt behind a beak"),
        new("die.rook", 3, DieRook, Stray: 0.8, Most: 2, What: "and falls, cloak and all"),
        new("rook.heaves", 2, RookHeaves, Stray: 0.4, Most: 1, What: "a brute lifts its club"),
        new("rook.draws", 2, RookDraws, Stray: 0.5, Most: 1, What: "a captain draws back for a cut: steel along steel"),
        new("bolt.loosed", 3, BoltLoosed, Stray: 0.7, Most: 2, What: "a crossbow: a click, a string, and it is gone"),
        new(Cues.CampBell, 2, CampBell, Stray: 0.2, Most: 1, What: "the alarm bell of a camp, struck fast"),
        new(Cues.FireDies, 1, FireDiesDown, Stray: 0.3, Most: 1, What: "a fire goes out"),
        new(Cues.CageOpens, 1, CageOpens, Stray: 0.3, Most: 1, What: "a bolt drawn, and a door of bars"),
        new(Cues.CageTramples, 3, CageTramples, Stray: 0.6, Most: 3, What: "a beast runs into somebody"),
        new(Cues.Chime(0), 2, static h => Chimed(h, 0), Stray: 0, Most: 3, What: "a crystal of its own colour rings, note 1 of five"),
        new(Cues.Chime(1), 2, static h => Chimed(h, 1), Stray: 0, Most: 3, What: "a crystal of its own colour rings, note 2 of five"),
        new(Cues.Chime(2), 2, static h => Chimed(h, 2), Stray: 0, Most: 3, What: "a crystal of its own colour rings, note 3 of five"),
        new(Cues.Chime(3), 2, static h => Chimed(h, 3), Stray: 0, Most: 3, What: "a crystal of its own colour rings, note 4 of five"),
        new(Cues.Chime(4), 2, static h => Chimed(h, 4), Stray: 0, Most: 3, What: "a crystal of its own colour rings, note 5 of five"),
        new(Cues.ChimeJars, 2, ChimeJars, Stray: 0, Most: 1, What: "the great crystal has heard a wrong note"),
        new(Cues.ChimeAnswers, 2, ChimeAnswers, Stray: 0, Most: 1, What: "it has heard its song, and answers"),
        new(Cues.ChimeOpens, 1, ChimeOpens, Stray: 0, Most: 1, What: "it has heard all of its song, and springs open"),
        new(Cues.Bounce(0), 2, static h => Bounces(h, 0), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 1 of six"),
        new(Cues.Bounce(1), 2, static h => Bounces(h, 1), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 2 of six"),
        new(Cues.Bounce(2), 2, static h => Bounces(h, 2), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 3 of six"),
        new(Cues.Bounce(3), 2, static h => Bounces(h, 3), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 4 of six"),
        new(Cues.Bounce(4), 2, static h => Bounces(h, 4), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 5 of six"),
        new(Cues.Bounce(5), 2, static h => Bounces(h, 5), Stray: 0.15, Most: 2, What: "a bounce cap throws somebody, note 6 of six"),
        new(Cues.Perches, 1, Perches, Stray: 0.2, Most: 1, What: "somebody comes down on top of a great glowcap, and all its dust flies up"),
        new(Cues.ChestHauled, 1, ChestHauled, Stray: 0.2, Most: 1, What: "a chest comes up out of the lake and stands on the shore"),
        new(Cues.BathSoaks, 2, BathSoaks, Stray: 0.3, Most: 1, What: "what is in the water goes over into whoever sits in it"),
        new(Cues.WatcherScrapes, 5, WatcherScrapes, Stray: 1.2, Most: 4, What: "a figure of stone goes a tile over the floor"),
        new(Cues.WatcherStops, 3, WatcherStops, Stray: 1.0, Most: 2, What: "somebody has looked round, and it stands still"),
        new(Cues.WatcherStrikes, 2, WatcherStrikes, Stray: 0.4, Most: 2, What: "it strikes"),
        new(Cues.BellStrikes, 1, BellStrikes, Stray: 0, Most: 1, What: "the great bell, once: one hears it with the feet"),
        new(Cues.BellAnswers, 2, BellAnswers, Stray: 0, Most: 5, What: "what answers it out of the rock: a small clear note, higher or lower by what it is"),
        new(Cues.BellHums, 1, BellHums, Stray: 0, Most: 3, What: "and how it hums on, long after"),
        new(Cues.BeesCome, 2, BeesCome, Stray: 0.3, Most: 1, What: "bees that have been brought a flower: a hum that is glad"),
        new(Cues.CartCrashes, 2, CartCrashes, Stray: 0.2, Most: 1, What: "a cart goes through boards"),
        new(Cues.CartLeaps, 2, CartLeaps, Stray: 0.2, Most: 1, What: "it is off its rails, and there is only the wind"),
        new(Cues.CartLands, 2, CartLands, Stray: 0.2, Most: 1, What: "and down on them again with all its iron"),
        new(Cues.RoofGroans, 4, RoofGroans, Stray: 0.4, Most: 2, What: "it groans in the rock overhead, and grit runs down"),
        new(Cues.RoofStone, 4, RoofStone, Stray: 0.6, Most: 4, What: "a stone off the roof strikes the floor"),
        new(Cues.RoofGives, 2, RoofGives, Stray: 0.2, Most: 2, What: "the roof is giving way"),
        new(Cues.RoofFalls, 1, RoofFalls, Stray: 0, Most: 1, What: "and it is down: a mountain of rock, and then nothing but grit"),
        new(Cues.StoneShakes, 3, StoneShakes, Stray: 0.4, Most: 3, What: "a stone in the water shakes under somebody"),
        new(Cues.StoneSinks, 3, StoneSinks, Stray: 0.4, Most: 3, What: "it goes down"),
        new(Cues.StoneRises, 3, StoneRises, Stray: 0.4, Most: 3, What: "and is up again"),
        new(Cues.ShellSnores, 2, ShellSnores, Stray: 0.2, Most: 1, What: "a hill snores"),
        new(Cues.ShellEats, 2, ShellEats, Stray: 0.3, Most: 1, What: "something very large eats a mushroom"),
        new(Cues.ShellRises, 1, ShellRises, Stray: 0, Most: 1, What: "the old shell gets up, or lies down: it groans, and the ground does"),
        new(Cues.ShellSteps, 3, ShellSteps, Stray: 0.4, Most: 2, What: "a foot like a tree stump comes down"),
        new(Cues.ShellBreaks, 4, ShellBreaks, Stray: 0.6, Most: 3, What: "rock breaks before it"),
        new(Cues.ClimbsUp, 2, ClimbsUp, Stray: 0.3, Most: 1, What: "somebody climbs up over moss, or slides down"),
        new(Cues.ChainRuns, 2, ChainRuns, Stray: 0.2, Most: 1, What: "a chain runs over its drum"),
        new(Cues.DrainOpens, 1, DrainOpens, Stray: 0, Most: 1, What: "a stone comes out of a drain, under water"),
        new(Cues.WaterDrains, 3, WaterDrains, Stray: 0.3, Most: 2, What: "a great deal of water goes down a drain"),
        new(Cues.DrainGulps, 1, DrainGulps, Stray: 0, Most: 1, What: "the last of it goes down"),
        new(Cues.DrainWarns, 1, DrainWarns, Stray: 0, Most: 1, What: "it gurgles down there, and the floor shakes: it is about to come back"),
        new(Cues.WaterRises, 3, WaterRises, Stray: 0.3, Most: 2, What: "the water comes up out of the drain and over the floor"),
        new(Cues.WashedOut, 2, WashedOut, Stray: 0.2, Most: 1, What: "somebody is washed out of it"),
        new(Cues.LidGives, 2, LidGives, Stray: 0.3, Most: 1, What: "a heavy lid gives a little"),
        new(Cues.LanternTaken, 1, LanternTaken, Stray: 0, Most: 1, What: "the lantern of yesterday is taken off its stone, and its light goes out over the hall"),
        new(Cues.LanternBack, 2, LanternBack, Stray: 0.2, Most: 1, What: "it is on its stone again"),
        new(Cues.LanternOut, 1, LanternOut, Stray: 0, Most: 1, What: "its light is out: the evening is over"),
        new(Cues.FeastCheers, 2, FeastCheers, Stray: 0.3, Most: 1, What: "all at the tables lift their cups"),
        new(Cues.Seal(0), 1, static h => Sealed(h, 0), Stray: 0, Most: 1, What: "a fire has run to the chest of five seals, the first of them"),
        new(Cues.Seal(1), 1, static h => Sealed(h, 1), Stray: 0, Most: 1, What: "a fire has run to the chest of five seals, the second of them"),
        new(Cues.Seal(2), 1, static h => Sealed(h, 2), Stray: 0, Most: 1, What: "a fire has run to the chest of five seals, the third of them"),
        new(Cues.Seal(3), 1, static h => Sealed(h, 3), Stray: 0, Most: 1, What: "a fire has run to the chest of five seals, the fourth of them"),
        new(Cues.Seal(4), 1, static h => Sealed(h, 4), Stray: 0, Most: 1, What: "a fire has run to the chest of five seals, the last of them"),
        new(Cues.FireCatches, 2, FireCatches, Stray: 0.2, Most: 2, What: "a bowl of coals catches, and its fire runs off along the floor"),
        new(Cues.EmberSteps, 3, EmberSteps, Stray: 0.5, Most: 3, What: "something steps out of the flames"),
        new(Cues.FiresGather, 1, FiresGather, Stray: 0, Most: 1, What: "the chest draws the fires into itself"),
        new(Cues.VigilOpens, 1, VigilOpens, Stray: 0, Most: 1, What: "and opens"),
        new(Cues.LockTurns(0), 1, static h => LockTurns(h, 0), Stray: 0, Most: 1, What: "a slow lock is turned, once"),
        new(Cues.LockTurns(1), 1, static h => LockTurns(h, 1), Stray: 0, Most: 1, What: "a slow lock is turned, twice"),
        new(Cues.LockTurns(2), 1, static h => LockTurns(h, 2), Stray: 0, Most: 1, What: "a slow lock is turned, three times"),
        new(Cues.LockTurns(3), 1, static h => LockTurns(h, 3), Stray: 0, Most: 1, What: "a slow lock is turned, four times"),
        new(Cues.LockTurns(4), 1, static h => LockTurns(h, 4), Stray: 0, Most: 1, What: "a slow lock is turned, and it opens"),
        new(Cues.WatchLampDies, 2, WatchLampDies, Stray: 0.2, Most: 1, What: "two of the watchers' lamps go out"),
        new(Cues.WatchersWake, 1, WatchersWake, Stray: 0.2, Most: 1, What: "the chest is open, and all of them know it"),
        new(Cues.GulpWakes, 2, GulpWakes, Stray: 0.4, Most: 1, What: "a very large slime is struck, and wakes"),
        new(Cues.GulpBulges, 3, GulpBulges, Stray: 0.6, Most: 1, What: "it swells, for it is about to spit"),
        new(Cues.GulpSpits, 3, GulpSpits, Stray: 0.7, Most: 2, What: "and spits"),
        new(Cues.GulpSplats, 4, GulpSplats, Stray: 1.0, Most: 3, What: "what it spat comes down"),
        new(Cues.GulpLeaps, 2, GulpLeaps, Stray: 0.4, Most: 1, What: "a very large slime leaps"),
        new(Cues.GulpSwallows, 2, GulpSwallows, Stray: 0.3, Most: 1, What: "it comes down over somebody, who is inside it"),
        new(Cues.GulpTugs, 3, GulpTugs, Stray: 0.6, Most: 1, What: "somebody inside it pulls at what hangs there"),
        new(Cues.GulpSwells, 2, GulpSwells, Stray: 0.3, Most: 1, What: "it draws itself up"),
        new(Cues.GulpSlams, 2, GulpSlams, Stray: 0.4, Most: 1, What: "and comes down, all of it"),
        new(Cues.GulpBursts, 1, GulpBursts, Stray: 0.2, Most: 1, What: "it bursts, and everything it had for supper comes out"),
        new("gulp.snores", 3, GulpSnores, Stray: 0.7, Most: 1, What: "it sleeps: a bubble that comes up and goes (heard of itself)"),
        new("kettle.simmers", 5, KettleSimmers, Stray: 1.2, Most: 1, What: "a kettle over its embers (heard of itself)"),
    ];

    // A bubble: a drop that goes up as it opens.
    static void Bubble(Tape t, double at, double hz, double loud, Mulberry32 h)
    {
        for (int n = 0; n < 5; n++) Knock(t, at + 0.010 * n, hz * (1 + 0.17 * n) * h.Between(0.98, 1.02), 0.022, loud * (1 - 0.13 * n));
    }

    static Tape KettlePlop(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Swish(t, 0.0, 0.12, 900, 380, 0.4, h);
        Knock(t, 0.02, 190 * h.Between(0.94, 1.06), 0.07, 0.8);
        for (int k = 0; k < 3; k++) Bubble(t, 0.13 + 0.12 * k + h.Between(0.0, 0.04), h.Between(260.0, 380.0) * (1 + 0.12 * k), 0.42 - 0.1 * k, h);
        return t.Peak(-17);
    }

    static Tape KettleBoils(Mulberry32 h)
    {
        var t = new Tape(2.5);
        double at = 0.03;
        for (int k = 0; at < 2.2; k++, at += h.Between(0.05, 0.13) * (1.3 - at * 0.35)) Bubble(t, at, (210 + 95 * at) * h.Between(0.85, 1.25), 0.24 + 0.1 * at, h);
        Swish(t, 0.1, 2.2, 340, 1500, 0.16, h);
        return t.Peak(-19);
    }

    static Tape KettleDone(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Bubble(t, 0.0, 150, 0.9, h);
        double[] over = [659.3, 830.6, 987.8];
        for (int k = 0; k < 3; k++) Ting(t, 0.12 + 0.1 * k, over[k], 0.5, 0.3);
        return t.Peak(-17.5);
    }

    static Tape HermitMarks(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0.0, 0.14, 2600, 3600, 0.34, h);
        Swish(t, 0.2, 0.12, 3400, 2500, 0.34, h);
        Knock(t, 0.42, 620, 0.03, 0.5, Wooden);
        return t.Peak(-22);
    }

    static Tape MushroomSprouts(Mulberry32 h)
    {
        var t = new Tape(0.25);
        for (int n = 0; n < 4; n++) Knock(t, 0.012 * n, (320 + 40 * h.Below(4)) * (1 + 0.22 * n), 0.024, 0.6 - 0.1 * n);
        return t.Peak(-21);
    }

    // The five notes of the singing stones, and what the great one makes of them: any of them after any other sounds well.
    static readonly double[] chimeHz = [392.0, 523.3, 659.3, 784.0, 1046.5];

    static void Glassy(Tape t, double at, double hz, double lasts, double gain)
    {
        Knock(t, at, hz, lasts, gain);
        Knock(t, at, hz * 1.003, lasts, gain * 0.5);
        Knock(t, at, hz * 2.0, lasts * 0.6, gain * 0.34);
        Knock(t, at, hz * 3.01, lasts * 0.35, gain * 0.16);
        Knock(t, at, hz * 5.43, lasts * 0.12, gain * 0.10);
    }

    static Tape Chimed(Mulberry32 h, int n)
    {
        var t = new Tape(2.0);
        Burst(t, 0, 0.012, 2500, 8000, 0.22, h);
        Glassy(t, 0.0, chimeHz[n], 0.95 - 0.09 * n, 0.8);
        Glassy(t, 0.03, chimeHz[n] / 2, 0.8, 0.14);
        return t.Peak(-14);
    }

    static Tape ChimeJars(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Burst(t, 0, 0.05, 1200, 6000, 0.5, h);
        foreach (double hz in (ReadOnlySpan<double>)[196.0, 207.7, 277.2, 293.7]) Glassy(t, h.Between(0.0, 0.03), hz, 0.42, 0.42);
        for (int k = 0; k < 7; k++) Ting(t, 0.08 + h.Between(0.0, 0.5), h.Between(1400.0, 3600.0), 0.12, 0.12);
        return t.Peak(-13);
    }

    static Tape ChimeAnswers(Mulberry32 h)
    {
        var t = new Tape(2.2);
        for (int k = 0; k < 5; k++) Glassy(t, 0.09 * k, chimeHz[k], 0.8, 0.42);
        Glassy(t, 0.5, 1318.5, 0.9, 0.36);
        for (int k = 0; k < 8; k++) Ting(t, 0.5 + h.Between(0.0, 0.8), h.Between(2000.0, 4200.0), 0.25, 0.05);
        return t.Peak(-14);
    }

    static Tape ChimeOpens(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 15; k++) Glassy(t, 1.55 * (1 - Math.Exp(-k * 0.13)) / (1 - Math.Exp(-15 * 0.13)), chimeHz[k % 5] * (k >= 10 ? 2 : 1), 0.45, 0.24 + 0.02 * k);
        Swish(t, 0.1, 1.8, 500, 4200, 0.16, h);
        foreach (double hz in (ReadOnlySpan<double>)[261.6, 392.0, 523.3, 659.3, 1046.5]) Glassy(t, 1.72, hz, 0.9, 0.5);
        return t.Peak(-12);
    }

    // Something springy gives and flings: a low push, a note that slides up into its place, and what is left of it swinging.
    static Tape Bounces(Mulberry32 h, int n)
    {
        ReadOnlySpan<double> scale = [261.6, 293.7, 329.6, 392.0, 440.0, 523.3];
        var t = new Tape(1.0);
        Knock(t, 0.0, 108, 0.06, 0.8);
        for (int k = 0; k < 7; k++) Knock(t, 0.010 * k, scale[n] * (0.62 + 0.065 * k), 0.05, 0.30);
        Knock(t, 0.07, scale[n], 0.20, 0.8);
        Ting(t, 0.07, scale[n] * 2, 0.5, 0.26);
        Swish(t, 0.02, 0.24, 500, 1700, 0.16, h);
        return t.Peak(-15);
    }

    static Tape Perches(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Knock(t, 0.0, 92, 0.18, 0.9);
        double[] notes = [392.0, 523.3, 659.3, 784.0, 1046.5, 1318.5];
        for (int n = 0; n < notes.Length; n++) Ting(t, 0.08 + 0.09 * n, notes[n], 1.1, 0.30);
        for (int k = 0; k < 14; k++) Ting(t, 0.4 + h.Between(0.0, 1.1), h.Between(1500.0, 3000.0), 0.4, 0.06);
        Swish(t, 0.02, 0.9, 2600, 700, 0.22, h);
        return t.Peak(-13);
    }

    static Tape ChestHauled(Mulberry32 h)
    {
        var t = new Tape(2.2);
        Swish(t, 0.0, 0.5, 1800, 500, 0.6, h);
        Knock(t, 0.30, 84, 0.20, 1.0);
        Knock(t, 0.33, 170, 0.09, 0.6);
        for (int k = 0; k < 12; k++) Bubble(t, 0.3 + h.Between(0.0, 1.2), h.Between(420.0, 900.0), 0.12, h);
        double[] notes = [523.3, 659.3, 784.0, 1046.5];
        for (int n = 0; n < notes.Length; n++) Ting(t, 0.55 + 0.11 * n, notes[n], 0.9, 0.26);
        return t.Peak(-13);
    }

    static Tape BathSoaks(Mulberry32 h)
    {
        var t = new Tape(2.0);
        double[] notes = [392.0, 493.9, 587.3, 784.0];
        for (int n = 0; n < notes.Length; n++) Ting(t, 0.13 * n, notes[n], 1.0, 0.34);
        for (int k = 0; k < 7; k++) Bubble(t, 0.05 + h.Between(0.0, 0.9), h.Between(300.0, 620.0), 0.14, h);
        return t.Peak(-19);
    }

    // Stone dragged over stone: a grinding, low and rough, that catches now and then.
    static void Grinds(Tape t, double at, double lasts, double loud, Mulberry32 h)
    {
        int many = (int)(lasts / 0.012);
        for (int k = 0; k < many; k++)
        {
            double u = k / (double)many, swell = Math.Sin(Math.PI * Math.Pow(u, 0.6));
            Knock(t, at + 0.012 * k + h.Between(0.0, 0.004), h.Between(88.0, 210.0), 0.020, loud * swell * h.Between(0.25, 0.75));
        }
        Swish(t, at, lasts, 420, 300, loud * 0.34, h);
    }

    static Tape WatcherScrapes(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Grinds(t, 0.0, h.Between(0.30, 0.38), 0.7, h);
        Knock(t, 0.36, 104 * h.Between(0.94, 1.06), 0.06, 0.5);
        return t.Peak(-21);
    }

    static Tape WatcherStops(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Knock(t, 0.0, 132 * h.Between(0.94, 1.06), 0.07, 0.9);
        Knock(t, 0.05, 196 * h.Between(0.94, 1.06), 0.04, 0.4);
        Grains(t, 0.04, 0.16, 5, 1800, 3200, 0.12, h);
        return t.Peak(-19);
    }

    static Tape WatcherStrikes(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0.0, 0.10, 700, 1500, 0.4, h);
        Knock(t, 0.08, 62, 0.20, 1.0);
        Knock(t, 0.09, 148, 0.08, 0.7);
        Grains(t, 0.12, 0.34, 9, 1500, 2900, 0.16, h);
        return t.Peak(-13);
    }

    // Bronze as tall as somebody: its deep hum under it, and over that what a bell has, each part dying away the sooner the higher it is.
    static readonly (double Hz, double Lasts, double Gain)[] bronze = [(49, 2.4, 0.55), (98, 2.4, 1.0), (117.5, 2.1, 0.62), (147, 1.7, 0.34), (196, 1.6, 0.52), (247, 1.0, 0.24), (294, 0.8, 0.22), (394, 0.6, 0.16), (529, 0.4, 0.10)];

    static Tape BellStrikes(Mulberry32 h)
    {
        var t = new Tape(2.5);
        Knock(t, 0, 84, 0.05, 0.5);
        Burst(t, 0, 0.03, 900, 3800, 0.18, h);
        foreach ((double hz, double lasts, double gain) in bronze)
        {
            Ting(t, 0, hz, lasts, gain);
            Ting(t, 0, hz * 1.004, lasts, 0.5 * gain);
        }
        return t.Peak(-8);
    }

    static Tape BellAnswers(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Ting(t, 0, 784, 1.1, 0.6);
        Ting(t, 0.004, 1568, 0.6, 0.22);
        Ting(t, 0.05, 1176, 0.8, 0.16);
        return t.Peak(-20);
    }

    static Tape BellHums(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 9; k++)
        {
            double at = 0.22 * k, much = Math.Sin(Math.PI * (k + 1) / 11);
            Ting(t, at, 49, 0.7, 0.8 * much);
            Ting(t, at + 0.05, 98, 0.6, 0.7 * much);
            Ting(t, at + 0.09, 117.5, 0.5, 0.3 * much);
        }
        return t.Peak(-18);
    }

    // Four of them, each on a note of its own, that come nearer and settle.
    static Tape BeesCome(Mulberry32 h)
    {
        var t = new Tape(1.7);
        for (int bee = 0; bee < 4; bee++)
        {
            double hz = new[] { 196.0, 246.9, 293.7, 392.0 }[bee], from = 0.12 * bee;
            for (int k = 0; k < 22; k++) Ting(t, from + 0.062 * k + h.Between(0.0, 0.01), hz * (1 + 0.012 * Math.Sin(k * 1.3 + bee)), 0.11, 0.15 * Math.Sin(Math.PI * (k + 1) / 24));
        }
        return t.Peak(-19);
    }

    static Tape CartCrashes(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Knock(t, 0, 96, 0.14, 1.0);
        Burst(t, 0, 0.12, 500, 4800, 0.8, h);
        for (int k = 0; k < 15; k++) Knock(t, 0.02 + h.Between(0.0, 0.7), h.Between(240.0, 900.0), 0.05, h.Between(0.16, 0.5));
        Grains(t, 0.02, 0.6, 30, 1500, 6000, 0.24, h);
        return t.Peak(-9);
    }

    static Tape CartLeaps(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 180, 0.05, 0.5);
        Ting(t, 0.01, 840, 0.3, 0.16);
        Swish(t, 0.02, 0.65, 260, 900, 0.6, h);
        return t.Peak(-17);
    }

    static Tape CartLands(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 74, 0.2, 1.0);
        for (int k = 0; k < 4; k++) Ting(t, 0.012 * k, 520 + 210 * k, 0.4, 0.3 - 0.05 * k);
        Knock(t, 0.09, 120, 0.1, 0.6);
        Grains(t, 0.02, 0.5, 18, 2200, 7000, 0.18, h);
        return t.Peak(-10);
    }

    // Wood would creak; rock is lower, in jerks, and it does not sing.
    static Tape RoofGroans(Mulberry32 h)
    {
        var t = new Tape(1.9);
        double at = 0;
        for (int k = 0; k < 13; k++)
        {
            Knock(t, at, h.Between(44.0, 62.0) + 2 * k, 0.16, 0.5 + 0.03 * k);
            at += h.Between(0.05, 0.15);
        }
        Swish(t, 0.0, 1.5, 120, 90, 0.6, h);
        Grains(t, 0.5, 1.3, 40, 900, 4200, 0.16, h);
        return t.Peak(-13);
    }

    static Tape RoofStone(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, h.Between(88.0, 118.0), 0.13, 0.9);
        Burst(t, 0, 0.06, 300, 2600, 0.5, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.10 + 0.07 * k + h.Between(0.0, 0.03), h.Between(260.0, 480.0), 0.04, 0.28 - 0.05 * k);
        Grains(t, 0.04, 0.5, 16, 1200, 5200, 0.14, h);
        return t.Peak(-14);
    }

    static Tape RoofGives(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Swish(t, 0, 2.2, 70, 130, 0.9, h);
        for (int k = 0; k < 22; k++) Knock(t, 0.1 * k + h.Between(0.0, 0.05), h.Between(38.0, 74.0), 0.14, h.Between(0.3, 0.7));
        Grains(t, 0, 2.1, 70, 700, 3600, 0.15, h);
        return t.Peak(-12);
    }

    static Tape RoofFalls(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 9; k++) Knock(t, 0.05 * k + h.Between(0.0, 0.03), h.Between(34.0, 60.0), 0.34, 1.0 - 0.06 * k);
        Burst(t, 0, 0.3, 90, 1500, 0.7, h);
        Swish(t, 0, 1.4, 420, 60, 1.0, h);
        for (int k = 0; k < 18; k++) Knock(t, 0.35 + h.Between(0.0, 1.2), h.Between(70.0, 220.0), 0.08, h.Between(0.12, 0.36));
        Grains(t, 0.3, 2.0, 90, 900, 5200, 0.15, h);
        return t.Peak(-8);
    }

    static Tape StoneShakes(Mulberry32 h)
    {
        var t = new Tape(0.7);
        for (int k = 0; k < 9; k++) Knock(t, 0.055 * k, h.Between(170.0, 260.0) + 12 * k, 0.05, 0.30 + 0.04 * k);
        Grains(t, 0, 0.5, 14, 600, 2400, 0.14, h);
        return t.Peak(-18);
    }

    static Tape StoneSinks(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, h.Between(82.0, 96.0), 0.22, 0.8);
        Swish(t, 0.02, 0.7, 900, 240, 0.5, h);
        for (int k = 0; k < 10; k++) Bubble(t, 0.1 + h.Between(0.0, 0.7), h.Between(180.0, 640.0), 0.3, h);
        return t.Peak(-16);
    }

    static Tape StoneRises(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 6; k++) Bubble(t, 0.05 * k, 220 + 60 * k, 0.32, h);
        Knock(t, 0.34, h.Between(130.0, 150.0), 0.12, 0.6);
        Swish(t, 0.1, 0.5, 300, 1100, 0.3, h);
        return t.Peak(-20);
    }

    // In, slowly, and out again with a rattle low in the throat.
    static Tape ShellSnores(Mulberry32 h)
    {
        var t = new Tape(2.5);
        Swish(t, 0, 1.0, 110, 260, 0.35, h);
        for (int k = 0; k < 16; k++) Knock(t, 1.02 + 0.072 * k, 66 - 0.8 * k, 0.06, 0.55 * Math.Sin(Math.PI * (k + 1) / 17));
        Swish(t, 1.1, 1.2, 240, 90, 0.4, h);
        return t.Peak(-19);
    }

    static Tape ShellEats(Mulberry32 h)
    {
        var t = new Tape(1.3);
        for (int bite = 0; bite < 4; bite++)
        {
            double at = 0.06 + 0.28 * bite;
            Grains(t, at, 0.11, 12, 500, 2100, 0.30, h);
            Knock(t, at, h.Between(120.0, 170.0), 0.09, 0.6);
        }
        return t.Peak(-15);
    }

    static Tape ShellRises(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 26; k++) Knock(t, 0.05 + 0.055 * k, 58 + 1.5 * k + 9 * Math.Sin(k * 0.4), 0.10, 0.5 * Math.Sin(Math.PI * (k + 1) / 27));
        for (int k = 0; k < 9; k++) Knock(t, h.Between(0.1, 1.9), h.Between(40.0, 64.0), 0.4, 0.55);
        Grains(t, 0.1, 2.0, 60, 240, 1700, 0.18, h);
        Swish(t, 0.2, 1.8, 90, 240, 0.4, h);
        return t.Peak(-12);
    }

    static Tape ShellSteps(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, h.Between(48.0, 56.0), 0.26, 1.0);
        Knock(t, 0.01, h.Between(96.0, 120.0), 0.10, 0.5);
        Grains(t, 0.03, 0.22, 9, 300, 1300, 0.14, h);
        return t.Peak(-15);
    }

    static Tape ShellBreaks(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, h.Between(82.0, 118.0), 0.16, 0.8);
        for (int k = 0; k < 7; k++) Knock(t, 0.02 + h.Between(0.0, 0.34), h.Between(180.0, 620.0), 0.05, 0.42);
        Grains(t, 0.0, 0.5, 26, 500, 3200, 0.22, h);
        return t.Peak(-16);
    }

    static Tape ClimbsUp(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0, 0.5, 900, 2200, 0.4, h);
        Grains(t, 0.05, 0.45, 20, 1200, 4200, 0.12, h);
        Knock(t, 0.42, 150, 0.1, 0.5);
        return t.Peak(-18);
    }

    static Tape ChainRuns(Mulberry32 h)
    {
        var t = new Tape(0.95);
        for (int k = 0; k < 13; k++) Knock(t, 0.05 * k + h.Between(0.0, 0.012), h.Between(900.0, 1900.0), 0.035, 0.42 - 0.012 * k);
        for (int k = 0; k < 5; k++) Knock(t, 0.12 * k, h.Between(150.0, 230.0), 0.09, 0.35);
        Knock(t, 0.66, 120, 0.22, 0.8);
        return t.Peak(-13);
    }

    static Tape DrainOpens(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Knock(t, 0, 74, 0.5, 1.0);
        Knock(t, 0.02, 180, 0.2, 0.5);
        Swish(t, 0.1, 1.5, 160, 900, 0.5, h);
        for (int k = 0; k < 16; k++) Bubble(t, 0.15 + h.Between(0.0, 1.3), h.Between(160.0, 620.0), 0.35, h);
        return t.Peak(-12);
    }

    // It goes down in gulps, one over the other.
    static Tape WaterDrains(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Swish(t, 0, 1.6, 500, 760, 0.36, h);
        for (int k = 0; k < 22; k++) Bubble(t, h.Between(0.0, 1.45), h.Between(120.0, 480.0), 0.32, h);
        for (int k = 0; k < 5; k++) Knock(t, 0.3 * k + h.Between(0.0, 0.1), h.Between(80.0, 130.0), 0.14, 0.4);
        return t.Peak(-14);
    }

    static Tape DrainGulps(Mulberry32 h)
    {
        var t = new Tape(2.0);
        double at = 0;
        for (int k = 0; k < 7; k++)
        {
            Bubble(t, at, 150 + 46 * k, 0.8 - 0.07 * k, h);
            Bubble(t, at + 0.05, 240 + 70 * k, 0.5 - 0.05 * k, h);
            at += 0.22 - 0.012 * k;
        }
        Swish(t, 0.2, 1.3, 900, 240, 0.25, h);
        return t.Peak(-12);
    }

    static Tape DrainWarns(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 11; k++) Knock(t, 0.17 * k, 48 + 3 * k, 0.4, 0.5 + 0.03 * k);
        for (int k = 0; k < 14; k++) Bubble(t, 0.5 + h.Between(0.0, 1.7), h.Between(110.0, 330.0), 0.4, h);
        Grains(t, 0.2, 2.0, 26, 300, 1100, 0.2, h);
        return t.Peak(-13);
    }

    static Tape WaterRises(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Swish(t, 0, 1.6, 240, 1300, 0.55, h);
        for (int k = 0; k < 14; k++) Bubble(t, h.Between(0.0, 1.4), h.Between(260.0, 900.0), 0.22, h);
        return t.Peak(-13);
    }

    static Tape WashedOut(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Knock(t, 0, 96, 0.3, 0.9);
        Swish(t, 0, 1.0, 1800, 300, 0.9, h);
        for (int k = 0; k < 20; k++) Bubble(t, 0.1 + h.Between(0.0, 1.0), h.Between(400.0, 1600.0), 0.22, h);
        return t.Peak(-11);
    }

    static Tape LidGives(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 9; k++) Knock(t, 0.034 * k + h.Between(0.0, 0.02), 210 + 26 * k, 0.05, 0.4);
        Knock(t, 0.36, 110, 0.18, 0.8);
        for (int k = 0; k < 5; k++) Bubble(t, 0.3 + h.Between(0.0, 0.3), h.Between(300.0, 700.0), 0.2, h);
        return t.Peak(-14);
    }

    // Something opens that has been shut for a hundred years: a breath, and high notes one over the other.
    static Tape LanternTaken(Mulberry32 h)
    {
        var t = new Tape(2.5);
        Swish(t, 0.0, 1.5, 300, 3000, 0.34, h);
        double[] notes = [392.0, 493.9, 587.3, 784.0, 987.8, 1174.7, 1568.0];
        for (int n = 0; n < notes.Length; n++) Glassy(t, 0.10 + 0.13 * n, notes[n], 1.0, 0.30);
        for (int k = 0; k < 12; k++) Ting(t, 0.5 + h.Between(0.0, 1.4), h.Between(1800.0, 4200.0), 0.3, 0.05);
        return t.Peak(-13);
    }

    static Tape LanternBack(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Knock(t, 0, 340, 0.07, 0.6);
        Knock(t, 0.01, 910, 0.10, 0.3);
        Swish(t, 0.05, 0.7, 2400, 340, 0.4, h);
        return t.Peak(-16);
    }

    // The same notes the other way, and nothing after them.
    static Tape LanternOut(Mulberry32 h)
    {
        var t = new Tape(2.5);
        double[] notes = [1174.7, 987.8, 784.0, 587.3, 493.9, 392.0];
        for (int n = 0; n < notes.Length; n++) Glassy(t, 0.17 * n, notes[n], 0.8 + 0.1 * n, 0.34 - 0.03 * n);
        Swish(t, 0.6, 1.4, 1400, 160, 0.3, h);
        Knock(t, 1.1, 98, 0.8, 0.5);
        return t.Peak(-14);
    }

    static Tape FeastCheers(Mulberry32 h)
    {
        var t = new Tape(1.9);
        for (int k = 0; k < 9; k++) Ting(t, 0.04 * k + h.Between(0.0, 0.12), h.Between(1500.0, 3300.0), 0.22, 0.3);
        for (int v = 0; v < 7; v++)
        {
            double at = h.Between(0.05, 0.35), hz = h.Between(170.0, 420.0);
            for (int k = 0; k < 10; k++) Knock(t, at + 0.055 * k, hz * (1 + 0.10 * Math.Sin(k * 0.5)), 0.07, 0.24 * (1 - k * 0.07));
        }
        return t.Peak(-15);
    }

    // A great bell struck low and near, a step higher with each of the five.
    static Tape Sealed(Mulberry32 h, int n)
    {
        ReadOnlySpan<double> steps = [146.8, 174.6, 196.0, 233.1, 293.7];
        var t = new Tape(2.3);
        double hz = steps[n];
        Knock(t, 0, hz / 2, 0.9, 0.7);
        Knock(t, 0, hz, 1.0, 0.6);
        Knock(t, 0, hz * 1.19, 0.6, 0.24);
        Knock(t, 0, hz * 2.01, 0.55, 0.3);
        Knock(t, 0, hz * 3.02, 0.3, 0.16);
        Knock(t, 0, hz * 4.6, 0.12, 0.12);
        Burst(t, 0, 0.09, 200, 1400, 0.35, h);
        return t.Peak(-12);
    }

    static Tape FireCatches(Mulberry32 h)
    {
        var t = new Tape(1.7);
        Swish(t, 0.0, 0.5, 180, 1100, 0.9, h);
        Burst(t, 0.04, 0.2, 90, 520, 0.8, h);
        Swish(t, 0.45, 0.9, 900, 420, 0.35, h);
        Grains(t, 0.1, 1.4, 40, 1400, 5200, 0.16, h);
        return t.Peak(-12);
    }

    static Tape EmberSteps(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0.0, 0.26, 260, 1700, 0.7, h);
        Knock(t, 0.05, 84, 0.16, 0.8);
        Grains(t, 0.08, 0.7, 22, 1200, 4600, 0.2, h);
        return t.Peak(-14);
    }

    static Tape FiresGather(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Swish(t, 0.0, 1.9, 160, 2600, 0.6, h);
        for (int k = 0; k < 16; k++) Knock(t, 0.1 * k, 98 * Math.Pow(1.075, k), 0.14, 0.22 + 0.02 * k);
        return t.Peak(-13);
    }

    static Tape VigilOpens(Mulberry32 h)
    {
        var t = new Tape(2.5);
        Knock(t, 0, 73.4, 0.7, 0.9);
        Burst(t, 0, 0.16, 120, 900, 0.6, h);
        double[] notes = [293.7, 370.0, 440.0, 587.3, 740.0, 880.0];
        for (int n = 0; n < notes.Length; n++) Glassy(t, 0.05 + 0.07 * n, notes[n], 0.9, 0.34);
        Grains(t, 0.2, 1.6, 30, 2000, 6000, 0.12, h);
        return t.Peak(-11);
    }

    // Old wards that give one after another, each a little higher; the last of them falls.
    static Tape LockTurns(Mulberry32 h, int n)
    {
        var t = new Tape(0.95);
        for (int k = 0; k < 6; k++)
        {
            double at = 0.055 * k;
            Burst(t, at, 0.012, 1600, 5200, 0.3, h);
            Knock(t, at, 520 + 70 * n + 24 * k, 0.03, 0.35);
        }
        Knock(t, 0.36, 150 + 14 * n, 0.12, 0.9);
        Knock(t, 0.36, 610 + 80 * n, 0.08, 0.5);
        Burst(t, 0.36, 0.05, 600, 2600, 0.45, h);
        if (n == 4)
        {
            Knock(t, 0.47, 96, 0.2, 1.0);
            Knock(t, 0.47, 392, 0.24, 0.4);
            Knock(t, 0.47, 588, 0.2, 0.3);
        }
        return t.Peak(-15);
    }

    // A flame that goes: a breath, and something low.
    static Tape WatchLampDies(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Swish(t, 0.0, 0.42, 1500, 260, 0.6, h);
        Knock(t, 0.06, 62, 0.42, 0.7);
        Burst(t, 0.0, 0.05, 400, 1800, 0.3, h);
        return t.Peak(-16);
    }

    static Tape WatchersWake(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Hum(t, 0.0, 2.0, 58, 0.5, h);
        Hum(t, 0.1, 1.8, 87, 0.26, h);
        for (int k = 0; k < 6; k++) Grinds(t, 0.30 + 0.17 * k, 0.24, 0.34, h);
        return t.Peak(-16);
    }

    // Something large and wet moves in itself: low bubbles, that go up or down.
    static void Gurgle(Tape t, double at, double lasts, double from, double to, double loud, Mulberry32 h)
    {
        int many = (int)(lasts / 0.045);
        for (int k = 0; k < many; k++)
        {
            double u = k / (double)many, hz = (from + (to - from) * u) * h.Between(0.9, 1.1);
            Bubble(t, at + 0.045 * k, hz, loud * (0.6 + 0.4 * Math.Sin(Math.PI * u)), h);
        }
    }

    static Tape GulpWakes(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Knock(t, 0.0, 74, 0.22, 0.9);
        Gurgle(t, 0.04, 0.8, 90, 230, 0.5, h);
        Swish(t, 0.0, 0.3, 500, 260, 0.3, h);
        return t.Peak(-15);
    }

    static Tape GulpBulges(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Gurgle(t, 0.0, 0.7, 110, 320, 0.45, h);
        return t.Peak(-20);
    }

    static Tape GulpSpits(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0.0, 130 * h.Between(0.94, 1.06), 0.09, 0.9);
        for (int n = 0; n < 4; n++) Knock(t, 0.012 * n, 210 + 90 * n, 0.04, 0.5 - 0.1 * n);
        Swish(t, 0.0, 0.24, 1500, 500, 0.5, h);
        return t.Peak(-16);
    }

    static Tape GulpSplats(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 165 * h.Between(0.9, 1.1), 0.06, 0.7);
        Swish(t, 0.0, 0.18, 2200, 600, 0.45, h);
        Bubble(t, 0.07, 300 * h.Between(0.9, 1.1), 0.3, h);
        return t.Peak(-18);
    }

    // It lets go of the floor, wetly, and is up.
    static Tape GulpLeaps(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 9; k++) Knock(t, 0.016 * k, 88 + 17 * k + h.Between(-4.0, 4.0), 0.07, 0.4);
        Burst(t, 0.02, 0.12, 500, 2400, 0.35, h);
        Swish(t, 0.08, 0.42, 420, 1300, 0.30, h);
        return t.Peak(-12);
    }

    // A gulp: something goes under, and bubbles come up.
    static Tape GulpSwallows(Mulberry32 h)
    {
        var t = new Tape(1.4);
        for (int k = 0; k < 14; k++) Knock(t, 0.02 * k, 250 - 13 * k, 0.09, 0.5);
        Burst(t, 0.0, 0.2, 180, 900, 0.5, h);
        for (int k = 0; k < 9; k++) Bubble(t, 0.36 + h.Between(0.0, 0.8), h.Between(220.0, 560.0), 0.35, h);
        return t.Peak(-11);
    }

    static Tape GulpTugs(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Burst(t, 0.0, 0.16, 240, 1500, 0.4, h);
        for (int k = 0; k < 5; k++) Knock(t, 0.05 + 0.022 * k, 150 + 30 * k, 0.06, 0.45);
        Bubble(t, 0.22, h.Between(260.0, 420.0), 0.4, h);
        return t.Peak(-14);
    }

    static Tape GulpSwells(Mulberry32 h)
    {
        var t = new Tape(1.6);
        Gurgle(t, 0.0, 1.2, 70, 300, 0.5, h);
        Swish(t, 0.1, 1.1, 220, 760, 0.22, h);
        return t.Peak(-18);
    }

    static Tape GulpSlams(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Knock(t, 0.0, 52, 0.30, 1.0);
        Knock(t, 0.01, 96, 0.14, 0.6);
        Swish(t, 0.0, 0.34, 1300, 240, 0.5, h);
        Gurgle(t, 0.12, 0.5, 210, 100, 0.26, h);
        return t.Peak(-12);
    }

    static Tape GulpBursts(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Knock(t, 0.0, 60, 0.34, 1.0);
        for (int n = 0; n < 8; n++) Knock(t, 0.008 * n, 150 + 80 * n, 0.05, 0.6 - 0.06 * n);
        Swish(t, 0.0, 0.5, 2600, 300, 0.7, h);
        for (int k = 0; k < 16; k++) Bubble(t, 0.12 + h.Between(0.0, 1.3), h.Between(180.0, 520.0), 0.3, h);
        for (int k = 0; k < 7; k++) Ting(t, 0.3 + h.Between(0.0, 0.8), h.Between(1700.0, 2600.0), 0.3, 0.16);
        return t.Peak(-11);
    }

    static Tape GulpSnores(Mulberry32 h)
    {
        var t = new Tape(2.0);
        for (int n = 0; n < 12; n++) Knock(t, 0.06 * n, 96 + 6 * n, 0.07, 0.26 + 0.02 * n);
        Bubble(t, 0.95, 150 * h.Between(0.92, 1.08), 0.6, h);
        Swish(t, 1.05, 0.7, 420, 240, 0.12, h);
        return t.Peak(-24);
    }

    // A caw: a rough voice that opens, is held and falls, twice.
    static Tape RookCaws(Mulberry32 h)
    {
        var t = new Tape(0.95);
        double hz = 430 * h.Between(0.92, 1.08);
        for (int k = 0; k < 2; k++)
        {
            double at = 0.34 * k;
            for (int n = 0; n < 9; n++) Knock(t, at + 0.024 * n, hz * (1.12 - 0.035 * n) * (n % 2 == 0 ? 1 : 0.94), 0.030, 0.62 - 0.03 * n, (1, 1, 1), (2.02, 0.7, 0.8), (3.05, 0.6, 0.6), (4.6, 0.3, 0.5));
            Swish(t, at, 0.24, 1500, 900, 0.34, h);
        }
        return t.Peak(-16.5);
    }

    static Tape HurtRook(Mulberry32 h)
    {
        var t = new Tape(0.28);
        double hz = 235 * h.Between(0.9, 1.12);
        for (int n = 0; n < 5; n++) Knock(t, 0.018 * n, hz * (1 - 0.05 * n), 0.034, 0.6 - 0.07 * n, (1, 1, 1), (2.0, 0.55, 0.7), (3.1, 0.3, 0.5));
        Swish(t, 0.0, 0.1, 900, 420, 0.4, h);
        return t.Peak(-17);
    }

    static Tape DieRook(Mulberry32 h)
    {
        var t = new Tape(0.75);
        double hz = 260 * h.Between(0.92, 1.08);
        for (int n = 0; n < 9; n++) Knock(t, 0.022 * n, hz * (1 - 0.055 * n), 0.036, 0.55 - 0.04 * n, (1, 1, 1), (2.0, 0.5, 0.7));
        Swish(t, 0.16, 0.34, 700, 240, 0.6, h);
        Knock(t, 0.36, 92, 0.09, 0.9);
        return t.Peak(-16.5);
    }

    static Tape RookHeaves(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Groan(t, 0.0, 0.55, 96, 150, 0.6, h);
        Swish(t, 0.2, 0.5, 260, 620, 0.35, h);
        return t.Peak(-18);
    }

    static Tape RookDraws(Mulberry32 h)
    {
        var t = new Tape(0.55);
        Swish(t, 0.0, 0.3, 2400, 5200, 0.3, h);
        Ting(t, 0.24, 2360 * h.Between(0.98, 1.02), 0.22, 0.24);
        Ting(t, 0.25, 3540, 0.16, 0.12);
        return t.Peak(-20);
    }

    static Tape BoltLoosed(Mulberry32 h)
    {
        var t = new Tape(0.35);
        Knock(t, 0.0, 1450, 0.012, 0.6, Wooden);
        Knock(t, 0.014, 210 * h.Between(0.95, 1.05), 0.06, 0.8, (1, 1, 1), (2.0, 0.4, 0.5), (3.0, 0.3, 0.4));
        Swish(t, 0.02, 0.2, 2600, 1300, 0.3, h);
        return t.Peak(-17);
    }

    static Tape CampBell(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 6; k++)
        {
            double at = 0.27 * k + h.Between(0.0, 0.02), much = 0.62 * (k % 2 == 0 ? 1 : 0.84);
            Ting(t, at, 784, 0.55, much);
            Ting(t, at, 784 * 2.41, 0.32, much * 0.42);
            Ting(t, at, 784 * 3.9, 0.16, much * 0.22);
            Knock(t, at, 392, 0.05, much * 0.4);
        }
        return t.Peak(-15);
    }

    static Tape FireDiesDown(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Swish(t, 0.0, 1.5, 3800, 900, 0.5, h);
        for (int k = 0; k < 9; k++) Knock(t, 0.05 + 0.15 * k + h.Between(0.0, 0.08), h.Between(700.0, 1900.0), 0.012, 0.3 - 0.025 * k, Wooden);
        return t.Peak(-20);
    }

    static Tape CageOpens(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Knock(t, 0.0, 820, 0.05, 0.7, (1, 1, 1), (2.76, 0.6, 0.6), (5.4, 0.3, 0.4));
        Swish(t, 0.05, 0.16, 1900, 2600, 0.3, h);
        Knock(t, 0.2, 610, 0.07, 0.8, (1, 1, 1), (2.76, 0.6, 0.6), (5.4, 0.3, 0.4));
        Groan(t, 0.32, 0.6, 520, 390, 0.3, h);
        Knock(t, 0.96, 240, 0.12, 0.8, (1, 1, 1), (2.76, 0.5, 0.6), (5.4, 0.3, 0.4));
        return t.Peak(-17);
    }

    static Tape CageTramples(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0.0, 78 * h.Between(0.95, 1.05), 0.12, 1.0);
        Knock(t, 0.01, 190, 0.05, 0.6);
        Swish(t, 0.0, 0.2, 1200, 300, 0.6, h);
        return t.Peak(-15.5);
    }

    static Tape KettleSimmers(Mulberry32 h)
    {
        var t = new Tape(1.6);
        double at = 0.02;
        for (int k = 0; k < 3 + h.Below(4); k++, at += h.Between(0.08, 0.3)) Bubble(t, at, h.Between(190.0, 330.0), h.Between(0.25, 0.5), h);
        return t.Peak(-24);
    }
}
