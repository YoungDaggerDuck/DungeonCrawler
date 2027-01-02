// How the player's trinkets sound (decision 0211; SoundLibrary.cs is the hub): small things all, that are heard over a fight and never in its way. What rings is in the scale the caves' song is in (D, F, G, A, C), so that nothing jars with it.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTrinkets() =>
    [
        new(Cues.ChestStirs, 2, ChestStirs, Stray: 0.4, Most: 1, What: "a chest gets up: wood that creaks, and four paws of bronze set down one after another"),
        new(Cues.ChestRuns, 3, ChestRuns, Stray: 0.5, Most: 1, What: "it is off: paws of bronze on rock, its lid clapping"),
        new(Cues.ChestSits, 2, ChestSits, Stray: 0.3, Most: 1, What: "it sits down and is a chest: a heavy box set down, and a sigh"),
        new(Cues.LockHolds, 3, LockHolds, Stray: 0.4, Most: 1, What: "a chest that is locked, tried: a lid that gives a little, and a lock that does not"),
        new(Cues.LockOpens, 1, LockOpens, Stray: 0.2, Most: 1, What: "its key turns: two clicks and a spring"),
        new(Cues.MoonLights, 1, MoonLights, Stray: 0, Most: 1, What: "the moon on a chest's lid lights up: two cool notes, far apart"),
        new(Cues.HitEchoes, 2, HitEchoes, Stray: 0.3, Most: 2, What: "a hit that counts twice: the blow again, further off, and a low stone bell"),
        new(Cues.HitMisses, 3, HitMisses, Stray: 0.6, Most: 1, What: "a hit that goes past: thin wings, close by"),
        new(Cues.FeatherHolds, 1, FeatherHolds, Stray: 0, Most: 1, What: "the feather holds somebody up: a breath, and three notes that rise"),
        new(Cues.ThornStings, 3, ThornStings, Stray: 0.5, Most: 2, What: "whoever struck is stung: a short bright scratch"),
        new(Cues.HookThrown, 3, HookThrown, Stray: 0.4, Most: 1, What: "a hook thrown on its chain: a whirl and small links"),
        new(Cues.HookBites, 3, HookBites, Stray: 0.4, Most: 1, What: "it bites into rock: a hard knock, and the chain goes tight"),
        new(Cues.HookSlips, 2, HookSlips, Stray: 0.4, Most: 1, What: "it finds nothing: it falls, and is drawn in again"),
        new(Cues.CanarySings, 4, CanarySings, Stray: 0.5, Most: 1, What: "the canary: four quick notes and a trill"),
        new(Cues.HomeBell, 1, HomeBell, Stray: 0, Most: 1, What: "the bell that rings one home: three slow strokes, each fuller than the last"),
        new(Cues.BellBreaks, 2, BellBreaks, Stray: 0.3, Most: 1, What: "it breaks off: a hand laid on it"),
        new(Cues.HomeAgain, 1, HomeAgain, Stray: 0, Most: 1, What: "home again: the bell far off, and quiet"),
        new(Cues.FlyLetOut, 2, FlyLetOut, Stray: 0.3, Most: 1, What: "a jar opened: a cork, and something small and bright flies out"),
        new(Cues.FlyFinds, 1, FlyFinds, Stray: 0.2, Most: 1, What: "it has found what it was looking for: five quick bright notes"),
        new(Cues.FlyLeaves, 1, FlyLeaves, Stray: 0.2, Most: 1, What: "it goes its own way: two notes, the second higher and nearly gone"),
    ];

    static void Chime(Tape t, double at, int note, double lasts, double gain) => Knock(t, at, Levels.NoteHz(note), lasts, gain, (1, 1, 1), (2.76, 0.32, 0.55), (5.4, 0.12, 0.25));

    static void Paw(Tape t, double at, double gain, Mulberry32 h) => Knock(t, at, 640 * h.Between(0.9, 1.12), 0.016, gain, (1, 1, 1), (2.4, 0.5, 0.6), (4.1, 0.25, 0.4));

    static Tape ChestStirs(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Groan(t, 0.0, 0.34, 170, 260, 0.4, h);
        for (int k = 0; k < 4; k++) Paw(t, 0.18 + 0.075 * k, 0.55, h);
        return t.Peak(-16);
    }

    static Tape ChestRuns(Mulberry32 h)
    {
        var t = new Tape(1.1);
        for (int k = 0; k < 10; k++)
        {
            Paw(t, 0.01 + 0.095 * k, 0.5, h);
            if (k % 2 == 1) Knock(t, 0.035 + 0.095 * k, 190 * h.Between(0.95, 1.05), 0.026, 0.5, Wooden);
        }
        return t.Peak(-17);
    }

    static Tape ChestSits(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0.0, 110, 0.07, 1.0, Wooden);
        Knock(t, 0.09, 190, 0.03, 0.6, Wooden);
        Swish(t, 0.12, 0.5, 900, 320, 0.24, h);
        return t.Peak(-15);
    }

    static Tape LockHolds(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0.0, 210 * h.Between(0.94, 1.06), 0.03, 0.8, Wooden);
        for (int k = 0; k < 3; k++) Knock(t, 0.05 + 0.06 * k, h.Between(900.0, 1400.0), 0.018, 0.4 - 0.08 * k, (1, 1, 1), (2.6, 0.5, 0.5));
        return t.Peak(-17);
    }

    static Tape LockOpens(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 1300, 0.02, 0.5, (1, 1, 1), (2.6, 0.5, 0.5));
        Knock(t, 0.14, 980, 0.025, 0.7, (1, 1, 1), (2.6, 0.5, 0.5));
        Knock(t, 0.24, 520, 0.05, 0.8, (1, 1, 1), (2.7, 0.5, 0.6), (5.2, 0.3, 0.4));
        Burst(t, 0.24, 0.02, 800, 3000, 0.3, h);
        return t.Peak(-15);
    }

    static Tape MoonLights(Mulberry32 h)
    {
        var t = new Tape(2.4);
        Chime(t, 0.02, 81, 0.8, 0.30);
        Chime(t, 0.46, 74, 0.9, 0.26);
        Swish(t, 0.0, 1.2, 1400, 2600, 0.05, h);
        return t.Peak(-21);
    }

    static Tape HitEchoes(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0.0, 150 * h.Between(0.95, 1.05), 0.05, 0.9, (1, 1, 1), (1.9, 0.5, 0.5));
        Burst(t, 0.0, 0.03, 900, 2600, 0.4, h);
        Knock(t, 0.12, 118, 0.09, 0.7, (1, 1, 1), (1.9, 0.4, 0.5));
        Chime(t, 0.12, 62, 0.34, 0.5);
        return t.Peak(-15);
    }

    static Tape HitMisses(Mulberry32 h)
    {
        var t = new Tape(0.34);
        for (int k = 0; k < 7; k++) Swish(t, 0.018 + 0.034 * k, 0.03, 2600, 5200, 0.5 - 0.05 * k, h);
        Swish(t, 0.02, 0.26, 700, 2400, 0.30, h);
        return t.Peak(-19);
    }

    static Tape FeatherHolds(Mulberry32 h)
    {
        var t = new Tape(1.9);
        Swish(t, 0.0, 0.8, 300, 1500, 0.32, h);
        Chime(t, 0.18, 74, 0.5, 0.42);
        Chime(t, 0.40, 77, 0.5, 0.40);
        Chime(t, 0.66, 81, 0.7, 0.44);
        return t.Peak(-14);
    }

    static Tape ThornStings(Mulberry32 h)
    {
        var t = new Tape(0.26);
        Burst(t, 0.0, 0.02, 2800, 7000, 0.6, h);
        Knock(t, 0.004, 1900 * h.Between(0.93, 1.07), 0.03, 0.5, (1, 1, 1), (1.51, 0.6, 0.6));
        Grains(t, 0.02, 0.12, 70, 2400, 6800, 0.2, h);
        return t.Peak(-17);
    }

    static Tape HookThrown(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Swish(t, 0.0, 0.24, 500, 2600, 0.7, h);
        for (int k = 0; k < 8; k++) Knock(t, 0.03 + 0.033 * k, h.Between(2100.0, 3300.0), 0.012, 0.22, (1, 1, 1), (2.3, 0.5, 0.6));
        return t.Peak(-16);
    }

    static Tape HookBites(Mulberry32 h)
    {
        var t = new Tape(0.5);
        Knock(t, 0.0, 520 * h.Between(0.94, 1.06), 0.03, 0.8, (1, 1, 1), (2.7, 0.6, 0.5), (5.2, 0.3, 0.4));
        Burst(t, 0.0, 0.025, 1200, 5000, 0.5, h);
        for (int k = 0; k < 5; k++) Knock(t, 0.05 + 0.022 * k, h.Between(1700.0, 2600.0), 0.014, 0.26 - 0.03 * k, (1, 1, 1), (2.3, 0.5, 0.6));
        return t.Peak(-14);
    }

    static Tape HookSlips(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0.0, 780 * h.Between(0.94, 1.06), 0.02, 0.5, (1, 1, 1), (2.7, 0.5, 0.5));
        for (int k = 0; k < 10; k++) Knock(t, 0.10 + 0.036 * k, h.Between(1900.0, 3000.0), 0.012, 0.2, (1, 1, 1), (2.3, 0.5, 0.6));
        return t.Peak(-19);
    }

    static Tape CanarySings(Mulberry32 h)
    {
        var t = new Tape(0.95);
        int[] notes = [98, 101, 103, 101];
        double at = 0;
        for (int k = 0; k < notes.Length; k++)
        {
            double hz = Levels.NoteHz(notes[h.Below(notes.Length)]);
            Call(t, at, hz, hz * h.Between(1.02, 1.12), 0.07, 0.4);
            at += h.Between(0.085, 0.12);
        }
        double trill = Levels.NoteHz(103);
        for (int k = 0; k < 7; k++) Ting(t, at + 0.034 * k, trill * (k % 2 == 0 ? 1 : 1.12), 0.02, 0.34 - 0.03 * k);
        return t.Peak(-20);
    }

    static Tape HomeBell(Mulberry32 h)
    {
        var t = new Tape(2.5);
        for (int k = 0; k < 3; k++)
        {
            double at = 0.02 + 0.78 * k, much = 0.5 + 0.22 * k;
            Knock(t, at, Levels.NoteHz(69), 0.62, much, (1, 1, 1), (2.0, 0.5, 0.8), (2.76, 0.34, 0.5), (5.4, 0.14, 0.2));
            Knock(t, at, Levels.NoteHz(57), 0.7, much * 0.5);
        }
        return t.Peak(-15);
    }

    static Tape BellBreaks(Mulberry32 h)
    {
        var t = new Tape(0.3);
        Knock(t, 0.0, Levels.NoteHz(69), 0.03, 0.7, (1, 1, 1), (2.76, 0.4, 0.4));
        Swish(t, 0.02, 0.1, 400, 1400, 0.3, h);
        return t.Peak(-20);
    }

    static Tape HomeAgain(Mulberry32 h)
    {
        var t = new Tape(2.2);
        Swish(t, 0.0, 0.9, 240, 900, 0.16, h);
        Knock(t, 0.25, Levels.NoteHz(69), 0.6, 0.34, (1, 1, 1), (2.0, 0.3, 0.7), (2.76, 0.14, 0.4));
        Knock(t, 0.95, Levels.NoteHz(74), 0.7, 0.26, (1, 1, 1), (2.0, 0.3, 0.7), (2.76, 0.12, 0.4));
        return t.Peak(-20);
    }

    static Tape FlyLetOut(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0.0, 340 * h.Between(0.95, 1.05), 0.018, 0.8, (1, 1, 1), (2.1, 0.4, 0.5));
        Burst(t, 0.0, 0.02, 600, 1800, 0.4, h);
        for (int k = 0; k < 6; k++) Chime(t, 0.10 + 0.07 * k, 86 + (int)(((ReadOnlySpan<int>)[0, 3, 5, 7, 10, 12])[k]), 0.2, 0.22 - 0.02 * k);
        return t.Peak(-18);
    }

    static Tape FlyFinds(Mulberry32 h)
    {
        var t = new Tape(1.0);
        int[] notes = [81, 84, 86, 89, 93];
        for (int k = 0; k < notes.Length; k++) Chime(t, 0.02 + 0.08 * k, notes[k], 0.3, 0.34);
        return t.Peak(-17);
    }

    static Tape FlyLeaves(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Chime(t, 0.02, 86, 0.25, 0.4);
        Chime(t, 0.16, 93, 0.3, 0.18);
        return t.Peak(-22);
    }
}
