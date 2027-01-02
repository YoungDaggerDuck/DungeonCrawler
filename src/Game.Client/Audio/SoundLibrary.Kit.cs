// How the useful things out of the lands' chests sound (decision 0236; SoundLibrary.cs is the hub): what is thrown, blown and lobbed, and what comes of it; a straw man; a wren; a bridge that rolls out board by board; and somebody who drinks.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheKit() =>
    [
        new("stick.thrown", 3, StickThrown, Stray: 0.5, Most: 1, What: "a throwing stick on its way: it turns, and each turn is heard"),
        new("stick.knocks", 3, StickKnocks, Stray: 0.8, Most: 2, What: "it knocks against rock, wood on stone"),
        new("knife.sticks", 4, KnifeSticks, Stray: 1.2, Most: 3, What: "something thin and sharp stops in rock"),
        new("sling.looses", 3, SlingLooses, Stray: 0.7, Most: 2, What: "a slingshot let go: the band slaps, the stone hums off"),
        new("pebble.knocks", 4, PebbleKnocks, Stray: 1.4, Most: 3, What: "a small stone off a rock"),
        new("knife.thrown", 3, KnifeThrown, Stray: 0.6, Most: 2, What: "three knives at once: thin, and a little steel in it"),
        new("leaf.flies", 4, LeafFlies, Stray: 0.8, Most: 2, What: "a leaf leaves a wand: a flick of wood, and it whirls away with a rustle"),
        new("leaf.breaks", 3, LeafBreaks, Stray: 1.0, Most: 3, What: "a leaf goes to pieces on rock"),
        new(Cues.LeavesCling, 4, LeavesCling, Stray: 1.0, Most: 3, What: "a leaf goes to pieces on somebody: a slap, a crunch of leaves, and bits of them coming down"),
        new(Cues.LeavesFly, 3, LeavesFly, Stray: 0.6, Most: 2, What: "all the leaves on somebody fly off at once: a gust, and a whole bough of rustling"),
        new("bomb.thrown", 3, BombThrown, Stray: 0.6, Most: 2, What: "something lobbed: a heave of air"),
        new("bomb.lands", 2, BombLands, Stray: 0.4, Most: 2, What: "it comes down, rolls, and its fuse burns"),
        new(Cues.BombBursts, 3, BombBursts, Stray: 0.3, Most: 3, What: "it goes off: the blow first, then the roar, then stones"),
        new("jar.shatters", 3, JarShatters, Stray: 0.4, Most: 2, What: "a jar breaks, and what was in it catches"),
        new("berry.sticks", 4, BerrySticks, Stray: 1.2, Most: 3, What: "a berry sticks to the ground: small, wet, and a note in it"),
        new(Cues.StrawUp, 2, StrawUp, Stray: 0.4, Most: 1, What: "a straw man is set up: a stake, and straw"),
        new("straw.hit", 4, StrawHit, Stray: 1.0, Most: 3, What: "he is struck: it is only straw"),
        new(Cues.StrawFalls, 2, StrawFalls, Stray: 0.4, Most: 2, What: "and he falls apart"),
        new(Cues.WrenComes, 2, WrenComes, Stray: 0.3, Most: 1, What: "a wren has come, and says so"),
        new(Cues.WrenPecks, 5, WrenPecks, Stray: 1.0, Most: 2, What: "it pecks"),
        new(Cues.WrenGoes, 2, WrenGoes, Stray: 0.3, Most: 1, What: "and goes: three notes down"),
        new(Cues.BridgeRolls, 5, BridgeRolls, Stray: 1.2, Most: 4, What: "a bridge rolls out by a board or two"),
        new(Cues.BridgeLies, 2, BridgeLies, Stray: 0.4, Most: 1, What: "and lies: all of it creaks once"),
        new(Cues.MapRead, 2, MapRead, Stray: 0.4, Most: 1, What: "an old map is opened"),
        new(Cues.DraughtDrunk, 3, DraughtDrunk, Stray: 0.5, Most: 1, What: "something is drunk to the bottom, and works"),
        new(Cues.DraughtStone, 2, DraughtStone, Stray: 0.4, Most: 1, What: "the same, and stone closes over the skin"),
        new(Cues.DraughtRage, 2, DraughtRage, Stray: 0.3, Most: 1, What: "a horn emptied, and what it wakes"),
        new(Cues.DraughtFades, 1, DraughtFades, Stray: 0.2, Most: 1, What: "it will soon be over: two notes, the second lower"),
        new(Cues.DraughtEnds, 1, DraughtEnds, Stray: 0.2, Most: 1, What: "it is over"),
    ];

    static void Gulp(Tape t, double at, double hz, double gain, Mulberry32 h)
    {
        Knock(t, at, hz * h.Between(0.95, 1.05), 0.045, gain, (1, 1, 1), (1.6, 0.5, 0.6));
        Swish(t, at + 0.01, 0.09, 300, 900, 0.20 * gain, h);
    }

    static void Chirp(Tape t, double at, double fromHz, double toHz, double lasts, double gain)
    {
        // A slide made of short notes close together: a small bird's voice has no edge in it.
        int many = Math.Max(3, (int)(lasts / 0.012));
        for (int k = 0; k < many; k++) Ting(t, at + lasts * k / many, fromHz + (toHz - fromHz) * k / (many - 1.0), 0.020, gain * (0.5 + 0.5 * Math.Sin(Math.PI * (k + 0.5) / many)));
    }

    static Tape StickThrown(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 7; k++) Swish(t, 0.01 + 0.105 * k, 0.09, 420 + 40 * k, 1300 + 60 * k, 0.75 - 0.09 * k, h);
        return t.Peak(-17);
    }

    static Tape StickKnocks(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 520 * h.Between(0.92, 1.08), 0.035, 0.9, (1, 1, 1), (2.3, 0.5, 0.6), (4.4, 0.25, 0.4));
        Knock(t, 0.06, 690 * h.Between(0.92, 1.08), 0.022, 0.45, (1, 1, 1), (2.3, 0.4, 0.6));
        return t.Peak(-18);
    }

    static Tape KnifeSticks(Mulberry32 h)
    {
        var t = new Tape(0.24);
        Knock(t, 0, 1500 * h.Between(0.9, 1.1), 0.014, 0.7, (1, 1, 1), (2.7, 0.4, 0.5));
        Knock(t, 0.004, 260, 0.022, 0.5);
        return t.Peak(-21);
    }

    static Tape SlingLooses(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 210 * h.Between(0.94, 1.06), 0.05, 0.8, (1, 1, 1), (2.02, 0.6, 0.7), (3.1, 0.3, 0.5));
        Burst(t, 0, 0.014, 1200, 4200, 0.35, h);
        Swish(t, 0.02, 0.24, 1600, 700, 0.40, h);
        return t.Peak(-17);
    }

    static Tape PebbleKnocks(Mulberry32 h)
    {
        var t = new Tape(0.3);
        double hz = h.Between(1150.0, 1650.0);
        Knock(t, 0, hz, 0.018, 0.9, (1, 1, 1), (1.9, 0.5, 0.6));
        Knock(t, 0.05, hz * 1.2, 0.012, 0.3, (1, 1, 1), (1.9, 0.5, 0.6));
        return t.Peak(-20);
    }

    static Tape KnifeThrown(Mulberry32 h)
    {
        var t = new Tape(0.46);
        for (int k = 0; k < 3; k++)
        {
            Swish(t, 0.018 * k, 0.17, 2200 + 300 * k, 900, 0.45, h);
            Ting(t, 0.018 * k, h.Between(3000.0, 3900.0), 0.05, 0.10);
        }
        return t.Peak(-18);
    }

    static Tape LeafFlies(Mulberry32 h)
    {
        var t = new Tape(0.46);
        Knock(t, 0, 420 * h.Between(0.94, 1.06), 0.014, 0.42, Wooden);
        Swish(t, 0.004, 0.24, 1500, 4200, 0.34, h);
        // It whirls: the rustle of it comes and goes six times or so, each fainter.
        for (int k = 0; k < 6; k++)
        {
            Burst(t, 0.03 + 0.05 * k, 0.022, 2400, 8200, 0.42 / (1 + 0.5 * k), h);
            Grains(t, 0.03 + 0.05 * k, 0.04, 5, 3000, 8400, 0.20 / (1 + 0.4 * k), h);
        }
        return t.Peak(-19);
    }

    static Tape LeafBreaks(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Burst(t, 0, 0.03, 1100, 6200, 0.7, h);
        Grains(t, 0.01, 0.28, 24, 2200, 8000, 0.30, h);
        return t.Peak(-21);
    }

    static Tape LeavesCling(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 210 * h.Between(0.94, 1.06), 0.035, 0.6);
        Burst(t, 0, 0.045, 900, 6400, 0.95, h);
        Burst(t, 0.05, 0.05, 1600, 7600, 0.42, h);
        Grains(t, 0.02, 0.44, 40, 2200, 8400, 0.34, h);
        return t.Peak(-17);
    }

    static Tape LeavesFly(Mulberry32 h)
    {
        var t = new Tape(1.15);
        Knock(t, 0, 120 * h.Between(0.95, 1.05), 0.10, 0.8);
        Swish(t, 0, 0.42, 420, 2600, 0.62, h);
        for (int k = 0; k < 5; k++) Burst(t, 0.012 + 0.055 * k * h.Between(0.85, 1.15), 0.06, 1100 + 180 * k, 8000, 0.85 / (1 + 0.45 * k), h);
        Grains(t, 0.03, 0.95, 96, 2000, 8400, 0.34, h);
        return t.Peak(-14);
    }

    static Tape BombThrown(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Swish(t, 0, 0.3, 260, 1050, 0.8, h);
        return t.Peak(-20);
    }

    static Tape BombLands(Mulberry32 h)
    {
        var t = new Tape(1.4);
        Knock(t, 0, 128 * h.Between(0.95, 1.05), 0.06, 1.0, (1, 1, 1), (2.4, 0.35, 0.5));
        for (int k = 0; k < 4; k++) Knock(t, 0.10 + 0.075 * k, 240 + 20 * k, 0.02, 0.26 - 0.05 * k);
        // The fuse, that gets faster.
        Grains(t, 0.04, 1.2, 70, 3200, 8600, 0.20, h);
        Swish(t, 0.04, 1.2, 4200, 6800, 0.12, h);
        return t.Peak(-17);
    }

    static Tape BombBursts(Mulberry32 h)
    {
        var t = new Tape(2.3);
        Burst(t, 0, 0.05, 60, 5200, 1.0, h);
        for (int k = 0; k < 5; k++) Knock(t, 0.012 * k, h.Between(38.0, 62.0), 0.30, 1.0 - 0.12 * k);
        Swish(t, 0.01, 0.9, 700, 60, 0.95, h);
        Swish(t, 0.05, 1.5, 240, 50, 0.7, h);
        for (int k = 0; k < 14; k++) Knock(t, 0.28 + h.Between(0.0, 1.0), h.Between(160.0, 620.0), 0.03, h.Between(0.05, 0.18));
        Grains(t, 0.2, 1.5, 60, 900, 5200, 0.10, h);
        return t.Peak(-7);
    }

    static Tape JarShatters(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Burst(t, 0, 0.02, 900, 5200, 0.8, h);
        for (int k = 0; k < 7; k++) Knock(t, 0.004 + 0.022 * k, h.Between(820.0, 2100.0), 0.022, 0.5 - 0.05 * k, (1, 1, 1), (2.6, 0.5, 0.5));
        Swish(t, 0.03, 0.8, 260, 1500, 0.95, h);
        Grains(t, 0.1, 0.9, 40, 700, 3600, 0.20, h);
        return t.Peak(-13);
    }

    static Tape BerrySticks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 330 * h.Between(0.92, 1.08), 0.03, 0.7, (1, 1, 1), (1.7, 0.5, 0.6));
        Swish(t, 0, 0.06, 500, 1700, 0.28, h);
        Chime(t, 0.03, 83, 0.28, 0.20);
        return t.Peak(-20);
    }

    static Tape StrawUp(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0, 180, 0.05, 0.9, Wooden);
        for (int k = 0; k < 5; k++) Swish(t, 0.05 + 0.08 * k, 0.10, 2600, 4800, 0.34 - 0.04 * k, h);
        Grains(t, 0.04, 0.5, 30, 2200, 6400, 0.16, h);
        return t.Peak(-18);
    }

    static Tape StrawHit(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Knock(t, 0, 150 * h.Between(0.92, 1.08), 0.04, 0.8);
        Swish(t, 0, 0.16, 3200, 1500, 0.55, h);
        Grains(t, 0.01, 0.28, 18, 2400, 6200, 0.18, h);
        return t.Peak(-16);
    }

    static Tape StrawFalls(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 230, 0.04, 0.6, Wooden);
        for (int k = 0; k < 7; k++) Swish(t, 0.02 + 0.07 * k, 0.14, 3600 - 260 * k, 1300, 0.5 - 0.05 * k, h);
        Grains(t, 0.02, 0.8, 50, 2000, 6200, 0.20, h);
        Knock(t, 0.42, 120, 0.07, 0.7);
        return t.Peak(-16);
    }

    static Tape WrenComes(Mulberry32 h)
    {
        var t = new Tape(1.1);
        double up = h.Between(0.97, 1.04);
        Chirp(t, 0.00, 3100 * up, 3900 * up, 0.07, 0.40);
        Chirp(t, 0.12, 3500 * up, 4300 * up, 0.06, 0.44);
        for (int k = 0; k < 7; k++) Chirp(t, 0.24 + 0.055 * k, (k % 2 == 0 ? 4300 : 3700) * up, (k % 2 == 0 ? 4000 : 4100) * up, 0.04, 0.42 - 0.03 * k);
        Chirp(t, 0.68, 3300 * up, 4700 * up, 0.12, 0.40);
        return t.Peak(-20);
    }

    static Tape WrenPecks(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 900 * h.Between(0.9, 1.1), 0.014, 0.7, (1, 1, 1), (2.2, 0.4, 0.5));
        Chirp(t, 0.03, 4100 * h.Between(0.94, 1.06), 3500, 0.05, 0.30);
        return t.Peak(-20);
    }

    static Tape WrenGoes(Mulberry32 h)
    {
        var t = new Tape(0.8);
        for (int k = 0; k < 3; k++) Chirp(t, 0.13 * k, 4300 - 420 * k, 3800 - 420 * k, 0.07, 0.42 - 0.06 * k);
        Swish(t, 0.3, 0.36, 900, 2600, 0.12, h);
        return t.Peak(-22);
    }

    static Tape BridgeRolls(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 300 * h.Between(0.86, 1.14), 0.03, 0.9, Wooden);
        Knock(t, 0.045, 380 * h.Between(0.86, 1.14), 0.022, 0.6, Wooden);
        return t.Peak(-18);
    }

    static Tape BridgeLies(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0, 130, 0.09, 1.0, Wooden);
        Knock(t, 0.05, 210, 0.05, 0.6, Wooden);
        Groan(t, 0.10, 0.42, 210, 150, 0.36, h);
        return t.Peak(-16);
    }

    static Tape MapRead(Mulberry32 h)
    {
        var t = new Tape(0.9);
        for (int k = 0; k < 3; k++)
        {
            Swish(t, 0.02 + 0.22 * k, 0.17, 1900 + 300 * k, 4600, 0.5 - 0.08 * k, h);
            Burst(t, 0.17 + 0.22 * k, 0.012, 1800, 6200, 0.32, h);
        }
        Chime(t, 0.62, 79, 0.24, 0.10);
        return t.Peak(-20);
    }

    static Tape DraughtDrunk(Mulberry32 h)
    {
        var t = new Tape(1.3);
        for (int k = 0; k < 3; k++) Gulp(t, 0.02 + 0.17 * k, 190 + 26 * k, 0.8, h);
        Chime(t, 0.56, 74, 0.34, 0.24);
        Chime(t, 0.66, 78, 0.34, 0.24);
        Chime(t, 0.76, 81, 0.44, 0.26);
        return t.Peak(-17);
    }

    static Tape DraughtStone(Mulberry32 h)
    {
        var t = new Tape(1.4);
        for (int k = 0; k < 3; k++) Gulp(t, 0.02 + 0.17 * k, 170 + 20 * k, 0.8, h);
        for (int k = 0; k < 9; k++) Knock(t, 0.54 + 0.06 * k, h.Between(110.0, 230.0), 0.05, 0.30 + 0.05 * k, (1, 1, 1), (1.9, 0.5, 0.5));
        Swish(t, 0.52, 0.6, 240, 700, 0.45, h);
        Knock(t, 1.10, 92, 0.12, 1.0);
        return t.Peak(-15);
    }

    static Tape DraughtRage(Mulberry32 h)
    {
        var t = new Tape(1.7);
        for (int k = 0; k < 3; k++) Gulp(t, 0.02 + 0.15 * k, 150 + 16 * k, 0.8, h);
        Groan(t, 0.5, 0.95, 74, 128, 0.95, h);
        Groan(t, 0.52, 0.9, 111, 190, 0.5, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.56 + 0.22 * k, 62, 0.13, 0.7 + 0.08 * k);
        return t.Peak(-13);
    }

    static Tape DraughtFades(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Chime(t, 0, 78, 0.30, 0.30);
        Chime(t, 0.20, 74, 0.40, 0.28);
        return t.Peak(-21);
    }

    static Tape DraughtEnds(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Chime(t, 0, 66, 0.44, 0.34);
        Swish(t, 0, 0.4, 1200, 400, 0.10, h);
        return t.Peak(-21);
    }
}
