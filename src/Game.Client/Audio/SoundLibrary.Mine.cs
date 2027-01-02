// How an old mine sounds (decision 0214; SoundLibrary.cs is the hub): iron wheels on iron, boards that knock, a cart that comes nearer. The rolling is no tape that runs on: each tile of rail is a sound of its own, two wheels over a joint, so that it is as fast as the cart is.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheMine() =>
    [
        new(Cues.CartBoards, 2, CartBoards, Stray: 0.4, Most: 1, What: "somebody climbs into a cart: boards that give, and a chain"),
        new(Cues.CartLeft, 2, CartLeft, Stray: 0.4, Most: 1, What: "and jumps out of it"),
        new(Cues.CartRolls, 6, CartRolls, Stray: 0.5, Most: 4, What: "a cart over one joint of the rails: two wheels, one after the other, and the boards over them"),
        new(Cues.CartSqueals, 3, CartSqueals, Stray: 0.8, Most: 2, What: "round a corner: iron against iron"),
        new(Cues.CartBumps, 3, CartBumps, Stray: 0.4, Most: 2, What: "into the end of its rails: a crash of boards and iron"),
        new(Cues.CartHits, 3, CartHits, Stray: 0.6, Most: 3, What: "over somebody"),
        new(Cues.CartTips, 2, CartTips, Stray: 0.3, Most: 1, What: "its ore is tipped out: stones over iron"),
        new(Cues.JarWakes, 4, JarWakes, Stray: 0.9, Most: 3, What: "a jar of dust is shaken, and lights up"),
        new(Cues.PickComes, 1, PickComes, Stray: 0.3, Most: 1, What: "a pick comes out of a stone: it holds, and gives"),
    ];

    static Tape CartBoards(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0.0, 150, 0.07, 0.9, Wooden);
        Knock(t, 0.16, 118 * h.Between(0.95, 1.05), 0.09, 0.8, Wooden);
        Groan(t, 0.2, 0.26, 190, 150, 0.16, h);
        for (int k = 0; k < 4; k++) Knock(t, 0.12 + 0.07 * k + h.Between(0.0, 0.02), h.Between(1500.0, 2300.0), 0.03, 0.18, (1, 1, 1), (1.7, 0.5, 0.6));
        return t.Peak(-17);
    }

    static Tape CartLeft(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0.0, 170 * h.Between(0.95, 1.05), 0.06, 0.8, Wooden);
        Swish(t, 0.02, 0.2, 700, 1500, 0.16, h);
        return t.Peak(-19);
    }

    static Tape CartRolls(Mulberry32 h)
    {
        var t = new Tape(0.24);
        double hz = 210 * h.Between(0.92, 1.08);
        for (int k = 0; k < 2; k++)
        {
            double at = 0.055 * k;
            Knock(t, at, hz * (k == 0 ? 1 : 0.86), 0.035, 0.7, Wooden);
            Knock(t, at, 1240 * h.Between(0.95, 1.05), 0.020, 0.30, (1, 1, 1), (2.76, 0.5, 0.5), (4.1, 0.25, 0.4));
        }
        Swish(t, 0.0, 0.2, 130, 190, 0.5, h);
        return t.Peak(-22);
    }

    static Tape CartSqueals(Mulberry32 h)
    {
        var t = new Tape(0.5);
        double hz = 1750 * h.Between(0.92, 1.1);
        for (int k = 0; k < 22; k++)
        {
            double u = k / 22.0, soft = Math.Sin(Math.PI * (0.08 + 0.9 * u));
            Knock(t, 0.02 + 0.4 * u, hz * (1 + 0.05 * Math.Sin(u * 9) + 0.06 * u), 0.030, 0.4 * soft, (1, 1, 1), (2.02, 0.4, 0.8), (3.07, 0.2, 0.6));
        }
        return t.Peak(-24.5);
    }

    static Tape CartBumps(Mulberry32 h)
    {
        var t = new Tape(0.9);
        Knock(t, 0.0, 84, 0.12, 1.0, Wooden);
        Knock(t, 0.012, 156 * h.Between(0.95, 1.05), 0.10, 0.8, Wooden);
        Burst(t, 0.0, 0.05, 300, 2600, 0.6, h);
        Knock(t, 0.0, 690, 0.28, 0.42, (1, 1, 1), (1.51, 0.7, 0.8), (2.34, 0.5, 0.6), (3.9, 0.3, 0.4));
        for (int k = 0; k < 6; k++) Knock(t, 0.09 + 0.06 * k + h.Between(0.0, 0.03), h.Between(240.0, 520.0), 0.04, 0.34 - 0.045 * k, Wooden);
        return t.Peak(-13);
    }

    static Tape CartHits(Mulberry32 h)
    {
        var t = new Tape(0.4);
        Knock(t, 0.0, 96 * h.Between(0.92, 1.08), 0.09, 1.0);
        Knock(t, 0.01, 240, 0.05, 0.6, Wooden);
        Burst(t, 0.0, 0.04, 250, 1500, 0.5, h);
        return t.Peak(-15);
    }

    static Tape CartTips(Mulberry32 h)
    {
        var t = new Tape(1.3);
        Knock(t, 0.0, 640, 0.2, 0.4, (1, 1, 1), (1.51, 0.7, 0.8), (2.34, 0.5, 0.6));
        for (int k = 0; k < 19; k++)
        {
            double u = k / 19.0;
            Knock(t, 0.05 + 0.85 * Math.Pow(u, 0.8) + h.Between(0.0, 0.03), h.Between(280.0, 900.0), 0.03, 0.6 * (1 - 0.6 * u), (1, 1, 1), (1.63, 0.6, 0.6));
        }
        Swish(t, 0.02, 0.8, 500, 260, 0.2, h);
        return t.Peak(-16);
    }

    static Tape JarWakes(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0.0, 2100 * h.Between(0.95, 1.05), 0.05, 0.5, (1, 1, 1), (2.7, 0.3, 0.5));
        for (int k = 0; k < 5; k++) Knock(t, 0.05 + 0.075 * k, Levels.NoteHz(crystalKeys[Math.Min(6 + k * 2 + h.Below(2), crystalKeys.Length - 1)]), 0.26, 0.26 - 0.035 * k, (1, 1, 1), (2.01, 0.2, 0.6));
        return t.Peak(-24);
    }

    static Tape PickComes(Mulberry32 h)
    {
        var t = new Tape(1.2);
        Grains(t, 0.0, 0.34, 46, 700, 2600, 0.4, h);
        Groan(t, 0.0, 0.3, 120, 170, 0.3, h);
        Knock(t, 0.36, 980, 0.42, 0.7, (1, 1, 1), (2.76, 0.6, 0.7), (5.4, 0.3, 0.4));
        for (int k = 0; k < 5; k++) Knock(t, 0.40 + 0.05 * k, h.Between(300.0, 700.0), 0.03, 0.3 - 0.04 * k, (1, 1, 1), (1.6, 0.6, 0.6));
        return t.Peak(-16);
    }
}
