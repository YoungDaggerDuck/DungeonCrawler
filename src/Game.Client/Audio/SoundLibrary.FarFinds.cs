// How what lies in the far lands' chests sounds (decision 0283; SoundLibrary.cs is the hub): a lash that cracks, a cannon one holds in a hand, and a mirror that gives a shot back. The others sound as their like do.

using Engine;
using Engine.Audio;
using Game.Content;
using static Engine.Audio.Gestures;

namespace Game.Audio;

public static partial class SoundLibrary
{
    static IEnumerable<SoundDef> OfTheFarChests() =>
    [
        new("lash.cracks", 4, LashCracks, Stray: 0.9, Most: 2, What: "a lash of light goes out: air, a crack at the end of it, and something that rings for a moment"),
        new("cannon.fires", 3, CannonFires, Stray: 0.4, Most: 2, What: "a cannon one holds in a hand: a thump in the chest, and a roll after it"),
        new("cannon.lands", 3, CannonLands, Stray: 0.8, Most: 2, What: "its ball: heavy, and a few crumbs"),
        new(Cues.Mirrored, 3, MirrorRings, Stray: 0.8, Most: 2, What: "a mirror of ice gives a shot back: one clear small bell, and frost"),
    ];

    static Tape LashCracks(Mulberry32 h)
    {
        var t = new Tape(0.42);
        Swish(t, 0, 0.085, 700, 5200, 0.55, h);
        Burst(t, 0.078, 0.009, 2400, 9500, 1, h);
        Knock(t, 0.080, 1975 * h.Between(0.97, 1.04), 0.11, 0.26, (1, 1, 1), (1.5, 0.5, 0.8), (2.52, 0.25, 0.5));
        Swish(t, 0.11, 0.18, 3800, 900, 0.24, h);
        return t.Peak(-14);
    }

    static Tape CannonFires(Mulberry32 h)
    {
        var t = new Tape(1.1);
        Knock(t, 0, 54 * h.Between(0.95, 1.05), 0.20, 1);
        Knock(t, 0.004, 96 * h.Between(0.95, 1.05), 0.11, 0.8);
        Burst(t, 0, 0.07, 130, 3600, 0.9, h);
        Burst(t, 0.05, 0.42, 70, 620, 0.42, h);
        return t.Peak(-8);
    }

    static Tape CannonLands(Mulberry32 h)
    {
        var t = new Tape(0.6);
        Knock(t, 0, 82 * h.Between(0.92, 1.08), 0.085, 1);
        Burst(t, 0, 0.035, 200, 2600, 0.75, h);
        Grains(t, 0.05, 0.36, 16, 900, 4200, 0.22, h);
        return t.Peak(-12);
    }

    static Tape MirrorRings(Mulberry32 h)
    {
        var t = new Tape(0.7);
        Knock(t, 0, 1760 * h.Between(0.985, 1.015), 0.20, 1, (1, 1, 1), (2.01, 0.45, 0.7), (3.02, 0.2, 0.5));
        Knock(t, 0.03, 2637 * h.Between(0.985, 1.015), 0.16, 0.5);
        Grains(t, 0.01, 0.26, 20, 4200, 9500, 0.16, h);
        return t.Peak(-17);
    }
}
