// What the wide world sounds like that comes of itself (decision 0256; SoundLibrary.cs is the hub): small bats, all skin and squeak; and the dead, who are dry sticks on a stone floor, whatever they do.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheCaves() =>
    [
        new("bat.flutters", 5, BatFlutters, Stray: 1.4, Most: 3, What: "a small bat's wings, near (heard of itself)"),
        new("bat.squeaks", 4, BatSqueaks, Stray: 1.6, Most: 3, What: "a bat has made up its mind: two squeaks, going up"),
        new("bat.darts", 4, BatDarts, Stray: 1.2, Most: 3, What: "and darts: a flick of skin through the air"),
        new("bat.drops", 3, BatDrops, Stray: 0.8, Most: 2, What: "a slate bat comes down on the floor like a stone"),
        new("bat.wakes", 3, BatWakes, Stray: 1.0, Most: 2, What: "what was a leaf is up and away: a rustle, and wings"),
        new("hurt.bat", 4, HurtBat, Stray: 1.5, Most: 3, What: "a bat is struck: a squeal"),
        new("die.bat", 3, DieBat, Stray: 1.2, Most: 3, What: "and falls: a squeal that goes down, and a flap"),
        new("bones.rattle", 6, BonesRattle, Stray: 1.2, Most: 3, What: "somebody of bones goes about, near (heard of itself)"),
        new("bones.creak", 4, BonesCreak, Stray: 1.0, Most: 2, What: "it lifts its arm: dry joints"),
        new("bones.knock", 5, BonesKnock, Stray: 1.4, Most: 4, What: "it is struck: wood on hollow bone"),
        new(Cues.BonesFall, 4, BonesFall, Stray: 0.8, Most: 3, What: "one of bones falls apart: all of it, one after another, and the skull last"),
        new(Cues.BonesRise, 3, BonesRise, Stray: 0.6, Most: 2, What: "and gets up again: it trembles, and one bone after another finds its place"),
        new("bone.lands", 4, BoneLands, Stray: 1.4, Most: 3, What: "a rib, or an arrow of bone, ends on rock"),
        new(Cues.HexCalls, 2, HexCalls, Stray: 0.3, Most: 1, What: "a hexer calls the fallen up: a cold note that swells, and a fifth over it"),
        new("hex.flies", 3, HexFlies, Stray: 0.7, Most: 2, What: "its light leaves its staff"),
        new("hex.breaks", 3, HexBreaks, Stray: 0.9, Most: 2, What: "and goes out"),
        new(Cues.ShieldRings, 4, ShieldRings, Stray: 0.9, Most: 3, What: "a shield stops a blow: iron over wood"),
        new(Cues.Smarts, 4, Smarts, Stray: 1.2, Most: 1, What: "it burns, or the poison bites: a hiss, and no more"),
    ];

    // A beat of a skin: a soft clap, low and dull.
    static void Flap(Tape t, double at, double loud, Mulberry32 h)
    {
        Burst(t, at, 0.016, 240, 2100, 0.5 * loud, h);
        Knock(t, at, 128 * h.Between(0.85, 1.15), 0.02, 0.4 * loud);
    }

    // A squeak: a thin note that bends.
    static void Squeak(Tape t, double at, double from, double to, double lasts, double loud)
    {
        int many = (int)(lasts / 0.006);
        for (int k = 0; k < many; k++)
        {
            double u = k / (double)many;
            Knock(t, at + k * 0.006, from + (to - from) * u, 0.014, loud * Math.Sin(Math.PI * (0.12 + 0.88 * u)) * 0.5, (1, 1, 1), (1.52, 0.3, 0.7));
        }
    }

    // A dry bone: hollow, short, with nothing after it.
    static void Clack(Tape t, double at, double hz, double loud, Mulberry32 h)
    {
        Knock(t, at, hz * h.Between(0.92, 1.08), 0.020, loud, (1, 1, 1), (2.41, 0.55, 0.7), (4.37, 0.22, 0.45));
        Burst(t, at, 0.003, 1800, 7000, 0.22 * loud, h);
    }

    static Tape BatFlutters(Mulberry32 h)
    {
        var t = new Tape(0.6);
        double at = 0.01;
        for (int k = 0; k < 6; k++, at += h.Between(0.055, 0.085)) Flap(t, at, 0.5 + 0.5 * Math.Sin(Math.PI * (k + 0.5) / 6), h);
        return t.Peak(-24.5);
    }

    static Tape BatSqueaks(Mulberry32 h)
    {
        var t = new Tape(0.32);
        double hz = h.Between(3300.0, 3900.0);
        Squeak(t, 0.0, hz, hz * 1.22, 0.05, 0.8);
        Squeak(t, 0.10, hz * 1.12, hz * 1.5, 0.07, 1);
        Flap(t, 0.05, 0.5, h);
        return t.Peak(-22);
    }

    static Tape BatDarts(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Swish(t, 0.0, 0.20, 700, 2600, 0.8, h);
        for (int k = 0; k < 3; k++) Flap(t, 0.02 + 0.045 * k, 0.9 - 0.25 * k, h);
        return t.Peak(-21);
    }

    static Tape BatDrops(Mulberry32 h)
    {
        var t = new Tape(0.45);
        Knock(t, 0.0, 104, 0.07, 1);
        Knock(t, 0.004, 236, 0.03, 0.6);
        Burst(t, 0.0, 0.03, 300, 3200, 0.5, h);
        for (int k = 0; k < 4; k++) Clack(t, 0.03 + 0.03 * k + h.Between(0.0, 0.01), h.Between(1400.0, 2400.0), 0.16, h);
        return t.Peak(-15.5);
    }

    static Tape BatWakes(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Grains(t, 0.0, 0.16, 26, 1500, 6200, 0.5, h);
        for (int k = 0; k < 5; k++) Flap(t, 0.08 + 0.05 * k, 1 - 0.15 * k, h);
        Squeak(t, 0.10, 3100, 4000, 0.05, 0.5);
        return t.Peak(-20);
    }

    static Tape HurtBat(Mulberry32 h)
    {
        var t = new Tape(0.25);
        double hz = h.Between(3500.0, 4300.0);
        Squeak(t, 0.0, hz * 1.25, hz * 0.86, 0.09, 1);
        Flap(t, 0.0, 0.8, h);
        return t.Peak(-19);
    }

    static Tape DieBat(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double hz = h.Between(3500.0, 4100.0);
        Squeak(t, 0.0, hz * 1.2, hz * 0.42, 0.20, 1);
        Flap(t, 0.02, 0.7, h);
        Flap(t, 0.24, 1.1, h);
        Knock(t, 0.25, 150, 0.03, 0.5);
        return t.Peak(-18.5);
    }

    static Tape BonesRattle(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double at = 0.0;
        for (int k = 0; k < 5; k++, at += h.Between(0.04, 0.09)) Clack(t, at, h.Between(620.0, 1250.0), h.Between(0.35, 1.0), h);
        return t.Peak(-24.5);
    }

    static Tape BonesCreak(Mulberry32 h)
    {
        var t = new Tape(0.5);
        // Dry joints: small ticks that come faster as the arm goes up.
        double at = 0.0, gap = 0.050;
        for (int k = 0; at < 0.36; k++, at += gap, gap = Math.Max(0.012, gap * 0.84)) Clack(t, at, 700 + 60 * k, 0.4 + 0.05 * k, h);
        Swish(t, 0.12, 0.26, 420, 980, 0.18, h);
        return t.Peak(-22);
    }

    static Tape BonesKnock(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Clack(t, 0.0, h.Between(520.0, 640.0), 1, h);
        Clack(t, 0.012, h.Between(900.0, 1150.0), 0.6, h);
        for (int k = 0; k < 3; k++) Clack(t, 0.05 + 0.035 * k, h.Between(700.0, 1400.0), 0.32 - 0.07 * k, h);
        return t.Peak(-16);
    }

    static Tape BonesFall(Mulberry32 h)
    {
        var t = new Tape(1.1);
        // Light ones first; then the chest; and last the skull, which rolls.
        double at = 0.02;
        for (int k = 0; k < 13; k++, at += h.Between(0.018, 0.055)) Clack(t, at, h.Between(560.0, 1500.0), h.Between(0.3, 0.8), h);
        Clack(t, 0.30, 330, 0.9, h);
        Clack(t, 0.44, 430, 1.0, h);
        double hop = 0.44, gap = 0.13;
        for (int k = 0; k < 5; k++, gap *= 0.72)
        {
            hop += gap;
            Clack(t, hop, 450 + 14 * k, 0.55 - 0.1 * k, h);
        }
        return t.Peak(-14.5);
    }

    static Tape BonesRise(Mulberry32 h)
    {
        var t = new Tape(1.5);
        // It trembles, very fast and light; and then each finds its place, from the deepest to the highest.
        for (double at = 0.0; at < 0.46; at += h.Between(0.018, 0.032)) Clack(t, at, h.Between(800.0, 1500.0), 0.16 + 0.5 * at, h);
        for (int k = 0; k < 9; k++) Clack(t, 0.52 + 0.062 * k, 380 + 105 * k, 0.55 + 0.045 * k, h);
        Clack(t, 1.12, 520, 1, h);
        Swish(t, 0.48, 0.6, 300, 1300, 0.2, h);
        return t.Peak(-16);
    }

    static Tape BoneLands(Mulberry32 h)
    {
        var t = new Tape(0.22);
        Clack(t, 0.0, h.Between(1200.0, 1600.0), 1, h);
        Clack(t, 0.045, h.Between(1500.0, 2100.0), 0.45, h);
        Clack(t, 0.080, h.Between(1500.0, 2100.0), 0.25, h);
        return t.Peak(-22);
    }

    static Tape HexCalls(Mulberry32 h)
    {
        var t = new Tape(1.9);
        // Two cold voices a fifth apart, that come out of nothing: many short notes on one another.
        for (int k = 0; k < 44; k++)
        {
            double u = k / 43.0, loud = 0.5 * Math.Pow(u, 1.4);
            Knock(t, 0.02 + 0.023 * k, 196 * (1 + 0.004 * Math.Sin(k * 0.7)), 0.13, loud, (1, 1, 1), (2.0, 0.4, 0.8), (3.01, 0.16, 0.5));
            if (k > 12) Knock(t, 0.02 + 0.023 * k, 293.7, 0.11, 0.6 * loud, (1, 1, 1), (2.0, 0.3, 0.7));
        }
        Glassy(t, 1.02, 587.3, 0.7, 0.6);
        Glassy(t, 1.02, 880.0, 0.6, 0.3);
        return t.Peak(-17);
    }

    static Tape HexFlies(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Swish(t, 0.0, 0.34, 500, 1700, 0.5, h);
        Glassy(t, 0.02, 440.0 * h.Between(0.98, 1.02), 0.34, 0.6);
        Glassy(t, 0.08, 659.3, 0.3, 0.4);
        return t.Peak(-20);
    }

    static Tape HexBreaks(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Glassy(t, 0.0, 587.3 * h.Between(0.97, 1.03), 0.16, 0.7);
        Glassy(t, 0.03, 415.3, 0.22, 0.6);
        Burst(t, 0.0, 0.05, 900, 5200, 0.4, h);
        return t.Peak(-19);
    }

    static Tape ShieldRings(Mulberry32 h)
    {
        var t = new Tape(0.6);
        double hz = h.Between(640.0, 760.0);
        Knock(t, 0.0, hz, 0.12, 0.8, (1, 1, 1), (1.83, 0.6, 0.8), (2.74, 0.4, 0.6), (4.9, 0.2, 0.3));
        Knock(t, 0.0, 190, 0.04, 0.9);
        Burst(t, 0.0, 0.008, 2200, 9000, 0.5, h);
        return t.Peak(-15.5);
    }

    static Tape Smarts(Mulberry32 h)
    {
        var t = new Tape(0.32);
        Burst(t, 0.0, 0.10, 1900, 7400, 0.8, h);
        Grains(t, 0.02, 0.16, 12, 2200, 6800, 0.4, h);
        Knock(t, 0.0, 170, 0.03, 0.3);
        return t.Peak(-24);
    }
}
