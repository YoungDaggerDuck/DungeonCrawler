// The goblins (decision 0257; SoundLibrary.cs is the hub): small rough throats, two voices a hair apart in each, with breath in them; a horn made of whatever it was; and a coal that goes to pieces.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheGoblins() =>
    [
        new("goblin.mutters", 7, GoblinMutters, Stray: 1.4, Most: 3, What: "goblins about, near: two or three of their words (heard of itself)"),
        new("goblin.snarls", 4, GoblinSnarls, Stray: 1.2, Most: 3, What: "one makes ready: a snarl, going up"),
        new("goblin.heaves", 3, GoblinHeaves, Stray: 0.7, Most: 2, What: "the brute lifts its maul: a long breath, and a groan"),
        new("hurt.goblin", 5, HurtGoblin, Stray: 1.4, Most: 4, What: "a goblin is struck: a yelp"),
        new("die.goblin", 4, DieGoblin, Stray: 1.1, Most: 3, What: "and goes over: a wail that falls"),
        new(Cues.GoblinLaughs, 5, GoblinLaughs, Stray: 1.3, Most: 2, What: "one has got away with it, and laughs"),
        new(Cues.GoblinChants, 3, GoblinChants, Stray: 0.6, Most: 2, What: "the witch says something over one of hers"),
        new(Cues.GoblinMends, 2, GoblinMends, Stray: 0.4, Most: 2, What: "who is mended: three glassy notes, going up"),
        new(Cues.GoblinRages, 3, GoblinRages, Stray: 0.8, Most: 2, What: "or furious: a roar"),
        new(Cues.GoblinHorn, 2, GoblinHorn, Stray: 0.5, Most: 1, What: "the runt blows its horn: two notes, the second long"),
        new(Cues.GoblinYells, 3, GoblinYells, Stray: 0.7, Most: 1, What: "the one in the tower has seen you, and lets the others know: three yells, going up"),
        new(Cues.GoblinRoars, 2, GoblinRoars, Stray: 0.4, Most: 1, What: "the chief comes out of its hut, and is not pleased"),
        new(Cues.GoblinTumbles, 3, GoblinTumbles, Stray: 0.6, Most: 2, What: "one comes down from the tower: boards, a yelp, and a thud"),
        new(Cues.GoblinVanishes, 3, GoblinVanishes, Stray: 0.5, Most: 2, What: "the witch is about to be somewhere else: a breath drawn in, going up, and a snap"),
        new(Cues.GoblinAppears, 3, GoblinAppears, Stray: 0.5, Most: 2, What: "and there she is: a soft clap, and glass"),
        new("coal.bursts", 3, CoalBursts, Stray: 1.0, Most: 3, What: "a hot coal goes to pieces on the floor, and hisses"),
    ];

    // Open, and through the nose; a mouth with small teeth in it.
    static readonly (double Low, double High)[] goblinVowels = [(760, 1850), (620, 2150), (480, 1700), (880, 2300), (560, 1250)];

    // A word, or part of one: two voices side by side and breath.
    static void Rasp(Tape t, double at, double length, double hz, double bend, (double, double) vowel, double loud, Mulberry32 h)
    {
        Voiced(t, at, length, hz, bend, vowel, 0.8 * loud);
        Voiced(t, at, length, hz * 1.043, bend, vowel, 0.55 * loud);
        Swish(t, at, length, vowel.Item1 * 1.6, vowel.Item2, 0.22 * loud, h);
    }

    static (double, double) Vowel(Mulberry32 h) => goblinVowels[h.Below(goblinVowels.Length)];

    static Tape GoblinMutters(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double at = 0, hz = h.Between(235.0, 330.0);
        int many = 2 + h.Below(3);
        for (int k = 0; k < many; k++)
        {
            double lasts = h.Between(0.07, 0.15);
            Rasp(t, at, lasts, hz * h.Between(0.88, 1.2), h.Between(-0.25, 0.3), Vowel(h), h.Between(0.6, 1.0), h);
            at += lasts + h.Between(0.02, 0.08);
        }
        return t.Peak(-24.5);
    }

    static Tape GoblinSnarls(Mulberry32 h)
    {
        var t = new Tape(0.4);
        double hz = h.Between(210.0, 270.0);
        for (int n = 0; n < 9; n++) Knock(t, 0.013 * n, hz * 0.55, 0.012, 0.35, (1, 1, 1), (3.1, 0.5, 0.7));
        Rasp(t, 0.03, 0.26, hz, 0.45, (700, 2000), 1, h);
        return t.Peak(-19);
    }

    static Tape GoblinHeaves(Mulberry32 h)
    {
        var t = new Tape(0.9);
        double hz = h.Between(108.0, 126.0);
        Swish(t, 0.0, 0.42, 500, 1500, 0.35, h);
        Rasp(t, 0.12, 0.60, hz, 0.32, (430, 980), 1, h);
        return t.Peak(-17.5);
    }

    static Tape GoblinYells(Mulberry32 h)
    {
        var t = new Tape(1.0);
        double hz = h.Between(330.0, 370.0);
        for (int k = 0; k < 3; k++) Rasp(t, 0.24 * k, k == 2 ? 0.36 : 0.15, hz * (1 + 0.16 * k), k == 2 ? 0.30 : 0.55, k == 2 ? (900, 2350) : (640, 2050), k == 2 ? 1 : 0.85, h);
        return t.Peak(-15);
    }

    static Tape GoblinRoars(Mulberry32 h)
    {
        var t = new Tape(1.2);
        double hz = h.Between(136.0, 150.0);
        for (int n = 0; n < 16; n++) Knock(t, 0.03 + 0.021 * n, hz * 0.5, 0.02, 0.5 * Math.Min(1, n / 4.0), (1, 1, 1), (3.1, 0.5, 0.7));
        Rasp(t, 0.02, 0.22, hz * 0.9, 0.5, (520, 1300), 0.8, h);
        Rasp(t, 0.20, 0.66, hz * 1.32, -0.28, (820, 1750), 1, h);
        Swish(t, 0.12, 0.8, 700, 2100, 0.4, h);
        return t.Peak(-13.5);
    }

    static Tape GoblinTumbles(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0.0, 300, 0.03, 0.6);
        Knock(t, 0.06, 236, 0.03, 0.5);
        Rasp(t, 0.03, 0.26, h.Between(430.0, 480.0), -0.4, (860, 2300), 0.8, h);
        Knock(t, 0.32, 84, 0.09, 1.2);
        Burst(t, 0.32, 0.05, 240, 1900, 0.5, h);
        Knock(t, 0.44, 150, 0.03, 0.4);
        return t.Peak(-15.5);
    }

    static Tape GoblinVanishes(Mulberry32 h)
    {
        var t = new Tape(0.6);
        double hz = h.Between(430.0, 470.0);
        for (int n = 0; n < 9; n++) Knock(t, 0.028 * n, hz * (1 + 0.16 * n), 0.03, 0.18 + 0.06 * n);
        Swish(t, 0.0, 0.31, 700, 4200, 0.6, h);
        Knock(t, 0.31, 190, 0.05, 0.9);
        Burst(t, 0.31, 0.03, 900, 5200, 0.5, h);
        return t.Peak(-18);
    }

    static Tape GoblinAppears(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0.0, 150, 0.06, 1);
        Burst(t, 0.0, 0.05, 500, 3000, 0.5, h);
        double hz = h.Between(980.0, 1060.0);
        foreach ((double at, double up) in new[] { (0.02, 1.0), (0.08, 1.335), (0.15, 1.78) }) Knock(t, at, hz * up, 0.16, 0.34, (1, 1, 1), (2.76, 0.3, 0.6));
        return t.Peak(-19);
    }

    static Tape HurtGoblin(Mulberry32 h)
    {
        var t = new Tape(0.25);
        Rasp(t, 0.0, h.Between(0.10, 0.14), h.Between(380.0, 470.0), -0.45, (820, 2250), 1, h);
        Knock(t, 0.0, 180, 0.02, 0.5);
        return t.Peak(-17);
    }

    static Tape DieGoblin(Mulberry32 h)
    {
        var t = new Tape(0.8);
        double hz = h.Between(400.0, 470.0);
        Rasp(t, 0.0, 0.16, hz, -0.15, (880, 2300), 1, h);
        Rasp(t, 0.15, 0.36, hz * 0.86, -0.85, (700, 1700), 0.9, h);
        Knock(t, 0.46, 96, 0.06, 0.8);
        Burst(t, 0.46, 0.03, 300, 2400, 0.3, h);
        return t.Peak(-16);
    }

    static Tape GoblinLaughs(Mulberry32 h)
    {
        var t = new Tape(1.2);
        double hz = h.Between(330.0, 400.0), at = 0;
        int many = 5 + h.Below(2);
        for (int k = 0; k < many; k++)
        {
            Swish(t, at, 0.035, 1400, 2600, 0.30, h);
            Rasp(t, at + 0.02, 0.085, hz * (1.12 - 0.055 * k), -0.18, k % 2 == 0 ? (820, 2200) : (640, 2050), 1 - 0.09 * k, h);
            at += 0.135 + 0.006 * k;
        }
        return t.Peak(-18);
    }

    static Tape GoblinChants(Mulberry32 h)
    {
        var t = new Tape(1.4);
        double hz = h.Between(176.0, 196.0);
        double[] steps = [1, 1.19, 1.5];
        for (int k = 0; k < 3; k++) Rasp(t, 0.25 * k, 0.27, hz * steps[k], 0.06, k == 1 ? (480, 1500) : (620, 1150), 0.8, h);
        for (int k = 0; k < 16; k++) Knock(t, 0.05 + 0.045 * k, 587.3 * (1 + 0.5 * k / 16.0), 0.09, 0.02 + 0.011 * k, (1, 1, 1), (2.0, 0.4, 0.7));
        return t.Peak(-19);
    }

    static Tape GoblinMends(Mulberry32 h)
    {
        var t = new Tape(1.3);
        double[] notes = [523.3, 659.3, 784.0];
        for (int k = 0; k < 3; k++) Glassy(t, 0.09 * k, notes[k] * h.Between(0.998, 1.002), 0.5, 0.6);
        Swish(t, 0.0, 0.5, 900, 3000, 0.12, h);
        return t.Peak(-19);
    }

    static Tape GoblinRages(Mulberry32 h)
    {
        var t = new Tape(0.95);
        double hz = h.Between(190.0, 220.0);
        Rasp(t, 0.0, 0.62, hz, 0.35, (760, 1650), 1, h);
        Rasp(t, 0.0, 0.62, hz * 0.5, 0.35, (430, 1100), 0.7, h);
        for (int n = 0; n < 22; n++) Knock(t, 0.026 * n, hz * 0.42, 0.016, 0.28, (1, 1, 1), (3.3, 0.5, 0.7));
        return t.Peak(-15.5);
    }

    static Tape GoblinHorn(Mulberry32 h)
    {
        var t = new Tape(1.7);
        double hz = h.Between(150.0, 158.0);
        void Note(double at, double lasts, double pitch, double loud)
        {
            Voiced(t, at, lasts, pitch, 0.03, (430, 1050), loud);
            Voiced(t, at, lasts, pitch * 1.006, 0.03, (520, 1500), 0.6 * loud);
            Voiced(t, at, lasts, pitch * 2.004, 0.03, (900, 2100), 0.35 * loud);
        }
        Note(0.0, 0.30, hz, 0.8);
        Note(0.27, 1.05, hz * 1.5, 1);
        Swish(t, 0.0, 1.1, 700, 1500, 0.10, h);
        return t.Peak(-13.5);
    }

    static Tape CoalBursts(Mulberry32 h)
    {
        var t = new Tape(0.8);
        Knock(t, 0.0, 142, 0.05, 0.9);
        Burst(t, 0.0, 0.05, 500, 5200, 0.7, h);
        Grains(t, 0.02, 0.22, 26, 900, 5200, 0.5, h);
        Burst(t, 0.06, 0.22, 2600, 8200, 0.30, h);
        return t.Peak(-17);
    }
}
