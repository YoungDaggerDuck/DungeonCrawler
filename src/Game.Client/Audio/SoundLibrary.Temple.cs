// The temple's sounds (SoundLibrary.cs is the hub; milestone 19): a pot breaking, moss drawing back and creeping in, a lamp that flares and dies, and everything the waking stone does.
// It is a great stone, so its voice is low and slow: knocks well under a hundred, and stone dragged over stone.

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Temple() =>
    [
        new("break.pot", 3, BreakPot, Stray: 1, Most: 4, What: "a pot breaking: a hollow knock and bits of clay falling"),
        new("moss.back", 3, MossBack, Stray: 0.8, Most: 2, What: "moss drawing back from fire: a dry rustle going down"),
        new("moss.in", 3, MossIn, Stray: 0.8, Most: 2, What: "moss creeping in: a soft damp rustle going up"),
        new("lamp.flares", 2, LampFlares, Stray: 0.5, Most: 2, What: "a failing lamp flaring: a breath of fire"),
        new("lamp.dies", 2, LampDies, Stray: 0.5, Most: 2, What: "a failing lamp dying: a short puff"),
        new("sign.lights", 4, SignLights, Stray: 0.2, Most: 6, What: "a sign of the lock lighting: a small glassy bell"),
        new("stone.wakes", 1, StoneWakes, Most: 1, What: "the stone waking: a long grinding, and a chord under it"),
        new("stone.grinds", 3, StoneGrinds, Stray: 0.6, Most: 3, What: "stone dragged over stone"),
        new("stone.falls", 3, StoneFalls, Stray: 0.5, Most: 3, What: "a stone hand falling on one slab: a great dull blow, and the slab breaking"),
        new("stone.chips", 3, StoneChips, Stray: 1, Most: 3, What: "a pick on a cuff or the mask: a bright chip of pale stone"),
        new("stone.breaks", 2, StoneBreaks, Stray: 0.3, Most: 2, What: "a cuff or the mask breaking: a crack, and a bell let go"),
        new("stone.dives", 2, StoneDives, Stray: 0.4, Most: 2, What: "the stone going down into the moss: a heavy wet slide"),
        new("stone.bursts", 2, StoneBursts, Stray: 0.4, Most: 2, What: "the stone bursting up out of the moss: earth and roots torn"),
        new("stone.drinks", 1, StoneDrinks, Most: 1, What: "the stone drinking the light: air drawn in, going down to nothing"),
        new("block.rises", 4, BlockRises, Stray: 1, Most: 5, What: "a block of the floor shooting up: a short grind and a stop"),
        new("block.sinks", 3, BlockSinks, Stray: 1, Most: 4, What: "a block of the floor going down again"),
        new("stone.free", 1, StoneFree, Most: 1, What: "the stone free: bells up a wide chord, and a breath"),
        new("coffer.opens", 1, CofferOpens, Most: 1, What: "the stone coffer opening: a lid sliding, and two bells"),
    ];

    // Stone on stone: many small dry knocks close together, their pitch wandering a little.
    static void Drag(Tape t, double at, double length, double hz, double gain, Mulberry32 h)
    {
        double time = 0;
        while (time < length)
        {
            double u = time / length;
            Knock(t, at + time, hz * h.Between(0.7, 1.4), 0.018, gain * Math.Sin(Math.PI * (0.1 + 0.85 * u)) * h.Between(0.5, 1), (1, 1, 1), (2.7, 0.5, 0.5), (5.1, 0.25, 0.3));
            time += 0.012 * h.Between(0.6, 1.6);
        }
        Burst(t, at, length, 120, 900, gain * 0.5, h);
    }

    static Tape BreakPot(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 520 * h.Between(0.92, 1.08), 0.03, 1, (1, 1, 1), (1.7, 0.6, 0.6), (3.1, 0.4, 0.4));
        Burst(t, 0, 0.03, 1500, 8000, 0.7, h);
        for (int i = 0; i < 6; i++) Knock(t, 0.05 + i * 0.05 * h.Between(0.7, 1.3), 1400 * h.Between(0.7, 1.5), 0.012, 0.35 - i * 0.04, (1, 1, 1), (2.9, 0.4, 0.5));
        return t.Peak(-10);
    }

    static Tape MossBack(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Swish(t, 0, 0.45, 2600 * h.Between(0.9, 1.1), 700, 0.5, h);
        Grains(t, 0, 0.45, 26, 1200, 5000, 0.4, h);
        return t.Peak(-20);
    }

    static Tape MossIn(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0, 0.8, 400 * h.Between(0.9, 1.1), 1500, 0.4, h);
        Grains(t, 0.05, 0.7, 18, 500, 2400, 0.35, h);
        return t.Peak(-23);
    }

    static Tape LampFlares(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0, 0.35, 300, 1600 * h.Between(0.9, 1.1), 0.8, h);
        Burst(t, 0.02, 0.4, 200, 1800, 0.4, h);
        Grains(t, 0.1, 0.4, 10, 900, 4200, 0.25, h);
        return t.Peak(-17);
    }

    static Tape LampDies(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Swish(t, 0, 0.3, 1500, 220 * h.Between(0.9, 1.1), 0.7, h);
        Burst(t, 0, 0.05, 300, 1500, 0.3, h);
        return t.Peak(-19);
    }

    static Tape SignLights(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double[] notes = [79, 82, 84, 87];
        Ting(t, 0, Levels.NoteHz(notes[(int)(h.Between(0, 3.999))]), 0.32, 0.5);
        Ting(t, 0.01, Levels.NoteHz(96), 0.12, 0.12);
        return t.Peak(-19);
    }

    static Tape StoneWakes(Mulberry32 h)
    {
        var t = new Tape(3.2);
        Drag(t, 0, 1.7, 110, 0.8, h);
        Knock(t, 1.5, 42, 0.35, 1);
        Burst(t, 1.5, 0.5, 60, 700, 0.8, h);
        foreach ((double note, double at) in new[] { (43.0, 0.3), (50.0, 0.9), (58.0, 1.5) }) Ting(t, at, Levels.NoteHz(note), 1.1, 0.4);
        Grains(t, 1.55, 1.2, 40, 200, 1800, 0.25, h);
        return t.Peak(-7);
    }

    static Tape StoneGrinds(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Drag(t, 0, 0.7, 130 * h.Between(0.9, 1.1), 0.8, h);
        return t.Peak(-15);
    }

    static Tape StoneFalls(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 46 * h.Between(0.95, 1.05), 0.2, 1);
        Knock(t, 0, 180 * h.Between(0.9, 1.1), 0.05, 0.5, (1, 1, 1), (2.7, 0.6, 0.5), (5.1, 0.3, 0.3));
        Burst(t, 0, 0.16, 90, 1800, 0.9, h);
        for (int i = 0; i < 6; i++) Knock(t, 0.07 + i * 0.06 * h.Between(0.7, 1.3), 640 * h.Between(0.7, 1.6), 0.015, 0.3 - i * 0.035, (1, 1, 1), (2.7, 0.4, 0.5));
        return t.Peak(-6);
    }

    static Tape StoneChips(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0, 1250 * h.Between(0.94, 1.06), 0.03, 1, (1, 1, 1), (2.76, 0.6, 0.6), (5.4, 0.3, 0.4));
        Burst(t, 0, 0.012, 2500, 9000, 0.6, h);
        Ting(t, 0, Levels.NoteHz(91), 0.16, 0.22);
        Grains(t, 0.03, 0.2, 8, 1500, 6000, 0.2, h);
        return t.Peak(-9);
    }

    static Tape StoneBreaks(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Knock(t, 0, 90, 0.12, 1);
        Burst(t, 0, 0.06, 900, 9000, 0.9, h);
        for (int i = 0; i < 9; i++) Knock(t, 0.03 + i * 0.045 * h.Between(0.7, 1.3), 900 * h.Between(0.6, 1.7), 0.02, 0.45 - i * 0.04, (1, 1, 1), (2.76, 0.5, 0.5));
        Ting(t, 0.05, Levels.NoteHz(75), 0.7, 0.5);
        Ting(t, 0.12, Levels.NoteHz(82), 0.8, 0.4);
        return t.Peak(-6);
    }

    static Tape StoneDives(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Drag(t, 0, 0.6, 90, 0.7, h);
        Swish(t, 0.1, 0.8, 900, 160, 0.8, h);
        Grains(t, 0.2, 0.7, 30, 400, 2200, 0.35, h);
        return t.Peak(-11);
    }

    static Tape StoneBursts(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Knock(t, 0, 52 * h.Between(0.95, 1.05), 0.2, 1);
        Swish(t, 0, 0.3, 250, 2600, 0.8, h);
        Burst(t, 0, 0.2, 120, 2400, 0.9, h);
        Grains(t, 0.08, 0.8, 44, 300, 3200, 0.35, h);
        return t.Peak(-7);
    }

    static Tape StoneDrinks(Mulberry32 h)
    {
        var t = new Tape(2.6);
        Swish(t, 0, 2.1, 3200, 120, 0.9, h);
        foreach ((double note, double at) in new[] { (74.0, 0.1), (69.0, 0.6), (62.0, 1.1), (55.0, 1.6) }) Ting(t, at, Levels.NoteHz(note), 0.7, 0.3);
        Knock(t, 2.0, 40, 0.3, 0.8);
        return t.Peak(-8);
    }

    static Tape BlockRises(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Drag(t, 0, 0.12, 240 * h.Between(0.9, 1.1), 0.7, h);
        Knock(t, 0.12, 105 * h.Between(0.93, 1.07), 0.06, 1, (1, 1, 1), (2.7, 0.5, 0.5));
        Burst(t, 0.12, 0.04, 300, 2600, 0.5, h);
        return t.Peak(-11);
    }

    static Tape BlockSinks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Drag(t, 0, 0.3, 170 * h.Between(0.9, 1.1), 0.6, h);
        Knock(t, 0.32, 130, 0.03, 0.5);
        return t.Peak(-17);
    }

    static Tape StoneFree(Mulberry32 h)
    {
        var t = new Tape(4.2);
        double[] notes = [51, 58, 63, 67, 70, 75, 79, 82];
        for (int i = 0; i < notes.Length; i++) Ting(t, 0.13 * i, Levels.NoteHz(notes[i]), 1.3, 0.5 - 0.03 * i);
        Swish(t, 0.1, 1.6, 300, 2400, 0.3, h);
        return t.Peak(-8);
    }

    static Tape CofferOpens(Mulberry32 h)
    {
        var t = new Tape(1.8);
        Drag(t, 0, 0.55, 170, 0.7, h);
        Knock(t, 0.6, 120, 0.06, 0.8);
        Ting(t, 0.62, Levels.NoteHz(79), 0.6, 0.4);
        Ting(t, 0.76, Levels.NoteHz(86), 0.7, 0.4);
        return t.Peak(-11);
    }
}
