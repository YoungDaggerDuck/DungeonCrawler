// The sounds of the ground and what is built on it (SoundLibrary.cs is the hub): steps, a strike that hurts a
// tile, one that breaks it, placing it, and a strike too weak, for each family of tile (Game.Content's
// TileSounds). Earth is dull and crumbles, stone rings and rattles, wood knocks hollow.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    // The modes of a hollow wooden knock.
    static readonly (double, double, double)[] Wooden = [(1, 1, 1), (2.4, 0.5, 0.5), (4.1, 0.2, 0.3)];

    static IEnumerable<SoundDef> Ground() =>
    [
        new("step.earth", 4, StepEarth, Stray: 1, Most: 3, What: "a step on earth: a soft thud with a little grit"),
        new("step.stone", 4, StepStone, Stray: 1, Most: 3, What: "a step on stone: a harder, drier tap"),
        new("step.wood", 4, StepWood, Stray: 1, Most: 3, What: "a step on wood: a hollow knock (no wooden floor yet)"),
        new("dig.earth", 4, DigEarth, Stray: 1.5, Most: 4, What: "a strike into earth: a dull thump and crumbs"),
        new("dig.stone", 4, DigStone, Stray: 1, Most: 4, What: "a strike into stone: a ringing tink, chips and grit"),
        new("dig.wood", 4, DigWood, Stray: 1.2, Most: 4, What: "a strike into wood: a chop"),
        new("break.earth", 3, BreakEarth, Stray: 1, Most: 3, What: "earth breaking: a deep thump and a fall of crumbs"),
        new("break.stone", 3, BreakStone, Stray: 1, Most: 3, What: "stone breaking: a crack and a rattle of rubble"),
        new("break.wood", 3, BreakWood, Stray: 1, Most: 3, What: "wood breaking: a splintering crack and two knocks"),
        new("place.earth", 3, PlaceEarth, Stray: 1, Most: 3, What: "earth placed: a soft pat"),
        new("place.stone", 3, PlaceStone, Stray: 1, Most: 3, What: "stone placed: a clack"),
        new("place.wood", 3, PlaceWood, Stray: 1, Most: 3, What: "wood placed: a hollow knock"),
        new("clank", 3, Clank, Stray: 0.7, Most: 3, What: "a tool too weak for what it strikes: a ringing clank"),
    ];

    static Tape StepEarth(Mulberry32 h)
    {
        var t = new Tape(0.15);
        Knock(t, 0, 90 * h.Between(0.9, 1.1), 0.012, 1, (1, 1, 1), (1.7, 0.4, 0.6));
        Burst(t, 0, 0.025, 300, 2500, 0.5, h);
        Grains(t, 0.005, 0.04, 6, 1500, 5000, 0.15, h);
        return t.Peak(-14);
    }

    static Tape StepStone(Mulberry32 h)
    {
        var t = new Tape(0.12);
        Knock(t, 0, 160 * h.Between(0.9, 1.1), 0.008, 1, (1, 1, 1), (3.1, 0.3, 0.3));
        Burst(t, 0, 0.012, 1500, 9000, 0.6, h);
        Grains(t, 0.004, 0.03, 4, 2500, 8000, 0.15, h);
        return t.Peak(-15);
    }

    static Tape StepWood(Mulberry32 h)
    {
        var t = new Tape(0.15);
        Knock(t, 0, 220 * h.Between(0.92, 1.08), 0.02, 1, Wooden);
        Burst(t, 0, 0.01, 800, 5000, 0.3, h);
        return t.Peak(-15);
    }

    static Tape DigEarth(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0, 70 * h.Between(0.9, 1.1), 0.04, 1, (1, 1, 1), (1.6, 0.5, 0.5));
        Burst(t, 0, 0.06, 200, 3000, 0.8, h);
        Grains(t, 0.01, 0.15, 25, 800, 4000, 0.3, h);
        return t.Peak(-9);
    }

    static Tape DigStone(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0, 1900 * h.Between(0.95, 1.05), 0.025, 1, (1, 1, 1), (2.31, 0.6, 0.6), (3.93, 0.35, 0.4), (5.7, 0.2, 0.3));
        Knock(t, 0, 140, 0.02, 0.6);
        Burst(t, 0, 0.015, 2000, 10000, 0.6, h);
        Grains(t, 0.01, 0.1, 15, 2000, 7000, 0.2, h);
        return t.Peak(-9);
    }

    static Tape DigWood(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 320 * h.Between(0.93, 1.07), 0.03, 1, (1, 1, 1), (2.1, 0.5, 0.6), (3.7, 0.25, 0.4));
        Burst(t, 0, 0.02, 600, 4000, 0.5, h);
        return t.Peak(-9);
    }

    static Tape BreakEarth(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0, 55 * h.Between(0.9, 1.1), 0.08, 1);
        Burst(t, 0, 0.25, 150, 2500, 0.8, h);
        Grains(t, 0.02, 0.4, 70, 500, 3500, 0.35, h);
        return t.Peak(-7);
    }

    static Tape BreakStone(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Burst(t, 0, 0.01, 1500, 12000, 1, h);
        Knock(t, 0, 110 * h.Between(0.9, 1.1), 0.06, 0.8);
        Knock(t, 0, 1500, 0.02, 0.3, (1, 1, 1), (2.31, 0.5, 0.5), (3.93, 0.3, 0.4));
        Grains(t, 0.02, 0.45, 60, 1200, 6000, 0.4, h);
        Grains(t, 0.05, 0.3, 20, 300, 900, 0.4, h);
        return t.Peak(-7);
    }

    static Tape BreakWood(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Burst(t, 0, 0.04, 1000, 8000, 0.7, h);
        Knock(t, 0, 260 * h.Between(0.93, 1.07), 0.05, 1, Wooden);
        Knock(t, 0.06, 200, 0.04, 0.5, Wooden);
        Grains(t, 0.01, 0.15, 15, 1500, 5000, 0.25, h);
        return t.Peak(-8);
    }

    static Tape PlaceEarth(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 120 * h.Between(0.9, 1.1), 0.025, 1);
        Burst(t, 0, 0.04, 200, 2000, 0.6, h);
        Grains(t, 0.01, 0.06, 8, 800, 3000, 0.15, h);
        return t.Peak(-10);
    }

    static Tape PlaceStone(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 260 * h.Between(0.93, 1.07), 0.03, 1, (1, 1, 1), (2.7, 0.4, 0.4));
        Knock(t, 0, 1200, 0.01, 0.3);
        Burst(t, 0, 0.01, 2000, 8000, 0.3, h);
        return t.Peak(-10);
    }

    static Tape PlaceWood(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0, 240 * h.Between(0.93, 1.07), 0.035, 1, Wooden);
        Burst(t, 0, 0.008, 1000, 5000, 0.3, h);
        return t.Peak(-10);
    }

    // A tool ringing off what is too hard for it.
    static Tape Clank(Mulberry32 h)
    {
        var t = new Tape(1);
        Knock(t, 0, 2400 * h.Between(0.96, 1.04), 0.12, 1, (1, 1, 1), (2.76, 0.5, 0.4), (5.4, 0.25, 0.25), (8.9, 0.1, 0.2));
        Burst(t, 0, 0.008, 3000, 12000, 0.5, h);
        return t.Peak(-10);
    }
}
