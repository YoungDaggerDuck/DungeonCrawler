// How the backs sound (decision 0170; SoundLibrary.cs is the hub): the horned one's breath before it runs, its feet, and its head against a wall; and stone that gets up. What they bite with and how they are hurt is as of every beast (SoundLibrary.Fight.cs).

using Engine;
using Engine.Audio;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> Backs() =>
    [
        new("back.snorts", 3, BackSnorts, Stray: 0.8, Most: 2, What: "a hornback before it runs: two snorts through its nose, and a foot that scrapes"),
        new("back.charges", 3, BackCharges, Stray: 0.6, Most: 2, What: "and running: heavy feet, faster and faster"),
        new("back.crashes", 3, BackCrashes, Stray: 0.7, Most: 2, What: "and into a wall: a great dull blow, and stones that trickle down after it"),
        new("back.shuts", 3, BackShuts, Stray: 0.6, Most: 2, What: "a stoneback that shuts itself up: a great lid of stone let down"),
        new("back.opens", 3, BackOpens, Stray: 0.6, Most: 2, What: "and bursts open again: stone that cracks, and all that was on it flying"),
        new("back.wakes", 3, BackWakes, Stray: 0.8, Most: 2, What: "a stone that gets up: stone grinding on stone, moss tearing, and a low growl under it"),
    ];

    static Tape BackSnorts(Mulberry32 h)
    {
        var t = new Tape(0.75);
        for (int k = 0; k < 2; k++)
        {
            double at = 0.24 * k;
            Swish(t, at, 0.15, 900 * h.Between(0.9, 1.1), 260, 0.75, h);
            Slide(t, at, 0.13, 132 * h.Between(0.95, 1.05), 88, 0.45);
        }
        Drag(t, 0.44, 0.24, 240 * h.Between(0.9, 1.1), 0.35, h);
        return t.Peak(-13);
    }

    static Tape BackCharges(Mulberry32 h)
    {
        var t = new Tape(0.95);
        double at = 0;
        for (int k = 0; k < 9; k++, at += 0.105 - 0.005 * k)
        {
            Knock(t, at, (k % 2 == 0 ? 92 : 78) * h.Between(0.95, 1.05), 0.05, 0.7 + 0.03 * k);
            Burst(t, at, 0.03, 220, 1500, 0.30, h);
        }
        Swish(t, 0.05, 0.7, 240, 620, 0.22, h);
        return t.Peak(-10);
    }

    static Tape BackCrashes(Mulberry32 h)
    {
        var t = new Tape(1.0);
        Knock(t, 0, 62 * h.Between(0.95, 1.05), 0.13, 1);
        Knock(t, 0.01, 190 * h.Between(0.93, 1.07), 0.05, 0.6, (1, 1, 1), (2.4, 0.5, 0.5), (3.7, 0.25, 0.3));
        Burst(t, 0, 0.09, 180, 2600, 0.8, h);
        Grains(t, 0.12, 0.6, 26, 700, 3400, 0.22, h);
        return t.Peak(-8);
    }

    static Tape BackShuts(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Drag(t, 0, 0.12, 210 * h.Between(0.93, 1.07), 0.6, h);
        Knock(t, 0.10, 118 * h.Between(0.95, 1.05), 0.09, 1, (1, 1, 1), (2.3, 0.55, 0.5), (3.9, 0.3, 0.3));
        Burst(t, 0.10, 0.03, 300, 3200, 0.4, h);
        return t.Peak(-12);
    }

    static Tape BackOpens(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0, 84 * h.Between(0.95, 1.05), 0.12, 1);
        Knock(t, 0, 340 * h.Between(0.93, 1.07), 0.04, 0.6, (1, 1, 1), (2.7, 0.6, 0.5), (4.6, 0.35, 0.3));
        Burst(t, 0, 0.07, 260, 4200, 0.7, h);
        Swish(t, 0.01, 0.30, 1800, 320, 0.5, h);
        Grains(t, 0.10, 0.5, 30, 900, 4600, 0.24, h);
        return t.Peak(-9);
    }

    static Tape BackWakes(Mulberry32 h)
    {
        var t = new Tape(0.85);
        Drag(t, 0, 0.42, 150 * h.Between(0.92, 1.08), 0.8, h);
        Knock(t, 0.05, 250 * h.Between(0.94, 1.06), 0.03, 0.4, (1, 1, 1), (2.7, 0.5, 0.5));
        Grains(t, 0.08, 0.45, 22, 900, 4200, 0.20, h);
        Slide(t, 0.16, 0.42, 96 * h.Between(0.95, 1.05), 64, 0.6);
        return t.Peak(-13);
    }
}
