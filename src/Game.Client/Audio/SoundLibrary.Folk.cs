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
        new(Cues.WickSqueaks, 5, WickSqueaks, Stray: 1.4, Most: 2, What: "a light thief squeaks: two or three small notes"),
        new(Cues.WickTakes, 3, WickTakes, Stray: 0.8, Most: 2, What: "it lifts a torch out of the ground"),
        new(Cues.WickSets, 3, WickSets, Stray: 0.8, Most: 2, What: "and sets it into the wax of the heap"),
        new(Cues.WickCheers, 2, WickCheers, Stray: 0.4, Most: 1, What: "all of them are glad at once"),
        new(Cues.WickGoesOut, 2, WickGoesOut, Stray: 0.5, Most: 1, What: "a candle goes out"),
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

    // A voice as small as a finger: notes that slide up.
    static void Peep(Tape t, double at, double hz, double loud, Mulberry32 h)
    {
        for (int n = 0; n < 5; n++) Knock(t, at + 0.013 * n, hz * (1 + 0.075 * n) * h.Between(0.99, 1.01), 0.020, loud * (0.7 + 0.15 * n - 0.03 * n * n), (1, 1, 1), (2.0, 0.35, 0.8), (3.0, 0.12, 0.6));
    }

    static Tape WickSqueaks(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double hz = h.Between(980.0, 1240.0);
        int many = 2 + h.Below(2);
        for (int k = 0; k < many; k++) Peep(t, 0.105 * k, hz * (1 + 0.16 * k - 0.05 * k * k), 0.7 - 0.08 * k, h);
        return t.Peak(-22);
    }

    static Tape WickTakes(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 240 * h.Between(0.94, 1.06), 0.05, 0.6, Wooden);
        Swish(t, 0.03, 0.22, 700, 1700, 0.34, h);
        Peep(t, 0.24, 1180 * h.Between(0.96, 1.04), 0.4, h);
        return t.Peak(-21);
    }

    static Tape WickSets(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0.0, 170 * h.Between(0.94, 1.06), 0.08, 0.7);
        Knock(t, 0.05, 330, 0.05, 0.3);
        foreach (double n in (ReadOnlySpan<double>)[0, 4, 7]) Ting(t, 0.10 + 0.012 * n, 880 * Math.Pow(2, n / 12), 0.35, 0.22);
        return t.Peak(-21);
    }

    static Tape WickCheers(Mulberry32 h)
    {
        var t = new Tape(1.7);
        double[] of = [0, 4, 7, 9, 12, 7, 12, 16, 14, 12, 16, 19];
        for (int k = 0; k < of.Length; k++) Peep(t, 0.03 + 0.095 * k + h.Between(0.0, 0.03), 784 * Math.Pow(2, of[k] / 12), 0.5, h);
        for (int k = 0; k < 4; k++) Ting(t, 0.25 + 0.22 * k, 1568 * Math.Pow(2, of[k] / 12), 0.6, 0.16);
        return t.Peak(-18);
    }

    static Tape WickGoesOut(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Swish(t, 0.0, 0.10, 900, 2200, 0.5, h);
        Swish(t, 0.08, 0.6, 2600, 700, 0.3, h);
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
